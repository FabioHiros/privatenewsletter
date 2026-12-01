using System.Globalization;
using System.Text.RegularExpressions;
using Newsletter.Features.Summaries.Contracts;

namespace Newsletter.Features.Digests.Selection;

internal static partial class StoryPicks
{
    public static IReadOnlyList<int> Parse(string reply, int candidateCount) =>
        [.. Number().Matches(reply)
            .Select(match => int.Parse(match.Value, CultureInfo.InvariantCulture) - 1)
            .Where(index => index >= 0 && index < candidateCount)
            .Distinct()];

    public static IReadOnlyList<SummaryDto> Choose(IReadOnlyList<SummaryDto> candidates, IEnumerable<int> ranked, int count, int maxPerSource)
    {
        var chosen = new List<SummaryDto>();
        var perSource = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var candidate in ranked.Select(index => candidates[index]).Concat(Balanced(candidates)))
        {
            if (chosen.Count == count)
            {
                break;
            }

            var taken = perSource.GetValueOrDefault(candidate.SourceName);
            if (taken < maxPerSource && !chosen.Contains(candidate))
            {
                chosen.Add(candidate);
                perSource[candidate.SourceName] = taken + 1;
            }
        }

        return chosen;
    }

    private static IEnumerable<SummaryDto> Balanced(IReadOnlyList<SummaryDto> candidates)
    {
        var bySource = candidates
            .GroupBy(summary => summary.SourceName, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.OrderByDescending(summary => summary.PublishedAt).ToList())
            .OrderByDescending(group => group[0].PublishedAt)
            .ToList();

        for (var round = 0; round < bySource.Max(group => group.Count); round++)
        {
            foreach (var group in bySource.Where(group => round < group.Count))
            {
                yield return group[round];
            }
        }
    }

    [GeneratedRegex(@"\d+")]
    private static partial Regex Number();
}
