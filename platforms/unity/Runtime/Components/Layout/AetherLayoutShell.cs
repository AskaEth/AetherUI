// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Lightweight labeled child owned by an Aether layout shell. Hosts may draw custom
    /// interactive components by adding them through AetherLayoutShell.AddContent instead.
    /// </summary>
    public sealed class AetherLayoutItem : VisualElement
    {
        private readonly Label _label;
        private string _text = string.Empty;

        public int PreferredWidth { get; internal set; }
        public int PreferredHeight { get; internal set; }
        public string AccessibleRole { get; private set; }
        public string AccessibleName { get; internal set; }

        public string Text
        {
            get { return _text; }
            internal set
            {
                _text = value ?? string.Empty;
                if (_label != null)
                {
                    _label.text = _text;
                }
                AccessibleName = _text;
            }
        }

        public Label LabelElement
        {
            get { return _label; }
        }

        internal AetherLayoutItem(string text, int width, int height)
        {
            _text = text ?? string.Empty;
            PreferredWidth = width;
            PreferredHeight = height;
            AccessibleRole = "label";
            AccessibleName = _text;
            focusable = false;
            pickingMode = PickingMode.Ignore;
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.justifyContent = Justify.Center;
            style.flexShrink = 1f;
            style.paddingLeft = AetherLayoutShell.ChildPadding;
            style.paddingRight = AetherLayoutShell.ChildPadding;
            style.minWidth = AetherLayoutShell.ChildMinWidth;

            _label = new Label(_text);
            _label.name = "aether-layout-item-label";
            _label.pickingMode = PickingMode.Ignore;
            _label.style.flexShrink = 1f;
            _label.style.whiteSpace = WhiteSpace.Normal;
            _label.style.unityTextAlign = TextAnchor.MiddleCenter;
            Add(_label);
        }
    }

    /// <summary>
    /// Shared base for AetherTopbar, AetherBottombar and AetherSidebar. Owns lightweight label
    /// items plus optional host content, padding, gap, min height and the container shell
    /// surface (PANEL radius 24/10/0, Mist/Peach wash, directional elevation via soft fill).
    /// ContainerMode defaults to OFF: when off no background, wash or shell is painted while
    /// items, padding, wrapping and every state stay intact; theme/local overrides follow the
    /// shared precedence. No solid border and no inner shadow. UI Toolkit limitations: no
    /// backdrop blur (resolved fill with blur 0 and BackdropBlurFallbackActive), no CSS
    /// box-shadow and no sticky/fixed layout positioning (host placement decides).
    /// </summary>
    public abstract class AetherLayoutShell : AetherElement
    {
        public const int DefaultGap = 12;
        public const int BarPaddingBlock = 12;
        public const int BarPaddingInline = 16;
        public const int SidebarPadding = 16;
        public const int BarMinHeight = 56;
        public const int SidebarDefaultWidth = 264;
        public const int ChildMinWidth = 48;
        public const int ChildPadding = 12;
        public const int DefaultNarrowBreakpoint = 720;

        private readonly List<AetherLayoutItem> _items = new List<AetherLayoutItem>();
        private readonly List<VisualElement> _extraChildren = new List<VisualElement>();
        private int _gap;
        private int _paddingBlock;
        private int _paddingInline;
        private int _minHeight;
        private int _sidebarWidth;
        private int _narrowBreakpoint = DefaultNarrowBreakpoint;
        private AetherColorRole _tintRole = AetherColorRole.Mist;
        private AetherColorRole _pairRole = AetherColorRole.Peach;
        private string _defaultAccessibleName = "Layout";
        private string _defaultAccessibleDescription = "Aether layout shell";
        private bool _syncingChildren;

        protected AetherLayoutShell(AetherTheme theme, bool vertical)
            : base(theme)
        {
            IsVertical = vertical;
            focusable = false;
            style.flexShrink = 0;
            if (vertical)
            {
                _gap = DefaultGap;
                _paddingBlock = SidebarPadding;
                _paddingInline = SidebarPadding;
                _minHeight = 0;
                _sidebarWidth = SidebarDefaultWidth;
            }
            else
            {
                _gap = DefaultGap;
                _paddingBlock = BarPaddingBlock;
                _paddingInline = BarPaddingInline;
                _minHeight = BarMinHeight;
                _sidebarWidth = 0;
            }
        }

        public bool IsVertical { get; private set; }
        public bool IsNarrow { get; private set; }
        public string AccessibleRole { get; protected set; }
        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }
        public int EffectiveRadiusPx
        {
            get { return AppliedRadiusPx; }
        }
        public int EffectiveTransitionMs
        {
            get { return TransitionDurationMs; }
        }
        public IReadOnlyList<AetherLayoutItem> Items
        {
            get { return _items; }
        }
        public int ChildCount
        {
            get { return _items.Count + _extraChildren.Count; }
        }
        public int ItemCount
        {
            get { return _items.Count; }
        }
        public int ExtraChildCount
        {
            get { return _extraChildren.Count; }
        }

        public int Gap
        {
            get { return _gap; }
            set
            {
                _gap = Mathf.Max(0, value);
                RefreshStyle();
            }
        }

        public int PaddingBlock
        {
            get { return _paddingBlock; }
            set
            {
                _paddingBlock = Mathf.Max(0, value);
                RefreshStyle();
            }
        }

        public int PaddingInline
        {
            get { return _paddingInline; }
            set
            {
                _paddingInline = Mathf.Max(0, value);
                RefreshStyle();
            }
        }

        public int MinHeight
        {
            get { return _minHeight; }
            set
            {
                _minHeight = Mathf.Max(0, value);
                RefreshStyle();
            }
        }

        public int SidebarWidth
        {
            get { return _sidebarWidth; }
            set
            {
                _sidebarWidth = Mathf.Max(0, value);
                RefreshStyle();
            }
        }

        public int NarrowBreakpoint
        {
            get { return _narrowBreakpoint; }
            set
            {
                _narrowBreakpoint = Mathf.Max(1, value);
                RefreshStyle();
            }
        }

        public AetherColorRole TintRole
        {
            get { return _tintRole; }
        }

        public AetherColorRole PairRole
        {
            get { return _pairRole; }
        }

        public void SetTint(AetherColorRole tint)
        {
            _tintRole = tint;
            _pairRole = AetherTokens.TintPair(tint);
            RefreshStyle();
        }

        public void SetTintPair(AetherColorRole tint, AetherColorRole pair)
        {
            _tintRole = tint;
            _pairRole = pair;
            RefreshStyle();
        }

        public void SetGap(int gap)
        {
            Gap = gap;
        }

        public void SetPadding(int block, int inline)
        {
            _paddingBlock = Mathf.Max(0, block);
            _paddingInline = Mathf.Max(0, inline);
            RefreshStyle();
        }

        public void SetMinHeight(int height)
        {
            MinHeight = height;
        }

        public void SetSidebarWidth(int width)
        {
            SidebarWidth = width;
        }

        /// <summary>Host-driven responsive hint: below 720 px bars wrap and the sidebar stacks full-width.</summary>
        public void SetAvailableWidth(float availableWidth)
        {
            IsNarrow = availableWidth > 0f && availableWidth < _narrowBreakpoint;
            RefreshStyle();
        }

        public void SetNarrow(bool narrow)
        {
            IsNarrow = narrow;
            RefreshStyle();
        }

        public AetherLayoutItem AddItem(string label, int width = 0, int height = 0)
        {
            AetherLayoutItem item = new AetherLayoutItem(label, Mathf.Max(0, width), Mathf.Max(0, height));
            item.name = "aether-layout-item-" + _items.Count;
            _items.Add(item);
            Add(item);
            RefreshStyle();
            return item;
        }

        public AetherLayoutItem ItemAt(int index)
        {
            return index >= 0 && index < _items.Count ? _items[index] : null;
        }

        public VisualElement AddContent(VisualElement child)
        {
            if (child == null)
            {
                return null;
            }
            if (!_extraChildren.Contains(child))
            {
                _extraChildren.Add(child);
                Add(child);
            }
            RefreshStyle();
            return child;
        }

        public bool RemoveItem(AetherLayoutItem item)
        {
            if (item == null || !_items.Remove(item))
            {
                return false;
            }
            item.RemoveFromHierarchy();
            RefreshStyle();
            return true;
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
            RefreshStyle();
        }

        public void ClearChildren()
        {
            ClearItems();
            for (int i = 0; i < _extraChildren.Count; i++)
            {
                if (_extraChildren[i] != null)
                {
                    _extraChildren[i].RemoveFromHierarchy();
                }
            }
            _extraChildren.Clear();
            RefreshStyle();
        }

        protected void SetAccessibleDefaults(string name, string description, string role)
        {
            _defaultAccessibleName = string.IsNullOrEmpty(name) ? "Layout" : name;
            _defaultAccessibleDescription = string.IsNullOrEmpty(description) ? "Aether layout shell" : description;
            AccessibleRole = role;
        }

        private void UpdateAccessible()
        {
            SetAccessibleText(_defaultAccessibleName, _defaultAccessibleDescription);
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();

            bool vertical = IsVertical;
            style.flexDirection = vertical ? FlexDirection.Column : FlexDirection.Row;
            style.flexWrap = vertical ? Wrap.NoWrap : Wrap.Wrap;
            style.alignItems = vertical ? Align.Stretch : Align.Center;
            style.justifyContent = vertical ? Justify.FlexStart : Justify.Center;
            style.paddingTop = _paddingBlock;
            style.paddingBottom = _paddingBlock;
            style.paddingLeft = _paddingInline;
            style.paddingRight = _paddingInline;
            style.minHeight = _minHeight;
            style.maxWidth = Length.Percent(100);

            if (vertical)
            {
                if (IsNarrow)
                {
                    style.width = Length.Percent(100);
                    style.minWidth = 0;
                }
                else
                {
                    style.width = Mathf.Max(1, _sidebarWidth);
                    style.minWidth = Mathf.Max(0, _sidebarWidth);
                }
            }
            else
            {
                style.width = Length.Percent(100);
                style.minWidth = 0;
            }

            ApplyBaseSurface(
                true,
                true,
                ResolveColor(_tintRole),
                ResolveColor(_pairRole));
            ApplyTransitionsTo(this);

            int controlHeight = ControlHeight;
            AetherColorRole textRole = AetherColorRole.Text;
            for (int i = 0; i < _items.Count; i++)
            {
                AetherLayoutItem item = _items[i];
                if (item == null)
                {
                    continue;
                }
                int preferredHeight = item.PreferredHeight > 0 ? item.PreferredHeight : controlHeight;
                item.style.height = preferredHeight;
                item.style.minHeight = preferredHeight;
                item.style.minWidth = Mathf.Max(ChildMinWidth, item.PreferredWidth);
                if (item.PreferredWidth > 0)
                {
                    item.style.width = item.PreferredWidth;
                }
                if (vertical)
                {
                    item.style.alignSelf = item.PreferredWidth > 0 ? Align.FlexStart : Align.Stretch;
                }
                else
                {
                    item.style.alignSelf = Align.Center;
                }
                item.style.flexShrink = 1f;
                item.style.paddingLeft = ChildPadding;
                item.style.paddingRight = ChildPadding;
                AetherStyle.ApplyText(
                    item.LabelElement,
                    ResolveTypography(AetherTypographyRole.Control),
                    ResolveColor(textRole));
                item.LabelElement.style.unityFontStyleAndWeight = FontStyle.Normal;
                item.LabelElement.style.unityTextAlign = TextAnchor.MiddleCenter;
            }

            int totalChildren = _items.Count + _extraChildren.Count;
            int childIndex = 0;
            for (int i = 0; i < _items.Count; i++)
            {
                AetherLayoutItem item = _items[i];
                if (item == null)
                {
                    continue;
                }
                ApplyChildSpacing(item, vertical, childIndex, totalChildren);
                childIndex++;
            }
            for (int i = 0; i < _extraChildren.Count; i++)
            {
                VisualElement child = _extraChildren[i];
                if (child == null)
                {
                    continue;
                }
                child.style.flexShrink = 1f;
                ApplyChildSpacing(child, vertical, childIndex, totalChildren);
                childIndex++;
            }

            SyncChildThemes();
        }

        private void ApplyChildSpacing(VisualElement child, bool vertical, int index, int total)
        {
            bool hasNext = index < total - 1;
            if (vertical)
            {
                child.style.marginBottom = hasNext ? _gap : 0;
                child.style.marginRight = 0;
                child.style.marginLeft = 0;
                child.style.marginTop = 0;
            }
            else
            {
                child.style.marginRight = hasNext ? _gap : 0;
                child.style.marginLeft = 0;
                child.style.marginTop = 0;
                child.style.marginBottom = 0;
            }
        }

        private void SyncChildThemes()
        {
            if (_syncingChildren)
            {
                return;
            }
            _syncingChildren = true;
            try
            {
                for (int i = 0; i < _extraChildren.Count; i++)
                {
                    AetherElement element = _extraChildren[i] as AetherElement;
                    if (element != null && element.Theme != Theme)
                    {
                        element.SetTheme(Theme);
                    }
                }
            }
            finally
            {
                _syncingChildren = false;
            }
        }
    }
}
