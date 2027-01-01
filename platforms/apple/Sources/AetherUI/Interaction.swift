// SPDX-License-Identifier: Apache-2.0
#if canImport(SwiftUI)
import SwiftUI

public struct AetherSidebar<Fields: View>: View {
    @AetherAppearance private var theme
    @Binding private var selection: String
    @Binding private var collapsed: Bool
    private let title: String
    private let items: [AetherItem]
    private let fields: Fields
    private let container: Bool?
    private let collapsible: Bool

    public init(_ title: String, items: [AetherItem], selection: Binding<String>,
                collapsed: Binding<Bool>, collapsible: Bool = true, container: Bool? = nil,
                @ViewBuilder fields: () -> Fields) {
        self.title = title
        self.items = items
        _selection = selection
        _collapsed = collapsed
        self.collapsible = collapsible
        self.container = container
        self.fields = fields()
    }

    public var body: some View {
        VStack(spacing: 8) {
            HStack(spacing: 0) {
                if collapsible {
                    Button {
                        collapsed.toggle()
                    } label: {
                        Image(systemName: "sidebar.leading").frame(width: 44, height: 44)
                    }
                    .accessibilityLabel(collapsed ? "展开侧栏" : "折叠侧栏")
                }
                if !collapsed {
                    Text(title).font(.headline).lineLimit(1).frame(maxWidth: .infinity, alignment: .leading)
                }
            }.frame(minHeight: 44)
            ScrollView {
                VStack(spacing: 4) {
                    ForEach(items) { item in
                        let active = item.id == selection
                        Button {
                            selection = item.id
                        } label: {
                            HStack(spacing: 0) {
                                Text(item.icon).lineLimit(1).frame(width: 44, height: 44)
                                if !collapsed {
                                    Text(item.title).lineLimit(1)
                                    Spacer(minLength: 4)
                                    if let badge = item.badge { Text(badge).font(.caption).padding(.trailing, 8) }
                                }
                            }
                            .frame(maxWidth: .infinity, alignment: .leading)
                            .foregroundStyle(theme.color(active ? .onPrimary : .text))
                            .background(active ? theme.color(.primary) : Color.clear,
                                        in: RoundedRectangle(cornerRadius: theme.controlRadius))
                            .contentShape(Rectangle())
                        }
                        .disabled(!item.enabled).opacity(item.enabled ? 1 : 0.45)
                        .accessibilityLabel(Text(item.title))
                        .accessibilityAddTraits(active ? .isSelected : [])
                        .help(Text(item.title))
                    }
                    fields.frame(width: 196).frame(width: collapsed ? 44 : 196, height: collapsed ? 0 : nil, alignment: .leading)
                        .clipped().opacity(collapsed ? 0 : 1)
                        .disabled(collapsed).accessibilityHidden(collapsed)
                }
            }
        }
        .buttonStyle(.plain)
        .foregroundStyle(theme.color(.text))
        .padding(8)
        .frame(width: collapsed ? 60 : 212, alignment: .leading)
        .clipped()
        .background(theme.showsContainer(container) ? theme.color(.surface) : Color.clear,
                    in: RoundedRectangle(cornerRadius: theme.panelRadius))
        .animation(theme.reducedMotion ? nil : .easeInOut(duration: theme.slow), value: collapsed)
    }
}

public extension AetherSidebar where Fields == EmptyView {
    init(_ title: String, items: [AetherItem], selection: Binding<String>,
         collapsed: Binding<Bool>, collapsible: Bool = true, container: Bool? = nil) {
        self.init(title, items: items, selection: selection, collapsed: collapsed,
                  collapsible: collapsible, container: container) { EmptyView() }
    }
}

public struct AetherMenu: View {
    @AetherAppearance private var theme
    let title: String
    let items: [AetherItem]
    let onAction: (String) -> Void

    public init(_ title: String, items: [AetherItem], onAction: @escaping (String) -> Void) {
        self.title = title
        self.items = items
        self.onAction = onAction
    }

