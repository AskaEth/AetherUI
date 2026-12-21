// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;

namespace Aether.UI
{
    /// <summary>Five paired soft-colour palettes (tokens.paletteApi.values).</summary>
    public enum AetherPaletteName
    {
        Default = 0,
        Ice = 1,
        Blush = 2,
        Twilight = 3,
        Midnight = 4,
    }

    public static class AetherPaletteNames
    {
        public static readonly AetherPaletteName[] All =
        {
            AetherPaletteName.Default,
            AetherPaletteName.Ice,
            AetherPaletteName.Blush,
            AetherPaletteName.Twilight,
            AetherPaletteName.Midnight,
        };

        public static readonly string[] Keys = AetherPaletteData.PaletteKeys;

        public static string Key(AetherPaletteName name)
        {
            int index = (int)name;
            return index >= 0 && index < Keys.Length ? Keys[index] : Keys[0];
        }

        public static string Label(AetherPaletteName name)
        {
            int index = (int)name;
            return index >= 0 && index < AetherPaletteData.PaletteLabels.Length
                ? AetherPaletteData.PaletteLabels[index]
                : AetherPaletteData.PaletteLabels[0];
        }

        /// <summary>Resolves palette keys case-insensitively; unknown or empty keys fall back to default.</summary>
        public static AetherPaletteName FromKey(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string folded = key.Trim();
                for (int i = 0; i < Keys.Length; i++)
                {
                    if (string.Equals(Keys[i], folded, StringComparison.OrdinalIgnoreCase))
                    {
                        return (AetherPaletteName)i;
                    }
                }
            }
            return AetherPaletteName.Default;
        }
    }

    public static class AetherPaletteNameExtensions
    {
        public static string Key(this AetherPaletteName name)
        {
            return AetherPaletteNames.Key(name);
        }

        public static string Label(this AetherPaletteName name)
        {
            return AetherPaletteNames.Label(name);
        }
    }

    /// <summary>A palette bound to a light/dark theme. Theme mode and palette are independent axes.</summary>
    public sealed class AetherPalette : IEquatable<AetherPalette>
    {
        public const int PaletteCount = AetherPaletteData.PaletteCount;
        public const int ThemeCount = AetherPaletteData.ThemeCount;
        public const int RoleCount = AetherPaletteData.RoleCount;
        public const int TotalColorCount = PaletteCount * ThemeCount * RoleCount;

        private static readonly string[][][] Hex = AetherPaletteData.PaletteHex;
        private static readonly Color[][][] Colors = BuildColors();

        public AetherPaletteName Name { get; private set; }
        public AetherThemeMode Mode { get; private set; }

        public AetherPalette(AetherPaletteName name = AetherPaletteName.Default, AetherThemeMode mode = AetherThemeMode.Light)
        {
            Name = NormalizeName(name);
            Mode = mode == AetherThemeMode.Dark ? AetherThemeMode.Dark : AetherThemeMode.Light;
        }

        public static AetherPalette Default
        {
            get { return new AetherPalette(AetherPaletteName.Default, AetherThemeMode.Light); }
        }

        public static AetherPalette For(AetherPaletteName name, AetherThemeMode mode)
        {
            return new AetherPalette(name, mode);
        }

        private static Color[][][] BuildColors()
        {
            var table = new Color[PaletteCount][][];
            for (int p = 0; p < PaletteCount; p++)
            {
                table[p] = new Color[ThemeCount][];
                for (int t = 0; t < ThemeCount; t++)
                {
                    table[p][t] = new Color[RoleCount];
                    for (int r = 0; r < RoleCount; r++)
                    {
                        table[p][t][r] = AetherColor.FromHex(Hex[p][t][r]);
                    }
                }
            }
            return table;
        }

        private static AetherPaletteName NormalizeName(AetherPaletteName name)
        {
            int index = (int)name;
            if (index < 0 || index >= PaletteCount)
            {
                return AetherPaletteName.Default;
            }
            return name;
        }

        private static int ThemeIndex(AetherThemeMode mode)
        {
            return mode == AetherThemeMode.Dark ? 1 : 0;
        }

        public static string ResolveHex(AetherPaletteName name, AetherThemeMode mode, AetherColorRole role)
        {
            int pi = (int)NormalizeName(name);
            int ti = ThemeIndex(mode);
            int ri = (int)role;
            if (ri < 0 || ri >= RoleCount)
            {
                return "#000000";
            }
            return Hex[pi][ti][ri];
        }

        public static Color Resolve(AetherPaletteName name, AetherThemeMode mode, AetherColorRole role)
        {
            int pi = (int)NormalizeName(name);
            int ti = ThemeIndex(mode);
            int ri = (int)role;
            if (ri < 0 || ri >= RoleCount)
            {
                return new Color(0f, 0f, 0f, 0f);
            }
            return Colors[pi][ti][ri];
        }

        public string GetHex(AetherColorRole role)
        {
            return ResolveHex(Name, Mode, role);
        }

        public Color GetColor(AetherColorRole role)
        {
            return Resolve(Name, Mode, role);
        }

        public AetherPalette WithName(AetherPaletteName name)
        {
            return new AetherPalette(name, Mode);
        }

        public AetherPalette WithMode(AetherThemeMode mode)
        {
            return new AetherPalette(Name, mode);
        }

        public bool Equals(AetherPalette other)
        {
            return other != null && Name == other.Name && Mode == other.Mode;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as AetherPalette);
        }

        public override int GetHashCode()
        {
            return ((int)Name * 397) ^ (int)Mode;
        }

        public override string ToString()
        {
            return AetherPaletteNames.Key(Name) + "/" + AetherThemeModes.Key(Mode);
        }
    }
}
