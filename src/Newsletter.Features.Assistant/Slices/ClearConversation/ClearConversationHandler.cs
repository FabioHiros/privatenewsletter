using Newsletter.Features.Assistant.Contracts;
using Newsletter.Features.Assistant.Domain;
using Newsletter.Features.Assistant.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Slices.ClearConversation;

internal sealed class ClearConversationHandler(IRepository<ConversationTurn> turns) : IHandler<ClearConversationCommand, Unit>
{
    public async Task<Result<Unit>> HandleAsync(ClearConversationCommand request, CancellationToken cancellationToken)
    {
        foreach (var turn in await turns.ListAsync(new TurnsOfConversation(request.ConversationId), cancellationToken))
        {
            turns.Remove(turn);
        }

        return Unit.Value;
    }
}
