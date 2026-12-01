using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Newsletter.Kernel.Results;

namespace Newsletter.Kernel.Messaging.Pipeline;

internal sealed partial class LoggingDecorator<TRequest, TResult>(
    IHandler<TRequest, TResult> inner,
    ILogger<LoggingDecorator<TRequest, TResult>> logger)
    : IHandler<TRequest, TResult>
    where TRequest : IRequest<TResult>
{
    public async Task<Result<TResult>> HandleAsync(TRequest request, CancellationToken cancellationToken)
    {
        var name = typeof(TRequest).Name;
        var started = Stopwatch.GetTimestamp();
        var result = await inner.HandleAsync(request, cancellationToken);
        var elapsed = Stopwatch.GetElapsedTime(started).TotalMilliseconds;

        if (result.IsSuccess)
        {
            LogHandled(logger, name, elapsed);
        }
        else
        {
            LogFailed(logger, name, elapsed, result.Error.Code, result.Error.Message);
        }

        return result;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "{Request} handled in {ElapsedMs:0} ms")]
    private static partial void LogHandled(ILogger logger, string request, double elapsedMs);

    [LoggerMessage(Level = LogLevel.Warning, Message = "{Request} failed in {ElapsedMs:0} ms with {Code}: {Reason}")]
    private static partial void LogFailed(ILogger logger, string request, double elapsedMs, string code, string reason);
}
