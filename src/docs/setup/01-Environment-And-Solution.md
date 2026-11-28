# 01 - Environment And Solution

**Navigation:** [Documentation Index](../README.md) | [Documentation Standard](../Documentation-Standard.md) | [Master Handoff](../CgiEnterprise_Master_Handoff_For_Claude.md) | Previous: none | Next: [02-React-Foundation](02-React-Foundation.md)

| Field | Value |
|---|---|
| Document | 01-Environment-And-Solution |
| Scope | Developer machine, .NET 11 SDK pin, shared build settings, Clean Architecture solution, project references, build and test validation, Rider, Git ignore rules |
| Out of scope | React/Vite/Tailwind (02), backend packages, Serilog, Swagger, EF Core, health check (03), authentication (04), end-to-end validation (05) |
| Status | Draft, awaiting owner walkthrough |

---

## 1. Purpose

When this document is complete, you have:

- The .NET 11.0.100 SDK installed, and the repository pinned to it.
- Shared build settings in one file, `Directory.Build.props`.
- A solution, `CgiEnterprise.slnx`, with four application projects and two test projects.
- Project references that follow the approved dependency direction.
- A solution that builds and runs its tests with `dotnet build` and `dotnet test`.
- Git ignore rules that keep build output, editor state, and secrets out of the repository.

No feature code is written here. This document creates structure only.

### 1.1 Files created or changed by this document

| File or folder | Step | Action |
|---|---|---|
| `global.json` | 4.2 | Created |
| `Directory.Build.props` | 5 | Created |
| `src/CgiEnterprise.Domain/` | 6.1 | Created (project) |
| `src/CgiEnterprise.Application/` | 6.2 | Created (project) and `UseCases/` folder |
| `src/CgiEnterprise.Infrastructure/` | 6.3 | Created (project) |
| `src/CgiEnterprise.Api/` | 6.4 | Created (project), template sample files removed |
| `tests/CgiEnterprise.UnitTests/` | 6.5 | Created (project) |
| `tests/CgiEnterprise.IntegrationTests/` | 6.6 | Created (project) |
| `CgiEnterprise.slnx` | 6 | Created and projects added |
| Project files (`.csproj`) | 7 | Changed (references added) |
| `.gitignore` | 8.1 | Changed |

---

## 2. Why These Choices

| Choice | Reason | Familiar .NET equivalent |
|---|---|---|
| .NET 11 (STS) | Approved target framework. The 11.0 release is supported through 2028-11-14. | Same as any .NET target |
| `global.json` SDK pin | Every developer and every build uses the same SDK, even when other SDKs are installed side by side. | Pinning an SDK in a build pipeline |
| `Directory.Build.props` | Shared compiler settings live in one file, so projects cannot drift apart. | A shared `.props` or `Directory.Build.props` in a legacy solution |
| Clean Architecture projects | Approved. Dependencies point inward: Domain has no project dependencies, and Application depends only on Domain. | Same layering you already use |
| `.slnx` solution format | The XML solution format that current SDKs generate. It is easier to diff in Git than the legacy `.sln`. | A `.sln` with a simpler file layout |
| Use Case folders in Application | Approved direction: Feature -> Use Case -> Infrastructure. The folder exists now so the convention is in place before the first feature. | Service classes grouped by feature |
| No MediatR, no generic repositories | Approved. Nothing is added for either in this document. | Not applicable |

---

## 3. Prerequisites

Run each check before starting. The "Observed" column records what was seen on the target machine (macOS, arm64) on 2026-11-26. Re-run the check if you are on a different machine.

| Tool | Required | Observed | Action if missing |
|---|---|---|---|
| macOS | Current | 27.2.1 | None |
| .NET SDK 11.0.100 | Yes | Installed (see Result of step 4.1) | Install in step 4.1 |
| Node.js | 20.19+ or 22.12+ (needed by Vite in document 02) | v26.2.0 | Not needed for this document |
| Git | 2.40+ | Installed | None |
| JetBrains Rider | 2025.2 or later (opens `.slnx` natively) | Installed through JetBrains Toolbox. Version not yet verified. | Update through Toolbox |
| Database | SQL Server at `10.0.0.168,1433` | Not used in this document | Tested in document 03 |

### 3.1 Check the toolchain

