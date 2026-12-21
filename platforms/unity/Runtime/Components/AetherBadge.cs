// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    public enum AetherBadgeTone
    {
        Neutral = 0,
        Success = 1,
        Warning = 2,
        Danger = 3,
    }

    /// <summary>
    /// Compact status badge with neutral/success/warning/danger tones, caption typography,
    /// micro radius and a soft status fill. Controls keep their own surface independent of
    /// the container shell switch; no border and no inner shadow are drawn.
    /// </summary>
    public sealed class AetherBadge : AetherElement
    {
        public const int BadgeHeight = 24;
        public const int HorizontalPadding = 9;

        private readonly Label _label;
        private string _text = string.Empty;
        private AetherBadgeTone _tone;

        public AetherBadge(string text, AetherBadgeTone tone = AetherBadgeTone.Neutral, AetherTheme theme = null)
            : base(theme)
        {
            _tone = tone;
            focusable = false;
            style.height = BadgeHeight;
            style.minHeight = BadgeHeight;
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.justifyContent = Justify.Center;
            style.alignSelf = Align.FlexStart;
            style.flexShrink = 0;
            _label = new Label();
            _label.name = "aether-badge-label";
            _label.pickingMode = PickingMode.Ignore;
            Add(_label);
            Text = text;
            RefreshStyle();
        }

        public string Text
        {
            get { return _text; }
            set
            {
                _text = value ?? string.Empty;
                if (_label != null)
                {
                    _label.text = _text;
                }
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public AetherBadgeTone Tone
        {
            get { return _tone; }
            set
            {
                _tone = value;
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public Label LabelElement
        {
            get { return _label; }
        }

        public Color TextColor { get; private set; }

        private void UpdateAccessible()
        {
            SetAccessibleText(
                string.IsNullOrEmpty(_text) ? "Badge" : _text,
                "Aether " + _tone.ToString().ToLowerInvariant() + " badge");
        }

        protected override void OnRefreshStyle()
        {
            ClearRootSurface();
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            Color fill;
            Color textColor;
            AetherColorRole tintRole;
            AetherColorRole pairRole;
            switch (_tone)
            {
                case AetherBadgeTone.Success:
                    fill = AetherColor.WithAlpha(ResolveColor(AetherColorRole.SuccessSoft), resolution.StatusOpacity);
                    textColor = ResolveColor(AetherColorRole.Success);
                    tintRole = AetherColorRole.Mint;
                    pairRole = AetherColorRole.Mint;
                    break;
                case AetherBadgeTone.Warning:
                    fill = AetherColor.WithAlpha(ResolveColor(AetherColorRole.WarningSoft), resolution.StatusOpacity);
                    textColor = ResolveColor(AetherColorRole.Warning);
                    tintRole = AetherColorRole.Peach;
                    pairRole = AetherColorRole.Peach;
                    break;
                case AetherBadgeTone.Danger:
                    fill = AetherColor.WithAlpha(ResolveColor(AetherColorRole.DangerSoft), resolution.StatusOpacity);
                    textColor = ResolveColor(AetherColorRole.Danger);
                    tintRole = AetherColorRole.DangerSoft;
                    pairRole = AetherColorRole.DangerSoft;
                    break;
                default:
                    fill = application.FillColor;
                    textColor = ResolveColor(AetherColorRole.Text);
                    tintRole = AetherColorRole.Mist;
                    pairRole = AetherColorRole.Peach;
                    break;
            }

            int radius = ResolveRadius(AetherRadiusShape.Micro);
            ApplySurfaceVisual(
                fill,
                radius,
                true,
                ResolveColor(tintRole),
                ResolveColor(pairRole),
                true);
            TextColor = textColor;

            style.paddingLeft = HorizontalPadding;
            style.paddingRight = HorizontalPadding;
            if (_label != null)
            {
                _label.text = _text;
                AetherStyle.ApplyText(_label, ResolveTypography(AetherTypographyRole.Caption), textColor);
                _label.style.unityFontStyleAndWeight = FontStyle.Bold;
            }
        }
    }
}
