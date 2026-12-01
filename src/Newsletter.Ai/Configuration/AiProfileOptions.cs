namespace Newsletter.Ai.Configuration;

internal sealed class AiProfileOptions
{
    public const int DefaultRequestsPerMinute = 30;

    public string? BasedOn { get; set; }

    public string? Kind { get; set; }

    public string? Endpoint { get; set; }

    public string? ApiKey { get; set; }

    public string? Model { get; set; }

    public int? RequestsPerMinute { get; set; }

    public string? ReasoningEffort { get; set; }

    public string? FallbackTo { get; set; }

    public AiProfileOptions InheritFrom(AiProfileOptions parent) => new()
    {
        BasedOn = parent.BasedOn,
        Kind = string.IsNullOrWhiteSpace(Kind) ? parent.Kind : Kind,
        Endpoint = string.IsNullOrWhiteSpace(Endpoint) ? parent.Endpoint : Endpoint,
        ApiKey = string.IsNullOrWhiteSpace(ApiKey) ? parent.ApiKey : ApiKey,
        Model = string.IsNullOrWhiteSpace(Model) ? parent.Model : Model,
        RequestsPerMinute = RequestsPerMinute ?? parent.RequestsPerMinute,
        ReasoningEffort = string.IsNullOrWhiteSpace(ReasoningEffort) ? parent.ReasoningEffort : ReasoningEffort,
        FallbackTo = string.IsNullOrWhiteSpace(FallbackTo) ? parent.FallbackTo : FallbackTo,
    };
}
