using CgiEnterprise.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CgiEnterprise.Api.Controllers;

public sealed record LoginRequest(string UserName, string Password);

/// <summary>
/// Provides authentication endpoints for signing in, signing out, and retrieving the currently authenticated user.
/// </summary>
/// <remarks>
/// Handles credential-based login requests, terminates authenticated sessions, and returns current user identity and role information for authorized requests.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
public class AuthController(
    SignInUseCase signIn,
    SignOutUseCase signOut,
    GetCurrentUserUseCase getCurrentUser) : ControllerBase
{
    /// <summary>
    /// Authenticates a user with the supplied credentials and returns the signed-in user's identity and roles when successful.
    /// </summary>
    /// <param name="request">The login request containing the username and password to authenticate.</param>
    /// <return>A task that represents the asynchronous login operation. The result contains the authenticated user information when credentials are valid, or an unauthorized problem response when authentication fails.</return>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<CurrentUserResult>> Login([FromBody] LoginRequest request)
    {
        CurrentUserResult? user = await signIn.ExecuteAsync(request.UserName, request.Password);

        if (user is null)
        {
            return Problem(title: "Invalid user name or password.", statusCode: StatusCodes.Status401Unauthorized);
        }

        return Ok(user);
    }

    /// <summary>
    /// Signs out the currently authenticated user and terminates the active authentication session.
    /// </summary>
    /// <return>A task that represents the asynchronous logout operation. The result is a no-content response when the sign-out completes successfully.</return>
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await signOut.ExecuteAsync();
        return NoContent();
    }

    /// <summary>
    /// Retrieves the identity and roles of the currently authenticated user.
    /// </summary>
    /// <return>The current user's identity and role information when an authenticated user is available, or an unauthorized response when no authenticated user can be resolved.</return>
    [HttpGet("me")]
    [Authorize]
    public ActionResult<CurrentUserResult> Me()
    {
        CurrentUserResult? user = getCurrentUser.Execute();

        return user is null ? Unauthorized() : Ok(user);
    }
}