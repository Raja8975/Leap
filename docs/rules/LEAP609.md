# LEAP609: bypassSecurityTrust… turns off Angular's XSS protection for this value

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- bypassSecurityTrust… turns off Angular's XSS protection for this value.

## Do this instead

- `Only for values you fully control; sanitize anything that comes from users.`

## Where Leap looks

- Files of type: script

## Official guide

- <https://angular.dev/best-practices/security>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP609": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP609.severity = none`.
