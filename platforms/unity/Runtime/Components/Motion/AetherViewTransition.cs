// Aether UI · Unity 0.1.1
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>Lifecycle phase of an AetherViewTransition run.</summary>
    public enum AetherViewTransitionPhase
    {
        Idle = 0,
        Exiting = 1,
        Rendering = 2,
        Entering = 3,
        Completed = 4,
        Cancelled = 5,
        Failed = 6,
        Destroyed = 7,
    }

    /// <summary>Why an AetherViewTransition run ended before completion.</summary>
    public enum AetherViewTransitionCancelReason
    {
        None = 0,
        Cancelled = 1,
        Replaced = 2,
        Destroyed = 3,
    }

    /// <summary>Where focus goes when a new view is mounted.</summary>
    public enum AetherViewTransitionFocusMode
    {
        None = 0,
        FirstFocusable = 1,
        Container = 2,
        Custom = 3,
    }

    public delegate VisualElement AetherViewRender(AetherViewRenderContext context);

    public delegate Task<VisualElement> AetherAsyncViewRender(AetherViewRenderContext context);

    /// <summary>
    /// Options for AetherViewTransition.Mount. Timing and curves default to tokens.motion.dynamic
    /// through AetherMotion (enter 220ms + EnterEase, exit 140ms + ExitEase). Theme or
    /// ReducedMotion completes every transition immediately without animations. KeepAlive
    /// recognises AetherElement components marked KeepAlive (or AetherKeepAliveSlot placeholders)
    /// and preserves their instances/state across views; default false ReplayKeepAliveAnimation
    /// never starts a separate enter/exit motion on preserved instances.
    /// </summary>
    public sealed class AetherViewTransitionOptions
    {
        public AetherViewTransitionOptions()
        {
            EnterVariant = AetherMotionVariant.Rise;
            ExitVariant = AetherMotionVariant.Fade;
            EnterDelayMs = 0;
            ExitDelayMs = 0;
            KeepAliveEnabled = true;
            RestoreKeepAliveFocus = true;
            ResetScrollToTop = true;
            FocusMode = AetherViewTransitionFocusMode.FirstFocusable;
            FocusFallbackToContainer = true;
            AccessibleRole = "region";
        }

        public AetherMotionVariant EnterVariant { get; set; }
        public AetherMotionVariant ExitVariant { get; set; }
        public int? EnterDurationMs { get; set; }
        public int? ExitDurationMs { get; set; }
        public Func<float, float> EnterEasing { get; set; }
        public Func<float, float> ExitEasing { get; set; }
        public int EnterDelayMs { get; set; }
        public int ExitDelayMs { get; set; }
        public float? Rise { get; set; }
        public float? Scale { get; set; }
        public AetherTheme Theme { get; set; }
        public bool ReducedMotion { get; set; }
        public bool KeepAliveEnabled { get; set; }
        public bool ReplayKeepAliveAnimation { get; set; }
        public bool RestoreKeepAliveFocus { get; set; }
        public bool ResetScrollToTop { get; set; }
        public AetherViewTransitionFocusMode FocusMode { get; set; }
        public bool FocusFallbackToContainer { get; set; }
        public Func<VisualElement, VisualElement> FocusResolver { get; set; }
        public string AccessibleRole { get; set; }

        internal bool ManualClock { get; set; }
        internal bool SimulateAttached { get; set; }

        public bool IsReducedMotion
        {
            get { return AetherMotion.IsReducedMotion(BuildMotionOptions(false)); }
        }

        public int EffectiveEnterDurationMs
        {
            get { return AetherMotion.DurationMs(AetherMotionKind.Enter, EnterVariant, BuildMotionOptions(true)); }
        }

        public int EffectiveExitDurationMs
        {
            get { return AetherMotion.DurationMs(AetherMotionKind.Exit, ExitVariant, BuildMotionOptions(false)); }
        }

        public AetherViewTransitionOptions WithEnterVariant(AetherMotionVariant variant)
        {
            EnterVariant = variant;
            return this;
        }

        public AetherViewTransitionOptions WithEnterVariant(string variant)
        {
            EnterVariant = AetherMotion.VariantFromKey(variant, EnterVariant);
            return this;
        }

        public AetherViewTransitionOptions WithExitVariant(AetherMotionVariant variant)
        {
            ExitVariant = variant;
            return this;
        }

        public AetherViewTransitionOptions WithExitVariant(string variant)
        {
            ExitVariant = AetherMotion.VariantFromKey(variant, ExitVariant);
            return this;
        }

        public AetherViewTransitionOptions WithEnterDuration(int durationMs)
        {
            EnterDurationMs = Mathf.Max(0, durationMs);
            return this;
        }

        public AetherViewTransitionOptions WithExitDuration(int durationMs)
        {
            ExitDurationMs = Mathf.Max(0, durationMs);
            return this;
        }

        public AetherViewTransitionOptions WithEnterEasing(Func<float, float> easing)
        {
            EnterEasing = easing;
            return this;
        }

        public AetherViewTransitionOptions WithExitEasing(Func<float, float> easing)
        {
            ExitEasing = easing;
            return this;
        }

        public AetherViewTransitionOptions WithEnterDelay(int delayMs)
        {
            EnterDelayMs = Mathf.Max(0, delayMs);
            return this;
        }

        public AetherViewTransitionOptions WithExitDelay(int delayMs)
        {
            ExitDelayMs = Mathf.Max(0, delayMs);
            return this;
        }

        public AetherViewTransitionOptions WithRise(float rise)
        {
            Rise = rise;
            return this;
        }

        public AetherViewTransitionOptions WithScale(float scale)
        {
            Scale = scale;
            return this;
        }

        public AetherViewTransitionOptions WithTheme(AetherTheme theme)
        {
            Theme = theme;
            return this;
        }

        public AetherViewTransitionOptions WithReducedMotion(bool reducedMotion = true)
        {
            ReducedMotion = reducedMotion;
            return this;
        }

        public AetherViewTransitionOptions WithKeepAlive(bool enabled = true)
        {
            KeepAliveEnabled = enabled;
            return this;
        }

        public AetherViewTransitionOptions WithReplayKeepAliveAnimation(bool replay = true)
        {
            ReplayKeepAliveAnimation = replay;
            return this;
        }

        public AetherViewTransitionOptions WithRestoreKeepAliveFocus(bool restore = true)
        {
            RestoreKeepAliveFocus = restore;
            return this;
        }

        public AetherViewTransitionOptions WithResetScroll(bool reset = true)
        {
            ResetScrollToTop = reset;
            return this;
        }

        public AetherViewTransitionOptions WithFocus(
            AetherViewTransitionFocusMode mode,
            bool fallbackToContainer = true)
        {
            FocusMode = mode;
            FocusFallbackToContainer = fallbackToContainer;
            return this;
        }

        public AetherViewTransitionOptions WithFocusResolver(Func<VisualElement, VisualElement> resolver)
        {
            FocusResolver = resolver;
            FocusMode = resolver != null
                ? AetherViewTransitionFocusMode.Custom
                : AetherViewTransitionFocusMode.FirstFocusable;
            return this;
        }

        public AetherViewTransitionOptions WithAccessibleRole(string role)
        {
            AccessibleRole = string.IsNullOrEmpty(role) ? "region" : role;
            return this;
        }

        internal AetherMotionOptions BuildMotionOptions(bool enter)
        {
            AetherMotionOptions options = new AetherMotionOptions();
            options.DurationMs = enter ? EnterDurationMs : ExitDurationMs;
            options.Easing = enter ? EnterEasing : ExitEasing;
            options.DelayMs = enter ? EnterDelayMs : ExitDelayMs;
            if (Rise.HasValue)
            {
                options.Rise = Rise;
            }
            if (Scale.HasValue)
            {
                options.Scale = Scale;
            }
            options.Theme = Theme;
            options.ReducedMotion = ReducedMotion;
            options.ManualClock = ManualClock;
            options.SimulateAttached = SimulateAttached;
            return options;
        }
    }

    /// <summary>
    /// Plain placeholder that marks a keep-alive slot in a new view. When the cached instance for
    /// KeepAliveKey exists it replaces the slot in place; otherwise the empty slot stays.
    /// </summary>
    public sealed class AetherKeepAliveSlot : VisualElement
    {
        public AetherKeepAliveSlot(string keepAliveKey)
        {
            KeepAliveKey = keepAliveKey ?? string.Empty;
            KeepAlive = true;
            pickingMode = PickingMode.Ignore;
        }

        public bool KeepAlive { get; private set; }
        public string KeepAliveKey { get; set; }
    }

    /// <summary>
    /// Context passed to a view render callback. CancellationToken/IsCancelled are triggered when
    /// the transition is superseded, cancelled or destroyed so stale render work can stop early.
    /// KeepAliveKeys/TryGetKeepAlive expose instances cached from the outgoing view before render
    /// runs, so the host can skip rebuilding them or insert them directly.
    /// </summary>
    public sealed class AetherViewRenderContext
    {
        private readonly Dictionary<string, VisualElement> _keepAlive;

        internal AetherViewRenderContext(
            AetherViewTransitionController controller,
            string key,
            string previousKey,
            CancellationToken cancellationToken,
            Dictionary<string, VisualElement> keepAlive)
        {
            Controller = controller;
            Key = key ?? string.Empty;
            PreviousKey = previousKey;
            CancellationToken = cancellationToken;
            _keepAlive = keepAlive ?? new Dictionary<string, VisualElement>();
            List<string> keys = new List<string>(_keepAlive.Keys);
            KeepAliveKeys = keys;
        }

        public AetherViewTransitionController Controller { get; private set; }
        public VisualElement Container { get { return Controller != null ? Controller.Container : null; } }
        public string Key { get; private set; }
        public string PreviousKey { get; private set; }
        public CancellationToken CancellationToken { get; private set; }
        public bool IsCancelled { get { return CancellationToken.IsCancellationRequested; } }
        public IReadOnlyList<string> KeepAliveKeys { get; private set; }

        public bool HasKeepAlive(string key)
        {
            return !string.IsNullOrEmpty(key) && _keepAlive.ContainsKey(key);
        }

        public bool TryGetKeepAlive(string key, out VisualElement element)
        {
            if (!string.IsNullOrEmpty(key) && _keepAlive.TryGetValue(key, out element))
            {
                return true;
            }
            element = null;
            return false;
        }

        public void ThrowIfCancelled()
        {
            CancellationToken.ThrowIfCancellationRequested();
        }
    }

    /// <summary>Event payload for AetherViewTransitionController notifications.</summary>
    public sealed class AetherViewTransitionEventArgs
    {
        public AetherViewTransitionController Controller { get; internal set; }
        public AetherViewTransitionHandle Handle { get; internal set; }
        public string Key { get; internal set; }
        public string PreviousKey { get; internal set; }
        public VisualElement View { get; internal set; }
        public VisualElement PreviousView { get; internal set; }
        public AetherViewTransitionPhase Phase { get; internal set; }
        public Exception Error { get; internal set; }
        public AetherViewTransitionCancelReason CancelReason { get; internal set; }
    }

    /// <summary>
    /// Cancellable, awaitable handle for one Go call. Completion resolves to true on success and
    /// false when cancelled, replaced, failed or destroyed.
    /// </summary>
    public sealed class AetherViewTransitionHandle
    {
        private readonly AetherViewTransitionController _controller;
        private readonly ViewTransitionRun _run;

        internal AetherViewTransitionHandle(AetherViewTransitionController controller, ViewTransitionRun run)
        {
            _controller = controller;
            _run = run;
        }

        internal ViewTransitionRun Run { get { return _run; } }
        public AetherViewTransitionController Controller { get { return _controller; } }
        public string Key { get { return _run.Key; } }
        public string PreviousKey { get { return _run.PreviousKey; } }
        public VisualElement View { get { return _run.NewView; } }
        public AetherViewTransitionPhase Phase { get { return _run.Phase; } }
        public AetherViewTransitionCancelReason CancelReason { get { return _run.CancelReason; } }
        public Exception Error { get { return _run.Error; } }
        public bool WasReducedMotion { get { return _run.WasReducedMotion; } }
        public bool IsRunning { get { return !_run.IsDone; } }
        public bool IsCompleted { get { return _run.Phase == AetherViewTransitionPhase.Completed; } }
        public bool IsCancelled { get { return _run.Phase == AetherViewTransitionPhase.Cancelled; } }
        public bool IsFaulted { get { return _run.Phase == AetherViewTransitionPhase.Failed; } }
        public bool IsDone { get { return _run.IsDone; } }
        public Task<bool> Completion { get { return _run.Completion.Task; } }

        public bool Cancel()
        {
            return _controller.CancelHandle(this);
        }

        public bool CompleteImmediately()
        {
            return _controller.CompleteImmediatelyFor(this);
        }

        public bool Advance(float deltaMs)
        {
            return _controller.AdvanceFor(this, deltaMs);
        }

        public AetherViewTransitionHandle Then(Action<AetherViewTransitionHandle> callback)
        {
            if (callback == null)
            {
                return this;
            }
            if (_run.IsDone)
            {
                callback(this);
                return this;
            }
            _run.AddCallback(callback);
            return this;
        }

        public event Action<AetherViewTransitionHandle> Finished
        {
            add { Then(value); }
            remove { _run.RemoveCallback(value); }
        }
    }

    /// <summary>
    /// Opt-in page/view switch orchestrator for UI Toolkit, aligned with the Web view transition
    /// semantics: exit the current view (and wait), call render with a cancellation context and
    /// cached keep-alive keys, then enter the new view. Only container's direct view children are
    /// managed; a persistent layout shell (Topbar/Bottombar/Sidebar) outside the container and all
    /// existing component animations are untouched. The latest Go wins: a new Go cancels the
    /// active motion and stale render, restores or discards nodes consistently and never mounts
    /// stale content. Only the outgoing/incoming view element itself is animated through
    /// AetherMotion (fade/rise/scale/collapse); options override variant, duration, easing, delay,
    /// rise and scale. Reduced motion (theme or options) completes synchronously with stable
    /// styles, focus and scroll state. Render errors/null results leave an empty container and a
    /// marked failed handle; Destroy cancels work, clears cached keep-alive instances, restores
    /// container focusability and clears listeners/schedulers. Like AetherMotion it never adds a
    /// wrapper surface or shadow, and animations are driven by the UI Toolkit scheduler (or
    /// Advance(deltaMs) for host clocks/tests).
    /// </summary>
    public static class AetherViewTransition
    {
        public const string DefaultAccessibleRole = "region";

        public static AetherViewTransitionController Mount(
            VisualElement container,
            AetherViewTransitionOptions options = null)
        {
            if (container == null)
            {
                throw new ArgumentNullException("container");
            }
            return new AetherViewTransitionController(container, options);
        }

        public static AetherKeepAliveSlot CreateKeepAliveSlot(string key)
        {
            return new AetherKeepAliveSlot(key);
        }

        public static string KeepAliveKeyOf(VisualElement element)
        {
            return EffectiveKeepAliveKey(element);
        }

        internal static string EffectiveKeepAliveKey(VisualElement element)
        {
            if (element == null)
            {
                return null;
            }
            AetherKeepAliveSlot slot = element as AetherKeepAliveSlot;
            if (slot != null)
            {
                return string.IsNullOrEmpty(slot.KeepAliveKey) ? null : slot.KeepAliveKey;
            }
            AetherElement aether = element as AetherElement;
            if (aether != null && aether.KeepAlive)
            {
                if (!string.IsNullOrEmpty(aether.KeepAliveKey))
                {
                    return aether.KeepAliveKey;
                }
                if (!string.IsNullOrEmpty(aether.name))
                {
                    return aether.name;
                }
            }
            return null;
        }
    }

    internal sealed class KeepAliveEntry
    {
        public string Key;
        public VisualElement Element;
        public VisualElement OriginalParent;
        public int OriginalIndex;
        public KeepAliveStyleSnapshot Snapshot;
        public VisualElement FocusedElement;
    }

    internal struct KeepAliveStyleSnapshot
    {
        public StyleFloat Opacity;
        public StyleTranslate Translate;
        public StyleScale Scale;
        public StyleRotate Rotate;
        public StyleLength Height;
        public StyleEnum<Overflow> Overflow;
        public StyleEnum<DisplayStyle> Display;
        public StyleEnum<Visibility> Visibility;
        public bool Visible;
    }

    public sealed class AetherViewTransitionController
    {
        private readonly AetherViewTransitionOptions _options;
        private readonly Dictionary<string, KeepAliveEntry> _keepAlive = new Dictionary<string, KeepAliveEntry>();
        private readonly List<AetherMotionHandle> _replayMotions = new List<AetherMotionHandle>();
        private int _replayVersion;
        private readonly SynchronizationContext _syncContext;
        private ViewTransitionRun _active;
        private VisualElement _current;
        private string _currentKey;
        private AetherViewTransitionHandle _lastHandle;
        private bool _destroyed;
        private bool _containerFocusModified;
        private bool _originalContainerFocusable;
        private int _originalContainerTabIndex;

        internal AetherViewTransitionController(VisualElement container, AetherViewTransitionOptions options)
        {
            Container = container;
            _options = options ?? new AetherViewTransitionOptions();
            _syncContext = SynchronizationContext.Current;
            AccessibleRole = string.IsNullOrEmpty(_options.AccessibleRole)
                ? AetherViewTransition.DefaultAccessibleRole
                : _options.AccessibleRole;
            AccessibleName = string.Empty;
            AccessibleDescription = string.Empty;
        }

        public VisualElement Container { get; private set; }
        public AetherViewTransitionOptions Options { get { return _options; } }
        public VisualElement Current { get { return _current; } }
        public string CurrentKey { get { return _currentKey; } }
        public bool IsTransitioning { get { return _active != null && !_active.IsDone; } }
        public bool IsBusy { get { return IsTransitioning; } }
        public bool IsDestroyed { get { return _destroyed; } }
        public bool HasActiveTransition { get { return IsTransitioning; } }
        public AetherViewTransitionHandle ActiveHandle
        {
            get { return _active != null && !_active.IsDone ? _active.Handle : null; }
        }

        public AetherViewTransitionHandle LastHandle { get { return _lastHandle; } }

        public Task<bool> Completion
        {
            get
            {
                if (_active != null)
                {
                    return _active.Completion.Task;
                }
                if (_lastHandle != null)
                {
                    return _lastHandle.Completion;
                }
                return Task.FromResult(true);
            }
        }

        public AetherViewTransitionPhase Phase
        {
            get
            {
                if (_destroyed)
                {
                    return AetherViewTransitionPhase.Destroyed;
                }
                if (_active != null)
                {
                    return _active.Phase;
                }
                return AetherViewTransitionPhase.Idle;
            }
        }

        public string AccessibleRole { get; set; }
        public string AccessibleName { get; set; }
        public string AccessibleDescription { get; private set; }
        public VisualElement LastFocusTarget { get; private set; }
        public VisualElement LastScrollViewReset { get; private set; }
        public int KeepAliveCount { get { return _keepAlive.Count; } }
        public IReadOnlyList<string> KeepAliveKeys { get { return new List<string>(_keepAlive.Keys); } }

        public event Action<AetherViewTransitionEventArgs> TransitionStarted;
        public event Action<AetherViewTransitionEventArgs> ViewExited;
        public event Action<AetherViewTransitionEventArgs> ViewMounted;
        public event Action<AetherViewTransitionEventArgs> TransitionCompleted;
        public event Action<AetherViewTransitionEventArgs> TransitionCancelled;
        public event Action<AetherViewTransitionEventArgs> TransitionFailed;
        public event Action<VisualElement> CurrentChanged;
        public event Action<VisualElement> FocusMoved;

        public AetherViewTransitionHandle Go(string key, AetherViewRender render)
        {
            if (render == null)
            {
                throw new ArgumentNullException("render");
            }
            return Start(key, render, null, null);
        }

        public AetherViewTransitionHandle Go(string key, AetherAsyncViewRender render)
        {
            if (render == null)
            {
                throw new ArgumentNullException("render");
            }
            return Start(key, null, render, null);
        }

        public AetherViewTransitionHandle Go(string key, Func<VisualElement> render)
        {
            if (render == null)
            {
                throw new ArgumentNullException("render");
            }
            return Start(key, null, null, render);
        }

        public bool Cancel()
        {
            if (_destroyed || _active == null || _active.IsDone)
            {
                return false;
            }
            CancelRun(_active, AetherViewTransitionCancelReason.Cancelled);
            return true;
        }

        public bool CompleteImmediately()
        {
            if (_destroyed)
            {
                return false;
            }
            int guard = 0;
            while (_active != null && !_active.IsDone && guard++ < 8)
            {
                ViewTransitionRun run = _active;
                if (run.Phase == AetherViewTransitionPhase.Exiting
                    && run.ExitMotion != null
                    && !run.ExitMotion.IsDone)
                {
                    run.ExitMotion.CompleteImmediately();
                    continue;
                }
                if (run.Phase == AetherViewTransitionPhase.Entering
                    && run.EnterMotion != null
                    && !run.EnterMotion.IsDone)
                {
                    run.EnterMotion.CompleteImmediately();
                    continue;
                }
                break;
            }
            CompleteReplayMotions();
            return _active == null || _active.IsDone;
        }

        public bool Advance(float deltaMs)
        {
            if (_destroyed)
            {
                return true;
            }
            int replayVersionBefore = _replayVersion;
            ViewTransitionRun run = _active;
            if (run != null && !run.IsDone)
            {
                if (run.Phase == AetherViewTransitionPhase.Exiting
                    && run.ExitMotion != null
                    && run.ExitMotion.IsRunning)
                {
                    run.ExitMotion.Advance(deltaMs);
                }
                else if (run.Phase == AetherViewTransitionPhase.Entering
                    && run.EnterMotion != null
                    && run.EnterMotion.IsRunning)
                {
                    run.EnterMotion.Advance(deltaMs);
                }
            }
            if (_replayVersion == replayVersionBefore)
            {
                AdvanceReplayMotions(deltaMs);
            }
            return _active == null || _active.IsDone;
        }

        public bool HasKeepAlive(string key)
        {
            return !string.IsNullOrEmpty(key) && _keepAlive.ContainsKey(key);
        }

        public bool TryGetKeepAlive(string key, out VisualElement element)
        {
            KeepAliveEntry entry;
            if (!string.IsNullOrEmpty(key) && _keepAlive.TryGetValue(key, out entry))
            {
                element = entry.Element;
                return true;
            }
            element = null;
            return false;
        }

        public bool ReleaseKeepAlive(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }
            KeepAliveEntry entry;
            if (!_keepAlive.TryGetValue(key, out entry))
            {
                return false;
            }
            _keepAlive.Remove(key);
            if (entry.Element != null)
            {
                entry.Element.RemoveFromHierarchy();
            }
            entry.FocusedElement = null;
            return true;
        }

        public void ClearKeepAlive()
        {
            foreach (KeyValuePair<string, KeepAliveEntry> pair in _keepAlive)
            {
                if (pair.Value.Element != null)
                {
                    pair.Value.Element.RemoveFromHierarchy();
                }
                pair.Value.FocusedElement = null;
            }
            _keepAlive.Clear();
        }

        public void Destroy()
        {
            if (_destroyed)
            {
                return;
            }
            // A cancellation callback may synchronously try to start another transition.
            _destroyed = true;
            if (_active != null && !_active.IsDone)
            {
                CancelRun(_active, AetherViewTransitionCancelReason.Destroyed);
            }
            CancelReplayMotions();
            ClearKeepAlive();
            VisualElement view = _current;
            if (view != null)
            {
                view.RemoveFromHierarchy();
                SetCurrent(null, null);
            }
            RestoreContainerFocusState();
            _active = null;
            AccessibleDescription = string.Empty;
            TransitionStarted = null;
            ViewExited = null;
            ViewMounted = null;
            TransitionCompleted = null;
            TransitionCancelled = null;
            TransitionFailed = null;
            CurrentChanged = null;
            FocusMoved = null;
        }

        internal bool CancelHandle(AetherViewTransitionHandle handle)
        {
            if (_destroyed || handle == null || handle.Run == null)
            {
                return false;
            }
            ViewTransitionRun run = handle.Run;
            if (_active != run || run.IsDone)
            {
                return false;
            }
            CancelRun(run, AetherViewTransitionCancelReason.Cancelled);
            return true;
        }

        internal bool CompleteImmediatelyFor(AetherViewTransitionHandle handle)
        {
            if (_destroyed || handle == null || handle.Run == null)
            {
                return false;
            }
            if (_active != handle.Run)
            {
                return handle.Run.IsDone;
            }
            return CompleteImmediately();
        }

        internal bool AdvanceFor(AetherViewTransitionHandle handle, float deltaMs)
        {
            if (_destroyed || handle == null || handle.Run == null)
            {
                return handle != null && handle.Run != null ? handle.Run.IsDone : true;
            }
            if (_active == handle.Run)
            {
                return Advance(deltaMs);
            }
            AdvanceReplayMotions(deltaMs);
            return handle.Run.IsDone;
        }

        private AetherViewTransitionHandle Start(
            string key,
            AetherViewRender syncRender,
            AetherAsyncViewRender asyncRender,
            Func<VisualElement> simpleRender)
        {
            if (_destroyed)
            {
                throw new ObjectDisposedException("AetherViewTransitionController");
            }
            string normalizedKey = key ?? string.Empty;
            if (_active != null && !_active.IsDone)
            {
                CancelRun(_active, AetherViewTransitionCancelReason.Replaced);
            }
            if (_destroyed)
            {
                throw new ObjectDisposedException("AetherViewTransitionController");
            }
            CancelReplayMotions();

            VisualElement oldView = _current;
            if (oldView != null && oldView.parent != Container)
            {
                SetCurrent(null, null);
                oldView = null;
            }

            ViewTransitionRun run = new ViewTransitionRun();
            run.Controller = this;
            run.Key = normalizedKey;
            run.PreviousKey = _currentKey;
            run.SyncRender = syncRender;
            run.AsyncRender = asyncRender;
            run.SimpleRender = simpleRender;
            run.WasReducedMotion = _options.IsReducedMotion;
            run.Handle = new AetherViewTransitionHandle(this, run);
            run.OldView = oldView;
            run.Phase = oldView != null
                ? AetherViewTransitionPhase.Exiting
                : AetherViewTransitionPhase.Rendering;
            _active = run;
            _lastHandle = run.Handle;

            if (oldView != null && _options.KeepAliveEnabled)
            {
                CollectKeepAliveFromView(oldView, run);
            }
            AccessibleDescription = "Transitioning to " + normalizedKey;
            Fire(TransitionStarted, MakeEvent(run));
            if (!IsActive(run))
            {
                return run.Handle;
            }
            if (oldView == null)
            {
                BeginRender(run);
            }
            else
            {
                BeginExit(run);
            }
            return run.Handle;
        }

        private void BeginExit(ViewTransitionRun run)
        {
            if (!IsActive(run))
            {
                return;
            }
            run.Phase = AetherViewTransitionPhase.Exiting;
            AetherMotionHandle motion = AetherMotion.Exit(
                run.OldView,
                _options.ExitVariant,
                _options.BuildMotionOptions(false));
            run.ExitMotion = motion;
            motion.Then(h => OnExitMotionDone(run, h));
        }

        private void OnExitMotionDone(ViewTransitionRun run, AetherMotionHandle motion)
        {
            if (!IsActive(run) || run.Phase != AetherViewTransitionPhase.Exiting)
            {
                return;
            }
            if (motion != null && motion.IsCancelled)
            {
                CancelRun(run, AetherViewTransitionCancelReason.Cancelled);
                return;
            }
            VisualElement oldView = run.OldView;
            run.Phase = AetherViewTransitionPhase.Rendering;
            if (oldView != null)
            {
                oldView.RemoveFromHierarchy();
                if (ReferenceEquals(_current, oldView))
                {
                    SetCurrent(null, null);
                }
            }
            Fire(ViewExited, MakeEvent(run, oldView));
            run.OldView = null;
            if (!IsActive(run))
            {
                return;
            }
            BeginRender(run);
        }

        private void BeginRender(ViewTransitionRun run)
        {
            if (!IsActive(run))
            {
                return;
            }
            run.Phase = AetherViewTransitionPhase.Rendering;
            AetherViewRenderContext context = CreateRenderContext(run);
            if (run.SimpleRender != null)
            {
                VisualElement view;
                try
                {
                    view = run.SimpleRender();
                }
                catch (Exception ex)
                {
                    FailRun(run, ex);
                    return;
                }
                HandleRenderResult(run, view);
                return;
            }
            if (run.SyncRender != null)
            {
                VisualElement view;
                try
                {
                    view = run.SyncRender(context);
                }
                catch (Exception ex)
                {
                    FailRun(run, ex);
                    return;
                }
                HandleRenderResult(run, view);
                return;
            }
            if (run.AsyncRender != null)
            {
                Task<VisualElement> task;
                try
                {
                    task = run.AsyncRender(context);
                }
                catch (Exception ex)
                {
                    FailRun(run, ex);
                    return;
                }
                if (task == null)
                {
                    FailRun(run, new InvalidOperationException("AetherViewTransition async render callback returned a null task."));
                    return;
                }
                run.RenderTask = task;
                if (task.IsCompleted)
                {
                    OnRenderTaskCompleted(run, task);
                }
                else
                {
                    task.ContinueWith(
                        t => OnRenderTaskCompleted(run, t),
                        CancellationToken.None,
                        TaskContinuationOptions.ExecuteSynchronously,
                        TaskScheduler.Default);
                }
                return;
            }
            FailRun(run, new InvalidOperationException("AetherViewTransition render callback is missing."));
        }

        private AetherViewRenderContext CreateRenderContext(ViewTransitionRun run)
        {
            Dictionary<string, VisualElement> keys = new Dictionary<string, VisualElement>();
            if (_options.KeepAliveEnabled)
            {
                foreach (KeyValuePair<string, KeepAliveEntry> pair in _keepAlive)
                {
                    if (pair.Value != null && pair.Value.Element != null)
                    {
                        keys[pair.Key] = pair.Value.Element;
                    }
                }
            }
            return new AetherViewRenderContext(
                this,
                run.Key,
                run.PreviousKey,
                run.Cts.Token,
                keys);
        }

        private void OnRenderTaskCompleted(ViewTransitionRun run, Task<VisualElement> task)
        {
            Action action = () =>
            {
                if (!IsActive(run))
                {
                    if (task.Status == TaskStatus.RanToCompletion)
                    {
                        DiscardStaleView(task.Result);
                    }
                    return;
                }
                if (task.IsCanceled)
                {
                    CancelRun(run, AetherViewTransitionCancelReason.Cancelled);
                    return;
                }
                if (task.IsFaulted)
                {
                    AggregateException aggregate = task.Exception;
                    FailRun(run, aggregate != null ? aggregate.GetBaseException() : new InvalidOperationException("AetherViewTransition async render faulted."));
                    return;
                }
                VisualElement view;
                try
                {
                    view = task.Result;
                }
                catch (Exception ex)
                {
                    FailRun(run, ex);
                    return;
                }
                HandleRenderResult(run, view);
            };
            Post(action);
        }

        private void Post(Action action)
        {
            SynchronizationContext current = SynchronizationContext.Current;
            if (_syncContext != null && !ReferenceEquals(current, _syncContext))
            {
                _syncContext.Post(_ => action(), null);
                return;
            }
            action();
        }

        private void DiscardStaleView(VisualElement view)
        {
            if (view == null)
            {
                return;
            }
            if (view.parent == Container && !ReferenceEquals(view, _current))
            {
                Container.Remove(view);
            }
        }

        private void HandleRenderResult(ViewTransitionRun run, VisualElement view)
        {
            if (!IsActive(run))
            {
                DiscardStaleView(view);
                return;
            }
            if (view == null)
            {
                FailRun(run, new InvalidOperationException("AetherViewTransition render callback returned null."));
                return;
            }
            if (view.parent != null && view.parent != Container)
            {
                view.RemoveFromHierarchy();
            }
            List<KeepAliveEntry> restored = new List<KeepAliveEntry>();
            if (_options.KeepAliveEnabled)
            {
                ResolveKeepAliveSlots(run, view, restored);
            }
            run.Restored = restored;
            if (view.parent != Container)
            {
                Container.Add(view);
            }
            run.NewView = view;
            run.Phase = AetherViewTransitionPhase.Entering;
            SetCurrent(view, run.Key);
            if (!IsActive(run))
            {
                return;
            }
            ApplyExperience(run, view, restored);
            if (!IsActive(run))
            {
                return;
            }
            Fire(ViewMounted, MakeEvent(run));
            if (!IsActive(run))
            {
                return;
            }
            StartEnter(run, view, restored);
        }

        private void StartEnter(ViewTransitionRun run, VisualElement view, List<KeepAliveEntry> restored)
        {
            run.Phase = AetherViewTransitionPhase.Entering;
            AetherMotionHandle motion = AetherMotion.Enter(
                view,
                _options.EnterVariant,
                _options.BuildMotionOptions(true));
            run.EnterMotion = motion;
            if (_options.ReplayKeepAliveAnimation && restored != null && restored.Count > 0)
            {
                StartReplayMotions(restored);
            }
            motion.Then(h => OnEnterMotionDone(run, h));
        }

        private void OnEnterMotionDone(ViewTransitionRun run, AetherMotionHandle motion)
        {
            if (!IsActive(run) || run.Phase != AetherViewTransitionPhase.Entering)
            {
                return;
            }
            if (motion != null && motion.IsCancelled)
            {
                CancelRun(run, AetherViewTransitionCancelReason.Cancelled);
                return;
            }
            CompleteRun(run);
        }

        private void CompleteRun(ViewTransitionRun run)
        {
            if (!IsActive(run))
            {
                return;
            }
            run.Phase = AetherViewTransitionPhase.Completed;
            run.Result = true;
            run.Done = true;
            if (_active == run)
            {
                _active = null;
            }
            AccessibleDescription = IdleDescription();
            MarkDone(run);
            Fire(TransitionCompleted, MakeEvent(run));
        }

        private void CancelRun(ViewTransitionRun run, AetherViewTransitionCancelReason reason)
        {
            if (run == null || run.IsDone)
            {
                return;
            }
            AetherViewTransitionPhase phaseBefore = run.Phase;
            run.CancelReason = reason;
            run.Phase = AetherViewTransitionPhase.Cancelled;
            run.Done = true;
            run.Result = false;
            try
            {
                run.Cts.Cancel();
            }
            catch (ObjectDisposedException)
            {
            }
            if (phaseBefore == AetherViewTransitionPhase.Exiting
                && run.ExitMotion != null
                && !run.ExitMotion.IsDone)
            {
                run.ExitMotion.Cancel();
            }
            if (phaseBefore == AetherViewTransitionPhase.Entering
                && run.EnterMotion != null
                && !run.EnterMotion.IsDone)
            {
                run.EnterMotion.Cancel();
            }
            CancelReplayMotions();
            if (phaseBefore == AetherViewTransitionPhase.Exiting)
            {
                RestoreCollectedKeepAlive(run);
            }
            if (_active == run)
            {
                _active = null;
            }
            AccessibleDescription = IdleDescription();
            MarkDone(run);
            Fire(TransitionCancelled, MakeEvent(run));
        }

        private void FailRun(ViewTransitionRun run, Exception error)
        {
            if (run == null || run.IsDone)
            {
                return;
            }
            run.Error = error;
            run.Phase = AetherViewTransitionPhase.Failed;
            run.Done = true;
            run.Result = false;
            try
            {
                run.Cts.Cancel();
            }
            catch (ObjectDisposedException)
            {
            }
            if (run.EnterMotion != null && !run.EnterMotion.IsDone)
            {
                run.EnterMotion.Cancel();
            }
            CancelReplayMotions();
            RecacheRestoredKeepAlive(run);
            if (run.NewView != null)
            {
                VisualElement failedView = run.NewView;
                failedView.RemoveFromHierarchy();
                if (ReferenceEquals(_current, failedView))
                {
                    SetCurrent(null, null);
                }
            }
            if (_active == run)
            {
                _active = null;
            }
            AccessibleDescription = IdleDescription();
            MarkDone(run);
            Fire(TransitionFailed, MakeEvent(run));
        }

        private string IdleDescription()
        {
            return _current != null ? "View " + (_currentKey ?? string.Empty) : string.Empty;
        }

        private void SetCurrent(VisualElement view, string key)
        {
            if (ReferenceEquals(_current, view) && string.Equals(_currentKey, key, StringComparison.Ordinal))
            {
                _current = view;
                _currentKey = key;
                return;
            }
            _current = view;
            _currentKey = key;
            Fire(CurrentChanged, view);
        }

        private bool IsActive(ViewTransitionRun run)
        {
            return !_destroyed && ReferenceEquals(_active, run) && !run.IsDone;
        }

        private void MarkDone(ViewTransitionRun run)
        {
            run.Completion.TrySetResult(run.Result);
            run.InvokeCallbacks();
        }

        private AetherViewTransitionEventArgs MakeEvent(ViewTransitionRun run, VisualElement previousView = null)
        {
            return new AetherViewTransitionEventArgs
            {
                Controller = this,
                Handle = run.Handle,
                Key = run.Key,
                PreviousKey = run.PreviousKey,
                View = run.NewView,
                PreviousView = previousView ?? run.OldView,
                Phase = run.Phase,
                Error = run.Error,
                CancelReason = run.CancelReason,
            };
        }

        private void Fire(Action<AetherViewTransitionEventArgs> handler, AetherViewTransitionEventArgs args)
        {
            if (handler == null)
            {
                return;
            }
            try
            {
                handler(args);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }

        private void Fire(Action<VisualElement> handler, VisualElement view)
        {
            if (handler == null)
            {
                return;
            }
            try
            {
                handler(view);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }

        // ---- Keep-alive ----

        private void CollectKeepAliveFromView(VisualElement view, ViewTransitionRun run)
        {
            List<VisualElement> candidates = new List<VisualElement>();
            CollectMarkedChildren(view, candidates);
            for (int i = 0; i < candidates.Count; i++)
            {
                VisualElement element = candidates[i];
                if (element == null || element.parent == null || element is AetherKeepAliveSlot)
                {
                    continue;
                }
                string key = AetherViewTransition.EffectiveKeepAliveKey(element);
                if (string.IsNullOrEmpty(key))
                {
                    continue;
                }
                KeepAliveEntry existing;
                if (_keepAlive.TryGetValue(key, out existing) && existing.Element != null)
                {
                    existing.Element.RemoveFromHierarchy();
                }
                KeepAliveEntry entry = new KeepAliveEntry();
                entry.Key = key;
                entry.Element = element;
                entry.OriginalParent = element.parent;
                entry.OriginalIndex = element.parent.IndexOf(element);
                entry.Snapshot = CaptureKeepAliveStyle(element);
                VisualElement focused = GetFocusedElement();
                if (focused != null && IsSelfOrDescendant(element, focused))
                {
                    entry.FocusedElement = focused;
                    if (Container.panel != null)
                    {
                        EnsureContainerFocusable();
                        Container.Focus();
                        LastFocusTarget = Container;
                    }
                }
                element.RemoveFromHierarchy();
                _keepAlive[key] = entry;
                run.Collected.Add(entry);
            }
        }

        private void CollectMarkedChildren(VisualElement parent, List<VisualElement> output)
        {
            if (parent == null)
            {
                return;
            }
            int count = parent.childCount;
            for (int i = 0; i < count; i++)
            {
                VisualElement child = parent[i];
                if (child == null)
                {
                    continue;
                }
                string key = AetherViewTransition.EffectiveKeepAliveKey(child);
                if (!string.IsNullOrEmpty(key))
                {
                    output.Add(child);
                    continue;
                }
                CollectMarkedChildren(child, output);
            }
        }

        private void ResolveKeepAliveSlots(ViewTransitionRun run, VisualElement view, List<KeepAliveEntry> restored)
        {
            List<VisualElement> candidates = new List<VisualElement>();
            CollectMarkedChildren(view, candidates);
            for (int i = 0; i < candidates.Count; i++)
            {
                VisualElement placeholder = candidates[i];
                string key = AetherViewTransition.EffectiveKeepAliveKey(placeholder);
                if (string.IsNullOrEmpty(key))
                {
                    continue;
                }
                KeepAliveEntry entry;
                if (!_keepAlive.TryGetValue(key, out entry) || entry.Element == null)
                {
                    continue;
                }
                if (entry.Element is AetherKeepAliveSlot)
                {
                    _keepAlive.Remove(key);
                    continue;
                }
                _keepAlive.Remove(key);
                RestoreKeepAliveStyle(entry.Element, entry.Snapshot);
                if (!ReferenceEquals(entry.Element, placeholder))
                {
                    VisualElement parent = placeholder.parent;
                    if (parent != null)
                    {
                        int index = parent.IndexOf(placeholder);
                        if (entry.Element.parent != null)
                        {
                            entry.Element.RemoveFromHierarchy();
                        }
                        parent.Insert(index, entry.Element);
                        placeholder.RemoveFromHierarchy();
                    }
                }
                if (entry.FocusedElement != null && !IsSelfOrDescendant(entry.Element, entry.FocusedElement))
                {
                    entry.FocusedElement = null;
                }
                restored.Add(entry);
            }
        }

        private void RestoreCollectedKeepAlive(ViewTransitionRun run)
        {
            if (run.Collected.Count == 0)
            {
                return;
            }
            List<KeepAliveEntry> toRestore = new List<KeepAliveEntry>();
            for (int i = 0; i < run.Collected.Count; i++)
            {
                KeepAliveEntry entry = run.Collected[i];
                if (entry == null || entry.Element == null)
                {
                    continue;
                }
                KeepAliveEntry cached;
                if (_keepAlive.TryGetValue(entry.Key, out cached) && ReferenceEquals(cached, entry))
                {
                    _keepAlive.Remove(entry.Key);
                    toRestore.Add(entry);
                }
            }
            // Each index was measured after earlier siblings had been detached.
            // Undo those removals in reverse to restore the original sibling order.
            for (int i = toRestore.Count - 1; i >= 0; i--)
            {
                KeepAliveEntry entry = toRestore[i];
                RestoreKeepAliveStyle(entry.Element, entry.Snapshot);
                if (entry.Element.parent != null)
                {
                    entry.Element.RemoveFromHierarchy();
                }
                if (entry.OriginalParent != null)
                {
                    int index = Mathf.Clamp(entry.OriginalIndex, 0, entry.OriginalParent.childCount);
                    entry.OriginalParent.Insert(index, entry.Element);
                }
                if (entry.FocusedElement != null
                    && IsSelfOrDescendant(entry.Element, entry.FocusedElement)
                    && entry.FocusedElement.panel != null)
                {
                    entry.FocusedElement.Focus();
                    LastFocusTarget = entry.FocusedElement;
                }
            }
            run.Collected.Clear();
        }

        private void RecacheRestoredKeepAlive(ViewTransitionRun run)
        {
            if (run.Restored == null || run.Restored.Count == 0)
            {
                return;
            }
            for (int i = 0; i < run.Restored.Count; i++)
            {
                KeepAliveEntry entry = run.Restored[i];
                if (entry == null || entry.Element == null)
                {
                    continue;
                }
                if (entry.Element.parent != null)
                {
                    entry.Element.RemoveFromHierarchy();
                }
                if (!_keepAlive.ContainsKey(entry.Key))
                {
                    _keepAlive[entry.Key] = entry;
                }
            }
            run.Restored.Clear();
        }

        private void RestoreContainerFocusState()
        {
            if (!_containerFocusModified)
            {
                return;
            }
            _containerFocusModified = false;
            if (Container != null)
            {
                Container.focusable = _originalContainerFocusable;
                Container.tabIndex = _originalContainerTabIndex;
            }
        }

        private VisualElement EnsureContainerFocusable()
        {
            if (Container == null)
            {
                return null;
            }
            if (!Container.focusable)
            {
                if (!_containerFocusModified)
                {
                    _containerFocusModified = true;
                    _originalContainerFocusable = Container.focusable;
                    _originalContainerTabIndex = Container.tabIndex;
                }
                Container.focusable = true;
                Container.tabIndex = -1;
            }
            return Container;
        }

        private static KeepAliveStyleSnapshot CaptureKeepAliveStyle(VisualElement element)
        {
            KeepAliveStyleSnapshot snapshot = new KeepAliveStyleSnapshot();
            snapshot.Opacity = element.style.opacity;
            snapshot.Translate = element.style.translate;
            snapshot.Scale = element.style.scale;
            snapshot.Rotate = element.style.rotate;
            snapshot.Height = element.style.height;
            snapshot.Overflow = element.style.overflow;
            snapshot.Display = element.style.display;
            snapshot.Visibility = element.style.visibility;
            snapshot.Visible = element.visible;
            return snapshot;
        }

        private static void RestoreKeepAliveStyle(VisualElement element, KeepAliveStyleSnapshot snapshot)
        {
            if (element == null)
            {
                return;
            }
            element.style.opacity = snapshot.Opacity;
            element.style.translate = snapshot.Translate;
            element.style.scale = snapshot.Scale;
            element.style.rotate = snapshot.Rotate;
            element.style.height = snapshot.Height;
            element.style.overflow = snapshot.Overflow;
            element.style.display = snapshot.Display;
            element.style.visibility = snapshot.Visibility;
            element.visible = snapshot.Visible;
        }

        // ---- Experience: scroll, focus, accessibility ----

        private void ApplyExperience(ViewTransitionRun run, VisualElement view, List<KeepAliveEntry> restored)
        {
            LastFocusTarget = null;
            LastScrollViewReset = null;
            if (_options.ResetScrollToTop)
            {
                ScrollView scrollView = FindScrollView(view);
                if (scrollView != null)
                {
                    scrollView.scrollOffset = Vector2.zero;
                    LastScrollViewReset = scrollView;
                }
            }
            try
            {
                ApplyFocus(view, restored);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }

        private static ScrollView FindScrollView(VisualElement root)
        {
            if (root == null)
            {
                return null;
            }
            ScrollView self = root as ScrollView;
            if (self != null)
            {
                return self;
            }
            int count = root.childCount;
            for (int i = 0; i < count; i++)
            {
                ScrollView found = FindScrollView(root[i]);
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }

        private void ApplyFocus(VisualElement view, List<KeepAliveEntry> restored)
        {
            VisualElement pendingKeepAliveFocus = null;
            if (_options.RestoreKeepAliveFocus && restored != null)
            {
                for (int i = 0; i < restored.Count; i++)
                {
                    KeepAliveEntry entry = restored[i];
                    if (entry != null
                        && entry.FocusedElement != null
                        && IsSelfOrDescendant(entry.Element, entry.FocusedElement))
                    {
                        pendingKeepAliveFocus = entry.FocusedElement;
                        break;
                    }
                }
            }

            VisualElement target = null;
            if (_options.FocusMode == AetherViewTransitionFocusMode.Custom)
            {
                if (_options.FocusResolver != null)
                {
                    target = _options.FocusResolver(view);
                }
                if (target == null)
                {
                    target = pendingKeepAliveFocus;
                }
                if (target == null && _options.FocusFallbackToContainer)
                {
                    target = EnsureContainerFocusable();
                }
            }
            else if (_options.FocusMode == AetherViewTransitionFocusMode.Container)
            {
                target = EnsureContainerFocusable();
                if (target == null)
                {
                    target = pendingKeepAliveFocus;
                }
            }
            else if (_options.FocusMode == AetherViewTransitionFocusMode.FirstFocusable)
            {
                target = pendingKeepAliveFocus;
                if (target == null)
                {
                    target = FindFirstFocusable(view);
                }
                if (target == null && _options.FocusFallbackToContainer)
                {
                    target = EnsureContainerFocusable();
                }
            }
            else
            {
                target = pendingKeepAliveFocus;
            }

            if (target != null)
            {
                LastFocusTarget = target;
                if (target.panel != null)
                {
                    target.Focus();
                }
                Fire(FocusMoved, target);
            }
        }

        private static VisualElement FindFirstFocusable(VisualElement root)
        {
            if (root == null)
            {
                return null;
            }
            if (IsFocusableCandidate(root))
            {
                return root;
            }
            int count = root.childCount;
            for (int i = 0; i < count; i++)
            {
                VisualElement found = FindFirstFocusable(root[i]);
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }

        private static bool IsFocusableCandidate(VisualElement element)
        {
            if (element == null || !element.focusable || !element.enabledSelf || !element.visible)
            {
                return false;
            }
            if (element.style.display.value == DisplayStyle.None)
            {
                return false;
            }
            if (element.panel != null && element.resolvedStyle.display == DisplayStyle.None)
            {
                return false;
            }
            if (element.tabIndex < 0)
            {
                return false;
            }
            return true;
        }

        private VisualElement GetFocusedElement()
        {
            return GetFocusedElement(_current);
        }

        private static VisualElement GetFocusedElement(VisualElement reference)
        {
            if (reference == null || reference.panel == null)
            {
                return null;
            }
            if (reference.panel.focusController == null)
            {
                return null;
            }
            return reference.panel.focusController.focusedElement as VisualElement;
        }

        private static bool IsSelfOrDescendant(VisualElement ancestor, VisualElement candidate)
        {
            if (ancestor == null || candidate == null)
            {
                return false;
            }
            VisualElement current = candidate;
            while (current != null)
            {
                if (ReferenceEquals(current, ancestor))
                {
                    return true;
                }
                current = current.parent;
            }
            return false;
        }

        // ---- Keep-alive replay motions ----

        private void StartReplayMotions(List<KeepAliveEntry> entries)
        {
            AetherMotionOptions options = _options.BuildMotionOptions(true);
            for (int i = 0; i < entries.Count; i++)
            {
                KeepAliveEntry entry = entries[i];
                if (entry == null || entry.Element == null || entry.Element.parent == null)
                {
                    continue;
                }
                AetherMotionHandle handle = AetherMotion.Enter(entry.Element, _options.EnterVariant, options);
                if (handle != null && !handle.IsDone)
                {
                    _replayMotions.Add(handle);
                }
            }
            _replayVersion++;
        }

        private void AdvanceReplayMotions(float deltaMs)
        {
            for (int i = _replayMotions.Count - 1; i >= 0; i--)
            {
                AetherMotionHandle handle = _replayMotions[i];
                if (handle == null || handle.IsDone)
                {
                    _replayMotions.RemoveAt(i);
                    continue;
                }
                handle.Advance(deltaMs);
                if (handle.IsDone)
                {
                    _replayMotions.RemoveAt(i);
                }
            }
        }

        private void CompleteReplayMotions()
        {
            for (int i = 0; i < _replayMotions.Count; i++)
            {
                AetherMotionHandle handle = _replayMotions[i];
                if (handle != null && !handle.IsDone)
                {
                    handle.CompleteImmediately();
                }
            }
            _replayMotions.Clear();
        }

        private void CancelReplayMotions()
        {
            for (int i = 0; i < _replayMotions.Count; i++)
            {
                AetherMotionHandle handle = _replayMotions[i];
                if (handle != null && !handle.IsDone)
                {
                    handle.Cancel();
                }
            }
            _replayMotions.Clear();
        }
    }

    internal sealed class ViewTransitionRun
    {
        public AetherViewTransitionController Controller;
        public AetherViewTransitionHandle Handle;
        public string Key;
        public string PreviousKey;
        public AetherViewRender SyncRender;
        public AetherAsyncViewRender AsyncRender;
        public Func<VisualElement> SimpleRender;
        public readonly CancellationTokenSource Cts = new CancellationTokenSource();
        public readonly TaskCompletionSource<bool> Completion = new TaskCompletionSource<bool>();
        private readonly List<Action<AetherViewTransitionHandle>> _callbacks = new List<Action<AetherViewTransitionHandle>>();
        public AetherViewTransitionPhase Phase;
        public AetherMotionHandle ExitMotion;
        public AetherMotionHandle EnterMotion;
        public Task<VisualElement> RenderTask;
        public VisualElement OldView;
        public VisualElement NewView;
        public Exception Error;
        public AetherViewTransitionCancelReason CancelReason;
        public bool WasReducedMotion;
        public bool Done;
        public bool Result;
        public List<KeepAliveEntry> Collected = new List<KeepAliveEntry>();
        public List<KeepAliveEntry> Restored = new List<KeepAliveEntry>();

        public bool IsDone
        {
            get
            {
                return Done
                    || Phase == AetherViewTransitionPhase.Completed
                    || Phase == AetherViewTransitionPhase.Cancelled
                    || Phase == AetherViewTransitionPhase.Failed
                    || Phase == AetherViewTransitionPhase.Destroyed;
            }
        }

        public void AddCallback(Action<AetherViewTransitionHandle> callback)
        {
            if (callback == null)
            {
                return;
            }
            if (IsDone)
            {
                callback(Handle);
                return;
            }
            _callbacks.Add(callback);
        }

        public void RemoveCallback(Action<AetherViewTransitionHandle> callback)
        {
            if (callback != null)
            {
                _callbacks.Remove(callback);
            }
        }

        public void InvokeCallbacks()
        {
            if (_callbacks.Count == 0)
            {
                return;
            }
            Action<AetherViewTransitionHandle>[] snapshot = _callbacks.ToArray();
            _callbacks.Clear();
            for (int i = 0; i < snapshot.Length; i++)
            {
                try
                {
                    snapshot[i](Handle);
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
            }
        }
    }
}
