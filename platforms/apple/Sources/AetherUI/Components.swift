// SPDX-License-Identifier: Apache-2.0
#if canImport(SwiftUI)
import SwiftUI

private struct ThemeKey: EnvironmentKey {
    static let defaultValue = AetherTheme()
}

public extension EnvironmentValues {
    var aetherTheme: AetherTheme {
        get { self[ThemeKey.self] }
        set { self[ThemeKey.self] = newValue }
    }
}

public extension View {
    func aetherTheme(_ theme: AetherTheme) -> some View {
        environment(\.aetherTheme, theme)
            .transformEnvironment(\.colorScheme) { if let dark = theme.dark { $0 = dark ? .dark : .light } }
    }
}

@propertyWrapper
public struct AetherAppearance: DynamicProperty {
    @Environment(\.aetherTheme) private var theme
    @Environment(\.colorScheme) private var scheme
    @Environment(\.accessibilityReduceMotion) private var reduceMotion
    @Environment(\.accessibilityReduceTransparency) private var reduceTransparency
    public init() {}
    public var wrappedValue: AetherTheme {
        theme.resolved(systemDark: scheme == .dark, reduceMotion: reduceMotion,
                       reduceTransparency: reduceTransparency)
    }
}

public extension AetherTheme {
    func color(_ role: AetherRole) -> Color {
        let value = rgb(role)
        return Color(.sRGB, red: Double(value >> 16) / 255,
                     green: Double((value >> 8) & 255) / 255,
                     blue: Double(value & 255) / 255, opacity: 1)
    }
}

public struct AetherCard<Content: View>: View {
    @AetherAppearance private var theme
    private let container: Bool?
    private let content: Content
    public init(container: Bool? = nil, @ViewBuilder content: () -> Content) {
        self.container = container
        self.content = content()
    }
    public var body: some View {
        content.foregroundStyle(theme.color(.text)).tint(theme.color(.primary))
            .padding(theme.padding)
            .background {
                if theme.showsContainer(container) {
                    let shape = RoundedRectangle(cornerRadius: theme.panelRadius, style: .continuous)
                    ZStack {
                        if theme.opacity < 1 { shape.fill(.thinMaterial) }
                        shape.fill(theme.color(.surface).opacity(theme.opacity))
                    }.shadow(color: theme.color(.text).opacity(0.08), radius: 12, x: 2, y: 5)
                }
            }
    }
}

private struct ActionStyle: ButtonStyle {
    @Environment(\.isEnabled) private var enabled
    let theme: AetherTheme
    let danger: Bool
    func makeBody(configuration: Configuration) -> some View {
        configuration.label.font(.body.weight(.semibold)).padding(.horizontal, 16)
            .frame(minHeight: max(44, theme.controlHeight))
            .foregroundStyle(theme.color(danger ? .onDanger : .onPrimary))
            .background(theme.color(danger ? .danger : .primary),
                        in: RoundedRectangle(cornerRadius: theme.controlRadius, style: .continuous))
            .opacity(enabled ? (configuration.isPressed ? 0.84 : 1) : 0.48)
            .scaleEffect(configuration.isPressed && !theme.reducedMotion ? 0.98 : 1)
            .animation(theme.reducedMotion ? nil : .easeOut(duration: theme.fast), value: configuration.isPressed)
    }
}

public struct AetherButton: View {
    @AetherAppearance private var theme
    let title: String
    let danger: Bool
    let action: () -> Void
    public init(_ title: String, danger: Bool = false, action: @escaping () -> Void) {
        self.title = title
        self.danger = danger
        self.action = action
    }
    public var body: some View {
        Button(role: danger ? .destructive : nil, action: action) { Text(title) }
            .buttonStyle(ActionStyle(theme: theme, danger: danger))
    }
}

public struct AetherBadge: View {
    @AetherAppearance private var theme
    let label: String
    let tone: AetherTone
    public init(_ label: String, tone: AetherTone = .primary) {
        self.label = label
        self.tone = tone
    }
    public var body: some View {
        Text(label).font(.caption.weight(.semibold)).padding(.horizontal, 10).padding(.vertical, 5)
            .foregroundStyle(theme.color(tone.ink))
            .background(theme.color(tone.fill), in: RoundedRectangle(cornerRadius: theme.microRadius))
    }
}

