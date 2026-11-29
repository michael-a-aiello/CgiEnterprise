# 04 - Identity And Authentication

**Navigation:** [Documentation Index](../README.md) | [Documentation Standard](../Documentation-Standard.md) | [Master Handoff](../CgiEnterprise_Master_Handoff_For_Claude.md) | Previous: [03-Backend-Foundation](03-Backend-Foundation.md) | Next: 05 Foundation Validation (planned)

| Field | Value |
|---|---|
| Document | 04-Identity-And-Authentication |
| Scope | ASP.NET Identity on the existing `k2cosd` tables, cookie sign-in, sign-out, and the current-user endpoint |
| Out of scope | Windows Authentication (deferred, see Owner Decisions), user administration screens, role-based feature rules, end-to-end validation (05) |
| Status | Draft, awaiting owner walkthrough |

---

## 1. Purpose

When this document is complete, the API can:

- Check a user name and password against the existing `AspNetUsers` table.
- Send the browser an HTTP-only cookie after a successful sign-in.
- Read that cookie on later requests and return the signed-in user from `GET api/auth/me`, including roles.
- Sign the user out with `POST api/auth/logout`.
- Return `401 Unauthorized` (not a redirect) to any request without a valid cookie.

No existing data changes. No migration runs against `k2cosd`.

### 1.1 Files created or changed by this document

| File | Step | Action |
|---|---|---|
| `src/CgiEnterprise.Infrastructure/CgiEnterprise.Infrastructure.csproj` | 4.1 | Changed (package added by `dotnet add`) |
| `src/CgiEnterprise.Infrastructure/Persistence/AppDbContext.cs` | 4.2 | Changed (inherits `IdentityDbContext`) |
| `src/CgiEnterprise.Infrastructure/DependencyInjection.cs` | 4.3 | Changed (Identity registered) |
| `src/CgiEnterprise.Infrastructure/Auth/IdentityAuthGateway.cs` | 4.3 | Created |
| `src/CgiEnterprise.Api/Program.cs` | 4.4 | Changed (cookie rules, pipeline, current-user registration) |
| `src/CgiEnterprise.Api/Auth/HttpCurrentUser.cs` | 4.4 | Created |
| `src/CgiEnterprise.Application/Auth/ICurrentUser.cs` | 4.5 | Created |
| `src/CgiEnterprise.Application/Auth/CurrentUserResult.cs` | 4.5 | Created |
| `src/CgiEnterprise.Application/Auth/IAuthGateway.cs` | 4.5 | Created |
| `src/CgiEnterprise.Application/Auth/SignInUseCase.cs` | 4.5 | Created |
| `src/CgiEnterprise.Application/Auth/SignOutUseCase.cs` | 4.5 | Created |
| `src/CgiEnterprise.Application/Auth/GetCurrentUserUseCase.cs` | 4.5 | Created |
| `src/CgiEnterprise.Application/DependencyInjection.cs` | 4.5 | Changed (use cases registered) |
| `src/CgiEnterprise.Api/Controllers/AuthController.cs` | 4.6 | Created |

Not changed: `HealthController.cs`, `DatabaseHealthChecker.cs`, `appsettings.Development.local.json`. Health stays anonymous because this document does not add a global "require login" rule.

---

## 2. Why These Choices

