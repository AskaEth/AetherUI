// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI.Tests
{
    /// <summary>
    /// Editor-only verification for the overlay components (AetherDialog, AetherDrawer,
    /// AetherToast/AetherToastRegion, AetherMenu/AetherMenuItem). Invoke from Tuanjie/Unity
    /// batchmode: -executeMethod Aether.UI.Tests.AetherOverlaysTestRunner.Run
    /// </summary>
    public static class AetherOverlaysTestRunner
    {
        public static void Run()
        {
            AetherTestHarness.RunSuite("overlay component tests", h =>
            {
                TestDialog(h);
                TestDrawer(h);
                TestToast(h);
                TestToastRegion(h);
                TestMenu(h);
            });
        }

        private static void TestDialog(AetherTestHarness h)
        {
            AetherTheme light = AetherTheme.Light();
            AetherDialog dialog = new AetherDialog(light);
            EqualInt(h, "dialog.maxWidthConst", AetherDialog.MaxWidth, 520);
            EqualBool(h, "dialog.default.closed", dialog.IsOpen, false);
            EqualBool(h, "dialog.default.displayNone", dialog.style.display.value == DisplayStyle.None);
            EqualString(h, "dialog.default.title", dialog.Title, "");
            EqualBool(h, "dialog.default.titleHidden", dialog.TitleLabel.style.display.value == DisplayStyle.None);
            EqualBool(h, "dialog.default.messageHidden", dialog.MessageLabel.style.display.value == DisplayStyle.None);
            EqualString(h, "dialog.accessible.name", dialog.AccessibleName, "Dialog");
            EqualString(h, "dialog.accessible.desc", dialog.AccessibleDescription, "Aether dialog");
            EqualString(h, "dialog.accessible.role", dialog.AccessibleRole, "dialog");
            EqualRoleColorAlpha(h, "dialog.panel.fill", dialog.PanelFillColor, light, AetherColorRole.Surface, 1f);
            EqualInt(h, "dialog.panel.radius", dialog.PanelRadiusPx, 24);
            Close(h, "dialog.panel.radiusStyle", dialog.PanelElement.style.borderTopLeftRadius.value.value, 24.0);
            Close(h, "dialog.panel.maxWidth", dialog.PanelElement.style.maxWidth.value.value, 520.0);
            EqualBool(h, "dialog.panel.widthPercent",
                dialog.PanelElement.style.width.value.unit == LengthUnit.Percent && Math.Abs(dialog.PanelElement.style.width.value.value - 100f) < 0.01f);
            Close(h, "dialog.panel.padding", AetherTestHarness.StyleLengthValue(dialog.PanelElement.style.paddingLeft), 24.0);
            EqualBool(h, "dialog.wash.onPanel", dialog.PanelElement.Contains(dialog.SurfaceWash));
            EqualBool(h, "dialog.wash.active", dialog.SurfaceWash.WashEnabled);
            EqualRoleColor(h, "dialog.wash.tint", dialog.SurfaceWash.TintColor, light, AetherColorRole.Mist);
            EqualRoleColor(h, "dialog.wash.pair", dialog.SurfaceWash.PairColor, light, AetherColorRole.Peach);
            EqualBool(h, "dialog.backdrop.defaultDisplayNone", dialog.BackdropElement.style.display.value == DisplayStyle.None);
            Close(h, "dialog.backdrop.defaultOpacity", dialog.EffectiveBackdropOpacity,
                light.ResolveSurface().DialogBackdropOpacity);
            EqualBool(h, "dialog.close.focusable", dialog.CloseButton.focusable, true);
            EqualInt(h, "dialog.close.tabIndex", dialog.CloseButton.tabIndex, 0);
            EqualString(h, "dialog.close.text", dialog.CloseButton.Text, "×");
            EqualString(h, "dialog.close.accessibleName", dialog.CloseButton.AccessibleName, "Close dialog");
            EqualBool(h, "dialog.close.ringOutside", dialog.CloseButton.FocusRing.Placement == AetherFocusPlacement.Outside);
            EqualBool(h, "dialog.focusInitial.unattached", dialog.FocusInitial(), false);

            int openEvents = 0;
            bool lastOpen = false;
            int opened = 0;
            int closed = 0;
            dialog.OpenedChanged += v =>
            {
                openEvents++;
                lastOpen = v;
            };
            dialog.Opened += () => opened++;
            dialog.Closed += () => closed++;

            dialog.Show();
            EqualBool(h, "dialog.open.state", dialog.IsOpen, true);
            EqualBool(h, "dialog.open.displayFlex", dialog.style.display.value == DisplayStyle.Flex);
            Close(h, "dialog.open.progress", dialog.Progress, 1.0);
            EqualInt(h, "dialog.open.events", openEvents, 1);
            EqualBool(h, "dialog.open.lastEvent", lastOpen, true);
            EqualInt(h, "dialog.open.openedCount", opened, 1);
            EqualInt(h, "dialog.open.closedCount", closed, 0);
            EqualBool(h, "dialog.open.backdropDisplayFlex", dialog.BackdropElement.style.display.value == DisplayStyle.Flex);
            float defaultBackdrop = light.ResolveSurface().DialogBackdropOpacity;
            EqualColorAlpha(h, "dialog.open.backdropColor", dialog.BackdropColor, "#11152d", defaultBackdrop);
            Close(h, "dialog.open.panelOpacity", dialog.PanelElement.style.opacity.value, 1.0);
            Close(h, "dialog.open.enterOffset", dialog.EnterOffsetPx, 0.0);
            Close(h, "dialog.open.scale", dialog.ScaleFactor, 1.0);
            EqualInt(h, "dialog.transition.normal", dialog.EffectiveTransitionMs, 140);

            dialog.SetProgress(0.5f);
            Close(h, "dialog.progress.half", dialog.Progress, 0.5);
            Close(h, "dialog.progress.panelOpacity", dialog.PanelElement.style.opacity.value, 0.5);
            Close(h, "dialog.progress.offset", dialog.EnterOffsetPx, 4.0);
            Close(h, "dialog.progress.offsetStyle", dialog.PanelElement.style.top.value.value, 4.0);
            Close(h, "dialog.progress.scale", dialog.ScaleFactor, 0.99, 0.001);
            Close(h, "dialog.progress.backdropAlpha", dialog.BackdropColor.a, defaultBackdrop * 0.5f, 0.01);
            dialog.SetProgress(1f);

            dialog.SetBackdrop(AetherDialogBackdrop.Subtle);
            Close(h, "dialog.backdrop.subtle", dialog.EffectiveBackdropOpacity, 0.24);
            EqualColorAlpha(h, "dialog.backdrop.subtleColor", dialog.BackdropColor, "#11152d", 0.24f);
            dialog.SetBackdrop(AetherDialogBackdrop.Strong);
            Close(h, "dialog.backdrop.strong", dialog.EffectiveBackdropOpacity, 0.62);
            dialog.SetBackdrop(AetherDialogBackdrop.None);
            Close(h, "dialog.backdrop.none", dialog.EffectiveBackdropOpacity, 0.0);
            EqualBool(h, "dialog.backdrop.noneStillClickable", dialog.BackdropElement.style.display.value == DisplayStyle.Flex);
            EqualColorAlpha(h, "dialog.backdrop.noneColor", dialog.BackdropColor, "#11152d", 0.0f);
            dialog.SetBackdrop("transparent");
            EqualBool(h, "dialog.backdrop.transparentAlias", dialog.Backdrop == AetherDialogBackdrop.None);
            EqualString(h, "dialog.backdrop.transparentKey", AetherDialogBackdrops.Key(dialog.Backdrop), "none");
            EqualBool(h, "dialog.backdrop.fromKeyTransparent", AetherDialogBackdrops.FromKey("transparent") == AetherDialogBackdrop.None);
            EqualBool(h, "dialog.backdrop.fromKeyUnknown", AetherDialogBackdrops.FromKey("bogus") == AetherDialogBackdrop.Default);
            dialog.SetBackdrop("subtle");
            EqualBool(h, "dialog.backdrop.fromKeySubtle", dialog.Backdrop == AetherDialogBackdrop.Subtle);
            dialog.SetBackdropOpacity(0.35f);
            EqualBool(h, "dialog.backdrop.overrideFlag", dialog.HasBackdropOpacityOverride);
            Close(h, "dialog.backdrop.overrideValue", dialog.EffectiveBackdropOpacity, 0.35);
            EqualColorAlpha(h, "dialog.backdrop.overrideColor", dialog.BackdropColor, "#11152d", 0.35f);
            dialog.ClearBackdropOpacity();
            EqualBool(h, "dialog.backdrop.overrideCleared", dialog.HasBackdropOpacityOverride, false);
            Close(h, "dialog.backdrop.presetRestored", dialog.EffectiveBackdropOpacity, 0.24);
            dialog.SetBackdropOpacity(5f);
            Close(h, "dialog.backdrop.overrideClamped", dialog.EffectiveBackdropOpacity, 1.0);
            dialog.SetBackdrop(AetherDialogBackdrop.Default);
            Close(h, "dialog.backdrop.resetReturnsDefault", dialog.EffectiveBackdropOpacity, defaultBackdrop);

            int backdropClicks = 0;
            dialog.BackdropClicked += () => backdropClicks++;
            bool backdropClosed = dialog.HandleBackdropClick();
            EqualBool(h, "dialog.backdropClick.handled", backdropClosed, true);
            EqualInt(h, "dialog.backdropClick.event", backdropClicks, 1);
            EqualBool(h, "dialog.backdropClick.closed", dialog.IsOpen, false);
            EqualInt(h, "dialog.backdropClick.openChanged", openEvents, 2);
            EqualBool(h, "dialog.backdropClick.lastFalse", lastOpen, false);
            EqualInt(h, "dialog.backdropClick.closedCount", closed, 1);
            dialog.Show();
            dialog.CloseOnBackdropClick = false;
            EqualBool(h, "dialog.backdropClick.disabled", dialog.HandleBackdropClick(), false);
            EqualInt(h, "dialog.backdropClick.disabledEvent", backdropClicks, 2);
            EqualBool(h, "dialog.backdropClick.disabledStaysOpen", dialog.IsOpen, true);
            dialog.CloseOnBackdropClick = true;

            int escapeEvents = 0;
            dialog.EscapePressed += () => escapeEvents++;
            EqualBool(h, "dialog.escape.handled", dialog.HandleKeyDown(KeyCode.Escape), true);
            EqualInt(h, "dialog.escape.event", escapeEvents, 1);
            EqualBool(h, "dialog.escape.closed", dialog.IsOpen, false);
            dialog.Show();
            dialog.CloseOnEscape = false;
            EqualBool(h, "dialog.escape.disabled", dialog.HandleKeyDown(KeyCode.Escape), false);
            EqualBool(h, "dialog.escape.disabledStaysOpen", dialog.IsOpen, true);
            dialog.CloseOnEscape = true;
            EqualBool(h, "dialog.escape.otherKey", dialog.HandleKeyDown(KeyCode.Return), false);
            dialog.CloseButton.PerformClick();
            EqualBool(h, "dialog.closeButton.closes", dialog.IsOpen, false);

            dialog.Title = "专注时长";
            dialog.Message = "只统计已完成的轮次。\n第二行";
            EqualString(h, "dialog.title.text", dialog.TitleLabel.text, "专注时长");
            EqualBool(h, "dialog.title.visible", dialog.TitleLabel.style.display.value == DisplayStyle.Flex);
            Close(h, "dialog.title.fontSize", dialog.TitleLabel.style.fontSize.value.value, 20.0);
            EqualBool(h, "dialog.title.bold", dialog.TitleLabel.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            EqualRoleColor(h, "dialog.title.color", dialog.TitleLabel.style.color.value, light, AetherColorRole.Text);
            EqualString(h, "dialog.title.accessibleName", dialog.AccessibleName, "专注时长");
            EqualString(h, "dialog.message.text", dialog.MessageLabel.text, "只统计已完成的轮次。\n第二行");
            EqualBool(h, "dialog.message.visible", dialog.MessageLabel.style.display.value == DisplayStyle.Flex);
            EqualBool(h, "dialog.message.wrap", dialog.MessageLabel.style.whiteSpace.value == WhiteSpace.Normal);
            Close(h, "dialog.message.fontSize", dialog.MessageLabel.style.fontSize.value.value, 16.0);

            AetherDialogAction cancel = dialog.AddAction("取消");
            AetherDialogAction confirm = dialog.AddAction("确认", AetherButtonVariant.Primary);
            EqualInt(h, "dialog.action0.index", cancel.Index, 0);
            EqualInt(h, "dialog.action1.index", confirm.Index, 1);
            EqualString(h, "dialog.action0.label", cancel.Label, "取消");
            EqualString(h, "dialog.action1.label", confirm.Label, "确认");
            EqualBool(h, "dialog.action0.secondary", cancel.Button.Variant == AetherButtonVariant.Secondary);
            EqualBool(h, "dialog.action1.primary", confirm.Button.Variant == AetherButtonVariant.Primary);
            EqualInt(h, "dialog.actionCount", dialog.ActionCount, 2);
            EqualBool(h, "dialog.actions.visible", dialog.ActionsHost.style.display.value == DisplayStyle.Flex);
            Close(h, "dialog.actions.marginTop", AetherTestHarness.StyleLengthValue(dialog.ActionsHost.style.marginTop), 16.0);
            Close(h, "dialog.action1.marginLeft", AetherTestHarness.StyleLengthValue(confirm.Button.style.marginLeft), 4.0);
            Close(h, "dialog.header.marginBottom", AetherTestHarness.StyleLengthValue(dialog.HeaderElement.style.marginBottom), 12.0);
            int actionEvents = 0;
            int lastActionIndex = -1;
            string lastActionLabel = "";
            dialog.ActionClicked += (index, label) =>
            {
                actionEvents++;
                lastActionIndex = index;
                lastActionLabel = label;
            };
            dialog.Show();
            confirm.Button.PerformClick();
            EqualInt(h, "dialog.action1.clickEvents", actionEvents, 1);
            EqualInt(h, "dialog.action1.clickIndex", lastActionIndex, 1);
            EqualString(h, "dialog.action1.clickLabel", lastActionLabel, "确认");
            EqualBool(h, "dialog.action.doesNotAutoClose", dialog.IsOpen, true);
            cancel.Button.PerformClick();
            EqualInt(h, "dialog.action0.clickEvents", actionEvents, 2);
            EqualInt(h, "dialog.action0.clickIndex", lastActionIndex, 0);

            Label content = new Label("自定义内容");
            dialog.SetContent(content);
            EqualInt(h, "dialog.content.count", dialog.ContentHost.childCount, 1);
            EqualBool(h, "dialog.content.visible", dialog.ContentHost.style.display.value == DisplayStyle.Flex);
            Close(h, "dialog.content.marginTop", AetherTestHarness.StyleLengthValue(dialog.ContentHost.style.marginTop), 8.0);
            dialog.ClearActions();
            EqualInt(h, "dialog.actions.cleared", dialog.ActionCount, 0);
            EqualBool(h, "dialog.actions.hidden", dialog.ActionsHost.style.display.value == DisplayStyle.None);

            AetherDialog dark = new AetherDialog("暗色", "内容", AetherTheme.Dark());
            EqualRoleColorAlpha(h, "dialog.dark.fill", dark.PanelFillColor, AetherTheme.Dark(), AetherColorRole.Surface, 1f);
            EqualRoleColor(h, "dialog.dark.titleColor", dark.TitleLabel.style.color.value, AetherTheme.Dark(), AetherColorRole.Text);
            dark.Show();
            dark.SetBackdrop(AetherDialogBackdrop.Subtle);
            EqualColorAlpha(h, "dialog.dark.backdropInk", dark.BackdropColor, "#000000", 0.24f);
            dark.SetTheme(light);
            EqualRoleColorAlpha(h, "dialog.themeUpdated.fill", dark.PanelFillColor, light, AetherColorRole.Surface, 1f);
            EqualColorAlpha(h, "dialog.themeUpdated.backdropInk", dark.BackdropColor, "#11152d", 0.24f);

            AetherDialog compact = new AetherDialog(light.WithDensity(AetherDensity.Compact));
            Close(h, "dialog.compact.padding", AetherTestHarness.StyleLengthValue(compact.PanelElement.style.paddingLeft), 16.0);
            AetherDialog spacious = new AetherDialog(light.WithDensity(AetherDensity.Spacious));
            Close(h, "dialog.spacious.padding", AetherTestHarness.StyleLengthValue(spacious.PanelElement.style.paddingLeft), 32.0);

            AetherDialog subtle = new AetherDialog(light.WithRadiusMode(AetherRadiusMode.Subtle));
            EqualInt(h, "dialog.radius.subtle", subtle.PanelRadiusPx, 10);
            AetherDialog sharp = new AetherDialog(light.WithRadiusMode(AetherRadiusMode.None));
            EqualInt(h, "dialog.radius.none", sharp.PanelRadiusPx, 0);
            subtle.SetRadiusModeOverride(AetherRadiusMode.Default);
            EqualInt(h, "dialog.radius.localOverride", subtle.PanelRadiusPx, 24);
            subtle.SetRadiusModeOverride(null);
            subtle.SetColorOverride(AetherColorRole.Surface, "#ff0000");
            EqualColorAlpha(h, "dialog.color.localOverride", subtle.PanelFillColor, "#ff0000", 1f);
            subtle.ClearLocalOverrides();
            EqualInt(h, "dialog.radius.restored", subtle.PanelRadiusPx, 10);

            AetherTheme containerOn = light.WithContainerMode(AetherContainerMode.On);
            AetherDialog containerDialog = new AetherDialog("容器", "浮层", containerOn);
            EqualRoleColorAlpha(h, "dialog.containerIndependent", containerDialog.PanelFillColor,
                light, AetherColorRole.Surface, 1f);
            Close(h, "dialog.containerIndependent.opacity", containerDialog.SurfaceApplication.FillOpacity, 1f);

            AetherTheme blur = light.WithBackdropBlurAvailable(true);
            AetherDialog blurDialog = new AetherDialog("模糊", "内容", blur);
            EqualBool(h, "dialog.blur.fallbackMarked", blurDialog.BackdropBlurFallbackActive, true);
            EqualInt(h, "dialog.blur.appliedBlur", blurDialog.AppliedBlurRadius, 0);
            EqualString(h, "dialog.blur.reason", blurDialog.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            Close(h, "dialog.blur.fillAlpha", blurDialog.PanelFillColor.a, blur.ResolveSurface().FillOpacity, 0.01);
            AetherDialog reducedDialog = new AetherDialog("降低透明", "内容", blur.WithReducedTransparency(true));
            Close(h, "dialog.reducedTransparency.alpha", reducedDialog.PanelFillColor.a, 1.0);
            EqualString(h, "dialog.reducedTransparency.reason",
                reducedDialog.SurfaceApplication.FallbackReason, "reduced-transparency");
            AetherDialog hcDialog = new AetherDialog("高对比", "内容", light.WithHighContrast(true));
            EqualBool(h, "dialog.hc.washOff", hcDialog.SurfaceWash.WashEnabled, false);
            Close(h, "dialog.hc.fillAlpha", hcDialog.PanelFillColor.a, 1.0);
            hcDialog.CloseButton.SetShowFocusRing(true);
            EqualBool(h, "dialog.hc.focusHighContrast", hcDialog.CloseButton.FocusRing.HighContrast, true);
            Close(h, "dialog.hc.focusStroke", hcDialog.CloseButton.FocusRing.StrokeWidth, 3.0);

            AetherDialog reducedMotion = new AetherDialog(light.WithReducedMotion(true));
            EqualInt(h, "dialog.reducedMotion.transition", reducedMotion.EffectiveTransitionMs, 0);
            reducedMotion.Show();
            Close(h, "dialog.reducedMotion.panelOpacity", reducedMotion.PanelElement.style.opacity.value, 1.0);

            dialog.Show();
            dialog.SetEnabled(false);
            Close(h, "dialog.disabled.opacity", dialog.style.opacity.value, 0.55);
            EqualBool(h, "dialog.disabled.escapeIgnored", dialog.HandleKeyDown(KeyCode.Escape), false);
            EqualBool(h, "dialog.disabled.staysOpen", dialog.IsOpen, true);
            dialog.SetEnabled(true);
            Close(h, "dialog.enabled.opacity", dialog.style.opacity.value, 1.0);
        }

        private static void TestDrawer(AetherTestHarness h)
        {
            AetherTheme light = AetherTheme.Light();
            AetherDrawer drawer = new AetherDrawer(light);
            EqualInt(h, "drawer.widthConst", AetherDrawer.DefaultWidth, 380);
            EqualBool(h, "drawer.default.open", drawer.IsOpen, true);
            Close(h, "drawer.default.progress", drawer.OpenProgress, 1.0);
            EqualBool(h, "drawer.default.displayFlex", drawer.style.display.value == DisplayStyle.Flex);
            Close(h, "drawer.default.width", AetherTestHarness.StyleLengthValue(drawer.style.width), 380.0);
            EqualInt(h, "drawer.width.property", drawer.Width, 380);
            EqualBool(h, "drawer.default.sideRight", drawer.Side == AetherDrawerSide.Right);
            EqualBool(h, "drawer.default.alignEnd", drawer.style.alignSelf.value == Align.FlexEnd);
            Close(h, "drawer.default.opacity", drawer.style.opacity.value, 1.0);
            Close(h, "drawer.default.left", drawer.style.left.value.value, 0.0);
            EqualInt(h, "drawer.default.slideOffset", drawer.SlideOffsetPx, 0);
            EqualInt(h, "drawer.default.radius", drawer.EffectiveRadiusPx, 24);
            Close(h, "drawer.default.padding", AetherTestHarness.StyleLengthValue(drawer.style.paddingLeft), 24.0);
            EqualInt(h, "drawer.default.transition", drawer.EffectiveTransitionMs, 140);
            EqualBool(h, "drawer.container.off", drawer.ContainerShellEnabled, false);
            EqualBool(h, "drawer.container.visibleOff", drawer.ContainerSurfaceVisible, false);
            Close(h, "drawer.container.fillAlpha", drawer.AppliedFillColor.a, 0.0);
            Close(h, "drawer.panelFill.alpha", drawer.PanelFillColor.a, 0.0);
            EqualBool(h, "drawer.wash.off", drawer.SurfaceWash.WashEnabled, false);
            EqualString(h, "drawer.accessible.name", drawer.AccessibleName, "Drawer");
            EqualString(h, "drawer.accessible.desc", drawer.AccessibleDescription, "Aether drawer");
            EqualString(h, "drawer.accessible.role", drawer.AccessibleRole, "dialog");
            EqualString(h, "drawer.close.accessibleName", drawer.CloseAccessibleName, "Close drawer");
            EqualString(h, "drawer.close.accessibleDesc", drawer.CloseAccessibleDescription, "Aether drawer close button");
            EqualBool(h, "drawer.close.focusable", drawer.CloseButton.focusable, true);
            EqualBool(h, "drawer.close.ringOutside", drawer.CloseButton.FocusRing.Placement == AetherFocusPlacement.Outside);
            EqualBool(h, "drawer.default.titleHidden", drawer.TitleLabel.style.display.value == DisplayStyle.None);
            EqualBool(h, "drawer.default.bodyHidden", drawer.BodyElement.style.display.value == DisplayStyle.None);
            EqualBool(h, "drawer.default.footerHidden", drawer.FooterElement.style.display.value == DisplayStyle.None);
            EqualBool(h, "drawer.focusInitial.unattached", drawer.FocusInitial(), false);

            AetherDrawer titled = new AetherDrawer("播放队列", "曲目一\n曲目二", light);
            EqualString(h, "drawer.title.text", titled.TitleLabel.text, "播放队列");
            EqualBool(h, "drawer.title.visible", titled.TitleLabel.style.display.value == DisplayStyle.Flex);
            Close(h, "drawer.title.fontSize", titled.TitleLabel.style.fontSize.value.value, 20.0);
            EqualBool(h, "drawer.title.bold", titled.TitleLabel.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            EqualRoleColor(h, "drawer.title.color", titled.TitleLabel.style.color.value, light, AetherColorRole.Text);
            EqualString(h, "drawer.title.accessibleName", titled.AccessibleName, "播放队列");
            EqualString(h, "drawer.close.accessibleNameTitle", titled.CloseAccessibleName, "Close 播放队列");
            EqualString(h, "drawer.body.text", titled.BodyLabel.text, "曲目一\n曲目二");
            EqualBool(h, "drawer.body.visible", titled.BodyElement.style.display.value == DisplayStyle.Flex);
            EqualBool(h, "drawer.bodyLabel.visible", titled.BodyLabel.style.display.value == DisplayStyle.Flex);
            EqualBool(h, "drawer.body.wrap", titled.BodyLabel.style.whiteSpace.value == WhiteSpace.Normal);
            Close(h, "drawer.body.fontSize", titled.BodyLabel.style.fontSize.value.value, 16.0);
            Close(h, "drawer.header.marginBottom", AetherTestHarness.StyleLengthValue(titled.HeaderElement.style.marginBottom), 16.0);

            AetherDrawerAction cancel = titled.AddFooterAction("取消");
            AetherDrawerAction done = titled.AddFooterAction("完成", AetherButtonVariant.Primary);
            EqualInt(h, "drawer.footer.count", titled.FooterActionCount, 2);
            EqualInt(h, "drawer.footer.action0.index", cancel.Index, 0);
            EqualInt(h, "drawer.footer.action1.index", done.Index, 1);
            EqualBool(h, "drawer.footer.visible", titled.FooterElement.style.display.value == DisplayStyle.Flex);
            Close(h, "drawer.footer.marginTop", AetherTestHarness.StyleLengthValue(titled.FooterElement.style.marginTop), 16.0);
            Close(h, "drawer.footer.action1.marginLeft", AetherTestHarness.StyleLengthValue(done.Button.style.marginLeft), 8.0);
            int footerEvents = 0;
            int lastFooterIndex = -1;
            string lastFooterLabel = "";
            titled.FooterActionClicked += (index, label) =>
            {
                footerEvents++;
                lastFooterIndex = index;
                lastFooterLabel = label;
            };
            done.Button.PerformClick();
            EqualInt(h, "drawer.footer.clickEvents", footerEvents, 1);
            EqualInt(h, "drawer.footer.clickIndex", lastFooterIndex, 1);
            EqualString(h, "drawer.footer.clickLabel", lastFooterLabel, "完成");
            cancel.Button.PerformClick();
            EqualInt(h, "drawer.footer.clickEvents2", footerEvents, 2);
            EqualInt(h, "drawer.footer.clickIndex2", lastFooterIndex, 0);

            int openEvents = 0;
            bool lastOpen = true;
            int openedCount = 0;
            int closedCount = 0;
            int escapeCount = 0;
            titled.OpenedChanged += v =>
            {
                openEvents++;
                lastOpen = v;
            };
            titled.Opened += () => openedCount++;
            titled.Closed += () => closedCount++;
            titled.EscapePressed += () => escapeCount++;

            titled.Close();
            EqualBool(h, "drawer.close.state", titled.IsOpen, false);
            Close(h, "drawer.close.progress", titled.OpenProgress, 0.0);
            EqualBool(h, "drawer.close.displayNone", titled.style.display.value == DisplayStyle.None);
            Close(h, "drawer.close.opacity", titled.style.opacity.value, 0.0);
            EqualInt(h, "drawer.close.slideOffset", titled.SlideOffsetPx, 380);
            Close(h, "drawer.close.leftRight", titled.style.left.value.value, 380.0);
            EqualInt(h, "drawer.close.events", openEvents, 1);
            EqualBool(h, "drawer.close.lastOpen", lastOpen, false);
            EqualInt(h, "drawer.close.closedCount", closedCount, 1);
            EqualInt(h, "drawer.close.openedCount", openedCount, 0);

            titled.SetSide(AetherDrawerSide.Left);
            EqualBool(h, "drawer.left.side", titled.Side == AetherDrawerSide.Left);
            EqualBool(h, "drawer.left.alignStart", titled.style.alignSelf.value == Align.FlexStart);
            Close(h, "drawer.left.closedOffsetLeft", titled.style.left.value.value, -380.0);
            titled.Show();
            EqualBool(h, "drawer.show.state", titled.IsOpen, true);
            Close(h, "drawer.show.progress", titled.OpenProgress, 1.0);
            Close(h, "drawer.show.leftZero", titled.style.left.value.value, 0.0);
            EqualInt(h, "drawer.show.events", openEvents, 2);
            EqualBool(h, "drawer.show.lastOpenTrue", lastOpen, true);
            EqualInt(h, "drawer.show.openedCount", openedCount, 1);
            Close(h, "drawer.show.opacity", titled.style.opacity.value, 1.0);
            titled.SetOpenProgress(0.5f);
            EqualInt(h, "drawer.progress.halfSlide", titled.SlideOffsetPx, 190);
            Close(h, "drawer.progress.halfLeft", titled.style.left.value.value, -190.0);
            Close(h, "drawer.progress.halfOpacity", titled.style.opacity.value, 0.5);
            EqualBool(h, "drawer.progress.visible", titled.style.display.value == DisplayStyle.Flex);
            titled.SetOpenProgress(1f);
            titled.SetSide("right");
            EqualBool(h, "drawer.sideFromKey", titled.Side == AetherDrawerSide.Right);
            EqualBool(h, "drawer.sideKey", AetherDrawerSides.Key(AetherDrawerSide.Right) == "right");
            EqualBool(h, "drawer.sideFromKeyLeft", AetherDrawerSides.FromKey("LEFT") == AetherDrawerSide.Left);

            EqualBool(h, "drawer.escape.handled", titled.HandleKeyDown(KeyCode.Escape), true);
            EqualInt(h, "drawer.escape.event", escapeCount, 1);
            EqualBool(h, "drawer.escape.closed", titled.IsOpen, false);
            EqualBool(h, "drawer.escape.disabledState", titled.HandleKeyDown(KeyCode.Escape), false);
            titled.Show();
            titled.CloseButton.PerformClick();
            EqualBool(h, "drawer.closeButton.closes", titled.IsOpen, false);

            titled.SetOpen(true);
            titled.SetContainerModeOverride(AetherContainerMode.On);
            EqualBool(h, "drawer.container.on", titled.ContainerShellEnabled, true);
            EqualBool(h, "drawer.container.visibleOn", titled.ContainerSurfaceVisible, true);
            EqualRoleColorAlpha(h, "drawer.container.fill", titled.AppliedFillColor, light, AetherColorRole.Surface, 1f);
            EqualRoleColorAlpha(h, "drawer.container.panelFill", titled.PanelFillColor, light, AetherColorRole.Surface, 1f);
            EqualBool(h, "drawer.container.wash", titled.SurfaceWash.WashEnabled, true);
            EqualRoleColor(h, "drawer.container.washTint", titled.SurfaceWash.TintColor, light, AetherColorRole.Mist);
            EqualRoleColor(h, "drawer.container.washPair", titled.SurfaceWash.PairColor, light, AetherColorRole.Peach);
            EqualInt(h, "drawer.container.radiusDefault", titled.EffectiveRadiusPx, 24);
            Close(h, "drawer.container.radiusStyle", titled.style.borderTopLeftRadius.value.value, 24.0);

            titled.SetContainerModeOverride(AetherContainerMode.Off);
            EqualBool(h, "drawer.container.localOff", titled.ContainerSurfaceVisible, false);
            Close(h, "drawer.container.localOffAlpha", titled.AppliedFillColor.a, 0.0);
            EqualBool(h, "drawer.container.localOffWash", titled.SurfaceWash.WashEnabled, false);
            titled.SetContainerModeOverride(null);
            EqualBool(h, "drawer.container.restoredThemeOff", titled.ContainerSurfaceVisible, false);

            AetherTheme themeOn = light.WithContainerMode(AetherContainerMode.On);
            AetherDrawer themeDrawer = new AetherDrawer("甲", "正文", themeOn);
            EqualBool(h, "drawer.themeOn.visible", themeDrawer.ContainerSurfaceVisible, true);
            themeDrawer.SetContainerModeOverride(AetherContainerMode.Off);
            EqualBool(h, "drawer.themeOn.localOff", themeDrawer.ContainerSurfaceVisible, false);
            themeDrawer.SetContainerModeOverride(null);
            EqualBool(h, "drawer.themeOn.restored", themeDrawer.ContainerSurfaceVisible, true);
            themeDrawer.SetTintRole(AetherColorRole.Peach);
            EqualRoleColor(h, "drawer.tint.peach", themeDrawer.SurfaceWash.TintColor, light, AetherColorRole.Peach);
            themeDrawer.SetTintRole(AetherColorRole.Mist);
            themeDrawer.SetColorOverride(AetherColorRole.Mist, "#112233");
            EqualColor(h, "drawer.color.localWashTint", themeDrawer.SurfaceWash.TintColor, "#112233");
            themeDrawer.SetRadiusModeOverride(AetherRadiusMode.Subtle);
            EqualInt(h, "drawer.radius.localSubtle", themeDrawer.EffectiveRadiusPx, 10);
            themeDrawer.SetRadiusModeOverride(AetherRadiusMode.None);
            EqualInt(h, "drawer.radius.localNone", themeDrawer.EffectiveRadiusPx, 0);
            themeDrawer.ClearLocalOverrides();
            EqualBool(h, "drawer.clear.containerStaysThemeOn", themeDrawer.ContainerSurfaceVisible, true);

            AetherDrawer compact = new AetherDrawer("紧凑", "正文", light.WithDensity(AetherDensity.Compact));
            Close(h, "drawer.compact.padding", AetherTestHarness.StyleLengthValue(compact.style.paddingLeft), 16.0);
            AetherDrawer spacious = new AetherDrawer("宽松", "正文", light.WithDensity(AetherDensity.Spacious));
            Close(h, "drawer.spacious.padding", AetherTestHarness.StyleLengthValue(spacious.style.paddingLeft), 32.0);
            compact.Width = 320;
            Close(h, "drawer.customWidth.style", AetherTestHarness.StyleLengthValue(compact.style.width), 320.0);
            compact.Width = 0;
            EqualInt(h, "drawer.customWidth.fallback", compact.Width, 380);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush)
                .WithContainerMode(AetherContainerMode.On);
            AetherDrawer themeDrawer2 = new AetherDrawer("主题", "正文", light);
            AetherDrawerAction themeAction = themeDrawer2.AddFooterAction("主操作", AetherButtonVariant.Primary);
            themeDrawer2.SetTheme(darkBlush);
            EqualBool(h, "drawer.themePropagation.theme", themeDrawer2.Theme == darkBlush);
            EqualColor(h, "drawer.themePropagation.fill", themeDrawer2.AppliedFillColor,
                AetherPalette.ResolveHex(AetherPaletteName.Blush, AetherThemeMode.Dark, AetherColorRole.Surface));
            EqualColor(h, "drawer.themePropagation.title", themeDrawer2.TitleLabel.style.color.value,
                AetherPalette.ResolveHex(AetherPaletteName.Blush, AetherThemeMode.Dark, AetherColorRole.Text));
            EqualBool(h, "drawer.themePropagation.childTheme", themeAction.Button.Theme == darkBlush);
            EqualColorAlpha(h, "drawer.themePropagation.buttonFill", themeAction.Button.BackgroundColor,
                AetherPalette.ResolveHex(AetherPaletteName.Blush, AetherThemeMode.Dark, AetherColorRole.Primary), 1f);
            EqualBool(h, "drawer.themePropagation.container", themeDrawer2.ContainerSurfaceVisible, true);

            AetherTheme blur = light.WithBackdropBlurAvailable(true);
            AetherDrawer blurDrawer = new AetherDrawer("模糊", "正文",
                blur.WithContainerMode(AetherContainerMode.On));
            EqualBool(h, "drawer.blur.fallback", blurDrawer.BackdropBlurFallbackActive, true);
            EqualInt(h, "drawer.blur.appliedBlur", blurDrawer.AppliedBlurRadius, 0);
            EqualString(h, "drawer.blur.reason", blurDrawer.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            Close(h, "drawer.blur.fillAlpha", blurDrawer.AppliedFillColor.a, blur.ResolveSurface().FillOpacity, 0.01);
            AetherDrawer rtDrawer = new AetherDrawer("降低透明", "正文",
                blur.WithReducedTransparency(true).WithContainerMode(AetherContainerMode.On));
            Close(h, "drawer.reducedTransparency.alpha", rtDrawer.AppliedFillColor.a, 1.0);
            EqualString(h, "drawer.reducedTransparency.reason",
                rtDrawer.SurfaceApplication.FallbackReason, "reduced-transparency");
            AetherDrawer hcDrawer = new AetherDrawer("高对比", "正文",
                light.WithHighContrast(true).WithContainerMode(AetherContainerMode.On));
            EqualBool(h, "drawer.hc.washOff", hcDrawer.SurfaceWash.WashEnabled, false);
            Close(h, "drawer.hc.fillAlpha", hcDrawer.AppliedFillColor.a, 1.0);
            hcDrawer.CloseButton.SetShowFocusRing(true);
            EqualBool(h, "drawer.hc.focusFlag", hcDrawer.CloseButton.FocusRing.HighContrast, true);
            Close(h, "drawer.hc.focusStroke", hcDrawer.CloseButton.FocusRing.StrokeWidth, 3.0);

            AetherDrawer reduced = new AetherDrawer("静", "正文", light.WithReducedMotion(true));
            EqualInt(h, "drawer.reduced.transition", reduced.EffectiveTransitionMs, 0);
            reduced.Close();
            Close(h, "drawer.reduced.closeImmediate", reduced.OpenProgress, 0.0);
            reduced.Show();
            Close(h, "drawer.reduced.openImmediate", reduced.OpenProgress, 1.0);
            EqualBool(h, "drawer.reduced.notAnimating", reduced.IsAnimating, false);

            drawer.SetEnabled(false);
            Close(h, "drawer.disabled.opacity", drawer.style.opacity.value, 0.55);
            drawer.CloseButton.PerformClick();
            EqualBool(h, "drawer.disabled.closeIgnored", drawer.IsOpen, true);
            drawer.SetEnabled(true);
            Close(h, "drawer.enabled.opacity", drawer.style.opacity.value, 1.0);
        }

        private static void TestToast(AetherTestHarness h)
        {
            AetherTheme light = AetherTheme.Light();
            AetherToast toast = new AetherToast("已保存偏好", AetherToastTone.Info, light);
            EqualInt(h, "toast.durationDefault", toast.DurationMs, 4000);
            EqualInt(h, "toast.durationConst", AetherToast.DefaultDurationMs, 4000);
            Close(h, "toast.width", AetherTestHarness.StyleLengthValue(toast.style.width), 384.0);
            Close(h, "toast.minHeight", AetherTestHarness.StyleLengthValue(toast.style.minHeight), 48.0);
            Close(h, "toast.paddingTop", AetherTestHarness.StyleLengthValue(toast.style.paddingTop), 12.0);
            Close(h, "toast.paddingLeft", AetherTestHarness.StyleLengthValue(toast.style.paddingLeft), 16.0);
            EqualInt(h, "toast.radius", toast.EffectiveRadiusPx, 12);
            Close(h, "toast.radiusStyle", toast.style.borderTopLeftRadius.value.value, 12.0);
            EqualRoleColorAlpha(h, "toast.info.fill", toast.AppliedFillColor, light, AetherColorRole.Surface, 1f);
            EqualRoleColor(h, "toast.info.text", toast.TextColor, light, AetherColorRole.Text);
            EqualRoleColor(h, "toast.info.dot", toast.StatusDotColor, light, AetherColorRole.Accent);
            EqualRoleColor(h, "toast.info.washTint", toast.SurfaceWash.TintColor, light, AetherColorRole.Mist);
            EqualString(h, "toast.label.text", toast.LabelElement.text, "已保存偏好");
            Close(h, "toast.label.fontSize", toast.LabelElement.style.fontSize.value.value, 14.0);
            EqualString(h, "toast.accessible.name", toast.AccessibleName, "已保存偏好");
            EqualString(h, "toast.accessible.desc", toast.AccessibleDescription, "Aether info toast");
            EqualString(h, "toast.accessible.role", toast.AccessibleRole, "status");
            EqualBool(h, "toast.default.active", toast.IsActive, true);
            EqualBool(h, "toast.default.leaving", toast.IsLeaving, false);
            Close(h, "toast.default.progress", toast.Progress, 1.0);
            Close(h, "toast.default.timer", toast.TimerProgress, 0.0);
            Close(h, "toast.default.remaining", toast.RemainingFraction, 1.0);
            EqualBool(h, "toast.default.autoDismiss", toast.AutoDismiss, true);
            EqualBool(h, "toast.default.displayFlex", toast.style.display.value == DisplayStyle.Flex);
            Close(h, "toast.default.opacity", toast.style.opacity.value, 1.0);
            EqualInt(h, "toast.default.enterOffset", toast.EnterOffsetPx, 0);
            Close(h, "toast.default.scale", toast.ScaleFactor, 1.0);
            EqualInt(h, "toast.transition.normal", toast.EffectiveTransitionMs, 220);
            EqualBool(h, "toast.timerBar.visible", toast.TimerBarElement.style.display.value == DisplayStyle.Flex);
            EqualBool(h, "toast.timerBar.percent",
                toast.TimerBarElement.style.width.value.unit == LengthUnit.Percent
                && Math.Abs(toast.TimerBarElement.style.width.value.value - 100f) < 0.01f);
            EqualBool(h, "toast.close.focusable", toast.CloseButton.focusable, true);
            EqualString(h, "toast.close.accessibleName", toast.CloseButton.AccessibleName, "Dismiss toast");
            EqualBool(h, "toast.close.ringOutside", toast.CloseButton.FocusRing.Placement == AetherFocusPlacement.Outside);

            AetherToast success = new AetherToast("已完成", AetherToastTone.Success, light);
            EqualRoleColorAlpha(h, "toast.success.fill", success.AppliedFillColor, light, AetherColorRole.SuccessSoft, 1f);
            EqualRoleColor(h, "toast.success.text", success.TextColor, light, AetherColorRole.Success);
            EqualRoleColor(h, "toast.success.dot", success.StatusDotColor, light, AetherColorRole.Success);
            EqualRoleColor(h, "toast.success.washTint", success.SurfaceWash.TintColor, light, AetherColorRole.Mint);
            EqualString(h, "toast.success.desc", success.AccessibleDescription, "Aether success toast");
            AetherToast warning = new AetherToast("即将到期", AetherToastTone.Warning, AetherTheme.Dark());
            EqualRoleColorAlpha(h, "toast.warning.fill", warning.AppliedFillColor, AetherTheme.Dark(), AetherColorRole.WarningSoft, 1f);
            EqualRoleColor(h, "toast.warning.text", warning.TextColor, AetherTheme.Dark(), AetherColorRole.Warning);
            EqualRoleColor(h, "toast.warning.dot", warning.StatusDotColor, AetherTheme.Dark(), AetherColorRole.Warning);
            EqualRoleColor(h, "toast.warning.washTint", warning.SurfaceWash.TintColor, AetherTheme.Dark(), AetherColorRole.Peach);
            AetherToast danger = new AetherToast("失败", AetherToastTone.Danger, light);
            EqualRoleColorAlpha(h, "toast.danger.fill", danger.AppliedFillColor, light, AetherColorRole.DangerSoft, 1f);
            EqualRoleColor(h, "toast.danger.text", danger.TextColor, light, AetherColorRole.Danger);
            EqualRoleColor(h, "toast.danger.dot", danger.StatusDotColor, light, AetherColorRole.Danger);
            EqualString(h, "toast.danger.role", danger.AccessibleRole, "alert");
            EqualString(h, "toast.danger.desc", danger.AccessibleDescription, "Aether danger toast");
            EqualString(h, "toast.tone.key", AetherToastTones.Key(AetherToastTone.Warning), "warning");
            EqualBool(h, "toast.tone.fromKey", AetherToastTones.FromKey("DANGER") == AetherToastTone.Danger);
            EqualBool(h, "toast.tone.fromKeyUnknown", AetherToastTones.FromKey("x") == AetherToastTone.Info);

            toast.Tone = AetherToastTone.Success;
            EqualRoleColor(h, "toast.toneChange.text", toast.TextColor, light, AetherColorRole.Success);
            EqualString(h, "toast.toneChange.desc", toast.AccessibleDescription, "Aether success toast");
            toast.Tone = AetherToastTone.Info;
            toast.Text = "第二行";
            EqualString(h, "toast.textChange.label", toast.LabelElement.text, "第二行");
            EqualString(h, "toast.textChange.accessible", toast.AccessibleName, "第二行");

            int dismissRequests = 0;
            int dismissedEvents = 0;
            toast.DismissRequested += t => dismissRequests++;
            toast.Dismissed += t => dismissedEvents++;
            toast.BeginDismiss();
            EqualBool(h, "toast.leaving", toast.IsLeaving, true);
            EqualInt(h, "toast.beginDismiss.request", dismissRequests, 1);
            toast.BeginDismiss();
            EqualInt(h, "toast.beginDismiss.idempotent", dismissRequests, 1);
            toast.Dismiss();
            EqualBool(h, "toast.dismiss.inactive", toast.IsActive, false);
            EqualBool(h, "toast.dismiss.notLeaving", toast.IsLeaving, false);
            Close(h, "toast.dismiss.progress", toast.Progress, 0.0);
            EqualBool(h, "toast.dismiss.displayNone", toast.style.display.value == DisplayStyle.None);
            EqualInt(h, "toast.dismiss.event", dismissedEvents, 1);
            toast.Dismiss();
            EqualInt(h, "toast.dismiss.twiceIgnored", dismissedEvents, 1);
            toast.Show();
            EqualBool(h, "toast.show.active", toast.IsActive, true);
            Close(h, "toast.show.progress", toast.Progress, 1.0);
            Close(h, "toast.show.timerReset", toast.TimerProgress, 0.0);
            EqualBool(h, "toast.show.displayFlex", toast.style.display.value == DisplayStyle.Flex);
            toast.Dismiss();
            EqualInt(h, "toast.reshow.dismissEvent", dismissedEvents, 2);

            toast.Show();
            toast.SetTimerProgress(0.25f);
            Close(h, "toast.timer.quarter", toast.TimerProgress, 0.25);
            Close(h, "toast.timer.remaining", toast.RemainingFraction, 0.75);
            Close(h, "toast.timer.barPercent", toast.TimerBarWidthPercent, 75.0);
            Close(h, "toast.timer.barWidth", toast.TimerBarElement.style.width.value.value, 75.0);
            toast.ResetTimer();
            Close(h, "toast.timer.reset", toast.TimerProgress, 0.0);
            EqualBool(h, "toast.timer.tickShort", toast.AdvanceTimer(1f), false);
            Close(h, "toast.timer.tickProgress", toast.TimerProgress, 0.25, 0.01);
            EqualBool(h, "toast.timer.tickExpires", toast.AdvanceTimer(10f), true);
            EqualBool(h, "toast.timer.autoInactive", toast.IsActive, false);
            EqualInt(h, "toast.timer.autoDismissEvent", dismissedEvents, 3);
            EqualBool(h, "toast.timer.barHiddenAfterDismiss", toast.TimerBarElement.style.display.value == DisplayStyle.None);

            AetherToast noAuto = new AetherToast("手动", AetherToastTone.Info, light);
            noAuto.AutoDismiss = false;
            EqualBool(h, "toast.noAuto.tickIgnored", noAuto.AdvanceTimer(10f), false);
            EqualBool(h, "toast.noAuto.stillActive", noAuto.IsActive, true);
            EqualBool(h, "toast.noAuto.barHidden", noAuto.TimerBarElement.style.display.value == DisplayStyle.None);

            AetherToast progressToast = new AetherToast("动画", AetherToastTone.Info, light);
            progressToast.SetProgress(0.5f);
            Close(h, "toast.progress.half", progressToast.Progress, 0.5);
            Close(h, "toast.progress.opacity", progressToast.style.opacity.value, 0.5);
            EqualInt(h, "toast.progress.offset", progressToast.EnterOffsetPx, 4);
            Close(h, "toast.progress.scale", progressToast.ScaleFactor, 0.99, 0.001);
            progressToast.SetProgress(2f);
            Close(h, "toast.progress.clampHigh", progressToast.Progress, 1.0);
            progressToast.SetProgress(-1f);
            Close(h, "toast.progress.clampLow", progressToast.Progress, 0.0);
            EqualBool(h, "toast.progress.zeroHidden", progressToast.style.display.value == DisplayStyle.None);

            AetherToast closeToast = new AetherToast("关闭", AetherToastTone.Info, light);
            int closeDismissed = 0;
            closeToast.Dismissed += t => closeDismissed++;
            closeToast.CloseButton.PerformClick();
            EqualBool(h, "toast.closeButton.dismissed", closeToast.IsActive, false);
            EqualInt(h, "toast.closeButton.event", closeDismissed, 1);
            closeToast.ShowCloseButton = false;
            EqualBool(h, "toast.closeButton.hiddenOption", closeToast.CloseButton.style.display.value == DisplayStyle.None);

            AetherToast containerToast = new AetherToast("容器", AetherToastTone.Info,
                light.WithContainerMode(AetherContainerMode.On));
            EqualRoleColorAlpha(h, "toast.containerIndependent.fill", containerToast.AppliedFillColor,
                light, AetherColorRole.Surface, 1f);
            AetherToast blurToast = new AetherToast("模糊", AetherToastTone.Success, light.WithBackdropBlurAvailable(true));
            Close(h, "toast.blur.infoFillAlpha", blurToast.AppliedFillColor.a,
                light.WithBackdropBlurAvailable(true).ResolveSurface().StatusOpacity, 0.01);
            EqualBool(h, "toast.blur.fallback", blurToast.BackdropBlurFallbackActive, true);
            EqualInt(h, "toast.blur.appliedBlur", blurToast.AppliedBlurRadius, 0);
            EqualString(h, "toast.blur.reason", blurToast.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            AetherToast blurInfo = new AetherToast("信息", AetherToastTone.Info, light.WithBackdropBlurAvailable(true));
            Close(h, "toast.blur.infoAlpha", blurInfo.AppliedFillColor.a, 0.40, 0.01);
            AetherToast rtToast = new AetherToast("降低透明", AetherToastTone.Danger,
                light.WithBackdropBlurAvailable(true).WithReducedTransparency(true));
            Close(h, "toast.reducedTransparency.alpha", rtToast.AppliedFillColor.a, 1.0);
            EqualString(h, "toast.reducedTransparency.reason",
                rtToast.SurfaceApplication.FallbackReason, "reduced-transparency");
            AetherToast hcToast = new AetherToast("高对比", AetherToastTone.Danger, light.WithHighContrast(true));
            EqualBool(h, "toast.hc.washOff", hcToast.SurfaceWash.WashEnabled, false);
            Close(h, "toast.hc.alpha", hcToast.AppliedFillColor.a, 1.0);
            AetherToast subtleToast = new AetherToast("小圆角", AetherToastTone.Info,
                light.WithRadiusMode(AetherRadiusMode.Subtle));
            EqualInt(h, "toast.radius.subtle", subtleToast.EffectiveRadiusPx, 6);
            AetherToast noneToast = new AetherToast("直角", AetherToastTone.Info,
                light.WithRadiusMode(AetherRadiusMode.None));
            EqualInt(h, "toast.radius.none", noneToast.EffectiveRadiusPx, 0);
            AetherToast reducedToast = new AetherToast("静", AetherToastTone.Info, light.WithReducedMotion(true));
            EqualInt(h, "toast.reduced.transition", reducedToast.EffectiveTransitionMs, 0);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush);
            toast.Show();
            toast.SetTheme(darkBlush);
            EqualRoleColorAlpha(h, "toast.themePropagation.fill", toast.AppliedFillColor,
                darkBlush, AetherColorRole.Surface, 1f);
            EqualRoleColor(h, "toast.themePropagation.text", toast.TextColor, darkBlush, AetherColorRole.Text);
            EqualBool(h, "toast.themePropagation.child", toast.CloseButton.Theme == darkBlush);
            toast.SetColorOverride(AetherColorRole.Surface, "#ff0000");
            EqualColorAlpha(h, "toast.color.localOverride", toast.AppliedFillColor, "#ff0000", 1f);
            toast.ClearLocalOverrides();

            AetherToast disabledToast = new AetherToast("禁用", AetherToastTone.Info, light);
            disabledToast.SetEnabled(false);
            Close(h, "toast.disabled.opacity", disabledToast.style.opacity.value, 0.55);
            disabledToast.SetEnabled(true);
            Close(h, "toast.enabled.opacity", disabledToast.style.opacity.value, 1.0);
        }

        private static void TestToastRegion(AetherTestHarness h)
        {
            AetherTheme light = AetherTheme.Light();
            AetherToastRegion region = new AetherToastRegion(light);
            EqualInt(h, "region.maxVisible", AetherToastRegion.MaxVisible, 3);
            EqualInt(h, "region.maxVisibleProperty", region.MaxVisibleCount, 3);
            EqualString(h, "region.accessible.name", region.AccessibleName, "Notifications");
            EqualString(h, "region.accessible.desc", region.AccessibleDescription, "Aether toast region");
            EqualString(h, "region.accessible.role", region.AccessibleRole, "region");
            Close(h, "region.background.alpha", region.style.backgroundColor.value.a, 0.0);
            EqualBool(h, "region.surfaceShell", region.SurfaceShellVisible, false);
            EqualBool(h, "region.washOff", region.SurfaceWash.WashEnabled, false);
            EqualInt(h, "region.default.visible", region.VisibleCount, 0);
            EqualInt(h, "region.default.queued", region.QueuedCount, 0);

            int shown = 0;
            int dismissed = 0;
            int queued = 0;
            region.ToastShown += t => shown++;
            region.ToastDismissed += t => dismissed++;
            region.ToastQueued += t => queued++;

            AetherToast t1 = region.Show("一");
            AetherToast t2 = region.Show("二", AetherToastTone.Success);
            AetherToast t3 = region.Show("三", AetherToastTone.Warning);
            EqualInt(h, "region.three.visible", region.VisibleCount, 3);
            EqualInt(h, "region.three.queued", region.QueuedCount, 0);
            EqualInt(h, "region.three.total", region.TotalCount, 3);
            EqualInt(h, "region.three.shownEvents", shown, 3);
            EqualBool(h, "region.three.attached", region.Contains(t1) && region.Contains(t2) && region.Contains(t3));
            EqualBool(h, "region.three.order", region.VisibleToasts[0] == t1 && region.VisibleToasts[2] == t3);
            Close(h, "region.spacing.secondMargin", AetherTestHarness.StyleLengthValue(t2.style.marginTop), 8.0);
            Close(h, "region.spacing.firstMargin", AetherTestHarness.StyleLengthValue(t1.style.marginTop), 0.0);

            AetherToast t4 = region.Show("四", AetherToastTone.Danger, 1000);
            EqualInt(h, "region.four.visible", region.VisibleCount, 3);
            EqualInt(h, "region.four.queued", region.QueuedCount, 1);
            EqualInt(h, "region.four.total", region.TotalCount, 4);
            EqualInt(h, "region.four.queuedEvents", queued, 1);
            EqualBool(h, "region.four.queuedNotAttached", t4.parent == null);
            EqualBool(h, "region.four.queuedSingle", region.QueuedToasts[0] == t4);

            region.Tick(4f);
            EqualInt(h, "region.tick.autoDismissed", dismissed, 3);
            EqualInt(h, "region.tick.shownPromoted", shown, 4);
            EqualInt(h, "region.tick.visible", region.VisibleCount, 1);
            EqualInt(h, "region.tick.queued", region.QueuedCount, 0);
            EqualBool(h, "region.tick.promotedIsT4", region.VisibleToasts[0] == t4);
            EqualBool(h, "region.tick.t4Active", t4.IsActive, true);
            EqualBool(h, "region.tick.t4Attached", region.Contains(t4));
            EqualBool(h, "region.tick.t1Inactive", t1.IsActive, false);

            region.Tick(1f);
            EqualInt(h, "region.tick2.autoDismissed", dismissed, 4);
            EqualInt(h, "region.tick2.visible", region.VisibleCount, 0);
            EqualInt(h, "region.tick2.queued", region.QueuedCount, 0);

            AetherToastRegion queueRegion = new AetherToastRegion(light);
            AetherToast q1 = queueRegion.Show("a");
            queueRegion.Show("b");
            queueRegion.Show("c");
            AetherToast q4 = queueRegion.Show("d");
            EqualInt(h, "region.queue.visible3", queueRegion.VisibleCount, 3);
            EqualInt(h, "region.queue.queued1", queueRegion.QueuedCount, 1);
            queueRegion.Dismiss(q4);
            EqualInt(h, "region.queue.manualQueuedDismissed", queueRegion.QueuedCount, 0);
            EqualBool(h, "region.queue.queuedToastInactive", q4.IsActive, false);
            queueRegion.Dismiss(q1);
            EqualInt(h, "region.queue.manualVisibleDismissed", queueRegion.VisibleCount, 2);
            EqualInt(h, "region.queue.manualDismissedEvents", queueRegion.TotalCount, 2);
            queueRegion.DismissAll();
            EqualInt(h, "region.queue.dismissAllVisible", queueRegion.VisibleCount, 0);
            EqualInt(h, "region.queue.dismissAllQueued", queueRegion.QueuedCount, 0);

            AetherToast timed = region.Show("计时", AetherToastTone.Info, 2000);
            region.Tick(0.5f);
            Close(h, "region.timed.quarter", timed.TimerProgress, 0.25, 0.01);
            Close(h, "region.timed.remaining", timed.RemainingFraction, 0.75, 0.01);
            region.Tick(0.5f);
            Close(h, "region.timed.half", timed.TimerProgress, 0.5, 0.01);
            region.Tick(1f);
            EqualBool(h, "region.timed.autoDismissed", timed.IsActive, false);
            EqualInt(h, "region.timed.visible", region.VisibleCount, 0);

            AetherToast manual = region.Show("手动");
            manual.CloseButton.PerformClick();
            EqualBool(h, "region.manualClose.inactive", manual.IsActive, false);
            EqualInt(h, "region.manualClose.visible", region.VisibleCount, 0);

            AetherToastRegion containerRegion = new AetherToastRegion(light.WithContainerMode(AetherContainerMode.On));
            AetherToast containerToast = containerRegion.Show("容器");
            EqualBool(h, "region.containerIndependent.bgAlpha", containerRegion.style.backgroundColor.value.a == 0f);
            EqualBool(h, "region.containerIndependent.shell", containerRegion.SurfaceShellVisible, false);
            EqualRoleColorAlpha(h, "region.containerIndependent.toastFill", containerToast.AppliedFillColor,
                light, AetherColorRole.Surface, 1f);

            AetherToastRegion reducedRegion = new AetherToastRegion(light.WithReducedMotion(true));
            AetherToast reducedToast = reducedRegion.Show("静");
            EqualInt(h, "region.reduced.transition", reducedToast.EffectiveTransitionMs, 0);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush);
            AetherToastRegion themeRegion = new AetherToastRegion(light);
            AetherToast visibleToast = themeRegion.Show("主题");
            themeRegion.Show("二");
            themeRegion.Show("三");
            AetherToast queuedToast = themeRegion.Show("四");
            EqualInt(h, "region.theme.queuedSetup", themeRegion.QueuedCount, 1);
            themeRegion.SetTheme(darkBlush);
            EqualBool(h, "region.theme.visibleTheme", visibleToast.Theme == darkBlush);
            EqualBool(h, "region.theme.queuedTheme", queuedToast.Theme == darkBlush);
            EqualRoleColorAlpha(h, "region.theme.visibleFill", visibleToast.AppliedFillColor,
                darkBlush, AetherColorRole.Surface, 1f);
            EqualRoleColor(h, "region.theme.visibleText", visibleToast.TextColor, darkBlush, AetherColorRole.Text);

            region.DismissAll();
            AetherToastRegion auto = new AetherToastRegion(light);
            EqualBool(h, "region.autoSchedule.default", auto.AutoSchedule, true);
            auto.AutoSchedule = false;
            EqualBool(h, "region.autoSchedule.off", auto.AutoSchedule, false);

            // Scheduler path: real elapsed time from the scheduler clock, not frame deltaTime.
            AetherToastRegion scheduledRegion = new AetherToastRegion(light);
            AetherToast scheduledToast = scheduledRegion.Show("调度", AetherToastTone.Info, 4000);
            scheduledRegion.ResetSchedulerClock(100f);
            Close(h, "region.scheduler.deltaFirst", scheduledRegion.AdvanceSchedulerClock(100.1f), 0.1, 0.001);
            Close(h, "region.scheduler.lastTime", scheduledRegion.LastSchedulerTime, 100.1, 0.001);
            Close(h, "region.scheduler.timerFirst", scheduledToast.TimerProgress, 0.025, 0.001);
            Close(h, "region.scheduler.deltaTwoSeconds", scheduledRegion.AdvanceSchedulerClock(102.1f), 2.0, 0.001);
            Close(h, "region.scheduler.timerTwoSeconds", scheduledToast.TimerProgress, 0.525, 0.001);
            EqualBool(h, "region.scheduler.stillActive", scheduledToast.IsActive, true);
            Close(h, "region.scheduler.deltaBackwards", scheduledRegion.AdvanceSchedulerClock(101f), 0.0);
            Close(h, "region.scheduler.deltaEqual", scheduledRegion.AdvanceSchedulerClock(102.1f), 0.0);
            Close(h, "region.scheduler.timerAfterIgnored", scheduledToast.TimerProgress, 0.525, 0.001);
            Close(h, "region.scheduler.deltaFinish", scheduledRegion.AdvanceSchedulerClock(104.1f), 2.0, 0.001);
            EqualBool(h, "region.scheduler.autoDismissed", scheduledToast.IsActive, false);
            EqualInt(h, "region.scheduler.visibleZero", scheduledRegion.VisibleCount, 0);

            AetherToastRegion ticksRegion = new AetherToastRegion(light);
            AetherToast ticksToast = ticksRegion.Show("四十次", AetherToastTone.Info, 4000);
            ticksRegion.ResetSchedulerClock(0f);
            for (int i = 1; i <= 39; i++)
            {
                ticksRegion.AdvanceSchedulerClock(i * 0.1f);
            }
            EqualBool(h, "region.scheduler.39TicksActive", ticksToast.IsActive, true);
            Check(h, "region.scheduler.39TicksProgress",
                ticksToast.TimerProgress > 0.95f && ticksToast.TimerProgress < 1f,
                "progress=" + ticksToast.TimerProgress);
            ticksRegion.AdvanceSchedulerClock(4.05f);
            EqualBool(h, "region.scheduler.expiredNearFourSeconds", ticksToast.IsActive, false);
            EqualInt(h, "region.scheduler.visibleAfterTicks", ticksRegion.VisibleCount, 0);

            AetherToastRegion initRegion = new AetherToastRegion(light);
            AetherToast initToast = initRegion.Show("初始", AetherToastTone.Info, 4000);
            Close(h, "region.scheduler.firstCallDelta", initRegion.AdvanceSchedulerClock(50f), 0.0);
            Close(h, "region.scheduler.firstCallTimer", initToast.TimerProgress, 0.0);
            Close(h, "region.scheduler.secondCallDelta", initRegion.AdvanceSchedulerClock(50.1f), 0.1, 0.001);
            Close(h, "region.scheduler.secondCallTimer", initToast.TimerProgress, 0.025, 0.001);

            AetherToastRegion schedQueue = new AetherToastRegion(light);
            AetherToast sq1 = schedQueue.Show("一", AetherToastTone.Info, 4000);
            AetherToast sq2 = schedQueue.Show("二", AetherToastTone.Info, 4000);
            AetherToast sq3 = schedQueue.Show("三", AetherToastTone.Info, 4000);
            AetherToast sq4 = schedQueue.Show("四", AetherToastTone.Info, 4000);
            schedQueue.ResetSchedulerClock(0f);
            schedQueue.AdvanceSchedulerClock(4.05f);
            EqualInt(h, "region.scheduler.queueVisible", schedQueue.VisibleCount, 1);
            EqualInt(h, "region.scheduler.queueQueued", schedQueue.QueuedCount, 0);
            EqualBool(h, "region.scheduler.queuePromotedT4", schedQueue.VisibleToasts[0] == sq4);
            EqualBool(h, "region.scheduler.queuePromotedActive", sq4.IsActive, true);
            EqualBool(h, "region.scheduler.queueExpired", !sq1.IsActive && !sq2.IsActive && !sq3.IsActive);
        }

        private static void TestMenu(AetherTestHarness h)
        {
            AetherTheme light = AetherTheme.Light();
            AetherMenu menu = new AetherMenu(light);
            EqualBool(h, "menu.default.closed", menu.IsOpen, false);
            EqualBool(h, "menu.default.displayNone", menu.style.display.value == DisplayStyle.None);
            EqualInt(h, "menu.default.items", menu.ItemCount, 0);
            EqualInt(h, "menu.default.selected", menu.SelectedIndex, -1);
            EqualInt(h, "menu.default.highlighted", menu.HighlightedIndex, -1);
            EqualInt(h, "menu.default.hovered", menu.HoveredIndex, -1);
            EqualInt(h, "menu.default.minWidth", menu.MinWidth, 192);
            EqualInt(h, "menu.default.rowHeight", menu.RowHeight, 36);
            EqualInt(h, "menu.default.padding", menu.Padding, 6);
            EqualInt(h, "menu.default.maxHeight", menu.MaxHeight, 320);
            EqualInt(h, "menu.default.maxVisibleRows", menu.MaxVisibleRows, 8);
            Close(h, "menu.paddingStyle", AetherTestHarness.StyleLengthValue(menu.style.paddingLeft), 6.0);
            Close(h, "menu.minWidthStyle", AetherTestHarness.StyleLengthValue(menu.style.minWidth), 192.0);
            Close(h, "menu.maxHeightStyle", AetherTestHarness.StyleLengthValue(menu.style.maxHeight), 320.0);
            EqualInt(h, "menu.default.radius", menu.EffectiveRadiusPx, 12);
            EqualRoleColorAlpha(h, "menu.default.fill", menu.MenuFillColor, light, AetherColorRole.Surface, 1f);
            EqualBool(h, "menu.default.wash", menu.SurfaceWash.WashEnabled, true);
            EqualBool(h, "menu.default.containerIndependent", menu.ContainerIndependent, true);
            EqualString(h, "menu.accessible.name", menu.AccessibleName, "Menu");
            EqualString(h, "menu.accessible.desc", menu.AccessibleDescription, "Aether menu");
            EqualString(h, "menu.accessible.role", menu.AccessibleRole, "menu");
            EqualBool(h, "menu.default.closeOutside", menu.CloseOnOutsideClick, true);
            EqualBool(h, "menu.default.closeEscape", menu.CloseOnEscape, true);
            EqualInt(h, "menu.transition.normal", menu.EffectiveTransitionMs, 140);
            EqualBool(h, "menu.focusable", menu.focusable, true);
            EqualInt(h, "menu.tabIndex", menu.tabIndex, 0);

            AetherMenuItem i0 = menu.AddItem("复制链接");
            AetherMenuItem i1 = menu.AddItem("导出记录");
            AetherMenuItem i2 = menu.AddItem("删除", true);
            AetherMenuItem i3 = menu.AddItem("设置");
            EqualInt(h, "menu.add.count", menu.ItemCount, 4);
            EqualBool(h, "menu.itemAt", menu.ItemAt(1) == i1);
            EqualBool(h, "menu.itemAtInvalid", menu.ItemAt(9) == null);
            EqualString(h, "menu.item0.text", i0.Text, "复制链接");
            EqualString(h, "menu.item0.label", i0.LabelElement.text, "复制链接");
            EqualInt(h, "menu.item0.index", i0.Index, 0);
            EqualBool(h, "menu.item0.focusable", i0.focusable, true);
            EqualInt(h, "menu.item0.tabIndex", i0.tabIndex, 0);
            EqualString(h, "menu.item0.accessibleName", i0.AccessibleName, "复制链接");
            EqualString(h, "menu.item0.accessibleRole", i0.AccessibleRole, "menuitem");
            EqualBool(h, "menu.item0.ringInside", i0.FocusRing.Placement == AetherFocusPlacement.Inside);
            Close(h, "menu.item0.height", AetherTestHarness.StyleLengthValue(i0.style.height), 36.0);
            Close(h, "menu.item0.paddingLeft", AetherTestHarness.StyleLengthValue(i0.style.paddingLeft), 20.0);
            Close(h, "menu.item0.paddingRight", AetherTestHarness.StyleLengthValue(i0.style.paddingRight), 12.0);
            EqualInt(h, "menu.item0.radius", i0.EffectiveRadiusPx, 8);
            EqualBool(h, "menu.item0.barHidden", i0.SelectionBarElement.style.display.value == DisplayStyle.None);
            Close(h, "menu.item0.barWidth", AetherTestHarness.StyleLengthValue(i0.SelectionBarElement.style.width), 3.0);
            Close(h, "menu.item0.barHeight", AetherTestHarness.StyleLengthValue(i0.SelectionBarElement.style.height), 24.0);
            EqualBool(h, "menu.item2.disabled", i2.IsDisabled, true);
            Close(h, "menu.item2.disabledOpacity", i2.style.opacity.value, 0.55);
            EqualBool(h, "menu.item2.notFocusable", i2.focusable, false);
            EqualInt(h, "menu.item2.tabIndexNeg", i2.tabIndex, -1);
            EqualString(h, "menu.item2.accessibleDesc", i2.AccessibleDescription, "Disabled");
            EqualBool(h, "menu.isItemDisabled", menu.IsItemDisabled(2), true);
            EqualString(h, "menu.itemLabel", menu.ItemLabel(1), "导出记录");

            int openEvents = 0;
            bool lastOpen = false;
            int selectionEvents = 0;
            int lastSelected = -1;
            AetherMenuItem lastSelectedItem = null;
            int activated = 0;
            AetherMenuItem lastActivated = null;
            menu.OpenedChanged += v =>
            {
                openEvents++;
                lastOpen = v;
            };
            menu.SelectionChanged += (index, item) =>
            {
                selectionEvents++;
                lastSelected = index;
                lastSelectedItem = item;
            };
            menu.ItemActivated += item =>
            {
                activated++;
                lastActivated = item;
            };

            menu.Show();
            EqualBool(h, "menu.open.state", menu.IsOpen, true);
            EqualBool(h, "menu.open.displayFlex", menu.style.display.value == DisplayStyle.Flex);
            Close(h, "menu.open.progress", menu.OpenProgress, 1.0);
            Close(h, "menu.open.top", menu.style.top.value.value, 0.0);
            Close(h, "menu.open.scale", menu.ScaleFactor, 1.0);
            EqualInt(h, "menu.open.events", openEvents, 1);
            EqualBool(h, "menu.open.lastOpen", lastOpen, true);
            menu.ToggleOpen();
            EqualBool(h, "menu.toggle.closed", menu.IsOpen, false);
            EqualInt(h, "menu.toggle.events", openEvents, 2);
            EqualBool(h, "menu.toggle.lastFalse", lastOpen, false);
            menu.SetOpenProgress(0.5f);
            Close(h, "menu.progress.half", menu.OpenProgress, 0.5);

            menu.Show();
            menu.SetOpenProgress(0.5f);
            Close(h, "menu.progress.halfOpen", menu.OpenProgress, 0.5);
            Close(h, "menu.progress.offset", menu.EnterOffsetPx, -2.0);
            Close(h, "menu.progress.topStyle", menu.style.top.value.value, -2.0);
            Close(h, "menu.progress.scale", menu.ScaleFactor, 0.99, 0.001);
            Close(h, "menu.progress.opacity", menu.style.opacity.value, 0.5);
            menu.SetOpenProgress(1f);

            menu.MaxHeight = 100;
            EqualInt(h, "menu.window.maxVisibleRows", menu.MaxVisibleRows, 2);
            EqualInt(h, "menu.window.visibleRows", menu.VisibleRowCount, 2);
            EqualInt(h, "menu.window.startRow", menu.VisibleStartRow, 0);
            EqualBool(h, "menu.window.item0Visible", i0.style.display.value == DisplayStyle.Flex);
            EqualBool(h, "menu.window.item1Visible", i1.style.display.value == DisplayStyle.Flex);
            EqualBool(h, "menu.window.item2Hidden", i2.style.display.value == DisplayStyle.None);
            EqualBool(h, "menu.window.item3Hidden", i3.style.display.value == DisplayStyle.None);
            EqualBool(h, "menu.highlight.first", menu.HighlightFirst(), true);
            EqualInt(h, "menu.highlight.firstIndex", menu.HighlightedIndex, 0);
            EqualBool(h, "menu.move.down1", menu.MoveHighlight(1), true);
            EqualInt(h, "menu.move.down1Index", menu.HighlightedIndex, 1);
            EqualBool(h, "menu.move.down2SkipsDisabled", menu.MoveHighlight(1), true);
            EqualInt(h, "menu.move.down2Index", menu.HighlightedIndex, 3);
            EqualInt(h, "menu.window.scrolledStart", menu.VisibleStartRow, 2);
            EqualBool(h, "menu.window.scrolledItem0Hidden", i0.style.display.value == DisplayStyle.None);
            EqualBool(h, "menu.window.scrolledItem2Visible", i2.style.display.value == DisplayStyle.Flex);
            EqualBool(h, "menu.window.scrolledItem3Visible", i3.style.display.value == DisplayStyle.Flex);
            EqualBool(h, "menu.move.wrapDown", menu.MoveHighlight(1), true);
            EqualInt(h, "menu.move.wrapDownIndex", menu.HighlightedIndex, 0);
            EqualBool(h, "menu.move.wrapUp", menu.MoveHighlight(-1), true);
            EqualInt(h, "menu.move.wrapUpIndex", menu.HighlightedIndex, 3);
            EqualBool(h, "menu.highlight.last", menu.HighlightLast(), true);
            EqualInt(h, "menu.highlight.lastIndex", menu.HighlightedIndex, 3);
            EqualBool(h, "menu.highlight.firstAgain", menu.HighlightFirst(), true);
            EqualInt(h, "menu.highlight.firstAgainIndex", menu.HighlightedIndex, 0);
            menu.MaxHeight = 320;
            EqualInt(h, "menu.window.maxVisibleRowsRestored", menu.MaxVisibleRows, 8);
            EqualInt(h, "menu.window.visibleRowsRestored", menu.VisibleRowCount, 4);
            EqualInt(h, "menu.window.startRestored", menu.VisibleStartRow, 0);
            EqualBool(h, "menu.window.item0VisibleAgain", i0.style.display.value == DisplayStyle.Flex);

            menu.SetHoveredIndex(1);
            EqualInt(h, "menu.hover.index", menu.HoveredIndex, 1);
            EqualBool(h, "menu.hover.item1", i1.IsHovered, true);
            Check(h, "menu.hover.fillAlpha", i1.BackgroundColor.a > 0.05f);
            EqualRoleColor(h, "menu.hover.text", i1.TextColor, light, AetherColorRole.Accent);
            menu.SetHoveredIndex(2);
            EqualInt(h, "menu.hover.disabledRejected", menu.HoveredIndex, -1);
            menu.SetHoveredIndex(1);
            menu.SetHoveredIndex(-1);
            EqualInt(h, "menu.hover.cleared", menu.HoveredIndex, -1);
            EqualBool(h, "menu.hover.itemCleared", i1.IsHovered, false);
            Close(h, "menu.hover.clearedAlpha", i1.BackgroundColor.a, 0.0);

            AetherMenu selectMenu = new AetherMenu(light);
            AetherMenuItem s0 = selectMenu.AddItem("一");
            AetherMenuItem s1 = selectMenu.AddItem("二");
            AetherMenuItem s2 = selectMenu.AddItem("禁用", true);
            AetherMenuItem s3 = selectMenu.AddItem("三");
            int selEvents = 0;
            int selIndex = -99;
            AetherMenuItem selItem = null;
            int actEvents = 0;
            AetherMenuItem actItem = null;
            selectMenu.SelectionChanged += (index, item) =>
            {
                selEvents++;
                selIndex = index;
                selItem = item;
            };
            selectMenu.ItemActivated += item =>
            {
                actEvents++;
                actItem = item;
            };
            selectMenu.Show();
            EqualBool(h, "menu.select.ok", selectMenu.Select(1), true);
            EqualInt(h, "menu.select.index", selectMenu.SelectedIndex, 1);
            EqualString(h, "menu.select.label", selectMenu.SelectedLabel, "二");
            EqualInt(h, "menu.select.events", selEvents, 1);
            EqualInt(h, "menu.select.eventIndex", selIndex, 1);
            EqualBool(h, "menu.select.eventItem", selItem == s1);
            EqualBool(h, "menu.select.itemFlag", s1.IsSelected, true);
            Close(h, "menu.select.fillAlpha", s1.BackgroundColor.a, 0.10, 0.01);
            EqualRoleColor(h, "menu.select.text", s1.TextColor, light, AetherColorRole.Primary);
            EqualBool(h, "menu.select.bold", s1.LabelElement.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            EqualBool(h, "menu.select.barVisible", s1.SelectionBarElement.style.display.value == DisplayStyle.Flex);
            EqualRoleColor(h, "menu.select.barColor", s1.SelectionBarElement.style.backgroundColor.value,
                light, AetherColorRole.Primary);
            Close(h, "menu.select.barLeft", AetherTestHarness.StyleLengthValue(s1.SelectionBarElement.style.left), 4.0);
            Close(h, "menu.select.barTop", AetherTestHarness.StyleLengthValue(s1.SelectionBarElement.style.top), 6.0);
            EqualString(h, "menu.select.desc", s1.AccessibleDescription, "Selected");
            EqualBool(h, "menu.select.otherNotSelected", s0.IsSelected, false);
            Close(h, "menu.select.otherAlpha", s0.BackgroundColor.a, 0.0);
            EqualRoleColor(h, "menu.select.otherText", s0.TextColor, light, AetherColorRole.Text);
            EqualBool(h, "menu.select.sameReturnsTrue", selectMenu.Select(1), true);
            EqualInt(h, "menu.select.sameNoEvent", selEvents, 1);
            EqualBool(h, "menu.select.disabledRejected", selectMenu.Select(2), false);
            EqualInt(h, "menu.select.disabledKeeps", selectMenu.SelectedIndex, 1);
            EqualBool(h, "menu.select.activate", selectMenu.Activate(3), true);
            EqualInt(h, "menu.select.activateSelected", selectMenu.SelectedIndex, 3);
            EqualInt(h, "menu.select.activateSelectionEvents", selEvents, 2);
            EqualInt(h, "menu.select.activateEvents", actEvents, 1);
            EqualBool(h, "menu.select.activateItem", actItem == s3);
            EqualBool(h, "menu.select.activateCloses", selectMenu.IsOpen, false);
            selectMenu.ClearSelection();
            EqualInt(h, "menu.select.cleared", selectMenu.SelectedIndex, -1);

            AetherMenu keyMenu = new AetherMenu(light);
            keyMenu.AddItem("一");
            keyMenu.AddItem("二");
            keyMenu.AddItem("禁用", true);
            AetherMenuItem k3 = keyMenu.AddItem("三");
            int keyActivated = 0;
            AetherMenuItem keyActivatedItem = null;
            keyMenu.ItemActivated += item =>
            {
                keyActivated++;
                keyActivatedItem = item;
            };
            keyMenu.Show();
            EqualBool(h, "menu.key.downHandled", keyMenu.HandleKeyDown(KeyCode.DownArrow), true);
            EqualInt(h, "menu.key.downFromNoneFirst", keyMenu.HighlightedIndex, 0);
            EqualBool(h, "menu.key.down2", keyMenu.HandleKeyDown(KeyCode.DownArrow), true);
            EqualInt(h, "menu.key.down2Index", keyMenu.HighlightedIndex, 1);
            EqualBool(h, "menu.key.down3Skip", keyMenu.HandleKeyDown(KeyCode.DownArrow), true);
            EqualInt(h, "menu.key.down3Index", keyMenu.HighlightedIndex, 3);
            EqualBool(h, "menu.key.downWrap", keyMenu.HandleKeyDown(KeyCode.DownArrow), true);
            EqualInt(h, "menu.key.downWrapIndex", keyMenu.HighlightedIndex, 0);
            EqualBool(h, "menu.key.upWrap", keyMenu.HandleKeyDown(KeyCode.UpArrow), true);
            EqualInt(h, "menu.key.upWrapIndex", keyMenu.HighlightedIndex, 3);
            EqualBool(h, "menu.key.home", keyMenu.HandleKeyDown(KeyCode.Home), true);
            EqualInt(h, "menu.key.homeIndex", keyMenu.HighlightedIndex, 0);
            EqualBool(h, "menu.key.end", keyMenu.HandleKeyDown(KeyCode.End), true);
            EqualInt(h, "menu.key.endIndex", keyMenu.HighlightedIndex, 3);
            EqualBool(h, "menu.key.enter", keyMenu.HandleKeyDown(KeyCode.Return), true);
            EqualInt(h, "menu.key.enterActivated", keyActivated, 1);
            EqualBool(h, "menu.key.enterItem", keyActivatedItem == k3);
            EqualBool(h, "menu.key.enterCloses", keyMenu.IsOpen, false);
            keyMenu.Show();
            EqualBool(h, "menu.key.highlightFirst", keyMenu.HighlightFirst(), true);
            EqualBool(h, "menu.key.space", keyMenu.HandleKeyDown(KeyCode.Space), true);
            EqualInt(h, "menu.key.spaceActivated", keyActivated, 2);
            EqualBool(h, "menu.key.spaceCloses", keyMenu.IsOpen, false);
            keyMenu.Show();
            EqualBool(h, "menu.key.escape", keyMenu.HandleKeyDown(KeyCode.Escape), true);
            EqualBool(h, "menu.key.escapeCloses", keyMenu.IsOpen, false);
            keyMenu.Show();
            keyMenu.CloseOnEscape = false;
            EqualBool(h, "menu.key.escapeDisabled", keyMenu.HandleKeyDown(KeyCode.Escape), false);
            EqualBool(h, "menu.key.escapeDisabledStaysOpen", keyMenu.IsOpen, true);
            keyMenu.CloseOnEscape = true;
            keyMenu.Close();
            EqualBool(h, "menu.key.closedDoesNothing", keyMenu.HandleKeyDown(KeyCode.DownArrow), false);

            keyMenu.Show();
            EqualBool(h, "menu.outside.handled", keyMenu.HandleClickOutside(), true);
            EqualBool(h, "menu.outside.closes", keyMenu.IsOpen, false);
            keyMenu.Show();
            keyMenu.CloseOnOutsideClick = false;
            EqualBool(h, "menu.outside.disabled", keyMenu.HandleClickOutside(), false);
            EqualBool(h, "menu.outside.disabledStaysOpen", keyMenu.IsOpen, true);
            keyMenu.CloseOnOutsideClick = true;
            keyMenu.Hide();
            EqualBool(h, "menu.hide.closed", keyMenu.IsOpen, false);

            AetherMenu focusMenu = new AetherMenu(light);
            AetherMenuItem f0 = focusMenu.AddItem("一");
            AetherMenuItem f1 = focusMenu.AddItem("二");
            focusMenu.Show();
            EqualBool(h, "menu.highlightIndex.valid", focusMenu.SetHighlightedIndex(1), true);
            EqualInt(h, "menu.highlightIndex.index", focusMenu.HighlightedIndex, 1);
            EqualBool(h, "menu.highlightIndex.item", f1.IsHighlighted, true);
            EqualBool(h, "menu.highlightIndex.invalidDisabled", focusMenu.SetHighlightedIndex(5), false);
            EqualInt(h, "menu.highlightIndex.resetInvalid", focusMenu.HighlightedIndex, -1);
            focusMenu.SetHighlightedIndex(1);
            focusMenu.SetShowFocusRing(true);
            EqualBool(h, "menu.focusRing.showFlag", focusMenu.ShowFocusRing, true);
            EqualBool(h, "menu.focusRing.visible", f1.FocusRing.FocusVisible, true);
            EqualBool(h, "menu.focusRing.visibleFlag", f1.IsFocusRingVisible, true);
            EqualRoleColor(h, "menu.focusRing.accent", f1.FocusRing.Accent, light, AetherColorRole.Primary);
            EqualInt(h, "menu.focusRing.meshedRadius", f1.FocusRing.MeshedRadiusPx, f1.EffectiveRadiusPx - 2);
            Close(h, "menu.focusRing.stroke", f1.FocusRing.StrokeWidth, 2.0);
            focusMenu.SetShowFocusRing(false);
            EqualBool(h, "menu.focusRing.hidden", f1.FocusRing.FocusVisible, false);
            Check(h, "menu.highlight.activeFill", f1.BackgroundColor.a > 0.05f);
            EqualRoleColor(h, "menu.highlight.text", f1.TextColor, light, AetherColorRole.Accent);
            EqualBool(h, "menu.highlight.stillWorkable", f0 != null);

            AetherMenu clickMenu = new AetherMenu(light);
            AetherMenuItem c0 = clickMenu.AddItem("甲");
            AetherMenuItem c1 = clickMenu.AddItem("乙");
            int clickActivated = 0;
            clickMenu.ItemActivated += item => clickActivated++;
            clickMenu.Show();
            c1.Activate();
            EqualInt(h, "menu.item.activateClick", clickActivated, 1);
            EqualInt(h, "menu.item.activateSelected", clickMenu.SelectedIndex, 1);
            EqualBool(h, "menu.item.activateClosed", clickMenu.IsOpen, false);
            clickMenu.Show();
            c0.SetHovered(true);
            EqualInt(h, "menu.item.setHovered", clickMenu.HoveredIndex, 0);
            c0.SetHovered(false);
            EqualInt(h, "menu.item.setHoveredClear", clickMenu.HoveredIndex, -1);
            c0.SetHighlighted(true);
            EqualInt(h, "menu.item.setHighlighted", clickMenu.HighlightedIndex, 0);
            c0.SetHighlighted(false);
            EqualInt(h, "menu.item.setHighlightedClear", clickMenu.HighlightedIndex, -1);
            c0.SetDisabled(true);
            EqualBool(h, "menu.item.setDisabled", c0.IsDisabled, true);
            c0.SetDisabled(false);
            EqualBool(h, "menu.item.setDisabledOff", c0.IsDisabled, false);

            AetherMenu containerMenu = new AetherMenu(light.WithContainerMode(AetherContainerMode.On));
            containerMenu.AddItem("容器");
            EqualRoleColorAlpha(h, "menu.containerIndependent.fill", containerMenu.MenuFillColor,
                light, AetherColorRole.Surface, 1f);
            EqualBool(h, "menu.containerIndependent.wash", containerMenu.SurfaceWash.WashEnabled, true);
            containerMenu.SetRadiusModeOverride(AetherRadiusMode.Subtle);
            EqualInt(h, "menu.radius.subtle", containerMenu.EffectiveRadiusPx, 6);
            containerMenu.SetRadiusModeOverride(AetherRadiusMode.None);
            EqualInt(h, "menu.radius.none", containerMenu.EffectiveRadiusPx, 0);
            containerMenu.ClearLocalOverrides();
            containerMenu.SetColorOverride(AetherColorRole.Surface, "#ff0000");
            EqualColorAlpha(h, "menu.color.localOverride", containerMenu.MenuFillColor, "#ff0000", 1f);
            containerMenu.ClearLocalOverrides();

            AetherTheme blur = light.WithBackdropBlurAvailable(true);
            AetherMenu blurMenu = new AetherMenu(blur);
            blurMenu.AddItem("模糊");
            Close(h, "menu.blur.fillAlpha", blurMenu.MenuFillColor.a, blur.ResolveSurface().FillOpacity, 0.01);
            EqualBool(h, "menu.blur.fallback", blurMenu.BackdropBlurFallbackActive, true);
            EqualInt(h, "menu.blur.appliedBlur", blurMenu.AppliedBlurRadius, 0);
            EqualString(h, "menu.blur.reason", blurMenu.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            AetherMenu rtMenu = new AetherMenu(blur.WithReducedTransparency(true));
            Close(h, "menu.reducedTransparency.alpha", rtMenu.MenuFillColor.a, 1.0);
            EqualString(h, "menu.reducedTransparency.reason", rtMenu.SurfaceApplication.FallbackReason, "reduced-transparency");
            AetherMenu hcMenu = new AetherMenu(light.WithHighContrast(true));
            AetherMenuItem hcItem = hcMenu.AddItem("高对比");
            hcMenu.Show();
            hcMenu.HighlightFirst();
            hcMenu.SetShowFocusRing(true);
            EqualBool(h, "menu.hc.washOff", hcMenu.SurfaceWash.WashEnabled, false);
            Close(h, "menu.hc.fillAlpha", hcMenu.MenuFillColor.a, 1.0);
            EqualBool(h, "menu.hc.focusHighContrast", hcItem.FocusRing.HighContrast, true);
            Close(h, "menu.hc.focusStroke", hcItem.FocusRing.StrokeWidth, 3.0);

            AetherMenu reducedMenu = new AetherMenu(light.WithReducedMotion(true));
            AetherMenuItem reducedItem = reducedMenu.AddItem("静");
            reducedMenu.Show();
            reducedMenu.HighlightFirst();
            reducedMenu.SetShowFocusRing(true);
            EqualInt(h, "menu.reduced.transition", reducedMenu.EffectiveTransitionMs, 0);
            EqualBool(h, "menu.reduced.focusReduced", reducedItem.FocusRing.ReducedMotion, true);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush);
            AetherMenu themeMenu = new AetherMenu(light);
            AetherMenuItem themeItem = themeMenu.AddItem("主题");
            themeMenu.Show();
            EqualRoleColor(h, "menu.theme.before", themeItem.TextColor, light, AetherColorRole.Text);
            themeMenu.SetTheme(darkBlush);
            EqualRoleColorAlpha(h, "menu.theme.fill", themeMenu.MenuFillColor, darkBlush, AetherColorRole.Surface, 1f);
            EqualRoleColor(h, "menu.theme.itemText", themeItem.TextColor, darkBlush, AetherColorRole.Text);
            themeMenu.Show();

            AetherMenu disabledMenu = new AetherMenu(light);
            disabledMenu.AddItem("一");
            disabledMenu.SetEnabled(false);
            Close(h, "menu.disabled.opacity", disabledMenu.style.opacity.value, 0.55);
            disabledMenu.Show();
            EqualBool(h, "menu.disabled.showIgnored", disabledMenu.IsOpen, false);
            EqualBool(h, "menu.disabled.selectRejected", disabledMenu.Select(0), false);
            EqualBool(h, "menu.disabled.highlightRejected", disabledMenu.MoveHighlight(1), false);
            disabledMenu.SetEnabled(true);
            Close(h, "menu.enabled.opacity", disabledMenu.style.opacity.value, 1.0);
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
