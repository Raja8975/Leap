# LEAP544: .delegate() / .undelegate() / .unbind() are deprecated since jQuery 3.0

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- .delegate() / .undelegate() / .unbind() are deprecated since jQuery 3.0.

## Do this instead

- `Use .on() / .off()`

## Where Leap looks

- Files of type: script, html, razor, webforms

## Official guide

- <https://jquery.com/upgrade-guide/3.0/>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP544": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP544.severity = none`.
