// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI.Tests
{
    /// <summary>
    /// Editor-only verification runner for the data display component assembly
    /// (AetherTable, AetherCodeCard, AetherChart). Invoke from Tuanjie/Unity batchmode:
    /// -executeMethod Aether.UI.Tests.AetherDataTestRunner.Run
    /// </summary>
    public static class AetherDataTestRunner
    {
        public static void Run()
        {
            AetherTestSuite.Run("data component", suite =>
            {
                TestTable(suite);
                TestCodeCard(suite);
                TestChart(suite);
            });
        }

        private static void TestTable(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTheme dark = AetherTheme.Dark();

            AetherTable table = new AetherTable(light);
            s.EqualBool("table.default.containerOff", table.ContainerShellEnabled, false);
            s.EqualBool("table.default.visible", table.ContainerSurfaceVisible, false);
            s.Close("table.default.fillAlpha", table.ContentBackgroundColor.a, 0.0);
            s.EqualBool("table.default.wash", table.SurfaceWash.WashEnabled, false);
            s.EqualInt("table.default.radius", table.EffectiveRadiusPx, 24);
            s.EqualInt("table.default.headerRadius", table.HeaderRadiusPx, 24);
            s.EqualInt("table.default.lastRowRadius", table.LastRowRadiusPx, 24);
            s.EqualInt("table.headerHeight", table.HeaderHeightPx, 40);
            s.EqualInt("table.rowHeight", table.RowHeightPx, 44);
            s.EqualBool("table.default.empty", table.IsEmpty, true);
            s.EqualString("table.default.emptyText", table.EmptyText, "暂无数据");
            s.EqualString("table.emptyLabel.text", table.EmptyLabel.text, "暂无数据");
            s.EqualBool("table.emptyLabel.display", table.EmptyLabel.style.display.value == DisplayStyle.Flex);
            s.EqualString("table.accessibleName", table.AccessibleName, "Data table");
            s.EqualBool("table.focusable", table.focusable, true);
            s.EqualInt("table.tabIndex", table.tabIndex, 0);
            s.EqualBool("table.ring.inside", table.FocusRing.Placement == AetherFocusPlacement.Inside);
            s.EqualBool("table.ring.ignorePicking", table.FocusRing.pickingMode == PickingMode.Ignore);
            s.EqualBool("table.ring.hasMesh", table.FocusRing.HasMeshGenerator);
            s.EqualBool("table.ring.hiddenDefault", table.FocusRing.FocusVisible, false);
            s.EqualBool("table.backdrop.static", table.BackdropBlurSupported, false);
            s.EqualInt("table.appliedBlur", table.AppliedBlurRadius, 0);
            s.EqualBool("table.blurFallback", table.BackdropBlurFallbackActive, true);

            s.EqualInt("table.addColumn0", table.AddColumn("任务", 200, AetherTableAlign.Left), 0);
            s.EqualInt("table.addColumn1", table.AddColumn("时长", 120, AetherTableAlign.Center), 1);
            s.EqualInt("table.addColumn2", table.AddColumn("状态", 100, AetherTableAlign.Right), 2);
            s.EqualInt("table.columnCount", table.ColumnCount, 3);
            s.EqualString("table.columnTitle0", table.ColumnTitle(0), "任务");
            s.EqualInt("table.columnWidth0", table.ColumnWidth(0), 200);
            s.EqualBool("table.columnAlign1", table.ColumnAlign(1) == AetherTableAlign.Center);
            s.EqualString("table.header0.text", table.HeaderCellElement(0).text, "任务");
            s.EqualBool("table.header0.alignLeft", table.HeaderCellElement(0).style.unityTextAlign.value == TextAnchor.MiddleLeft);
            s.EqualBool("table.header1.alignCenter", table.HeaderCellElement(1).style.unityTextAlign.value == TextAnchor.MiddleCenter);
            s.EqualBool("table.header2.alignRight", table.HeaderCellElement(2).style.unityTextAlign.value == TextAnchor.MiddleRight);
            s.EqualBool("table.header.bold", table.HeaderCellElement(0).style.unityFontStyleAndWeight.value == FontStyle.Bold);
            s.EqualRoleColor("table.header.textColor", table.HeaderTextColor, light, AetherColorRole.Muted);
            s.EqualRoleColor("table.cell.textColor", table.CellTextColor, light, AetherColorRole.Text);
            s.Close("table.header.offAlpha", table.HeaderFillColor.a, 0.0);
            s.Close("table.header.style.offAlpha", AetherTestSuite.ColorOf(table.HeaderElement).a, 0.0);
            s.Close("table.header.cornerTop", table.HeaderElement.style.borderTopLeftRadius.value.value, 24.0);
            s.Close("table.header.cornerTopRight", table.HeaderElement.style.borderTopRightRadius.value.value, 24.0);
            s.Close("table.header.width0", table.HeaderCellElement(0).style.width.value.value, 200.0);
            s.Close("table.header.paddingLeft", table.HeaderCellElement(0).style.paddingLeft.value.value, 16.0);

            s.EqualInt("table.addRow0", table.AddRow("晨间冥想", "20 分钟", "完成"), 0);
            s.EqualInt("table.addRow1", table.AddRowWithDisabled(true, "旧选项", "-", "归档"), 1);
            s.EqualInt("table.addRow2", table.AddRow("午间散步", "10 分钟", "待做"), 2);
            s.EqualInt("table.rowCount", table.RowCount, 3);
            s.EqualBool("table.emptyHidden", table.EmptyLabel.style.display.value == DisplayStyle.None);
            s.EqualString("table.cell.0.0", table.CellAt(0, 0), "晨间冥想");
            s.EqualString("table.cell.1.1", table.CellAt(1, 1), "-");
            s.EqualString("table.cell.missing", table.CellAt(0, 9), "");
            s.EqualBool("table.row1.disabled", table.IsRowDisabled(1), true);
            s.EqualBool("table.row0.enabled", table.IsRowDisabled(0), false);
            s.EqualBool("table.rowElement", table.RowElement(0) != null);
            s.EqualBool("table.cellElement", table.CellElement(0, 2) != null);
            s.EqualBool("table.cell.ignorePicking", table.CellElement(0, 0).pickingMode == PickingMode.Ignore);
            s.Close("table.row.style.height", table.RowElement(0).style.height.value.value, 44.0);
            s.Close("table.cell.style.height", table.CellElement(0, 0).style.height.value.value, 44.0);
            s.EqualRoleColor("table.row0.textColor", table.RowCellTextColor(0, 0), light, AetherColorRole.Text);
            s.EqualColorAlpha("table.row1.disabledText", table.RowCellTextColor(1, 0),
                AetherColor.ToHex(light.Color(AetherColorRole.Muted)), 0.7f);
            s.Close("table.row0.offAlpha", table.RowFillColor(0).a, 0.0);
            s.Close("table.row1.zebra.offAlpha", table.RowFillColor(1).a, 0.0);
            s.Close("table.row2.last.bottomRadius", table.RowElement(2).style.borderBottomLeftRadius.value.value, 24.0);
            s.Close("table.row2.last.bottomRightRadius", table.RowElement(2).style.borderBottomRightRadius.value.value, 24.0);
            s.Close("table.row0.mid.bottomRadius", table.RowElement(0).style.borderBottomLeftRadius.value.value, 0.0);
            s.Close("table.row0.selectedBar.hiddenAlpha", table.SelectedBarElement(0).style.display.value == DisplayStyle.None ? 1f : 0f, 1f);

            table.SetHoverRow(0);
            s.EqualInt("table.hover.row0", table.HoverRow, 0);
            s.EqualBool("table.hover.row0.flag", table.IsRowHovered(0), true);
            s.EqualRoleColor("table.hover.fill", table.RowFillColor(0), light, AetherColorRole.Soft);
            table.SetHoverRow(1);
            s.EqualInt("table.hover.disabledIgnored", table.HoverRow, 0);
            table.SetHoverRow(-1);
            s.EqualInt("table.hover.cleared", table.HoverRow, -1);
            s.Close("table.hover.clearedAlpha", table.RowFillColor(0).a, 0.0);

            int selectionEvents = 0;
            int lastSelection = -99;
            int activatedEvents = 0;
            int lastActivated = -99;
            table.SelectionChanged += index =>
            {
                selectionEvents++;
                lastSelection = index;
            };
            table.RowActivated += index =>
            {
                activatedEvents++;
                lastActivated = index;
            };
            table.SelectRow(0);
            s.EqualInt("table.select.0", table.SelectedRow, 0);
            s.EqualInt("table.select.events", selectionEvents, 1);
            s.EqualInt("table.select.last", lastSelection, 0);
            s.EqualBool("table.select.flag", table.IsRowSelected(0), true);
            s.Close("table.select.fillAlpha", table.RowFillColor(0).a, 0.14, 0.02);
            s.EqualColor("table.select.fillHex", table.RowFillColor(0), AetherColor.ToHex(light.Color(AetherColorRole.Primary)));
            s.EqualBool("table.select.barVisible", table.SelectedBarElement(0).style.display.value == DisplayStyle.Flex);
            s.EqualRoleColor("table.select.barColor", table.SelectedAccentColor, light, AetherColorRole.Primary);
            table.SelectRow(0);
            s.EqualInt("table.select.sameNoEvent", selectionEvents, 1);
            table.SelectRow(1);
            s.EqualInt("table.select.disabledIgnored", table.SelectedRow, 0);
            s.EqualInt("table.select.disabledNoEvent", selectionEvents, 1);
            table.SelectRow(99);
            s.EqualInt("table.select.outOfRange", table.SelectedRow, 0);
            table.ClearSelection();
            s.EqualInt("table.select.cleared", table.SelectedRow, -1);
            s.EqualInt("table.select.clearedEvents", selectionEvents, 2);
            s.EqualInt("table.select.clearedLast", lastSelection, -1);

            s.EqualString("table.accessible.selectedDesc", table.AccessibleDescription, "Aether table, 3 rows, 3 columns");
            s.EqualBool("table.key.down1", table.HandleKey(KeyCode.DownArrow), true);
            s.EqualInt("table.key.down1.selected", table.SelectedRow, 0);
            s.EqualBool("table.key.down2", table.HandleKey(KeyCode.DownArrow), true);
            s.EqualInt("table.key.down2.skipsDisabled", table.SelectedRow, 2);
            s.EqualBool("table.key.downWrap", table.HandleKey(KeyCode.DownArrow), true);
            s.EqualInt("table.key.downWrap.selected", table.SelectedRow, 0);
            s.EqualBool("table.key.upWrap", table.HandleKey(KeyCode.UpArrow), true);
            s.EqualInt("table.key.upWrap.selected", table.SelectedRow, 2);
            s.EqualBool("table.key.home", table.HandleKey(KeyCode.Home), true);
            s.EqualInt("table.key.home.selected", table.SelectedRow, 0);
            s.EqualBool("table.key.end", table.HandleKey(KeyCode.End), true);
            s.EqualInt("table.key.end.selected", table.SelectedRow, 2);
            s.EqualString("table.accessible.rowDesc", table.AccessibleDescription, "Aether table, selected row 3 of 3");
            s.EqualBool("table.key.enter", table.HandleKey(KeyCode.Return), true);
            s.EqualInt("table.key.enter.activated", activatedEvents, 1);
            s.EqualInt("table.key.enter.last", lastActivated, 2);
            s.EqualBool("table.key.space", table.HandleKey(KeyCode.Space), true);
            s.EqualInt("table.key.space.activated", activatedEvents, 2);
            s.EqualBool("table.key.unknown", table.HandleKey(KeyCode.Escape), false);

            table.SetShowFocusRing(true);
            s.EqualBool("table.ring.visible", table.FocusRing.FocusVisible, true);
            s.EqualRoleColor("table.ring.accent", table.FocusRing.Accent, light, AetherColorRole.Primary);
            s.EqualInt("table.ring.meshedRadius", table.FocusRing.MeshedRadiusPx, 22);
            s.EqualBool("table.ring.flag", table.IsFocusRingVisible, true);

            table.SetContainerModeOverride(AetherContainerMode.On);
            s.EqualBool("table.containerOn.visible", table.ContainerSurfaceVisible, true);
            s.EqualRoleColorAlpha("table.containerOn.fill", table.ContentBackgroundColor, light, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColorAlpha("table.containerOn.headerFill", table.HeaderFillColor, light, AetherColorRole.Mist, 1.0f);
            s.EqualRoleColorAlpha("table.containerOn.zebra", table.RowFillColor(1), light, AetherColorRole.Surface, 1.0f);
            s.Close("table.containerOn.evenAlpha", table.RowFillColor(0).a, 0.0);
            s.Close("table.containerOn.selectedAlpha", table.RowFillColor(2).a, 0.14, 0.02);
            s.EqualBool("table.containerOn.wash", table.SurfaceWash.WashEnabled, true);
            s.EqualRoleColor("table.containerOn.washTint", table.SurfaceWash.TintColor, light, AetherColorRole.Mist);
            s.EqualRoleColor("table.containerOn.washPair", table.SurfaceWash.PairColor, light, AetherColorRole.Peach);
            table.SetContainerModeOverride(AetherContainerMode.Off);
            s.EqualBool("table.containerOff.visible", table.ContainerSurfaceVisible, false);
            s.Close("table.containerOff.headerAlpha", table.HeaderFillColor.a, 0.0);

            AetherTheme blurTheme = light.WithBackdropBlurAvailable(true);
            AetherTable blurTable = new AetherTable(blurTheme.WithContainerMode(AetherContainerMode.On));
            blurTable.AddColumn("项", 160);
            blurTable.AddRow("一");
            blurTable.AddRow("二");
            s.Close("table.blur.fillAlpha", blurTable.ContentBackgroundColor.a, 0.40);
            s.EqualBool("table.blur.fallback", blurTable.BackdropBlurFallbackActive, true);
            s.EqualInt("table.blur.appliedBlur", blurTable.AppliedBlurRadius, 0);
            s.EqualString("table.blur.reason", blurTable.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            s.Close("table.blur.headOpacity", blurTable.HeaderFillColor.a, blurTable.ResolvedSurface.TableHeadOpacity);
            s.Close("table.blur.zebraOpacity", blurTable.RowFillColor(1).a, blurTable.ResolvedSurface.TableRowOpacity);
            blurTable.SetHoverRow(0);
            s.Close("table.blur.hoverOpacity", blurTable.RowFillColor(0).a, blurTable.ResolvedSurface.TableHoverOpacity);
            s.EqualColor("table.blur.hoverHex", blurTable.RowFillColor(0), AetherColor.ToHex(light.Color(AetherColorRole.Primary)));
            s.EqualBool("table.blur.wash", blurTable.SurfaceWash.WashEnabled, true);

            AetherTable hcTable = new AetherTable(light.WithContainerMode(AetherContainerMode.On).WithHighContrast(true));
            hcTable.AddColumn("项", 160);
            hcTable.AddRow("一");
            s.EqualBool("table.hc.washOff", hcTable.SurfaceWash.WashEnabled, false);
            s.Close("table.hc.fillAlpha", hcTable.ContentBackgroundColor.a, 1.0);
            s.Close("table.hc.headerAlpha", hcTable.HeaderFillColor.a, 1.0);
            s.EqualString("table.hc.reason", hcTable.SurfaceApplication.FallbackReason, "high-contrast");

            AetherTable rtTable = new AetherTable(blurTheme.WithReducedTransparency(true).WithContainerMode(AetherContainerMode.On));
            rtTable.AddColumn("项", 160);
            rtTable.AddRow("一");
            s.Close("table.rt.fillAlpha", rtTable.ContentBackgroundColor.a, 1.0);
            s.EqualString("table.rt.reason", rtTable.SurfaceApplication.FallbackReason, "reduced-transparency");

            AetherTable darkTable = new AetherTable(dark.WithContainerMode(AetherContainerMode.On));
            darkTable.AddColumn("项", 160);
            darkTable.AddRow("一");
            s.EqualRoleColorAlpha("table.dark.fill", darkTable.ContentBackgroundColor, dark, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("table.dark.headerText", darkTable.HeaderTextColor, dark, AetherColorRole.Muted);
            s.EqualRoleColor("table.dark.washTint", darkTable.SurfaceWash.TintColor, dark, AetherColorRole.Mist);

            AetherTable subtleTable = new AetherTable(light.WithRadiusMode(AetherRadiusMode.Subtle));
            subtleTable.AddColumn("项", 160);
            subtleTable.AddRow("一");
            s.EqualInt("table.subtle.radius", subtleTable.EffectiveRadiusPx, 10);
            s.Close("table.subtle.headerCorner", subtleTable.HeaderElement.style.borderTopLeftRadius.value.value, 10.0);
            subtleTable.SetRadiusModeOverride(AetherRadiusMode.None);
            s.EqualInt("table.none.radius", subtleTable.EffectiveRadiusPx, 0);
            s.Close("table.none.headerCorner", subtleTable.HeaderElement.style.borderTopLeftRadius.value.value, 0.0);

            table.SetContainerModeOverride(AetherContainerMode.On);
            table.SetColorOverride(AetherColorRole.Surface, "#112233");
            s.EqualColor("table.colorOverride.fill", table.ContentBackgroundColor, "#112233");
            table.ClearLocalOverrides();
            s.EqualBool("table.clearOverrides.containerOff", table.ContainerShellEnabled, false);
            table.SetOverrides(new AetherOverrides().WithContainerMode(AetherContainerMode.On));
            s.EqualBool("table.overridesOn.visible", table.ContainerSurfaceVisible, true);
            table.SetContainerModeOverride(AetherContainerMode.Off);
            s.EqualBool("table.localOff.beatsOverrides", table.ContainerSurfaceVisible, false);
            table.SetContainerModeOverride(null);
            s.EqualBool("table.restoreOverrides.visible", table.ContainerSurfaceVisible, true);
            table.ClearLocalOverrides();

            table.ClearRows();
            s.EqualInt("table.clear.rows", table.RowCount, 0);
            s.EqualInt("table.clear.selection", table.SelectedRow, -1);
            s.EqualBool("table.clear.emptyVisible", table.EmptyLabel.style.display.value == DisplayStyle.Flex);
            table.EmptyText = "什么都没有";
            s.EqualString("table.empty.custom", table.EmptyLabel.text, "什么都没有");

            table.SetEnabled(false);
            s.Close("table.disabled.opacity", table.style.opacity.value, 0.55);
            s.EqualBool("table.disabled.keyIgnored", table.HandleKey(KeyCode.DownArrow), false);
            s.EqualBool("table.disabled.ringHidden", table.FocusRing.FocusVisible, false);
            table.SetEnabled(true);
            s.Close("table.enabled.opacity", table.style.opacity.value, 1.0);
            table.SetShowFocusRing(true);
            s.EqualBool("table.enabled.ring", table.FocusRing.FocusVisible, true);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush).WithContainerMode(AetherContainerMode.On);
            AetherTable themeTable = new AetherTable(light);
            themeTable.AddColumn("项", 160);
            themeTable.AddRow("值");
            themeTable.SetTheme(darkBlush);
            s.EqualRoleColorAlpha("table.theme.fill", themeTable.ContentBackgroundColor, darkBlush, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("table.theme.headerText", themeTable.HeaderTextColor, darkBlush, AetherColorRole.Muted);
            s.EqualRoleColor("table.theme.cellText", themeTable.CellTextColor, darkBlush, AetherColorRole.Text);
        }

        private static void TestCodeCard(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTheme dark = AetherTheme.Dark();

            AetherCodeCard card = new AetherCodeCard(light);
            s.EqualString("code.default.title", card.Title, "代码");
            s.EqualString("code.default.language", card.Language, "text");
            s.EqualString("code.default.meta", card.Meta, "");
            s.EqualString("code.default.code", card.Code, "");
            s.EqualBool("code.default.lineNumbers", card.LineNumbers, true);
            s.EqualBool("code.default.wrap", card.Wrap, false);
            s.EqualBool("code.default.copied", card.Copied, false);
            s.EqualBool("code.default.containerOff", card.ContainerShellEnabled, false);
            s.EqualBool("code.default.visible", card.ContainerSurfaceVisible, false);
            s.Close("code.default.fillAlpha", card.ContentBackgroundColor.a, 0.0);
            s.EqualInt("code.default.radius", card.EffectiveRadiusPx, 24);
            s.EqualString("code.title.text", card.TitleLabel.text, "代码");
            s.EqualBool("code.title.bold", card.TitleLabel.style.unityFontStyleAndWeight.value == FontStyle.Bold);
            s.EqualString("code.badge.text", card.BadgeElement.Text, "text");
            s.EqualBool("code.meta.hidden", card.MetaLabel.style.display.value == DisplayStyle.None);
            s.EqualString("code.copy.text", card.CopyButton.Text, "复制代码");
            s.EqualInt("code.lineCount.empty", card.LineCount, 0);
            s.EqualInt("code.visualRowCount.empty", card.VisualRowCount, 0);
            s.EqualBool("code.canScrollX", card.CanScrollHorizontally, true);
            s.EqualBool("code.scroll.mode", card.ScrollViewElement.mode == ScrollViewMode.VerticalAndHorizontal);
            s.EqualString("code.accessibleName", card.AccessibleName, "代码");
            ContainsCheck(s, "code.accessibleDesc.language", card.AccessibleDescription, "text");

            card.Code = "line1\n\tline2\n\nline4";
            s.EqualInt("code.lineCount", card.LineCount, 4);
            s.EqualInt("code.visualRowCount", card.VisualRowCount, 4);
            s.EqualString("code.lineNumber.1", card.LineNumberLabel(0).text, "1");
            s.EqualString("code.lineNumber.4", card.LineNumberLabel(3).text, "4");
            s.EqualString("code.code.0", card.CodeLabel(0).text, "line1");
            s.EqualString("code.code.1.tabExpanded", card.CodeLabel(1).text, "    line2");
            s.EqualString("code.code.2.blank", card.CodeLabel(2).text, " ");
            s.EqualString("code.code.3", card.CodeLabel(3).text, "line4");
            s.EqualInt("code.gutterWidth", card.GutterWidthPx, 24);
            s.EqualBool("code.lineNumber.width", card.LineNumberLabel(0).style.width.value.value == 24f);
            s.EqualBool("code.lineNumber.right", card.LineNumberLabel(0).style.unityTextAlign.value == TextAnchor.MiddleRight);
            s.EqualBool("code.gutterDivider.width", card.GutterDividerElement(0).style.width.value.value == 1f);
            s.Close("code.gutterLine.alpha", card.GutterLineColor.a, 0.18f);
            s.EqualColor("code.gutterLine.lightHex", card.GutterLineColor, "#535a78");
            s.Close("code.stripe.alpha", card.StripeColor.a, 0.03f);
            s.EqualColor("code.stripe.lightHex", card.StripeColor, "#4a587c");
            s.Close("code.row0.stripeAlpha", card.LineRowBackgroundColor(0).a, 0.03f, 0.005f);
            s.Close("code.row1.plainAlpha", card.LineRowBackgroundColor(1).a, 0.0);
            s.Close("code.row2.stripeAlpha", card.LineRowBackgroundColor(2).a, 0.03f, 0.005f);
            s.EqualRoleColor("code.textColor", card.CodeTextColor, light, AetherColorRole.Text);
            s.EqualBool("code.code.fontSize", Mathf.Abs(card.CodeLabel(0).style.fontSize.value.value - 14f) < 0.01f);
            s.EqualBool("code.code.noWrap", card.CodeLabel(0).style.whiteSpace.value == WhiteSpace.NoWrap);
            s.Close("code.row.minHeight", card.LineRowElement(0).style.minHeight.value.value, 20.0);
            s.EqualBool("code.lineNumber.color", card.LineNumberLabel(0).style.color.value.a > 0.5f);

            card.Wrap = true;
            s.EqualBool("code.wrap.on", card.Wrap, true);
            s.EqualBool("code.wrap.canScrollX", card.CanScrollHorizontally, false);
            s.EqualBool("code.wrap.scrollMode", card.ScrollViewElement.mode == ScrollViewMode.Vertical);
            s.EqualBool("code.wrap.whiteSpace", card.CodeLabel(0).style.whiteSpace.value == WhiteSpace.Normal);
            s.EqualBool("code.wrap.codeFlexShrink", card.CodeLabel(0).style.flexShrink.value == 1f);
            s.EqualBool("code.wrap.rowAlignSelf", card.LineRowElement(0).style.alignSelf.value == Align.Stretch);
            card.Wrap = false;
            s.EqualBool("code.wrap.off", card.Wrap, false);

            card.LineNumbers = false;
            s.EqualBool("code.lineNumbers.off", card.LineNumbers, false);
            s.EqualBool("code.lineNumbers.removed", card.LineNumberLabel(0) == null);
            s.EqualBool("code.gutter.removed", card.GutterDividerElement(0) == null);
            card.LineNumbers = true;
            s.EqualBool("code.lineNumbers.on", card.LineNumberLabel(0) != null);

            card.Language = "  json  ";
            s.EqualString("code.language.trim", card.Language, "json");
            s.EqualString("code.language.badge", card.BadgeElement.Text, "json");
            card.Language = "";
            s.EqualString("code.language.emptyFallback", card.Language, "text");
            card.Language = "   ";
            s.EqualString("code.language.blankFallback", card.Language, "text");

            card.Title = "";
            s.EqualBool("code.title.emptyHidden", card.TitleLabel.style.display.value == DisplayStyle.None);
            card.Title = "示例代码";
            s.EqualBool("code.title.visibleAfterSet", card.TitleLabel.style.display.value == DisplayStyle.Flex);
            s.EqualString("code.title.updated", card.TitleLabel.text, "示例代码");
            card.Meta = "3 行 · UTF-8";
            s.EqualBool("code.meta.visible", card.MetaLabel.style.display.value == DisplayStyle.Flex);
            s.EqualString("code.meta.text", card.MetaLabel.text, "3 行 · UTF-8");

            int copyActionCount = 0;
            List<bool> copiedEvents = new List<bool>();
            card.CopiedChanged += value => copiedEvents.Add(value);
            card.SetCopyAction(() => copyActionCount++);
            s.EqualBool("code.copy.perform", card.PerformCopy(), true);
            s.EqualBool("code.copy.copied", card.Copied, true);
            s.EqualInt("code.copy.action", copyActionCount, 1);
            s.EqualString("code.copy.copiedText", card.CopyButton.Text, "已复制");
            s.EqualInt("code.copy.events", copiedEvents.Count, 1);
            s.EqualBool("code.copy.eventValue", copiedEvents[0], true);
            ContainsCheck(s, "code.copy.accessible", card.AccessibleDescription, "已复制");
            card.ResetCopied();
            s.EqualBool("code.copy.reset", card.Copied, false);
            s.EqualString("code.copy.resetText", card.CopyButton.Text, "复制代码");
            s.EqualInt("code.copy.eventsAfterReset", copiedEvents.Count, 2);
            s.EqualBool("code.copy.resetEventValue", copiedEvents[1], false);
            card.ResetCopied();
            s.EqualInt("code.copy.resetAgainNoEvent", copiedEvents.Count, 2);
            card.CopyLabel = "Copy";
            card.CopiedLabel = "Copied";
            card.PerformCopy();
            s.EqualString("code.copy.customLabel", card.CopyButton.Text, "Copied");
            card.ResetCopied();
            s.EqualString("code.copy.customReset", card.CopyButton.Text, "Copy");

            card.SetEnabled(false);
            s.Close("code.disabled.opacity", card.style.opacity.value, 0.55);
            s.EqualBool("code.disabled.copyRejected", card.PerformCopy(), false);
            s.EqualBool("code.disabled.buttonDisabled", card.CopyButton.enabledSelf, false);
            card.SetEnabled(true);
            s.EqualBool("code.enabled.buttonEnabled", card.CopyButton.enabledSelf, true);

            card.SetContainerModeOverride(AetherContainerMode.On);
            s.EqualBool("code.containerOn.visible", card.ContainerSurfaceVisible, true);
            s.EqualRoleColorAlpha("code.containerOn.fill", card.ContentBackgroundColor, light, AetherColorRole.Surface, 1.0f);
            s.EqualBool("code.containerOn.wash", card.SurfaceWash.WashEnabled, true);
            card.SetContainerModeOverride(AetherContainerMode.Off);
            s.EqualBool("code.containerOff.visible", card.ContainerSurfaceVisible, false);

            AetherTheme blurTheme = light.WithBackdropBlurAvailable(true);
            AetherCodeCard blurCard = new AetherCodeCard(blurTheme, "模糊", "csharp", "var x = 1;");
            blurCard.SetContainerModeOverride(AetherContainerMode.On);
            s.Close("code.blur.fillAlpha", blurCard.ContentBackgroundColor.a, 0.40);
            s.EqualBool("code.blur.fallback", blurCard.BackdropBlurFallbackActive, true);
            s.EqualInt("code.blur.appliedBlur", blurCard.AppliedBlurRadius, 0);
            s.EqualString("code.blur.reason", blurCard.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            s.EqualBool("code.blur.wash", blurCard.SurfaceWash.WashEnabled, true);

            AetherCodeCard hcCard = new AetherCodeCard(light.WithContainerMode(AetherContainerMode.On).WithHighContrast(true), "高对比", "text", "abc");
            s.EqualBool("code.hc.washOff", hcCard.SurfaceWash.WashEnabled, false);
            s.Close("code.hc.fillAlpha", hcCard.ContentBackgroundColor.a, 1.0);
            s.EqualString("code.hc.reason", hcCard.SurfaceApplication.FallbackReason, "high-contrast");

            AetherCodeCard rtCard = new AetherCodeCard(blurTheme.WithReducedTransparency(true).WithContainerMode(AetherContainerMode.On), "减少透明", "text", "abc");
            s.Close("code.rt.fillAlpha", rtCard.ContentBackgroundColor.a, 1.0);
            s.EqualString("code.rt.reason", rtCard.SurfaceApplication.FallbackReason, "reduced-transparency");

            AetherCodeCard darkCard = new AetherCodeCard(dark.WithContainerMode(AetherContainerMode.On), "深色", "csharp", "a\nb\nc");
            s.EqualRoleColorAlpha("code.dark.fill", darkCard.ContentBackgroundColor, dark, AetherColorRole.Surface, 1.0f);
            s.Close("code.dark.stripeAlpha", darkCard.StripeColor.a, 0.04f);
            s.EqualColor("code.dark.stripeHex", darkCard.StripeColor, "#e6eaff");
            s.EqualColor("code.dark.gutterHex", darkCard.GutterLineColor, "#e0e6ff");
            s.Close("code.dark.gutterAlpha", darkCard.GutterLineColor.a, 0.18f);
            s.EqualRoleColor("code.dark.text", darkCard.CodeTextColor, dark, AetherColorRole.Text);

            AetherCodeCard subtleCard = new AetherCodeCard(light.WithRadiusMode(AetherRadiusMode.Subtle));
            s.EqualInt("code.subtle.radius", subtleCard.EffectiveRadiusPx, 10);
            subtleCard.SetRadiusModeOverride(AetherRadiusMode.None);
            s.EqualInt("code.none.radius", subtleCard.EffectiveRadiusPx, 0);

            card.SetContainerModeOverride(AetherContainerMode.On);
            card.SetColorOverride(AetherColorRole.Text, "#ff0000");
            s.EqualColor("code.colorOverride.text", card.CodeTextColor, "#ff0000");
            s.EqualColor("code.colorOverride.label", card.CodeLabel(0).style.color.value, "#ff0000");
            card.ClearLocalOverrides();
            s.EqualBool("code.clearOverrides.containerOff", card.ContainerShellEnabled, false);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush).WithContainerMode(AetherContainerMode.On);
            AetherCodeCard themeCard = new AetherCodeCard(light, "主题", "text", "hello");
            themeCard.SetTheme(darkBlush);
            s.EqualRoleColorAlpha("code.theme.fill", themeCard.ContentBackgroundColor, darkBlush, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("code.theme.text", themeCard.CodeTextColor, darkBlush, AetherColorRole.Text);
            s.EqualRoleColor("code.theme.badgeText", themeCard.BadgeTextColor, darkBlush, AetherColorRole.Text);
            s.EqualRoleColor("code.theme.copyText", themeCard.CopyButton.TextColor, darkBlush, AetherColorRole.Primary);

            AetherTheme reduced = light.WithReducedMotion(true);
            AetherCodeCard reducedCard = new AetherCodeCard(reduced);
            s.EqualInt("code.reduced.transitionMs", reducedCard.TransitionDurationMs, 0);
        }

        private static void TestChart(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTheme dark = AetherTheme.Dark();

            AetherChart chart = new AetherChart(light);
            s.EqualBool("chart.default.type", chart.ChartType == AetherChartType.Line);
            s.EqualString("chart.default.title", chart.Title, "趋势");
            s.EqualString("chart.default.unit", chart.Unit, "");
            s.EqualInt("chart.default.seriesCount", chart.SeriesCount, 0);
            s.EqualInt("chart.default.labelCount", chart.LabelCount, 0);
            s.EqualInt("chart.default.selectedIndex", chart.SelectedIndex, -1);
            s.EqualInt("chart.default.effectiveSelected", chart.EffectiveSelectedIndex, -1);
            s.EqualInt("chart.default.visibleSeries", chart.VisibleSeriesCount, 0);
            s.EqualBool("chart.default.showGrid", chart.ShowGrid, true);
            s.EqualBool("chart.default.showAxes", chart.ShowAxes, true);
            s.EqualBool("chart.default.toggleVisible", chart.DataToggleVisible, true);
            s.EqualBool("chart.default.dataExpanded", chart.IsDataExpanded, false);
            s.Close("chart.default.toggleProgress", chart.DataToggleProgress, 0.0);
            s.EqualString("chart.default.summary", chart.SummaryText(), "暂无数据");
            s.EqualString("chart.default.dataSummary", chart.DataSummary, "暂无数据");
            s.EqualString("chart.default.accessibleValue", chart.AccessibleValueText, "暂无数据");
            s.EqualBool("chart.default.hasData", chart.HasData, false);
            s.EqualString("chart.summary.label", chart.SummaryLabel.text, "暂无数据");
            s.EqualBool("chart.empty.visible", chart.EmptyLabel.style.display.value == DisplayStyle.Flex);
            s.EqualString("chart.empty.text", chart.EmptyLabel.text, "暂无数据");
            s.EqualString("chart.toggle.text", chart.DataToggleButton.Text, "查看全部数据");
            s.EqualString("chart.accessibleName", chart.AccessibleName, "趋势");
            ContainsCheck(s, "chart.accessibleDesc", chart.AccessibleDescription, "暂无数据");
            s.EqualBool("chart.default.legendHidden", chart.LegendElement.style.display.value == DisplayStyle.None);
            s.EqualBool("chart.default.containerOff", chart.ContainerShellEnabled, false);
            s.EqualBool("chart.default.visible", chart.ContainerSurfaceVisible, false);
            s.Close("chart.default.fillAlpha", chart.ContentBackgroundColor.a, 0.0);
            s.EqualInt("chart.default.radius", chart.EffectiveRadiusPx, 24);
            s.EqualBool("chart.focusable", chart.focusable, true);
            s.EqualInt("chart.tabIndex", chart.tabIndex, 0);
            s.EqualBool("chart.ring.inside", chart.FocusRing.Placement == AetherFocusPlacement.Inside);
            s.EqualBool("chart.ring.hidden", chart.FocusRing.FocusVisible, false);
            s.EqualBool("chart.ring.ignorePicking", chart.FocusRing.pickingMode == PickingMode.Ignore);
            s.EqualBool("chart.ring.hasMesh", chart.FocusRing.HasMeshGenerator);
            s.Close("chart.plot.height", chart.PlotElement.style.height.value.value, 192.0);
            s.EqualBool("chart.plotMesh.empty", chart.BuildPlotMesh(new Rect(0, 0, 300, 192)).IsEmpty);
            s.EqualBool("chart.gridMesh.emptyWithoutData", chart.BuildGridMesh(new Rect(0, 0, 300, 192)).IsEmpty);
            s.EqualString("chart.plotHeight", chart.PlotElement.style.height.value.value == 192f ? "ok" : "bad", "ok");

            chart.SetLabels("一", "二", "三", "四");
            s.EqualInt("chart.labels.count", chart.LabelCount, 4);
            s.EqualString("chart.label.0", chart.LabelAt(0), "一");
            s.EqualString("chart.label.3", chart.LabelAt(3), "四");
            s.EqualBool("chart.labels.hasDataStillFalse", chart.HasData, false);

            s.EqualInt("chart.series.add0", chart.AddSeries("专注", 10, 20, double.NaN, 40), 0);
            s.EqualInt("chart.series.add1", chart.AddSeries("中断", 1, 2, 3, 4), 1);
            s.EqualInt("chart.series.add2", chart.AddSeries("其他", 5, 6, 7, 8), 2);
            s.EqualInt("chart.series.add3", chart.AddSeries("第四", 9, 10, 11, 12), 3);
            s.EqualInt("chart.series.add4.maxSeries", chart.AddSeries("第五", 1, 2, 3, 4), -1);
            s.EqualInt("chart.series.duplicate", chart.AddSeries("专注", 1, 2, 3, 4), -1);
            s.EqualInt("chart.series.emptyName", chart.AddSeries("", 1, 2, 3, 4), -1);
            s.EqualInt("chart.series.count", chart.SeriesCount, 4);
            s.EqualString("chart.series.name0", chart.SeriesName(0), "专注");
            s.EqualInt("chart.series.values0", chart.SeriesValues(0).Count, 4);
            s.EqualBool("chart.series.missing", double.IsNaN(chart.ValueAt(0, 2)));
            s.EqualBool("chart.series.isMissing", AetherChart.IsMissing(double.PositiveInfinity) && AetherChart.IsMissing(double.NaN));
            s.EqualBool("chart.series.notMissing", AetherChart.IsMissing(3.5) == false);
            s.EqualInt("chart.visibleSeries", chart.VisibleSeriesCount, 4);
            s.EqualBool("chart.hasData", chart.HasData, true);
            s.EqualBool("chart.empty.hidden", chart.EmptyLabel.style.display.value == DisplayStyle.None);
            s.EqualBool("chart.legend.visible", chart.LegendElement.style.display.value == DisplayStyle.Flex);
            s.EqualBool("chart.legend.item0", chart.LegendItemAt(0) != null);
            s.EqualString("chart.legend.name0", chart.LegendItemAt(0).LabelElement.text, "专注");
            s.EqualString("chart.legend.accessible", chart.LegendItemAt(0).AccessibleName, "专注");
            s.EqualBool("chart.legend.focusable", chart.LegendItemAt(0).focusable, true);
            s.EqualBool("chart.seriesColor.0", chart.SeriesColor(0) == light.Color(AetherColorRole.DataBlue));
            s.EqualBool("chart.seriesColor.1", chart.SeriesColor(1) == light.Color(AetherColorRole.DataRose));
            s.EqualBool("chart.seriesColor.2", chart.SeriesColor(2) == light.Color(AetherColorRole.DataTeal));
            s.EqualBool("chart.seriesColor.3", chart.SeriesColor(3) == light.Color(AetherColorRole.DataSlate));
            s.EqualBool("chart.seriesRole.0", AetherChart.SeriesColorRole(0) == AetherColorRole.DataBlue);
            s.EqualBool("chart.seriesRole.3", AetherChart.SeriesColorRole(3) == AetherColorRole.DataSlate);
            s.EqualBool("chart.dash.0.null", AetherChart.DashPattern(0) == null);
            s.EqualInt("chart.dash.1.len", AetherChart.DashPattern(1).Length, 2);
            s.EqualInt("chart.dash.1.a", AetherChart.DashPattern(1)[0], 9);
            s.EqualInt("chart.dash.1.b", AetherChart.DashPattern(1)[1], 5);
            s.EqualInt("chart.dash.2.a", AetherChart.DashPattern(2)[0], 2);
            s.EqualInt("chart.dash.2.b", AetherChart.DashPattern(2)[1], 5);
            s.EqualInt("chart.dash.3.len", AetherChart.DashPattern(3).Length, 4);
            s.EqualInt("chart.dash.3.a", AetherChart.DashPattern(3)[0], 10);

            s.EqualString("chart.summary.defaultSelected", chart.SummaryText(), "四 · 专注: 40 · 中断: 4 · 其他: 8 · 第四: 12");
            s.EqualString("chart.summary.labelText", chart.SummaryLabel.text, "四 · 专注: 40 · 中断: 4 · 其他: 8 · 第四: 12");
            s.EqualBool("chart.readout.count", chart.ReadoutValues().Count == 5);
            s.EqualString("chart.readout.label", chart.ReadoutValues()[0], "四");
            s.EqualString("chart.time.first", chart.TimeFirstLabel.text, "一");
            s.EqualString("chart.time.last", chart.TimeLastLabel.text, "四");
            s.EqualString("chart.axis.max", chart.AxisMaxLabel.text, "40");
            s.EqualString("chart.axis.min", chart.AxisMinLabel.text, "1");
            s.EqualString("chart.axis.mid", chart.AxisMidLabel.text, "20.5");

            double rangeMin;
            double rangeMax;
            s.EqualBool("chart.range.has", chart.TryComputeRange(out rangeMin, out rangeMax), true);
            s.Close("chart.range.min", rangeMin, 1.0);
            s.Close("chart.range.max", rangeMax, 40.0);

            chart.SetSelectedIndex(2);
            s.EqualInt("chart.selected.2", chart.SelectedIndex, 2);
            s.EqualInt("chart.selected.effective2", chart.EffectiveSelectedIndex, 2);
            s.EqualString("chart.summary.missing", chart.SummaryText(), "三 · 专注: 缺测 · 中断: 3 · 其他: 7 · 第四: 11");
            s.EqualBool("chart.summary.labelUpdated", chart.SummaryLabel.text.Contains("缺测"));
            s.EqualBool("chart.move.left", chart.MoveSelection(-1));
            s.EqualInt("chart.move.left.index", chart.SelectedIndex, 1);
            s.EqualBool("chart.move.right", chart.MoveSelection(1));
            s.EqualInt("chart.move.right.index", chart.SelectedIndex, 2);
            s.EqualBool("chart.move.clamp", chart.MoveSelection(10));
            s.EqualInt("chart.move.clamp.index", chart.SelectedIndex, 3);
            chart.SetSelectedIndex(0);
            s.EqualString("chart.summary.zero", chart.SummaryText(), "一 · 专注: 10 · 中断: 1 · 其他: 5 · 第四: 9");

            Rect rect = new Rect(0f, 0f, 300f, 100f);
            List<List<Vector2>> segments0 = chart.BuildSeriesSegments(0, rect);
            s.EqualInt("chart.segments0.count", segments0.Count, 2);
            s.EqualInt("chart.segments0.firstLen", segments0[0].Count, 2);
            s.EqualInt("chart.segments0.secondLen", segments0[1].Count, 1);
            s.EqualBool("chart.segments0.x0", Mathf.Abs(segments0[0][0].x) < 0.01f);
            s.EqualBool("chart.segments0.x1", Mathf.Abs(segments0[0][1].x - 100f) < 0.01f);
            s.EqualBool("chart.segments0.x3", Mathf.Abs(segments0[1][0].x - 300f) < 0.01f);
            s.Check("chart.segments0.y0Lower", segments0[0][0].y > segments0[0][1].y);
            List<List<Vector2>> segments1 = chart.BuildSeriesSegments(1, rect);
            s.EqualInt("chart.segments1.count", segments1.Count, 1);
            s.EqualInt("chart.segments1.points", segments1[0].Count, 4);
            s.EqualInt("chart.segments.invalid", chart.BuildSeriesSegments(9, rect).Count, 0);

            AetherMeshData gridMesh = chart.BuildGridMesh(rect);
            AetherMeshData lineMesh = chart.BuildSeriesMesh(rect);
            AetherMeshData plotMesh = chart.BuildPlotMesh(rect);
            s.Check("chart.grid.nonEmpty", !gridMesh.IsEmpty);
            s.Check("chart.line.nonEmpty", !lineMesh.IsEmpty);
            s.Check("chart.plot.nonEmpty", !plotMesh.IsEmpty);
            s.EqualInt("chart.plot.vertCount", plotMesh.VertexCount, gridMesh.VertexCount + lineMesh.VertexCount);
            s.EqualInt("chart.plot.indexCount", plotMesh.IndexCount, gridMesh.IndexCount + lineMesh.IndexCount);
            s.Check("chart.line.dashPatternProducesMore", !lineMesh.IsEmpty && lineMesh.VertexCount >= 4);

            chart.ChartType = AetherChartType.Area;
            AetherMeshData areaMesh = chart.BuildSeriesMesh(rect);
            s.Check("chart.area.nonEmpty", !areaMesh.IsEmpty);
            s.Check("chart.area.vertices", areaMesh.VertexCount > 0);

            chart.ChartType = AetherChartType.Bar;
            s.EqualBool("chart.bar.grid", chart.ShowGrid, true);
            s.EqualBool("chart.bar.axes", chart.ShowAxes, true);
            s.EqualBool("chart.bar.range.has", chart.TryComputeRange(out rangeMin, out rangeMax), true);
            s.Close("chart.bar.range.min", rangeMin, 0.0);
            s.Close("chart.bar.range.max", rangeMax, 40.0);
            List<AetherChartBarSlot> slots = chart.BuildBarSlots(rect);
            s.EqualInt("chart.bar.slots", slots.Count, 15);
            bool hasMissingSlot = false;
            bool allInBounds = true;
            for (int i = 0; i < slots.Count; i++)
            {
                AetherChartBarSlot slot = slots[i];
                if (slot.SeriesIndex == 0 && slot.LabelIndex == 2)
                {
                    hasMissingSlot = true;
                }
                if (slot.Rect.x < -0.01f || slot.Rect.x + slot.Rect.width > 300.01f
                    || slot.Rect.y < -0.01f || slot.Rect.y + slot.Rect.height > 100.01f
                    || slot.Rect.height <= 0f)
                {
                    allInBounds = false;
                }
            }
            s.EqualBool("chart.bar.missingSkipped", hasMissingSlot, false);
            s.EqualBool("chart.bar.inBounds", allInBounds, true);
            AetherMeshData barMesh = chart.BuildSeriesMesh(rect);
            s.Check("chart.bar.nonEmpty", !barMesh.IsEmpty);
            s.EqualInt("chart.bar.vertices", barMesh.VertexCount, 15 * 4);

            chart.ChartType = AetherChartType.Sparkline;
            s.EqualBool("chart.spark.showGrid", chart.ShowGrid, false);
            s.EqualBool("chart.spark.showAxes", chart.ShowAxes, false);
            s.Close("chart.spark.height", chart.PlotElement.style.height.value.value, 64.0);
            s.EqualBool("chart.spark.axisHidden", chart.AxisElement.style.display.value == DisplayStyle.None);
            s.EqualBool("chart.spark.timeHidden", chart.TimeAxisElement.style.display.value == DisplayStyle.None);
            s.Check("chart.spark.gridEmpty", chart.BuildGridMesh(rect).IsEmpty);
            s.Check("chart.spark.seriesNonEmpty", !chart.BuildSeriesMesh(rect).IsEmpty);
            chart.ChartType = AetherChartType.Line;
            s.Close("chart.line.heightBack", chart.PlotElement.style.height.value.value, 192.0);

            int visibilityEvents = 0;
            int visibilityIndex = -1;
            bool visibilityHidden = false;
            chart.SeriesVisibilityChanged += (index, hidden) =>
            {
                visibilityEvents++;
                visibilityIndex = index;
                visibilityHidden = hidden;
            };
            s.EqualBool("chart.hide.1", chart.SetSeriesHidden(1, true), true);
            s.EqualBool("chart.hide.1.flag", chart.IsSeriesHidden(1), true);
            s.EqualInt("chart.hide.visibleCount", chart.VisibleSeriesCount, 3);
            s.EqualInt("chart.hide.events", visibilityEvents, 1);
            s.EqualInt("chart.hide.eventIndex", visibilityIndex, 1);
            s.EqualBool("chart.hide.eventHidden", visibilityHidden, true);
            s.EqualBool("chart.legend.hiddenState", chart.LegendItemAt(1).IsHidden, true);
            s.Close("chart.legend.hiddenOpacity", chart.LegendItemAt(1).style.opacity.value, 0.45);
            ContainsCheck(s, "chart.legend.hiddenDesc", chart.LegendItemAt(1).AccessibleDescription, "Hidden");
            s.EqualBool("chart.hide.summaryOmitted", chart.SummaryText().Contains("中断") == false);
            s.EqualBool("chart.hide.sameState", chart.SetSeriesHidden(1, true), true);
            s.EqualInt("chart.hide.sameNoEvent", visibilityEvents, 1);
            s.EqualBool("chart.hide.2", chart.SetSeriesHidden(2, true));
            s.EqualBool("chart.hide.3", chart.SetSeriesHidden(3, true));
            s.EqualInt("chart.hide.oneLeft", chart.VisibleSeriesCount, 1);
            s.EqualBool("chart.hide.lastRejected", chart.SetSeriesHidden(0, true), false);
            s.EqualBool("chart.hide.lastVisible", chart.IsSeriesHidden(0) == false);
            s.EqualBool("chart.toggle.lastRejected", chart.ToggleSeries(0), false);
            s.EqualBool("chart.unhide.1", chart.SetSeriesHidden(1, false));
            s.EqualInt("chart.unhide.visible", chart.VisibleSeriesCount, 2);
            s.EqualBool("chart.toggle.2", chart.ToggleSeries(2), true);
            s.EqualBool("chart.toggle.2.unhidden", chart.IsSeriesHidden(2) == false);
            s.EqualBool("chart.toggle.2.back", chart.ToggleSeries(2), true);
            s.EqualBool("chart.toggle.2.visibleAfterBack", chart.IsSeriesHidden(2) == true);
            s.EqualBool("chart.unhide.2.beforeRange", chart.SetSeriesHidden(2, false));
            s.EqualBool("chart.unhide.3.beforeRange", chart.SetSeriesHidden(3, false));
            s.EqualInt("chart.unhide.all", chart.VisibleSeriesCount, 4);
            s.EqualBool("chart.range.hide0", chart.SetSeriesHidden(0, true));
            s.EqualBool("chart.range.visible123.has", chart.TryComputeRange(out rangeMin, out rangeMax), true);
            s.Close("chart.range.visible123.min", rangeMin, 1.0);
            s.Close("chart.range.visible123.max", rangeMax, 12.0);
            s.EqualBool("chart.range.unhide0", chart.SetSeriesHidden(0, false));
            s.EqualBool("chart.hide.1.again", chart.SetSeriesHidden(1, true));
            s.EqualBool("chart.hide.2.again", chart.SetSeriesHidden(2, true));
            s.EqualBool("chart.hide.3.again", chart.SetSeriesHidden(3, true));
            s.EqualInt("chart.hide.oneLeft", chart.VisibleSeriesCount, 1);
            s.EqualBool("chart.hide.lastRejected2", chart.SetSeriesHidden(0, true), false);
            s.EqualBool("chart.unhide.1.again", chart.SetSeriesHidden(1, false));
            s.EqualBool("chart.unhide.2.again", chart.SetSeriesHidden(2, false));
            s.EqualBool("chart.unhide.3.again", chart.SetSeriesHidden(3, false));
            s.EqualInt("chart.unhide.all2", chart.VisibleSeriesCount, 4);

            List<string> header = chart.DataTableHeader();
            s.EqualInt("chart.table.headerCount", header.Count, 5);
            s.EqualString("chart.table.header0", header[0], "标签");
            s.EqualString("chart.table.header1", header[1], "专注");
            List<string[]> rows = chart.DataTableRows();
            s.EqualInt("chart.table.rowCount", rows.Count, 4);
            s.EqualString("chart.table.row0.label", rows[0][0], "一");
            s.EqualString("chart.table.row0.series0", rows[0][1], "10");
            s.EqualString("chart.table.row2.missing", rows[2][1], "缺测");
            s.EqualString("chart.table.row1.series1", rows[1][2], "2");
            s.EqualString("chart.table.headerLabel.text", chart.DataTableHeaderLabel(0).text, "标签");
            s.EqualString("chart.table.cell.missing", chart.DataTableCellElement(2, 1).text, "缺测");
            s.EqualBool("chart.table.displayOff", chart.DataTableElement.style.display.value == DisplayStyle.None);
            int dataEvents = 0;
            bool dataExpanded = false;
            chart.DataExpandedChanged += expanded =>
            {
                dataEvents++;
                dataExpanded = expanded;
            };
            chart.SetDataExpanded(true);
            s.EqualBool("chart.data.expanded", chart.IsDataExpanded, true);
            s.EqualBool("chart.data.displayOn", chart.DataTableElement.style.display.value == DisplayStyle.Flex);
            s.EqualString("chart.data.toggleText", chart.DataToggleButton.Text, "收起数据");
            s.EqualInt("chart.data.events", dataEvents, 1);
            s.EqualBool("chart.data.eventValue", dataExpanded, true);
            s.Close("chart.data.progress", chart.DataToggleProgress, 1.0);
            chart.ToggleData();
            s.EqualBool("chart.data.collapsed", chart.IsDataExpanded, false);
            s.EqualBool("chart.data.displayCollapsed", chart.DataTableElement.style.display.value == DisplayStyle.None);
            s.EqualString("chart.data.toggleTextBack", chart.DataToggleButton.Text, "查看全部数据");
            s.EqualInt("chart.data.events2", dataEvents, 2);
            chart.SetDataExpanded(true);
            chart.SetDataToggleProgress(0.5);
            s.Close("chart.data.hostProgress", chart.DataToggleProgress, 0.5);
            s.Close("chart.data.hostOpacity", chart.DataTableElement.style.opacity.value, 0.5);
            chart.SetDataToggleProgress(2.0);
            s.Close("chart.data.hostProgressClamp", chart.DataToggleProgress, 1.0);
            chart.SetDataExpanded(false);

            chart.Unit = "%";
            s.EqualString("chart.unit.label", chart.UnitLabel.text, "%");
            s.EqualBool("chart.unit.visible", chart.UnitLabel.style.display.value == DisplayStyle.Flex);
            s.EqualString("chart.unit.tableCell", chart.DataTableRows()[0][1], "10%");
            s.EqualString("chart.unit.missingNoUnit", chart.DataTableRows()[2][1], "缺测");

            chart.SetSelectedIndex(0);
            s.EqualBool("chart.key.right", chart.HandleKey(KeyCode.RightArrow));
            s.EqualInt("chart.key.right.index", chart.SelectedIndex, 1);
            s.EqualBool("chart.key.left", chart.HandleKey(KeyCode.LeftArrow));
            s.EqualInt("chart.key.left.index", chart.SelectedIndex, 0);
            s.EqualBool("chart.key.end", chart.HandleKey(KeyCode.End));
            s.EqualInt("chart.key.end.index", chart.SelectedIndex, 3);
            s.EqualBool("chart.key.home", chart.HandleKey(KeyCode.Home));
            s.EqualInt("chart.key.home.index", chart.SelectedIndex, 0);
            s.EqualBool("chart.key.enter", chart.HandleKey(KeyCode.Return));
            s.EqualBool("chart.key.enter.expanded", chart.IsDataExpanded, true);
            s.EqualBool("chart.key.space", chart.HandleKey(KeyCode.Space));
            s.EqualBool("chart.key.space.collapsed", chart.IsDataExpanded, false);
            s.EqualBool("chart.key.unknown", chart.HandleKey(KeyCode.Escape), false);
            chart.SetSelectedIndex(-10);
            s.EqualInt("chart.selected.clampLow", chart.SelectedIndex, 0);

            chart.SetShowFocusRing(true);
            s.EqualBool("chart.ring.visible", chart.FocusRing.FocusVisible, true);
            s.EqualRoleColor("chart.ring.accent", chart.FocusRing.Accent, light, AetherColorRole.Primary);
            s.EqualInt("chart.ring.meshedRadius", chart.FocusRing.MeshedRadiusPx, 22);

            chart.SetRefreshProgress(0.5);
            s.Close("chart.refresh.0.5", chart.RefreshProgress, 0.5);
            s.Close("chart.seriesOpacity.0.5", chart.SeriesOpacity, 0.875);
            chart.SetRefreshProgress(0);
            s.Close("chart.seriesOpacity.0", chart.SeriesOpacity, 0.75);
            s.EqualBool("chart.refresh.notAnimatingUnattached", chart.IsAnimating, false);
            chart.AnimateRefresh();
            s.Close("chart.refresh.animateUnattached", chart.RefreshProgress, 1.0);
            s.EqualBool("chart.refresh.animateNotAnimating", chart.IsAnimating, false);
            s.Close("chart.seriesOpacity.1", chart.SeriesOpacity, 1.0);

            chart.SetSeriesValues(0, 2, 4, 6, 8);
            s.Close("chart.setValues.0", chart.ValueAt(0, 0), 2.0);
            s.Close("chart.setValues.3", chart.ValueAt(0, 3), 8.0);
            s.EqualBool("chart.setValues.invalid", chart.SetSeriesValues(9, 1, 2), false);
            s.EqualString("chart.setValues.range", chart.AxisMaxLabel.text, "12");

            chart.SetLabels("甲");
            s.EqualInt("chart.shrink.labels", chart.LabelCount, 1);
            s.EqualInt("chart.shrink.effective", chart.EffectiveSelectedIndex, 0);
            s.EqualInt("chart.shrink.tableRows", chart.DataTableRows().Count, 1);
            chart.SetLabels("一", "二", "三", "四");

            chart.SetContainerModeOverride(AetherContainerMode.On);
            s.EqualBool("chart.containerOn.visible", chart.ContainerSurfaceVisible, true);
            s.EqualRoleColorAlpha("chart.containerOn.fill", chart.ContentBackgroundColor, light, AetherColorRole.Surface, 1.0f);
            s.EqualBool("chart.containerOn.wash", chart.SurfaceWash.WashEnabled, true);
            chart.SetColorOverride(AetherColorRole.Primary, "#ff0000");
            s.EqualColor("chart.colorOverride.focus", chart.FocusAccent, "#ff0000");
            chart.SetColorOverride(AetherColorRole.DataBlue, "#00ff00");
            s.EqualColor("chart.colorOverride.series", chart.SeriesColor(0), "#00ff00");
            chart.ClearLocalOverrides();
            s.EqualBool("chart.clearOverrides.off", chart.ContainerShellEnabled, false);

            AetherTheme blurTheme = light.WithBackdropBlurAvailable(true);
            AetherChart blurChart = new AetherChart(blurTheme.WithContainerMode(AetherContainerMode.On));
            blurChart.SetLabels("一", "二");
            blurChart.AddSeries("甲", 1, 2);
            s.Close("chart.blur.fillAlpha", blurChart.ContentBackgroundColor.a, 0.40);
            s.EqualBool("chart.blur.fallback", blurChart.BackdropBlurFallbackActive, true);
            s.EqualInt("chart.blur.appliedBlur", blurChart.AppliedBlurRadius, 0);
            s.EqualString("chart.blur.reason", blurChart.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            s.EqualBool("chart.blur.wash", blurChart.SurfaceWash.WashEnabled, true);

            AetherChart hcChart = new AetherChart(light.WithContainerMode(AetherContainerMode.On).WithHighContrast(true));
            hcChart.SetLabels("一");
            hcChart.AddSeries("甲", 1);
            s.EqualBool("chart.hc.washOff", hcChart.SurfaceWash.WashEnabled, false);
            s.Close("chart.hc.fillAlpha", hcChart.ContentBackgroundColor.a, 1.0);
            s.EqualString("chart.hc.reason", hcChart.SurfaceApplication.FallbackReason, "high-contrast");

            AetherChart rtChart = new AetherChart(blurTheme.WithReducedTransparency(true).WithContainerMode(AetherContainerMode.On));
            s.Close("chart.rt.fillAlpha", rtChart.ContentBackgroundColor.a, 1.0);
            s.EqualString("chart.rt.reason", rtChart.SurfaceApplication.FallbackReason, "reduced-transparency");

            AetherChart darkChart = new AetherChart(dark.WithContainerMode(AetherContainerMode.On));
            darkChart.SetLabels("一", "二");
            darkChart.AddSeries("甲", 1, 2);
            s.EqualRoleColorAlpha("chart.dark.fill", darkChart.ContentBackgroundColor, dark, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("chart.dark.titleColor", darkChart.TitleColor, dark, AetherColorRole.Text);
            s.EqualRoleColor("chart.dark.muted", darkChart.MutedColor, dark, AetherColorRole.Muted);
            s.EqualBool("chart.dark.seriesColor", darkChart.SeriesColor(0) == dark.Color(AetherColorRole.DataBlue));
            s.EqualRoleColor("chart.dark.washTint", darkChart.SurfaceWash.TintColor, dark, AetherColorRole.Mist);

            AetherChart subtleChart = new AetherChart(light.WithRadiusMode(AetherRadiusMode.Subtle));
            s.EqualInt("chart.subtle.radius", subtleChart.EffectiveRadiusPx, 10);
            subtleChart.SetRadiusModeOverride(AetherRadiusMode.None);
            s.EqualInt("chart.none.radius", subtleChart.EffectiveRadiusPx, 0);

            AetherChart reducedChart = new AetherChart(light.WithReducedMotion(true).WithContainerMode(AetherContainerMode.On));
            reducedChart.SetLabels("一", "二");
            reducedChart.AddSeries("甲", 1, 2);
            s.EqualInt("chart.reduced.transitionMs", reducedChart.EffectiveTransitionMs, 0);
            reducedChart.SetRefreshProgress(0);
            reducedChart.AnimateRefresh();
            s.Close("chart.reduced.progress", reducedChart.RefreshProgress, 1.0);
            s.EqualBool("chart.reduced.notAnimating", reducedChart.IsAnimating, false);
            s.Close("chart.reduced.seriesOpacity", reducedChart.SeriesOpacity, 1.0);

            chart.SetEnabled(false);
            s.Close("chart.disabled.opacity", chart.style.opacity.value, 0.55);
            s.EqualBool("chart.disabled.keyIgnored", chart.HandleKey(KeyCode.RightArrow), false);
            s.EqualBool("chart.disabled.ringHidden", chart.FocusRing.FocusVisible, false);
            s.EqualBool("chart.disabled.toggleDisabled", chart.DataToggleButton.enabledSelf, false);
            chart.SetEnabled(true);
            chart.SetShowFocusRing(true);
            s.EqualBool("chart.enabled.ring", chart.FocusRing.FocusVisible, true);
            s.EqualBool("chart.enabled.toggle", chart.DataToggleButton.enabledSelf, true);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush).WithContainerMode(AetherContainerMode.On);
            AetherChart themeChart = new AetherChart(light);
            themeChart.SetLabels("一", "二");
            themeChart.AddSeries("甲", 1, 2);
            themeChart.SetTheme(darkBlush);
            s.EqualRoleColorAlpha("chart.theme.fill", themeChart.ContentBackgroundColor, darkBlush, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("chart.theme.title", themeChart.TitleColor, darkBlush, AetherColorRole.Text);
            s.EqualBool("chart.theme.series", themeChart.SeriesColor(0) == darkBlush.Color(AetherColorRole.DataBlue));
            s.EqualRoleColor("chart.theme.toggleText", themeChart.DataToggleButton.TextColor, darkBlush, AetherColorRole.Primary);

            s.EqualString("chart.type.key.line", AetherChartTypes.Key(AetherChartType.Line), "line");
            s.EqualString("chart.type.key.area", AetherChartTypes.Key(AetherChartType.Area), "area");
            s.EqualString("chart.type.key.bar", AetherChartTypes.Key(AetherChartType.Bar), "bar");
            s.EqualString("chart.type.key.spark", AetherChartTypes.Key(AetherChartType.Sparkline), "sparkline");
            s.EqualBool("chart.type.fromKey.area", AetherChartTypes.FromKey("area") == AetherChartType.Area);
            s.EqualBool("chart.type.fromKey.bar", AetherChartTypes.FromKey("BAR") == AetherChartType.Bar);
            s.EqualBool("chart.type.fromKey.spark", AetherChartTypes.FromKey("sparkline") == AetherChartType.Sparkline);
            s.EqualBool("chart.type.fromKey.unknown", AetherChartTypes.FromKey("pie") == AetherChartType.Line);
            s.EqualString("chart.type.ext", AetherChartType.Bar.Key(), "bar");
        }

        private static void ContainsCheck(AetherTestSuite suite, string name, string actual, string expectedPart)
        {
            suite.Check(name, !string.IsNullOrEmpty(actual) && actual.Contains(expectedPart),
                "expected containing '" + expectedPart + "', got '" + (actual ?? "(null)") + "'");
        }
    }
}
