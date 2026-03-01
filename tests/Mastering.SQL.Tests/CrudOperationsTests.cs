using Dapper;
using Microsoft.Data.Sqlite;
using NUnit.Framework;

namespace Mastering.SQL.Tests;

[TestFixture]
public class CrudOperationsTests
{
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        _connection.Execute("""
            CREATE TABLE Products (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Price REAL NOT NULL,
                Quantity INTEGER NOT NULL DEFAULT 0
            )
            """);
    }

    [TearDown]
    public void TearDown()
    {
        _connection.Dispose();
    }

    [Test]
    public void Insert_ShouldAddRecord()
    {
        _connection.Execute("INSERT INTO Products (Name, Price, Quantity) VALUES (@Name, @Price, @Quantity)",
            new { Name = "Laptop", Price = 999.99, Quantity = 10 });

        var count = _connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Products");
        Assert.That(count, Is.EqualTo(1));
    }

    [Test]
    public void Select_ShouldReturnInsertedRecord()
    {
        _connection.Execute("INSERT INTO Products (Name, Price, Quantity) VALUES (@Name, @Price, @Quantity)",
            new { Name = "Mouse", Price = 29.99, Quantity = 50 });

        var product = _connection.QuerySingle<dynamic>("SELECT * FROM Products WHERE Name = @Name", new { Name = "Mouse" });

        Assert.That((string)product.Name, Is.EqualTo("Mouse"));
        Assert.That((double)product.Price, Is.EqualTo(29.99));
    }

    [Test]
    public void Update_ShouldModifyRecord()
    {
        _connection.Execute("INSERT INTO Products (Name, Price, Quantity) VALUES (@Name, @Price, @Quantity)",
            new { Name = "Keyboard", Price = 49.99, Quantity = 30 });

        _connection.Execute("UPDATE Products SET Price = @Price WHERE Name = @Name",
            new { Price = 39.99, Name = "Keyboard" });

        var price = _connection.ExecuteScalar<double>("SELECT Price FROM Products WHERE Name = 'Keyboard'");
        Assert.That(price, Is.EqualTo(39.99));
    }

    [Test]
    public void Delete_ShouldRemoveRecord()
    {
        _connection.Execute("INSERT INTO Products (Name, Price, Quantity) VALUES (@Name, @Price, @Quantity)",
            new { Name = "Monitor", Price = 299.99, Quantity = 5 });

        _connection.Execute("DELETE FROM Products WHERE Name = @Name", new { Name = "Monitor" });

        var count = _connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Products");
        Assert.That(count, Is.EqualTo(0));
    }
}
