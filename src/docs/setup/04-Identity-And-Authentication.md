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
- Return `401 Unauthorized` (not a redirect) to any `[Authorize]` request without a valid cookie.

No existing data changes. No migration runs against `k2cosd`.

### 1.1 Files created or changed by this document

| File | Step | Action |
|---|---|---|
| `src/CgiEnterprise.Infrastructure/CgiEnterprise.Infrastructure.csproj` | 4.1 | Changed (ASP.NET Core framework reference added) |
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
| Existing password hashes use the V3 format | Step 4.7, item 4 query returns one row, `AQAAAA` | Verified by owner: 116 rows, all `AQAAAA` |

If any requirement is not met, stop and fix it first. Do not continue with this document.

---

## 5. Steps

Run each step in order. Some files already exist as empty templates from section 1.1. In those steps, "Create" means replace the template's whole contents with the code shown.

Do not run a full build during steps 4.1 to 4.4. They depend on types added in step 4.5. The first full build is item 8 of step 4.5.

### 4.1 Step: Add The Identity Package To Infrastructure

**What this step does:** gives the Infrastructure project the ASP.NET Core Identity types and the EF Core Identity store.

**Files changed:** `CgiEnterprise.Infrastructure.csproj` (framework reference and EF Identity package added by hand).

**Why:** Infrastructure owns the database and EF Core mapping. The Identity store (the code that reads `AspNetUsers`) belongs in the same project. Api and Application do not need these references directly. Two references are needed. `Microsoft.AspNetCore.App` (framework) supplies `SignInManager`, `IdentityUser`, and `IdentityRole`. The NuGet package `Microsoft.AspNetCore.Identity.EntityFrameworkCore` supplies `IdentityDbContext`, which is not in the framework.

**How:**

1. Open Terminal at the repository root (`/Users/maiello/Dev/CgiEnterprise`).
2. Add both references to `CgiEnterprise.Infrastructure.csproj`, inside the existing `<Project>` element. Keep `Microsoft.EntityFrameworkCore.SqlServer` from document 03.

   ```xml
   <ItemGroup>
     <PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="11.0.0" />
   </ItemGroup>

   <ItemGroup>
     <FrameworkReference Include="Microsoft.AspNetCore.App" />
   </ItemGroup>
   ```

   If you added the package from the Rider NuGet window and it shows a different version, use `11.0.0` so it matches the .NET 11 SDK.

3. Restore to confirm the project file is valid. Do not build yet, because the build fails until step 4.5 is finished:

   ```bash
   dotnet restore CgiEnterprise.slnx
   ```

**Expected result:** the `.csproj` has the `PackageReference` and the `FrameworkReference`. `dotnet restore` reports no errors. Compile errors such as `SignInManager` not found are expected until step 4.5.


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

**Expected result:** the file matches the code above. Do not build yet. The build is checked at the end of step 4.5. Nothing connects to the database.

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

2. Replace the template contents of `src/CgiEnterprise.Infrastructure/Auth/IdentityAuthGateway.cs` with this:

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

3. Do not build yet. `IdentityAuthGateway` depends on `CurrentUserResult` and `IAuthGateway`, which step 4.5 fills in.

**Expected result (checked at item 8 of step 4.5):** the Infrastructure project builds.

**Result:** not yet verified.

---

### 4.4 Step: Configure Cookie Rules And The Pipeline In Api

**What this step does:** sets the cookie name and rules, changes the "not signed in" response to `401`, turns on authentication in the request pipeline, and registers the current-user reader.

**Files changed:**
- `src/CgiEnterprise.Api/Program.cs` (changed).
- `src/CgiEnterprise.Api/Auth/HttpCurrentUser.cs` (created).

**Why:** Identity's default cookie setup redirects to `/Account/Login` for anonymous requests. A Web API must return a status code instead. The pipeline must call `UseAuthentication` before `UseAuthorization`, or `[Authorize]` cannot read the cookie. The current-user reader lives here because it needs `HttpContext`.

**How:**

1. Replace the template contents of `src/CgiEnterprise.Api/Auth/HttpCurrentUser.cs` with this:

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

