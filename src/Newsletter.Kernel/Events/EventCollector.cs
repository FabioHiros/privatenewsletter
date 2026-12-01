namespace Newsletter.Kernel.Events;

internal sealed class EventCollector : IEventCollector
{
    private readonly List<IIntegrationEvent> _pending = [];

    public void Raise(IIntegrationEvent integrationEvent) => _pending.Add(integrationEvent);

    public IReadOnlyList<IIntegrationEvent> Drain()
    {
        var drained = _pending.ToList();
        _pending.Clear();
        return drained;
    }

    public void Clear() => _pending.Clear();
}
