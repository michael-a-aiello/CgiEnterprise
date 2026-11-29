# 05 - Foundation Validation

**Navigation:** [Documentation Index](../README.md) | [Documentation Standard](../Documentation-Standard.md) | [Master Handoff](../CgiEnterprise_Master_Handoff_For_Claude.md) | Previous: [04-Identity-And-Authentication](04-Identity-And-Authentication.md) | Next: [06-Data-Model-And-Scaffolding](06-Data-Model-And-Scaffolding.md) (planned)

| Field | Value |
|---|---|
| Document | 05-Foundation-Validation |
| Scope | Confirm every platform-foundation criterion from the handoff, add identity correlation to the logs, and add one unit test and one integration test |
| Out of scope | Business features, K2 table scaffolding (06), user administration, deployment |
| Status | Code implemented, awaiting owner walkthrough |

---

## 1. Purpose

Documents 01 to 04 built the platform. This document proves it works as one system before any feature work starts. It checks each foundation criterion in the handoff, adds the one missing piece (identity correlation in logs), and adds tests so the foundation stays working later.

## 2. Why

- A foundation is only useful if it is verified. Each criterion gets a concrete check and an expected result.
- When a later bug appears, the logs must show which request and which user caused it. Without correlation, you cannot trace a single user's actions through the log file.
- Tests in the solution catch regressions when someone changes the pipeline, Identity, or configuration later.

## 3. Concepts

- **Correlation id (request id):** ASP.NET Core assigns each HTTP request a `TraceIdentifier`. Stamping it on every log line lets you find all log lines for one request.
- **User id:** the signed-in user's `NameIdentifier` claim from the cookie. Anonymous requests log `anonymous`.
- **Serilog LogContext:** `LogContext.PushProperty` adds properties to every log written inside its `using` scope. `Enrich.FromLogContext()` tells Serilog to include them.
- **Unit test:** tests one class with no database and no HTTP server. Fast.
- **Integration test:** starts the API in memory with `WebApplicationFactory` and calls it over HTTP. This document uses the real `k2cosd` database, so the test shows the whole stack works.

## 4. Prerequisites

- Documents 01 to 04 are complete.
- The database is reachable and `appsettings.Development.local.json` holds the password (see document 03, step 3.5).
- The API builds (`dotnet build` from the repo root reports 0 errors).
- Terminal 1 for the API, Terminal 2 for the React app.

## 5. Steps

### Step 5.1: Confirm the solution builds and the existing tests run

**What:** Build the solution and run the template tests. They still pass because they contain no real assertions yet.

**Files:** none changed.

**Why:** A clean build is the baseline for everything else.

**How:**

```bash
dotnet build
dotnet test
```

**Expected result:** Build reports `0 Error(s)`. Tests report `Passed` for the two template `UnitTest1` tests in each test project.

**Result:** Verified on the owner's machine.

---

### Step 5.2: Confirm the backend runs and reports health

**What:** Start the API and call the health endpoint in Swagger.

**Files:** none changed.

**Why:** Health is the first end-to-end proof: the API starts, the configuration loads, and the database connects.

**How:**

1. From `src/CgiEnterprise.Api`, run `dotnet run --launch-profile https`.
2. Open `https://localhost:7116/swagger`.
3. Expand `GET /api/health` and select **Try it out**, then **Execute**.

**Expected result:** HTTP `200` with a body similar to `{"isHealthy": true, "databaseName": "k2cosd"}`.

**Result:** Pending owner check.

---

### Step 5.3: Confirm the frontend runs

**What:** Start the React dev server and load the page.

**Files:** none changed.

**Why:** Confirms the Vite toolchain, Tailwind, and TypeScript build work in the browser.

**How:**

```bash
cd src/cgi-enterprise-ui
npm run dev
```

Open `http://localhost:5173/`.

**Expected result:** The page loads with no errors in the browser console.

**Result:** Pending owner check.

