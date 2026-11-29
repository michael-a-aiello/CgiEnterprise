using System.Security.Claims;
using CgiEnterprise.Api.Auth;
using Microsoft.AspNetCore.Http;

namespace CgiEnterprise.UnitTests.Api.Auth;

public class HttpCurrentUserTests
{
    private static HttpCurrentUser CreateWith(ClaimsPrincipal? principal)
    {
        var context = new DefaultHttpContext();
        if (principal is not null)
        {
            context.User = principal;
        }

        return new HttpCurrentUser(new HttpContextAccessor { HttpContext = context });
    }

    [Fact]
    public void ReturnsAnonymousDefaults_WhenNoHttpContext()
    {
        var user = new HttpCurrentUser(new HttpContextAccessor { HttpContext = null });

        Assert.False(user.IsAuthenticated);
        Assert.Null(user.UserId);
        Assert.Null(user.UserName);
        Assert.Empty(user.Roles);
    }

    [Fact]
    public void ReturnsNotAuthenticated_WhenPrincipalHasNoIdentity()
    {
        var user = CreateWith(new ClaimsPrincipal(new ClaimsIdentity()));

        Assert.False(user.IsAuthenticated);
    }

    [Fact]
    public void ReturnsIdentityClaimsAndRoles_WhenAuthenticated()
    {
        var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "id-1"),
                new Claim(ClaimTypes.Name, "maiello"),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim(ClaimTypes.Role, "Auditor")
            ],
            "test");

        var user = CreateWith(new ClaimsPrincipal(identity));

        Assert.True(user.IsAuthenticated);
        Assert.Equal("id-1", user.UserId);
        Assert.Equal("maiello", user.UserName);
        Assert.Equal(["Admin", "Auditor"], user.Roles);
    }
}
