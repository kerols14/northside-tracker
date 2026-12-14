using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Northside.Data;

namespace Northside.Pages.Products;

public class IndexModel : PageModel
{
    private readonly Db _db;
    public IndexModel(Db db) => _db = db;

    public List<Product> Products { get; private set; } = new();

    public void OnGet()
    {
        using var conn = _db.Open();
        Products = conn.Query<Product>(@"
            SELECT p.*, s.name AS supplier_name
            FROM Products p
            JOIN Suppliers s ON s.supplier_id = p.supplier_id
            WHERE p.is_active = 1
            ORDER BY p.category, p.name").ToList();
    }

    // Rule 5: retire a product instead of deleting it, so old orders still make sense.
    public IActionResult OnPostRetire(int id)
    {
        using var conn = _db.Open();
        conn.Execute("UPDATE Products SET is_active = 0 WHERE product_id = @id", new { id });
        TempData["Message"] = "Product retired. It no longer shows on the order screen.";
        return RedirectToPage();
    }
}
