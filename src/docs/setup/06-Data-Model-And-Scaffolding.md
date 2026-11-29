# 06 - Data Model And Scaffolding

**Navigation:** [Documentation Index](../README.md) | [Documentation Standard](../Documentation-Standard.md) | [Master Handoff](../CgiEnterprise_Master_Handoff_For_Claude.md) | Previous: [05-Foundation-Validation](05-Foundation-Validation.md) | Next: planned

| Field | Value |
|---|---|
| Document | 06-Data-Model-And-Scaffolding |
| Scope | Generate EF Core entity classes from the existing `k2cosd` database for the non-Identity K2 tables, confirm the `AspNet*` tables match the Identity mapping, and map the 8 K2-added `AspNetUsers` columns through `ApplicationUser` |
| Out of scope | Writing or changing any business table, running EF migrations against `k2cosd`, changing the Identity login flow, feature modules |
| Status | Draft, awaiting owner walkthrough |

---

## 1. Purpose

By the end of this document the platform has an EF Core data model that matches `k2cosd`. The reader can:

- Regenerate the entity classes for the K2 tables from the database.
- Confirm the `AspNet*` tables still match the Identity mapping used for sign-in.
- Use one `ApplicationUser` type for users, with the 8 K2 columns mapped.

Files created or changed in this document:

| File | Step | Change |
|---|---|---|
| `src/CgiEnterprise.Infrastructure/Data/Scaffolded/*.cs` | 6.3 | Created by the scaffold command (entity classes for K2 tables) |
| `src/CgiEnterprise.Infrastructure/Data/Identity/ApplicationUser.cs` | 6.5 | Created (`ApplicationUser : IdentityUser` with 8 K2 columns) |
| `src/CgiEnterprise.Infrastructure/Data/AppDbContext.cs` | 6.5 | Changed (uses `ApplicationUser`) |
| `src/CgiEnterprise.Infrastructure/CgiEnterprise.Infrastructure.csproj` | 6.2 | Changed (EF Core design package added) |
| `src/docs/README.md` | this change | Changed (index row 06 status and link) |
| `src/docs/setup/05-Foundation-Validation.md` | this change | Changed (next-document link) |

Not changed: the `AspNetUsers`, `AspNetRoles`, and `AspNetUserRoles` tables in `k2cosd`. No migration runs against the shared database.

---

## 2. Why These Choices

| Choice | Reason | Familiar .NET equivalent |
|---|---|---|
| Scaffold from the database, not from code-first | `k2cosd` is shared and already exists. Code-first migrations would try to create or change tables. | `Scaffold-DbContext` in Package Manager Console |
| Scaffold only the non-Identity K2 tables into the project | Those tables have no existing C# types. Scaffolding them gives the app typed access. | Database-first entity generation |
| Keep the Identity types for `AspNet*` tables | Document 04 already maps those tables through `IdentityDbContext`. Replacing them would change sign-in. | Keeping the `IdentityUser` from ASP.NET Identity |
| Scaffold `AspNet*` tables to a folder outside the repo | Used only to compare the generated shape with the Identity mapping. Nothing from this output is committed. | A throwaway diff of generated code |
| `--no-onconfiguring` on scaffold | The connection string stays in `appsettings.Development.local.json`, not in code. | Passing the connection string through configuration |
| `ApplicationUser : IdentityUser` for the 8 K2 columns | Approved in document 04, Owner Decision 8. One user type for Auth and the rest of the app. | Extending `IdentityUser` with extra properties |

---

## 3. Concepts

- **Scaffolding:** EF Core reads the database schema and writes C# entity classes and a `DbContext`. It is a one-time (or repeatable) generator, not a runtime feature.
- **Entity class:** a plain C# class that represents one row. EF Core maps its properties to columns.
- **Identity mapping:** the classes and column names that ASP.NET Identity expects. Document 04 covers it.
- **Extra columns:** columns in a table that the C# type does not map. EF Core ignores them on read. They must be nullable, or inserts from the app fail.
- **Design package:** `Microsoft.EntityFrameworkCore.Design` supplies the `dotnet ef` tool's runtime support. It is needed only at design time.

---

