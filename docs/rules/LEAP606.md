# LEAP606: Stylesheet imported over plain http

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- Stylesheet imported over plain http.

## Do this instead

- `Use https://`

## Where Leap looks

- Files of type: css

## Official guide

- <https://developer.mozilla.org/docs/Web/Security/Mixed_content>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP606": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP606.severity = none`.
