/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.verify;

import aether.ui.Aether;
import aether.ui.component.AetherBadge;
import aether.ui.component.AetherButton;
import aether.ui.component.AetherSwitch;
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
