using Microsoft.Extensions.DependencyInjection;
using Newsletter.Kernel.Events;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Startup;

namespace Newsletter.Tests.Integration;

public sealed class CompositionTests : IAsyncLifetime
{
    private FeatureTestHost _host = null!;

    public async Task InitializeAsync() => _host = await FeatureTestHost.StartAsync();

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Every_handler_consumer_and_startup_task_can_be_built_from_the_container()
    {
        var registrations = _host.Services.GetRequiredService<IServiceProviderIsService>();
        await using var scope = _host.Services.CreateAsyncScope();

        var handlerInterfaces = AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => assembly.GetName().Name?.StartsWith("Newsletter.Features.", StringComparison.Ordinal) == true)
            .SelectMany(assembly => assembly.GetTypes())
            .SelectMany(type => type.GetInterfaces())
            .Where(contract => contract.IsGenericType && (contract.GetGenericTypeDefinition() == typeof(IHandler<,>) || contract.GetGenericTypeDefinition() == typeof(IEventConsumer<>)))
            .Distinct()
            .ToList();

        Assert.NotEmpty(handlerInterfaces);
        Assert.All(handlerInterfaces, contract =>
        {
            Assert.True(registrations.IsService(contract), $"{contract} is not registered");
            Assert.NotEmpty(scope.ServiceProvider.GetServices(contract));
        });
        Assert.NotEmpty(scope.ServiceProvider.GetServices<IStartupTask>());
    }
}
