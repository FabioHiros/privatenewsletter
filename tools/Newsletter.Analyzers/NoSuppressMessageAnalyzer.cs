using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Newsletter.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NoSuppressMessageAnalyzer : DiagnosticAnalyzer
{
    private static readonly ImmutableHashSet<string> SuppressionAttributes = ImmutableHashSet.Create(
        "System.Diagnostics.CodeAnalysis.SuppressMessageAttribute",
        "System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessageAttribute");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(DuneDescriptors.NoSuppressMessage);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.Attribute);
    }

    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var attribute = (AttributeSyntax)context.Node;
        var type = context.SemanticModel.GetTypeInfo(attribute, context.CancellationToken).Type;
        if (type is not null && SuppressionAttributes.Contains(type.ToDisplayString()))
        {
            context.ReportDiagnostic(Diagnostic.Create(DuneDescriptors.NoSuppressMessage, attribute.GetLocation(), type.Name));
        }
    }
}
