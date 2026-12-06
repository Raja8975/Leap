# LEAP607: EnableViewStateMac="false" lets attackers tamper with ViewState (remote code execution risk)

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- EnableViewStateMac="false" lets attackers tamper with ViewState (remote code execution risk).

## Do this instead

- `Remove the setting (ViewState MAC is always on since .NET 4.5.2).`

## Where Leap looks

- Files of type: webforms, html

## Official guide

- <https://learn.microsoft.com/troubleshoot/developer/webapps/aspnet/development/viewstate-mac-false>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP607": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP607.severity = none`.
