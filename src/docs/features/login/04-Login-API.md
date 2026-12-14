# 04 - Login API

**Navigation:** [Documentation Index](../../README.md) | [Documentation Standard](../../Documentation-Standard.md) | [Login Feature](README.md) | [Previous: 03 Login Form](03-Login-Form.md) | Next: planned

| Field | Value |
|---|---|
| Document | 04 - Login API |
| Scope | Changes the existing `POST /api/auth/login` so a locked account returns its own response with the wait time. Keeps wrong credentials on the same generic response. |
| Out of scope | The React form (document 03). Route guards for protected pages (a later feature). Logout UI. |
| Status | Draft, awaiting owner walkthrough |

---

## 1. Purpose

When this document is complete, the API tells the difference between a wrong password and a locked account. A wrong password returns `401`. A locked account returns `423 Locked` with a `Retry-After` header and the number of seconds left.

The API already does most of the work. ASP.NET Identity counts failed attempts and locks the account (`DependencyInjection.cs:33-35`). Today the gateway returns `null` for both cases, and the controller returns the same `401`. This document keeps the lock rules and changes only the response.

### Files created or changed

| File | Action | Step |
|---|---|---|
| `src/CgiEnterprise.Application/Auth/SignInStatus.cs` | Created | 1 |
| `src/CgiEnterprise.Application/Auth/SignInAttemptResult.cs` | Created | 1 |
| `src/CgiEnterprise.Application/Auth/IAuthGateway.cs` | Changed (return type) | 2 |
| `src/CgiEnterprise.Application/Auth/SignInUseCase.cs` | Changed (return type) | 2 |
| `src/CgiEnterprise.Infrastructure/Auth/IdentityAuthGateway.cs` | Changed (maps lockout) | 2 |
| `src/CgiEnterprise.Api/Controllers/AuthController.cs` | Changed (returns 423 for lockout) | 2 |
| `tests/CgiEnterprise.UnitTests/Fakes/Fakes.cs` | Changed (`FakeAuthGateway`) | 2 |
| `tests/CgiEnterprise.UnitTests/Application/Auth/AuthUseCaseTests.cs` | Changed | 2 |
| `tests/CgiEnterprise.UnitTests/Api/Controllers/AuthControllerTests.cs` | Changed (Step 2 updates, Step 3 adds lockout test) | 2, 3 |

---

## 2. Why These Choices

| Choice | Reason |
|---|---|
| Keep `401` for wrong credentials | Standard for failed sign-in. The frontend shows one generic message for it. |
| Use `423 Locked` for lockout | Says the account is locked, not the request is wrong. `Retry-After` is the standard header for "try again later." |
| Return `retryAfterSeconds` in the body too | The form can show minutes without parsing headers. |
| Keep the 5-attempt, 5-minute lock | Already set in `DependencyInjection.cs:33-35`. The owner chose the lockout message, not new lock values. |
| Return a result object from the gateway, not `null` | `null` cannot carry "locked" as separate from "wrong password." A status value can. |

---

## 3. Prerequisites

| Tool | Version | Check |
|---|---|---|
| .NET SDK | 10 (the version the solution targets) | `dotnet --version` |
| SQL Server database running with migrations applied | Per setup document 06 | `dotnet ef database update` makes no changes |

---

## 4. Steps

### Step 1: Add the sign-in status types

**What this step does:** Adds the two new types. Nothing that exists today changes, so the solution still builds and all tests still pass.

**Files changed:**
- `src/CgiEnterprise.Application/Auth/SignInStatus.cs`: created.
- `src/CgiEnterprise.Application/Auth/SignInAttemptResult.cs`: created.

**Why:** A `null` result cannot say "locked." A status value can. These types must exist before the contract changes in Step 2.

**How:**

Create `SignInStatus.cs`:

```csharp
namespace CgiEnterprise.Application.Auth;

public enum SignInStatus
{
    Succeeded,
    InvalidCredentials,
    LockedOut
}
```

Create `SignInAttemptResult.cs`:

```csharp
namespace CgiEnterprise.Application.Auth;

public sealed record SignInAttemptResult(
    SignInStatus Status,
    CurrentUserResult? User = null,
    int? RetryAfterSeconds = null);
```

**Expected result:** `dotnet build` succeeds. Nothing uses the new types yet, so no tests change.

**Result:** The status types exist.

---

### Step 2: Change the sign-in contract

**What this step does:** Changes the gateway, use case, controller, and tests to return `SignInAttemptResult`, and adds the 423 lockout response.

