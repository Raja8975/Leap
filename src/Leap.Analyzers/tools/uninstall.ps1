param($installPath, $toolsPath, $package, $project)

# Removes the Leap analyzer from classic packages.config projects (see install.ps1).

if ($project.Object.SupportsPackageDependencyResolution) {
    if ($project.Object.SupportsPackageDependencyResolution()) { return }
}

$analyzersPath = Join-Path $installPath "analyzers\dotnet\cs"
if (-not (Test-Path $analyzersPath)) { return }
if ($null -eq $project.Object.AnalyzerReferences) { return }

foreach ($analyzer in Get-ChildItem $analyzersPath -Filter *.dll) {
    try { $project.Object.AnalyzerReferences.Remove($analyzer.FullName) } catch { }
}
