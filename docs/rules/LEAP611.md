# LEAP611: eval() runs arbitrary code and is blocked by a strict Content Security Policy

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- eval() runs arbitrary code and is blocked by a strict Content Security Policy.

## Do this instead

- `Use JSON.parse for data, or a lookup table / function map.`

## Where Leap looks

- Files of type: script, html, razor, webforms

## Official guide

- <https://developer.mozilla.org/docs/Web/JavaScript/Reference/Global_Objects/eval#never_use_direct_eval!>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP611": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP611.severity = none`.
