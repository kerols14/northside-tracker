using System.ComponentModel.DataAnnotations;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Northside.Data;

namespace Northside.Pages.Products;

public class StockModel : PageModel
{
    private readonly Db _db;
    public StockModel(Db db) => _db = db;

    public Product Product { get; private set; } = new();
    public List<StockChange> History { get; private set; } = new();

    [BindProperty]
    public StockInput Input { get; set; } = new();

    public class StockInput
    {
        public string Reason { get; set; } = "Delivery";
        [Range(0, 100000)] public int Quantity { get; set; }
        [Required] public string ChangedBy { get; set; } = "";
    }

    public IActionResult OnGet(int id)
    {
        return Load(id) ? Page() : NotFound();
    }

    public IActionResult OnPost(int id)
    {
        if (!Load(id)) return NotFound();
        if (Input.Reason != "Delivery" && Input.Reason != "Recount")
            ModelState.AddModelError("", "Pick a reason.");
        if (!ModelState.IsValid) return Page();

        // A delivery adds the quantity. A recount sets stock to the counted number,
        // so the change is the difference between the count and what the system thought.
        int change = Input.Reason == "Delivery" ? Input.Quantity : Input.Quantity - Product.StockQty;
        if (change == 0)
        {
            TempData["Message"] = "Nothing changed: the count matches the system.";
            return RedirectToPage(new { id });
        }

        // Rule 3: the stock update and its log entry are saved together, or not at all.
        using var conn = _db.Open();
        using var tx = conn.BeginTransaction();
        conn.Execute("UPDATE Products SET stock_qty = stock_qty + @change WHERE product_id = @id",
            new { change, id }, tx);
        conn.Execute(@"
            INSERT INTO StockChanges (product_id, qty_change, reason, changed_by)
            VALUES (@id, @change, @Reason, @ChangedBy)",
            new { id, change, Input.Reason, Input.ChangedBy }, tx);
        tx.Commit();

        TempData["Message"] = $"Stock updated by {change:+#;-#}.";
        return RedirectToPage(new { id });
    }

    private bool Load(int id)
    {
        using var conn = _db.Open();
        var product = conn.QuerySingleOrDefault<Product>(@"
            SELECT p.*, s.name AS supplier_name
            FROM Products p
            JOIN Suppliers s ON s.supplier_id = p.supplier_id
            WHERE p.product_id = @id", new { id });
        if (product is null) return false;

        Product = product;
        History = conn.Query<StockChange>(@"
            SELECT change_id, qty_change, reason, changed_by, changed_at
            FROM StockChanges
            WHERE product_id = @id
            ORDER BY changed_at DESC, change_id DESC
            LIMIT 50", new { id }).ToList();
        return true;
    }
}
