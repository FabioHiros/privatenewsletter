using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;

namespace Newsletter.Features.Telegram.Bot;

internal sealed partial class TelegramUpdateHandler(BotInbox inbox, ILogger<TelegramUpdateHandler> logger) : IUpdateHandler
{
    public Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
    {
        if (update.Message is { Text: { } text } message)
        {
            var quoted = message.ReplyToMessage?.Text ?? message.ReplyToMessage?.Caption;
            inbox.Post(new BotMessage(message.Chat.Id, message.From?.FirstName, text, quoted));
        }

        return Task.CompletedTask;
    }

    public Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource source, CancellationToken cancellationToken)
    {
        LogPollingError(logger, exception, source.ToString());
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Telegram error from {Source}")]
    private static partial void LogPollingError(ILogger logger, Exception exception, string source);
}
