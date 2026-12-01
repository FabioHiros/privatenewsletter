using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using Newsletter.Features.Articles.Feeds;

namespace Newsletter.Features.Articles.Filtering;

internal sealed class PromotionFilter(IOptions<PromotionFilterOptions> options)
{
    private static readonly TimeSpan MatchTimeout = TimeSpan.FromMilliseconds(250);

    private readonly Regex[] _keepTitles = Compile(options.Value.KeepTitlePatterns);
    private readonly Regex[] _blockTitles = Compile(options.Value.BlockTitlePatterns);
    private readonly Regex[] _blockCategories = Compile(options.Value.BlockCategoryPatterns);
    private readonly Regex[] _blockUrls = Compile(options.Value.BlockUrlPatterns);

    public bool IsPromotion(FeedItem item)
    {
        if (AnyMatch(_keepTitles, item.Title))
        {
            return false;
        }

        return AnyMatch(_blockTitles, item.Title)
               || AnyMatch(_blockUrls, item.Url)
               || item.Categories.Any(category => AnyMatch(_blockCategories, category.Trim()));
    }

    public static Regex[] Compile(IEnumerable<string> patterns) =>
        [.. patterns.Select(pattern => new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, MatchTimeout))];

    private static bool AnyMatch(Regex[] patterns, string text)
    {
        try
        {
            return patterns.Any(pattern => pattern.IsMatch(text));
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }
}
