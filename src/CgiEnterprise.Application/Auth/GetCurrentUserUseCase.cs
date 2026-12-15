namespace CgiEnterprise.Application.Auth;

public sealed class GetCurrentUserUseCase(ICurrentUser currentUser, IAuthGateway gateway)
{
    public async Task<CurrentUserResult?> ExecuteAsync()
    {
        if (!currentUser.IsAuthenticated || currentUser.UserId is null || currentUser.UserName is null)
        {
            return null;
        }

        string? firstName = await gateway.FindFirstNameAsync(currentUser.UserId);

        return new CurrentUserResult(currentUser.UserId, currentUser.UserName, currentUser.Roles, firstName);
    }
}