namespace CgiEnterprise.Application.Auth;

public sealed class GetCurrentUserUseCase(ICurrentUser currentUser)
{
    public CurrentUserResult? Execute()
    {
        if (!currentUser.IsAuthenticated || currentUser.UserId is null || currentUser.UserName is null)
        {
            return null;
        }

        return new CurrentUserResult(currentUser.UserId, currentUser.UserName, currentUser.Roles);
    }
}