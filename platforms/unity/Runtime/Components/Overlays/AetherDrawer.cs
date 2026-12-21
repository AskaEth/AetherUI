// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    public enum AetherDrawerSide
    {
        Right = 0,
        Left = 1,
    }

    public static class AetherDrawerSides
    {
        public static readonly string[] Keys = { "right", "left" };

        public static string Key(AetherDrawerSide side)
        {
            return side == AetherDrawerSide.Left ? "left" : "right";
        }

        public static AetherDrawerSide FromKey(string key)
        {
            if (!string.IsNullOrEmpty(key)
                && string.Equals(key.Trim(), "left", StringComparison.OrdinalIgnoreCase))
            {
                return AetherDrawerSide.Left;
            }
            return AetherDrawerSide.Right;
        }
    }

    public sealed class AetherDrawerAction
    {
        public string Label { get; internal set; }
        public AetherButtonVariant Variant { get; internal set; }
        public int Index { get; internal set; }
        public AetherButton Button { get; internal set; }
    }

    /// <summary>
    /// Side drawer panel with a header (wrapped title plus close button), a wrapping body and
    /// right-aligned footer actions. The 380 px surface follows ContainerMode (OFF by default:
    /// no fill/wash/shell while header, body, close button and footer actions stay rendered)
    /// plus local surface/transparency/radius/container overrides with PANEL corners and the
    /// Mist/Peach wash. Left and right sides slide by the shared slow transition with reduced
    /// motion jumping straight to the terminal state; OpenProgress stays host-drivable.
    /// No solid border and no inner shadow are drawn. UI Toolkit limitations: no backdrop blur
    /// (surface uses the resolved fill with blur 0 and marks BackdropBlurFallbackActive) and no
    /// CSS box-shadow; body overflow clipping is left to the host.
    /// </summary>
    public sealed class AetherDrawer : AetherElement
    {
        public const int DefaultWidth = 380;
        public const int ContentGap = 16;
        public const int HeaderGap = 12;
        public const int FooterGap = 8;
        public const int CloseButtonSize = 24;

        private readonly VisualElement _header;
        private readonly Label _titleLabel;
        private readonly AetherButton _closeButton;
        private readonly VisualElement _body;
        private readonly Label _bodyLabel;
        private readonly VisualElement _footer;
        private readonly List<AetherDrawerAction> _actions = new List<AetherDrawerAction>();
        private string _title = string.Empty;
        private string _bodyText = string.Empty;
        private AetherDrawerSide _side = AetherDrawerSide.Right;
        private int _drawerWidth = DefaultWidth;
        private AetherColorRole _tintRole = AetherColorRole.Mist;
        private bool _isOpen;
        private float _progress;
        private bool _hasCustomBody;
        private IVisualElementScheduledItem _animation;

        public AetherDrawer(AetherTheme theme = null)
            : this(string.Empty, string.Empty, theme)
        {
        }

        public AetherDrawer(string title, string body = "", AetherTheme theme = null)
            : base(theme)
        {
            _title = title ?? string.Empty;
            _bodyText = body ?? string.Empty;
            focusable = false;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.alignSelf = Align.FlexEnd;
            style.width = _drawerWidth;
            style.maxWidth = Length.Percent(100);
            style.overflow = Overflow.Hidden;

            _header = new VisualElement();
            _header.name = "aether-drawer-header";
            _header.style.flexDirection = FlexDirection.Row;
            _header.style.alignItems = Align.Center;
            _header.style.flexShrink = 0;
            Add(_header);

            _titleLabel = new Label();
            _titleLabel.name = "aether-drawer-title";
            _titleLabel.pickingMode = PickingMode.Ignore;
            _titleLabel.style.flexGrow = 1f;
            _titleLabel.style.flexShrink = 1f;
            _header.Add(_titleLabel);

            _closeButton = new AetherButton("×", AetherButtonVariant.Icon, Theme);
            _closeButton.name = "aether-drawer-close";
            _closeButton.style.marginLeft = Space(2);
            _closeButton.Clicked += OnCloseButtonClicked;
            _header.Add(_closeButton);

            _body = new VisualElement();
            _body.name = "aether-drawer-body";
            _body.style.flexDirection = FlexDirection.Column;
            _body.style.alignItems = Align.Stretch;
            _body.style.flexGrow = 1f;
            _body.style.flexShrink = 1f;
            Add(_body);

            _bodyLabel = new Label();
            _bodyLabel.name = "aether-drawer-body-label";
            _bodyLabel.pickingMode = PickingMode.Ignore;
            _body.Add(_bodyLabel);

            _footer = new VisualElement();
            _footer.name = "aether-drawer-footer";
            _footer.style.flexDirection = FlexDirection.Row;
            _footer.style.flexWrap = Wrap.Wrap;
            _footer.style.justifyContent = Justify.FlexEnd;
            _footer.style.alignItems = Align.Center;
            _footer.style.flexShrink = 0;
            Add(_footer);

            _isOpen = true;
            _progress = 1f;
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (HandleKeyDown(evt.keyCode))
                {
                    evt.StopPropagation();
                }
            });
            UpdateAccessible();
            RefreshStyle();
        }

        public event Action<bool> OpenedChanged;
        public event Action Opened;
        public event Action Closed;
        public event Action EscapePressed;
        public event Action<int, string> FooterActionClicked;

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

        public string Body
        {
            get { return _bodyText; }
            set
            {
                _bodyText = value ?? string.Empty;
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public AetherDrawerSide Side
        {
            get { return _side; }
            set
            {
                _side = value == AetherDrawerSide.Left ? AetherDrawerSide.Left : AetherDrawerSide.Right;
                RefreshStyle();
            }
        }

        public int Width
        {
            get { return _drawerWidth; }
            set
            {
                _drawerWidth = value > 0 ? value : DefaultWidth;
                RefreshStyle();
            }
        }

        public AetherColorRole TintRole
        {
            get { return _tintRole; }
            set
            {
                _tintRole = value;
                RefreshStyle();
            }
        }

        public void SetTintRole(AetherColorRole role)
        {
            TintRole = role;
        }

        public bool IsOpen
        {
            get { return _isOpen; }
        }

        public float OpenProgress
        {
            get { return _progress; }
        }

        public bool IsAnimating
        {
            get { return _animation != null; }
        }

        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }

        public string AccessibleRole { get; private set; }
        public string CloseAccessibleName
        {
            get
            {
                string trimmed = _title != null ? _title.Trim() : string.Empty;
                return string.IsNullOrEmpty(trimmed) ? "Close drawer" : "Close " + trimmed;
            }
        }
        public string CloseAccessibleDescription
        {
            get { return "Aether drawer close button"; }
        }

        public VisualElement HeaderElement
        {
            get { return _header; }
        }
        public VisualElement BodyElement
        {
            get { return _body; }
        }
        public VisualElement FooterElement
        {
            get { return _footer; }
        }
        public Label TitleLabel
        {
            get { return _titleLabel; }
        }
        public Label BodyLabel
        {
            get { return _bodyLabel; }
        }
        public AetherButton CloseButton
        {
            get { return _closeButton; }
        }
        public AetherFocusRingElement FocusRing
        {
            get { return _closeButton != null ? _closeButton.FocusRing : null; }
        }
        public IReadOnlyList<AetherDrawerAction> FooterActions
        {
            get { return _actions; }
        }
        public int FooterActionCount
        {
            get { return _actions.Count; }
        }

        public Color PanelFillColor { get; private set; }
        public int EffectiveRadiusPx { get; private set; }
        public int EffectiveTransitionMs
        {
            get { return TransitionDurationMs; }
        }
        public int SlideOffsetPx { get; private set; }
        public int ContentPadding
        {
            get { return CardPadding; }
        }

        public void Show()
        {
            StartOpen();
        }

        public void Open()
        {
            StartOpen();
        }

        public void Hide()
        {
            StartClose();
        }

        public void Close()
        {
            StartClose();
        }

        public void SetOpen(bool open)
        {
            SetOpenInternal(open, false, true);
        }

        public void StartOpen()
        {
            SetOpenInternal(true, true, true);
        }

        public void StartClose()
        {
            SetOpenInternal(false, true, true);
        }

        public void SetOpenProgress(float progress)
        {
            CancelAnimation();
            _progress = Mathf.Clamp01(progress);
            RefreshStyle();
        }

        public void SetSide(AetherDrawerSide side)
        {
            Side = side;
        }

        public void SetSide(string key)
        {
            Side = AetherDrawerSides.FromKey(key);
        }

        public AetherDrawerAction AddFooterAction(string label, AetherButtonVariant variant = AetherButtonVariant.Secondary)
        {
            AetherDrawerAction action = new AetherDrawerAction();
            action.Label = label ?? string.Empty;
            action.Variant = variant;
            action.Index = _actions.Count;
            AetherButton button = new AetherButton(action.Label, variant, Theme);
            button.name = "aether-drawer-action-" + action.Index;
            button.style.marginLeft = action.Index > 0 ? FooterGap : 0;
            button.style.marginTop = FooterGap;
            button.Clicked += OnFooterActionButtonClicked;
            action.Button = button;
            _actions.Add(action);
            _footer.Add(button);
            RefreshStyle();
            return action;
        }

        public AetherDrawerAction FooterActionAt(int index)
        {
            return index >= 0 && index < _actions.Count ? _actions[index] : null;
        }

        public void ClearFooterActions()
        {
            for (int i = 0; i < _actions.Count; i++)
            {
                if (_actions[i].Button != null)
                {
                    _actions[i].Button.Clicked -= OnFooterActionButtonClicked;
                    _actions[i].Button.RemoveFromHierarchy();
                }
            }
            _actions.Clear();
            RefreshStyle();
        }

        public void AddBodyContent(VisualElement child)
        {
            if (child == null)
            {
                return;
            }
            _body.Add(child);
            _hasCustomBody = true;
            RefreshStyle();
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
            if (keyCode == KeyCode.Escape)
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

        protected override void ClearInteractionState()
        {
            CancelAnimation();
            if (_closeButton != null)
            {
                _closeButton.SetHovered(false);
                _closeButton.SetPressed(false);
                _closeButton.SetShowFocusRing(false);
            }
            for (int i = 0; i < _actions.Count; i++)
            {
                if (_actions[i].Button != null)
                {
                    _actions[i].Button.SetHovered(false);
                    _actions[i].Button.SetPressed(false);
                    _actions[i].Button.SetShowFocusRing(false);
                }
            }
        }

        private void OnCloseButtonClicked(AetherButton button)
        {
            if (enabledSelf)
            {
                Close();
            }
        }

        private void OnFooterActionButtonClicked(AetherButton button)
        {
            if (!enabledSelf)
            {
                return;
            }
            for (int i = 0; i < _actions.Count; i++)
            {
                if (_actions[i].Button == button)
                {
                    if (FooterActionClicked != null)
                    {
                        FooterActionClicked(i, _actions[i].Label);
                    }
                    return;
                }
            }
        }

        private void SetOpenInternal(bool open, bool animate, bool notify)
        {
            bool changed = _isOpen != open;
            _isOpen = open;
            CancelAnimation();
            bool canAnimate = animate && !ReducedMotion && panel != null;
            float target = open ? 1f : 0f;
            if (!canAnimate || Mathf.Abs(_progress - target) < 1e-4f)
            {
                _progress = target;
                RefreshStyle();
                NotifyOpenState(changed, open, notify);
                return;
            }
            float from = _progress;
            IVisualElementScheduledItem item = null;
            item = AetherAnimation.Animate(
                this,
                from,
                target,
                SlowDurationMs,
                AetherEasing.Ease,
                v =>
                {
                    _progress = Mathf.Clamp01(v);
                    RefreshStyle();
                    if (Mathf.Abs(_progress - target) < 0.0005f && _animation == item)
                    {
                        _animation = null;
                    }
                });
            _animation = item;
            RefreshStyle();
            NotifyOpenState(changed, open, notify);
        }

        private void NotifyOpenState(bool changed, bool open, bool notify)
        {
            if (!notify || !changed)
            {
                return;
            }
            if (OpenedChanged != null)
            {
                OpenedChanged(open);
            }
            if (open)
            {
                if (Opened != null)
                {
                    Opened();
                }
            }
            else
            {
                if (Closed != null)
                {
                    Closed();
                }
            }
        }

        private void CancelAnimation()
        {
            AetherAnimation.Cancel(_animation);
            _animation = null;
        }

        private void UpdateAccessible()
        {
            AccessibleRole = "dialog";
            string trimmed = _title != null ? _title.Trim() : string.Empty;
            SetAccessibleText(
                string.IsNullOrEmpty(trimmed) ? "Drawer" : trimmed,
                "Aether drawer");
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            SyncChildThemes();

            float progress = Mathf.Clamp01(_progress);
            bool visible = _isOpen || progress > 0f;
            style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            style.opacity = (enabledSelf ? 1f : AetherStyle.DisabledOpacity) * progress;

            int padding = CardPadding;
            style.paddingTop = padding;
            style.paddingBottom = padding;
            style.paddingLeft = padding;
            style.paddingRight = padding;
            style.width = _drawerWidth;
            style.alignSelf = _side == AetherDrawerSide.Left ? Align.FlexStart : Align.FlexEnd;

            SlideOffsetPx = Mathf.RoundToInt((1f - progress) * _drawerWidth);
            style.left = _side == AetherDrawerSide.Left ? -SlideOffsetPx : SlideOffsetPx;

            ApplyBaseSurface(
                true,
                true,
                ResolveColor(_tintRole),
                ResolveColor(AetherTokens.TintPair(_tintRole)));
            PanelFillColor = ContainerSurfaceVisible ? AppliedFillColor : Color.clear;
            EffectiveRadiusPx = AppliedRadiusPx;
            ApplyTransitionsTo(this);

            _header.style.marginBottom = ContentGap;
            _body.style.marginBottom = 0;
            _footer.style.marginTop = 0;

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
            if (_closeButton != null)
            {
                _closeButton.AccessibleName = CloseAccessibleName;
                _closeButton.AccessibleDescription = CloseAccessibleDescription;
            }

            bool hasBodyText = !string.IsNullOrEmpty(_bodyText);
            _bodyLabel.text = _bodyText;
            _bodyLabel.style.display = hasBodyText ? DisplayStyle.Flex : DisplayStyle.None;
            if (hasBodyText)
            {
                AetherStyle.ApplyText(
                    _bodyLabel,
                    ResolveTypography(AetherTypographyRole.Body),
                    ResolveColor(AetherColorRole.Text));
            }
            bool hasBody = hasBodyText || _hasCustomBody;
            _body.style.display = hasBody ? DisplayStyle.Flex : DisplayStyle.None;

            bool hasFooter = _actions.Count > 0 || _footer.childCount > 0;
            _footer.style.display = hasFooter ? DisplayStyle.Flex : DisplayStyle.None;
            if (hasFooter)
            {
                _footer.style.marginTop = ContentGap;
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
    }
}
