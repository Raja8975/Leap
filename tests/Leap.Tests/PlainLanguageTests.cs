using Leap.Core;
using Leap.Engine.Help;
using Leap.Engine.Reporting;
using Xunit;

namespace Leap.Tests;

/// <summary>Users read plain words, never internal terms; every rule has help they can open.</summary>
public class PlainLanguageTests
{
    private static readonly RuleCatalog BuiltIn =
        RuleCatalog.FromJson(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "leap.rules.json")));

    [Theory]
    [InlineData("required", "Must fix before upgrading")]
    [InlineData("behaviour-change", "Works, but check the behaviour")]
    [InlineData("conditional", "Depends on your code, check it")]
    [InlineData("equivalent", "Same behaviour, safe to apply")]
    public void Safety_is_shown_in_plain_words(string safety, string label) =>
        Assert.Equal(label, Safety.Label(safety));

    [Fact]
    public void Message_reads_what_happened_then_what_to_do_then_how_urgent()
    {
        var rule = BuiltIn.Rules.First(r => r.Id == "LEAP301");
        Assert.StartsWith("AddVersionedApiExplorer() was removed", rule.FullMessage);
        Assert.Contains("Do this instead: ", rule.FullMessage);
        Assert.EndsWith("(Must fix before upgrading)", rule.FullMessage);
        Assert.DoesNotContain("[required]", rule.FullMessage);
    }

    [Fact]
    public void Text_report_uses_plain_labels_and_points_to_help()
    {
        var finding = Finding.From(BuiltIn.Rules.First(r => r.Id == "LEAP301"), "Api", "/x/Program.cs", 4);
        var text = new TextReportWriter().Write(new ReportContext([finding], "/x", DateTimeOffset.Now));

        Assert.Contains("Must fix before upgrading", text);
        Assert.Contains("Do this instead:", text);
        Assert.Contains("More: leap explain LEAP301", text);
        Assert.DoesNotContain("[required]", text);
    }

    [Fact]
    public void Every_finding_starts_with_the_leap_marker()
    {
        var finding = Finding.From(BuiltIn.Rules.First(r => r.Id == "LEAP301"), "Api", "/x/Program.cs", 4);
        var text = new TextReportWriter().Write(new ReportContext([finding], "/x", DateTimeOffset.Now));
        Assert.Contains("\u25B6 Leap  Program.cs:4", text);
    }

    // Optional blue marker test (disabled with the feature; uncomment together with ReportContext.UseColor):
    // [Fact]
    // public void Only_the_leap_marker_is_blue_and_only_in_a_colour_terminal()
    // {
    //     var finding = Finding.From(BuiltIn.Rules.First(r => r.Id == "LEAP301"), "Api", "/x/Program.cs", 4);
    //     var plain = new TextReportWriter().Write(new ReportContext([finding], "/x", DateTimeOffset.Now));
    //     var color = new TextReportWriter().Write(new ReportContext([finding], "/x", DateTimeOffset.Now, useColor: true));
    //     Assert.DoesNotContain("\u001b[", plain);                                  // files and pipes stay clean
    //     Assert.Contains("\u001b[94m\u25B6 Leap\u001b[0m  Program.cs:4", color);   // blue marker, then normal text
    // }

    [Fact]
    public void Explain_gives_what_happened_fix_example_and_urgency()
    {
        var text = RuleHelp.Explain(BuiltIn, "leap301")!;   // case does not matter
        Assert.Contains("What happened", text);
        Assert.Contains("Do this instead", text);
        Assert.Contains("Before", text);
        Assert.Contains("After", text);
        Assert.Contains("How urgent: Must fix before upgrading", text);
        Assert.Null(RuleHelp.Explain(BuiltIn, "LEAP000"));
    }

    [Fact]
    public void Every_built_in_rule_gets_a_help_page_and_an_index()
    {
        var fs = new InMemoryFileSystem();
        var count = RuleHelp.WriteAll(BuiltIn, Path.Combine(Path.GetTempPath(), "leap-docs-" + Guid.NewGuid()), fs);

        Assert.Equal(BuiltIn.Rules.Select(r => r.Id).Distinct().Count(), count);
        Assert.Equal("https://github.com/OWNER/leap/blob/main/docs/rules/LEAP301.md", LeapLinks.RulePage("LEAP301"));
    }
}
