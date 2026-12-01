using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Startup;

namespace Newsletter.Persistence;

public static class PersistenceRegistration
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, PersistenceOptions options)
    {
        if (ConnectionStringCheck.Problem(options) is { } problem)
        {
            throw new InvalidOperationException(problem);
        }

        services.AddSingleton(options);
        services.AddDbContext<NewsletterDbContext>(builder => Configure(builder, options));
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IStartupTask, MigrateDatabaseTask>();
        return services;
    }

    public static void Configure(DbContextOptionsBuilder builder, PersistenceOptions options)
    {
        var migrations = $"{typeof(NewsletterDbContext).Assembly.GetName().Name}.{options.Provider}";
        if (options.Provider == DatabaseProvider.Postgres)
        {
            builder.UseNpgsql(options.ConnectionString, postgres => postgres.MigrationsAssembly(migrations));
            return;
        }

        builder.UseSqlite(options.ConnectionString, sqlite => sqlite.MigrationsAssembly(migrations));
    }
}
