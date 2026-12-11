using System.Data;
using MySqlConnector;
using ProductInventorySystem.Models;

namespace ProductInventorySystem.Data;

public class TransactionRepository
{
    public async Task<int> RecordStockInAsync(StockIn stockIn)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            // Insert parent stock_in
            await using var cmdIn = conn.CreateCommand();
            cmdIn.Transaction = tx;
            cmdIn.CommandText = @"
                INSERT INTO stock_in (reference_no, supplier_id, received_by, date_received, remarks)
                VALUES (@ref, @supplier, @received_by, @date, @remarks);
                SELECT LAST_INSERT_ID();";

            cmdIn.Parameters.AddWithValue("@ref", stockIn.ReferenceNo.Trim());
            cmdIn.Parameters.AddWithValue("@supplier", stockIn.SupplierId);
            cmdIn.Parameters.AddWithValue("@received_by", stockIn.ReceivedBy);
            cmdIn.Parameters.AddWithValue("@date", stockIn.DateReceived.ToString("yyyy-MM-dd"));
            cmdIn.Parameters.AddWithValue("@remarks", string.IsNullOrWhiteSpace(stockIn.Remarks) ? DBNull.Value : stockIn.Remarks.Trim());

            var stockInId = Convert.ToInt32(await cmdIn.ExecuteScalarAsync());

