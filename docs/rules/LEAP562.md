# LEAP562: Renderer was replaced by Renderer2

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- Renderer was replaced by Renderer2.

## Do this instead

- `Inject Renderer2 instead.`

## Where Leap looks

- Files of type: script

## Official guide

- <https://angular.dev/api/core/Renderer2>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP562": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP562.severity = none`.
