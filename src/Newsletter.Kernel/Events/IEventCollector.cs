namespace Newsletter.Kernel.Events;

public interface IEventCollector
{
    void Raise(IIntegrationEvent integrationEvent);

    IReadOnlyList<IIntegrationEvent> Drain();

    void Clear();
}
