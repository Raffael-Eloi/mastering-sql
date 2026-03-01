using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== Common Table Expressions (CTEs) ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// Setup
connection.Execute(@"
    CREATE TABLE Employees (
        Id        INTEGER PRIMARY KEY AUTOINCREMENT,
        Name      TEXT    NOT NULL,
        ManagerId INTEGER,
        Department TEXT   NOT NULL,
        Salary    REAL    NOT NULL
    );

    INSERT INTO Employees (Name, ManagerId, Department, Salary) VALUES
    ('CEO Alice',     NULL, 'Executive',   200000),
    ('VP Bob',        1,    'Engineering', 150000),
    ('VP Carol',      1,    'Marketing',   145000),
    ('Mgr Dave',      2,    'Engineering', 120000),
    ('Mgr Eve',       2,    'Engineering', 115000),
    ('Mgr Frank',     3,    'Marketing',   110000),
    ('Dev Grace',     4,    'Engineering', 95000),
    ('Dev Hank',      4,    'Engineering', 90000),
    ('Dev Ivy',       5,    'Engineering', 92000),
    ('Mkt Jack',      6,    'Marketing',   85000);

    CREATE TABLE Orders (
        Id         INTEGER PRIMARY KEY AUTOINCREMENT,
        Customer   TEXT    NOT NULL,
        Amount     REAL    NOT NULL,
        OrderDate  TEXT    NOT NULL
    );

    INSERT INTO Orders (Customer, Amount, OrderDate) VALUES
    ('Acme Corp',   5000, '2024-01-15'), ('Acme Corp',   3000, '2024-02-20'),
    ('Beta Inc',    8000, '2024-01-18'), ('Gamma LLC',   2200, '2024-03-10'),
    ('Acme Corp',   4500, '2024-03-05'), ('Beta Inc',    6000, '2024-04-12'),
    ('Gamma LLC',   3500, '2024-04-20'), ('Delta Co',    9000, '2024-05-01');");

Console.WriteLine("Seed data loaded.\n");

// ---------------------------------------------------------------------------
// 1. Basic CTE
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. Basic CTE ---");
Console.WriteLine("A CTE creates a named temporary result set for the duration of one query.\n");

var sql1 = @"
    WITH HighEarners AS (
        SELECT Name, Department, Salary
        FROM Employees
        WHERE Salary > 100000
    )
    SELECT * FROM HighEarners ORDER BY Salary DESC;";

Console.WriteLine($"SQL:{sql1}");
Console.WriteLine($"  {"Name",-14} {"Department",-14} {"Salary"}");
Console.WriteLine($"  {new string('-', 36)}");
foreach (var r in connection.Query(sql1))
    Console.WriteLine($"  {r.Name,-14} {r.Department,-14} ${r.Salary:F0}");

// ---------------------------------------------------------------------------
// 2. Multiple CTEs
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 2. Multiple CTEs ---\n");

var sql2 = @"
    WITH
    DeptStats AS (
        SELECT Department,
               COUNT(*) AS EmpCount,
               AVG(Salary) AS AvgSalary
        FROM Employees
        GROUP BY Department
    ),
    CustomerStats AS (
        SELECT Customer,
               SUM(Amount) AS TotalSpent,
               COUNT(*) AS OrderCount
        FROM Orders
        GROUP BY Customer
    )
    SELECT 'Department' AS Type, Department AS Name,
           EmpCount AS Count, ROUND(AvgSalary, 2) AS Value
    FROM DeptStats
    UNION ALL
    SELECT 'Customer' AS Type, Customer AS Name,
           OrderCount AS Count, TotalSpent AS Value
    FROM CustomerStats
    ORDER BY Type, Value DESC;";

Console.WriteLine($"SQL:{sql2}");
Console.WriteLine($"  {"Type",-12} {"Name",-16} {"Count",-7} {"Value"}");
Console.WriteLine($"  {new string('-', 44)}");
foreach (var r in connection.Query(sql2))
    Console.WriteLine($"  {r.Type,-12} {r.Name,-16} {r.Count,-7} ${r.Value:F2}");

// ---------------------------------------------------------------------------
// 3. CTE with JOIN
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 3. CTE with JOIN ---\n");

var sql3 = @"
    WITH AboveAvg AS (
        SELECT Id, Name, Salary
        FROM Employees
        WHERE Salary > (SELECT AVG(Salary) FROM Employees)
    )
    SELECT a.Name, a.Salary, e.Name AS Manager
    FROM AboveAvg a
    LEFT JOIN Employees e ON a.Id IN (
        SELECT ManagerId FROM Employees WHERE ManagerId IS NOT NULL
    ) AND e.Id = (SELECT ManagerId FROM Employees WHERE Id = a.Id)
    ORDER BY a.Salary DESC;";

Console.WriteLine($"SQL:{sql3}");
Console.WriteLine($"  {"Name",-14} {"Salary",-10} {"Manager"}");
Console.WriteLine($"  {new string('-', 36)}");
foreach (var r in connection.Query(sql3))
    Console.WriteLine($"  {r.Name,-14} ${r.Salary,-9:F0} {r.Manager ?? "N/A"}");

// ---------------------------------------------------------------------------
// 4. Recursive CTE — Org Chart (Hierarchical Data)
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 4. Recursive CTE (Org Chart) ---");
Console.WriteLine("Recursive CTEs traverse hierarchical data like org charts or tree structures.\n");

var sql4 = @"
    WITH RECURSIVE OrgChart AS (
        -- Base case: the root (CEO, no manager)
        SELECT Id, Name, ManagerId, 0 AS Level,
               Name AS Path
        FROM Employees
        WHERE ManagerId IS NULL

        UNION ALL

        -- Recursive case: employees who report to someone in OrgChart
        SELECT e.Id, e.Name, e.ManagerId, oc.Level + 1,
               oc.Path || ' -> ' || e.Name
        FROM Employees e
        INNER JOIN OrgChart oc ON e.ManagerId = oc.Id
    )
    SELECT Level, Name, Path
    FROM OrgChart
    ORDER BY Path;";

Console.WriteLine($"SQL:{sql4}");
Console.WriteLine("\nOrg Chart:");
foreach (var r in connection.Query(sql4))
{
    var indent = new string(' ', (int)(r.Level * 4));
    Console.WriteLine($"  {indent}{r.Name} (Level {r.Level})");
}

// ---------------------------------------------------------------------------
// 5. Recursive CTE — Number Series
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 5. Recursive CTE (Number Series) ---\n");

var sql5 = @"
    WITH RECURSIVE Numbers AS (
        SELECT 1 AS n
        UNION ALL
        SELECT n + 1 FROM Numbers WHERE n < 10
    )
    SELECT n FROM Numbers;";

Console.WriteLine($"SQL:{sql5}");
var numbers = connection.Query<int>(sql5);
Console.WriteLine($"  Generated: {string.Join(", ", numbers)}");

// ---------------------------------------------------------------------------
// 6. Recursive CTE — Fibonacci Sequence
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 6. Recursive CTE (Fibonacci) ---\n");

var sql6 = @"
    WITH RECURSIVE Fib AS (
        SELECT 1 AS n, 0 AS a, 1 AS b
        UNION ALL
        SELECT n + 1, b, a + b FROM Fib WHERE n < 12
    )
    SELECT n, a AS FibValue FROM Fib;";

Console.WriteLine($"SQL:{sql6}");
Console.WriteLine($"  {"n",-4} {"Fibonacci"}");
Console.WriteLine($"  {new string('-', 16)}");
foreach (var r in connection.Query(sql6))
    Console.WriteLine($"  {r.n,-4} {r.FibValue}");

// ---------------------------------------------------------------------------
// 7. CTE for Readability — Complex Query Refactoring
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 7. CTE for Query Refactoring ---");
Console.WriteLine("CTEs improve readability by breaking complex queries into logical steps.\n");

var sql7 = @"
    WITH
    DirectReports AS (
        SELECT ManagerId, COUNT(*) AS ReportCount
        FROM Employees
        WHERE ManagerId IS NOT NULL
        GROUP BY ManagerId
    ),
    ManagerInfo AS (
        SELECT e.Name, e.Department, e.Salary, dr.ReportCount
        FROM Employees e
        JOIN DirectReports dr ON e.Id = dr.ManagerId
    )
    SELECT Name, Department, Salary, ReportCount
    FROM ManagerInfo
    ORDER BY ReportCount DESC, Salary DESC;";

Console.WriteLine($"SQL:{sql7}");
Console.WriteLine($"  {"Manager",-14} {"Department",-14} {"Salary",-10} {"Reports"}");
Console.WriteLine($"  {new string('-', 44)}");
foreach (var r in connection.Query(sql7))
    Console.WriteLine($"  {r.Name,-14} {r.Department,-14} ${r.Salary,-9:F0} {r.ReportCount}");

Console.WriteLine("\n=== Common Table Expressions Demo Complete ===");
