// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    public enum AetherToastTone
    {
        Info = 0,
        Success = 1,
        Warning = 2,
        Danger = 3,
    }

    public static class AetherToastTones
    {
        public static readonly string[] Keys = { "info", "success", "warning", "danger" };

        public static string Key(AetherToastTone tone)
        {
            int index = (int)tone;
            return index >= 0 && index < Keys.Length ? Keys[index] : "info";
        }

        public static AetherToastTone FromKey(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string folded = key.Trim().ToLowerInvariant();
                for (int i = 0; i < Keys.Length; i++)
                {
                    if (Keys[i] == folded)
                    {
                        return (AetherToastTone)i;
                    }
                }
            }
            return AetherToastTone.Info;
        }
    }

    /// <summary>
    /// Floating status toast with info/success/warning/danger tones, status dot, wrapping
    /// text, a manual dismiss button and a host-driven auto-dismiss timer progress. Enter/exit
    /// uses the slow motion duration, 8 px rise and 0.98 scale; reduced motion zeroes the
    /// transition and keeps the final state. Floating layers keep their own surface
    /// independent of ContainerMode. Accessible role is "alert" for danger and "status"
    /// otherwise with accessible name/description. UI Toolkit limitations: no backdrop blur
    /// (resolved fill with blur 0 and BackdropBlurFallbackActive) and no CSS box-shadow.
    /// </summary>
    public sealed class AetherToast : AetherElement
    {
        public const int DefaultDurationMs = 4000;
        public const int PreferredWidth = 384;
        public const int MinHeight = 48;
        public const int PaddingVertical = 12;
        public const int PaddingHorizontal = 16;
        public const int ContentGap = 12;
        public const int DotSize = 8;
        public const int EnterOffsetY = 8;
        public const float EnterScaleStart = 0.98f;

        private readonly VisualElement _dot;
        private readonly Label _label;
        private readonly AetherButton _closeButton;
        private readonly VisualElement _timerBar;
        private string _text = string.Empty;
        private AetherToastTone _tone;
        private int _durationMs = DefaultDurationMs;
        private bool _active = true;
        private bool _leaving;
        private float _progress = 1f;
        private float _timerProgress;
        private bool _dismissedNotified;
        private bool _showCloseButton = true;
        private bool _autoDismiss = true;

        public AetherToast(string text, AetherToastTone tone = AetherToastTone.Info, AetherTheme theme = null)
            : base(theme)
        {
            _text = text ?? string.Empty;
            _tone = tone;
            focusable = false;
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.width = PreferredWidth;
            style.maxWidth = Length.Percent(100);
            style.minHeight = MinHeight;
            style.paddingTop = PaddingVertical;
            style.paddingBottom = PaddingVertical;
            style.paddingLeft = PaddingHorizontal;
            style.paddingRight = PaddingHorizontal;
            style.overflow = Overflow.Hidden;

            _dot = new VisualElement();
            _dot.name = "aether-toast-dot";
            _dot.pickingMode = PickingMode.Ignore;
            _dot.style.width = DotSize;
            _dot.style.height = DotSize;
            _dot.style.flexShrink = 0;
            _dot.style.marginRight = ContentGap;
            Add(_dot);

            _label = new Label();
            _label.name = "aether-toast-label";
            _label.pickingMode = PickingMode.Ignore;
            _label.style.flexGrow = 1f;
            _label.style.flexShrink = 1f;
            Add(_label);

            _closeButton = new AetherButton("×", AetherButtonVariant.Icon, Theme);
            _closeButton.name = "aether-toast-close";
            _closeButton.style.marginLeft = Space(1);
            _closeButton.Clicked += OnCloseButtonClicked;
            Add(_closeButton);

            _timerBar = new VisualElement();
            _timerBar.name = "aether-toast-timer";
            _timerBar.pickingMode = PickingMode.Ignore;
            _timerBar.style.position = Position.Absolute;
            _timerBar.style.left = 0;
            _timerBar.style.bottom = 0;
            _timerBar.style.height = 2;
            Add(_timerBar);

            UpdateAccessible();
            RefreshStyle();
        }

        public AetherToast(AetherTheme theme, string text, AetherToastTone tone = AetherToastTone.Info)
            : this(text, tone, theme)
        {
        }

        public event Action<AetherToast> Dismissed;
        public event Action<AetherToast> DismissRequested;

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

        public AetherToastTone Tone
        {
            get { return _tone; }
            set
            {
                _tone = value;
                UpdateAccessible();
                RefreshStyle();
            }
        }

        public int DurationMs
        {
            get { return _durationMs; }
            set
            {
                _durationMs = Mathf.Max(0, value);
                RefreshStyle();
            }
        }

        public bool AutoDismiss
        {
            get { return _autoDismiss; }
            set
            {
                _autoDismiss = value;
                UpdateTimerBar();
            }
        }

        public bool ShowCloseButton
        {
            get { return _showCloseButton; }
            set
            {
                _showCloseButton = value;
                RefreshStyle();
            }
        }

        public bool IsActive
        {
            get { return _active; }
        }

        public bool Active
        {
            get { return _active; }
        }

        public bool IsLeaving
        {
            get { return _leaving; }
        }

        public float Progress
        {
            get { return _progress; }
        }

        public float TimerProgress
        {
            get { return _timerProgress; }
        }

        public float RemainingFraction
        {
            get { return 1f - Mathf.Clamp01(_timerProgress); }
        }

        public string AccessibleRole { get; private set; }
        public Label LabelElement
        {
            get { return _label; }
        }
        public VisualElement DotElement
        {
            get { return _dot; }
        }
        public VisualElement TimerBarElement
        {
            get { return _timerBar; }
        }
        public AetherButton CloseButton
        {
            get { return _closeButton; }
        }
        public Color TextColor { get; private set; }
        public Color StatusDotColor { get; private set; }
        public Color BackgroundColor
        {
            get { return AppliedFillColor; }
        }
        public int EffectiveRadiusPx { get; private set; }
        public int EffectiveTransitionMs { get; private set; }
        public int EnterOffsetPx { get; private set; }
        public float ScaleFactor { get; private set; }
        public float TimerBarWidthPercent { get; private set; }

        public void Show()
        {
            _active = true;
            _leaving = false;
            _progress = 1f;
            _timerProgress = 0f;
            _dismissedNotified = false;
            RefreshStyle();
        }

        public void BeginDismiss()
        {
            if (!_active || _leaving)
            {
                return;
            }
            _leaving = true;
            if (DismissRequested != null)
            {
                DismissRequested(this);
            }
            RefreshStyle();
        }

        public void Dismiss()
        {
            if (!_active && !_leaving)
            {
                if (!_dismissedNotified)
                {
                    _dismissedNotified = true;
                    if (Dismissed != null)
                    {
                        Dismissed(this);
                    }
                }
                return;
            }
            if (DismissRequested != null && !_leaving)
            {
                DismissRequested(this);
            }
            _active = false;
            _leaving = false;
            _progress = 0f;
            RefreshStyle();
            if (!_dismissedNotified)
            {
                _dismissedNotified = true;
                if (Dismissed != null)
                {
                    Dismissed(this);
                }
            }
        }

        public void SetProgress(float progress)
        {
            _progress = Mathf.Clamp01(progress);
            RefreshStyle();
        }

        public void SetTimerProgress(float progress)
        {
            _timerProgress = Mathf.Clamp01(progress);
            UpdateTimerBar();
        }

        /// <summary>Host/scheduler-driven timer tick; returns true when the toast auto-dismisses.</summary>
        public bool AdvanceTimer(float deltaSeconds)
        {
            if (!_active || !_autoDismiss || _durationMs <= 0 || deltaSeconds <= 0f)
            {
                return false;
            }
            float elapsedMs = _timerProgress * _durationMs + deltaSeconds * 1000f;
            if (elapsedMs >= _durationMs)
            {
                _timerProgress = 1f;
                UpdateTimerBar();
                Dismiss();
                return true;
            }
            _timerProgress = Mathf.Clamp01(elapsedMs / _durationMs);
            UpdateTimerBar();
            return false;
        }

        public void ResetTimer()
        {
            _timerProgress = 0f;
            UpdateTimerBar();
        }

        internal void ResetInteractionState()
        {
            ClearInteractionState();
        }

        protected override void ClearInteractionState()
        {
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
                Dismiss();
            }
        }

        private void UpdateAccessible()
        {
            AccessibleRole = _tone == AetherToastTone.Danger ? "alert" : "status";
            SetAccessibleText(
                string.IsNullOrEmpty(_text) ? "Toast" : _text,
                "Aether " + AetherToastTones.Key(_tone) + " toast");
        }

        private void UpdateTimerBar()
        {
            TimerBarWidthPercent = RemainingFraction * 100f;
            if (_timerBar != null)
            {
                _timerBar.style.width = Length.Percent(TimerBarWidthPercent);
                bool visible = _autoDismiss && _durationMs > 0 && _active;
                _timerBar.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            if (_closeButton != null && _closeButton.Theme != Theme)
            {
                _closeButton.SetTheme(Theme);
            }
            if (_closeButton != null)
            {
                _closeButton.AccessibleName = "Dismiss toast";
                _closeButton.AccessibleDescription = "Aether toast close button";
                _closeButton.style.display = _showCloseButton ? DisplayStyle.Flex : DisplayStyle.None;
            }

            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            Color fill;
            Color textColor;
            Color dotColor;
            AetherColorRole tintRole;
            AetherColorRole pairRole;
            switch (_tone)
            {
                case AetherToastTone.Success:
                    fill = AetherColor.WithAlpha(ResolveColor(AetherColorRole.SuccessSoft), resolution.StatusOpacity);
                    textColor = ResolveColor(AetherColorRole.Success);
                    dotColor = ResolveColor(AetherColorRole.Success);
                    tintRole = AetherColorRole.Mint;
                    pairRole = AetherColorRole.Mint;
                    break;
                case AetherToastTone.Warning:
                    fill = AetherColor.WithAlpha(ResolveColor(AetherColorRole.WarningSoft), resolution.StatusOpacity);
                    textColor = ResolveColor(AetherColorRole.Warning);
                    dotColor = ResolveColor(AetherColorRole.Warning);
                    tintRole = AetherColorRole.Peach;
                    pairRole = AetherColorRole.Peach;
                    break;
                case AetherToastTone.Danger:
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
            EffectiveRadiusPx = radius;
            ApplySurfaceVisual(
                fill,
                radius,
                true,
                ResolveColor(tintRole),
                ResolveColor(pairRole),
                true);
            TextColor = textColor;
            StatusDotColor = dotColor;

            float progress = Mathf.Clamp01(_progress);
            style.opacity = (enabledSelf ? 1f : AetherStyle.DisabledOpacity) * progress;
            style.display = _active && progress > 0f ? DisplayStyle.Flex : DisplayStyle.None;
            EnterOffsetPx = Mathf.RoundToInt((1f - progress) * EnterOffsetY);
            ScaleFactor = Mathf.Lerp(EnterScaleStart, 1f, progress);
            style.top = EnterOffsetPx;
            style.scale = new Scale(new Vector2(ScaleFactor, ScaleFactor));
            EffectiveTransitionMs = SlowDurationMs;
            AetherStyle.ApplyTransitions(this, SlowDurationMs);

            AetherStyle.SetRadius(_dot, DotSize * 0.5f);
            _dot.style.backgroundColor = dotColor;

            _label.text = _text;
            AetherStyle.ApplyText(_label, ResolveTypography(AetherTypographyRole.Control), textColor);

            if (_timerBar != null)
            {
                AetherStyle.SetBorderless(_timerBar);
                _timerBar.style.backgroundColor = AetherColor.WithAlpha(dotColor, 0.55f);
            }
            UpdateTimerBar();
        }
    }

    /// <summary>
    /// Floating toast queue region: shows up to three toasts at a time and queues the rest
    /// FIFO, promoting the next toast when one expires or is dismissed manually. Timing is
    /// host-driven via Tick(deltaSeconds) or optionally by a UI Toolkit scheduler when Attached
    /// (AutoSchedule). The scheduler uses real elapsed time (Time.realtimeSinceStartup deltas,
    /// or a manually driven clock via AdvanceSchedulerClock) instead of frame deltaTime, so
    /// 100 ms callbacks still expire a 4 s toast in about 4 s and Editor non-play mode advances
    /// normally. The region itself is a transparent floating host: toasts keep their own
    /// surfaces and ContainerMode never affects the region or its toasts. Reduced motion
    /// zeroes toast transitions while preserving visibility and auto-dismiss behavior.
    /// </summary>
    public sealed class AetherToastRegion : AetherElement
    {
        public const int MaxVisible = 3;

        private readonly List<AetherToast> _visible = new List<AetherToast>();
        private readonly List<AetherToast> _queue = new List<AetherToast>();
        private IVisualElementScheduledItem _tickItem;
        private bool _autoSchedule = true;
        private bool _suppressPromote;
        private float _lastSchedulerTime;
        private bool _schedulerClockInitialized;

        public AetherToastRegion(AetherTheme theme = null)
            : base(theme)
        {
            focusable = false;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.FlexEnd;
            style.flexShrink = 0;
            UpdateAccessible();
            RegisterCallback<AttachToPanelEvent>(evt => StartScheduler());
            RegisterCallback<DetachFromPanelEvent>(evt => StopScheduler());
            RefreshStyle();
        }

        public event Action<AetherToast> ToastShown;
        public event Action<AetherToast> ToastDismissed;
        public event Action<AetherToast> ToastQueued;

        public IReadOnlyList<AetherToast> Toasts
        {
            get { return _visible; }
        }

        public IReadOnlyList<AetherToast> VisibleToasts
        {
            get { return _visible; }
        }

        public IReadOnlyList<AetherToast> QueuedToasts
        {
            get { return _queue; }
        }

        public int VisibleCount
        {
            get { return _visible.Count; }
        }

        public int QueuedCount
        {
            get { return _queue.Count; }
        }

        public int TotalCount
        {
            get { return _visible.Count + _queue.Count; }
        }

        public int MaxVisibleCount
        {
            get { return MaxVisible; }
        }

        public bool AutoSchedule
        {
            get { return _autoSchedule; }
            set
            {
                _autoSchedule = value;
                if (_autoSchedule && panel != null)
                {
                    StartScheduler();
                }
                else
                {
                    StopScheduler();
                }
            }
        }

        public float LastSchedulerTime
        {
            get { return _lastSchedulerTime; }
        }

        public string AccessibleRole { get; private set; }

        public AetherToast Show(string text, AetherToastTone tone = AetherToastTone.Info, int durationMs = AetherToast.DefaultDurationMs)
        {
            AetherToast toast = new AetherToast(text, tone, Theme);
            toast.DurationMs = durationMs;
            Enqueue(toast);
            return toast;
        }

        public AetherToast Enqueue(string text, AetherToastTone tone = AetherToastTone.Info, int durationMs = AetherToast.DefaultDurationMs)
        {
            return Show(text, tone, durationMs);
        }

        public void Enqueue(AetherToast toast)
        {
            if (toast == null || _visible.Contains(toast) || _queue.Contains(toast))
            {
                return;
            }
            if (toast.Theme != Theme)
            {
                toast.SetTheme(Theme);
            }
            toast.Dismissed += OnToastDismissed;
            if (_visible.Count < MaxVisible)
            {
                AddVisible(toast);
            }
            else
            {
                _queue.Add(toast);
                if (ToastQueued != null)
                {
                    ToastQueued(toast);
                }
            }
        }

        public void Tick(float deltaSeconds)
        {
            if (deltaSeconds <= 0f || _visible.Count == 0)
            {
                return;
            }
            AetherToast[] snapshot = _visible.ToArray();
            for (int i = 0; i < snapshot.Length; i++)
            {
                AetherToast toast = snapshot[i];
                if (toast != null && _visible.Contains(toast))
                {
                    toast.AdvanceTimer(deltaSeconds);
                }
            }
        }

        public void Advance(float deltaSeconds)
        {
            Tick(deltaSeconds);
        }

        public void Dismiss(AetherToast toast)
        {
            if (toast == null)
            {
                return;
            }
            if (_queue.Contains(toast))
            {
                _queue.Remove(toast);
                toast.Dismissed -= OnToastDismissed;
                toast.Dismiss();
                if (ToastDismissed != null)
                {
                    ToastDismissed(toast);
                }
                return;
            }
            if (_visible.Contains(toast))
            {
                toast.Dismiss();
            }
        }

        public void DismissAll()
        {
            _suppressPromote = true;
            try
            {
                AetherToast[] visibleSnapshot = _visible.ToArray();
                for (int i = 0; i < visibleSnapshot.Length; i++)
                {
                    if (visibleSnapshot[i] != null)
                    {
                        visibleSnapshot[i].Dismiss();
                    }
                }
                AetherToast[] queueSnapshot = _queue.ToArray();
                for (int i = 0; i < queueSnapshot.Length; i++)
                {
                    AetherToast queued = queueSnapshot[i];
                    if (queued == null)
                    {
                        continue;
                    }
                    queued.Dismissed -= OnToastDismissed;
                    _queue.Remove(queued);
                    queued.Dismiss();
                    if (ToastDismissed != null)
                    {
                        ToastDismissed(queued);
                    }
                }
                _queue.Clear();
            }
            finally
            {
                _suppressPromote = false;
            }
        }

        protected override void ClearInteractionState()
        {
            for (int i = 0; i < _visible.Count; i++)
            {
                if (_visible[i] != null)
                {
                    _visible[i].ResetInteractionState();
                }
            }
            for (int i = 0; i < _queue.Count; i++)
            {
                if (_queue[i] != null)
                {
                    _queue[i].ResetInteractionState();
                }
            }
        }

        public override void SetTheme(AetherTheme theme)
        {
            base.SetTheme(theme);
            SyncTheme();
        }

        private void SyncTheme()
        {
            for (int i = 0; i < _visible.Count; i++)
            {
                if (_visible[i] != null && _visible[i].Theme != Theme)
                {
                    _visible[i].SetTheme(Theme);
                }
            }
            for (int i = 0; i < _queue.Count; i++)
            {
                if (_queue[i] != null && _queue[i].Theme != Theme)
                {
                    _queue[i].SetTheme(Theme);
                }
            }
        }

        /// <summary>
        /// Initializes or re-bases the scheduler clock used to compute real elapsed deltas.
        /// Exposed so hosts/tests can drive the scheduler deterministically.
        /// </summary>
        public void ResetSchedulerClock(float nowSeconds)
        {
            _lastSchedulerTime = nowSeconds;
            _schedulerClockInitialized = true;
        }

        /// <summary>
        /// Advances the scheduler clock to nowSeconds and feeds the elapsed real time into
        /// Tick(deltaSeconds), returning the consumed delta (0 when not yet initialized, or
        /// when the timestamp is equal/earlier). The UI Toolkit scheduler calls this with
        /// Time.realtimeSinceStartup on each 100 ms callback.
        /// </summary>
        public float AdvanceSchedulerClock(float nowSeconds)
        {
            if (!_schedulerClockInitialized)
            {
                _lastSchedulerTime = nowSeconds;
                _schedulerClockInitialized = true;
                return 0f;
            }
            float delta = nowSeconds - _lastSchedulerTime;
            if (delta <= 0f)
            {
                return 0f;
            }
            _lastSchedulerTime = nowSeconds;
            Tick(delta);
            return delta;
        }

        private void StartScheduler()
        {
            if (!_autoSchedule || panel == null || _tickItem != null)
            {
                return;
            }
            _lastSchedulerTime = Time.realtimeSinceStartup;
            _schedulerClockInitialized = true;
            _tickItem = schedule.Execute(OnSchedulerTick).Every(100);
        }

        private void OnSchedulerTick()
        {
            if (!_autoSchedule || _tickItem == null)
            {
                return;
            }
            AdvanceSchedulerClock(Time.realtimeSinceStartup);
        }

        private void StopScheduler()
        {
            if (_tickItem != null)
            {
                _tickItem.Pause();
                _tickItem = null;
            }
        }

        private void AddVisible(AetherToast toast)
        {
            _visible.Add(toast);
            if (toast.parent != null && toast.parent != this)
            {
                toast.RemoveFromHierarchy();
            }
            if (toast.parent != this)
            {
                Add(toast);
            }
            toast.Show();
            Spacing();
            if (ToastShown != null)
            {
                ToastShown(toast);
            }
        }

        private void OnToastDismissed(AetherToast toast)
        {
            if (toast == null)
            {
                return;
            }
            if (_visible.Contains(toast))
            {
                _visible.Remove(toast);
                toast.Dismissed -= OnToastDismissed;
                toast.RemoveFromHierarchy();
                Spacing();
                if (ToastDismissed != null)
                {
                    ToastDismissed(toast);
                }
                if (!_suppressPromote)
                {
                    PromoteNext();
                }
                return;
            }
            if (_queue.Contains(toast))
            {
                _queue.Remove(toast);
                toast.Dismissed -= OnToastDismissed;
                if (ToastDismissed != null)
                {
                    ToastDismissed(toast);
                }
            }
        }

        private void PromoteNext()
        {
            while (_visible.Count < MaxVisible && _queue.Count > 0)
            {
                AetherToast next = _queue[0];
                _queue.RemoveAt(0);
                if (next == null)
                {
                    continue;
                }
                AddVisible(next);
            }
        }

        private void Spacing()
        {
            for (int i = 0; i < _visible.Count; i++)
            {
                if (_visible[i] != null)
                {
                    _visible[i].style.marginTop = i > 0 ? Space(1) : 0;
                }
            }
        }

        private void UpdateAccessible()
        {
            AccessibleRole = "region";
            SetAccessibleText("Notifications", "Aether toast region");
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            ClearRootSurface();
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.FlexEnd;
            style.backgroundColor = Color.clear;
            SyncTheme();
            Spacing();
        }
    }
}
