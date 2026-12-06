using System.Text.Json;
using Leap.Core;
using Leap.Engine.Abstractions;
using Leap.Engine.Diagnostics;

namespace Leap.Engine.Reporting;

/// <summary>Terminal report: calm, short, every finding with its fix; problems Leap hit are listed with where to look.</summary>
public sealed class TextReportWriter : IReportWriter
{
    public string Format => "text";

    public string Write(ReportContext r)
    {
        var lines = new List<string>();
        if (r.Findings.Count == 0) lines.Add("Leap ✓ Nothing to fix. This solution is ready to upgrade.");
        else
        {
            lines.Add($"Leap found {r.Findings.Count} thing(s) to fix, each with its fix:");
            lines.Add("");
            foreach (var group in r.Findings.GroupBy(f => f.Project))
            {
                lines.Add(group.Key);
                foreach (var f in group)
                {
                    lines.Add($"  {r.Marker}  {r.Relative(f.File)}:{f.Line}   {f.SafetyLabel}");
                    lines.Add($"      {f.Message}");
                    if (!string.IsNullOrEmpty(f.Suggestion)) lines.Add($"      Do this instead: {f.Suggestion}");
                    lines.Add($"      More: leap explain {f.RuleId}");
                }
                lines.Add("");
            }
        }

        if (r.Warnings.Count > 0)
        {
            lines.Add($"Settings to check ({r.Warnings.Count}):");
            lines.AddRange(r.Warnings.Select(w => "  - " + w));
            lines.Add("");
        }

        if (r.Issues.Count > 0)
        {
            lines.Add($"Leap could not fully read {r.Issues.Count} item(s); everything else was scanned:");
            foreach (var i in r.Issues)
            {
                lines.Add($"  {i.Code}  {r.Time(i.Time)}  {r.Relative(i.Path)}: {i.Message}");
                if (i.Error?.LeapOrigin is { } at)
                    lines.Add($"      class {at.Class} | method {at.Method} | line {at.LineText}");
            }
            lines.Add("  To report this, run:  leap scan --log leap.log  and attach leap.log (no source code inside).");
            lines.Add("");
        }

        lines.Add($"Scanned {r.Time(r.GeneratedAt)} · Leap {LeapVersion.ProductShort} · local only, 0 network requests, nothing uploaded.");
        return string.Join(Environment.NewLine, lines);
    }
}

/// <summary>Machine-readable report. Its layout is versioned by "reportSchemaVersion" (see VERSIONING.md).</summary>
public sealed class JsonReportWriter : IReportWriter
{
    internal static readonly JsonSerializerOptions Options = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public string Format => "json";

    public string Write(ReportContext r) => JsonSerializer.Serialize(new
    {
        reportSchemaVersion = LeapVersion.ReportSchema.ToString(),
        leapVersion = LeapVersion.Product,
        generatedAt = r.Time(r.GeneratedAt),
        generatedAtUtc = r.GeneratedAt.ToUniversalTime().ToString("O"),
        timestampFormat = r.TimestampFormat,
        findings = r.Findings,
        issues = r.Issues.Select(i => new
        {
            i.Code,
            i.Stage,
            path = r.Relative(i.Path),
            i.Message,
            time = r.Time(i.Time),
            exception = i.Error == null ? null : Describe(i.Error),
        }),
        warnings = r.Warnings,
    }, Options);

    /// <summary>Class, method and line as separate fields, for every frame and inner exception.</summary>
    internal static object Describe(ExceptionDetails e) => new
    {
        type = e.Type,
        message = e.Message,
        @class = e.LeapOrigin?.Class,
        method = e.LeapOrigin?.Method,
        line = e.LeapOrigin?.Line,
        file = e.LeapOrigin?.File,
        frames = e.Frames.Select(f => new { @class = f.Class, method = f.Method, line = f.Line, file = f.File }),
        inner = e.Inner.Select(Describe),
    };
}

/// <summary>SARIF 2.1.0 for GitHub / Azure DevOps code scanning. Times use ISO 8601 UTC here because the SARIF standard requires it.</summary>
public sealed class SarifReportWriter : IReportWriter
{
    public string Format => "sarif";

    public string Write(ReportContext r)
    {
        var sarif = new
        {
            version = "2.1.0",
            schema = "https://json.schemastore.org/sarif-2.1.0.json",
            runs = new[]
            {
                new
                {
                    tool = new
                    {
                        driver = new
                        {
                            name = "Leap",
                            version = LeapVersion.Product,
                            semanticVersion = LeapVersion.ProductShort,
                            rules = r.Findings.GroupBy(f => f.RuleId).Select(g => new
                            {
                                id = g.Key,
                                shortDescription = new { text = g.First().Message },
                                helpUri = LeapLinks.RulePage(g.Key),
                            }).ToArray(),
                        },
                    },
                    invocations = new[]
                    {
                        new
                        {
                            executionSuccessful = true,
                            endTimeUtc = r.GeneratedAt.ToUniversalTime().ToString("O"),
                            toolExecutionNotifications = Notifications(r),
                        },
                    },
                    results = r.Findings.Select(f => new
                    {
                        ruleId = f.RuleId,
                        level = f.Safety == Safety.Required ? "error" : "warning",
                        message = new { text = (string.IsNullOrEmpty(f.Suggestion) ? f.Message : $"{f.Message} Do this instead: {f.Suggestion}") + $" ({f.SafetyLabel})" },
                        locations = new[] { new { physicalLocation = new { artifactLocation = new { uri = r.Relative(f.File) }, region = new { startLine = f.Line } } } },
                    }).ToArray(),
                    properties = new { reportSchemaVersion = LeapVersion.ReportSchema.ToString(), generatedAt = r.Time(r.GeneratedAt) },
                },
            },
        };
        return JsonSerializer.Serialize(sarif, JsonReportWriter.Options).Replace("\"schema\"", "\"$schema\"");
    }

    private static object[] Notifications(ReportContext r)
    {
        var list = new List<object>();
        foreach (var i in r.Issues)
        {
            var at = i.Error?.LeapOrigin;
            list.Add(new
            {
                level = "error",
                timeUtc = i.Time.ToUniversalTime().ToString("O"),
                message = new { text = $"{i.Code} {i.Stage} ({r.Time(i.Time)}): {i.Message}" + (at != null ? $" [class {at.Class} | method {at.Method} | line {at.LineText}]" : "") },
                locations = new[] { new { physicalLocation = new { artifactLocation = new { uri = r.Relative(i.Path) } } } },
                properties = new { code = i.Code, @class = at?.Class, method = at?.Method, line = at?.Line },
            });
        }
        foreach (var w in r.Warnings) list.Add(new { level = "warning", message = new { text = w } });
        return list.ToArray();
    }
}
