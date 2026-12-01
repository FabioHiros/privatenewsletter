using System.Reflection;

namespace Newsletter.Persistence;

public sealed class PersistenceOptions
{
    public DatabaseProvider Provider { get; set; } = DatabaseProvider.Sqlite;

    public string ConnectionString { get; set; } = "Data Source=newsletter.db";

    public IList<Assembly> ModelAssemblies { get; } = [];
}
