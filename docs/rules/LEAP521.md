# LEAP521: Frames and applets are not supported in HTML5 or current browsers

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- Frames and applets are not supported in HTML5 or current browsers.

## Do this instead

- `Use normal page layout, an <iframe> where truly needed, or a JavaScript component.`

## Where Leap looks

- HTML elements in .html, .cshtml, .razor, .aspx and Angular templates

## Official guide

- <https://html.spec.whatwg.org/multipage/obsolete.html>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP521": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP521.severity = none`.
