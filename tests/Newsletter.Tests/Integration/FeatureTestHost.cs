using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;
using Newsletter.Features.Articles.Content;
using Newsletter.Features.Articles.Feeds;
using Newsletter.Host.Composition;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;
using Newsletter.Kernel.Startup;

namespace Newsletter.Tests.Integration;

internal sealed class FeatureTestHost : IAsyncDisposable
{
    private readonly SqliteConnection _keepAlive;
    private readonly ServiceProvider _services;

    private FeatureTestHost(SqliteConnection keepAlive, ServiceProvider services)
    {
        _keepAlive = keepAlive;
        _services = services;
    }

    public static DateTimeOffset Start { get; } = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    public StubFeedReader Feed => _services.GetRequiredService<StubFeedReader>();

    public FakeTimeProvider Clock => _services.GetRequiredService<FakeTimeProvider>();

    public IServiceProvider Services => _services;

    public static async Task<FeatureTestHost> StartAsync(Action<IServiceCollection>? configure = null)
    {
        var connectionString = $"Data Source=tests-{Guid.CreateVersion7():N};Mode=Memory;Cache=Shared";
        var keepAlive = new SqliteConnection(connectionString);
        await keepAlive.OpenAsync();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Newsletter"] = connectionString,
                ["Ai:Provider"] = "fake",
                ["Ai:Profiles:fake:Kind"] = "Fake",
                ["Ai:Profiles:fake:RequestsPerMinute"] = "10000",
                ["Editions:ScheduleEnabled"] = "false",
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddNewsletter(configuration);

        var clock = new FakeTimeProvider(Start);
        services.AddSingleton(clock);
        services.Replace(ServiceDescriptor.Singleton<TimeProvider>(clock));
        services.AddSingleton<StubFeedReader>();
        services.RemoveAll<IFeedReader>();
        services.AddSingleton<IFeedReader>(provider => provider.GetRequiredService<StubFeedReader>());
        services.RemoveAll<IArticleContentExtractor>();
        services.AddSingleton<IArticleContentExtractor, StubContentExtractor>();
        services.RemoveAll<IFeedDiscoverer>();
        services.AddSingleton<IFeedDiscoverer, StubFeedDiscoverer>();
        configure?.Invoke(services);

        var host = new FeatureTestHost(keepAlive, services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true }));
        await host.RunStartupTasksAsync();
        return host;
    }

    public async Task<Result<TResult>> SendAsync<TResult>(IRequest<TResult> request)
    {
        await using var scope = _services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ISender>().SendAsync(request, CancellationToken.None);
    }

    public async ValueTask DisposeAsync()
    {
        await _services.DisposeAsync();
        await _keepAlive.DisposeAsync();
    }

    private async Task RunStartupTasksAsync()
    {
        await using var scope = _services.CreateAsyncScope();
        foreach (var task in scope.ServiceProvider.GetServices<IStartupTask>().OrderBy(task => task.Order))
        {
            await task.RunAsync(CancellationToken.None);
        }
    }
}