**Expected result:** nothing runs yet. The Api project builds only after step 4.5 item 8. The health check (`GET /api/health`) is verified in step 4.8, after the API can start.

**Result:** not yet verified.

---

### 4.5 Step: Add The Application Auth Use Cases

**What this step does:** adds the sign-in, sign-out, and current-user Use Cases, plus the interfaces they depend on.

**Files changed:**
- Template contents replaced in `src/CgiEnterprise.Application/Auth/`: `ICurrentUser.cs`, `CurrentUserResult.cs`, `IAuthGateway.cs`, `SignInUseCase.cs`, `SignOutUseCase.cs`, `GetCurrentUserUseCase.cs`.
- Changed: `src/CgiEnterprise.Application/DependencyInjection.cs`.

**Why:** the rules for "who may sign in" and "who is the current user" belong in Application. Application cannot reference `SignInManager` or `HttpContext`. So it defines two interfaces (`IAuthGateway` and `ICurrentUser`) and Infrastructure and Api provide the implementations. This matches the pattern in the health feature (`IDatabaseHealthChecker`).

**How:**

1. Replace the template contents of `src/CgiEnterprise.Application/Auth/ICurrentUser.cs` with this:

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

2. Replace the template contents of `src/CgiEnterprise.Application/Auth/CurrentUserResult.cs`. This is the shape the API returns:

   ```csharp
   namespace CgiEnterprise.Application.Auth;

   public sealed record CurrentUserResult(string Id, string UserName, IReadOnlyList<string> Roles);
   ```

3. Replace the template contents of `src/CgiEnterprise.Application/Auth/IAuthGateway.cs` with this:

   ```csharp
   namespace CgiEnterprise.Application.Auth;

   public interface IAuthGateway
   {
       // Returns the signed-in user, or null when the password is wrong or the account is locked.
       Task<CurrentUserResult?> PasswordSignInAsync(string userName, string password);

       Task SignOutAsync();
   }
   ```

4. Replace the template contents of `src/CgiEnterprise.Application/Auth/SignInUseCase.cs` with this:

   ```csharp
   namespace CgiEnterprise.Application.Auth;

   public sealed class SignInUseCase(IAuthGateway gateway)
   {
       public Task<CurrentUserResult?> ExecuteAsync(string userName, string password) =>
           gateway.PasswordSignInAsync(userName, password);
   }
   ```

5. Replace the template contents of `src/CgiEnterprise.Application/Auth/SignOutUseCase.cs` with this:

   ```csharp
   namespace CgiEnterprise.Application.Auth;

   public sealed class SignOutUseCase(IAuthGateway gateway)
   {
       public Task ExecuteAsync() => gateway.SignOutAsync();
   }
   ```

6. Replace the template contents of `src/CgiEnterprise.Application/Auth/GetCurrentUserUseCase.cs` with this:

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

8. This is the first full build. Build the solution:

   ```bash
   dotnet build CgiEnterprise.slnx
   ```

**Result:** verified. `dotnet build CgiEnterprise.slnx` reports `0 Error(s)`.

---

### 4.6 Step: Add The Auth Controller

**What this step does:** adds `AuthController` with three endpoints: sign in, sign out, and current user.

**Files changed:** `src/CgiEnterprise.Api/Controllers/AuthController.cs` (created).

**Why:** the React app calls these routes. The controller only translates HTTP into Use Case calls. It holds no rules.

**How:**

1. Replace the template contents of `src/CgiEnterprise.Api/Controllers/AuthController.cs` with this:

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

   The table may have extra columns that K2 added. These are expected and do not break Identity. Identity maps only the columns above, so EF Core ignores the rest. All extras are nullable, so inserts still work:

   | K2 column | Type |
   |---|---|
   | `FirstName` | `nvarchar(128)` |
   | `LastName` | `nvarchar(128)` |
   | `ActiveInd` | `int` |
   | `EnterpriseId` | `nvarchar(60)` |
   | `MemberPsaNumber` | `nvarchar(60)` |
   | `MemberTaxLocation` | `nvarchar(60)` |
   | `PsaSyncEnabledInd` | `int` |
   | `ShortName` | `nvarchar(60)` |

   Mapping these columns is a later decision (Owner Decision 8). Do not add them in this step.

