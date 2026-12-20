/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.verify;

import aether.ui.Aether;
import aether.ui.component.AetherAlert;
import aether.ui.component.AetherBadge;
import aether.ui.component.AetherButton;
import aether.ui.component.AetherCheckbox;
import aether.ui.component.AetherLabel;
import aether.ui.component.AetherProgress;
import aether.ui.component.AetherRadio;
import aether.ui.component.AetherRadioGroup;
import aether.ui.component.AetherSlider;
import aether.ui.component.AetherSwitch;
import aether.ui.component.AetherTabs;
import aether.ui.component.AetherTextField;
import aether.ui.component.GlassCard;
import aether.ui.demo.AetherDemo;
import aether.ui.render.AetherColors;
import aether.ui.render.AetherPainter;
import aether.ui.render.Easing;
import aether.ui.render.SurfaceResolver;
import aether.ui.render.SurfaceStyle;
import aether.ui.token.AetherTheme;
import aether.ui.token.ColorRole;
import aether.ui.token.Density;
import aether.ui.token.Motion;
import aether.ui.token.Palette;
import aether.ui.token.PaletteName;
import aether.ui.token.RadiusMode;
import aether.ui.token.RadiusShape;
import aether.ui.token.ShadowSpec;
import aether.ui.token.SurfaceMode;
import aether.ui.token.ThemeMode;
import aether.ui.token.Tokens;
import aether.ui.token.TransparencyLevel;
import aether.ui.token.Typography;

import javax.imageio.ImageIO;
import javax.swing.JComponent;
import java.awt.Color;
import java.awt.Component;
import java.awt.Container;
import java.awt.Dimension;
import java.awt.Graphics2D;
import java.awt.event.MouseEvent;
import java.awt.image.BufferedImage;
import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.atomic.AtomicInteger;
import javax.swing.event.ChangeEvent;

/**
 * Minimal headless verification for the JVM Swing package:
 * 1) token values match foundations/tokens.json;
 * 2) core components render without exceptions and expose expected colours, radius and states.
 *
 * Run with: java -Djava.awt.headless=true -cp <classes> aether.ui.verify.AetherUiVerification
 */
public final class AetherUiVerification {
    private static int checks;

    private AetherUiVerification() {}

    public static void main(String[] args) throws Exception {
        System.setProperty("java.awt.headless", "true");
        Path outDir = null;
        for (int i = 0; i < args.length; i++) {
            if ("--out".equals(args[i]) && i + 1 < args.length) {
                outDir = Paths.get(args[++i]);
            }
        }
        try {
            verifyTokenAlignment();
            verifySurfaceAndRadius();
            verifyButtons();
            verifyBadges();
            verifySwitch();
            verifyThemesAndPalettes();
            verifyTypographyDensityMotion();
            verifyTextField();
            verifyCheckboxAndRadio();
            verifySliderAndProgress();
            verifyAlerts();
            verifyTabs();
            if (outDir != null) {
                saveSamples(outDir);
            }
            System.out.println("Aether UI JVM verification PASSED (" + checks + " checks)");
        } catch (Throwable t) {
            System.err.println("Aether UI JVM verification FAILED: " + t);
            t.printStackTrace();
            System.exit(1);
        }
    }

    // ------------------------------------------------------------------ tokens

    private static void verifyTokenAlignment() throws IOException {
        Path tokensPath = locateTokens();
        Map<String, Object> tokens = obj(parseJson(Files.readString(tokensPath)));

        check(str(tokens.get("name")).equals(Tokens.NAME), "tokens.name matches Tokens.NAME");
        check(str(tokens.get("version")).equals(Tokens.VERSION), "tokens.version matches Tokens.VERSION");
        Map<String, Object> defaults = obj(tokens.get("defaults"));
        check(ThemeMode.fromKey(str(defaults.get("theme"))) == Tokens.DEFAULT_THEME, "default theme");
        check(PaletteName.fromKey(str(defaults.get("palette"))) == Tokens.DEFAULT_PALETTE, "default palette");
        check(Density.fromKey(str(defaults.get("density"))) == Tokens.DEFAULT_DENSITY, "default density");
        check(SurfaceMode.fromKey(str(defaults.get("surface"))) == Tokens.DEFAULT_SURFACE, "default surface");
        check(TransparencyLevel.fromKey(str(defaults.get("transparency"))) == Tokens.DEFAULT_TRANSPARENCY,
                "default transparency");
        check(RadiusMode.fromKey(str(defaults.get("radius"))) == Tokens.DEFAULT_RADIUS, "default radius");

        // Themes: light/dark semantic colours, highlight, shadows and shadowFloat.
        for (ThemeMode mode : ThemeMode.values()) {
            String modeKey = mode.key();
            Map<String, Object> colors = obj(get(tokens, "themes", modeKey, "color"));
            Palette defaultPalette = Palette.of(PaletteName.DEFAULT, mode);
            for (Map.Entry<String, Object> entry : colors.entrySet()) {
                ColorRole role = ColorRole.fromJsonKey(entry.getKey());
                checkColor(defaultPalette.color(role), str(entry.getValue()),
                        "themes." + modeKey + ".color." + entry.getKey());
            }
            Map<String, Object> highlight = obj(get(tokens, "themes", modeKey, "highlight"));
            checkColor(Tokens.highlightColor(mode), str(highlight.get("color")),
                    "themes." + modeKey + ".highlight.color");
            checkClose(Tokens.highlightOpacity(mode), num(highlight.get("opacity")),
                    "themes." + modeKey + ".highlight.opacity");

            verifyShadowList(arr(get(tokens, "themes", modeKey, "shadow")), Tokens.shadows(mode),
                    "themes." + modeKey + ".shadow");
            verifyShadowList(arr(get(tokens, "themes", modeKey, "shadowFloat")), Tokens.shadowsFloat(mode),
                    "themes." + modeKey + ".shadowFloat");
        }

        // Five palettes x two themes x all 26 colour roles.
        Map<String, Object> palettes = obj(tokens.get("palettes"));
        for (PaletteName paletteName : PaletteName.values()) {
            for (ThemeMode mode : ThemeMode.values()) {
                Map<String, Object> values = obj(get(palettes, paletteName.key(), mode.key()));
                Palette palette = Palette.of(paletteName, mode);
                check(values.size() == ColorRole.values().length,
                        "palette " + paletteName.key() + "/" + mode.key() + " has 26 roles");
                for (ColorRole role : ColorRole.values()) {
                    Object value = values.get(role.jsonKey());
                    check(value != null, "palette role present: " + paletteName.key() + "/" + mode.key()
                            + "/" + role.jsonKey());
                    checkColor(palette.color(role), str(value),
                            "palettes." + paletteName.key() + "." + mode.key() + "." + role.jsonKey());
                }
            }
        }
        check(PaletteName.values().length == 5, "five paired palettes");
        check(PaletteName.DEFAULT.label().equals("蓝白粉"), "default palette label 蓝白粉");
        check(PaletteName.fromKey("unknown-palette") == PaletteName.DEFAULT,
                "unknown palette resolves to default");

        // Radius scales and modes.
        Map<String, Object> radius = obj(tokens.get("radius"));
        check((int) num(radius.get("sm")) == Tokens.RADIUS_SM, "radius.sm");
        check((int) num(radius.get("md")) == Tokens.RADIUS_MD, "radius.md");
        check((int) num(radius.get("lg")) == Tokens.RADIUS_LG, "radius.lg");
        check((int) num(radius.get("xl")) == Tokens.RADIUS_XL, "radius.xl");
        Map<String, Object> subtle = obj(get(tokens, "radiusModes", "subtle"));
        check((int) num(subtle.get("panel")) == Tokens.RADIUS_SUBTLE_PANEL, "radiusModes.subtle.panel");
        check((int) num(subtle.get("control")) == Tokens.RADIUS_SUBTLE_CONTROL, "radiusModes.subtle.control");
        check((int) num(subtle.get("micro")) == Tokens.RADIUS_SUBTLE_MICRO, "radiusModes.subtle.micro");
        check((int) num(get(tokens, "radiusModes", "none")) == Tokens.RADIUS_NONE, "radiusModes.none");
        check(RadiusShape.PANEL.radius(RadiusMode.DEFAULT) == Tokens.RADIUS_XL, "default panel radius");
        check(RadiusShape.CONTROL.radius(RadiusMode.DEFAULT) == Tokens.RADIUS_MD, "default control radius");
        check(RadiusShape.MICRO.radius(RadiusMode.DEFAULT) == Tokens.RADIUS_SM, "default micro radius");
        check(RadiusShape.PANEL.radius(RadiusMode.SUBTLE) == 10, "subtle panel radius");
        check(RadiusShape.CONTROL.radius(RadiusMode.SUBTLE) == 6, "subtle control radius");
        check(RadiusShape.MICRO.radius(RadiusMode.SUBTLE) == 3, "subtle micro radius");
        for (RadiusShape shape : RadiusShape.values()) {
            check(shape.radius(RadiusMode.NONE) == 0, "none radius for " + shape);
        }

        // Spacing and density.
        List<Object> spacing = arr(tokens.get("spacing"));
        check(spacing.size() == Tokens.SPACING.length, "spacing length");
        for (int i = 0; i < spacing.size(); i++) {
            check((int) num(spacing.get(i)) == Tokens.SPACING[i], "spacing[" + i + "]");
        }
        Map<String, Object> densityMap = obj(tokens.get("density"));
        for (Density density : Density.values()) {
            Map<String, Object> d = obj(densityMap.get(density.key()));
            check((int) num(d.get("controlHeight")) == density.controlHeight(),
                    "density." + density.key() + ".controlHeight");
            check((int) num(d.get("cardPadding")) == density.cardPadding(),
                    "density." + density.key() + ".cardPadding");
        }

        // Surface modes and nested layers.
        Map<String, Object> surfaceModes = obj(tokens.get("surfaceModes"));
        Map<String, Object> nested = obj(surfaceModes.get("nestedLayers"));
        Map<String, Object> steps = obj(nested.get("opacityStep"));
        check((int) num(nested.get("maxDepth")) == Tokens.NESTED_MAX_DEPTH, "nestedLayers.maxDepth");
        for (SurfaceMode surface : SurfaceMode.values()) {
            Map<String, Object> m = obj(get(surfaceModes, "modes", surface.key()));
            checkClose(surface.opacity(ThemeMode.LIGHT), num(get(m, "opacity", "light")),
                    "surfaceModes." + surface.key() + ".opacity.light");
            checkClose(surface.opacity(ThemeMode.DARK), num(get(m, "opacity", "dark")),
                    "surfaceModes." + surface.key() + ".opacity.dark");
            check((int) num(m.get("blur")) == surface.blurRadius(),
                    "surfaceModes." + surface.key() + ".blur");
            checkClose(surface.actionControlOpacity(), num(get(m, "controlOpacity", "action")),
                    "surfaceModes." + surface.key() + ".controlOpacity.action");
            checkClose(surface.statusControlOpacity(), num(get(m, "controlOpacity", "status")),
                    "surfaceModes." + surface.key() + ".controlOpacity.status");
            checkClose(surface.layerOpacityStep(), num(steps.get(surface.key())),
                    "surfaceModes.nestedLayers.opacityStep." + surface.key());
        }
        List<Object> nestedLevels = arr(nested.get("levels"));
        for (int i = 0; i < nestedLevels.size(); i++) {
            Map<String, Object> level = obj(nestedLevels.get(i));
            int depth = (int) num(level.get("depth"));
            check(depth == i + 1, "nested level depth " + depth);
            check(Tokens.nestedTint(depth).jsonKey().equals(str(level.get("tint"))),
                    "nested level tint depth " + depth);
            checkClose(Tokens.nestedMix(depth), num(level.get("mix")), "nested level mix depth " + depth);
        }

        // Transparency levels and reduced fallback.
        Map<String, Object> levels = obj(get(tokens, "transparencyLevels", "levels"));
        for (String key : List.of("mica", "frosted", "ultra")) {
            TransparencyLevel level = TransparencyLevel.fromKey(key);
            Map<String, Object> l = obj(levels.get(key));
            Map<String, Object> fillOpacity = obj(l.get("fillOpacity"));
            Map<String, Object> stateOpacity = obj(l.get("stateOpacity"));
            for (ThemeMode mode : ThemeMode.values()) {
                String mk = mode.key();
                Map<String, Object> fill = obj(fillOpacity.get(mk));
                checkClose(level.softOpacity(mode), num(fill.get("soft")), key + ".fillOpacity." + mk + ".soft");
                checkClose(level.frostedOpacity(mode), num(fill.get("frosted")),
                        key + ".fillOpacity." + mk + ".frosted");
                checkClose(level.glassOpacity(mode), num(fill.get("glass")),
                        key + ".fillOpacity." + mk + ".glass");
                Map<String, Object> state = obj(stateOpacity.get(mk));
                checkClose(level.actionOpacity(mode), num(state.get("action")),
                        key + ".stateOpacity." + mk + ".action");
                checkClose(level.statusOpacity(mode), num(state.get("status")),
                        key + ".stateOpacity." + mk + ".status");
                checkClose(level.trackOpacity(mode), num(state.get("track")),
                        key + ".stateOpacity." + mk + ".track");
            }
            Map<String, Object> wash = obj(l.get("washOpacity"));
            checkClose(level.washStartOpacity(), num(wash.get("start")), key + ".washOpacity.start");
            checkClose(level.washMiddleOpacity(), num(wash.get("middle")), key + ".washOpacity.middle");
            checkClose(level.washEndOpacity(), num(wash.get("end")), key + ".washOpacity.end");
            checkClose(level.dialogBackdropOpacity(), num(l.get("dialogBackdropOpacity")),
                    key + ".dialogBackdropOpacity");
        }
        checkClose(num(get(tokens, "reducedTransparency", "blur")), Tokens.REDUCED_BLUR, "reducedTransparency.blur");
        checkClose(num(get(tokens, "reducedTransparency", "fillOpacity")), Tokens.REDUCED_FILL_OPACITY,
                "reducedTransparency.fillOpacity");

        // Control glass.
        Map<String, Object> controlGlass = obj(tokens.get("controlGlass"));
        checkClose(Tokens.CONTROL_GLASS_ACTION_OPACITY, num(controlGlass.get("actionOpacity")),
                "controlGlass.actionOpacity");
        for (ThemeMode mode : ThemeMode.values()) {
            String mk = mode.key();
            checkClose(Tokens.CONTROL_GLASS_STATUS_OPACITY, num(get(controlGlass, "statusOpacity", mk)),
                    "controlGlass.statusOpacity." + mk);
            checkClose(Tokens.CONTROL_GLASS_TRACK_OPACITY, num(get(controlGlass, "trackOpacity", mk)),
                    "controlGlass.trackOpacity." + mk);
            Map<String, Object> ink = obj(get(controlGlass, mk));
            checkColor(Tokens.actionInk(mode), str(ink.get("actionInk")), "controlGlass." + mk + ".actionInk");
            checkColor(Tokens.dangerInk(mode), str(ink.get("dangerInk")), "controlGlass." + mk + ".dangerInk");
            checkColor(Tokens.trackInk(mode), str(ink.get("trackInk")), "controlGlass." + mk + ".trackInk");
        }

        // Typography: font candidate stack and all role metrics.
        List<Object> fontStack = arr(get(tokens, "typography", "font"));
        check(fontStack.size() == Typography.FONT_CANDIDATES.size(), "typography.font length");
        for (int i = 0; i < fontStack.size(); i++) {
            check(str(fontStack.get(i)).equals(Typography.FONT_CANDIDATES.get(i)),
                    "typography.font[" + i + "]");
        }
        for (Typography.Role role : Typography.Role.values()) {
            String roleKey = switch (role) {
                case DISPLAY -> "display";
                case PAGE_TITLE -> "pageTitle";
                case SECTION_TITLE -> "sectionTitle";
                case BODY -> "body";
                case CONTROL -> "control";
                case CAPTION -> "caption";
            };
            Map<String, Object> metrics = obj(get(tokens, "typography", "roles", roleKey));
            check((int) num(metrics.get("size")) == role.size(), "typography.roles." + roleKey + ".size");
            check((int) num(metrics.get("lineHeight")) == role.lineHeight(),
                    "typography.roles." + roleKey + ".lineHeight");
            check((int) num(metrics.get("weight")) == role.weight(),
                    "typography.roles." + roleKey + ".weight");
        }

        // Motion: durations, bezier ease and press feedback.
        Map<String, Object> motion = obj(tokens.get("motion"));
        check((int) num(motion.get("fast")) == Motion.FAST_MS, "motion.fast");
        check((int) num(motion.get("slow")) == Motion.SLOW_MS, "motion.slow");
        check((int) num(motion.get("reduced")) == Motion.REDUCED_MS, "motion.reduced");
        verifyCurve(arr(motion.get("ease")), Motion.EASE, "motion.ease");
        Map<String, Object> press = obj(motion.get("press"));
        checkClose(Motion.PRESS_SCALE, num(press.get("scale")), "motion.press.scale");
        check((int) num(press.get("duration")) == Motion.PRESS_DURATION_MS, "motion.press.duration");
        verifyCurve(arr(press.get("releaseEase")), Motion.RELEASE_EASE, "motion.press.releaseEase");

        // Lighting and ambient.
        check(str(get(tokens, "lighting", "source")).equals(Tokens.LIGHTING_SOURCE), "lighting.source");
        checkClose(num(get(tokens, "lighting", "highlightEnd")), Tokens.HIGHLIGHT_END, "lighting.highlightEnd");
        List<Object> ambientRoles = arr(get(tokens, "ambient", "colorRoles"));
        check(ambientRoles.size() == 2 && str(ambientRoles.get(0)).equals(Tokens.AMBIENT_TINT.jsonKey())
                && str(ambientRoles.get(1)).equals(Tokens.AMBIENT_PAIR.jsonKey()), "ambient.colorRoles");
        check((int) num(get(tokens, "ambient", "blurReference")) == Tokens.AMBIENT_BLUR_REFERENCE,
                "ambient.blurReference");
        checkClose(Tokens.AMBIENT_WASH_START, num(get(tokens, "ambient", "tintOpacity", "start")),
                "ambient.tintOpacity.start");
        checkClose(Tokens.AMBIENT_WASH_MIDDLE, num(get(tokens, "ambient", "tintOpacity", "middle")),
                "ambient.tintOpacity.middle");
        checkClose(Tokens.AMBIENT_WASH_END, num(get(tokens, "ambient", "tintOpacity", "end")),
                "ambient.tintOpacity.end");
        Map<String, Object> tintPairs = obj(get(tokens, "ambient", "tintPairs"));
        for (String tintKey : List.of("mist", "iris", "peach", "mint")) {
            check(Tokens.tintPair(ColorRole.fromJsonKey(tintKey)).jsonKey().equals(str(tintPairs.get(tintKey))),
                    "ambient.tintPairs." + tintKey);
        }

        // Directional shadow.
        Map<String, Object> directional = obj(tokens.get("shadowDirectional"));
        for (ThemeMode mode : ThemeMode.values()) {
            Map<String, Object> s = obj(directional.get(mode.key()));
            ShadowSpec spec = Tokens.shadowDirectional(mode);
            checkClose(spec.x(), num(s.get("x")), "shadowDirectional." + mode.key() + ".x");
            checkClose(spec.y(), num(s.get("y")), "shadowDirectional." + mode.key() + ".y");
            checkClose(spec.blur(), num(s.get("blur")), "shadowDirectional." + mode.key() + ".blur");
            checkClose(spec.spread(), num(s.get("spread")), "shadowDirectional." + mode.key() + ".spread");
            checkClose(spec.opacity(), num(s.get("opacity")), "shadowDirectional." + mode.key() + ".opacity");
            checkColor(new Color(spec.rgb()), str(s.get("color")), "shadowDirectional." + mode.key() + ".color");
        }
    }

