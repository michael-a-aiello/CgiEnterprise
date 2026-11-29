# 06 - Data Model And Scaffolding

**Navigation:** [Documentation Index](../README.md) | [Documentation Standard](../Documentation-Standard.md) | [Master Handoff](../CgiEnterprise_Master_Handoff_For_Claude.md) | Previous: [05-Foundation-Validation](05-Foundation-Validation.md) | Next: planned

| Field | Value |
|---|---|
| Document | 06-Data-Model-And-Scaffolding |
| Scope | Generate EF Core entity classes from the existing `k2cosd` database for the K2 tables in the `dbo`, `cal`, and `rep` schemas, confirm the `AspNet*` tables match the Identity mapping, and map the 8 K2-added `AspNetUsers` columns through `ApplicationUser` |
| Out of scope | Writing or changing any business table, running EF migrations against `k2cosd`, changing the Identity login flow, feature modules |
| Status | Draft, awaiting owner walkthrough |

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
| `src/CgiEnterprise.Infrastructure/Data/Identity/ApplicationUser.cs` | 6.7 | Created (`ApplicationUser : IdentityUser` with 8 K2 columns) |
| `src/CgiEnterprise.Infrastructure/Data/AppDbContext.cs` | 6.7 | Changed (uses `ApplicationUser`) |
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
| Keep the Identity types for `AspNet*` tables | Document 04 already maps those tables through `IdentityDbContext`. Replacing them would change sign-in. | Keeping the `IdentityUser` from ASP.NET Identity |
| Scaffold `AspNet*` tables to a folder outside the repo | Used only to compare the generated shape with the Identity mapping. Nothing from this output is committed. | A throwaway diff of generated code |
| `--no-onconfiguring` on scaffold | The connection string stays in `appsettings.Development.local.json`, not in code. | Passing the connection string through configuration |
| `ApplicationUser : IdentityUser` for the 8 K2 columns | Approved in document 04, Owner Decision 8. One user type for Auth and the rest of the app. | Extending `IdentityUser` with extra properties |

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

**Result:** not yet verified. Owner runs and reports the version.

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

**Result:** not yet verified.

---

### Step 6.3: Scaffold the `dbo` schema

**What this step does:** generates entity classes and `K2DboContext` for the K2 tables in the `dbo` schema.

**Files changed:** new folders `src/CgiEnterprise.Infrastructure/Data/Entities/Dbo/` and `src/CgiEnterprise.Infrastructure/Data/Contexts/` (created by the command). Nothing existing is overwritten.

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
  --table activity --table application --table application_type \
  --table attachments --table bug_attachment --table bug_report \
  --table CAUT --table CAUT_reason --table ClaimCatalog \
  --table comment --table comment_sync_queue --table comment_type \
  --table comment_version --table customer --table department \
  --table email_preference --table email_type --table FKModificationLog \
  --table hold_reason --table inquiry_template --table leave \
  --table leave_type --table member --table member_customer_xref \
  --table member_department_xref --table member_timesheet_delegate_xref \
  --table permission --table pool --table pool_application_xref \
  --table pool_member_xref --table priority --table project_status \
  --table PSA --table PSA_billing_action --table PSA_lock_override \
  --table requirements_met_score --table resolution_contact_method \
  --table security_role --table security_role_member_xref \
  --table security_role_permission_xref --table setting \
  --table swivel_change_detail --table swivel_updates --table tag \
  --table task --table task_status --table task_type --table ticket \
  --table ticket_status --table ticket_type --table TicketChangeHistory \
  --table TicketHistoryChangeTypeLkp --table TicketHistoryEntityTypeLkp \
  --table time \
  --output-dir Data/Entities/Dbo \
  --namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo \
  --context K2DboContext \
  --context-dir Data/Contexts \
  --context-namespace CgiEnterprise.Infrastructure.Data.Contexts \
  --no-onconfiguring \
  --use-database-names
