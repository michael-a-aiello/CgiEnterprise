namespace CgiEnterprise.Application.Health;

// Application defines what it needs. Infrastructure provides the EF Core implementation.
public interface IDatabaseHealthChecker
{
    Task<DatabaseHealthResult> CheckAsync(CancellationToken cancellationToken);
}

public sealed record DatabaseHealthResult(bool IsHealthy, string DatabaseName);