    private static void verifyCurve(List<Object> json, double[] expected, String label) {
        check(json.size() == expected.length, label + " length");
        for (int i = 0; i < expected.length; i++) {
            checkClose(expected[i], num(json.get(i)), label + "[" + i + "]");
        }
    }

    private static void verifyShadowList(List<Object> json, List<ShadowSpec> specs, String label) {
        check(json.size() == specs.size(), label + " size");
        for (int i = 0; i < specs.size(); i++) {
            Map<String, Object> s = obj(json.get(i));
            ShadowSpec spec = specs.get(i);
            checkClose(spec.x(), num(s.get("x")), label + "[" + i + "].x");
            checkClose(spec.y(), num(s.get("y")), label + "[" + i + "].y");
            checkClose(spec.blur(), num(s.get("blur")), label + "[" + i + "].blur");
            checkClose(spec.spread(), num(s.get("spread")), label + "[" + i + "].spread");
            checkClose(spec.opacity(), num(s.get("opacity")), label + "[" + i + "].opacity");
            checkColor(new Color(spec.rgb()), str(s.get("color")), label + "[" + i + "].color");
        }
    }

    private static Path locateTokens() {
        String configured = System.getProperty("aether.tokens");
        if (configured != null) {
            Path p = Paths.get(configured);
            if (Files.exists(p)) {
                return p;
            }
        }
        Path cursor = Paths.get("").toAbsolutePath();
        while (cursor != null) {
            Path candidate = cursor.resolve("foundations").resolve("tokens.json");
            if (Files.exists(candidate)) {
                return candidate;
            }
            cursor = cursor.getParent();
        }
        throw new IllegalStateException("Could not locate foundations/tokens.json from " + Paths.get("").toAbsolutePath());
    }

    // ------------------------------------------------------------------ rendering: surfaces and radius

    private static void verifySurfaceAndRadius() {
        AetherTheme light = AetherTheme.defaults();
        AetherTheme translucent = light.withBackdropBlurAvailable(true);

        GlassCard card = new GlassCard(light);
        BufferedImage fallback = render(card, 320, 220);
        int sx = AetherPainter.CARD_CHROME;
        int sy = AetherPainter.CARD_CHROME;
        int sw = 320 - AetherPainter.CARD_CHROME * 2;
        int sh = 220 - AetherPainter.CARD_CHROME * 2;
        Color surfaceLight = light.color(ColorRole.SURFACE);
        int center = fallback.getRGB(sx + sw / 2, sy + sh / 2);
        check(alpha(center) == 255, "solid fallback card centre is opaque");
        check(nearColor(center, surfaceLight, 22), "fallback card centre near surface colour");
        check(alpha(fallback.getRGB(0, 0)) == 0, "card outside chrome is transparent");
        check(!containsOpaqueColor(fallback, light.color(ColorRole.BORDER)),
                "card draws no solid border stroke");

        // Directional shadow: bottom-right has more alpha than top-left.
        int shadowBottomRight = alpha(fallback.getRGB(sx + sw - 4, sy + sh + 5));
        int shadowTopLeft = alpha(fallback.getRGB(sx - 6, sy - 6));
        check(shadowBottomRight > 0, "card has outward shadow below surface");
        check(shadowBottomRight > shadowTopLeft, "shadow is directional (bottom-right stronger)");

        // Radius: default rounded corners vs none.
        check(card.effectiveRadius(RadiusShape.PANEL) == 24, "default card radius is 24");
        int cornerDefault = alpha(fallback.getRGB(sx + 2, sy + 2));
        card.setRadiusModeOverride(RadiusMode.NONE);
        BufferedImage square = render(card, 320, 220);
        int cornerNone = alpha(square.getRGB(sx + 2, sy + 2));
        check(cornerNone > 200, "radius none card corner is filled");
        check(cornerDefault < cornerNone, "default card corner is rounded (less alpha than square corner)");
        check(card.effectiveRadius(RadiusShape.PANEL) == 0, "local radius override wins over theme");
        card.setRadiusModeOverride(RadiusMode.SUBTLE);
        check(card.effectiveRadius(RadiusShape.PANEL) == 10, "subtle panel radius is 10");
        card.setRadiusModeOverride(null);
        check(card.effectiveRadius(RadiusShape.PANEL) == 24, "clearing local radius follows theme");

        // Local override priority over global radius.
        AetherTheme noneTheme = light.withRadiusMode(RadiusMode.NONE);
        GlassCard local = new GlassCard(noneTheme);
        check(local.effectiveRadius(RadiusShape.PANEL) == 0, "global none radius");
        local.setRadiusModeOverride(RadiusMode.SUBTLE);
        check(local.effectiveRadius(RadiusShape.PANEL) == 10, "local subtle overrides global none");

        // Surface modes: fallback opaque; translucent alpha ordering mica > frosted > ultra.
        int centreX = sx + sw / 2;
        int centreY = sy + sh / 2;
        int solidAlpha = alpha(renderCardWithMode(translucent, SurfaceMode.SOLID).getRGB(centreX, centreY));
        int micaAlpha = alpha(renderCardWithMode(translucent, SurfaceMode.MICA).getRGB(centreX, centreY));
        int frostedAlpha = alpha(renderCardWithMode(translucent, SurfaceMode.FROSTED).getRGB(centreX, centreY));
        int ultraAlpha = alpha(renderCardWithMode(translucent, SurfaceMode.ULTRA).getRGB(centreX, centreY));
        check(solidAlpha == 255, "solid surface is opaque even with backdrop capability");
        check(micaAlpha > frostedAlpha && frostedAlpha > ultraAlpha,
                "translucent fill ordering mica > frosted > ultra (" + micaAlpha + "," + frostedAlpha + "," + ultraAlpha + ")");
        check(ultraAlpha > 0 && ultraAlpha < 255, "ultra surface is translucent");

        // Reduced transparency and reduced level fall back to opaque.
        GlassCard reduced = new GlassCard(translucent.withReducedTransparency(true));
        check(alpha(render(reduced, 320, 220).getRGB(centreX, centreY)) == 255,
                "reducedTransparency falls back to opaque");
        GlassCard reducedLevel = new GlassCard(translucent.withTransparencyLevel(TransparencyLevel.REDUCED));
        check(alpha(render(reducedLevel, 320, 220).getRGB(centreX, centreY)) == 255,
                "transparency=reduced falls back to opaque");
        SurfaceStyle reducedStyle = SurfaceResolver.resolve(translucent.withReducedTransparency(true), null, null);
        check(!reducedStyle.translucent() && reducedStyle.blurRadius() == 0 && reducedStyle.fillOpacity() == 1.0,
                "reduced fallback resolves opaque with blur 0");

        // Local surface override priority and nested layers.
        GlassCard localSurface = new GlassCard(translucent);
        localSurface.setSurfaceModeOverride(SurfaceMode.SOLID);
        SurfaceStyle localStyle = localSurface.resolveSurfaceStyle();
        check(localStyle.surfaceMode() == SurfaceMode.SOLID && !localStyle.translucent(),
                "local solid surface override wins over theme frosted");
        GlassCard nested = new GlassCard(translucent);
        int depth0 = alpha(render(nested, 320, 220).getRGB(centreX, centreY));
        nested.setNestingDepth(1);
        int depth1 = alpha(render(nested, 320, 220).getRGB(centreX, centreY));
        nested.setNestingDepth(3);
        int depth3 = alpha(render(nested, 320, 220).getRGB(centreX, centreY));
        check(depth1 > depth0 && depth3 > depth1, "nested layers lift surface opacity by depth");

        // Tint roles alter rendered wash.
        GlassCard mist = new GlassCard(light);
        GlassCard iris = new GlassCard(light);
        iris.setTint(ColorRole.IRIS);
        BufferedImage mistImg = render(mist, 320, 220);
        BufferedImage irisImg = render(iris, 320, 220);
        check(diffPixels(mistImg, irisImg) > 100, "tint role changes card wash");

        // Dark theme surface.
        GlassCard dark = new GlassCard(light.withThemeMode(ThemeMode.DARK));
        BufferedImage darkImg = render(dark, 320, 220);
        Color darkSurface = dark.theme().color(ColorRole.SURFACE);
        check(alpha(darkImg.getRGB(centreX, centreY)) == 255, "dark fallback card opaque");
        check(nearColor(darkImg.getRGB(centreX, centreY), darkSurface, 25), "dark card uses dark surface");
        check(AetherColors.relativeLuminance(darkSurface) < AetherColors.relativeLuminance(surfaceLight),
                "dark surface darker than light surface");

        // Render every radius mode without exception and non-empty.
        for (RadiusMode mode : RadiusMode.values()) {
            GlassCard radiusCard = new GlassCard(light.withRadiusMode(mode));
            BufferedImage img = render(radiusCard, 240, 160);
            check(nonEmpty(img), "card renders non-empty with radius " + mode.key());
        }
    }

