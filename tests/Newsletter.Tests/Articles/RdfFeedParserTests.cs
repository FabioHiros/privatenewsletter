using System.Xml.Linq;
using Newsletter.Features.Articles.Feeds;

namespace Newsletter.Tests.Articles;

public sealed class RdfFeedParserTests
{
    private const string SteamStyleFeed = """
        <?xml version="1.0" encoding="UTF-8" ?>
        <rdf:RDF xmlns:rdf="http://www.w3.org/1999/02/22-rdf-syntax-ns#" xmlns:dc="http://purl.org/dc/elements/1.1/"
                 xmlns:content="http://purl.org/rss/1.0/modules/content/" xmlns="http://purl.org/rss/1.0/">
          <channel rdf:about="http://www.steampowered.com"><title>Steam RSS News Feed</title></channel>
          <item rdf:about="https://store.steampowered.com/news/295560/">
            <title><![CDATA[Steam Winter Sale 2026 starts December 18]]></title>
            <link><![CDATA[https://store.steampowered.com/news/295560/]]></link>
            <pubDate>Wed, 25 Nov 2026 18:57:00 -0800</pubDate>
            <category>Valve news update</category>
            <dc:subject>Valve news update</dc:subject>
            <dc:date>2026-11-25T18:57:00-0800</dc:date>
            <content:encoded><![CDATA[The <b>Winter Sale</b> runs for two weeks.]]></content:encoded>
          </item>
          <item rdf:about="no-link"><title>Missing link</title></item>
        </rdf:RDF>
        """;

    [Fact]
    public void Rss_1_items_become_feed_items()
    {
        var document = XDocument.Parse(SteamStyleFeed);

        var item = Assert.Single(RdfFeedParser.Parse(document));

        Assert.Equal("Steam Winter Sale 2026 starts December 18", item.Title);
        Assert.Equal("https://store.steampowered.com/news/295560/", item.Url);
        Assert.Equal("The Winter Sale runs for two weeks.", item.Summary);
        Assert.Equal(new DateTimeOffset(2026, 11, 25, 18, 57, 0, TimeSpan.FromHours(-8)), item.PublishedAt);
        Assert.Equal(["Valve news update"], item.Categories);
    }
}
