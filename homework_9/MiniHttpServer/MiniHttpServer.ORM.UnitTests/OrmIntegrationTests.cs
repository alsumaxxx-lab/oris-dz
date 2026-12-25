using Microsoft.Data.SqlClient;
using MiniHttpServer.ORM;

namespace MiniHttpServer.ORM.UnitTests;

[TestClass]
public sealed class OrmIntegrationTests
{
    private const string TableName = "OrmIntegrationUsers";

    public sealed class IntegrationUser
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
    }

    [TestMethod]
    public async Task CrudOperations_WorkAgainstSqlServer()
    {
        string? connectionString = Environment.GetEnvironmentVariable("MINIHTTPSERVER_TEST_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(connectionString))
            Assert.Inconclusive("Set MINIHTTPSERVER_TEST_CONNECTION_STRING to run SQL Server integration tests.");

        string configuredConnectionString = connectionString!;
        await using (var connection = new SqlConnection(configuredConnectionString))
        {
            await connection.OpenAsync();
            await using var setup = new SqlCommand($"IF OBJECT_ID(N'dbo.{TableName}', N'U') IS NULL CREATE TABLE dbo.{TableName} (Id INT IDENTITY(1,1) PRIMARY KEY, Name NVARCHAR(100) NOT NULL, Age INT NOT NULL); DELETE FROM dbo.{TableName};", connection);
            await setup.ExecuteNonQueryAsync();
        }

        IOrmContext orm = new OrmContext(configuredConnectionString);
        int inserted = await orm.InsertAsync(TableName, new IntegrationUser { Name = "Test User", Age = 20 });
        Assert.AreEqual(1, inserted);

        IReadOnlyList<IntegrationUser> all = await orm.GetAllAsync<IntegrationUser>(TableName);
        Assert.AreEqual(1, all.Count);
        Assert.AreEqual("Test User", all[0].Name);

        IntegrationUser? found = await orm.GetByIdAsync<IntegrationUser>(TableName, all[0].Id);
        Assert.IsNotNull(found);
        IntegrationUser existing = found!;
        Assert.AreEqual(20, existing.Age);

        int updated = await orm.UpdateAsync(TableName, existing.Id, new IntegrationUser { Id = existing.Id, Name = "Updated User", Age = 21 });
        Assert.AreEqual(1, updated);

        IntegrationUser? changed = await orm.GetByIdAsync<IntegrationUser>(TableName, existing.Id);
        Assert.IsNotNull(changed);
        Assert.AreEqual("Updated User", changed!.Name);
        Assert.AreEqual(21, changed.Age);

        int deleted = await orm.DeleteAsync(TableName, existing.Id);
        Assert.AreEqual(1, deleted);
        Assert.IsNull(await orm.GetByIdAsync<IntegrationUser>(TableName, existing.Id));
    }
}
