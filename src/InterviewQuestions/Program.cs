using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== SQL Interview Questions ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// =========================================================================
// Setup — shared tables for interview questions
// =========================================================================
connection.Execute(@"
    CREATE TABLE Employees (
        Id         INTEGER PRIMARY KEY AUTOINCREMENT,
        Name       TEXT    NOT NULL,
        Department TEXT    NOT NULL,
        Salary     REAL    NOT NULL,
        ManagerId  INTEGER,
        HireDate   TEXT    NOT NULL
    );

    INSERT INTO Employees (Name, Department, Salary, ManagerId, HireDate) VALUES
    ('Alice',   'Engineering', 120000, NULL, '2019-03-15'),
    ('Bob',     'Engineering', 95000,  1,    '2020-07-01'),
    ('Carol',   'Engineering', 95000,  1,    '2021-02-14'),
    ('Dave',    'Marketing',   88000,  NULL, '2020-11-20'),
    ('Eve',     'Marketing',   105000, 4,    '2019-06-05'),
    ('Frank',   'Sales',       91000,  NULL, '2022-01-10'),
    ('Grace',   'Sales',       72000,  6,    '2023-04-18'),
    ('Hank',    'Sales',       91000,  6,    '2020-09-30');

    CREATE TABLE Orders (
        Id         INTEGER PRIMARY KEY AUTOINCREMENT,
        CustomerId INTEGER NOT NULL,
        Amount     REAL    NOT NULL,
        OrderDate  TEXT    NOT NULL
    );

    INSERT INTO Orders (CustomerId, Amount, OrderDate) VALUES
    (1, 500,  '2024-01-15'), (1, 300,  '2024-01-20'),
    (2, 800,  '2024-01-18'), (1, 200,  '2024-02-10'),
    (3, 1500, '2024-02-05'), (2, 450,  '2024-03-12'),
    (3, 600,  '2024-03-20'), (4, 900,  '2024-04-01'),
    (1, 750,  '2024-04-15'), (5, 1200, '2024-04-20');

    CREATE TABLE Students (
        Id   INTEGER PRIMARY KEY,
        Name TEXT NOT NULL
    );

    CREATE TABLE Scores (
        StudentId INTEGER NOT NULL,
        Subject   TEXT    NOT NULL,
        Score     INTEGER NOT NULL,
        FOREIGN KEY (StudentId) REFERENCES Students(Id)
    );

    INSERT INTO Students VALUES (1, 'Alice'), (2, 'Bob'), (3, 'Carol'), (4, 'Dave');

    INSERT INTO Scores VALUES
    (1, 'Math', 90), (1, 'Science', 85), (1, 'English', 92),
    (2, 'Math', 78), (2, 'Science', 88), (2, 'English', 76),
    (3, 'Math', 95), (3, 'Science', 91), (3, 'English', 89),
    (4, 'Math', 70), (4, 'Science', 65);");

Console.WriteLine("Tables created: Employees, Orders, Students, Scores.\n");

// =========================================================================
// Q1: Find the second highest salary
// =========================================================================
Console.WriteLine("========================================");
Console.WriteLine("Q1: Find the second highest salary");
Console.WriteLine("========================================\n");

// Method 1: LIMIT/OFFSET
var q1a = @"
    SELECT DISTINCT Salary
    FROM Employees
    ORDER BY Salary DESC
    LIMIT 1 OFFSET 1;";

Console.WriteLine($"Method 1 (LIMIT/OFFSET):{q1a}");
var secondHighest1 = connection.ExecuteScalar<double>(q1a);
Console.WriteLine($"  Result: ${secondHighest1:F0}\n");

// Method 2: Subquery
var q1b = @"
    SELECT MAX(Salary) AS SecondHighest
    FROM Employees
    WHERE Salary < (SELECT MAX(Salary) FROM Employees);";

Console.WriteLine($"Method 2 (Subquery):{q1b}");
var secondHighest2 = connection.ExecuteScalar<double>(q1b);
Console.WriteLine($"  Result: ${secondHighest2:F0}\n");

// Method 3: DENSE_RANK (Nth highest — generalizable)
var q1c = @"
    SELECT Salary FROM (
        SELECT Salary, DENSE_RANK() OVER (ORDER BY Salary DESC) AS Rank
        FROM Employees
    ) WHERE Rank = 2;";

Console.WriteLine($"Method 3 (DENSE_RANK — generalizable to Nth):{q1c}");
foreach (var r in connection.Query(q1c))
    Console.WriteLine($"  Result: ${r.Salary:F0}");

// =========================================================================
// Q2: Find duplicate records
// =========================================================================
Console.WriteLine("\n========================================");
Console.WriteLine("Q2: Find employees with duplicate salaries");
Console.WriteLine("========================================\n");

var q2 = @"
    SELECT Salary, COUNT(*) AS Count, GROUP_CONCAT(Name) AS Employees
    FROM Employees
    GROUP BY Salary
    HAVING COUNT(*) > 1;";

Console.WriteLine($"SQL:{q2}");
Console.WriteLine($"  {"Salary",-10} {"Count",-6} {"Employees"}");
Console.WriteLine($"  {new string('-', 32)}");
foreach (var r in connection.Query(q2))
    Console.WriteLine($"  ${r.Salary,-9:F0} {r.Count,-6} {r.Employees}");

// =========================================================================
// Q3: Top-N per group (highest salary per department)
// =========================================================================
Console.WriteLine("\n========================================");
Console.WriteLine("Q3: Highest-paid employee in each department");
Console.WriteLine("========================================\n");

var q3 = @"
    SELECT Name, Department, Salary
    FROM (
        SELECT Name, Department, Salary,
               ROW_NUMBER() OVER (PARTITION BY Department ORDER BY Salary DESC) AS rn
        FROM Employees
    ) WHERE rn = 1;";

Console.WriteLine($"SQL:{q3}");
Console.WriteLine($"  {"Name",-10} {"Department",-14} {"Salary"}");
Console.WriteLine($"  {new string('-', 32)}");
foreach (var r in connection.Query(q3))
    Console.WriteLine($"  {r.Name,-10} {r.Department,-14} ${r.Salary:F0}");

// =========================================================================
// Q4: Running total
// =========================================================================
Console.WriteLine("\n========================================");
Console.WriteLine("Q4: Running total of orders per customer");
Console.WriteLine("========================================\n");

var q4 = @"
    SELECT CustomerId, OrderDate, Amount,
           SUM(Amount) OVER (
               PARTITION BY CustomerId
               ORDER BY OrderDate
               ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
           ) AS RunningTotal
    FROM Orders
    WHERE CustomerId IN (1, 2)
    ORDER BY CustomerId, OrderDate;";

Console.WriteLine($"SQL:{q4}");
Console.WriteLine($"  {"Cust",-6} {"Date",-12} {"Amount",-8} {"RunTotal"}");
Console.WriteLine($"  {new string('-', 34)}");
foreach (var r in connection.Query(q4))
    Console.WriteLine($"  {r.CustomerId,-6} {r.OrderDate,-12} ${r.Amount,-7:F0} ${r.RunningTotal:F0}");

// =========================================================================
// Q5: Employees who earn more than their manager
// =========================================================================
Console.WriteLine("\n========================================");
Console.WriteLine("Q5: Employees who earn more than their manager");
Console.WriteLine("========================================\n");

var q5 = @"
    SELECT e.Name AS Employee, e.Salary AS EmpSalary,
           m.Name AS Manager,  m.Salary AS MgrSalary
    FROM Employees e
    JOIN Employees m ON e.ManagerId = m.Id
    WHERE e.Salary > m.Salary;";

Console.WriteLine($"SQL:{q5}");
Console.WriteLine($"  {"Employee",-10} {"EmpSalary",-12} {"Manager",-10} {"MgrSalary"}");
Console.WriteLine($"  {new string('-', 42)}");
foreach (var r in connection.Query(q5))
    Console.WriteLine($"  {r.Employee,-10} ${r.EmpSalary,-11:F0} {r.Manager,-10} ${r.MgrSalary:F0}");

// =========================================================================
// Q6: Customers with consecutive orders
// =========================================================================
Console.WriteLine("\n========================================");
Console.WriteLine("Q6: Find customers who placed orders in consecutive months");
Console.WriteLine("========================================\n");

var q6 = @"
    WITH OrderMonths AS (
        SELECT CustomerId,
               SUBSTR(OrderDate, 1, 7) AS OrderMonth,
               LAG(SUBSTR(OrderDate, 1, 7)) OVER (
                   PARTITION BY CustomerId ORDER BY OrderDate
               ) AS PrevMonth
        FROM Orders
    )
    SELECT DISTINCT CustomerId
    FROM OrderMonths
    WHERE PrevMonth IS NOT NULL
      AND (CAST(REPLACE(OrderMonth, '-', '') AS INTEGER) -
           CAST(REPLACE(PrevMonth, '-', '') AS INTEGER)) BETWEEN 1 AND 89;";

Console.WriteLine($"SQL:{q6}");
Console.WriteLine("  Customers with orders in consecutive months:");
foreach (var r in connection.Query(q6))
    Console.WriteLine($"    Customer {r.CustomerId}");

// =========================================================================
// Q7: Pivot — scores per student as columns
// =========================================================================
Console.WriteLine("\n========================================");
Console.WriteLine("Q7: Pivot table — student scores as columns");
Console.WriteLine("========================================\n");

var q7 = @"
    SELECT s.Name,
           MAX(CASE WHEN sc.Subject = 'Math'    THEN sc.Score END) AS Math,
           MAX(CASE WHEN sc.Subject = 'Science' THEN sc.Score END) AS Science,
           MAX(CASE WHEN sc.Subject = 'English' THEN sc.Score END) AS English,
           ROUND(AVG(sc.Score), 1) AS Average
    FROM Students s
    LEFT JOIN Scores sc ON sc.StudentId = s.Id
    GROUP BY s.Name
    ORDER BY Average DESC;";

Console.WriteLine($"SQL:{q7}");
Console.WriteLine($"  {"Name",-8} {"Math",-6} {"Science",-9} {"English",-9} {"Avg"}");
Console.WriteLine($"  {new string('-', 38)}");
foreach (var r in connection.Query(q7))
    Console.WriteLine($"  {r.Name,-8} {r.Math ?? "-",-6} {r.Science ?? "-",-9} {r.English ?? "-",-9} {r.Average:F1}");

// =========================================================================
// Q8: Find gaps in a sequence
// =========================================================================
Console.WriteLine("\n========================================");
Console.WriteLine("Q8: Find gaps in ID sequence");
Console.WriteLine("========================================\n");

connection.Execute(@"
    CREATE TABLE Items (Id INTEGER PRIMARY KEY);
    INSERT INTO Items VALUES (1), (2), (3), (5), (6), (9), (10), (15);");

var q8 = @"
    SELECT Id + 1 AS GapStart,
           (SELECT MIN(Id) FROM Items i2 WHERE i2.Id > i1.Id) - 1 AS GapEnd
    FROM Items i1
    WHERE Id + 1 NOT IN (SELECT Id FROM Items)
      AND Id < (SELECT MAX(Id) FROM Items);";

Console.WriteLine($"SQL:{q8}");
Console.WriteLine("  Gaps found:");
foreach (var r in connection.Query(q8))
{
    if (r.GapStart == r.GapEnd)
        Console.WriteLine($"    Missing: {r.GapStart}");
    else
        Console.WriteLine($"    Missing: {r.GapStart} to {r.GapEnd}");
}

// =========================================================================
// Q9: Department budget as percentage of total
// =========================================================================
Console.WriteLine("\n========================================");
Console.WriteLine("Q9: Department salary as percentage of total");
Console.WriteLine("========================================\n");

var q9 = @"
    SELECT Department,
           SUM(Salary) AS DeptTotal,
           ROUND(SUM(Salary) * 100.0 / (SELECT SUM(Salary) FROM Employees), 1) AS PctOfTotal
    FROM Employees
    GROUP BY Department
    ORDER BY PctOfTotal DESC;";

Console.WriteLine($"SQL:{q9}");
Console.WriteLine($"  {"Department",-14} {"Total",-12} {"% of Total"}");
Console.WriteLine($"  {new string('-', 34)}");
foreach (var r in connection.Query(q9))
    Console.WriteLine($"  {r.Department,-14} ${r.DeptTotal,-11:F0} {r.PctOfTotal}%");

Console.WriteLine("\n=== SQL Interview Questions Demo Complete ===");
