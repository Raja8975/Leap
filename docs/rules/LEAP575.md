# LEAP575: React.PropTypes was removed in React 16

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- React.PropTypes was removed in React 16.

## Do this instead

- `import PropTypes from 'prop-types' (or use TypeScript types).`

## Where Leap looks

- Files of type: script

## Official guide

- <https://legacy.reactjs.org/blog/2017/04/07/react-v15.5.0.html>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP575": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP575.severity = none`.
