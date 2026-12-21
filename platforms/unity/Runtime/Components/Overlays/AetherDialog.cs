// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>Modal scrim strength presets; Default follows the resolved transparency level.</summary>
    public enum AetherDialogBackdrop
    {
        Default = 0,
        Subtle = 1,
        Strong = 2,
        None = 3,
    }

    public static class AetherDialogBackdrops
    {
        public static readonly string[] Keys = { "default", "subtle", "strong", "none" };
        public const float SubtleOpacity = 0.24f;
        public const float StrongOpacity = 0.62f;
        public const float NoneOpacity = 0f;
        public const string InkLight = "#11152d";
        public const string InkDark = "#000000";

        public static string Key(AetherDialogBackdrop backdrop)
        {
            switch (backdrop)
            {
                case AetherDialogBackdrop.Subtle:
                    return "subtle";
                case AetherDialogBackdrop.Strong:
                    return "strong";
                case AetherDialogBackdrop.None:
                    return "none";
                default:
                    return "default";
            }
        }

        /// <summary>Accepts the Web keys; "transparent" is an alias for "none".</summary>
        public static AetherDialogBackdrop FromKey(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string folded = key.Trim().ToLowerInvariant();
                if (folded == "transparent" || folded == "none")
                {
                    return AetherDialogBackdrop.None;
                }
                if (folded == "subtle")
                {
                    return AetherDialogBackdrop.Subtle;
                }
                if (folded == "strong")
                {
                    return AetherDialogBackdrop.Strong;
                }
            }
            return AetherDialogBackdrop.Default;
        }

        public static float Opacity(AetherDialogBackdrop backdrop, float defaultOpacity)
        {
            switch (backdrop)
            {
                case AetherDialogBackdrop.Subtle:
                    return SubtleOpacity;
                case AetherDialogBackdrop.Strong:
                    return StrongOpacity;
                case AetherDialogBackdrop.None:
                    return NoneOpacity;
                default:
                    return Mathf.Clamp01(defaultOpacity);
            }
        }
    }

    /// <summary>One action button hosted in the dialog footer row.</summary>
    public sealed class AetherDialogAction
    {
        public string Label { get; internal set; }
        public AetherButtonVariant Variant { get; internal set; }
        public int Index { get; internal set; }
        public AetherButton Button { get; internal set; }
    }

    /// <summary>
    /// Modal dialog overlay built from UI Toolkit elements: a full-viewport backdrop scrim
    /// (default/subtle/strong/none or transparent, plus an exact per-instance opacity override)
    /// and a centered panel-radius surface with title, wrapping message, custom content host,
    /// close button and right-aligned action buttons. Floating layers keep their own surface
    /// independent of ContainerMode. Opening/closing uses the shared motion fast/slow durations
    /// via host-driven Progress (scale 0.98, 8 px rise) and reduced motion zeroes transitions.
    /// Escape and backdrop clicks close the dialog by default; focus starts on the close button.
    /// UI Toolkit limitation: there is no backdrop blur and no CSS box-shadow; the panel applies
    /// the resolved fill (translucent or opaque fallback) and the wash mesh only, with blur 0
    /// marked by BackdropBlurFallbackActive and BackdropBlurFallbackNote.
    /// </summary>
    public sealed class AetherDialog : AetherElement
    {
        public const int MaxWidth = 520;
        public const int EdgeMargin = 16;
        public const int CloseButtonSize = 24;
        public const int HeaderBodyGap = 12;
        public const int ActionsGap = 16;
        public const int ActionGap = 4;
        public const int EnterOffsetY = 8;
        public const float EnterScaleStart = 0.98f;

        private readonly VisualElement _backdrop;
        private readonly VisualElement _panel;
        private readonly VisualElement _header;
        private readonly Label _titleLabel;
        private readonly Label _messageLabel;
        private readonly VisualElement _contentHost;
        private readonly VisualElement _actionsHost;
        private readonly AetherButton _closeButton;
        private readonly List<AetherDialogAction> _actions = new List<AetherDialogAction>();
        private string _title = string.Empty;
        private string _message = string.Empty;
        private bool _isOpen;
        private float _progress = 1f;
        private AetherDialogBackdrop _backdropPreset = AetherDialogBackdrop.Default;
        private float? _backdropOpacityOverride;
        private bool _closeOnBackdropClick = true;
        private bool _closeOnEscape = true;

        public AetherDialog(AetherTheme theme = null)
            : this(string.Empty, string.Empty, theme)
        {
        }

        public AetherDialog(string title, string message = "", AetherTheme theme = null)
            : base(theme)
        {
            _title = title ?? string.Empty;
            _message = message ?? string.Empty;
            focusable = false;
            style.position = Position.Absolute;
            style.left = 0;
            style.top = 0;
            style.right = 0;
            style.bottom = 0;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Center;
            style.justifyContent = Justify.Center;
            style.paddingTop = EdgeMargin;
            style.paddingBottom = EdgeMargin;
            style.paddingLeft = EdgeMargin;
            style.paddingRight = EdgeMargin;
            style.backgroundColor = Color.clear;

            _backdrop = new VisualElement();
            _backdrop.name = "aether-dialog-backdrop";
            _backdrop.pickingMode = PickingMode.Position;
            _backdrop.style.position = Position.Absolute;
            _backdrop.style.left = 0;
            _backdrop.style.top = 0;
            _backdrop.style.right = 0;
            _backdrop.style.bottom = 0;
            Add(_backdrop);

            _panel = new VisualElement();
            _panel.name = "aether-dialog-panel";
            _panel.pickingMode = PickingMode.Position;
            _panel.style.position = Position.Relative;
            _panel.style.flexDirection = FlexDirection.Column;
            _panel.style.alignItems = Align.Stretch;
            _panel.style.alignSelf = Align.Center;
            _panel.style.width = Length.Percent(100);
            _panel.style.maxWidth = MaxWidth;
            _panel.style.flexShrink = 1;
            Add(_panel);

            SurfaceWash.RemoveFromHierarchy();
            _panel.Add(SurfaceWash);
            SurfaceWash.SendToBack();

            _header = new VisualElement();
            _header.name = "aether-dialog-header";
            _header.style.flexDirection = FlexDirection.Row;
            _header.style.alignItems = Align.Center;
            _panel.Add(_header);

            _titleLabel = new Label();
            _titleLabel.name = "aether-dialog-title";
            _titleLabel.pickingMode = PickingMode.Ignore;
            _titleLabel.style.flexGrow = 1f;
            _titleLabel.style.flexShrink = 1f;
            _header.Add(_titleLabel);

            _closeButton = new AetherButton("×", AetherButtonVariant.Icon, Theme);
            _closeButton.name = "aether-dialog-close";
            _closeButton.style.marginLeft = Space(1);
            _closeButton.Clicked += OnCloseButtonClicked;
            _header.Add(_closeButton);

            _messageLabel = new Label();
            _messageLabel.name = "aether-dialog-message";
            _messageLabel.pickingMode = PickingMode.Ignore;
            _panel.Add(_messageLabel);

            _contentHost = new VisualElement();
            _contentHost.name = "aether-dialog-content";
            _contentHost.style.flexDirection = FlexDirection.Column;
            _contentHost.style.alignItems = Align.Stretch;
            _panel.Add(_contentHost);

            _actionsHost = new VisualElement();
            _actionsHost.name = "aether-dialog-actions";
            _actionsHost.style.flexDirection = FlexDirection.Row;
            _actionsHost.style.flexWrap = Wrap.Wrap;
            _actionsHost.style.justifyContent = Justify.FlexEnd;
            _actionsHost.style.alignItems = Align.Center;
            _panel.Add(_actionsHost);

            _backdrop.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button != 0)
                {
                    return;
                }
                if (HandleBackdropClick())
                {
                    evt.StopPropagation();
                }
            });
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (HandleKeyDown(evt.keyCode))
                {
                    evt.StopPropagation();
                }
            });

            UpdateState();
            UpdateAccessible();
            RefreshStyle();
        }

        public event Action<bool> OpenedChanged;
        public event Action Closed;
        public event Action Opened;
        public event Action BackdropClicked;
        public event Action<int, string> ActionClicked;
        public event Action EscapePressed;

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
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public string Message
        {
            get { return _message; }
            set
            {
                _message = value ?? string.Empty;
                if (_messageLabel != null)
                {
                    _messageLabel.text = _message;
                }
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public bool IsOpen
        {
            get { return _isOpen; }
        }

        public float Progress
        {
            get { return _progress; }
        }

        public float OpenProgress
        {
            get { return _progress; }
        }

        public AetherDialogBackdrop Backdrop
        {
            get { return _backdropPreset; }
            set
            {
                _backdropPreset = value;
                _backdropOpacityOverride = null;
                RefreshStyle();
            }
        }

        public float? BackdropOpacityOverride
        {
            get { return _backdropOpacityOverride; }
        }

        public bool HasBackdropOpacityOverride
        {
            get { return _backdropOpacityOverride.HasValue; }
        }

        public bool CloseOnBackdropClick
        {
            get { return _closeOnBackdropClick; }
            set { _closeOnBackdropClick = value; }
        }

        public bool CloseOnEscape
        {
            get { return _closeOnEscape; }
            set { _closeOnEscape = value; }
        }

        public string AccessibleRole { get; private set; }
        public VisualElement BackdropElement
        {
            get { return _backdrop; }
        }
        public VisualElement PanelElement
        {
            get { return _panel; }
        }
        public VisualElement HeaderElement
        {
            get { return _header; }
        }
        public VisualElement ContentHost
        {
            get { return _contentHost; }
        }
        public VisualElement ActionsHost
        {
            get { return _actionsHost; }
        }
        public Label TitleLabel
        {
            get { return _titleLabel; }
        }
        public Label MessageLabel
        {
            get { return _messageLabel; }
        }
        public AetherButton CloseButton
        {
            get { return _closeButton; }
        }
        public AetherFocusRingElement FocusRing
        {
            get { return _closeButton != null ? _closeButton.FocusRing : null; }
        }
        public IReadOnlyList<AetherDialogAction> Actions
        {
            get { return _actions; }
        }
        public int ActionCount
        {
            get { return _actions.Count; }
        }

        public Color PanelFillColor { get; private set; }
        public int PanelRadiusPx { get; private set; }
        public Color BackdropColor { get; private set; }
        public float EffectiveBackdropOpacity { get; private set; }
        public int EffectiveTransitionMs
        {
            get { return TransitionDurationMs; }
        }
        public int EnterOffsetPx { get; private set; }
        public float ScaleFactor { get; private set; }

        public void Show()
        {
            SetOpen(true);
        }

        public void Open()
        {
            SetOpen(true);
        }

        public void Hide()
        {
            SetOpen(false);
        }

        public void Close()
        {
            SetOpen(false);
        }

        public void SetOpen(bool open)
        {
            if (_isOpen == open)
            {
                if (open && _progress < 1f)
                {
                    _progress = 1f;
                    UpdateState();
                    RefreshStyle();
                }
                return;
            }
            _isOpen = open;
            _progress = open ? 1f : 0f;
            UpdateState();
            UpdateAccessible();
            RefreshStyle();
            if (open)
            {
                FocusInitial();
                if (OpenedChanged != null)
                {
                    OpenedChanged(true);
                }
                if (Opened != null)
                {
                    Opened();
                }
            }
            else
            {
                if (OpenedChanged != null)
                {
                    OpenedChanged(false);
                }
                if (Closed != null)
                {
                    Closed();
                }
            }
        }

        public void SetProgress(float progress)
        {
            _progress = Mathf.Clamp01(progress);
            UpdateState();
            RefreshStyle();
        }

        public void SetOpenProgress(float progress)
        {
            SetProgress(progress);
        }

        public void SetBackdrop(AetherDialogBackdrop preset)
        {
            _backdropPreset = preset;
            _backdropOpacityOverride = null;
            RefreshStyle();
        }

        public void SetBackdrop(string key)
        {
            SetBackdrop(AetherDialogBackdrops.FromKey(key));
        }

        public void SetBackdropOpacity(float opacity)
        {
            _backdropOpacityOverride = Mathf.Clamp01(opacity);
            RefreshStyle();
        }

        public void ClearBackdropOpacity()
        {
            _backdropOpacityOverride = null;
            RefreshStyle();
        }

        public AetherDialogAction AddAction(string label, AetherButtonVariant variant = AetherButtonVariant.Secondary)
        {
            AetherDialogAction action = new AetherDialogAction();
            action.Label = label ?? string.Empty;
            action.Variant = variant;
            action.Index = _actions.Count;
            AetherButton button = new AetherButton(action.Label, variant, Theme);
            button.name = "aether-dialog-action-" + action.Index;
            button.style.marginLeft = action.Index > 0 ? ActionGap : 0;
            button.Clicked += OnActionButtonClicked;
            action.Button = button;
            _actions.Add(action);
            _actionsHost.Add(button);
            RefreshStyle();
            return action;
        }

        public AetherDialogAction ActionAt(int index)
        {
            return index >= 0 && index < _actions.Count ? _actions[index] : null;
        }

        public void ClearActions()
        {
            for (int i = 0; i < _actions.Count; i++)
            {
                if (_actions[i].Button != null)
                {
                    _actions[i].Button.Clicked -= OnActionButtonClicked;
                    _actions[i].Button.RemoveFromHierarchy();
                }
            }
            _actions.Clear();
            RefreshStyle();
        }

        public void SetContent(VisualElement content)
        {
            _contentHost.Clear();
            if (content != null)
            {
                _contentHost.Add(content);
            }
            RefreshStyle();
        }

        public void AddContent(VisualElement content)
        {
            if (content != null)
            {
                _contentHost.Add(content);
                RefreshStyle();
            }
        }

        public bool FocusInitial()
        {
            if (panel == null || _closeButton == null)
            {
                return false;
            }
            _closeButton.Focus();
            return true;
        }

        public bool HandleKeyDown(KeyCode keyCode)
        {
            if (!enabledSelf || !_isOpen)
            {
                return false;
            }
            if (keyCode == KeyCode.Escape && _closeOnEscape)
            {
                if (EscapePressed != null)
                {
                    EscapePressed();
                }
                Close();
                return true;
            }
            return false;
        }

        public bool HandleBackdropClick()
        {
            if (!enabledSelf || !_isOpen)
            {
                return false;
            }
            if (BackdropClicked != null)
            {
                BackdropClicked();
            }
            if (!_closeOnBackdropClick)
            {
                return false;
            }
            Close();
            return true;
        }

        protected override void ClearInteractionState()
        {
            for (int i = 0; i < _actions.Count; i++)
            {
                if (_actions[i].Button != null)
                {
                    _actions[i].Button.SetHovered(false);
                    _actions[i].Button.SetPressed(false);
                    _actions[i].Button.SetShowFocusRing(false);
                }
            }
            if (_closeButton != null)
            {
                _closeButton.SetHovered(false);
                _closeButton.SetPressed(false);
                _closeButton.SetShowFocusRing(false);
            }
        }

        private void OnCloseButtonClicked(AetherButton button)
        {
            if (enabledSelf)
            {
                Close();
            }
        }

        private void OnActionButtonClicked(AetherButton button)
        {
            if (!enabledSelf)
            {
                return;
            }
            for (int i = 0; i < _actions.Count; i++)
            {
                if (_actions[i].Button == button)
                {
                    if (ActionClicked != null)
                    {
                        ActionClicked(i, _actions[i].Label);
                    }
                    return;
                }
            }
        }

        private void UpdateState()
        {
            float progress = _isOpen ? Mathf.Clamp01(_progress) : 0f;
            style.display = _isOpen && progress > 0f ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void UpdateAccessible()
        {
            AccessibleRole = "dialog";
            SetAccessibleText(
                string.IsNullOrEmpty(_title) ? "Dialog" : _title,
                "Aether dialog");
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            SyncChildThemes();

            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            Color fill = application.FillColor;
            int radius = ResolveRadius(AetherRadiusShape.Panel);
            PanelFillColor = fill;
            PanelRadiusPx = radius;
            AppliedFillColor = fill;
            AppliedRadiusPx = radius;
            SurfaceShellVisible = true;
            int padding = CardPadding;

            AetherStyle.SetRadius(_panel, radius);
            AetherStyle.SetBorderless(_panel);
            _panel.style.backgroundColor = fill;
            _panel.style.paddingTop = padding;
            _panel.style.paddingBottom = padding;
            _panel.style.paddingLeft = padding;
            _panel.style.paddingRight = padding;

            bool showWash = !HighContrast;
            if (SurfaceWash != null)
            {
                if (showWash)
                {
                    SurfaceWash.Configure(
                        radius,
                        ResolveColor(AetherColorRole.Mist),
                        ResolveColor(AetherColorRole.Peach),
                        resolution.WashStartOpacity,
                        resolution.WashMiddleOpacity,
                        resolution.WashEndOpacity,
                        AetherTokens.HighlightColor(ThemeMode),
                        AetherTokens.HighlightOpacity(ThemeMode));
                }
                SurfaceWash.SetActive(showWash);
            }

            float progress = _isOpen ? Mathf.Clamp01(_progress) : 0f;
            EnterOffsetPx = Mathf.RoundToInt((1f - progress) * EnterOffsetY);
            ScaleFactor = Mathf.Lerp(EnterScaleStart, 1f, progress);
            _panel.style.opacity = progress;
            _panel.style.top = EnterOffsetPx;
            _panel.style.scale = new Scale(new Vector2(ScaleFactor, ScaleFactor));
            ApplyTransitionsTo(_panel);
            ApplyTransitionsTo(_backdrop);

            float backdropOpacity = EffectiveBackdropOpacityFor(resolution);
            EffectiveBackdropOpacity = backdropOpacity;
            Color ink = AetherColor.FromHex(
                ThemeMode == AetherThemeMode.Dark
                    ? AetherDialogBackdrops.InkDark
                    : AetherDialogBackdrops.InkLight);
            Color backdropColor = AetherColor.WithAlpha(ink, backdropOpacity * progress);
            BackdropColor = backdropColor;
            _backdrop.style.backgroundColor = backdropColor;
            bool backdropActive = progress > 0f;
            _backdrop.style.display = backdropActive ? DisplayStyle.Flex : DisplayStyle.None;

            bool hasTitle = !string.IsNullOrEmpty(_title);
            _titleLabel.text = _title;
            _titleLabel.style.display = hasTitle ? DisplayStyle.Flex : DisplayStyle.None;
            if (hasTitle)
            {
                AetherStyle.ApplyText(
                    _titleLabel,
                    ResolveTypography(AetherTypographyRole.SectionTitle),
                    ResolveColor(AetherColorRole.Text));
            }

            bool hasMessage = !string.IsNullOrEmpty(_message);
            _messageLabel.text = _message;
            _messageLabel.style.display = hasMessage ? DisplayStyle.Flex : DisplayStyle.None;
            if (hasMessage)
            {
                AetherStyle.ApplyText(
                    _messageLabel,
                    ResolveTypography(AetherTypographyRole.Body),
                    ResolveColor(AetherColorRole.Text));
            }

            bool hasContent = _contentHost.childCount > 0;
            _contentHost.style.display = hasContent ? DisplayStyle.Flex : DisplayStyle.None;
            if (hasContent)
            {
                _contentHost.style.marginTop = hasMessage ? Space(1) : 0;
            }

            _header.style.marginBottom = (hasMessage || hasContent || _actions.Count > 0) ? HeaderBodyGap : 0;
            _actionsHost.style.display = _actions.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (_actions.Count > 0)
            {
                _actionsHost.style.marginTop = ActionsGap;
            }

            if (_closeButton != null)
            {
                _closeButton.AccessibleName = "Close dialog";
                _closeButton.AccessibleDescription = "Aether dialog close button";
            }
        }

        private void SyncChildThemes()
        {
            if (_closeButton != null && _closeButton.Theme != Theme)
            {
                _closeButton.SetTheme(Theme);
            }
            for (int i = 0; i < _actions.Count; i++)
            {
                AetherButton button = _actions[i].Button;
                if (button != null && button.Theme != Theme)
                {
                    button.SetTheme(Theme);
                }
            }
        }

        private float EffectiveBackdropOpacityFor(AetherSurfaceResolution resolution)
        {
            if (_backdropOpacityOverride.HasValue)
            {
                return Mathf.Clamp01(_backdropOpacityOverride.Value);
            }
            return AetherDialogBackdrops.Opacity(_backdropPreset, resolution.DialogBackdropOpacity);
        }
    }
}
