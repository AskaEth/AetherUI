// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>Resolved surface plus the explicit UI Toolkit fallback markers.</summary>
    public readonly struct AetherSurfaceApplication
    {
        public AetherSurfaceResolution Resolution { get; }
        public Color SurfaceColor { get; }
        public Color FillColor { get; }
        public float FillOpacity { get; }
        public int RequestedBlurRadius { get; }
        public int AppliedBlurRadius { get; }
        public bool BackdropBlurSupported { get; }
        public bool BackdropBlurFallback { get; }
        public bool TranslucentFillUsed { get; }
        public bool OpaqueFallback { get; }
        public string FallbackReason { get; }

        public AetherSurfaceMode SurfaceMode { get { return Resolution.SurfaceMode; } }
        public AetherTransparencyLevel TransparencyLevel { get { return Resolution.TransparencyLevel; } }
        public AetherThemeMode ThemeMode { get { return Resolution.ThemeMode; } }
        public AetherContainerMode ContainerMode { get { return Resolution.ContainerMode; } }
        public bool Translucent { get { return Resolution.Translucent; } }
        public bool IsFallback { get { return Resolution.IsFallback; } }

        public AetherSurfaceApplication(
            AetherSurfaceResolution resolution,
            Color surfaceColor,
            Color fillColor,
            float fillOpacity,
            int requestedBlurRadius,
            int appliedBlurRadius,
            bool backdropBlurSupported,
            bool backdropBlurFallback,
            bool translucentFillUsed,
            bool opaqueFallback,
            string fallbackReason)
        {
            Resolution = resolution;
            SurfaceColor = surfaceColor;
            FillColor = fillColor;
            FillOpacity = fillOpacity;
            RequestedBlurRadius = requestedBlurRadius;
            AppliedBlurRadius = appliedBlurRadius;
            BackdropBlurSupported = backdropBlurSupported;
            BackdropBlurFallback = backdropBlurFallback;
            TranslucentFillUsed = translucentFillUsed;
            OpaqueFallback = opaqueFallback;
            FallbackReason = fallbackReason ?? "none";
        }
    }

    /// <summary>
    /// UI Toolkit visual foundation shared by Aether components: surface application,
    /// backdrop-blur fallback marking, radii, typography, transitions and colour helpers.
    /// Aether never draws solid borders or inner shadows; elevation uses the soft tinted fill.
    /// </summary>
    public static class AetherStyle
    {
        public const string LibraryVersion = AetherTokens.LibraryVersion;
        public const string DesignLanguageTag = AetherTokens.DesignLanguageTag;
        public const float DisabledOpacity = 0.55f;
        public const float FocusStrokeWidth = 2f;
        public const float HighContrastStrokeWidth = 3f;
        public const float FocusHighlightAlpha = 0.95f;
        public const float LightFillFocusAlpha = 0.55f;
        public const float FillLuminanceThreshold = 0.5f;
        public const float FocusRingOutsideInset = 2f;
        public const float FocusRingInsideInset = 2f;
        public const bool BackdropBlurSupported = false;
        public const string BackdropBlurFallbackNote =
            "UI Toolkit has no backdrop blur. Surfaces apply the resolved fill (translucent or opaque) with blur 0 and mark BackdropBlurFallback.";

        public static AetherSurfaceApplication ApplySurface(AetherSurfaceResolution resolution)
        {
            bool blurRequested = resolution.NeedsBlur || resolution.BlurRadius > 0;
            bool blurFallback = !BackdropBlurSupported && (blurRequested || resolution.IsFallback);
            string reason = "none";
            if (resolution.HighContrastFallback)
            {
                reason = "high-contrast";
            }
            else if (resolution.ReducedTransparencyFallback)
            {
                reason = "reduced-transparency";
            }
            else if (resolution.BlurUnavailableFallback)
            {
                reason = "host-backdrop-unavailable";
            }
            else if (blurRequested)
            {
                reason = "ui-toolkit-no-backdrop-blur";
            }
            else if (resolution.IsSolidSurface)
            {
                reason = "solid";
            }
            else if (resolution.IsFallback)
            {
                reason = "fallback";
            }

            bool opaque = resolution.FillOpacity >= 0.999f;
            return new AetherSurfaceApplication(
                resolution,
                resolution.SurfaceColor,
                resolution.FillColor,
                resolution.FillOpacity,
                resolution.BlurRadius,
                0,
                BackdropBlurSupported,
                blurFallback,
                !opaque,
                opaque,
                reason);
        }

        public static void SetRadius(VisualElement element, float radiusPx)
        {
            if (element == null)
            {
                return;
            }
            Length length = new Length(Mathf.Max(0f, radiusPx), LengthUnit.Pixel);
            element.style.borderTopLeftRadius = length;
            element.style.borderTopRightRadius = length;
            element.style.borderBottomLeftRadius = length;
            element.style.borderBottomRightRadius = length;
        }

        public static void SetBorderless(VisualElement element)
        {
            if (element == null)
            {
                return;
            }
            element.style.borderTopWidth = 0;
            element.style.borderRightWidth = 0;
            element.style.borderBottomWidth = 0;
            element.style.borderLeftWidth = 0;
            element.style.borderTopColor = Color.clear;
            element.style.borderRightColor = Color.clear;
            element.style.borderBottomColor = Color.clear;
            element.style.borderLeftColor = Color.clear;
        }

        public static void ApplyText(TextElement element, AetherTypographySpec spec, Color color)
        {
            if (element == null)
            {
                return;
            }
            element.style.fontSize = spec.Size;
            element.style.color = color;
            element.style.unityFontStyleAndWeight = spec.Weight >= 600 ? FontStyle.Bold : FontStyle.Normal;
            element.style.marginTop = 0;
            element.style.marginRight = 0;
            element.style.marginBottom = 0;
            element.style.marginLeft = 0;
            element.style.paddingTop = 0;
            element.style.paddingRight = 0;
            element.style.paddingBottom = 0;
            element.style.paddingLeft = 0;
            element.style.whiteSpace = WhiteSpace.Normal;
        }

        public static void ApplyTextColor(TextElement element, Color color)
        {
            if (element != null)
            {
                element.style.color = color;
            }
        }

        public static void ApplyTransitions(VisualElement element, int durationMs)
        {
            if (element == null)
            {
                return;
            }
            int clamped = Mathf.Max(0, durationMs);
            List<TimeValue> times = new List<TimeValue> { new TimeValue(clamped, TimeUnit.Millisecond) };
            element.style.transitionDuration = new StyleList<TimeValue>(times);
            List<StylePropertyName> properties = new List<StylePropertyName>
            {
                new StylePropertyName("background-color"),
                new StylePropertyName("color"),
                new StylePropertyName("opacity"),
                new StylePropertyName("border-color"),
            };
            element.style.transitionProperty = new StyleList<StylePropertyName>(properties);
        }

        public static float HoverOverlayOpacity(AetherSurfaceMode mode, AetherThemeMode themeMode)
        {
            bool dark = themeMode == AetherThemeMode.Dark;
            if (mode == AetherSurfaceMode.Ultra)
            {
                return dark ? 0.07f : 0.06f;
            }
            if (mode == AetherSurfaceMode.Frosted)
            {
                return dark ? 0.10f : 0.08f;
            }
            return dark ? 0.14f : 0.12f;
        }

        public static float PressedOverlayOpacity(float hoverOpacity)
        {
            return Mathf.Min(0.2f, hoverOpacity * 2f);
        }

        public static Color Over(Color baseFill, Color overlay, float alpha)
        {
            return AetherColor.Over(AetherColor.WithAlpha(overlay, alpha), baseFill);
        }

        public static Color WithOpacity(Color color, float opacity)
        {
            return new Color(color.r, color.g, color.b, Mathf.Clamp01(opacity));
        }

        public static Color MixLighten(Color color, float amount)
        {
            return AetherColor.Mix(color, Color.white, amount);
        }

        public static Color MixDarken(Color color, float amount)
        {
            return AetherColor.Mix(color, Color.black, amount);
        }
    }
}
