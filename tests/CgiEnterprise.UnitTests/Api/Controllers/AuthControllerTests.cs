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
    private static AuthController CreateController(FakeAuthGateway gateway, FakeCurrentUser currentUser, ClaimsPrincipal? principal = null)
    {
        var services = new ServiceCollection();
        services.AddControllers();

        var httpContext = new DefaultHttpContext { RequestServices = services.BuildServiceProvider() };
        if (principal is not null)
        {
            httpContext.User = principal;
        }

        return new AuthController(
            new SignInUseCase(gateway),
            new SignOutUseCase(gateway),
            new GetCurrentUserUseCase(currentUser))
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
    }

    [Fact]
    public async Task Login_ReturnsOkWithUser_WhenCredentialsAreValid()
    {
        var expected = new CurrentUserResult("id-1", "maiello", ["Admin"]);
        var gateway = new FakeAuthGateway { SignInResult = expected };
        var controller = CreateController(gateway, new FakeCurrentUser());

        ActionResult<CurrentUserResult> response = await controller.Login(new LoginRequest("maiello", "secret"));

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(expected, ok.Value);
        Assert.Equal("maiello", gateway.LastUserName);
    }

    [Fact]
    public async Task Login_Returns401Problem_WhenCredentialsAreInvalid()
    {
        var gateway = new FakeAuthGateway { SignInResult = null };
        var controller = CreateController(gateway, new FakeCurrentUser());

        ActionResult<CurrentUserResult> response = await controller.Login(new LoginRequest("maiello", "wrong"));

        var problem = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status401Unauthorized, problem.StatusCode);
        var details = Assert.IsType<ProblemDetails>(problem.Value);
        Assert.Equal("Invalid user name or password.", details.Title);
    }

    [Fact]
    public async Task Logout_Returns204AndSignsOut()
    {
        var gateway = new FakeAuthGateway();
        var controller = CreateController(gateway, new FakeCurrentUser());

        IActionResult result = await controller.Logout();

        Assert.IsType<NoContentResult>(result);
        Assert.Equal(1, gateway.SignOutCalls);
    }

    [Fact]
    public void Me_ReturnsOkWithUser_WhenAuthenticated()
    {
        var currentUser = new FakeCurrentUser
        {
            IsAuthenticated = true,
            UserId = "id-1",
            UserName = "maiello",
            Roles = ["Admin"]
        };
        var controller = CreateController(new FakeAuthGateway(), currentUser);

        ActionResult<CurrentUserResult> response = controller.Me();

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        var user = Assert.IsType<CurrentUserResult>(ok.Value);
        Assert.Equal("id-1", user.Id);
        Assert.Equal("maiello", user.UserName);
        Assert.Equal(["Admin"], user.Roles);
    }

    [Fact]
    public void Me_Returns401_WhenNoAuthenticatedUser()
    {
        var controller = CreateController(new FakeAuthGateway(), new FakeCurrentUser { IsAuthenticated = false });

        ActionResult<CurrentUserResult> response = controller.Me();

        Assert.IsType<UnauthorizedResult>(response.Result);
    }
}
