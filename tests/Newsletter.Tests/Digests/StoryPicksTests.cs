using Newsletter.Features.Digests.Selection;
using Newsletter.Features.Summaries.Contracts;

namespace Newsletter.Tests.Digests;

public sealed class StoryPicksTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    private static readonly IReadOnlyList<SummaryDto> Candidates =
    [
        Summary("BBC", "Election called", -1),
        Summary("BBC", "Storm warning", -2),
        Summary("BBC", "Local fair", -3),
        Summary("BBC", "Weather update", -4),
        Summary("Steam", "Winter Sale dates", -5),
        Summary("Polygon", "GTA 6 review", -6),
    ];

    [Fact]
    public void The_editor_reply_is_read_as_numbers_in_order_ignoring_junk()
    {
        var picks = StoryPicks.Parse("Here you go: 5, 1, 99, 1, 0, 6", candidateCount: 6);

        Assert.Equal([4, 0, 5], picks);
    }

    [Fact]
    public void The_editor_order_is_kept_and_the_digest_is_capped()
    {
        var chosen = StoryPicks.Choose(Candidates, [4, 0, 5], count: 2, maxPerSource: 3);

        Assert.Equal(["Winter Sale dates", "Election called"], chosen.Select(story => story.Title));
    }

    [Fact]
    public void No_source_takes_more_than_its_share()
    {
        var chosen = StoryPicks.Choose(Candidates, [0, 1, 2, 3], count: 4, maxPerSource: 2);

        Assert.Equal(2, chosen.Count(story => story.SourceName == "BBC"));
        Assert.Equal(4, chosen.Count);
    }

    [Fact]
    public void Without_an_editor_the_newest_stories_alternate_between_sources()
    {
        var chosen = StoryPicks.Choose(Candidates, [], count: 4, maxPerSource: 3);

        Assert.Equal(["Election called", "Winter Sale dates", "GTA 6 review", "Storm warning"], chosen.Select(story => story.Title));
    }

    private static SummaryDto Summary(string source, string title, int hoursAgo) =>
        new(Guid.CreateVersion7(), source, title, $"https://example.com/{Uri.EscapeDataString(title)}", Now.AddHours(hoursAgo), $"{title} summary");
}
