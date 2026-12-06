# LEAP576: React 19 no longer checks propTypes

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- React 19 no longer checks propTypes.

## Do this instead

- `Use TypeScript (or another type checker) for prop types.`

## Where Leap looks

- Files of type: script

## Official guide

- <https://react.dev/blog/2024/04/25/react-19-upgrade-guide>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP576": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP576.severity = none`.
