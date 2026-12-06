using Leap.Core;
using Leap.Engine.Abstractions;

namespace Leap.Engine.Checks;

/// <summary>
/// Deprecated, replaced, vulnerable or end-of-life packages, for every ecosystem that has a registered
/// <see cref="IPackageReader"/> (NuGet and npm today). A new ecosystem = a new reader; this class does not change.
/// </summary>
public sealed class PackageCheck(IEnumerable<IPackageReader> readers) : IScanCheck
{
    private readonly IReadOnlyList<IPackageReader> _readers = readers.ToList();

    public string Name => "packages";

    public IEnumerable<Finding> Run(ProjectInfo project, ScanContext context)
    {
        var rules = context.Catalog.PackageRules.ToList();
        if (rules.Count == 0) return [];

        var result = new List<Finding>();
        foreach (var reader in _readers)
        {
            var ecosystemRules = rules.Where(r => r.Ecosystem == reader.Ecosystem).ToList();
            if (ecosystemRules.Count == 0) continue;

            foreach (var (rule, package) in PackageRules.Match(ecosystemRules, reader.Read(project, context)))
            {
                var finding = Finding.From(rule, project.Name, package.File, package.Line);
                finding.Message = PackageRules.Describe(rule, package);
                result.Add(finding);
            }
        }
        return result;
    }
}
