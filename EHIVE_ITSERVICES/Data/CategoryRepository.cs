using System.Data;
using MySqlConnector;
using ProductInventorySystem.Models;

namespace ProductInventorySystem.Data;

public class CategoryRepository
{
    public async Task<List<Category>> GetAllAsync()
    {
        var list = new List<Category>();
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT category_id, category_name, COALESCE(description, '') AS description FROM categories ORDER BY category_name ASC;";

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Category
            {
                CategoryId = reader.GetInt32("category_id"),
                CategoryName = reader.GetString("category_name"),
                Description = reader.GetString("description")
            });
        }
        return list;
    }

    public async Task<int> AddAsync(Category category)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO categories (category_name, description)
            VALUES (@name, @desc);
            SELECT LAST_INSERT_ID();";

        cmd.Parameters.AddWithValue("@name", category.CategoryName.Trim());
        cmd.Parameters.AddWithValue("@desc", string.IsNullOrWhiteSpace(category.Description) ? DBNull.Value : category.Description.Trim());

        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE categories SET category_name = @name, description = @desc WHERE category_id = @id;";
        cmd.Parameters.AddWithValue("@id", category.CategoryId);
        cmd.Parameters.AddWithValue("@name", category.CategoryName.Trim());
        cmd.Parameters.AddWithValue("@desc", string.IsNullOrWhiteSpace(category.Description) ? DBNull.Value : category.Description.Trim());

        return (await cmd.ExecuteNonQueryAsync()) > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM categories WHERE category_id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        return (await cmd.ExecuteNonQueryAsync()) > 0;
    }
}