| Choice | Reason | Familiar .NET equivalent |
|---|---|---|
| ASP.NET Identity on the existing tables | `k2cosd` already has users and admins in the standard `AspNetUsers`, `AspNetRoles`, and `AspNetUserRoles` tables. Mapping to them keeps every account, so nobody is reset. | Identity in an MVC app |
| No migration on `k2cosd` | A migration changes a shared database. The existing tables already match Identity's defaults, so we only map them. | Not running `Update-Database` on a shared database |
| Cookie session (not JWT) | The browser sends the cookie automatically. The Vite proxy (document 02) keeps the browser on one origin, so no CORS setup is needed. JavaScript cannot read an HTTP-only cookie. | `.AspNetCore.Cookies` in MVC |
| `401` instead of a login redirect | An API has no login page. The React app with React Router decides what to show. | Returning 401 from a Web API controller |
| Password check in Infrastructure, rules in Application | `SignInManager` is an ASP.NET Identity type, so it stays in Infrastructure. Application only sees `IAuthGateway`, a plain interface. | Repository pattern around `UserManager` |
| Current user read in Api | The current user comes from `HttpContext`, which only exists in the HTTP layer. Api is the composition root (document 01), so it provides the implementation. | `IHttpContextAccessor` in a service |
| Login response builds the user itself | The sign-in writes the cookie to the response. `HttpContext.User` stays anonymous until the next request, so reading it right after login would return nothing. | Returning the claims you just issued |
| Windows Authentication deferred | It only works on domain-joined Windows. You develop on macOS. The `ICurrentUser` interface is the seam for it later. | Windows auth in an intranet MVC app |

---

## 3. Concepts For A .NET Developer

- **Identity tables:** the tables that store users, roles, and password hashes. Identity reads and writes them through EF Core.
- **`UserManager<IdentityUser>`:** finds users, reads roles, and changes passwords. Like a service over the user table.
- **`SignInManager<IdentityUser>`:** checks a password, handles lockout, and writes the cookie. It is what `AddDefaultIdentity` gives MVC apps.
- **Password hash:** the database stores a hash, not the password. The `AQAAAA` prefix means the ASP.NET Identity V3 format. Step 4.7 checks this.
- **Claims:** facts stored in the cookie, such as user id (`NameIdentifier`), name, and role. Your code reads them from `User.Claims`.
- **`SameSite=Lax`:** the browser does not send the cookie on most cross-site POST requests. This is the main protection against cross-site request forgery for a cookie API.
- **`ICurrentUser`:** a small interface in Application. It hides the HTTP details from Use Cases.

---

## 4. Prerequisites

| Requirement | Check | Status |
|---|---|---|
| Documents 01 to 03 complete | Status in [the index](../README.md) | Done |
| Database reachable | `curl -i https://localhost:7116/api/health` returns `200` with `"isHealthy": true` | Verified in document 03 |
| API runs with the `https` launch profile | Run from Rider, or `dotnet run --project src/CgiEnterprise.Api --launch-profile https` | Verified in document 03 |
| Existing password hashes use the V3 format | Step 4.7 query returns one group, `AQAAAA` | Verified by owner: 116 rows, all `AQAAAA` |

If any requirement is not met, stop and fix it first. Do not continue with this document.

---

## 5. Steps

Run each step in order. Each step ends with a build, so errors appear one step at a time.

### 4.1 Step: Add The Identity Package To Infrastructure

**What this step does:** adds the ASP.NET Identity Entity Framework Core package to the Infrastructure project.

**Files changed:** `CgiEnterprise.Infrastructure.csproj` (changed by `dotnet add`).

**Why:** Infrastructure owns the database and EF Core mapping. The Identity store (the code that reads `AspNetUsers`) belongs in the same project. Api and Application do not need this package directly.

**How:**

1. Open Terminal at the repository root (`/Users/maiello/Dev/CgiEnterprise`).
2. Add the package:

   ```bash
   dotnet add src/CgiEnterprise.Infrastructure package Microsoft.AspNetCore.Identity.EntityFrameworkCore
   ```

3. Check the version. The Identity package should have the same major version as the `Microsoft.EntityFrameworkCore.SqlServer` package already in the project (`11.0.0`):

   ```bash
   dotnet list src/CgiEnterprise.Infrastructure package
   ```

4. If the Identity major version is not `11`, stop and tell the owner. Do not pin an older version yourself.
5. Build:

   ```bash
   dotnet build CgiEnterprise.slnx
   ```

**Expected result:** the `.csproj` lists `Microsoft.AspNetCore.Identity.EntityFrameworkCore` at version 11.x. The build reports `0 Error(s)`.

**Result:** not yet verified.

---

### 4.2 Step: Make AppDbContext An Identity Context

**What this step does:** changes `AppDbContext` so EF Core knows the Identity tables.

