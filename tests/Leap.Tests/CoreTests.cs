using Leap.Core;
using Leap.Engine.Diagnostics;
using Leap.Engine.Reporting;
using Leap.Engine.Scanning;
using Xunit;

namespace Leap.Tests;

public class CoreTests
{
    private static RuleCatalog BuiltIn() =>
        RuleCatalog.FromJson(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "leap.rules.json")));

    [Fact]
    public void Builtin_catalog_loads_all_rule_kinds()
    {
        var catalog = BuiltIn();
        Assert.NotEmpty(catalog.PackageRules);
        Assert.NotEmpty(catalog.MemberRules);
        Assert.NotEmpty(catalog.NamespaceRules);
    }

    [Fact]
    public void Team_rule_overrides_builtin_rule_with_same_id_and_target()
    {
        var catalog = BuiltIn();
        catalog.AddFromJson("""
            { "rules": [ { "id": "LEAP410", "kind": "package-replaced", "package": "System.Data.SqlClient",
                           "replacement": "Microsoft.Data.SqlClient", "message": "Team wording", "safety": "required" } ] }
            """);
        var rule = Assert.Single(catalog.PackageRules, r => r.Package == "System.Data.SqlClient");
        Assert.Equal("Team wording", rule.Message);
    }

    [Fact]
    public void Config_defaults_are_private_and_non_blocking()
    {
        var config = LeapConfig.Parse(null);
        Assert.Equal("off", config.Network);
        Assert.False(config.Telemetry);
        Assert.Equal("none", config.FailOn);
    }

    [Fact]
    public void Config_disables_rules_and_sets_severity()
    {
        var config = LeapConfig.Parse("""{ "disabled": ["LEAP321"], "severity": { "LEAP305": "none", "LEAP301": "error" } }""");
        Assert.False(config.IsEnabled("LEAP321"));
        Assert.False(config.IsEnabled("LEAP305"));
        Assert.Equal("error", config.SeverityOf("LEAP301", "warning"));
    }

    [Fact]
    public void Scanner_finds_the_api_versioning_break_in_a_solution()
    {
        var dir = Directory.CreateTempSubdirectory("leap-test").FullName;
        File.WriteAllText(Path.Combine(dir, "Api.csproj"), """
            <Project Sdk="Microsoft.NET.Sdk.Web">
              <ItemGroup>
                <PackageReference Include="Microsoft.AspNetCore.Mvc.Versioning.ApiExplorer" Version="5.1.0" />
              </ItemGroup>
            </Project>
            """);
        File.WriteAllText(Path.Combine(dir, "Program.cs"), """
            using Microsoft.AspNetCore.Mvc.Versioning;
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddVersionedApiExplorer(o => o.GroupNameFormat = "'v'VVV");
            """);

        var findings = new SolutionScanner(BuiltIn(), new LeapConfig()).Scan(dir);

        Assert.Contains(findings, f => f.RuleId == "LEAP410");               // deprecated package
        Assert.Contains(findings, f => f.RuleId == "LEAP305" && f.Line == 1); // namespace moved
        Assert.Contains(findings, f => f.RuleId == "LEAP301" && f.Line == 3); // removed method
    }

    [Fact]
    public void Report_states_zero_network_requests()
    {
        var text = new TextReportWriter().Write(new ReportContext([new Finding { RuleId = "LEAP301", Project = "Api", File = "/x/Program.cs", Line = 3, Message = "m" }], "/x", DateTimeOffset.Now));
        Assert.Contains("0 network requests", text);
    }
}
