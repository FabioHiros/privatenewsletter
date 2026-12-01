using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Newsletter.Analyzers;

internal static class TopLevelTypes
{
    public static IEnumerable<DeclaredType> In(SyntaxNode root) =>
        root.DescendantNodes(node => node is CompilationUnitSyntax or BaseNamespaceDeclarationSyntax)
            .Select(Describe)
            .Where(type => type is not null)
            .Select(type => type!.Value);

    private static DeclaredType? Describe(SyntaxNode node) => node switch
    {
        BaseTypeDeclarationSyntax type => new DeclaredType(type.Identifier.ValueText, type.Identifier.GetLocation()),
        DelegateDeclarationSyntax @delegate => new DeclaredType(@delegate.Identifier.ValueText, @delegate.Identifier.GetLocation()),
        _ => null,
    };
}
