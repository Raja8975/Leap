using System;
using System.Globalization;

namespace Leap.Core
{
    /// <summary>Source of "now". Injected everywhere a time is recorded, so tests and support tools can pin it.</summary>
    public interface IClock
    {
        DateTimeOffset Now { get; }
    }

    /// <summary>The real clock (local time with its UTC offset).</summary>
    public sealed class SystemClock : IClock
    {
        public static readonly SystemClock Instance = new SystemClock();
        public DateTimeOffset Now => DateTimeOffset.Now;
    }

    /// <summary>
    /// How Leap writes dates and times: day-month-year, 24-hour clock, e.g. "14-11-2026 18:42:07".
    /// Always formatted with the invariant culture, so a log reads the same on every machine and language.
    /// Teams can change the pattern and the time zone in leap.json ("log": { "timestampFormat", "timeZone" }).
    /// </summary>
    public static class LeapTime
    {
        /// <summary>DD-MM-YYYY, 24-hour clock.</summary>
        public const string DefaultFormat = "dd-MM-yyyy HH:mm:ss";

        /// <summary>Same order, safe for file names (no ':' or '/').</summary>
        public const string FileNameFormat = "ddMMyyyy-HHmmss";

        public static string Format(DateTimeOffset time, string? format = null, bool utc = false)
        {
            var t = utc ? time.ToUniversalTime() : time;
            try
            {
                return t.ToString(string.IsNullOrWhiteSpace(format) ? DefaultFormat : format, CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                return t.ToString(DefaultFormat, CultureInfo.InvariantCulture);
            }
        }

        /// <summary>"+05:30" style offset, written once in the log header so local times are unambiguous.</summary>
        public static string Offset(DateTimeOffset time)
        {
            var o = time.Offset;
            return (o < TimeSpan.Zero ? "-" : "+") + o.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
        }

        public static bool IsValidFormat(string? format)
        {
            if (string.IsNullOrWhiteSpace(format)) return false;
            // A log time needs day, month, year and hour; anything less is almost certainly a typo.
            var f = format!;
            if (f.IndexOf('d') < 0 || f.IndexOf('M') < 0 || f.IndexOf('y') < 0 || (f.IndexOf('H') < 0 && f.IndexOf('h') < 0)) return false;
            try
            {
                new DateTimeOffset(2026, 11, 14, 18, 42, 7, TimeSpan.Zero).ToString(f, CultureInfo.InvariantCulture);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
