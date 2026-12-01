using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Assistant.Domain;

internal sealed class ConversationTurn : Entity
{
    public const int ConversationIdMaxLength = 100;

    private ConversationTurn()
    {
    }

    public string ConversationId { get; private init; } = string.Empty;

    public string Question { get; private init; } = string.Empty;

    public string Answer { get; private init; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private init; }

    public static ConversationTurn Create(string conversationId, string question, string answer, DateTimeOffset now) => new()
    {
        ConversationId = conversationId,
        Question = question,
        Answer = answer,
        CreatedAt = now,
    };
}
