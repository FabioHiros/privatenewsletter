using System.Security.Claims;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Access.Slices.SignIn;

internal sealed record VerifyCredentialsQuery(string Name, string Password) : IQuery<ClaimsPrincipal>;
