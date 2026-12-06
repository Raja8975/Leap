# LEAP567: TestBed.get() is deprecated since Angular 9

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- TestBed.get() is deprecated since Angular 9.

## Do this instead

- `TestBed.inject(Service)`

## Where Leap looks

- Files of type: script

## Official guide

- <https://angular.dev/api/core/testing/TestBed>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP567": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP567.severity = none`.
