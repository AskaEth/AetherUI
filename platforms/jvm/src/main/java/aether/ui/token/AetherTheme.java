/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

import java.awt.Color;
import java.util.Objects;

/**
 * Immutable appearance configuration: independent axes for theme, palette, surface mode,
 * transparency profile, radius grade, density, container surface switch and accessibility
 * fallbacks.
 */
public final class AetherTheme {
    private final ThemeMode themeMode;
    private final PaletteName paletteName;
    private final Density density;
    private final SurfaceMode surfaceMode;
    private final TransparencyLevel transparencyLevel;
    private final RadiusMode radiusMode;
    private final ContainerMode containerMode;
    private final boolean reducedTransparency;
    private final boolean reducedMotion;
    private final boolean highContrast;
    private final boolean backdropBlurAvailable;

    private AetherTheme(Builder b) {
        this.themeMode = b.themeMode;
        this.paletteName = b.paletteName;
        this.density = b.density;
        this.surfaceMode = b.surfaceMode;
        this.transparencyLevel = b.transparencyLevel;
        this.radiusMode = b.radiusMode;
        this.containerMode = b.containerMode;
        this.reducedTransparency = b.reducedTransparency;
        this.reducedMotion = b.reducedMotion;
        this.highContrast = b.highContrast;
        this.backdropBlurAvailable = b.backdropBlurAvailable;
    }

    /** Shared defaults. Swing has no backdrop sampling/blur, so surfaces use the solid fallback. */
    public static AetherTheme defaults() {
        return builder().build();
    }

    public static AetherTheme light() {
        return defaults();
    }

    public static AetherTheme dark() {
        return defaults().withThemeMode(ThemeMode.DARK);
    }

    public static Builder builder() {
        return new Builder();
    }

    public ThemeMode themeMode() {
        return themeMode;
    }

    public PaletteName paletteName() {
        return paletteName;
    }

    public Density density() {
        return density;
    }

    public SurfaceMode surfaceMode() {
        return surfaceMode;
    }

    public TransparencyLevel transparencyLevel() {
        return transparencyLevel;
    }

    public RadiusMode radiusMode() {
        return radiusMode;
    }

    /**
     * Global container surface switch aligned with Web {@code data-ae-container}.
     * Defaults to OFF; individual container components may override it locally.
     */
    public ContainerMode containerMode() {
        return containerMode;
    }

    public boolean reducedTransparency() {
        return reducedTransparency;
    }

    public boolean reducedMotion() {
        return reducedMotion;
    }

    /**
     * Host-set high-contrast preference (Web {@code prefers-contrast: more} / forced colors).
     * Falls back to opaque no-wash surfaces, no blur, no highlight and no soft shadows.
     */
    public boolean highContrast() {
        return highContrast;
    }

    /**
     * Whether the host reports backdrop sampling/blur capability.
     * Swing cannot blur the background, so this defaults to false and surfaces follow the
     * shared reduced fallback (opaque fill, blur 0, in-surface tint kept). Hosts painting a
     * controlled ambient backdrop may opt in to translucent fills as a static approximation.
     */
    public boolean backdropBlurAvailable() {
        return backdropBlurAvailable;
    }

    public Palette palette() {
        return Palette.of(paletteName, themeMode);
    }

    public Color color(ColorRole role) {
        return palette().color(role);
    }

    public AetherTheme withThemeMode(ThemeMode value) {
        return toBuilder().themeMode(value).build();
    }

    public AetherTheme withPaletteName(PaletteName value) {
        return toBuilder().paletteName(value).build();
    }

    public AetherTheme withDensity(Density value) {
        return toBuilder().density(value).build();
    }

    public AetherTheme withSurfaceMode(SurfaceMode value) {
        return toBuilder().surfaceMode(value).build();
    }

    public AetherTheme withTransparencyLevel(TransparencyLevel value) {
        return toBuilder().transparencyLevel(value).build();
    }

    public AetherTheme withRadiusMode(RadiusMode value) {
        return toBuilder().radiusMode(value).build();
    }

    public AetherTheme withContainerMode(ContainerMode value) {
        return toBuilder().containerMode(value).build();
    }

    public AetherTheme withReducedTransparency(boolean value) {
        return toBuilder().reducedTransparency(value).build();
    }

    public AetherTheme withReducedMotion(boolean value) {
        return toBuilder().reducedMotion(value).build();
    }

