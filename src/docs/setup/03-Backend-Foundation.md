# 03 Backend Foundation

**Navigation:** [Documentation Index](../README.md) | [Documentation Standard](../Documentation-Standard.md) | [Previous: 02 React Foundation](02-React-Foundation.md) | Next: 04 Identity And Authentication (planned)

| Field | Value |
|---|---|
| Document | 03 Backend Foundation |
| Scope | Logging (Serilog), Swagger UI, exception handling, SQL Server connection (EF Core), and one health-check Use Case through all layers. |
| Out of scope | Authentication (doc 04), tests beyond compiling (doc 05), and feature Use Cases. |
| Status | Draft, awaiting owner walkthrough |

---

## 1. Purpose

When this document is complete, the API:

- Starts on `https://localhost:7116` (the port the React proxy in doc 02 expects).
- Writes logs to the console and to a file, including each HTTP request and each unhandled exception.
- Serves Swagger UI at `/swagger`.
- Connects to the dev SQL Server.
- Answers `GET /api/health` with the database status, using a Use Case.

### 1.1 Files Created Or Changed

| Path | Created or changed | Step |
|---|---|---|
| `src/CgiEnterprise.Api/CgiEnterprise.Api.csproj` | Changed (packages) | 4, 6 |
| `src/CgiEnterprise.Infrastructure/CgiEnterprise.Infrastructure.csproj` | Changed (packages) | 4 |
| `src/CgiEnterprise.Api/Program.cs` | Replaced | 5, 6, 7, 8 |
| `src/CgiEnterprise.Api/appsettings.json` | Changed | 5, 8 |
| `src/CgiEnterprise.Api/appsettings.Development.local.json` | Created (not in Git) | 8 |
| `src/CgiEnterprise.Api/Controllers/HealthController.cs` | Created | 10 |
| `src/CgiEnterprise.Application/Health/GetDatabaseHealthUseCase.cs` | Created | 9 |
| `src/CgiEnterprise.Application/Health/IDatabaseHealthChecker.cs` | Created | 9 |
| `src/CgiEnterprise.Infrastructure/Persistence/AppDbContext.cs` | Created | 8 |
| `src/CgiEnterprise.Infrastructure/Health/DatabaseHealthChecker.cs` | Created | 9 |
| `src/CgiEnterprise.Infrastructure/DependencyInjection.cs` | Created | 8, 9 |
| `.gitignore` | Changed (`logs/`) | 5 |

---

## 2. Why These Choices

| Choice | Reason |
|---|---|
| Serilog | Handoff requirement. Structured logs (named fields, not just text) that you can search. Console and file sinks cover local work. |
| Swashbuckle.AspNetCore 11.0.1 | Handoff requires Swagger. It provides the Swagger UI in the browser. The built-in .NET OpenAPI only serves JSON. (Owner decision 1.) |
| EF Core with SQL Server | The owner prefers EF Core directly, with no generic repository (handoff: Repositories). Same role as Entity Framework in K2-era .NET work. |
| Use Case classes, no MediatR | Handoff: "Use Cases are mandatory" and "Do not add MediatR initially." A Use Case is one class with one `ExecuteAsync` method. Controllers call the Use Case. |
| Connection string in `appsettings.Development.local.json` | Handoff says the password must not be in source control. This file is already ignored by Git (owner decision 2). |

---

## 3. Concepts For A .NET Developer

| React or new concept | Closest .NET idea | Notes |
|---|---|---|
| Vite proxy `/api` (doc 02) | Kestrel listening on the same HTTPS port | The browser talks to the API through the Vite dev server, so no CORS setup is needed in development. |
| Serilog "sink" | Logger output target | A sink is where log events go: console, file, or others. Similar to NLog targets. |
| Structured logging | Message templates with named fields | `_log.LogInformation("Health for {Database}", name)` stores `Database` as a field, not as text. |
| Use Case | Application service with one public method | Named after the user action, for example `GetDatabaseHealthUseCase`. |
| `IDatabaseHealthChecker` | Interface in Application, implemented in Infrastructure | Dependency inversion. Application never references EF Core. |

