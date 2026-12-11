using System.Data;
using MySqlConnector;
using ProductInventorySystem.Models;

namespace ProductInventorySystem.Data;

public class UserRepository
{
    public async Task<User?> AuthenticateAsync(string username, string password)
    {
        var passwordHash = SessionManager.ComputeSha256Hash(password);

        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT user_id, full_name, username, password_hash, role, status
            FROM users 
            WHERE username = @username AND password_hash = @password_hash AND status = 'Active'
            LIMIT 1;";

        cmd.Parameters.AddWithValue("@username", username.Trim());
        cmd.Parameters.AddWithValue("@password_hash", passwordHash);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new User
            {
                UserId = reader.GetInt32("user_id"),
                FullName = reader.GetString("full_name"),
                Username = reader.GetString("username"),
                PasswordHash = reader.GetString("password_hash"),
                Role = reader.GetString("role"),
                Status = reader.GetString("status")
            };
        }

        return null;
    }

    public async Task<List<User>> GetAllAsync()
    {
        var list = new List<User>();
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT user_id, full_name, username, password_hash, role, status FROM users ORDER BY user_id ASC;";

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new User
            {
                UserId = reader.GetInt32("user_id"),
                FullName = reader.GetString("full_name"),
                Username = reader.GetString("username"),
                PasswordHash = reader.GetString("password_hash"),
                Role = reader.GetString("role"),
                Status = reader.GetString("status")
            });
        }
        return list;
    }

    public async Task<bool> UsernameExistsAsync(string username, int? excludeId = null)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        if (excludeId.HasValue)
        {
            cmd.CommandText = "SELECT COUNT(*) FROM users WHERE username = @username AND user_id <> @id;";
            cmd.Parameters.AddWithValue("@id", excludeId.Value);
        }
        else
        {
            cmd.CommandText = "SELECT COUNT(*) FROM users WHERE username = @username;";
        }
        cmd.Parameters.AddWithValue("@username", username.Trim());

        return Convert.ToInt64(await cmd.ExecuteScalarAsync()) > 0;
    }

    public async Task<int> AddAsync(User user, string plainPassword)
    {
        var hash = SessionManager.ComputeSha256Hash(plainPassword);

        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO users (full_name, username, password_hash, role, status)
            VALUES (@full_name, @username, @hash, @role, @status);
            SELECT LAST_INSERT_ID();";

        cmd.Parameters.AddWithValue("@full_name", user.FullName.Trim());
        cmd.Parameters.AddWithValue("@username", user.Username.Trim());
        cmd.Parameters.AddWithValue("@hash", hash);
        cmd.Parameters.AddWithValue("@role", user.Role);
        cmd.Parameters.AddWithValue("@status", user.Status);

        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> UpdateAsync(User user, string? newPlainPassword = null)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        if (!string.IsNullOrWhiteSpace(newPlainPassword))
        {
            var hash = SessionManager.ComputeSha256Hash(newPlainPassword);
            cmd.CommandText = @"
                UPDATE users 
                SET full_name = @full_name, username = @username, password_hash = @hash, role = @role, status = @status
                WHERE user_id = @id;";
            cmd.Parameters.AddWithValue("@hash", hash);
        }
        else
        {
            cmd.CommandText = @"
                UPDATE users 
                SET full_name = @full_name, username = @username, role = @role, status = @status
                WHERE user_id = @id;";
        }

        cmd.Parameters.AddWithValue("@id", user.UserId);
        cmd.Parameters.AddWithValue("@full_name", user.FullName.Trim());
        cmd.Parameters.AddWithValue("@username", user.Username.Trim());
        cmd.Parameters.AddWithValue("@role", user.Role);
        cmd.Parameters.AddWithValue("@status", user.Status);

        return (await cmd.ExecuteNonQueryAsync()) > 0;
    }


    public async Task<bool> DeleteAsync(int userId)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM users WHERE user_id = @id;";
        cmd.Parameters.AddWithValue("@id", userId);

        return (await cmd.ExecuteNonQueryAsync()) > 0;
    }
}
