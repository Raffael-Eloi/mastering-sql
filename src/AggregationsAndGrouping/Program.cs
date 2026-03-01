using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== Aggregations and Grouping ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// Setup
connection.Execute(@"
    CREATE TABLE Orders (
        Id         INTEGER PRIMARY KEY AUTOINCREMENT,
        Customer   TEXT    NOT NULL,
        Product    TEXT    NOT NULL,
        Category   TEXT    NOT NULL,
        Quantity   INTEGER NOT NULL,
        UnitPrice  REAL    NOT NULL,
        OrderDate  TEXT    NOT NULL
    );

    INSERT INTO Orders (Customer, Product, Category, Quantity, UnitPrice, OrderDate) VALUES
    ('Alice', 'Laptop',    'Electronics', 1,  999.99, '2024-01-15'),
    ('Alice', 'Mouse',     'Electronics', 2,  29.99,  '2024-01-15'),
    ('Bob',   'Desk Chair','Furniture',   1,  349.00, '2024-02-10'),
    ('Bob',   'Monitor',   'Electronics', 2,  449.99, '2024-02-10'),
    ('Carol', 'Notebook',  'Stationery',  10, 5.99,   '2024-03-05'),
    ('Carol', 'Pen Set',   'Stationery',  3,  12.49,  '2024-03-05'),
    ('Alice', 'Webcam',    'Electronics', 1,  89.99,  '2024-03-20'),
    ('Dave',  'Laptop',    'Electronics', 1,  999.99, '2024-04-01'),
    ('Dave',  'Desk Chair','Furniture',   2,  349.00, '2024-04-01'),
    ('Eve',   'Monitor',   'Electronics', 1,  449.99, '2024-04-15'),
    ('Eve',   'Notebook',  'Stationery',  5,  5.99,   '2024-04-15'),
    ('Alice', 'Laptop',    'Electronics', 1,  999.99, '2024-05-01');");

Console.WriteLine("Seed data loaded (12 orders).\n");

// ---------------------------------------------------------------------------
// 1. COUNT
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. COUNT ---\n");

var sql1a = "SELECT COUNT(*) AS TotalOrders FROM Orders;";
Console.WriteLine($"SQL: {sql1a}");
Console.WriteLine($"  Total orders: {connection.ExecuteScalar<int>(sql1a)}\n");

var sql1b = "SELECT COUNT(DISTINCT Customer) AS UniqueCustomers FROM Orders;";
Console.WriteLine($"SQL: {sql1b}");
Console.WriteLine($"  Unique customers: {connection.ExecuteScalar<int>(sql1b)}\n");

// ---------------------------------------------------------------------------
// 2. SUM
// ---------------------------------------------------------------------------
Console.WriteLine("--- 2. SUM ---\n");

var sql2 = "SELECT SUM(Quantity * UnitPrice) AS TotalRevenue FROM Orders;";
Console.WriteLine($"SQL: {sql2}");
Console.WriteLine($"  Total revenue: ${connection.ExecuteScalar<double>(sql2):F2}\n");

// ---------------------------------------------------------------------------
// 3. AVG
// ---------------------------------------------------------------------------
Console.WriteLine("--- 3. AVG ---\n");

var sql3 = "SELECT AVG(UnitPrice) AS AvgPrice FROM Orders;";
Console.WriteLine($"SQL: {sql3}");
Console.WriteLine($"  Average unit price: ${connection.ExecuteScalar<double>(sql3):F2}\n");

// ---------------------------------------------------------------------------
// 4. MIN / MAX
// ---------------------------------------------------------------------------
Console.WriteLine("--- 4. MIN / MAX ---\n");

var sql4 = "SELECT MIN(UnitPrice) AS Cheapest, MAX(UnitPrice) AS MostExpensive FROM Orders;";
Console.WriteLine($"SQL: {sql4}");
var minmax = connection.QuerySingle(sql4);
Console.WriteLine($"  Cheapest: ${minmax.Cheapest:F2}, Most expensive: ${minmax.MostExpensive:F2}\n");

// ---------------------------------------------------------------------------
// 5. GROUP BY
// ---------------------------------------------------------------------------
Console.WriteLine("--- 5. GROUP BY ---\n");

var sql5 = @"
    SELECT Category,
           COUNT(*)               AS OrderCount,
           SUM(Quantity * UnitPrice) AS Revenue
    FROM Orders
    GROUP BY Category;";

Console.WriteLine($"SQL:{sql5}");
Console.WriteLine($"  {"Category",-14} {"Orders",-8} {"Revenue"}");
Console.WriteLine($"  {new string('-', 36)}");
foreach (var r in connection.Query(sql5))
    Console.WriteLine($"  {r.Category,-14} {r.OrderCount,-8} ${r.Revenue:F2}");

// ---------------------------------------------------------------------------
// 6. GROUP BY with multiple columns
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 6. GROUP BY Multiple Columns ---\n");

var sql6 = @"
    SELECT Customer, Category, SUM(Quantity * UnitPrice) AS Spent
    FROM Orders
    GROUP BY Customer, Category
    ORDER BY Customer, Spent DESC;";

Console.WriteLine($"SQL:{sql6}");
Console.WriteLine($"  {"Customer",-10} {"Category",-14} {"Spent"}");
Console.WriteLine($"  {new string('-', 36)}");
foreach (var r in connection.Query(sql6))
    Console.WriteLine($"  {r.Customer,-10} {r.Category,-14} ${r.Spent:F2}");

// ---------------------------------------------------------------------------
// 7. HAVING — filter groups
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 7. HAVING ---\n");

var sql7 = @"
    SELECT Customer, SUM(Quantity * UnitPrice) AS TotalSpent
    FROM Orders
    GROUP BY Customer
    HAVING TotalSpent > 500
    ORDER BY TotalSpent DESC;";

Console.WriteLine($"SQL:{sql7}");
Console.WriteLine("  Customers who spent more than $500:\n");
Console.WriteLine($"  {"Customer",-10} {"TotalSpent"}");
Console.WriteLine($"  {new string('-', 24)}");
foreach (var r in connection.Query(sql7))
    Console.WriteLine($"  {r.Customer,-10} ${r.TotalSpent:F2}");

// ---------------------------------------------------------------------------
// 8. WHERE vs HAVING
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 8. WHERE vs HAVING ---\n");

var sql8 = @"
    SELECT Category, COUNT(*) AS OrderCount, SUM(Quantity * UnitPrice) AS Revenue
    FROM Orders
    WHERE UnitPrice > 20          -- WHERE filters individual rows BEFORE grouping
    GROUP BY Category
    HAVING Revenue > 500;         -- HAVING filters groups AFTER aggregation";

Console.WriteLine($"SQL:{sql8}");
Console.WriteLine($"\n  {"Category",-14} {"Orders",-8} {"Revenue"}");
Console.WriteLine($"  {new string('-', 36)}");
foreach (var r in connection.Query(sql8))
    Console.WriteLine($"  {r.Category,-14} {r.OrderCount,-8} ${r.Revenue:F2}");

Console.WriteLine("\n  WHERE: filters rows before grouping (operates on raw data).");
Console.WriteLine("  HAVING: filters groups after aggregation (operates on aggregate results).");

Console.WriteLine("\n=== Aggregations and Grouping Demo Complete ===");
