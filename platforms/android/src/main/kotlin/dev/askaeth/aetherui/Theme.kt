// SPDX-License-Identifier: Apache-2.0
package dev.askaeth.aetherui

enum class AetherTone(val ink: AetherRole, val fill: AetherRole) {
    Primary(AetherRole.Primary, AetherRole.Soft),
    Success(AetherRole.Success, AetherRole.SuccessSoft),
    Warning(AetherRole.Warning, AetherRole.WarningSoft),
    Danger(AetherRole.Danger, AetherRole.DangerSoft)
}

data class AetherTheme(
    val palette: AetherPalette = AetherPalette.Standard,
    val dark: Boolean? = null,
    val radius: AetherRadius = AetherRadius.Standard,
    val density: AetherDensity = AetherDensity.Comfortable,
    val surface: AetherSurface = AetherSurface.Frosted,
    val containers: Boolean = false,
    val reducedMotion: Boolean = false,
    val reducedTransparency: Boolean = false
) {
    fun rgb(role: AetherRole): Int =
        AetherTokens.colors[palette.ordinal * 2 + if (dark == true) 1 else 0][role.ordinal]

    val panelRadius get() = AetherTokens.radii[radius.ordinal][0]
    val controlRadius get() = AetherTokens.radii[radius.ordinal][1]
    val microRadius get() = AetherTokens.radii[radius.ordinal][2]
    val controlHeight get() = AetherTokens.sizes[density.ordinal][0]
    val padding get() = AetherTokens.sizes[density.ordinal][1]
    val fast get() = if (reducedMotion) 0 else AetherTokens.fast
    val slow get() = if (reducedMotion) 0 else AetherTokens.slow
    val opacity get() = if (reducedTransparency) 1f
        else AetherTokens.opacity[surface.ordinal][if (dark == true) 1 else 0] / 100f
    fun showsContainer(local: Boolean? = null) = local ?: containers
}
