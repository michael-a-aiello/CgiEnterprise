using CgiEnterprise.Application.Auth;
using CgiEnterprise.Application.Health;
using Microsoft.Extensions.DependencyInjection;

namespace CgiEnterprise.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GetDatabaseHealthUseCase>();
        services.AddScoped<SignInUseCase>();
        services.AddScoped<SignOutUseCase>();
        services.AddScoped<GetCurrentUserUseCase>();
        return services;
    }
}