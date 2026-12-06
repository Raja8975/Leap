using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Leap.Core
{
    /// <summary>
    /// Tiny dependency-free JSON reader. Analyzers run inside the IDE process, where loading
    /// extra assemblies (such as System.Text.Json on netstandard2.0) is fragile, so the rule
    /// catalog is parsed with this instead.
    /// Values: Dictionary&lt;string, object?&gt;, List&lt;object?&gt;, string, double, bool, null.
    /// </summary>
    public static class MiniJson
    {
        public static object? Parse(string json)
        {
            if (json == null) throw new ArgumentNullException(nameof(json));
            int i = 0;
            object? value = ReadValue(json, ref i);
            SkipWhitespace(json, ref i);
            if (i != json.Length) throw Error(json, i, "Unexpected trailing characters");
            return value;
        }

        private static object? ReadValue(string s, ref int i)
        {
            SkipWhitespace(s, ref i);
            if (i >= s.Length) throw Error(s, i, "Unexpected end of JSON");
            char c = s[i];
            switch (c)
            {
                case '{': return ReadObject(s, ref i);
                case '[': return ReadArray(s, ref i);
                case '"': return ReadString(s, ref i);
                case 't': Expect(s, ref i, "true"); return true;
                case 'f': Expect(s, ref i, "false"); return false;
                case 'n': Expect(s, ref i, "null"); return null;
                default:
                    if (c == '-' || char.IsDigit(c)) return ReadNumber(s, ref i);
                    throw Error(s, i, "Unexpected character '" + c + "'");
            }
        }

        private static Dictionary<string, object?> ReadObject(string s, ref int i)
        {
            var result = new Dictionary<string, object?>(StringComparer.Ordinal);
            i++; // {
            SkipWhitespace(s, ref i);
            if (i < s.Length && s[i] == '}') { i++; return result; }
            while (true)
            {
                SkipWhitespace(s, ref i);
                if (i >= s.Length || s[i] != '"') throw Error(s, i, "Expected property name");
                string key = ReadString(s, ref i);
                SkipWhitespace(s, ref i);
                if (i >= s.Length || s[i] != ':') throw Error(s, i, "Expected ':'");
                i++;
                result[key] = ReadValue(s, ref i);
                SkipWhitespace(s, ref i);
                if (i >= s.Length) throw Error(s, i, "Unexpected end of object");
                if (s[i] == ',') { i++; continue; }
                if (s[i] == '}') { i++; return result; }
                throw Error(s, i, "Expected ',' or '}'");
            }
        }

        private static List<object?> ReadArray(string s, ref int i)
        {
            var result = new List<object?>();
            i++; // [
            SkipWhitespace(s, ref i);
            if (i < s.Length && s[i] == ']') { i++; return result; }
            while (true)
            {
                result.Add(ReadValue(s, ref i));
                SkipWhitespace(s, ref i);
                if (i >= s.Length) throw Error(s, i, "Unexpected end of array");
                if (s[i] == ',') { i++; continue; }
                if (s[i] == ']') { i++; return result; }
                throw Error(s, i, "Expected ',' or ']'");
            }
        }

        private static string ReadString(string s, ref int i)
        {
            var sb = new StringBuilder();
            i++; // opening quote
            while (i < s.Length)
            {
                char c = s[i++];
                if (c == '"') return sb.ToString();
                if (c != '\\') { sb.Append(c); continue; }
                if (i >= s.Length) break;
                char e = s[i++];
                switch (e)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'u':
                        if (i + 4 > s.Length) throw Error(s, i, "Bad unicode escape");
                        sb.Append((char)int.Parse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                        i += 4;
                        break;
                    default: throw Error(s, i, "Bad escape '\\" + e + "'");
                }
            }
            throw Error(s, i, "Unterminated string");
        }

        private static double ReadNumber(string s, ref int i)
        {
            int start = i;
            while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
            return double.Parse(s.Substring(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        private static void Expect(string s, ref int i, string word)
        {
            if (string.CompareOrdinal(s, i, word, 0, word.Length) != 0) throw Error(s, i, "Expected '" + word + "'");
            i += word.Length;
        }

        private static void SkipWhitespace(string s, ref int i)
        {
            while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
        }

        /// <summary>Error with line and column, so a broken leap.json or rules file is easy to find and fix.</summary>
        private static FormatException Error(string s, int i, string message)
        {
            int line = 1, column = 1;
            for (int k = 0; k < i && k < s.Length; k++)
            {
                if (s[k] == '\n') { line++; column = 1; }
                else column++;
            }
            return new FormatException(message + " (line " + line + ", column " + column + ").");
        }
    }
}
