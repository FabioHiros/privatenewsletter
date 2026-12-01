using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Newsletter.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FileNameMatchesTypeAnalyzer : DiagnosticAnalyzer
{
    private const string PageModelSuffix = ".cshtml.cs";

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(DuneDescriptors.FileNameMatchesType);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxTreeAction(Analyze);
    }

    private static void Analyze(SyntaxTreeAnalysisContext context)
    {
        if (string.IsNullOrEmpty(context.Tree.FilePath))
        {
            return;
        }

        var root = context.Tree.GetRoot(context.CancellationToken);
        var types = TopLevelTypes.In(root).ToList();
        if (types.Count == 0)
        {
            return;
        }

        var first = types[0];
        var fileName = Path.GetFileName(context.Tree.FilePath);
        if (!Matches(fileName, first.Name))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DuneDescriptors.FileNameMatchesType,
                first.Location,
                fileName,
                first.Name,
                ExpectedFileName(fileName, first.Name)));
        }
    }

    private static bool Matches(string fileName, string typeName)
    {
        if (fileName.EndsWith(PageModelSuffix, StringComparison.Ordinal))
        {
            return fileName.Substring(0, fileName.Length - PageModelSuffix.Length) + "Model" == typeName;
        }

        var stem = Path.GetFileNameWithoutExtension(fileName);
        return stem == typeName || stem.StartsWith(typeName + ".", StringComparison.Ordinal);
    }

    private static string ExpectedFileName(string fileName, string typeName)
    {
        if (fileName.EndsWith(PageModelSuffix, StringComparison.Ordinal) && typeName.EndsWith("Model", StringComparison.Ordinal))
        {
            return typeName.Substring(0, typeName.Length - "Model".Length) + PageModelSuffix;
        }

        return typeName + ".cs";
    }
}
