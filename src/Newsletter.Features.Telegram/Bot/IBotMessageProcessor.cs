namespace Newsletter.Features.Telegram.Bot;

internal interface IBotMessageProcessor
{
    Task ProcessAsync(BotMessage message, CancellationToken cancellationToken);
}
