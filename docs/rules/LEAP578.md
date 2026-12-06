# LEAP578: react-dom/test-utils was removed in React 19 (act moved to 'react')

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- react-dom/test-utils was removed in React 19 (act moved to 'react').

## Do this instead

- `import { act } from 'react'; use React Testing Library for the rest.`

## Where Leap looks

- Files of type: script

## Official guide

- <https://react.dev/blog/2024/04/25/react-19-upgrade-guide>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP578": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP578.severity = none`.
