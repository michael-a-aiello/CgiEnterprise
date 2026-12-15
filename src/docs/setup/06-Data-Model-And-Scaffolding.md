# 06 - Data Model And Scaffolding

**Navigation:** [Documentation Index](../README.md) | [Documentation Standard](../Documentation-Standard.md) | [Master Handoff](../CgiEnterprise_Master_Handoff_For_Claude.md) | Previous: [05-Foundation-Validation](05-Foundation-Validation.md) | Next: planned

| Field | Value |
|---|---|
| Document | 06-Data-Model-And-Scaffolding |
| Scope | Generate EF Core entity classes from the existing `k2cosd` database for the K2 tables in the `dbo`, `cal`, and `rep` schemas, confirm the `AspNet*` tables match the Identity mapping, and map the 8 K2-added `AspNetUsers` columns through `ApplicationUser` |
| Out of scope | Writing or changing any business table, running EF migrations against `k2cosd`, changing the Identity login flow, feature modules |
| Status | Complete |

---

## 1. Purpose

By the end of this document the platform has an EF Core data model that matches `k2cosd`. The reader can:

- Regenerate the entity classes for the K2 tables from the database, one schema at a time (`dbo`, `cal`, `rep`).
- Confirm the `AspNet*` tables still match the Identity mapping used for sign-in.
- Use one `ApplicationUser` type for users, with the 8 K2 columns mapped.

Files created or changed in this document:

| File | Step | Change |
|---|---|---|
| `src/CgiEnterprise.Infrastructure/Data/Entities/Dbo/*.cs` | 6.3 | Created by the scaffold command (entity classes, `dbo` schema) |
| `src/CgiEnterprise.Infrastructure/Data/Entities/Cal/*.cs` | 6.4 | Created by the scaffold command (entity classes, `cal` schema) |
| `src/CgiEnterprise.Infrastructure/Data/Entities/Rep/*.cs` | 6.5 | Created by the scaffold command (entity classes, `rep` schema) |
| `src/CgiEnterprise.Infrastructure/Data/Contexts/K2DboContext.cs`, `K2CalContext.cs`, `K2RepContext.cs` | 6.3 to 6.5 | Created by the scaffold command (one context per schema) |
| `src/CgiEnterprise.Infrastructure/Data/Identity/*.cs` (7 files) | 6.6 | Created (Identity classes derived from the generic Identity bases, matching the `dbo` columns) |
| `src/CgiEnterprise.Infrastructure/Persistence/AppDbContext.cs` | 6.7 | Changed (uses the Identity classes from `Data/Identity`) |
| `src/CgiEnterprise.Infrastructure/DependencyInjection.cs` | 6.7 | Changed (Identity registered with `ApplicationUser` and `ApplicationRole`) |
| `src/CgiEnterprise.Infrastructure/Auth/IdentityAuthGateway.cs` | 6.7 | Changed (uses `SignInManager<ApplicationUser>`) |
| `src/CgiEnterprise.Infrastructure/CgiEnterprise.Infrastructure.csproj` | 6.2 | Changed (EF Core design package added) |
| `src/docs/README.md` | this change | Changed (index row 06 status and link) |
| `src/docs/setup/05-Foundation-Validation.md` | this change | Changed (next-document link) |

Not changed: the `AspNetUsers`, `AspNetRoles`, and `AspNetUserRoles` tables in `k2cosd`. No migration runs against the shared database.

---

## 2. Why These Choices

