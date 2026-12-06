# LEAP541: jQuery.browser was removed in jQuery 1.9

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- jQuery.browser was removed in jQuery 1.9.

## Do this instead

- `Use feature detection instead of browser sniffing.`

## Where Leap looks

- Files of type: script, html, razor, webforms

## Official guide

- <https://api.jquery.com/jQuery.browser/>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP541": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP541.severity = none`.
