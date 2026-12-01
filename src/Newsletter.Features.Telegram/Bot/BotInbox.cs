using System.Threading.Channels;

namespace Newsletter.Features.Telegram.Bot;

internal sealed class BotInbox
{
    private readonly Channel<BotMessage> _messages = Channel.CreateUnbounded<BotMessage>(new UnboundedChannelOptions { SingleWriter = true });

    public bool Post(BotMessage message) => _messages.Writer.TryWrite(message);

    public IAsyncEnumerable<BotMessage> ReadAllAsync(CancellationToken cancellationToken) => _messages.Reader.ReadAllAsync(cancellationToken);
}
