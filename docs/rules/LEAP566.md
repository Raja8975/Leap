# LEAP566: HttpClientModule is deprecated (Angular 18+)

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- HttpClientModule is deprecated (Angular 18+).

## Do this instead

- `provideHttpClient() in your app config / providers.`

## Where Leap looks

- Files of type: script

## Official guide

- <https://angular.dev/guide/http/setup>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP566": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP566.severity = none`.
