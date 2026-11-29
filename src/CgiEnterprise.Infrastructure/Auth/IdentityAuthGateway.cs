using CgiEnterprise.Application.Auth;
using Microsoft.AspNetCore.Identity;

namespace CgiEnterprise.Infrastructure.Auth;

public sealed class IdentityAuthGateway(SignInManager<IdentityUser> signInManager) : IAuthGateway
{
    public async Task<CurrentUserResult?> PasswordSignInAsync(string userName, string password)
    {
        SignInResult result = await signInManager.PasswordSignInAsync(
            userName, password, isPersistent: true, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return null;
        }

        IdentityUser user = await signInManager.UserManager.FindByNameAsync(userName)
                            ?? throw new InvalidOperationException($"User '{userName}' disappeared after sign-in.");

        IList<string> roles = await signInManager.UserManager.GetRolesAsync(user);

        return new CurrentUserResult(user.Id, user.UserName ?? userName, roles.ToList());
    }

    public Task SignOutAsync() => signInManager.SignOutAsync();
}