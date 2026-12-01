using System.Collections;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newsletter.Ai.Abstractions;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Modules;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Web;

namespace Newsletter.ArchitectureTests;

public sealed class ConventionTests
{
    private static readonly string[] PublicPages = ["GetDigestModel", "ListDigestsModel", "SignInModel", "HashPasswordModel"];
    private static readonly string[] ContractSuffixes = ["Command", "Query", "Dto", "Event"];
    private static readonly string[] JunkDrawers = ["Common", "Shared", "Helper", "Helpers", "Util", "Utils", "Utilities", "Misc", "Manager", "Managers"];

    private static IEnumerable<Type> Handlers => Solution.FeatureTypes
        .Where(type => type is { IsClass: true, IsAbstract: false } && Solution.ClosedInterface(type, typeof(IHandler<,>)) is not null);

    private static IEnumerable<Type> Requests => Solution.FeatureTypes
        .Where(type => type is { IsClass: true, IsAbstract: false } && Solution.ClosedInterface(type, typeof(IRequest<>)) is not null);

    [Fact]
    public void Handlers_are_internal_sealed_and_live_in_a_slice()
    {
        var offenders = Handlers
            .Where(type => type.IsPublic || !type.IsSealed || type.Namespace?.Contains(".Slices.", StringComparison.Ordinal) != true)
            .Select(type => type.FullName);

        Assert.Empty(offenders);
    }

    [Fact]
    public void Every_request_has_exactly_one_handler()
    {
        var handled = Handlers
            .Select(handler => Solution.ClosedInterface(handler, typeof(IHandler<,>))!.GetGenericArguments()[0])
            .GroupBy(request => request)
            .ToDictionary(group => group.Key, group => group.Count());

        var offenders = Requests
            .Where(request => handled.GetValueOrDefault(request) != 1)
            .Select(request => $"{request.FullName} has {handled.GetValueOrDefault(request)} handlers");

        Assert.Empty(offenders);
    }

    [Fact]
    public void Requests_are_records_named_after_their_intent()
    {
        var offenders = Requests.Where(request =>
        {
            var isRecord = request.GetMethod("<Clone>$") is not null;
            var isCommand = Solution.ClosedInterface(request, typeof(ICommand<>)) is not null;
            var suffix = isCommand ? "Command" : "Query";
            return !isRecord || !request.Name.EndsWith(suffix, StringComparison.Ordinal);
        }).Select(request => request.FullName);

        Assert.Empty(offenders);
    }

    [Fact]
    public void Handlers_are_named_after_the_request_they_handle()
    {
        var offenders = Handlers.Where(handler =>
        {
            var request = Solution.ClosedInterface(handler, typeof(IHandler<,>))!.GetGenericArguments()[0].Name;
            var stem = request.EndsWith("Command", StringComparison.Ordinal) ? request[..^"Command".Length] : request[..^"Query".Length];
            return handler.Name != stem + "Handler";
        }).Select(handler => handler.FullName);

        Assert.Empty(offenders);
    }

    [Fact]
    public void There_are_no_junk_drawer_namespaces()
    {
        var offenders = Solution.NewsletterTypes
            .Select(type => type.Namespace!)
            .Distinct()
            .Where(ns => ns.Split('.').Intersect(JunkDrawers, StringComparer.OrdinalIgnoreCase).Any());

        Assert.Empty(offenders);
    }

    [Fact]
    public void Entities_are_internal_sealed_and_only_change_through_their_own_methods()
    {
        var offenders = Solution.FeatureTypes
            .Where(type => type.IsSubclassOf(typeof(Entity)))
            .Where(type => type.IsPublic || !type.IsSealed || type.GetProperties().Any(property => property.SetMethod?.IsPublic == true))
            .Select(type => type.FullName);

        Assert.Empty(offenders);
    }

    [Fact]
    public void Page_models_derive_from_the_feature_page_model()
    {
        var offenders = Solution.FeatureTypes
            .Where(type => type.IsSubclassOf(typeof(PageModel)) && !type.IsSubclassOf(typeof(FeaturePageModel)))
            .Select(type => type.FullName);

        Assert.Empty(offenders);
    }

    [Fact]
    public void Each_feature_has_exactly_one_module()
    {
        var offenders = Solution.Features
            .Where(assembly => assembly.GetTypes().Count(type => typeof(IFeatureModule).IsAssignableFrom(type)) != 1)
            .Select(assembly => assembly.GetName().Name);

        Assert.Empty(offenders);
    }

    [Fact]
    public void Contracts_are_immutable_records_or_static_catalogs()
    {
        var offenders = Solution.FeatureTypes
            .Where(type => type.IsPublic && type.Namespace?.EndsWith(".Contracts", StringComparison.Ordinal) == true)
            .Where(type => type.GetMethod("<Clone>$") is null && !(type.IsAbstract && type.IsSealed) && !type.IsEnum)
            .Select(type => type.FullName);

        Assert.Empty(offenders);
    }

    [Fact]
    public void Contract_records_say_what_they_are()
    {
        var offenders = Solution.FeatureTypes
            .Where(type => type.IsPublic && type.Namespace?.EndsWith(".Contracts", StringComparison.Ordinal) == true)
            .Where(type => type.GetMethod("<Clone>$") is not null)
            .Where(type => !ContractSuffixes.Any(suffix => type.Name.EndsWith(suffix, StringComparison.Ordinal)))
            .Select(type => type.FullName);

        Assert.Empty(offenders);
    }

    [Fact]
    public void Only_the_listed_pages_are_open_without_signing_in()
    {
        var anonymous = Solution.FeatureTypes
            .Where(type => type.IsSubclassOf(typeof(PageModel)) && type.IsDefined(typeof(AllowAnonymousAttribute), inherit: true))
            .Select(type => type.Name)
            .Order(StringComparer.Ordinal);

        Assert.Equal(PublicPages.Order(StringComparer.Ordinal), anonymous);
    }

    [Fact]
    public void Options_classes_start_with_empty_collections()
    {
        var offenders = Solution.NewsletterTypes
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.Name.EndsWith("Options", StringComparison.Ordinal))
            .Where(type => type.GetConstructor(Type.EmptyTypes) is not null)
            .SelectMany(type =>
            {
                var instance = Activator.CreateInstance(type)!;
                return type.GetProperties()
                    .Where(property => property.PropertyType != typeof(string) && typeof(ICollection).IsAssignableFrom(property.PropertyType))
                    .Where(property => property.GetValue(instance) is ICollection { Count: > 0 })
                    .Select(property => $"{type.Name}.{property.Name}");
            });

        Assert.Empty(offenders);
    }

    [Fact]
    public void Ai_strategies_are_hidden_behind_the_abstraction()
    {
        var offenders = Solution.Ai.GetTypes()
            .Where(type => typeof(IAiProvider).IsAssignableFrom(type) && type is { IsInterface: false } && type.IsPublic)
            .Select(type => type.FullName);

        Assert.Empty(offenders);
    }
}
