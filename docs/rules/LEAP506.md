# LEAP506: Request.IsAjaxRequest() does not exist in ASP.NET Core

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- Request.IsAjaxRequest() does not exist in ASP.NET Core.

## Do this instead

- `Check the header instead: Request.Headers["X-Requested-With"] == "XMLHttpRequest".`

## Where Leap looks

- Files of type: razor, csharp

## Official guide

- <https://learn.microsoft.com/aspnet/core/migration/mvc>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP506": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP506.severity = none`.
