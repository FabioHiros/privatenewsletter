using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Newsletter.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FeaturePublicSurfaceAnalyzer : DiagnosticAnalyzer
{
    private const string PageModel = "Microsoft.AspNetCore.Mvc.RazorPages.PageModel";
    private const string FeatureModule = "Newsletter.Kernel.Modules.IFeatureModule";

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(DuneDescriptors.FeaturePublicSurface);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            var assemblyName = start.Compilation.AssemblyName;
            if (!DuneAssemblies.IsFeature(assemblyName))
            {
                return;
            }

            var feature = DuneAssemblies.FeatureOf(assemblyName)!;
            start.RegisterSymbolAction(symbol => Analyze(symbol, feature), SymbolKind.NamedType);
        });
    }

    private static void Analyze(SymbolAnalysisContext context, string feature)
    {
        var type = (INamedTypeSymbol)context.Symbol;
        if (type.ContainingType is not null || type.DeclaredAccessibility != Accessibility.Public)
        {
            return;
        }

        if (DuneAssemblies.IsContracts(type.ContainingNamespace.ToDisplayString(), feature)
            || type.Name.EndsWith("Form", StringComparison.Ordinal)
            || InheritsFrom(type, PageModel)
            || type.AllInterfaces.Any(i => i.ToDisplayString() == FeatureModule))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(DuneDescriptors.FeaturePublicSurface, type.Locations[0], type.Name));
    }

    private static bool InheritsFrom(INamedTypeSymbol type, string baseName)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.ToDisplayString() == baseName)
            {
                return true;
            }
        }

        return false;
    }
}
