using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CgiEnterprise.IntegrationTests.Endpoints;

/// <summary>
/// Covers the authenticated login, me, and logout paths.
/// Reads K2Test:UserName and K2Test:Password from the gitignored appsettings.Development.local.json; if either is missing, the tests are skipped.
/// Only correct credentials are sent, so the test user is never locked out.
/// </summary>
public class AuthSessionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string SkipReason = "Add K2Test:UserName and K2Test:Password to appsettings.Development.local.json to run authenticated tests.";

    private IConfiguration Configuration => factory.Services.GetRequiredService<IConfiguration>();

    private string? UserName => Configuration["K2Test:UserName"];

    private string? Password => Configuration["K2Test:Password"];

    private bool CredentialsMissing => string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password);

    // Cookies are handled by the client, so the session carries across requests.
    private HttpClient CreateClient() => factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    });

    private async Task LoginAsync(HttpClient client)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/auth/login",
            new { userName = UserName, password = Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [SkippableFact]
    public async Task Login_Returns200_WithUserIdentity_ForValidUser()
    {
        Skip.If(CredentialsMissing, SkipReason);
        using HttpClient client = CreateClient();

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/auth/login",
            new { userName = UserName, password = Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(UserName, body.GetProperty("userName").GetString());
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("id").GetString()));
    }

    [SkippableFact]
    public async Task Me_Returns200_AfterLogin()
    {
        Skip.If(CredentialsMissing, SkipReason);
        using HttpClient client = CreateClient();
        await LoginAsync(client);

        HttpResponseMessage response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(UserName, body.GetProperty("userName").GetString());
    }

    [SkippableFact]
    public async Task Logout_Returns204_AndEndsSession()
    {
        Skip.If(CredentialsMissing, SkipReason);
        using HttpClient client = CreateClient();
        await LoginAsync(client);

        HttpResponseMessage logout = await client.PostAsync("/api/auth/logout", null);
        HttpResponseMessage me = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }
}
