using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Ai;
using Newsletter.Ai.Abstractions;

namespace Newsletter.Tests.Ai;

public sealed class AiPurposeRoutingTests : IDisposable
{
    private readonly IConfigurationRoot _configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Ai:Provider"] = "everyday",
            ["Ai:Purposes:Assistant"] = "clever",
            ["Ai:Profiles:everyday:Kind"] = "Fake",
            ["Ai:Profiles:clever:BasedOn"] = "everyday",
            ["Ai:Profiles:loop-a:BasedOn"] = "loop-b",
            ["Ai:Profiles:loop-b:BasedOn"] = "loop-a",
        })
        .Build();

    private readonly ServiceProvider _services;

    public AiPurposeRoutingTests()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(_configuration);
        services.AddSingleton(TimeProvider.System);
        services.AddAi();
        _services = services.BuildServiceProvider();
    }

    [Fact]
    public async Task Each_purpose_uses_its_own_profile_and_inherits_the_rest()
    {
        var assistant = _services.GetRequiredKeyedService<IAiProvider>(AiPurposes.Assistant);
        var summaries = _services.GetRequiredKeyedService<IAiProvider>(AiPurposes.Summaries);

        var reply = await assistant.ChatAsync(new AiChat([AiMessage.User("hi")], [], 100, 0), CancellationToken.None);

        Assert.Equal("clever", assistant.Name);
        Assert.Equal("clever", reply.Value.Provider);
        Assert.Equal("everyday", summaries.Name);
    }

    [Fact]
    public async Task Clearing_a_purpose_falls_back_to_the_default_provider()
    {
        _configuration["Ai:Purposes:Assistant"] = "";
        _configuration.Reload();

        Assert.Equal("everyday", _services.GetRequiredKeyedService<IAiProvider>(AiPurposes.Assistant).Name);
        Assert.True((await _services.GetRequiredService<IAiProvider>().CompleteAsync(new AiRequestBuilder().Build(), CancellationToken.None)).IsSuccess);
    }

    [Fact]
    public async Task Circular_profiles_are_reported()
    {
        _configuration["Ai:Purposes:Assistant"] = "loop-a";
        _configuration.Reload();

        var reply = await _services.GetRequiredKeyedService<IAiProvider>(AiPurposes.Assistant)
            .ChatAsync(new AiChat([AiMessage.User("hi")], [], 100, 0), CancellationToken.None);

        Assert.Equal("Ai.BrokenProfile", reply.Error?.Code);
    }

    public void Dispose() => _services.Dispose();
}
