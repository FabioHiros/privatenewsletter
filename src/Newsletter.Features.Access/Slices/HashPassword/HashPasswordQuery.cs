using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Access.Slices.HashPassword;

internal sealed record HashPasswordQuery(string Password, bool CallerIsSignedIn) : IQuery<string>;
