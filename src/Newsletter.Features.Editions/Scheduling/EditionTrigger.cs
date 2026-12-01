using System.Threading.Channels;

namespace Newsletter.Features.Editions.Scheduling;

internal sealed class EditionTrigger
{
    private readonly Channel<bool> _requests = Channel.CreateBounded<bool>(new BoundedChannelOptions(1)
    {
        FullMode = BoundedChannelFullMode.DropWrite,
    });

    public bool IsQueued => _requests.Reader.Count > 0;

    public void Request() => _requests.Writer.TryWrite(true);

    public Task WaitAsync(CancellationToken cancellationToken) => _requests.Reader.ReadAsync(cancellationToken).AsTask();
}
