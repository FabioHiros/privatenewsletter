using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Ai;
using Newsletter.Ai.Abstractions;

namespace Newsletter.Tests.Ai;

public sealed class AiProviderSelectorTests : IDisposable
{
    private readonly IConfigurationRoot _configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Ai:Provider"] = "offline",
            ["Ai:Profiles:offline:Kind"] = "Fake",
            ["Ai:Profiles:mystery:Kind"] = "Carrier pigeon",
        })
        .Build();

    private readonly ServiceProvider _services;

    public AiProviderSelectorTests()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(_configuration);
        services.AddSingleton(TimeProvider.System);
        services.AddAi();
        _services = services.BuildServiceProvider();
    }

    private IAiProvider Ai => _services.GetRequiredService<IAiProvider>();

    [Fact]
    public async Task The_configured_strategy_answers()
    {
        var result = await Ai.CompleteAsync(Request("## Article\nThe quick brown fox"), CancellationToken.None);

        Assert.Equal("The quick brown fox", result.Value.Text);
        Assert.Equal("offline", result.Value.Provider);
    }

    [Fact]
    public async Task Switching_the_provider_in_configuration_switches_the_strategy_without_a_restart()
    {
        _configuration["Ai:Provider"] = "missing";
        _configuration.Reload();

        var result = await Ai.CompleteAsync(Request("hello"), CancellationToken.None);

        Assert.Equal("missing", Ai.Name);
        Assert.Equal("Ai.UnknownProfile", result.Error?.Code);
    }

    [Fact]
    public async Task Unknown_provider_kinds_are_reported_with_the_known_ones()
    {
        _configuration["Ai:Provider"] = "mystery";
        _configuration.Reload();

        var result = await Ai.CompleteAsync(Request("hello"), CancellationToken.None);

        Assert.Equal("Ai.UnknownKind", result.Error?.Code);
        Assert.Contains("OpenAiCompatible", result.Error?.Message, StringComparison.Ordinal);
    }

    public void Dispose() => _services.Dispose();

    private static AiRequest Request(string input) => new AiRequestBuilder().Instruct("Summarize.").WithSection("Article", input).Build() with { Input = input };
}
