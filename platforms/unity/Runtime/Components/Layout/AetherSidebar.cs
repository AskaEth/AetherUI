// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Vertical sidebar layout shell: stacked column with 12 px gap, 16 px padding and a
    /// default 264 px width. Below the 720 px narrow breakpoint (host-driven
    /// SetAvailableWidth) it stacks full-width and releases the fixed width. The shell
    /// surface follows ContainerMode (OFF by default). Accessible role "complementary".
    /// </summary>
    public sealed class AetherSidebar : AetherLayoutShell
    {
        public AetherSidebar(AetherTheme theme = null)
            : base(theme, true)
        {
            SetAccessibleDefaults("Sidebar", "Aether sidebar", "complementary");
            RefreshStyle();
        }
    }
}
