// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Shared VisualElement wrapper around Unity's built-in TextField so input, selection,
    /// cursor and IME stay native. The outer Aether frame owns the frosted surface, placeholder
    /// label and the inside bottom-left L focus highlight (danger when invalid); the inner
    /// field is styled transparent.
    /// </summary>
    public abstract class AetherTextInputBase : AetherElement
    {
        protected readonly TextField Input;
        protected readonly Label PlaceholderLabel;
        protected readonly AetherFocusRingElement FocusRingElement;
        protected readonly bool IsMultiline;

        private string _placeholder = string.Empty;
        private bool _invalid;
        private bool _readOnly;
        private bool _hovered;
        private bool _focused;
        private bool _pointerDown;
        private bool _keyboardFocus;
        private bool _showFocusRing;
        private bool _notifyingValue;

        protected AetherTextInputBase(AetherTheme theme, bool multiline)
            : base(theme)
        {
            IsMultiline = multiline;
            focusable = false;
            style.flexDirection = multiline ? FlexDirection.Column : FlexDirection.Row;
            style.alignItems = multiline ? Align.Stretch : Align.Center;

            Input = multiline ? new TextField(0, true, false, '*') : new TextField();
            Input.name = "aether-text-input";
            Input.style.flexGrow = 1f;
            Input.style.flexShrink = 1f;
            Input.style.marginTop = 0;
            Input.style.marginRight = 0;
            Input.style.marginBottom = 0;
            Input.style.marginLeft = 0;
            Input.style.paddingTop = 0;
            Input.style.paddingRight = 0;
            Input.style.paddingBottom = 0;
            Input.style.paddingLeft = 0;
            Input.style.backgroundColor = Color.clear;
            Input.style.alignSelf = Align.Stretch;
            Input.RegisterValueChangedCallback(evt =>
            {
                UpdatePlaceholderVisibility();
                if (_notifyingValue)
                {
                    return;
                }
                if (ValueChanged != null)
                {
                    ValueChanged(evt.newValue ?? string.Empty);
                }
            });
            Input.RegisterCallback<FocusInEvent>(evt =>
            {
                _focused = true;
                if (!_pointerDown)
                {
                    _keyboardFocus = true;
                }
                RefreshStyle();
            });
            Input.RegisterCallback<FocusOutEvent>(evt =>
            {
                _focused = false;
                _keyboardFocus = false;
                RefreshStyle();
            });
            if (!multiline)
            {
                Input.RegisterCallback<KeyDownEvent>(evt =>
                {
                    if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                    {
                        if (Submitted != null)
                        {
                            Submitted(Value);
                        }
                    }
                });
            }
            Add(Input);

            PlaceholderLabel = new Label();
            PlaceholderLabel.name = "aether-text-placeholder";
            PlaceholderLabel.pickingMode = PickingMode.Ignore;
            PlaceholderLabel.style.position = Position.Absolute;
            Add(PlaceholderLabel);

            FocusRingElement = CreateFocusRing(AetherFocusPlacement.Inside);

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
                _pointerDown = true;
                _keyboardFocus = false;
                RefreshStyle();
            });
            RegisterCallback<PointerUpEvent>(evt =>
            {
                _pointerDown = false;
            });
            RegisterCallback<PointerCancelEvent>(evt =>
            {
                _pointerDown = false;
            });
            UpdateAccessible();
            RefreshStyle();
        }

        public event Action<string> ValueChanged;
        public event Action<string> Submitted;

        public TextField FieldElement
        {
            get { return Input; }
        }

        public AetherFocusRingElement FocusRing
        {
            get { return FocusRingElement; }
        }

        public Label PlaceholderElement
        {
            get { return PlaceholderLabel; }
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

        public string Value
        {
            get { return Input.value ?? string.Empty; }
            set { SetValue(value); }
        }

        public string Text
        {
            get { return Value; }
            set { SetValue(value); }
        }

        public bool Invalid
        {
            get { return _invalid; }
            set
            {
                _invalid = value;
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public bool IsInvalid
        {
            get { return _invalid; }
            set { Invalid = value; }
        }

        public bool ReadOnly
        {
            get { return _readOnly; }
            set
            {
                _readOnly = value;
                Input.isReadOnly = _readOnly;
                RefreshStyle();
            }
        }

        public bool IsFocused
        {
            get { return _focused; }
        }

        public bool IsFocusRingVisible
        {
            get { return _showFocusRing || _keyboardFocus; }
        }

        public Color TextColor { get; private set; }
        public Color PlaceholderColor { get; private set; }
        public Color FocusAccent { get; private set; }
        public int EffectiveRadiusPx { get; private set; }

        public void SetValue(string value)
        {
            string previous = Value;
            string next = value ?? string.Empty;
            _notifyingValue = true;
            Input.value = next;
            _notifyingValue = false;
            UpdatePlaceholderVisibility();
            UpdateAccessible();
            RefreshStyle();
            if (!string.Equals(previous, next, StringComparison.Ordinal) && ValueChanged != null)
            {
                ValueChanged(next);
            }
        }

        public void SetValueWithoutNotify(string value)
        {
            Input.SetValueWithoutNotify(value ?? string.Empty);
            UpdatePlaceholderVisibility();
            UpdateAccessible();
            RefreshStyle();
        }

        private void UpdatePlaceholderVisibility()
        {
            if (PlaceholderLabel != null)
            {
                PlaceholderLabel.style.display = string.IsNullOrEmpty(Value) && !string.IsNullOrEmpty(_placeholder)
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            }
        }

        public void SetShowFocusRing(bool show)
        {
            _showFocusRing = show;
            RefreshStyle();
        }

        protected override void ClearInteractionState()
        {
            _hovered = false;
            _focused = false;
            _pointerDown = false;
            _keyboardFocus = false;
            _showFocusRing = false;
        }

        protected virtual int InputHeight
        {
            get { return ControlHeight; }
        }

        protected virtual int EffectiveInputRadius()
        {
            return ResolveControlRadius(!IsMultiline);
        }

        protected virtual Vector2 RootPadding()
        {
            return IsMultiline ? new Vector2(Space(2), Space(1)) : new Vector2(Space(2), 0f);
        }

        private void UpdateAccessible()
        {
            if (string.IsNullOrEmpty(AccessibleName))
            {
                AccessibleName = IsMultiline ? "Text area" : "Text field";
            }
            if (_invalid)
            {
                AccessibleDescription = "Invalid input";
            }
            else if (!string.IsNullOrEmpty(_placeholder) && string.IsNullOrEmpty(Value))
            {
                AccessibleDescription = _placeholder;
            }
            else if (AccessibleDescription == "Invalid input"
                || (!string.IsNullOrEmpty(_placeholder) && AccessibleDescription == _placeholder))
            {
                AccessibleDescription = string.Empty;
            }
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            if (Input != null)
            {
                Input.SetEnabled(enabledSelf);
            }

            int height = InputHeight;
            int radius = EffectiveInputRadius();
            EffectiveRadiusPx = radius;
            Vector2 padding = RootPadding();
            style.paddingLeft = padding.x;
            style.paddingRight = padding.x;
            style.paddingTop = padding.y;
            style.paddingBottom = padding.y;
            style.height = height;
            style.minHeight = height;

            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            Color fill;
            if (_invalid)
            {
                float statusAlpha = resolution.Translucent ? resolution.StatusOpacity : 1f;
                fill = AetherColor.WithAlpha(ResolveColor(AetherColorRole.DangerSoft), statusAlpha);
            }
            else
            {
                fill = application.FillColor;
            }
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

            Color textColor = _invalid ? ResolveColor(AetherColorRole.Danger) : ResolveColor(AetherColorRole.Text);
            Color placeholderColor = ResolveColor(AetherColorRole.Muted);
            TextColor = textColor;
            PlaceholderColor = placeholderColor;

            AetherTypographySpec control = ResolveTypography(AetherTypographyRole.Control);
            if (Input != null)
            {
                Input.style.color = textColor;
                Input.style.fontSize = control.Size;
                Input.style.backgroundColor = Color.clear;
                Input.style.marginTop = 0;
                Input.style.marginRight = 0;
                Input.style.marginBottom = 0;
                Input.style.marginLeft = 0;
                Input.style.paddingTop = 0;
                Input.style.paddingRight = 0;
                Input.style.paddingBottom = 0;
                Input.style.paddingLeft = 0;
                Input.style.borderTopWidth = 0;
                Input.style.borderRightWidth = 0;
                Input.style.borderBottomWidth = 0;
                Input.style.borderLeftWidth = 0;
                Input.style.unityTextAlign = IsMultiline ? TextAnchor.UpperLeft : TextAnchor.MiddleLeft;
                VisualElement inner = Input.Q(className: TextField.inputUssClassName);
                if (inner != null)
                {
                    inner.style.backgroundColor = Color.clear;
                    inner.style.color = textColor;
                    inner.style.fontSize = control.Size;
                    inner.style.paddingTop = 0;
                    inner.style.paddingRight = 0;
                    inner.style.paddingBottom = 0;
                    inner.style.paddingLeft = 0;
                    inner.style.marginTop = 0;
                    inner.style.marginRight = 0;
                    inner.style.marginBottom = 0;
                    inner.style.marginLeft = 0;
                    inner.style.borderTopWidth = 0;
                    inner.style.borderRightWidth = 0;
                    inner.style.borderBottomWidth = 0;
                    inner.style.borderLeftWidth = 0;
                    inner.style.unityTextAlign = IsMultiline ? TextAnchor.UpperLeft : TextAnchor.MiddleLeft;
                }
                if (IsMultiline)
                {
                    Input.style.whiteSpace = WhiteSpace.Normal;
                    Input.style.alignSelf = Align.Stretch;
                }
                else
                {
                    Input.style.unityTextAlign = TextAnchor.MiddleLeft;
                }
            }

            if (PlaceholderLabel != null)
            {
                PlaceholderLabel.text = _placeholder;
                AetherStyle.ApplyText(PlaceholderLabel, control, placeholderColor);
                PlaceholderLabel.style.position = Position.Absolute;
                PlaceholderLabel.style.left = padding.x;
                PlaceholderLabel.style.right = padding.x;
                PlaceholderLabel.style.unityTextAlign = IsMultiline ? TextAnchor.UpperLeft : TextAnchor.MiddleLeft;
                if (IsMultiline)
                {
                    PlaceholderLabel.style.top = padding.y;
                }
                else
                {
                    PlaceholderLabel.style.top = 0;
                    PlaceholderLabel.style.bottom = 0;
                }
                bool show = string.IsNullOrEmpty(Value) && !string.IsNullOrEmpty(_placeholder);
                PlaceholderLabel.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
            }

            Color accent = _invalid ? ResolveColor(AetherColorRole.Danger) : ResolveColor(AetherColorRole.Primary);
            FocusAccent = accent;
            bool focused = IsFocusRingVisible;
            if (FocusRingElement != null)
            {
                FocusRingElement.SetFocus(
                    focused && enabledSelf,
                    accent,
                    HighContrast,
                    ResolveColor(AetherColorRole.Text),
                    radius,
                    ReducedMotion);
            }
        }
    }

    /// <summary>
    /// Single-line input field. Default radius is a pill (height/2); subtle resolves to 6 px
    /// and none to 0. Invalid input switches the inside focus highlight to danger.
    /// </summary>
    public class AetherTextField : AetherTextInputBase
    {
        public AetherTextField(AetherTheme theme = null)
            : this(string.Empty, theme)
        {
        }

        public AetherTextField(string placeholder, AetherTheme theme = null)
            : base(theme, false)
        {
            Placeholder = placeholder;
        }
    }
}
