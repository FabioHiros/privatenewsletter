using Newsletter.Features.Telegram.Domain;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Telegram.Slices.GetSubscriber;

internal sealed class GetSubscriberHandler(IRepository<Subscriber> subscribers) : IHandler<GetSubscriberQuery, SubscriberDto>
{
    public async Task<Result<SubscriberDto>> HandleAsync(GetSubscriberQuery request, CancellationToken cancellationToken)
    {
        var subscriber = await subscribers.FindAsync(request.Id, cancellationToken);
        return subscriber is null ? Error.NotFound<Subscriber>(request.Id) : subscriber.ToDto();
    }
}
