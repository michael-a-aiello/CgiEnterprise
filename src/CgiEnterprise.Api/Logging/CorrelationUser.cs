using System.Security.Claims;

namespace CgiEnterprise.Api.Logging;

public static class CorrelationUser
{
    public const string Anonymous = "anonymous";

    public static string GetUserId(ClaimsPrincipal? user)
    {
        if (user?.Identity?.IsAuthenticated != true)
        {
            return Anonymous;
        }

        return user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? Anonymous;
    }
}
