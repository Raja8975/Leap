# LEAP501: @helper is not supported in ASP.NET Core Razor

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- @helper is not supported in ASP.NET Core Razor.

## Do this instead

- `Use a local function in @functions { }, a partial view or a Tag Helper.`

## Where Leap looks

- Files of type: razor

## Official guide

- <https://learn.microsoft.com/aspnet/core/mvc/views/razor>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP501": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP501.severity = none`.
