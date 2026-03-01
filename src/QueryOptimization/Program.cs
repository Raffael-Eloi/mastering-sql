using Dapper;
using Microsoft.Data.Sqlite;
using System.Diagnostics;

Console.WriteLine("=== Query Optimization ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// Setup — create tables with enough data for meaningful analysis
connection.Execute(@"
    CREATE TABLE Categories (
        Id   INTEGER PRIMARY KEY AUTOINCREMENT,
        Name TEXT    NOT NULL
    );

    CREATE TABLE Products (
        Id         INTEGER PRIMARY KEY AUTOINCREMENT,
        Name       TEXT    NOT NULL,
        CategoryId INTEGER NOT NULL,
        Price      REAL    NOT NULL,
        Stock      INTEGER NOT NULL,
        FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
    );

    CREATE TABLE Orders (
        Id         INTEGER PRIMARY KEY AUTOINCREMENT,
        ProductId  INTEGER NOT NULL,
        CustomerId INTEGER NOT NULL,
        Quantity   INTEGER NOT NULL,
        OrderDate  TEXT    NOT NULL,
        FOREIGN KEY (ProductId) REFERENCES Products(Id)
    );

    INSERT INTO Categories (Name) VALUES ('Electronics'), ('Furniture'), ('Stationery'), ('Clothing'), ('Food');");

// Insert 2000 products
for (var i = 1; i <= 2000; i++)
{
    connection.Execute(
        "INSERT INTO Products (Name, CategoryId, Price, Stock) VALUES (@Name, @CatId, @Price, @Stock);",
        new { Name = $"Product-{i}", CatId = (i % 5) + 1, Price = 5.0 + (i % 200) * 2.5, Stock = i % 300 });
}

// Insert 5000 orders
for (var i = 1; i <= 5000; i++)
{
    connection.Execute(
        "INSERT INTO Orders (ProductId, CustomerId, Quantity, OrderDate) VALUES (@ProdId, @CustId, @Qty, @Date);",
        new { ProdId = (i % 2000) + 1, CustId = (i % 100) + 1, Qty = (i % 10) + 1, Date = $"2024-{(i % 12) + 1:D2}-{(i % 28) + 1:D2}" });
}

Console.WriteLine("Seed data: 5 categories, 2,000 products, 5,000 orders.\n");

// ---------------------------------------------------------------------------
// 1. EXPLAIN QUERY PLAN — Understanding Query Execution
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. EXPLAIN QUERY PLAN ---\n");

void ShowPlan(string label, string sql)
{
    Console.WriteLine($"  [{label}]");
    Console.WriteLine($"  SQL: {sql}");
    Console.WriteLine("  Plan:");
    foreach (var row in connection.Query($"EXPLAIN QUERY PLAN {sql}"))
        Console.WriteLine($"    {row.detail}");
    Console.WriteLine();
}

ShowPlan("Full Table Scan", "SELECT * FROM Products WHERE Price > 400;");
ShowPlan("Primary Key Lookup", "SELECT * FROM Products WHERE Id = 42;");

// ---------------------------------------------------------------------------
// 2. Index Strategies — Before and After
// ---------------------------------------------------------------------------
Console.WriteLine("--- 2. Index Impact on Query Plans ---\n");

var querySql = "SELECT * FROM Products WHERE CategoryId = 1 AND Price > 100;";

ShowPlan("Before Index", querySql);

connection.Execute("CREATE INDEX idx_products_cat_price ON Products(CategoryId, Price);");
Console.WriteLine("  Created composite index: idx_products_cat_price(CategoryId, Price)\n");

ShowPlan("After Index", querySql);

// ---------------------------------------------------------------------------
// 3. Covering Index
// ---------------------------------------------------------------------------
Console.WriteLine("--- 3. Covering Index ---");
Console.WriteLine("A covering index contains all columns needed by the query — no table lookup.\n");

var coveringSql = "SELECT Name, Price FROM Products WHERE CategoryId = 2 ORDER BY Price;";
ShowPlan("Non-Covering (needs table access)", coveringSql);

connection.Execute("CREATE INDEX idx_products_covering ON Products(CategoryId, Price, Name);");
Console.WriteLine("  Created covering index: idx_products_covering(CategoryId, Price, Name)\n");
ShowPlan("Covering Index", coveringSql);

// ---------------------------------------------------------------------------
// 4. JOIN Optimization
// ---------------------------------------------------------------------------
Console.WriteLine("--- 4. JOIN Optimization ---\n");

var joinSql = @"SELECT p.Name, c.Name AS Category, COUNT(o.Id) AS OrderCount
    FROM Products p
    JOIN Categories c ON p.CategoryId = c.Id
    JOIN Orders o ON o.ProductId = p.Id
    GROUP BY p.Name, c.Name
    HAVING OrderCount > 3
    LIMIT 5;";

ShowPlan("JOIN without order index", joinSql);

connection.Execute("CREATE INDEX idx_orders_productid ON Orders(ProductId);");
Console.WriteLine("  Created index: idx_orders_productid(ProductId)\n");
ShowPlan("JOIN with order index", joinSql);

// ---------------------------------------------------------------------------
// 5. N+1 Problem
// ---------------------------------------------------------------------------
Console.WriteLine("--- 5. The N+1 Query Problem ---\n");

Console.WriteLine("  BAD: N+1 Pattern (1 query for categories + N queries for products)\n");

var sw = Stopwatch.StartNew();
var categories = connection.Query<(int Id, string Name)>("SELECT Id, Name FROM Categories;");
var n1Count = 1;
foreach (var cat in categories)
{
    connection.Query("SELECT Name, Price FROM Products WHERE CategoryId = @CatId LIMIT 2;", new { CatId = cat.Id });
    n1Count++;
}
sw.Stop();
Console.WriteLine($"  N+1 approach: {n1Count} queries executed in {sw.ElapsedMilliseconds}ms\n");

Console.WriteLine("  GOOD: Single JOIN query\n");

sw.Restart();
var joinResult = connection.Query(@"
    SELECT c.Name AS Category, p.Name AS Product, p.Price
    FROM Categories c
    JOIN Products p ON p.CategoryId = c.Id
    ORDER BY c.Name, p.Price DESC;");
sw.Stop();
Console.WriteLine($"  Single JOIN: 1 query, {joinResult.Count()} rows in {sw.ElapsedMilliseconds}ms\n");

// ---------------------------------------------------------------------------
// 6. SELECT * vs Specific Columns
// ---------------------------------------------------------------------------
Console.WriteLine("--- 6. SELECT * vs Specific Columns ---\n");

ShowPlan("SELECT * (all columns)", "SELECT * FROM Products WHERE CategoryId = 1 LIMIT 10;");
ShowPlan("SELECT specific columns", "SELECT Name, Price FROM Products WHERE CategoryId = 1 LIMIT 10;");

Console.WriteLine("  Tip: SELECT * fetches all columns, preventing covering index usage.");
Console.WriteLine("  Always select only the columns you need.\n");

// ---------------------------------------------------------------------------
// 7. Subquery vs JOIN Performance
// ---------------------------------------------------------------------------
Console.WriteLine("--- 7. Subquery vs JOIN ---\n");

var subquerySql = @"SELECT Name, Price FROM Products
    WHERE CategoryId IN (SELECT Id FROM Categories WHERE Name = 'Electronics');";

var joinEquivSql = @"SELECT p.Name, p.Price FROM Products p
    JOIN Categories c ON p.CategoryId = c.Id
    WHERE c.Name = 'Electronics';";

ShowPlan("Subquery approach", subquerySql);
ShowPlan("JOIN approach", joinEquivSql);

Console.WriteLine("  In many databases, the optimizer rewrites IN subqueries as JOINs.");
Console.WriteLine("  When in doubt, use EXPLAIN QUERY PLAN to compare.\n");

// ---------------------------------------------------------------------------
// 8. LIMIT for Early Termination
// ---------------------------------------------------------------------------
Console.WriteLine("--- 8. LIMIT for Early Termination ---\n");

ShowPlan("Without LIMIT", "SELECT * FROM Orders ORDER BY OrderDate DESC;");
ShowPlan("With LIMIT", "SELECT * FROM Orders ORDER BY OrderDate DESC LIMIT 10;");

Console.WriteLine("  Tip: LIMIT can allow the optimizer to stop early instead of sorting all rows.");

// ---------------------------------------------------------------------------
// 9. Optimization Checklist
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 9. Optimization Checklist ---\n");

Console.WriteLine("  1. Use EXPLAIN QUERY PLAN to understand how queries execute.");
Console.WriteLine("  2. Create indexes on columns used in WHERE, JOIN, and ORDER BY.");
Console.WriteLine("  3. Prefer composite indexes that match your query patterns.");
Console.WriteLine("  4. Use covering indexes to avoid table lookups.");
Console.WriteLine("  5. Avoid SELECT * — select only needed columns.");
Console.WriteLine("  6. Fix N+1 problems by using JOINs or batch queries.");
Console.WriteLine("  7. Use LIMIT for pagination and top-N queries.");
Console.WriteLine("  8. Avoid functions on indexed columns in WHERE (breaks index usage).");
Console.WriteLine("  9. Keep statistics up-to-date (ANALYZE in SQLite).");

Console.WriteLine("\n=== Query Optimization Demo Complete ===");
