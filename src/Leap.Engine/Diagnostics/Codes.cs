namespace Leap.Engine.Diagnostics;

/// <summary>Process exit codes. Stable across versions: CI scripts depend on them.</summary>
public static class ExitCodes
{
    public const int Ok = 0;              // scan finished; nothing matched --fail-on
    public const int FindingsFailed = 1;  // scan finished; findings matched --fail-on
    public const int UsageError = 2;      // bad command line or unreadable leap.json / rules file
    public const int InternalError = 3;   // unexpected Leap error; a diagnostic log was written
}

/// <summary>
/// Every error code Leap can show, with what it means and what to do. Codes are never reused or renumbered;
/// a retired code stays listed as retired. The README table is generated from this list.
/// </summary>
public static class ErrorCodes
{
    public const string FindProjects = "LEAP-E101";
    public const string FindSources = "LEAP-E102";
    public const string ReadAssets = "LEAP-E103";
    public const string ReadProject = "LEAP-E104";
    public const string ReadSource = "LEAP-E105";
    public const string ReadWebFile = "LEAP-E106";
    public const string ReadPackageManifest = "LEAP-E107";
    public const string RuleFailed = "LEAP-E108";
    public const string CheckFailed = "LEAP-E199";
    public const string ConfigInvalid = "LEAP-E201";
    public const string ConfigUnreadable = "LEAP-E202";
    public const string RulesInvalid = "LEAP-E203";
    public const string RulesUnreadable = "LEAP-E204";
    public const string ReportUnwritable = "LEAP-E205";
    public const string BuiltInRulesMissing = "LEAP-E206";
    public const string Unexpected = "LEAP-E999";

    public static readonly IReadOnlyDictionary<string, (string Meaning, string WhatToDo)> All = new Dictionary<string, (string, string)>
    {
        [FindProjects] = ("Could not list projects under the scan folder.", "Check the folder exists and you can read it."),
        [FindSources] = ("Could not list the C# files of one project.", "Check permissions on that project folder."),
        [ReadAssets] = ("obj/project.assets.json is unreadable or corrupt.", "Leap used the .csproj instead. Run 'dotnet restore' to refresh it."),
        [ReadProject] = ("A .csproj is not valid XML.", "Open the file named in the message and fix the XML."),
        [ReadSource] = ("A C# file could not be read (locked or no permission).", "Close the program holding it, or check permissions."),
        [ReadWebFile] = ("An HTML, Razor, CSS, script or SQL file could not be read.", "Close the program holding it, or check permissions."),
        [ReadPackageManifest] = ("package.json or package-lock.json is unreadable or not valid JSON.", "Fix the file at the line shown; Leap skipped npm checks for it."),
        [RuleFailed] = ("One rule could not be applied to one file (e.g. its pattern took over 1 second).", "Leap skipped that rule for that file. If it is a team rule, simplify its pattern."),
        [CheckFailed] = ("A Leap check hit an unexpected error on one item.", "Leap bug: report it with the log (class, method, line are in it)."),
        [ConfigInvalid] = ("leap.json is not valid JSON.", "Fix the file at the line and column shown."),
        [ConfigUnreadable] = ("leap.json could not be read.", "Check the file is not locked and you can read it."),
        [RulesInvalid] = ("A .rules.json file is not valid JSON.", "Fix the file at the line and column shown."),
        [RulesUnreadable] = ("A .rules.json file could not be read.", "Check the file is not locked and you can read it."),
        [ReportUnwritable] = ("The report file could not be written.", "Check the --out folder exists and is writable."),
        [BuiltInRulesMissing] = ("Leap's built-in rule catalog is missing.", "Reinstall Leap.Tool."),
        [Unexpected] = ("Leap hit an unexpected error.", "Leap bug, not your code: report it with the log file."),
    };
}
