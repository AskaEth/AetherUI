// Aether UI · Unity 0.1.1
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;

namespace Aether.UI
{
    public readonly struct AetherShadow
    {
        public readonly float X;
        public readonly float Y;
        public readonly float Blur;
        public readonly float Spread;
        public readonly float Opacity;
        public readonly Color Color;

        public AetherShadow(float x, float y, float blur, float spread, string hexColor, float opacity)
        {
            X = x;
            Y = y;
            Blur = blur;
            Spread = spread;
            Opacity = opacity;
            Color = AetherColor.FromHex(hexColor);
        }
    }

    public readonly struct AetherSurfaceModeInfo
    {
        public readonly string Key;
        public readonly string LabelZh;
        public readonly string LabelEn;
        public readonly int Blur;
        public readonly float LightOpacity;
        public readonly float DarkOpacity;
        public readonly float ActionControlOpacity;
        public readonly float StatusControlOpacity;
        public readonly float LayerOpacityStep;

        public AetherSurfaceModeInfo(
            string key,
            string labelZh,
            string labelEn,
            int blur,
            float lightOpacity,
            float darkOpacity,
            float actionControlOpacity,
            float statusControlOpacity,
            float layerOpacityStep)
        {
            Key = key;
            LabelZh = labelZh;
            LabelEn = labelEn;
            Blur = blur;
            LightOpacity = lightOpacity;
            DarkOpacity = darkOpacity;
            ActionControlOpacity = actionControlOpacity;
            StatusControlOpacity = statusControlOpacity;
            LayerOpacityStep = layerOpacityStep;
        }

        public float Opacity(AetherThemeMode mode)
        {
            return mode == AetherThemeMode.Dark ? DarkOpacity : LightOpacity;
        }
    }

    public readonly struct AetherTransparencyInfo
    {
        public readonly string Key;
        public readonly string LabelZh;
        public readonly string LabelEn;
        public readonly float LightSoft;
        public readonly float DarkSoft;
        public readonly float LightFrosted;
        public readonly float DarkFrosted;
        public readonly float LightGlass;
        public readonly float DarkGlass;
        public readonly float LightAction;
        public readonly float DarkAction;
        public readonly float LightStatus;
        public readonly float DarkStatus;
        public readonly float LightTrack;
        public readonly float DarkTrack;
        public readonly float LightTableHead;
        public readonly float DarkTableHead;
        public readonly float LightTableRow;
        public readonly float DarkTableRow;
        public readonly float LightTableHover;
        public readonly float DarkTableHover;
        public readonly float LightTabHover;
        public readonly float DarkTabHover;
        public readonly float WashStartOpacity;
        public readonly float WashMiddleOpacity;
        public readonly float WashEndOpacity;
        public readonly float DialogBackdropOpacity;

        public AetherTransparencyInfo(
            string key,
            string labelZh,
            string labelEn,
            float lightSoft,
            float darkSoft,
            float lightFrosted,
            float darkFrosted,
            float lightGlass,
            float darkGlass,
            float lightAction,
            float darkAction,
            float lightStatus,
            float darkStatus,
            float lightTrack,
            float darkTrack,
            float lightTableHead,
            float darkTableHead,
            float lightTableRow,
            float darkTableRow,
            float lightTableHover,
            float darkTableHover,
            float lightTabHover,
            float darkTabHover,
            float washStart,
            float washMiddle,
            float washEnd,
            float dialogBackdrop)
        {
            Key = key;
            LabelZh = labelZh;
            LabelEn = labelEn;
            LightSoft = lightSoft;
            DarkSoft = darkSoft;
            LightFrosted = lightFrosted;
            DarkFrosted = darkFrosted;
            LightGlass = lightGlass;
            DarkGlass = darkGlass;
            LightAction = lightAction;
            DarkAction = darkAction;
            LightStatus = lightStatus;
            DarkStatus = darkStatus;
            LightTrack = lightTrack;
            DarkTrack = darkTrack;
            LightTableHead = lightTableHead;
            DarkTableHead = darkTableHead;
            LightTableRow = lightTableRow;
            DarkTableRow = darkTableRow;
            LightTableHover = lightTableHover;
            DarkTableHover = darkTableHover;
            LightTabHover = lightTabHover;
            DarkTabHover = darkTabHover;
            WashStartOpacity = washStart;
            WashMiddleOpacity = washMiddle;
            WashEndOpacity = washEnd;
            DialogBackdropOpacity = dialogBackdrop;
        }

        private static float Pick(float light, float dark, AetherThemeMode mode)
        {
            return mode == AetherThemeMode.Dark ? dark : light;
        }

        public float SoftOpacity(AetherThemeMode mode)
        {
            return Pick(LightSoft, DarkSoft, mode);
        }

        public float FrostedOpacity(AetherThemeMode mode)
        {
            return Pick(LightFrosted, DarkFrosted, mode);
        }

        public float GlassOpacity(AetherThemeMode mode)
        {
            return Pick(LightGlass, DarkGlass, mode);
        }

        public float ActionOpacity(AetherThemeMode mode)
        {
            return Pick(LightAction, DarkAction, mode);
        }

        public float StatusOpacity(AetherThemeMode mode)
        {
            return Pick(LightStatus, DarkStatus, mode);
        }

        public float TrackOpacity(AetherThemeMode mode)
        {
            return Pick(LightTrack, DarkTrack, mode);
        }

        public float TableHeadOpacity(AetherThemeMode mode)
        {
            return Pick(LightTableHead, DarkTableHead, mode);
        }

        public float TableRowOpacity(AetherThemeMode mode)
        {
            return Pick(LightTableRow, DarkTableRow, mode);
        }

        public float TableHoverOpacity(AetherThemeMode mode)
        {
            return Pick(LightTableHover, DarkTableHover, mode);
        }

        public float TabHoverOpacity(AetherThemeMode mode)
        {
            return Pick(LightTabHover, DarkTabHover, mode);
        }
    }

