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
    AetherDetailHeader,
    AetherEmptyState,
    AetherStat,
    AetherSummary,
    ButtonVariant,
    Canvas,
    ColorRole,
    ContainerMode,
    CoverImage,
    Density,
    DetailHeaderAction,
    PaletteName,
    EmptyStateAction,
    EmptyStateIcon,
    RadiusMode,
    RadiusShape,
    Rect,
    StatusTone,
    SummaryItem,
    SurfaceMode,
    ThemeMode,
    TransparencyLevel,
    TypographyRole,
    default_theme,
    empty_state_icon_from_key,
    measure_text,
    status_tone_from_key,
    wrap_text_width,
)
from aether_ui import content as C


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


def region_max_alpha(canvas, rect):
    best = 0
    for y in range(max(0, rect.y), min(canvas.height, rect.y + rect.h)):
        for x in range(max(0, rect.x), min(canvas.width, rect.x + rect.w)):
            a = canvas.get(x, y).a
            if a > best:
                best = a
    return best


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


def render_component(component):
    w, h = component.preferred_size()
    component.rect = Rect(0, 0, w, h)
    canvas = new_canvas(w, h)
    component.draw(canvas)
    return canvas


class ContentTokenDimensionTest(unittest.TestCase):
    def test_constants_trace_to_tokens(self):
        self.assertEqual(C.EMPTY_STATE_PREFERRED_WIDTH, SPACING[6] * 8)
        self.assertEqual(C.EMPTY_STATE_ICON_SIZE, SPACING[6])
        self.assertEqual(C.EMPTY_STATE_GAP, SPACING[2])
        self.assertEqual(C.EMPTY_STATE_ACTION_GAP, SPACING[1])
        self.assertEqual(C.EMPTY_STATE_MIN_ACTION_WIDTH, SPACING[6])
        self.assertEqual(C.EMPTY_STATE_ACTION_PADDING_H, SPACING[3])
        self.assertEqual(C.EMPTY_STATE_GLYPH_STROKE, 2.2)

        self.assertEqual(C.STAT_PREFERRED_WIDTH, SPACING[6] * 5)
        self.assertEqual(C.STAT_TREND_HEIGHT, SPACING[4])
        self.assertEqual(C.STAT_TREND_PADDING_H, SPACING[1])
        self.assertEqual(C.STAT_HEADER_GAP, SPACING[1])
        self.assertEqual(C.STAT_GAP, SPACING[0])

        self.assertEqual(C.SUMMARY_PREFERRED_WIDTH, SPACING[6] * 7)
        self.assertEqual(C.SUMMARY_HEADER_GAP, SPACING[2])
        self.assertEqual(C.SUMMARY_KEY_GAP, SPACING[2])
        self.assertEqual(C.SUMMARY_ITEM_GAP, SPACING[1])
        self.assertEqual(C.SUMMARY_ITEM_PADDING_V, SPACING[1])
        self.assertEqual(C.SUMMARY_ITEM_PADDING_H, SPACING[2])
        self.assertEqual(C.SUMMARY_META_GAP, SPACING[0])
        self.assertEqual(C.SUMMARY_HEADER_WRAP_GAP, SPACING[0])

        self.assertEqual(C.DETAIL_COVER_SIZE, 160)
        self.assertEqual(C.DETAIL_COVER_SIZE_SMALL, 112)
        self.assertEqual(C.DETAIL_CONTENT_GAP, 20)
        self.assertEqual(C.DETAIL_MIN_CONTENT_WIDTH, SPACING[6] * 5 + SPACING[3])
        self.assertEqual(C.DETAIL_PREFERRED_INNER_WIDTH, SPACING[6] * 10)
        self.assertEqual(C.DETAIL_DESCRIPTION_MAX_WIDTH, SPACING[6] * 16)
        self.assertEqual(C.DETAIL_META_COLUMN_GAP, SPACING[2])
        self.assertEqual(C.DETAIL_META_ROW_GAP, 6)
        self.assertEqual(C.DETAIL_CONTENT_BLOCK_GAP, SPACING[1])
        self.assertEqual(C.DETAIL_ACTIONS_GAP, SPACING[1])
        self.assertEqual(C.DETAIL_ACTIONS_EXTRA_TOP, SPACING[0])
        self.assertEqual(C.DETAIL_ACTION_PADDING_H, SPACING[3])
        self.assertEqual(C.DETAIL_MIN_ACTION_WIDTH, SPACING[6])
        self.assertEqual(C.DETAIL_PLACEHOLDER_HALF, 0.28)
        self.assertEqual(C.DETAIL_EYEBROW_FONT_SIZE, TypographyRole.CAPTION.size)
        self.assertEqual(C.DETAIL_EYEBROW_LINE_HEIGHT, TypographyRole.CAPTION.line_height)
        self.assertEqual(C.DETAIL_TITLE_FONT_SIZE, TypographyRole.PAGE_TITLE.size)
        self.assertEqual(C.DETAIL_TITLE_LINE_HEIGHT, TypographyRole.PAGE_TITLE.line_height)
        self.assertEqual(C.DETAIL_DESCRIPTION_FONT_SIZE, TypographyRole.BODY.size)
        self.assertEqual(
            C.DETAIL_DESCRIPTION_LINE_HEIGHT, TypographyRole.BODY.line_height
        )
        self.assertEqual(C.DETAIL_META_FONT_SIZE, TypographyRole.CONTROL.size)
        self.assertEqual(C.DETAIL_META_LINE_HEIGHT, TypographyRole.CONTROL.line_height)

    def test_status_tone_and_icon_keys(self):
        self.assertEqual(StatusTone.NEUTRAL.key, "neutral")
        self.assertEqual(StatusTone.SUCCESS.key, "success")
        self.assertEqual(StatusTone.WARNING.key, "warning")
        self.assertEqual(StatusTone.DANGER.key, "danger")
        self.assertEqual(status_tone_from_key(" SUCCESS "), StatusTone.SUCCESS)
        self.assertEqual(status_tone_from_key("warning"), StatusTone.WARNING)
        self.assertEqual(status_tone_from_key("danger"), StatusTone.DANGER)
        self.assertEqual(status_tone_from_key("bogus"), StatusTone.NEUTRAL)
        self.assertEqual(StatusTone.from_key("danger"), StatusTone.DANGER)

        self.assertEqual(EmptyStateIcon.INBOX.key, "inbox")
        self.assertEqual(EmptyStateIcon.SEARCH.key, "search")
        self.assertEqual(EmptyStateIcon.ALERT.key, "alert")
        self.assertEqual(EmptyStateIcon.CHECK.key, "check")
        self.assertEqual(empty_state_icon_from_key("SEARCH"), EmptyStateIcon.SEARCH)
        self.assertEqual(empty_state_icon_from_key("warning"), EmptyStateIcon.ALERT)
        self.assertEqual(empty_state_icon_from_key("success"), EmptyStateIcon.CHECK)
        self.assertEqual(empty_state_icon_from_key("???"), EmptyStateIcon.INBOX)

    def test_wrap_text_width_breaks_on_spaces_and_preserves_newlines(self):
        lines = wrap_text_width("ALPHA BETA GAMMA", TypographyRole.BODY.size, 120)
        self.assertEqual(" ".join(line.strip() for line in lines), "ALPHA BETA GAMMA")
        self.assertGreater(len(lines), 1)
        self.assertEqual(
            wrap_text_width("ONE\nTWO", TypographyRole.CAPTION.size, 200), ["ONE", "TWO"]
        )
        self.assertEqual(wrap_text_width("", 12, 100), [])
        self.assertEqual(wrap_text_width("TEXT", 12, 0), [])
        long_token = wrap_text_width("ABCDEFGHIJKL", TypographyRole.BODY.size, 30)
        self.assertGreater(len(long_token), 1)


