# LEAP420: AngularJS (the 'angular' package) reached end of life in January 2022 and gets no security fixes

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- AngularJS (the 'angular' package) reached end of life in January 2022 and gets no security fixes. (package: angular, npm)

## Do this instead

- `Plan a migration to Angular (or another supported framework); keep AngularJS isolated meanwhile.`

## Where Leap looks

- package.json and package-lock.json

## Official guide

- <https://docs.angularjs.org/misc/version-support-status>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP420": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP420.severity = none`.