**Files changed:** `src/CgiEnterprise.Infrastructure/Persistence/AppDbContext.cs` (changed). The file is in `Persistence`, the same folder as today. Document 03 placed it there.

**Why:** `IdentityDbContext` already maps the default Identity table names (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, and so on) and the matching C# types. The `k2cosd` tables use those default names, so no renaming is needed. Adding `base.OnModelCreating` is not required in this class because we do not override `OnModelCreating`.

**How:**

1. Replace the entire contents of `AppDbContext.cs` with this:

   ```csharp
   using Microsoft.AspNetCore.Identity;
   using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
   using Microsoft.EntityFrameworkCore;

   namespace CgiEnterprise.Infrastructure.Persistence;

   public class AppDbContext(DbContextOptions<AppDbContext> options)
       : IdentityDbContext<IdentityUser, IdentityRole, string>(options)
   {
   }
   ```

2. The three type arguments are: the user type (`IdentityUser`), the role type (`IdentityRole`), and the key type (`string`). The key is `string` because K2 stores user ids as text (`nvarchar(450)`). Step 4.7 confirms this.
3. Do not add a migration. Do not call `Database.Migrate()` or `Database.EnsureCreated()`.

**Expected result:** the project builds. Nothing connects to the database.

**Result:** not yet verified.

---

### 4.3 Step: Register Identity And The Gateway In Infrastructure

**What this step does:** registers the Identity services, the password and lockout rules, and the sign-in gateway.

**Files changed:**
- `src/CgiEnterprise.Infrastructure/DependencyInjection.cs` (changed).
- `src/CgiEnterprise.Infrastructure/Auth/IdentityAuthGateway.cs` (created).

**Why:** Identity needs a user manager, a sign-in manager, and a password hasher. `AddIdentity` registers all of them. The gateway is the one class that uses `SignInManager`, so Application never sees Identity types.

**How:**

1. Replace the entire contents of `DependencyInjection.cs` with this. The only changes are the new `using` lines, the `AddIdentity` block, and the gateway registration:

   ```csharp
   using CgiEnterprise.Application.Auth;
   using CgiEnterprise.Application.Health;
   using CgiEnterprise.Infrastructure.Auth;
   using CgiEnterprise.Infrastructure.Health;
   using CgiEnterprise.Infrastructure.Persistence;
   using Microsoft.AspNetCore.Identity;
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

           services.AddIdentity<IdentityUser, IdentityRole>(options =>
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
               })
               .AddEntityFrameworkStores<AppDbContext>();

           services.AddScoped<IDatabaseHealthChecker, DatabaseHealthChecker>();
           services.AddScoped<IAuthGateway, IdentityAuthGateway>();

           return services;
       }
   }
   ```

   These password, lockout, and user-name values come from the legacy K2 app (Owner Decisions, item 4). Copy them exactly.

2. Create `src/CgiEnterprise.Infrastructure/Auth/IdentityAuthGateway.cs` with this content:

   ```csharp
   using CgiEnterprise.Application.Auth;
   using Microsoft.AspNetCore.Identity;

   namespace CgiEnterprise.Infrastructure.Auth;

   public sealed class IdentityAuthGateway(SignInManager<IdentityUser> signInManager) : IAuthGateway
   {
       public async Task<CurrentUserResult?> PasswordSignInAsync(string userName, string password)
       {
           // lockoutOnFailure: true counts bad passwords and locks the account after 5 failures.
           // isPersistent: true keeps the cookie after the browser closes, up to ExpireTimeSpan (see Owner Decisions, item 6).
           SignInResult result = await signInManager.PasswordSignInAsync(
               userName, password, isPersistent: true, lockoutOnFailure: true);

           if (!result.Succeeded)
           {
               return null;
           }

           IdentityUser user = await signInManager.UserManager.FindByNameAsync(userName)
                               ?? throw new InvalidOperationException($"User '{userName}' disappeared after sign-in.");

           IList<string> roles = await signInManager.UserManager.GetRolesAsync(user);

           return new CurrentUserResult(user.Id, user.UserName ?? userName, roles.ToList());
       }

       public Task SignOutAsync() => signInManager.SignOutAsync();
   }
   ```

   The gateway returns `null` for both a wrong password and a locked account. This keeps the message the same, so the API does not reveal which case happened.

