namespace Newsletter.Analyzers;

internal static class DuneAssemblies
{
    public const string FeaturePrefix = "Newsletter.Features.";
    public const string ContractsSegment = "Contracts";

    public static bool IsFeature(string? assemblyName) =>
        assemblyName is not null && assemblyName.StartsWith(FeaturePrefix, System.StringComparison.Ordinal);

    public static bool IsPlatform(string? assemblyName) =>
        assemblyName is "Newsletter.Kernel" or "Newsletter.Ai" or "Newsletter.Persistence";

    public static string? FeatureOf(string? qualifiedName)
    {
        if (qualifiedName is null || !qualifiedName.StartsWith(FeaturePrefix, System.StringComparison.Ordinal))
        {
            return null;
        }

        var rest = qualifiedName.Substring(FeaturePrefix.Length);
        var dot = rest.IndexOf('.');
        return dot < 0 ? rest : rest.Substring(0, dot);
    }

    public static bool IsContracts(string qualifiedName, string feature)
    {
        var contracts = FeaturePrefix + feature + "." + ContractsSegment;
        return qualifiedName == contracts || qualifiedName.StartsWith(contracts + ".", System.StringComparison.Ordinal);
    }
}
