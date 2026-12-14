namespace Northside.Data;

// Each class matches a table (or a query result). Dapper fills them in from SQL rows.

public class Supplier
{
    public int SupplierId { get; set; }
    public string Name { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

public class Product
{
    public int ProductId { get; set; }
    public int SupplierId { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public double UnitPrice { get; set; }
    public int StockQty { get; set; }
    public int ReorderLevel { get; set; }
    public bool IsActive { get; set; }

    // Filled in by queries that join Suppliers.
    public string? SupplierName { get; set; }

    public bool IsLow => StockQty <= ReorderLevel;
}

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

/// <summary>One row of the orders list: an order plus its customer and total.</summary>
public class OrderSummary
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = "";
    public string Status { get; set; } = "";
    public string CreatedAt { get; set; } = "";
    public string? PickedUpAt { get; set; }
    public int ItemCount { get; set; }
    public double Total { get; set; }
}

/// <summary>One row of the stock history for a product.</summary>
public class StockChange
{
    public int ChangeId { get; set; }
    public int QtyChange { get; set; }
    public string Reason { get; set; } = "";
    public string ChangedBy { get; set; } = "";
    public string ChangedAt { get; set; } = "";
}
