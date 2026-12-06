namespace Leap.Core
{
    /// <summary>One problem Leap found, with its fix. Produced by the CLI scanner; the IDE shows the same data as diagnostics.</summary>
    public sealed class Finding
    {
        public string RuleId { get; set; } = "";
        public string Project { get; set; } = "";
        public string File { get; set; } = "";
        public int Line { get; set; }
        public string Message { get; set; } = "";
        public string? Suggestion { get; set; }
        public string Safety { get; set; } = Core.Safety.Required;
        public string? Docs { get; set; }

        /// <summary>Plain-language safety label shown to people, e.g. "Must fix before upgrading".</summary>
        public string SafetyLabel => Core.Safety.Label(Safety);

        /// <summary>Leap's own help page for this rule (plain explanation, before/after, vendor link).</summary>
        public string HelpUri => LeapLinks.RulePage(RuleId);

        public static Finding From(Rule rule, string project, string file, int line) => new Finding
        {
            RuleId = rule.Id,
            Project = project,
            File = file,
            Line = line,
            Message = rule.Message,
            Suggestion = rule.Fix,
            Safety = rule.Safety,
            Docs = rule.Docs,
        };
    }
}
