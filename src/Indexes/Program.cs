using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== Indexes ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// Setup — create a larger table to make index effects visible
connection.Execute(@"
    CREATE TABLE Products (
        Id       INTEGER PRIMARY KEY AUTOINCREMENT,
        Name     TEXT    NOT NULL,
        Category TEXT    NOT NULL,
        Price    REAL    NOT NULL,
        Stock    INTEGER NOT NULL,
        Sku      TEXT    NOT NULL
    );");

// Insert 1000 rows for meaningful query plan analysis
for (var i = 1; i <= 1000; i++)
{
    connection.Execute(
        "INSERT INTO Products (Name, Category, Price, Stock, Sku) VALUES (@Name, @Category, @Price, @Stock, @Sku);",
        new
        {
            Name = $"Product {i}",
            Category = (i % 5) switch { 0 => "Electronics", 1 => "Furniture", 2 => "Stationery", 3 => "Clothing", _ => "Food" },
            Price = 10.0 + (i % 100) * 5.5,
            Stock = i % 200,
            Sku = $"SKU-{i:D5}"
        });
}

Console.WriteLine("Inserted 1,000 products.\n");

// ---------------------------------------------------------------------------
// 1. Query without index — EXPLAIN QUERY PLAN
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. Query Plan WITHOUT Index ---\n");

var sql1 = "SELECT * FROM Products WHERE Category = 'Electronics' AND Price > 100;";
Console.WriteLine($"SQL: {sql1}");
Console.WriteLine("EXPLAIN QUERY PLAN:");
var plan1 = connection.Query("EXPLAIN QUERY PLAN " + sql1);
foreach (var row in plan1)
    Console.WriteLine($"  {row.detail}");

// ---------------------------------------------------------------------------
// 2. Single-column index
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 2. Single-Column Index ---\n");

var createIdx1 = "CREATE INDEX idx_products_category ON Products(Category);";
Console.WriteLine($"SQL: {createIdx1}");
connection.Execute(createIdx1);

Console.WriteLine("\nQuery plan AFTER index on Category:");
var plan2 = connection.Query("EXPLAIN QUERY PLAN " + sql1);
foreach (var row in plan2)
    Console.WriteLine($"  {row.detail}");

// ---------------------------------------------------------------------------
// 3. Composite (multi-column) index
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 3. Composite Index ---\n");

var createIdx2 = "CREATE INDEX idx_products_category_price ON Products(Category, Price);";
Console.WriteLine($"SQL: {createIdx2}");
connection.Execute(createIdx2);

Console.WriteLine("\nQuery plan with composite index (Category, Price):");
var plan3 = connection.Query("EXPLAIN QUERY PLAN " + sql1);
foreach (var row in plan3)
    Console.WriteLine($"  {row.detail}");

// ---------------------------------------------------------------------------
// 4. UNIQUE index
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 4. UNIQUE Index ---\n");

var createIdx3 = "CREATE UNIQUE INDEX idx_products_sku ON Products(Sku);";
Console.WriteLine($"SQL: {createIdx3}");
connection.Execute(createIdx3);

var sqlSku = "SELECT Name, Sku FROM Products WHERE Sku = 'SKU-00500';";
Console.WriteLine($"\nSQL: {sqlSku}");
Console.WriteLine("EXPLAIN QUERY PLAN:");
var plan4 = connection.Query("EXPLAIN QUERY PLAN " + sqlSku);
foreach (var row in plan4)
    Console.WriteLine($"  {row.detail}");

var found = connection.QuerySingle(sqlSku);
Console.WriteLine($"  Result: {found.Name} ({found.Sku})");

// ---------------------------------------------------------------------------
// 5. Listing all indexes
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 5. Listing All Indexes ---\n");

var indexList = connection.Query("SELECT name, tbl_name FROM sqlite_master WHERE type = 'index' ORDER BY tbl_name, name;");
Console.WriteLine($"  {"Index Name",-40} {"Table"}");
Console.WriteLine($"  {new string('-', 56)}");
foreach (var idx in indexList)
    Console.WriteLine($"  {idx.name,-40} {idx.tbl_name}");

// ---------------------------------------------------------------------------
// 6. Index usage for ORDER BY
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 6. Index for ORDER BY ---\n");

var sqlOrder = "SELECT Name, Price FROM Products ORDER BY Category, Price LIMIT 5;";
Console.WriteLine($"SQL: {sqlOrder}");
Console.WriteLine("EXPLAIN QUERY PLAN:");
var plan6 = connection.Query("EXPLAIN QUERY PLAN " + sqlOrder);
foreach (var row in plan6)
    Console.WriteLine($"  {row.detail}");

// ---------------------------------------------------------------------------
// 7. Partial index (SQLite supports WHERE clause in index)
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 7. Partial Index ---\n");

var createPartial = "CREATE INDEX idx_products_expensive ON Products(Price) WHERE Price > 200;";
Console.WriteLine($"SQL: {createPartial}");
connection.Execute(createPartial);

var sqlExpensive = "SELECT Name, Price FROM Products WHERE Price > 200 ORDER BY Price DESC LIMIT 5;";
Console.WriteLine($"\nSQL: {sqlExpensive}");
Console.WriteLine("EXPLAIN QUERY PLAN:");
var plan7 = connection.Query("EXPLAIN QUERY PLAN " + sqlExpensive);
foreach (var row in plan7)
    Console.WriteLine($"  {row.detail}");

foreach (var r in connection.Query(sqlExpensive))
    Console.WriteLine($"  {r.Name,-16} ${r.Price:F2}");

// ---------------------------------------------------------------------------
// 8. Dropping an index
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 8. Dropping an Index ---\n");

var dropSql = "DROP INDEX IF EXISTS idx_products_category;";
Console.WriteLine($"SQL: {dropSql}");
connection.Execute(dropSql);
Console.WriteLine("Index 'idx_products_category' dropped.");

var remainingIndexes = connection.Query<string>(
    "SELECT name FROM sqlite_master WHERE type = 'index' AND tbl_name = 'Products' ORDER BY name;");
Console.WriteLine("Remaining indexes: " + string.Join(", ", remainingIndexes));

Console.WriteLine("\n=== Indexes Demo Complete ===");
