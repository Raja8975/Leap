param($installPath, $toolsPath, $package, $project)

# Classic .NET Framework projects that use packages.config (ASP.NET MVC 5, Web Forms, WinForms, WPF):
# Visual Studio runs this script to register the Leap analyzer. PackageReference / SDK-style projects
# never run it; NuGet adds analyzers for them automatically.

if ($project.Object.SupportsPackageDependencyResolution) {
    if ($project.Object.SupportsPackageDependencyResolution()) { return }
}

$analyzersPath = Join-Path $installPath "analyzers\dotnet\cs"
if (-not (Test-Path $analyzersPath)) { return }
if ($null -eq $project.Object.AnalyzerReferences) { return }

foreach ($analyzer in Get-ChildItem $analyzersPath -Filter *.dll) {
    $project.Object.AnalyzerReferences.Add($analyzer.FullName)
}
