using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Newsletter.Persistence;

namespace Newsletter.Host.Composition;

internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<NewsletterDbContext>
{
    public NewsletterDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder().AddCommandLine(args).Build();
        var persistence = CompositionRoot.PersistenceOptionsFor(configuration, FeatureCatalog.Discover());
        var builder = new DbContextOptionsBuilder<NewsletterDbContext>();
        PersistenceRegistration.Configure(builder, persistence);
        return new NewsletterDbContext(builder.Options, persistence);
    }
}
