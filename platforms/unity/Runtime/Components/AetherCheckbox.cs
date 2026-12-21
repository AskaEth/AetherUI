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
    /// Checkbox with optional label, checked/indeterminate states, fast-duration mark
    /// transition and an adaptive L focus highlight drawn on the 20 × 20 box. Space toggles
    /// when focused; reduced motion jumps straight to the final state.
    /// </summary>
    public sealed class AetherCheckbox : AetherElement
    {
        public const int BoxSize = 20;
        public const int LabelGap = 8;
        public const float CheckStrokeWidth = 2.2f;
        private const float DisabledAlpha = 0.55f;

        private readonly VisualElement _box;
        private readonly VisualElement _mark;
        private readonly Label _label;
        private readonly AetherFocusRingElement _focusRing;
        private string _labelText = string.Empty;
        private bool _checked;
        private bool _indeterminate;
        private float _checkProgress;
        private float _markAlpha = 1f;
        private Color _markColor;
        private bool _hovered;
        private bool _pointerDown;
        private bool _keyboardFocus;
        private bool _showFocusRing;
        private IVisualElementScheduledItem _animation;

        public AetherCheckbox(AetherTheme theme = null, string label = "", bool initiallyChecked = false)
            : base(theme)
        {
            _labelText = label ?? string.Empty;
            _checked = initiallyChecked;
            _checkProgress = initiallyChecked ? 1f : 0f;
            focusable = true;
            tabIndex = 0;
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.flexShrink = 0;

            _box = new VisualElement();
            _box.name = "aether-checkbox-box";
            _box.pickingMode = PickingMode.Ignore;
            _box.style.width = BoxSize;
            _box.style.height = BoxSize;
            _box.style.minWidth = BoxSize;
            _box.style.minHeight = BoxSize;
            _box.style.flexShrink = 0;
            _box.style.position = Position.Relative;
            Add(_box);

            _mark = new VisualElement();
            _mark.name = "aether-checkbox-mark";
            _mark.pickingMode = PickingMode.Ignore;
            _mark.style.position = Position.Absolute;
            _mark.style.left = 0;
            _mark.style.top = 0;
            _mark.style.right = 0;
            _mark.style.bottom = 0;
            _mark.generateVisualContent += OnGenerateMark;
            _box.Add(_mark);

            _focusRing = new AetherFocusRingElement(AetherFocusPlacement.Inside);
            _focusRing.name = FocusRingName;
            _box.Add(_focusRing);

            _label = new Label();
            _label.name = "aether-checkbox-label";
            _label.pickingMode = PickingMode.Ignore;
            _label.style.marginLeft = LabelGap;
            Add(_label);

            InstallEvents();
            UpdateAccessible();
            RefreshStyle();
        }

        public AetherCheckbox(string label, AetherTheme theme = null)
            : this(theme, label, false)
        {
        }

        public event Action<bool> CheckedChanged;

        public string LabelText
        {
            get { return _labelText; }
            set
            {
                _labelText = value ?? string.Empty;
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public bool IsChecked
        {
            get { return _checked; }
        }

        public bool IsIndeterminate
        {
            get { return _indeterminate; }
        }

        public float CheckProgress
        {
            get { return _indeterminate ? 1f : _checkProgress; }
        }

        public bool IsHovered
        {
            get { return _hovered; }
        }

        public bool IsFocusRingVisible
        {
            get { return _showFocusRing || _keyboardFocus; }
        }

        public VisualElement BoxElement
        {
            get { return _box; }
        }

        public AetherFocusRingElement FocusRing
        {
            get { return _focusRing; }
        }

        public Color BoxColor { get; private set; }
        public Color MarkColor { get; private set; }
        public Color FocusAccent { get; private set; }
        public int EffectiveRadiusPx { get; private set; }

        public void Toggle()
        {
            if (!enabledSelf)
            {
                return;
            }
            if (_indeterminate)
            {
                SetIndeterminate(false);
                SetChecked(true, true);
            }
            else
            {
                SetChecked(!_checked, true);
            }
        }

        public void SetChecked(bool value)
        {
            SetChecked(value, true);
        }

        public void SetChecked(bool value, bool animate)
        {
            if (_checked == value && !_indeterminate)
            {
                if (!animate)
                {
                    SetCheckedImmediate(value);
                }
                return;
            }
            _indeterminate = false;
            _checked = value;
            AnimateProgress(value ? 1f : 0f, animate);
            UpdateAccessible();
            RefreshStyle();
            if (CheckedChanged != null)
            {
                CheckedChanged(_checked);
            }
        }

        public void SetCheckedImmediate(bool value)
        {
            bool changed = _checked != value || _indeterminate;
            CancelAnimation();
            _indeterminate = false;
            _checked = value;
            _checkProgress = value ? 1f : 0f;
            UpdateAccessible();
            RefreshStyle();
            if (changed && CheckedChanged != null)
            {
                CheckedChanged(_checked);
            }
        }

        public void SetIndeterminate(bool value)
        {
            if (_indeterminate == value)
            {
                return;
            }
            CancelAnimation();
            _indeterminate = value;
            if (value)
            {
                _checked = false;
                _checkProgress = 1f;
            }
            else
            {
                _checkProgress = _checked ? 1f : 0f;
            }
            UpdateAccessible();
            RefreshStyle();
        }

        public void SetHovered(bool hovered)
        {
            _hovered = hovered && enabledSelf;
            RefreshStyle();
        }

        public void SetShowFocusRing(bool show)
        {
            _showFocusRing = show;
            RefreshStyle();
        }

        protected override void ClearInteractionState()
        {
            _hovered = false;
            _pointerDown = false;
            _keyboardFocus = false;
            _showFocusRing = false;
            CancelAnimation();
            _checkProgress = (_indeterminate || _checked) ? 1f : 0f;
        }

        private void CancelAnimation()
        {
            AetherAnimation.Cancel(_animation);
            _animation = null;
        }

        private void AnimateProgress(float target, bool animate)
        {
            CancelAnimation();
            if (!animate || ReducedMotion || panel == null)
            {
                _checkProgress = target;
                return;
            }
            float from = _checkProgress;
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
                    _checkProgress = Mathf.Clamp01(v);
                    if (_mark != null)
                    {
                        _mark.MarkDirtyRepaint();
                    }
                });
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
                if (!enabledSelf)
                {
                    return;
                }
                if (evt.keyCode == KeyCode.Space)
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
            string name = string.IsNullOrEmpty(_labelText) ? "Checkbox" : _labelText;
            string description = _indeterminate ? "Indeterminate" : (_checked ? "Checked" : "Unchecked");
            SetAccessibleText(name, description);
        }

        private void OnGenerateMark(MeshGenerationContext context)
        {
            float progress = Mathf.Clamp01(_indeterminate ? 1f : _checkProgress);
            if (progress <= 0.001f)
            {
                return;
            }
            Rect rect = _mark.contentRect;
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return;
            }
            float cx = rect.x + rect.width * 0.5f;
            float cy = rect.y + rect.height * 0.5f;
            float minSide = Mathf.Min(rect.width, rect.height);
            List<Vector2> points = new List<Vector2>();
            if (_indeterminate)
            {
                float half = minSide * 0.25f;
                points.Add(new Vector2(cx - half, cy));
                points.Add(new Vector2(cx + half, cy));
            }
            else
            {
                float half = minSide * 0.5f;
                points.Add(new Vector2(cx - 0.30f * half * progress, cy + 0.02f * half * progress));
                points.Add(new Vector2(cx - 0.07f * half * progress, cy + 0.25f * half * progress));
                points.Add(new Vector2(cx + 0.33f * half * progress, cy - 0.24f * half * progress));
            }
            AetherMeshData mesh = AetherMeshBuilder.BuildPolyline(points, _markColor, CheckStrokeWidth, _markAlpha);
            AetherMeshBuilder.Apply(context, mesh);
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            ClearRootSurface();
            style.opacity = enabledSelf ? 1f : DisabledAlpha;

            AetherSurfaceResolution resolution = ResolvedSurface;
            int radius = ResolveRadius(AetherRadiusShape.Micro);
            EffectiveRadiusPx = radius;

            Color offColor = AetherTokens.TrackInk(ThemeMode);
            Color onColor = resolution.Translucent ? AetherTokens.ActionInk(ThemeMode) : ResolveColor(AetherColorRole.Primary);
            Color fillColor = AetherColor.Mix(offColor, onColor, _checkProgress);
            float offAlpha = resolution.Translucent ? resolution.TrackOpacity : 1f;
            float onAlpha = resolution.Translucent ? resolution.ActionOpacity : 1f;
            float fillAlpha = Mathf.Lerp(offAlpha, onAlpha, _checkProgress);
            Color boxFill = AetherColor.WithAlpha(fillColor, fillAlpha);
            if (_hovered && enabledSelf)
            {
                float hoverAlpha = AetherStyle.HoverOverlayOpacity(resolution.SurfaceMode, ThemeMode);
                boxFill = AetherStyle.Over(boxFill, ResolveColor(AetherColorRole.Mist), hoverAlpha);
            }

            if (_box != null)
            {
                AetherStyle.SetRadius(_box, radius);
                AetherStyle.SetBorderless(_box);
                _box.style.backgroundColor = boxFill;
                BoxColor = boxFill;
            }

            _markColor = ResolveColor(AetherColorRole.OnPrimary);
            _markAlpha = (_indeterminate || _checkProgress > 0.001f) ? 1f : 0f;
            MarkColor = _markColor;
            if (_mark != null)
            {
                _mark.MarkDirtyRepaint();
            }

            Color accent = _checkProgress > 0.001f
                ? AetherFocusHighlight.AdaptiveFillHighlight(fillColor, ResolveColor(AetherColorRole.OnPrimary))
                : ResolveColor(AetherColorRole.Primary);
            FocusAccent = accent;
            UpdateFocusRing(_focusRing, IsFocusRingVisible, accent, radius);

            if (_label != null)
            {
                _label.text = _labelText;
                _label.style.display = string.IsNullOrEmpty(_labelText) ? DisplayStyle.None : DisplayStyle.Flex;
                AetherStyle.ApplyText(_label, ResolveTypography(AetherTypographyRole.Control), ResolveColor(AetherColorRole.Text));
                _label.style.marginLeft = LabelGap;
            }
            ApplyTransitionsTo(_box);
        }
    }
}
