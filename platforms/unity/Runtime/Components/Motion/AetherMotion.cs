// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>Dynamic enter/exit phase for AetherMotion.</summary>
    public enum AetherMotionKind
    {
        Enter = 0,
        Exit = 1,
        Remove = 2,
    }

    /// <summary>Dynamic motion variants matching Web .ae-enter-* / .ae-exit-* and Aether.motion.</summary>
    public enum AetherMotionVariant
    {
        Fade = 0,
        Rise = 1,
        Scale = 2,
        Collapse = 3,
    }

    /// <summary>
    /// Opt-in overrides for AetherMotion. All values are optional; unspecified timing and curves
    /// come from tokens.motion.dynamic through AetherEasing. Set Theme (or ReducedMotion) to use
    /// AetherTheme.ReducedMotion; under reduced motion every call completes immediately without
    /// creating an animation.
    /// </summary>
    public sealed class AetherMotionOptions
    {
        public int? DurationMs { get; set; }
        public Func<float, float> Easing { get; set; }
        public int DelayMs { get; set; }
        public int StaggerIndex { get; set; }
        public int StaggerStepMs { get; set; }
        public float? Rise { get; set; }
        public float? Scale { get; set; }
        public AetherTheme Theme { get; set; }
        public bool ReducedMotion { get; set; }

        internal bool ManualClock { get; set; }
        internal bool SimulateAttached { get; set; }

        public AetherMotionOptions WithDuration(int durationMs)
        {
            DurationMs = durationMs;
            return this;
        }

        public AetherMotionOptions WithEasing(Func<float, float> easing)
        {
            Easing = easing;
            return this;
        }

        public AetherMotionOptions WithDelay(int delayMs)
        {
            DelayMs = delayMs;
            return this;
        }

        public AetherMotionOptions WithStagger(int index, int stepMs = AetherMotion.DefaultStaggerStepMs)
        {
            StaggerIndex = index;
            StaggerStepMs = stepMs;
            return this;
        }

        public AetherMotionOptions WithRise(float risePx)
        {
            Rise = risePx;
            return this;
        }

        public AetherMotionOptions WithScale(float scale)
        {
            Scale = scale;
            return this;
        }

        public AetherMotionOptions WithTheme(AetherTheme theme)
        {
            Theme = theme;
            return this;
        }

        public AetherMotionOptions WithReducedMotion(bool reducedMotion)
        {
            ReducedMotion = reducedMotion;
            return this;
        }

        /// <summary>Delay plus optional per-item stagger delay in milliseconds.</summary>
        public int EffectiveDelayMs
        {
            get
            {
                int delay = DelayMs > 0 ? DelayMs : 0;
                int index = StaggerIndex > 0 ? StaggerIndex : 0;
                int step = StaggerStepMs > 0 ? StaggerStepMs : 0;
                return delay + index * step;
            }
        }
    }

    /// <summary>
    /// Cancellable/awaitable handle returned by AetherMotion.Enter/Exit/Remove. Completion resolves
    /// once the animation finishes, is cancelled, or completes immediately (hidden/reduced duration 0).
    /// </summary>
    public sealed class AetherMotionHandle
    {
        private readonly AetherMotionRun _run;

        internal AetherMotionHandle(AetherMotionRun run)
        {
            _run = run;
        }

        public VisualElement Target { get { return _run.Target; } }
        public AetherMotionKind Kind { get { return _run.Kind; } }
        public AetherMotionVariant Variant { get { return _run.Variant; } }
        public int DurationMs { get { return _run.DurationMs; } }
        public int DelayMs { get { return _run.DelayMs; } }
        public bool IsReducedMotion { get { return _run.IsReducedMotion; } }
        public bool WasImmediate { get { return _run.WasImmediate; } }
        public bool WasNoOp { get { return _run.WasNoOp; } }
        public bool IsRunning { get { return _run.IsRunning; } }
        public bool IsCompleted { get { return _run.IsCompleted; } }
        public bool IsCancelled { get { return _run.IsCancelled; } }
        public bool IsDone { get { return _run.IsDone; } }
        public float Progress { get { return _run.Progress; } }
        public float ElapsedMs { get { return _run.ElapsedMs; } }
        public Task Completion { get { return _run.Completion; } }

        public void Cancel()
        {
            _run.Cancel();
        }

        /// <summary>Skip the remaining time and apply the normal final state.</summary>
        public void CompleteImmediately()
        {
            _run.CompleteImmediately();
        }

        /// <summary>Advance this animation by deltaMs. Useful for hosts/tests driving their own clock.</summary>
        public bool Advance(float deltaMs)
        {
            return _run.Advance(deltaMs);
        }

        public AetherMotionHandle Then(Action<AetherMotionHandle> callback)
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

        public event Action<AetherMotionHandle> Finished
        {
            add { Then(value); }
            remove { _run.RemoveCallback(value); }
        }
    }

    /// <summary>
    /// Pure opt-in dynamic enter/exit/remove motion helper for UI Toolkit elements, mirroring the
    /// Web .ae-enter-* / .ae-exit-* utility classes and Aether.motion.enter/exit/remove API.
    /// Variants: fade (opacity), rise (opacity + translate Y, default enter), scale (opacity + scale),
    /// collapse (height + overflow hidden). Defaults come from tokens.motion.dynamic via AetherEasing:
    /// enter 220ms + EnterEase, exit 140ms + ExitEase, rise 8px, scale 0.96. Under reduced motion
    /// (AetherTheme.ReducedMotion or options.ReducedMotion) or duration 0, calls complete immediately
    /// without creating an animation.
    /// Only the passed element itself is animated: opacity/translate/scale or height/overflow; child
    /// elements are never styled or walked. Enter restores the host's pre-existing inline styles on
    /// completion so host transitions/interactions continue to work; exit retains its terminal state
    /// for the host to remove or restore with a later Enter; remove restores styles and detaches.
    /// Repeated calls cancel the running handle (marking it cancelled) and continue/reverse from the
    /// element's current interpolated values. Detached, hidden, display:none or visible=false elements
    /// complete immediately. Stagger is opt-in via options.WithStagger(index, stepMs).
    ///
    /// Differences from Web: UI Toolkit has no Web Animations API or compositor-driven CSS keyframes,
    /// so frames are driven by the UI Toolkit scheduler at ~16ms (or handle.Advance for host clocks);
    /// there is no CSS class application and no stylesheet cascade, so reduced motion is supplied by
    /// AetherTheme.ReducedMotion rather than prefers-reduced-motion; collapse reads a pixel inline
    /// height or the attached resolved height and falls back to an immediate no-op when unknown;
    /// and exit on a detached element still applies the terminal inline state for deterministic
    /// host cleanup. Like Web, state notifications, focus movement and existing component animations
    /// never wait on or use AetherMotion unless the host explicitly opts in.
    /// </summary>
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
#endif
    public static partial class AetherMotion
    {
        public const int EnterDurationMs = 220;
        public const int ExitDurationMs = 140;
        public const float RisePx = 8f;
        public const float ScaleFrom = 0.96f;
        public const int DefaultStaggerStepMs = 24;
        public const string EnterDefaultVariant = "rise";
        public const string ExitDefaultVariant = "fade";

        private static readonly ConditionalWeakTable<VisualElement, ElementMotionState> States =
            new ConditionalWeakTable<VisualElement, ElementMotionState>();
        private static int _activeRuns;

        public static int ActiveCount
        {
            get { return _activeRuns; }
        }

        internal static void IncrementActive()
        {
            _activeRuns++;
        }

        internal static void DecrementActive()
        {
            if (_activeRuns > 0)
            {
                _activeRuns--;
            }
        }

        public static AetherMotionHandle Enter(
            VisualElement element,
            AetherMotionVariant variant = AetherMotionVariant.Rise,
            AetherMotionOptions options = null)
        {
            return Start(AetherMotionKind.Enter, element, variant, options);
        }

        public static AetherMotionHandle Enter(
            VisualElement element,
            string variant,
            AetherMotionOptions options = null)
        {
            return Start(AetherMotionKind.Enter, element, VariantFromKey(variant, AetherMotionVariant.Rise), options);
        }

        public static AetherMotionHandle Exit(
            VisualElement element,
            AetherMotionVariant variant = AetherMotionVariant.Fade,
            AetherMotionOptions options = null)
        {
            return Start(AetherMotionKind.Exit, element, variant, options);
        }

        public static AetherMotionHandle Exit(
            VisualElement element,
            string variant,
            AetherMotionOptions options = null)
        {
            return Start(AetherMotionKind.Exit, element, VariantFromKey(variant, AetherMotionVariant.Fade), options);
        }

        public static AetherMotionHandle Remove(
            VisualElement element,
            AetherMotionVariant variant = AetherMotionVariant.Fade,
            AetherMotionOptions options = null)
        {
            return Start(AetherMotionKind.Remove, element, variant, options);
        }

        public static AetherMotionHandle Remove(
            VisualElement element,
            string variant,
            AetherMotionOptions options = null)
        {
            return Start(AetherMotionKind.Remove, element, VariantFromKey(variant, AetherMotionVariant.Fade), options);
        }

        public static bool IsAnimating(VisualElement element)
        {
            if (element == null)
            {
                return false;
            }
            ElementMotionState state;
            if (!States.TryGetValue(element, out state))
            {
                return false;
            }
            return state.Active != null && state.Active.IsRunning;
        }

        public static string VariantKey(AetherMotionVariant variant)
        {
            switch (variant)
            {
                case AetherMotionVariant.Rise:
                    return "rise";
                case AetherMotionVariant.Scale:
                    return "scale";
                case AetherMotionVariant.Collapse:
                    return "collapse";
                default:
                    return "fade";
            }
        }

        public static AetherMotionVariant VariantFromKey(string key, AetherMotionVariant fallback)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string folded = key.Trim().ToLowerInvariant();
                if (folded == "fade")
                {
                    return AetherMotionVariant.Fade;
                }
                if (folded == "rise")
                {
                    return AetherMotionVariant.Rise;
                }
                if (folded == "scale")
                {
                    return AetherMotionVariant.Scale;
                }
                if (folded == "collapse")
                {
                    return AetherMotionVariant.Collapse;
                }
            }
            return fallback;
        }

        public static bool IsReducedMotion(AetherMotionOptions options)
        {
            if (options == null)
            {
                return false;
            }
            if (options.ReducedMotion)
            {
                return true;
            }
            return options.Theme != null && options.Theme.ReducedMotion;
        }

        public static int DurationMs(
            AetherMotionKind kind,
            AetherMotionVariant variant = AetherMotionVariant.Fade,
            AetherMotionOptions options = null)
        {
            if (IsReducedMotion(options))
            {
                return 0;
            }
            if (options != null && options.DurationMs.HasValue)
            {
                return Mathf.Max(0, options.DurationMs.Value);
            }
            return kind == AetherMotionKind.Enter
                ? AetherEasing.EnterDuration(false)
                : AetherEasing.ExitDuration(false);
        }

        public static Func<float, float> ResolveEasing(AetherMotionKind kind, AetherMotionOptions options = null)
        {
            if (options != null && options.Easing != null)
            {
                return options.Easing;
            }
            return kind == AetherMotionKind.Enter
                ? (Func<float, float>)AetherEasing.EnterEase
                : AetherEasing.ExitEase;
        }

        public static float Ease(AetherMotionKind kind, float progress, AetherMotionOptions options = null)
        {
            float x = Mathf.Clamp01(progress);
            Func<float, float> easing = ResolveEasing(kind, options);
            return easing(x);
        }

        public static float Rise(AetherMotionOptions options = null)
        {
            if (IsReducedMotion(options))
            {
                return 0f;
            }
            if (options != null && options.Rise.HasValue)
            {
                return Mathf.Max(0f, options.Rise.Value);
            }
            return AetherEasing.EnterRise(false);
        }

        public static float Scale(AetherMotionOptions options = null)
        {
            if (IsReducedMotion(options))
            {
                return 1f;
            }
            if (options != null && options.Scale.HasValue && options.Scale.Value > 0f)
            {
                return options.Scale.Value;
            }
            return AetherEasing.DynamicScale(false);
        }

        public static int StaggerDelay(int index, int stepMs = DefaultStaggerStepMs)
        {
            int i = index > 0 ? index : 0;
            int step = stepMs > 0 ? stepMs : 0;
            return i * step;
        }

        private static AetherMotionHandle Start(
            AetherMotionKind kind,
            VisualElement element,
            AetherMotionVariant variant,
            AetherMotionOptions options)
        {
            if (element == null)
            {
                throw new ArgumentNullException("element");
            }
            options = options ?? new AetherMotionOptions();
            ElementMotionState state = GetState(element);

            bool reduced = IsReducedMotion(options);
            int duration = DurationMs(kind, variant, options);
            int delay = options.EffectiveDelayMs;
            float rise = Rise(options);
            float scale = Scale(options);
            Func<float, float> easing = ResolveEasing(kind, options);

            bool priorSettled = state.HasLast && state.LastSettled;
            AetherMotionKind priorKind = state.LastKind;
            bool hadPreviousRecord = state.HasLast;

            if (kind == AetherMotionKind.Exit
                && hadPreviousRecord
                && priorKind == AetherMotionKind.Exit
                && priorSettled)
            {
                AetherMotionRun noopRun = AetherMotionRun.CreateNoOp(
                    element, state, kind, variant, reduced, 0, delay, rise, scale, easing, options);
                return new AetherMotionHandle(noopRun);
            }

            if (!state.HasBase)
            {
                state.Base = CaptureBase(element);
                state.HasBase = true;
            }

            MotionValues currentBefore = ReadCurrentValues(element, state.Base);
            MotionValues natural = NaturalValues(element, state.Base);

            AetherMotionRun previous = state.Active;
            if (previous != null && previous.IsRunning)
            {
                previous.CancelByReplacement();
            }
            state.Active = null;
            RestoreStyleProps(element, state.Base);

            bool useCurrent = kind == AetherMotionKind.Enter
                && hadPreviousRecord
                && priorKind == AetherMotionKind.Exit;

            AetherMotionRun run = new AetherMotionRun(
                element,
                state,
                kind,
                variant,
                options,
                reduced,
                duration,
                delay,
                rise,
                scale,
                easing);
            AetherMotionHandle handle = new AetherMotionHandle(run);
            run.Handle = handle;
            state.Active = run;
            state.HasLast = true;
            state.LastKind = kind;
            state.LastVariant = variant;
            state.LastSettled = false;

            run.Prepare(currentBefore, natural, useCurrent);
            run.Begin();
            return handle;
        }

        private static ElementMotionState GetState(VisualElement element)
        {
            ElementMotionState state;
            if (!States.TryGetValue(element, out state))
            {
                state = new ElementMotionState();
                States.Add(element, state);
            }
            return state;
        }

        internal static bool IsHidden(VisualElement element, bool simulateAttached)
        {
            if (element == null)
            {
                return true;
            }
            if (!simulateAttached && element.panel == null)
            {
                return true;
            }
            if (!element.visible)
            {
                return true;
            }
            if (element.style.display.value == DisplayStyle.None)
            {
                return true;
            }
            if (element.panel != null && element.resolvedStyle.display == DisplayStyle.None)
            {
                return true;
            }
            return false;
        }

        internal static MotionBaseSnapshot CaptureBase(VisualElement element)
        {
            MotionBaseSnapshot snapshot = new MotionBaseSnapshot();
            snapshot.Opacity = element.style.opacity;
            snapshot.Translate = element.style.translate;
            snapshot.Scale = element.style.scale;
            snapshot.Height = element.style.height;
            snapshot.Overflow = element.style.overflow;
            return snapshot;
        }

        internal static void RestoreStyleProps(VisualElement element, MotionBaseSnapshot snapshot)
        {
            element.style.opacity = snapshot.Opacity;
            element.style.translate = snapshot.Translate;
            element.style.scale = snapshot.Scale;
            element.style.height = snapshot.Height;
            element.style.overflow = snapshot.Overflow;
        }

        internal static void RestoreBase(VisualElement element, MotionBaseSnapshot snapshot)
        {
            RestoreStyleProps(element, snapshot);
        }

        private static MotionValues NaturalValues(VisualElement element, MotionBaseSnapshot baseSnapshot)
        {
            MotionValues values = new MotionValues();
            if (baseSnapshot.Opacity.keyword == StyleKeyword.Undefined)
            {
                values.Opacity = Mathf.Clamp01(baseSnapshot.Opacity.value);
            }
            else if (element.panel != null)
            {
                values.Opacity = Mathf.Clamp01(element.resolvedStyle.opacity);
            }
            else
            {
                values.Opacity = 1f;
            }

            values.TranslateX = 0f;
            values.TranslateY = 0f;
            if (baseSnapshot.Translate.keyword == StyleKeyword.Undefined)
            {
                Translate translate = baseSnapshot.Translate.value;
                values.TranslateX = translate.x.value;
                values.TranslateY = translate.y.value;
            }

            values.Scale = 1f;
            if (baseSnapshot.Scale.keyword == StyleKeyword.Undefined)
            {
                values.Scale = baseSnapshot.Scale.value.value.x;
            }

            values.Height = ResolveNaturalHeight(element, baseSnapshot);
            return values;
        }

        private static float ResolveNaturalHeight(VisualElement element, MotionBaseSnapshot baseSnapshot)
        {
            if (baseSnapshot.Height.keyword == StyleKeyword.Undefined
                && baseSnapshot.Height.value.unit == LengthUnit.Pixel)
            {
                return Mathf.Max(0f, baseSnapshot.Height.value.value);
            }
            if (element.panel != null)
            {
                float height = element.resolvedStyle.height;
                if (!float.IsNaN(height) && !float.IsInfinity(height) && height > 0f)
                {
                    return height;
                }
            }
            return 0f;
        }

        private static MotionValues ReadCurrentValues(VisualElement element, MotionBaseSnapshot baseSnapshot)
        {
            MotionValues natural = NaturalValues(element, baseSnapshot);
            MotionValues values = new MotionValues();
            StyleFloat opacity = element.style.opacity;
            values.Opacity = opacity.keyword == StyleKeyword.Undefined
                ? Mathf.Clamp01(opacity.value)
                : natural.Opacity;

            StyleTranslate translateStyle = element.style.translate;
            if (translateStyle.keyword == StyleKeyword.Undefined)
            {
                Translate translate = translateStyle.value;
                values.TranslateX = translate.x.value;
                values.TranslateY = translate.y.value;
            }
            else
            {
                values.TranslateX = natural.TranslateX;
                values.TranslateY = natural.TranslateY;
            }

            StyleScale scaleStyle = element.style.scale;
            values.Scale = scaleStyle.keyword == StyleKeyword.Undefined
                ? scaleStyle.value.value.x
                : natural.Scale;

            StyleLength heightStyle = element.style.height;
            if (heightStyle.keyword == StyleKeyword.Undefined && heightStyle.value.unit == LengthUnit.Pixel)
            {
                values.Height = Mathf.Max(0f, heightStyle.value.value);
            }
            else
            {
                values.Height = natural.Height;
            }
            return values;
        }
    }

    internal struct MotionValues
    {
        public float Opacity;
        public float TranslateX;
        public float TranslateY;
        public float Scale;
        public float Height;
    }

    internal struct MotionBaseSnapshot
    {
        public StyleFloat Opacity;
        public StyleTranslate Translate;
        public StyleScale Scale;
        public StyleLength Height;
        public StyleEnum<Overflow> Overflow;
    }

    internal sealed class ElementMotionState
    {
        public bool HasBase;
        public MotionBaseSnapshot Base;
        public AetherMotionRun Active;
        public bool HasLast;
        public AetherMotionKind LastKind;
        public AetherMotionVariant LastVariant;
        public bool LastSettled;
    }

    internal sealed class AetherMotionRun
    {
        private readonly Func<float, float> _easing;
        private readonly ElementMotionState _state;
        private readonly bool _manual;
        private readonly bool _simulateAttached;
        private readonly TaskCompletionSource<bool> _completion = new TaskCompletionSource<bool>();
        private readonly List<Action<AetherMotionHandle>> _callbacks = new List<Action<AetherMotionHandle>>();

        private MotionValues _natural;
        private MotionValues _from;
        private MotionValues _to;
        private float _elapsed;
        private float _progress;
        private bool _running;
        private bool _completed;
        private bool _cancelled;
        private bool _wasImmediate;
        private bool _wasNoOp;
        private IVisualElementScheduledItem _scheduler;
        private double _lastTickSeconds;
        private EventCallback<DetachFromPanelEvent> _detachCallback;
        private bool _detachRegistered;
        private bool _inDetach;

        internal AetherMotionHandle Handle;
        internal VisualElement Target { get; private set; }
        internal AetherMotionKind Kind { get; private set; }
        internal AetherMotionVariant Variant { get; private set; }
        internal int DurationMs { get; private set; }
        internal int DelayMs { get; private set; }
        internal bool IsReducedMotion { get; private set; }
        internal float RisePx { get; private set; }
        internal float ScaleFactor { get; private set; }
        internal bool WasImmediate { get { return _wasImmediate; } }
        internal bool WasNoOp { get { return _wasNoOp; } }
        internal bool IsRunning { get { return _running; } }
        internal bool IsCompleted { get { return _completed; } }
        internal bool IsCancelled { get { return _cancelled; } }
        internal bool IsDone { get { return _completed || _cancelled; } }
        internal float Progress { get { return _progress; } }
        internal float ElapsedMs { get { return _elapsed; } }
        internal Task Completion { get { return _completion.Task; } }

        internal AetherMotionRun(
            VisualElement target,
            ElementMotionState state,
            AetherMotionKind kind,
            AetherMotionVariant variant,
            AetherMotionOptions options,
            bool reduced,
            int durationMs,
            int delayMs,
            float risePx,
            float scaleFactor,
            Func<float, float> easing)
        {
            Target = target;
            _state = state;
            Kind = kind;
            Variant = variant;
            IsReducedMotion = reduced;
            DurationMs = durationMs;
            DelayMs = delayMs;
            RisePx = risePx;
            ScaleFactor = scaleFactor;
            _easing = easing;
            _manual = options != null && options.ManualClock;
            _simulateAttached = options != null && options.SimulateAttached;
        }

        internal static AetherMotionRun CreateNoOp(
            VisualElement target,
            ElementMotionState state,
            AetherMotionKind kind,
            AetherMotionVariant variant,
            bool reduced,
            int durationMs,
            int delayMs,
            float risePx,
            float scaleFactor,
            Func<float, float> easing,
            AetherMotionOptions options)
        {
            AetherMotionRun run = new AetherMotionRun(
                target, state, kind, variant, options, reduced, durationMs, delayMs, risePx, scaleFactor, easing);
            run._wasNoOp = true;
            run._wasImmediate = true;
            run._completed = true;
            run._progress = 1f;
            run._completion.TrySetResult(true);
            return run;
        }

        internal void Prepare(MotionValues current, MotionValues natural, bool useCurrent)
        {
            _natural = natural;
            _from = current;
            _to = current;

            if (Kind == AetherMotionKind.Enter)
            {
                _to.Opacity = natural.Opacity;
                _to.TranslateX = natural.TranslateX;
                _to.TranslateY = natural.TranslateY;
                _to.Scale = natural.Scale;
                _to.Height = natural.Height;

                _from.Opacity = natural.Opacity;
                _from.TranslateX = natural.TranslateX;
                _from.TranslateY = natural.TranslateY;
                _from.Scale = natural.Scale;
                _from.Height = natural.Height;

                switch (Variant)
                {
                    case AetherMotionVariant.Fade:
                        _from.Opacity = useCurrent ? current.Opacity : 0f;
                        break;
                    case AetherMotionVariant.Rise:
                        _from.Opacity = useCurrent ? current.Opacity : 0f;
                        _from.TranslateY = useCurrent ? current.TranslateY : natural.TranslateY + RisePx;
                        break;
                    case AetherMotionVariant.Scale:
                        _from.Opacity = useCurrent ? current.Opacity : 0f;
                        _from.Scale = useCurrent ? current.Scale : natural.Scale * ScaleFactor;
                        break;
                    case AetherMotionVariant.Collapse:
                        _from.Height = useCurrent ? current.Height : 0f;
                        break;
                }
                return;
            }

            _to.Opacity = natural.Opacity;
            _to.TranslateX = natural.TranslateX;
            _to.TranslateY = natural.TranslateY;
            _to.Scale = natural.Scale;
            _to.Height = natural.Height;

            switch (Variant)
            {
                case AetherMotionVariant.Fade:
                    _to.Opacity = 0f;
                    break;
                case AetherMotionVariant.Rise:
                    _from.TranslateY = current.TranslateY;
                    _to.Opacity = 0f;
                    _to.TranslateY = natural.TranslateY - RisePx;
                    break;
                case AetherMotionVariant.Scale:
                    _to.Opacity = 0f;
                    _to.Scale = natural.Scale * ScaleFactor;
                    break;
                case AetherMotionVariant.Collapse:
                    _from.Height = current.Height;
                    _to.Height = 0f;
                    break;
            }
        }

        internal void Begin()
        {
            bool hidden = AetherMotion.IsHidden(Target, _simulateAttached);
            bool immediate = IsReducedMotion || DurationMs <= 0;
            bool collapseEmpty = Kind == AetherMotionKind.Enter
                && Variant == AetherMotionVariant.Collapse
                && _natural.Height <= 0f;

            if (hidden || immediate || collapseEmpty)
            {
                _wasImmediate = true;
                CompleteImmediate();
                return;
            }

            _running = true;
            AetherMotion.IncrementActive();
            RegisterDetach();
            ApplyValues(0f);

            if (!_manual)
            {
                _lastTickSeconds = Time.realtimeSinceStartup;
                _scheduler = Target.schedule.Execute(ScheduledTick);
                _scheduler.Every(16);
            }
        }

        internal bool Advance(float deltaMs)
        {
            if (!_running)
            {
                return _completed;
            }
            if (deltaMs > 0f && !float.IsNaN(deltaMs) && !float.IsInfinity(deltaMs))
            {
                _elapsed += deltaMs;
            }
            if (AetherMotion.IsHidden(Target, _simulateAttached))
            {
                FinishInterruptedByHidden();
                return _completed;
            }
            float raw;
            if (_elapsed <= DelayMs)
            {
                raw = 0f;
            }
            else
            {
                raw = Mathf.Clamp01((_elapsed - DelayMs) / (float)DurationMs);
            }
            _progress = raw;
            float eased = _easing != null ? _easing(raw) : raw;
            ApplyValues(eased);
            if (raw >= 1f)
            {
                CompleteSuccess();
            }
            return _completed;
        }

        private void ScheduledTick()
        {
            if (!_running)
            {
                return;
            }
            double now = Time.realtimeSinceStartup;
            float deltaMs = (float)((now - _lastTickSeconds) * 1000.0);
            _lastTickSeconds = now;
            if (deltaMs < 0f)
            {
                deltaMs = 0f;
            }
            Advance(deltaMs);
        }

        internal void ApplyTerminalValues()
        {
            ApplyValues(1f);
        }

        private void ApplyValues(float easedT)
        {
            if (Target == null)
            {
                return;
            }
            float t = Mathf.Clamp01(easedT);
            MotionValues value = new MotionValues();
            value.Opacity = Mathf.Lerp(_from.Opacity, _to.Opacity, t);
            value.TranslateX = Mathf.Lerp(_from.TranslateX, _to.TranslateX, t);
            value.TranslateY = Mathf.Lerp(_from.TranslateY, _to.TranslateY, t);
            value.Scale = Mathf.Lerp(_from.Scale, _to.Scale, t);
            value.Height = Mathf.Lerp(_from.Height, _to.Height, t);

            switch (Variant)
            {
                case AetherMotionVariant.Fade:
                    Target.style.opacity = value.Opacity;
                    break;
                case AetherMotionVariant.Rise:
                    Target.style.opacity = value.Opacity;
                    Target.style.translate = new Translate(value.TranslateX, value.TranslateY);
                    break;
                case AetherMotionVariant.Scale:
                    Target.style.opacity = value.Opacity;
                    Target.style.scale = new Scale(new Vector2(value.Scale, value.Scale));
                    break;
                case AetherMotionVariant.Collapse:
                    Target.style.overflow = Overflow.Hidden;
                    Target.style.height = value.Height;
                    break;
            }
        }

        private void CompleteSuccess()
        {
            StopDriving();
            if (_running)
            {
                _running = false;
                AetherMotion.DecrementActive();
            }
            _progress = 1f;

            if (Kind == AetherMotionKind.Enter)
            {
                AetherMotion.RestoreBase(Target, _state.Base);
                ClearBase();
            }
            else if (Kind == AetherMotionKind.Exit)
            {
                ApplyValues(1f);
            }
            else
            {
                AetherMotion.RestoreBase(Target, _state.Base);
                ClearBase();
                if (Target.parent != null)
                {
                    Target.RemoveFromHierarchy();
                }
                _state.Active = null;
                _state.HasLast = false;
                _state.LastSettled = false;
                MarkCompleted();
                return;
            }

            _state.Active = null;
            _state.HasLast = true;
            _state.LastKind = Kind;
            _state.LastVariant = Variant;
            _state.LastSettled = true;
            MarkCompleted();
        }

        private void CompleteImmediate()
        {
            _running = false;
            _progress = 1f;

            if (Kind == AetherMotionKind.Enter)
            {
                if (_state.HasBase)
                {
                    AetherMotion.RestoreBase(Target, _state.Base);
                    ClearBase();
                }
            }
            else if (Kind == AetherMotionKind.Exit)
            {
                AetherMotion.RestoreStyleProps(Target, _state.Base);
                ApplyValues(1f);
            }
            else
            {
                if (_state.HasBase)
                {
                    AetherMotion.RestoreBase(Target, _state.Base);
                    ClearBase();
                }
                if (Target.parent != null)
                {
                    Target.RemoveFromHierarchy();
                }
                _state.Active = null;
                _state.HasLast = false;
                _state.LastSettled = false;
                MarkCompleted();
                return;
            }

            _state.Active = null;
            _state.HasLast = true;
            _state.LastKind = Kind;
            _state.LastVariant = Variant;
            _state.LastSettled = true;
            MarkCompleted();
        }

        private void FinishInterruptedByHidden()
        {
            StopDriving();
            if (_running)
            {
                _running = false;
                AetherMotion.DecrementActive();
            }
            _progress = 1f;

            if (Kind == AetherMotionKind.Enter)
            {
                AetherMotion.RestoreBase(Target, _state.Base);
                ClearBase();
            }
            else if (Kind == AetherMotionKind.Exit)
            {
                AetherMotion.RestoreStyleProps(Target, _state.Base);
                ApplyValues(1f);
            }
            else
            {
                AetherMotion.RestoreBase(Target, _state.Base);
                ClearBase();
                if (Target.parent != null)
                {
                    Target.RemoveFromHierarchy();
                }
                _state.Active = null;
                _state.HasLast = false;
                _state.LastSettled = false;
                MarkCompleted();
                return;
            }

            _state.Active = null;
            _state.HasLast = true;
            _state.LastKind = Kind;
            _state.LastVariant = Variant;
            _state.LastSettled = true;
            MarkCompleted();
        }

        internal void CancelByReplacement()
        {
            StopDriving();
            if (_running)
            {
                _running = false;
                AetherMotion.DecrementActive();
            }
            _cancelled = true;
            _state.Active = null;
            _state.LastSettled = false;
            MarkDone();
        }

        internal void Cancel()
        {
            if (IsDone)
            {
                return;
            }
            StopDriving();
            if (_running)
            {
                _running = false;
                AetherMotion.DecrementActive();
            }
            _cancelled = true;
            if (_state.HasBase)
            {
                AetherMotion.RestoreBase(Target, _state.Base);
                ClearBase();
            }
            _state.Active = null;
            _state.LastSettled = false;
            MarkDone();
        }

        internal void CompleteImmediately()
        {
            if (IsDone)
            {
                return;
            }
            if (_running)
            {
                CompleteSuccess();
            }
            else
            {
                CompleteImmediate();
            }
        }

        private void ClearBase()
        {
            _state.HasBase = false;
            _state.Base = default(MotionBaseSnapshot);
        }

        private void StopDriving()
        {
            if (_scheduler != null)
            {
                _scheduler.Pause();
                _scheduler = null;
            }
            UnregisterDetach();
        }

        private void RegisterDetach()
        {
            if (_detachRegistered || _inDetach || Target == null)
            {
                return;
            }
            _detachCallback = OnDetachFromPanel;
            Target.RegisterCallback(_detachCallback);
            _detachRegistered = true;
        }

        private void UnregisterDetach()
        {
            if (!_detachRegistered || _inDetach || Target == null)
            {
                _detachRegistered = false;
                return;
            }
            Target.UnregisterCallback(_detachCallback);
            _detachRegistered = false;
            _detachCallback = default(EventCallback<DetachFromPanelEvent>);
        }

        private void OnDetachFromPanel(DetachFromPanelEvent evt)
        {
            if (!_running)
            {
                return;
            }
            _inDetach = true;
            FinishInterruptedByHidden();
            _detachRegistered = false;
            _inDetach = false;
        }

        private void MarkCompleted()
        {
            _completed = true;
            MarkDone();
        }

        private void MarkDone()
        {
            _completion.TrySetResult(true);
            if (_callbacks.Count > 0)
            {
                Action<AetherMotionHandle>[] snapshot = _callbacks.ToArray();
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

        internal void AddCallback(Action<AetherMotionHandle> callback)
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

        internal void RemoveCallback(Action<AetherMotionHandle> callback)
        {
            if (callback != null)
            {
                _callbacks.Remove(callback);
            }
        }
    }
}
