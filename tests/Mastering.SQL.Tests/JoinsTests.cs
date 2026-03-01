using Dapper;
using Microsoft.Data.Sqlite;
using NUnit.Framework;

namespace Mastering.SQL.Tests;

[TestFixture]
public class JoinsTests
{
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        _connection.Execute("""
            CREATE TABLE Departments (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL
            );
            CREATE TABLE Employees (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                DepartmentId INTEGER,
                FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)
            );
            INSERT INTO Departments (Name) VALUES ('Engineering'), ('Marketing'), ('HR');
            INSERT INTO Employees (Name, DepartmentId) VALUES
                ('Alice', 1), ('Bob', 1), ('Carol', 2), ('Dave', NULL);
            """);
    }

    [TearDown]
    public void TearDown()
    {
        _connection.Dispose();
    }

    [Test]
    public void InnerJoin_ShouldReturnOnlyMatchingRows()
    {
        var results = _connection.Query<dynamic>("""
            SELECT e.Name AS Employee, d.Name AS Department
            FROM Employees e
            INNER JOIN Departments d ON e.DepartmentId = d.Id
            """).ToList();

        Assert.That(results, Has.Count.EqualTo(3));
        Assert.That(results.All(r => r.Department != null), Is.True);
    }

    [Test]
    public void LeftJoin_ShouldIncludeUnmatchedLeftRows()
    {
        var results = _connection.Query<dynamic>("""
            SELECT e.Name AS Employee, d.Name AS Department
            FROM Employees e
            LEFT JOIN Departments d ON e.DepartmentId = d.Id
            """).ToList();

        Assert.That(results, Has.Count.EqualTo(4));
        var dave = results.First(r => (string)r.Employee == "Dave");
        Assert.That(dave.Department, Is.Null);
    }

    [Test]
    public void CrossJoin_ShouldReturnCartesianProduct()
    {
        var results = _connection.Query<dynamic>("""
            SELECT e.Name AS Employee, d.Name AS Department
            FROM Employees e
            CROSS JOIN Departments d
            """).ToList();

        Assert.That(results, Has.Count.EqualTo(12)); // 4 employees x 3 departments
    }
}
