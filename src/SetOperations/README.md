# Set Operations

## Overview

Set operations combine results from two or more `SELECT` statements. They treat each query result as a mathematical set and apply union, intersection, or difference operations.

## Requirements

Both `SELECT` statements must have:
- The **same number of columns**.
- **Compatible data types** in corresponding positions.

## Operations

### UNION

Combines all rows from both queries, **removing duplicates**.

```sql
SELECT Name FROM TableA
UNION
SELECT Name FROM TableB;
```

### UNION ALL

Combines all rows from both queries, **keeping duplicates**. Faster than `UNION` because it skips deduplication.

```sql
SELECT Name FROM TableA
UNION ALL
SELECT Name FROM TableB;
```

### INTERSECT

Returns only rows that appear in **both** queries.

```sql
SELECT Name FROM TableA
INTERSECT
SELECT Name FROM TableB;
```

### EXCEPT

Returns rows from the **first** query that do **not** appear in the second query. (Called `MINUS` in Oracle.)

```sql
SELECT Name FROM TableA
EXCEPT
SELECT Name FROM TableB;
```

## Visual Summary

```
A = {1, 2, 3, 4}
B = {3, 4, 5, 6}

UNION:     {1, 2, 3, 4, 5, 6}
UNION ALL: {1, 2, 3, 4, 3, 4, 5, 6}  (duplicates kept)
INTERSECT: {3, 4}
EXCEPT:    {1, 2}                     (A minus B)
```

## ORDER BY with Set Operations

`ORDER BY` applies to the **final combined result** and must be placed at the very end:

```sql
SELECT Name FROM TableA
UNION
SELECT Name FROM TableB
ORDER BY Name;
```

## Complexity Notes

| Operation    | Complexity       | Notes                                    |
|--------------|------------------|------------------------------------------|
| `UNION`      | O(n + m) + sort  | Requires deduplication (sort or hash)    |
| `UNION ALL`  | O(n + m)         | No deduplication — fastest               |
| `INTERSECT`  | O(n + m) + sort  | Must find common rows                    |
| `EXCEPT`     | O(n + m) + sort  | Must find rows unique to first set       |

Where n = rows in first query, m = rows in second query.

## Practical Use Cases

- **UNION**: Combine data from multiple sources (e.g., different years).
- **UNION ALL**: Append datasets without deduplication overhead.
- **INTERSECT**: Find common elements (e.g., customers active in both years).
- **EXCEPT**: Find differences (e.g., customers lost from last year).

## What This Demo Covers

1. `UNION` for deduplication combining.
2. `UNION ALL` for preserving duplicates.
3. `INTERSECT` for finding common rows.
4. `EXCEPT` for finding differences (both directions).
5. Year-over-year customer analysis (practical scenario).
6. `ORDER BY` with set operations.
