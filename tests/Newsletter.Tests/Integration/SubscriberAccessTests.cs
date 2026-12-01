using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Slices.CreateSubscriber;
using Newsletter.Features.Telegram.Slices.GetChatAccess;
using Newsletter.Features.Telegram.Slices.UnsubscribeChat;
using Newsletter.Features.Telegram.Slices.UpdateSubscriber;
using Newsletter.Kernel.Results;

namespace Newsletter.Tests.Integration;

public sealed class SubscriberAccessTests : IAsyncLifetime
{
    private const long Chat = 4321;
    private FeatureTestHost _host = null!;

    public async Task InitializeAsync() => _host = await FeatureTestHost.StartAsync();

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task A_chat_moves_from_stranger_to_subscriber_to_trusted_and_back()
    {
        Assert.Equal(ChatAccess.Stranger, await AccessAsync());

        var id = (await _host.SendAsync(new CreateSubscriberCommand(Chat, "Bea", IsTrusted: false))).Value;
        Assert.Equal(ChatAccess.Subscriber, await AccessAsync());

        await _host.SendAsync(new UpdateSubscriberCommand(id, "Bea", IsTrusted: true));
        Assert.Equal(ChatAccess.Trusted, await AccessAsync());

        await _host.SendAsync(new UnsubscribeChatCommand(Chat));
        Assert.Equal(ChatAccess.Stranger, await AccessAsync());
    }

    [Fact]
    public async Task Unsubscribing_a_chat_that_is_not_subscribed_reports_not_found()
    {
        var result = await _host.SendAsync(new UnsubscribeChatCommand(Chat));

        Assert.Equal(ErrorKind.NotFound, result.Error?.Kind);
    }

    private async Task<ChatAccess> AccessAsync() => (await _host.SendAsync(new GetChatAccessQuery(Chat))).Value;
}
