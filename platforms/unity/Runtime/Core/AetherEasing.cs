// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;

namespace Aether.UI
{
    /// <summary>Cubic-bezier easing evaluation and motion durations for motion.ease, press and dynamic enter/exit.</summary>
    public static class AetherEasing
    {
        private static float Sample(float a1, float a2, float t)
        {
            float u = 1f - t;
            return 3f * u * u * t * a1 + 3f * u * t * t * a2 + t * t * t;
        }

        private static float Derivative(float a1, float a2, float t)
        {
            float u = 1f - t;
            return 3f * u * u * a1 + 6f * u * t * (a2 - a1) + 3f * t * t * (1f - a2);
        }

        /// <summary>Evaluate a cubic-bezier curve with control points (p1x,p1y,p2x,p2y) at x in 0..1.</summary>
        public static float CubicBezier(float p1x, float p1y, float p2x, float p2y, float x)
        {
            if (x <= 0f)
            {
                return 0f;
            }
            if (x >= 1f)
            {
                return 1f;
            }
            float t = x;
            for (int i = 0; i < 8; i++)
            {
                float xEst = Sample(p1x, p2x, t);
                float dx = Derivative(p1x, p2x, t);
                if (Mathf.Abs(xEst - x) < 1e-6f)
                {
                    break;
                }
                if (Mathf.Abs(dx) < 1e-6f)
                {
                    break;
                }
                float next = t - (xEst - x) / dx;
                if (next < 0f || next > 1f)
                {
                    t = x;
                    break;
                }
                t = next;
            }
            if (Mathf.Abs(Sample(p1x, p2x, t) - x) > 1e-4f)
            {
                float lo = 0f;
                float hi = 1f;
                for (int i = 0; i < 40; i++)
                {
                    float mid = (lo + hi) * 0.5f;
                    if (Sample(p1x, p2x, mid) < x)
                    {
                        lo = mid;
                    }
                    else
                    {
                        hi = mid;
                    }
                }
                t = (lo + hi) * 0.5f;
            }
            return Sample(p1y, p2y, t);
        }

        public static float CubicBezier(float[] curve, float x)
        {
            if (curve == null || curve.Length != 4)
            {
                throw new ArgumentException("Cubic-bezier curve must have four control values.", "curve");
            }
            return CubicBezier(curve[0], curve[1], curve[2], curve[3], x);
        }

        /// <summary>Evaluate tokens.motion.ease.</summary>
        public static float Ease(float x)
        {
            return CubicBezier(AetherTokens.MotionEase, x);
        }

        /// <summary>Evaluate tokens.motion.dynamic.enterEase.</summary>
        public static float EnterEase(float x)
        {
            return CubicBezier(AetherTokens.MotionDynamicEnterEase, x);
        }

        /// <summary>Evaluate tokens.motion.dynamic.exitEase.</summary>
        public static float ExitEase(float x)
        {
            return CubicBezier(AetherTokens.MotionDynamicExitEase, x);
        }

        /// <summary>Evaluate tokens.motion.press.releaseEase (spring-like overshoot).</summary>
        public static float ReleaseEase(float x)
        {
            return CubicBezier(AetherTokens.MotionPressReleaseEase, x);
        }

        public static float PressReleaseEase(float x)
        {
            return ReleaseEase(x);
        }

        public static int FastDuration(bool reduced = false)
        {
            return AetherTokens.MotionFastMsFor(reduced);
        }

        public static int SlowDuration(bool reduced = false)
        {
            return AetherTokens.MotionSlowMsFor(reduced);
        }

        public static int PressDuration(bool reduced = false)
        {
            return AetherTokens.MotionPressDurationFor(reduced);
        }

        /// <summary>Press scale intent: 0.98 normally, 1.0 under reduced motion.</summary>
        public static float PressScale(bool reduced = false)
        {
            return AetherTokens.MotionPressScaleFor(reduced);
        }

        /// <summary>Dynamic enter duration (tokens.motion.dynamic.enter); 0 under reduced motion.</summary>
        public static int EnterDuration(bool reduced = false)
        {
            return AetherTokens.MotionEnterMsFor(reduced);
        }

        /// <summary>Dynamic exit duration (tokens.motion.dynamic.exit); 0 under reduced motion.</summary>
        public static int ExitDuration(bool reduced = false)
        {
            return AetherTokens.MotionExitMsFor(reduced);
        }

        /// <summary>Dynamic enter rise offset in logical pixels; 0 under reduced motion.</summary>
        public static float EnterRise(bool reduced = false)
        {
            return AetherTokens.MotionDynamicRiseFor(reduced);
        }

        /// <summary>Dynamic enter/exit scale intent; 1.0 under reduced motion.</summary>
        public static float DynamicScale(bool reduced = false)
        {
            return AetherTokens.MotionDynamicScaleFor(reduced);
        }
    }
}
