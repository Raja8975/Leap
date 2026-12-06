# LEAP430: jQuery below 3.5.0 has cross-site scripting flaws in its HTML handling (CVE-2020-11022, CVE-2020-11023)

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- jQuery below 3.5.0 has cross-site scripting flaws in its HTML handling (CVE-2020-11022, CVE-2020-11023). (package: jQuery, nuget, below 3.5.0)
- jQuery below 3.5.0 has cross-site scripting flaws in its HTML handling (CVE-2020-11022, CVE-2020-11023). (package: jquery, npm, below 3.5.0)
- jQuery below 3.5.0 has cross-site scripting flaws in its HTML handling (CVE-2020-11022, CVE-2020-11023). (script: jquery below 3.5.0)

## Do this instead

- `Upgrade jQuery to 3.5.0 or later (check plugins with jQuery Migrate).`
- `Reference jQuery 3.5.0 or later (check plugins with jQuery Migrate).`

## Example

Before:

```
<script src="https://code.jquery.com/jquery-3.4.1.min.js"></script>
```

After:

```
<script src="https://code.jquery.com/jquery-3.7.1.min.js" integrity="sha384-..." crossorigin="anonymous"></script>
```

## Where Leap looks

- NuGet references (.csproj, Directory.Packages.props, packages.config)

## Official guide

- <https://nvd.nist.gov/vuln/detail/CVE-2020-11022>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP430": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP430.severity = none`.