    public AetherTheme withHighContrast(boolean value) {
        return toBuilder().highContrast(value).build();
    }

    public AetherTheme withBackdropBlurAvailable(boolean value) {
        return toBuilder().backdropBlurAvailable(value).build();
    }

    public Builder toBuilder() {
        Builder b = new Builder();
        b.themeMode = themeMode;
        b.paletteName = paletteName;
        b.density = density;
        b.surfaceMode = surfaceMode;
        b.transparencyLevel = transparencyLevel;
        b.radiusMode = radiusMode;
        b.containerMode = containerMode;
        b.reducedTransparency = reducedTransparency;
        b.reducedMotion = reducedMotion;
        b.highContrast = highContrast;
        b.backdropBlurAvailable = backdropBlurAvailable;
        return b;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof AetherTheme that)) return false;
        return reducedTransparency == that.reducedTransparency
                && reducedMotion == that.reducedMotion
                && highContrast == that.highContrast
                && backdropBlurAvailable == that.backdropBlurAvailable
                && themeMode == that.themeMode
                && paletteName == that.paletteName
                && density == that.density
                && surfaceMode == that.surfaceMode
                && transparencyLevel == that.transparencyLevel
                && radiusMode == that.radiusMode
                && containerMode == that.containerMode;
    }

    @Override
    public int hashCode() {
        return Objects.hash(themeMode, paletteName, density, surfaceMode, transparencyLevel,
                radiusMode, containerMode, reducedTransparency, reducedMotion, highContrast,
                backdropBlurAvailable);
    }

    @Override
    public String toString() {
        return "AetherTheme{" + themeMode.key() + ", palette=" + paletteName.key()
                + ", density=" + density.key() + ", surface=" + surfaceMode.key()
                + ", transparency=" + transparencyLevel.key() + ", radius=" + radiusMode.key()
                + ", container=" + containerMode.key()
                + ", reducedTransparency=" + reducedTransparency
                + ", reducedMotion=" + reducedMotion
                + ", highContrast=" + highContrast
                + ", backdropBlurAvailable=" + backdropBlurAvailable + '}';
    }

    public static final class Builder {
        private ThemeMode themeMode = Tokens.DEFAULT_THEME;
        private PaletteName paletteName = Tokens.DEFAULT_PALETTE;
        private Density density = Tokens.DEFAULT_DENSITY;
        private SurfaceMode surfaceMode = Tokens.DEFAULT_SURFACE;
        private TransparencyLevel transparencyLevel = Tokens.DEFAULT_TRANSPARENCY;
        private RadiusMode radiusMode = Tokens.DEFAULT_RADIUS;
        private ContainerMode containerMode = Tokens.DEFAULT_CONTAINER;
        private boolean reducedTransparency;
        private boolean reducedMotion;
        private boolean highContrast;
        private boolean backdropBlurAvailable;

        private Builder() {}

        public Builder themeMode(ThemeMode value) {
            this.themeMode = Objects.requireNonNull(value, "themeMode");
            return this;
        }

        public Builder paletteName(PaletteName value) {
            this.paletteName = Objects.requireNonNull(value, "paletteName");
            return this;
        }

        public Builder density(Density value) {
            this.density = Objects.requireNonNull(value, "density");
            return this;
        }

        public Builder surfaceMode(SurfaceMode value) {
            this.surfaceMode = Objects.requireNonNull(value, "surfaceMode");
            return this;
        }

        public Builder transparencyLevel(TransparencyLevel value) {
            this.transparencyLevel = Objects.requireNonNull(value, "transparencyLevel");
            return this;
        }

        public Builder radiusMode(RadiusMode value) {
            this.radiusMode = Objects.requireNonNull(value, "radiusMode");
            return this;
        }

        public Builder containerMode(ContainerMode value) {
            this.containerMode = Objects.requireNonNull(value, "containerMode");
            return this;
        }

        public Builder reducedTransparency(boolean value) {
            this.reducedTransparency = value;
            return this;
        }

        public Builder reducedMotion(boolean value) {
            this.reducedMotion = value;
            return this;
        }

        public Builder highContrast(boolean value) {
            this.highContrast = value;
            return this;
        }

        public Builder backdropBlurAvailable(boolean value) {
            this.backdropBlurAvailable = value;
            return this;
        }

        public AetherTheme build() {
            return new AetherTheme(this);
        }
    }
}