```

Do not paste the password into a file or a commit.

Notes:

- `--schema dbo` limits the run to one schema. Without `--table`, every table in the schema is scaffolded, including `AspNet*`. The command has no option to exclude tables, so the table list is the safe choice (Owner Decision 2).
- `--no-onconfiguring` keeps the connection string out of the generated context.
- `--use-database-names` keeps table and column names as they are in `k2cosd`.
- `K2DboContext` is separate from `AppDbContext`. The two do not share a connection setup.

**Expected result:** `Data/Entities/Dbo/` has one class per listed table, and `Data/Contexts/K2DboContext.cs` exists. `dotnet build` reports `0 Error(s)`.

**Result:** not yet verified.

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

**Result:** not yet verified.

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

**Result:** not yet verified.

---

### Step 6.6: Scaffold the AspNet* tables to a comparison folder

**What this step does:** generates the `AspNet*` entity classes into a folder outside the repo, so the shape can be compared with the Identity mapping.

**Files changed:** none in the repo. Output goes to `/tmp/k2-aspnet-compare`, which is deleted in item 4 of the How.

**Why:** Document 04 maps these tables through Identity. The generated classes show what the database actually has, so the owner can confirm the two agree. Nothing from this output is used by the app. The Identity tables are assumed to be in `dbo`. Step 6.8 checks this.

**How:**

1. Run the scaffold command with the three tables and the same connection string as step 6.3:

   ```bash
   dotnet ef dbcontext scaffold \
     "<CONNECTION_STRING>" \
     Microsoft.EntityFrameworkCore.SqlServer \
     --project src/CgiEnterprise.Infrastructure \
     --startup-project src/CgiEnterprise.Api \
     --schema dbo \
     --table AspNetUsers --table AspNetRoles --table AspNetUserRoles \
     --output-dir /tmp/k2-aspnet-compare \
     --context AspNetCompareContext \
     --no-onconfiguring \
     --use-database-names
   ```

2. Open `/tmp/k2-aspnet-compare/AspNetUsers.cs` and compare its properties with the expected column table in document 04, step 4.7, item 2. Names and types must match.
3. Confirm the nullable K2 columns (`FirstName`, `LastName`, `ActiveInd`, `EnterpriseId`, `MemberPsaNumber`, `MemberTaxLocation`, `PsaSyncEnabledInd`, `ShortName`) appear in the generated class. They are used in step 6.7.
4. Delete the folder when done:

   ```bash
   rm -r /tmp/k2-aspnet-compare
   ```

**Expected result:** the generated `AspNetUsers` class has every Identity column from document 04 with the same type, plus the 8 K2 columns. The repo has no changes from this step (`git status` shows nothing new under `src/`).

**Result:** not yet verified.

---

### Step 6.7: Map ApplicationUser with the 8 K2 columns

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

**Result:** not yet verified.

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

**Result:** not yet verified.

---

## 6. Verification

| Criterion | Check | Step | Verified |
|---|---|---|---|
| EF tool installed | `dotnet ef --version` starts with `11.` | 6.1 | Pending |
| Design package added | `dotnet build` reports `0 Error(s)` | 6.2 | Pending |
| K2 tables scaffolded | `Data/Entities/Dbo`, `Cal`, `Rep` exist; build passes | 6.3 to 6.5 | Pending |
| Identity columns match | `AspNetUsers.cs` in the compare folder matches document 04 | 6.6 | Pending |
| ApplicationUser mapped | Login returns `200`; K2 columns readable | 6.7 | Pending |
| Database matches the model | SQL in step 6.8 matches the classes | 6.8 | Pending |
| Tests still pass | Commands in step 6.9 | 6.9 | Pending |

## 7. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| `dotnet ef` not found | Tool not installed | Run step 6.1 |
| `Unable to create an object of type 'K2DboContext'` (or `K2CalContext`, `K2RepContext`) | Design-time startup cannot read the connection string | Check the `--startup-project` path and that `appsettings.Development.local.json` exists |
| Scaffold writes classes into the wrong folder | `--output-dir` or `--project` path is wrong | Run from the repo root and check the paths in steps 6.3 to 6.5 |
| A table is missing from a schema folder | The table was not in that schema's `--table` list | Add it to the list and re-run only that schema, with `--force`, after checking `git status` |
| `Invalid column name` at runtime after step 6.7 | The mapped column does not exist in `k2cosd` | Stop. Run step 6.8 and tell the owner. Do not change the database |
| Login returns `500` after step 6.7 | Document 04 code still uses `IdentityUser` | Complete Owner Decision 3 and the dependent change |
| Scaffold overwrites a file | `--force` was used, or the output folder already had files | Re-run only the affected schema. Check `git status` first |

## 8. Owner Decisions

| # | Decision | Options | Step | Status |
|---|---|---|---|---|
| 1 | Table names for each schema (`dbo`, `cal`, `rep`) | Resolved: `dbo` 54, `cal` 4, `rep` 3 (listed in steps 6.3 to 6.5). `AspNet*` excluded from `dbo` | 6.3 to 6.5 | Resolved |
| 2 | Scope per schema | Resolved: explicit table list per schema, owner-approved | 6.3 to 6.5 | Resolved |
| 3 | When Document 04 code switches to `ApplicationUser` | In this document (with 6.7) / In a separate change after 6.7 is verified | 6.7 | Open |
| 4 | Commit the scaffolded entity classes and contexts | Commit them (generated code in repo) / Keep them uncommitted and regenerate on each machine | 6.3 to 6.5 | Open |
| 5 | Where the per-schema contexts' connection string comes from at runtime | `AppDbContext` connection (recommended) / A separate configuration key per schema | 6.3 to 6.5 | Open |
| 6 | Context per schema or one shared context | One context per schema (recommended, regenerate one schema at a time) / One context for all three schemas (one scaffold run with all three `--schema` values) | 6.3 to 6.5 | Open |

## 9. Source Control

**Files to commit:** the `dotnet-ef` reference change (if any), the `Infrastructure.csproj` change, the entity folders and contexts (if Owner Decision 4 says commit), the `ApplicationUser.cs` file, the `AppDbContext.cs` change, and the two docs (`README.md` and `05-Foundation-Validation.md` links) together with this document.

**Do not commit:** `appsettings.Development.local.json`, anything under `/tmp`, `bin/`, or `obj/`, and any file containing the connection string or password.

**Suggested commit message:** `Add data model scaffolding and ApplicationUser mapping (doc 06)`

## 10. Checklist

- [ ] Step 6.1: `dotnet ef --version` starts with `11.`
- [ ] Step 6.2: `Microsoft.EntityFrameworkCore.Design` added with `PrivateAssets`; build passes
- [ ] Step 6.3: `dbo` tables scaffolded into `Data/Entities/Dbo/` with `K2DboContext`; build passes
- [ ] Step 6.4: `cal` tables scaffolded into `Data/Entities/Cal/` with `K2CalContext`; build passes
- [ ] Step 6.5: `rep` tables scaffolded into `Data/Entities/Rep/` with `K2RepContext`; build passes
- [ ] Step 6.6: `AspNet*` shape compared with document 04; compare folder deleted
- [ ] Step 6.7: `ApplicationUser` with 8 K2 columns mapped; `AppDbContext` updated
- [ ] Step 6.8: Database columns match the model, in the right schema
- [ ] Step 6.9: Unit and integration tests pass
