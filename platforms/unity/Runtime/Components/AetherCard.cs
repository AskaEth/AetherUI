// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Frosted glass card/panel. The container surface follows ContainerMode (OFF by default),
    /// padding/density and the panel radius bucket stay applied when the shell is off, and a
    /// selectable Mist/Iris/Peach/Mint tint feeds the wash overlay.
    /// </summary>
    public sealed class AetherCard : AetherElement
    {
        private readonly Label _titleLabel;
        private string _title = string.Empty;

        public AetherColorRole TintRole { get; private set; }

        public AetherCard(AetherTheme theme = null)
            : this(string.Empty, theme)
        {
        }

        public AetherCard(string title, AetherTheme theme = null)
            : base(theme)
        {
            TintRole = AetherColorRole.Mist;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            _titleLabel = new Label();
            _titleLabel.name = "aether-card-title";
            _titleLabel.style.display = DisplayStyle.None;
            Add(_titleLabel);
            Title = title;
            RefreshStyle();
        }

        public string Title
        {
            get { return _title; }
            set
            {
                _title = value ?? string.Empty;
                if (_titleLabel != null)
                {
                    _titleLabel.text = _title;
                }
                RefreshStyle();
            }
        }

        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }

        public int ContentPadding
        {
            get { return CardPadding; }
        }

        public Label TitleLabel
        {
            get { return _titleLabel; }
        }

        public void SetTintRole(AetherColorRole role)
        {
            TintRole = role;
            RefreshTree();
        }

        public void AddContent(VisualElement child)
        {
            if (child != null)
            {
                Add(child);
            }
        }

        protected override void OnRefreshStyle()
        {
            int padding = CardPadding;
            style.paddingTop = padding;
            style.paddingBottom = padding;
            style.paddingLeft = padding;
            style.paddingRight = padding;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;

            AetherSurfaceApplication application = SurfaceApplication;
            bool visible = ContainerShellEnabled;
            int radius = ResolveRadius(AetherRadiusShape.Panel);
            Color tint = ResolveColor(TintRole);
            Color pair = ResolveColor(AetherTokens.TintPair(TintRole));
            ApplySurfaceVisual(application.FillColor, radius, visible, tint, pair, true);

            if (_titleLabel != null)
            {
                bool hasTitle = !string.IsNullOrEmpty(_title);
                _titleLabel.text = _title;
                _titleLabel.style.display = hasTitle ? DisplayStyle.Flex : DisplayStyle.None;
                if (hasTitle)
                {
                    AetherStyle.ApplyText(
                        _titleLabel,
                        ResolveTypography(AetherTypographyRole.SectionTitle),
                        ResolveColor(AetherColorRole.Text));
                    _titleLabel.style.marginBottom = Space(2);
                }
            }
        }
    }
}
