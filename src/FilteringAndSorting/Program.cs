using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== Filtering and Sorting ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// Setup
connection.Execute(@"
    CREATE TABLE Products (
        Id       INTEGER PRIMARY KEY AUTOINCREMENT,
        Name     TEXT    NOT NULL,
        Category TEXT    NOT NULL,
        Price    REAL    NOT NULL,
        Stock    INTEGER NOT NULL,
        Rating   REAL
    );");

connection.Execute(@"
    INSERT INTO Products (Name, Category, Price, Stock, Rating) VALUES
    ('Laptop',        'Electronics', 999.99, 50,  4.5),
    ('Mouse',         'Electronics', 29.99,  200, 4.2),
    ('Desk Chair',    'Furniture',   349.00, 30,  4.7),
    ('Monitor',       'Electronics', 449.99, 75,  4.3),
    ('Notebook',      'Stationery',  5.99,   500, 3.8),
    ('Pen Set',       'Stationery',  12.49,  300, 4.0),
    ('Standing Desk', 'Furniture',   599.00, 20,  4.6),
    ('Webcam',        'Electronics', 89.99,  150, 3.9),
    ('Bookshelf',     'Furniture',   199.00, 40,  4.1),
    ('Stapler',       'Stationery',  8.99,   400, 3.5);");

Console.WriteLine("Seed data loaded (10 products).\n");

// ---------------------------------------------------------------------------
// 1. WHERE — basic filtering
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. WHERE Clause ---\n");

var sql1 = "SELECT Name, Price FROM Products WHERE Price > 100;";
Console.WriteLine($"SQL: {sql1}\n");
foreach (var p in connection.Query(sql1))
    Console.WriteLine($"  {p.Name,-16} ${p.Price:F2}");

// ---------------------------------------------------------------------------
// 2. AND / OR / NOT
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 2. AND / OR / NOT ---\n");

var sql2 = "SELECT Name, Category, Price FROM Products WHERE Category = 'Electronics' AND Price < 100;";
Console.WriteLine($"SQL: {sql2}\n");
foreach (var p in connection.Query(sql2))
    Console.WriteLine($"  {p.Name,-16} {p.Category,-14} ${p.Price:F2}");

var sql2b = "SELECT Name, Category FROM Products WHERE NOT Category = 'Electronics';";
Console.WriteLine($"\nSQL: {sql2b}\n");
foreach (var p in connection.Query(sql2b))
    Console.WriteLine($"  {p.Name,-16} {p.Category}");

// ---------------------------------------------------------------------------
// 3. LIKE — pattern matching
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 3. LIKE Pattern Matching ---\n");

var sql3a = "SELECT Name FROM Products WHERE Name LIKE 'M%';";
Console.WriteLine($"SQL: {sql3a}  (starts with 'M')");
foreach (var p in connection.Query(sql3a))
    Console.WriteLine($"  {p.Name}");

var sql3b = "SELECT Name FROM Products WHERE Name LIKE '%desk%';";
Console.WriteLine($"\nSQL: {sql3b}  (contains 'desk', case-insensitive in SQLite)");
foreach (var p in connection.Query(sql3b))
    Console.WriteLine($"  {p.Name}");

var sql3c = "SELECT Name FROM Products WHERE Name LIKE '___';";
Console.WriteLine($"\nSQL: {sql3c}  (exactly 3 characters)");
foreach (var p in connection.Query(sql3c))
    Console.WriteLine($"  {p.Name}");
if (!connection.Query(sql3c).Any())
    Console.WriteLine("  (no matches)");

// ---------------------------------------------------------------------------
// 4. IN — set membership
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 4. IN Operator ---\n");

var sql4 = "SELECT Name, Category FROM Products WHERE Category IN ('Furniture', 'Stationery');";
Console.WriteLine($"SQL: {sql4}\n");
foreach (var p in connection.Query(sql4))
    Console.WriteLine($"  {p.Name,-16} {p.Category}");

// ---------------------------------------------------------------------------
// 5. BETWEEN — range filtering
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 5. BETWEEN ---\n");

var sql5 = "SELECT Name, Price FROM Products WHERE Price BETWEEN 50 AND 500;";
Console.WriteLine($"SQL: {sql5}\n");
foreach (var p in connection.Query(sql5))
    Console.WriteLine($"  {p.Name,-16} ${p.Price:F2}");

// ---------------------------------------------------------------------------
// 6. ORDER BY — sorting
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 6. ORDER BY ---\n");

var sql6a = "SELECT Name, Price FROM Products ORDER BY Price DESC;";
Console.WriteLine($"SQL: {sql6a}\n");
foreach (var p in connection.Query(sql6a))
    Console.WriteLine($"  {p.Name,-16} ${p.Price:F2}");

var sql6b = "SELECT Name, Category, Price FROM Products ORDER BY Category ASC, Price DESC;";
Console.WriteLine($"\nSQL: {sql6b}\n");
foreach (var p in connection.Query(sql6b))
    Console.WriteLine($"  {p.Name,-16} {p.Category,-14} ${p.Price:F2}");

// ---------------------------------------------------------------------------
// 7. LIMIT / OFFSET — pagination
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 7. LIMIT / OFFSET (Pagination) ---\n");

var pageSize = 3;
for (var page = 0; page < 3; page++)
{
    var offset = page * pageSize;
    var sql7 = $"SELECT Name, Price FROM Products ORDER BY Name LIMIT {pageSize} OFFSET {offset};";
    Console.WriteLine($"Page {page + 1}: {sql7}");
    foreach (var p in connection.Query(sql7))
        Console.WriteLine($"  {p.Name,-16} ${p.Price:F2}");
    Console.WriteLine();
}

// ---------------------------------------------------------------------------
// 8. IS NULL / IS NOT NULL
// ---------------------------------------------------------------------------
Console.WriteLine("--- 8. NULL Checks ---\n");

connection.Execute("INSERT INTO Products (Name, Category, Price, Stock, Rating) VALUES ('Mystery Box', 'Other', 19.99, 10, NULL);");

var sql8 = "SELECT Name, Rating FROM Products WHERE Rating IS NULL;";
Console.WriteLine($"SQL: {sql8}");
foreach (var p in connection.Query(sql8))
    Console.WriteLine($"  {p.Name} — Rating: {p.Rating ?? "NULL"}");

var sql8b = "SELECT COUNT(*) as Total FROM Products WHERE Rating IS NOT NULL;";
Console.WriteLine($"\nSQL: {sql8b}");
var withRating = connection.ExecuteScalar<int>(sql8b);
Console.WriteLine($"  Products with ratings: {withRating}");

Console.WriteLine("\n=== Filtering and Sorting Demo Complete ===");
