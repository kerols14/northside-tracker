# Northside Beans: inventory and order tracker

A small business system for a made-up coffee shop. Staff take pickup orders, the stock manager records deliveries and shelf counts, and the owner sees what needs reordering. Built with C#, ASP.NET Core Razor Pages, SQLite and Dapper.

## What it does

- **Dashboard:** orders waiting for pickup, products at or below their reorder level, and sales for the last 30 days.
- **Orders:** create an order for a customer, move it from Open to Ready to Picked up, and view its items.
- **Products:** add products, retire old ones, record deliveries and shelf recounts, and see each product's stock history.
- **Customers:** add and list customers.

Business rules the app enforces:

1. Selling lowers stock and a delivery raises it.
2. An order can't be saved for more units than are in stock.
3. Every stock change is logged with who made it, when and why.
4. Products at or below their reorder level are flagged.
5. Products are retired, never deleted, so old orders still make sense.

## How to run it

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download) (free). Check it worked by running `dotnet --version` in a terminal.
2. Open a terminal in this folder and run:

   ```
   dotnet run
   ```

3. Open http://localhost:5080 in your browser.

On first run the app creates `northside.db` from `Database/schema.sql` and loads the sample data from `Database/seed.sql` (110 orders from September to December 2026). To start over, stop the app, delete `northside.db` and run it again.

You can open `northside.db` in [DB Browser for SQLite](https://sqlitebrowser.org/) (free) to look at the tables and try your own SQL.

## How it's built

| Folder or file | What it holds |
| --- | --- |
| `Database/schema.sql` | The six tables, their keys and their rules (CHECK constraints) |
| `Database/seed.sql` | Made-up sample data |
| `Data/Db.cs` | Opens database connections and creates the database on first run |
| `Data/Models.cs` | C# classes that match the tables |
| `Pages/` | One page per screen. Each `.cshtml` file is the HTML and its `.cshtml.cs` file is the C# code behind it, including the SQL it runs |
| `Program.cs` | Starts the web app |

The SQL is written out by hand in each page (with Dapper filling C# objects from the results) instead of hidden behind a framework. That way you can read and explain every query.

Two places worth reading closely, because interviewers like to ask about them:

- `Pages/Orders/Create.cshtml.cs`: checks stock, then saves the order, its items, the stock updates and the log entries in **one transaction**, so a failure halfway leaves nothing behind.
- `Pages/Products/Stock.cshtml.cs`: a recount works out the difference between the shelf count and the system's number and logs it, which gives an audit trail.

## Ideas to extend it

- Edit a product's price or reorder level.
- Cancel an order and put its stock back.
- Search and filter the orders list by customer or date.
- Store money as whole cents (INTEGER) instead of REAL to avoid rounding errors.
- Add staff logins with ASP.NET Core Identity.

**Topics:** C# · ASP.NET Core · SQL · database design
