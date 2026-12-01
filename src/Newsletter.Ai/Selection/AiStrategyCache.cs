using System.Collections.Concurrent;
using Newsletter.Ai.Abstractions;
using Newsletter.Ai.Configuration;
using Newsletter.Kernel.Results;

namespace Newsletter.Ai.Selection;

internal sealed class AiStrategyCache(AiProviderFactory factory) : IDisposable
{
    private readonly ConcurrentDictionary<string, Lazy<Result<IAiProvider>>> _strategies = new(StringComparer.OrdinalIgnoreCase);

    public Result<IAiProvider> Get(string profileName, AiOptions options)
    {
        var strategy = _strategies.GetOrAdd(profileName, name => new Lazy<Result<IAiProvider>>(() => factory.Create(name, options))).Value;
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
}