3. Build the solution. `IdentityAuthGateway` depends on `CurrentUserResult` and `IAuthGateway`, which are created in step 4.5. The build will fail with missing types until step 4.5 is done. This is expected. Continue to step 4.4 and 4.5 before you build.

**Expected result (after step 4.5):** the Infrastructure project builds.

**Result:** not yet verified.

---

### 4.4 Step: Configure Cookie Rules And The Pipeline In Api

**What this step does:** sets the cookie name and rules, changes the "not signed in" response to `401`, turns on authentication in the request pipeline, and registers the current-user reader.

**Files changed:**
- `src/CgiEnterprise.Api/Program.cs` (changed).
- `src/CgiEnterprise.Api/Auth/HttpCurrentUser.cs` (created).

**Why:** Identity's default cookie setup redirects to `/Account/Login` for anonymous requests. A Web API must return a status code instead. The pipeline must call `UseAuthentication` before `UseAuthorization`, or `[Authorize]` cannot read the cookie. The current-user reader lives here because it needs `HttpContext`.

**How:**

1. Create `src/CgiEnterprise.Api/Auth/HttpCurrentUser.cs` with this content:

   ```csharp
   using System.Security.Claims;
   using CgiEnterprise.Application.Auth;

   namespace CgiEnterprise.Api.Auth;

   public sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
   {
       private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

       public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

       public string? UserId => Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

       public string? UserName => Principal?.Identity?.Name;

       public IReadOnlyList<string> Roles =>
           Principal?.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToList() ?? [];
   }
   ```

   Each property reads the current request's `ClaimsPrincipal` from the cookie. This is why `ICurrentUser` can be a plain interface in Application.

2. Replace the entire contents of `Program.cs` with this. The new parts are the `using` lines, the `AddHttpContextAccessor` and `ICurrentUser` registrations, the `ConfigureApplicationCookie` block, and `UseAuthentication()`:

   ```csharp
   using CgiEnterprise.Api.Auth;
   using CgiEnterprise.Application;
   using CgiEnterprise.Application.Auth;
   using CgiEnterprise.Infrastructure;
   using Serilog;

   WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

   if (builder.Environment.IsDevelopment())
   {
       builder.Configuration.AddJsonFile("appsettings.Development.local.json", optional: true, reloadOnChange: true);
   }

   builder.Host.UseSerilog((context, configuration) =>
       configuration.ReadFrom.Configuration(context.Configuration));

   builder.Services.AddControllers();
   builder.Services.AddEndpointsApiExplorer();
   builder.Services.AddSwaggerGen();
   builder.Services.AddProblemDetails();

   builder.Services.AddApplication();
   builder.Services.AddInfrastructure(builder.Configuration);

   builder.Services.AddHttpContextAccessor();
   builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();

   builder.Services.ConfigureApplicationCookie(options =>
   {
       options.Cookie.Name = "CgiEnterprise.Auth";
       options.Cookie.HttpOnly = true;
       options.Cookie.SameSite = SameSiteMode.Lax;
       options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

       options.ExpireTimeSpan = TimeSpan.FromHours(12);
       options.SlidingExpiration = true;

       // An API has no login page. Return a status code instead of a redirect.
       options.Events.OnRedirectToLogin = context =>
       {
           context.Response.StatusCode = StatusCodes.Status401Unauthorized;
           return Task.CompletedTask;
       };
       options.Events.OnRedirectToAccessDenied = context =>
       {
           context.Response.StatusCode = StatusCodes.Status403Forbidden;
           return Task.CompletedTask;
       };
   });

   WebApplication app = builder.Build();

   app.UseSerilogRequestLogging();

   app.UseExceptionHandler();
   app.UseStatusCodePages();

   if (app.Environment.IsDevelopment())
   {
       app.UseSwagger();
       app.UseSwaggerUI();
   }

   app.UseHttpsRedirection();

   app.UseAuthentication();
   app.UseAuthorization();

   app.MapControllers();

   app.Run();
   ```

   `CookieSecurePolicy.Always` means the browser sends the cookie only over HTTPS. Use the `https` launch profile. The `http` profile on port 5141 will not receive or send this cookie.

