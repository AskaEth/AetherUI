// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI.Tests
{
    /// <summary>
    /// Editor-only verification for the opt-in UI Toolkit dynamic motion helper (AetherMotion):
    /// enter/exit/remove across fade/rise/scale/collapse, token durations/curves and overrides,
    /// delay/stagger, cancellation/reversal from current values, detached/hidden handling,
    /// reduced motion, child isolation and coexistence with existing components.
    /// Invoke from Tuanjie/Unity batchmode:
    /// -executeMethod Aether.UI.Tests.AetherMotionTestRunner.Run
    /// </summary>
    public static class AetherMotionTestRunner
    {
        public static void Run()
        {
            AetherTestSuite.Run("motion helper", s =>
            {
                TestDefaultsAndTokens(s);
                TestUnattachedAndHidden(s);
                TestFadeAndRise(s);
                TestScaleAndCollapse(s);
                TestDurationEasingAndStagger(s);
                TestCancelReverseAndCallbacks(s);
                TestReducedMotion(s);
                TestChildrenUntouched(s);
                TestComponentCoexistence(s);
            });
        }

        private static float Linear(float x)
        {
            return x;
        }

        private static AetherMotionOptions Manual(
            int? durationMs = null,
            Func<float, float> easing = null,
            AetherTheme theme = null,
            bool reduced = false)
        {
            AetherMotionOptions options = new AetherMotionOptions();
            options.ManualClock = true;
            options.SimulateAttached = true;
            if (durationMs.HasValue)
            {
                options.DurationMs = durationMs.Value;
            }
            if (easing != null)
            {
                options.Easing = easing;
            }
            if (theme != null)
            {
                options.Theme = theme;
            }
            if (reduced)
            {
                options.ReducedMotion = true;
            }
            return options;
        }

        private static float TranslateX(VisualElement element)
        {
            return element.style.translate.value.x.value;
        }

        private static float TranslateY(VisualElement element)
        {
            return element.style.translate.value.y.value;
        }

        private static float ScaleValue(VisualElement element)
        {
            return element.style.scale.value.value.x;
        }

        private static float HeightValue(VisualElement element)
        {
            return element.style.height.value.value;
        }

        private static float FirstTransitionMs(VisualElement element)
        {
            StyleList<TimeValue> list = element.style.transitionDuration;
            if (list.value == null || list.value.Count == 0)
            {
                return -1f;
            }
            return list.value[0].value;
        }

        private static void SetBaseTransition(VisualElement element, int ms)
        {
            List<TimeValue> times = new List<TimeValue> { new TimeValue(ms, TimeUnit.Millisecond) };
            element.style.transitionDuration = new StyleList<TimeValue>(times);
        }

        private static void TestDefaultsAndTokens(AetherTestSuite s)
        {
            s.EqualInt("motion.enter.duration.constant", AetherMotion.EnterDurationMs, 220);
            s.EqualInt("motion.exit.duration.constant", AetherMotion.ExitDurationMs, 140);
            s.EqualFloat("motion.rise.constant", AetherMotion.RisePx, 8f);
            s.EqualFloat("motion.scale.constant", AetherMotion.ScaleFrom, 0.96f);
            s.EqualString("motion.enter.defaultVariant", AetherMotion.EnterDefaultVariant, "rise");
            s.EqualString("motion.exit.defaultVariant", AetherMotion.ExitDefaultVariant, "fade");

            s.EqualInt("motion.duration.enter.default", AetherMotion.DurationMs(AetherMotionKind.Enter), 220);
            s.EqualInt("motion.duration.exit.default", AetherMotion.DurationMs(AetherMotionKind.Exit), 140);
            s.EqualInt("motion.duration.remove.default", AetherMotion.DurationMs(AetherMotionKind.Remove), 140);
            s.EqualFloat("motion.rise.default", AetherMotion.Rise(null), 8f);
            s.EqualFloat("motion.scale.default", AetherMotion.Scale(null), 0.96f);

            AetherMotionOptions custom = new AetherMotionOptions().WithDuration(300).WithRise(12f).WithScale(0.8f);
            s.EqualInt("motion.duration.override", AetherMotion.DurationMs(AetherMotionKind.Enter, AetherMotionVariant.Fade, custom), 300);
            s.EqualFloat("motion.rise.override", AetherMotion.Rise(custom), 12f);
            s.EqualFloat("motion.scale.override", AetherMotion.Scale(custom), 0.8f);

            s.Close("motion.ease.enter.quarter", AetherMotion.Ease(AetherMotionKind.Enter, 0.25f), AetherEasing.EnterEase(0.25f), 1e-5);
            s.Close("motion.ease.exit.quarter", AetherMotion.Ease(AetherMotionKind.Exit, 0.25f), AetherEasing.ExitEase(0.25f), 1e-5);
            s.Close("motion.ease.override.linear", AetherMotion.Ease(AetherMotionKind.Enter, 0.5f, custom.WithEasing(Linear)), 0.5, 1e-5);
            s.Close("motion.ease.clampedHigh", AetherMotion.Ease(AetherMotionKind.Enter, 2f), AetherEasing.EnterEase(1f), 1e-5);
            s.Close("motion.ease.clampedLow", AetherMotion.Ease(AetherMotionKind.Enter, -1f), 0f, 1e-5);

            s.EqualString("motion.key.fade", AetherMotion.VariantKey(AetherMotionVariant.Fade), "fade");
            s.EqualString("motion.key.rise", AetherMotion.VariantKey(AetherMotionVariant.Rise), "rise");
            s.EqualString("motion.key.scale", AetherMotion.VariantKey(AetherMotionVariant.Scale), "scale");
            s.EqualString("motion.key.collapse", AetherMotion.VariantKey(AetherMotionVariant.Collapse), "collapse");
            s.EqualBool("motion.fromKey.rise", AetherMotion.VariantFromKey(" Rise ", AetherMotionVariant.Fade) == AetherMotionVariant.Rise);
            s.EqualBool("motion.fromKey.collapse", AetherMotion.VariantFromKey("collapse", AetherMotionVariant.Fade) == AetherMotionVariant.Collapse);
            s.EqualBool("motion.fromKey.fallback", AetherMotion.VariantFromKey("bogus", AetherMotionVariant.Scale) == AetherMotionVariant.Scale);

            AetherMotionOptions stagger = new AetherMotionOptions().WithDelay(10).WithStagger(2, 30);
            s.EqualInt("motion.stagger.effective", stagger.EffectiveDelayMs, 70);
            s.EqualInt("motion.stagger.static", AetherMotion.StaggerDelay(2, 30), 60);
            s.EqualInt("motion.stagger.clamped", AetherMotion.StaggerDelay(-3, -5), 0);
            s.EqualInt("motion.stagger.defaultStep", AetherMotion.StaggerDelay(3), 3 * AetherMotion.DefaultStaggerStepMs);
            s.EqualInt("motion.options.defaultDelay", new AetherMotionOptions().EffectiveDelayMs, 0);

            AetherTheme reduced = AetherTheme.Light().WithReducedMotion(true);
            AetherMotionOptions reducedOptions = new AetherMotionOptions().WithTheme(reduced);
            s.EqualBool("motion.reduced.themeFlag", AetherMotion.IsReducedMotion(reducedOptions));
            s.EqualInt("motion.reduced.duration", AetherMotion.DurationMs(AetherMotionKind.Enter, AetherMotionVariant.Rise, reducedOptions), 0);
            s.EqualFloat("motion.reduced.rise", AetherMotion.Rise(reducedOptions), 0f);
            s.EqualFloat("motion.reduced.scale", AetherMotion.Scale(reducedOptions), 1f);
            s.EqualBool("motion.reduced.optionFlag", AetherMotion.IsReducedMotion(new AetherMotionOptions().WithReducedMotion(true)));
            s.EqualBool("motion.reduced.defaultFalse", AetherMotion.IsReducedMotion(null), false);
        }

        private static void TestUnattachedAndHidden(AetherTestSuite s)
        {
            VisualElement detached = new VisualElement();
            detached.style.opacity = 0.8f;
            int before = AetherMotion.ActiveCount;

            AetherMotionHandle enter = AetherMotion.Enter(detached, AetherMotionVariant.Fade);
            s.EqualBool("motion.detached.enter.completed", enter.IsCompleted);
            s.EqualBool("motion.detached.enter.immediate", enter.WasImmediate);
            s.EqualBool("motion.detached.enter.noOpFalse", enter.WasNoOp, false);
            s.EqualBool("motion.detached.enter.notRunning", enter.IsRunning, false);
            s.EqualBool("motion.detached.enter.completionDone", enter.Completion.IsCompleted);
            s.EqualFloat("motion.detached.enter.restoredOpacity", detached.style.opacity.value, 0.8f);
            s.EqualInt("motion.detached.enter.activeCount", AetherMotion.ActiveCount, before);

            AetherMotionHandle exit = AetherMotion.Exit(detached, AetherMotionVariant.Fade);
            s.EqualBool("motion.detached.exit.completed", exit.IsCompleted);
            s.EqualBool("motion.detached.exit.immediate", exit.WasImmediate);
            s.EqualFloat("motion.detached.exit.terminalOpacity", detached.style.opacity.value, 0.0f);
            s.EqualInt("motion.detached.exit.activeCount", AetherMotion.ActiveCount, before);

            AetherMotionHandle reenter = AetherMotion.Enter(detached, AetherMotionVariant.Fade);
            s.EqualBool("motion.detached.reenter.completed", reenter.IsCompleted);
            s.EqualFloat("motion.detached.reenter.restoredOpacity", detached.style.opacity.value, 0.8f);

            VisualElement hidden = new VisualElement();
            hidden.style.opacity = 0.8f;
            hidden.style.display = DisplayStyle.None;
            AetherMotionHandle hiddenEnter = AetherMotion.Enter(hidden, AetherMotionVariant.Rise, Manual());
            s.EqualBool("motion.hidden.enter.immediate", hiddenEnter.WasImmediate);
            s.EqualBool("motion.hidden.enter.completed", hiddenEnter.IsCompleted);
            s.EqualFloat("motion.hidden.enter.opacity", hidden.style.opacity.value, 0.8f);
            AetherMotionHandle hiddenExit = AetherMotion.Exit(hidden, AetherMotionVariant.Fade, Manual());
            s.EqualBool("motion.hidden.exit.immediate", hiddenExit.WasImmediate);
            s.EqualFloat("motion.hidden.exit.terminal", hidden.style.opacity.value, 0.0f);

            VisualElement parent = new VisualElement();
            VisualElement hiddenChild = new VisualElement();
            hiddenChild.style.display = DisplayStyle.None;
            parent.Add(hiddenChild);
            AetherMotionHandle hiddenRemove = AetherMotion.Remove(hiddenChild, AetherMotionVariant.Fade, Manual());
            s.EqualBool("motion.hidden.remove.immediate", hiddenRemove.WasImmediate);
            s.EqualBool("motion.hidden.remove.detached", hiddenChild.parent == null);

            VisualElement visibleFalse = new VisualElement();
            visibleFalse.style.opacity = 0.8f;
            visibleFalse.visible = false;
            AetherMotionHandle hiddenVisible = AetherMotion.Enter(visibleFalse, AetherMotionVariant.Fade, Manual());
            s.EqualBool("motion.visibleFalse.enter.immediate", hiddenVisible.WasImmediate);
            s.EqualFloat("motion.visibleFalse.enter.opacity", visibleFalse.style.opacity.value, 0.8f);

            VisualElement midHidden = new VisualElement();
            midHidden.style.opacity = 0.8f;
            AetherMotionHandle midEnter = AetherMotion.Enter(midHidden, AetherMotionVariant.Fade, Manual(100, Linear));
            midEnter.Advance(50f);
            s.EqualFloat("motion.midHidden.beforeOpacity", midHidden.style.opacity.value, 0.4f);
            midHidden.style.display = DisplayStyle.None;
            midEnter.Advance(1f);
            s.EqualBool("motion.midHidden.completed", midEnter.IsCompleted);
            s.EqualBool("motion.midHidden.notCancelled", midEnter.IsCancelled, false);
            s.EqualFloat("motion.midHidden.restoredOpacity", midHidden.style.opacity.value, 0.8f);
            s.EqualInt("motion.midHidden.activeCount", AetherMotion.ActiveCount, before);

            VisualElement midExitHidden = new VisualElement();
            midExitHidden.style.opacity = 0.8f;
            AetherMotionHandle midExit = AetherMotion.Exit(midExitHidden, AetherMotionVariant.Fade, Manual(100, Linear));
            midExit.Advance(50f);
            midExitHidden.visible = false;
            midExit.Advance(1f);
            s.EqualBool("motion.midExitHidden.completed", midExit.IsCompleted);
            s.EqualFloat("motion.midExitHidden.terminal", midExitHidden.style.opacity.value, 0.0f);
            midExitHidden.visible = true;
            AetherMotionHandle afterExitEnter = AetherMotion.Enter(midExitHidden, AetherMotionVariant.Fade, Manual(100, Linear));
            s.EqualFloat("motion.midExitHidden.enterStart", midExitHidden.style.opacity.value, 0.0f);
            afterExitEnter.Advance(100f);
            s.EqualFloat("motion.midExitHidden.enterFinish", midExitHidden.style.opacity.value, 0.8f);

            bool threw = false;
            try
            {
                AetherMotion.Enter(null);
            }
            catch (ArgumentNullException)
            {
                threw = true;
            }
            s.EqualBool("motion.null.enterThrows", threw);
            threw = false;
            try
            {
                AetherMotion.Exit(null);
            }
            catch (ArgumentNullException)
            {
                threw = true;
            }
            s.EqualBool("motion.null.exitThrows", threw);
            threw = false;
            try
            {
                AetherMotion.Remove(null);
            }
            catch (ArgumentNullException)
            {
                threw = true;
            }
            s.EqualBool("motion.null.removeThrows", threw);
        }

        private static void TestFadeAndRise(AetherTestSuite s)
        {
            VisualElement fade = new VisualElement();
            fade.style.opacity = 0.8f;
            SetBaseTransition(fade, 90);
            AetherMotionHandle enter = AetherMotion.Enter(fade, AetherMotionVariant.Fade, Manual(100, Linear));
            s.EqualBool("motion.fade.enter.running", enter.IsRunning);
            s.EqualBool("motion.fade.enter.animating", AetherMotion.IsAnimating(fade));
            s.EqualFloat("motion.fade.enter.startOpacity", fade.style.opacity.value, 0.0f);
            s.EqualFloat("motion.fade.enter.transitionPreserved", FirstTransitionMs(fade), 90.0f);
            enter.Advance(50f);
            s.EqualFloat("motion.fade.enter.midOpacity", fade.style.opacity.value, 0.4f);
            s.EqualBool("motion.fade.enter.stillRunning", enter.IsRunning);
            enter.Advance(50f);
            s.EqualBool("motion.fade.enter.completed", enter.IsCompleted);
            s.EqualBool("motion.fade.enter.notAnimating", AetherMotion.IsAnimating(fade), false);
            s.EqualFloat("motion.fade.enter.restoredOpacity", fade.style.opacity.value, 0.8f);
            s.EqualFloat("motion.fade.enter.transitionRestored", FirstTransitionMs(fade), 90.0f);

            AetherMotionHandle exit = AetherMotion.Exit(fade, AetherMotionVariant.Fade, Manual(100, Linear));
            s.EqualFloat("motion.fade.exit.startOpacity", fade.style.opacity.value, 0.8f);
            exit.Advance(50f);
            s.EqualFloat("motion.fade.exit.midOpacity", fade.style.opacity.value, 0.4f);
            exit.Advance(50f);
            s.EqualBool("motion.fade.exit.completed", exit.IsCompleted);
            s.EqualFloat("motion.fade.exit.terminalOpacity", fade.style.opacity.value, 0.0f);
            s.EqualFloat("motion.fade.exit.transitionRestored", FirstTransitionMs(fade), 90.0f);

            VisualElement rise = new VisualElement();
            rise.style.opacity = 0.8f;
            rise.style.translate = new Translate(2f, 1f);
            AetherMotionHandle riseEnter = AetherMotion.Enter(rise, AetherMotionVariant.Rise, Manual(100, Linear));
            s.EqualFloat("motion.rise.enter.startOpacity", rise.style.opacity.value, 0.0f);
            s.EqualFloat("motion.rise.enter.startX", TranslateX(rise), 2f);
            s.EqualFloat("motion.rise.enter.startY", TranslateY(rise), 9f);
            riseEnter.Advance(50f);
            s.EqualFloat("motion.rise.enter.midOpacity", rise.style.opacity.value, 0.4f);
            s.EqualFloat("motion.rise.enter.midY", TranslateY(rise), 5f);
            riseEnter.Advance(50f);
            s.EqualFloat("motion.rise.enter.restoredOpacity", rise.style.opacity.value, 0.8f);
            s.EqualFloat("motion.rise.enter.restoredY", TranslateY(rise), 1f);
            s.EqualFloat("motion.rise.enter.restoredX", TranslateX(rise), 2f);

            AetherMotionHandle riseExit = AetherMotion.Exit(rise, AetherMotionVariant.Rise, Manual(100, Linear));
            riseExit.Advance(50f);
            s.EqualFloat("motion.rise.exit.midOpacity", rise.style.opacity.value, 0.4f);
            s.EqualFloat("motion.rise.exit.midY", TranslateY(rise), -3f);
            riseExit.Advance(50f);
            s.EqualFloat("motion.rise.exit.terminalOpacity", rise.style.opacity.value, 0.0f);
            s.EqualFloat("motion.rise.exit.terminalY", TranslateY(rise), -7f);

            AetherMotionHandle riseBack = AetherMotion.Enter(rise, AetherMotionVariant.Rise, Manual(100, Linear));
            s.EqualFloat("motion.rise.reverse.startOpacity", rise.style.opacity.value, 0.0f);
            s.EqualFloat("motion.rise.reverse.startY", TranslateY(rise), -7f);
            riseBack.Advance(50f);
            s.EqualFloat("motion.rise.reverse.midOpacity", rise.style.opacity.value, 0.4f);
            s.EqualFloat("motion.rise.reverse.midY", TranslateY(rise), -3f);
            riseBack.Advance(50f);
            s.EqualFloat("motion.rise.reverse.finishOpacity", rise.style.opacity.value, 0.8f);
            s.EqualFloat("motion.rise.reverse.finishY", TranslateY(rise), 1f);

            VisualElement defaultNatural = new VisualElement();
            AetherMotionHandle defaultEnter = AetherMotion.Enter(defaultNatural, AetherMotionVariant.Fade, Manual(100, Linear));
            s.EqualFloat("motion.defaultNatural.start", defaultNatural.style.opacity.value, 0.0f);
            defaultEnter.Advance(50f);
            s.EqualFloat("motion.defaultNatural.mid", defaultNatural.style.opacity.value, 0.5f);
            defaultEnter.Advance(50f);
            s.EqualBool("motion.defaultNatural.finishCleared", defaultNatural.style.opacity.keyword == StyleKeyword.Null);

            AetherMotionOptions customRise = Manual(100, Linear).WithRise(16f);
            VisualElement customRiseElement = new VisualElement();
            AetherMotion.Enter(customRiseElement, AetherMotionVariant.Rise, customRise);
            s.EqualFloat("motion.rise.customDistance", TranslateY(customRiseElement), 16f);

            VisualElement switchElement = new VisualElement();
            switchElement.style.opacity = 0.8f;
            switchElement.style.translate = new Translate(0f, 1f);
            AetherMotionHandle switchRise = AetherMotion.Exit(switchElement, AetherMotionVariant.Rise, Manual(100, Linear));
            switchRise.Advance(50f);
            s.EqualFloat("motion.switch.beforeOpacity", switchElement.style.opacity.value, 0.4f);
            s.EqualFloat("motion.switch.beforeY", TranslateY(switchElement), -3f);
            AetherMotionHandle switchFade = AetherMotion.Exit(switchElement, AetherMotionVariant.Fade, Manual(100, Linear));
            s.EqualBool("motion.switch.cancelled", switchRise.IsCancelled);
            s.EqualFloat("motion.switch.fadeStartsCurrent", switchElement.style.opacity.value, 0.4f);
            s.EqualFloat("motion.switch.baseTranslateRestored", TranslateY(switchElement), 1f);
            switchFade.Advance(100f);
            s.EqualFloat("motion.switch.fadeTerminalOpacity", switchElement.style.opacity.value, 0.0f);
            s.EqualFloat("motion.switch.fadeTerminalY", TranslateY(switchElement), 1f);
        }

        private static void TestScaleAndCollapse(AetherTestSuite s)
        {
            VisualElement scale = new VisualElement();
            scale.style.opacity = 0.8f;
            scale.style.scale = new Scale(new Vector2(0.9f, 0.9f));
            AetherMotionHandle scaleEnter = AetherMotion.Enter(scale, AetherMotionVariant.Scale, Manual(100, Linear));
            s.EqualFloat("motion.scale.enter.startOpacity", scale.style.opacity.value, 0.0f);
            s.EqualFloat("motion.scale.enter.startScale", ScaleValue(scale), 0.9f * 0.96f);
            scaleEnter.Advance(50f);
            s.EqualFloat("motion.scale.enter.midOpacity", scale.style.opacity.value, 0.4f);
            s.EqualFloat("motion.scale.enter.midScale", ScaleValue(scale), 0.9f * 0.98f);
            scaleEnter.Advance(50f);
            s.EqualFloat("motion.scale.enter.restoredOpacity", scale.style.opacity.value, 0.8f);
            s.EqualFloat("motion.scale.enter.restoredScale", ScaleValue(scale), 0.9f);

            AetherMotionHandle scaleExit = AetherMotion.Exit(scale, AetherMotionVariant.Scale, Manual(100, Linear));
            scaleExit.Advance(50f);
            s.EqualFloat("motion.scale.exit.midScale", ScaleValue(scale), 0.9f * 0.98f);
            scaleExit.Advance(50f);
            s.EqualFloat("motion.scale.exit.terminalOpacity", scale.style.opacity.value, 0.0f);
            s.EqualFloat("motion.scale.exit.terminalScale", ScaleValue(scale), 0.9f * 0.96f);

            AetherMotionHandle scaleBack = AetherMotion.Enter(scale, AetherMotionVariant.Scale, Manual(100, Linear));
            scaleBack.Advance(100f);
            s.EqualFloat("motion.scale.reverse.finishScale", ScaleValue(scale), 0.9f);

            AetherMotionOptions customScale = Manual(100, Linear).WithScale(0.5f);
            VisualElement customScaleElement = new VisualElement();
            AetherMotion.Enter(customScaleElement, AetherMotionVariant.Scale, customScale);
            s.EqualFloat("motion.scale.customFactor", ScaleValue(customScaleElement), 0.5f);

            VisualElement collapse = new VisualElement();
            collapse.style.height = 120f;
            collapse.style.overflow = Overflow.Visible;
            AetherMotionHandle collapseEnter = AetherMotion.Enter(collapse, AetherMotionVariant.Collapse, Manual(100, Linear));
            s.EqualFloat("motion.collapse.enter.startHeight", HeightValue(collapse), 0.0f);
            s.EqualBool("motion.collapse.enter.startOverflow", collapse.style.overflow.value == Overflow.Hidden);
            collapseEnter.Advance(50f);
            s.EqualFloat("motion.collapse.enter.midHeight", HeightValue(collapse), 60f);
            collapseEnter.Advance(50f);
            s.EqualFloat("motion.collapse.enter.restoredHeight", HeightValue(collapse), 120f);
            s.EqualBool("motion.collapse.enter.restoredOverflow", collapse.style.overflow.value == Overflow.Visible);

            AetherMotionHandle collapseExit = AetherMotion.Exit(collapse, AetherMotionVariant.Collapse, Manual(100, Linear));
            s.EqualFloat("motion.collapse.exit.startHeight", HeightValue(collapse), 120f);
            collapseExit.Advance(50f);
            s.EqualFloat("motion.collapse.exit.midHeight", HeightValue(collapse), 60f);
            collapseExit.Advance(50f);
            s.EqualFloat("motion.collapse.exit.terminalHeight", HeightValue(collapse), 0.0f);
            s.EqualBool("motion.collapse.exit.terminalOverflow", collapse.style.overflow.value == Overflow.Hidden);

            AetherMotionHandle collapseBack = AetherMotion.Enter(collapse, AetherMotionVariant.Collapse, Manual(100, Linear));
            s.EqualFloat("motion.collapse.reverse.startHeight", HeightValue(collapse), 0.0f);
            collapseBack.Advance(50f);
            s.EqualFloat("motion.collapse.reverse.midHeight", HeightValue(collapse), 60f);
            collapseBack.Advance(50f);
            s.EqualFloat("motion.collapse.reverse.finishHeight", HeightValue(collapse), 120f);
            s.EqualBool("motion.collapse.reverse.finishOverflow", collapse.style.overflow.value == Overflow.Visible);

            VisualElement emptyCollapse = new VisualElement();
            AetherMotionHandle emptyEnter = AetherMotion.Enter(emptyCollapse, AetherMotionVariant.Collapse, Manual(100, Linear));
            s.EqualBool("motion.collapse.empty.immediate", emptyEnter.WasImmediate);
            s.EqualBool("motion.collapse.empty.completed", emptyEnter.IsCompleted);
        }

        private static void TestDurationEasingAndStagger(AetherTestSuite s)
        {
            VisualElement phase = new VisualElement();
            phase.style.opacity = 0.8f;
            AetherMotionHandle enter = AetherMotion.Enter(phase, AetherMotionVariant.Fade, Manual(200, null));
            s.EqualInt("motion.duration.enter.handle", enter.DurationMs, 200);
            enter.Advance(100f);
            s.Close("motion.easing.enter.half", phase.style.opacity.value, 0.8 * AetherEasing.EnterEase(0.5f), 1e-4);
            s.EqualBool("motion.duration.enter.notDoneAtHalf", enter.IsCompleted, false);
            enter.Advance(100f);
            s.EqualBool("motion.duration.enter.doneAtFull", enter.IsCompleted);
            s.EqualFloat("motion.duration.enter.restored", phase.style.opacity.value, 0.8f);

            VisualElement exitPhase = new VisualElement();
            exitPhase.style.opacity = 0.8f;
            AetherMotionHandle exit = AetherMotion.Exit(exitPhase, AetherMotionVariant.Fade, Manual(80, null));
            s.EqualInt("motion.duration.exit.handle", exit.DurationMs, 80);
            exit.Advance(40f);
            s.Close("motion.easing.exit.half", exitPhase.style.opacity.value, 0.8 * (1.0 - AetherEasing.ExitEase(0.5f)), 1e-4);
            exit.Advance(40f);
            s.EqualBool("motion.duration.exit.done", exit.IsCompleted);
            s.EqualFloat("motion.duration.exit.terminal", exitPhase.style.opacity.value, 0.0f);

            VisualElement quadratic = new VisualElement();
            quadratic.style.opacity = 1f;
            AetherMotionHandle quad = AetherMotion.Enter(
                quadratic,
                AetherMotionVariant.Fade,
                Manual(100, x => x * x));
            quad.Advance(50f);
            s.Close("motion.easing.override.quad", quadratic.style.opacity.value, 0.25, 1e-4);
            quad.Advance(50f);
            s.EqualFloat("motion.easing.override.finish", quadratic.style.opacity.value, 1f);

            VisualElement delayed = new VisualElement();
            delayed.style.opacity = 1f;
            AetherMotionOptions delayedOptions = Manual(100, Linear).WithDelay(30).WithStagger(2, 20);
            AetherMotionHandle delayHandle = AetherMotion.Enter(delayed, AetherMotionVariant.Fade, delayedOptions);
            s.EqualInt("motion.stagger.handleDelay", delayHandle.DelayMs, 70);
            s.EqualInt("motion.stagger.handleDuration", delayHandle.DurationMs, 100);
            delayHandle.Advance(70f);
            s.EqualFloat("motion.stagger.duringDelay", delayed.style.opacity.value, 0.0f);
            s.EqualFloat("motion.stagger.progressAtDelay", delayHandle.Progress, 0.0f);
            delayHandle.Advance(50f);
            s.Close("motion.stagger.mid", delayed.style.opacity.value, 0.5, 1e-4);
            s.Close("motion.stagger.progressMid", delayHandle.Progress, 0.5, 1e-4);
            delayHandle.Advance(50f);
            s.EqualBool("motion.stagger.completed", delayHandle.IsCompleted);
            s.EqualFloat("motion.stagger.finish", delayed.style.opacity.value, 1f);

            VisualElement zeroDuration = new VisualElement();
            zeroDuration.style.opacity = 0.8f;
            AetherMotionHandle zeroHandle = AetherMotion.Enter(zeroDuration, AetherMotionVariant.Fade, Manual(0));
            s.EqualBool("motion.zeroDuration.immediate", zeroHandle.WasImmediate);
            s.EqualBool("motion.zeroDuration.completed", zeroHandle.IsCompleted);
            s.EqualFloat("motion.zeroDuration.restored", zeroDuration.style.opacity.value, 0.8f);
        }

        private static void TestCancelReverseAndCallbacks(AetherTestSuite s)
        {
            VisualElement reverse = new VisualElement();
            reverse.style.opacity = 0.8f;
            AetherMotionOptions options = Manual(100, Linear);
            AetherMotionHandle firstExit = AetherMotion.Exit(reverse, AetherMotionVariant.Fade, options);
            firstExit.Advance(50f);
            s.EqualFloat("motion.reverse.beforeEnterOpacity", reverse.style.opacity.value, 0.4f);
            int firstFinished = 0;
            firstExit.Then(h =>
            {
                firstFinished++;
                if (h.IsCancelled)
                {
                    firstFinished += 10;
                }
            });
            AetherMotionHandle enter = AetherMotion.Enter(reverse, AetherMotionVariant.Fade, options);
            s.EqualBool("motion.reverse.firstCancelled", firstExit.IsCancelled);
            s.EqualBool("motion.reverse.firstDone", firstExit.IsDone);
            s.EqualBool("motion.reverse.firstNotCompleted", firstExit.IsCompleted, false);
            s.EqualBool("motion.reverse.firstTaskDone", firstExit.Completion.IsCompleted);
            s.EqualInt("motion.reverse.firstCallback", firstFinished, 11);
            s.EqualBool("motion.reverse.enterRunning", enter.IsRunning);
            s.EqualFloat("motion.reverse.enterFromCurrent", reverse.style.opacity.value, 0.4f);
            enter.Advance(50f);
            s.EqualFloat("motion.reverse.enterMid", reverse.style.opacity.value, 0.6f);
            enter.Advance(50f);
            s.EqualBool("motion.reverse.enterCompleted", enter.IsCompleted);
            s.EqualFloat("motion.reverse.enterRestored", reverse.style.opacity.value, 0.8f);

            VisualElement exitFromEnter = new VisualElement();
            exitFromEnter.style.opacity = 0.8f;
            AetherMotionHandle runningEnter = AetherMotion.Enter(exitFromEnter, AetherMotionVariant.Fade, options);
            runningEnter.Advance(25f);
            s.EqualFloat("motion.reverse.enterBeforeExit", exitFromEnter.style.opacity.value, 0.2f);
            AetherMotionHandle interruptingExit = AetherMotion.Exit(exitFromEnter, AetherMotionVariant.Fade, options);
            s.EqualBool("motion.reverse.enterCancelled", runningEnter.IsCancelled);
            s.EqualFloat("motion.reverse.exitFromCurrent", exitFromEnter.style.opacity.value, 0.2f);
            interruptingExit.Advance(25f);
            s.EqualFloat("motion.reverse.exitMid", exitFromEnter.style.opacity.value, 0.15f);
            interruptingExit.Advance(75f);
            s.EqualFloat("motion.reverse.exitTerminal", exitFromEnter.style.opacity.value, 0.0f);

            VisualElement restart = new VisualElement();
            restart.style.opacity = 0.8f;
            AetherMotionHandle firstEnter = AetherMotion.Enter(restart, AetherMotionVariant.Fade, options);
            firstEnter.Advance(25f);
            s.EqualFloat("motion.restart.before", restart.style.opacity.value, 0.2f);
            AetherMotionHandle secondEnter = AetherMotion.Enter(restart, AetherMotionVariant.Fade, options);
            s.EqualBool("motion.restart.firstCancelled", firstEnter.IsCancelled);
            s.EqualFloat("motion.restart.enterRestartsAtStart", restart.style.opacity.value, 0.0f);
            secondEnter.Advance(100f);
            s.EqualFloat("motion.restart.finish", restart.style.opacity.value, 0.8f);

            VisualElement cancelEnterElement = new VisualElement();
            cancelEnterElement.style.opacity = 0.8f;
            AetherMotionHandle cancelEnter = AetherMotion.Enter(cancelEnterElement, AetherMotionVariant.Fade, options);
            cancelEnter.Advance(50f);
            cancelEnter.Cancel();
            s.EqualBool("motion.cancel.enter.cancelled", cancelEnter.IsCancelled);
            s.EqualBool("motion.cancel.enter.done", cancelEnter.IsDone);
            s.EqualBool("motion.cancel.enter.notRunning", cancelEnter.IsRunning, false);
            s.EqualBool("motion.cancel.enter.completedFalse", cancelEnter.IsCompleted, false);
            s.EqualBool("motion.cancel.enter.task", cancelEnter.Completion.IsCompleted);
            s.EqualFloat("motion.cancel.enter.restored", cancelEnterElement.style.opacity.value, 0.8f);
            s.EqualBool("motion.cancel.enter.notAnimating", AetherMotion.IsAnimating(cancelEnterElement), false);
            cancelEnter.Cancel();
            s.EqualBool("motion.cancel.secondNoop", cancelEnter.IsCancelled);

            VisualElement cancelExitElement = new VisualElement();
            cancelExitElement.style.opacity = 0.8f;
            AetherMotionHandle cancelExit = AetherMotion.Exit(cancelExitElement, AetherMotionVariant.Fade, options);
            cancelExit.Advance(50f);
            cancelExit.Cancel();
            s.EqualBool("motion.cancel.exit.cancelled", cancelExit.IsCancelled);
            s.EqualFloat("motion.cancel.exit.restored", cancelExitElement.style.opacity.value, 0.8f);

            VisualElement completeEnterElement = new VisualElement();
            completeEnterElement.style.opacity = 0.8f;
            AetherMotionHandle completeEnter = AetherMotion.Enter(completeEnterElement, AetherMotionVariant.Fade, options);
            completeEnter.Advance(50f);
            completeEnter.CompleteImmediately();
            s.EqualBool("motion.complete.enter.completed", completeEnter.IsCompleted);
            s.EqualBool("motion.complete.enter.notCancelled", completeEnter.IsCancelled, false);
            s.EqualFloat("motion.complete.enter.progress", completeEnter.Progress, 1f);
            s.EqualFloat("motion.complete.enter.restored", completeEnterElement.style.opacity.value, 0.8f);

            VisualElement completeExitElement = new VisualElement();
            completeExitElement.style.opacity = 0.8f;
            AetherMotionHandle completeExit = AetherMotion.Exit(completeExitElement, AetherMotionVariant.Fade, options);
            completeExit.Advance(50f);
            completeExit.CompleteImmediately();
            s.EqualBool("motion.complete.exit.completed", completeExit.IsCompleted);
            s.EqualFloat("motion.complete.exit.terminal", completeExitElement.style.opacity.value, 0.0f);

            VisualElement duplicateExitElement = new VisualElement();
            duplicateExitElement.style.opacity = 0.8f;
            AetherMotionHandle settledExit = AetherMotion.Exit(duplicateExitElement, AetherMotionVariant.Fade, options);
            settledExit.Advance(100f);
            s.EqualBool("motion.duplicateExit.settled", settledExit.IsCompleted);
            AetherMotionHandle duplicateExit = AetherMotion.Exit(duplicateExitElement, AetherMotionVariant.Fade, options);
            s.EqualBool("motion.duplicateExit.noop", duplicateExit.WasNoOp);
            s.EqualBool("motion.duplicateExit.completed", duplicateExit.IsCompleted);
            s.EqualBool("motion.duplicateExit.immediate", duplicateExit.WasImmediate);
            s.EqualFloat("motion.duplicateExit.terminal", duplicateExitElement.style.opacity.value, 0.0f);

            VisualElement callbackElement = new VisualElement();
            callbackElement.style.opacity = 0.8f;
            int finishedCount = 0;
            int eventCount = 0;
            AetherMotionHandle callbackHandle = AetherMotion.Enter(callbackElement, AetherMotionVariant.Fade, options);
            callbackHandle.Then(h => finishedCount++);
            callbackHandle.Finished += h => eventCount++;
            callbackHandle.Advance(100f);
            s.EqualInt("motion.callback.then", finishedCount, 1);
            s.EqualInt("motion.callback.event", eventCount, 1);
            callbackHandle.Then(h => finishedCount++);
            s.EqualInt("motion.callback.thenAfterDone", finishedCount, 2);

            VisualElement removeElement = new VisualElement();
            VisualElement removeParent = new VisualElement();
            removeElement.style.opacity = 0.8f;
            removeParent.Add(removeElement);
            AetherMotionHandle removeHandle = AetherMotion.Remove(removeElement, AetherMotionVariant.Fade, options);
            s.EqualBool("motion.remove.running", removeHandle.IsRunning);
            removeHandle.Advance(50f);
            s.EqualFloat("motion.remove.mid", removeElement.style.opacity.value, 0.4f);
            s.EqualBool("motion.remove.stillParented", removeElement.parent == removeParent);
            removeHandle.Advance(50f);
            s.EqualBool("motion.remove.completed", removeHandle.IsCompleted);
            s.EqualBool("motion.remove.detached", removeElement.parent == null);

            VisualElement removeImmediate = new VisualElement();
            VisualElement removeImmediateParent = new VisualElement();
            removeImmediateParent.Add(removeImmediate);
            AetherMotionHandle removeImmediateHandle = AetherMotion.Remove(removeImmediate, AetherMotionVariant.Fade);
            s.EqualBool("motion.remove.immediate", removeImmediateHandle.WasImmediate);
            s.EqualBool("motion.remove.immediateDetached", removeImmediate.parent == null);
        }

        private static void TestReducedMotion(AetherTestSuite s)
        {
            AetherTheme reducedTheme = AetherTheme.Light().WithReducedMotion(true);
            int before = AetherMotion.ActiveCount;

            VisualElement enterElement = new VisualElement();
            enterElement.style.opacity = 0.8f;
            enterElement.style.translate = new Translate(2f, 1f);
            SetBaseTransition(enterElement, 90);
            AetherMotionOptions options = Manual(theme: reducedTheme);
            AetherMotionHandle enter = AetherMotion.Enter(enterElement, AetherMotionVariant.Rise, options);
            s.EqualBool("motion.reduced.enter.immediate", enter.WasImmediate);
            s.EqualBool("motion.reduced.enter.reducedFlag", enter.IsReducedMotion);
            s.EqualBool("motion.reduced.enter.completed", enter.IsCompleted);
            s.EqualInt("motion.reduced.enter.duration", enter.DurationMs, 0);
            s.EqualBool("motion.reduced.enter.notRunning", enter.IsRunning, false);
            s.EqualFloat("motion.reduced.enter.opacity", enterElement.style.opacity.value, 0.8f);
            s.EqualFloat("motion.reduced.enter.translate", TranslateY(enterElement), 1f);
            s.EqualFloat("motion.reduced.enter.transition", FirstTransitionMs(enterElement), 90.0f);
            s.EqualInt("motion.reduced.enter.activeCount", AetherMotion.ActiveCount, before);

            VisualElement exitElement = new VisualElement();
            exitElement.style.opacity = 0.8f;
            SetBaseTransition(exitElement, 90);
            AetherMotionHandle exit = AetherMotion.Exit(exitElement, AetherMotionVariant.Fade, options);
            s.EqualBool("motion.reduced.exit.immediate", exit.WasImmediate);
            s.EqualBool("motion.reduced.exit.completed", exit.IsCompleted);
            s.EqualFloat("motion.reduced.exit.terminal", exitElement.style.opacity.value, 0.0f);
            s.EqualFloat("motion.reduced.exit.transition", FirstTransitionMs(exitElement), 90.0f);
            AetherMotionHandle restore = AetherMotion.Enter(exitElement, AetherMotionVariant.Fade, options);
            s.EqualBool("motion.reduced.restore.completed", restore.IsCompleted);
            s.EqualFloat("motion.reduced.restore.opacity", exitElement.style.opacity.value, 0.8f);

            VisualElement removeElement = new VisualElement();
            VisualElement parent = new VisualElement();
            parent.Add(removeElement);
            AetherMotionHandle remove = AetherMotion.Remove(removeElement, AetherMotionVariant.Fade, options);
            s.EqualBool("motion.reduced.remove.immediate", remove.WasImmediate);
            s.EqualBool("motion.reduced.remove.detached", removeElement.parent == null);
            s.EqualInt("motion.reduced.remove.activeCount", AetherMotion.ActiveCount, before);

            VisualElement optionReducedElement = new VisualElement();
            optionReducedElement.style.opacity = 0.8f;
            AetherMotionHandle optionReduced = AetherMotion.Exit(
                optionReducedElement,
                AetherMotionVariant.Scale,
                Manual(reduced: true));
            s.EqualBool("motion.reduced.option.immediate", optionReduced.WasImmediate);
            s.EqualBool("motion.reduced.option.flag", optionReduced.IsReducedMotion);
            s.EqualFloat("motion.reduced.option.terminal", optionReducedElement.style.opacity.value, 0.0f);
            s.EqualInt("motion.reduced.finalActiveCount", AetherMotion.ActiveCount, before);
        }

        private static void TestChildrenUntouched(AetherTestSuite s)
        {
            VisualElement host = new VisualElement();
            host.style.opacity = 0.9f;
            Label childLabel = new Label("Child");
            childLabel.style.opacity = 0.7f;
            childLabel.style.translate = new Translate(1f, 3f);
            VisualElement childBox = new VisualElement();
            childBox.style.opacity = 0.6f;
            childBox.style.scale = new Scale(new Vector2(0.5f, 0.5f));
            childBox.style.height = 30f;
            host.Add(childLabel);
            host.Add(childBox);

            float labelOpacity = childLabel.style.opacity.value;
            float labelY = TranslateY(childLabel);
            float boxOpacity = childBox.style.opacity.value;
            float boxScale = ScaleValue(childBox);
            float boxHeight = HeightValue(childBox);

            AetherMotionOptions options = Manual(100, Linear);
            AetherMotionHandle enter = AetherMotion.Enter(host, AetherMotionVariant.Rise, options);
            s.EqualBool("motion.children.childCountEnter", host.childCount == 2);
            enter.Advance(50f);
            AetherMotionHandle exit = AetherMotion.Exit(host, AetherMotionVariant.Scale, options);
            exit.Advance(50f);
            exit.Advance(50f);
            AetherMotionHandle restore = AetherMotion.Enter(host, AetherMotionVariant.Fade, options);
            restore.Advance(50f);
            restore.Advance(50f);
            VisualElement collapseHost = new VisualElement();
            collapseHost.style.height = 80f;
            VisualElement collapseChild = new VisualElement();
            collapseChild.style.height = 20f;
            collapseHost.Add(collapseChild);
            AetherMotionHandle collapse = AetherMotion.Enter(collapseHost, AetherMotionVariant.Collapse, options);
            collapse.Advance(50f);
            collapse.Advance(50f);

            s.EqualFloat("motion.children.labelOpacity", childLabel.style.opacity.value, labelOpacity);
            s.EqualFloat("motion.children.labelTranslate", TranslateY(childLabel), labelY);
            s.EqualFloat("motion.children.boxOpacity", childBox.style.opacity.value, boxOpacity);
            s.EqualFloat("motion.children.boxScale", ScaleValue(childBox), boxScale);
            s.EqualFloat("motion.children.boxHeight", HeightValue(childBox), boxHeight);
            s.EqualBool("motion.children.childCountAfter", host.childCount == 2);
            s.EqualBool("motion.children.labelParent", childLabel.parent == host);
            s.EqualFloat("motion.children.collapseChildHeight", HeightValue(collapseChild), 20f);
            s.EqualBool("motion.children.hostRestoredOpacity", Math.Abs(host.style.opacity.value - 0.9f) < 1e-4f);
        }

        private static void TestComponentCoexistence(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            int before = AetherMotion.ActiveCount;

            AetherButton button = new AetherButton(light, "Save", AetherButtonVariant.Primary);
            AetherCard card = new AetherCard("Card", light);
            AetherDialog dialog = new AetherDialog("Title", "Message", light);
            AetherToast toast = new AetherToast("Toast", AetherToastTone.Info, light);
            s.EqualInt("motion.coexist.noAutoMotion", AetherMotion.ActiveCount, before);
            s.EqualString("motion.coexist.button.text", button.Text, "Save");
            s.EqualBool("motion.coexist.button.variant", button.Variant == AetherButtonVariant.Primary);
            s.EqualBool("motion.coexist.button.pressScale", Math.Abs(button.CurrentPressScale - 1f) < 1e-4f);
            s.EqualBool("motion.coexist.dialog.closed", dialog.IsOpen, false);
            s.EqualInt("motion.coexist.dialog.transition", dialog.EffectiveTransitionMs, 140);
            s.EqualInt("motion.coexist.toast.transition", toast.EffectiveTransitionMs, 220);
            s.EqualString("motion.coexist.card.title", card.Title, "Card");

            float buttonScale = ScaleValue(button);
            float labelOpacity = button.LabelElement.style.opacity.value;
            float cardTitleDisplay = card.TitleLabel.style.display.value == DisplayStyle.Flex ? 1f : 0f;
            int cardChildren = card.childCount;
            int dialogChildren = dialog.childCount;

            AetherMotionOptions options = Manual(100, Linear);
            AetherMotionHandle wrapperEnter = AetherMotion.Enter(button, AetherMotionVariant.Rise, options);
            wrapperEnter.Advance(50f);
            wrapperEnter.Advance(50f);
            s.EqualBool("motion.coexist.button.enterCompleted", wrapperEnter.IsCompleted);
            s.EqualFloat("motion.coexist.button.scaleRestored", ScaleValue(button), buttonScale);
            s.EqualFloat("motion.coexist.button.labelOpacity", button.LabelElement.style.opacity.value, labelOpacity);
            s.EqualBool("motion.coexist.button.textAfter", button.Text == "Save");
            button.SetPressed(true);
            s.EqualBool("motion.coexist.button.stillPresses", Math.Abs(button.CurrentPressScale - 0.98f) < 1e-4f);
            button.SetPressed(false);
            s.EqualBool("motion.coexist.button.releases", Math.Abs(button.CurrentPressScale - 1f) < 1e-4f);

            AetherMotionHandle cardEnter = AetherMotion.Enter(card, AetherMotionVariant.Scale, options);
            cardEnter.Advance(50f);
            cardEnter.Advance(50f);
            s.EqualInt("motion.coexist.card.children", card.childCount, cardChildren);
            s.EqualString("motion.coexist.card.titleAfter", card.Title, "Card");
            s.EqualBool("motion.coexist.card.titleDisplay", (card.TitleLabel.style.display.value == DisplayStyle.Flex ? 1f : 0f) == cardTitleDisplay);

            AetherMotionHandle dialogEnter = AetherMotion.Enter(dialog, AetherMotionVariant.Fade, options);
            dialogEnter.Advance(50f);
            dialogEnter.Advance(50f);
            s.EqualInt("motion.coexist.dialog.children", dialog.childCount, dialogChildren);
            s.EqualInt("motion.coexist.dialog.transitionAfter", dialog.EffectiveTransitionMs, 140);
            dialog.Show();
            s.EqualBool("motion.coexist.dialog.opens", dialog.IsOpen);
            dialog.Close();
            s.EqualBool("motion.coexist.dialog.closes", dialog.IsOpen, false);

            AetherMotionHandle toastEnter = AetherMotion.Enter(toast, AetherMotionVariant.Rise, options);
            toastEnter.Advance(50f);
            toastEnter.Advance(50f);
            s.EqualInt("motion.coexist.toast.transitionAfter", toast.EffectiveTransitionMs, 220);
            s.EqualInt("motion.coexist.finalActiveCount", AetherMotion.ActiveCount, before);
        }
    }
}
