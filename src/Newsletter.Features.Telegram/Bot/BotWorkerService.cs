using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Newsletter.Features.Telegram.Bot;

internal sealed partial class BotWorkerService(
    BotInbox inbox,
    IBotMessageProcessor processor,
    IOptions<TelegramOptions> options,
    ILogger<BotWorkerService> logger)
    : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var workers = Math.Max(1, options.Value.MaxConcurrentMessages);
        return Task.WhenAll(Enumerable.Range(0, workers).Select(_ => WorkAsync(stoppingToken)));
    }

    private async Task WorkAsync(CancellationToken stoppingToken)
    {
        await foreach (var message in inbox.ReadAllAsync(stoppingToken))
        {
            try
            {
                await processor.ProcessAsync(message, stoppingToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                LogMessageFailed(logger, exception, message.ChatId);
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Could not answer a message from chat {ChatId}")]
    private static partial void LogMessageFailed(ILogger logger, Exception exception, long chatId);
}
