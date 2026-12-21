// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI.Tests
{
    /// <summary>
    /// Editor-only verification for the layout shells (AetherTopbar, AetherBottombar,
    /// AetherSidebar). Invoke from Tuanjie/Unity batchmode:
    /// -executeMethod Aether.UI.Tests.AetherLayoutTestRunner.Run
    /// </summary>
    public static class AetherLayoutTestRunner
    {
        public static void Run()
        {
            AetherTestHarness.RunSuite("layout shell tests", h =>
            {
                TestBars(h);
                TestSidebar(h);
                TestContainerSwitch(h);
                TestThemeAndResponsive(h);
            });
        }

        private static void TestBars(AetherTestHarness h)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTopbar topbar = new AetherTopbar(light);
            EqualBool(h, "topbar.horizontal", topbar.IsVertical, false);
            EqualBool(h, "topbar.flexRow", topbar.style.flexDirection.value == FlexDirection.Row);
            EqualBool(h, "topbar.wrap", topbar.style.flexWrap.value == Wrap.Wrap);
            EqualBool(h, "topbar.alignCenter", topbar.style.alignItems.value == Align.Center);
            EqualBool(h, "topbar.justifyCenter", topbar.style.justifyContent.value == Justify.Center);
            Close(h, "topbar.paddingTop", AetherTestHarness.StyleLengthValue(topbar.style.paddingTop), 12.0);
            Close(h, "topbar.paddingBottom", AetherTestHarness.StyleLengthValue(topbar.style.paddingBottom), 12.0);
            Close(h, "topbar.paddingLeft", AetherTestHarness.StyleLengthValue(topbar.style.paddingLeft), 16.0);
            Close(h, "topbar.paddingRight", AetherTestHarness.StyleLengthValue(topbar.style.paddingRight), 16.0);
            Close(h, "topbar.minHeightStyle", AetherTestHarness.StyleLengthValue(topbar.style.minHeight), 56.0);
            EqualInt(h, "topbar.minHeight", topbar.MinHeight, 56);
            EqualInt(h, "topbar.gap", topbar.Gap, 12);
            EqualInt(h, "topbar.paddingBlock", topbar.PaddingBlock, 12);
            EqualInt(h, "topbar.paddingInline", topbar.PaddingInline, 16);
            EqualBool(h, "topbar.widthPercent",
                topbar.style.width.value.unit == LengthUnit.Percent && Math.Abs(topbar.style.width.value.value - 100f) < 0.01f);
            EqualBool(h, "topbar.maxWidthPercent",
                topbar.style.maxWidth.value.unit == LengthUnit.Percent && Math.Abs(topbar.style.maxWidth.value.value - 100f) < 0.01f);
            EqualInt(h, "topbar.narrowBreakpoint", topbar.NarrowBreakpoint, 720);
            EqualBool(h, "topbar.narrowDefault", topbar.IsNarrow, false);
            EqualString(h, "topbar.accessible.name", topbar.AccessibleName, "Topbar");
            EqualString(h, "topbar.accessible.desc", topbar.AccessibleDescription, "Aether topbar");
            EqualString(h, "topbar.accessible.role", topbar.AccessibleRole, "banner");
            EqualBool(h, "topbar.container.defaultOff", topbar.ContainerShellEnabled, false);
            EqualBool(h, "topbar.container.visibleOff", topbar.ContainerSurfaceVisible, false);
            Close(h, "topbar.fill.alphaOff", topbar.AppliedFillColor.a, 0.0);
            EqualBool(h, "topbar.wash.off", topbar.SurfaceWash.WashEnabled, false);
            EqualInt(h, "topbar.radius.default", topbar.EffectiveRadiusPx, 24);
            EqualInt(h, "topbar.transition.normal", topbar.EffectiveTransitionMs, 140);

            AetherLayoutItem i0 = topbar.AddItem("Aether");
            AetherLayoutItem i1 = topbar.AddItem("组件", 120, 44);
            EqualInt(h, "topbar.items.count", topbar.ItemCount, 2);
            EqualInt(h, "topbar.children.count", topbar.ChildCount, 2);
            EqualBool(h, "topbar.itemAt", topbar.ItemAt(1) == i1);
            EqualBool(h, "topbar.itemAtInvalid", topbar.ItemAt(9) == null);
            EqualString(h, "topbar.item0.text", i0.Text, "Aether");
            EqualString(h, "topbar.item0.label", i0.LabelElement.text, "Aether");
            EqualString(h, "topbar.item0.accessible", i0.AccessibleName, "Aether");
            EqualString(h, "topbar.item0.role", i0.AccessibleRole, "label");
            EqualBool(h, "topbar.item0.notFocusable", i0.focusable, false);
            Close(h, "topbar.item0.height", AetherTestHarness.StyleLengthValue(i0.style.height), 40.0);
            Close(h, "topbar.item0.minWidth", AetherTestHarness.StyleLengthValue(i0.style.minWidth), 48.0);
            Close(h, "topbar.item0.paddingLeft", AetherTestHarness.StyleLengthValue(i0.style.paddingLeft), 12.0);
            Close(h, "topbar.item0.labelFont", i0.LabelElement.style.fontSize.value.value, 14.0);
            EqualRoleColor(h, "topbar.item0.labelColor", i0.LabelElement.style.color.value, light, AetherColorRole.Text);
            EqualBool(h, "topbar.item0.wrap", i0.LabelElement.style.whiteSpace.value == WhiteSpace.Normal);
            Close(h, "topbar.item1.width", AetherTestHarness.StyleLengthValue(i1.style.width), 120.0);
            Close(h, "topbar.item1.minWidth", AetherTestHarness.StyleLengthValue(i1.style.minWidth), 120.0);
            Close(h, "topbar.item1.height", AetherTestHarness.StyleLengthValue(i1.style.height), 44.0);
            EqualBool(h, "topbar.item0.alignCenter", i0.style.alignSelf.value == Align.Center);
            Close(h, "topbar.item0.marginRight", AetherTestHarness.StyleLengthValue(i0.style.marginRight), 12.0);
            Close(h, "topbar.item1.marginRight", AetherTestHarness.StyleLengthValue(i1.style.marginRight), 0.0);
            Close(h, "topbar.item0.marginBottom", AetherTestHarness.StyleLengthValue(i0.style.marginBottom), 0.0);

            Label custom = new Label("自定义");
            topbar.AddContent(custom);
            EqualInt(h, "topbar.extra.count", topbar.ExtraChildCount, 1);
            EqualInt(h, "topbar.extra.childCount", topbar.ChildCount, 3);
            Close(h, "topbar.extra.item1Margin", AetherTestHarness.StyleLengthValue(i1.style.marginRight), 12.0);
            Close(h, "topbar.extra.childMargin", AetherTestHarness.StyleLengthValue(custom.style.marginRight), 0.0);
            Close(h, "topbar.extra.flexShrink", custom.style.flexShrink.value, 1.0);

            topbar.Gap = 20;
            EqualInt(h, "topbar.gapSet", topbar.Gap, 20);
            Close(h, "topbar.gapSet.margin", AetherTestHarness.StyleLengthValue(i0.style.marginRight), 20.0);
            topbar.SetPadding(8, 10);
            EqualInt(h, "topbar.setPadding.block", topbar.PaddingBlock, 8);
            EqualInt(h, "topbar.setPadding.inline", topbar.PaddingInline, 10);
            Close(h, "topbar.setPadding.style", AetherTestHarness.StyleLengthValue(topbar.style.paddingLeft), 10.0);
            topbar.SetMinHeight(64);
            EqualInt(h, "topbar.setMinHeight", topbar.MinHeight, 64);
            Close(h, "topbar.setMinHeight.style", AetherTestHarness.StyleLengthValue(topbar.style.minHeight), 64.0);
            topbar.Gap = -4;
            EqualInt(h, "topbar.gapClamped", topbar.Gap, 0);
            topbar.ClearChildren();
            EqualInt(h, "topbar.clear.items", topbar.ItemCount, 0);
            EqualInt(h, "topbar.clear.extra", topbar.ExtraChildCount, 0);

            AetherBottombar bottom = new AetherBottombar(light);
            EqualBool(h, "bottombar.horizontal", bottom.IsVertical, false);
            EqualBool(h, "bottombar.flexRow", bottom.style.flexDirection.value == FlexDirection.Row);
            EqualBool(h, "bottombar.wrap", bottom.style.flexWrap.value == Wrap.Wrap);
            Close(h, "bottombar.paddingLeft", AetherTestHarness.StyleLengthValue(bottom.style.paddingLeft), 16.0);
            Close(h, "bottombar.minHeightStyle", AetherTestHarness.StyleLengthValue(bottom.style.minHeight), 56.0);
            EqualInt(h, "bottombar.gap", bottom.Gap, 12);
            EqualString(h, "bottombar.accessible.name", bottom.AccessibleName, "Bottombar");
            EqualString(h, "bottombar.accessible.desc", bottom.AccessibleDescription, "Aether bottombar");
            EqualString(h, "bottombar.accessible.role", bottom.AccessibleRole, "contentinfo");
            EqualBool(h, "bottombar.container.defaultOff", bottom.ContainerShellEnabled, false);

            AetherTopbar compact = new AetherTopbar(light.WithDensity(AetherDensity.Compact));
            AetherLayoutItem compactItem = compact.AddItem("紧凑");
            Close(h, "layout.compact.itemHeight", AetherTestHarness.StyleLengthValue(compactItem.style.height), 36.0);
            AetherTopbar spacious = new AetherTopbar(light.WithDensity(AetherDensity.Spacious));
            AetherLayoutItem spaciousItem = spacious.AddItem("宽松");
            Close(h, "layout.spacious.itemHeight", AetherTestHarness.StyleLengthValue(spaciousItem.style.height), 44.0);
        }

        private static void TestSidebar(AetherTestHarness h)
        {
            AetherTheme light = AetherTheme.Light();
            AetherSidebar sidebar = new AetherSidebar(light);
            EqualBool(h, "sidebar.vertical", sidebar.IsVertical, true);
            EqualBool(h, "sidebar.flexColumn", sidebar.style.flexDirection.value == FlexDirection.Column);
            EqualBool(h, "sidebar.noWrap", sidebar.style.flexWrap.value == Wrap.NoWrap);
            EqualBool(h, "sidebar.alignStretch", sidebar.style.alignItems.value == Align.Stretch);
            EqualBool(h, "sidebar.justifyStart", sidebar.style.justifyContent.value == Justify.FlexStart);
            Close(h, "sidebar.paddingTop", AetherTestHarness.StyleLengthValue(sidebar.style.paddingTop), 16.0);
            Close(h, "sidebar.paddingLeft", AetherTestHarness.StyleLengthValue(sidebar.style.paddingLeft), 16.0);
            Close(h, "sidebar.minHeight", AetherTestHarness.StyleLengthValue(sidebar.style.minHeight), 0.0);
            Close(h, "sidebar.widthDefault", AetherTestHarness.StyleLengthValue(sidebar.style.width), 264.0);
            Close(h, "sidebar.minWidthDefault", AetherTestHarness.StyleLengthValue(sidebar.style.minWidth), 264.0);
            EqualInt(h, "sidebar.widthProperty", sidebar.SidebarWidth, 264);
            EqualInt(h, "sidebar.gap", sidebar.Gap, 12);
            EqualInt(h, "sidebar.radius.default", sidebar.EffectiveRadiusPx, 24);
            EqualString(h, "sidebar.accessible.name", sidebar.AccessibleName, "Sidebar");
            EqualString(h, "sidebar.accessible.desc", sidebar.AccessibleDescription, "Aether sidebar");
            EqualString(h, "sidebar.accessible.role", sidebar.AccessibleRole, "complementary");
            EqualBool(h, "sidebar.container.defaultOff", sidebar.ContainerShellEnabled, false);
            EqualBool(h, "sidebar.container.visibleOff", sidebar.ContainerSurfaceVisible, false);

            AetherLayoutItem s0 = sidebar.AddItem("归雨工作区");
            AetherLayoutItem s1 = sidebar.AddItem("概览", 200, 40);
            Close(h, "sidebar.item0.marginBottom", AetherTestHarness.StyleLengthValue(s0.style.marginBottom), 12.0);
            Close(h, "sidebar.item1.marginBottom", AetherTestHarness.StyleLengthValue(s1.style.marginBottom), 0.0);
            Close(h, "sidebar.item0.marginRight", AetherTestHarness.StyleLengthValue(s0.style.marginRight), 0.0);
            EqualBool(h, "sidebar.item0.stretch", s0.style.alignSelf.value == Align.Stretch);
            EqualBool(h, "sidebar.item1.flexStart", s1.style.alignSelf.value == Align.FlexStart);
            Close(h, "sidebar.item1.width", AetherTestHarness.StyleLengthValue(s1.style.width), 200.0);
            EqualBool(h, "sidebar.removeItem", sidebar.RemoveItem(s1), true);
            EqualInt(h, "sidebar.removeItem.count", sidebar.ItemCount, 1);
            EqualBool(h, "sidebar.removeItem.missing", sidebar.RemoveItem(s1), false);
            sidebar.ClearItems();
            EqualInt(h, "sidebar.clearItems", sidebar.ItemCount, 0);

            sidebar.SetSidebarWidth(300);
            EqualInt(h, "sidebar.widthSet", sidebar.SidebarWidth, 300);
            Close(h, "sidebar.widthSet.style", AetherTestHarness.StyleLengthValue(sidebar.style.width), 300.0);
            sidebar.SetAvailableWidth(900);
            EqualBool(h, "sidebar.wide.notNarrow", sidebar.IsNarrow, false);
            Close(h, "sidebar.wide.width", AetherTestHarness.StyleLengthValue(sidebar.style.width), 300.0);
            sidebar.SetAvailableWidth(600);
            EqualBool(h, "sidebar.narrow.flag", sidebar.IsNarrow, true);
            EqualBool(h, "sidebar.narrow.widthPercent",
                sidebar.style.width.value.unit == LengthUnit.Percent && Math.Abs(sidebar.style.width.value.value - 100f) < 0.01f);
            Close(h, "sidebar.narrow.minWidth", AetherTestHarness.StyleLengthValue(sidebar.style.minWidth), 0.0);
            sidebar.SetAvailableWidth(720);
            EqualBool(h, "sidebar.breakpointExactlyWide", sidebar.IsNarrow, false);
            sidebar.SetAvailableWidth(1024);
            EqualBool(h, "sidebar.wide.restored", sidebar.IsNarrow, false);
            Close(h, "sidebar.wide.restoredWidth", AetherTestHarness.StyleLengthValue(sidebar.style.width), 300.0);
            sidebar.SetNarrow(true);
            EqualBool(h, "sidebar.setNarrow", sidebar.IsNarrow, true);
            sidebar.SetNarrow(false);
            EqualBool(h, "sidebar.setNarrowOff", sidebar.IsNarrow, false);

            AetherTopbar bar = new AetherTopbar(light);
            bar.AddItem("导航一");
            bar.AddItem("导航二");
            bar.SetAvailableWidth(600);
            EqualBool(h, "topbar.narrow.flag", bar.IsNarrow, true);
            EqualBool(h, "topbar.narrow.wrapPreserved", bar.style.flexWrap.value == Wrap.Wrap);
        }

        private static void TestContainerSwitch(AetherTestHarness h)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTopbar topbar = new AetherTopbar(light);
            AetherLayoutItem item = topbar.AddItem("导航");
            topbar.SetContainerModeOverride(AetherContainerMode.On);
            EqualBool(h, "layout.container.on", topbar.ContainerShellEnabled, true);
            EqualBool(h, "layout.container.visibleOn", topbar.ContainerSurfaceVisible, true);
            EqualRoleColorAlpha(h, "layout.container.fill", topbar.AppliedFillColor, light, AetherColorRole.Surface, 1f);
            EqualBool(h, "layout.container.wash", topbar.SurfaceWash.WashEnabled, true);
            EqualRoleColor(h, "layout.container.washTint", topbar.SurfaceWash.TintColor, light, AetherColorRole.Mist);
            EqualRoleColor(h, "layout.container.washPair", topbar.SurfaceWash.PairColor, light, AetherColorRole.Peach);
            EqualBool(h, "layout.container.itemStillVisible", item.LabelElement.text == "导航");
            EqualInt(h, "layout.container.radius", topbar.EffectiveRadiusPx, 24);
            topbar.SetColorOverride(AetherColorRole.Mist, "#112233");
            EqualColor(h, "layout.container.localWashTint", topbar.SurfaceWash.TintColor, "#112233");
            EqualRoleColorAlpha(h, "layout.container.localFill", topbar.AppliedFillColor, light, AetherColorRole.Surface, 1f);
            topbar.ClearLocalOverrides();
            EqualBool(h, "layout.container.clearOff", topbar.ContainerSurfaceVisible, false);
            Close(h, "layout.container.clearFillAlpha", topbar.AppliedFillColor.a, 0.0);

            AetherTheme themeOn = light.WithContainerMode(AetherContainerMode.On);
            AetherBottombar bottom = new AetherBottombar(themeOn);
            EqualBool(h, "layout.themeOn.visible", bottom.ContainerSurfaceVisible, true);
            bottom.SetContainerModeOverride(AetherContainerMode.Off);
            EqualBool(h, "layout.themeOn.localOff", bottom.ContainerSurfaceVisible, false);
            Close(h, "layout.themeOn.localOffAlpha", bottom.AppliedFillColor.a, 0.0);
            bottom.SetContainerModeOverride(null);
            EqualBool(h, "layout.themeOn.restored", bottom.ContainerSurfaceVisible, true);

            AetherTopbar overridden = new AetherTopbar(light);
            overridden.SetOverrides(new AetherOverrides().WithContainerMode(AetherContainerMode.On));
            EqualBool(h, "layout.overrides.on", overridden.ContainerSurfaceVisible, true);
            overridden.SetContainerModeOverride(AetherContainerMode.Off);
            EqualBool(h, "layout.overrides.localBeats", overridden.ContainerSurfaceVisible, false);
            overridden.SetContainerModeOverride(null);
            EqualBool(h, "layout.overrides.restored", overridden.ContainerSurfaceVisible, true);
            overridden.ClearLocalOverrides();
            EqualBool(h, "layout.overrides.cleared", overridden.ContainerSurfaceVisible, false);

            AetherTheme tintedTheme = light.WithContainerMode(AetherContainerMode.On);
            AetherTopbar tinted = new AetherTopbar(tintedTheme);
            EqualInt(h, "layout.tint.defaultRole", (int)tinted.TintRole, (int)AetherColorRole.Mist);
            EqualInt(h, "layout.tint.defaultPair", (int)tinted.PairRole, (int)AetherColorRole.Peach);
            tinted.SetTint(AetherColorRole.Iris);
            EqualInt(h, "layout.tint.irisRole", (int)tinted.TintRole, (int)AetherColorRole.Iris);
            EqualInt(h, "layout.tint.irisPair", (int)tinted.PairRole, (int)AetherColorRole.Iris);
            EqualRoleColor(h, "layout.tint.washTint", tinted.SurfaceWash.TintColor, light, AetherColorRole.Iris);
            EqualRoleColor(h, "layout.tint.washPair", tinted.SurfaceWash.PairColor, light, AetherColorRole.Iris);
            tinted.SetTintPair(AetherColorRole.Peach, AetherColorRole.Mint);
            EqualRoleColor(h, "layout.tint.pairTint", tinted.SurfaceWash.TintColor, light, AetherColorRole.Peach);
            EqualRoleColor(h, "layout.tint.pairPair", tinted.SurfaceWash.PairColor, light, AetherColorRole.Mint);

            AetherTheme blur = light.WithBackdropBlurAvailable(true);
            AetherSidebar blurSidebar = new AetherSidebar(blur.WithContainerMode(AetherContainerMode.On));
            EqualBool(h, "layout.blur.fallback", blurSidebar.BackdropBlurFallbackActive, true);
            EqualInt(h, "layout.blur.appliedBlur", blurSidebar.AppliedBlurRadius, 0);
            EqualString(h, "layout.blur.reason", blurSidebar.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            Close(h, "layout.blur.fillAlpha", blurSidebar.AppliedFillColor.a, blur.ResolveSurface().FillOpacity, 0.01);
            EqualBool(h, "layout.blur.wash", blurSidebar.SurfaceWash.WashEnabled, true);
            AetherSidebar rtSidebar = new AetherSidebar(
                blur.WithReducedTransparency(true).WithContainerMode(AetherContainerMode.On));
            Close(h, "layout.reducedTransparency.alpha", rtSidebar.AppliedFillColor.a, 1.0);
            EqualString(h, "layout.reducedTransparency.reason",
                rtSidebar.SurfaceApplication.FallbackReason, "reduced-transparency");
            AetherTopbar hcTopbar = new AetherTopbar(
                light.WithHighContrast(true).WithContainerMode(AetherContainerMode.On));
            EqualBool(h, "layout.hc.washOff", hcTopbar.SurfaceWash.WashEnabled, false);
            Close(h, "layout.hc.fillAlpha", hcTopbar.AppliedFillColor.a, 1.0);
            EqualString(h, "layout.hc.reason", hcTopbar.SurfaceApplication.FallbackReason, "high-contrast");

            AetherTopbar subtle = new AetherTopbar(light.WithRadiusMode(AetherRadiusMode.Subtle));
            EqualInt(h, "layout.radius.subtle", subtle.EffectiveRadiusPx, 10);
            Close(h, "layout.radius.subtleStyle", subtle.style.borderTopLeftRadius.value.value, 10.0);
            AetherTopbar sharp = new AetherTopbar(light.WithRadiusMode(AetherRadiusMode.None));
            EqualInt(h, "layout.radius.none", sharp.EffectiveRadiusPx, 0);
            Close(h, "layout.radius.noneStyle", sharp.style.borderTopLeftRadius.value.value, 0.0);
            subtle.SetRadiusModeOverride(AetherRadiusMode.None);
            EqualInt(h, "layout.radius.localNone", subtle.EffectiveRadiusPx, 0);
            subtle.SetRadiusModeOverride(null);
            EqualInt(h, "layout.radius.restored", subtle.EffectiveRadiusPx, 10);
        }

        private static void TestThemeAndResponsive(AetherTestHarness h)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTheme darkBlushOn = AetherTheme.Dark()
                .WithPalette(AetherPaletteName.Blush)
                .WithContainerMode(AetherContainerMode.On);
            AetherTopbar topbar = new AetherTopbar(light);
            AetherLayoutItem item = topbar.AddItem("导航");
            AetherBadge badge = new AetherBadge("状态", AetherBadgeTone.Success, light);
            topbar.AddContent(badge);
            EqualRoleColor(h, "layout.theme.beforeLabel", item.LabelElement.style.color.value, light, AetherColorRole.Text);
            topbar.SetTheme(darkBlushOn);
            EqualBool(h, "layout.theme.state", topbar.Theme == darkBlushOn);
            EqualBool(h, "layout.theme.containerOn", topbar.ContainerSurfaceVisible, true);
            EqualColor(h, "layout.theme.fill", topbar.AppliedFillColor,
                AetherPalette.ResolveHex(AetherPaletteName.Blush, AetherThemeMode.Dark, AetherColorRole.Surface));
            EqualColor(h, "layout.theme.label", item.LabelElement.style.color.value,
                AetherPalette.ResolveHex(AetherPaletteName.Blush, AetherThemeMode.Dark, AetherColorRole.Text));
            EqualBool(h, "layout.theme.extraChildTheme", badge.Theme == darkBlushOn);
            EqualColor(h, "layout.theme.badgeFill", badge.AppliedFillColor,
                AetherPalette.ResolveHex(AetherPaletteName.Blush, AetherThemeMode.Dark, AetherColorRole.SuccessSoft));
            EqualBool(h, "layout.theme.wash", topbar.SurfaceWash.WashEnabled, true);

            AetherTopbar reducedMotion = new AetherTopbar(light.WithReducedMotion(true));
            EqualInt(h, "layout.reducedMotion.transition", reducedMotion.EffectiveTransitionMs, 0);
            AetherTopbar disabled = new AetherTopbar(light);
            disabled.AddItem("禁用");
            disabled.SetEnabled(false);
            Close(h, "layout.disabled.opacity", disabled.style.opacity.value, 0.55);
            disabled.SetEnabled(true);
            Close(h, "layout.enabled.opacity", disabled.style.opacity.value, 1.0);

            AetherOverrides combined = new AetherOverrides()
                .WithSurfaceMode(AetherSurfaceMode.Mica)
                .WithTransparencyLevel(AetherTransparencyLevel.Frosted)
                .WithRadiusMode(AetherRadiusMode.Subtle)
                .WithContainerMode(AetherContainerMode.On);
            AetherSidebar overrideSidebar = new AetherSidebar(light.WithBackdropBlurAvailable(true));
            overrideSidebar.AddItem("覆盖");
            overrideSidebar.SetOverrides(combined);
            EqualBool(h, "layout.overrides.container", overrideSidebar.ContainerSurfaceVisible, true);
            EqualInt(h, "layout.overrides.radius", overrideSidebar.EffectiveRadiusPx, 10);
            EqualInt(h, "layout.overrides.surfaceMode", (int)overrideSidebar.ResolvedSurface.SurfaceMode, (int)AetherSurfaceMode.Mica);
            Close(h, "layout.overrides.fillOpacity", overrideSidebar.ResolvedSurface.FillOpacity, 0.84, 0.01);
            Close(h, "layout.overrides.fillAlpha", overrideSidebar.AppliedFillColor.a, 0.84, 0.01);
            overrideSidebar.SetRadiusModeOverride(AetherRadiusMode.Default);
            EqualInt(h, "layout.overrides.localRadiusWins", overrideSidebar.EffectiveRadiusPx, 24);
            overrideSidebar.SetSurfaceModeOverride(AetherSurfaceMode.Ultra);
            EqualInt(h, "layout.overrides.localSurfaceWins", (int)overrideSidebar.ResolvedSurface.SurfaceMode, (int)AetherSurfaceMode.Ultra);
            overrideSidebar.ClearLocalOverrides();
            EqualInt(h, "layout.overrides.clearRadius", overrideSidebar.EffectiveRadiusPx, 24);
            EqualBool(h, "layout.overrides.clearContainer", overrideSidebar.ContainerSurfaceVisible, false);
        }

        private static void EqualInt(AetherTestHarness h, string name, int actual, int expected)
        {
            h.EqualInt(name, actual, expected);
        }

        private static void EqualBool(AetherTestHarness h, string name, bool actual, bool expected = true)
        {
            h.EqualBool(name, actual, expected);
        }

        private static void EqualString(AetherTestHarness h, string name, string actual, string expected)
        {
            h.EqualString(name, actual, expected);
        }

        private static void Close(AetherTestHarness h, string name, double actual, double expected, double tolerance = 1e-3)
        {
            h.Close(name, actual, expected, tolerance);
        }

        private static void Check(AetherTestHarness h, string name, bool condition, string detail = null)
        {
            h.Check(name, condition, detail);
        }

        private static void EqualColor(AetherTestHarness h, string name, Color actual, string expectedHex)
        {
            h.EqualColor(name, actual, expectedHex);
        }

        private static void EqualColorAlpha(AetherTestHarness h, string name, Color actual, string expectedHex, float expectedAlpha, float tolerance = 0.01f)
        {
            h.EqualColorAlpha(name, actual, expectedHex, expectedAlpha, tolerance);
        }

        private static void EqualRoleColor(AetherTestHarness h, string name, Color actual, AetherTheme theme, AetherColorRole role)
        {
            h.EqualRoleColor(name, actual, theme, role);
        }

        private static void EqualRoleColorAlpha(AetherTestHarness h, string name, Color actual, AetherTheme theme, AetherColorRole role, float expectedAlpha)
        {
            h.EqualRoleColorAlpha(name, actual, theme, role, expectedAlpha);
        }
    }
}
