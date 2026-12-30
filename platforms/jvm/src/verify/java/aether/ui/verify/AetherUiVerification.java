/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.verify;

import aether.ui.Aether;
import aether.ui.component.AetherAlert;
import aether.ui.component.AetherBadge;
import aether.ui.component.AetherBottombar;
import aether.ui.component.AetherButton;
import aether.ui.component.AetherChart;
import aether.ui.component.AetherCheckbox;
import aether.ui.component.AetherCodeCard;
import aether.ui.component.AetherContentPanel;
import aether.ui.component.AetherDetailHeader;
import aether.ui.component.AetherDialog;
import aether.ui.component.AetherDrawer;
import aether.ui.component.AetherEmptyState;
import aether.ui.component.AetherFieldGroup;
import aether.ui.component.AetherLabel;
import aether.ui.component.AetherMenu;
import aether.ui.component.AetherPathListEditor;
import aether.ui.component.AetherProgress;
import aether.ui.component.AetherRadio;
import aether.ui.component.AetherRadioGroup;
import aether.ui.component.AetherSelect;
import aether.ui.component.AetherSidebar;
import aether.ui.component.AetherSkeleton;
import aether.ui.component.AetherSlider;
import aether.ui.component.AetherSpinner;
import aether.ui.component.AetherStat;
import aether.ui.component.AetherSummary;
import aether.ui.component.AetherSwitch;
import aether.ui.component.AetherTable;
import aether.ui.component.AetherTabs;
import aether.ui.component.AetherTextArea;
import aether.ui.component.AetherTextField;
import aether.ui.component.AetherToast;
import aether.ui.component.AetherTopbar;
import aether.ui.component.GlassCard;
import aether.ui.component.Orientation;
import aether.ui.demo.AetherDemo;
import aether.ui.render.AetherColors;
import aether.ui.render.AetherPainter;
import aether.ui.render.Easing;
import aether.ui.render.SurfaceResolver;
import aether.ui.render.SurfaceStyle;
import aether.ui.token.AetherTheme;
import aether.ui.token.ColorRole;
import aether.ui.token.ContainerMode;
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

