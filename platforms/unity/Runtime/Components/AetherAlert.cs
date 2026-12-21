// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    public enum AetherAlertTone
    {
        Info = 0,
        Success = 1,
        Warning = 2,
        Danger = 3,
    }

    /// <summary>
    /// Status alert banner with a leading status dot, optional bold title, multi-line body,
    /// soft status fill and control radius. It keeps its own surface independent of the
    /// container shell switch and draws no border or inner shadow.
    /// </summary>
    public sealed class AetherAlert : AetherElement
    {
        public const int MinHeight = 48;
        public const int PaddingVertical = 12;
        public const int PaddingHorizontal = 16;
        public const int ContentGap = 12;
        public const int DotSize = 8;

        private readonly VisualElement _dot;
        private readonly VisualElement _body;
        private readonly Label _titleLabel;
        private readonly Label _messageLabel;
        private string _title = string.Empty;
        private string _text = string.Empty;
        private AetherAlertTone _tone;

        public AetherAlert(string text, AetherAlertTone tone = AetherAlertTone.Info, AetherTheme theme = null)
            : base(theme)
        {
            _tone = tone;
            focusable = false;
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.minHeight = MinHeight;
            style.paddingTop = PaddingVertical;
            style.paddingBottom = PaddingVertical;
            style.paddingLeft = PaddingHorizontal;
            style.paddingRight = PaddingHorizontal;

            _dot = new VisualElement();
            _dot.name = "aether-alert-dot";
            _dot.pickingMode = PickingMode.Ignore;
            _dot.style.width = DotSize;
            _dot.style.height = DotSize;
            _dot.style.flexShrink = 0;
            _dot.style.marginRight = ContentGap;
            Add(_dot);

            _body = new VisualElement();
            _body.name = "aether-alert-body";
            _body.pickingMode = PickingMode.Ignore;
            _body.style.flexDirection = FlexDirection.Column;
            _body.style.flexGrow = 1f;
            Add(_body);

            _titleLabel = new Label();
            _titleLabel.name = "aether-alert-title";
            _titleLabel.style.display = DisplayStyle.None;
            _body.Add(_titleLabel);

            _messageLabel = new Label();
            _messageLabel.name = "aether-alert-message";
            _body.Add(_messageLabel);

            Text = text;
            RefreshStyle();
        }

        public string Title
        {
            get { return _title; }
            set
            {
                _title = value ?? string.Empty;
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public string Text
        {
            get { return _text; }
            set
            {
                _text = value ?? string.Empty;
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public AetherAlertTone Tone
        {
            get { return _tone; }
            set
            {
                _tone = value;
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public Color StatusDotColor { get; private set; }
        public Color TextColor { get; private set; }
        public Label TitleLabel
        {
            get { return _titleLabel; }
        }
        public Label MessageLabel
        {
            get { return _messageLabel; }
        }

        private void UpdateAccessible()
        {
            string name = string.IsNullOrEmpty(_title) ? _text : _title + " " + _text;
            SetAccessibleText(
                string.IsNullOrEmpty(name) ? "Alert" : name,
                "Aether " + _tone.ToString().ToLowerInvariant() + " alert");
        }

        protected override void OnRefreshStyle()
        {
            ClearRootSurface();
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            Color fill;
            Color textColor;
            Color dotColor;
            AetherColorRole tintRole;
            AetherColorRole pairRole;
            switch (_tone)
            {
                case AetherAlertTone.Success:
                    fill = AetherColor.WithAlpha(ResolveColor(AetherColorRole.SuccessSoft), resolution.StatusOpacity);
                    textColor = ResolveColor(AetherColorRole.Success);
                    dotColor = ResolveColor(AetherColorRole.Success);
                    tintRole = AetherColorRole.Mint;
                    pairRole = AetherColorRole.Mint;
                    break;
                case AetherAlertTone.Warning:
                    fill = AetherColor.WithAlpha(ResolveColor(AetherColorRole.WarningSoft), resolution.StatusOpacity);
                    textColor = ResolveColor(AetherColorRole.Warning);
                    dotColor = ResolveColor(AetherColorRole.Warning);
                    tintRole = AetherColorRole.Peach;
                    pairRole = AetherColorRole.Peach;
                    break;
                case AetherAlertTone.Danger:
                    fill = AetherColor.WithAlpha(ResolveColor(AetherColorRole.DangerSoft), resolution.StatusOpacity);
                    textColor = ResolveColor(AetherColorRole.Danger);
                    dotColor = ResolveColor(AetherColorRole.Danger);
                    tintRole = AetherColorRole.DangerSoft;
                    pairRole = AetherColorRole.DangerSoft;
                    break;
                default:
                    fill = application.FillColor;
                    textColor = ResolveColor(AetherColorRole.Text);
                    dotColor = ResolveColor(AetherColorRole.Accent);
                    tintRole = AetherColorRole.Mist;
                    pairRole = AetherColorRole.Peach;
                    break;
            }

            int radius = ResolveRadius(AetherRadiusShape.Control);
            ApplySurfaceVisual(fill, radius, true, ResolveColor(tintRole), ResolveColor(pairRole), true);
            TextColor = textColor;
            StatusDotColor = dotColor;

            AetherStyle.SetRadius(_dot, DotSize * 0.5f);
            _dot.style.backgroundColor = dotColor;

            bool hasTitle = !string.IsNullOrEmpty(_title);
            _titleLabel.text = _title;
            _titleLabel.style.display = hasTitle ? DisplayStyle.Flex : DisplayStyle.None;
            if (hasTitle)
            {
                AetherStyle.ApplyText(
                    _titleLabel,
                    ResolveTypography(AetherTypographyRole.Control),
                    textColor);
                _titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
                _titleLabel.style.marginBottom = Space(0);
            }

            _messageLabel.text = _text;
            AetherStyle.ApplyText(_messageLabel, ResolveTypography(AetherTypographyRole.Control), textColor);
        }
    }
}
