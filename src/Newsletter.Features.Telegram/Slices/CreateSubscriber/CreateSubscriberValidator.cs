using FluentValidation;
using Newsletter.Features.Telegram.Domain;

namespace Newsletter.Features.Telegram.Slices.CreateSubscriber;

internal sealed class CreateSubscriberValidator : AbstractValidator<CreateSubscriberCommand>
{
    public CreateSubscriberValidator()
    {
        RuleFor(command => command.ChatId).NotEqual(0).WithMessage("Chat id is required. Send /start to the bot to see yours.");
        RuleFor(command => command.Name).ValidSubscriberName();
    }
}
