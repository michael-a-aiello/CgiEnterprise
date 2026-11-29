namespace CgiEnterprise.Application.Auth;

public sealed class SignOutUseCase(IAuthGateway gateway)
{
    public Task ExecuteAsync() => gateway.SignOutAsync();
}