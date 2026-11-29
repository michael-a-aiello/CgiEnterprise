using CgiEnterprise.Application.Auth;
using CgiEnterprise.UnitTests.Fakes;

namespace CgiEnterprise.UnitTests.Application.Auth;

public class AuthUseCaseTests
{
    [Fact]
    public async Task SignIn_ReturnsGatewayResult_AndPassesCredentials()
    {
        var expected = new CurrentUserResult("id-1", "maiello", ["Admin"]);
        var gateway = new FakeAuthGateway { SignInResult = expected };
        var useCase = new SignInUseCase(gateway);

        CurrentUserResult? result = await useCase.ExecuteAsync("maiello", "secret");

        Assert.Equal(expected, result);
        Assert.Equal("maiello", gateway.LastUserName);
        Assert.Equal("secret", gateway.LastPassword);
    }

    [Fact]
    public async Task SignIn_ReturnsNull_WhenGatewayRejectsCredentials()
    {
        var gateway = new FakeAuthGateway { SignInResult = null };
        var useCase = new SignInUseCase(gateway);

        CurrentUserResult? result = await useCase.ExecuteAsync("maiello", "wrong");

        Assert.Null(result);
    }

    [Fact]
    public async Task SignOut_CallsGatewayOnce()
    {
        var gateway = new FakeAuthGateway();
        var useCase = new SignOutUseCase(gateway);

        await useCase.ExecuteAsync();

        Assert.Equal(1, gateway.SignOutCalls);
    }

    [Fact]
    public void GetCurrentUser_ReturnsNull_WhenNotAuthenticated()
    {
        var useCase = new GetCurrentUserUseCase(new FakeCurrentUser { IsAuthenticated = false, UserId = "id", UserName = "u" });

        Assert.Null(useCase.Execute());
    }

    [Fact]
    public void GetCurrentUser_ReturnsNull_WhenUserIdMissing()
    {
        var useCase = new GetCurrentUserUseCase(new FakeCurrentUser { IsAuthenticated = true, UserId = null, UserName = "u" });

        Assert.Null(useCase.Execute());
    }

    [Fact]
    public void GetCurrentUser_ReturnsNull_WhenUserNameMissing()
    {
        var useCase = new GetCurrentUserUseCase(new FakeCurrentUser { IsAuthenticated = true, UserId = "id", UserName = null });

        Assert.Null(useCase.Execute());
    }

    [Fact]
    public void GetCurrentUser_ReturnsIdentityAndRoles_WhenAuthenticated()
    {
        var useCase = new GetCurrentUserUseCase(new FakeCurrentUser
        {
            IsAuthenticated = true,
            UserId = "id-1",
            UserName = "maiello",
            Roles = ["Admin", "Auditor"]
        });

        CurrentUserResult? result = useCase.Execute();

        Assert.NotNull(result);
        Assert.Equal("id-1", result.Id);
        Assert.Equal("maiello", result.UserName);
        Assert.Equal(["Admin", "Auditor"], result.Roles);
    }
}
