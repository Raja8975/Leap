# LEAP608: ng-bind-html-unsafe was removed (AngularJS 1.2) because it allowed XSS

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- ng-bind-html-unsafe was removed (AngularJS 1.2) because it allowed XSS.

## Do this instead

- `Use ng-bind-html with $sanitize.`

## Where Leap looks

- HTML elements in .html, .cshtml, .razor, .aspx and Angular templates

## Official guide

- <https://docs.angularjs.org/api/ng/directive/ngBindHtml>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP608": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP608.severity = none`.
