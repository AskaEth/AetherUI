import XCTest
@testable import AetherUI

final class NavigationTests: XCTestCase {
    func testItemDefaultsAndIconFallback() {
        let item = AetherItem("focus", "专注")
        XCTAssertEqual(item.icon, "专")
        XCTAssertTrue(item.enabled)
        XCTAssertFalse(item.checked)
    }

    func testLatestTargetReplacesPendingPage() {
        var pages = AetherPageState("a")
        pages.request("b", immediate: false)
        pages.request("c", immediate: false)
        XCTAssertEqual(pages.phase, .leaving)
        XCTAssertEqual(pages.active, "a")
        pages.finishExit()
        XCTAssertEqual(pages.active, "c")
        XCTAssertEqual(pages.phase, .entering)
        pages.reveal()
        XCTAssertEqual(pages.phase, .visible)
    }

    func testCancellationAndReducedMotion() {
        var pages = AetherPageState(1)
        pages.request(2, immediate: false)
        pages.request(1, immediate: false)
        pages.finishExit()
        XCTAssertEqual(pages.phase, .visible)
        XCTAssertEqual(pages.active, 1)
        pages.request(2, immediate: false)
        pages.request(3, immediate: true)
        pages.finishExit()
        pages.reveal()
        XCTAssertEqual(pages.phase, .visible)
        XCTAssertEqual(pages.active, 3)
    }
}
