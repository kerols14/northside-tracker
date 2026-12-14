using System.ComponentModel.DataAnnotations;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Northside.Data;

namespace Northside.Pages.Products;

public class CreateModel : PageModel
{
    private readonly Db _db;
    public CreateModel(Db db) => _db = db;

    public List<Supplier> Suppliers { get; private set; } = new();

    [BindProperty]
    public ProductInput Input { get; set; } = new();

    public class ProductInput
    {
        [Required] public string Name { get; set; } = "";
        [Required] public string Category { get; set; } = "";
        public int SupplierId { get; set; }
        [Range(0, 10000)] public double UnitPrice { get; set; }
        [Range(0, 1000)] public int ReorderLevel { get; set; } = 5;
    }

    public void OnGet() => LoadSuppliers();

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            LoadSuppliers();
            return Page();
        }

        using var conn = _db.Open();
        conn.Execute(@"
            INSERT INTO Products (supplier_id, name, category, unit_price, stock_qty, reorder_level, is_active)
            VALUES (@SupplierId, @Name, @Category, @UnitPrice, 0, @ReorderLevel, 1)", Input);

        TempData["Message"] = $"Added {Input.Name}.";
        return RedirectToPage("Index");
    }

    private void LoadSuppliers()
    {
        using var conn = _db.Open();
        Suppliers = conn.Query<Supplier>("SELECT * FROM Suppliers ORDER BY name").ToList();
    }
}
