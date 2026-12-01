using Newsletter.Kernel.Events;

namespace Newsletter.Tests.Pipeline;

internal sealed class PingedConsumer(PipelineJournal journal) : IEventConsumer<PingedEvent>
{
    public Task HandleAsync(PingedEvent integrationEvent, CancellationToken cancellationToken)
    {
        journal.Record($"event:{integrationEvent.Message}");
        return Task.CompletedTask;
    }
}