3. `AspNetRoles` must have `Id`, `Name`, `NormalizedName`, and `ConcurrencyStamp`. `AspNetUserRoles` must have `UserId` and `RoleId`.

4. Check the password hash format. Every row must start with `AQAAAA` (ASP.NET Identity V3):

   ```sql
   SELECT LEFT(PasswordHash, 6) AS HashPrefix, COUNT(*) AS Users
   FROM AspNetUsers
   GROUP BY LEFT(PasswordHash, 6);
   ```

5. If a column is missing, has a different type, or the table is named differently, **stop and tell the owner**. Do not change the database or the mapping yourself. The fix depends on the real schema.

**Expected result:** every expected column appears with the expected type (item 2). The hash query returns one row, `AQAAAA`. Any difference is reported to the owner before step 4.8.

**Result:** verified. Column check passes (Identity columns match; the eight K2 extras are expected). Hash check returns one row, `AQAAAA`, 116 users.

---

### 4.8 Step: Build And Smoke-Test The Endpoints

**What this step does:** runs the API and checks sign-in, the current user, and sign-out in Swagger.

**Files changed:** none.

**Why:** the build proves the code compiles. Only a real login proves the password check, the cookie, and the `401` behavior work together. Swagger sends the cookie the same way the React app will, so it is the right tool here.

**How:**

1. Build the solution:

   ```bash
   dotnet build CgiEnterprise.slnx
   ```

2. Start the API with the `https` profile and keep it running:

   ```bash
   dotnet run --project src/CgiEnterprise.Api --launch-profile https
   ```

3. Open `https://localhost:7116/swagger` in the browser. For each check, click the endpoint, click **Try it out**, then **Execute**. The expected results are in the Verification section.

   a. Before sign-in. `GET /api/auth/me`. Expect `401`. Nothing is stored in the browser yet, so no cookie is sent.

   b. Sign in. `POST /api/auth/login`. In the request body, enter a real K2 user name and password, for example `{"userName": "<your user name>", "password": "<your password>"}`. Do not paste the password anywhere shared. Expect `200`. The login response sets the cookie in the browser. You do not add or type a cookie anywhere. Swagger sends it automatically on every later call.

   c. After sign-in. `GET /api/auth/me`. Expect `200` with the same user. Nothing else to enter.

   d. Sign out. `POST /api/auth/logout`. Expect `204`. The API removes the cookie.

   e. After sign-out. `GET /api/auth/me`. Expect `401`.

   f. Health check. `GET /api/health`. Expect `200` with `"isHealthy": true`.

4. Stop the API with `Ctrl+C`.

**Expected result:** every check in the Verification section matches.

**Result:** verified. Owner confirmed all endpoints exist and return the listed status codes.


**Result:** not yet verified.

---

## 6. Verification

| Check | Command | Expected |
|---|---|---|
| Solution builds | `dotnet build CgiEnterprise.slnx` | `0 Error(s)` |
| Identity tables match | Step 4.7 query | Every expected column present with the expected type |
| `me` before sign-in | Step 4.8 (a) | `401` |
| Sign in with a real user | Step 4.8 (b) | `200` with `{"id": ..., "userName": ..., "roles": [...]}` |
| `me` after sign-in | Step 4.8 (c) | `200` with the same user |
| Roles returned | Step 4.8 (c) | `roles` lists the user's roles (empty array is valid if the user has none) |
| Sign out | Step 4.8 (d) | `204` |
| `me` after sign out | Step 4.8 (e) | `401` |
| Health check | Step 4.8 (f) | `200` with `"isHealthy": true` |
| Wrong password | Replace the password in (b) with a wrong one | `401` with a Problem Details body |

---

