using Newsletter.Features.Digests.Contracts;
using Newsletter.Features.Digests.Domain;
using Newsletter.Features.Summaries.Contracts;

namespace Newsletter.Tests.Digests;

public sealed class DigestBuilderTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 30, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void An_empty_digest_is_refused()
    {
        var result = new DigestBuilder(Now, TimeZoneInfo.Utc).Build();

        Assert.Equal(DigestErrors.NothingNewCode, result.Error?.Code);
    }

    [Fact]
    public void Items_are_grouped_by_source_with_the_newest_first()
    {
        var result = new DigestBuilder(Now, TimeZoneInfo.Utc)
            .WithOverview("  Big day.  ", "fake")
            .AddSummaries([Summary("Zeta", "Old", -5), Summary("Alpha", "Only", -1), Summary("Zeta", "New", -2)])
            .Build();

        Assert.Equal(["Only", "New", "Old"], result.Value.Items.Select(item => item.Title));
        Assert.Equal("Big day.", result.Value.Overview);
    }

    [Fact]
    public void The_title_is_written_in_the_editorial_time_zone()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

        var result = new DigestBuilder(Now, zone).AddSummaries([Summary("Alpha", "Only", -1)]).Build();

        Assert.Equal("Edition of Monday, 30 November 2026 · 07:00", result.Value.Title);
    }

    private static SummaryDto Summary(string source, string title, int hoursAgo) =>
        new(Guid.CreateVersion7(), source, title, $"https://example.com/{title}", Now.AddHours(hoursAgo), $"{title} summary");
}
