// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;

namespace Aether.UI
{
    /// <summary>Surface material axis (tokens.surfaceModes.values).</summary>
    public enum AetherSurfaceMode
    {
        Solid = 0,
        Mica = 1,
        Frosted = 2,
        Ultra = 3,
    }

    /// <summary>Transparency profile axis (tokens.transparencyLevels + reducedTransparency).</summary>
    public enum AetherTransparencyLevel
    {
        Mica = 0,
        Frosted = 1,
        Ultra = 2,
        Reduced = 3,
    }

    /// <summary>Container shell switch (data-ae-container); default OFF.</summary>
    public enum AetherContainerMode
    {
        Off = 0,
        On = 1,
    }

    public static class AetherSurfaceModes
    {
        public static readonly string[] Keys = { "solid", "mica", "frosted", "ultra" };

        public static string Key(AetherSurfaceMode mode)
        {
            return AetherTokens.SurfaceModeInfo(mode).Key;
        }

        public static string LabelZh(AetherSurfaceMode mode)
        {
            return AetherTokens.SurfaceModeInfo(mode).LabelZh;
        }

        public static string LabelEn(AetherSurfaceMode mode)
        {
            return AetherTokens.SurfaceModeInfo(mode).LabelEn;
        }

        /// <summary>Unknown surface keys fall back to frosted (tokens.surfaceModes.default).</summary>
        public static AetherSurfaceMode FromKey(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string folded = key.Trim().ToLowerInvariant();
                for (int i = 0; i < Keys.Length; i++)
                {
                    if (Keys[i] == folded)
                    {
                        return (AetherSurfaceMode)i;
                    }
                }
            }
            return AetherSurfaceMode.Frosted;
        }

        public static float Opacity(AetherSurfaceMode mode, AetherThemeMode themeMode)
        {
            return AetherTokens.SurfaceOpacity(mode, themeMode);
        }

