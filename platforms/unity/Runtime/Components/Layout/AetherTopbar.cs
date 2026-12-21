// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Page topbar layout shell: horizontal, wrapping, centred row with 12 px gap, 56 px
    /// minimum height and 12/16 px block/inline padding. The shell surface follows
    /// ContainerMode (OFF by default). Accessible role "banner".
    /// </summary>
    public sealed class AetherTopbar : AetherLayoutShell
    {
        public AetherTopbar(AetherTheme theme = null)
            : base(theme, false)
        {
            SetAccessibleDefaults("Topbar", "Aether topbar", "banner");
            RefreshStyle();
        }
    }
}
