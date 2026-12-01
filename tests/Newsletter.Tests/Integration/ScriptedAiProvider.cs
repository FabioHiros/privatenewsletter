using Newsletter.Ai.Abstractions;
using Newsletter.Kernel.Results;

namespace Newsletter.Tests.Integration;

internal sealed class ScriptedAiProvider : IAiProvider
{
    private readonly Queue<AiReply> _replies = new();

    public List<AiChat> Chats { get; } = [];

    public string Name => "scripted";

    public void Reply(string text) => _replies.Enqueue(new AiReply(text, [], Name, "script"));

    public void CallTool(string tool, string arguments) =>
        _replies.Enqueue(new AiReply(string.Empty, [new AiToolCall($"call-{_replies.Count}", tool, arguments)], Name, "script"));

    public Task<Result<AiCompletion>> CompleteAsync(AiRequest request, CancellationToken cancellationToken) =>
        Task.FromResult<Result<AiCompletion>>(new AiCompletion("A short summary.", Name, "script"));

    public Task<Result<AiReply>> ChatAsync(AiChat chat, CancellationToken cancellationToken)
    {
        Chats.Add(chat);
        var reply = _replies.Count > 0 ? _replies.Dequeue() : new AiReply("(end of script)", [], Name, "script");
        return Task.FromResult<Result<AiReply>>(reply);
    }
}
