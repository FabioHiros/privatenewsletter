using Microsoft.EntityFrameworkCore;
using Newsletter.Kernel.Startup;

namespace Newsletter.Persistence;

internal sealed class MigrateDatabaseTask(NewsletterDbContext context) : IStartupTask
{
    public int Order => int.MinValue;

    public Task RunAsync(CancellationToken cancellationToken) => context.Database.MigrateAsync(cancellationToken);
}
