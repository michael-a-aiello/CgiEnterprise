using System.Security.Claims;
using CgiEnterprise.Api.Logging;

namespace CgiEnterprise.UnitTests.Logging;

public class CorrelationUserTests
{
    [Fact]
    public void GetUserId_ReturnsAnonymous_WhenPrincipalIsNull()
    {
        Assert.Equal("anonymous", CorrelationUser.GetUserId(null));
    }

    [Fact]
    public void GetUserId_ReturnsAnonymous_WhenPrincipalIsNotAuthenticated()
    {
        ClaimsPrincipal principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "user-1")]));

        Assert.Equal("anonymous", CorrelationUser.GetUserId(principal));
    }

    [Fact]
    public void GetUserId_ReturnsAnonymous_WhenAuthenticatedWithoutNameIdentifier()
    {
        ClaimsPrincipal principal = new ClaimsPrincipal(new ClaimsIdentity([], "test"));

        Assert.Equal("anonymous", CorrelationUser.GetUserId(principal));
    }

    [Fact]
    public void GetUserId_ReturnsNameIdentifier_WhenAuthenticated()
    {
        ClaimsPrincipal principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "user-1")], "test"));

        Assert.Equal("user-1", CorrelationUser.GetUserId(principal));
    }
}
