// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Single tab item: focusable, roving selection handled by AetherTabs, with a selected
    /// underline and an L focus highlight. Exposed for inspection and explicit test states.
    /// </summary>
    public sealed class AetherTabItem : VisualElement
    {
        private readonly AetherTabs _owner;
        private bool _pointerDown;
        private bool _keyboardFocus;
        private bool _showFocusRing;

        public int Index { get; internal set; }
        public bool IsSelected { get; internal set; }
        public bool IsHovered { get; internal set; }
        public string Text { get; internal set; }
        public string AccessibleDescription { get; set; }
        public Label LabelElement { get; private set; }
        public VisualElement UnderlineElement { get; private set; }
        public AetherFocusRingElement FocusRing { get; private set; }
        public Color AppliedBackgroundColor { get; internal set; }
        public Color TextColor { get; internal set; }

        public bool IsFocusRingVisible
        {
            get { return _showFocusRing || _keyboardFocus; }
        }

        public string AccessibleName
        {
            get { return Text ?? string.Empty; }
        }

        internal AetherTabItem(AetherTabs owner, int index, string text)
        {
            _owner = owner;
            Index = index;
            Text = text ?? string.Empty;
            focusable = true;
            tabIndex = 0;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Center;
            style.justifyContent = Justify.Center;
            style.position = Position.Relative;
            style.flexShrink = 0;

            LabelElement = new Label(Text);
            LabelElement.name = "aether-tab-label";
            LabelElement.pickingMode = PickingMode.Ignore;
            Add(LabelElement);

            UnderlineElement = new VisualElement();
            UnderlineElement.name = "aether-tab-underline";
            UnderlineElement.pickingMode = PickingMode.Ignore;
            UnderlineElement.style.width = 18;
            UnderlineElement.style.height = 3;
            UnderlineElement.style.marginTop = 2;
            UnderlineElement.style.flexShrink = 0;
            UnderlineElement.style.display = DisplayStyle.None;
            Add(UnderlineElement);

            FocusRing = new AetherFocusRingElement(AetherFocusPlacement.Inside);
            FocusRing.name = AetherElement.FocusRingName;
            Add(FocusRing);

            RegisterCallback<PointerEnterEvent>(evt => _owner.HandleTabPointerEnter(this));
            RegisterCallback<PointerLeaveEvent>(evt => _owner.HandleTabPointerLeave(this));
            RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button != 0)
                {
                    return;
                }
                _pointerDown = true;
                _keyboardFocus = false;
                if (panel != null)
                {
                    Focus();
                }
                _owner.HandleTabPointerDown(this);
            });
            RegisterCallback<PointerUpEvent>(evt =>
            {
                _pointerDown = false;
                _owner.HandleTabPointerUp(this);
            });
            RegisterCallback<ClickEvent>(evt => _owner.HandleTabClick(this));
            RegisterCallback<FocusInEvent>(evt =>
            {
                if (!_pointerDown)
                {
                    _keyboardFocus = true;
                    _owner.RefreshTabs();
                }
            });
            RegisterCallback<FocusOutEvent>(evt =>
            {
                _keyboardFocus = false;
                _owner.RefreshTabs();
            });
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (_owner.HandleTabKey(this, evt.keyCode))
                {
                    evt.StopPropagation();
                }
            });
        }

        public void SetShowFocusRing(bool show)
        {
            _showFocusRing = show;
            _owner.RefreshTabs();
        }

        public void SetHovered(bool hovered)
        {
            _owner.SetTabHovered(hovered ? Index : -1);
        }
    }

    /// <summary>
    /// Tab strip with an optional content host. The tab bar is a container surface that
    /// follows ContainerMode (OFF by default: no background/wash while keeping layout, radius
    /// and tab states); the selected tab always draws its own raised surface and accent
    /// underline. Left/Right/Home/End move selection; no border and no inner shadow.
    /// </summary>
    public sealed class AetherTabs : AetherElement
    {
        public const int TabBarPadding = 4;
        public const int TabBarGap = 4;
        public const int TabHorizontalPadding = 12;
        public const int TabMinWidth = 48;
        public const int ContentGap = 16;
        public const int UnderlineWidth = 18;
        public const int UnderlineHeight = 3;

        private readonly VisualElement _tabBar;
        private readonly AetherSurfaceWashElement _tabBarWash;
        private readonly VisualElement _contentContainer;
        private readonly List<AetherTabItem> _items = new List<AetherTabItem>();
        private readonly List<VisualElement> _contentElements = new List<VisualElement>();
        private int _selectedIndex = -1;
        private int _hoverIndex = -1;
        private int _pressedIndex = -1;
        private AetherOrientation _orientation = AetherOrientation.Horizontal;

        public AetherTabs(AetherTheme theme = null)
            : this(theme, AetherOrientation.Horizontal)
        {
        }

        public AetherTabs(AetherTheme theme, AetherOrientation orientation)
            : base(theme)
        {
            _orientation = orientation == AetherOrientation.Vertical
                ? AetherOrientation.Vertical
                : AetherOrientation.Horizontal;
            focusable = false;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;

            _tabBar = new VisualElement();
            _tabBar.name = "aether-tab-bar";
            _tabBar.style.flexDirection = FlexDirection.Row;
            _tabBar.style.alignItems = Align.Center;
            _tabBar.style.alignSelf = Align.Stretch;
            _tabBar.style.paddingTop = TabBarPadding;
            _tabBar.style.paddingBottom = TabBarPadding;
            _tabBar.style.paddingLeft = TabBarPadding;
            _tabBar.style.paddingRight = TabBarPadding;
            _tabBar.style.flexWrap = Wrap.Wrap;
            Add(_tabBar);

            _tabBarWash = new AetherSurfaceWashElement();
            _tabBarWash.name = "aether-tab-bar-wash";
            _tabBar.Add(_tabBarWash);
            _tabBarWash.SendToBack();

            _contentContainer = new VisualElement();
            _contentContainer.name = "aether-tabs-content";
            _contentContainer.style.flexDirection = FlexDirection.Column;
            _contentContainer.style.flexGrow = 1f;
            _contentContainer.style.marginTop = ContentGap;
            Add(_contentContainer);

            UpdateAccessible();
            RefreshStyle();
        }

        public AetherTabs(IEnumerable<string> labels, AetherTheme theme = null,
            AetherOrientation orientation = AetherOrientation.Horizontal)
            : this(theme, orientation)
        {
            if (labels != null)
            {
                foreach (string label in labels)
                {
                    AddTab(label);
                }
            }
        }

        public event System.Action<int> SelectionChanged;

        public AetherOrientation Orientation
        {
            get { return _orientation; }
            set
            {
                AetherOrientation next = value == AetherOrientation.Vertical
                    ? AetherOrientation.Vertical
                    : AetherOrientation.Horizontal;
                if (_orientation == next)
                {
                    return;
                }
                _orientation = next;
                RefreshStyle();
            }
        }

        public bool IsVertical
        {
            get { return _orientation == AetherOrientation.Vertical; }
        }

        public void SetOrientation(AetherOrientation orientation)
        {
            Orientation = orientation;
        }

        public void SetOrientationKey(string key)
        {
            Orientation = AetherOrientations.FromKey(key);
        }

        public IReadOnlyList<AetherTabItem> Items
        {
            get { return _items; }
        }

        public int TabCount
        {
            get { return _items.Count; }
        }

        public int SelectedIndex
        {
            get { return _selectedIndex; }
        }

        public AetherTabItem SelectedItem
        {
            get
            {
                if (_selectedIndex >= 0 && _selectedIndex < _items.Count)
                {
                    return _items[_selectedIndex];
                }
                return null;
            }
        }

        public VisualElement TabBarElement
        {
            get { return _tabBar; }
        }

        public VisualElement ContentContainer
        {
            get { return _contentContainer; }
        }

        public VisualElement SelectedContent
        {
            get
            {
                if (_selectedIndex >= 0 && _selectedIndex < _contentElements.Count)
                {
                    return _contentElements[_selectedIndex];
                }
                return null;
            }
        }

        public bool TabBarSurfaceVisible { get; private set; }
        public Color TabBarFillColor { get; private set; }
        public int TabBarRadiusPx { get; private set; }
        public int TabRadiusPx { get; private set; }
        public int TabHeightPx { get; private set; }
        public Color FocusAccent { get; private set; }
        public AetherSurfaceWashElement TabBarWash
        {
            get { return _tabBarWash; }
        }

        public int AddTab(string label, VisualElement content = null)
        {
            AetherTabItem item = new AetherTabItem(this, _items.Count, label ?? string.Empty);
            _items.Add(item);
            _contentElements.Add(content);
            _tabBar.Add(item);
            if (content != null)
            {
                _contentContainer.Add(content);
                content.style.display = DisplayStyle.None;
            }
            if (_selectedIndex < 0)
            {
                _selectedIndex = 0;
            }
            UpdateAccessible();
            RefreshStyle();
            return _items.Count - 1;
        }

        public string TabLabel(int index)
        {
            return index >= 0 && index < _items.Count ? _items[index].Text : string.Empty;
        }

        public void Select(int index)
        {
            Select(index, true);
        }

        public void Select(int index, bool notify)
        {
            if (index < 0 || index >= _items.Count)
            {
                return;
            }
            bool changed = _selectedIndex != index;
            _selectedIndex = index;
            UpdateAccessible();
            RefreshStyle();
            if (changed && notify && SelectionChanged != null)
            {
                SelectionChanged(_selectedIndex);
            }
        }

        public void SetTabHovered(int index)
        {
            _hoverIndex = index >= 0 && index < _items.Count ? index : -1;
            RefreshTabs();
        }

        public void ClearTabHover()
        {
            _hoverIndex = -1;
            _pressedIndex = -1;
            RefreshTabs();
        }

        public void SetShowFocusRing(int index, bool show)
        {
            if (index >= 0 && index < _items.Count)
            {
                _items[index].SetShowFocusRing(show);
            }
        }

        public void SelectNext()
        {
            if (_items.Count > 0)
            {
                Select((_selectedIndex + 1) % _items.Count, true);
            }
        }

        public void SelectPrevious()
        {
            if (_items.Count > 0)
            {
                int current = _selectedIndex < 0 ? 0 : _selectedIndex;
                Select((current - 1 + _items.Count) % _items.Count, true);
            }
        }

        public void SelectFirst()
        {
            if (_items.Count > 0)
            {
                Select(0, true);
            }
        }

        public void SelectLast()
        {
            if (_items.Count > 0)
            {
                Select(_items.Count - 1, true);
            }
        }

        public void RefreshTabs()
        {
            StyleTabBar();
            for (int i = 0; i < _items.Count; i++)
            {
                StyleTabItem(_items[i], i);
            }
        }

        internal void HandleTabPointerEnter(AetherTabItem item)
        {
            if (!enabledSelf)
            {
                return;
            }
            _hoverIndex = _items.IndexOf(item);
            RefreshTabs();
        }

        internal void HandleTabPointerLeave(AetherTabItem item)
        {
            if (_hoverIndex == _items.IndexOf(item))
            {
                _hoverIndex = -1;
                RefreshTabs();
            }
        }

        internal void HandleTabPointerDown(AetherTabItem item)
        {
            if (!enabledSelf)
            {
                return;
            }
            _pressedIndex = _items.IndexOf(item);
            RefreshTabs();
        }

        internal void HandleTabPointerUp(AetherTabItem item)
        {
            if (_pressedIndex == _items.IndexOf(item))
            {
                _pressedIndex = -1;
                RefreshTabs();
            }
        }

        internal void HandleTabClick(AetherTabItem item)
        {
            if (!enabledSelf)
            {
                return;
            }
            int index = _items.IndexOf(item);
            if (index >= 0)
            {
                Select(index, true);
            }
        }

        internal bool HandleTabKey(AetherTabItem item, KeyCode keyCode)
        {
            if (!enabledSelf || _items.Count == 0)
            {
                return false;
            }
            int index = _items.IndexOf(item);
            if (index < 0)
            {
                return false;
            }
            bool vertical = _orientation == AetherOrientation.Vertical;
            int next = index;
            if (vertical)
            {
                if (keyCode == KeyCode.UpArrow)
                {
                    next = (index - 1 + _items.Count) % _items.Count;
                }
                else if (keyCode == KeyCode.DownArrow)
                {
                    next = (index + 1) % _items.Count;
                }
                else if (keyCode == KeyCode.Home)
                {
                    next = 0;
                }
                else if (keyCode == KeyCode.End)
                {
                    next = _items.Count - 1;
                }
                else if (keyCode == KeyCode.Space || keyCode == KeyCode.Return || keyCode == KeyCode.KeypadEnter)
                {
                    Select(index, true);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (keyCode == KeyCode.LeftArrow)
                {
                    next = (index - 1 + _items.Count) % _items.Count;
                }
                else if (keyCode == KeyCode.RightArrow)
                {
                    next = (index + 1) % _items.Count;
                }
                else if (keyCode == KeyCode.Home)
                {
                    next = 0;
                }
                else if (keyCode == KeyCode.End)
                {
                    next = _items.Count - 1;
                }
                else if (keyCode == KeyCode.Space || keyCode == KeyCode.Return || keyCode == KeyCode.KeypadEnter)
                {
                    Select(index, true);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            Select(next, true);
            if (panel != null)
            {
                _items[next].Focus();
            }
            return true;
        }

        protected override void ClearInteractionState()
        {
            _hoverIndex = -1;
            _pressedIndex = -1;
        }

        private void UpdateAccessible()
        {
            if (string.IsNullOrEmpty(AccessibleName))
            {
                AccessibleName = "Tabs";
            }
            AccessibleDescription = _orientation.Key();
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].AccessibleDescription = i == _selectedIndex ? "Selected" : string.Empty;
            }
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            ClearRootSurface();
            bool vertical = _orientation == AetherOrientation.Vertical;
            style.flexDirection = vertical ? FlexDirection.Row : FlexDirection.Column;
            style.alignItems = vertical ? Align.FlexStart : Align.Stretch;
            style.flexWrap = vertical ? Wrap.Wrap : Wrap.NoWrap;

            if (vertical)
            {
                _tabBar.style.flexWrap = Wrap.NoWrap;
                _tabBar.style.alignSelf = Align.FlexStart;
                _tabBar.style.flexShrink = 0;
                _contentContainer.style.marginTop = 0;
                _contentContainer.style.marginLeft = ContentGap;
                _contentContainer.style.flexShrink = 1;
                _contentContainer.style.minWidth = 0;
            }
            else
            {
                _tabBar.style.flexWrap = Wrap.Wrap;
                _tabBar.style.alignSelf = Align.Stretch;
                _tabBar.style.flexShrink = 0;
                _contentContainer.style.marginTop = ContentGap;
                _contentContainer.style.marginLeft = 0;
                _contentContainer.style.flexShrink = 1;
                _contentContainer.style.minWidth = 0;
            }
            _contentContainer.style.flexDirection = FlexDirection.Column;
            _contentContainer.style.flexGrow = 1f;

            RefreshTabs();
        }

        private void StyleTabBar()
        {
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            int radius = ResolveRadius(AetherRadiusShape.Control);
            TabBarRadiusPx = radius;
            bool visible = ContainerShellEnabled;
            TabBarSurfaceVisible = visible;
            Color fill = visible ? application.FillColor : Color.clear;
            TabBarFillColor = fill;

            AetherStyle.SetBorderless(_tabBar);
            AetherStyle.SetRadius(_tabBar, radius);
            _tabBar.style.backgroundColor = fill;
            _tabBar.style.paddingTop = TabBarPadding;
            _tabBar.style.paddingBottom = TabBarPadding;
            _tabBar.style.paddingLeft = TabBarPadding;
            _tabBar.style.paddingRight = TabBarPadding;
            bool vertical = _orientation == AetherOrientation.Vertical;
            _tabBar.style.flexDirection = vertical ? FlexDirection.Column : FlexDirection.Row;
            _tabBar.style.alignItems = vertical ? Align.Stretch : Align.Center;
            _tabBar.style.flexWrap = vertical ? Wrap.NoWrap : Wrap.Wrap;

            if (_tabBarWash != null)
            {
                bool showWash = visible && !HighContrast;
                if (showWash)
                {
                    _tabBarWash.Configure(
                        radius,
                        ResolveColor(AetherColorRole.Mist),
                        ResolveColor(AetherColorRole.Peach),
                        resolution.WashStartOpacity,
                        resolution.WashMiddleOpacity,
                        resolution.WashEndOpacity,
                        AetherTokens.HighlightColor(ThemeMode),
                        AetherTokens.HighlightOpacity(ThemeMode));
                }
                _tabBarWash.SetActive(showWash);
            }
        }

        private void StyleTabItem(AetherTabItem item, int index)
        {
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            int tabHeight = Mathf.Max(24, ControlHeight - TabBarPadding * 2);
            int radius = Mathf.Min(ResolveRadius(AetherRadiusShape.Micro), tabHeight / 2);
            TabHeightPx = tabHeight;
            TabRadiusPx = radius;

            bool selected = index == _selectedIndex;
            bool hovered = index == _hoverIndex && !selected;
            bool pressed = index == _pressedIndex && !selected;
            item.IsSelected = selected;
            item.IsHovered = hovered;
            item.Index = index;
            item.AccessibleDescription = selected ? "Selected" : string.Empty;

            bool vertical = _orientation == AetherOrientation.Vertical;
            item.style.height = tabHeight;
            item.style.minHeight = tabHeight;
            item.style.minWidth = TabMinWidth;
            item.style.paddingLeft = TabHorizontalPadding;
            item.style.paddingRight = TabHorizontalPadding;
            if (vertical)
            {
                item.style.marginRight = 0;
                item.style.marginBottom = index < _items.Count - 1 ? TabBarGap : 0;
                item.style.alignSelf = Align.Stretch;
            }
            else
            {
                item.style.marginBottom = 0;
                item.style.marginRight = index < _items.Count - 1 ? TabBarGap : 0;
                item.style.alignSelf = Align.Auto;
            }
            item.style.overflow = Overflow.Hidden;
            item.style.flexDirection = FlexDirection.Column;
            item.style.alignItems = Align.Center;
            item.style.justifyContent = Justify.Center;
            AetherStyle.SetBorderless(item);
            AetherStyle.SetRadius(item, radius);

            Color mist = ResolveColor(AetherColorRole.Mist);
            float hoverAlpha = AetherStyle.HoverOverlayOpacity(resolution.SurfaceMode, ThemeMode);
            Color bg;
            if (selected)
            {
                bg = application.FillColor;
            }
            else if (pressed)
            {
                bg = AetherColor.WithAlpha(mist, AetherStyle.PressedOverlayOpacity(hoverAlpha));
            }
            else if (hovered)
            {
                bg = AetherColor.WithAlpha(mist, hoverAlpha);
            }
            else
            {
                bg = Color.clear;
            }
            item.style.backgroundColor = bg;
            item.AppliedBackgroundColor = bg;

            Color textColor;
            if (selected)
            {
                textColor = ResolveColor(AetherColorRole.Text);
            }
            else if (hovered || pressed)
            {
                textColor = ResolveColor(AetherColorRole.Text);
            }
            else
            {
                textColor = ResolveColor(AetherColorRole.Muted);
            }
            item.TextColor = textColor;

            if (item.LabelElement != null)
            {
                item.LabelElement.text = item.Text;
                AetherStyle.ApplyText(item.LabelElement, ResolveTypography(AetherTypographyRole.Control), textColor);
                item.LabelElement.style.unityFontStyleAndWeight = selected ? FontStyle.Bold : FontStyle.Normal;
                item.LabelElement.style.unityTextAlign = TextAnchor.MiddleCenter;
                item.LabelElement.style.flexShrink = 1;
                if (vertical)
                {
                    item.LabelElement.style.maxWidth = Length.Percent(100);
                }
                else
                {
                    item.LabelElement.style.maxWidth = StyleKeyword.Null;
                }
            }
            if (item.UnderlineElement != null)
            {
                Color primary = ResolveColor(AetherColorRole.Primary);
                AetherStyle.SetRadius(item.UnderlineElement, UnderlineHeight * 0.5f);
                item.UnderlineElement.style.backgroundColor = primary;
                item.UnderlineElement.style.width = UnderlineWidth;
                item.UnderlineElement.style.height = UnderlineHeight;
                item.UnderlineElement.style.display = selected ? DisplayStyle.Flex : DisplayStyle.None;
                item.UnderlineElement.style.scale = new Scale(new Vector2(selected ? 1f : 0.35f, 1f));
            }

            Color accent = ResolveColor(AetherColorRole.Primary);
            FocusAccent = accent;
            if (item.FocusRing != null)
            {
                item.FocusRing.SetFocus(
                    item.IsFocusRingVisible && enabledSelf,
                    accent,
                    HighContrast,
                    ResolveColor(AetherColorRole.Text),
                    radius,
                    ReducedMotion);
            }
            ApplyTransitionsTo(item);

            bool isSelected = index == _selectedIndex;
            VisualElement content = index < _contentElements.Count ? _contentElements[index] : null;
            if (content != null)
            {
                content.style.display = isSelected ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
    }
}