    private static BufferedImage renderCardWithMode(AetherTheme base, SurfaceMode mode) {
        GlassCard card = new GlassCard(base);
        card.setSurfaceModeOverride(mode);
        return render(card, 320, 220);
    }

    // ------------------------------------------------------------------ rendering: buttons

    private static void verifyButtons() {
        AetherTheme theme = AetherTheme.defaults();

        AetherButton primary = new AetherButton(theme, "开始专注", AetherButton.Variant.PRIMARY);
        BufferedImage primaryImg = render(primary);
        Dimension pref = primary.getPreferredSize();
        check(pref.height == theme.density().controlHeight() + AetherPainter.CONTROL_CHROME * 2,
                "button height follows density");
        check(primary.isFocusable(), "button is focusable");
        check(primary.getAccessibleContext().getAccessibleName().equals("开始专注"),
                "button accessible name");
        int bx = AetherPainter.CONTROL_CHROME;
        int by = AetherPainter.CONTROL_CHROME;
        int bw = pref.width - AetherPainter.CONTROL_CHROME * 2;
        int bh = theme.density().controlHeight();
        check(alpha(primaryImg.getRGB(bx + bw / 2, by + bh / 2)) > 0, "primary button painted");
        check(countNearOpaque(primaryImg, theme.color(ColorRole.PRIMARY), 60) > 20,
                "primary button uses palette primary");
        check(countNearOpaque(primaryImg, theme.color(ColorRole.ON_PRIMARY), 35) > 3,
                "primary button text uses onPrimary");
        check(!containsOpaqueColor(primaryImg, theme.color(ColorRole.BORDER)),
                "primary button draws no border");

        // Secondary variant.
        AetherButton secondary = new AetherButton(theme, "修改目标", AetherButton.Variant.SECONDARY);
        BufferedImage secondaryImg = render(secondary);
        check(countNearOpaque(secondaryImg, theme.color(ColorRole.SURFACE), 25) > 20,
                "secondary button uses surface fill");
        check(countNearOpaque(secondaryImg, theme.color(ColorRole.TEXT), 55) > 3,
                "secondary button text uses text colour");
        check(!containsOpaqueColor(secondaryImg, theme.color(ColorRole.BORDER)),
                "secondary button draws no border");

        // Danger variant.
        AetherButton danger = new AetherButton(theme, "删除记录", AetherButton.Variant.DANGER);
        BufferedImage dangerImg = render(danger);
        check(countNearOpaque(dangerImg, theme.color(ColorRole.DANGER), 60) > 20,
                "danger button uses palette danger");
        check(countNearOpaque(dangerImg, theme.color(ColorRole.ON_DANGER), 35) > 3,
                "danger button text uses onDanger");

        // Rounded radius vs none.
        int cornerDefault = alpha(primaryImg.getRGB(bx + 2, by + 2));
        primary.setRadiusModeOverride(RadiusMode.NONE);
        BufferedImage primarySquare = render(primary);
        int cornerNone = alpha(primarySquare.getRGB(bx + 2, by + 2));
        check(cornerNone > 200, "square button corner filled");
        check(cornerDefault < cornerNone, "button default radius rounds corners");
        primary.setRadiusModeOverride(null);
        check(primary.effectiveRadius(RadiusShape.CONTROL) == 12, "button default radius 12");

        // Hover state.
        BufferedImage baseImg = render(primary);
        primary.dispatchEvent(new MouseEvent(primary, MouseEvent.MOUSE_ENTERED, System.currentTimeMillis(),
                0, 10, 10, 0, false));
        check(primary.isHovered(), "mouse enter sets hovered");
        BufferedImage hoverImg = render(primary);
        check(diffPixels(baseImg, hoverImg) > 100, "hover render differs from default");
        primary.dispatchEvent(new MouseEvent(primary, MouseEvent.MOUSE_EXITED, System.currentTimeMillis(),
                0, 10, 10, 0, false));
        check(!primary.isHovered(), "mouse exit clears hovered");

        // Press / release, action firing and release animation.
        AtomicInteger clicks = new AtomicInteger();
        primary.addActionListener(e -> clicks.incrementAndGet());
        primary.dispatchEvent(new MouseEvent(primary, MouseEvent.MOUSE_PRESSED, System.currentTimeMillis(),
                MouseEvent.BUTTON1_DOWN_MASK, 20, 20, 1, false, MouseEvent.BUTTON1));
        check(primary.isPressed(), "mouse press sets pressed");
        check(close(primary.pressScale(), Motion.PRESS_SCALE), "pressed scale is 0.98");
        BufferedImage pressedImg = render(primary);
        check(diffPixels(baseImg, pressedImg) > 100, "pressed render differs from default");
        primary.dispatchEvent(new MouseEvent(primary, MouseEvent.MOUSE_RELEASED, System.currentTimeMillis(),
                0, 20, 20, 1, false, MouseEvent.BUTTON1));
        check(!primary.isPressed(), "release clears pressed");
        check(clicks.get() == 1, "click fires action once");
        boolean settled = waitUntil(() -> primary.pressScale() >= 0.999, 1500);
        check(settled, "press scale eases back to 1.0 after release");

        // Focus outline (explicit hook for deterministic rendering).
        AetherButton focusButton = new AetherButton(theme, "聚焦", AetherButton.Variant.SECONDARY);
        focusButton.setShowFocusRing(true);
        BufferedImage focusImg = render(focusButton);
        check(countNear(focusImg, theme.color(ColorRole.ACCENT), 45, 64) > 10,
                "focus ring draws accent outline");

        // Disabled state.
        AetherButton disabled = new AetherButton(theme, "禁用", AetherButton.Variant.SECONDARY);
        disabled.setEnabled(false);
        AtomicInteger disabledClicks = new AtomicInteger();
        disabled.addActionListener(e -> disabledClicks.incrementAndGet());
        BufferedImage disabledImg = render(disabled);
        check(maxAlpha(disabledImg) > 50 && maxAlpha(disabledImg) <= 150,
                "disabled button rendered at reduced alpha (" + maxAlpha(disabledImg) + ")");
        disabled.dispatchEvent(new MouseEvent(disabled, MouseEvent.MOUSE_PRESSED, System.currentTimeMillis(),
                MouseEvent.BUTTON1_DOWN_MASK, 20, 20, 1, false, MouseEvent.BUTTON1));
        disabled.dispatchEvent(new MouseEvent(disabled, MouseEvent.MOUSE_RELEASED, System.currentTimeMillis(),
                0, 20, 20, 1, false, MouseEvent.BUTTON1));
        check(disabledClicks.get() == 0, "disabled button does not fire");
        check(diffPixels(baseImg, disabledImg) > 100, "disabled render differs from default");

        // Keyboard activation via input map (reduced motion to keep it immediate).
        AetherTheme reducedTheme = theme.withReducedMotion(true);
        AetherButton keyboard = new AetherButton(reducedTheme, "键盘", AetherButton.Variant.PRIMARY);
        AtomicInteger keyClicks = new AtomicInteger();
        keyboard.addActionListener(e -> keyClicks.incrementAndGet());
        keyboard.getActionMap().get("aether-press").actionPerformed(null);
        check(keyboard.isPressed(), "keyboard press sets pressed");
        keyboard.getActionMap().get("aether-release").actionPerformed(null);
        check(keyClicks.get() == 1, "keyboard release fires action");
        check(close(keyboard.pressScale(), 1.0), "reduced motion keeps press scale at 1");

        // Semantic control opacity under translucent surfaces.
        AetherTheme translucent = theme.withBackdropBlurAvailable(true);
        int solidPx = alphaButtonPixel(translucent, SurfaceMode.SOLID);
        int micaPx = alphaButtonPixel(translucent, SurfaceMode.MICA);
        int frostedPx = alphaButtonPixel(translucent, SurfaceMode.FROSTED);
        int ultraPx = alphaButtonPixel(translucent, SurfaceMode.ULTRA);
        check(solidPx == 255, "solid surface keeps semantic button opaque");
        check(solidPx > micaPx && micaPx > frostedPx && frostedPx > ultraPx,
                "semantic control opacity ordering solid>mica>frosted>ultra ("
                        + solidPx + "," + micaPx + "," + frostedPx + "," + ultraPx + ")");
        check(ultraPx > 0 && ultraPx < 255, "ultra semantic button is translucent");
    }

    private static int alphaButtonPixel(AetherTheme base, SurfaceMode mode) {
        AetherButton b = new AetherButton(base, "语义", AetherButton.Variant.PRIMARY);
        b.setSurfaceModeOverride(mode);
        Dimension pref = b.getPreferredSize();
        BufferedImage img = render(b, pref.width, pref.height);
        int x = AetherPainter.CONTROL_CHROME + pref.width / 5;
        int y = AetherPainter.CONTROL_CHROME + 8;
        return alpha(img.getRGB(x, y));
    }

    // ------------------------------------------------------------------ rendering: badges

    private static void verifyBadges() {
        AetherTheme theme = AetherTheme.defaults();
        AetherBadge success = new AetherBadge(theme, "已完成", AetherBadge.Tone.SUCCESS);
        AetherBadge warning = new AetherBadge(theme, "即将到期", AetherBadge.Tone.WARNING);
        AetherBadge danger = new AetherBadge(theme, "需要处理", AetherBadge.Tone.DANGER);
        AetherBadge neutral = new AetherBadge(theme, "草稿", AetherBadge.Tone.NEUTRAL);

        Dimension pref = success.getPreferredSize();
        check(pref.height == AetherBadge.BADGE_HEIGHT + AetherPainter.CONTROL_CHROME * 2,
                "badge height is 24 + chrome");
        check(success.effectiveRadius(RadiusShape.MICRO) == 8, "badge default micro radius 8");

        BufferedImage successImg = render(success);
        BufferedImage warningImg = render(warning);
        BufferedImage dangerImg = render(danger);
        BufferedImage neutralImg = render(neutral);
        check(nonEmpty(successImg) && nonEmpty(warningImg) && nonEmpty(dangerImg) && nonEmpty(neutralImg),
                "badges render non-empty");

        int sx = AetherPainter.CONTROL_CHROME;
        int sy = AetherPainter.CONTROL_CHROME;
        check(nearColor(successImg.getRGB(sx + 5, sy + 6), theme.color(ColorRole.SUCCESS_SOFT), 35),
                "success badge uses successSoft fill");
        check(nearColor(warningImg.getRGB(sx + 5, sy + 6), theme.color(ColorRole.WARNING_SOFT), 35),
                "warning badge uses warningSoft fill");
        check(nearColor(dangerImg.getRGB(sx + 5, sy + 6), theme.color(ColorRole.DANGER_SOFT), 35),
                "danger badge uses dangerSoft fill");
        check(nearColor(neutralImg.getRGB(sx + 5, sy + 6), theme.color(ColorRole.SURFACE), 35),
                "neutral badge uses surface fill");

        check(countNearOpaque(successImg, theme.color(ColorRole.SUCCESS), 55) > 3,
                "success badge text uses success colour");
        check(countNearOpaque(warningImg, theme.color(ColorRole.WARNING), 55) > 3,
                "warning badge text uses warning colour");
        check(countNearOpaque(dangerImg, theme.color(ColorRole.DANGER), 55) > 3,
                "danger badge text uses danger colour");
        check(countNearOpaque(neutralImg, theme.color(ColorRole.TEXT), 55) > 3,
                "neutral badge text uses text colour");
        check(!containsOpaqueColor(successImg, theme.color(ColorRole.BORDER)), "badge draws no border");

        // Rounded micro radius vs none.
        int cornerDefault = alpha(successImg.getRGB(sx + 1, sy + 1));
        success.setRadiusModeOverride(RadiusMode.NONE);
        BufferedImage squareImg = render(success);
        int cornerNone = alpha(squareImg.getRGB(sx + 1, sy + 1));
        check(cornerNone > 200, "square badge corner filled");
        check(cornerDefault < cornerNone, "badge default radius rounds corners");

        // Dark badge.
        AetherBadge darkSuccess = new AetherBadge(theme.withThemeMode(ThemeMode.DARK), "已完成", AetherBadge.Tone.SUCCESS);
        BufferedImage darkImg = render(darkSuccess);
        check(countNearOpaque(darkImg, theme.withThemeMode(ThemeMode.DARK).color(ColorRole.SUCCESS), 55) > 3,
                "dark success badge uses dark success colour");
    }

