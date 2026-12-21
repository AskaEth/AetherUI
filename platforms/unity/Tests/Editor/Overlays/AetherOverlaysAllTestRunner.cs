// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

namespace Aether.UI.Tests
{
    /// <summary>
    /// Combined Editor batchmode entry for the overlay/layout/loading mission: runs the
    /// existing Core and component suites plus the new overlay, layout and loading suites.
    /// Invoke with:
    /// -executeMethod Aether.UI.Tests.AetherOverlaysAllTestRunner.Run
    /// </summary>
    public static class AetherOverlaysAllTestRunner
    {
        public static void Run()
        {
            AetherCoreTestRunner.Run();
            AetherComponentsTestRunner.Run();
            AetherOverlaysTestRunner.Run();
            AetherLayoutTestRunner.Run();
            AetherLoadingTestRunner.Run();
        }
    }
}
