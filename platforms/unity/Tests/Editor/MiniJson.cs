// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Aether.UI.Tests
{
    /// <summary>Minimal JSON reader for tests; avoids external packages and JsonUtility dictionaries.</summary>
    internal static class MiniJson
    {
        public static object Parse(string json)
        {
            if (json == null)
            {
                throw new ArgumentNullException("json");
            }
            int index = 0;
            object value = ParseValue(json, ref index);
            SkipWhitespace(json, ref index);
            if (index != json.Length)
            {
                throw new FormatException("Unexpected trailing content at index " + index);
            }
            return value;
        }

        private static void SkipWhitespace(string s, ref int index)
        {
            while (index < s.Length && char.IsWhiteSpace(s[index]))
            {
                index++;
            }
        }

        private static object ParseValue(string s, ref int index)
        {
            SkipWhitespace(s, ref index);
            if (index >= s.Length)
            {
                throw new FormatException("Unexpected end of JSON");
            }
            char c = s[index];
            switch (c)
            {
                case '{':
                    return ParseObject(s, ref index);
                case '[':
                    return ParseArray(s, ref index);
                case '"':
                    return ParseString(s, ref index);
                case 't':
                    ExpectLiteral(s, ref index, "true");
                    return true;
                case 'f':
                    ExpectLiteral(s, ref index, "false");
                    return false;
                case 'n':
                    ExpectLiteral(s, ref index, "null");
                    return null;
                default:
                    return ParseNumber(s, ref index);
            }
        }

        private static void ExpectLiteral(string s, ref int index, string literal)
        {
            if (index + literal.Length > s.Length
                || string.CompareOrdinal(s, index, literal, 0, literal.Length) != 0)
            {
                throw new FormatException("Expected '" + literal + "' at index " + index);
            }
            index += literal.Length;
        }

        private static Dictionary<string, object> ParseObject(string s, ref int index)
        {
            var result = new Dictionary<string, object>();
            index++;
            SkipWhitespace(s, ref index);
            if (index < s.Length && s[index] == '}')
            {
                index++;
                return result;
            }
            while (true)
            {
                SkipWhitespace(s, ref index);
                if (index >= s.Length || s[index] != '"')
                {
                    throw new FormatException("Expected object key at index " + index);
                }
                string key = ParseString(s, ref index);
                SkipWhitespace(s, ref index);
                if (index >= s.Length || s[index] != ':')
                {
                    throw new FormatException("Expected ':' at index " + index);
                }
                index++;
                result[key] = ParseValue(s, ref index);
                SkipWhitespace(s, ref index);
                if (index >= s.Length)
                {
                    throw new FormatException("Unterminated object");
                }
                if (s[index] == ',')
                {
                    index++;
                    continue;
                }
                if (s[index] == '}')
                {
                    index++;
                    return result;
                }
                throw new FormatException("Expected ',' or '}' at index " + index);
            }
        }

        private static List<object> ParseArray(string s, ref int index)
        {
            var result = new List<object>();
            index++;
            SkipWhitespace(s, ref index);
            if (index < s.Length && s[index] == ']')
            {
                index++;
                return result;
            }
            while (true)
            {
                result.Add(ParseValue(s, ref index));
                SkipWhitespace(s, ref index);
                if (index >= s.Length)
                {
                    throw new FormatException("Unterminated array");
                }
                if (s[index] == ',')
                {
                    index++;
                    continue;
                }
                if (s[index] == ']')
                {
                    index++;
                    return result;
                }
                throw new FormatException("Expected ',' or ']' at index " + index);
            }
        }

        private static string ParseString(string s, ref int index)
        {
            index++;
            var sb = new StringBuilder();
            while (index < s.Length)
            {
                char c = s[index++];
                if (c == '"')
                {
                    return sb.ToString();
                }
                if (c != '\\')
                {
                    sb.Append(c);
                    continue;
                }
                if (index >= s.Length)
                {
                    throw new FormatException("Unterminated escape sequence");
                }
                char esc = s[index++];
                switch (esc)
                {
                    case '"':
                        sb.Append('"');
                        break;
                    case '\\':
                        sb.Append('\\');
                        break;
                    case '/':
                        sb.Append('/');
                        break;
                    case 'b':
                        sb.Append('\b');
                        break;
                    case 'f':
                        sb.Append('\f');
                        break;
                    case 'n':
                        sb.Append('\n');
                        break;
                    case 'r':
                        sb.Append('\r');
                        break;
                    case 't':
                        sb.Append('\t');
                        break;
                    case 'u':
                        if (index + 4 > s.Length)
                        {
                            throw new FormatException("Invalid unicode escape");
                        }
                        string hex = s.Substring(index, 4);
                        index += 4;
                        int code = int.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                        sb.Append((char)code);
                        break;
                    default:
                        throw new FormatException("Unknown escape '\\" + esc + "'");
                }
            }
            throw new FormatException("Unterminated string");
        }

        private static double ParseNumber(string s, ref int index)
        {
            int start = index;
            if (index < s.Length && s[index] == '-')
            {
                index++;
            }
            while (index < s.Length && ((s[index] >= '0' && s[index] <= '9')
                || s[index] == '.' || s[index] == 'e' || s[index] == 'E'
                || s[index] == '+' || s[index] == '-'))
            {
                index++;
            }
            if (index == start)
            {
                throw new FormatException("Expected value at index " + index);
            }
            return double.Parse(s.Substring(start, index - start), NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        public static Dictionary<string, object> AsObject(object value)
        {
            var dict = value as Dictionary<string, object>;
            if (dict == null)
            {
                throw new InvalidCastException("Expected JSON object");
            }
            return dict;
        }

        public static List<object> AsArray(object value)
        {
            var list = value as List<object>;
            if (list == null)
            {
                throw new InvalidCastException("Expected JSON array");
            }
            return list;
        }

        public static string AsString(object value)
        {
            return value as string;
        }

        public static double AsDouble(object value)
        {
            if (value is double)
            {
                return (double)value;
            }
            throw new InvalidCastException("Expected JSON number");
        }

        public static int AsInt(object value)
        {
            return (int)Math.Round(AsDouble(value));
        }

        public static bool AsBool(object value)
        {
            if (value is bool)
            {
                return (bool)value;
            }
            throw new InvalidCastException("Expected JSON boolean");
        }
    }
}
