// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

// Generated from foundations/tokens.json; do not edit by hand.
namespace Aether.UI
{
    internal static class AetherPaletteData
    {
        internal const int RoleCount = 26;
        internal const int PaletteCount = 5;
        internal const int ThemeCount = 2;

        internal static readonly string[] RoleKeys =
        {
            "bg",
            "surface",
            "text",
            "muted",
            "border",
            "line",
            "primary",
            "onPrimary",
            "soft",
            "accent",
            "success",
            "successSoft",
            "warning",
            "warningSoft",
            "danger",
            "dangerSoft",
            "onDanger",
            "mist",
            "iris",
            "peach",
            "mint",
            "actionTint",
            "dataBlue",
            "dataRose",
            "dataTeal",
            "dataSlate",
        };

        internal static readonly string[] PaletteKeys =
        {
            "default",
            "ice",
            "blush",
            "twilight",
            "midnight",
        };

        internal static readonly string[] PaletteLabels =
        {
            "蓝白粉",
            "冰雾蓝",
            "粉紫雾",
            "红蓝暮光",
            "深夜蓝粉",
        };

        // Indexed [palette][theme (0 = light, 1 = dark)][role].
        internal static readonly string[][][] PaletteHex =
        {
            new string[][] // default
            {
                new string[] // light
                {
                    "#f8fbfd", "#ffffff", "#202b3b", "#334256", "#dce6ef", "#43556a",
                    "#20577f", "#ffffff", "#edf5fa", "#77324e", "#07553d", "#eaf6f0",
                    "#693900", "#fff4df", "#891939", "#fff0f2", "#ffffff", "#cbe7f5",
                    "#e5dff0", "#f3d5de", "#d6eaf2", "#042a53", "#245f91", "#98425e",
                    "#1e6a62", "#53506f",
                },
                new string[] // dark
                {
                    "#0d1219", "#151d27", "#edf3f8", "#dce7f1", "#354452", "#c1d5e7",
                    "#b3daff", "#091b2a", "#1d2b37", "#ffcfdd", "#83d8b6", "#18372e",
                    "#f2c77f", "#3c3020", "#ffa9b7", "#40232b", "#34151c", "#28536c",
                    "#393746", "#563341", "#273f51", "#d3edff", "#a7d2fa", "#f0afc7",
                    "#96d9ca", "#c5c2e5",
                },
            },
            new string[][] // ice
            {
                new string[] // light
                {
                    "#f7fbfd", "#ffffff", "#202b3b", "#334256", "#dce6ef", "#43556a",
                    "#145970", "#ffffff", "#eaf4f9", "#114b62", "#07553d", "#eaf6f0",
                    "#693900", "#fff4df", "#891939", "#fff0f2", "#ffffff", "#c5e7f5",
                    "#dce7f0", "#ecdde2", "#d6eaf2", "#002f43", "#195c78", "#98536a",
                    "#276b71", "#4c5e70",
                },
                new string[] // dark
                {
                    "#0c131a", "#151d27", "#edf3f8", "#dce7f1", "#354452", "#c1d5e7",
                    "#a4e0f6", "#091b2a", "#1a2c37", "#b8edff", "#83d8b6", "#18372e",
                    "#f2c77f", "#3c3020", "#ffa9b7", "#40232b", "#34151c", "#24566f",
                    "#303d48", "#46343a", "#273f51", "#cff7ff", "#a6e3f4", "#f1b9cd",
                    "#98ddd5", "#bfd0df",
                },
            },
            new string[][] // blush
            {
                new string[] // light
                {
                    "#fcf9fb", "#ffffff", "#202b3b", "#334256", "#dce6ef", "#43556a",
                    "#843859", "#ffffff", "#f7eef3", "#603a73", "#07553d", "#eaf6f0",
                    "#693900", "#fff4df", "#891939", "#fff0f2", "#ffffff", "#d6e7f2",
                    "#e8d8e5", "#f2d5e0", "#d6eaf2", "#4b0d2c", "#3c6280", "#793c60",
                    "#8a574d", "#594b71",
                },
                new string[] // dark
                {
                    "#151116", "#1d1720", "#f6edf3", "#e6dbe3", "#493847", "#d4c0d0",
                    "#fac3db", "#32121f", "#30232d", "#e8ceff", "#83d8b6", "#18372e",
                    "#f2c77f", "#3c3020", "#ffa9b7", "#40232b", "#34151c", "#314958",
                    "#493747", "#593448", "#273f51", "#ffe1f0", "#b5d9f4", "#efb5d1",
                    "#f0c3a1", "#d2c0e6",
                },
            },
            new string[][] // twilight
            {
                new string[] // light
                {
                    "#fafafc", "#ffffff", "#202b3b", "#334256", "#dce6ef", "#43556a",
                    "#2b5080", "#ffffff", "#eef1f7", "#832a35", "#07553d", "#eaf6f0",
                    "#693900", "#fff4df", "#891939", "#fff0f2", "#ffffff", "#cedced",
                    "#e4e0eb", "#f0d9dd", "#d6eaf2", "#14285b", "#285789", "#994149",
                    "#3e6d66", "#564d76",
                },
                new string[] // dark
                {
                    "#101219", "#171923", "#f0f2f8", "#dce0ed", "#3b4051", "#bdc7df",
                    "#b2ceff", "#102036", "#242b39", "#ffcbc7", "#83d8b6", "#18372e",
                    "#f2c77f", "#3c3020", "#ffa9b7", "#40232b", "#34151c", "#354b67",
                    "#383744", "#56313c", "#273f51", "#d9e8ff", "#adcbf3", "#ffc2bc",
                    "#9fe0d3", "#d0c8ee",
                },
            },
            new string[][] // midnight
            {
                new string[] // light
                {
                    "#f7f9fc", "#ffffff", "#202b3b", "#334256", "#dce6ef", "#43556a",
                    "#214569", "#ffffff", "#ecf1f6", "#743049", "#07553d", "#eaf6f0",
                    "#693900", "#fff4df", "#891939", "#fff0f2", "#ffffff", "#cfdfed",
                    "#dfdde8", "#f0d6df", "#d6eaf2", "#0c2240", "#294e78", "#934259",
                    "#286b66", "#56516c",
                },
                new string[] // dark
                {
                    "#090d13", "#121820", "#f0f3f8", "#dce4ed", "#333e4a", "#bdcad8",
                    "#ffbcd5", "#2a1320", "#182530", "#bbdfff", "#83d8b6", "#18372e",
                    "#f2c77f", "#3c3020", "#ffa9b7", "#40232b", "#34151c", "#23465f",
                    "#302f3b", "#4d2c39", "#273f51", "#ffe0ec", "#b5d9f4", "#f4bad2",
                    "#9fdfcf", "#d0c4e8",
                },
            },
        };

        // Indexed [theme (0 = light, 1 = dark)][role]; actionTint mirrors controlGlass.*.actionInk.
        internal static readonly string[][] ThemeHex =
        {
            new string[] // light
            {
                "#f8fbfd", "#ffffff", "#202b3b", "#334256", "#dce6ef", "#43556a",
                "#20577f", "#ffffff", "#edf5fa", "#77324e", "#07553d", "#eaf6f0",
                "#693900", "#fff4df", "#891939", "#fff0f2", "#ffffff", "#cbe7f5",
                "#e5dff0", "#f3d5de", "#d6eaf2", "#042a53", "#245f91", "#98425e",
                "#1e6a62", "#53506f",
            },
            new string[] // dark
            {
                "#0d1219", "#151d27", "#edf3f8", "#dce7f1", "#354452", "#c1d5e7",
                "#b3daff", "#091b2a", "#1d2b37", "#ffcfdd", "#83d8b6", "#18372e",
                "#f2c77f", "#3c3020", "#ffa9b7", "#40232b", "#34151c", "#28536c",
                "#393746", "#563341", "#273f51", "#d3edff", "#a7d2fa", "#f0afc7",
                "#96d9ca", "#c5c2e5",
            },
        };
    }
}
