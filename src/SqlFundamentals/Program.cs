using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== SQL Fundamentals: DDL, DML, Data Types & Constraints ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// ---------------------------------------------------------------------------
// 1. DDL — Data Definition Language (CREATE, ALTER, DROP)
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. DDL: CREATE TABLE with Various Constraints ---\n");

var createTableSql = @"
    CREATE TABLE Employees (
        Id          INTEGER PRIMARY KEY AUTOINCREMENT,   -- PRIMARY KEY constraint
        FirstName   TEXT    NOT NULL,                     -- NOT NULL constraint
        LastName    TEXT    NOT NULL,
        Email       TEXT    UNIQUE,                       -- UNIQUE constraint
        Age         INTEGER CHECK(Age >= 18 AND Age <= 120), -- CHECK constraint
        Department  TEXT    DEFAULT 'Unassigned',         -- DEFAULT constraint
        Salary      REAL    NOT NULL,
        HireDate    TEXT    NOT NULL DEFAULT (date('now'))
    );";

Console.WriteLine("SQL:");
Console.WriteLine(createTableSql);
connection.Execute(createTableSql);
Console.WriteLine("Table 'Employees' created successfully.\n");

// ---------------------------------------------------------------------------
// 2. FOREIGN KEY constraint
// ---------------------------------------------------------------------------
Console.WriteLine("--- 2. FOREIGN KEY Constraint ---\n");

connection.Execute("PRAGMA foreign_keys = ON;");

var createDeptSql = @"
    CREATE TABLE Departments (
        Id   INTEGER PRIMARY KEY AUTOINCREMENT,
        Name TEXT    NOT NULL UNIQUE
    );";

var createEmpDeptSql = @"
    CREATE TABLE EmployeeDepartments (
        EmployeeId   INTEGER NOT NULL,
        DepartmentId INTEGER NOT NULL,
        PRIMARY KEY (EmployeeId, DepartmentId),
        FOREIGN KEY (EmployeeId)   REFERENCES Employees(Id)    ON DELETE CASCADE,
        FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)  ON DELETE CASCADE
    );";

Console.WriteLine("SQL (Departments):");
Console.WriteLine(createDeptSql);
connection.Execute(createDeptSql);

Console.WriteLine("SQL (EmployeeDepartments — composite PK + foreign keys):");
Console.WriteLine(createEmpDeptSql);
connection.Execute(createEmpDeptSql);
Console.WriteLine("Tables created with FOREIGN KEY constraints.\n");

// ---------------------------------------------------------------------------
// 3. Inspecting table info (SQLite-specific PRAGMA)
// ---------------------------------------------------------------------------
Console.WriteLine("--- 3. Inspecting Table Structure ---\n");

Console.WriteLine("PRAGMA table_info('Employees'):\n");
Console.WriteLine($"{"cid",-4} {"name",-14} {"type",-10} {"notnull",-8} {"dflt_value",-18} {"pk"}");
Console.WriteLine(new string('-', 64));

var tableInfo = connection.Query("PRAGMA table_info('Employees');");
foreach (var col in tableInfo)
{
    Console.WriteLine($"{col.cid,-4} {col.name,-14} {col.type,-10} {col.notnull,-8} {col.dflt_value?.ToString() ?? "NULL",-18} {col.pk}");
}

// ---------------------------------------------------------------------------
// 4. DML — Data Manipulation Language (INSERT, SELECT, UPDATE, DELETE preview)
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 4. DML: Inserting Sample Data ---\n");

var insertSql = @"
    INSERT INTO Employees (FirstName, LastName, Email, Age, Department, Salary)
    VALUES (@FirstName, @LastName, @Email, @Age, @Department, @Salary);";

Console.WriteLine("SQL:");
Console.WriteLine(insertSql);

