# LEAP542: .size() was removed in jQuery 3.0

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- .size() was removed in jQuery 3.0.

## Do this instead

- `Use .length`

## Where Leap looks

- Files of type: script, html, razor, webforms

## Official guide

- <https://jquery.com/upgrade-guide/3.0/>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP542": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP542.severity = none`.
