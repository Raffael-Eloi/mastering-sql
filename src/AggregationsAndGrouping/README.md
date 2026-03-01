# Aggregations and Grouping

## Overview

Aggregate functions compute a single result from a set of input values. Combined with `GROUP BY`, they enable powerful data summarization and analysis.

## Aggregate Functions

| Function   | Description                        |
|------------|------------------------------------|
| `COUNT(*)` | Number of rows                     |
| `COUNT(col)` | Number of non-NULL values in col |
| `COUNT(DISTINCT col)` | Number of unique non-NULL values |
| `SUM(col)` | Sum of all values                  |
| `AVG(col)` | Average of all values              |
| `MIN(col)` | Smallest value                     |
| `MAX(col)` | Largest value                      |

## GROUP BY

Groups rows sharing common values into summary rows. Every column in the `SELECT` list must either be in `GROUP BY` or wrapped in an aggregate function.

```sql
SELECT Category, COUNT(*) AS OrderCount, SUM(Quantity * UnitPrice) AS Revenue
FROM Orders
GROUP BY Category;
```

### Multiple Columns

```sql
SELECT Customer, Category, SUM(Quantity * UnitPrice) AS Spent
FROM Orders
GROUP BY Customer, Category;
```

## HAVING

Filters groups **after** aggregation. Contrast with `WHERE`, which filters rows **before** grouping.

```sql
SELECT Customer, SUM(Quantity * UnitPrice) AS TotalSpent
FROM Orders
GROUP BY Customer
HAVING TotalSpent > 500;
```

### WHERE vs HAVING

| Clause   | Filters        | Operates On          | Can Use Aggregates? |
|----------|----------------|----------------------|---------------------|
| `WHERE`  | Before grouping | Individual rows      | No                  |
| `HAVING` | After grouping  | Aggregated groups    | Yes                 |

## SQL Execution Order

Understanding the logical execution order helps clarify when each clause applies:

1. `FROM` / `JOIN`
2. `WHERE`
3. `GROUP BY`
4. **Aggregate functions**
5. `HAVING`
6. `SELECT`
7. `DISTINCT`
8. `ORDER BY`
9. `LIMIT` / `OFFSET`

## Complexity Notes

- Aggregation requires a full table scan: **O(n)** where n = number of rows.
- `GROUP BY` typically uses hashing or sorting: **O(n)** (hash) or **O(n log n)** (sort).
- `COUNT(DISTINCT col)` is more expensive than `COUNT(*)` due to deduplication.
- Indexes generally do not help aggregation unless the query can use an index-only scan (covering index).

## What This Demo Covers

1. `COUNT`, `COUNT(DISTINCT)`.
2. `SUM` for revenue calculation.
3. `AVG` for average price.
4. `MIN` / `MAX`.
5. `GROUP BY` with single and multiple columns.
6. `HAVING` to filter groups.
7. `WHERE` vs `HAVING` comparison.
