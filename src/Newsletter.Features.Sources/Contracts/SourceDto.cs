namespace Newsletter.Features.Sources.Contracts;

public sealed record SourceDto(Guid Id, string Name, string FeedUrl, bool IsEnabled);
