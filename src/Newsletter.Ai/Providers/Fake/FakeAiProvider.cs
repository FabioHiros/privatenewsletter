using Newsletter.Ai.Abstractions;
using Newsletter.Kernel.Results;

namespace Newsletter.Ai.Providers.Fake;

internal sealed class FakeAiProvider(string name) : IAiProvider
{
    private const int WordLimit = 40;

    public string Name => name;

    public Task<Result<AiCompletion>> CompleteAsync(AiRequest request, CancellationToken cancellationToken)
    {
        var lastSection = request.Input.LastIndexOf("## ", StringComparison.Ordinal);
        var body = lastSection < 0 ? request.Input : request.Input[lastSection..];
        var text = FirstWords(body, skip: lastSection < 0 ? 0 : 2);
        return Task.FromResult<Result<AiCompletion>>(new AiCompletion(text, name, "fake"));
    }

    public Task<Result<AiReply>> ChatAsync(AiChat chat, CancellationToken cancellationToken)
    {
        var question = chat.Messages.LastOrDefault(message => message.Role == AiRole.User)?.Text ?? string.Empty;
        var text = "(offline AI) You said: " + FirstWords(question, skip: 0);
        return Task.FromResult<Result<AiReply>>(new AiReply(text, [], name, "fake"));
    }

    private static string FirstWords(string text, int skip) =>
        string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Skip(skip).Take(WordLimit));
}
