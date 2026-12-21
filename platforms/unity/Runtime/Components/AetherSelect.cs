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
    /// Select field built from VisualElements with a frosted pill field and an absolute
    /// dropdown menu layered in the same visual tree (UI Toolkit has no native popup; the
    /// host should keep the control in a high-z container). Supports placeholder, disabled
    /// options, pointer/keyboard selection and a non-inherited own surface for the menu.
    /// </summary>
    public sealed class AetherSelect : AetherElement
    {
        public const int RowHeight = 36;
        public const int MenuPadding = 6;
        public const int MenuMinWidth = 192;
        private const float ChevronWidth = 10f;
        private const float ChevronHeight = 6f;
        private const float ChevronStroke = 1.8f;
        private const float DisabledOptionAlpha = 0.6f;
        private const float SelectedRowTintAlpha = 0.10f;
        private const float HoverOverlayScale = 1.5f;

        private sealed class Option
        {
            public string Label;
            public bool Enabled;
        }

        private sealed class RowView
        {
            public VisualElement Row;
            public Label Label;
            public VisualElement Bar;
        }

        private readonly List<Option> _options = new List<Option>();
        private readonly List<RowView> _rows = new List<RowView>();
        private readonly VisualElement _field;
        private readonly Label _valueLabel;
        private readonly VisualElement _chevron;
        private readonly VisualElement _menu;
        private readonly AetherSurfaceWashElement _menuWash;
        private readonly AetherFocusRingElement _focusRing;
        private string _placeholder = string.Empty;
        private int _selectedIndex = -1;
        private int _highlightedIndex = -1;
        private bool _open;
        private bool _hovered;
        private bool _focused;
        private bool _pointerDown;
        private bool _keyboardFocus;
        private bool _showFocusRing;
        private Color _chevronColor;

        public AetherSelect(AetherTheme theme = null)
            : this(string.Empty, theme)
        {
        }

        public AetherSelect(string placeholder, AetherTheme theme = null)
            : base(theme)
        {
            _placeholder = placeholder ?? string.Empty;
            focusable = true;
            tabIndex = 0;
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.flexShrink = 0;

            _field = new VisualElement();
            _field.name = "aether-select-field";
            _field.pickingMode = PickingMode.Ignore;
            _field.style.flexDirection = FlexDirection.Row;
            _field.style.alignItems = Align.Center;
            _field.style.flexGrow = 1f;

            _valueLabel = new Label();
            _valueLabel.name = "aether-select-value";
            _valueLabel.pickingMode = PickingMode.Ignore;
            _valueLabel.style.flexGrow = 1f;
            _valueLabel.style.flexShrink = 1f;
            _valueLabel.style.whiteSpace = WhiteSpace.NoWrap;
            _valueLabel.style.overflow = Overflow.Hidden;
            _field.Add(_valueLabel);

            _chevron = new VisualElement();
            _chevron.name = "aether-select-chevron";
            _chevron.pickingMode = PickingMode.Ignore;
            _chevron.style.width = ChevronWidth;
            _chevron.style.height = ChevronHeight;
            _chevron.style.flexShrink = 0;
            _chevron.style.marginLeft = Space(1);
            _chevron.generateVisualContent += OnGenerateChevron;
            _field.Add(_chevron);
            Add(_field);

            _menu = new VisualElement();
            _menu.name = "aether-select-menu";
            _menu.style.position = Position.Absolute;
            _menu.style.left = 0;
            _menu.style.right = 0;
            _menu.style.top = ControlHeight + 4;
            _menu.style.display = DisplayStyle.None;
            _menuWash = new AetherSurfaceWashElement();
            _menuWash.name = "aether-select-menu-wash";
            _menu.Add(_menuWash);
            Add(_menu);

            _focusRing = CreateFocusRing(AetherFocusPlacement.Inside);
            InstallEvents();
            UpdateAccessible();
            RefreshStyle();
        }

        public event Action<int> SelectionChanged;
        public event Action<bool> OpenedChanged;

        public string Placeholder
        {
            get { return _placeholder; }
            set
            {
                _placeholder = value ?? string.Empty;
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public int OptionCount
        {
            get { return _options.Count; }
        }

        public int SelectedIndex
        {
            get { return _selectedIndex; }
        }

        public string SelectedValue
        {
            get
            {
                if (_selectedIndex >= 0 && _selectedIndex < _options.Count)
                {
                    return _options[_selectedIndex].Label;
                }
                return string.Empty;
            }
        }

        public int HighlightedIndex
        {
            get { return _highlightedIndex; }
        }

        public bool IsOpen
        {
            get { return _open; }
        }

        public bool IsHovered
        {
            get { return _hovered; }
        }

        public bool IsFocusRingVisible
        {
            get { return _showFocusRing || _keyboardFocus; }
        }

        public VisualElement MenuElement
        {
            get { return _menu; }
        }

        public AetherFocusRingElement FocusRing
        {
            get { return _focusRing; }
        }

        public Color BackgroundColor { get; private set; }
        public Color MenuBackgroundColor { get; private set; }
        public Color FocusAccent { get; private set; }
        public int EffectiveRadiusPx { get; private set; }
        public Label ValueLabel
        {
            get { return _valueLabel; }
        }
        public VisualElement ChevronElement
        {
            get { return _chevron; }
        }

        public int AddOption(string label, bool enabled = true)
        {
            Option option = new Option();
            option.Label = label ?? string.Empty;
            option.Enabled = enabled;
            _options.Add(option);
            RefreshStyle();
            return _options.Count - 1;
        }

        public string OptionAt(int index)
        {
            return index >= 0 && index < _options.Count ? _options[index].Label : string.Empty;
        }

        public bool IsOptionEnabled(int index)
        {
            return index >= 0 && index < _options.Count && _options[index].Enabled;
        }

        public void SetOptionEnabled(int index, bool enabled)
        {
            if (index >= 0 && index < _options.Count)
            {
                _options[index].Enabled = enabled;
                RefreshStyle();
            }
        }

        public void SetSelectedIndex(int index)
        {
            SetSelectedIndex(index, true);
        }

        public void SetSelectedIndex(int index, bool notify)
        {
            if (index < -1 || index >= _options.Count)
            {
                return;
            }
            bool changed = _selectedIndex != index;
            _selectedIndex = index;
            if (_open)
            {
                SetOpen(false);
            }
            UpdateAccessible();
            RefreshStyle();
            if (changed && notify && SelectionChanged != null)
            {
                SelectionChanged(_selectedIndex);
            }
        }

        public void ClearSelection()
        {
            SetSelectedIndex(-1, true);
        }

        public void Open()
        {
            if (_open || !enabledSelf || _options.Count == 0)
            {
                return;
            }
            _highlightedIndex = _selectedIndex >= 0 && _selectedIndex < _options.Count
                ? _selectedIndex
                : FindNextEnabled(-1, 1);
            SetOpen(true);
        }

        public void Close()
        {
            if (!_open)
            {
                return;
            }
            SetOpen(false);
        }

        public void Toggle()
        {
            if (_open)
            {
                Close();
            }
            else
            {
                Open();
            }
        }

        public void SetShowFocusRing(bool show)
        {
            _showFocusRing = show;
            RefreshStyle();
        }

        public void SetHovered(bool hovered)
        {
            _hovered = hovered && enabledSelf;
            RefreshStyle();
        }

        protected override void ClearInteractionState()
        {
            _hovered = false;
            _focused = false;
            _pointerDown = false;
            _keyboardFocus = false;
            _showFocusRing = false;
            if (_open)
            {
                _open = false;
                if (_menu != null)
                {
                    _menu.style.display = DisplayStyle.None;
                }
            }
        }

        private void SetOpen(bool open)
        {
            if (_open == open)
            {
                return;
            }
            _open = open;
            if (!open)
            {
                _highlightedIndex = -1;
            }
            RefreshStyle();
            if (OpenedChanged != null)
            {
                OpenedChanged(_open);
            }
        }

        private int FindNextEnabled(int from, int direction)
        {
            if (_options.Count == 0)
            {
                return -1;
            }
            int index = from;
            for (int step = 0; step < _options.Count; step++)
            {
                index += direction;
                if (index < 0)
                {
                    index = _options.Count - 1;
                }
                else if (index >= _options.Count)
                {
                    index = 0;
                }
                if (_options[index].Enabled)
                {
                    return index;
                }
            }
            return -1;
        }

        private void SelectOption(int index)
        {
            if (index < 0 || index >= _options.Count || !_options[index].Enabled)
            {
                return;
            }
            SetSelectedIndex(index, true);
        }

        private void InstallEvents()
        {
            RegisterCallback<PointerEnterEvent>(evt =>
            {
                if (enabledSelf)
                {
                    _hovered = true;
                    RefreshStyle();
                }
            });
            RegisterCallback<PointerLeaveEvent>(evt =>
            {
                _hovered = false;
                RefreshStyle();
            });
            RegisterCallback<PointerDownEvent>(evt =>
            {
                if (!enabledSelf || evt.button != 0)
                {
                    return;
                }
                VisualElement target = evt.target as VisualElement;
                if (target != null && _menu.Contains(target))
                {
                    return;
                }
                _pointerDown = true;
                _keyboardFocus = false;
                if (panel != null)
                {
                    Focus();
                }
                RefreshStyle();
            });
            RegisterCallback<PointerUpEvent>(evt =>
            {
                _pointerDown = false;
            });
            RegisterCallback<ClickEvent>(evt =>
            {
                if (!enabledSelf)
                {
                    return;
                }
                VisualElement target = evt.target as VisualElement;
                if (target != null && _menu.Contains(target))
                {
                    return;
                }
                Toggle();
            });
            RegisterCallback<FocusInEvent>(evt =>
            {
                _focused = true;
                if (!_pointerDown)
                {
                    _keyboardFocus = true;
                }
                RefreshStyle();
            });
            RegisterCallback<FocusOutEvent>(evt =>
            {
                _focused = false;
                _keyboardFocus = false;
                RefreshStyle();
            });
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (!enabledSelf)
                {
                    return;
                }
                bool handled = true;
                if (!_open)
                {
                    if (evt.keyCode == KeyCode.Space || evt.keyCode == KeyCode.Return
                        || evt.keyCode == KeyCode.KeypadEnter || evt.keyCode == KeyCode.DownArrow
                        || evt.keyCode == KeyCode.UpArrow)
                    {
                        Open();
                    }
                    else
                    {
                        handled = false;
                    }
                }
                else
                {
                    switch (evt.keyCode)
                    {
                        case KeyCode.Escape:
                            Close();
                            break;
                        case KeyCode.UpArrow:
                            _highlightedIndex = FindNextEnabled(_highlightedIndex < 0 ? _selectedIndex : _highlightedIndex, -1);
                            RefreshStyle();
                            break;
                        case KeyCode.DownArrow:
                            _highlightedIndex = FindNextEnabled(_highlightedIndex < 0 ? _selectedIndex : _highlightedIndex, 1);
                            RefreshStyle();
                            break;
                        case KeyCode.Home:
                            _highlightedIndex = FindNextEnabled(-1, 1);
                            RefreshStyle();
                            break;
                        case KeyCode.End:
                            _highlightedIndex = FindNextEnabled(_options.Count, -1);
                            RefreshStyle();
                            break;
                        case KeyCode.Return:
                        case KeyCode.KeypadEnter:
                        case KeyCode.Space:
                            SelectOption(_highlightedIndex);
                            break;
                        default:
                            handled = false;
                            break;
                    }
                }
                if (handled)
                {
                    evt.StopPropagation();
                }
            });
        }

        private void UpdateAccessible()
        {
            if (string.IsNullOrEmpty(AccessibleName))
            {
                AccessibleName = "Select";
            }
            string selected = SelectedValue;
            AccessibleDescription = string.IsNullOrEmpty(selected) ? _placeholder : selected;
        }

        private void OnGenerateChevron(MeshGenerationContext context)
        {
            Rect rect = _chevron.contentRect;
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return;
            }
            List<Vector2> points = new List<Vector2>
            {
                new Vector2(rect.x + 0.5f, rect.y + 1.5f),
                new Vector2(rect.x + rect.width * 0.5f, rect.y + rect.height - 1f),
                new Vector2(rect.x + rect.width - 0.5f, rect.y + 1.5f),
            };
            AetherMeshBuilder.Apply(context, AetherMeshBuilder.BuildPolyline(points, _chevronColor, ChevronStroke));
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            if (_menu != null)
            {
                _menu.SetEnabled(enabledSelf);
            }

            int height = ControlHeight;
            int radius = ResolveControlRadius(true);
            EffectiveRadiusPx = radius;
            style.height = height;
            style.minHeight = height;
            style.paddingLeft = Space(2);
            style.paddingRight = Space(2);

            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            Color fill = application.FillColor;
            float emphasis = _focused ? 1f : ((_hovered && enabledSelf) ? 0.5f : 0f);
            if (emphasis > 0f)
            {
                float hoverAlpha = AetherStyle.HoverOverlayOpacity(resolution.SurfaceMode, ThemeMode);
                fill = AetherStyle.Over(fill, ResolveColor(AetherColorRole.Mist), hoverAlpha * emphasis);
            }
            ApplySurfaceVisual(
                fill,
                radius,
                true,
                ResolveColor(AetherColorRole.Mist),
                ResolveColor(AetherColorRole.Peach),
                true);
            ApplyTransitionsTo(this);
            BackgroundColor = fill;

            bool hasSelection = _selectedIndex >= 0 && _selectedIndex < _options.Count;
            string displayText = hasSelection ? _options[_selectedIndex].Label : _placeholder;
            Color textColor = hasSelection ? ResolveColor(AetherColorRole.Text) : ResolveColor(AetherColorRole.Muted);
            if (_valueLabel != null)
            {
                _valueLabel.text = displayText;
                AetherStyle.ApplyText(_valueLabel, ResolveTypography(AetherTypographyRole.Control), textColor);
                _valueLabel.style.flexGrow = 1f;
                _valueLabel.style.marginRight = Space(1);
            }
            _chevronColor = ResolveColor(AetherColorRole.Muted);
            if (_chevron != null)
            {
                _chevron.style.backgroundColor = Color.clear;
                _chevron.MarkDirtyRepaint();
            }

            Color accent = ResolveColor(AetherColorRole.Primary);
            FocusAccent = accent;
            UpdateFocusRing(_focusRing, IsFocusRingVisible, accent, radius);

            RefreshMenu(resolution, application);
        }

        private void RefreshMenu(AetherSurfaceResolution resolution, AetherSurfaceApplication application)
        {
            if (_menu == null)
            {
                return;
            }
            float height = ControlHeight;
            int radius = ResolveRadius(AetherRadiusShape.Control);
            _menu.style.position = Position.Absolute;
            _menu.style.left = 0;
            _menu.style.right = 0;
            _menu.style.top = height + 4f;
            _menu.style.paddingTop = MenuPadding;
            _menu.style.paddingBottom = MenuPadding;
            _menu.style.paddingLeft = MenuPadding;
            _menu.style.paddingRight = MenuPadding;
            _menu.style.minWidth = MenuMinWidth;
            _menu.style.display = _open ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.SetRadius(_menu, radius);
            AetherStyle.SetBorderless(_menu);
            _menu.style.backgroundColor = application.FillColor;
            MenuBackgroundColor = application.FillColor;

            if (_menuWash != null)
            {
                bool showWash = !HighContrast;
                if (showWash)
                {
                    _menuWash.Configure(
                        radius,
                        ResolveColor(AetherColorRole.Mist),
                        ResolveColor(AetherColorRole.Peach),
                        resolution.WashStartOpacity,
                        resolution.WashMiddleOpacity,
                        resolution.WashEndOpacity,
                        AetherTokens.HighlightColor(ThemeMode),
                        AetherTokens.HighlightOpacity(ThemeMode));
                }
                _menuWash.SetActive(showWash);
            }

            RebuildMenuRows();
            StyleMenuRows();
        }

        private void RebuildMenuRows()
        {
            _rows.Clear();
            _menu.Clear();
            _menu.Add(_menuWash);
            for (int i = 0; i < _options.Count; i++)
            {
                int index = i;
                Option option = _options[i];
                VisualElement row = new VisualElement();
                row.name = "aether-select-option-" + i;
                row.style.flexDirection = FlexDirection.Row;
                row.style.alignItems = Align.Center;
                row.style.height = Mathf.Max(RowHeight, ControlHeight);
                row.style.minHeight = Mathf.Max(RowHeight, ControlHeight);
                row.style.paddingLeft = Space(2);
                row.style.paddingRight = Space(2);
                row.style.marginBottom = 2;
                AetherStyle.SetRadius(row, ResolveRadius(AetherRadiusShape.Control));
                AetherStyle.SetBorderless(row);

                VisualElement bar = new VisualElement();
                bar.name = "aether-select-option-bar";
                bar.pickingMode = PickingMode.Ignore;
                bar.style.width = 3;
                bar.style.height = 24;
                bar.style.marginRight = Space(1);
                bar.style.flexShrink = 0;
                AetherStyle.SetRadius(bar, 1.5f);

                Label label = new Label(option.Label);
                label.pickingMode = PickingMode.Ignore;
                label.style.flexGrow = 1f;
                row.Add(bar);
                row.Add(label);

                RowView view = new RowView();
                view.Row = row;
                view.Label = label;
                view.Bar = bar;
                _rows.Add(view);

                row.RegisterCallback<PointerEnterEvent>(evt =>
                {
                    if (!enabledSelf || !option.Enabled)
                    {
                        return;
                    }
                    if (_highlightedIndex != index)
                    {
                        _highlightedIndex = index;
                        StyleMenuRows();
                    }
                });
                row.RegisterCallback<ClickEvent>(evt =>
                {
                    evt.StopPropagation();
                    if (!enabledSelf || !option.Enabled)
                    {
                        return;
                    }
                    SelectOption(index);
                });
                _menu.Add(row);
            }
        }

        private void StyleMenuRows()
        {
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            Color primary = ResolveColor(AetherColorRole.Primary);
            Color mist = ResolveColor(AetherColorRole.Mist);
            Color text = ResolveColor(AetherColorRole.Text);
            Color muted = ResolveColor(AetherColorRole.Muted);
            float hoverAlpha = Mathf.Min(
                1f,
                AetherStyle.HoverOverlayOpacity(resolution.SurfaceMode, ThemeMode) * HoverOverlayScale);
            AetherTypographySpec control = ResolveTypography(AetherTypographyRole.Control);
            for (int i = 0; i < _rows.Count; i++)
            {
                RowView view = _rows[i];
                bool selected = i == _selectedIndex;
                bool highlighted = i == _highlightedIndex;
                bool enabled = i < _options.Count && _options[i].Enabled;
                Color rowFill = Color.clear;
                if (selected)
                {
                    rowFill = AetherColor.WithAlpha(primary, SelectedRowTintAlpha);
                }
                if (highlighted)
                {
                    rowFill = rowFill.a > 0.001f
                        ? AetherStyle.Over(rowFill, mist, hoverAlpha)
                        : AetherColor.WithAlpha(mist, hoverAlpha);
                }
                view.Row.style.backgroundColor = rowFill;
                view.Bar.style.backgroundColor = primary;
                view.Bar.style.display = selected ? DisplayStyle.Flex : DisplayStyle.None;
                Color labelColor = enabled ? text : AetherColor.WithAlpha(muted, DisabledOptionAlpha);
                view.Label.text = i < _options.Count ? _options[i].Label : string.Empty;
                AetherStyle.ApplyText(view.Label, control, labelColor);
                view.Label.style.opacity = enabled ? 1f : DisabledOptionAlpha;
            }
        }
    }
}
