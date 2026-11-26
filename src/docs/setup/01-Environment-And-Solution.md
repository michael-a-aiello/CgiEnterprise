# 01 - Environment And Solution

**Navigation:** [Documentation Index](../README.md) | [Master Handoff](../CgiEnterprise_Master_Handoff_For_Claude.md) | Next: 02-React-Foundation (planned)

| Item | Value |
|---|---|
| Document | 01-Environment-And-Solution |
| Scope | Developer machine, repository, .NET solution, backend project structure, Rider, Git, build validation |
| Out of scope | React/Vite/Tailwind (02), backend packages and Serilog/OpenAPI/EF Core (03), authentication (04), end-to-end validation (05) |
| Status | Draft for owner review |

---

## 1. Purpose

This document takes a developer from a clean macOS machine with an empty repository to a solution that builds with the approved Clean Architecture project layout. When this document is complete:

- The .NET 11 SDK is installed and pinned for the repository.
- The `CgiEnterprise.slnx` solution contains the four application projects and two test projects.
- Project references match the approved dependency direction.
- Rider opens and builds the solution.
- Git tracks the repository with a sensible `.gitignore`.
- `dotnet build` and `dotnet test` both succeed.

No feature code is written here. This is structure only.

---

## 2. Why These Choices

| Choice | Reason |
|---|---|
| .NET 11 (STS) | Approved target framework. The 11.0 channel is released (GA 2026-11-10) and supported until 2028-11-14. |
| `global.json` SDK pin | Every developer and every build uses the same SDK, regardless of what else is installed. The machine currently has 10.0.203 side by side, so the pin matters. |
| Clean Architecture projects | Approved. Dependencies point inward so Domain has no framework dependencies and Application has no infrastructure dependencies. |
| `.slnx` solution format | The `CgiEnterprise.slnx` file already exists. It is the XML-based solution format that current SDKs generate by default and is easier to diff in Git than the legacy `.sln`. |
| Directory.Build.props | Shared compiler settings live in one file so projects cannot drift apart. |
| Use Case folder convention (Application) | Approved direction: Feature -> Use Case -> Infrastructure. The folders are created now so the convention exists before the first feature. |
| No MediatR, no generic repositories | Approved. Nothing is added for them in this document. |

---

## 3. Prerequisites

Check each item before continuing. The versions below were observed on the target machine on 2026-11-26 unless noted.

