using CgiEnterprise.Application.Auth;
using CgiEnterprise.Application.Health;
using CgiEnterprise.Application.Tickets;
using CgiEnterprise.Infrastructure.Data.Contexts;
using CgiEnterprise.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CgiEnterprise.UnitTests.Infrastructure;

public class InfrastructureDependencyInjectionTests
{
    private const string FakeConnectionString =
        "Server=localhost;Database=k2cosd;Trusted_Connection=True;TrustServerCertificate=True";

    private static IConfiguration BuildConfiguration(string? connectionString)
    {
        Dictionary<string, string?> values = new Dictionary<string, string?>();
        if (connectionString is not null)
        {
            values["ConnectionStrings:CgiEnterprise"] = connectionString;
        }

        return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
    }

    [Fact]
    public void AddInfrastructure_Throws_WhenConnectionStringMissing()
    {
        ServiceCollection services = new ServiceCollection();

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            services.AddInfrastructure(BuildConfiguration(null)));

        Assert.Contains("CgiEnterprise", ex.Message);
    }

    [Fact]
    public void AddInfrastructure_RegistersAuthAndHealthServices()
    {
        ServiceCollection services = new ServiceCollection();
        services.AddLogging();
        services.AddHttpContextAccessor();
        services.AddInfrastructure(BuildConfiguration(FakeConnectionString));

        using ServiceProvider provider = services.BuildServiceProvider();
        using IServiceScope scope = provider.CreateScope();

        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IAuthGateway>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IDatabaseHealthChecker>());
    }

    [Fact]
    public void AddInfrastructure_RegistersTicketServices()
    {
        ServiceCollection services = new ServiceCollection();
        services.AddLogging();
        services.AddHttpContextAccessor();
        services.AddInfrastructure(BuildConfiguration(FakeConnectionString));

        using ServiceProvider provider = services.BuildServiceProvider();
        using IServiceScope scope = provider.CreateScope();

        Assert.NotNull(scope.ServiceProvider.GetRequiredService<K2DboContext>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<ITicketRepository>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<ICustomerAssignmentRepository>());
    }
}
