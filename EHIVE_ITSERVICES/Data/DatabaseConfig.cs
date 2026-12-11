using System.Text.Json;
using MySqlConnector;

namespace ProductInventorySystem.Data;

public class DbSettingsModel
{
    public string Server { get; set; } = "localhost";
    public uint Port { get; set; } = 3307;
    public string Database { get; set; } = "inventory_db";
    public string UserId { get; set; } = "root";
    public string Password { get; set; } = "";
}

public static class DatabaseConfig
{
    private static readonly string ConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dbsettings.json");

    public static string Server { get; set; } = "localhost";
    public static uint Port { get; set; } = 3307; // Updated to MySQL Workbench port 3307
    public static string Database { get; set; } = "inventory_db";
    public static string UserId { get; set; } = "root";
    public static string Password { get; set; } = "";

    static DatabaseConfig()
    {
        Load();
    }

    public static void Load()
    {
        try
        {
            if (File.Exists(ConfigPath))
            {
                var json = File.ReadAllText(ConfigPath);
                var model = JsonSerializer.Deserialize<DbSettingsModel>(json);
                if (model != null)
                {
                    Server = model.Server;
                    Port = model.Port;
                    Database = model.Database;
                    UserId = model.UserId;
                    Password = model.Password;
                    return;
                }
            }
        }
        catch
        {
            // Fallback to defaults
        }

        // If file doesn't exist, create it with default 3307 port
        Save();
    }

    public static void Save()
    {
        try
        {
            var model = new DbSettingsModel
            {
                Server = Server,
                Port = Port,
                Database = Database,
                UserId = UserId,
                Password = Password
            };
            var json = JsonSerializer.Serialize(model, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigPath, json);
        }
        catch
        {
            // Ignore if write permission issue
        }
    }

    public static string GetConnectionString(bool includeDatabase = true)
    {
        var builder = new MySqlConnectionStringBuilder
        {
            Server = Server,
            Port = Port,
            UserID = UserId,
            Password = Password,
            ConnectionTimeout = 4,
            AllowUserVariables = true,
            CharacterSet = "utf8mb4"
        };

        if (includeDatabase)
        {
            builder.Database = Database;
        }

        return builder.ConnectionString;
    }
}
