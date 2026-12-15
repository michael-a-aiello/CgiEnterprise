using CgiEnterprise.Application.Auth;
using CgiEnterprise.UnitTests.Fakes;

namespace CgiEnterprise.UnitTests.Application.Auth;

public class AuthUseCaseTests
{
    [Fact]
    public async Task SignIn_ReturnsGatewayResult_AndPassesCredentials()
    {
        CurrentUserResult expected = new CurrentUserResult("id-1", "maiello", ["Admin"]);
        FakeAuthGateway gateway = new FakeAuthGateway
        {
            SignInResult = new SignInAttemptResult(SignInStatus.Succeeded, expected)
        };
        SignInUseCase useCase = new SignInUseCase(gateway);

        SignInAttemptResult result = await useCase.ExecuteAsync("maiello", "secret");

        Assert.Equal(SignInStatus.Succeeded, result.Status);
        Assert.Equal(expected, result.User);
        Assert.Equal("maiello", gateway.LastUserName);
        Assert.Equal("secret", gateway.LastPassword);
    }

    [Fact]
    public async Task SignIn_ReturnsInvalidCredentials_WhenGatewayRejectsCredentials()
    {
        FakeAuthGateway gateway = new FakeAuthGateway
        {
            SignInResult = new SignInAttemptResult(SignInStatus.InvalidCredentials)
        };
        SignInUseCase useCase = new SignInUseCase(gateway);

        SignInAttemptResult result = await useCase.ExecuteAsync("maiello", "wrong");

        Assert.Equal(SignInStatus.InvalidCredentials, result.Status);
        Assert.Null(result.User);
    }

    [Fact]
    public async Task SignOut_CallsGatewayOnce()
    {
        FakeAuthGateway gateway = new FakeAuthGateway();
        SignOutUseCase useCase = new SignOutUseCase(gateway);

        await useCase.ExecuteAsync();

        Assert.Equal(1, gateway.SignOutCalls);
    }

    [Fact]
    public async Task GetCurrentUser_ReturnsNull_WhenNotAuthenticated()
    {
        GetCurrentUserUseCase useCase = new GetCurrentUserUseCase(new FakeCurrentUser { IsAuthenticated = false, UserId = "id", UserName = "u" }, new FakeAuthGateway());

        Assert.Null(await useCase.ExecuteAsync());
    }

    [Fact]
    public async Task GetCurrentUser_ReturnsNull_WhenUserIdMissing()
    {
        GetCurrentUserUseCase useCase = new GetCurrentUserUseCase(new FakeCurrentUser { IsAuthenticated = true, UserId = null, UserName = "u" }, new FakeAuthGateway());

        Assert.Null(await useCase.ExecuteAsync());
    }

    [Fact]
    public async Task GetCurrentUser_ReturnsNull_WhenUserNameMissing()
    {
        GetCurrentUserUseCase useCase = new GetCurrentUserUseCase(new FakeCurrentUser { IsAuthenticated = true, UserId = "id", UserName = null }, new FakeAuthGateway());

        Assert.Null(await useCase.ExecuteAsync());
    }

    [Fact]
    public async Task GetCurrentUser_ReturnsIdentityRolesAndFirstName_WhenAuthenticated()
    {
        GetCurrentUserUseCase useCase = new GetCurrentUserUseCase(new FakeCurrentUser
        {
            IsAuthenticated = true,
            UserId = "id-1",
            UserName = "maiello",
            Roles = ["Admin", "Auditor"]
        }, new FakeAuthGateway { FirstName = "Michael" });

        CurrentUserResult? result = await useCase.ExecuteAsync();

        Assert.NotNull(result);
        Assert.Equal("id-1", result.Id);
        Assert.Equal("maiello", result.UserName);
        Assert.Equal("Michael", result.FirstName);
        Assert.Equal(["Admin", "Auditor"], result.Roles);
    }
}
