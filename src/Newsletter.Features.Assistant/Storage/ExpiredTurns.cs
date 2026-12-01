using Newsletter.Features.Assistant.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Assistant.Storage;

internal sealed class ExpiredTurns : Specification<ConversationTurn>
{
    public ExpiredTurns(string conversationId, DateTimeOffset before)
    {
        Where(turn => turn.ConversationId == conversationId && turn.CreatedAt < before);
        ForUpdate();
    }
}
