namespace CgiEnterprise.Application.Auth;

public interface IAuthGateway
{
    Task<CurrentUserResult?> PasswordSignInAsync(string userName, string password);

    Task SignOutAsync();
}