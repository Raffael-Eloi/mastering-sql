using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== Views ===\n");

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
        FirstName    TEXT    NOT NULL,
        LastName     TEXT    NOT NULL,
        DepartmentId INTEGER REFERENCES Departments(Id),
        Salary       REAL    NOT NULL,
        HireDate     TEXT    NOT NULL
    );

    CREATE TABLE Sales (
        Id         INTEGER PRIMARY KEY AUTOINCREMENT,
        EmployeeId INTEGER REFERENCES Employees(Id),
        Amount     REAL    NOT NULL,
        SaleDate   TEXT    NOT NULL
    );

    INSERT INTO Departments (Name) VALUES ('Engineering'), ('Marketing'), ('Sales');

    INSERT INTO Employees (FirstName, LastName, DepartmentId, Salary, HireDate) VALUES
    ('Alice',  'Smith',   1, 120000, '2020-03-15'),
    ('Bob',    'Johnson', 1, 95000,  '2021-07-01'),
    ('Carol',  'Davis',   2, 88000,  '2019-11-20'),
    ('Dave',   'Wilson',  3, 91000,  '2022-01-10'),
    ('Eve',    'Brown',   2, 105000, '2020-06-05'),
    ('Frank',  'Miller',  3, 72000,  '2023-04-18');

    INSERT INTO Sales (EmployeeId, Amount, SaleDate) VALUES
    (4, 5000,  '2024-01-15'), (4, 3200,  '2024-02-20'),
    (6, 1500,  '2024-01-18'), (4, 8000,  '2024-03-10'),
    (6, 4500,  '2024-02-05'), (6, 2200,  '2024-04-12');");

Console.WriteLine("Seed data loaded.\n");

// ---------------------------------------------------------------------------
// 1. CREATE VIEW — simple view
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. Simple View ---\n");

var createView1 = @"
    CREATE VIEW vw_EmployeeDirectory AS
    SELECT e.Id,
           e.FirstName || ' ' || e.LastName AS FullName,
           d.Name AS Department,
           e.Salary,
           e.HireDate
    FROM Employees e
    JOIN Departments d ON e.DepartmentId = d.Id;";

Console.WriteLine($"SQL:{createView1}");
connection.Execute(createView1);
Console.WriteLine("View 'vw_EmployeeDirectory' created.\n");

Console.WriteLine("Querying the view:");
Console.WriteLine($"  {"FullName",-18} {"Department",-14} {"Salary",-10} {"HireDate"}");
Console.WriteLine($"  {new string('-', 54)}");
foreach (var r in connection.Query("SELECT * FROM vw_EmployeeDirectory ORDER BY FullName;"))
    Console.WriteLine($"  {r.FullName,-18} {r.Department,-14} ${r.Salary,-9:F0} {r.HireDate}");

// ---------------------------------------------------------------------------
// 2. View with aggregation
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 2. Aggregation View ---\n");

var createView2 = @"
    CREATE VIEW vw_DepartmentStats AS
    SELECT d.Name AS Department,
           COUNT(e.Id) AS EmployeeCount,
           ROUND(AVG(e.Salary), 2) AS AvgSalary,
           MIN(e.Salary) AS MinSalary,
           MAX(e.Salary) AS MaxSalary
    FROM Departments d
    LEFT JOIN Employees e ON e.DepartmentId = d.Id
    GROUP BY d.Name;";

Console.WriteLine($"SQL:{createView2}");
connection.Execute(createView2);

Console.WriteLine("\nQuerying vw_DepartmentStats:");
Console.WriteLine($"  {"Department",-14} {"Count",-7} {"AvgSalary",-12} {"Min",-10} {"Max"}");
Console.WriteLine($"  {new string('-', 52)}");
foreach (var r in connection.Query("SELECT * FROM vw_DepartmentStats;"))
    Console.WriteLine($"  {r.Department,-14} {r.EmployeeCount,-7} ${r.AvgSalary,-11:F2} ${r.MinSalary,-9:F0} ${r.MaxSalary:F0}");

// ---------------------------------------------------------------------------
// 3. View with WHERE filtering
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 3. Filtering a View ---\n");

var filterSql = "SELECT FullName, Salary FROM vw_EmployeeDirectory WHERE Salary > 100000;";
Console.WriteLine($"SQL: {filterSql}");
Console.WriteLine("\nHigh earners (>$100k):");
foreach (var r in connection.Query(filterSql))
    Console.WriteLine($"  {r.FullName,-18} ${r.Salary:F0}");

// ---------------------------------------------------------------------------
// 4. View joining with another table
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 4. Joining a View with a Table ---\n");

var joinSql = @"
    SELECT v.FullName,
           COUNT(s.Id) AS TotalSales,
           COALESCE(SUM(s.Amount), 0) AS TotalRevenue
    FROM vw_EmployeeDirectory v
    LEFT JOIN Sales s ON s.EmployeeId = v.Id
    GROUP BY v.FullName
    HAVING TotalSales > 0
    ORDER BY TotalRevenue DESC;";

Console.WriteLine($"SQL:{joinSql}");
Console.WriteLine($"\n  {"Employee",-18} {"Sales",-8} {"Revenue"}");
Console.WriteLine($"  {new string('-', 36)}");
foreach (var r in connection.Query(joinSql))
    Console.WriteLine($"  {r.FullName,-18} {r.TotalSales,-8} ${r.TotalRevenue:F2}");

// ---------------------------------------------------------------------------
// 5. CREATE VIEW IF NOT EXISTS
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 5. CREATE VIEW IF NOT EXISTS ---\n");

var createView3 = "CREATE VIEW IF NOT EXISTS vw_EmployeeDirectory AS SELECT 1;";
Console.WriteLine($"SQL: {createView3}");
connection.Execute(createView3);
Console.WriteLine("No error — view already exists, statement is a no-op.\n");

// ---------------------------------------------------------------------------
// 6. Listing all views
// ---------------------------------------------------------------------------
Console.WriteLine("--- 6. Listing All Views ---\n");

var views = connection.Query<string>("SELECT name FROM sqlite_master WHERE type = 'view' ORDER BY name;");
Console.WriteLine("Views in database:");
foreach (var v in views)
    Console.WriteLine($"  {v}");

// ---------------------------------------------------------------------------
// 7. View definition
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 7. View Definition ---\n");

var definition = connection.QuerySingle<string>(
    "SELECT sql FROM sqlite_master WHERE type = 'view' AND name = 'vw_EmployeeDirectory';");
Console.WriteLine($"Definition of vw_EmployeeDirectory:\n{definition}");

// ---------------------------------------------------------------------------
// 8. DROP VIEW
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 8. DROP VIEW ---\n");

connection.Execute("DROP VIEW IF EXISTS vw_DepartmentStats;");
Console.WriteLine("View 'vw_DepartmentStats' dropped.");

var remainingViews = connection.Query<string>("SELECT name FROM sqlite_master WHERE type = 'view' ORDER BY name;");
Console.WriteLine("Remaining views: " + string.Join(", ", remainingViews));

Console.WriteLine("\n=== Views Demo Complete ===");
