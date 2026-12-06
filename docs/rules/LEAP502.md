# LEAP502: Html.Action / Html.RenderAction do not exist in ASP.NET Core

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- Html.Action / Html.RenderAction do not exist in ASP.NET Core.

## Do this instead

- `Turn the child action into a View Component: @await Component.InvokeAsync("Name").`

## Where Leap looks

- Files of type: razor

## Official guide

- <https://learn.microsoft.com/aspnet/core/mvc/views/view-components>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP502": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP502.severity = none`.
