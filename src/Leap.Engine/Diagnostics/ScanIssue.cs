using Leap.Core;

namespace Leap.Engine.Diagnostics;

/// <summary>
/// A problem Leap hit while scanning one project or file. The scan continues; issues are listed at the end.
/// Carries when it happened and the full breakdown of the exception (class, method, line for every frame).
/// </summary>
public sealed record ScanIssue(string Code, string Stage, string Path, string Message, DateTimeOffset Time, ExceptionDetails? Error)
{
    public string ExceptionType => Error?.Type ?? "";

    /// <summary>The Leap class / method / line to look at first, e.g. "class Leap.Engine.Checks.CSharpSourceCheck | method Run | line 41".</summary>
    public string Location => Error?.LeapOrigin?.ToString() ?? "not available";

    public static ScanIssue From(string code, string stage, string path, Exception exception, IClock? clock = null) =>
        new(code, stage, path, exception.Message, (clock ?? SystemClock.Instance).Now, ExceptionDetails.From(exception));
}
