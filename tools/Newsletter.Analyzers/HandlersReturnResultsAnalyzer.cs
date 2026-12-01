using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Newsletter.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class HandlersReturnResultsAnalyzer : DiagnosticAnalyzer
{
    private static readonly ImmutableHashSet<string> HandlerInterfaces = ImmutableHashSet.Create(
        "Newsletter.Kernel.Messaging.IHandler",
        "Newsletter.Kernel.Events.IEventConsumer");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(DuneDescriptors.HandlersReturnResults);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.ThrowStatement, SyntaxKind.ThrowExpression);
    }

    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var declaration = context.Node.FirstAncestorOrSelf<TypeDeclarationSyntax>();
        if (declaration is null)
        {
            return;
        }

        var type = context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken);
        if (type is not null && type.AllInterfaces.Any(IsHandlerInterface))
        {
            context.ReportDiagnostic(Diagnostic.Create(DuneDescriptors.HandlersReturnResults, context.Node.GetLocation()));
        }
    }

    private static bool IsHandlerInterface(INamedTypeSymbol type) =>
        HandlerInterfaces.Contains(type.ContainingNamespace.ToDisplayString() + "." + type.Name);
}
