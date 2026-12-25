namespace MiniHttpServer.ORM;

public sealed record SqlCommandDefinition(string CommandText, IReadOnlyDictionary<string, object?> Parameters);
