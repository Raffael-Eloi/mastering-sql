# Database Design & Normalization

## Overview

Database normalization is the process of organizing data to reduce redundancy and improve data integrity. The goal is to ensure each piece of data is stored in exactly one place.

## Normal Forms

### First Normal Form (1NF)

A table is in 1NF if:
- All columns contain **atomic** (indivisible) values.
- There are **no repeating groups** or arrays.
- A **primary key** is defined.

**Violation**: A column storing `"Laptop, Mouse"` (comma-separated list).

### Second Normal Form (2NF)

A table is in 2NF if:
- It is in 1NF.
- Every non-key column depends on the **entire** primary key (no partial dependencies).

**Violation**: In a table with composite key `(OrderId, ProductName)`, `CustomerName` depends only on `OrderId`.

### Third Normal Form (3NF)

A table is in 3NF if:
- It is in 2NF.
- No non-key column depends on another non-key column (no **transitive dependencies**).

**Violation**: `CustomerCity` depends on `CustomerName`, not on `OrderId`.

## Normalization Process

```
Denormalized Table
    |
    v  (Remove repeating groups, add PK)
1NF Table
    |
    v  (Remove partial dependencies — split into separate tables)
2NF Tables
    |
    v  (Remove transitive dependencies — extract to their own tables)
3NF Tables
```

## Relationship Types

| Type          | Description                          | Implementation             |
|---------------|--------------------------------------|----------------------------|
| One-to-One    | A has exactly one B                  | Shared PK or unique FK     |
| One-to-Many   | A has many B; B belongs to one A     | FK in the "many" table     |
| Many-to-Many  | A has many B; B has many A           | Junction/bridge table      |

### One-to-Many Example

```sql
CREATE TABLE Customers (Id INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE Orders (
    Id INTEGER PRIMARY KEY,
    CustomerId INTEGER REFERENCES Customers(Id)  -- FK
);
```

### Many-to-Many Example

```sql
CREATE TABLE Orders (Id INTEGER PRIMARY KEY);
CREATE TABLE Products (Id INTEGER PRIMARY KEY);
CREATE TABLE OrderItems (
    OrderId   INTEGER REFERENCES Orders(Id),
    ProductId INTEGER REFERENCES Products(Id),
    PRIMARY KEY (OrderId, ProductId)  -- Junction table
);
```

## Data Anomalies (Why Normalize)

| Anomaly        | Description                                           |
|----------------|-------------------------------------------------------|
| **Update**     | Changing data in one place but missing other copies.  |
| **Insert**     | Cannot add data without unrelated required data.      |
| **Delete**     | Removing a row accidentally destroys related info.    |

## Normalization Trade-offs

| Aspect             | Denormalized           | Normalized (3NF)         |
|--------------------|------------------------|--------------------------|
| Redundancy         | High                   | Minimal                  |
| Data integrity     | Fragile                | Strong                   |
| Read performance   | Fewer JOINs (faster)   | More JOINs               |
| Write performance  | Slower (duplicated data) | Faster (less data)     |
| Storage            | Wastes space           | Efficient                |

## When to Denormalize

- **Read-heavy** workloads where JOINs are a bottleneck.
- **Reporting** databases or data warehouses.
- **Caching** layers (materialized views).
- After profiling confirms normalization is the bottleneck.

## What This Demo Covers

1. Denormalized table with anomaly problems.
2. First Normal Form (1NF) with atomic values.
3. Second Normal Form (2NF) eliminating partial dependencies.
4. Third Normal Form (3NF) eliminating transitive dependencies.
5. Relationship types: one-to-many, many-to-many, one-to-one.
6. Normalization trade-offs comparison.
