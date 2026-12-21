// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>Immutable summary entry: key, value, optional meta copy and semantic tone.</summary>
    public sealed class AetherSummaryItem
    {
        public string Key { get; private set; }
        public string Value { get; private set; }
        public string Meta { get; private set; }
        public AetherStatusTone Tone { get; private set; }

        public AetherSummaryItem(string key, string value)
            : this(key, value, string.Empty, AetherStatusTone.Neutral)
        {
        }

        public AetherSummaryItem(string key, string value, AetherStatusTone tone)
            : this(key, value, string.Empty, tone)
        {
        }

        public AetherSummaryItem(string key, string value, string meta, AetherStatusTone tone)
        {
            Key = key ?? string.Empty;
            Value = value ?? string.Empty;
            Meta = meta ?? string.Empty;
            Tone = tone;
        }
    }

    /// <summary>
    /// Key/value summary card with a title, optional note and status pill, and grid or row
    /// items using flat soft fills and the control radius. Each item value can carry a
    /// semantic tone; status tone colours blend over the fast transition unless reduced motion
    /// is active. The root surface follows ContainerMode (OFF by default: items keep their
    /// flat fills while the root shell is transparent) with PANEL radius.
    /// No border and no inner shadow.
    /// </summary>
    public sealed class AetherSummary : AetherElement
    {
        public const int SectionGap = 12;
        public const int StatusHeight = 24;
        public const int StatusPaddingHorizontal = 9;
        public const int ItemPaddingHorizontal = 12;
        public const int ItemPaddingVertical = 8;
        public const int ItemGap = 8;

        private sealed class ItemView
        {
            public VisualElement Root;
            public Label Key;
            public Label Meta;
            public Label Value;
        }

        private readonly Label _titleLabel;
        private readonly VisualElement _statusPill;
        private readonly Label _statusLabel;
        private readonly Label _noteLabel;
        private readonly VisualElement _itemsContainer;
        private readonly List<ItemView> _itemViews = new List<ItemView>();
        private readonly List<AetherSummaryItem> _items = new List<AetherSummaryItem>();
        private string _title = string.Empty;
        private string _note = string.Empty;
        private string _status = string.Empty;
        private AetherStatusTone _statusTone = AetherStatusTone.Neutral;
        private AetherStatusTone _previousStatusTone = AetherStatusTone.Neutral;
        private double _statusProgress = 1.0;
        private IVisualElementScheduledItem _statusAnimation;
        private AetherSummaryMode _mode = AetherSummaryMode.Rows;

        public AetherSummary(AetherTheme theme = null)
            : this(theme, string.Empty, string.Empty)
        {
        }

        public AetherSummary(AetherTheme theme, string title, string note)
            : base(theme)
        {
            focusable = false;
            _title = title ?? string.Empty;
            _note = note ?? string.Empty;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.minWidth = 240;

            VisualElement header = new VisualElement();
            header.name = "aether-summary-header";
            header.style.flexDirection = FlexDirection.Row;
            header.style.alignItems = Align.Center;
            header.style.justifyContent = Justify.SpaceBetween;
            Add(header);

            _titleLabel = new Label();
            _titleLabel.name = "aether-summary-title";
            _titleLabel.pickingMode = PickingMode.Ignore;
            _titleLabel.style.flexGrow = 1f;
            _titleLabel.style.flexShrink = 1f;
            header.Add(_titleLabel);

            _statusPill = new VisualElement();
            _statusPill.name = "aether-summary-status";
            _statusPill.style.flexDirection = FlexDirection.Row;
            _statusPill.style.alignItems = Align.Center;
            _statusPill.style.justifyContent = Justify.Center;
            _statusPill.style.height = StatusHeight;
            _statusPill.style.minHeight = StatusHeight;
            _statusPill.style.paddingLeft = StatusPaddingHorizontal;
            _statusPill.style.paddingRight = StatusPaddingHorizontal;
            _statusPill.style.marginLeft = 8;
            _statusPill.style.flexShrink = 0f;
            _statusPill.style.display = DisplayStyle.None;
            header.Add(_statusPill);

            _statusLabel = new Label();
            _statusLabel.name = "aether-summary-status-label";
            _statusLabel.pickingMode = PickingMode.Ignore;
            _statusPill.Add(_statusLabel);

            _noteLabel = new Label();
            _noteLabel.name = "aether-summary-note";
            _noteLabel.pickingMode = PickingMode.Ignore;
            _noteLabel.style.marginTop = 4;
            _noteLabel.style.whiteSpace = WhiteSpace.Normal;
            _noteLabel.style.display = DisplayStyle.None;
            Add(_noteLabel);

            _itemsContainer = new VisualElement();
            _itemsContainer.name = "aether-summary-items";
            _itemsContainer.style.marginTop = SectionGap;
            _itemsContainer.style.flexDirection = FlexDirection.Column;
            _itemsContainer.style.alignItems = Align.Stretch;
            Add(_itemsContainer);

            RefreshStyle();
        }

        public event Action<AetherStatusTone> StatusToneChanged;
        public event Action ItemsChanged;

        public string Title
        {
            get { return _title; }
            set
            {
                _title = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string Note
        {
            get { return _note; }
            set
            {
                _note = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string Status
        {
            get { return _status; }
            set
            {
                _status = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public AetherStatusTone StatusTone
        {
            get { return _statusTone; }
            set { SetStatus(_status, value); }
        }

        public double StatusProgress
        {
            get { return _statusProgress; }
        }

        public bool IsAnimating
        {
            get { return _statusAnimation != null; }
        }

        public AetherSummaryMode Mode
        {
            get { return _mode; }
            set
            {
                if (_mode == value)
                {
                    return;
                }
                _mode = value;
                RefreshStyle();
            }
        }

        public int ItemCount
        {
            get { return _items.Count; }
        }

        public IReadOnlyList<AetherSummaryItem> Items
        {
            get { return _items; }
        }

        public int EffectiveRadiusPx
        {
            get { return AppliedRadiusPx; }
        }

        public int ItemRadiusPx { get; private set; }
        public int StatusRadiusPx { get; private set; }
        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }

        public Color ContentBackgroundColor { get; private set; }
        public Color TitleColor { get; private set; }
        public Color NoteColor { get; private set; }
        public Color StatusFillColor { get; private set; }
        public Color StatusTextColor { get; private set; }
        public Color ItemFillColor { get; private set; }
        public Color KeyColor { get; private set; }
        public Color MetaColor { get; private set; }
        public Color ValueColor { get; private set; }

        public Label TitleElement
        {
            get { return _titleLabel; }
        }

        public Label NoteElement
        {
            get { return _noteLabel; }
        }

        public VisualElement StatusElement
        {
            get { return _statusPill; }
        }

        public Label StatusLabelElement
        {
            get { return _statusLabel; }
        }

        public VisualElement ItemsContainer
        {
            get { return _itemsContainer; }
        }

        public int AddItem(string key, string value)
        {
            return AddItem(new AetherSummaryItem(key, value));
        }

        public int AddItem(string key, string value, AetherStatusTone tone)
        {
            return AddItem(new AetherSummaryItem(key, value, tone));
        }

        public int AddItem(string key, string value, string meta, AetherStatusTone tone)
        {
            return AddItem(new AetherSummaryItem(key, value, meta, tone));
        }

        public int AddItem(AetherSummaryItem item)
        {
            if (item == null)
            {
                return -1;
            }
            _items.Add(item);
            RebuildItems();
            RefreshStyle();
            if (ItemsChanged != null)
            {
                ItemsChanged();
            }
            return _items.Count - 1;
        }

        public AetherSummaryItem ItemAt(int index)
        {
            return index >= 0 && index < _items.Count ? _items[index] : null;
        }

        public void ClearItems()
        {
            if (_items.Count == 0)
            {
                return;
            }
            _items.Clear();
            RebuildItems();
            RefreshStyle();
            if (ItemsChanged != null)
            {
                ItemsChanged();
            }
        }

        public VisualElement ItemElementAt(int index)
        {
            return index >= 0 && index < _itemViews.Count ? _itemViews[index].Root : null;
        }

        public Label ItemKeyLabelAt(int index)
        {
            return index >= 0 && index < _itemViews.Count ? _itemViews[index].Key : null;
        }

        public Label ItemValueLabelAt(int index)
        {
            return index >= 0 && index < _itemViews.Count ? _itemViews[index].Value : null;
        }

        public Label ItemMetaLabelAt(int index)
        {
            return index >= 0 && index < _itemViews.Count ? _itemViews[index].Meta : null;
        }

        public Color ItemBackgroundColorAt(int index)
        {
            return index >= 0 && index < _itemViews.Count
                ? _itemViews[index].Root.style.backgroundColor.value
                : Color.clear;
        }

        public Color ItemValueColorAt(int index)
        {
            return index >= 0 && index < _itemViews.Count
                ? _itemViews[index].Value.style.color.value
                : Color.clear;
        }

        public void SetStatus(string status, AetherStatusTone tone)
        {
            string nextStatus = status ?? string.Empty;
            bool statusChanged = !string.Equals(_status, nextStatus, StringComparison.Ordinal);
            bool toneChanged = _statusTone != tone;
            _status = nextStatus;
            if (toneChanged)
            {
                _previousStatusTone = _statusTone;
                _statusTone = tone;
                _statusProgress = 0.0;
                StartStatusAnimation();
            }
            RefreshStyle();
            if (toneChanged && StatusToneChanged != null)
            {
                StatusToneChanged(_statusTone);
            }
            if (statusChanged)
            {
                UpdateAccessible();
            }
        }

        public void SetStatusImmediate(string status, AetherStatusTone tone)
        {
            CancelStatusAnimation();
            _status = status ?? string.Empty;
            _previousStatusTone = tone;
            _statusTone = tone;
            _statusProgress = 1.0;
            RefreshStyle();
        }

        public void SetStatusProgress(double progress)
        {
            CancelStatusAnimation();
            _statusProgress = double.IsNaN(progress) ? 1.0 : Math.Max(0.0, Math.Min(1.0, progress));
            RefreshStyle();
        }

        protected override void ClearInteractionState()
        {
            CancelStatusAnimation();
            _statusProgress = 1.0;
        }

        private void CancelStatusAnimation()
        {
            AetherAnimation.Cancel(_statusAnimation);
            _statusAnimation = null;
        }

        private void StartStatusAnimation()
        {
            CancelStatusAnimation();
            if (ReducedMotion || panel == null)
            {
                _statusProgress = 1.0;
                return;
            }
            _statusAnimation = AetherAnimation.Animate(
                this,
                0f,
                1f,
                TransitionDurationMs,
                AetherEasing.Ease,
                value =>
                {
                    _statusProgress = Mathf.Clamp01(value);
                    RefreshStyle();
                });
            if (_statusAnimation == null)
            {
                _statusProgress = 1.0;
            }
        }

        private void RebuildItems()
        {
            _itemsContainer.Clear();
            _itemViews.Clear();
            for (int i = 0; i < _items.Count; i++)
            {
                AetherSummaryItem item = _items[i];
                VisualElement root = new VisualElement();
                root.name = "aether-summary-item-" + i;
                root.style.flexDirection = FlexDirection.Row;
                root.style.alignItems = Align.Center;

                VisualElement left = new VisualElement();
                left.name = "aether-summary-item-left";
                left.style.flexDirection = FlexDirection.Column;
                left.style.flexGrow = 1f;
                left.style.flexShrink = 1f;
                root.Add(left);

                Label key = new Label();
                key.name = "aether-summary-item-key";
                key.pickingMode = PickingMode.Ignore;
                left.Add(key);

                Label meta = new Label();
                meta.name = "aether-summary-item-meta";
                meta.pickingMode = PickingMode.Ignore;
                meta.style.display = DisplayStyle.None;
                left.Add(meta);

                Label value = new Label();
                value.name = "aether-summary-item-value";
                value.pickingMode = PickingMode.Ignore;
                value.style.flexShrink = 0f;
                value.style.marginLeft = 12;
                value.style.unityTextAlign = TextAnchor.MiddleRight;
                root.Add(value);

                ItemView view = new ItemView();
                view.Root = root;
                view.Key = key;
                view.Meta = meta;
                view.Value = value;
                _itemViews.Add(view);
                _itemsContainer.Add(root);
            }
        }

        private void UpdateAccessible()
        {
            AccessibleName = string.IsNullOrEmpty(_title) ? "Summary" : _title;
            string description = "Aether summary";
            if (!string.IsNullOrEmpty(_status))
            {
                description = description + " · " + _status;
            }
            AccessibleDescription = description;
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            bool containerVisible = ContainerShellEnabled;
            ApplyBaseSurface(true);
            ContentBackgroundColor = containerVisible ? application.FillColor : Color.clear;

            TitleColor = ResolveColor(AetherColorRole.Text);
            NoteColor = ResolveColor(AetherColorRole.Muted);
            KeyColor = ResolveColor(AetherColorRole.Muted);
            MetaColor = ResolveColor(AetherColorRole.Muted);
            ValueColor = ResolveColor(AetherColorRole.Text);
            ItemFillColor = AetherColor.WithAlpha(ResolveColor(AetherColorRole.Soft), resolution.SoftOpacity);

            float progress = Mathf.Clamp01((float)_statusProgress);
            Color previousFill;
            Color previousText;
            Color currentFill;
            Color currentText;
            AetherContentToneSupport.ResolvePill(_previousStatusTone, ResolveColor, resolution, out previousFill, out previousText);
            AetherContentToneSupport.ResolvePill(_statusTone, ResolveColor, resolution, out currentFill, out currentText);
            StatusFillColor = AetherContentToneSupport.Blend(previousFill, currentFill, progress);
            StatusTextColor = AetherContentToneSupport.Blend(previousText, currentText, progress);

            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;

            _titleLabel.text = _title;
            _titleLabel.style.display = string.IsNullOrEmpty(_title) ? DisplayStyle.None : DisplayStyle.Flex;
            AetherStyle.ApplyText(_titleLabel, ResolveTypography(AetherTypographyRole.Body), TitleColor);
            _titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _titleLabel.style.flexGrow = 1f;

            StatusRadiusPx = ResolveRadius(AetherRadiusShape.Micro);
            bool hasStatus = !string.IsNullOrEmpty(_status);
            _statusPill.style.display = hasStatus ? DisplayStyle.Flex : DisplayStyle.None;
            _statusPill.style.backgroundColor = StatusFillColor;
            _statusPill.style.height = StatusHeight;
            _statusPill.style.minHeight = StatusHeight;
            _statusPill.style.paddingLeft = StatusPaddingHorizontal;
            _statusPill.style.paddingRight = StatusPaddingHorizontal;
            AetherStyle.SetRadius(_statusPill, StatusRadiusPx);
            AetherStyle.SetBorderless(_statusPill);
            _statusLabel.text = _status;
            AetherStyle.ApplyText(_statusLabel, ResolveTypography(AetherTypographyRole.Caption), StatusTextColor);
            _statusLabel.style.unityFontStyleAndWeight = FontStyle.Bold;

            bool hasNote = !string.IsNullOrEmpty(_note);
            _noteLabel.text = _note;
            _noteLabel.style.display = hasNote ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_noteLabel, ResolveTypography(AetherTypographyRole.Caption), NoteColor);
            _noteLabel.style.marginTop = 4;
            _noteLabel.style.whiteSpace = WhiteSpace.Normal;

            bool hasItems = _items.Count > 0;
            _itemsContainer.style.display = hasItems ? DisplayStyle.Flex : DisplayStyle.None;
            _itemsContainer.style.marginTop = SectionGap;
            _itemsContainer.style.flexDirection = _mode == AetherSummaryMode.Grid ? FlexDirection.Row : FlexDirection.Column;
            _itemsContainer.style.flexWrap = _mode == AetherSummaryMode.Grid ? Wrap.Wrap : Wrap.NoWrap;
            _itemsContainer.style.alignItems = Align.Stretch;

            ItemRadiusPx = ResolveRadius(AetherRadiusShape.Control);
            for (int i = 0; i < _itemViews.Count; i++)
            {
                ItemView view = _itemViews[i];
                AetherSummaryItem item = _items[i];
                view.Root.style.flexDirection = FlexDirection.Row;
                view.Root.style.alignItems = Align.Center;
                view.Root.style.backgroundColor = ItemFillColor;
                view.Root.style.paddingLeft = ItemPaddingHorizontal;
                view.Root.style.paddingRight = ItemPaddingHorizontal;
                view.Root.style.paddingTop = ItemPaddingVertical;
                view.Root.style.paddingBottom = ItemPaddingVertical;
                if (_mode == AetherSummaryMode.Grid)
                {
                    view.Root.style.flexBasis = Length.Percent(47);
                    view.Root.style.flexGrow = 1f;
                    view.Root.style.marginRight = ItemGap;
                    view.Root.style.marginBottom = ItemGap;
                }
                else
                {
                    view.Root.style.flexBasis = Length.Percent(100);
                    view.Root.style.flexGrow = 0f;
                    view.Root.style.marginRight = 0;
                    view.Root.style.marginBottom = i < _itemViews.Count - 1 ? 4 : 0;
                }
                AetherStyle.SetRadius(view.Root, ItemRadiusPx);
                AetherStyle.SetBorderless(view.Root);

                view.Key.text = item.Key;
                AetherStyle.ApplyText(view.Key, ResolveTypography(AetherTypographyRole.Caption), KeyColor);
                bool hasMeta = !string.IsNullOrEmpty(item.Meta);
                view.Meta.text = item.Meta;
                view.Meta.style.display = hasMeta ? DisplayStyle.Flex : DisplayStyle.None;
                AetherStyle.ApplyText(view.Meta, ResolveTypography(AetherTypographyRole.Caption), MetaColor);

                Color valueColor = AetherContentToneSupport.ResolveValueText(item.Tone, ResolveColor);
                view.Value.text = item.Value;
                AetherStyle.ApplyText(view.Value, ResolveTypography(AetherTypographyRole.Body), valueColor);
                view.Value.style.unityFontStyleAndWeight = FontStyle.Bold;
                view.Value.style.unityTextAlign = TextAnchor.MiddleRight;
                view.Value.style.flexShrink = 0f;
                view.Value.style.marginLeft = 12;
            }
        }
    }
}
