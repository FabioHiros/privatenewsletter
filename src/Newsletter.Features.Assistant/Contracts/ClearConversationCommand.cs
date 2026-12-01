using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Contracts;

public sealed record ClearConversationCommand(string ConversationId) : ICommand<Unit>;