    public readonly struct AetherDensityInfo
    {
        public readonly string Key;
        public readonly int ControlHeight;
        public readonly int CardPadding;

        public AetherDensityInfo(string key, int controlHeight, int cardPadding)
        {
            Key = key;
            ControlHeight = controlHeight;
            CardPadding = cardPadding;
        }
    }

    public readonly struct AetherTypographySpec
    {
        public readonly string Key;
        public readonly int Size;
        public readonly int LineHeight;
        public readonly int Weight;

        public AetherTypographySpec(string key, int size, int lineHeight, int weight)
        {
            Key = key;
            Size = size;
            LineHeight = lineHeight;
            Weight = weight;
        }
    }

    /// <summary>Platform-neutral Aether Mist design values mirrored from foundations/tokens.json.</summary>
#if UNITY_6000_7_OR_NEWER
    // Design tables are shared across Play mode sessions and contain no scene state.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class AetherTokens
    {
        // tokens.name / tokens.version
        public const string DesignLanguageName = "Aether Mist";
        public const string DesignLanguageVersion = "0.1.0";
        public const string LibraryVersion = "0.1.1";
        public const string TokensSource = "foundations/tokens.json";
        public const string DesignLanguageTag = "language/v0.1.0";

        // tokens.defaults
        public const AetherThemeMode DefaultTheme = AetherThemeMode.Light;
        public const AetherDensity DefaultDensity = AetherDensity.Comfortable;
        public const AetherTransparencyLevel DefaultTransparency = AetherTransparencyLevel.Mica;
        public const AetherSurfaceMode DefaultSurface = AetherSurfaceMode.Frosted;
        public const string DefaultMaterial = "frosted";
        public const AetherRadiusMode DefaultRadiusMode = AetherRadiusMode.Default;
        public const AetherPaletteName DefaultPalette = AetherPaletteName.Default;
        public const AetherContainerMode DefaultContainerMode = AetherContainerMode.Off;

        // tokens.radius / tokens.radiusModes
        public const int RadiusSm = 8;
        public const int RadiusMd = 12;
        public const int RadiusLg = 16;
        public const int RadiusXl = 24;
        public const int RadiusSubtlePanel = 10;
        public const int RadiusSubtleControl = 6;
        public const int RadiusSubtleMicro = 3;
        public const int RadiusNone = 0;

        // tokens.spacing
        public static readonly int[] Spacing = { 4, 8, 12, 16, 24, 32, 48 };

        // tokens.lighting
        public const string LightingSource = "topLeft";
        public const string LightingDirection = "bottomRight";
        public const int LightingEdgeBlur = 0;
        public const float HighlightEnd = 0.56f;

        // tokens.ambient
        public const int AmbientBlurReference = 48;
        public const float AmbientWashStart = 0.12f;
        public const float AmbientWashMiddle = 0.05f;
        public const float AmbientWashEnd = 0.14f;
        public static readonly AetherColorRole[] AmbientColorRoles = { AetherColorRole.Mist, AetherColorRole.Peach };

        // tokens.controlGlass
        public const float ControlGlassActionOpacity = 0.84f;
        public const float ControlGlassStatusOpacityLight = 0.86f;
        public const float ControlGlassStatusOpacityDark = 0.86f;
        public const float ControlGlassTrackOpacityLight = 0.84f;
        public const float ControlGlassTrackOpacityDark = 0.84f;

        // tokens.surfaceModes.nestedLayers
        public const int NestedMaxDepth = 3;
        public const float NestedOpacityStepSolid = 0f;
        public const float NestedOpacityStepMica = 0.06f;
        public const float NestedOpacityStepFrosted = 0.08f;
        public const float NestedOpacityStepUltra = 0.06f;

        // tokens.reducedTransparency
        public const int ReducedBlur = 0;
        public const float ReducedFillOpacity = 1f;
        public const string ReducedAttributeValue = "reduced";

        // tokens.motion (durations in milliseconds)
        public const int MotionFastMs = 140;
        public const int MotionSlowMs = 220;
        public const int MotionReducedMs = 0;
        public static readonly float[] MotionEase = { 0.2f, 0.8f, 0.2f, 1f };
        public const float MotionPressScale = 0.98f;
        public const int MotionPressDurationMs = 80;
        public static readonly float[] MotionPressReleaseEase = { 0.22f, 1.4f, 0.42f, 1f };
        public const int MotionDynamicEnterMs = 220;
        public const int MotionDynamicExitMs = 140;
        public static readonly float[] MotionDynamicEnterEase = { 0.2f, 0.8f, 0.2f, 1f };
        public static readonly float[] MotionDynamicExitEase = { 0.4f, 0f, 1f, 1f };
        public const float MotionDynamicRise = 8f;
        public const float MotionDynamicScale = 0.96f;

        // tokens.typography.font
        public static readonly string[] FontCandidates =
        {
            "system-ui",
            "-apple-system",
            "Segoe UI",
            "PingFang SC",
            "Microsoft YaHei",
            "sans-serif",
        };

        private static readonly AetherShadow[] ShadowLight =
        {
            new AetherShadow(1f, 3f, 8f, 0f, "#272c5f", 0.04f),
            new AetherShadow(4f, 12f, 32f, -8f, "#272c5f", 0.09f),
        };

        private static readonly AetherShadow[] ShadowDark =
        {
            new AetherShadow(1f, 3f, 8f, 0f, "#040618", 0.12f),
            new AetherShadow(4f, 12f, 32f, -8f, "#040618", 0.22f),
        };

        private static readonly AetherShadow[] ShadowFloatLight =
        {
            new AetherShadow(2f, 5f, 14f, 0f, "#272c5f", 0.06f),
            new AetherShadow(6f, 20f, 56f, -10f, "#272c5f", 0.15f),
        };

        private static readonly AetherShadow[] ShadowFloatDark =
        {
            new AetherShadow(2f, 5f, 14f, 0f, "#040618", 0.18f),
            new AetherShadow(6f, 20f, 56f, -10f, "#040618", 0.38f),
        };

        private static readonly AetherShadow DirectionalLight = new AetherShadow(2f, 6f, 16f, -8f, "#2a4870", 0.22f);
        private static readonly AetherShadow DirectionalDark = new AetherShadow(2f, 6f, 16f, -8f, "#030c19", 0.42f);

        private static readonly AetherSurfaceModeInfo[] SurfaceModes =
        {
            new AetherSurfaceModeInfo("solid", "纯色", "Solid", 0, 1f, 1f, 1f, 1f, NestedOpacityStepSolid),
            new AetherSurfaceModeInfo("mica", "云母", "Mica", 10, 0.84f, 0.88f, 0.92f, 0.92f, NestedOpacityStepMica),
            new AetherSurfaceModeInfo("frosted", "磨砂玻璃", "Frosted glass", 20, 0.40f, 0.52f, 0.86f, 0.86f, NestedOpacityStepFrosted),
            new AetherSurfaceModeInfo("ultra", "高透玻璃", "Ultra-clear glass", 28, 0.18f, 0.30f, 0.82f, 0.82f, NestedOpacityStepUltra),
        };

        private static readonly AetherTransparencyInfo[] TransparencyInfos =
        {
            new AetherTransparencyInfo(
                "mica", "默认 · 云母", "Mica · Default",
                0.94f, 0.94f, 0.78f, 0.84f, 0.68f, 0.76f,
                0.84f, 0.88f, 0.86f, 0.86f, 0.84f, 0.84f,
                0.76f, 0.82f, 0.72f, 0.76f, 0.12f, 0.14f, 0.84f, 0.88f,
                0.12f, 0.05f, 0.14f, 0.42f),
            new AetherTransparencyInfo(
                "frosted", "半透明磨砂", "Frosted",
                0.90f, 0.92f, 0.52f, 0.62f, 0.42f, 0.54f,
                0.65f, 0.72f, 0.64f, 0.70f, 0.62f, 0.66f,
                0.58f, 0.64f, 0.48f, 0.56f, 0.08f, 0.10f, 0.64f, 0.72f,
                0.10f, 0.04f, 0.12f, 0.34f),
            new AetherTransparencyInfo(
                "ultra", "超高透明磨砂", "Ultra-clear frosted",
                0.82f, 0.86f, 0.28f, 0.38f, 0.20f, 0.30f,
                0.40f, 0.46f, 0.38f, 0.44f, 0.36f, 0.42f,
                0.36f, 0.42f, 0.28f, 0.34f, 0.06f, 0.07f, 0.38f, 0.44f,
                0.08f, 0.03f, 0.10f, 0.26f),
            new AetherTransparencyInfo(
                "reduced", "降低透明", "Reduced transparency",
                1f, 1f, 1f, 1f, 1f, 1f,
                1f, 1f, 1f, 1f, 1f, 1f,
                1f, 1f, 1f, 1f, 0.12f, 0.14f, 1f, 1f,
                0.12f, 0.05f, 0.14f, 0.42f),
        };

        private static readonly AetherDensityInfo[] DensityInfos =
        {
            new AetherDensityInfo("compact", 36, 16),
            new AetherDensityInfo("comfortable", 40, 24),
            new AetherDensityInfo("spacious", 44, 32),
        };

        private static readonly AetherTypographySpec[] TypographySpecs =
        {
            new AetherTypographySpec("display", 40, 52, 700),
            new AetherTypographySpec("pageTitle", 28, 38, 650),
            new AetherTypographySpec("sectionTitle", 20, 28, 650),
            new AetherTypographySpec("body", 16, 26, 400),
            new AetherTypographySpec("control", 14, 20, 500),
            new AetherTypographySpec("caption", 12, 18, 400),
        };

        public static string ThemeColorHex(AetherThemeMode mode, AetherColorRole role)
        {
            int ti = mode == AetherThemeMode.Dark ? 1 : 0;
            int ri = (int)role;
            if (ri < 0 || ri >= AetherPaletteData.RoleCount)
            {
                return "#000000";
            }
            return AetherPaletteData.ThemeHex[ti][ri];
        }

        public static Color ThemeColor(AetherThemeMode mode, AetherColorRole role)
        {
            return AetherColor.FromHex(ThemeColorHex(mode, role));
        }

        public static Color HighlightColor(AetherThemeMode mode)
        {
            return AetherColor.FromHex(mode == AetherThemeMode.Dark ? "#e6eaff" : "#ffffff");
        }

        public static float HighlightOpacity(AetherThemeMode mode)
        {
            return mode == AetherThemeMode.Dark ? 0.04f : 0.18f;
        }

        public static float ThemeFillOpacity(AetherThemeMode mode, string materialKey)
        {
            bool dark = mode == AetherThemeMode.Dark;
            switch ((materialKey ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "solid":
                    return 1f;
                case "soft":
                    return 0.94f;
                case "frosted":
                    return dark ? 0.84f : 0.78f;
                case "glass":
                    return dark ? 0.76f : 0.68f;
                default:
                    return 1f;
            }
        }

        public static string MaterialColorRoleKey(string materialKey)
        {
            switch ((materialKey ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "soft":
                    return "soft";
                default:
                    return "surface";
            }
        }

        public static int MaterialBlur(string materialKey)
        {
            switch ((materialKey ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "soft":
                    return 8;
                case "frosted":
                    return 20;
                case "glass":
                    return 28;
                default:
                    return 0;
            }
        }

        public static AetherShadow[] Shadows(AetherThemeMode mode)
        {
            return mode == AetherThemeMode.Dark ? ShadowDark : ShadowLight;
        }

        public static AetherShadow[] ShadowsFloat(AetherThemeMode mode)
        {
            return mode == AetherThemeMode.Dark ? ShadowFloatDark : ShadowFloatLight;
        }

        public static AetherShadow ShadowDirectional(AetherThemeMode mode)
        {
            return mode == AetherThemeMode.Dark ? DirectionalDark : DirectionalLight;
        }

        public static AetherColorRole TintPair(AetherColorRole tint)
        {
            switch (tint)
            {
                case AetherColorRole.Mist:
                    return AetherColorRole.Peach;
                case AetherColorRole.Iris:
                    return AetherColorRole.Iris;
                case AetherColorRole.Peach:
                    return AetherColorRole.Peach;
                case AetherColorRole.Mint:
                    return AetherColorRole.Mint;
                default:
                    return AetherColorRole.Peach;
            }
        }

        public static AetherColorRole NestedTint(int depth)
        {
            if (depth == 1)
            {
                return AetherColorRole.Mist;
            }
            if (depth == 2)
            {
                return AetherColorRole.Iris;
            }
            if (depth == 3)
            {
                return AetherColorRole.Peach;
            }
            return AetherColorRole.Mist;
        }

        public static float NestedMix(int depth)
        {
            if (depth == 1)
            {
                return 0.12f;
            }
            if (depth == 2)
            {
                return 0.18f;
            }
            if (depth == 3)
            {
                return 0.22f;
            }
            return 0f;
        }

        public static Color ActionInk(AetherThemeMode mode)
        {
            return AetherColor.FromHex(mode == AetherThemeMode.Dark ? "#d3edff" : "#042a53");
        }

        public static Color DangerInk(AetherThemeMode mode)
        {
            return AetherColor.FromHex(mode == AetherThemeMode.Dark ? "#ffa9b7" : "#891939");
        }

        public static Color TrackInk(AetherThemeMode mode)
        {
            return AetherColor.FromHex(mode == AetherThemeMode.Dark ? "#f2f5ff" : "#111b33");
        }

        public static AetherSurfaceModeInfo SurfaceModeInfo(AetherSurfaceMode mode)
        {
            int index = (int)mode;
            if (index < 0 || index >= SurfaceModes.Length)
            {
                index = (int)AetherSurfaceMode.Frosted;
            }
            return SurfaceModes[index];
        }

        public static float SurfaceOpacity(AetherSurfaceMode mode, AetherThemeMode themeMode)
        {
            return SurfaceModeInfo(mode).Opacity(themeMode);
        }

        public static int SurfaceBlur(AetherSurfaceMode mode)
        {
            return SurfaceModeInfo(mode).Blur;
        }

        public static float SurfaceActionControlOpacity(AetherSurfaceMode mode)
        {
            return SurfaceModeInfo(mode).ActionControlOpacity;
        }

        public static float SurfaceStatusControlOpacity(AetherSurfaceMode mode)
        {
            return SurfaceModeInfo(mode).StatusControlOpacity;
        }

        public static float SurfaceLayerOpacityStep(AetherSurfaceMode mode)
        {
            return SurfaceModeInfo(mode).LayerOpacityStep;
        }

        public static AetherTransparencyInfo TransparencyInfo(AetherTransparencyLevel level)
        {
            int index = (int)level;
            if (index < 0 || index >= TransparencyInfos.Length)
            {
                index = (int)AetherTransparencyLevel.Mica;
            }
            return TransparencyInfos[index];
        }

        public static AetherDensityInfo DensityInfo(AetherDensity density)
        {
            int index = (int)density;
            if (index < 0 || index >= DensityInfos.Length)
            {
                index = (int)AetherDensity.Comfortable;
            }
            return DensityInfos[index];
        }

        public static AetherTypographySpec Typography(AetherTypographyRole role)
        {
            int index = (int)role;
            if (index < 0 || index >= TypographySpecs.Length)
            {
                index = (int)AetherTypographyRole.Body;
            }
            return TypographySpecs[index];
        }

        public static int MotionFastMsFor(bool reduced)
        {
            return reduced ? MotionReducedMs : MotionFastMs;
        }

        public static int MotionSlowMsFor(bool reduced)
        {
            return reduced ? MotionReducedMs : MotionSlowMs;
        }

        public static int MotionPressDurationFor(bool reduced)
        {
            return reduced ? MotionReducedMs : MotionPressDurationMs;
        }

        public static float MotionPressScaleFor(bool reduced)
        {
            return reduced ? 1f : MotionPressScale;
        }

        public static int MotionEnterMsFor(bool reduced)
        {
            return reduced ? MotionReducedMs : MotionDynamicEnterMs;
        }

        public static int MotionExitMsFor(bool reduced)
        {
            return reduced ? MotionReducedMs : MotionDynamicExitMs;
        }

        public static float MotionDynamicRiseFor(bool reduced)
        {
            return reduced ? 0f : MotionDynamicRise;
        }

        public static float MotionDynamicScaleFor(bool reduced)
        {
            return reduced ? 1f : MotionDynamicScale;
        }
    }
}
