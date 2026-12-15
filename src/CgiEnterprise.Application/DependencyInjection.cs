using CgiEnterprise.Application.Auth;
using CgiEnterprise.Application.Health;
using CgiEnterprise.Application.Tickets;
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
        services.AddScoped<SearchTicketsUseCase>();
        services.AddScoped<GetTicketCustomersUseCase>();
        return services;
    }
}