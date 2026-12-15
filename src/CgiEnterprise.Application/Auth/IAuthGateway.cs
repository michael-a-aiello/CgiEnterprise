namespace CgiEnterprise.Application.Auth;

public interface IAuthGateway
{
    Task<SignInAttemptResult> PasswordSignInAsync(string userName, string password);

    Task SignOutAsync();

    Task<string?> FindFirstNameAsync(string userId);
}