| Tool | Required | Observed | Action |
|---|---|---|---|
| macOS | Current | 27.2.1 | None |
| .NET SDK 11.0.100 | Yes | Not installed (10.0.100, 10.0.203, 9.0.305, 8.0.414 installed) | Install in step 4.1 |
| Node.js | 20.19+ or 22.12+ (needed for Vite 7/React 19 tooling in step 02) | v26.2.0 | None now |
| Git | 2.40+ | Installed (`/usr/bin/git`) | None |
| JetBrains Rider | Current | Installed through JetBrains Toolbox | Confirm it is 2025.2 or later so `.slnx` opens natively |
| SQL Server access | Dev server `10.0.168,1433` | Not tested in this document | Tested in 03 |
| SSMS | Optional | **SSMS is Windows-only and does not run on macOS** | Use DataGrip for queries on this machine (owner's standard database tool). Use SSMS only from a Windows machine. |

### 3.1 Verify the current toolchain

```bash
dotnet --list-sdks
node --version
git --version
```

Expected output includes a line beginning with `11.0.100` after step 4.1. Before that, the list shows only 8.0, 9.0, and 10.0 entries.

---

## 4. Install And Pin The .NET 11 SDK

### 4.1 Install the SDK

Use the official installer for macOS arm64 from the .NET download page for version 11.0 (`https://dotnet.microsoft.com/download/dotnet/11.0`), choosing the **SDK** (not only the runtime). Run the `.pkg`.

Alternative, if you prefer Homebrew and the cask currently resolves to 11.x:

```bash
brew install --cask dotnet-sdk
```

Homebrew may lag behind the official release. Confirm the version after installing.

Verify:

```bash
dotnet --list-sdks
```

Expected: a line `11.0.100 [/usr/local/share/dotnet/sdk]` (or the path used by your installer).

The older SDKs can remain installed. They do not interfere once `global.json` is in place.

### 4.2 Pin the SDK for the repository

`global.json` goes in the **git root** (`/Users/maiello/Dev/CgiEnterprise/`), next to `CgiEnterprise.slnx`. It does not go in `src/`. The SDK finds it by walking up from the folder where you run `dotnet`, so placing it at the root covers `src/`, `tests/`, and any folder beneath them.

```bash
cd /Users/maiello/Dev/CgiEnterprise
dotnet new globaljson --sdk-version 11.0.100 --roll-forward latestFeature --force
```

This creates `global.json`:

```json
{
  "sdk": {
    "version": "11.0.100",
    "rollForward": "latestFeature"
  }
}
```

`latestFeature` allows 11.0.x feature bands newer than 11.0.100 but refuses to silently run on .NET 10.

Verify:

```bash
cd /Users/maiello/Dev/CgiEnterprise
dotnet --version
```

Expected: `11.0.100` (or a later 11.0.x). If the output is `10.0.203`, `global.json` is missing or in the wrong folder.

---

## 5. Repository Layout

The target layout is:

```
CgiEnterprise/                         (git root)
├── .gitignore
├── CgiEnterprise.slnx
├── Directory.Build.props
├── global.json
├── src/
│   ├── docs/                          (documentation, source-controlled)
│   │   ├── CgiEnterprise_Master_Handoff_For_Claude.md
│   │   └── setup/
│   │       └── 01-Environment-And-Solution.md
│   ├── CgiEnterprise.Api/             (ASP.NET Core Web API)
│   ├── CgiEnterprise.Application/     (Use Cases)
│   ├── CgiEnterprise.Domain/          (Entities, value objects, domain rules)
│   ├── CgiEnterprise.Infrastructure/  (EF Core, Identity, external services)
│   └── cgi-enterprise-ui/             (React frontend, created in 02)
└── tests/
    ├── CgiEnterprise.UnitTests/
    └── CgiEnterprise.IntegrationTests/
```

The frontend folder is created in document 02. Do not create it in this step.

The existing `src/docs/` folder is the documentation location. The `setup/` subfolder was created for this document series. See the [Documentation Index](../README.md).

---

## 6. Create The Shared Build Settings

`Directory.Build.props` is an XML file with the file name `Directory.Build.props` (the extension is `.props`, not `.xml` or nothing). MSBuild, the .NET build engine, automatically reads it for every project under the folder where it lives. Putting it at the repository root applies it to all projects.

### 6.1 Create the file

Location: `/Users/maiello/Dev/CgiEnterprise/Directory.Build.props`. It sits next to `global.json` and `CgiEnterprise.slnx`, not inside `src/`.

Option A, terminal:

```bash
cd /Users/maiello/Dev/CgiEnterprise
touch Directory.Build.props
open -e Directory.Build.props
```

Option B, Rider: right-click the repository root folder in the **Project** view, choose **New > File**, and type `Directory.Build.props`.

Paste the content below into the file and save it.

### 6.2 File content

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
| `Nullable` `enable` | Turn on nullable reference types so null mistakes are flagged at compile time (familiar to C# developers as `string?`). |
| `ImplicitUsings` `enable` | Automatically import common namespaces such as `System` and `System.Linq`. |
| `LangVersion` `latest` | Use the newest C# language features the SDK supports. |
| `TreatWarningsAsErrors` `false` | Warnings are reported but do not fail the build. |

### 6.3 Verify the file

This check requires the projects from section 7. Run it after section 7 is complete:

```bash
dotnet build CgiEnterprise.slnx
```

Expected: `Build succeeded.` Then open any generated `.csproj` (for example `src/CgiEnterprise.Domain/CgiEnterprise.Domain.csproj`) and confirm `TargetFramework` is `net11.0`. If a `.csproj` still has its own `TargetFramework` line, remove it so the shared value applies.

Notes:

- `TargetFramework` is set here so each project does not repeat it. The `dotnet new` templates write their own `TargetFramework` element. Remove the duplicate from each generated `.csproj` after creating it so there is one source of truth.
- `TreatWarningsAsErrors` stays `false` for now. Revisit once the codebase has more than scaffolding.

---

## 7. Create The Projects

Run these commands from the repository root, in order. Each command creates a project and adds it to the solution.

### 7.1 Domain

```bash
dotnet new classlib -n CgiEnterprise.Domain -o src/CgiEnterprise.Domain
dotnet sln CgiEnterprise.slnx add src/CgiEnterprise.Domain/CgiEnterprise.Domain.csproj
```

Remove the template file `src/CgiEnterprise.Domain/Class1.cs`.

### 7.2 Application

```bash
dotnet new classlib -n CgiEnterprise.Application -o src/CgiEnterprise.Application
dotnet sln CgiEnterprise.slnx add src/CgiEnterprise.Application/CgiEnterprise.Application.csproj
```

Remove `src/CgiEnterprise.Application/Class1.cs`.

Create the Use Case convention folder (empty folders are not tracked by Git, so add a `.gitkeep`):

```bash
mkdir -p src/CgiEnterprise.Application/UseCases
touch src/CgiEnterprise.Application/UseCases/.gitkeep
```

Use Cases are grouped by feature under `UseCases/<Feature>/<UseCaseName>/`. No feature folders are created in this document because no features have been designed.

### 7.3 Infrastructure

```bash
dotnet new classlib -n CgiEnterprise.Infrastructure -o src/CgiEnterprise.Infrastructure
dotnet sln CgiEnterprise.slnx add src/CgiEnterprise.Infrastructure/CgiEnterprise.Infrastructure.csproj
```

Remove `src/CgiEnterprise.Infrastructure/Class1.cs`.

### 7.4 Api

```bash
dotnet new webapi -n CgiEnterprise.Api -o src/CgiEnterprise.Api --use-controllers
dotnet sln CgiEnterprise.slnx add src/CgiEnterprise.Api/CgiEnterprise.Api.csproj
```

`--use-controllers` is required. Without it, the template generates minimal API endpoints, and the approved direction is controllers.

Delete the template's sample `WeatherForecast.cs` and `Controllers/WeatherForecastController.cs` files. Keep `Program.cs` and `appsettings*.json`. Document 03 rewrites `Program.cs`.

### 7.5 Unit tests

```bash
dotnet new xunit -n CgiEnterprise.UnitTests -o tests/CgiEnterprise.UnitTests
dotnet sln CgiEnterprise.slnx add tests/CgiEnterprise.UnitTests/CgiEnterprise.UnitTests.csproj
```

### 7.6 Integration tests

```bash
dotnet new xunit -n CgiEnterprise.IntegrationTests -o tests/CgiEnterprise.IntegrationTests
dotnet sln CgiEnterprise.slnx add tests/CgiEnterprise.IntegrationTests/CgiEnterprise.IntegrationTests.csproj
```

### 7.7 Verify the solution contents

```bash
dotnet sln CgiEnterprise.slnx list
```

Expected: six entries, one per project, with paths under `src/` and `tests/`.

---

## 8. Configure Project References

The approved dependency direction is:

```
Api -> Application -> Domain
Infrastructure -> Application
Infrastructure -> Domain
UnitTests -> Application, Domain
IntegrationTests -> Api, Infrastructure
```

Run each command below from the repository root.

```bash
# Application depends on Domain
dotnet add src/CgiEnterprise.Application reference src/CgiEnterprise.Domain

# Infrastructure depends on Application and Domain
dotnet add src/CgiEnterprise.Infrastructure reference src/CgiEnterprise.Application
dotnet add src/CgiEnterprise.Infrastructure reference src/CgiEnterprise.Domain

# Api depends on Application
dotnet add src/CgiEnterprise.Api reference src/CgiEnterprise.Application

# Api references Infrastructure so Program.cs can register Infrastructure services
dotnet add src/CgiEnterprise.Api reference src/CgiEnterprise.Infrastructure

# Unit tests
dotnet add tests/CgiEnterprise.UnitTests reference src/CgiEnterprise.Application
dotnet add tests/CgiEnterprise.UnitTests reference src/CgiEnterprise.Domain

# Integration tests
dotnet add tests/CgiEnterprise.IntegrationTests reference src/CgiEnterprise.Api
dotnet add tests/CgiEnterprise.IntegrationTests reference src/CgiEnterprise.Infrastructure
```

### 8.1 Why Api references Infrastructure

The handoff says Api depends on Application and Application depends on Domain. It does not say whether Api may reference Infrastructure. In ASP.NET Core, `Program.cs` is the composition root: it is where `AddDbContext`, Identity, and other infrastructure services get registered. Without an Api -> Infrastructure reference, that registration code would have to live in Application or move elsewhere, which breaks the layering.

The reference is one-directional. Application and Domain never reference Infrastructure or Api.

This is a decision for owner confirmation. If the owner prefers that Api does not reference Infrastructure, the alternative is a separate composition-root project. That change is larger, so it should be decided before document 03.

### 8.2 Verify the references

```bash
dotnet list src/CgiEnterprise.Application reference
dotnet list src/CgiEnterprise.Infrastructure reference
dotnet list src/CgiEnterprise.Api reference
dotnet list src/CgiEnterprise.Domain reference
```

Expected:

| Project | References |
|---|---|
| Domain | none |
| Application | Domain |
| Infrastructure | Application, Domain |
| Api | Application, Infrastructure |

---

## 9. Build And Test Validation

Run from the repository root:

```bash
dotnet restore CgiEnterprise.slnx
dotnet build CgiEnterprise.slnx
dotnet test CgiEnterprise.slnx
```

Expected:

- `restore` completes with no errors.
- `build` ends with `Build succeeded.` and `0 Error(s)`.
- `test` reports the sample test from `CgiEnterprise.UnitTests` as passed. The `xunit` template includes one passing sample test. Integration tests report zero tests.

Also confirm the SDK actually used is the pinned one:

```bash
dotnet --version
```

---

## 10. Rider Configuration

1. Open Rider. Choose **Open** and select `/Users/maiello/Dev/CgiEnterprise/CgiEnterprise.slnx`.
2. If Rider prompts about the .NET SDK, choose the SDK 11.0.100 installation. Rider reads `global.json` automatically, so the path should already match.
3. Wait for indexing to finish.
4. Open **Solution Explorer** and confirm the folder structure matches section 5.
5. Build with **Build > Build Solution** (Cmd+F9). Confirm no errors.
6. Run the unit tests from the **Unit Tests** explorer. Confirm the sample test passes.

Recommended Rider setting: **Settings > Build, Execution, Deployment > Toolset and Build** should show the build tool as **dotnet CLI** unless you have a specific reason to use MSBuild directly.

If Rider reports that it cannot open the `.slnx`, update Rider to 2025.2 or later through Toolbox. Do not convert the solution back to `.sln` as a workaround without owner approval.

---

## 11. Git Configuration

The repository has no commits yet. This step creates the first commit.

### 11.1 Update `.gitignore`

The existing `.gitignore` covers `bin/`, `obj/`, `/packages/`, `riderModule.iml`, and `/_ReSharper.Caches/`. Add the following. Keep existing lines.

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
```

Decision: the whole `.idea/` folder is ignored. Rider's workspace and per-developer settings should not be shared through Git. If the owner wants shared Rider run configurations later, they can be added in a separate change.

### 11.2 Stage and commit

```bash
git add .gitignore Directory.Build.props global.json CgiEnterprise.slnx src tests
git status
```

Review the `git status` output. Confirm that no `bin/`, `obj/`, `.idea/`, or `.DS_Store` files are staged. Then commit:

```bash
git commit -m "Create CgiEnterprise solution with Clean Architecture projects

Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>"
```

Verify:

```bash
git log --oneline
```

Expected: one commit.

### 11.3 Branch convention

Work happens on feature branches named `feature/<short-description>` and merges to `main` after the build and tests pass. Document 05 defines the review flow.

---

## 12. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| `dotnet --version` prints `10.0.203` inside the repo | `global.json` missing or in a parent folder that is not an ancestor | Run `dotnet new globaljson` from the repository root. Confirm with `cat global.json`. |
| `A compatible .NET SDK was not found` | `global.json` requests 11.0.100 but the SDK is not installed | Complete step 4.1. |
| `dotnet new webapi` generates minimal API code | `--use-controllers` was omitted | Delete the generated project folder, rerun the command with the flag. |
| `dotnet sln add` says the solution file is not found | Command run from the wrong folder | Run from the repository root where `CgiEnterprise.slnx` lives. |
| Build fails with `Duplicate 'TargetFramework'` or nullable warnings | `TargetFramework` is set in both `Directory.Build.props` and the `.csproj` | Remove the element from the `.csproj`. |
| Rider cannot open `.slnx` | Rider is older than 2025.2 | Update through JetBrains Toolbox. |
| `git add` stages `bin/` or `obj/` | `.gitignore` edited in the wrong folder | Confirm `.gitignore` is at the repository root. |
| `xunit` sample test not discovered in Rider | Indexing still running | Wait for indexing to finish, then rebuild. |

---

## 13. Completion Checklist

- [ ] .NET 11.0.100 SDK installed; `dotnet --list-sdks` shows it.
- [ ] `global.json` pins SDK 11.0.100 with `latestFeature` roll-forward.
- [ ] `Directory.Build.props` exists at the repository root.
- [ ] Six projects exist under `src/` and `tests/`; `dotnet sln list` shows all six.
- [ ] Project references match section 8.2.
- [ ] `Class1.cs`, `WeatherForecast.cs`, and the sample controller have been removed.
- [ ] `dotnet build CgiEnterprise.slnx` succeeds with 0 errors.
- [ ] `dotnet test CgiEnterprise.slnx` passes.
- [ ] Rider opens the solution, indexes, builds, and runs the unit test.
- [ ] `.gitignore` updated; `.idea/` and `.DS_Store` are not tracked.
- [ ] First commit created on `main`.

When every box is checked, proceed to `02-React-Foundation.md`.

---

## 14. Owner Decisions

Accepted by owner on 2026-11-26:

1. **Api -> Infrastructure reference** (section 8.1). Approved. `Program.cs` is the composition root.
2. **Ignoring `.idea/` entirely** (section 11.1). Approved.
3. **SSMS on macOS** (section 3). SSMS is unavailable on macOS. DataGrip is the database tool for this project.
