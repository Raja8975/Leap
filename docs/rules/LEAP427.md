# LEAP427: Enzyme has no official adapter for React 18 or later

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- Enzyme has no official adapter for React 18 or later. (package: enzyme, npm)

## Do this instead

- `Move component tests to React Testing Library.`

## Where Leap looks

- package.json and package-lock.json

## Official guide

- <https://testing-library.com/docs/react-testing-library/intro/>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP427": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP427.severity = none`.
