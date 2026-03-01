using Dapper;
using Microsoft.Data.Sqlite;

Console.WriteLine("=== Transactions ===\n");

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

// Setup
connection.Execute(@"
    CREATE TABLE Accounts (
        Id      INTEGER PRIMARY KEY AUTOINCREMENT,
        Name    TEXT    NOT NULL,
        Balance REAL    NOT NULL CHECK(Balance >= 0)
    );

    INSERT INTO Accounts (Name, Balance) VALUES
    ('Alice', 1000.00),
    ('Bob',   500.00),
    ('Carol', 750.00);");

void PrintBalances(string label)
{
    Console.WriteLine($"\n  {label}:");
    foreach (var a in connection.Query("SELECT * FROM Accounts ORDER BY Id;"))
        Console.WriteLine($"    {a.Name,-8} ${a.Balance:F2}");
    Console.WriteLine();
}

PrintBalances("Initial balances");

// ---------------------------------------------------------------------------
// 1. Successful transaction (COMMIT)
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. Successful Transaction (COMMIT) ---");
Console.WriteLine("Transfer $200 from Alice to Bob.\n");

Console.WriteLine("  SQL: BEGIN TRANSACTION;");
Console.WriteLine("  SQL: UPDATE Accounts SET Balance = Balance - 200 WHERE Name = 'Alice';");
Console.WriteLine("  SQL: UPDATE Accounts SET Balance = Balance + 200 WHERE Name = 'Bob';");
Console.WriteLine("  SQL: COMMIT;\n");

using (var tx = connection.BeginTransaction())
{
    connection.Execute("UPDATE Accounts SET Balance = Balance - 200 WHERE Name = 'Alice';", transaction: tx);
    connection.Execute("UPDATE Accounts SET Balance = Balance + 200 WHERE Name = 'Bob';", transaction: tx);
    tx.Commit();
}

PrintBalances("After successful transfer");

// ---------------------------------------------------------------------------
// 2. Failed transaction (ROLLBACK)
// ---------------------------------------------------------------------------
Console.WriteLine("--- 2. Failed Transaction (ROLLBACK) ---");
Console.WriteLine("Attempt to transfer $5000 from Bob to Carol (insufficient funds).\n");

Console.WriteLine("  SQL: BEGIN TRANSACTION;");
Console.WriteLine("  SQL: UPDATE Accounts SET Balance = Balance - 5000 WHERE Name = 'Bob';");
Console.WriteLine("  SQL: -- This will fail due to CHECK(Balance >= 0)");
Console.WriteLine("  SQL: ROLLBACK;\n");

try
{
    using var tx = connection.BeginTransaction();
    // This will fail because Bob only has $700 and CHECK constraint prevents negative balance
    connection.Execute("UPDATE Accounts SET Balance = Balance - 5000 WHERE Name = 'Bob';", transaction: tx);
    connection.Execute("UPDATE Accounts SET Balance = Balance + 5000 WHERE Name = 'Carol';", transaction: tx);
    tx.Commit();
}
catch (SqliteException ex)
{
    Console.WriteLine($"  Transaction failed: {ex.Message}");
    Console.WriteLine("  Transaction was rolled back automatically.");
}

PrintBalances("After failed transfer (balances unchanged)");

// ---------------------------------------------------------------------------
// 3. Manual ROLLBACK
// ---------------------------------------------------------------------------
Console.WriteLine("--- 3. Manual ROLLBACK ---");
Console.WriteLine("Start a transfer but decide to cancel it.\n");

using (var tx = connection.BeginTransaction())
{
    connection.Execute("UPDATE Accounts SET Balance = Balance - 100 WHERE Name = 'Alice';", transaction: tx);
    connection.Execute("UPDATE Accounts SET Balance = Balance + 100 WHERE Name = 'Carol';", transaction: tx);

    // Check a business rule — e.g., Carol's balance should not exceed 1000
    var carolBalance = connection.ExecuteScalar<double>(
        "SELECT Balance FROM Accounts WHERE Name = 'Carol';", transaction: tx);
    Console.WriteLine($"  Carol's pending balance: ${carolBalance:F2}");

    if (carolBalance > 1000)
    {
        Console.WriteLine("  Business rule violated — rolling back.");
        tx.Rollback();
    }
    else
    {
        Console.WriteLine("  Business rule satisfied — committing.");
        tx.Commit();
    }
}

PrintBalances("After manual rollback check");

// ---------------------------------------------------------------------------
// 4. Savepoints
// ---------------------------------------------------------------------------
Console.WriteLine("--- 4. Savepoints ---");
Console.WriteLine("Savepoints allow partial rollback within a transaction.\n");

Console.WriteLine("  SQL: BEGIN TRANSACTION;");
Console.WriteLine("  SQL: UPDATE ... (Alice -> Bob $50)");
Console.WriteLine("  SQL: SAVEPOINT transfer_to_carol;");
Console.WriteLine("  SQL: UPDATE ... (Alice -> Carol $300)");
Console.WriteLine("  SQL: ROLLBACK TO transfer_to_carol;  -- undo only Carol's part");
Console.WriteLine("  SQL: COMMIT;\n");

using (var tx = connection.BeginTransaction())
{
    // First transfer — Alice to Bob $50
    connection.Execute("UPDATE Accounts SET Balance = Balance - 50 WHERE Name = 'Alice';", transaction: tx);
    connection.Execute("UPDATE Accounts SET Balance = Balance + 50 WHERE Name = 'Bob';", transaction: tx);
    Console.WriteLine("  Step 1: Transferred $50 from Alice to Bob.");

    // Create a savepoint before the second transfer
    connection.Execute("SAVEPOINT transfer_to_carol;", transaction: tx);

    // Second transfer — Alice to Carol $300
    connection.Execute("UPDATE Accounts SET Balance = Balance - 300 WHERE Name = 'Alice';", transaction: tx);
    connection.Execute("UPDATE Accounts SET Balance = Balance + 300 WHERE Name = 'Carol';", transaction: tx);
    Console.WriteLine("  Step 2: Transferred $300 from Alice to Carol (pending).");

    var aliceBalance = connection.ExecuteScalar<double>(
        "SELECT Balance FROM Accounts WHERE Name = 'Alice';", transaction: tx);
    Console.WriteLine($"  Alice's pending balance: ${aliceBalance:F2}");

    // Decide to undo only the second transfer
    Console.WriteLine("  Rolling back to savepoint (undoing Carol's transfer only)...");
    connection.Execute("ROLLBACK TO transfer_to_carol;", transaction: tx);

    // Release the savepoint
    connection.Execute("RELEASE SAVEPOINT transfer_to_carol;", transaction: tx);

    // Commit — only the first transfer survives
    tx.Commit();
    Console.WriteLine("  Committed: only Alice->Bob $50 transfer kept.");
}

PrintBalances("After savepoint demo");

// ---------------------------------------------------------------------------
// 5. ACID properties summary
// ---------------------------------------------------------------------------
Console.WriteLine("--- 5. ACID Properties ---\n");
Console.WriteLine("  A - Atomicity:   All operations in a transaction succeed or all fail.");
Console.WriteLine("  C - Consistency: Database moves from one valid state to another.");
Console.WriteLine("  I - Isolation:   Concurrent transactions do not interfere with each other.");
Console.WriteLine("  D - Durability:  Committed changes survive system failures.");

Console.WriteLine("\n=== Transactions Demo Complete ===");
