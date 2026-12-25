using System.Reflection;
using System.Text.RegularExpressions;

namespace MiniHttpServer.ORM;

public static class OrmSqlBuilder
{
    private static readonly Regex IdentifierPattern = new("^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static string ValidateIdentifier(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier) || !IdentifierPattern.IsMatch(identifier))
            throw new ArgumentException("Недопустимое имя SQL-идентификатора.", nameof(identifier));
        return $"[{identifier}]";
    }

    public static SqlCommandDefinition BuildInsert<T>(string tableName, T entity) where T : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        string table = ValidateIdentifier(tableName);
        PropertyInfo[] properties = GetWritableProperties(typeof(T)).Where(x => !x.Name.Equals("Id", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (properties.Length == 0)
            throw new ArgumentException("Для INSERT не найдено доступных свойств, кроме Id.", nameof(entity));
        var parameters = new Dictionary<string, object?>();
        string columns = string.Join(", ", properties.Select(x => ValidateIdentifier(x.Name)));
        string values = string.Join(", ", properties.Select((x, i) =>
        {
            string parameter = $"@p{i}";
            parameters[parameter] = x.GetValue(entity) ?? DBNull.Value;
            return parameter;
        }));
        return new SqlCommandDefinition($"INSERT INTO {table} ({columns}) VALUES ({values});", parameters);
    }

    public static SqlCommandDefinition BuildUpdate<T>(string tableName, int id, T entity) where T : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        string table = ValidateIdentifier(tableName);
        PropertyInfo[] properties = GetWritableProperties(typeof(T)).Where(x => !x.Name.Equals("Id", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (properties.Length == 0)
            throw new ArgumentException("Для UPDATE не найдено изменяемых свойств.", nameof(entity));
        var parameters = new Dictionary<string, object?> { ["@id"] = id };
        string assignments = string.Join(", ", properties.Select((x, i) =>
        {
            string parameter = $"@p{i}";
            parameters[parameter] = x.GetValue(entity) ?? DBNull.Value;
            return $"{ValidateIdentifier(x.Name)} = {parameter}";
        }));
        return new SqlCommandDefinition($"UPDATE {table} SET {assignments} WHERE [Id] = @id;", parameters);
    }

    public static SqlCommandDefinition BuildDelete(string tableName, int id)
    {
        string table = ValidateIdentifier(tableName);
        return new SqlCommandDefinition($"DELETE FROM {table} WHERE [Id] = @id;", new Dictionary<string, object?> { ["@id"] = id });
    }

    public static SqlCommandDefinition BuildSelectAll(string tableName)
        => new($"SELECT * FROM {ValidateIdentifier(tableName)};", new Dictionary<string, object?>());

    public static SqlCommandDefinition BuildSelectById(string tableName, int id)
        => new($"SELECT * FROM {ValidateIdentifier(tableName)} WHERE [Id] = @id;", new Dictionary<string, object?> { ["@id"] = id });

    private static PropertyInfo[] GetWritableProperties(Type type)
        => type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(x => x.CanRead && x.CanWrite && x.SetMethod?.IsPublic == true && x.GetIndexParameters().Length == 0)
            .ToArray();
}
