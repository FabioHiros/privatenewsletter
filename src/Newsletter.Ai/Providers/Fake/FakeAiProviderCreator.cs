using Newsletter.Ai.Abstractions;
using Newsletter.Ai.Configuration;
using Newsletter.Ai.Selection;

namespace Newsletter.Ai.Providers.Fake;

internal sealed class FakeAiProviderCreator : IAiProviderCreator
{
    public string Kind => "Fake";

    public IAiProvider Create(string profileName, AiProfileOptions profile) => new FakeAiProvider(profileName);
}
