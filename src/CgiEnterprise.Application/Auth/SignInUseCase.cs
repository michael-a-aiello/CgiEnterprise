namespace CgiEnterprise.Application.Auth;

public sealed class SignInUseCase(IAuthGateway gateway)
{
    public Task<SignInAttemptResult> ExecuteAsync(string userName, string password) =>
        gateway.PasswordSignInAsync(userName, password);
}