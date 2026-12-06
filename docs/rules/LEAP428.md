# LEAP428: @angular/flex-layout is deprecated and no longer published for new Angular versions

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- @angular/flex-layout is deprecated and no longer published for new Angular versions. (package: @angular/flex-layout, npm)

## Do this instead

- `Use CSS flexbox/grid, or the Angular CDK layout utilities.`

## Where Leap looks

- package.json and package-lock.json

## Official guide

- <https://github.com/angular/flex-layout>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP428": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP428.severity = none`.
