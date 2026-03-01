using Dapper;
using Microsoft.Data.Sqlite;
using NUnit.Framework;

namespace Mastering.SQL.Tests;

[TestFixture]
public class TransactionsTests
{
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        _connection.Execute("""
            CREATE TABLE Accounts (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Balance REAL NOT NULL
            );
            INSERT INTO Accounts (Name, Balance) VALUES ('Alice', 1000.00), ('Bob', 500.00);
            """);
    }

    [TearDown]
    public void TearDown()
    {
        _connection.Dispose();
    }

    [Test]
    public void Commit_ShouldPersistChanges()
    {
        using var transaction = _connection.BeginTransaction();

        _connection.Execute("UPDATE Accounts SET Balance = Balance - 200 WHERE Name = 'Alice'", transaction: transaction);
        _connection.Execute("UPDATE Accounts SET Balance = Balance + 200 WHERE Name = 'Bob'", transaction: transaction);

        transaction.Commit();

        var alice = _connection.ExecuteScalar<double>("SELECT Balance FROM Accounts WHERE Name = 'Alice'");
        var bob = _connection.ExecuteScalar<double>("SELECT Balance FROM Accounts WHERE Name = 'Bob'");

        Assert.That(alice, Is.EqualTo(800.00));
        Assert.That(bob, Is.EqualTo(700.00));
    }

    [Test]
    public void Rollback_ShouldRevertChanges()
    {
        using var transaction = _connection.BeginTransaction();

        _connection.Execute("UPDATE Accounts SET Balance = Balance - 200 WHERE Name = 'Alice'", transaction: transaction);
        _connection.Execute("UPDATE Accounts SET Balance = Balance + 200 WHERE Name = 'Bob'", transaction: transaction);

        transaction.Rollback();

        var alice = _connection.ExecuteScalar<double>("SELECT Balance FROM Accounts WHERE Name = 'Alice'");
        var bob = _connection.ExecuteScalar<double>("SELECT Balance FROM Accounts WHERE Name = 'Bob'");

        Assert.That(alice, Is.EqualTo(1000.00));
        Assert.That(bob, Is.EqualTo(500.00));
    }
}
