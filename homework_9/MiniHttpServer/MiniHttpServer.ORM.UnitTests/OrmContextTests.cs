using MiniHttpServer.ORM;

namespace MiniHttpServer.ORM.UnitTests;

[TestClass]
public sealed class OrmContextTests
{
    public sealed class UserModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
    }

    public sealed class ProductModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    [TestMethod]
    public void ValidateIdentifier_AcceptsSimpleTableName()
    {
        Assert.AreEqual("[Users]", OrmSqlBuilder.ValidateIdentifier("Users"));
    }

    [TestMethod]
    public void ValidateIdentifier_RejectsSqlInjection()
    {
        Assert.ThrowsExactly<ArgumentException>(() => OrmSqlBuilder.ValidateIdentifier("Users; DROP TABLE Users"));
    }

    [TestMethod]
    public void BuildInsert_RejectsNullEntity()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => OrmSqlBuilder.BuildInsert("Users", (UserModel)null!));
    }

    [TestMethod]
    public void BuildInsert_RejectsInvalidTableName()
    {
        Assert.ThrowsExactly<ArgumentException>(() => OrmSqlBuilder.BuildInsert("Users WHERE 1=1", new UserModel { Name = "A", Age = 1 }));
    }

    [TestMethod]
    public void BuildInsert_UsesParametersAndSkipsId()
    {
        var definition = OrmSqlBuilder.BuildInsert("Users", new UserModel { Id = 77, Name = "Oleg", Age = 22 });
        StringAssert.Contains(definition.CommandText, "INSERT INTO [Users]");
        Assert.IsFalse(definition.CommandText.Contains("[Id]", StringComparison.Ordinal));
        Assert.AreEqual("Oleg", definition.Parameters["@p0"]);
        Assert.AreEqual(22, definition.Parameters["@p1"]);
    }

    [TestMethod]
    public void BuildUpdate_UsesIdParameterAndDoesNotUpdatePrimaryKey()
    {
        var definition = OrmSqlBuilder.BuildUpdate("Users", 5, new UserModel { Id = 999, Name = "Oleg", Age = 23 });
        StringAssert.Contains(definition.CommandText, "WHERE [Id] = @id");
        Assert.IsFalse(definition.CommandText.Contains("[Id] = @p", StringComparison.Ordinal));
        Assert.AreEqual(5, definition.Parameters["@id"]);
    }

    [TestMethod]
    public void BuildDelete_UsesParameterizedId()
    {
        var definition = OrmSqlBuilder.BuildDelete("Users", 12);
        Assert.AreEqual("DELETE FROM [Users] WHERE [Id] = @id;", definition.CommandText);
        Assert.AreEqual(12, definition.Parameters["@id"]);
    }

    [TestMethod]
    public void BuildSelectById_UsesParameterizedId()
    {
        var definition = OrmSqlBuilder.BuildSelectById("Users", 3);
        StringAssert.Contains(definition.CommandText, "WHERE [Id] = @id");
        Assert.AreEqual(3, definition.Parameters["@id"]);
    }

    [TestMethod]
    public void EntityMapper_MapsValuesAndConvertsTypes()
    {
        object[] values = { 4L, "Maria", 21L };
        var entity = EntityMapper.Map<UserModel>(i => values[i], new[] { "Id", "Name", "Age" });
        Assert.AreEqual(4, entity.Id);
        Assert.AreEqual("Maria", entity.Name);
        Assert.AreEqual(21, entity.Age);
    }

    [TestMethod]
    public void EntityMapper_MapsDifferentModelTypes()
    {
        object[] values = { 8, "Keyboard", 1299.50m };
        var entity = EntityMapper.Map<ProductModel>(i => values[i], new[] { "Id", "Name", "Price" });
        Assert.AreEqual(8, entity.Id);
        Assert.AreEqual("Keyboard", entity.Name);
        Assert.AreEqual(1299.50m, entity.Price);
    }

    [TestMethod]
    public void EntityMapper_HandlesNullableDatabaseValue()
    {
        var model = EntityMapper.Map<NullableModel>(i => DBNull.Value, new[] { "Description" });
        Assert.IsNull(model.Description);
    }

    public sealed class NullableModel
    {
        public string? Description { get; set; }
    }
}
