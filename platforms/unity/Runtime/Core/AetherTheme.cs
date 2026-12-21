// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aether.UI
{
    /// <summary>Light/dark semantic colour mode (tokens.paletteApi.themes).</summary>
    public enum AetherThemeMode
    {
        Light = 0,
        Dark = 1,
    }

    public static class AetherThemeModes
    {
        public static string Key(AetherThemeMode mode)
        {
            return mode == AetherThemeMode.Dark ? "dark" : "light";
        }

        public static AetherThemeMode FromKey(string key)
        {
            return !string.IsNullOrEmpty(key) && string.Equals(key.Trim(), "dark", StringComparison.OrdinalIgnoreCase)
                ? AetherThemeMode.Dark
                : AetherThemeMode.Light;
        }
    }

    public static class AetherThemeModeExtensions
    {
        public static string Key(this AetherThemeMode mode)
        {
            return AetherThemeModes.Key(mode);
        }
    }

    /// <summary>Spacing metrics (tokens.density).</summary>
    public enum AetherDensity
    {
        Compact = 0,
        Comfortable = 1,
        Spacious = 2,
    }

    public static class AetherDensities
    {
        public static string Key(AetherDensity density)
        {
            return AetherTokens.DensityInfo(density).Key;
        }

        public static AetherDensity FromKey(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string folded = key.Trim().ToLowerInvariant();
                if (folded == "compact")
                {
                    return AetherDensity.Compact;
                }
                if (folded == "spacious")
                {
                    return AetherDensity.Spacious;
                }
            }
            return AetherDensity.Comfortable;
        }

        public static AetherDensityInfo Info(AetherDensity density)
        {
            return AetherTokens.DensityInfo(density);
        }
    }

    public static class AetherDensityExtensions
    {
        public static string Key(this AetherDensity density)
        {
            return AetherDensities.Key(density);
        }

        public static AetherDensityInfo Info(this AetherDensity density)
        {
            return AetherTokens.DensityInfo(density);
        }
    }

    /// <summary>Typography roles (tokens.typography.roles).</summary>
    public enum AetherTypographyRole
    {
        Display = 0,
        PageTitle = 1,
        SectionTitle = 2,
        Body = 3,
        Control = 4,
        Caption = 5,
    }

    public static class AetherTypographyRoles
    {
        public static string Key(AetherTypographyRole role)
        {
            return AetherTokens.Typography(role).Key;
        }

        public static AetherTypographyRole FromKey(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string trimmed = key.Trim();
                string[] keys = { "display", "pageTitle", "sectionTitle", "body", "control", "caption" };
                for (int i = 0; i < keys.Length; i++)
                {
                    if (string.Equals(keys[i], trimmed, StringComparison.OrdinalIgnoreCase))
                    {
                        return (AetherTypographyRole)i;
                    }
                }
            }
            return AetherTypographyRole.Body;
        }

        public static AetherTypographySpec Spec(AetherTypographyRole role)
        {
            return AetherTokens.Typography(role);
        }
    }

    public static class AetherTypographyRoleExtensions
    {
        public static string Key(this AetherTypographyRole role)
        {
            return AetherTypographyRoles.Key(role);
        }

        public static AetherTypographySpec Spec(this AetherTypographyRole role)
        {
            return AetherTokens.Typography(role);
        }
    }

    /// <summary>Local component overrides; every explicit value wins over the theme's global value.</summary>
    public sealed class AetherOverrides
    {
        public AetherSurfaceMode? SurfaceMode { get; set; }
        public AetherTransparencyLevel? TransparencyLevel { get; set; }
        public AetherRadiusMode? RadiusMode { get; set; }
        public AetherContainerMode? ContainerMode { get; set; }

        private readonly Dictionary<AetherColorRole, Color> _colors = new Dictionary<AetherColorRole, Color>();

        public AetherOverrides WithSurfaceMode(AetherSurfaceMode mode)
        {
            SurfaceMode = mode;
            return this;
        }

        public AetherOverrides WithTransparencyLevel(AetherTransparencyLevel level)
        {
            TransparencyLevel = level;
            return this;
        }

        public AetherOverrides WithRadiusMode(AetherRadiusMode mode)
        {
            RadiusMode = mode;
            return this;
        }

        public AetherOverrides WithContainerMode(AetherContainerMode mode)
        {
            ContainerMode = mode;
            return this;
        }

        public AetherOverrides WithColor(AetherColorRole role, Color color)
        {
            _colors[role] = color;
            return this;
        }

        public AetherOverrides WithColor(AetherColorRole role, string hex)
        {
            return WithColor(role, AetherColor.FromHex(hex));
        }

        public bool TryGetColor(AetherColorRole role, out Color color)
        {
            return _colors.TryGetValue(role, out color);
        }
    }

    /// <summary>
    /// Immutable appearance configuration. Axes are independent: theme mode, palette,
    /// density, surface mode, transparency profile, radius grade, container shell switch,
    /// reduced transparency, high contrast, reduced motion and backdrop blur capability.
    /// </summary>
    public sealed class AetherTheme
    {
        private readonly Dictionary<AetherColorRole, Color> _colorOverrides;

        public AetherThemeMode Mode { get; private set; }
        public AetherPaletteName PaletteName { get; private set; }
        public AetherDensity Density { get; private set; }
        public AetherRadiusMode RadiusMode { get; private set; }
        public AetherSurfaceMode SurfaceMode { get; private set; }
        public AetherTransparencyLevel TransparencyLevel { get; private set; }
        public AetherContainerMode ContainerMode { get; private set; }
        public bool ReducedTransparency { get; private set; }
        public bool HighContrast { get; private set; }
        public bool ReducedMotion { get; private set; }
        public bool BackdropBlurAvailable { get; private set; }

        public AetherTheme(
            AetherThemeMode mode = AetherThemeMode.Light,
            AetherPaletteName paletteName = AetherPaletteName.Default,
            AetherDensity density = AetherDensity.Comfortable,
            AetherRadiusMode radiusMode = AetherRadiusMode.Default,
            AetherSurfaceMode surfaceMode = AetherSurfaceMode.Frosted,
            AetherTransparencyLevel transparencyLevel = AetherTransparencyLevel.Mica,
            AetherContainerMode containerMode = AetherContainerMode.Off,
            bool reducedTransparency = false,
            bool highContrast = false,
            bool reducedMotion = false,
            bool backdropBlurAvailable = false,
            IDictionary<AetherColorRole, Color> colorOverrides = null)
        {
            Mode = mode == AetherThemeMode.Dark ? AetherThemeMode.Dark : AetherThemeMode.Light;
            PaletteName = (int)paletteName >= 0 && (int)paletteName < AetherPalette.PaletteCount
                ? paletteName
                : AetherPaletteName.Default;
            Density = (int)density >= 0 && (int)density <= 2 ? density : AetherDensity.Comfortable;
            RadiusMode = (int)radiusMode >= 0 && (int)radiusMode <= 2 ? radiusMode : AetherRadiusMode.Default;
            SurfaceMode = (int)surfaceMode >= 0 && (int)surfaceMode <= 3 ? surfaceMode : AetherSurfaceMode.Frosted;
            TransparencyLevel = (int)transparencyLevel >= 0 && (int)transparencyLevel <= 3
                ? transparencyLevel
                : AetherTransparencyLevel.Mica;
            ContainerMode = containerMode == AetherContainerMode.On ? AetherContainerMode.On : AetherContainerMode.Off;
            ReducedTransparency = reducedTransparency;
            HighContrast = highContrast;
            ReducedMotion = reducedMotion;
            BackdropBlurAvailable = backdropBlurAvailable;
            _colorOverrides = colorOverrides != null
                ? new Dictionary<AetherColorRole, Color>(colorOverrides)
                : new Dictionary<AetherColorRole, Color>();
        }

        public static AetherTheme Defaults()
        {
            return new AetherTheme();
        }

        public static AetherTheme Default
        {
            get { return new AetherTheme(); }
        }

        public static AetherTheme Light()
        {
            return new AetherTheme();
        }

        public static AetherTheme Dark()
        {
            return new AetherTheme().WithMode(AetherThemeMode.Dark);
        }

        private AetherTheme Copy(
            AetherThemeMode? mode = null,
            AetherPaletteName? paletteName = null,
            AetherDensity? density = null,
            AetherRadiusMode? radiusMode = null,
            AetherSurfaceMode? surfaceMode = null,
            AetherTransparencyLevel? transparencyLevel = null,
            AetherContainerMode? containerMode = null,
            bool? reducedTransparency = null,
            bool? highContrast = null,
            bool? reducedMotion = null,
            bool? backdropBlurAvailable = null,
            Dictionary<AetherColorRole, Color> colorOverrides = null)
        {
            return new AetherTheme(
                mode ?? Mode,
                paletteName ?? PaletteName,
                density ?? Density,
                radiusMode ?? RadiusMode,
                surfaceMode ?? SurfaceMode,
                transparencyLevel ?? TransparencyLevel,
                containerMode ?? ContainerMode,
                reducedTransparency ?? ReducedTransparency,
                highContrast ?? HighContrast,
                reducedMotion ?? ReducedMotion,
                backdropBlurAvailable ?? BackdropBlurAvailable,
                colorOverrides ?? _colorOverrides);
        }

        public AetherTheme WithMode(AetherThemeMode mode)
        {
            return Copy(mode: mode);
        }

        public AetherTheme WithThemeMode(AetherThemeMode mode)
        {
            return Copy(mode: mode);
        }

        public AetherTheme WithPalette(AetherPaletteName paletteName)
        {
            return Copy(paletteName: paletteName);
        }

        public AetherTheme WithPaletteName(AetherPaletteName paletteName)
        {
            return Copy(paletteName: paletteName);
        }

        public AetherTheme WithDensity(AetherDensity density)
        {
            return Copy(density: density);
        }

        public AetherTheme WithRadiusMode(AetherRadiusMode radiusMode)
        {
            return Copy(radiusMode: radiusMode);
        }

        public AetherTheme WithSurfaceMode(AetherSurfaceMode surfaceMode)
        {
            return Copy(surfaceMode: surfaceMode);
        }

        public AetherTheme WithTransparencyLevel(AetherTransparencyLevel transparencyLevel)
        {
            return Copy(transparencyLevel: transparencyLevel);
        }

        public AetherTheme WithTransparency(AetherTransparencyLevel transparencyLevel)
        {
            return Copy(transparencyLevel: transparencyLevel);
        }

        public AetherTheme WithContainerMode(AetherContainerMode containerMode)
        {
            return Copy(containerMode: containerMode);
        }

        public AetherTheme WithReducedTransparency(bool reducedTransparency)
        {
            return Copy(reducedTransparency: reducedTransparency);
        }

        public AetherTheme WithHighContrast(bool highContrast)
        {
            return Copy(highContrast: highContrast);
        }

        public AetherTheme WithReducedMotion(bool reducedMotion)
        {
            return Copy(reducedMotion: reducedMotion);
        }

        public AetherTheme WithBackdropBlurAvailable(bool available)
        {
            return Copy(backdropBlurAvailable: available);
        }

        public AetherTheme WithSurfaceOverride(AetherSurfaceMode? value)
        {
            return value.HasValue ? Copy(surfaceMode: value.Value) : Copy();
        }

        public AetherTheme WithTransparencyOverride(AetherTransparencyLevel? value)
        {
            return value.HasValue ? Copy(transparencyLevel: value.Value) : Copy();
        }

        public AetherTheme WithRadiusOverride(AetherRadiusMode? value)
        {
            return value.HasValue ? Copy(radiusMode: value.Value) : Copy();
        }

        public AetherTheme WithContainerOverride(AetherContainerMode? value)
        {
            return value.HasValue ? Copy(containerMode: value.Value) : Copy();
        }

        public AetherTheme WithColorOverride(AetherColorRole role, Color color)
        {
            var colors = new Dictionary<AetherColorRole, Color>(_colorOverrides);
            colors[role] = color;
            return Copy(colorOverrides: colors);
        }

        public AetherTheme WithColorOverride(AetherColorRole role, string hex)
        {
            return WithColorOverride(role, AetherColor.FromHex(hex));
        }

        public AetherTheme WithoutColorOverride(AetherColorRole role)
        {
            if (!_colorOverrides.ContainsKey(role))
            {
                return Copy();
            }
            var colors = new Dictionary<AetherColorRole, Color>(_colorOverrides);
            colors.Remove(role);
            return Copy(colorOverrides: colors);
        }

        public AetherPalette Palette
        {
            get { return new AetherPalette(PaletteName, Mode); }
        }

        /// <summary>Resolve a semantic colour: local override > theme colour override > palette.</summary>
        public Color Color(AetherColorRole role, AetherOverrides overrides = null)
        {
            Color localColor;
            if (overrides != null && overrides.TryGetColor(role, out localColor))
            {
                return localColor;
            }
            Color themeColor;
            if (_colorOverrides.TryGetValue(role, out themeColor))
            {
                return themeColor;
            }
            return AetherPalette.Resolve(PaletteName, Mode, role);
        }

        public string ColorHex(AetherColorRole role, AetherOverrides overrides = null)
        {
            return AetherColor.ToHex(Color(role, overrides));
        }

        public AetherSurfaceResolution ResolveSurface(AetherOverrides overrides = null)
        {
            return AetherSurfaceResolver.Resolve(this, overrides: overrides);
        }

        public AetherContainerMode ResolveContainerMode(AetherContainerMode? localOverride = null)
        {
            return AetherSurfaceResolver.ResolveContainerMode(this, localOverride);
        }

        public AetherContainerMode ResolveContainerMode(AetherOverrides overrides)
        {
            return AetherSurfaceResolver.ResolveContainerMode(this, null, overrides);
        }

        public int ResolveRadius(AetherRadiusShape shape, AetherRadiusMode? localOverride = null)
        {
            return AetherRadius.Resolve(this, shape, localOverride);
        }

        public int ResolveRadiusWithOverrides(AetherRadiusShape shape, AetherOverrides overrides)
        {
            return AetherRadius.ResolveWithOverrides(this, shape, overrides);
        }
    }
}