---

### Step 5.4: Confirm React can call the API through the Vite proxy

**What:** Confirm a request from the React app reaches the API. The Vite proxy from document 02 forwards `/api` to `https://localhost:7116`.

**Files:** none changed.

**Why:** This is the connection the rest of the app depends on. Calling the API directly from the browser would fail on certificates and CORS, so the proxy is required.

**How:** With the API and the Vite server both running, open the browser developer tools (Network tab) at `http://localhost:5173/`, then run this in the console:

```javascript
fetch('/api/health').then(r => r.json()).then(console.log)
```

**Expected result:** The console prints `{isHealthy: true, databaseName: 'k2cosd'}`. The Network tab shows the request to `/api/health` with status `200`.

**Result:** Pending owner check.

---

### Step 5.5: Confirm database connectivity from the API

**What:** Confirm the same database login used by Identity works from the running API.

**Files:** none changed.

**Why:** Health from step 5.2 already uses the database. This step confirms the Identity tables are readable, which proves the connection is for the right database.

**How:** In Swagger, call `POST /api/auth/login` with a known active username and password. A `200` response proves Identity read the `AspNetUsers` table in `k2cosd`.

**Expected result:** HTTP `200`. A wrong password returns `401`.

**Result:** Pending owner check.

---

### Step 5.6: Confirm authentication works (cookie sign-in and sign-out)

**What:** Confirm the cookie is set on login, `GET /api/auth/me` returns the user while signed in, and `401` returns after sign-out.

**Files:** none changed.

**Why:** Authentication is the gate for every protected endpoint.

**How:** Follow document 04, step 4.8, in Swagger.

**Expected result:** Matches document 04, step 4.8 expected results.

**Result:** Already verified in document 04. Recorded here for completeness.

---

### Step 5.7: Add identity correlation to the logs

**What:** Put the request id and user id on every log line for that request.

**Files:**

- `src/CgiEnterprise.Api/Logging/CorrelationLogMiddleware.cs` (new): pushes `RequestId` and `UserId` into the Serilog LogContext for the lifetime of the request.
- `src/CgiEnterprise.Api/Logging/CorrelationUser.cs` (new): a small static class with `GetUserId(ClaimsPrincipal user)`. It returns the `NameIdentifier` claim, or `anonymous`. Keeping it separate makes it unit-testable.
- `src/CgiEnterprise.Api/Program.cs`: register the middleware after `app.UseAuthentication()` and before `app.UseAuthorization()`, and add `public partial class Program { }` at the end so the integration test can reference the entry point.
- `src/CgiEnterprise.Api/appsettings.json`: add `"Enrich": [ "FromLogContext" ]` to the `Serilog` section, and add `{RequestId}` and `{UserId}` to the console and file `outputTemplate`.

**Why:**

- Middleware must run after authentication, because `HttpContext.User` is only populated once `UseAuthentication` has run.
- `TraceIdentifier` is unique per request, so it groups every log line for one request.
- `UseSerilogRequestLogging` writes its line after the pipeline, so it may appear without the user id for some requests. Logs written by controllers and services always carry both fields.

**How:** Owner implements the three files and the two configuration edits, then rebuilds.

**Expected result:** `dotnet build` reports `0 Error(s)`. The `Serilog` section validates, and the API starts.

**Result:** Implemented. Pending owner check (build and log file).

---

### Step 5.8: Validate correlation in the log file

**What:** Make one anonymous and one signed-in request, then compare the log lines.

**Files:** none changed.

**Why:** Proves the fields actually reach the log, which is the only real test of correlation.

**How:**

1. Call `GET /api/health` in Swagger (anonymous).
2. Sign in with `POST /api/auth/login`, then call `GET /api/auth/me`.
3. Open the newest file in `src/CgiEnterprise.Api/logs/` (for example `api-20260101.log`).

