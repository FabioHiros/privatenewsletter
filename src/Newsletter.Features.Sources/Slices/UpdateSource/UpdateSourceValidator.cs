using FluentValidation;
using Newsletter.Features.Sources.Domain;

namespace Newsletter.Features.Sources.Slices.UpdateSource;

internal sealed class UpdateSourceValidator : AbstractValidator<UpdateSourceCommand>
{
    public UpdateSourceValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.Name).ValidSourceName();
        RuleFor(command => command.FeedUrl).ValidFeedUrl();
    }
}
