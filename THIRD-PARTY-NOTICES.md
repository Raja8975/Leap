# Third-party notices

Leap is MIT-licensed. It is built with, and in some packages redistributes, the components below.
All are open source under licenses compatible with MIT. No component is closed source, paid, or phones home.

| Component | Used for | License | Shipped inside Leap? |
|---|---|---|---|
| Microsoft.CodeAnalysis.CSharp (Roslyn) | Reading C# code (CLI) | MIT | Leap.Tool: yes · Leap analyzer: no (Visual Studio / the SDK provide it) |
| Microsoft.CodeAnalysis.CSharp.Workspaces | Ctrl+. code fixes | MIT | No (provided by the IDE) |
| Microsoft.CodeAnalysis.Analyzers | Build-time checks of the analyzer itself | MIT | No (build only) |
| .NET runtime / BCL (System.Text.Json etc.) | Runtime | MIT | No (part of .NET) |
| xunit, xunit.runner.visualstudio | Tests | Apache-2.0 | No (tests only) |
| Microsoft.NET.Test.Sdk | Tests | MIT | No (tests only) |

Rule catalog content (`rules/leap.rules.json`) is written by Leap contributors from public release notes and is MIT-licensed.
It links to vendor documentation; it does not copy it.

When a dependency is added or upgraded, update this table in the same pull request (see CONTRIBUTING.md).
