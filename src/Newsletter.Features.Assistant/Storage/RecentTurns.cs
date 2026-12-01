using Newsletter.Features.Assistant.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Assistant.Storage;

internal sealed class RecentTurns : Specification<ConversationTurn>
{
    public RecentTurns(string conversationId, DateTimeOffset since, int limit)
    {
        Where(turn => turn.ConversationId == conversationId && turn.CreatedAt >= since);
        OrderByDescending(turn => turn.CreatedAt);
        Take(limit);
    }
}
