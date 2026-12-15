using CgiEnterprise.Application.Auth;
using CgiEnterprise.Infrastructure.Data.Identity;
using Microsoft.AspNetCore.Identity;

namespace CgiEnterprise.Infrastructure.Auth;

/// <summary>
/// Provides application authentication through ASP.NET Core Identity.
/// </summary>
/// <remarks>
/// Handles password sign-in, sign-out, lockout status reporting, and retrieval of the signed-in user's roles.
/// Successful sign-in attempts return the authenticated user information required by the application layer.
/// Failed attempts return a status indicating invalid credentials or account lockout.
/// </remarks>
/// <param name="signInManager">The ASP.NET Core Identity sign-in manager used to authenticate and sign out users.</param>
public sealed class IdentityAuthGateway(SignInManager<ApplicationUser> signInManager) : IAuthGateway
{
    /// <summary>
    /// Attempts to sign in a user with the specified user name and password.
    /// </summary>
    /// <param name="userName">The user name of the user to authenticate.</param>
    /// <param name="password">The password to validate for the user.</param>
    /// <returns>A task that represents the asynchronous sign-in operation. The task result contains the sign-in status, user details when successful, or retry information when the account is locked out.</returns>
    public async Task<SignInAttemptResult> PasswordSignInAsync(string userName, string password)
    {
        SignInResult result = await signInManager.PasswordSignInAsync(
            userName, password, isPersistent: true, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            int retryAfterSeconds = await GetRetryAfterSecondsAsync(userName);
            return new SignInAttemptResult(SignInStatus.LockedOut, RetryAfterSeconds: retryAfterSeconds);
        }

        if (!result.Succeeded)
        {
            return new SignInAttemptResult(SignInStatus.InvalidCredentials);
        }

        ApplicationUser user = await signInManager.UserManager.FindByNameAsync(userName)
                            ?? throw new InvalidOperationException($"User '{userName}' disappeared after sign-in.");

        IList<string> roles = await signInManager.UserManager.GetRolesAsync(user);

        var currentUser = new CurrentUserResult(user.Id, user.UserName ?? userName, roles.ToList(), user.FirstName);
        return new SignInAttemptResult(SignInStatus.Succeeded, User: currentUser);
    }

    /// <summary>
    /// Signs out the currently authenticated user.
    /// </summary>
    /// <returns>A task that represents the asynchronous sign-out operation.</returns>
    public Task SignOutAsync() => signInManager.SignOutAsync();

    /// <summary>
    /// Looks up the first name of the user with the specified identifier.
    /// </summary>
    /// <param name="userId">The identifier of the user.</param>
    /// <returns>A task whose result is the user's first name, or <c>null</c> when the user or name is not set.</returns>
    public async Task<string?> FindFirstNameAsync(string userId)
    {
        ApplicationUser? user = await signInManager.UserManager.FindByIdAsync(userId);
        return user?.FirstName;
    }

    private async Task<int> GetRetryAfterSecondsAsync(string userName)
    {
        ApplicationUser? user = await signInManager.UserManager.FindByNameAsync(userName);
        DateTimeOffset? lockoutEnd = user is null
            ? null
            : await signInManager.UserManager.GetLockoutEndDateAsync(user);

        if (lockoutEnd is null)
        {
            return 1;
        }

        double secondsLeft = Math.Ceiling((lockoutEnd.Value - DateTimeOffset.UtcNow).TotalSeconds);
        return (int)Math.Max(1, secondsLeft);
    }
}