namespace CgiEnterprise.Application.Health;

public interface IDatabaseHealthChecker
{
    Task<DatabaseHealthResult> CheckAsync(CancellationToken cancellationToken);
}

public sealed record DatabaseHealthResult(bool IsHealthy, string DatabaseName);
