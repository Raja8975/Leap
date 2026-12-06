# LEAP503: Styles.Render / Scripts.Render (System.Web.Optimization) do not exist in ASP.NET Core

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- Styles.Render / Scripts.Render (System.Web.Optimization) do not exist in ASP.NET Core.

## Do this instead

- `Use <link>/<script> tags with asp-append-version="true" and bundle at build time.`

## Where Leap looks

- Files of type: razor

## Official guide

- <https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP503": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP503.severity = none`.
