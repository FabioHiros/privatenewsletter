using System.Reflection;
using ArchLoader = ArchUnitNET.Loader.ArchLoader;
using Architecture = ArchUnitNET.Domain.Architecture;
using Microsoft.Extensions.DependencyModel;
using Newsletter.Ai;
using Newsletter.Kernel.Messaging;
using Newsletter.Persistence;

namespace Newsletter.ArchitectureTests;

internal static class Solution
{
    public const string FeaturePrefix = "Newsletter.Features.";

    public static Assembly Kernel { get; } = typeof(IHandler<,>).Assembly;

    public static Assembly Ai { get; } = typeof(AiRegistration).Assembly;

    public static Assembly Persistence { get; } = typeof(NewsletterDbContext).Assembly;

    public static Assembly Host { get; } = Assembly.Load(new AssemblyName("Newsletter.Host"));

    public static IReadOnlyList<Assembly> Features { get; } = DependencyContext.Default!.RuntimeLibraries
        .Where(library => library.Name.StartsWith(FeaturePrefix, StringComparison.Ordinal))
        .Select(library => Assembly.Load(new AssemblyName(library.Name)))
        .ToList();

    public static IReadOnlyList<Assembly> All { get; } = [Kernel, Ai, Persistence, Host, .. Features];

    public static Architecture Architecture { get; } = new ArchLoader().LoadAssemblies([.. All]).Build();

    public static IEnumerable<Type> FeatureTypes => Features.SelectMany(assembly => assembly.GetTypes());

    public static IEnumerable<Type> NewsletterTypes => All.SelectMany(assembly => assembly.GetTypes())
        .Where(type => type.Namespace?.StartsWith("Newsletter.", StringComparison.Ordinal) == true);

    public static string FeatureNameOf(Assembly assembly) => assembly.GetName().Name![FeaturePrefix.Length..];

    public static Type? ClosedInterface(Type type, Type openInterface) =>
        type.GetInterfaces().FirstOrDefault(candidate => candidate.IsGenericType && candidate.GetGenericTypeDefinition() == openInterface);
}
