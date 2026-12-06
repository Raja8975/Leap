using Leap.Core;
using Leap.Engine.Abstractions;
using Leap.Engine.Diagnostics;

namespace Leap.Engine.Checks;

/// <summary>
/// Web and database files: HTML, Razor (.cshtml), Blazor (.razor), Web Forms (.aspx/.ascx/.master), Angular templates,
/// CSS/SCSS/LESS, JavaScript/TypeScript (Angular, AngularJS, React, jQuery), SQL Server scripts, plus text patterns in C#.
/// All matching is done by <see cref="TextRuleEngine"/> in Leap.Core, the same code the Visual Studio analyzer runs.
/// Each file and each rule is guarded on its own.
/// </summary>
public sealed class TextRulesCheck : IScanCheck
{
    public string Name => "web-and-sql";

    public IEnumerable<Finding> Run(ProjectInfo project, ScanContext context)
    {
        var rules = context.Catalog.TextRules.Concat(context.Catalog.NamespaceRules).ToList();
        if (rules.Count == 0) return [];

        var result = new List<Finding>();
        foreach (var file in project.Files)
        {
            if (FileLanguages.Of(file) is null) continue;
            string text;
            try
            {
                text = context.Files.ReadAllText(file);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                context.Report(ErrorCodes.ReadWebFile, "read-file", file, ex);
                continue;
            }

            var matches = TextRuleEngine.Scan(file, text, rules, includeRazorUsings: true,
                onRuleError: (rule, ex) => context.Report(ErrorCodes.RuleFailed, $"rule {rule.Id} ({rule.Source})", file, ex));

            foreach (var m in matches)
            {
                var finding = Finding.From(m.Rule, project.Name, file, m.Line);
                if (m.Detail != null) finding.Message = $"{m.Rule.Message} (found {m.Detail})";
                result.Add(finding);
            }
        }
        return result;
    }
}
