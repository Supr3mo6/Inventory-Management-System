using System.Security.Cryptography;
using System.Text;
using ProductInventorySystem.Models;

namespace ProductInventorySystem.Data;

public static class SessionManager
{
    public static User? CurrentUser { get; set; }

    public static bool IsAuthenticated => CurrentUser != null;
    public static bool IsAdmin => CurrentUser != null && CurrentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

    public static string ComputeSha256Hash(string rawData)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexStringLower(bytes);
    }
}