    // ------------------------------------------------------------------ rendering: switch

    private static void verifySwitch() {
        AetherTheme theme = AetherTheme.defaults();
        AetherSwitch sw = new AetherSwitch(theme, false);
        Dimension pref = sw.getPreferredSize();
        check(pref.width == AetherSwitch.TRACK_WIDTH + AetherPainter.CONTROL_CHROME * 2,
                "switch width 44 + chrome");
        check(pref.height == AetherSwitch.TRACK_HEIGHT + AetherPainter.CONTROL_CHROME * 2,
                "switch height 24 + chrome");
        check(sw.effectiveRadius(RadiusShape.MICRO) == 8, "switch default micro radius 8");

        int offX = (pref.width - AetherSwitch.TRACK_WIDTH) / 2;
        int offY = (pref.height - AetherSwitch.TRACK_HEIGHT) / 2;
        int knobY = offY + AetherSwitch.KNOB_PADDING + AetherSwitch.KNOB_SIZE / 2;
        int knobOffX = offX + AetherSwitch.KNOB_PADDING + AetherSwitch.KNOB_SIZE / 2;
        int knobOnX = offX + AetherSwitch.TRACK_WIDTH - AetherSwitch.KNOB_PADDING
                - AetherSwitch.KNOB_SIZE + AetherSwitch.KNOB_SIZE / 2;

        sw.setKnobProgress(0.0);
        BufferedImage offImg = render(sw, pref.width, pref.height);
        check(nearColor(offImg.getRGB(knobOffX, knobY), theme.color(ColorRole.SURFACE), 18),
                "off knob uses surface colour");
        check(nearColor(offImg.getRGB(offX + AetherSwitch.TRACK_WIDTH - 6, knobY),
                Tokens.trackInk(ThemeMode.LIGHT), 25), "off track uses trackInk");

        sw.setKnobProgress(1.0);
        BufferedImage onImg = render(sw, pref.width, pref.height);
        check(nearColor(onImg.getRGB(knobOnX, knobY), theme.color(ColorRole.ON_PRIMARY), 18),
                "on knob uses onPrimary colour");
        check(nearColor(onImg.getRGB(offX + 6, knobY), theme.color(ColorRole.PRIMARY), 60),
                "on track uses palette primary (solid fallback)");

        sw.setKnobProgress(0.5);
        BufferedImage midImg = render(sw, pref.width, pref.height);
        check(diffPixels(offImg, midImg) > 20 && diffPixels(midImg, onImg) > 20,
                "mid-transition render differs from both ends");
        Color midExpected = AetherColors.mix(Tokens.trackInk(ThemeMode.LIGHT),
                theme.color(ColorRole.PRIMARY), 0.5);
        check(nearColor(midImg.getRGB(offX + 6, knobY), midExpected, 70),
                "mid track colour blends off/on inks");

        // Focus ring.
        sw.setShowFocusRing(true);
        sw.setKnobProgress(0.0);
        BufferedImage focusImg = render(sw, pref.width, pref.height);
        check(countNear(focusImg, theme.color(ColorRole.ACCENT), 45, 64) > 5,
                "switch focus ring uses accent colour");
        sw.setShowFocusRing(false);

        // Disabled.
        sw.setEnabled(false);
        BufferedImage disabledImg = render(sw, pref.width, pref.height);
        check(maxAlpha(disabledImg) > 40 && maxAlpha(disabledImg) <= 150,
                "disabled switch rendered at reduced alpha (" + maxAlpha(disabledImg) + ")");
        sw.setEnabled(true);

        // Animated transition (non-reduced motion).
        AetherSwitch animated = new AetherSwitch(theme, false);
        AtomicInteger changes = new AtomicInteger();
        animated.addChangeListener((ChangeEvent e) -> changes.incrementAndGet());
        animated.setChecked(true);
        check(animated.isChecked(), "setChecked updates semantic state immediately");
        check(changes.get() == 1, "setChecked fires change listener once");
        check(animated.isAnimating(), "setChecked starts transition animation");
        boolean done = waitUntil(() -> !animated.isAnimating() && animated.knobProgress() >= 0.999, 1500);
        check(done, "switch transition reaches checked state");
        check(changes.get() == 1, "transition does not duplicate change events");

        // Reduced motion jumps immediately.
        AetherSwitch reduced = new AetherSwitch(theme.withReducedMotion(true), false);
        AtomicInteger reducedChanges = new AtomicInteger();
        reduced.addChangeListener(e -> reducedChanges.incrementAndGet());
        reduced.setChecked(true);
        check(reduced.knobProgress() == 1.0, "reduced motion jumps to final knob position");
        check(!reduced.isAnimating(), "reduced motion does not animate");
        check(reducedChanges.get() == 1, "reduced motion still fires state change");
        reduced.setCheckedImmediate(false);
        check(reduced.knobProgress() == 0.0 && !reduced.isChecked(), "setCheckedImmediate resets state");

        // Mouse toggle path.
        AetherSwitch clickable = new AetherSwitch(theme, false);
        clickable.setSize(pref);
        clickable.dispatchEvent(new MouseEvent(clickable, MouseEvent.MOUSE_PRESSED, System.currentTimeMillis(),
                MouseEvent.BUTTON1_DOWN_MASK, 20, 20, 1, false, MouseEvent.BUTTON1));
        clickable.dispatchEvent(new MouseEvent(clickable, MouseEvent.MOUSE_RELEASED, System.currentTimeMillis(),
                0, 20, 20, 1, false, MouseEvent.BUTTON1));
        check(clickable.isChecked(), "mouse click toggles switch");

        // Translucent switch uses control-glass inks.
        AetherTheme translucent = theme.withBackdropBlurAvailable(true);
        AetherSwitch glass = new AetherSwitch(translucent, true);
        glass.setTransparencyOverride(TransparencyLevel.MICA);
        BufferedImage glassImg = render(glass, pref.width, pref.height);
        SurfaceStyle style = glass.resolveSurfaceStyle();
        check(style.translucent(), "translucent switch resolves translucent");
        check(alpha(glassImg.getRGB(offX + 6, knobY)) < 255, "translucent switch track has alpha");
    }

    // ------------------------------------------------------------------ themes, palettes, typography, density, motion

    private static void verifyThemesAndPalettes() {
        AetherTheme base = AetherTheme.defaults();
        for (ThemeMode mode : ThemeMode.values()) {
            SurfaceStyle reference = SurfaceResolver.resolve(
                    base.withPaletteName(PaletteName.DEFAULT).withThemeMode(mode), null, null);
            for (PaletteName palette : PaletteName.values()) {
                AetherTheme theme = base.withPaletteName(palette).withThemeMode(mode);
                SurfaceStyle style = SurfaceResolver.resolve(theme, null, null);
                check(style.equals(SurfaceResolver.resolve(theme, null, null)),
                        "surface style deterministic for " + palette.key() + "/" + mode.key());
                check(style.equals(reference), "palette does not change surface style for "
                        + palette.key() + "/" + mode.key());
                check(style.fillOpacity() == 1.0 && !style.translucent(),
                        "default swing theme uses opaque fallback");

                AetherButton button = new AetherButton(theme, "主操作", AetherButton.Variant.PRIMARY);
                BufferedImage img = render(button);
                check(nonEmpty(img), "primary button renders for " + palette.key() + "/" + mode.key());
                check(countNearOpaque(img, theme.color(ColorRole.PRIMARY), 60) > 15,
                        "primary paint uses palette " + palette.key() + "/" + mode.key());
                check(countNearOpaque(img, theme.color(ColorRole.ON_PRIMARY), 40) > 3,
                        "primary text uses onPrimary " + palette.key() + "/" + mode.key());
            }
        }

        // Semantic contrast pairs stay above WCAG AA text contrast for every palette/theme.
        for (PaletteName palette : PaletteName.values()) {
            for (ThemeMode mode : ThemeMode.values()) {
                Palette p = Palette.of(palette, mode);
                String key = palette.key() + "/" + mode.key();
                check(AetherColors.contrastRatio(p.color(ColorRole.TEXT), p.color(ColorRole.SURFACE)) >= 4.5,
                        "text/surface contrast " + key);
                check(AetherColors.contrastRatio(p.color(ColorRole.ON_PRIMARY), p.color(ColorRole.PRIMARY)) >= 4.5,
                        "onPrimary/primary contrast " + key);
                check(AetherColors.contrastRatio(p.color(ColorRole.ON_DANGER), p.color(ColorRole.DANGER)) >= 4.5,
                        "onDanger/danger contrast " + key);
                check(AetherColors.contrastRatio(p.color(ColorRole.SUCCESS), p.color(ColorRole.SUCCESS_SOFT)) >= 4.5,
                        "success/soft contrast " + key);
                check(AetherColors.contrastRatio(p.color(ColorRole.WARNING), p.color(ColorRole.WARNING_SOFT)) >= 4.5,
                        "warning/soft contrast " + key);
                check(AetherColors.contrastRatio(p.color(ColorRole.DANGER), p.color(ColorRole.DANGER_SOFT)) >= 4.5,
                        "danger/soft contrast " + key);
            }
        }

        // Accessibility fallback overrides local surface choices.
        AetherTheme reduced = base.withBackdropBlurAvailable(true).withReducedTransparency(true);
        SurfaceStyle reducedStyle = SurfaceResolver.resolve(reduced, SurfaceMode.ULTRA, TransparencyLevel.ULTRA);
        check(!reducedStyle.translucent() && reducedStyle.fillOpacity() == 1.0 && reducedStyle.blurRadius() == 0,
                "reduced transparency overrides local ultra surface");
        SurfaceStyle solidMode = SurfaceResolver.resolve(base.withBackdropBlurAvailable(true),
                SurfaceMode.SOLID, TransparencyLevel.MICA);
        check(solidMode.fillOpacity() == 1.0 && solidMode.actionOpacity() == 1.0
                && solidMode.statusOpacity() == 1.0 && solidMode.blurRadius() == 0,
                "solid surface is opaque with no blur");
        SurfaceStyle mica = SurfaceResolver.resolve(base.withBackdropBlurAvailable(true),
                SurfaceMode.MICA, TransparencyLevel.MICA);
        check(mica.fillOpacity() == 0.84 && mica.actionOpacity() == 0.92 && mica.blurRadius() == 10,
                "mica surface resolves tokens values");
        SurfaceStyle frosted = SurfaceResolver.resolve(base.withBackdropBlurAvailable(true),
                SurfaceMode.FROSTED, TransparencyLevel.FROSTED);
        check(frosted.fillOpacity() == 0.40 && frosted.actionOpacity() == 0.86 && frosted.blurRadius() == 20,
                "frosted surface resolves tokens values");
        SurfaceStyle ultra = SurfaceResolver.resolve(base.withBackdropBlurAvailable(true),
                SurfaceMode.ULTRA, TransparencyLevel.FROSTED);
        check(ultra.fillOpacity() == 0.18 && ultra.actionOpacity() == 0.82 && ultra.blurRadius() == 28,
                "ultra surface resolves tokens values");
        SurfaceStyle ultraMica = SurfaceResolver.resolve(base.withBackdropBlurAvailable(true),
                SurfaceMode.ULTRA, TransparencyLevel.MICA);
        check(ultraMica.actionOpacity() == 0.84,
                "control opacity keeps the stronger of surface minimum and transparency level action opacity");

        // Theme application helper updates child components.
        GlassCard parent = new GlassCard(base);
        AetherButton child = new AetherButton(base, "子按钮", AetherButton.Variant.PRIMARY);
        parent.add(child);
        AetherTheme dark = base.withThemeMode(ThemeMode.DARK);
        Aether.applyTheme(parent, dark);
        check(parent.theme().equals(dark) && child.theme().equals(dark),
                "Aether.applyTheme updates nested components");
        check(Aether.LIBRARY_VERSION.equals("0.1.0")
                && Aether.DESIGN_LANGUAGE_VERSION.equals(Tokens.VERSION), "Aether version metadata");
    }

