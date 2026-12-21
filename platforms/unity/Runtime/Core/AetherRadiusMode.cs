// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;

namespace Aether.UI
{
    /// <summary>Global/local radius grade (tokens.radiusModes).</summary>
    public enum AetherRadiusMode
    {
        Default = 0,
        Subtle = 1,
        None = 2,
    }

    /// <summary>Radius buckets used by components.</summary>
    public enum AetherRadiusShape
    {
        Panel = 0,
        Control = 1,
        Micro = 2,
    }

    public static class AetherRadiusModes
    {
        public static string Key(AetherRadiusMode mode)
        {
            if (mode == AetherRadiusMode.Subtle)
            {
                return "subtle";
            }
            if (mode == AetherRadiusMode.None)
            {
                return "none";
            }
            return "default";
        }

        public static AetherRadiusMode FromKey(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string folded = key.Trim().ToLowerInvariant();
                if (folded == "subtle")
                {
                    return AetherRadiusMode.Subtle;
                }
                if (folded == "none")
                {
                    return AetherRadiusMode.None;
                }
            }
            return AetherRadiusMode.Default;
        }

        public static string ShapeKey(AetherRadiusShape shape)
        {
            if (shape == AetherRadiusShape.Control)
            {
                return "control";
            }
            if (shape == AetherRadiusShape.Micro)
            {
                return "micro";
            }
            return "panel";
        }

        public static AetherRadiusShape ShapeFromKey(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string folded = key.Trim().ToLowerInvariant();
                if (folded == "control")
                {
                    return AetherRadiusShape.Control;
                }
                if (folded == "micro")
                {
                    return AetherRadiusShape.Micro;
                }
            }
            return AetherRadiusShape.Panel;
        }
    }

    public static class AetherRadius
    {
        public const int DefaultPanel = AetherTokens.RadiusXl;
        public const int DefaultControl = AetherTokens.RadiusMd;
        public const int DefaultMicro = AetherTokens.RadiusSm;
        public const int SubtlePanel = AetherTokens.RadiusSubtlePanel;
        public const int SubtleControl = AetherTokens.RadiusSubtleControl;
        public const int SubtleMicro = AetherTokens.RadiusSubtleMicro;
        public const int None = AetherTokens.RadiusNone;

        public static int Resolve(AetherRadiusMode mode, AetherRadiusShape shape)
        {
            if (mode == AetherRadiusMode.None)
            {
                return None;
            }
            if (mode == AetherRadiusMode.Subtle)
            {
                if (shape == AetherRadiusShape.Control)
                {
                    return SubtleControl;
                }
                if (shape == AetherRadiusShape.Micro)
                {
                    return SubtleMicro;
                }
                return SubtlePanel;
            }
            if (shape == AetherRadiusShape.Control)
            {
                return DefaultControl;
            }
            if (shape == AetherRadiusShape.Micro)
            {
                return DefaultMicro;
            }
            return DefaultPanel;
        }

        /// <summary>Local radius override wins over the theme; otherwise the theme grade applies.</summary>
        public static int Resolve(AetherTheme theme, AetherRadiusShape shape, AetherRadiusMode? localOverride = null)
        {
            AetherRadiusMode mode = localOverride
                ?? (theme != null ? theme.RadiusMode : AetherRadiusMode.Default);
            return Resolve(mode, shape);
        }

        public static int ResolveWithOverrides(AetherTheme theme, AetherRadiusShape shape, AetherOverrides overrides)
        {
            AetherRadiusMode mode = (overrides != null ? overrides.RadiusMode : null)
                ?? (theme != null ? theme.RadiusMode : AetherRadiusMode.Default);
            return Resolve(mode, shape);
        }
    }

    public static class AetherRadiusModeExtensions
    {
        public static string Key(this AetherRadiusMode mode)
        {
            return AetherRadiusModes.Key(mode);
        }

        public static int Radius(this AetherRadiusMode mode, AetherRadiusShape shape)
        {
            return AetherRadius.Resolve(mode, shape);
        }

        public static int Radius(this AetherRadiusMode mode, string shapeKey)
        {
            return AetherRadius.Resolve(mode, AetherRadiusModes.ShapeFromKey(shapeKey));
        }
    }

    public static class AetherRadiusShapeExtensions
    {
        public static string Key(this AetherRadiusShape shape)
        {
            return AetherRadiusModes.ShapeKey(shape);
        }
    }
}