3. Do not add a global "require login" policy. Health stays anonymous, and only controllers marked `[Authorize]` need a cookie.

**Expected result (after step 4.5 and 4.6):** the Api project builds. `GET /api/health` still works without a cookie.

**Result:** not yet verified.

---

### 4.5 Step: Add The Application Auth Use Cases

**What this step does:** adds the sign-in, sign-out, and current-user Use Cases, plus the interfaces they depend on.

**Files changed:**
- Created in `src/CgiEnterprise.Application/Auth/`: `ICurrentUser.cs`, `CurrentUserResult.cs`, `IAuthGateway.cs`, `SignInUseCase.cs`, `SignOutUseCase.cs`, `GetCurrentUserUseCase.cs`.
- Changed: `src/CgiEnterprise.Application/DependencyInjection.cs`.

**Why:** the rules for "who may sign in" and "who is the current user" belong in Application. Application cannot reference `SignInManager` or `HttpContext`. So it defines two interfaces (`IAuthGateway` and `ICurrentUser`) and Infrastructure and Api provide the implementations. This matches the pattern in the health feature (`IDatabaseHealthChecker`).

**How:**

1. Create `src/CgiEnterprise.Application/Auth/ICurrentUser.cs`:

   ```csharp
   namespace CgiEnterprise.Application.Auth;

   public interface ICurrentUser
   {
       bool IsAuthenticated { get; }
       string? UserId { get; }
       string? UserName { get; }
       IReadOnlyList<string> Roles { get; }
   }
   ```

2. Create `src/CgiEnterprise.Application/Auth/CurrentUserResult.cs`. This is the shape the API returns:

   ```csharp
   namespace CgiEnterprise.Application.Auth;

   public sealed record CurrentUserResult(string Id, string UserName, IReadOnlyList<string> Roles);
   ```

3. Create `src/CgiEnterprise.Application/Auth/IAuthGateway.cs`:

   ```csharp
   namespace CgiEnterprise.Application.Auth;

   public interface IAuthGateway
   {
       // Returns the signed-in user, or null when the password is wrong or the account is locked.
       Task<CurrentUserResult?> PasswordSignInAsync(string userName, string password);

       Task SignOutAsync();
   }
   ```

4. Create `src/CgiEnterprise.Application/Auth/SignInUseCase.cs`:

   ```csharp
   namespace CgiEnterprise.Application.Auth;

   public sealed class SignInUseCase(IAuthGateway gateway)
   {
       public Task<CurrentUserResult?> ExecuteAsync(string userName, string password) =>
           gateway.PasswordSignInAsync(userName, password);
   }
   ```

5. Create `src/CgiEnterprise.Application/Auth/SignOutUseCase.cs`:

   ```csharp
   namespace CgiEnterprise.Application.Auth;

   public sealed class SignOutUseCase(IAuthGateway gateway)
   {
       public Task ExecuteAsync() => gateway.SignOutAsync();
   }
   ```

6. Create `src/CgiEnterprise.Application/Auth/GetCurrentUserUseCase.cs`:

   ```csharp
   namespace CgiEnterprise.Application.Auth;

   public sealed class GetCurrentUserUseCase(ICurrentUser currentUser)
   {
       public CurrentUserResult? Execute()
       {
           if (!currentUser.IsAuthenticated || currentUser.UserId is null || currentUser.UserName is null)
           {
               return null;
           }

           return new CurrentUserResult(currentUser.UserId, currentUser.UserName, currentUser.Roles);
       }
   }
   ```

7. Replace the entire contents of `src/CgiEnterprise.Application/DependencyInjection.cs` with this:

   ```csharp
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
   ```

