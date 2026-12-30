# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

import os
import sys
import unittest

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

from aether_ui import (
    CARD_CHROME,
    SPACING,
    AetherContentPanel,
    ButtonVariant,
    Canvas,
    ColorRole,
    ContainerMode,
    ContentAlign,
    ContentPanelAction,
    NewContentPanel,
    RadiusMode,
    Rect,
    SurfaceMode,
    TransparencyLevel,
    TypographyRole,
    content_align_from_key,
    default_theme,
    measure_text,
)
from aether_ui import contentpanel as CP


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


def alpha_of(canvas, x, y):
    return canvas.get(x, y).a


def max_alpha(canvas):
    return max(canvas.data[3::4]) if canvas.data else 0


def near(a, b, tol):
    return (
        abs(a.r - b.r) <= tol
        and abs(a.g - b.g) <= tol
        and abs(a.b - b.b) <= tol
    )


def count_near(canvas, want, tol, min_alpha=64):
    count = 0
    for y in range(canvas.height):
        for x in range(canvas.width):
            pixel = canvas.get(x, y)
            if pixel.a >= min_alpha and near(pixel, want, tol):
                count += 1
    return count


def render_panel(panel, width=None, height=None):
    w, h = panel.preferred_size()
    if width is not None:
        w = width
    if height is not None:
        h = height
    panel.rect = Rect(0, 0, w, h)
    canvas = new_canvas(w, h)
    panel.draw(canvas)
    return canvas


class ContentPanelTokenDimensionTest(unittest.TestCase):
    def test_constants_trace_to_tokens(self):
        self.assertEqual(CP.CONTENT_PANEL_PREFERRED_WIDTH, SPACING[6] * 8)
        self.assertEqual(CP.CONTENT_PANEL_GAP, SPACING[1])
        self.assertEqual(CP.CONTENT_PANEL_ACTIONS_GAP, SPACING[1])
        self.assertEqual(CP.CONTENT_PANEL_ACTIONS_EXTRA_TOP, SPACING[0])
        self.assertEqual(CP.CONTENT_PANEL_ACTION_PADDING_H, SPACING[3])
        self.assertEqual(CP.CONTENT_PANEL_MIN_ACTION_WIDTH, SPACING[6])
        self.assertEqual(CP.CONTENT_PANEL_TITLE_FONT_SIZE, 17)
        self.assertEqual(CP.CONTENT_PANEL_TITLE_LINE_HEIGHT, 24)
        self.assertEqual(CP.CONTENT_PANEL_BODY_FONT_SIZE, 16)
        self.assertEqual(CP.CONTENT_PANEL_BODY_LINE_HEIGHT, 25)
        self.assertEqual(CP.CONTENT_PANEL_DISABLED_OPACITY, 0.55)

    def test_align_keys_and_fallback(self):
        self.assertEqual(ContentAlign.LEFT.key, "left")
        self.assertEqual(ContentAlign.CENTER.key, "center")
        self.assertEqual(ContentAlign.RIGHT.key, "right")
        self.assertEqual(content_align_from_key("center"), ContentAlign.CENTER)
        self.assertEqual(content_align_from_key(" RIGHT "), ContentAlign.RIGHT)
        self.assertEqual(content_align_from_key("left"), ContentAlign.LEFT)
        self.assertEqual(content_align_from_key("bogus"), ContentAlign.LEFT)
        self.assertEqual(content_align_from_key(""), ContentAlign.LEFT)
        self.assertEqual(ContentAlign.from_key("CENTER"), ContentAlign.CENTER)
        self.assertEqual(ContentAlign.from_key("???"), ContentAlign.LEFT)

        panel = NewContentPanel(default_theme(), "TITLE", "BODY")
        self.assertIsInstance(panel, AetherContentPanel)
        self.assertEqual(panel.align, ContentAlign.LEFT)
        self.assertEqual(panel.effective_align(), ContentAlign.LEFT)
        panel.set_align("right")
        self.assertEqual(panel.effective_align(), ContentAlign.RIGHT)
        panel.set_align(" bogus ")
        self.assertEqual(panel.effective_align(), ContentAlign.LEFT)
        panel.set_align(ContentAlign.CENTER)
        self.assertEqual(panel.effective_align(), ContentAlign.CENTER)
        panel.set_align(2)
        self.assertEqual(panel.effective_align(), ContentAlign.RIGHT)
        panel.set_align(99)
        self.assertEqual(panel.effective_align(), ContentAlign.LEFT)

    def test_accessibility_helpers(self):
        blank = AetherContentPanel(default_theme())
        self.assertEqual(blank.accessible_name(), "Content panel")
        self.assertEqual(blank.accessible_description(), "Aether content panel - left")
        blank.set_align(ContentAlign.RIGHT)
        self.assertEqual(blank.accessible_description(), "Aether content panel - right")
        titled = AetherContentPanel(default_theme(), "  RELEASE NOTES  ", "BODY")
        self.assertEqual(titled.accessible_name(), "RELEASE NOTES")
        centered = AetherContentPanel(default_theme(), "CENTERED", "")
        centered.set_align(ContentAlign.CENTER)
        self.assertEqual(centered.accessible_description(), "Aether content panel - center")


