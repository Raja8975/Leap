# LEAP511: ASP.NET Web Forms pages do not run on .NET (Core); this page needs a migration plan to move off .NET Framework

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- ASP.NET Web Forms pages do not run on .NET (Core); this page needs a migration plan to move off .NET Framework.

## Do this instead

- `Plan the move to Razor Pages or Blazor; keep it on .NET Framework 4.8 meanwhile.`

## Where Leap looks

- Files of type: webforms

## Official guide

- <https://learn.microsoft.com/dotnet/architecture/blazor-for-web-forms-developers/>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP511": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP511.severity = none`.
