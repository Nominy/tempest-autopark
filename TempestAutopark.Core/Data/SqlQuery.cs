namespace TempestAutopark.Core.Data;

public sealed record SqlQuery(string Sql, IReadOnlyDictionary<string, object?> Parameters);