8. Build:

   ```bash
   dotnet build CgiEnterprise.slnx
   ```

**Expected result:** the solution builds with `0 Error(s)`. Steps 4.3 and 4.4 compile after this step.

**Result:** not yet verified.

---

### 4.6 Step: Add The Auth Controller

**What this step does:** adds `AuthController` with three endpoints: sign in, sign out, and current user.

**Files changed:** `src/CgiEnterprise.Api/Controllers/AuthController.cs` (created).

**Why:** the React app calls these routes. The controller only translates HTTP into Use Case calls. It holds no rules.

**How:**

1. Create `src/CgiEnterprise.Api/Controllers/AuthController.cs`:

   ```csharp
   using CgiEnterprise.Application.Auth;
   using Microsoft.AspNetCore.Authorization;
   using Microsoft.AspNetCore.Mvc;

   namespace CgiEnterprise.Api.Controllers;

   // Request body for POST api/auth/login. ASP.NET Core maps the JSON camelCase names to these properties.
   public sealed record LoginRequest(string UserName, string Password);

   [ApiController]
   [Route("api/[controller]")]
   public class AuthController(
       SignInUseCase signIn,
       SignOutUseCase signOut,
       GetCurrentUserUseCase getCurrentUser) : ControllerBase
   {
       [HttpPost("login")]
       [AllowAnonymous]
       public async Task<ActionResult<CurrentUserResult>> Login([FromBody] LoginRequest request)
       {
           CurrentUserResult? user = await signIn.ExecuteAsync(request.UserName, request.Password);

           if (user is null)
           {
               return Problem(title: "Invalid user name or password.", statusCode: StatusCodes.Status401Unauthorized);
           }

           return Ok(user);
       }

       [HttpPost("logout")]
       [Authorize]
       public async Task<IActionResult> Logout()
       {
           await signOut.ExecuteAsync();
           return NoContent();
       }

       [HttpGet("me")]
       [Authorize]
       public ActionResult<CurrentUserResult> Me()
       {
           CurrentUserResult? user = getCurrentUser.Execute();

           return user is null ? Unauthorized() : Ok(user);
       }
   }
   ```

2. Build:

   ```bash
   dotnet build CgiEnterprise.slnx
   ```

3. Start the API with the `https` profile and open Swagger at `https://localhost:7116/swagger`. The three `api/auth` routes should be listed.

**Expected result:** the build succeeds. Swagger lists `POST /api/auth/login`, `POST /api/auth/logout`, and `GET /api/auth/me`.

**Result:** not yet verified.

---

### 4.7 Step: Check The Existing Identity Table Columns

**What this step does:** compares the real `k2cosd` Identity tables with what the code expects. This step only reads. It changes nothing.

**Files changed:** none.

**Why:** EF Core does not check the table shape at startup. A mismatch shows up only when a query runs, so we check it before running the API against real data.

**How:**

1. In DataGrip, run:

   ```sql
   SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE
   FROM INFORMATION_SCHEMA.COLUMNS
   WHERE TABLE_NAME IN ('AspNetUsers', 'AspNetRoles', 'AspNetUserRoles')
   ORDER BY TABLE_NAME, ORDINAL_POSITION;
   ```

2. Compare the `AspNetUsers` output with these expected columns. Names must match exactly.

   | Column | Expected type |
   |---|---|
   | `Id` | `nvarchar(450)` |
   | `UserName` | `nvarchar(256)` |
   | `NormalizedUserName` | `nvarchar(256)` |
   | `Email` | `nvarchar(256)` |
   | `NormalizedEmail` | `nvarchar(256)` |
   | `EmailConfirmed` | `bit` |
   | `PasswordHash` | `nvarchar(max)` |
   | `SecurityStamp` | `nvarchar(max)` |
   | `ConcurrencyStamp` | `nvarchar(max)` |
   | `PhoneNumber` | `nvarchar(max)` |
   | `PhoneNumberConfirmed` | `bit` |
   | `TwoFactorEnabled` | `bit` |
   | `LockoutEnd` | `datetimeoffset` |
   | `LockoutEnabled` | `bit` |
   | `AccessFailedCount` | `int` |

