using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== CRUD Operations with Dapper ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// Setup
connection.Execute(@"
    CREATE TABLE Products (
        Id       INTEGER PRIMARY KEY AUTOINCREMENT,
        Name     TEXT    NOT NULL,
        Category TEXT    NOT NULL,
        Price    REAL    NOT NULL,
        Stock    INTEGER NOT NULL DEFAULT 0
    );");

Console.WriteLine("Table 'Products' created.\n");

// ---------------------------------------------------------------------------
// 1. CREATE — INSERT
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. CREATE (INSERT) ---\n");

var insertSql = "INSERT INTO Products (Name, Category, Price, Stock) VALUES (@Name, @Category, @Price, @Stock);";
Console.WriteLine($"SQL: {insertSql}\n");

var products = new[]
{
    new { Name = "Laptop",       Category = "Electronics", Price = 999.99,  Stock = 50 },
    new { Name = "Mouse",        Category = "Electronics", Price = 29.99,   Stock = 200 },
    new { Name = "Desk Chair",   Category = "Furniture",   Price = 349.00,  Stock = 30 },
    new { Name = "Monitor",      Category = "Electronics", Price = 449.99,  Stock = 75 },
    new { Name = "Notebook",     Category = "Stationery",  Price = 5.99,    Stock = 500 },
};

var rowsInserted = connection.Execute(insertSql, products);
Console.WriteLine($"Inserted {rowsInserted} products.\n");

// Insert single row and get the new Id
var newId = connection.ExecuteScalar<long>(
    "INSERT INTO Products (Name, Category, Price, Stock) VALUES (@Name, @Category, @Price, @Stock); SELECT last_insert_rowid();",
    new { Name = "Keyboard", Category = "Electronics", Price = 79.99, Stock = 120 });
Console.WriteLine($"Inserted 'Keyboard' with Id = {newId}\n");

// ---------------------------------------------------------------------------
// 2. READ — SELECT
// ---------------------------------------------------------------------------
Console.WriteLine("--- 2. READ (SELECT) ---\n");

// Select all
Console.WriteLine("SELECT * FROM Products:\n");
var allProducts = connection.Query("SELECT * FROM Products;");
Console.WriteLine($"{"Id",-4} {"Name",-14} {"Category",-14} {"Price",-10} {"Stock"}");
Console.WriteLine(new string('-', 52));
foreach (var p in allProducts)
{
    Console.WriteLine($"{p.Id,-4} {p.Name,-14} {p.Category,-14} {p.Price,-10:F2} {p.Stock}");
}

// Select single
Console.WriteLine("\nSELECT * FROM Products WHERE Id = 1 (QuerySingle):");
var single = connection.QuerySingle("SELECT * FROM Products WHERE Id = @Id;", new { Id = 1 });
Console.WriteLine($"  {single.Name} — ${single.Price}\n");

// Select with typed result
Console.WriteLine("SELECT Name, Price FROM Products WHERE Category = 'Electronics' (Query<T>):");
var electronics = connection.Query<(string Name, double Price)>(
    "SELECT Name, Price FROM Products WHERE Category = @Category;",
    new { Category = "Electronics" });
foreach (var item in electronics)
{
    Console.WriteLine($"  {item.Name}: ${item.Price:F2}");
}

// Scalar query
var count = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Products;");
Console.WriteLine($"\nTotal product count: {count}\n");

// ---------------------------------------------------------------------------
// 3. UPDATE
// ---------------------------------------------------------------------------
Console.WriteLine("--- 3. UPDATE ---\n");

var updateSql = "UPDATE Products SET Price = @Price, Stock = @Stock WHERE Id = @Id;";
Console.WriteLine($"SQL: {updateSql}");

var rowsUpdated = connection.Execute(updateSql, new { Price = 899.99, Stock = 45, Id = 1 });
Console.WriteLine($"Updated {rowsUpdated} row(s). Laptop price changed to $899.99, stock to 45.\n");

var updated = connection.QuerySingle("SELECT Name, Price, Stock FROM Products WHERE Id = 1;");
Console.WriteLine($"Verified: {updated.Name} — Price: ${updated.Price:F2}, Stock: {updated.Stock}\n");

// Bulk update
var bulkUpdateSql = "UPDATE Products SET Stock = Stock + 10 WHERE Category = @Category;";
Console.WriteLine($"SQL: {bulkUpdateSql}");
var bulkUpdated = connection.Execute(bulkUpdateSql, new { Category = "Electronics" });
Console.WriteLine($"Increased stock by 10 for {bulkUpdated} Electronics products.\n");

// ---------------------------------------------------------------------------
// 4. DELETE
// ---------------------------------------------------------------------------
Console.WriteLine("--- 4. DELETE ---\n");

// Delete single row
var deleteSql = "DELETE FROM Products WHERE Id = @Id;";
Console.WriteLine($"SQL: {deleteSql}");
var rowsDeleted = connection.Execute(deleteSql, new { Id = 5 });
Console.WriteLine($"Deleted {rowsDeleted} row(s) (Notebook).\n");

// Delete by condition
var deleteCondSql = "DELETE FROM Products WHERE Stock > @Stock;";
Console.WriteLine($"SQL: {deleteCondSql}");
var condDeleted = connection.Execute(deleteCondSql, new { Stock = 100 });
Console.WriteLine($"Deleted {condDeleted} row(s) where Stock > 100.\n");

// Show remaining
Console.WriteLine("Remaining products:");
var remaining = connection.Query("SELECT * FROM Products;");
Console.WriteLine($"{"Id",-4} {"Name",-14} {"Category",-14} {"Price",-10} {"Stock"}");
Console.WriteLine(new string('-', 52));
foreach (var p in remaining)
{
    Console.WriteLine($"{p.Id,-4} {p.Name,-14} {p.Category,-14} {p.Price,-10:F2} {p.Stock}");
}

Console.WriteLine("\n=== CRUD Operations Demo Complete ===");