**Files changed:**
- `src/CgiEnterprise.Application/Auth/IAuthGateway.cs`: changed.
- `src/CgiEnterprise.Application/Auth/SignInUseCase.cs`: changed.
- `src/CgiEnterprise.Infrastructure/Auth/IdentityAuthGateway.cs`: changed (whole file).
- `src/CgiEnterprise.Api/Controllers/AuthController.cs`: changed (`Login` action).
- `tests/CgiEnterprise.UnitTests/Fakes/Fakes.cs`: changed (`FakeAuthGateway`).
- `tests/CgiEnterprise.UnitTests/Api/Controllers/AuthControllerTests.cs`: changed (two existing tests).
- `tests/CgiEnterprise.UnitTests/Application/Auth/AuthUseCaseTests.cs`: changed (two existing tests).

**Why:** These files depend on each other. The build fails until every caller uses the new return type, so they change in one step.

**How:**

Change `IAuthGateway.PasswordSignInAsync` to return `Task<SignInAttemptResult>`:

```csharp
namespace CgiEnterprise.Application.Auth;

public interface IAuthGateway
{
    Task<SignInAttemptResult> PasswordSignInAsync(string userName, string password);

    Task SignOutAsync();
}
```

Change `SignInUseCase.ExecuteAsync` to return `Task<SignInAttemptResult>`. It still calls the gateway and does nothing else:

```csharp
namespace CgiEnterprise.Application.Auth;

public sealed class SignInUseCase(IAuthGateway gateway)
{
    public Task<SignInAttemptResult> ExecuteAsync(string userName, string password) =>
        gateway.PasswordSignInAsync(userName, password);
}
```

**Gateway:** Replace the whole file `IdentityAuthGateway.cs` with this code. The lockout check runs first, because Identity sets `IsLockedOut` on the attempt that triggers the lock. The lock end time is stored on the user, so the gateway reads it from there.

```csharp
using CgiEnterprise.Application.Auth;
using CgiEnterprise.Infrastructure.Data.Identity;
using Microsoft.AspNetCore.Identity;

namespace CgiEnterprise.Infrastructure.Auth;

public sealed class IdentityAuthGateway(SignInManager<ApplicationUser> signInManager) : IAuthGateway
{
    public async Task<SignInAttemptResult> PasswordSignInAsync(string userName, string password)
    {
        SignInResult result = await signInManager.PasswordSignInAsync(
            userName, password, isPersistent: true, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            int retryAfterSeconds = await GetRetryAfterSecondsAsync(userName);
            return new SignInAttemptResult(SignInStatus.LockedOut, RetryAfterSeconds: retryAfterSeconds);
        }

        if (!result.Succeeded)
        {
            return new SignInAttemptResult(SignInStatus.InvalidCredentials);
        }

        ApplicationUser user = await signInManager.UserManager.FindByNameAsync(userName)
                            ?? throw new InvalidOperationException($"User '{userName}' disappeared after sign-in.");

        IList<string> roles = await signInManager.UserManager.GetRolesAsync(user);

        var currentUser = new CurrentUserResult(user.Id, user.UserName ?? userName, roles.ToList());
        return new SignInAttemptResult(SignInStatus.Succeeded, User: currentUser);
    }

    public Task SignOutAsync() => signInManager.SignOutAsync();

    private async Task<int> GetRetryAfterSecondsAsync(string userName)
    {
        ApplicationUser? user = await signInManager.UserManager.FindByNameAsync(userName);
        DateTimeOffset? lockoutEnd = user is null
            ? null
            : await signInManager.UserManager.GetLockoutEndDateAsync(user);

        // A lock that has just been set always has an end time. The fallback keeps the value at least 1.
        if (lockoutEnd is null)
        {
            return 1;
        }

        double secondsLeft = Math.Ceiling((lockoutEnd.Value - DateTimeOffset.UtcNow).TotalSeconds);
        return (int)Math.Max(1, secondsLeft);
    }
}
```

Keep `isPersistent: true` and `lockoutOnFailure: true`. They match setup document 06.

**Controller:** Update `POST /api/auth/login` to return one of three responses. The route, the `[AllowAnonymous]` attribute, and the `LoginRequest` record stay the same. The frontend needs a distinct lockout response so it can show the wait time.

Replace the body of `Login` with this logic:

| `Status` | Response |
|---|---|
| `Succeeded` | `200 OK` with the `CurrentUserResult` body. Same as today. |
| `InvalidCredentials` | `401` problem with title `Invalid user name or password.`. Same as today. |
| `LockedOut` | `423` problem with title `Too many failed sign-in attempts.`, an extension `retryAfterSeconds`, and a `Retry-After` header set to the same number. |

For the `LockedOut` case, use `StatusCodes.Status423Locked`.