3. `AspNetRoles` must have `Id`, `Name`, `NormalizedName`, and `ConcurrencyStamp`. `AspNetUserRoles` must have `UserId` and `RoleId`.

4. If a column is missing, has a different type, or the table is named differently, **stop and tell the owner**. Do not change the database or the mapping yourself. The fix depends on the real schema.

**Expected result:** every expected column appears with the expected type. Any difference is reported to the owner before step 4.8.

**Result:** not yet verified.

---

### 4.8 Step: Build And Smoke-Test The Endpoints

**What this step does:** runs the API and checks sign-in, the current user, and sign-out with real HTTP calls.

**Files changed:** none. A temporary cookie file is created in `/tmp` and deleted at the end.

**Why:** the build proves the code compiles. Only a real login proves the password check, the cookie, and the `401` behavior work together.

**How:**

1. Build the solution:

   ```bash
   dotnet build CgiEnterprise.slnx
   ```

2. Start the API with the `https` profile and keep it running:

   ```bash
   dotnet run --project src/CgiEnterprise.Api --launch-profile https
   ```

3. In a second Terminal window, run each command. The expected results are in the Verification section.

   a. No cookie. Expect `401`:

   ```bash
   curl -i https://localhost:7116/api/auth/me
   ```

   b. Sign in. Replace the placeholders with a real K2 user name and password. Do not paste the password anywhere shared. The cookie is saved to `/tmp/k2-cookies.txt`:

   ```bash
   curl -i -c /tmp/k2-cookies.txt -H "Content-Type: application/json" \
     -d '{"userName":"<your user name>","password":"<your password>"}' \
     https://localhost:7116/api/auth/login
   ```

   c. Current user with the cookie. Expect `200`:

   ```bash
   curl -i -b /tmp/k2-cookies.txt https://localhost:7116/api/auth/me
   ```

   d. Sign out. `-c` and `-b` both use the same file, so the cookie is cleared in the file:

   ```bash
   curl -i -b /tmp/k2-cookies.txt -c /tmp/k2-cookies.txt -X POST https://localhost:7116/api/auth/logout
   ```

   e. Current user after sign-out. Expect `401`:

   ```bash
   curl -i -b /tmp/k2-cookies.txt https://localhost:7116/api/auth/me
   ```

   f. Health still works without a cookie. Expect `200`:

   ```bash
   curl -i https://localhost:7116/api/health
   ```

4. Delete the cookie file:

   ```bash
   rm /tmp/k2-cookies.txt
   ```

5. Stop the API with `Ctrl+C`.

**Expected result:** every check in the Verification section matches.

**Result:** not yet verified.

---

## 6. Verification

| Check | Command | Expected |
|---|---|---|
| Solution builds | `dotnet build CgiEnterprise.slnx` | `0 Error(s)` |
| Identity tables match | Step 4.7 query | Every expected column present with the expected type |
| `me` without cookie | Step 4.8 (a) | `401` |
| Sign in with a real user | Step 4.8 (b) | `200` with `{"id": ..., "userName": ..., "roles": [...]}` |
| `me` with cookie | Step 4.8 (c) | `200` with the same user |
| Roles returned | Step 4.8 (c) | `roles` lists the user's roles (empty array is valid if the user has none) |
| Sign out | Step 4.8 (d) | `204` |
| `me` after sign out | Step 4.8 (e) | `401` |
| Health without cookie | Step 4.8 (f) | `200` with `"isHealthy": true` |
| Wrong password | Replace the password in (b) with a wrong one | `401` with a Problem Details body |

---

