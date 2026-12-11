using System.Data;
using MySqlConnector;
using ProductInventorySystem.Models;

namespace ProductInventorySystem.Data;

public class ItemRepository
{
    public async Task<List<Item>> GetAllAsync(string? search = null, int? categoryId = null, bool lowStockOnly = false, bool includeInactive = false)
    {
        var list = new List<Item>();
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        var query = @"
            SELECT i.item_id, i.item_code, i.item_name, 
                   COALESCE(i.description, '') AS description, 
                   i.category_id, c.category_name, 
                   i.unit, i.unit_cost, i.reorder_level, i.quantity_on_hand, 
                   i.date_added, i.created_by, COALESCE(u.full_name, 'System') AS creator_name,
                   i.status
            FROM items i
            JOIN categories c ON i.category_id = c.category_id
            LEFT JOIN users u ON i.created_by = u.user_id
            WHERE 1=1";

        var parameters = new List<MySqlParameter>();

        if (!includeInactive)
        {
            query += " AND i.status = 'Active'";
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query += " AND (i.item_code LIKE @search OR i.item_name LIKE @search OR i.description LIKE @search)";
            parameters.Add(new MySqlParameter("@search", $"%{search.Trim()}%"));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query += " AND i.category_id = @catId";
            parameters.Add(new MySqlParameter("@catId", categoryId.Value));
        }

        if (lowStockOnly)
        {
            query += " AND i.quantity_on_hand <= i.reorder_level";
        }

        query += " ORDER BY i.item_id ASC;";

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = query;
        foreach (var p in parameters)
        {
            cmd.Parameters.Add(p);
        }

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Item
            {
                ItemId = reader.GetInt32("item_id"),
                ItemCode = reader.GetString("item_code"),
                ItemName = reader.GetString("item_name"),
                Description = reader.GetString("description"),
                CategoryId = reader.GetInt32("category_id"),
                CategoryName = reader.GetString("category_name"),
                Unit = reader.GetString("unit"),
                UnitCost = reader.GetDecimal("unit_cost"),
                ReorderLevel = reader.GetInt32("reorder_level"),
                QuantityOnHand = reader.GetInt32("quantity_on_hand"),
                DateAdded = reader.GetDateTime("date_added"),
                CreatedBy = reader.IsDBNull(reader.GetOrdinal("created_by")) ? null : reader.GetInt32("created_by"),
                CreatedByName = reader.GetString("creator_name"),
                Status = reader.GetString("status")
            });
        }

        return list;
    }

    public async Task<List<InventoryStatusItem>> GetInventoryStatusViewAsync()
    {
        var list = new List<InventoryStatusItem>();
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT item_code, item_name, category_name, unit, quantity_on_hand, reorder_level, stock_status FROM v_inventory_status ORDER BY item_code ASC;";

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new InventoryStatusItem
            {
                ItemCode = reader.GetString("item_code"),
                ItemName = reader.GetString("item_name"),
                CategoryName = reader.GetString("category_name"),
                Unit = reader.GetString("unit"),
                QuantityOnHand = reader.GetInt32("quantity_on_hand"),
                ReorderLevel = reader.GetInt32("reorder_level"),
                StockStatus = reader.GetString("stock_status")
            });
        }
        return list;
    }

    public async Task<bool> ItemCodeExistsAsync(string code, int? excludeId = null)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        if (excludeId.HasValue)
        {
            cmd.CommandText = "SELECT COUNT(*) FROM items WHERE item_code = @code AND item_id <> @id;";
            cmd.Parameters.AddWithValue("@id", excludeId.Value);
        }
        else
        {
            cmd.CommandText = "SELECT COUNT(*) FROM items WHERE item_code = @code;";
        }
        cmd.Parameters.AddWithValue("@code", code.Trim());

        return Convert.ToInt64(await cmd.ExecuteScalarAsync()) > 0;
    }

    public async Task<int> AddAsync(Item item)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO items (item_code, item_name, description, category_id, unit, unit_cost, reorder_level, quantity_on_hand, date_added, created_by, status)
            VALUES (@code, @name, @desc, @category_id, @unit, @unit_cost, @reorder, @qty, @date_added, @created_by, @status);
            SELECT LAST_INSERT_ID();";

        cmd.Parameters.AddWithValue("@code", item.ItemCode.Trim());
        cmd.Parameters.AddWithValue("@name", item.ItemName.Trim());
        cmd.Parameters.AddWithValue("@desc", string.IsNullOrWhiteSpace(item.Description) ? DBNull.Value : item.Description.Trim());
        cmd.Parameters.AddWithValue("@category_id", item.CategoryId);
        cmd.Parameters.AddWithValue("@unit", item.Unit.Trim());
        cmd.Parameters.AddWithValue("@unit_cost", item.UnitCost);
        cmd.Parameters.AddWithValue("@reorder", item.ReorderLevel);
        cmd.Parameters.AddWithValue("@qty", item.QuantityOnHand);
        cmd.Parameters.AddWithValue("@date_added", item.DateAdded.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@created_by", item.CreatedBy ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@status", item.Status);

        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> UpdateAsync(Item item)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE items 
            SET item_code = @code,
                item_name = @name,
                description = @desc,
                category_id = @category_id,
                unit = @unit,
                unit_cost = @unit_cost,
                reorder_level = @reorder,
                status = @status
            WHERE item_id = @id;";

        cmd.Parameters.AddWithValue("@id", item.ItemId);
        cmd.Parameters.AddWithValue("@code", item.ItemCode.Trim());
        cmd.Parameters.AddWithValue("@name", item.ItemName.Trim());
        cmd.Parameters.AddWithValue("@desc", string.IsNullOrWhiteSpace(item.Description) ? DBNull.Value : item.Description.Trim());
        cmd.Parameters.AddWithValue("@category_id", item.CategoryId);
        cmd.Parameters.AddWithValue("@unit", item.Unit.Trim());
        cmd.Parameters.AddWithValue("@unit_cost", item.UnitCost);
        cmd.Parameters.AddWithValue("@reorder", item.ReorderLevel);
        cmd.Parameters.AddWithValue("@status", item.Status);

        return (await cmd.ExecuteNonQueryAsync()) > 0;
    }

    public async Task<bool> SetStatusAsync(int id, string status)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE items SET status = @status WHERE item_id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@status", status);

        return (await cmd.ExecuteNonQueryAsync()) > 0;
    }
}
