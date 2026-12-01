using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Newsletter.Kernel.Events;

internal sealed partial class InProcessEventPublisher(IServiceProvider services, ILogger<InProcessEventPublisher> logger)
    : IEventPublisher
{
    public async Task PublishAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        var eventType = integrationEvent.GetType();
        var handlerType = typeof(IEventConsumer<>).MakeGenericType(eventType);
        var dispatch = typeof(InProcessEventPublisher)
            .GetMethod(nameof(DispatchAsync), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
            .MakeGenericMethod(eventType);

        foreach (var handler in services.GetServices(handlerType))
        {
            try
            {
                await (Task)dispatch.Invoke(null, [handler, integrationEvent, cancellationToken])!;
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                LogHandlerFailed(logger, exception, handler!.GetType().Name, eventType.Name);
            }
        }
    }

    private static Task DispatchAsync<TEvent>(IEventConsumer<TEvent> handler, TEvent integrationEvent, CancellationToken cancellationToken)
        where TEvent : IIntegrationEvent =>
        handler.HandleAsync(integrationEvent, cancellationToken);

    [LoggerMessage(Level = LogLevel.Error, Message = "{Handler} failed while handling {Event}")]
    private static partial void LogHandlerFailed(ILogger logger, Exception exception, string handler, string @event);
}