    private static void verifyTypographyDensityMotion() {
        check(Typography.Role.CONTROL.size() == 14 && Typography.Role.CONTROL.lineHeight() == 20
                && Typography.Role.CONTROL.weight() == 500, "control typography role");
        check(Typography.Role.BODY.size() == 16 && Typography.Role.BODY.lineHeight() == 26
                && Typography.Role.BODY.weight() == 400, "body typography role");
        check(Typography.Role.PAGE_TITLE.size() == 28 && Typography.Role.PAGE_TITLE.lineHeight() == 38
                && Typography.Role.PAGE_TITLE.weight() == 650, "pageTitle typography role");
        check(Typography.Role.CONTROL.font().getSize() == 14, "control font size 14");
        check(Typography.Role.SECTION_TITLE.font().getStyle() == java.awt.Font.BOLD,
                "weight >= 600 maps to bold");
        check(Typography.Role.BODY.font().getStyle() == java.awt.Font.PLAIN,
                "weight 400 maps to plain");

        for (Density density : Density.values()) {
            AetherTheme theme = AetherTheme.defaults().withDensity(density);
            AetherButton button = new AetherButton(theme, "密度", AetherButton.Variant.SECONDARY);
            check(button.getPreferredSize().height
                            == density.controlHeight() + AetherPainter.CONTROL_CHROME * 2,
                    "button height for density " + density.key());
            GlassCard card = new GlassCard(theme);
            check(card.getInsets().top == density.cardPadding() + AetherPainter.CARD_CHROME,
                    "card padding for density " + density.key());
        }

        check(Math.abs(Easing.ease(0.0)) < 1e-6 && Math.abs(Easing.ease(1.0) - 1.0) < 1e-6,
                "ease endpoints");
        check(Easing.ease(0.5) > 0 && Easing.ease(0.5) < 1, "ease midpoint within range");
        check(Double.isFinite(Easing.releaseEase(0.5)), "release ease finite");
        check(Motion.FAST_MS == 140 && Motion.SLOW_MS == 220 && Motion.REDUCED_MS == 0
                && Motion.PRESS_DURATION_MS == 80 && Math.abs(Motion.PRESS_SCALE - 0.98) < 1e-9,
                "motion constants");
    }

    // ------------------------------------------------------------------ rendering: text field

    private static void verifyTextField() {
        AetherTheme theme = AetherTheme.defaults();
        AetherTextField field = new AetherTextField(theme, "输入专注目标");
        Dimension pref = field.getPreferredSize();
        check(pref.height == theme.density().controlHeight() + AetherPainter.CONTROL_CHROME * 2,
                "text field height follows density");
        check(field.textField().isFocusable(), "text field inner editor is focusable");
        check(field.textField().getAccessibleContext().getAccessibleName().equals("输入专注目标"),
                "text field accessible name follows placeholder");
        check(field.effectiveRadius(RadiusShape.CONTROL) == 12, "text field default control radius 12");

        BufferedImage placeholderImg = render(field);
        check(nonEmpty(placeholderImg), "text field renders non-empty");
        check(countNear(placeholderImg, theme.color(ColorRole.MUTED), 40, 120) > 3,
                "empty text field draws muted placeholder");
        check(!containsOpaqueColor(placeholderImg, theme.color(ColorRole.BORDER)),
                "text field draws no border");

        // Focus ring.
        field.setShowFocusRing(true);
        BufferedImage focusImg = render(field);
        check(field.isFocusRingVisible(), "showFocusRing marks field focused");
        check(countNear(focusImg, theme.color(ColorRole.ACCENT), 45, 64) > 10,
                "text field focus ring uses accent outline");
        field.setShowFocusRing(false);

        // Text and action event.
        field.setText("25 分钟");
        AtomicInteger actions = new AtomicInteger();
        field.addActionListener(e -> actions.incrementAndGet());
        field.textField().postActionEvent();
        check(actions.get() == 1, "text field forwards editor action events");
        check(field.text().equals("25 分钟"), "text field exposes text");
        BufferedImage textImg = render(field);
        check(countNear(textImg, theme.color(ColorRole.TEXT), 55, 120) > 3,
                "text field renders entered text in text colour");
        check(diffPixels(placeholderImg, textImg) > 20, "text replaces placeholder");

        // Invalid state uses dangerSoft fill and danger focus outline.
        AetherTextField invalid = new AetherTextField(theme, "出错");
        invalid.setInvalid(true);
        invalid.setShowFocusRing(true);
        BufferedImage invalidImg = render(invalid);
        ShapeSample invalidPoint = new ShapeSample(invalid.getPreferredSize());
        check(nearColor(invalidImg.getRGB(invalidPoint.rightInsideX, invalidPoint.centerY),
                theme.color(ColorRole.DANGER_SOFT), 45), "invalid field uses dangerSoft fill");
        check(countNear(invalidImg, theme.color(ColorRole.DANGER), 45, 64) > 8,
                "invalid field focus ring uses danger colour");

        // Hover emphasis transition runs with fast ease and returns to rest.
        AetherTextField hovering = new AetherTextField(theme, "悬停");
        check(close(hovering.emphasisProgress(), 0.0), "field starts at zero emphasis");
        hovering.dispatchEvent(new MouseEvent(hovering, MouseEvent.MOUSE_ENTERED,
                System.currentTimeMillis(), 0, 10, 10, 0, false));
        check(hovering.isAnimating(), "field hover starts emphasis transition");
        boolean hoverDone = waitUntil(() -> !hovering.isAnimating()
                && Math.abs(hovering.emphasisProgress() - 0.5) < 1e-3, 1500);
        check(hoverDone, "field hover emphasis reaches 0.5");
        BufferedImage hoverImg = render(hovering);
        check(diffPixels(placeholderImg, hoverImg) > 20, "field hover changes render");
        hovering.dispatchEvent(new MouseEvent(hovering, MouseEvent.MOUSE_EXITED,
                System.currentTimeMillis(), 0, 10, 10, 0, false));
        boolean restDone = waitUntil(() -> !hovering.isAnimating()
                && hovering.emphasisProgress() <= 1e-3, 1500);
        check(restDone, "field emphasis returns to rest after exit");
        hovering.setEmphasisProgress(0.75);
        check(close(hovering.emphasisProgress(), 0.75), "field emphasis can be set deterministically");

        // Editable toggle and disabled rendering.
        field.setEditable(false);
        check(!field.isEditable(), "setEditable toggles editing");
        field.setEditable(true);
        AetherTextField disabled = new AetherTextField(theme, "禁用");
        disabled.setEnabled(false);
        check(!disabled.textField().isEnabled(), "disabled field disables editor");
        BufferedImage disabledImg = render(disabled);
        check(maxAlpha(disabledImg) > 50 && maxAlpha(disabledImg) <= 150,
                "disabled field rendered at reduced alpha (" + maxAlpha(disabledImg) + ")");

        // Radius override and density.
        AetherTextField square = new AetherTextField(theme, "圆角");
        square.setRadiusModeOverride(RadiusMode.NONE);
        check(square.effectiveRadius(RadiusShape.CONTROL) == 0, "field radius none override");
        BufferedImage roundedImg = render(field, pref.width, pref.height);
        BufferedImage squareImg = render(square, pref.width, pref.height);
        int bx = AetherPainter.CONTROL_CHROME;
        int by = AetherPainter.CONTROL_CHROME;
        check(alpha(squareImg.getRGB(bx + 2, by + 2)) > alpha(roundedImg.getRGB(bx + 2, by + 2)),
                "field radius none fills more of the corner than default");
        for (Density density : Density.values()) {
            AetherTextField themed = new AetherTextField(theme.withDensity(density), "密度");
            check(themed.getPreferredSize().height
                            == density.controlHeight() + AetherPainter.CONTROL_CHROME * 2,
                    "field height for density " + density.key());
        }

        // Translucent surface approximation resolves alpha below opaque.
        AetherTextField glass = new AetherTextField(theme.withBackdropBlurAvailable(true), "玻璃");
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        BufferedImage glassImg = render(glass);
        check(glass.resolveSurfaceStyle().translucent(), "field resolves translucent surface");
        check(alpha(glassImg.getRGB(invalidPoint.rightInsideX, invalidPoint.centerY)) < 255,
                "translucent field surface has alpha");
    }

    private static final class ShapeSample {
        final int rightInsideX;
        final int centerY;

        ShapeSample(Dimension pref) {
            this.rightInsideX = Math.max(AetherPainter.CONTROL_CHROME + 4,
                    pref.width - AetherPainter.CONTROL_CHROME - 8);
            this.centerY = pref.height / 2;
        }
    }

    // ------------------------------------------------------------------ rendering: checkbox & radio

