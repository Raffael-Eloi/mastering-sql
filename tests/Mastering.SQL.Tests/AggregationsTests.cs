using Dapper;
using Microsoft.Data.Sqlite;
using NUnit.Framework;

namespace Mastering.SQL.Tests;

[TestFixture]
public class AggregationsTests
{
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        _connection.Execute("""
            CREATE TABLE Orders (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CustomerId INTEGER NOT NULL,
                Amount REAL NOT NULL,
                OrderDate TEXT NOT NULL
            );
            INSERT INTO Orders (CustomerId, Amount, OrderDate) VALUES
                (1, 100.00, '2025-01-15'),
                (1, 250.00, '2025-02-20'),
                (2, 75.00, '2025-01-10'),
                (2, 300.00, '2025-03-05'),
                (3, 150.00, '2025-02-28');
            """);
    }

    [TearDown]
    public void TearDown()
    {
        _connection.Dispose();
    }

    [Test]
    public void Count_ShouldReturnTotalRows()
    {
        var count = _connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Orders");
        Assert.That(count, Is.EqualTo(5));
    }

    [Test]
    public void Sum_ShouldReturnTotalAmount()
    {
        var total = _connection.ExecuteScalar<double>("SELECT SUM(Amount) FROM Orders");
        Assert.That(total, Is.EqualTo(875.00));
    }

    [Test]
    public void GroupBy_ShouldGroupByCustomer()
    {
        var results = _connection.Query<dynamic>("""
            SELECT CustomerId, COUNT(*) AS OrderCount, SUM(Amount) AS TotalSpent
            FROM Orders
            GROUP BY CustomerId
            ORDER BY CustomerId
            """).ToList();

        Assert.That(results, Has.Count.EqualTo(3));
        Assert.That((long)results[0].OrderCount, Is.EqualTo(2));
        Assert.That((double)results[0].TotalSpent, Is.EqualTo(350.00));
    }

    [Test]
    public void Having_ShouldFilterGroups()
    {
        var results = _connection.Query<dynamic>("""
            SELECT CustomerId, SUM(Amount) AS TotalSpent
            FROM Orders
            GROUP BY CustomerId
            HAVING SUM(Amount) > 200
            """).ToList();

        Assert.That(results, Has.Count.EqualTo(2)); // Customers 1 (350) and 2 (375)
    }
}
