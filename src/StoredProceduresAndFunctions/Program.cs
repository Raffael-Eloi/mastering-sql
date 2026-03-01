using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== Stored Procedures & Functions (SQLite Alternatives) ===\n");
Console.WriteLine("SQLite does not support stored procedures or user-defined SQL functions.");
Console.WriteLine("Instead, we demonstrate parameterized queries and C#-registered custom functions.\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// Setup
connection.Execute(@"
    CREATE TABLE Products (
        Id       INTEGER PRIMARY KEY AUTOINCREMENT,
        Name     TEXT    NOT NULL,
        Category TEXT    NOT NULL,
        Price    REAL    NOT NULL,
        Stock    INTEGER NOT NULL
    );

    INSERT INTO Products (Name, Category, Price, Stock) VALUES
    ('Laptop',      'Electronics', 999.99,  50),
    ('Mouse',       'Electronics', 29.99,   200),
    ('Desk Chair',  'Furniture',   349.00,  30),
    ('Monitor',     'Electronics', 449.99,  75),
    ('Notebook',    'Stationery',  5.99,    500),
    ('Standing Desk','Furniture',  599.00,  20);");

Console.WriteLine("Seed data loaded.\n");

// ---------------------------------------------------------------------------
// 1. Parameterized Queries (replaces stored procedures)
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. Parameterized Queries ---");
Console.WriteLine("Parameterized queries prevent SQL injection and act like reusable stored procedures.\n");

// Simulating a "stored procedure" as a reusable method
IEnumerable<dynamic> GetProductsByCategory(SqliteConnection conn, string category, double? minPrice = null)
{
    var sql = "SELECT Name, Price, Stock FROM Products WHERE Category = @Category";
    if (minPrice.HasValue)
        sql += " AND Price >= @MinPrice";
    sql += " ORDER BY Price;";

    Console.WriteLine($"  SQL: {sql}");
    Console.WriteLine($"  Params: Category={category}, MinPrice={minPrice}\n");

    return conn.Query(sql, new { Category = category, MinPrice = minPrice });
}

Console.WriteLine("Call 1: GetProductsByCategory('Electronics')");
foreach (var p in GetProductsByCategory(connection, "Electronics"))
    Console.WriteLine($"  {p.Name,-16} ${p.Price:F2}  (Stock: {p.Stock})");

Console.WriteLine("\nCall 2: GetProductsByCategory('Electronics', minPrice: 100)");
foreach (var p in GetProductsByCategory(connection, "Electronics", minPrice: 100))
    Console.WriteLine($"  {p.Name,-16} ${p.Price:F2}  (Stock: {p.Stock})");

// ---------------------------------------------------------------------------
// 2. Parameterized INSERT/UPDATE (simulating CRUD procedures)
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 2. Parameterized CRUD Operations ---\n");

long InsertProduct(SqliteConnection conn, string name, string category, double price, int stock)
{
    var sql = @"INSERT INTO Products (Name, Category, Price, Stock) VALUES (@Name, @Category, @Price, @Stock);
                SELECT last_insert_rowid();";
    Console.WriteLine($"  InsertProduct('{name}', '{category}', {price}, {stock})");
    return conn.ExecuteScalar<long>(sql, new { Name = name, Category = category, Price = price, Stock = stock });
}

int UpdatePrice(SqliteConnection conn, int id, double newPrice)
{
    var sql = "UPDATE Products SET Price = @Price WHERE Id = @Id;";
    Console.WriteLine($"  UpdatePrice(Id={id}, NewPrice={newPrice})");
    return conn.Execute(sql, new { Id = id, Price = newPrice });
}

var newId = InsertProduct(connection, "Keyboard", "Electronics", 79.99, 120);
Console.WriteLine($"  Inserted with Id = {newId}\n");

var updated = UpdatePrice(connection, (int)newId, 69.99);
Console.WriteLine($"  Updated {updated} row(s)\n");

// ---------------------------------------------------------------------------
// 3. Custom SQLite Functions (registered from C#)
// ---------------------------------------------------------------------------
Console.WriteLine("--- 3. Custom SQLite Functions (C# Registered) ---\n");

// Register a scalar function: calculate discount price
connection.CreateFunction("discount", (double price, double pct) => Math.Round(price * (1 - pct / 100), 2));
Console.WriteLine("Registered function: discount(price, percentage)");

var discountSql = "SELECT Name, Price, discount(Price, 15) AS DiscountedPrice FROM Products WHERE Category = 'Electronics';";
Console.WriteLine($"\nSQL: {discountSql}\n");
Console.WriteLine($"  {"Name",-16} {"Original",-10} {"15% Off"}");
Console.WriteLine($"  {new string('-', 36)}");
foreach (var p in connection.Query(discountSql))
    Console.WriteLine($"  {p.Name,-16} ${p.Price,-9:F2} ${p.DiscountedPrice:F2}");

// ---------------------------------------------------------------------------
// 4. Custom aggregate function
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 4. Custom Aggregate Function ---\n");

// Register a custom aggregate: median (simplified — works for sorted groups)
connection.CreateAggregate(
    "string_agg_custom",
    "",
    (string accumulator, string value, string separator) =>
        accumulator == "" ? value : accumulator + separator + value,
    accumulated => accumulated);

Console.WriteLine("Registered aggregate: string_agg_custom(value, separator)");

var aggSql = "SELECT Category, string_agg_custom(Name, ', ') AS Products FROM Products GROUP BY Category;";
Console.WriteLine($"\nSQL: {aggSql}\n");
foreach (var r in connection.Query(aggSql))
    Console.WriteLine($"  {r.Category,-14} {r.Products}");

// ---------------------------------------------------------------------------
// 5. Custom function with NULL handling
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 5. Custom Function with NULL Handling ---\n");

connection.CreateFunction("safe_divide", (double? a, double? b) =>
{
    if (a == null || b == null || b == 0) return (double?)null;
    return Math.Round(a.Value / b.Value, 4);
});

Console.WriteLine("Registered function: safe_divide(a, b) — returns NULL on division by zero.\n");

var divideSql = @"
    SELECT Name, Price, Stock,
           safe_divide(Price, Stock) AS PricePerUnit
    FROM Products
    ORDER BY PricePerUnit DESC;";

Console.WriteLine($"SQL:{divideSql}");
Console.WriteLine($"  {"Name",-16} {"Price",-10} {"Stock",-7} {"Price/Unit"}");
Console.WriteLine($"  {new string('-', 46)}");
foreach (var p in connection.Query(divideSql))
    Console.WriteLine($"  {p.Name,-16} ${p.Price,-9:F2} {p.Stock,-7} {(p.PricePerUnit != null ? $"${p.PricePerUnit:F4}" : "NULL")}");

// ---------------------------------------------------------------------------
// 6. SQL Injection Prevention
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 6. SQL Injection Prevention ---\n");

Console.WriteLine("Unsafe (DO NOT DO THIS):");
Console.WriteLine("  var sql = $\"SELECT * FROM Products WHERE Name = '{userInput}'\";");
Console.WriteLine("  If userInput = \"' OR 1=1 --\", all rows are returned!\n");

Console.WriteLine("Safe (parameterized):");
Console.WriteLine("  var sql = \"SELECT * FROM Products WHERE Name = @Name\";");
Console.WriteLine("  connection.Query(sql, new { Name = userInput });\n");

// Demonstrate that parameterized queries safely handle injection attempts
var maliciousInput = "' OR 1=1 --";
var safeResult = connection.Query("SELECT Name FROM Products WHERE Name = @Name;", new { Name = maliciousInput });
Console.WriteLine($"  Querying with malicious input: \"{maliciousInput}\"");
Console.WriteLine($"  Results: {safeResult.Count()} rows (correctly returns 0, not all rows)");

Console.WriteLine("\n=== Stored Procedures & Functions Demo Complete ===");
