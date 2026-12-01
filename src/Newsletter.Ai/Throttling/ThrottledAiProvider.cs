using System.Threading.RateLimiting;
using Newsletter.Ai.Abstractions;
using Newsletter.Kernel.Results;

namespace Newsletter.Ai.Throttling;

internal sealed class ThrottledAiProvider(IAiProvider inner, int requestsPerMinute, TimeProvider time) : IAiProvider, IDisposable
{
    private readonly SlidingWindowRateLimiter _limiter = new(new SlidingWindowRateLimiterOptions
    {
        PermitLimit = Math.Max(1, requestsPerMinute),
        Window = TimeSpan.FromMinutes(1),
        SegmentsPerWindow = 6,
        QueueLimit = int.MaxValue,
        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
        AutoReplenishment = true,
    });

    public string Name => inner.Name;

    public Task<Result<AiCompletion>> CompleteAsync(AiRequest request, CancellationToken cancellationToken) =>
        ThrottleAsync(() => inner.CompleteAsync(request, cancellationToken), cancellationToken);

    public Task<Result<AiReply>> ChatAsync(AiChat chat, CancellationToken cancellationToken) =>
        ThrottleAsync(() => inner.ChatAsync(chat, cancellationToken), cancellationToken);

    public void Dispose()
    {
        _limiter.Dispose();
        (inner as IDisposable)?.Dispose();
    }

    private async Task<Result<T>> ThrottleAsync<T>(Func<Task<Result<T>>> call, CancellationToken cancellationToken)
    {
        using var lease = await _limiter.AcquireAsync(1, cancellationToken);
        if (!lease.IsAcquired)
        {
            return Error.Unavailable("Ai.RateLimited", $"The rate limit for '{Name}' was reached at {time.GetUtcNow():O}.");
        }

        return await call();
    }
}
