using Newsletter.Features.Editions.Contracts;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Editions.Slices.RunEdition;

internal sealed record RunEditionCommand : ICommand<EditionReportDto>;
