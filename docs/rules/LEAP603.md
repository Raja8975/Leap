# LEAP603: Script loaded over plain http: browsers block it on HTTPS pages (mixed content) and it can be tampered with

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- Script loaded over plain http: browsers block it on HTTPS pages (mixed content) and it can be tampered with.

## Do this instead

- `Load it over https:// (or serve it yourself).`

## Where Leap looks

- HTML elements in .html, .cshtml, .razor, .aspx and Angular templates

## Official guide

- <https://developer.mozilla.org/docs/Web/Security/Mixed_content>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP603": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP603.severity = none`.
