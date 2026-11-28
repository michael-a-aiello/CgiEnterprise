using CgiEnterprise.Application.Health;
using CgiEnterprise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CgiEnterprise.Infrastructure.Health;

public sealed class DatabaseHealthChecker(AppDbContext db) : IDatabaseHealthChecker
{
    public async Task<DatabaseHealthResult> CheckAsync(CancellationToken cancellationToken)
    {
        bool canConnect = await db.Database.CanConnectAsync(cancellationToken);

        return new DatabaseHealthResult(canConnect, db.Database.GetDbConnection().Database);
    }
}
