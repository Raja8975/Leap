# LEAP421: @angular/http was removed in Angular 8

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- @angular/http was removed in Angular 8. (package: @angular/http, npm)

## Do this instead

- `Use HttpClient from @angular/common/http.`

## Where Leap looks

- package.json and package-lock.json

## Official guide

- <https://angular.dev/guide/http>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP421": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP421.severity = none`.