import javax.accessibility.AccessibleRole;
import javax.imageio.ImageIO;
import javax.swing.JComponent;
import javax.swing.JPanel;
import javax.swing.JScrollPane;
import java.awt.Color;
import java.awt.Component;
import java.awt.Container;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.Graphics2D;
import java.awt.Rectangle;
import java.awt.event.FocusEvent;
import java.awt.event.KeyEvent;
import java.awt.event.MouseEvent;
import java.awt.event.MouseWheelEvent;
import java.awt.image.BufferedImage;
import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.atomic.AtomicReference;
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
            verifyContainerModeAndShells();
            verifyButtons();
            verifyFocusHighlight();
            verifyBadges();
            verifySwitch();
            verifyThemesAndPalettes();
            verifyTypographyDensityMotion();
            verifyTextField();
            verifyCheckboxAndRadio();
            verifySliderAndProgress();
            verifyAlerts();
            verifyTabs();
            verifyOrientation();
            verifyTextArea();
            verifySelect();
            verifyDialog();
            verifyToasts();
            verifyMenu();
            verifyTable();
            verifyCodeCard();
            verifyChart();
            verifyPathListEditor();
            verifyEmptyState();
            verifyStat();
            verifySummary();
            verifyDetailHeader();
            verifyContentPanel();
            verifyDrawer();
            verifySkeleton();
            verifySpinner();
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
                checkClose(level.tableHeadOpacity(mode), num(state.get("tableHead")),
                        key + ".stateOpacity." + mk + ".tableHead");
                checkClose(level.tableRowOpacity(mode), num(state.get("tableRow")),
                        key + ".stateOpacity." + mk + ".tableRow");
                checkClose(level.tableHoverOpacity(mode), num(state.get("tableHover")),
                        key + ".stateOpacity." + mk + ".tableHover");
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
        AetherTheme light = AetherTheme.defaults().withContainerMode(ContainerMode.ON);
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

    // ------------------------------------------------------------------ container mode & layout shells

    private static void verifyContainerModeAndShells() {
        AetherTheme base = AetherTheme.defaults();
        check(base.containerMode() == ContainerMode.OFF && Tokens.DEFAULT_CONTAINER == ContainerMode.OFF,
                "default container mode is OFF");
        check(ContainerMode.fromKey("on") == ContainerMode.ON
                        && ContainerMode.fromKey("off") == ContainerMode.OFF
                        && ContainerMode.fromKey("unknown") == ContainerMode.OFF
                        && ContainerMode.fromKey(null) == ContainerMode.OFF,
                "container mode keys and unknown fallback");
        check(ContainerMode.ON.isOn() && !ContainerMode.OFF.isOn(), "container mode on helper");

        AetherTheme onTheme = base.withContainerMode(ContainerMode.ON);
        check(onTheme.containerMode() == ContainerMode.ON && base.containerMode() == ContainerMode.OFF,
                "container mode axis is immutable");
        check(onTheme.toBuilder().build().equals(onTheme)
                        && !base.highContrast() && base.withHighContrast(true).highContrast(),
                "theme container and high-contrast axes round trip");

        // GlassCard default OFF: no surface/gradient/blur/shadow; layout, padding, radius and children stay.
        GlassCard offCard = new GlassCard(base);
        offCard.add(new AetherLabel(base, "内容"));
        check(!offCard.isContainerSurfaceVisible() && offCard.effectiveContainerMode() == ContainerMode.OFF,
                "card defaults to container OFF");
        int offPadTop = offCard.getInsets().top;
        int offRadius = offCard.effectiveRadius(RadiusShape.PANEL);
        Dimension offCardPref = offCard.getPreferredSize();
        BufferedImage offCardImg = render(offCard, 320, 220);
        check(nonEmpty(offCardImg), "OFF card keeps child rendering");
        check(alpha(offCardImg.getRGB(AetherPainter.CARD_CHROME + 4, AetherPainter.CARD_CHROME + 4)) == 0,
                "OFF card paints no surface or shadow");
        check(alpha(offCardImg.getRGB(0, 0)) == 0, "OFF card chrome stays transparent");
        GlassCard emptyOffCard = new GlassCard(base);
        check(maxAlpha(render(emptyOffCard, 320, 220)) == 0,
                "empty OFF card renders fully transparent (no background, blur or shadow)");
        GlassCard glassOffCard = new GlassCard(base.withBackdropBlurAvailable(true));
        check(maxAlpha(render(glassOffCard, 320, 220)) == 0,
                "OFF card stays transparent even with backdrop capability");

        // Global ON restores the full glass container and does not change surface axes or layout.
        GlassCard onCard = new GlassCard(onTheme);
        check(onCard.isContainerSurfaceVisible(), "global ON enables card container surface");
        check(onCard.getPreferredSize().equals(offCardPref), "container mode keeps card preferred size");
        check(onCard.getInsets().top == offPadTop, "container mode keeps card padding");
        check(onCard.effectiveRadius(RadiusShape.PANEL) == offRadius && offRadius == 24,
                "container mode keeps card radius variable");
        check(onCard.resolveSurfaceStyle().equals(emptyOffCard.resolveSurfaceStyle()),
                "container mode leaves surface/transparency axes unchanged");
        BufferedImage onCardImg = render(onCard, 320, 220);
        int cardCx = 160;
        int cardCy = 110;
        int cardSx = AetherPainter.CARD_CHROME;
        int cardSh = 220 - AetherPainter.CARD_CHROME * 2;
        check(alpha(onCardImg.getRGB(cardCx, cardCy)) == 255,
                "ON card centre is opaque in solid fallback");
        check(nearColor(onCardImg.getRGB(cardCx, cardCy), base.color(ColorRole.SURFACE), 22),
                "ON card paints the surface colour");
        check(alpha(onCardImg.getRGB(cardSx + 320 - cardSx * 2 - 4, cardSx + cardSh + 5)) > 0,
                "ON card paints its outward shadow");
        AetherTheme glassOn = base.withBackdropBlurAvailable(true).withContainerMode(ContainerMode.ON);
        GlassCard translucentCard = new GlassCard(glassOn);
        BufferedImage translucentCardImg = render(translucentCard, 320, 220);
        check(alpha(translucentCardImg.getRGB(cardCx, cardCy)) < 255
                        && alpha(translucentCardImg.getRGB(cardCx, cardCy)) > 0,
                "ON translucent card paints alpha surface");
        check(translucentCard.resolveSurfaceStyle().translucent()
                        && translucentCard.resolveSurfaceStyle().blurRadius() == 20,
                "ON glass card keeps blur reference resolution");

        // Local container overrides win over the global theme and do not inherit to nested containers.
        GlassCard localOn = new GlassCard(base);
        localOn.setContainerModeOverride(ContainerMode.ON);
        check(localOn.isContainerSurfaceVisible(), "local ON overrides global OFF");
        check(alpha(render(localOn, 320, 220).getRGB(cardCx, cardCy)) == 255,
                "local ON paints card surface while global is OFF");
        GlassCard localOff = new GlassCard(onTheme);
        localOff.setContainerModeOverride(ContainerMode.OFF);
        check(!localOff.isContainerSurfaceVisible(), "local OFF overrides global ON");
        check(maxAlpha(render(localOff, 320, 220)) == 0,
                "local OFF clears card surface while global is ON");
        localOff.setContainerModeOverride(null);
        check(localOff.effectiveContainerMode() == ContainerMode.ON,
                "clearing local container override follows global theme");
        check(alpha(render(localOff, 320, 220).getRGB(cardCx, cardCy)) == 255,
                "clearing local container override restores global ON");
        GlassCard parentOn = new GlassCard(onTheme);
        parentOn.setContainerModeOverride(ContainerMode.ON);
        GlassCard nestedOff = new GlassCard(base);
        parentOn.add(nestedOff);
        check(!nestedOff.isContainerSurfaceVisible() && nestedOff.effectiveContainerMode() == ContainerMode.OFF,
                "local container override does not inherit to nested containers");
        GlassCard offRadiusCard = new GlassCard(base);
        offRadiusCard.setRadiusModeOverride(RadiusMode.SUBTLE);
        check(!offRadiusCard.isContainerSurfaceVisible()
                        && offRadiusCard.effectiveRadius(RadiusShape.PANEL) == 10,
                "OFF container keeps local radius override variable");

        // AetherTabs tab list follows ContainerMode; selected tab and states stay.
        int tabHeight = base.density().controlHeight() + AetherPainter.CONTROL_CHROME * 2;
        int tabPadX = AetherPainter.CONTROL_CHROME + 2;
        int tabPadY = tabHeight / 2;
        AetherTabs offTabs = new AetherTabs(base);
        offTabs.addTab("一");
        offTabs.addTab("二");
        offTabs.addTab("三");
        offTabs.setSelectedIndexImmediate(2);
        Dimension offTabsPref = offTabs.getPreferredSize();
        check(!offTabs.isContainerSurfaceVisible() && offTabs.effectiveRadius(RadiusShape.CONTROL) == 12,
                "tabs default container OFF with control radius");
        BufferedImage offTabsImg = render(offTabs, offTabsPref.width, tabHeight);
        check(alpha(offTabsImg.getRGB(tabPadX, tabPadY)) == 0,
                "OFF tab list paints no container background, blur or shadow");
        check(countNear(offTabsImg, base.color(ColorRole.PRIMARY), 55, 120) > 8,
                "OFF tab list keeps selected underline state");
        AetherTabs onTabs = new AetherTabs(onTheme);
        onTabs.addTab("一");
        onTabs.addTab("二");
        onTabs.addTab("三");
        onTabs.setSelectedIndexImmediate(2);
        check(onTabs.getPreferredSize().equals(offTabsPref)
                        && onTabs.effectiveRadius(RadiusShape.CONTROL) == 12,
                "tabs container mode keeps layout and radius");
        BufferedImage onTabsImg = render(onTabs, offTabsPref.width, tabHeight);
        check(alpha(onTabsImg.getRGB(tabPadX, tabPadY)) == 255,
                "ON tab list paints opaque surface in solid fallback");
        check(nearColor(onTabsImg.getRGB(tabPadX, tabPadY), base.color(ColorRole.SURFACE), 30),
                "ON tab list uses surface colour");
        AetherTabs localOffTabs = new AetherTabs(onTheme);
        localOffTabs.addTab("一");
        localOffTabs.addTab("二");
        localOffTabs.setSelectedIndexImmediate(1);
        localOffTabs.setContainerModeOverride(ContainerMode.OFF);
        BufferedImage localOffTabsImg = render(localOffTabs, localOffTabs.getPreferredSize().width, tabHeight);
        check(alpha(localOffTabsImg.getRGB(tabPadX, tabPadY)) == 0,
                "local OFF tab list clears container surface under global ON");
        AetherTabs localOnTabs = new AetherTabs(base);
        localOnTabs.addTab("一");
        localOnTabs.addTab("二");
        localOnTabs.setSelectedIndexImmediate(1);
        localOnTabs.setContainerModeOverride(ContainerMode.ON);
        BufferedImage localOnTabsImg = render(localOnTabs, localOnTabs.getPreferredSize().width, tabHeight);
        check(alpha(localOnTabsImg.getRGB(tabPadX, tabPadY)) == 255,
                "local ON tab list paints surface under global OFF");

        // Layout shells: topbar / bottombar / sidebar.
        AetherTopbar topOff = new AetherTopbar(base);
        AetherLabel topTitle = new AetherLabel(base, "标题");
        AetherButton topAction = new AetherButton(base, "操作", AetherButton.Variant.SECONDARY);
        topOff.add(topTitle);
        topOff.add(topAction);
        check(!topOff.isContainerSurfaceVisible() && "Top bar".equals(
                topOff.getAccessibleContext().getAccessibleName()),
                "topbar defaults OFF with accessible name");
        Dimension topPref = topOff.getPreferredSize();
        BufferedImage topOffImg = render(topOff, topPref.width, topPref.height);
        Rectangle topTitleBounds = topTitle.getBounds();
        Rectangle topActionBounds = topAction.getBounds();
        check(nonEmpty(topOffImg), "OFF topbar keeps children visible");
        check(topTitleBounds.x == topOff.getInsets().left
                        && topTitleBounds.x == AetherPainter.CARD_CHROME + topOff.paddingInline(),
                "topbar lays out child after padding and chrome");
        check(topActionBounds.x == topTitleBounds.x + topTitleBounds.width + topOff.gap(),
                "topbar places children with gap");
        check(topTitleBounds.y == topOff.getInsets().top
                        + (topActionBounds.height - topTitleBounds.height) / 2,
                "topbar centers children within the row");
        AetherTopbar topOn = new AetherTopbar(onTheme);
        AetherLabel topTitleOn = new AetherLabel(onTheme, "标题");
        AetherButton topActionOn = new AetherButton(onTheme, "操作", AetherButton.Variant.SECONDARY);
        topOn.add(topTitleOn);
        topOn.add(topActionOn);
        check(topOn.isContainerSurfaceVisible() && topOn.getPreferredSize().equals(topPref),
                "global ON enables topbar without changing preferred size");
        BufferedImage topOnImg = render(topOn, topPref.width, topPref.height);
        check(topTitleOn.getBounds().equals(topTitleBounds) && topActionOn.getBounds().equals(topActionBounds),
                "topbar child bounds identical OFF and ON");
        check(alpha(topOnImg.getRGB(topPref.width - AetherPainter.CARD_CHROME - 4, topPref.height / 2)) == 255,
                "ON topbar paints surface under children");
        check(alpha(topOnImg.getRGB(0, 0)) == 0, "ON topbar chrome stays transparent");
        check(!containsOpaqueColor(topOnImg, base.color(ColorRole.BORDER)),
                "ON topbar draws no solid border");
        AetherTopbar topEmptyOff = new AetherTopbar(base);
        check(maxAlpha(render(topEmptyOff, 300, 100)) == 0,
                "empty OFF topbar renders fully transparent");
        AetherTopbar topEmptyOn = new AetherTopbar(onTheme);
        BufferedImage topEmptyOnImg = render(topEmptyOn, 300, 100);
        check(alpha(topEmptyOnImg.getRGB(150, 50)) == 255,
                "ON topbar paints opaque surface");
        check(alpha(topEmptyOnImg.getRGB(300 - AetherPainter.CARD_CHROME - 4,
                AetherPainter.CARD_CHROME + 68 + 5)) > 0,
                "ON topbar paints outward directional shadow");
        check(topEmptyOn.effectiveRadius(RadiusShape.PANEL) == 24,
                "topbar default PANEL radius 24");
        topEmptyOn.setRadiusModeOverride(RadiusMode.NONE);
        BufferedImage topSquareImg = render(topEmptyOn, 300, 100);
        check(topEmptyOn.effectiveRadius(RadiusShape.PANEL) == 0
                        && alpha(topSquareImg.getRGB(AetherPainter.CARD_CHROME + 2,
                        AetherPainter.CARD_CHROME + 2)) > 200,
                "topbar radius none override squares the shell");
        AetherTopbar topMist = new AetherTopbar(onTheme);
        AetherTopbar topIris = new AetherTopbar(onTheme);
        topIris.setTint(ColorRole.IRIS);
        check(diffPixels(render(topMist, 300, 100), render(topIris, 300, 100)) > 50,
                "topbar tint changes container wash");
        AetherTopbar topLocal = new AetherTopbar(base);
        topLocal.setContainerModeOverride(ContainerMode.ON);
        check(alpha(render(topLocal, 300, 100).getRGB(150, 50)) == 255,
                "topbar local ON overrides global OFF");
        AetherTopbar topNarrow = new AetherTopbar(onTheme);
        AetherButton narrowA = new AetherButton(onTheme, "一号", AetherButton.Variant.PRIMARY);
        AetherButton narrowB = new AetherButton(onTheme, "二号", AetherButton.Variant.PRIMARY);
        topNarrow.add(narrowA);
        topNarrow.add(narrowB);
        render(topNarrow, 120, 220);
        check(narrowB.getY() > narrowA.getY(), "topbar wraps children when width is narrow");
        AetherTopbar topPadded = new AetherTopbar(onTheme);
        AetherButton paddedA = new AetherButton(onTheme, "一", AetherButton.Variant.SECONDARY);
        AetherButton paddedB = new AetherButton(onTheme, "二", AetherButton.Variant.SECONDARY);
        topPadded.add(paddedA);
        topPadded.add(paddedB);
        topPadded.setPadding(20, 30);
        topPadded.setGap(24);
        render(topPadded, 400, 160);
        check(topPadded.paddingBlock() == 20 && topPadded.paddingInline() == 30 && topPadded.gap() == 24,
                "topbar padding and gap setters update");
        check(paddedA.getX() == AetherPainter.CARD_CHROME + 30
                        && paddedB.getX() == paddedA.getX() + paddedA.getWidth() + 24,
                "topbar respects custom padding and gap");

        AetherBottombar bottomOff = new AetherBottombar(base);
        check(!bottomOff.isContainerSurfaceVisible() && "Bottom bar".equals(
                bottomOff.getAccessibleContext().getAccessibleName()),
                "bottombar defaults OFF with accessible name");
        check(maxAlpha(render(bottomOff, 300, 100)) == 0,
                "empty OFF bottombar renders fully transparent");
        AetherBottombar bottomOn = new AetherBottombar(onTheme);
        AetherButton bottomA = new AetherButton(onTheme, "一", AetherButton.Variant.SECONDARY);
        AetherButton bottomB = new AetherButton(onTheme, "二", AetherButton.Variant.SECONDARY);
        bottomOn.add(bottomA);
        bottomOn.add(bottomB);
        Dimension bottomPref = bottomOn.getPreferredSize();
        BufferedImage bottomImg = render(bottomOn, bottomPref.width, bottomPref.height);
        check(alpha(bottomImg.getRGB(bottomPref.width - AetherPainter.CARD_CHROME - 4,
                bottomPref.height / 2)) == 255,
                "ON bottombar paints surface");
        check(bottomA.getX() == bottomOn.getInsets().left
                        && bottomB.getX() == bottomA.getX() + bottomA.getWidth() + bottomOn.gap(),
                "bottombar lays out children horizontally with gap");
        check(bottomOn.paddingBlock() == Tokens.SPACING[2]
                        && bottomOn.paddingInline() == Tokens.SPACING[3]
                        && bottomOn.gap() == Tokens.SPACING[2]
                        && bottomOn.effectiveRadius(RadiusShape.PANEL) == 24,
                "bottombar defaults match Web shell tokens");
        AetherBottombar bottomLocal = new AetherBottombar(base);
        bottomLocal.setContainerModeOverride(ContainerMode.ON);
        check(alpha(render(bottomLocal, 300, 100).getRGB(150, 50)) == 255,
                "bottombar local ON overrides global OFF");

        AetherSidebar sideOff = new AetherSidebar(base);
        check(!sideOff.isContainerSurfaceVisible() && "Sidebar".equals(
                sideOff.getAccessibleContext().getAccessibleName())
                        && sideOff.sidebarWidth() == Tokens.SPACING[6] * 5 + Tokens.SPACING[4],
                "sidebar defaults OFF with 264px width and accessible name");
        check(maxAlpha(render(sideOff, 300, 200)) == 0,
                "empty OFF sidebar renders fully transparent");
        AetherSidebar sideOn = new AetherSidebar(onTheme);
        AetherLabel sideOne = new AetherLabel(onTheme, "导航一");
        AetherButton sideTwo = new AetherButton(onTheme, "导航二", AetherButton.Variant.SECONDARY);
        sideOn.add(sideOne);
        sideOn.add(sideTwo);
        Dimension sidePref = sideOn.getPreferredSize();
        check(sidePref.width >= sideOn.sidebarWidth() + AetherPainter.CARD_CHROME * 2,
                "sidebar preferred width follows default width + chrome");
        BufferedImage sideImg = render(sideOn, sidePref.width, sidePref.height);
        check(sideOne.getX() == sideOn.getInsets().left
                        && sideTwo.getX() == sideOn.getInsets().left,
                "sidebar children start after padding");
        check(sideTwo.getY() == sideOne.getY() + sideOne.getHeight() + sideOn.gap(),
                "sidebar stacks children vertically with gap");
        check(sideOne.getWidth() == sidePref.width - sideOn.getInsets().left - sideOn.getInsets().right,
                "sidebar stretches children horizontally");
        check(alpha(sideImg.getRGB(sidePref.width / 2,
                sidePref.height - AetherPainter.CARD_CHROME - sideOn.paddingBlock() / 2)) == 255,
                "ON sidebar paints surface");
        sideOn.setPadding(8, 12);
        sideOn.setGap(20);
        render(sideOn, sidePref.width, sidePref.height);
        check(sideOne.getX() == AetherPainter.CARD_CHROME + 12
                        && sideTwo.getY() == sideOne.getY() + sideOne.getHeight() + 20,
                "sidebar respects custom padding and gap");
        AetherSidebar sideLocal = new AetherSidebar(base);
        sideLocal.setContainerModeOverride(ContainerMode.ON);
        check(alpha(render(sideLocal, 300, 200).getRGB(150, 100)) == 255,
                "sidebar local ON overrides global OFF");
        AetherSidebar sideLocalOff = new AetherSidebar(onTheme);
        sideLocalOff.setContainerModeOverride(ContainerMode.OFF);
        check(maxAlpha(render(sideLocalOff, 300, 200)) == 0,
                "sidebar local OFF clears surface under global ON");
        AetherSidebar glassSide = new AetherSidebar(glassOn);
        glassSide.setSurfaceModeOverride(SurfaceMode.MICA);
        glassSide.setTransparencyOverride(TransparencyLevel.FROSTED);
        glassSide.setRadiusModeOverride(RadiusMode.SUBTLE);
        BufferedImage glassSideImg = render(glassSide, 300, 200);
        check(alpha(glassSideImg.getRGB(150, 100)) < 255 && alpha(glassSideImg.getRGB(150, 100)) > 0,
                "layout shell supports local surface/transparency translucent overrides");
        check(glassSide.resolveSurfaceStyle().surfaceMode() == SurfaceMode.MICA
                        && glassSide.effectiveTransparency() == TransparencyLevel.FROSTED
                        && glassSide.effectiveRadius(RadiusShape.PANEL) == 10,
                "layout shell local overrides win over theme");

        // Controls and overlays keep their own surfaces regardless of ContainerMode.
        AetherButton buttonOff = new AetherButton(base, "主操作", AetherButton.Variant.PRIMARY);
        AetherButton buttonOn = new AetherButton(onTheme, "主操作", AetherButton.Variant.PRIMARY);
        buttonOn.setContainerModeOverride(ContainerMode.OFF);
        BufferedImage buttonOffImg = render(buttonOff);
        BufferedImage buttonOnImg = render(buttonOn);
        check(diffPixels(buttonOffImg, buttonOnImg) == 0 && maxAlpha(buttonOffImg) == 255,
                "button surface ignores container switch and local override");
        AetherTextField fieldOff = new AetherTextField(base, "输入");
        AetherTextField fieldOn = new AetherTextField(onTheme, "输入");
        fieldOn.setContainerModeOverride(ContainerMode.OFF);
        check(diffPixels(render(fieldOff), render(fieldOn)) == 0,
                "text field surface ignores container switch");
        AetherDialog dialogOff = new AetherDialog(base, "标题", "正文");
        dialogOff.setBackdrop(AetherDialog.Backdrop.NONE);
        dialogOff.setOpenImmediate(true);
        BufferedImage dialogOffImg = render(dialogOff, 560, 360);
        Rectangle dialogCard = dialogOff.cardBounds();
        check(alpha(dialogOffImg.getRGB(dialogCard.x + dialogCard.width / 2,
                dialogCard.y + dialogCard.height / 2)) == 255,
                "dialog overlay keeps its surface with container OFF");
        AetherDialog dialogOn = new AetherDialog(onTheme, "标题", "正文");
        dialogOn.setBackdrop(AetherDialog.Backdrop.NONE);
        dialogOn.setOpenImmediate(true);
        dialogOn.setContainerModeOverride(ContainerMode.OFF);
        BufferedImage dialogOnImg = render(dialogOn, 560, 360);
        Rectangle dialogCardOn = dialogOn.cardBounds();
        check(alpha(dialogOnImg.getRGB(dialogCardOn.x + dialogCardOn.width / 2,
                dialogCardOn.y + dialogCardOn.height / 2)) == 255,
                "dialog overlay ignores container OFF override");
        AetherToast toastOff = new AetherToast(base, "提示", AetherToast.Tone.SUCCESS);
        toastOff.setAutoDismiss(false);
        toastOff.showImmediate();
        check(maxAlpha(render(toastOff)) == 255, "toast overlay keeps its surface with container OFF");
        AetherToast toastOn = new AetherToast(onTheme, "提示", AetherToast.Tone.SUCCESS);
        toastOn.setAutoDismiss(false);
        toastOn.showImmediate();
        toastOn.setContainerModeOverride(ContainerMode.OFF);
        check(maxAlpha(render(toastOn)) == 255, "toast overlay ignores container OFF override");

        // Reduced transparency and high-contrast fallbacks.
        AetherTheme reducedOn = base.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON).withReducedTransparency(true);
        GlassCard reducedCard = new GlassCard(reducedOn);
        BufferedImage reducedCardImg = render(reducedCard, 320, 220);
        SurfaceStyle reducedStyle = reducedCard.resolveSurfaceStyle();
        check(alpha(reducedCardImg.getRGB(cardCx, cardCy)) == 255,
                "reduced transparency keeps ON card opaque");
        check(!reducedStyle.translucent() && reducedStyle.blurRadius() == 0
                        && reducedStyle.fillOpacity() == 1.0,
                "reduced transparency resolves opaque no-blur surface");
        AetherSidebar reducedSide = new AetherSidebar(reducedOn);
        check(alpha(render(reducedSide, 300, 200).getRGB(150, 100)) == 255,
                "reduced transparency keeps ON sidebar opaque");
        AetherTheme reducedOff = base.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.OFF).withReducedTransparency(true);
        check(maxAlpha(render(new GlassCard(reducedOff), 320, 220)) == 0,
                "container OFF stays transparent under reduced transparency");

        AetherTheme highContrastOn = base.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON).withHighContrast(true);
        GlassCard hcCard = new GlassCard(highContrastOn);
        SurfaceStyle hcStyle = hcCard.resolveSurfaceStyle();
        check(!hcStyle.translucent() && hcStyle.fillOpacity() == 1.0 && hcStyle.blurRadius() == 0
                        && hcStyle.washStartOpacity() == 0.0 && hcStyle.washMiddleOpacity() == 0.0
                        && hcStyle.washEndOpacity() == 0.0,
                "high contrast resolves opaque no-blur no-wash surface");
        BufferedImage hcCardImg = render(hcCard, 320, 220);
        check(alpha(hcCardImg.getRGB(cardCx, cardCy)) == 255
                        && nearColor(hcCardImg.getRGB(cardCx, cardCy),
                        highContrastOn.color(ColorRole.SURFACE), 4),
                "high contrast container paints solid surface without wash");
        check(alpha(hcCardImg.getRGB(cardSx + 320 - cardSx * 2 - 4, cardSx + cardSh + 5)) == 0,
                "high contrast disables container soft shadows");
        AetherTabs hcTabs = new AetherTabs(highContrastOn);
        hcTabs.addTab("一");
        hcTabs.addTab("二");
        hcTabs.setSelectedIndexImmediate(1);
        BufferedImage hcTabsImg = render(hcTabs, hcTabs.getPreferredSize().width, tabHeight);
        check(alpha(hcTabsImg.getRGB(tabPadX, tabPadY)) == 255
                        && nearColor(hcTabsImg.getRGB(tabPadX, tabPadY),
                        highContrastOn.color(ColorRole.SURFACE), 4),
                "high contrast tab list paints solid container");
        AetherSidebar hcSidebar = new AetherSidebar(highContrastOn);
        BufferedImage hcSidebarImg = render(hcSidebar, 300, 200);
        check(alpha(hcSidebarImg.getRGB(150, 100)) == 255
                        && nearColor(hcSidebarImg.getRGB(150, 100),
                        highContrastOn.color(ColorRole.SURFACE), 4),
                "high contrast layout shell paints solid surface");
        check(nonEmpty(render(new AetherButton(highContrastOn, "主操作", AetherButton.Variant.PRIMARY))),
                "high contrast controls still render");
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

        // Focus highlight (explicit hook for deterministic rendering).
        AetherButton focusButton = new AetherButton(theme, "聚焦", AetherButton.Variant.SECONDARY);
        BufferedImage focusBaseImg = render(focusButton);
        focusButton.setShowFocusRing(true);
        BufferedImage focusImg = render(focusButton);
        check(countDiffNear(focusImg, focusBaseImg, theme.color(ColorRole.PRIMARY), 12, 64) > 10,
                "focus highlight draws primary L");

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

    // ------------------------------------------------------------------ focus highlight style

    private static void verifyFocusHighlight() {
        AetherTheme theme = AetherTheme.defaults();
        Color primary = theme.color(ColorRole.PRIMARY);
        AetherButton button = new AetherButton(theme, "聚焦", AetherButton.Variant.SECONDARY);
        Dimension pref = button.getPreferredSize();
        BufferedImage base = render(button, pref.width, pref.height);
        button.setShowFocusRing(true);
        BufferedImage focused = render(button, pref.width, pref.height);
        int w = pref.width;
        int h = pref.height;
        int shapeX = AetherPainter.CONTROL_CHROME;
        int shapeY = AetherPainter.CONTROL_CHROME;
        int shapeW = w - AetherPainter.CONTROL_CHROME * 2;
        int shapeH = h - AetherPainter.CONTROL_CHROME * 2;
        int shapeMaxX = shapeX + shapeW;
        int shapeMaxY = shapeY + shapeH;
        int radius = button.effectiveRadius(RadiusShape.CONTROL);
        int midX = shapeX + shapeW / 2;
        int midY = shapeY + shapeH / 2;

        check(countDiffNear(focused, base, primary, 12, 64) > 10,
                "focus highlight draws primary L on bottom-left corner");
        check(countDiffNearRect(focused, base, primary, 12, 64, 0, 0, w, shapeY) == 0,
                "focus highlight leaves the top edge clear (no full ring)");
        check(countDiffNearRect(focused, base, primary, 12, 64, shapeMaxX + 1, 0, w, h) == 0,
                "focus highlight leaves the right edge clear (no full ring)");
        check(countDiffNearRect(focused, base, primary, 12, 64, 0, 0, shapeX + 1, midY - 2) == 0,
                "focus highlight fades out above the left edge midpoint");
        check(countDiffNearRect(focused, base, primary, 12, 64, midX + 3, shapeMaxY - 3, w, h) == 0,
                "focus highlight fades out past the bottom edge midpoint");

        int startX = shapeX + radius + 2;
        int endX = midX - 5;
        int longestRun = 0;
        int currentRun = 0;
        for (int x = startX; x <= endX; x++) {
            boolean present = countDiffPixelsInRect(focused, base, x, shapeMaxY - 2,
                    x + 1, Math.min(h, shapeMaxY + 2)) > 0;
            if (present) {
                currentRun++;
                longestRun = Math.max(longestRun, currentRun);
            } else {
                currentRun = 0;
            }
        }
        check(longestRun >= endX - startX + 1,
                "focus highlight bottom segment is continuous with no dashes");
        int cornerMagnitude = maxDiffMagnitudeInRect(focused, base,
                shapeX + radius, shapeMaxY - 2, shapeX + radius + 5, shapeMaxY + 1);
        int midpointMagnitude = maxDiffMagnitudeInRect(focused, base,
                midX - 8, shapeMaxY - 2, midX - 2, shapeMaxY + 1);
        check(cornerMagnitude > midpointMagnitude && midpointMagnitude > 0,
                "focus highlight fades toward the bottom edge midpoint ("
                        + cornerMagnitude + " > " + midpointMagnitude + ")");
        int leftCornerMagnitude = maxDiffMagnitudeInRect(focused, base,
                Math.max(0, shapeX - 3), shapeMaxY - 8, shapeX + 5, shapeMaxY - 2);
        int leftMidMagnitude = maxDiffMagnitudeInRect(focused, base,
                Math.max(0, shapeX - 3), midY, shapeX + 3, midY + 4);
        check(leftCornerMagnitude > leftMidMagnitude,
                "focus highlight fades toward the left edge midpoint");

        // High contrast keeps a clear solid system-style outline and drops the primary L.
        AetherTheme highContrast = theme.withHighContrast(true);
        Color hcText = highContrast.color(ColorRole.TEXT);
        Color hcPrimary = highContrast.color(ColorRole.PRIMARY);
        AetherButton hcButton = new AetherButton(highContrast, "聚焦", AetherButton.Variant.SECONDARY);
        BufferedImage hcBase = render(hcButton, pref.width, pref.height);
        hcButton.setShowFocusRing(true);
        BufferedImage hcFocus = render(hcButton, pref.width, pref.height);
        check(countDiffNear(hcFocus, hcBase, hcText, 12, 200) > 30,
                "high contrast focus falls back to solid text-colour outline");
        check(countDiffNearRect(hcFocus, hcBase, hcText, 12, 200, 0, 0, w, shapeY) > 10,
                "high contrast outline covers the top edge (complete ring)");
        check(countDiffNearRect(hcFocus, hcBase, hcText, 12, 200, shapeMaxX + 1, 0, w, h) > 10,
                "high contrast outline covers the right edge (complete ring)");
        check(countDiffNear(hcFocus, hcBase, hcPrimary, 12, 64) == 0,
                "high contrast focus drops the primary L highlight and glow");

        // Filled primary/danger buttons swap the L highlight to the fill's on-colour.
        Color primaryHighlight = AetherPainter.focusHighlightColor(primary,
                theme.color(ColorRole.ON_PRIMARY));
        check(AetherColors.relativeLuminance(primary) < 0.5
                        && alpha(primaryHighlight.getRGB()) == (int) Math.round(0.95 * 255),
                "dark primary fill resolves to light highlight");
        AetherButton primaryFocus = new AetherButton(theme, "聚焦", AetherButton.Variant.PRIMARY);
        Dimension primaryPref = primaryFocus.getPreferredSize();
        BufferedImage primaryBase = render(primaryFocus, primaryPref.width, primaryPref.height);
        primaryFocus.setShowFocusRing(true);
        BufferedImage primaryFocused = render(primaryFocus, primaryPref.width, primaryPref.height);
        check(countDiffComposite(primaryFocused, primaryBase, primaryHighlight, 40, 200) > 5,
                "primary filled button focus uses light onPrimary highlight");

        Color dangerHighlight = AetherPainter.focusHighlightColor(theme.color(ColorRole.DANGER),
                theme.color(ColorRole.ON_DANGER));
        check(AetherColors.relativeLuminance(theme.color(ColorRole.DANGER)) < 0.5
                        && alpha(dangerHighlight.getRGB()) == (int) Math.round(0.95 * 255),
                "dark danger fill resolves to light highlight");
        AetherButton dangerFocus = new AetherButton(theme, "聚焦", AetherButton.Variant.DANGER);
        BufferedImage dangerBase = render(dangerFocus, primaryPref.width, primaryPref.height);
        dangerFocus.setShowFocusRing(true);
        BufferedImage dangerFocused = render(dangerFocus, primaryPref.width, primaryPref.height);
        check(countDiffComposite(dangerFocused, dangerBase, dangerHighlight, 40, 200) > 5,
                "danger filled button focus uses light onDanger highlight");

        // Dark theme: light primary/danger fills get a dark translucent (~55%) highlight.
        AetherTheme darkTheme = theme.withThemeMode(ThemeMode.DARK);
        Color darkPrimaryFill = darkTheme.color(ColorRole.PRIMARY);
        Color darkPrimaryHighlight = AetherPainter.focusHighlightColor(darkPrimaryFill,
                darkTheme.color(ColorRole.ON_PRIMARY));
        check(AetherColors.relativeLuminance(darkPrimaryFill) >= 0.5
                        && alpha(darkPrimaryHighlight.getRGB()) == (int) Math.round(0.55 * 255),
                "light primary fill resolves to 55% dark highlight");
        AetherButton darkPrimary = new AetherButton(darkTheme, "聚焦", AetherButton.Variant.PRIMARY);
        BufferedImage darkPrimaryBase = render(darkPrimary, primaryPref.width, primaryPref.height);
        darkPrimary.setShowFocusRing(true);
        BufferedImage darkPrimaryFocused = render(darkPrimary, primaryPref.width, primaryPref.height);
        check(countDiffComposite(darkPrimaryFocused, darkPrimaryBase, darkPrimaryHighlight, 40, 200) > 5,
                "dark theme primary filled button focus uses dark translucent highlight");
        Color darkDangerFill = darkTheme.color(ColorRole.DANGER);
        Color darkDangerHighlight = AetherPainter.focusHighlightColor(darkDangerFill,
                darkTheme.color(ColorRole.ON_DANGER));
        AetherButton darkDanger = new AetherButton(darkTheme, "聚焦", AetherButton.Variant.DANGER);
        BufferedImage darkDangerBase = render(darkDanger, primaryPref.width, primaryPref.height);
        darkDanger.setShowFocusRing(true);
        BufferedImage darkDangerFocused = render(darkDanger, primaryPref.width, primaryPref.height);
        check(alpha(darkDangerHighlight.getRGB()) == (int) Math.round(0.55 * 255)
                        && countDiffComposite(darkDangerFocused, darkDangerBase, darkDangerHighlight, 40, 200) > 5,
                "dark theme danger filled button focus uses dark translucent highlight");

        AetherButton hcPrimaryButton = new AetherButton(highContrast, "主", AetherButton.Variant.PRIMARY);
        BufferedImage hcPrimaryBase = render(hcPrimaryButton, primaryPref.width, primaryPref.height);
        hcPrimaryButton.setShowFocusRing(true);
        BufferedImage hcPrimaryFocus = render(hcPrimaryButton, primaryPref.width, primaryPref.height);
        check(countDiffNear(hcPrimaryFocus, hcPrimaryBase, hcText, 12, 200) > 30,
                "high contrast filled button focus falls back to text outline");

        // Every palette/theme pair keeps the primary L on non-filled controls and adapts on fills.
        for (PaletteName paletteName : PaletteName.values()) {
            for (ThemeMode mode : ThemeMode.values()) {
                AetherTheme pair = AetherTheme.defaults()
                        .withPaletteName(paletteName).withThemeMode(mode);
                String pairKey = paletteName.key() + "/" + mode.key();
                AetherButton pairButton = new AetherButton(pair, "聚焦",
                        AetherButton.Variant.SECONDARY);
                Dimension pairPref = pairButton.getPreferredSize();
                BufferedImage pairBase = render(pairButton, pairPref.width, pairPref.height);
                pairButton.setShowFocusRing(true);
                BufferedImage pairFocus = render(pairButton, pairPref.width, pairPref.height);
                check(countDiffNear(pairFocus, pairBase, pair.color(ColorRole.PRIMARY), 30, 64) > 5,
                        "focus highlight uses palette primary in " + pairKey);

                Color pairPrimaryFill = pair.color(ColorRole.PRIMARY);
                Color pairDangerFill = pair.color(ColorRole.DANGER);
                Color pairPrimaryHl = AetherPainter.focusHighlightColor(pairPrimaryFill,
                        pair.color(ColorRole.ON_PRIMARY));
                Color pairDangerHl = AetherPainter.focusHighlightColor(pairDangerFill,
                        pair.color(ColorRole.ON_DANGER));
                boolean darkFill = AetherColors.relativeLuminance(pairPrimaryFill) < 0.5;
                int expectedAlpha = (int) Math.round((darkFill ? 0.95 : 0.55) * 255);
                check(alpha(pairPrimaryHl.getRGB()) == expectedAlpha
                                && alpha(pairDangerHl.getRGB()) == expectedAlpha,
                        "filled focus highlight alpha adapts to fill luminance in " + pairKey);

                AetherButton pairPrimary = new AetherButton(pair, "聚焦",
                        AetherButton.Variant.PRIMARY);
                BufferedImage pairPrimaryBase = render(pairPrimary, pairPref.width, pairPref.height);
                pairPrimary.setShowFocusRing(true);
                BufferedImage pairPrimaryFocus = render(pairPrimary, pairPref.width, pairPref.height);
                check(countDiffComposite(pairPrimaryFocus, pairPrimaryBase, pairPrimaryHl, 40, 200) > 5,
                        "primary filled focus uses contrast-adaptive highlight in " + pairKey);
                AetherButton pairDanger = new AetherButton(pair, "聚焦",
                        AetherButton.Variant.DANGER);
                BufferedImage pairDangerBase = render(pairDanger, pairPref.width, pairPref.height);
                pairDanger.setShowFocusRing(true);
                BufferedImage pairDangerFocus = render(pairDanger, pairPref.width, pairPref.height);
                check(countDiffComposite(pairDangerFocus, pairDangerBase, pairDangerHl, 40, 200) > 5,
                        "danger filled focus uses contrast-adaptive highlight in " + pairKey);

                AetherCheckbox pairCheck = new AetherCheckbox(pair, "选", true);
                pairCheck.setCheckProgress(1.0);
                BufferedImage pairCheckBase = render(pairCheck);
                pairCheck.setShowFocusRing(true);
                BufferedImage pairCheckFocus = render(pairCheck);
                check(countDiffComposite(pairCheckFocus, pairCheckBase, pairPrimaryHl, 40, 200) > 3,
                        "checked checkbox focus adapts to primary fill in " + pairKey);
                AetherSwitch pairSwitch = new AetherSwitch(pair, true);
                pairSwitch.setKnobProgress(1.0);
                BufferedImage pairSwitchBase = render(pairSwitch);
                pairSwitch.setShowFocusRing(true);
                BufferedImage pairSwitchFocus = render(pairSwitch);
                check(countDiffComposite(pairSwitchFocus, pairSwitchBase, pairPrimaryHl, 40, 200) > 3,
                        "on switch focus adapts to primary fill in " + pairKey);
            }
        }
    }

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

        // Focus highlight.
        sw.setShowFocusRing(false);
        sw.setKnobProgress(0.0);
        BufferedImage switchRestImg = render(sw, pref.width, pref.height);
        sw.setShowFocusRing(true);
        BufferedImage focusImg = render(sw, pref.width, pref.height);
        check(countDiffNear(focusImg, switchRestImg, theme.color(ColorRole.PRIMARY), 12, 64) > 5,
                "off switch focus highlight uses primary colour");
        sw.setShowFocusRing(false);
        sw.setKnobProgress(1.0);
        BufferedImage switchOnRestImg = render(sw, pref.width, pref.height);
        sw.setShowFocusRing(true);
        BufferedImage switchOnFocusImg = render(sw, pref.width, pref.height);
        Color switchHighlight = AetherPainter.focusHighlightColor(
                theme.color(ColorRole.PRIMARY), theme.color(ColorRole.ON_PRIMARY));
        check(countDiffComposite(switchOnFocusImg, switchOnRestImg, switchHighlight, 40, 200) > 3,
                "on switch focus highlight adapts to primary fill contrast");
        sw.setShowFocusRing(false);
        sw.setKnobProgress(0.0);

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

        // Focus highlight.
        field.setShowFocusRing(false);
        field.setEmphasisProgress(0.0);
        BufferedImage fieldRestImg = render(field);
        field.setShowFocusRing(true);
        field.setEmphasisProgress(0.0);
        BufferedImage focusImg = render(field);
        check(field.isFocusRingVisible(), "showFocusRing marks field focused");
        check(countDiffNear(focusImg, fieldRestImg, theme.color(ColorRole.PRIMARY), 12, 64) > 10,
                "text field focus highlight uses primary colour");
        field.setShowFocusRing(false);
        field.setEmphasisProgress(0.0);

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

        // Invalid state uses dangerSoft fill and danger focus highlight.
        AetherTextField invalid = new AetherTextField(theme, "出错");
        invalid.setInvalid(true);
        invalid.setEmphasisProgress(0.0);
        BufferedImage invalidRestImg = render(invalid);
        invalid.setShowFocusRing(true);
        invalid.setEmphasisProgress(0.0);
        BufferedImage invalidImg = render(invalid);
        ShapeSample invalidPoint = new ShapeSample(invalid.getPreferredSize());
        check(nearColor(invalidImg.getRGB(invalidPoint.rightInsideX, invalidPoint.centerY),
                theme.color(ColorRole.DANGER_SOFT), 45), "invalid field uses dangerSoft fill");
        check(countDiffNear(invalidImg, invalidRestImg, theme.color(ColorRole.DANGER), 20, 64) > 8,
                "invalid field focus highlight uses danger colour");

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

        // Focus highlight: checked fills primary with a contrast-adaptive L; unchecked keeps primary.
        checkbox.setShowFocusRing(false);
        checkbox.setCheckProgress(1.0);
        BufferedImage checkboxRestImg = render(checkbox);
        checkbox.setShowFocusRing(true);
        BufferedImage focusImg = render(checkbox);
        Color checkboxHighlight = AetherPainter.focusHighlightColor(
                theme.color(ColorRole.PRIMARY), theme.color(ColorRole.ON_PRIMARY));
        check(countDiffComposite(focusImg, checkboxRestImg, checkboxHighlight, 40, 200) > 3,
                "checked checkbox focus highlight adapts to primary fill contrast");
        checkbox.setShowFocusRing(false);
        checkbox.setCheckProgress(0.0);
        BufferedImage uncheckedRestImg = render(checkbox);
        checkbox.setShowFocusRing(true);
        BufferedImage uncheckedFocusImg = render(checkbox);
        check(countDiffNear(uncheckedFocusImg, uncheckedRestImg, theme.color(ColorRole.PRIMARY), 12, 64) > 5,
                "unchecked checkbox focus highlight keeps primary colour");
        checkbox.setShowFocusRing(false);
        checkbox.setCheckProgress(1.0);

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
        BufferedImage radioRestImg = render(radioFocus);
        radioFocus.setShowFocusRing(true);
        BufferedImage radioFocusImg = render(radioFocus);
        check(countDiffNear(radioFocusImg, radioRestImg, theme.color(ColorRole.PRIMARY), 12, 64) > 5,
                "unselected radio focus highlight uses primary colour");
        AetherRadio radioSelectedFocus = new AetherRadio(theme, "已选焦点", true);
        radioSelectedFocus.setSelectionProgress(1.0);
        BufferedImage radioSelectedRestImg = render(radioSelectedFocus);
        radioSelectedFocus.setShowFocusRing(true);
        BufferedImage radioSelectedFocusImg = render(radioSelectedFocus);
        Color radioHighlight = AetherPainter.focusHighlightColor(
                theme.color(ColorRole.PRIMARY), theme.color(ColorRole.ON_PRIMARY));
        check(countDiffComposite(radioSelectedFocusImg, radioSelectedRestImg, radioHighlight, 40, 200) > 3,
                "selected radio focus highlight adapts to primary fill contrast");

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
        focusSlider.setValueImmediate(50);
        BufferedImage sliderRestImg = render(focusSlider, pref.width, pref.height);
        focusSlider.setShowFocusRing(true);
        BufferedImage focusImg = render(focusSlider, pref.width, pref.height);
        check(countDiffNear(focusImg, sliderRestImg, theme.color(ColorRole.PRIMARY), 12, 64) > 10,
                "slider focus highlight uses primary colour");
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
        focusTabs.setSelectionProgress(1.0);
        BufferedImage tabsRestImg = render(focusTabs);
        focusTabs.setShowFocusRing(true);
        BufferedImage focusImg = render(focusTabs);
        check(countDiffNear(focusImg, tabsRestImg, theme.color(ColorRole.PRIMARY), 12, 64) > 10,
                "tabs focus highlight uses primary colour");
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
        squareTabs.setContainerModeOverride(ContainerMode.ON);
        squareTabs.setRadiusModeOverride(RadiusMode.NONE);
        check(squareTabs.effectiveRadius(RadiusShape.CONTROL) == 0, "tabs radius none override");
        BufferedImage squareTabsImg = render(squareTabs);
        check(countNear(squareTabsImg, theme.color(ColorRole.SURFACE), 35, 180) > 10,
                "square tabs render surface");
        AetherTabs glassTabs = new AetherTabs(theme.withBackdropBlurAvailable(true));
        glassTabs.addTab("玻璃");
        glassTabs.setContainerModeOverride(ContainerMode.ON);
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


    // ------------------------------------------------------------------ rendering: text area

    private static void verifyTextArea() {
        AetherTheme theme = AetherTheme.defaults();
        AetherTextArea area = new AetherTextArea(theme, "写下备注");
        Dimension pref = area.getPreferredSize();
        int minHeight = (int) Math.round(theme.density().controlHeight() * 2.5)
                + AetherPainter.CONTROL_CHROME * 2;
        check(pref.height == minHeight, "text area height follows control height x2.5 + chrome");
        check(area.textArea().isFocusable(), "text area inner editor is focusable");
        check(area.textArea().getAccessibleContext().getAccessibleName().equals("写下备注"),
                "text area accessible name follows placeholder");
        check(area.effectiveRadius(RadiusShape.CONTROL) == 12, "text area default control radius 12");
        check(area.textArea().getLineWrap() && area.textArea().getWrapStyleWord(),
                "text area wraps lines");
        check(area.scrollPane().getVerticalScrollBar().getUnitIncrement()
                        == Typography.Role.CONTROL.lineHeight(),
                "text area scroll unit follows line height");
        check(!area.scrollPane().isOpaque() && !area.textArea().isOpaque(),
                "text area editor and scroll pane are transparent");

        BufferedImage placeholderImg = render(area);
        check(nonEmpty(placeholderImg), "text area renders non-empty");
        check(countNear(placeholderImg, theme.color(ColorRole.MUTED), 40, 120) > 3,
                "empty text area draws muted placeholder");
        check(!containsOpaqueColor(placeholderImg, theme.color(ColorRole.BORDER)),
                "text area draws no border");

        area.setText("第一行\n第二行");
        check(area.text().equals("第一行\n第二行"), "text area exposes multi-line text");
        BufferedImage textImg = render(area);
        check(diffPixels(placeholderImg, textImg) > 20, "text replaces placeholder");
        check(countNear(textImg, theme.color(ColorRole.TEXT), 55, 120) > 6,
                "text area renders entered text in text colour");

        area.setShowFocusRing(false);
        area.setEmphasisProgress(0.0);
        BufferedImage areaRestImg = render(area);
        area.setShowFocusRing(true);
        area.setEmphasisProgress(0.0);
        check(area.isFocusRingVisible(), "showFocusRing marks text area focused");
        BufferedImage focusImg = render(area);
        check(countDiffNear(focusImg, areaRestImg, theme.color(ColorRole.PRIMARY), 12, 64) > 10,
                "text area focus highlight uses primary colour");
        area.setShowFocusRing(false);
        area.setEmphasisProgress(0.0);

        AetherTextArea invalid = new AetherTextArea(theme, "出错");
        invalid.setInvalid(true);
        invalid.setEmphasisProgress(0.0);
        BufferedImage invalidAreaRestImg = render(invalid);
        invalid.setShowFocusRing(true);
        invalid.setEmphasisProgress(0.0);
        BufferedImage invalidImg = render(invalid);
        ShapeSample invalidPoint = new ShapeSample(invalid.getPreferredSize());
        check(nearColor(invalidImg.getRGB(invalidPoint.rightInsideX, invalidPoint.centerY),
                theme.color(ColorRole.DANGER_SOFT), 45), "invalid text area uses dangerSoft fill");
        check(countDiffNear(invalidImg, invalidAreaRestImg, theme.color(ColorRole.DANGER), 20, 64) > 8,
                "invalid text area focus highlight uses danger colour");

        AetherTextArea hovering = new AetherTextArea(theme, "悬停");
        check(close(hovering.emphasisProgress(), 0.0), "text area starts at zero emphasis");
        hovering.dispatchEvent(new MouseEvent(hovering, MouseEvent.MOUSE_ENTERED,
                System.currentTimeMillis(), 0, 10, 10, 0, false));
        check(hovering.isAnimating(), "text area hover starts emphasis transition");
        boolean hoverDone = waitUntil(() -> !hovering.isAnimating()
                && Math.abs(hovering.emphasisProgress() - 0.5) < 1e-3, 1500);
        check(hoverDone, "text area hover emphasis reaches 0.5");
        BufferedImage hoverImg = render(hovering);
        check(diffPixels(placeholderImg, hoverImg) > 20, "text area hover changes render");
        hovering.dispatchEvent(new MouseEvent(hovering, MouseEvent.MOUSE_EXITED,
                System.currentTimeMillis(), 0, 10, 10, 0, false));
        boolean restDone = waitUntil(() -> !hovering.isAnimating()
                && hovering.emphasisProgress() <= 1e-3, 1500);
        check(restDone, "text area emphasis returns to rest after exit");
        hovering.setEmphasisProgress(0.75);
        check(close(hovering.emphasisProgress(), 0.75),
                "text area emphasis can be set deterministically");

        area.setEditable(false);
        check(!area.isEditable() && !area.textArea().isEditable(),
                "setEditable toggles text area editing");
        area.setEditable(true);
        AetherTextArea disabled = new AetherTextArea(theme, "禁用");
        disabled.setEnabled(false);
        check(!disabled.textArea().isEnabled(), "disabled text area disables editor");
        BufferedImage disabledImg = render(disabled);
        check(maxAlpha(disabledImg) > 50 && maxAlpha(disabledImg) <= 150,
                "disabled text area rendered at reduced alpha (" + maxAlpha(disabledImg) + ")");

        AetherTextArea square = new AetherTextArea(theme, "圆角");
        square.setRadiusModeOverride(RadiusMode.NONE);
        check(square.effectiveRadius(RadiusShape.CONTROL) == 0, "text area radius none override");
        BufferedImage roundedImg = render(area, pref.width, pref.height);
        BufferedImage squareImg = render(square, pref.width, pref.height);
        int bx = AetherPainter.CONTROL_CHROME;
        int by = AetherPainter.CONTROL_CHROME;
        check(alpha(squareImg.getRGB(bx + 2, by + 2)) > alpha(roundedImg.getRGB(bx + 2, by + 2)),
                "text area radius none fills more of the corner than default");

        for (Density density : Density.values()) {
            AetherTextArea themed = new AetherTextArea(theme.withDensity(density), "密度");
            int expected = (int) Math.round(density.controlHeight() * 2.5)
                    + AetherPainter.CONTROL_CHROME * 2;
            check(themed.getPreferredSize().height == expected,
                    "text area height for density " + density.key());
        }

        AetherTextArea glass = new AetherTextArea(theme.withBackdropBlurAvailable(true), "玻璃");
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        BufferedImage glassImg = render(glass);
        check(glass.resolveSurfaceStyle().translucent(), "text area resolves translucent surface");
        check(alpha(glassImg.getRGB(invalidPoint.rightInsideX, invalidPoint.centerY)) < 255,
                "translucent text area surface has alpha");
    }

    // ------------------------------------------------------------------ rendering: select

    private static void verifySelect() {
        AetherTheme theme = AetherTheme.defaults();
        AetherSelect select = new AetherSelect(theme, "选择提示音");
        check(select.addOption("风铃") == 0, "first select option index 0");
        check(select.addOption("海浪") == 1, "second select option index 1");
        check(select.addOption("静音", false) == 2, "third select option index 2 disabled");
        check(select.optionCount() == 3 && select.isOptionEnabled(0) && !select.isOptionEnabled(2),
                "select option metadata");
        check(select.selectedIndex() == -1 && select.selectedValue().isEmpty(),
                "select starts with placeholder");
        Dimension pref = select.getPreferredSize();
        check(pref.height == theme.density().controlHeight() + AetherPainter.CONTROL_CHROME * 2,
                "select height follows density");
        check(select.isFocusable(), "select is focusable");
        check(select.getAccessibleContext().getAccessibleName().equals("选择提示音"),
                "select accessible name follows placeholder");
        check(select.effectiveRadius(RadiusShape.CONTROL) == 12, "select default control radius 12");

        BufferedImage closedImg = render(select);
        check(nonEmpty(closedImg), "select renders non-empty");
        check(countNear(closedImg, theme.color(ColorRole.MUTED), 40, 120) > 3,
                "empty select draws muted placeholder");
        check(!containsOpaqueColor(closedImg, theme.color(ColorRole.BORDER)),
                "select draws no border");

        select.setEmphasisProgress(0.0);
        BufferedImage selectRestImg = render(select);
        select.setShowFocusRing(true);
        select.setEmphasisProgress(0.0);
        check(select.isFocusRingVisible(), "showFocusRing marks select focused");
        BufferedImage focusImg = render(select);
        check(countDiffNear(focusImg, selectRestImg, theme.color(ColorRole.PRIMARY), 12, 64) > 10,
                "select focus highlight uses primary colour");
        select.setShowFocusRing(false);
        select.setEmphasisProgress(0.0);

        AetherSelect hovering = new AetherSelect(theme, "悬停");
        hovering.addOption("甲");
        hovering.dispatchEvent(new MouseEvent(hovering, MouseEvent.MOUSE_ENTERED,
                System.currentTimeMillis(), 0, 10, 10, 0, false));
        check(hovering.isAnimating(), "select hover starts emphasis transition");
        boolean hoverDone = waitUntil(() -> !hovering.isAnimating()
                && Math.abs(hovering.emphasisProgress() - 0.5) < 1e-3, 1500);
        check(hoverDone, "select hover emphasis reaches 0.5");
        hovering.setEmphasisProgress(0.75);
        check(close(hovering.emphasisProgress(), 0.75), "select emphasis can be set deterministically");

        select.setOpenImmediate(true);
        check(select.isOpen() && close(select.openProgress(), 1.0), "setOpenImmediate opens dropdown");
        JComponent dropdown = select.dropdownComponent();
        Dimension menuPref = dropdown.getPreferredSize();
        check(menuPref.width >= AetherSelect.MENU_MIN_WIDTH + AetherPainter.CONTROL_CHROME * 2,
                "dropdown width respects Web menu min-width");
        BufferedImage menuImg = render(dropdown, menuPref.width, menuPref.height);
        check(nonEmpty(menuImg), "dropdown renders non-empty");
        check(countNearOpaque(menuImg, theme.color(ColorRole.TEXT), 55) > 6,
                "dropdown renders option text");
        select.setOpenImmediate(false);
        check(!select.isOpen() && close(select.openProgress(), 0.0), "setOpenImmediate closes dropdown");

        AetherSelect animated = new AetherSelect(theme, "动画");
        animated.addOption("一");
        animated.addOption("二");
        animated.setOpen(true);
        check(animated.isOpen() && animated.isAnimating(), "opening select animates");
        boolean openDone = waitUntil(() -> !animated.isAnimating()
                && animated.openProgress() >= 0.999, 1500);
        check(openDone, "select open transition completes");
        animated.setOpen(false);
        check(!animated.isOpen(), "closing select updates state immediately");
        boolean closeDone = waitUntil(() -> !animated.isAnimating()
                && animated.openProgress() <= 1e-3, 1500);
        check(closeDone, "select close transition returns to closed state");

        AetherTheme reducedTheme = theme.withReducedMotion(true);
        AetherSelect reduced = new AetherSelect(reducedTheme, "键盘");
        reduced.addOption("甲");
        reduced.addOption("乙");
        reduced.addOption("丙", false);
        reduced.addOption("丁");
        AtomicInteger selectChanges = new AtomicInteger();
        reduced.addChangeListener(e -> selectChanges.incrementAndGet());
        reduced.getActionMap().get("aether-toggle").actionPerformed(null);
        check(reduced.isOpen() && reduced.openProgress() == 1.0 && !reduced.isAnimating(),
                "keyboard toggle opens select immediately with reduced motion");
        check(reduced.highlightedIndex() == 0, "opening select highlights first enabled option");
        reduced.getActionMap().get("aether-next").actionPerformed(null);
        check(reduced.highlightedIndex() == 1, "keyboard down moves select highlight");
        reduced.getActionMap().get("aether-next").actionPerformed(null);
        check(reduced.highlightedIndex() == 3, "keyboard skips disabled select option");
        reduced.getActionMap().get("aether-prev").actionPerformed(null);
        check(reduced.highlightedIndex() == 1, "keyboard up moves select highlight back");
        reduced.getActionMap().get("aether-first").actionPerformed(null);
        check(reduced.highlightedIndex() == 0, "keyboard Home jumps to first enabled option");
        reduced.getActionMap().get("aether-last").actionPerformed(null);
        check(reduced.highlightedIndex() == 3, "keyboard End jumps to last enabled option");
        reduced.getActionMap().get("aether-commit").actionPerformed(null);
        check(reduced.selectedIndex() == 3 && reduced.selectedValue().equals("丁")
                && !reduced.isOpen(), "keyboard commit selects option and closes");
        check(selectChanges.get() == 1, "select fires one change listener on selection");
        check(reduced.getAccessibleContext().getAccessibleDescription().equals("丁"),
                "select accessible description follows selection");
        reduced.setSelectedIndex(1);
        check(selectChanges.get() == 2 && reduced.selectedValue().equals("乙"),
                "setSelectedIndex updates value");
        reduced.setSelectedIndex(1);
        check(selectChanges.get() == 2, "selecting same option does not fire change");
        reduced.getActionMap().get("aether-toggle").actionPerformed(null);
        check(reduced.isOpen() && reduced.highlightedIndex() == 1,
                "reopen highlights selected option");
        reduced.getActionMap().get("aether-prev").actionPerformed(null);
        check(reduced.highlightedIndex() == 0, "keyboard prev moves from selected");
        reduced.getActionMap().get("aether-prev").actionPerformed(null);
        check(reduced.highlightedIndex() == 3, "keyboard navigation wraps around");
        reduced.getActionMap().get("aether-close").actionPerformed(null);
        check(!reduced.isOpen() && reduced.selectedIndex() == 1,
                "Escape closes select without changing value");
        reduced.clearSelection();
        check(reduced.selectedIndex() == -1 && reduced.selectedValue().isEmpty(),
                "clearSelection restores placeholder");

        AetherSelect mouse = new AetherSelect(reducedTheme, "鼠标");
        mouse.addOption("甲");
        mouse.addOption("乙");
        mouse.addOption("丙", false);
        Dimension mousePref = mouse.getPreferredSize();
        mouse.setSize(mousePref);
        int mouseX = mousePref.width / 2;
        int mouseY = mousePref.height / 2;
        mouse.dispatchEvent(new MouseEvent(mouse, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, mouseX, mouseY, 1,
                false, MouseEvent.BUTTON1));
        mouse.dispatchEvent(new MouseEvent(mouse, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, mouseX, mouseY, 1, false, MouseEvent.BUTTON1));
        check(mouse.isOpen(), "mouse click opens select");
        JComponent mouseMenu = mouse.dropdownComponent();
        Dimension mouseMenuPref = mouseMenu.getPreferredSize();
        mouseMenu.setSize(mouseMenuPref);
        int rowLeft = AetherPainter.CONTROL_CHROME + 20;
        int disabledRowY = AetherPainter.CONTROL_CHROME + AetherSelect.MENU_PADDING
                + AetherSelect.ROW_HEIGHT * 2 + AetherSelect.ROW_HEIGHT / 2;
        mouseMenu.dispatchEvent(new MouseEvent(mouseMenu, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, rowLeft, disabledRowY,
                1, false, MouseEvent.BUTTON1));
        mouseMenu.dispatchEvent(new MouseEvent(mouseMenu, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, rowLeft, disabledRowY, 1, false, MouseEvent.BUTTON1));
        check(mouse.selectedIndex() == -1 && mouse.isOpen(),
                "mouse click on disabled option does not select");
        int optionRowY = AetherPainter.CONTROL_CHROME + AetherSelect.MENU_PADDING
                + AetherSelect.ROW_HEIGHT + AetherSelect.ROW_HEIGHT / 2;
        mouseMenu.dispatchEvent(new MouseEvent(mouseMenu, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, rowLeft, optionRowY,
                1, false, MouseEvent.BUTTON1));
        mouseMenu.dispatchEvent(new MouseEvent(mouseMenu, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, rowLeft, optionRowY, 1, false, MouseEvent.BUTTON1));
        check(mouse.selectedIndex() == 1 && !mouse.isOpen(),
                "mouse click selects option and closes");

        AetherSelect disabled = new AetherSelect(reducedTheme, "禁用");
        disabled.addOption("甲");
        disabled.setEnabled(false);
        BufferedImage disabledImg = render(disabled);
        check(maxAlpha(disabledImg) > 50 && maxAlpha(disabledImg) <= 150,
                "disabled select rendered at reduced alpha (" + maxAlpha(disabledImg) + ")");
        disabled.getActionMap().get("aether-toggle").actionPerformed(null);
        check(!disabled.isOpen(), "disabled select ignores keyboard open");
        Dimension disabledPref = disabled.getPreferredSize();
        disabled.setSize(disabledPref);
        disabled.dispatchEvent(new MouseEvent(disabled, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK,
                disabledPref.width / 2, disabledPref.height / 2, 1, false, MouseEvent.BUTTON1));
        disabled.dispatchEvent(new MouseEvent(disabled, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, disabledPref.width / 2, disabledPref.height / 2,
                1, false, MouseEvent.BUTTON1));
        check(!disabled.isOpen(), "disabled select ignores mouse open");

        AetherSelect square = new AetherSelect(theme, "圆角");
        square.addOption("甲");
        square.setRadiusModeOverride(RadiusMode.NONE);
        check(square.effectiveRadius(RadiusShape.CONTROL) == 0, "select radius none override");
        BufferedImage roundedImg = render(select, pref.width, pref.height);
        BufferedImage squareImg = render(square, pref.width, pref.height);
        check(alpha(squareImg.getRGB(AetherPainter.CONTROL_CHROME + 2,
                        AetherPainter.CONTROL_CHROME + 2))
                        > alpha(roundedImg.getRGB(AetherPainter.CONTROL_CHROME + 2,
                        AetherPainter.CONTROL_CHROME + 2)),
                "select radius none fills more of the corner than default");

        AetherSelect glass = new AetherSelect(theme.withBackdropBlurAvailable(true), "玻璃");
        glass.addOption("甲");
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        glass.setTransparencyOverride(TransparencyLevel.FROSTED);
        BufferedImage glassImg = render(glass);
        check(glass.resolveSurfaceStyle().translucent(), "select resolves translucent surface");
        check(glass.effectiveTransparency() == TransparencyLevel.FROSTED,
                "select local transparency override applies");
        ShapeSample glassPoint = new ShapeSample(glass.getPreferredSize());
        check(alpha(glassImg.getRGB(glassPoint.rightInsideX, glassPoint.centerY)) < 255,
                "translucent select surface has alpha");
        glass.setOpenImmediate(true);
        JComponent glassMenu = glass.dropdownComponent();
        Dimension glassMenuPref = glassMenu.getPreferredSize();
        BufferedImage glassMenuImg = render(glassMenu, glassMenuPref.width, glassMenuPref.height);
        check(nonEmpty(glassMenuImg), "translucent select dropdown renders");

        for (Density density : Density.values()) {
            AetherSelect themed = new AetherSelect(theme.withDensity(density), "密度");
            check(themed.getPreferredSize().height
                            == density.controlHeight() + AetherPainter.CONTROL_CHROME * 2,
                    "select height for density " + density.key());
        }
        AetherSelect themedSelect = new AetherSelect(theme, "主题");
        themedSelect.addOption("甲");
        AetherTheme dark = theme.withThemeMode(ThemeMode.DARK);
        Aether.applyTheme(themedSelect, dark);
        check(themedSelect.theme().equals(dark), "Aether.applyTheme updates select");
    }

    // ------------------------------------------------------------------ rendering: dialog

    private static void verifyDialog() {
        AetherTheme theme = AetherTheme.defaults();
        AetherDialog dialog = new AetherDialog(theme, "专注时长", "只统计已完成的轮次。");
        AetherButton cancel = new AetherButton(theme, "取消", AetherButton.Variant.SECONDARY);
        AetherButton confirm = new AetherButton(theme, "保存", AetherButton.Variant.PRIMARY);
        AtomicInteger opened = new AtomicInteger();
        AtomicInteger closed = new AtomicInteger();
        dialog.addDialogListener(new AetherDialog.DialogListener() {
            @Override
            public void dialogOpened(AetherDialog d) {
                opened.incrementAndGet();
            }

            @Override
            public void dialogClosed(AetherDialog d) {
                closed.incrementAndGet();
            }
        });
        dialog.addAction(cancel);
        dialog.addAction(confirm);
        check(dialog.isFocusable(), "dialog is focusable");
        check(dialog.actionCount() == 2, "dialog tracks actions");
        check(dialog.getAccessibleContext().getAccessibleName().equals("专注时长"),
                "dialog accessible name is title");
        check(dialog.effectiveRadius(RadiusShape.PANEL) == 24, "dialog default panel radius 24");
        check(close(dialog.backdropOpacity(), 0.42), "dialog default backdrop follows mica 0.42");
        dialog.setBackdrop(AetherDialog.Backdrop.SUBTLE);
        check(close(dialog.backdropOpacity(), 0.24), "dialog subtle backdrop 0.24");
        dialog.setBackdrop(AetherDialog.Backdrop.STRONG);
        check(close(dialog.backdropOpacity(), 0.62), "dialog strong backdrop 0.62");
        dialog.setBackdrop(AetherDialog.Backdrop.NONE);
        check(close(dialog.backdropOpacity(), 0.0), "dialog none backdrop disables scrim");
        dialog.setBackdrop(AetherDialog.Backdrop.DEFAULT);
        check(close(dialog.backdropOpacity(), 0.42), "dialog default backdrop restored");
        dialog.setTransparencyOverride(TransparencyLevel.FROSTED);
        check(close(dialog.backdropOpacity(), 0.34),
                "dialog default backdrop follows local transparency override");
        dialog.setBackdrop(AetherDialog.Backdrop.NONE);
        check(close(dialog.backdropOpacity(), 0.0),
                "dialog none backdrop overrides transparency level");
        dialog.setBackdrop(AetherDialog.Backdrop.DEFAULT);
        dialog.setTransparencyOverride(null);
        dialog.setBackdropOpacity(0.5);
        check(close(dialog.backdropOpacity(), 0.5), "dialog explicit backdrop opacity");
        dialog.setBackdropOpacity(1.5);
        check(close(dialog.backdropOpacity(), 1.0), "dialog backdrop opacity clamps high");
        dialog.setBackdropOpacity(-0.5);
        check(close(dialog.backdropOpacity(), 0.0), "dialog backdrop opacity clamps low");
        dialog.setBackdropOpacity(0.5);

        Dimension pref = dialog.getPreferredSize();
        check(pref.width == 520 + Tokens.SPACING[3] * 2, "dialog preferred width 520 + margins");
        check(pref.height > 100, "dialog preferred height fits content");

        BufferedImage closedImg = render(dialog, 640, 480);
        check(maxAlpha(closedImg) == 0, "closed dialog paints nothing");

        dialog.setOpenImmediate(true);
        check(dialog.isOpen() && close(dialog.transitionProgress(), 1.0),
                "setOpenImmediate opens dialog");
        BufferedImage openImg = render(dialog, 640, 480);
        check(nonEmpty(openImg), "open dialog renders non-empty");
        Rectangle card = dialog.cardBounds();
        check(card.width <= 520 && card.width > 0, "dialog card width capped at 520");
        check(Math.abs(card.x + card.width / 2 - 320) <= 1, "dialog card centered horizontally");
        check(Math.abs(card.y + card.height / 2 - 240) <= 1, "dialog card centered vertically");
        int cornerAlpha = alpha(openImg.getRGB(2, 2));
        check(cornerAlpha >= 120 && cornerAlpha <= 136,
                "dialog backdrop alpha follows configured 0.5 (" + cornerAlpha + ")");
        check(nearColor(openImg.getRGB(2, 2), new Color(0x11152D), 12),
                "dialog backdrop uses modal backdrop ink");
        check(nearColor(openImg.getRGB(card.x + card.width - 12, card.y + 12),
                theme.color(ColorRole.SURFACE), 45), "dialog card uses surface fill");
        check(countNearOpaque(openImg, theme.color(ColorRole.TEXT), 55) > 6,
                "dialog draws title and message text");
        check(cancel.getWidth() > 0 && confirm.getWidth() > 0,
                "dialog lays out action components");
        check(card.contains(cancel.getBounds()) && card.contains(confirm.getBounds()),
                "dialog actions stay inside card");
        check(opened.get() == 1, "dialog fires opened listener");
        dialog.setShowFocusRing(true);
        check(dialog.isFocusRingVisible(), "dialog showFocusRing marks focus highlight visible");
        BufferedImage dialogFocusImg = render(dialog, 640, 480);
        check(countDiffNear(dialogFocusImg, openImg, theme.color(ColorRole.PRIMARY), 30, 64) > 5,
                "dialog focus highlight draws primary L on card");
        dialog.setShowFocusRing(false);

        int pad = theme.density().cardPadding();
        int closeCenterX = card.x + card.width - pad - Tokens.SPACING[4] / 2;
        int closeCenterY = card.y + pad + Tokens.SPACING[4] / 2;
        dialog.dispatchEvent(new MouseEvent(dialog, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, closeCenterX,
                closeCenterY, 1, false, MouseEvent.BUTTON1));
        dialog.dispatchEvent(new MouseEvent(dialog, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, closeCenterX, closeCenterY, 1, false,
                MouseEvent.BUTTON1));
        check(dialog.isClosing() && dialog.isAnimating(), "close button starts close transition");
        boolean closedDone = waitUntil(() -> !dialog.isOpen() && !dialog.isAnimating(), 1500);
        check(closedDone, "dialog close transition completes");
        check(opened.get() == 1 && closed.get() == 1, "dialog fires open and close listeners once");
        BufferedImage afterCloseImg = render(dialog, 640, 480);
        check(maxAlpha(afterCloseImg) == 0, "closed dialog hides content and backdrop");

        AetherTheme reducedTheme = theme.withReducedMotion(true);
        AetherDialog scrimless = new AetherDialog(reducedTheme, "预览");
        scrimless.setBackdrop(AetherDialog.Backdrop.NONE);
        scrimless.setOpenImmediate(true);
        check(close(scrimless.backdropOpacity(), 0.0), "scrimless dialog backdrop 0");
        BufferedImage scrimlessImg = render(scrimless, 640, 480);
        Rectangle scrimlessCard = scrimless.cardBounds();
        check(alpha(scrimlessImg.getRGB(2, 2)) == 0, "none backdrop leaves outside transparent");
        check(nonEmpty(scrimlessImg), "none backdrop still paints dialog card");
        check(nearColor(scrimlessImg.getRGB(scrimlessCard.x + 20,
                        scrimlessCard.y + scrimlessCard.height - 20),
                theme.color(ColorRole.SURFACE), 45), "scrimless card still uses surface fill");
        int shadowX = scrimlessCard.x + scrimlessCard.width / 2;
        int shadowY = scrimlessCard.y + scrimlessCard.height + 6;
        check(alpha(scrimlessImg.getRGB(shadowX, shadowY)) > 0, "dialog card casts soft shadow");

        int insideX = scrimlessCard.x + 6;
        int insideY = scrimlessCard.y + 6;
        scrimless.dispatchEvent(new MouseEvent(scrimless, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, insideX, insideY, 1,
                false, MouseEvent.BUTTON1));
        scrimless.dispatchEvent(new MouseEvent(scrimless, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, insideX, insideY, 1, false, MouseEvent.BUTTON1));
        check(scrimless.isOpen(), "clicking inside dialog card does not dismiss");
        scrimless.dispatchEvent(new MouseEvent(scrimless, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, 5, 5, 1, false,
                MouseEvent.BUTTON1));
        scrimless.dispatchEvent(new MouseEvent(scrimless, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, 5, 5, 1, false, MouseEvent.BUTTON1));
        check(!scrimless.isOpen(), "clicking backdrop dismisses dialog");

        AetherDialog noBackdropDismiss = new AetherDialog(reducedTheme, "不遮罩关闭");
        noBackdropDismiss.setDismissOnBackdrop(false);
        noBackdropDismiss.setOpenImmediate(true);
        noBackdropDismiss.dispatchEvent(new MouseEvent(noBackdropDismiss, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, 5, 5, 1, false,
                MouseEvent.BUTTON1));
        noBackdropDismiss.dispatchEvent(new MouseEvent(noBackdropDismiss, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, 5, 5, 1, false, MouseEvent.BUTTON1));
        check(noBackdropDismiss.isOpen(), "dismissOnBackdrop false keeps dialog open");
        noBackdropDismiss.getActionMap().get("aether-close").actionPerformed(null);
        check(!noBackdropDismiss.isOpen(), "Escape action closes dialog immediately with reduced motion");

        AetherDialog noEscape = new AetherDialog(reducedTheme, "Escape 禁用");
        noEscape.setDismissOnEscape(false);
        noEscape.setOpenImmediate(true);
        noEscape.getActionMap().get("aether-close").actionPerformed(null);
        check(noEscape.isOpen(), "dismissOnEscape false ignores Escape");
        noEscape.close();
        check(!noEscape.isOpen(), "programmatic close works with reduced motion");

        AetherDialog contentDialog = new AetherDialog(reducedTheme, "内容");
        AetherLabel contentLabel = new AetherLabel(reducedTheme, "内容区组件");
        contentDialog.setContent(contentLabel);
        contentDialog.setOpenImmediate(true);
        render(contentDialog, 640, 480);
        check(contentLabel.isVisible() && contentLabel.getWidth() > 0,
                "dialog content is laid out and visible");
        check(contentDialog.cardBounds().contains(contentLabel.getBounds()),
                "dialog content stays inside card");
        contentDialog.close();
        check(!contentDialog.isOpen() && !contentLabel.isVisible(),
                "closing dialog hides content child");

        AetherDialog anim = new AetherDialog(theme, "动画", "过渡");
        anim.open();
        check(anim.isOpen() && anim.isAnimating(), "open dialog animates by default");
        boolean animDone = waitUntil(() -> !anim.isAnimating()
                && anim.transitionProgress() >= 0.999, 1500);
        check(animDone, "dialog open transition completes");
        BufferedImage animEnd = render(anim, 640, 480);
        anim.setTransitionProgress(0.5);
        BufferedImage animMid = render(anim, 640, 480);
        check(diffPixels(animEnd, animMid) > 50, "mid dialog transition differs from open state");
        anim.setTransitionProgress(0.0);
        BufferedImage animStart = render(anim, 640, 480);
        check(nonEmpty(animStart), "dialog start frame still paints card");
        anim.setTransitionProgress(0.5);
        anim.close();
        check(anim.isClosing() && anim.isAnimating(), "close dialog animates by default");
        boolean animClosed = waitUntil(() -> !anim.isOpen() && !anim.isAnimating(), 1500);
        check(animClosed && close(anim.transitionProgress(), 0.0),
                "dialog close transition completes");

        AetherDialog square = new AetherDialog(reducedTheme, "圆角");
        square.setBackdrop(AetherDialog.Backdrop.NONE);
        square.setRadiusModeOverride(RadiusMode.NONE);
        square.setOpenImmediate(true);
        BufferedImage squareImg = render(square, 640, 480);
        Rectangle squareCard = square.cardBounds();
        AetherDialog rounded = new AetherDialog(reducedTheme, "圆角");
        rounded.setBackdrop(AetherDialog.Backdrop.NONE);
        rounded.setOpenImmediate(true);
        BufferedImage roundedImg = render(rounded, 640, 480);
        Rectangle roundedCard = rounded.cardBounds();
        check(square.effectiveRadius(RadiusShape.PANEL) == 0, "dialog radius none override");
        check(nearColor(squareImg.getRGB(squareCard.x + 1, squareCard.y + 1),
                theme.color(ColorRole.SURFACE), 45), "dialog radius none keeps card corner filled");
        check(!nearColor(roundedImg.getRGB(roundedCard.x + 1, roundedCard.y + 1),
                theme.color(ColorRole.SURFACE), 45), "dialog rounded corner is not surface");

        AetherTheme glassTheme = theme.withBackdropBlurAvailable(true).withReducedMotion(true);
        AetherDialog glass = new AetherDialog(glassTheme, "玻璃");
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        glass.setBackdrop(AetherDialog.Backdrop.NONE);
        glass.setOpenImmediate(true);
        BufferedImage glassImg = render(glass, 640, 480);
        Rectangle glassCard = glass.cardBounds();
        check(glass.resolveSurfaceStyle().translucent(), "dialog resolves translucent surface");
        check(alpha(glassImg.getRGB(glassCard.x + glassCard.width - 20,
                glassCard.y + glassCard.height - 20)) < 255,
                "translucent dialog surface has alpha");
    }

    // ------------------------------------------------------------------ rendering: toasts

    private static void verifyToasts() {
        AetherTheme theme = AetherTheme.defaults();
        AetherToast toast = new AetherToast(theme, "偏好已保存", AetherToast.Tone.SUCCESS);
        Dimension pref = toast.getPreferredSize();
        check(pref.width >= Tokens.SPACING[6] * 8 + AetherPainter.CONTROL_CHROME * 2,
                "toast preferred width respects Web 384px");
        check(pref.height >= Tokens.SPACING[6] + AetherPainter.CONTROL_CHROME * 2,
                "toast keeps minimum 48px surface height");
        check(toast.effectiveRadius(RadiusShape.CONTROL) == 12, "toast default control radius 12");
        check(toast.duration() == 4000, "toast default duration 4000ms");
        check(toast.getAccessibleContext().getAccessibleName().equals("偏好已保存"),
                "toast accessible name is message");
        check(toast.getAccessibleContext().getAccessibleDescription().equals("Aether success toast"),
                "toast accessible description follows tone");
        check(!toast.isActive(), "toast starts hidden");
        BufferedImage hiddenImg = render(toast);
        check(maxAlpha(hiddenImg) == 0, "hidden toast paints nothing");

        toast.showImmediate();
        check(toast.isActive() && close(toast.transitionProgress(), 1.0),
                "showImmediate shows toast");
        BufferedImage successImg = render(toast);
        check(nonEmpty(successImg), "toast renders non-empty");
        check(nearColor(successImg.getRGB(new ShapeSample(pref).rightInsideX, pref.height / 2),
                theme.color(ColorRole.SUCCESS_SOFT), 45), "success toast uses successSoft fill");
        check(countNearOpaque(successImg, theme.color(ColorRole.SUCCESS), 55) > 10,
                "success toast uses success text and dot colour");
        check(!containsOpaqueColor(successImg, theme.color(ColorRole.BORDER)),
                "toast draws no border");

        AetherToast info = new AetherToast(theme, "已同步到本地。", AetherToast.Tone.INFO);
        AetherToast warning = new AetherToast(theme, "还有 5 分钟到期。", AetherToast.Tone.WARNING);
        AetherToast danger = new AetherToast(theme, "同步失败，请重试。", AetherToast.Tone.DANGER);
        info.showImmediate();
        warning.showImmediate();
        danger.showImmediate();
        BufferedImage infoImg = render(info);
        BufferedImage warningImg = render(warning);
        BufferedImage dangerImg = render(danger);
        check(nearColor(infoImg.getRGB(new ShapeSample(info.getPreferredSize()).rightInsideX,
                info.getPreferredSize().height / 2), theme.color(ColorRole.SURFACE), 40),
                "info toast uses surface fill");
        check(nearColor(warningImg.getRGB(new ShapeSample(warning.getPreferredSize()).rightInsideX,
                warning.getPreferredSize().height / 2), theme.color(ColorRole.WARNING_SOFT), 45),
                "warning toast uses warningSoft fill");
        check(nearColor(dangerImg.getRGB(new ShapeSample(danger.getPreferredSize()).rightInsideX,
                danger.getPreferredSize().height / 2), theme.color(ColorRole.DANGER_SOFT), 45),
                "danger toast uses dangerSoft fill");
        check(countNearOpaque(infoImg, theme.color(ColorRole.ACCENT), 55) > 3,
                "info toast dot uses accent colour");
        check(countNearOpaque(warningImg, theme.color(ColorRole.WARNING), 55) > 3,
                "warning toast uses warning colour");
        check(countNearOpaque(dangerImg, theme.color(ColorRole.DANGER), 55) > 3,
                "danger toast uses danger colour");
        check(diffPixels(successImg, dangerImg) > 100 && diffPixels(infoImg, warningImg) > 100,
                "toast tones render differently");

        AetherToast animated = new AetherToast(theme, "已复制", AetherToast.Tone.INFO);
        animated.setAutoDismiss(false);
        AtomicInteger dismissed = new AtomicInteger();
        animated.addDismissListener(t -> dismissed.incrementAndGet());
        check(!animated.isAnimating(), "toast idle before show");
        animated.showToast();
        check(animated.isActive() && animated.isAnimating(), "toast show animates");
        boolean showDone = waitUntil(() -> !animated.isAnimating()
                && animated.transitionProgress() >= 0.999, 1500);
        check(showDone, "toast enter transition completes");
        BufferedImage endImg = render(animated);
        animated.setTransitionProgress(0.5);
        BufferedImage midImg = render(animated);
        check(diffPixels(midImg, endImg) > 20, "mid toast transition differs from shown state");
        check(nonEmpty(midImg), "mid toast transition still paints");
        animated.setTransitionProgress(1.0);
        animated.dismiss();
        check(animated.isLeaving() && animated.isAnimating(), "toast dismiss animates");
        boolean leaveDone = waitUntil(() -> !animated.isActive() && !animated.isAnimating(), 1500);
        check(leaveDone && dismissed.get() == 1,
                "toast leave transition completes and notifies once");
        BufferedImage afterLeave = render(animated);
        check(maxAlpha(afterLeave) == 0, "dismissed toast paints nothing");

        AetherTheme reducedTheme = theme.withReducedMotion(true);
        AetherToast reduced = new AetherToast(reducedTheme, "减少动效");
        reduced.setAutoDismiss(false);
        AtomicInteger reducedDismissed = new AtomicInteger();
        reduced.addDismissListener(t -> reducedDismissed.incrementAndGet());
        reduced.showToast();
        check(reduced.isActive() && reduced.transitionProgress() == 1.0 && !reduced.isAnimating(),
                "reduced motion shows toast immediately");
        reduced.dismiss();
        check(!reduced.isActive() && reducedDismissed.get() == 1,
                "reduced motion dismisses toast immediately");

        AetherToast timed = new AetherToast(reducedTheme, "自动消失");
        timed.setDuration(80);
        AtomicInteger timedDismissed = new AtomicInteger();
        timed.addDismissListener(t -> timedDismissed.incrementAndGet());
        timed.showToast();
        check(timed.isActive(), "timed toast starts active");
        boolean timedGone = waitUntil(() -> !timed.isActive() && timedDismissed.get() == 1, 1500);
        check(timedGone, "auto dismiss timer hides toast after duration");
        AetherToast sticky = new AetherToast(reducedTheme, "常驻");
        sticky.setAutoDismiss(false);
        sticky.setDuration(40);
        sticky.showToast();
        try {
            Thread.sleep(150);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
        }
        check(sticky.isActive(), "autoDismiss false keeps toast visible");
        sticky.dismiss();

        AetherToast multiline = new AetherToast(theme, "第一行\n第二行");
        check(multiline.getPreferredSize().height > toast.getPreferredSize().height,
                "multi-line toast grows in height");
        multiline.showImmediate();
        BufferedImage multilineImg = render(multiline);
        check(nonEmpty(multilineImg), "multi-line toast renders");
        AetherToast squareToast = new AetherToast(theme, "圆角");
        squareToast.setRadiusModeOverride(RadiusMode.NONE);
        check(squareToast.effectiveRadius(RadiusShape.CONTROL) == 0, "toast radius none override");
        AetherToast glassToast = new AetherToast(theme.withBackdropBlurAvailable(true), "玻璃");
        glassToast.setSurfaceModeOverride(SurfaceMode.MICA);
        glassToast.showImmediate();
        BufferedImage glassToastImg = render(glassToast);
        Dimension glassPref = glassToast.getPreferredSize();
        check(glassToast.resolveSurfaceStyle().translucent(), "toast resolves translucent surface");
        check(alpha(glassToastImg.getRGB(glassPref.width - AetherPainter.CONTROL_CHROME - 20,
                glassPref.height / 2)) < 255, "translucent toast surface has alpha");

        AetherToast.Queue queue = new AetherToast.Queue();
        check(queue.maxVisible() == 3, "default toast queue shows at most 3");
        AetherToast q1 = new AetherToast(reducedTheme, "一");
        AetherToast q2 = new AetherToast(reducedTheme, "二");
        AetherToast q3 = new AetherToast(reducedTheme, "三");
        AetherToast q4 = new AetherToast(reducedTheme, "四");
        q1.setAutoDismiss(false);
        q2.setAutoDismiss(false);
        q3.setAutoDismiss(false);
        q4.setAutoDismiss(false);
        queue.enqueue(q1);
        queue.enqueue(q2);
        queue.enqueue(q3);
        queue.enqueue(q4);
        check(queue.activeCount() == 3 && queue.pendingCount() == 1, "toast queue holds overflow");
        check(q1.isActive() && q2.isActive() && q3.isActive() && !q4.isActive(),
                "toast queue shows first three immediately");
        check(queue.activeToasts().size() == 3 && queue.activeToasts().get(0) == q1,
                "toast queue preserves active order");
        q1.dismiss();
        check(queue.activeCount() == 3 && queue.pendingCount() == 0,
                "dismissing active toast promotes pending");
        check(q4.isActive() && !q1.isActive(), "pending toast becomes active after promotion");
        queue.dismissOldest();
        check(!q2.isActive() && queue.activeCount() == 2,
                "dismissOldest dismisses first active toast");
        queue.clear();
        check(queue.activeCount() == 0 && queue.pendingCount() == 0,
                "queue clear drops remaining toasts");
        check(!q3.isActive() && !q4.isActive(), "queue clear dismisses active toasts");

        AetherToast.Queue two = new AetherToast.Queue(2);
        AetherToast a = new AetherToast(reducedTheme, "A");
        AetherToast b = new AetherToast(reducedTheme, "B");
        AetherToast c = new AetherToast(reducedTheme, "C");
        a.setAutoDismiss(false);
        b.setAutoDismiss(false);
        c.setAutoDismiss(false);
        two.enqueue(a);
        two.enqueue(b);
        two.enqueue(c);
        check(two.activeCount() == 2 && two.pendingCount() == 1, "custom toast queue cap");
        a.dismiss();
        check(c.isActive() && two.pendingCount() == 0,
                "custom queue promotes pending toast");
        two.enqueue(c);
        check(two.activeCount() == 2 && two.pendingCount() == 0,
                "queue ignores duplicate enqueue");
    }


    // ------------------------------------------------------------------ rendering: menu

    private static void verifyMenu() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CONTROL_CHROME;
        AetherMenu menu = new AetherMenu(theme);
        check(menu.itemCount() == 0 && menu.isOpen() && menu.openProgress() == 1.0,
                "menu starts empty and open");
        check(menu.addItem("复制") == 0, "menu first item index 0");
        check(menu.addItem("导出") == 1, "menu second item index 1");
        check(menu.addItem("删除", false) == 2, "menu disabled item added");
        check(menu.addItem("分组", true, false) == 3, "menu non-selectable item added");
        check(menu.itemCount() == 4 && menu.itemLabel(0).equals("复制"),
                "menu exposes item labels");
        check(menu.isItemEnabled(0) && !menu.isItemEnabled(2) && menu.isItemSelectable(0)
                        && !menu.isItemSelectable(3),
                "menu exposes enabled and selectable metadata");
        check(menu.isFocusable() && "Menu".equals(menu.getAccessibleContext().getAccessibleName()),
                "menu is focusable with accessible name");

        Dimension pref = menu.getPreferredSize();
        int expectedVisualHeight = 4 * AetherMenu.ROW_HEIGHT + AetherMenu.MENU_PADDING * 2;
        check(pref.width >= AetherMenu.MENU_MIN_WIDTH + chrome * 2,
                "menu width honours minimum 192px plus chrome");
        check(pref.height == expectedVisualHeight + chrome * 2,
                "menu height follows rows and padding");
        check(menu.effectiveRadius(RadiusShape.CONTROL) == 12, "menu default control radius 12");

        menu.setSelectedIndexImmediate(1);
        BufferedImage selectedImg = render(menu, pref.width, pref.height);
        check(nonEmpty(selectedImg), "menu renders non-empty");
        check(!containsOpaqueColor(selectedImg, theme.color(ColorRole.BORDER)),
                "menu draws no solid border");
        check(countNear(selectedImg, theme.color(ColorRole.PRIMARY), 55, 100) > 5,
                "selected menu item draws primary accent and text");
        check(menu.selectedIndex() == 1 && menu.selectedLabel().equals("导出"),
                "menu exposes selected index and label");

        AtomicInteger menuChanges = new AtomicInteger();
        menu.addChangeListener(e -> menuChanges.incrementAndGet());
        menu.setSelectedIndex(0);
        check(menu.selectedIndex() == 0 && menuChanges.get() == 1,
                "menu selection updates and fires change listener once");
        check(menu.isAnimating(), "menu selection transition animates");
        boolean selectionDone = waitUntil(() -> !menu.isAnimating()
                && menu.selectionProgress() >= 0.999, 1500);
        check(selectionDone, "menu selection transition reaches target");
        BufferedImage selectedZeroImg = render(menu, pref.width, pref.height);
        check(diffPixels(selectedImg, selectedZeroImg) > 20,
                "menu selection change alters render");
        menu.setSelectionProgress(0.5);
        BufferedImage midSelectionImg = render(menu, pref.width, pref.height);
        check(diffPixels(midSelectionImg, selectedImg) > 10
                        && diffPixels(midSelectionImg, selectedZeroImg) > 10,
                "mid menu selection progress differs from both ends");
        menu.setSelectedIndexImmediate(1);

        // Selectable validation and non-selectable activation.
        boolean nonSelectableRejected = false;
        try {
            menu.setSelectedIndex(3);
        } catch (IllegalArgumentException expected) {
            nonSelectableRejected = true;
        }
        check(nonSelectableRejected, "non-selectable menu item rejects selection");
        AtomicInteger nonSelectableActions = new AtomicInteger();
        AetherMenu actionMenu = new AetherMenu(theme.withReducedMotion(true));
        actionMenu.addItem("普通", true, false);
        actionMenu.addActionListener(e -> nonSelectableActions.incrementAndGet());
        check(actionMenu.activateIndex(0) && actionMenu.selectedIndex() == -1
                        && nonSelectableActions.get() == 1,
                "non-selectable item activates without changing selection");
        check(!actionMenu.activateIndex(5) && nonSelectableActions.get() == 1,
                "out of range menu activation ignored");

        // Reduced motion jumps, keyboard navigation helpers and activation.
        AetherTheme reducedTheme = theme.withReducedMotion(true);
        AetherMenu nav = new AetherMenu(reducedTheme);
        nav.addItem("一");
        nav.addItem("二", false);
        nav.addItem("三");
        nav.addItem("四");
        AtomicInteger navChanges = new AtomicInteger();
        AtomicReference<String> navCommand = new AtomicReference<>("");
        AtomicInteger navActions = new AtomicInteger();
        nav.addChangeListener(e -> navChanges.incrementAndGet());
        nav.addActionListener(e -> {
            navActions.incrementAndGet();
            navCommand.set(e.getActionCommand());
        });
        nav.moveHighlight(1);
        check(nav.highlightedIndex() == 0, "menu moveHighlight selects first enabled row");
        nav.moveHighlight(1);
        check(nav.highlightedIndex() == 2, "menu moveHighlight skips disabled rows");
        nav.moveHighlight(1);
        check(nav.highlightedIndex() == 3, "menu moveHighlight advances");
        nav.moveHighlight(1);
        check(nav.highlightedIndex() == 0, "menu moveHighlight wraps to first enabled row");
        nav.moveHighlight(-1);
        check(nav.highlightedIndex() == 3, "menu moveHighlight wraps backwards");
        nav.highlightFirstEnabled();
        check(nav.highlightedIndex() == 0, "menu highlightFirstEnabled");
        nav.highlightLastEnabled();
        check(nav.highlightedIndex() == 3, "menu highlightLastEnabled");
        nav.getActionMap().get("aether-next").actionPerformed(null);
        nav.setHighlightedIndex(0);
        nav.getActionMap().get("aether-next").actionPerformed(null);
        check(nav.highlightedIndex() == 2, "menu keyboard down skips disabled item");
        nav.getActionMap().get("aether-prev").actionPerformed(null);
        check(nav.highlightedIndex() == 0, "menu keyboard up moves highlight");
        nav.getActionMap().get("aether-activate").actionPerformed(null);
        check(nav.selectedIndex() == 0 && nav.selectedLabel().equals("一")
                        && navChanges.get() == 1 && navActions.get() == 1
                        && navCommand.get().equals("一"),
                "menu keyboard activation selects item and fires both listeners");
        check(nav.selectionProgress() == 1.0 && !nav.isAnimating(),
                "reduced motion menu selection jumps to target");
        nav.setHighlightedIndex(1);
        check(!nav.activateHighlighted() && navActions.get() == 1 && navChanges.get() == 1,
                "menu disabled item ignores activation");
        nav.getActionMap().get("aether-last").actionPerformed(null);
        nav.getActionMap().get("aether-activate").actionPerformed(null);
        check(nav.selectedIndex() == 3 && navChanges.get() == 2 && navActions.get() == 2,
                "menu End and activation selects last item");
        nav.getActionMap().get("aether-first").actionPerformed(null);
        check(nav.highlightedIndex() == 0, "menu Home moves highlight to first item");

        // Mouse hover and click selection.
        AetherMenu clickMenu = new AetherMenu(reducedTheme);
        clickMenu.addItem("复制");
        clickMenu.addItem("导出");
        clickMenu.addItem("禁用", false);
        Dimension clickPref = clickMenu.getPreferredSize();
        BufferedImage restMenuImg = render(clickMenu, clickPref.width, clickPref.height);
        int menuX = clickPref.width / 2;
        int row0Y = chrome + AetherMenu.MENU_PADDING + AetherMenu.ROW_HEIGHT / 2;
        int row1Y = chrome + AetherMenu.MENU_PADDING + AetherMenu.ROW_HEIGHT
                + AetherMenu.ROW_HEIGHT / 2;
        int row2Y = chrome + AetherMenu.MENU_PADDING + AetherMenu.ROW_HEIGHT * 2
                + AetherMenu.ROW_HEIGHT / 2;
        clickMenu.dispatchEvent(new MouseEvent(clickMenu, MouseEvent.MOUSE_MOVED,
                System.currentTimeMillis(), 0, menuX, row1Y, 0, false));
        check(clickMenu.hoverIndex() == 1 && clickMenu.hoverProgress() == 1.0,
                "menu mouse move highlights enabled row (reduced motion)");
        BufferedImage hoverMenuImg = render(clickMenu, clickPref.width, clickPref.height);
        check(diffPixels(restMenuImg, hoverMenuImg) > 10, "menu hover changes render");
        int actionsBeforeClick = navActions.get();
        AtomicInteger clickActions = new AtomicInteger();
        clickMenu.addActionListener(e -> clickActions.incrementAndGet());
        clickMenu.dispatchEvent(new MouseEvent(clickMenu, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, menuX, row1Y, 1,
                false, MouseEvent.BUTTON1));
        clickMenu.dispatchEvent(new MouseEvent(clickMenu, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, menuX, row1Y, 1, false, MouseEvent.BUTTON1));
        check(clickMenu.selectedIndex() == 1 && clickActions.get() == 1,
                "menu mouse click selects enabled item and fires action");
        clickMenu.dispatchEvent(new MouseEvent(clickMenu, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, menuX, row2Y, 1,
                false, MouseEvent.BUTTON1));
        clickMenu.dispatchEvent(new MouseEvent(clickMenu, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, menuX, row2Y, 1, false, MouseEvent.BUTTON1));
        check(clickMenu.selectedIndex() == 1 && clickActions.get() == 1
                        && actionsBeforeClick == navActions.get(),
                "menu mouse click on disabled item is ignored");
        clickMenu.dispatchEvent(new MouseEvent(clickMenu, MouseEvent.MOUSE_EXITED,
                System.currentTimeMillis(), 0, 0, 0, 0, false));
        check(clickMenu.hoverIndex() == -1, "menu mouse exit clears hover");

        // Animated hover transition on normal motion.
        AetherMenu hoverMenu = new AetherMenu(theme);
        hoverMenu.addItem("悬停");
        Dimension hoverPref = hoverMenu.getPreferredSize();
        render(hoverMenu, hoverPref.width, hoverPref.height);
        hoverMenu.setHoverIndex(0);
        check(hoverMenu.hoverProgress() == 0.0 && hoverMenu.isAnimating(),
                "menu hover starts emphasis transition");
        boolean hoverDone = waitUntil(() -> !hoverMenu.isAnimating()
                && hoverMenu.hoverProgress() >= 0.999, 1500);
        check(hoverDone, "menu hover emphasis reaches target");
        hoverMenu.setHoverProgress(0.5);
        check(close(hoverMenu.hoverProgress(), 0.5),
                "menu hover progress can be set deterministically");

        // Focus highlight, disabled state and scrolling.
        clickMenu.setHighlightedIndex(0);
        clickMenu.setShowFocusRing(false);
        BufferedImage menuRestImg = render(clickMenu, clickPref.width, clickPref.height);
        clickMenu.setShowFocusRing(true);
        BufferedImage focusMenuImg = render(clickMenu, clickPref.width, clickPref.height);
        check(countDiffNear(focusMenuImg, menuRestImg, theme.color(ColorRole.PRIMARY), 30, 64) > 5,
                "menu focus highlight uses primary colour");
        clickMenu.setShowFocusRing(false);

        AetherMenu disabledMenu = new AetherMenu(reducedTheme);
        disabledMenu.addItem("一");
        disabledMenu.addItem("二");
        disabledMenu.setEnabled(false);
        BufferedImage disabledMenuImg = render(disabledMenu);
        check(maxAlpha(disabledMenuImg) > 40 && maxAlpha(disabledMenuImg) <= 160,
                "disabled menu rendered at reduced alpha (" + maxAlpha(disabledMenuImg) + ")");
        disabledMenu.getActionMap().get("aether-next").actionPerformed(null);
        check(disabledMenu.highlightedIndex() == -1 && disabledMenu.selectedIndex() == -1,
                "disabled menu ignores keyboard navigation");
        disabledMenu.dispatchEvent(new MouseEvent(disabledMenu, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, 40, 40, 1,
                false, MouseEvent.BUTTON1));
        disabledMenu.dispatchEvent(new MouseEvent(disabledMenu, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, 40, 40, 1, false, MouseEvent.BUTTON1));
        check(disabledMenu.selectedIndex() == -1, "disabled menu ignores mouse clicks");

        AetherMenu longMenu = new AetherMenu(theme);
        for (int i = 0; i < 12; i++) {
            longMenu.addItem("项目 " + (i + 1));
        }
        Dimension longPref = longMenu.getPreferredSize();
        check(longPref.height <= AetherMenu.MAX_MENU_HEIGHT + chrome * 2
                        && longPref.height == 8 * AetherMenu.ROW_HEIGHT
                        + AetherMenu.MENU_PADDING * 2 + chrome * 2,
                "menu preferred height capped by 320px max-height with whole rows");
        BufferedImage longTopImg = render(longMenu, longPref.width, longPref.height);
        longMenu.highlightLastEnabled();
        check(longMenu.highlightedIndex() == 11 && longMenu.scrollOffset() > 0,
                "menu keyboard highlight scrolls overflowing items into view");
        BufferedImage longScrolledImg = render(longMenu, longPref.width, longPref.height);
        check(diffPixels(longTopImg, longScrolledImg) > 20,
                "menu scrolling overflowing items changes render");
        int scrollBeforeWheel = longMenu.scrollOffset();
        longMenu.dispatchEvent(new MouseWheelEvent(longMenu, MouseEvent.MOUSE_WHEEL,
                System.currentTimeMillis(), 0, longPref.width / 2, 40, 0, false,
                MouseWheelEvent.WHEEL_UNIT_SCROLL, 1, -1));
        check(longMenu.scrollOffset() < scrollBeforeWheel,
                "menu mouse wheel scrolls overflowing items");

        // Open/close transition states.
        AetherMenu opener = new AetherMenu(theme);
        opener.addItem("一");
        Dimension openPref = opener.getPreferredSize();
        opener.setOpenImmediate(false);
        BufferedImage closedMenuImg = render(opener, openPref.width, openPref.height);
        check(!opener.isOpen() && opener.openProgress() == 0.0 && maxAlpha(closedMenuImg) == 0,
                "closed menu paints nothing");
        opener.setOpen(true);
        check(opener.isOpen() && opener.isAnimating(), "menu open starts transition");
        boolean openDone = waitUntil(() -> !opener.isAnimating()
                && opener.openProgress() >= 0.999, 1500);
        check(openDone, "menu open transition reaches target");
        BufferedImage openMenuImg = render(opener, openPref.width, openPref.height);
        check(diffPixels(closedMenuImg, openMenuImg) > 20, "menu open transition changes render");
        opener.setOpenProgress(0.5);
        BufferedImage midMenuImg = render(opener, openPref.width, openPref.height);
        check(diffPixels(midMenuImg, closedMenuImg) > 10
                        && diffPixels(midMenuImg, openMenuImg) > 10,
                "menu mid open progress differs from both ends");

        AetherMenu reducedOpener = new AetherMenu(reducedTheme);
        reducedOpener.addItem("一");
        reducedOpener.setOpenImmediate(false);
        reducedOpener.setOpen(true);
        check(reducedOpener.isOpen() && reducedOpener.openProgress() == 1.0
                        && !reducedOpener.isAnimating(),
                "reduced motion menu open jumps immediately");
        reducedOpener.getActionMap().get("aether-close").actionPerformed(null);
        check(!reducedOpener.isOpen() && reducedOpener.openProgress() == 0.0,
                "menu Escape closes the overlay");

        // Overlay ignores ContainerMode; local surface/transparency/radius overrides apply.
        AetherMenu menuOff = new AetherMenu(theme);
        menuOff.addItem("一");
        menuOff.setSelectedIndexImmediate(0);
        AetherMenu menuOn = new AetherMenu(theme.withContainerMode(ContainerMode.ON));
        menuOn.addItem("一");
        menuOn.setSelectedIndexImmediate(0);
        menuOn.setContainerModeOverride(ContainerMode.OFF);
        BufferedImage menuOffImg = render(menuOff);
        BufferedImage menuOnImg = render(menuOn);
        check(diffPixels(menuOffImg, menuOnImg) == 0 && maxAlpha(menuOffImg) == 255,
                "menu overlay keeps its own surface regardless of container switch");
        AetherMenu localMenu = new AetherMenu(theme);
        localMenu.addItem("菜单项");
        localMenu.setSurfaceModeOverride(SurfaceMode.MICA);
        localMenu.setTransparencyOverride(TransparencyLevel.FROSTED);
        localMenu.setRadiusModeOverride(RadiusMode.SUBTLE);
        check(localMenu.resolveSurfaceStyle().surfaceMode() == SurfaceMode.MICA
                        && localMenu.effectiveTransparency() == TransparencyLevel.FROSTED
                        && localMenu.effectiveRadius(RadiusShape.CONTROL) == 6,
                "menu local surface/transparency/radius overrides win");
        AetherMenu roundedMenu = new AetherMenu(theme);
        roundedMenu.addItem("菜单项");
        roundedMenu.setSelectedIndexImmediate(0);
        AetherMenu squareMenu = new AetherMenu(theme);
        squareMenu.addItem("菜单项");
        squareMenu.setSelectedIndexImmediate(0);
        squareMenu.setRadiusModeOverride(RadiusMode.NONE);
        Dimension menuCornerPref = roundedMenu.getPreferredSize();
        BufferedImage roundedMenuImg = render(roundedMenu, menuCornerPref.width, menuCornerPref.height);
        BufferedImage squareMenuImg = render(squareMenu, menuCornerPref.width, menuCornerPref.height);
        int cornerX = chrome + 2;
        int cornerY = chrome + 2;
        check(alpha(squareMenuImg.getRGB(cornerX, cornerY))
                        > alpha(roundedMenuImg.getRGB(cornerX, cornerY)),
                "menu radius none fills the corner more than default radius");
        AetherMenu glassMenu = new AetherMenu(theme.withBackdropBlurAvailable(true));
        glassMenu.addItem("菜单项");
        Dimension glassMenuPref = glassMenu.getPreferredSize();
        BufferedImage glassMenuImg = render(glassMenu, glassMenuPref.width, glassMenuPref.height);
        check(glassMenu.resolveSurfaceStyle().translucent(), "menu resolves translucent surface");
        int glassSampleX = glassMenuPref.width - chrome - 24;
        int glassSampleY = glassMenuPref.height / 2;
        check(alpha(glassMenuImg.getRGB(glassSampleX, glassSampleY)) < 255
                        && alpha(glassMenuImg.getRGB(glassSampleX, glassSampleY)) > 0,
                "translucent menu surface has alpha");
    }

    // ------------------------------------------------------------------ rendering: table

    private static AetherTable buildSampleTable(AetherTheme theme) {
        AetherTable table = new AetherTable(theme);
        table.addColumn("名称");
        table.addColumn("角色", 120, AetherTable.Align.CENTER);
        table.addColumn("状态", 100, AetherTable.Align.RIGHT);
        table.addRow("林澄", "管理员", "启用");
        table.addRow("周遥", "编辑");
        table.addRow("陈墨", "访客", "停用");
        return table;
    }

    private static void verifyTable() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CONTROL_CHROME;
        AetherTable table = new AetherTable(theme);
        check(table.columnCount() == 0 && table.rowCount() == 0,
                "table starts empty");
        check(table.addColumn("名称") == 0 && table.addColumn("角色", 120, AetherTable.Align.CENTER) == 1
                        && table.addColumn("状态", 100, AetherTable.Align.RIGHT) == 2,
                "table adds columns with indices");
        check(table.columnLabel(0).equals("名称") && table.columnWidth(0)
                        == AetherTable.DEFAULT_COLUMN_WIDTH && table.columnAlign(0) == AetherTable.Align.LEFT
                        && table.columnWidth(1) == 120 && table.columnAlign(1) == AetherTable.Align.CENTER
                        && table.columnAlign(2) == AetherTable.Align.RIGHT,
                "table exposes column labels, widths and alignments");
        table.setColumnWidth(2, 110);
        check(table.columnWidth(2) == 110, "table column width setter updates width");
        table.setColumnWidth(2, 100);
        boolean badWidth = false;
        try {
            table.addColumn("坏列", 0);
        } catch (IllegalArgumentException expected) {
            badWidth = true;
        }
        check(badWidth, "table rejects non-positive column width");
        check(table.addRow("林澄", "管理员", "启用") == 0, "table adds first row");
        check(table.addRow("周遥", "编辑") == 1, "table accepts rows with fewer cells");
        check(table.rowCount() == 2 && table.cellAt(0, 0).equals("林澄")
                        && table.cellAt(1, 1).equals("编辑") && table.cellAt(1, 2).isEmpty(),
                "table pads missing cells and exposes cell data");
        boolean tooMany = false;
        try {
            table.addRow("一", "二", "三", "四");
        } catch (IllegalArgumentException expected) {
            tooMany = true;
        }
        check(tooMany, "table rejects rows with extra cells");
        check(table.isFocusable() && "Data table".equals(
                table.getAccessibleContext().getAccessibleName()), "table focusable with accessible name");

        Dimension pref = table.getPreferredSize();
        int totalWidth = AetherTable.DEFAULT_COLUMN_WIDTH + 120 + 100;
        check(pref.width == Math.max(320, totalWidth) + chrome * 2,
                "table preferred width follows column widths plus chrome");
        check(table.headerHeight() == theme.density().controlHeight(),
                "table header height follows density control height");
        check(table.rowHeight() == theme.density().controlHeight() + Tokens.SPACING[0],
                "table row height follows density plus spacing");
        check(pref.height == table.headerHeight() + table.rowCount() * table.rowHeight() + chrome * 2,
                "table preferred height follows header and rows plus chrome");
        check(table.effectiveRadius(RadiusShape.PANEL) == 24, "table default PANEL radius 24");
        check(!table.isContainerSurfaceVisible(), "table defaults to container OFF");

        // Container OFF: no root surface/shadow, transparent header/row fills, text still visible.
        BufferedImage offImg = render(table, pref.width, pref.height);
        check(nonEmpty(offImg), "OFF table keeps header and row text visible");
        int sampleEmptyHeaderX = chrome + 140;
        int sampleHeaderY = chrome + table.headerHeight() / 2;
        int sampleRow0Y = chrome + table.headerHeight() + table.rowHeight() / 2;
        check(alpha(offImg.getRGB(sampleEmptyHeaderX, sampleHeaderY)) == 0,
                "OFF table paints no header fill, background or shadow");
        check(alpha(offImg.getRGB(sampleEmptyHeaderX, sampleRow0Y)) == 0,
                "OFF table row fill is transparent");
        check(!containsOpaqueColor(offImg, theme.color(ColorRole.BORDER)),
                "table draws no solid border");

        // Container ON: glass surface, shadow, header and zebra row fills.
        AetherTheme onTheme = theme.withContainerMode(ContainerMode.ON);
        AetherTable onTable = buildSampleTable(onTheme);
        Dimension onPref = onTable.getPreferredSize();
        check(onTable.isContainerSurfaceVisible()
                        && onPref.equals(buildSampleTable(theme).getPreferredSize()),
                "container ON keeps table layout and preferred size");
        BufferedImage onImg = render(onTable, onPref.width, onPref.height);
        check(alpha(onImg.getRGB(sampleEmptyHeaderX, sampleHeaderY)) == 255,
                "ON table paints opaque surface in solid fallback");
        check(nearColor(onImg.getRGB(sampleEmptyHeaderX, sampleHeaderY),
                onTheme.color(ColorRole.MIST), 30),
                "ON table header uses mist fill");
        int zebraY = chrome + onTable.headerHeight() + onTable.rowHeight() + onTable.rowHeight() / 2;
        check(nearColor(onImg.getRGB(sampleEmptyHeaderX, zebraY),
                onTheme.color(ColorRole.SURFACE), 12),
                "ON table zebra row paints surface fill");
        check(alpha(onImg.getRGB(onPref.width - chrome - 4, onPref.height - chrome + 5)) > 0,
                "ON table paints outward shadow");
        check(countNear(onImg, theme.color(ColorRole.MUTED), 45, 120) > 5,
                "table header uses muted text colour");
        check(countNear(onImg, theme.color(ColorRole.TEXT), 45, 120) > 5,
                "table rows use text colour");

        // Local container overrides.
        AetherTable localOn = buildSampleTable(theme);
        localOn.setContainerModeOverride(ContainerMode.ON);
        check(localOn.isContainerSurfaceVisible(), "table local ON overrides global OFF");
        BufferedImage localOnImg = render(localOn, pref.width, pref.height);
        check(alpha(localOnImg.getRGB(sampleEmptyHeaderX, sampleHeaderY)) == 255,
                "table local ON paints header fill while global is OFF");
        AetherTable localOff = buildSampleTable(onTheme);
        localOff.setContainerModeOverride(ContainerMode.OFF);
        check(!localOff.isContainerSurfaceVisible(), "table local OFF overrides global ON");
        BufferedImage localOffImg = render(localOff, pref.width, pref.height);
        check(alpha(localOffImg.getRGB(sampleEmptyHeaderX, sampleHeaderY)) == 0,
                "table local OFF clears header fill under global ON");
        localOff.setContainerModeOverride(null);
        check(localOff.effectiveContainerMode() == ContainerMode.ON,
                "clearing table container override follows global theme");
        check(alpha(render(localOff, pref.width, pref.height)
                .getRGB(sampleEmptyHeaderX, sampleHeaderY)) == 255,
                "clearing table container override restores global ON surface");

        // Hover row transition and mouse hover.
        AetherTable hoverTable = buildSampleTable(theme);
        Dimension hoverPref = hoverTable.getPreferredSize();
        BufferedImage hoverBase = render(hoverTable, hoverPref.width, hoverPref.height);
        hoverTable.setHoverRow(1);
        check(hoverTable.hoverRow() == 1 && hoverTable.isAnimating(),
                "table hover row starts transition");
        boolean hoverDone = waitUntil(() -> !hoverTable.isAnimating()
                && hoverTable.hoverProgress() >= 0.999, 1500);
        check(hoverDone, "table hover transition reaches target");
        BufferedImage hoverImg = render(hoverTable, hoverPref.width, hoverPref.height);
        check(diffPixels(hoverBase, hoverImg) > 20, "table hover changes row render");
        hoverTable.setHoverProgress(0.5);
        BufferedImage midHoverImg = render(hoverTable, hoverPref.width, hoverPref.height);
        check(diffPixels(midHoverImg, hoverBase) > 10 && diffPixels(midHoverImg, hoverImg) > 10,
                "mid table hover progress differs from both ends");
        hoverTable.setHoverRow(-1);
        boolean hoverOutDone = waitUntil(() -> !hoverTable.isAnimating()
                && hoverTable.hoverProgress() <= 1e-3, 1500);
        check(hoverOutDone, "table hover returns to rest on leave");
        int viewRow1Y = hoverTable.headerHeight() + hoverTable.rowHeight()
                + hoverTable.rowHeight() / 2;
        hoverTable.view().dispatchEvent(new MouseEvent(hoverTable.view(), MouseEvent.MOUSE_MOVED,
                System.currentTimeMillis(), 0, 40, viewRow1Y, 0, false));
        check(hoverTable.hoverRow() == 1, "table mouse move over row sets hover row");
        hoverTable.view().dispatchEvent(new MouseEvent(hoverTable.view(), MouseEvent.MOUSE_EXITED,
                System.currentTimeMillis(), 0, 0, 0, 0, false));
        check(hoverTable.hoverRow() == -1, "table mouse exit clears hover row");

        // Selection state, listeners, mouse click and keyboard navigation.
        AetherTable selectTable = buildSampleTable(theme);
        Dimension selectPref = selectTable.getPreferredSize();
        BufferedImage selectBase = render(selectTable, selectPref.width, selectPref.height);
        AtomicInteger tableChanges = new AtomicInteger();
        selectTable.addChangeListener(e -> tableChanges.incrementAndGet());
        selectTable.setSelectedRow(1);
        check(selectTable.selectedRow() == 1 && tableChanges.get() == 1,
                "table selection updates and fires change listener once");
        selectTable.setSelectedRow(1);
        check(tableChanges.get() == 1, "table setting same selection does not duplicate event");
        BufferedImage selectedImg = render(selectTable, selectPref.width, selectPref.height);
        check(diffPixels(selectBase, selectedImg) > 20, "table selection changes render");
        check(countNear(selectedImg, theme.color(ColorRole.PRIMARY), 55, 120) > 5,
                "selected table row draws primary accent");
        selectTable.clearSelection();
        check(selectTable.selectedRow() == -1 && tableChanges.get() == 2,
                "table clearSelection resets selection and fires change");

        AetherTable clickTable = buildSampleTable(theme);
        Dimension clickPref = clickTable.getPreferredSize();
        render(clickTable, clickPref.width, clickPref.height);
        int clickRowY = clickTable.headerHeight() + clickTable.rowHeight() * 2
                + clickTable.rowHeight() / 2;
        clickTable.view().dispatchEvent(new MouseEvent(clickTable.view(), MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, 30, clickRowY, 1,
                false, MouseEvent.BUTTON1));
        clickTable.view().dispatchEvent(new MouseEvent(clickTable.view(), MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, 30, clickRowY, 1, false, MouseEvent.BUTTON1));
        check(clickTable.selectedRow() == 2, "table mouse click selects row");
        clickTable.getActionMap().get("aether-prev").actionPerformed(null);
        check(clickTable.selectedRow() == 1, "table keyboard up moves selection");
        clickTable.getActionMap().get("aether-next").actionPerformed(null);
        clickTable.getActionMap().get("aether-next").actionPerformed(null);
        check(clickTable.selectedRow() == 2, "table keyboard down clamps at last row");
        clickTable.getActionMap().get("aether-first").actionPerformed(null);
        check(clickTable.selectedRow() == 0, "table keyboard Home selects first row");
        clickTable.getActionMap().get("aether-last").actionPerformed(null);
        check(clickTable.selectedRow() == 2, "table keyboard End selects last row");

        // Empty state.
        AetherTable empty = new AetherTable(theme);
        empty.addColumn("");
        check(AetherTable.DEFAULT_EMPTY_TEXT.equals(empty.emptyText())
                        && empty.emptyText().equals("暂无数据"), "table default empty text");
        empty.setEmptyText("暂无记录");
        check(empty.emptyText().equals("暂无记录"), "table empty text setter");
        Dimension emptyPref = empty.getPreferredSize();
        BufferedImage emptyImg = render(empty, emptyPref.width, emptyPref.height);
        check(emptyPref.height == empty.headerHeight() + empty.rowHeight() * 2 + chrome * 2,
                "empty table reserves header and empty body height");
        check(countNear(emptyImg, theme.color(ColorRole.MUTED), 45, 80) > 5,
                "empty table renders muted empty state text");

        // Scrollable container: long vertical and wide horizontal tables.
        AetherTable longTable = new AetherTable(theme);
        longTable.addColumn("名称", 200);
        longTable.addColumn("值", 200);
        for (int i = 0; i < 20; i++) {
            longTable.addRow("行 " + i, String.valueOf(i));
        }
        Dimension longPref = longTable.getPreferredSize();
        check(longPref.height == AetherTable.MAX_VISIBLE_HEIGHT + chrome * 2,
                "long table height capped at 24rem");
        check(longTable.scrollPane() != null
                        && longTable.scrollPane().getVerticalScrollBar().getUnitIncrement()
                        == longTable.rowHeight(),
                "table scroll pane unit increment follows row height");
        check(longTable.scrollPane().getVerticalScrollBar().getPreferredSize().width
                        == Tokens.SPACING[1],
                "table scrollbar uses token thickness");
        BufferedImage longTableImg = render(longTable, longPref.width, longPref.height);
        check(nonEmpty(longTableImg), "long table renders visible viewport");
        check(longTable.scrollPane().getVerticalScrollBar().isVisible(),
                "long table shows vertical scrollbar");
        check(longTable.view().getHeight() > longTable.scrollPane().getViewport().getHeight(),
                "table view taller than viewport");
        longTable.scrollPane().getVerticalScrollBar().setValue(longTable.rowHeight() * 2);
        check(longTable.scrollPane().getViewport().getViewPosition().y > 0,
                "table scroll bar updates viewport position");

        AetherTable wideTable = new AetherTable(theme);
        wideTable.addColumn("左列", 300);
        wideTable.addColumn("右列", 300);
        wideTable.addRow("一", "二");
        Dimension widePref = wideTable.getPreferredSize();
        check(widePref.width == 600 + chrome * 2, "wide table preferred width follows columns");
        render(wideTable, 300, widePref.height);
        check(wideTable.scrollPane().getHorizontalScrollBar().isVisible(),
                "wide table shows horizontal scrollbar when narrower than columns");
        check(wideTable.view().getWidth() > wideTable.scrollPane().getViewport().getWidth(),
                "wide table view wider than viewport");

        // Local surface/transparency/radius overrides, translucent and reduced fallbacks.
        AetherTheme glassOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON);
        AetherTable glassTable = new AetherTable(glassOn);
        glassTable.addColumn("名称");
        glassTable.addRow("林澄");
        glassTable.setSurfaceModeOverride(SurfaceMode.MICA);
        glassTable.setTransparencyOverride(TransparencyLevel.FROSTED);
        glassTable.setRadiusModeOverride(RadiusMode.SUBTLE);
        SurfaceStyle glassStyle = glassTable.resolveSurfaceStyle();
        check(glassStyle.translucent()
                        && close(glassStyle.tableHeadOpacity(),
                        TransparencyLevel.FROSTED.tableHeadOpacity(ThemeMode.LIGHT))
                        && glassTable.effectiveRadius(RadiusShape.PANEL) == 10,
                "table local surface/transparency/radius overrides and table head opacity resolve");
        Dimension glassPref = glassTable.getPreferredSize();
        BufferedImage glassTableImg = render(glassTable, glassPref.width, glassPref.height);
        int glassSampleX = glassPref.width - chrome - 40;
        int glassSampleY = chrome + glassTable.headerHeight() / 2;
        int glassAlpha = alpha(glassTableImg.getRGB(glassSampleX, glassSampleY));
        check(glassAlpha > 0 && glassAlpha < 255,
                "translucent table surface has alpha (" + glassAlpha + ")");

        AetherTheme reducedOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON).withReducedTransparency(true);
        AetherTable reducedTable = new AetherTable(reducedOn);
        reducedTable.addColumn("名称");
        reducedTable.addRow("林澄");
        BufferedImage reducedTableImg = render(reducedTable,
                reducedTable.getPreferredSize().width, reducedTable.getPreferredSize().height);
        SurfaceStyle reducedStyle = reducedTable.resolveSurfaceStyle();
        check(!reducedStyle.translucent() && reducedStyle.blurRadius() == 0
                        && reducedStyle.tableHeadOpacity() == 1.0
                        && reducedStyle.tableRowOpacity() == 1.0,
                "reduced transparency table resolves opaque no-blur fills");
        check(alpha(reducedTableImg.getRGB(glassSampleX, glassSampleY)) == 255,
                "reduced transparency table header stays opaque");

        // Radius modes and corner clipping.
        AetherTable roundedTable = new AetherTable(onTheme);
        roundedTable.addColumn("名称");
        roundedTable.addRow("林澄");
        AetherTable squareTable = new AetherTable(onTheme);
        squareTable.addColumn("名称");
        squareTable.addRow("林澄");
        squareTable.setRadiusModeOverride(RadiusMode.NONE);
        check(roundedTable.effectiveRadius(RadiusShape.PANEL) == 24
                        && squareTable.effectiveRadius(RadiusShape.PANEL) == 0,
                "table radius modes follow PANEL bucket");
        Dimension cornerPref = roundedTable.getPreferredSize();
        BufferedImage roundedTableImg = render(roundedTable, cornerPref.width, cornerPref.height);
        BufferedImage squareTableImg = render(squareTable, cornerPref.width, cornerPref.height);
        check(alpha(squareTableImg.getRGB(chrome + 2, chrome + 2))
                        > alpha(roundedTableImg.getRGB(chrome + 2, chrome + 2)),
                "table radius none fills outer corner more than default radius");

        // Focus highlight and disabled state.
        AetherTable focusTable = buildSampleTable(onTheme);
        focusTable.setSelectedRow(-1);
        BufferedImage tableRestImg = render(focusTable);
        focusTable.setShowFocusRing(true);
        BufferedImage focusTableImg = render(focusTable);
        check(countDiffNear(focusTableImg, tableRestImg, theme.color(ColorRole.PRIMARY), 12, 64) > 5,
                "table focus highlight uses primary colour");
        AetherTable disabledTable = buildSampleTable(onTheme);
        disabledTable.setEnabled(false);
        BufferedImage disabledTableImg = render(disabledTable);
        check(maxAlpha(disabledTableImg) > 40 && maxAlpha(disabledTableImg) <= 160,
                "disabled table rendered at reduced alpha (" + maxAlpha(disabledTableImg) + ")");
        disabledTable.getActionMap().get("aether-next").actionPerformed(null);
        check(disabledTable.selectedRow() == -1, "disabled table ignores keyboard selection");
        disabledTable.view().dispatchEvent(new MouseEvent(disabledTable.view(), MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, 30,
                disabledTable.headerHeight() + 5, 1, false, MouseEvent.BUTTON1));
        disabledTable.view().dispatchEvent(new MouseEvent(disabledTable.view(), MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, 30, disabledTable.headerHeight() + 5, 1,
                false, MouseEvent.BUTTON1));
        check(disabledTable.selectedRow() == -1, "disabled table ignores mouse selection");

        // Density affects header and row heights.
        for (Density density : Density.values()) {
            AetherTable densityTable = new AetherTable(theme.withDensity(density));
            densityTable.addColumn("名称");
            densityTable.addRow("值");
            int expectedRow = density.controlHeight() + Tokens.SPACING[0];
            check(densityTable.headerHeight() == density.controlHeight()
                            && densityTable.rowHeight() == expectedRow
                            && densityTable.getPreferredSize().height
                            == density.controlHeight() + expectedRow + chrome * 2,
                    "table heights follow density " + density.key());
        }
    }

    // ------------------------------------------------------------------ rendering: code card

    private static void verifyCodeCard() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CARD_CHROME;
        AetherCodeCard card = new AetherCodeCard(theme);
        check(card.title().equals("代码") && card.language().equals("text")
                        && card.meta().isEmpty() && card.code().isEmpty()
                        && card.lineNumbers() && !card.wrap() && !card.isCopied(),
                "code card defaults match Web options");
        check(card.lineCount() == 1 && card.lineHeight() == AetherCodeCard.CODE_LINE_HEIGHT
                        && card.lineHeight() == 20,
                "code card line height and empty line count");
        check(card.codeFont().getSize() == AetherCodeCard.CODE_FONT_SIZE
                        && card.codeFont().getSize() == 14,
                "code card uses 14px code font");
        check(card.codeFont().getFamily().equalsIgnoreCase(Font.MONOSPACED)
                        || card.codeFont().getName().equalsIgnoreCase(Font.MONOSPACED),
                "code card font is monospaced");
        check(card.getFontMetrics(card.codeFont()).charWidth('i')
                        == card.getFontMetrics(card.codeFont()).charWidth('M'),
                "code card glyphs measure monospaced width");
        check(card.charWidth() == card.getFontMetrics(card.codeFont()).charWidth('M'),
                "code card char width uses code font metrics");

        AtomicInteger copyCalls = new AtomicInteger();
        AtomicInteger copyEvents = new AtomicInteger();
        AtomicReference<String> copyCommand = new AtomicReference<>("");
        AtomicReference<String> copiedCode = new AtomicReference<>("");
        card.setTitle("pulse.js");
        card.setLanguage("  js  ");
        check(card.language().equals("js"), "code card trims language label");
        card.setLanguage("   ");
        check(card.language().equals("text"), "blank code card language normalizes to text");
        card.setLanguage("js");
        card.setMeta("离线示例");
        card.setCode("const value = 42;\nconsole.log(value);");
        card.setCopyAction(() -> {
            copyCalls.incrementAndGet();
            copiedCode.set(card.code());
        });
        card.addActionListener(e -> {
            copyEvents.incrementAndGet();
            copyCommand.set(e.getActionCommand());
        });
        check(card.title().equals("pulse.js") && card.meta().equals("离线示例")
                        && card.lineCount() == 2 && card.code().contains("const value"),
                "code card setters and line count update");
        check(card.gutterWidth() > 0 && card.gutterWidth()
                        == card.charWidth() + Tokens.SPACING[1] * 2,
                "code card gutter width follows digits and padding");

        int inset = chrome + theme.density().cardPadding();
        Dimension pref = card.getPreferredSize();
        check(pref.width >= 384 + inset * 2, "code card preferred width honours minimum content width");
        check(pref.height == inset * 2 + AetherCodeCard.HEADER_HEIGHT + Tokens.SPACING[3]
                        + card.lineCount() * AetherCodeCard.CODE_LINE_HEIGHT,
                "code card preferred height follows header, gap and line height");

        // Container OFF/ON: root surface follows ContainerMode, content stays rendered.
        AetherCodeCard offCard = new AetherCodeCard(theme, "x", "text", "");
        Dimension offPref = offCard.getPreferredSize();
        int sampleW = Math.max(480, offPref.width);
        int sampleH = offPref.height;
        BufferedImage offCardImg = render(offCard, sampleW, sampleH);
        int headerEmptyX = sampleW / 2;
        int headerEmptyY = inset + AetherCodeCard.HEADER_HEIGHT / 2;
        check(!offCard.isContainerSurfaceVisible() && offCard.effectiveRadius(RadiusShape.PANEL) == 24,
                "code card defaults to container OFF with PANEL radius");
        check(alpha(offCardImg.getRGB(headerEmptyX, headerEmptyY)) == 0,
                "OFF code card paints no header surface or shadow");
        check(alpha(offCardImg.getRGB(0, 0)) == 0, "OFF code card chrome stays transparent");
        AetherTheme onTheme = theme.withContainerMode(ContainerMode.ON);
        AetherCodeCard onCard = new AetherCodeCard(onTheme, "x", "text", "");
        check(onCard.isContainerSurfaceVisible()
                        && onCard.getPreferredSize().equals(offPref),
                "container ON keeps code card layout and preferred size");
        BufferedImage onCardImg = render(onCard, sampleW, sampleH);
        check(alpha(onCardImg.getRGB(headerEmptyX, headerEmptyY)) == 255,
                "ON code card paints opaque surface in solid fallback");
        check(nearColor(onCardImg.getRGB(headerEmptyX, headerEmptyY),
                onTheme.color(ColorRole.SURFACE), 26),
                "ON code card surface uses surface colour");
        check(alpha(onCardImg.getRGB(sampleW - chrome - 4, sampleH - chrome + 5)) > 0,
                "ON code card paints outward shadow");
        check(!containsOpaqueColor(onCardImg, theme.color(ColorRole.BORDER)),
                "code card draws no solid border");

        AetherCodeCard localOn = new AetherCodeCard(theme, "x", "text", "");
        localOn.setContainerModeOverride(ContainerMode.ON);
        BufferedImage localOnImg = render(localOn, sampleW, sampleH);
        check(alpha(localOnImg.getRGB(headerEmptyX, headerEmptyY)) == 255,
                "code card local ON overrides global OFF");
        AetherCodeCard localOff = new AetherCodeCard(onTheme, "x", "text", "");
        localOff.setContainerModeOverride(ContainerMode.OFF);
        BufferedImage localOffImg = render(localOff, sampleW, sampleH);
        check(alpha(localOffImg.getRGB(headerEmptyX, headerEmptyY)) == 0,
                "code card local OFF clears surface under global ON");
        localOff.setContainerModeOverride(null);
        check(localOff.effectiveContainerMode() == ContainerMode.ON
                        && alpha(render(localOff, sampleW, sampleH)
                        .getRGB(headerEmptyX, headerEmptyY)) == 255,
                "clearing code card container override restores global ON");

        // Header content render and language badge.
        AetherCodeCard headerCard = new AetherCodeCard(onTheme, "pulse.js", "js",
                "const value = 42;");
        headerCard.setMeta("离线示例");
        Dimension headerPref = headerCard.getPreferredSize();
        BufferedImage headerImg = render(headerCard, Math.max(520, headerPref.width), headerPref.height);
        check(nonEmpty(headerImg), "code card renders non-empty");
        check(countNear(headerImg, theme.color(ColorRole.TEXT), 45, 100) > 8,
                "code card draws title, badge and code in text colour");
        check(countNear(headerImg, theme.color(ColorRole.MUTED), 45, 100) > 3,
                "code card draws meta and line numbers in muted colour");

        // Line numbers, gutter divider and odd/even stripes on a container OFF card.
        AetherCodeCard stripeCard = new AetherCodeCard(theme, "a", "text",
                "line one\nline two");
        Dimension stripePref = stripeCard.getPreferredSize();
        BufferedImage offStripeImg = render(stripeCard, Math.max(480, stripePref.width),
                stripePref.height);
        int contentX = inset;
        int codeTop = inset + AetherCodeCard.HEADER_HEIGHT + Tokens.SPACING[3];
        int farRightX = Math.max(480, stripePref.width) - inset - 20;
        int row0Y = codeTop + AetherCodeCard.CODE_LINE_HEIGHT / 2;
        int row1Y = codeTop + AetherCodeCard.CODE_LINE_HEIGHT + AetherCodeCard.CODE_LINE_HEIGHT / 2;
        int stripeAlphaRow0 = alpha(offStripeImg.getRGB(farRightX, row0Y));
        int stripeAlphaRow1 = alpha(offStripeImg.getRGB(farRightX, row1Y));
        check(stripeAlphaRow0 > 0 && stripeAlphaRow1 == 0,
                "code card odd line has subtle stripe while even line stays clear OFF");
        int gutterX = contentX + stripeCard.gutterWidth();
        int dividerAlpha = alpha(offStripeImg.getRGB(gutterX, row0Y));
        int gutterBgAlpha = alpha(offStripeImg.getRGB(gutterX + 4, row0Y));
        check(dividerAlpha > gutterBgAlpha,
                "code card draws quiet gutter divider right of line numbers");
        check(countNear(offStripeImg, theme.color(ColorRole.MUTED), 45, 60) > 3,
                "code card draws muted line numbers");

        BufferedImage withNumbersImg = render(stripeCard, Math.max(480, stripePref.width),
                stripePref.height);
        stripeCard.setLineNumbers(false);
        BufferedImage withoutNumbersImg = render(stripeCard, Math.max(480, stripePref.width),
                stripePref.height);
        check(diffPixels(withNumbersImg, withoutNumbersImg) > 10,
                "code card line numbers toggle changes render");
        check(stripeCard.gutterWidth() > 0, "code card keeps gutter metric when numbers hidden");
        stripeCard.setLineNumbers(true);

        // Wrap toggle: measured wrapping keeps gutter; non-wrap uses horizontal scrolling.
        String longLine = "const message = 'abcdefghijklmnopqrstuvwxyz0123456789abcdefghijklmnopqrstuvwxyz';";
        AetherCodeCard wrapCard = new AetherCodeCard(theme, "long.js", "js", longLine);
        check(wrapCard.scrollPane().getHorizontalScrollBarPolicy()
                        == JScrollPane.HORIZONTAL_SCROLLBAR_AS_NEEDED,
                "non-wrapped code card allows horizontal scrolling");
        Dimension nonWrapPref = wrapCard.getPreferredSize();
        wrapCard.setWrap(true);
        check(wrapCard.wrap() && wrapCard.scrollPane().getHorizontalScrollBarPolicy()
                        == JScrollPane.HORIZONTAL_SCROLLBAR_NEVER,
                "wrap disables horizontal scrolling");
        Dimension wrapPref = wrapCard.getPreferredSize();
        check(wrapPref.width < nonWrapPref.width,
                "wrapped code card preferred width no longer grows with the long line");
        int narrowWidth = 360;
        render(wrapCard, narrowWidth, wrapPref.height);
        check(wrapCard.visualRowCount() > wrapCard.lineCount(),
                "wrapped code card splits long line into multiple visual rows");
        check(!wrapCard.scrollPane().getHorizontalScrollBar().isVisible(),
                "wrapped code card hides horizontal scrollbar");
        BufferedImage wrapImg = render(wrapCard, narrowWidth, wrapPref.height);
        wrapCard.setWrap(false);
        BufferedImage nonWrapImg = render(wrapCard, narrowWidth, nonWrapPref.height);
        check(nonWrapPref.width > narrowWidth, "long non-wrapped line exceeds narrow viewport width");
        check(wrapCard.scrollPane().getViewport().getView().getWidth()
                        > wrapCard.scrollPane().getViewport().getWidth(),
                "non-wrapped code view is wider than the viewport");
        check(wrapCard.scrollPane().getHorizontalScrollBar().isVisible(),
                "non-wrapped code card shows horizontal scrollbar when line is too long");
        check(diffPixels(wrapImg, nonWrapImg) > 20, "wrap toggle changes rendered layout");
        wrapCard.setWrap(true);
        check(wrapCard.visualRowCount() == wrapCard.lineCount()
                        || wrapCard.lineCount() == 1, "single-line wrap row count consistent");

        AetherTheme reducedTheme = theme.withReducedMotion(true);
        AetherCodeCard reducedWrapCard = new AetherCodeCard(reducedTheme, "long.js", "js", longLine);
        reducedWrapCard.setWrap(true);
        render(reducedWrapCard, 320, reducedWrapCard.getPreferredSize().height);
        check(reducedWrapCard.visualRowCount() > 1, "reduced motion still wraps long line");

        // Copy button semantics, callbacks and copied state.
        AetherCodeCard copyCard = new AetherCodeCard(theme, "a.java", "java", "class A {}");
        AtomicInteger cardCopyCalls = new AtomicInteger();
        AtomicInteger cardCopyEvents = new AtomicInteger();
        copyCard.setCopyAction(cardCopyCalls::incrementAndGet);
        copyCard.addActionListener(e -> cardCopyEvents.incrementAndGet());
        check(copyCard.copyButton().getAccessibleContext().getAccessibleRole()
                        == AccessibleRole.PUSH_BUTTON,
                "code card copy control exposes push button accessible role");
        check("复制代码".equals(copyCard.copyButton().getAccessibleContext().getAccessibleName()),
                "code card copy button has accessible name");
        Dimension copyCardPref = copyCard.getPreferredSize();
        BufferedImage beforeCopyImg = render(copyCard, copyCardPref.width, copyCardPref.height);
        copyCard.performCopy();
        check(copyCard.isCopied() && cardCopyCalls.get() == 1 && cardCopyEvents.get() == 1,
                "performCopy triggers callback and action listener once");
        BufferedImage afterCopyImg = render(copyCard, copyCardPref.width, copyCardPref.height);
        check(diffPixels(beforeCopyImg, afterCopyImg) > 5, "copied state changes copy button render");
        check(countDiffNear(afterCopyImg, beforeCopyImg, theme.color(ColorRole.PRIMARY), 30, 64) > 4,
                "code card copy button draws inset primary focus highlight");
        copyCard.resetCopied();
        check(!copyCard.isCopied(), "resetCopied clears copied state");
        copyCard.copyButton().getActionMap().get("aether-copy").actionPerformed(null);
        check(copyCard.isCopied() && cardCopyCalls.get() == 2 && cardCopyEvents.get() == 2,
                "copy button keyboard action performs copy");
        copyCard.resetCopied();
        Dimension buttonSize = copyCard.copyButton().getPreferredSize();
        copyCard.copyButton().setSize(buttonSize);
        copyCard.copyButton().dispatchEvent(new MouseEvent(copyCard.copyButton(),
                MouseEvent.MOUSE_PRESSED, System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK,
                buttonSize.width / 2, buttonSize.height / 2, 1, false, MouseEvent.BUTTON1));
        copyCard.copyButton().dispatchEvent(new MouseEvent(copyCard.copyButton(),
                MouseEvent.MOUSE_RELEASED, System.currentTimeMillis(), 0,
                buttonSize.width / 2, buttonSize.height / 2, 1, false, MouseEvent.BUTTON1));
        check(copyCard.isCopied() && cardCopyCalls.get() == 3 && cardCopyEvents.get() == 3,
                "copy button mouse click performs copy");
        check(copyCard.copyButton().getPreferredSize().height == 24,
                "copy button height matches badge height");

        // Copy hover transition.
        AetherCodeCard hoverCard = new AetherCodeCard(theme, "a.java", "java", "class A {}");
        Dimension hoverCardPref = hoverCard.getPreferredSize();
        BufferedImage cardRestImg = render(hoverCard, hoverCardPref.width, hoverCardPref.height);
        hoverCard.copyButton().dispatchEvent(new MouseEvent(hoverCard.copyButton(),
                MouseEvent.MOUSE_ENTERED, System.currentTimeMillis(), 0, 2, 2, 0, false));
        check(hoverCard.isAnimating() && hoverCard.copyHoverProgress() == 0.0,
                "code card copy hover starts transition");
        boolean copyHoverDone = waitUntil(() -> !hoverCard.isAnimating()
                && hoverCard.copyHoverProgress() >= 0.999, 1500);
        check(copyHoverDone, "code card copy hover reaches target");
        BufferedImage cardHoverImg = render(hoverCard, hoverCardPref.width, hoverCardPref.height);
        check(diffPixels(cardRestImg, cardHoverImg) > 5, "copy hover changes button render");
        hoverCard.copyButton().dispatchEvent(new MouseEvent(hoverCard.copyButton(),
                MouseEvent.MOUSE_EXITED, System.currentTimeMillis(), 0, 2, 2, 0, false));
        boolean copyHoverOut = waitUntil(() -> !hoverCard.isAnimating()
                && hoverCard.copyHoverProgress() <= 1e-3, 1500);
        check(copyHoverOut, "code card copy hover returns to rest");

        AetherCodeCard reducedHoverCard = new AetherCodeCard(reducedTheme, "a.java", "java", "x");
        render(reducedHoverCard);
        reducedHoverCard.copyButton().dispatchEvent(new MouseEvent(reducedHoverCard.copyButton(),
                MouseEvent.MOUSE_ENTERED, System.currentTimeMillis(), 0, 2, 2, 0, false));
        check(reducedHoverCard.copyHoverProgress() == 1.0 && !reducedHoverCard.isAnimating(),
                "reduced motion copy hover jumps immediately");

        // Local surface/transparency/radius overrides, translucent and reduced fallbacks.
        AetherTheme glassOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON);
        AetherCodeCard glassCard = new AetherCodeCard(glassOn, "x", "text", "");
        glassCard.setSurfaceModeOverride(SurfaceMode.MICA);
        glassCard.setTransparencyOverride(TransparencyLevel.FROSTED);
        glassCard.setRadiusModeOverride(RadiusMode.SUBTLE);
        SurfaceStyle glassStyle = glassCard.resolveSurfaceStyle();
        check(glassStyle.surfaceMode() == SurfaceMode.MICA
                        && glassCard.effectiveTransparency() == TransparencyLevel.FROSTED
                        && glassCard.effectiveRadius(RadiusShape.PANEL) == 10
                        && glassStyle.translucent(),
                "code card local surface/transparency/radius overrides win");
        BufferedImage glassCardImg = render(glassCard, sampleW, sampleH);
        int glassCardAlpha = alpha(glassCardImg.getRGB(headerEmptyX, headerEmptyY));
        check(glassCardAlpha > 0 && glassCardAlpha < 255,
                "translucent code card surface has alpha (" + glassCardAlpha + ")");

        AetherTheme reducedOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON).withReducedTransparency(true);
        AetherCodeCard reducedCard = new AetherCodeCard(reducedOn, "x", "text", "");
        BufferedImage reducedCardImg = render(reducedCard, sampleW, sampleH);
        SurfaceStyle reducedStyle = reducedCard.resolveSurfaceStyle();
        check(!reducedStyle.translucent() && reducedStyle.blurRadius() == 0
                        && reducedStyle.fillOpacity() == 1.0,
                "reduced transparency code card resolves opaque no-blur surface");
        check(alpha(reducedCardImg.getRGB(headerEmptyX, headerEmptyY)) == 255,
                "reduced transparency code card stays opaque");

        // Radius none corner and disabled state.
        AetherCodeCard roundedCard = new AetherCodeCard(onTheme, "x", "text", "");
        AetherCodeCard squareCard = new AetherCodeCard(onTheme, "x", "text", "");
        squareCard.setRadiusModeOverride(RadiusMode.NONE);
        check(roundedCard.effectiveRadius(RadiusShape.PANEL) == 24
                        && squareCard.effectiveRadius(RadiusShape.PANEL) == 0,
                "code card radius modes follow PANEL bucket");
        BufferedImage roundedCardImg = render(roundedCard, sampleW, sampleH);
        BufferedImage squareCardImg = render(squareCard, sampleW, sampleH);
        check(alpha(squareCardImg.getRGB(chrome + 2, chrome + 2))
                        > alpha(roundedCardImg.getRGB(chrome + 2, chrome + 2)),
                "code card radius none fills outer corner more than default radius");
        AetherCodeCard disabledCard = new AetherCodeCard(onTheme, "a.java", "java", "class A {}");
        disabledCard.setEnabled(false);
        BufferedImage disabledCardImg = render(disabledCard);
        check(maxAlpha(disabledCardImg) > 40 && maxAlpha(disabledCardImg) <= 160,
                "disabled code card rendered at reduced alpha (" + maxAlpha(disabledCardImg) + ")");
        int disabledCopies = disabledCard.isCopied() ? 1 : 0;
        disabledCard.performCopy();
        check(!disabledCard.isCopied() && disabledCopies == 0,
                "disabled code card ignores copy action");
    }

    // ------------------------------------------------------------------ rendering: chart

    private static void verifyChart() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CARD_CHROME;
        int inset = chrome + theme.density().cardPadding();
        AetherChart chart = new AetherChart(theme);
        check(chart.type() == AetherChart.Type.LINE && chart.title().equals("趋势")
                        && chart.unit().isEmpty() && chart.labels().isEmpty()
                        && chart.seriesCount() == 0 && chart.selectedIndex() == -1
                        && chart.visibleSeriesCount() == 0 && !chart.isDataExpanded()
                        && !chart.isAnimate() && !chart.isContainerSurfaceVisible()
                        && chart.effectiveRadius(RadiusShape.PANEL) == 24,
                "chart defaults match Web options and container OFF");
        check(AetherChart.Type.fromKey("line") == AetherChart.Type.LINE
                        && AetherChart.Type.fromKey("area") == AetherChart.Type.AREA
                        && AetherChart.Type.fromKey("bar") == AetherChart.Type.BAR
                        && AetherChart.Type.fromKey("sparkline") == AetherChart.Type.SPARKLINE
                        && AetherChart.Type.LINE.key().equals("line")
                        && AetherChart.Type.SPARKLINE.key().equals("sparkline"),
                "chart types parse Web keys");
        boolean badTypeKey = false;
        try {
            AetherChart.Type.fromKey("pie");
        } catch (IllegalArgumentException expected) {
            badTypeKey = true;
        }
        check(badTypeKey, "chart rejects unsupported type key");
        check(AetherChart.seriesColorRole(0) == ColorRole.DATA_BLUE
                        && AetherChart.seriesColorRole(1) == ColorRole.DATA_ROSE
                        && AetherChart.seriesColorRole(2) == ColorRole.DATA_TEAL
                        && AetherChart.seriesColorRole(3) == ColorRole.DATA_SLATE,
                "chart series use palette data colours in order");
        check(chart.isFocusable()
                        && chart.getAccessibleContext().getAccessibleName().equals("趋势"),
                "chart is focusable with a default accessible name");

        Dimension emptyPref = chart.getPreferredSize();
        check(emptyPref.width == AetherChart.MIN_CONTENT_WIDTH + inset * 2,
                "empty chart preferred width honours minimum content width");
        BufferedImage emptyImg = render(chart, emptyPref.width, emptyPref.height);
        check(nonEmpty(emptyImg), "empty chart renders title and readout");
        check(countNear(emptyImg, theme.color(ColorRole.MUTED), 45, 80) > 5,
                "empty chart readout uses muted colour");
        check(!chart.isDataToggleVisible() && chart.dataTableRows().isEmpty()
                        && chart.dataToggleBounds() == null && chart.plotBounds() == null
                        && chart.dataSummary().contains(AetherChart.EMPTY_TEXT),
                "empty chart hides plot, data toggle and table projection");

        List<String> labels = List.of("09:00", "09:05", "09:10");
        List<AetherChart.Series> series = List.of(
                new AetherChart.Series("搜索", 120.0, 132.0, null),
                new AetherChart.Series("认证", 88.0, Double.NaN, 95.0));
        chart.setData(labels, series);
        check(chart.labels().equals(labels) && chart.seriesCount() == 2
                        && chart.seriesName(0).equals("搜索") && chart.seriesName(1).equals("认证"),
                "chart setData stores labels and series");
        check(chart.valueAt(0, 0) == 120.0 && chart.valueAt(0, 2) == null
                        && chart.valueAt(1, 1) == null && chart.seriesValues(0).get(2) == null
                        && new AetherChart.Series("s", 1.0, 2.0).valueCount() == 2
                        && new AetherChart.Series("s", List.of(1.0, 2.0)).valueAt(1) == 2.0,
                "chart normalises missing samples and Series supports varargs/list");
        check(chart.selectedIndex() == 2, "chart selects last sample after data update");

        boolean tooMany = false;
        try {
            chart.setData(labels, List.of(
                    new AetherChart.Series("a", 1.0, 2.0, 3.0),
                    new AetherChart.Series("b", 1.0, 2.0, 3.0),
                    new AetherChart.Series("c", 1.0, 2.0, 3.0),
                    new AetherChart.Series("d", 1.0, 2.0, 3.0),
                    new AetherChart.Series("e", 1.0, 2.0, 3.0)));
        } catch (IllegalArgumentException expected) {
            tooMany = true;
        }
        check(tooMany && chart.labels().equals(labels) && chart.seriesCount() == 2,
                "chart rejects more than four series and keeps previous data");
        boolean duplicate = false;
        try {
            chart.setData(labels, List.of(
                    new AetherChart.Series("搜索", 1.0, 2.0, 3.0),
                    new AetherChart.Series("搜索", 4.0, 5.0, 6.0)));
        } catch (IllegalArgumentException expected) {
            duplicate = true;
        }
        check(duplicate && chart.seriesCount() == 2 && chart.seriesName(0).equals("搜索"),
                "chart rejects duplicate series names and keeps previous data");
        boolean blankName = false;
        try {
            chart.setData(labels, List.of(new AetherChart.Series("  ", 1.0, 2.0, 3.0)));
        } catch (IllegalArgumentException expected) {
            blankName = true;
        }
        check(blankName && chart.seriesCount() == 2,
                "chart rejects blank series names and keeps previous data");
        boolean mismatch = false;
        try {
            chart.setData(labels, List.of(new AetherChart.Series("搜索", 1.0, 2.0)));
        } catch (IllegalArgumentException expected) {
            mismatch = true;
        }
        check(mismatch && chart.seriesCount() == 2,
                "chart rejects series length mismatch and keeps previous data");
        boolean nullTypeData = false;
        try {
            chart.setData(null, labels, series);
        } catch (IllegalArgumentException expected) {
            nullTypeData = true;
        }
        boolean nullTypeSetter = false;
        try {
            chart.setType(null);
        } catch (IllegalArgumentException expected) {
            nullTypeSetter = true;
        }
        check(nullTypeData && nullTypeSetter && chart.type() == AetherChart.Type.LINE
                        && chart.seriesCount() == 2,
                "chart rejects null type updates and keeps previous state");
        chart.setData(List.of("x"), List.of(
                new AetherChart.Series("inf", Double.POSITIVE_INFINITY)));
        check(chart.valueAt(0, 0) == null
                        && chart.dataTableRows().get(0)[1].equals(AetherChart.MISSING_TEXT),
                "chart treats infinity as missing");
        chart.setData(labels, series);

        check(chart.dataTableHeader().equals(List.of("时间", "搜索", "认证")),
                "chart data table header includes time and series names");
        List<String[]> tableRows = chart.dataTableRows();
        check(tableRows.size() == 3 && tableRows.get(0)[0].equals("09:00")
                        && tableRows.get(0)[1].equals("120")
                        && tableRows.get(2)[1].equals(AetherChart.MISSING_TEXT)
                        && tableRows.get(1)[2].equals(AetherChart.MISSING_TEXT),
                "chart data table rows format values and missing markers");
        chart.setUnit(" ms");
        check(chart.dataTableRows().get(0)[1].equals("120 ms")
                        && chart.displayTitle().equals("趋势 · ms")
                        && chart.getAccessibleContext().getAccessibleName().equals("趋势 · ms")
                        && chart.dataSummary().contains("搜索: 120 ms")
                        && chart.dataSummary().contains(AetherChart.MISSING_TEXT),
                "chart unit updates formatting, heading and accessible summary");
        chart.setTitle("接口 P95");
        check(chart.title().equals("接口 P95") && chart.displayTitle().equals("接口 P95 · ms"),
                "chart title setter updates heading");

        chart.getActionMap().get("aether-chart-first").actionPerformed(null);
        check(chart.selectedIndex() == 0, "chart Home action selects first sample");
        check(chart.accessibleValueText().contains("09:00")
                        && chart.accessibleValueText().contains("搜索: 120 ms")
                        && chart.accessibleValueText().contains("认证: 88 ms")
                        && chart.readoutValues().equals(List.of("09:00", "搜索: 120 ms", "认证: 88 ms")),
                "chart accessible value text and readout follow selected sample");
        chart.getActionMap().get("aether-chart-next").actionPerformed(null);
        check(chart.selectedIndex() == 1, "chart next action moves selection");
        chart.getActionMap().get("aether-chart-prev").actionPerformed(null);
        chart.getActionMap().get("aether-chart-prev").actionPerformed(null);
        check(chart.selectedIndex() == 0, "chart previous action clamps at first sample");
        chart.getActionMap().get("aether-chart-last").actionPerformed(null);
        check(chart.selectedIndex() == 2, "chart End action selects last sample");
        chart.selectIndex(0);

        Dimension pref = chart.getPreferredSize();
        BufferedImage offImg = render(chart, pref.width, pref.height);
        check(nonEmpty(offImg), "chart renders title, axes, traces and readout");
        check(countNear(offImg, theme.color(ColorRole.DATA_BLUE), 70, 120) > 5,
                "chart first series renders with data blue");
        check(countNear(offImg, theme.color(ColorRole.DATA_ROSE), 70, 120) > 5,
                "chart second series renders with data rose");
        check(countNear(offImg, theme.color(ColorRole.TEXT), 50, 120) > 10,
                "chart draws title and readout in text colour");
        check(countNear(offImg, theme.color(ColorRole.MUTED), 45, 80) > 5,
                "chart draws axis labels in muted colour");
        int surfaceX = pref.width / 2;
        int surfaceY = chrome + 4;
        check(alpha(offImg.getRGB(surfaceX, surfaceY)) == 0,
                "OFF chart paints no root surface or shadow");
        check(!containsOpaqueColor(offImg, theme.color(ColorRole.BORDER)),
                "chart draws no solid border");

        AetherTheme onTheme = theme.withContainerMode(ContainerMode.ON);
        AetherChart onChart = new AetherChart(onTheme);
        onChart.setData(labels, series);
        onChart.setTitle("接口 P95");
        onChart.setUnit(" ms");
        check(onChart.isContainerSurfaceVisible() && onChart.getPreferredSize().equals(pref),
                "container ON keeps chart layout and preferred size");
        BufferedImage onImg = render(onChart, pref.width, pref.height);
        check(alpha(onImg.getRGB(surfaceX, surfaceY)) == 255,
                "ON chart paints opaque surface in solid fallback");
        check(alpha(onImg.getRGB(pref.width - chrome - 4, pref.height - chrome + 5)) > 0,
                "ON chart paints outward shadow");

        AetherChart localOn = new AetherChart(theme);
        localOn.setData(labels, series);
        localOn.setTitle("接口 P95");
        localOn.setUnit(" ms");
        localOn.setContainerModeOverride(ContainerMode.ON);
        check(localOn.isContainerSurfaceVisible()
                        && alpha(render(localOn, pref.width, pref.height)
                        .getRGB(surfaceX, surfaceY)) == 255,
                "chart local ON overrides global OFF");
        AetherChart localOff = new AetherChart(onTheme);
        localOff.setData(labels, series);
        localOff.setTitle("接口 P95");
        localOff.setUnit(" ms");
        localOff.setContainerModeOverride(ContainerMode.OFF);
        check(!localOff.isContainerSurfaceVisible()
                        && alpha(render(localOff, pref.width, pref.height)
                        .getRGB(surfaceX, surfaceY)) == 0,
                "chart local OFF clears surface under global ON");
        localOff.setContainerModeOverride(null);
        check(localOff.effectiveContainerMode() == ContainerMode.ON
                        && alpha(render(localOff, pref.width, pref.height)
                        .getRGB(surfaceX, surfaceY)) == 255,
                "clearing chart container override restores global ON");

        AetherChart typeChart = new AetherChart(theme);
        typeChart.setData(labels, series);
        BufferedImage lineImg = render(typeChart);
        typeChart.setType(AetherChart.Type.AREA);
        check(typeChart.type() == AetherChart.Type.AREA, "chart setType switches to area");
        BufferedImage areaImg = render(typeChart);
        check(diffPixels(lineImg, areaImg) > 20, "chart type switch changes line/area render");
        typeChart.setType(AetherChart.Type.BAR);
        BufferedImage barImg = render(typeChart);
        check(diffPixels(areaImg, barImg) > 20, "chart type switch changes area/bar render");
        typeChart.setType(AetherChart.Type.SPARKLINE);
        check(typeChart.type() == AetherChart.Type.SPARKLINE
                        && typeChart.getPreferredSize().height < pref.height,
                "sparkline switches type and shortens preferred height");
        BufferedImage sparkImg = render(typeChart);
        check(diffPixels(barImg, sparkImg) > 20 && nonEmpty(sparkImg),
                "chart type switch changes sparkline render");
        check(typeChart.plotBounds() != null
                        && typeChart.plotBounds().height == AetherChart.SPARKLINE_PLOT_HEIGHT,
                "sparkline uses 4rem plot height");

        AetherChart broken = new AetherChart(theme);
        broken.setData(labels, List.of(new AetherChart.Series("s", 10.0, null, 30.0)));
        AetherChart connected = new AetherChart(theme);
        connected.setData(labels, List.of(new AetherChart.Series("s", 10.0, 20.0, 30.0)));
        check(diffPixels(render(broken), render(connected)) > 10,
                "missing sample breaks line trace");
        AetherChart single = new AetherChart(theme);
        single.setData(labels, List.of(new AetherChart.Series("s", null, 20.0, null)));
        check(nonEmpty(render(single)), "single-sample segment renders point");

        AetherChart legend = new AetherChart(theme);
        legend.setData(List.of("a", "b", "c"), List.of(
                new AetherChart.Series("一", 10.0, 20.0, 30.0),
                new AetherChart.Series("二", 5.0, 15.0, 25.0),
                new AetherChart.Series("三", 12.0, 8.0, 18.0),
                new AetherChart.Series("四", 3.0, 9.0, 14.0)));
        BufferedImage legendImg = render(legend);
        check(countNear(legendImg, theme.color(ColorRole.DATA_BLUE), 70, 120) > 3
                        && countNear(legendImg, theme.color(ColorRole.DATA_ROSE), 70, 120) > 3
                        && countNear(legendImg, theme.color(ColorRole.DATA_TEAL), 70, 120) > 3
                        && countNear(legendImg, theme.color(ColorRole.DATA_SLATE), 70, 120) > 3,
                "four legend series render with data palette colours");
        Rectangle legendBounds = legend.legendBounds(1);
        check(legendBounds != null && legendBounds.width >= 44 && legendBounds.height == 44,
                "chart legend item honours minimum 44px height");
        check(legend.isSeriesVisible(1), "chart series visible by default");
        BufferedImage beforeToggle = render(legend);
        dispatchClick(legend, legendBounds.x + 5, legendBounds.y + 5);
        check(!legend.isSeriesVisible(1) && legend.visibleSeriesCount() == 3,
                "chart legend click hides series via bounds");
        BufferedImage hiddenImg = render(legend);
        check(diffPixels(beforeToggle, hiddenImg) > 10
                        && countNear(hiddenImg, theme.color(ColorRole.DATA_ROSE), 70, 120)
                        < countNear(beforeToggle, theme.color(ColorRole.DATA_ROSE), 70, 120),
                "hidden legend series removes rose trace");
        check(legend.toggleSeries(1) && legend.isSeriesVisible(1),
                "chart toggleSeries restores visibility");
        legend.setSeriesVisible(0, false);
        legend.setSeriesVisible(1, false);
        legend.setSeriesVisible(2, false);
        check(legend.visibleSeriesCount() == 1 && legend.isSeriesVisible(3)
                        && legend.setSeriesVisible(3, false) && legend.isSeriesVisible(3),
                "chart keeps at least one visible series");
        check(legend.setSeriesVisible(0, true) && legend.visibleSeriesCount() == 2,
                "chart can show a hidden series again");
        boolean badToggle = false;
        try {
            legend.toggleSeries(9);
        } catch (IllegalArgumentException expected) {
            badToggle = true;
        }
        check(badToggle, "chart rejects out-of-range legend toggle");
        legend.setData(List.of("a", "b", "c"), List.of(
                new AetherChart.Series("四", 3.0, 9.0, 14.0),
                new AetherChart.Series("二", 5.0, 15.0, 25.0),
                new AetherChart.Series("一", 10.0, 20.0, 30.0)));
        check(!legend.isSeriesVisible(1) && legend.isSeriesVisible(0),
                "hidden legend state follows stable series name on reorder");
        legend.setData(List.of("a", "b", "c"), List.of(
                new AetherChart.Series("二", 5.0, 15.0, 25.0),
                new AetherChart.Series("一", 10.0, 20.0, 30.0)));
        check(!legend.isSeriesVisible(0),
                "hidden legend state persists when series still present");
        legend.setData(List.of("a", "b", "c"), List.of(
                new AetherChart.Series("一", 10.0, 20.0, 30.0)));
        legend.setData(List.of("a", "b", "c"), List.of(
                new AetherChart.Series("一", 10.0, 20.0, 30.0),
                new AetherChart.Series("二", 5.0, 15.0, 25.0)));
        check(legend.isSeriesVisible(1), "re-added series defaults to visible");

        AetherChart tableChart = new AetherChart(theme);
        tableChart.setData(labels, series);
        tableChart.setTitle("接口 P95");
        tableChart.setUnit(" ms");
        Dimension collapsed = tableChart.getPreferredSize();
        BufferedImage collapsedImg = render(tableChart, collapsed.width, collapsed.height);
        Rectangle toggleBounds = tableChart.dataToggleBounds();
        check(toggleBounds != null && tableChart.isDataToggleVisible()
                        && !tableChart.isDataExpanded()
                        && tableChart.dataToggleProgress() == 0.0,
                "chart data toggle starts closed with bounds");
        dispatchClick(tableChart, toggleBounds.x + 8, toggleBounds.y + toggleBounds.height / 2);
        check(tableChart.isDataExpanded(), "chart toggle click expands data table");
        boolean toggleDone = waitUntil(() -> !tableChart.isAnimating()
                && tableChart.dataToggleProgress() >= 0.999, 1500);
        check(toggleDone, "chart data toggle arrow transition completes");
        Dimension expanded = tableChart.getPreferredSize();
        check(expanded.height > collapsed.height,
                "expanded data table increases preferred height");
        BufferedImage expandedImg = render(tableChart, expanded.width, expanded.height);
        check(diffPixels(collapsedImg, expandedImg) > 100,
                "expanded chart renders data table projection");
        check(tableChart.dataTableRows().size() == 3 && tableChart.dataTableHeader().size() == 3
                        && tableChart.dataTableRows().get(2)[1].equals(AetherChart.MISSING_TEXT),
                "data table projection includes all series and missing markers");
        tableChart.setSeriesVisible(0, false);
        check(tableChart.dataTableRows().get(0)[1].equals("120 ms"),
                "data table projection keeps hidden series columns");
        tableChart.getActionMap().get("aether-chart-toggle-data").actionPerformed(null);
        check(!tableChart.isDataExpanded(), "chart keyboard action collapses data table");
        boolean collapseDone = waitUntil(() -> !tableChart.isAnimating()
                && tableChart.dataToggleProgress() <= 0.001, 1500);
        check(collapseDone, "chart data toggle collapse transition completes");

        AetherChart arrowChart = new AetherChart(theme);
        arrowChart.setData(labels, series);
        arrowChart.setTitle("接口 P95");
        arrowChart.setUnit(" ms");
        BufferedImage arrowClosed = render(arrowChart, collapsed.width, collapsed.height);
        arrowChart.setDataToggleProgress(0.5);
        BufferedImage arrowMid = render(arrowChart, collapsed.width, collapsed.height);
        check(diffPixels(arrowClosed, arrowMid) > 2,
                "mid data toggle progress rotates arrow");

        AetherTheme reducedTheme = theme.withReducedMotion(true);
        AetherChart reducedToggle = new AetherChart(reducedTheme);
        reducedToggle.setData(labels, series);
        render(reducedToggle);
        reducedToggle.toggleData();
        check(reducedToggle.isDataExpanded() && reducedToggle.dataToggleProgress() == 1.0
                        && !reducedToggle.isAnimating(),
                "reduced motion data toggle jumps immediately");

        AetherChart pointer = new AetherChart(theme);
        pointer.setData(List.of("a", "b", "c"),
                List.of(new AetherChart.Series("s", 1.0, 2.0, 3.0)));
        Dimension pointerPref = pointer.getPreferredSize();
        render(pointer, pointerPref.width, pointerPref.height);
        Rectangle plot = pointer.plotBounds();
        check(plot != null && plot.width > 100 && plot.height == AetherChart.MIN_PLOT_HEIGHT,
                "chart plot bounds follow minimum 12rem height");
        int midX = plot.x + 12 + (plot.width - 24) / 2;
        dispatchClick(pointer, midX, plot.y + plot.height / 2);
        check(pointer.selectedIndex() == 1, "chart plot click selects nearest sample");
        pointer.dispatchEvent(new MouseEvent(pointer, MouseEvent.MOUSE_MOVED,
                System.currentTimeMillis(), 0, plot.x + plot.width - 14,
                plot.y + plot.height / 2, 0, false));
        check(pointer.selectedIndex() == 2, "chart plot pointer move updates selection");

        AetherChart focusChart = new AetherChart(theme);
        focusChart.setData(labels, series);
        BufferedImage chartRestImg = render(focusChart);
        focusChart.setShowFocusRing(true);
        BufferedImage focusImg = render(focusChart);
        check(countDiffNear(focusImg, chartRestImg, theme.color(ColorRole.PRIMARY), 12, 64) > 5,
                "chart focus highlight uses primary colour");

        AetherChart anim = new AetherChart(theme);
        anim.setAnimate(true);
        anim.setData(labels, series);
        check(anim.isAnimating() && anim.refreshProgress() < 0.999,
                "chart animate opt-in starts refresh fade");
        boolean refreshDone = waitUntil(() -> !anim.isAnimating()
                && anim.refreshProgress() >= 0.999, 1500);
        check(refreshDone, "chart refresh fade completes");
        anim.setRefreshProgress(0.0);
        BufferedImage fadeStart = render(anim, anim.getPreferredSize().width,
                anim.getPreferredSize().height);
        anim.setRefreshProgress(1.0);
        BufferedImage fadeEnd = render(anim, anim.getPreferredSize().width,
                anim.getPreferredSize().height);
        check(diffPixels(fadeStart, fadeEnd) > 10,
                "chart refresh progress changes trace opacity");
        AetherChart reducedAnim = new AetherChart(reducedTheme);
        reducedAnim.setAnimate(true);
        reducedAnim.setData(labels, series);
        check(reducedAnim.refreshProgress() == 1.0 && !reducedAnim.isAnimating(),
                "reduced motion chart refresh jumps to full opacity");

        AetherTheme glassOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON);
        AetherChart glass = new AetherChart(glassOn);
        glass.setData(labels, series);
        glass.setTitle("接口 P95");
        glass.setUnit(" ms");
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        glass.setTransparencyOverride(TransparencyLevel.FROSTED);
        glass.setRadiusModeOverride(RadiusMode.SUBTLE);
        SurfaceStyle glassStyle = glass.resolveSurfaceStyle();
        check(glassStyle.surfaceMode() == SurfaceMode.MICA
                        && glass.effectiveTransparency() == TransparencyLevel.FROSTED
                        && glass.effectiveRadius(RadiusShape.PANEL) == 10
                        && glassStyle.translucent(),
                "chart local surface/transparency/radius overrides win");
        BufferedImage glassImg = render(glass, pref.width, pref.height);
        int glassAlpha = alpha(glassImg.getRGB(surfaceX, surfaceY));
        check(glassAlpha > 0 && glassAlpha < 255,
                "translucent chart surface has alpha (" + glassAlpha + ")");

        AetherTheme reducedOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON).withReducedTransparency(true);
        AetherChart reducedChart = new AetherChart(reducedOn);
        reducedChart.setData(labels, series);
        reducedChart.setTitle("接口 P95");
        reducedChart.setUnit(" ms");
        SurfaceStyle reducedStyle = reducedChart.resolveSurfaceStyle();
        BufferedImage reducedImg = render(reducedChart, pref.width, pref.height);
        check(!reducedStyle.translucent() && reducedStyle.blurRadius() == 0
                        && reducedStyle.fillOpacity() == 1.0,
                "reduced transparency chart resolves opaque no-blur surface");
        check(alpha(reducedImg.getRGB(surfaceX, surfaceY)) == 255,
                "reduced transparency chart surface stays opaque");

        AetherChart rounded = new AetherChart(onTheme);
        rounded.setData(labels, series);
        rounded.setTitle("接口 P95");
        rounded.setUnit(" ms");
        AetherChart square = new AetherChart(onTheme);
        square.setData(labels, series);
        square.setTitle("接口 P95");
        square.setUnit(" ms");
        square.setRadiusModeOverride(RadiusMode.NONE);
        check(rounded.effectiveRadius(RadiusShape.PANEL) == 24
                        && square.effectiveRadius(RadiusShape.PANEL) == 0,
                "chart radius modes follow PANEL bucket");
        BufferedImage roundedImg = render(rounded, pref.width, pref.height);
        BufferedImage squareImg = render(square, pref.width, pref.height);
        check(alpha(squareImg.getRGB(chrome + 2, chrome + 2))
                        > alpha(roundedImg.getRGB(chrome + 2, chrome + 2)),
                "chart radius none fills outer corner more than default radius");

        AetherChart disabledChart = new AetherChart(onTheme);
        disabledChart.setData(labels, series);
        disabledChart.setTitle("接口 P95");
        disabledChart.setUnit(" ms");
        disabledChart.setEnabled(false);
        BufferedImage disabledImg = render(disabledChart, pref.width, pref.height);
        check(maxAlpha(disabledImg) > 40 && maxAlpha(disabledImg) <= 160,
                "disabled chart rendered at reduced alpha (" + maxAlpha(disabledImg) + ")");
        int beforeDisabledSelected = disabledChart.selectedIndex();
        disabledChart.getActionMap().get("aether-chart-first").actionPerformed(null);
        disabledChart.getActionMap().get("aether-chart-toggle-data").actionPerformed(null);
        check(disabledChart.selectedIndex() == beforeDisabledSelected
                        && !disabledChart.isDataExpanded(),
                "disabled chart ignores keyboard actions");
        Rectangle disabledLegend = disabledChart.legendBounds(1);
        dispatchClick(disabledChart, disabledLegend.x + 5, disabledLegend.y + 5);
        check(disabledChart.isSeriesVisible(1), "disabled chart ignores legend clicks");
    }

    // ------------------------------------------------------------------ rendering: path list editor

    private static void verifyPathListEditor() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CARD_CHROME;
        AetherPathListEditor editor = new AetherPathListEditor(theme);
        check(editor.label().equals("路径") && editor.placeholder().equals("输入目录或文件路径")
                        && editor.addLabel().equals("添加") && editor.listLabel().equals("路径列表")
                        && editor.editLabel().equals("编辑") && editor.removeLabel().equals("移除")
                        && editor.saveLabel().equals("保存") && editor.cancelLabel().equals("取消")
                        && editor.emptyTitle().equals("还没有路径")
                        && editor.emptyDescription().equals("输入目录或文件路径后点击「添加」。")
                        && editor.emptyError().equals("请输入路径。"),
                "path list editor defaults match Web options");
        check(editor.itemCount() == 0 && editor.renderedRowCount() == 0
                        && editor.isEmptyStateVisible() && !editor.hasLeavingRows()
                        && editor.editingIndex() == -1 && !editor.isEditing()
                        && !editor.isErrorVisible() && editor.errorProgress() == 0.0
                        && editor.statusMessage().isEmpty() && editor.items().isEmpty(),
                "path list editor starts empty with no editing or error");
        check(!editor.isContainerSurfaceVisible()
                        && editor.effectiveRadius(RadiusShape.PANEL) == 24,
                "path list editor defaults to container OFF with PANEL radius");
        check(editor.getAccessibleContext().getAccessibleName().equals("路径")
                        && editor.inputField().getAccessibleContext().getAccessibleName().equals("路径")
                        && editor.addButton().getAccessibleContext().getAccessibleName().equals("添加"),
                "path editor exposes accessible names for root, input and add button");

        Dimension emptyPref = editor.getPreferredSize();
        BufferedImage emptyImg = render(editor, emptyPref.width, emptyPref.height);
        check(nonEmpty(emptyImg), "empty path list editor renders header, adder and empty state");
        check(countNear(emptyImg, theme.color(ColorRole.MUTED), 45, 80) > 5,
                "empty path state description and count use muted colour");
        check(!containsOpaqueColor(emptyImg, theme.color(ColorRole.BORDER)),
                "path list editor draws no solid border");
        int surfaceX = emptyPref.width / 2;
        int surfaceY = chrome + 4;
        check(alpha(emptyImg.getRGB(surfaceX, surfaceY)) == 0,
                "OFF path list editor paints no root surface or shadow");

        AtomicReference<List<String>> changedItems = new AtomicReference<>();
        AtomicInteger changeCalls = new AtomicInteger();
        editor.setOnChange(list -> {
            changedItems.set(list);
            changeCalls.incrementAndGet();
        });
        editor.inputField().setText("  /data/library  ");
        editor.inputField().fireActionPerformed();
        check(editor.itemCount() == 1 && editor.items().equals(List.of("/data/library"))
                        && !editor.isEmptyStateVisible() && editor.renderedRowCount() == 1
                        && editor.countText().equals("1 项")
                        && editor.statusMessage().equals("已添加 /data/library")
                        && editor.inputField().text().isEmpty(),
                "path editor adds trimmed item on Enter and clears input");
        check(changeCalls.get() == 1 && changedItems.get().equals(List.of("/data/library")),
                "path editor onChange receives added items copy");
        check(editor.rowStates().size() == 1 && editor.rowStates().get(0).entering()
                        && editor.rowStates().get(0).enterProgress() < 0.999
                        && editor.isAnimating(),
                "new path row starts enter transition state");
        boolean enterDone = waitUntil(() -> !editor.isAnimating()
                && editor.rowStates().get(0).enterProgress() >= 0.999
                && !editor.rowStates().get(0).entering(), 1500);
        check(enterDone, "path row enter transition completes");

        editor.inputField().setText("/mnt/archive");
        editor.addButton().doClick();
        check(editor.itemCount() == 2
                        && editor.items().equals(List.of("/data/library", "/mnt/archive"))
                        && changeCalls.get() == 2,
                "path editor add button adds item");
        check(waitUntil(() -> editor.renderedRowCount() == 2
                && editor.rowStates().stream().allMatch(s -> s.enterProgress() >= 0.999),
                1500), "second path row enter transition completes");

        editor.inputField().setText("   ");
        editor.inputField().fireActionPerformed();
        check(editor.itemCount() == 2 && editor.isErrorVisible()
                        && editor.inputField().isInvalid()
                        && editor.errorMessage().equals("请输入路径。")
                        && editor.statusMessage().equals("请输入路径。")
                        && changeCalls.get() == 2,
                "blank add shows error and keeps item list");
        check(editor.errorProgress() < 0.999 && editor.isErrorAnimating(),
                "path error starts transition");
        boolean errorDone = waitUntil(() -> !editor.isErrorAnimating()
                && editor.errorProgress() >= 0.999, 1500);
        check(errorDone, "path error transition completes");
        Dimension errorPref = editor.getPreferredSize();
        BufferedImage errorImg = render(editor, errorPref.width, errorPref.height);
        check(countNear(errorImg, theme.color(ColorRole.DANGER), 50, 100) > 3,
                "error message uses danger colour");
        editor.inputField().setText("/data/incoming");
        check(!editor.inputField().isInvalid(), "typing clears input invalid state");
        check(waitUntil(() -> !editor.isErrorVisible() && editor.errorProgress() <= 0.001
                && editor.errorMessage().isEmpty(), 1500), "error clears after typing");
        editor.inputField().fireActionPerformed();
        check(editor.itemCount() == 3 && editor.items().get(2).equals("/data/incoming")
                        && editor.statusMessage().equals("已添加 /data/incoming"),
                "path editor adds third item after error cleared");
        check(waitUntil(() -> editor.renderedRowCount() == 3
                && editor.rowStates().stream().allMatch(s -> s.enterProgress() >= 0.999),
                1500), "third path row enter transition completes");

        check(editor.editButton(0).getAccessibleContext().getAccessibleRole() == AccessibleRole.PUSH_BUTTON
                        && editor.editButton(0).getAccessibleContext().getAccessibleName()
                        .equals("编辑 /data/library")
                        && editor.removeButton(1).getAccessibleContext().getAccessibleName()
                        .equals("移除 /mnt/archive"),
                "path row action buttons expose push button role and accessible names");

        Dimension rowsPref = editor.getPreferredSize();
        BufferedImage rowsImg = render(editor, rowsPref.width, rowsPref.height);
        check(nonEmpty(rowsImg), "path list editor renders rows");
        AetherPathListEditor.RowState firstState = editor.rowStates().get(0);
        check(firstState.value().equals("/data/library") && !firstState.editing()
                        && !firstState.leaving() && !firstState.entering()
                        && firstState.enterProgress() == 1.0
                        && firstState.editProgress() == 0.0 && firstState.leaveProgress() == 0.0
                        && firstState.hoverProgress() == 0.0,
                "settled path row state fields are at rest");
        Rectangle row0 = editor.rowBounds(0);
        Rectangle row1 = editor.rowBounds(1);
        check(row0 != null && row1 != null && row1.y > row0.y
                        && row1.y == row0.y + row0.height + Tokens.SPACING[0],
                "path row bounds stack with spacing token gap");
        int gapY = row0.y + row0.height + 2;
        check(alpha(rowsImg.getRGB(row0.x + row0.width / 2, gapY)) == 0,
                "OFF path row gaps stay transparent without row blur or shadow");

        BufferedImage hoverBase = render(editor, rowsPref.width, rowsPref.height);
        editor.editButton(0).dispatchEvent(new MouseEvent(editor.editButton(0),
                MouseEvent.MOUSE_ENTERED, System.currentTimeMillis(), 0, 2, 2, 0, false));
        check(waitUntil(() -> !editor.isAnimating()
                && editor.rowStates().get(0).hoverProgress() >= 0.999, 1500),
                "path row hover transition completes");
        BufferedImage hoverImg = render(editor, rowsPref.width, rowsPref.height);
        check(diffPixels(hoverBase, hoverImg) > 5, "path row hover changes row render");
        editor.editButton(0).dispatchEvent(new MouseEvent(editor.editButton(0),
                MouseEvent.MOUSE_EXITED, System.currentTimeMillis(), 0, 2, 2, 0, false));
        check(waitUntil(() -> !editor.isAnimating()
                && editor.rowStates().get(0).hoverProgress() <= 0.001, 1500),
                "path row hover returns to rest");

        BufferedImage pathFocusBase = render(editor, rowsPref.width, rowsPref.height);
        FocusEvent gain = new FocusEvent(editor.editButton(0), FocusEvent.FOCUS_GAINED);
        for (java.awt.event.FocusListener listener : editor.editButton(0).getFocusListeners()) {
            listener.focusGained(gain);
        }
        BufferedImage pathFocusImg = render(editor, rowsPref.width, rowsPref.height);
        check(countDiffNear(pathFocusImg, pathFocusBase, theme.color(ColorRole.PRIMARY), 30, 64) > 4,
                "path editor row button draws inset primary focus highlight");
        FocusEvent lost = new FocusEvent(editor.editButton(0), FocusEvent.FOCUS_LOST);
        for (java.awt.event.FocusListener listener : editor.editButton(0).getFocusListeners()) {
            listener.focusLost(lost);
        }

        int changesBeforeEdit = changeCalls.get();
        editor.editButton(0).doClick();
        check(editor.isEditing() && editor.editingIndex() == 0
                        && editor.rowStates().get(0).editing()
                        && editor.editInput() != null && editor.saveButton() != null
                        && editor.cancelButton() != null,
                "path row edit button enters inline edit state");
        check(editor.editInput().text().equals("/data/library")
                        && editor.editInput().getAccessibleContext().getAccessibleName()
                        .equals("编辑 /data/library")
                        && editor.saveButton().getAccessibleContext().getAccessibleName()
                        .equals("保存 /data/library")
                        && editor.cancelButton().getAccessibleContext().getAccessibleName()
                        .equals("取消"),
                "inline edit exposes current value and accessible names");
        check(editor.isAnimating() && editor.rowStates().get(0).editProgress() < 0.999,
                "path row edit transition state field is active");
        check(waitUntil(() -> !editor.isAnimating()
                && editor.rowStates().get(0).editProgress() >= 0.999, 1500),
                "path row edit transition completes");
        BufferedImage editingImg = render(editor, rowsPref.width, rowsPref.height);
        check(diffPixels(rowsImg, editingImg) > 20, "inline editing changes row render");

        BufferedImage saveRestImg = render(editor, rowsPref.width, rowsPref.height);
        FocusEvent saveGain = new FocusEvent(editor.saveButton(), FocusEvent.FOCUS_GAINED);
        for (java.awt.event.FocusListener listener : editor.saveButton().getFocusListeners()) {
            listener.focusGained(saveGain);
        }
        BufferedImage saveFocusImg = render(editor, rowsPref.width, rowsPref.height);
        Color saveHighlight = AetherPainter.focusHighlightColor(theme.color(ColorRole.PRIMARY),
                theme.color(ColorRole.ON_PRIMARY));
        check(countDiffComposite(saveFocusImg, saveRestImg, saveHighlight, 40, 180) > 2,
                "path editor primary save button draws contrast-adaptive inset focus highlight");
        FocusEvent saveLost = new FocusEvent(editor.saveButton(), FocusEvent.FOCUS_LOST);
        for (java.awt.event.FocusListener listener : editor.saveButton().getFocusListeners()) {
            listener.focusLost(saveLost);
        }

        editor.editInput().setText("   ");
        check(!editor.commitEdit() && editor.isEditing() && editor.editInput().isInvalid()
                        && editor.items().get(0).equals("/data/library")
                        && editor.statusMessage().equals("请输入路径。")
                        && changeCalls.get() == changesBeforeEdit,
                "blank edit save is rejected and keeps edit open");
        editor.editInput().setText(" /data/media ");
        editor.editInput().fireActionPerformed();
        check(!editor.isEditing() && editor.items().get(0).equals("/data/media")
                        && editor.rowStates().get(0).value().equals("/data/media")
                        && !editor.rowStates().get(0).editing()
                        && editor.statusMessage().equals("已更新 /data/media")
                        && changeCalls.get() == changesBeforeEdit + 1,
                "edit input Enter saves trimmed value and notifies change once");
        check(waitUntil(() -> !editor.isAnimating()
                && editor.rowStates().get(0).editProgress() <= 0.001, 1500),
                "path row edit transition returns to rest");

        check(editor.startEdit(1) && editor.isEditing() && editor.editingIndex() == 1,
                "path editor startEdit helper enters edit on indexed row");
        editor.editInput().setText("/changed");
        editor.editInput().textField().getActionMap().get("aether-path-cancel")
                .actionPerformed(null);
        check(!editor.isEditing() && editor.items().get(1).equals("/mnt/archive")
                        && changeCalls.get() == changesBeforeEdit + 1,
                "edit input Escape cancels without changing items or notifying");
        check(waitUntil(() -> !editor.isAnimating(), 1500),
                "cancelled edit transition settles");
        check(editor.startEdit(1) && editor.commitEdit(),
                "path edit unchanged commit succeeds");
        check(editor.statusMessage().equals("已更新 /data/media")
                        && changeCalls.get() == changesBeforeEdit + 1,
                "unchanged edit commit does not notify change or update status");
        waitUntil(() -> !editor.isAnimating(), 1500);
        editor.editButton(2).getActionMap().get("aether-path-activate").actionPerformed(null);
        check(editor.isEditing() && editor.editingIndex() == 2,
                "path row action buttons support keyboard activation");
        editor.cancelEdit();
        waitUntil(() -> !editor.isAnimating(), 1500);

        int changesBeforeRemove = changeCalls.get();
        String removedValue = editor.items().get(1);
        editor.removeButton(1).doClick();
        check(editor.itemCount() == 2
                        && editor.items().equals(List.of("/data/media", "/data/incoming"))
                        && editor.renderedRowCount() == 3 && editor.leavingRowCount() == 1
                        && editor.hasLeavingRows(),
                "row removal removes item immediately and keeps leaving row");
        check(editor.rowStates().get(1).leaving()
                        && editor.rowStates().get(1).value().equals(removedValue)
                        && editor.rowStates().get(1).leaveProgress() < 0.999,
                "removed row exposes leaving transition state fields");
        check(editor.statusMessage().equals("已移除 " + removedValue)
                        && changeCalls.get() == changesBeforeRemove + 1,
                "user removal announces status and notifies change once");
        check(waitUntil(() -> editor.leavingRowCount() == 0
                && editor.renderedRowCount() == 2 && !editor.isAnimating(), 1500),
                "leaving row is detached after transition");
        check(editor.rowStates().get(0).value().equals("/data/media")
                        && editor.rowStates().get(1).value().equals("/data/incoming")
                        && editor.removeButton(1).getAccessibleContext().getAccessibleName()
                        .equals("移除 /data/incoming"),
                "remaining rows reindex after removal");

        editor.removeItem(0);
        editor.removeItem(0);
        check(editor.itemCount() == 0 && editor.hasLeavingRows()
                        && !editor.isEmptyStateVisible(),
                "empty state stays hidden while removed rows are leaving");
        check(waitUntil(() -> editor.leavingRowCount() == 0
                && editor.renderedRowCount() == 0 && editor.isEmptyStateVisible(), 2000),
                "empty state returns after leaving rows finish");

        int changesBeforeAddHelper = changeCalls.get();
        check(editor.add("  /x  ") && editor.items().equals(List.of("/x"))
                        && changeCalls.get() == changesBeforeAddHelper + 1,
                "path editor add helper trims and notifies");
        check(!editor.add("   ") && editor.itemCount() == 1,
                "path editor add rejects blank value");
        check(editor.add("/x") && editor.items().equals(List.of("/x", "/x")),
                "path editor allows duplicate items");
        waitUntil(() -> !editor.isAnimating(), 1500);
        check(!editor.removeItem(5) && !editor.removeItem(-1),
                "path editor removeItem rejects out-of-range index");
        List<String> copy = editor.items();
        copy.add("/mutated");
        check(editor.itemCount() == 2, "path editor items returns a defensive copy");
        boolean badItems = false;
        try {
            editor.setItems(java.util.Arrays.asList("/ok", null));
        } catch (IllegalArgumentException expected) {
            badItems = true;
        }
        check(badItems && editor.items().equals(List.of("/x", "/x")),
                "path editor rejects non-string items and keeps list");
        int changesBeforeSetItems = changeCalls.get();
        editor.setItems(java.util.Arrays.asList(" /a ", "", "  ", "/b"));
        check(editor.items().equals(List.of("/a", "/b")) && editor.itemCount() == 2
                        && changeCalls.get() == changesBeforeSetItems + 1,
                "path editor setItems trims filters blanks and notifies once");
        int changesBeforeRemoveItem = changeCalls.get();
        editor.removeItem(0);
        check(changeCalls.get() == changesBeforeRemoveItem + 1 && editor.itemCount() == 1,
                "programmatic removeItem notifies change once");
        waitUntil(() -> !editor.isAnimating(), 1500);
        editor.setItems(null);
        check(editor.itemCount() == 0 && editor.isEmptyStateVisible(),
                "path editor setItems(null) clears items");

        AetherTheme reducedTheme = theme.withReducedMotion(true);
        AetherPathListEditor reducedEditor = new AetherPathListEditor(reducedTheme,
                List.of("/r/a", "/r/b"));
        check(reducedEditor.itemCount() == 2 && reducedEditor.renderedRowCount() == 2
                        && !reducedEditor.isAnimating()
                        && reducedEditor.rowStates().get(0).enterProgress() == 1.0,
                "reduced motion initial rows settle immediately");
        reducedEditor.inputField().setText("   ");
        reducedEditor.inputField().fireActionPerformed();
        check(reducedEditor.isErrorVisible() && reducedEditor.errorProgress() == 1.0
                        && !reducedEditor.isAnimating(),
                "reduced motion error appears immediately");
        reducedEditor.inputField().setText("/r/c");
        check(!reducedEditor.isErrorVisible() && reducedEditor.errorProgress() == 0.0
                        && !reducedEditor.isAnimating(),
                "reduced motion error clears immediately");
        reducedEditor.add("/r/c");
        check(reducedEditor.rowStates().get(2).enterProgress() == 1.0
                        && !reducedEditor.rowStates().get(2).entering()
                        && !reducedEditor.isAnimating(),
                "reduced motion new row enters immediately");
        reducedEditor.removeItem(0);
        check(reducedEditor.leavingRowCount() == 0 && reducedEditor.renderedRowCount() == 2
                        && reducedEditor.items().equals(List.of("/r/b", "/r/c")),
                "reduced motion removal detaches row immediately");

        AetherPathListEditor disabled = new AetherPathListEditor(theme,
                List.of("/d/a", "/d/b"));
        Dimension disabledPref = disabled.getPreferredSize();
        BufferedImage enabledImg = render(disabled, disabledPref.width, disabledPref.height);
        disabled.startEdit(0);
        check(disabled.isEditing(), "path editor enters edit before disabling");
        disabled.setDisabled(true);
        check(disabled.isDisabled() && !disabled.isEnabled()
                        && !disabled.isEditing()
                        && !disabled.inputField().isEnabled()
                        && !disabled.addButton().isEnabled()
                        && !disabled.editButton(0).isEnabled()
                        && !disabled.removeButton(0).isEnabled(),
                "disabling path editor cancels edit and disables controls");
        BufferedImage disabledImg = render(disabled, disabledPref.width, disabledPref.height);
        check(diffPixels(enabledImg, disabledImg) > 20,
                "disabled path editor dims rows and controls");
        disabled.inputField().setText("/nope");
        disabled.inputField().fireActionPerformed();
        check(disabled.itemCount() == 2 && !disabled.startEdit(0),
                "disabled path editor ignores add and edit requests");
        disabled.setDisabled(false);
        check(!disabled.isDisabled() && disabled.inputField().isEnabled()
                        && disabled.editButton(0).isEnabled()
                        && disabled.removeButton(0).isEnabled(),
                "re-enabling path editor restores controls");

        AetherTheme onTheme = theme.withContainerMode(ContainerMode.ON);
        AetherPathListEditor offSame = new AetherPathListEditor(theme, List.of("/a", "/b"));
        AetherPathListEditor onSame = new AetherPathListEditor(onTheme, List.of("/a", "/b"));
        Dimension samePref = offSame.getPreferredSize();
        check(onSame.isContainerSurfaceVisible()
                        && onSame.getPreferredSize().equals(samePref),
                "container ON keeps path editor layout and preferred size");
        BufferedImage onSameImg = render(onSame, samePref.width, samePref.height);
        int onSampleX = samePref.width / 2;
        int onSampleY = chrome + 4;
        check(alpha(onSameImg.getRGB(onSampleX, onSampleY)) == 255,
                "ON path editor paints opaque surface in solid fallback");
        check(alpha(onSameImg.getRGB(samePref.width - chrome - 4, samePref.height - chrome + 5)) > 0,
                "ON path editor paints outward shadow");
        BufferedImage offSameImg = render(offSame, samePref.width, samePref.height);
        check(alpha(offSameImg.getRGB(onSampleX, onSampleY)) == 0,
                "OFF path editor root surface stays transparent");

        AetherPathListEditor localOn = new AetherPathListEditor(theme, List.of("/a"));
        localOn.setContainerModeOverride(ContainerMode.ON);
        Dimension localOnPref = localOn.getPreferredSize();
        check(localOn.isContainerSurfaceVisible()
                        && alpha(render(localOn, localOnPref.width, localOnPref.height)
                        .getRGB(localOnPref.width / 2, chrome + 4)) == 255,
                "path editor local ON overrides global OFF");
        AetherPathListEditor localOff = new AetherPathListEditor(onTheme, List.of("/a"));
        localOff.setContainerModeOverride(ContainerMode.OFF);
        Dimension localOffPref = localOff.getPreferredSize();
        check(!localOff.isContainerSurfaceVisible()
                        && alpha(render(localOff, localOffPref.width, localOffPref.height)
                        .getRGB(localOffPref.width / 2, chrome + 4)) == 0,
                "path editor local OFF clears surface under global ON");
        localOff.setContainerModeOverride(null);
        check(localOff.effectiveContainerMode() == ContainerMode.ON
                        && alpha(render(localOff, localOffPref.width, localOffPref.height)
                        .getRGB(localOffPref.width / 2, chrome + 4)) == 255,
                "clearing path editor container override restores global ON");

        AetherTheme glassOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON);
        AetherPathListEditor glassEditor = new AetherPathListEditor(glassOn, List.of("/g/a"));
        glassEditor.setSurfaceModeOverride(SurfaceMode.MICA);
        glassEditor.setTransparencyOverride(TransparencyLevel.FROSTED);
        glassEditor.setRadiusModeOverride(RadiusMode.SUBTLE);
        SurfaceStyle glassStyle = glassEditor.resolveSurfaceStyle();
        check(glassStyle.surfaceMode() == SurfaceMode.MICA
                        && glassEditor.effectiveTransparency() == TransparencyLevel.FROSTED
                        && glassEditor.effectiveRadius(RadiusShape.PANEL) == 10
                        && glassStyle.translucent(),
                "path editor local surface/transparency/radius overrides win");
        Dimension glassPref = glassEditor.getPreferredSize();
        BufferedImage glassImg = render(glassEditor, glassPref.width, glassPref.height);
        int glassAlpha = alpha(glassImg.getRGB(glassPref.width / 2, chrome + 4));
        check(glassAlpha > 0 && glassAlpha < 255,
                "translucent path editor surface has alpha (" + glassAlpha + ")");

        AetherTheme reducedOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON).withReducedTransparency(true);
        AetherPathListEditor reducedEditorOn = new AetherPathListEditor(reducedOn, List.of("/r/a"));
        SurfaceStyle reducedStyle = reducedEditorOn.resolveSurfaceStyle();
        Dimension reducedPref = reducedEditorOn.getPreferredSize();
        BufferedImage reducedImg = render(reducedEditorOn, reducedPref.width, reducedPref.height);
        check(!reducedStyle.translucent() && reducedStyle.blurRadius() == 0
                        && reducedStyle.fillOpacity() == 1.0,
                "reduced transparency path editor resolves opaque no-blur surface");
        check(alpha(reducedImg.getRGB(reducedPref.width / 2, chrome + 4)) == 255,
                "reduced transparency path editor surface stays opaque");

        AetherPathListEditor rounded = new AetherPathListEditor(onTheme, List.of("/a"));
        AetherPathListEditor square = new AetherPathListEditor(onTheme, List.of("/a"));
        square.setRadiusModeOverride(RadiusMode.NONE);
        check(rounded.effectiveRadius(RadiusShape.PANEL) == 24
                        && square.effectiveRadius(RadiusShape.PANEL) == 0,
                "path editor radius modes follow PANEL bucket");
        Dimension cornerPref = rounded.getPreferredSize();
        BufferedImage roundedImg = render(rounded, cornerPref.width, cornerPref.height);
        BufferedImage squareImg = render(square, cornerPref.width, cornerPref.height);
        check(alpha(squareImg.getRGB(chrome + 2, chrome + 2))
                        > alpha(roundedImg.getRGB(chrome + 2, chrome + 2)),
                "path editor radius none fills outer corner more than default radius");
        check(!containsOpaqueColor(roundedImg, theme.color(ColorRole.BORDER)),
                "path editor draws no solid border");

        editor.setLabel("扫描路径");
        editor.setPlaceholder("输入目录");
        editor.setAddLabel("新增");
        editor.setEditLabel("修改");
        editor.setRemoveLabel("删除");
        editor.setSaveLabel("确定");
        editor.setCancelLabel("放弃");
        editor.setEmptyTitle("空空如也");
        editor.setEmptyDescription("先添加一条。");
        editor.setEmptyError("路径不能为空。");
        check(editor.label().equals("扫描路径") && editor.placeholder().equals("输入目录")
                        && editor.addButton().text().equals("新增")
                        && editor.inputField().placeholder().equals("输入目录")
                        && editor.editLabel().equals("修改") && editor.removeLabel().equals("删除")
                        && editor.saveLabel().equals("确定") && editor.cancelLabel().equals("放弃")
                        && editor.emptyTitle().equals("空空如也")
                        && editor.emptyDescription().equals("先添加一条。")
                        && editor.emptyError().equals("路径不能为空。")
                        && editor.getAccessibleContext().getAccessibleName().equals("扫描路径"),
                "path editor text setters update labels, controls and accessible name");
        editor.setItems(List.of("/scan"));
        check(editor.editButton(0).getAccessibleContext().getAccessibleName().equals("修改 /scan")
                        && editor.removeButton(0).getAccessibleContext().getAccessibleName()
                        .equals("删除 /scan"),
                "path row button accessible names follow configured labels");
        editor.inputField().setText("");
        editor.inputField().fireActionPerformed();
        check(editor.errorMessage().equals("路径不能为空。")
                        && editor.statusMessage().equals("路径不能为空。"),
                "path editor uses configured emptyError text");
        editor.inputField().setText("/scan");
        waitUntil(() -> !editor.isAnimating() && !editor.isErrorVisible(), 1500);

        AetherTheme dark = theme.withThemeMode(ThemeMode.DARK);
        Dimension themePref = editor.getPreferredSize();
        BufferedImage beforeTheme = render(editor, themePref.width, themePref.height);
        editor.setTheme(dark);
        check(editor.theme() == dark && editor.inputField().theme() == dark
                        && editor.addButton().theme() == dark,
                "path editor setTheme propagates to inputs and add button");
        BufferedImage afterTheme = render(editor, themePref.width, themePref.height);
        check(diffPixels(beforeTheme, afterTheme) > 20,
                "path editor theme change re-renders rows and controls");
    }

    private static void verifyEmptyState() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CARD_CHROME;
        int inset = chrome + theme.density().cardPadding();
        AetherEmptyState blank = new AetherEmptyState(theme);
        check(blank.icon().equals(AetherEmptyState.DEFAULT_ICON) && blank.title().isEmpty()
                        && blank.description().isEmpty()
                        && blank.tone() == AetherEmptyState.Tone.NEUTRAL
                        && blank.actions().isEmpty() && !blank.isContainerSurfaceVisible()
                        && blank.effectiveRadius(RadiusShape.PANEL) == 24
                        && blank.getAccessibleContext().getAccessibleName().equals("空状态"),
                "empty state defaults and container OFF");

        AetherEmptyState empty = new AetherEmptyState(theme, "媒体库为空",
                "添加音轨或扫描目录以开始。", AetherEmptyState.Tone.NEUTRAL);
        check(empty.title().equals("媒体库为空")
                        && empty.description().equals("添加音轨或扫描目录以开始。")
                        && empty.tone() == AetherEmptyState.Tone.NEUTRAL
                        && empty.getAccessibleContext().getAccessibleName().equals("媒体库为空")
                        && empty.getAccessibleContext().getAccessibleDescription().contains("neutral"),
                "empty state exposes title, description, tone and accessible names");
        AetherButton retry = new AetherButton(theme, "重试", AetherButton.Variant.PRIMARY);
        AetherButton later = new AetherButton(theme, "稍后", AetherButton.Variant.SECONDARY);
        empty.addAction(retry);
        empty.addAction(later);
        empty.addAction(retry);
        check(empty.actions().size() == 2 && retry.getParent() == empty && later.getParent() == empty,
                "empty state adds action buttons once");
        Dimension pref = empty.getPreferredSize();
        check(pref.width == AetherEmptyState.MIN_CONTENT_WIDTH + inset * 2
                        && pref.height > AetherEmptyState.ICON_SIZE + inset * 2,
                "empty state preferred size follows content width and padding");
        BufferedImage img = render(empty, pref.width, pref.height);
        Rectangle icon = empty.iconBounds();
        check(icon.width == AetherEmptyState.ICON_SIZE && icon.height == AetherEmptyState.ICON_SIZE
                        && Math.abs(icon.x + icon.width / 2 - pref.width / 2) <= 1
                        && icon.y == inset,
                "empty state centers the icon circle at the top padding");
        Rectangle retryBounds = retry.getBounds();
        Rectangle laterBounds = later.getBounds();
        check(retryBounds.y == laterBounds.y
                        && laterBounds.x == retryBounds.x + retryBounds.width + Tokens.SPACING[1]
                        && Math.abs((retryBounds.x + laterBounds.x + laterBounds.width) / 2.0
                        - pref.width / 2.0) <= 1.5
                        && retryBounds.y > icon.y + icon.height,
                "empty state centers action buttons in one row below the copy");
        check(nonEmpty(img) && !containsOpaqueColor(img, theme.color(ColorRole.BORDER)),
                "empty state renders without solid borders");
        check(countNear(img, theme.color(ColorRole.ACCENT), 60, 120) > 3
                        && countNear(img, theme.color(ColorRole.MUTED), 45, 80) > 5,
                "empty state paints accent icon and muted description");
        check(alpha(img.getRGB(pref.width / 2, chrome + 4)) == 0,
                "OFF empty state paints no root surface");

        empty.setTone(AetherEmptyState.Tone.DANGER);
        check(empty.tone() == AetherEmptyState.Tone.DANGER && empty.isAnimating()
                        && empty.toneProgress() < 0.999
                        && empty.getAccessibleContext().getAccessibleDescription().contains("danger"),
                "empty state tone change starts fast transition");
        check(waitUntil(() -> !empty.isAnimating() && empty.toneProgress() >= 0.999, 1500),
                "empty state tone transition completes");
        BufferedImage dangerImg = render(empty, pref.width, pref.height);
        check(countNear(dangerImg, theme.color(ColorRole.DANGER), 60, 120) > 3
                        && diffPixels(img, dangerImg) > 20,
                "empty state danger tone repaints icon and soft fill");
        empty.setToneProgress(0.5);
        check(close(empty.toneProgress(), 0.5) && !empty.isAnimating(),
                "empty state tone progress setter is deterministic");
        empty.setToneImmediate(AetherEmptyState.Tone.SUCCESS);
        check(empty.tone() == AetherEmptyState.Tone.SUCCESS && empty.toneProgress() == 1.0
                        && !empty.isAnimating(),
                "empty state immediate tone skips transition");
        AetherEmptyState reducedTone = new AetherEmptyState(theme.withReducedMotion(true),
                "空", "说明");
        reducedTone.setTone(AetherEmptyState.Tone.WARNING);
        check(reducedTone.toneProgress() == 1.0 && !reducedTone.isAnimating(),
                "reduced motion empty state tone jumps to final state");
        AetherEmptyState decor = new AetherEmptyState(theme, "装饰", "");
        decor.setIcon("");
        AetherEmptyState glyph = new AetherEmptyState(theme, "装饰", "");
        Dimension decorPref = decor.getPreferredSize();
        check(diffPixels(render(decor, decorPref.width, decorPref.height),
                        render(glyph, decorPref.width, decorPref.height)) > 10,
                "empty state blank icon paints the geometric prism decoration");

        BufferedImage enabledImg = render(empty, pref.width, pref.height);
        empty.setEnabled(false);
        check(!retry.isEnabled() && !later.isEnabled(),
                "disabled empty state disables actions");
        BufferedImage disabledImg = render(empty, pref.width, pref.height);
        check(diffPixels(enabledImg, disabledImg) > 20,
                "disabled empty state dims content");
        empty.setEnabled(true);
        check(retry.isEnabled() && later.isEnabled(),
                "re-enabling empty state restores actions");
        AetherTheme dark = theme.withThemeMode(ThemeMode.DARK);
        BufferedImage beforeTheme = render(empty, pref.width, pref.height);
        empty.setTheme(dark);
        check(empty.theme() == dark && retry.theme() == dark && later.theme() == dark,
                "empty state setTheme propagates to actions");
        check(diffPixels(beforeTheme, render(empty, pref.width, pref.height)) > 20,
                "empty state theme change re-renders");

        AetherTheme onTheme = theme.withContainerMode(ContainerMode.ON);
        AetherEmptyState plainOff = new AetherEmptyState(theme, "空", "说明");
        AetherEmptyState plainOn = new AetherEmptyState(onTheme, "空", "说明");
        Dimension plainPref = plainOff.getPreferredSize();
        check(plainOn.isContainerSurfaceVisible()
                        && plainOn.getPreferredSize().equals(plainPref),
                "container ON keeps empty state layout and preferred size");
        int sampleX = plainPref.width / 2;
        int sampleY = chrome + 4;
        BufferedImage onImg = render(plainOn, plainPref.width, plainPref.height);
        check(alpha(onImg.getRGB(sampleX, sampleY)) == 255,
                "ON empty state paints opaque surface in solid fallback");
        check(alpha(onImg.getRGB(plainPref.width - chrome - 4,
                        plainPref.height - chrome + 5)) > 0,
                "ON empty state paints outward shadow");
        BufferedImage offImg = render(plainOff, plainPref.width, plainPref.height);
        check(alpha(offImg.getRGB(sampleX, sampleY)) == 0,
                "OFF empty state root surface stays transparent");
        AetherEmptyState localOn = new AetherEmptyState(theme, "空", "说明");
        localOn.setContainerModeOverride(ContainerMode.ON);
        check(localOn.isContainerSurfaceVisible()
                        && alpha(render(localOn, plainPref.width, plainPref.height)
                        .getRGB(sampleX, sampleY)) == 255,
                "empty state local ON overrides global OFF");
        AetherEmptyState localOff = new AetherEmptyState(onTheme, "空", "说明");
        localOff.setContainerModeOverride(ContainerMode.OFF);
        check(!localOff.isContainerSurfaceVisible()
                        && alpha(render(localOff, plainPref.width, plainPref.height)
                        .getRGB(sampleX, sampleY)) == 0,
                "empty state local OFF clears surface under global ON");
        localOff.setContainerModeOverride(null);
        check(localOff.effectiveContainerMode() == ContainerMode.ON
                        && alpha(render(localOff, plainPref.width, plainPref.height)
                        .getRGB(sampleX, sampleY)) == 255,
                "clearing empty state container override restores global ON");

        AetherTheme glassTheme = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON);
        AetherEmptyState glass = new AetherEmptyState(glassTheme, "空", "说明");
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        glass.setTransparencyOverride(TransparencyLevel.FROSTED);
        glass.setRadiusModeOverride(RadiusMode.SUBTLE);
        SurfaceStyle glassStyle = glass.resolveSurfaceStyle();
        check(glassStyle.surfaceMode() == SurfaceMode.MICA
                        && glass.effectiveTransparency() == TransparencyLevel.FROSTED
                        && glass.effectiveRadius(RadiusShape.PANEL) == 10
                        && glassStyle.translucent(),
                "empty state local surface/transparency/radius overrides win");
        Dimension glassPref = glass.getPreferredSize();
        int glassAlpha = alpha(render(glass, glassPref.width, glassPref.height)
                .getRGB(glassPref.width / 2, chrome + 4));
        check(glassAlpha > 0 && glassAlpha < 255,
                "translucent empty state surface has alpha (" + glassAlpha + ")");
        AetherTheme reducedOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON).withReducedTransparency(true);
        AetherEmptyState reduced = new AetherEmptyState(reducedOn, "空", "说明");
        SurfaceStyle reducedStyle = reduced.resolveSurfaceStyle();
        Dimension reducedPref = reduced.getPreferredSize();
        check(!reducedStyle.translucent() && reducedStyle.blurRadius() == 0
                        && reducedStyle.fillOpacity() == 1.0,
                "reduced transparency empty state resolves opaque no-blur surface");
        check(alpha(render(reduced, reducedPref.width, reducedPref.height)
                        .getRGB(reducedPref.width / 2, chrome + 4)) == 255,
                "reduced transparency empty state surface stays opaque");
        AetherEmptyState rounded = new AetherEmptyState(onTheme, "空", "说明");
        AetherEmptyState square = new AetherEmptyState(onTheme, "空", "说明");
        square.setRadiusModeOverride(RadiusMode.NONE);
        Dimension cornerPref = rounded.getPreferredSize();
        BufferedImage roundedImg = render(rounded, cornerPref.width, cornerPref.height);
        BufferedImage squareImg = render(square, cornerPref.width, cornerPref.height);
        check(rounded.effectiveRadius(RadiusShape.PANEL) == 24
                        && square.effectiveRadius(RadiusShape.PANEL) == 0
                        && alpha(squareImg.getRGB(chrome + 2, chrome + 2))
                        > alpha(roundedImg.getRGB(chrome + 2, chrome + 2)),
                "empty state radius modes follow PANEL bucket");
    }

    private static void verifyStat() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CARD_CHROME;
        int inset = chrome + theme.density().cardPadding();
        AetherStat blank = new AetherStat(theme);
        check(blank.label().isEmpty() && blank.trend().isEmpty() && blank.value().isEmpty()
                        && blank.meta().isEmpty() && blank.footer().isEmpty()
                        && blank.trendTone() == AetherStat.Tone.NEUTRAL
                        && !blank.isContainerSurfaceVisible()
                        && blank.effectiveRadius(RadiusShape.PANEL) == 24
                        && blank.getAccessibleContext().getAccessibleName().equals("统计"),
                "stat defaults and container OFF");

        AetherStat layoutStat = new AetherStat(theme);
        int h0 = layoutStat.getPreferredSize().height;
        layoutStat.setLabel("曲目总数");
        int h1 = layoutStat.getPreferredSize().height;
        layoutStat.setValue("1,280");
        int h2 = layoutStat.getPreferredSize().height;
        layoutStat.setMeta("本次扫描新增 12 首");
        int h3 = layoutStat.getPreferredSize().height;
        layoutStat.setFooter("上次更新 2 分钟前");
        int h4 = layoutStat.getPreferredSize().height;
        check(h0 == inset * 2 && h1 > h0 && h2 > h1 && h3 > h2 && h4 > h3,
                "stat stacks header, value, meta and footer heights");

        AetherStat stat = new AetherStat(theme);
        stat.setLabel("曲目总数");
        stat.setTrend("+12");
        stat.setTrendToneImmediate(AetherStat.Tone.SUCCESS);
        stat.setValue("1,280");
        stat.setMeta("本次扫描新增 12 首");
        stat.setFooter("上次更新 2 分钟前");
        check(stat.label().equals("曲目总数") && stat.trend().equals("+12")
                        && stat.value().equals("1,280")
                        && stat.meta().equals("本次扫描新增 12 首")
                        && stat.footer().equals("上次更新 2 分钟前")
                        && stat.trendTone() == AetherStat.Tone.SUCCESS
                        && stat.getAccessibleContext().getAccessibleName().equals("曲目总数")
                        && stat.getAccessibleContext().getAccessibleDescription().contains("1,280"),
                "stat exposes label, trend tone, value, meta, footer and accessible names");
        Dimension pref = stat.getPreferredSize();
        render(stat, pref.width, pref.height);
        Rectangle trendBounds = stat.trendBounds();
        check(pref.width >= AetherStat.MIN_CONTENT_WIDTH + inset * 2
                        && trendBounds != null
                        && trendBounds.x + trendBounds.width == pref.width - inset
                        && trendBounds.height == AetherStat.TREND_HEIGHT,
                "stat places the trend pill at the header trailing edge");
        BufferedImage img = render(stat, pref.width, pref.height);
        check(nonEmpty(img) && !containsOpaqueColor(img, theme.color(ColorRole.BORDER)),
                "stat renders without solid borders");
        check(countNear(img, theme.color(ColorRole.SUCCESS), 60, 120) > 3
                        && countNear(img, theme.color(ColorRole.TEXT), 40, 180) > 5
                        && countNear(img, theme.color(ColorRole.MUTED), 45, 80) > 5,
                "stat paints semantic trend, value and muted copy");
        check(alpha(img.getRGB(pref.width / 2, chrome + 4)) == 0,
                "OFF stat paints no root surface");

        stat.setTrendTone(AetherStat.Tone.WARNING);
        check(stat.trendTone() == AetherStat.Tone.WARNING && stat.isAnimating()
                        && stat.trendProgress() < 0.999,
                "stat trend tone change starts fast transition");
        check(waitUntil(() -> !stat.isAnimating() && stat.trendProgress() >= 0.999, 1500),
                "stat trend tone transition completes");
        BufferedImage warningImg = render(stat, pref.width, pref.height);
        check(countNear(warningImg, theme.color(ColorRole.WARNING), 60, 120) > 3
                        && diffPixels(img, warningImg) > 10,
                "stat warning trend repaints pill soft fill and text");
        stat.setTrendProgress(0.5);
        check(close(stat.trendProgress(), 0.5) && !stat.isAnimating(),
                "stat trend progress setter is deterministic");
        stat.setTrendToneImmediate(AetherStat.Tone.DANGER);
        check(stat.trendTone() == AetherStat.Tone.DANGER && stat.trendProgress() == 1.0
                        && !stat.isAnimating(),
                "stat immediate trend tone skips transition");
        AetherStat reducedStat = new AetherStat(theme.withReducedMotion(true), "标签", "1");
        reducedStat.setTrend("+1");
        reducedStat.setTrendTone(AetherStat.Tone.SUCCESS);
        check(reducedStat.trendProgress() == 1.0 && !reducedStat.isAnimating(),
                "reduced motion stat trend tone jumps to final state");

        BufferedImage enabledImg = render(stat, pref.width, pref.height);
        stat.setEnabled(false);
        check(diffPixels(enabledImg, render(stat, pref.width, pref.height)) > 20,
                "disabled stat dims content");
        stat.setEnabled(true);
        AetherTheme dark = theme.withThemeMode(ThemeMode.DARK);
        BufferedImage beforeTheme = render(stat, pref.width, pref.height);
        stat.setTheme(dark);
        check(stat.theme() == dark
                        && diffPixels(beforeTheme, render(stat, pref.width, pref.height)) > 20,
                "stat theme change re-renders");

        AetherTheme onTheme = theme.withContainerMode(ContainerMode.ON);
        AetherStat offSame = new AetherStat(theme, "曲目总数", "1,280");
        offSame.setTrend("+12");
        AetherStat onSame = new AetherStat(onTheme, "曲目总数", "1,280");
        onSame.setTrend("+12");
        Dimension samePref = offSame.getPreferredSize();
        check(onSame.isContainerSurfaceVisible()
                        && onSame.getPreferredSize().equals(samePref),
                "container ON keeps stat layout and preferred size");
        int sampleX = samePref.width / 2;
        int sampleY = chrome + 4;
        BufferedImage onImg = render(onSame, samePref.width, samePref.height);
        check(alpha(onImg.getRGB(sampleX, sampleY)) == 255,
                "ON stat paints opaque surface in solid fallback");
        check(alpha(onImg.getRGB(samePref.width - chrome - 4, samePref.height - chrome + 5)) > 0,
                "ON stat paints outward shadow");
        check(alpha(render(offSame, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 0,
                "OFF stat root surface stays transparent");
        AetherStat localOn = new AetherStat(theme, "曲目总数", "1,280");
        localOn.setContainerModeOverride(ContainerMode.ON);
        check(localOn.isContainerSurfaceVisible()
                        && alpha(render(localOn, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 255,
                "stat local ON overrides global OFF");
        AetherStat localOff = new AetherStat(onTheme, "曲目总数", "1,280");
        localOff.setContainerModeOverride(ContainerMode.OFF);
        check(!localOff.isContainerSurfaceVisible()
                        && alpha(render(localOff, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 0,
                "stat local OFF clears surface under global ON");
        localOff.setContainerModeOverride(null);
        check(localOff.effectiveContainerMode() == ContainerMode.ON
                        && alpha(render(localOff, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 255,
                "clearing stat container override restores global ON");

        AetherTheme glassTheme = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON);
        AetherStat glass = new AetherStat(glassTheme, "曲目总数", "1,280");
        glass.setTrend("+12");
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        glass.setTransparencyOverride(TransparencyLevel.FROSTED);
        glass.setRadiusModeOverride(RadiusMode.SUBTLE);
        SurfaceStyle glassStyle = glass.resolveSurfaceStyle();
        check(glassStyle.surfaceMode() == SurfaceMode.MICA
                        && glass.effectiveTransparency() == TransparencyLevel.FROSTED
                        && glass.effectiveRadius(RadiusShape.PANEL) == 10
                        && glassStyle.translucent(),
                "stat local surface/transparency/radius overrides win");
        Dimension glassPref = glass.getPreferredSize();
        int glassAlpha = alpha(render(glass, glassPref.width, glassPref.height)
                .getRGB(glassPref.width / 2, chrome + 4));
        check(glassAlpha > 0 && glassAlpha < 255,
                "translucent stat surface has alpha (" + glassAlpha + ")");
        AetherTheme reducedOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON).withReducedTransparency(true);
        AetherStat reduced = new AetherStat(reducedOn, "曲目总数", "1,280");
        SurfaceStyle reducedStyle = reduced.resolveSurfaceStyle();
        Dimension reducedPref = reduced.getPreferredSize();
        check(!reducedStyle.translucent() && reducedStyle.blurRadius() == 0
                        && reducedStyle.fillOpacity() == 1.0,
                "reduced transparency stat resolves opaque no-blur surface");
        check(alpha(render(reduced, reducedPref.width, reducedPref.height)
                        .getRGB(reducedPref.width / 2, chrome + 4)) == 255,
                "reduced transparency stat surface stays opaque");
        AetherStat rounded = new AetherStat(onTheme, "曲目总数", "1,280");
        AetherStat square = new AetherStat(onTheme, "曲目总数", "1,280");
        square.setRadiusModeOverride(RadiusMode.NONE);
        Dimension cornerPref = rounded.getPreferredSize();
        BufferedImage roundedImg = render(rounded, cornerPref.width, cornerPref.height);
        BufferedImage squareImg = render(square, cornerPref.width, cornerPref.height);
        check(rounded.effectiveRadius(RadiusShape.PANEL) == 24
                        && square.effectiveRadius(RadiusShape.PANEL) == 0
                        && alpha(squareImg.getRGB(chrome + 2, chrome + 2))
                        > alpha(roundedImg.getRGB(chrome + 2, chrome + 2)),
                "stat radius modes follow PANEL bucket");
    }

    private static void verifySummary() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CARD_CHROME;
        int inset = chrome + theme.density().cardPadding();
        AetherSummary blank = new AetherSummary(theme);
        check(blank.title().isEmpty() && blank.note().isEmpty() && blank.status().isEmpty()
                        && blank.statusTone() == AetherSummary.Tone.NEUTRAL
                        && blank.mode() == AetherSummary.Mode.GRID && blank.itemCount() == 0
                        && !blank.isContainerSurfaceVisible()
                        && blank.effectiveRadius(RadiusShape.PANEL) == 24
                        && blank.getAccessibleContext().getAccessibleName().equals("摘要"),
                "summary defaults and container OFF");

        AetherSummary summary = new AetherSummary(theme, "扫描结果摘要", "刚刚完成");
        summary.setStatusImmediate("已完成", AetherSummary.Tone.SUCCESS);
        summary.addItem("已导入", "128 首");
        summary.addItem("跳过", "3 个", AetherSummary.Tone.WARNING);
        summary.addItem("失败", "0 个", "无错误", AetherSummary.Tone.DANGER);
        summary.addItem(new AetherSummary.Item("耗时", "12 秒"));
        check(summary.itemCount() == 4 && summary.item(2).meta().equals("无错误")
                        && summary.item(1).tone() == AetherSummary.Tone.WARNING
                        && summary.item(3).value().equals("12 秒")
                        && summary.items().size() == 4,
                "summary stores key/value items with meta and tone");
        boolean unmodifiable = false;
        try {
            summary.items().add(new AetherSummary.Item("x", "y"));
        } catch (UnsupportedOperationException expected) {
            unmodifiable = true;
        }
        check(unmodifiable, "summary items returns an unmodifiable copy");
        Dimension pref = summary.getPreferredSize();
        check(pref.width == AetherSummary.MIN_CONTENT_WIDTH + inset * 2,
                "summary preferred width follows content width and padding");
        BufferedImage img = render(summary, pref.width, pref.height);
        Rectangle b0 = summary.itemBounds(0);
        Rectangle b1 = summary.itemBounds(1);
        Rectangle b2 = summary.itemBounds(2);
        Rectangle b3 = summary.itemBounds(3);
        check(b0 != null && b1 != null && b2 != null && b3 != null
                        && b0.y == b1.y && b1.y == b2.y
                        && b1.x == b0.x + b0.width + 10
                        && b2.x == b1.x + b1.width + 10
                        && b0.width == b1.width && b1.width == b2.width
                        && b2.height == b0.height && b0.height > b3.height
                        && b3.y == b0.y + b0.height + 10,
                "summary grid lays out 3-column items and wraps the fourth");
        Rectangle statusBounds = summary.statusBounds();
        check(statusBounds != null && statusBounds.x + statusBounds.width == pref.width - inset
                        && statusBounds.height == AetherSummary.STATUS_HEIGHT,
                "summary places the status pill at the header trailing edge");
        check(nonEmpty(img) && !containsOpaqueColor(img, theme.color(ColorRole.BORDER)),
                "summary renders without solid borders");
        check(countNear(img, theme.color(ColorRole.SUCCESS), 45, 120) > 3
                        && countNear(img, theme.color(ColorRole.WARNING), 45, 120) > 3
                        && countNear(img, theme.color(ColorRole.DANGER), 45, 120) > 3
                        && countNear(img, theme.color(ColorRole.MUTED), 45, 80) > 5,
                "summary paints semantic values and muted header copy");
        check(alpha(img.getRGB(pref.width / 2, chrome + 4)) == 0,
                "OFF summary paints no root surface");

        summary.setMode(AetherSummary.Mode.ROWS);
        Dimension rowsPref = summary.getPreferredSize();
        BufferedImage rowsImg = render(summary, rowsPref.width, rowsPref.height);
        Rectangle r0 = summary.itemBounds(0);
        Rectangle r1 = summary.itemBounds(1);
        Rectangle r2 = summary.itemBounds(2);
        check(summary.mode() == AetherSummary.Mode.ROWS
                        && r0.width == rowsPref.width - inset * 2
                        && r1.y == r0.y + r0.height + 2
                        && r2.y == r1.y + r1.height + 2
                        && r2.height > r0.height
                        && diffPixels(img, rowsImg) > 20,
                "summary rows mode stacks full-width rows with meta height");
        summary.setMode(AetherSummary.Mode.GRID);

        summary.setStatus("扫描中", AetherSummary.Tone.WARNING);
        check(summary.status().equals("扫描中")
                        && summary.statusTone() == AetherSummary.Tone.WARNING
                        && summary.isAnimating() && summary.statusProgress() < 0.999,
                "summary status change starts fast transition");
        check(waitUntil(() -> !summary.isAnimating()
                && summary.statusProgress() >= 0.999, 1500),
                "summary status transition completes");
        AetherSummary appear = new AetherSummary(theme);
        appear.setStatus("完成", AetherSummary.Tone.SUCCESS);
        check(appear.isAnimating() && appear.statusProgress() < 0.999,
                "summary new status fades in");
        check(waitUntil(() -> !appear.isAnimating()
                && appear.statusProgress() >= 0.999, 1500),
                "summary status fade-in completes");
        Dimension appearPref = appear.getPreferredSize();
        check(countNear(render(appear, appearPref.width, appearPref.height),
                        theme.color(ColorRole.SUCCESS), 45, 120) > 2,
                "summary success status renders after fade-in");
        AetherSummary reducedStatus = new AetherSummary(theme.withReducedMotion(true));
        reducedStatus.setStatus("完成", AetherSummary.Tone.SUCCESS);
        check(reducedStatus.statusProgress() == 1.0 && !reducedStatus.isAnimating(),
                "reduced motion summary status jumps to final state");
        appear.setStatusProgress(0.5);
        check(close(appear.statusProgress(), 0.5) && !appear.isAnimating(),
                "summary status progress setter is deterministic");

        BufferedImage enabledImg = render(summary, pref.width, pref.height);
        summary.setEnabled(false);
        check(diffPixels(enabledImg, render(summary, pref.width, pref.height)) > 20,
                "disabled summary dims content");
        summary.setEnabled(true);
        AetherTheme dark = theme.withThemeMode(ThemeMode.DARK);
        BufferedImage beforeTheme = render(summary, pref.width, pref.height);
        summary.setTheme(dark);
        check(summary.theme() == dark
                        && diffPixels(beforeTheme, render(summary, pref.width, pref.height)) > 20,
                "summary theme change re-renders");

        AetherTheme onTheme = theme.withContainerMode(ContainerMode.ON);
        AetherSummary offSame = new AetherSummary(theme, "扫描结果摘要", "刚刚完成");
        offSame.addItem("已导入", "128 首");
        AetherSummary onSame = new AetherSummary(onTheme, "扫描结果摘要", "刚刚完成");
        onSame.addItem("已导入", "128 首");
        Dimension samePref = offSame.getPreferredSize();
        check(onSame.isContainerSurfaceVisible()
                        && onSame.getPreferredSize().equals(samePref),
                "container ON keeps summary layout and preferred size");
        int sampleX = samePref.width / 2;
        int sampleY = chrome + 4;
        BufferedImage onImg = render(onSame, samePref.width, samePref.height);
        check(alpha(onImg.getRGB(sampleX, sampleY)) == 255,
                "ON summary paints opaque surface in solid fallback");
        check(alpha(onImg.getRGB(samePref.width - chrome - 4, samePref.height - chrome + 5)) > 0,
                "ON summary paints outward shadow");
        check(alpha(render(offSame, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 0,
                "OFF summary root surface stays transparent");
        AetherSummary localOn = new AetherSummary(theme, "扫描结果摘要", "刚刚完成");
        localOn.addItem("已导入", "128 首");
        localOn.setContainerModeOverride(ContainerMode.ON);
        check(localOn.isContainerSurfaceVisible()
                        && alpha(render(localOn, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 255,
                "summary local ON overrides global OFF");
        AetherSummary localOff = new AetherSummary(onTheme, "扫描结果摘要", "刚刚完成");
        localOff.addItem("已导入", "128 首");
        localOff.setContainerModeOverride(ContainerMode.OFF);
        check(!localOff.isContainerSurfaceVisible()
                        && alpha(render(localOff, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 0,
                "summary local OFF clears surface under global ON");
        localOff.setContainerModeOverride(null);
        check(localOff.effectiveContainerMode() == ContainerMode.ON
                        && alpha(render(localOff, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 255,
                "clearing summary container override restores global ON");

        AetherTheme glassTheme = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON);
        AetherSummary glass = new AetherSummary(glassTheme, "扫描结果摘要", "刚刚完成");
        glass.addItem("已导入", "128 首");
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        glass.setTransparencyOverride(TransparencyLevel.FROSTED);
        glass.setRadiusModeOverride(RadiusMode.SUBTLE);
        SurfaceStyle glassStyle = glass.resolveSurfaceStyle();
        check(glassStyle.surfaceMode() == SurfaceMode.MICA
                        && glass.effectiveTransparency() == TransparencyLevel.FROSTED
                        && glass.effectiveRadius(RadiusShape.PANEL) == 10
                        && glassStyle.translucent(),
                "summary local surface/transparency/radius overrides win");
        Dimension glassPref = glass.getPreferredSize();
        int glassAlpha = alpha(render(glass, glassPref.width, glassPref.height)
                .getRGB(glassPref.width / 2, chrome + 4));
        check(glassAlpha > 0 && glassAlpha < 255,
                "translucent summary surface has alpha (" + glassAlpha + ")");
        AetherTheme reducedOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON).withReducedTransparency(true);
        AetherSummary reduced = new AetherSummary(reducedOn, "扫描结果摘要", "刚刚完成");
        reduced.addItem("已导入", "128 首");
        SurfaceStyle reducedStyle = reduced.resolveSurfaceStyle();
        Dimension reducedPref = reduced.getPreferredSize();
        check(!reducedStyle.translucent() && reducedStyle.blurRadius() == 0
                        && reducedStyle.fillOpacity() == 1.0,
                "reduced transparency summary resolves opaque no-blur surface");
        check(alpha(render(reduced, reducedPref.width, reducedPref.height)
                        .getRGB(reducedPref.width / 2, chrome + 4)) == 255,
                "reduced transparency summary surface stays opaque");
        AetherSummary rounded = new AetherSummary(onTheme, "扫描结果摘要", "刚刚完成");
        AetherSummary square = new AetherSummary(onTheme, "扫描结果摘要", "刚刚完成");
        square.setRadiusModeOverride(RadiusMode.NONE);
        Dimension cornerPref = rounded.getPreferredSize();
        BufferedImage roundedImg = render(rounded, cornerPref.width, cornerPref.height);
        BufferedImage squareImg = render(square, cornerPref.width, cornerPref.height);
        check(rounded.effectiveRadius(RadiusShape.PANEL) == 24
                        && square.effectiveRadius(RadiusShape.PANEL) == 0
                        && alpha(squareImg.getRGB(chrome + 2, chrome + 2))
                        > alpha(roundedImg.getRGB(chrome + 2, chrome + 2)),
                "summary radius modes follow PANEL bucket");
    }

    private static void verifyDetailHeader() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CARD_CHROME;
        int inset = chrome + theme.density().cardPadding();
        AetherDetailHeader blank = new AetherDetailHeader(theme);
        check(blank.eyebrow().isEmpty() && blank.title().isEmpty()
                        && blank.description().isEmpty() && blank.meta().isEmpty()
                        && blank.actions().isEmpty() && blank.coverImage() == null
                        && blank.coverProgress() == 0.0
                        && !blank.isContainerSurfaceVisible()
                        && blank.effectiveRadius(RadiusShape.PANEL) == 24
                        && blank.getAccessibleContext().getAccessibleName().equals("详情头")
                        && blank.getAccessibleContext().getAccessibleDescription()
                        .equals("Aether detail header"),
                "detail header defaults and container OFF");

        AetherDetailHeader header = new AetherDetailHeader(theme, "向海的一面",
                "四首原创器乐与同步短诗。");
        header.setEyebrow("专辑");
        header.setMeta(List.of("2026", "4 首曲目"));
        AetherButton play = new AetherButton(theme, "播放全部", AetherButton.Variant.PRIMARY);
        AetherButton like = new AetherButton(theme, "收藏", AetherButton.Variant.SECONDARY);
        header.addAction(play);
        header.addAction(like);
        header.addAction(play);
        check(header.eyebrow().equals("专辑") && header.title().equals("向海的一面")
                        && header.description().equals("四首原创器乐与同步短诗。")
                        && header.meta().equals(List.of("2026", "4 首曲目"))
                        && header.actions().size() == 2
                        && header.getAccessibleContext().getAccessibleName().equals("向海的一面")
                        && header.getAccessibleContext().getAccessibleDescription().contains("专辑"),
                "detail header exposes cover metadata, actions and accessible names");
        Dimension pref = header.getPreferredSize();
        check(pref.width == AetherDetailHeader.PREFERRED_INNER_WIDTH + inset * 2,
                "detail header preferred width follows inner width and padding");
        BufferedImage img = render(header, pref.width, pref.height);
        Rectangle cover = header.coverBounds();
        Rectangle content = header.contentBounds();
        check(!header.isStackedLayout()
                        && cover.width == AetherDetailHeader.COVER_SIZE
                        && cover.height == AetherDetailHeader.COVER_SIZE
                        && cover.x == inset
                        && content.x == inset + AetherDetailHeader.COVER_SIZE + 20
                        && content.width == AetherDetailHeader.PREFERRED_INNER_WIDTH
                        - AetherDetailHeader.COVER_SIZE - 20
                        && cover.y + cover.height == content.y + content.height
                        && cover.y > inset,
                "detail header aligns cover and content columns at the bottom");
        Rectangle playBounds = play.getBounds();
        Rectangle likeBounds = like.getBounds();
        check(playBounds.y == likeBounds.y
                        && likeBounds.x == playBounds.x + playBounds.width + Tokens.SPACING[1]
                        && playBounds.x == content.x
                        && playBounds.y + playBounds.height == content.y + content.height,
                "detail header lays out actions in a wrapped row inside the content column");
        check(nonEmpty(img) && !containsOpaqueColor(img, theme.color(ColorRole.BORDER)),
                "detail header renders without solid borders");
        check(countNear(img, theme.color(ColorRole.TEXT), 40, 180) > 5
                        && countNear(img, theme.color(ColorRole.MUTED), 45, 80) > 5,
                "detail header paints title and muted metadata copy");
        check(alpha(img.getRGB(pref.width / 2, chrome + 4)) == 0,
                "OFF detail header paints no root surface");

        BufferedImage placeholderImg = render(header, pref.width, pref.height);
        BufferedImage art = new BufferedImage(80, 80, BufferedImage.TYPE_INT_ARGB);
        Graphics2D artGraphics = art.createGraphics();
        artGraphics.setColor(new Color(20, 140, 220));
        artGraphics.fillRect(0, 0, 80, 80);
        artGraphics.dispose();
        header.setCoverImage(art);
        check(header.coverImage() == art && header.isAnimating()
                        && header.coverProgress() < 0.999,
                "detail header cover image starts fade-in transition");
        check(waitUntil(() -> !header.isAnimating() && header.coverProgress() >= 0.999, 1500),
                "detail header cover fade-in completes");
        BufferedImage imageImg = render(header, pref.width, pref.height);
        check(diffPixels(placeholderImg, imageImg) > 500
                        && countNear(imageImg, new Color(20, 140, 220), 12, 240) > 500,
                "detail header draws the cover image over the placeholder");
        header.setCoverImage(null);
        check(header.coverImage() == null && header.coverProgress() == 0.0
                        && !header.isAnimating(),
                "clearing the cover image restores the placeholder immediately");
        AetherDetailHeader reducedCover = new AetherDetailHeader(theme.withReducedMotion(true));
        reducedCover.setCoverImage(art);
        check(reducedCover.coverProgress() == 1.0 && !reducedCover.isAnimating(),
                "reduced motion detail header cover jumps to final state");
        header.setCoverImage(art);
        header.setCoverProgress(0.5);
        check(close(header.coverProgress(), 0.5) && !header.isAnimating(),
                "detail header cover progress setter is deterministic");
        header.setCoverImage(null);

        header.addMeta("无损音质");
        check(header.meta().size() == 3, "detail header addMeta appends an item");
        header.setMeta(java.util.Arrays.asList("2026", "", null, "4 首曲目"));
        check(header.meta().equals(List.of("2026", "4 首曲目")),
                "detail header setMeta filters empty and null items");
        header.clearMeta();
        check(header.meta().isEmpty(), "detail header clearMeta empties meta");
        header.setMeta(List.of("2026", "4 首曲目"));
        AetherDetailHeader actionHeader = new AetherDetailHeader(theme);
        AetherButton solo = new AetherButton(theme, "操作", AetherButton.Variant.SECONDARY);
        actionHeader.addAction(solo);
        actionHeader.addAction(solo);
        check(actionHeader.actions().size() == 1 && solo.getParent() == actionHeader,
                "detail header adds action buttons once");
        actionHeader.removeAction(solo);
        check(actionHeader.actions().isEmpty() && solo.getParent() == null,
                "detail header removeAction detaches the button");

        BufferedImage narrowImg = render(header, 480, 520);
        Rectangle narrowCover = header.coverBounds();
        Rectangle narrowContent = header.contentBounds();
        check(header.isStackedLayout()
                        && narrowCover.width == AetherDetailHeader.COVER_SIZE_SMALL
                        && narrowCover.x == inset && narrowCover.y == inset
                        && narrowContent.x == inset && narrowContent.width == 400
                        && narrowContent.y == narrowCover.y + narrowCover.height + 20
                        && nonEmpty(narrowImg),
                "narrow detail header stacks cover above content with the small cover");
        render(header, pref.width, pref.height);

        BufferedImage enabledImg = render(header, pref.width, pref.height);
        header.setEnabled(false);
        check(!play.isEnabled() && !like.isEnabled(),
                "disabled detail header disables actions");
        check(diffPixels(enabledImg, render(header, pref.width, pref.height)) > 20,
                "disabled detail header dims content");
        header.setEnabled(true);
        check(play.isEnabled() && like.isEnabled(),
                "re-enabling detail header restores actions");
        AetherTheme dark = theme.withThemeMode(ThemeMode.DARK);
        BufferedImage beforeTheme = render(header, pref.width, pref.height);
        header.setTheme(dark);
        check(header.theme() == dark && play.theme() == dark && like.theme() == dark,
                "detail header setTheme propagates to actions");
        check(diffPixels(beforeTheme, render(header, pref.width, pref.height)) > 20,
                "detail header theme change re-renders");

        AetherTheme onTheme = theme.withContainerMode(ContainerMode.ON);
        AetherDetailHeader offSame = new AetherDetailHeader(theme, "向海的一面",
                "四首原创器乐与同步短诗。");
        offSame.setEyebrow("专辑");
        offSame.setMeta(List.of("2026", "4 首曲目"));
        AetherButton offPlay = new AetherButton(theme, "播放全部", AetherButton.Variant.PRIMARY);
        offSame.addAction(offPlay);
        AetherDetailHeader onSame = new AetherDetailHeader(onTheme, "向海的一面",
                "四首原创器乐与同步短诗。");
        onSame.setEyebrow("专辑");
        onSame.setMeta(List.of("2026", "4 首曲目"));
        AetherButton onPlay = new AetherButton(onTheme, "播放全部", AetherButton.Variant.PRIMARY);
        onSame.addAction(onPlay);
        Dimension samePref = offSame.getPreferredSize();
        check(onSame.isContainerSurfaceVisible()
                        && onSame.getPreferredSize().equals(samePref),
                "container ON keeps detail header layout and preferred size");
        render(onSame, samePref.width, samePref.height);
        render(offSame, samePref.width, samePref.height);
        check(onPlay.getBounds().equals(offPlay.getBounds()),
                "container ON keeps detail header action bounds");
        int sampleX = samePref.width / 2;
        int sampleY = chrome + 4;
        BufferedImage onImg = render(onSame, samePref.width, samePref.height);
        check(alpha(onImg.getRGB(sampleX, sampleY)) == 255,
                "ON detail header paints opaque surface in solid fallback");
        check(alpha(onImg.getRGB(samePref.width - chrome - 4, samePref.height - chrome + 5)) > 0,
                "ON detail header paints outward shadow");
        check(alpha(render(offSame, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 0,
                "OFF detail header root surface stays transparent");
        AetherDetailHeader localOn = new AetherDetailHeader(theme, "向海的一面",
                "四首原创器乐与同步短诗。");
        localOn.setContainerModeOverride(ContainerMode.ON);
        check(localOn.isContainerSurfaceVisible()
                        && alpha(render(localOn, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 255,
                "detail header local ON overrides global OFF");
        AetherDetailHeader localOff = new AetherDetailHeader(onTheme, "向海的一面",
                "四首原创器乐与同步短诗。");
        localOff.setContainerModeOverride(ContainerMode.OFF);
        check(!localOff.isContainerSurfaceVisible()
                        && alpha(render(localOff, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 0,
                "detail header local OFF clears surface under global ON");
        localOff.setContainerModeOverride(null);
        check(localOff.effectiveContainerMode() == ContainerMode.ON
                        && alpha(render(localOff, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 255,
                "clearing detail header container override restores global ON");

        AetherTheme glassTheme = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON);
        AetherDetailHeader glass = new AetherDetailHeader(glassTheme, "向海的一面",
                "四首原创器乐与同步短诗。");
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        glass.setTransparencyOverride(TransparencyLevel.FROSTED);
        glass.setRadiusModeOverride(RadiusMode.SUBTLE);
        SurfaceStyle glassStyle = glass.resolveSurfaceStyle();
        check(glassStyle.surfaceMode() == SurfaceMode.MICA
                        && glass.effectiveTransparency() == TransparencyLevel.FROSTED
                        && glass.effectiveRadius(RadiusShape.PANEL) == 10
                        && glassStyle.translucent(),
                "detail header local surface/transparency/radius overrides win");
        Dimension glassPref = glass.getPreferredSize();
        int glassAlpha = alpha(render(glass, glassPref.width, glassPref.height)
                .getRGB(glassPref.width / 2, chrome + 4));
        check(glassAlpha > 0 && glassAlpha < 255,
                "translucent detail header surface has alpha (" + glassAlpha + ")");
        AetherTheme reducedOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON).withReducedTransparency(true);
        AetherDetailHeader reduced = new AetherDetailHeader(reducedOn, "向海的一面",
                "四首原创器乐与同步短诗。");
        SurfaceStyle reducedStyle = reduced.resolveSurfaceStyle();
        Dimension reducedPref = reduced.getPreferredSize();
        check(!reducedStyle.translucent() && reducedStyle.blurRadius() == 0
                        && reducedStyle.fillOpacity() == 1.0,
                "reduced transparency detail header resolves opaque no-blur surface");
        check(alpha(render(reduced, reducedPref.width, reducedPref.height)
                        .getRGB(reducedPref.width / 2, chrome + 4)) == 255,
                "reduced transparency detail header surface stays opaque");
        AetherDetailHeader rounded = new AetherDetailHeader(onTheme, "向海的一面",
                "四首原创器乐与同步短诗。");
        AetherDetailHeader square = new AetherDetailHeader(onTheme, "向海的一面",
                "四首原创器乐与同步短诗。");
        square.setRadiusModeOverride(RadiusMode.NONE);
        Dimension cornerPref = rounded.getPreferredSize();
        BufferedImage roundedImg = render(rounded, cornerPref.width, cornerPref.height);
        BufferedImage squareImg = render(square, cornerPref.width, cornerPref.height);
        check(rounded.effectiveRadius(RadiusShape.PANEL) == 24
                        && square.effectiveRadius(RadiusShape.PANEL) == 0
                        && alpha(squareImg.getRGB(chrome + 2, chrome + 2))
                        > alpha(roundedImg.getRGB(chrome + 2, chrome + 2)),
                "detail header radius modes follow PANEL bucket");
    }

    private static void verifyContentPanel() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CARD_CHROME;
        int inset = chrome + theme.density().cardPadding();
        AetherContentPanel blank = new AetherContentPanel(theme);
        check(blank.title().isEmpty() && blank.body().isEmpty()
                        && blank.align() == AetherContentPanel.Align.LEFT
                        && blank.actions().isEmpty()
                        && !blank.isContainerSurfaceVisible()
                        && blank.effectiveRadius(RadiusShape.PANEL) == 24
                        && blank.getAccessibleContext().getAccessibleName().equals("内容面板")
                        && blank.getAccessibleContext().getAccessibleDescription().contains("left"),
                "content panel defaults use LEFT alignment and container OFF");

        AetherContentPanel panel = new AetherContentPanel(theme, "山路变得柔软",
                "雨落在松针上，沿溪寻一盏灯。");
        AetherButton save = new AetherButton(theme, "收藏", AetherButton.Variant.PRIMARY);
        AetherButton share = new AetherButton(theme, "分享", AetherButton.Variant.SECONDARY);
        panel.addAction(save);
        panel.addAction(share);
        panel.addAction(save);
        check(panel.title().equals("山路变得柔软")
                        && panel.body().equals("雨落在松针上，沿溪寻一盏灯。")
                        && panel.actions().size() == 2
                        && panel.getAccessibleContext().getAccessibleName().equals("山路变得柔软"),
                "content panel exposes title, body, actions and accessible name");
        Dimension pref = panel.getPreferredSize();
        check(pref.width == AetherContentPanel.MIN_CONTENT_WIDTH + inset * 2,
                "content panel preferred width follows content width and padding");
        BufferedImage leftImg = render(panel, pref.width, pref.height);
        Rectangle saveLeft = save.getBounds();
        Rectangle shareLeft = share.getBounds();
        check(saveLeft.x == inset
                        && shareLeft.x == saveLeft.x + saveLeft.width + Tokens.SPACING[1]
                        && saveLeft.y == shareLeft.y
                        && saveLeft.y + saveLeft.height <= pref.height - inset,
                "content panel lays out left-aligned actions inside the padded panel");
        check(nonEmpty(leftImg) && !containsOpaqueColor(leftImg, theme.color(ColorRole.BORDER)),
                "content panel renders without solid borders");
        check(countNear(leftImg, theme.color(ColorRole.TEXT), 40, 180) > 5
                        && countNear(leftImg, theme.color(ColorRole.MUTED), 45, 80) > 5,
                "content panel paints title and muted body copy");
        check(alpha(leftImg.getRGB(pref.width / 2, chrome + 4)) == 0,
                "OFF content panel paints no root surface");

        panel.setAlign(AetherContentPanel.Align.CENTER);
        BufferedImage centerImg = render(panel, pref.width, pref.height);
        int contentWidth = pref.width - inset * 2;
        int rowWidth = save.getWidth() + Tokens.SPACING[1] + share.getWidth();
        int expectedCenterX = inset + (contentWidth - rowWidth) / 2;
        check(save.getX() == expectedCenterX
                        && share.getX() == save.getX() + save.getWidth() + Tokens.SPACING[1]
                        && panel.getAccessibleContext().getAccessibleDescription().contains("center"),
                "content panel CENTER alignment centers the action row");
        panel.setAlign(AetherContentPanel.Align.RIGHT);
        BufferedImage rightImg = render(panel, pref.width, pref.height);
        check(share.getX() + share.getWidth() == inset + contentWidth
                        && save.getX() == share.getX() - save.getWidth() - Tokens.SPACING[1]
                        && panel.getAccessibleContext().getAccessibleDescription().contains("right")
                        && diffPixels(leftImg, centerImg) > 20
                        && diffPixels(centerImg, rightImg) > 20,
                "content panel RIGHT alignment aligns actions to the trailing edge");
        panel.setAlign(AetherContentPanel.Align.LEFT);
        render(panel, pref.width, pref.height);

        String longBody = "雨落在松针上，沿溪寻一盏灯。".repeat(12);
        AetherContentPanel wrapped = new AetherContentPanel(theme, "山路变得柔软", longBody);
        Dimension wrappedPref = wrapped.getPreferredSize();
        Dimension shortPref = new AetherContentPanel(theme, "山路变得柔软",
                "雨落在松针上，沿溪寻一盏灯。").getPreferredSize();
        check(wrappedPref.height > shortPref.height,
                "content panel body copy wraps and grows the preferred height");

        BufferedImage enabledImg = render(panel, pref.width, pref.height);
        panel.setEnabled(false);
        check(!save.isEnabled() && !share.isEnabled(),
                "disabled content panel disables action buttons");
        check(diffPixels(enabledImg, render(panel, pref.width, pref.height)) > 20,
                "disabled content panel dims content");
        panel.setEnabled(true);
        check(save.isEnabled() && share.isEnabled(),
                "re-enabling content panel restores action buttons");

        AetherTheme dark = theme.withThemeMode(ThemeMode.DARK);
        BufferedImage beforeTheme = render(panel, pref.width, pref.height);
        panel.setTheme(dark);
        check(panel.theme() == dark && save.theme() == dark && share.theme() == dark,
                "content panel setTheme propagates to actions");
        check(diffPixels(beforeTheme, render(panel, pref.width, pref.height)) > 20,
                "content panel theme change re-renders");
        panel.setTheme(theme);

        AetherContentPanel removePanel = new AetherContentPanel(theme);
        AetherButton only = new AetherButton(theme, "操作", AetherButton.Variant.SECONDARY);
        removePanel.addAction(only);
        removePanel.addAction(only);
        check(removePanel.actions().size() == 1 && only.getParent() == removePanel,
                "content panel adds action buttons once");
        removePanel.removeAction(only);
        check(removePanel.actions().isEmpty() && only.getParent() == null,
                "content panel removeAction detaches the button");

        AetherTheme onTheme = theme.withContainerMode(ContainerMode.ON);
        AetherContentPanel offSame = new AetherContentPanel(theme, "山路变得柔软",
                "雨落在松针上，沿溪寻一盏灯。");
        AetherContentPanel onSame = new AetherContentPanel(onTheme, "山路变得柔软",
                "雨落在松针上，沿溪寻一盏灯。");
        AetherButton offBtn = new AetherButton(theme, "收藏", AetherButton.Variant.PRIMARY);
        AetherButton onBtn = new AetherButton(onTheme, "收藏", AetherButton.Variant.PRIMARY);
        offSame.addAction(offBtn);
        onSame.addAction(onBtn);
        Dimension samePref = offSame.getPreferredSize();
        check(onSame.isContainerSurfaceVisible()
                        && onSame.getPreferredSize().equals(samePref),
                "container ON keeps content panel layout and preferred size");
        render(onSame, samePref.width, samePref.height);
        render(offSame, samePref.width, samePref.height);
        check(onBtn.getBounds().equals(offBtn.getBounds()),
                "container ON keeps content panel action bounds");
        int sampleX = samePref.width / 2;
        int sampleY = chrome + 4;
        BufferedImage onImg = render(onSame, samePref.width, samePref.height);
        check(alpha(onImg.getRGB(sampleX, sampleY)) == 255,
                "ON content panel paints opaque surface in solid fallback");
        check(alpha(onImg.getRGB(samePref.width - chrome - 4, samePref.height - chrome + 5)) > 0,
                "ON content panel paints outward shadow");
        check(alpha(render(offSame, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 0,
                "OFF content panel root surface stays transparent");

        AetherContentPanel localOn = new AetherContentPanel(theme, "山路变得柔软",
                "雨落在松针上，沿溪寻一盏灯。");
        localOn.setContainerModeOverride(ContainerMode.ON);
        check(localOn.isContainerSurfaceVisible()
                        && alpha(render(localOn, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 255,
                "content panel local ON overrides global OFF");
        AetherContentPanel localOff = new AetherContentPanel(onTheme, "山路变得柔软",
                "雨落在松针上，沿溪寻一盏灯。");
        localOff.setContainerModeOverride(ContainerMode.OFF);
        check(!localOff.isContainerSurfaceVisible()
                        && alpha(render(localOff, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 0,
                "content panel local OFF clears surface under global ON");
        localOff.setContainerModeOverride(null);
        check(localOff.effectiveContainerMode() == ContainerMode.ON
                        && alpha(render(localOff, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 255,
                "clearing content panel container override restores global ON");

        AetherTheme glassTheme = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON);
        AetherContentPanel glass = new AetherContentPanel(glassTheme, "山路变得柔软",
                "雨落在松针上，沿溪寻一盏灯。");
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        glass.setTransparencyOverride(TransparencyLevel.FROSTED);
        glass.setRadiusModeOverride(RadiusMode.SUBTLE);
        SurfaceStyle glassStyle = glass.resolveSurfaceStyle();
        check(glassStyle.surfaceMode() == SurfaceMode.MICA
                        && glass.effectiveTransparency() == TransparencyLevel.FROSTED
                        && glass.effectiveRadius(RadiusShape.PANEL) == 10
                        && glassStyle.translucent(),
                "content panel local surface/transparency/radius overrides win");
        Dimension glassPref = glass.getPreferredSize();
        int glassAlpha = alpha(render(glass, glassPref.width, glassPref.height)
                .getRGB(glassPref.width / 2, chrome + 4));
        check(glassAlpha > 0 && glassAlpha < 255,
                "translucent content panel surface has alpha (" + glassAlpha + ")");

        AetherTheme reducedOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON).withReducedTransparency(true);
        AetherContentPanel reduced = new AetherContentPanel(reducedOn, "山路变得柔软",
                "雨落在松针上，沿溪寻一盏灯。");
        SurfaceStyle reducedStyle = reduced.resolveSurfaceStyle();
        Dimension reducedPref = reduced.getPreferredSize();
        check(!reducedStyle.translucent() && reducedStyle.blurRadius() == 0
                        && reducedStyle.fillOpacity() == 1.0,
                "reduced transparency content panel resolves opaque no-blur surface");
        check(alpha(render(reduced, reducedPref.width, reducedPref.height)
                        .getRGB(reducedPref.width / 2, chrome + 4)) == 255,
                "reduced transparency content panel surface stays opaque");

        AetherContentPanel rounded = new AetherContentPanel(onTheme, "山路变得柔软",
                "雨落在松针上，沿溪寻一盏灯。");
        AetherContentPanel square = new AetherContentPanel(onTheme, "山路变得柔软",
                "雨落在松针上，沿溪寻一盏灯。");
        square.setRadiusModeOverride(RadiusMode.NONE);
        Dimension cornerPref = rounded.getPreferredSize();
        BufferedImage roundedImg = render(rounded, cornerPref.width, cornerPref.height);
        BufferedImage squareImg = render(square, cornerPref.width, cornerPref.height);
        check(rounded.effectiveRadius(RadiusShape.PANEL) == 24
                        && square.effectiveRadius(RadiusShape.PANEL) == 0
                        && alpha(squareImg.getRGB(chrome + 2, chrome + 2))
                        > alpha(roundedImg.getRGB(chrome + 2, chrome + 2)),
                "content panel radius modes follow PANEL bucket");
    }

    private static void verifyDrawer() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CARD_CHROME;
        int inset = chrome + theme.density().cardPadding();
        AetherDrawer blank = new AetherDrawer(theme);
        check(blank.title().isEmpty() && blank.side() == AetherDrawer.Side.RIGHT
                        && blank.content() == null && blank.footerActions().isEmpty()
                        && !blank.isOpen() && !blank.isClosing()
                        && blank.transitionProgress() == 0.0
                        && !blank.isContainerSurfaceVisible()
                        && blank.effectiveRadius(RadiusShape.PANEL) == 24
                        && blank.getAccessibleContext().getAccessibleName().equals("抽屉")
                        && blank.getAccessibleContext().getAccessibleDescription()
                        .equals("Aether drawer"),
                "drawer defaults closed with RIGHT side and container OFF");

        AetherDrawer drawer = new AetherDrawer(theme, "播放队列");
        drawer.setContent(fillerPanel(300, 180));
        AetherButton done = new AetherButton(theme, "完成", AetherButton.Variant.PRIMARY);
        AetherButton cancel = new AetherButton(theme, "取消", AetherButton.Variant.SECONDARY);
        drawer.addFooterAction(done);
        drawer.addFooterAction(cancel);
        drawer.addFooterAction(done);
        check(drawer.content() != null && drawer.footerActions().size() == 2
                        && drawer.getAccessibleContext().getAccessibleName().equals("播放队列")
                        && drawer.closeButton().getAccessibleContext().getAccessibleName()
                        .equals("关闭播放队列")
                        && drawer.closeButton().getAccessibleContext().getAccessibleRole()
                        == AccessibleRole.PUSH_BUTTON
                        && !drawer.closeButton().isVisible() && !drawer.scrollPane().isVisible(),
                "drawer exposes title, content, footer actions and accessible close button");
        Dimension pref = drawer.getPreferredSize();
        check(pref.width == AetherDrawer.DRAWER_WIDTH + chrome * 2
                        && pref.height >= inset * 2 + 24 + 16 + 180 + 16,
                "drawer preferred size follows width token and content height");
        drawer.setOpenImmediate(true);
        check(drawer.isOpen() && !drawer.isClosing()
                        && drawer.transitionProgress() == 1.0
                        && drawer.closeButton().isVisible() && drawer.scrollPane().isVisible()
                        && done.isVisible() && cancel.isVisible(),
                "drawer open immediate shows header controls, body and footer");
        BufferedImage img = render(drawer, pref.width, pref.height);
        Rectangle bodyBounds = drawer.scrollPane().getBounds();
        Rectangle doneBounds = done.getBounds();
        Rectangle cancelBounds = cancel.getBounds();
        Rectangle closeBounds = drawer.closeButton().getBounds();
        Rectangle footerBounds = drawer.footerBounds();
        check(bodyBounds.x == inset && bodyBounds.width == pref.width - inset * 2
                        && bodyBounds.y == inset + 24 + 16
                        && bodyBounds.height == 180,
                "drawer lays out scrollable body between header and footer");
        check(closeBounds.x == pref.width - inset - 24 && closeBounds.y == inset
                        && closeBounds.width == 24 && closeBounds.height == 24,
                "drawer places the close button in the header");
        check(footerBounds != null && footerBounds.y == bodyBounds.y + bodyBounds.height + 16
                        && doneBounds.y == cancelBounds.y
                        && cancelBounds.x == doneBounds.x + doneBounds.width + Tokens.SPACING[1]
                        && cancelBounds.x + cancelBounds.width == pref.width - inset,
                "drawer right-aligns footer actions below the body");
        check(nonEmpty(img) && !containsOpaqueColor(img, theme.color(ColorRole.BORDER)),
                "drawer renders without solid borders");
        check(countNear(img, theme.color(ColorRole.TEXT), 40, 180) > 5,
                "drawer paints the header title");
        check(alpha(img.getRGB(pref.width / 2, chrome + 4)) == 0,
                "OFF drawer paints no root surface");

        drawer.setOpenImmediate(false);
        check(!drawer.isOpen() && !drawer.closeButton().isVisible()
                        && !drawer.scrollPane().isVisible() && !done.isVisible(),
                "closing drawer hides header controls, body and footer");
        drawer.open();
        check(drawer.isOpen() && drawer.isAnimating()
                        && drawer.transitionProgress() < 0.999,
                "drawer open starts slow transition");
        check(waitUntil(() -> !drawer.isAnimating()
                        && drawer.transitionProgress() >= 0.999, 1500),
                "drawer open transition completes");
        drawer.closeButton().doClick();
        check(drawer.isClosing() && drawer.isAnimating(),
                "drawer close button starts close transition");
        check(waitUntil(() -> !drawer.isOpen() && !drawer.isClosing()
                        && drawer.transitionProgress() == 0.0
                        && !drawer.isAnimating(), 1500),
                "drawer close transition completes");

        drawer.setOpenImmediate(true);
        BufferedImage fullImg = render(drawer, pref.width, pref.height);
        drawer.setTransitionProgress(0.5);
        check(close(drawer.transitionProgress(), 0.5) && !drawer.isAnimating(),
                "drawer transition progress setter is deterministic");
        BufferedImage midImg = render(drawer, pref.width, pref.height);
        drawer.setTransitionProgress(2.0);
        check(close(drawer.transitionProgress(), 1.0),
                "drawer transition progress clamps to 1");
        drawer.setTransitionProgress(-1.0);
        check(close(drawer.transitionProgress(), 0.0),
                "drawer transition progress clamps to 0");
        drawer.setTransitionProgress(0.5);
        check(diffPixels(fullImg, midImg) > 200
                        && maxAlpha(midImg) < 255 && maxAlpha(midImg) > 0,
                "drawer transition translates and fades the panel");

        AetherTheme reducedMotion = theme.withReducedMotion(true);
        AetherDrawer reducedDrawer = new AetherDrawer(reducedMotion, "队列");
        reducedDrawer.open();
        check(reducedDrawer.isOpen() && reducedDrawer.transitionProgress() == 1.0
                        && !reducedDrawer.isAnimating(),
                "reduced motion drawer open jumps to final state");
        reducedDrawer.setTransitionProgress(0.4);
        reducedDrawer.close();
        check(!reducedDrawer.isOpen() && !reducedDrawer.isClosing()
                        && reducedDrawer.transitionProgress() == 0.0
                        && !reducedDrawer.isAnimating(),
                "reduced motion drawer close jumps to closed state");

        AetherDrawer scrolling = new AetherDrawer(theme, "长列表");
        scrolling.setContent(fillerPanel(300, 900));
        scrolling.setOpenImmediate(true);
        Dimension tallPref = scrolling.getPreferredSize();
        check(tallPref.height > 900,
                "drawer preferred height grows with tall content");
        render(scrolling, tallPref.width, 360);
        JScrollPane sp = scrolling.scrollPane();
        check(sp.getViewport().getViewSize().height > sp.getViewport().getExtentSize().height
                        && sp.getVerticalScrollBar().isVisible(),
                "drawer body scrolls internally when content overflows");

        AetherTheme onTheme = theme.withContainerMode(ContainerMode.ON);
        AetherDrawer offSame = new AetherDrawer(theme, "播放队列");
        AetherDrawer onSame = new AetherDrawer(onTheme, "播放队列");
        offSame.setContent(fillerPanel(300, 180));
        onSame.setContent(fillerPanel(300, 180));
        AetherButton offDone = new AetherButton(theme, "完成", AetherButton.Variant.PRIMARY);
        AetherButton onDone = new AetherButton(onTheme, "完成", AetherButton.Variant.PRIMARY);
        offSame.addFooterAction(offDone);
        onSame.addFooterAction(onDone);
        offSame.setOpenImmediate(true);
        onSame.setOpenImmediate(true);
        Dimension samePref = offSame.getPreferredSize();
        check(onSame.isContainerSurfaceVisible()
                        && onSame.getPreferredSize().equals(samePref),
                "container ON keeps drawer layout and preferred size");
        render(onSame, samePref.width, samePref.height);
        render(offSame, samePref.width, samePref.height);
        check(onDone.getBounds().equals(offDone.getBounds())
                        && onSame.scrollPane().getBounds().equals(offSame.scrollPane().getBounds()),
                "container ON keeps drawer child bounds");
        int sampleX = samePref.width / 2;
        int sampleY = chrome + 4;
        BufferedImage onImg = render(onSame, samePref.width, samePref.height);
        check(alpha(onImg.getRGB(sampleX, sampleY)) == 255,
                "ON drawer paints opaque surface in solid fallback");
        check(alpha(onImg.getRGB(samePref.width - chrome - 4, samePref.height - chrome + 5)) > 0,
                "ON drawer paints outward float shadow");
        check(alpha(render(offSame, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 0,
                "OFF drawer root surface stays transparent");

        onSame.setTransitionProgress(0.5);
        BufferedImage rightMid = render(onSame, samePref.width, samePref.height);
        onSame.setSide(AetherDrawer.Side.LEFT);
        check(onSame.side() == AetherDrawer.Side.LEFT,
                "drawer side setter updates state");
        BufferedImage leftMid = render(onSame, samePref.width, samePref.height);
        check(diffPixels(rightMid, leftMid) > 1000
                        && alpha(rightMid.getRGB(samePref.width - 4, samePref.height / 2)) > 0
                        && alpha(rightMid.getRGB(4, samePref.height / 2)) == 0
                        && alpha(leftMid.getRGB(4, samePref.height / 2)) > 0
                        && alpha(leftMid.getRGB(samePref.width - 4, samePref.height / 2)) == 0,
                "drawer side controls the slide direction");
        onSame.setSide(AetherDrawer.Side.RIGHT);
        onSame.setTransitionProgress(1.0);

        AetherDrawer localOn = new AetherDrawer(theme, "播放队列");
        localOn.setOpenImmediate(true);
        localOn.setContainerModeOverride(ContainerMode.ON);
        check(localOn.isContainerSurfaceVisible()
                        && alpha(render(localOn, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 255,
                "drawer local ON overrides global OFF");
        AetherDrawer localOff = new AetherDrawer(onTheme, "播放队列");
        localOff.setOpenImmediate(true);
        localOff.setContainerModeOverride(ContainerMode.OFF);
        check(!localOff.isContainerSurfaceVisible()
                        && alpha(render(localOff, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 0,
                "drawer local OFF clears surface under global ON");
        localOff.setContainerModeOverride(null);
        check(localOff.effectiveContainerMode() == ContainerMode.ON
                        && alpha(render(localOff, samePref.width, samePref.height)
                        .getRGB(sampleX, sampleY)) == 255,
                "clearing drawer container override restores global ON");

        AetherTheme glassTheme = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON);
        AetherDrawer glass = new AetherDrawer(glassTheme, "播放队列");
        glass.setOpenImmediate(true);
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        glass.setTransparencyOverride(TransparencyLevel.FROSTED);
        glass.setRadiusModeOverride(RadiusMode.SUBTLE);
        SurfaceStyle glassStyle = glass.resolveSurfaceStyle();
        Dimension glassPref = glass.getPreferredSize();
        check(glassStyle.surfaceMode() == SurfaceMode.MICA
                        && glass.effectiveTransparency() == TransparencyLevel.FROSTED
                        && glass.effectiveRadius(RadiusShape.PANEL) == 10
                        && glassStyle.translucent(),
                "drawer local surface/transparency/radius overrides win");
        int glassAlpha = alpha(render(glass, glassPref.width, glassPref.height)
                .getRGB(glassPref.width / 2, chrome + 4));
        check(glassAlpha > 0 && glassAlpha < 255,
                "translucent drawer surface has alpha (" + glassAlpha + ")");

        AetherTheme reducedOn = theme.withBackdropBlurAvailable(true)
                .withContainerMode(ContainerMode.ON).withReducedTransparency(true);
        AetherDrawer reduced = new AetherDrawer(reducedOn, "播放队列");
        reduced.setOpenImmediate(true);
        SurfaceStyle reducedStyle = reduced.resolveSurfaceStyle();
        Dimension reducedPref = reduced.getPreferredSize();
        check(!reducedStyle.translucent() && reducedStyle.blurRadius() == 0
                        && reducedStyle.fillOpacity() == 1.0,
                "reduced transparency drawer resolves opaque no-blur surface");
        check(alpha(render(reduced, reducedPref.width, reducedPref.height)
                        .getRGB(reducedPref.width / 2, chrome + 4)) == 255,
                "reduced transparency drawer surface stays opaque");

        AetherDrawer rounded = new AetherDrawer(onTheme, "播放队列");
        rounded.setOpenImmediate(true);
        AetherDrawer square = new AetherDrawer(onTheme, "播放队列");
        square.setOpenImmediate(true);
        square.setRadiusModeOverride(RadiusMode.NONE);
        Dimension cornerPref = rounded.getPreferredSize();
        BufferedImage roundedImg = render(rounded, cornerPref.width, cornerPref.height);
        BufferedImage squareImg = render(square, cornerPref.width, cornerPref.height);
        check(rounded.effectiveRadius(RadiusShape.PANEL) == 24
                        && square.effectiveRadius(RadiusShape.PANEL) == 0
                        && alpha(squareImg.getRGB(chrome + 2, chrome + 2))
                        > alpha(roundedImg.getRGB(chrome + 2, chrome + 2)),
                "drawer radius modes follow PANEL bucket");

        AetherDrawer disabledDrawer = new AetherDrawer(theme, "队列");
        disabledDrawer.setContent(fillerPanel(120, 60));
        AetherButton disabledAction = new AetherButton(theme, "完成",
                AetherButton.Variant.PRIMARY);
        disabledDrawer.addFooterAction(disabledAction);
        disabledDrawer.setOpenImmediate(true);
        Dimension disabledPref = disabledDrawer.getPreferredSize();
        BufferedImage enabledImg = render(disabledDrawer, disabledPref.width,
                disabledPref.height);
        disabledDrawer.setEnabled(false);
        check(!disabledAction.isEnabled() && !disabledDrawer.closeButton().isEnabled(),
                "disabled drawer disables close and footer actions");
        check(diffPixels(enabledImg, render(disabledDrawer, disabledPref.width,
                        disabledPref.height)) > 20,
                "disabled drawer dims its content");
        disabledDrawer.setEnabled(true);
        check(disabledAction.isEnabled() && disabledDrawer.closeButton().isEnabled(),
                "re-enabling drawer restores close and footer actions");

        AetherDrawer themeDrawer = new AetherDrawer(theme, "队列");
        themeDrawer.setOpenImmediate(true);
        AetherButton themeAction = new AetherButton(theme, "完成",
                AetherButton.Variant.PRIMARY);
        themeDrawer.addFooterAction(themeAction);
        Dimension themePref = themeDrawer.getPreferredSize();
        BufferedImage beforeTheme = render(themeDrawer, themePref.width, themePref.height);
        AetherTheme dark = theme.withThemeMode(ThemeMode.DARK);
        themeDrawer.setTheme(dark);
        check(themeDrawer.theme() == dark && themeAction.theme() == dark,
                "drawer setTheme propagates to footer actions");
        check(diffPixels(beforeTheme, render(themeDrawer, themePref.width, themePref.height)) > 20,
                "drawer theme change re-renders");

        AetherDrawer removal = new AetherDrawer(theme, "队列");
        AetherButton act = new AetherButton(theme, "完成", AetherButton.Variant.PRIMARY);
        removal.addFooterAction(act);
        removal.addFooterAction(act);
        check(removal.footerActions().size() == 1 && act.getParent() == removal,
                "drawer adds footer action buttons once");
        removal.removeFooterAction(act);
        check(removal.footerActions().isEmpty() && act.getParent() == null,
                "drawer removeFooterAction detaches the button");
    }

    private static JPanel fillerPanel(int width, int height) {
        JPanel panel = new JPanel();
        panel.setOpaque(false);
        panel.setPreferredSize(new Dimension(width, height));
        return panel;
    }

    private static void verifySkeleton() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CONTROL_CHROME;
        AetherSkeleton blank = new AetherSkeleton(theme);
        check(blank.shape() == AetherSkeleton.Shape.TEXT
                        && blank.isShimmerEnabled() && blank.isShimmerActive()
                        && blank.isAnimating()
                        && blank.getAccessibleContext().getAccessibleName().equals("加载骨架")
                        && blank.getAccessibleContext().getAccessibleDescription()
                        .equals("Aether skeleton · text")
                        && blank.effectiveRadius(RadiusShape.MICRO) == 8
                        && blank.effectiveRadius(RadiusShape.PANEL) == 24,
                "skeleton defaults to text with shimmer and accessible name");
        Dimension textPref = blank.getPreferredSize();
        check(textPref.width == AetherSkeleton.PREFERRED_WIDTH + chrome * 2
                        && textPref.height == AetherSkeleton.TEXT_HEIGHT + chrome * 2,
                "text skeleton preferred size follows default dimensions");
        check(waitUntil(() -> blank.shimmerProgress() > 0.0, 800),
                "skeleton shimmer animation advances progress");
        blank.setShimmer(false);
        check(!blank.isShimmerEnabled() && !blank.isShimmerActive() && !blank.isAnimating(),
                "skeleton static mode stops shimmer");

        AetherSkeleton block = new AetherSkeleton(theme, AetherSkeleton.Shape.BLOCK);
        block.setShimmer(false);
        AetherSkeleton circle = new AetherSkeleton(theme, AetherSkeleton.Shape.CIRCLE);
        circle.setShimmer(false);
        Dimension blockPref = block.getPreferredSize();
        Dimension circlePref = circle.getPreferredSize();
        check(blockPref.width == AetherSkeleton.PREFERRED_WIDTH + chrome * 2
                        && blockPref.height == AetherSkeleton.BLOCK_HEIGHT + chrome * 2
                        && circlePref.width == AetherSkeleton.CIRCLE_SIZE + chrome * 2
                        && circlePref.height == circlePref.width,
                "block and circle skeletons expose their shape sizes");

        BufferedImage staticImg = render(blank, textPref.width, textPref.height);
        check(nonEmpty(staticImg) && !containsOpaqueColor(staticImg, theme.color(ColorRole.BORDER)),
                "static skeleton renders without solid borders");
        int centerX = textPref.width / 2;
        int centerY = textPref.height / 2;
        check(alpha(staticImg.getRGB(centerX, centerY)) == 255
                        && nearColor(staticImg.getRGB(centerX, centerY),
                        theme.color(ColorRole.SOFT), 4),
                "skeleton paints the soft placeholder fill");

        AetherSkeleton roundText = new AetherSkeleton(theme, AetherSkeleton.Shape.TEXT);
        roundText.setShimmer(false);
        AetherSkeleton squareText = new AetherSkeleton(theme, AetherSkeleton.Shape.TEXT);
        squareText.setShimmer(false);
        squareText.setRadiusModeOverride(RadiusMode.NONE);
        BufferedImage roundTextImg = render(roundText, textPref.width, textPref.height);
        BufferedImage squareTextImg = render(squareText, textPref.width, textPref.height);
        check(alpha(squareTextImg.getRGB(chrome + 1, chrome + 1))
                        > alpha(roundTextImg.getRGB(chrome + 1, chrome + 1)),
                "text skeleton radius follows MICRO bucket");
        AetherSkeleton squareBlock = new AetherSkeleton(theme, AetherSkeleton.Shape.BLOCK);
        squareBlock.setShimmer(false);
        squareBlock.setRadiusModeOverride(RadiusMode.NONE);
        BufferedImage roundBlockImg = render(block, blockPref.width, blockPref.height);
        BufferedImage squareBlockImg = render(squareBlock, blockPref.width, blockPref.height);
        check(alpha(squareBlockImg.getRGB(chrome + 2, chrome + 2))
                        > alpha(roundBlockImg.getRGB(chrome + 2, chrome + 2)),
                "block skeleton radius follows PANEL bucket");
        AetherSkeleton roundCircle = new AetherSkeleton(theme, AetherSkeleton.Shape.CIRCLE);
        roundCircle.setShimmer(false);
        AetherSkeleton squareCircle = new AetherSkeleton(theme, AetherSkeleton.Shape.CIRCLE);
        squareCircle.setShimmer(false);
        squareCircle.setRadiusModeOverride(RadiusMode.NONE);
        BufferedImage circleImg = render(roundCircle, circlePref.width, circlePref.height);
        BufferedImage squareCircleImg = render(squareCircle, circlePref.width, circlePref.height);
        check(alpha(circleImg.getRGB(circlePref.width / 2, circlePref.height / 2)) == 255
                        && diffPixels(circleImg, squareCircleImg) == 0,
                "circle skeleton stays circular under every radius mode");

        AetherSkeleton shimmerA = new AetherSkeleton(theme, AetherSkeleton.Shape.BLOCK);
        shimmerA.setShimmerProgress(0.2);
        check(close(shimmerA.shimmerProgress(), 0.2) && !shimmerA.isAnimating(),
                "skeleton shimmer progress setter is deterministic");
        BufferedImage shimmerImgA = render(shimmerA, blockPref.width, blockPref.height);
        shimmerA.setShimmerProgress(0.8);
        BufferedImage shimmerImgB = render(shimmerA, blockPref.width, blockPref.height);
        check(diffPixels(shimmerImgA, shimmerImgB) > 50,
                "skeleton shimmer phase changes the highlight position");

        AetherTheme reducedMotion = theme.withReducedMotion(true);
        AetherSkeleton reduced = new AetherSkeleton(reducedMotion, AetherSkeleton.Shape.TEXT);
        reduced.setShimmer(true);
        check(!reduced.isShimmerActive() && !reduced.isAnimating()
                        && reduced.shimmerProgress() == 0.0,
                "reduced motion skeleton keeps static placeholder without shimmer");
        AetherSkeleton staticSame = new AetherSkeleton(theme, AetherSkeleton.Shape.TEXT);
        staticSame.setShimmer(false);
        check(diffPixels(render(reduced, textPref.width, textPref.height),
                        render(staticSame, textPref.width, textPref.height)) == 0,
                "reduced motion skeleton matches the static placeholder");

        AetherTheme glassTheme = theme.withBackdropBlurAvailable(true);
        AetherSkeleton glass = new AetherSkeleton(glassTheme, AetherSkeleton.Shape.BLOCK);
        glass.setShimmer(false);
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        glass.setTransparencyOverride(TransparencyLevel.FROSTED);
        BufferedImage glassImg = render(glass, blockPref.width, blockPref.height);
        int glassAlpha = alpha(glassImg.getRGB(blockPref.width / 2, blockPref.height / 2));
        check(glass.resolveSurfaceStyle().surfaceMode() == SurfaceMode.MICA
                        && glass.effectiveTransparency() == TransparencyLevel.FROSTED
                        && glassAlpha > 0 && glassAlpha < 255,
                "skeleton local surface/transparency overrides soften fill alpha ("
                        + glassAlpha + ")");
        AetherSkeleton opaque = new AetherSkeleton(glassTheme.withReducedTransparency(true),
                AetherSkeleton.Shape.BLOCK);
        opaque.setShimmer(false);
        check(alpha(render(opaque, blockPref.width, blockPref.height)
                        .getRGB(blockPref.width / 2, blockPref.height / 2)) == 255,
                "reduced transparency keeps skeleton fill opaque");

        AetherSkeleton custom = new AetherSkeleton(theme, AetherSkeleton.Shape.TEXT);
        custom.setShimmer(false);
        custom.setSkeletonWidth(120);
        custom.setSkeletonHeight(18);
        Dimension customPref = custom.getPreferredSize();
        check(custom.skeletonWidth() == 120 && custom.skeletonHeight() == 18
                        && customPref.width == 120 + chrome * 2
                        && customPref.height == 18 + chrome * 2,
                "skeleton width and height overrides update preferred size");
        AetherSkeleton largeCircle = new AetherSkeleton(theme, AetherSkeleton.Shape.CIRCLE);
        largeCircle.setShimmer(false);
        largeCircle.setCircleSize(64);
        Dimension largePref = largeCircle.getPreferredSize();
        check(largeCircle.circleSize() == 64 && largePref.width == 64 + chrome * 2
                        && largePref.height == 64 + chrome * 2,
                "skeleton circle size override updates preferred size");

        AetherSkeleton offContainer = new AetherSkeleton(theme, AetherSkeleton.Shape.BLOCK);
        offContainer.setShimmer(false);
        AetherSkeleton onContainer = new AetherSkeleton(
                theme.withContainerMode(ContainerMode.ON), AetherSkeleton.Shape.BLOCK);
        onContainer.setShimmer(false);
        check(diffPixels(render(offContainer, blockPref.width, blockPref.height),
                        render(onContainer, blockPref.width, blockPref.height)) == 0,
                "skeleton ignores container mode like a control");
    }

    private static void verifyOrientation() {
        AetherTheme theme = AetherTheme.defaults();
        AetherTheme reduced = theme.withReducedMotion(true);

        check(Orientation.HORIZONTAL.key().equals("horizontal")
                        && Orientation.VERTICAL.key().equals("vertical")
                        && Orientation.fromKey("vertical") == Orientation.VERTICAL
                        && Orientation.fromKey(" HORIZONTAL ") == Orientation.HORIZONTAL
                        && Orientation.fromKey("unknown") == Orientation.HORIZONTAL
                        && Orientation.fromKey(null) == Orientation.HORIZONTAL,
                "orientation keys and horizontal default");

        // Tabs: default stays horizontal; vertical stacks tabs in a left column.
        AetherTabs defaultTabs = new AetherTabs(theme);
        defaultTabs.addTab("概览");
        defaultTabs.addTab("记录");
        defaultTabs.addTab("设置");
        check(defaultTabs.orientation() == Orientation.HORIZONTAL && !defaultTabs.isVertical(),
                "tabs default to horizontal orientation");
        Dimension horizontalPref = defaultTabs.getPreferredSize();

        AetherTabs vertical = new AetherTabs(reduced, Orientation.VERTICAL);
        vertical.addTab("概览");
        vertical.addTab("记录", new AetherLabel(reduced, "右栏内容"));
        vertical.addTab("设置");
        check(vertical.orientation() == Orientation.VERTICAL && vertical.isVertical(),
                "tabs accept vertical orientation in constructor");
        Dimension verticalPref = vertical.getPreferredSize();
        check(verticalPref.height > horizontalPref.height,
                "vertical tabs grow tall instead of wide");
        check(verticalPref.width > vertical.getComponent(0).getPreferredSize().width,
                "vertical tabs reserve tab column and content column");

        BufferedImage verticalImg = render(vertical, verticalPref.width, verticalPref.height);
        check(nonEmpty(verticalImg), "vertical tabs render non-empty");
        check(countNear(verticalImg, theme.color(ColorRole.PRIMARY), 55, 120) > 8,
                "vertical selected tab draws primary underline");
        check(!containsOpaqueColor(verticalImg, theme.color(ColorRole.BORDER)),
                "vertical tabs draw no border");

        // Vertical tab keyboard bindings: Up/Down move, Home/End jump, horizontal keys unbound.
        vertical.getActionMap().get("aether-next").actionPerformed(null);
        check(vertical.selectedIndex() == 1, "vertical tabs next selects second tab");
        vertical.getActionMap().get("aether-prev").actionPerformed(null);
        check(vertical.selectedIndex() == 0, "vertical tabs previous moves back");
        vertical.getActionMap().get("aether-prev").actionPerformed(null);
        check(vertical.selectedIndex() == 2, "vertical tabs previous wraps to last");
        vertical.getActionMap().get("aether-first").actionPerformed(null);
        check(vertical.selectedIndex() == 0, "vertical tabs Home selects first");
        vertical.getActionMap().get("aether-last").actionPerformed(null);
        check(vertical.selectedIndex() == 2, "vertical tabs End selects last");
        check(vertical.getInputMap(JComponent.WHEN_FOCUSED)
                        .get(javax.swing.KeyStroke.getKeyStroke(KeyEvent.VK_DOWN, 0)) != null
                        && vertical.getInputMap(JComponent.WHEN_FOCUSED)
                        .get(javax.swing.KeyStroke.getKeyStroke(KeyEvent.VK_UP, 0)) != null
                        && vertical.getInputMap(JComponent.WHEN_FOCUSED)
                        .get(javax.swing.KeyStroke.getKeyStroke(KeyEvent.VK_LEFT, 0)) == null
                        && vertical.getInputMap(JComponent.WHEN_FOCUSED)
                        .get(javax.swing.KeyStroke.getKeyStroke(KeyEvent.VK_RIGHT, 0)) == null,
                "vertical tabs bind Up/Down only");

        // Content panel sits to the right of the vertical tab column.
        vertical.setSelectedIndexImmediate(1);
        vertical.setSize(verticalPref);
        vertical.doLayout();
        Component content = vertical.getComponent(0);
        check(content.getX() > AetherPainter.CONTROL_CHROME + 48,
                "vertical tab content lays out to the right of tab column");
        check(content.getY() == AetherPainter.CONTROL_CHROME,
                "vertical tab content aligns to the top chrome");
        check(content.getWidth() > 0 && content.getHeight() > 0,
                "vertical tab content receives positive bounds");
        check(content.isVisible(), "selected tab content visible in vertical layout");

        // Hit testing follows the vertical column.
        vertical.setSelectedIndexImmediate(0);
        int probeX = AetherPainter.CONTROL_CHROME + 4 + 8;
        int probeY = AetherPainter.CONTROL_CHROME + 4 + 8;
        vertical.dispatchEvent(new MouseEvent(vertical, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, probeX, probeY, 1,
                false, MouseEvent.BUTTON1));
        vertical.dispatchEvent(new MouseEvent(vertical, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, probeX, probeY, 1, false, MouseEvent.BUTTON1));
        check(vertical.selectedIndex() == 0, "vertical tab click selects first tab");

        AetherTabs setOrientationTabs = new AetherTabs(theme);
        setOrientationTabs.addTab("一");
        setOrientationTabs.addTab("二");
        javax.swing.KeyStroke rename = javax.swing.KeyStroke.getKeyStroke(KeyEvent.VK_F2, 0);
        setOrientationTabs.getInputMap().put(rename, "rename");
        setOrientationTabs.setOrientation("vertical");
        check("rename".equals(setOrientationTabs.getInputMap().get(rename)),
                "vertical rebind keeps application shortcuts");
        check(setOrientationTabs.orientation() == Orientation.VERTICAL,
                "setOrientation(String) switches to vertical");
        check(setOrientationTabs.getPreferredSize().height
                        > new AetherTabs(theme).getPreferredSize().height,
                "setOrientation recomputes preferred size");
        setOrientationTabs.setOrientation(Orientation.HORIZONTAL);
        check(setOrientationTabs.orientation() == Orientation.HORIZONTAL
                        && setOrientationTabs.getInputMap(JComponent.WHEN_FOCUSED)
                        .get(javax.swing.KeyStroke.getKeyStroke(KeyEvent.VK_RIGHT, 0)) != null,
                "setOrientation back to horizontal rebinds left/right");

        // Narrow width: the vertical column clamps and drawing stays inside the component.
        AetherTabs narrow = new AetherTabs(reduced, Orientation.VERTICAL);
        narrow.addTab("很长很长的标签");
        narrow.addTab("第二个标签");
        int narrowW = 70;
        narrow.setSize(narrowW, 120);
        narrow.doLayout();
        BufferedImage narrowImg = render(narrow, narrowW, 120);
        check(nonEmpty(narrowImg), "narrow vertical tabs render without exception");
        AetherTabs withContent = new AetherTabs(reduced, Orientation.VERTICAL);
        AetherLabel panel = new AetherLabel(reduced, "Panel content");
        withContent.addTab("Overview and advanced settings", panel);
        withContent.addTab("Activity");
        withContent.setSize(240, 144);
        withContent.doLayout();
        check(panel.isVisible() && panel.getWidth() >= 96 && panel.getX() + panel.getWidth() <= 240,
                "long vertical labels leave room for the selected panel");

        AetherTabs focusTabs = new AetherTabs(reduced, Orientation.VERTICAL);
        focusTabs.addTab("焦点");
        focusTabs.addTab("其他");
        focusTabs.setSelectionProgress(1.0);
        BufferedImage restImg = render(focusTabs);
        focusTabs.setShowFocusRing(true);
        BufferedImage focusImg = render(focusTabs);
        check(countDiffNear(focusImg, restImg, theme.color(ColorRole.PRIMARY), 12, 64) > 10,
                "vertical tabs focus highlight uses primary colour");

        AetherTabs disabled = new AetherTabs(reduced, Orientation.VERTICAL);
        disabled.addTab("禁用");
        disabled.addTab("次项");
        disabled.setEnabled(false);
        BufferedImage disabledImg = render(disabled);
        check(maxAlpha(disabledImg) > 40 && maxAlpha(disabledImg) <= 160,
                "disabled vertical tabs render at reduced alpha");
        disabled.getActionMap().get("aether-next").actionPerformed(null);
        check(disabled.selectedIndex() == 0, "disabled vertical tabs ignore keyboard");

        // Radio group vertical layout stacks left-aligned with shared token gap.
        AetherRadioGroup radioGroup = new AetherRadioGroup();
        AetherRadio r0 = new AetherRadio(theme, "五分钟", true);
        AetherRadio r1 = new AetherRadio(theme, "十分钟", false);
        AetherRadio r2 = new AetherRadio(theme, "十五分钟", false);
        radioGroup.add(r0);
        radioGroup.add(r1);
        radioGroup.add(r2);
        check(radioGroup.orientation() == Orientation.HORIZONTAL && radioGroup.gap() == Tokens.SPACING[1],
                "radio group defaults to horizontal with token gap");
        radioGroup.setOrientation(Orientation.VERTICAL);
        check(radioGroup.orientation() == Orientation.VERTICAL, "radio group switches to vertical");
        JPanel host = new JPanel(null);
        host.add(r0);
        host.add(r1);
        host.add(r2);
        Dimension groupPref = radioGroup.preferredSize();
        host.setSize(groupPref.width + 20, groupPref.height + 20);
        radioGroup.layout(host);
        check(r0.getX() == 0 && r1.getX() == 0 && r2.getX() == 0,
                "vertical radio group aligns radios to the left");
        check(r1.getY() == r0.getY() + r0.getHeight() + radioGroup.gap()
                        && r2.getY() == r1.getY() + r1.getHeight() + radioGroup.gap(),
                "vertical radio group stacks radios with uniform gap");
        check(groupPref.height >= r0.getHeight() + r1.getHeight() + r2.getHeight()
                        + radioGroup.gap() * 2,
                "radio group preferred size includes all stacked radios");

        JPanel narrowHost = new JPanel(null);
        narrowHost.add(r0);
        narrowHost.add(r1);
        narrowHost.setSize(60, 200);
        radioGroup.layout(narrowHost);
        check(r0.getWidth() <= 60 && r1.getWidth() <= 60,
                "narrow radio group clamps radio width to container");

        AetherRadioGroup other = new AetherRadioGroup();
        r0.setSelectedImmediate(true);
        other.add(r1);
        r1.setSelectedImmediate(true);
        check(radioGroup.radios().size() == 2 && r0.isSelected() && other.selectedRadio() == r1,
                "moving a radio detaches its old group");
        radioGroup.remove(r2);
        r2.setSelectedImmediate(true);
        check(r0.isSelected(), "removed radio cannot change the old group");

        // Field group stacks checkbox/switch/radio vertically or flows horizontally.
        AetherFieldGroup fieldGroup = new AetherFieldGroup(theme);
        AetherCheckbox checkA = new AetherCheckbox(theme, "记住选择", true);
        AetherSwitch switchA = new AetherSwitch(theme, true);
        AetherRadio radioA = new AetherRadio(theme, "仅一次", false);
        check(fieldGroup.addField(checkA) == 0 && fieldGroup.addField(switchA) == 1
                        && fieldGroup.addField(radioA) == 2,
                "field group tracks added fields");
        check(fieldGroup.orientation() == Orientation.HORIZONTAL && fieldGroup.fields().size() == 3,
                "field group defaults to horizontal");
        Dimension fieldHorizontal = fieldGroup.getPreferredSize();
        fieldGroup.setOrientation(Orientation.VERTICAL);
        Dimension fieldVertical = fieldGroup.getPreferredSize();
        check(fieldVertical.height > fieldHorizontal.height
                        && fieldVertical.width <= fieldHorizontal.width,
                "vertical field group stacks fields in a column");
        fieldGroup.setSize(fieldVertical);
        fieldGroup.doLayout();
        check(checkA.getX() == 0 && switchA.getX() == 0 && radioA.getX() == 0,
                "vertical field group aligns fields left");
        check(switchA.getY() == checkA.getY() + checkA.getHeight() + fieldGroup.gap()
                        && radioA.getY() == switchA.getY() + switchA.getHeight() + fieldGroup.gap(),
                "vertical field group stacks fields with gap");
        check(fieldGroup.getAccessibleContext().getAccessibleName().equals("Field group")
                        && fieldGroup.getAccessibleContext().getAccessibleDescription().equals("vertical"),
                "field group exposes accessible orientation");
        fieldGroup.setSize(50, 200);
        fieldGroup.doLayout();
        check(checkA.getWidth() <= 50 && switchA.getWidth() <= 50 && radioA.getWidth() <= 50,
                "narrow field group clamps field widths");
        fieldGroup.removeField(switchA);
        check(fieldGroup.fields().size() == 2 && switchA.getParent() == null,
                "field group removes fields from its container");
    }

    private static void verifySpinner() {
        AetherTheme theme = AetherTheme.defaults();
        int chrome = AetherPainter.CONTROL_CHROME;
        AetherSpinner blank = new AetherSpinner(theme);
        check(blank.variant() == AetherSpinner.Variant.ORBIT
                        && blank.sizePreset() == AetherSpinner.Size.MEDIUM
                        && blank.isSpinning() && blank.isAnimating()
                        && blank.angle() == 0.0 && blank.progress() == 0.0
                        && blank.getAccessibleContext().getAccessibleName().equals("加载中")
                        && blank.getAccessibleContext().getAccessibleDescription()
                        .equals("Aether spinner · orbit"),
                "spinner defaults to orbit medium with spinning and accessible name");
        check(waitUntil(() -> blank.angle() > 0.0, 800),
                "spinner animation advances the angle state");
        blank.setSpinning(false);
        check(!blank.isSpinning() && !blank.isAnimating(),
                "stopping the spinner keeps the static angle");
        Dimension medPref = blank.getPreferredSize();
        check(medPref.width == AetherSpinner.Size.MEDIUM.size() + chrome * 2
                        && medPref.height == medPref.width,
                "spinner preferred size follows the medium preset");

        AetherTheme reducedMotion = theme.withReducedMotion(true);
        AetherSpinner small = new AetherSpinner(reducedMotion);
        small.setSizePreset(AetherSpinner.Size.SMALL);
        AetherSpinner large = new AetherSpinner(reducedMotion);
        large.setSizePreset(AetherSpinner.Size.LARGE);
        check(small.sizePreset() == AetherSpinner.Size.SMALL
                        && small.getPreferredSize().width
                        == AetherSpinner.Size.SMALL.size() + chrome * 2
                        && large.sizePreset() == AetherSpinner.Size.LARGE
                        && large.getPreferredSize().width
                        == AetherSpinner.Size.LARGE.size() + chrome * 2,
                "spinner small and large presets update preferred size");

        AetherSpinner.Variant[] variants = AetherSpinner.Variant.values();
        List<BufferedImage> variantImgs = new ArrayList<>();
        for (AetherSpinner.Variant variant : variants) {
            AetherSpinner sp = new AetherSpinner(theme, variant);
            sp.setSpinning(false);
            sp.setAngle(0.0);
            check(!sp.isAnimating() && sp.getAccessibleContext().getAccessibleDescription()
                            .equals("Aether spinner · " + variant.name().toLowerCase(Locale.ROOT)),
                    "spinner variant " + variant + " exposes accessible description");
            Dimension pref = sp.getPreferredSize();
            BufferedImage img = render(sp, pref.width, pref.height);
            check(nonEmpty(img) && !containsOpaqueColor(img, theme.color(ColorRole.BORDER)),
                    "spinner " + variant + " renders without solid borders");
            check(countNear(img, theme.color(ColorRole.PRIMARY), 40, 60) > 5,
                    "spinner " + variant + " paints primary ink");
            variantImgs.add(img);
        }
        int pairDiffs = 0;
        for (int i = 0; i < variantImgs.size(); i++) {
            for (int j = i + 1; j < variantImgs.size(); j++) {
                if (diffPixels(variantImgs.get(i), variantImgs.get(j)) > 40) {
                    pairDiffs++;
                }
            }
        }
        check(pairDiffs == 6, "all four spinner variants paint distinct geometry");

        AetherSpinner stateSpinner = new AetherSpinner(theme, AetherSpinner.Variant.ORBIT);
        stateSpinner.setSpinning(false);
        stateSpinner.setProgress(0.25);
        check(close(stateSpinner.progress(), 0.25) && close(stateSpinner.angle(), 90.0)
                        && !stateSpinner.isAnimating(),
                "spinner setProgress maps to the rotation angle");
        stateSpinner.setAngle(-90.0);
        check(close(stateSpinner.angle(), 270.0) && close(stateSpinner.progress(), 0.75),
                "spinner setAngle normalizes negative degrees");
        stateSpinner.setProgress(2.0);
        check(close(stateSpinner.progress(), 1.0) && close(stateSpinner.angle(), 0.0),
                "spinner setProgress clamps to 1");
        stateSpinner.setProgress(-1.0);
        check(close(stateSpinner.progress(), 0.0) && close(stateSpinner.angle(), 0.0),
                "spinner setProgress clamps to 0");

        for (AetherSpinner.Variant variant : variants) {
            AetherSpinner sp = new AetherSpinner(reducedMotion, variant);
            Dimension pref = sp.getPreferredSize();
            sp.setAngle(0.0);
            BufferedImage first = render(sp, pref.width, pref.height);
            sp.setAngle(180.0);
            BufferedImage second = render(sp, pref.width, pref.height);
            check(diffPixels(first, second) > 20,
                    "spinner " + variant + " angle state changes the rendered geometry");
        }

        for (AetherSpinner.Variant variant : variants) {
            AetherSpinner reduced = new AetherSpinner(reducedMotion, variant);
            reduced.setSpinning(true);
            check(!reduced.isAnimating() && reduced.angle() == 0.0
                            && reduced.progress() == 0.0,
                    "reduced motion spinner " + variant + " keeps a static angle");
            Dimension pref = reduced.getPreferredSize();
            BufferedImage reducedImg = render(reduced, pref.width, pref.height);
            check(nonEmpty(reducedImg)
                            && countNear(reducedImg, theme.color(ColorRole.PRIMARY), 40, 60) > 5,
                    "reduced motion spinner " + variant + " retains its static graphic");
            AetherSpinner staticSpinner = new AetherSpinner(theme, variant);
            staticSpinner.setSpinning(false);
            staticSpinner.setAngle(0.0);
            check(diffPixels(reducedImg, render(staticSpinner, pref.width, pref.height)) == 0,
                    "reduced motion spinner " + variant + " matches the static graphic");
        }

        AetherTheme glassTheme = theme.withBackdropBlurAvailable(true);
        AetherSpinner glass = new AetherSpinner(glassTheme, AetherSpinner.Variant.ORBIT);
        glass.setSpinning(false);
        glass.setSurfaceModeOverride(SurfaceMode.MICA);
        glass.setTransparencyOverride(TransparencyLevel.FROSTED);
        Dimension glassPref = glass.getPreferredSize();
        BufferedImage glassImg = render(glass, glassPref.width, glassPref.height);
        check(glass.resolveSurfaceStyle().surfaceMode() == SurfaceMode.MICA
                        && glass.effectiveTransparency() == TransparencyLevel.FROSTED
                        && glass.resolveSurfaceStyle().translucent()
                        && maxAlpha(glassImg) < 255
                        && alpha(glassImg.getRGB(glassPref.width / 2, glassPref.height / 2)) > 0,
                "spinner local surface/transparency overrides soften ink alpha");
        AetherSpinner opaque = new AetherSpinner(glassTheme.withReducedTransparency(true),
                AetherSpinner.Variant.ORBIT);
        opaque.setSpinning(false);
        SurfaceStyle opaqueStyle = opaque.resolveSurfaceStyle();
        BufferedImage opaqueImg = render(opaque, glassPref.width, glassPref.height);
        check(!opaqueStyle.translucent() && opaqueStyle.blurRadius() == 0
                        && opaqueStyle.fillOpacity() == 1.0
                        && maxAlpha(opaqueImg) == 255,
                "reduced transparency keeps spinner ink opaque");

        AetherSpinner offContainer = new AetherSpinner(theme, AetherSpinner.Variant.ORBIT);
        offContainer.setSpinning(false);
        AetherSpinner onContainer = new AetherSpinner(
                theme.withContainerMode(ContainerMode.ON), AetherSpinner.Variant.ORBIT);
        onContainer.setSpinning(false);
        Dimension containerPref = offContainer.getPreferredSize();
        check(diffPixels(render(offContainer, containerPref.width, containerPref.height),
                        render(onContainer, containerPref.width, containerPref.height)) == 0,
                "spinner ignores container mode like a control");

        AetherSpinner switching = new AetherSpinner(theme, AetherSpinner.Variant.ORBIT);
        switching.setSpinning(false);
        switching.setVariant(AetherSpinner.Variant.PRISM);
        check(switching.variant() == AetherSpinner.Variant.PRISM
                        && switching.getAccessibleContext().getAccessibleDescription()
                        .equals("Aether spinner · prism"),
                "spinner variant setter updates state and accessible description");

        AetherTheme dark = theme.withThemeMode(ThemeMode.DARK);
        AetherSpinner themeSpinner = new AetherSpinner(theme, AetherSpinner.Variant.ECHO);
        themeSpinner.setSpinning(false);
        Dimension themePref = themeSpinner.getPreferredSize();
        BufferedImage beforeTheme = render(themeSpinner, themePref.width, themePref.height);
        themeSpinner.setTheme(dark);
        check(themeSpinner.theme() == dark
                        && diffPixels(beforeTheme,
                        render(themeSpinner, themePref.width, themePref.height)) > 20,
                "spinner theme change re-renders ink");
        themeSpinner.setTheme(theme.withReducedMotion(true));
        check(themeSpinner.angle() == 0.0 && !themeSpinner.isAnimating(),
                "switching spinner to reduced motion resets to static");
    }

    private static void dispatchClick(Component component, int x, int y) {
        component.dispatchEvent(new MouseEvent(component, MouseEvent.MOUSE_PRESSED,
                System.currentTimeMillis(), MouseEvent.BUTTON1_DOWN_MASK, x, y, 1,
                false, MouseEvent.BUTTON1));
        component.dispatchEvent(new MouseEvent(component, MouseEvent.MOUSE_RELEASED,
                System.currentTimeMillis(), 0, x, y, 1, false, MouseEvent.BUTTON1));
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

    private static int countDiffNear(BufferedImage focused, BufferedImage base, Color target,
                                     int tolerance, int minAlpha) {
        return countDiffNearRect(focused, base, target, tolerance, minAlpha,
                0, 0, Math.min(focused.getWidth(), base.getWidth()),
                Math.min(focused.getHeight(), base.getHeight()));
    }

    private static int countDiffNearRect(BufferedImage focused, BufferedImage base, Color target,
                                         int tolerance, int minAlpha,
                                         int x0, int y0, int x1, int y1) {
        int maxX = Math.min(Math.min(focused.getWidth(), base.getWidth()), x1);
        int maxY = Math.min(Math.min(focused.getHeight(), base.getHeight()), y1);
        int count = 0;
        for (int y = Math.max(0, y0); y < maxY; y++) {
            for (int x = Math.max(0, x0); x < maxX; x++) {
                int argb = focused.getRGB(x, y);
                if (argb != base.getRGB(x, y) && alpha(argb) >= minAlpha
                        && nearRgb(argb, target, tolerance)) {
                    count++;
                }
            }
        }
        return count;
    }

    private static int countDiffComposite(BufferedImage focused, BufferedImage base, Color highlight,
                                          int tolerance, int minAlpha) {
        int maxX = Math.min(focused.getWidth(), base.getWidth());
        int maxY = Math.min(focused.getHeight(), base.getHeight());
        int count = 0;
        for (int y = 0; y < maxY; y++) {
            for (int x = 0; x < maxX; x++) {
                int argb = focused.getRGB(x, y);
                int baseArgb = base.getRGB(x, y);
                if (argb == baseArgb || alpha(argb) < minAlpha) {
                    continue;
                }
                Color under = new Color(baseArgb, true);
                Color expected = AetherColors.compositeOver(highlight, under);
                if (nearRgb(argb, expected, tolerance)) {
                    count++;
                }
            }
        }
        return count;
    }

    private static int countDiffPixelsInRect(BufferedImage focused, BufferedImage base,
                                             int x0, int y0, int x1, int y1) {
        int maxX = Math.min(Math.min(focused.getWidth(), base.getWidth()), x1);
        int maxY = Math.min(Math.min(focused.getHeight(), base.getHeight()), y1);
        int count = 0;
        for (int y = Math.max(0, y0); y < maxY; y++) {
            for (int x = Math.max(0, x0); x < maxX; x++) {
                if (focused.getRGB(x, y) != base.getRGB(x, y)) {
                    count++;
                }
            }
        }
        return count;
    }

    private static int maxDiffMagnitudeInRect(BufferedImage focused, BufferedImage base,
                                              int x0, int y0, int x1, int y1) {
        int maxX = Math.min(Math.min(focused.getWidth(), base.getWidth()), x1);
        int maxY = Math.min(Math.min(focused.getHeight(), base.getHeight()), y1);
        int max = 0;
        for (int y = Math.max(0, y0); y < maxY; y++) {
            for (int x = Math.max(0, x0); x < maxX; x++) {
                int a = focused.getRGB(x, y);
                int b = base.getRGB(x, y);
                int mag = Math.abs(alpha(a) - alpha(b));
                mag = Math.max(mag, Math.abs(((a >> 16) & 0xFF) - ((b >> 16) & 0xFF)));
                mag = Math.max(mag, Math.abs(((a >> 8) & 0xFF) - ((b >> 8) & 0xFF)));
                mag = Math.max(mag, Math.abs((a & 0xFF) - (b & 0xFF)));
                max = Math.max(max, mag);
            }
        }
        return max;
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
