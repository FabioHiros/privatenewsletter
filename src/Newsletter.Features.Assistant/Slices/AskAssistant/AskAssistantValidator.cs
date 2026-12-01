using FluentValidation;
using Newsletter.Features.Assistant.Contracts;
using Newsletter.Features.Assistant.Domain;

namespace Newsletter.Features.Assistant.Slices.AskAssistant;

internal sealed class AskAssistantValidator : AbstractValidator<AskAssistantCommand>
{
    public const int MessageMaxLength = 4000;

    public AskAssistantValidator()
    {
        RuleFor(command => command.ConversationId).NotEmpty().MaximumLength(ConversationTurn.ConversationIdMaxLength);
        RuleFor(command => command.Message).NotEmpty().MaximumLength(MessageMaxLength);
    }
}