## 7. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| Build error: type `IAuthGateway`, `CurrentUserResult`, or `ICurrentUser` not found | Step 4.5 not finished | Finish step 4.5, then rebuild |
| Build error: `SignInManager` or `IHttpContextAccessor` not found in Infrastructure | The Identity package did not restore, or the framework reference is missing | Check step 4.1. Stop and tell the owner before adding any framework reference |
| `401` for a known user with the right password | Account locked after 5 failed attempts (wait 5 minutes), or the password hash format differs | Wait 5 minutes and retry. If it still fails, re-run step 4.7 hash check |
| Login returns `200`, but `me` returns `401` | Cookie not stored or not sent | Use the `https` launch profile. Check that `/tmp/k2-cookies.txt` contains `CgiEnterprise.Auth` |
| `me` returns `200` with an empty `roles` array | The user has no rows in `AspNetUserRoles` | Check the user's rows in DataGrip. This is a data question, not a code bug |
| `302` redirect to `/Account/Login` | The cookie event handlers in `Program.cs` are missing | Re-check step 4.4 part 2 |
| Runtime error `Invalid column name` on login or `me` | Table shape does not match the mapping | Stop. Compare with step 4.7 and tell the owner |
| `500` on login with a database error | Connection or schema problem | Check `/api/health` first, then step 4.7 |

---

## 8. Owner Decisions

| # | Decision | Options | Status and step |
|---|---|---|---|
| 1 | Auth method | Identity username and password, or Windows Auth now | Approved: Identity now. Windows Auth deferred. Steps 4.1 to 4.6 |
| 2 | Session type | Cookie, or JWT | Approved: cookie. Step 4.4 |
| 3 | Existing passwords | Keep working, or reset | Approved: keep working. Step 4.7 and the step 4.7 hash check |
| 4 | Password and lockout policy | Values from the legacy K2 `IdentityOptions` | Approved. Step 4.3 |
| 5 | Cookie lifetime | 12 hours sliding (legacy K2), or other | Approved: 12 hours, sliding. Step 4.4 |
| 6 | Sign-in persistence | Browser-session cookie (ends when the browser closes), or "remember me" | Approved: remember me (`isPersistent: true`), limited by the 12-hour sliding lifetime. Step 4.3 |
| 7 | Where the current-user reader lives | Api (HTTP layer), or Infrastructure | Design decision, made in this document: Api, because it reads `HttpContext`. Confirm at walkthrough |

---

## 9. Source Control

Commit these files together:

- `src/CgiEnterprise.Infrastructure/CgiEnterprise.Infrastructure.csproj`
- `src/CgiEnterprise.Infrastructure/Persistence/AppDbContext.cs`
- `src/CgiEnterprise.Infrastructure/DependencyInjection.cs`
- `src/CgiEnterprise.Infrastructure/Auth/IdentityAuthGateway.cs`
- `src/CgiEnterprise.Api/Program.cs`
- `src/CgiEnterprise.Api/Auth/HttpCurrentUser.cs`
- `src/CgiEnterprise.Api/Controllers/AuthController.cs`
- `src/CgiEnterprise.Application/Auth/` (all six files)
- `src/CgiEnterprise.Application/DependencyInjection.cs`
- `src/docs/setup/04-Identity-And-Authentication.md`
- `src/docs/README.md` (status update)

Do not commit:

- `src/CgiEnterprise.Api/appsettings.Development.local.json` (already Git-ignored; holds the database password).
- `/tmp/k2-cookies.txt` (outside the repository, but do not copy it into it).

---

## 10. Completion Checklist

- [ ] Step 4.1: Identity package added, version 11.x.
- [ ] Step 4.2: `AppDbContext` inherits `IdentityDbContext<IdentityUser, IdentityRole, string>`.
- [ ] Step 4.3: `AddIdentity` with the K2 password and lockout values; `IdentityAuthGateway` created.
- [ ] Step 4.4: Cookie rules set; `UseAuthentication` before `UseAuthorization`; `HttpCurrentUser` created.
- [ ] Step 4.5: Six Application auth files created; use cases registered.
- [ ] Step 4.6: `AuthController` created with login, logout, and me.
- [ ] Step 4.7: Identity table columns match the expected list.
- [ ] Step 4.8: All Verification checks pass, including sign-in with a real K2 user.
- [ ] Owner Decision 6 implemented (remember me, `isPersistent: true`).
- [ ] Status changed to Complete, and `src/docs/README.md` updated.