---

## 4. Prerequisites

Run these commands. Each should succeed.

```bash
dotnet --version
```

Expected: `11.0.100` or a later 11.0.x patch.

```bash
cd /Users/maiello/Dev/CgiEnterprise && dotnet build CgiEnterprise.slnx
```

Expected: `Build succeeded` with 0 errors. This confirms doc 01 is still intact.

Network check to the dev SQL Server (run from the same machine as the API):

```bash
nc -z -G 5 10.0.168 1433 && echo "SQL Server reachable"
```

Expected: `SQL Server reachable`. If not, see Troubleshooting. (Not yet verified on this machine.)

---

## 5. Step: Add Serilog Packages And Logging Configuration

**What this step does:** Adds Serilog to the API and sends logs to the console and to a daily file under `logs/`.

**Files changed:** `CgiEnterprise.Api.csproj` (packages), `Program.cs` (logging setup), `appsettings.json` (log levels), `.gitignore` (ignore `logs/`).

**Why:** Logging is foundation work, not future work (handoff). Serilog writes the same events to both places and records each request in one line.

**How:**

1. Add the packages (versions verified against NuGet for .NET 11):

```bash
cd /Users/maiello/Dev/CgiEnterprise/src/CgiEnterprise.Api
dotnet add package Serilog.AspNetCore --version 11.0.0
dotnet add package Serilog.Sinks.Console --version 6.1.1
dotnet add package Serilog.Sinks.File --version 7.0.0
```

2. In `Program.cs`, add `using Serilog;` at the top and replace the logger before `builder.Services` is configured:

```csharp
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Replace the default logger with Serilog. Sinks and levels come from appsettings.json.
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));
```

3. In `appsettings.json`, add a `Serilog` section next to `Logging`:

```json
"Serilog": {
  "MinimumLevel": {
    "Default": "Information",
    "Override": { "Microsoft.AspNetCore": "Warning" }
  },
  "WriteTo": [
    { "Name": "Console" },
    { "Name": "File", "Args": { "path": "logs/api-.log", "rollingInterval": "Day" } }
  ]
}
```

4. Add `logs/` to the root `.gitignore` under a `# Runtime logs written by Serilog (see 03)` comment.

**Expected result:** `dotnet build` passes with 0 errors. Running the API writes a file such as `logs/api-20261127.log` in the folder you run from, and `git status --ignored` lists `logs/` as ignored.

**Result:** Verified. Build passed. A run returned HTTP 200 from `/openapi/v1.json`, and `logs/api-YYYYMMDD.log` was created and git-ignored. The log also shows `Failed to determine the https port for redirect` when the API runs on plain HTTP. That warning is expected for this local test and is harmless.


---

## 6. Step: Add Swagger UI

**What this step does:** Adds Swashbuckle, which serves the Swagger UI and the OpenAPI JSON.

**Files changed:** `CgiEnterprise.Api.csproj` (package), `Program.cs` (services and middleware).

**Why:** Handoff: "OpenAPI is mandatory. Swagger is mandatory." The template's `Microsoft.AspNetCore.OpenApi` package is replaced so there is one OpenAPI setup, not two.

**How:**

1. Swap the template's OpenAPI package for Swashbuckle, so there is one OpenAPI setup:

```bash
cd /Users/maiello/Dev/CgiEnterprise/src/CgiEnterprise.Api
dotnet remove package Microsoft.AspNetCore.OpenApi
dotnet add package Swashbuckle.AspNetCore --version 11.0.1
```

2. In `Program.cs`, replace the OpenAPI lines with Swashbuckle. Swagger runs only in Development:

```csharp
builder.Services.AddControllers();
// Swagger UI and the OpenAPI JSON document (Swashbuckle).
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

**Expected result:** With the API running in Development, `/swagger/index.html` returns 200 and `/swagger/v1/swagger.json` returns 200.

**Result:** Verified. Build passed. In Development, `/swagger/index.html` and `/swagger/v1/swagger.json` both returned HTTP 200. Port depends on your launch profile. The test used `--urls http://localhost:5199`, so use the port your profile shows.