**Expected result:** The health request shows `UserId: anonymous`. The `/api/auth/me` request shows the real user id (the Identity `Id` value, a GUID string). Each request has its own `RequestId`.

**Result:** Pending owner check.

---

### Step 5.9: Add the unit tests

**What:** Cover the logic and endpoints that do not need a running server or database.

**Files** (all in `tests/CgiEnterprise.UnitTests`, which references the Api and Infrastructure projects):

- `Fakes/Fakes.cs` (new): hand-written fakes for `ICurrentUser`, `IAuthGateway`, and `IDatabaseHealthChecker`. No mocking library is used.
- `Logging/CorrelationUserTests.cs` (new): anonymous principal returns `anonymous`; a `NameIdentifier` claim is returned.
- `Logging/CorrelationLogMiddlewareTests.cs` (new): the request id and user id are pushed to the log context and the next middleware runs.
- `Application/Auth/AuthUseCaseTests.cs` (new): sign-in, sign-out, and current-user use cases.
- `Application/Health/GetDatabaseHealthUseCaseTests.cs` (new): health use case.
- `Api/Auth/HttpCurrentUserTests.cs` (new): maps claims to `ICurrentUser`.
- `Api/Controllers/AuthControllerTests.cs` (new): login, logout, and me responses.
- `Api/Controllers/HealthControllerTests.cs` (new): `200` when healthy, `503` when not.
- `Infrastructure/InfrastructureDependencyInjectionTests.cs` (new): the Infrastructure registration resolves its services.
- Delete the template `UnitTest1.cs`.

**Why:** Pure logic is the fastest place to catch a regression. No database or server is needed.

**Setup gotchas found while building these:**

- `ControllerBase.Problem()` needs `ProblemDetailsFactory`, which `services.AddControllers()` registers. `AddProblemDetails()` alone is not enough.
- Compare `CurrentUserResult` fields one by one. Record equality fails because the role lists are different instances.
- The DI test needs `AddLogging()` and `AddHttpContextAccessor()`.

Run:

```bash
dotnet test tests/CgiEnterprise.UnitTests
```

**Expected result:** 30 tests pass.

**Result:** Implemented. Pending owner check.

---

### Step 5.10: Add the integration tests

**What:** Start the API in memory and call it over HTTP against the real `k2cosd` database.

**Files** (in `tests/CgiEnterprise.IntegrationTests`):

- `Endpoints/EndpointTests.cs` (new): `ApiFactory` (a `WebApplicationFactory<Program>` in `Development`) and six anonymous tests. Delete the template `UnitTest1.cs`.
- `Endpoints/AuthSessionTests.cs` (new): three authenticated tests (login, `/me`, logout). They need a real user.
- The project references `Microsoft.AspNetCore.Mvc.Testing` 11.0.0 and `Xunit.SkippableFact` 1.5.85.

**Why:** Unit tests cannot prove the pipeline, routing, cookie auth, and database work together. The integration test does.

**How:**

- The anonymous tests cover: health returns `200` with `databaseName` `k2cosd`; login with an unknown user returns `401`; login with `{}` returns `400`; `/me` and `/logout` without a cookie return `401`; Swagger JSON exposes the auth and health paths.
- The authenticated tests read `K2Test:UserName` and `K2Test:Password` from `appsettings.Development.local.json`, the same gitignored file that holds the connection string. If either is missing, the test is **skipped**, not passed. Only correct credentials are sent, so the account is never locked out.
- The real database is used, so the machine needs `appsettings.Development.local.json`.

Add the test user to that file once (it is never committed):

```json
{
  "ConnectionStrings": { "...": "existing connection string" },
  "K2Test": {
    "UserName": "your.user",
    "Password": "your-password"
  }
}
```

Then run:

```bash
dotnet test tests/CgiEnterprise.IntegrationTests
```

**Expected result:** Six tests pass. Without the `K2Test` keys, the three authenticated tests show as skipped.

**Result:** Implemented. Anonymous tests passing; authenticated tests pending owner run with credentials.

