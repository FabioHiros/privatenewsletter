namespace Newsletter.Kernel.Persistence;

public abstract class Entity
{
    public Guid Id { get; protected init; } = Guid.CreateVersion7();
}
