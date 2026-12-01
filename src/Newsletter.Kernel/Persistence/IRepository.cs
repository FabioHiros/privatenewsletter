namespace Newsletter.Kernel.Persistence;

public interface IRepository<T>
    where T : Entity
{
    Task<T?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<T?> FirstOrDefaultAsync(Specification<T> specification, CancellationToken cancellationToken);

    Task<IReadOnlyList<T>> ListAsync(Specification<T> specification, CancellationToken cancellationToken);

    Task<bool> AnyAsync(Specification<T> specification, CancellationToken cancellationToken);

    void Add(T entity);

    void Remove(T entity);
}
