# Views

## Overview

A view is a virtual table defined by a SQL query. It does not store data itself — every time you query a view, the underlying SQL is executed. Views simplify complex queries, provide a layer of abstraction, and can restrict access to specific columns or rows.

## Key Operations

### CREATE VIEW

```sql
CREATE VIEW vw_EmployeeDirectory AS
SELECT e.FirstName || ' ' || e.LastName AS FullName,
       d.Name AS Department,
       e.Salary
FROM Employees e
JOIN Departments d ON e.DepartmentId = d.Id;
```

### Querying a View

Views are queried like regular tables:

```sql
SELECT * FROM vw_EmployeeDirectory WHERE Salary > 100000;
```

### DROP VIEW

```sql
DROP VIEW IF EXISTS vw_EmployeeDirectory;
```

## Benefits of Views

| Benefit          | Description                                                    |
|------------------|----------------------------------------------------------------|
| **Simplification** | Hide complex JOINs and aggregations behind a simple name.    |
| **Abstraction**    | Change the underlying schema without breaking consuming code. |
| **Security**       | Expose only specific columns/rows to users.                   |
| **Reusability**    | Define a query once, use it in many places.                   |

## Limitations

- **Not materialized** (in SQLite): The view query runs every time. No cached results.
- **Read-only** (in SQLite): You cannot `INSERT`, `UPDATE`, or `DELETE` through a view.
- **No parameters**: Views cannot accept parameters. Use parameterized queries or functions instead.

## Views vs Materialized Views

| Feature              | View              | Materialized View        |
|----------------------|-------------------|--------------------------|
| Stores data          | No                | Yes                      |
| Query performance    | Same as base query | Faster (pre-computed)    |
| Data freshness       | Always current    | Stale until refreshed    |
| Storage cost         | None              | Additional disk space    |
| SQLite support       | Yes               | No                       |

## Complexity Notes

- `CREATE VIEW`: O(1) — only stores the query definition.
- Querying a view: Same complexity as executing the underlying SQL.
- `DROP VIEW`: O(1) — removes metadata only.
- Views add no performance benefit in SQLite (no caching), but improve code organization and maintainability.

## What This Demo Covers

1. Creating a simple view with JOIN.
2. Aggregation view for department statistics.
3. Filtering a view with WHERE.
4. Joining a view with another table.
5. `CREATE VIEW IF NOT EXISTS`.
6. Listing all views in the database.
7. Inspecting view definitions.
8. Dropping a view.
