# SQL Fundamentals

## Overview

SQL (Structured Query Language) is divided into two primary sub-languages:

- **DDL (Data Definition Language)**: Defines and modifies database structure — `CREATE`, `ALTER`, `DROP`, `TRUNCATE`.
- **DML (Data Manipulation Language)**: Manipulates data within tables — `INSERT`, `SELECT`, `UPDATE`, `DELETE`.

## Core Concepts

### Data Types (SQLite)

SQLite uses a dynamic type system with five storage classes:

| Storage Class | Description              |
|---------------|--------------------------|
| `NULL`        | Missing or unknown value |
| `INTEGER`     | Signed integer           |
| `REAL`        | Floating-point number    |
| `TEXT`        | UTF-8/UTF-16 string      |
| `BLOB`        | Binary data              |

### Constraints

Constraints enforce rules on table columns to maintain data integrity:

| Constraint     | Purpose                                                |
|----------------|--------------------------------------------------------|
| `PRIMARY KEY`  | Uniquely identifies each row; implies NOT NULL + UNIQUE |
| `NOT NULL`     | Column cannot contain NULL values                      |
| `UNIQUE`       | All values in the column must be distinct              |
| `DEFAULT`      | Supplies a value when none is provided during INSERT   |
| `CHECK`        | Validates data against a boolean expression            |
| `FOREIGN KEY`  | Enforces referential integrity between two tables      |

### CREATE TABLE Syntax

```sql
CREATE TABLE Employees (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    FirstName   TEXT    NOT NULL,
    Email       TEXT    UNIQUE,
    Age         INTEGER CHECK(Age >= 18),
    Department  TEXT    DEFAULT 'Unassigned',
    Salary      REAL    NOT NULL
);
```

### ALTER TABLE

```sql
ALTER TABLE Employees ADD COLUMN PhoneNumber TEXT;
ALTER TABLE Employees RENAME COLUMN PhoneNumber TO Phone;
ALTER TABLE Employees DROP COLUMN Phone;  -- SQLite 3.35.0+
```

### DROP TABLE

```sql
DROP TABLE IF EXISTS Employees;
```

## Complexity Notes

- `CREATE TABLE`: O(1) — metadata operation only.
- `ALTER TABLE ADD COLUMN`: O(1) in SQLite (modifies schema only, no data rewrite).
- `DROP TABLE`: O(1) for metadata; physical storage reclamation may be deferred.
- Constraint checks (`CHECK`, `UNIQUE`, `FOREIGN KEY`) add overhead to every `INSERT`/`UPDATE` but are essential for data integrity.

## What This Demo Covers

1. Creating tables with all six constraint types.
2. Inspecting table structure with `PRAGMA table_info`.
3. Inserting sample data (DML preview).
4. Demonstrating constraint violation errors.
5. Altering and dropping tables.
