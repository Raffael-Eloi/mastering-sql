# CRUD Operations

## Overview

CRUD stands for **Create, Read, Update, Delete** — the four fundamental operations for persistent storage. Every database-backed application relies on these operations.

## SQL Statements

| Operation | SQL Statement | Dapper Method                    |
|-----------|---------------|----------------------------------|
| Create    | `INSERT`      | `connection.Execute()`           |
| Read      | `SELECT`      | `connection.Query<T>()`          |
| Update    | `UPDATE`      | `connection.Execute()`           |
| Delete    | `DELETE`      | `connection.Execute()`           |

## Examples

### INSERT (Create)

```sql
INSERT INTO Products (Name, Category, Price, Stock)
VALUES (@Name, @Category, @Price, @Stock);
```

Dapper supports bulk inserts by passing a collection of parameters:

```csharp
connection.Execute(insertSql, listOfProducts);
```

### SELECT (Read)

```sql
SELECT * FROM Products WHERE Category = @Category;
```

Dapper provides several query methods:

- `Query<T>()` — returns `IEnumerable<T>` (multiple rows).
- `QuerySingle<T>()` — returns exactly one row; throws if 0 or 2+.
- `QueryFirstOrDefault<T>()` — returns the first row or `default`.
- `ExecuteScalar<T>()` — returns a single scalar value.

### UPDATE

```sql
UPDATE Products SET Price = @Price WHERE Id = @Id;
```

Returns the number of affected rows.

### DELETE

```sql
DELETE FROM Products WHERE Id = @Id;
```

Returns the number of deleted rows.

## Complexity Notes

| Operation | Without Index | With Index (on filter column) |
|-----------|---------------|-------------------------------|
| INSERT    | O(1) amortized | O(log n) — index maintenance  |
| SELECT    | O(n)          | O(log n)                      |
| UPDATE    | O(n)          | O(log n) + O(log n) per index |
| DELETE    | O(n)          | O(log n) + index cleanup      |

## What This Demo Covers

1. Inserting single and bulk rows with Dapper.
2. Retrieving inserted row IDs with `last_insert_rowid()`.
3. Querying with `Query`, `QuerySingle`, and `ExecuteScalar`.
4. Updating single rows and bulk conditional updates.
5. Deleting by ID and by condition.
