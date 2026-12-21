// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

namespace Aether.UI.Tests
{
    /// <summary>
    /// Combined Editor batchmode entry for the data/content/path component set. It runs the
    /// existing Core and Components suites first, then the new Data, Content and Path suites;
    /// each suite prints its own PASSED (N checks) line. Invoke with:
    /// -executeMethod Aether.UI.Tests.AetherDataAllTestRunner.Run
    /// </summary>
    public static class AetherDataAllTestRunner
    {
        public static void Run()
        {
            AetherCoreTestRunner.Run();
            AetherComponentsTestRunner.Run();
            AetherDataTestRunner.Run();
            AetherContentTestRunner.Run();
            AetherPathTestRunner.Run();
        }
    }
}