            // Insert child items (Triggers will automatically increment quantity_on_hand)
            foreach (var item in stockIn.Items)
            {
                await using var cmdItem = conn.CreateCommand();
                cmdItem.Transaction = tx;
                cmdItem.CommandText = @"
                    INSERT INTO stock_in_items (stock_in_id, item_id, quantity, unit_cost)
                    VALUES (@stock_in_id, @item_id, @qty, @cost);";

                cmdItem.Parameters.AddWithValue("@stock_in_id", stockInId);
                cmdItem.Parameters.AddWithValue("@item_id", item.ItemId);
                cmdItem.Parameters.AddWithValue("@qty", item.Quantity);
                cmdItem.Parameters.AddWithValue("@cost", item.UnitCost);

                await cmdItem.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
            return stockInId;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<List<StockIn>> GetStockInHistoryAsync()
    {
        var list = new List<StockIn>();
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT si.stock_in_id, si.reference_no, si.supplier_id, s.supplier_name,
                   si.received_by, u.full_name AS received_by_name,
                   si.date_received, COALESCE(si.remarks, '') AS remarks
            FROM stock_in si
            JOIN suppliers s ON si.supplier_id = s.supplier_id
            JOIN users u ON si.received_by = u.user_id
            ORDER BY si.stock_in_id DESC;";

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new StockIn
            {
                StockInId = reader.GetInt32("stock_in_id"),
                ReferenceNo = reader.GetString("reference_no"),
                SupplierId = reader.GetInt32("supplier_id"),
                SupplierName = reader.GetString("supplier_name"),
                ReceivedBy = reader.GetInt32("received_by"),
                ReceivedByName = reader.GetString("received_by_name"),
                DateReceived = reader.GetDateTime("date_received"),
                Remarks = reader.GetString("remarks")
            });
        }
        return list;
    }

    public async Task<List<StockInItem>> GetStockInItemsAsync(int stockInId)
    {
        var list = new List<StockInItem>();
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT sii.stock_in_item_id, sii.stock_in_id, sii.item_id,
                   i.item_code, i.item_name, sii.quantity, sii.unit_cost
            FROM stock_in_items sii
            JOIN items i ON sii.item_id = i.item_id
            WHERE sii.stock_in_id = @id
            ORDER BY sii.stock_in_item_id ASC;";
        cmd.Parameters.AddWithValue("@id", stockInId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new StockInItem
            {
                StockInItemId = reader.GetInt32("stock_in_item_id"),
                StockInId = reader.GetInt32("stock_in_id"),
                ItemId = reader.GetInt32("item_id"),
                ItemCode = reader.GetString("item_code"),
                ItemName = reader.GetString("item_name"),
                Quantity = reader.GetInt32("quantity"),
                UnitCost = reader.GetDecimal("unit_cost")
            });
        }
        return list;
    }

    public async Task<int> RecordStockOutAsync(StockOut stockOut)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            // Insert parent stock_out
            await using var cmdOut = conn.CreateCommand();
            cmdOut.Transaction = tx;
            cmdOut.CommandText = @"
                INSERT INTO stock_out (reference_no, issued_to, purpose, issued_by, date_issued, remarks)
                VALUES (@ref, @issued_to, @purpose, @issued_by, @date, @remarks);
                SELECT LAST_INSERT_ID();";

            cmdOut.Parameters.AddWithValue("@ref", stockOut.ReferenceNo.Trim());
            cmdOut.Parameters.AddWithValue("@issued_to", stockOut.IssuedTo.Trim());
            cmdOut.Parameters.AddWithValue("@purpose", string.IsNullOrWhiteSpace(stockOut.Purpose) ? DBNull.Value : stockOut.Purpose.Trim());
            cmdOut.Parameters.AddWithValue("@issued_by", stockOut.IssuedBy);
            cmdOut.Parameters.AddWithValue("@date", stockOut.DateIssued.ToString("yyyy-MM-dd"));
            cmdOut.Parameters.AddWithValue("@remarks", string.IsNullOrWhiteSpace(stockOut.Remarks) ? DBNull.Value : stockOut.Remarks.Trim());

            var stockOutId = Convert.ToInt32(await cmdOut.ExecuteScalarAsync());

            // Insert child items (Triggers enforce stock availability and deduct quantity)
            foreach (var item in stockOut.Items)
            {
                await using var cmdItem = conn.CreateCommand();
                cmdItem.Transaction = tx;
                cmdItem.CommandText = @"
                    INSERT INTO stock_out_items (stock_out_id, item_id, quantity)
                    VALUES (@stock_out_id, @item_id, @qty);";

                cmdItem.Parameters.AddWithValue("@stock_out_id", stockOutId);
                cmdItem.Parameters.AddWithValue("@item_id", item.ItemId);
                cmdItem.Parameters.AddWithValue("@qty", item.Quantity);

                await cmdItem.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
            return stockOutId;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<List<StockOut>> GetStockOutHistoryAsync()
    {
        var list = new List<StockOut>();
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT so.stock_out_id, so.reference_no, so.issued_to,
                   COALESCE(so.purpose, '') AS purpose,
                   so.issued_by, u.full_name AS issued_by_name,
                   so.date_issued, COALESCE(so.remarks, '') AS remarks
            FROM stock_out so
            JOIN users u ON so.issued_by = u.user_id
            ORDER BY so.stock_out_id DESC;";

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new StockOut
            {
                StockOutId = reader.GetInt32("stock_out_id"),
                ReferenceNo = reader.GetString("reference_no"),
                IssuedTo = reader.GetString("issued_to"),
                Purpose = reader.GetString("purpose"),
                IssuedBy = reader.GetInt32("issued_by"),
                IssuedByName = reader.GetString("issued_by_name"),
                DateIssued = reader.GetDateTime("date_issued"),
                Remarks = reader.GetString("remarks")
            });
        }
        return list;
    }

    public async Task<List<StockOutItem>> GetStockOutItemsAsync(int stockOutId)
    {
        var list = new List<StockOutItem>();
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT soi.stock_out_item_id, soi.stock_out_id, soi.item_id,
                   i.item_code, i.item_name, soi.quantity
            FROM stock_out_items soi
            JOIN items i ON soi.item_id = i.item_id
            WHERE soi.stock_out_id = @id
            ORDER BY soi.stock_out_item_id ASC;";
        cmd.Parameters.AddWithValue("@id", stockOutId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new StockOutItem
            {
                StockOutItemId = reader.GetInt32("stock_out_item_id"),
                StockOutId = reader.GetInt32("stock_out_id"),
                ItemId = reader.GetInt32("item_id"),
                ItemCode = reader.GetString("item_code"),
                ItemName = reader.GetString("item_name"),
                Quantity = reader.GetInt32("quantity")
            });
        }
        return list;
    }

    public async Task<(int TotalItems, int TotalUnits, decimal TotalVal, int LowStock, int OutOfStock, int TotalSuppliers, int TotalCategories)> GetDashboardStatsAsync()
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        var sql = @"
            SELECT 
                (SELECT COUNT(*) FROM items WHERE status = 'Active') AS total_items,
                (SELECT COALESCE(SUM(quantity_on_hand), 0) FROM items WHERE status = 'Active') AS total_units,
                (SELECT COALESCE(SUM(unit_cost * quantity_on_hand), 0) FROM items WHERE status = 'Active') AS total_val,
                (SELECT COUNT(*) FROM items WHERE status = 'Active' AND quantity_on_hand <= reorder_level AND quantity_on_hand > 0) AS low_stock,
                (SELECT COUNT(*) FROM items WHERE status = 'Active' AND quantity_on_hand = 0) AS out_of_stock,
                (SELECT COUNT(*) FROM suppliers) AS total_suppliers,
                (SELECT COUNT(*) FROM categories) AS total_categories;";

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return (
                Convert.ToInt32(reader["total_items"]),
                Convert.ToInt32(reader["total_units"]),
                Convert.ToDecimal(reader["total_val"]),
                Convert.ToInt32(reader["low_stock"]),
                Convert.ToInt32(reader["out_of_stock"]),
                Convert.ToInt32(reader["total_suppliers"]),
                Convert.ToInt32(reader["total_categories"])
            );
        }

        return (0, 0, 0, 0, 0, 0, 0);
    }
}
