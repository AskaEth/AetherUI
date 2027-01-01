// SPDX-License-Identifier: Apache-2.0
public enum AetherTone: CaseIterable, Sendable {
    case primary, success, warning, danger
    public var ink: AetherRole {
        switch self {
        case .primary: return .primary
        case .success: return .success
        case .warning: return .warning
        case .danger: return .danger
        }
    }
    public var fill: AetherRole {
        switch self {
        case .primary: return .soft
        case .success: return .successSoft
        case .warning: return .warningSoft
        case .danger: return .dangerSoft
        }
    }
}

public struct AetherTheme: Equatable, Sendable {
    public var palette: AetherPalette
    public var dark: Bool?
    public var radius: AetherRadius
    public var density: AetherDensity
    public var surface: AetherSurface
    public var containers: Bool
    public var reducedMotion: Bool
    public var reducedTransparency: Bool

    public init(palette: AetherPalette = .standard, dark: Bool? = nil,
                radius: AetherRadius = .standard, density: AetherDensity = .comfortable,
                surface: AetherSurface = .frosted, containers: Bool = false,
                reducedMotion: Bool = false, reducedTransparency: Bool = false) {
        self.palette = palette
        self.dark = dark
        self.radius = radius
        self.density = density
        self.surface = surface
        self.containers = containers
        self.reducedMotion = reducedMotion
        self.reducedTransparency = reducedTransparency
    }

    public func resolved(systemDark: Bool, reduceMotion: Bool = false,
                         reduceTransparency: Bool = false) -> Self {
        var copy = self
        copy.dark = dark ?? systemDark
        copy.reducedMotion = reducedMotion || reduceMotion
        copy.reducedTransparency = reducedTransparency || reduceTransparency
        return copy
    }

    public func rgb(_ role: AetherRole) -> Int {
        AetherTokens.colors[palette.rawValue * 2 + (dark == true ? 1 : 0)][role.rawValue]
    }

    public var panelRadius: Double { Double(AetherTokens.radii[radius.rawValue][0]) }
    public var controlRadius: Double { Double(AetherTokens.radii[radius.rawValue][1]) }
    public var microRadius: Double { Double(AetherTokens.radii[radius.rawValue][2]) }
    public var controlHeight: Double { Double(AetherTokens.sizes[density.rawValue][0]) }
    public var padding: Double { Double(AetherTokens.sizes[density.rawValue][1]) }
    public var opacity: Double {
        reducedTransparency ? 1 : Double(AetherTokens.opacity[surface.rawValue][dark == true ? 1 : 0]) / 100
    }
    public var fast: Double { reducedMotion ? 0 : Double(AetherTokens.fast) / 1000 }
    public var slow: Double { reducedMotion ? 0 : Double(AetherTokens.slow) / 1000 }
    public func showsContainer(_ override: Bool? = nil) -> Bool { override ?? containers }
}
