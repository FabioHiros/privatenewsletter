using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Newsletter.Ai;
using Newsletter.Ai.Abstractions;
using Newsletter.Ai.Fallback;
using Newsletter.Kernel.Results;

namespace Newsletter.Tests.Ai;

public sealed class FallbackAiProviderTests
{
    private static readonly AiRequest Request = new AiRequestBuilder().Instruct("Summarize.").Build();

    [Fact]
    public async Task The_primary_answers_when_it_can()
    {
        var backup = new StubProvider("backup", new AiCompletion("from backup", "backup", "model"));
        using var fallback = Fallback(new StubProvider("primary", new AiCompletion("from primary", "primary", "model")), backup);

        var result = await fallback.CompleteAsync(Request, CancellationToken.None);

        Assert.Equal("from primary", result.Value.Text);
        Assert.Equal(0, backup.Calls);
    }

    [Fact]
    public async Task A_failing_primary_hands_over_to_the_fallback()
    {
        using var fallback = Fallback(
            new StubProvider("primary", Error.Unavailable("Ai.ProviderError", "NVIDIA answered with HTTP 429")),
            new StubProvider("backup", new AiCompletion("from backup", "backup", "model")));

        var result = await fallback.CompleteAsync(Request, CancellationToken.None);

        Assert.Equal("from backup", result.Value.Text);
    }

    [Fact]
    public async Task When_both_fail_the_error_explains_both()
    {
        using var fallback = Fallback(
            new StubProvider("primary", Error.Unavailable("Ai.ProviderError", "NVIDIA is down.")),
            new StubProvider("backup", Error.Unavailable("Ai.ProviderError", "Groq is down.")));

        var result = await fallback.CompleteAsync(Request, CancellationToken.None);

        Assert.Equal("Ai.AllProvidersFailed", result.Error?.Code);
        Assert.Contains("NVIDIA is down.", result.Error?.Message, StringComparison.Ordinal);
        Assert.Contains("Groq is down.", result.Error?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Fallback_loops_in_configuration_are_reported()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Ai:Provider"] = "a",
                ["Ai:Profiles:a:Kind"] = "Fake",
                ["Ai:Profiles:a:FallbackTo"] = "b",
                ["Ai:Profiles:b:Kind"] = "Fake",
                ["Ai:Profiles:b:FallbackTo"] = "a",
            })
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton(TimeProvider.System);
        services.AddLogging();
        services.AddAi();
        await using var provider = services.BuildServiceProvider();

        var result = await provider.GetRequiredService<IAiProvider>().CompleteAsync(Request, CancellationToken.None);

        Assert.Equal("Ai.BrokenProfile", result.Error?.Code);
    }

    private static FallbackAiProvider Fallback(StubProvider primary, StubProvider backup) =>
        new(primary, backup.Name, () => backup, NullLogger.Instance);

    private sealed class StubProvider(string name, Result<AiCompletion> answer) : IAiProvider
    {
        public int Calls { get; private set; }

        public string Name => name;

        public Task<Result<AiCompletion>> CompleteAsync(AiRequest request, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(answer);
        }

        public Task<Result<AiReply>> ChatAsync(AiChat chat, CancellationToken cancellationToken) =>
            Task.FromResult<Result<AiReply>>(Error.Failure("Stub.NoChat", "Not scripted."));
    }
}
