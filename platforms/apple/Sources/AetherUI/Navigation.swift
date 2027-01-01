// SPDX-License-Identifier: Apache-2.0
public struct AetherItem: Identifiable, Equatable, Sendable {
    public let id: String
    public var title: String
    public var icon: String
    public var enabled: Bool
    public var checked: Bool
    public var badge: String?

    public init(_ id: String, _ title: String, icon: String = "", enabled: Bool = true,
                checked: Bool = false, badge: String? = nil) {
        self.id = id
        self.title = title
        self.icon = icon.isEmpty ? String(title.prefix(1)) : icon
        self.enabled = enabled
        self.checked = checked
        self.badge = badge
    }
}

// Keep the outgoing content alive until the exit finishes. Retargeting the exit
// changes only the destination, so rapid requests do not restart the timer.
struct AetherPageState<Key: Equatable> {
    enum Phase { case visible, leaving, entering }
    private(set) var active: Key
    private(set) var target: Key
    private(set) var phase: Phase = .visible

    init(_ initial: Key) {
        active = initial
        target = initial
    }

    mutating func request(_ key: Key, immediate: Bool) {
        target = key
        if immediate { active = key }
        phase = active == target ? .visible : .leaving
    }

    mutating func finishExit() {
        guard phase == .leaving else { return }
        active = target
        phase = .entering
    }

    mutating func reveal() {
        if phase == .entering { phase = .visible }
    }
}
