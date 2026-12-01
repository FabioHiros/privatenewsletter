namespace Newsletter.Analyzers.Tests;

public sealed class LayoutRulesTests
{
    [Fact]
    public async Task A_second_top_level_type_is_reported()
    {
        const string source = """
            namespace Sample;
            internal sealed class First
            {
            }
            internal sealed record Second;
            """;

        var diagnostics = await AnalyzerHarness.RunAsync(new OneTypePerFileAnalyzer(), source);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Contains("Second", diagnostic.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Nested_types_do_not_count_as_top_level()
    {
        const string source = """
            namespace Sample;
            internal sealed class Outer
            {
                private sealed class Inner
                {
                }
            }
            """;

        Assert.Empty(await AnalyzerHarness.RunAsync(new OneTypePerFileAnalyzer(), source));
    }

    [Theory]
    [InlineData("Widget.cs", "Widget", false)]
    [InlineData("Widget.Logging.cs", "Widget", false)]
    [InlineData("CreateWidget.cshtml.cs", "CreateWidgetModel", false)]
    [InlineData("Gadget.cs", "Widget", true)]
    [InlineData("CreateWidget.cshtml.cs", "CreateWidget", true)]
    public async Task File_names_must_match_the_declared_type(string fileName, string typeName, bool reported)
    {
        var source = $"namespace Sample;\ninternal sealed partial class {typeName}\n{{\n}}\n";

        var diagnostics = await AnalyzerHarness.RunAsync(
            new FileNameMatchesTypeAnalyzer(),
            "Newsletter.Features.Sample",
            new SourceFile($"/repo/{fileName}", source));

        Assert.Equal(reported ? ["DUNE005"] : [], diagnostics.Ids());
    }
}
