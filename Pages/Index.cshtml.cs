using Dapper;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Northside.Data;

namespace Northside.Pages;

public class IndexModel : PageModel
{
    private readonly Db _db;
    public IndexModel(Db db) => _db = db;

    public List<Product> LowStock { get; private set; } = new();
    public int WaitingOrders { get; private set; }
    public double SalesLast30Days { get; private set; }

    public void OnGet()
    {
        using var conn = _db.Open();

        // Rule 4: flag products at or below their reorder level.
        LowStock = conn.Query<Product>(@"
            SELECT p.*, s.name AS supplier_name
            FROM Products p
            JOIN Suppliers s ON s.supplier_id = p.supplier_id
            WHERE p.is_active = 1 AND p.stock_qty <= p.reorder_level
            ORDER BY p.stock_qty").ToList();

        WaitingOrders = conn.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM Orders WHERE status <> 'Picked up'");

        SalesLast30Days = conn.ExecuteScalar<double>(@"
            SELECT COALESCE(SUM(oi.quantity * oi.unit_price), 0)
            FROM OrderItems oi
            JOIN Orders o ON o.order_id = oi.order_id
            WHERE o.created_at >= datetime('now', 'localtime', '-30 days')");
    }
}
