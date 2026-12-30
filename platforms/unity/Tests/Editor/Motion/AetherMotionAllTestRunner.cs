// Aether UI · Unity 0.1.1
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

namespace Aether.UI.Tests
{
    /// <summary>
    /// Combined Editor batchmode entry for the dynamic motion helper and view transition
    /// missions: runs the existing Core and Components suites plus the Motion and ViewTransition
    /// suites. Each suite prints its own PASSED (N checks) line. Invoke with:
    /// -executeMethod Aether.UI.Tests.AetherMotionAllTestRunner.Run
    /// </summary>
    public static class AetherMotionAllTestRunner
    {
        public static void Run()
        {
            AetherCoreTestRunner.Run();
            AetherComponentsTestRunner.Run();
            AetherMotionTestRunner.Run();
            AetherViewTransitionTestRunner.Run();
        }
    }
}
