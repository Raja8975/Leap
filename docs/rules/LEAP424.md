# LEAP424: node-sass (LibSass) is deprecated and lags behind Sass features

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- node-sass (LibSass) is deprecated and lags behind Sass features. (package: node-sass, npm)

## Do this instead

- `Replace node-sass with the 'sass' package (Dart Sass).`

## Where Leap looks

- package.json and package-lock.json

## Official guide

- <https://sass-lang.com/blog/libsass-is-deprecated/>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP424": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP424.severity = none`.
