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
    /// <summary>Shared check collector for the overlay, layout and loading Editor runners.</summary>
    internal sealed class AetherTestHarness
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

        public List<string> Failures
        {
            get { return _failures; }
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

        public void EqualColor(string name, Color actual, string expectedHex)
        {
            _checks++;
            string got = AetherColor.ToHex(actual).ToLowerInvariant();
            string want = expectedHex.ToLowerInvariant();
            if (want.Length > 0 && want[0] != '#')
            {
                want = "#" + want;
            }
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

        public static float StyleLengthValue(StyleLength length)
        {
            return length.value.value;
        }

        public static float PercentValue(StyleLength length)
        {
            return length.value.value;
        }

        public static Color ColorOf(VisualElement element)
        {
            return element.style.backgroundColor.value;
        }

        public static void RunSuite(string title, Action<AetherTestHarness> body)
        {
            AetherTestHarness harness = new AetherTestHarness();
            try
            {
                body(harness);
            }
            catch (Exception ex)
            {
                Debug.LogError("FAIL: " + title + " exception: " + ex);
                Debug.LogError("FAILED (runner error, " + harness.CheckCount + " checks, "
                    + (harness.FailureCount + 1) + " failures)");
                EditorApplication.Exit(1);
                return;
            }
            if (harness.FailureCount > 0)
            {
                for (int i = 0; i < harness.Failures.Count; i++)
                {
                    Debug.LogError("FAIL: " + harness.Failures[i]);
                }
                Debug.LogError("FAILED (" + harness.FailureCount + " failures, " + harness.CheckCount + " checks)");
                EditorApplication.Exit(1);
                return;
            }
            Debug.Log("Aether UI · Unity " + AetherTokens.LibraryVersion + " " + title);
            Debug.Log("PASSED (" + harness.CheckCount + " checks)");
        }
    }
}
