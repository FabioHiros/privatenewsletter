using Newsletter.Features.Assistant.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Assistant.Storage;

internal sealed class TurnsOfConversation : Specification<ConversationTurn>
{
    public TurnsOfConversation(string conversationId)
    {
        Where(turn => turn.ConversationId == conversationId);
        ForUpdate();
    }
}
