# LEAP568: The async() test helper was replaced by waitForAsync()

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- The async() test helper was replaced by waitForAsync().

## Do this instead

- `beforeEach(waitForAsync(() => { ... }))`

## Where Leap looks

- Files of type: script

## Official guide

- <https://angular.dev/api/core/testing/waitForAsync>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP568": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP568.severity = none`.
