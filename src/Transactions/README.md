# Transactions

## Overview

A transaction is a sequence of SQL operations executed as a single logical unit of work. Either **all** operations succeed (COMMIT) or **none** do (ROLLBACK). Transactions are essential for maintaining data integrity, especially during operations that involve multiple related changes.

## ACID Properties

| Property      | Description                                                         |
|---------------|---------------------------------------------------------------------|
| **Atomicity**   | All operations in a transaction succeed or all are rolled back.    |
| **Consistency** | The database transitions from one valid state to another.          |
| **Isolation**   | Concurrent transactions do not see each other's uncommitted data.  |
| **Durability**  | Once committed, changes persist even after system failures.         |

## Transaction Commands

### BEGIN / COMMIT

```sql
BEGIN TRANSACTION;
UPDATE Accounts SET Balance = Balance - 200 WHERE Name = 'Alice';
UPDATE Accounts SET Balance = Balance + 200 WHERE Name = 'Bob';
COMMIT;
```

### ROLLBACK

Undoes all changes since `BEGIN`:

```sql
BEGIN TRANSACTION;
UPDATE Accounts SET Balance = Balance - 5000 WHERE Name = 'Bob';
-- Oops, insufficient funds
ROLLBACK;
```

### Savepoints

Allow partial rollback within a transaction:

```sql
BEGIN TRANSACTION;
UPDATE Accounts SET Balance = Balance - 50 WHERE Name = 'Alice';
UPDATE Accounts SET Balance = Balance + 50 WHERE Name = 'Bob';

SAVEPOINT before_carol;
UPDATE Accounts SET Balance = Balance - 300 WHERE Name = 'Alice';
UPDATE Accounts SET Balance = Balance + 300 WHERE Name = 'Carol';

-- Undo only Carol's transfer
ROLLBACK TO before_carol;
RELEASE SAVEPOINT before_carol;

COMMIT;  -- Only Alice->Bob transfer is committed
```

## Using Transactions with Dapper / ADO.NET

```csharp
using var tx = connection.BeginTransaction();
try
{
    connection.Execute("UPDATE ...", new { ... }, transaction: tx);
    connection.Execute("UPDATE ...", new { ... }, transaction: tx);
    tx.Commit();
}
catch
{
    tx.Rollback();
    throw;
}
```

## Isolation Levels (General SQL)

| Level              | Dirty Read | Non-Repeatable Read | Phantom Read |
|--------------------|------------|---------------------|--------------|
| READ UNCOMMITTED   | Yes        | Yes                 | Yes          |
| READ COMMITTED     | No         | Yes                 | Yes          |
| REPEATABLE READ    | No         | No                  | Yes          |
| SERIALIZABLE       | No         | No                  | No           |

SQLite uses a simplified model with **DEFERRED**, **IMMEDIATE**, and **EXCLUSIVE** locking modes.

## What This Demo Covers

1. Successful transaction with `COMMIT`.
2. Failed transaction with automatic rollback (constraint violation).
3. Manual `ROLLBACK` based on business logic.
4. Savepoints for partial rollback.
5. ACID properties summary.