    private static void verifyCheckboxAndRadio() {
        AetherTheme theme = AetherTheme.defaults();
        int boxCenterX = AetherPainter.CONTROL_CHROME + AetherCheckbox.BOX_SIZE / 2;

        AetherCheckbox checkbox = new AetherCheckbox(theme, "记住选择", false);
        Dimension cbPref = checkbox.getPreferredSize();
        check(cbPref.height == Math.max(AetherCheckbox.BOX_SIZE, Typography.Role.CONTROL.lineHeight())
                        + AetherPainter.CONTROL_CHROME * 2,
                "checkbox height follows box/line height + chrome");
        check(checkbox.isFocusable(), "checkbox is focusable");
        check(checkbox.getAccessibleContext().getAccessibleName().equals("记住选择"),
                "checkbox accessible name");
        check(checkbox.effectiveRadius(RadiusShape.MICRO) == 8, "checkbox default micro radius 8");

        BufferedImage uncheckedImg = render(checkbox);
        check(nonEmpty(uncheckedImg), "checkbox renders non-empty");
        check(nearColor(uncheckedImg.getRGB(boxCenterX, cbPref.height / 2),
                Tokens.trackInk(ThemeMode.LIGHT), 45), "unchecked checkbox uses track ink");
        check(!containsOpaqueColor(uncheckedImg, theme.color(ColorRole.BORDER)),
                "checkbox draws no border");

        AtomicInteger cbChanges = new AtomicInteger();
        checkbox.addChangeListener(e -> cbChanges.incrementAndGet());
        checkbox.setChecked(true);
        check(checkbox.isChecked(), "setChecked updates checkbox state immediately");
        check(cbChanges.get() == 1, "checkbox fires change listener once");
        check(checkbox.isAnimating(), "checkbox check transition animates");
        boolean cbDone = waitUntil(() -> !checkbox.isAnimating() && checkbox.checkProgress() >= 0.999, 1500);
        check(cbDone, "checkbox check transition reaches checked state");
        BufferedImage checkedImg = render(checkbox);
        check(diffPixels(uncheckedImg, checkedImg) > 40, "checked checkbox differs from unchecked");
        check(countNearOpaque(checkedImg, theme.color(ColorRole.PRIMARY), 60) > 10,
                "checked checkbox uses palette primary");
        check(countNearOpaque(checkedImg, theme.color(ColorRole.ON_PRIMARY), 40) > 2,
                "checked checkbox draws onPrimary check mark");
        check(cbChanges.get() == 1, "checkbox transition does not duplicate change events");

        checkbox.setCheckProgress(0.5);
        BufferedImage midImg = render(checkbox);
        check(diffPixels(midImg, checkedImg) > 10 && diffPixels(midImg, uncheckedImg) > 10,
                "mid checkbox progress differs from both ends");

        // Indeterminate dash.
        AetherCheckbox indet = new AetherCheckbox(theme, "部分选中", true);
        indet.setIndeterminate(true);
        check(indet.isIndeterminate() && !indet.isChecked(), "indeterminate clears checked state");
        BufferedImage indetImg = render(indet);
        check(countNearOpaque(indetImg, theme.color(ColorRole.ON_PRIMARY), 40) > 3,
                "indeterminate checkbox draws onPrimary dash");

        // Focus ring.
        checkbox.setShowFocusRing(true);
        BufferedImage focusImg = render(checkbox);
        check(countNear(focusImg, theme.color(ColorRole.ACCENT), 45, 64) > 5,
                "checkbox focus ring uses accent colour");
        checkbox.setShowFocusRing(false);

        // Reduced motion jumps immediately.
        AetherCheckbox reduced = new AetherCheckbox(theme.withReducedMotion(true), "减少动效", false);
        AtomicInteger reducedChanges = new AtomicInteger();
        reduced.addChangeListener(e -> reducedChanges.incrementAndGet());
        reduced.setChecked(true);
        check(reduced.checkProgress() == 1.0 && !reduced.isAnimating(),
                "reduced motion jumps checkbox progress");
        check(reducedChanges.get() == 1, "reduced motion still fires checkbox change");

        // Mouse click and keyboard toggle.
        AetherCheckbox clickable = new AetherCheckbox(theme, "点击", false);
        clickable.setSize(cbPref);
        clickable.dispatchEvent(new MouseEvent(clickable, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, 20, 20, 1,
                false, MouseEvent.BUTTON1));
        clickable.dispatchEvent(new MouseEvent(clickable, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, 20, 20, 1, false, MouseEvent.BUTTON1));
        check(clickable.isChecked(), "mouse click toggles checkbox");
        AetherCheckbox keyboard = new AetherCheckbox(theme.withReducedMotion(true), "键盘", false);
        keyboard.getActionMap().get("aether-toggle").actionPerformed(null);
        check(keyboard.isChecked(), "keyboard action toggles checkbox");

        // Radius none squares the box and disabled state lowers alpha.
        AetherCheckbox square = new AetherCheckbox(theme, "圆角", true);
        square.setRadiusModeOverride(RadiusMode.NONE);
        check(square.effectiveRadius(RadiusShape.MICRO) == 0, "checkbox radius none override");
        square.setCheckProgress(1.0);
        BufferedImage squareImg = render(square, cbPref.width, cbPref.height);
        BufferedImage roundImg = render(checkbox, cbPref.width, cbPref.height);
        int cornerY = AetherPainter.CONTROL_CHROME + 1;
        check(alpha(squareImg.getRGB(AetherPainter.CONTROL_CHROME + 1, cornerY))
                        > alpha(roundImg.getRGB(AetherPainter.CONTROL_CHROME + 1, cornerY)),
                "checkbox radius none fills the corner");
        AetherCheckbox disabled = new AetherCheckbox(theme, "禁用", true);
        disabled.setEnabled(false);
        BufferedImage disabledImg = render(disabled);
        check(maxAlpha(disabledImg) > 40 && maxAlpha(disabledImg) <= 150,
                "disabled checkbox rendered at reduced alpha (" + maxAlpha(disabledImg) + ")");
        boolean before = disabled.isChecked();
        disabled.dispatchEvent(new MouseEvent(disabled, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, 20, 20, 1,
                false, MouseEvent.BUTTON1));
        disabled.dispatchEvent(new MouseEvent(disabled, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, 20, 20, 1, false, MouseEvent.BUTTON1));
        check(disabled.isChecked() == before, "disabled checkbox ignores clicks");

        // Translucent checkbox box has alpha.
        AetherCheckbox glass = new AetherCheckbox(theme.withBackdropBlurAvailable(true), "玻璃", true);
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        BufferedImage glassImg = render(glass);
        check(glass.resolveSurfaceStyle().translucent(), "checkbox resolves translucent surface");
        check(alpha(glassImg.getRGB(boxCenterX, cbPref.height / 2)) < 255,
                "translucent checkbox box has alpha");

        // Radio group exclusivity and rendering.
        AetherRadio radioA = new AetherRadio(theme, "5 分钟", true);
        AetherRadio radioB = new AetherRadio(theme, "10 分钟", false);
        AetherRadio radioC = new AetherRadio(theme, "15 分钟", false);
        AetherRadioGroup group = new AetherRadioGroup();
        group.add(radioA);
        group.add(radioB);
        group.add(radioC);
        check(radioA.isSelected() && group.selectedRadio() == radioA, "radio group keeps initial selection");
        check(radioB.effectiveRadius(RadiusShape.MICRO) == 8, "radio default micro radius 8");

        Dimension radioPref = radioA.getPreferredSize();
        check(radioPref.height == Math.max(AetherRadio.BOX_SIZE, Typography.Role.CONTROL.lineHeight())
                        + AetherPainter.CONTROL_CHROME * 2,
                "radio height follows box/line height + chrome");
        AetherRadio radioAImmediate = new AetherRadio(theme, "A", true);
        AetherRadio radioBImmediate = new AetherRadio(theme, "B", false);
        AetherRadioGroup immediateGroup = new AetherRadioGroup();
        immediateGroup.add(radioAImmediate);
        immediateGroup.add(radioBImmediate);
        radioAImmediate.setSelectionProgress(1.0);
        radioBImmediate.setSelectionProgress(0.0);
        BufferedImage radioSelectedImg = render(radioAImmediate, radioPref.width, radioPref.height);
        BufferedImage radioUncheckedImg = render(radioBImmediate, radioPref.width, radioPref.height);
        check(countNearOpaque(radioSelectedImg, theme.color(ColorRole.PRIMARY), 60) > 10,
                "selected radio uses palette primary");
        check(countNearOpaque(radioSelectedImg, theme.color(ColorRole.ON_PRIMARY), 40) > 3,
                "selected radio draws onPrimary dot");
        check(nearColor(radioUncheckedImg.getRGB(boxCenterX, radioPref.height / 2),
                Tokens.trackInk(ThemeMode.LIGHT), 45), "unselected radio uses track ink");
        check(diffPixels(radioSelectedImg, radioUncheckedImg) > 40, "selected radio differs from unselected");

        AtomicInteger radioChanges = new AtomicInteger();
        radioB.addChangeListener(e -> radioChanges.incrementAndGet());
        radioB.select();
        check(radioB.isSelected() && !radioA.isSelected() && !radioC.isSelected(),
                "selecting a radio clears group peers");
        check(group.selectedRadio() == radioB, "radio group reports new selection");
        check(radioChanges.get() == 1, "radio fires change listener once");
        boolean radioDone = waitUntil(() -> !radioB.isAnimating() && radioB.selectionProgress() >= 0.999, 1500);
        check(radioDone, "radio selection transition completes");
        radioC.setSelectedImmediate(true);
        check(radioC.isSelected() && !radioB.isSelected(), "setSelectedImmediate also enforces group");
        AtomicInteger radioReducedChanges = new AtomicInteger();
        AetherRadio radioReduced = new AetherRadio(theme.withReducedMotion(true), "R", false);
        radioReduced.addChangeListener(e -> radioReducedChanges.incrementAndGet());
        radioReduced.select();
        check(radioReduced.selectionProgress() == 1.0 && !radioReduced.isAnimating(),
                "reduced motion jumps radio selection");
        check(radioReducedChanges.get() == 1, "reduced motion fires radio change");

        AetherRadio radioFocus = new AetherRadio(theme, "焦点", false);
        radioFocus.setShowFocusRing(true);
        BufferedImage radioFocusImg = render(radioFocus);
        check(countNear(radioFocusImg, theme.color(ColorRole.ACCENT), 45, 64) > 5,
                "radio focus ring uses accent colour");

        // Radio default is circular; radius none squares corners.
        AetherRadio radioCircle = new AetherRadio(theme, "圆", false);
        AetherRadio radioSquare = new AetherRadio(theme, "方", false);
        radioSquare.setRadiusModeOverride(RadiusMode.NONE);
        BufferedImage circleImg = render(radioCircle, radioPref.width, radioPref.height);
        BufferedImage radioSquareImg = render(radioSquare, radioPref.width, radioPref.height);
        int radioCornerY = AetherPainter.CONTROL_CHROME + 1;
        check(alpha(radioSquareImg.getRGB(AetherPainter.CONTROL_CHROME + 1, radioCornerY))
                        > alpha(circleImg.getRGB(AetherPainter.CONTROL_CHROME + 1, radioCornerY)),
                "radio radius none squares corners while default is circular");
        AetherRadio radioDisabled = new AetherRadio(theme, "禁用", true);
        radioDisabled.setEnabled(false);
        BufferedImage radioDisabledImg = render(radioDisabled);
        check(maxAlpha(radioDisabledImg) > 40 && maxAlpha(radioDisabledImg) <= 150,
                "disabled radio rendered at reduced alpha (" + maxAlpha(radioDisabledImg) + ")");
    }

    // ------------------------------------------------------------------ rendering: slider & progress

    private static void verifySliderAndProgress() {
        AetherTheme theme = AetherTheme.defaults();
        AetherSlider slider = new AetherSlider(theme, 0, 100, 70);
        Dimension pref = slider.getPreferredSize();
        check(pref.height == theme.density().controlHeight() + AetherPainter.CONTROL_CHROME * 2,
                "slider height follows density");
        check(slider.isFocusable(), "slider is focusable");
        check(slider.getAccessibleContext().getAccessibleDescription().equals("70"),
                "slider accessible description exposes value");
        check(slider.effectiveRadius(RadiusShape.MICRO) == 8, "slider default micro radius 8");

        int inset = AetherPainter.CONTROL_CHROME + AetherSlider.THUMB_WIDTH / 2;
        int trackStart = inset;
        int trackWidth = pref.width - inset * 2;
        int centerY = pref.height / 2;
        BufferedImage sliderImg = render(slider, pref.width, pref.height);
        check(nonEmpty(sliderImg), "slider renders non-empty");
        check(nearColor(sliderImg.getRGB(trackStart + 10, centerY),
                theme.color(ColorRole.PRIMARY), 60), "slider played track uses primary");
        check(nearColor(sliderImg.getRGB(trackStart + trackWidth - 10, centerY),
                Tokens.trackInk(ThemeMode.LIGHT), 40), "slider unplayed track uses track ink");
        check(!containsOpaqueColor(sliderImg, theme.color(ColorRole.BORDER)),
                "slider draws no border");

        AtomicInteger sliderChanges = new AtomicInteger();
        slider.addChangeListener(e -> sliderChanges.incrementAndGet());
        slider.setValue(100);
        check(close(slider.value(), 100.0), "setValue updates semantic slider value immediately");
        check(sliderChanges.get() == 1, "slider fires change listener once");
        check(slider.isAnimating(), "slider value transition animates");
        boolean sliderDone = waitUntil(() -> !slider.isAnimating()
                && Math.abs(slider.displayedFraction() - 1.0) < 1e-3, 1500);
        check(sliderDone, "slider value transition reaches target");
        BufferedImage sliderEndImg = render(slider, pref.width, pref.height);
        check(diffPixels(sliderImg, sliderEndImg) > 40, "slider value change alters render");

        // Deterministic immediate values, snapping and clamping.
        AetherSlider early = new AetherSlider(theme, 0, 100, 70);
        sliderSetFraction(early, 0.5);
        BufferedImage midSliderImg = render(early, pref.width, pref.height);
        check(diffPixels(midSliderImg, sliderImg) > 20 && diffPixels(midSliderImg, sliderEndImg) > 20,
                "mid slider fraction differs from both ends");
        early.setStep(5);
        early.setValueImmediate(23);
        check(close(early.value(), 25.0), "slider snaps values to step");
        early.setValueImmediate(250);
        check(close(early.value(), 100.0), "slider clamps above maximum");
        early.setValueImmediate(-15);
        check(close(early.value(), 0.0), "slider clamps below minimum");

        // Keyboard actions.
        AetherTheme reducedTheme = theme.withReducedMotion(true);
        AetherSlider keyboard = new AetherSlider(reducedTheme, 0, 100, 50);
        keyboard.getActionMap().get("aether-inc").actionPerformed(null);
        check(close(keyboard.value(), 51.0), "keyboard right increments slider");
        keyboard.getActionMap().get("aether-dec").actionPerformed(null);
        check(close(keyboard.value(), 50.0), "keyboard left decrements slider");
        keyboard.getActionMap().get("aether-max").actionPerformed(null);
        check(close(keyboard.value(), 100.0), "keyboard End jumps slider to maximum");
        keyboard.getActionMap().get("aether-min").actionPerformed(null);
        check(close(keyboard.value(), 0.0), "keyboard Home jumps slider to minimum");
        check(!keyboard.isAnimating() && keyboard.displayedFraction() == 0.0,
                "reduced motion slider jumps without animation");

        // Mouse press, drag and release (thumb scale + value update).
        AetherSlider mouseSlider = new AetherSlider(theme, 0, 100, 0);
        mouseSlider.setSize(pref.width, pref.height);
        int quarterX = trackStart + (int) Math.round(trackWidth * 0.25);
        mouseSlider.dispatchEvent(new MouseEvent(mouseSlider, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, quarterX, centerY,
                1, false, MouseEvent.BUTTON1));
        check(Math.abs(mouseSlider.value() - 25.0) <= 1.0, "mouse press updates slider value");
        check(close(mouseSlider.thumbScale(), AetherSlider.PRESS_THUMB_SCALE),
                "slider thumb presses to scale 1.1");
        int threeQuarterX = trackStart + (int) Math.round(trackWidth * 0.75);
        mouseSlider.dispatchEvent(new MouseEvent(mouseSlider, MouseEvent.MOUSE_DRAGGED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, threeQuarterX, centerY,
                0, false, MouseEvent.BUTTON1));
        check(Math.abs(mouseSlider.value() - 75.0) <= 1.0, "mouse drag updates slider value");
        mouseSlider.dispatchEvent(new MouseEvent(mouseSlider, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, threeQuarterX, centerY, 1, false, MouseEvent.BUTTON1));
        boolean scaleSettled = waitUntil(() -> mouseSlider.thumbScale() <= 1.0001, 1500);
        check(scaleSettled, "slider thumb scale eases back after release");

        // Focus ring, disabled state and translucent surface.
        AetherSlider focusSlider = new AetherSlider(theme, 0, 100, 50);
        focusSlider.setShowFocusRing(true);
        BufferedImage focusImg = render(focusSlider, pref.width, pref.height);
        check(countNear(focusImg, theme.color(ColorRole.ACCENT), 45, 64) > 10,
                "slider focus ring uses accent colour");
        AetherSlider disabledSlider = new AetherSlider(theme, 0, 100, 50);
        disabledSlider.setEnabled(false);
        BufferedImage disabledSliderImg = render(disabledSlider, pref.width, pref.height);
        check(maxAlpha(disabledSliderImg) > 40 && maxAlpha(disabledSliderImg) <= 160,
                "disabled slider rendered at reduced alpha (" + maxAlpha(disabledSliderImg) + ")");
        disabledSlider.getActionMap().get("aether-inc").actionPerformed(null);
        check(close(disabledSlider.value(), 50.0), "disabled slider ignores keyboard actions");
        AetherSlider glassSlider = new AetherSlider(theme.withBackdropBlurAvailable(true), 0, 100, 50);
        glassSlider.setSurfaceModeOverride(SurfaceMode.MICA);
        BufferedImage glassSliderImg = render(glassSlider, pref.width, pref.height);
        check(glassSlider.resolveSurfaceStyle().translucent(), "slider resolves translucent surface");
        check(alpha(glassSliderImg.getRGB(trackStart + 10, centerY)) < 255,
                "translucent slider track has alpha");

        // Density applies to slider height.
        for (Density density : Density.values()) {
            AetherSlider themed = new AetherSlider(theme.withDensity(density));
            check(themed.getPreferredSize().height
                            == density.controlHeight() + AetherPainter.CONTROL_CHROME * 2,
                    "slider height for density " + density.key());
        }

        // Progress bar.
        AetherProgress progress = new AetherProgress(theme, 0.4);
        Dimension progressPref = progress.getPreferredSize();
        check(progressPref.height == AetherProgress.BAR_HEIGHT + AetherPainter.CONTROL_CHROME * 2,
                "progress height is 8 + chrome");
        int barCenterY = progressPref.height / 2;
        int barLeft = AetherPainter.CONTROL_CHROME;
        int barWidth = progressPref.width - AetherPainter.CONTROL_CHROME * 2;
        BufferedImage progressImg = render(progress, progressPref.width, progressPref.height);
        check(nonEmpty(progressImg), "progress renders non-empty");
        check(nearColor(progressImg.getRGB(barLeft + 20, barCenterY),
                theme.color(ColorRole.PRIMARY), 60), "progress fill uses primary");
        check(nearColor(progressImg.getRGB(barLeft + barWidth - 20, barCenterY),
                Tokens.trackInk(ThemeMode.LIGHT), 40), "progress track uses track ink");
        check(!containsOpaqueColor(progressImg, theme.color(ColorRole.BORDER)),
                "progress draws no border");

        AtomicInteger progressChanges = new AtomicInteger();
        progress.addChangeListener(e -> progressChanges.incrementAndGet());
        progress.setValue(0.8);
        check(close(progress.value(), 0.8), "progress updates semantic value immediately");
        check(progressChanges.get() == 1, "progress fires change listener once");
        check(progress.isAnimating(), "progress value transition animates");
        boolean progressDone = waitUntil(() -> !progress.isAnimating()
                && Math.abs(progress.displayedValue() - 0.8) < 1e-3, 1500);
        check(progressDone, "progress transition reaches target");
        BufferedImage progressEndImg = render(progress, progressPref.width, progressPref.height);
        check(diffPixels(progressImg, progressEndImg) > 40, "progress value change alters render");
        check(progress.getAccessibleContext().getAccessibleDescription().equals("80%"),
                "progress accessible description reports percentage");

        AetherProgress progressReduced = new AetherProgress(reducedTheme, 0.2);
        progressReduced.setValue(1.0);
        check(progressReduced.displayedValue() == 1.0 && !progressReduced.isAnimating(),
                "reduced motion jumps progress without animation");
        progressReduced.setValueImmediate(2.0);
        check(close(progressReduced.value(), 1.0), "progress clamps above 1");
        progressReduced.setValueImmediate(-1.0);
        check(close(progressReduced.value(), 0.0), "progress clamps below 0");
        AetherProgress disabledProgress = new AetherProgress(theme, 0.5);
        disabledProgress.setEnabled(false);
        BufferedImage disabledProgressImg = render(disabledProgress, progressPref.width,
                progressPref.height);
        check(maxAlpha(disabledProgressImg) > 40 && maxAlpha(disabledProgressImg) <= 160,
                "disabled progress rendered at reduced alpha (" + maxAlpha(disabledProgressImg) + ")");
        AetherProgress glassProgress = new AetherProgress(theme.withBackdropBlurAvailable(true), 0.5);
        glassProgress.setSurfaceModeOverride(SurfaceMode.MICA);
        BufferedImage glassProgressImg = render(glassProgress, progressPref.width, progressPref.height);
        check(glassProgress.resolveSurfaceStyle().translucent(), "progress resolves translucent surface");
        check(alpha(glassProgressImg.getRGB(barLeft + 20, barCenterY)) < 255,
                "translucent progress fill has alpha");
    }