| Choice | Reason | Familiar .NET equivalent |
|---|---|---|
| Scaffold from the database, not from code-first | `k2cosd` is shared and already exists. Code-first migrations would try to create or change tables. | `Scaffold-DbContext` in Package Manager Console |
| Scaffold each schema separately (`dbo`, `cal`, `rep`) | Each schema gets its own folder, so the folder tells a developer which schema a class comes from. `--schema` limits each run to one schema. | Separate `Scaffold-DbContext` runs per schema |
| One context per schema (`K2DboContext`, `K2CalContext`, `K2RepContext`) | Each scaffold run writes its own context file. Separate names stop one run from overwriting another. | One `DbContext` per database area |
| Entity folders named `Entities/Dbo`, `Entities/Cal`, `Entities/Rep` | "Entities" is the EF term for these classes. Naming the folder after the schema matches the database. | Entity folders in a Clean Architecture project |
| Keep the `AspNet*` tables in the Identity context | Document 04 already maps those tables through `IdentityDbContext`. The context now uses the Identity classes from step 6.6. | Keeping the `IdentityUser` from ASP.NET Identity |
| Write the Identity classes by hand from the scaffolded `dbo` models | Each class adds only the extra columns, so the base class columns are not redeclared. This avoids hidden members. | Subclassing `IdentityUser` with extra properties |
| `--no-onconfiguring` on scaffold | The connection string stays in `appsettings.Development.local.json`, not in code. | Passing the connection string through configuration |
| `ApplicationUser : IdentityUser<string>` with the 8 K2 columns | Approved in document 04, Owner Decision 8. One user type for Auth and the rest of the app. | Extending `IdentityUser` with extra properties |

---

## 3. Concepts

- **Scaffolding:** EF Core reads the database schema and writes C# entity classes and a `DbContext`. It is a one-time (or repeatable) generator, not a runtime feature.
- **Entity class:** a plain C# class that represents one row. EF Core maps its properties to columns.
- **Schema:** a named group of tables inside one SQL Server database (`dbo`, `cal`, `rep`). Table names only need to be unique within a schema.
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

**Result:** verified. The EF tool runs and the scaffold in step 6.3 completed.

---

### Step 6.2: Add the EF Core design package to Infrastructure and the startup project

**What this step does:** adds `Microsoft.EntityFrameworkCore.Design` to the Infrastructure project and to the startup project (`CgiEnterprise.Api`).

**Files changed:** `src/CgiEnterprise.Infrastructure/CgiEnterprise.Infrastructure.csproj` and `src/CgiEnterprise.Api/CgiEnterprise.Api.csproj` (package references added).

**Why:** The `dotnet ef` tool loads the startup project and requires the design package in it. The error `Your startup project 'CgiEnterprise.Api' doesn't reference Microsoft.EntityFrameworkCore.Design` appears when it is missing. Infrastructure needs the package too, because the scaffolded contexts live there.

**How:** from the repo root:

```bash
dotnet add src/CgiEnterprise.Infrastructure package Microsoft.EntityFrameworkCore.Design --version 11.0.0
dotnet add src/CgiEnterprise.Api package Microsoft.EntityFrameworkCore.Design --version 11.0.0
```

Confirm the Infrastructure reference has `PrivateAssets` set to `all`. If it does not, stop and tell the owner.

**Expected result:** `dotnet build` from the repo root reports `0 Error(s)`.

**Result:** verified.

---

### Step 6.3: Scaffold the `dbo` schema

**What this step does:** generates entity classes and `K2DboContext` for the K2 tables in the `dbo` schema.

**Files changed:** `src/CgiEnterprise.Infrastructure/Data/Entities/Dbo/` and `src/CgiEnterprise.Infrastructure/Data/Contexts/K2DboContext.cs`. Run with `--force` to regenerate them. Afterward, delete any `*1.cs` entity files and any scaffolded table not in the list (see Notes).

**Why:** `dbo` is the default schema and holds most K2 business tables. Typed entity classes let features use them without writing SQL.

**Table list:** 54 K2 tables. The seven `AspNet*` tables and `__EFMigrationsHistory` are excluded. `AspNet*` belongs to Identity (document 04). Confirmed in `dbo` by the owner's query on 2026-11-29.

**How:** the owner runs this from the repo root, with the database reachable. Replace `<CONNECTION_STRING>` with the value from `appsettings.Development.local.json`:

