using Newsletter.Kernel.Results;

namespace Newsletter.Features.Sources.Storage;

internal static class SourceErrors
{
    public static Error DuplicateFeed(string feedUrl) =>
        Error.Conflict("Source.DuplicateFeed", $"A source with feed '{feedUrl}' already exists.");
}
