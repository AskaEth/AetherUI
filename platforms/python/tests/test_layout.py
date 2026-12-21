# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

import os
import sys
import unittest

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

from aether_ui import (
    CARD_CHROME,
    RADIUS_LG,
    RADIUS_SUBTLE_PANEL,
    SPACING,
    AetherBottombar,
    AetherDrawer,
    AetherSidebar,
    AetherTopbar,
    ButtonVariant,
    Canvas,
    ColorRole,
    ContainerMode,
    Density,
    DrawerAction,
    DrawerSide,
    LayoutChild,
    NewBottombar,
    NewDrawer,
    NewSidebar,
    NewTopbar,
    PaletteName,
    RadiusMode,
    RadiusShape,
    Rect,
    SurfaceMode,
    ThemeMode,
    TransparencyLevel,
    TypographyRole,
    default_theme,
    drawer_side_from_key,
    measure_text,
    palette_color,
    tint_pair,
)
from aether_ui import drawer as D
from aether_ui import layout as L


def new_canvas(w, h):
    return Canvas(w, h)


def diff_pixels(a, b):
    if a.width != b.width or a.height != b.height:
        return -1
    diff = 0
    da, db = a.data, b.data
    for i in range(0, len(da), 4):
        if (
            abs(da[i] - db[i]) > 2
            or abs(da[i + 1] - db[i + 1]) > 2
            or abs(da[i + 2] - db[i + 2]) > 2
            or abs(da[i + 3] - db[i + 3]) > 2
        ):
            diff += 1
    return diff


def max_alpha(canvas):
    return max(canvas.data[3::4]) if canvas.data else 0


def alpha_of(canvas, x, y):
    return canvas.get(x, y).a


def near(a, b, tol):
    return (
        abs(a.r - b.r) <= tol
        and abs(a.g - b.g) <= tol
        and abs(a.b - b.b) <= tol
    )


def count_near(canvas, want, tol, min_alpha=64, clip=None):
    count = 0
    x0 = y0 = 0
    x1, y1 = canvas.width, canvas.height
    if clip is not None:
        x0 = max(0, clip.x)
        y0 = max(0, clip.y)
        x1 = min(canvas.width, clip.x + clip.w)
        y1 = min(canvas.height, clip.y + clip.h)
    for y in range(y0, y1):
        for x in range(x0, x1):
            pixel = canvas.get(x, y)
            if pixel.a >= min_alpha and near(pixel, want, tol):
                count += 1
    return count


def count_near_opaque(canvas, want, tol):
    return count_near(canvas, want, tol, min_alpha=250)


def shell_label_width(label):
    w, _ = measure_text(label, TypographyRole.CONTROL.size)
    if TypographyRole.CONTROL.weight >= 600 and w > 0:
        w += 1
    return max(L.SHELL_CHILD_MIN_WIDTH, w + L.SHELL_CHILD_PADDING * 2)