class EmptyStateTest(unittest.TestCase):
    def test_preferred_size_follows_density_and_content(self):
        for density, card_padding in (
            (Density.COMPACT, 16),
            (Density.COMFORTABLE, 24),
            (Density.SPACIOUS, 32),
        ):
            theme = default_theme().with_density(density)
            state = AetherEmptyState(theme, "TITLE", "ONE LINE")
            inset = CARD_CHROME + card_padding
            expected_h = (
                C.EMPTY_STATE_ICON_SIZE
                + C.EMPTY_STATE_GAP
                + TypographyRole.SECTION_TITLE.line_height
                + C.EMPTY_STATE_GAP
                + TypographyRole.CONTROL.line_height
                + inset * 2
            )
            self.assertEqual(
                state.preferred_size(), (C.EMPTY_STATE_PREFERRED_WIDTH + inset * 2, expected_h)
            )

        theme = default_theme()
        state = AetherEmptyState(theme, "TITLE", "FIRST\nSECOND")
        self.assertEqual(state.description_lines(), ["FIRST", "SECOND"])
        inset = CARD_CHROME + theme.density.card_padding
        base_w, base_h = state.preferred_size()
        state.add_action("CONTINUE", ButtonVariant.PRIMARY)
        self.assertEqual(len(state.actions), 1)
        self.assertIsInstance(state.actions[0], EmptyStateAction)
        self.assertEqual(state.action_height(), theme.density.control_height)
        wide_w, wide_h = state.preferred_size()
        self.assertGreaterEqual(wide_w, base_w)
        self.assertGreater(wide_h, base_h)
        self.assertEqual(wide_w, max(base_w, state.action_width(state.actions[0]) + inset * 2))

        narrow_state = AetherEmptyState(theme, "", "")
        narrow_state.add_action("LONG ACTION ONE", ButtonVariant.PRIMARY)
        narrow_state.add_action("LONG ACTION TWO", ButtonVariant.SECONDARY)
        self.assertEqual(len(narrow_state.action_rows(500)), 1)
        self.assertGreater(len(narrow_state.action_rows(400)), 1)
        self.assertGreater(len(narrow_state.action_rows(100)), 1)

    def test_layout_centering_wrapping_and_bounds(self):
        theme = default_theme()
        state = AetherEmptyState(theme, "NOTHING", "FIRST LINE\nSECOND LINE")
        state.add_action("PRIMARY", ButtonVariant.PRIMARY)
        state.add_action("SECONDARY", ButtonVariant.SECONDARY)
        state.icon = EmptyStateIcon.SEARCH
        state.tone = StatusTone.WARNING
        layout = state.compute_layout(620, 440)
        self.assertEqual(layout.shape, Rect(0, 0, 620, 440).inset(CARD_CHROME))
        inset = CARD_CHROME + theme.density.card_padding
        self.assertEqual(layout.content.x, inset)
        self.assertEqual(layout.icon.x, layout.content.x + (layout.content.w - 48) // 2)
        self.assertEqual(layout.icon.w, 48)
        self.assertEqual(layout.icon.h, 48)
        self.assertEqual(
            layout.title.y,
            layout.icon.y + C.EMPTY_STATE_ICON_SIZE + C.EMPTY_STATE_GAP,
        )
        self.assertEqual(len(layout.desc), 2)
        self.assertEqual(layout.desc[1].y, layout.desc[0].y + TypographyRole.CONTROL.line_height)
        self.assertEqual(len(layout.actions), 2)
        top_gap = layout.icon.y - layout.content.y
        bottom = layout.actions[0].y + layout.actions[0].h
        bottom_gap = layout.content.y + layout.content.h - bottom
        self.assertLessEqual(abs(top_gap - bottom_gap), 1)

        narrow = state.compute_layout(300, 620)
        self.assertGreater(len(narrow.actions), 1)
        self.assertGreater(narrow.actions[1].y, narrow.actions[0].y + narrow.actions[0].h)
        self.assertLessEqual(narrow.actions[0].x + narrow.actions[0].w, narrow.content.x + narrow.content.w)
        self.assertLessEqual(narrow.actions[1].x + narrow.actions[1].w, narrow.content.x + narrow.content.w)

        zero = state.compute_layout(0, 0)
        self.assertEqual(zero.shape.w, 0)
        self.assertEqual(zero.icon.w, 0)

    def test_rendering_container_mode_overrides_and_tones(self):
        theme = default_theme()
        state = AetherEmptyState(theme, "NO RECORDS", "ADD A PATH\nAND TRY AGAIN.")
        state.add_action("IMPORT", ButtonVariant.PRIMARY)
        state.add_action("HELP", ButtonVariant.SECONDARY)
        off = render_component(state)
        layout = state.compute_layout(state.rect.w, state.rect.h)
        self.assertEqual(off.get(2, 2).a, 0)
        self.assertEqual(
            off.get(layout.shape.x + 2, layout.shape.y + 2).a, 0,
            "ContainerMode OFF must not paint the root shell",
        )
        self.assertGreater(region_max_alpha(off, layout.icon), 100)
        self.assertGreater(region_max_alpha(off, layout.title), 30)
        self.assertGreater(region_max_alpha(off, layout.actions[0]), 100)

        on_theme = theme.with_container_mode(ContainerMode.ON)
        on_state = AetherEmptyState(on_theme, "NO RECORDS", "ADD A PATH\nAND TRY AGAIN.")
        on_state.add_action("IMPORT", ButtonVariant.PRIMARY)
        on_state.add_action("HELP", ButtonVariant.SECONDARY)
        on = render_component(on_state)
        self.assertGreater(diff_pixels(off, on), 1000)
        self.assertGreater(
            region_max_alpha(on, Rect(CARD_CHROME + 4, CARD_CHROME + 4, 40, 40)), 0
        )

        # Local container override wins over theme in both directions.
        on_state.set_container_mode_override(ContainerMode.OFF)
        self.assertEqual(on_state.effective_container_mode(), ContainerMode.OFF)
        forced_off = new_canvas(on.width, on.height)
        on_state.draw(forced_off)
        self.assertEqual(diff_pixels(forced_off, off), 0)
        state.set_container_mode_override(ContainerMode.ON)
        self.assertEqual(state.effective_container_mode(), ContainerMode.ON)
        forced_on = new_canvas(off.width, off.height)
        state.draw(forced_on)
        self.assertEqual(diff_pixels(forced_on, on), 0)
        on_state.set_container_mode_override(None)
        state.set_container_mode_override(None)

        # Surface + transparency local overrides and reduced fallback.
        blur_theme = theme.with_backdrop_blur_available(True)
        blur_state = AetherEmptyState(blur_theme, "TITLE", "COPY")
        blur_state.set_container_mode_override(ContainerMode.ON)
        probe = Rect(CARD_CHROME + 4, CARD_CHROME + 28, 16, 16)
        default_img = render_component(blur_state)
        self.assertLess(region_max_alpha(default_img, probe), 250)
        blur_state.set_surface_mode_override(SurfaceMode.ULTRA)
        ultra_img = new_canvas(default_img.width, default_img.height)
        blur_state.rect = Rect(0, 0, default_img.width, default_img.height)
        blur_state.draw(ultra_img)
        ultra_probe = [a for a in region_alpha_samples(ultra_img, probe) if a > 0]
        self.assertTrue(ultra_probe)
        self.assertLess(max(ultra_probe), 255)
        blur_state.set_surface_mode_override(SurfaceMode.SOLID)
        solid_img = new_canvas(default_img.width, default_img.height)
        blur_state.draw(solid_img)
        solid_probe = region_alpha_samples(solid_img, probe)
        self.assertTrue(solid_probe)
        self.assertTrue(all(a == 255 for a in solid_probe if a > 0))
        blur_state.set_surface_mode_override(None)
        blur_state.set_transparency_override(TransparencyLevel.REDUCED)
        reduced_img = new_canvas(default_img.width, default_img.height)
        blur_state.draw(reduced_img)
        reduced_probe = region_alpha_samples(reduced_img, probe)
        self.assertTrue(reduced_probe)
        self.assertTrue(all(a == 255 for a in reduced_probe if a > 0))
        blur_state.set_transparency_override(None)
        reduced_theme_state = AetherEmptyState(
            blur_theme.with_reduced_transparency(True), "TITLE", "COPY"
        )
        reduced_theme_state.set_container_mode_override(ContainerMode.ON)
        reduced_theme_state.set_surface_mode_override(SurfaceMode.ULTRA)
        reduced_theme_img = render_component(reduced_theme_state)
        probe_values = region_alpha_samples(reduced_theme_img, probe)
        self.assertTrue(probe_values)
        self.assertTrue(all(a == 255 for a in probe_values if a > 0))

        # Radius override changes corner coverage.
        radius_state = AetherEmptyState(on_theme, "TITLE", "COPY")
        radius_img = render_component(radius_state)
        corner = Rect(CARD_CHROME + 1, CARD_CHROME + 1, 5, 5)
        round_alpha = region_max_alpha(radius_img, corner)
        radius_state.set_radius_mode_override(RadiusMode.NONE)
        none_img = new_canvas(radius_img.width, radius_img.height)
        radius_state.rect = Rect(0, 0, radius_img.width, radius_img.height)
        radius_state.draw(none_img)
        self.assertGreater(region_max_alpha(none_img, corner), round_alpha)
        self.assertEqual(
            radius_state.effective_radius(RadiusShape.PANEL), 0
        )

        # Tone and icon variants render distinct glyph fills.
        neutral_img = render_component(AetherEmptyState(on_theme, "T", "D"))
        danger_state = AetherEmptyState(on_theme, "T", "D")
        danger_state.tone = StatusTone.DANGER
        danger_state.icon = EmptyStateIcon.ALERT
        danger_img = render_component(danger_state)
        self.assertGreater(diff_pixels(neutral_img, danger_img), 0)
        for icon in EmptyStateIcon:
            current = AetherEmptyState(on_theme, "", "")
            current.icon = icon
            image = render_component(current)
            self.assertGreater(max_alpha(image), 0)
        success_state = AetherEmptyState(on_theme, "T", "D")
        success_state.tone = StatusTone.SUCCESS
        success_state.icon = EmptyStateIcon.CHECK
        success_img = render_component(success_state)
        self.assertGreater(diff_pixels(success_img, danger_img), 0)


def region_alpha_samples(canvas, rect):
    values = []
    for y in range(rect.y, rect.y + rect.h):
        for x in range(rect.x, rect.x + rect.w):
            values.append(canvas.get(x, y).a)
    return values


class StatTest(unittest.TestCase):
    def test_preferred_size_layout_and_density(self):
        theme = default_theme()
        stat = AetherStat(theme, "REVENUE", "128")
        inset = CARD_CHROME + theme.density.card_padding
        self.assertEqual(stat.preferred_size(), (C.STAT_PREFERRED_WIDTH + inset * 2, TypographyRole.CONTROL.line_height + C.STAT_HEADER_GAP + TypographyRole.PAGE_TITLE.line_height + inset * 2))
        self.assertEqual(stat.trend_width(), 0)
        self.assertEqual(stat.header_height(), TypographyRole.CONTROL.line_height)

        stat.trend = "12% UP"
        stat.trend_tone = StatusTone.SUCCESS
        self.assertEqual(stat.header_height(), C.STAT_TREND_HEIGHT)
        self.assertGreater(stat.trend_width(), C.STAT_TREND_PADDING_H * 2)
        stat.meta = "LAST 30 DAYS"
        stat.footer = "UPDATED JUST NOW"
        expected_content_h = (
            C.STAT_TREND_HEIGHT
            + C.STAT_HEADER_GAP
            + TypographyRole.PAGE_TITLE.line_height
            + C.STAT_GAP
            + TypographyRole.CAPTION.line_height
            + C.STAT_GAP
            + TypographyRole.CAPTION.line_height
        )
        self.assertEqual(stat.content_height(), expected_content_h)
        self.assertEqual(
            stat.preferred_size()[1], expected_content_h + inset * 2
        )
        layout = stat.compute_layout(*stat.preferred_size())
        self.assertEqual(layout.shape, Rect(0, 0, *stat.preferred_size()).inset(CARD_CHROME))
        self.assertEqual(layout.label.x, layout.content.x)
        self.assertEqual(layout.trend.x + layout.trend.w, layout.content.x + layout.content.w)
        self.assertEqual(layout.trend.y, layout.content.y + (C.STAT_TREND_HEIGHT - C.STAT_TREND_HEIGHT) // 2)
        self.assertEqual(layout.value.y, layout.label.y + C.STAT_TREND_HEIGHT + C.STAT_HEADER_GAP)
        self.assertEqual(layout.meta.y, layout.value.y + layout.value.h + C.STAT_GAP)
        self.assertEqual(layout.footer.y, layout.meta.y + layout.meta.h + C.STAT_GAP)

        long_stat = AetherStat(theme, "AVERYLONGLABELTHATEXCEEDSMINWIDTH", "1234567890")
        long_stat.trend = "TREND TEXT"
        self.assertGreater(long_stat.preferred_size()[0], C.STAT_PREFERRED_WIDTH + inset * 2)

        for density, card_padding in (
            (Density.COMPACT, 16),
            (Density.COMFORTABLE, 24),
            (Density.SPACIOUS, 32),
        ):
            current = AetherStat(theme.with_density(density), "LABEL", "42")
            current_inset = CARD_CHROME + card_padding
            self.assertEqual(
                current.preferred_size()[0], C.STAT_PREFERRED_WIDTH + current_inset * 2
            )
            self.assertEqual(
                current.preferred_size()[1],
                TypographyRole.CONTROL.line_height
                + C.STAT_HEADER_GAP
                + TypographyRole.PAGE_TITLE.line_height
                + current_inset * 2,
            )

    def test_rendering_container_mode_overrides_and_trend_tones(self):
        theme = default_theme()
        stat = AetherStat(theme, "TOTAL ITEMS", "128")
        stat.trend = "12% UP"
        stat.trend_tone = StatusTone.SUCCESS
        stat.meta = "LAST 30 DAYS"
        stat.footer = "UPDATED NOW"
        off = render_component(stat)
        layout = stat.compute_layout(stat.rect.w, stat.rect.h)
        self.assertEqual(off.get(2, 2).a, 0)
        self.assertEqual(off.get(layout.shape.x + 2, layout.shape.y + 2).a, 0)
        self.assertGreater(region_max_alpha(off, layout.label), 20)
        self.assertGreater(region_max_alpha(off, layout.trend), 100)
        self.assertGreater(region_max_alpha(off, layout.value), 30)

        on_theme = theme.with_container_mode(ContainerMode.ON)
        on_stat = AetherStat(on_theme, "TOTAL ITEMS", "128")
        on_stat.trend = "12% UP"
        on_stat.trend_tone = StatusTone.SUCCESS
        on_stat.meta = "LAST 30 DAYS"
        on_stat.footer = "UPDATED NOW"
        on = render_component(on_stat)
        self.assertGreater(diff_pixels(off, on), 800)
        self.assertGreater(
            region_max_alpha(on, Rect(CARD_CHROME + 4, CARD_CHROME + 4, 30, 30)), 0
        )

        on_stat.set_container_mode_override(ContainerMode.OFF)
        forced_off = new_canvas(on.width, on.height)
        on_stat.draw(forced_off)
        self.assertEqual(diff_pixels(forced_off, off), 0)
        stat.set_container_mode_override(ContainerMode.ON)
        forced_on = new_canvas(off.width, off.height)
        stat.draw(forced_on)
        self.assertEqual(diff_pixels(forced_on, on), 0)
        on_stat.set_container_mode_override(None)
        stat.set_container_mode_override(None)

        blur_theme = theme.with_backdrop_blur_available(True)
        blur_stat = AetherStat(blur_theme, "TOTAL", "7")
        blur_stat.set_container_mode_override(ContainerMode.ON)
        blur_stat.set_surface_mode_override(SurfaceMode.ULTRA)
        ultra_img = render_component(blur_stat)
        probe = Rect(CARD_CHROME + 4, CARD_CHROME + 28, 16, 16)
        ultra_values = [a for a in region_alpha_samples(ultra_img, probe) if a > 0]
        self.assertTrue(ultra_values)
        self.assertLess(max(ultra_values), 255)
        blur_stat.set_surface_mode_override(SurfaceMode.SOLID)
        solid_img = new_canvas(ultra_img.width, ultra_img.height)
        blur_stat.rect = Rect(0, 0, ultra_img.width, ultra_img.height)
        blur_stat.draw(solid_img)
        solid_values = [a for a in region_alpha_samples(solid_img, probe) if a > 0]
        self.assertTrue(solid_values)
        self.assertTrue(all(a == 255 for a in solid_values))
        blur_stat.set_surface_mode_override(None)
        blur_stat.set_transparency_override(TransparencyLevel.REDUCED)
        reduced_img = new_canvas(ultra_img.width, ultra_img.height)
        blur_stat.draw(reduced_img)
        reduced_values = [a for a in region_alpha_samples(reduced_img, probe) if a > 0]
        self.assertTrue(reduced_values)
        self.assertTrue(all(a == 255 for a in reduced_values))
        blur_stat.set_transparency_override(None)

        reduced_theme_stat = AetherStat(
            blur_theme.with_reduced_transparency(True), "TOTAL", "7"
        )
        reduced_theme_stat.set_container_mode_override(ContainerMode.ON)
        reduced_theme_stat.set_surface_mode_override(SurfaceMode.ULTRA)
        reduced_theme_img = render_component(reduced_theme_stat)
        reduced_theme_values = [
            a for a in region_alpha_samples(reduced_theme_img, probe) if a > 0
        ]
        self.assertTrue(all(a == 255 for a in reduced_theme_values))

        radius_stat = AetherStat(on_theme, "TOTAL", "7")
        radius_img = render_component(radius_stat)
        corner = Rect(CARD_CHROME + 1, CARD_CHROME + 1, 5, 5)
        round_alpha = region_max_alpha(radius_img, corner)
        radius_stat.set_radius_mode_override(RadiusMode.NONE)
        none_img = new_canvas(radius_img.width, radius_img.height)
        radius_stat.rect = Rect(0, 0, radius_img.width, radius_img.height)
        radius_stat.draw(none_img)
        self.assertGreater(region_max_alpha(none_img, corner), round_alpha)

        success_stat = AetherStat(theme, "TOTAL", "7")
        success_stat.trend = "UP"
        success_stat.trend_tone = StatusTone.SUCCESS
        danger_stat = AetherStat(theme, "TOTAL", "7")
        danger_stat.trend = "DOWN"
        danger_stat.trend_tone = StatusTone.DANGER
        danger_stat.value = "9"
        self.assertGreater(
            diff_pixels(render_component(success_stat), render_component(danger_stat)), 0
        )


class SummaryTest(unittest.TestCase):
    def test_preferred_size_header_and_items(self):
        theme = default_theme()
        inset = CARD_CHROME + theme.density.card_padding
        summary = AetherSummary(theme, "SCAN SUMMARY")
        self.assertEqual(summary.item_count(), 0)
        self.assertEqual(
            summary.preferred_size(),
            (
                C.SUMMARY_PREFERRED_WIDTH + inset * 2,
                TypographyRole.BODY.line_height + inset * 2,
            ),
        )
        first = summary.add_item("IMPORTED", "128")
        second = summary.add_item_with_meta(
            "SKIPPED", "3", "NEEDS REVIEW", StatusTone.WARNING
        )
        self.assertEqual((first, second), (0, 1))
        self.assertEqual(summary.item_count(), 2)
        self.assertIsInstance(summary.items[0], SummaryItem)
        self.assertEqual(summary.items[1].tone, StatusTone.WARNING)

        item_h = summary.item_height(summary.items[1])
        expected_left = (
            TypographyRole.CAPTION.line_height
            + C.SUMMARY_META_GAP
            + TypographyRole.CAPTION.line_height
        )
        self.assertEqual(item_h, expected_left + C.SUMMARY_ITEM_PADDING_V * 2)
        width, height = summary.preferred_size()
        self.assertEqual(width, C.SUMMARY_PREFERRED_WIDTH + inset * 2)
        expected_height = (
            TypographyRole.BODY.line_height
            + C.SUMMARY_HEADER_GAP
            + summary.item_height(summary.items[0])
            + C.SUMMARY_ITEM_GAP
            + summary.item_height(summary.items[1])
            + inset * 2
        )
        self.assertEqual(height, expected_height)

        summary.rect = Rect(0, 0, width, height)
        bounds0 = summary.item_bounds(0)
        bounds1 = summary.item_bounds(1)
        self.assertGreater(bounds0.w, 0)
        self.assertEqual(bounds1.y, bounds0.y + bounds0.h + C.SUMMARY_ITEM_GAP)
        self.assertEqual(summary.item_bounds(-1), Rect(0, 0, 0, 0))
        self.assertEqual(summary.item_bounds(9), Rect(0, 0, 0, 0))

    def test_header_note_layout_multiline_and_wrap(self):
        theme = default_theme()
        summary = AetherSummary(theme, "TITLE")
        summary.note = "RIGHT"
        width = 600
        title_rect, note_rect, h = summary.header_layout(0, width, 0)
        self.assertGreater(note_rect.w, 0)
        self.assertEqual(title_rect.y, 0)
        self.assertEqual(
            note_rect.y,
            (TypographyRole.BODY.line_height - TypographyRole.CAPTION.line_height) // 2,
        )
        self.assertEqual(h, TypographyRole.BODY.line_height)
        self.assertEqual(note_rect.x + note_rect.w, width)

        summary.note = "NOTE"
        _, _, narrow_h = summary.header_layout(0, 100, 0)
        self.assertGreater(narrow_h, TypographyRole.BODY.line_height)

        summary.note = "LINE ONE\nLINE TWO"
        _, multi_note, multi_h = summary.header_layout(0, 600, 0)
        self.assertEqual(multi_h, max(TypographyRole.BODY.line_height, 2 * TypographyRole.CAPTION.line_height))
        self.assertEqual(multi_note.h, 2 * TypographyRole.CAPTION.line_height)

        summary.note = ""
        summary.items = []
        summary.add_item_with_meta("KEY", "VALUE", "META ONE\nMETA TWO")
        item = summary.items[0]
        expected_left = (
            TypographyRole.CAPTION.line_height
            + C.SUMMARY_META_GAP
            + 2 * TypographyRole.CAPTION.line_height
        )
        self.assertEqual(summary.item_height(item), expected_left + C.SUMMARY_ITEM_PADDING_V * 2)
        layout = summary.compute_layout(*summary.preferred_size())
        self.assertEqual(layout.items[0].meta.h, 2 * TypographyRole.CAPTION.line_height)

    def test_rendering_container_mode_overrides_and_tones(self):
        theme = default_theme()
        summary = AetherSummary(theme, "SCAN SUMMARY")
        summary.note = "JUST FINISHED"
        summary.add_item("IMPORTED", "128")
        summary.add_item_with_meta("SKIPPED", "3", "NEEDS REVIEW", StatusTone.WARNING)
        off = render_component(summary)
        layout = summary.compute_layout(summary.rect.w, summary.rect.h)
        self.assertEqual(off.get(2, 2).a, 0)
        self.assertEqual(off.get(layout.shape.x + 2, layout.shape.y + 2).a, 0)
        row0 = layout.items[0].rect
        row_point = off.get(row0.x + 12, row0.y + 6)
        soft = summary.theme.color(ColorRole.SOFT)
        self.assertEqual(row_point.a, 255)
        self.assertTrue(near(row_point, soft, 3))
        self.assertGreater(region_max_alpha(off, layout.title), 30)
        self.assertGreater(region_max_alpha(off, layout.items[1].value), 30)

        on_theme = theme.with_container_mode(ContainerMode.ON)
        on_summary = AetherSummary(on_theme, "SCAN SUMMARY")
        on_summary.note = "JUST FINISHED"
        on_summary.add_item("IMPORTED", "128")
        on_summary.add_item_with_meta(
            "SKIPPED", "3", "NEEDS REVIEW", StatusTone.WARNING
        )
        on = render_component(on_summary)
        self.assertGreater(diff_pixels(off, on), 800)
        self.assertGreater(
            region_max_alpha(on, Rect(CARD_CHROME + 4, CARD_CHROME + 4, 30, 30)), 0
        )

        on_summary.set_container_mode_override(ContainerMode.OFF)
        forced_off = new_canvas(on.width, on.height)
        on_summary.draw(forced_off)
        self.assertEqual(diff_pixels(forced_off, off), 0)
        summary.set_container_mode_override(ContainerMode.ON)
        forced_on = new_canvas(off.width, off.height)
        summary.draw(forced_on)
        self.assertEqual(diff_pixels(forced_on, on), 0)
        on_summary.set_container_mode_override(None)
        summary.set_container_mode_override(None)

        blur_theme = theme.with_backdrop_blur_available(True)
        blur_summary = AetherSummary(blur_theme, "TITLE")
        blur_summary.set_container_mode_override(ContainerMode.ON)
        blur_summary.set_surface_mode_override(SurfaceMode.ULTRA)
        ultra_img = render_component(blur_summary)
        probe = Rect(CARD_CHROME + 4, CARD_CHROME + 28, 16, 16)
        ultra_values = [a for a in region_alpha_samples(ultra_img, probe) if a > 0]
        self.assertTrue(ultra_values)
        self.assertLess(max(ultra_values), 255)
        blur_summary.set_surface_mode_override(SurfaceMode.SOLID)
        solid_img = new_canvas(ultra_img.width, ultra_img.height)
        blur_summary.rect = Rect(0, 0, ultra_img.width, ultra_img.height)
        blur_summary.draw(solid_img)
        solid_values = [a for a in region_alpha_samples(solid_img, probe) if a > 0]
        self.assertTrue(solid_values)
        self.assertTrue(all(a == 255 for a in solid_values))
        blur_summary.set_surface_mode_override(None)
        blur_summary.set_transparency_override(TransparencyLevel.REDUCED)
        reduced_img = new_canvas(ultra_img.width, ultra_img.height)
        blur_summary.draw(reduced_img)
        reduced_values = [a for a in region_alpha_samples(reduced_img, probe) if a > 0]
        self.assertTrue(reduced_values)
        self.assertTrue(all(a == 255 for a in reduced_values))
        blur_summary.set_transparency_override(None)

        reduced_theme_summary = AetherSummary(
            blur_theme.with_reduced_transparency(True), "TITLE"
        )
        reduced_theme_summary.set_container_mode_override(ContainerMode.ON)
        reduced_theme_summary.set_surface_mode_override(SurfaceMode.ULTRA)
        reduced_theme_img = render_component(reduced_theme_summary)
        reduced_theme_values = [
            a for a in region_alpha_samples(reduced_theme_img, probe) if a > 0
        ]
        self.assertTrue(reduced_theme_values)
        self.assertTrue(all(a == 255 for a in reduced_theme_values))

        radius_summary = AetherSummary(on_theme, "TITLE")
        radius_summary.add_item("KEY", "VALUE")
        radius_img = render_component(radius_summary)
        corner = Rect(CARD_CHROME + 1, CARD_CHROME + 1, 5, 5)
        round_alpha = region_max_alpha(radius_img, corner)
        radius_summary.set_radius_mode_override(RadiusMode.NONE)
        none_img = new_canvas(radius_img.width, radius_img.height)
        radius_summary.rect = Rect(0, 0, radius_img.width, radius_img.height)
        radius_summary.draw(none_img)
        self.assertGreater(region_max_alpha(none_img, corner), round_alpha)
        row_layout = radius_summary.compute_layout(radius_img.width, radius_img.height)
        row_corner = Rect(row_layout.items[0].rect.x + 1, row_layout.items[0].rect.y + 1, 4, 4)
        row_round = region_max_alpha(render_component(radius_summary), row_corner)
        radius_summary.set_radius_mode_override(RadiusMode.NONE)
        row_none_img = new_canvas(radius_img.width, radius_img.height)
        radius_summary.rect = Rect(0, 0, radius_img.width, radius_img.height)
        radius_summary.draw(row_none_img)
        self.assertGreaterEqual(region_max_alpha(row_none_img, row_corner), row_round)

        success_tone = AetherSummary(theme, "TITLE")
        success_tone.add_item_with_meta("KEY", "OK", "", StatusTone.SUCCESS)
        danger_tone = AetherSummary(theme, "TITLE")
        danger_tone.add_item_with_meta("KEY", "NO", "", StatusTone.DANGER)
        self.assertGreater(
            diff_pixels(render_component(success_tone), render_component(danger_tone)), 0
        )

        palette_theme = theme.with_palette_name(PaletteName.ICE)
        palette_summary = AetherSummary(palette_theme, "TITLE")
        palette_summary.add_item("KEY", "VALUE")
        self.assertGreater(
            diff_pixels(render_component(radius_summary), render_component(palette_summary)), 0
        )


class DetailHeaderTest(unittest.TestCase):
    def test_layout_wide_stacked_bounds_and_wrapping(self):
        theme = default_theme()
        inset = CARD_CHROME + theme.density.card_padding
        detail = AetherDetailHeader(theme, "TITLE", "DESCRIPTION")
        wide = detail.preferred_size()
        self.assertEqual(wide[0], C.DETAIL_PREFERRED_INNER_WIDTH + inset * 2)
        self.assertFalse(detail.is_stacked_layout())
        geo = detail.compute_geometry(wide[0])
        self.assertEqual(geo.cover, Rect(inset, geo.cover.y, 160, 160))
        self.assertEqual(geo.content.x, inset + 160 + C.DETAIL_CONTENT_GAP)
        self.assertEqual(detail.cover_bounds(), geo.cover)
        self.assertEqual(detail.content_bounds(), geo.content)
        self.assertEqual(geo.total_height, wide[1])

        threshold = (
            2 * inset + C.DETAIL_COVER_SIZE + C.DETAIL_CONTENT_GAP + C.DETAIL_MIN_CONTENT_WIDTH
        )
        detail.rect = Rect(0, 0, threshold, 0)
        self.assertFalse(detail.is_stacked_layout())
        detail.rect = Rect(0, 0, threshold - 1, 0)
        self.assertTrue(detail.is_stacked_layout())
        narrow_geo = detail.compute_geometry(threshold - 1)
        self.assertEqual(narrow_geo.cover.w, C.DETAIL_COVER_SIZE_SMALL)
        self.assertEqual(narrow_geo.cover.x, narrow_geo.content.x)
        self.assertEqual(narrow_geo.content.y, narrow_geo.cover.y + C.DETAIL_COVER_SIZE_SMALL + C.DETAIL_CONTENT_GAP)

        long_detail = AetherDetailHeader(
            theme,
            "A VERY LONG DETAIL TITLE THAT WRAPS ACROSS MULTIPLE LINES",
            "A LONG DESCRIPTION THAT MUST WRAP ACROSS SEVERAL LINES IN THE CONTENT COLUMN "
            "AND ALSO OBEY THE MAXIMUM READABLE WIDTH WHEN THE HEADER IS WIDE.",
        )
        long_detail.eyebrow = "eyebrow"
        long_detail.add_meta("META ONE")
        long_detail.add_meta("META TWO")
        long_geo = long_detail.compute_geometry(long_detail.preferred_size()[0])
        self.assertGreater(len(long_geo.title_lines), 1)
        self.assertGreater(len(long_geo.desc_lines), 1)
        self.assertEqual(long_geo.eyebrow_y, 0)
        self.assertGreater(long_geo.content_height, 0)
        self.assertEqual(
            long_geo.title_height,
            len(long_geo.title_lines) * C.DETAIL_TITLE_LINE_HEIGHT,
        )

        wide_rect_detail = AetherDetailHeader(theme, "T", "SHORT")
        wide_rect_detail.rect = Rect(0, 0, 2000, 0)
        self.assertFalse(wide_rect_detail.is_stacked_layout())
        self.assertGreater(wide_rect_detail.compute_geometry(2000).content_width2, 0)

        zero_geo = AetherDetailHeader(theme).compute_geometry(0)
        self.assertEqual(zero_geo.cover.w, 0)
        self.assertEqual(zero_geo.total_height, 0)

    def test_meta_actions_helpers_and_cover_image(self):
        theme = default_theme()
        detail = AetherDetailHeader(theme)
        detail.set_meta("ONE", "", "TWO")
        self.assertEqual(detail.meta, ["ONE", "TWO"])
        detail.add_meta("")
        detail.add_meta("THREE")
        self.assertEqual(detail.meta_count(), 3)
        detail.clear_meta()
        self.assertEqual(detail.meta_count(), 0)

        detail.add_meta("ALPHA")
        detail.add_meta("BETA")
        detail.add_meta("GAMMA")
        rows = detail.layout_meta(50)
        self.assertGreater(len(rows), 1)
        for row in rows:
            self.assertGreater(row.height, 0)
            for slot in row.slots:
                self.assertLessEqual(slot.offset + slot.width, 50)

        first = detail.add_action("PRIMARY", ButtonVariant.PRIMARY)
        second = detail.add_action("SECONDARY", ButtonVariant.SECONDARY)
        self.assertEqual((first, second), (0, 1))
        self.assertEqual(detail.action_count(), 2)
        self.assertIsInstance(detail.actions[0], DetailHeaderAction)
        self.assertGreaterEqual(
            detail.action_width(DetailHeaderAction("X", ButtonVariant.PRIMARY)),
            C.DETAIL_MIN_ACTION_WIDTH,
        )
        self.assertEqual(detail.action_height(), theme.density.control_height)
        narrow_rows = detail.layout_actions(60)
        self.assertGreater(len(narrow_rows), 1)
        self.assertGreater(narrow_rows[1].y, narrow_rows[0].y)
        detail.clear_actions()
        self.assertEqual(detail.action_count(), 0)

        pixels = bytes(
            [
                255, 0, 0, 255,
                0, 255, 0, 255,
                0, 0, 255, 255,
                255, 255, 0, 255,
            ]
        )
        image = CoverImage(2, 2, pixels)
        self.assertEqual(image.pixel(0, 0).r, 255)
        self.assertEqual(image.pixel(2, 2).a, 0)

        header = AetherDetailHeader(theme, "TITLE", "DESCRIPTION")
        self.assertIsNone(header.cover_image)
        header.set_cover_image(image)
        self.assertEqual(header.cover_progress, 0.0)
        header.set_cover_progress(2.0)
        self.assertEqual(header.cover_progress, 1.0)
        header.set_cover_progress(-1.0)
        self.assertEqual(header.cover_progress, 0.0)
        header.set_cover_progress(1.0)
        w, h = header.preferred_size()
        header.rect = Rect(0, 0, w, h)
        with_image = new_canvas(w, h)
        header.draw(with_image)
        header.set_cover_image(None)
        self.assertEqual(header.cover_progress, 0.0)
        self.assertEqual(
            header.cover_bounds().w, C.DETAIL_COVER_SIZE
        )

        reduced = AetherDetailHeader(theme.with_reduced_motion(True), "T", "D")
        reduced.set_cover_image(image)
        self.assertEqual(reduced.cover_progress, 1.0)

        solid_image = CoverImage(4, 4, bytes([255, 0, 0, 255] * 16))
        solid_header = AetherDetailHeader(theme, "", "")
        solid_header.set_cover_image(solid_image)
        solid_header.set_cover_progress(1.0)
        solid_img = render_component(solid_header)
        cover = solid_header.cover_bounds()
        center = solid_img.get(cover.x + cover.w // 2, cover.y + cover.h // 2)
        self.assertGreater(center.r, 180)
        self.assertLess(center.g, 60)

        placeholder_header = AetherDetailHeader(theme, "", "")
        placeholder_img = render_component(placeholder_header)
        self.assertGreater(diff_pixels(solid_img, placeholder_img), 100)

        empty_header = AetherDetailHeader(theme)
        empty_img = render_component(empty_header)
        self.assertGreater(region_max_alpha(empty_img, empty_header.cover_bounds()), 0)

    def test_rendering_container_mode_overrides_and_reduced_fallback(self):
        theme = default_theme()
        detail = AetherDetailHeader(theme, "TITLE", "DESCRIPTION COPY")
        detail.eyebrow = "EYEBROW"
        detail.add_meta("META")
        detail.add_action("OPEN", ButtonVariant.PRIMARY)
        off = render_component(detail)
        geo = detail.compute_geometry(detail.rect.w)
        self.assertEqual(off.get(2, 2).a, 0)
        self.assertEqual(off.get(CARD_CHROME + 2, CARD_CHROME + 2).a, 0)
        self.assertGreater(region_max_alpha(off, geo.cover), 100)
        self.assertGreater(region_max_alpha(off, geo.content), 30)

        on_theme = theme.with_container_mode(ContainerMode.ON)
        on_detail = AetherDetailHeader(on_theme, "TITLE", "DESCRIPTION COPY")
        on_detail.eyebrow = "EYEBROW"
        on_detail.add_meta("META")
        on_detail.add_action("OPEN", ButtonVariant.PRIMARY)
        on = render_component(on_detail)
        self.assertGreater(diff_pixels(off, on), 800)
        self.assertGreater(
            region_max_alpha(on, Rect(CARD_CHROME + 4, CARD_CHROME + 4, 30, 30)), 0
        )

        on_detail.set_container_mode_override(ContainerMode.OFF)
        forced_off = new_canvas(on.width, on.height)
        on_detail.draw(forced_off)
        self.assertEqual(diff_pixels(forced_off, off), 0)
        detail.set_container_mode_override(ContainerMode.ON)
        forced_on = new_canvas(off.width, off.height)
        detail.draw(forced_on)
        self.assertEqual(diff_pixels(forced_on, on), 0)
        on_detail.set_container_mode_override(None)
        detail.set_container_mode_override(None)

        blur_theme = theme.with_backdrop_blur_available(True)
        blur_detail = AetherDetailHeader(blur_theme, "", "")
        blur_detail.set_container_mode_override(ContainerMode.ON)
        blur_detail.set_surface_mode_override(SurfaceMode.ULTRA)
        ultra_img = render_component(blur_detail)
        probe = Rect(CARD_CHROME + 4, CARD_CHROME + 28, 16, 16)
        ultra_values = [a for a in region_alpha_samples(ultra_img, probe) if a > 0]
        self.assertTrue(ultra_values)
        self.assertLess(max(ultra_values), 255)
        cover = blur_detail.cover_bounds()
        cover_center = ultra_img.get(cover.x + 8, cover.y + 8)
        self.assertLess(cover_center.a, 255)
        blur_detail.set_surface_mode_override(SurfaceMode.SOLID)
        solid_img = new_canvas(ultra_img.width, ultra_img.height)
        blur_detail.rect = Rect(0, 0, ultra_img.width, ultra_img.height)
        blur_detail.draw(solid_img)
        solid_values = [a for a in region_alpha_samples(solid_img, probe) if a > 0]
        self.assertTrue(solid_values)
        self.assertTrue(all(a == 255 for a in solid_values))
        blur_detail.set_surface_mode_override(None)
        blur_detail.set_transparency_override(TransparencyLevel.REDUCED)
        reduced_img = new_canvas(ultra_img.width, ultra_img.height)
        blur_detail.draw(reduced_img)
        reduced_values = [a for a in region_alpha_samples(reduced_img, probe) if a > 0]
        self.assertTrue(reduced_values)
        self.assertTrue(all(a == 255 for a in reduced_values))
        blur_detail.set_transparency_override(None)

        reduced_theme_detail = AetherDetailHeader(
            blur_theme.with_reduced_transparency(True), "", ""
        )
        reduced_theme_detail.set_container_mode_override(ContainerMode.ON)
        reduced_theme_detail.set_surface_mode_override(SurfaceMode.ULTRA)
        reduced_theme_img = render_component(reduced_theme_detail)
        reduced_theme_values = [
            a for a in region_alpha_samples(reduced_theme_img, probe) if a > 0
        ]
        self.assertTrue(reduced_theme_values)
        self.assertTrue(all(a == 255 for a in reduced_theme_values))

        radius_detail = AetherDetailHeader(on_theme, "", "")
        radius_img = render_component(radius_detail)
        corner = Rect(CARD_CHROME + 1, CARD_CHROME + 1, 5, 5)
        round_alpha = region_max_alpha(radius_img, corner)
        radius_detail.set_radius_mode_override(RadiusMode.NONE)
        none_img = new_canvas(radius_img.width, radius_img.height)
        radius_detail.rect = Rect(0, 0, radius_img.width, radius_img.height)
        radius_detail.draw(none_img)
        self.assertGreater(region_max_alpha(none_img, corner), round_alpha)

        palette_theme = theme.with_palette_name(PaletteName.ICE)
        palette_detail = AetherDetailHeader(palette_theme, "TITLE", "DESCRIPTION COPY")
        palette_detail.eyebrow = "EYEBROW"
        palette_detail.add_meta("META")
        palette_detail.add_action("OPEN", ButtonVariant.PRIMARY)
        self.assertGreater(
            diff_pixels(render_component(detail), render_component(palette_detail)), 0
        )


if __name__ == "__main__":
    unittest.main()