```bash
dotnet --list-sdks
node --version
git --version
```

Expected: `dotnet --list-sdks` lists `11.0.100` along with older SDKs. Older SDKs can stay installed. They do not affect this repository once `global.json` is in place.

---

## 4. Step: Install And Pin The .NET 11 SDK

### 4.1 Step: Install the SDK

**What this step does:** installs the .NET 11.0.100 SDK on the machine.

**Files changed:** none in the repository. The SDK installs under `/usr/local/share/dotnet/`.

**Why:** the repository needs the 11.0.100 SDK to build. Older SDKs can coexist, so installing 11 does not remove 8, 9, or 10.

**How:**

1. Open `https://dotnet.microsoft.com/download/dotnet/11.0` and download the **SDK** installer for macOS arm64. The runtime alone is not enough.
2. Run the `.pkg` file and follow the prompts.
3. Check the install:

```bash
dotnet --list-sdks
```

**Expected result:** a line starting with `11.0.100`.

**Result:** `dotnet --list-sdks` on 2026-11-26 shows `11.0.100 [/usr/local/share/dotnet/sdk]` alongside 8.0.414, 10.0.100, and 10.0.203. The SDK is installed.

### 4.2 Step: Pin the SDK for the repository

**What this step does:** creates `global.json` at the repository root, so `dotnet` uses SDK 11.0.100 for every folder in the repository.

**Files changed:** `global.json` created at the repository root.

**Why:** the SDK is found by walking up the folder tree from wherever `dotnet` runs. Putting the file at the root covers `src/`, `tests/`, and any folder below them. The `latestFeature` roll-forward allows newer 11.0.x SDKs but refuses to run on .NET 10.

**How:**

```bash
cd /Users/maiello/Dev/CgiEnterprise
dotnet new globaljson --sdk-version 11.0.100 --roll-forward latestFeature --force
```

`--force` overwrites an existing `global.json`. No `global.json` existed before this step, so nothing is lost.

The file content should be:

```json
{
  "sdk": {
    "rollForward": "latestFeature",
    "version": "11.0.100"
  }
}
```

**Expected result:** running `dotnet --version` from inside the repository prints `11.0.100` (or a later 11.0.x).

**Result:** `global.json` exists at the repository root with the content above. `dotnet --version` from the repository was not re-run in this pass. The owner should run it.

---

## 5. Step: Create The Shared Build Settings

**What this step does:** creates `Directory.Build.props`, which holds settings shared by every project in the solution.

**Files changed:** `Directory.Build.props` created at the repository root.

**Why:** MSBuild, the .NET build engine, reads `Directory.Build.props` automatically for every project under the folder where it lives. One file gives all projects the same target framework and compiler settings. A file at the root covers `src/` and `tests/`.

**How:**

Create `/Users/maiello/Dev/CgiEnterprise/Directory.Build.props` with this content:

```xml
<Project>
    <PropertyGroup>
        <TargetFramework>net11.0</TargetFramework>
        <Nullable>enable</Nullable>
        <ImplicitUsings>enable</ImplicitUsings>
        <LangVersion>latest</LangVersion>
        <TreatWarningsAsErrors>false</TreatWarningsAsErrors>
    </PropertyGroup>
</Project>
```

What each setting does:

| Setting | Meaning |
|---|---|
| `TargetFramework` `net11.0` | Compile every project for .NET 11. |
| `Nullable` `enable` | Flags null mistakes at compile time (`string?` means "may be null"). |
| `ImplicitUsings` `enable` | Imports common namespaces such as `System` and `System.Linq` automatically. |
| `LangVersion` `latest` | Uses the newest C# language features the SDK supports. |
| `TreatWarningsAsErrors` `false` | Warnings are reported but do not fail the build. Revisit once the code has more than scaffolding. |

Generated project files also write their own `TargetFramework`. Step 6 removes the duplicates.

**Expected result:** the file exists at the repository root, next to `global.json`.

**Result:** `Directory.Build.props` exists with the content above. The `TargetFramework` duplicates were not checked against each project file in this pass. Section 9 covers that check.

---

## 6. Step: Create The Projects

**What this step does:** creates six projects, adds them to `CgiEnterprise.slnx`, and removes template sample files.

**Files changed:**