    private static double sliderSetFraction(AetherSlider slider, double fraction) {
        slider.setValueImmediate(slider.min() + (slider.max() - slider.min()) * fraction);
        return slider.displayedFraction();
    }

    // ------------------------------------------------------------------ rendering: alerts

    private static void verifyAlerts() {
        AetherTheme theme = AetherTheme.defaults();
        AetherAlert info = new AetherAlert(theme, "已同步到本地。", AetherAlert.Tone.INFO);
        AetherAlert success = new AetherAlert(theme, "会话已完成。", AetherAlert.Tone.SUCCESS);
        AetherAlert warning = new AetherAlert(theme, "还有 5 分钟到期。", AetherAlert.Tone.WARNING);
        AetherAlert danger = new AetherAlert(theme, "同步失败，请重试。", AetherAlert.Tone.DANGER);

        Dimension infoPref = info.getPreferredSize();
        check(infoPref.height >= Tokens.SPACING[6] + AetherPainter.CONTROL_CHROME * 2,
                "alert keeps minimum 48px surface height");
        check(info.effectiveRadius(RadiusShape.CONTROL) == 12, "alert default control radius 12");
        check(info.getAccessibleContext().getAccessibleName().equals("已同步到本地。"),
                "alert accessible name is message");

        BufferedImage infoImg = render(info);
        BufferedImage successImg = render(success);
        BufferedImage warningImg = render(warning);
        BufferedImage dangerImg = render(danger);
        check(nonEmpty(infoImg) && nonEmpty(successImg) && nonEmpty(warningImg) && nonEmpty(dangerImg),
                "all alert tones render non-empty");
        ShapeSample infoPoint = new ShapeSample(infoPref);
        check(nearColor(infoImg.getRGB(infoPoint.rightInsideX, infoPoint.centerY),
                theme.color(ColorRole.SURFACE), 40), "info alert uses surface fill");
        check(nearColor(successImg.getRGB(new ShapeSample(success.getPreferredSize()).rightInsideX,
                        success.getPreferredSize().height / 2),
                theme.color(ColorRole.SUCCESS_SOFT), 45), "success alert uses successSoft fill");
        check(nearColor(warningImg.getRGB(new ShapeSample(warning.getPreferredSize()).rightInsideX,
                        warning.getPreferredSize().height / 2),
                theme.color(ColorRole.WARNING_SOFT), 45), "warning alert uses warningSoft fill");
        check(nearColor(dangerImg.getRGB(new ShapeSample(danger.getPreferredSize()).rightInsideX,
                        danger.getPreferredSize().height / 2),
                theme.color(ColorRole.DANGER_SOFT), 45), "danger alert uses dangerSoft fill");

        check(countNearOpaque(successImg, theme.color(ColorRole.SUCCESS), 55) > 3,
                "success alert text uses success colour");
        check(countNearOpaque(warningImg, theme.color(ColorRole.WARNING), 55) > 3,
                "warning alert text uses warning colour");
        check(countNearOpaque(dangerImg, theme.color(ColorRole.DANGER), 55) > 3,
                "danger alert text uses danger colour");
        check(countNearOpaque(infoImg, theme.color(ColorRole.TEXT), 55) > 3,
                "info alert text uses text colour");
        check(!containsOpaqueColor(successImg, theme.color(ColorRole.BORDER)),
                "alert draws no border");
        check(diffPixels(infoImg, successImg) > 100, "alert tones render differently");

        // Title and multi-line message grow the banner.
        AetherAlert titled = new AetherAlert(theme, "第一行\n第二行", AetherAlert.Tone.INFO);
        int baseHeight = titled.getPreferredSize().height;
        titled.setTitle("同步提示");
        check(titled.getPreferredSize().height > baseHeight, "alert title increases preferred height");
        BufferedImage titledImg = render(titled);
        check(nonEmpty(titledImg), "titled multi-line alert renders");
        check(countNearOpaque(titledImg, theme.color(ColorRole.TEXT), 55) > 6,
                "titled alert renders title and lines");

        // Tone changes repaint and dark theme remains non-empty.
        AetherAlert mutated = new AetherAlert(theme, "状态变化");
        BufferedImage before = render(mutated);
        mutated.setTone(AetherAlert.Tone.DANGER);
        BufferedImage after = render(mutated);
        check(diffPixels(before, after) > 100, "changing alert tone changes render");
        check(mutated.getAccessibleContext().getAccessibleDescription().equals("Aether danger alert"),
                "alert accessible description follows tone");
        AetherAlert dark = new AetherAlert(theme.withThemeMode(ThemeMode.DARK), "深色提示",
                AetherAlert.Tone.SUCCESS);
        BufferedImage darkImg = render(dark);
        check(countNearOpaque(darkImg, theme.withThemeMode(ThemeMode.DARK).color(ColorRole.SUCCESS), 55) > 3,
                "dark success alert uses dark success colour");
    }

    // ------------------------------------------------------------------ rendering: tabs

    private static void verifyTabs() {
        AetherTheme theme = AetherTheme.defaults();
        AetherTabs tabs = new AetherTabs(theme);
        check(tabs.addTab("概览") == 0, "first tab index 0");
        check(tabs.addTab("记录") == 1, "second tab index 1");
        check(tabs.addTab("设置") == 2, "third tab index 2");
        check(tabs.tabCount() == 3, "tab count tracks added tabs");
        check(tabs.selectedIndex() == 0 && tabs.selectedLabel().equals("概览"),
                "first added tab becomes selected");
        check(tabs.isFocusable(), "tabs are focusable");

        Dimension pref = tabs.getPreferredSize();
        check(pref.height == theme.density().controlHeight() + AetherPainter.CONTROL_CHROME * 2,
                "tab bar height follows density + chrome");
        check(tabs.effectiveRadius(RadiusShape.CONTROL) == 12, "tabs default control radius 12");

        BufferedImage firstImg = render(tabs);
        check(nonEmpty(firstImg), "tabs render non-empty");
        check(countNear(firstImg, theme.color(ColorRole.PRIMARY), 55, 120) > 8,
                "selected tab draws primary underline");
        check(!containsOpaqueColor(firstImg, theme.color(ColorRole.BORDER)),
                "tabs draw no border");

        AtomicInteger tabChanges = new AtomicInteger();
        tabs.addChangeListener(e -> tabChanges.incrementAndGet());
        tabs.setSelectedIndex(1);
        check(tabs.selectedIndex() == 1 && tabs.selectedLabel().equals("记录"),
                "setSelectedIndex updates selection immediately");
        check(tabChanges.get() == 1, "tabs fire change listener once");
        check(tabs.isAnimating(), "tab selection animates");
        boolean tabDone = waitUntil(() -> !tabs.isAnimating() && tabs.selectionProgress() >= 0.999, 1500);
        check(tabDone, "tab selection transition completes");
        check(tabs.getAccessibleContext().getAccessibleDescription().equals("记录"),
                "tabs accessible description follows selection");
        BufferedImage secondImg = render(tabs);
        check(diffPixels(firstImg, secondImg) > 60, "changing tab selection changes render");
        check(tabChanges.get() == 1, "tab transition does not duplicate change events");

        tabs.setSelectionProgress(0.5);
        BufferedImage midImg = render(tabs);
        check(diffPixels(midImg, firstImg) > 20 && diffPixels(midImg, secondImg) > 20,
                "mid tab progress differs from both ends");

        // Reduced motion jumps, and keyboard actions navigate with wrap.
        AetherTheme reducedTheme = theme.withReducedMotion(true);
        AetherTabs keyboard = new AetherTabs(reducedTheme);
        keyboard.addTab("一");
        keyboard.addTab("二");
        keyboard.addTab("三");
        keyboard.getActionMap().get("aether-next").actionPerformed(null);
        check(keyboard.selectedIndex() == 1 && !keyboard.isAnimating()
                && keyboard.selectionProgress() == 1.0, "keyboard next selects second tab immediately");
        keyboard.getActionMap().get("aether-prev").actionPerformed(null);
        check(keyboard.selectedIndex() == 0, "keyboard previous wraps/Moves selection back");
        keyboard.getActionMap().get("aether-prev").actionPerformed(null);
        check(keyboard.selectedIndex() == 2, "keyboard previous wraps to last tab");
        keyboard.getActionMap().get("aether-first").actionPerformed(null);
        check(keyboard.selectedIndex() == 0, "keyboard Home selects first tab");
        keyboard.getActionMap().get("aether-last").actionPerformed(null);
        check(keyboard.selectedIndex() == 2, "keyboard End selects last tab");

        // Mouse click on first tab.
        keyboard.setSize(keyboard.getPreferredSize());
        int clickX = AetherPainter.CONTROL_CHROME + 4 + 8;
        int clickY = AetherPainter.CONTROL_CHROME + 4 + 8;
        keyboard.dispatchEvent(new MouseEvent(keyboard, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, clickX, clickY, 1,
                false, MouseEvent.BUTTON1));
        keyboard.dispatchEvent(new MouseEvent(keyboard, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, clickX, clickY, 1, false, MouseEvent.BUTTON1));
        check(keyboard.selectedIndex() == 0, "mouse click selects tab under pointer");

        // Focus ring and disabled state.
        AetherTabs focusTabs = new AetherTabs(theme);
        focusTabs.addTab("焦点");
        focusTabs.addTab("其他");
        focusTabs.setShowFocusRing(true);
        BufferedImage focusImg = render(focusTabs);
        check(countNear(focusImg, theme.color(ColorRole.ACCENT), 45, 64) > 10,
                "tabs focus ring uses accent colour");
        AetherTabs disabledTabs = new AetherTabs(reducedTheme);
        disabledTabs.addTab("禁用");
        disabledTabs.addTab("次项");
        disabledTabs.setEnabled(false);
        BufferedImage disabledTabsImg = render(disabledTabs);
        check(maxAlpha(disabledTabsImg) > 40 && maxAlpha(disabledTabsImg) <= 160,
                "disabled tabs rendered at reduced alpha (" + maxAlpha(disabledTabsImg) + ")");
        disabledTabs.getActionMap().get("aether-next").actionPerformed(null);
        check(disabledTabs.selectedIndex() == 0, "disabled tabs ignore keyboard actions");

        // Content panels follow selection and layout below the tab list.
        AetherTabs contentTabs = new AetherTabs(theme);
        AetherLabel contentA = new AetherLabel(theme, "内容 A");
        AetherLabel contentB = new AetherLabel(theme, "内容 B");
        contentTabs.addTab("A", contentA);
        contentTabs.addTab("B", contentB);
        Dimension contentPref = contentTabs.getPreferredSize();
        check(contentPref.height > theme.density().controlHeight() + AetherPainter.CONTROL_CHROME * 2,
                "tabs with content reserve content height");
        check(contentA.isVisible() && !contentB.isVisible(),
                "only selected tab content is visible");
        BufferedImage contentImgA = render(contentTabs, contentPref.width, contentPref.height);
        check(contentA.getWidth() > 0, "selected tab content laid out");
        contentTabs.setSelectedIndexImmediate(1);
        check(contentB.isVisible() && !contentA.isVisible(),
                "content visibility follows immediate selection");
        BufferedImage contentImgB = render(contentTabs, contentPref.width, contentPref.height);
        check(diffPixels(contentImgA, contentImgB) > 20, "switching content changes render");
        check(tabs.effectiveRadius(RadiusShape.CONTROL) == 12, "tabs radius unchanged");

        // Radius none squares tab list; translucent surface exposes alpha.
        AetherTabs squareTabs = new AetherTabs(theme);
        squareTabs.addTab("圆角");
        squareTabs.setRadiusModeOverride(RadiusMode.NONE);
        check(squareTabs.effectiveRadius(RadiusShape.CONTROL) == 0, "tabs radius none override");
        BufferedImage squareTabsImg = render(squareTabs);
        check(countNear(squareTabsImg, theme.color(ColorRole.SURFACE), 35, 180) > 10,
                "square tabs render surface");
        AetherTabs glassTabs = new AetherTabs(theme.withBackdropBlurAvailable(true));
        glassTabs.addTab("玻璃");
        glassTabs.setSurfaceModeOverride(SurfaceMode.MICA);
        BufferedImage glassTabsImg = render(glassTabs);
        check(glassTabs.resolveSurfaceStyle().translucent(), "tabs resolve translucent surface");
        int tabListSampleX = AetherPainter.CONTROL_CHROME + 2;
        int tabListSampleY = AetherPainter.CONTROL_CHROME + 2;
        check(alpha(glassTabsImg.getRGB(tabListSampleX, tabListSampleY)) < 255,
                "translucent tabs surface has alpha");

        // Theme application reaches tabs and embedded content.
        AetherTabs themedTabs = new AetherTabs(theme);
        AetherLabel themedContent = new AetherLabel(theme, "主题内容");
        themedTabs.addTab("主题", themedContent);
        AetherTheme dark = theme.withThemeMode(ThemeMode.DARK);
        Aether.applyTheme(themedTabs, dark);
        check(themedTabs.theme().equals(dark) && themedContent.theme().equals(dark),
                "Aether.applyTheme updates tabs and embedded content");

        for (Density density : Density.values()) {
            AetherTabs densityTabs = new AetherTabs(theme.withDensity(density));
            densityTabs.addTab("密度");
            check(densityTabs.getPreferredSize().height
                            == density.controlHeight() + AetherPainter.CONTROL_CHROME * 2,
                    "tab bar height for density " + density.key());
        }
    }

