namespace CgiEnterprise.Application.Health;

public sealed class GetDatabaseHealthUseCase(IDatabaseHealthChecker checker)
{
    public Task<DatabaseHealthResult> ExecuteAsync(CancellationToken cancellationToken) =>
        checker.CheckAsync(cancellationToken);
}
