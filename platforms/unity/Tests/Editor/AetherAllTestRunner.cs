// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

namespace Aether.UI.Tests
{
    /// <summary>
    /// Combined Editor batchmode entry: runs the Core token/theme/surface suite, the
    /// first UI Toolkit component set, the overlay/layout/loading suites and the
    /// data/content/path suites in order. Each suite prints its own PASSED (N checks) line.
    /// Invoke with:
    /// -executeMethod Aether.UI.Tests.AetherAllTestRunner.Run
    /// </summary>
    public static class AetherAllTestRunner
    {
        public static void Run()
        {
            AetherCoreTestRunner.Run();
            AetherComponentsTestRunner.Run();
            AetherOverlaysTestRunner.Run();
            AetherLayoutTestRunner.Run();
            AetherLoadingTestRunner.Run();
            AetherDataTestRunner.Run();
            AetherContentTestRunner.Run();
            AetherPathTestRunner.Run();
        }
    }
}
