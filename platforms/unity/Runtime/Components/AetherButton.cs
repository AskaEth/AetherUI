// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    public enum AetherButtonVariant
    {
        Primary = 0,
        Secondary = 1,
        Danger = 2,
        Ghost = 3,
        Soft = 4,
        Icon = 5,
    }

    /// <summary>
    /// Aether button built from VisualElements. Supports primary/secondary/danger/ghost/soft/icon
    /// variants, hover/pressed/focus/disabled states, press scale (0.98, releases with the
    /// spring easing, disabled under reduced motion) and an outside bottom-left L focus
    /// highlight. Filled primary/danger buttons adapt the highlight to the fill luminance.
    /// </summary>
    public sealed class AetherButton : AetherElement
    {
        private readonly Label _label;
        private readonly AetherFocusRingElement _focusRing;
        private string _text = string.Empty;
        private AetherButtonVariant _variant;
        private bool _hovered;
        private bool _pressed;
        private bool _pointerDown;
        private bool _keyboardFocus;
        private bool _showFocusRing;
        private float _currentScale = 1f;
        private IVisualElementScheduledItem _scaleAnimation;

        public AetherButton(AetherTheme theme, string text, AetherButtonVariant variant = AetherButtonVariant.Secondary)
            : base(theme)
        {
            _variant = variant;
            focusable = true;
            tabIndex = 0;
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.justifyContent = Justify.Center;
            style.flexShrink = 0;

            _label = new Label();
            _label.name = "aether-button-label";
            _label.pickingMode = PickingMode.Ignore;
            _label.style.unityTextAlign = TextAnchor.MiddleCenter;
            Add(_label);

            _focusRing = CreateFocusRing(AetherFocusPlacement.Outside);
            InstallEvents();
            ApplyScale(1f);
            Text = text;
            RefreshStyle();
        }

        public AetherButton(string text, AetherButtonVariant variant = AetherButtonVariant.Secondary, AetherTheme theme = null)
            : this(theme, text, variant)
        {
        }

        public event Action<AetherButton> Clicked;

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

        public AetherButtonVariant Variant
        {
            get { return _variant; }
            set
            {
                _variant = value;
                UpdateAccessible();
                RefreshStyle();
            }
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

        public float CurrentPressScale
        {
            get { return _currentScale; }
        }

        public float PressScaleTarget
        {
            get { return _pressed ? PressScale : 1f; }
        }

        public AetherFocusRingElement FocusRing
        {
            get { return _focusRing; }
        }

        public Label LabelElement
        {
            get { return _label; }
        }

        public Color BackgroundColor
        {
            get { return AppliedFillColor; }
        }

        public Color TextColor { get; private set; }
        public Color FocusAccent { get; private set; }
        public int EffectiveRadiusPx { get; private set; }
        public int EffectiveTransitionMs { get; private set; }

        public void SetHovered(bool hovered)
        {
            _hovered = hovered && enabledSelf;
            RefreshStyle();
        }

        public void SetPressed(bool pressed)
        {
            bool next = pressed && enabledSelf;
            if (_pressed == next)
            {
                return;
            }
            _pressed = next;
            if (_pressed)
            {
                CancelScaleAnimation();
                ApplyScale(PressScale);
            }
            else
            {
                StartReleaseAnimation();
            }
            RefreshStyle();
        }

        public void SetShowFocusRing(bool show)
        {
            _showFocusRing = show;
            RefreshStyle();
        }

        public void PerformClick()
        {
            if (!enabledSelf)
            {
                return;
            }
            if (Clicked != null)
            {
                Clicked(this);
            }
        }

        protected override void ClearInteractionState()
        {
            _hovered = false;
            _pressed = false;
            _pointerDown = false;
            _keyboardFocus = false;
            _showFocusRing = false;
            CancelScaleAnimation();
            ApplyScale(1f);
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
                if (!_pointerDown && _pressed)
                {
                    SetPressed(false);
                }
                else
                {
                    RefreshStyle();
                }
            });
            RegisterCallback<PointerDownEvent>(evt =>
            {
                if (!enabledSelf || evt.button != 0)
                {
                    return;
                }
                _pointerDown = true;
                _keyboardFocus = false;
                if (panel != null)
                {
                    Focus();
                }
                SetPressed(true);
            });
            RegisterCallback<PointerUpEvent>(evt =>
            {
                if (evt.button != 0)
                {
                    return;
                }
                _pointerDown = false;
                if (_pressed)
                {
                    SetPressed(false);
                }
            });
            RegisterCallback<ClickEvent>(evt =>
            {
                if (enabledSelf)
                {
                    PerformClick();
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
                    if (!_pressed)
                    {
                        SetPressed(true);
                    }
                    evt.StopPropagation();
                }
            });
            RegisterCallback<KeyUpEvent>(evt =>
            {
                if (!enabledSelf)
                {
                    return;
                }
                if (evt.keyCode == KeyCode.Space || evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                {
                    bool activated = _pressed;
                    if (_pressed)
                    {
                        SetPressed(false);
                    }
                    if (activated)
                    {
                        PerformClick();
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

        private void CancelScaleAnimation()
        {
            AetherAnimation.Cancel(_scaleAnimation);
            _scaleAnimation = null;
        }

        private void ApplyScale(float scale)
        {
            _currentScale = scale;
            style.scale = new Scale(new Vector2(scale, scale));
        }

        private void StartReleaseAnimation()
        {
            CancelScaleAnimation();
            float from = _currentScale;
            if (ReducedMotion || Mathf.Abs(from - 1f) < 1e-5f)
            {
                ApplyScale(1f);
                return;
            }
            _scaleAnimation = AetherAnimation.Animate(
                this,
                from,
                1f,
                SlowDurationMs,
                AetherEasing.ReleaseEase,
                v => ApplyScale(v));
        }

        private void UpdateAccessible()
        {
            string name = string.IsNullOrEmpty(_text) ? "Button" : _text;
            SetAccessibleText(name, "Aether " + _variant.ToString().ToLowerInvariant() + " button");
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            int height = ControlHeight;
            int radius = ResolveRadius(AetherRadiusShape.Control);
            EffectiveRadiusPx = radius;
            EffectiveTransitionMs = TransitionDurationMs;

            style.height = height;
            style.minHeight = height;
            style.minWidth = _variant == AetherButtonVariant.Icon ? height : 72;
            if (_variant == AetherButtonVariant.Icon)
            {
                style.width = height;
                style.paddingLeft = 0;
                style.paddingRight = 0;
            }
            else
            {
                style.paddingLeft = Space(3);
                style.paddingRight = Space(3);
            }

            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            Color fill;
            Color textColor;
            Color tint;
            Color pair;
            Color focusAccent;
            bool visible;
            bool washEnabled;

            switch (_variant)
            {
                case AetherButtonVariant.Primary:
                {
                    Color baseColor = ResolveColor(AetherColorRole.Primary);
                    Color onColor = ResolveColor(AetherColorRole.OnPrimary);
                    float hoverMix = ThemeMode == AetherThemeMode.Dark ? 0.06f : 0.08f;
                    Color stateBase = baseColor;
                    if (_pressed)
                    {
                        stateBase = AetherStyle.MixDarken(baseColor, 0.06f);
                    }
                    else if (_hovered && enabledSelf)
                    {
                        stateBase = AetherStyle.MixLighten(baseColor, hoverMix);
                    }
                    fill = AetherColor.WithAlpha(stateBase, resolution.ActionOpacity);
                    textColor = onColor;
                    tint = stateBase;
                    pair = stateBase;
                    focusAccent = AetherFocusHighlight.AdaptiveFillHighlight(stateBase, onColor);
                    visible = true;
                    washEnabled = true;
                    break;
                }
                case AetherButtonVariant.Danger:
                {
                    Color baseColor = ResolveColor(AetherColorRole.Danger);
                    Color onColor = ResolveColor(AetherColorRole.OnDanger);
                    float hoverMix = ThemeMode == AetherThemeMode.Dark ? 0.06f : 0.08f;
                    Color stateBase = baseColor;
                    if (_pressed)
                    {
                        stateBase = AetherStyle.MixDarken(baseColor, 0.06f);
                    }
                    else if (_hovered && enabledSelf)
                    {
                        stateBase = AetherStyle.MixLighten(baseColor, hoverMix);
                    }
                    fill = AetherColor.WithAlpha(stateBase, resolution.ActionOpacity);
                    textColor = onColor;
                    tint = stateBase;
                    pair = stateBase;
                    focusAccent = AetherFocusHighlight.AdaptiveFillHighlight(stateBase, onColor);
                    visible = true;
                    washEnabled = true;
                    break;
                }
                case AetherButtonVariant.Ghost:
                {
                    Color mist = ResolveColor(AetherColorRole.Mist);
                    float hoverAlpha = AetherStyle.HoverOverlayOpacity(resolution.SurfaceMode, ThemeMode);
                    bool active = _hovered || _pressed;
                    if (_pressed)
                    {
                        fill = AetherColor.WithAlpha(mist, AetherStyle.PressedOverlayOpacity(hoverAlpha));
                    }
                    else if (_hovered && enabledSelf)
                    {
                        fill = AetherColor.WithAlpha(mist, hoverAlpha);
                    }
                    else
                    {
                        fill = Color.clear;
                    }
                    textColor = ResolveColor(AetherColorRole.Primary);
                    tint = mist;
                    pair = ResolveColor(AetherColorRole.Peach);
                    focusAccent = ResolveColor(AetherColorRole.Primary);
                    visible = active;
                    washEnabled = active;
                    break;
                }
                case AetherButtonVariant.Icon:
                {
                    Color mist = ResolveColor(AetherColorRole.Mist);
                    float hoverAlpha = AetherStyle.HoverOverlayOpacity(resolution.SurfaceMode, ThemeMode);
                    bool active = _hovered || _pressed;
                    if (_pressed)
                    {
                        fill = AetherColor.WithAlpha(mist, AetherStyle.PressedOverlayOpacity(hoverAlpha));
                    }
                    else if (_hovered && enabledSelf)
                    {
                        fill = AetherColor.WithAlpha(mist, hoverAlpha);
                    }
                    else
                    {
                        fill = Color.clear;
                    }
                    textColor = ResolveColor(AetherColorRole.Text);
                    tint = mist;
                    pair = ResolveColor(AetherColorRole.Peach);
                    focusAccent = ResolveColor(AetherColorRole.Primary);
                    visible = active;
                    washEnabled = active;
                    break;
                }
                case AetherButtonVariant.Soft:
                {
                    Color primary = ResolveColor(AetherColorRole.Primary);
                    Color baseFill = application.FillColor;
                    float amount = _pressed ? 0.30f : (_hovered && enabledSelf ? 0.24f : 0.16f);
                    fill = AetherStyle.Over(baseFill, primary, amount);
                    textColor = primary;
                    tint = primary;
                    pair = ResolveColor(AetherColorRole.Peach);
                    focusAccent = primary;
                    visible = true;
                    washEnabled = true;
                    break;
                }
                default:
                {
                    Color baseFill = application.FillColor;
                    float hoverAlpha = AetherStyle.HoverOverlayOpacity(resolution.SurfaceMode, ThemeMode);
                    if (_pressed)
                    {
                        fill = AetherStyle.Over(baseFill, ResolveColor(AetherColorRole.Mist),
                            AetherStyle.PressedOverlayOpacity(hoverAlpha));
                    }
                    else if (_hovered && enabledSelf)
                    {
                        fill = AetherStyle.Over(baseFill, ResolveColor(AetherColorRole.Mist), hoverAlpha);
                    }
                    else
                    {
                        fill = baseFill;
                    }
                    textColor = ResolveColor(AetherColorRole.Text);
                    tint = ResolveColor(AetherColorRole.Mist);
                    pair = ResolveColor(AetherColorRole.Peach);
                    focusAccent = ResolveColor(AetherColorRole.Primary);
                    visible = true;
                    washEnabled = true;
                    break;
                }
            }

            ApplySurfaceVisual(fill, radius, visible, tint, pair, washEnabled);
            ApplyTransitionsTo(this);
            TextColor = textColor;
            FocusAccent = focusAccent;

            if (_label != null)
            {
                AetherStyle.ApplyText(_label, ResolveTypography(AetherTypographyRole.Control), textColor);
                _label.style.unityFontStyleAndWeight = FontStyle.Normal;
                _label.style.unityTextAlign = TextAnchor.MiddleCenter;
            }

            UpdateFocusRing(_focusRing, IsFocusRingVisible, focusAccent, radius);
        }
    }
}
