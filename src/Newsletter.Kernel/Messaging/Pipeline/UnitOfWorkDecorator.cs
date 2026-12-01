using Newsletter.Kernel.Events;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Kernel.Messaging.Pipeline;

internal sealed class UnitOfWorkDecorator<TRequest, TResult>(
    IHandler<TRequest, TResult> inner,
    IUnitOfWork unitOfWork,
    IEventCollector events,
    IEventPublisher publisher)
    : IHandler<TRequest, TResult>
    where TRequest : IRequest<TResult>
{
    public async Task<Result<TResult>> HandleAsync(TRequest request, CancellationToken cancellationToken)
    {
        var result = await inner.HandleAsync(request, cancellationToken);
        if (result.IsFailure)
        {
            unitOfWork.DiscardChanges();
            events.Clear();
            return result;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        foreach (var raised in events.Drain())
        {
            await publisher.PublishAsync(raised, cancellationToken);
        }

        return result;
    }
}
