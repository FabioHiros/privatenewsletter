using Newsletter.Ai.Abstractions;
using Newsletter.Features.Summaries.Contracts;

namespace Newsletter.Features.Digests.Prompts;

internal static class StorySelectionPrompt
{
    public static AiRequest Create(IReadOnlyList<SummaryDto> candidates, int count, int maxPerSource)
    {
        var numbered = string.Join('\n', candidates.Select((summary, index) => $"[{index + 1}] ({summary.SourceName}) {summary.Title}: {summary.Text}"));

        return new AiRequestBuilder()
            .Instruct("You are the editor of a short personal newsletter about world news, technology and video games.")
            .Instruct($"Pick the {count} most important stories from the numbered candidates, most important first.")
            .Instruct("Prefer significant, widely relevant news. Skip minor patch notes, routine updates, listicles, opinion fluff and anything promotional.")
            .Instruct($"When several candidates cover the same story, pick only the best one. Pick at most {maxPerSource} stories from the same source.")
            .Instruct("Reply with the chosen numbers only, separated by commas, for example: 4, 12, 1")
            .WithSection("Candidates", numbered)
            .WithMaxOutputTokens(2000)
            .WithTemperature(0.1f)
            .Build();
    }
}
