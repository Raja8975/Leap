# LEAP546: .success() / .error() callbacks were removed (jQuery 3.0 jqXHR, AngularJS 1.6 $http)

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- .success() / .error() callbacks were removed (jQuery 3.0 jqXHR, AngularJS 1.6 $http).

## Do this instead

- `Use .then() (or .done() / .fail() for jQuery).`

## Where Leap looks

- Files of type: script, html, razor, webforms

## Official guide

- <https://jquery.com/upgrade-guide/3.0/>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP546": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP546.severity = none`.