    public var body: some View {
        Menu {
            ForEach(items) { item in
                Button {
                    onAction(item.id)
                } label: {
                    if item.checked { Label(item.title, systemImage: "checkmark") }
                    else { Text(item.title) }
                }.disabled(!item.enabled)
            }
        } label: {
            HStack {
                Text(title).lineLimit(1)
                Image(systemName: "chevron.down").imageScale(.small)
            }
            .padding(.horizontal, 12)
            .frame(minHeight: 44)
            .background(theme.color(.soft), in: RoundedRectangle(cornerRadius: theme.controlRadius))
        }
        .tint(theme.color(.primary)).disabled(!items.contains(where: \.enabled))
    }
}

public struct AetherSelect: View {
    private let title: String
    private let items: [AetherItem]
    @Binding private var selection: String

    public init(_ title: String, items: [AetherItem], selection: Binding<String>) {
        self.title = title
        self.items = items
        _selection = selection
    }

    public var body: some View {
        let label = items.first { $0.id == selection }?.title
        AetherMenu(label ?? title, items: items.map { item in
            var option = item
            option.checked = option.id == selection
            return option
        }) { selection = $0 }
        .accessibilityLabel(Text(title)).accessibilityValue(Text(label ?? ""))
    }
}

/// Present as the content of a SwiftUI sheet. A sheet retains the host environment.
public struct AetherDialog<Content: View>: View {
    @Environment(\.dismiss) private var dismiss
    @AetherAppearance private var theme
    private let title: String
    private let content: Content
    public init(_ title: String, @ViewBuilder content: () -> Content) {
        self.title = title
        self.content = content()
    }
    public var body: some View {
        VStack(alignment: .leading, spacing: 16) {
            Text(title).font(.title2.bold()).accessibilityAddTraits(.isHeader)
            ScrollView { content.frame(maxWidth: .infinity, alignment: .leading) }
            AetherButton("关闭") { dismiss() }.keyboardShortcut(.cancelAction)
        }
        .foregroundStyle(theme.color(.text)).padding(theme.padding)
        .background(theme.color(.surface))
    }
}

public extension View {
    func aetherConfirmDialog(_ title: String, message: String, isPresented: Binding<Bool>,
                             confirm: String = "确定", cancel: String = "取消",
                             danger: Bool = false, onConfirm: @escaping () -> Void) -> some View {
        alert(title, isPresented: isPresented) {
            Button(cancel, role: .cancel) {}
            Button(confirm, role: danger ? .destructive : nil, action: onConfirm)
        } message: { Text(message) }
    }
}

/// Store durable form state above this view. Only one page is mounted.
public struct AetherView<Key: Hashable, Content: View>: View {
    @AetherAppearance private var theme
    @State private var route: AetherPageState<Key>
    let page: Key
    let content: (Key) -> Content

    public init(page: Key, @ViewBuilder content: @escaping (Key) -> Content) {
        self.page = page
        self.content = content
        _route = State(initialValue: AetherPageState(page))
    }

    private func navigate(_ key: Key) {
        let animation: Animation? = theme.reducedMotion ? nil :
            .easeIn(duration: Double(AetherTokens.exit) / 1000)
        withAnimation(animation) { route.request(key, immediate: theme.reducedMotion) }
    }

    public var body: some View {
        ZStack { content(route.active).id(route.active).transition(.identity) }
            .opacity(route.phase == .visible ? 1 : 0)
            .offset(y: route.phase == .entering ? CGFloat(AetherTokens.rise) : 0)
            .allowsHitTesting(route.phase == .visible)
            .accessibilityHidden(route.phase != .visible)
            .onChange(of: page) { navigate($0) }
            .onChange(of: theme.reducedMotion) { if $0 { navigate(page) } }
            .task(id: route.phase) { @MainActor in
                switch route.phase {
                case .leaving:
                    try? await Task.sleep(nanoseconds: UInt64(AetherTokens.exit) * 1_000_000)
                    guard !Task.isCancelled else { return }
                    route.finishExit()
                case .entering:
                    await Task.yield()
                    guard !Task.isCancelled else { return }
                    withAnimation(.easeOut(duration: Double(AetherTokens.enter) / 1000)) {
                        route.reveal()
                    }
                case .visible: break
                }
            }
    }
}
#endif
