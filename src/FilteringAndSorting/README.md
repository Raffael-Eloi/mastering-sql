# Filtering and Sorting

## Overview

Filtering narrows down result sets using conditions; sorting controls the order in which rows are returned. Together they form the backbone of every practical SQL query.

## Key Clauses

### WHERE

Filters rows based on a condition. Only rows where the condition evaluates to `TRUE` are included.

```sql
SELECT * FROM Products WHERE Price > 100;
SELECT * FROM Products WHERE Category = 'Electronics' AND Price < 500;
SELECT * FROM Products WHERE NOT Category = 'Furniture';
```

### LIKE — Pattern Matching

| Pattern  | Meaning                          |
|----------|----------------------------------|
| `%`      | Matches zero or more characters  |
| `_`      | Matches exactly one character    |

```sql
SELECT * FROM Products WHERE Name LIKE 'M%';       -- starts with M
SELECT * FROM Products WHERE Name LIKE '%desk%';    -- contains 'desk'
SELECT * FROM Products WHERE Name LIKE '___';       -- exactly 3 characters
```

### IN — Set Membership

```sql
SELECT * FROM Products WHERE Category IN ('Furniture', 'Stationery');
```

Equivalent to multiple `OR` conditions but more readable.

### BETWEEN — Range Filtering

```sql
SELECT * FROM Products WHERE Price BETWEEN 50 AND 500;
```

`BETWEEN` is inclusive on both ends: `Price >= 50 AND Price <= 500`.

### IS NULL / IS NOT NULL

```sql
SELECT * FROM Products WHERE Rating IS NULL;
SELECT * FROM Products WHERE Rating IS NOT NULL;
```

### ORDER BY — Sorting

```sql
SELECT * FROM Products ORDER BY Price DESC;
SELECT * FROM Products ORDER BY Category ASC, Price DESC;
```

- `ASC` (default) — ascending order.
- `DESC` — descending order.
- Multiple columns: sorts by the first column, then breaks ties with subsequent columns.

### LIMIT / OFFSET — Pagination

```sql
SELECT * FROM Products ORDER BY Name LIMIT 10 OFFSET 20;
```

- `LIMIT n` — return at most `n` rows.
- `OFFSET m` — skip the first `m` rows.

## Complexity Notes

| Operation              | Without Index | With Index   |
|------------------------|---------------|--------------|
| `WHERE` equality       | O(n)          | O(log n)     |
| `WHERE` range          | O(n)          | O(log n + k) |
| `LIKE 'prefix%'`      | O(n)          | O(log n + k) |
| `LIKE '%substring%'`   | O(n)          | O(n) — no index help |
| `ORDER BY`             | O(n log n)    | O(n) if index-ordered |
| `LIMIT/OFFSET`         | Still must sort/scan to offset | Same |

Where `n` = total rows, `k` = matching rows.

## What This Demo Covers

1. Basic `WHERE` with comparison operators.
2. Compound conditions with `AND`, `OR`, `NOT`.
3. Pattern matching with `LIKE`.
4. Set membership with `IN`.
5. Range filtering with `BETWEEN`.
6. Single and multi-column `ORDER BY`.
7. Pagination with `LIMIT`/`OFFSET`.
8. `NULL` checks with `IS NULL` / `IS NOT NULL`.
