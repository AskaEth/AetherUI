// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI.Tests
{
    /// <summary>
    /// Editor-only verification runner for the content surface component assembly
    /// (AetherEmptyState, AetherStat, AetherSummary, AetherDetailHeader, AetherContentPanel).
    /// Invoke from Tuanjie/Unity batchmode:
    /// -executeMethod Aether.UI.Tests.AetherContentTestRunner.Run
    /// </summary>
    public static class AetherContentTestRunner
    {
        public static void Run()
        {
            AetherTestSuite.Run("content component", suite =>
            {
                TestLimitations(suite);
                TestEmptyState(suite);
                TestStat(suite);
                TestSummary(suite);
                TestDetailHeader(suite);
                TestContentPanel(suite);
            });
        }

        private static void TestLimitations(AetherTestSuite s)
        {
            s.EqualBool("limits.backdropBlurSupported", AetherStyle.BackdropBlurSupported, false);
            s.Check("limits.blurNote", !string.IsNullOrEmpty(AetherContentLimitations.BackdropBlurNote)
                && AetherContentLimitations.BackdropBlurNote.Contains("backdrop blur"));
            s.Check("limits.svgNote", AetherContentLimitations.SvgNote.Contains("SVG"));
            s.Check("limits.fontNote", AetherContentLimitations.FontNote.Contains("font"));
            s.Check("limits.shadowNote", AetherContentLimitations.ShadowNote.Contains("box-shadow"));
            s.Check("limits.textLayoutNote", !string.IsNullOrEmpty(AetherContentLimitations.TextLayoutNote));
            s.Check("limits.scrollNote", AetherContentLimitations.ScrollNote.Contains("ScrollView"));
            s.Check("limits.animationNote", AetherContentLimitations.AnimationNote.Contains("Reduced motion"));
            s.Check("limits.pathNote", AetherContentLimitations.PathEditorNote.Contains("AetherPathListEditor"));
        }

        private static void TestEmptyState(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTheme dark = AetherTheme.Dark();

            AetherEmptyState empty = new AetherEmptyState(light);
            s.EqualBool("empty.default.toneNeutral", empty.Tone == AetherStatusTone.Neutral);
            s.EqualBool("empty.default.iconPrism", empty.Icon == AetherEmptyStateIcon.Prism);
            s.EqualBool("empty.title.hidden", empty.TitleElement.style.display.value == DisplayStyle.None);
            s.EqualBool("empty.description.hidden", empty.DescriptionElement.style.display.value == DisplayStyle.None);
            s.EqualBool("empty.actions.hidden", empty.ActionsRow.style.display.value == DisplayStyle.None);
            s.EqualInt("empty.actionCount", empty.ActionCount, 0);
            s.EqualBool("empty.containerOff", empty.ContainerShellEnabled, false);
            s.EqualBool("empty.visibleOff", empty.ContainerSurfaceVisible, false);
            s.Close("empty.fillAlpha", empty.ContentBackgroundColor.a, 0.0);
            s.EqualInt("empty.radius", empty.EffectiveRadiusPx, 24);
            s.EqualInt("empty.iconRadius", empty.IconRadiusPx, 24);
            s.EqualBool("empty.icon.sizeW", empty.IconElement.style.width.value.value == 48f);
            s.EqualBool("empty.icon.sizeH", empty.IconElement.style.height.value.value == 48f);
            s.EqualRoleColor("empty.icon.fillNeutral", empty.IconFillColor, light, AetherColorRole.Soft);
            s.EqualRoleColor("empty.icon.glyphNeutral", empty.IconColor, light, AetherColorRole.Accent);
            s.EqualRoleColor("empty.iconElement.fill", AetherTestSuite.ColorOf(empty.IconElement), light, AetherColorRole.Soft);
            s.EqualRoleColor("empty.titleColor", empty.TitleColor, light, AetherColorRole.Text);
            s.EqualRoleColor("empty.descriptionColor", empty.DescriptionColor, light, AetherColorRole.Muted);
            s.EqualString("empty.accessibleName", empty.AccessibleName, "Empty state");
            s.EqualString("empty.accessibleDesc", empty.AccessibleDescription, "Aether empty state");
            s.EqualInt("empty.transitionMs", empty.TransitionDurationMs, 140);
            s.Close("empty.toneProgress", empty.ToneProgress, 1.0);
            s.EqualBool("empty.notAnimating", empty.IsAnimating, false);

            Rect rect = new Rect(0f, 0f, 48f, 48f);
            s.Check("empty.iconMesh.nonEmpty", !empty.BuildIconMesh(rect).IsEmpty);
            AetherEmptyStateIcon[] icons =
            {
                AetherEmptyStateIcon.Prism,
                AetherEmptyStateIcon.Inbox,
                AetherEmptyStateIcon.Search,
                AetherEmptyStateIcon.Alert,
                AetherEmptyStateIcon.Check,
            };
            for (int i = 0; i < icons.Length; i++)
            {
                empty.Icon = icons[i];
                AetherMeshData mesh = empty.BuildIconMesh(rect);
                s.Check("empty.icon." + icons[i] + ".nonEmpty", !mesh.IsEmpty);
                bool inBounds = true;
                for (int v = 0; v < mesh.VertexCount; v++)
                {
                    Vector3 p = mesh.Vertices[v].position;
                    if (p.x < -2.5f || p.x > 50.5f || p.y < -2.5f || p.y > 50.5f)
                    {
                        inBounds = false;
                    }
                }
                s.Check("empty.icon." + icons[i] + ".inBounds", inBounds);
            }
            empty.Icon = AetherEmptyStateIcon.Prism;

            empty.Title = "还没有专注记录";
            s.EqualString("empty.title.text", empty.TitleElement.text, "还没有专注记录");
            s.EqualBool("empty.title.visible", empty.TitleElement.style.display.value == DisplayStyle.Flex);
            s.EqualBool("empty.title.bold", empty.TitleElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            s.Check("empty.title.size", empty.TitleElement.style.fontSize.value.value == 20f);
            s.EqualBool("empty.title.center", empty.TitleElement.style.unityTextAlign.value == TextAnchor.MiddleCenter);
            empty.Description = "完成一次专注后，记录会出现在这里。";
            s.EqualBool("empty.description.visible", empty.DescriptionElement.style.display.value == DisplayStyle.Flex);
            s.EqualString("empty.description.text", empty.DescriptionElement.text, "完成一次专注后，记录会出现在这里。");
            s.Close("empty.description.maxWidth", empty.DescriptionElement.style.maxWidth.value.value, 576.0);
            s.EqualBool("empty.description.wrap", empty.DescriptionElement.style.whiteSpace.value == WhiteSpace.Normal);
            s.EqualBool("empty.description.center", empty.DescriptionElement.style.unityTextAlign.value == TextAnchor.MiddleCenter);
            s.EqualString("empty.accessibleNameTitle", empty.AccessibleName, "还没有专注记录");
            s.EqualString("empty.accessibleDescText", empty.AccessibleDescription, "完成一次专注后，记录会出现在这里。");

            int toneEvents = 0;
            AetherStatusTone lastTone = AetherStatusTone.Neutral;
            empty.ToneChanged += tone =>
            {
                toneEvents++;
                lastTone = tone;
            };
            empty.SetTone(AetherStatusTone.Success);
            s.EqualInt("empty.tone.events", toneEvents, 1);
            s.EqualBool("empty.tone.last", lastTone == AetherStatusTone.Success);
            s.Close("empty.tone.progressImmediateUnattached", empty.ToneProgress, 1.0);
            s.EqualBool("empty.tone.notAnimating", empty.IsAnimating, false);
            s.EqualRoleColor("empty.tone.successFill", empty.IconFillColor, light, AetherColorRole.SuccessSoft);
            s.EqualRoleColor("empty.tone.successGlyph", empty.IconColor, light, AetherColorRole.Success);
            empty.SetTone(AetherStatusTone.Warning);
            s.EqualRoleColor("empty.tone.warningFill", empty.IconFillColor, light, AetherColorRole.WarningSoft);
            s.EqualRoleColor("empty.tone.warningGlyph", empty.IconColor, light, AetherColorRole.Warning);
            empty.SetTone(AetherStatusTone.Danger);
            s.EqualRoleColor("empty.tone.dangerFill", empty.IconFillColor, light, AetherColorRole.DangerSoft);
            s.EqualRoleColor("empty.tone.dangerGlyph", empty.IconColor, light, AetherColorRole.Danger);
            empty.SetToneImmediate(AetherStatusTone.Neutral);
            s.EqualInt("empty.tone.immediateNoEvent", toneEvents, 3);
            s.EqualRoleColor("empty.tone.immediateFill", empty.IconFillColor, light, AetherColorRole.Soft);
            empty.SetTone(AetherStatusTone.Danger);
            s.EqualRoleColor("empty.tone.dangerBeforeBlend", empty.IconFillColor, light, AetherColorRole.DangerSoft);
            empty.SetToneProgress(0.5);
            s.Close("empty.tone.blendProgress", empty.ToneProgress, 0.5);
            Color neutralFill = light.Color(AetherColorRole.Soft);
            Color dangerFill = light.Color(AetherColorRole.DangerSoft);
            s.CloseColor("empty.tone.blendFill", empty.IconFillColor, AetherColor.Mix(neutralFill, dangerFill, 0.5f));
            Color neutralGlyph = light.Color(AetherColorRole.Accent);
            Color dangerGlyph = light.Color(AetherColorRole.Danger);
            s.CloseColor("empty.tone.blendGlyph", empty.IconColor, AetherColor.Mix(neutralGlyph, dangerGlyph, 0.5f));
            empty.SetToneProgress(1.5);
            s.Close("empty.tone.progressClamp", empty.ToneProgress, 1.0);

            int actionClicks = 0;
            AetherButton retry = empty.AddAction("重试", AetherButtonVariant.Primary);
            retry.Clicked += button => actionClicks++;
            s.EqualInt("empty.actions.count1", empty.ActionCount, 1);
            s.EqualBool("empty.actions.visible", empty.ActionsRow.style.display.value == DisplayStyle.Flex);
            s.EqualString("empty.action.text", retry.Text, "重试");
            s.EqualBool("empty.action.theme", retry.Theme == light);
            s.Close("empty.action.marginRight", retry.style.marginRight.value.value, 0.0);
            AetherButton cancel = empty.AddAction("取消", AetherButtonVariant.Secondary);
            s.EqualInt("empty.actions.count2", empty.ActionCount, 2);
            s.Close("empty.action0.marginRight", retry.style.marginRight.value.value, 8.0);
            s.Close("empty.action1.marginRight", cancel.style.marginRight.value.value, 0.0);
            retry.PerformClick();
            s.EqualInt("empty.action.click", actionClicks, 1);
            s.EqualBool("empty.actions.rowCenter", empty.ActionsRow.style.justifyContent.value == Justify.Center);
            s.EqualBool("empty.actions.wrap", empty.ActionsRow.style.flexWrap.value == Wrap.Wrap);
            s.EqualBool("empty.actions.remove", empty.RemoveAction(cancel));
            s.EqualInt("empty.actions.countAfterRemove", empty.ActionCount, 1);
            s.EqualBool("empty.actions.removeUnknown", empty.RemoveAction(cancel), false);
            empty.ClearActions();
            s.EqualInt("empty.actions.countAfterClear", empty.ActionCount, 0);
            s.EqualBool("empty.actions.hiddenAfterClear", empty.ActionsRow.style.display.value == DisplayStyle.None);

            empty.SetContainerModeOverride(AetherContainerMode.On);
            s.EqualBool("empty.containerOn.visible", empty.ContainerSurfaceVisible, true);
            s.EqualRoleColorAlpha("empty.containerOn.fill", empty.ContentBackgroundColor, light, AetherColorRole.Surface, 1.0f);
            s.EqualBool("empty.containerOn.wash", empty.SurfaceWash.WashEnabled, true);
            empty.SetContainerModeOverride(AetherContainerMode.Off);
            s.EqualBool("empty.containerOff.visible", empty.ContainerSurfaceVisible, false);

            AetherTheme blur = light.WithBackdropBlurAvailable(true);
            AetherEmptyState blurEmpty = new AetherEmptyState(blur, "模糊", "说明", AetherStatusTone.Danger);
            blurEmpty.SetContainerModeOverride(AetherContainerMode.On);
            s.Close("empty.blur.fillAlpha", blurEmpty.ContentBackgroundColor.a, 0.40);
            s.EqualBool("empty.blur.fallback", blurEmpty.BackdropBlurFallbackActive, true);
            s.EqualInt("empty.blur.appliedBlur", blurEmpty.AppliedBlurRadius, 0);
            s.EqualString("empty.blur.reason", blurEmpty.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            s.EqualBool("empty.blur.wash", blurEmpty.SurfaceWash.WashEnabled, true);
            s.Close("empty.blur.statusFillAlpha", blurEmpty.IconFillColor.a, blurEmpty.ResolvedSurface.StatusOpacity);

            AetherEmptyState hcEmpty = new AetherEmptyState(light.WithContainerMode(AetherContainerMode.On).WithHighContrast(true), "高对比", "", AetherStatusTone.Success);
            s.EqualBool("empty.hc.washOff", hcEmpty.SurfaceWash.WashEnabled, false);
            s.Close("empty.hc.fillAlpha", hcEmpty.ContentBackgroundColor.a, 1.0);
            s.EqualString("empty.hc.reason", hcEmpty.SurfaceApplication.FallbackReason, "high-contrast");

            AetherEmptyState rtEmpty = new AetherEmptyState(blur.WithReducedTransparency(true).WithContainerMode(AetherContainerMode.On));
            s.Close("empty.rt.fillAlpha", rtEmpty.ContentBackgroundColor.a, 1.0);
            s.EqualString("empty.rt.reason", rtEmpty.SurfaceApplication.FallbackReason, "reduced-transparency");
            s.Close("empty.rt.softFillAlpha", rtEmpty.IconFillColor.a, 1.0);

            AetherEmptyState darkEmpty = new AetherEmptyState(dark.WithContainerMode(AetherContainerMode.On), "深色", "说明");
            s.EqualRoleColorAlpha("empty.dark.fill", darkEmpty.ContentBackgroundColor, dark, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("empty.dark.title", darkEmpty.TitleColor, dark, AetherColorRole.Text);
            s.EqualRoleColor("empty.dark.iconGlyph", darkEmpty.IconColor, dark, AetherColorRole.Accent);

            AetherEmptyState subtleEmpty = new AetherEmptyState(light.WithRadiusMode(AetherRadiusMode.Subtle));
            s.EqualInt("empty.subtle.radius", subtleEmpty.EffectiveRadiusPx, 10);
            subtleEmpty.SetRadiusModeOverride(AetherRadiusMode.None);
            s.EqualInt("empty.none.radius", subtleEmpty.EffectiveRadiusPx, 0);

            empty.SetToneImmediate(AetherStatusTone.Neutral);
            empty.SetContainerModeOverride(AetherContainerMode.On);
            empty.SetColorOverride(AetherColorRole.Accent, "#ff0000");
            s.EqualColor("empty.colorOverride.iconGlyph", empty.IconColor, "#ff0000");
            empty.ClearLocalOverrides();
            s.EqualBool("empty.clearOverrides.containerOff", empty.ContainerShellEnabled, false);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush).WithContainerMode(AetherContainerMode.On);
            AetherEmptyState themeEmpty = new AetherEmptyState(light, "主题", "说明");
            AetherButton themeAction = themeEmpty.AddAction("操作", AetherButtonVariant.Primary);
            themeEmpty.SetTheme(darkBlush);
            s.EqualRoleColorAlpha("empty.theme.fill", themeEmpty.ContentBackgroundColor, darkBlush, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("empty.theme.title", themeEmpty.TitleColor, darkBlush, AetherColorRole.Text);
            s.EqualBool("empty.theme.actionTheme", themeAction.Theme == darkBlush);
            s.EqualRoleColor("empty.theme.actionText", themeAction.TextColor, darkBlush, AetherColorRole.OnPrimary);

            themeEmpty.SetEnabled(false);
            s.Close("empty.disabled.opacity", themeEmpty.style.opacity.value, 0.55);
            s.EqualBool("empty.disabled.actionDisabled", themeAction.enabledSelf, false);
            themeEmpty.SetEnabled(true);
            s.EqualBool("empty.enabled.actionEnabled", themeAction.enabledSelf, true);

            AetherTheme reduced = light.WithReducedMotion(true);
            AetherEmptyState reducedEmpty = new AetherEmptyState(reduced, "减少动效", "", AetherStatusTone.Success);
            reducedEmpty.SetTone(AetherStatusTone.Danger);
            s.EqualInt("empty.reduced.transitionMs", reducedEmpty.TransitionDurationMs, 0);
            s.Close("empty.reduced.progressImmediate", reducedEmpty.ToneProgress, 1.0);
            s.EqualBool("empty.reduced.notAnimating", reducedEmpty.IsAnimating, false);
        }

        private static void TestStat(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTheme dark = AetherTheme.Dark();

            AetherStat stat = new AetherStat(light);
            s.EqualString("stat.default.label", stat.Label, "");
            s.EqualString("stat.default.value", stat.Value, "");
            s.EqualString("stat.default.trend", stat.Trend, "");
            s.EqualBool("stat.default.trendNeutral", stat.TrendTone == AetherStatusTone.Neutral);
            s.EqualBool("stat.label.hidden", stat.LabelElement.style.display.value == DisplayStyle.None);
            s.EqualBool("stat.value.hidden", stat.ValueElement.style.display.value == DisplayStyle.None);
            s.EqualBool("stat.trend.hidden", stat.TrendElement.style.display.value == DisplayStyle.None);
            s.EqualBool("stat.meta.hidden", stat.MetaElement.style.display.value == DisplayStyle.None);
            s.EqualBool("stat.footer.hidden", stat.FooterElement.style.display.value == DisplayStyle.None);
            s.EqualBool("stat.containerOff", stat.ContainerShellEnabled, false);
            s.EqualBool("stat.visibleOff", stat.ContainerSurfaceVisible, false);
            s.Close("stat.fillAlpha", stat.ContentBackgroundColor.a, 0.0);
            s.EqualInt("stat.radius", stat.EffectiveRadiusPx, 24);
            s.EqualInt("stat.trendRadius", stat.TrendRadiusPx, 8);
            s.EqualBool("stat.trend.height", stat.TrendElement.style.height.value.value == 24f);
            s.EqualString("stat.accessibleName", stat.AccessibleName, "Stat");
            s.EqualString("stat.accessibleDesc", stat.AccessibleDescription, "Aether stat");
            s.Close("stat.trendProgress", stat.TrendProgress, 1.0);
            s.EqualBool("stat.notAnimating", stat.IsAnimating, false);

            stat.Label = "今日专注";
            stat.Value = "45 分钟";
            stat.Trend = "+12%";
            stat.Meta = "较昨日增加 5 分钟";
            stat.Footer = "目标：60 分钟";
            s.EqualString("stat.label.text", stat.LabelElement.text, "今日专注");
            s.EqualBool("stat.label.visible", stat.LabelElement.style.display.value == DisplayStyle.Flex);
            s.EqualBool("stat.label.bold", stat.LabelElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            s.EqualRoleColor("stat.label.color", stat.LabelColor, light, AetherColorRole.Muted);
            s.EqualString("stat.value.text", stat.ValueElement.text, "45 分钟");
            s.EqualBool("stat.value.visible", stat.ValueElement.style.display.value == DisplayStyle.Flex);
            s.Close("stat.value.fontSize", stat.ValueElement.style.fontSize.value.value, 32.0);
            s.EqualBool("stat.value.bold", stat.ValueElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            s.EqualRoleColor("stat.value.color", stat.ValueColor, light, AetherColorRole.Text);
            s.EqualBool("stat.trend.visible", stat.TrendElement.style.display.value == DisplayStyle.Flex);
            s.EqualString("stat.trend.text", stat.TrendLabelElement.text, "+12%");
            s.EqualBool("stat.trend.bold", stat.TrendLabelElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            s.EqualRoleColor("stat.trend.fillNeutral", stat.TrendFillColor, light, AetherColorRole.Soft);
            s.EqualRoleColor("stat.trend.textNeutral", stat.TrendTextColor, light, AetherColorRole.Text);
            s.Check("stat.trend.pillFill", stat.TrendElement.style.backgroundColor.value.a > 0.99f);
            s.Close("stat.trend.paddingLeft", stat.TrendElement.style.paddingLeft.value.value, 8.0);
            s.EqualBool("stat.meta.visible", stat.MetaElement.style.display.value == DisplayStyle.Flex);
            s.EqualString("stat.meta.text", stat.MetaElement.text, "较昨日增加 5 分钟");
            s.EqualRoleColor("stat.meta.color", stat.MetaColor, light, AetherColorRole.Muted);
            s.EqualBool("stat.footer.visible", stat.FooterElement.style.display.value == DisplayStyle.Flex);
            s.EqualString("stat.footer.text", stat.FooterElement.text, "目标：60 分钟");
            s.EqualBool("stat.footer.wrap", stat.FooterElement.style.whiteSpace.value == WhiteSpace.Normal);
            s.EqualString("stat.accessibleNameSet", stat.AccessibleName, "今日专注");
            ContainsCheck(s, "stat.accessibleDescSet", stat.AccessibleDescription, "45 分钟");
            ContainsCheck(s, "stat.accessibleDescTrend", stat.AccessibleDescription, "+12%");

            int toneEvents = 0;
            AetherStatusTone lastTone = AetherStatusTone.Neutral;
            stat.TrendToneChanged += tone =>
            {
                toneEvents++;
                lastTone = tone;
            };
            stat.SetTrendTone(AetherStatusTone.Success);
            s.EqualInt("stat.trendTone.events", toneEvents, 1);
            s.EqualBool("stat.trendTone.last", lastTone == AetherStatusTone.Success);
            s.Close("stat.trendTone.progress", stat.TrendProgress, 1.0);
            s.EqualRoleColor("stat.trendTone.successFill", stat.TrendFillColor, light, AetherColorRole.SuccessSoft);
            s.EqualRoleColor("stat.trendTone.successText", stat.TrendTextColor, light, AetherColorRole.Success);
            stat.SetTrendTone(AetherStatusTone.Warning);
            s.EqualRoleColor("stat.trendTone.warningFill", stat.TrendFillColor, light, AetherColorRole.WarningSoft);
            s.EqualRoleColor("stat.trendTone.warningText", stat.TrendTextColor, light, AetherColorRole.Warning);
            stat.SetTrendTone(AetherStatusTone.Danger);
            s.EqualRoleColor("stat.trendTone.dangerFill", stat.TrendFillColor, light, AetherColorRole.DangerSoft);
            s.EqualRoleColor("stat.trendTone.dangerText", stat.TrendTextColor, light, AetherColorRole.Danger);
            stat.SetTrendTone(AetherStatusTone.Danger);
            s.EqualInt("stat.trendTone.sameNoEvent", toneEvents, 3);
            stat.SetTrendToneImmediate(AetherStatusTone.Neutral);
            s.EqualInt("stat.trendTone.immediateNoEvent", toneEvents, 3);
            s.EqualRoleColor("stat.trendTone.immediateFill", stat.TrendFillColor, light, AetherColorRole.Soft);
            stat.SetTrendTone(AetherStatusTone.Danger);
            stat.SetTrendProgress(0.5);
            s.Close("stat.trendTone.blendProgress", stat.TrendProgress, 0.5);
            Color neutralFill = light.Color(AetherColorRole.Soft);
            Color dangerFill = light.Color(AetherColorRole.DangerSoft);
            s.CloseColor("stat.trendTone.blendFill", stat.TrendFillColor, AetherColor.Mix(neutralFill, dangerFill, 0.5f));
            Color neutralText = light.Color(AetherColorRole.Text);
            Color dangerText = light.Color(AetherColorRole.Danger);
            s.CloseColor("stat.trendTone.blendText", stat.TrendTextColor, AetherColor.Mix(neutralText, dangerText, 0.5f));
            stat.SetTrendProgress(-1.0);
            s.Close("stat.trendTone.progressClampLow", stat.TrendProgress, 0.0);

            stat.Trend = "";
            s.EqualBool("stat.trend.emptyHidden", stat.TrendElement.style.display.value == DisplayStyle.None);
            stat.Trend = "+5%";
            s.EqualBool("stat.trend.reshown", stat.TrendElement.style.display.value == DisplayStyle.Flex);

            stat.SetContainerModeOverride(AetherContainerMode.On);
            s.EqualBool("stat.containerOn.visible", stat.ContainerSurfaceVisible, true);
            s.EqualRoleColorAlpha("stat.containerOn.fill", stat.ContentBackgroundColor, light, AetherColorRole.Surface, 1.0f);
            s.EqualBool("stat.containerOn.wash", stat.SurfaceWash.WashEnabled, true);
            stat.SetContainerModeOverride(AetherContainerMode.Off);
            s.EqualBool("stat.containerOff.visible", stat.ContainerSurfaceVisible, false);

            AetherTheme blur = light.WithBackdropBlurAvailable(true);
            AetherStat blurStat = new AetherStat(blur.WithContainerMode(AetherContainerMode.On), "标签", "值");
            blurStat.Trend = "+1";
            blurStat.TrendTone = AetherStatusTone.Success;
            s.Close("stat.blur.fillAlpha", blurStat.ContentBackgroundColor.a, 0.40);
            s.EqualBool("stat.blur.fallback", blurStat.BackdropBlurFallbackActive, true);
            s.EqualInt("stat.blur.appliedBlur", blurStat.AppliedBlurRadius, 0);
            s.EqualString("stat.blur.reason", blurStat.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            s.Close("stat.blur.trendFillAlpha", blurStat.TrendFillColor.a, blurStat.ResolvedSurface.StatusOpacity);

            AetherStat hcStat = new AetherStat(light.WithContainerMode(AetherContainerMode.On).WithHighContrast(true), "标签", "值");
            s.EqualBool("stat.hc.washOff", hcStat.SurfaceWash.WashEnabled, false);
            s.Close("stat.hc.fillAlpha", hcStat.ContentBackgroundColor.a, 1.0);
            s.EqualString("stat.hc.reason", hcStat.SurfaceApplication.FallbackReason, "high-contrast");

            AetherStat rtStat = new AetherStat(blur.WithReducedTransparency(true).WithContainerMode(AetherContainerMode.On), "标签", "值");
            s.Close("stat.rt.fillAlpha", rtStat.ContentBackgroundColor.a, 1.0);
            s.EqualString("stat.rt.reason", rtStat.SurfaceApplication.FallbackReason, "reduced-transparency");

            AetherStat darkStat = new AetherStat(dark.WithContainerMode(AetherContainerMode.On), "深色", "12");
            darkStat.Trend = "+3";
            s.EqualRoleColorAlpha("stat.dark.fill", darkStat.ContentBackgroundColor, dark, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("stat.dark.value", darkStat.ValueColor, dark, AetherColorRole.Text);
            s.EqualRoleColor("stat.dark.label", darkStat.LabelColor, dark, AetherColorRole.Muted);
            s.EqualRoleColor("stat.dark.trendFill", darkStat.TrendFillColor, dark, AetherColorRole.Soft);
            s.Close("stat.dark.trendFillAlpha", darkStat.TrendFillColor.a, 1.0);

            AetherStat subtleStat = new AetherStat(light.WithRadiusMode(AetherRadiusMode.Subtle));
            s.EqualInt("stat.subtle.radius", subtleStat.EffectiveRadiusPx, 10);
            s.EqualInt("stat.subtle.trendRadius", subtleStat.TrendRadiusPx, 3);
            subtleStat.SetRadiusModeOverride(AetherRadiusMode.None);
            s.EqualInt("stat.none.radius", subtleStat.EffectiveRadiusPx, 0);
            s.EqualInt("stat.none.trendRadius", subtleStat.TrendRadiusPx, 0);

            stat.SetContainerModeOverride(AetherContainerMode.On);
            stat.SetColorOverride(AetherColorRole.Surface, "#112233");
            s.EqualColor("stat.colorOverride.fill", stat.ContentBackgroundColor, "#112233");
            stat.ClearLocalOverrides();
            s.EqualBool("stat.clearOverrides.containerOff", stat.ContainerShellEnabled, false);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush).WithContainerMode(AetherContainerMode.On);
            AetherStat themeStat = new AetherStat(light, "主题", "10");
            themeStat.Trend = "+2";
            themeStat.TrendTone = AetherStatusTone.Warning;
            themeStat.SetTheme(darkBlush);
            s.EqualRoleColorAlpha("stat.theme.fill", themeStat.ContentBackgroundColor, darkBlush, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("stat.theme.value", themeStat.ValueColor, darkBlush, AetherColorRole.Text);
            s.EqualRoleColor("stat.theme.trendText", themeStat.TrendTextColor, darkBlush, AetherColorRole.Warning);

            themeStat.SetEnabled(false);
            s.Close("stat.disabled.opacity", themeStat.style.opacity.value, 0.55);
            themeStat.SetEnabled(true);
            s.Close("stat.enabled.opacity", themeStat.style.opacity.value, 1.0);

            AetherTheme reduced = light.WithReducedMotion(true);
            AetherStat reducedStat = new AetherStat(reduced, "减少", "1");
            reducedStat.Trend = "+1";
            reducedStat.SetTrendTone(AetherStatusTone.Danger);
            s.EqualInt("stat.reduced.transitionMs", reducedStat.TransitionDurationMs, 0);
            s.Close("stat.reduced.progress", reducedStat.TrendProgress, 1.0);
            s.EqualBool("stat.reduced.notAnimating", reducedStat.IsAnimating, false);
        }

        private static void TestSummary(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTheme dark = AetherTheme.Dark();

            AetherSummary summary = new AetherSummary(light);
            s.EqualString("summary.default.title", summary.Title, "");
            s.EqualString("summary.default.note", summary.Note, "");
            s.EqualString("summary.default.status", summary.Status, "");
            s.EqualBool("summary.default.modeRows", summary.Mode == AetherSummaryMode.Rows);
            s.EqualBool("summary.title.hidden", summary.TitleElement.style.display.value == DisplayStyle.None);
            s.EqualBool("summary.note.hidden", summary.NoteElement.style.display.value == DisplayStyle.None);
            s.EqualBool("summary.status.hidden", summary.StatusElement.style.display.value == DisplayStyle.None);
            s.EqualBool("summary.items.hidden", summary.ItemsContainer.style.display.value == DisplayStyle.None);
            s.EqualInt("summary.itemCount", summary.ItemCount, 0);
            s.EqualBool("summary.containerOff", summary.ContainerShellEnabled, false);
            s.EqualBool("summary.visibleOff", summary.ContainerSurfaceVisible, false);
            s.Close("summary.fillAlpha", summary.ContentBackgroundColor.a, 0.0);
            s.EqualInt("summary.radius", summary.EffectiveRadiusPx, 24);
            s.EqualInt("summary.itemRadius", summary.ItemRadiusPx, 12);
            s.EqualInt("summary.statusRadius", summary.StatusRadiusPx, 8);
            s.EqualString("summary.accessibleName", summary.AccessibleName, "Summary");
            s.EqualString("summary.accessibleDesc", summary.AccessibleDescription, "Aether summary");
            s.Close("summary.statusProgress", summary.StatusProgress, 1.0);
            s.EqualBool("summary.notAnimating", summary.IsAnimating, false);

            summary.Title = "今日摘要";
            summary.Note = "基于今日专注记录";
            s.EqualString("summary.title.text", summary.TitleElement.text, "今日摘要");
            s.EqualBool("summary.title.visible", summary.TitleElement.style.display.value == DisplayStyle.Flex);
            s.EqualBool("summary.title.bold", summary.TitleElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            s.EqualRoleColor("summary.title.color", summary.TitleColor, light, AetherColorRole.Text);
            s.EqualBool("summary.note.visible", summary.NoteElement.style.display.value == DisplayStyle.Flex);
            s.EqualString("summary.note.text", summary.NoteElement.text, "基于今日专注记录");
            s.EqualRoleColor("summary.note.color", summary.NoteColor, light, AetherColorRole.Muted);
            s.Close("summary.note.marginTop", summary.NoteElement.style.marginTop.value.value, 4.0);
            s.EqualBool("summary.note.wrap", summary.NoteElement.style.whiteSpace.value == WhiteSpace.Normal);

            int itemEvents = 0;
            summary.ItemsChanged += () => itemEvents++;
            s.EqualInt("summary.add0", summary.AddItem("目标", "45 分钟"), 0);
            s.EqualInt("summary.add1", summary.AddItem("状态", "完成", AetherStatusTone.Success), 1);
            s.EqualInt("summary.add2", summary.AddItem("趋势", "+12%", "较昨日", AetherStatusTone.Warning), 2);
            s.EqualInt("summary.add3", summary.AddItem(new AetherSummaryItem("风险", "高", "备注", AetherStatusTone.Danger)), 3);
            s.EqualInt("summary.itemCount4", summary.ItemCount, 4);
            s.EqualInt("summary.itemEvents", itemEvents, 4);
            s.EqualBool("summary.items.visible", summary.ItemsContainer.style.display.value == DisplayStyle.Flex);
            s.EqualString("summary.item0.key", summary.ItemKeyLabelAt(0).text, "目标");
            s.EqualString("summary.item0.value", summary.ItemValueLabelAt(0).text, "45 分钟");
            s.EqualBool("summary.item0.valueBold", summary.ItemValueLabelAt(0).style.unityFontStyleAndWeight.value == FontStyle.Bold);
            s.EqualBool("summary.item0.metaHidden", summary.ItemMetaLabelAt(0).style.display.value == DisplayStyle.None);
            s.EqualString("summary.item2.meta", summary.ItemMetaLabelAt(2).text, "较昨日");
            s.EqualBool("summary.item2.metaVisible", summary.ItemMetaLabelAt(2).style.display.value == DisplayStyle.Flex);
            s.EqualBool("summary.item1.valueColorSuccess",
                summary.ItemValueColorAt(1) == light.Color(AetherColorRole.Success));
            s.EqualBool("summary.item2.valueColorWarning",
                summary.ItemValueColorAt(2) == light.Color(AetherColorRole.Warning));
            s.EqualBool("summary.item3.valueColorDanger",
                summary.ItemValueColorAt(3) == light.Color(AetherColorRole.Danger));
            s.EqualRoleColor("summary.item0.valueColorNeutral", summary.ItemValueColorAt(0), light, AetherColorRole.Text);
            s.EqualRoleColor("summary.item0.fill", summary.ItemBackgroundColorAt(0), light, AetherColorRole.Soft);
            s.Close("summary.item0.paddingLeft", summary.ItemElementAt(0).style.paddingLeft.value.value, 12.0);
            s.Close("summary.item0.paddingTop", summary.ItemElementAt(0).style.paddingTop.value.value, 8.0);
            s.Close("summary.item0.radius", summary.ItemElementAt(0).style.borderTopLeftRadius.value.value, 12.0);
            s.EqualBool("summary.rows.flexColumn", summary.ItemsContainer.style.flexDirection.value == FlexDirection.Column);
            s.EqualBool("summary.rows.basis", Mathf.Abs(summary.ItemElementAt(0).style.flexBasis.value.value - 100f) < 0.1f);
            s.Close("summary.rows.item0.marginBottom", summary.ItemElementAt(0).style.marginBottom.value.value, 4.0);
            s.Close("summary.rows.item3.marginBottom", summary.ItemElementAt(3).style.marginBottom.value.value, 0.0);
            s.EqualString("summary.itemAt", summary.ItemAt(1).Key, "状态");
            s.EqualBool("summary.itemAtInvalid", summary.ItemAt(9) == null);
            s.EqualString("summary.item0.accessibleDesc", summary.AccessibleDescription, "Aether summary");

            summary.Mode = AetherSummaryMode.Grid;
            s.EqualBool("summary.grid.row", summary.ItemsContainer.style.flexDirection.value == FlexDirection.Row);
            s.EqualBool("summary.grid.wrap", summary.ItemsContainer.style.flexWrap.value == Wrap.Wrap);
            s.Check("summary.grid.basis", Mathf.Abs(summary.ItemElementAt(0).style.flexBasis.value.value - 47f) < 0.1f);
            s.Close("summary.grid.marginRight", summary.ItemElementAt(0).style.marginRight.value.value, 8.0);
            s.Close("summary.grid.marginBottom", summary.ItemElementAt(0).style.marginBottom.value.value, 8.0);
            summary.Mode = AetherSummaryMode.Rows;

            summary.SetStatus("进行中", AetherStatusTone.Neutral);
            s.EqualBool("summary.status.visible", summary.StatusElement.style.display.value == DisplayStyle.Flex);
            s.EqualString("summary.status.text", summary.StatusLabelElement.text, "进行中");
            s.EqualRoleColor("summary.status.fillNeutral", summary.StatusFillColor, light, AetherColorRole.Soft);
            s.EqualRoleColor("summary.status.textNeutral", summary.StatusTextColor, light, AetherColorRole.Text);
            s.EqualBool("summary.status.bold", summary.StatusLabelElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            s.EqualBool("summary.status.height", summary.StatusElement.style.height.value.value == 24f);
            ContainsCheck(s, "summary.accessibleDescStatus", summary.AccessibleDescription, "进行中");

            int statusEvents = 0;
            AetherStatusTone lastStatusTone = AetherStatusTone.Neutral;
            summary.StatusToneChanged += tone =>
            {
                statusEvents++;
                lastStatusTone = tone;
            };
            summary.SetStatus("已完成", AetherStatusTone.Success);
            s.EqualInt("summary.status.events", statusEvents, 1);
            s.EqualBool("summary.status.lastTone", lastStatusTone == AetherStatusTone.Success);
            s.EqualRoleColor("summary.status.successFill", summary.StatusFillColor, light, AetherColorRole.SuccessSoft);
            s.EqualRoleColor("summary.status.successText", summary.StatusTextColor, light, AetherColorRole.Success);
            s.Close("summary.status.progress", summary.StatusProgress, 1.0);
            summary.SetStatus("警告", AetherStatusTone.Warning);
            s.EqualRoleColor("summary.status.warningFill", summary.StatusFillColor, light, AetherColorRole.WarningSoft);
            summary.SetStatus("失败", AetherStatusTone.Danger);
            s.EqualRoleColor("summary.status.dangerFill", summary.StatusFillColor, light, AetherColorRole.DangerSoft);
            s.EqualRoleColor("summary.status.dangerText", summary.StatusTextColor, light, AetherColorRole.Danger);
            summary.SetStatusImmediate("中性", AetherStatusTone.Neutral);
            s.EqualInt("summary.status.immediateNoEvent", statusEvents, 3);
            summary.SetStatus("危险", AetherStatusTone.Danger);
            summary.SetStatusProgress(0.5);
            s.Close("summary.status.blendProgress", summary.StatusProgress, 0.5);
            Color neutralFill = light.Color(AetherColorRole.Soft);
            Color dangerFill = light.Color(AetherColorRole.DangerSoft);
            s.CloseColor("summary.status.blendFill", summary.StatusFillColor, AetherColor.Mix(neutralFill, dangerFill, 0.5f));
            Color neutralText = light.Color(AetherColorRole.Text);
            Color dangerText = light.Color(AetherColorRole.Danger);
            s.CloseColor("summary.status.blendText", summary.StatusTextColor, AetherColor.Mix(neutralText, dangerText, 0.5f));
            summary.SetStatusProgress(2.0);
            s.Close("summary.status.progressClamp", summary.StatusProgress, 1.0);
            summary.StatusTone = AetherStatusTone.Success;
            s.EqualRoleColor("summary.status.propertyTone", summary.StatusTextColor, light, AetherColorRole.Success);
            summary.Status = "";
            s.EqualBool("summary.status.emptyHidden", summary.StatusElement.style.display.value == DisplayStyle.None);
            summary.Status = "恢复";
            s.EqualBool("summary.status.reshown", summary.StatusElement.style.display.value == DisplayStyle.Flex);

            summary.SetContainerModeOverride(AetherContainerMode.On);
            s.EqualBool("summary.containerOn.visible", summary.ContainerSurfaceVisible, true);
            s.EqualRoleColorAlpha("summary.containerOn.fill", summary.ContentBackgroundColor, light, AetherColorRole.Surface, 1.0f);
            s.EqualBool("summary.containerOn.wash", summary.SurfaceWash.WashEnabled, true);
            s.EqualRoleColor("summary.containerOn.itemFill", summary.ItemBackgroundColorAt(0), light, AetherColorRole.Soft);
            summary.SetContainerModeOverride(AetherContainerMode.Off);
            s.EqualBool("summary.containerOff.visible", summary.ContainerSurfaceVisible, false);

            AetherTheme blur = light.WithBackdropBlurAvailable(true);
            AetherSummary blurSummary = new AetherSummary(blur.WithContainerMode(AetherContainerMode.On), "模糊", "");
            blurSummary.AddItem("键", "值");
            blurSummary.SetStatus("状态", AetherStatusTone.Success);
            s.Close("summary.blur.fillAlpha", blurSummary.ContentBackgroundColor.a, 0.40);
            s.EqualBool("summary.blur.fallback", blurSummary.BackdropBlurFallbackActive, true);
            s.EqualInt("summary.blur.appliedBlur", blurSummary.AppliedBlurRadius, 0);
            s.EqualString("summary.blur.reason", blurSummary.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            s.Close("summary.blur.itemFillAlpha", blurSummary.ItemBackgroundColorAt(0).a, blurSummary.ResolvedSurface.SoftOpacity);

            AetherSummary hcSummary = new AetherSummary(light.WithContainerMode(AetherContainerMode.On).WithHighContrast(true), "高对比", "");
            hcSummary.AddItem("键", "值", AetherStatusTone.Danger);
            s.EqualBool("summary.hc.washOff", hcSummary.SurfaceWash.WashEnabled, false);
            s.Close("summary.hc.fillAlpha", hcSummary.ContentBackgroundColor.a, 1.0);
            s.EqualString("summary.hc.reason", hcSummary.SurfaceApplication.FallbackReason, "high-contrast");

            AetherSummary rtSummary = new AetherSummary(blur.WithReducedTransparency(true).WithContainerMode(AetherContainerMode.On), "减少", "");
            s.Close("summary.rt.fillAlpha", rtSummary.ContentBackgroundColor.a, 1.0);
            s.EqualString("summary.rt.reason", rtSummary.SurfaceApplication.FallbackReason, "reduced-transparency");

            AetherSummary darkSummary = new AetherSummary(dark.WithContainerMode(AetherContainerMode.On), "深色", "");
            darkSummary.AddItem("键", "值");
            darkSummary.SetStatus("状态", AetherStatusTone.Success);
            s.EqualRoleColorAlpha("summary.dark.fill", darkSummary.ContentBackgroundColor, dark, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("summary.dark.title", darkSummary.TitleColor, dark, AetherColorRole.Text);
            s.EqualBool("summary.dark.itemFillAlpha", darkSummary.ItemBackgroundColorAt(0).a > 0.99f);
            s.EqualRoleColor("summary.dark.statusText", darkSummary.StatusTextColor, dark, AetherColorRole.Success);

            AetherSummary subtleSummary = new AetherSummary(light.WithRadiusMode(AetherRadiusMode.Subtle));
            subtleSummary.AddItem("键", "值");
            s.EqualInt("summary.subtle.radius", subtleSummary.EffectiveRadiusPx, 10);
            s.EqualInt("summary.subtle.itemRadius", subtleSummary.ItemRadiusPx, 6);
            s.EqualInt("summary.subtle.statusRadius", subtleSummary.StatusRadiusPx, 3);
            subtleSummary.SetRadiusModeOverride(AetherRadiusMode.None);
            s.EqualInt("summary.none.radius", subtleSummary.EffectiveRadiusPx, 0);
            s.EqualInt("summary.none.itemRadius", subtleSummary.ItemRadiusPx, 0);

            AetherSummary clearSummary = new AetherSummary(light, "清空", "");
            int clearEvents = 0;
            clearSummary.ItemsChanged += () => clearEvents++;
            clearSummary.ClearItems();
            s.EqualInt("summary.clear.emptyNoEvent", clearEvents, 0);
            clearSummary.AddItem("一", "1");
            clearSummary.AddItem("二", "2");
            clearSummary.ClearItems();
            s.EqualInt("summary.clear.count", clearSummary.ItemCount, 0);
            s.EqualInt("summary.clear.events", clearEvents, 3);
            s.EqualBool("summary.clear.hidden", clearSummary.ItemsContainer.style.display.value == DisplayStyle.None);

            summary.SetContainerModeOverride(AetherContainerMode.On);
            summary.SetColorOverride(AetherColorRole.Surface, "#112233");
            s.EqualColor("summary.colorOverride.fill", summary.ContentBackgroundColor, "#112233");
            summary.ClearLocalOverrides();
            s.EqualBool("summary.clearOverrides.containerOff", summary.ContainerShellEnabled, false);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush).WithContainerMode(AetherContainerMode.On);
            AetherSummary themeSummary = new AetherSummary(light, "主题", "");
            themeSummary.AddItem("键", "值");
            themeSummary.SetStatus("状态", AetherStatusTone.Warning);
            themeSummary.SetTheme(darkBlush);
            s.EqualRoleColorAlpha("summary.theme.fill", themeSummary.ContentBackgroundColor, darkBlush, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("summary.theme.title", themeSummary.TitleColor, darkBlush, AetherColorRole.Text);
            s.EqualRoleColor("summary.theme.statusText", themeSummary.StatusTextColor, darkBlush, AetherColorRole.Warning);

            themeSummary.SetEnabled(false);
            s.Close("summary.disabled.opacity", themeSummary.style.opacity.value, 0.55);
            themeSummary.SetEnabled(true);
            s.Close("summary.enabled.opacity", themeSummary.style.opacity.value, 1.0);

            AetherTheme reduced = light.WithReducedMotion(true);
            AetherSummary reducedSummary = new AetherSummary(reduced, "减少", "");
            reducedSummary.SetStatus("状态", AetherStatusTone.Neutral);
            reducedSummary.SetStatus("完成", AetherStatusTone.Success);
            s.EqualInt("summary.reduced.transitionMs", reducedSummary.TransitionDurationMs, 0);
            s.Close("summary.reduced.progress", reducedSummary.StatusProgress, 1.0);
            s.EqualBool("summary.reduced.notAnimating", reducedSummary.IsAnimating, false);
        }

        private static void TestDetailHeader(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTheme dark = AetherTheme.Dark();

            AetherDetailHeader header = new AetherDetailHeader(light);
            s.EqualString("detail.default.title", header.Title, "");
            s.EqualString("detail.default.description", header.Description, "");
            s.EqualString("detail.default.eyebrow", header.Eyebrow, "");
            s.EqualInt("detail.default.metaCount", header.MetaCount, 0);
            s.EqualInt("detail.default.actionCount", header.ActionCount, 0);
            s.EqualBool("detail.eyebrow.hidden", header.EyebrowElement.style.display.value == DisplayStyle.None);
            s.EqualBool("detail.title.hidden", header.TitleElement.style.display.value == DisplayStyle.None);
            s.EqualBool("detail.description.hidden", header.DescriptionElement.style.display.value == DisplayStyle.None);
            s.EqualBool("detail.meta.hidden", header.MetaElement.style.display.value == DisplayStyle.None);
            s.EqualBool("detail.actions.hidden", header.ActionsRow.style.display.value == DisplayStyle.None);
            s.EqualBool("detail.containerOff", header.ContainerShellEnabled, false);
            s.EqualBool("detail.visibleOff", header.ContainerSurfaceVisible, false);
            s.Close("detail.fillAlpha", header.ContentBackgroundColor.a, 0.0);
            s.EqualInt("detail.radius", header.EffectiveRadiusPx, 24);
            s.EqualInt("detail.coverRadius", header.CoverRadiusPx, 24);
            s.EqualBool("detail.cover.width", header.CoverElement.style.width.value.value == 160f);
            s.EqualBool("detail.cover.height", header.CoverElement.style.height.value.value == 160f);
            s.EqualBool("detail.default.notStacked", header.IsStackedLayout, false);
            s.EqualInt("detail.coverSize.default", header.CoverSizePx, 160);
            s.EqualRoleColor("detail.cover.bg", header.CoverBackgroundColor, light, AetherColorRole.Mist);
            s.EqualRoleColor("detail.cover.placeholder", header.CoverPlaceholderColor, light, AetherColorRole.Muted);
            s.EqualBool("detail.cover.noImage", header.HasCoverImage, false);
            s.Close("detail.cover.progress0", header.CoverProgress, 0.0);
            s.EqualBool("detail.cover.placeholderVisible", header.PlaceholderVisible, true);
            s.EqualBool("detail.cover.wash", header.CoverWashElement.WashEnabled, true);
            s.EqualBool("detail.cover.imageHidden", header.CoverImageElement.style.display.value == DisplayStyle.None);
            s.EqualString("detail.accessibleName", header.AccessibleName, "Detail header");
            s.EqualString("detail.accessibleDesc", header.AccessibleDescription, "Aether detail header");
            Rect coverRect = new Rect(0f, 0f, 160f, 160f);
            AetherMeshData coverMesh = header.BuildCoverPlaceholderMesh(coverRect);
            s.Check("detail.coverMesh.nonEmpty", !coverMesh.IsEmpty);
            bool coverInBounds = true;
            for (int i = 0; i < coverMesh.VertexCount; i++)
            {
                Vector3 p = coverMesh.Vertices[i].position;
                if (p.x < -1f || p.x > 161f || p.y < -1f || p.y > 161f)
                {
                    coverInBounds = false;
                }
            }
            s.Check("detail.coverMesh.inBounds", coverInBounds);
            s.Check("detail.coverMesh.emptyRect", header.BuildCoverPlaceholderMesh(new Rect(0, 0, 0, 0)).IsEmpty);

            header.Eyebrow = "focus";
            header.Title = "今日专注";
            header.Description = "记录今天的专注节奏与完成情况";
            s.EqualString("detail.eyebrow.text", header.EyebrowElement.text, "FOCUS");
            s.EqualBool("detail.eyebrow.visible", header.EyebrowElement.style.display.value == DisplayStyle.Flex);
            s.EqualBool("detail.eyebrow.bold", header.EyebrowElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            s.EqualRoleColor("detail.eyebrow.color", header.EyebrowColor, light, AetherColorRole.Muted);
            s.EqualString("detail.title.text", header.TitleElement.text, "今日专注");
            s.EqualBool("detail.title.visible", header.TitleElement.style.display.value == DisplayStyle.Flex);
            s.EqualBool("detail.title.bold", header.TitleElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            s.EqualRoleColor("detail.title.color", header.TitleColor, light, AetherColorRole.Text);
            s.Close("detail.title.fontSize", header.TitleElement.style.fontSize.value.value, 28.0);
            s.EqualBool("detail.title.wrap", header.TitleElement.style.whiteSpace.value == WhiteSpace.Normal);
            s.EqualString("detail.description.text", header.DescriptionElement.text, "记录今天的专注节奏与完成情况");
            s.EqualBool("detail.description.visible", header.DescriptionElement.style.display.value == DisplayStyle.Flex);
            s.EqualRoleColor("detail.description.color", header.DescriptionColor, light, AetherColorRole.Muted);
            s.Close("detail.description.maxWidth", header.DescriptionElement.style.maxWidth.value.value, 768.0);
            s.EqualBool("detail.description.wrap", header.DescriptionElement.style.whiteSpace.value == WhiteSpace.Normal);
            s.EqualString("detail.accessibleNameTitle", header.AccessibleName, "今日专注");
            s.EqualString("detail.accessibleDescEyebrow", header.AccessibleDescription, "Aether detail header · focus");

            header.SetMeta(new[] { "20 分钟", "", "已完成" });
            s.EqualInt("detail.meta.count", header.MetaCount, 2);
            s.EqualInt("detail.meta.labels", header.MetaLabels.Count, 2);
            s.EqualBool("detail.meta.visible", header.MetaElement.style.display.value == DisplayStyle.Flex);
            s.EqualString("detail.meta.0", header.MetaLabels[0].text, "20 分钟");
            s.EqualString("detail.meta.1", header.MetaLabels[1].text, "已完成");
            s.EqualRoleColor("detail.meta.color", header.MetaColor, light, AetherColorRole.Muted);
            s.Close("detail.meta.marginRight", header.MetaLabels[0].style.marginRight.value.value, 12.0);
            header.AddMeta("标签");
            s.EqualInt("detail.meta.added", header.MetaCount, 3);
            header.AddMeta("");
            s.EqualInt("detail.meta.emptyIgnored", header.MetaCount, 3);
            header.ClearMeta();
            s.EqualInt("detail.meta.cleared", header.MetaCount, 0);
            s.EqualBool("detail.meta.hiddenAfterClear", header.MetaElement.style.display.value == DisplayStyle.None);

            int actionClicks = 0;
            AetherButton start = header.AddAction("开始专注", AetherButtonVariant.Primary);
            start.Clicked += button => actionClicks++;
            s.EqualInt("detail.actions.count1", header.ActionCount, 1);
            s.EqualBool("detail.actions.visible", header.ActionsRow.style.display.value == DisplayStyle.Flex);
            s.EqualString("detail.action0.text", start.Text, "开始专注");
            s.Close("detail.action0.marginRight", start.style.marginRight.value.value, 0.0);
            s.Close("detail.action0.marginBottom", start.style.marginBottom.value.value, 4.0);
            AetherButton edit = header.AddAction("编辑", AetherButtonVariant.Secondary);
            s.EqualInt("detail.actions.count2", header.ActionCount, 2);
            s.Close("detail.action0.marginRight2", start.style.marginRight.value.value, 8.0);
            s.Close("detail.action1.marginRight", edit.style.marginRight.value.value, 0.0);
            start.PerformClick();
            s.EqualInt("detail.action.click", actionClicks, 1);
            s.EqualBool("detail.actions.remove", header.RemoveAction(edit));
            s.EqualInt("detail.actions.countAfterRemove", header.ActionCount, 1);
            header.ClearActions();
            s.EqualInt("detail.actions.countAfterClear", header.ActionCount, 0);
            s.EqualBool("detail.actions.hiddenAfterClear", header.ActionsRow.style.display.value == DisplayStyle.None);

            Texture2D texture = new Texture2D(4, 4);
            int coverEvents = 0;
            bool lastLoaded = false;
            header.CoverLoadedChanged += loaded =>
            {
                coverEvents++;
                lastLoaded = loaded;
            };
            header.SetCoverImage(texture);
            s.EqualInt("detail.cover.events", coverEvents, 1);
            s.EqualBool("detail.cover.loadedFlag", lastLoaded, true);
            s.EqualBool("detail.cover.hasImage", header.HasCoverImage, true);
            s.Close("detail.cover.progressLoadedUnattached", header.CoverProgress, 1.0);
            s.EqualBool("detail.cover.placeholderHidden", header.PlaceholderVisible, false);
            s.EqualBool("detail.cover.imageVisible", header.CoverImageElement.style.display.value == DisplayStyle.Flex);
            s.Close("detail.cover.imageOpacity", header.CoverImageElement.style.opacity.value, 1.0);
            s.EqualBool("detail.cover.notAnimating", header.IsAnimating, false);
            header.SetCoverProgress(0.5);
            s.Close("detail.cover.progressHalf", header.CoverProgress, 0.5);
            s.Close("detail.cover.opacityHalf", header.CoverImageOpacity, 0.5);
            s.Close("detail.cover.imageStyleOpacityHalf", header.CoverImageElement.style.opacity.value, 0.5);
            s.EqualBool("detail.cover.placeholderAtHalf", header.PlaceholderVisible, true);
            header.SetCoverProgress(2.0);
            s.Close("detail.cover.progressClamp", header.CoverProgress, 1.0);
            header.SetCoverImage(null);
            s.EqualInt("detail.cover.eventsNull", coverEvents, 2);
            s.EqualBool("detail.cover.unloadedFlag", lastLoaded, false);
            s.EqualBool("detail.cover.hasImageFalse", header.HasCoverImage, false);
            s.Close("detail.cover.progressNull", header.CoverProgress, 0.0);
            s.EqualBool("detail.cover.imageHiddenNull", header.CoverImageElement.style.display.value == DisplayStyle.None);
            s.EqualBool("detail.cover.placeholderNull", header.PlaceholderVisible, true);

            header.SetLayoutWidth(800f);
            s.EqualBool("detail.layout.wide", header.IsStackedLayout, false);
            s.EqualBool("detail.layout.wideRow", header.style.flexDirection.value == FlexDirection.Row);
            s.EqualBool("detail.layout.wideAlign", header.style.alignItems.value == Align.FlexEnd);
            s.EqualBool("detail.layout.wideCover", header.CoverElement.style.width.value.value == 160f);
            s.Close("detail.layout.wideMarginRight", header.CoverElement.style.marginRight.value.value, 20.0);
            header.SetLayoutWidth(436f);
            s.EqualBool("detail.layout.thresholdWide", header.IsStackedLayout, false);
            header.SetLayoutWidth(435.9f);
            s.EqualBool("detail.layout.narrow", header.IsStackedLayout, true);
            s.EqualInt("detail.layout.narrowCoverSize", header.CoverSizePx, 112);
            s.EqualBool("detail.layout.narrowColumn", header.style.flexDirection.value == FlexDirection.Column);
            s.EqualBool("detail.layout.narrowAlign", header.style.alignItems.value == Align.FlexStart);
            s.EqualBool("detail.layout.narrowCover", header.CoverElement.style.width.value.value == 112f);
            s.EqualBool("detail.layout.narrowCoverH", header.CoverElement.style.height.value.value == 112f);
            s.Close("detail.layout.narrowMarginRight", header.CoverElement.style.marginRight.value.value, 0.0);
            s.Close("detail.layout.narrowMarginBottom", header.CoverElement.style.marginBottom.value.value, 20.0);
            header.SetLayoutWidth(800f);
            s.Close("detail.layout.wideMarginBottom", header.CoverElement.style.marginBottom.value.value, 0.0);

            header.SetContainerModeOverride(AetherContainerMode.On);
            s.EqualBool("detail.containerOn.visible", header.ContainerSurfaceVisible, true);
            s.EqualRoleColorAlpha("detail.containerOn.fill", header.ContentBackgroundColor, light, AetherColorRole.Surface, 1.0f);
            s.EqualBool("detail.containerOn.wash", header.SurfaceWash.WashEnabled, true);
            s.EqualRoleColor("detail.containerOn.coverBg", header.CoverBackgroundColor, light, AetherColorRole.Mist);
            header.SetContainerModeOverride(AetherContainerMode.Off);
            s.EqualBool("detail.containerOff.visible", header.ContainerSurfaceVisible, false);
            s.EqualRoleColor("detail.containerOff.coverStillDrawn", header.CoverElement.style.backgroundColor.value, light, AetherColorRole.Mist);

            AetherTheme blur = light.WithBackdropBlurAvailable(true);
            AetherDetailHeader blurHeader = new AetherDetailHeader(blur.WithContainerMode(AetherContainerMode.On), "模糊", "说明");
            s.Close("detail.blur.fillAlpha", blurHeader.ContentBackgroundColor.a, 0.40);
            s.EqualBool("detail.blur.fallback", blurHeader.BackdropBlurFallbackActive, true);
            s.EqualInt("detail.blur.appliedBlur", blurHeader.AppliedBlurRadius, 0);
            s.EqualString("detail.blur.reason", blurHeader.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            s.Close("detail.blur.coverSoftAlpha", blurHeader.CoverBackgroundColor.a, blurHeader.ResolvedSurface.SoftOpacity);

            AetherDetailHeader hcHeader = new AetherDetailHeader(light.WithContainerMode(AetherContainerMode.On).WithHighContrast(true), "高对比", "说明");
            s.EqualBool("detail.hc.washOff", hcHeader.SurfaceWash.WashEnabled, false);
            s.Close("detail.hc.fillAlpha", hcHeader.ContentBackgroundColor.a, 1.0);
            s.EqualBool("detail.hc.coverWashOff", hcHeader.CoverWashElement.WashEnabled, false);
            s.EqualString("detail.hc.reason", hcHeader.SurfaceApplication.FallbackReason, "high-contrast");

            AetherDetailHeader rtHeader = new AetherDetailHeader(blur.WithReducedTransparency(true).WithContainerMode(AetherContainerMode.On), "减少", "说明");
            s.Close("detail.rt.fillAlpha", rtHeader.ContentBackgroundColor.a, 1.0);
            s.EqualString("detail.rt.reason", rtHeader.SurfaceApplication.FallbackReason, "reduced-transparency");

            AetherDetailHeader darkHeader = new AetherDetailHeader(dark.WithContainerMode(AetherContainerMode.On), "深色", "说明");
            s.EqualRoleColorAlpha("detail.dark.fill", darkHeader.ContentBackgroundColor, dark, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("detail.dark.title", darkHeader.TitleColor, dark, AetherColorRole.Text);
            s.EqualRoleColor("detail.dark.coverBg", darkHeader.CoverBackgroundColor, dark, AetherColorRole.Mist);
            s.Close("detail.dark.coverAlpha", darkHeader.CoverBackgroundColor.a, 1.0);

            AetherDetailHeader subtleHeader = new AetherDetailHeader(light.WithRadiusMode(AetherRadiusMode.Subtle));
            s.EqualInt("detail.subtle.radius", subtleHeader.EffectiveRadiusPx, 10);
            s.EqualInt("detail.subtle.coverRadius", subtleHeader.CoverRadiusPx, 10);
            subtleHeader.SetRadiusModeOverride(AetherRadiusMode.None);
            s.EqualInt("detail.none.radius", subtleHeader.EffectiveRadiusPx, 0);

            header.SetContainerModeOverride(AetherContainerMode.On);
            header.SetColorOverride(AetherColorRole.Surface, "#112233");
            s.EqualColor("detail.colorOverride.fill", header.ContentBackgroundColor, "#112233");
            header.ClearLocalOverrides();
            s.EqualBool("detail.clearOverrides.off", header.ContainerShellEnabled, false);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush).WithContainerMode(AetherContainerMode.On);
            AetherDetailHeader themeHeader = new AetherDetailHeader(light, "主题", "说明");
            AetherButton themeAction = themeHeader.AddAction("操作", AetherButtonVariant.Primary);
            themeHeader.SetTheme(darkBlush);
            s.EqualRoleColorAlpha("detail.theme.fill", themeHeader.ContentBackgroundColor, darkBlush, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("detail.theme.title", themeHeader.TitleColor, darkBlush, AetherColorRole.Text);
            s.EqualRoleColor("detail.theme.cover", themeHeader.CoverBackgroundColor, darkBlush, AetherColorRole.Mist);
            s.EqualBool("detail.theme.actionTheme", themeAction.Theme == darkBlush);
            s.EqualRoleColor("detail.theme.actionText", themeAction.TextColor, darkBlush, AetherColorRole.OnPrimary);

            themeHeader.SetEnabled(false);
            s.Close("detail.disabled.opacity", themeHeader.style.opacity.value, 0.55);
            s.EqualBool("detail.disabled.actionDisabled", themeAction.enabledSelf, false);
            themeHeader.SetEnabled(true);
            s.EqualBool("detail.enabled.actionEnabled", themeAction.enabledSelf, true);

            AetherDetailHeader reducedHeader = new AetherDetailHeader(light.WithReducedMotion(true), "减少", "");
            Texture2D tex2 = new Texture2D(2, 2);
            reducedHeader.SetCoverImage(tex2);
            s.EqualInt("detail.reduced.transitionMs", reducedHeader.TransitionDurationMs, 0);
            s.Close("detail.reduced.coverProgress", reducedHeader.CoverProgress, 1.0);
            s.EqualBool("detail.reduced.notAnimating", reducedHeader.IsAnimating, false);
        }

        private static void TestContentPanel(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTheme dark = AetherTheme.Dark();

            AetherContentPanel panel = new AetherContentPanel(light);
            s.EqualString("panel.default.title", panel.Title, "");
            s.EqualString("panel.default.body", panel.Body, "");
            s.EqualBool("panel.default.alignLeft", panel.Align == AetherContentAlign.Left);
            s.EqualBool("panel.title.hidden", panel.TitleElement.style.display.value == DisplayStyle.None);
            s.EqualBool("panel.body.hidden", panel.BodyElement.style.display.value == DisplayStyle.None);
            s.EqualBool("panel.actions.hidden", panel.ActionsRow.style.display.value == DisplayStyle.None);
            s.EqualInt("panel.actionCount", panel.ActionCount, 0);
            s.EqualBool("panel.containerOff", panel.ContainerShellEnabled, false);
            s.EqualBool("panel.visibleOff", panel.ContainerSurfaceVisible, false);
            s.Close("panel.fillAlpha", panel.ContentBackgroundColor.a, 0.0);
            s.EqualInt("panel.radius", panel.EffectiveRadiusPx, 24);
            s.EqualInt("panel.padding", panel.ContentPadding, 24);
            s.Close("panel.paddingStyle", panel.style.paddingLeft.value.value, 24.0);
            s.EqualString("panel.accessibleName", panel.AccessibleName, "Content panel");
            s.EqualString("panel.accessibleDesc", panel.AccessibleDescription, "Aether content panel · left");

            panel.Title = "内容标题";
            panel.Body = "第一行\n第二行";
            s.EqualString("panel.title.text", panel.TitleElement.text, "内容标题");
            s.EqualBool("panel.title.visible", panel.TitleElement.style.display.value == DisplayStyle.Flex);
            s.EqualBool("panel.title.bold", panel.TitleElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            s.Close("panel.title.fontSize", panel.TitleElement.style.fontSize.value.value, 17.0);
            s.EqualRoleColor("panel.title.color", panel.TitleColor, light, AetherColorRole.Text);
            s.EqualString("panel.body.text", panel.BodyElement.text, "第一行\n第二行");
            s.EqualBool("panel.body.visible", panel.BodyElement.style.display.value == DisplayStyle.Flex);
            s.Close("panel.body.fontSize", panel.BodyElement.style.fontSize.value.value, 14.0);
            s.EqualRoleColor("panel.body.color", panel.BodyColor, light, AetherColorRole.Muted);
            s.EqualBool("panel.body.wrap", panel.BodyElement.style.whiteSpace.value == WhiteSpace.Normal);
            s.Close("panel.body.marginTop", panel.BodyElement.style.marginTop.value.value, 8.0);
            s.EqualBool("panel.title.alignLeft", panel.TitleElement.style.unityTextAlign.value == TextAnchor.MiddleLeft);
            s.EqualBool("panel.body.alignLeft", panel.BodyElement.style.unityTextAlign.value == TextAnchor.MiddleLeft);
            s.EqualString("panel.accessibleNameTitle", panel.AccessibleName, "内容标题");

            panel.Align = AetherContentAlign.Center;
            s.EqualBool("panel.alignCenter.title", panel.TitleElement.style.unityTextAlign.value == TextAnchor.MiddleCenter);
            s.EqualBool("panel.alignCenter.body", panel.BodyElement.style.unityTextAlign.value == TextAnchor.MiddleCenter);
            s.EqualBool("panel.alignCenter.actions", panel.ActionsRow.style.justifyContent.value == Justify.Center);
            s.EqualString("panel.accessibleDescCenter", panel.AccessibleDescription, "Aether content panel · center");
            panel.Align = AetherContentAlign.Right;
            s.EqualBool("panel.alignRight.title", panel.TitleElement.style.unityTextAlign.value == TextAnchor.MiddleRight);
            s.EqualBool("panel.alignRight.body", panel.BodyElement.style.unityTextAlign.value == TextAnchor.MiddleRight);
            s.EqualBool("panel.alignRight.actions", panel.ActionsRow.style.justifyContent.value == Justify.FlexEnd);
            s.EqualString("panel.accessibleDescRight", panel.AccessibleDescription, "Aether content panel · right");
            panel.Align = AetherContentAlign.Left;
            s.EqualBool("panel.alignLeft.actions", panel.ActionsRow.style.justifyContent.value == Justify.FlexStart);

            int clicks = 0;
            AetherButton primary = panel.AddAction("确认", AetherButtonVariant.Primary);
            primary.Clicked += button => clicks++;
            s.EqualInt("panel.actions.count1", panel.ActionCount, 1);
            s.EqualBool("panel.actions.visible", panel.ActionsRow.style.display.value == DisplayStyle.Flex);
            s.EqualString("panel.action0.text", primary.Text, "确认");
            s.Close("panel.action0.marginRight", primary.style.marginRight.value.value, 0.0);
            s.Close("panel.action0.marginBottom", primary.style.marginBottom.value.value, 4.0);
            AetherButton secondary = panel.AddAction("取消", AetherButtonVariant.Secondary);
            s.EqualInt("panel.actions.count2", panel.ActionCount, 2);
            s.Close("panel.action0.marginRight2", primary.style.marginRight.value.value, 8.0);
            s.Close("panel.action1.marginRight", secondary.style.marginRight.value.value, 0.0);
            primary.PerformClick();
            s.EqualInt("panel.action.click", clicks, 1);
            s.EqualBool("panel.actions.remove", panel.RemoveAction(secondary));
            s.EqualInt("panel.actions.countAfterRemove", panel.ActionCount, 1);
            panel.ClearActions();
            s.EqualInt("panel.actions.countAfterClear", panel.ActionCount, 0);
            s.EqualBool("panel.actions.hiddenAfterClear", panel.ActionsRow.style.display.value == DisplayStyle.None);

            panel.SetContainerModeOverride(AetherContainerMode.On);
            s.EqualBool("panel.containerOn.visible", panel.ContainerSurfaceVisible, true);
            s.EqualRoleColorAlpha("panel.containerOn.fill", panel.ContentBackgroundColor, light, AetherColorRole.Surface, 1.0f);
            s.EqualBool("panel.containerOn.wash", panel.SurfaceWash.WashEnabled, true);
            panel.SetContainerModeOverride(AetherContainerMode.Off);
            s.EqualBool("panel.containerOff.visible", panel.ContainerSurfaceVisible, false);

            AetherTheme blur = light.WithBackdropBlurAvailable(true);
            AetherContentPanel blurPanel = new AetherContentPanel(blur.WithContainerMode(AetherContainerMode.On), "模糊", "正文");
            s.Close("panel.blur.fillAlpha", blurPanel.ContentBackgroundColor.a, 0.40);
            s.EqualBool("panel.blur.fallback", blurPanel.BackdropBlurFallbackActive, true);
            s.EqualInt("panel.blur.appliedBlur", blurPanel.AppliedBlurRadius, 0);
            s.EqualString("panel.blur.reason", blurPanel.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");

            AetherContentPanel hcPanel = new AetherContentPanel(light.WithContainerMode(AetherContainerMode.On).WithHighContrast(true), "高对比", "正文");
            s.EqualBool("panel.hc.washOff", hcPanel.SurfaceWash.WashEnabled, false);
            s.Close("panel.hc.fillAlpha", hcPanel.ContentBackgroundColor.a, 1.0);
            s.EqualString("panel.hc.reason", hcPanel.SurfaceApplication.FallbackReason, "high-contrast");

            AetherContentPanel rtPanel = new AetherContentPanel(blur.WithReducedTransparency(true).WithContainerMode(AetherContainerMode.On), "减少", "正文");
            s.Close("panel.rt.fillAlpha", rtPanel.ContentBackgroundColor.a, 1.0);
            s.EqualString("panel.rt.reason", rtPanel.SurfaceApplication.FallbackReason, "reduced-transparency");

            AetherContentPanel darkPanel = new AetherContentPanel(dark.WithContainerMode(AetherContainerMode.On), "深色", "正文");
            s.EqualRoleColorAlpha("panel.dark.fill", darkPanel.ContentBackgroundColor, dark, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("panel.dark.title", darkPanel.TitleColor, dark, AetherColorRole.Text);
            s.EqualRoleColor("panel.dark.body", darkPanel.BodyColor, dark, AetherColorRole.Muted);

            AetherContentPanel subtlePanel = new AetherContentPanel(light.WithRadiusMode(AetherRadiusMode.Subtle));
            s.EqualInt("panel.subtle.radius", subtlePanel.EffectiveRadiusPx, 10);
            subtlePanel.SetRadiusModeOverride(AetherRadiusMode.None);
            s.EqualInt("panel.none.radius", subtlePanel.EffectiveRadiusPx, 0);

            AetherContentPanel compactPanel = new AetherContentPanel(light.WithDensity(AetherDensity.Compact), "紧凑", "正文");
            s.EqualInt("panel.compact.padding", compactPanel.ContentPadding, 16);
            s.Close("panel.compact.paddingStyle", compactPanel.style.paddingLeft.value.value, 16.0);
            AetherContentPanel spaciousPanel = new AetherContentPanel(light.WithDensity(AetherDensity.Spacious), "宽松", "正文");
            s.EqualInt("panel.spacious.padding", spaciousPanel.ContentPadding, 32);
            s.Close("panel.spacious.paddingStyle", spaciousPanel.style.paddingLeft.value.value, 32.0);

            panel.SetContainerModeOverride(AetherContainerMode.On);
            panel.SetColorOverride(AetherColorRole.Surface, "#112233");
            s.EqualColor("panel.colorOverride.fill", panel.ContentBackgroundColor, "#112233");
            panel.ClearLocalOverrides();
            s.EqualBool("panel.clearOverrides.containerOff", panel.ContainerShellEnabled, false);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush).WithContainerMode(AetherContainerMode.On);
            AetherContentPanel themePanel = new AetherContentPanel(light, "主题", "正文");
            AetherButton themeAction = themePanel.AddAction("操作", AetherButtonVariant.Primary);
            themePanel.SetTheme(darkBlush);
            s.EqualRoleColorAlpha("panel.theme.fill", themePanel.ContentBackgroundColor, darkBlush, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("panel.theme.title", themePanel.TitleColor, darkBlush, AetherColorRole.Text);
            s.EqualRoleColor("panel.theme.body", themePanel.BodyColor, darkBlush, AetherColorRole.Muted);
            s.EqualBool("panel.theme.actionTheme", themeAction.Theme == darkBlush);
            s.EqualRoleColor("panel.theme.actionText", themeAction.TextColor, darkBlush, AetherColorRole.OnPrimary);

            themePanel.SetEnabled(false);
            s.Close("panel.disabled.opacity", themePanel.style.opacity.value, 0.55);
            s.EqualBool("panel.disabled.actionDisabled", themeAction.enabledSelf, false);
            themePanel.SetEnabled(true);
            s.EqualBool("panel.enabled.actionEnabled", themeAction.enabledSelf, true);

            AetherContentPanel reducedPanel = new AetherContentPanel(light.WithReducedMotion(true), "减少", "正文");
            s.EqualInt("panel.reduced.transitionMs", reducedPanel.TransitionDurationMs, 0);
        }

        private static void ContainsCheck(AetherTestSuite suite, string name, string actual, string expectedPart)
        {
            suite.Check(name, !string.IsNullOrEmpty(actual) && actual.Contains(expectedPart),
                "expected containing '" + expectedPart + "', got '" + (actual ?? "(null)") + "'");
        }
    }
}
