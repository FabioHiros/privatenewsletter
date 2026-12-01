namespace Newsletter.Features.Telegram.Domain;

internal sealed record SubscriberDto(Guid Id, long ChatId, string Name, bool IsTrusted);
