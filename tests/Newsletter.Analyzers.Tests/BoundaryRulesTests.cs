namespace Newsletter.Analyzers.Tests;

public sealed class BoundaryRulesTests
{
    private static readonly SourceFile SourcesFeature = new("/repo/Sources.cs", """
        namespace Newsletter.Features.Sources.Domain
        {
            public sealed class Source
            {
            }
        }

        namespace Newsletter.Features.Sources.Contracts
        {
            public sealed record SourceDto(string Name);
        }
        """);

    [Fact]
    public async Task Reaching_into_another_features_internals_is_reported()
    {
        var consumer = new SourceFile("/repo/Consumer.cs", """
            namespace Newsletter.Features.Articles.Slices;
            internal sealed class Consumer
            {
                private readonly Newsletter.Features.Sources.Domain.Source? _source;
            }
            """);

        var diagnostics = await AnalyzerHarness.RunAsync(new FeatureIsolationAnalyzer(), "Newsletter.Features.Articles", SourcesFeature, consumer);

        var diagnostic = Assert.Single(diagnostics, d => d.Location.SourceTree?.FilePath == "/repo/Consumer.cs");
        Assert.Contains("Newsletter.Features.Sources.Contracts", diagnostic.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Using_another_features_contracts_is_allowed()
    {
        var consumer = new SourceFile("/repo/Consumer.cs", """
            using Newsletter.Features.Sources.Contracts;
            namespace Newsletter.Features.Articles.Slices;
            internal sealed class Consumer
            {
                private readonly SourceDto? _source;
            }
            """);

        var diagnostics = await AnalyzerHarness.RunAsync(new FeatureIsolationAnalyzer(), "Newsletter.Features.Articles", SourcesFeature, consumer);

        Assert.DoesNotContain(diagnostics, d => d.Location.SourceTree?.FilePath == "/repo/Consumer.cs");
    }

    [Fact]
    public async Task Platform_assemblies_may_not_reference_features_at_all()
    {
        var kernel = new SourceFile("/repo/Kernel.cs", """
            namespace Newsletter.Kernel;
            internal sealed class Leak
            {
                private readonly Newsletter.Features.Sources.Contracts.SourceDto? _dto;
            }
            """);

        var diagnostics = await AnalyzerHarness.RunAsync(new FeatureIsolationAnalyzer(), "Newsletter.Kernel", SourcesFeature, kernel);

        Assert.Contains(diagnostics, d => d.Id == "DUNE006" && d.Location.SourceTree?.FilePath == "/repo/Kernel.cs");
    }

    [Theory]
    [InlineData("namespace Newsletter.Features.Sample.Slices; public sealed class Leaky { }", true)]
    [InlineData("namespace Newsletter.Features.Sample.Slices; internal sealed class Hidden { }", false)]
    [InlineData("namespace Newsletter.Features.Sample.Contracts; public sealed record SampleDto;", false)]
    [InlineData("namespace Newsletter.Features.Sample.Slices; public sealed class CreateSampleForm { }", false)]
    public async Task Only_the_public_surface_may_be_public(string source, bool reported)
    {
        var diagnostics = await AnalyzerHarness.RunAsync(new FeaturePublicSurfaceAnalyzer(), source);

        Assert.Equal(reported ? ["DUNE008"] : [], diagnostics.Ids());
    }

    [Fact]
    public async Task Handlers_may_not_throw()
    {
        const string source = """
            using System;
            using System.Threading.Tasks;
            namespace Newsletter.Kernel.Messaging
            {
                public interface IHandler<in TRequest, TResult>
                {
                    Task<TResult> HandleAsync(TRequest request);
                }
            }

            namespace Newsletter.Features.Sample.Slices
            {
                internal sealed class ThrowingHandler : Newsletter.Kernel.Messaging.IHandler<string, int>
                {
                    public Task<int> HandleAsync(string request) => throw new InvalidOperationException(request);
                }

                internal sealed class Helper
                {
                    public static int Fail() => throw new InvalidOperationException();
                }
            }
            """;

        var diagnostics = await AnalyzerHarness.RunAsync(new HandlersReturnResultsAnalyzer(), source);

        Assert.Equal(["DUNE009"], diagnostics.Ids());
    }
}
