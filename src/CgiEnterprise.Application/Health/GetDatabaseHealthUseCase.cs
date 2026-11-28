namespace CgiEnterprise.Application.Health;

// One Use Case = one thing the system does. This one answers "is the database reachable?"
public sealed class GetDatabaseHealthUseCase(IDatabaseHealthChecker checker)
{
    public Task<DatabaseHealthResult> ExecuteAsync(CancellationToken cancellationToken) =>
        checker.CheckAsync(cancellationToken);
}
