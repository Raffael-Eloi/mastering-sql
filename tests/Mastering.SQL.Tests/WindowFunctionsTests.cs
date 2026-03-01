using Dapper;
using Microsoft.Data.Sqlite;
using NUnit.Framework;

namespace Mastering.SQL.Tests;

[TestFixture]
public class WindowFunctionsTests
{
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        _connection.Execute("""
            CREATE TABLE Sales (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Department TEXT NOT NULL,
                Employee TEXT NOT NULL,
                Amount REAL NOT NULL
            );
            INSERT INTO Sales (Department, Employee, Amount) VALUES
                ('Engineering', 'Alice', 90000),
                ('Engineering', 'Bob', 85000),
                ('Engineering', 'Carol', 95000),
                ('Marketing', 'Dave', 70000),
                ('Marketing', 'Eve', 75000);
            """);
    }

    [TearDown]
    public void TearDown()
    {
        _connection.Dispose();
    }

    [Test]
    public void RowNumber_ShouldAssignSequentialNumbers()
    {
        var results = _connection.Query<dynamic>("""
            SELECT Employee, Amount,
                   ROW_NUMBER() OVER (ORDER BY Amount DESC) AS RowNum
            FROM Sales
            """).ToList();

        Assert.That((long)results[0].RowNum, Is.EqualTo(1));
        Assert.That((string)results[0].Employee, Is.EqualTo("Carol"));
    }

    [Test]
    public void RankPerDepartment_ShouldRankWithinPartition()
    {
        var results = _connection.Query<dynamic>("""
            SELECT Department, Employee, Amount,
                   RANK() OVER (PARTITION BY Department ORDER BY Amount DESC) AS DeptRank
            FROM Sales
            """).ToList();

        var topEngineering = results.First(r => (string)r.Department == "Engineering" && (long)r.DeptRank == 1);
        Assert.That((string)topEngineering.Employee, Is.EqualTo("Carol"));

        var topMarketing = results.First(r => (string)r.Department == "Marketing" && (long)r.DeptRank == 1);
        Assert.That((string)topMarketing.Employee, Is.EqualTo("Eve"));
    }
}
