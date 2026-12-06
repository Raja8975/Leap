# Changelog

All notable changes to Leap are listed here. Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
Versioning: [Semantic Versioning](https://semver.org/) for the product; file formats have their own schema versions (VERSIONING.md).

## [Unreleased]

## [0.1.0] - Phase 1 (C# / .NET), in development

### Added
- `Leap` NuGet package: Roslyn analyzer with inline findings (LEAP301, LEAP305, LEAP320, LEAP900) and a Ctrl+. fix for moved namespaces.
- `Leap.Tool` (`leap scan`): whole-solution scan; text, JSON and SARIF 2.1.0 reports; CI exit codes.
- `leap.json` settings (schema 1.0) and `*.rules.json` team rule catalogs (schema 1.0).
- Error handling: per-item recovery with stable error codes (LEAP-E101…E999, LEAP001…003) and a local diagnostic log.
- Diagnostic log format 1.0: timestamps as DD-MM-YYYY HH:mm:ss (24-hour, configurable), and class, method and line for every stack frame.
- Loosely coupled engine (`Leap.Engine`) with pluggable checks and report writers.
- Versioning: single version source (`eng/Versions.props`), central package versions, SDK pin, schema versions.
- Open-source and security files: MIT license, privacy promise, security policy, Trusted Publishing release workflow.

- Web and database coverage: Razor (.cshtml), Blazor (.razor), Web Forms (.aspx/.ascx/.master), HTML, CSS/SCSS/LESS,
  JavaScript/TypeScript (jQuery, AngularJS, Angular, React), SQL Server scripts, npm packages (package.json + package-lock.json).
- Project types: .vbproj, .fsproj, .esproj, .sqlproj and package.json folders; each file belongs to its nearest project.
- NuGet: central package management (Directory.Packages.props) and packages.config.
- Rule kinds `html-element`, `text-pattern`, `script-library`, `package-version`; fields `ecosystem`, `languages`, `files`,
  `when`, `missing`, `fromVersion`, `belowVersion` (rules schema 1.1). Around 100 built-in rules.
- Analyzer: one diagnostic id per built-in rule with help links (.editorconfig severities work), Razor/Blazor C# via generated
  code mapped to the .cshtml/.razor line, web/SQL/package.json files after build, C# text patterns.
- Compatibility: analyzer built against Roslyn 4.0 (Visual Studio 2022 17.0+, any edition); install.ps1 for packages.config
  projects; `leap` tool runs on .NET 8 and .NET 10.
- Error codes LEAP-E106 (web file unreadable), E107 (package.json invalid), E108 (rule failed on a file).

- Plain-language findings: "what happened → Do this instead → how urgent" in the IDE, CLI and SARIF; safety shown as
  "Must fix before upgrading", "Works, but check the behaviour", "Depends on your code, check it", "Same behaviour, safe to apply".
- `leap explain <RULE>` and `leap docs`; one help page per rule in `docs/rules` (with before/after examples for key rules);
  Error List codes link to Leap's own help page. Rule fields `before` / `after`.

### Changed
- `IFileSystem.EnumerateFiles` takes a folder filter (node_modules etc. are never walked); `IPackageReader` is per ecosystem
  and returns `PackageRef`; `ProjectInfo` lists all files (`SourceFiles` still gives the C# ones). (0.x: listed as breaking.)
- Default excludes also skip `/bower_components/`, `/wwwroot/lib/`, `/dist/`, `/.angular/`.
- Built-in rules are embedded in the analyzer DLL instead of being passed as an AdditionalFile.

### Report schema
- JSON report 1.0: `reportSchemaVersion`, `leapVersion`, `generatedAt`, `findings`, `issues` (with exception class/method/line/frames), `warnings`.
