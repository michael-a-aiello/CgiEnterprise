namespace CgiEnterprise.Application.Auth;

public sealed record CurrentUserResult(string Id, string UserName, IReadOnlyList<string> Roles, string? FirstName = null);