using Newsletter.Kernel.Persistence;

namespace Newsletter.Persistence;

internal sealed class EfUnitOfWork(NewsletterDbContext context) : IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    public void DiscardChanges() => context.ChangeTracker.Clear();
}
