using Newsletter.Features.Articles.Contracts;
using Newsletter.Features.Articles.Feeds;
using Newsletter.Features.Sources.Contracts;

namespace Newsletter.Tests.Integration;

public sealed class ArticleIngestionTests : IAsyncLifetime
{
    private FeatureTestHost _host = null!;

    public async Task InitializeAsync() => _host = await FeatureTestHost.StartAsync();

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task New_stories_below_long_running_top_stories_are_still_picked_up()
    {
        await _host.SendAsync(new CreateSourceCommand("Front page", "https://example.com/rank.xml"));
        for (var rank = 0; rank < 8; rank++)
        {
            _host.Feed.Items.Add(Item($"Top story {rank}", hoursAgo: 10 + rank));
        }

        Assert.Equal(8, (await _host.SendAsync(new FetchArticlesCommand())).Value.ArticlesAdded);

        _host.Feed.Items.Add(Item("Fresh story A", hoursAgo: 1));
        _host.Feed.Items.Add(Item("Fresh story B", hoursAgo: 2));
        var second = (await _host.SendAsync(new FetchArticlesCommand())).Value;

        Assert.Equal(2, second.ArticlesAdded);
    }

    [Fact]
    public async Task A_story_listed_by_two_sources_is_stored_once()
    {
        await _host.SendAsync(new CreateSourceCommand("World", "https://example.com/world.xml"));
        await _host.SendAsync(new CreateSourceCommand("Technology", "https://example.com/technology.xml"));
        _host.Feed.Items.Add(Item("Shared story", hoursAgo: 1));
        _host.Feed.Items.Add(Item("Another shared story", hoursAgo: 2));

        var report = await _host.SendAsync(new FetchArticlesCommand());

        Assert.True(report.IsSuccess);
        Assert.Equal(2, report.Value.ArticlesAdded);
    }

    private static FeedItem Item(string title, int hoursAgo) =>
        new(title, $"https://example.com/{Uri.EscapeDataString(title)}", $"{title} text", FeatureTestHost.Start.AddHours(-hoursAgo), []);
}
