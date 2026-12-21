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
    /// Detail page header combining a square cover (optional Texture2D with cover-fit and
    /// fade-in, or a generated folded-prism placeholder), eyebrow, wrapped title, wrapped
    /// description, meta row and action buttons. The cover always keeps its own soft fill and
    /// wash and is never hidden by ContainerMode. Layout switches from cover+content side by
    /// side to stacked when the available width drops below 436px. The root surface follows
    /// ContainerMode (OFF by default) with PANEL radius. No border and no inner shadow; the
    /// placeholder is generated geometry because UI Toolkit has no SVG renderer.
    /// </summary>
    public sealed class AetherDetailHeader : AetherElement
    {
        public const int CoverSize = 160;
        public const int CoverSizeSmall = 112;
        public const float StackWidthThreshold = 436f;
        public const int ContentGap = 20;
        public const int DescriptionMaxWidth = 768;
        public const int MetaColumnGap = 12;
        public const int MetaRowGap = 6;
        public const int ActionsGap = 8;
        public const int BlockGap = 8;

        private readonly VisualElement _cover;
        private readonly AetherSurfaceWashElement _coverWash;
        private readonly VisualElement _coverImage;
        private readonly VisualElement _content;
        private readonly Label _eyebrowLabel;
        private readonly Label _titleLabel;
        private readonly Label _descriptionLabel;
        private readonly VisualElement _metaContainer;
        private readonly VisualElement _actionsRow;
        private readonly List<Label> _metaLabels = new List<Label>();
        private readonly List<AetherButton> _actions = new List<AetherButton>();
        private readonly List<string> _meta = new List<string>();
        private string _eyebrow = string.Empty;
        private string _title = string.Empty;
        private string _description = string.Empty;
        private Texture2D _coverTexture;
        private double _coverProgress;
        private IVisualElementScheduledItem _coverAnimation;
        private float _layoutWidth;
        private bool _stacked;

        public AetherDetailHeader(AetherTheme theme = null)
            : this(theme, string.Empty, string.Empty)
        {
        }

        public AetherDetailHeader(AetherTheme theme, string title, string description)
            : base(theme)
        {
            focusable = false;
            _title = title ?? string.Empty;
            _description = description ?? string.Empty;
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.FlexEnd;

            _cover = new VisualElement();
            _cover.name = "aether-detail-cover";
            _cover.style.position = Position.Relative;
            _cover.style.overflow = Overflow.Hidden;
            _cover.style.flexShrink = 0f;
            _cover.style.width = CoverSize;
            _cover.style.height = CoverSize;
            _cover.generateVisualContent += OnGenerateCoverPlaceholder;
            Add(_cover);

            _coverWash = new AetherSurfaceWashElement();
            _coverWash.name = "aether-detail-cover-wash";
            _cover.Add(_coverWash);

            _coverImage = new VisualElement();
            _coverImage.name = "aether-detail-cover-image";
            _coverImage.pickingMode = PickingMode.Ignore;
            _coverImage.style.position = Position.Absolute;
            _coverImage.style.left = 0;
            _coverImage.style.top = 0;
            _coverImage.style.right = 0;
            _coverImage.style.bottom = 0;
            _coverImage.style.display = DisplayStyle.None;
            _cover.Add(_coverImage);

            _content = new VisualElement();
            _content.name = "aether-detail-content";
            _content.style.flexDirection = FlexDirection.Column;
            _content.style.alignItems = Align.Stretch;
            _content.style.flexGrow = 1f;
            _content.style.flexShrink = 1f;
            Add(_content);

            _eyebrowLabel = new Label();
            _eyebrowLabel.name = "aether-detail-eyebrow";
            _eyebrowLabel.pickingMode = PickingMode.Ignore;
            _eyebrowLabel.style.display = DisplayStyle.None;
            _content.Add(_eyebrowLabel);

            _titleLabel = new Label();
            _titleLabel.name = "aether-detail-title";
            _titleLabel.pickingMode = PickingMode.Ignore;
            _titleLabel.style.whiteSpace = WhiteSpace.Normal;
            _content.Add(_titleLabel);

            _descriptionLabel = new Label();
            _descriptionLabel.name = "aether-detail-description";
            _descriptionLabel.pickingMode = PickingMode.Ignore;
            _descriptionLabel.style.whiteSpace = WhiteSpace.Normal;
            _descriptionLabel.style.maxWidth = DescriptionMaxWidth;
            _descriptionLabel.style.display = DisplayStyle.None;
            _content.Add(_descriptionLabel);

            _metaContainer = new VisualElement();
            _metaContainer.name = "aether-detail-meta";
            _metaContainer.style.flexDirection = FlexDirection.Row;
            _metaContainer.style.flexWrap = Wrap.Wrap;
            _metaContainer.style.alignItems = Align.Center;
            _metaContainer.style.display = DisplayStyle.None;
            _content.Add(_metaContainer);

            _actionsRow = new VisualElement();
            _actionsRow.name = "aether-detail-actions";
            _actionsRow.style.flexDirection = FlexDirection.Row;
            _actionsRow.style.flexWrap = Wrap.Wrap;
            _actionsRow.style.alignItems = Align.Center;
            _actionsRow.style.marginTop = 4;
            _actionsRow.style.display = DisplayStyle.None;
            _content.Add(_actionsRow);

            RegisterCallback<GeometryChangedEvent>(evt =>
            {
                if (evt.newRect.width > 0f)
                {
                    SetLayoutWidth(evt.newRect.width);
                }
            });
            RefreshStyle();
        }

        public event Action<bool> CoverLoadedChanged;

        public string Eyebrow
        {
            get { return _eyebrow; }
            set
            {
                _eyebrow = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string Title
        {
            get { return _title; }
            set
            {
                _title = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                _description = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public int MetaCount
        {
            get { return _meta.Count; }
        }

        public IReadOnlyList<string> Meta
        {
            get { return _meta; }
        }

        public IReadOnlyList<AetherButton> Actions
        {
            get { return _actions; }
        }

        public int ActionCount
        {
            get { return _actions.Count; }
        }

        public Texture2D CoverTexture
        {
            get { return _coverTexture; }
        }

        public double CoverProgress
        {
            get { return _coverProgress; }
        }

        public bool IsAnimating
        {
            get { return _coverAnimation != null; }
        }

        public bool HasCoverImage
        {
            get { return _coverTexture != null; }
        }

        public bool PlaceholderVisible
        {
            get { return _coverTexture == null || _coverProgress < 0.999; }
        }

        public float LayoutWidth
        {
            get { return _layoutWidth; }
        }

        public bool IsStackedLayout
        {
            get { return _stacked; }
        }

        public int CoverSizePx
        {
            get { return _stacked ? CoverSizeSmall : CoverSize; }
        }

        public int CoverRadiusPx { get; private set; }
        public int EffectiveRadiusPx
        {
            get { return AppliedRadiusPx; }
        }

        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }

        public Color ContentBackgroundColor { get; private set; }
        public Color CoverBackgroundColor { get; private set; }
        public Color CoverPlaceholderColor { get; private set; }
        public Color EyebrowColor { get; private set; }
        public Color TitleColor { get; private set; }
        public Color DescriptionColor { get; private set; }
        public Color MetaColor { get; private set; }
        public float CoverImageOpacity { get; private set; }

        public VisualElement CoverElement
        {
            get { return _cover; }
        }

        public VisualElement CoverImageElement
        {
            get { return _coverImage; }
        }

        public AetherSurfaceWashElement CoverWashElement
        {
            get { return _coverWash; }
        }

        public VisualElement ContentElement
        {
            get { return _content; }
        }

        public Label EyebrowElement
        {
            get { return _eyebrowLabel; }
        }

        public Label TitleElement
        {
            get { return _titleLabel; }
        }

        public Label DescriptionElement
        {
            get { return _descriptionLabel; }
        }

        public VisualElement MetaElement
        {
            get { return _metaContainer; }
        }

        public IReadOnlyList<Label> MetaLabels
        {
            get { return _metaLabels; }
        }

        public VisualElement ActionsRow
        {
            get { return _actionsRow; }
        }

        public void SetMeta(IEnumerable<string> items)
        {
            _meta.Clear();
            if (items != null)
            {
                foreach (string item in items)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        _meta.Add(item);
                    }
                }
            }
            RebuildMeta();
            RefreshStyle();
        }

        public void AddMeta(string item)
        {
            if (string.IsNullOrEmpty(item))
            {
                return;
            }
            _meta.Add(item);
            RebuildMeta();
            RefreshStyle();
        }

        public void ClearMeta()
        {
            if (_meta.Count == 0)
            {
                return;
            }
            _meta.Clear();
            RebuildMeta();
            RefreshStyle();
        }

        public AetherButton AddAction(string label, AetherButtonVariant variant = AetherButtonVariant.Secondary)
        {
            AetherButton button = new AetherButton(label, variant, Theme);
            AddAction(button);
            return button;
        }

        public void AddAction(AetherButton button)
        {
            if (button == null || _actions.Contains(button))
            {
                return;
            }
            if (button.Theme != Theme)
            {
                button.SetTheme(Theme);
            }
            _actions.Add(button);
            _actionsRow.Add(button);
            button.SetEnabled(enabledSelf);
            RefreshStyle();
        }

        public bool RemoveAction(AetherButton button)
        {
            if (button == null || !_actions.Remove(button))
            {
                return false;
            }
            _actionsRow.Remove(button);
            RefreshStyle();
            return true;
        }

        public void ClearActions()
        {
            for (int i = 0; i < _actions.Count; i++)
            {
                _actionsRow.Remove(_actions[i]);
            }
            _actions.Clear();
            RefreshStyle();
        }

        public void SetLayoutWidth(float width)
        {
            _layoutWidth = Mathf.Max(0f, width);
            bool stacked = _layoutWidth > 0f && _layoutWidth < StackWidthThreshold;
            _stacked = stacked;
            ApplyLayout();
        }

        public void SetCoverImage(Texture2D texture)
        {
            _coverTexture = texture;
            CancelCoverAnimation();
            if (texture == null)
            {
                _coverProgress = 0.0;
                _coverImage.style.display = DisplayStyle.None;
            }
            else
            {
                _coverImage.style.backgroundImage = new StyleBackground(texture);
                _coverImage.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
                _coverImage.style.display = DisplayStyle.Flex;
                if (ReducedMotion || panel == null)
                {
                    _coverProgress = 1.0;
                }
                else
                {
                    _coverProgress = 0.0;
                    _coverAnimation = AetherAnimation.Animate(
                        this,
                        0f,
                        1f,
                        TransitionDurationMs,
                        AetherEasing.Ease,
                        value =>
                        {
                            _coverProgress = Mathf.Clamp01(value);
                            ApplyCoverProgress();
                        });
                    if (_coverAnimation == null)
                    {
                        _coverProgress = 1.0;
                    }
                }
            }
            ApplyCoverProgress();
            if (CoverLoadedChanged != null)
            {
                CoverLoadedChanged(_coverTexture != null);
            }
        }

        public void SetCoverProgress(double progress)
        {
            CancelCoverAnimation();
            _coverProgress = double.IsNaN(progress) ? 1.0 : Math.Max(0.0, Math.Min(1.0, progress));
            ApplyCoverProgress();
        }

        public AetherMeshData BuildCoverPlaceholderMesh(Rect rect)
        {
            AetherMeshAccumulator accumulator = new AetherMeshAccumulator();
            if (rect.width <= 0.001f || rect.height <= 0.001f || CoverPlaceholderColor.a <= 0.001f)
            {
                return AetherMeshData.Empty();
            }
            float cx = rect.x + rect.width * 0.5f;
            float cy = rect.y + rect.height * 0.5f;
            float half = Math.Min(rect.width, rect.height) * 0.28f;
            Vector2 top = new Vector2(cx, cy - half);
            Vector2 right = new Vector2(cx + half, cy);
            Vector2 bottom = new Vector2(cx, cy + half);
            Vector2 left = new Vector2(cx - half, cy);
            Vector2 center = new Vector2(cx, cy);
            Color baseColor = CoverPlaceholderColor;
            Color a1 = AetherColor.WithAlpha(baseColor, 0.34f);
            Color a2 = AetherColor.WithAlpha(baseColor, 0.24f);
            Color a3 = AetherColor.WithAlpha(baseColor, 0.20f);
            Color line = AetherColor.WithAlpha(baseColor, 0.45f);
            Color wing = AetherColor.WithAlpha(baseColor, 0.16f);
            accumulator.AddTriangle(top, a1, left, a2, center, a3);
            accumulator.AddTriangle(top, a1, center, a3, right, a2);
            accumulator.AddTriangle(center, a3, left, a2, bottom, a1);
            accumulator.AddTriangle(center, a3, bottom, a1, right, a2);
            accumulator.AddTriangle(
                left,
                wing,
                new Vector2(cx - half * 1.45f, cy),
                wing,
                new Vector2(cx, top.y - half * 0.1f),
                wing);
            accumulator.AddTriangle(
                right,
                wing,
                new Vector2(cx + half * 1.45f, cy),
                wing,
                new Vector2(cx, bottom.y + half * 0.1f),
                wing);
            accumulator.AddLine(top, bottom, 1.5f, line);
            return accumulator.ToMesh();
        }

        public override void SetTheme(AetherTheme theme)
        {
            base.SetTheme(theme);
            for (int i = 0; i < _actions.Count; i++)
            {
                if (_actions[i].Theme != Theme)
                {
                    _actions[i].SetTheme(Theme);
                }
            }
            RefreshStyle();
        }

        protected override void ClearInteractionState()
        {
            CancelCoverAnimation();
            _coverProgress = _coverTexture == null ? 0.0 : 1.0;
            ApplyCoverProgress();
        }

        private void CancelCoverAnimation()
        {
            AetherAnimation.Cancel(_coverAnimation);
            _coverAnimation = null;
        }

        private void RebuildMeta()
        {
            _metaContainer.Clear();
            _metaLabels.Clear();
            for (int i = 0; i < _meta.Count; i++)
            {
                Label label = new Label(_meta[i]);
                label.name = "aether-detail-meta-" + i;
                label.pickingMode = PickingMode.Ignore;
                label.style.marginRight = MetaColumnGap;
                label.style.marginBottom = MetaRowGap;
                _metaContainer.Add(label);
                _metaLabels.Add(label);
            }
        }

        private void ApplyCoverProgress()
        {
            CoverImageOpacity = Mathf.Clamp01((float)_coverProgress);
            if (_coverImage != null)
            {
                _coverImage.style.display = _coverTexture == null ? DisplayStyle.None : DisplayStyle.Flex;
                _coverImage.style.opacity = CoverImageOpacity;
            }
            if (_cover != null)
            {
                _cover.MarkDirtyRepaint();
            }
        }

        private void OnGenerateCoverPlaceholder(MeshGenerationContext context)
        {
            Rect rect = _cover.contentRect;
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return;
            }
            AetherMeshData mesh = BuildCoverPlaceholderMesh(rect);
            if (!mesh.IsEmpty)
            {
                AetherMeshBuilder.Apply(context, mesh);
            }
        }

        private void ApplyLayout()
        {
            int coverSize = _stacked ? CoverSizeSmall : CoverSize;
            _cover.style.width = coverSize;
            _cover.style.height = coverSize;
            if (_stacked)
            {
                style.flexDirection = FlexDirection.Column;
                style.alignItems = Align.FlexStart;
                _cover.style.marginRight = 0;
                _cover.style.marginBottom = ContentGap;
                _content.style.alignSelf = Align.Stretch;
                _content.style.alignItems = Align.Stretch;
            }
            else
            {
                style.flexDirection = FlexDirection.Row;
                style.alignItems = Align.FlexEnd;
                _cover.style.marginRight = ContentGap;
                _cover.style.marginBottom = 0;
                _content.style.alignSelf = Align.Stretch;
                _content.style.alignItems = Align.Stretch;
            }
            _content.style.flexDirection = FlexDirection.Column;
            _content.style.flexGrow = 1f;
            _content.style.flexShrink = 1f;
        }

        private void UpdateAccessible()
        {
            AccessibleName = string.IsNullOrEmpty(_title) ? "Detail header" : _title;
            AccessibleDescription = string.IsNullOrEmpty(_eyebrow)
                ? "Aether detail header"
                : "Aether detail header · " + _eyebrow;
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            bool containerVisible = ContainerShellEnabled;
            ApplyBaseSurface(true);
            ContentBackgroundColor = containerVisible ? application.FillColor : Color.clear;

            EyebrowColor = ResolveColor(AetherColorRole.Muted);
            TitleColor = ResolveColor(AetherColorRole.Text);
            DescriptionColor = ResolveColor(AetherColorRole.Muted);
            MetaColor = ResolveColor(AetherColorRole.Muted);
            CoverPlaceholderColor = ResolveColor(AetherColorRole.Muted);
            CoverBackgroundColor = AetherColor.WithAlpha(ResolveColor(AetherColorRole.Mist), resolution.SoftOpacity);

            style.flexDirection = _stacked ? FlexDirection.Column : FlexDirection.Row;
            style.alignItems = _stacked ? Align.FlexStart : Align.FlexEnd;

            CoverRadiusPx = ResolveRadius(AetherRadiusShape.Panel);
            _cover.style.backgroundColor = CoverBackgroundColor;
            AetherStyle.SetRadius(_cover, CoverRadiusPx);
            AetherStyle.SetBorderless(_cover);
            _cover.style.overflow = Overflow.Hidden;
            _cover.style.flexShrink = 0f;
            _cover.MarkDirtyRepaint();

            bool showWash = !HighContrast;
            if (_coverWash != null)
            {
                if (showWash)
                {
                    _coverWash.Configure(
                        CoverRadiusPx,
                        ResolveColor(AetherColorRole.Mist),
                        ResolveColor(AetherColorRole.Peach),
                        resolution.WashStartOpacity,
                        resolution.WashMiddleOpacity,
                        resolution.WashEndOpacity,
                        AetherTokens.HighlightColor(ThemeMode),
                        AetherTokens.HighlightOpacity(ThemeMode));
                }
                _coverWash.SetActive(showWash);
            }
            if (_coverImage != null)
            {
                _coverImage.style.borderTopLeftRadius = CoverRadiusPx;
                _coverImage.style.borderTopRightRadius = CoverRadiusPx;
                _coverImage.style.borderBottomLeftRadius = CoverRadiusPx;
                _coverImage.style.borderBottomRightRadius = CoverRadiusPx;
                _coverImage.style.display = _coverTexture == null ? DisplayStyle.None : DisplayStyle.Flex;
                _coverImage.style.opacity = Mathf.Clamp01((float)_coverProgress);
                if (_coverTexture != null)
                {
                    _coverImage.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
                }
            }

            bool hasEyebrow = !string.IsNullOrEmpty(_eyebrow);
            _eyebrowLabel.text = hasEyebrow ? _eyebrow.ToUpperInvariant() : string.Empty;
            _eyebrowLabel.style.display = hasEyebrow ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_eyebrowLabel, ResolveTypography(AetherTypographyRole.Caption), EyebrowColor);
            _eyebrowLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _eyebrowLabel.style.whiteSpace = WhiteSpace.Normal;

            bool hasTitle = !string.IsNullOrEmpty(_title);
            _titleLabel.text = _title;
            _titleLabel.style.display = hasTitle ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_titleLabel, ResolveTypography(AetherTypographyRole.PageTitle), TitleColor);
            _titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _titleLabel.style.whiteSpace = WhiteSpace.Normal;
            _titleLabel.style.marginTop = hasEyebrow ? BlockGap : 0;

            bool hasDescription = !string.IsNullOrEmpty(_description);
            _descriptionLabel.text = _description;
            _descriptionLabel.style.display = hasDescription ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_descriptionLabel, ResolveTypography(AetherTypographyRole.Control), DescriptionColor);
            _descriptionLabel.style.whiteSpace = WhiteSpace.Normal;
            _descriptionLabel.style.maxWidth = DescriptionMaxWidth;
            _descriptionLabel.style.marginTop = BlockGap;

            bool hasMeta = _metaLabels.Count > 0;
            _metaContainer.style.display = hasMeta ? DisplayStyle.Flex : DisplayStyle.None;
            _metaContainer.style.flexDirection = FlexDirection.Row;
            _metaContainer.style.flexWrap = Wrap.Wrap;
            _metaContainer.style.marginTop = hasMeta ? BlockGap : 0;
            for (int i = 0; i < _metaLabels.Count; i++)
            {
                Label label = _metaLabels[i];
                AetherStyle.ApplyText(label, ResolveTypography(AetherTypographyRole.Control), MetaColor);
                label.style.whiteSpace = WhiteSpace.Normal;
                label.style.marginRight = MetaColumnGap;
                label.style.marginBottom = MetaRowGap;
            }

            bool hasActions = _actions.Count > 0;
            _actionsRow.style.display = hasActions ? DisplayStyle.Flex : DisplayStyle.None;
            _actionsRow.style.flexDirection = FlexDirection.Row;
            _actionsRow.style.flexWrap = Wrap.Wrap;
            _actionsRow.style.marginTop = hasActions ? 4 : 0;
            for (int i = 0; i < _actions.Count; i++)
            {
                AetherButton button = _actions[i];
                button.SetEnabled(enabledSelf);
                button.style.marginRight = i < _actions.Count - 1 ? ActionsGap : 0;
                button.style.marginBottom = 4;
            }
            ApplyLayout();
        }
    }
}
