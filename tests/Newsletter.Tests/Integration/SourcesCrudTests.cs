using Newsletter.Features.Sources.Contracts;
using Newsletter.Features.Sources.Slices.GetSource;
using Newsletter.Features.Sources.Slices.UpdateSource;
using Newsletter.Kernel.Results;

namespace Newsletter.Tests.Integration;

public sealed class SourcesCrudTests : IAsyncLifetime
{
    private FeatureTestHost _host = null!;

    public async Task InitializeAsync() => _host = await FeatureTestHost.StartAsync();

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task A_source_goes_through_create_read_update_and_delete()
    {
        var id = (await _host.SendAsync(new CreateSourceCommand(" Example ", "https://example.com/feed.xml"))).Value;
        Assert.Equal(new SourceDto(id, "Example", "https://example.com/feed.xml", true), (await _host.SendAsync(new GetSourceQuery(id))).Value);

        await _host.SendAsync(new UpdateSourceCommand(id, "Renamed", "https://example.com/rss", IsEnabled: false));
        Assert.Empty((await _host.SendAsync(new ListSourcesQuery(EnabledOnly: true))).Value);
        Assert.Equal("Renamed", Assert.Single((await _host.SendAsync(new ListSourcesQuery(EnabledOnly: false))).Value).Name);

        await _host.SendAsync(new DeleteSourceCommand(id));
        Assert.Equal(ErrorKind.NotFound, (await _host.SendAsync(new GetSourceQuery(id))).Error?.Kind);
    }

    [Fact]
    public async Task The_same_feed_cannot_be_added_twice()
    {
        await _host.SendAsync(new CreateSourceCommand("One", "https://example.com/feed.xml"));

        var duplicate = await _host.SendAsync(new CreateSourceCommand("Two", "https://example.com/feed.xml"));

        Assert.Equal("Source.DuplicateFeed", duplicate.Error?.Code);
    }

    [Theory]
    [InlineData("", "https://example.com/feed.xml")]
    [InlineData("Name", "not a url")]
    [InlineData("Name", "ftp://example.com/feed.xml")]
    public async Task Invalid_sources_are_rejected(string name, string feedUrl)
    {
        var result = await _host.SendAsync(new CreateSourceCommand(name, feedUrl));

        Assert.Equal(ErrorKind.Validation, result.Error?.Kind);
    }

    [Fact]
    public async Task Updating_or_deleting_a_missing_source_reports_not_found()
    {
        var missing = Guid.CreateVersion7();

        Assert.Equal(ErrorKind.NotFound, (await _host.SendAsync(new UpdateSourceCommand(missing, "X", "https://example.com/x", true))).Error?.Kind);
        Assert.Equal(ErrorKind.NotFound, (await _host.SendAsync(new DeleteSourceCommand(missing))).Error?.Kind);
    }
}
