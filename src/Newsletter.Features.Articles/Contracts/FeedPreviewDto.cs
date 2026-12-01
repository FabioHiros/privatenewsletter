namespace Newsletter.Features.Articles.Contracts;

public sealed record FeedPreviewDto(string FeedUrl, string SiteName, IReadOnlyList<FeedPreviewItemDto> Items);
