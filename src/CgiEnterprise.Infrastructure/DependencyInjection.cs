using CgiEnterprise.Application.Auth;
using CgiEnterprise.Application.Health;
using CgiEnterprise.Infrastructure.Auth;
using CgiEnterprise.Infrastructure.Data.Identity;
using CgiEnterprise.Infrastructure.Health;
using CgiEnterprise.Application.Tickets;
using CgiEnterprise.Infrastructure.Data.Contexts;
using CgiEnterprise.Infrastructure.Persistence;
using CgiEnterprise.Infrastructure.Tickets;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CgiEnterprise.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("CgiEnterprise")
                                  ?? throw new InvalidOperationException("Connection string 'CgiEnterprise' is missing. See doc 03, step 8.");

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddDbContext<K2DboContext>(options => options.UseSqlServer(connectionString));

        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 6;
                options.Password.RequiredUniqueChars = 1;

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                options.User.RequireUniqueEmail = false;
            });

        services.AddScoped<IUserStore<ApplicationUser>, UserStore<
            ApplicationUser, ApplicationRole, AppDbContext, string,
            ApplicationUserClaim, ApplicationUserRole, ApplicationUserLogin, ApplicationUserToken, ApplicationRoleClaim>>();
        services.AddScoped<IRoleStore<ApplicationRole>, RoleStore<
            ApplicationRole, AppDbContext, string, ApplicationUserRole, ApplicationRoleClaim>>();

        services.AddScoped<IDatabaseHealthChecker, DatabaseHealthChecker>();
        services.AddScoped<IAuthGateway, IdentityAuthGateway>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ICustomerAssignmentRepository, CustomerAssignmentRepository>();

        return services;
    }
}