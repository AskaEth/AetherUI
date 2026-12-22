// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;

namespace Aether.UI
{
    /// <summary>
    /// Layout direction for tabs and grouped selection controls, aligned with Web
    /// data-ae-orientation="horizontal" | "vertical". Horizontal is the default.
    /// </summary>
    public enum AetherOrientation
    {
        Horizontal = 0,
        Vertical = 1
    }

    public static class AetherOrientations
    {
        public static string Key(this AetherOrientation orientation)
        {
            return orientation == AetherOrientation.Vertical ? "vertical" : "horizontal";
        }

        public static AetherOrientation FromKey(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return AetherOrientation.Horizontal;
            }
            return string.Equals(key.Trim(), "vertical", StringComparison.OrdinalIgnoreCase)
                ? AetherOrientation.Vertical
                : AetherOrientation.Horizontal;
        }
    }
}
