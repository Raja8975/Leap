# LEAP422: TSLint is deprecated and unmaintained

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- TSLint is deprecated and unmaintained. (package: tslint, npm)

## Do this instead

- `Move to ESLint with typescript-eslint (Angular: angular-eslint).`

## Where Leap looks

- package.json and package-lock.json

## Official guide

- <https://github.com/palantir/tslint>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP422": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP422.severity = none`.
