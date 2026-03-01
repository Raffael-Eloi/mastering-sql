using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== Window Functions ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// Setup
connection.Execute(@"
    CREATE TABLE Employees (
        Id         INTEGER PRIMARY KEY AUTOINCREMENT,
        Name       TEXT    NOT NULL,
        Department TEXT    NOT NULL,
        Salary     REAL    NOT NULL,
        HireDate   TEXT    NOT NULL
    );

    INSERT INTO Employees (Name, Department, Salary, HireDate) VALUES
    ('Alice',   'Engineering', 120000, '2020-03-15'),
    ('Bob',     'Engineering', 95000,  '2021-07-01'),
    ('Carol',   'Marketing',   88000,  '2019-11-20'),
    ('Dave',    'Sales',       91000,  '2022-01-10'),
    ('Eve',     'Marketing',   105000, '2020-06-05'),
    ('Frank',   'Sales',       72000,  '2023-04-18'),
    ('Grace',   'Engineering', 110000, '2021-02-14'),
    ('Hank',    'Sales',       85000,  '2020-09-30');

    CREATE TABLE MonthlySales (
        Id        INTEGER PRIMARY KEY AUTOINCREMENT,
        Month     TEXT    NOT NULL,
        Region    TEXT    NOT NULL,
        Revenue   REAL    NOT NULL
    );

    INSERT INTO MonthlySales (Month, Region, Revenue) VALUES
    ('2024-01', 'North', 10000), ('2024-01', 'South', 15000),
    ('2024-02', 'North', 12000), ('2024-02', 'South', 13000),
    ('2024-03', 'North', 14000), ('2024-03', 'South', 16000),
    ('2024-04', 'North', 11000), ('2024-04', 'South', 18000),
    ('2024-05', 'North', 15000), ('2024-05', 'South', 14000),
    ('2024-06', 'North', 17000), ('2024-06', 'South', 19000);");

Console.WriteLine("Seed data loaded.\n");

// ---------------------------------------------------------------------------
// 1. ROW_NUMBER()
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. ROW_NUMBER() ---");
Console.WriteLine("Assigns a unique sequential number to each row within a partition.\n");

var sql1 = @"
    SELECT Name, Department, Salary,
           ROW_NUMBER() OVER (PARTITION BY Department ORDER BY Salary DESC) AS RowNum
    FROM Employees;";

Console.WriteLine($"SQL:{sql1}");
Console.WriteLine($"  {"Name",-10} {"Department",-14} {"Salary",-10} {"RowNum"}");
Console.WriteLine($"  {new string('-', 42)}");
foreach (var r in connection.Query(sql1))
    Console.WriteLine($"  {r.Name,-10} {r.Department,-14} ${r.Salary,-9:F0} {r.RowNum}");

// ---------------------------------------------------------------------------
// 2. RANK() and DENSE_RANK()
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 2. RANK() vs DENSE_RANK() ---");
Console.WriteLine("RANK skips numbers after ties; DENSE_RANK does not.\n");

var sql2 = @"
    SELECT Name, Salary,
           RANK()       OVER (ORDER BY Salary DESC) AS Rank,
           DENSE_RANK() OVER (ORDER BY Salary DESC) AS DenseRank
    FROM Employees;";

Console.WriteLine($"SQL:{sql2}");
Console.WriteLine($"  {"Name",-10} {"Salary",-10} {"Rank",-6} {"DenseRank"}");
Console.WriteLine($"  {new string('-', 36)}");
foreach (var r in connection.Query(sql2))
    Console.WriteLine($"  {r.Name,-10} ${r.Salary,-9:F0} {r.Rank,-6} {r.DenseRank}");

// ---------------------------------------------------------------------------
// 3. NTILE()
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 3. NTILE() ---");
Console.WriteLine("Divides rows into N roughly equal groups (buckets).\n");

var sql3 = @"
    SELECT Name, Salary,
           NTILE(3) OVER (ORDER BY Salary DESC) AS SalaryTier
    FROM Employees;";

Console.WriteLine($"SQL:{sql3}");
Console.WriteLine($"  {"Name",-10} {"Salary",-10} {"Tier"}");
Console.WriteLine($"  {new string('-', 26)}");
foreach (var r in connection.Query(sql3))
    Console.WriteLine($"  {r.Name,-10} ${r.Salary,-9:F0} {r.SalaryTier}");

// ---------------------------------------------------------------------------
// 4. LAG() and LEAD()
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 4. LAG() and LEAD() ---");
Console.WriteLine("Access data from preceding (LAG) or following (LEAD) rows.\n");

var sql4 = @"
    SELECT Month, Revenue,
           LAG(Revenue, 1)  OVER (ORDER BY Month) AS PrevMonth,
           LEAD(Revenue, 1) OVER (ORDER BY Month) AS NextMonth,
           Revenue - LAG(Revenue, 1) OVER (ORDER BY Month) AS MoMChange
    FROM MonthlySales
    WHERE Region = 'North';";

Console.WriteLine($"SQL:{sql4}");
Console.WriteLine($"  {"Month",-10} {"Revenue",-10} {"Prev",-10} {"Next",-10} {"Change"}");
Console.WriteLine($"  {new string('-', 48)}");
foreach (var r in connection.Query(sql4))
    Console.WriteLine($"  {r.Month,-10} ${r.Revenue,-9:F0} {(r.PrevMonth != null ? $"${r.PrevMonth:F0}" : "NULL"),-10} {(r.NextMonth != null ? $"${r.NextMonth:F0}" : "NULL"),-10} {(r.MoMChange != null ? $"{(r.MoMChange >= 0 ? "+" : "")}{r.MoMChange:F0}" : "N/A")}");

// ---------------------------------------------------------------------------
// 5. SUM() OVER — Running Total
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 5. SUM() OVER (Running Total) ---\n");

var sql5 = @"
    SELECT Month, Revenue,
           SUM(Revenue) OVER (ORDER BY Month ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningTotal
    FROM MonthlySales
    WHERE Region = 'North';";

Console.WriteLine($"SQL:{sql5}");
Console.WriteLine($"  {"Month",-10} {"Revenue",-10} {"RunningTotal"}");
Console.WriteLine($"  {new string('-', 34)}");
foreach (var r in connection.Query(sql5))
    Console.WriteLine($"  {r.Month,-10} ${r.Revenue,-9:F0} ${r.RunningTotal:F0}");

// ---------------------------------------------------------------------------
// 6. AVG() OVER — Moving Average
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 6. AVG() OVER (Moving Average) ---\n");

var sql6 = @"
    SELECT Month, Revenue,
           ROUND(AVG(Revenue) OVER (ORDER BY Month ROWS BETWEEN 2 PRECEDING AND CURRENT ROW), 2) AS MovingAvg3
    FROM MonthlySales
    WHERE Region = 'North';";

Console.WriteLine($"SQL:{sql6}");
Console.WriteLine($"  {"Month",-10} {"Revenue",-10} {"3-Month Avg"}");
Console.WriteLine($"  {new string('-', 34)}");
foreach (var r in connection.Query(sql6))
    Console.WriteLine($"  {r.Month,-10} ${r.Revenue,-9:F0} ${r.MovingAvg3:F2}");

// ---------------------------------------------------------------------------
// 7. Partitioned Window Functions
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 7. Partitioned Window Functions ---\n");

var sql7 = @"
    SELECT Region, Month, Revenue,
           SUM(Revenue) OVER (PARTITION BY Region ORDER BY Month) AS CumulativeRevenue,
           ROUND(AVG(Revenue) OVER (PARTITION BY Region), 2) AS AvgRevenue
    FROM MonthlySales
    ORDER BY Region, Month;";

Console.WriteLine($"SQL:{sql7}");
Console.WriteLine($"  {"Region",-8} {"Month",-10} {"Revenue",-10} {"Cumulative",-12} {"Avg"}");
Console.WriteLine($"  {new string('-', 48)}");
foreach (var r in connection.Query(sql7))
    Console.WriteLine($"  {r.Region,-8} {r.Month,-10} ${r.Revenue,-9:F0} ${r.CumulativeRevenue,-11:F0} ${r.AvgRevenue:F2}");

// ---------------------------------------------------------------------------
// 8. Top-N per group using ROW_NUMBER
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 8. Top-N Per Group ---");
Console.WriteLine("Get the highest-paid employee in each department.\n");

var sql8 = @"
    SELECT Name, Department, Salary
    FROM (
        SELECT Name, Department, Salary,
               ROW_NUMBER() OVER (PARTITION BY Department ORDER BY Salary DESC) AS rn
        FROM Employees
    ) WHERE rn = 1;";

Console.WriteLine($"SQL:{sql8}");
Console.WriteLine($"  {"Name",-10} {"Department",-14} {"Salary"}");
Console.WriteLine($"  {new string('-', 32)}");
foreach (var r in connection.Query(sql8))
    Console.WriteLine($"  {r.Name,-10} {r.Department,-14} ${r.Salary:F0}");

Console.WriteLine("\n=== Window Functions Demo Complete ===");
