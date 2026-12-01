using Microsoft.Extensions.Logging;
using Newsletter.Features.Digests.Contracts;
using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Formatting;
using Newsletter.Features.Telegram.Gateway;
using Newsletter.Features.Telegram.Storage;
using Newsletter.Kernel.Events;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Telegram.Delivery;

internal sealed partial class DeliverDigestConsumer(
    ISender sender,
    IRepository<Subscriber> subscribers,
    ITelegramGateway gateway,
    ILogger<DeliverDigestConsumer> logger)
    : IEventConsumer<DigestPublishedEvent>
{
    public async Task HandleAsync(DigestPublishedEvent integrationEvent, CancellationToken cancellationToken)
    {
        if (!gateway.IsEnabled)
        {
            return;
        }

        var digest = await sender.SendAsync(new GetDigestQuery(integrationEvent.DigestId), cancellationToken);
        if (digest.IsFailure)
        {
            LogDigestMissing(logger, integrationEvent.DigestId, digest.Error.Message);
            return;
        }

        var html = DigestHtml.Format(digest.Value);
        foreach (var subscriber in await subscribers.ListAsync(new SubscribersByName(), cancellationToken))
        {
            await gateway.SendAsync(subscriber.ChatId, html, cancellationToken);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Digest {DigestId} could not be delivered: {Reason}")]
    private static partial void LogDigestMissing(ILogger logger, Guid digestId, string reason);
}
