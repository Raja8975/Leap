# LEAP540: .live() was removed in jQuery 1.9

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- .live() was removed in jQuery 1.9.

## Do this instead

- `$(document).on("event", "selector", handler)`

## Where Leap looks

- Files of type: script, html, razor, webforms

## Official guide

- <https://api.jquery.com/live/>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP540": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP540.severity = none`.