```bash
dotnet ef dbcontext scaffold \
  "<CONNECTION_STRING>" \
  Microsoft.EntityFrameworkCore.SqlServer \
  --project src/CgiEnterprise.Infrastructure \
  --startup-project src/CgiEnterprise.Api \
  --schema dbo \
  --table dbo.activity --table dbo.application --table dbo.application_type \
  --table dbo.attachments --table dbo.bug_attachment --table dbo.bug_report \
  --table dbo.CAUT --table dbo.CAUT_reason --table dbo.ClaimCatalog \
  --table dbo.comment --table dbo.comment_sync_queue --table dbo.comment_type \
  --table dbo.comment_version --table dbo.customer --table dbo.department \
  --table dbo.email_preference --table dbo.email_type --table dbo.FKModificationLog \
  --table dbo.hold_reason --table dbo.inquiry_template --table dbo.leave \
  --table dbo.leave_type --table dbo.member --table dbo.member_customer_xref \
  --table dbo.member_department_xref --table dbo.member_timesheet_delegate_xref \
  --table dbo.permission --table dbo.pool --table dbo.pool_application_xref \
  --table dbo.pool_member_xref --table dbo.priority --table dbo.project_status \
  --table dbo.PSA --table dbo.PSA_billing_action --table dbo.PSA_lock_override \
  --table dbo.requirements_met_score --table dbo.resolution_contact_method \
  --table dbo.security_role --table dbo.security_role_member_xref \
  --table dbo.security_role_permission_xref --table dbo.setting \
  --table dbo.swivel_change_detail --table dbo.swivel_updates --table dbo.tag \
  --table dbo.task --table dbo.task_status --table dbo.task_type --table dbo.ticket \
  --table dbo.ticket_status --table dbo.ticket_type --table dbo.TicketChangeHistory \
  --table dbo.TicketHistoryChangeTypeLkp --table dbo.TicketHistoryEntityTypeLkp \
  --table dbo.time \
  --output-dir Data/Entities/Dbo \
  --namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo \
  --context K2DboContext \
  --context-dir Data/Contexts \
  --context-namespace CgiEnterprise.Infrastructure.Data.Contexts \
  --no-onconfiguring \
  --use-database-names \
  --force
```

Do not paste the password into a file or a commit.

Notes:

- Qualify every table as `dbo.<name>`. An unqualified `--table ticket` also matches `conv.ticket`, which EF then names `Ticket` while `dbo.ticket` becomes `Ticket1`.
- An unqualified name can also pull in unrelated tables. A stray `member_20261124_tempandy` table was scaffolded this way. Remove it from `K2DboContext` and delete its entity file before building.
- `--schema dbo` limits the run to one schema. Without `--table`, every table in the schema is scaffolded, including `AspNet*`. The command has no option to exclude tables, so the table list is the safe choice (Owner Decision 2).
- `--no-onconfiguring` keeps the connection string out of the generated context.
- `--use-database-names` keeps table and column names as they are in `k2cosd`.
- `K2DboContext` is separate from `AppDbContext`. The two do not share a connection setup.

**Expected result:** `Data/Entities/Dbo/` has one class per listed table, and `Data/Contexts/K2DboContext.cs` exists. `dotnet build` reports `0 Error(s)`.

**Result:** verified.

---

### Step 6.4: Scaffold the `cal` schema

**What this step does:** generates entity classes and `K2CalContext` for the `cal` schema.

**Files changed:** new folder `src/CgiEnterprise.Infrastructure/Data/Entities/Cal/` and new file `Data/Contexts/K2CalContext.cs` (created by the command).

**Why:** Same reason as step 6.3. Each schema has its own folder so the folder name shows the schema.

**Table list:** `calendar`, `holiday`, `month`, `week`.

**How:** the owner runs this from the repo root. Replace `<CONNECTION_STRING>` as in step 6.3.

```bash
dotnet ef dbcontext scaffold \
  "<CONNECTION_STRING>" \
  Microsoft.EntityFrameworkCore.SqlServer \
  --project src/CgiEnterprise.Infrastructure \
  --startup-project src/CgiEnterprise.Api \
  --schema cal \
  --table calendar --table holiday --table month --table week \
  --output-dir Data/Entities/Cal \
  --namespace CgiEnterprise.Infrastructure.Data.Entities.Cal \
  --context K2CalContext \
  --context-dir Data/Contexts \
  --context-namespace CgiEnterprise.Infrastructure.Data.Contexts \
  --no-onconfiguring \
  --use-database-names
```

**Expected result:** `Data/Entities/Cal/` has one class per listed table, and `Data/Contexts/K2CalContext.cs` exists. `dotnet build` reports `0 Error(s)`.

**Result:** verified.

---

