# LEAP577: String refs were removed in React 19

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- String refs were removed in React 19.

## Do this instead

- `const inputRef = useRef(null); <input ref={inputRef} />`

## Where Leap looks

- Files of type: script

## Official guide

- <https://react.dev/blog/2024/04/25/react-19-upgrade-guide>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP577": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP577.severity = none`.
