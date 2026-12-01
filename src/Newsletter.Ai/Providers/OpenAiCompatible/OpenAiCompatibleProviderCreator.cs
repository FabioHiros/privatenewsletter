using System.ClientModel;
using System.ClientModel.Primitives;
using Newsletter.Ai.Abstractions;
using Newsletter.Ai.Configuration;
using Newsletter.Ai.Selection;
using OpenAI;
using OpenAI.Chat;

namespace Newsletter.Ai.Providers.OpenAiCompatible;

internal sealed class OpenAiCompatibleProviderCreator(IHttpClientFactory httpClients) : IAiProviderCreator
{
    public const string HttpClientName = "ai";

    public string Kind => "OpenAiCompatible";

    public IAiProvider Create(string profileName, AiProfileOptions profile)
    {
        var options = new OpenAIClientOptions
        {
            Endpoint = new Uri(profile.Endpoint ?? "https://api.openai.com/v1"),
            Transport = new HttpClientPipelineTransport(httpClients.CreateClient(HttpClientName)),
            NetworkTimeout = TimeSpan.FromMinutes(2),
        };

        var apiKey = string.IsNullOrWhiteSpace(profile.ApiKey) ? "not-required" : profile.ApiKey;
        var model = profile.Model ?? string.Empty;
        var client = new ChatClient(model, new ApiKeyCredential(apiKey), options);
        return new OpenAiCompatibleProvider(profileName, model, profile.ReasoningEffort, client);
    }
}
