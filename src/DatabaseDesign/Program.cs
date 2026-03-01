using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== Database Design & Normalization ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();
connection.Execute("PRAGMA foreign_keys = ON;");

// =========================================================================
// PART 1: DENORMALIZED (BAD) DESIGN
// =========================================================================
Console.WriteLine("--- 1. Denormalized Table (Problems Demonstrated) ---\n");

connection.Execute(@"
    CREATE TABLE OrdersDenormalized (
        OrderId       INTEGER,
        OrderDate     TEXT,
        CustomerName  TEXT,
        CustomerEmail TEXT,
        CustomerCity  TEXT,
        ProductName   TEXT,
        ProductPrice  REAL,
        Quantity      INTEGER
    );

    INSERT INTO OrdersDenormalized VALUES
    (1, '2024-01-15', 'Alice', 'alice@mail.com', 'New York', 'Laptop',  999.99, 1),
    (1, '2024-01-15', 'Alice', 'alice@mail.com', 'New York', 'Mouse',   29.99,  2),
    (2, '2024-02-10', 'Bob',   'bob@mail.com',   'Chicago',  'Monitor', 449.99, 1),
    (3, '2024-03-05', 'Alice', 'alice@mail.com', 'New York', 'Keyboard',79.99,  1);");

Console.WriteLine("OrdersDenormalized table:");
Console.WriteLine($"  {"OrdId",-6} {"Date",-12} {"Customer",-10} {"Email",-18} {"City",-10} {"Product",-10} {"Price",-8} {"Qty"}");
Console.WriteLine($"  {new string('-', 82)}");
foreach (var r in connection.Query("SELECT * FROM OrdersDenormalized;"))
    Console.WriteLine($"  {r.OrderId,-6} {r.OrderDate,-12} {r.CustomerName,-10} {r.CustomerEmail,-18} {r.CustomerCity,-10} {r.ProductName,-10} {r.ProductPrice,-8:F2} {r.Quantity}");

Console.WriteLine("\n  Problems with this design:");
Console.WriteLine("    1. REDUNDANCY: Alice's info repeated in every row she orders.");
Console.WriteLine("    2. UPDATE ANOMALY: Changing Alice's email requires updating multiple rows.");
Console.WriteLine("    3. INSERT ANOMALY: Cannot add a customer without an order.");
Console.WriteLine("    4. DELETE ANOMALY: Deleting Bob's only order loses his customer info.");

// =========================================================================
// PART 2: FIRST NORMAL FORM (1NF)
// =========================================================================
Console.WriteLine("\n--- 2. First Normal Form (1NF) ---");
Console.WriteLine("Rules: Atomic values, no repeating groups, primary key defined.\n");

connection.Execute(@"
    CREATE TABLE Orders1NF (
        OrderId       INTEGER,
        OrderDate     TEXT    NOT NULL,
        CustomerName  TEXT    NOT NULL,
        CustomerEmail TEXT    NOT NULL,
        CustomerCity  TEXT    NOT NULL,
        ProductName   TEXT    NOT NULL,
        ProductPrice  REAL    NOT NULL,
        Quantity      INTEGER NOT NULL,
        PRIMARY KEY (OrderId, ProductName)
    );

    INSERT INTO Orders1NF VALUES
    (1, '2024-01-15', 'Alice', 'alice@mail.com', 'New York', 'Laptop',   999.99, 1),
    (1, '2024-01-15', 'Alice', 'alice@mail.com', 'New York', 'Mouse',    29.99,  2),
    (2, '2024-02-10', 'Bob',   'bob@mail.com',   'Chicago',  'Monitor',  449.99, 1),
    (3, '2024-03-05', 'Alice', 'alice@mail.com', 'New York', 'Keyboard', 79.99,  1);");

Console.WriteLine("  1NF achieved: All values are atomic, composite primary key (OrderId, ProductName).");
Console.WriteLine("  Still has: Redundant customer data (violates 2NF).\n");

// =========================================================================
// PART 3: SECOND NORMAL FORM (2NF)
// =========================================================================
Console.WriteLine("--- 3. Second Normal Form (2NF) ---");
Console.WriteLine("Rules: 1NF + no partial dependencies (every non-key column depends on the FULL key).\n");

connection.Execute(@"
    CREATE TABLE Orders2NF (
        OrderId       INTEGER PRIMARY KEY,
        OrderDate     TEXT NOT NULL,
        CustomerName  TEXT NOT NULL,
        CustomerEmail TEXT NOT NULL,
        CustomerCity  TEXT NOT NULL
    );

    CREATE TABLE OrderItems2NF (
        OrderId      INTEGER NOT NULL,
        ProductName  TEXT    NOT NULL,
        ProductPrice REAL    NOT NULL,
        Quantity     INTEGER NOT NULL,
        PRIMARY KEY (OrderId, ProductName),
        FOREIGN KEY (OrderId) REFERENCES Orders2NF(OrderId)
    );

    INSERT INTO Orders2NF VALUES
    (1, '2024-01-15', 'Alice', 'alice@mail.com', 'New York'),
    (2, '2024-02-10', 'Bob',   'bob@mail.com',   'Chicago'),
    (3, '2024-03-05', 'Alice', 'alice@mail.com', 'New York');

    INSERT INTO OrderItems2NF VALUES
    (1, 'Laptop',   999.99, 1), (1, 'Mouse',    29.99,  2),
    (2, 'Monitor',  449.99, 1), (3, 'Keyboard', 79.99,  1);");

Console.WriteLine("  Orders2NF: Order header with customer info.");
Console.WriteLine("  OrderItems2NF: Line items referencing Orders2NF.");
Console.WriteLine("  Fixed: Product info no longer partially depends on OrderId alone.");
Console.WriteLine("  Still has: CustomerName/Email/City depend on Customer, not OrderId (violates 3NF).\n");

// =========================================================================
// PART 4: THIRD NORMAL FORM (3NF)
// =========================================================================
Console.WriteLine("--- 4. Third Normal Form (3NF) ---");
Console.WriteLine("Rules: 2NF + no transitive dependencies (non-key columns depend ONLY on the PK).\n");

connection.Execute(@"
    CREATE TABLE Customers (
        Id    INTEGER PRIMARY KEY AUTOINCREMENT,
        Name  TEXT NOT NULL,
        Email TEXT NOT NULL UNIQUE,
        City  TEXT NOT NULL
    );

    CREATE TABLE Products (
        Id    INTEGER PRIMARY KEY AUTOINCREMENT,
        Name  TEXT NOT NULL UNIQUE,
        Price REAL NOT NULL
    );

    CREATE TABLE Orders3NF (
        Id         INTEGER PRIMARY KEY AUTOINCREMENT,
        CustomerId INTEGER NOT NULL,
        OrderDate  TEXT    NOT NULL,
        FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
    );

    CREATE TABLE OrderItems3NF (
        Id        INTEGER PRIMARY KEY AUTOINCREMENT,
        OrderId   INTEGER NOT NULL,
        ProductId INTEGER NOT NULL,
        Quantity  INTEGER NOT NULL,
        UnitPrice REAL    NOT NULL,
        FOREIGN KEY (OrderId)   REFERENCES Orders3NF(Id),
        FOREIGN KEY (ProductId) REFERENCES Products(Id)
    );

    INSERT INTO Customers (Name, Email, City) VALUES
    ('Alice', 'alice@mail.com', 'New York'),
    ('Bob',   'bob@mail.com',   'Chicago');

    INSERT INTO Products (Name, Price) VALUES
    ('Laptop', 999.99), ('Mouse', 29.99), ('Monitor', 449.99), ('Keyboard', 79.99);

    INSERT INTO Orders3NF (CustomerId, OrderDate) VALUES
    (1, '2024-01-15'), (2, '2024-02-10'), (1, '2024-03-05');

    INSERT INTO OrderItems3NF (OrderId, ProductId, Quantity, UnitPrice) VALUES
    (1, 1, 1, 999.99), (1, 2, 2, 29.99),
    (2, 3, 1, 449.99), (3, 4, 1, 79.99);");

Console.WriteLine("  Fully normalized schema:");
Console.WriteLine("    Customers:     Id, Name, Email, City");
Console.WriteLine("    Products:      Id, Name, Price");
Console.WriteLine("    Orders3NF:     Id, CustomerId (FK), OrderDate");
Console.WriteLine("    OrderItems3NF: Id, OrderId (FK), ProductId (FK), Quantity, UnitPrice\n");

// Query the normalized schema
var normalizedQuery = @"
    SELECT o.Id AS OrderId, c.Name AS Customer, o.OrderDate,
           p.Name AS Product, oi.Quantity, oi.UnitPrice,
           oi.Quantity * oi.UnitPrice AS LineTotal
    FROM Orders3NF o
    JOIN Customers c      ON o.CustomerId = c.Id
    JOIN OrderItems3NF oi ON oi.OrderId = o.Id
    JOIN Products p       ON oi.ProductId = p.Id
    ORDER BY o.Id;";

Console.WriteLine($"  Querying normalized data with JOINs:");
Console.WriteLine($"  {"Order",-6} {"Customer",-10} {"Date",-12} {"Product",-10} {"Qty",-5} {"Price",-8} {"Total"}");
Console.WriteLine($"  {new string('-', 58)}");
foreach (var r in connection.Query(normalizedQuery))
    Console.WriteLine($"  {r.OrderId,-6} {r.Customer,-10} {r.OrderDate,-12} {r.Product,-10} {r.Quantity,-5} ${r.UnitPrice,-7:F2} ${r.LineTotal:F2}");

// =========================================================================
// PART 5: RELATIONSHIP TYPES
// =========================================================================
Console.WriteLine("\n--- 5. Relationship Types ---\n");

// One-to-Many
Console.WriteLine("  ONE-TO-MANY (Customer -> Orders):");
Console.WriteLine("  One customer can have many orders.");
var custOrders = connection.Query(@"
    SELECT c.Name, COUNT(o.Id) AS OrderCount
    FROM Customers c LEFT JOIN Orders3NF o ON o.CustomerId = c.Id
    GROUP BY c.Name;");
foreach (var r in custOrders)
    Console.WriteLine($"    {r.Name}: {r.OrderCount} order(s)");

// Many-to-Many
Console.WriteLine("\n  MANY-TO-MANY (Orders <-> Products via OrderItems):");
Console.WriteLine("  One order can have many products; one product can be in many orders.");
Console.WriteLine("  Implemented via junction table 'OrderItems3NF'.");

// One-to-One
connection.Execute(@"
    CREATE TABLE EmployeeProfiles (
        EmployeeId INTEGER PRIMARY KEY,
        Bio        TEXT,
        PhotoUrl   TEXT
    );");
Console.WriteLine("\n  ONE-TO-ONE (Employee <-> Profile):");
Console.WriteLine("  EmployeeProfiles.EmployeeId is both PK and FK — ensures exactly one profile per employee.");

// =========================================================================
// PART 6: COMPARISON
// =========================================================================
Console.WriteLine("\n--- 6. Normalization Trade-offs ---\n");

Console.WriteLine("  | Aspect             | Denormalized          | Normalized (3NF)       |");
Console.WriteLine("  |--------------------|----------------------|------------------------|");
Console.WriteLine("  | Redundancy         | High                 | Minimal                |");
Console.WriteLine("  | Update anomalies   | Possible             | Eliminated             |");
Console.WriteLine("  | Read performance   | Fewer JOINs (faster) | More JOINs (slower)    |");
Console.WriteLine("  | Write performance  | Slower (more data)   | Faster (less data)     |");
Console.WriteLine("  | Storage            | Wastes space         | Efficient              |");
Console.WriteLine("  | Query complexity   | Simple SELECTs       | Requires JOINs         |");

Console.WriteLine("\n=== Database Design Demo Complete ===");
