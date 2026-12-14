namespace CgiEnterprise.Application.Auth;

public sealed record SignInAttemptResult(
    SignInStatus Status,
    CurrentUserResult? User = null,
    int? RetryAfterSeconds = null
);