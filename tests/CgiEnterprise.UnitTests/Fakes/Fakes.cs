using CgiEnterprise.Application.Auth;
using CgiEnterprise.Application.Health;

namespace CgiEnterprise.UnitTests.Fakes;

public sealed class FakeCurrentUser : ICurrentUser
{
    public bool IsAuthenticated { get; set; }

    public string? UserId { get; set; }

    public string? UserName { get; set; }

    public IReadOnlyList<string> Roles { get; set; } = [];
}

public sealed class FakeAuthGateway : IAuthGateway
{
    public SignInAttemptResult SignInResult { get; set; } = new(SignInStatus.InvalidCredentials);

    public string? LastUserName { get; private set; }

    public string? LastPassword { get; private set; }

    public int SignOutCalls { get; private set; }

    public string? FirstName { get; set; }

    public Task<SignInAttemptResult> PasswordSignInAsync(string userName, string password)
    {
        LastUserName = userName;
        LastPassword = password;
        return Task.FromResult(SignInResult);
    }

    public Task SignOutAsync()
    {
        SignOutCalls++;
        return Task.CompletedTask;
    }

    public Task<string?> FindFirstNameAsync(string userId) => Task.FromResult(FirstName);
}

public sealed class FakeDatabaseHealthChecker : IDatabaseHealthChecker
{
    public DatabaseHealthResult Result { get; set; } = new(true, "k2cosd");

    public CancellationToken LastCancellationToken { get; private set; }

    public Task<DatabaseHealthResult> CheckAsync(CancellationToken cancellationToken)
    {
        LastCancellationToken = cancellationToken;
        return Task.FromResult(Result);
    }
}
