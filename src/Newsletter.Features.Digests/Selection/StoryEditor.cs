using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newsletter.Ai.Abstractions;
using Newsletter.Features.Digests.Prompts;
using Newsletter.Features.Summaries.Contracts;

namespace Newsletter.Features.Digests.Selection;

internal sealed partial class StoryEditor(
    [FromKeyedServices(AiPurposes.Editor)] IAiProvider ai,
    IOptions<DigestsOptions> options,
    ILogger<StoryEditor> logger)
{
    public async Task<IReadOnlyList<SummaryDto>> PickAsync(IReadOnlyList<SummaryDto> candidates, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        IReadOnlyList<int> ranked = [];
        if (candidates.Count > 1)
        {
            var reply = await ai.CompleteAsync(StorySelectionPrompt.Create(candidates, settings.StoriesPerDigest, settings.MaxStoriesPerSource), cancellationToken);
            if (reply.IsSuccess)
            {
                ranked = StoryPicks.Parse(reply.Value.Text, candidates.Count);
            }
            else
            {
                LogRankingSkipped(logger, reply.Error.Message);
            }
        }

        return StoryPicks.Choose(candidates, ranked, settings.StoriesPerDigest, settings.MaxStoriesPerSource);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Choosing stories without the AI editor: {Reason}")]
    private static partial void LogRankingSkipped(ILogger logger, string reason);
}
