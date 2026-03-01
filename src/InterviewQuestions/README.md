# SQL Interview Questions

## Overview

This project covers classic SQL interview questions commonly asked at software engineering interviews. Each question is solved with working SQL and demonstrates important concepts.

## Questions Covered

### Q1: Find the Nth Highest Salary

**Difficulty**: Easy-Medium

Three approaches demonstrated:
- `LIMIT/OFFSET` (simplest)
- Subquery with `MAX()`
- `DENSE_RANK()` (most generalizable)

**Key Concept**: `DENSE_RANK()` handles ties correctly and generalizes to any N.

### Q2: Find Duplicate Records

**Difficulty**: Easy

```sql
SELECT column, COUNT(*)
FROM table
GROUP BY column
HAVING COUNT(*) > 1;
```

**Key Concept**: `GROUP BY` + `HAVING COUNT(*) > 1` is the standard duplicate-detection pattern.

### Q3: Top-N Per Group

**Difficulty**: Medium

```sql
SELECT * FROM (
    SELECT *, ROW_NUMBER() OVER (PARTITION BY group_col ORDER BY rank_col DESC) AS rn
    FROM table
) WHERE rn <= N;
```

**Key Concept**: `ROW_NUMBER()` with `PARTITION BY` is the standard approach for top-N per group.

### Q4: Running Total

**Difficulty**: Medium

```sql
SUM(Amount) OVER (
    PARTITION BY CustomerId
    ORDER BY OrderDate
    ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
)
```

**Key Concept**: Window frame specification controls which rows contribute to the running calculation.

### Q5: Employees Earning More Than Their Manager

**Difficulty**: Easy

```sql
SELECT e.Name, m.Name AS Manager
FROM Employees e
JOIN Employees m ON e.ManagerId = m.Id
WHERE e.Salary > m.Salary;
```

**Key Concept**: Self-join to compare rows within the same table.

### Q6: Consecutive Records

**Difficulty**: Medium-Hard

Uses `LAG()` window function to compare adjacent rows.

**Key Concept**: `LAG()`/`LEAD()` enable row-to-row comparisons without self-joins.

### Q7: Pivot Table

**Difficulty**: Medium

```sql
SELECT Name,
       MAX(CASE WHEN Subject = 'Math' THEN Score END) AS Math,
       MAX(CASE WHEN Subject = 'Science' THEN Score END) AS Science
FROM Scores
GROUP BY Name;
```

**Key Concept**: `CASE WHEN` inside aggregate functions transforms rows into columns.

### Q8: Find Gaps in a Sequence

**Difficulty**: Medium

**Key Concept**: Compare each ID with the next expected value to find gaps.

### Q9: Percentage of Total

**Difficulty**: Easy-Medium

```sql
SELECT Department,
       SUM(Salary) * 100.0 / (SELECT SUM(Salary) FROM Employees) AS Pct
FROM Employees
GROUP BY Department;
```

**Key Concept**: Scalar subquery for the total allows per-group percentage calculation.

## Interview Tips

1. **Clarify requirements** before writing SQL. Ask about edge cases (NULLs, ties, empty sets).
2. **Start simple**, then optimize. A working solution beats a perfect one you cannot complete.
3. **Know your window functions**: `ROW_NUMBER`, `RANK`, `DENSE_RANK`, `LAG`, `LEAD`.
4. **Self-joins** solve hierarchical comparisons (manager-employee, consecutive rows).
5. **CTEs** improve readability for complex queries — interviewers value clean code.
6. **Think about indexes** and mention them even if not asked to create them.
7. **Handle NULLs explicitly** — `NULL` comparisons are a common pitfall.

## What This Demo Covers

1. Second/Nth highest salary (3 methods).
2. Finding duplicates.
3. Top-N per group with ROW_NUMBER.
4. Running totals with window frames.
5. Self-join comparisons (employee vs manager).
6. Consecutive record detection with LAG.
7. Pivot tables with CASE WHEN.
8. Gap detection in sequences.
9. Percentage of total calculations.
