# SQL Joins

## Overview

Joins combine rows from two or more tables based on a related column. They are the primary mechanism for querying normalized relational data.

## Join Types

### INNER JOIN

Returns only rows where the join condition matches in **both** tables.

```sql
SELECT e.Name, d.Name
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.Id;
```

### LEFT JOIN (LEFT OUTER JOIN)

Returns **all** rows from the left table. If no match exists in the right table, NULLs are returned for right-side columns.

```sql
SELECT e.Name, d.Name
FROM Employees e
LEFT JOIN Departments d ON e.DepartmentId = d.Id;
```

### RIGHT JOIN

Returns **all** rows from the right table. SQLite does not support `RIGHT JOIN` directly — swap the table order and use `LEFT JOIN` instead.

```sql
-- Simulated RIGHT JOIN in SQLite
SELECT e.Name, d.Name
FROM Departments d
LEFT JOIN Employees e ON e.DepartmentId = d.Id;
```

### FULL OUTER JOIN

Returns all rows from both tables. Can be simulated in SQLite using `UNION` of two `LEFT JOIN` queries.

### CROSS JOIN

Produces the **Cartesian product** — every row from the first table paired with every row from the second. Useful for generating combinations.

```sql
SELECT e.Name, d.Name
FROM Employees e
CROSS JOIN Departments d;
```

### Self Join

Joins a table to itself. Common for hierarchical data (employee-manager, category-subcategory).

```sql
SELECT e.Name AS Employee, m.Name AS Manager
FROM Employees e
LEFT JOIN Employees m ON e.ManagerId = m.Id;
```

## Visual Summary

```
INNER JOIN:  A ∩ B       (only matching rows)
LEFT JOIN:   A ∪ (A ∩ B) (all of A, matching B)
RIGHT JOIN:  (A ∩ B) ∪ B (matching A, all of B)
FULL JOIN:   A ∪ B       (all rows from both)
CROSS JOIN:  A × B       (Cartesian product)
```

## Complexity Notes

| Join Type   | Nested Loop | Hash Join    | Sort-Merge   |
|-------------|-------------|--------------|--------------|
| INNER       | O(n * m)    | O(n + m)     | O(n log n + m log m) |
| LEFT/RIGHT  | O(n * m)    | O(n + m)     | O(n log n + m log m) |
| CROSS       | O(n * m)    | N/A          | N/A          |

SQLite primarily uses nested-loop joins. Indexes on join columns dramatically reduce the inner loop cost from O(m) to O(log m).

## What This Demo Covers

1. INNER JOIN between Employees and Departments.
2. LEFT JOIN showing unmatched employees.
3. RIGHT JOIN simulation in SQLite.
4. FULL OUTER JOIN simulation using UNION.
5. CROSS JOIN with Cartesian product.
6. Self Join for employee-manager hierarchy.
7. Multi-table join across three tables.
