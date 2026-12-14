using Northside.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();

// The whole database is one file next to the project: northside.db.
// Delete it and restart the app to start over with fresh sample data.
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "northside.db");
builder.Services.AddSingleton(new Db($"Data Source={dbPath}"));

// Lets Dapper map SQL columns like stock_qty to C# properties like StockQty.
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

var app = builder.Build();

DbSetup.EnsureCreated(dbPath, Path.Combine(app.Environment.ContentRootPath, "Database"));

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();
