using Leap.Core;
using Leap.Engine.Diagnostics;
using Leap.Engine.Reporting;
using Leap.Engine.Scanning;
using Xunit;

namespace Leap.Tests;

/// <summary>Leap must explain problems clearly and keep going wherever it safely can.</summary>
public class ErrorHandlingTests
{
    private static RuleCatalog BuiltIn() =>
        RuleCatalog.FromJson(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "leap.rules.json")));

    [Fact]
    public void Broken_json_reports_file_line_and_column()
    {
        var ex = Assert.Throws<FormatException>(() =>
            new RuleCatalog().AddFromJson("{\n  \"rules\": [\n    { \"id\": \"X\" \n  ]\n}", "team.rules.json"));

        Assert.Contains("team.rules.json", ex.Message);
        Assert.Contains("line 4", ex.Message);
    }

    [Fact]
    public void Invalid_rules_are_skipped_with_a_clear_warning()
    {
        var catalog = new RuleCatalog();
        catalog.AddFromJson("""
            { "rules": [
                { "id": "T1", "kind": "member-replaced", "message": "no member given" },
                { "id": "T2", "kind": "not-a-kind", "message": "m" },
                { "id": "T3", "kind": "namespace-moved", "from": "A", "to": "B", "message": "ok", "safety": "maybe" }
            ] }
            """, "team.rules.json");

        Assert.Single(catalog.Rules);                                         // only T3 survives
        Assert.Equal(Safety.Required, catalog.Rules[0].Safety);               // unknown safety falls back
        Assert.Contains(catalog.Warnings, w => w.Contains("T1") && w.Contains("needs \"member\""));
        Assert.Contains(catalog.Warnings, w => w.Contains("T2") && w.Contains("unknown kind"));
        Assert.Contains(catalog.Warnings, w => w.Contains("T3") && w.Contains("unknown safety"));
    }

    [Fact]
    public void Invalid_settings_fall_back_to_defaults_with_warnings()
    {
        var config = LeapConfig.Parse("""
            { "failOn": "sometimes", "severity": { "LEAP301": "loud" }, "privacy": { "telemetry": "yes" }, "typo": 1 }
            """);

        Assert.Equal("none", config.FailOn);
        Assert.False(config.Telemetry);
        Assert.Equal("warning", config.SeverityOf("LEAP301", "warning"));
        Assert.Equal(4, config.Warnings.Count);
        Assert.Contains(config.Warnings, w => w.Contains("unknown setting \"typo\""));
    }

    [Fact]
    public void Corrupt_assets_file_is_reported_and_scan_continues()
    {
        var dir = Directory.CreateTempSubdirectory("leap-err").FullName;
        File.WriteAllText(Path.Combine(dir, "Api.csproj"), """
            <Project Sdk="Microsoft.NET.Sdk">
              <ItemGroup><PackageReference Include="System.Data.SqlClient" Version="4.8.6" /></ItemGroup>
            </Project>
            """);
        Directory.CreateDirectory(Path.Combine(dir, "obj"));
        File.WriteAllText(Path.Combine(dir, "obj", "project.assets.json"), "{ this is not json");

        var scanner = new SolutionScanner(BuiltIn(), new LeapConfig());
        var findings = scanner.Scan(dir);

        Assert.Contains(scanner.Issues, i => i.Code == "LEAP-E103");          // reported...
        Assert.Contains(findings, f => f.RuleId == "LEAP410");                // ...and the .csproj fallback still found the package
    }

    [Fact]
    public void Missing_folder_gives_a_clear_error()
    {
        var scanner = new SolutionScanner(new RuleCatalog(), new LeapConfig());
        var ex = Assert.Throws<DirectoryNotFoundException>(() => scanner.Scan(Path.Combine(Path.GetTempPath(), "leap-does-not-exist-" + Guid.NewGuid())));
        Assert.Contains("Folder not found", ex.Message);
    }

    [Fact]
    public void Diagnostic_log_contains_environment_and_errors_but_can_hide_paths()
    {
        var root = Path.Combine(Path.GetTempPath(), "secret-project");
        var log = new DiagnosticLog(root, redactPaths: true);
        log.Issue(ScanIssue.From("LEAP-E105", "read-source", Path.Combine(root, "src", "Program.cs"), new IOException("locked")));
        var file = log.Write(Path.Combine(Path.GetTempPath(), $"leap-test-{Guid.NewGuid()}.log"));
        var text = File.ReadAllText(file);

        Assert.Contains("Leap version", text);
        Assert.Contains(".NET runtime", text);
        Assert.Contains("LEAP-E105", text);
        Assert.Contains("<root>/src/Program.cs", text);
        Assert.DoesNotContain("secret-project", text);
    }

    [Fact]
    public void Report_lists_scan_issues_and_how_to_report_them()
    {
        var issues = new[] { new ScanIssue("LEAP-E105", "read-source", "/x/A.cs", "locked", DateTimeOffset.Now, null) };
        var text = new TextReportWriter().Write(new ReportContext([], "/x", DateTimeOffset.Now, issues, ["leap.json: unknown setting \"typo\" ignored (check spelling)."]));

        Assert.Contains("could not fully read 1 item", text);
        Assert.Contains("--log leap.log", text);
        Assert.Contains("Settings to check", text);
    }
}
