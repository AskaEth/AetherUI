// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI.Tests
{
    /// <summary>
    /// Editor-only verification for AetherViewTransition: exit → render → enter ordering,
    /// latest-wins rapid switching and stale async renders, cancel/complete-immediately/destroy,
    /// render error cleanup, reduced motion, focus/scroll transfer, motion isolation from the
    /// persistent shell/children, and opt-in keep-alive components (markers, cache lifecycle,
    /// replacement, cleanup, focus/layout and animation policy).
    /// Invoke from Tuanjie/Unity batchmode:
    /// -executeMethod Aether.UI.Tests.AetherViewTransitionTestRunner.Run
    /// </summary>
    public static class AetherViewTransitionTestRunner
    {
        private const float Step = 100f;

        private sealed class KeepAliveProbe : AetherElement
        {
            public int Counter;
            public readonly AetherSwitch Switch;
            public readonly AetherTextField Field;
            public readonly AetherButton Button;

            public KeepAliveProbe(AetherTheme theme = null)
                : base(theme)
            {
                Switch = new AetherSwitch(theme);
                Field = new AetherTextField("draft", theme);
                Button = new AetherButton("Probe", AetherButtonVariant.Secondary, theme);
                Add(Switch);
                Add(Field);
                Add(Button);
            }

            public void Tick()
            {
                Counter++;
            }
        }

        public static void Run()
        {
            AetherTestSuite.Run("view transition orchestrator", s =>
            {
                TestDefaultsAndOptions(s);
                TestMountAndLifecycle(s);
                TestOrderExitRenderEnter(s);
                TestRapidSwitchLatestWins(s);
                TestCancelAndCompleteImmediately(s);
                TestErrorCleanup(s);
                TestReducedMotion(s);
                TestMotionIsolationAndShell(s);
                TestFocusAndScroll(s);
                TestKeepAliveMarkersAndRestore(s);
                TestKeepAliveSlotsNotCached(s);
                TestKeepAliveCacheLifecycle(s);
                TestKeepAliveRapidSwitchAndCancel(s);
                TestKeepAliveFocusLayoutAndAnimation(s);
                TestKeepAliveErrorsAndDestroy(s);
                TestComponentCoexistence(s);
            });
        }

        private static float Linear(float x)
        {
            return x;
        }

        private static AetherViewTransitionOptions Manual(int exitMs = 100, int enterMs = 100)
        {
            AetherViewTransitionOptions options = new AetherViewTransitionOptions();
            options.ManualClock = true;
            options.SimulateAttached = true;
            options.WithExitDuration(exitMs).WithEnterDuration(enterMs);
            options.WithExitEasing(Linear).WithEnterEasing(Linear);
            return options;
        }

        private static KeepAliveProbe CreateProbe(string key, AetherTheme theme = null)
        {
            KeepAliveProbe probe = new KeepAliveProbe(theme);
            probe.KeepAlive = true;
            probe.KeepAliveKey = key;
            probe.Switch.SetCheckedImmediate(true);
            probe.Field.SetValue("draft");
            probe.Tick();
            probe.Tick();
            return probe;
        }

        private static AetherViewTransitionController MountStable(
            VisualElement container,
            AetherViewTransitionOptions options,
            string key,
            VisualElement view)
        {
            AetherViewTransitionController controller = AetherViewTransition.Mount(container, options);
            controller.Go(key, () => view);
            controller.Advance(Step);
            return controller;
        }

        private static bool ContainsKey(IReadOnlyList<string> keys, string key)
        {
            if (keys == null)
            {
                return false;
            }
            for (int i = 0; i < keys.Count; i++)
            {
                if (string.Equals(keys[i], key, StringComparison.Ordinal))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsSelfOrDescendant(VisualElement ancestor, VisualElement candidate)
        {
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

        private static void TestDefaultsAndOptions(AetherTestSuite s)
        {
            AetherViewTransitionOptions defaults = new AetherViewTransitionOptions();
            s.EqualBool("vt.default.enterVariant", defaults.EnterVariant == AetherMotionVariant.Rise);
            s.EqualBool("vt.default.exitVariant", defaults.ExitVariant == AetherMotionVariant.Fade);
            s.EqualInt("vt.default.enterDuration", defaults.EffectiveEnterDurationMs, AetherMotion.EnterDurationMs);
            s.EqualInt("vt.default.exitDuration", defaults.EffectiveExitDurationMs, AetherMotion.ExitDurationMs);
            s.EqualInt("vt.default.enterDuration.token", defaults.EffectiveEnterDurationMs, 220);
            s.EqualInt("vt.default.exitDuration.token", defaults.EffectiveExitDurationMs, 140);
            s.EqualInt("vt.default.enterDelay", defaults.EnterDelayMs, 0);
            s.EqualInt("vt.default.exitDelay", defaults.ExitDelayMs, 0);
            s.EqualBool("vt.default.reduced", defaults.IsReducedMotion, false);
            s.EqualBool("vt.default.keepAliveEnabled", defaults.KeepAliveEnabled);
            s.EqualBool("vt.default.replayKeepAlive", defaults.ReplayKeepAliveAnimation, false);
            s.EqualBool("vt.default.restoreKeepAliveFocus", defaults.RestoreKeepAliveFocus);
            s.EqualBool("vt.default.resetScroll", defaults.ResetScrollToTop);
            s.EqualBool("vt.default.focusMode", defaults.FocusMode == AetherViewTransitionFocusMode.FirstFocusable);
            s.EqualBool("vt.default.focusFallback", defaults.FocusFallbackToContainer);
            s.EqualString("vt.default.accessibleRole", defaults.AccessibleRole, "region");
            s.EqualBool("vt.default.enterDelayNull", defaults.EnterDurationMs.HasValue, false);
            s.EqualBool("vt.default.exitDelayNull", defaults.ExitDurationMs.HasValue, false);

            AetherViewTransitionOptions custom = new AetherViewTransitionOptions()
                .WithEnterVariant("scale")
                .WithExitVariant("collapse")
                .WithEnterDuration(300)
                .WithExitDuration(80)
                .WithEnterEasing(Linear)
                .WithExitEasing(Linear)
                .WithEnterDelay(20)
                .WithExitDelay(30)
                .WithRise(12f)
                .WithScale(0.8f)
                .WithKeepAlive(false)
                .WithReplayKeepAliveAnimation(true)
                .WithRestoreKeepAliveFocus(false)
                .WithResetScroll(false)
                .WithAccessibleRole("main")
                .WithFocus(AetherViewTransitionFocusMode.None, false);
            s.EqualBool("vt.custom.enterVariant", custom.EnterVariant == AetherMotionVariant.Scale);
            s.EqualBool("vt.custom.exitVariant", custom.ExitVariant == AetherMotionVariant.Collapse);
            s.EqualInt("vt.custom.enterDuration", custom.EffectiveEnterDurationMs, 300);
            s.EqualInt("vt.custom.exitDuration", custom.EffectiveExitDurationMs, 80);
            s.EqualInt("vt.custom.enterDelay", custom.EnterDelayMs, 20);
            s.EqualInt("vt.custom.exitDelay", custom.ExitDelayMs, 30);
            s.EqualFloat("vt.custom.rise", custom.Rise.Value, 12f);
            s.EqualFloat("vt.custom.scale", custom.Scale.Value, 0.8f);
            s.EqualBool("vt.custom.keepAlive", custom.KeepAliveEnabled, false);
            s.EqualBool("vt.custom.replay", custom.ReplayKeepAliveAnimation);
            s.EqualBool("vt.custom.restoreFocus", custom.RestoreKeepAliveFocus, false);
            s.EqualBool("vt.custom.resetScroll", custom.ResetScrollToTop, false);
            s.EqualString("vt.custom.role", custom.AccessibleRole, "main");
            s.EqualBool("vt.custom.focusNone", custom.FocusMode == AetherViewTransitionFocusMode.None);
            s.EqualBool("vt.custom.focusFallbackFalse", custom.FocusFallbackToContainer, false);

            custom.WithEnterVariant(AetherMotionVariant.Rise).WithExitVariant("bogus");
            s.EqualBool("vt.custom.enterVariantEnum", custom.EnterVariant == AetherMotionVariant.Rise);
            s.EqualBool("vt.custom.exitVariantFallback", custom.ExitVariant == AetherMotionVariant.Collapse);

            AetherTheme reducedTheme = AetherTheme.Light().WithReducedMotion(true);
            AetherViewTransitionOptions reduced = new AetherViewTransitionOptions().WithTheme(reducedTheme);
            s.EqualBool("vt.reduced.themeFlag", reduced.IsReducedMotion);
            s.EqualInt("vt.reduced.enterDuration", reduced.EffectiveEnterDurationMs, 0);
            s.EqualInt("vt.reduced.exitDuration", reduced.EffectiveExitDurationMs, 0);

            AetherViewTransitionOptions optionReduced = new AetherViewTransitionOptions().WithReducedMotion();
            s.EqualBool("vt.reduced.optionFlag", optionReduced.IsReducedMotion);
            s.EqualInt("vt.reduced.optionEnter", optionReduced.EffectiveEnterDurationMs, 0);
            s.EqualInt("vt.reduced.optionExit", optionReduced.EffectiveExitDurationMs, 0);

            AetherViewTransitionOptions resolved = new AetherViewTransitionOptions().WithFocusResolver(v => v);
            s.EqualBool("vt.focusResolver.custom", resolved.FocusMode == AetherViewTransitionFocusMode.Custom);
            resolved.WithFocusResolver(null);
            s.EqualBool("vt.focusResolver.reset", resolved.FocusMode == AetherViewTransitionFocusMode.FirstFocusable);

            AetherViewTransitionOptions roleFallback = new AetherViewTransitionOptions().WithAccessibleRole(null);
            s.EqualString("vt.role.nullFallback", roleFallback.AccessibleRole, "region");

            AetherKeepAliveSlot slot = AetherViewTransition.CreateKeepAliveSlot("editor");
            s.EqualBool("vt.slot.keepAlive", slot.KeepAlive);
            s.EqualString("vt.slot.key", slot.KeepAliveKey, "editor");
            s.EqualString("vt.slot.keyOf", AetherViewTransition.KeepAliveKeyOf(slot), "editor");
            s.EqualBool("vt.slot.emptyKey", AetherViewTransition.KeepAliveKeyOf(new AetherKeepAliveSlot(null)) == null);

            AetherCard card = new AetherCard("Card");
            s.EqualBool("vt.element.keepAliveDefault", card.KeepAlive, false);
            s.EqualString("vt.element.keepAliveKeyDefault", card.KeepAliveKey, "");
            card.WithKeepAlive("editor");
            s.EqualBool("vt.element.withKeepAlive", card.KeepAlive);
            s.EqualString("vt.element.withKeepAliveKey", card.KeepAliveKey, "editor");
            s.EqualString("vt.element.keyOfExplicit", AetherViewTransition.KeepAliveKeyOf(card), "editor");
            card.KeepAliveKey = "";
            card.name = "named-card";
            s.EqualString("vt.element.keyOfName", AetherViewTransition.KeepAliveKeyOf(card), "named-card");
            card.name = "";
            s.EqualBool("vt.element.keyOfMissing", AetherViewTransition.KeepAliveKeyOf(card) == null);
            card.SetKeepAlive(false);
            s.EqualBool("vt.element.setKeepAliveFalse", card.KeepAlive, false);
            card.SetKeepAlive(true, "again");
            s.EqualBool("vt.element.setKeepAliveTrue", card.KeepAlive && card.KeepAliveKey == "again");
            s.EqualBool("vt.element.keyOfExplicitAgain", AetherViewTransition.KeepAliveKeyOf(card) == "again");

            bool threw = false;
            try
            {
                AetherViewTransition.Mount(null);
            }
            catch (ArgumentNullException)
            {
                threw = true;
            }
            s.EqualBool("vt.mount.nullContainer", threw);

            VisualElement container = new VisualElement();
            AetherViewTransitionController controller = AetherViewTransition.Mount(container);
            threw = false;
            try
            {
                controller.Go("x", (AetherViewRender)null);
            }
            catch (ArgumentNullException)
            {
                threw = true;
            }
            s.EqualBool("vt.go.nullRender", threw);
            s.EqualString("vt.controller.roleFromOptions", controller.AccessibleRole, "region");
            controller.Destroy();
        }

        private static void TestMountAndLifecycle(AetherTestSuite s)
        {
            VisualElement container = new VisualElement();
            AetherViewTransitionOptions options = Manual();
            AetherViewTransitionController controller = AetherViewTransition.Mount(container, options);
            s.EqualBool("vt.initial.currentNull", controller.Current == null);
            s.EqualBool("vt.initial.keyNull", controller.CurrentKey == null);
            s.EqualBool("vt.initial.notTransitioning", controller.IsTransitioning, false);
            s.EqualBool("vt.initial.notBusy", controller.IsBusy, false);
            s.EqualBool("vt.initial.notDestroyed", controller.IsDestroyed, false);
            s.EqualBool("vt.initial.phaseIdle", controller.Phase == AetherViewTransitionPhase.Idle);
            s.EqualInt("vt.initial.keepAliveCount", controller.KeepAliveCount, 0);
            s.EqualString("vt.initial.description", controller.AccessibleDescription, "");
            s.EqualString("vt.initial.role", controller.AccessibleRole, "region");

            int activeBefore = AetherMotion.ActiveCount;
            List<string> events = new List<string>();
            List<AetherViewTransitionEventArgs> eventArgs = new List<AetherViewTransitionEventArgs>();
            controller.TransitionStarted += e => { events.Add("started"); eventArgs.Add(e); };
            controller.ViewExited += e => { events.Add("exited"); eventArgs.Add(e); };
            controller.ViewMounted += e => { events.Add("mounted"); eventArgs.Add(e); };
            controller.TransitionCompleted += e => { events.Add("completed"); eventArgs.Add(e); };
            controller.TransitionCancelled += e => { events.Add("cancelled"); eventArgs.Add(e); };
            controller.TransitionFailed += e => { events.Add("failed"); eventArgs.Add(e); };
            List<VisualElement> currents = new List<VisualElement>();
            controller.CurrentChanged += v => currents.Add(v);

            VisualElement view1 = new VisualElement();
            view1.style.opacity = 1f;
            Label view1Label = new Label("Home");
            view1Label.style.opacity = 0.8f;
            view1.Add(view1Label);

            int renderCount = 0;
            string contextKey = null;
            string contextPrevious = null;
            VisualElement contextContainer = null;
            bool contextCancelled = true;
            int contextKeepAliveCount = 0;
            AetherViewTransitionHandle h1 = controller.Go("home", ctx =>
            {
                renderCount++;
                contextKey = ctx.Key;
                contextPrevious = ctx.PreviousKey;
                contextContainer = ctx.Container;
                contextCancelled = ctx.IsCancelled;
                contextKeepAliveCount = ctx.KeepAliveKeys.Count;
                return view1;
            });
            s.EqualInt("vt.home.renderCount", renderCount, 1);
            s.EqualString("vt.home.contextKey", contextKey, "home");
            s.EqualBool("vt.home.contextPrevious", contextPrevious == null);
            s.EqualBool("vt.home.contextContainer", contextContainer == container);
            s.EqualBool("vt.home.contextCancelled", contextCancelled, false);
            s.EqualInt("vt.home.contextKeepAliveCount", contextKeepAliveCount, 0);
            s.EqualBool("vt.home.mounted", view1.parent == container);
            s.EqualInt("vt.home.containerChildren", container.childCount, 1);
            s.EqualBool("vt.home.current", controller.Current == view1);
            s.EqualString("vt.home.currentKey", controller.CurrentKey, "home");
            s.EqualBool("vt.home.transitioning", controller.IsTransitioning);
            s.EqualBool("vt.home.busy", controller.IsBusy);
            s.EqualBool("vt.home.handlePhase", h1.Phase == AetherViewTransitionPhase.Entering);
            s.EqualBool("vt.home.handleRunning", h1.IsRunning);
            s.EqualBool("vt.home.handleCompletedFalse", h1.IsCompleted, false);
            s.EqualBool("vt.home.handleDoneFalse", h1.IsDone, false);
            s.EqualBool("vt.home.handleView", h1.View == view1);
            s.EqualString("vt.home.handleKey", h1.Key, "home");
            s.EqualBool("vt.home.handlePreviousNull", h1.PreviousKey == null);
            s.EqualBool("vt.home.handleReducedFalse", h1.WasReducedMotion, false);
            s.EqualBool("vt.home.activeHandle", controller.ActiveHandle == h1);
            s.EqualBool("vt.home.completionPending", h1.Completion.IsCompleted, false);
            s.EqualBool("vt.home.controllerCompletionPending", controller.Completion.IsCompleted, false);
            s.EqualString("vt.home.description", controller.AccessibleDescription, "Transitioning to home");
            s.EqualString("vt.home.events", string.Join(",", events.ToArray()), "started,mounted");
            s.EqualBool("vt.home.eventStartKey", string.Equals(eventArgs[0].Key, "home", StringComparison.Ordinal));
            s.EqualBool("vt.home.eventStartController", eventArgs[0].Controller == controller);
            s.EqualBool("vt.home.eventStartHandle", eventArgs[0].Handle == h1);
            s.EqualBool("vt.home.eventMountedView", eventArgs[1].View == view1);
            s.EqualBool("vt.home.eventMountedPhase", eventArgs[1].Phase == AetherViewTransitionPhase.Entering);
            s.EqualBool("vt.home.childUntouched", Math.Abs(view1Label.style.opacity.value - 0.8f) < 1e-4f);
            s.Close("vt.home.enterStartOpacity", view1.style.opacity.value, 0.0, 1e-4);
            s.EqualBool("vt.home.animating", AetherMotion.ActiveCount > activeBefore);
            s.EqualInt("vt.home.currentsBeforeAdvance", currents.Count, 1);
            s.EqualBool("vt.home.currentEvent", currents[0] == view1);

            bool done = controller.Advance(Step / 2f);
            s.EqualBool("vt.home.halfNotDone", done, false);
            s.Close("vt.home.halfOpacity", view1.style.opacity.value, 0.5, 1e-4);
            s.EqualBool("vt.home.stillEntering", h1.Phase == AetherViewTransitionPhase.Entering);
            done = controller.Advance(Step / 2f);
            s.EqualBool("vt.home.done", done);
            s.EqualBool("vt.home.completed", h1.IsCompleted);
            s.EqualBool("vt.home.notRunning", h1.IsRunning, false);
            s.EqualBool("vt.home.notTransitioning", controller.IsTransitioning, false);
            s.EqualBool("vt.home.notBusy", controller.IsBusy, false);
            s.EqualBool("vt.home.completionDone", h1.Completion.IsCompleted);
            s.EqualBool("vt.home.completionResult", h1.Completion.Result);
            s.EqualBool("vt.home.controllerCompletionDone", controller.Completion.IsCompleted);
            s.EqualBool("vt.home.activeHandleNull", controller.ActiveHandle == null);
            s.EqualString("vt.home.idleDescription", controller.AccessibleDescription, "View home");
            s.EqualString("vt.home.completedEvents", string.Join(",", events.ToArray()), "started,mounted,completed");
            s.EqualBool("vt.home.eventCompletedView", eventArgs[2].View == view1);
            s.EqualBool("vt.home.eventCompletedPhase", eventArgs[2].Phase == AetherViewTransitionPhase.Completed);
            s.Close("vt.home.opacityRestored", view1.style.opacity.value, 1.0, 1e-4);
            s.EqualBool("vt.home.childStillUntouched", Math.Abs(view1Label.style.opacity.value - 0.8f) < 1e-4f);
            s.EqualBool("vt.home.notAnimating", AetherMotion.IsAnimating(view1), false);
            s.EqualInt("vt.home.activeCountBack", AetherMotion.ActiveCount, activeBefore);

            int thenCount = 0;
            h1.Then(h => thenCount++);
            s.EqualInt("vt.home.thenImmediate", thenCount, 1);
            int finishedCount = 0;
            h1.Finished += h => finishedCount++;
            s.EqualInt("vt.home.finishedImmediate", finishedCount, 1);

            controller.Destroy();
            s.EqualBool("vt.lifecycle.destroyCurrentNull", controller.Current == null);
            s.EqualInt("vt.lifecycle.destroyContainerChildren", container.childCount, 0);
        }

        private static void TestOrderExitRenderEnter(AetherTestSuite s)
        {
            VisualElement container = new VisualElement();
            AetherViewTransitionOptions options = Manual();
            VisualElement view1 = new VisualElement();
            view1.style.opacity = 1f;
            AetherViewTransitionController controller = MountStable(container, options, "first", view1);
            s.EqualBool("vt.order.initialStable", controller.Current == view1 && controller.CurrentKey == "first");

            List<string> events = new List<string>();
            List<AetherViewTransitionEventArgs> args = new List<AetherViewTransitionEventArgs>();
            controller.TransitionStarted += e => { events.Add("started"); args.Add(e); };
            controller.ViewExited += e => { events.Add("exited"); args.Add(e); };
            controller.ViewMounted += e => { events.Add("mounted"); args.Add(e); };
            controller.TransitionCompleted += e => { events.Add("completed"); args.Add(e); };
            controller.CurrentChanged += v => events.Add(v == null ? "current:null" : "current:view");

            VisualElement view2 = new VisualElement();
            view2.style.opacity = 1f;
            int renderCall = 0;
            string previousKey = null;
            AetherViewTransitionHandle handle = controller.Go("second", ctx =>
            {
                renderCall++;
                previousKey = ctx.PreviousKey;
                return view2;
            });
            s.EqualBool("vt.order.startedPhaseExiting", handle.Phase == AetherViewTransitionPhase.Exiting);
            s.EqualString("vt.order.previousKey", handle.PreviousKey, "first");
            s.EqualInt("vt.order.renderNotCalledDuringExit", renderCall, 0);
            s.EqualBool("vt.order.currentStillOld", controller.Current == view1);
            s.EqualString("vt.order.currentKeyStillOld", controller.CurrentKey, "first");
            s.EqualBool("vt.order.oldStillMounted", view1.parent == container);
            s.EqualInt("vt.order.containerChildrenDuringExit", container.childCount, 1);
            s.EqualBool("vt.order.transitioning", controller.IsTransitioning);
            s.EqualString("vt.order.busyDescription", controller.AccessibleDescription, "Transitioning to second");
            s.EqualString("vt.order.eventsStart", string.Join(",", events.ToArray()), "started");

            controller.Advance(Step / 2f);
            s.Close("vt.order.exitMidOpacity", view1.style.opacity.value, 0.5, 1e-4);
            s.EqualInt("vt.order.renderStillNotCalled", renderCall, 0);
            s.EqualBool("vt.order.stillExiting", handle.Phase == AetherViewTransitionPhase.Exiting);
            s.EqualBool("vt.order.currentStillOldMid", controller.Current == view1);

            bool done = controller.Advance(Step / 2f);
            s.EqualBool("vt.order.notDoneAfterExit", done, false);
            s.EqualInt("vt.order.renderCalledAfterExit", renderCall, 1);
            s.EqualString("vt.order.contextPreviousKey", previousKey, "first");
            s.EqualBool("vt.order.oldRemoved", view1.parent == null);
            s.EqualBool("vt.order.newMounted", view2.parent == container);
            s.EqualInt("vt.order.containerChildrenAfterSwap", container.childCount, 1);
            s.EqualBool("vt.order.currentNew", controller.Current == view2);
            s.EqualString("vt.order.currentKeyNew", controller.CurrentKey, "second");
            s.EqualBool("vt.order.handleEntering", handle.Phase == AetherViewTransitionPhase.Entering);
            s.EqualString("vt.order.eventsAfterExit", string.Join(",", events.ToArray()), "started,current:null,exited,current:view,mounted");
            s.EqualString("vt.order.startedEventKey", args[0].Key, "second");
            s.EqualString("vt.order.startedEventPreviousKey", args[0].PreviousKey, "first");
            s.EqualBool("vt.order.startedEventPreviousView", args[0].PreviousView == view1);
            s.EqualBool("vt.order.exitedEventPreviousView", args[1].PreviousView == view1);
            s.EqualBool("vt.order.mountedEventView", args[2].View == view2);
            s.Close("vt.order.enterStartOpacity", view2.style.opacity.value, 0.0, 1e-4);

            controller.Advance(Step / 2f);
            s.Close("vt.order.enterMidOpacity", view2.style.opacity.value, 0.5, 1e-4);
            done = controller.Advance(Step / 2f);
            s.EqualBool("vt.order.doneAfterEnter", done);
            s.EqualBool("vt.order.handleCompleted", handle.IsCompleted);
            s.EqualString("vt.order.eventsFinal", string.Join(",", events.ToArray()), "started,current:null,exited,current:view,mounted,completed");
            s.EqualString("vt.order.descr", controller.AccessibleDescription, "View second");
            s.EqualInt("vt.order.containerChildrenFinal", container.childCount, 1);
            s.EqualBool("vt.order.newOnly", container[0] == view2);

            VisualElement view3 = new VisualElement();
            view3.style.opacity = 1f;
            events.Clear();
            AetherViewTransitionHandle handle3 = controller.Go("third", () => view3);
            s.EqualBool("vt.order.immediateFirstStep", handle3.Phase == AetherViewTransitionPhase.Exiting);
            bool complete = handle3.CompleteImmediately();
            s.EqualBool("vt.order.completeImmediatelyResult", complete);
            s.EqualBool("vt.order.completeImmediatelyDone", handle3.IsCompleted);
            s.EqualBool("vt.order.completeImmediatelyCurrent", controller.Current == view3);
            s.EqualBool("vt.order.completeImmediatelyOldGone", view2.parent == null);
            s.EqualInt("vt.order.completeImmediatelyChildren", container.childCount, 1);
            s.EqualString("vt.order.completeImmediatelyEvents", string.Join(",", events.ToArray()), "started,current:null,exited,current:view,mounted,completed");
            s.EqualBool("vt.order.completeImmediatelyNotTransitioning", controller.IsTransitioning, false);
            s.EqualBool("vt.order.completeImmediatelyIdleAgain", controller.CompleteImmediately());

            controller.Destroy();
        }

        private static void TestRapidSwitchLatestWins(AetherTestSuite s)
        {
            int activeBefore = AetherMotion.ActiveCount;

            // Rapid Go during exit: latest wins, old exit cancelled and restored then re-exited.
            VisualElement container = new VisualElement();
            VisualElement view0 = new VisualElement();
            view0.style.opacity = 1f;
            AetherViewTransitionController controller = MountStable(container, Manual(), "home", view0);
            List<string> events = new List<string>();
            controller.TransitionCancelled += e => events.Add("cancel:" + e.Key);
            controller.TransitionStarted += e => events.Add("start:" + e.Key);
            int renderACount = 0;
            VisualElement viewA = new VisualElement();
            AetherViewTransitionHandle handleA = controller.Go("A", () => { renderACount++; return viewA; });
            controller.Advance(40f);
            s.EqualBool("vt.rapid.exit.cancelledBefore", handleA.IsRunning);

            VisualElement viewB = new VisualElement();
            viewB.style.opacity = 1f;
            int renderBCount = 0;
            AetherViewTransitionHandle handleB = controller.Go("B", () => { renderBCount++; return viewB; });
            s.EqualBool("vt.rapid.exit.Acancelled", handleA.IsCancelled);
            s.EqualBool("vt.rapid.exit.AcancelReason", handleA.CancelReason == AetherViewTransitionCancelReason.Replaced);
            s.EqualBool("vt.rapid.exit.AcompletionDone", handleA.Completion.IsCompleted);
            s.EqualBool("vt.rapid.exit.AcompletionFalse", handleA.Completion.Result, false);
            s.EqualBool("vt.rapid.exit.Adone", handleA.IsDone);
            s.EqualBool("vt.rapid.exit.AnotCompleted", handleA.IsCompleted, false);
            s.EqualBool("vt.rapid.exit.AnotFaulted", handleA.IsFaulted, false);
            s.EqualInt("vt.rapid.exit.AneverRendered", renderACount, 0);
            s.EqualBool("vt.rapid.exit.Bexiting", handleB.Phase == AetherViewTransitionPhase.Exiting);
            s.EqualString("vt.rapid.exit.Bprevious", handleB.PreviousKey, "home");
            s.EqualBool("vt.rapid.exit.currentStillOld", controller.Current == view0);
            s.EqualBool("vt.rapid.exit.oldParent", view0.parent == container);
            s.EqualBool("vt.rapid.exit.Bactive", controller.ActiveHandle == handleB);
            s.EqualString("vt.rapid.exit.events", string.Join(",", events.ToArray()), "start:A,cancel:A,start:B");
            s.Close("vt.rapid.exit.oldRestoredOpacity", view0.style.opacity.value, 1f, 1e-4);

            controller.Advance(Step);
            s.EqualInt("vt.rapid.exit.Brendered", renderBCount, 1);
            s.EqualBool("vt.rapid.exit.viewBMounted", viewB.parent == container);
            s.EqualBool("vt.rapid.exit.oldRemoved", view0.parent == null);
            s.EqualBool("vt.rapid.exit.currentB", controller.Current == viewB);
            s.EqualBool("vt.rapid.exit.AbneverMounted", viewA.parent == null);
            controller.Advance(Step);
            s.EqualBool("vt.rapid.exit.Bcompleted", handleB.IsCompleted);
            s.EqualBool("vt.rapid.exit.AstillCancelled", handleA.IsCancelled);
            s.EqualString("vt.rapid.exit.Bkey", controller.CurrentKey, "B");
            s.EqualInt("vt.rapid.exit.children", container.childCount, 1);
            s.EqualInt("vt.rapid.exit.activeCount", AetherMotion.ActiveCount, activeBefore);
            controller.Destroy();

            // Rapid Go during async render: stale render resolves and is never mounted.
            VisualElement container2 = new VisualElement();
            VisualElement homeView = new VisualElement();
            homeView.style.opacity = 1f;
            AetherViewTransitionController controller2 = MountStable(container2, Manual(), "home", homeView);
            TaskCompletionSource<VisualElement> tcsA = new TaskCompletionSource<VisualElement>();
            CancellationToken tokenA = default(CancellationToken);
            int renderAsyncA = 0;
            AetherViewTransitionHandle asyncA = controller2.Go("A", ctx =>
            {
                renderAsyncA++;
                tokenA = ctx.CancellationToken;
                return tcsA.Task;
            });
            controller2.Advance(Step);
            s.EqualInt("vt.rapid.render.renderCalled", renderAsyncA, 1);
            s.EqualBool("vt.rapid.render.tokenLive", tokenA.IsCancellationRequested, false);
            s.EqualBool("vt.rapid.render.phaseRendering", asyncA.Phase == AetherViewTransitionPhase.Rendering);
            s.EqualBool("vt.rapid.render.oldGone", homeView.parent == null);
            s.EqualInt("vt.rapid.render.emptyWhileLoading", container2.childCount, 0);
            s.EqualBool("vt.rapid.render.currentNullWhileLoading", controller2.Current == null);
            s.EqualBool("vt.rapid.render.transitioningWhileLoading", controller2.IsTransitioning);
            s.EqualString("vt.rapid.render.loadingDescription", controller2.AccessibleDescription, "Transitioning to A");

            TaskCompletionSource<VisualElement> tcsB = new TaskCompletionSource<VisualElement>();
            CancellationToken tokenB = default(CancellationToken);
            string ctxBPrevious = null;
            AetherViewTransitionHandle asyncB = controller2.Go("B", ctx =>
            {
                tokenB = ctx.CancellationToken;
                ctxBPrevious = ctx.PreviousKey;
                return tcsB.Task;
            });
            s.EqualBool("vt.rapid.render.Acancelled", asyncA.IsCancelled);
            s.EqualBool("vt.rapid.render.tokenACancelled", tokenA.IsCancellationRequested);
            s.EqualBool("vt.rapid.render.AcompletionFalse", asyncA.Completion.IsCompleted && !asyncA.Completion.Result);
            s.EqualBool("vt.rapid.render.Brendering", asyncB.Phase == AetherViewTransitionPhase.Rendering);
            s.EqualBool("vt.rapid.render.tokenBLive", tokenB.IsCancellationRequested, false);
            s.EqualBool("vt.rapid.render.BpreviousNull", ctxBPrevious == null);
            s.EqualBool("vt.rapid.render.Bactive", controller2.ActiveHandle == asyncB);

            VisualElement staleA = new VisualElement();
            tcsA.SetResult(staleA);
            s.EqualBool("vt.rapid.render.staleNotMounted", staleA.parent == null);
            s.EqualInt("vt.rapid.render.containerStillEmpty", container2.childCount, 0);
            s.EqualBool("vt.rapid.render.currentStillNull", controller2.Current == null);
            s.EqualBool("vt.rapid.render.staleHandleCancelled", asyncA.IsCancelled);

            VisualElement viewB2 = new VisualElement();
            viewB2.style.opacity = 1f;
            tcsB.SetResult(viewB2);
            s.EqualBool("vt.rapid.render.newMounted", viewB2.parent == container2);
            s.EqualInt("vt.rapid.render.oneChild", container2.childCount, 1);
            s.EqualBool("vt.rapid.render.currentNew", controller2.Current == viewB2);
            s.EqualBool("vt.rapid.render.enterPhase", asyncB.Phase == AetherViewTransitionPhase.Entering);
            controller2.Advance(Step);
            s.EqualBool("vt.rapid.render.Bcompleted", asyncB.IsCompleted);
            s.EqualString("vt.rapid.render.currentKey", controller2.CurrentKey, "B");
            s.EqualInt("vt.rapid.render.activeCount", AetherMotion.ActiveCount, activeBefore);
            controller2.Destroy();

            // Latest wins across three consecutive renders (async -> async -> sync).
            VisualElement container3 = new VisualElement();
            VisualElement baseView = new VisualElement();
            baseView.style.opacity = 1f;
            AetherViewTransitionController controller3 = MountStable(container3, Manual(), "base", baseView);
            TaskCompletionSource<VisualElement> tcsC = new TaskCompletionSource<VisualElement>();
            CancellationToken tokenC = default(CancellationToken);
            AetherViewTransitionHandle cHandle = controller3.Go("C", ctx => { tokenC = ctx.CancellationToken; return tcsC.Task; });
            controller3.Advance(Step);
            TaskCompletionSource<VisualElement> tcsD = new TaskCompletionSource<VisualElement>();
            CancellationToken tokenD = default(CancellationToken);
            AetherViewTransitionHandle dHandle = controller3.Go("D", ctx => { tokenD = ctx.CancellationToken; return tcsD.Task; });
            VisualElement viewE = new VisualElement();
            viewE.style.opacity = 1f;
            AetherViewTransitionHandle eHandle = controller3.Go("E", () => viewE);
            s.EqualBool("vt.rapid.chain.Ccancelled", cHandle.IsCancelled);
            s.EqualBool("vt.rapid.chain.Dcancelled", dHandle.IsCancelled);
            s.EqualBool("vt.rapid.chain.tokenCCancelled", tokenC.IsCancellationRequested);
            s.EqualBool("vt.rapid.chain.tokenDCancelled", tokenD.IsCancellationRequested);
            s.EqualBool("vt.rapid.chain.Emounted", viewE.parent == container3);
            s.EqualBool("vt.rapid.chain.Ecurrent", controller3.Current == viewE);
            VisualElement staleC = new VisualElement();
            VisualElement staleD = new VisualElement();
            tcsC.SetResult(staleC);
            tcsD.SetResult(staleD);
            s.EqualBool("vt.rapid.chain.staleCNotMounted", staleC.parent == null);
            s.EqualBool("vt.rapid.chain.staleDNotMounted", staleD.parent == null);
            s.EqualInt("vt.rapid.chain.onlyE", container3.childCount, 1);
            s.EqualBool("vt.rapid.chain.onlyEChild", container3[0] == viewE);
            controller3.Advance(Step);
            s.EqualBool("vt.rapid.chain.Ecompleted", eHandle.IsCompleted);
            s.EqualInt("vt.rapid.chain.activeCount", AetherMotion.ActiveCount, activeBefore);
            controller3.Destroy();

            // Rapid Go during enter: previous enter cancelled, its view exits, latest mounts.
            VisualElement container4 = new VisualElement();
            VisualElement home4 = new VisualElement();
            home4.style.opacity = 1f;
            AetherViewTransitionController controller4 = MountStable(container4, Manual(), "home", home4);
            VisualElement viewA4 = new VisualElement();
            viewA4.style.opacity = 1f;
            AetherViewTransitionHandle a4 = controller4.Go("A", () => viewA4);
            controller4.Advance(Step);
            s.EqualBool("vt.rapid.enter.AmountingEntering", a4.Phase == AetherViewTransitionPhase.Entering && viewA4.parent == container4);
            controller4.Advance(30f);
            s.Check("vt.rapid.enter.AmidOpacity", viewA4.style.opacity.value < 1f && viewA4.style.opacity.value > 0f);
            VisualElement viewB4 = new VisualElement();
            viewB4.style.opacity = 1f;
            AetherViewTransitionHandle b4 = controller4.Go("B", () => viewB4);
            s.EqualBool("vt.rapid.enter.Acancelled", a4.IsCancelled);
            s.EqualBool("vt.rapid.enter.AcancelReason", a4.CancelReason == AetherViewTransitionCancelReason.Replaced);
            s.EqualBool("vt.rapid.enter.BexitingA", b4.Phase == AetherViewTransitionPhase.Exiting);
            s.EqualBool("vt.rapid.enter.currentAWhileExiting", controller4.Current == viewA4);
            s.Close("vt.rapid.enter.ArestoredOpacity", viewA4.style.opacity.value, 1f, 1e-4);
            controller4.Advance(Step);
            s.EqualBool("vt.rapid.enter.Aremoved", viewA4.parent == null);
            s.EqualBool("vt.rapid.enter.Bmounted", viewB4.parent == container4);
            s.EqualBool("vt.rapid.enter.Bcurrent", controller4.Current == viewB4);
            controller4.Advance(Step);
            s.EqualBool("vt.rapid.enter.Bcompleted", b4.IsCompleted);
            s.EqualInt("vt.rapid.enter.onlyB", container4.childCount, 1);
            s.EqualInt("vt.rapid.enter.activeCount", AetherMotion.ActiveCount, activeBefore);
            controller4.Destroy();
        }

        private static void TestCancelAndCompleteImmediately(AetherTestSuite s)
        {
            int activeBefore = AetherMotion.ActiveCount;

            // Cancel during exit restores the outgoing view.
            VisualElement container = new VisualElement();
            VisualElement view0 = new VisualElement();
            view0.style.opacity = 1f;
            AetherViewTransitionController controller = MountStable(container, Manual(), "home", view0);
            List<AetherViewTransitionEventArgs> cancelledArgs = new List<AetherViewTransitionEventArgs>();
            controller.TransitionCancelled += e => cancelledArgs.Add(e);
            int renderCount = 0;
            VisualElement nextView = new VisualElement();
            AetherViewTransitionHandle handle = controller.Go("next", () => { renderCount++; return nextView; });
            controller.Advance(40f);
            s.Check("vt.cancel.exit.midOpacity", view0.style.opacity.value < 1f);
            bool cancelled = controller.Cancel();
            s.EqualBool("vt.cancel.exit.returnedTrue", cancelled);
            s.EqualBool("vt.cancel.exit.handleCancelled", handle.IsCancelled);
            s.EqualBool("vt.cancel.exit.phase", handle.Phase == AetherViewTransitionPhase.Cancelled);
            s.EqualBool("vt.cancel.exit.reason", handle.CancelReason == AetherViewTransitionCancelReason.Cancelled);
            s.EqualBool("vt.cancel.exit.completionFalse", handle.Completion.IsCompleted && !handle.Completion.Result);
            s.EqualInt("vt.cancel.exit.noRender", renderCount, 0);
            s.EqualBool("vt.cancel.exit.currentOld", controller.Current == view0);
            s.EqualBool("vt.cancel.exit.parentStill", view0.parent == container);
            s.Close("vt.cancel.exit.oldRestored", view0.style.opacity.value, 1f, 1e-4);
            s.EqualBool("vt.cancel.exit.notTransitioning", controller.IsTransitioning, false);
            s.EqualString("vt.cancel.exit.description", controller.AccessibleDescription, "View home");
            s.EqualBool("vt.cancel.exit.secondCancelFalse", controller.Cancel(), false);
            s.EqualBool("vt.cancel.exit.handleCancelFalse", handle.Cancel(), false);
            s.EqualBool("vt.cancel.exit.advanceDone", controller.Advance(Step));
            s.EqualInt("vt.cancel.exit.eventCount", cancelledArgs.Count, 1);
            s.EqualBool("vt.cancel.exit.eventReason", cancelledArgs[0].CancelReason == AetherViewTransitionCancelReason.Cancelled);
            s.EqualBool("vt.cancel.exit.eventKey", string.Equals(cancelledArgs[0].Key, "next", StringComparison.Ordinal));
            s.EqualInt("vt.cancel.exit.noRenderAfterAdvance", renderCount, 0);

            // Cancel during async render cancels the token and leaves the container empty.
            VisualElement container2 = new VisualElement();
            VisualElement base2 = new VisualElement();
            base2.style.opacity = 1f;
            AetherViewTransitionController controller2 = MountStable(container2, Manual(), "home", base2);
            TaskCompletionSource<VisualElement> tcs = new TaskCompletionSource<VisualElement>();
            CancellationToken token = default(CancellationToken);
            AetherViewTransitionHandle asyncHandle = controller2.Go("slow", ctx =>
            {
                token = ctx.CancellationToken;
                return tcs.Task;
            });
            controller2.Advance(Step);
            s.EqualBool("vt.cancel.render.rendering", asyncHandle.Phase == AetherViewTransitionPhase.Rendering);
            s.EqualBool("vt.cancel.render.currentNull", controller2.Current == null);
            bool cancelledRender = controller2.Cancel();
            s.EqualBool("vt.cancel.render.cancelledTrue", cancelledRender);
            s.EqualBool("vt.cancel.render.handleCancelled", asyncHandle.IsCancelled);
            s.EqualBool("vt.cancel.render.tokenCancelled", token.IsCancellationRequested);
            s.EqualBool("vt.cancel.render.notTransitioning", controller2.IsTransitioning, false);
            s.EqualInt("vt.cancel.render.containerEmpty", container2.childCount, 0);
            VisualElement late = new VisualElement();
            tcs.SetResult(late);
            s.EqualBool("vt.cancel.render.lateNotMounted", late.parent == null);
            s.EqualInt("vt.cancel.render.containerStillEmpty", container2.childCount, 0);
            s.EqualBool("vt.cancel.render.currentStillNull", controller2.Current == null);
            s.EqualBool("vt.cancel.render.secondCancelFalse", controller2.Cancel(), false);

            // Cancel during enter restores the new view to its stable style and keeps it.
            VisualElement container3 = new VisualElement();
            VisualElement base3 = new VisualElement();
            base3.style.opacity = 1f;
            AetherViewTransitionController controller3 = MountStable(container3, Manual(), "home", base3);
            VisualElement entering = new VisualElement();
            entering.style.opacity = 1f;
            AetherViewTransitionHandle enterHandle = controller3.Go("next", () => entering);
            controller3.Advance(Step);
            s.EqualBool("vt.cancel.enter.entering", enterHandle.Phase == AetherViewTransitionPhase.Entering);
            controller3.Advance(30f);
            s.Check("vt.cancel.enter.midOpacity", entering.style.opacity.value < 1f);
            bool cancelledEnter = enterHandle.Cancel();
            s.EqualBool("vt.cancel.enter.handleCancelTrue", cancelledEnter);
            s.EqualBool("vt.cancel.enter.cancelled", enterHandle.IsCancelled);
            s.EqualBool("vt.cancel.enter.keptView", controller3.Current == entering);
            s.EqualBool("vt.cancel.enter.parentKept", entering.parent == container3);
            s.Close("vt.cancel.enter.restoredOpacity", entering.style.opacity.value, 1f, 1e-4);
            s.EqualBool("vt.cancel.enter.notTransitioning", controller3.IsTransitioning, false);
            s.EqualBool("vt.cancel.enter.notAnimating", AetherMotion.IsAnimating(entering), false);
            VisualElement afterCancel = new VisualElement();
            afterCancel.style.opacity = 1f;
            AetherViewTransitionHandle nextHandle = controller3.Go("after", () => afterCancel);
            controller3.Advance(Step);
            s.EqualBool("vt.cancel.enter.afterMounted", afterCancel.parent == container3);
            controller3.Advance(Step);
            s.EqualBool("vt.cancel.enter.afterCompleted", nextHandle.IsCompleted);
            s.EqualBool("vt.cancel.enter.previousRemoved", entering.parent == null);
            s.EqualInt("vt.cancel.enter.activeCount", AetherMotion.ActiveCount, activeBefore);

            // CompleteImmediately skips both phases for synchronous renders.
            VisualElement container4 = new VisualElement();
            VisualElement base4 = new VisualElement();
            base4.style.opacity = 1f;
            AetherViewTransitionController controller4 = MountStable(container4, Manual(), "home", base4);
            VisualElement skipped = new VisualElement();
            skipped.style.opacity = 1f;
            AetherViewTransitionHandle skipHandle = controller4.Go("skip", () => skipped);
            controller4.Advance(30f);
            bool immediateResult = skipHandle.CompleteImmediately();
            s.EqualBool("vt.complete.sync.result", immediateResult);
            s.EqualBool("vt.complete.sync.completed", skipHandle.IsCompleted);
            s.EqualBool("vt.complete.sync.current", controller4.Current == skipped);
            s.EqualBool("vt.complete.sync.oldRemoved", base4.parent == null);
            s.Close("vt.complete.sync.opacity", skipped.style.opacity.value, 1f, 1e-4);
            s.EqualBool("vt.complete.sync.notTransitioning", controller4.IsTransitioning, false);
            s.EqualBool("vt.complete.sync.idleTrue", controller4.CompleteImmediately());

            // CompleteImmediately cannot skip an async render, but finishes the enter afterwards.
            VisualElement container5 = new VisualElement();
            VisualElement base5 = new VisualElement();
            base5.style.opacity = 1f;
            AetherViewTransitionController controller5 = MountStable(container5, Manual(), "home", base5);
            TaskCompletionSource<VisualElement> tcs5 = new TaskCompletionSource<VisualElement>();
            AetherViewTransitionHandle async5 = controller5.Go("async", ctx => tcs5.Task);
            controller5.Advance(Step);
            s.EqualBool("vt.complete.async.pendingFalse", async5.CompleteImmediately(), false);
            s.EqualBool("vt.complete.async.stillRendering", async5.Phase == AetherViewTransitionPhase.Rendering);
            VisualElement asyncView = new VisualElement();
            asyncView.style.opacity = 1f;
            tcs5.SetResult(asyncView);
            s.EqualBool("vt.complete.async.entering", async5.Phase == AetherViewTransitionPhase.Entering);
            s.EqualBool("vt.complete.async.nowTrue", async5.CompleteImmediately());
            s.EqualBool("vt.complete.async.completed", async5.IsCompleted);
            s.EqualBool("vt.complete.async.current", controller5.Current == asyncView);
            s.Close("vt.complete.async.opacity", asyncView.style.opacity.value, 1f, 1e-4);
            s.EqualInt("vt.complete.activeCount", AetherMotion.ActiveCount, activeBefore);

            controller.Destroy();
            controller2.Destroy();
            controller3.Destroy();
            controller4.Destroy();
            controller5.Destroy();
        }

        private static void TestErrorCleanup(AetherTestSuite s)
        {
            int activeBefore = AetherMotion.ActiveCount;

            VisualElement container = new VisualElement();
            VisualElement baseView = new VisualElement();
            baseView.style.opacity = 1f;
            AetherViewTransitionController controller = MountStable(container, Manual(), "home", baseView);
            List<AetherViewTransitionEventArgs> failures = new List<AetherViewTransitionEventArgs>();
            controller.TransitionFailed += e => failures.Add(e);
            int thenResult = -1;
            AetherViewTransitionHandle handle = controller.Go("bad", () =>
            {
                throw new InvalidOperationException("boom");
            });
            handle.Then(h => thenResult = h.IsFaulted ? 1 : 0);
            controller.Advance(Step);
            s.EqualBool("vt.error.sync.faulted", handle.IsFaulted);
            s.EqualBool("vt.error.sync.phase", handle.Phase == AetherViewTransitionPhase.Failed);
            s.EqualBool("vt.error.sync.notCancelled", handle.IsCancelled, false);
            s.EqualBool("vt.error.sync.notCompleted", handle.IsCompleted, false);
            s.EqualBool("vt.error.sync.done", handle.IsDone);
            s.EqualBool("vt.error.sync.completionDone", handle.Completion.IsCompleted);
            s.EqualBool("vt.error.sync.completionFalse", handle.Completion.Result, false);
            s.EqualBool("vt.error.sync.errorPreserved", handle.Error != null && handle.Error.Message == "boom");
            s.EqualInt("vt.error.sync.thenInvoked", thenResult, 1);
            s.EqualBool("vt.error.sync.oldRemoved", baseView.parent == null);
            s.EqualBool("vt.error.sync.currentNull", controller.Current == null);
            s.EqualBool("vt.error.sync.keyNull", controller.CurrentKey == null);
            s.EqualInt("vt.error.sync.containerEmpty", container.childCount, 0);
            s.EqualBool("vt.error.sync.notTransitioning", controller.IsTransitioning, false);
            s.EqualString("vt.error.sync.description", controller.AccessibleDescription, "");
            s.EqualInt("vt.error.sync.failedEvents", failures.Count, 1);
            s.EqualBool("vt.error.sync.eventError", failures[0].Error != null && failures[0].Error.Message == "boom");
            s.EqualBool("vt.error.sync.eventPhase", failures[0].Phase == AetherViewTransitionPhase.Failed);
            s.EqualInt("vt.error.sync.activeCount", AetherMotion.ActiveCount, activeBefore);

            VisualElement recovery = new VisualElement();
            recovery.style.opacity = 1f;
            AetherViewTransitionHandle recoverHandle = controller.Go("recover", () => recovery);
            controller.Advance(Step);
            s.EqualBool("vt.error.sync.recovered", recoverHandle.IsCompleted && controller.Current == recovery);
            s.EqualInt("vt.error.sync.recoveredChildren", container.childCount, 1);
            controller.Destroy();

            // Null render result fails cleanly.
            VisualElement container2 = new VisualElement();
            AetherViewTransitionController controller2 = AetherViewTransition.Mount(container2, Manual());
            AetherViewTransitionHandle nullHandle = controller2.Go("null", () => null);
            s.EqualBool("vt.error.null.faulted", nullHandle.IsFaulted);
            s.EqualBool("vt.error.null.error", nullHandle.Error is InvalidOperationException);
            s.EqualInt("vt.error.null.containerEmpty", container2.childCount, 0);
            s.EqualBool("vt.error.null.currentNull", controller2.Current == null);
            s.EqualBool("vt.error.null.notTransitioning", controller2.IsTransitioning, false);
            controller2.Destroy();

            // Async render fault cleans up.
            VisualElement container3 = new VisualElement();
            AetherViewTransitionController controller3 = AetherViewTransition.Mount(container3, Manual());
            TaskCompletionSource<VisualElement> faultTcs = new TaskCompletionSource<VisualElement>();
            AetherViewTransitionHandle asyncFault = controller3.Go("afail", ctx => faultTcs.Task);
            s.EqualBool("vt.error.async.rendering", asyncFault.Phase == AetherViewTransitionPhase.Rendering);
            faultTcs.SetException(new InvalidOperationException("afail"));
            s.EqualBool("vt.error.async.faulted", asyncFault.IsFaulted);
            s.EqualBool("vt.error.async.errorMessage", asyncFault.Error != null && asyncFault.Error.Message == "afail");
            s.EqualBool("vt.error.async.notCancelled", asyncFault.IsCancelled, false);
            s.EqualBool("vt.error.async.completionFalse", asyncFault.Completion.IsCompleted && !asyncFault.Completion.Result);
            s.EqualInt("vt.error.async.containerEmpty", container3.childCount, 0);
            s.EqualBool("vt.error.async.currentNull", controller3.Current == null);
            s.EqualInt("vt.error.async.activeCount", AetherMotion.ActiveCount, activeBefore);
            controller3.Destroy();

            // Externally cancelled async task cancels the transition cleanly.
            VisualElement container4 = new VisualElement();
            AetherViewTransitionController controller4 = AetherViewTransition.Mount(container4, Manual());
            TaskCompletionSource<VisualElement> cancelTcs = new TaskCompletionSource<VisualElement>();
            AetherViewTransitionHandle externalCancel = controller4.Go("acancel", ctx => cancelTcs.Task);
            cancelTcs.SetCanceled();
            s.EqualBool("vt.error.external.cancelled", externalCancel.IsCancelled);
            s.EqualBool("vt.error.external.reason", externalCancel.CancelReason == AetherViewTransitionCancelReason.Cancelled);
            s.EqualBool("vt.error.external.notFaulted", externalCancel.IsFaulted, false);
            s.EqualInt("vt.error.external.containerEmpty", container4.childCount, 0);
            s.EqualBool("vt.error.external.notTransitioning", controller4.IsTransitioning, false);
            controller4.Destroy();

            // Cancel inside a synchronous render: returned node is discarded.
            VisualElement container5 = new VisualElement();
            AetherViewTransitionController controller5 = AetherViewTransition.Mount(container5, Manual());
            VisualElement selfCancelledView = new VisualElement();
            AetherViewTransitionHandle selfHandle = controller5.Go("self", ctx =>
            {
                controller5.Cancel();
                return selfCancelledView;
            });
            s.EqualBool("vt.error.selfcancel.cancelled", selfHandle.IsCancelled);
            s.EqualBool("vt.error.selfcancel.notFaulted", selfHandle.IsFaulted, false);
            s.EqualBool("vt.error.selfcancel.notMounted", selfCancelledView.parent == null);
            s.EqualInt("vt.error.selfcancel.containerEmpty", container5.childCount, 0);
            s.EqualBool("vt.error.selfcancel.currentNull", controller5.Current == null);
            controller5.Destroy();
        }

        private static void TestReducedMotion(AetherTestSuite s)
        {
            int activeBefore = AetherMotion.ActiveCount;
            AetherTheme theme = AetherTheme.Light();
            VisualElement container = new VisualElement();
            AetherViewTransitionOptions options = Manual().WithReducedMotion();
            AetherViewTransitionController controller = AetherViewTransition.Mount(container, options);
            List<string> events = new List<string>();
            controller.TransitionStarted += e => events.Add("started");
            controller.ViewExited += e => events.Add("exited");
            controller.ViewMounted += e => events.Add("mounted");
            controller.TransitionCompleted += e => events.Add("completed");

            VisualElement view1 = new VisualElement();
            AetherButton button = new AetherButton("Go", AetherButtonVariant.Primary, theme);
            ScrollView scroll = new ScrollView();
            scroll.Add(new VisualElement());
            view1.Add(button);
            view1.Add(scroll);
            AetherViewTransitionHandle h1 = controller.Go("home", () => view1);
            s.EqualBool("vt.reduced.flag", h1.WasReducedMotion);
            s.EqualBool("vt.reduced.completedSync", h1.IsCompleted);
            s.EqualBool("vt.reduced.doneSync", h1.IsDone);
            s.EqualBool("vt.reduced.notTransitioning", controller.IsTransitioning, false);
            s.EqualBool("vt.reduced.current", controller.Current == view1);
            s.EqualBool("vt.reduced.parent", view1.parent == container);
            s.EqualString("vt.reduced.events1", string.Join(",", events.ToArray()), "started,mounted,completed");
            s.EqualBool("vt.reduced.focusTarget", controller.LastFocusTarget == button);
            s.EqualBool("vt.reduced.scrollTarget", controller.LastScrollViewReset == scroll);
            s.EqualInt("vt.reduced.scrollOffset", (int)scroll.scrollOffset.y, 0);
            s.EqualInt("vt.reduced.activeCount1", AetherMotion.ActiveCount, activeBefore);
            s.EqualBool("vt.reduced.notAnimating", AetherMotion.IsAnimating(view1), false);
            s.EqualString("vt.reduced.description", controller.AccessibleDescription, "View home");

            VisualElement view2 = new VisualElement();
            events.Clear();
            AetherViewTransitionHandle h2 = controller.Go("details", () => view2);
            s.EqualBool("vt.reduced.completedSync2", h2.IsCompleted);
            s.EqualBool("vt.reduced.oldRemoved", view1.parent == null);
            s.EqualBool("vt.reduced.newParent", view2.parent == container);
            s.EqualBool("vt.reduced.current2", controller.Current == view2);
            s.EqualString("vt.reduced.events2", string.Join(",", events.ToArray()), "started,exited,mounted,completed");
            s.EqualInt("vt.reduced.children", container.childCount, 1);
            s.EqualInt("vt.reduced.activeCount2", AetherMotion.ActiveCount, activeBefore);
            controller.Destroy();

            AetherTheme reducedTheme = AetherTheme.Light().WithReducedMotion(true);
            VisualElement container2 = new VisualElement();
            AetherViewTransitionOptions themeOptions = Manual().WithTheme(reducedTheme);
            AetherViewTransitionController controller2 = AetherViewTransition.Mount(container2, themeOptions);
            VisualElement view3 = new VisualElement();
            AetherViewTransitionHandle h3 = controller2.Go("themed", () => view3);
            s.EqualBool("vt.reduced.themeFlag", h3.WasReducedMotion);
            s.EqualBool("vt.reduced.themeCompleted", h3.IsCompleted);
            s.EqualBool("vt.reduced.themeCurrent", controller2.Current == view3);
            s.EqualInt("vt.reduced.themeActiveCount", AetherMotion.ActiveCount, activeBefore);
            controller2.Destroy();

            VisualElement container3 = new VisualElement();
            AetherViewTransitionController defaultController = AetherViewTransition.Mount(container3);
            VisualElement detachedView = new VisualElement();
            AetherViewTransitionHandle detachedHandle = defaultController.Go("detached", () => detachedView);
            s.EqualBool("vt.reduced.detachedCompleted", detachedHandle.IsCompleted);
            s.EqualBool("vt.reduced.detachedCurrent", defaultController.Current == detachedView);
            s.EqualBool("vt.reduced.detachedParent", detachedView.parent == container3);
            s.EqualBool("vt.reduced.detachedNotTransitioning", defaultController.IsTransitioning, false);
            s.EqualInt("vt.reduced.detachedActiveCount", AetherMotion.ActiveCount, activeBefore);
            defaultController.Destroy();
        }

        private static void TestMotionIsolationAndShell(AetherTestSuite s)
        {
            int activeBefore = AetherMotion.ActiveCount;
            AetherTheme theme = AetherTheme.Light().WithContainerMode(AetherContainerMode.On);
            VisualElement root = new VisualElement();
            AetherTopbar topbar = new AetherTopbar(theme);
            topbar.AddItem("Aether");
            AetherSidebar sidebar = new AetherSidebar(theme);
            sidebar.AddItem("Home");
            AetherBottombar bottombar = new AetherBottombar(theme);
            bottombar.AddItem("Status");
            VisualElement container = new VisualElement();
            root.Add(topbar);
            root.Add(container);
            root.Add(sidebar);
            root.Add(bottombar);

            Color topbarFill = topbar.style.backgroundColor.value;
            int topbarChildren = topbar.childCount;
            Color sidebarFill = sidebar.style.backgroundColor.value;
            int sidebarChildren = sidebar.childCount;
            Color containerBackground = container.style.backgroundColor.value;
            StyleKeyword containerOpacityKeyword = container.style.opacity.keyword;
            StyleTranslate containerTranslate = container.style.translate;
            float topbarOpacity = topbar.style.opacity.value;

            VisualElement view1 = new VisualElement();
            view1.style.opacity = 1f;
            Label label = new Label("Child label");
            label.style.opacity = 0.7f;
            label.style.translate = new Translate(0f, 3f);
            VisualElement box = new VisualElement();
            box.style.scale = new Scale(new Vector2(0.8f, 0.8f));
            box.style.height = 30f;
            view1.Add(label);
            view1.Add(box);

            AetherViewTransitionController controller = AetherViewTransition.Mount(container, Manual());
            controller.Go("home", () => view1);
            controller.Advance(Step / 2f);
            s.Check("vt.isolation.viewAnimated", view1.style.opacity.value < 1f);
            s.EqualFloat("vt.isolation.labelOpacity", label.style.opacity.value, 0.7f);
            s.EqualFloat("vt.isolation.labelTranslateY", label.style.translate.value.y.value, 3f);
            s.EqualFloat("vt.isolation.boxScale", box.style.scale.value.value.x, 0.8f);
            s.EqualFloat("vt.isolation.boxHeight", box.style.height.value.value, 30f);
            s.EqualInt("vt.isolation.containerChildren", container.childCount, 1);
            s.EqualBool("vt.isolation.noSurfaceWash", container.Q("aether-surface-wash") == null);
            s.EqualBool("vt.isolation.containerBgUnchanged", container.style.backgroundColor.value == containerBackground);
            s.EqualBool("vt.isolation.containerOpacityUnchanged", container.style.opacity.keyword == containerOpacityKeyword);
            s.EqualBool("vt.isolation.containerTranslateUnchanged", container.style.translate.keyword == containerTranslate.keyword && container.style.translate.value.x.value == containerTranslate.value.x.value && container.style.translate.value.y.value == containerTranslate.value.y.value);
            s.EqualBool("vt.isolation.topbarFillUnchanged", topbar.style.backgroundColor.value == topbarFill);
            s.EqualInt("vt.isolation.topbarChildren", topbar.childCount, topbarChildren);
            s.EqualFloat("vt.isolation.topbarOpacity", topbar.style.opacity.value, topbarOpacity);
            s.EqualBool("vt.isolation.sidebarFillUnchanged", sidebar.style.backgroundColor.value == sidebarFill);
            s.EqualInt("vt.isolation.sidebarChildren", sidebar.childCount, sidebarChildren);
            s.EqualInt("vt.isolation.rootChildren", root.childCount, 4);
            s.EqualBool("vt.isolation.topbarParent", topbar.parent == root);
            s.EqualBool("vt.isolation.sidebarParent", sidebar.parent == root);
            s.EqualBool("vt.isolation.bottombarParent", bottombar.parent == root);

            controller.Advance(Step / 2f);
            s.Close("vt.isolation.viewRestored", view1.style.opacity.value, 1f, 1e-4);
            s.EqualFloat("vt.isolation.labelAfter", label.style.opacity.value, 0.7f);
            s.EqualFloat("vt.isolation.boxAfter", box.style.height.value.value, 30f);

            VisualElement view2 = new VisualElement();
            view2.style.opacity = 1f;
            Label label2 = new Label("Details");
            label2.style.opacity = 0.6f;
            view2.Add(label2);
            controller.Go("details", () => view2);
            controller.Advance(Step / 2f);
            s.Check("vt.isolation.exitAnimated", view1.style.opacity.value < 1f);
            s.EqualFloat("vt.isolation.exitLabelUntouched", label.style.opacity.value, 0.7f);
            s.EqualBool("vt.isolation.exitTopbarUnchanged", topbar.style.backgroundColor.value == topbarFill);
            s.EqualInt("vt.isolation.exitRootChildren", root.childCount, 4);
            controller.Advance(Step / 2f);
            s.EqualBool("vt.isolation.oldRemoved", view1.parent == null);
            s.EqualBool("vt.isolation.newMounted", view2.parent == container);
            s.Close("vt.isolation.enterLabelRootStart", label2.style.opacity.value, 0.6f, 1e-4);
            s.EqualInt("vt.isolation.enterContainerChildren", container.childCount, 1);
            s.EqualBool("vt.isolation.enterTopbarUnchanged", topbar.style.backgroundColor.value == topbarFill);
            s.EqualBool("vt.isolation.enterSidebarUnchanged", sidebar.style.backgroundColor.value == sidebarFill);
            s.EqualBool("vt.isolation.enterContainerBg", container.style.backgroundColor.value == containerBackground);
            controller.Advance(Step / 2f);
            controller.Advance(Step / 2f);
            s.EqualBool("vt.isolation.completed", controller.Current == view2 && !controller.IsTransitioning);
            s.EqualBool("vt.isolation.finalTopbarParent", topbar.parent == root);
            s.EqualBool("vt.isolation.finalSidebarParent", sidebar.parent == root);
            s.EqualBool("vt.isolation.finalRootChildren", root.childCount == 4);
            s.EqualBool("vt.isolation.finalContainerChildren", container.childCount == 1 && container[0] == view2);
            s.EqualInt("vt.isolation.finalActiveCount", AetherMotion.ActiveCount, activeBefore);
            controller.Destroy();
        }

        private static void TestFocusAndScroll(AetherTestSuite s)
        {
            AetherTheme theme = AetherTheme.Light();
            VisualElement container = new VisualElement();
            VisualElement focusView = new VisualElement();
            Label title = new Label("Title");
            VisualElement wrapper = new VisualElement();
            AetherButton first = new AetherButton("First", AetherButtonVariant.Primary, theme);
            AetherButton second = new AetherButton("Second", AetherButtonVariant.Secondary, theme);
            wrapper.Add(first);
            wrapper.Add(second);
            focusView.Add(title);
            focusView.Add(wrapper);
            VisualElement previousContainerFocus = null;
            AetherViewTransitionController controller = AetherViewTransition.Mount(container, Manual());
            controller.FocusMoved += v => previousContainerFocus = v;
            controller.Go("focus", () => focusView);
            controller.Advance(Step);
            s.EqualBool("vt.focus.firstTarget", controller.LastFocusTarget == first);
            s.EqualBool("vt.focus.firstMovedEvent", previousContainerFocus == first);
            s.EqualBool("vt.focus.containerNotFocusable", container.focusable, false);
            s.EqualInt("vt.focus.orderFirstTab", first.tabIndex, 0);
            s.EqualInt("vt.focus.orderSecondTab", second.tabIndex, 0);
            s.EqualInt("vt.focus.viewChildOrder", focusView.childCount, 2);
            s.EqualBool("vt.focus.viewOrderTitle", focusView[0] == title);

            VisualElement emptyView = new VisualElement();
            emptyView.Add(new Label("No focusable"));
            controller.Go("empty", () => emptyView);
            controller.Advance(Step);
            s.EqualBool("vt.focus.emptyMounted", emptyView.parent == container);
            s.EqualBool("vt.focus.fallbackContainer", controller.LastFocusTarget == container);
            s.EqualBool("vt.focus.fallbackMovedEvent", previousContainerFocus == container);
            s.EqualBool("vt.focus.containerNowFocusable", container.focusable);
            s.EqualInt("vt.focus.containerTabIndex", container.tabIndex, -1);
            controller.Destroy();
            s.EqualBool("vt.focus.destroyRestoresFocusable", container.focusable, false);
            s.EqualInt("vt.focus.destroyRestoresTabIndex", container.tabIndex, 0);

            VisualElement container2 = new VisualElement();
            AetherViewTransitionController noneController = AetherViewTransition.Mount(
                container2,
                Manual().WithFocus(AetherViewTransitionFocusMode.None));
            VisualElement noneView = new VisualElement();
            AetherButton noneButton = new AetherButton("None", AetherButtonVariant.Primary, theme);
            noneView.Add(noneButton);
            int noneFocusEvents = 0;
            noneController.FocusMoved += v => noneFocusEvents++;
            noneController.Go("none", () => noneView);
            noneController.Advance(Step);
            s.EqualBool("vt.focus.noneNoTarget", noneController.LastFocusTarget == null);
            s.EqualInt("vt.focus.noneNoEvents", noneFocusEvents, 0);
            s.EqualBool("vt.focus.noneContainerUntouched", container2.focusable, false);
            noneController.Destroy();

            VisualElement container3 = new VisualElement();
            container3.focusable = true;
            container3.tabIndex = 7;
            AetherViewTransitionController containerController = AetherViewTransition.Mount(
                container3,
                Manual().WithFocus(AetherViewTransitionFocusMode.Container));
            VisualElement containerFocusView = new VisualElement();
            containerFocusView.Add(new AetherButton("Focus", AetherButtonVariant.Primary, theme));
            containerController.Go("cf", () => containerFocusView);
            containerController.Advance(Step);
            s.EqualBool("vt.focus.containerModeTarget", containerController.LastFocusTarget == container3);
            s.EqualBool("vt.focus.containerModeTabPreserved", container3.tabIndex == 7 && container3.focusable);
            containerController.Destroy();
            s.EqualBool("vt.focus.containerModeAfterDestroyFocusable", container3.focusable);
            s.EqualInt("vt.focus.containerModeAfterDestroyTab", container3.tabIndex, 7);

            VisualElement container4 = new VisualElement();
            VisualElement customView = new VisualElement();
            AetherButton customFirst = new AetherButton("Custom1", AetherButtonVariant.Primary, theme);
            AetherButton customSecond = new AetherButton("Custom2", AetherButtonVariant.Secondary, theme);
            customView.Add(customFirst);
            customView.Add(customSecond);
            AetherViewTransitionOptions customOptions = Manual().WithFocusResolver(v => customSecond);
            AetherViewTransitionController customController = AetherViewTransition.Mount(container4, customOptions);
            customController.Go("custom", () => customView);
            customController.Advance(Step);
            s.EqualBool("vt.focus.customTarget", customController.LastFocusTarget == customSecond);
            s.EqualBool("vt.focus.customMode", customController.Options.FocusMode == AetherViewTransitionFocusMode.Custom);
            customController.Destroy();

            VisualElement container5 = new VisualElement();
            AetherViewTransitionOptions nullResolveOptions = Manual().WithFocusResolver(v => null);
            nullResolveOptions.FocusFallbackToContainer = false;
            AetherViewTransitionController nullResolveController = AetherViewTransition.Mount(container5, nullResolveOptions);
            nullResolveController.Go("nullresolve", () => new VisualElement());
            nullResolveController.Advance(Step);
            s.EqualBool("vt.focus.customNullNoFallback", nullResolveController.LastFocusTarget == null);
            nullResolveController.Destroy();

            VisualElement container6 = new VisualElement();
            VisualElement scrollViewRoot = new VisualElement();
            ScrollView scroll = new ScrollView();
            scroll.Add(new VisualElement());
            scrollViewRoot.Add(scroll);
            AetherViewTransitionController scrollController = AetherViewTransition.Mount(container6, Manual());
            scrollController.Go("scroll", () => scrollViewRoot);
            scrollController.Advance(Step);
            s.EqualBool("vt.scroll.found", scrollController.LastScrollViewReset == scroll);
            s.EqualFloat("vt.scroll.offsetX", scroll.scrollOffset.x, 0f);
            s.EqualFloat("vt.scroll.offsetY", scroll.scrollOffset.y, 0f);

            VisualElement container7 = new VisualElement();
            AetherViewTransitionController noScrollController = AetherViewTransition.Mount(
                container7,
                Manual().WithResetScroll(false));
            ScrollView scrollNoReset = new ScrollView();
            scrollNoReset.Add(new VisualElement());
            VisualElement noResetView = new VisualElement();
            noResetView.Add(scrollNoReset);
            noScrollController.Go("nos", () => noResetView);
            noScrollController.Advance(Step);
            s.EqualBool("vt.scroll.disabledNoTarget", noScrollController.LastScrollViewReset == null);
            noScrollController.Destroy();

            VisualElement container8 = new VisualElement();
            AetherViewTransitionController rootScrollController = AetherViewTransition.Mount(container8, Manual());
            ScrollView rootScroll = new ScrollView();
            rootScroll.Add(new VisualElement());
            rootScrollController.Go("rootscroll", () => rootScroll);
            rootScrollController.Advance(Step);
            s.EqualBool("vt.scroll.rootFound", rootScrollController.LastScrollViewReset == rootScroll);
            rootScrollController.Destroy();

            VisualElement container9 = new VisualElement();
            AetherViewTransitionOptions reducedFocusOptions = Manual().WithReducedMotion();
            AetherViewTransitionController reducedFocusController = AetherViewTransition.Mount(container9, reducedFocusOptions);
            VisualElement reducedView = new VisualElement();
            AetherButton reducedButton = new AetherButton("Reduced", AetherButtonVariant.Primary, theme);
            ScrollView reducedScroll = new ScrollView();
            reducedScroll.Add(new VisualElement());
            reducedView.Add(reducedButton);
            reducedView.Add(reducedScroll);
            AetherViewTransitionHandle reducedHandle = reducedFocusController.Go("reduced", () => reducedView);
            s.EqualBool("vt.focus.reduced.completed", reducedHandle.IsCompleted);
            s.EqualBool("vt.focus.reduced.target", reducedFocusController.LastFocusTarget == reducedButton);
            s.EqualBool("vt.focus.reduced.scroll", reducedFocusController.LastScrollViewReset == reducedScroll);
            reducedFocusController.Destroy();

            controller.Destroy();
            scrollController.Destroy();
        }

        private static void TestKeepAliveMarkersAndRestore(AetherTestSuite s)
        {
            int activeBefore = AetherMotion.ActiveCount;
            AetherTheme theme = AetherTheme.Light();
            VisualElement container = new VisualElement();
            KeepAliveProbe probe = CreateProbe("editor", theme);
            probe.Tick();
            StyleKeyword probeOpacityBefore = probe.style.opacity.keyword;
            int clickCount = 0;
            probe.Button.Clicked += b => clickCount++;
            s.EqualInt("vt.ka.probe.counterBefore", probe.Counter, 3);

            KeepAliveProbe namedProbe = new KeepAliveProbe(theme);
            namedProbe.name = "named-panel";
            namedProbe.KeepAlive = true;
            namedProbe.KeepAliveKey = "";
            namedProbe.Tick();

            AetherButton keepButton = new AetherButton("Keep", AetherButtonVariant.Primary, theme);
            keepButton.KeepAlive = true;
            keepButton.KeepAliveKey = "button";
            StyleLength buttonHeightBefore = keepButton.style.height;
            int keepButtonClicks = 0;
            keepButton.Clicked += b => keepButtonClicks++;

            VisualElement view1 = new VisualElement();
            VisualElement wrapper1 = new VisualElement();
            wrapper1.Add(new Label("before"));
            wrapper1.Add(probe);
            wrapper1.Add(new Label("after"));
            view1.Add(wrapper1);
            view1.Add(namedProbe);
            view1.Add(keepButton);

            AetherViewTransitionController controller = AetherViewTransition.Mount(container, Manual());
            controller.Go("home", () => view1);
            controller.Advance(Step);
            s.EqualInt("vt.ka.home.cacheEmpty", controller.KeepAliveCount, 0);

            VisualElement view2 = new VisualElement();
            VisualElement wrapper2 = new VisualElement();
            AetherKeepAliveSlot slotEditor = new AetherKeepAliveSlot("editor");
            wrapper2.Add(new Label("pre"));
            wrapper2.Add(slotEditor);
            wrapper2.Add(new Label("post"));
            view2.Add(wrapper2);
            AetherCard placeholder = new AetherCard("placeholder", theme);
            placeholder.KeepAlive = true;
            placeholder.KeepAliveKey = "named-panel";
            view2.Add(placeholder);
            AetherKeepAliveSlot slotButton = new AetherKeepAliveSlot("button");
            view2.Add(slotButton);

            bool ctxHasEditor = false;
            bool ctxTryEditor = false;
            VisualElement ctxEditor = null;
            bool ctxCancelled = true;
            string ctxKey = null;
            string ctxPrevious = null;
            VisualElement ctxContainer = null;
            List<string> ctxKeys = null;
            int renderCalls = 0;
            AetherViewTransitionHandle h2 = controller.Go("details", ctx =>
            {
                renderCalls++;
                ctxKey = ctx.Key;
                ctxPrevious = ctx.PreviousKey;
                ctxContainer = ctx.Container;
                ctxCancelled = ctx.IsCancelled;
                ctxKeys = new List<string>(ctx.KeepAliveKeys);
                ctxHasEditor = ctx.HasKeepAlive("editor");
                ctxTryEditor = ctx.TryGetKeepAlive("editor", out ctxEditor);
                return view2;
            });
            s.EqualInt("vt.ka.renderNotBeforeExit", renderCalls, 0);
            controller.Advance(Step / 2f);
            s.EqualInt("vt.ka.renderStillNotBeforeExit", renderCalls, 0);
            s.EqualBool("vt.ka.collectedDuringExit", controller.KeepAliveCount == 3 && probe.parent == null && namedProbe.parent == null && keepButton.parent == null);
            controller.Advance(Step / 2f);
            s.EqualInt("vt.ka.renderCalled", renderCalls, 1);
            s.EqualString("vt.ka.ctxKey", ctxKey, "details");
            s.EqualString("vt.ka.ctxPrevious", ctxPrevious, "home");
            s.EqualBool("vt.ka.ctxContainer", ctxContainer == container);
            s.EqualBool("vt.ka.ctxCancelled", ctxCancelled, false);
            s.EqualBool("vt.ka.ctxHasEditor", ctxHasEditor);
            s.EqualBool("vt.ka.ctxTryEditor", ctxTryEditor);
            s.EqualBool("vt.ka.ctxEditorSame", ctxEditor == probe);
            s.Check("vt.ka.ctxKeysEditor", ContainsKey(ctxKeys, "editor"));
            s.Check("vt.ka.ctxKeysNamed", ContainsKey(ctxKeys, "named-panel"));
            s.Check("vt.ka.ctxKeysButton", ContainsKey(ctxKeys, "button"));

            s.EqualBool("vt.ka.slotEditorReplaced", slotEditor.parent == null);
            s.EqualInt("vt.ka.wrapper2Children", wrapper2.childCount, 3);
            s.EqualBool("vt.ka.wrapper2First", ((Label)wrapper2[0]).text == "pre");
            s.EqualBool("vt.ka.wrapper2MiddleProbe", wrapper2[1] == probe);
            s.EqualBool("vt.ka.wrapper2Last", ((Label)wrapper2[2]).text == "post");
            s.EqualBool("vt.ka.probeParent", probe.parent == wrapper2);
            s.EqualBool("vt.ka.placeholderReplaced", placeholder.parent == null);
            s.EqualBool("vt.ka.namedProbeParent", namedProbe.parent == view2);
            s.EqualBool("vt.ka.slotButtonReplaced", keepButton.parent == view2 && slotButton.parent == null);
            s.EqualInt("vt.ka.view2Children", view2.childCount, 3);
            s.EqualBool("vt.ka.cacheConsumed", controller.KeepAliveCount == 0 && controller.KeepAliveKeys.Count == 0);

            s.EqualInt("vt.ka.probe.counterAfter", probe.Counter, 3);
            s.EqualBool("vt.ka.probe.switchKept", probe.Switch.IsChecked);
            s.EqualString("vt.ka.probe.fieldKept", probe.Field.Value, "draft");
            s.EqualBool("vt.ka.probe.buttonKept", probe.Button.parent == probe);
            s.EqualInt("vt.ka.probe.clicksBefore", clickCount, 0);
            probe.Button.PerformClick();
            s.EqualInt("vt.ka.probe.clicksAfter", clickCount, 1);
            s.EqualInt("vt.ka.namedProbe.counter", namedProbe.Counter, 1);
            s.EqualString("vt.ka.keepButton.text", keepButton.Text, "Keep");
            s.EqualBool("vt.ka.keepButton.heightPreserved", keepButton.style.height.keyword == buttonHeightBefore.keyword && Math.Abs(keepButton.style.height.value.value - buttonHeightBefore.value.value) < 1e-4f);
            keepButton.PerformClick();
            s.EqualInt("vt.ka.keepButton.clicks", keepButtonClicks, 1);
            s.EqualBool("vt.ka.keepButton.markerKept", keepButton.KeepAlive && keepButton.KeepAliveKey == "button");
            s.EqualBool("vt.ka.probe.markerKept", probe.KeepAlive && probe.KeepAliveKey == "editor");
            s.EqualBool("vt.ka.oldViewRemoved", view1.parent == null);
            s.EqualBool("vt.ka.currentView2", controller.Current == view2);
            s.EqualInt("vt.ka.containerChildren", container.childCount, 1);
            s.EqualBool("vt.ka.probeNotAnimated", AetherMotion.IsAnimating(probe), false);
            s.EqualBool("vt.ka.probeOpacityPreserved", probe.style.opacity.keyword == probeOpacityBefore);
            s.EqualBool("vt.ka.handleEntering", h2.Phase == AetherViewTransitionPhase.Entering);

            controller.Advance(Step / 2f);
            controller.Advance(Step / 2f);
            s.EqualBool("vt.ka.completed", h2.IsCompleted);
            s.EqualInt("vt.ka.activeCount", AetherMotion.ActiveCount, activeBefore);
            controller.Destroy();

            // KeepAlive can be disabled per controller; marked elements are recreated normally.
            VisualElement container2 = new VisualElement();
            AetherViewTransitionController disabled = AetherViewTransition.Mount(container2, Manual().WithKeepAlive(false));
            KeepAliveProbe disabledProbe = CreateProbe("editor", theme);
            VisualElement disabledView1 = new VisualElement();
            disabledView1.Add(disabledProbe);
            disabled.Go("home", () => disabledView1);
            disabled.Advance(Step);
            VisualElement disabledView2 = new VisualElement();
            AetherKeepAliveSlot disabledSlot = new AetherKeepAliveSlot("editor");
            disabledView2.Add(disabledSlot);
            disabled.Go("details", () => disabledView2);
            disabled.Advance(Step);
            s.EqualBool("vt.ka.disabled.cacheEmpty", disabled.KeepAliveCount == 0);
            s.EqualBool("vt.ka.disabled.slotStays", disabledSlot.parent == disabledView2);
            s.EqualBool("vt.ka.disabled.oldViewRemoved", disabledView1.parent == null && !IsSelfOrDescendant(container2, disabledProbe));
            s.EqualBool("vt.ka.disabled.slotNotOld", !ReferenceEquals(disabledSlot, disabledProbe));
            disabled.Advance(Step);
            disabled.Destroy();
        }

        private static void TestKeepAliveSlotsNotCached(AetherTestSuite s)
        {
            AetherTheme theme = AetherTheme.Light();
            VisualElement container = new VisualElement();
            AetherViewTransitionController controller = AetherViewTransition.Mount(container, Manual());
            VisualElement view1 = new VisualElement();
            view1.Add(new Label("plain"));
            controller.Go("v1", () => view1);
            controller.Advance(Step);

            VisualElement view2 = new VisualElement();
            AetherKeepAliveSlot emptySlot = new AetherKeepAliveSlot("editor");
            view2.Add(emptySlot);
            controller.Go("v2", () => view2);
            controller.Advance(Step);
            s.EqualBool("vt.kas.emptyMounted", view2.parent == container && controller.Current == view2);
            s.EqualBool("vt.kas.emptySlotStays", emptySlot.parent == view2);
            s.EqualBool("vt.kas.emptyNotCached", controller.KeepAliveCount == 0 && !controller.HasKeepAlive("editor"));
            controller.Advance(Step);

            KeepAliveProbe realProbe = CreateProbe("editor", theme);
            realProbe.Tick();
            VisualElement view3 = new VisualElement();
            view3.Add(realProbe);
            int renderCalls = 0;
            string[] seenKeys = null;
            controller.Go("v3", ctx =>
            {
                renderCalls++;
                seenKeys = new string[ctx.KeepAliveKeys.Count];
                for (int i = 0; i < seenKeys.Length; i++)
                {
                    seenKeys[i] = ctx.KeepAliveKeys[i];
                }
                return view3;
            });
            controller.Advance(Step / 2f);
            s.EqualBool("vt.kas.exitSlotNotCollected", controller.KeepAliveCount == 0 && !controller.HasKeepAlive("editor"));
            s.EqualBool("vt.kas.exitSlotStillInOldView", emptySlot.parent == view2 && emptySlot.parent != container);
            s.EqualInt("vt.kas.renderNotBeforeExit", renderCalls, 0);
            controller.Advance(Step / 2f);
            s.EqualInt("vt.kas.renderCalled", renderCalls, 1);
            s.Check("vt.kas.ctxNoSlotKey", seenKeys != null && seenKeys.Length == 0);
            s.EqualBool("vt.kas.realProbeMounted", realProbe.parent == view3 && view3.childCount == 1 && view3[0] == realProbe);
            s.EqualBool("vt.kas.realProbeNotReplaced", realProbe.Counter == 3 && realProbe.KeepAlive && realProbe.KeepAliveKey == "editor");
            s.EqualBool("vt.kas.emptySlotDetachedWithOldView", view2.parent == null && !IsSelfOrDescendant(container, emptySlot));
            s.EqualBool("vt.kas.noSlotCacheAfterMount", controller.KeepAliveCount == 0 && !controller.HasKeepAlive("editor"));
            s.EqualBool("vt.kas.currentRealView", controller.Current == view3 && controller.CurrentKey == "v3");
            controller.Advance(Step);
            s.EqualBool("vt.kas.completed", !controller.IsTransitioning);

            VisualElement view4 = new VisualElement();
            AetherKeepAliveSlot realSlot = new AetherKeepAliveSlot("editor");
            view4.Add(realSlot);
            controller.Go("v4", () => view4);
            controller.Advance(Step);
            s.EqualBool("vt.kas.realStillRestorable", realSlot.parent == null && realProbe.parent == view4 && realProbe.Counter == 3);
            s.EqualBool("vt.kas.realCacheConsumed", controller.KeepAliveCount == 0 && !controller.HasKeepAlive("editor"));
            controller.Advance(Step);
            controller.Destroy();
        }

        private static void TestKeepAliveCacheLifecycle(AetherTestSuite s)
        {
            int activeBefore = AetherMotion.ActiveCount;
            AetherTheme theme = AetherTheme.Light();
            VisualElement container = new VisualElement();
            KeepAliveProbe probeA = CreateProbe("a", theme);
            probeA.Tick();
            KeepAliveProbe probeB = CreateProbe("b", theme);
            probeB.Tick();
            probeB.Tick();

            VisualElement view1 = new VisualElement();
            VisualElement wrapper1 = new VisualElement();
            wrapper1.Add(probeA);
            wrapper1.Add(new Label("middle"));
            wrapper1.Add(probeB);
            view1.Add(wrapper1);
            AetherViewTransitionController controller = AetherViewTransition.Mount(container, Manual());
            controller.Go("v1", () => view1);
            controller.Advance(Step);

            // Both keys restored in reversed slot order; references and states remain isolated.
            VisualElement view2 = new VisualElement();
            VisualElement wrapper2 = new VisualElement();
            AetherKeepAliveSlot slotB = new AetherKeepAliveSlot("b");
            AetherKeepAliveSlot slotA = new AetherKeepAliveSlot("a");
            wrapper2.Add(slotB);
            wrapper2.Add(new Label("mid"));
            wrapper2.Add(slotA);
            view2.Add(wrapper2);
            controller.Go("v2", () => view2);
            controller.Advance(Step);
            s.EqualInt("vt.kac.reverse.children", wrapper2.childCount, 3);
            s.EqualBool("vt.kac.reverse.probeB", wrapper2[0] == probeB && wrapper2[2] == probeA);
            s.EqualBool("vt.kac.reverse.probeBState", probeB.Counter == 4 && probeB.Switch.IsChecked && probeB.Field.Value == "draft");
            s.EqualBool("vt.kac.reverse.probeAState", probeA.Counter == 3 && probeA.Switch.IsChecked && probeA.Field.Value == "draft");
            s.EqualBool("vt.kac.reverse.cacheEmpty", controller.KeepAliveCount == 0);
            controller.Advance(Step);

            // New view without matching slots: cached detached, not destroyed; later restored.
            VisualElement view3 = new VisualElement();
            view3.Add(new Label("plain"));
            controller.Go("v3", () => view3);
            controller.Advance(Step);
            s.EqualBool("vt.kac.cache.retained", controller.KeepAliveCount == 2 && controller.HasKeepAlive("a") && controller.HasKeepAlive("b"));
            s.EqualBool("vt.kac.cache.probesDetached", probeA.parent == null && probeB.parent == null);
            s.EqualBool("vt.kac.cache.probeAState", probeA.Counter == 3);
            s.EqualBool("vt.kac.cache.probeBState", probeB.Counter == 4);
            s.EqualBool("vt.kac.cache.currentView3", controller.Current == view3);
            controller.Advance(Step);

            VisualElement view4 = new VisualElement();
            AetherKeepAliveSlot slotA4 = new AetherKeepAliveSlot("a");
            view4.Add(slotA4);
            string ctxKeysV4 = null;
            controller.Go("v4", ctx =>
            {
                ctxKeysV4 = string.Join(",", new List<string>(ctx.KeepAliveKeys).ToArray());
                return view4;
            });
            controller.Advance(Step);
            s.Check("vt.kac.v4.ctxKeys", ctxKeysV4 != null && ctxKeysV4.Contains("a") && ctxKeysV4.Contains("b"));
            s.EqualBool("vt.kac.v4.probeARestored", slotA4.parent == null && probeA.parent == view4 && probeA.Counter == 3);
            s.EqualBool("vt.kac.v4.probeBStillCached", controller.KeepAliveCount == 1 && controller.HasKeepAlive("b") && probeB.parent == null);
            controller.Advance(Step);

            bool released = controller.ReleaseKeepAlive("b");
            s.EqualBool("vt.kac.release.true", released);
            s.EqualBool("vt.kac.release.cacheZero", controller.KeepAliveCount == 0 && !controller.HasKeepAlive("b"));
            s.EqualBool("vt.kac.release.probeBDetached", probeB.parent == null);
            s.EqualBool("vt.kac.release.secondFalse", controller.ReleaseKeepAlive("b"), false);
            s.EqualBool("vt.kac.release.unknownFalse", controller.ReleaseKeepAlive("missing"), false);

            VisualElement view5 = new VisualElement();
            AetherKeepAliveSlot slotB5 = new AetherKeepAliveSlot("b");
            view5.Add(slotB5);
            controller.Go("v5", () => view5);
            controller.Advance(Step);
            s.EqualBool("vt.kac.v5.unreleasedSlotNotOld", slotB5.parent == view5 && !ReferenceEquals(slotB5, probeB) && probeB.parent == null);
            s.EqualBool("vt.kac.v5.probeACollected", controller.KeepAliveCount == 1 && controller.HasKeepAlive("a") && probeA.parent == null);
            controller.Advance(Step);

            controller.ClearKeepAlive();
            s.EqualBool("vt.kac.clear.cacheZero", controller.KeepAliveCount == 0 && controller.KeepAliveKeys.Count == 0);
            s.EqualBool("vt.kac.clear.probeADetached", probeA.parent == null);
            s.EqualInt("vt.kac.activeCount", AetherMotion.ActiveCount, activeBefore);
            controller.Destroy();

            // Render may consume a cached instance directly via context.TryGetKeepAlive.
            VisualElement container2 = new VisualElement();
            AetherViewTransitionController direct = AetherViewTransition.Mount(container2, Manual());
            KeepAliveProbe probeC = CreateProbe("c", theme);
            probeC.Tick();
            VisualElement directView1 = new VisualElement();
            directView1.Add(probeC);
            direct.Go("d1", () => directView1);
            direct.Advance(Step);
            VisualElement directView2 = new VisualElement();
            bool gotC = false;
            VisualElement gotCView = null;
            direct.Go("d2", ctx =>
            {
                gotC = ctx.TryGetKeepAlive("c", out gotCView);
                if (gotC)
                {
                    directView2.Add(gotCView);
                }
                return directView2;
            });
            direct.Advance(Step);
            s.EqualBool("vt.kac.direct.got", gotC && gotCView == probeC);
            s.EqualBool("vt.kac.direct.mountedOnce", directView2.childCount == 1 && directView2[0] == probeC && probeC.parent == directView2);
            s.EqualBool("vt.kac.direct.cacheConsumed", direct.KeepAliveCount == 0);
            s.EqualBool("vt.kac.direct.stateKept", probeC.Counter == 3 && probeC.Switch.IsChecked && probeC.Field.Value == "draft");
            s.EqualBool("vt.kac.direct.oldGone", directView1.parent == null);
            direct.Advance(Step);
            s.EqualInt("vt.kac.direct.activeCount", AetherMotion.ActiveCount, activeBefore);
            direct.Destroy();
        }

        private static void TestKeepAliveRapidSwitchAndCancel(AetherTestSuite s)
        {
            int activeBefore = AetherMotion.ActiveCount;
            AetherTheme theme = AetherTheme.Light();

            // Cancel during exit puts the cached keep-alive element back into the old view.
            VisualElement container = new VisualElement();
            KeepAliveProbe probe = CreateProbe("editor", theme);
            probe.Tick();
            VisualElement wrapper = new VisualElement();
            Label before = new Label("before");
            Label after = new Label("after");
            wrapper.Add(before);
            wrapper.Add(probe);
            wrapper.Add(after);
            KeepAliveProbe extraSibling = CreateProbe("other", theme);
            wrapper.Add(extraSibling);
            VisualElement view1 = new VisualElement();
            view1.style.opacity = 1f;
            view1.Add(wrapper);
            AetherViewTransitionController controller = AetherViewTransition.Mount(container, Manual());
            controller.Go("home", () => view1);
            controller.Advance(Step);
            int renderCalls = 0;
            VisualElement next = new VisualElement();
            AetherViewTransitionHandle handle = controller.Go("next", () => { renderCalls++; return next; });
            controller.Advance(30f);
            s.EqualBool("vt.kac.cancel.collected", probe.parent == null && extraSibling.parent == null && controller.KeepAliveCount == 2);
            s.EqualBool("vt.kac.cancel.currentStillOld", controller.Current == view1 && view1.parent == container);
            bool cancelled = controller.Cancel();
            s.EqualBool("vt.kac.cancel.returned", cancelled);
            s.EqualBool("vt.kac.cancel.handleCancelled", handle.IsCancelled);
            s.EqualInt("vt.kac.cancel.noRender", renderCalls, 0);
            s.EqualBool("vt.kac.cancel.restoredParent", probe.parent == wrapper);
            s.EqualInt("vt.kac.cancel.wrapperChildren", wrapper.childCount, 4);
            s.EqualBool("vt.kac.cancel.orderBefore", wrapper[0] == before);
            s.EqualBool("vt.kac.cancel.orderProbe", wrapper[1] == probe);
            s.EqualBool("vt.kac.cancel.orderAfter", wrapper[2] == after);
            s.EqualBool("vt.kac.cancel.orderExtra", wrapper[3] == extraSibling);
            wrapper.Remove(extraSibling);
            s.EqualBool("vt.kac.cancel.cacheEmpty", controller.KeepAliveCount == 0);
            s.EqualInt("vt.kac.cancel.probeState", probe.Counter, 3);
            s.Close("vt.kac.cancel.oldOpacity", view1.style.opacity.value, 1f, 1e-4);

            VisualElement nextWithSlot = new VisualElement();
            AetherKeepAliveSlot slot = new AetherKeepAliveSlot("editor");
            nextWithSlot.Add(slot);
            controller.Go("next2", () => nextWithSlot);
            controller.Advance(Step);
            s.EqualBool("vt.kac.cancel.thenRestores", slot.parent == null && probe.parent == nextWithSlot && probe.Counter == 3);
            controller.Advance(Step);
            s.EqualBool("vt.kac.cancel.thenCompleted", controller.Current == nextWithSlot && !controller.IsTransitioning);
            controller.Destroy();

            // Rapid Go during exit restores then re-collects without duplicates.
            VisualElement container2 = new VisualElement();
            KeepAliveProbe probe2 = CreateProbe("editor", theme);
            probe2.Tick();
            VisualElement viewBase = new VisualElement();
            viewBase.style.opacity = 1f;
            viewBase.Add(probe2);
            AetherViewTransitionController controller2 = MountStable(container2, Manual(), "base", viewBase);
            int renderACount = 0;
            AetherViewTransitionHandle aHandle = controller2.Go("A", () => { renderACount++; return new VisualElement(); });
            controller2.Advance(30f);
            VisualElement viewB = new VisualElement();
            AetherKeepAliveSlot slotB = new AetherKeepAliveSlot("editor");
            viewB.Add(slotB);
            AetherViewTransitionHandle bHandle = controller2.Go("B", () => viewB);
            s.EqualBool("vt.kac.rapidexit.Acancelled", aHandle.IsCancelled);
            s.EqualBool("vt.kac.rapidexit.probeCachedForB", probe2.parent == null && controller2.KeepAliveCount == 1 && controller2.HasKeepAlive("editor"));
            s.EqualBool("vt.kac.rapidexit.Bexiting", bHandle.Phase == AetherViewTransitionPhase.Exiting);
            controller2.Advance(Step);
            s.EqualInt("vt.kac.rapidexit.AneverRendered", renderACount, 0);
            s.EqualBool("vt.kac.rapidexit.Bmounted", viewB.parent == container2 && controller2.Current == viewB);
            s.EqualBool("vt.kac.rapidexit.probeRestored", slotB.parent == null && probe2.parent == viewB && probe2.Counter == 3);
            s.EqualBool("vt.kac.rapidexit.cacheEmpty", controller2.KeepAliveCount == 0);
            s.EqualBool("vt.kac.rapidexit.onlyOneCopy", container2.childCount == 1 && viewBase.parent == null);
            controller2.Advance(Step);
            s.EqualBool("vt.kac.rapidexit.Bcompleted", bHandle.IsCompleted);
            s.EqualInt("vt.kac.rapidexit.activeCount", AetherMotion.ActiveCount, activeBefore);
            controller2.Destroy();

            // Cancel during async render keeps the cached entry; later view restores it.
            VisualElement container3 = new VisualElement();
            KeepAliveProbe probe3 = CreateProbe("editor", theme);
            probe3.Tick();
            VisualElement base3 = new VisualElement();
            base3.style.opacity = 1f;
            base3.Add(probe3);
            AetherViewTransitionController controller3 = MountStable(container3, Manual(), "base", base3);
            TaskCompletionSource<VisualElement> tcs = new TaskCompletionSource<VisualElement>();
            AetherViewTransitionHandle asyncHandle = controller3.Go("slow", ctx => tcs.Task);
            controller3.Advance(Step);
            s.EqualBool("vt.kac.cancelrender.cached", probe3.parent == null && controller3.HasKeepAlive("editor"));
            bool cancelledAsync = controller3.Cancel();
            s.EqualBool("vt.kac.cancelrender.cancelled", cancelledAsync && asyncHandle.IsCancelled);
            s.EqualBool("vt.kac.cancelrender.cacheKept", controller3.KeepAliveCount == 1 && probe3.parent == null);
            s.EqualInt("vt.kac.cancelrender.containerEmpty", container3.childCount, 0);
            VisualElement late = new VisualElement();
            tcs.SetResult(late);
            s.EqualBool("vt.kac.cancelrender.lateStale", late.parent == null && container3.childCount == 0);
            s.EqualBool("vt.kac.cancelrender.cacheStillKept", controller3.KeepAliveCount == 1);
            VisualElement recoverView = new VisualElement();
            AetherKeepAliveSlot recoverSlot = new AetherKeepAliveSlot("editor");
            recoverView.Add(recoverSlot);
            controller3.Go("recover", () => recoverView);
            s.EqualBool("vt.kac.cancelrender.recovered", probe3.parent == recoverView && recoverSlot.parent == null && probe3.Counter == 3);
            controller3.Advance(Step);
            s.EqualBool("vt.kac.cancelrender.recoveredCompleted", controller3.Current == recoverView && !controller3.IsTransitioning);
            controller3.Destroy();

            // Rapid Go during enter re-collects the already restored instance.
            VisualElement container4 = new VisualElement();
            KeepAliveProbe probe4 = CreateProbe("editor", theme);
            probe4.Tick();
            VisualElement base4 = new VisualElement();
            base4.style.opacity = 1f;
            base4.Add(probe4);
            AetherViewTransitionController controller4 = MountStable(container4, Manual(), "base", base4);
            VisualElement viewA4 = new VisualElement();
            AetherKeepAliveSlot slotA4 = new AetherKeepAliveSlot("editor");
            viewA4.Add(slotA4);
            AetherViewTransitionHandle handleA4 = controller4.Go("A", () => viewA4);
            controller4.Advance(Step);
            s.EqualBool("vt.kac.rapidenter.Arestored", probe4.parent == viewA4 && handleA4.Phase == AetherViewTransitionPhase.Entering);
            VisualElement viewB4 = new VisualElement();
            AetherKeepAliveSlot slotB4 = new AetherKeepAliveSlot("editor");
            viewB4.Add(slotB4);
            AetherViewTransitionHandle handleB4 = controller4.Go("B", () => viewB4);
            s.EqualBool("vt.kac.rapidenter.Acancelled", handleA4.IsCancelled);
            s.EqualBool("vt.kac.rapidenter.BexitingA", handleB4.Phase == AetherViewTransitionPhase.Exiting && controller4.Current == viewA4);
            s.EqualBool("vt.kac.rapidenter.probeCached", probe4.parent == null && controller4.KeepAliveCount == 1);
            controller4.Advance(Step);
            s.EqualBool("vt.kac.rapidenter.Brestored", slotB4.parent == null && probe4.parent == viewB4 && probe4.Counter == 3);
            s.EqualBool("vt.kac.rapidenter.onlyOne", container4.childCount == 1 && viewB4.parent == container4 && viewA4.parent == null);
            controller4.Advance(Step);
            s.EqualBool("vt.kac.rapidenter.Bcompleted", handleB4.IsCompleted && probe4.Counter == 3);
            s.EqualInt("vt.kac.rapidenter.activeCount", AetherMotion.ActiveCount, activeBefore);
            controller4.Destroy();

            // Render error keeps the cache consistent so a later view can reuse it.
            VisualElement container5 = new VisualElement();
            KeepAliveProbe probe5 = CreateProbe("editor", theme);
            probe5.Tick();
            VisualElement base5 = new VisualElement();
            base5.style.opacity = 1f;
            base5.Add(probe5);
            AetherViewTransitionController controller5 = MountStable(container5, Manual(), "base", base5);
            AetherViewTransitionHandle failHandle = controller5.Go("bad", () => { throw new InvalidOperationException("bad view"); });
            controller5.Advance(Step);
            s.EqualBool("vt.kac.error.faulted", failHandle.IsFaulted);
            s.EqualBool("vt.kac.error.containerEmpty", container5.childCount == 0 && controller5.Current == null);
            s.EqualBool("vt.kac.error.cacheKept", controller5.KeepAliveCount == 1 && controller5.HasKeepAlive("editor") && probe5.parent == null);
            VisualElement recover5 = new VisualElement();
            AetherKeepAliveSlot recoverSlot5 = new AetherKeepAliveSlot("editor");
            recover5.Add(recoverSlot5);
            AetherViewTransitionHandle recoverHandle = controller5.Go("recover", () => recover5);
            s.EqualBool("vt.kac.error.recoveredImmediate", probe5.parent == recover5 && recoverSlot5.parent == null && probe5.Counter == 3);
            controller5.Advance(Step);
            s.EqualBool("vt.kac.error.recoveredCompleted", recoverHandle.IsCompleted && controller5.Current == recover5);
            s.EqualBool("vt.kac.error.cacheEmpty", controller5.KeepAliveCount == 0);
            controller5.Destroy();
        }

        private static void TestKeepAliveFocusLayoutAndAnimation(AetherTestSuite s)
        {
            int activeBefore = AetherMotion.ActiveCount;
            AetherTheme theme = AetherTheme.Light();

            // Restored instance keeps layout-driven styles, cleans residual inline styles and keeps focus target.
            VisualElement container = new VisualElement();
            KeepAliveProbe probe = new KeepAliveProbe(theme);
            probe.KeepAlive = true;
            probe.KeepAliveKey = "layout";
            probe.style.flexGrow = 1f;
            probe.style.alignSelf = Align.Stretch;
            probe.style.width = Length.Percent(100);
            probe.Tick();
            StyleKeyword origOpacity = probe.style.opacity.keyword;
            StyleKeyword origTranslate = probe.style.translate.keyword;
            StyleKeyword origScale = probe.style.scale.keyword;
            StyleKeyword origRotate = probe.style.rotate.keyword;
            StyleKeyword origHeight = probe.style.height.keyword;
            StyleKeyword origOverflow = probe.style.overflow.keyword;
            StyleKeyword origDisplay = probe.style.display.keyword;
            Visibility origVisibility = probe.style.visibility.value;
            StyleKeyword origWidth = probe.style.width.keyword;
            StyleKeyword origPosition = probe.style.position.keyword;
            float origWidthValue = probe.style.width.value.value;
            LengthUnit origWidthUnit = probe.style.width.value.unit;
            bool origVisible = probe.visible;
            VisualElement view1 = new VisualElement();
            view1.Add(probe);
            AetherViewTransitionController controller = AetherViewTransition.Mount(container, Manual());
            controller.Go("v1", () => view1);
            controller.Advance(Step);

            VisualElement view2 = new VisualElement();
            AetherKeepAliveSlot slot = new AetherKeepAliveSlot("layout");
            view2.Add(new Label("pre"));
            view2.Add(slot);
            VisualElement nextView = view2;
            controller.Go("v2", () => nextView);
            controller.Advance(Step / 2f);
            s.EqualBool("vt.kal.cachedBeforeResidual", probe.parent == null && controller.KeepAliveCount == 1);
            probe.style.opacity = 0.2f;
            probe.style.translate = new Translate(4f, 8f);
            probe.style.scale = new Scale(new Vector2(0.5f, 0.5f));
            probe.style.rotate = new Rotate(new Angle(15f, AngleUnit.Degree));
            probe.style.height = 12f;
            probe.style.overflow = Overflow.Hidden;
            probe.style.display = DisplayStyle.None;
            probe.style.visibility = Visibility.Hidden;
            probe.visible = false;
            controller.Advance(Step / 2f);
            s.EqualBool("vt.kal.restored", probe.parent == view2 && slot.parent == null);
            s.EqualBool("vt.kal.opacityRestored", probe.style.opacity.keyword == origOpacity);
            s.EqualBool("vt.kal.translateRestored", probe.style.translate.keyword == origTranslate);
            s.EqualBool("vt.kal.scaleRestored", probe.style.scale.keyword == origScale);
            s.EqualBool("vt.kal.rotateRestored", probe.style.rotate.keyword == origRotate);
            s.EqualBool("vt.kal.heightRestored", probe.style.height.keyword == origHeight);
            s.EqualBool("vt.kal.overflowRestored", probe.style.overflow.keyword == origOverflow);
            s.EqualBool("vt.kal.displayRestored", probe.style.display.keyword == origDisplay);
            s.EqualBool("vt.kal.visibilityRestored", probe.style.visibility.value == origVisibility && probe.style.visibility.value != Visibility.Hidden);
            s.EqualBool("vt.kal.visibleRestored", probe.visible == origVisible && probe.visible);
            s.EqualBool("vt.kal.widthNotFrozen", probe.style.width.keyword == origWidth && probe.style.width.value.unit == origWidthUnit && Math.Abs(probe.style.width.value.value - origWidthValue) < 1e-4f);
            s.EqualBool("vt.kal.heightNotFrozen", probe.style.height.keyword == origHeight);
            s.EqualBool("vt.kal.positionNotFrozen", probe.style.position.keyword == origPosition);
            s.EqualFloat("vt.kal.flexGrowKept", probe.style.flexGrow.value, 1f);
            s.EqualBool("vt.kal.alignSelfKept", probe.style.alignSelf.value == Align.Stretch);
            s.EqualBool("vt.kal.focusInsideRestored", controller.LastFocusTarget == probe.Switch);
            s.EqualBool("vt.kal.notSeparatelyAnimated", AetherMotion.IsAnimating(probe), false);
            s.EqualInt("vt.kal.onlyViewAnimating", AetherMotion.ActiveCount, activeBefore + 1);
            s.EqualInt("vt.kal.counterKept", probe.Counter, 1);
            controller.Advance(Step / 2f);
            controller.Advance(Step / 2f);
            s.EqualBool("vt.kal.completed", controller.Current == view2 && !controller.IsTransitioning);
            s.EqualInt("vt.kal.activeCount", AetherMotion.ActiveCount, activeBefore);
            controller.Destroy();

            // ReplayKeepAliveAnimation opt-in animates the preserved instance separately.
            VisualElement container2 = new VisualElement();
            KeepAliveProbe animProbe = CreateProbe("anim", theme);
            StyleKeyword animOpacityBefore = animProbe.style.opacity.keyword;
            VisualElement animView1 = new VisualElement();
            animView1.Add(animProbe);
            AetherViewTransitionOptions replayOptions = Manual().WithEnterVariant(AetherMotionVariant.Fade).WithReplayKeepAliveAnimation(true);
            AetherViewTransitionController replayController = AetherViewTransition.Mount(container2, replayOptions);
            replayController.Go("r1", () => animView1);
            replayController.Advance(Step);
            VisualElement animView2 = new VisualElement();
            AetherKeepAliveSlot animSlot = new AetherKeepAliveSlot("anim");
            animView2.Add(animSlot);
            AetherViewTransitionHandle replayHandle = replayController.Go("r2", () => animView2);
            replayController.Advance(Step);
            s.EqualBool("vt.kal.replay.restored", animProbe.parent == animView2 && animSlot.parent == null);
            s.EqualBool("vt.kal.replay.animating", AetherMotion.IsAnimating(animProbe));
            s.EqualInt("vt.kal.replay.activeCount", AetherMotion.ActiveCount, activeBefore + 2);
            s.Close("vt.kal.replay.startOpacity", animProbe.style.opacity.value, 0.0, 1e-4);
            replayController.Advance(Step / 2f);
            s.Close("vt.kal.replay.midOpacity", animProbe.style.opacity.value, 0.5, 1e-4);
            replayController.Advance(Step / 2f);
            s.EqualBool("vt.kal.replay.completed", replayHandle.IsCompleted);
            s.EqualBool("vt.kal.replay.stopped", AetherMotion.IsAnimating(animProbe), false);
            s.EqualBool("vt.kal.replay.opacityRestored", animProbe.style.opacity.keyword == animOpacityBefore);
            s.EqualInt("vt.kal.replay.activeCountBack", AetherMotion.ActiveCount, activeBefore);
            replayController.Destroy();

            // Reduced motion keeps keep-alive restoration, focus and state synchronous.
            VisualElement container3 = new VisualElement();
            KeepAliveProbe reducedProbe = CreateProbe("reduced", theme);
            reducedProbe.Tick();
            reducedProbe.Tick();
            reducedProbe.Tick();
            VisualElement reducedView1 = new VisualElement();
            reducedView1.Add(reducedProbe);
            AetherViewTransitionController reducedController = AetherViewTransition.Mount(container3, Manual().WithReducedMotion());
            reducedController.Go("red1", () => reducedView1);
            VisualElement reducedView2 = new VisualElement();
            AetherKeepAliveSlot reducedSlot = new AetherKeepAliveSlot("reduced");
            reducedView2.Add(reducedSlot);
            AetherViewTransitionHandle reducedHandle = reducedController.Go("red2", () => reducedView2);
            s.EqualBool("vt.kal.reduced.completedSync", reducedHandle.IsCompleted && reducedHandle.WasReducedMotion);
            s.EqualBool("vt.kal.reduced.restored", reducedProbe.parent == reducedView2 && reducedSlot.parent == null);
            s.EqualBool("vt.kal.reduced.state", reducedProbe.Counter == 5 && reducedProbe.Switch.IsChecked && reducedProbe.Field.Value == "draft");
            s.EqualBool("vt.kal.reduced.cacheEmpty", reducedController.KeepAliveCount == 0);
            s.EqualBool("vt.kal.reduced.focus", reducedController.LastFocusTarget == reducedProbe.Switch);
            s.EqualInt("vt.kal.reduced.activeCount", AetherMotion.ActiveCount, activeBefore);
            s.EqualBool("vt.kal.reduced.oldGone", reducedView1.parent == null);
            reducedController.Destroy();
        }

        private static void TestKeepAliveErrorsAndDestroy(AetherTestSuite s)
        {
            int activeBefore = AetherMotion.ActiveCount;
            AetherTheme theme = AetherTheme.Light();

            // Explicit release drops cached references before Destroy.
            VisualElement container = new VisualElement();
            KeepAliveProbe probe = CreateProbe("editor", theme);
            VisualElement baseView = new VisualElement();
            baseView.Add(probe);
            AetherViewTransitionController controller = AetherViewTransition.Mount(container, Manual());
            controller.Go("base", () => baseView);
            controller.Advance(Step);
            VisualElement plain = new VisualElement();
            plain.Add(new Label("plain"));
            controller.Go("plain", () => plain);
            controller.Advance(Step);
            s.EqualBool("vt.kad.release.cached", controller.KeepAliveCount == 1 && probe.parent == null);
            s.EqualBool("vt.kad.release.true", controller.ReleaseKeepAlive("editor"));
            s.EqualBool("vt.kad.release.cleared", controller.KeepAliveCount == 0 && !controller.HasKeepAlive("editor"));
            s.EqualBool("vt.kad.release.detached", probe.parent == null);
            controller.Destroy();

            // Destroy clears any remaining cache and state.
            VisualElement container2 = new VisualElement();
            KeepAliveProbe cached = CreateProbe("cached", theme);
            VisualElement base2 = new VisualElement();
            base2.Add(cached);
            AetherViewTransitionController destroyController = AetherViewTransition.Mount(container2, Manual());
            destroyController.Go("base", () => base2);
            destroyController.Advance(Step);
            VisualElement plain2 = new VisualElement();
            destroyController.Go("plain", () => plain2);
            destroyController.Advance(Step);
            s.EqualBool("vt.kad.destroy.cacheBefore", destroyController.KeepAliveCount == 1 && destroyController.Current == plain2);
            destroyController.Destroy();
            s.EqualBool("vt.kad.destroy.flag", destroyController.IsDestroyed);
            s.EqualBool("vt.kad.destroy.currentNull", destroyController.Current == null && destroyController.CurrentKey == null);
            s.EqualBool("vt.kad.destroy.containerEmpty", container2.childCount == 0);
            s.EqualBool("vt.kad.destroy.cacheCleared", destroyController.KeepAliveCount == 0 && !destroyController.HasKeepAlive("cached"));
            s.EqualBool("vt.kad.destroy.cachedDetached", cached.parent == null);
            s.EqualBool("vt.kad.destroy.phase", destroyController.Phase == AetherViewTransitionPhase.Destroyed);
            s.EqualBool("vt.kad.destroy.notTransitioning", destroyController.IsTransitioning == false && destroyController.IsBusy == false);
            s.EqualString("vt.kad.destroy.description", destroyController.AccessibleDescription, "");
            destroyController.Destroy();
            bool threw = false;
            try
            {
                destroyController.Go("again", () => new VisualElement());
            }
            catch (ObjectDisposedException)
            {
                threw = true;
            }
            s.EqualBool("vt.kad.destroy.goThrows", threw);
            s.EqualBool("vt.kad.destroy.cancelFalse", destroyController.Cancel(), false);
            s.EqualBool("vt.kad.destroy.advanceTrue", destroyController.Advance(Step));
            s.EqualBool("vt.kad.destroy.completeFalse", destroyController.CompleteImmediately(), false);
            s.EqualBool("vt.kad.destroy.releaseFalse", destroyController.ReleaseKeepAlive("cached"), false);
            destroyController.ClearKeepAlive();

            // Destroy during active enter cancels and removes the in-flight view.
            VisualElement container3 = new VisualElement();
            KeepAliveProbe probe3 = CreateProbe("editor", theme);
            VisualElement view31 = new VisualElement();
            view31.style.opacity = 1f;
            view31.Add(probe3);
            AetherViewTransitionController enterDestroy = MountStable(container3, Manual(), "base", view31);
            VisualElement view32 = new VisualElement();
            view32.style.opacity = 1f;
            AetherKeepAliveSlot slot3 = new AetherKeepAliveSlot("editor");
            view32.Add(slot3);
            AetherViewTransitionHandle handle3 = enterDestroy.Go("next", () => view32);
            enterDestroy.Advance(Step);
            s.EqualBool("vt.kad.enter.entering", handle3.Phase == AetherViewTransitionPhase.Entering && view32.parent == container3);
            enterDestroy.Advance(30f);
            bool reentryRejected = false;
            enterDestroy.TransitionCancelled += args =>
            {
                try
                {
                    enterDestroy.Go("reentry", () => new VisualElement());
                }
                catch (ObjectDisposedException)
                {
                    reentryRejected = true;
                }
            };
            enterDestroy.Destroy();
            s.EqualBool("vt.kad.enter.reentryRejected", reentryRejected);
            s.EqualBool("vt.kad.enter.cancelled", handle3.IsCancelled);
            s.EqualBool("vt.kad.enter.reason", handle3.CancelReason == AetherViewTransitionCancelReason.Destroyed);
            s.EqualBool("vt.kad.enter.completionFalse", handle3.Completion.IsCompleted && !handle3.Completion.Result);
            s.EqualBool("vt.kad.enter.viewRemoved", view32.parent == null);
            s.EqualInt("vt.kad.enter.containerEmpty", container3.childCount, 0);
            s.EqualBool("vt.kad.enter.cacheCleared", enterDestroy.KeepAliveCount == 0);
            s.EqualInt("vt.kad.enter.activeCount", AetherMotion.ActiveCount, activeBefore);

            // Destroy during exit with keep-alive collected keeps container/cache consistent.
            VisualElement container4 = new VisualElement();
            KeepAliveProbe probe4 = CreateProbe("editor", theme);
            VisualElement view41 = new VisualElement();
            view41.style.opacity = 1f;
            view41.Add(probe4);
            AetherViewTransitionController exitDestroy = MountStable(container4, Manual(), "base", view41);
            VisualElement view42 = new VisualElement();
            view42.Add(new AetherKeepAliveSlot("editor"));
            AetherViewTransitionHandle handle4 = exitDestroy.Go("next", () => view42);
            exitDestroy.Advance(30f);
            s.EqualBool("vt.kad.exit.cached", probe4.parent == null && exitDestroy.KeepAliveCount == 1);
            exitDestroy.Destroy();
            s.EqualBool("vt.kad.exit.cancelled", handle4.IsCancelled && handle4.CancelReason == AetherViewTransitionCancelReason.Destroyed);
            s.EqualInt("vt.kad.exit.containerEmpty", container4.childCount, 0);
            s.EqualBool("vt.kad.exit.notInContainer", !IsSelfOrDescendant(container4, probe4));
            s.EqualBool("vt.kad.exit.cacheCleared", exitDestroy.KeepAliveCount == 0 && !exitDestroy.HasKeepAlive("editor"));
            s.EqualInt("vt.kad.exit.activeCount", AetherMotion.ActiveCount, activeBefore);

            // Destroy while async render is pending cancels the context and discards late result.
            VisualElement container5 = new VisualElement();
            VisualElement view51 = new VisualElement();
            view51.style.opacity = 1f;
            AetherViewTransitionController asyncDestroy = MountStable(container5, Manual(), "base", view51);
            TaskCompletionSource<VisualElement> pending = new TaskCompletionSource<VisualElement>();
            CancellationToken pendingToken = default(CancellationToken);
            AetherViewTransitionHandle pendingHandle = asyncDestroy.Go("slow", ctx =>
            {
                pendingToken = ctx.CancellationToken;
                return pending.Task;
            });
            asyncDestroy.Advance(Step);
            asyncDestroy.Destroy();
            s.EqualBool("vt.kad.async.cancelled", pendingHandle.IsCancelled && pendingToken.IsCancellationRequested);
            s.EqualBool("vt.kad.async.reason", pendingHandle.CancelReason == AetherViewTransitionCancelReason.Destroyed);
            VisualElement late = new VisualElement();
            pending.SetResult(late);
            s.EqualBool("vt.kad.async.lateDiscarded", late.parent == null && container5.childCount == 0);
            s.EqualInt("vt.kad.async.activeCount", AetherMotion.ActiveCount, activeBefore);

            // Destroy after render error clears retained cache.
            VisualElement container6 = new VisualElement();
            KeepAliveProbe probe6 = CreateProbe("editor", theme);
            VisualElement view61 = new VisualElement();
            view61.style.opacity = 1f;
            view61.Add(probe6);
            AetherViewTransitionController errorDestroy = MountStable(container6, Manual(), "base", view61);
            AetherViewTransitionHandle errorHandle = errorDestroy.Go("bad", () => { throw new InvalidOperationException("err"); });
            errorDestroy.Advance(Step);
            s.EqualBool("vt.kad.errordestroy.faulted", errorHandle.IsFaulted && errorDestroy.KeepAliveCount == 1 && probe6.parent == null);
            errorDestroy.Destroy();
            s.EqualBool("vt.kad.errordestroy.cleared", errorDestroy.KeepAliveCount == 0 && probe6.parent == null && container6.childCount == 0);
            s.EqualInt("vt.kad.errordestroy.activeCount", AetherMotion.ActiveCount, activeBefore);
        }

        private static void TestComponentCoexistence(AetherTestSuite s)
        {
            int activeBefore = AetherMotion.ActiveCount;
            AetherTheme theme = AetherTheme.Light();
            AetherButton button = new AetherButton("Save", AetherButtonVariant.Primary, theme);
            AetherCard card = new AetherCard("Card", theme);
            AetherDialog dialog = new AetherDialog("Title", "Message", theme);
            AetherToast toast = new AetherToast("Toast", AetherToastTone.Info, theme);
            AetherSwitch toggle = new AetherSwitch(theme);

            int cardChildren = card.childCount;
            float buttonLabelOpacity = button.LabelElement.style.opacity.value;
            float buttonScale = button.style.scale.value.value.x;
            s.EqualBool("vt.coexist.keepAliveDefaults", !button.KeepAlive && !card.KeepAlive && !dialog.KeepAlive && !toast.KeepAlive && !toggle.KeepAlive);
            s.EqualInt("vt.coexist.noAutoMotion", AetherMotion.ActiveCount, activeBefore);
            s.EqualInt("vt.coexist.dialogTransition", dialog.EffectiveTransitionMs, 140);
            s.EqualInt("vt.coexist.toastTransition", toast.EffectiveTransitionMs, 220);
            s.EqualBool("vt.coexist.dialogClosed", dialog.IsOpen, false);
            s.EqualString("vt.coexist.cardTitle", card.Title, "Card");

            card.Add(button);
            card.Add(toggle);
            VisualElement view1 = new VisualElement();
            view1.Add(card);
            view1.Add(dialog);
            view1.Add(toast);
            VisualElement container = new VisualElement();
            AetherViewTransitionController controller = AetherViewTransition.Mount(container, Manual());
            controller.Go("home", () => view1);
            controller.Advance(Step / 2f);
            s.EqualInt("vt.coexist.dialogTransitionDuring", dialog.EffectiveTransitionMs, 140);
            s.EqualInt("vt.coexist.toastTransitionDuring", toast.EffectiveTransitionMs, 220);
            s.EqualBool("vt.coexist.dialogStillClosed", dialog.IsOpen, false);
            s.EqualInt("vt.coexist.cardChildrenDuring", card.childCount, cardChildren + 2);
            s.EqualFloat("vt.coexist.buttonLabelOpacityDuring", button.LabelElement.style.opacity.value, buttonLabelOpacity);
            s.EqualFloat("vt.coexist.buttonScaleDuring", button.style.scale.value.value.x, buttonScale);
            controller.Advance(Step / 2f);

            int clicks = 0;
            button.Clicked += b => clicks++;
            button.PerformClick();
            s.EqualInt("vt.coexist.buttonClick", clicks, 1);
            dialog.Show();
            s.EqualBool("vt.coexist.dialogShows", dialog.IsOpen);
            dialog.Close();
            s.EqualBool("vt.coexist.dialogCloses", dialog.IsOpen, false);
            s.EqualInt("vt.coexist.dialogTransitionAfter", dialog.EffectiveTransitionMs, 140);
            toast.Show();
            s.EqualInt("vt.coexist.toastTransitionAfter", toast.EffectiveTransitionMs, 220);
            toggle.SetCheckedImmediate(true);
            s.EqualBool("vt.coexist.switchState", toggle.IsChecked);
            s.EqualBool("vt.coexist.buttonNotAnimated", AetherMotion.IsAnimating(button), false);

            VisualElement view2 = new VisualElement();
            view2.Add(new Label("next"));
            controller.Go("details", () => view2);
            controller.Advance(Step);
            controller.Advance(Step);
            s.EqualBool("vt.coexist.transitionComplete", controller.Current == view2 && !controller.IsTransitioning);
            s.EqualInt("vt.coexist.activeCount", AetherMotion.ActiveCount, activeBefore);
            s.EqualBool("vt.coexist.componentsDetachedNormally", view1.parent == null);
            controller.Destroy();
        }
    }
}
