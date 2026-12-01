namespace Newsletter.Ai.Configuration;

internal sealed class AiOptions
{
    public const string SectionName = "Ai";

    public string Provider { get; set; } = "fake";

    public Dictionary<string, string> Purposes { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, AiProfileOptions> Profiles { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public string ProfileFor(string? purpose) =>
        purpose is not null && Purposes.TryGetValue(purpose, out var profile) && !string.IsNullOrWhiteSpace(profile)
            ? profile
            : Provider;
}