---

## 7. Step: Add Exception Logging And Problem Details

**What this step does:** Makes every error response a standard JSON body, and logs every exception and every request with Serilog.

**Files changed:** `Program.cs` only.

**Why:** Without this, an unhandled exception returns an HTML or empty error page, and the client (React, later Swagger) gets a shape it cannot parse. The exception may also be logged without the request context. Problem Details (RFC 9457) is the standard JSON error shape ASP.NET Core uses.

**Concepts for a JR developer:**

- **Middleware pipeline:** Each `app.Use...` line wraps the next one. A request enters at the top and the response leaves through the same layers. Order matters.
- **Problem Details:** A JSON error body with `type`, `title`, `status`, and `traceId`. The `traceId` links the response to its log entry.
- **`UseExceptionHandler`:** Catches an exception thrown by any endpoint, returns a Problem Details response with status 500, and logs the exception.
- **`UseSerilogRequestLogging`:** Writes one line per request (method, path, status, time). It goes first so it sees the final status code.

**How:**

In `Program.cs`, add `AddProblemDetails` to the services and the middleware lines after `var app = builder.Build();`:

```csharp
// Standard JSON error bodies (RFC 9457) for unhandled exceptions and error status codes.
builder.Services.AddProblemDetails();

var app = builder.Build();

// One line per request (method, path, status, timing) via Serilog.
app.UseSerilogRequestLogging();

// Turn unhandled exceptions into a Problem Details response and log them.
app.UseExceptionHandler();
app.UseStatusCodePages();
```

`UseStatusCodePages` gives 404 and other error codes the same JSON shape. Keep these lines above `UseSwagger` and above `MapControllers`.

**Expected result:** A request that throws returns HTTP 500 with JSON containing `type`, `title`, `status`, and `traceId`. The exception is logged once with a stack trace. An unknown route returns 404 as Problem Details.

**Verification (temporary, do not commit):** Add a controller that throws, run the API, call it with `curl`, then delete the controller. The test used this action:

```csharp
[HttpGet]
public IActionResult Get() => throw new InvalidOperationException("temp test exception");
```

**Result:** Verified. The throwing route returned HTTP 500 with Problem Details JSON. The exception appeared once in `logs/`, and an unknown route returned 404 with a request log line. The temporary controller was removed.

---

## 8. Step: Add The SQL Server Connection (EF Core)

**What this step does:** Adds EF Core to Infrastructure, defines `AppDbContext`, and reads the connection string from `appsettings.Development.local.json`.

**Files changed:** `CgiEnterprise.Infrastructure.csproj` (packages), `Persistence/AppDbContext.cs` (created), `DependencyInjection.cs` (created), `Program.cs` (registration), `appsettings.Development.local.json` (created, not committed).

**Why:** The owner prefers EF Core used directly, without a generic repository (handoff). The password is kept out of source control (handoff).

**How:**

1. Add the EF Core SQL Server provider to Infrastructure:

```bash
cd /Users/maiello/Dev/CgiEnterprise/src/CgiEnterprise.Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 11.0.0
```

2. Create `Persistence/AppDbContext.cs` in Infrastructure. This is the EF Core database session. It is empty until entities are added:

```csharp
using Microsoft.EntityFrameworkCore;

namespace CgiEnterprise.Infrastructure.Persistence;

// The EF Core database session. Entities and DbSets are added in later steps.
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
```

3. Create `DependencyInjection.cs` in Infrastructure. It reads the connection string and registers the context. Nothing connects to the database until a request uses it:

```csharp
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

        return services;
    }
}
```

4. Create `appsettings.Development.local.json` in the Api project. It is Git-ignored. Replace `YOUR_PASSWORD` with the real password on your machine only. Never paste the real password into a doc or commit.

```json
{
  "ConnectionStrings": {
    "CgiEnterprise": "Data Source=tcp:10.0.0.168,1433;Initial Catalog=k2cosd;User ID=maiello;Password=YOUR_PASSWORD;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
  }
}
```

