// Aether UI · Unity 0.1.1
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
    /// Editor-only verification runner for the UI Toolkit component assembly
    /// (AetherUI.Components). Invoke from Tuanjie/Unity batchmode:
    /// -executeMethod Aether.UI.Tests.AetherComponentsTestRunner.Run
    /// Prints "PASSED (N checks)" on success or "FAILED ..." with details and exits non-zero.
    /// </summary>
    public static class AetherComponentsTestRunner
    {
        public static void Run()
        {
            Runner runner = new Runner();
            try
            {
                runner.RunAll();
            }
            catch (Exception ex)
            {
                Debug.LogError("FAIL: component test runner exception: " + ex);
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

            Debug.Log("Aether UI · Unity " + AetherTokens.LibraryVersion + " UI Toolkit component tests");
            Debug.Log("PASSED (" + runner.CheckCount + " checks)");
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

            public void RunAll()
            {
                TestToolkitSurfaceFallback();
                TestCardsAndContainers();
                TestBadgesAlertsProgress();
                TestButtons();
                TestSwitchesCheckboxesRadios();
                TestSlider();
                TestTextInputs();
                TestSelect();
                TestTabs();
                TestOrientation();
                TestLists();
                TestFocusHighlight();
                TestReducedMotionHighContrast();
                TestOverridesAndThemePropagation();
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

            private void EqualBool(string name, bool actual, bool expected = true)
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

            private void Close(string name, double actual, double expected, double tolerance = 1e-3)
            {
                _checks++;
                if (double.IsNaN(actual) || Math.Abs(actual - expected) > tolerance)
                {
                    _failures.Add(name + ": expected " + expected.ToString("R", CultureInfo.InvariantCulture)
                        + ", got " + actual.ToString("R", CultureInfo.InvariantCulture));
                }
            }

            private void EqualColor(string name, Color actual, string expectedHex)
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

            private void EqualColorAlpha(string name, Color actual, string expectedHex, float expectedAlpha, float tolerance = 0.01f)
            {
                EqualColor(name, actual, expectedHex);
                Close(name + ".alpha", actual.a, expectedAlpha, tolerance);
            }

            private void EqualRoleColor(string name, Color actual, AetherTheme theme, AetherColorRole role)
            {
                EqualColor(name, actual, AetherColor.ToHex(theme.Color(role)));
            }

            private void EqualRoleColorAlpha(string name, Color actual, AetherTheme theme, AetherColorRole role, float expectedAlpha)
            {
                EqualColorAlpha(name, actual, AetherColor.ToHex(theme.Color(role)), expectedAlpha);
            }

            private static Color ColorOf(VisualElement element)
            {
                return element.style.backgroundColor.value;
            }

            private static float StyleLengthValue(StyleLength length)
            {
                return length.value.value;
            }

            private static float PercentValue(StyleLength length)
            {
                return length.value.value;
            }

            // -----------------------------------------------------------------
            // Toolkit surface + backdrop blur fallback markers
            // -----------------------------------------------------------------

            private void TestToolkitSurfaceFallback()
            {
                EqualString("style.libraryVersion", AetherStyle.LibraryVersion, "0.1.1");
                EqualString("style.languageTag", AetherStyle.DesignLanguageTag, "language/v0.1.0");
                EqualBool("style.backdropBlurSupported", AetherStyle.BackdropBlurSupported, false);
                Check("style.backdropBlurNote", !string.IsNullOrEmpty(AetherStyle.BackdropBlurFallbackNote));
                Close("style.disabledOpacity", AetherStyle.DisabledOpacity, 0.55);
                Close("style.focusStroke", AetherStyle.FocusStrokeWidth, 2.0);
                Close("style.highContrastStroke", AetherStyle.HighContrastStrokeWidth, 3.0);

                AetherTheme light = AetherTheme.Light();
                AetherSurfaceApplication defaultApp = AetherStyle.ApplySurface(light.ResolveSurface());
                EqualBool("surface.default.opaqueFallback", defaultApp.OpaqueFallback, true);
                EqualBool("surface.default.translucentFill", defaultApp.TranslucentFillUsed, false);
                EqualBool("surface.default.blurFallback", defaultApp.BackdropBlurFallback, true);
                EqualBool("surface.default.blurSupported", defaultApp.BackdropBlurSupported, false);
                EqualInt("surface.default.appliedBlur", defaultApp.AppliedBlurRadius, 0);
                EqualString("surface.default.reason", defaultApp.FallbackReason, "host-backdrop-unavailable");
                Close("surface.default.fillOpacity", defaultApp.FillOpacity, 1.0);
                EqualColorAlpha("surface.default.fillColor", defaultApp.FillColor, "#ffffff", 1.0f);

                AetherTheme blurLight = light.WithBackdropBlurAvailable(true);
                AetherSurfaceResolution blurResolution = blurLight.ResolveSurface();
                EqualBool("surface.blurLight.translucent", blurResolution.Translucent, true);
                Close("surface.blurLight.fillOpacity", blurResolution.FillOpacity, 0.40);
                EqualInt("surface.blurLight.blurRadius", blurResolution.BlurRadius, 20);
                Check("surface.blurLight.needsBlur", blurResolution.NeedsBlur);
                AetherSurfaceApplication blurApp = AetherStyle.ApplySurface(blurResolution);
                Close("surface.blurLight.app.fillOpacity", blurApp.FillOpacity, 0.40);
                Close("surface.blurLight.app.fillAlpha", blurApp.FillColor.a, 0.40);
                EqualBool("surface.blurLight.app.translucentFallback", blurApp.TranslucentFillUsed, true);
                EqualBool("surface.blurLight.app.opaqueFallback", blurApp.OpaqueFallback, false);
                EqualBool("surface.blurLight.app.blurFallback", blurApp.BackdropBlurFallback, true);
                EqualInt("surface.blurLight.app.appliedBlur", blurApp.AppliedBlurRadius, 0);
                EqualString("surface.blurLight.app.reason", blurApp.FallbackReason, "ui-toolkit-no-backdrop-blur");
                EqualColor("surface.blurLight.app.surface", blurApp.SurfaceColor, "#ffffff");

                Close("surface.darkFrosted.fillOpacity",
                    blurLight.WithMode(AetherThemeMode.Dark).ResolveSurface().FillOpacity, 0.52);
                Close("surface.mica.light.fillOpacity",
                    blurLight.WithSurfaceMode(AetherSurfaceMode.Mica).ResolveSurface().FillOpacity, 0.84);
                Close("surface.mica.dark.fillOpacity",
                    blurLight.WithSurfaceMode(AetherSurfaceMode.Mica).WithMode(AetherThemeMode.Dark).ResolveSurface().FillOpacity, 0.88);
                Close("surface.ultra.light.fillOpacity",
                    blurLight.WithSurfaceMode(AetherSurfaceMode.Ultra).ResolveSurface().FillOpacity, 0.18);
                Close("surface.ultra.dark.fillOpacity",
                    blurLight.WithSurfaceMode(AetherSurfaceMode.Ultra).WithMode(AetherThemeMode.Dark).ResolveSurface().FillOpacity, 0.30);

                AetherSurfaceApplication solidApp = AetherStyle.ApplySurface(
                    blurLight.WithSurfaceMode(AetherSurfaceMode.Solid).ResolveSurface());
                EqualBool("surface.solid.opaque", solidApp.OpaqueFallback, true);
                EqualBool("surface.solid.blurFallback", solidApp.BackdropBlurFallback, false);
                EqualString("surface.solid.reason", solidApp.FallbackReason, "solid");
                Close("surface.solid.fillOpacity", solidApp.FillOpacity, 1.0);

                AetherSurfaceApplication reducedApp = AetherStyle.ApplySurface(
                    blurLight.WithReducedTransparency(true).ResolveSurface());
                EqualBool("surface.reduced.opaque", reducedApp.OpaqueFallback, true);
                EqualBool("surface.reduced.translucent", reducedApp.TranslucentFillUsed, false);
                EqualString("surface.reduced.reason", reducedApp.FallbackReason, "reduced-transparency");
                Close("surface.reduced.fillOpacity", reducedApp.FillOpacity, 1.0);

                AetherSurfaceApplication reducedLevelApp = AetherStyle.ApplySurface(
                    blurLight.WithTransparencyLevel(AetherTransparencyLevel.Reduced).ResolveSurface());
                EqualBool("surface.reducedLevel.opaque", reducedLevelApp.OpaqueFallback, true);
                EqualString("surface.reducedLevel.reason", reducedLevelApp.FallbackReason, "reduced-transparency");
                Close("surface.reducedLevel.fillOpacity", reducedLevelApp.FillOpacity, 1.0);

                AetherSurfaceApplication hcApp = AetherStyle.ApplySurface(
                    blurLight.WithHighContrast(true).ResolveSurface());
                EqualBool("surface.highContrast.opaque", hcApp.OpaqueFallback, true);
                EqualString("surface.highContrast.reason", hcApp.FallbackReason, "high-contrast");
                Close("surface.highContrast.washStart", hcApp.Resolution.WashStartOpacity, 0.0);
                Close("surface.highContrast.washMiddle", hcApp.Resolution.WashMiddleOpacity, 0.0);
                Close("surface.highContrast.washEnd", hcApp.Resolution.WashEndOpacity, 0.0);

                AetherTheme darkBlur = AetherTheme.Dark().WithBackdropBlurAvailable(true);
                AetherSurfaceApplication darkApp = AetherStyle.ApplySurface(darkBlur.ResolveSurface());
                EqualColorAlpha("surface.dark.app.fill", darkApp.FillColor,
                    AetherPalette.ResolveHex(AetherPaletteName.Default, AetherThemeMode.Dark, AetherColorRole.Surface), 0.52f);
                EqualString("surface.dark.app.reason", darkApp.FallbackReason, "ui-toolkit-no-backdrop-blur");
            }

            // -----------------------------------------------------------------
            // Cards + container switch semantics
            // -----------------------------------------------------------------

            private void TestCardsAndContainers()
            {
                AetherTheme light = AetherTheme.Light();
                AetherCard card = new AetherCard(light);
                EqualBool("card.default.containerOff", card.ContainerShellEnabled, false);
                EqualBool("card.default.visible", card.ContainerSurfaceVisible, false);
                Close("card.default.fillAlpha", card.AppliedFillColor.a, 0.0);
                EqualBool("card.default.surfaceShellVisible", card.SurfaceShellVisible, false);
                EqualInt("card.default.radius", card.AppliedRadiusPx, 24);
                EqualInt("card.default.padding", card.ContentPadding, 24);
                Close("card.default.paddingStyle", StyleLengthValue(card.style.paddingLeft), 24.0);
                EqualBool("card.default.wash", card.SurfaceWash.WashEnabled, false);
                EqualBool("card.default.blurFallback", card.BackdropBlurFallbackActive, true);
                EqualInt("card.default.appliedBlur", card.AppliedBlurRadius, 0);
                EqualString("card.default.fallbackReason", card.SurfaceApplication.FallbackReason, "host-backdrop-unavailable");

                card.SetContainerModeOverride(AetherContainerMode.On);
                EqualBool("card.localOn.container", card.ContainerShellEnabled, true);
                EqualBool("card.localOn.visible", card.ContainerSurfaceVisible, true);
                EqualRoleColorAlpha("card.localOn.fill", card.AppliedFillColor, light, AetherColorRole.Surface, 1.0f);
                EqualBool("card.localOn.wash", card.SurfaceWash.WashEnabled, true);
                EqualRoleColor("card.localOn.washTint", card.SurfaceWash.TintColor, light, AetherColorRole.Mist);
                EqualRoleColor("card.localOn.washPair", card.SurfaceWash.PairColor, light, AetherColorRole.Peach);

                card.SetColorOverride(AetherColorRole.Mist, "#112233");
                EqualColor("card.localColor.washTint", card.SurfaceWash.TintColor, "#112233");
                EqualColor("card.localColor.fill", card.AppliedFillColor, "#ffffff");
                card.ClearLocalOverrides();
                EqualBool("card.clearOverrides.container", card.ContainerShellEnabled, false);
                EqualBool("card.clearOverrides.visible", card.ContainerSurfaceVisible, false);

                AetherTheme themeOn = light.WithContainerMode(AetherContainerMode.On);
                AetherCard card2 = new AetherCard(themeOn);
                EqualBool("card.themeOn.container", card2.ContainerShellEnabled, true);
                EqualBool("card.themeOn.visible", card2.ContainerSurfaceVisible, true);
                card2.SetContainerModeOverride(AetherContainerMode.Off);
                EqualBool("card.localOff.container", card2.ContainerShellEnabled, false);
                EqualBool("card.localOff.visible", card2.ContainerSurfaceVisible, false);
                Close("card.localOff.fillAlpha", card2.AppliedFillColor.a, 0.0);
                EqualBool("card.localOff.wash", card2.SurfaceWash.WashEnabled, false);
                card2.SetContainerModeOverride(null);
                EqualBool("card.restore.container", card2.ContainerShellEnabled, true);
                EqualBool("card.restore.visible", card2.ContainerSurfaceVisible, true);

                AetherOverrides overrides = new AetherOverrides();
                overrides.WithContainerMode(AetherContainerMode.On);
                AetherCard card3 = new AetherCard(light);
                card3.SetOverrides(overrides);
                EqualBool("card.overridesOn.container", card3.ContainerShellEnabled, true);
                card3.SetContainerModeOverride(AetherContainerMode.Off);
                EqualBool("card.localBeatsOverrides.container", card3.ContainerShellEnabled, false);
                card3.SetContainerModeOverride(null);
                EqualBool("card.restoreOverrides.container", card3.ContainerShellEnabled, true);

                AetherTheme blurTheme = light.WithBackdropBlurAvailable(true);
                AetherCard cardOff = new AetherCard(blurTheme);
                AetherCard cardBlurOn = new AetherCard(blurTheme);
                cardBlurOn.SetContainerModeOverride(AetherContainerMode.On);
                EqualInt("card.container.surfaceModeUnchanged",
                    (int)cardBlurOn.ResolvedSurface.SurfaceMode, (int)cardOff.ResolvedSurface.SurfaceMode);
                Close("card.container.fillOpacityUnchanged",
                    cardBlurOn.ResolvedSurface.FillOpacity, cardOff.ResolvedSurface.FillOpacity);
                EqualInt("card.container.blurUnchanged",
                    cardBlurOn.ResolvedSurface.BlurRadius, cardOff.ResolvedSurface.BlurRadius);
                Close("card.blurOn.fillAlpha", cardBlurOn.AppliedFillColor.a, 0.40);
                EqualBool("card.blurOn.blurFallback", cardBlurOn.BackdropBlurFallbackActive, true);
                EqualInt("card.blurOn.appliedBlur", cardBlurOn.AppliedBlurRadius, 0);
                EqualString("card.blurOn.fallbackReason", cardBlurOn.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
                EqualBool("card.blurOn.wash", cardBlurOn.SurfaceWash.WashEnabled, true);

                AetherCard titled = new AetherCard("今日专注", light);
                EqualString("card.title.text", titled.TitleLabel.text, "今日专注");
                EqualBool("card.title.visible", titled.TitleLabel.style.display.value == DisplayStyle.Flex);
                Close("card.title.fontSize", titled.TitleLabel.style.fontSize.value.value, 20.0);
                EqualBool("card.title.bold", titled.TitleLabel.style.unityFontStyleAndWeight.value == FontStyle.Bold);
                Close("card.title.marginBottom", StyleLengthValue(titled.TitleLabel.style.marginBottom), 12.0);
                EqualString("card.title.emptyHidden", new AetherCard(light).TitleLabel.style.display.value.ToString(), "None");

                AetherTheme darkIce = AetherTheme.Defaults()
                    .WithMode(AetherThemeMode.Dark)
                    .WithPalette(AetherPaletteName.Ice)
                    .WithContainerMode(AetherContainerMode.On);
                AetherCard darkCard = new AetherCard(darkIce);
                EqualColor("card.darkIce.fill", darkCard.AppliedFillColor,
                    AetherPalette.ResolveHex(AetherPaletteName.Ice, AetherThemeMode.Dark, AetherColorRole.Surface));
                EqualRoleColor("card.darkIce.washTint", darkCard.SurfaceWash.TintColor, darkIce, AetherColorRole.Mist);
                darkCard.SetTintRole(AetherColorRole.Peach);
                EqualRoleColor("card.tint.washTint", darkCard.SurfaceWash.TintColor, darkIce, AetherColorRole.Peach);
                EqualRoleColor("card.tint.washPair", darkCard.SurfaceWash.PairColor, darkIce, AetherColorRole.Peach);
                darkCard.SetTintRole(AetherColorRole.Iris);
                EqualRoleColor("card.tint.irisTint", darkCard.SurfaceWash.TintColor, darkIce, AetherColorRole.Iris);
                EqualRoleColor("card.tint.irisPair", darkCard.SurfaceWash.PairColor, darkIce, AetherColorRole.Iris);

                AetherCard compact = new AetherCard(light.WithDensity(AetherDensity.Compact));
                EqualInt("card.compact.padding", compact.ContentPadding, 16);
                Close("card.compact.paddingStyle", StyleLengthValue(compact.style.paddingLeft), 16.0);
                compact.SetRadiusModeOverride(AetherRadiusMode.None);
                EqualInt("card.radiusNone", compact.AppliedRadiusPx, 0);
                Close("card.radiusNone.style", compact.style.borderTopLeftRadius.value.value, 0.0);
                compact.SetRadiusModeOverride(AetherRadiusMode.Subtle);
                EqualInt("card.radiusSubtle", compact.AppliedRadiusPx, 10);
                Close("card.radiusSubtle.style", compact.style.borderTopLeftRadius.value.value, 10.0);
                compact.SetRadiusModeOverride(AetherRadiusMode.Default);
                EqualInt("card.radiusDefault", compact.AppliedRadiusPx, 24);

                AetherCard spacious = new AetherCard(light.WithDensity(AetherDensity.Spacious));
                EqualInt("card.spacious.padding", spacious.ContentPadding, 32);

                AetherCard hcCard = new AetherCard(light.WithContainerMode(AetherContainerMode.On).WithHighContrast(true));
                EqualBool("card.hc.visible", hcCard.ContainerSurfaceVisible, true);
                EqualBool("card.hc.wash", hcCard.SurfaceWash.WashEnabled, false);
                Close("card.hc.fillAlpha", hcCard.AppliedFillColor.a, 1.0);

                AetherCard reducedCard = new AetherCard(blurTheme.WithReducedTransparency(true).WithContainerMode(AetherContainerMode.On));
                Close("card.reduced.fillAlpha", reducedCard.AppliedFillColor.a, 1.0);
                EqualString("card.reduced.reason", reducedCard.SurfaceApplication.FallbackReason, "reduced-transparency");
            }

            // -----------------------------------------------------------------
            // Badges, alerts, progress
            // -----------------------------------------------------------------

            private void TestBadgesAlertsProgress()
            {
                AetherTheme light = AetherTheme.Light();
                AetherTheme dark = AetherTheme.Dark();

                AetherBadge neutral = new AetherBadge("草稿", AetherBadgeTone.Neutral, light);
                EqualInt("badge.height", (int)neutral.style.height.value.value, 24);
                EqualInt("badge.radiusDefault", neutral.AppliedRadiusPx, 8);
                EqualRoleColorAlpha("badge.neutral.fill", neutral.AppliedFillColor, light, AetherColorRole.Surface, 1.0f);
                EqualRoleColor("badge.neutral.text", neutral.TextColor, light, AetherColorRole.Text);
                EqualString("badge.neutral.accessible", neutral.AccessibleName, "草稿");
                Close("badge.caption.size", neutral.LabelElement.style.fontSize.value.value, 12.0);
                EqualBool("badge.caption.bold", neutral.LabelElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);

                AetherBadge success = new AetherBadge("已完成", AetherBadgeTone.Success, light);
                EqualRoleColorAlpha("badge.success.fill", success.AppliedFillColor, light, AetherColorRole.SuccessSoft, 1.0f);
                EqualRoleColor("badge.success.text", success.TextColor, light, AetherColorRole.Success);
                EqualRoleColor("badge.success.washTint", success.SurfaceWash.TintColor, light, AetherColorRole.Mint);

                AetherBadge warning = new AetherBadge("即将到期", AetherBadgeTone.Warning, dark);
                EqualRoleColorAlpha("badge.warning.fill", warning.AppliedFillColor, dark, AetherColorRole.WarningSoft, 1.0f);
                EqualRoleColor("badge.warning.text", warning.TextColor, dark, AetherColorRole.Warning);

                AetherBadge danger = new AetherBadge("失败", AetherBadgeTone.Danger, light);
                EqualRoleColorAlpha("badge.danger.fill", danger.AppliedFillColor, light, AetherColorRole.DangerSoft, 1.0f);
                EqualRoleColor("badge.danger.text", danger.TextColor, light, AetherColorRole.Danger);
                danger.Tone = AetherBadgeTone.Warning;
                EqualRoleColor("badge.toneChange.text", danger.TextColor, light, AetherColorRole.Warning);
                danger.Text = "警告";
                EqualString("badge.textChange.accessible", danger.AccessibleName, "警告");

                danger.SetRadiusModeOverride(AetherRadiusMode.Subtle);
                EqualInt("badge.radiusSubtle", danger.AppliedRadiusPx, 3);
                danger.SetRadiusModeOverride(AetherRadiusMode.None);
                EqualInt("badge.radiusNone", danger.AppliedRadiusPx, 0);

                AetherBadge translucent = new AetherBadge("成功", AetherBadgeTone.Success,
                    light.WithBackdropBlurAvailable(true));
                Close("badge.translucent.fillAlpha", translucent.AppliedFillColor.a, 0.86);
                EqualBool("badge.translucent.blurFallback", translucent.BackdropBlurFallbackActive, true);

                AetherAlert alert = new AetherAlert("专注时长需在 5 到 90 分钟之间", AetherAlertTone.Info, light);
                EqualInt("alert.minHeight", (int)alert.style.minHeight.value.value, 48);
                EqualInt("alert.radius", alert.AppliedRadiusPx, 12);
                Close("alert.paddingTop", StyleLengthValue(alert.style.paddingTop), 12.0);
                Close("alert.paddingLeft", StyleLengthValue(alert.style.paddingLeft), 16.0);
                EqualRoleColorAlpha("alert.info.fill", alert.AppliedFillColor, light, AetherColorRole.Surface, 1.0f);
                EqualRoleColor("alert.info.text", alert.TextColor, light, AetherColorRole.Text);
                EqualRoleColor("alert.info.dot", alert.StatusDotColor, light, AetherColorRole.Accent);
                EqualString("alert.info.accessible", alert.AccessibleName, "专注时长需在 5 到 90 分钟之间");

                alert.Title = "输入有误";
                EqualString("alert.title.text", alert.TitleLabel.text, "输入有误");
                EqualBool("alert.title.visible", alert.TitleLabel.style.display.value == DisplayStyle.Flex);
                EqualBool("alert.title.bold", alert.TitleLabel.style.unityFontStyleAndWeight.value == FontStyle.Bold);
                EqualString("alert.title.accessible", alert.AccessibleName, "输入有误 专注时长需在 5 到 90 分钟之间");

                alert.Tone = AetherAlertTone.Success;
                EqualRoleColorAlpha("alert.success.fill", alert.AppliedFillColor, light, AetherColorRole.SuccessSoft, 1.0f);
                EqualRoleColor("alert.success.text", alert.TextColor, light, AetherColorRole.Success);
                EqualRoleColor("alert.success.dot", alert.StatusDotColor, light, AetherColorRole.Success);
                alert.Tone = AetherAlertTone.Warning;
                EqualRoleColor("alert.warning.dot", alert.StatusDotColor, light, AetherColorRole.Warning);
                alert.Tone = AetherAlertTone.Danger;
                EqualRoleColor("alert.danger.dot", alert.StatusDotColor, light, AetherColorRole.Danger);
                EqualRoleColorAlpha("alert.danger.fill", alert.AppliedFillColor, light, AetherColorRole.DangerSoft, 1.0f);
                alert.Text = "第二行\n第三行";
                EqualString("alert.multiline", alert.MessageLabel.text, "第二行\n第三行");
                EqualBool("alert.message.wrap", alert.MessageLabel.style.whiteSpace.value == WhiteSpace.Normal);

                AetherAlert translucentAlert = new AetherAlert("提示", AetherAlertTone.Success,
                    light.WithBackdropBlurAvailable(true));
                Close("alert.translucent.fillAlpha", translucentAlert.AppliedFillColor.a, 0.86);

                AetherProgress progress = new AetherProgress(light);
                EqualInt("progress.barHeight", (int)progress.style.height.value.value, 8);
                EqualInt("progress.radius", progress.AppliedRadiusPx, 4);
                Close("progress.default.value", progress.Value, 0.0);
                Close("progress.default.displayed", progress.DisplayedValue, 0.0);
                EqualColor("progress.track", progress.style.backgroundColor.value,
                    AetherColor.ToHex(AetherTokens.TrackInk(AetherThemeMode.Light)));
                EqualString("progress.accessibleName", progress.AccessibleName, "Progress");
                EqualString("progress.accessibleDesc", progress.AccessibleDescription, "0%");

                int progressEvents = 0;
                progress.ValueChanged += v => progressEvents++;
                progress.SetValueImmediate(0.5);
                Close("progress.value", progress.Value, 0.5);
                Close("progress.displayed", progress.DisplayedValue, 0.5);
                EqualInt("progress.events", progressEvents, 1);
                EqualString("progress.desc50", progress.AccessibleDescription, "50%");
                Close("progress.fillWidth", progress.FillElement.style.width.value.value, 50.0);
                EqualBool("progress.fillWidthUnit", progress.FillElement.style.width.value.unit == LengthUnit.Percent);
                EqualRoleColorAlpha("progress.fillColor", progress.FillElement.style.backgroundColor.value,
                    light, AetherColorRole.Primary, 1.0f);

                progress.SetValue(1.5);
                Close("progress.clampHigh", progress.Value, 1.0);
                progress.SetValue(-0.5);
                Close("progress.clampLow", progress.Value, 0.0);
                progress.SetValueImmediate(0.25);
                EqualInt("progress.eventsAfterImmediate", progressEvents, 4);
                progress.SetEnabled(false);
                Close("progress.disabled.opacity", progress.style.opacity.value, 0.55);
                progress.SetEnabled(true);
                Close("progress.enabled.opacity", progress.style.opacity.value, 1.0);

                AetherProgress translucentProgress = new AetherProgress(0.4,
                    light.WithBackdropBlurAvailable(true));
                Close("progress.translucent.actionAlpha", translucentProgress.FillElement.style.backgroundColor.value.a,
                    translucentProgress.ResolvedSurface.ActionOpacity);
                EqualInt("progress.translucent.blurApplied", translucentProgress.AppliedBlurRadius, 0);
                EqualBool("progress.translucent.blurFallback", translucentProgress.BackdropBlurFallbackActive, true);
                AetherProgress darkProgress = new AetherProgress(0.6, dark.WithBackdropBlurAvailable(true));
                EqualColor("progress.dark.track", darkProgress.style.backgroundColor.value,
                    AetherColor.ToHex(AetherTokens.TrackInk(AetherThemeMode.Dark)));
            }

            // -----------------------------------------------------------------
            // Button
            // -----------------------------------------------------------------

            private void TestButtons()
            {
                AetherTheme light = AetherTheme.Light();
                AetherTheme dark = AetherTheme.Dark();

                AetherButton secondary = new AetherButton("保存偏好", AetherButtonVariant.Secondary, light);
                EqualString("button.text", secondary.Text, "保存偏好");
                EqualString("button.label.text", secondary.LabelElement.text, "保存偏好");
                EqualInt("button.height", (int)secondary.style.height.value.value, 40);
                EqualInt("button.radius", secondary.EffectiveRadiusPx, 12);
                EqualBool("button.focusable", secondary.focusable, true);
                EqualInt("button.tabIndex", secondary.tabIndex, 0);
                EqualString("button.accessibleName", secondary.AccessibleName, "保存偏好");
                EqualString("button.accessibleDesc", secondary.AccessibleDescription, "Aether secondary button");
                EqualRoleColorAlpha("button.secondary.fill", secondary.BackgroundColor, light, AetherColorRole.Surface, 1.0f);
                EqualRoleColor("button.secondary.text", secondary.TextColor, light, AetherColorRole.Text);
                EqualRoleColor("button.secondary.focusAllowed", secondary.FocusAccent, light, AetherColorRole.Primary);
                EqualInt("button.transitionMs", secondary.EffectiveTransitionMs, 140);
                EqualBool("button.ring.placement", secondary.FocusRing.Placement == AetherFocusPlacement.Outside);
                EqualBool("button.ring.ignorePicking", secondary.FocusRing.pickingMode == PickingMode.Ignore);
                EqualBool("button.ring.meshGenerator", secondary.FocusRing.HasMeshGenerator);
                EqualBool("button.ring.hiddenByDefault", secondary.FocusRing.FocusVisible == false);

                AetherButton primary = new AetherButton("开始专注", AetherButtonVariant.Primary, light);
                EqualRoleColorAlpha("button.primary.fill", primary.BackgroundColor, light, AetherColorRole.Primary, 1.0f);
                EqualRoleColor("button.primary.text", primary.TextColor, light, AetherColorRole.OnPrimary);
                EqualColor("button.primary.focusAccent", primary.FocusAccent, AetherColor.ToHex(light.Color(AetherColorRole.OnPrimary)));
                Close("button.primary.focusAccentAlpha", primary.FocusAccent.a, 0.95);
                EqualBool("button.primary.focusAdaptive",
                    primary.FocusAccent.a > 0.9f && AetherColor.RelativeLuminance(light.Color(AetherColorRole.Primary)) < 0.5f);
                primary.SetHovered(true);
                EqualBool("button.primary.hovered", primary.IsHovered, true);
                Color hoverFill = primary.BackgroundColor;
                Check("button.primary.hoverLightens",
                    AetherColor.RelativeLuminance(hoverFill) > AetherColor.RelativeLuminance(light.Color(AetherColorRole.Primary)) - 1e-6f);
                primary.SetPressed(true);
                EqualBool("button.primary.pressed", primary.IsPressed, true);
                Close("button.primary.pressScale", primary.CurrentPressScale, 0.98);
                Close("button.primary.pressTarget", primary.PressScaleTarget, 0.98);
                Check("button.primary.pressedDarkens",
                    AetherColor.RelativeLuminance(primary.BackgroundColor) <= AetherColor.RelativeLuminance(hoverFill));
                primary.SetPressed(false);
                EqualBool("button.primary.released", primary.IsPressed, false);
                Close("button.primary.releaseScaleUnattached", primary.CurrentPressScale, 1.0);
                primary.SetHovered(false);

                int clicks = 0;
                primary.Clicked += b => clicks++;
                primary.PerformClick();
                EqualInt("button.click", clicks, 1);
                primary.SetEnabled(false);
                primary.PerformClick();
                EqualInt("button.disabledClickIgnored", clicks, 1);
                Close("button.disabled.opacity", primary.style.opacity.value, 0.55);
                primary.SetShowFocusRing(true);
                EqualBool("button.disabled.ringHidden", primary.FocusRing.FocusVisible, false);
                primary.SetEnabled(true);
                EqualBool("button.enabled.ringVisible", primary.FocusRing.FocusVisible, true);
                EqualBool("button.ring.visibleFlag", primary.IsFocusRingVisible, true);
                EqualBool("button.ring.meshedRadius",
                    primary.FocusRing.MeshedRadiusPx == primary.EffectiveRadiusPx + 2);
                Close("button.ring.stroke", primary.FocusRing.StrokeWidth, 2.0);

                AetherButton dangerLight = new AetherButton("删除记录", AetherButtonVariant.Danger, light);
                EqualRoleColorAlpha("button.danger.fill", dangerLight.BackgroundColor, light, AetherColorRole.Danger, 1.0f);
                EqualRoleColor("button.danger.text", dangerLight.TextColor, light, AetherColorRole.OnDanger);
                EqualRoleColorAlpha("button.danger.focusAccent", dangerLight.FocusAccent, light,
                    AetherColorRole.OnDanger, 0.95f);
                EqualBool("button.danger.focusAdaptiveDarkFill",
                    AetherColor.RelativeLuminance(light.Color(AetherColorRole.Danger)) < 0.5f);

                AetherButton primaryDark = new AetherButton("开始", AetherButtonVariant.Primary, dark);
                EqualRoleColorAlpha("button.darkPrimary.fill", primaryDark.BackgroundColor, dark,
                    AetherColorRole.Primary, 1.0f);
                Close("button.darkPrimary.focusAccentAlpha", primaryDark.FocusAccent.a, 0.55);
                EqualColor("button.darkPrimary.focusAccentHex", primaryDark.FocusAccent,
                    AetherColor.ToHex(dark.Color(AetherColorRole.OnPrimary)));
                Check("button.darkPrimary.lightFill", AetherColor.RelativeLuminance(dark.Color(AetherColorRole.Primary)) > 0.5f);

                AetherButton ghost = new AetherButton("取消", AetherButtonVariant.Ghost, light);
                EqualBool("button.ghost.idleHidden", ghost.SurfaceShellVisible, false);
                Close("button.ghost.idleAlpha", ghost.AppliedFillColor.a, 0.0);
                EqualRoleColor("button.ghost.text", ghost.TextColor, light, AetherColorRole.Primary);
                EqualRoleColorAlpha("button.ghost.focus", ghost.FocusAccent, light, AetherColorRole.Primary, 1.0f);
                ghost.SetHovered(true);
                EqualBool("button.ghost.hoverVisible", ghost.SurfaceShellVisible, true);
                EqualRoleColorAlpha("button.ghost.hoverFill", ghost.BackgroundColor, light, AetherColorRole.Mist, 0.08f);
                ghost.SetHovered(false);

                AetherButton soft = new AetherButton("次强调", AetherButtonVariant.Soft, light);
                EqualRoleColor("button.soft.text", soft.TextColor, light, AetherColorRole.Primary);
                Check("button.soft.fillHasPrimaryTint", soft.BackgroundColor.a >= 0.999f);
                Check("button.soft.fillDiffersFromSurface",
                    AetherColor.ToHex(soft.BackgroundColor) != AetherColor.ToHex(light.Color(AetherColorRole.Surface)));
                EqualRoleColor("button.soft.focus", soft.FocusAccent, light, AetherColorRole.Primary);

                AetherButton icon = new AetherButton("A", AetherButtonVariant.Icon, light);
                EqualInt("button.icon.width", (int)icon.style.width.value.value, 40);
                Close("button.icon.paddingLeft", StyleLengthValue(icon.style.paddingLeft), 0.0);
                EqualRoleColor("button.icon.text", icon.TextColor, light, AetherColorRole.Text);
                EqualBool("button.icon.idleHidden", icon.SurfaceShellVisible, false);

                AetherButton darkSecondary = new AetherButton("设置", AetherButtonVariant.Secondary, dark);
                EqualRoleColorAlpha("button.darkSecondary.fill", darkSecondary.BackgroundColor,
                    dark, AetherColorRole.Surface, 1.0f);
                EqualRoleColor("button.darkSecondary.text", darkSecondary.TextColor, dark, AetherColorRole.Text);

                AetherButton translucentPrimary = new AetherButton("确认", AetherButtonVariant.Primary,
                    light.WithBackdropBlurAvailable(true));
                EqualRoleColorAlpha("button.translucent.actionAlpha", translucentPrimary.BackgroundColor,
                    light, AetherColorRole.Primary, translucentPrimary.ResolvedSurface.ActionOpacity);
                EqualBool("button.translucent.blurFallback", translucentPrimary.BackdropBlurFallbackActive, true);
                EqualInt("button.translucent.appliedBlur", translucentPrimary.AppliedBlurRadius, 0);

                AetherButton compact = new AetherButton("小", AetherButtonVariant.Secondary,
                    light.WithDensity(AetherDensity.Compact));
                EqualInt("button.compact.height", (int)compact.style.height.value.value, 36);
                AetherButton spacious = new AetherButton("大", AetherButtonVariant.Secondary,
                    light.WithDensity(AetherDensity.Spacious));
                EqualInt("button.spacious.height", (int)spacious.style.height.value.value, 44);

                AetherButton roundedNone = new AetherButton("直角", AetherButtonVariant.Secondary,
                    light.WithRadiusMode(AetherRadiusMode.None));
                EqualInt("button.radiusNone", roundedNone.EffectiveRadiusPx, 0);
                EqualInt("button.radiusNone.ring", roundedNone.FocusRing.MeshedRadiusPx, 2);

                AetherButton reduced = new AetherButton("静", AetherButtonVariant.Primary,
                    light.WithReducedMotion(true));
                EqualInt("button.reduced.transitionMs", reduced.EffectiveTransitionMs, 0);
                reduced.SetPressed(true);
                Close("button.reduced.pressScale", reduced.CurrentPressScale, 1.0);
                Close("button.reduced.pressScaleProp", reduced.PressScale, 1.0);

                AetherButton hcButton = new AetherButton("高对比", AetherButtonVariant.Primary,
                    light.WithHighContrast(true));
                hcButton.SetShowFocusRing(true);
                EqualBool("button.hc.ringHighContrast", hcButton.FocusRing.HighContrast, true);
                Close("button.hc.ringStroke", hcButton.FocusRing.StrokeWidth, 3.0);
                EqualRoleColorAlpha("button.hc.fill", hcButton.BackgroundColor, light.WithHighContrast(true),
                    AetherColorRole.Primary, 1.0f);

                AetherButton colorOverride = new AetherButton("覆盖", AetherButtonVariant.Primary, light);
                colorOverride.SetColorOverride(AetherColorRole.Primary, "#ff0000");
                EqualColor("button.localColor.fill", colorOverride.BackgroundColor, "#ff0000");
                colorOverride.Variant = AetherButtonVariant.Secondary;
                EqualRoleColorAlpha("button.variantChange.fill", colorOverride.BackgroundColor,
                    light, AetherColorRole.Surface, 1.0f);
            }

            // -----------------------------------------------------------------
            // Switch / checkbox / radio group
            // -----------------------------------------------------------------

            private void TestSwitchesCheckboxesRadios()
            {
                AetherTheme light = AetherTheme.Light();
                AetherTheme dark = AetherTheme.Dark();

                AetherSwitch sw = new AetherSwitch(light);
                EqualBool("switch.default.unchecked", sw.IsChecked, false);
                Close("switch.default.progress", sw.KnobProgress, 0.0);
                EqualInt("switch.width", (int)sw.style.width.value.value, 44);
                EqualInt("switch.height", (int)sw.style.height.value.value, 24);
                EqualInt("switch.radius", sw.EffectiveRadiusPx, 8);
                Close("switch.knob.leftOff", StyleLengthValue(sw.KnobElement.style.left), 3.0);
                EqualColor("switch.off.track", sw.TrackColor, AetherColor.ToHex(AetherTokens.TrackInk(AetherThemeMode.Light)));
                EqualRoleColorAlpha("switch.off.knob", sw.KnobColor, light, AetherColorRole.Surface, 1.0f);
                EqualRoleColor("switch.off.focus", sw.FocusAccent, light, AetherColorRole.Primary);
                EqualBool("switch.focusable", sw.focusable, true);
                EqualInt("switch.tabIndex", sw.tabIndex, 0);
                EqualString("switch.accessibleName", sw.AccessibleName, "Switch");
                EqualString("switch.accessibleDescOff", sw.AccessibleDescription, "Off");
                EqualBool("switch.ring.inside", sw.FocusRing.Placement == AetherFocusPlacement.Inside);

                int switchEvents = 0;
                sw.CheckedChanged += v => switchEvents++;
                sw.SetChecked(true, false);
                EqualBool("switch.checked", sw.IsChecked, true);
                Close("switch.checked.progress", sw.KnobProgress, 1.0);
                Close("switch.knob.leftOn", StyleLengthValue(sw.KnobElement.style.left), 23.0);
                EqualRoleColorAlpha("switch.on.track", sw.TrackColor, light, AetherColorRole.Primary, 1.0f);
                EqualRoleColorAlpha("switch.on.knob", sw.KnobColor, light, AetherColorRole.OnPrimary, 1.0f);
                EqualColor("switch.on.focusHex", sw.FocusAccent, AetherColor.ToHex(light.Color(AetherColorRole.OnPrimary)));
                Close("switch.on.focusAlpha", sw.FocusAccent.a, 0.95);
                EqualString("switch.accessibleDescOn", sw.AccessibleDescription, "On");
                EqualInt("switch.events", switchEvents, 1);
                sw.Toggle();
                EqualBool("switch.toggled", sw.IsChecked, false);
                EqualInt("switch.eventsToggle", switchEvents, 2);
                sw.SetKnobProgress(0.5f);
                Close("switch.progressHalf", sw.KnobProgress, 0.5);
                Close("switch.knob.leftHalf", StyleLengthValue(sw.KnobElement.style.left), 13.0);
                sw.SetShowFocusRing(true);
                EqualBool("switch.ring.visible", sw.FocusRing.FocusVisible, true);
                EqualBool("switch.ring.visibleFlag", sw.IsFocusRingVisible, true);
                sw.SetEnabled(false);
                Close("switch.disabled.opacity", sw.style.opacity.value, 0.55);
                EqualBool("switch.disabled.ringHidden", sw.FocusRing.FocusVisible, false);
                sw.SetEnabled(true);

                AetherSwitch swDark = new AetherSwitch(dark, true);
                EqualRoleColorAlpha("switch.dark.on.knob", swDark.KnobColor, dark, AetherColorRole.OnPrimary, 1.0f);
                EqualRoleColorAlpha("switch.dark.on.track", swDark.TrackColor, dark, AetherColorRole.Primary, 1.0f);
                Close("switch.dark.on.focusAlpha", swDark.FocusAccent.a, 0.55);
                AetherSwitch swReduced = new AetherSwitch(light.WithReducedMotion(true), true);
                swReduced.SetKnobProgress(0.2f);
                swReduced.SetChecked(false, true);
                Close("switch.reduced.immediate", swReduced.KnobProgress, 0.0);
                AetherSwitch swNone = new AetherSwitch(light.WithRadiusMode(AetherRadiusMode.None));
                EqualInt("switch.radiusNone", swNone.EffectiveRadiusPx, 0);
                AetherSwitch swSubtle = new AetherSwitch(light.WithRadiusMode(AetherRadiusMode.Subtle));
                EqualInt("switch.radiusSubtle", swSubtle.EffectiveRadiusPx, 3);

                AetherCheckbox check = new AetherCheckbox(light, "记住选择", false);
                EqualInt("checkbox.boxSize", (int)check.BoxElement.style.width.value.value, 20);
                EqualInt("checkbox.radius", check.EffectiveRadiusPx, 8);
                EqualBool("checkbox.default.unchecked", check.IsChecked, false);
                Close("checkbox.default.progress", check.CheckProgress, 0.0);
                EqualColor("checkbox.off.box", check.BoxColor, AetherColor.ToHex(AetherTokens.TrackInk(AetherThemeMode.Light)));
                EqualRoleColorAlpha("checkbox.mark.color", check.MarkColor, light, AetherColorRole.OnPrimary, 1.0f);
                EqualRoleColor("checkbox.focus.off", check.FocusAccent, light, AetherColorRole.Primary);
                EqualString("checkbox.accessibleName", check.AccessibleName, "记住选择");
                EqualString("checkbox.accessibleDesc", check.AccessibleDescription, "Unchecked");
                EqualBool("checkbox.ring.inside", check.FocusRing.Placement == AetherFocusPlacement.Inside);

                int checkEvents = 0;
                check.CheckedChanged += v => checkEvents++;
                check.Toggle();
                EqualBool("checkbox.toggled", check.IsChecked, true);
                Close("checkbox.toggled.progress", check.CheckProgress, 1.0);
                EqualRoleColorAlpha("checkbox.on.box", check.BoxColor, light, AetherColorRole.Primary, 1.0f);
                EqualString("checkbox.checked.desc", check.AccessibleDescription, "Checked");
                EqualInt("checkbox.events", checkEvents, 1);
                EqualColor("checkbox.on.focusHex", check.FocusAccent, AetherColor.ToHex(light.Color(AetherColorRole.OnPrimary)));
                Close("checkbox.on.focusAlpha", check.FocusAccent.a, 0.95);
                check.SetIndeterminate(true);
                EqualBool("checkbox.indeterminate", check.IsIndeterminate, true);
                EqualBool("checkbox.indeterminate.unchecked", check.IsChecked, false);
                Close("checkbox.indeterminate.progress", check.CheckProgress, 1.0);
                EqualString("checkbox.indeterminate.desc", check.AccessibleDescription, "Indeterminate");
                check.Toggle();
                EqualBool("checkbox.indeterminate.togglesChecked", check.IsChecked, true);
                EqualBool("checkbox.indeterminate.cleared", check.IsIndeterminate, false);
                check.SetShowFocusRing(true);
                EqualBool("checkbox.ring.visible", check.FocusRing.FocusVisible, true);
                check.SetHovered(true);
                EqualBool("checkbox.hovered", check.IsHovered, true);
                check.SetEnabled(false);
                Close("checkbox.disabled.opacity", check.style.opacity.value, 0.55);
                EqualBool("checkbox.disabled.ringHidden", check.FocusRing.FocusVisible, false);
                check.SetEnabled(true);
                check.SetCheckedImmediate(false);
                EqualBool("checkbox.immediate.unchecked", check.IsChecked, false);

                AetherCheckbox checkDark = new AetherCheckbox(dark, "深色复选", true);
                EqualRoleColorAlpha("checkbox.dark.on.box", checkDark.BoxColor, dark, AetherColorRole.Primary, 1.0f);
                Close("checkbox.dark.on.focusAlpha", checkDark.FocusAccent.a, 0.55);
                AetherCheckbox checkNone = new AetherCheckbox(light.WithRadiusMode(AetherRadiusMode.None), "无圆角", false);
                EqualInt("checkbox.radiusNone", checkNone.EffectiveRadiusPx, 0);
                AetherCheckbox checkSubtle = new AetherCheckbox(light.WithRadiusMode(AetherRadiusMode.Subtle), "小圆角", false);
                EqualInt("checkbox.radiusSubtle", checkSubtle.EffectiveRadiusPx, 3);

                AetherRadioGroup group = new AetherRadioGroup();
                AetherRadio radio0 = new AetherRadio(light, "5 分钟", false);
                AetherRadio radio1 = new AetherRadio(light, "10 分钟", false);
                AetherRadio radio2 = new AetherRadio(light, "15 分钟", false);
                group.Add(radio0);
                group.Add(radio1);
                group.Add(radio2);
                EqualInt("radioGroup.count", group.Radios.Count, 3);
                EqualInt("radioGroup.defaultSelected", group.SelectedIndex, -1);

                int radioEvents = 0;
                radio0.SelectionChanged += v => radioEvents++;
                radio0.Select();
                EqualBool("radio0.selected", radio0.IsSelected, true);
                Close("radio0.progress", radio0.SelectionProgress, 1.0);
                EqualInt("radioGroup.selectedIndex0", group.SelectedIndex, 0);
                EqualBool("radioGroup.selectedRadio0", group.SelectedRadio == radio0);
                EqualRoleColorAlpha("radio.on.box", radio0.BoxColor, light, AetherColorRole.Primary, 1.0f);
                Close("radio.on.dotOpacity", radio0.DotElement.style.opacity.value, 1.0);
                EqualRoleColor("radio.on.dot", radio0.DotColor, light, AetherColorRole.OnPrimary);
                EqualColor("radio.on.focusHex", radio0.FocusAccent, AetherColor.ToHex(light.Color(AetherColorRole.OnPrimary)));
                Close("radio.on.focusAlpha", radio0.FocusAccent.a, 0.95);
                EqualString("radio.accessibleName", radio0.AccessibleName, "5 分钟");
                EqualString("radio.accessibleDesc", radio0.AccessibleDescription, "Selected");
                EqualInt("radio.radius.default", radio0.EffectiveRadiusPx, 10);
                EqualBool("radio.ring.inside", radio0.FocusRing.Placement == AetherFocusPlacement.Inside);

                radio1.Select();
                EqualBool("radio1.selected", radio1.IsSelected, true);
                EqualBool("radio0.clearedByGroup", radio0.IsSelected, false);
                EqualInt("radioGroup.selectedIndex1", group.SelectedIndex, 1);
                EqualBool("radioGroup.selectedRadio1", group.SelectedRadio == radio1);
                Close("radio0.clearedProgress", radio0.SelectionProgress, 0.0);
                EqualColor("radio0.off.box", radio0.BoxColor, AetherColor.ToHex(AetherTokens.TrackInk(AetherThemeMode.Light)));
                EqualRoleColor("radio0.off.focus", radio0.FocusAccent, light, AetherColorRole.Primary);
                Close("radio0.off.dotOpacity", radio0.DotElement.style.opacity.value, 0.0);
                EqualString("radio0.off.desc", radio0.AccessibleDescription, "Not selected");
                EqualInt("radio.events", radioEvents, 1);

                radio2.SetSelectedImmediate(true);
                EqualInt("radioGroup.selectedIndex2", group.SelectedIndex, 2);
                EqualBool("radio1.clearedImmediate", radio1.IsSelected, false);

                radio2.SetShowFocusRing(true);
                EqualBool("radio.ring.visible", radio2.FocusRing.FocusVisible, true);
                radio2.SetEnabled(false);
                Close("radio.disabled.opacity", radio2.style.opacity.value, 0.55);
                EqualBool("radio.disabled.ringHidden", radio2.FocusRing.FocusVisible, false);
                radio2.SetEnabled(true);

                AetherRadio darkRadio = new AetherRadio(dark, "深色单选", true);
                EqualRoleColorAlpha("radio.dark.on.box", darkRadio.BoxColor, dark, AetherColorRole.Primary, 1.0f);
                Close("radio.dark.on.focusAlpha", darkRadio.FocusAccent.a, 0.55);
                AetherRadio noneRadio = new AetherRadio(light.WithRadiusMode(AetherRadiusMode.None), "直角", false);
                EqualInt("radio.radiusNone", noneRadio.EffectiveRadiusPx, 0);
                AetherRadio subtleRadio = new AetherRadio(light.WithRadiusMode(AetherRadiusMode.Subtle), "小圆角", false);
                EqualInt("radio.radiusSubtle", subtleRadio.EffectiveRadiusPx, 10);

                group.Remove(radio1);
                EqualInt("radioGroup.remove", group.Radios.Count, 2);
                AetherRadioGroup movedGroup = new AetherRadioGroup();
                movedGroup.Add(radio0);
                radio0.SetSelectedImmediate(true);
                EqualInt("radioGroup.move.count", group.Radios.Count, 1);
                EqualBool("radioGroup.move.selected", group.SelectedRadio == radio2 && movedGroup.SelectedRadio == radio0);
            }

            // -----------------------------------------------------------------
            // Slider
            // -----------------------------------------------------------------

            private void TestSlider()
            {
                AetherTheme light = AetherTheme.Light();
                AetherSlider slider = new AetherSlider(light);
                EqualBool("slider.focusable", slider.focusable, true);
                EqualInt("slider.tabIndex", slider.tabIndex, 0);
                Close("slider.default.min", slider.Min, 0.0);
                Close("slider.default.max", slider.Max, 100.0);
                Close("slider.default.step", slider.Step, 1.0);
                Close("slider.default.value", slider.Value, 0.0);
                Close("slider.default.fraction", slider.Fraction, 0.0);
                EqualInt("slider.trackRadius", slider.TrackRadiusPx, 3);
                EqualInt("slider.thumbRadius", slider.ThumbRadiusPx, 7);
                EqualColor("slider.track", slider.TrackColor, AetherColor.ToHex(AetherTokens.TrackInk(AetherThemeMode.Light)));
                EqualRoleColorAlpha("slider.fill", slider.FillColor, light, AetherColorRole.Primary, 1.0f);
                EqualRoleColorAlpha("slider.thumb", slider.ThumbColor, light, AetherColorRole.Primary, 1.0f);
                EqualBool("slider.ring.inside", slider.FocusRing.Placement == AetherFocusPlacement.Inside);
                EqualString("slider.accessibleName", slider.AccessibleName, "Slider");
                EqualBool("slider.accessibleDesc", !string.IsNullOrEmpty(slider.AccessibleDescription));
                Close("slider.scale.idle", slider.ThumbScale, 1.0);

                int sliderEvents = 0;
                slider.ValueChanged += v => sliderEvents++;
                slider.SetValueImmediate(50);
                Close("slider.value50", slider.Value, 50.0);
                Close("slider.fraction50", slider.Fraction, 0.5);
                Close("slider.fillWidth50", PercentValue(slider.FillElement.style.width), 50.0);
                EqualBool("slider.fillWidthUnit", slider.FillElement.style.width.value.unit == LengthUnit.Percent);
                EqualInt("slider.events", sliderEvents, 1);

                slider.UpdateThumbForWidth(214f);
                Close("slider.thumbLeftHalf", StyleLengthValue(slider.ThumbElement.style.left), 100.0);
                Close("slider.computeThumbLeft", slider.ComputeThumbLeft(114f), 50.0);
                slider.SetValueImmediate(100);
                slider.UpdateThumbForWidth(214f);
                Close("slider.thumbLeftMax", StyleLengthValue(slider.ThumbElement.style.left), 200.0);
                slider.SetValueImmediate(0);
                slider.UpdateThumbForWidth(214f);
                Close("slider.thumbLeftMin", StyleLengthValue(slider.ThumbElement.style.left), 0.0);

                slider.SetStep(5);
                slider.SetValue(42.3, false);
                Close("slider.snap", slider.Value, 40.0);
                Close("slider.snapFraction", slider.Fraction, 0.4);
                slider.SetRange(-10, 10);
                Close("slider.range.valueClamped", slider.Value, 10.0);
                slider.SetValue(0, false);
                Close("slider.range.zeroFraction", slider.Fraction, 0.5);
                slider.SetRange(0, 100);
                slider.SetStep(1);
                slider.SetValue(120, false);
                Close("slider.clampHigh", slider.Value, 100.0);
                slider.SetValue(-5, false);
                Close("slider.clampLow", slider.Value, 0.0);

                slider.SetValue(50, true);
                Close("slider.unattachedAnimationImmediate", slider.DisplayedValue, 50.0);

                slider.SetShowFocusRing(true);
                EqualBool("slider.ring.visible", slider.FocusRing.FocusVisible, true);
                EqualColor("slider.focusAccentHex", slider.FocusAccent,
                    AetherColor.ToHex(light.Color(AetherColorRole.OnPrimary)));
                Close("slider.focusAccentLightFillAlpha", slider.FocusAccent.a, 0.95);

                slider.SetDragging(true);
                Close("slider.dragging.thumbScale", slider.ThumbScale, 1.1);
                slider.SetDragging(false);
                Close("slider.released.thumbScale", slider.ThumbScale, 1.0);

                slider.SetEnabled(false);
                Close("slider.disabled.opacity", slider.style.opacity.value, 0.55);
                EqualBool("slider.disabled.ringHidden", slider.FocusRing.FocusVisible, false);
                slider.SetEnabled(true);

                AetherSlider darkThemeSlider = new AetherSlider(AetherTheme.Dark().WithBackdropBlurAvailable(true));
                EqualRoleColorAlpha("slider.dark.fill", darkThemeSlider.FillColor,
                    AetherTheme.Dark(), AetherColorRole.Primary, darkThemeSlider.ResolvedSurface.ActionOpacity);
                EqualBool("slider.dark.blurFallback", darkThemeSlider.BackdropBlurFallbackActive, true);

                AetherSlider subtleSlider = new AetherSlider(light.WithRadiusMode(AetherRadiusMode.Subtle));
                EqualInt("slider.subtle.trackRadius", subtleSlider.TrackRadiusPx, 3);
                EqualInt("slider.subtle.thumbRadius", subtleSlider.ThumbRadiusPx, 3);
                AetherSlider noneSlider = new AetherSlider(light.WithRadiusMode(AetherRadiusMode.None));
                EqualInt("slider.none.trackRadius", noneSlider.TrackRadiusPx, 0);
                EqualInt("slider.none.thumbRadius", noneSlider.ThumbRadiusPx, 0);

                AetherSlider reducedSlider = new AetherSlider(light.WithReducedMotion(true));
                reducedSlider.SetDragging(true);
                Close("slider.reduced.thumbScale", reducedSlider.ThumbScale, 1.0);
                reducedSlider.SetDragging(false);

                AetherSlider reversedRange = new AetherSlider(10, 0, 5, 1, light);
                Close("slider.reversedRange.maxNormalized", reversedRange.Max, 11.0);
                Close("slider.reversedRange.value", reversedRange.Value, 10.0);
            }

            // -----------------------------------------------------------------
            // Text field and text area
            // -----------------------------------------------------------------

            private void TestTextInputs()
            {
                AetherTheme light = AetherTheme.Light();
                AetherTheme dark = AetherTheme.Dark();

                AetherTextField field = new AetherTextField("请输入专注目标", light);
                EqualInt("textField.height", (int)field.style.height.value.value, 40);
                EqualInt("textField.radiusPill", field.EffectiveRadiusPx, 20);
                EqualRoleColorAlpha("textField.fill", field.AppliedFillColor, light, AetherColorRole.Surface, 1.0f);
                EqualRoleColor("textField.textColor", field.TextColor, light, AetherColorRole.Text);
                EqualRoleColor("textField.placeholderColor", field.PlaceholderColor, light, AetherColorRole.Muted);
                EqualRoleColor("textField.focus", field.FocusAccent, light, AetherColorRole.Primary);
                EqualBool("textField.ring.inside", field.FocusRing.Placement == AetherFocusPlacement.Inside);
                EqualBool("textField.placeholder.visible", field.PlaceholderElement.style.display.value == DisplayStyle.Flex);
                EqualString("textField.placeholder.text", field.PlaceholderElement.text, "请输入专注目标");
                EqualBool("textField.placeholder.ignorePicking", field.PlaceholderElement.pickingMode == PickingMode.Ignore);
                EqualBool("textField.field.singleLine", field.FieldElement.multiline == false);
                EqualString("textField.value.empty", field.Value, "");
                EqualString("textField.accessibleName", field.AccessibleName, "Text field");
                EqualString("textField.accessibleDesc", field.AccessibleDescription, "请输入专注目标");

                int fieldEvents = 0;
                string lastFieldValue = "";
                field.ValueChanged += v =>
                {
                    fieldEvents++;
                    lastFieldValue = v;
                };
                field.SetValue("45");
                EqualString("textField.value.set", field.Value, "45");
                EqualString("textField.text.alias", field.Text, "45");
                EqualInt("textField.events", fieldEvents, 1);
                EqualString("textField.events.value", lastFieldValue, "45");
                EqualBool("textField.placeholder.hiddenWithValue",
                    field.PlaceholderElement.style.display.value == DisplayStyle.None);
                field.SetValueWithoutNotify("abc");
                EqualString("textField.value.withoutNotify", field.Value, "abc");
                EqualInt("textField.events.withoutNotify", fieldEvents, 1);

                field.Invalid = true;
                EqualBool("textField.invalid", field.IsInvalid, true);
                EqualRoleColorAlpha("textField.invalid.fill", field.AppliedFillColor, light,
                    AetherColorRole.DangerSoft, 1.0f);
                EqualRoleColor("textField.invalid.text", field.TextColor, light, AetherColorRole.Danger);
                EqualRoleColor("textField.invalid.focus", field.FocusAccent, light, AetherColorRole.Danger);
                EqualString("textField.invalid.desc", field.AccessibleDescription, "Invalid input");
                field.SetShowFocusRing(true);
                EqualBool("textField.invalid.ringVisible", field.FocusRing.FocusVisible, true);
                EqualColor("textField.invalid.ringAccent", field.FocusRing.Accent,
                    AetherColor.ToHex(light.Color(AetherColorRole.Danger)));
                EqualBool("textField.invalid.ringMeshed", field.FocusRing.MeshedRadiusPx == 20 - 2);
                field.Invalid = false;
                EqualString("textField.valid.descReset", field.AccessibleDescription, "");
                EqualRoleColor("textField.valid.focus", field.FocusAccent, light, AetherColorRole.Primary);
                EqualColor("textField.valid.ringAccent", field.FocusRing.Accent,
                    AetherColor.ToHex(light.Color(AetherColorRole.Primary)));
                EqualRoleColorAlpha("textField.valid.fill", field.AppliedFillColor, light, AetherColorRole.Surface, 1.0f);

                field.ReadOnly = true;
                EqualBool("textField.readOnly.set", field.FieldElement.isReadOnly, true);
                field.ReadOnly = false;
                EqualBool("textField.readOnly.clear", field.FieldElement.isReadOnly, false);

                field.SetEnabled(false);
                Close("textField.disabled.opacity", field.style.opacity.value, 0.55);
                EqualBool("textField.disabled.field", field.FieldElement.enabledSelf, false);
                EqualBool("textField.disabled.ringHidden", field.FocusRing.FocusVisible, false);
                field.SetEnabled(true);
                EqualBool("textField.enabled.field", field.FieldElement.enabledSelf, true);

                AetherTextField subtleField = new AetherTextField("小", light.WithRadiusMode(AetherRadiusMode.Subtle));
                EqualInt("textField.radiusSubtle", subtleField.EffectiveRadiusPx, 6);
                AetherTextField noneField = new AetherTextField("直", light.WithRadiusMode(AetherRadiusMode.None));
                EqualInt("textField.radiusNone", noneField.EffectiveRadiusPx, 0);
                AetherTextField compactField = new AetherTextField("紧凑", light.WithDensity(AetherDensity.Compact));
                EqualInt("textField.compact.height", (int)compactField.style.height.value.value, 36);
                EqualInt("textField.compact.pill", compactField.EffectiveRadiusPx, 18);
                AetherTextField spaciousField = new AetherTextField("宽松", light.WithDensity(AetherDensity.Spacious));
                EqualInt("textField.spacious.height", (int)spaciousField.style.height.value.value, 44);
                EqualInt("textField.spacious.pill", spaciousField.EffectiveRadiusPx, 22);

                AetherTextField darkField = new AetherTextField("深色", dark);
                EqualRoleColorAlpha("textField.dark.fill", darkField.AppliedFillColor, dark, AetherColorRole.Surface, 1.0f);
                EqualRoleColor("textField.dark.text", darkField.TextColor, dark, AetherColorRole.Text);

                AetherTextField blurField = new AetherTextField("模糊", light.WithBackdropBlurAvailable(true));
                Close("textField.blur.fillAlpha", blurField.AppliedFillColor.a, 0.40);
                EqualBool("textField.blur.fallback", blurField.BackdropBlurFallbackActive, true);
                EqualInt("textField.blur.appliedBlur", blurField.AppliedBlurRadius, 0);

                AetherTextField invalidBlur = new AetherTextField("错误", light.WithBackdropBlurAvailable(true));
                invalidBlur.Invalid = true;
                Close("textField.blurInvalid.fillAlpha", invalidBlur.AppliedFillColor.a,
                    invalidBlur.ResolvedSurface.StatusOpacity);

                AetherTextArea area = new AetherTextArea("备注", light);
                EqualBool("textArea.multiline", area.FieldElement.multiline, true);
                EqualInt("textArea.radiusDefault", area.EffectiveRadiusPx, 12);
                EqualInt("textArea.defaultRows", area.Rows, 3);
                EqualInt("textArea.heightDefault", (int)area.style.height.value.value, 76);
                Close("textArea.paddingLeft", StyleLengthValue(area.style.paddingLeft), 12.0);
                Close("textArea.paddingTop", StyleLengthValue(area.style.paddingTop), 8.0);
                EqualBool("textArea.placeholder.visible", area.PlaceholderElement.style.display.value == DisplayStyle.Flex);
                EqualString("textArea.placeholder.text", area.PlaceholderElement.text, "备注");
                EqualRoleColorAlpha("textArea.fill", area.AppliedFillColor, light, AetherColorRole.Surface, 1.0f);
                EqualBool("textArea.ring.inside", area.FocusRing.Placement == AetherFocusPlacement.Inside);
                EqualString("textArea.accessibleName", area.AccessibleName, "Text area");

                area.Rows = 5;
                EqualInt("textArea.rows5", area.Rows, 5);
                EqualInt("textArea.height5Rows", (int)area.style.height.value.value, 116);
                area.Rows = 0;
                EqualInt("textArea.rowsClamped", area.Rows, 1);
                area.Rows = 3;

                int areaEvents = 0;
                area.ValueChanged += v => areaEvents++;
                area.SetValue("第一行\n第二行");
                EqualString("textArea.value", area.Value, "第一行\n第二行");
                EqualInt("textArea.events", areaEvents, 1);
                EqualBool("textArea.placeholder.hidden", area.PlaceholderElement.style.display.value == DisplayStyle.None);
                area.Invalid = true;
                EqualRoleColor("textArea.invalid.text", area.TextColor, light, AetherColorRole.Danger);
                EqualRoleColor("textArea.invalid.focus", area.FocusAccent, light, AetherColorRole.Danger);
                EqualRoleColorAlpha("textArea.invalid.fill", area.AppliedFillColor, light,
                    AetherColorRole.DangerSoft, 1.0f);
                area.SetShowFocusRing(true);
                EqualBool("textArea.ring.visible", area.FocusRing.FocusVisible, true);
                area.SetEnabled(false);
                Close("textArea.disabled.opacity", area.style.opacity.value, 0.55);
                area.SetEnabled(true);

                AetherTextArea subtleArea = new AetherTextArea("小", light.WithRadiusMode(AetherRadiusMode.Subtle));
                EqualInt("textArea.radiusSubtle", subtleArea.EffectiveRadiusPx, 6);
                AetherTextArea noneArea = new AetherTextArea("直", light.WithRadiusMode(AetherRadiusMode.None));
                EqualInt("textArea.radiusNone", noneArea.EffectiveRadiusPx, 0);
                AetherTextArea darkArea = new AetherTextArea("暗", dark);
                EqualRoleColor("textArea.dark.text", darkArea.TextColor, dark, AetherColorRole.Text);
            }

            // -----------------------------------------------------------------
            // Select
            // -----------------------------------------------------------------

            private void TestSelect()
            {
                AetherTheme light = AetherTheme.Light();
                AetherTheme dark = AetherTheme.Dark();

                AetherSelect select = new AetherSelect("请选择", light);
                EqualInt("select.height", (int)select.style.height.value.value, 40);
                EqualInt("select.radiusPill", select.EffectiveRadiusPx, 20);
                EqualRoleColorAlpha("select.fill", select.BackgroundColor, light, AetherColorRole.Surface, 1.0f);
                EqualString("select.placeholder.text", select.ValueLabel.text, "请选择");
                EqualRoleColor("select.placeholder.color", select.ValueLabel.style.color.value, light, AetherColorRole.Muted);
                EqualRoleColor("select.focus", select.FocusAccent, light, AetherColorRole.Primary);
                EqualBool("select.focusable", select.focusable, true);
                EqualInt("select.tabIndex", select.tabIndex, 0);
                EqualBool("select.ring.inside", select.FocusRing.Placement == AetherFocusPlacement.Inside);
                EqualBool("select.menu.closed", select.MenuElement.style.display.value == DisplayStyle.None);
                EqualBool("select.open.false", select.IsOpen, false);
                EqualString("select.accessibleName", select.AccessibleName, "Select");
                EqualString("select.accessibleDesc", select.AccessibleDescription, "请选择");

                EqualInt("select.addOption0", select.AddOption("风铃"), 0);
                EqualInt("select.addOption1", select.AddOption("海浪", false), 1);
                EqualInt("select.addOption2", select.AddOption("雨声"), 2);
                EqualInt("select.optionCount", select.OptionCount, 3);
                EqualString("select.optionAt1", select.OptionAt(1), "海浪");
                EqualString("select.optionAtOutOfRange", select.OptionAt(9), "");
                EqualBool("select.option1.disabled", select.IsOptionEnabled(1), false);
                select.SetOptionEnabled(1, true);
                EqualBool("select.option1.enabled", select.IsOptionEnabled(1), true);

                int openEvents = 0;
                int selectedEvents = 0;
                int lastSelected = -99;
                select.OpenedChanged += open => openEvents++;
                select.SelectionChanged += index =>
                {
                    selectedEvents++;
                    lastSelected = index;
                };

                select.Open();
                EqualBool("select.open.true", select.IsOpen, true);
                EqualBool("select.menu.open", select.MenuElement.style.display.value == DisplayStyle.Flex);
                EqualInt("select.open.highlighted", select.HighlightedIndex, 0);
                EqualInt("select.openEvents", openEvents, 1);
                EqualColor("select.menu.background", select.MenuBackgroundColor,
                    AetherColor.ToHex(light.Color(AetherColorRole.Surface)));
                EqualBool("select.menu.radius", select.MenuElement.style.borderTopLeftRadius.value.value == 12f);
                EqualInt("select.menu.childCount", select.MenuElement.childCount, 4);
                EqualString("select.menu.row0.name", select.MenuElement[1].name, "aether-select-option-0");
                EqualString("select.menu.row1.name", select.MenuElement[2].name, "aether-select-option-1");
                EqualString("select.menu.row2.name", select.MenuElement[3].name, "aether-select-option-2");
                select.Toggle();
                EqualBool("select.toggle.closed", select.IsOpen, false);
                EqualInt("select.openEvents.close", openEvents, 2);
                select.Open();

                select.SetSelectedIndex(1);
                EqualBool("select.closedAfterSelect", select.IsOpen, false);
                EqualInt("select.selectedIndex", select.SelectedIndex, 1);
                EqualString("select.selectedValue", select.SelectedValue, "海浪");
                EqualString("select.valueLabel.selected", select.ValueLabel.text, "海浪");
                EqualRoleColor("select.selected.color", select.ValueLabel.style.color.value, light, AetherColorRole.Text);
                EqualInt("select.events.selected", selectedEvents, 1);
                EqualInt("select.events.lastSelected", lastSelected, 1);
                EqualString("select.accessibleDesc.selected", select.AccessibleDescription, "海浪");
                EqualInt("select.openEvents.afterSelect", openEvents, 4);

                select.SetSelectedIndex(9);
                EqualInt("select.outOfRangeIgnored", select.SelectedIndex, 1);
                select.ClearSelection();
                EqualInt("select.cleared", select.SelectedIndex, -1);
                EqualString("select.cleared.label", select.ValueLabel.text, "请选择");
                EqualInt("select.events.cleared", selectedEvents, 2);

                select.SetOptionEnabled(0, false);
                select.Open();
                EqualInt("select.open.skipsDisabled", select.HighlightedIndex, 1);
                select.Close();
                EqualString("select.option0.disabledLabel", select.OptionAt(0), "风铃");
                EqualBool("select.option0.disabled", select.IsOptionEnabled(0), false);

                select.SetShowFocusRing(true);
                EqualBool("select.ring.visible", select.FocusRing.FocusVisible, true);
                select.SetEnabled(false);
                Close("select.disabled.opacity", select.style.opacity.value, 0.55);
                EqualBool("select.disabled.ringHidden", select.FocusRing.FocusVisible, false);
                select.Open();
                EqualBool("select.disabled.openIgnored", select.IsOpen, false);
                select.SetEnabled(true);

                AetherSelect subtleSelect = new AetherSelect("小", light.WithRadiusMode(AetherRadiusMode.Subtle));
                EqualInt("select.radiusSubtle", subtleSelect.EffectiveRadiusPx, 6);
                AetherSelect noneSelect = new AetherSelect("直", light.WithRadiusMode(AetherRadiusMode.None));
                EqualInt("select.radiusNone", noneSelect.EffectiveRadiusPx, 0);

                AetherSelect darkSelect = new AetherSelect("深色", dark);
                EqualRoleColorAlpha("select.dark.fill", darkSelect.BackgroundColor, dark, AetherColorRole.Surface, 1.0f);
                EqualRoleColor("select.dark.placeholder", darkSelect.ValueLabel.style.color.value, dark, AetherColorRole.Muted);

                AetherSelect containerOnSelect = new AetherSelect("容器", light.WithContainerMode(AetherContainerMode.On));
                EqualRoleColorAlpha("select.containerUnaffected", containerOnSelect.BackgroundColor,
                    light, AetherColorRole.Surface, 1.0f);

                AetherSelect blurSelect = new AetherSelect("模糊", light.WithBackdropBlurAvailable(true));
                Close("select.blur.fillAlpha", blurSelect.BackgroundColor.a, 0.40);
                EqualBool("select.blur.fallback", blurSelect.BackdropBlurFallbackActive, true);
                EqualString("select.blur.reason", blurSelect.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
                EqualInt("select.blur.appliedBlur", blurSelect.AppliedBlurRadius, 0);

                AetherSelect disabledOptionSelect = new AetherSelect("禁用", light);
                disabledOptionSelect.AddOption("可用");
                disabledOptionSelect.AddOption("不可用", false);
                disabledOptionSelect.AddOption("备用");
                disabledOptionSelect.Open();
                EqualInt("select.disabledOption.highlightFirst", disabledOptionSelect.HighlightedIndex, 0);
                disabledOptionSelect.Close();
                disabledOptionSelect.SetOptionEnabled(0, false);
                disabledOptionSelect.Open();
                EqualInt("select.disabledOption.skipToEnabled", disabledOptionSelect.HighlightedIndex, 2);
                disabledOptionSelect.Close();
            }

            // -----------------------------------------------------------------
            // Tabs
            // -----------------------------------------------------------------

            private void TestTabs()
            {
                AetherTheme light = AetherTheme.Light();
                AetherTheme dark = AetherTheme.Dark();

                AetherTabs tabs = new AetherTabs(light);
                Label content0 = new Label("内容 0");
                Label content1 = new Label("内容 1");
                Label content2 = new Label("内容 2");
                EqualInt("tabs.add0", tabs.AddTab("今日", content0), 0);
                EqualInt("tabs.add1", tabs.AddTab("本周", content1), 1);
                EqualInt("tabs.add2", tabs.AddTab("全部", content2), 2);
                EqualInt("tabs.count", tabs.TabCount, 3);
                EqualInt("tabs.defaultSelected", tabs.SelectedIndex, 0);
                EqualString("tabs.label1", tabs.TabLabel(1), "本周");
                EqualString("tabs.accessibleName", tabs.AccessibleName, "Tabs");
                EqualBool("tabs.selectedItem", tabs.SelectedItem == tabs.Items[0]);
                EqualBool("tabs.selectedContent", tabs.SelectedContent == content0);

                AetherTabItem item0 = tabs.Items[0];
                AetherTabItem item1 = tabs.Items[1];
                AetherTabItem item2 = tabs.Items[2];
                EqualBool("tabs.item.focusable", item0.focusable, true);
                EqualInt("tabs.item.tabIndex", item0.tabIndex, 0);
                EqualString("tabs.item0.text", item0.Text, "今日");
                EqualString("tabs.item0.label", item0.LabelElement.text, "今日");
                EqualString("tabs.item0.accessibleName", item0.AccessibleName, "今日");
                EqualString("tabs.item0.accessibleDesc", item0.AccessibleDescription, "Selected");
                EqualString("tabs.item1.accessibleDesc", item1.AccessibleDescription, "");
                EqualBool("tabs.item.ring.inside", item0.FocusRing.Placement == AetherFocusPlacement.Inside);

                EqualBool("tabs.tabBar.containerOff", tabs.TabBarSurfaceVisible, false);
                Close("tabs.tabBar.fillAlpha", tabs.TabBarFillColor.a, 0.0);
                Close("tabs.tabBar.styleAlpha", tabs.TabBarElement.style.backgroundColor.value.a, 0.0);
                EqualBool("tabs.tabBar.washOff", tabs.TabBarWash.WashEnabled, false);
                EqualInt("tabs.tabBar.radius", tabs.TabBarRadiusPx, 12);
                EqualInt("tabs.tabHeight", tabs.TabHeightPx, 32);
                EqualInt("tabs.tabRadius", tabs.TabRadiusPx, 8);

                EqualRoleColorAlpha("tabs.selected.bg", item0.AppliedBackgroundColor, light, AetherColorRole.Surface, 1.0f);
                Close("tabs.unselected.bgAlpha", item1.AppliedBackgroundColor.a, 0.0);
                EqualRoleColor("tabs.selected.text", item0.TextColor, light, AetherColorRole.Text);
                EqualRoleColor("tabs.unselected.text", item1.TextColor, light, AetherColorRole.Muted);
                EqualBool("tabs.selected.bold", item0.LabelElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);
                EqualBool("tabs.unselected.normal", item1.LabelElement.style.unityFontStyleAndWeight.value == FontStyle.Normal);
                EqualBool("tabs.underline0.visible", item0.UnderlineElement.style.display.value == DisplayStyle.Flex);
                EqualBool("tabs.underline1.hidden", item1.UnderlineElement.style.display.value == DisplayStyle.None);
                Close("tabs.underline.width", PercentValue(item0.UnderlineElement.style.width), 18.0);
                Close("tabs.underline.height", StyleLengthValue(item0.UnderlineElement.style.height), 3.0);
                EqualRoleColor("tabs.underline.color", item0.UnderlineElement.style.backgroundColor.value, light,
                    AetherColorRole.Primary);
                EqualBool("tabs.content0.visible", content0.style.display.value == DisplayStyle.Flex);
                EqualBool("tabs.content1.hidden", content1.style.display.value == DisplayStyle.None);

                tabs.SetTabHovered(1);
                EqualBool("tabs.hover.item1", item1.IsHovered, true);
                EqualRoleColorAlpha("tabs.hover.bg", item1.AppliedBackgroundColor, light, AetherColorRole.Mist, 0.08f);
                EqualRoleColor("tabs.hover.text", item1.TextColor, light, AetherColorRole.Text);
                tabs.ClearTabHover();
                Close("tabs.hoverCleared.bgAlpha", item1.AppliedBackgroundColor.a, 0.0);

                int tabEvents = 0;
                int lastTab = -1;
                tabs.SelectionChanged += index =>
                {
                    tabEvents++;
                    lastTab = index;
                };
                tabs.Select(1);
                EqualInt("tabs.selected1", tabs.SelectedIndex, 1);
                EqualInt("tabs.events", tabEvents, 1);
                EqualInt("tabs.events.last", lastTab, 1);
                EqualRoleColorAlpha("tabs.item1.selectedBg", item1.AppliedBackgroundColor, light, AetherColorRole.Surface, 1.0f);
                Close("tabs.item0.unselectedBgAlpha", item0.AppliedBackgroundColor.a, 0.0);
                EqualBool("tabs.underline1.visibleAfterSelect", item1.UnderlineElement.style.display.value == DisplayStyle.Flex);
                EqualBool("tabs.underline0.hiddenAfterSelect", item0.UnderlineElement.style.display.value == DisplayStyle.None);
                EqualBool("tabs.content1.visibleAfterSelect", content1.style.display.value == DisplayStyle.Flex);
                EqualBool("tabs.content0.hiddenAfterSelect", content0.style.display.value == DisplayStyle.None);
                EqualString("tabs.item1.descSelected", item1.AccessibleDescription, "Selected");
                EqualString("tabs.item0.descUnselected", item0.AccessibleDescription, "");

                tabs.Select(1);
                EqualInt("tabs.reselect.noEvent", tabEvents, 1);
                tabs.SelectNext();
                EqualInt("tabs.next", tabs.SelectedIndex, 2);
                tabs.SelectNext();
                EqualInt("tabs.nextWrap", tabs.SelectedIndex, 0);
                tabs.SelectPrevious();
                EqualInt("tabs.prevWrap", tabs.SelectedIndex, 2);
                tabs.SelectFirst();
                EqualInt("tabs.first", tabs.SelectedIndex, 0);
                tabs.SelectLast();
                EqualInt("tabs.last", tabs.SelectedIndex, 2);
                tabs.Select(1);
                EqualInt("tabs.selectedBack1", tabs.SelectedIndex, 1);

                tabs.SetShowFocusRing(1, true);
                EqualBool("tabs.ring.visible", item1.FocusRing.FocusVisible, true);
                EqualRoleColor("tabs.ring.accent", item1.FocusRing.Accent, light, AetherColorRole.Primary);
                EqualInt("tabs.ring.meshedRadius", item1.FocusRing.MeshedRadiusPx, tabs.TabRadiusPx - 2);
                tabs.SetShowFocusRing(1, false);

                tabs.SetContainerModeOverride(AetherContainerMode.On);
                EqualBool("tabs.containerOn.visible", tabs.TabBarSurfaceVisible, true);
                EqualRoleColorAlpha("tabs.containerOn.fill", tabs.TabBarFillColor, light, AetherColorRole.Surface, 1.0f);
                EqualRoleColorAlpha("tabs.containerOn.styleFill", tabs.TabBarElement.style.backgroundColor.value,
                    light, AetherColorRole.Surface, 1.0f);
                EqualBool("tabs.containerOn.wash", tabs.TabBarWash.WashEnabled, true);
                EqualRoleColor("tabs.containerOn.washTint", tabs.TabBarWash.TintColor, light, AetherColorRole.Mist);
                EqualRoleColorAlpha("tabs.containerOn.selectedOwnSurface", item1.AppliedBackgroundColor,
                    light, AetherColorRole.Surface, 1.0f);

                tabs.SetContainerModeOverride(AetherContainerMode.Off);
                EqualBool("tabs.containerOff.visible", tabs.TabBarSurfaceVisible, false);
                Close("tabs.containerOff.fillAlpha", tabs.TabBarFillColor.a, 0.0);
                EqualRoleColorAlpha("tabs.containerOff.selectedStillDrawn", item1.AppliedBackgroundColor,
                    light, AetherColorRole.Surface, 1.0f);

                AetherTabs themeOnTabs = new AetherTabs(light.WithContainerMode(AetherContainerMode.On));
                themeOnTabs.AddTab("甲");
                themeOnTabs.AddTab("乙");
                EqualBool("tabs.themeOn.visible", themeOnTabs.TabBarSurfaceVisible, true);
                themeOnTabs.SetContainerModeOverride(AetherContainerMode.Off);
                EqualBool("tabs.localOff.visible", themeOnTabs.TabBarSurfaceVisible, false);
                themeOnTabs.SetContainerModeOverride(null);
                EqualBool("tabs.restore.visible", themeOnTabs.TabBarSurfaceVisible, true);

                AetherTabs colorTabs = new AetherTabs(light.WithContainerMode(AetherContainerMode.On));
                colorTabs.AddTab("色彩");
                colorTabs.SetColorOverride(AetherColorRole.Surface, "#ff0000");
                EqualColor("tabs.localColor.tabBar", colorTabs.TabBarFillColor, "#ff0000");
                EqualColor("tabs.localColor.selectedTab", colorTabs.Items[0].AppliedBackgroundColor, "#ff0000");

                AetherTabs blurTabs = new AetherTabs(light.WithBackdropBlurAvailable(true).WithContainerMode(AetherContainerMode.On));
                blurTabs.AddTab("模糊");
                Close("tabs.blur.tabBarAlpha", blurTabs.TabBarFillColor.a, 0.40);
                Close("tabs.blur.selectedAlpha", blurTabs.Items[0].AppliedBackgroundColor.a, 0.40);
                EqualBool("tabs.blur.fallback", blurTabs.BackdropBlurFallbackActive, true);

                AetherTabs hcTabs = new AetherTabs(light.WithContainerMode(AetherContainerMode.On).WithHighContrast(true));
                hcTabs.AddTab("高对比");
                EqualBool("tabs.hc.washOff", hcTabs.TabBarWash.WashEnabled, false);
                Close("tabs.hc.tabBarAlpha", hcTabs.TabBarFillColor.a, 1.0);

                AetherTabs darkTabs = new AetherTabs(dark);
                darkTabs.AddTab("深色");
                EqualRoleColorAlpha("tabs.dark.selected", darkTabs.Items[0].AppliedBackgroundColor,
                    dark, AetherColorRole.Surface, 1.0f);
                EqualRoleColor("tabs.dark.text", darkTabs.Items[0].TextColor, dark, AetherColorRole.Text);

                AetherTabs subtleTabs = new AetherTabs(light.WithRadiusMode(AetherRadiusMode.Subtle));
                subtleTabs.AddTab("小");
                EqualInt("tabs.subtle.barRadius", subtleTabs.TabBarRadiusPx, 6);
                EqualInt("tabs.subtle.tabRadius", subtleTabs.TabRadiusPx, 3);
                AetherTabs noneTabs = new AetherTabs(light.WithRadiusMode(AetherRadiusMode.None));
                noneTabs.AddTab("直");
                EqualInt("tabs.none.barRadius", noneTabs.TabBarRadiusPx, 0);
                EqualInt("tabs.none.tabRadius", noneTabs.TabRadiusPx, 0);

                tabs.SetEnabled(false);
                Close("tabs.disabled.opacity", tabs.style.opacity.value, 0.55);
                EqualBool("tabs.disabled.ringHidden", item1.FocusRing.FocusVisible, false);
                tabs.SetEnabled(true);
            }

            // -----------------------------------------------------------------
            // Orientation (Tabs, RadioGroup, FieldGroup)
            // -----------------------------------------------------------------

            private void TestOrientation()
            {
                AetherTheme light = AetherTheme.Light();
                AetherTheme reduced = light.WithReducedMotion(true);

                EqualString("orientation.horizontal.key", AetherOrientation.Horizontal.Key(), "horizontal");
                EqualString("orientation.vertical.key", AetherOrientation.Vertical.Key(), "vertical");
                EqualBool("orientation.fromKey.vertical", AetherOrientations.FromKey("vertical") == AetherOrientation.Vertical);
                EqualBool("orientation.fromKey.horizontal", AetherOrientations.FromKey(" HORIZONTAL ") == AetherOrientation.Horizontal);
                EqualBool("orientation.fromKey.fallback", AetherOrientations.FromKey("bogus") == AetherOrientation.Horizontal);

                // Vertical tabs: column tab bar, content to the right, vertical keyboard.
                AetherTabs horizontalTabs = new AetherTabs(light);
                horizontalTabs.AddTab("今日");
                horizontalTabs.AddTab("本周");
                EqualBool("tabs.orientation.defaultHorizontal", horizontalTabs.Orientation == AetherOrientation.Horizontal);
                EqualBool("tabs.orientation.defaultNotVertical", !horizontalTabs.IsVertical);
                EqualBool("tabs.orientation.horizontalRootColumn",
                    horizontalTabs.style.flexDirection.value == FlexDirection.Column);

                AetherTabs vertical = new AetherTabs(light, AetherOrientation.Vertical);
                Label vContent0 = new Label("内容 0");
                Label vContent1 = new Label("内容 1");
                vertical.AddTab("今日", vContent0);
                vertical.AddTab("本周", vContent1);
                EqualBool("tabs.orientation.vertical", vertical.Orientation == AetherOrientation.Vertical && vertical.IsVertical);
                EqualString("tabs.orientation.accessibleDesc", vertical.AccessibleDescription, "vertical");
                EqualBool("tabs.vertical.rootRow", vertical.style.flexDirection.value == FlexDirection.Row);
                EqualBool("tabs.vertical.rootWrap", vertical.style.flexWrap.value == Wrap.Wrap);
                EqualBool("tabs.vertical.rootAlign", vertical.style.alignItems.value == Align.FlexStart);
                EqualBool("tabs.vertical.tabBarColumn",
                    vertical.TabBarElement.style.flexDirection.value == FlexDirection.Column);
                EqualBool("tabs.vertical.tabBarNoWrap",
                    vertical.TabBarElement.style.flexWrap.value == Wrap.NoWrap);
                EqualBool("tabs.vertical.tabBarShrinkZero",
                    vertical.TabBarElement.style.flexShrink.value == 0f);
                EqualBool("tabs.vertical.contentMarginLeft",
                    Math.Abs(StyleLengthValue(vertical.ContentContainer.style.marginLeft) - AetherTabs.ContentGap) < 0.001f);
                EqualBool("tabs.vertical.contentMarginTopZero",
                    Math.Abs(StyleLengthValue(vertical.ContentContainer.style.marginTop)) < 0.001f);
                EqualBool("tabs.vertical.contentShrink",
                    vertical.ContentContainer.style.flexShrink.value == 1f);
                EqualBool("tabs.vertical.contentMinWidthZero",
                    Math.Abs(StyleLengthValue(vertical.ContentContainer.style.minWidth)) < 0.001f);

                AetherTabItem vItem0 = vertical.Items[0];
                AetherTabItem vItem1 = vertical.Items[1];
                EqualBool("tabs.vertical.item0.marginBottom",
                    Math.Abs(StyleLengthValue(vItem0.style.marginBottom) - AetherTabs.TabBarGap) < 0.001f);
                EqualBool("tabs.vertical.item1.marginBottomZero",
                    Math.Abs(StyleLengthValue(vItem1.style.marginBottom)) < 0.001f);
                EqualBool("tabs.vertical.item0.marginRightZero",
                    Math.Abs(StyleLengthValue(vItem0.style.marginRight)) < 0.001f);
                EqualBool("tabs.vertical.itemOverflowHidden",
                    vItem0.style.overflow.value == Overflow.Hidden);
                EqualBool("tabs.vertical.itemStretch",
                    vItem0.style.alignSelf.value == Align.Stretch);
                EqualBool("tabs.vertical.content0Visible",
                    vContent0.style.display.value == DisplayStyle.Flex);
                EqualBool("tabs.vertical.content1Hidden",
                    vContent1.style.display.value == DisplayStyle.None);
                EqualRoleColorAlpha("tabs.vertical.selectedBg", vItem0.AppliedBackgroundColor, light, AetherColorRole.Surface, 1.0f);
                EqualBool("tabs.vertical.underlineVisible",
                    vItem0.UnderlineElement.style.display.value == DisplayStyle.Flex);
                EqualBool("tabs.vertical.underlineHidden",
                    vItem1.UnderlineElement.style.display.value == DisplayStyle.None);
                EqualInt("tabs.vertical.tabHeight", vertical.TabHeightPx, 32);
                EqualInt("tabs.vertical.tabRadius", vertical.TabRadiusPx, 8);
                EqualInt("tabs.vertical.barRadius", vertical.TabBarRadiusPx, 12);

                vertical.Select(1);
                EqualBool("tabs.vertical.select1", vItem1.IsSelected && !vItem0.IsSelected);
                EqualBool("tabs.vertical.select1.underline",
                    vItem1.UnderlineElement.style.display.value == DisplayStyle.Flex
                    && vItem0.UnderlineElement.style.display.value == DisplayStyle.None);
                EqualBool("tabs.vertical.select1.content",
                    vContent1.style.display.value == DisplayStyle.Flex
                    && vContent0.style.display.value == DisplayStyle.None);
                EqualString("tabs.vertical.item1.desc", vItem1.AccessibleDescription, "Selected");
                EqualString("tabs.vertical.item0.desc", vItem0.AccessibleDescription, "");

                // Vertical keyboard: Up/Down navigate, Left/Right ignored; Home/End always work.
                vertical.Select(0);
                EqualBool("tabs.vertical.key.downHandled", vertical.HandleTabKey(vItem0, KeyCode.DownArrow));
                EqualInt("tabs.vertical.key.down", vertical.SelectedIndex, 1);
                EqualBool("tabs.vertical.key.upHandled", vertical.HandleTabKey(vItem1, KeyCode.UpArrow));
                EqualInt("tabs.vertical.key.up", vertical.SelectedIndex, 0);
                EqualBool("tabs.vertical.key.upWrap", vertical.HandleTabKey(vItem0, KeyCode.UpArrow));
                EqualInt("tabs.vertical.key.wrap", vertical.SelectedIndex, 1);
                EqualBool("tabs.vertical.key.home", vertical.HandleTabKey(vItem1, KeyCode.Home));
                EqualInt("tabs.vertical.key.homeIndex", vertical.SelectedIndex, 0);
                EqualBool("tabs.vertical.key.end", vertical.HandleTabKey(vItem0, KeyCode.End));
                EqualInt("tabs.vertical.key.endIndex", vertical.SelectedIndex, 1);
                EqualBool("tabs.vertical.key.leftIgnored", !vertical.HandleTabKey(vItem1, KeyCode.LeftArrow));
                EqualBool("tabs.vertical.key.rightIgnored", !vertical.HandleTabKey(vItem1, KeyCode.RightArrow));
                EqualInt("tabs.vertical.key.unchanged", vertical.SelectedIndex, 1);
                EqualBool("tabs.horizontal.key.upIgnored", !horizontalTabs.HandleTabKey(horizontalTabs.Items[0], KeyCode.DownArrow));
                EqualBool("tabs.horizontal.key.rightHandled", horizontalTabs.HandleTabKey(horizontalTabs.Items[0], KeyCode.RightArrow));
                EqualInt("tabs.horizontal.key.right", horizontalTabs.SelectedIndex, 1);

                vertical.SetShowFocusRing(1, true);
                EqualBool("tabs.vertical.ringVisible", vItem1.FocusRing.FocusVisible);
                EqualRoleColor("tabs.vertical.ringAccent", vItem1.FocusRing.Accent, light, AetherColorRole.Primary);
                EqualInt("tabs.vertical.ringRadius", vItem1.FocusRing.MeshedRadiusPx, vertical.TabRadiusPx - 2);
                vertical.SetShowFocusRing(1, false);

                // Orientation property/key switching refreshes layout in place.
                horizontalTabs.Select(0);
                horizontalTabs.SetOrientationKey("vertical");
                EqualBool("tabs.setOrientation.key", horizontalTabs.Orientation == AetherOrientation.Vertical
                    && horizontalTabs.style.flexDirection.value == FlexDirection.Row);
                EqualBool("tabs.setOrientation.accessibleDesc",
                    horizontalTabs.AccessibleDescription == "vertical");
                EqualBool("tabs.setOrientation.itemMargin",
                    Math.Abs(StyleLengthValue(horizontalTabs.Items[0].style.marginBottom) - AetherTabs.TabBarGap) < 0.001f);
                horizontalTabs.Orientation = AetherOrientation.Horizontal;
                EqualBool("tabs.setOrientation.back",
                    horizontalTabs.style.flexDirection.value == FlexDirection.Column
                    && horizontalTabs.TabBarElement.style.flexDirection.value == FlexDirection.Row);
                EqualBool("tabs.setOrientation.backItemMargin",
                    Math.Abs(StyleLengthValue(horizontalTabs.Items[0].style.marginBottom)) < 0.001f
                    && Math.Abs(StyleLengthValue(horizontalTabs.Items[0].style.marginRight) - AetherTabs.TabBarGap) < 0.001f);

                // Reduced motion keeps vertical layout and keyboard semantics.
                AetherTabs reducedTabs = new AetherTabs(reduced, AetherOrientation.Vertical);
                reducedTabs.AddTab("甲");
                reducedTabs.AddTab("乙");
                EqualBool("tabs.vertical.reducedLayout",
                    reducedTabs.style.flexDirection.value == FlexDirection.Row
                    && reducedTabs.TabBarElement.style.flexDirection.value == FlexDirection.Column);
                EqualBool("tabs.vertical.reducedKey", reducedTabs.HandleTabKey(reducedTabs.Items[0], KeyCode.DownArrow));
                EqualInt("tabs.vertical.reducedSelected", reducedTabs.SelectedIndex, 1);
                EqualBool("tabs.vertical.reducedContainerOff", !reducedTabs.TabBarSurfaceVisible);

                AetherTabs labelTabs = new AetherTabs(new[] { "A", "B" }, light, AetherOrientation.Vertical);
                EqualInt("tabs.vertical.labelsCtorCount", labelTabs.TabCount, 2);
                EqualBool("tabs.vertical.labelsCtorOrientation", labelTabs.IsVertical);
                labelTabs.Select(-1);
                labelTabs.Select(99);
                EqualInt("tabs.vertical.outOfRangeSelect", labelTabs.SelectedIndex, 0);

                // Radio group orientation is reflected in item margins + host layout.
                AetherRadioGroup radioGroup = new AetherRadioGroup();
                AetherRadio radio0 = new AetherRadio(light, "5 分钟", false);
                AetherRadio radio1 = new AetherRadio(light, "10 分钟", false);
                AetherRadio radio2 = new AetherRadio(light, "15 分钟", false);
                radioGroup.Add(radio0);
                radioGroup.Add(radio1);
                radioGroup.Add(radio2);
                EqualBool("radioGroup.orientation.default", radioGroup.Orientation == AetherOrientation.Horizontal);
                EqualInt("radioGroup.gap.default", radioGroup.Gap, 8);
                EqualBool("radioGroup.horizontal.marginRight",
                    Math.Abs(StyleLengthValue(radio0.style.marginRight) - 8f) < 0.001f);
                EqualBool("radioGroup.horizontal.lastMarginZero",
                    Math.Abs(StyleLengthValue(radio2.style.marginRight)) < 0.001f);
                VisualElement radioHost = new VisualElement();
                radioGroup.ApplyLayout(radioHost);
                EqualBool("radioGroup.horizontal.hostRow",
                    radioHost.style.flexDirection.value == FlexDirection.Row
                    && radioHost.style.flexWrap.value == Wrap.Wrap);
                radioGroup.SetOrientationKey("vertical");
                EqualBool("radioGroup.orientation.vertical", radioGroup.Orientation == AetherOrientation.Vertical);
                radioGroup.ApplyLayout(radioHost);
                EqualBool("radioGroup.vertical.hostColumn",
                    radioHost.style.flexDirection.value == FlexDirection.Column
                    && radioHost.style.flexWrap.value == Wrap.NoWrap
                    && radioHost.style.alignItems.value == Align.FlexStart);
                EqualBool("radioGroup.vertical.marginBottom",
                    Math.Abs(StyleLengthValue(radio0.style.marginBottom) - 8f) < 0.001f
                    && Math.Abs(StyleLengthValue(radio2.style.marginBottom)) < 0.001f);
                EqualBool("radioGroup.vertical.marginRightZero",
                    Math.Abs(StyleLengthValue(radio0.style.marginRight)) < 0.001f);
                radioGroup.Gap = 4;
                EqualBool("radioGroup.gap.set", radioGroup.Gap == 4
                    && Math.Abs(StyleLengthValue(radio0.style.marginBottom) - 4f) < 0.001f);
                radio1.Select();
                EqualBool("radioGroup.vertical.selection",
                    radio1.IsSelected && !radio0.IsSelected && radioGroup.SelectedRadio == radio1);
                radioGroup.Remove(radio1);
                EqualInt("radioGroup.vertical.remove", radioGroup.Radios.Count, 2);
                EqualBool("radioGroup.vertical.removeMargins",
                    Math.Abs(StyleLengthValue(radio1.style.marginBottom)) < 0.001f);

                // Field group stacks checkbox/radio/switch fields vertically or wraps horizontally.
                AetherFieldGroup fieldGroup = new AetherFieldGroup();
                EqualBool("fieldGroup.default.horizontal",
                    fieldGroup.Orientation == AetherOrientation.Horizontal
                    && fieldGroup.style.flexDirection.value == FlexDirection.Row
                    && fieldGroup.style.flexWrap.value == Wrap.Wrap);
                EqualString("fieldGroup.default.accessible", fieldGroup.AccessibleDescription, "horizontal");
                AetherCheckbox fCheck = new AetherCheckbox(light, "记住选择", true);
                AetherRadio fRadio = new AetherRadio(light, "仅一次", false);
                AetherSwitch fSwitch = new AetherSwitch(light, true);
                EqualInt("fieldGroup.add.check", fieldGroup.AddField(fCheck), 0);
                EqualInt("fieldGroup.add.radio", fieldGroup.AddField(fRadio), 1);
                EqualInt("fieldGroup.add.switch", fieldGroup.AddField(fSwitch), 2);
                EqualInt("fieldGroup.add.duplicate", fieldGroup.AddField(fRadio), 1);
                EqualInt("fieldGroup.count", fieldGroup.Fields.Count, 3);
                EqualInt("fieldGroup.childCount", fieldGroup.childCount, 3);
                EqualBool("fieldGroup.horizontal.margins",
                    Math.Abs(StyleLengthValue(fCheck.style.marginRight) - AetherFieldGroup.DefaultGap) < 0.001f
                    && Math.Abs(StyleLengthValue(fSwitch.style.marginRight)) < 0.001f);
                EqualBool("fieldGroup.noBorder", fCheck.style.borderLeftWidth.value == 0f);
                fieldGroup.Orientation = AetherOrientation.Vertical;
                EqualBool("fieldGroup.vertical.layout",
                    fieldGroup.style.flexDirection.value == FlexDirection.Column
                    && fieldGroup.style.flexWrap.value == Wrap.NoWrap
                    && fieldGroup.style.alignItems.value == Align.FlexStart);
                EqualString("fieldGroup.vertical.accessible", fieldGroup.AccessibleDescription, "vertical");
                EqualBool("fieldGroup.vertical.margins",
                    Math.Abs(StyleLengthValue(fCheck.style.marginRight)) < 0.001f
                    && Math.Abs(StyleLengthValue(fCheck.style.marginBottom) - AetherFieldGroup.DefaultGap) < 0.001f
                    && Math.Abs(StyleLengthValue(fRadio.style.marginBottom) - AetherFieldGroup.DefaultGap) < 0.001f
                    && Math.Abs(StyleLengthValue(fSwitch.style.marginBottom)) < 0.001f);
                EqualBool("fieldGroup.vertical.alignSelf", fCheck.style.alignSelf.value == Align.FlexStart);
                fieldGroup.Gap = 4;
                EqualBool("fieldGroup.gap.set",
                    fieldGroup.Gap == 4 && Math.Abs(StyleLengthValue(fCheck.style.marginBottom) - 4f) < 0.001f);
                fieldGroup.SetOrientation(AetherOrientation.Horizontal);
                EqualBool("fieldGroup.setOrientation.horizontal",
                    fieldGroup.Orientation == AetherOrientation.Horizontal
                    && fieldGroup.style.flexDirection.value == FlexDirection.Row);
                fieldGroup.RemoveField(fRadio);
                EqualInt("fieldGroup.remove.count", fieldGroup.Fields.Count, 2);
                EqualInt("fieldGroup.remove.childCount", fieldGroup.childCount, 2);
                EqualBool("fieldGroup.remove.detached", fRadio.parent == null);
                fieldGroup.RemoveField(null);
                fieldGroup.AddField(null);
                EqualInt("fieldGroup.nullSafe", fieldGroup.Fields.Count, 2);
            }

            // -----------------------------------------------------------------
            // List + list item
            // -----------------------------------------------------------------

            private void TestLists()
            {
                AetherTheme light = AetherTheme.Light();
                AetherTheme dark = AetherTheme.Dark();

                AetherList list = new AetherList(light);
                EqualBool("list.default.containerOff", list.ContainerShellEnabled, false);
                EqualBool("list.default.visible", list.ContainerSurfaceVisible, false);
                Close("list.default.fillAlpha", list.ContentBackgroundColor.a, 0.0);
                Close("list.default.styleAlpha", list.style.backgroundColor.value.a, 0.0);
                EqualBool("list.default.wash", list.SurfaceWash.WashEnabled, false);
                EqualInt("list.default.padding", list.ContentPadding, 8);
                Close("list.default.paddingStyle", StyleLengthValue(list.style.paddingLeft), 8.0);
                EqualInt("list.default.radius", list.EffectiveRadiusPx, 24);
                EqualString("list.accessibleName", list.AccessibleName, "List");

                AetherListItem item0 = list.AddItem("第一项");
                AetherListItem item1 = list.AddItem("第二项", "补充说明");
                AetherListItem item2 = list.AddItem("禁用项", null, true);
                EqualInt("list.itemCount", list.ItemCount, 3);
                EqualBool("list.itemAt", list.ItemAt(1) == item1);
                EqualBool("list.itemAtOutOfRange", list.ItemAt(9) == null);
                EqualString("list.item0.text", item0.Text, "第一项");
                EqualString("list.item1.secondary", item1.SecondaryText, "补充说明");
                EqualBool("list.item0.secondaryHidden", item0.SecondaryLabelElement.style.display.value == DisplayStyle.None);
                EqualBool("list.item1.secondaryVisible", item1.SecondaryLabelElement.style.display.value == DisplayStyle.Flex);
                EqualCloseOptional("list.item1.secondaryFont", item1.SecondaryLabelElement.style.fontSize.value.value, 12.0);
                EqualBool("list.item0.focusable", item0.focusable, true);
                EqualInt("list.item0.tabIndex", item0.tabIndex, 0);
                EqualInt("list.item0.radius", item0.EffectiveRadiusPx, 12);
                Close("list.item0.idleAlpha", item0.BackgroundColor.a, 0.0);
                EqualBool("list.item0.ring.inside", item0.FocusRing.Placement == AetherFocusPlacement.Inside);
                EqualString("list.item0.accessibleName", item0.AccessibleName, "第一项");
                EqualString("list.item1.accessibleName", item1.AccessibleName, "第二项 补充说明");
                EqualBool("list.item2.disabled", item2.IsDisabled, true);
                Close("list.item2.disabledOpacity", item2.style.opacity.value, 0.55);
                Close("list.item0.minHeight", item0.style.minHeight.value.value, 40.0);
                Close("list.item0.marginBottom", StyleLengthValue(item0.style.marginBottom), 4.0);
                Close("list.item2.marginBottom", StyleLengthValue(item2.style.marginBottom), 0.0);

                item1.SetHovered(true);
                EqualBool("list.item1.hovered", item1.IsHovered, true);
                EqualRoleColorAlpha("list.item1.hoverBg", item1.BackgroundColor, light, AetherColorRole.Mist, 0.08f);
                item1.SetPressed(true);
                EqualBool("list.item1.pressed", item1.IsPressed, true);
                Close("list.item1.pressedAlpha", item1.BackgroundColor.a, 0.16);
                item1.SetPressed(false);
                item1.SetHovered(false);
                Close("list.item1.idleAgainAlpha", item1.BackgroundColor.a, 0.0);

                int listEvents = 0;
                int lastListIndex = -99;
                AetherListItem lastListItem = null;
                list.SelectionChanged += (index, item) =>
                {
                    listEvents++;
                    lastListIndex = index;
                    lastListItem = item;
                };
                item0.Activate();
                EqualInt("list.activate.selectedIndex", list.SelectedIndex, 0);
                EqualInt("list.activate.events", listEvents, 1);
                EqualInt("list.activate.lastIndex", lastListIndex, 0);
                EqualBool("list.activate.lastItem", lastListItem == item0);
                EqualBool("list.selectedItem", list.SelectedItem == item0);
                EqualBool("list.item0.selected", item0.IsSelected, true);
                EqualString("list.item0.descSelected", item0.AccessibleDescription, "Selected");
                Check("list.item0.selectedBg", item0.BackgroundColor.a > 0.99f);
                Check("list.item0.selectedBgDiffers", AetherColor.ToHex(item0.BackgroundColor)
                    != AetherColor.ToHex(light.Color(AetherColorRole.Surface)));
                EqualRoleColor("list.item0.selectedText", item0.TextColor, light, AetherColorRole.Primary);
                EqualBool("list.item0.selectedBold",
                    item0.LabelElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);
                EqualString("list.accessibleDesc", list.AccessibleDescription, "Selected: 第一项");

                list.Select(1);
                EqualInt("list.select1", list.SelectedIndex, 1);
                EqualInt("list.select1.events", listEvents, 2);
                EqualInt("list.select1.lastIndex", lastListIndex, 1);
                EqualBool("list.select1.item", lastListItem == item1);
                EqualBool("list.item0.deselected", item0.IsSelected, false);
                Close("list.item0.deselectedAlpha", item0.BackgroundColor.a, 0.0);
                EqualBool("list.item1.selected", item1.IsSelected, true);
                EqualString("list.accessibleDesc1", list.AccessibleDescription, "Selected: 第二项");
                list.Select(1);
                EqualInt("list.selectSame.noEvent", listEvents, 2);

                item2.Activate();
                EqualInt("list.disabledActivate.ignored", list.SelectedIndex, 1);
                EqualInt("list.disabledActivate.events", listEvents, 2);

                item1.SetShowFocusRing(true);
                EqualBool("list.item1.ringVisible", item1.FocusRing.FocusVisible, true);
                EqualRoleColor("list.item1.ringAccent", item1.FocusRing.Accent, light, AetherColorRole.Primary);
                item1.SetShowFocusRing(false);

                list.SetContainerModeOverride(AetherContainerMode.On);
                EqualBool("list.containerOn.visible", list.ContainerSurfaceVisible, true);
                EqualRoleColorAlpha("list.containerOn.fill", list.ContentBackgroundColor, light, AetherColorRole.Surface, 1.0f);
                EqualRoleColorAlpha("list.containerOn.styleFill", list.style.backgroundColor.value,
                    light, AetherColorRole.Surface, 1.0f);
                EqualBool("list.containerOn.wash", list.SurfaceWash.WashEnabled, true);
                Check("list.containerOn.itemOwnSurface",
                    item1.BackgroundColor.a > 0.99f
                    && AetherColor.ToHex(item1.BackgroundColor) != AetherColor.ToHex(light.Color(AetherColorRole.Surface)));
                list.SetContainerModeOverride(AetherContainerMode.Off);
                EqualBool("list.containerOff.visible", list.ContainerSurfaceVisible, false);
                Close("list.containerOff.fillAlpha", list.ContentBackgroundColor.a, 0.0);

                AetherList themeOnList = new AetherList(light.WithContainerMode(AetherContainerMode.On));
                themeOnList.AddItem("甲");
                EqualBool("list.themeOn.visible", themeOnList.ContainerSurfaceVisible, true);
                themeOnList.SetContainerModeOverride(AetherContainerMode.Off);
                EqualBool("list.localOff.visible", themeOnList.ContainerSurfaceVisible, false);
                themeOnList.SetContainerModeOverride(null);
                EqualBool("list.restore.visible", themeOnList.ContainerSurfaceVisible, true);

                list.SetContainerModeOverride(null);
                list.SetOverrides(new AetherOverrides().WithContainerMode(AetherContainerMode.On));
                EqualBool("list.overridesOn.visible", list.ContainerSurfaceVisible, true);
                list.SetContainerModeOverride(AetherContainerMode.Off);
                EqualBool("list.localBeatsOverrides", list.ContainerSurfaceVisible, false);
                list.ClearLocalOverrides();

                AetherList darkList = new AetherList(light.WithContainerMode(AetherContainerMode.On));
                AetherListItem propagated = darkList.AddItem("主题传播");
                darkList.Select(0);
                EqualRoleColor("list.beforeTheme.selectedText", propagated.TextColor, light, AetherColorRole.Primary);
                AetherTheme darkOn = dark.WithContainerMode(AetherContainerMode.On);
                darkList.SetTheme(darkOn);
                EqualRoleColor("list.afterTheme.selectedText", propagated.TextColor, dark, AetherColorRole.Primary);
                EqualRoleColorAlpha("list.afterTheme.fill", darkList.ContentBackgroundColor,
                    dark, AetherColorRole.Surface, 1.0f);
                EqualBool("list.afterTheme.containerOn", darkList.ContainerSurfaceVisible, true);

                AetherList compactList = new AetherList(light.WithDensity(AetherDensity.Compact));
                AetherListItem compactItem = compactList.AddItem("紧凑");
                Close("list.compact.itemMinHeight", compactItem.style.minHeight.value.value, 36.0);
                EqualInt("list.compact.radiusPanel", compactList.EffectiveRadiusPx, 24);
                compactList.SetRadiusModeOverride(AetherRadiusMode.Subtle);
                EqualInt("list.radiusSubtle", compactList.EffectiveRadiusPx, 10);
                compactList.SetRadiusModeOverride(AetherRadiusMode.None);
                EqualInt("list.radiusNone", compactList.EffectiveRadiusPx, 0);

                AetherList blurList = new AetherList(light.WithBackdropBlurAvailable(true).WithContainerMode(AetherContainerMode.On));
                blurList.AddItem("模糊");
                Close("list.blur.fillAlpha", blurList.ContentBackgroundColor.a, 0.40);
                EqualBool("list.blur.fallback", blurList.BackdropBlurFallbackActive, true);
                EqualInt("list.blur.appliedBlur", blurList.AppliedBlurRadius, 0);

                AetherList hcList = new AetherList(light.WithContainerMode(AetherContainerMode.On).WithHighContrast(true));
                hcList.AddItem("高对比");
                EqualBool("list.hc.washOff", hcList.SurfaceWash.WashEnabled, false);
                Close("list.hc.fillAlpha", hcList.ContentBackgroundColor.a, 1.0);

                AetherList removeList = new AetherList(light);
                removeList.AddItem("一");
                removeList.AddItem("二");
                removeList.AddItem("三");
                removeList.Select(2);
                EqualBool("list.remove.removed", removeList.RemoveItem(removeList.ItemAt(1)), true);
                EqualInt("list.remove.count", removeList.ItemCount, 2);
                EqualInt("list.remove.selectedShifted", removeList.SelectedIndex, 1);
                removeList.Select(1);
                EqualBool("list.remove.newSelected", removeList.SelectedItem.Text == "三");
            }

            private void EqualCloseOptional(string name, double actual, double expected)
            {
                Close(name, actual, expected);
            }

            // -----------------------------------------------------------------
            // Focus highlight colours and mesh geometry
            // -----------------------------------------------------------------

            private void TestFocusHighlight()
            {
                AetherTheme light = AetherTheme.Light();
                AetherTheme dark = AetherTheme.Dark();

                Color lightPrimary = light.Color(AetherColorRole.Primary);
                Color lightOnPrimary = light.Color(AetherColorRole.OnPrimary);
                Color darkPrimary = dark.Color(AetherColorRole.Primary);
                Color darkOnPrimary = dark.Color(AetherColorRole.OnPrimary);
                Check("focus.darkFill.isDark", AetherColor.RelativeLuminance(lightPrimary) < 0.5f);
                Check("focus.darkThemeFill.isLight", AetherColor.RelativeLuminance(darkPrimary) > 0.5f);

                Color darkFillHighlight = AetherFocusHighlight.AdaptiveFillHighlight(lightPrimary, lightOnPrimary);
                EqualColor("focus.filled.darkFill.hex", darkFillHighlight, AetherColor.ToHex(lightOnPrimary));
                Close("focus.filled.darkFill.alpha", darkFillHighlight.a, 0.95);
                Color lightFillHighlight = AetherFocusHighlight.AdaptiveFillHighlight(darkPrimary, darkOnPrimary);
                EqualColor("focus.filled.lightFill.hex", lightFillHighlight, AetherColor.ToHex(darkOnPrimary));
                Close("focus.filled.lightFill.alpha", lightFillHighlight.a, 0.55);

                EqualRoleColor("focus.accent.nonFilled", AetherFocusHighlight.ResolveAccent(
                    light, null, false, lightPrimary, lightOnPrimary, false), light, AetherColorRole.Primary);
                EqualRoleColor("focus.accent.invalid", AetherFocusHighlight.ResolveAccent(
                    light, null, false, lightPrimary, lightOnPrimary, true), light, AetherColorRole.Danger);
                EqualRoleColorAlpha("focus.accent.filled", AetherFocusHighlight.ResolveAccent(
                    light, null, true, lightPrimary, lightOnPrimary, false), light, AetherColorRole.OnPrimary, 0.95f);
                EqualRoleColorAlpha("focus.accent.filledDark", AetherFocusHighlight.ResolveAccent(
                    dark, null, true, darkPrimary, darkOnPrimary, false), dark, AetherColorRole.OnPrimary, 0.55f);
                EqualRoleColor("focus.accent.invalidOverridesFilled", AetherFocusHighlight.ResolveAccent(
                    light, null, true, lightPrimary, lightOnPrimary, true), light, AetherColorRole.Danger);
                AetherOverrides localColor = new AetherOverrides();
                localColor.WithColor(AetherColorRole.Primary, "#123456");
                EqualColor("focus.accent.override", AetherFocusHighlight.ResolveAccent(
                    light, localColor, false, lightPrimary, lightOnPrimary, false), "#123456");

                Rect rect = new Rect(0f, 0f, 100f, 40f);
                Color accent = AetherColor.FromHex("#20577f");
                AetherMeshData lMesh = AetherFocusHighlight.BuildMesh(rect, 12f, accent, false, AetherColor.FromHex("#202b3b"));
                Check("focus.mesh.nonEmpty", !lMesh.IsEmpty);
                Check("focus.mesh.quadCount", lMesh.VertexCount % 4 == 0, "vertices=" + lMesh.VertexCount);
                EqualInt("focus.mesh.indexPairs", lMesh.IndexCount, lMesh.VertexCount / 4 * 6);

                float minX = float.MaxValue;
                float maxX = float.MinValue;
                float minY = float.MaxValue;
                float maxY = float.MinValue;
                float maxAlpha = 0f;
                bool hasZeroAlpha = false;
                bool hasPeakAlpha = false;
                bool rgbUniform = true;
                bool leftEdge = false;
                bool bottomEdge = false;
                bool topHalf = false;
                bool rightHalf = false;
                Color32 baseTint = lMesh.Vertices[0].tint;
                for (int i = 0; i < lMesh.VertexCount; i++)
                {
                    Vertex v = lMesh.Vertices[i];
                    float vx = v.position.x;
                    float vy = v.position.y;
                    float alpha = v.tint.a / 255f;
                    if (vx < minX) minX = vx;
                    if (vx > maxX) maxX = vx;
                    if (vy < minY) minY = vy;
                    if (vy > maxY) maxY = vy;
                    if (alpha > maxAlpha) maxAlpha = alpha;
                    if (alpha <= 0.001f) hasZeroAlpha = true;
                    if (alpha >= 0.9f) hasPeakAlpha = true;
                    if (v.tint.r != baseTint.r || v.tint.g != baseTint.g || v.tint.b != baseTint.b) rgbUniform = false;
                    if (vx <= 1.5f && vy >= 19f && vy <= 30f) leftEdge = true;
                    if (vy >= 39f && vx >= 20f && vx <= 51f) bottomEdge = true;
                    if (vy < 18.5f) topHalf = true;
                    if (vx > 51.5f) rightHalf = true;
                }
                Check("focus.mesh.lHasLeftEdge", leftEdge);
                Check("focus.mesh.lHasBottomEdge", bottomEdge);
                Check("focus.mesh.lNoTopHalf", !topHalf, "minY=" + minY.ToString("0.##", CultureInfo.InvariantCulture));
                Check("focus.mesh.lNoRightHalf", !rightHalf, "maxX=" + maxX.ToString("0.##", CultureInfo.InvariantCulture));
                Check("focus.mesh.lMinX", minX >= -1.6f && minX <= 0.1f);
                Check("focus.mesh.lMaxX", maxX >= 49f && maxX <= 51.5f);
                Check("focus.mesh.lMinY", minY >= 18.5f && minY <= 20.5f);
                Check("focus.mesh.lMaxY", maxY >= 39f && maxY <= 41.5f);
                Check("focus.mesh.fadeToZero", hasZeroAlpha);
                Check("focus.mesh.peakAlpha", hasPeakAlpha && Math.Abs(maxAlpha - 0.95f) < 0.02f,
                    "maxAlpha=" + maxAlpha.ToString("0.###", CultureInfo.InvariantCulture));
                Check("focus.mesh.uniformRgb", rgbUniform);
                EqualColor("focus.mesh.accentRgb", new Color(baseTint.r / 255f, baseTint.g / 255f, baseTint.b / 255f, 1f),
                    "#20577f");

                Color softAccent = AetherColor.WithAlpha(accent, 0.55f);
                AetherMeshData softMesh = AetherFocusHighlight.BuildMesh(rect, 12f, softAccent, false, Color.white);
                float softMax = 0f;
                for (int i = 0; i < softMesh.VertexCount; i++)
                {
                    float a = softMesh.Vertices[i].tint.a / 255f;
                    if (a > softMax) softMax = a;
                }
                Check("focus.mesh.softAccentPreserved", softMax >= 0.5f && softMax <= 0.6f,
                    "softMax=" + softMax.ToString("0.###", CultureInfo.InvariantCulture));

                AetherMeshData zeroRadius = AetherFocusHighlight.BuildMesh(rect, 0f, accent, false, Color.white);
                Check("focus.mesh.zeroRadiusNonEmpty", !zeroRadius.IsEmpty);
                float zeroMaxY = 0f;
                float zeroMaxX = 0f;
                for (int i = 0; i < zeroRadius.VertexCount; i++)
                {
                    if (zeroRadius.Vertices[i].position.y > zeroMaxY) zeroMaxY = zeroRadius.Vertices[i].position.y;
                    if (zeroRadius.Vertices[i].position.x > zeroMaxX) zeroMaxX = zeroRadius.Vertices[i].position.x;
                }
                Check("focus.mesh.zeroRadiusBottom", zeroMaxY >= 39f && zeroMaxY <= 41.5f);
                Check("focus.mesh.zeroRadiusLeftHalf", zeroMaxX >= 49f && zeroMaxX <= 51.5f);

                Color hcColor = AetherColor.FromHex("#202b3b");
                AetherMeshData hcMesh = AetherFocusHighlight.BuildMesh(rect, 12f, accent, true, hcColor);
                Check("focus.hc.nonEmpty", !hcMesh.IsEmpty);
                float hcMinX = float.MaxValue;
                float hcMaxX = float.MinValue;
                float hcMinY = float.MaxValue;
                float hcMaxY = float.MinValue;
                bool hcOpaque = true;
                bool hcRgb = true;
                Color32 hcBase = hcMesh.Vertices[0].tint;
                for (int i = 0; i < hcMesh.VertexCount; i++)
                {
                    Vertex v = hcMesh.Vertices[i];
                    if (v.position.x < hcMinX) hcMinX = v.position.x;
                    if (v.position.x > hcMaxX) hcMaxX = v.position.x;
                    if (v.position.y < hcMinY) hcMinY = v.position.y;
                    if (v.position.y > hcMaxY) hcMaxY = v.position.y;
                    if (v.tint.a != 255) hcOpaque = false;
                    if (v.tint.r != hcBase.r || v.tint.g != hcBase.g || v.tint.b != hcBase.b) hcRgb = false;
                }
                Check("focus.hc.outlineSpansTop", hcMinY <= -1.0f && hcMaxY >= 41.0f);
                Check("focus.hc.outlineSpansWidth", hcMinX <= -1.0f && hcMaxX >= 101.0f);
                Check("focus.hc.opaque", hcOpaque);
                Check("focus.hc.uniformRgb", hcRgb);
                EqualColor("focus.hc.color", new Color(hcBase.r / 255f, hcBase.g / 255f, hcBase.b / 255f, 1f), "#202b3b");

                AetherFocusRingElement ringOutside = new AetherFocusRingElement(AetherFocusPlacement.Outside);
                EqualBool("focusRing.outside.left", ringOutside.style.left.value.value == -2f);
                EqualBool("focusRing.outside.right", ringOutside.style.right.value.value == -2f);
                EqualBool("focusRing.ignorePicking", ringOutside.pickingMode == PickingMode.Ignore);
                EqualBool("focusRing.hasMesh", ringOutside.HasMeshGenerator);
                EqualBool("focusRing.defaultHidden", ringOutside.FocusVisible == false);
                ringOutside.SetFocus(true, accent, false, hcColor, 12, false);
                EqualBool("focusRing.visible", ringOutside.FocusVisible, true);
                EqualBool("focusRing.displayFlex", ringOutside.style.display.value == DisplayStyle.Flex);
                EqualBool("focusRing.outside.radius", ringOutside.MeshedRadiusPx == 14);
                Close("focusRing.stroke", ringOutside.StrokeWidth, 2.0);
                AetherMeshData preview = ringOutside.BuildMesh(new Rect(0, 0, 104f, 44f));
                Check("focusRing.previewNonEmpty", !preview.IsEmpty);
                ringOutside.SetFocus(true, accent, true, hcColor, 12, true);
                EqualBool("focusRing.hcFlag", ringOutside.HighContrast, true);
                EqualBool("focusRing.reducedFlag", ringOutside.ReducedMotion, true);
                Close("focusRing.hcStroke", ringOutside.StrokeWidth, 3.0);
                AetherMeshData hcPreview = ringOutside.BuildMesh(new Rect(0, 0, 104f, 44f));
                Check("focusRing.hcPreviewNonEmpty", !hcPreview.IsEmpty);
                EqualInt("focusRing.hcPreviewAlpha", hcPreview.Vertices[0].tint.a, 255);
                ringOutside.SetFocus(false, accent, false, hcColor, 12, false);
                EqualBool("focusRing.hidden", ringOutside.style.display.value == DisplayStyle.None);

                AetherFocusRingElement ringInside = new AetherFocusRingElement(AetherFocusPlacement.Inside);
                EqualBool("focusRing.inside.left", ringInside.style.left.value.value == 2f);
                EqualBool("focusRing.inside.right", ringInside.style.right.value.value == 2f);
                ringInside.SetFocus(true, accent, false, hcColor, 12, false);
                EqualBool("focusRing.inside.radius", ringInside.MeshedRadiusPx == 10);

                // Surface wash mesh
                AetherMeshData wash = AetherMeshBuilder.BuildSurfaceWash(
                    rect, 12f, light.Color(AetherColorRole.Mist), light.Color(AetherColorRole.Peach),
                    0.12f, 0.05f, 0.14f, AetherTokens.HighlightColor(AetherThemeMode.Light),
                    AetherTokens.HighlightOpacity(AetherThemeMode.Light));
                Check("wash.mesh.nonEmpty", !wash.IsEmpty);
                Check("wash.mesh.vertices", wash.VertexCount >= 5);
                Check("wash.mesh.triangleSoup", wash.VertexCount % 3 == 0);
                EqualInt("wash.mesh.indices", wash.IndexCount, wash.VertexCount);
                bool washAlphaPositive = false;
                bool washVaries = false;
                Color32 firstWash = wash.Vertices[0].tint;
                for (int i = 0; i < wash.VertexCount; i++)
                {
                    Vertex v = wash.Vertices[i];
                    if (v.tint.a > 0) washAlphaPositive = true;
                    if (v.tint.r != firstWash.r || v.tint.g != firstWash.g || v.tint.b != firstWash.b
                        || v.tint.a != firstWash.a) washVaries = true;
                }
                Check("wash.mesh.alphaPositive", washAlphaPositive);
                Check("wash.mesh.gradientVaries", washVaries);
                bool washInBounds = true;
                for (int i = 0; i < wash.VertexCount; i++)
                {
                    Vertex v = wash.Vertices[i];
                    if (v.position.x < -0.01f || v.position.x > 100.01f
                        || v.position.y < -0.01f || v.position.y > 40.01f)
                    {
                        washInBounds = false;
                    }
                }
                Check("wash.mesh.inBounds", washInBounds);
                AetherMeshData emptyWash = AetherMeshBuilder.BuildSurfaceWash(
                    rect, 12f, Color.white, Color.white, 0f, 0f, 0f, Color.white, 0f);
                Check("wash.mesh.emptyWhenNoOpacity", emptyWash.IsEmpty);
                AetherMeshData hcWash = AetherMeshBuilder.BuildSurfaceWash(
                    rect, 12f, Color.white, Color.white, 0f, 0f, 0f, Color.white, 0f);
                Check("wash.mesh.highContrastEmpty", hcWash.IsEmpty);

                AetherMeshData line = AetherMeshBuilder.BuildPolyline(
                    new List<Vector2> { new Vector2(0, 0), new Vector2(10, 0) }, Color.white, 2f);
                EqualInt("mesh.polyline.vertices", line.VertexCount, 4);
                EqualInt("mesh.polyline.indices", line.IndexCount, 6);
                Check("mesh.polyline.nonEmpty", !line.IsEmpty);
                Check("mesh.polyline.empty", AetherMeshBuilder.BuildPolyline(
                    new List<Vector2> { new Vector2(0, 0) }, Color.white, 2f).IsEmpty);

                AetherSurfaceWashElement washElement = new AetherSurfaceWashElement();
                EqualBool("washElement.ignorePicking", washElement.pickingMode == PickingMode.Ignore);
                EqualBool("washElement.hasMesh", washElement.HasMeshGenerator);
                washElement.Configure(12, light.Color(AetherColorRole.Mist), light.Color(AetherColorRole.Peach),
                    0.12f, 0.05f, 0.14f, AetherTokens.HighlightColor(AetherThemeMode.Light),
                    AetherTokens.HighlightOpacity(AetherThemeMode.Light));
                EqualInt("washElement.radius", washElement.RadiusPx, 12);
                EqualColor("washElement.tint", washElement.TintColor, AetherColor.ToHex(light.Color(AetherColorRole.Mist)));
                washElement.SetActive(true);
                EqualBool("washElement.active", washElement.WashEnabled);
                EqualBool("washElement.display", washElement.style.display.value == DisplayStyle.Flex);
                Check("washElement.buildNonEmpty", !washElement.BuildMesh(rect).IsEmpty);
                washElement.SetActive(false);
                EqualBool("washElement.displayOff", washElement.style.display.value == DisplayStyle.None);
            }

            // -----------------------------------------------------------------
            // Reduced motion / high contrast / reduced transparency
            // -----------------------------------------------------------------

            private void TestReducedMotionHighContrast()
            {
                AetherTheme light = AetherTheme.Light();
                AetherTheme reduced = light.WithReducedMotion(true);
                AetherTheme hc = light.WithHighContrast(true);
                AetherTheme blur = light.WithBackdropBlurAvailable(true);
                AetherTheme reducedTransparency = blur.WithReducedTransparency(true);

                EqualInt("reduced.fast", AetherEasing.FastDuration(true), 0);
                EqualInt("reduced.slow", AetherEasing.SlowDuration(true), 0);
                Close("reduced.pressScale", AetherEasing.PressScale(true), 1.0);

                AetherButton reducedButton = new AetherButton("静", AetherButtonVariant.Primary, reduced);
                EqualInt("reduced.button.transition", reducedButton.TransitionDurationMs, 0);
                EqualInt("reduced.button.slow", reducedButton.SlowDurationMs, 0);
                Close("reduced.button.pressScale", reducedButton.PressScale, 1.0);
                reducedButton.SetPressed(true);
                Close("reduced.button.currentScale", reducedButton.CurrentPressScale, 1.0);
                reducedButton.SetShowFocusRing(true);
                EqualBool("reduced.button.ringReduced", reducedButton.FocusRing.ReducedMotion, true);
                EqualBool("reduced.button.ringVisible", reducedButton.FocusRing.FocusVisible, true);

                AetherSwitch reducedSwitch = new AetherSwitch(reduced);
                reducedSwitch.SetChecked(true, true);
                Close("reduced.switch.progress", reducedSwitch.KnobProgress, 1.0);
                reducedSwitch.SetShowFocusRing(true);
                EqualBool("reduced.switch.ringReduced", reducedSwitch.FocusRing.ReducedMotion, true);

                AetherProgress reducedProgress = new AetherProgress(reduced);
                reducedProgress.SetValue(0.75, true);
                Close("reduced.progress.immediate", reducedProgress.DisplayedValue, 0.75);
                EqualBool("reduced.progress.notAnimating", reducedProgress.IsAnimating == false);

                AetherSlider reducedSlider = new AetherSlider(reduced);
                reducedSlider.SetValue(40, true);
                Close("reduced.slider.immediate", reducedSlider.DisplayedValue, 40.0);
                reducedSlider.SetDragging(true);
                Close("reduced.slider.thumbScale", reducedSlider.ThumbScale, 1.0);

                AetherTabs reducedTabs = new AetherTabs(reduced);
                reducedTabs.AddTab("一");
                reducedTabs.SetShowFocusRing(0, true);
                EqualBool("reduced.tabs.ringReduced", reducedTabs.Items[0].FocusRing.ReducedMotion, true);

                AetherCard hcCard = new AetherCard(hc.WithContainerMode(AetherContainerMode.On));
                EqualBool("hc.card.shellVisible", hcCard.ContainerSurfaceVisible, true);
                EqualBool("hc.card.washOff", hcCard.SurfaceWash.WashEnabled, false);
                Close("hc.card.fillAlpha", hcCard.AppliedFillColor.a, 1.0);
                EqualString("hc.card.reason", hcCard.SurfaceApplication.FallbackReason, "high-contrast");

                AetherButton hcButton = new AetherButton("高对比", AetherButtonVariant.Primary, hc);
                hcButton.SetShowFocusRing(true);
                EqualBool("hc.button.ringFlag", hcButton.FocusRing.HighContrast, true);
                Check("hc.button.ringOutline", !hcButton.FocusRing.BuildMesh(new Rect(0, 0, 100, 40)).IsEmpty);
                EqualInt("hc.button.ringOutlineAlpha",
                    hcButton.FocusRing.BuildMesh(new Rect(0, 0, 100, 40)).Vertices[0].tint.a, 255);

                AetherBadge hcBadge = new AetherBadge("状态", AetherBadgeTone.Success, hc);
                EqualBool("hc.badge.washOff", hcBadge.SurfaceWash.WashEnabled, false);
                Close("hc.badge.fillAlpha", hcBadge.AppliedFillColor.a, 1.0);

                AetherAlert hcAlert = new AetherAlert("提示", AetherAlertTone.Danger, hc);
                EqualBool("hc.alert.washOff", hcAlert.SurfaceWash.WashEnabled, false);
                Close("hc.alert.fillAlpha", hcAlert.AppliedFillColor.a, 1.0);

                AetherTextField hcField = new AetherTextField("输入", hc);
                EqualBool("hc.textField.washOff", hcField.SurfaceWash.WashEnabled, false);
                Close("hc.textField.fillAlpha", hcField.AppliedFillColor.a, 1.0);
                EqualBool("hc.textField.ringHighContrast", hcField.FocusRing.HighContrast, true);

                AetherTabs hcTabs = new AetherTabs(hc.WithContainerMode(AetherContainerMode.On));
                hcTabs.AddTab("一");
                EqualBool("hc.tabs.washOff", hcTabs.TabBarWash.WashEnabled, false);
                Close("hc.tabs.fillAlpha", hcTabs.TabBarFillColor.a, 1.0);

                AetherList hcList = new AetherList(hc.WithContainerMode(AetherContainerMode.On));
                hcList.AddItem("一");
                EqualBool("hc.list.washOff", hcList.SurfaceWash.WashEnabled, false);
                Close("hc.list.fillAlpha", hcList.ContentBackgroundColor.a, 1.0);

                Close("reducedTransparency.button.fillAlpha",
                    new AetherButton("按钮", AetherButtonVariant.Primary, reducedTransparency).AppliedFillColor.a, 1.0);
                EqualString("reducedTransparency.button.reason",
                    new AetherButton("按钮", AetherButtonVariant.Primary, reducedTransparency).SurfaceApplication.FallbackReason,
                    "reduced-transparency");
                AetherCard rtCard = new AetherCard(reducedTransparency.WithContainerMode(AetherContainerMode.On));
                Close("reducedTransparency.card.fillAlpha", rtCard.AppliedFillColor.a, 1.0);
                EqualBool("reducedTransparency.card.wash", rtCard.SurfaceWash.WashEnabled, true);
                rtCard.SetTransparencyOverride(AetherTransparencyLevel.Ultra);
                Close("reducedTransparency.localOverrideCannotBypass", rtCard.AppliedFillColor.a, 1.0);
                EqualString("reducedTransparency.localOverride.reason", rtCard.SurfaceApplication.FallbackReason, "reduced-transparency");
                rtCard.SetSurfaceModeOverride(AetherSurfaceMode.Solid);
                Close("reducedTransparency.solidStillOpaque", rtCard.AppliedFillColor.a, 1.0);
                AetherTextField rtField = new AetherTextField("输入", reducedTransparency);
                Close("reducedTransparency.textField.fillAlpha", rtField.AppliedFillColor.a, 1.0);
                AetherBadge rtBadge = new AetherBadge("成功", AetherBadgeTone.Success, reducedTransparency);
                Close("reducedTransparency.badge.fillAlpha", rtBadge.AppliedFillColor.a, 1.0);
                AetherSwitch rtSwitch = new AetherSwitch(reducedTransparency);
                Close("reducedTransparency.switch.trackAlpha", rtSwitch.TrackColor.a, 1.0);
                AetherTabs rtTabs = new AetherTabs(reducedTransparency.WithContainerMode(AetherContainerMode.On));
                rtTabs.AddTab("一");
                Close("reducedTransparency.tabs.fillAlpha", rtTabs.TabBarFillColor.a, 1.0);
                AetherList rtList = new AetherList(reducedTransparency.WithContainerMode(AetherContainerMode.On));
                rtList.AddItem("一");
                Close("reducedTransparency.list.fillAlpha", rtList.ContentBackgroundColor.a, 1.0);

                AetherProgress blurProgress = new AetherProgress(0.5, blur);
                Check("blur.progress.alphaFallback", blurProgress.FillElement.style.backgroundColor.value.a < 0.9f);
                EqualBool("blur.progress.blurAppliedZero", blurProgress.AppliedBlurRadius == 0);
                EqualBool("blur.progress.fallbackMarked", blurProgress.BackdropBlurFallbackActive);
            }

            // -----------------------------------------------------------------
            // Overrides precedence + theme propagation
            // -----------------------------------------------------------------

            private void TestOverridesAndThemePropagation()
            {
                AetherTheme light = AetherTheme.Light();

                AetherTheme themed = light.WithColorOverride(AetherColorRole.Surface, "#112233");
                AetherCard themedCard = new AetherCard(themed.WithContainerMode(AetherContainerMode.On));
                EqualColor("override.themeFill", themedCard.AppliedFillColor, "#112233");
                themedCard.SetColorOverride(AetherColorRole.Surface, "#445566");
                EqualColor("override.localFill", themedCard.AppliedFillColor, "#445566");
                themedCard.SetOverrides(new AetherOverrides().WithColor(AetherColorRole.Surface, "#778899"));
                EqualColor("override.overridesFill", themedCard.AppliedFillColor, "#778899");
                themedCard.SetColorOverride(AetherColorRole.Surface, "#aabbcc");
                EqualColor("override.localOverridesFill", themedCard.AppliedFillColor, "#aabbcc");
                themedCard.ClearLocalOverrides();
                EqualColor("override.clearRestoresTheme", themedCard.AppliedFillColor, "#112233");

                AetherTheme blurTheme = light.WithBackdropBlurAvailable(true);
                AetherCard overrideCard = new AetherCard(blurTheme);
                AetherOverrides combined = new AetherOverrides();
                combined.WithSurfaceMode(AetherSurfaceMode.Mica)
                    .WithTransparencyLevel(AetherTransparencyLevel.Frosted)
                    .WithRadiusMode(AetherRadiusMode.Subtle)
                    .WithContainerMode(AetherContainerMode.On);
                overrideCard.SetOverrides(combined);
                EqualInt("override.surfaceMode", (int)overrideCard.ResolvedSurface.SurfaceMode, (int)AetherSurfaceMode.Mica);
                EqualInt("override.transparency", (int)overrideCard.ResolvedSurface.TransparencyLevel, (int)AetherTransparencyLevel.Frosted);
                EqualBool("override.container", overrideCard.ContainerShellEnabled, true);
                EqualInt("override.radius", overrideCard.ResolveRadius(AetherRadiusShape.Panel), 10);
                EqualInt("override.radiusApplied", overrideCard.AppliedRadiusPx, 10);
                Close("override.fillOpacity", overrideCard.ResolvedSurface.FillOpacity, 0.84);

                overrideCard.SetSurfaceModeOverride(AetherSurfaceMode.Ultra);
                EqualInt("override.localSurfaceWins", (int)overrideCard.ResolvedSurface.SurfaceMode, (int)AetherSurfaceMode.Ultra);
                overrideCard.SetTransparencyOverride(AetherTransparencyLevel.Ultra);
                EqualInt("override.localTransparencyWins",
                    (int)overrideCard.ResolvedSurface.TransparencyLevel, (int)AetherTransparencyLevel.Ultra);
                overrideCard.SetRadiusModeOverride(AetherRadiusMode.Default);
                EqualInt("override.localRadiusWins", overrideCard.ResolveRadius(AetherRadiusShape.Panel), 24);
                overrideCard.SetContainerModeOverride(AetherContainerMode.Off);
                EqualBool("override.localContainerWins", overrideCard.ContainerShellEnabled, false);
                overrideCard.SetSurfaceModeOverride(null);
                overrideCard.SetTransparencyOverride(null);
                overrideCard.SetRadiusModeOverride(null);
                overrideCard.SetContainerModeOverride(null);
                EqualInt("override.restoreSurface", (int)overrideCard.ResolvedSurface.SurfaceMode, (int)AetherSurfaceMode.Mica);
                EqualInt("override.restoreTransparency",
                    (int)overrideCard.ResolvedSurface.TransparencyLevel, (int)AetherTransparencyLevel.Frosted);
                EqualInt("override.restoreRadius", overrideCard.ResolveRadius(AetherRadiusShape.Panel), 10);
                EqualBool("override.restoreContainer", overrideCard.ContainerShellEnabled, true);
                overrideCard.ClearLocalOverrides();
                EqualInt("override.clearAllSurface", (int)overrideCard.ResolvedSurface.SurfaceMode, (int)AetherSurfaceMode.Frosted);
                EqualInt("override.clearAllRadius", overrideCard.ResolveRadius(AetherRadiusShape.Panel), 24);
                EqualBool("override.clearAllContainer", overrideCard.ContainerShellEnabled, false);
                EqualInt("override.themeParity.surface", (int)overrideCard.ResolvedSurface.SurfaceMode,
                    (int)blurTheme.ResolveSurface().SurfaceMode);
                EqualInt("override.themeParity.radius", overrideCard.ResolveRadius(AetherRadiusShape.Panel),
                    blurTheme.ResolveRadius(AetherRadiusShape.Panel));
                EqualInt("override.themeParity.container", (int)overrideCard.EffectiveContainerMode,
                    (int)blurTheme.ResolveContainerMode());

                AetherButton themeButton = new AetherButton("主题", AetherButtonVariant.Primary, light);
                EqualRoleColorAlpha("propagation.button.lightFill", themeButton.BackgroundColor,
                    light, AetherColorRole.Primary, 1.0f);
                AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush);
                themeButton.SetTheme(darkBlush);
                EqualColor("propagation.button.darkBlushFill", themeButton.BackgroundColor,
                    AetherPalette.ResolveHex(AetherPaletteName.Blush, AetherThemeMode.Dark, AetherColorRole.Primary));
                EqualColor("propagation.button.text", themeButton.TextColor,
                    AetherPalette.ResolveHex(AetherPaletteName.Blush, AetherThemeMode.Dark, AetherColorRole.OnPrimary));

                AetherCard densityCard = new AetherCard("标题", light);
                EqualInt("propagation.card.beforePadding", densityCard.ContentPadding, 24);
                densityCard.SetTheme(light.WithDensity(AetherDensity.Spacious));
                EqualInt("propagation.card.afterPadding", densityCard.ContentPadding, 32);
                Close("propagation.card.afterPaddingStyle", StyleLengthValue(densityCard.style.paddingLeft), 32.0);

                AetherTabs themeTabs = new AetherTabs(light);
                themeTabs.AddTab("一");
                themeTabs.SetTheme(darkBlush);
                EqualRoleColorAlpha("propagation.tabs.selectedFill",
                    themeTabs.Items[0].AppliedBackgroundColor,
                    darkBlush, AetherColorRole.Surface, 1.0f);

                AetherTextField themeField = new AetherTextField("占位", light);
                themeField.SetTheme(darkBlush);
                EqualRoleColorAlpha("propagation.textField.fill", themeField.AppliedFillColor,
                    darkBlush, AetherColorRole.Surface, 1.0f);
                EqualRoleColor("propagation.textField.text", themeField.TextColor,
                    darkBlush, AetherColorRole.Text);

                AetherAlert themeAlert = new AetherAlert("提示", AetherAlertTone.Success, light);
                themeAlert.SetTheme(darkBlush);
                EqualRoleColor("propagation.alert.text", themeAlert.TextColor,
                    darkBlush, AetherColorRole.Success);
                EqualRoleColorAlpha("propagation.alert.fill", themeAlert.AppliedFillColor,
                    darkBlush, AetherColorRole.SuccessSoft, 1.0f);

                AetherSlider themeSlider = new AetherSlider(light);
                themeSlider.SetTheme(darkBlush);
                EqualRoleColorAlpha("propagation.slider.fill", themeSlider.FillColor,
                    darkBlush, AetherColorRole.Primary, 1.0f);

                EqualString("tokens.languageTag", AetherTokens.DesignLanguageTag, "language/v0.1.0");
                EqualString("tokens.packageVersion", AetherTokens.LibraryVersion, "0.1.1");
                EqualInt("tokens.radiusPanelDefault", AetherTokens.RadiusXl, 24);
                EqualInt("tokens.radiusControlDefault", AetherTokens.RadiusMd, 12);
                EqualInt("tokens.radiusMicroDefault", AetherTokens.RadiusSm, 8);
                EqualInt("tokens.motionFast", AetherTokens.MotionFastMs, 140);
                EqualInt("tokens.motionSlow", AetherTokens.MotionSlowMs, 220);
                Close("tokens.pressScale", AetherTokens.MotionPressScale, 0.98);
            }
        }
    }
}
