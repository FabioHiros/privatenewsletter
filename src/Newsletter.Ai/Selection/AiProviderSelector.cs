using Microsoft.Extensions.Options;
using Newsletter.Ai.Abstractions;
using Newsletter.Ai.Configuration;
using Newsletter.Kernel.Results;

namespace Newsletter.Ai.Selection;

internal sealed class AiProviderSelector(IOptionsMonitor<AiOptions> options, AiStrategyCache strategies, string? purpose) : IAiProvider
{
    public string Name => options.CurrentValue.ProfileFor(purpose);

    public Task<Result<AiCompletion>> CompleteAsync(AiRequest request, CancellationToken cancellationToken) =>
        UseCurrentAsync(strategy => strategy.CompleteAsync(request, cancellationToken));

    public Task<Result<AiReply>> ChatAsync(AiChat chat, CancellationToken cancellationToken) =>
        UseCurrentAsync(strategy => strategy.ChatAsync(chat, cancellationToken));

    private Task<Result<T>> UseCurrentAsync<T>(Func<IAiProvider, Task<Result<T>>> call)
    {
        var current = options.CurrentValue;
        var strategy = strategies.Get(current.ProfileFor(purpose), current);
        return strategy.IsSuccess ? call(strategy.Value) : Task.FromResult<Result<T>>(strategy.Error);
    }
}
