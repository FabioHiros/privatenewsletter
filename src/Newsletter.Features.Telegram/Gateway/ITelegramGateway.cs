namespace Newsletter.Features.Telegram.Gateway;

internal interface ITelegramGateway
{
    bool IsEnabled { get; }

    Task SendAsync(long chatId, string html, CancellationToken cancellationToken);

    Task ShowTypingAsync(long chatId, CancellationToken cancellationToken);
}