public struct AetherNotice: View {
    @AetherAppearance private var theme
    let message: String
    let tone: AetherTone
    public init(_ message: String, tone: AetherTone = .primary) {
        self.message = message
        self.tone = tone
    }
    public var body: some View {
        Text(message).frame(maxWidth: .infinity, alignment: .leading)
            .padding(12).foregroundStyle(theme.color(tone.ink))
            .background(theme.color(tone.fill), in: RoundedRectangle(cornerRadius: theme.controlRadius))
    }
}

public struct AetherTextField: View {
    @AetherAppearance private var theme
    @Binding private var text: String
    @FocusState private var focused: Bool
    let title: String
    let error: String?
    public init(_ title: String, text: Binding<String>, error: String? = nil) {
        self.title = title
        _text = text
        self.error = error
    }
    public var body: some View {
        VStack(alignment: .leading, spacing: 5) {
            Text(title).font(.caption).foregroundStyle(theme.color(.muted)).accessibilityHidden(true)
            TextField(title, text: $text).textFieldStyle(.plain).focused($focused)
                .accessibilityLabel(Text(title)).accessibilityHint(Text(error ?? ""))
                .foregroundStyle(theme.color(.text)).tint(theme.color(.primary))
                .padding(.horizontal, 12).frame(minHeight: max(44, theme.controlHeight))
                .background(theme.color(error == nil ? .soft : .dangerSoft),
                            in: RoundedRectangle(cornerRadius: theme.controlRadius))
                .overlay(alignment: .bottomLeading) {
                    if focused {
                        Capsule().fill(theme.color(error == nil ? .primary : .danger))
                            .frame(width: 34, height: 3).padding(.leading, 12)
                    }
                }
            if let error { Text(error).font(.caption).foregroundStyle(theme.color(.danger)) }
        }
    }
}

public struct AetherSwitch: View {
    @AetherAppearance private var theme
    @Binding private var value: Bool
    let title: String
    public init(_ title: String, isOn: Binding<Bool>) {
        self.title = title
        _value = isOn
    }
    public var body: some View {
        Toggle(title, isOn: $value).toggleStyle(.switch).tint(theme.color(.primary))
            .foregroundStyle(theme.color(.text)).frame(minHeight: 44)
    }
}

public struct AetherSlider: View {
    @AetherAppearance private var theme
    @Binding private var value: Double
    let title: String
    public init(_ title: String, value: Binding<Double>) {
        self.title = title
        _value = value
    }
    public var body: some View {
        Slider(value: $value, in: 0...1) { Text(title) }
            .accessibilityLabel(Text(title)).tint(theme.color(.primary)).frame(minHeight: 44)
    }
}

public struct AetherProgress: View {
    @AetherAppearance private var theme
    let value: Double
    let title: String
    public init(_ title: String, value: Double) {
        self.title = title
        self.value = value
    }
    public var body: some View {
        ProgressView(value: min(1, max(0, value))).progressViewStyle(.linear)
            .tint(theme.color(.primary)).accessibilityLabel(Text(title))
            .animation(theme.reducedMotion ? nil : .easeOut(duration: theme.slow), value: value)
    }
}

public struct AetherDivider: View {
    @AetherAppearance private var theme
    public init() {}
    public var body: some View {
        Rectangle().fill(theme.color(.border)).frame(height: 1).accessibilityHidden(true)
    }
}

public struct AetherTabs: View {
    @AetherAppearance private var theme
    @Binding private var selection: Int
    let title: String
    let options: [String]
    public init(_ title: String, options: [String], selection: Binding<Int>) {
        self.title = title
        self.options = options
        _selection = selection
    }
    public var body: some View {
        Picker(title, selection: $selection) {
            ForEach(options.indices, id: \.self) { Text(options[$0]).tag($0) }
        }.pickerStyle(.segmented).tint(theme.color(.primary))
    }
}
#endif
