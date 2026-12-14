using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Northside.Data;

namespace Northside.Pages.Orders;

public class DetailsModel : PageModel
{
    private readonly Db _db;
    public DetailsModel(Db db) => _db = db;

    public OrderSummary Order { get; private set; } = new();
    public List<OrderLine> Lines { get; private set; } = new();

    public class OrderLine
    {
        public string Product { get; set; } = "";
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
    }

    public IActionResult OnGet(int id)
    {
        using var conn = _db.Open();
        var order = conn.QuerySingleOrDefault<OrderSummary>(@"
            SELECT o.order_id, c.name AS customer_name, o.status, o.created_at, o.picked_up_at,
                   SUM(oi.quantity) AS item_count,
                   SUM(oi.quantity * oi.unit_price) AS total
            FROM Orders o
            JOIN Customers c   ON c.customer_id = o.customer_id
            JOIN OrderItems oi ON oi.order_id = o.order_id
            WHERE o.order_id = @id
            GROUP BY o.order_id", new { id });
        if (order is null) return NotFound();

        Order = order;
        Lines = conn.Query<OrderLine>(@"
            SELECT p.name AS product, oi.quantity, oi.unit_price
            FROM OrderItems oi
            JOIN Products p ON p.product_id = oi.product_id
            WHERE oi.order_id = @id", new { id }).ToList();
        return Page();
    }
}
