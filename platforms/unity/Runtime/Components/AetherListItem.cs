// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// List row built from VisualElements with optional secondary text, hover/pressed/selected
    /// states, a primary L focus highlight and accessible name/description. Disabled rows use
    /// the shared 0.55 opacity and ignore activation.
    /// </summary>
    public sealed class AetherListItem : AetherElement
    {
        public const int HorizontalPadding = 12;
        public const int VerticalPadding = 8;

        private readonly Label _label;
        private readonly Label _secondaryLabel;
        private readonly AetherFocusRingElement _focusRing;
        private string _text = string.Empty;
        private string _secondaryText = string.Empty;
        private bool _selected;
        private bool _selectable = true;
        private bool _hovered;
        private bool _pressed;
        private bool _pointerDown;
        private bool _keyboardFocus;
        private bool _showFocusRing;

        public AetherListItem(string text = "", string secondaryText = null, AetherTheme theme = null)
            : base(theme)
        {
            focusable = true;
            tabIndex = 0;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.flexShrink = 0;

            _label = new Label();
            _label.name = "aether-list-item-label";
            _label.pickingMode = PickingMode.Ignore;
            Add(_label);

            _secondaryLabel = new Label();
            _secondaryLabel.name = "aether-list-item-secondary";
            _secondaryLabel.pickingMode = PickingMode.Ignore;
            _secondaryLabel.style.marginTop = Space(0);
            Add(_secondaryLabel);

            _focusRing = CreateFocusRing(AetherFocusPlacement.Inside);
            InstallEvents();
            _text = text ?? string.Empty;
            _secondaryText = secondaryText ?? string.Empty;
            UpdateAccessible();
            RefreshStyle();
        }

        public AetherListItem(string text, AetherTheme theme)
            : this(text, null, theme)
        {
        }

        public event Action<AetherListItem> Activated;

        public string Text
        {
            get { return _text; }
            set
            {
                _text = value ?? string.Empty;
                if (_label != null)
                {
                    _label.text = _text;
                }
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public string SecondaryText
        {
            get { return _secondaryText; }
            set
            {
                _secondaryText = value ?? string.Empty;
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public bool Selectable
        {
            get { return _selectable; }
            set { _selectable = value; }
        }

        public bool IsSelected
        {
            get { return _selected; }
        }

        public bool IsHovered
        {
            get { return _hovered; }
        }

        public bool IsPressed
        {
            get { return _pressed; }
        }

        public bool IsFocusRingVisible
        {
            get { return _showFocusRing || _keyboardFocus; }
        }

        public Label LabelElement
        {
            get { return _label; }
        }

        public Label SecondaryLabelElement
        {
            get { return _secondaryLabel; }
        }

        public AetherFocusRingElement FocusRing
        {
            get { return _focusRing; }
        }

        public Color BackgroundColor { get; private set; }
        public Color TextColor { get; private set; }
        public Color FocusAccent { get; private set; }
        public int EffectiveRadiusPx { get; private set; }

        public void SetSelected(bool selected)
        {
            _selected = selected;
            UpdateAccessible();
            RefreshStyle();
        }

        public void SetHovered(bool hovered)
        {
            _hovered = hovered && enabledSelf;
            RefreshStyle();
        }

        public void SetPressed(bool pressed)
        {
            _pressed = pressed && enabledSelf;
            RefreshStyle();
        }

        public void SetShowFocusRing(bool show)
        {
            _showFocusRing = show;
            RefreshStyle();
        }

        public void Activate()
        {
            if (!enabledSelf)
            {
                return;
            }
            if (Activated != null)
            {
                Activated(this);
            }
        }

        protected override void ClearInteractionState()
        {
            _hovered = false;
            _pressed = false;
            _pointerDown = false;
            _keyboardFocus = false;
            _showFocusRing = false;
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
                _pressed = false;
                RefreshStyle();
            });
            RegisterCallback<PointerDownEvent>(evt =>
            {
                if (!enabledSelf || evt.button != 0)
                {
                    return;
                }
                _pointerDown = true;
                _keyboardFocus = false;
                _pressed = true;
                if (panel != null)
                {
                    Focus();
                }
                RefreshStyle();
            });
            RegisterCallback<PointerUpEvent>(evt =>
            {
                _pointerDown = false;
                if (_pressed)
                {
                    _pressed = false;
                    RefreshStyle();
                }
            });
            RegisterCallback<ClickEvent>(evt =>
            {
                if (enabledSelf && _selectable)
                {
                    Activate();
                }
            });
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (!enabledSelf)
                {
                    return;
                }
                if (evt.keyCode == KeyCode.Space || evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                {
                    if (_selectable)
                    {
                        Activate();
                    }
                    evt.StopPropagation();
                }
            });
            RegisterCallback<FocusInEvent>(evt =>
            {
                if (!_pointerDown)
                {
                    _keyboardFocus = true;
                    RefreshStyle();
                }
            });
            RegisterCallback<FocusOutEvent>(evt =>
            {
                _keyboardFocus = false;
                RefreshStyle();
            });
        }

        private void UpdateAccessible()
        {
            string name = _text;
            if (!string.IsNullOrEmpty(_secondaryText))
            {
                name = string.IsNullOrEmpty(name) ? _secondaryText : name + " " + _secondaryText;
            }
            if (string.IsNullOrEmpty(name))
            {
                name = "List item";
            }
            string description = _selected ? "Selected" : (_selectable ? string.Empty : "Static");
            SetAccessibleText(name, description);
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            int padding = VerticalPadding;
            style.paddingTop = padding;
            style.paddingBottom = padding;
            style.paddingLeft = HorizontalPadding;
            style.paddingRight = HorizontalPadding;
            style.minHeight = ControlHeight;

            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            int radius = ResolveRadius(AetherRadiusShape.Control);
            EffectiveRadiusPx = radius;

            Color primary = ResolveColor(AetherColorRole.Primary);
            Color mist = ResolveColor(AetherColorRole.Mist);
            Color baseFill = _selected
                ? AetherStyle.Over(application.FillColor, primary, 0.14f)
                : Color.clear;
            float hoverAlpha = AetherStyle.HoverOverlayOpacity(resolution.SurfaceMode, ThemeMode);
            Color fill = baseFill;
            if (_pressed && enabledSelf)
            {
                fill = baseFill.a > 0.001f
                    ? AetherStyle.Over(baseFill, mist, AetherStyle.PressedOverlayOpacity(hoverAlpha))
                    : AetherColor.WithAlpha(mist, AetherStyle.PressedOverlayOpacity(hoverAlpha));
            }
            else if (_hovered && enabledSelf)
            {
                fill = baseFill.a > 0.001f
                    ? AetherStyle.Over(baseFill, mist, hoverAlpha)
                    : AetherColor.WithAlpha(mist, hoverAlpha);
            }
            bool visible = fill.a > 0.001f;
            ApplySurfaceVisual(
                fill,
                radius,
                visible,
                mist,
                ResolveColor(AetherColorRole.Peach),
                visible);
            BackgroundColor = visible ? fill : Color.clear;

            Color textColor = _selected ? primary : ResolveColor(AetherColorRole.Text);
            TextColor = textColor;
            if (_label != null)
            {
                _label.text = _text;
                AetherStyle.ApplyText(_label, ResolveTypography(AetherTypographyRole.Control), textColor);
                _label.style.unityFontStyleAndWeight = _selected ? FontStyle.Bold : FontStyle.Normal;
            }
            if (_secondaryLabel != null)
            {
                _secondaryLabel.text = _secondaryText;
                _secondaryLabel.style.display = string.IsNullOrEmpty(_secondaryText) ? DisplayStyle.None : DisplayStyle.Flex;
                if (!string.IsNullOrEmpty(_secondaryText))
                {
                    AetherStyle.ApplyText(
                        _secondaryLabel,
                        ResolveTypography(AetherTypographyRole.Caption),
                        ResolveColor(AetherColorRole.Muted));
                }
            }

            Color accent = ResolveColor(AetherColorRole.Primary);
            FocusAccent = accent;
            UpdateFocusRing(_focusRing, IsFocusRingVisible, accent, radius);
            ApplyTransitionsTo(this);
        }
    }
}