## 4. Prerequisites

- Documents 01 to 05 are complete, or their remaining owner checks are known.
- `git status` in the repo root shows a clean tree before you start.
- `dotnet --version` shows .NET 11 SDK (see document 01).
- The database is reachable, and `appsettings.Development.local.json` holds the connection string (see document 03, step 3.5).
- Check the EF Core tool is installed:

  ```bash
  dotnet ef --version
  ```

  If the command is not found, run step 6.1.

---

## 5. Steps

### Step 6.1: Install the EF Core command-line tool

**What this step does:** installs the `dotnet ef` tool on the machine. It is a global tool, not a project package.

**Files changed:** none.

**Why:** `dotnet ef dbcontext scaffold` is the only supported way to generate entity classes from the database.

**How:**

```bash
dotnet tool install --global dotnet-ef --version 11.0.0
```

If it is already installed, update it:

```bash
dotnet tool update --global dotnet-ef --version 11.0.0
```

**Expected result:** `dotnet ef --version` prints a version that starts with `11.`.

**Result:** not yet verified. Owner runs and reports the version.

---

### Step 6.2: Add the EF Core design package to Infrastructure

**What this step does:** adds `Microsoft.EntityFrameworkCore.Design` to the Infrastructure project.

**Files changed:** `src/CgiEnterprise.Infrastructure/CgiEnterprise.Infrastructure.csproj` (package reference added).

**Why:** The `dotnet ef` tool loads the project and needs the design-time services. The runtime API does not need this package, so it is marked `PrivateAssets`.

**How:**

```bash
cd src/CgiEnterprise.Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.Design --version 11.0.0
```

Confirm the reference has `PrivateAssets` set to `all`. If it does not, stop and tell the owner.

**Expected result:** `dotnet build` from the repo root reports `0 Error(s)`.

**Result:** not yet verified.

---

### Step 6.3: Scaffold the non-Identity K2 tables

**What this step does:** generates entity classes for the K2 tables that are not part of Identity.

**Files changed:** new folder `src/CgiEnterprise.Infrastructure/Data/Scaffolded/` (created by the command). No existing file is overwritten, because the folder is new.

**Why:** These tables are the core of the data model. Typed entity classes let features use them without writing SQL.

**Owner input needed first:** the list of table names to scaffold. See Owner Decision 1. Replace `<TABLE_1>` and `<TABLE_2>` below with the names. Do not include the `AspNet*` tables here.

**How:** from the repo root, with the database reachable. Replace `<CONNECTION_STRING>` with the value from `appsettings.Development.local.json`:

```bash
dotnet ef dbcontext scaffold \
  "<CONNECTION_STRING>" \
  Microsoft.EntityFrameworkCore.SqlServer \
  --project src/CgiEnterprise.Infrastructure \
  --startup-project src/CgiEnterprise.Api \
  --output-dir Data/Scaffolded \
  --context K2Context \
  --context-dir Data \
  --namespace CgiEnterprise.Infrastructure.Data.Scaffolded \
  --no-onconfiguring \
  --use-database-names \
  --table <TABLE_1> --table <TABLE_2>
```

Do not paste the password into a file or a commit.

Notes:

- `--no-onconfiguring` keeps the connection string out of the generated `K2Context`.
- `--use-database-names` keeps table and column names as they are in `k2cosd`.
- `--context K2Context` is a separate context from `AppDbContext`. The two do not share a connection setup.

**Expected result:** a `Data/Scaffolded/` folder with one class per table and a `K2Context.cs`. `dotnet build` reports `0 Error(s)`.

**Result:** not yet verified.

---

### Step 6.4: Scaffold the AspNet* tables to a comparison folder

**What this step does:** generates the `AspNet*` entity classes into a folder outside the repo, so the shape can be compared with the Identity mapping.

**Files changed:** none in the repo. Output goes to `/tmp/k2-aspnet-compare`, which is deleted in item 4 of the How.

**Why:** Document 04 maps these tables through Identity. The generated classes show what the database actually has, so the owner can confirm the two agree. Nothing from this output is used by the app.

**How:**

