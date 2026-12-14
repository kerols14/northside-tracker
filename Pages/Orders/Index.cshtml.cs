using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Northside.Data;

namespace Northside.Pages.Orders;

public class IndexModel : PageModel
{
    private readonly Db _db;
    public IndexModel(Db db) => _db = db;

    public List<OrderSummary> Orders { get; private set; } = new();
    public bool ShowAll { get; private set; }

    public void OnGet(bool all = false)
    {
        ShowAll = all;
        using var conn = _db.Open();
        Orders = conn.Query<OrderSummary>(@"
            SELECT o.order_id, c.name AS customer_name, o.status, o.created_at, o.picked_up_at,
                   SUM(oi.quantity) AS item_count,
                   SUM(oi.quantity * oi.unit_price) AS total
            FROM Orders o
            JOIN Customers c   ON c.customer_id = o.customer_id
            JOIN OrderItems oi ON oi.order_id = o.order_id
            WHERE @all = 1 OR o.status <> 'Picked up'
            GROUP BY o.order_id
            ORDER BY o.created_at DESC
            LIMIT 200", new { all = all ? 1 : 0 }).ToList();
    }

    // Moves an order along: Open -> Ready -> Picked up.
    public IActionResult OnPostAdvance(int id)
    {
        using var conn = _db.Open();
        conn.Execute(@"
            UPDATE Orders
            SET status = CASE status WHEN 'Open' THEN 'Ready' ELSE 'Picked up' END,
                picked_up_at = CASE status WHEN 'Ready' THEN datetime('now', 'localtime') ELSE picked_up_at END
            WHERE order_id = @id AND status <> 'Picked up'", new { id });
        return RedirectToPage();
    }
}
