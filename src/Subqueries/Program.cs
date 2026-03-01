using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== Subqueries ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// Setup
connection.Execute(@"
    CREATE TABLE Departments (
        Id   INTEGER PRIMARY KEY AUTOINCREMENT,
        Name TEXT    NOT NULL
    );

    CREATE TABLE Employees (
        Id           INTEGER PRIMARY KEY AUTOINCREMENT,
        Name         TEXT    NOT NULL,
        DepartmentId INTEGER REFERENCES Departments(Id),
        Salary       REAL    NOT NULL
    );

    CREATE TABLE Orders (
        Id         INTEGER PRIMARY KEY AUTOINCREMENT,
        EmployeeId INTEGER REFERENCES Employees(Id),
        Amount     REAL    NOT NULL,
        OrderDate  TEXT    NOT NULL
    );

    INSERT INTO Departments (Name) VALUES ('Engineering'), ('Marketing'), ('Sales'), ('HR');

    INSERT INTO Employees (Name, DepartmentId, Salary) VALUES
    ('Alice',   1, 120000),
    ('Bob',     1, 95000),
    ('Carol',   2, 88000),
    ('Dave',    3, 91000),
    ('Eve',     2, 105000),
    ('Frank',   3, 72000);

    INSERT INTO Orders (EmployeeId, Amount, OrderDate) VALUES
    (1, 5000, '2024-01-15'), (1, 3000, '2024-02-20'),
    (2, 1500, '2024-01-18'), (3, 2200, '2024-03-10'),
    (4, 8000, '2024-02-05'), (4, 4500, '2024-04-12'),
    (5, 3200, '2024-03-25');");

Console.WriteLine("Seed data loaded.\n");

// ---------------------------------------------------------------------------
// 1. Scalar Subquery — returns a single value
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. Scalar Subquery ---");
Console.WriteLine("A subquery that returns exactly one value (one row, one column).\n");

var sql1 = @"
    SELECT Name, Salary
    FROM Employees
    WHERE Salary > (SELECT AVG(Salary) FROM Employees);";

Console.WriteLine($"SQL:{sql1}");
var avgSalary = connection.ExecuteScalar<double>("SELECT AVG(Salary) FROM Employees;");
Console.WriteLine($"  Average salary: ${avgSalary:F2}\n");
Console.WriteLine($"  {"Name",-10} {"Salary"}");
Console.WriteLine($"  {new string('-', 22)}");
foreach (var r in connection.Query(sql1))
    Console.WriteLine($"  {r.Name,-10} ${r.Salary:F2}");

// ---------------------------------------------------------------------------
// 2. Subquery in SELECT (computed column)
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 2. Subquery in SELECT ---\n");

var sql2 = @"
    SELECT Name, Salary,
           (SELECT AVG(Salary) FROM Employees) AS AvgSalary,
           Salary - (SELECT AVG(Salary) FROM Employees) AS Difference
    FROM Employees
    ORDER BY Difference DESC;";

Console.WriteLine($"SQL:{sql2}");
Console.WriteLine($"  {"Name",-10} {"Salary",-10} {"AvgSalary",-12} {"Difference"}");
Console.WriteLine($"  {new string('-', 44)}");
foreach (var r in connection.Query(sql2))
    Console.WriteLine($"  {r.Name,-10} ${r.Salary,-9:F0} ${r.AvgSalary,-11:F0} {(r.Difference >= 0 ? "+" : "")}{r.Difference:F0}");

// ---------------------------------------------------------------------------
// 3. IN Subquery — returns a list of values
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 3. IN Subquery ---");
Console.WriteLine("Filters rows where a value matches any value in the subquery result.\n");

var sql3 = @"
    SELECT Name, Salary
    FROM Employees
    WHERE DepartmentId IN (
        SELECT Id FROM Departments WHERE Name IN ('Engineering', 'Sales')
    );";

Console.WriteLine($"SQL:{sql3}");
foreach (var r in connection.Query(sql3))
    Console.WriteLine($"  {r.Name,-10} ${r.Salary:F2}");

// ---------------------------------------------------------------------------
// 4. NOT IN Subquery
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 4. NOT IN Subquery ---\n");

var sql4 = @"
    SELECT Name
    FROM Employees
    WHERE Id NOT IN (SELECT DISTINCT EmployeeId FROM Orders);";

Console.WriteLine($"SQL:{sql4}");
Console.WriteLine("  Employees with no orders:");
foreach (var r in connection.Query(sql4))
    Console.WriteLine($"    {r.Name}");

// ---------------------------------------------------------------------------
// 5. EXISTS Subquery
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 5. EXISTS Subquery ---");
Console.WriteLine("Returns TRUE if the subquery produces any rows.\n");

var sql5 = @"
    SELECT e.Name
    FROM Employees e
    WHERE EXISTS (
        SELECT 1 FROM Orders o
        WHERE o.EmployeeId = e.Id AND o.Amount > 4000
    );";

Console.WriteLine($"SQL:{sql5}");
Console.WriteLine("  Employees with at least one order > $4000:");
foreach (var r in connection.Query(sql5))
    Console.WriteLine($"    {r.Name}");

// ---------------------------------------------------------------------------
// 6. NOT EXISTS Subquery
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 6. NOT EXISTS Subquery ---\n");

var sql6 = @"
    SELECT d.Name AS Department
    FROM Departments d
    WHERE NOT EXISTS (
        SELECT 1 FROM Employees e WHERE e.DepartmentId = d.Id
    );";

Console.WriteLine($"SQL:{sql6}");
Console.WriteLine("  Departments with no employees:");
foreach (var r in connection.Query(sql6))
    Console.WriteLine($"    {r.Department}");

// ---------------------------------------------------------------------------
// 7. Correlated Subquery
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 7. Correlated Subquery ---");
Console.WriteLine("A subquery that references columns from the outer query. Executes once per outer row.\n");

var sql7 = @"
    SELECT e.Name, e.Salary, d.Name AS Department
    FROM Employees e
    JOIN Departments d ON e.DepartmentId = d.Id
    WHERE e.Salary = (
        SELECT MAX(e2.Salary)
        FROM Employees e2
        WHERE e2.DepartmentId = e.DepartmentId
    );";

Console.WriteLine($"SQL:{sql7}");
Console.WriteLine("  Highest-paid employee per department:");
Console.WriteLine($"  {"Name",-10} {"Salary",-10} {"Department"}");
Console.WriteLine($"  {new string('-', 34)}");
foreach (var r in connection.Query(sql7))
    Console.WriteLine($"  {r.Name,-10} ${r.Salary,-9:F0} {r.Department}");

// ---------------------------------------------------------------------------
// 8. Subquery in FROM (Derived Table)
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 8. Derived Table (Subquery in FROM) ---\n");

var sql8 = @"
    SELECT Department, TotalOrders, TotalRevenue
    FROM (
        SELECT d.Name AS Department,
               COUNT(o.Id) AS TotalOrders,
               COALESCE(SUM(o.Amount), 0) AS TotalRevenue
        FROM Departments d
        LEFT JOIN Employees e ON e.DepartmentId = d.Id
        LEFT JOIN Orders o ON o.EmployeeId = e.Id
        GROUP BY d.Name
    ) AS DeptSummary
    WHERE TotalRevenue > 0
    ORDER BY TotalRevenue DESC;";

Console.WriteLine($"SQL:{sql8}");
Console.WriteLine($"  {"Department",-14} {"Orders",-8} {"Revenue"}");
Console.WriteLine($"  {new string('-', 34)}");
foreach (var r in connection.Query(sql8))
    Console.WriteLine($"  {r.Department,-14} {r.TotalOrders,-8} ${r.TotalRevenue:F2}");

Console.WriteLine("\n=== Subqueries Demo Complete ===");
