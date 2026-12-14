using System.Security.Claims;
using CgiEnterprise.Api.Auth;
using Microsoft.AspNetCore.Http;

namespace CgiEnterprise.UnitTests.Api.Auth;

public class HttpCurrentUserTests
{
    private static HttpCurrentUser CreateWith(ClaimsPrincipal? principal)
    {
        DefaultHttpContext context = new DefaultHttpContext();
        if (principal is not null)
        {
            context.User = principal;
        }

        return new HttpCurrentUser(new HttpContextAccessor { HttpContext = context });
    }

    [Fact]
    public void ReturnsAnonymousDefaults_WhenNoHttpContext()
    {
        HttpCurrentUser user = new HttpCurrentUser(new HttpContextAccessor { HttpContext = null });

        Assert.False(user.IsAuthenticated);
        Assert.Null(user.UserId);
        Assert.Null(user.UserName);
        Assert.Empty(user.Roles);
    }

    [Fact]
    public void ReturnsNotAuthenticated_WhenPrincipalHasNoIdentity()
    {
        HttpCurrentUser user = CreateWith(new ClaimsPrincipal(new ClaimsIdentity()));

        Assert.False(user.IsAuthenticated);
    }

    [Fact]
    public void ReturnsIdentityClaimsAndRoles_WhenAuthenticated()
    {
        ClaimsIdentity identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "id-1"),
                new Claim(ClaimTypes.Name, "maiello"),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim(ClaimTypes.Role, "Auditor")
            ],
            "test");

        HttpCurrentUser user = CreateWith(new ClaimsPrincipal(identity));

        Assert.True(user.IsAuthenticated);
        Assert.Equal("id-1", user.UserId);
        Assert.Equal("maiello", user.UserName);
        Assert.Equal(["Admin", "Auditor"], user.Roles);
    }
}