### Step 6.5: Scaffold the `rep` schema

**What this step does:** generates entity classes and `K2RepContext` for the `rep` schema.

**Files changed:** new folder `src/CgiEnterprise.Infrastructure/Data/Entities/Rep/` and new file `Data/Contexts/K2RepContext.cs` (created by the command).

**Why:** Same reason as step 6.3.

**Table list:** `input_parm`, `output_parm`, `report`.

**How:** the owner runs this from the repo root. Replace `<CONNECTION_STRING>` as in step 6.3.

```bash
dotnet ef dbcontext scaffold \
  "<CONNECTION_STRING>" \
  Microsoft.EntityFrameworkCore.SqlServer \
  --project src/CgiEnterprise.Infrastructure \
  --startup-project src/CgiEnterprise.Api \
  --schema rep \
  --table input_parm --table output_parm --table report \
  --output-dir Data/Entities/Rep \
  --namespace CgiEnterprise.Infrastructure.Data.Entities.Rep \
  --context K2RepContext \
  --context-dir Data/Contexts \
  --context-namespace CgiEnterprise.Infrastructure.Data.Contexts \
  --no-onconfiguring \
  --use-database-names
```

**Expected result:** `Data/Entities/Rep/` has one class per listed table, and `Data/Contexts/K2RepContext.cs` exists. `dotnet build` reports `0 Error(s)`.

**Result:** verified.

---

### Step 6.6: Create the Identity classes from the scaffolded `dbo` models

**What this step does:** creates the Identity classes in `Data/Identity/`. Each class derives from the matching generic Identity base and adds only the columns the scaffolded `dbo` class has beyond that base.

**Files changed (created):**

| File | Base class | Table | Extra columns |
|---|---|---|---|
| `ApplicationUser.cs` | `IdentityUser<string>` | `AspNetUsers` | 8 K2 columns (listed below) |
| `ApplicationRole.cs` | `IdentityRole<string>` | `AspNetRoles` | none |
| `ApplicationRoleClaim.cs` | `IdentityRoleClaim<string>` | `AspNetRoleClaims` | `NormalizedName`, `DisplayName`, `ClaimId` |
| `ApplicationUserClaim.cs` | `IdentityUserClaim<string>` | `AspNetUserClaims` | none |
| `ApplicationUserLogin.cs` | `IdentityUserLogin<string>` | `AspNetUserLogins` | none |
| `ApplicationUserRole.cs` | `IdentityUserRole<string>` | `AspNetUserRoles` | none |
| `ApplicationUserToken.cs` | `IdentityUserToken<string>` | `AspNetUserTokens` | none |

The base classes already define the standard Identity columns (`Id`, `UserName`, `Email`, `PasswordHash`, and so on). The scaffolded `dbo` classes have the same columns, so nothing is redeclared and nothing is hidden.

**Why:** Identity needs classes that derive from its generic bases. Writing them from the scaffolded models keeps the columns aligned with the database without a manual comparison step.

**The 8 K2 properties on `ApplicationUser`** (all nullable):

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

**How:**

1. Create the seven files in the table above. Each file uses the namespace `CgiEnterprise.Infrastructure.Data.Identity`.
2. Build the Infrastructure project:

   ```bash
   dotnet build src/CgiEnterprise.Infrastructure
   ```

**Expected result:** `dotnet build` reports `0 Error(s)`.

**Result:** build reports `0 Error(s)`. The EF model check showed all seven classes map to their `AspNet*` tables, and `AspNetUsers` has the 8 K2 columns.

**Note:** the scaffolded `dbo` classes stay in `Data/Entities/Dbo/`. They and the Identity classes map the same tables. Use one set for each context. Do not add both to the same `DbContext`.

---

### Step 6.7: Use the Identity classes in the Identity context

**What this step does:** points the Identity context at `ApplicationUser` and the other Identity classes from step 6.6.

**Files changed:**

