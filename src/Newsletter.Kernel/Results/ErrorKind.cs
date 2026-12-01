namespace Newsletter.Kernel.Results;

public enum ErrorKind
{
    Failure,
    Validation,
    NotFound,
    Conflict,
    Unavailable,
}
