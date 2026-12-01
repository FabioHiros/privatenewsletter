using Microsoft.Extensions.Logging;
using Newsletter.Ai.Abstractions;
using Newsletter.Kernel.Results;

namespace Newsletter.Ai.Fallback;

internal sealed partial class FallbackAiProvider(IAiProvider primary, string fallbackName, Func<Result<IAiProvider>> fallback, ILogger logger)
    : IAiProvider, IDisposable
{
    public string Name => primary.Name;

    public Task<Result<AiCompletion>> CompleteAsync(AiRequest request, CancellationToken cancellationToken) =>
        WithFallbackAsync(provider => provider.CompleteAsync(request, cancellationToken));

    public Task<Result<AiReply>> ChatAsync(AiChat chat, CancellationToken cancellationToken) =>
        WithFallbackAsync(provider => provider.ChatAsync(chat, cancellationToken));

    public void Dispose() => (primary as IDisposable)?.Dispose();

    private async Task<Result<T>> WithFallbackAsync<T>(Func<IAiProvider, Task<Result<T>>> call)
    {
        var first = await call(primary);
        if (first.IsSuccess)
        {
            return first;
        }

        LogFallingBack(logger, primary.Name, fallbackName, first.Error.Message);
        var backup = fallback();
        if (backup.IsFailure)
        {
            return Error.Unavailable("Ai.AllProvidersFailed", $"{first.Error.Message} The fallback '{fallbackName}' is unusable: {backup.Error.Message}");
        }

        var second = await call(backup.Value);
        return second.IsSuccess
            ? second
            : Error.Unavailable("Ai.AllProvidersFailed", $"{first.Error.Message} The fallback '{fallbackName}' also failed: {second.Error.Message}");
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "AI profile {Primary} failed, trying {Fallback}: {Reason}")]
    private static partial void LogFallingBack(ILogger logger, string primary, string fallback, string reason);
}
