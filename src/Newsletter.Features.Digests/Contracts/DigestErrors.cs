using Newsletter.Kernel.Results;

namespace Newsletter.Features.Digests.Contracts;

public static class DigestErrors
{
    public const string NothingNewCode = "Digest.NothingNew";

    public static Error NothingNew(DateTimeOffset since) =>
        Error.Conflict(NothingNewCode, $"No new summaries since {since:u}.");

    public static Error NoneYet() =>
        Error.NotFound("Digest.NoneYet", "No digest has been published yet.");
}
