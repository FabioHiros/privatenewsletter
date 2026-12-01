using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Assistant.Contracts;

public sealed record AskAssistantCommand(string ConversationId, string Message, string? QuotedText) : ICommand<string>;
