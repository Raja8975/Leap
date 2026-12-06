# LEAP423: Protractor reached end of life in 2023

**How urgent:** Works, but check the behaviour. The fix works, but it behaves differently in some cases. Test the affected feature after applying it.

## What happened

- Protractor reached end of life in 2023. (package: protractor, npm)

## Do this instead

- `Move end-to-end tests to Playwright, Cypress or WebdriverIO.`

## Where Leap looks

- package.json and package-lock.json

## Official guide

- <https://github.com/angular/protractor>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP423": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP423.severity = none`.
