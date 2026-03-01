# Indexes

## Overview

An index is a data structure that improves the speed of data retrieval at the cost of additional storage and slower writes. Indexes work like a book's index — instead of scanning every page, you look up the topic and jump directly to the relevant page.

## Index Types

### Single-Column Index

```sql
CREATE INDEX idx_products_category ON Products(Category);
```

Speeds up queries filtering or sorting by `Category`.

### Composite (Multi-Column) Index

```sql
CREATE INDEX idx_products_category_price ON Products(Category, Price);
```

Useful when queries filter on both columns. Follows the **leftmost prefix rule** — this index helps queries filtering on `Category` alone or `(Category, Price)`, but NOT `Price` alone.

### UNIQUE Index

```sql
CREATE UNIQUE INDEX idx_products_sku ON Products(Sku);
```

Enforces uniqueness and provides fast lookups. A `UNIQUE` constraint automatically creates a unique index.

### Partial Index

```sql
CREATE INDEX idx_products_expensive ON Products(Price) WHERE Price > 200;
```

Only indexes rows matching the `WHERE` condition. Smaller and more efficient when queries always include the same condition.

## EXPLAIN QUERY PLAN

SQLite's query plan analyzer shows how queries are executed:

```sql
EXPLAIN QUERY PLAN SELECT * FROM Products WHERE Category = 'Electronics';
```

Common output terms:
- **SCAN** — full table scan (no useful index).
- **SEARCH** — index-assisted lookup (good).
- **USING INDEX** — identifies which index is used.
- **USING COVERING INDEX** — all needed columns are in the index (best case).

## When to Create Indexes

Create indexes on columns used in:
- `WHERE` clauses (filtering).
- `JOIN` conditions.
- `ORDER BY` clauses (sorting).
- `GROUP BY` clauses.

Avoid over-indexing:
- Each index adds write overhead (`INSERT`, `UPDATE`, `DELETE`).
- Indexes consume disk space.
- Rarely-queried columns do not benefit from indexes.

## Complexity Notes

| Operation        | Without Index | With B-Tree Index |
|------------------|---------------|-------------------|
| Point lookup     | O(n)          | O(log n)          |
| Range scan       | O(n)          | O(log n + k)      |
| INSERT           | O(1)          | O(log n) per index |
| UPDATE           | O(n)          | O(log n) per index |
| DELETE           | O(n)          | O(log n) per index |
| Storage          | 0 extra       | O(n) per index     |

Where n = total rows, k = matching rows.

## What This Demo Covers

1. Query plans without any index (full table scan).
2. Single-column index creation and its effect.
3. Composite index for multi-column filtering.
4. UNIQUE index for SKU lookups.
5. Listing all indexes on a table.
6. Index usage for `ORDER BY`.
7. Partial indexes with `WHERE` clause.
8. Dropping indexes.
