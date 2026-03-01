using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== SQL Joins ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// Setup tables
connection.Execute(@"
    CREATE TABLE Departments (
        Id   INTEGER PRIMARY KEY AUTOINCREMENT,
        Name TEXT    NOT NULL
    );

    CREATE TABLE Employees (
        Id           INTEGER PRIMARY KEY AUTOINCREMENT,
        Name         TEXT    NOT NULL,
        DepartmentId INTEGER,
        ManagerId    INTEGER,
        Salary       REAL    NOT NULL,
        FOREIGN KEY (DepartmentId) REFERENCES Departments(Id),
        FOREIGN KEY (ManagerId)    REFERENCES Employees(Id)
    );");

// Seed departments (including one with no employees)
connection.Execute(@"
    INSERT INTO Departments (Name) VALUES ('Engineering'), ('Marketing'), ('Sales'), ('HR');");

// Seed employees (including one with no department)
connection.Execute(@"
    INSERT INTO Employees (Name, DepartmentId, ManagerId, Salary) VALUES
    ('Alice',   1, NULL, 120000),
    ('Bob',     1, 1,    95000),
    ('Carol',   2, 1,    88000),
    ('Dave',    2, 3,    72000),
    ('Eve',     3, 1,    91000),
    ('Frank',   NULL, 1, 65000);");

Console.WriteLine("Seed data:");
Console.WriteLine("  Departments: Engineering, Marketing, Sales, HR");
Console.WriteLine("  Employees: Alice(Eng), Bob(Eng), Carol(Mkt), Dave(Mkt), Eve(Sales), Frank(none)\n");

// ---------------------------------------------------------------------------
// 1. INNER JOIN
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. INNER JOIN ---");
Console.WriteLine("Returns only rows with matching values in both tables.\n");

var innerSql = @"
    SELECT e.Name AS Employee, d.Name AS Department
    FROM Employees e
    INNER JOIN Departments d ON e.DepartmentId = d.Id;";

Console.WriteLine($"SQL:{innerSql}");
foreach (var r in connection.Query(innerSql))
    Console.WriteLine($"  {r.Employee,-10} -> {r.Department}");
Console.WriteLine("  Note: Frank (no department) is excluded.\n");

// ---------------------------------------------------------------------------
// 2. LEFT JOIN
// ---------------------------------------------------------------------------
Console.WriteLine("--- 2. LEFT JOIN ---");
Console.WriteLine("Returns all rows from the left table; NULLs for non-matching right rows.\n");

var leftSql = @"
    SELECT e.Name AS Employee, d.Name AS Department
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentId = d.Id;";

Console.WriteLine($"SQL:{leftSql}");
foreach (var r in connection.Query(leftSql))
    Console.WriteLine($"  {r.Employee,-10} -> {r.Department ?? "NULL"}");
Console.WriteLine("  Note: Frank appears with NULL department.\n");

// ---------------------------------------------------------------------------
// 3. RIGHT JOIN (simulated in SQLite)
// ---------------------------------------------------------------------------
Console.WriteLine("--- 3. RIGHT JOIN (simulated) ---");
Console.WriteLine("SQLite does not support RIGHT JOIN natively; swap table order with LEFT JOIN.\n");

var rightSql = @"
    SELECT e.Name AS Employee, d.Name AS Department
    FROM Departments d
    LEFT JOIN Employees e ON e.DepartmentId = d.Id;";

Console.WriteLine($"SQL:{rightSql}");
foreach (var r in connection.Query(rightSql))
    Console.WriteLine($"  {r.Employee ?? "NULL",-10} -> {r.Department}");
Console.WriteLine("  Note: HR appears with NULL employee (no one assigned).\n");

// ---------------------------------------------------------------------------
// 4. FULL OUTER JOIN (simulated in SQLite)
// ---------------------------------------------------------------------------
Console.WriteLine("--- 4. FULL OUTER JOIN (simulated) ---");
Console.WriteLine("Combines LEFT JOIN and RIGHT JOIN results using UNION.\n");

var fullSql = @"
    SELECT e.Name AS Employee, d.Name AS Department
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentId = d.Id
    UNION
    SELECT e.Name AS Employee, d.Name AS Department
    FROM Departments d
    LEFT JOIN Employees e ON e.DepartmentId = d.Id;";

Console.WriteLine($"SQL:{fullSql}");
foreach (var r in connection.Query(fullSql))
    Console.WriteLine($"  {r.Employee ?? "NULL",-10} -> {r.Department ?? "NULL"}");
Console.WriteLine();

// ---------------------------------------------------------------------------
// 5. CROSS JOIN
// ---------------------------------------------------------------------------
Console.WriteLine("--- 5. CROSS JOIN ---");
Console.WriteLine("Produces the Cartesian product of both tables.\n");

var crossSql = @"
    SELECT e.Name AS Employee, d.Name AS Department
    FROM Employees e
    CROSS JOIN Departments d
    WHERE e.Id <= 2;  -- limit output for readability";

Console.WriteLine($"SQL:{crossSql}");
foreach (var r in connection.Query(crossSql))
    Console.WriteLine($"  {r.Employee,-10} x {r.Department}");

var totalCross = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Employees CROSS JOIN Departments;");
Console.WriteLine($"\n  Full cross join would produce {totalCross} rows (6 employees x 4 departments).\n");

// ---------------------------------------------------------------------------
// 6. SELF JOIN
// ---------------------------------------------------------------------------
Console.WriteLine("--- 6. SELF JOIN ---");
Console.WriteLine("Joins a table to itself — useful for hierarchical data (e.g., manager relationships).\n");

var selfSql = @"
    SELECT e.Name AS Employee, m.Name AS Manager
    FROM Employees e
    LEFT JOIN Employees m ON e.ManagerId = m.Id;";

Console.WriteLine($"SQL:{selfSql}");
foreach (var r in connection.Query(selfSql))
    Console.WriteLine($"  {r.Employee,-10} reports to {r.Manager ?? "(no manager)"}");

// ---------------------------------------------------------------------------
// 7. Multi-table JOIN
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 7. Multi-table JOIN ---\n");

connection.Execute(@"
    CREATE TABLE Projects (
        Id           INTEGER PRIMARY KEY AUTOINCREMENT,
        Name         TEXT NOT NULL,
        DepartmentId INTEGER REFERENCES Departments(Id)
    );
    INSERT INTO Projects (Name, DepartmentId) VALUES
    ('Project Alpha', 1), ('Project Beta', 2), ('Project Gamma', 1);");

var multiSql = @"
    SELECT e.Name AS Employee, d.Name AS Department, p.Name AS Project
    FROM Employees e
    INNER JOIN Departments d ON e.DepartmentId = d.Id
    INNER JOIN Projects p    ON p.DepartmentId = d.Id;";

Console.WriteLine($"SQL:{multiSql}");
foreach (var r in connection.Query(multiSql))
    Console.WriteLine($"  {r.Employee,-10} {r.Department,-14} {r.Project}");

Console.WriteLine("\n=== Joins Demo Complete ===");
