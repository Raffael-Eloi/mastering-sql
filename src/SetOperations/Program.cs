using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== Set Operations ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// Setup
connection.Execute(@"
    CREATE TABLE Customers2023 (
        Id    INTEGER PRIMARY KEY,
        Name  TEXT NOT NULL,
        Email TEXT NOT NULL,
        City  TEXT NOT NULL
    );

    CREATE TABLE Customers2024 (
        Id    INTEGER PRIMARY KEY,
        Name  TEXT NOT NULL,
        Email TEXT NOT NULL,
        City  TEXT NOT NULL
    );

    CREATE TABLE OnlineCustomers (
        Name TEXT NOT NULL,
        City TEXT NOT NULL
    );

    CREATE TABLE InStoreCustomers (
        Name TEXT NOT NULL,
        City TEXT NOT NULL
    );

    INSERT INTO Customers2023 VALUES
    (1, 'Alice',  'alice@mail.com',  'New York'),
    (2, 'Bob',    'bob@mail.com',    'Chicago'),
    (3, 'Carol',  'carol@mail.com',  'Boston'),
    (4, 'Dave',   'dave@mail.com',   'Seattle'),
    (5, 'Eve',    'eve@mail.com',    'Austin');

    INSERT INTO Customers2024 VALUES
    (1, 'Alice',  'alice@mail.com',  'New York'),
    (3, 'Carol',  'carol@mail.com',  'Boston'),
    (6, 'Frank',  'frank@mail.com',  'Denver'),
    (7, 'Grace',  'grace@mail.com',  'Portland'),
    (8, 'Hank',   'hank@mail.com',   'Austin');

    INSERT INTO OnlineCustomers VALUES
    ('Alice', 'New York'), ('Bob', 'Chicago'),
    ('Carol', 'Boston'),   ('Dave', 'Seattle'),
    ('Alice', 'New York'); -- duplicate

    INSERT INTO InStoreCustomers VALUES
    ('Carol', 'Boston'),   ('Eve', 'Austin'),
    ('Frank', 'Denver'),   ('Carol', 'Boston'); -- duplicate");

Console.WriteLine("Seed data loaded.");
Console.WriteLine("  Customers2023: Alice, Bob, Carol, Dave, Eve");
Console.WriteLine("  Customers2024: Alice, Carol, Frank, Grace, Hank");
Console.WriteLine("  OnlineCustomers: Alice, Bob, Carol, Dave, Alice (dup)");
Console.WriteLine("  InStoreCustomers: Carol, Eve, Frank, Carol (dup)\n");

// ---------------------------------------------------------------------------
// 1. UNION — Combine & deduplicate
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. UNION ---");
Console.WriteLine("Combines results from two queries, removing duplicate rows.\n");

var sql1 = @"
    SELECT Name, City FROM OnlineCustomers
    UNION
    SELECT Name, City FROM InStoreCustomers;";

Console.WriteLine($"SQL:{sql1}");
Console.WriteLine($"  {"Name",-10} {"City"}");
Console.WriteLine($"  {new string('-', 22)}");
foreach (var r in connection.Query(sql1))
    Console.WriteLine($"  {r.Name,-10} {r.City}");

// ---------------------------------------------------------------------------
// 2. UNION ALL — Combine & keep duplicates
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 2. UNION ALL ---");
Console.WriteLine("Combines results from two queries, keeping ALL rows including duplicates.\n");

var sql2 = @"
    SELECT Name, City FROM OnlineCustomers
    UNION ALL
    SELECT Name, City FROM InStoreCustomers;";

Console.WriteLine($"SQL:{sql2}");
Console.WriteLine($"  {"Name",-10} {"City"}");
Console.WriteLine($"  {new string('-', 22)}");
foreach (var r in connection.Query(sql2))
    Console.WriteLine($"  {r.Name,-10} {r.City}");

var unionCount = connection.ExecuteScalar<int>($"SELECT COUNT(*) FROM ({sql2})");
var unionAllDistinct = connection.ExecuteScalar<int>($"SELECT COUNT(*) FROM ({sql1})");
Console.WriteLine($"\n  UNION: {unionAllDistinct} rows, UNION ALL: {unionCount} rows");

// ---------------------------------------------------------------------------
// 3. INTERSECT — Common rows
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 3. INTERSECT ---");
Console.WriteLine("Returns only rows that appear in BOTH queries.\n");

var sql3 = @"
    SELECT Name, City FROM OnlineCustomers
    INTERSECT
    SELECT Name, City FROM InStoreCustomers;";

Console.WriteLine($"SQL:{sql3}");
Console.WriteLine($"  {"Name",-10} {"City"}");
Console.WriteLine($"  {new string('-', 22)}");
foreach (var r in connection.Query(sql3))
    Console.WriteLine($"  {r.Name,-10} {r.City}");

// ---------------------------------------------------------------------------
// 4. EXCEPT — Difference
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 4. EXCEPT ---");
Console.WriteLine("Returns rows from the first query that do NOT appear in the second.\n");

var sql4a = @"
    SELECT Name, City FROM OnlineCustomers
    EXCEPT
    SELECT Name, City FROM InStoreCustomers;";

Console.WriteLine($"SQL (Online EXCEPT InStore):{sql4a}");
Console.WriteLine("  Customers who shop online ONLY:");
foreach (var r in connection.Query(sql4a))
    Console.WriteLine($"    {r.Name,-10} {r.City}");

var sql4b = @"
    SELECT Name, City FROM InStoreCustomers
    EXCEPT
    SELECT Name, City FROM OnlineCustomers;";

Console.WriteLine($"\nSQL (InStore EXCEPT Online):{sql4b}");
Console.WriteLine("  Customers who shop in-store ONLY:");
foreach (var r in connection.Query(sql4b))
    Console.WriteLine($"    {r.Name,-10} {r.City}");

// ---------------------------------------------------------------------------
// 5. Practical example — Year-over-year customer analysis
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 5. Year-over-Year Customer Analysis ---\n");

// New customers in 2024 (not in 2023)
var sqlNew = @"
    SELECT Name, Email FROM Customers2024
    EXCEPT
    SELECT Name, Email FROM Customers2023;";
Console.WriteLine("New customers in 2024 (EXCEPT):");
foreach (var r in connection.Query(sqlNew))
    Console.WriteLine($"  {r.Name,-10} {r.Email}");

// Lost customers (in 2023 but not 2024)
var sqlLost = @"
    SELECT Name, Email FROM Customers2023
    EXCEPT
    SELECT Name, Email FROM Customers2024;";
Console.WriteLine("\nLost customers from 2023 (EXCEPT):");
foreach (var r in connection.Query(sqlLost))
    Console.WriteLine($"  {r.Name,-10} {r.Email}");

// Retained customers
var sqlRetained = @"
    SELECT Name, Email FROM Customers2023
    INTERSECT
    SELECT Name, Email FROM Customers2024;";
Console.WriteLine("\nRetained customers (INTERSECT):");
foreach (var r in connection.Query(sqlRetained))
    Console.WriteLine($"  {r.Name,-10} {r.Email}");

// All unique customers across both years
var sqlAll = @"
    SELECT Name, Email FROM Customers2023
    UNION
    SELECT Name, Email FROM Customers2024;";
Console.WriteLine("\nAll unique customers across 2023-2024 (UNION):");
foreach (var r in connection.Query(sqlAll))
    Console.WriteLine($"  {r.Name,-10} {r.Email}");

// ---------------------------------------------------------------------------
// 6. Set operations with ORDER BY
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 6. ORDER BY with Set Operations ---");
Console.WriteLine("ORDER BY applies to the final combined result, placed at the end.\n");

var sql6 = @"
    SELECT Name, City FROM OnlineCustomers
    UNION
    SELECT Name, City FROM InStoreCustomers
    ORDER BY City, Name;";

Console.WriteLine($"SQL:{sql6}");
foreach (var r in connection.Query(sql6))
    Console.WriteLine($"  {r.Name,-10} {r.City}");

Console.WriteLine("\n=== Set Operations Demo Complete ===");
