using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Features.Articles.Feeds;
using Newsletter.Kernel.Results;
using NSubstitute;

namespace Newsletter.Tests.Articles;

public sealed class FeedDiscovererTests : IDisposable
{
    private readonly IFeedReader _reader = Substitute.For<IFeedReader>();
    private readonly ServiceProvider _services;
    private string _page = "<html><head><title>Plain Site</title></head><body></body></html>";

    public FeedDiscovererTests()
    {
        _reader.ReadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Result<IReadOnlyList<FeedItem>>>(Error.Unavailable("Feed.Unreadable", "not a feed")));

        var services = new ServiceCollection();
        services.AddHttpClient("site").ConfigurePrimaryHttpMessageHandler(() => new PageHandler(() => _page));
        _services = services.BuildServiceProvider();
    }

    private FeedDiscoverer Discoverer => new(_services.GetRequiredService<IHttpClientFactory>().CreateClient("site"), _reader);

    [Fact]
    public async Task Feeds_advertised_by_the_page_are_found_and_named_after_the_site()
    {
        _page = """
            <html><head>
              <meta property="og:site_name" content="The Example Times">
              <link rel="alternate" type="application/rss+xml" href="/news/rss.xml">
            </head></html>
            """;
        Readable("https://site.test/news/rss.xml");

        var feed = await Discoverer.DiscoverAsync(new Uri("https://site.test/"), CancellationToken.None);

        Assert.Equal("https://site.test/news/rss.xml", feed.Value.FeedUrl);
        Assert.Equal("The Example Times", feed.Value.SiteName);
    }

    [Fact]
    public async Task Common_feed_paths_are_tried_when_the_page_advertises_none()
    {
        Readable("https://site.test/feed");

        var feed = await Discoverer.DiscoverAsync(new Uri("https://site.test/some/page"), CancellationToken.None);

        Assert.Equal("https://site.test/feed", feed.Value.FeedUrl);
        Assert.Equal("Plain Site", feed.Value.SiteName);
    }

    [Fact]
    public async Task Sites_without_a_feed_report_not_found()
    {
        var feed = await Discoverer.DiscoverAsync(new Uri("https://site.test/"), CancellationToken.None);

        Assert.Equal(ErrorKind.NotFound, feed.Error?.Kind);
    }

    [Theory]
    [InlineData("theguardian.com", "https://theguardian.com/")]
    [InlineData(" https://www.bbc.co.uk/news ", "https://www.bbc.co.uk/news")]
    [InlineData("not a website", null)]
    [InlineData("ftp://files.example.com", null)]
    public void Website_addresses_are_normalised(string text, string? expected)
    {
        var parsed = WebsiteAddress.TryParse(text, out var website);

        Assert.Equal(expected is not null, parsed);
        Assert.Equal(expected, website?.AbsoluteUri);
    }

    public void Dispose() => _services.Dispose();

    private void Readable(string feedUrl) =>
        _reader.ReadAsync(feedUrl, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Result<IReadOnlyList<FeedItem>>>(new List<FeedItem> { new("Story", "https://site.test/story", "Text", null, []) }));

    private sealed class PageHandler(Func<string> page) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(page()), RequestMessage = request });
    }
}
