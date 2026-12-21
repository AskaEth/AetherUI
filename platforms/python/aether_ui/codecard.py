# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Code card: AetherCodeCard with line-number gutter, wrapping/scroll and copy state.

The card surface follows ContainerMode (OFF by default: no card background/wash/shadow
while the header, badge, copy pill and code area stay rendered) plus local surface /
transparency / radius overrides. No solid border and no inner shadow are drawn.
"""

from __future__ import annotations

from typing import Callable, Optional

from .color import clamp_int, parse_hex, with_alpha
from .components import DISABLED_ALPHA, Component
from .font import (
    draw_text,
    draw_text_centered,
    draw_text_left,
    fit_text_width,
    measure_text,
    text_scale,
)
from .render import (
    CARD_CHROME,
    Canvas,
    Rect,
    fill_masked,
    paint_focus_ring,
    paint_glass_surface,
    paint_shadows,
)
from .surface import SurfaceStyle
from .theme import Theme
from .tokens import (
    SPACING,
    ColorRole,
    ContainerMode,
    RadiusShape,
    ThemeMode,
    TypographyRole,
    shadows,
)

# Web .ae-code-card pre font-size .875rem = 14px.
CODE_FONT_SIZE = 14
# Web .ae-code-card pre line-height 1.45 -> 20px (aligns with RoleControl line height).
CODE_LINE_HEIGHT = 20
# tokens.spacing[1] = 8: code content inline padding.
CODE_HORIZONTAL_PADDING = SPACING[1]
# tokens.spacing[1] = 8: gap between line number and gutter divider.
CODE_GUTTER_NUMBER_PADDING = SPACING[1]
# Web code card header row height: tokens.spacing[4] + tokens.spacing[1] = 32.
CODE_HEADER_HEIGHT = SPACING[4] + SPACING[1]
# Web .ae-code-card pre margin-top 1rem -> tokens.spacing[3] = 16.
CODE_TOP_GAP = SPACING[3]
# tokens.spacing[1] = 8: gap between header items.
CODE_HEADER_GAP = SPACING[1]
# Web .ae-badge min-height 24px.
CODE_BADGE_HEIGHT = 24
# Web .ae-badge horizontal padding 9px (see AetherBadge).
CODE_BADGE_PADDING_H = 9
# Copy button height aligned with the language badge.
CODE_COPY_HEIGHT = CODE_BADGE_HEIGHT
# tokens.spacing[2] = 12: copy button horizontal padding.
CODE_COPY_PADDING_H = SPACING[2]
# tokens.spacing[6] * 8 = 384: minimum content width / max code viewport height.
CODE_MIN_CONTENT_WIDTH = SPACING[6] * 8
# Web .ae-data-scroll max-height 24rem = 384px.
CODE_MAX_CODE_HEIGHT = SPACING[6] * 8
# tokens.spacing[6] * 10 = 480: preferred wrapped code width.
CODE_PREFERRED_WIDTH = SPACING[6] * 10
# Web tab-size: 4.
CODE_TAB_SIZE = 4
# Web :root --ae-code-row-stripe light rgb(74 88 124 / 3%).
CODE_STRIPE_LIGHT_ALPHA = 0.03
# Web dark --ae-code-row-stripe rgb(230 234 255 / 4%).
CODE_STRIPE_DARK_ALPHA = 0.04
# Web --ae-code-gutter-line uses 18% alpha in both themes.
CODE_GUTTER_LINE_ALPHA = 0.18

CODE_STRIPE_LIGHT_RGB = parse_hex("#4a587c")
CODE_STRIPE_DARK_RGB = parse_hex("#e6eaff")
CODE_GUTTER_LINE_LIGHT = parse_hex("#535a78")
CODE_GUTTER_LINE_DARK = parse_hex("#e0e6ff")
CODE_COPY_LABEL = "COPY CODE"
CODE_COPIED_LABEL = "COPIED"
CODE_DEFAULT_TITLE = "CODE"
CODE_DEFAULT_LANGUAGE = "text"


class AetherCodeCard(Component):
    """Code card with title, language badge, meta, gutter, stripes and copy helper."""

    def __init__(
        self,
        theme: Optional[Theme] = None,
        title: str = CODE_DEFAULT_TITLE,
        language: str = CODE_DEFAULT_LANGUAGE,
        code: str = "",
    ):
        super().__init__(theme)
        self.title = title
        self.language = CODE_DEFAULT_LANGUAGE
        self.set_language(language)
        self.meta = ""
        self.code = code
        self.line_numbers = True
        self.wrap = False
        self.copied = False
        self.disabled = False
        self.copy_hovered = False
        self.copy_focus = False
        self.scroll_x = 0
        self.copy_action: Optional[Callable[[], None]] = None
        self.rect = Rect(0, 0, 0, 0)

    def set_language(self, language: str) -> None:
        trimmed = str(language).strip()
        self.language = trimmed if trimmed != "" else CODE_DEFAULT_LANGUAGE

    def set_copy_action(self, action: Optional[Callable[[], None]]) -> None:
        self.copy_action = action

    def perform_copy(self) -> bool:
        if self.disabled:
            return False
        self.copied = True
        if self.copy_action is not None:
            self.copy_action()
        return True

    def reset_copied(self) -> None:
        self.copied = False

    def copy_label(self) -> str:
        return CODE_COPIED_LABEL if self.copied else CODE_COPY_LABEL

    def char_advance(self) -> int:
        return 6 * text_scale(CODE_FONT_SIZE)

    def char_width(self) -> int:
        return self.char_advance()

    def lines(self):
        if self.code == "":
            return [""]
        normalized = self.code.replace("\r\n", "\n").replace("\r", "\n")
        return normalized.split("\n")

    def expand_tabs(self, line: str) -> str:
        if "\t" not in line:
            return line
        return line.replace("\t", " " * CODE_TAB_SIZE)

    def line_count(self) -> int:
        return len(self.lines())

    def line_height(self) -> int:
        return CODE_LINE_HEIGHT

    def gutter_width(self) -> int:
        digits = len(str(max(1, self.line_count())))
        return self.char_advance() * digits + CODE_GUTTER_NUMBER_PADDING * 2

    def content_inset(self) -> int:
        return CARD_CHROME + self.theme.density.card_padding

    def effective_size(self):
        if self.rect.w <= 0 or self.rect.h <= 0:
            return self.preferred_size()
        return self.rect.w, self.rect.h

    def code_text_width(self, area_width: int) -> int:
        gutter = self.gutter_width() if self.line_numbers else 0
        return max(1, area_width - gutter - CODE_HORIZONTAL_PADDING)

    def wrap_segments(self, line: str, max_width: int):
        if line == "":
            return [""]
        limit = max(1, max_width)
        advance = self.char_advance()
        segments = []
        start = 0
        length = len(line)
        for i in range(length):
            width = (i - start + 1) * advance
            if i > start and width > limit:
                segments.append(line[start:i])
                start = i
        segments.append(line[start:])
        return segments

    def visual_row_count(self) -> int:
        width, _ = self.effective_size()
        area_width = width - self.content_inset() * 2
        if area_width <= 0:
            area_width = CODE_PREFERRED_WIDTH
        if not self.wrap:
            return max(1, self.line_count())
        text_width = self.code_text_width(area_width)
        rows = 0
        for line in self.lines():
            rows += len(self.wrap_segments(self.expand_tabs(line), text_width))
        return max(1, rows)

    def natural_code_width(self) -> int:
        max_text = 0
        for line in self.lines():
            expanded = self.expand_tabs(line)
            tw, _ = measure_text(expanded, CODE_FONT_SIZE)
            if tw > max_text:
                max_text = tw
        gutter = self.gutter_width() if self.line_numbers else 0
        return gutter + CODE_HORIZONTAL_PADDING * 2 + max_text

    def badge_width(self) -> int:
        label = self.language if self.language != "" else CODE_DEFAULT_LANGUAGE
        tw, _ = measure_text(label, TypographyRole.CAPTION.size)
        if TypographyRole.CAPTION.weight >= 600:
            tw += 1
        return max(40, tw + CODE_BADGE_PADDING_H * 2)

    def copy_width(self) -> int:
        w1, _ = measure_text(CODE_COPY_LABEL, TypographyRole.CAPTION.size)
        w2, _ = measure_text(CODE_COPIED_LABEL, TypographyRole.CAPTION.size)
        w = max(w1, w2)
        if TypographyRole.CAPTION.weight >= 600:
            w += 1
        return w + CODE_COPY_PADDING_H * 2

    def header_required_width(self) -> int:
        title_w, _ = measure_text(self.title, TypographyRole.BODY.size)
        if self.title != "":
            title_w += 1
        width = self.badge_width() + CODE_HEADER_GAP + title_w
        if self.meta != "":
            meta_w, _ = measure_text(self.meta, TypographyRole.CAPTION.size)
            width += CODE_HEADER_GAP + meta_w
        width += CODE_HEADER_GAP + self.copy_width()
        return width

    def preferred_size(self):
        inset = self.content_inset()
        content_width = max(CODE_MIN_CONTENT_WIDTH, self.header_required_width())
        if not self.wrap:
            content_width = max(content_width, self.natural_code_width())
        else:
            content_width = max(content_width, CODE_PREFERRED_WIDTH)
        rows = self.line_count()
        if self.wrap:
            rows = 0
            text_width = self.code_text_width(content_width)
            for line in self.lines():
                rows += len(self.wrap_segments(self.expand_tabs(line), text_width))
            rows = max(1, rows)
        code_height = min(CODE_MAX_CODE_HEIGHT, max(CODE_LINE_HEIGHT, rows * CODE_LINE_HEIGHT))
        height = inset * 2 + CODE_HEADER_HEIGHT + CODE_TOP_GAP + code_height
        return content_width + inset * 2, height

    def copy_bounds(self) -> Rect:
        width, _ = self.effective_size()
        inset = self.content_inset()
        content_x = inset
        content_y = inset
        content_w = max(0, width - inset * 2)
        copy_w = self.copy_width()
        return Rect(
            content_x + content_w - copy_w,
            content_y + (CODE_HEADER_HEIGHT - CODE_COPY_HEIGHT) // 2,
            copy_w,
            CODE_COPY_HEIGHT,
        )

    def code_bounds(self) -> Rect:
        width, height = self.effective_size()
        inset = self.content_inset()
        content_x = inset
        content_y = inset
        content_w = max(0, width - inset * 2)
        content_h = max(0, height - inset * 2)
        code_y = content_y + CODE_HEADER_HEIGHT + CODE_TOP_GAP
        code_h = max(0, content_y + content_h - code_y)
        return Rect(content_x, code_y, content_w, code_h)

    def max_line_width(self) -> int:
        max_text = 0
        for line in self.lines():
            tw, _ = measure_text(self.expand_tabs(line), CODE_FONT_SIZE)
            if tw > max_text:
                max_text = tw
        return max_text

    def max_scroll_x(self) -> int:
        if self.wrap:
            return 0
        bounds = self.code_bounds()
        text_width = self.code_text_width(bounds.w)
        if text_width <= 0:
            return 0
        return max(0, self.max_line_width() - text_width)

    def set_scroll_x(self, x: int) -> None:
        if self.wrap:
            self.scroll_x = 0
            return
        self.scroll_x = clamp_int(int(x), 0, self.max_scroll_x())

    def scroll_by(self, dx: int) -> None:
        self.set_scroll_x(self.scroll_x + dx)

    def effective_scroll_x(self) -> int:
        if self.wrap:
            return 0
        return clamp_int(self.scroll_x, 0, self.max_scroll_x())

    def stripe_color(self, mode: ThemeMode):
        if mode == ThemeMode.DARK:
            return with_alpha(CODE_STRIPE_DARK_RGB, CODE_STRIPE_DARK_ALPHA)
        return with_alpha(CODE_STRIPE_LIGHT_RGB, CODE_STRIPE_LIGHT_ALPHA)

    def gutter_line_color(self, mode: ThemeMode):
        if mode == ThemeMode.DARK:
            return with_alpha(CODE_GUTTER_LINE_DARK, CODE_GUTTER_LINE_ALPHA)
        return with_alpha(CODE_GUTTER_LINE_LIGHT, CODE_GUTTER_LINE_ALPHA)

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            width, height = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, width, height)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint(layer)
        if self.disabled:
            dst.composite_layer(self.rect.x, self.rect.y, layer, DISABLED_ALPHA)
        else:
            dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint(self, layer: Canvas) -> None:
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        mode = theme.theme_mode
        radius = float(self.effective_radius(RadiusShape.PANEL))
        shape = Rect(0, 0, self.rect.w, self.rect.h).inset(CARD_CHROME)

        if self.effective_container_mode() == ContainerMode.ON and shape.w > 0 and shape.h > 0:
            paint_shadows(layer, shape, radius, shadows(mode))
            paint_glass_surface(
                layer,
                shape,
                radius,
                theme,
                style,
                palette.color(ColorRole.SURFACE),
                palette.color(ColorRole.MIST),
                palette.color(ColorRole.PEACH),
                style.fill_opacity,
                True,
            )

        inset = self.content_inset()
        content_x = inset
        content_y = inset
        content_w = max(0, self.rect.w - inset * 2)
        content_h = max(0, self.rect.h - inset * 2)
        if content_w <= 0 or content_h <= 0:
            return

        badge_w = self.badge_width()
        badge_rect = Rect(
            content_x,
            content_y + (CODE_HEADER_HEIGHT - CODE_BADGE_HEIGHT) // 2,
            badge_w,
            CODE_BADGE_HEIGHT,
        )
        badge_radius = float(self.effective_radius(RadiusShape.MICRO))
        paint_glass_surface(
            layer,
            badge_rect,
            badge_radius,
            theme,
            style,
            palette.color(ColorRole.SURFACE),
            palette.color(ColorRole.MIST),
            palette.color(ColorRole.PEACH),
            style.fill_opacity,
            True,
        )
        badge_label = self.language if self.language != "" else CODE_DEFAULT_LANGUAGE
        badge_fitted = fit_text_width(
            badge_label,
            TypographyRole.CAPTION.size,
            max(0, badge_rect.w - CODE_BADGE_PADDING_H * 2),
        )
        draw_text_centered(
            layer,
            badge_fitted,
            TypographyRole.CAPTION.size,
            palette.color(ColorRole.TEXT),
            badge_rect,
            TypographyRole.CAPTION.weight >= 600,
        )

        copy_rect = self.copy_bounds()
        self._paint_copy_button(layer, copy_rect, style, palette, theme)

        right_limit = copy_rect.x - CODE_HEADER_GAP
        cursor_x = badge_rect.x + badge_rect.w + CODE_HEADER_GAP
        meta_w = 0
        if self.meta != "":
            meta_w, _ = measure_text(self.meta, TypographyRole.CAPTION.size)
        title_available = max(0, right_limit - cursor_x)
        if self.meta != "":
            title_available = max(0, title_available - meta_w - CODE_HEADER_GAP)
        if self.title != "" and title_available > 0:
            title = fit_text_width(self.title, TypographyRole.BODY.size, title_available)
            if title != "":
                draw_text_left(
                    layer,
                    title,
                    TypographyRole.BODY.size,
                    palette.color(ColorRole.TEXT),
                    cursor_x,
                    Rect(content_x, content_y, right_limit - content_x, CODE_HEADER_HEIGHT),
                    True,
                )
                tw, _ = measure_text(title, TypographyRole.BODY.size)
                tw += 1
                if tw > title_available:
                    tw = title_available
                cursor_x += tw
                if self.meta != "":
                    cursor_x += CODE_HEADER_GAP
        if self.meta != "" and cursor_x < right_limit:
            meta = fit_text_width(self.meta, TypographyRole.CAPTION.size, right_limit - cursor_x)
            if meta != "":
                draw_text_left(
                    layer,
                    meta,
                    TypographyRole.CAPTION.size,
                    palette.color(ColorRole.MUTED),
                    cursor_x,
                    Rect(content_x, content_y, right_limit - content_x, CODE_HEADER_HEIGHT),
                    False,
                )

        code_y = content_y + CODE_HEADER_HEIGHT + CODE_TOP_GAP
        code_h = max(0, content_y + content_h - code_y)
        if code_h <= 0:
            return
        self._paint_code(
            layer,
            Rect(content_x, code_y, content_w, code_h),
            palette,
            theme,
        )

    def _paint_copy_button(
        self,
        layer: Canvas,
        rect: Rect,
        style: SurfaceStyle,
        palette,
        theme: Theme,
    ) -> None:
        if rect.w <= 0 or rect.h <= 0:
            return
        radius = float(self.effective_radius(RadiusShape.MICRO))
        base = palette.color(ColorRole.SOFT)
        tint = palette.color(ColorRole.MIST)
        pair = palette.color(ColorRole.PEACH)
        text_color = palette.color(ColorRole.TEXT)
        if self.copied:
            base = palette.color(ColorRole.SUCCESS_SOFT)
            tint = palette.color(ColorRole.MINT)
            pair = palette.color(ColorRole.MINT)
            text_color = palette.color(ColorRole.SUCCESS)
        fill = style.soft_opacity if style.translucent else 1.0
        paint_glass_surface(
            layer, rect, radius, theme, style, base, tint, pair, fill, True
        )
        if self.copy_hovered and not self.disabled:
            fill_masked(
                layer,
                rect,
                radius,
                palette.color(ColorRole.MIST),
                style.hover_opacity,
            )
        label = fit_text_width(
            self.copy_label(),
            TypographyRole.CAPTION.size,
            max(0, rect.w - CODE_COPY_PADDING_H * 2),
        )
        draw_text_centered(
            layer,
            label,
            TypographyRole.CAPTION.size,
            text_color,
            rect,
            TypographyRole.CAPTION.weight >= 600,
        )
        if self.copy_focus or self.copied:
            paint_focus_ring(layer, rect, radius, palette.color(ColorRole.PRIMARY))

    def _paint_code(self, layer: Canvas, viewport: Rect, palette, theme: Theme) -> None:
        if viewport.w <= 0 or viewport.h <= 0:
            return
        mode = theme.theme_mode
        code_layer = Canvas(viewport.w, viewport.h)

        gutter = self.gutter_width() if self.line_numbers else 0
        code_start_x = gutter + CODE_HORIZONTAL_PADDING
        text_width = self.code_text_width(viewport.w)
        scroll_x = self.effective_scroll_x()
        stripe = self.stripe_color(mode)
        gutter_line = self.gutter_line_color(mode)
        code_color = palette.color(ColorRole.TEXT)
        muted_color = palette.color(ColorRole.MUTED)

        glyph_h = 7 * text_scale(CODE_FONT_SIZE)
        text_offset_y = max(0, (CODE_LINE_HEIGHT - glyph_h) // 2)

        text_w = max(0, viewport.w - code_start_x)
        text_layer = Canvas(max(1, text_w), viewport.h)

        row_index = 0
        for index, source in enumerate(self.lines()):
            line_top = row_index * CODE_LINE_HEIGHT
            if line_top >= viewport.h:
                break
            expanded = self.expand_tabs(source)
            if self.wrap:
                segments = self.wrap_segments(expanded, text_width)
            else:
                segments = [expanded]
            if index % 2 == 0:
                stripe_h = min(viewport.h - line_top, len(segments) * CODE_LINE_HEIGHT)
                code_layer.fill_rect(0, line_top, viewport.w, stripe_h, stripe)
            if self.line_numbers:
                number = str(index + 1)
                number_w, _ = measure_text(number, CODE_FONT_SIZE)
                number_x = max(0, gutter - CODE_GUTTER_NUMBER_PADDING - number_w)
                draw_text(
                    code_layer,
                    number,
                    CODE_FONT_SIZE,
                    muted_color,
                    number_x,
                    line_top + text_offset_y,
                    False,
                )
            for segment_index, segment in enumerate(segments):
                row_top = (row_index + segment_index) * CODE_LINE_HEIGHT
                if row_top >= viewport.h:
                    break
                if segment == "":
                    continue
                draw_text(
                    text_layer,
                    segment,
                    CODE_FONT_SIZE,
                    code_color,
                    -scroll_x,
                    row_top + text_offset_y,
                    False,
                )
            row_index += len(segments)
        if self.line_numbers and gutter > 0:
            content_height = min(
                viewport.h, max(CODE_LINE_HEIGHT, row_index * CODE_LINE_HEIGHT)
            )
            code_layer.fill_rect(gutter, 0, 1, content_height, gutter_line)
        if text_w > 0:
            code_layer.composite_layer(code_start_x, 0, text_layer)
        layer.composite_layer(viewport.x, viewport.y, code_layer)


NewCodeCard = AetherCodeCard