1. Run the scaffold command with the three tables and the same connection string as step 6.3:

   ```bash
   dotnet ef dbcontext scaffold \
     "<CONNECTION_STRING>" \
     Microsoft.EntityFrameworkCore.SqlServer \
     --project src/CgiEnterprise.Infrastructure \
     --startup-project src/CgiEnterprise.Api \
     --output-dir /tmp/k2-aspnet-compare \
     --context AspNetCompareContext \
     --no-onconfiguring \
     --use-database-names \
     --table AspNetUsers --table AspNetRoles --table AspNetUserRoles
   ```

2. Open `/tmp/k2-aspnet-compare/AspNetUsers.cs` and compare its properties with the expected column table in document 04, step 4.7, item 2. Names and types must match.
3. Confirm the nullable K2 columns (`FirstName`, `LastName`, `ActiveInd`, `EnterpriseId`, `MemberPsaNumber`, `MemberTaxLocation`, `PsaSyncEnabledInd`, `ShortName`) appear in the generated class. They are used in step 6.5.
4. Delete the folder when done:

   ```bash
   rm -r /tmp/k2-aspnet-compare
   ```

**Expected result:** the generated `AspNetUsers` class has every Identity column from document 04 with the same type, plus the 8 K2 columns. The repo has no changes from this step (`git status` shows nothing new under `src/`).

**Result:** not yet verified.

---

### Step 6.5: Map ApplicationUser with the 8 K2 columns

**What this step does:** creates `ApplicationUser` as `IdentityUser` plus the 8 K2 columns, and tells `AppDbContext` to use it.

**Files changed:**

- `src/CgiEnterprise.Infrastructure/Data/Identity/ApplicationUser.cs` (created): `public class ApplicationUser : IdentityUser` with the 8 properties below. All are nullable.
- `src/CgiEnterprise.Infrastructure/Data/AppDbContext.cs` (changed): `IdentityDbContext<IdentityUser, IdentityRole, string>` becomes `IdentityDbContext<ApplicationUser, IdentityRole, string>`.
- Document 04 code that uses `SignInManager<IdentityUser>` and `UserManager<IdentityUser>` must change to `ApplicationUser`. This is a dependent change, not part of this document. The owner decides when it happens (Owner Decision 3).

**Why:** Owner Decision 8 in document 04 approved one user type for Auth and the rest of the app. Mapping the columns once avoids a second user class later.

**The 8 K2 properties:**

| Property | C# type | Column type in `k2cosd` |
|---|---|---|
| `FirstName` | `string?` | `nvarchar(128)` |
| `LastName` | `string?` | `nvarchar(128)` |
| `ActiveInd` | `int?` | `int` |
| `EnterpriseId` | `string?` | `nvarchar(60)` |
| `MemberPsaNumber` | `string?` | `nvarchar(60)` |
| `MemberTaxLocation` | `string?` | `nvarchar(60)` |
| `PsaSyncEnabledInd` | `int?` | `int` |
| `ShortName` | `string?` | `nvarchar(60)` |

**How:** the owner makes these edits (the agent writes the content, the owner applies it). The class has no logic. The new class and the `AppDbContext` change are the only code in this step.

**Expected result:** `dotnet build` reports `0 Error(s)`. The Identity sign-in test from document 04, step 4.8, still returns `200` for login. The 8 K2 columns are readable on a user row.

**Result:** not yet verified. Blocked on Owner Decision 3.

---

### Step 6.6: Confirm the data model against the database

**What this step does:** checks that the mapped columns exist in `k2cosd` with the expected types.

**Files changed:** none.

**Why:** Scaffolding and mapping both read the database. A column renamed in the database would break the mapping only at query time, so this check runs first.

**How:** in DataGrip, run:

```sql
SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN ('AspNetUsers', <TABLE_1>, <TABLE_2>)
ORDER BY TABLE_NAME, ORDINAL_POSITION;
```

Compare the output with the scaffolded classes from steps 6.3 and 6.4. The K2 columns must all be nullable (`IS_NULLABLE = 'YES'`).

**Expected result:** every scaffolded property has a matching column with the same type. Any mismatch is reported to the owner before the mapping is used.

**Result:** not yet verified.

---

