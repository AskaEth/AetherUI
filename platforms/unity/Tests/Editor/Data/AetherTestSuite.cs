// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI.Tests
{
    /// <summary>
    /// Shared assertion and reporting harness for the data/content/path Editor suites.
    /// Prints "PASSED (N checks)" on success or logs each failure plus "FAILED (...)" and
    /// exits non-zero, matching the existing Core and Components runners.
    /// </summary>
    internal sealed class AetherTestSuite
    {
        private readonly List<string> _failures = new List<string>();
        private int _checks;

        public int CheckCount
        {
            get { return _checks; }
        }

        public int FailureCount
        {
            get { return _failures.Count; }
        }

        public IReadOnlyList<string> Failures
        {
            get { return _failures; }
        }

        public static void Run(string suiteName, Action<AetherTestSuite> body)
        {
            AetherTestSuite suite = new AetherTestSuite();
            try
            {
                if (body != null)
                {
                    body(suite);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("FAIL: " + suiteName + " test runner exception: " + ex);
                Debug.LogError("FAILED (runner error, " + suite.CheckCount + " checks, " + suite.FailureCount + " failures)");
                EditorApplication.Exit(1);
                return;
            }

            if (suite.FailureCount > 0)
            {
                for (int i = 0; i < suite.Failures.Count; i++)
                {
                    Debug.LogError("FAIL: " + suite.Failures[i]);
                }
                Debug.LogError("FAILED (" + suite.FailureCount + " failures, " + suite.CheckCount + " checks)");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log("Aether UI · Unity " + AetherTokens.LibraryVersion + " " + suiteName + " tests");
            Debug.Log("PASSED (" + suite.CheckCount + " checks)");
        }

        public void Check(string name, bool condition, string detail = null)
        {
            _checks++;
            if (!condition)
            {
                _failures.Add(name + (string.IsNullOrEmpty(detail) ? "" : ": " + detail));
            }
        }

        public void EqualInt(string name, int actual, int expected)
        {
            _checks++;
            if (actual != expected)
            {
                _failures.Add(name + ": expected " + expected.ToString(CultureInfo.InvariantCulture)
                    + ", got " + actual.ToString(CultureInfo.InvariantCulture));
            }
        }

        public void EqualBool(string name, bool actual, bool expected = true)
        {
            _checks++;
            if (actual != expected)
            {
                _failures.Add(name + ": expected " + expected + ", got " + actual);
            }
        }

        public void EqualString(string name, string actual, string expected)
        {
            _checks++;
            if (!string.Equals(actual, expected, StringComparison.Ordinal))
            {
                _failures.Add(name + ": expected '" + expected + "', got '" + (actual ?? "(null)") + "'");
            }
        }

        public void Close(string name, double actual, double expected, double tolerance = 1e-3)
        {
            _checks++;
            if (double.IsNaN(actual) || Math.Abs(actual - expected) > tolerance)
            {
                _failures.Add(name + ": expected " + expected.ToString("R", CultureInfo.InvariantCulture)
                    + ", got " + actual.ToString("R", CultureInfo.InvariantCulture));
            }
        }

        public void CloseColor(string name, Color actual, Color expected, float tolerance = 0.01f)
        {
            _checks++;
            if (Math.Abs(actual.r - expected.r) > tolerance
                || Math.Abs(actual.g - expected.g) > tolerance
                || Math.Abs(actual.b - expected.b) > tolerance
                || Math.Abs(actual.a - expected.a) > tolerance)
            {
                _failures.Add(name + ": expected rgba("
                    + expected.r.ToString("0.###", CultureInfo.InvariantCulture) + ","
                    + expected.g.ToString("0.###", CultureInfo.InvariantCulture) + ","
                    + expected.b.ToString("0.###", CultureInfo.InvariantCulture) + ","
                    + expected.a.ToString("0.###", CultureInfo.InvariantCulture) + "), got rgba("
                    + actual.r.ToString("0.###", CultureInfo.InvariantCulture) + ","
                    + actual.g.ToString("0.###", CultureInfo.InvariantCulture) + ","
                    + actual.b.ToString("0.###", CultureInfo.InvariantCulture) + ","
                    + actual.a.ToString("0.###", CultureInfo.InvariantCulture) + ")");
            }
        }

        public void EqualColor(string name, Color actual, string expectedHex)
        {
            _checks++;
            string got = AetherColor.ToHex(actual).ToLowerInvariant();
            string want = NormalizeHex(expectedHex);
            if (!string.Equals(got, want, StringComparison.Ordinal))
            {
                _failures.Add(name + ": expected " + want + ", got " + got);
            }
        }

        public void EqualColorAlpha(string name, Color actual, string expectedHex, float expectedAlpha, float tolerance = 0.01f)
        {
            EqualColor(name, actual, expectedHex);
            Close(name + ".alpha", actual.a, expectedAlpha, tolerance);
        }

        public void EqualRoleColor(string name, Color actual, AetherTheme theme, AetherColorRole role)
        {
            EqualColor(name, actual, AetherColor.ToHex(theme.Color(role)));
        }

        public void EqualRoleColorAlpha(string name, Color actual, AetherTheme theme, AetherColorRole role, float expectedAlpha)
        {
            EqualColorAlpha(name, actual, AetherColor.ToHex(theme.Color(role)), expectedAlpha);
        }

        public void EqualColorToColor(string name, Color actual, Color expected, float tolerance = 0.01f)
        {
            CloseColor(name, actual, expected, tolerance);
        }

        public void EqualFloat(string name, float actual, float expected, float tolerance = 0.001f)
        {
            _checks++;
            if (float.IsNaN(actual) || Math.Abs(actual - expected) > tolerance)
            {
                _failures.Add(name + ": expected " + expected.ToString("R", CultureInfo.InvariantCulture)
                    + ", got " + actual.ToString("R", CultureInfo.InvariantCulture));
            }
        }

        public static Color ColorOf(VisualElement element)
        {
            return element != null ? element.style.backgroundColor.value : Color.clear;
        }

        public static float LengthOf(StyleLength length)
        {
            return length.value.value;
        }

        public static float PercentOf(StyleLength length)
        {
            return length.value.value;
        }

        private static string NormalizeHex(string hex)
        {
            string want = (hex ?? "#000000").ToLowerInvariant();
            if (want.Length > 0 && want[0] != '#')
            {
                want = "#" + want;
            }
            return want;
        }
    }
}