- `src/CgiEnterprise.Infrastructure/Persistence/AppDbContext.cs` (changed): `IdentityDbContext<IdentityUser, IdentityRole, string>` becomes `IdentityDbContext<ApplicationUser, ApplicationRole, string, ApplicationUserClaim, ApplicationUserRole, ApplicationUserLogin, ApplicationRoleClaim, ApplicationUserToken>`.
- `src/CgiEnterprise.Infrastructure/DependencyInjection.cs` (changed): `AddIdentity` uses `ApplicationUser` and `ApplicationRole`. The user and role stores are registered with the custom claim, role, and token types. The default `AddEntityFrameworkStores` would bind the stock types.
- `src/CgiEnterprise.Infrastructure/Auth/IdentityAuthGateway.cs` (changed): `SignInManager<IdentityUser>` becomes `SignInManager<ApplicationUser>`.

**Why:** Owner Decision 8 in document 04 approved one user type for Auth and the rest of the app. The Identity context must use the classes from step 6.6 so that the columns match the database.

**How:** the agent made these edits. The owner runs the build and tests in the Expected result below.

**Expected result:** `dotnet build` reports `0 Error(s)`. The unit tests pass. The Identity sign-in test from document 04, step 4.8, still returns `200` for login, and the 8 K2 columns are readable on a user row. The last two checks need the database and are run by the owner.

**Result:** build reports `0 Error(s)`. Unit tests: 30 of 30 pass. The EF model maps `ApplicationUser` to `AspNetUsers` with all 8 K2 columns, and each K2 column is nullable. The Swagger sign-in check (step 4.8) was run by the owner and passed.


---

### Step 6.8: Confirm the data model against the database

**What this step does:** checks that the mapped columns exist in `k2cosd` with the expected types, in the right schema.

**Files changed:** none.

**Why:** Scaffolding and mapping both read the database. A column renamed in the database would break the mapping only at query time, so this check runs first. It also confirms the `AspNet*` tables are in `dbo`, as step 6.6 assumes.

**How:** in DataGrip, run:

```sql
SELECT TABLE_SCHEMA, TABLE_NAME, COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE (TABLE_SCHEMA = 'dbo' AND TABLE_NAME IN ('AspNetUsers', 'AspNetRoles', 'AspNetUserRoles'))
   OR TABLE_SCHEMA IN ('cal', 'rep')
ORDER BY TABLE_SCHEMA, TABLE_NAME, ORDINAL_POSITION;
```

Compare the output with the scaffolded classes from steps 6.3 to 6.6. The K2 columns in `AspNetUsers` must all be nullable (`IS_NULLABLE = 'YES'`). If the query returns columns from `cal` or `rep` tables that are not in the scaffold lists, tell the owner. They may be missing from the scaffold.

**Expected result:** every scaffolded property has a matching column with the same type, in the matching schema. Any mismatch is reported to the owner before the mapping is used.

**Result:** verified. All `cal`, `rep`, and `AspNetUsers` columns match the scaffolded classes in name, type, and nullability. The 8 K2 columns on `AspNetUsers` are all nullable. `AspNetRoleClaims` was checked separately: `NormalizedName`, `DisplayName`, and `ClaimId` match `ApplicationRoleClaim.cs` in name, type, and nullability.

---

### Step 6.9: Run the existing tests

**What this step does:** runs the unit and integration tests after the changes.

**Files changed:** none.

**Why:** Confirms the mapping change did not break sign-in or health.

**How:**

```bash
dotnet test tests/CgiEnterprise.UnitTests
dotnet test tests/CgiEnterprise.IntegrationTests
```

**Expected result:** 30 unit tests pass. 6 anonymous integration tests pass. The 3 authenticated tests pass if the `K2Test` keys are set (document 05, step 5.10); otherwise they are skipped.

**Result:** verified. All tests pass.

---

## 6. Verification

| Criterion | Check | Step | Verified |
|---|---|---|---|
| EF tool installed | `dotnet ef --version` starts with `11.` | 6.1 | Verified |
| Design package added | `dotnet build` reports `0 Error(s)` | 6.2 | Verified |
| K2 tables scaffolded | `Data/Entities/Dbo`, `Cal`, `Rep` exist; build passes | 6.3 to 6.5 | Verified |
| Identity classes map the AspNet tables | EF model shows `AspNetUsers` with the 8 K2 columns | 6.6 | Verified |
| ApplicationUser mapped | Build passes; unit tests pass; sign-in (step 4.8) returns `200` | 6.7 Build, unit tests, and sign-in (step 4.8) verified |
| Database matches the model | SQL in step 6.8 matches the classes | 6.8 | Verified |
| Tests still pass | Commands in step 6.9 | 6.9 | Verified |

