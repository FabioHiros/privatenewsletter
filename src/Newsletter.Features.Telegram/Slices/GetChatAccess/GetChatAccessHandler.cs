using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Telegram.Slices.GetChatAccess;

internal sealed class GetChatAccessHandler(IRepository<Subscriber> subscribers) : IHandler<GetChatAccessQuery, ChatAccess>
{
    public async Task<Result<ChatAccess>> HandleAsync(GetChatAccessQuery request, CancellationToken cancellationToken)
    {
        var subscriber = await subscribers.FirstOrDefaultAsync(new SubscriberWithChat(request.ChatId), cancellationToken);
        return subscriber?.Access ?? ChatAccess.Stranger;
    }
}
