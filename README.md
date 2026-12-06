# Leap — Phase 1 (.NET solutions: C#, Razor, web front end, SQL Server)

**Leap versions. Break nothing. Share nothing.**

Leap finds upgrade breaks, errors and security issues across a whole Microsoft-platform solution and shows the fix: in the IDE, in build output, and from the command line. Everything runs on your machine.

## What Leap covers

| Area | Files | Examples of what it finds |
| --- | --- | --- |
| C# / .NET | `.cs`, NuGet (`project.assets.json`, `.csproj`, `Directory.Packages.props`, `packages.config`) | removed APIs, moved namespaces, BinaryFormatter, deprecated or vulnerable packages, SQL built by string concatenation |
| ASP.NET MVC / Razor Pages | `.cshtml` | `@helper`, `Html.Action`, `Styles.Render`, sync `Html.Partial`, `Html.Raw` XSS risk, obsolete Tag Helper attributes |
| Blazor | `.razor` | `IUriHelper` → `NavigationManager`; components are never mistaken for HTML |
| ASP.NET Web Forms | `.aspx`, `.ascx`, `.master` | pages that need a migration plan, `EnableViewStateMac="false"` |
| HTML | `.html`, `.htm`, Angular templates | obsolete elements and attributes, IE-only meta, scripts without integrity, http scripts, `javascript:` links, old jQuery / Bootstrap / AngularJS from CDNs |
| CSS | `.css`, `.scss`, `.sass`, `.less` | IE filters and `expression()`, `::ng-deep`, deprecated properties, http `@import` |
| JavaScript / TypeScript | `.js`, `.jsx`, `.ts`, `.tsx` | jQuery removals, AngularJS end of life, Angular removals (`@angular/http`, `Renderer`, `HttpClientModule`…), React 19 removals (`ReactDOM.render`, string refs…), `eval`, `innerHTML`, `dangerouslySetInnerHTML`, `bypassSecurityTrust…` |
| npm | `package.json` (+ exact versions from `package-lock.json`) | AngularJS, `@angular/http`, tslint, protractor, node-sass, request, react-scripts, enzyme; vulnerable jQuery, lodash, Bootstrap, moment |
| SQL Server | `.sql` (incl. `.sqlproj`) | `text/ntext/image`, old outer joins, old `RAISERROR`, `COMPUTE`, table hints without `WITH`, deprecated procedures and DBCC, `EXEC(@sql)`, `xp_cmdshell` |

Projects recognised: `.csproj`, `.vbproj`, `.fsproj`, `.esproj` (Visual Studio JavaScript / Angular / React projects), `.sqlproj`, and front-end folders that only have a `package.json`. `node_modules`, `bin`, `obj`, `dist`, `wwwroot/lib` and minified files are never scanned.

### Where findings appear

