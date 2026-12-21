// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// One row in an AetherMenu: focusable, hover/highlight/selected/disabled states, a
    /// selected accent bar and an inside L focus highlight. Disabled rows use the shared
    /// 0.55 opacity and ignore activation.
    /// </summary>
    public sealed class AetherMenuItem : VisualElement
    {
        private readonly AetherMenu _owner;
        private readonly Label _label;
        private readonly VisualElement _bar;
        private readonly AetherFocusRingElement _focusRing;
        private string _text = string.Empty;

        public int Index { get; internal set; }
        public bool IsSelected { get; internal set; }
        public bool IsHovered { get; internal set; }
        public bool IsHighlighted { get; internal set; }
        public bool IsDisabled { get; internal set; }
        public bool ShowFocusRing { get; internal set; }

        public string Text
        {
            get { return _text; }
            internal set { _text = value ?? string.Empty; }
        }

        public string AccessibleName { get; internal set; }
        public string AccessibleDescription { get; internal set; }
        public string AccessibleRole { get; private set; }
        public Label LabelElement
        {
            get { return _label; }
        }
        public VisualElement SelectionBarElement
        {
            get { return _bar; }
        }
        public AetherFocusRingElement FocusRing
        {
            get { return _focusRing; }
        }
        public Color BackgroundColor { get; private set; }
        public Color TextColor { get; private set; }
        public int EffectiveRadiusPx { get; private set; }
        public bool IsFocusRingVisible
        {
            get { return _focusRing != null && _focusRing.FocusVisible; }
        }

        internal AetherMenuItem(AetherMenu owner, int index, string text)
        {
            _owner = owner;
            Index = index;
            _text = text ?? string.Empty;
            AccessibleRole = "menuitem";
            focusable = true;
            tabIndex = 0;
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.flexShrink = 0;
            style.position = Position.Relative;

            _bar = new VisualElement();
            _bar.name = "aether-menu-item-bar";
            _bar.pickingMode = PickingMode.Ignore;
            _bar.style.position = Position.Absolute;
            _bar.style.display = DisplayStyle.None;
            Add(_bar);

            _label = new Label(_text);
            _label.name = "aether-menu-item-label";
            _label.pickingMode = PickingMode.Ignore;
            _label.style.flexGrow = 1f;
            _label.style.flexShrink = 1f;
            _label.style.whiteSpace = WhiteSpace.NoWrap;
            _label.style.overflow = Overflow.Hidden;
            Add(_label);

            _focusRing = new AetherFocusRingElement(AetherFocusPlacement.Inside);
            _focusRing.name = AetherElement.FocusRingName;
            Add(_focusRing);

            RegisterCallback<PointerEnterEvent>(evt => _owner.HandleItemPointerEnter(this));
            RegisterCallback<PointerLeaveEvent>(evt => _owner.HandleItemPointerLeave(this));
            RegisterCallback<ClickEvent>(evt => _owner.HandleItemClick(this));
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (_owner.HandleItemKey(this, evt.keyCode))
                {
                    evt.StopPropagation();
                }
            });
            RegisterCallback<FocusInEvent>(evt =>
            {
                if (!IsDisabled)
                {
                    _owner.HandleItemFocus(this);
                }
            });
        }

        public void SetShowFocusRing(bool show)
        {
            _owner.SetItemShowFocusRing(this, show);
        }

        public void SetHovered(bool hovered)
        {
            _owner.SetItemHovered(this, hovered);
        }

        public void SetHighlighted(bool highlighted)
        {
            _owner.SetItemHighlighted(this, highlighted);
        }

        public void SetDisabled(bool disabled)
        {
            _owner.SetItemDisabled(this, disabled);
        }

        public void Activate()
        {
            _owner.HandleItemClick(this);
        }

        internal void ApplyVisual(bool selected, bool highlighted, bool hovered, bool disabled, bool showRing)
        {
            IsSelected = selected;
            IsHighlighted = highlighted;
            IsHovered = hovered && !disabled;
            IsDisabled = disabled;
            ShowFocusRing = showRing && !disabled;

            AccessibleName = _text;
            AccessibleDescription = IsDisabled ? "Disabled" : (IsSelected ? "Selected" : "");

            int rowHeight = _owner.ItemRowHeight;
            int radius = _owner.ItemRadiusPx;
            style.height = rowHeight;
            style.minHeight = rowHeight;
            style.maxHeight = rowHeight;
            style.marginTop = 0;
            style.marginBottom = 0;
            style.paddingLeft = _owner.ItemLeftInsetPx;
            style.paddingRight = AetherMenu.ItemRightPadding;
            style.paddingTop = 0;
            style.paddingBottom = 0;
            style.opacity = IsDisabled ? AetherStyle.DisabledOpacity : 1f;
            focusable = !IsDisabled;
            tabIndex = IsDisabled ? -1 : 0;

            EffectiveRadiusPx = radius;
            AetherStyle.SetRadius(this, radius);
            AetherStyle.SetBorderless(this);

            bool active = IsHovered || IsHighlighted;
            Color fill = Color.clear;
            if (selected && active)
            {
                fill = AetherStyle.Over(
                    AetherColor.WithAlpha(_owner.ItemPrimaryColor, 0.10f),
                    _owner.ItemMistColor,
                    _owner.ItemHoverAlpha);
            }
            else if (active)
            {
                fill = AetherColor.WithAlpha(_owner.ItemMistColor, _owner.ItemHoverAlpha);
            }
            else if (selected)
            {
                fill = AetherColor.WithAlpha(_owner.ItemPrimaryColor, 0.10f);
            }
            BackgroundColor = fill;
            style.backgroundColor = fill;

            Color textColor;
            if (IsDisabled)
            {
                textColor = _owner.ItemMutedColor;
            }
            else if (selected)
            {
                textColor = _owner.ItemPrimaryColor;
            }
            else if (active)
            {
                textColor = _owner.ItemAccentColor;
            }
            else
            {
                textColor = _owner.ItemTextColor;
            }
            TextColor = textColor;

            _label.text = _text;
            AetherStyle.ApplyText(_label, AetherTypographyRoles.Spec(AetherTypographyRole.Control), textColor);
            _label.style.unityFontStyleAndWeight = selected ? FontStyle.Bold : FontStyle.Normal;
            _label.style.marginLeft = 0;
            _label.style.marginRight = 0;

            AetherStyle.SetBorderless(_bar);
            AetherStyle.SetRadius(_bar, _owner.ItemBarWidth * 0.5f);
            _bar.style.width = _owner.ItemBarWidth;
            _bar.style.height = _owner.ItemBarHeight;
            _bar.style.left = _owner.ItemBarInset;
            _bar.style.top = Mathf.Max(0, (rowHeight - _owner.ItemBarHeight) / 2);
            _bar.style.backgroundColor = _owner.ItemPrimaryColor;
            _bar.style.display = selected ? DisplayStyle.Flex : DisplayStyle.None;

            _focusRing.SetFocus(
                ShowFocusRing && _owner.enabledSelf,
                _owner.ItemFocusAccent,
                _owner.ItemHighContrast,
                _owner.ItemTextColor,
                radius,
                _owner.ItemReducedMotion);
        }
    }

    /// <summary>
    /// Floating menu overlay with its own surface independent of ContainerMode (PANEL/control
    /// radius, Mist/Peach wash, soft fill, no border or inner shadow). Supports items with
    /// disabled states, selected accent bar, hover and keyboard highlight skipping disabled
    /// rows with wrapping, Home/End, Enter/Space activation, Escape close and outside-click
    /// close; maximum height windows the visible rows around the active item. Open/close uses
    /// host-driven OpenProgress with the 0.98 scale and -4 px offset, zeroed by reduced motion.
    /// UI Toolkit limitations: no backdrop blur (resolved fill with blur 0 and
    /// BackdropBlurFallbackActive) and no CSS box-shadow.
    /// </summary>
    public sealed class AetherMenu : AetherElement
    {
        public const int DefaultMinWidth = 192;
        public const int DefaultRowHeight = 36;
        public const int DefaultPadding = 6;
        public const int DefaultMaxHeight = 320;
        public const int ItemLeftInset = 20;
        public const int ItemRightPadding = 12;
        public const int SelectedBarInset = 4;
        public const int SelectedBarWidth = 3;
        public const int SelectedBarHeight = 24;
        public const float SelectedRowTintAlpha = 0.10f;
        public const float HoverOverlayScale = 1.5f;
        public const float ClosedScaleStart = 0.98f;
        public const float ClosedOffsetY = 4f;

        private readonly List<AetherMenuItem> _items = new List<AetherMenuItem>();
        private int _selectedIndex = -1;
        private int _highlightedIndex = -1;
        private int _hoveredIndex = -1;
        private bool _isOpen;
        private float _progress;
        private bool _showFocusRing;
        private bool _closeOnOutsideClick = true;
        private bool _closeOnEscape = true;
        private int _minWidth = DefaultMinWidth;
        private int _rowHeight = DefaultRowHeight;
        private int _padding = DefaultPadding;
        private int _maxHeight = DefaultMaxHeight;
        private VisualElement _panelRoot;

        public AetherMenu(AetherTheme theme = null)
            : base(theme)
        {
            focusable = true;
            tabIndex = 0;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.overflow = Overflow.Hidden;
            style.display = DisplayStyle.None;

            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (HandleKeyDown(evt.keyCode))
                {
                    evt.StopPropagation();
                }
            });
            RegisterCallback<AttachToPanelEvent>(evt => AttachPanelHook());
            RegisterCallback<DetachFromPanelEvent>(evt => DetachPanelHook());

            UpdateAccessible();
            RefreshStyle();
        }

        public event Action<bool> OpenedChanged;
        public event Action<int, AetherMenuItem> SelectionChanged;
        public event Action<AetherMenuItem> ItemActivated;

        public IReadOnlyList<AetherMenuItem> Items
        {
            get { return _items; }
        }

        public int ItemCount
        {
            get { return _items.Count; }
        }

        public int SelectedIndex
        {
            get { return _selectedIndex; }
        }

        public AetherMenuItem SelectedItem
        {
            get { return ItemAt(_selectedIndex); }
        }

        public string SelectedLabel
        {
            get
            {
                AetherMenuItem item = SelectedItem;
                return item != null ? item.Text : string.Empty;
            }
        }

        public int HighlightedIndex
        {
            get { return _highlightedIndex; }
        }

        public int HoveredIndex
        {
            get { return _hoveredIndex; }
        }

        public bool IsOpen
        {
            get { return _isOpen; }
        }

        public float OpenProgress
        {
            get { return _progress; }
        }

        public bool ShowFocusRing
        {
            get { return _showFocusRing; }
        }

        public bool CloseOnOutsideClick
        {
            get { return _closeOnOutsideClick; }
            set
            {
                _closeOnOutsideClick = value;
                if (_closeOnOutsideClick)
                {
                    AttachPanelHook();
                }
                else
                {
                    DetachPanelHook();
                }
            }
        }

        public bool CloseOnEscape
        {
            get { return _closeOnEscape; }
            set { _closeOnEscape = value; }
        }

        public int MinWidth
        {
            get { return _minWidth; }
            set
            {
                _minWidth = Mathf.Max(1, value);
                RefreshStyle();
            }
        }

        public int RowHeight
        {
            get { return _rowHeight; }
            set
            {
                _rowHeight = Mathf.Max(1, value);
                RefreshStyle();
            }
        }

        public int Padding
        {
            get { return _padding; }
            set
            {
                _padding = Mathf.Max(0, value);
                RefreshStyle();
            }
        }

        public int MaxHeight
        {
            get { return _maxHeight; }
            set
            {
                _maxHeight = Mathf.Max(1, value);
                RefreshStyle();
            }
        }

        public int MaxVisibleRows { get; private set; }
        public int VisibleRowCount { get; private set; }
        public int VisibleStartRow { get; private set; }
        public string AccessibleRole { get; private set; }
        public Color MenuFillColor { get; private set; }
        public int EffectiveRadiusPx { get; private set; }
        public int EffectiveTransitionMs
        {
            get { return TransitionDurationMs; }
        }
        public int EnterOffsetPx { get; private set; }
        public float ScaleFactor { get; private set; }
        public bool ContainerIndependent
        {
            get { return true; }
        }

        internal int ItemRowHeight
        {
            get { return _rowHeight; }
        }
        internal int ItemRadiusPx
        {
            get { return Mathf.Min(ResolveRadius(AetherRadiusShape.Micro), _rowHeight / 2); }
        }
        internal int ItemBarWidth
        {
            get { return SelectedBarWidth; }
        }
        internal int ItemBarHeight
        {
            get { return SelectedBarHeight; }
        }
        internal int ItemBarInset
        {
            get { return SelectedBarInset; }
        }
        internal int ItemLeftInsetPx
        {
            get { return ItemLeftInset; }
        }
        internal int ItemRightPaddingValue
        {
            get { return ItemRightPadding; }
        }
        internal Color ItemPrimaryColor { get; private set; }
        internal Color ItemAccentColor { get; private set; }
        internal Color ItemMutedColor { get; private set; }
        internal Color ItemTextColor { get; private set; }
        internal Color ItemMistColor { get; private set; }
        internal Color ItemFocusAccent { get; private set; }
        internal float ItemHoverAlpha { get; private set; }
        internal bool ItemHighContrast { get; private set; }
        internal bool ItemReducedMotion { get; private set; }

        public AetherMenuItem AddItem(string label, bool disabled = false)
        {
            AetherMenuItem item = new AetherMenuItem(this, _items.Count, label ?? string.Empty);
            item.IsDisabled = disabled;
            item.style.marginLeft = 0;
            _items.Add(item);
            Add(item);
            RefreshStyle();
            return item;
        }

        public AetherMenuItem AddDisabledItem(string label)
        {
            return AddItem(label, true);
        }

        public AetherMenuItem ItemAt(int index)
        {
            return index >= 0 && index < _items.Count ? _items[index] : null;
        }

        public string ItemLabel(int index)
        {
            AetherMenuItem item = ItemAt(index);
            return item != null ? item.Text : string.Empty;
        }

        public bool IsItemDisabled(int index)
        {
            AetherMenuItem item = ItemAt(index);
            return item != null && item.IsDisabled;
        }

        public void ClearItems()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i] != null)
                {
                    _items[i].RemoveFromHierarchy();
                }
            }
            _items.Clear();
            _selectedIndex = -1;
            _highlightedIndex = -1;
            _hoveredIndex = -1;
            RefreshStyle();
        }

        public void Show()
        {
            SetOpen(true);
        }

        public void Open()
        {
            SetOpen(true);
        }

        public void Hide()
        {
            SetOpen(false);
        }

        public void Close()
        {
            SetOpen(false);
        }

        public void SetOpen(bool open)
        {
            if (open && !enabledSelf)
            {
                return;
            }
            if (_isOpen == open)
            {
                if (open && _progress < 1f)
                {
                    _progress = 1f;
                    RefreshStyle();
                }
                return;
            }
            _isOpen = open;
            _progress = open ? 1f : 0f;
            RefreshStyle();
            if (open && panel != null)
            {
                Focus();
            }
            if (OpenedChanged != null)
            {
                OpenedChanged(_isOpen);
            }
        }

        public void ToggleOpen()
        {
            if (!enabledSelf)
            {
                return;
            }
            SetOpen(!_isOpen);
        }

        public void SetOpenProgress(float progress)
        {
            _progress = Mathf.Clamp01(progress);
            RefreshStyle();
        }

        public bool SetHighlightedIndex(int index)
        {
            if (index < 0 || index >= _items.Count || _items[index].IsDisabled)
            {
                _highlightedIndex = -1;
                RefreshStyle();
                return false;
            }
            _highlightedIndex = index;
            RefreshStyle();
            return true;
        }

        public bool HighlightFirst()
        {
            if (!enabledSelf)
            {
                return false;
            }
            for (int i = 0; i < _items.Count; i++)
            {
                if (!_items[i].IsDisabled)
                {
                    _highlightedIndex = i;
                    RefreshStyle();
                    return true;
                }
            }
            return false;
        }

        public bool HighlightLast()
        {
            if (!enabledSelf)
            {
                return false;
            }
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                if (!_items[i].IsDisabled)
                {
                    _highlightedIndex = i;
                    RefreshStyle();
                    return true;
                }
            }
            return false;
        }

        public bool MoveHighlight(int delta)
        {
            if (!enabledSelf || _items.Count == 0 || delta == 0)
            {
                return false;
            }
            int step = delta < 0 ? -1 : 1;
            int count = Mathf.Abs(delta);
            int idx = _highlightedIndex;
            if (idx < 0 || idx >= _items.Count)
            {
                if (_selectedIndex >= 0 && _selectedIndex < _items.Count)
                {
                    idx = _selectedIndex;
                }
                else
                {
                    idx = step > 0 ? -1 : _items.Count;
                }
            }
            int n = _items.Count;
            bool moved = false;
            for (int move = 0; move < count; move++)
            {
                for (int tries = 0; tries < n; tries++)
                {
                    idx = (idx + step + n) % n;
                    if (!_items[idx].IsDisabled)
                    {
                        _highlightedIndex = idx;
                        moved = true;
                        RefreshStyle();
                        return true;
                    }
                }
            }
            return moved;
        }

        public void SetHoveredIndex(int index)
        {
            if (index >= 0 && index < _items.Count && !_items[index].IsDisabled)
            {
                _hoveredIndex = index;
            }
            else
            {
                _hoveredIndex = -1;
            }
            RefreshStyle();
        }

        public bool Select(int index)
        {
            return Select(index, true);
        }

        public bool Select(int index, bool notify)
        {
            if (!enabledSelf || index < 0 || index >= _items.Count || _items[index].IsDisabled)
            {
                return false;
            }
            bool changed = _selectedIndex != index;
            _selectedIndex = index;
            RefreshStyle();
            if (changed && notify && SelectionChanged != null)
            {
                SelectionChanged(_selectedIndex, _items[_selectedIndex]);
            }
            return true;
        }

        public void ClearSelection()
        {
            _selectedIndex = -1;
            RefreshStyle();
        }

        public bool ActivateHighlighted()
        {
            if (_highlightedIndex < 0 || _highlightedIndex >= _items.Count)
            {
                return false;
            }
            return Activate(_highlightedIndex);
        }

        public bool Activate(int index)
        {
            if (!enabledSelf || index < 0 || index >= _items.Count || _items[index].IsDisabled)
            {
                return false;
            }
            AetherMenuItem item = _items[index];
            Select(index, true);
            Close();
            if (ItemActivated != null)
            {
                ItemActivated(item);
            }
            return true;
        }

        public void SetShowFocusRing(bool show)
        {
            _showFocusRing = show && enabledSelf;
            RefreshStyle();
        }

        public bool HandleKeyDown(KeyCode keyCode)
        {
            if (!enabledSelf || !_isOpen)
            {
                return false;
            }
            switch (keyCode)
            {
                case KeyCode.DownArrow:
                    MoveHighlight(1);
                    return true;
                case KeyCode.UpArrow:
                    MoveHighlight(-1);
                    return true;
                case KeyCode.Home:
                    HighlightFirst();
                    return true;
                case KeyCode.End:
                    HighlightLast();
                    return true;
                case KeyCode.Return:
                case KeyCode.KeypadEnter:
                case KeyCode.Space:
                    ActivateHighlighted();
                    return true;
                case KeyCode.Escape:
                    if (_closeOnEscape)
                    {
                        Close();
                        return true;
                    }
                    return false;
                default:
                    return false;
            }
        }

        public bool HandleClickOutside()
        {
            if (!_isOpen || !_closeOnOutsideClick)
            {
                return false;
            }
            Close();
            return true;
        }

        protected override void ClearInteractionState()
        {
            _hoveredIndex = -1;
            _highlightedIndex = -1;
            _showFocusRing = false;
            if (_isOpen)
            {
                _isOpen = false;
                _progress = 0f;
            }
            RefreshStyle();
        }

        internal void HandleItemPointerEnter(AetherMenuItem item)
        {
            if (!enabledSelf || item == null)
            {
                return;
            }
            SetHoveredIndex(item.Index);
        }

        internal void HandleItemPointerLeave(AetherMenuItem item)
        {
            if (item == null)
            {
                return;
            }
            if (_hoveredIndex == item.Index)
            {
                _hoveredIndex = -1;
                RefreshStyle();
            }
        }

        internal void HandleItemClick(AetherMenuItem item)
        {
            if (!enabledSelf || item == null || item.IsDisabled)
            {
                return;
            }
            Activate(item.Index);
        }

        internal void HandleItemFocus(AetherMenuItem item)
        {
            if (!enabledSelf || item == null || item.IsDisabled)
            {
                return;
            }
            if (_highlightedIndex != item.Index)
            {
                _highlightedIndex = item.Index;
                RefreshStyle();
            }
        }

        internal bool HandleItemKey(AetherMenuItem item, KeyCode keyCode)
        {
            if (!enabledSelf || !_isOpen)
            {
                return false;
            }
            return HandleKeyDown(keyCode);
        }

        internal void SetItemShowFocusRing(AetherMenuItem item, bool show)
        {
            if (item == null)
            {
                return;
            }
            if (show)
            {
                _highlightedIndex = item.Index;
                _showFocusRing = true;
            }
            else if (_highlightedIndex == item.Index)
            {
                _showFocusRing = false;
            }
            RefreshStyle();
        }

        internal void SetItemHovered(AetherMenuItem item, bool hovered)
        {
            if (item != null)
            {
                SetHoveredIndex(hovered ? item.Index : -1);
            }
        }

        internal void SetItemHighlighted(AetherMenuItem item, bool highlighted)
        {
            if (item == null)
            {
                return;
            }
            if (highlighted)
            {
                SetHighlightedIndex(item.Index);
            }
            else if (_highlightedIndex == item.Index)
            {
                _highlightedIndex = -1;
                RefreshStyle();
            }
        }

        internal void SetItemDisabled(AetherMenuItem item, bool disabled)
        {
            if (item == null)
            {
                return;
            }
            item.IsDisabled = disabled;
            RefreshStyle();
        }

        private void AttachPanelHook()
        {
            if (!_closeOnOutsideClick || panel == null || _panelRoot != null)
            {
                return;
            }
            _panelRoot = panel.visualTree;
            _panelRoot.RegisterCallback<PointerDownEvent>(OnPanelPointerDown, TrickleDown.TrickleDown);
        }

        private void DetachPanelHook()
        {
            if (_panelRoot == null)
            {
                return;
            }
            _panelRoot.UnregisterCallback<PointerDownEvent>(OnPanelPointerDown, TrickleDown.TrickleDown);
            _panelRoot = null;
        }

        private void OnPanelPointerDown(PointerDownEvent evt)
        {
            if (!enabledSelf || !_isOpen || !_closeOnOutsideClick)
            {
                return;
            }
            VisualElement target = evt.target as VisualElement;
            if (target != null && (target == this || Contains(target)))
            {
                return;
            }
            HandleClickOutside();
        }

        private void UpdateAccessible()
        {
            AccessibleRole = "menu";
            SetAccessibleText("Menu", "Aether menu");
        }

        private int FocusIndexForScroll()
        {
            if (_highlightedIndex >= 0 && _highlightedIndex < _items.Count)
            {
                return _highlightedIndex;
            }
            if (_selectedIndex >= 0 && _selectedIndex < _items.Count)
            {
                return _selectedIndex;
            }
            if (_hoveredIndex >= 0 && _hoveredIndex < _items.Count)
            {
                return _hoveredIndex;
            }
            return 0;
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();

            float progress = _isOpen ? Mathf.Clamp01(_progress) : 0f;
            style.display = _isOpen && progress > 0f ? DisplayStyle.Flex : DisplayStyle.None;
            style.opacity = (enabledSelf ? 1f : AetherStyle.DisabledOpacity) * (_isOpen ? progress : 1f);

            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.paddingTop = _padding;
            style.paddingBottom = _padding;
            style.paddingLeft = _padding;
            style.paddingRight = _padding;
            style.minWidth = _minWidth;
            style.maxHeight = _maxHeight;
            style.overflow = Overflow.Hidden;

            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            Color fill = application.FillColor;
            int radius = ResolveRadius(AetherRadiusShape.Control);
            MenuFillColor = fill;
            EffectiveRadiusPx = radius;
            ApplySurfaceVisual(
                fill,
                radius,
                true,
                ResolveColor(AetherColorRole.Mist),
                ResolveColor(AetherColorRole.Peach),
                true);
            ApplyTransitionsTo(this);

            EnterOffsetPx = Mathf.RoundToInt(-(1f - progress) * ClosedOffsetY);
            ScaleFactor = Mathf.Lerp(ClosedScaleStart, 1f, progress);
            style.top = EnterOffsetPx;
            style.scale = new Scale(new Vector2(ScaleFactor, ScaleFactor));

            ItemPrimaryColor = ResolveColor(AetherColorRole.Primary);
            ItemAccentColor = ResolveColor(AetherColorRole.Accent);
            ItemMutedColor = ResolveColor(AetherColorRole.Muted);
            ItemTextColor = ResolveColor(AetherColorRole.Text);
            ItemMistColor = ResolveColor(AetherColorRole.Mist);
            ItemFocusAccent = ItemPrimaryColor;
            ItemHoverAlpha = Mathf.Min(1f, AetherStyle.HoverOverlayOpacity(resolution.SurfaceMode, ThemeMode) * HoverOverlayScale);
            ItemHighContrast = HighContrast;
            ItemReducedMotion = ReducedMotion;

            MaxVisibleRows = Mathf.Max(1, (_maxHeight - _padding * 2) / Mathf.Max(1, _rowHeight));
            VisibleRowCount = Mathf.Min(_items.Count, MaxVisibleRows);
            int start = 0;
            if (VisibleRowCount > 0 && _items.Count > 0)
            {
                int focus = FocusIndexForScroll();
                if (focus >= VisibleRowCount)
                {
                    start = focus - VisibleRowCount + 1;
                }
                if (start + VisibleRowCount > _items.Count)
                {
                    start = Mathf.Max(0, _items.Count - VisibleRowCount);
                }
            }
            VisibleStartRow = start;

            int bandEnd = start + VisibleRowCount;
            for (int i = 0; i < _items.Count; i++)
            {
                AetherMenuItem item = _items[i];
                item.Index = i;
                bool visible = i >= start && i < bandEnd;
                item.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
                bool selected = i == _selectedIndex;
                bool highlighted = i == _highlightedIndex;
                bool hovered = i == _hoveredIndex;
                bool showRing = _showFocusRing && highlighted;
                item.ApplyVisual(selected, highlighted, hovered, item.IsDisabled, showRing);
            }
        }
    }
}
