import XCTest
@testable import AetherUI

final class ThemeTests: XCTestCase {
    func testPaletteAndScheme() {
        XCTAssertEqual(AetherTheme().rgb(.primary), 0x20577F)
        XCTAssertEqual(AetherTheme().resolved(systemDark: true).rgb(.primary), 0xB3DAFF)
        XCTAssertFalse(AetherTheme(dark: false).resolved(systemDark: true).dark!)
        for p in AetherPalette.allCases {
            for dark in [false, true] {
                let theme = AetherTheme(palette: p, dark: dark)
                XCTAssertNotEqual(theme.rgb(.text), theme.rgb(.bg))
                for role in AetherRole.allCases {
                    XCTAssertTrue((0...0xffffff).contains(theme.rgb(role)))
                }
            }
        }
    }

    func testLayoutAndContainers() {
        var theme = AetherTheme()
        XCTAssertFalse(theme.showsContainer())
        XCTAssertTrue(theme.showsContainer(true))
        theme.containers = true
        XCTAssertFalse(theme.showsContainer(false))
        XCTAssertTrue(theme.showsContainer())
        XCTAssertEqual(AetherRadius.allCases.map { AetherTheme(radius: $0).controlRadius }, [12,6,0])
        XCTAssertEqual(AetherDensity.allCases.map { AetherTheme(density: $0).padding }, [16,24,32])
    }

    func testAccessibility() {
        let theme = AetherTheme(surface: .ultra)
        XCTAssertEqual(theme.opacity, 0.18)
        let safe = theme.resolved(systemDark: true, reduceMotion: true, reduceTransparency: true)
        XCTAssertEqual(safe.opacity, 1)
        XCTAssertEqual(safe.fast, 0)
        XCTAssertEqual(safe.slow, 0)
        XCTAssertEqual(theme.fast, 0.14)
    }
}