    // ------------------------------------------------------------------ sample output & helpers

    private static void saveSamples(Path outDir) throws IOException {
        Files.createDirectories(outDir);
        AetherDemo.ShowcasePanel panel = new AetherDemo.ShowcasePanel(
                AetherTheme.defaults().withBackdropBlurAvailable(true));
        BufferedImage showcase = AetherDemo.render(panel, AetherDemo.ShowcasePanel.WIDTH,
                AetherDemo.ShowcasePanel.HEIGHT);
        ImageIO.write(showcase, "png", outDir.resolve("showcase-light.png").toFile());

        AetherDemo.ShowcasePanel darkPanel = new AetherDemo.ShowcasePanel(
                AetherTheme.defaults().withBackdropBlurAvailable(true).withThemeMode(ThemeMode.DARK)
                        .withPaletteName(PaletteName.ICE));
        ImageIO.write(AetherDemo.render(darkPanel, AetherDemo.ShowcasePanel.WIDTH,
                AetherDemo.ShowcasePanel.HEIGHT), "png", outDir.resolve("showcase-dark-ice.png").toFile());
        System.out.println("Wrote sample renders to " + outDir.toAbsolutePath());
    }

    private static BufferedImage render(JComponent component) {
        Dimension pref = component.getPreferredSize();
        return render(component, Math.max(pref.width, 60), Math.max(pref.height, 40));
    }

    private static BufferedImage render(JComponent component, int width, int height) {
        component.setSize(width, height);
        layoutTree(component);
        BufferedImage image = new BufferedImage(width, height, BufferedImage.TYPE_INT_ARGB);
        Graphics2D g2 = image.createGraphics();
        component.paint(g2);
        g2.dispose();
        return image;
    }

    private static void layoutTree(Component component) {
        if (component instanceof Container container) {
            container.doLayout();
            for (Component child : container.getComponents()) {
                layoutTree(child);
            }
        }
    }

    private static boolean nonEmpty(BufferedImage img) {
        for (int y = 0; y < img.getHeight(); y++) {
            for (int x = 0; x < img.getWidth(); x++) {
                if (alpha(img.getRGB(x, y)) > 0) {
                    return true;
                }
            }
        }
        return false;
    }

    private static int alpha(int argb) {
        return (argb >>> 24) & 0xFF;
    }

    private static boolean nearColor(int argb, Color expected, int tolerance) {
        if (alpha(argb) == 0) {
            return false;
        }
        return nearRgb(argb, expected, tolerance);
    }

    private static boolean nearRgb(int argb, Color expected, int tolerance) {
        int r = (argb >> 16) & 0xFF;
        int g = (argb >> 8) & 0xFF;
        int b = argb & 0xFF;
        return Math.abs(r - expected.getRed()) <= tolerance
                && Math.abs(g - expected.getGreen()) <= tolerance
                && Math.abs(b - expected.getBlue()) <= tolerance;
    }

    private static int countNear(BufferedImage img, Color target, int tolerance, int minAlpha) {
        int count = 0;
        for (int y = 0; y < img.getHeight(); y++) {
            for (int x = 0; x < img.getWidth(); x++) {
                int argb = img.getRGB(x, y);
                if (alpha(argb) >= minAlpha && nearRgb(argb, target, tolerance)) {
                    count++;
                }
            }
        }
        return count;
    }

    private static int countNearOpaque(BufferedImage img, Color target, int tolerance) {
        return countNear(img, target, tolerance, 200);
    }

    private static boolean containsOpaqueColor(BufferedImage img, Color target) {
        int targetRgb = target.getRGB() | 0xFF000000;
        for (int y = 0; y < img.getHeight(); y++) {
            for (int x = 0; x < img.getWidth(); x++) {
                if (img.getRGB(x, y) == targetRgb) {
                    return true;
                }
            }
        }
        return false;
    }

    private static int diffPixels(BufferedImage a, BufferedImage b) {
        int w = Math.min(a.getWidth(), b.getWidth());
        int h = Math.min(a.getHeight(), b.getHeight());
        int diff = 0;
        for (int y = 0; y < h; y++) {
            for (int x = 0; x < w; x++) {
                if (a.getRGB(x, y) != b.getRGB(x, y)) {
                    diff++;
                }
            }
        }
        return diff;
    }

    private static int maxAlpha(BufferedImage img) {
        int max = 0;
        for (int y = 0; y < img.getHeight(); y++) {
            for (int x = 0; x < img.getWidth(); x++) {
                max = Math.max(max, alpha(img.getRGB(x, y)));
            }
        }
        return max;
    }

    private static boolean waitUntil(java.util.function.BooleanSupplier condition, long timeoutMs) {
        long deadline = System.nanoTime() + timeoutMs * 1_000_000L;
        while (System.nanoTime() < deadline) {
            if (condition.getAsBoolean()) {
                return true;
            }
            try {
                Thread.sleep(10);
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
                return false;
            }
        }
        return condition.getAsBoolean();
    }

    private static boolean close(double actual, double expected) {
        return Math.abs(actual - expected) < 1e-9;
    }

    private static void check(boolean condition, String message) {
        checks++;
        if (!condition) {
            throw new AssertionError(message);
        }
    }

    private static void checkClose(double actual, double expected, String label) {
        check(Math.abs(actual - expected) < 1e-9, label + " expected " + expected + " got " + actual);
    }

    private static void checkColor(Color actual, String hex, String label) {
        int expected = Integer.parseInt(hex.startsWith("#") ? hex.substring(1) : hex, 16);
        int got = actual.getRGB() & 0xFFFFFF;
        check(got == expected, label + " expected " + hex + " got #" + String.format("%06x", got));
    }

    // ------------------------------------------------------------------ minimal JSON parser

    private static Object parseJson(String text) {
        return new JsonParser(text).parse();
    }

    private static final class JsonParser {
        private final String s;
        private int i;

        JsonParser(String s) {
            this.s = s;
        }

        Object parse() {
            Object value = value();
            skipWs();
            if (i != s.length()) {
                throw new IllegalArgumentException("Trailing JSON content at " + i);
            }
            return value;
        }

        private void skipWs() {
            while (i < s.length() && Character.isWhitespace(s.charAt(i))) {
                i++;
            }
        }

        private Object value() {
            skipWs();
            if (i >= s.length()) {
                throw new IllegalArgumentException("Unexpected end of JSON");
            }
            char c = s.charAt(i);
            if (c == '{') return object();
            if (c == '[') return array();
            if (c == '"') return string();
            if (c == 't') {
                expectWord("true");
                return Boolean.TRUE;
            }
            if (c == 'f') {
                expectWord("false");
                return Boolean.FALSE;
            }
            if (c == 'n') {
                expectWord("null");
                return null;
            }
            return number();
        }

        private Map<String, Object> object() {
            i++;
            Map<String, Object> map = new LinkedHashMap<>();
            skipWs();
            if (s.charAt(i) == '}') {
                i++;
                return map;
            }
            while (true) {
                skipWs();
                String key = string();
                skipWs();
                if (s.charAt(i) != ':') {
                    throw new IllegalArgumentException("Expected ':' at " + i);
                }
                i++;
                map.put(key, value());
                skipWs();
                char c = s.charAt(i++);
                if (c == '}') {
                    return map;
                }
                if (c != ',') {
                    throw new IllegalArgumentException("Expected ',' or '}' at " + i);
                }
            }
        }

        private List<Object> array() {
            i++;
            List<Object> list = new ArrayList<>();
            skipWs();
            if (s.charAt(i) == ']') {
                i++;
                return list;
            }
            while (true) {
                list.add(value());
                skipWs();
                char c = s.charAt(i++);
                if (c == ']') {
                    return list;
                }
                if (c != ',') {
                    throw new IllegalArgumentException("Expected ',' or ']' at " + i);
                }
            }
        }

        private String string() {
            if (s.charAt(i) != '"') {
                throw new IllegalArgumentException("Expected '\"' at " + i);
            }
            i++;
            StringBuilder sb = new StringBuilder();
            while (i < s.length()) {
                char c = s.charAt(i++);
                if (c == '"') {
                    return sb.toString();
                }
                if (c == '\\') {
                    char esc = s.charAt(i++);
                    switch (esc) {
                        case '"', '\\', '/' -> sb.append(esc);
                        case 'b' -> sb.append('\b');
                        case 'f' -> sb.append('\f');
                        case 'n' -> sb.append('\n');
                        case 'r' -> sb.append('\r');
                        case 't' -> sb.append('\t');
                        case 'u' -> {
                            sb.append((char) Integer.parseInt(s.substring(i, i + 4), 16));
                            i += 4;
                        }
                        default -> throw new IllegalArgumentException("Bad escape at " + i);
                    }
                } else {
                    sb.append(c);
                }
            }
            throw new IllegalArgumentException("Unterminated string");
        }

        private double number() {
            int start = i;
            while (i < s.length() && "+-0123456789.eE".indexOf(s.charAt(i)) >= 0) {
                i++;
            }
            return Double.parseDouble(s.substring(start, i));
        }

        private void expectWord(String word) {
            if (!s.startsWith(word, i)) {
                throw new IllegalArgumentException("Expected " + word + " at " + i);
            }
            i += word.length();
        }
    }

    private static Object get(Object node, String... keys) {
        Object current = node;
        for (String key : keys) {
            current = obj(current).get(key);
        }
        return current;
    }

    @SuppressWarnings("unchecked")
    private static Map<String, Object> obj(Object value) {
        return (Map<String, Object>) value;
    }

    @SuppressWarnings("unchecked")
    private static List<Object> arr(Object value) {
        return (List<Object>) value;
    }

    private static String str(Object value) {
        return (String) value;
    }

    private static double num(Object value) {
        return ((Number) value).doubleValue();
    }
}