connection.Execute(insertSql, new { FirstName = "Alice",  LastName = "Smith",   Email = "alice@example.com",  Age = 30, Department = "Engineering", Salary = 95000.0 });
connection.Execute(insertSql, new { FirstName = "Bob",    LastName = "Johnson", Email = "bob@example.com",    Age = 25, Department = "Marketing",   Salary = 72000.0 });
connection.Execute(insertSql, new { FirstName = "Carol",  LastName = "Davis",   Email = "carol@example.com",  Age = 35, Department = (string?)null, Salary = 88000.0 });

var employees = connection.Query("SELECT * FROM Employees;");
Console.WriteLine("\nAll Employees:");
Console.WriteLine($"{"Id",-4} {"FirstName",-12} {"LastName",-12} {"Email",-24} {"Age",-5} {"Department",-14} {"Salary",-10} {"HireDate"}");
Console.WriteLine(new string('-', 95));
foreach (var e in employees)
{
    Console.WriteLine($"{e.Id,-4} {e.FirstName,-12} {e.LastName,-12} {e.Email,-24} {e.Age,-5} {e.Department ?? "Unassigned",-14} {e.Salary,-10} {e.HireDate}");
}

// ---------------------------------------------------------------------------
// 5. Constraint violations
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 5. Constraint Violation Examples ---\n");

// UNIQUE violation
try
{
    Console.WriteLine("Attempting to insert duplicate email 'alice@example.com'...");
    connection.Execute(insertSql, new { FirstName = "Duplicate", LastName = "User", Email = "alice@example.com", Age = 28, Department = "Sales", Salary = 60000.0 });
}
catch (SqliteException ex)
{
    Console.WriteLine($"UNIQUE constraint failed: {ex.Message}\n");
}

// CHECK violation
try
{
    Console.WriteLine("Attempting to insert employee with Age = 10 (below minimum 18)...");
    connection.Execute(insertSql, new { FirstName = "Young", LastName = "Person", Email = "young@example.com", Age = 10, Department = "Intern", Salary = 30000.0 });
}
catch (SqliteException ex)
{
    Console.WriteLine($"CHECK constraint failed: {ex.Message}\n");
}

// NOT NULL violation
try
{
    Console.WriteLine("Attempting to insert employee with NULL FirstName...");
    connection.Execute("INSERT INTO Employees (FirstName, LastName, Salary) VALUES (NULL, 'Test', 50000);");
}
catch (SqliteException ex)
{
    Console.WriteLine($"NOT NULL constraint failed: {ex.Message}\n");
}

// ---------------------------------------------------------------------------
// 6. ALTER TABLE
// ---------------------------------------------------------------------------
Console.WriteLine("--- 6. ALTER TABLE ---\n");

var alterSql = "ALTER TABLE Employees ADD COLUMN PhoneNumber TEXT;";
Console.WriteLine($"SQL: {alterSql}");
connection.Execute(alterSql);
Console.WriteLine("Column 'PhoneNumber' added successfully.\n");

var updatedInfo = connection.Query("PRAGMA table_info('Employees');");
Console.WriteLine("Updated table structure:");
foreach (var col in updatedInfo)
{
    Console.WriteLine($"  {col.name} ({col.type}) {(col.notnull == 1 ? "NOT NULL" : "NULLABLE")}");
}

// ---------------------------------------------------------------------------
// 7. DROP TABLE
// ---------------------------------------------------------------------------
Console.WriteLine("\n--- 7. DROP TABLE ---\n");

connection.Execute("DROP TABLE IF EXISTS EmployeeDepartments;");
connection.Execute("DROP TABLE IF EXISTS Departments;");
Console.WriteLine("Tables 'EmployeeDepartments' and 'Departments' dropped.\n");

var remainingTables = connection.Query<string>("SELECT name FROM sqlite_master WHERE type='table' ORDER BY name;");
Console.WriteLine("Remaining tables: " + string.Join(", ", remainingTables));

Console.WriteLine("\n=== SQL Fundamentals Demo Complete ===");
