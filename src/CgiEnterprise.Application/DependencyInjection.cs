using CgiEnterprise.Application.Health;
using Microsoft.Extensions.DependencyInjection;

namespace CgiEnterprise.Application;

// Registers Use Cases. Called from Api Program.cs.
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GetDatabaseHealthUseCase>();
        return services;
    }
}
