using System.ComponentModel.DataAnnotations;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Northside.Data;

namespace Northside.Pages.Customers;

public class IndexModel : PageModel
{
    private readonly Db _db;
    public IndexModel(Db db) => _db = db;

    public List<Customer> Customers { get; private set; } = new();

    [BindProperty]
    public CustomerInput Input { get; set; } = new();

    public class CustomerInput
    {
        [Required] public string Name { get; set; } = "";
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }

    public void OnGet() => Load();

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            Load();
            return Page();
        }

        using var conn = _db.Open();
        conn.Execute("INSERT INTO Customers (name, phone, email) VALUES (@Name, @Phone, @Email)", Input);
        TempData["Message"] = $"Added {Input.Name}.";
        return RedirectToPage();
    }

    private void Load()
    {
        using var conn = _db.Open();
        Customers = conn.Query<Customer>("SELECT * FROM Customers ORDER BY name").ToList();
    }
}
