# LEAP535: The CSS clip property is deprecated

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- The CSS clip property is deprecated.

## Do this instead

- `Use clip-path (e.g. clip-path: inset(...)).`

## Where Leap looks

- Files of type: css

## Official guide

- <https://developer.mozilla.org/docs/Web/CSS/clip>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP535": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP535.severity = none`.
