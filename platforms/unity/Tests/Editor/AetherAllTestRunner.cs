// Aether UI · Unity 0.1.1
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

namespace Aether.UI.Tests
{
    /// <summary>
    /// Combined Editor batchmode entry: runs all 11 suites in order — Core token/theme/surface,
    /// the first component set, overlays, layout, loading, data, content, path, media, motion
    /// and the view transition orchestrator. Each suite prints its own PASSED (N checks) line.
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
            AetherMediaTestRunner.Run();
            AetherMotionTestRunner.Run();
            AetherViewTransitionTestRunner.Run();
        }
    }
}
