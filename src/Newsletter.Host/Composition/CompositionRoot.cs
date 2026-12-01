using Newsletter.Ai;
using Newsletter.Kernel.Modules;
using Newsletter.Persistence;

namespace Newsletter.Host.Composition;

internal static class CompositionRoot
{
    public static IServiceCollection AddNewsletter(this IServiceCollection services, IConfiguration configuration)
    {
        var features = FeatureCatalog.Discover();

        services.AddKernel();
        services.AddAi();
        services.AddPersistence(PersistenceOptionsFor(configuration, features));

        foreach (var feature in features)
        {
            services.AddSlices(feature.GetType().Assembly);
            feature.AddServices(services, configuration);
        }

        services.AddHosting();
        services.AddRazorPages(options => options.RootDirectory = "/");
        services.AddHealthChecks();
        return services;
    }

    public static PersistenceOptions PersistenceOptionsFor(IConfiguration configuration, IEnumerable<IFeatureModule> features)
    {
        var options = new PersistenceOptions
        {
            Provider = configuration.GetValue("Database:Provider", DatabaseProvider.Sqlite),
            ConnectionString = configuration.GetConnectionString("Newsletter") ?? "Data Source=newsletter.db",
        };

        foreach (var feature in features)
        {
            options.ModelAssemblies.Add(feature.GetType().Assembly);
        }

        return options;
    }
}
