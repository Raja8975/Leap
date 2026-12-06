# LEAP510: IUriHelper was renamed NavigationManager in Blazor

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- IUriHelper was renamed NavigationManager in Blazor.

## Do this instead

- `@inject NavigationManager Navigation`

## Where Leap looks

- Files of type: razor, csharp

## Official guide

- <https://learn.microsoft.com/aspnet/core/blazor/fundamentals/navigation>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP510": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP510.severity = none`.
