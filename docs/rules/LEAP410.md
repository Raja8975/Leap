# LEAP410: Microsoft.AspNetCore.Mvc.Versioning is deprecated

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- Microsoft.AspNetCore.Mvc.Versioning is deprecated. Replace it with Asp.Versioning.Mvc. (package: Microsoft.AspNetCore.Mvc.Versioning, nuget)
- Microsoft.AspNetCore.Mvc.Versioning.ApiExplorer is deprecated. Replace it with Asp.Versioning.Mvc.ApiExplorer. (package: Microsoft.AspNetCore.Mvc.Versioning.ApiExplorer, nuget)
- System.Data.SqlClient is deprecated. Replace it with Microsoft.Data.SqlClient. (package: System.Data.SqlClient, nuget)

## Do this instead

- `use Asp.Versioning.Mvc`
- `use Asp.Versioning.Mvc.ApiExplorer`
- `use Microsoft.Data.SqlClient`

## Where Leap looks

- NuGet references (.csproj, Directory.Packages.props, packages.config)

## Official guide

- <https://github.com/dotnet/aspnet-api-versioning>
- <https://learn.microsoft.com/sql/connect/ado-net/introduction-microsoft-data-sqlclient-namespace>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP410": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP410.severity = none`.