---

### Step 5.11: Run the full validation

**What:** Build and test the whole solution.

**Files:** none changed.

**Why:** Final proof that the foundation is complete and nothing regressed.

**How:**

```bash
dotnet build
dotnet test
```

Then repeat steps 5.2 to 5.4 once.

**Expected result:** `0 Error(s)`. All unit and integration tests pass. Health, the React proxy call, and Swagger all work.

**Result:** Pending owner check.

---

## 6. Verification

| Criterion (from handoff) | Check | Step | Verified |
|---|---|---|---|
| Solution builds | `dotnet build` | 5.1 | Pending |
| Unit tests | `dotnet test tests/CgiEnterprise.UnitTests` | 5.9 | 30 passed |
| Integration tests (anonymous) | `dotnet test tests/CgiEnterprise.IntegrationTests` | 5.10 | 6 passed |
| Integration tests (authenticated) | Add `K2Test` keys to `appsettings.Development.local.json` | 5.10 | Pending owner run |
| Backend runs and reports health | Swagger `GET /api/health` | 5.2 | Pending |
| Frontend runs | Browser at `localhost:5173` | 5.3 | Pending |
| Logging works | Log file contains entries | 5.8 | Pending |
| Database connectivity | Login reads `AspNetUsers` | 5.5 | Pending |
| Authentication | Login, me, logout in Swagger | 5.6 | Verified in doc 04 |
| Identity correlation | `RequestId` and `UserId` on log lines | 5.8 | Pending |
| OpenAPI | `swagger.json` returns `200` | 5.10 | 6 passed (anonymous suite) |
| React calls the API | Proxy call from browser | 5.4 | Pending |
| Auth/Me works | Signed-in `GET /api/auth/me` | 5.6 | Verified in doc 04 |

## 7. Troubleshooting

| Symptom | Cause | Fix |
|---|---|---|
| Health returns `503` | Database login failed | Check `appsettings.Development.local.json` (see document 03, section 12) |
| React call returns a network error | API not running, or wrong port | Start the API; confirm `https://localhost:7116` in `vite.config.ts` |
| `UserId` always `anonymous` | Middleware registered before `UseAuthentication` | Move the registration after `app.UseAuthentication()` |
| Integration test fails with a database error | No `appsettings.Development.local.json` on the test machine | Copy the local file, or do not commit it |
| Integration test cannot find `Program` | Missing `public partial class Program { }` | Add it at the end of `Program.cs` (step 5.7) |

## 8. Owner Decisions

| # | Decision | Options | Status |
|---|---|---|---|
| 1 | Integration test database | Real `k2cosd` (chosen) / Stub with no database | Decided: real database |
| 2 | Correlation fields on each log line | Request id and user id (chosen) / Also user name | Decided: request id and user id |

## 9. Source Control

**Files to commit:** the new middleware, the correlation helper, the `Program.cs` and `appsettings.json` changes, the new test files, and the test project file change.

**Do not commit:** `appsettings.Development.local.json`, the `logs/` folder, or anything under `bin/` and `obj/`.

**Suggested commit message:** `Add identity correlation logging and foundation tests (doc 05)`

## 10. Checklist

- [ ] Step 5.1: Solution builds and template tests pass
- [ ] Step 5.2: Health returns `200` in Swagger
- [ ] Step 5.3: React app loads at `localhost:5173`
- [ ] Step 5.4: React calls `/api/health` through the proxy
- [ ] Step 5.5: Login reads `AspNetUsers`
- [ ] Step 5.6: Login, me, and logout verified (doc 04)
- [ ] Step 5.7: Correlation middleware and configuration added
- [ ] Step 5.8: Log file shows `RequestId` and `UserId`
- [ ] Step 5.9: Unit tests pass
- [ ] Step 5.10: Integration tests pass
- [ ] Step 5.11: Full build and test pass; all criteria verified
