namespace Newsletter.Features.Digests.Contracts;

public sealed record DigestItemDto(string SourceName, string Title, string Url, string Summary, DateTimeOffset PublishedAt);
