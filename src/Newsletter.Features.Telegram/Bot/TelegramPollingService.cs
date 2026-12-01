using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Newsletter.Features.Telegram.Bot;

internal sealed partial class TelegramPollingService(
    ITelegramBotClient bot,
    TelegramUpdateHandler handler,
    IServiceScopeFactory scopes,
    ILogger<TelegramPollingService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await PublishCommandMenuAsync(stoppingToken);
        var options = new ReceiverOptions { AllowedUpdates = [UpdateType.Message], DropPendingUpdates = true };
        await bot.ReceiveAsync(handler, options, stoppingToken);
    }

    private async Task PublishCommandMenuAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var router = scope.ServiceProvider.GetRequiredService<BotCommandRouter>();
        var menu = router.Commands.Select(command => new BotCommand { Command = command.Name, Description = command.Description });
        try
        {
            await bot.SetMyCommands(menu, cancellationToken: cancellationToken);
        }
        catch (Exception exception) when (exception is ApiRequestException or HttpRequestException)
        {
            LogMenuFailed(logger, exception);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Could not publish the bot's command menu; the bot keeps running")]
    private static partial void LogMenuFailed(ILogger logger, Exception exception);
}
