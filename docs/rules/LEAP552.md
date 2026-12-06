# LEAP552: AngularJS module code: AngularJS is end of life

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- AngularJS module code: AngularJS is end of life.

## Do this instead

- `Plan a migration to Angular.`

## Where Leap looks

- Files of type: script

## Official guide

- <https://docs.angularjs.org/misc/version-support-status>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP552": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP552.severity = none`.