class LayoutShellTest(unittest.TestCase):
    def test_defaults_and_metrics_tokens(self):
        theme = default_theme()
        top = NewTopbar(theme)
        bottom = NewBottombar(theme)
        side = NewSidebar(theme)
        self.assertIsInstance(top, AetherTopbar)
        self.assertIsInstance(bottom, AetherBottombar)
        self.assertIsInstance(side, AetherSidebar)
        for shell in (top, bottom):
            self.assertEqual(shell.effective_container_mode(), ContainerMode.OFF)
            self.assertEqual(shell.gap, L.SHELL_DEFAULT_GAP)
            self.assertEqual(shell.padding_block, L.SHELL_BAR_PADDING_BLOCK)
            self.assertEqual(shell.padding_inline, L.SHELL_BAR_PADDING_INLINE)
            self.assertEqual(shell.min_height, L.SHELL_BAR_MIN_HEIGHT)
            self.assertEqual(shell.tint, ColorRole.MIST)
            self.assertEqual(shell.pair, tint_pair(ColorRole.MIST))
        self.assertEqual(side.gap, SPACING[2])
        self.assertEqual(side.padding_block, SPACING[3])
        self.assertEqual(side.padding_inline, SPACING[3])
        self.assertEqual(side.sidebar_width, L.SHELL_SIDEBAR_DEFAULT_WIDTH)
        self.assertEqual(side.min_height, 0)
        self.assertEqual(L.SHELL_DEFAULT_GAP, SPACING[2])
        self.assertEqual(L.SHELL_BAR_MIN_HEIGHT, SPACING[6] + SPACING[1])
        self.assertEqual(L.SHELL_SIDEBAR_DEFAULT_WIDTH, SPACING[6] * 5 + SPACING[4])
        self.assertEqual(L.SHELL_CHILD_MIN_WIDTH, SPACING[6])
        self.assertEqual(L.SHELL_CHILD_PADDING, SPACING[2])
        self.assertEqual(side.effective_radius(RadiusShape.PANEL), 24)
        child = LayoutChild()
        self.assertEqual((child.label, child.width, child.height), ("", 0, 0))
        self.assertEqual((child.rect.x, child.rect.y, child.rect.w, child.rect.h), (0, 0, 0, 0))

    def test_topbar_child_layout_and_wrapping(self):
        theme = default_theme()
        top = AetherTopbar(theme)
        self.assertEqual(top.child_count(), 0)
        i0 = top.add_child("AETHER", 0, 0)
        i1 = top.add_child("DOCS", 0, 0)
        i2 = top.add_child("SETTINGS", 0, 0)
        self.assertEqual((i0, i1, i2, top.child_count()), (0, 1, 2, 3))
        label_w = [
            shell_label_width("AETHER"),
            shell_label_width("DOCS"),
            shell_label_width("SETTINGS"),
        ]
        content_w = label_w[0] + label_w[1] + label_w[2] + top.gap * 2
        pw, ph = top.preferred_size()
        want_surface_h = max(
            top.min_height, theme.density.control_height + top.padding_block * 2
        )
        self.assertEqual(pw, content_w + top.padding_inline * 2 + CARD_CHROME * 2)
        self.assertEqual(ph, want_surface_h + CARD_CHROME * 2)
        top.rect = Rect(0, 0, pw, ph)
        bounds = top.child_bounds()
        surface = Rect(0, 0, pw, ph).inset(CARD_CHROME)
        start_x = surface.x + top.padding_inline
        row_y = surface.y + top.padding_block
        self.assertEqual(
            (bounds[0].x, bounds[0].y, bounds[0].w, bounds[0].h),
            (start_x, row_y, label_w[0], theme.density.control_height),
        )
        self.assertEqual(bounds[1].x, bounds[0].x + bounds[0].w + top.gap)
        self.assertEqual(bounds[2].x, bounds[1].x + bounds[1].w + top.gap)
        self.assertEqual(top.children[0].rect, bounds[0])
        self.assertEqual(top.child_bounds_at(1), bounds[1])
        self.assertEqual(top.child_bounds_at(9), Rect(0, 0, 0, 0))
        self.assertEqual(top.child_bounds_at(-1), Rect(0, 0, 0, 0))

        # Narrow width wraps rows; each row centers horizontally and vertically.
        top.rect = Rect(0, 0, 300, 148)
        wrapped = top.child_bounds()
        shape = Rect(0, 0, 300, 148).inset(CARD_CHROME)
        avail_w = shape.w - top.padding_inline * 2
        row1_w = label_w[0] + label_w[1] + top.gap
        row2_w = label_w[2]
        self.assertNotEqual(wrapped[0].y, wrapped[2].y)
        self.assertEqual(
            wrapped[0].x, shape.x + top.padding_inline + (avail_w - row1_w) // 2
        )
        self.assertEqual(
            wrapped[2].x, shape.x + top.padding_inline + (avail_w - row2_w) // 2
        )

        # Bottombar shares horizontal centered behavior with custom child sizes.
        bottom = AetherBottombar(theme)
        bottom.add_child("READY", 0, 0)
        bottom.add_child("V0.1.0", 72, 28)
        bw, bh = bottom.preferred_size()
        bottom.rect = Rect(0, 0, bw, bh)
        bb = bottom.child_bounds()
        self.assertEqual((bb[1].w, bb[1].h), (72, 28))
        self.assertGreaterEqual(bb[0].x, CARD_CHROME)
        self.assertGreater(bb[1].x, bb[0].x)
        self.assertGreater(bb[1].y + bh, 0)

    def test_sidebar_stack_custom_metrics_and_clamping(self):
        theme = default_theme()
        side = AetherSidebar(theme)
        side.add_child("OVERVIEW", 0, 0)
        side.add_child("PROJECTS", 0, 0)
        sw, sh = side.preferred_size()
        content_h = theme.density.control_height * 2 + side.gap
        self.assertEqual(sw, side.sidebar_width + CARD_CHROME * 2)
        self.assertEqual(sh, content_h + side.padding_block * 2 + CARD_CHROME * 2)
        side.rect = Rect(0, 0, sw, sh)
        sb = side.child_bounds()
        shape = Rect(0, 0, sw, sh).inset(CARD_CHROME)
        content_w = shape.w - side.padding_inline * 2
        self.assertEqual(sb[0].x, shape.x + side.padding_inline)
        self.assertEqual(sb[0].w, content_w)
        self.assertEqual(sb[1].y, sb[0].y + sb[0].h + side.gap)
        self.assertEqual(sb[1].w, content_w)

        side.set_gap(4)
        side.set_padding(8, 10)
        side.set_min_height(160)
        side.set_sidebar_width(320)
        sw2, sh2 = side.preferred_size()
        self.assertEqual(sw2, 320 + CARD_CHROME * 2)
        self.assertEqual(sh2, 160 + CARD_CHROME * 2)

        top = AetherTopbar(theme)
        top.set_tint(ColorRole.IRIS)
        self.assertEqual(top.tint, ColorRole.IRIS)
        self.assertEqual(top.pair, tint_pair(ColorRole.IRIS))
        top.set_tint_pair(ColorRole.IRIS, ColorRole.MINT)
        self.assertEqual((top.tint, top.pair), (ColorRole.IRIS, ColorRole.MINT))
        top.set_gap(-5)
        top.set_padding(-1, -2)
        top.set_min_height(-4)
        top.set_sidebar_width(-3)
        self.assertEqual(
            (top.gap, top.padding_block, top.padding_inline, top.min_height, top.sidebar_width),
            (0, 0, 0, 0, 0),
        )

    def test_render_container_mode_overrides_tint_and_radius(self):
        theme = default_theme()
        on_theme = theme.with_container_mode(ContainerMode.ON)
        pixel_top = AetherTopbar(on_theme)
        pixel_top.add_child("", 40, 20)
        pixel_top.rect = Rect(0, 0, 320, 140)
        img = new_canvas(320, 140)
        pixel_top.draw(img)
        shape = Rect(0, 0, 320, 140).inset(CARD_CHROME)
        center = img.get(shape.x + shape.w // 2, shape.y + shape.h // 2)
        self.assertEqual(center.a, 255)
        self.assertTrue(near(center, theme.color(ColorRole.SURFACE), 35))
        shadow_br = alpha_of(img, shape.x + shape.w - 4, shape.y + shape.h + 5)
        shadow_tl = alpha_of(img, shape.x - 6, shape.y - 6)
        self.assertGreater(shadow_br, 0)
        self.assertGreater(shadow_br, shadow_tl)
        border = theme.color(ColorRole.BORDER)
        border_pixels = 0
        for x in range(shape.x, shape.x + shape.w):
            if near(img.get(x, shape.y), border, 3):
                border_pixels += 1
        self.assertEqual(border_pixels, 0)

        # Container OFF removes the shell surface but keeps child layout and label text.
        off_top = AetherTopbar(theme)
        off_top.add_child("AETHER", 0, 0)
        off_top.rect = Rect(0, 0, 320, 140)
        off_img = new_canvas(320, 140)
        off_top.draw(off_img)
        self.assertEqual(alpha_of(off_img, shape.x + shape.w // 2, shape.y + 4), 0)
        self.assertGreater(count_near(off_img, theme.color(ColorRole.TEXT), 40, 64), 5)
        empty_off = AetherTopbar(theme)
        empty_off.add_child("", 40, 20)
        empty_off.rect = Rect(0, 0, 320, 140)
        empty_img = new_canvas(320, 140)
        empty_off.draw(empty_img)
        self.assertGreater(diff_pixels(off_img, empty_img), 20)

        # Local container override and clearing keep layout identical.
        before = off_top.child_bounds()
        off_top.set_container_mode_override(ContainerMode.ON)
        on_local = new_canvas(320, 140)
        off_top.draw(on_local)
        self.assertNotEqual(alpha_of(on_local, shape.x + shape.w // 2, shape.y + 4), 0)
        self.assertEqual(off_top.child_bounds(), before)
        off_top.set_container_mode_override(None)
        self.assertEqual(off_top.child_bounds(), before)
        self.assertEqual(off_top.effective_container_mode(), ContainerMode.OFF)

        # Radius override squares corners; tint changes the wash.
        pixel_top.set_radius_mode_override(RadiusMode.NONE)
        square = new_canvas(320, 140)
        pixel_top.draw(square)
        self.assertGreater(
            alpha_of(square, shape.x + 2, shape.y + 2),
            alpha_of(img, shape.x + 2, shape.y + 2),
        )
        pixel_top.set_radius_mode_override(None)
        tint_a = AetherTopbar(on_theme)
        tint_a.add_child("", 40, 20)
        tint_a.rect = Rect(0, 0, 320, 140)
        tint_b = AetherTopbar(on_theme)
        tint_b.add_child("", 40, 20)
        tint_b.rect = tint_a.rect
        tint_b.set_tint(ColorRole.IRIS)
        ia, ib = new_canvas(320, 140), new_canvas(320, 140)
        tint_a.draw(ia)
        tint_b.draw(ib)
        self.assertGreater(diff_pixels(ia, ib), 50)

        # Local surface/transparency overrides and reduced fallback.
        translucent = (
            default_theme()
            .with_backdrop_blur_available(True)
            .with_surface_mode(SurfaceMode.ULTRA)
            .with_container_mode(ContainerMode.ON)
        )
        glassy = AetherTopbar(translucent)
        glassy.add_child("", 40, 20)
        glassy.rect = Rect(0, 0, 320, 140)
        glass_img = new_canvas(320, 140)
        glassy.draw(glass_img)
        glass_sample = glass_img.get(shape.x + shape.w - 12, shape.y + shape.h - 20)
        glassy.set_surface_mode_override(SurfaceMode.SOLID)
        solid_img = new_canvas(320, 140)
        glassy.draw(solid_img)
        solid_sample = solid_img.get(shape.x + shape.w - 12, shape.y + shape.h - 20)
        self.assertLess(glass_sample.a, 255)
        self.assertEqual(solid_sample.a, 255)
        glassy.set_surface_mode_override(None)
        glassy.set_transparency_override(TransparencyLevel.REDUCED)
        reduced_img = new_canvas(320, 140)
        glassy.draw(reduced_img)
        self.assertEqual(alpha_of(reduced_img, shape.x + shape.w // 2, shape.y + shape.h // 2), 255)

        # Offset shell paints only inside its Rect.
        offset = AetherTopbar(on_theme)
        offset.add_child("", 40, 20)
        offset.rect = Rect(32, 24, 200, 100)
        canvas = new_canvas(300, 180)
        offset.draw(canvas)
        self.assertEqual(alpha_of(canvas, 2, 2), 0)
        self.assertNotEqual(alpha_of(canvas, 32 + CARD_CHROME + 20, 24 + CARD_CHROME + 20), 0)

    def test_bottombar_and_sidebar_pixels(self):
        on_theme = default_theme().with_container_mode(ContainerMode.ON)
        for shell in (AetherBottombar(on_theme), AetherSidebar(on_theme)):
            shell.add_child("ITEM", 0, 0)
            w, h = shell.preferred_size()
            shell.rect = Rect(0, 0, w, h)
            shape = Rect(0, 0, w, h).inset(CARD_CHROME)
            img = new_canvas(w, h)
            shell.draw(img)
            self.assertGreater(count_near_opaque(img, on_theme.color(ColorRole.SURFACE), 35), 50)
            shadow_br = alpha_of(img, shape.x + shape.w - 4, shape.y + shape.h + 5)
            shadow_tl = alpha_of(img, shape.x - 6, shape.y - 6)
            self.assertGreater(shadow_br, shadow_tl)
            shell.set_container_mode_override(ContainerMode.OFF)
            off_img = new_canvas(w, h)
            shell.draw(off_img)
            self.assertEqual(alpha_of(off_img, shape.x + 2, shape.y + shape.h // 2), 0)
            self.assertGreater(count_near(off_img, on_theme.color(ColorRole.TEXT), 40, 64), 5)


class DrawerTest(unittest.TestCase):
    def test_defaults_side_accessibility_and_tokens(self):
        theme = default_theme()
        blank = NewDrawer(theme, "", "")
        self.assertIsInstance(blank, AetherDrawer)
        self.assertEqual(blank.side, DrawerSide.RIGHT)
        self.assertTrue(blank.open)
        self.assertEqual(blank.open_progress, 1.0)
        self.assertFalse(blank.disabled)
        self.assertFalse(blank.show_focus_ring)
        self.assertEqual(blank.effective_container_mode(), ContainerMode.OFF)
        self.assertEqual(blank.accessible_name(), "Drawer")
        self.assertEqual(blank.accessible_description(), "Aether drawer")
        self.assertEqual(blank.close_accessible_name(), "Close drawer")
        self.assertEqual(blank.close_accessible_description(), "Aether drawer close button")
        self.assertEqual(DrawerSide.RIGHT.key, "right")
        self.assertEqual(DrawerSide.LEFT.key, "left")
        self.assertEqual(drawer_side_from_key("left"), DrawerSide.LEFT)
        self.assertEqual(drawer_side_from_key(" LEFT "), DrawerSide.LEFT)
        self.assertEqual(drawer_side_from_key("right"), DrawerSide.RIGHT)
        self.assertEqual(drawer_side_from_key("bogus"), DrawerSide.RIGHT)

        themed = AetherDrawer(theme, "QUEUE", "BODY")
        self.assertEqual(themed.accessible_name(), "QUEUE")
        self.assertEqual(themed.close_accessible_name(), "Close QUEUE")

        self.assertEqual(D.DRAWER_WIDTH, 380)
        self.assertEqual(D.DRAWER_GAP, SPACING[3])
        self.assertEqual(D.DRAWER_HEADER_GAP, SPACING[2])
        self.assertEqual(D.DRAWER_HEADER_ROW_GAP, SPACING[1])
        self.assertEqual(D.DRAWER_FOOTER_GAP, SPACING[1])
        self.assertEqual(D.DRAWER_TITLE_FONT_SIZE, 18)
        self.assertEqual(D.DRAWER_TITLE_LINE_HEIGHT, 24)
        self.assertEqual(D.DRAWER_BODY_FONT_SIZE, TypographyRole.BODY.size)
        self.assertEqual(D.DRAWER_BODY_LINE_HEIGHT, TypographyRole.BODY.line_height)
        self.assertEqual(D.DRAWER_CLOSE_SIZE, SPACING[4])
        self.assertEqual(D.DRAWER_CLOSE_ICON_SIZE, 10.0)
        self.assertEqual(D.DRAWER_CLOSE_STROKE, 1.8)
        self.assertEqual(D.DRAWER_ACTION_PADDING_H, SPACING[3])
        self.assertEqual(D.DRAWER_MIN_ACTION_WIDTH, SPACING[6])
        self.assertAlmostEqual(D.DRAWER_DISABLED_OPACITY, 0.55)
        action = DrawerAction()
        self.assertEqual((action.label, action.variant), ("", ButtonVariant.PRIMARY))

    def test_layout_bounds_wrapping_and_preferred_size(self):
        theme = default_theme()
        d = AetherDrawer(theme, "QUEUE", "TRACK ONE\nTRACK TWO")
        self.assertEqual(d.add_footer_action("PRIMARY", ButtonVariant.PRIMARY), 0)
        d.add_footer_action("SECONDARY", ButtonVariant.SECONDARY)
        self.assertEqual(d.footer_action_count(), 2)
        w, h = d.preferred_size()
        self.assertEqual(w, D.DRAWER_WIDTH + CARD_CHROME * 2)
        inset = CARD_CHROME + theme.density.card_padding
        want_h = (
            inset * 2
            + D.DRAWER_CLOSE_SIZE
            + D.DRAWER_GAP
            + 2 * D.DRAWER_BODY_LINE_HEIGHT
            + D.DRAWER_GAP
            + theme.density.control_height
        )
        self.assertEqual(h, want_h)
        d.rect = Rect(0, 0, w, h)
        img = new_canvas(w, h)
        d.draw(img)
        self.assertGreater(max_alpha(img), 0)

        shape = Rect(0, 0, w, h).inset(CARD_CHROME)
        self.assertEqual(d.drawer_bounds(), shape)
        self.assertEqual(d.drawer_bounds().w, D.DRAWER_WIDTH)
        content_w = w - inset * 2
        self.assertEqual(
            d.close_bounds(),
            Rect(w - inset - D.DRAWER_CLOSE_SIZE, inset, D.DRAWER_CLOSE_SIZE, D.DRAWER_CLOSE_SIZE),
        )
        title_rect = d.title_bounds()
        self.assertEqual(title_rect.x, inset)
        self.assertEqual(title_rect.w, content_w - D.DRAWER_CLOSE_SIZE - D.DRAWER_HEADER_GAP)
        self.assertEqual(title_rect.h, D.DRAWER_TITLE_LINE_HEIGHT)
        self.assertEqual(d.header_bounds().x, inset)
        self.assertEqual(d.header_bounds().w, content_w)
        body_rect = d.body_bounds()
        self.assertEqual(body_rect.x, inset)
        self.assertEqual(body_rect.w, content_w)
        self.assertEqual(body_rect.h, 2 * D.DRAWER_BODY_LINE_HEIGHT)
        self.assertEqual(body_rect.y, inset + D.DRAWER_CLOSE_SIZE + D.DRAWER_GAP)
        footer_rect = d.footer_bounds()
        self.assertEqual(footer_rect.x, inset)
        self.assertEqual(footer_rect.w, content_w)
        self.assertEqual(footer_rect.h, theme.density.control_height)
        self.assertEqual(footer_rect.y, body_rect.y + body_rect.h + D.DRAWER_GAP)
        first_action = d.footer_action_bounds(0)
        last_action = d.footer_action_bounds(1)
        self.assertEqual(first_action.y, footer_rect.y)
        self.assertEqual(last_action.y, footer_rect.y)
        self.assertEqual(last_action.x, first_action.x + first_action.w + D.DRAWER_FOOTER_GAP)
        self.assertEqual(last_action.x + last_action.w, inset + content_w)
        self.assertEqual(d.footer_action_bounds(99).w, 0)

        # Content renders in text, muted close glyph and footer button colours.
        self.assertGreater(count_near_opaque(img, theme.color(ColorRole.TEXT), 30), 15)
        self.assertGreater(count_near_opaque(img, theme.color(ColorRole.MUTED), 20), 2)
        self.assertGreater(count_near_opaque(img, theme.color(ColorRole.PRIMARY), 45), 40)
        self.assertGreater(count_near_opaque(img, theme.color(ColorRole.ON_PRIMARY), 35), 2)

        no_body = AetherDrawer(theme, "QUEUE", "")
        no_body.add_footer_action("PRIMARY", ButtonVariant.PRIMARY)
        no_body.add_footer_action("SECONDARY", ButtonVariant.SECONDARY)
        _, no_body_h = no_body.preferred_size()
        self.assertLess(no_body_h, h)

        narrow = AetherDrawer(
            theme,
            "A VERY LONG DRAWER TITLE THAT MUST WRAP ACROSS LINES",
            "A LONG BODY LINE THAT WRAPS SEVERAL TIMES IN A NARROW DRAWER PANEL",
        )
        narrow.add_footer_action("PRIMARY", ButtonVariant.PRIMARY)
        narrow.add_footer_action("SECONDARY", ButtonVariant.SECONDARY)
        narrow.rect = Rect(0, 0, 260, 420)
        narrow_img = new_canvas(260, 420)
        narrow.draw(narrow_img)
        self.assertGreater(max_alpha(narrow_img), 0)
        self.assertGreater(narrow.title_bounds().h, D.DRAWER_TITLE_LINE_HEIGHT)
        self.assertGreater(narrow.body_bounds().h, D.DRAWER_BODY_LINE_HEIGHT)
        self.assertGreater(
            narrow.footer_action_bounds(1).y, narrow.footer_action_bounds(0).y
        )

    def test_close_states_open_transition_and_reduced_motion(self):
        theme = default_theme()
        d = AetherDrawer(theme, "QUEUE", "TRACK ONE\nTRACK TWO")
        d.add_footer_action("PRIMARY", ButtonVariant.PRIMARY)
        d.add_footer_action("SECONDARY", ButtonVariant.SECONDARY)
        w, h = d.preferred_size()
        d.rect = Rect(0, 0, w, h)
        base = new_canvas(w, h)
        d.draw(base)

        d.hovered = True
        hover = new_canvas(w, h)
        d.draw(hover)
        self.assertGreater(diff_pixels(base, hover), 5)
        d.pressed = True
        pressed = new_canvas(w, h)
        d.draw(pressed)
        self.assertGreater(diff_pixels(hover, pressed), 2)
        d.hovered = False
        d.pressed = False
        d.show_focus_ring = True
        focus = new_canvas(w, h)
        d.draw(focus)
        self.assertGreater(count_near(focus, theme.color(ColorRole.PRIMARY), 45, 64), 5)
        d.show_focus_ring = False

        d.set_open_progress(0.5)
        mid = new_canvas(w, h)
        d.draw(mid)
        self.assertGreater(diff_pixels(base, mid), 100)
        self.assertGreater(max_alpha(mid), 0)
        self.assertLess(max_alpha(mid), 255)
        d.set_open_progress(2)
        self.assertEqual(d.open_progress, 1.0)
        d.set_open_progress(-1)
        self.assertEqual(d.open_progress, 0.0)
        zero = new_canvas(w, h)
        d.draw(zero)
        self.assertEqual(max_alpha(zero), 0)
        d.show()
        self.assertTrue(d.open)
        self.assertEqual(d.open_progress, 1.0)
        d.hide()
        self.assertFalse(d.open)
        self.assertEqual(d.open_progress, 0.0)
        d.set_open(True)

        normal = AetherDrawer(theme, "QUEUE", "BODY")
        normal.set_open_progress(0.25)
        normal.start_open()
        self.assertTrue(normal.open)
        self.assertEqual(normal.open_progress, 0.25)
        normal.set_open_progress(1.0)
        normal.start_close()
        self.assertFalse(normal.open)
        self.assertEqual(normal.open_progress, 1.0)
        reduced = AetherDrawer(theme.with_reduced_motion(True), "QUEUE", "BODY")
        reduced.set_open_progress(0)
        reduced.start_open()
        self.assertTrue(reduced.open)
        self.assertEqual(reduced.open_progress, 1.0)
        reduced.set_open_progress(0.4)
        reduced.start_close()
        self.assertFalse(reduced.open)
        self.assertEqual(reduced.open_progress, 0.0)

        # Side selects slide direction at mid transition.
        on_theme = theme.with_container_mode(ContainerMode.ON)
        right = AetherDrawer(on_theme, "QUEUE", "BODY")
        right.add_footer_action("DONE", ButtonVariant.PRIMARY)
        rw, rh = right.preferred_size()
        right.rect = Rect(0, 0, rw, rh)
        right.set_open_progress(0.5)
        right_img = new_canvas(rw, rh)
        right.draw(right_img)
        self.assertGreater(alpha_of(right_img, rw - 4, rh // 2), 0)
        self.assertEqual(alpha_of(right_img, 4, rh // 2), 0)
        right.set_side(DrawerSide.LEFT)
        left_img = new_canvas(rw, rh)
        right.draw(left_img)
        self.assertGreater(alpha_of(left_img, 4, rh // 2), 0)
        self.assertEqual(alpha_of(left_img, rw - 4, rh // 2), 0)
        self.assertGreater(diff_pixels(right_img, left_img), 1000)
        right.set_side(DrawerSide.RIGHT)
        right.set_open_progress(1.0)

    def test_container_mode_radius_and_local_overrides(self):
        theme = default_theme()
        on_theme = theme.with_container_mode(ContainerMode.ON)
        base = AetherDrawer(theme, "QUEUE", "TRACK ONE\nTRACK TWO")
        base.add_footer_action("PRIMARY", ButtonVariant.PRIMARY)
        base.add_footer_action("SECONDARY", ButtonVariant.SECONDARY)
        w, h = base.preferred_size()
        base.rect = Rect(0, 0, w, h)
        shape = Rect(0, 0, w, h).inset(CARD_CHROME)
        bg_x = shape.x + shape.w // 2
        bg_y = shape.y + shape.h - 10

        off_img = new_canvas(w, h)
        base.draw(off_img)
        self.assertEqual(alpha_of(off_img, bg_x, bg_y), 0)
        self.assertEqual(alpha_of(off_img, shape.x + shape.w - 4, shape.y + shape.h + 5), 0)
        self.assertGreater(count_near_opaque(off_img, theme.color(ColorRole.ON_PRIMARY), 35), 2)
        self.assertGreater(count_near_opaque(off_img, theme.color(ColorRole.TEXT), 30), 15)

        on_drawer = AetherDrawer(on_theme, "QUEUE", "TRACK ONE\nTRACK TWO")
        on_drawer.add_footer_action("PRIMARY", ButtonVariant.PRIMARY)
        on_drawer.add_footer_action("SECONDARY", ButtonVariant.SECONDARY)
        on_drawer.rect = Rect(0, 0, w, h)
        self.assertEqual(on_drawer.drawer_bounds(), base.drawer_bounds())
        self.assertEqual(on_drawer.footer_action_bounds(1), base.footer_action_bounds(1))
        on_img = new_canvas(w, h)
        on_drawer.draw(on_img)
        self.assertEqual(alpha_of(on_img, bg_x, bg_y), 255)
        shadow_br = alpha_of(on_img, shape.x + shape.w - 4, shape.y + shape.h + 5)
        shadow_tl = alpha_of(on_img, shape.x - 6, shape.y - 6)
        self.assertGreater(shadow_br, 0)
        self.assertGreater(shadow_br, shadow_tl)

        local_on = AetherDrawer(theme, "QUEUE", "BODY")
        local_on.rect = Rect(0, 0, w, h)
        local_on.set_container_mode_override(ContainerMode.ON)
        local_on_img = new_canvas(w, h)
        local_on.draw(local_on_img)
        self.assertEqual(alpha_of(local_on_img, bg_x, bg_y), 255)
        local_off = AetherDrawer(on_theme, "QUEUE", "BODY")
        local_off.rect = Rect(0, 0, w, h)
        local_off.set_container_mode_override(ContainerMode.OFF)
        local_off_img = new_canvas(w, h)
        local_off.draw(local_off_img)
        self.assertEqual(alpha_of(local_off_img, bg_x, bg_y), 0)
        local_off.set_container_mode_override(None)
        restored = new_canvas(w, h)
        local_off.draw(restored)
        self.assertEqual(alpha_of(restored, bg_x, bg_y), 255)

        # Radius buckets: default > subtle > none in corner coverage.
        def drawer_with_radius(mode):
            dd = AetherDrawer(on_theme, "QUEUE", "BODY")
            dd.rect = Rect(0, 0, w, h)
            dd.set_radius_mode_override(mode)
            img = new_canvas(w, h)
            dd.draw(img)
            return img

        default_radius = drawer_with_radius(RadiusMode.DEFAULT)
        subtle = drawer_with_radius(RadiusMode.SUBTLE)
        none = drawer_with_radius(RadiusMode.NONE)
        self.assertGreater(
            alpha_of(none, shape.x + 1, shape.y + 1),
            alpha_of(subtle, shape.x + 1, shape.y + 1),
        )
        self.assertGreater(
            alpha_of(subtle, shape.x + 6, shape.y + 6),
            alpha_of(default_radius, shape.x + 6, shape.y + 6),
        )
        self.assertEqual(on_drawer.effective_radius(RadiusShape.PANEL), 24)
        probe = AetherDrawer(on_theme, "", "")
        probe.set_radius_mode_override(RadiusMode.SUBTLE)
        self.assertEqual(probe.effective_radius(RadiusShape.PANEL), RADIUS_SUBTLE_PANEL)
        probe.set_radius_mode_override(RadiusMode.NONE)
        self.assertEqual(probe.effective_radius(RadiusShape.PANEL), SPACING[0] - SPACING[0])
        probe.set_radius_mode_override(None)
        self.assertEqual(probe.effective_radius(RadiusShape.PANEL), 24)
        self.assertEqual(RADIUS_LG, 16)

        # Local surface / transparency overrides and reduced fallback.
        blur_theme = theme.with_backdrop_blur_available(True).with_container_mode(ContainerMode.ON)
        glass = AetherDrawer(blur_theme, "QUEUE", "TRACK ONE\nTRACK TWO")
        glass.add_footer_action("PRIMARY", ButtonVariant.PRIMARY)
        glass.rect = Rect(0, 0, w, h)
        glass_img = new_canvas(w, h)
        glass.draw(glass_img)
        glass_alpha = alpha_of(glass_img, bg_x, bg_y)
        self.assertGreater(glass_alpha, 0)
        self.assertLess(glass_alpha, 255)
        glass.set_surface_mode_override(SurfaceMode.SOLID)
        solid_img = new_canvas(w, h)
        glass.draw(solid_img)
        self.assertEqual(alpha_of(solid_img, bg_x, bg_y), 255)
        glass.set_surface_mode_override(None)
        glass.set_transparency_override(TransparencyLevel.REDUCED)
        reduced_img = new_canvas(w, h)
        glass.draw(reduced_img)
        self.assertEqual(alpha_of(reduced_img, bg_x, bg_y), 255)
        glass.set_transparency_override(None)
        reduced_theme = AetherDrawer(blur_theme.with_reduced_transparency(True), "QUEUE", "BODY")
        reduced_theme.rect = Rect(0, 0, w, h)
        rt_img = new_canvas(w, h)
        reduced_theme.draw(rt_img)
        self.assertEqual(alpha_of(rt_img, bg_x, bg_y), 255)

    def test_disabled_dim_and_empty_rect_allocation(self):
        theme = default_theme()
        d = AetherDrawer(theme, "QUEUE", "TRACK ONE\nTRACK TWO")
        d.add_footer_action("PRIMARY", ButtonVariant.PRIMARY)
        d.add_footer_action("SECONDARY", ButtonVariant.SECONDARY)
        w, h = d.preferred_size()
        d.rect = Rect(0, 0, w, h)
        base_img = new_canvas(w, h)
        d.draw(base_img)
        d.disabled = True
        d.hovered = True
        disabled_hover = new_canvas(w, h)
        d.draw(disabled_hover)
        d.hovered = False
        disabled_img = new_canvas(w, h)
        d.draw(disabled_img)
        self.assertEqual(diff_pixels(disabled_img, disabled_hover), 0)
        self.assertGreater(diff_pixels(base_img, disabled_img), 20)
        disabled_max = max_alpha(disabled_img)
        self.assertGreater(disabled_max, 80)
        self.assertLess(disabled_max, 200)
        d.disabled = False

        empty = AetherDrawer(theme, "QUEUE", "BODY")
        empty.add_footer_action("DONE", ButtonVariant.PRIMARY)
        empty.draw(new_canvas(20, 20))
        ew, eh = empty.preferred_size()
        self.assertEqual((empty.rect.w, empty.rect.h), (ew, eh))
        empty.clear_footer_actions()
        self.assertEqual(empty.footer_action_count(), 0)

        # Density affects drawer inset and preferred height.
        for density in (Density.COMPACT, Density.COMFORTABLE, Density.SPACIOUS):
            dd = AetherDrawer(theme.with_density(density), "T", "B")
            _, dh = dd.preferred_size()
            inset = CARD_CHROME + density.card_padding
            want = (
                inset * 2
                + D.DRAWER_CLOSE_SIZE
                + D.DRAWER_GAP
                + D.DRAWER_BODY_LINE_HEIGHT
            )
            self.assertEqual(dh, want)
        dark = AetherDrawer(theme.with_theme_mode(ThemeMode.DARK), "QUEUE", "BODY")
        dark.add_footer_action("OK", ButtonVariant.PRIMARY)
        dark.rect = Rect(0, 0, 320, 200)
        dark_img = new_canvas(320, 200)
        dark.draw(dark_img)
        self.assertGreater(max_alpha(dark_img), 0)
        self.assertEqual(
            dark.color(ColorRole.ON_PRIMARY),
            palette_color(PaletteName.DEFAULT, ThemeMode.DARK, ColorRole.ON_PRIMARY),
        )


if __name__ == "__main__":
    unittest.main()
