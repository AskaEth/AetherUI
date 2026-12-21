// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Minimal transition helper backed by the UI Toolkit scheduler. Elements that are not
    /// attached to a panel jump to the final value immediately, which keeps editor tests
    /// deterministic and reduced-motion calls synchronous (duration 0).
    /// </summary>
    public static class AetherAnimation
    {
        public static IVisualElementScheduledItem Animate(
            VisualElement host,
            float from,
            float to,
            int durationMs,
            Func<float, float> ease,
            Action<float> apply)
        {
            if (apply == null)
            {
                return null;
            }
            if (durationMs <= 0 || host == null || host.panel == null || ease == null)
            {
                apply(to);
                return null;
            }
            float startTime = Time.realtimeSinceStartup;
            IVisualElementScheduledItem item = null;
            item = host.schedule.Execute(() =>
            {
                float elapsedMs = (Time.realtimeSinceStartup - startTime) * 1000f;
                float t = Mathf.Clamp01(elapsedMs / durationMs);
                float value = from + (to - from) * ease(t);
                apply(value);
                if (t >= 1f && item != null)
                {
                    item.Pause();
                }
            });
            item.Every(16);
            return item;
        }

        public static void Cancel(IVisualElementScheduledItem item)
        {
            if (item != null)
            {
                item.Pause();
            }
        }
    }
}
