namespace ProductInventorySystem.Models;

public class User
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Staff"; // "Admin" or "Staff"
    public string Status { get; set; } = "Active"; // "Active" or "Inactive"
}
