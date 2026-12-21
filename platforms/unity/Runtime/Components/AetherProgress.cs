// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Progress bar (8 px track) with a primary played fill. Progress changes animate with
    /// the shared slow duration/ease unless reduced motion is active. No border, no inner
    /// shadow; the control keeps its own surface independent of the container shell switch.
    /// </summary>
    public sealed class AetherProgress : AetherElement
    {
        public const int BarHeight = 8;
        public const int PreferredWidth = 240;
        public const int MinWidth = 48;

        private readonly VisualElement _fill;
        private double _value;
        private double _displayedValue;
        private IVisualElementScheduledItem _animation;

        public AetherProgress(AetherTheme theme = null)
            : this(0.0, theme)
        {
        }

        public AetherProgress(double value, AetherTheme theme = null)
            : base(theme)
        {
            focusable = false;
            style.height = BarHeight;
            style.minHeight = BarHeight;
            style.maxHeight = BarHeight;
            style.minWidth = MinWidth;
            style.overflow = Overflow.Hidden;
            style.flexShrink = 0;

            _fill = new VisualElement();
            _fill.name = "aether-progress-fill";
            _fill.pickingMode = PickingMode.Ignore;
            _fill.style.position = Position.Absolute;
            _fill.style.left = 0;
            _fill.style.top = 0;
            _fill.style.bottom = 0;
            _fill.style.width = Length.Percent(0);
            Add(_fill);

            _value = Clamp01(value);
            _displayedValue = _value;
            UpdateAccessible();
            RefreshStyle();
        }

        public event Action<double> ValueChanged;

        public double Value
        {
            get { return _value; }
        }

        public double DisplayedValue
        {
            get { return _displayedValue; }
        }

        public bool IsAnimating
        {
            get { return _animation != null; }
        }

        public VisualElement FillElement
        {
            get { return _fill; }
        }

        public void SetValue(double newValue)
        {
            SetValue(newValue, true);
        }

        public void SetValue(double newValue, bool animate)
        {
            double clamped = Clamp01(newValue);
            if (Math.Abs(clamped - _value) < 1e-9)
            {
                if (!animate)
                {
                    SetValueImmediate(clamped);
                }
                return;
            }
            _value = clamped;
            AnimateTo(_value, animate);
            UpdateAccessible();
            RefreshStyle();
            if (ValueChanged != null)
            {
                ValueChanged(_value);
            }
        }

        public void SetValueImmediate(double newValue)
        {
            double clamped = Clamp01(newValue);
            bool changed = Math.Abs(clamped - _value) >= 1e-9;
            _value = clamped;
            CancelAnimation();
            _displayedValue = _value;
            UpdateAccessible();
            RefreshStyle();
            if (changed && ValueChanged != null)
            {
                ValueChanged(_value);
            }
        }

        protected override void ClearInteractionState()
        {
            CancelAnimation();
            _displayedValue = _value;
        }

        private void CancelAnimation()
        {
            AetherAnimation.Cancel(_animation);
            _animation = null;
        }

        private void AnimateTo(double target, bool animate)
        {
            CancelAnimation();
            if (!animate || ReducedMotion || panel == null)
            {
                _displayedValue = target;
                ApplyFillWidth();
                return;
            }
            double from = _displayedValue;
            float fromFloat = (float)from;
            float toFloat = (float)target;
            int duration = Mathf.Max(1, Mathf.RoundToInt(AetherEasing.SlowDuration(false) * Mathf.Abs(toFloat - fromFloat)));
            _animation = AetherAnimation.Animate(
                this,
                fromFloat,
                toFloat,
                duration,
                AetherEasing.Ease,
                v =>
                {
                    _displayedValue = Mathf.Clamp01(v);
                    ApplyFillWidth();
                });
        }

        private static double Clamp01(double value)
        {
            if (double.IsNaN(value))
            {
                return 0.0;
            }
            return Math.Max(0.0, Math.Min(1.0, value));
        }

        private void UpdateAccessible()
        {
            SetAccessibleText("Progress", Math.Round(_value * 100.0) + "%");
        }

        private void ApplyFillWidth()
        {
            if (_fill != null)
            {
                _fill.style.width = Length.Percent((float)Mathf.Clamp01((float)_displayedValue) * 100f);
            }
        }

        protected override void OnRefreshStyle()
        {
            ClearRootSurface();
            AetherSurfaceResolution resolution = ResolvedSurface;
            int radius = Mathf.Min(ResolveRadius(AetherRadiusShape.Micro), BarHeight / 2);
            AppliedRadiusPx = radius;
            AetherStyle.SetRadius(this, radius);
            AetherStyle.SetBorderless(this);
            style.backgroundColor = AetherColor.WithAlpha(AetherTokens.TrackInk(ThemeMode), resolution.TrackOpacity);
            SurfaceShellVisible = true;
            AppliedFillColor = style.backgroundColor.value;

            if (_fill != null)
            {
                AetherStyle.SetRadius(_fill, radius);
                AetherStyle.SetBorderless(_fill);
                _fill.style.backgroundColor = AetherColor.WithAlpha(
                    ResolveColor(AetherColorRole.Primary), resolution.ActionOpacity);
                ApplyFillWidth();
            }
        }
    }
}
