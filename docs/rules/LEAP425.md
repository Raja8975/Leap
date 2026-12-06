# LEAP425: The 'request' package is deprecated and unmaintained

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- The 'request' package is deprecated and unmaintained. (package: request, npm)

## Do this instead

- `Use the built-in fetch (Node 18+) or a maintained client such as axios.`

## Where Leap looks

- package.json and package-lock.json

## Official guide

- <https://github.com/request/request/issues/3142>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP425": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP425.severity = none`.
