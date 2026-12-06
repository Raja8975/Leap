# LEAP564: ComponentFactoryResolver is deprecated (Angular 13+)

**How urgent:** Depends on your code, check it. Whether this affects you depends on how your code uses it. Read the explanation and check your case.

## What happened

- ComponentFactoryResolver is deprecated (Angular 13+).

## Do this instead

- `viewContainerRef.createComponent(MyComponent)`

## Where Leap looks

- Files of type: script

## Official guide

- <https://angular.dev/api/core/ViewContainerRef>

## Change or switch off this rule

In `leap.json`: `"severity": { "LEAP564": "none" }` (or `info`, `warning`, `error`). In `.editorconfig`: `dotnet_diagnostic.LEAP564.severity = none`.
