using FluentValidation;
using Newsletter.Features.Telegram.Domain;

namespace Newsletter.Features.Telegram.Slices.UpdateSubscriber;

internal sealed class UpdateSubscriberValidator : AbstractValidator<UpdateSubscriberCommand>
{
    public UpdateSubscriberValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.Name).ValidSubscriberName();
    }
}