- Created: the six project folders and their `.csproj` files.
- Created: `CgiEnterprise.slnx`, which holds the project list.
- Deleted from the Domain, Application, and Infrastructure projects: the template `Class1.cs`.
- Deleted from the Api project: the template `WeatherForecast.cs` and `Controllers/WeatherForecastController.cs`.

**Why:** each project is a separate compilation unit with its own boundary. Separate projects make the layering enforceable: a forbidden reference fails at build time, not in code review.

**How:** run each block from the repository root, in order.

### 6.1 Domain

Domain holds entities, value objects, and business rules. It has no framework dependencies.

```bash
dotnet new classlib -n CgiEnterprise.Domain -o src/CgiEnterprise.Domain
dotnet sln CgiEnterprise.slnx add src/CgiEnterprise.Domain/CgiEnterprise.Domain.csproj
rm src/CgiEnterprise.Domain/Class1.cs
```

### 6.2 Application

Application holds Use Cases. It depends only on Domain.

```bash
dotnet new classlib -n CgiEnterprise.Application -o src/CgiEnterprise.Application
dotnet sln CgiEnterprise.slnx add src/CgiEnterprise.Application/CgiEnterprise.Application.csproj
rm src/CgiEnterprise.Application/Class1.cs
mkdir -p src/CgiEnterprise.Application/UseCases
touch src/CgiEnterprise.Application/UseCases/.gitkeep
```

Git does not track empty folders. The `.gitkeep` file keeps `UseCases/` in the repository. Feature folders are not created here because no features have been designed. Future Use Cases go under `UseCases/<Feature>/<UseCaseName>/`.

### 6.3 Infrastructure

Infrastructure holds EF Core, Identity, and external services.

```bash
dotnet new classlib -n CgiEnterprise.Infrastructure -o src/CgiEnterprise.Infrastructure
dotnet sln CgiEnterprise.slnx add src/CgiEnterprise.Infrastructure/CgiEnterprise.Infrastructure.csproj
rm src/CgiEnterprise.Infrastructure/Class1.cs
```

### 6.4 Api

Api is the ASP.NET Core Web API host.

```bash
dotnet new webapi -n CgiEnterprise.Api -o src/CgiEnterprise.Api --use-controllers
dotnet sln CgiEnterprise.slnx add src/CgiEnterprise.Api/CgiEnterprise.Api.csproj
rm src/CgiEnterprise.Api/WeatherForecast.cs
rm src/CgiEnterprise.Api/Controllers/WeatherForecastController.cs
```

`--use-controllers` is required. Without it, the template generates minimal API endpoints, and the approved direction is controllers. Keep `Program.cs` and `appsettings*.json`. Document 03 rewrites `Program.cs`.

### 6.5 Unit tests

```bash
dotnet new xunit -n CgiEnterprise.UnitTests -o tests/CgiEnterprise.UnitTests
dotnet sln CgiEnterprise.slnx add tests/CgiEnterprise.UnitTests/CgiEnterprise.UnitTests.csproj
```

### 6.6 Integration tests

```bash
dotnet new xunit -n CgiEnterprise.IntegrationTests -o tests/CgiEnterprise.IntegrationTests
dotnet sln CgiEnterprise.slnx add tests/CgiEnterprise.IntegrationTests/CgiEnterprise.IntegrationTests.csproj
```

### 6.7 Check the solution contents

```bash
dotnet sln CgiEnterprise.slnx list
```

**Expected result:** six entries, under `src/` and `tests/`.

**Result (observed 2026-11-26):** `CgiEnterprise.slnx` lists the four `src/` projects and the two `tests/` projects. The Domain, Application, and Infrastructure template `Class1.cs` files are gone. The Api `Controllers/` folder contains only `HealthController.cs`, so the template weather sample was removed and the health controller from document 03 is in its place. The template `CgiEnterprise.Api.http` file is still in the Api folder. It is a manual HTTP request file and does not affect the build.

Note: the xunit template's sample test file is still in `tests/CgiEnterprise.UnitTests/`. The unit test sample is not removed in this document.

---

## 7. Step: Configure Project References

**What this step does:** adds `ProjectReference` entries so each project can use the projects it depends on, and nothing more.

**Files changed:** the `.csproj` file of each project that depends on another project.

