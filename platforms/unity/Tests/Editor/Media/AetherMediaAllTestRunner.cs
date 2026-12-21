// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

namespace Aether.UI.Tests
{
    /// <summary>
    /// Combined Editor batchmode entry for the media mission: runs the existing Core and
    /// Components suites plus the new media component suite. Each suite prints its own
    /// PASSED (N checks) line. Invoke with:
    /// -executeMethod Aether.UI.Tests.AetherMediaAllTestRunner.Run
    /// </summary>
    public static class AetherMediaAllTestRunner
    {
        public static void Run()
        {
            AetherCoreTestRunner.Run();
            AetherComponentsTestRunner.Run();
            AetherMediaTestRunner.Run();
        }
    }
}
