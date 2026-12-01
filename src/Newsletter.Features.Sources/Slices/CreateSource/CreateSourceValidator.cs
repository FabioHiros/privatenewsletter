using FluentValidation;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Features.Sources.Domain;

namespace Newsletter.Features.Sources.Slices.CreateSource;

internal sealed class CreateSourceValidator : AbstractValidator<CreateSourceCommand>
{
    public CreateSourceValidator()
    {
        RuleFor(command => command.Name).ValidSourceName();
        RuleFor(command => command.FeedUrl).ValidFeedUrl();
    }
}
