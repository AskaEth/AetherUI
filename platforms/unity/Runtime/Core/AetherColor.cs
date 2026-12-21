// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Globalization;
using UnityEngine;

namespace Aether.UI
{
    /// <summary>The 26 semantic colour roles in tokens.palettes.* order.</summary>
    public enum AetherColorRole
    {
        Bg = 0,
        Surface = 1,
        Text = 2,
        Muted = 3,
        Border = 4,
        Line = 5,
        Primary = 6,
        OnPrimary = 7,
        Soft = 8,
        Accent = 9,
        Success = 10,
        SuccessSoft = 11,
        Warning = 12,
        WarningSoft = 13,
        Danger = 14,
        DangerSoft = 15,
        OnDanger = 16,
        Mist = 17,
        Iris = 18,
        Peach = 19,
        Mint = 20,
        ActionTint = 21,
        DataBlue = 22,
        DataRose = 23,
        DataTeal = 24,
        DataSlate = 25,
    }

    public static class AetherColorRoles
    {
        public static readonly string[] Keys = AetherPaletteData.RoleKeys;
        public const int Count = AetherPaletteData.RoleCount;

        public static string Key(AetherColorRole role)
        {
            int index = (int)role;
            return index >= 0 && index < Keys.Length ? Keys[index] : string.Empty;
        }

        public static bool TryFromKey(string key, out AetherColorRole role)
        {
            if (!string.IsNullOrEmpty(key))
            {
                for (int i = 0; i < Keys.Length; i++)
                {
                    if (string.Equals(Keys[i], key.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        role = (AetherColorRole)i;
                        return true;
                    }
                }
            }
            role = AetherColorRole.Bg;
            return false;
        }

        public static AetherColorRole FromKey(string key)
        {
            AetherColorRole role;
            TryFromKey(key, out role);
            return role;
        }
    }

    public static class AetherColorRoleExtensions
    {
        public static string Key(this AetherColorRole role)
        {
            return AetherColorRoles.Key(role);
        }
    }

    /// <summary>Colour primitives: hex parsing, alpha scaling, mixing, compositing and WCAG contrast.</summary>
    public static class AetherColor
    {
        private static byte RoundByte(float channel)
        {
            int value = (int)Math.Floor(channel * 255f + 0.5f);
            if (value < 0)
            {
                return 0;
            }
            if (value > 255)
            {
                return 255;
            }
            return (byte)value;
        }

        /// <summary>Parses "#rrggbb", "rrggbb" or "#rgb" into an opaque colour; invalid input yields opaque black.</summary>
        public static Color FromHex(string hex)
        {
            if (string.IsNullOrEmpty(hex))
            {
                return new Color(0f, 0f, 0f, 1f);
            }
            string s = hex.Trim();
            if (s.StartsWith("#", StringComparison.Ordinal))
            {
                s = s.Substring(1);
            }
            else if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                s = s.Substring(2);
            }
            if (s.Length == 3)
            {
                s = new string(new[] { s[0], s[0], s[1], s[1], s[2], s[2] });
            }
            if (s.Length != 6)
            {
                return new Color(0f, 0f, 0f, 1f);
            }
            byte r;
            byte g;
            byte b;
            if (!byte.TryParse(s.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out r)
                || !byte.TryParse(s.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out g)
                || !byte.TryParse(s.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b))
            {
                return new Color(0f, 0f, 0f, 1f);
            }
            return new Color(r / 255f, g / 255f, b / 255f, 1f);
        }

        public static Color FromRgb(byte r, byte g, byte b, byte a = 255)
        {
            return new Color(r / 255f, g / 255f, b / 255f, a / 255f);
        }

        public static Color32 ToColor32(Color color)
        {
            return new Color32(RoundByte(color.r), RoundByte(color.g), RoundByte(color.b), RoundByte(color.a));
        }

        public static Color FromColor32(Color32 color)
        {
            return new Color(color.r / 255f, color.g / 255f, color.b / 255f, color.a / 255f);
        }

        public static string ToHex(Color color)
        {
            Color32 c = ToColor32(color);
            return "#" + c.r.ToString("x2", CultureInfo.InvariantCulture)
                + c.g.ToString("x2", CultureInfo.InvariantCulture)
                + c.b.ToString("x2", CultureInfo.InvariantCulture);
        }

        public static Color WithAlpha(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, Mathf.Clamp01(alpha) * color.a);
        }

        public static Color Mix(Color a, Color b, float amount)
        {
            float t = Mathf.Clamp01(amount);
            return new Color(
                a.r + (b.r - a.r) * t,
                a.g + (b.g - a.g) * t,
                a.b + (b.b - a.b) * t,
                a.a + (b.a - a.a) * t);
        }

        public static Color Over(Color top, Color bottom)
        {
            float ta = top.a;
            float ba = bottom.a;
            float outA = ta + ba * (1f - ta);
            if (outA <= 0f)
            {
                return new Color(0f, 0f, 0f, 0f);
            }
            float r = Mathf.Clamp01((top.r * ta + bottom.r * ba * (1f - ta)) / outA);
            float g = Mathf.Clamp01((top.g * ta + bottom.g * ba * (1f - ta)) / outA);
            float b = Mathf.Clamp01((top.b * ta + bottom.b * ba * (1f - ta)) / outA);
            return new Color(r, g, b, outA);
        }

        private static float Linearize(float channel)
        {
            if (channel <= 0.04045f)
            {
                return channel / 12.92f;
            }
            return Mathf.Pow((channel + 0.055f) / 1.055f, 2.4f);
        }

        public static float RelativeLuminance(Color color)
        {
            float r = Linearize(color.r);
            float g = Linearize(color.g);
            float b = Linearize(color.b);
            return 0.2126f * r + 0.7152f * g + 0.0722f * b;
        }

        public static float ContrastRatio(Color a, Color b)
        {
            float la = RelativeLuminance(a);
            float lb = RelativeLuminance(b);
            float lighter = Mathf.Max(la, lb);
            float darker = Mathf.Min(la, lb);
            return (lighter + 0.05f) / (darker + 0.05f);
        }
    }
}
