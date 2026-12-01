using Newsletter.Features.Telegram.Domain;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Slices.GetChatAccess;

internal sealed record GetChatAccessQuery(long ChatId) : IQuery<ChatAccess>;
