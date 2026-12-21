// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Management stat card with a muted label, semantic trend pill, large value, meta copy
    /// and optional footer. Trend tone colours blend over the fast transition unless reduced
    /// motion is active. The root surface follows ContainerMode (OFF by default: no background
    /// or wash while label, trend, value and copy stay rendered) with PANEL radius.
    /// No border and no inner shadow.
    /// </summary>
    public sealed class AetherStat : AetherElement
    {
        public const int ValueFontSize = 32;
        public const int TrendHeight = 24;
        public const int TrendPaddingHorizontal = 8;
        public const int FieldGap = 6;
        public const int HeaderGap = 12;

        private readonly VisualElement _headerRow;
        private readonly Label _labelLabel;
        private readonly VisualElement _trendPill;
        private readonly Label _trendLabel;
        private readonly Label _valueLabel;
        private readonly Label _metaLabel;
        private readonly Label _footerLabel;
        private string _label = string.Empty;
        private string _value = string.Empty;
        private string _trend = string.Empty;
        private AetherStatusTone _trendTone = AetherStatusTone.Neutral;
        private AetherStatusTone _previousTrendTone = AetherStatusTone.Neutral;
        private double _trendProgress = 1.0;
        private IVisualElementScheduledItem _trendAnimation;
        private string _meta = string.Empty;
        private string _footer = string.Empty;

        public AetherStat(AetherTheme theme = null)
            : this(theme, string.Empty, string.Empty)
        {
        }

        public AetherStat(AetherTheme theme, string label, string value)
            : base(theme)
        {
            focusable = false;
            _label = label ?? string.Empty;
            _value = value ?? string.Empty;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.minWidth = 240;

            _headerRow = new VisualElement();
            _headerRow.name = "aether-stat-header";
            _headerRow.style.flexDirection = FlexDirection.Row;
            _headerRow.style.alignItems = Align.Center;
            _headerRow.style.justifyContent = Justify.SpaceBetween;
            Add(_headerRow);

            _labelLabel = new Label();
            _labelLabel.name = "aether-stat-label";
            _labelLabel.pickingMode = PickingMode.Ignore;
            _labelLabel.style.flexGrow = 1f;
            _labelLabel.style.flexShrink = 1f;
            _headerRow.Add(_labelLabel);

            _trendPill = new VisualElement();
            _trendPill.name = "aether-stat-trend";
            _trendPill.style.flexDirection = FlexDirection.Row;
            _trendPill.style.alignItems = Align.Center;
            _trendPill.style.justifyContent = Justify.Center;
            _trendPill.style.height = TrendHeight;
            _trendPill.style.minHeight = TrendHeight;
            _trendPill.style.paddingLeft = TrendPaddingHorizontal;
            _trendPill.style.paddingRight = TrendPaddingHorizontal;
            _trendPill.style.marginLeft = HeaderGap;
            _trendPill.style.flexShrink = 0f;
            _trendPill.style.display = DisplayStyle.None;
            _headerRow.Add(_trendPill);

            _trendLabel = new Label();
            _trendLabel.name = "aether-stat-trend-label";
            _trendLabel.pickingMode = PickingMode.Ignore;
            _trendPill.Add(_trendLabel);

            _valueLabel = new Label();
            _valueLabel.name = "aether-stat-value";
            _valueLabel.pickingMode = PickingMode.Ignore;
            _valueLabel.style.marginTop = FieldGap;
            Add(_valueLabel);

            _metaLabel = new Label();
            _metaLabel.name = "aether-stat-meta";
            _metaLabel.pickingMode = PickingMode.Ignore;
            _metaLabel.style.marginTop = FieldGap;
            _metaLabel.style.display = DisplayStyle.None;
            _metaLabel.style.whiteSpace = WhiteSpace.Normal;
            Add(_metaLabel);

            _footerLabel = new Label();
            _footerLabel.name = "aether-stat-footer";
            _footerLabel.pickingMode = PickingMode.Ignore;
            _footerLabel.style.marginTop = FieldGap + 2;
            _footerLabel.style.display = DisplayStyle.None;
            _footerLabel.style.whiteSpace = WhiteSpace.Normal;
            Add(_footerLabel);

            RefreshStyle();
        }

        public event Action<AetherStatusTone> TrendToneChanged;

        public string Label
        {
            get { return _label; }
            set
            {
                _label = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string Value
        {
            get { return _value; }
            set
            {
                _value = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string Trend
        {
            get { return _trend; }
            set
            {
                _trend = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public AetherStatusTone TrendTone
        {
            get { return _trendTone; }
            set { SetTrendTone(value); }
        }

        public double TrendProgress
        {
            get { return _trendProgress; }
        }

        public bool IsAnimating
        {
            get { return _trendAnimation != null; }
        }

        public string Meta
        {
            get { return _meta; }
            set
            {
                _meta = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string Footer
        {
            get { return _footer; }
            set
            {
                _footer = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public int EffectiveRadiusPx
        {
            get { return AppliedRadiusPx; }
        }

        public int TrendRadiusPx { get; private set; }
        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }

        public Color ContentBackgroundColor { get; private set; }
        public Color LabelColor { get; private set; }
        public Color ValueColor { get; private set; }
        public Color MetaColor { get; private set; }
        public Color FooterColor { get; private set; }
        public Color TrendFillColor { get; private set; }
        public Color TrendTextColor { get; private set; }

        public VisualElement HeaderElement
        {
            get { return _headerRow; }
        }

        public Label LabelElement
        {
            get { return _labelLabel; }
        }

        public Label ValueElement
        {
            get { return _valueLabel; }
        }

        public VisualElement TrendElement
        {
            get { return _trendPill; }
        }

        public Label TrendLabelElement
        {
            get { return _trendLabel; }
        }

        public Label MetaElement
        {
            get { return _metaLabel; }
        }

        public Label FooterElement
        {
            get { return _footerLabel; }
        }

        public void SetTrendTone(AetherStatusTone tone)
        {
            if (_trendTone == tone)
            {
                return;
            }
            _previousTrendTone = _trendTone;
            _trendTone = tone;
            _trendProgress = 0.0;
            StartTrendAnimation();
            RefreshStyle();
            if (TrendToneChanged != null)
            {
                TrendToneChanged(_trendTone);
            }
        }

        public void SetTrendToneImmediate(AetherStatusTone tone)
        {
            CancelTrendAnimation();
            _previousTrendTone = tone;
            _trendTone = tone;
            _trendProgress = 1.0;
            RefreshStyle();
        }

        public void SetTrendProgress(double progress)
        {
            CancelTrendAnimation();
            _trendProgress = double.IsNaN(progress) ? 1.0 : Math.Max(0.0, Math.Min(1.0, progress));
            RefreshStyle();
        }

        protected override void ClearInteractionState()
        {
            CancelTrendAnimation();
            _trendProgress = 1.0;
        }

        private void CancelTrendAnimation()
        {
            AetherAnimation.Cancel(_trendAnimation);
            _trendAnimation = null;
        }

        private void StartTrendAnimation()
        {
            CancelTrendAnimation();
            if (ReducedMotion || panel == null)
            {
                _trendProgress = 1.0;
                return;
            }
            _trendAnimation = AetherAnimation.Animate(
                this,
                0f,
                1f,
                TransitionDurationMs,
                AetherEasing.Ease,
                value =>
                {
                    _trendProgress = Mathf.Clamp01(value);
                    RefreshStyle();
                });
            if (_trendAnimation == null)
            {
                _trendProgress = 1.0;
            }
        }

        private void UpdateAccessible()
        {
            AccessibleName = string.IsNullOrEmpty(_label) ? "Stat" : _label;
            string description = _value;
            if (!string.IsNullOrEmpty(_trend))
            {
                description = string.IsNullOrEmpty(description) ? _trend : description + " · " + _trend;
            }
            AccessibleDescription = string.IsNullOrEmpty(description) ? "Aether stat" : description;
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            bool containerVisible = ContainerShellEnabled;
            ApplyBaseSurface(true);
            ContentBackgroundColor = containerVisible ? application.FillColor : Color.clear;

            float progress = Mathf.Clamp01((float)_trendProgress);
            Color previousFill;
            Color previousText;
            Color currentFill;
            Color currentText;
            AetherContentToneSupport.ResolvePill(_previousTrendTone, ResolveColor, resolution, out previousFill, out previousText);
            AetherContentToneSupport.ResolvePill(_trendTone, ResolveColor, resolution, out currentFill, out currentText);
            TrendFillColor = AetherContentToneSupport.Blend(previousFill, currentFill, progress);
            TrendTextColor = AetherContentToneSupport.Blend(previousText, currentText, progress);
            LabelColor = ResolveColor(AetherColorRole.Muted);
            ValueColor = ResolveColor(AetherColorRole.Text);
            MetaColor = ResolveColor(AetherColorRole.Muted);
            FooterColor = ResolveColor(AetherColorRole.Muted);

            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;

            _headerRow.style.flexDirection = FlexDirection.Row;
            _headerRow.style.alignItems = Align.Center;
            _headerRow.style.justifyContent = Justify.SpaceBetween;

            _labelLabel.text = _label;
            _labelLabel.style.display = string.IsNullOrEmpty(_label) ? DisplayStyle.None : DisplayStyle.Flex;
            AetherStyle.ApplyText(_labelLabel, ResolveTypography(AetherTypographyRole.Control), LabelColor);
            _labelLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _labelLabel.style.flexGrow = 1f;

            int radius = ResolveRadius(AetherRadiusShape.Micro);
            TrendRadiusPx = radius;
            bool hasTrend = !string.IsNullOrEmpty(_trend);
            _trendPill.style.display = hasTrend ? DisplayStyle.Flex : DisplayStyle.None;
            _trendPill.style.backgroundColor = TrendFillColor;
            _trendPill.style.height = TrendHeight;
            _trendPill.style.minHeight = TrendHeight;
            _trendPill.style.paddingLeft = TrendPaddingHorizontal;
            _trendPill.style.paddingRight = TrendPaddingHorizontal;
            AetherStyle.SetRadius(_trendPill, radius);
            AetherStyle.SetBorderless(_trendPill);
            _trendLabel.text = _trend;
            AetherStyle.ApplyText(_trendLabel, ResolveTypography(AetherTypographyRole.Caption), TrendTextColor);
            _trendLabel.style.unityFontStyleAndWeight = FontStyle.Bold;

            _valueLabel.text = _value;
            _valueLabel.style.display = string.IsNullOrEmpty(_value) ? DisplayStyle.None : DisplayStyle.Flex;
            AetherStyle.ApplyText(_valueLabel, ResolveTypography(AetherTypographyRole.PageTitle), ValueColor);
            _valueLabel.style.fontSize = ValueFontSize;
            _valueLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _valueLabel.style.marginTop = FieldGap;

            bool hasMeta = !string.IsNullOrEmpty(_meta);
            _metaLabel.text = _meta;
            _metaLabel.style.display = hasMeta ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_metaLabel, ResolveTypography(AetherTypographyRole.Caption), MetaColor);
            _metaLabel.style.marginTop = FieldGap;
            _metaLabel.style.whiteSpace = WhiteSpace.Normal;

            bool hasFooter = !string.IsNullOrEmpty(_footer);
            _footerLabel.text = _footer;
            _footerLabel.style.display = hasFooter ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_footerLabel, ResolveTypography(AetherTypographyRole.Caption), FooterColor);
            _footerLabel.style.marginTop = FieldGap + 2;
            _footerLabel.style.whiteSpace = WhiteSpace.Normal;
        }
    }
}