### Step 6.7: Run the existing tests

**What this step does:** runs the unit and integration tests after the changes.

**Files changed:** none.

**Why:** Confirms the mapping change did not break sign-in or health.

**How:**

```bash
dotnet test tests/CgiEnterprise.UnitTests
dotnet test tests/CgiEnterprise.IntegrationTests
```

**Expected result:** 30 unit tests pass. 6 anonymous integration tests pass. The 3 authenticated tests pass if the `K2Test` keys are set (document 05, step 5.10); otherwise they are skipped.

**Result:** not yet verified.

---

## 6. Verification

| Criterion | Check | Step | Verified |
|---|---|---|---|
| EF tool installed | `dotnet ef --version` starts with `11.` | 6.1 | Pending |
| Design package added | `dotnet build` reports `0 Error(s)` | 6.2 | Pending |
| K2 tables scaffolded | `Data/Scaffolded/` exists, build passes | 6.3 | Pending |
| Identity columns match | `AspNetUsers.cs` in the compare folder matches document 04 | 6.4 | Pending |
| ApplicationUser mapped | Login returns `200`; K2 columns readable | 6.5 | Pending |
| Database matches the model | SQL in step 6.6 matches the classes | 6.6 | Pending |
| Tests still pass | Commands in step 6.7 | 6.7 | Pending |

## 7. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| `dotnet ef` not found | Tool not installed | Run step 6.1 |
| `Unable to create an object of type 'K2Context'` | Design-time startup cannot read the connection string | Check the `--startup-project` path and that `appsettings.Development.local.json` exists |
| Scaffold writes classes into the wrong folder | `--output-dir` or `--project` path is wrong | Run from the repo root and check the paths in step 6.3 |
| `Invalid column name` at runtime after step 6.5 | The mapped column does not exist in `k2cosd` | Stop. Run step 6.6 and tell the owner. Do not change the database |
| Login returns `500` after step 6.5 | Document 04 code still uses `IdentityUser` | Complete Owner Decision 3 and the dependent change |
| Scaffold overwrites a file | `--force` was used, or the output folder already had files | Delete the generated folder, then re-run. Check `git status` first |

## 8. Owner Decisions

| # | Decision | Options | Step | Status |
|---|---|---|---|---|
| 1 | Which tables are K2 business tables | Owner lists the table names | 6.3 | Open |
| 2 | Scaffold scope for K2 tables | Scaffold all listed tables now (recommended) / Scaffold one table first, then the rest | 6.3 | Open |
| 3 | When Document 04 code switches to `ApplicationUser` | In this document (with 6.5) / In a separate change after 6.5 is verified | 6.5 | Open |
| 4 | Commit the scaffolded entity classes | Commit them (generated code in repo) / Keep them uncommitted and regenerate on each machine | 6.3 | Open |
| 5 | Where the `K2Context` connection string comes from at runtime | `AppDbContext` connection (recommended) / A separate configuration key | 6.3 | Open |

## 9. Source Control

**Files to commit:** the `dotnet-ef` reference change (if any), the `Infrastructure.csproj` change, the scaffolded folder (if Owner Decision 4 says commit), the `ApplicationUser.cs` file, the `AppDbContext.cs` change, and the two docs (`README.md` and `05-Foundation-Validation.md` links) together with this document.

**Do not commit:** `appsettings.Development.local.json`, anything under `/tmp`, `bin/`, or `obj/`, and any file containing the connection string or password.

**Suggested commit message:** `Add data model scaffolding and ApplicationUser mapping (doc 06)`

## 10. Checklist

- [ ] Step 6.1: `dotnet ef --version` starts with `11.`
- [ ] Step 6.2: `Microsoft.EntityFrameworkCore.Design` added with `PrivateAssets`; build passes
- [ ] Step 6.3: K2 tables scaffolded into `Data/Scaffolded/`; build passes
- [ ] Step 6.4: `AspNet*` shape compared with document 04; compare folder deleted
- [ ] Step 6.5: `ApplicationUser` with 8 K2 columns mapped; `AppDbContext` updated
- [ ] Step 6.6: Database columns match the model
- [ ] Step 6.7: Unit and integration tests pass
