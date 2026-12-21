// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Generic path/collection list editor: add input with Enter/Add submission, inline row
    /// editing with Save/Cancel (Enter saves, Escape cancels), per-row removal, empty state,
    /// error message, disabled state, status announcements and built-in or host-driven
    /// transition progress (enter/edit/remove/error). The root surface follows ContainerMode
    /// (OFF by default: header, input, rows and empty state stay rendered) with PANEL radius.
    /// Rows use flat fills only and never stack backdrop blur; no border and no inner shadow.
    /// Add/edit inputs wrap the reusable native UI Toolkit AetherTextField.
    /// </summary>
    public sealed class AetherPathListEditor : AetherElement
    {
        public const string DefaultLabel = "路径";
        public const string DefaultPlaceholder = "输入目录或文件路径";
        public const string DefaultEditPlaceholder = "编辑路径";
        public const string DefaultAddLabel = "添加";
        public const string DefaultListLabel = "路径列表";
        public const string DefaultEditLabel = "编辑";
        public const string DefaultRemoveLabel = "移除";
        public const string DefaultSaveLabel = "保存";
        public const string DefaultCancelLabel = "取消";
        public const string DefaultEmptyTitle = "还没有路径";
        public const string DefaultEmptyDescription = "输入目录或文件路径后点击「添加」。";
        public const string DefaultEmptyError = "请输入路径。";

        public const int SectionGap = 12;
        public const int AdderGap = 8;
        public const int RowGap = 4;
        public const int RowPaddingLeft = 12;
        public const int RowPaddingRight = 8;
        public const int HeaderHeight = 24;
        public const int IndexHeight = 24;
        public const int IndexWidth = 24;
        public const int CountPaddingHorizontal = 9;
        public const int ErrorHeight = 18;
        public const int EmptyPaddingVertical = 20;
        public const int EmptyPaddingHorizontal = 16;
        public const int EmptyGap = 4;
        public const int ValueFontSize = 13;
        public const int EmptyTitleFontSize = 15;
        public const int EmptyDescriptionFontSize = 13;
        public const float TransitionRise = 4f;

        private sealed class RowView
        {
            public int ItemIndex;
            public bool Editing;
            public bool Leaving;
            public VisualElement Row;
            public Label IndexLabel;
            public Label ValueLabel;
            public AetherButton EditButton;
            public AetherButton RemoveButton;
            public AetherTextField EditField;
            public AetherButton SaveButton;
            public AetherButton CancelButton;
        }

        private readonly VisualElement _headerRow;
        private readonly Label _headerLabel;
        private readonly VisualElement _countPill;
        private readonly Label _countLabel;
        private readonly VisualElement _adderRow;
        private readonly AetherTextField _addField;
        private readonly AetherButton _addButton;
        private readonly Label _errorLabel;
        private readonly VisualElement _listContainer;
        private readonly VisualElement _emptyElement;
        private readonly Label _emptyTitleLabel;
        private readonly Label _emptyDescLabel;
        private readonly List<string> _items = new List<string>();
        private readonly List<RowView> _rowViews = new List<RowView>();

        private string _label = DefaultLabel;
        private string _placeholder = DefaultPlaceholder;
        private string _editPlaceholder = DefaultEditPlaceholder;
        private string _addLabel = DefaultAddLabel;
        private string _listLabel = DefaultListLabel;
        private string _editLabel = DefaultEditLabel;
        private string _removeLabel = DefaultRemoveLabel;
        private string _saveLabel = DefaultSaveLabel;
        private string _cancelLabel = DefaultCancelLabel;
        private string _emptyTitle = DefaultEmptyTitle;
        private string _emptyDescription = DefaultEmptyDescription;
        private string _emptyError = DefaultEmptyError;
        private string _statusMessage = string.Empty;

        private int _editingIndex = -1;
        private string _editBuffer = string.Empty;
        private bool _editInvalid;
        private AetherTextField _editField;
        private AetherButton _saveButton;
        private AetherButton _cancelButton;
        private RowView _leavingView;

        private double _enterProgress = 1.0;
        private int _enteringIndex = -1;
        private IVisualElementScheduledItem _enterAnimation;

        private double _editProgress = 1.0;
        private IVisualElementScheduledItem _editAnimation;

        private bool _removing;
        private int _removingIndex = -1;
        private string _removingValue = string.Empty;
        private double _removeProgress = 1.0;
        private IVisualElementScheduledItem _removeAnimation;

        private bool _errorVisible;
        private string _errorMessage = string.Empty;
        private double _errorProgress = 1.0;
        private IVisualElementScheduledItem _errorAnimation;

        public AetherPathListEditor(AetherTheme theme = null)
            : this(theme, null)
        {
        }

        public AetherPathListEditor(AetherTheme theme, IEnumerable<string> initialItems)
            : base(theme)
        {
            focusable = false;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.minWidth = 320;

            _headerRow = new VisualElement();
            _headerRow.name = "aether-path-header";
            _headerRow.style.flexDirection = FlexDirection.Row;
            _headerRow.style.alignItems = Align.Center;
            _headerRow.style.justifyContent = Justify.SpaceBetween;
            _headerRow.style.marginBottom = AdderGap;
            Add(_headerRow);

            _headerLabel = new Label();
            _headerLabel.name = "aether-path-label";
            _headerLabel.pickingMode = PickingMode.Ignore;
            _headerLabel.style.flexGrow = 1f;
            _headerLabel.style.flexShrink = 1f;
            _headerRow.Add(_headerLabel);

            _countPill = new VisualElement();
            _countPill.name = "aether-path-count";
            _countPill.style.flexDirection = FlexDirection.Row;
            _countPill.style.alignItems = Align.Center;
            _countPill.style.justifyContent = Justify.Center;
            _countPill.style.height = HeaderHeight;
            _countPill.style.minHeight = HeaderHeight;
            _countPill.style.paddingLeft = CountPaddingHorizontal;
            _countPill.style.paddingRight = CountPaddingHorizontal;
            _countPill.style.marginLeft = AdderGap;
            _countPill.style.flexShrink = 0f;
            _headerRow.Add(_countPill);

            _countLabel = new Label();
            _countLabel.name = "aether-path-count-label";
            _countLabel.pickingMode = PickingMode.Ignore;
            _countPill.Add(_countLabel);

            _adderRow = new VisualElement();
            _adderRow.name = "aether-path-adder";
            _adderRow.style.flexDirection = FlexDirection.Row;
            _adderRow.style.alignItems = Align.Center;
            _adderRow.style.marginBottom = AdderGap;
            Add(_adderRow);

            _addField = new AetherTextField(_placeholder, Theme);
            _addField.name = "aether-path-add-input";
            _addField.style.flexGrow = 1f;
            _addField.style.flexShrink = 1f;
            _addField.style.marginRight = AdderGap;
            _addField.Submitted += value =>
            {
                Input = value;
                SubmitAdd();
            };
            _addField.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode == KeyCode.Escape)
                {
                    if (_errorVisible)
                    {
                        ClearError();
                        evt.StopPropagation();
                    }
                }
            });
            _adderRow.Add(_addField);

            _addButton = new AetherButton(_addLabel, AetherButtonVariant.Primary, Theme);
            _addButton.name = "aether-path-add-button";
            _addButton.Clicked += button =>
            {
                if (enabledSelf)
                {
                    SubmitAdd();
                }
            };
            _adderRow.Add(_addButton);

            _errorLabel = new Label();
            _errorLabel.name = "aether-path-error";
            _errorLabel.pickingMode = PickingMode.Ignore;
            _errorLabel.style.display = DisplayStyle.None;
            _errorLabel.style.minHeight = ErrorHeight;
            _errorLabel.style.marginBottom = AdderGap;
            Add(_errorLabel);

            _listContainer = new VisualElement();
            _listContainer.name = "aether-path-list";
            _listContainer.style.flexDirection = FlexDirection.Column;
            _listContainer.style.alignItems = Align.Stretch;
            Add(_listContainer);

            _emptyElement = new VisualElement();
            _emptyElement.name = "aether-path-empty";
            _emptyElement.pickingMode = PickingMode.Ignore;
            _emptyElement.style.flexDirection = FlexDirection.Column;
            _emptyElement.style.alignItems = Align.Center;
            _emptyElement.style.paddingTop = EmptyPaddingVertical;
            _emptyElement.style.paddingBottom = EmptyPaddingVertical;
            _emptyElement.style.paddingLeft = EmptyPaddingHorizontal;
            _emptyElement.style.paddingRight = EmptyPaddingHorizontal;
            Add(_emptyElement);

            _emptyTitleLabel = new Label();
            _emptyTitleLabel.name = "aether-path-empty-title";
            _emptyTitleLabel.pickingMode = PickingMode.Ignore;
            _emptyTitleLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            _emptyTitleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _emptyElement.Add(_emptyTitleLabel);

            _emptyDescLabel = new Label();
            _emptyDescLabel.name = "aether-path-empty-description";
            _emptyDescLabel.pickingMode = PickingMode.Ignore;
            _emptyDescLabel.style.marginTop = EmptyGap;
            _emptyDescLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            _emptyDescLabel.style.whiteSpace = WhiteSpace.Normal;
            _emptyElement.Add(_emptyDescLabel);

            if (initialItems != null)
            {
                SetItems(initialItems);
            }
            else
            {
                RefreshStyle();
            }
        }

        public event Action<IReadOnlyList<string>> ItemsChanged;
        public event Action<string> StatusChanged;

        public string Label
        {
            get { return _label; }
            set
            {
                _label = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string Placeholder
        {
            get { return _placeholder; }
            set
            {
                _placeholder = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string EditPlaceholder
        {
            get { return _editPlaceholder; }
            set
            {
                _editPlaceholder = value ?? string.Empty;
                if (_editField != null)
                {
                    _editField.Placeholder = _editPlaceholder;
                }
            }
        }

        public string AddLabel
        {
            get { return _addLabel; }
            set
            {
                _addLabel = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string ListLabel
        {
            get { return _listLabel; }
            set
            {
                _listLabel = value ?? string.Empty;
                UpdateAccessible();
            }
        }

        public string EditLabel
        {
            get { return _editLabel; }
            set
            {
                _editLabel = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string RemoveLabel
        {
            get { return _removeLabel; }
            set
            {
                _removeLabel = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string SaveLabel
        {
            get { return _saveLabel; }
            set
            {
                _saveLabel = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string CancelLabel
        {
            get { return _cancelLabel; }
            set
            {
                _cancelLabel = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string EmptyTitle
        {
            get { return _emptyTitle; }
            set
            {
                _emptyTitle = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string EmptyDescription
        {
            get { return _emptyDescription; }
            set
            {
                _emptyDescription = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string EmptyError
        {
            get { return _emptyError; }
            set { _emptyError = value ?? string.Empty; }
        }

        public string Input
        {
            get { return _addField != null ? _addField.Value : string.Empty; }
            set
            {
                if (_addField != null)
                {
                    _addField.SetValueWithoutNotify(value ?? string.Empty);
                }
            }
        }

        public IReadOnlyList<string> Items
        {
            get { return _items; }
        }

        public int ItemCount
        {
            get { return _items.Count; }
        }

        public string CountText
        {
            get { return _items.Count.ToString(CultureInfo.InvariantCulture) + " 项"; }
        }

        public string ItemAt(int index)
        {
            return index >= 0 && index < _items.Count ? _items[index] : string.Empty;
        }

        public string StatusMessage
        {
            get { return _statusMessage; }
        }

        public bool Disabled
        {
            get { return IsDisabled; }
            set { SetEnabled(!value); }
        }

        public bool IsEditing
        {
            get { return _editingIndex >= 0; }
        }

        public int EditingIndex
        {
            get { return _editingIndex; }
        }

        public string EditBuffer
        {
            get { return _editBuffer; }
            set
            {
                _editBuffer = value ?? string.Empty;
                if (_editField != null)
                {
                    _editField.SetValueWithoutNotify(_editBuffer);
                }
            }
        }

        public bool EditInvalid
        {
            get { return _editInvalid; }
        }

        public bool IsErrorVisible
        {
            get { return _errorVisible; }
        }

        public string ErrorMessage
        {
            get { return _errorMessage; }
        }

        public double ErrorProgress
        {
            get { return _errorProgress; }
        }

        public double EnterProgress
        {
            get { return _enterProgress; }
        }

        public double EditProgress
        {
            get { return _editProgress; }
        }

        public double RemoveProgress
        {
            get { return _removeProgress; }
        }

        public bool IsRemoving
        {
            get { return _removing; }
        }

        public int RemovingIndex
        {
            get { return _removingIndex; }
        }

        public string RemovingValue
        {
            get { return _removingValue; }
        }

        public bool HasLeavingRows
        {
            get { return _removing && _leavingView != null; }
        }

        public int LeavingRowCount
        {
            get { return _removing ? 1 : 0; }
        }

        public int RenderedRowCount
        {
            get { return _items.Count + (_removing ? 1 : 0); }
        }

        public bool IsEmptyStateVisible
        {
            get { return _items.Count == 0 && !_removing; }
        }

        public bool IsAnimating
        {
            get
            {
                return _enterAnimation != null || _editAnimation != null
                    || _removeAnimation != null || _errorAnimation != null;
            }
        }

        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }

        public int EffectiveRadiusPx
        {
            get { return AppliedRadiusPx; }
        }

        public int RowRadiusPx { get; private set; }
        public int IndexRadiusPx { get; private set; }
        public int CountRadiusPx { get; private set; }
        public Color ContentBackgroundColor { get; private set; }
        public Color RowFillColor { get; private set; }
        public Color EditingRowFillColor { get; private set; }
        public Color IndexFillColor { get; private set; }
        public Color TextColor { get; private set; }
        public Color MutedColor { get; private set; }
        public Color ErrorColor { get; private set; }

        public VisualElement HeaderElement
        {
            get { return _headerRow; }
        }

        public Label HeaderLabelElement
        {
            get { return _headerLabel; }
        }

        public VisualElement CountElement
        {
            get { return _countPill; }
        }

        public Label CountLabelElement
        {
            get { return _countLabel; }
        }

        public VisualElement AdderElement
        {
            get { return _adderRow; }
        }

        public AetherTextField AddFieldElement
        {
            get { return _addField; }
        }

        public AetherButton AddButtonElement
        {
            get { return _addButton; }
        }

        public Label ErrorElement
        {
            get { return _errorLabel; }
        }

        public VisualElement ListElement
        {
            get { return _listContainer; }
        }

        public VisualElement EmptyElement
        {
            get { return _emptyElement; }
        }

        public Label EmptyTitleElement
        {
            get { return _emptyTitleLabel; }
        }

        public Label EmptyDescriptionElement
        {
            get { return _emptyDescLabel; }
        }

        public AetherTextField EditFieldElement
        {
            get { return _editField; }
        }

        public AetherButton SaveButtonElement
        {
            get { return _saveButton; }
        }

        public AetherButton CancelButtonElement
        {
            get { return _cancelButton; }
        }

        public VisualElement LeavingRowElement
        {
            get { return _leavingView != null ? _leavingView.Row : null; }
        }

        public void SetItems(IEnumerable<string> newItems)
        {
            _items.Clear();
            if (newItems != null)
            {
                foreach (string item in newItems)
                {
                    if (string.IsNullOrEmpty(item))
                    {
                        continue;
                    }
                    string trimmed = item.Trim();
                    if (trimmed.Length > 0)
                    {
                        _items.Add(trimmed);
                    }
                }
            }
            CancelAllAnimations();
            _editingIndex = -1;
            _editBuffer = string.Empty;
            _editInvalid = false;
            _removing = false;
            _removingIndex = -1;
            _removingValue = string.Empty;
            _removeProgress = 1.0;
            _enteringIndex = -1;
            _enterProgress = 1.0;
            _editProgress = 1.0;
            _errorVisible = false;
            _errorMessage = string.Empty;
            _errorProgress = 1.0;
            _statusMessage = string.Empty;
            RebuildRows();
            RefreshStyle();
        }

        public bool Add(string value)
        {
            return AddInternal(value, false);
        }

        public bool SubmitAdd()
        {
            return AddInternal(Input, true);
        }

        private bool AddInternal(string value, bool clearField)
        {
            if (!enabledSelf)
            {
                return false;
            }
            string trimmed = (value ?? string.Empty).Trim();
            if (trimmed.Length == 0)
            {
                if (_addField != null)
                {
                    _addField.Invalid = true;
                }
                ShowError(_emptyError);
                return false;
            }
            _items.Add(trimmed);
            if (clearField && _addField != null)
            {
                _addField.SetValueWithoutNotify(string.Empty);
                _addField.Invalid = false;
            }
            ClearErrorInternal();
            _enteringIndex = _items.Count - 1;
            _enterProgress = 0.0;
            SetStatusMessage("已添加 " + trimmed);
            RebuildRows();
            StartEnterAnimation();
            RefreshStyle();
            NotifyItemsChanged();
            return true;
        }

        public bool StartEdit(int index)
        {
            if (!enabledSelf || index < 0 || index >= _items.Count)
            {
                return false;
            }
            if (_editingIndex == index)
            {
                return true;
            }
            _editingIndex = index;
            _editBuffer = _items[index];
            _editInvalid = false;
            _editProgress = 0.0;
            ClearErrorInternal();
            RebuildRows();
            StartEditAnimation();
            RefreshStyle();
            if (_editField != null && panel != null)
            {
                _editField.FieldElement.Focus();
            }
            return true;
        }

        public bool CommitEdit()
        {
            if (!enabledSelf || _editingIndex < 0 || _editingIndex >= _items.Count)
            {
                return false;
            }
            string trimmed = (_editBuffer ?? string.Empty).Trim();
            if (trimmed.Length == 0)
            {
                _editInvalid = true;
                if (_editField != null)
                {
                    _editField.Invalid = true;
                }
                ShowError(_emptyError);
                return false;
            }
            int index = _editingIndex;
            _items[index] = trimmed;
            _editingIndex = -1;
            _editBuffer = string.Empty;
            _editInvalid = false;
            CancelEditAnimation();
            _editProgress = 1.0;
            ClearErrorInternal();
            SetStatusMessage("已更新 " + trimmed);
            RebuildRows();
            RefreshStyle();
            NotifyItemsChanged();
            return true;
        }

        public bool CancelEdit()
        {
            if (_editingIndex < 0)
            {
                return false;
            }
            _editingIndex = -1;
            _editBuffer = string.Empty;
            _editInvalid = false;
            CancelEditAnimation();
            _editProgress = 1.0;
            ClearErrorInternal();
            SetStatusMessage(string.Empty);
            RebuildRows();
            RefreshStyle();
            return true;
        }

        public bool BeginRemove(int index)
        {
            if (!enabledSelf || index < 0 || index >= _items.Count)
            {
                return false;
            }
            string value = _items[index];
            _items.RemoveAt(index);
            if (_editingIndex == index)
            {
                _editingIndex = -1;
                _editBuffer = string.Empty;
                _editInvalid = false;
                CancelEditAnimation();
                _editProgress = 1.0;
            }
            else if (_editingIndex > index)
            {
                _editingIndex--;
            }
            if (_enteringIndex == index)
            {
                _enteringIndex = -1;
                _enterProgress = 1.0;
            }
            else if (_enteringIndex > index)
            {
                _enteringIndex--;
            }
            _removing = true;
            _removingIndex = index;
            _removingValue = value;
            _removeProgress = 0.0;
            ClearErrorInternal();
            SetStatusMessage("已移除 " + value);
            RebuildRows();
            RefreshStyle();
            NotifyItemsChanged();
            return true;
        }

        public bool RemoveItem(int index)
        {
            if (!BeginRemove(index))
            {
                return false;
            }
            if (ReducedMotion || panel == null)
            {
                CompleteRemoveTransition();
                return true;
            }
            CancelRemoveAnimation();
            _removeAnimation = AetherAnimation.Animate(
                this,
                0f,
                1f,
                AetherEasing.ExitDuration(false),
                AetherEasing.ExitEase,
                value =>
                {
                    _removeProgress = Mathf.Clamp01(value);
                    if (value >= 0.9999f)
                    {
                        _removeAnimation = null;
                        CompleteRemoveTransition();
                    }
                    else
                    {
                        ApplyRowStyles();
                    }
                });
            if (_removeAnimation == null)
            {
                CompleteRemoveTransition();
            }
            return true;
        }

        public bool Remove(int index)
        {
            return RemoveItem(index);
        }

        public void ShowError(string message)
        {
            _errorVisible = true;
            _errorMessage = string.IsNullOrEmpty(message) ? _emptyError : message;
            SetStatusMessage(_errorMessage);
            StartErrorAnimation();
            UpdateErrorVisual();
            UpdateAccessible();
        }

        public void ClearError()
        {
            ClearErrorInternal();
            RefreshStyle();
        }

        public void SetErrorProgress(double progress)
        {
            CancelErrorAnimation();
            _errorProgress = double.IsNaN(progress) ? 1.0 : Math.Max(0.0, Math.Min(1.0, progress));
            UpdateErrorVisual();
        }

        public void SetEnterProgress(double progress)
        {
            CancelEnterAnimation();
            _enterProgress = double.IsNaN(progress) ? 1.0 : Math.Max(0.0, Math.Min(1.0, progress));
            if (_enterProgress >= 1.0)
            {
                _enteringIndex = -1;
            }
            else if (_enteringIndex < 0 && _items.Count > 0)
            {
                _enteringIndex = _items.Count - 1;
            }
            ApplyRowStyles();
        }

        public void SetEditProgress(double progress)
        {
            CancelEditAnimation();
            _editProgress = double.IsNaN(progress) ? 1.0 : Math.Max(0.0, Math.Min(1.0, progress));
            ApplyRowStyles();
        }

        public void SetRemoveProgress(double progress)
        {
            CancelRemoveAnimation();
            _removeProgress = double.IsNaN(progress) ? 1.0 : Math.Max(0.0, Math.Min(1.0, progress));
            if (_removeProgress >= 1.0 && _removing)
            {
                CompleteRemoveTransition();
                return;
            }
            ApplyRowStyles();
        }

        public void FinishTransitions()
        {
            CancelAllAnimations();
            _enterProgress = 1.0;
            _enteringIndex = -1;
            _editProgress = 1.0;
            _errorProgress = 1.0;
            if (_removing)
            {
                CompleteRemoveTransition();
                return;
            }
            RefreshStyle();
        }

        public bool IsRowEditing(int itemIndex)
        {
            return itemIndex >= 0 && itemIndex == _editingIndex;
        }

        public VisualElement RowElementAt(int index)
        {
            return index >= 0 && index < _rowViews.Count ? _rowViews[index].Row : null;
        }

        public AetherButton EditButtonAt(int index)
        {
            return index >= 0 && index < _rowViews.Count ? _rowViews[index].EditButton : null;
        }

        public AetherButton RemoveButtonAt(int index)
        {
            return index >= 0 && index < _rowViews.Count ? _rowViews[index].RemoveButton : null;
        }

        public Color RowFillColorAt(int index)
        {
            return index >= 0 && index < _rowViews.Count
                ? _rowViews[index].Row.style.backgroundColor.value
                : Color.clear;
        }

        public override void SetTheme(AetherTheme theme)
        {
            base.SetTheme(theme);
            if (_addField != null && _addField.Theme != Theme)
            {
                _addField.SetTheme(Theme);
            }
            if (_addButton != null && _addButton.Theme != Theme)
            {
                _addButton.SetTheme(Theme);
            }
            for (int i = 0; i < _rowViews.Count; i++)
            {
                RowView view = _rowViews[i];
                if (view.EditField != null && view.EditField.Theme != Theme)
                {
                    view.EditField.SetTheme(Theme);
                }
                if (view.EditButton != null && view.EditButton.Theme != Theme)
                {
                    view.EditButton.SetTheme(Theme);
                }
                if (view.RemoveButton != null && view.RemoveButton.Theme != Theme)
                {
                    view.RemoveButton.SetTheme(Theme);
                }
                if (view.SaveButton != null && view.SaveButton.Theme != Theme)
                {
                    view.SaveButton.SetTheme(Theme);
                }
                if (view.CancelButton != null && view.CancelButton.Theme != Theme)
                {
                    view.CancelButton.SetTheme(Theme);
                }
            }
            RefreshStyle();
        }

        protected override void ClearInteractionState()
        {
            CancelAllAnimations();
            _enterProgress = 1.0;
            _enteringIndex = -1;
            _editProgress = 1.0;
            _errorProgress = 1.0;
            if (_removing)
            {
                _removing = false;
                _removingIndex = -1;
                _removingValue = string.Empty;
                _removeProgress = 1.0;
                RebuildRows();
            }
            if (_errorVisible)
            {
                _errorVisible = false;
                _errorMessage = string.Empty;
            }
            UpdateErrorVisual();
        }

        private void NotifyItemsChanged()
        {
            if (ItemsChanged != null)
            {
                ItemsChanged(_items);
            }
        }

        private void SetStatusMessage(string message)
        {
            string next = message ?? string.Empty;
            if (string.Equals(_statusMessage, next, StringComparison.Ordinal))
            {
                return;
            }
            _statusMessage = next;
            if (StatusChanged != null)
            {
                StatusChanged(_statusMessage);
            }
        }

        private void ClearErrorInternal()
        {
            CancelErrorAnimation();
            _errorVisible = false;
            _errorMessage = string.Empty;
            _errorProgress = 1.0;
            if (_addField != null)
            {
                _addField.Invalid = false;
            }
            if (_editField != null && !_editInvalid)
            {
                _editField.Invalid = false;
            }
        }

        private void CancelEnterAnimation()
        {
            AetherAnimation.Cancel(_enterAnimation);
            _enterAnimation = null;
        }

        private void CancelEditAnimation()
        {
            AetherAnimation.Cancel(_editAnimation);
            _editAnimation = null;
        }

        private void CancelRemoveAnimation()
        {
            AetherAnimation.Cancel(_removeAnimation);
            _removeAnimation = null;
        }

        private void CancelErrorAnimation()
        {
            AetherAnimation.Cancel(_errorAnimation);
            _errorAnimation = null;
        }

        private void CancelAllAnimations()
        {
            CancelEnterAnimation();
            CancelEditAnimation();
            CancelRemoveAnimation();
            CancelErrorAnimation();
        }

        private void StartEnterAnimation()
        {
            CancelEnterAnimation();
            if (ReducedMotion || panel == null)
            {
                _enterProgress = 1.0;
                _enteringIndex = -1;
                ApplyRowStyles();
                return;
            }
            _enterProgress = 0.0;
            _enterAnimation = AetherAnimation.Animate(
                this,
                0f,
                1f,
                AetherEasing.EnterDuration(false),
                AetherEasing.EnterEase,
                value =>
                {
                    _enterProgress = Mathf.Clamp01(value);
                    if (value >= 0.9999f)
                    {
                        _enterAnimation = null;
                        _enteringIndex = -1;
                    }
                    ApplyRowStyles();
                });
            if (_enterAnimation == null)
            {
                _enterProgress = 1.0;
                _enteringIndex = -1;
            }
        }

        private void StartEditAnimation()
        {
            CancelEditAnimation();
            if (ReducedMotion || panel == null)
            {
                _editProgress = 1.0;
                ApplyRowStyles();
                return;
            }
            _editProgress = 0.0;
            _editAnimation = AetherAnimation.Animate(
                this,
                0f,
                1f,
                TransitionDurationMs,
                AetherEasing.Ease,
                value =>
                {
                    _editProgress = Mathf.Clamp01(value);
                    if (value >= 0.9999f)
                    {
                        _editAnimation = null;
                    }
                    ApplyRowStyles();
                });
            if (_editAnimation == null)
            {
                _editProgress = 1.0;
            }
        }

        private void StartErrorAnimation()
        {
            CancelErrorAnimation();
            if (ReducedMotion || panel == null)
            {
                _errorProgress = 1.0;
                return;
            }
            _errorProgress = 0.0;
            _errorAnimation = AetherAnimation.Animate(
                this,
                0f,
                1f,
                TransitionDurationMs,
                AetherEasing.Ease,
                value =>
                {
                    _errorProgress = Mathf.Clamp01(value);
                    if (value >= 0.9999f)
                    {
                        _errorAnimation = null;
                    }
                    UpdateErrorVisual();
                });
            if (_errorAnimation == null)
            {
                _errorProgress = 1.0;
            }
        }

        private void CompleteRemoveTransition()
        {
            CancelRemoveAnimation();
            _removing = false;
            _removingIndex = -1;
            _removingValue = string.Empty;
            _removeProgress = 1.0;
            RebuildRows();
            RefreshStyle();
        }

        private static void SetChildEnabled(AetherElement child, bool enabled)
        {
            if (child == null)
            {
                return;
            }
            child.SetEnabled(enabled);
            if (!enabled)
            {
                child.style.opacity = 1f;
            }
        }

        private RowView CreateRow(int itemIndex, string value, bool editing, bool leaving)
        {
            RowView view = new RowView();
            view.ItemIndex = itemIndex;
            view.Editing = editing;
            view.Leaving = leaving;
            VisualElement row = new VisualElement();
            row.name = leaving ? "aether-path-row-leaving" : "aether-path-row-" + itemIndex;
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.minHeight = ControlHeight;
            row.style.paddingLeft = RowPaddingLeft;
            row.style.paddingRight = RowPaddingRight;
            row.style.marginBottom = RowGap;
            row.style.flexShrink = 0f;
            view.Row = row;

            Label indexLabel = new Label((itemIndex + 1).ToString(CultureInfo.InvariantCulture));
            indexLabel.name = "aether-path-index";
            indexLabel.pickingMode = PickingMode.Ignore;
            indexLabel.style.width = IndexWidth;
            indexLabel.style.height = IndexHeight;
            indexLabel.style.minWidth = IndexWidth;
            indexLabel.style.marginRight = 12;
            indexLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            indexLabel.style.flexShrink = 0f;
            row.Add(indexLabel);
            view.IndexLabel = indexLabel;

            if (leaving)
            {
                Label leavingValue = new Label(value ?? string.Empty);
                leavingValue.name = "aether-path-value";
                leavingValue.pickingMode = PickingMode.Ignore;
                leavingValue.style.flexGrow = 1f;
                leavingValue.style.flexShrink = 1f;
                leavingValue.style.whiteSpace = WhiteSpace.NoWrap;
                leavingValue.style.overflow = Overflow.Hidden;
                row.Add(leavingValue);
                view.ValueLabel = leavingValue;
                return view;
            }

            if (editing)
            {
                AetherTextField field = new AetherTextField(_editPlaceholder, Theme);
                field.name = "aether-path-edit-input";
                field.style.flexGrow = 1f;
                field.style.flexShrink = 1f;
                field.style.marginRight = AdderGap;
                field.SetValueWithoutNotify(_editBuffer);
                field.Invalid = _editInvalid;
                int captured = itemIndex;
                field.ValueChanged += next =>
                {
                    if (_editingIndex == captured)
                    {
                        _editBuffer = next ?? string.Empty;
                        _editInvalid = false;
                        if (_editField != null)
                        {
                            _editField.Invalid = false;
                        }
                    }
                };
                field.Submitted += next =>
                {
                    if (_editingIndex == captured)
                    {
                        _editBuffer = next ?? string.Empty;
                        CommitEdit();
                    }
                };
                field.RegisterCallback<KeyDownEvent>(evt =>
                {
                    if (evt.keyCode == KeyCode.Escape && _editingIndex == captured)
                    {
                        CancelEdit();
                        evt.StopPropagation();
                    }
                });
                row.Add(field);
                view.EditField = field;

                AetherButton save = new AetherButton(_saveLabel, AetherButtonVariant.Primary, Theme);
                save.name = "aether-path-save";
                save.style.marginRight = RowGap;
                save.Clicked += button =>
                {
                    if (_editingIndex == captured)
                    {
                        CommitEdit();
                    }
                };
                row.Add(save);
                view.SaveButton = save;

                AetherButton cancel = new AetherButton(_cancelLabel, AetherButtonVariant.Secondary, Theme);
                cancel.name = "aether-path-cancel";
                cancel.Clicked += button =>
                {
                    if (_editingIndex == captured)
                    {
                        CancelEdit();
                    }
                };
                row.Add(cancel);
                view.CancelButton = cancel;
                return view;
            }

            Label valueLabel = new Label(value ?? string.Empty);
            valueLabel.name = "aether-path-value";
            valueLabel.pickingMode = PickingMode.Ignore;
            valueLabel.style.flexGrow = 1f;
            valueLabel.style.flexShrink = 1f;
            valueLabel.style.marginRight = AdderGap;
            valueLabel.style.whiteSpace = WhiteSpace.NoWrap;
            valueLabel.style.overflow = Overflow.Hidden;
            row.Add(valueLabel);
            view.ValueLabel = valueLabel;

            int rowIndex = itemIndex;
            AetherButton edit = new AetherButton(_editLabel, AetherButtonVariant.Ghost, Theme);
            edit.name = "aether-path-edit-" + itemIndex;
            edit.style.marginRight = RowGap;
            edit.Clicked += button =>
            {
                if (enabledSelf)
                {
                    StartEdit(rowIndex);
                }
            };
            row.Add(edit);
            view.EditButton = edit;

            AetherButton remove = new AetherButton(_removeLabel, AetherButtonVariant.Ghost, Theme);
            remove.name = "aether-path-remove-" + itemIndex;
            remove.Clicked += button =>
            {
                if (enabledSelf)
                {
                    RemoveItem(rowIndex);
                }
            };
            row.Add(remove);
            view.RemoveButton = remove;
            return view;
        }

        private void RebuildRows()
        {
            _listContainer.Clear();
            _rowViews.Clear();
            _editField = null;
            _saveButton = null;
            _cancelButton = null;
            _leavingView = null;

            for (int i = 0; i < _items.Count; i++)
            {
                bool editing = i == _editingIndex;
                RowView view = CreateRow(i, _items[i], editing, false);
                if (editing)
                {
                    _editField = view.EditField;
                    _saveButton = view.SaveButton;
                    _cancelButton = view.CancelButton;
                }
                _rowViews.Add(view);
                _listContainer.Add(view.Row);
            }

            if (_removing)
            {
                RowView leaving = CreateRow(_removingIndex, _removingValue, false, true);
                _leavingView = leaving;
                int insertAt = Mathf.Clamp(_removingIndex, 0, _listContainer.childCount);
                _listContainer.Insert(insertAt, leaving.Row);
            }
            ApplyRowStyles();
        }

        private void ApplyRowStyles()
        {
            AetherSurfaceResolution resolution = ResolvedSurface;
            Color primary = ResolveColor(AetherColorRole.Primary);
            Color soft = ResolveColor(AetherColorRole.Soft);
            Color mist = ResolveColor(AetherColorRole.Mist);
            Color rowFill = AetherColor.WithAlpha(soft, resolution.SoftOpacity);
            Color indexFill = AetherColor.WithAlpha(mist, 0.55f * resolution.SoftOpacity);
            Color editFill = AetherStyle.Over(rowFill, primary, 0.10f * Mathf.Clamp01((float)_editProgress));
            RowFillColor = rowFill;
            EditingRowFillColor = AetherStyle.Over(rowFill, primary, 0.10f);
            IndexFillColor = indexFill;

            RowRadiusPx = ResolveRadius(AetherRadiusShape.Control);
            IndexRadiusPx = ResolveRadius(AetherRadiusShape.Micro);
            bool enabled = enabledSelf;

            for (int i = 0; i < _rowViews.Count; i++)
            {
                RowView view = _rowViews[i];
                view.Row.style.backgroundColor = view.Editing ? editFill : rowFill;
                view.Row.style.paddingLeft = RowPaddingLeft;
                view.Row.style.paddingRight = RowPaddingRight;
                view.Row.style.marginBottom = RowGap;
                view.Row.style.minHeight = ControlHeight;
                AetherStyle.SetRadius(view.Row, RowRadiusPx);
                AetherStyle.SetBorderless(view.Row);

                float enter = 1f;
                if (!view.Editing && view.ItemIndex == _enteringIndex)
                {
                    enter = Mathf.Clamp01((float)_enterProgress);
                }
                view.Row.style.opacity = enter;
                view.Row.style.translate = new Translate(0f, (1f - enter) * TransitionRise);

                view.IndexLabel.text = (view.ItemIndex + 1).ToString(CultureInfo.InvariantCulture);
                view.IndexLabel.style.backgroundColor = indexFill;
                view.IndexLabel.style.width = IndexWidth;
                view.IndexLabel.style.height = IndexHeight;
                view.IndexLabel.style.marginRight = 12;
                view.IndexLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
                AetherStyle.SetRadius(view.IndexLabel, IndexRadiusPx);
                AetherStyle.SetBorderless(view.IndexLabel);
                AetherStyle.ApplyText(view.IndexLabel, ResolveTypography(AetherTypographyRole.Caption), MutedColor);
                view.IndexLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
                view.IndexLabel.style.width = IndexWidth;
                view.IndexLabel.style.height = IndexHeight;
                view.IndexLabel.style.unityTextAlign = TextAnchor.MiddleCenter;

                if (view.Editing)
                {
                    if (view.EditField != null)
                    {
                        view.EditField.Placeholder = _editPlaceholder;
                        view.EditField.Invalid = _editInvalid;
                        SetChildEnabled(view.EditField, enabled);
                        view.EditField.style.flexGrow = 1f;
                        view.EditField.style.marginRight = AdderGap;
                    }
                    if (view.SaveButton != null)
                    {
                        view.SaveButton.Text = _saveLabel;
                        view.SaveButton.style.marginRight = RowGap;
                        SetChildEnabled(view.SaveButton, enabled);
                    }
                    if (view.CancelButton != null)
                    {
                        view.CancelButton.Text = _cancelLabel;
                        SetChildEnabled(view.CancelButton, enabled);
                    }
                }
                else
                {
                    if (view.ValueLabel != null)
                    {
                        view.ValueLabel.text = view.ItemIndex >= 0 && view.ItemIndex < _items.Count
                            ? _items[view.ItemIndex]
                            : string.Empty;
                        AetherStyle.ApplyText(view.ValueLabel, ResolveTypography(AetherTypographyRole.Control), TextColor);
                        view.ValueLabel.style.fontSize = ValueFontSize;
                        view.ValueLabel.style.whiteSpace = WhiteSpace.NoWrap;
                        view.ValueLabel.style.overflow = Overflow.Hidden;
                        view.ValueLabel.style.flexGrow = 1f;
                        view.ValueLabel.style.marginRight = AdderGap;
                    }
                    if (view.EditButton != null)
                    {
                        view.EditButton.Text = _editLabel;
                        view.EditButton.style.marginRight = RowGap;
                        SetChildEnabled(view.EditButton, enabled);
                    }
                    if (view.RemoveButton != null)
                    {
                        view.RemoveButton.Text = _removeLabel;
                        SetChildEnabled(view.RemoveButton, enabled);
                    }
                }
            }

            if (_leavingView != null)
            {
                float leave = Mathf.Clamp01((float)_removeProgress);
                _leavingView.Row.style.backgroundColor = rowFill;
                _leavingView.Row.style.opacity = 1f - leave;
                _leavingView.Row.style.translate = new Translate(0f, -TransitionRise * leave);
                AetherStyle.SetRadius(_leavingView.Row, RowRadiusPx);
                AetherStyle.SetBorderless(_leavingView.Row);
                _leavingView.IndexLabel.text = (_removingIndex + 1).ToString(CultureInfo.InvariantCulture);
                _leavingView.IndexLabel.style.backgroundColor = indexFill;
                _leavingView.IndexLabel.style.width = IndexWidth;
                _leavingView.IndexLabel.style.height = IndexHeight;
                _leavingView.IndexLabel.style.marginRight = 12;
                _leavingView.IndexLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
                AetherStyle.SetRadius(_leavingView.IndexLabel, IndexRadiusPx);
                AetherStyle.SetBorderless(_leavingView.IndexLabel);
                AetherStyle.ApplyText(_leavingView.IndexLabel, ResolveTypography(AetherTypographyRole.Caption), MutedColor);
                _leavingView.IndexLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
                _leavingView.IndexLabel.style.width = IndexWidth;
                _leavingView.IndexLabel.style.height = IndexHeight;
                _leavingView.IndexLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
                if (_leavingView.ValueLabel != null)
                {
                    _leavingView.ValueLabel.text = _removingValue;
                    AetherStyle.ApplyText(_leavingView.ValueLabel, ResolveTypography(AetherTypographyRole.Control), MutedColor);
                    _leavingView.ValueLabel.style.fontSize = ValueFontSize;
                    _leavingView.ValueLabel.style.whiteSpace = WhiteSpace.NoWrap;
                    _leavingView.ValueLabel.style.flexGrow = 1f;
                }
            }
        }

        private void UpdateErrorVisual()
        {
            if (_errorLabel == null)
            {
                return;
            }
            bool show = _errorVisible && !string.IsNullOrEmpty(_errorMessage);
            _errorLabel.text = _errorMessage;
            _errorLabel.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
            float progress = Mathf.Clamp01((float)_errorProgress);
            _errorLabel.style.opacity = progress;
            _errorLabel.style.translate = new Translate(0f, -(1f - progress) * TransitionRise);
            AetherStyle.ApplyText(_errorLabel, ResolveTypography(AetherTypographyRole.Caption), ErrorColor);
            _errorLabel.style.minHeight = ErrorHeight;
            _errorLabel.style.marginBottom = AdderGap;
        }

        private void UpdateAccessible()
        {
            AccessibleName = string.IsNullOrEmpty(_label) ? "Path list editor" : _label;
            string description = string.IsNullOrEmpty(_listLabel) ? "Aether path list editor" : _listLabel;
            description = description + ", " + _items.Count + " items";
            if (!string.IsNullOrEmpty(_statusMessage))
            {
                description = description + ", " + _statusMessage;
            }
            AccessibleDescription = description;
        }

        protected override void OnRefreshStyle()
        {
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            bool containerVisible = ContainerShellEnabled;
            ApplyBaseSurface(true);
            ContentBackgroundColor = containerVisible ? application.FillColor : Color.clear;

            TextColor = ResolveColor(AetherColorRole.Text);
            MutedColor = ResolveColor(AetherColorRole.Muted);
            ErrorColor = ResolveColor(AetherColorRole.Danger);

            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            int padding = CardPadding;
            style.paddingTop = padding;
            style.paddingBottom = padding;
            style.paddingLeft = padding;
            style.paddingRight = padding;

            _headerRow.style.flexDirection = FlexDirection.Row;
            _headerRow.style.alignItems = Align.Center;
            _headerRow.style.justifyContent = Justify.SpaceBetween;
            _headerRow.style.marginBottom = AdderGap;

            _headerLabel.text = _label;
            AetherStyle.ApplyText(_headerLabel, ResolveTypography(AetherTypographyRole.Control), TextColor);
            _headerLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _headerLabel.style.flexGrow = 1f;

            CountRadiusPx = ResolveRadius(AetherRadiusShape.Micro);
            Color indexFill = AetherColor.WithAlpha(ResolveColor(AetherColorRole.Mist), 0.55f * resolution.SoftOpacity);
            IndexFillColor = indexFill;
            _countPill.style.backgroundColor = indexFill;
            _countPill.style.height = HeaderHeight;
            _countPill.style.minHeight = HeaderHeight;
            _countPill.style.paddingLeft = CountPaddingHorizontal;
            _countPill.style.paddingRight = CountPaddingHorizontal;
            AetherStyle.SetRadius(_countPill, CountRadiusPx);
            AetherStyle.SetBorderless(_countPill);
            _countLabel.text = CountText;
            AetherStyle.ApplyText(_countLabel, ResolveTypography(AetherTypographyRole.Caption), MutedColor);
            _countLabel.style.unityFontStyleAndWeight = FontStyle.Bold;

            _adderRow.style.flexDirection = FlexDirection.Row;
            _adderRow.style.alignItems = Align.Center;
            _adderRow.style.marginBottom = AdderGap;

            _addField.Placeholder = _placeholder;
            _addField.style.flexGrow = 1f;
            _addField.style.marginRight = AdderGap;
            SetChildEnabled(_addField, enabledSelf);
            _addButton.Text = _addLabel;
            SetChildEnabled(_addButton, enabledSelf);

            ErrorColor = ResolveColor(AetherColorRole.Danger);
            UpdateErrorVisual();

            bool emptyVisible = IsEmptyStateVisible;
            _emptyElement.style.display = emptyVisible ? DisplayStyle.Flex : DisplayStyle.None;
            _emptyElement.style.paddingTop = EmptyPaddingVertical;
            _emptyElement.style.paddingBottom = EmptyPaddingVertical;
            _emptyElement.style.paddingLeft = EmptyPaddingHorizontal;
            _emptyElement.style.paddingRight = EmptyPaddingHorizontal;
            _emptyTitleLabel.text = _emptyTitle;
            AetherStyle.ApplyText(_emptyTitleLabel, ResolveTypography(AetherTypographyRole.Control), TextColor);
            _emptyTitleLabel.style.fontSize = EmptyTitleFontSize;
            _emptyTitleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _emptyTitleLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            _emptyDescLabel.text = _emptyDescription;
            AetherStyle.ApplyText(_emptyDescLabel, ResolveTypography(AetherTypographyRole.Caption), MutedColor);
            _emptyDescLabel.style.fontSize = EmptyDescriptionFontSize;
            _emptyDescLabel.style.marginTop = EmptyGap;
            _emptyDescLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            _emptyDescLabel.style.whiteSpace = WhiteSpace.Normal;

            RowRadiusPx = ResolveRadius(AetherRadiusShape.Control);
            IndexRadiusPx = ResolveRadius(AetherRadiusShape.Micro);
            ApplyRowStyles();

            UpdateAccessible();
            _countLabel.text = CountText;
        }
    }
}
