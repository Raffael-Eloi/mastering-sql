# Stored Procedures and Functions

## Overview

In traditional RDBMS (SQL Server, PostgreSQL, MySQL), **stored procedures** are precompiled SQL routines stored on the server. They accept parameters, contain logic, and can return results. **User-defined functions (UDFs)** are similar but typically return a single value or table.

SQLite does not support stored procedures or SQL-level UDFs. Instead, this project demonstrates equivalent patterns using:

1. **Parameterized queries** — reusable, safe SQL with parameters.
2. **C# methods** — encapsulate query logic in application code.
3. **Custom SQLite functions** — register C# functions callable from SQL.

## Parameterized Queries

Parameterized queries serve the same purpose as stored procedures:

```csharp
IEnumerable<Product> GetProductsByCategory(SqliteConnection conn, string category)
{
    var sql = "SELECT * FROM Products WHERE Category = @Category ORDER BY Price;";
    return conn.Query<Product>(sql, new { Category = category });
}
```

### Benefits over String Concatenation

| Feature                 | String Concatenation | Parameterized Query |
|-------------------------|---------------------|---------------------|
| SQL injection safe      | No                  | Yes                 |
| Query plan caching      | No                  | Yes                 |
| Type safety             | No                  | Yes                 |
| Readable                | Less                | More                |

## Custom SQLite Functions (C#)

Microsoft.Data.Sqlite allows registering C# functions as SQL functions:

### Scalar Function

```csharp
connection.CreateFunction("discount", (double price, double pct) =>
    Math.Round(price * (1 - pct / 100), 2));

// Now usable in SQL:
// SELECT Name, discount(Price, 15) FROM Products;
```

### Aggregate Function

```csharp
connection.CreateAggregate("string_agg_custom", "",
    (string acc, string value, string sep) =>
        acc == "" ? value : acc + sep + value,
    accumulated => accumulated);

// SELECT Category, string_agg_custom(Name, ', ') FROM Products GROUP BY Category;
```

## SQL Injection Prevention

```
UNSAFE:  $"SELECT * FROM Products WHERE Name = '{userInput}'"
SAFE:    "SELECT * FROM Products WHERE Name = @Name"
```

Parameterized queries ensure user input is always treated as data, never as SQL code.

## Stored Procedures in Other Databases

For reference, here is what stored procedures look like in databases that support them:

```sql
-- SQL Server / PostgreSQL syntax (NOT supported in SQLite)
CREATE PROCEDURE GetProductsByCategory
    @Category VARCHAR(50)
AS
BEGIN
    SELECT * FROM Products WHERE Category = @Category;
END;

-- Call it:
EXEC GetProductsByCategory @Category = 'Electronics';
```

## What This Demo Covers

1. Parameterized queries as stored procedure replacements.
2. Reusable CRUD methods with Dapper.
3. Custom scalar functions registered from C#.
4. Custom aggregate functions.
5. NULL-safe custom functions.
6. SQL injection prevention demonstration.