**Why:** the dependency direction is the rule that keeps the architecture clean.

```
Api -> Application -> Domain
Infrastructure -> Application
Infrastructure -> Domain
UnitTests -> Application, Domain
IntegrationTests -> Api, Infrastructure
```

Application and Domain must never reference Infrastructure or Api. That is what keeps business rules independent of the database and the web host.

**How:** run each command from the repository root.

```bash
# Application depends on Domain
dotnet add src/CgiEnterprise.Application reference src/CgiEnterprise.Domain

# Infrastructure depends on Application and Domain
dotnet add src/CgiEnterprise.Infrastructure reference src/CgiEnterprise.Application
dotnet add src/CgiEnterprise.Infrastructure reference src/CgiEnterprise.Domain

# Api depends on Application and Infrastructure (see Owner Decision 1)
dotnet add src/CgiEnterprise.Api reference src/CgiEnterprise.Application
dotnet add src/CgiEnterprise.Api reference src/CgiEnterprise.Infrastructure

# Unit tests
dotnet add tests/CgiEnterprise.UnitTests reference src/CgiEnterprise.Application
dotnet add tests/CgiEnterprise.UnitTests reference src/CgiEnterprise.Domain

# Integration tests
dotnet add tests/CgiEnterprise.IntegrationTests reference src/CgiEnterprise.Api
dotnet add tests/CgiEnterprise.IntegrationTests reference src/CgiEnterprise.Infrastructure
```

**Expected result:** `dotnet list <project> reference` shows the lists in section 9.

**Result (observed 2026-11-26):** the `.csproj` files match the lists above. Application references Domain. Infrastructure references Application and Domain. Api references Application and Infrastructure. Integration tests reference Api and Infrastructure. The Domain project has no references.

---

## 8. Step: Update Git Ignore Rules

### 8.1 Step: Ignore local state and secrets

**What this step does:** adds ignore rules for macOS files, Rider per-developer state, frontend build output, local secrets, and logs.

**Files changed:** `.gitignore` at the repository root (changed).

**Why:** these files are generated per machine, or they hold secrets. They must not be committed.

**How:** add the following block to the end of `.gitignore`. Keep the existing lines.

```gitignore
# macOS
.DS_Store

# Rider per-developer state
.idea/
*.DotSettings.user

# Frontend (created in 02)
node_modules/
src/cgi-enterprise-ui/dist/

# Local secrets and overrides (see 03)
appsettings.Development.local.json
secrets.json

# Runtime logs written by Serilog (see 03)
logs/
```

**Expected result:** `git status` does not list `.DS_Store`, `.idea/`, `bin/`, `obj/`, `logs/`, or `appsettings.Development.local.json`.

**Result (observed 2026-11-26):** the rules above are present in `.gitignore`. The file was not changed further in this pass.

### 8.2 Step: Commit the solution

**What this step does:** creates the first commit for the project structure.

**Files changed:** none beyond the files listed in section 1.1. This step records them in Git.

**Why:** a commit marks a known-good state that the team can return to.

**How:**

```bash
git status
git add .gitignore Directory.Build.props global.json CgiEnterprise.slnx src tests
git status
```

Review the second `git status`. Confirm that no `bin/`, `obj/`, `.idea/`, `.DS_Store`, `logs/`, or `appsettings.Development.local.json` file is staged. Then commit:

```bash
git commit -m "Create CgiEnterprise solution with Clean Architecture projects

Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>"
```

**Expected result:** `git log --oneline` shows the commit.

**Result (observed 2026-11-26):** the repository already has commits after this setup. Commit history includes Serilog, health check, and documentation commits. The owner made these commits. Do not create a new commit for this step unless it is still needed. Check with `git log --oneline` first.

---

## 9. Verification

Run each command from the repository root. The owner runs these.

