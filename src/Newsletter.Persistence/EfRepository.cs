using Microsoft.EntityFrameworkCore;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Persistence;

internal sealed class EfRepository<T>(NewsletterDbContext context) : IRepository<T>
    where T : Entity
{
    private DbSet<T> Set => context.Set<T>();

    public async Task<T?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await Set.FindAsync([id], cancellationToken);

    public Task<T?> FirstOrDefaultAsync(Specification<T> specification, CancellationToken cancellationToken) =>
        Set.Apply(specification).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<T>> ListAsync(Specification<T> specification, CancellationToken cancellationToken) =>
        await Set.Apply(specification).ToListAsync(cancellationToken);

    public Task<bool> AnyAsync(Specification<T> specification, CancellationToken cancellationToken) =>
        Set.Apply(specification).AnyAsync(cancellationToken);

    public void Add(T entity) => Set.Add(entity);

    public void Remove(T entity) => Set.Remove(entity);
}
