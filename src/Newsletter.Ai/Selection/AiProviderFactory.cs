using Newsletter.Ai.Abstractions;
using Newsletter.Ai.Configuration;
using Newsletter.Ai.Throttling;
using Newsletter.Kernel.Results;

namespace Newsletter.Ai.Selection;

internal sealed class AiProviderFactory(IEnumerable<IAiProviderCreator> creators, TimeProvider time)
{
    private const int MaxInheritanceDepth = 8;

    private readonly Dictionary<string, IAiProviderCreator> _creators =
        creators.ToDictionary(creator => creator.Kind, StringComparer.OrdinalIgnoreCase);

    public Result<IAiProvider> Create(string profileName, AiOptions options)
    {
        var resolved = Resolve(profileName, options);
        if (resolved.IsFailure)
        {
            return resolved.Error;
        }

        var profile = resolved.Value;
        if (!_creators.TryGetValue(profile.Kind ?? string.Empty, out var creator))
        {
            var known = string.Join(", ", _creators.Keys);
            return Error.Failure("Ai.UnknownKind", $"AI profile '{profileName}' has kind '{profile.Kind}'. Known kinds: {known}.");
        }

        var provider = creator.Create(profileName, profile);
        return new ThrottledAiProvider(provider, profile.RequestsPerMinute ?? AiProfileOptions.DefaultRequestsPerMinute, time);
    }

    public static Result<string?> FallbackOf(string profileName, AiOptions options)
    {
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { profileName };
        var resolved = Resolve(profileName, options);
        var first = resolved.IsSuccess ? resolved.Value.FallbackTo : null;

        for (var next = first; !string.IsNullOrWhiteSpace(next); next = resolved.Value.FallbackTo)
        {
            if (!visited.Add(next))
            {
                return Error.Failure("Ai.BrokenProfile", $"The fallbacks of AI profile '{profileName}' loop back to '{next}'.");
            }

            resolved = Resolve(next, options);
            if (resolved.IsFailure)
            {
                return resolved.Error;
            }
        }

        return string.IsNullOrWhiteSpace(first) ? null : first;
    }

    private static Result<AiProfileOptions> Resolve(string profileName, AiOptions options)
    {
        if (!options.Profiles.TryGetValue(profileName, out var profile))
        {
            return Error.Failure("Ai.UnknownProfile", $"No AI profile named '{profileName}' exists under Ai:Profiles.");
        }

        for (var depth = 0; !string.IsNullOrWhiteSpace(profile.BasedOn); depth++)
        {
            if (depth == MaxInheritanceDepth || !options.Profiles.TryGetValue(profile.BasedOn, out var parent))
            {
                return Error.Failure("Ai.BrokenProfile", $"AI profile '{profileName}' is based on '{profile.BasedOn}', which is missing or circular.");
            }

            profile = profile.InheritFrom(parent);
        }

        return profile;
    }
}
