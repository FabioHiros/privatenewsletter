using Newsletter.Persistence;

namespace Newsletter.Tests.Persistence;

public sealed class ConnectionStringCheckTests
{
    [Theory]
    [InlineData(DatabaseProvider.Sqlite, "Data Source=/data/newsletter.db")]
    [InlineData(DatabaseProvider.Postgres, "Host=db.example.com;Port=5432;Database=postgres;Username=app;Password=secret;SSL Mode=Require")]
    public void Matching_provider_and_connection_string_pass(DatabaseProvider provider, string connectionString) =>
        Assert.Null(ConnectionStringCheck.Problem(new PersistenceOptions { Provider = provider, ConnectionString = connectionString }));

    [Fact]
    public void A_postgres_connection_string_with_the_sqlite_provider_names_the_setting_to_change()
    {
        var problem = ConnectionStringCheck.Problem(new PersistenceOptions
        {
            Provider = DatabaseProvider.Sqlite,
            ConnectionString = "Host=db.example.com;Port=5432;Username=app;Password=secret",
        });

        Assert.Contains("Database__Provider=Postgres", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void A_sqlite_connection_string_with_the_postgres_provider_is_rejected() =>
        Assert.NotNull(ConnectionStringCheck.Problem(new PersistenceOptions { Provider = DatabaseProvider.Postgres, ConnectionString = "Data Source=newsletter.db" }));

    [Fact]
    public void A_url_instead_of_a_connection_string_is_rejected() =>
        Assert.NotNull(ConnectionStringCheck.Problem(new PersistenceOptions
        {
            Provider = DatabaseProvider.Postgres,
            ConnectionString = "postgresql://user:secret@db.example.com:5432/postgres",
        }));
}
