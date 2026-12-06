# How Leap is versioned

Leap will grow (web stack, databases, vulnerability data, AI agents), so every part that others depend on carries a version
and follows one rule: **never surprise an existing user.**

## 1. The product: Semantic Versioning 2.0

`MAJOR.MINOR.PATCH[-prerelease][+commit]`, e.g. `0.1.0-dev+3f2a1c9`. Set in one place only: `eng/Versions.props`.

| Change | Bump | Examples |
|---|---|---|
| Bug fix, no behaviour change | PATCH | wrong line number fixed, crash fixed |
| New rules, new checks, new report format, new optional setting | MINOR | JavaScript check, HTML report, `log.timeZone` |
| Removed or changed behaviour, setting or interface | MAJOR | rule id renamed, exit code meaning changed |

While Leap is `0.x`, MINOR may still contain breaking changes; each one is called out under **Breaking** in CHANGELOG.md.
`AssemblyVersion` changes only with MAJOR.MINOR so IDEs are not disturbed on every patch.

## 2. File formats: their own MAJOR.MINOR schema version

| File | Field | Current |
|---|---|---|
| `leap.json` | `"schemaVersion"` | 1.0 |
| `*.rules.json` | `"schemaVersion"` (older files: `"schema"`) | 1.1 (adds web, SQL, npm and version rule kinds) |
| JSON report | `"reportSchemaVersion"` | 1.0 |
| Diagnostic log | `Log format` header line | 1.0 |

What Leap does when it reads a file:

| File says | Leap does |
|---|---|
| nothing | reads it as 1.0 (files from before versioning keep working) |
| same or older | reads it normally |
| newer MINOR (1.3 vs 1.0) | reads it, ignores unknown fields, warns "update Leap to use them" |
| newer MAJOR (2.0 vs 1.x) | rules file: skipped with a clear warning · leap.json: known settings applied, warning |

`leap --version` prints every schema version this Leap reads.

## 3. Things that never change meaning

- **Rule ids** (LEAP301, TEAM001…): never reused or renumbered. A retired rule stays documented as retired.
- **Error codes** (LEAP-E103…): same rule, listed in `ErrorCodes.All`.
- **Exit codes** 0 / 1 / 2 / 3.

## 4. Public interfaces

`Leap.Engine/Abstractions/Contracts.cs` (IScanCheck, IReportWriter, IFileSystem, ILeapLogger, IPackageReader) is the extension
contract. Adding a member there is a MAJOR change; add a new interface instead (e.g. `IScanCheck2`) and keep the old one working.

## 5. Dependencies and toolchain

- All package versions in `Directory.Packages.props` (central package management).
- SDK pinned in `global.json` (feature roll-forward only).
- Raising the Roslyn version raises the minimum Visual Studio version: MINOR bump plus a CHANGELOG note.

## 6. Deprecation

Deprecate first (warning for at least one MINOR release, with the replacement named), remove in the next MAJOR.