## 7. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| Build error: type `IAuthGateway`, `CurrentUserResult`, or `ICurrentUser` not found | Step 4.5 not finished | Finish step 4.5, then rebuild |
| Build error: `CS0246` `IdentityDbContext<,,>` could not be found, then `CS0311` on `AppDbContext` | The `using Microsoft.AspNetCore.Identity.EntityFrameworkCore;` line is missing from `AppDbContext.cs` | Add that line (step 4.2, item 1). The `CS0311` error goes away with it |
| Build error: `'CurrentUserResult' does not contain a constructor that takes 3 arguments` | `CurrentUserResult.cs` is still the empty template from section 1.1 | Replace the whole file with the record in step 4.5, item 2 (`public sealed record CurrentUserResult(string Id, string UserName, IReadOnlyList<string> Roles);`), then rebuild |
| Build error: `SignInManager` or `IHttpContextAccessor` not found in Infrastructure | The `FrameworkReference` is missing from the csproj | Check step 4.1, item 2 |
| `401` for a known user with the right password | Account locked after 5 failed attempts (wait 5 minutes), or the password hash format differs | Wait 5 minutes and retry. If it still fails, re-run the step 4.7, item 4 hash query |
| Login returns `200`, but `me` returns `401` | Cookie not stored or not sent | Use the `https` launch profile and open Swagger at `https://localhost:7116/swagger`. Check the browser's cookies for `localhost` contain `CgiEnterprise.Auth` |
| `me` returns `200` with an empty `roles` array | The user has no rows in `AspNetUserRoles` | Check the user's rows in DataGrip. This is a data question, not a code bug |
| `302` redirect to `/Account/Login` | The cookie event handlers in `Program.cs` are missing | Re-check step 4.4, item 2 |
| Runtime error `Invalid column name` on login or `me` | Table shape does not match the mapping | Stop. Compare with step 4.7 and tell the owner |
| `500` on login with a database error | Connection or schema problem | Check `/api/health` first, then step 4.7 |

---

## 8. Owner Decisions

| # | Decision | Options | Status and step |
|---|---|---|---|
| 1 | Auth method | Identity username and password, or Windows Auth now | Approved: Identity now. Windows Auth deferred. Steps 4.1 to 4.6 |
| 2 | Session type | Cookie, or JWT | Approved: cookie. Step 4.4 |
| 3 | Existing passwords | Keep working, or reset | Approved: keep working. Step 4.7, items 2 and 4 |
| 4 | Password and lockout policy | Values from the legacy K2 `IdentityOptions` | Approved. Step 4.3 |
| 5 | Cookie lifetime | 12 hours sliding (legacy K2), or other | Approved: 12 hours, sliding. Step 4.4 |
| 6 | Sign-in persistence | Browser-session cookie (ends when the browser closes), or "remember me" | Approved: remember me (`isPersistent: true`), limited by the 12-hour sliding lifetime. Step 4.3 |
| 7 | Where the current-user reader lives | Api (HTTP layer), or Infrastructure | Approved: Api, because it reads `HttpContext`. Step 4.4 |
| 8 | Mapping K2-added `AspNetUsers` columns | Map now, or later with their own document | Approved: `ApplicationUser : IdentityUser` with the 8 K2 columns, mapped once and used by Auth and the rest of the app. Not mapped in document 04. Planned for a later document. Non-Identity K2 tables are scaffolded from the database in that document. Step 4.7, item 2 |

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

---

## 10. Completion Checklist

- [ ] Step 4.1: `FrameworkReference` and `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 11.0.0 added; `dotnet restore` clean.
- [ ] Step 4.2: `AppDbContext` inherits `IdentityDbContext<IdentityUser, IdentityRole, string>`.
- [ ] Step 4.3: `AddIdentity` with the K2 password and lockout values; `IdentityAuthGateway` filled in.
- [ ] Step 4.4: Cookie rules set; `UseAuthentication` before `UseAuthorization`; `HttpCurrentUser` filled in.
- [ ] Step 4.5: Six Application auth files filled in; use cases registered; solution builds with `0 Error(s)`.
- [x] Step 4.6: `AuthController` filled in with login, logout, and me.
- [ ] Step 4.7: Identity table columns and the `AQAAAA` hash check pass.
- [x] Step 4.8: All Verification checks pass, including sign-in with a real K2 user.
- [ ] Owner Decision 6 implemented (remember me, `isPersistent: true`).
- [ ] Status changed to Complete, and `src/docs/README.md` updated.
