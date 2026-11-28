using CgiEnterprise.Application.Health;
using CgiEnterprise.Infrastructure.Health;
using CgiEnterprise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CgiEnterprise.Infrastructure;

// Called from Api Program.cs. Keeps SQL Server details out of the host project.
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("CgiEnterprise")
            ?? throw new InvalidOperationException("Connection string 'CgiEnterprise' is missing. See doc 03, step 8.");

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IDatabaseHealthChecker, DatabaseHealthChecker>();

        return services;
    }
}
