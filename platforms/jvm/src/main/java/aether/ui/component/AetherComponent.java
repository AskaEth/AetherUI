/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.render.SurfaceResolver;
import aether.ui.render.SurfaceStyle;
import aether.ui.token.AetherTheme;
import aether.ui.token.ColorRole;
import aether.ui.token.ContainerMode;
import aether.ui.token.Palette;
import aether.ui.token.RadiusMode;
import aether.ui.token.RadiusShape;
import aether.ui.token.SurfaceMode;
import aether.ui.token.TransparencyLevel;

import javax.swing.JPanel;
import java.awt.Color;
import java.util.Objects;

/**
 * Base for Aether-rendered Swing components.
 * Holds the theme plus optional local overrides for surface mode, transparency, radius and
 * container surface mode. Local overrides always win over the theme value; {@code null}
 * restores following the theme.
 */
public abstract class AetherComponent extends JPanel {
    private static final long serialVersionUID = 1L;
    private AetherTheme theme;
    private SurfaceMode surfaceModeOverride;
    private TransparencyLevel transparencyOverride;
    private RadiusMode radiusModeOverride;
    private ContainerMode containerModeOverride;

    protected AetherComponent(AetherTheme theme) {
        this.theme = Objects.requireNonNull(theme, "theme");
        setOpaque(false);
        setBackground(new Color(0, 0, 0, 0));
    }

    public AetherTheme theme() {
        return theme;
    }

    public void setTheme(AetherTheme theme) {
        this.theme = Objects.requireNonNull(theme, "theme");
        revalidate();
        repaint();
    }

    public SurfaceMode surfaceModeOverride() {
        return surfaceModeOverride;
    }

    public void setSurfaceModeOverride(SurfaceMode mode) {
        this.surfaceModeOverride = mode;
        repaint();
    }

    public TransparencyLevel transparencyOverride() {
        return transparencyOverride;
    }

    public void setTransparencyOverride(TransparencyLevel level) {
        this.transparencyOverride = level;
        repaint();
    }

    public RadiusMode radiusModeOverride() {
        return radiusModeOverride;
    }

    public void setRadiusModeOverride(RadiusMode mode) {
        this.radiusModeOverride = mode;
        repaint();
    }

    public SurfaceMode effectiveSurfaceMode() {
        return surfaceModeOverride != null ? surfaceModeOverride : theme.surfaceMode();
    }

    public TransparencyLevel effectiveTransparency() {
        return transparencyOverride != null ? transparencyOverride : theme.transparencyLevel();
    }

    public RadiusMode effectiveRadiusMode() {
        return radiusModeOverride != null ? radiusModeOverride : theme.radiusMode();
    }

    public ContainerMode containerModeOverride() {
        return containerModeOverride;
    }

    public void setContainerModeOverride(ContainerMode mode) {
        this.containerModeOverride = mode;
        repaint();
    }

    public ContainerMode effectiveContainerMode() {
        return containerModeOverride != null ? containerModeOverride : theme.containerMode();
    }

    /** Whether a container-type component should paint its container shell. */
    public boolean isContainerSurfaceVisible() {
        return effectiveContainerMode() == ContainerMode.ON;
    }

    public SurfaceStyle resolveSurfaceStyle() {
        return SurfaceResolver.resolve(theme, surfaceModeOverride, transparencyOverride);
    }

    public int effectiveRadius(RadiusShape shape) {
        return shape.radius(effectiveRadiusMode());
    }

    protected Palette palette() {
        return theme.palette();
    }

    protected Color color(ColorRole role) {
        return theme.color(role);
    }
}
