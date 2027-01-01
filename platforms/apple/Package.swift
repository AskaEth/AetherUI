// swift-tools-version: 5.9
import PackageDescription

let package = Package(
    name: "AetherUI",
    platforms: [.iOS(.v16), .macOS(.v13)],
    products: [.library(name: "AetherUI", targets: ["AetherUI"])],
    targets: [
        .target(name: "AetherUI"),
        .testTarget(name: "AetherUITests", dependencies: ["AetherUI"])
    ]
)