## 7. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| `dotnet ef` not found | Tool not installed | Run step 6.1 |
| `Unable to create an object of type 'K2DboContext'` (or `K2CalContext`, `K2RepContext`) | Design-time startup cannot read the connection string | Check the `--startup-project` path and that `appsettings.Development.local.json` exists |
| Scaffold writes classes into the wrong folder | `--output-dir` or `--project` path is wrong | Run from the repo root and check the paths in steps 6.3 to 6.5 |
| A table is missing from a schema folder | The table was not in that schema's `--table` list | Add it to the list and re-run only that schema, with `--force`, after checking `git status` |
| `Invalid column name` at runtime after step 6.7 | The mapped column does not exist in `k2cosd` | Stop. Run step 6.8 and tell the owner. Do not change the database |
| Login returns `500` after step 6.7 | A sign-in service still uses `IdentityUser` instead of `ApplicationUser` | Search `src` for `IdentityUser` and change it to `ApplicationUser` |
| Scaffold overwrites a file | `--force` was used, or the output folder already had files | Re-run only the affected schema. Check `git status` first |

## 8. Owner Decisions

| # | Decision | Options | Step | Status |
|---|---|---|---|---|
| 1 | Table names for each schema (`dbo`, `cal`, `rep`) | Resolved: `dbo` 54, `cal` 4, `rep` 3 (listed in steps 6.3 to 6.5). `AspNet*` excluded from `dbo` | 6.3 to 6.5 | Resolved |
| 2 | Scope per schema | Resolved: explicit table list per schema, owner-approved | 6.3 to 6.5 | Resolved |
| 3 | When Document 04 code switches to `ApplicationUser` | Done in this document (step 6.7) | 6.7 | Resolved |
| 4 | Commit the scaffolded entity classes and contexts | Resolved: commit them (generated code in repo) | 6.3 to 6.5 | Resolved |
| 5 | Where the per-schema contexts' connection string comes from at runtime | Resolved: the connection string stays in the appsettings files (the same `appsettings.Development.local.json` pattern used today). This may change later | 6.3 to 6.5 | Resolved |
| 6 | Context per schema or one shared context | Resolved: one context per schema (`K2DboContext`, `K2CalContext`, `K2RepContext`), as already scaffolded | 6.3 to 6.5 | Resolved |

## 9. Source Control

**Files to commit:** the `Infrastructure.csproj` change, the entity folders and contexts (`Data/Entities/*` and `Data/Contexts/*`), the seven files in `Data/Identity/`, the changed `Persistence/AppDbContext.cs`, `DependencyInjection.cs`, and `Auth/IdentityAuthGateway.cs`, and the two docs (`README.md` and `05-Foundation-Validation.md` links) together with this document.

**Do not commit:** `appsettings.Development.local.json`, anything under `/tmp`, `bin/`, or `obj/`, and any file containing the connection string or password.

**Suggested commit message:** `Add data model scaffolding and ApplicationUser mapping (doc 06)`

## 10. Checklist

- [x] Step 6.1: `dotnet ef --version` starts with `11.`
- [x] Step 6.2: `Microsoft.EntityFrameworkCore.Design` added with `PrivateAssets`; build passes
- [x] Step 6.3: `dbo` tables scaffolded into `Data/Entities/Dbo/` with `K2DboContext`; build passes
- [x] Step 6.4: `cal` tables scaffolded into `Data/Entities/Cal/` with `K2CalContext`; build passes
- [x] Step 6.5: `rep` tables scaffolded into `Data/Entities/Rep/` with `K2RepContext`; build passes
- [x] Step 6.6: seven Identity classes created in `Data/Identity/`; `dotnet build` passes
- [x] Step 6.7: Identity context, DI, and `IdentityAuthGateway` use `ApplicationUser`; build, unit tests, and sign-in verified
- [x] Step 6.8: Database columns match the model, in the right schema
- [x] Step 6.9: Unit and integration tests pass
