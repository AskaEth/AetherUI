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
    /// Mutual-exclusion group for AetherRadio; selecting one radio clears the others.
    /// Orientation defaults to horizontal and can be switched to vertical; ApplyLayout
    /// configures a host container's flex direction and radio margins.
    /// </summary>
    public sealed class AetherRadioGroup
    {
        public const int DefaultGap = 8;
        private readonly List<AetherRadio> _radios = new List<AetherRadio>();
        private AetherOrientation _orientation = AetherOrientation.Horizontal;
        private int _gap = DefaultGap;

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
                ApplyItemMargins();
            }
        }

        public int Gap
        {
            get { return _gap; }
            set
            {
                _gap = value < 0 ? 0 : value;
                ApplyItemMargins();
            }
        }

        public void SetOrientation(AetherOrientation orientation)
        {
            Orientation = orientation;
        }

        public void SetOrientationKey(string key)
        {
            Orientation = AetherOrientations.FromKey(key);
        }

        /// <summary>
        /// Configures a host container for the group's orientation and applies the gap as
        /// margins between radios. Vertical stacks left-aligned; horizontal wraps rows.
        /// </summary>
        public void ApplyLayout(VisualElement container)
        {
            if (container != null)
            {
                bool vertical = _orientation == AetherOrientation.Vertical;
                container.style.flexDirection = vertical ? FlexDirection.Column : FlexDirection.Row;
                container.style.flexWrap = vertical ? Wrap.NoWrap : Wrap.Wrap;
                container.style.alignItems = vertical ? Align.FlexStart : Align.Center;
            }
            ApplyItemMargins();
        }

        private void ApplyItemMargins()
        {
            bool vertical = _orientation == AetherOrientation.Vertical;
            for (int i = 0; i < _radios.Count; i++)
            {
                AetherRadio radio = _radios[i];
                if (radio == null)
                {
                    continue;
                }
                bool hasNext = i < _radios.Count - 1;
                if (vertical)
                {
                    radio.style.marginRight = 0;
                    radio.style.marginBottom = hasNext ? _gap : 0;
                }
                else
                {
                    radio.style.marginBottom = 0;
                    radio.style.marginRight = hasNext ? _gap : 0;
                }
            }
        }

        public IReadOnlyList<AetherRadio> Radios
        {
            get { return _radios; }
        }

        public AetherRadio SelectedRadio
        {
            get
            {
                for (int i = 0; i < _radios.Count; i++)
                {
                    if (_radios[i].IsSelected)
                    {
                        return _radios[i];
                    }
                }
                return null;
            }
        }

        public int SelectedIndex
        {
            get
            {
                for (int i = 0; i < _radios.Count; i++)
                {
                    if (_radios[i].IsSelected)
                    {
                        return i;
                    }
                }
                return -1;
            }
        }

        public void Add(AetherRadio radio)
        {
            if (radio == null || _radios.Contains(radio))
            {
                return;
            }
            if (radio.Group != null)
            {
                radio.Group.Remove(radio);
            }
            _radios.Add(radio);
            radio.AttachGroup(this);
            if (radio.IsSelected)
            {
                EnsureSingleSelection(radio, false);
            }
            ApplyItemMargins();
        }

        public void Remove(AetherRadio radio)
        {
            if (radio == null || !_radios.Remove(radio))
            {
                return;
            }
            radio.DetachGroup(this);
            radio.style.marginRight = 0;
            radio.style.marginBottom = 0;
            ApplyItemMargins();
        }

        internal void EnsureSingleSelection(AetherRadio selected, bool animate)
        {
            for (int i = 0; i < _radios.Count; i++)
            {
                AetherRadio radio = _radios[i];
                if (radio != selected && radio.IsSelected)
                {
                    radio.ClearSelectedByGroup(animate);
                }
            }
        }
    }

    /// <summary>
    /// Radio button with optional label and a 20 × 20 circular box (square under radius mode
    /// none). Selecting one radio in an AetherRadioGroup clears its siblings. Selected boxes
    /// use the adaptive L focus highlight; Space selects when focused.
    /// </summary>
    public sealed class AetherRadio : AetherElement
    {
        public const int BoxSize = 20;
        public const int DotSize = 8;
        public const int LabelGap = 8;
        private const float DisabledAlpha = 0.55f;

        private readonly VisualElement _box;
        private readonly VisualElement _dot;
        private readonly Label _label;
        private readonly AetherFocusRingElement _focusRing;
        private string _labelText = string.Empty;
        private bool _selected;
        private float _selectionProgress;
        private bool _hovered;
        private bool _pointerDown;
        private bool _keyboardFocus;
        private bool _showFocusRing;
        private AetherRadioGroup _group;
        private IVisualElementScheduledItem _animation;

        public AetherRadio(AetherTheme theme = null, string label = "", bool initiallySelected = false)
            : base(theme)
        {
            _labelText = label ?? string.Empty;
            _selected = initiallySelected;
            _selectionProgress = initiallySelected ? 1f : 0f;
            focusable = true;
            tabIndex = 0;
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.flexShrink = 0;

            _box = new VisualElement();
            _box.name = "aether-radio-box";
            _box.pickingMode = PickingMode.Ignore;
            _box.style.width = BoxSize;
            _box.style.height = BoxSize;
            _box.style.minWidth = BoxSize;
            _box.style.minHeight = BoxSize;
            _box.style.flexShrink = 0;
            _box.style.position = Position.Relative;
            Add(_box);

            _dot = new VisualElement();
            _dot.name = "aether-radio-dot";
            _dot.pickingMode = PickingMode.Ignore;
            _dot.style.position = Position.Absolute;
            _dot.style.width = DotSize;
            _dot.style.height = DotSize;
            _dot.style.left = (BoxSize - DotSize) * 0.5f;
            _dot.style.top = (BoxSize - DotSize) * 0.5f;
            _box.Add(_dot);

            _focusRing = new AetherFocusRingElement(AetherFocusPlacement.Inside);
            _focusRing.name = FocusRingName;
            _box.Add(_focusRing);

            _label = new Label();
            _label.name = "aether-radio-label";
            _label.pickingMode = PickingMode.Ignore;
            _label.style.marginLeft = LabelGap;
            Add(_label);

            InstallEvents();
            UpdateAccessible();
            RefreshStyle();
        }

        public AetherRadio(string label, AetherTheme theme = null)
            : this(theme, label, false)
        {
        }

        public event Action<bool> SelectionChanged;

        public AetherRadioGroup Group
        {
            get { return _group; }
        }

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

        public bool IsSelected
        {
            get { return _selected; }
        }

        public float SelectionProgress
        {
            get { return _selectionProgress; }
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

        public VisualElement DotElement
        {
            get { return _dot; }
        }

        public AetherFocusRingElement FocusRing
        {
            get { return _focusRing; }
        }

        public Color BoxColor { get; private set; }
        public Color DotColor { get; private set; }
        public Color FocusAccent { get; private set; }
        public int EffectiveRadiusPx { get; private set; }

        public void Select()
        {
            if (enabledSelf)
            {
                SetSelected(true, true);
            }
        }

        public void SetSelected(bool value)
        {
            SetSelected(value, true);
        }

        public void SetSelected(bool value, bool animate)
        {
            if (value && _group != null)
            {
                _group.EnsureSingleSelection(this, animate);
            }
            bool changed = _selected != value;
            _selected = value;
            AnimateProgress(value ? 1f : 0f, animate);
            UpdateAccessible();
            RefreshStyle();
            if (changed && SelectionChanged != null)
            {
                SelectionChanged(_selected);
            }
        }

        public void SetSelectedImmediate(bool value)
        {
            if (value && _group != null)
            {
                _group.EnsureSingleSelection(this, false);
            }
            bool changed = _selected != value;
            CancelAnimation();
            _selected = value;
            _selectionProgress = value ? 1f : 0f;
            UpdateAccessible();
            RefreshStyle();
            if (changed && SelectionChanged != null)
            {
                SelectionChanged(_selected);
            }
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

        internal void AttachGroup(AetherRadioGroup group)
        {
            _group = group;
        }

        internal void DetachGroup(AetherRadioGroup group)
        {
            if (_group == group)
            {
                _group = null;
            }
        }

        internal void ClearSelectedByGroup(bool animate)
        {
            if (!_selected)
            {
                return;
            }
            _selected = false;
            AnimateProgress(0f, animate);
            UpdateAccessible();
            RefreshStyle();
        }

        protected override void ClearInteractionState()
        {
            _hovered = false;
            _pointerDown = false;
            _keyboardFocus = false;
            _showFocusRing = false;
            CancelAnimation();
            _selectionProgress = _selected ? 1f : 0f;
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
                _selectionProgress = target;
                return;
            }
            float from = _selectionProgress;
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
                    _selectionProgress = Mathf.Clamp01(v);
                    RefreshStyle();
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
                    SetSelected(true, true);
                }
            });
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (enabledSelf && evt.keyCode == KeyCode.Space)
                {
                    SetSelected(true, true);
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
            string name = string.IsNullOrEmpty(_labelText) ? "Radio" : _labelText;
            SetAccessibleText(name, _selected ? "Selected" : "Not selected");
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            ClearRootSurface();
            style.opacity = enabledSelf ? 1f : DisabledAlpha;

            AetherSurfaceResolution resolution = ResolvedSurface;
            bool squared = EffectiveRadiusMode == AetherRadiusMode.None;
            float boxRadius = squared ? 0f : BoxSize * 0.5f;
            float dotRadius = squared ? 0f : DotSize * 0.5f;
            EffectiveRadiusPx = Mathf.RoundToInt(boxRadius);

            Color offColor = AetherTokens.TrackInk(ThemeMode);
            Color onColor = resolution.Translucent ? AetherTokens.ActionInk(ThemeMode) : ResolveColor(AetherColorRole.Primary);
            Color fillColor = AetherColor.Mix(offColor, onColor, _selectionProgress);
            float offAlpha = resolution.Translucent ? resolution.TrackOpacity : 1f;
            float onAlpha = resolution.Translucent ? resolution.ActionOpacity : 1f;
            float fillAlpha = Mathf.Lerp(offAlpha, onAlpha, _selectionProgress);
            Color boxFill = AetherColor.WithAlpha(fillColor, fillAlpha);
            if (_hovered && enabledSelf)
            {
                float hoverAlpha = AetherStyle.HoverOverlayOpacity(resolution.SurfaceMode, ThemeMode);
                boxFill = AetherStyle.Over(boxFill, ResolveColor(AetherColorRole.Mist), hoverAlpha);
            }

            if (_box != null)
            {
                AetherStyle.SetRadius(_box, boxRadius);
                AetherStyle.SetBorderless(_box);
                _box.style.backgroundColor = boxFill;
                BoxColor = boxFill;
            }

            Color onPrimary = ResolveColor(AetherColorRole.OnPrimary);
            if (_dot != null)
            {
                AetherStyle.SetRadius(_dot, dotRadius);
                AetherStyle.SetBorderless(_dot);
                _dot.style.backgroundColor = onPrimary;
                _dot.style.opacity = Mathf.Clamp01(_selectionProgress);
                DotColor = onPrimary;
            }

            Color accent = _selectionProgress > 0.001f
                ? AetherFocusHighlight.AdaptiveFillHighlight(fillColor, onPrimary)
                : ResolveColor(AetherColorRole.Primary);
            FocusAccent = accent;
            UpdateFocusRing(_focusRing, IsFocusRingVisible, accent, EffectiveRadiusPx);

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
