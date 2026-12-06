# LEAP561: ReflectiveInjector is deprecated (since Angular 5) and removed in later versions

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- ReflectiveInjector is deprecated (since Angular 5) and removed in later versions.

## Do this instead

- `Injector.create({ providers: [...] })`

## Where Leap looks

- Files of type: script

## Official guide

- <https://angular.dev/api/core/Injector>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP561": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP561.severity = none`.
