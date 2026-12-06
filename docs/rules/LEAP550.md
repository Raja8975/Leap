# LEAP550: AngularJS 1.x reached end of life in January 2022 and gets no security fixes

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- AngularJS 1.x reached end of life in January 2022 and gets no security fixes. (script: angularjs below 2.0.0)
- AngularJS 1.x reached end of life in January 2022 and gets no security fixes. (script: angular.js below 2.0.0)
- AngularJS 1.x reached end of life in January 2022 and gets no security fixes. (script: angular below 2.0.0)

## Do this instead

- `Plan a migration to Angular (or another supported framework).`

## Where Leap looks

- <script> and <link> tags in HTML, Razor and Web Forms pages

## Official guide

- <https://docs.angularjs.org/misc/version-support-status>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP550": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP550.severity = none`.
