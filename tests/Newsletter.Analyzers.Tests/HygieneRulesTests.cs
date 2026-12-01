namespace Newsletter.Analyzers.Tests;

public sealed class HygieneRulesTests
{
    [Fact]
    public async Task Comments_of_every_kind_are_reported()
    {
        const string source = """
            namespace Sample;
            /// <summary>Docs.</summary>
            internal sealed class Sample
            {
                // line
                /* block */
                private readonly string _url = "https://example.com/path";
            }
            """;

        var diagnostics = await AnalyzerHarness.RunAsync(new NoCommentsAnalyzer(), source);

        Assert.Equal(["DUNE001", "DUNE001", "DUNE001"], diagnostics.Ids());
    }

    [Fact]
    public async Task Code_without_comments_is_clean()
    {
        const string source = """
            namespace Sample;
            internal sealed class Sample
            {
                private readonly string _url = "https://example.com/not-a-comment";
            }
            """;

        Assert.Empty(await AnalyzerHarness.RunAsync(new NoCommentsAnalyzer(), source));
    }

    [Fact]
    public async Task Pragma_disable_is_reported_but_restore_is_not()
    {
        const string source = """
            namespace Sample;
            #pragma warning disable CS0168
            internal sealed class Sample
            {
            }
            #pragma warning restore CS0168
            """;

        var diagnostics = await AnalyzerHarness.RunAsync(new NoPragmaSuppressionAnalyzer(), source);

        Assert.Equal(["DUNE002"], diagnostics.Ids());
    }

    [Fact]
    public async Task SuppressMessage_attributes_are_reported()
    {
        const string source = """
            using System.Diagnostics.CodeAnalysis;
            namespace Sample;
            [SuppressMessage("Design", "CA1000")]
            internal sealed class Sample
            {
            }
            """;

        var diagnostics = await AnalyzerHarness.RunAsync(new NoSuppressMessageAnalyzer(), source);

        Assert.Equal(["DUNE003"], diagnostics.Ids());
    }

    [Fact]
    public async Task Async_void_methods_are_reported()
    {
        const string source = """
            using System.Threading.Tasks;
            namespace Sample;
            internal sealed class Sample
            {
                public async void Fire() => await Task.Yield();

                public async Task FireAsync() => await Task.Yield();
            }
            """;

        var diagnostics = await AnalyzerHarness.RunAsync(new NoAsyncVoidAnalyzer(), source);

        Assert.Equal(["DUNE007"], diagnostics.Ids());
    }
}
