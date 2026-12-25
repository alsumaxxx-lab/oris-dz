using Microsoft.Data.SqlClient;

namespace MiniHttpServer.ORM;

public sealed class OrmContext : IOrmContext
{
    private readonly string _connectionString;

    public OrmContext(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<T>> GetAllAsync<T>(string tableName, CancellationToken cancellationToken = default) where T : class, new()
        => await QueryAsync<T>(OrmSqlBuilder.BuildSelectAll(tableName), cancellationToken, single: false);

    public async Task<T?> GetByIdAsync<T>(string tableName, int id, CancellationToken cancellationToken = default) where T : class, new()
    {
        IReadOnlyList<T> items = await QueryAsync<T>(OrmSqlBuilder.BuildSelectById(tableName, id), cancellationToken, single: true);
        return items.Count == 0 ? null : items[0];
    }

    public Task<int> InsertAsync<T>(string tableName, T entity, CancellationToken cancellationToken = default) where T : class
        => ExecuteAsync(OrmSqlBuilder.BuildInsert(tableName, entity), cancellationToken);

    public Task<int> UpdateAsync<T>(string tableName, int id, T entity, CancellationToken cancellationToken = default) where T : class
        => ExecuteAsync(OrmSqlBuilder.BuildUpdate(tableName, id, entity), cancellationToken);

    public Task<int> DeleteAsync(string tableName, int id, CancellationToken cancellationToken = default)
        => ExecuteAsync(OrmSqlBuilder.BuildDelete(tableName, id), cancellationToken);

    private async Task<IReadOnlyList<T>> QueryAsync<T>(SqlCommandDefinition definition, CancellationToken cancellationToken, bool single) where T : class, new()
    {
        var result = new List<T>();
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = CreateCommand(definition, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        string[] columns = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToArray();
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(EntityMapper.Map<T>(ordinal => reader.GetValue(ordinal), columns));
            if (single)
                break;
        }
        return result;
    }

    private async Task<int> ExecuteAsync(SqlCommandDefinition definition, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = CreateCommand(definition, connection);
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static SqlCommand CreateCommand(SqlCommandDefinition definition, SqlConnection connection)
    {
        var command = new SqlCommand(definition.CommandText, connection);
        foreach (var parameter in definition.Parameters)
            command.Parameters.AddWithValue(parameter.Key, parameter.Value ?? DBNull.Value);
        return command;
    }
}
