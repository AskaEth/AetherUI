// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Range slider with a 6 px track, primary played fill and a 14 × 18 primary thumb.
    /// Supports pointer drag, arrow/Home/End keys, stepped values, press thumb scale and a
    /// filled adaptive L focus highlight drawn on the thumb. The control surface itself is
    /// transparent; no border or inner shadow is drawn.
    /// </summary>
    public sealed class AetherSlider : AetherElement
    {
        public const int TrackHeight = 6;
        public const int ThumbWidth = 14;
        public const int ThumbHeight = 18;
        public const float PressThumbScale = 1.1f;

        private readonly VisualElement _track;
        private readonly VisualElement _fill;
        private readonly VisualElement _thumb;
        private readonly AetherFocusRingElement _focusRing;
        private double _min;
        private double _max;
        private double _step;
        private double _value;
        private double _displayedValue;
        private float _lastWidth;
        private bool _hovered;
        private bool _dragging;
        private bool _pointerDown;
        private bool _keyboardFocus;
        private bool _showFocusRing;
        private IVisualElementScheduledItem _animation;

        public AetherSlider(AetherTheme theme = null)
            : this(0.0, 100.0, 0.0, 1.0, theme)
        {
        }

        public AetherSlider(double min, double max, double value = 0.0, double step = 1.0, AetherTheme theme = null)
            : base(theme)
        {
            _min = min;
            _max = max > min ? max : min + 1.0;
            _step = step;
            _value = ClampAndSnap(value);
            _displayedValue = _value;
            focusable = true;
            tabIndex = 0;
            style.height = ControlHeight;
            style.minHeight = ControlHeight;
            style.flexShrink = 0;
            style.position = Position.Relative;

            _track = new VisualElement();
            _track.name = "aether-slider-track";
            _track.pickingMode = PickingMode.Ignore;
            _track.style.position = Position.Absolute;
            _track.style.left = ThumbWidth * 0.5f;
            _track.style.right = ThumbWidth * 0.5f;
            _track.style.height = TrackHeight;
            _track.style.overflow = Overflow.Hidden;
            Add(_track);

            _fill = new VisualElement();
            _fill.name = "aether-slider-fill";
            _fill.pickingMode = PickingMode.Ignore;
            _fill.style.position = Position.Absolute;
            _fill.style.left = 0;
            _fill.style.top = 0;
            _fill.style.bottom = 0;
            _fill.style.width = Length.Percent(0);
            _track.Add(_fill);

            _thumb = new VisualElement();
            _thumb.name = "aether-slider-thumb";
            _thumb.pickingMode = PickingMode.Ignore;
            _thumb.style.position = Position.Absolute;
            _thumb.style.width = ThumbWidth;
            _thumb.style.height = ThumbHeight;
            _thumb.style.left = 0;
            Add(_thumb);

            _focusRing = new AetherFocusRingElement(AetherFocusPlacement.Inside);
            _focusRing.name = FocusRingName;
            _thumb.Add(_focusRing);

            RegisterCallback<GeometryChangedEvent>(evt =>
            {
                _lastWidth = evt.newRect.width;
                LayoutThumb();
            });
            InstallEvents();
            UpdateAccessible();
            RefreshStyle();
        }

        public AetherSlider(AetherTheme theme, double min, double max, double value = 0.0, double step = 1.0)
            : this(min, max, value, step, theme)
        {
        }

        public event Action<double> ValueChanged;

        public double Min
        {
            get { return _min; }
        }

        public double Max
        {
            get { return _max; }
        }

        public double Step
        {
            get { return _step; }
        }

        public double Value
        {
            get { return _value; }
        }

        public double DisplayedValue
        {
            get { return _displayedValue; }
        }

        public double Fraction
        {
            get
            {
                double span = _max - _min;
                if (span <= 1e-9)
                {
                    return 0.0;
                }
                return Math.Max(0.0, Math.Min(1.0, (_displayedValue - _min) / span));
            }
        }

        public double DisplayedFraction
        {
            get { return Fraction; }
        }

        public float ThumbScale
        {
            get { return (_dragging && !ReducedMotion) ? PressThumbScale : 1f; }
        }

        public bool IsDragging
        {
            get { return _dragging; }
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

        public VisualElement TrackElement
        {
            get { return _track; }
        }

        public VisualElement FillElement
        {
            get { return _fill; }
        }

        public VisualElement ThumbElement
        {
            get { return _thumb; }
        }

        public AetherFocusRingElement FocusRing
        {
            get { return _focusRing; }
        }

        public Color TrackColor { get; private set; }
        public Color FillColor { get; private set; }
        public Color ThumbColor { get; private set; }
        public Color FocusAccent { get; private set; }
        public int TrackRadiusPx { get; private set; }
        public int ThumbRadiusPx { get; private set; }

        public void SetRange(double min, double max)
        {
            _min = min;
            _max = max > min ? max : min + 1.0;
            _value = ClampAndSnap(_value);
            _displayedValue = _value;
            CancelAnimation();
            UpdateAccessible();
            RefreshStyle();
        }

        public void SetStep(double step)
        {
            _step = step;
            _value = ClampAndSnap(_value);
            _displayedValue = ClampAndSnap(_displayedValue);
            UpdateAccessible();
            RefreshStyle();
        }

        public void SetValue(double newValue)
        {
            SetValue(newValue, true);
        }

        public void SetValue(double newValue, bool animate)
        {
            double snapped = ClampAndSnap(newValue);
            if (Math.Abs(snapped - _value) < 1e-9)
            {
                if (!animate)
                {
                    SetValueImmediate(snapped);
                }
                return;
            }
            _value = snapped;
            AnimateDisplayed(_value, animate);
            UpdateAccessible();
            RefreshStyle();
            if (ValueChanged != null)
            {
                ValueChanged(_value);
            }
        }

        public void SetValueImmediate(double newValue)
        {
            double snapped = ClampAndSnap(newValue);
            bool changed = Math.Abs(snapped - _value) >= 1e-9;
            _value = snapped;
            CancelAnimation();
            _displayedValue = _value;
            UpdateAccessible();
            RefreshStyle();
            if (changed && ValueChanged != null)
            {
                ValueChanged(_value);
            }
        }

        public void SetHovered(bool hovered)
        {
            _hovered = hovered && enabledSelf;
            RefreshStyle();
        }

        public void SetDragging(bool dragging)
        {
            _dragging = dragging && enabledSelf;
            RefreshStyle();
        }

        public void SetShowFocusRing(bool show)
        {
            _showFocusRing = show;
            RefreshStyle();
        }

        public void UpdateThumbForWidth(float width)
        {
            _lastWidth = Mathf.Max(0f, width);
            LayoutThumb();
        }

        public float ComputeThumbLeft(float width)
        {
            float usable = Mathf.Max(0f, width - ThumbWidth);
            return usable * (float)Fraction;
        }

        protected override void ClearInteractionState()
        {
            _hovered = false;
            _dragging = false;
            _pointerDown = false;
            _keyboardFocus = false;
            _showFocusRing = false;
            CancelAnimation();
            _displayedValue = _value;
        }

        private double ClampAndSnap(double value)
        {
            if (double.IsNaN(value))
            {
                value = _min;
            }
            double clamped = Math.Max(_min, Math.Min(_max, value));
            if (_step > 1e-9)
            {
                double steps = Math.Round((clamped - _min) / _step);
                clamped = _min + steps * _step;
                clamped = Math.Max(_min, Math.Min(_max, clamped));
            }
            return clamped;
        }

        private double EffectiveStep()
        {
            if (_step > 1e-9)
            {
                return _step;
            }
            return Math.Max((_max - _min) / 10.0, 1e-6);
        }

        private void CancelAnimation()
        {
            AetherAnimation.Cancel(_animation);
            _animation = null;
        }

        private void AnimateDisplayed(double target, bool animate)
        {
            CancelAnimation();
            if (!animate || ReducedMotion || panel == null)
            {
                _displayedValue = target;
                ApplyDisplayed();
                return;
            }
            float from = (float)_displayedValue;
            float to = (float)target;
            int duration = Mathf.Max(1, Mathf.RoundToInt(
                AetherEasing.SlowDuration(false) * Mathf.Abs((float)(FractionOf(target) - FractionOf(_displayedValue)))));
            _animation = AetherAnimation.Animate(
                this,
                from,
                to,
                duration,
                AetherEasing.Ease,
                v =>
                {
                    _displayedValue = v;
                    ApplyDisplayed();
                });
        }

        private double FractionOf(double value)
        {
            double span = _max - _min;
            return span <= 1e-9 ? 0.0 : Math.Max(0.0, Math.Min(1.0, (value - _min) / span));
        }

        private void ApplyDisplayed()
        {
            if (_fill != null)
            {
                _fill.style.width = Length.Percent((float)Fraction * 100f);
            }
            LayoutThumb();
        }

        private void LayoutThumb()
        {
            if (_thumb == null)
            {
                return;
            }
            if (_lastWidth > 0.001f)
            {
                _thumb.style.left = ComputeThumbLeft(_lastWidth);
            }
            if (_fill != null)
            {
                _fill.style.width = Length.Percent((float)Fraction * 100f);
            }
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
                _dragging = true;
                _keyboardFocus = false;
                if (panel != null)
                {
                    Focus();
                }
                UpdateValueFromPointer(evt.localPosition.x);
                RefreshStyle();
            });
            RegisterCallback<PointerMoveEvent>(evt =>
            {
                if (_dragging && enabledSelf)
                {
                    UpdateValueFromPointer(evt.localPosition.x);
                }
            });
            RegisterCallback<PointerUpEvent>(evt =>
            {
                if (evt.button != 0)
                {
                    return;
                }
                _pointerDown = false;
                if (_dragging)
                {
                    _dragging = false;
                    RefreshStyle();
                }
            });
            RegisterCallback<PointerCancelEvent>(evt =>
            {
                _pointerDown = false;
                if (_dragging)
                {
                    _dragging = false;
                    RefreshStyle();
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
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (!enabledSelf)
                {
                    return;
                }
                double step = EffectiveStep();
                bool handled = true;
                switch (evt.keyCode)
                {
                    case KeyCode.LeftArrow:
                    case KeyCode.DownArrow:
                        SetValue(_value - step, false);
                        break;
                    case KeyCode.RightArrow:
                    case KeyCode.UpArrow:
                        SetValue(_value + step, false);
                        break;
                    case KeyCode.Home:
                        SetValue(_min, false);
                        break;
                    case KeyCode.End:
                        SetValue(_max, false);
                        break;
                    default:
                        handled = false;
                        break;
                }
                if (handled)
                {
                    evt.StopPropagation();
                }
            });
        }

        private void UpdateValueFromPointer(float localX)
        {
            float width = _lastWidth;
            if (width <= 0.001f)
            {
                width = contentRect.width;
            }
            if (width <= 0.001f)
            {
                return;
            }
            float usable = Mathf.Max(1f, width - ThumbWidth);
            float fraction = Mathf.Clamp01((localX - ThumbWidth * 0.5f) / usable);
            double raw = _min + fraction * (_max - _min);
            SetValue(raw, false);
        }

        private void UpdateAccessible()
        {
            if (string.IsNullOrEmpty(AccessibleName))
            {
                AccessibleName = "Slider";
            }
            AccessibleDescription = _value.ToString("0.##", CultureInfo.InvariantCulture)
                + " (" + _min.ToString("0.##", CultureInfo.InvariantCulture)
                + " to " + _max.ToString("0.##", CultureInfo.InvariantCulture) + ")";
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            ClearRootSurface();
            style.height = ControlHeight;
            style.minHeight = ControlHeight;

            AetherSurfaceResolution resolution = ResolvedSurface;
            TrackRadiusPx = Mathf.Min(ResolveRadius(AetherRadiusShape.Micro), TrackHeight / 2);
            ThumbRadiusPx = Mathf.Min(ResolveRadius(AetherRadiusShape.Micro), ThumbWidth / 2);

            Color trackColor = AetherColor.WithAlpha(AetherTokens.TrackInk(ThemeMode), resolution.TrackOpacity);
            Color primary = ResolveColor(AetherColorRole.Primary);
            Color fillColor = AetherColor.WithAlpha(primary, resolution.ActionOpacity);
            TrackColor = trackColor;
            FillColor = fillColor;
            ThumbColor = fillColor;

            if (_track != null)
            {
                AetherStyle.SetBorderless(_track);
                AetherStyle.SetRadius(_track, TrackRadiusPx);
                _track.style.backgroundColor = trackColor;
                _track.style.left = ThumbWidth * 0.5f;
                _track.style.right = ThumbWidth * 0.5f;
                _track.style.height = TrackHeight;
                _track.style.top = (ControlHeight - TrackHeight) * 0.5f;
            }
            if (_fill != null)
            {
                AetherStyle.SetBorderless(_fill);
                AetherStyle.SetRadius(_fill, TrackRadiusPx);
                _fill.style.backgroundColor = fillColor;
                _fill.style.width = Length.Percent((float)Fraction * 100f);
                _fill.style.left = 0;
                _fill.style.top = 0;
                _fill.style.bottom = 0;
            }
            if (_thumb != null)
            {
                AetherStyle.SetBorderless(_thumb);
                AetherStyle.SetRadius(_thumb, ThumbRadiusPx);
                _thumb.style.backgroundColor = fillColor;
                _thumb.style.width = ThumbWidth;
                _thumb.style.height = ThumbHeight;
                _thumb.style.top = (ControlHeight - ThumbHeight) * 0.5f;
                float scale = ThumbScale;
                _thumb.style.scale = new Scale(new Vector2(scale, scale));
                _thumb.style.left = new Length(
                    _lastWidth > 0.001f ? ComputeThumbLeft(_lastWidth) : 0f,
                    LengthUnit.Pixel);
            }

            FocusAccent = AetherFocusHighlight.AdaptiveFillHighlight(
                primary, ResolveColor(AetherColorRole.OnPrimary));
            bool focused = IsFocusRingVisible;
            if (_focusRing != null)
            {
                _focusRing.SetFocus(
                    focused && enabledSelf,
                    FocusAccent,
                    HighContrast,
                    ResolveColor(AetherColorRole.Text),
                    ThumbRadiusPx,
                    ReducedMotion);
            }
            ApplyTransitionsTo(this);
        }
    }
}
