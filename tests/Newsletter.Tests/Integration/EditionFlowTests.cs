using Newsletter.Features.Articles.Feeds;
using Newsletter.Features.Digests.Contracts;
using Newsletter.Features.Editions.Slices.RunEdition;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Slices.CreateSubscriber;
using Newsletter.Features.Telegram.Slices.GetChatAccess;

namespace Newsletter.Tests.Integration;

public sealed class EditionFlowTests : IAsyncLifetime
{
    private FeatureTestHost _host = null!;

    public async Task InitializeAsync() => _host = await FeatureTestHost.StartAsync();

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task An_edition_fetches_summarizes_and_publishes_a_digest()
    {
        await _host.SendAsync(new CreateSourceCommand("Example", "https://example.com/feed.xml"));
        _host.Feed.Items.Add(Item("Rates hold steady", "The central bank kept rates unchanged on Monday."));
        _host.Feed.Items.Add(Item("New probe launched", "A probe left for Jupiter's moons this morning."));

        var report = (await _host.SendAsync(new RunEditionCommand())).Value;

        Assert.Equal(2, report.ArticlesAdded);
        Assert.Equal(2, report.Summarized);
        Assert.NotNull(report.DigestId);

        var digest = (await _host.SendAsync(GetDigestQuery.Latest)).Value;
        Assert.Equal(report.DigestId, digest.Id);
        Assert.Equal(2, digest.Items.Count);
        Assert.Contains(digest.Items, item => item.Summary.Contains("central bank", StringComparison.Ordinal));
        Assert.False(string.IsNullOrWhiteSpace(digest.Overview));
    }

    [Fact]
    public async Task A_second_edition_with_nothing_new_does_not_publish_an_empty_digest()
    {
        await _host.SendAsync(new CreateSourceCommand("Example", "https://example.com/feed.xml"));
        _host.Feed.Items.Add(Item("Only story", "Something happened."));
        await _host.SendAsync(new RunEditionCommand());
        _host.Clock.Advance(TimeSpan.FromHours(1));

        var second = (await _host.SendAsync(new RunEditionCommand())).Value;

        Assert.Equal(0, second.ArticlesAdded);
        Assert.Null(second.DigestId);
        Assert.Contains(second.Notes, note => note.StartsWith("No new summaries", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Subscribers_are_unique_per_chat_and_recognised_by_the_bot()
    {
        await _host.SendAsync(new CreateSubscriberCommand(1234, "Ana", IsTrusted: true));

        var duplicate = await _host.SendAsync(new CreateSubscriberCommand(1234, "Ana again", IsTrusted: false));

        Assert.Equal("Subscriber.Duplicate", duplicate.Error?.Code);
        Assert.Equal(ChatAccess.Trusted, (await _host.SendAsync(new GetChatAccessQuery(1234))).Value);
        Assert.Equal(ChatAccess.Stranger, (await _host.SendAsync(new GetChatAccessQuery(5678))).Value);
    }

    private static FeedItem Item(string title, string summary) =>
        new(title, $"https://example.com/{Uri.EscapeDataString(title)}", summary, FeatureTestHost.Start.AddHours(-1), []);
}
