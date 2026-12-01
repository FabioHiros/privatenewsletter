using FluentValidation;

namespace Newsletter.Tests.Pipeline;

internal sealed class PingValidator : AbstractValidator<PingCommand>
{
    public PingValidator() => RuleFor(command => command.Message).NotEmpty();
}