class ContentPanelLayoutTest(unittest.TestCase):
    def test_defaults_actions_and_bounds(self):
        theme = default_theme()
        inset = CARD_CHROME + theme.density.card_padding
        panel = AetherContentPanel(theme, "TITLE", "BODY TEXT")
        self.assertEqual(panel.align, ContentAlign.LEFT)
        self.assertFalse(panel.disabled)
        self.assertEqual(panel.action_count(), 0)
        self.assertEqual(panel.effective_container_mode(), ContainerMode.OFF)
        self.assertIsInstance(panel.actions, list)

        self.assertEqual(panel.add_action("PRIMARY", ButtonVariant.PRIMARY), 0)
        self.assertEqual(panel.add_action("SECOND", ButtonVariant.SECONDARY), 1)
        self.assertEqual(panel.action_count(), 2)
        self.assertIsInstance(panel.actions[0], ContentPanelAction)
        self.assertEqual(panel.actions[1].variant, ButtonVariant.SECONDARY)
        self.assertEqual(panel.add_action("DANGER", 2), 2)
        self.assertEqual(panel.actions[2].variant, ButtonVariant.DANGER)
        panel.clear_actions()
        self.assertEqual(panel.action_count(), 0)

        panel.add_action("PRIMARY", ButtonVariant.PRIMARY)
        panel.add_action("SECOND", ButtonVariant.SECONDARY)
        w, h = panel.preferred_size()
        self.assertEqual(w, CP.CONTENT_PANEL_PREFERRED_WIDTH + inset * 2)
        self.assertGreater(h, inset * 2 + CP.CONTENT_PANEL_TITLE_LINE_HEIGHT)
        panel.rect = Rect(0, 0, w, h)

        self.assertEqual(panel.effective_size(), (w, h))
        self.assertEqual(panel.container_bounds(), Rect(0, 0, w, h).inset(CARD_CHROME))
        content = panel.content_bounds()
        self.assertEqual(content.x, inset)
        self.assertEqual(content.y, inset)
        self.assertEqual(content.w, w - inset * 2)
        self.assertEqual(content.h, h - inset * 2)
        title = panel.title_bounds()
        self.assertEqual(title.x, content.x)
        self.assertEqual(title.y, content.y)
        self.assertEqual(title.w, content.w)
        self.assertEqual(title.h, CP.CONTENT_PANEL_TITLE_LINE_HEIGHT)
        body = panel.body_bounds()
        self.assertEqual(body.x, content.x)
        self.assertEqual(body.y, title.y + title.h + CP.CONTENT_PANEL_GAP)
        self.assertEqual(body.h, CP.CONTENT_PANEL_BODY_LINE_HEIGHT)
        left = panel.action_bounds(0)
        self.assertEqual(left.x, content.x)
        self.assertEqual(left.y, body.y + body.h + CP.CONTENT_PANEL_GAP + CP.CONTENT_PANEL_ACTIONS_EXTRA_TOP)
        self.assertEqual(left.h, theme.density.control_height)
        self.assertEqual(panel.action_bounds(99), Rect(0, 0, 0, 0))
        self.assertEqual(panel.action_bounds(-1), Rect(0, 0, 0, 0))

        blank = AetherContentPanel(theme)
        bw, bh = blank.preferred_size()
        self.assertEqual(bw, CP.CONTENT_PANEL_PREFERRED_WIDTH + inset * 2)
        self.assertEqual(bh, inset * 2)
        self.assertEqual(blank.content_bounds().h, 0)
        self.assertEqual(blank.title_bounds().w, 0)
        self.assertEqual(blank.body_bounds().w, 0)

    def test_action_width_metrics(self):
        theme = default_theme()
        panel = AetherContentPanel(theme)
        short = ContentPanelAction("A", ButtonVariant.PRIMARY)
        self.assertEqual(
            panel.action_width(short),
            max(CP.CONTENT_PANEL_MIN_ACTION_WIDTH, CP.CONTENT_PANEL_ACTION_PADDING_H * 2),
        )
        long = ContentPanelAction("LONG ACTION", ButtonVariant.PRIMARY)
        lw, _ = measure_text("LONG ACTION", TypographyRole.CONTROL.size)
        if TypographyRole.CONTROL.weight >= 600 and lw > 0:
            lw += 1
        self.assertEqual(
            panel.action_width(long), lw + CP.CONTENT_PANEL_ACTION_PADDING_H * 2
        )
        self.assertEqual(panel.action_height(), theme.density.control_height)

    def test_alignment_and_action_row_wrapping(self):
        theme = default_theme()
        panel = AetherContentPanel(theme, "TITLE", "BODY TEXT")
        panel.add_action("PRIMARY", ButtonVariant.PRIMARY)
        panel.add_action("SECOND", ButtonVariant.SECONDARY)
        w, h = panel.preferred_size()
        panel.rect = Rect(0, 0, w, h)
        content = panel.content_bounds()
        left0 = panel.action_bounds(0)
        left1 = panel.action_bounds(1)
        self.assertEqual(left0.x, content.x)
        self.assertEqual(
            left1.x,
            left0.x + left0.w + CP.CONTENT_PANEL_ACTIONS_GAP,
        )

        panel.set_align(ContentAlign.CENTER)
        center0 = panel.action_bounds(0)
        center1 = panel.action_bounds(1)
        row_w = left0.w + CP.CONTENT_PANEL_ACTIONS_GAP + left1.w
        self.assertEqual(center0.x, content.x + (content.w - row_w) // 2)
        self.assertGreater(center0.x, left0.x)
        self.assertEqual(center1.x, center0.x + center0.w + CP.CONTENT_PANEL_ACTIONS_GAP)

        panel.set_align(ContentAlign.RIGHT)
        right0 = panel.action_bounds(0)
        right1 = panel.action_bounds(1)
        self.assertGreater(right0.x, center0.x)
        self.assertEqual(right1.x + right1.w, content.x + content.w)
        self.assertLessEqual(right0.x, right1.x)

        # Narrow width wraps action rows; every row follows the alignment.
        narrow = AetherContentPanel(theme, "TITLE", "BODY TEXT")
        narrow.add_action("PRIMARY", ButtonVariant.PRIMARY)
        narrow.add_action("SECOND", ButtonVariant.SECONDARY)
        narrow.add_action("THIRD", ButtonVariant.SECONDARY)
        narrow.rect = Rect(0, 0, 240, 400)
        ncontent = narrow.content_bounds()
        rows = [narrow.action_bounds(i) for i in range(3)]
        ys = sorted({rect.y for rect in rows})
        self.assertGreaterEqual(len(ys), 2)
        self.assertEqual(rows[0].y, ys[0])
        self.assertGreater(rows[1].y, rows[0].y)
        narrow.set_align(ContentAlign.RIGHT)
        for index, rect in enumerate(rows):
            self.assertEqual(rect.y, narrow.action_bounds(index).y)
            self.assertEqual(rect.w, narrow.action_bounds(index).w)
            self.assertLessEqual(rect.x + rect.w, ncontent.x + ncontent.w)
        right_row = narrow.action_bounds(0)
        self.assertGreater(right_row.x, rows[0].x)
        narrow.set_align(ContentAlign.CENTER)
        centered_row = narrow.action_bounds(0)
        self.assertGreater(centered_row.x, rows[0].x)
        self.assertLess(centered_row.x, right_row.x)

        # Action-only panel keeps the extra top gap from the content top.
        actions_only = AetherContentPanel(theme)
        actions_only.add_action("ONLY", ButtonVariant.PRIMARY)
        actions_only.rect = Rect(0, 0, 300, 200)
        only = actions_only.action_bounds(0)
        self.assertEqual(only.y, actions_only.content_bounds().y + CP.CONTENT_PANEL_ACTIONS_EXTRA_TOP)

    def test_fixed_height_keeps_actions_visible_and_auto_height_fits_body(self):
        panel = AetherContentPanel(
            default_theme(), "SLEEVES", "LINER NOTES AND CREDITS STAY CENTERED IN THE PANEL."
        )
        panel.add_action("SAVE", ButtonVariant.PRIMARY)
        panel.add_action("MORE", ButtonVariant.SECONDARY)
        panel.rect = Rect(0, 0, 300, 200)
        content = panel.content_bounds()
        body = panel.body_bounds()
        for i in range(2):
            action = panel.action_bounds(i)
            self.assertEqual(action.h, panel.action_height())
            self.assertLessEqual(action.y + action.h, content.y + content.h)
            self.assertLessEqual(body.y + body.h, action.y)
        panel.rect = Rect(0, 0, 300, 0)
        h = panel.height_for_width(300)
        panel.draw(new_canvas(300, h))
        self.assertEqual(panel.rect, Rect(0, 0, 300, h))
        self.assertGreater(panel.body_bounds().h, body.h)
        panel.rect = Rect(0, 0, 300, 100)
        self.assertEqual(panel.action_bounds(0), Rect(0, 0, 0, 0))

    def test_title_and_body_wrap_and_preferred_size_grows(self):
        theme = default_theme()
        base = AetherContentPanel(theme, "TITLE", "SHORT")
        base_w, base_h = base.preferred_size()
        long_body = (
            "WRAPPED BODY TEXT THAT IS LONGER THAN THE NARROW CONTENT WIDTH "
            "AND MUST BREAK LINES"
        )
        narrow = AetherContentPanel(theme, "TITLE", long_body)
        narrow.rect = Rect(0, 0, 280, 400)
        nb = narrow.body_bounds()
        self.assertGreater(nb.h, CP.CONTENT_PANEL_BODY_LINE_HEIGHT)
        self.assertEqual(nb.h % CP.CONTENT_PANEL_BODY_LINE_HEIGHT, 0)
        self.assertLessEqual(nb.w, narrow.content_bounds().w)

        multiline_title = AetherContentPanel(theme, "LINE ONE\nLINE TWO", "")
        multiline_title.rect = Rect(0, 0, 400, 240)
        self.assertEqual(
            multiline_title.title_bounds().h,
            CP.CONTENT_PANEL_TITLE_LINE_HEIGHT * 2,
        )

        # Explicit multi-line body and title widen preferred width only when longer.
        wide_body = AetherContentPanel(theme, "", "A" * 80)
        ww, _ = wide_body.preferred_size()
        self.assertGreater(ww, base_w)
        bw, _ = measure_text("A" * 80, CP.CONTENT_PANEL_BODY_FONT_SIZE)
        inset = CARD_CHROME + theme.density.card_padding
        self.assertEqual(ww, bw + inset * 2)
        self.assertGreater(base_h, 0)

        # Preferred size includes wrapping action rows when actions overflow.
        button_panel = AetherContentPanel(theme, "T", "B")
        button_panel.add_action("PRIMARY", ButtonVariant.PRIMARY)
        button_panel.add_action("SECOND", ButtonVariant.SECONDARY)
        with_actions_w, with_actions_h = button_panel.preferred_size()
        no_actions = AetherContentPanel(theme, "T", "B")
        _, no_actions_h = no_actions.preferred_size()
        self.assertEqual(with_actions_w, CP.CONTENT_PANEL_PREFERRED_WIDTH + inset * 2)
        self.assertGreater(with_actions_h, no_actions_h)
        self.assertEqual(
            with_actions_h - no_actions_h,
            CP.CONTENT_PANEL_GAP
            + CP.CONTENT_PANEL_ACTIONS_EXTRA_TOP
            + theme.density.control_height,
        )

    def test_empty_rect_uses_preferred_size(self):
        theme = default_theme()
        panel = AetherContentPanel(theme, "TITLE", "BODY")
        panel.add_action("GO", ButtonVariant.PRIMARY)
        pw, ph = panel.preferred_size()
        self.assertEqual(panel.effective_size(), (pw, ph))
        self.assertEqual(panel.rect, Rect(0, 0, 0, 0))
        self.assertEqual(panel.content_bounds().w, pw - (CARD_CHROME + theme.density.card_padding) * 2)
        canvas = new_canvas(pw + 80, ph + 80)
        panel.rect = Rect(16, 20, 0, 0)
        panel.draw(canvas)
        self.assertEqual(panel.rect.w, pw)
        self.assertEqual(panel.rect.h, ph)


class ContentPanelRenderTest(unittest.TestCase):
    def test_render_text_actions_and_no_border(self):
        theme = default_theme()
        panel = AetherContentPanel(theme, "TITLE", "BODY TEXT")
        panel.add_action("PRIMARY", ButtonVariant.PRIMARY)
        panel.add_action("SECOND", ButtonVariant.SECONDARY)
        img = render_panel(panel)
        self.assertGreater(count_near(img, theme.color(ColorRole.TEXT), 30), 10)
        self.assertGreater(count_near(img, theme.color(ColorRole.MUTED), 20), 5)
        self.assertGreater(count_near(img, theme.color(ColorRole.PRIMARY), 45), 40)
        self.assertGreater(count_near(img, theme.color(ColorRole.ON_PRIMARY), 35), 2)

        # Container OFF by default: shell shape interior and corner stay transparent.
        shape = panel.container_bounds()
        self.assertEqual(alpha_of(img, shape.x + 2, shape.y + 2), 0)
        self.assertEqual(alpha_of(img, shape.x + shape.w - 20, shape.y + shape.h - 20), 0)

        # Alignment changes title/body/action pixels.
        panel.set_align(ContentAlign.CENTER)
        center_img = render_panel(panel)
        panel.set_align(ContentAlign.RIGHT)
        right_img = render_panel(panel)
        self.assertGreater(diff_pixels(img, center_img), 20)
        self.assertGreater(diff_pixels(center_img, right_img), 20)

        # Container ON draws the glass shell and no solid border along the top edge.
        on_theme = theme.with_container_mode(ContainerMode.ON)
        on_panel = AetherContentPanel(on_theme, "TITLE", "BODY TEXT")
        on_panel.add_action("PRIMARY", ButtonVariant.PRIMARY)
        on_panel.add_action("SECOND", ButtonVariant.SECONDARY)
        on_img = render_panel(on_panel)
        self.assertGreater(alpha_of(on_img, shape.x + 2, shape.y + 2), 0)
        self.assertGreater(alpha_of(on_img, shape.x + shape.w - 20, shape.y + shape.h - 20), 200)
        border = theme.color(ColorRole.BORDER)
        border_pixels = 0
        for x in range(shape.x, shape.x + shape.w):
            if near(on_img.get(x, shape.y), border, 3):
                border_pixels += 1
        self.assertEqual(border_pixels, 0)
        self.assertGreater(count_near(on_img, theme.color(ColorRole.ON_PRIMARY), 35), 2)
        # Shadow is outward-only toward bottom-right.
        shadow_br = alpha_of(on_img, shape.x + shape.w - 4, shape.y + shape.h + 5)
        shadow_tl = alpha_of(on_img, shape.x - 6, shape.y - 6)
        self.assertGreater(shadow_br, 0)
        self.assertGreater(shadow_br, shadow_tl)

    def test_narrow_render_offscreen_and_empty(self):
        theme = default_theme()
        narrow = AetherContentPanel(
            theme,
            "TITLE",
            "WRAPPED BODY TEXT THAT IS LONGER THAN THE NARROW CONTENT WIDTH AND MUST BREAK LINES",
        )
        img = render_panel(narrow, width=280, height=400)
        self.assertGreater(max_alpha(img), 200)
        self.assertGreater(narrow.body_bounds().h, CP.CONTENT_PANEL_BODY_LINE_HEIGHT)

        empty = AetherContentPanel(theme)
        img_empty = new_canvas(200, 100)
        empty.rect = Rect(0, 0, 200, 100)
        empty.draw(img_empty)
        self.assertEqual(max_alpha(img_empty), 0)

        on_theme = theme.with_container_mode(ContainerMode.ON)
        empty_on = AetherContentPanel(on_theme)
        empty_on.rect = Rect(0, 0, 200, 100)
        img_shell = new_canvas(200, 100)
        empty_on.draw(img_shell)
        self.assertGreater(alpha_of(img_shell, 100, 50), 200)

        # Offset panel paints only inside its Rect.
        offset = AetherContentPanel(theme, "TITLE", "BODY")
        offset.rect = Rect(32, 24, 300, 140)
        canvas = new_canvas(400, 220)
        offset.draw(canvas)
        self.assertEqual(alpha_of(canvas, 2, 2), 0)
        self.assertEqual(alpha_of(canvas, 32 + 40 + 4, 24 + 40 + 4), 0)

    def test_container_mode_local_overrides_radius_and_surface(self):
        theme = default_theme()
        inset = CARD_CHROME + theme.density.card_padding
        panel = AetherContentPanel(theme, "TITLE", "BODY TEXT")
        panel.add_action("PRIMARY", ButtonVariant.PRIMARY)
        panel.add_action("SECOND", ButtonVariant.SECONDARY)
        w, h = panel.preferred_size()
        panel.rect = Rect(0, 0, w, h)
        shape = Rect(0, 0, w, h).inset(CARD_CHROME)
        bg_x = shape.x + shape.w - 20
        bg_y = shape.y + shape.h - 20

        off_img = new_canvas(w, h)
        panel.draw(off_img)
        self.assertEqual(alpha_of(off_img, bg_x, bg_y), 0)
        self.assertGreater(count_near(off_img, theme.color(ColorRole.TEXT), 30), 10)

        # Local container ON override works on an OFF theme.
        panel.set_container_mode_override(ContainerMode.ON)
        self.assertEqual(panel.effective_container_mode(), ContainerMode.ON)
        local_on = new_canvas(w, h)
        panel.draw(local_on)
        self.assertGreater(alpha_of(local_on, bg_x, bg_y), 250)
        self.assertGreater(count_near(local_on, theme.color(ColorRole.ON_PRIMARY), 35), 2)
        panel.set_container_mode_override(None)
        self.assertEqual(panel.effective_container_mode(), ContainerMode.OFF)

        on_theme = theme.with_container_mode(ContainerMode.ON)
        on_panel = AetherContentPanel(on_theme, "TITLE", "BODY TEXT")
        on_panel.add_action("PRIMARY", ButtonVariant.PRIMARY)
        on_panel.add_action("SECOND", ButtonVariant.SECONDARY)
        on_panel.rect = Rect(0, 0, w, h)
        on_img = new_canvas(w, h)
        on_panel.draw(on_img)
        self.assertGreater(alpha_of(on_img, bg_x, bg_y), 250)

        on_panel.set_container_mode_override(ContainerMode.OFF)
        override_off = new_canvas(w, h)
        on_panel.draw(override_off)
        self.assertEqual(alpha_of(override_off, bg_x, bg_y), 0)
        self.assertGreater(count_near(override_off, theme.color(ColorRole.TEXT), 30), 10)
        on_panel.set_container_mode_override(None)

        # Radius override squares corners; clearing restores theme radius.
        on_panel.set_radius_mode_override(RadiusMode.NONE)
        square_img = new_canvas(w, h)
        on_panel.draw(square_img)
        self.assertGreater(
            alpha_of(square_img, shape.x + 2, shape.y + 2),
            alpha_of(on_img, shape.x + 2, shape.y + 2),
        )
        self.assertGreater(alpha_of(square_img, shape.x + 2, shape.y + 2), 200)
        on_panel.set_radius_mode_override(None)
        restored = new_canvas(w, h)
        on_panel.draw(restored)
        self.assertEqual(alpha_of(restored, shape.x + 2, shape.y + 2), alpha_of(on_img, shape.x + 2, shape.y + 2))

        # Translucent theme + local surface/transparency overrides + reduced fallback.
        blur_theme = (
            theme.with_backdrop_blur_available(True)
            .with_surface_mode(SurfaceMode.ULTRA)
            .with_container_mode(ContainerMode.ON)
        )
        thin = AetherContentPanel(blur_theme, "TITLE", "BODY TEXT")
        thin.add_action("PRIMARY", ButtonVariant.PRIMARY)
        thin.add_action("SECOND", ButtonVariant.SECONDARY)
        thin.rect = Rect(0, 0, w, h)
        thin_img = new_canvas(w, h)
        thin.draw(thin_img)
        thin_alpha = alpha_of(thin_img, bg_x, bg_y)
        self.assertGreater(thin_alpha, 0)
        self.assertLess(thin_alpha, 255)

        thin.set_surface_mode_override(SurfaceMode.SOLID)
        solid_img = new_canvas(w, h)
        thin.draw(solid_img)
        self.assertEqual(alpha_of(solid_img, bg_x, bg_y), 255)
        self.assertGreater(diff_pixels(thin_img, solid_img), 50)
        thin.set_surface_mode_override(None)

        thin.set_transparency_override(TransparencyLevel.REDUCED)
        reduced_img = new_canvas(w, h)
        thin.draw(reduced_img)
        self.assertEqual(alpha_of(reduced_img, bg_x, bg_y), 255)
        thin.set_transparency_override(None)

        reduced_theme = blur_theme.with_reduced_transparency(True)
        reduced_panel = AetherContentPanel(reduced_theme, "TITLE", "BODY TEXT")
        reduced_panel.add_action("PRIMARY", ButtonVariant.PRIMARY)
        reduced_panel.add_action("SECOND", ButtonVariant.SECONDARY)
        reduced_panel.rect = Rect(0, 0, w, h)
        rt_img = new_canvas(w, h)
        reduced_panel.draw(rt_img)
        self.assertEqual(alpha_of(rt_img, bg_x, bg_y), 255)

    def test_disabled_dims_and_keeps_layout(self):
        theme = default_theme()
        panel = AetherContentPanel(theme, "TITLE", "BODY TEXT")
        panel.add_action("PRIMARY", ButtonVariant.PRIMARY)
        normal_img = render_panel(panel)
        normal_bounds = (
            panel.content_bounds(),
            panel.title_bounds(),
            panel.body_bounds(),
            panel.action_bounds(0),
        )
        panel.disabled = True
        disabled_img = render_panel(panel)
        self.assertGreater(max_alpha(normal_img), 240)
        self.assertLessEqual(max_alpha(disabled_img), 145)
        self.assertGreater(max_alpha(disabled_img), 80)
        self.assertEqual(
            normal_bounds,
            (
                panel.content_bounds(),
                panel.title_bounds(),
                panel.body_bounds(),
                panel.action_bounds(0),
            ),
        )
        self.assertGreater(diff_pixels(normal_img, disabled_img), 100)
        panel.disabled = False
        restored = render_panel(panel)
        self.assertEqual(diff_pixels(normal_img, restored), 0)


if __name__ == "__main__":
    unittest.main()
