using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Newsletter.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FeatureIsolationAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(DuneDescriptors.FeatureIsolation);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            var assemblyName = start.Compilation.AssemblyName;
            var isFeature = DuneAssemblies.IsFeature(assemblyName);
            if (!isFeature && !DuneAssemblies.IsPlatform(assemblyName))
            {
                return;
            }

            var ownFeature = isFeature ? DuneAssemblies.FeatureOf(assemblyName) : null;
            start.RegisterSyntaxNodeAction(
                node => Analyze(node, assemblyName!, ownFeature),
                SyntaxKind.IdentifierName,
                SyntaxKind.GenericName);
        });
    }

    private static void Analyze(SyntaxNodeAnalysisContext context, string assemblyName, string? ownFeature)
    {
        if (IsPrefixOfLongerName(context.Node))
        {
            return;
        }

        var symbol = context.SemanticModel.GetSymbolInfo(context.Node, context.CancellationToken).Symbol;
        var qualifiedName = QualifiedNameOf(symbol);
        var targetFeature = DuneAssemblies.FeatureOf(qualifiedName);
        if (qualifiedName is null || targetFeature is null || targetFeature == ownFeature)
        {
            return;
        }

        if (ownFeature is not null && DuneAssemblies.IsContracts(qualifiedName, targetFeature))
        {
            return;
        }

        var allowed = ownFeature is null
            ? "an abstraction in " + assemblyName + " that the feature implements"
            : DuneAssemblies.FeaturePrefix + targetFeature + "." + DuneAssemblies.ContractsSegment;

        context.ReportDiagnostic(Diagnostic.Create(
            DuneDescriptors.FeatureIsolation,
            context.Node.GetLocation(),
            assemblyName,
            qualifiedName,
            allowed));
    }

    private static bool IsPrefixOfLongerName(SyntaxNode node)
    {
        var current = node;
        while (current.Parent is QualifiedNameSyntax qualified && qualified.Right == current)
        {
            current = qualified;
        }

        while (current.Parent is MemberAccessExpressionSyntax access && access.Name == current)
        {
            current = access;
        }

        return current.Parent switch
        {
            QualifiedNameSyntax qualified => qualified.Left == current,
            MemberAccessExpressionSyntax access => access.Expression == current,
            _ => false,
        };
    }

    private static string? QualifiedNameOf(ISymbol? symbol) => symbol switch
    {
        null => null,
        INamespaceSymbol ns => ns.ToDisplayString(),
        _ => symbol.ContainingNamespace?.ToDisplayString(),
    };
}