        public static int Blur(AetherSurfaceMode mode)
        {
            return AetherTokens.SurfaceBlur(mode);
        }
    }

    public static class AetherSurfaceModeExtensions
    {
        public static string Key(this AetherSurfaceMode mode)
        {
            return AetherSurfaceModes.Key(mode);
        }

        public static int Blur(this AetherSurfaceMode mode)
        {
            return AetherSurfaceModes.Blur(mode);
        }

        public static float Opacity(this AetherSurfaceMode mode, AetherThemeMode themeMode)
        {
            return AetherSurfaceModes.Opacity(mode, themeMode);
        }

        public static float ActionControlOpacity(this AetherSurfaceMode mode)
        {
            return AetherTokens.SurfaceActionControlOpacity(mode);
        }

        public static float StatusControlOpacity(this AetherSurfaceMode mode)
        {
            return AetherTokens.SurfaceStatusControlOpacity(mode);
        }

        public static float LayerOpacityStep(this AetherSurfaceMode mode)
        {
            return AetherTokens.SurfaceLayerOpacityStep(mode);
        }
    }

    public static class AetherTransparencyLevels
    {
        public static readonly string[] Keys = { "mica", "frosted", "ultra", "reduced" };

        public static string Key(AetherTransparencyLevel level)
        {
            return AetherTokens.TransparencyInfo(level).Key;
        }

        public static string LabelZh(AetherTransparencyLevel level)
        {
            return AetherTokens.TransparencyInfo(level).LabelZh;
        }

        public static string LabelEn(AetherTransparencyLevel level)
        {
            return AetherTokens.TransparencyInfo(level).LabelEn;
        }

        public static bool IsReduced(AetherTransparencyLevel level)
        {
            return level == AetherTransparencyLevel.Reduced;
        }

        /// <summary>Unknown transparency keys fall back to mica (tokens.transparencyLevels.default).</summary>
        public static AetherTransparencyLevel FromKey(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string folded = key.Trim().ToLowerInvariant();
                for (int i = 0; i < Keys.Length; i++)
                {
                    if (Keys[i] == folded)
                    {
                        return (AetherTransparencyLevel)i;
                    }
                }
            }
            return AetherTransparencyLevel.Mica;
        }
    }

    public static class AetherTransparencyLevelExtensions
    {
        public static string Key(this AetherTransparencyLevel level)
        {
            return AetherTransparencyLevels.Key(level);
        }

        public static bool IsReduced(this AetherTransparencyLevel level)
        {
            return AetherTransparencyLevels.IsReduced(level);
        }
    }

    public static class AetherContainerModes
    {
        public static string Key(AetherContainerMode mode)
        {
            return mode == AetherContainerMode.On ? "on" : "off";
        }

        public static bool IsOn(AetherContainerMode mode)
        {
            return mode == AetherContainerMode.On;
        }

        /// <summary>Unknown container keys fall back to off (default).</summary>
        public static AetherContainerMode FromKey(string key)
        {
            return !string.IsNullOrEmpty(key) && string.Equals(key.Trim(), "on", StringComparison.OrdinalIgnoreCase)
                ? AetherContainerMode.On
                : AetherContainerMode.Off;
        }
    }

    public static class AetherContainerModeExtensions
    {
        public static string Key(this AetherContainerMode mode)
        {
            return AetherContainerModes.Key(mode);
        }

        public static bool IsOn(this AetherContainerMode mode)
        {
            return AetherContainerModes.IsOn(mode);
        }
    }

    /// <summary>Resolved surface parameters returned by <see cref="AetherSurfaceResolver"/>.</summary>
    public readonly struct AetherSurfaceResolution
    {
        public AetherSurfaceMode SurfaceMode { get; }
        public AetherTransparencyLevel TransparencyLevel { get; }
        public AetherThemeMode ThemeMode { get; }
        public AetherContainerMode ContainerMode { get; }
        public bool ContainerShellEnabled { get; }
        public bool Translucent { get; }
        public bool IsSolidSurface { get; }
        public bool IsFallback { get; }
        public bool ReducedTransparencyFallback { get; }
        public bool HighContrastFallback { get; }
        public bool BlurUnavailableFallback { get; }
        public float FillOpacity { get; }
        public int BlurRadius { get; }
        public bool NeedsBlur { get; }
        public float ActionOpacity { get; }
        public float StatusOpacity { get; }
        public float SoftOpacity { get; }
        public float TrackOpacity { get; }
        public float TableHeadOpacity { get; }
        public float TableRowOpacity { get; }
        public float TableHoverOpacity { get; }
        public float TabHoverOpacity { get; }
        public float WashStartOpacity { get; }
        public float WashMiddleOpacity { get; }
        public float WashEndOpacity { get; }
        public float DialogBackdropOpacity { get; }
        public Color SurfaceColor { get; }
        public Color FillColor { get; }

        public AetherSurfaceResolution(
            AetherSurfaceMode surfaceMode,
            AetherTransparencyLevel transparencyLevel,
            AetherThemeMode themeMode,
            AetherContainerMode containerMode,
            bool translucent,
            bool isSolidSurface,
            bool isFallback,
            bool reducedTransparencyFallback,
            bool highContrastFallback,
            bool blurUnavailableFallback,
            float fillOpacity,
            int blurRadius,
            float actionOpacity,
            float statusOpacity,
            float softOpacity,
            float trackOpacity,
            float tableHeadOpacity,
            float tableRowOpacity,
            float tableHoverOpacity,
            float tabHoverOpacity,
            float washStartOpacity,
            float washMiddleOpacity,
            float washEndOpacity,
            float dialogBackdropOpacity,
            Color surfaceColor,
            Color fillColor)
        {
            SurfaceMode = surfaceMode;
            TransparencyLevel = transparencyLevel;
            ThemeMode = themeMode;
            ContainerMode = containerMode;
            ContainerShellEnabled = containerMode == AetherContainerMode.On;
            Translucent = translucent;
            IsSolidSurface = isSolidSurface;
            IsFallback = isFallback;
            ReducedTransparencyFallback = reducedTransparencyFallback;
            HighContrastFallback = highContrastFallback;
            BlurUnavailableFallback = blurUnavailableFallback;
            FillOpacity = fillOpacity;
            BlurRadius = blurRadius;
            NeedsBlur = translucent && blurRadius > 0;
            ActionOpacity = actionOpacity;
            StatusOpacity = statusOpacity;
            SoftOpacity = softOpacity;
            TrackOpacity = trackOpacity;
            TableHeadOpacity = tableHeadOpacity;
            TableRowOpacity = tableRowOpacity;
            TableHoverOpacity = tableHoverOpacity;
            TabHoverOpacity = tabHoverOpacity;
            WashStartOpacity = washStartOpacity;
            WashMiddleOpacity = washMiddleOpacity;
            WashEndOpacity = washEndOpacity;
            DialogBackdropOpacity = dialogBackdropOpacity;
            SurfaceColor = surfaceColor;
            FillColor = fillColor;
        }
    }

    /// <summary>
    /// Composes surface mode, transparency profile and reduced/high-contrast accessibility fallbacks.
    /// ContainerMode is resolved here as an independent axis and never alters surface opacity or blur.
    /// </summary>
    public static class AetherSurfaceResolver
    {
        private static AetherSurfaceMode NormalizeSurface(AetherSurfaceMode mode)
        {
            int index = (int)mode;
            return index >= 0 && index <= 3 ? mode : AetherSurfaceMode.Frosted;
        }

        private static AetherTransparencyLevel NormalizeTransparency(AetherTransparencyLevel level)
        {
            int index = (int)level;
            return index >= 0 && index <= 3 ? level : AetherTransparencyLevel.Mica;
        }

        /// <summary>
        /// Computes the effective surface style. Local overrides win over the theme.
        /// Translucency requires host backdrop blur, no reduced-transparency request, no high-contrast
        /// mode, a non-solid surface and a non-reduced transparency level; otherwise an opaque
        /// accessibility fallback applies (fill 1, blur 0).
        /// </summary>
        public static AetherSurfaceResolution Resolve(
            AetherTheme theme,
            AetherSurfaceMode? surfaceOverride = null,
            AetherTransparencyLevel? transparencyOverride = null,
            AetherContainerMode? containerOverride = null,
            AetherOverrides overrides = null)
        {
            if (theme == null)
            {
                theme = AetherTheme.Defaults();
            }
            if (overrides != null)
            {
                if (!surfaceOverride.HasValue)
                {
                    surfaceOverride = overrides.SurfaceMode;
                }
                if (!transparencyOverride.HasValue)
                {
                    transparencyOverride = overrides.TransparencyLevel;
                }
                if (!containerOverride.HasValue)
                {
                    containerOverride = overrides.ContainerMode;
                }
            }

            AetherSurfaceMode surface = NormalizeSurface(surfaceOverride ?? theme.SurfaceMode);
            AetherTransparencyLevel transparency = NormalizeTransparency(transparencyOverride ?? theme.TransparencyLevel);
            AetherContainerMode container = containerOverride ?? theme.ContainerMode;
            AetherThemeMode mode = theme.Mode;

            bool reducedFallback = theme.ReducedTransparency || transparency == AetherTransparencyLevel.Reduced;
            bool highContrastFallback = theme.HighContrast;
            bool solidSurface = surface == AetherSurfaceMode.Solid;
            bool blurUnavailableFallback = !highContrastFallback
                && !reducedFallback
                && !solidSurface
                && !theme.BackdropBlurAvailable;
            bool translucent = !highContrastFallback
                && !reducedFallback
                && !solidSurface
                && theme.BackdropBlurAvailable;

            AetherSurfaceModeInfo surfaceInfo = AetherTokens.SurfaceModeInfo(surface);
            AetherTransparencyInfo levelInfo = AetherTokens.TransparencyInfo(transparency);

            float fillOpacity = 1f;
            int blurRadius = 0;
            float actionOpacity = 1f;
            float statusOpacity = 1f;
            float softOpacity = 1f;
            float trackOpacity = 1f;
            float tableHeadOpacity = 1f;
            float tableRowOpacity = 1f;
            float tableHoverOpacity = 0f;
            float tabHoverOpacity = 1f;
            float washStart = 0f;
            float washMiddle = 0f;
            float washEnd = 0f;
            float dialogBackdrop = 0f;

            if (translucent)
            {
                fillOpacity = AetherTokens.SurfaceOpacity(surface, mode);
                blurRadius = AetherTokens.SurfaceBlur(surface);
                actionOpacity = Mathf.Min(1f, Mathf.Max(surfaceInfo.ActionControlOpacity, levelInfo.ActionOpacity(mode)));
                statusOpacity = Mathf.Min(1f, Mathf.Max(surfaceInfo.StatusControlOpacity, levelInfo.StatusOpacity(mode)));
                softOpacity = levelInfo.SoftOpacity(mode);
                trackOpacity = levelInfo.TrackOpacity(mode);
                tableHeadOpacity = levelInfo.TableHeadOpacity(mode);
                tableRowOpacity = levelInfo.TableRowOpacity(mode);
                tableHoverOpacity = levelInfo.TableHoverOpacity(mode);
                tabHoverOpacity = levelInfo.TabHoverOpacity(mode);
                washStart = levelInfo.WashStartOpacity;
                washMiddle = levelInfo.WashMiddleOpacity;
                washEnd = levelInfo.WashEndOpacity;
                dialogBackdrop = levelInfo.DialogBackdropOpacity;
            }
            else if (highContrastFallback)
            {
                washStart = 0f;
                washMiddle = 0f;
                washEnd = 0f;
                dialogBackdrop = 0f;
                tableHoverOpacity = 0f;
            }
            else
            {
                AetherTransparencyLevel washLevel = transparency == AetherTransparencyLevel.Reduced
                    ? AetherTransparencyLevel.Mica
                    : transparency;
                AetherTransparencyInfo washInfo = AetherTokens.TransparencyInfo(washLevel);
                tableHoverOpacity = washInfo.TableHoverOpacity(mode);
                washStart = washInfo.WashStartOpacity;
                washMiddle = washInfo.WashMiddleOpacity;
                washEnd = washInfo.WashEndOpacity;
                dialogBackdrop = washInfo.DialogBackdropOpacity;
            }

            bool isFallback = reducedFallback || highContrastFallback || blurUnavailableFallback;
            Color surfaceColor = theme.Color(AetherColorRole.Surface, overrides);
            Color fillColor = AetherColor.WithAlpha(surfaceColor, fillOpacity);

            return new AetherSurfaceResolution(
                surface,
                transparency,
                mode,
                container,
                translucent,
                solidSurface,
                isFallback,
                reducedFallback,
                highContrastFallback,
                blurUnavailableFallback,
                fillOpacity,
                blurRadius,
                actionOpacity,
                statusOpacity,
                softOpacity,
                trackOpacity,
                tableHeadOpacity,
                tableRowOpacity,
                tableHoverOpacity,
                tabHoverOpacity,
                washStart,
                washMiddle,
                washEnd,
                dialogBackdrop,
                surfaceColor,
                fillColor);
        }

        /// <summary>Local container override wins over theme; otherwise the theme value (default OFF) applies.</summary>
        public static AetherContainerMode ResolveContainerMode(
            AetherTheme theme,
            AetherContainerMode? localOverride = null,
            AetherOverrides overrides = null)
        {
            if (localOverride.HasValue)
            {
                return localOverride.Value;
            }
            if (overrides != null && overrides.ContainerMode.HasValue)
            {
                return overrides.ContainerMode.Value;
            }
            return theme != null ? theme.ContainerMode : AetherContainerMode.Off;
        }
    }
}
