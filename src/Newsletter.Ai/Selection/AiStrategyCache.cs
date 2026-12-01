using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Newsletter.Ai.Abstractions;
using Newsletter.Ai.Configuration;
using Newsletter.Ai.Fallback;
using Newsletter.Kernel.Results;

namespace Newsletter.Ai.Selection;

internal sealed class AiStrategyCache(AiProviderFactory factory, ILogger<FallbackAiProvider> logger) : IDisposable
{
    private readonly ConcurrentDictionary<string, Lazy<Result<IAiProvider>>> _strategies = new(StringComparer.OrdinalIgnoreCase);

    public Result<IAiProvider> Get(string profileName, AiOptions options)
    {
        var strategy = _strategies.GetOrAdd(profileName, name => new Lazy<Result<IAiProvider>>(() => Build(name, options))).Value;
        if (strategy.IsFailure)
        {
            _strategies.TryRemove(profileName, out _);
        }

        return strategy;
    }

    public void Dispose()
    {
        foreach (var strategy in _strategies.Values.Where(strategy => strategy.IsValueCreated && strategy.Value.IsSuccess))
        {
            (strategy.Value.Value as IDisposable)?.Dispose();
        }
    }

    private Result<IAiProvider> Build(string profileName, AiOptions options)
    {
        var primary = factory.Create(profileName, options);
        if (primary.IsFailure)
        {
            return primary;
        }

        var fallbackName = AiProviderFactory.FallbackOf(profileName, options);
        if (fallbackName.IsFailure)
        {
            (primary.Value as IDisposable)?.Dispose();
            return fallbackName.Error;
        }

        return fallbackName.Value is { } fallback
            ? new FallbackAiProvider(primary.Value, fallback, () => Get(fallback, options), logger)
            : primary;
    }
}
