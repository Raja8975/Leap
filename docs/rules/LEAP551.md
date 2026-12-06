# LEAP551: This page bootstraps an AngularJS app (ng-app); AngularJS is end of life

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- This page bootstraps an AngularJS app (ng-app); AngularJS is end of life.
- This page bootstraps an AngularJS app (data-ng-app); AngularJS is end of life.

## Do this instead

- `Plan a migration to Angular; meanwhile keep AngularJS on 1.8.x.`

## Where Leap looks

- HTML elements in .html, .cshtml, .razor, .aspx and Angular templates

## Official guide

- <https://docs.angularjs.org/misc/version-support-status>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP551": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP551.severity = none`.
