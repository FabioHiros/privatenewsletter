namespace Newsletter.Features.Telegram.Gateway;

internal sealed class DisabledTelegramGateway : ITelegramGateway
{
    public bool IsEnabled => false;

    public Task SendAsync(long chatId, string html, CancellationToken cancellationToken) => Task.CompletedTask;

    public Task ShowTypingAsync(long chatId, CancellationToken cancellationToken) => Task.CompletedTask;
}
