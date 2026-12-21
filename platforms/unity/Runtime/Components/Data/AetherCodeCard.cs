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
    /// Code reading card with a title, language badge, meta copy, optional line numbers,
    /// a quiet gutter divider, odd/even line stripes, Wrap (soft wrapping) versus horizontal
    /// scrolling, and a copy button that switches to the Copied state and invokes the host
    /// copy callback. The root surface follows ContainerMode (OFF by default: card background
    /// and wash are omitted while the header, badge, copy button and code stay rendered).
    /// Text is plain (no syntax highlighting) because UI Toolkit has no bundled code highlighter.
    /// No border and no inner shadow.
    /// </summary>
    public sealed class AetherCodeCard : AetherElement
    {
        public const int CodeFontSize = 14;
        public const int CodeLineHeight = 20;
        public const int HeaderHeight = 32;
        public const int ContentPadding = 16;
        public const int BadgeHeight = 24;
        public const float GutterLineAlpha = 0.18f;
        public const float StripeLightAlpha = 0.03f;
        public const float StripeDarkAlpha = 0.04f;
        public const string DefaultTitle = "代码";
        public const string DefaultLanguage = "text";
        public const string DefaultCopyLabel = "复制代码";
        public const string DefaultCopiedLabel = "已复制";

        private sealed class LineView
        {
            public VisualElement Row;
            public Label LineNumber;
            public VisualElement GutterDivider;
            public Label Code;
        }

        private readonly VisualElement _headerRow;
        private readonly Label _titleLabel;
        private readonly AetherBadge _languageBadge;
        private readonly Label _metaLabel;
        private readonly AetherButton _copyButton;
        private readonly ScrollView _scrollView;
        private readonly VisualElement _codeContainer;
        private readonly List<LineView> _lineViews = new List<LineView>();
        private readonly List<string> _lines = new List<string>();
        private string _title = DefaultTitle;
        private string _language = DefaultLanguage;
        private string _meta = string.Empty;
        private string _code = string.Empty;
        private string _copyLabel = DefaultCopyLabel;
        private string _copiedLabel = DefaultCopiedLabel;
        private bool _lineNumbers = true;
        private bool _wrap;
        private bool _copied;
        private Action _copyAction;

        public AetherCodeCard(AetherTheme theme = null)
            : this(theme, DefaultTitle, DefaultLanguage, string.Empty)
        {
        }

        public AetherCodeCard(AetherTheme theme, string title, string language, string code)
            : base(theme)
        {
            focusable = false;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.paddingTop = ContentPadding;
            style.paddingBottom = ContentPadding;
            style.paddingLeft = ContentPadding;
            style.paddingRight = ContentPadding;

            _headerRow = new VisualElement();
            _headerRow.name = "aether-code-header";
            _headerRow.style.flexDirection = FlexDirection.Row;
            _headerRow.style.alignItems = Align.Center;
            _headerRow.style.minHeight = HeaderHeight;
            _headerRow.style.marginBottom = Space(2);
            Add(_headerRow);

            _titleLabel = new Label();
            _titleLabel.name = "aether-code-title";
            _titleLabel.pickingMode = PickingMode.Ignore;
            _titleLabel.style.flexGrow = 1f;
            _titleLabel.style.flexShrink = 1f;
            _headerRow.Add(_titleLabel);

            _languageBadge = new AetherBadge(DefaultLanguage, AetherBadgeTone.Neutral, Theme);
            _languageBadge.name = "aether-code-badge";
            _languageBadge.style.marginLeft = Space(1);
            _headerRow.Add(_languageBadge);

            _metaLabel = new Label();
            _metaLabel.name = "aether-code-meta";
            _metaLabel.pickingMode = PickingMode.Ignore;
            _metaLabel.style.marginLeft = Space(1);
            _headerRow.Add(_metaLabel);

            _copyButton = new AetherButton(DefaultCopyLabel, AetherButtonVariant.Ghost, Theme);
            _copyButton.name = "aether-code-copy";
            _copyButton.style.marginLeft = Space(1);
            _copyButton.Clicked += button => PerformCopy();
            _headerRow.Add(_copyButton);

            _scrollView = new ScrollView(ScrollViewMode.VerticalAndHorizontal);
            _scrollView.name = "aether-code-scroll";
            _scrollView.style.flexGrow = 1f;
            _scrollView.style.flexShrink = 1f;
            _scrollView.style.backgroundColor = Color.clear;
            AetherStyle.SetBorderless(_scrollView);
            Add(_scrollView);

            _codeContainer = new VisualElement();
            _codeContainer.name = "aether-code-lines";
            _codeContainer.style.flexDirection = FlexDirection.Column;
            _codeContainer.style.alignItems = Align.Stretch;
            _scrollView.Add(_codeContainer);

            _title = title ?? DefaultTitle;
            _language = NormalizeLanguage(language);
            _code = code ?? string.Empty;
            RebuildLines();
            RefreshStyle();
        }

        public event Action<bool> CopiedChanged;

        public string Title
        {
            get { return _title; }
            set
            {
                _title = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string Language
        {
            get { return _language; }
            set
            {
                _language = NormalizeLanguage(value);
                RefreshStyle();
            }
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

        public string Code
        {
            get { return _code; }
            set
            {
                _code = value ?? string.Empty;
                RebuildLines();
                RefreshStyle();
            }
        }

        public bool LineNumbers
        {
            get { return _lineNumbers; }
            set
            {
                if (_lineNumbers == value)
                {
                    return;
                }
                _lineNumbers = value;
                RebuildLines();
                RefreshStyle();
            }
        }

        public bool Wrap
        {
            get { return _wrap; }
            set
            {
                if (_wrap == value)
                {
                    return;
                }
                _wrap = value;
                RefreshStyle();
            }
        }

        public bool Copied
        {
            get { return _copied; }
        }

        public Action CopyAction
        {
            get { return _copyAction; }
            set { _copyAction = value; }
        }

        public string CopyLabel
        {
            get { return _copyLabel; }
            set
            {
                _copyLabel = string.IsNullOrEmpty(value) ? DefaultCopyLabel : value;
                RefreshStyle();
            }
        }

        public string CopiedLabel
        {
            get { return _copiedLabel; }
            set
            {
                _copiedLabel = string.IsNullOrEmpty(value) ? DefaultCopiedLabel : value;
                RefreshStyle();
            }
        }

        public int LineCount
        {
            get { return _lines.Count; }
        }

        public int VisualRowCount
        {
            get { return _lines.Count; }
        }

        public int GutterWidthPx { get; private set; }
        public int EffectiveRadiusPx
        {
            get { return AppliedRadiusPx; }
        }

        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }

        public Color ContentBackgroundColor { get; private set; }
        public Color CodeTextColor { get; private set; }
        public Color LineNumberColor { get; private set; }
        public Color GutterLineColor { get; private set; }
        public Color StripeColor { get; private set; }
        public Color BadgeTextColor
        {
            get { return _languageBadge != null ? _languageBadge.TextColor : Color.clear; }
        }

        public VisualElement HeaderElement
        {
            get { return _headerRow; }
        }

        public Label TitleLabel
        {
            get { return _titleLabel; }
        }

        public AetherBadge BadgeElement
        {
            get { return _languageBadge; }
        }

        public Label MetaLabel
        {
            get { return _metaLabel; }
        }

        public AetherButton CopyButton
        {
            get { return _copyButton; }
        }

        public ScrollView ScrollViewElement
        {
            get { return _scrollView; }
        }

        public VisualElement CodeContainer
        {
            get { return _codeContainer; }
        }

        public bool CanScrollHorizontally
        {
            get { return !_wrap; }
        }

        public VisualElement LineRowElement(int index)
        {
            return index >= 0 && index < _lineViews.Count ? _lineViews[index].Row : null;
        }

        public Label LineNumberLabel(int index)
        {
            return index >= 0 && index < _lineViews.Count ? _lineViews[index].LineNumber : null;
        }

        public VisualElement GutterDividerElement(int index)
        {
            return index >= 0 && index < _lineViews.Count ? _lineViews[index].GutterDivider : null;
        }

        public Label CodeLabel(int index)
        {
            return index >= 0 && index < _lineViews.Count ? _lineViews[index].Code : null;
        }

        public Color LineRowBackgroundColor(int index)
        {
            return index >= 0 && index < _lineViews.Count
                ? _lineViews[index].Row.style.backgroundColor.value
                : Color.clear;
        }

        public void SetCopyAction(Action action)
        {
            _copyAction = action;
        }

        public bool PerformCopy()
        {
            if (!enabledSelf)
            {
                return false;
            }
            _copied = true;
            Action callback = _copyAction;
            if (callback != null)
            {
                callback();
            }
            RefreshStyle();
            if (CopiedChanged != null)
            {
                CopiedChanged(true);
            }
            return true;
        }

        public void ResetCopied()
        {
            if (!_copied)
            {
                return;
            }
            _copied = false;
            RefreshStyle();
            if (CopiedChanged != null)
            {
                CopiedChanged(false);
            }
        }

        public override void SetTheme(AetherTheme theme)
        {
            base.SetTheme(theme);
            if (_languageBadge != null)
            {
                _languageBadge.SetTheme(Theme);
            }
            if (_copyButton != null)
            {
                _copyButton.SetTheme(Theme);
            }
            RefreshStyle();
        }

        protected override void ClearInteractionState()
        {
            if (_copyButton != null)
            {
                _copyButton.SetEnabled(false);
            }
        }

        private static string NormalizeLanguage(string language)
        {
            if (string.IsNullOrEmpty(language))
            {
                return DefaultLanguage;
            }
            string trimmed = language.Trim();
            return trimmed.Length == 0 ? DefaultLanguage : trimmed;
        }

        private static string ExpandTabs(string line)
        {
            if (string.IsNullOrEmpty(line) || line.IndexOf('\t') < 0)
            {
                return line ?? string.Empty;
            }
            return line.Replace("\t", "    ");
        }

        private void RebuildLines()
        {
            _lines.Clear();
            if (!string.IsNullOrEmpty(_code))
            {
                string normalized = _code.Replace("\r\n", "\n").Replace('\r', '\n');
                string[] parts = normalized.Split('\n');
                for (int i = 0; i < parts.Length; i++)
                {
                    _lines.Add(ExpandTabs(parts[i]));
                }
            }

            int digits = Mathf.Max(1, _lines.Count.ToString().Length);
            GutterWidthPx = digits * 8 + 16;

            _codeContainer.Clear();
            _lineViews.Clear();
            for (int i = 0; i < _lines.Count; i++)
            {
                VisualElement row = new VisualElement();
                row.name = "aether-code-line-" + i;
                row.style.flexDirection = FlexDirection.Row;
                row.style.alignItems = Align.Stretch;
                row.style.minHeight = CodeLineHeight;
                row.style.flexShrink = 0f;

                Label number = null;
                VisualElement divider = null;
                if (_lineNumbers)
                {
                    number = new Label((i + 1).ToString());
                    number.name = "aether-code-number-" + i;
                    number.pickingMode = PickingMode.Ignore;
                    number.style.width = GutterWidthPx;
                    number.style.flexShrink = 0f;
                    number.style.paddingRight = Space(1);
                    number.style.unityTextAlign = TextAnchor.MiddleRight;
                    row.Add(number);

                    divider = new VisualElement();
                    divider.name = "aether-code-gutter-" + i;
                    divider.pickingMode = PickingMode.Ignore;
                    divider.style.width = 1;
                    divider.style.flexShrink = 0f;
                    divider.style.marginRight = Space(1);
                    row.Add(divider);
                }

                Label code = new Label(_lines[i].Length == 0 ? " " : _lines[i]);
                code.name = "aether-code-text-" + i;
                code.pickingMode = PickingMode.Ignore;
                code.style.flexGrow = 1f;
                code.style.flexShrink = 0f;
                row.Add(code);

                LineView view = new LineView();
                view.Row = row;
                view.LineNumber = number;
                view.GutterDivider = divider;
                view.Code = code;
                _lineViews.Add(view);
                _codeContainer.Add(row);
            }
        }

        private void UpdateAccessible()
        {
            AccessibleName = string.IsNullOrEmpty(_title) ? "Code card" : _title;
            AccessibleDescription = "Aether code card · " + _language + (_copied ? " · " + _copiedLabel : string.Empty);
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            bool containerVisible = ContainerShellEnabled;
            ApplyBaseSurface(true);
            ContentBackgroundColor = containerVisible ? application.FillColor : Color.clear;

            Color text = ResolveColor(AetherColorRole.Text);
            Color muted = ResolveColor(AetherColorRole.Muted);
            CodeTextColor = text;
            LineNumberColor = AetherColor.WithAlpha(muted, 0.8f);
            GutterLineColor = AetherColor.WithAlpha(
                AetherColor.FromHex(ThemeMode == AetherThemeMode.Dark ? "#e0e6ff" : "#535a78"),
                GutterLineAlpha);
            StripeColor = ThemeMode == AetherThemeMode.Dark
                ? AetherColor.WithAlpha(AetherColor.FromHex("#e6eaff"), StripeDarkAlpha)
                : AetherColor.WithAlpha(AetherColor.FromHex("#4a587c"), StripeLightAlpha);

            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.paddingTop = ContentPadding;
            style.paddingBottom = ContentPadding;
            style.paddingLeft = ContentPadding;
            style.paddingRight = ContentPadding;

            _headerRow.style.flexDirection = FlexDirection.Row;
            _headerRow.style.alignItems = Align.Center;
            _headerRow.style.minHeight = HeaderHeight;

            bool hasTitle = !string.IsNullOrEmpty(_title);
            _titleLabel.text = _title;
            _titleLabel.style.display = hasTitle ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_titleLabel, ResolveTypography(AetherTypographyRole.Body), text);
            _titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _titleLabel.style.flexGrow = 1f;

            if (_languageBadge != null)
            {
                _languageBadge.Text = _language;
            }

            bool hasMeta = !string.IsNullOrEmpty(_meta);
            _metaLabel.text = _meta;
            _metaLabel.style.display = hasMeta ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_metaLabel, ResolveTypography(AetherTypographyRole.Caption), muted);

            if (_copyButton != null)
            {
                _copyButton.SetEnabled(enabledSelf);
                string label = _copied ? _copiedLabel : _copyLabel;
                if (_copyButton.Text != label)
                {
                    _copyButton.Text = label;
                }
            }

            _scrollView.mode = _wrap ? ScrollViewMode.Vertical : ScrollViewMode.VerticalAndHorizontal;
            _scrollView.style.backgroundColor = Color.clear;
            _codeContainer.style.flexDirection = FlexDirection.Column;
            _codeContainer.style.alignItems = _wrap ? Align.Stretch : Align.FlexStart;

            for (int i = 0; i < _lineViews.Count; i++)
            {
                LineView view = _lineViews[i];
                view.Row.style.flexDirection = FlexDirection.Row;
                view.Row.style.alignItems = Align.Stretch;
                view.Row.style.minHeight = CodeLineHeight;
                view.Row.style.alignSelf = _wrap ? Align.Stretch : Align.FlexStart;
                view.Row.style.backgroundColor = i % 2 == 0 ? StripeColor : Color.clear;
                AetherStyle.SetBorderless(view.Row);

                if (view.LineNumber != null)
                {
                    view.LineNumber.text = (i + 1).ToString();
                    view.LineNumber.style.width = GutterWidthPx;
                    view.LineNumber.style.display = _lineNumbers ? DisplayStyle.Flex : DisplayStyle.None;
                    AetherStyle.ApplyText(view.LineNumber, ResolveTypography(AetherTypographyRole.Caption), LineNumberColor);
                    view.LineNumber.style.width = GutterWidthPx;
                    view.LineNumber.style.unityTextAlign = TextAnchor.MiddleRight;
                    view.LineNumber.style.paddingRight = Space(1);
                }
                if (view.GutterDivider != null)
                {
                    view.GutterDivider.style.display = _lineNumbers ? DisplayStyle.Flex : DisplayStyle.None;
                    view.GutterDivider.style.width = 1;
                    view.GutterDivider.style.backgroundColor = GutterLineColor;
                    view.GutterDivider.style.marginRight = Space(1);
                }
                view.Code.text = i < _lines.Count && _lines[i].Length > 0 ? _lines[i] : " ";
                AetherStyle.ApplyText(view.Code, ResolveTypography(AetherTypographyRole.Control), text);
                view.Code.style.fontSize = CodeFontSize;
                view.Code.style.unityFontStyleAndWeight = FontStyle.Normal;
                view.Code.style.whiteSpace = _wrap ? WhiteSpace.Normal : WhiteSpace.NoWrap;
                view.Code.style.flexGrow = 1f;
                view.Code.style.flexShrink = _wrap ? 1f : 0f;
                view.Code.style.unityTextAlign = TextAnchor.MiddleLeft;
            }
        }
    }
}