Replace the `Login` action in `AuthController.cs` with this code. Add `using System.Globalization;` at the top of the file:

```csharp
[HttpPost("login")]
[AllowAnonymous]
public async Task<ActionResult<CurrentUserResult>> Login([FromBody] LoginRequest request)
{
    SignInAttemptResult result = await signIn.ExecuteAsync(request.UserName, request.Password);

    if (result.Status == SignInStatus.Succeeded)
    {
        return Ok(result.User);
    }

    if (result.Status == SignInStatus.LockedOut)
    {
        int retryAfterSeconds = result.RetryAfterSeconds ?? 1;
        Response.Headers["Retry-After"] = retryAfterSeconds.ToString(CultureInfo.InvariantCulture);

        return Problem(
            title: "Too many failed sign-in attempts.",
            statusCode: StatusCodes.Status423Locked,
            extensions: new Dictionary<string, object?> { ["retryAfterSeconds"] = retryAfterSeconds });
    }

    return Problem(title: "Invalid user name or password.", statusCode: StatusCodes.Status401Unauthorized);
}
```

The `Problem` call for `401` is the same one used today.

**Fake and existing tests:** The contract change also breaks the test project, so update these in the same step.

- Replace the whole `FakeAuthGateway` class in `tests/CgiEnterprise.UnitTests/Fakes/Fakes.cs` with this version. Its `SignInResult` property now holds a `SignInAttemptResult` instead of a `CurrentUserResult?`:

```csharp
public sealed class FakeAuthGateway : IAuthGateway
{
    public SignInAttemptResult SignInResult { get; set; } = new(SignInStatus.InvalidCredentials);

    public string? LastUserName { get; private set; }

    public string? LastPassword { get; private set; }

    public int SignOutCalls { get; private set; }

    public Task<SignInAttemptResult> PasswordSignInAsync(string userName, string password)
    {
        LastUserName = userName;
        LastPassword = password;
        return Task.FromResult(SignInResult);
    }

    public Task SignOutAsync()
    {
        SignOutCalls++;
        return Task.CompletedTask;
    }
}
```

- In `AuthControllerTests.cs`, update the two existing login tests. Only the `FakeAuthGateway` setup line changes. The `Assert` lines stay the same.

  **Test 1: `Login_ReturnsOkWithUser_WhenCredentialsAreValid`**

  Before:
  ```csharp
  FakeAuthGateway gateway = new FakeAuthGateway { SignInResult = expected };
  ```
  After:
  ```csharp
  FakeAuthGateway gateway = new FakeAuthGateway
  {
      SignInResult = new SignInAttemptResult(SignInStatus.Succeeded, expected)
  };
  ```
  `expected` is still the local `CurrentUserResult` declared above the setup. Only the wrapper is new.

  **Test 2: `Login_Returns401Problem_WhenCredentialsAreInvalid`**

  Before:
  ```csharp
  FakeAuthGateway gateway = new FakeAuthGateway { SignInResult = null };
  ```
  After:
  ```csharp
  FakeAuthGateway gateway = new FakeAuthGateway
  {
      SignInResult = new SignInAttemptResult(SignInStatus.InvalidCredentials)
  };
  ```

- In `AuthUseCaseTests.cs`, update the two `SignIn` tests. The `SignOut` and `GetCurrentUser` tests do not change.

  **Test 1: `SignIn_ReturnsGatewayResult_AndPassesCredentials`**

  Before:
  ```csharp
  FakeAuthGateway gateway = new FakeAuthGateway { SignInResult = expected };
  ...
  Assert.Equal(expected, result);
  ```
  After:
  ```csharp
  FakeAuthGateway gateway = new FakeAuthGateway
  {
      SignInResult = new SignInAttemptResult(SignInStatus.Succeeded, expected)
  };
  ...
  Assert.Equal(SignInStatus.Succeeded, result.Status);
  Assert.Equal(expected, result.User);
  ```

  **Test 2: `SignIn_ReturnsNull_WhenGatewayRejectsCredentials`**

  Rename it to `SignIn_ReturnsInvalidCredentials_WhenGatewayRejectsCredentials`.

  Before:
  ```csharp
  FakeAuthGateway gateway = new FakeAuthGateway { SignInResult = null };
  ...
  CurrentUserResult? result = await useCase.ExecuteAsync("maiello", "wrong");
  Assert.Null(result);
  ```
  After:
  ```csharp
  FakeAuthGateway gateway = new FakeAuthGateway
  {
      SignInResult = new SignInAttemptResult(SignInStatus.InvalidCredentials)
  };
  ...
  SignInAttemptResult result = await useCase.ExecuteAsync("maiello", "wrong");
  Assert.Equal(SignInStatus.InvalidCredentials, result.Status);
  Assert.Null(result.User);
  ```

