namespace ProductInventorySystem.Models;

public class StockIn
{
    public int StockInId { get; set; }
    public string ReferenceNo { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int ReceivedBy { get; set; }
    public string ReceivedByName { get; set; } = string.Empty;
    public DateTime DateReceived { get; set; } = DateTime.Today;
    public string Remarks { get; set; } = string.Empty;
    public List<StockInItem> Items { get; set; } = new();
}

public class StockInItem
{
    public int StockInItemId { get; set; }
    public int StockInId { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal SubTotal => Quantity * UnitCost;
}

public class StockOut
{
    public int StockOutId { get; set; }
    public string ReferenceNo { get; set; } = string.Empty;
    public string IssuedTo { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public int IssuedBy { get; set; }
    public string IssuedByName { get; set; } = string.Empty;
    public DateTime DateIssued { get; set; } = DateTime.Today;
    public string Remarks { get; set; } = string.Empty;
    public List<StockOutItem> Items { get; set; } = new();
}

public class StockOutItem
{
    public int StockOutItemId { get; set; }
    public int StockOutId { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public class InventoryStatusItem
{
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public int QuantityOnHand { get; set; }
    public int ReorderLevel { get; set; }
    public string StockStatus { get; set; } = string.Empty;
}
