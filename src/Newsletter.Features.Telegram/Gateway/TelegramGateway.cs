using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Newsletter.Features.Telegram.Gateway;

internal sealed class TelegramGateway(ITelegramBotClient bot) : ITelegramGateway
{
    public const string HttpClientName = "telegram";

    private static readonly LinkPreviewOptions NoPreviews = new() { IsDisabled = true };

    public bool IsEnabled => true;

    public async Task SendAsync(long chatId, string html, CancellationToken cancellationToken)
    {
        foreach (var chunk in TelegramMessageSplitter.Split(html))
        {
            await bot.SendMessage(chatId, chunk, parseMode: ParseMode.Html, linkPreviewOptions: NoPreviews, cancellationToken: cancellationToken);
        }
    }

    public async Task ShowTypingAsync(long chatId, CancellationToken cancellationToken)
    {
        try
        {
            await bot.SendChatAction(chatId, ChatAction.Typing, cancellationToken: cancellationToken);
        }
        catch (Exception exception) when (exception is ApiRequestException or HttpRequestException)
        {
            return;
        }
    }
}