**Expected result:** `dotnet build` passes with 0 errors. The API starts in Development and `/swagger/index.html` returns 200. Database reachability is checked in step 10 (health endpoint).

**Result:** Verified. Build passed with 0 errors. The API started in Development and Swagger returned 200. The local file is Git-ignored, and the password does not appear in any tracked file. The loader line is required because `.local.json` is not auto-loaded.

---

## 9. Step: Health Use Case Through All Layers

**What this step does:** Adds `GetDatabaseHealthUseCase`. It asks `IDatabaseHealthChecker` whether the database responds. Infrastructure implements the checker with EF Core.

**Files changed:** Application (`Health/IDatabaseHealthChecker.cs`, `Health/GetDatabaseHealthUseCase.cs`, `DependencyInjection.cs`). Infrastructure (`Health/DatabaseHealthChecker.cs`, `DependencyInjection.cs`).

**Why:** The handoff requires Use Cases. Application defines what it needs (an interface). Infrastructure supplies it. Application never references EF Core, so the dependency direction stays correct. In .NET terms, this is the same as a service interface in a Core project with its implementation in a Data project.

**How:**

1. Application defines the contract and Use Case. The interface returns a small record:

```csharp
public interface IDatabaseHealthChecker
{
    Task<DatabaseHealthResult> CheckAsync(CancellationToken cancellationToken);
}

public sealed record DatabaseHealthResult(bool IsHealthy, string DatabaseName);
```

2. The Use Case is a thin class that calls the checker. It holds the business question ("is the database reachable?") and keeps EF Core out:

```csharp
public sealed class GetDatabaseHealthUseCase(IDatabaseHealthChecker checker)
{
    public Task<DatabaseHealthResult> ExecuteAsync(CancellationToken cancellationToken) =>
        checker.CheckAsync(cancellationToken);
}
```

3. Application's `DependencyInjection.cs` registers the Use Case. It is called from Program.cs in step 10:

```csharp
public static IServiceCollection AddApplication(this IServiceCollection services)
{
    services.AddScoped<GetDatabaseHealthUseCase>();
    return services;
}
```

4. Infrastructure implements the checker with EF Core. `CanConnectAsync` opens a connection and closes it. It returns `false` instead of throwing when the server is unreachable:

```csharp
public sealed class DatabaseHealthChecker(AppDbContext db) : IDatabaseHealthChecker
{
    public async Task<DatabaseHealthResult> CheckAsync(CancellationToken cancellationToken)
    {
        var canConnect = await db.Database.CanConnectAsync(cancellationToken);
        return new DatabaseHealthResult(canConnect, db.Database.GetDbConnection().Database);
    }
}
```

5. `AddInfrastructure` registers the checker next to the DbContext: `services.AddScoped<IDatabaseHealthChecker, DatabaseHealthChecker>();`

**Expected result:** `dotnet build CgiEnterprise.slnx` passes with 0 errors and 0 warnings.

**Result:** Verified. The solution builds with 0 errors and 0 warnings. The Use Case is reachable from the Api layer through the interface. The checker is not yet called. Step 10 adds that call.

---

## 10. Step: Expose The Health Endpoint

**What this step does:** Adds `HealthController` at `GET /api/health`. It calls the Use Case and returns JSON.

**Files changed:** `Controllers/HealthController.cs` (created), `Program.cs` (`AddControllers`, `MapControllers`, `AddApplication` registration).

**Why:** The controller stays thin. It only translates HTTP to the Use Case and back. The `/api` prefix matches the proxy from doc 02.

**Expected result:** `curl -k https://localhost:7116/api/health` returns `{"isHealthy":true,...}` when the database is reachable.

**Result:** Code builds with 0 errors and 0 warnings. `GET /api/health` returns `{"isHealthy": true, "databaseName": "k2cosd"}` when the database login succeeds. Verified on the owner's machine. Earlier attempts returned HTTP 503 because the login failed. Section 12 covers that case.

---

## 11. Verification

