using Microsoft.Extensions.DependencyInjection;
using Newsletter.Features.Telegram.Gateway;

namespace Newsletter.Features.Telegram.Bot;

internal sealed class BotMessageProcessor(IServiceScopeFactory scopes, ITelegramGateway gateway, TimeProvider time) : IBotMessageProcessor
{
    private static readonly TimeSpan TypingRefresh = TimeSpan.FromSeconds(4);

    public async Task ProcessAsync(BotMessage message, CancellationToken cancellationToken)
    {
        using var typing = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var indicator = KeepTypingAsync(message.ChatId, typing.Token);
        string reply;
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            reply = await scope.ServiceProvider.GetRequiredService<BotCommandRouter>().RouteAsync(message, cancellationToken);
        }
        finally
        {
            await typing.CancelAsync();
            await indicator;
        }

        await gateway.SendAsync(message.ChatId, reply, cancellationToken);
    }

    private async Task KeepTypingAsync(long chatId, CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await gateway.ShowTypingAsync(chatId, cancellationToken);
                await Task.Delay(TypingRefresh, time, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            return;
        }
    }
}
