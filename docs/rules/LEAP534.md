# LEAP534: word-break: break-word is deprecated

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- word-break: break-word is deprecated.

## Do this instead

- `Use overflow-wrap: anywhere (or word-break: normal plus overflow-wrap).`

## Where Leap looks

- Files of type: css

## Official guide

- <https://developer.mozilla.org/docs/Web/CSS/word-break>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP534": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP534.severity = none`.
