# Query Optimization

## Overview

Query optimization is the process of improving SQL query performance by understanding how the database engine executes queries and structuring queries and indexes to minimize resource usage.

## EXPLAIN QUERY PLAN

SQLite's query plan analyzer reveals how a query will be executed:

```sql
EXPLAIN QUERY PLAN SELECT * FROM Products WHERE CategoryId = 1;
```

### Common Plan Terms

| Term                  | Meaning                                              |
|-----------------------|------------------------------------------------------|
| `SCAN TABLE`          | Full table scan — reads every row (slow for large tables) |
| `SEARCH TABLE`        | Index-assisted lookup (fast)                         |
| `USING INDEX`         | Specifies which index is used                        |
| `USING COVERING INDEX`| All needed data is in the index (fastest)            |
| `USING TEMP B-TREE`   | Temporary sort operation (for ORDER BY, GROUP BY)    |

## Index Strategies

### Single-Column Index

```sql
CREATE INDEX idx_price ON Products(Price);
```

### Composite Index

```sql
CREATE INDEX idx_cat_price ON Products(CategoryId, Price);
```

Follows the **leftmost prefix rule** — this index helps:
- `WHERE CategoryId = 1` (uses first column)
- `WHERE CategoryId = 1 AND Price > 100` (uses both)
- Does NOT help: `WHERE Price > 100` alone

### Covering Index

Includes all columns the query needs, eliminating table lookups:

```sql
CREATE INDEX idx_covering ON Products(CategoryId, Price, Name);
-- This query never touches the table:
SELECT Name, Price FROM Products WHERE CategoryId = 1;
```

## The N+1 Problem

One of the most common performance issues in application code:

```
BAD (N+1):
  SELECT * FROM Categories;                         -- 1 query
  For each category:
    SELECT * FROM Products WHERE CategoryId = ?;    -- N queries

GOOD (Single JOIN):
  SELECT c.Name, p.Name, p.Price
  FROM Categories c
  JOIN Products p ON p.CategoryId = c.Id;           -- 1 query
```

## Optimization Techniques

### 1. Avoid SELECT *

```sql
-- Bad: fetches all columns, prevents covering index
SELECT * FROM Products WHERE CategoryId = 1;

-- Good: only needed columns
SELECT Name, Price FROM Products WHERE CategoryId = 1;
```

### 2. Index JOIN Columns

```sql
CREATE INDEX idx_orders_productid ON Orders(ProductId);
```

### 3. Avoid Functions on Indexed Columns

```sql
-- Bad: breaks index usage
WHERE UPPER(Name) = 'LAPTOP'

-- Good: use consistent casing or collation
WHERE Name = 'Laptop'
```

### 4. Use LIMIT for Pagination

```sql
SELECT * FROM Orders ORDER BY OrderDate DESC LIMIT 10;
```

### 5. Batch Operations

```sql
-- Bad: N individual inserts
INSERT INTO Products VALUES (...);
INSERT INTO Products VALUES (...);

-- Good: batch in a transaction
BEGIN TRANSACTION;
INSERT INTO Products VALUES (...);
INSERT INTO Products VALUES (...);
COMMIT;
```

## Complexity Comparison

| Scenario                    | Without Index | With Index      |
|-----------------------------|---------------|-----------------|
| Point lookup (WHERE =)      | O(n)          | O(log n)        |
| Range scan (BETWEEN)        | O(n)          | O(log n + k)    |
| JOIN (nested loop)          | O(n * m)      | O(n * log m)    |
| ORDER BY                    | O(n log n)    | O(n) if indexed |
| GROUP BY                    | O(n log n)    | O(n) if indexed |

## Optimization Checklist

1. Use `EXPLAIN QUERY PLAN` before and after changes.
2. Create indexes matching `WHERE`, `JOIN`, and `ORDER BY` patterns.
3. Prefer composite indexes over multiple single-column indexes.
4. Use covering indexes for frequently-run queries.
5. Avoid `SELECT *`.
6. Fix N+1 problems with JOINs or batch queries.
7. Use `LIMIT` for pagination.
8. Do not apply functions to indexed columns in `WHERE`.
9. Run `ANALYZE` to update query planner statistics.

## What This Demo Covers

1. Reading EXPLAIN QUERY PLAN output.
2. Index impact on query plans (before/after).
3. Covering indexes.
4. JOIN optimization with indexes.
5. N+1 problem demonstration and fix.
6. SELECT * vs specific columns.
7. Subquery vs JOIN comparison.
8. LIMIT for early termination.
