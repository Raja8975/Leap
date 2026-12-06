# LEAP570: ReactDOM.render was removed in React 19

**How urgent:** Must fix before upgrading. The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.

## What happened

- ReactDOM.render was removed in React 19.

## Do this instead

- `createRoot(container).render(<App />) from 'react-dom/client'`

## Example

Before:

```
ReactDOM.render(<App />, document.getElementById('root'));
```

After:

```
import { createRoot } from 'react-dom/client';
createRoot(document.getElementById('root')).render(<App />);
```

## Where Leap looks

- Files of type: script

## Official guide

- <https://react.dev/blog/2024/04/25/react-19-upgrade-guide>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP570": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP570.severity = none`.
