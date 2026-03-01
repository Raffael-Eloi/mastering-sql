# Mastering SQL

A hands-on C# (.NET 10) repository for learning SQL from fundamentals to advanced topics.
Each topic is a standalone console project using **Dapper** + **SQLite** that you can run and study independently.

## Study Order

### SQL Fundamentals
| #   | Topic                          | Project                        | Key Concepts                                      |
|-----|--------------------------------|--------------------------------|---------------------------------------------------|
| 0   | SQL Fundamentals               | `SqlFundamentals`              | DDL vs DML, data types, CREATE TABLE, constraints |
| 1   | CRUD Operations                | `CrudOperations`               | INSERT, SELECT, UPDATE, DELETE                    |
| 2   | Filtering & Sorting            | `FilteringAndSorting`          | WHERE, LIKE, IN, BETWEEN, ORDER BY, LIMIT        |
| 3   | Joins                          | `Joins`                        | INNER, LEFT, RIGHT, FULL, CROSS, self joins       |
| 4   | Aggregations & Grouping        | `AggregationsAndGrouping`      | COUNT, SUM, AVG, MIN, MAX, GROUP BY, HAVING      |
| 5   | Subqueries                     | `Subqueries`                   | Scalar, correlated, EXISTS, IN subqueries         |

### Intermediate
| #   | Topic                          | Project                        | Key Concepts                                      |
|-----|--------------------------------|--------------------------------|---------------------------------------------------|
| 6   | Indexes                        | `Indexes`                      | B-tree, composite, covering, EXPLAIN QUERY PLAN   |
| 7   | Transactions                   | `Transactions`                 | ACID, BEGIN/COMMIT/ROLLBACK, isolation levels     |
| 8   | Views                          | `Views`                        | CREATE VIEW, updatable views, materialized views  |
| 9   | Stored Procedures & Functions  | `StoredProceduresAndFunctions` | User-defined functions, parameterized queries     |

### Advanced
| #   | Topic                          | Project                        | Key Concepts                                      |
|-----|--------------------------------|--------------------------------|---------------------------------------------------|
| 10  | Window Functions               | `WindowFunctions`              | ROW_NUMBER, RANK, DENSE_RANK, LAG, LEAD, OVER    |
| 11  | Common Table Expressions       | `CommonTableExpressions`       | WITH clause, recursive CTEs, hierarchical queries |
| 12  | Set Operations                 | `SetOperations`                | UNION, INTERSECT, EXCEPT                          |
| 13  | Database Design & Normalization| `DatabaseDesign`               | 1NF, 2NF, 3NF, relationships, ERD                |
| 14  | Query Optimization             | `QueryOptimization`            | EXPLAIN, query plans, index strategies, N+1       |

### Practice
| #   | Topic                          | Project                        | Key Concepts                                      |
|-----|--------------------------------|--------------------------------|---------------------------------------------------|
| 999 | Interview Questions            | `InterviewQuestions`           | Real SQL interview problems                       |

## How to Run

Each project is a standalone console app. Run any project with:

```bash
dotnet run --project src/SqlFundamentals
dotnet run --project src/CrudOperations
dotnet run --project src/FilteringAndSorting
dotnet run --project src/Joins
dotnet run --project src/AggregationsAndGrouping
dotnet run --project src/Subqueries
dotnet run --project src/Indexes
dotnet run --project src/Transactions
dotnet run --project src/Views
dotnet run --project src/StoredProceduresAndFunctions
dotnet run --project src/WindowFunctions
dotnet run --project src/CommonTableExpressions
dotnet run --project src/SetOperations
dotnet run --project src/DatabaseDesign
dotnet run --project src/QueryOptimization
dotnet run --project src/InterviewQuestions
```

Build the entire solution:

```bash
dotnet build Mastering.SQL.slnx
```

Run unit tests:

```bash
dotnet test
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Tech Stack

- **Dapper** — lightweight micro-ORM for executing raw SQL
- **SQLite** — embedded database (no server setup required)
- **NUnit** — unit testing framework

## Structure

```
src/
  SqlFundamentals/              - DDL, data types, constraints
  CrudOperations/               - INSERT, SELECT, UPDATE, DELETE
  FilteringAndSorting/          - WHERE, ORDER BY, LIKE, LIMIT
  Joins/                        - All join types with examples
  AggregationsAndGrouping/      - Aggregate functions, GROUP BY, HAVING
  Subqueries/                   - Scalar, correlated, EXISTS subqueries
  Indexes/                      - Index types, EXPLAIN QUERY PLAN
  Transactions/                 - ACID, isolation levels, rollback
  Views/                        - Virtual tables, updatable views
  StoredProceduresAndFunctions/ - UDFs, parameterized queries
  WindowFunctions/              - ROW_NUMBER, RANK, LAG, LEAD
  CommonTableExpressions/       - WITH clause, recursive CTEs
  SetOperations/                - UNION, INTERSECT, EXCEPT
  DatabaseDesign/               - Normalization (1NF–3NF), ERD
  QueryOptimization/            - Query plans, index strategies
  InterviewQuestions/           - Real interview problems with solutions
tests/
  Mastering.SQL.Tests/          - NUnit tests for SQL implementations
```

Each project folder contains:
- `Program.cs` — runnable demo with output
- Implementation classes (e.g., `SqlFundamentalsDemo.cs`)
- `README.md` — concept explanation with examples