**Expected result:** `dotnet build` succeeds, and `dotnet test` passes with the updated tests. The `Login` action returns `200`, `401`, or `423` as designed.

**Result:** Login uses the new contract end to end.

---

### Step 3: Add the lockout test

**What this step does:** Adds a unit test for the 423 response.

**Files changed:**
- `tests/CgiEnterprise.UnitTests/Api/Controllers/AuthControllerTests.cs`: one test added.

**Why:** The 423 branch is new, so it needs its own test.

**How:**

- Add this test to `AuthControllerTests.cs`, after the Test 2 method:

```csharp
[Fact]
public async Task Login_Returns423WithRetryAfter_WhenAccountIsLockedOut()
{
    var gateway = new FakeAuthGateway
    {
        SignInResult = new SignInAttemptResult(SignInStatus.LockedOut, RetryAfterSeconds: 300)
    };
    var controller = CreateController(gateway, new FakeCurrentUser());

    ActionResult<CurrentUserResult> response = await controller.Login(new LoginRequest("maiello", "wrong"));

    var problem = Assert.IsType<ObjectResult>(response.Result);
    Assert.Equal(StatusCodes.Status423Locked, problem.StatusCode);
    var details = Assert.IsType<ProblemDetails>(problem.Value);
    Assert.Equal(300, details.Extensions["retryAfterSeconds"]);
    Assert.Equal("300", controller.Response.Headers["Retry-After"]);
}
```

**Expected result:** `dotnet test` passes, including the new lockout test.

**Result:** The 423 response is covered by a test.

---

## 5. Verification

| Check | Command or action | Expected result |
|---|---|---|
| Build | `dotnet build` | Build succeeds with no errors. |
| Tests | `dotnet test` | All tests pass. |
| Wrong password | `curl -i -X POST http://localhost:<api-port>/api/auth/login -H "Content-Type: application/json" -d "{\"userName\":\"<user>\",\"password\":\"wrong\"}"` | `401` with title `Invalid user name or password.` |
| Lockout | Repeat the call above 5 times for the same user | Fifth response is `423` with a `Retry-After` header |
| Correct password during lock | Call with the right password while locked | Still `423`. The lock applies to the account. |
| Success | Call with the right password when not locked | `200` with user JSON and a `CgiEnterprise.Auth` cookie |

Replace `<api-port>` with the port in `launchSettings.json`. Use a test user, not a real one.

---

## 6. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| Build error about `SignInUseCase` return type | A caller still expects `CurrentUserResult?` | Update the caller to read `result.User` and `result.Status`. |
| Lockout returns `401` instead of `423` | `LockedOut` not mapped in the controller | Check the `Login` table in Step 2. |
| `RetryAfterSeconds` is 0 or negative | Lock already expired by the time of the read | The `Math.Max(1, ...)` in Step 2 prevents this. Confirm it is in place. |
| Lockout never happens | `lockoutOnFailure` is `false` | Confirm Step 2 keeps `lockoutOnFailure: true`. |

---

## 7. Owner Decisions

| # | Decision | Options | Status |
|---|---|---|---|
| 1 | Wrong credentials response | Same `401` message for wrong user name and wrong password | Decided: same message (owner, 2026-12-13) |
| 2 | Lockout response | `423` with `Retry-After` and `retryAfterSeconds`, or keep `401` and show a generic message | Decided: `423` (owner, 2026-12-13) |
| 3 | Lock values | Keep 5 attempts and 5 minutes | Decided: keep (already set in `DependencyInjection.cs:33-35`) |
| 4 | Lockout reveals that an account exists | Identity only locks accounts that exist, so a `423` for a name tells an attacker the name is real. Options: (a) accept this trade-off, or (b) show the generic message for lockouts too, which removes the wait time. | Accepted: option (a). The owner chose to keep the `423` lockout message with wait time. |

---

## 8. Source Control

- Commit the Application, Infrastructure, Api, and test changes in one commit: `Return 423 with retry time when an account is locked`.
- Do not commit `launchSettings.json` changes that are local only.

---

## 9. Completion Checklist

- [ ] Step 1: `SignInStatus` and `SignInAttemptResult` created. `dotnet build` passes.
- [ ] Step 2: Contract changed end to end. `dotnet build` and `dotnet test` pass.
- [ ] Step 3: Lockout test added. `dotnet test` passes.
- [ ] Verification table: all checks pass.
- [ ] Owner decision 4 recorded.
