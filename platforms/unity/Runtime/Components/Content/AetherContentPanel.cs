// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Generic content/text panel with a title, wrapped body copy and an action row.
    /// Align (Left by default, Center or Right) aligns the title, body copy and the wrapping
    /// action row. The root surface follows ContainerMode (OFF by default: no container
    /// background/wash while title, body and actions stay rendered) with PANEL radius and
    /// density padding. No border and no inner shadow.
    /// </summary>
    public sealed class AetherContentPanel : AetherElement
    {
        public const int SectionGap = 8;
        public const int ActionsGap = 8;
        public const int ActionsExtraTop = 4;
        public const int TitleFontSize = 17;
        public const int BodyFontSize = 14;
        public const int PreferredContentWidth = 384;

        private readonly Label _titleLabel;
        private readonly Label _bodyLabel;
        private readonly VisualElement _actionsRow;
        private readonly List<AetherButton> _actions = new List<AetherButton>();
        private string _title = string.Empty;
        private string _body = string.Empty;
        private AetherContentAlign _align = AetherContentAlign.Left;

        public AetherContentPanel(AetherTheme theme = null)
            : this(theme, string.Empty, string.Empty)
        {
        }

        public AetherContentPanel(AetherTheme theme, string title, string body)
            : this(theme, title, body, AetherContentAlign.Left)
        {
        }

        public AetherContentPanel(AetherTheme theme, string title, string body, AetherContentAlign align)
            : base(theme)
        {
            focusable = false;
            _title = title ?? string.Empty;
            _body = body ?? string.Empty;
            _align = align;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = UnityEngine.UIElements.Align.Stretch;
            style.minWidth = 320;

            _titleLabel = new Label();
            _titleLabel.name = "aether-content-panel-title";
            _titleLabel.pickingMode = PickingMode.Ignore;
            _titleLabel.style.whiteSpace = WhiteSpace.Normal;
            Add(_titleLabel);

            _bodyLabel = new Label();
            _bodyLabel.name = "aether-content-panel-body";
            _bodyLabel.pickingMode = PickingMode.Ignore;
            _bodyLabel.style.whiteSpace = WhiteSpace.Normal;
            _bodyLabel.style.marginTop = SectionGap;
            Add(_bodyLabel);

            _actionsRow = new VisualElement();
            _actionsRow.name = "aether-content-panel-actions";
            _actionsRow.style.flexDirection = FlexDirection.Row;
            _actionsRow.style.flexWrap = Wrap.Wrap;
            _actionsRow.style.alignItems = UnityEngine.UIElements.Align.Center;
            _actionsRow.style.marginTop = ActionsExtraTop;
            Add(_actionsRow);

            RefreshStyle();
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

        public string Body
        {
            get { return _body; }
            set
            {
                _body = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public AetherContentAlign Align
        {
            get { return _align; }
            set
            {
                _align = value;
                RefreshStyle();
            }
        }

        public IReadOnlyList<AetherButton> Actions
        {
            get { return _actions; }
        }

        public int ActionCount
        {
            get { return _actions.Count; }
        }

        public int EffectiveRadiusPx
        {
            get { return AppliedRadiusPx; }
        }

        public int ContentPadding
        {
            get { return CardPadding; }
        }

        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }

        public Color ContentBackgroundColor { get; private set; }
        public Color TitleColor { get; private set; }
        public Color BodyColor { get; private set; }

        public Label TitleElement
        {
            get { return _titleLabel; }
        }

        public Label BodyElement
        {
            get { return _bodyLabel; }
        }

        public VisualElement ActionsRow
        {
            get { return _actionsRow; }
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

        private static TextAnchor Anchor(AetherContentAlign align)
        {
            if (align == AetherContentAlign.Center)
            {
                return TextAnchor.MiddleCenter;
            }
            if (align == AetherContentAlign.Right)
            {
                return TextAnchor.MiddleRight;
            }
            return TextAnchor.MiddleLeft;
        }

        private static Justify JustifyFor(AetherContentAlign align)
        {
            if (align == AetherContentAlign.Center)
            {
                return Justify.Center;
            }
            if (align == AetherContentAlign.Right)
            {
                return Justify.FlexEnd;
            }
            return Justify.FlexStart;
        }

        private void UpdateAccessible()
        {
            AccessibleName = string.IsNullOrEmpty(_title) ? "Content panel" : _title;
            AccessibleDescription = "Aether content panel · " + _align.ToString().ToLowerInvariant();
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
            BodyColor = ResolveColor(AetherColorRole.Muted);

            int padding = CardPadding;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = UnityEngine.UIElements.Align.Stretch;
            style.paddingTop = padding;
            style.paddingBottom = padding;
            style.paddingLeft = padding;
            style.paddingRight = padding;

            bool hasTitle = !string.IsNullOrEmpty(_title);
            _titleLabel.text = _title;
            _titleLabel.style.display = hasTitle ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_titleLabel, ResolveTypography(AetherTypographyRole.Body), TitleColor);
            _titleLabel.style.fontSize = TitleFontSize;
            _titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _titleLabel.style.whiteSpace = WhiteSpace.Normal;
            _titleLabel.style.unityTextAlign = Anchor(_align);
            _titleLabel.style.alignSelf = UnityEngine.UIElements.Align.Stretch;

            bool hasBody = !string.IsNullOrEmpty(_body);
            _bodyLabel.text = _body;
            _bodyLabel.style.display = hasBody ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_bodyLabel, ResolveTypography(AetherTypographyRole.Control), BodyColor);
            _bodyLabel.style.fontSize = BodyFontSize;
            _bodyLabel.style.whiteSpace = WhiteSpace.Normal;
            _bodyLabel.style.unityTextAlign = Anchor(_align);
            _bodyLabel.style.alignSelf = UnityEngine.UIElements.Align.Stretch;
            _bodyLabel.style.marginTop = SectionGap;

            bool hasActions = _actions.Count > 0;
            _actionsRow.style.display = hasActions ? DisplayStyle.Flex : DisplayStyle.None;
            _actionsRow.style.flexDirection = FlexDirection.Row;
            _actionsRow.style.flexWrap = Wrap.Wrap;
            _actionsRow.style.alignItems = UnityEngine.UIElements.Align.Center;
            _actionsRow.style.justifyContent = JustifyFor(_align);
            _actionsRow.style.marginTop = ActionsExtraTop;
            for (int i = 0; i < _actions.Count; i++)
            {
                AetherButton button = _actions[i];
                button.SetEnabled(enabledSelf);
                button.style.marginRight = i < _actions.Count - 1 ? ActionsGap : 0;
                button.style.marginBottom = 4;
            }
        }
    }
}
