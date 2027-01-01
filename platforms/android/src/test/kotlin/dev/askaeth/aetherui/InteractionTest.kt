package dev.askaeth.aetherui

import org.junit.Assert.*
import org.junit.Test

class InteractionTest {
    @Test fun items() {
        assertEquals("专", AetherItem("focus", "专注").icon)
        assertEquals("🌙", AetherItem("night", "🌙 夜间").icon)
        assertFalse(AetherItem("export", "导出", enabled = false).enabled)
    }

    @Test fun changingDestinationDoesNotRestartExit() {
        val exit = pageFrame("a", "b", false)
        assertEquals(Frame("a", PageStep.Exit), exit)
        assertEquals(exit, pageFrame("a", "c", false))
        assertEquals(Frame("a", PageStep.Enter), pageFrame("a", "a", false))
    }

    @Test fun reducedMotionBypassesEitherPhase() {
        assertEquals(Frame("b", PageStep.Immediate), pageFrame("a", "b", true))
        assertEquals(Frame("c", PageStep.Immediate), pageFrame("b", "c", true))
        assertEquals(Frame("c", PageStep.Immediate), pageFrame("c", "c", true))
        assertEquals(140, AetherTokens.exit)
        assertEquals(220, AetherTokens.enter)
        assertEquals(8, AetherTokens.rise)
    }
}
