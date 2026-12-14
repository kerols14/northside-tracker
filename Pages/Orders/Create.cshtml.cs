using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Northside.Data;

namespace Northside.Pages.Orders;

public class CreateModel : PageModel
{
    private const int LineSlots = 4;
    private readonly Db _db;
    public CreateModel(Db db) => _db = db;

    public List<Customer> Customers { get; private set; } = new();
    public List<Product> Products { get; private set; } = new();

    [BindProperty] public int CustomerId { get; set; }
    [BindProperty] public List<LineInput> Lines { get; set; } = new();

    public class LineInput
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public void OnGet()
    {
        Load();
        Lines = Enumerable.Range(0, LineSlots).Select(_ => new LineInput { Quantity = 1 }).ToList();
    }

    public IActionResult OnPost()
    {
        Load();
        while (Lines.Count < LineSlots) Lines.Add(new LineInput { Quantity = 1 });

        // Combine the lines the user filled in (same product twice becomes one line).
        var wanted = Lines
            .Where(l => l.ProductId > 0 && l.Quantity > 0)
            .GroupBy(l => l.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(l => l.Quantity) })
            .ToList();

        if (wanted.Count == 0)
            ModelState.AddModelError("", "Add at least one product with a quantity.");

        // Rule 2: an order can't be saved for more units than are in stock.
        foreach (var w in wanted)
        {
            var product = Products.FirstOrDefault(p => p.ProductId == w.ProductId);
            if (product is null)
                ModelState.AddModelError("", "One of the products is no longer sold.");
            else if (w.Quantity > product.StockQty)
                ModelState.AddModelError("", $"Only {product.StockQty} of {product.Name} in stock.");
        }

        if (!ModelState.IsValid) return Page();

        // Rule 1 and 3: the order, its items, the stock updates and the log entries
        // are saved in one transaction, so a failure halfway leaves nothing behind.
        using var conn = _db.Open();
        using var tx = conn.BeginTransaction();

        var orderId = conn.ExecuteScalar<long>(@"
            INSERT INTO Orders (customer_id, status) VALUES (@CustomerId, 'Open');
            SELECT last_insert_rowid();", new { CustomerId }, tx);

        foreach (var w in wanted)
        {
            var product = Products.First(p => p.ProductId == w.ProductId);
            conn.Execute(@"
                INSERT INTO OrderItems (order_id, product_id, quantity, unit_price)
                VALUES (@orderId, @ProductId, @Quantity, @UnitPrice)",
                new { orderId, w.ProductId, w.Quantity, product.UnitPrice }, tx);
            conn.Execute("UPDATE Products SET stock_qty = stock_qty - @Quantity WHERE product_id = @ProductId",
                new { w.ProductId, w.Quantity }, tx);
            conn.Execute(@"
                INSERT INTO StockChanges (product_id, qty_change, reason, changed_by)
                VALUES (@ProductId, @change, 'Sale', 'Cashier')",
                new { w.ProductId, change = -w.Quantity }, tx);
        }

        tx.Commit();
        TempData["Message"] = $"Order {orderId} saved.";
        return RedirectToPage("Details", new { id = orderId });
    }

    private void Load()
    {
        using var conn = _db.Open();
        Customers = conn.Query<Customer>("SELECT * FROM Customers ORDER BY name").ToList();
        Products = conn.Query<Product>(
            "SELECT * FROM Products WHERE is_active = 1 ORDER BY category, name").ToList();
    }
}
