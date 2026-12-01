using System.Data.Common;

namespace Newsletter.Persistence;

internal static class ConnectionStringCheck
{
    private static readonly string[] PostgresKeywords = ["host", "server", "username", "user id", "port"];
    private static readonly string[] SqliteKeywords = ["data source", "datasource", "filename"];

    public static string? Problem(PersistenceOptions options)
    {
        var keywords = Keywords(options.ConnectionString);
        if (keywords is null)
        {
            return "ConnectionStrings:Newsletter is not a valid connection string (expected Key=Value pairs separated by ';').";
        }

        return options.Provider switch
        {
            DatabaseProvider.Sqlite when keywords.Overlaps(PostgresKeywords) =>
                "ConnectionStrings:Newsletter looks like a Postgres connection string, but Database:Provider is Sqlite. " +
                "Set Database:Provider to Postgres (environment variable Database__Provider=Postgres).",
            DatabaseProvider.Postgres when keywords.Overlaps(SqliteKeywords) =>
                "ConnectionStrings:Newsletter looks like a SQLite connection string, but Database:Provider is Postgres. " +
                "Set Database:Provider to Sqlite, or use a Postgres connection string (Host=...;Username=...;Password=...).",
            _ => null,
        };
    }

    private static HashSet<string>? Keywords(string connectionString)
    {
        try
        {
            var builder = new DbConnectionStringBuilder { ConnectionString = connectionString };
            return builder.Keys.Cast<string>().Select(key => key.ToLowerInvariant()).ToHashSet(StringComparer.Ordinal);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}