| Where | C# files | Razor / Blazor | HTML, CSS, JS/TS, SQL, package.json | .esproj / .sqlproj projects |
| --- | --- | --- | --- | --- |
| Visual Studio 2022 (Community, Professional, Enterprise, 17.0+) / VS 2026 | Live squiggles, Quick Info, **Ctrl+.** fix, Error List | Error List after a build, on the .cshtml / .razor line | Error List after a build | `leap scan` |
| Rider, VS Code (C# Dev Kit) | Live, as for any Roslyn analyzer | After a build | After a build | `leap scan` |
| `dotnet build` / `msbuild` (CI) | Build warnings / errors | Build warnings | Build warnings | `leap scan` |
| `leap scan` (any machine, CI) | Yes | Yes | Yes | Yes |

Why "after a build" for non-C# files: Visual Studio runs live analysis only for C# documents; findings for other files (AdditionalFiles) are produced by the compiler when the project builds. Leap reports them there, at the exact file and line.

### Works wherever the NuGet package works

- **Visual Studio 2022 any edition from 17.0** (the analyzer is built against Roslyn 4.0), Visual Studio 2026, Rider, VS Code.
- **SDK-style and classic projects**: PackageReference and `packages.config` (.NET Framework 4.x MVC 5, Web Forms, WinForms, WPF; the package's `install.ps1` registers the analyzer there).
- **Any build**: `dotnet build` with the .NET 6 SDK or later, `msbuild`, Azure DevOps, GitHub Actions, Jenkins, TeamCity.
- **The `leap` command** runs on .NET 8 or .NET 10.
- Every built-in rule has its own id (LEAP604…), so `.editorconfig` works: `dotnet_diagnostic.LEAP604.severity = error`, as do `#pragma warning disable LEAP604` and `[SuppressMessage]`.

---

## What is in Phase 1

| Part | Project | What it does |
| --- | --- | --- |
| Core | `src/Leap.Core` | Rules, `leap.json` settings, versions, time format, exception breakdown, JSON reader. netstandard2.0, **no dependencies** |
| Engine | `src/Leap.Engine` | Scanner, checks, report writers, diagnostic log, all behind interfaces (`Abstractions/Contracts.cs`) |
| IDE + build | `src/Leap.Analyzers` → **`Leap`** NuGet package | Roslyn analyzer: inline hints in Visual Studio, Rider, VS Code; quick fix (Ctrl+.) for moved namespaces |
| Command line | `src/Leap.Cli` → **`Leap.Tool`** dotnet tool | Thin host over the engine: `leap scan` for the whole solution; text, JSON or SARIF |
| Rules | `rules/leap.rules.json` | Built-in rules (API versioning, SqlClient, BinaryFormatter, WebRequest) |
| Tests | `tests/Leap.Tests` | Catalog, settings, scanner, report, diagnostics, web and SQL tests |
| Demo | `samples/Orders` | The `AddVersionedApiExplorer` break plus a Razor view, legacy HTML (AngularJS), CSS, a React/npm ClientApp and a SQL script, all with real findings |

---

## What the user sees (plain words, not codes)

Users never need to know what LEAP301 means. Every finding reads: **what happened → do this instead → how urgent**.

```text
AddVersionedApiExplorer() was removed. Do this instead: builder.Services.AddApiVersioning(...).AddMvc().AddApiExplorer(...) (Must fix before upgrading)
```

| Internal safety | What the user sees |
| --- | --- |
| required | Must fix before upgrading |
| behaviour-change | Works, but check the behaviour |
| conditional | Depends on your code, check it |
| equivalent | Same behaviour, safe to apply |

**Telling Leap apart from Visual Studio / VS Code messages:** every Leap finding starts with `▶ Leap:` (IDEs show diagnostics as plain text, so no bold; the arrow stands out instead) and has a `LEAP…` code (compiler messages have `CS…`, IDE ones `IDE…`/`CA…`). Type `LEAP` in the Error List search box (or `Leap` in VS Code's Problems filter) to see only Leap's findings. Leap's own squiggle colors and a margin "L" mark need the optional Leap extension (planned).

The code is only the door to more help:

- Click the code in the Error List → Leap's help page for that rule (`docs/rules/LEAP301.md`): what happened, what to do, a before/after example, the official guide, how to switch it off.
- `leap explain LEAP301` shows the same help offline in the terminal.
- `leap docs` regenerates every page (`docs/rules`, with an index). Set the repository URL once in `LeapLinks.RulePagesBase` (Leap.Core) and `Directory.Build.props`.

---

## Architecture: loosely coupled by design

```
            hosts (no logic)                      engine (Leap.Engine)                      core (Leap.Core)
  ┌──────────────────────────┐        ┌──────────────────────────────────────┐       ┌──────────────────────┐
  │ Leap.Cli   (leap scan)   │──uses─▶│ LeapServices  ← the only wiring place │──uses▶│ Rules, LeapConfig    │
  │ Leap.Analyzers (VS/Rider)│        │ SolutionScanner → IScanCheck[]        │       │ LeapVersion, LeapTime│
  │ later: MCP server, VS ext│        │   PackageCheck(IPackageReader)        │       │ ExceptionDetails     │
  └──────────────────────────┘        │   CSharpSourceCheck                   │       │ MiniJson (no deps)   │
                                      │ ReportWriterRegistry → IReportWriter[]│       └──────────────────────┘
                                      │ IFileSystem · IClock · ILeapLogger    │
                                      └──────────────────────────────────────┘
```

- Parts talk only through interfaces: `IScanCheck`, `IPackageReader`, `IReportWriter`, `IFileSystem`, `IClock`, `ILeapLogger`.
- **Adding** a capability (JavaScript check, SQL check, HTML report) = one new class registered in `LeapServices`. Nothing existing changes.
- **Replacing** a part (in-memory files for tests, a fixed clock, another logger) = `LeapServices.CreateDefault(...).With(...)`.
- A failing check loses only its own findings for that project; the others still run.
- No DI container and no extra dependency: plain constructor injection.

---

## Requirements and access (what Leap needs, and why)

Leap needs read access to your code and write access to one report. No admin rights, no internet while scanning, no account or key.

| Where | You need | Why |
| --- | --- | --- |
| Visual Studio / Rider / VS Code | VS 2022 17.0+ (any edition) or VS 2026, Rider, or VS Code with C# Dev Kit | The analyzer runs inside the C# compiler these tools use |
| `leap scan` | .NET 10 runtime (.NET 8 also works today, but its support ended on 10 Nov 2026; the next release targets .NET 10 only) | The `leap` tool is a .NET program |
| CI/CD | Any agent that runs `dotnet build` (.NET 6 SDK+) or Docker | The analyzer runs during the build, or `leap scan` runs as a step |
| Docker (optional) | Docker Engine | To run Leap sealed: `--network none`, source mounted read-only |

| Access | Needed? | How it is used |
| --- | --- | --- |
| Read the solution folder | Yes | Read-only: projects, code, views, styles, scripts, SQL, package files |
| Write a report | Only with `--out` | One file at the path you give |
| Write a log | Only with `--log`, or after an unexpected error (temp folder) | No source code inside; `--redact-paths` hides folder names |
| Change code | Only when you press Ctrl+. in the IDE | The CLI never edits code |
| Network | Once, to download the package (nuget.org or your internal feed) | Scans never use the network |
| Upload SARIF (GitHub) | Only if you want code-scanning results | Your pipeline needs `security-events: write`; Leap itself uploads nothing |

Never needed: administrator rights, an account, API or licence key, a database connection (SQL rules read `.sql` files only), source-control credentials, telemetry.

Contributors building Leap: .NET 10 SDK (`global.json`), Visual Studio 2026 or the `dotnet` CLI (VS 2022 cannot target net10.0), one-time package restore from nuget.org or a mirror. Maintainers publishing: see RELEASING.md (Trusted Publishing, no stored key).

---

## Built with (languages and technologies)

Leap is written in **C#** on **.NET**. Everything else is configuration, scripts and documentation around it.

| Language / technology | Where it is used | Why this choice |
| --- | --- | --- |
| **C#** (latest version) | All source code: Core, Engine, CLI, analyzer, tests | The language of the .NET platform Leap checks |
| **.NET Standard 2.0** | Leap.Core and the analyzer | The only target Visual Studio 2022/2026, Rider and VS Code can load inside the compiler |
| **.NET 10** (and .NET 8 until the next release) | Engine, `leap` command, tests | Current long-term-support runtime |
| **Roslyn** (Microsoft.CodeAnalysis) | Analyzer, Ctrl+. code fix, reading C# in the CLI | Microsoft's official C# compiler platform, open source (MIT) |
| **System.Text.Json, System.Xml.Linq** | Reading `project.assets.json`, `.csproj`, `packages.config`, reports | Built into .NET, no extra dependency |
| **Own small JSON reader** (MiniJson) | Reading `leap.json` and rule files inside the analyzer | Keeps the analyzer a single DLL with no dependencies |
| **.NET regular expressions** | Web, CSS, JavaScript/TypeScript and SQL rules | Fast, with a timeout so a bad pattern can never hang a build |
| **JSON** | `leap.json` settings, `*.rules.json` rule catalogs | Easy to read and edit, no code needed |
| **MSBuild** (XML) | `Directory.Build.props`, `Directory.Packages.props`, `build/Leap.props` | How .NET builds and how NuGet packages hook into a build |
| **xUnit** | Unit tests | The most common .NET test framework |
| **PowerShell** | `tools/install.ps1`, `uninstall.ps1` | Registers the analyzer in classic `packages.config` projects |
| **YAML + Bash** | GitHub Actions workflows (CI, release, privacy and secret guards) | Standard CI/CD format |
| **Markdown** | README, CHANGELOG, policies | Standard for open-source documentation |

Leap reads (but is not written in) HTML, Razor, CSS, JavaScript/TypeScript, SQL and npm files.

How the code was written: designed by Nagarajan Thiyagarajan and written with an AI assistant (Claude, by Anthropic). Every change goes through human review, the unit tests and CI before release.

---

## Develop in Visual Studio Code

Everything (build, test, run, debug, pack) works in VS Code. The `.vscode` folder holds the setup.

1. **Install** the .NET 10 SDK and VS Code. Open the `Leap` folder (`code .`).
2. **Accept the recommended extensions** when VS Code asks: C# Dev Kit, EditorConfig, SARIF Viewer, GitHub Actions.
   (C# Dev Kit is free for individuals, open source and small teams; larger companies use it under a Visual Studio subscription. The base C# extension alone also builds and debugs.)
3. **Build:** `Ctrl+Shift+B` (task `build`). Errors appear in the Problems panel with clickable file and line.
4. **Test:** Terminal → Run Task → `test`, or use the Testing panel (C# Dev Kit) to run and debug single tests. `test: watch` re-runs tests on every save.
5. **Run Leap on the sample:** Run Task → `leap: scan sample`. For clickable results, run `leap: scan sample (SARIF)` and open `artifacts/leap.sarif` (SARIF Viewer).
6. **Debug:** set a breakpoint (e.g. in `SolutionScanner.Scan`), press `F5`, pick "Leap: scan sample (debug)". The log is written to `artifacts/leap.log`.
7. **See the analyzer in action:** Run Task → `sample: build with Leap` (packs Leap, then builds the sample). Findings appear in the Problems panel; open `samples/Orders` in its own VS Code window to see live hints in C# files.

| Task | What it does |
| --- | --- |
| `build` (default) | `dotnet build Leap.slnx` |
| `test` / `test: watch` | Run all tests / re-run on save |
| `pack` | Leap + Leap.Tool packages into `artifacts/packages` (the sample's local feed) |
| `leap: scan sample` / `(SARIF)` | Run the CLI on `samples/Orders` |
| `sample: build with Leap` | Pack, then build the sample with the analyzer |

The analyzer runs inside the compiler, so the easiest way to debug its logic is through the unit tests and the CLI, which share the same Leap.Core code.

---

## Dev phase: how to build it (your machine)

Requirements: **.NET 10 SDK** (pinned in `global.json`) and Visual Studio 2026, Rider, or the `dotnet` command line. (Visual Studio 2022 can open `.slnx` from 17.13 but cannot target net10.0.)
**No API key, secret, account or licence key is needed** to build, test or run Leap.

```bash
# 1. Build and test
dotnet build Leap.slnx
dotnet test  Leap.slnx

# 2. Pack both packages into a local folder (acts as a private NuGet feed)
dotnet pack Leap.slnx -c Release -o artifacts/packages
```

Result in `artifacts/packages`:
- `Leap.0.1.0-dev.nupkg` — the package developers add to their solution
- `Leap.Tool.0.1.0-dev.nupkg` — the `leap` command

---

## How a developer consumes Leap (step by step)

The `samples/Orders` folder is already set up exactly like this.

### Step 1 — Try it once, no project changes

```bash
dotnet tool install -g Leap.Tool --add-source ./artifacts/packages --prerelease
cd samples/Orders
leap scan
```

Output:

```text
Leap found 4 issue(s):

Orders.Api
  LEAP410  [required]  Orders.Api/Orders.Api.csproj:11
      Microsoft.AspNetCore.Mvc.Versioning is deprecated. Replace it with Asp.Versioning.Mvc.
      Fix: use Asp.Versioning.Mvc
  LEAP410  [required]  Orders.Api/Orders.Api.csproj:12
      Microsoft.AspNetCore.Mvc.Versioning.ApiExplorer is deprecated. Replace it with Asp.Versioning.Mvc.ApiExplorer.
      Fix: use Asp.Versioning.Mvc.ApiExplorer
  LEAP305  [equivalent]  Orders.Api/Program.cs:2
      Namespace moved: use 'Asp.Versioning'.
      Fix: using Asp.Versioning;
  LEAP301  [required]  Orders.Api/Program.cs:17
      AddVersionedApiExplorer() was removed. Chain .AddApiExplorer(...) after AddApiVersioning(...).AddMvc().
      Fix: builder.Services.AddApiVersioning(o => { ... }).AddMvc().AddApiExplorer(o => { ... });

Privacy: scanned locally. 0 network requests, nothing uploaded.
```

### Step 2 — Add it for the whole team (one line)

`Directory.Build.props` at the solution root:

```xml
<Project>
  <ItemGroup>
    <PackageReference Include="Leap" Version="0.1.0-dev" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

Dev phase only: add a `nuget.config` that points at `artifacts/packages` (see `samples/Orders/nuget.config`). After Leap is published, nuget.org is enough.

### Step 3 — Build as usual

Open `Orders.slnx` in Visual Studio and press **Ctrl+Shift+B** (or `dotnet build`).
The **Error List** shows:

```text
LEAP305  [LEAP305, equivalent] Namespace moved: use 'Asp.Versioning'.          Program.cs  2
LEAP301  [LEAP301, required] AddVersionedApiExplorer() was removed. ...        Program.cs  17
```

and the editor underlines both lines.

### Step 4 — Fix

- `LEAP305`: press **Ctrl+.** → *"Leap: use namespace 'Asp.Versioning'"* (or *Fix all in solution*).
- `LEAP301`: follow the suggestion shown in the message:

```csharp
builder.Services
    .AddApiVersioning(o => { /* same options */ })
    .AddMvc()
    .AddApiExplorer(o =>
    {
        o.GroupNameFormat = "'v'VVV";
        o.SubstituteApiVersionInUrl = true;
    });
```

- Replace the two packages with `Asp.Versioning.Mvc` and `Asp.Versioning.Mvc.ApiExplorer`.

### Step 5 — Keep it in CI

```yaml
# .github/workflows/leap.yml
- run: dotnet tool install -g Leap.Tool
- run: leap scan --format sarif --out leap.sarif --fail-on required
```

`--fail-on required` returns exit code 1 when a **required** fix is still open, so the pull request is blocked.

---

## Configuration: `leap.json` (one file, easy to maintain)

Put `leap.json` at the solution root. Every setting is optional.

```json
{
  "schemaVersion": "1.0",
  "rules": [ "rules/team.rules.json" ],
  "disabled": [ "LEAP321" ],
  "severity": { "LEAP301": "error", "LEAP305": "warning", "LEAP321": "info" },
  "failOn": "required",
  "exclude": [ "/Migrations/", "/wwwroot/lib/" ],
  "report": { "format": "text" },
  "privacy": { "network": "off", "telemetry": false },
  "log": { "timestampFormat": "dd-MM-yyyy HH:mm:ss", "timeZone": "local" }
}
```

| Setting | Values | Meaning |
| --- | --- | --- |
| `schemaVersion` | `"1.0"` | File-format version (VERSIONING.md). Optional; missing means 1.0 |
| `rules` | file paths | Extra rule catalogs (team or company rules) |
| `disabled` | rule ids | Switch rules off |
| `severity` | `error` · `warning` · `info` · `none` | Per-rule severity in the IDE and build |
| `failOn` | `none` · `required` · `any` | What makes `leap scan` return exit code 1 in CI |
| `exclude` | path fragments | Folders to skip |
| `report.format` | `text` · `json` · `sarif` (+ any registered writer) | CLI output |
| `log.timestampFormat` | .NET date pattern, default `dd-MM-yyyy HH:mm:ss` | How times appear in logs and reports (day-month-year, 24-hour) |
| `log.timeZone` | `local` · `utc` | Local time (offset written in the log header) or UTC |
| `privacy.network` | `off` (Phase 1 always) | Later phases: `mirror` (company feed only) or `public` |
| `privacy.telemetry` | `false` | Always off; must be opted into explicitly later |

### Team rules: `rules/*.rules.json`

Same format as the built-in catalog. A team rule with the **same id and target** overrides the built-in one, so a team can reword or retune any rule without forking Leap.

```json
{
  "schemaVersion": "1.0",
  "rules": [
    {
      "id": "TEAM001",
      "kind": "member-replaced",
      "member": "GetStringSync",
      "containingType": "MyCompany.Http.LegacyClient",
      "matchByNameWhenUnresolved": true,
      "message": "Team standard: LegacyClient.GetStringSync blocks a thread.",
      "suggestion": "await _http.GetStringAsync(url, ct) via IHttpClientFactory",
      "safety": "behaviour-change"
    }
  ]
}
```

Rule kinds:

| Kind | Since schema | What it matches | Key fields |
| --- | --- | --- | --- |
| `package-replaced` | 1.0 | a deprecated NuGet or npm package | `package`, `replacement`, `ecosystem` (`nuget` default, `npm`) |
| `package-version` | 1.1 | a package below a safe version | `package`, `belowVersion`, optional `fromVersion`, `ecosystem` |
| `member-replaced` | 1.0 | a removed C# method or type | `member`, `containingType` |
| `namespace-moved` | 1.0 | a moved namespace (C# and Razor `@using`) | `from`, `to` |
| `html-element` | 1.1 | elements / attributes in HTML, Razor, Web Forms, Angular templates | `element` (`a`, `a\|b`, `*`), `when` (attribute → regex), `missing` |
| `text-pattern` | 1.1 | a regular expression; comments are ignored per language | `pattern`, `languages`, optional `files` (e.g. `.spec.ts`) |
| `script-library` | 1.1 | a script / stylesheet URL or path below a safe version | `library`, `belowVersion`, optional `fromVersion` |

Languages: `html`, `razor`, `webforms`, `css`, `script`, `sql`, `csharp`. Safety levels: `equivalent`, `conditional`, `behaviour-change`, `required`.
Patterns run with a 1-second timeout; a slow or invalid team pattern is skipped with a warning (LEAP003 / LEAP-E108), never a hang.

Example team rules for a front end and a database:

```json
{
  "schemaVersion": "1.1",
  "rules": [
    { "id": "TEAM010", "kind": "text-pattern", "languages": ["script"], "files": [".ts"],
      "pattern": "\\bLegacyApiService\\b", "message": "LegacyApiService is retired.", "suggestion": "Use OrdersClient.", "safety": "required" },
    { "id": "TEAM011", "kind": "html-element", "element": "img", "missing": "alt",
      "message": "Images need alt text (accessibility policy).", "safety": "conditional" },
    { "id": "TEAM012", "kind": "text-pattern", "languages": ["sql"], "pattern": "(?i)\\bSELECT\\s+\\*",
      "message": "Avoid SELECT * in stored procedures.", "safety": "conditional" }
  ]
}
```

### Rule id ranges

| Range | Area |
| --- | --- |
| LEAP001–003 | Leap itself (configuration, internal errors) |
| LEAP3xx | C# / .NET APIs |
| LEAP41x NuGet · LEAP42x–43x npm | Packages (deprecated, vulnerable, end of life) |
| LEAP50x Razor / Blazor / Web Forms · 52x HTML · 53x CSS · 54x jQuery · 55x AngularJS · 56x Angular · 57x React | Web |
| LEAP6xx | Security (markup, scripts, SQL injection) |
| LEAP7xx | SQL Server (T-SQL) |
| LEAP900 | Team rules |

---

## Versioning (details: VERSIONING.md)

| What | Version | Where it is set |
| --- | --- | --- |
| Product (SemVer) | `0.1.0-dev` (+commit) | `eng/Versions.props`, the only place |
| Dependencies | Roslyn 4.8, xunit 2.9… | `Directory.Packages.props` (central) |
| SDK | 10.0.100, feature roll-forward | `global.json` |
| `leap.json` / `*.rules.json` | schema `1.0` / `1.1` | `"schemaVersion"` in each file |
| JSON report / log | `1.0` | `reportSchemaVersion` / `Log format` line |

`leap --version` prints all of them. Rule ids, error codes and exit codes are never reused. Every change is listed in CHANGELOG.md.

## Open source, keys and secrets

- **License: MIT** (`LICENSE`): free to use, change and ship, commercially too. Dependencies are MIT / Apache-2.0 (`THIRD-PARTY-NOTICES.md`).
- **Running Leap needs no secret of any kind.** No API key, token, licence key or account.
- **Publishing** uses nuget.org *Trusted Publishing* (GitHub OIDC): a short-lived key per release, **no stored NuGet API key** (RELEASING.md).
- CI blocks network APIs in `src/` (privacy guard) and committed keys or certificates (secret guard). `.gitignore` excludes `*.pfx`, `*.snk`, `.env`…
- Policies: `PRIVACY.md`, `SECURITY.md` (private vulnerability reporting), `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`.

---

## Privacy promise — and how to check it yourself

| Promise | How Phase 1 keeps it | How to verify |
| --- | --- | --- |
| No code leaves the machine | Analyzer reads only the compiler's syntax and the JSON files MSBuild hands it; CLI reads local files | Search the source: there is no `HttpClient`, `WebRequest`, socket or DNS call anywhere in `src/` |
| Zero network calls | No network code exists in Phase 1 | `leap scan --show-network` → *0 requests*; run with the network unplugged — it works the same |
| No account, email or key | Nothing to register | — |
| No telemetry | Not implemented; `telemetry` is `false` and cannot be turned on in Phase 1 | — |
| Auditable | Single analyzer DLL with no third-party dependencies; source is all in this repo | Read `src/` |
| Not shipped with your app | `PrivateAssets="all"` + `DevelopmentDependency` | Check your publish output: no Leap DLL |

---

## Troubleshooting and reporting issues

Leap is built so that a single user report is enough to find the cause.

### How Leap behaves when something goes wrong

| Situation | What Leap does |
| --- | --- |
| One project or file cannot be read (locked, corrupt `project.assets.json`, invalid XML) | Skips only that item, **continues the scan**, lists it at the end with an error code |
| A rule in a `.rules.json` file is incomplete or has an unknown value | Skips that rule only, shows a **configuration warning** saying which file, which rule and why |
| A setting in `leap.json` has an invalid value | Uses the default for that setting and shows a warning |
| `leap.json` or a rules file is not valid JSON | Stops with exit code **2** and the **file, line and column** of the mistake |
| Unexpected bug inside Leap (CLI) | Never shows a raw crash: prints an error id, writes a **diagnostic log automatically**, exit code **3** |
| Unexpected bug inside Leap (IDE) | Never crashes Visual Studio or Rider: reports **LEAP002** at that line and skips only that check |
| Quick fix (Ctrl+.) fails | Leaves the file unchanged; never a half-edited file |

### Exit codes (CLI)

| Code | Meaning |
| --- | --- |
| 0 | Scan finished, nothing matched `--fail-on` |
| 1 | Scan finished, findings matched `--fail-on` (CI should block) |
| 2 | Usage error: bad option, unreadable or invalid `leap.json` / rules file |
| 3 | Unexpected Leap error: a diagnostic log was written |

### Error codes

| Code | Where | Meaning |
| --- | --- | --- |
| LEAP-E101 / E102 | CLI | Could not list projects / source files (permissions, path) |
| LEAP-E103 | CLI | `project.assets.json` unreadable; Leap fell back to the `.csproj` |
| LEAP-E104 | CLI | `.csproj` is not valid XML |
| LEAP-E105 | CLI | A `.cs` file could not be read |
| LEAP-E106 | CLI | An HTML, Razor, CSS, script or SQL file could not be read |
| LEAP-E107 | CLI | `package.json` / `package-lock.json` unreadable or invalid (npm checks skipped for it) |
| LEAP-E108 | CLI | One rule could not be applied to one file (e.g. pattern timeout); that rule was skipped there |
| LEAP-E199 | CLI | Unexpected error in one file or rule (stack trace in the log) |
| LEAP-E201..E205 | CLI | `leap.json` / rules file invalid or unreadable; report file not writable |
| LEAP-E206 | CLI | Built-in rule catalog missing (reinstall Leap.Tool) |
| LEAP-E999 | CLI | Unexpected error; log written automatically |
| LEAP001 | IDE / build | `leap.json` or rules file is not valid JSON (file, line, column) |
| LEAP002 | IDE / build | Leap skipped one check at that line: time, exception, and Leap **class / method / line** in the message; full stack in the `stackTrace` property |
| LEAP003 | IDE / build | Configuration warning (skipped rule or invalid setting) |

### How to report a problem

```bash
leap scan --log leap.log --verbose            # full details
leap scan --log leap.log --redact-paths       # same, with folder names hidden
```

Attach `leap.log`. It contains Leap's version and schema versions, the .NET runtime and OS, the settings and rule files used, and every event with its **date and time (DD-MM-YYYY HH:mm:ss, 24-hour)**. Every error is broken down so it can be analysed without guessing. **It never contains source code.**

```
14-11-2026 18:42:07 | +   312 ms | ERROR | LEAP-E199 | analyse-source | <root>/Orders.Api/Program.cs
    Exception  : System.InvalidOperationException (HResult 0x80131509)
    Message    : Sequence contains no elements
    Class      : Leap.Engine.Checks.CSharpSourceCheck
    Method     : Analyze
    Line       : 61  (CSharpSourceCheck.cs)
    Thrown in  : class System.Linq.ThrowHelper | method ThrowNoElementsException | line ?
    Stack trace (most recent call first):
      #   Class                                   Method                     Line   File
      0   System.Linq.ThrowHelper                 ThrowNoElementsException   ?
      1   Leap.Engine.Checks.CSharpSourceCheck    Analyze                    61     CSharpSourceCheck.cs
      2   Leap.Engine.Checks.CSharpSourceCheck    Run                        30     CSharpSourceCheck.cs
      3   Leap.Engine.Scanning.SolutionScanner    Scan                       67     SolutionScanner.cs
    Raw .NET details:
      System.InvalidOperationException: Sequence contains no elements …
```

- **Class / Method / Line** = the first frame in Leap's own code: open that first. *Thrown in* = where .NET raised it.
- Async methods, lambdas and local functions show the names as written (`ScanAsync`, `Run (lambda)`), not compiler names.
- Line numbers are always present: PDBs are embedded in Leap's DLLs.
- The same breakdown is in the JSON report (`issues[].exception.class/method/line/frames`) and SARIF (`toolExecutionNotifications`).
- Time format and zone are set in `leap.json`: `"log": { "timestampFormat": "dd-MM-yyyy HH:mm:ss", "timeZone": "local" }`.

For IDE problems, copy the **LEAP002** message from the Error List; for build-only problems, add `-bl` to `dotnet build` and attach the `msbuild.binlog` if you are allowed to share it.

---

## Known limits of Phase 1 (stated openly)

- Rules are a curated set (around 100). API diff between package versions arrives in Phase 1.1.
- Vulnerability checks cover the well-known cases in the catalog; a full advisory database (OSV) needs network access and is planned as opt-in.
- Web, SQL and npm rules are pattern- and markup-based, not a full JavaScript, TypeScript or T-SQL compiler. They are written to avoid false alarms, and every rule can be switched off or retuned in `leap.json` or `.editorconfig`.
- The CLI matches C# by syntax (no compiled symbols); the IDE analyzer uses full semantic information.
- In Visual Studio, non-C# files show findings after a build, not live while typing (see "Where findings appear").
- Razor C# inside an HTML attribute value that itself contains quotes (`class="@(x ? "a" : "b")"`) can confuse that one attribute; the rest of the file is read normally.
- VB.NET code (`.vb`) is not analysed yet; web, SQL and package files in VB projects are.
- Visual Studio 2019 is not supported by the analyzer (Roslyn 4.0 needs VS 2022); `leap scan` works for those solutions.

## Next steps (Phase 1.1)

1. VB.NET analyzer; Oracle (PL/SQL) and PostgreSQL rule packs.
2. Package API diff (`System.Reflection.Metadata`) between the installed and latest versions, filtered to your usage.
2. Safe stepping-stone version finder.
3. Code fix for `member-replaced` rules with a `replaceWith` template.
4. Deprecation Radar: read `[Obsolete]` from newer package versions.
