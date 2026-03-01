# Window Functions

## Overview

Window functions perform calculations across a set of rows **related to the current row**, without collapsing them into a single output row (unlike `GROUP BY`). Each row retains its identity while gaining access to aggregate-like computations.

## Syntax

```sql
function_name() OVER (
    [PARTITION BY column]
    [ORDER BY column]
    [ROWS BETWEEN frame_start AND frame_end]
)
```

## Window Functions Reference

### Ranking Functions

| Function       | Description                                          |
|----------------|------------------------------------------------------|
| `ROW_NUMBER()` | Unique sequential number (1, 2, 3...) per partition  |
| `RANK()`       | Rank with gaps after ties (1, 2, 2, 4)              |
| `DENSE_RANK()` | Rank without gaps (1, 2, 2, 3)                      |
| `NTILE(n)`     | Divides rows into `n` roughly equal buckets          |

### Value Functions

| Function         | Description                                     |
|------------------|-------------------------------------------------|
| `LAG(col, n)`    | Value from `n` rows before the current row      |
| `LEAD(col, n)`   | Value from `n` rows after the current row       |
| `FIRST_VALUE(col)` | First value in the window frame              |
| `LAST_VALUE(col)`  | Last value in the window frame               |

### Aggregate Window Functions

Any aggregate function can be used as a window function:

| Function       | Use Case                                  |
|----------------|-------------------------------------------|
| `SUM() OVER`   | Running totals, cumulative sums           |
| `AVG() OVER`   | Moving averages                           |
| `COUNT() OVER` | Running counts                            |
| `MIN() OVER`   | Running minimum                           |
| `MAX() OVER`   | Running maximum                           |

## Frame Specification

The frame defines which rows are included in the calculation:

```sql
ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW   -- running total
ROWS BETWEEN 2 PRECEDING AND CURRENT ROW            -- 3-row moving average
ROWS BETWEEN CURRENT ROW AND UNBOUNDED FOLLOWING    -- reverse running total
```

## Common Patterns

### Top-N Per Group

```sql
SELECT * FROM (
    SELECT *, ROW_NUMBER() OVER (PARTITION BY Department ORDER BY Salary DESC) AS rn
    FROM Employees
) WHERE rn <= 3;
```

### Running Total

```sql
SELECT Month, Revenue,
       SUM(Revenue) OVER (ORDER BY Month) AS RunningTotal
FROM MonthlySales;
```

### Month-over-Month Change

```sql
SELECT Month, Revenue,
       Revenue - LAG(Revenue) OVER (ORDER BY Month) AS MoMChange
FROM MonthlySales;
```

## Complexity Notes

- Window functions generally require **O(n log n)** for sorting the window.
- `ROW_NUMBER`, `RANK`, `DENSE_RANK`: O(n log n) for the sort, O(n) for assignment.
- `SUM/AVG OVER` with frames: O(n) per partition (single pass with running computation).
- `LAG/LEAD`: O(1) per row after sorting.
- Memory: O(n) for the partition — the entire partition must be in memory.

## What This Demo Covers

1. `ROW_NUMBER()` with partitioning.
2. `RANK()` vs `DENSE_RANK()` comparison.
3. `NTILE()` for bucketing.
4. `LAG()` and `LEAD()` for previous/next row access.
5. `SUM() OVER` for running totals.
6. `AVG() OVER` for moving averages.
7. Partitioned window functions.
8. Top-N per group pattern.