| Check | Command or action | Expected result | Verified |
|---|---|---|---|
| Build | `dotnet build CgiEnterprise.slnx` | `Build succeeded`, 0 errors | Yes (0 warnings, 0 errors) |
| API starts | `dotnet run --project src/CgiEnterprise.Api` | Listening on `https://localhost:7116` | Yes (owner, HTTPS profile) |
| Swagger UI | Open `https://localhost:7116/swagger` | Swagger page with the `health` endpoint | Yes (HTTP 200) |
| Health endpoint | `curl -k https://localhost:7116/api/health` | JSON with `isHealthy: true` | Yes (owner) |
| Log file | `ls src/CgiEnterprise.Api/logs/` | One `api-YYYYMMDD.log` file per day with request lines | Yes (files present) |
| Error response | Stop the database or use a wrong password, then call `/api/health` | Problem Details JSON, and the error appears in the log | Not yet verified |
| Git ignores | `git check-ignore -v src/CgiEnterprise.Api/logs/ src/CgiEnterprise.Api/appsettings.Development.local.json` | Both paths are ignored | Yes |

**Note:** The log folder is created inside the API project (`src/CgiEnterprise.Api/logs/`), because the app writes relative to its project folder.

---

## 12. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| `Login failed for user 'maiello'` | Wrong password in the local file | Check `appsettings.Development.local.json`. Do not commit it. |
| `A network-related or instance-specific error` | SQL Server not reachable from this Mac | Run the network check in section 4. Confirm VPN or network access. (Not yet verified.) |
| Swagger page is blank or 404 | `UseSwagger` not in the pipeline, or not in Development | Check `Program.cs` and `ASPNETCORE_ENVIRONMENT`. |
| Certificate error with `curl` | Local HTTPS certificate not trusted | Use `curl -k` for local tests, or run `dotnet dev-certs https --trust`. |
| `write EPROTO ... WRONG_VERSION_NUMBER` | An `https://` request sent to the plain HTTP port `5141` | Use `http://localhost:5141` for HTTP, or `https://localhost:7116` for HTTPS. |
| `No route to host` (error 10065) from the app, but `nc -vz 10.0.0.168 1433` works in Terminal | macOS network state for the app process, not the route or the server | Restart the app. If it persists, reset the Wi‑Fi interface (`sudo ifconfig en0 down && sudo ifconfig en0 up`) or restart `mDNSResponder`. A reboot cleared it on the owner's Mac. |

---

## 13. Owner Decisions

| # | Decision | Options | Status |
|---|---|---|---|
| 1 | Swagger UI package | Swashbuckle.AspNetCore 11.0.1 (chosen) / Scalar with built-in OpenAPI | Decided: Swashbuckle |
| 2 | Local database password storage | `appsettings.Development.local.json` (chosen) / `dotnet user-secrets` | Decided: local file. Note: the password is plain text on disk, outside Git. |
| 3 | Health-check Use Case in this document | Yes (chosen) / No | Decided: Yes |

---

## 14. Source Control

**Commit:**

- All changed `.cs` and `.csproj` files.
- `appsettings.json` (no secrets).
- `.gitignore` changes.

**Do not commit:**

- `appsettings.Development.local.json` (contains the password). Already ignored by the root `.gitignore`.
- `logs/`. Added to `.gitignore` in step 5.
- `bin/` and `obj/` (already ignored).

Commits are made only after the owner reviews the changes.

---

## 15. Completion Checklist

- [x] Step 5: Serilog writes to console and `logs/` (log files present under `src/CgiEnterprise.Api/logs/`).
- [x] Step 6: Swagger UI loads at `/swagger` (HTTP 200).
- [ ] Step 7: Errors return Problem Details JSON and are logged. (Error-response check not yet run.)
- [x] Step 8: EF Core connects using the local connection string.
- [x] Step 9: Health Use Case compiles across Application and Infrastructure.
- [x] Step 10: `GET /api/health` returns JSON (`isHealthy: true`).
- [ ] Verification (section 11) passes. (Error-response row still open.)
- [ ] Source control (section 14) reviewed.
- [ ] Owner walkthrough complete. Status changed to Complete in the documentation index.
