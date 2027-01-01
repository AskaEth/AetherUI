package dev.askaeth.aetherui

import org.junit.Assert.*
import org.junit.Test

class ThemeTest {
    @Test fun palettes() {
        assertEquals(0x20577f, AetherTheme().rgb(AetherRole.Primary))
        assertEquals(0xb3daff, AetherTheme(dark = true).rgb(AetherRole.Primary))
        for (palette in AetherPalette.entries) for (dark in listOf(true, false)) {
            val theme = AetherTheme(palette, dark)
            assertNotEquals(theme.rgb(AetherRole.Text), theme.rgb(AetherRole.Bg))
            for (role in AetherRole.entries) assertTrue(theme.rgb(role) in 0..0xffffff)
        }
    }

    @Test fun layout() {
        assertEquals(listOf(12,6,0), AetherRadius.entries.map { AetherTheme(radius = it).controlRadius })
        assertEquals(listOf(16,24,32), AetherDensity.entries.map { AetherTheme(density = it).padding })
        val theme = AetherTheme()
        assertFalse(theme.showsContainer())
        assertTrue(theme.showsContainer(true))
        assertFalse(theme.copy(containers = true).showsContainer(false))
    }

    @Test fun accessibility() {
        val theme = AetherTheme(surface = AetherSurface.Ultra, dark = true)
        assertEquals(.3f, theme.opacity, 0f)
        val safe = theme.copy(reducedTransparency = true, reducedMotion = true)
        assertEquals(1f, safe.opacity, 0f)
        assertEquals(0, safe.slow)
        assertEquals(0, safe.fast)
    }
}
