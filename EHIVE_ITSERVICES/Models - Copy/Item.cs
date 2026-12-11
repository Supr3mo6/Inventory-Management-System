namespace ProductInventorySystem.Models;

public class Item
{
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Unit { get; set; } = "pc";
    public decimal UnitCost { get; set; }
    public int ReorderLevel { get; set; } = 10;
    public int QuantityOnHand { get; set; }
    public DateTime DateAdded { get; set; } = DateTime.Today;
    public int? CreatedBy { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active"; // "Active" or "Inactive"

    public string StockStatus => QuantityOnHand switch
    {
        0 => "Out of Stock",
        var q when q <= ReorderLevel => "Low Stock",
        _ => "In Stock"
    };
}
