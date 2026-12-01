using FluentValidation;

namespace Newsletter.Features.Digests.Slices.ListDigests;

internal sealed class ListDigestsValidator : AbstractValidator<ListDigestsQuery>
{
    public ListDigestsValidator() => RuleFor(query => query.Count).InclusiveBetween(1, 200);
}
