using Microsoft.CodeAnalysis;

namespace Newsletter.Analyzers;

internal static class DuneDescriptors
{
    private const string HelpLink = "AGENTS.md";

    public static readonly DiagnosticDescriptor NoComments = Create(
        "DUNE001",
        "Comments are not allowed",
        "Comments go stale and become excuses for workarounds. Express the intent with a better name, a smaller method, a type, or a test.",
        "Dune.Hygiene");

    public static readonly DiagnosticDescriptor NoPragmaSuppression = Create(
        "DUNE002",
        "Warnings may not be suppressed inline",
        "'#pragma warning disable' hides a rule locally. Fix the root cause, or propose a trellis exception in .editorconfig with its reason.",
        "Dune.Exceptions");

    public static readonly DiagnosticDescriptor NoSuppressMessage = Create(
        "DUNE003",
        "Warnings may not be suppressed with attributes",
        "'{0}' hides a rule locally. Fix the root cause, or propose a trellis exception in .editorconfig with its reason.",
        "Dune.Exceptions");

    public static readonly DiagnosticDescriptor OneTypePerFile = Create(
        "DUNE004",
        "One top-level type per file",
        "'{0}' is the second top-level type in this file. Move it to its own file named {0}.cs in the same slice folder.",
        "Dune.Layout");

    public static readonly DiagnosticDescriptor FileNameMatchesType = Create(
        "DUNE005",
        "File name must match the type it declares",
        "File '{0}' declares '{1}'. Rename the file to '{2}' so the type can be found by its name.",
        "Dune.Layout");

    public static readonly DiagnosticDescriptor FeatureIsolation = Create(
        "DUNE006",
        "Features may only use another feature's Contracts",
        "'{0}' reaches into '{1}'. Depend on '{2}' instead, or ask that feature to publish what you need in its Contracts namespace.",
        "Dune.Boundaries");

    public static readonly DiagnosticDescriptor NoAsyncVoid = Create(
        "DUNE007",
        "async void is not allowed",
        "'{0}' is async void, so its exceptions crash the process and cannot be awaited. Return Task instead.",
        "Dune.Footguns");

    public static readonly DiagnosticDescriptor FeaturePublicSurface = Create(
        "DUNE008",
        "Feature types are internal unless they are part of the public surface",
        "'{0}' is public. Make it internal, or move it to the feature's Contracts namespace if other features need it. Only Contracts, the feature module, page models and their *Form types may be public.",
        "Dune.Boundaries");

    public static readonly DiagnosticDescriptor HandlersReturnResults = Create(
        "DUNE009",
        "Handlers return results instead of throwing",
        "Handlers report expected failures as values. Return an Error (for example Error.NotFound or Error.Validation) instead of throwing.",
        "Dune.Footguns");

    private static DiagnosticDescriptor Create(string id, string title, string message, string category) =>
        new(id, title, message, category, DiagnosticSeverity.Error, isEnabledByDefault: true, helpLinkUri: HelpLink);
}
