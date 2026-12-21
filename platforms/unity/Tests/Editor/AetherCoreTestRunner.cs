// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Aether.UI.Tests
{
    /// <summary>
    /// Editor-only verification runner (no external Test Framework dependency).
    /// Invoke from Tuanjie/Unity batchmode:
    /// -executeMethod Aether.UI.Tests.AetherCoreTestRunner.Run
    /// Prints "PASSED (N checks)" on success or "FAILED ..." with details and exits non-zero.
    /// </summary>
    public static class AetherCoreTestRunner
    {
        public static void Run()
        {
            string tokensPath = ResolveTokensPath();
            var runner = new Runner();
            try
            {
                if (string.IsNullOrEmpty(tokensPath) || !File.Exists(tokensPath))
                {
                    throw new FileNotFoundException("foundations/tokens.json was not found for tests", tokensPath ?? "(null)");
                }
                string json = File.ReadAllText(tokensPath, Encoding.UTF8);
                Dictionary<string, object> root = MiniJson.AsObject(MiniJson.Parse(json));
                runner.RunAll(root);
            }
            catch (Exception ex)
            {
                Debug.LogError("FAIL: test runner exception: " + ex);
                Debug.LogError("FAILED (runner error, " + runner.CheckCount + " checks, " + runner.FailureCount + " failures)");
                EditorApplication.Exit(1);
                return;
            }

            if (runner.FailureCount > 0)
            {
                for (int i = 0; i < runner.Failures.Count; i++)
                {
                    Debug.LogError("FAIL: " + runner.Failures[i]);
                }
                Debug.LogError("FAILED (" + runner.FailureCount + " failures, " + runner.CheckCount + " checks)");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log("Aether UI · Unity " + AetherTokens.LibraryVersion + " core tests at " + tokensPath);
            Debug.Log("PASSED (" + runner.CheckCount + " checks)");
        }

        private static string ResolveTokensPath()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], "-aetherTokensPath", StringComparison.OrdinalIgnoreCase))
                {
                    return args[i + 1];
                }
            }
            string envPath = Environment.GetEnvironmentVariable("AETHER_TOKENS_PATH");
            if (!string.IsNullOrEmpty(envPath))
            {
                return envPath;
            }
            return Path.Combine(Application.dataPath, "AetherUITestData", "tokens.json");
        }

        private sealed class Runner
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

            private static readonly AetherThemeMode[] Modes =
            {
                AetherThemeMode.Light,
                AetherThemeMode.Dark,
            };

            private static readonly AetherSurfaceMode[] Surfaces =
            {
                AetherSurfaceMode.Solid,
                AetherSurfaceMode.Mica,
                AetherSurfaceMode.Frosted,
                AetherSurfaceMode.Ultra,
            };

            public void RunAll(Dictionary<string, object> root)
            {
                TestMetaAndDefaults(root);
                TestThemeColorsAndShadows(root);
                TestPalettes260(root);
                TestThemeBehavior();
                TestRadiusDensitySpacingTypography(root);
                TestSurfaceModeTokens(root);
                TestTransparencyAndMaterialTokens(root);
                TestSupportingTokens(root);
                TestSurfaceResolverMatrix();
                TestFallbacks();
                TestOverridesAndContainerMode();
                TestMotionAndEasing(root);
                TestColorUtilities();
            }

            // -----------------------------------------------------------------
            // Harness helpers
            // -----------------------------------------------------------------

            private void Check(string name, bool condition, string detail = null)
            {
                _checks++;
                if (!condition)
                {
                    _failures.Add(name + (string.IsNullOrEmpty(detail) ? "" : ": " + detail));
                }
            }

            private void EqualInt(string name, int actual, int expected)
            {
                _checks++;
                if (actual != expected)
                {
                    _failures.Add(name + ": expected " + expected.ToString(CultureInfo.InvariantCulture)
                        + ", got " + actual.ToString(CultureInfo.InvariantCulture));
                }
            }

            private void EqualBool(string name, bool actual, bool expected)
            {
                _checks++;
                if (actual != expected)
                {
                    _failures.Add(name + ": expected " + expected + ", got " + actual);
                }
            }

            private void EqualString(string name, string actual, string expected)
            {
                _checks++;
                if (!string.Equals(actual, expected, StringComparison.Ordinal))
                {
                    _failures.Add(name + ": expected '" + expected + "', got '" + (actual ?? "(null)") + "'");
                }
            }

            private void Close(string name, double actual, double expected, double tolerance = 1e-6)
            {
                _checks++;
                if (double.IsNaN(actual) || Math.Abs(actual - expected) > tolerance)
                {
                    _failures.Add(name + ": expected " + expected.ToString("R", CultureInfo.InvariantCulture)
                        + ", got " + actual.ToString("R", CultureInfo.InvariantCulture));
                }
            }

            private void EqualHex(string name, string actualHex, string expectedHex)
            {
                _checks++;
                string want = NormalizeHex(expectedHex);
                string got = NormalizeHex(actualHex);
                if (want == null || got == null || got != want)
                {
                    _failures.Add(name + ": expected " + (want ?? "(invalid " + expectedHex + ")")
                        + ", got " + (got ?? ("(invalid " + (actualHex ?? "null") + ")")));
                }
            }

            private void EqualColor(string name, Color actual, string expectedHex)
            {
                EqualHex(name, AetherColor.ToHex(actual), expectedHex);
                _checks++;
                Color32 expected = AetherColor.ToColor32(AetherColor.FromHex(expectedHex));
                Color32 got = AetherColor.ToColor32(actual);
                if (got.r != expected.r || got.g != expected.g || got.b != expected.b || got.a != 255)
                {
                    _failures.Add(name + ".color32: expected rgba(" + expected.r + "," + expected.g + "," + expected.b + ",255)"
                        + ", got rgba(" + got.r + "," + got.g + "," + got.b + "," + got.a + ")");
                }
            }

            private static string NormalizeHex(string hex)
            {
                if (string.IsNullOrEmpty(hex))
                {
                    return null;
                }
                string s = hex.Trim().ToLowerInvariant();
                if (!s.StartsWith("#", StringComparison.Ordinal))
                {
                    s = "#" + s;
                }
                if (s.Length != 7)
                {
                    return null;
                }
                for (int i = 1; i < s.Length; i++)
                {
                    char c = s[i];
                    bool hexDigit = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f');
                    if (!hexDigit)
                    {
                        return null;
                    }
                }
                return s;
            }

            private static object Get(object node, params string[] keys)
            {
                object current = node;
                for (int i = 0; i < keys.Length; i++)
                {
                    Dictionary<string, object> dict = current as Dictionary<string, object>;
                    object next;
                    if (dict == null || !dict.TryGetValue(keys[i], out next))
                    {
                        throw new KeyNotFoundException("Missing JSON key '" + keys[i] + "' at path " + string.Join(".", keys));
                    }
                    current = next;
                }
                return current;
            }

            private static Dictionary<string, object> Obj(object node, params string[] keys)
            {
                return MiniJson.AsObject(Get(node, keys));
            }

            private static List<object> Arr(object node, params string[] keys)
            {
                return MiniJson.AsArray(Get(node, keys));
            }

            private static string Str(object node, params string[] keys)
            {
                return MiniJson.AsString(Get(node, keys));
            }

            private static double Num(object node, params string[] keys)
            {
                return MiniJson.AsDouble(Get(node, keys));
            }

            private static int Int(object node, params string[] keys)
            {
                return MiniJson.AsInt(Get(node, keys));
            }

            private static bool Bool(object node, params string[] keys)
            {
                return MiniJson.AsBool(Get(node, keys));
            }

            private void CheckCurve(string name, float[] curve, List<object> raw)
            {
                EqualInt(name + ".count", curve.Length, raw.Count);
                for (int i = 0; i < raw.Count && i < curve.Length; i++)
                {
                    Close(name + "[" + i + "]", curve[i], MiniJson.AsDouble(raw[i]));
                }
            }

            private void CheckShadows(string name, List<object> raw, AetherShadow[] specs)
            {
                EqualInt(name + ".count", specs.Length, raw.Count);
                for (int i = 0; i < raw.Count && i < specs.Length; i++)
                {
                    Dictionary<string, object> item = MiniJson.AsObject(raw[i]);
                    AetherShadow spec = specs[i];
                    Close(name + "[" + i + "].x", spec.X, MiniJson.AsDouble(Get(item, "x")));
                    Close(name + "[" + i + "].y", spec.Y, MiniJson.AsDouble(Get(item, "y")));
                    Close(name + "[" + i + "].blur", spec.Blur, MiniJson.AsDouble(Get(item, "blur")));
                    Close(name + "[" + i + "].spread", spec.Spread, MiniJson.AsDouble(Get(item, "spread")));
                    Close(name + "[" + i + "].opacity", spec.Opacity, MiniJson.AsDouble(Get(item, "opacity")));
                    EqualColor(name + "[" + i + "].color", spec.Color, Str(item, "color"));
                }
            }

            // -----------------------------------------------------------------
            // Token alignment tests
            // -----------------------------------------------------------------

            private void TestMetaAndDefaults(Dictionary<string, object> root)
            {
                EqualString("tokens.name", Str(root, "name"), AetherTokens.DesignLanguageName);
                EqualString("tokens.version", Str(root, "version"), AetherTokens.DesignLanguageVersion);
                EqualString("tokens.designLanguageName.constant", AetherTokens.DesignLanguageName, "Aether Mist");
                EqualString("tokens.designLanguageVersion.constant", AetherTokens.DesignLanguageVersion, "0.1.0");
                EqualString("library.version", AetherTokens.LibraryVersion, "0.1.0");
                EqualString("library.languageTag", AetherTokens.DesignLanguageTag, "language/v0.1.0");
                EqualString("tokens.source", AetherTokens.TokensSource, "foundations/tokens.json");
                EqualString("units.length", Str(root, "units", "length"), "logical");
                EqualString("units.time", Str(root, "units", "time"), "ms");
                EqualString("units.color", Str(root, "units", "color"), "sRGB");
                EqualString("units.opacity", Str(root, "units", "opacity"), "0..1");

                Dictionary<string, object> defaults = Obj(root, "defaults");
                EqualString("defaults.theme", AetherThemeModes.Key(AetherTokens.DefaultTheme), Str(defaults, "theme"));
                EqualString("defaults.palette", AetherPaletteNames.Key(AetherTokens.DefaultPalette), Str(defaults, "palette"));
                EqualString("defaults.density", AetherDensities.Key(AetherTokens.DefaultDensity), Str(defaults, "density"));
                EqualString("defaults.surface", AetherSurfaceModes.Key(AetherTokens.DefaultSurface), Str(defaults, "surface"));
                EqualString("defaults.transparency", AetherTransparencyLevels.Key(AetherTokens.DefaultTransparency), Str(defaults, "transparency"));
                EqualString("defaults.material", AetherTokens.DefaultMaterial, Str(defaults, "material"));
                EqualString("defaults.radius", AetherRadiusModes.Key(AetherTokens.DefaultRadiusMode), Str(defaults, "radius"));
                EqualString("defaults.container", AetherContainerModes.Key(AetherTokens.DefaultContainerMode), "off");

                EqualInt("enum.themeMode.fromKey.light", (int)AetherThemeModes.FromKey(Str(defaults, "theme")), (int)AetherThemeMode.Light);
                EqualInt("enum.palette.fromKey.default", (int)AetherPaletteNames.FromKey(Str(defaults, "palette")), (int)AetherPaletteName.Default);
                EqualInt("enum.density.fromKey.comfortable", (int)AetherDensities.FromKey(Str(defaults, "density")), (int)AetherDensity.Comfortable);
                EqualInt("enum.surface.fromKey.frosted", (int)AetherSurfaceModes.FromKey(Str(defaults, "surface")), (int)AetherSurfaceMode.Frosted);
                EqualInt("enum.transparency.fromKey.mica", (int)AetherTransparencyLevels.FromKey(Str(defaults, "transparency")), (int)AetherTransparencyLevel.Mica);
                EqualInt("enum.radius.fromKey.default", (int)AetherRadiusModes.FromKey(Str(defaults, "radius")), (int)AetherRadiusMode.Default);

                AetherTheme theme = AetherTheme.Defaults();
                EqualInt("defaultTheme.mode", (int)theme.Mode, (int)AetherThemeMode.Light);
                EqualInt("defaultTheme.palette", (int)theme.PaletteName, (int)AetherPaletteName.Default);
                EqualInt("defaultTheme.density", (int)theme.Density, (int)AetherDensity.Comfortable);
                EqualInt("defaultTheme.radius", (int)theme.RadiusMode, (int)AetherRadiusMode.Default);
                EqualInt("defaultTheme.surface", (int)theme.SurfaceMode, (int)AetherSurfaceMode.Frosted);
                EqualInt("defaultTheme.transparency", (int)theme.TransparencyLevel, (int)AetherTransparencyLevel.Mica);
                EqualInt("defaultTheme.container", (int)theme.ContainerMode, (int)AetherContainerMode.Off);
                EqualBool("defaultTheme.reducedTransparency", theme.ReducedTransparency, false);
                EqualBool("defaultTheme.highContrast", theme.HighContrast, false);
                EqualBool("defaultTheme.reducedMotion", theme.ReducedMotion, false);
                EqualBool("defaultTheme.backdropBlurAvailable", theme.BackdropBlurAvailable, false);
                EqualString("defaultTheme.materialKey", AetherSurfaceModes.Key(theme.SurfaceMode), Str(defaults, "material"));
                EqualInt("lightTheme.mode", (int)AetherTheme.Light().Mode, (int)AetherThemeMode.Light);
                EqualInt("darkTheme.mode", (int)AetherTheme.Dark().Mode, (int)AetherThemeMode.Dark);
            }

            private void TestThemeColorsAndShadows(Dictionary<string, object> root)
            {
                foreach (AetherThemeMode mode in Modes)
                {
                    string mk = AetherThemeModes.Key(mode);
                    Dictionary<string, object> colors = Obj(root, "themes", mk, "color");
                    int roleCount = 0;
                    foreach (KeyValuePair<string, object> pair in colors)
                    {
                        AetherColorRole role;
                        Check("themes." + mk + ".color." + pair.Key + ".knownRole", AetherColorRoles.TryFromKey(pair.Key, out role));
                        EqualHex("themes." + mk + ".color." + pair.Key, AetherTokens.ThemeColorHex(mode, role), MiniJson.AsString(pair.Value));
                        EqualColor("themes." + mk + ".color." + pair.Key + ".color", AetherTokens.ThemeColor(mode, role), MiniJson.AsString(pair.Value));
                        roleCount++;
                    }
                    EqualInt("themes." + mk + ".color.roleCount", roleCount, 25);

                    Dictionary<string, object> highlight = Obj(root, "themes", mk, "highlight");
                    EqualColor("themes." + mk + ".highlight.color", AetherTokens.HighlightColor(mode), Str(highlight, "color"));
                    Close("themes." + mk + ".highlight.opacity", AetherTokens.HighlightOpacity(mode), Num(highlight, "opacity"));

                    Dictionary<string, object> fill = Obj(root, "themes", mk, "fillOpacity");
                    foreach (string materialKey in new[] { "solid", "soft", "frosted", "glass" })
                    {
                        Close("themes." + mk + ".fillOpacity." + materialKey,
                            AetherTokens.ThemeFillOpacity(mode, materialKey), Num(fill, materialKey));
                    }

                    CheckShadows("themes." + mk + ".shadow", Arr(root, "themes", mk, "shadow"), AetherTokens.Shadows(mode));
                    CheckShadows("themes." + mk + ".shadowFloat", Arr(root, "themes", mk, "shadowFloat"), AetherTokens.ShadowsFloat(mode));

                    Dictionary<string, object> directional = Obj(root, "shadowDirectional", mk);
                    AetherShadow spec = AetherTokens.ShadowDirectional(mode);
                    Close("shadowDirectional." + mk + ".x", spec.X, Num(directional, "x"));
                    Close("shadowDirectional." + mk + ".y", spec.Y, Num(directional, "y"));
                    Close("shadowDirectional." + mk + ".blur", spec.Blur, Num(directional, "blur"));
                    Close("shadowDirectional." + mk + ".spread", spec.Spread, Num(directional, "spread"));
                    Close("shadowDirectional." + mk + ".opacity", spec.Opacity, Num(directional, "opacity"));
                    EqualColor("shadowDirectional." + mk + ".color", spec.Color, Str(directional, "color"));
                }

                // Representative light/dark semantic colours.
                EqualString("theme.light.bg", AetherTokens.ThemeColorHex(AetherThemeMode.Light, AetherColorRole.Bg), "#f8fbfd");
                EqualString("theme.light.surface", AetherTokens.ThemeColorHex(AetherThemeMode.Light, AetherColorRole.Surface), "#ffffff");
                EqualString("theme.light.text", AetherTokens.ThemeColorHex(AetherThemeMode.Light, AetherColorRole.Text), "#202b3b");
                EqualString("theme.light.primary", AetherTokens.ThemeColorHex(AetherThemeMode.Light, AetherColorRole.Primary), "#20577f");
                EqualString("theme.light.danger", AetherTokens.ThemeColorHex(AetherThemeMode.Light, AetherColorRole.Danger), "#891939");
                EqualString("theme.dark.bg", AetherTokens.ThemeColorHex(AetherThemeMode.Dark, AetherColorRole.Bg), "#0d1219");
                EqualString("theme.dark.surface", AetherTokens.ThemeColorHex(AetherThemeMode.Dark, AetherColorRole.Surface), "#151d27");
                EqualString("theme.dark.text", AetherTokens.ThemeColorHex(AetherThemeMode.Dark, AetherColorRole.Text), "#edf3f8");
                EqualString("theme.dark.primary", AetherTokens.ThemeColorHex(AetherThemeMode.Dark, AetherColorRole.Primary), "#b3daff");
                EqualString("theme.dark.danger", AetherTokens.ThemeColorHex(AetherThemeMode.Dark, AetherColorRole.Danger), "#ffa9b7");
                EqualString("theme.light.onPrimary", AetherTokens.ThemeColorHex(AetherThemeMode.Light, AetherColorRole.OnPrimary), "#ffffff");
                EqualString("theme.dark.onPrimary", AetherTokens.ThemeColorHex(AetherThemeMode.Dark, AetherColorRole.OnPrimary), "#091b2a");
            }

            private void TestPalettes260(Dictionary<string, object> root)
            {
                Dictionary<string, object> paletteApi = Obj(root, "paletteApi");
                List<object> apiValues = Arr(paletteApi, "values");
                EqualInt("paletteApi.values.count", apiValues.Count, 5);
                for (int i = 0; i < apiValues.Count; i++)
                {
                    EqualString("paletteApi.values[" + i + "]", AetherPaletteNames.Keys[i], MiniJson.AsString(apiValues[i]));
                }
                EqualString("paletteApi.default", Str(paletteApi, "default"), "default");
                EqualString("paletteApi.unknownValue", Str(paletteApi, "unknownValue"), "default");
                EqualBool("paletteApi.themePaletteIndependent", Bool(paletteApi, "themePaletteIndependent"), true);
                List<object> apiThemes = Arr(paletteApi, "themes");
                EqualInt("paletteApi.themes.count", apiThemes.Count, 2);
                EqualString("paletteApi.themes[0]", MiniJson.AsString(apiThemes[0]), "light");
                EqualString("paletteApi.themes[1]", MiniJson.AsString(apiThemes[1]), "dark");
                List<object> dataTokens = Arr(paletteApi, "dataColorTokens");
                EqualInt("paletteApi.dataColorTokens.count", dataTokens.Count, 4);

                EqualInt("palette.count", AetherPalette.PaletteCount, 5);
                EqualInt("palette.themeCount", AetherPalette.ThemeCount, 2);
                EqualInt("palette.roleCount", AetherPalette.RoleCount, 26);
                EqualInt("palette.totalColorCount", AetherPalette.TotalColorCount, 260);
                EqualInt("palette.allNames.count", AetherPaletteNames.All.Length, 5);
                EqualInt("colorRole.count", AetherColorRoles.Count, 26);

                int total = 0;
                foreach (AetherPaletteName name in AetherPaletteNames.All)
                {
                    string pk = AetherPaletteNames.Key(name);
                    EqualString("palettes." + pk + ".label", AetherPaletteNames.Label(name), Str(root, "palettes", pk, "label"));
                    foreach (AetherThemeMode mode in Modes)
                    {
                        string mk = AetherThemeModes.Key(mode);
                        Dictionary<string, object> values = Obj(root, "palettes", pk, mk);
                        EqualInt("palettes." + pk + "." + mk + ".roleCount", values.Count, 26);
                        AetherPalette bound = AetherPalette.For(name, mode);
                        foreach (AetherColorRole role in Enum.GetValues(typeof(AetherColorRole)))
                        {
                            string rk = AetherColorRoles.Key(role);
                            object raw;
                            Check("palettes." + pk + "." + mk + ".has." + rk, values.TryGetValue(rk, out raw));
                            string expectedHex = raw as string;
                            string actualHex = AetherPalette.ResolveHex(name, mode, role);
                            EqualHex("palettes." + pk + "." + mk + "." + rk, actualHex, expectedHex);
                            EqualColor("palettes." + pk + "." + mk + "." + rk + ".color", AetherPalette.Resolve(name, mode, role), expectedHex);
                            EqualHex("palettes." + pk + "." + mk + "." + rk + ".bound", bound.GetHex(role), expectedHex);
                            EqualColor("palettes." + pk + "." + mk + "." + rk + ".boundColor", bound.GetColor(role), expectedHex);
                            total++;
                        }
                    }
                }
                EqualInt("palettes.totalChecked", total, 260);

                // Representative paired colours across all five palettes.
                EqualString("palette.default.light.primary", AetherPalette.ResolveHex(AetherPaletteName.Default, AetherThemeMode.Light, AetherColorRole.Primary), "#20577f");
                EqualString("palette.default.dark.bg", AetherPalette.ResolveHex(AetherPaletteName.Default, AetherThemeMode.Dark, AetherColorRole.Bg), "#0d1219");
                EqualString("palette.ice.light.primary", AetherPalette.ResolveHex(AetherPaletteName.Ice, AetherThemeMode.Light, AetherColorRole.Primary), "#145970");
                EqualString("palette.ice.dark.primary", AetherPalette.ResolveHex(AetherPaletteName.Ice, AetherThemeMode.Dark, AetherColorRole.Primary), "#a4e0f6");
                EqualString("palette.blush.light.primary", AetherPalette.ResolveHex(AetherPaletteName.Blush, AetherThemeMode.Light, AetherColorRole.Primary), "#843859");
                EqualString("palette.blush.dark.bg", AetherPalette.ResolveHex(AetherPaletteName.Blush, AetherThemeMode.Dark, AetherColorRole.Bg), "#151116");
                EqualString("palette.twilight.light.primary", AetherPalette.ResolveHex(AetherPaletteName.Twilight, AetherThemeMode.Light, AetherColorRole.Primary), "#2b5080");
                EqualString("palette.twilight.dark.accent", AetherPalette.ResolveHex(AetherPaletteName.Twilight, AetherThemeMode.Dark, AetherColorRole.Accent), "#ffcbc7");
                EqualString("palette.midnight.light.bg", AetherPalette.ResolveHex(AetherPaletteName.Midnight, AetherThemeMode.Light, AetherColorRole.Bg), "#f7f9fc");
                EqualString("palette.midnight.dark.surface", AetherPalette.ResolveHex(AetherPaletteName.Midnight, AetherThemeMode.Dark, AetherColorRole.Surface), "#121820");
                EqualString("palette.ice.dark.dataBlue", AetherPalette.ResolveHex(AetherPaletteName.Ice, AetherThemeMode.Dark, AetherColorRole.DataBlue), "#a6e3f4");
                EqualString("palette.default.light.actionTint", AetherPalette.ResolveHex(AetherPaletteName.Default, AetherThemeMode.Light, AetherColorRole.ActionTint), "#042a53");

                EqualInt("paletteName.fromKey.unknown", (int)AetherPaletteNames.FromKey("unknown-palette"), (int)AetherPaletteName.Default);
                EqualInt("paletteName.fromKey.iceUpper", (int)AetherPaletteNames.FromKey("ICE"), (int)AetherPaletteName.Ice);
                EqualInt("paletteName.fromKey.empty", (int)AetherPaletteNames.FromKey(""), (int)AetherPaletteName.Default);
                EqualInt("paletteName.fromKey.null", (int)AetherPaletteNames.FromKey(null), (int)AetherPaletteName.Default);
                EqualInt("paletteName.fromKey.midnight", (int)AetherPaletteNames.FromKey("midnight"), (int)AetherPaletteName.Midnight);
                EqualString("paletteName.key.ice", AetherPaletteName.Ice.Key(), "ice");
                EqualString("paletteName.label.blush", AetherPaletteName.Blush.Label(), "粉紫雾");
                EqualInt("themeMode.fromKey.DARK", (int)AetherThemeModes.FromKey("DARK"), (int)AetherThemeMode.Dark);
                EqualInt("themeMode.fromKey.bogus", (int)AetherThemeModes.FromKey("bogus"), (int)AetherThemeMode.Light);
                EqualString("themeMode.key.light", AetherThemeMode.Light.Key(), "light");
                EqualString("themeMode.key.dark", AetherThemeMode.Dark.Key(), "dark");

                AetherPalette palette = AetherPalette.For(AetherPaletteName.Ice, AetherThemeMode.Dark);
                EqualInt("palette.equals", palette.Equals(AetherPalette.For(AetherPaletteName.Ice, AetherThemeMode.Dark)) ? 1 : 0, 1);
                EqualInt("palette.notEqualsMode", palette.Equals(AetherPalette.For(AetherPaletteName.Ice, AetherThemeMode.Light)) ? 1 : 0, 0);
                EqualString("palette.withMode.primary", palette.WithMode(AetherThemeMode.Light).GetHex(AetherColorRole.Primary), "#145970");
                EqualString("palette.withName.primary", palette.WithName(AetherPaletteName.Midnight).GetHex(AetherColorRole.Primary), "#ffbcd5");
                EqualString("palette.default.toString", AetherPalette.Default.ToString(), "default/light");
            }

            private void TestThemeBehavior()
            {
                AetherTheme light = AetherTheme.Light();
                AetherTheme dark = AetherTheme.Dark();
                EqualString("theme.light.primary", light.ColorHex(AetherColorRole.Primary), "#20577f");
                EqualString("theme.light.text", light.ColorHex(AetherColorRole.Text), "#202b3b");
                EqualString("theme.light.bg", light.ColorHex(AetherColorRole.Bg), "#f8fbfd");
                EqualString("theme.dark.primary", dark.ColorHex(AetherColorRole.Primary), "#b3daff");
                EqualString("theme.dark.text", dark.ColorHex(AetherColorRole.Text), "#edf3f8");
                EqualString("theme.dark.bg", dark.ColorHex(AetherColorRole.Bg), "#0d1219");
                EqualColor("theme.color.primary", light.Color(AetherColorRole.Primary), "#20577f");
                EqualHex("theme.palette.color", light.Palette.GetHex(AetherColorRole.Surface), "#ffffff");

                // Theme mode and palette are independent axes.
                AetherTheme darkIce = light.WithMode(AetherThemeMode.Dark).WithPalette(AetherPaletteName.Ice);
                EqualInt("theme.independent.mode", (int)darkIce.Mode, (int)AetherThemeMode.Dark);
                EqualInt("theme.independent.palette", (int)darkIce.PaletteName, (int)AetherPaletteName.Ice);
                EqualString("theme.darkIce.primary", darkIce.ColorHex(AetherColorRole.Primary), "#a4e0f6");
                AetherTheme lightIce = darkIce.WithMode(AetherThemeMode.Light);
                EqualInt("theme.independent.paletteStays", (int)lightIce.PaletteName, (int)AetherPaletteName.Ice);
                EqualString("theme.lightIce.primary", lightIce.ColorHex(AetherColorRole.Primary), "#145970");
                AetherTheme darkDefault = darkIce.WithPalette(AetherPaletteName.Default);
                EqualInt("theme.independent.modeStays", (int)darkDefault.Mode, (int)AetherThemeMode.Dark);
                EqualString("theme.darkDefault.primary", darkDefault.ColorHex(AetherColorRole.Primary), "#b3daff");
                EqualInt("theme.original.lightUnchanged", (int)light.Mode, (int)AetherThemeMode.Light);
                EqualInt("theme.original.paletteUnchanged", (int)light.PaletteName, (int)AetherPaletteName.Default);

                // Local colour overrides: component override > theme local override > palette.
                AetherTheme overridden = light.WithColorOverride(AetherColorRole.Primary, "#123456");
                EqualString("theme.colorOverride.primary", overridden.ColorHex(AetherColorRole.Primary), "#123456");
                EqualString("theme.colorOverride.accentUntouched", overridden.ColorHex(AetherColorRole.Accent), "#77324e");
                EqualString("theme.colorOverride.original", light.ColorHex(AetherColorRole.Primary), "#20577f");
                AetherOverrides local = new AetherOverrides().WithColor(AetherColorRole.Primary, "#abcdef");
                EqualString("theme.localWinsThemeOverride", overridden.ColorHex(AetherColorRole.Primary, local), "#abcdef");
                EqualString("theme.localWinsPalette", light.ColorHex(AetherColorRole.Primary, local), "#abcdef");
                EqualColor("theme.localColorValue", overridden.Color(AetherColorRole.Primary, local), "#abcdef");
                AetherTheme cleared = overridden.WithoutColorOverride(AetherColorRole.Primary);
                EqualString("theme.colorOverrideCleared", cleared.ColorHex(AetherColorRole.Primary), "#20577f");

                // Each axis is independent through fluent With helpers.
                AetherTheme changed = light
                    .WithDensity(AetherDensity.Spacious)
                    .WithRadiusMode(AetherRadiusMode.Subtle)
                    .WithSurfaceMode(AetherSurfaceMode.Ultra)
                    .WithTransparencyLevel(AetherTransparencyLevel.Frosted)
                    .WithContainerMode(AetherContainerMode.On)
                    .WithReducedTransparency(true)
                    .WithHighContrast(true)
                    .WithReducedMotion(true)
                    .WithBackdropBlurAvailable(true);
                EqualInt("theme.changed.density", (int)changed.Density, (int)AetherDensity.Spacious);
                EqualInt("theme.changed.radius", (int)changed.RadiusMode, (int)AetherRadiusMode.Subtle);
                EqualInt("theme.changed.surface", (int)changed.SurfaceMode, (int)AetherSurfaceMode.Ultra);
                EqualInt("theme.changed.transparency", (int)changed.TransparencyLevel, (int)AetherTransparencyLevel.Frosted);
                EqualInt("theme.changed.container", (int)changed.ContainerMode, (int)AetherContainerMode.On);
                EqualBool("theme.changed.reducedTransparency", changed.ReducedTransparency, true);
                EqualBool("theme.changed.highContrast", changed.HighContrast, true);
                EqualBool("theme.changed.reducedMotion", changed.ReducedMotion, true);
                EqualBool("theme.changed.blurAvailable", changed.BackdropBlurAvailable, true);
                EqualInt("theme.changed.modeUnchanged", (int)changed.Mode, (int)AetherThemeMode.Light);
                EqualInt("theme.changed.paletteUnchanged", (int)changed.PaletteName, (int)AetherPaletteName.Default);
                EqualInt("theme.original.densityUnchanged", (int)light.Density, (int)AetherDensity.Comfortable);
                EqualInt("theme.original.radiusUnchanged", (int)light.RadiusMode, (int)AetherRadiusMode.Default);
                EqualInt("theme.original.surfaceUnchanged", (int)light.SurfaceMode, (int)AetherSurfaceMode.Frosted);
                EqualInt("theme.original.transparencyUnchanged", (int)light.TransparencyLevel, (int)AetherTransparencyLevel.Mica);
                EqualInt("theme.original.containerUnchanged", (int)light.ContainerMode, (int)AetherContainerMode.Off);
                EqualBool("theme.original.reducedTransparencyUnchanged", light.ReducedTransparency, false);
                EqualString("theme.withSurfaceOverride.null", light.WithSurfaceOverride(null).ColorHex(AetherColorRole.Primary), light.ColorHex(AetherColorRole.Primary));
                EqualInt("theme.withSurfaceOverride.value", (int)light.WithSurfaceOverride(AetherSurfaceMode.Solid).SurfaceMode, (int)AetherSurfaceMode.Solid);
                EqualInt("theme.withTransparencyOverride.value", (int)light.WithTransparencyOverride(AetherTransparencyLevel.Ultra).TransparencyLevel, (int)AetherTransparencyLevel.Ultra);
                EqualInt("theme.withRadiusOverride.value", (int)light.WithRadiusOverride(AetherRadiusMode.None).RadiusMode, (int)AetherRadiusMode.None);
                EqualInt("theme.withContainerOverride.value", (int)light.WithContainerOverride(AetherContainerMode.On).ContainerMode, (int)AetherContainerMode.On);
                EqualString("theme.withPaletteName", light.WithPaletteName(AetherPaletteName.Twilight).ColorHex(AetherColorRole.Primary), "#2b5080");
                EqualString("theme.withThemeMode.alias", light.WithThemeMode(AetherThemeMode.Dark).ColorHex(AetherColorRole.Primary), "#b3daff");
                EqualString("theme.withTransparency.alias", light.WithTransparency(AetherTransparencyLevel.Ultra).TransparencyLevel.Key(), "ultra");
            }

            private void TestRadiusDensitySpacingTypography(Dictionary<string, object> root)
            {
                Dictionary<string, object> radius = Obj(root, "radius");
                EqualInt("radius.sm", AetherTokens.RadiusSm, Int(radius, "sm"));
                EqualInt("radius.md", AetherTokens.RadiusMd, Int(radius, "md"));
                EqualInt("radius.lg", AetherTokens.RadiusLg, Int(radius, "lg"));
                EqualInt("radius.xl", AetherTokens.RadiusXl, Int(radius, "xl"));
                EqualInt("radius.constant.sm", AetherTokens.RadiusSm, 8);
                EqualInt("radius.constant.md", AetherTokens.RadiusMd, 12);
                EqualInt("radius.constant.lg", AetherTokens.RadiusLg, 16);
                EqualInt("radius.constant.xl", AetherTokens.RadiusXl, 24);

                Dictionary<string, object> radiusModes = Obj(root, "radiusModes");
                EqualString("radiusModes.default", Str(radiusModes, "default"), "component");
                Dictionary<string, object> subtle = Obj(radiusModes, "subtle");
                EqualInt("radiusModes.subtle.panel", AetherTokens.RadiusSubtlePanel, Int(subtle, "panel"));
                EqualInt("radiusModes.subtle.control", AetherTokens.RadiusSubtleControl, Int(subtle, "control"));
                EqualInt("radiusModes.subtle.micro", AetherTokens.RadiusSubtleMicro, Int(subtle, "micro"));
                EqualInt("radiusModes.none", AetherTokens.RadiusNone, Int(radiusModes, "none"));

                int[,] expected =
                {
                    { 24, 12, 8 },
                    { 10, 6, 3 },
                    { 0, 0, 0 },
                };
                AetherRadiusMode[] radiusModesList =
                {
                    AetherRadiusMode.Default,
                    AetherRadiusMode.Subtle,
                    AetherRadiusMode.None,
                };
                AetherRadiusShape[] shapes =
                {
                    AetherRadiusShape.Panel,
                    AetherRadiusShape.Control,
                    AetherRadiusShape.Micro,
                };
                for (int m = 0; m < radiusModesList.Length; m++)
                {
                    for (int s = 0; s < shapes.Length; s++)
                    {
                        int want = expected[m, s];
                        EqualInt("radius." + AetherRadiusModes.Key(radiusModesList[m]) + "." + AetherRadiusModes.ShapeKey(shapes[s]),
                            AetherRadius.Resolve(radiusModesList[m], shapes[s]), want);
                        EqualInt("radius.ext." + AetherRadiusModes.Key(radiusModesList[m]) + "." + AetherRadiusModes.ShapeKey(shapes[s]),
                            radiusModesList[m].Radius(shapes[s]), want);
                    }
                }
                EqualString("radiusMode.key.default", AetherRadiusMode.Default.Key(), "default");
                EqualString("radiusMode.key.subtle", AetherRadiusMode.Subtle.Key(), "subtle");
                EqualString("radiusMode.key.none", AetherRadiusMode.None.Key(), "none");
                EqualInt("radiusMode.fromKey.subtle", (int)AetherRadiusModes.FromKey("subtle"), (int)AetherRadiusMode.Subtle);
                EqualInt("radiusMode.fromKey.none", (int)AetherRadiusModes.FromKey("none"), (int)AetherRadiusMode.None);
                EqualInt("radiusMode.fromKey.default", (int)AetherRadiusModes.FromKey("default"), (int)AetherRadiusMode.Default);
                EqualInt("radiusMode.fromKey.bogus", (int)AetherRadiusModes.FromKey("bogus"), (int)AetherRadiusMode.Default);
                EqualInt("radiusShape.fromKey.control", (int)AetherRadiusModes.ShapeFromKey("control"), (int)AetherRadiusShape.Control);
                EqualInt("radiusShape.fromKey.micro", (int)AetherRadiusModes.ShapeFromKey("micro"), (int)AetherRadiusShape.Micro);
                EqualInt("radiusShape.fromKey.panel", (int)AetherRadiusModes.ShapeFromKey("panel"), (int)AetherRadiusShape.Panel);
                EqualString("radiusShape.key.panel", AetherRadiusShape.Panel.Key(), "panel");
                EqualString("radiusShape.key.control", AetherRadiusShape.Control.Key(), "control");
                EqualString("radiusShape.key.micro", AetherRadiusShape.Micro.Key(), "micro");

                AetherTheme baseTheme = AetherTheme.Defaults();
                EqualInt("radius.theme.default.panel", baseTheme.ResolveRadius(AetherRadiusShape.Panel), 24);
                EqualInt("radius.theme.default.control", baseTheme.ResolveRadius(AetherRadiusShape.Control), 12);
                EqualInt("radius.theme.default.micro", baseTheme.ResolveRadius(AetherRadiusShape.Micro), 8);
                EqualInt("radius.theme.localOverride.panel", baseTheme.ResolveRadius(AetherRadiusShape.Panel, AetherRadiusMode.Subtle), 10);
                EqualInt("radius.theme.localOverride.control", baseTheme.ResolveRadius(AetherRadiusShape.Control, AetherRadiusMode.None), 0);
                EqualInt("radius.theme.subtle", (int)baseTheme.WithRadiusMode(AetherRadiusMode.Subtle).ResolveRadius(AetherRadiusShape.Micro), 3);
                AetherOverrides radiusOverrides = new AetherOverrides().WithRadiusMode(AetherRadiusMode.Subtle);
                EqualInt("radius.overrides.panel", baseTheme.ResolveRadiusWithOverrides(AetherRadiusShape.Panel, radiusOverrides), 10);
                EqualInt("radius.overrides.control", baseTheme.ResolveRadiusWithOverrides(AetherRadiusShape.Control, radiusOverrides), 6);
                EqualInt("radius.overrides.micro", baseTheme.ResolveRadiusWithOverrides(AetherRadiusShape.Micro, radiusOverrides), 3);
                EqualInt("radius.overrides.nullFallsBack", (int)AetherRadius.ResolveWithOverrides(baseTheme.WithRadiusMode(AetherRadiusMode.None), AetherRadiusShape.Panel, new AetherOverrides()), 0);

                List<object> spacing = Arr(root, "spacing");
                EqualInt("spacing.count", AetherTokens.Spacing.Length, spacing.Count);
                for (int i = 0; i < spacing.Count && i < AetherTokens.Spacing.Length; i++)
                {
                    EqualInt("spacing[" + i + "]", AetherTokens.Spacing[i], MiniJson.AsInt(spacing[i]));
                }
                EqualInt("spacing.values.0", AetherTokens.Spacing[0], 4);
                EqualInt("spacing.values.6", AetherTokens.Spacing[6], 48);

                Dictionary<string, object> density = Obj(root, "density");
                AetherDensity[] densities = { AetherDensity.Compact, AetherDensity.Comfortable, AetherDensity.Spacious };
                foreach (AetherDensity entry in densities)
                {
                    string dk = AetherDensities.Key(entry);
                    AetherDensityInfo info = AetherTokens.DensityInfo(entry);
                    EqualString("density." + dk + ".key", info.Key, dk);
                    EqualInt("density." + dk + ".controlHeight", info.ControlHeight, Int(density, dk, "controlHeight"));
                    EqualInt("density." + dk + ".cardPadding", info.CardPadding, Int(density, dk, "cardPadding"));
                    EqualInt("density.ext." + dk + ".controlHeight", entry.Info().ControlHeight, info.ControlHeight);
                }
                EqualInt("density.fromKey.compact", (int)AetherDensities.FromKey("compact"), (int)AetherDensity.Compact);
                EqualInt("density.fromKey.spacious", (int)AetherDensities.FromKey("spacious"), (int)AetherDensity.Spacious);
                EqualInt("density.fromKey.unknown", (int)AetherDensities.FromKey("unknown"), (int)AetherDensity.Comfortable);
                EqualInt("density.fromKey.comfortable", (int)AetherDensities.FromKey("comfortable"), (int)AetherDensity.Comfortable);
                EqualString("density.key.compact", AetherDensity.Compact.Key(), "compact");
                EqualString("density.key.comfortable", AetherDensity.Comfortable.Key(), "comfortable");
                EqualString("density.key.spacious", AetherDensity.Spacious.Key(), "spacious");
                EqualInt("density.values.compactHeight", AetherTokens.DensityInfo(AetherDensity.Compact).ControlHeight, 36);
                EqualInt("density.values.comfortableHeight", AetherTokens.DensityInfo(AetherDensity.Comfortable).ControlHeight, 40);
                EqualInt("density.values.spaciousPadding", AetherTokens.DensityInfo(AetherDensity.Spacious).CardPadding, 32);

                List<object> fonts = Arr(root, "typography", "font");
                EqualInt("typography.font.count", AetherTokens.FontCandidates.Length, fonts.Count);
                for (int i = 0; i < fonts.Count && i < AetherTokens.FontCandidates.Length; i++)
                {
                    EqualString("typography.font[" + i + "]", AetherTokens.FontCandidates[i], MiniJson.AsString(fonts[i]));
                }
                AetherTypographyRole[] roles = (AetherTypographyRole[])Enum.GetValues(typeof(AetherTypographyRole));
                EqualInt("typography.roleCount", roles.Length, 6);
                foreach (AetherTypographyRole role in roles)
                {
                    string rk = AetherTypographyRoles.Key(role);
                    AetherTypographySpec spec = AetherTokens.Typography(role);
                    EqualString("typography." + rk + ".key", spec.Key, rk);
                    EqualInt("typography." + rk + ".size", spec.Size, Int(root, "typography", "roles", rk, "size"));
                    EqualInt("typography." + rk + ".lineHeight", spec.LineHeight, Int(root, "typography", "roles", rk, "lineHeight"));
                    EqualInt("typography." + rk + ".weight", spec.Weight, Int(root, "typography", "roles", rk, "weight"));
                    EqualInt("typography." + rk + ".fromKey", (int)AetherTypographyRoles.FromKey(rk), (int)role);
                    EqualInt("typography.ext." + rk + ".size", role.Spec().Size, spec.Size);
                }
                EqualInt("typography.fromKey.unknown", (int)AetherTypographyRoles.FromKey("unknown"), (int)AetherTypographyRole.Body);
                EqualInt("typography.display.size", AetherTokens.Typography(AetherTypographyRole.Display).Size, 40);
                EqualInt("typography.display.lineHeight", AetherTokens.Typography(AetherTypographyRole.Display).LineHeight, 52);
                EqualInt("typography.display.weight", AetherTokens.Typography(AetherTypographyRole.Display).Weight, 700);
                EqualInt("typography.caption.size", AetherTokens.Typography(AetherTypographyRole.Caption).Size, 12);
                EqualInt("typography.caption.weight", AetherTokens.Typography(AetherTypographyRole.Caption).Weight, 400);
            }

            private void TestSurfaceModeTokens(Dictionary<string, object> root)
            {
                Dictionary<string, object> surfaceModes = Obj(root, "surfaceModes");
                EqualString("surfaceModes.attribute", Str(surfaceModes, "attribute"), "data-ae-surface");
                EqualString("surfaceModes.element", Str(surfaceModes, "element"), "html");
                EqualString("surfaceModes.default", Str(surfaceModes, "default"), AetherSurfaceModes.Key(AetherSurfaceMode.Frosted));
                EqualString("surfaceModes.localOverridePriority", Bool(surfaceModes, "localOverridePriority") ? "true" : "false", "true");
                List<object> values = Arr(surfaceModes, "values");
                EqualInt("surfaceModes.values.count", values.Count, 4);
                for (int i = 0; i < values.Count; i++)
                {
                    EqualString("surfaceModes.values[" + i + "]", AetherSurfaceModes.Keys[i], MiniJson.AsString(values[i]));
                }

                foreach (AetherSurfaceMode mode in Surfaces)
                {
                    string key = AetherSurfaceModes.Key(mode);
                    Dictionary<string, object> info = Obj(surfaceModes, "modes", key);
                    AetherSurfaceModeInfo tokenInfo = AetherTokens.SurfaceModeInfo(mode);
                    EqualString("surfaceModes." + key + ".key", tokenInfo.Key, key);
                    EqualString("surfaceModes." + key + ".label.zh", tokenInfo.LabelZh, Str(info, "label", "zh"));
                    EqualString("surfaceModes." + key + ".label.en", tokenInfo.LabelEn, Str(info, "label", "en"));
                    EqualString("surfaceModes." + key + ".labelZhApi", AetherSurfaceModes.LabelZh(mode), Str(info, "label", "zh"));
                    EqualString("surfaceModes." + key + ".labelEnApi", AetherSurfaceModes.LabelEn(mode), Str(info, "label", "en"));
                    Close("surfaceModes." + key + ".opacity.light", AetherTokens.SurfaceOpacity(mode, AetherThemeMode.Light), Num(info, "opacity", "light"));
                    Close("surfaceModes." + key + ".opacity.dark", AetherTokens.SurfaceOpacity(mode, AetherThemeMode.Dark), Num(info, "opacity", "dark"));
                    Close("surfaceModes." + key + ".opacity.extLight", mode.Opacity(AetherThemeMode.Light), Num(info, "opacity", "light"));
                    Close("surfaceModes." + key + ".opacity.extDark", mode.Opacity(AetherThemeMode.Dark), Num(info, "opacity", "dark"));
                    EqualInt("surfaceModes." + key + ".blur", AetherTokens.SurfaceBlur(mode), Int(info, "blur"));
                    EqualInt("surfaceModes." + key + ".blur.ext", mode.Blur(), Int(info, "blur"));
                    Close("surfaceModes." + key + ".controlOpacity.action", AetherTokens.SurfaceActionControlOpacity(mode), Num(info, "controlOpacity", "action"));
                    Close("surfaceModes." + key + ".controlOpacity.status", AetherTokens.SurfaceStatusControlOpacity(mode), Num(info, "controlOpacity", "status"));
                    Close("surfaceModes." + key + ".controlOpacity.extAction", mode.ActionControlOpacity(), Num(info, "controlOpacity", "action"));
                    Close("surfaceModes." + key + ".controlOpacity.extStatus", mode.StatusControlOpacity(), Num(info, "controlOpacity", "status"));
                    EqualInt("surfaceModes." + key + ".fromKey", (int)AetherSurfaceModes.FromKey(key), (int)mode);
                    EqualString("surfaceModes." + key + ".keyApi", mode.Key(), key);
                }
                EqualInt("surfaceModes.fromKey.unknown", (int)AetherSurfaceModes.FromKey("unknown"), (int)AetherSurfaceMode.Frosted);
                EqualInt("surfaceModes.fromKey.upper", (int)AetherSurfaceModes.FromKey("ULTRA"), (int)AetherSurfaceMode.Ultra);
                Close("surfaceModes.frosted.opacity.light.value", AetherTokens.SurfaceOpacity(AetherSurfaceMode.Frosted, AetherThemeMode.Light), 0.40);
                Close("surfaceModes.frosted.opacity.dark.value", AetherTokens.SurfaceOpacity(AetherSurfaceMode.Frosted, AetherThemeMode.Dark), 0.52);
                EqualInt("surfaceModes.mica.blur.value", AetherTokens.SurfaceBlur(AetherSurfaceMode.Mica), 10);
                EqualInt("surfaceModes.frosted.blur.value", AetherTokens.SurfaceBlur(AetherSurfaceMode.Frosted), 20);
                EqualInt("surfaceModes.ultra.blur.value", AetherTokens.SurfaceBlur(AetherSurfaceMode.Ultra), 28);

                Dictionary<string, object> nested = Obj(surfaceModes, "nestedLayers");
                EqualInt("nestedLayers.maxDepth", AetherTokens.NestedMaxDepth, Int(nested, "maxDepth"));
                foreach (AetherSurfaceMode mode in Surfaces)
                {
                    string key = AetherSurfaceModes.Key(mode);
                    Close("nestedLayers.opacityStep." + key, mode.LayerOpacityStep(), Num(nested, "opacityStep", key));
                }
                List<object> levels = Arr(nested, "levels");
                EqualInt("nestedLayers.levels.count", levels.Count, 3);
                for (int i = 0; i < levels.Count && i < 3; i++)
                {
                    Dictionary<string, object> item = MiniJson.AsObject(levels[i]);
                    int depth = Int(item, "depth");
                    EqualInt("nestedLayers.levels[" + i + "].depth", depth, i + 1);
                    EqualString("nestedLayers.levels[" + i + "].tint", AetherColorRoles.Key(AetherTokens.NestedTint(depth)), Str(item, "tint"));
                    Close("nestedLayers.levels[" + i + "].mix", AetherTokens.NestedMix(depth), Num(item, "mix"));
                }
                EqualInt("nestedLayers.outOfRange.tint", (int)AetherTokens.NestedTint(0), (int)AetherColorRole.Mist);
                Close("nestedLayers.outOfRange.mix", AetherTokens.NestedMix(4), 0.0);
                EqualString("nestedLayers.explicitOverride", Str(nested, "explicitOverride"), "data-ae-surface");

                Dictionary<string, object> reducedFallback = Obj(surfaceModes, "reducedFallback");
                EqualString("surfaceModes.reducedFallback.attribute", Str(reducedFallback, "attribute"), "data-ae-transparency");
                EqualString("surfaceModes.reducedFallback.value", Str(reducedFallback, "value"), AetherTokens.ReducedAttributeValue);
                EqualString("surfaceModes.reducedFallback.result", Str(reducedFallback, "result"), "solid");
                EqualString("surfaceModes.reducedFallback.priority", Str(reducedFallback, "priority"), "accessibility");
            }

            private void TestTransparencyAndMaterialTokens(Dictionary<string, object> root)
            {
                Dictionary<string, object> levels = Obj(root, "transparencyLevels");
                EqualString("transparencyLevels.attribute", Str(levels, "attribute"), "data-ae-transparency");
                EqualString("transparencyLevels.default", Str(levels, "default"), AetherTransparencyLevels.Key(AetherTransparencyLevel.Mica));
                List<object> overrides = Arr(levels, "overrideValues");
                EqualInt("transparencyLevels.overrideValues.count", overrides.Count, 3);
                EqualString("transparencyLevels.overrideValues[0]", MiniJson.AsString(overrides[0]), "mica");
                EqualString("transparencyLevels.overrideValues[1]", MiniJson.AsString(overrides[1]), "frosted");
                EqualString("transparencyLevels.overrideValues[2]", MiniJson.AsString(overrides[2]), "ultra");

                AetherTransparencyLevel[] namedLevels =
                {
                    AetherTransparencyLevel.Mica,
                    AetherTransparencyLevel.Frosted,
                    AetherTransparencyLevel.Ultra,
                };
                foreach (AetherTransparencyLevel level in namedLevels)
                {
                    string key = AetherTransparencyLevels.Key(level);
                    Dictionary<string, object> entry = Obj(levels, "levels", key);
                    Dictionary<string, object> labels = Obj(entry, "label");
                    EqualString("transparencyLevels." + key + ".label.zh", AetherTransparencyLevels.LabelZh(level), Str(labels, "zh"));
                    EqualString("transparencyLevels." + key + ".label.en", AetherTransparencyLevels.LabelEn(level), Str(labels, "en"));
                    EqualInt("transparencyLevels." + key + ".fromKey", (int)AetherTransparencyLevels.FromKey(key), (int)level);
                    EqualString("transparencyLevels." + key + ".key", level.Key(), key);
                    EqualBool("transparencyLevels." + key + ".isReduced", AetherTransparencyLevels.IsReduced(level), false);
                    EqualBool("transparencyLevels." + key + ".isReduced.ext", level.IsReduced(), false);

                    foreach (AetherThemeMode mode in Modes)
                    {
                        string mk = AetherThemeModes.Key(mode);
                        AetherTransparencyInfo info = AetherTokens.TransparencyInfo(level);
                        Dictionary<string, object> fill = Obj(entry, "fillOpacity", mk);
                        Close("transparencyLevels." + key + ".fill.soft." + mk, info.SoftOpacity(mode), Num(fill, "soft"));
                        Close("transparencyLevels." + key + ".fill.frosted." + mk, info.FrostedOpacity(mode), Num(fill, "frosted"));
                        Close("transparencyLevels." + key + ".fill.glass." + mk, info.GlassOpacity(mode), Num(fill, "glass"));
                        Dictionary<string, object> state = Obj(entry, "stateOpacity", mk);
                        Close("transparencyLevels." + key + ".state.action." + mk, info.ActionOpacity(mode), Num(state, "action"));
                        Close("transparencyLevels." + key + ".state.status." + mk, info.StatusOpacity(mode), Num(state, "status"));
                        Close("transparencyLevels." + key + ".state.track." + mk, info.TrackOpacity(mode), Num(state, "track"));
                        Close("transparencyLevels." + key + ".state.tableHead." + mk, info.TableHeadOpacity(mode), Num(state, "tableHead"));
                        Close("transparencyLevels." + key + ".state.tableRow." + mk, info.TableRowOpacity(mode), Num(state, "tableRow"));
                        Close("transparencyLevels." + key + ".state.tableHover." + mk, info.TableHoverOpacity(mode), Num(state, "tableHover"));
                        Close("transparencyLevels." + key + ".state.tabHover." + mk, info.TabHoverOpacity(mode), Num(state, "tabHover"));
                    }
                    Dictionary<string, object> wash = Obj(entry, "washOpacity");
                    AetherTransparencyInfo baseInfo = AetherTokens.TransparencyInfo(level);
                    Close("transparencyLevels." + key + ".wash.start", baseInfo.WashStartOpacity, Num(wash, "start"));
                    Close("transparencyLevels." + key + ".wash.middle", baseInfo.WashMiddleOpacity, Num(wash, "middle"));
                    Close("transparencyLevels." + key + ".wash.end", baseInfo.WashEndOpacity, Num(wash, "end"));
                    Close("transparencyLevels." + key + ".dialogBackdrop", baseInfo.DialogBackdropOpacity, Num(entry, "dialogBackdropOpacity"));
                }
                EqualInt("transparencyLevels.fromKey.unknown", (int)AetherTransparencyLevels.FromKey("unknown"), (int)AetherTransparencyLevel.Mica);
                EqualInt("transparencyLevels.fromKey.reduced", (int)AetherTransparencyLevels.FromKey("reduced"), (int)AetherTransparencyLevel.Reduced);
                EqualInt("transparencyLevels.fromKey.upper", (int)AetherTransparencyLevels.FromKey("ULTRA"), (int)AetherTransparencyLevel.Ultra);

                Dictionary<string, object> reduced = Obj(root, "reducedTransparency");
                EqualString("reducedTransparency.attributeValue", Str(reduced, "attributeValue"), AetherTokens.ReducedAttributeValue);
                EqualInt("reducedTransparency.blur", AetherTokens.ReducedBlur, Int(reduced, "blur"));
                Close("reducedTransparency.fillOpacity", AetherTokens.ReducedFillOpacity, Num(reduced, "fillOpacity"));
                EqualString("reducedTransparency.priority", Str(reduced, "priority"), "accessibility");
                AetherTransparencyInfo reducedInfo = AetherTokens.TransparencyInfo(AetherTransparencyLevel.Reduced);
                EqualString("reducedTransparency.info.key", reducedInfo.Key, "reduced");
                EqualBool("reducedTransparency.isReduced", AetherTransparencyLevels.IsReduced(AetherTransparencyLevel.Reduced), true);
                Close("reducedTransparency.info.solidLight", reducedInfo.SoftOpacity(AetherThemeMode.Light), 1.0);
                Close("reducedTransparency.info.solidDark", reducedInfo.SoftOpacity(AetherThemeMode.Dark), 1.0);
                Close("reducedTransparency.info.action", reducedInfo.ActionOpacity(AetherThemeMode.Light), 1.0);
                Close("reducedTransparency.info.status", reducedInfo.StatusOpacity(AetherThemeMode.Dark), 1.0);
                Close("reducedTransparency.info.track", reducedInfo.TrackOpacity(AetherThemeMode.Light), 1.0);
                Close("reducedTransparency.info.tableHead", reducedInfo.TableHeadOpacity(AetherThemeMode.Dark), 1.0);
                Close("reducedTransparency.info.tableRow", reducedInfo.TableRowOpacity(AetherThemeMode.Light), 1.0);

                Dictionary<string, object> materials = Obj(root, "materials");
                foreach (string materialKey in new[] { "solid", "soft", "frosted", "glass" })
                {
                    EqualString("materials." + materialKey + ".colorRole", AetherTokens.MaterialColorRoleKey(materialKey), Str(materials, materialKey, "colorRole"));
                    EqualInt("materials." + materialKey + ".blur", AetherTokens.MaterialBlur(materialKey), Int(materials, materialKey, "blur"));
                }
                EqualString("materials.solid.colorRole.value", AetherTokens.MaterialColorRoleKey("solid"), "surface");
                EqualString("materials.soft.colorRole.value", AetherTokens.MaterialColorRoleKey("soft"), "soft");
                EqualInt("materials.glass.blur.value", AetherTokens.MaterialBlur("glass"), 28);
            }

            private void TestSupportingTokens(Dictionary<string, object> root)
            {
                Dictionary<string, object> lighting = Obj(root, "lighting");
                EqualString("lighting.source", AetherTokens.LightingSource, Str(lighting, "source"));
                EqualString("lighting.direction", AetherTokens.LightingDirection, Str(lighting, "direction"));
                EqualInt("lighting.edgeBlur", AetherTokens.LightingEdgeBlur, Int(lighting, "edgeBlur"));
                Close("lighting.highlightEnd", AetherTokens.HighlightEnd, Num(lighting, "highlightEnd"));

                Dictionary<string, object> ambient = Obj(root, "ambient");
                List<object> ambientRoles = Arr(ambient, "colorRoles");
                EqualInt("ambient.colorRoles.count", ambientRoles.Count, AetherTokens.AmbientColorRoles.Length);
                for (int i = 0; i < ambientRoles.Count && i < AetherTokens.AmbientColorRoles.Length; i++)
                {
                    EqualString("ambient.colorRoles[" + i + "]", AetherColorRoles.Key(AetherTokens.AmbientColorRoles[i]), MiniJson.AsString(ambientRoles[i]));
                }
                EqualInt("ambient.blurReference", AetherTokens.AmbientBlurReference, Int(ambient, "blurReference"));
                Close("ambient.tintOpacity.start", AetherTokens.AmbientWashStart, Num(ambient, "tintOpacity", "start"));
                Close("ambient.tintOpacity.middle", AetherTokens.AmbientWashMiddle, Num(ambient, "tintOpacity", "middle"));
                Close("ambient.tintOpacity.end", AetherTokens.AmbientWashEnd, Num(ambient, "tintOpacity", "end"));
                Dictionary<string, object> tintPairs = Obj(ambient, "tintPairs");
                foreach (string roleKey in new[] { "mist", "iris", "peach", "mint" })
                {
                    AetherColorRole role = AetherColorRoles.FromKey(roleKey);
                    EqualString("ambient.tintPairs." + roleKey, AetherColorRoles.Key(AetherTokens.TintPair(role)), Str(tintPairs, roleKey));
                }
                EqualString("ambient.tintPairs.unknown", AetherColorRoles.Key(AetherTokens.TintPair(AetherColorRole.Primary)), "peach");

                Dictionary<string, object> controlGlass = Obj(root, "controlGlass");
                Close("controlGlass.actionOpacity", AetherTokens.ControlGlassActionOpacity, Num(controlGlass, "actionOpacity"));
                Close("controlGlass.statusOpacity.light", AetherTokens.ControlGlassStatusOpacityLight, Num(controlGlass, "statusOpacity", "light"));
                Close("controlGlass.statusOpacity.dark", AetherTokens.ControlGlassStatusOpacityDark, Num(controlGlass, "statusOpacity", "dark"));
                Close("controlGlass.trackOpacity.light", AetherTokens.ControlGlassTrackOpacityLight, Num(controlGlass, "trackOpacity", "light"));
                Close("controlGlass.trackOpacity.dark", AetherTokens.ControlGlassTrackOpacityDark, Num(controlGlass, "trackOpacity", "dark"));
                foreach (AetherThemeMode mode in Modes)
                {
                    string mk = AetherThemeModes.Key(mode);
                    EqualColor("controlGlass." + mk + ".actionInk", AetherTokens.ActionInk(mode), Str(controlGlass, mk, "actionInk"));
                    EqualColor("controlGlass." + mk + ".dangerInk", AetherTokens.DangerInk(mode), Str(controlGlass, mk, "dangerInk"));
                    EqualColor("controlGlass." + mk + ".trackInk", AetherTokens.TrackInk(mode), Str(controlGlass, mk, "trackInk"));
                }
            }

            private void TestSurfaceResolverMatrix()
            {
                foreach (AetherThemeMode mode in Modes)
                {
                    string mk = AetherThemeModes.Key(mode);
                    foreach (AetherSurfaceMode surface in Surfaces)
                    {
                        string sk = AetherSurfaceModes.Key(surface);
                        AetherSurfaceModeInfo surfaceInfo = AetherTokens.SurfaceModeInfo(surface);
                        foreach (AetherTransparencyLevel level in new[]
                        {
                            AetherTransparencyLevel.Mica,
                            AetherTransparencyLevel.Frosted,
                            AetherTransparencyLevel.Ultra,
                        })
                        {
                            string lk = AetherTransparencyLevels.Key(level);
                            string p = "resolve." + mk + "." + sk + "." + lk;
                            AetherTheme theme = AetherTheme.Defaults()
                                .WithBackdropBlurAvailable(true)
                                .WithMode(mode)
                                .WithSurfaceMode(surface)
                                .WithTransparencyLevel(level);
                            AetherSurfaceResolution r = AetherSurfaceResolver.Resolve(theme);
                            AetherTransparencyInfo levelInfo = AetherTokens.TransparencyInfo(level);

                            bool solid = surface == AetherSurfaceMode.Solid;
                            bool expectedTranslucent = !solid;
                            float expectedFill = solid ? 1f : AetherTokens.SurfaceOpacity(surface, mode);
                            int expectedBlur = solid ? 0 : AetherTokens.SurfaceBlur(surface);

                            EqualInt(p + ".surface", (int)r.SurfaceMode, (int)surface);
                            EqualInt(p + ".transparency", (int)r.TransparencyLevel, (int)level);
                            EqualInt(p + ".themeMode", (int)r.ThemeMode, (int)mode);
                            EqualInt(p + ".container", (int)r.ContainerMode, (int)AetherContainerMode.Off);
                            EqualBool(p + ".containerShell", r.ContainerShellEnabled, false);
                            EqualBool(p + ".translucent", r.Translucent, expectedTranslucent);
                            EqualBool(p + ".isSolidSurface", r.IsSolidSurface, solid);
                            Close(p + ".fillOpacity", r.FillOpacity, expectedFill);
                            EqualInt(p + ".blurRadius", r.BlurRadius, expectedBlur);
                            EqualBool(p + ".needsBlur", r.NeedsBlur, expectedTranslucent && expectedBlur > 0);
                            EqualBool(p + ".isFallback", r.IsFallback, false);
                            EqualBool(p + ".reducedFallback", r.ReducedTransparencyFallback, false);
                            EqualBool(p + ".highContrastFallback", r.HighContrastFallback, false);
                            EqualBool(p + ".blurUnavailableFallback", r.BlurUnavailableFallback, false);

                            if (expectedTranslucent)
                            {
                                float expectedAction = Mathf.Min(1f, Mathf.Max(surfaceInfo.ActionControlOpacity, levelInfo.ActionOpacity(mode)));
                                float expectedStatus = Mathf.Min(1f, Mathf.Max(surfaceInfo.StatusControlOpacity, levelInfo.StatusOpacity(mode)));
                                Close(p + ".actionOpacity", r.ActionOpacity, expectedAction);
                                Close(p + ".statusOpacity", r.StatusOpacity, expectedStatus);
                                Close(p + ".softOpacity", r.SoftOpacity, levelInfo.SoftOpacity(mode));
                                Close(p + ".trackOpacity", r.TrackOpacity, levelInfo.TrackOpacity(mode));
                                Close(p + ".tableHeadOpacity", r.TableHeadOpacity, levelInfo.TableHeadOpacity(mode));
                                Close(p + ".tableRowOpacity", r.TableRowOpacity, levelInfo.TableRowOpacity(mode));
                                Close(p + ".tableHoverOpacity", r.TableHoverOpacity, levelInfo.TableHoverOpacity(mode));
                                Close(p + ".tabHoverOpacity", r.TabHoverOpacity, levelInfo.TabHoverOpacity(mode));
                                Close(p + ".washStart", r.WashStartOpacity, levelInfo.WashStartOpacity);
                                Close(p + ".washMiddle", r.WashMiddleOpacity, levelInfo.WashMiddleOpacity);
                                Close(p + ".washEnd", r.WashEndOpacity, levelInfo.WashEndOpacity);
                                Close(p + ".dialogBackdrop", r.DialogBackdropOpacity, levelInfo.DialogBackdropOpacity);
                            }
                            else
                            {
                                Close(p + ".actionOpacity", r.ActionOpacity, 1.0);
                                Close(p + ".statusOpacity", r.StatusOpacity, 1.0);
                                Close(p + ".softOpacity", r.SoftOpacity, 1.0);
                                Close(p + ".trackOpacity", r.TrackOpacity, 1.0);
                                Close(p + ".tableHeadOpacity", r.TableHeadOpacity, 1.0);
                                Close(p + ".tableRowOpacity", r.TableRowOpacity, 1.0);
                                Close(p + ".tabHoverOpacity", r.TabHoverOpacity, 1.0);
                                Close(p + ".tableHoverOpacity", r.TableHoverOpacity, levelInfo.TableHoverOpacity(mode));
                                Close(p + ".washStart", r.WashStartOpacity, levelInfo.WashStartOpacity);
                                Close(p + ".washMiddle", r.WashMiddleOpacity, levelInfo.WashMiddleOpacity);
                                Close(p + ".washEnd", r.WashEndOpacity, levelInfo.WashEndOpacity);
                                Close(p + ".dialogBackdrop", r.DialogBackdropOpacity, levelInfo.DialogBackdropOpacity);
                            }

                            string surfaceHex = AetherPalette.ResolveHex(AetherPaletteName.Default, mode, AetherColorRole.Surface);
                            EqualHex(p + ".surfaceColor", AetherColor.ToHex(r.SurfaceColor), surfaceHex);
                            EqualHex(p + ".fillColor.hex", AetherColor.ToHex(r.FillColor), surfaceHex);
                            Close(p + ".fillColor.alpha", r.FillColor.a, expectedFill);
                        }
                    }
                }

                // Explicit override arguments win over theme values; ContainerMode stays independent.
                AetherTheme baseTheme = AetherTheme.Defaults().WithBackdropBlurAvailable(true);
                AetherSurfaceResolution overridden = AetherSurfaceResolver.Resolve(
                    baseTheme,
                    AetherSurfaceMode.Mica,
                    AetherTransparencyLevel.Ultra,
                    AetherContainerMode.On);
                EqualInt("resolve.args.surface", (int)overridden.SurfaceMode, (int)AetherSurfaceMode.Mica);
                EqualInt("resolve.args.transparency", (int)overridden.TransparencyLevel, (int)AetherTransparencyLevel.Ultra);
                EqualInt("resolve.args.container", (int)overridden.ContainerMode, (int)AetherContainerMode.On);
                EqualBool("resolve.args.containerShell", overridden.ContainerShellEnabled, true);
                Close("resolve.args.fillOpacity", overridden.FillOpacity, 0.84);
                EqualInt("resolve.args.blurRadius", overridden.BlurRadius, 10);
                EqualBool("resolve.args.needsBlur", overridden.NeedsBlur, true);
                Close("resolve.args.softOpacity", overridden.SoftOpacity, 0.82);
                Close("resolve.args.trackOpacity", overridden.TrackOpacity, 0.36);
                Close("resolve.args.washStart", overridden.WashStartOpacity, 0.08);

                AetherSurfaceResolution withOverrides = baseTheme.WithSurfaceMode(AetherSurfaceMode.Ultra).ResolveSurface(
                    new AetherOverrides().WithSurfaceMode(AetherSurfaceMode.Mica).WithTransparencyLevel(AetherTransparencyLevel.Frosted));
                EqualInt("theme.resolveSurface.overridesSurface", (int)withOverrides.SurfaceMode, (int)AetherSurfaceMode.Mica);
                EqualInt("theme.resolveSurface.overridesTransparency", (int)withOverrides.TransparencyLevel, (int)AetherTransparencyLevel.Frosted);
                Close("theme.resolveSurface.fill", withOverrides.FillOpacity, 0.84);
                Close("theme.resolveSurface.washStart", withOverrides.WashStartOpacity, 0.10);

                AetherSurfaceResolution explicitWins = AetherSurfaceResolver.Resolve(
                    baseTheme,
                    surfaceOverride: AetherSurfaceMode.Ultra,
                    overrides: new AetherOverrides().WithSurfaceMode(AetherSurfaceMode.Mica));
                EqualInt("resolve.explicitBeatsOverrides", (int)explicitWins.SurfaceMode, (int)AetherSurfaceMode.Ultra);

                // ContainerMode ON does not change surface values.
                AetherSurfaceResolution offRes = AetherSurfaceResolver.Resolve(baseTheme.WithSurfaceMode(AetherSurfaceMode.Frosted).WithContainerMode(AetherContainerMode.Off));
                AetherSurfaceResolution onRes = AetherSurfaceResolver.Resolve(baseTheme.WithSurfaceMode(AetherSurfaceMode.Frosted).WithContainerMode(AetherContainerMode.On));
                EqualBool("resolve.container.offShell", offRes.ContainerShellEnabled, false);
                EqualBool("resolve.container.onShell", onRes.ContainerShellEnabled, true);
                Close("resolve.container.fillUnchanged", onRes.FillOpacity, offRes.FillOpacity);
                EqualInt("resolve.container.blurUnchanged", onRes.BlurRadius, offRes.BlurRadius);
                EqualBool("resolve.container.translucentUnchanged", onRes.Translucent, offRes.Translucent);
                EqualBool("resolve.container.needsBlurUnchanged", onRes.NeedsBlur, offRes.NeedsBlur);
                Close("resolve.container.actionUnchanged", onRes.ActionOpacity, offRes.ActionOpacity);
                Close("resolve.container.statusUnchanged", onRes.StatusOpacity, offRes.StatusOpacity);
                Close("resolve.container.softUnchanged", onRes.SoftOpacity, offRes.SoftOpacity);
                Close("resolve.container.trackUnchanged", onRes.TrackOpacity, offRes.TrackOpacity);
                Close("resolve.container.washStartUnchanged", onRes.WashStartOpacity, offRes.WashStartOpacity);
                Close("resolve.container.washMiddleUnchanged", onRes.WashMiddleOpacity, offRes.WashMiddleOpacity);
                Close("resolve.container.washEndUnchanged", onRes.WashEndOpacity, offRes.WashEndOpacity);
                Close("resolve.container.dialogUnchanged", onRes.DialogBackdropOpacity, offRes.DialogBackdropOpacity);
            }

            private void TestFallbacks()
            {
                // Backdrop blur unavailable: opaque solid fallback for non-solid surfaces.
                foreach (AetherThemeMode mode in Modes)
                {
                    string mk = AetherThemeModes.Key(mode);
                    foreach (AetherSurfaceMode surface in Surfaces)
                    {
                        string p = "noBlur." + mk + "." + AetherSurfaceModes.Key(surface);
                        AetherTheme theme = AetherTheme.Defaults().WithMode(mode).WithSurfaceMode(surface);
                        AetherSurfaceResolution r = AetherSurfaceResolver.Resolve(theme);
                        bool solid = surface == AetherSurfaceMode.Solid;
                        EqualBool(p + ".translucent", r.Translucent, false);
                        Close(p + ".fillOpacity", r.FillOpacity, 1.0);
                        EqualInt(p + ".blurRadius", r.BlurRadius, 0);
                        EqualBool(p + ".needsBlur", r.NeedsBlur, false);
                        EqualBool(p + ".isSolidSurface", r.IsSolidSurface, solid);
                        EqualBool(p + ".blurUnavailableFallback", r.BlurUnavailableFallback, !solid);
                        EqualBool(p + ".isFallback", r.IsFallback, !solid);
                        EqualBool(p + ".reducedFallback", r.ReducedTransparencyFallback, false);
                        EqualBool(p + ".highContrastFallback", r.HighContrastFallback, false);
                        Close(p + ".actionOpacity", r.ActionOpacity, 1.0);
                        Close(p + ".statusOpacity", r.StatusOpacity, 1.0);
                        Close(p + ".softOpacity", r.SoftOpacity, 1.0);
                        Close(p + ".trackOpacity", r.TrackOpacity, 1.0);
                        EqualInt(p + ".blurReason", BlurReason(r), 0);
                    }
                }

                // Reduced transparency flag: solid fill, no blur, wash retained from the level.
                foreach (AetherThemeMode mode in Modes)
                {
                    string mk = AetherThemeModes.Key(mode);
                    foreach (AetherSurfaceMode surface in Surfaces)
                    {
                        foreach (AetherTransparencyLevel level in new[]
                        {
                            AetherTransparencyLevel.Mica,
                            AetherTransparencyLevel.Frosted,
                            AetherTransparencyLevel.Ultra,
                        })
                        {
                            string p = "reducedFlag." + mk + "." + AetherSurfaceModes.Key(surface) + "." + AetherTransparencyLevels.Key(level);
                            AetherTheme theme = AetherTheme.Defaults()
                                .WithBackdropBlurAvailable(true)
                                .WithMode(mode)
                                .WithSurfaceMode(surface)
                                .WithTransparencyLevel(level)
                                .WithReducedTransparency(true);
                            AetherSurfaceResolution r = AetherSurfaceResolver.Resolve(theme);
                            AetherTransparencyInfo levelInfo = AetherTokens.TransparencyInfo(level);
                            EqualBool(p + ".translucent", r.Translucent, false);
                            Close(p + ".fillOpacity", r.FillOpacity, 1.0);
                            EqualInt(p + ".blurRadius", r.BlurRadius, 0);
                            EqualBool(p + ".needsBlur", r.NeedsBlur, false);
                            EqualBool(p + ".reducedFallback", r.ReducedTransparencyFallback, true);
                            EqualBool(p + ".isFallback", r.IsFallback, true);
                            EqualBool(p + ".highContrastFallback", r.HighContrastFallback, false);
                            EqualBool(p + ".blurUnavailableFallback", r.BlurUnavailableFallback, false);
                            Close(p + ".actionOpacity", r.ActionOpacity, 1.0);
                            Close(p + ".statusOpacity", r.StatusOpacity, 1.0);
                            Close(p + ".softOpacity", r.SoftOpacity, 1.0);
                            Close(p + ".trackOpacity", r.TrackOpacity, 1.0);
                            Close(p + ".tableHeadOpacity", r.TableHeadOpacity, 1.0);
                            Close(p + ".tableRowOpacity", r.TableRowOpacity, 1.0);
                            Close(p + ".washStart", r.WashStartOpacity, levelInfo.WashStartOpacity);
                            Close(p + ".washMiddle", r.WashMiddleOpacity, levelInfo.WashMiddleOpacity);
                            Close(p + ".washEnd", r.WashEndOpacity, levelInfo.WashEndOpacity);
                            Close(p + ".dialogBackdrop", r.DialogBackdropOpacity, levelInfo.DialogBackdropOpacity);
                        }
                    }
                }

                // Explicit reduced transparency level: same fallback and mica wash.
                AetherTheme reducedBase = AetherTheme.Defaults().WithBackdropBlurAvailable(true);
                foreach (AetherThemeMode mode in Modes)
                {
                    string mk = AetherThemeModes.Key(mode);
                    foreach (AetherSurfaceMode surface in Surfaces)
                    {
                        string p = "reducedLevel." + mk + "." + AetherSurfaceModes.Key(surface);
                        AetherTheme theme = reducedBase.WithMode(mode).WithSurfaceMode(surface).WithTransparencyLevel(AetherTransparencyLevel.Reduced);
                        AetherSurfaceResolution r = AetherSurfaceResolver.Resolve(theme);
                        AetherTransparencyInfo mica = AetherTokens.TransparencyInfo(AetherTransparencyLevel.Mica);
                        EqualBool(p + ".translucent", r.Translucent, false);
                        Close(p + ".fillOpacity", r.FillOpacity, 1.0);
                        EqualInt(p + ".blurRadius", r.BlurRadius, 0);
                        EqualBool(p + ".needsBlur", r.NeedsBlur, false);
                        EqualBool(p + ".reducedFallback", r.ReducedTransparencyFallback, true);
                        EqualBool(p + ".isFallback", r.IsFallback, true);
                        EqualBool(p + ".highContrastFallback", r.HighContrastFallback, false);
                        Close(p + ".actionOpacity", r.ActionOpacity, 1.0);
                        Close(p + ".statusOpacity", r.StatusOpacity, 1.0);
                        Close(p + ".softOpacity", r.SoftOpacity, 1.0);
                        Close(p + ".trackOpacity", r.TrackOpacity, 1.0);
                        Close(p + ".washStart", r.WashStartOpacity, mica.WashStartOpacity);
                        Close(p + ".washMiddle", r.WashMiddleOpacity, mica.WashMiddleOpacity);
                        Close(p + ".washEnd", r.WashEndOpacity, mica.WashEndOpacity);
                        Close(p + ".dialogBackdrop", r.DialogBackdropOpacity, mica.DialogBackdropOpacity);
                    }
                }
                AetherSurfaceResolution reducedOverride = AetherSurfaceResolver.Resolve(reducedBase, transparencyOverride: AetherTransparencyLevel.Reduced);
                EqualBool("reducedLevel.override.translucent", reducedOverride.Translucent, false);
                Close("reducedLevel.override.fill", reducedOverride.FillOpacity, 1.0);
                EqualInt("reducedLevel.override.blur", reducedOverride.BlurRadius, 0);
                EqualBool("reducedLevel.override.flag", reducedOverride.ReducedTransparencyFallback, true);
                Close("reducedLevel.override.washStart", reducedOverride.WashStartOpacity, 0.12);

                // High contrast: solid fill, no blur, no wash or backdrop.
                foreach (AetherThemeMode mode in Modes)
                {
                    string mk = AetherThemeModes.Key(mode);
                    foreach (AetherSurfaceMode surface in Surfaces)
                    {
                        string p = "highContrast." + mk + "." + AetherSurfaceModes.Key(surface);
                        AetherTheme theme = AetherTheme.Defaults()
                            .WithBackdropBlurAvailable(true)
                            .WithMode(mode)
                            .WithSurfaceMode(surface)
                            .WithTransparencyLevel(AetherTransparencyLevel.Ultra)
                            .WithHighContrast(true);
                        AetherSurfaceResolution r = AetherSurfaceResolver.Resolve(theme);
                        EqualBool(p + ".translucent", r.Translucent, false);
                        Close(p + ".fillOpacity", r.FillOpacity, 1.0);
                        EqualInt(p + ".blurRadius", r.BlurRadius, 0);
                        EqualBool(p + ".needsBlur", r.NeedsBlur, false);
                        EqualBool(p + ".highContrastFallback", r.HighContrastFallback, true);
                        EqualBool(p + ".isFallback", r.IsFallback, true);
                        EqualBool(p + ".reducedFallback", r.ReducedTransparencyFallback, false);
                        EqualBool(p + ".blurUnavailableFallback", r.BlurUnavailableFallback, false);
                        Close(p + ".actionOpacity", r.ActionOpacity, 1.0);
                        Close(p + ".statusOpacity", r.StatusOpacity, 1.0);
                        Close(p + ".softOpacity", r.SoftOpacity, 1.0);
                        Close(p + ".trackOpacity", r.TrackOpacity, 1.0);
                        Close(p + ".tableHeadOpacity", r.TableHeadOpacity, 1.0);
                        Close(p + ".tableRowOpacity", r.TableRowOpacity, 1.0);
                        Close(p + ".tableHoverOpacity", r.TableHoverOpacity, 0.0);
                        Close(p + ".washStart", r.WashStartOpacity, 0.0);
                        Close(p + ".washMiddle", r.WashMiddleOpacity, 0.0);
                        Close(p + ".washEnd", r.WashEndOpacity, 0.0);
                        Close(p + ".dialogBackdrop", r.DialogBackdropOpacity, 0.0);
                    }
                }
                AetherSurfaceResolution hcLocalOverride = AetherSurfaceResolver.Resolve(
                    AetherTheme.Defaults().WithBackdropBlurAvailable(true).WithHighContrast(true),
                    AetherSurfaceMode.Ultra,
                    AetherTransparencyLevel.Ultra);
                EqualBool("highContrast.localOverrideCannotEscape", hcLocalOverride.HighContrastFallback, true);
                EqualBool("highContrast.localOverrideNotTranslucent", hcLocalOverride.Translucent, false);
                Close("highContrast.localOverrideFill", hcLocalOverride.FillOpacity, 1.0);
                EqualInt("highContrast.localOverrideBlur", hcLocalOverride.BlurRadius, 0);
            }

            private static int BlurReason(AetherSurfaceResolution r)
            {
                return r.NeedsBlur ? 1 : 0;
            }

            private void TestOverridesAndContainerMode()
            {
                EqualString("container.key.on", AetherContainerMode.On.Key(), "on");
                EqualString("container.key.off", AetherContainerMode.Off.Key(), "off");
                EqualBool("container.isOn.on", AetherContainerModes.IsOn(AetherContainerMode.On), true);
                EqualBool("container.isOn.off", AetherContainerModes.IsOn(AetherContainerMode.Off), false);
                EqualInt("container.fromKey.on", (int)AetherContainerModes.FromKey("on"), (int)AetherContainerMode.On);
                EqualInt("container.fromKey.ON", (int)AetherContainerModes.FromKey("ON"), (int)AetherContainerMode.On);
                EqualInt("container.fromKey.off", (int)AetherContainerModes.FromKey("off"), (int)AetherContainerMode.Off);
                EqualInt("container.fromKey.bogus", (int)AetherContainerModes.FromKey("bogus"), (int)AetherContainerMode.Off);
                EqualInt("container.fromKey.empty", (int)AetherContainerModes.FromKey(""), (int)AetherContainerMode.Off);

                AetherTheme baseTheme = AetherTheme.Defaults();
                EqualInt("container.defaultTheme", (int)baseTheme.ContainerMode, (int)AetherContainerMode.Off);
                EqualInt("container.resolve.nullTheme", (int)AetherSurfaceResolver.ResolveContainerMode(null, null), (int)AetherContainerMode.Off);
                EqualInt("container.resolve.default", (int)AetherSurfaceResolver.ResolveContainerMode(baseTheme, null), (int)AetherContainerMode.Off);
                EqualInt("container.resolve.localOn", (int)AetherSurfaceResolver.ResolveContainerMode(baseTheme, AetherContainerMode.On), (int)AetherContainerMode.On);
                AetherTheme onTheme = baseTheme.WithContainerMode(AetherContainerMode.On);
                EqualInt("container.theme.on", (int)onTheme.ContainerMode, (int)AetherContainerMode.On);
                EqualInt("container.theme.originalStillOff", (int)baseTheme.ContainerMode, (int)AetherContainerMode.Off);
                EqualInt("container.resolve.themeOn", (int)AetherSurfaceResolver.ResolveContainerMode(onTheme, null), (int)AetherContainerMode.On);
                EqualInt("container.resolve.localOffWins", (int)AetherSurfaceResolver.ResolveContainerMode(onTheme, AetherContainerMode.Off), (int)AetherContainerMode.Off);
                EqualInt("container.resolve.localOnOverridesOffTheme", (int)AetherSurfaceResolver.ResolveContainerMode(baseTheme, AetherContainerMode.On), (int)AetherContainerMode.On);
                EqualInt("container.theme.withOverride.off", (int)onTheme.WithContainerOverride(AetherContainerMode.Off).ContainerMode, (int)AetherContainerMode.Off);
                EqualInt("container.theme.withOverride.null", (int)onTheme.WithContainerOverride(null).ContainerMode, (int)AetherContainerMode.On);
                EqualInt("container.theme.resolveMethod.none", (int)baseTheme.ResolveContainerMode(), (int)AetherContainerMode.Off);
                EqualInt("container.theme.resolveMethod.local", (int)baseTheme.ResolveContainerMode(AetherContainerMode.On), (int)AetherContainerMode.On);

                AetherOverrides overrides = new AetherOverrides()
                    .WithSurfaceMode(AetherSurfaceMode.Mica)
                    .WithTransparencyLevel(AetherTransparencyLevel.Frosted)
                    .WithRadiusMode(AetherRadiusMode.Subtle)
                    .WithContainerMode(AetherContainerMode.On)
                    .WithColor(AetherColorRole.Primary, "#abcdef");
                EqualInt("container.resolve.overrides", (int)AetherSurfaceResolver.ResolveContainerMode(baseTheme, null, overrides), (int)AetherContainerMode.On);
                EqualInt("container.resolve.localBeatsOverrides", (int)AetherSurfaceResolver.ResolveContainerMode(baseTheme, AetherContainerMode.Off, overrides), (int)AetherContainerMode.Off);
                EqualInt("container.resolve.themeMethod.overrides", (int)baseTheme.ResolveContainerMode(overrides), (int)AetherContainerMode.On);
                EqualInt("container.resolve.themeOn.overridesOff", (int)AetherSurfaceResolver.ResolveContainerMode(onTheme, null, new AetherOverrides().WithContainerMode(AetherContainerMode.Off)), (int)AetherContainerMode.Off);

                AetherTheme theme = baseTheme
                    .WithBackdropBlurAvailable(true)
                    .WithSurfaceMode(AetherSurfaceMode.Frosted)
                    .WithTransparencyLevel(AetherTransparencyLevel.Mica);
                AetherSurfaceResolution r = AetherSurfaceResolver.Resolve(theme, overrides: overrides);
                EqualInt("overrides.surface", (int)r.SurfaceMode, (int)AetherSurfaceMode.Mica);
                EqualInt("overrides.transparency", (int)r.TransparencyLevel, (int)AetherTransparencyLevel.Frosted);
                EqualInt("overrides.container", (int)r.ContainerMode, (int)AetherContainerMode.On);
                EqualBool("overrides.containerShell", r.ContainerShellEnabled, true);
                Close("overrides.fillOpacity", r.FillOpacity, 0.84);
                EqualInt("overrides.blurRadius", r.BlurRadius, 10);
                EqualBool("overrides.needsBlur", r.NeedsBlur, true);
                Close("overrides.actionOpacity", r.ActionOpacity, 0.92);
                Close("overrides.statusOpacity", r.StatusOpacity, 0.92);
                Close("overrides.softOpacity", r.SoftOpacity, 0.90);
                Close("overrides.trackOpacity", r.TrackOpacity, 0.62);
                Close("overrides.washStart", r.WashStartOpacity, 0.10);
                Close("overrides.washMiddle", r.WashMiddleOpacity, 0.04);
                Close("overrides.washEnd", r.WashEndOpacity, 0.12);
                Close("overrides.dialogBackdrop", r.DialogBackdropOpacity, 0.34);
                EqualString("overrides.color.primary", theme.ColorHex(AetherColorRole.Primary, overrides), "#abcdef");
                AetherSurfaceResolution colorRes = AetherSurfaceResolver.Resolve(
                    theme,
                    overrides: new AetherOverrides().WithColor(AetherColorRole.Surface, "#101010"));
                EqualHex("overrides.color.surfaceColor", AetherColor.ToHex(colorRes.SurfaceColor), "#101010");
                EqualHex("overrides.color.fillColorHex", AetherColor.ToHex(colorRes.FillColor), "#101010");

                AetherSurfaceResolution explicitWins = AetherSurfaceResolver.Resolve(
                    theme,
                    AetherSurfaceMode.Ultra,
                    AetherTransparencyLevel.Ultra,
                    AetherContainerMode.Off,
                    overrides);
                EqualInt("overrides.explicitSurfaceWins", (int)explicitWins.SurfaceMode, (int)AetherSurfaceMode.Ultra);
                EqualInt("overrides.explicitTransparencyWins", (int)explicitWins.TransparencyLevel, (int)AetherTransparencyLevel.Ultra);
                EqualInt("overrides.explicitContainerWins", (int)explicitWins.ContainerMode, (int)AetherContainerMode.Off);
                Close("overrides.explicitFill", explicitWins.FillOpacity, 0.18);
                EqualInt("overrides.explicitBlur", explicitWins.BlurRadius, 28);

                AetherSurfaceResolution noOverrides = AetherSurfaceResolver.Resolve(theme);
                EqualInt("overrides.absent.surface", (int)noOverrides.SurfaceMode, (int)AetherSurfaceMode.Frosted);
                EqualInt("overrides.absent.transparency", (int)noOverrides.TransparencyLevel, (int)AetherTransparencyLevel.Mica);
                EqualInt("overrides.absent.container", (int)noOverrides.ContainerMode, (int)AetherContainerMode.Off);
                AetherSurfaceResolution partial = AetherSurfaceResolver.Resolve(theme, overrides: new AetherOverrides().WithSurfaceMode(AetherSurfaceMode.Ultra));
                EqualInt("overrides.partial.surface", (int)partial.SurfaceMode, (int)AetherSurfaceMode.Ultra);
                EqualInt("overrides.partial.transparencyFallsBack", (int)partial.TransparencyLevel, (int)AetherTransparencyLevel.Mica);
                EqualInt("overrides.partial.containerFallsBack", (int)partial.ContainerMode, (int)AetherContainerMode.Off);

                EqualInt("overrides.radius.panel", theme.ResolveRadiusWithOverrides(AetherRadiusShape.Panel, overrides), 10);
                EqualInt("overrides.radius.control", theme.ResolveRadiusWithOverrides(AetherRadiusShape.Control, overrides), 6);
                EqualInt("overrides.radius.micro", theme.ResolveRadiusWithOverrides(AetherRadiusShape.Micro, overrides), 3);
            }

            private void TestMotionAndEasing(Dictionary<string, object> root)
            {
                Dictionary<string, object> motion = Obj(root, "motion");
                EqualInt("motion.fast", AetherTokens.MotionFastMs, Int(motion, "fast"));
                EqualInt("motion.slow", AetherTokens.MotionSlowMs, Int(motion, "slow"));
                EqualInt("motion.reduced", AetherTokens.MotionReducedMs, Int(motion, "reduced"));
                CheckCurve("motion.ease", AetherTokens.MotionEase, Arr(motion, "ease"));
                Dictionary<string, object> press = Obj(motion, "press");
                Close("motion.press.scale", AetherTokens.MotionPressScale, Num(press, "scale"));
                EqualInt("motion.press.duration", AetherTokens.MotionPressDurationMs, Int(press, "duration"));
                CheckCurve("motion.press.releaseEase", AetherTokens.MotionPressReleaseEase, Arr(press, "releaseEase"));

                Dictionary<string, object> dynamic = Obj(motion, "dynamic");
                EqualInt("motion.dynamic.enter", AetherTokens.MotionDynamicEnterMs, Int(dynamic, "enter"));
                EqualInt("motion.dynamic.exit", AetherTokens.MotionDynamicExitMs, Int(dynamic, "exit"));
                CheckCurve("motion.dynamic.enterEase", AetherTokens.MotionDynamicEnterEase, Arr(dynamic, "enterEase"));
                CheckCurve("motion.dynamic.exitEase", AetherTokens.MotionDynamicExitEase, Arr(dynamic, "exitEase"));
                Close("motion.dynamic.rise", AetherTokens.MotionDynamicRise, Num(dynamic, "rise"));
                Close("motion.dynamic.scale", AetherTokens.MotionDynamicScale, Num(dynamic, "scale"));

                EqualInt("motion.fast.constant", AetherTokens.MotionFastMs, 140);
                EqualInt("motion.slow.constant", AetherTokens.MotionSlowMs, 220);
                EqualInt("motion.reduced.constant", AetherTokens.MotionReducedMs, 0);
                Close("motion.ease.0", AetherTokens.MotionEase[0], 0.2);
                Close("motion.ease.1", AetherTokens.MotionEase[1], 0.8);
                Close("motion.ease.2", AetherTokens.MotionEase[2], 0.2);
                Close("motion.ease.3", AetherTokens.MotionEase[3], 1.0);
                Close("motion.press.scale.constant", AetherTokens.MotionPressScale, 0.98);
                EqualInt("motion.press.duration.constant", AetherTokens.MotionPressDurationMs, 80);
                Close("motion.press.releaseEase.0", AetherTokens.MotionPressReleaseEase[0], 0.22);
                Close("motion.press.releaseEase.1", AetherTokens.MotionPressReleaseEase[1], 1.4);
                Close("motion.press.releaseEase.2", AetherTokens.MotionPressReleaseEase[2], 0.42);
                Close("motion.press.releaseEase.3", AetherTokens.MotionPressReleaseEase[3], 1.0);
                EqualInt("motion.dynamic.enter.constant", AetherTokens.MotionDynamicEnterMs, 220);
                EqualInt("motion.dynamic.exit.constant", AetherTokens.MotionDynamicExitMs, 140);
                Close("motion.dynamic.enterEase.0", AetherTokens.MotionDynamicEnterEase[0], 0.2);
                Close("motion.dynamic.enterEase.1", AetherTokens.MotionDynamicEnterEase[1], 0.8);
                Close("motion.dynamic.enterEase.2", AetherTokens.MotionDynamicEnterEase[2], 0.2);
                Close("motion.dynamic.enterEase.3", AetherTokens.MotionDynamicEnterEase[3], 1.0);
                Close("motion.dynamic.exitEase.0", AetherTokens.MotionDynamicExitEase[0], 0.4);
                Close("motion.dynamic.exitEase.1", AetherTokens.MotionDynamicExitEase[1], 0.0);
                Close("motion.dynamic.exitEase.2", AetherTokens.MotionDynamicExitEase[2], 1.0);
                Close("motion.dynamic.exitEase.3", AetherTokens.MotionDynamicExitEase[3], 1.0);
                Close("motion.dynamic.rise.constant", AetherTokens.MotionDynamicRise, 8.0);
                Close("motion.dynamic.scale.constant", AetherTokens.MotionDynamicScale, 0.96);

                bool[] reductions = { false, true };
                foreach (bool reduced in reductions)
                {
                    string tag = reduced ? "reduced" : "normal";
                    int fast = reduced ? 0 : 140;
                    int slow = reduced ? 0 : 220;
                    int pressDuration = reduced ? 0 : 80;
                    int enter = reduced ? 0 : 220;
                    int exit = reduced ? 0 : 140;
                    EqualInt("motion.fastFor." + tag, AetherTokens.MotionFastMsFor(reduced), fast);
                    EqualInt("motion.slowFor." + tag, AetherTokens.MotionSlowMsFor(reduced), slow);
                    EqualInt("motion.pressDurationFor." + tag, AetherTokens.MotionPressDurationFor(reduced), pressDuration);
                    Close("motion.pressScaleFor." + tag, AetherTokens.MotionPressScaleFor(reduced), reduced ? 1.0 : 0.98);
                    EqualInt("motion.enterFor." + tag, AetherTokens.MotionEnterMsFor(reduced), enter);
                    EqualInt("motion.exitFor." + tag, AetherTokens.MotionExitMsFor(reduced), exit);
                    Close("motion.riseFor." + tag, AetherTokens.MotionDynamicRiseFor(reduced), reduced ? 0.0 : 8.0);
                    Close("motion.dynamicScaleFor." + tag, AetherTokens.MotionDynamicScaleFor(reduced), reduced ? 1.0 : 0.96);
                    EqualInt("easing.fastDuration." + tag, AetherEasing.FastDuration(reduced), fast);
                    EqualInt("easing.slowDuration." + tag, AetherEasing.SlowDuration(reduced), slow);
                    EqualInt("easing.pressDuration." + tag, AetherEasing.PressDuration(reduced), pressDuration);
                    EqualInt("easing.enterDuration." + tag, AetherEasing.EnterDuration(reduced), enter);
                    EqualInt("easing.exitDuration." + tag, AetherEasing.ExitDuration(reduced), exit);
                    Close("easing.pressScale." + tag, AetherEasing.PressScale(reduced), reduced ? 1.0 : 0.98);
                    Close("easing.enterRise." + tag, AetherEasing.EnterRise(reduced), reduced ? 0.0 : 8.0);
                    Close("easing.dynamicScale." + tag, AetherEasing.DynamicScale(reduced), reduced ? 1.0 : 0.96);
                }

                Close("easing.ease.0", AetherEasing.Ease(0f), 0.0);
                Close("easing.ease.1", AetherEasing.Ease(1f), 1.0);
                Close("easing.ease.negative", AetherEasing.Ease(-0.5f), 0.0);
                Close("easing.ease.aboveOne", AetherEasing.Ease(1.5f), 1.0);
                Close("easing.enterEase.0", AetherEasing.EnterEase(0f), 0.0);
                Close("easing.enterEase.1", AetherEasing.EnterEase(1f), 1.0);
                Close("easing.exitEase.0", AetherEasing.ExitEase(0f), 0.0);
                Close("easing.exitEase.1", AetherEasing.ExitEase(1f), 1.0);
                Close("easing.releaseEase.0", AetherEasing.ReleaseEase(0f), 0.0);
                Close("easing.releaseEase.1", AetherEasing.ReleaseEase(1f), 1.0);
                Close("easing.pressReleaseEase.alias", AetherEasing.PressReleaseEase(0.5f), AetherEasing.ReleaseEase(0.5f), 1e-6);
                Close("easing.cubicBezier.direct", AetherEasing.CubicBezier(0.2f, 0.8f, 0.2f, 1f, 0.25f), AetherEasing.Ease(0.25f), 1e-6);
                Close("easing.cubicBezier.array", AetherEasing.CubicBezier(AetherTokens.MotionEase, 0.25f), AetherEasing.Ease(0.25f), 1e-6);
                Close("easing.cubicBezier.arrayExit", AetherEasing.CubicBezier(AetherTokens.MotionDynamicExitEase, 0.4f), AetherEasing.ExitEase(0.4f), 1e-6);
                Close("easing.enterMatchesEase", AetherEasing.EnterEase(0.3f), AetherEasing.Ease(0.3f), 1e-6);

                float previous = 0f;
                bool monotonic = true;
                for (int step = 1; step <= 10; step++)
                {
                    float value = AetherEasing.Ease(step / 10f);
                    if (value < previous - 1e-5f)
                    {
                        monotonic = false;
                    }
                    previous = value;
                }
                Check("easing.ease.monotonic", monotonic);
                Check("easing.ease.acceleratesEarly", AetherEasing.Ease(0.5f) > 0.5f);
                Check("easing.exitEase.acceleratesLate", AetherEasing.ExitEase(0.5f) < 0.5f);

                bool overshoot = false;
                float maxRelease = 0f;
                for (int i = 0; i <= 100; i++)
                {
                    float value = AetherEasing.ReleaseEase(i / 100f);
                    if (value > maxRelease)
                    {
                        maxRelease = value;
                    }
                    if (value > 1.001f)
                    {
                        overshoot = true;
                    }
                }
                Check("easing.releaseEase.overshoots", overshoot);
                Check("easing.releaseEase.maxAboveOne", maxRelease > 1.001f);
                Check("easing.releaseEase.midAboveOne", AetherEasing.ReleaseEase(0.5f) > 1f);
            }

            private void TestColorUtilities()
            {
                EqualColor("color.fromHex.white", AetherColor.FromHex("#ffffff"), "#ffffff");
                EqualColor("color.fromHex.short", AetherColor.FromHex("#f0a"), "#ff00aa");
                EqualColor("color.fromHex.noHash", AetherColor.FromHex("1e6a62"), "#1e6a62");
                EqualColor("color.fromHex.upper", AetherColor.FromHex("#ABCDEF"), "#abcdef");
                EqualColor("color.fromHex.shorthandBad", AetherColor.FromHex("bad"), "#bbaadd");
                EqualColor("color.fromHex.invalid", AetherColor.FromHex("#12345"), "#000000");
                EqualColor("color.fromHex.invalidChars", AetherColor.FromHex("#xyzxyz"), "#000000");
                EqualHex("color.toHex.lower", AetherColor.ToHex(AetherColor.FromHex("#A1B2C3")), "#a1b2c3");
                Color32 c32 = AetherColor.ToColor32(AetherColor.FromHex("#245f91"));
                EqualInt("color.color32.r", c32.r, 0x24);
                EqualInt("color.color32.g", c32.g, 0x5f);
                EqualInt("color.color32.b", c32.b, 0x91);
                EqualInt("color.color32.a", c32.a, 255);
                Close("color.withAlpha.half", AetherColor.WithAlpha(AetherColor.FromHex("#ffffff"), 0.5f).a, 0.5);
                Close("color.withAlpha.clampedHigh", AetherColor.WithAlpha(AetherColor.FromHex("#ffffff"), 2f).a, 1.0);
                Close("color.withAlpha.clampedLow", AetherColor.WithAlpha(AetherColor.FromHex("#ffffff"), -1f).a, 0.0);
                EqualColor("color.mix.mid", AetherColor.Mix(AetherColor.FromHex("#000000"), AetherColor.FromHex("#ffffff"), 0.5f), "#808080");
                EqualColor("color.mix.clamped", AetherColor.Mix(AetherColor.FromHex("#000000"), AetherColor.FromHex("#ffffff"), 2f), "#ffffff");
                Color over = AetherColor.Over(AetherColor.WithAlpha(AetherColor.FromHex("#000000"), 0.5f), AetherColor.FromHex("#ffffff"));
                EqualColor("color.over.half", over, "#808080");
                Close("color.over.alpha", over.a, 1.0);
                Close("color.luminance.white", AetherColor.RelativeLuminance(AetherColor.FromHex("#ffffff")), 1.0, 1e-3);
                Close("color.luminance.black", AetherColor.RelativeLuminance(AetherColor.FromHex("#000000")), 0.0, 1e-6);
                Close("color.contrast.max", AetherColor.ContrastRatio(AetherColor.FromHex("#ffffff"), AetherColor.FromHex("#000000")), 21.0, 1e-2);
                Check("color.contrast.lightText", AetherColor.ContrastRatio(
                    AetherColor.FromHex("#202b3b"), AetherColor.FromHex("#f8fbfd")) >= 4.5f);
                Check("color.contrast.darkText", AetherColor.ContrastRatio(
                    AetherColor.FromHex("#edf3f8"), AetherColor.FromHex("#0d1219")) >= 4.5f);
            }
        }
    }
}
