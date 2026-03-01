# Common Table Expressions (CTEs)

## Overview

A Common Table Expression (CTE) is a named temporary result set defined with the `WITH` keyword. It exists only for the duration of the query it precedes and improves readability, modularity, and enables recursive queries.

## Syntax

```sql
WITH cte_name AS (
    SELECT ...
)
SELECT * FROM cte_name;
```

## Regular CTEs

### Single CTE

```sql
WITH HighEarners AS (
    SELECT Name, Salary FROM Employees WHERE Salary > 100000
)
SELECT * FROM HighEarners;
```

### Multiple CTEs

```sql
WITH
DeptStats AS (
    SELECT Department, AVG(Salary) AS AvgSalary FROM Employees GROUP BY Department
),
TopDepts AS (
    SELECT * FROM DeptStats WHERE AvgSalary > 100000
)
SELECT * FROM TopDepts;
```

## Recursive CTEs

Recursive CTEs have two parts:
1. **Base case** (anchor member): the starting rows.
2. **Recursive case**: references the CTE itself to build subsequent rows.

```sql
WITH RECURSIVE OrgChart AS (
    -- Base: CEO (no manager)
    SELECT Id, Name, 0 AS Level
    FROM Employees WHERE ManagerId IS NULL

    UNION ALL

    -- Recursive: employees reporting to someone already in OrgChart
    SELECT e.Id, e.Name, oc.Level + 1
    FROM Employees e
    INNER JOIN OrgChart oc ON e.ManagerId = oc.Id
)
SELECT * FROM OrgChart;
```

### Common Recursive CTE Use Cases

| Use Case               | Description                                    |
|------------------------|------------------------------------------------|
| Org charts             | Employee-manager hierarchy traversal           |
| Category trees         | Nested category/subcategory navigation         |
| Bill of materials      | Product component breakdown                    |
| Graph traversal        | Finding paths in graph-like data               |
| Number series          | Generating sequential numbers                  |

## CTEs vs Subqueries vs Temp Tables

| Feature          | CTE                    | Subquery              | Temp Table           |
|------------------|------------------------|-----------------------|----------------------|
| Readability      | High                   | Low (nested)          | Medium               |
| Reusability      | Within one query       | Single use            | Across queries       |
| Recursive        | Yes                    | No                    | No                   |
| Performance      | Same as subquery       | Same as CTE           | May be faster (materialized) |
| Scope            | Single statement       | Single use            | Session/connection   |

## Complexity Notes

- Regular CTEs: Same cost as equivalent subquery — the optimizer typically inlines them.
- Recursive CTEs: O(d * b) where d = depth, b = branching factor. Each level produces a new set of rows.
- SQLite evaluates CTEs as if they were subqueries (no materialization optimization).
- Recursive CTEs must have a termination condition to avoid infinite loops.

## What This Demo Covers

1. Basic single CTE.
2. Multiple CTEs in one query.
3. CTE with JOIN.
4. Recursive CTE for org chart hierarchy.
5. Recursive CTE for number series generation.
6. Recursive CTE for Fibonacci sequence.
7. CTE for complex query refactoring.
