# Subqueries

## Overview

A subquery is a SQL query nested inside another query. Subqueries can appear in `SELECT`, `FROM`, `WHERE`, and `HAVING` clauses. They enable complex filtering and computation that would be difficult or impossible with a single-level query.

## Types of Subqueries

### Scalar Subquery

Returns a single value (one row, one column). Can be used anywhere a single value is expected.

```sql
SELECT Name, Salary
FROM Employees
WHERE Salary > (SELECT AVG(Salary) FROM Employees);
```

### IN Subquery

Returns a list of values. The outer query checks if a value matches any item in the list.

```sql
SELECT Name FROM Employees
WHERE DepartmentId IN (SELECT Id FROM Departments WHERE Name = 'Engineering');
```

### EXISTS / NOT EXISTS

Returns `TRUE` if the subquery produces any rows. More efficient than `IN` for large result sets because it stops at the first match.

```sql
SELECT e.Name FROM Employees e
WHERE EXISTS (
    SELECT 1 FROM Orders o WHERE o.EmployeeId = e.Id
);
```

### Correlated Subquery

References columns from the outer query. The subquery is re-evaluated for **each row** of the outer query.

```sql
SELECT e.Name, e.Salary
FROM Employees e
WHERE e.Salary = (
    SELECT MAX(e2.Salary) FROM Employees e2
    WHERE e2.DepartmentId = e.DepartmentId  -- references outer query
);
```

### Derived Table (Subquery in FROM)

A subquery in the `FROM` clause acts as a temporary table (also called an inline view).

```sql
SELECT Department, TotalRevenue
FROM (
    SELECT d.Name AS Department, SUM(o.Amount) AS TotalRevenue
    FROM Departments d
    JOIN Employees e ON e.DepartmentId = d.Id
    JOIN Orders o ON o.EmployeeId = e.Id
    GROUP BY d.Name
) AS Summary
WHERE TotalRevenue > 1000;
```

## Complexity Notes

| Subquery Type      | Complexity                        | Notes                                    |
|--------------------|-----------------------------------|------------------------------------------|
| Scalar             | O(n) for inner query              | Executed once                            |
| IN                 | O(n * m) worst case               | Can be optimized to hash lookup          |
| EXISTS             | O(n * m) worst case               | Short-circuits on first match            |
| Correlated         | O(n * m) — once per outer row     | Most expensive; consider rewriting as JOIN |
| Derived Table      | O(inner query) + O(outer query)   | Materialized once                        |

Where n = outer rows, m = inner rows.

## When to Use Subqueries vs JOINs

- Use **subqueries** when you need a computed value for comparison (e.g., average, max).
- Use **EXISTS** for existence checks — often faster than `IN` for large datasets.
- Consider rewriting **correlated subqueries** as `JOIN` for better performance.
- Use **derived tables** to pre-aggregate data before joining.

## What This Demo Covers

1. Scalar subqueries for value comparison.
2. Subqueries in `SELECT` for computed columns.
3. `IN` / `NOT IN` subqueries for set membership.
4. `EXISTS` / `NOT EXISTS` for existence checks.
5. Correlated subqueries for per-row calculations.
6. Derived tables (subqueries in `FROM`).
