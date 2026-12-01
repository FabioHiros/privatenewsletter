namespace Newsletter.Features.Digests.Domain;

internal sealed record DigestItem(string SourceName, string Title, string Url, string Summary, DateTimeOffset PublishedAt);
