// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Switch control (44 × 24 track, 18 × 18 knob) with a fast-duration knob transition,
    /// hover/pressed/focus/disabled states and a filled adaptive L focus highlight.
    /// Space toggles when focused; reduced motion jumps straight to the final state.
    /// </summary>
    public sealed class AetherSwitch : AetherElement
    {
        public const int TrackWidth = 44;
        public const int TrackHeight = 24;
        public const int KnobSize = 18;
        public const int KnobPadding = 3;

        private readonly VisualElement _knob;
        private readonly AetherFocusRingElement _focusRing;
        private bool _checked;
        private float _knobProgress;
        private bool _hovered;
        private bool _pointerDown;
        private bool _keyboardFocus;
        private bool _showFocusRing;
        private IVisualElementScheduledItem _animation;

        public AetherSwitch(AetherTheme theme = null, bool initiallyChecked = false)
            : base(theme)
        {
            _checked = initiallyChecked;
            _knobProgress = initiallyChecked ? 1f : 0f;
            focusable = true;
            tabIndex = 0;
            style.width = TrackWidth;
            style.height = TrackHeight;
            style.minWidth = TrackWidth;
            style.minHeight = TrackHeight;
            style.maxWidth = TrackWidth;
            style.maxHeight = TrackHeight;
            style.flexShrink = 0;

            _knob = new VisualElement();
            _knob.name = "aether-switch-knob";
            _knob.pickingMode = PickingMode.Ignore;
            _knob.style.position = Position.Absolute;
            _knob.style.width = KnobSize;
            _knob.style.height = KnobSize;
            _knob.style.top = KnobPadding;
            _knob.style.left = KnobPadding;
            Add(_knob);

            _focusRing = CreateFocusRing(AetherFocusPlacement.Inside);
            InstallEvents();
            UpdateAccessible();
            RefreshStyle();
        }

        public event Action<bool> CheckedChanged;

        public bool IsChecked
        {
            get { return _checked; }
        }

        public float KnobProgress
        {
            get { return _knobProgress; }
        }

        public bool IsHovered
        {
            get { return _hovered; }
        }

        public bool IsFocusRingVisible
        {
            get { return _showFocusRing || _keyboardFocus; }
        }

        public bool IsAnimating
        {
            get { return _animation != null; }
        }

        public VisualElement KnobElement
        {
            get { return _knob; }
        }

        public AetherFocusRingElement FocusRing
        {
            get { return _focusRing; }
        }

        public Color TrackColor { get; private set; }
        public Color KnobColor { get; private set; }
        public Color FocusAccent { get; private set; }
        public int EffectiveRadiusPx { get; private set; }

        public void Toggle()
        {
            if (!enabledSelf)
            {
                return;
            }
            SetChecked(!_checked, true);
        }

        public void SetChecked(bool value)
        {
            SetChecked(value, true);
        }

        public void SetChecked(bool value, bool animate)
        {
            if (_checked == value)
            {
                if (!animate)
                {
                    SetCheckedImmediate(value);
                }
                return;
            }
            _checked = value;
            UpdateAccessible();
            float target = value ? 1f : 0f;
            if (!animate || ReducedMotion || panel == null)
            {
                CancelAnimation();
                _knobProgress = target;
                RefreshStyle();
            }
            else
            {
                CancelAnimation();
                float from = _knobProgress;
                int duration = Mathf.Max(1, Mathf.RoundToInt(
                    AetherEasing.FastDuration(false) * Mathf.Abs(target - from)));
                _animation = AetherAnimation.Animate(
                    this,
                    from,
                    target,
                    duration,
                    AetherEasing.Ease,
                    v =>
                    {
                        _knobProgress = Mathf.Clamp01(v);
                        RefreshStyle();
                    });
            }
            if (CheckedChanged != null)
            {
                CheckedChanged(_checked);
            }
        }

        public void SetCheckedImmediate(bool value)
        {
            bool changed = _checked != value;
            CancelAnimation();
            _checked = value;
            _knobProgress = value ? 1f : 0f;
            UpdateAccessible();
            RefreshStyle();
            if (changed && CheckedChanged != null)
            {
                CheckedChanged(_checked);
            }
        }

        public void SetKnobProgress(float progress)
        {
            CancelAnimation();
            _knobProgress = Mathf.Clamp01(progress);
            RefreshStyle();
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
            _pointerDown = false;
            _keyboardFocus = false;
            _showFocusRing = false;
            CancelAnimation();
            _knobProgress = _checked ? 1f : 0f;
        }

        private void CancelAnimation()
        {
            AetherAnimation.Cancel(_animation);
            _animation = null;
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
                _pointerDown = true;
                _keyboardFocus = false;
                if (panel != null)
                {
                    Focus();
                }
            });
            RegisterCallback<PointerUpEvent>(evt =>
            {
                _pointerDown = false;
            });
            RegisterCallback<ClickEvent>(evt =>
            {
                if (enabledSelf)
                {
                    Toggle();
                }
            });
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (enabledSelf && evt.keyCode == KeyCode.Space)
                {
                    Toggle();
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
            string name = string.IsNullOrEmpty(AccessibleName) ? "Switch" : AccessibleName;
            AccessibleName = name;
            AccessibleDescription = _checked ? "On" : "Off";
        }

        private float KnobRadius()
        {
            AetherRadiusMode mode = EffectiveRadiusMode;
            if (mode == AetherRadiusMode.None)
            {
                return 0f;
            }
            if (mode == AetherRadiusMode.Subtle)
            {
                return AetherTokens.RadiusSubtleMicro;
            }
            return 5f;
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            AetherSurfaceResolution resolution = ResolvedSurface;
            float progress = Mathf.Clamp01(_knobProgress);
            int radius = ResolveRadius(AetherRadiusShape.Micro);
            EffectiveRadiusPx = radius;

            Color offColor = AetherTokens.TrackInk(ThemeMode);
            Color onColor = resolution.Translucent ? AetherTokens.ActionInk(ThemeMode) : ResolveColor(AetherColorRole.Primary);
            Color trackColor = AetherColor.Mix(offColor, onColor, progress);
            float offAlpha = resolution.Translucent ? resolution.TrackOpacity : 1f;
            float onAlpha = resolution.Translucent ? resolution.ActionOpacity : 1f;
            float alpha = Mathf.Lerp(offAlpha, onAlpha, progress);
            Color fill = AetherColor.WithAlpha(trackColor, alpha);
            if (_hovered && enabledSelf)
            {
                float hoverAlpha = AetherStyle.HoverOverlayOpacity(resolution.SurfaceMode, ThemeMode);
                fill = AetherStyle.Over(fill, ResolveColor(AetherColorRole.Mist), hoverAlpha);
            }

            ApplySurfaceVisual(
                fill,
                radius,
                true,
                ResolveColor(AetherColorRole.Mist),
                ResolveColor(AetherColorRole.Peach),
                true);
            ApplyTransitionsTo(this);
            TrackColor = fill;

            if (_knob != null)
            {
                float travel = TrackWidth - KnobPadding * 2 - KnobSize;
                _knob.style.left = KnobPadding + travel * progress;
                _knob.style.top = KnobPadding;
                AetherStyle.SetRadius(_knob, KnobRadius());
                AetherStyle.SetBorderless(_knob);
                _knob.style.backgroundColor = AetherColor.Mix(
                    ResolveColor(AetherColorRole.Surface),
                    ResolveColor(AetherColorRole.OnPrimary),
                    progress);
                KnobColor = _knob.style.backgroundColor.value;
            }

            Color primary = ResolveColor(AetherColorRole.Primary);
            Color onPrimary = ResolveColor(AetherColorRole.OnPrimary);
            FocusAccent = progress > 0f
                ? AetherFocusHighlight.AdaptiveFillHighlight(trackColor, onPrimary)
                : primary;
            UpdateFocusRing(_focusRing, IsFocusRingVisible, FocusAccent, radius);
        }
    }
}
