using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace Newsletter.ArchitectureTests;

public sealed class DependencyRulesTests
{
    public static TheoryData<string> FeatureNames { get; } = [.. Solution.Features.Select(Solution.FeatureNameOf)];

    [Fact]
    public void Kernel_depends_on_no_other_newsletter_assembly() =>
        Types().That().ResideInAssembly(Solution.Kernel)
            .Should().NotDependOnAny(Types().That().ResideInNamespaceMatching(@"^Newsletter\.(Ai|Persistence|Features|Host)(\..*)?$"))
            .Because("the kernel is the stable core every feature builds on")
            .Check(Solution.Architecture);

    [Fact]
    public void Platform_assemblies_never_depend_on_features() =>
        Types().That().ResideInAssembly(Solution.Ai).Or().ResideInAssembly(Solution.Persistence)
            .Should().NotDependOnAny(Types().That().ResideInNamespaceMatching(@"^Newsletter\.(Features|Host)(\..*)?$"))
            .Because("features plug into the platform, never the other way around")
            .Check(Solution.Architecture);

    [Fact]
    public void Features_never_depend_on_persistence_or_the_host() =>
        Types().That().ResideInNamespaceMatching(@"^Newsletter\.Features\..*$")
            .Should().NotDependOnAny(Types().That().ResideInNamespaceMatching(@"^Newsletter\.(Persistence|Host)(\..*)?$"))
            .Because("features reach storage only through IRepository<T> and specifications")
            .Check(Solution.Architecture);

    [Theory]
    [MemberData(nameof(FeatureNames))]
    public void Features_only_use_the_contracts_of_other_features(string feature) =>
        Types().That().ResideInNamespaceMatching($@"^Newsletter\.Features\.{feature}(\..*)?$")
            .Should().NotDependOnAny(Types().That().ResideInNamespaceMatching(
                $@"^Newsletter\.Features\.(?!{feature}(\.|$))[^.]+(\.(?!Contracts(\.|$)).*)?$"))
            .Because("a feature's internals belong to that feature; collaboration goes through Contracts")
            .Check(Solution.Architecture);

    [Fact]
    public void Namespace_matching_sees_real_cross_feature_contract_usage() =>
        Types().That().HaveFullName("Newsletter.Features.Articles.Slices.FetchArticles.FetchArticlesHandler")
            .Should().DependOnAny(Types().That().ResideInNamespaceMatching(@"^Newsletter\.Features\.Sources\.Contracts$"))
            .Because("this positive control proves the boundary rules above are not vacuously true")
            .Check(Solution.Architecture);
}
