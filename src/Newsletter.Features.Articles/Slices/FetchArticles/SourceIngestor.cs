using Microsoft.Extensions.Options;
using Newsletter.Features.Articles.Content;
using Newsletter.Features.Articles.Domain;
using Newsletter.Features.Articles.Feeds;
using Newsletter.Features.Articles.Filtering;
using Newsletter.Features.Articles.Storage;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Articles.Slices.FetchArticles;

internal sealed class SourceIngestor(
    IFeedReader feeds,
    IArticleContentExtractor extractor,
    PromotionFilter promotions,
    IRepository<Article> articles,
    IOptions<ArticlesOptions> options,
    TimeProvider time)
{
    public async Task<Result<IngestionCount>> IngestAsync(SourceDto source, ISet<string> claimedUrls, CancellationToken cancellationToken)
    {
        var feed = await feeds.ReadAsync(source.FeedUrl, cancellationToken);
        if (feed.IsFailure)
        {
            return feed.Error;
        }

        var now = time.GetUtcNow();
        var oldest = now.AddHours(-options.Value.MaxAgeHours);
        var recent = feed.Value
            .Where(item => (item.PublishedAt ?? now) >= oldest)
            .DistinctBy(item => item.Url)
            .ToList();
        var known = await articles.ListAsync(new ArticlesWithUrls(recent.Select(item => item.Url).ToList()), cancellationToken);
        var knownUrls = known.Select(article => article.Url).ToHashSet(StringComparer.Ordinal);
        var unseen = recent.Where(item => !knownUrls.Contains(item.Url) && !claimedUrls.Contains(item.Url)).ToList();
        var skipped = unseen.Count(promotions.IsPromotion);
        var candidates = unseen
            .Where(item => !promotions.IsPromotion(item))
            .OrderByDescending(item => item.PublishedAt ?? now)
            .Take(options.Value.MaxPerSource)
            .ToList();

        var added = 0;
        foreach (var item in candidates)
        {
            var content = await ContentOf(item, cancellationToken);
            articles.Add(Article.Create(source.Id, source.Name, item.Title, item.Url, content, item.PublishedAt ?? now, now));
            claimedUrls.Add(item.Url);
            added++;
        }

        return new IngestionCount(added, skipped);
    }

    private async Task<string> ContentOf(FeedItem item, CancellationToken cancellationToken)
    {
        var content = item.Summary;
        if (content.Length < options.Value.FullTextThreshold)
        {
            var extracted = await extractor.ExtractAsync(item.Url, cancellationToken);
            content = extracted.IsSuccess && extracted.Value.Length > content.Length ? extracted.Value : content;
        }

        var limit = options.Value.MaxContentCharacters;
        return content.Length <= limit ? content : content[..limit];
    }
}
