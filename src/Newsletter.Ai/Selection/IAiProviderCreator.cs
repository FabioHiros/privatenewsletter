using Newsletter.Ai.Abstractions;
using Newsletter.Ai.Configuration;

namespace Newsletter.Ai.Selection;

internal interface IAiProviderCreator
{
    string Kind { get; }

    IAiProvider Create(string profileName, AiProfileOptions profile);
}
