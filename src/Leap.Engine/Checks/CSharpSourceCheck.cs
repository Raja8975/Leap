using Leap.Core;
using Leap.Engine.Abstractions;
using Leap.Engine.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Leap.Engine.Checks;

/// <summary>
/// Moved namespaces and removed / insecure APIs in C# files ("namespace-moved", "member-replaced").
/// The command line has no compiled symbols, so it matches by syntax; the IDE analyzer does the same with full symbols.
/// Each file is guarded on its own: one unreadable file never hides findings in the others.
/// </summary>
public sealed class CSharpSourceCheck : IScanCheck
{
    public string Name => "csharp-source";

    public IEnumerable<Finding> Run(ProjectInfo project, ScanContext context)
    {
        var namespaceRules = context.Catalog.NamespaceRules.Where(r => r.From != null)
            .GroupBy(r => r.From!).ToDictionary(g => g.Key, g => g.Last(), StringComparer.Ordinal);
        var memberRules = context.Catalog.MemberRules.Where(r => r.Member != null).ToLookup(r => r.Member!, StringComparer.Ordinal);
        if (namespaceRules.Count == 0 && memberRules.Count == 0) return [];

        var result = new List<Finding>();
        foreach (var file in project.SourceFiles)
        {
            try
            {
                result.AddRange(Analyze(file, project.Name, context.Files.ReadAllText(file), namespaceRules, memberRules));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                context.Report(ErrorCodes.ReadSource, "read-source", file, ex);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context.Report(ErrorCodes.CheckFailed, "analyse-source", file, ex);
            }
        }
        return result;
    }

    private static IEnumerable<Finding> Analyze(string file, string project, string text,
        Dictionary<string, Rule> namespaceRules, ILookup<string, Rule> memberRules)
    {
        var root = CSharpSyntaxTree.ParseText(text, path: file).GetRoot();

        foreach (var u in root.DescendantNodes().OfType<UsingDirectiveSyntax>())
        {
            var name = u.Name?.ToString();
            if (name != null && namespaceRules.TryGetValue(name, out var rule))
                yield return Finding.From(rule, project, file, Line(u));
        }

        foreach (var id in root.DescendantNodes().OfType<IdentifierNameSyntax>())
        {
            foreach (var rule in memberRules[id.Identifier.ValueText])
            {
                if (!MatchesByText(rule, id)) continue;
                yield return Finding.From(rule, project, file, Line(id));
                break; // one finding per usage
            }
        }
    }

    /// <summary>Without symbols: a member with a common name must be written with its type (Type.Member); distinctive names match alone.</summary>
    private static bool MatchesByText(Rule rule, IdentifierNameSyntax id)
    {
        if (rule.MatchByNameWhenUnresolved || string.IsNullOrEmpty(rule.ContainingType)) return true;
        var typeName = rule.ContainingType!.Split('.').Last();
        return id.Parent is MemberAccessExpressionSyntax access
               && access.Name == id
               && access.Expression.ToString().EndsWith(typeName, StringComparison.Ordinal);
    }

    private static int Line(SyntaxNode node) => node.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
}
