using System.Security.Claims;
using CgiEnterprise.Api.Controllers;
using CgiEnterprise.Application.Auth;
using CgiEnterprise.UnitTests.Fakes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CgiEnterprise.UnitTests.Api.Controllers;

public class AuthControllerTests
{
    private static AuthController CreateController(FakeAuthGateway gateway, FakeCurrentUser currentUser,
        ClaimsPrincipal? principal = null)
    {
        ServiceCollection services = new();
        services.AddControllers();

        DefaultHttpContext httpContext = new() { RequestServices = services.BuildServiceProvider() };
        if (principal is not null)
        {
            httpContext.User = principal;
        }

        return new AuthController(
            new SignInUseCase(gateway),
            new SignOutUseCase(gateway),
            new GetCurrentUserUseCase(currentUser, gateway))
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
    }

    [Fact]
    public async Task Login_ReturnsOkWithUser_WhenCredentialsAreValid()
    {
        CurrentUserResult expected = new("id-1", "maiello", ["Admin"]);
        FakeAuthGateway gateway = new()
        {
            SignInResult = new SignInAttemptResult(SignInStatus.Succeeded, expected)
        };
        AuthController controller = CreateController(gateway, new FakeCurrentUser());

        ActionResult<CurrentUserResult> response = await controller.Login(new LoginRequest("maiello", "secret"));

        OkObjectResult ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(expected, ok.Value);
        Assert.Equal("maiello", gateway.LastUserName);
    }

    [Fact]
    public async Task Login_Returns401Problem_WhenCredentialsAreInvalid()
    {
        FakeAuthGateway gateway = new()
        {
            SignInResult = new SignInAttemptResult(SignInStatus.InvalidCredentials)
        };
        AuthController controller = CreateController(gateway, new FakeCurrentUser());

        ActionResult<CurrentUserResult> response = await controller.Login(new LoginRequest("maiello", "wrong"));

        ObjectResult problem = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status401Unauthorized, problem.StatusCode);
        ProblemDetails details = Assert.IsType<ProblemDetails>(problem.Value);
        Assert.Equal("Invalid user name or password.", details.Title);
    }

    [Fact]
    public async Task Logout_Returns204AndSignsOut()
    {
        FakeAuthGateway gateway = new();
        AuthController controller = CreateController(gateway, new FakeCurrentUser());

        IActionResult result = await controller.Logout();

        Assert.IsType<NoContentResult>(result);
        Assert.Equal(1, gateway.SignOutCalls);
    }

    [Fact]
    public async Task Me_ReturnsOkWithUser_WhenAuthenticated()
    {
        FakeCurrentUser currentUser = new()
        {
            IsAuthenticated = true,
            UserId = "id-1",
            UserName = "maiello",
            Roles = ["Admin"]
        };
        AuthController controller = CreateController(new FakeAuthGateway { FirstName = "Michael" }, currentUser);

        ActionResult<CurrentUserResult> response = await controller.Me();

        OkObjectResult ok = Assert.IsType<OkObjectResult>(response.Result);
        CurrentUserResult user = Assert.IsType<CurrentUserResult>(ok.Value);
        Assert.Equal("id-1", user.Id);
        Assert.Equal("maiello", user.UserName);
        Assert.Equal("Michael", user.FirstName);
        Assert.Equal(["Admin"], user.Roles);
    }

    [Fact]
    public async Task Me_Returns401_WhenNoAuthenticatedUser()
    {
        AuthController controller =
            CreateController(new FakeAuthGateway(), new FakeCurrentUser { IsAuthenticated = false });

        ActionResult<CurrentUserResult> response = await controller.Me();

        Assert.IsType<UnauthorizedResult>(response.Result);
    }

    [Fact]
    public async Task Login_Returns423WithRetryAfter_WhenAccountIsLockedOut()
    {
        FakeAuthGateway gateway = new()
        {
            SignInResult = new SignInAttemptResult(SignInStatus.LockedOut, RetryAfterSeconds: 300)
        };
        var controller = CreateController(gateway, new FakeCurrentUser());

        ActionResult<CurrentUserResult> response = await controller.Login(new LoginRequest("maiello", "wrong"));

        var problem = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status423Locked, problem.StatusCode);
        var details = Assert.IsType<ProblemDetails>(problem.Value);
        Assert.Equal(300, details.Extensions["retryAfterSeconds"]);
        Assert.Equal("300", controller.Response.Headers["Retry-After"]);
    }
}