namespace Newsletter.Features.Digests.Contracts;

public sealed record DigestDto(Guid Id, string Title, string Overview, DateTimeOffset CreatedAt, IReadOnlyList<DigestItemDto> Items);
