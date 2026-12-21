// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI.Tests
{
    /// <summary>
    /// Editor-only verification runner for the path list editor assembly
    /// (AetherPathListEditor). Invoke from Tuanjie/Unity batchmode:
    /// -executeMethod Aether.UI.Tests.AetherPathTestRunner.Run
    /// </summary>
    public static class AetherPathTestRunner
    {
        public static void Run()
        {
            AetherTestSuite.Run("path component", suite =>
            {
                TestDefaultsAndLabels(suite);
                TestAddEditCancel(suite);
                TestRemoveAndTransitions(suite);
                TestThemeSurfaceAndDisabled(suite);
            });
        }

        private static void TestDefaultsAndLabels(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherPathListEditor editor = new AetherPathListEditor(light);
            s.EqualString("path.default.label", editor.Label, "路径");
            s.EqualString("path.default.placeholder", editor.Placeholder, "输入目录或文件路径");
            s.EqualString("path.default.editPlaceholder", editor.EditPlaceholder, "编辑路径");
            s.EqualString("path.default.addLabel", editor.AddLabel, "添加");
            s.EqualString("path.default.listLabel", editor.ListLabel, "路径列表");
            s.EqualString("path.default.editLabel", editor.EditLabel, "编辑");
            s.EqualString("path.default.removeLabel", editor.RemoveLabel, "移除");
            s.EqualString("path.default.saveLabel", editor.SaveLabel, "保存");
            s.EqualString("path.default.cancelLabel", editor.CancelLabel, "取消");
            s.EqualString("path.default.emptyTitle", editor.EmptyTitle, "还没有路径");
            s.EqualString("path.default.emptyDescription", editor.EmptyDescription, "输入目录或文件路径后点击「添加」。");
            s.EqualString("path.default.emptyError", editor.EmptyError, "请输入路径。");
            s.EqualInt("path.default.itemCount", editor.ItemCount, 0);
            s.EqualInt("path.default.items", editor.Items.Count, 0);
            s.EqualString("path.default.countText", editor.CountText, "0 项");
            s.EqualString("path.default.input", editor.Input, "");
            s.EqualString("path.default.status", editor.StatusMessage, "");
            s.EqualBool("path.default.emptyVisible", editor.IsEmptyStateVisible, true);
            s.EqualBool("path.default.emptyDisplay", editor.EmptyElement.style.display.value == DisplayStyle.Flex);
            s.EqualString("path.default.emptyTitleText", editor.EmptyTitleElement.text, "还没有路径");
            s.EqualString("path.default.emptyDescText", editor.EmptyDescriptionElement.text, "输入目录或文件路径后点击「添加」。");
            s.EqualBool("path.default.errorHidden", editor.IsErrorVisible, false);
            s.EqualBool("path.default.errorDisplay", editor.ErrorElement.style.display.value == DisplayStyle.None);
            s.EqualBool("path.default.editing", editor.IsEditing, false);
            s.EqualInt("path.default.editingIndex", editor.EditingIndex, -1);
            s.EqualBool("path.default.removing", editor.IsRemoving, false);
            s.EqualInt("path.default.leavingRows", editor.LeavingRowCount, 0);
            s.EqualBool("path.default.hasLeaving", editor.HasLeavingRows, false);
            s.EqualInt("path.default.renderedRows", editor.RenderedRowCount, 0);
            EqualDouble(s, "path.default.enterProgress", editor.EnterProgress, 1.0);
            EqualDouble(s, "path.default.editProgress", editor.EditProgress, 1.0);
            EqualDouble(s, "path.default.removeProgress", editor.RemoveProgress, 1.0);
            EqualDouble(s, "path.default.errorProgress", editor.ErrorProgress, 1.0);
            s.EqualBool("path.default.notAnimating", editor.IsAnimating, false);
            s.EqualBool("path.default.containerOff", editor.ContainerShellEnabled, false);
            s.EqualBool("path.default.visibleOff", editor.ContainerSurfaceVisible, false);
            s.Close("path.default.fillAlpha", editor.ContentBackgroundColor.a, 0.0);
            s.EqualInt("path.default.radius", editor.EffectiveRadiusPx, 24);
            s.EqualInt("path.default.rowRadius", editor.RowRadiusPx, 12);
            s.EqualInt("path.default.indexRadius", editor.IndexRadiusPx, 8);
            s.EqualInt("path.default.countRadius", editor.CountRadiusPx, 8);
            s.EqualInt("path.default.contentPadding", editor.CardPadding, 24);
            s.Close("path.default.paddingStyle", editor.style.paddingLeft.value.value, 24.0);
            s.EqualString("path.default.headerLabel", editor.HeaderLabelElement.text, "路径");
            s.EqualString("path.default.countLabel", editor.CountLabelElement.text, "0 项");
            s.EqualString("path.default.accessibleName", editor.AccessibleName, "路径");
            ContainsCheck(s, "path.default.accessibleDesc", editor.AccessibleDescription, "0 items");
            s.EqualBool("path.default.addFieldPlaceholder", editor.AddFieldElement.PlaceholderElement.text == "输入目录或文件路径");
            s.EqualBool("path.default.addFieldVisible", editor.AddFieldElement.PlaceholderElement.style.display.value == DisplayStyle.Flex);
            s.EqualBool("path.default.addFieldRing", editor.AddFieldElement.FocusRing.Placement == AetherFocusPlacement.Inside);
            s.EqualBool("path.default.addFieldRingPicking", editor.AddFieldElement.FocusRing.pickingMode == PickingMode.Ignore);
            s.EqualBool("path.default.addFieldRingMesh", editor.AddFieldElement.FocusRing.HasMeshGenerator);
            s.EqualBool("path.default.addFieldRadius", editor.AddFieldElement.EffectiveRadiusPx == 20);
            s.EqualString("path.default.addButtonText", editor.AddButtonElement.Text, "添加");
            s.EqualBool("path.default.addButtonFocusable", editor.AddButtonElement.focusable, true);
            s.EqualBool("path.default.addButtonTextColor", editor.AddButtonElement.TextColor == light.Color(AetherColorRole.OnPrimary));
            s.EqualBool("path.default.disabled", editor.Disabled, false);
            s.EqualBool("path.default.disabledFlag", editor.IsDisabled, false);
            s.EqualBool("path.default.addFieldEnabled", editor.AddFieldElement.enabledSelf, true);
            s.EqualBool("path.default.addButtonEnabled", editor.AddButtonElement.enabledSelf, true);

            editor.Label = "收藏路径";
            editor.Placeholder = "输入新的路径";
            editor.EditPlaceholder = "修改路径";
            editor.AddLabel = "新增";
            editor.ListLabel = "收藏列表";
            editor.EditLabel = "改";
            editor.RemoveLabel = "删";
            editor.SaveLabel = "存";
            editor.CancelLabel = "撤";
            editor.EmptyTitle = "空空如也";
            editor.EmptyDescription = "先添加一条路径。";
            editor.EmptyError = "路径不能为空。";
            s.EqualString("path.labels.header", editor.HeaderLabelElement.text, "收藏路径");
            s.EqualString("path.labels.placeholder", editor.AddFieldElement.PlaceholderElement.text, "输入新的路径");
            s.EqualString("path.labels.addButton", editor.AddButtonElement.Text, "新增");
            s.EqualString("path.labels.emptyTitle", editor.EmptyTitleElement.text, "空空如也");
            s.EqualString("path.labels.emptyDescription", editor.EmptyDescriptionElement.text, "先添加一条路径。");
            s.EqualString("path.labels.accessibleDesc", editor.ListLabel, "收藏列表");
            s.EqualBool("path.labels.addEmptyRejected", editor.SubmitAdd(), false);
            s.EqualString("path.labels.errorText", editor.ErrorMessage, "路径不能为空。");
            s.EqualBool("path.labels.errorVisible", editor.IsErrorVisible, true);
            s.EqualString("path.labels.errorElement", editor.ErrorElement.text, "路径不能为空。");
            s.EqualBool("path.labels.errorDisplay", editor.ErrorElement.style.display.value == DisplayStyle.Flex);
            s.EqualRoleColor("path.labels.errorColor", editor.ErrorElement.style.color.value, light, AetherColorRole.Danger);
            s.EqualBool("path.labels.addFieldInvalid", editor.AddFieldElement.Invalid, true);
            s.EqualBool("path.labels.errorProgressImmediate", editor.ErrorProgress == 1.0);
            s.EqualBool("path.labels.status", editor.StatusMessage == "路径不能为空。");
        }

        private static void TestAddEditCancel(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherPathListEditor editor = new AetherPathListEditor(light);
            int itemEvents = 0;
            int statusEvents = 0;
            string lastStatus = "";
            editor.ItemsChanged += items => itemEvents++;
            editor.StatusChanged += status => { statusEvents++; lastStatus = status; };

            s.EqualBool("path.add.emptyRejected", editor.SubmitAdd(), false);
            s.EqualInt("path.add.emptyNoItems", editor.ItemCount, 0);
            s.EqualInt("path.add.emptyNoItemEvents", itemEvents, 0);
            s.EqualBool("path.add.errorVisible", editor.IsErrorVisible, true);
            s.EqualString("path.add.errorMessage", editor.ErrorMessage, "请输入路径。");
            s.EqualBool("path.add.fieldInvalid", editor.AddFieldElement.Invalid, true);
            s.EqualBool("path.add.statusError", editor.StatusMessage == "请输入路径。");

            editor.Input = "  D:/A/B  ";
            editor.AddButtonElement.PerformClick();
            s.EqualInt("path.add.count1", editor.ItemCount, 1);
            s.EqualString("path.add.trimmed", editor.ItemAt(0), "D:/A/B");
            s.EqualString("path.add.inputCleared", editor.Input, "");
            s.EqualString("path.add.countText1", editor.CountText, "1 项");
            s.EqualBool("path.add.emptyHidden", editor.IsEmptyStateVisible, false);
            s.EqualBool("path.add.emptyDisplayHidden", editor.EmptyElement.style.display.value == DisplayStyle.None);
            s.EqualBool("path.add.errorCleared", editor.IsErrorVisible, false);
            s.EqualBool("path.add.errorDisplayHidden", editor.ErrorElement.style.display.value == DisplayStyle.None);
            s.EqualBool("path.add.fieldValid", editor.AddFieldElement.Invalid, false);
            s.EqualBool("path.add.itemEvent", itemEvents == 1);
            s.EqualBool("path.add.statusAdded", editor.StatusMessage == "已添加 D:/A/B");
            s.EqualBool("path.add.statusEvent", statusEvents >= 2);
            s.EqualString("path.add.lastStatus", lastStatus, "已添加 D:/A/B");
            s.EqualBool("path.add.rowElement", editor.RowElementAt(0) != null);
            Label rowValue = editor.RowElementAt(0).Q<Label>("aether-path-value");
            s.EqualString("path.add.rowValue", rowValue != null ? rowValue.text : "", "D:/A/B");
            s.EqualString("path.add.editButtonText", editor.EditButtonAt(0).Text, "编辑");
            s.EqualString("path.add.removeButtonText", editor.RemoveButtonAt(0).Text, "移除");
            s.EqualRoleColor("path.add.rowFill", editor.RowFillColorAt(0), light, AetherColorRole.Soft);
            s.Close("path.add.rowFillAlpha", editor.RowFillColorAt(0).a, 1.0f);
            s.EqualBool("path.add.rowRadius", editor.RowElementAt(0).style.borderTopLeftRadius.value.value == 12f);
            s.EqualBool("path.add.enterProgress", editor.EnterProgress == 1.0);
            s.EqualBool("path.add.notAnimating", editor.IsAnimating, false);

            s.EqualBool("path.add.directBlank", editor.Add("   "), false);
            s.EqualInt("path.add.blankNoChange", editor.ItemCount, 1);
            s.EqualBool("path.add.directOk", editor.Add("D:/C"));
            s.EqualInt("path.add.count2", editor.ItemCount, 2);
            s.EqualInt("path.add.itemEvents2", itemEvents, 2);
            s.EqualBool("path.add.duplicateAllowed", editor.Add("D:/C"));
            s.EqualInt("path.add.count3", editor.ItemCount, 3);
            s.EqualString("path.add.item1", editor.ItemAt(1), "D:/C");
            s.EqualString("path.add.item2", editor.ItemAt(2), "D:/C");
            s.EqualString("path.add.itemOutOfRange", editor.ItemAt(9), "");
            s.EqualString("path.add.countText3", editor.CountText, "3 项");
            s.EqualString("path.add.countLabel3", editor.CountLabelElement.text, "3 项");

            editor.SetEnterProgress(0.5);
            s.Close("path.enter.hostProgress", editor.EnterProgress, 0.5);
            s.Close("path.enter.rowOpacity", editor.RowElementAt(2).style.opacity.value, 0.5);
            editor.SetEnterProgress(1.0);
            s.Close("path.enter.complete", editor.RowElementAt(2).style.opacity.value, 1.0);
            editor.SetEnterProgress(2.0);
            s.Close("path.enter.clamp", editor.EnterProgress, 1.0);

            s.EqualBool("path.edit.startInvalidLow", editor.StartEdit(-1), false);
            s.EqualBool("path.edit.startInvalidHigh", editor.StartEdit(99), false);
            int eventsBeforeEdit = itemEvents;
            s.EqualBool("path.edit.start0", editor.StartEdit(0));
            s.EqualBool("path.edit.isEditing", editor.IsEditing, true);
            s.EqualInt("path.edit.index", editor.EditingIndex, 0);
            s.EqualString("path.edit.buffer", editor.EditBuffer, "D:/A/B");
            s.EqualBool("path.edit.isRowEditing", editor.IsRowEditing(0), true);
            s.EqualBool("path.edit.isRowEditing1", editor.IsRowEditing(1), false);
            s.EqualBool("path.edit.fieldExists", editor.EditFieldElement != null);
            s.EqualString("path.edit.fieldValue", editor.EditFieldElement.Value, "D:/A/B");
            s.EqualString("path.edit.fieldPlaceholder", editor.EditFieldElement.PlaceholderElement.text, "编辑路径");
            s.EqualBool("path.edit.saveExists", editor.SaveButtonElement != null);
            s.EqualString("path.edit.saveText", editor.SaveButtonElement.Text, "保存");
            s.EqualString("path.edit.cancelText", editor.CancelButtonElement.Text, "取消");
            s.EqualBool("path.edit.editButtonGone", editor.EditButtonAt(0) == null);
            s.EqualBool("path.edit.removeButtonGone", editor.RemoveButtonAt(0) == null);
            s.Close("path.edit.progressImmediate", editor.EditProgress, 1.0);
            s.EqualBool("path.edit.notAnimating", editor.IsAnimating, false);
            s.CloseColor("path.edit.rowFill",
                editor.RowFillColorAt(0),
                AetherStyle.Over(light.Color(AetherColorRole.Soft), light.Color(AetherColorRole.Primary), 0.10f));
            s.EqualBool("path.edit.rowRadius", editor.RowElementAt(0).style.borderTopLeftRadius.value.value == 12f);

            editor.SetEditProgress(0.25);
            s.Close("path.edit.hostProgress", editor.EditProgress, 0.25);
            s.Check("path.edit.hostProgress.fillChanges",
                AetherColor.ToHex(editor.RowFillColorAt(0)) != AetherColor.ToHex(editor.EditingRowFillColor)
                || Mathf.Abs(editor.RowFillColorAt(0).r - editor.EditingRowFillColor.r) > 0.0001f);
            editor.SetEditProgress(1.0);

            editor.EditBuffer = "   ";
            s.EqualBool("path.edit.emptyCommitRejected", editor.CommitEdit(), false);
            s.EqualBool("path.edit.emptyCommitInvalid", editor.EditInvalid, true);
            s.EqualBool("path.edit.emptyCommitFieldInvalid", editor.EditFieldElement.Invalid, true);
            s.EqualBool("path.edit.emptyCommitErrorVisible", editor.IsErrorVisible, true);
            s.EqualString("path.edit.emptyCommitError", editor.ErrorMessage, "请输入路径。");
            s.EqualBool("path.edit.emptyCommitStillEditing", editor.IsEditing, true);
            s.EqualString("path.edit.emptyCommitValue", editor.ItemAt(0), "D:/A/B");
            s.EqualInt("path.edit.emptyCommitNoEvent", itemEvents, eventsBeforeEdit);

            editor.EditFieldElement.SetValue("  D:/X  ");
            s.EqualString("path.edit.fieldChangeBuffer", editor.EditBuffer, "  D:/X  ");
            s.EqualBool("path.edit.fieldChangeClearsInvalid", editor.EditInvalid, false);
            s.EqualBool("path.edit.commit", editor.CommitEdit());
            s.EqualString("path.edit.committed", editor.ItemAt(0), "D:/X");
            s.EqualBool("path.edit.exited", editor.IsEditing, false);
            s.EqualInt("path.edit.exitedIndex", editor.EditingIndex, -1);
            s.EqualString("path.edit.bufferReset", editor.EditBuffer, "");
            s.EqualBool("path.edit.invalidReset", editor.EditInvalid, false);
            s.EqualBool("path.edit.fieldReset", editor.EditFieldElement == null);
            s.EqualBool("path.edit.errorCleared", editor.IsErrorVisible, false);
            s.EqualInt("path.edit.event", itemEvents, eventsBeforeEdit + 1);
            s.EqualBool("path.edit.statusUpdated", editor.StatusMessage == "已更新 D:/X");
            s.EqualBool("path.edit.editButtonBack", editor.EditButtonAt(0) != null);
            s.EqualBool("path.edit.removeButtonBack", editor.RemoveButtonAt(0) != null);
            s.EqualRoleColor("path.edit.rowFillRestored", editor.RowFillColorAt(0), light, AetherColorRole.Soft);

            s.EqualBool("path.cancel.notEditing", editor.CancelEdit(), false);
            s.EqualBool("path.edit.restart", editor.StartEdit(0));
            editor.EditBuffer = "D:/TEMP";
            s.EqualBool("path.cancel.ok", editor.CancelEdit());
            s.EqualBool("path.cancel.exited", editor.IsEditing, false);
            s.EqualString("path.cancel.valueUnchanged", editor.ItemAt(0), "D:/X");
            s.EqualString("path.cancel.bufferReset", editor.EditBuffer, "");
            s.EqualString("path.cancel.statusCleared", editor.StatusMessage, "");
            s.EqualBool("path.cancel.fieldReset", editor.EditFieldElement == null);
            s.EqualInt("path.cancel.noItemEvent", itemEvents, eventsBeforeEdit + 1);

            s.EqualBool("path.edit.switchStart", editor.StartEdit(0));
            s.EqualBool("path.edit.switchSecond", editor.StartEdit(1));
            s.EqualInt("path.edit.switchIndex", editor.EditingIndex, 1);
            s.EqualString("path.edit.switchBuffer", editor.EditBuffer, "D:/C");
            s.EqualBool("path.edit.switchCancel", editor.CancelEdit());

            editor.SetItems(new[] { "  /a  ", "", "   ", "/b" });
            s.EqualInt("path.setItems.filtered", editor.ItemCount, 2);
            s.EqualString("path.setItems.trimmed0", editor.ItemAt(0), "/a");
            s.EqualString("path.setItems.trimmed1", editor.ItemAt(1), "/b");
            s.EqualBool("path.setItems.emptyStateHidden", editor.IsEmptyStateVisible, false);
            editor.SetItems(new string[0]);
            s.EqualInt("path.setItems.empty", editor.ItemCount, 0);
            s.EqualBool("path.setItems.emptyVisible", editor.IsEmptyStateVisible, true);
            editor.SetItems(null);
            s.EqualInt("path.setItems.null", editor.ItemCount, 0);
            s.EqualBool("path.setItems.emptyDisplay", editor.EmptyElement.style.display.value == DisplayStyle.Flex);

            editor.Input = "";
            editor.AddButtonElement.PerformClick();
            s.EqualBool("path.add.emptyAgainRejected", editor.IsErrorVisible, true);
            editor.ClearError();
            s.EqualBool("path.error.clear", editor.IsErrorVisible, false);
            s.EqualString("path.error.clearMessage", editor.ErrorMessage, "");
            s.EqualBool("path.error.clearFieldInvalid", editor.AddFieldElement.Invalid, false);
            s.EqualBool("path.error.clearDisplay", editor.ErrorElement.style.display.value == DisplayStyle.None);
        }

        private static void TestRemoveAndTransitions(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherPathListEditor editor = new AetherPathListEditor(light, new[] { "A", "B", "C" });
            int itemEvents = 0;
            editor.ItemsChanged += items => itemEvents++;
            s.EqualInt("path.remove.items", editor.ItemCount, 3);
            s.EqualString("path.remove.accessibleDesc", editor.AccessibleDescription.Contains("3 items") ? "ok" : "bad", "ok");

            s.EqualBool("path.remove.invalidLow", editor.RemoveItem(-1), false);
            s.EqualBool("path.remove.invalidHigh", editor.RemoveItem(99), false);
            s.EqualInt("path.remove.invalidNoChange", editor.ItemCount, 3);
            s.EqualInt("path.remove.invalidNoEvent", itemEvents, 0);

            s.EqualBool("path.remove.begin", editor.BeginRemove(1));
            s.EqualInt("path.remove.afterBeginCount", editor.ItemCount, 2);
            s.EqualString("path.remove.afterBeginItem0", editor.ItemAt(0), "A");
            s.EqualString("path.remove.afterBeginItem1", editor.ItemAt(1), "C");
            s.EqualBool("path.remove.isRemoving", editor.IsRemoving, true);
            s.EqualInt("path.remove.removingIndex", editor.RemovingIndex, 1);
            s.EqualString("path.remove.removingValue", editor.RemovingValue, "B");
            s.Close("path.remove.progress0", editor.RemoveProgress, 0.0);
            s.EqualInt("path.remove.leavingRows", editor.LeavingRowCount, 1);
            s.EqualInt("path.remove.renderedRows", editor.RenderedRowCount, 3);
            s.EqualBool("path.remove.hasLeaving", editor.HasLeavingRows, true);
            s.EqualBool("path.remove.leavingElement", editor.LeavingRowElement != null);
            s.Close("path.remove.leavingOpacity0", editor.LeavingRowElement.style.opacity.value, 1.0);
            s.EqualBool("path.remove.status", editor.StatusMessage == "已移除 B");
            s.EqualInt("path.remove.event", itemEvents, 1);
            s.EqualBool("path.remove.emptyNotVisible", editor.IsEmptyStateVisible, false);

            editor.SetRemoveProgress(0.5);
            s.Close("path.remove.progressHalf", editor.RemoveProgress, 0.5);
            s.EqualBool("path.remove.stillRemoving", editor.IsRemoving, true);
            s.Close("path.remove.leavingOpacityHalf", editor.LeavingRowElement.style.opacity.value, 0.5);
            s.Check("path.remove.leavingTranslated", editor.LeavingRowElement.style.translate.value.y.value < 0f);

            editor.SetRemoveProgress(1.0);
            s.EqualBool("path.remove.completed", editor.IsRemoving, false);
            s.EqualInt("path.remove.completedLeavingRows", editor.LeavingRowCount, 0);
            s.EqualBool("path.remove.completedHasLeaving", editor.HasLeavingRows, false);
            s.EqualBool("path.remove.completedElementGone", editor.LeavingRowElement == null);
            s.EqualInt("path.remove.completedRendered", editor.RenderedRowCount, 2);
            s.EqualBool("path.remove.completedNotAnimating", editor.IsAnimating, false);

            s.EqualBool("path.remove.itemImmediate", editor.RemoveItem(0));
            s.EqualInt("path.remove.afterImmediateCount", editor.ItemCount, 1);
            s.EqualString("path.remove.afterImmediateValue", editor.ItemAt(0), "C");
            s.EqualBool("path.remove.lastImmediate", editor.RemoveItem(0));
            s.EqualInt("path.remove.emptyCount", editor.ItemCount, 0);
            s.EqualBool("path.remove.emptyVisible", editor.IsEmptyStateVisible, true);
            s.EqualBool("path.remove.emptyDisplay", editor.EmptyElement.style.display.value == DisplayStyle.Flex);
            s.EqualInt("path.remove.emptyRendered", editor.RenderedRowCount, 0);

            editor.SetItems(new[] { "A", "B", "C" });
            s.EqualBool("path.remove.editStart", editor.StartEdit(2));
            s.EqualBool("path.remove.editRemoveOther", editor.BeginRemove(0));
            s.EqualBool("path.remove.editStillEditing", editor.IsEditing, true);
            s.EqualInt("path.remove.editIndexShifted", editor.EditingIndex, 1);
            s.EqualString("path.remove.editBufferKept", editor.EditBuffer, "C");
            s.EqualBool("path.remove.editFieldAtShifted", editor.EditFieldElement != null);
            editor.FinishTransitions();
            s.EqualBool("path.remove.finishNotRemoving", editor.IsRemoving, false);
            s.EqualInt("path.remove.finishItems", editor.ItemCount, 2);
            s.EqualBool("path.remove.finishStillEditing", editor.IsEditing, true);
            s.EqualInt("path.remove.finishEditingIndex", editor.EditingIndex, 1);
            s.EqualBool("path.remove.finishRowAt1", editor.RowElementAt(1) != null);
            s.EqualBool("path.remove.finishEditField", editor.EditFieldElement != null);

            s.EqualBool("path.remove.editRemoveSelf", editor.BeginRemove(1));
            s.EqualBool("path.remove.selfEndedEditing", editor.IsEditing, false);
            s.EqualInt("path.remove.selfEditingIndex", editor.EditingIndex, -1);
            s.EqualBool("path.remove.selfFieldReset", editor.EditFieldElement == null);
            editor.FinishTransitions();
            s.EqualInt("path.remove.selfCount", editor.ItemCount, 1);
            s.EqualString("path.remove.selfRemaining", editor.ItemAt(0), "B");

            editor.SetItems(new[] { "only" });
            s.EqualBool("path.remove.onlyBegin", editor.BeginRemove(0));
            s.EqualInt("path.remove.onlyCount", editor.ItemCount, 0);
            s.EqualBool("path.remove.onlyRemoving", editor.IsRemoving, true);
            s.EqualBool("path.remove.onlyEmptyHiddenWhileLeaving", editor.IsEmptyStateVisible, false);
            s.EqualBool("path.remove.onlyEmptyDisplayHidden", editor.EmptyElement.style.display.value == DisplayStyle.None);
            s.EqualInt("path.remove.onlyRendered", editor.RenderedRowCount, 1);
            editor.FinishTransitions();
            s.EqualBool("path.remove.onlyRemovingDone", editor.IsRemoving, false);
            s.EqualBool("path.remove.onlyEmptyVisible", editor.IsEmptyStateVisible, true);
            s.EqualBool("path.remove.onlyEmptyDisplay", editor.EmptyElement.style.display.value == DisplayStyle.Flex);

            editor.SetItems(new[] { "A", "B" });
            editor.ShowError("错误提示");
            s.EqualBool("path.error.visible", editor.IsErrorVisible, true);
            s.EqualString("path.error.message", editor.ErrorMessage, "错误提示");
            s.Close("path.error.progressImmediate", editor.ErrorProgress, 1.0);
            s.Close("path.error.opacity", editor.ErrorElement.style.opacity.value, 1.0);
            editor.SetErrorProgress(0.5);
            s.Close("path.error.hostProgress", editor.ErrorProgress, 0.5);
            s.Close("path.error.hostOpacity", editor.ErrorElement.style.opacity.value, 0.5);
            s.Check("path.error.hostTranslate", editor.ErrorElement.style.translate.value.y.value < 0f);
            editor.SetErrorProgress(2.0);
            s.Close("path.error.clamp", editor.ErrorProgress, 1.0);
            editor.FinishTransitions();
            editor.ClearError();
            s.EqualBool("path.error.cleared", editor.IsErrorVisible, false);
            s.EqualBool("path.error.displayNone", editor.ErrorElement.style.display.value == DisplayStyle.None);

            editor.SetItems(new[] { "A", "B" });
            s.EqualBool("path.error.FromSubmit", editor.Add("  ") == false);
            s.EqualBool("path.error.emptyMessageUsesEmptyError", editor.ErrorMessage == "请输入路径。");
            editor.FinishTransitions();
            s.Close("path.finish.enter", editor.EnterProgress, 1.0);
            s.Close("path.finish.edit", editor.EditProgress, 1.0);
            s.Close("path.finish.remove", editor.RemoveProgress, 1.0);
            s.Close("path.finish.error", editor.ErrorProgress, 1.0);
            s.EqualBool("path.finish.notAnimating", editor.IsAnimating, false);
        }

        private static void TestThemeSurfaceAndDisabled(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTheme dark = AetherTheme.Dark();
            AetherPathListEditor editor = new AetherPathListEditor(light, new[] { "A", "B" });

            editor.SetContainerModeOverride(AetherContainerMode.On);
            s.EqualBool("path.containerOn.visible", editor.ContainerSurfaceVisible, true);
            s.EqualRoleColorAlpha("path.containerOn.fill", editor.ContentBackgroundColor, light, AetherColorRole.Surface, 1.0f);
            s.EqualBool("path.containerOn.wash", editor.SurfaceWash.WashEnabled, true);
            s.EqualRoleColor("path.containerOn.washTint", editor.SurfaceWash.TintColor, light, AetherColorRole.Mist);
            s.EqualRoleColor("path.containerOn.rowFill", editor.RowFillColorAt(0), light, AetherColorRole.Soft);
            editor.SetContainerModeOverride(AetherContainerMode.Off);
            s.EqualBool("path.containerOff.visible", editor.ContainerSurfaceVisible, false);
            s.EqualRoleColor("path.containerOff.rowStillDrawn", editor.RowFillColorAt(0), light, AetherColorRole.Soft);

            AetherTheme blur = light.WithBackdropBlurAvailable(true);
            AetherPathListEditor blurEditor = new AetherPathListEditor(blur.WithContainerMode(AetherContainerMode.On), new[] { "A" });
            s.Close("path.blur.fillAlpha", blurEditor.ContentBackgroundColor.a, 0.40);
            s.EqualBool("path.blur.fallback", blurEditor.BackdropBlurFallbackActive, true);
            s.EqualInt("path.blur.appliedBlur", blurEditor.AppliedBlurRadius, 0);
            s.EqualString("path.blur.reason", blurEditor.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            s.Close("path.blur.rowFillAlpha", blurEditor.RowFillColorAt(0).a, blurEditor.ResolvedSurface.SoftOpacity);
            s.EqualBool("path.blur.wash", blurEditor.SurfaceWash.WashEnabled, true);

            AetherPathListEditor hcEditor = new AetherPathListEditor(light.WithContainerMode(AetherContainerMode.On).WithHighContrast(true), new[] { "A" });
            s.EqualBool("path.hc.washOff", hcEditor.SurfaceWash.WashEnabled, false);
            s.Close("path.hc.fillAlpha", hcEditor.ContentBackgroundColor.a, 1.0);
            s.Close("path.hc.rowFillAlpha", hcEditor.RowFillColorAt(0).a, 1.0);
            s.EqualString("path.hc.reason", hcEditor.SurfaceApplication.FallbackReason, "high-contrast");

            AetherPathListEditor rtEditor = new AetherPathListEditor(blur.WithReducedTransparency(true).WithContainerMode(AetherContainerMode.On), new[] { "A" });
            s.Close("path.rt.fillAlpha", rtEditor.ContentBackgroundColor.a, 1.0);
            s.EqualString("path.rt.reason", rtEditor.SurfaceApplication.FallbackReason, "reduced-transparency");

            AetherPathListEditor darkEditor = new AetherPathListEditor(dark.WithContainerMode(AetherContainerMode.On), new[] { "A" });
            s.EqualRoleColorAlpha("path.dark.fill", darkEditor.ContentBackgroundColor, dark, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("path.dark.text", darkEditor.TextColor, dark, AetherColorRole.Text);
            s.EqualRoleColor("path.dark.muted", darkEditor.MutedColor, dark, AetherColorRole.Muted);
            s.EqualRoleColor("path.dark.rowFill", darkEditor.RowFillColorAt(0), dark, AetherColorRole.Soft);

            AetherPathListEditor subtleEditor = new AetherPathListEditor(light.WithRadiusMode(AetherRadiusMode.Subtle), new[] { "A" });
            s.EqualInt("path.subtle.radius", subtleEditor.EffectiveRadiusPx, 10);
            s.EqualInt("path.subtle.rowRadius", subtleEditor.RowRadiusPx, 6);
            s.EqualInt("path.subtle.indexRadius", subtleEditor.IndexRadiusPx, 3);
            s.EqualInt("path.subtle.countRadius", subtleEditor.CountRadiusPx, 3);
            AetherPathListEditor noneEditor = new AetherPathListEditor(light.WithRadiusMode(AetherRadiusMode.None), new[] { "A" });
            s.EqualInt("path.none.radius", noneEditor.EffectiveRadiusPx, 0);
            s.EqualInt("path.none.rowRadius", noneEditor.RowRadiusPx, 0);
            s.EqualInt("path.none.indexRadius", noneEditor.IndexRadiusPx, 0);
            s.EqualInt("path.none.countRadius", noneEditor.CountRadiusPx, 0);

            AetherPathListEditor compactEditor = new AetherPathListEditor(light.WithDensity(AetherDensity.Compact), new[] { "A" });
            s.EqualInt("path.compact.padding", compactEditor.CardPadding, 16);
            s.Close("path.compact.paddingStyle", compactEditor.style.paddingLeft.value.value, 16.0);
            AetherPathListEditor spaciousEditor = new AetherPathListEditor(light.WithDensity(AetherDensity.Spacious), new[] { "A" });
            s.EqualInt("path.spacious.padding", spaciousEditor.CardPadding, 32);
            s.Close("path.spacious.paddingStyle", spaciousEditor.style.paddingLeft.value.value, 32.0);

            editor.SetContainerModeOverride(AetherContainerMode.On);
            editor.SetColorOverride(AetherColorRole.Surface, "#112233");
            s.EqualColor("path.colorOverride.fill", editor.ContentBackgroundColor, "#112233");
            editor.ClearLocalOverrides();
            s.EqualBool("path.clearOverrides.off", editor.ContainerShellEnabled, false);
            editor.SetOverrides(new AetherOverrides().WithContainerMode(AetherContainerMode.On));
            s.EqualBool("path.overridesOn.visible", editor.ContainerSurfaceVisible, true);
            editor.SetContainerModeOverride(AetherContainerMode.Off);
            s.EqualBool("path.localOff.beatsOverrides", editor.ContainerSurfaceVisible, false);
            editor.SetContainerModeOverride(null);
            s.EqualBool("path.restoreOverrides.visible", editor.ContainerSurfaceVisible, true);
            editor.ClearLocalOverrides();

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush).WithContainerMode(AetherContainerMode.On);
            AetherPathListEditor themeEditor = new AetherPathListEditor(light, new[] { "A" });
            AetherButton rowRemove = themeEditor.RemoveButtonAt(0);
            themeEditor.SetTheme(darkBlush);
            s.EqualRoleColorAlpha("path.theme.fill", themeEditor.ContentBackgroundColor, darkBlush, AetherColorRole.Surface, 1.0f);
            s.EqualRoleColor("path.theme.text", themeEditor.TextColor, darkBlush, AetherColorRole.Text);
            s.EqualRoleColor("path.theme.muted", themeEditor.MutedColor, darkBlush, AetherColorRole.Muted);
            s.EqualBool("path.theme.addButtonTheme", themeEditor.AddButtonElement.Theme == darkBlush);
            s.EqualBool("path.theme.addFieldTheme", themeEditor.AddFieldElement.Theme == darkBlush);
            s.EqualRoleColor("path.theme.addButtonText", themeEditor.AddButtonElement.TextColor, darkBlush, AetherColorRole.OnPrimary);
            s.EqualBool("path.theme.rowButtonTheme", rowRemove != null && rowRemove.Theme == darkBlush);

            themeEditor.SetEnabled(false);
            s.Close("path.disabled.opacity", themeEditor.style.opacity.value, 0.55);
            s.EqualBool("path.disabled.flag", themeEditor.Disabled, true);
            s.EqualBool("path.disabled.addButton", themeEditor.AddButtonElement.enabledSelf, false);
            s.EqualBool("path.disabled.addField", themeEditor.AddFieldElement.enabledSelf, false);
            s.Close("path.disabled.addButtonOpacity", themeEditor.AddButtonElement.style.opacity.value, 1.0);
            s.Close("path.disabled.addFieldOpacity", themeEditor.AddFieldElement.style.opacity.value, 1.0);
            themeEditor.Input = "blocked";
            s.EqualBool("path.disabled.submitRejected", themeEditor.SubmitAdd(), false);
            s.EqualBool("path.disabled.addRejected", themeEditor.Add("blocked"), false);
            s.EqualBool("path.disabled.editRejected", themeEditor.StartEdit(0), false);
            s.EqualBool("path.disabled.removeRejected", themeEditor.BeginRemove(0), false);
            s.EqualBool("path.disabled.removeItemRejected", themeEditor.RemoveItem(0), false);
            s.EqualInt("path.disabled.itemCount", themeEditor.ItemCount, 1);
            themeEditor.SetEnabled(true);
            s.Close("path.enabled.opacity", themeEditor.style.opacity.value, 1.0);
            s.EqualBool("path.enabled.flag", themeEditor.Disabled, false);
            s.EqualBool("path.enabled.addButton", themeEditor.AddButtonElement.enabledSelf, true);
            s.EqualBool("path.enabled.addField", themeEditor.AddFieldElement.enabledSelf, true);

            AetherTheme reduced = light.WithReducedMotion(true);
            AetherPathListEditor reducedEditor = new AetherPathListEditor(reduced);
            s.EqualInt("path.reduced.transitionMs", reducedEditor.TransitionDurationMs, 0);
            s.EqualBool("path.reduced.add", reducedEditor.Add("X"));
            s.Close("path.reduced.enterProgress", reducedEditor.EnterProgress, 1.0);
            s.EqualBool("path.reduced.notAnimating", reducedEditor.IsAnimating, false);
            s.EqualBool("path.reduced.edit", reducedEditor.StartEdit(0));
            s.Close("path.reduced.editProgress", reducedEditor.EditProgress, 1.0);
            s.EqualBool("path.reduced.commit", reducedEditor.CommitEdit());
            s.EqualBool("path.reduced.remove", reducedEditor.RemoveItem(0));
            s.EqualInt("path.reduced.removedCount", reducedEditor.ItemCount, 0);
            s.EqualBool("path.reduced.notAnimatingAfterRemove", reducedEditor.IsAnimating, false);
        }

        private static void EqualDouble(AetherTestSuite suite, string name, double actual, double expected)
        {
            suite.Close(name, actual, expected);
        }

        private static void ContainsCheck(AetherTestSuite suite, string name, string actual, string expectedPart)
        {
            suite.Check(name, !string.IsNullOrEmpty(actual) && actual.Contains(expectedPart),
                "expected containing '" + expectedPart + "', got '" + (actual ?? "(null)") + "'");
        }
    }
}
