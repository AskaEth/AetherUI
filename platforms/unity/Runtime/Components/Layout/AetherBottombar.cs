// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Page bottombar layout shell: horizontal, wrapping, centred row with 12 px gap, 56 px
    /// minimum height and 12/16 px block/inline padding, typically hosted at the bottom of
    /// the layout. The shell surface follows ContainerMode (OFF by default). Accessible role
    /// "contentinfo".
    /// </summary>
    public sealed class AetherBottombar : AetherLayoutShell
    {
        public AetherBottombar(AetherTheme theme = null)
            : base(theme, false)
        {
            SetAccessibleDefaults("Bottombar", "Aether bottombar", "contentinfo");
            RefreshStyle();
        }
    }
}
