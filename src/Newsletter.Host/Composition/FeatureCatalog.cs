using System.Reflection;
using Microsoft.Extensions.DependencyModel;
using Newsletter.Kernel.Modules;

namespace Newsletter.Host.Composition;

internal static class FeatureCatalog
{
    private const string FeaturePrefix = "Newsletter.Features.";

    public static IReadOnlyList<IFeatureModule> Discover() =>
        DependencyContext.Default!.RuntimeLibraries
            .Where(library => library.Name.StartsWith(FeaturePrefix, StringComparison.Ordinal))
            .Select(library => Assembly.Load(new AssemblyName(library.Name)))
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type is { IsClass: true, IsAbstract: false } && typeof(IFeatureModule).IsAssignableFrom(type))
            .Select(type => (IFeatureModule)Activator.CreateInstance(type)!)
            .ToList();
}
