using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CgiEnterprise.IntegrationTests.Endpoints;

/// <summary>
/// Boots the real API in the Development environment against the configured k2cosd database.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
    }
}

public class EndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // HTTPS base address is required so the Secure auth cookie policy is honored.
    private HttpClient CreateClient() => factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    });

    [Fact]
    public async Task Health_Returns200_WithDatabaseName()
    {
        using HttpClient client = CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("isHealthy").GetBoolean());
        Assert.Equal("k2cosd", body.GetProperty("databaseName").GetString());
    }

    [Fact]
    public async Task Login_Returns401_ForUnknownUser()
    {
        using HttpClient client = CreateClient();

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/auth/login",
            new { userName = "no-such-user-k2test", password = "Not-A-Real-Password1!" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_Returns400_WhenRequiredFieldsMissing()
    {
        using HttpClient client = CreateClient();

        using var content = new StringContent("{}", Encoding.UTF8, "application/json");
        HttpResponseMessage response = await client.PostAsync("/api/auth/login", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Me_Returns401_WhenAnonymous()
    {
        using HttpClient client = CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task TicketsSearch_Returns401_WhenAnonymous()
    {
        using HttpClient client = CreateClient();

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/tickets/search",
            new { page = 0, pageSize = 10, sortOrder = "desc", ticketTypeFilter = "AllOpenTickets" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task TicketsCustomers_Returns401_WhenAnonymous()
    {
        using HttpClient client = CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/tickets/customers");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_Returns401_WhenAnonymous()
    {
        using HttpClient client = CreateClient();

        HttpResponseMessage response = await client.PostAsync("/api/auth/logout", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Swagger_ExposesAuthAndHealthEndpoints()
    {
        using HttpClient client = CreateClient();

        HttpResponseMessage response = await client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement doc = await response.Content.ReadFromJsonAsync<JsonElement>();
        JsonElement paths = doc.GetProperty("paths");
        var pathNames = paths.EnumerateObject().Select(p => p.Name.ToLowerInvariant()).ToHashSet();
        Assert.Contains("/api/auth/login", pathNames);
        Assert.Contains("/api/auth/me", pathNames);
        Assert.Contains("/api/auth/logout", pathNames);
        Assert.Contains("/api/health", pathNames);
    }
}