| Check | Command | Expected |
|---|---|---|
| SDK pin | `dotnet --version` | `11.0.100` or later 11.0.x |
| Solution contents | `dotnet sln CgiEnterprise.slnx list` | Six projects |
| Domain references | `dotnet list src/CgiEnterprise.Domain reference` | `There are no ProjectReference items` |
| Application references | `dotnet list src/CgiEnterprise.Application reference` | Domain |
| Infrastructure references | `dotnet list src/CgiEnterprise.Infrastructure reference` | Application, Domain |
| Api references | `dotnet list src/CgiEnterprise.Api reference` | Application, Infrastructure |
| Build | `dotnet build CgiEnterprise.slnx` | `Build succeeded.` with `0 Error(s)` |
| Tests | `dotnet test CgiEnterprise.slnx` | The xunit sample test passes. Integration tests report 0 tests. |
| Target framework | Open each `.csproj` | No `TargetFramework` line left over from the template |

**Result:** the checks were not run in this documentation pass. The reference lists and project list were checked by reading the files (see steps 6.7 and 7). Build and test results must come from the owner's machine.

---

## 10. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| `dotnet --version` prints `10.0.203` inside the repository | `global.json` is missing or not in an ancestor folder | Run the command in step 4.2 from the repository root. |
| `A compatible .NET SDK was not found` | `global.json` requires 11.0.100 but that SDK is not installed | Complete step 4.1. |
| `dotnet new webapi` generates minimal API code | `--use-controllers` was left out | Delete the generated project folder and rerun the command in 6.4. |
| `dotnet sln` says the solution file is not found | Command run outside the repository root | Run from the folder that contains `CgiEnterprise.slnx`. |
| Build fails with `Duplicate 'TargetFramework'` | `TargetFramework` is in both `Directory.Build.props` and a `.csproj` | Remove the `TargetFramework` element from the `.csproj`. |
| Rider cannot open `.slnx` | Rider is older than 2025.2 | Update through JetBrains Toolbox. |
| `git status` lists `bin/` or `obj/` | `.gitignore` was edited in the wrong folder | Confirm `.gitignore` is at the repository root. |
| xunit sample test not found in Rider | Indexing still running | Wait for indexing to finish, then rebuild. |

---

## 11. Owner Decisions

| # | Decision | Options | Status |
|---|---|---|---|
| 1 | Does Api reference Infrastructure? (Step 7) | (a) Yes, so `Program.cs` can register Infrastructure services. (b) No, and use a separate composition-root project. | Approved: (a). `Program.cs` is the composition root. Option (b) would be larger and must be decided before document 03. |
| 2 | Ignore all of `.idea/`? (Step 8.1) | (a) Ignore all. (b) Share selected Rider run configurations. | Approved: (a). Shared run configurations can be added later in a separate change. |
| 3 | Database tool on macOS (Prerequisites) | (a) DataGrip. (b) SSMS. | SSMS is Windows-only and does not run on macOS. DataGrip is the database tool for this project. |

---

## 12. Source Control

| Item | Commit? | Why |
|---|---|---|
| `CgiEnterprise.slnx`, `global.json`, `Directory.Build.props` | Yes | Shared solution and build settings. |
| `src/`, `tests/` (source and `.csproj`) | Yes | The code. |
| `src/docs/` | Yes | The documentation. |
| `bin/`, `obj/` | No | Build output, generated per machine. |
| `.idea/`, `*.DotSettings.user` | No | Rider per-developer state. |
| `.DS_Store` | No | macOS metadata. |
| `logs/` | No | Runtime logs. |
| `appsettings.Development.local.json`, `secrets.json` | No | Local secrets. Never commit. |
| `node_modules/` | No | Frontend dependencies, restored by `npm install`. |

---

## 13. Completion Checklist

- [ ] .NET 11.0.100 SDK installed. `dotnet --list-sdks` shows it.
- [ ] `global.json` pins 11.0.100 with `latestFeature`.
- [ ] `Directory.Build.props` exists at the repository root.
- [ ] Six projects exist. `dotnet sln CgiEnterprise.slnx list` shows all six.
- [ ] Template `Class1.cs`, `WeatherForecast.cs`, and `WeatherForecastController.cs` are removed.
- [ ] Project references match section 7 and section 9.
- [ ] `.gitignore` has the rules from step 8.1.
- [ ] `dotnet build CgiEnterprise.slnx` succeeds with 0 errors. (Owner runs.)
- [ ] `dotnet test CgiEnterprise.slnx` passes. (Owner runs.)
- [ ] Rider opens the solution, indexes, and builds. (Owner runs.)

When every box is checked, continue to [02-React-Foundation](02-React-Foundation.md).
