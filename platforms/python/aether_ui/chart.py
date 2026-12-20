# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Data chart: AetherChart (line, area, bar and sparkline) with stdlib raster primitives.

Up to four series are drawn with palette data roles; NaN/infinite samples are missing and
break line/area traces. The root surface follows ContainerMode (OFF by default) plus local
surface / transparency / radius overrides. No solid border and no inner shadow are drawn.
"""

from __future__ import annotations

import math
from dataclasses import dataclass
from enum import IntEnum
from typing import Optional

from .color import clamp01, clamp_int, round_go, with_alpha
from .components import Component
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
    _blend,
    paint_glass_surface,
    paint_shadows,
)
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

# tokens.spacing[6] * 10 = 480: preferred chart content width.
CHART_PREFERRED_WIDTH = SPACING[6] * 10
# Web .ae-chart-plot min-height 12rem = 192px.
CHART_PLOT_HEIGHT = 192
# Web sparkline .ae-chart-plot min-height 4rem = 64px.
CHART_SPARKLINE_PLOT_HEIGHT = 64
# Web chart supports at most four series.
CHART_MAX_SERIES = 4
# tokens.spacing[3] = 16: gap between legend/title and plot frame.
CHART_FRAME_GAP = SPACING[3]
# Web sparkline frame margin-top .5rem = 8px.
CHART_SPARKLINE_FRAME_GAP = SPACING[1]
# tokens.spacing[2] = 12: legend top margin and summary top margin.
CHART_LEGEND_TOP_GAP = SPACING[2]
CHART_SUMMARY_GAP = SPACING[2]
# tokens.spacing[3] = 16: gap between legend items.
CHART_LEGEND_ITEM_GAP = SPACING[3]
# tokens.spacing[0] = 4: legend row gap and times label gap.
CHART_LEGEND_ROW_GAP = SPACING[0]
CHART_TIMES_GAP = SPACING[0]
# tokens.spacing[1] = 8: gap between axis labels and plot.
CHART_AXIS_GAP = SPACING[1]
# Legend swatch metrics.
CHART_SWATCH_WIDTH = 24
CHART_SWATCH_TEXT_GAP = 6
# Web .ae-chart .ae-area fill-opacity .12.
CHART_AREA_FILL_ALPHA = 0.12
# Web .ae-chart .ae-grid opacity .2.
CHART_GRID_ALPHA = 0.20
# Web .ae-chart .ae-base baseline strength.
CHART_BASELINE_ALPHA = 0.35
# Web .ae-chart .ae-trace stroke-width 2.5.
CHART_SERIES_STROKE = 2.5
# Horizontal inset for line/area coordinates inside the plot.
CHART_LINE_PAD_X = 12
# Web .ae-chart .ae-bar max group width.
CHART_BAR_MAX_GROUP = 90
# Web .ae-chart .ae-grid dash pattern 3 4.
CHART_GRID_DASH_ON = 3
CHART_GRID_DASH_OFF = 4
# Hidden legend text/swatch alpha.
CHART_HIDDEN_ALPHA = 0.4

# Sentinel missing sample; NaN and infinite values are treated as missing.
CHART_MISSING = float("nan")
CHART_SERIES_NAME_MISSING = "NO DATA"


class ChartType(IntEnum):
    """Chart plot family."""

    LINE = 0
    AREA = 1
    BAR = 2
    SPARKLINE = 3

    @property
    def key(self) -> str:
        return ("line", "area", "bar", "sparkline")[int(self)]

    @classmethod
    def from_key(cls, key: str) -> "ChartType":
        return chart_type_from_key(key)


ChartLine = ChartType.LINE
ChartArea = ChartType.AREA
ChartBar = ChartType.BAR
ChartSparkline = ChartType.SPARKLINE


def chart_type_from_key(key: str) -> ChartType:
    folded = str(key).strip().lower()
    if folded == "area":
        return ChartType.AREA
    if folded == "bar":
        return ChartType.BAR
    if folded == "sparkline":
        return ChartType.SPARKLINE
    return ChartType.LINE


def chart_value_missing(value: float) -> bool:
    """Return True when a sample must be treated as missing (NaN / Inf)."""
    try:
        return math.isnan(value) or math.isinf(value)
    except TypeError:
        return True


ChartMissing = CHART_MISSING
ChartValueMissing = chart_value_missing


@dataclass
class ChartSeries:
    """One named data series aligned with Labels by index."""

    name: str
    values: list


@dataclass
class _ChartLegendItem:
    index: int
    x: int
    y: int
    name: str
    hidden: bool
    swatch_w: int
    text_x: int


def _format_chart_number(value: float) -> str:
    if value == 0:
        return "0"
    if abs(value) < 1e15 and value == math.trunc(value):
        return "%d" % int(value)
    return format(value, ".4g")


def _chart_blend_pixel(dst: Canvas, clip: Rect, x: int, y: int, color) -> None:
    if dst is None or color.a == 0:
        return
    if x < clip.x or x >= clip.x + clip.w or y < clip.y or y >= clip.y + clip.h:
        return
    if x < 0 or x >= dst.width or y < 0 or y >= dst.height:
        return
    _blend(dst.data, (y * dst.width + x) * 4, color.r, color.g, color.b, clamp01(color.a / 255.0))


def _chart_blend_disc(
    dst: Canvas,
    clip: Rect,
    cx: float,
    cy: float,
    radius: float,
    color,
) -> None:
    if dst is None or color.a == 0 or radius <= 0:
        return
    min_x = int(math.floor(cx - radius - 0.5))
    max_x = int(math.ceil(cx + radius + 0.5))
    min_y = int(math.floor(cy - radius - 0.5))
    max_y = int(math.ceil(cy + radius + 0.5))
    base_alpha = color.a / 255.0
    for y in range(min_y, max_y + 1):
        dy = y + 0.5 - cy
        for x in range(min_x, max_x + 1):
            dx = x + 0.5 - cx
            cov = clamp01(radius + 0.5 - math.hypot(dx, dy))
            if cov <= 0:
                continue
            if x < clip.x or x >= clip.x + clip.w or y < clip.y or y >= clip.y + clip.h:
                continue
            if x < 0 or x >= dst.width or y < 0 or y >= dst.height:
                continue
            _blend(
                dst.data,
                (y * dst.width + x) * 4,
                color.r,
                color.g,
                color.b,
                base_alpha * cov,
            )


def _chart_dash_on(distance: float, dash) -> bool:
    if not dash:
        return True
    cycle = sum(dash)
    if cycle <= 0:
        return True
    pos = math.fmod(distance, float(cycle))
    for index, value in enumerate(dash):
        if pos < float(value):
            return index % 2 == 0
        pos -= float(value)
    return False


def _chart_stroke_polyline(
    dst: Canvas,
    clip: Rect,
    points,
    color,
    thickness: float,
    dash,
) -> None:
    if not points or thickness <= 0 or color.a == 0:
        return
    radius = thickness / 2.0
    if len(points) == 1:
        _chart_blend_disc(dst, clip, points[0][0], points[0][1], radius, color)
        return
    distance = 0.0
    for index in range(len(points) - 1):
        x0, y0 = points[index]
        x1, y1 = points[index + 1]
        length = math.hypot(x1 - x0, y1 - y0)
        if length <= 0:
            continue
        steps = max(1, int(math.ceil(length * 1.5)))
        for step in range(steps + 1):
            t = float(step) / float(steps)
            d = distance + t * length
            if not _chart_dash_on(d, dash):
                continue
            _chart_blend_disc(dst, clip, x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, radius, color)
        distance += length


def _chart_fill_rect_f(
    dst: Canvas,
    clip: Rect,
    x0: float,
    y0: float,
    x1: float,
    y1: float,
    color,
) -> None:
    if x1 < x0:
        x0, x1 = x1, x0
    if y1 < y0:
        y0, y1 = y1, y0
    min_x = int(math.floor(x0))
    max_x = int(math.ceil(x1)) - 1
    min_y = int(math.floor(y0))
    max_y = int(math.ceil(y1)) - 1
    for y in range(min_y, max_y + 1):
        if y + 0.5 < y0 or y + 0.5 > y1:
            continue
        for x in range(min_x, max_x + 1):
            if x + 0.5 < x0 or x + 0.5 > x1:
                continue
            _chart_blend_pixel(dst, clip, x, y, color)


def _chart_fill_trapezoid(
    dst: Canvas,
    clip: Rect,
    x0: float,
    y0: float,
    x1: float,
    y1: float,
    base_y: float,
    color,
) -> None:
    if x1 < x0:
        x0, x1 = x1, x0
        y0, y1 = y1, y0
    if x1 == x0:
        top = min(y0, base_y)
        bottom = max(y0, base_y)
        _chart_fill_rect_f(dst, clip, x0, top, x0 + 1, bottom, color)
        return
    start_x = int(math.floor(x0))
    end_x = int(math.ceil(x1))
    for x in range(start_x, end_x + 1):
        center = x + 0.5
        if center < x0 or center > x1:
            continue
        t = clamp01((center - x0) / (x1 - x0))
        py = y0 + (y1 - y0) * t
        top = min(py, base_y)
        bottom = max(py, base_y)
        for y in range(int(math.floor(top)), int(math.ceil(bottom)) + 1):
            yc = y + 0.5
            if yc < top or yc > bottom:
                continue
            _chart_blend_pixel(dst, clip, x, y, color)


class AetherChart(Component):
    """Line/area/bar/sparkline chart with labels, legend, grid, axes and summary."""

    def __init__(self, theme: Optional[Theme] = None, chart_type: ChartType = ChartType.LINE):
        super().__init__(theme)
        self.chart_type = (
            chart_type if isinstance(chart_type, ChartType) else ChartType(int(chart_type))
        )
        self.title = "TREND"
        self.unit = ""
        self.labels = []
        self.series = []
        self.hidden = []
        self.selected_index = -1
        self.rect = Rect(0, 0, 0, 0)

    def set_labels(self, labels) -> None:
        self.labels = list(labels)

    def series_count(self) -> int:
        return len(self.series)

    def ensure_hidden(self) -> None:
        while len(self.hidden) < len(self.series):
            self.hidden.append(False)
        if len(self.hidden) > len(self.series):
            self.hidden = self.hidden[: len(self.series)]

    @staticmethod
    def _coerce_values(values, extra) -> list:
        if extra:
            seq = []
            if values is not None:
                if isinstance(values, (list, tuple)):
                    seq.extend(values)
                else:
                    seq.append(values)
            seq.extend(extra)
            return seq
        if values is None:
            return []
        if isinstance(values, (list, tuple)):
            return list(values)
        return [values]

    @staticmethod
    def _to_float(value) -> float:
        if value is None:
            return float("nan")
        try:
            return float(value)
        except (TypeError, ValueError):
            return float("nan")

    def add_series(self, name: str, values=None, *extra) -> int:
        """Append a series when name is non-empty/unique, <4 series and values match labels."""
        if len(self.series) >= CHART_MAX_SERIES or str(name).strip() == "":
            return -1
        for existing in self.series:
            if existing.name == name:
                return -1
        coerced = self._coerce_values(values, extra)
        if len(coerced) != len(self.labels):
            return -1
        self.series.append(ChartSeries(name, [self._to_float(v) for v in coerced]))
        self.ensure_hidden()
        self.hidden[len(self.series) - 1] = False
        return len(self.series) - 1

    def set_series_values(self, index: int, values=None, *extra) -> bool:
        if index < 0 or index >= len(self.series):
            return False
        coerced = self._coerce_values(values, extra)
        if len(coerced) != len(self.labels):
            return False
        self.series[index].values = [self._to_float(v) for v in coerced]
        return True

    def value_at(self, series: int, label: int):
        if (
            series < 0
            or series >= len(self.series)
            or label < 0
            or label >= len(self.labels)
        ):
            return 0.0, False
        values = self.series[series].values
        if label >= len(values):
            return 0.0, False
        value = values[label]
        if chart_value_missing(value):
            return 0.0, False
        return float(value), True

    def is_series_hidden(self, index: int) -> bool:
        if index < 0 or index >= len(self.series):
            return False
        if index >= len(self.hidden):
            return False
        return bool(self.hidden[index])

    def set_series_hidden(self, index: int, hidden: bool) -> bool:
        if index < 0 or index >= len(self.series):
            return False
        self.ensure_hidden()
        if hidden:
            any_visible = any(
                not self.hidden[i] for i in range(len(self.series)) if i != index
            )
            if not any_visible:
                return False
        self.hidden[index] = bool(hidden)
        return True

    def toggle_series(self, index: int) -> bool:
        if index < 0 or index >= len(self.series):
            return False
        return self.set_series_hidden(index, not self.is_series_hidden(index))

    def visible_series(self):
        return [i for i in range(len(self.series)) if not self.is_series_hidden(i)]

    def series_color(self, index: int):
        roles = (
            ColorRole.DATA_BLUE,
            ColorRole.DATA_ROSE,
            ColorRole.DATA_TEAL,
            ColorRole.DATA_SLATE,
        )
        if index < 0:
            index = 0
        return self.color(roles[index % len(roles)])

    @staticmethod
    def series_dash(index: int):
        if index == 1:
            return [9, 5]
        if index == 2:
            return [2, 5]
        if index == 3:
            return [10, 4, 2, 4]
        return None

    def effective_selected_index(self) -> int:
        n = len(self.labels)
        if n == 0:
            return -1
        if self.selected_index < 0 or self.selected_index >= n:
            return n - 1
        return self.selected_index

    def set_selected_index(self, index: int) -> None:
        if len(self.labels) == 0:
            self.selected_index = -1
            return
        if index < 0:
            self.selected_index = -1
            return
        self.selected_index = clamp_int(int(index), 0, len(self.labels) - 1)

    def selected_label(self) -> str:
        index = self.effective_selected_index()
        if index < 0:
            return ""
        return self.labels[index]

    def has_visible_data(self) -> bool:
        n = len(self.labels)
        if n == 0:
            return False
        for series_index in self.visible_series():
            for i in range(n):
                _, ok = self.value_at(series_index, i)
                if ok:
                    return True
        return False

    def summary_text(self) -> str:
        index = self.effective_selected_index()
        if index < 0 or not self.has_visible_data():
            return CHART_SERIES_NAME_MISSING
        parts = [self.labels[index]]
        for series_index in self.visible_series():
            series = self.series[series_index]
            name = series.name if series.name != "" else "SERIES " + str(series_index + 1)
            value, ok = self.value_at(series_index, index)
            if ok:
                parts.append(name + ": " + _format_chart_number(value) + self.unit)
            else:
                parts.append(name + ": MISSING")
        return " / ".join(parts)

    def content_inset(self) -> int:
        return CARD_CHROME + self.theme.density.card_padding

    def chart_title(self) -> str:
        if self.title == "":
            return ""
        if self.unit != "":
            return self.title + " / " + self.unit
        return self.title

    def legend_items(self, width: int):
        if len(self.series) < 2 or width <= 0:
            return [], 0
        row_h = TypographyRole.CAPTION.line_height
        x = 0
        y = 0
        items = []
        for index, series in enumerate(self.series):
            name = series.name if series.name != "" else "SERIES " + str(index + 1)
            tw, _ = measure_text(name, TypographyRole.CAPTION.size)
            item_w = CHART_SWATCH_WIDTH + CHART_SWATCH_TEXT_GAP + tw
            if x > 0 and x + item_w > width:
                x = 0
                y += row_h + CHART_LEGEND_ROW_GAP
            items.append(
                _ChartLegendItem(
                    index=index,
                    x=x,
                    y=y,
                    name=name,
                    hidden=self.is_series_hidden(index),
                    swatch_w=CHART_SWATCH_WIDTH,
                    text_x=x + CHART_SWATCH_WIDTH + CHART_SWATCH_TEXT_GAP,
                )
            )
            x += item_w + CHART_LEGEND_ITEM_GAP
        return items, y + row_h

    def preferred_size(self):
        inset = self.content_inset()
        content_width = CHART_PREFERRED_WIDTH
        title = self.chart_title()
        if title != "":
            tw, _ = measure_text(title, TypographyRole.BODY.size)
            if tw + 1 > content_width:
                content_width = tw + 1
        total_height = 0
        if title != "":
            total_height += TypographyRole.BODY.line_height
        _, legend_h = self.legend_items(content_width)
        if legend_h > 0:
            total_height += CHART_LEGEND_TOP_GAP + legend_h
        frame_gap = CHART_FRAME_GAP
        plot_h = CHART_PLOT_HEIGHT
        if self.chart_type == ChartType.SPARKLINE:
            frame_gap = CHART_SPARKLINE_FRAME_GAP
            plot_h = CHART_SPARKLINE_PLOT_HEIGHT
        total_height += frame_gap + plot_h
        if self.chart_type != ChartType.SPARKLINE:
            total_height += CHART_TIMES_GAP + TypographyRole.CAPTION.line_height
        total_height += CHART_SUMMARY_GAP + TypographyRole.CONTROL.line_height
        return content_width + inset * 2, total_height + inset * 2

    def effective_size(self):
        if self.rect.w <= 0 or self.rect.h <= 0:
            return self.preferred_size()
        return self.rect.w, self.rect.h

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            width, height = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, width, height)
        self.ensure_hidden()
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint(layer)
        dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint(self, layer: Canvas) -> None:
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        radius = float(self.effective_radius(RadiusShape.PANEL))
        shape = Rect(0, 0, self.rect.w, self.rect.h).inset(CARD_CHROME)

        if (
            self.effective_container_mode() == ContainerMode.ON
            and shape.w > 0
            and shape.h > 0
        ):
            paint_shadows(layer, shape, radius, shadows(theme.theme_mode))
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
        content = Rect(
            inset,
            inset,
            max(0, self.rect.w - inset * 2),
            max(0, self.rect.h - inset * 2),
        )
        if content.w <= 0 or content.h <= 0:
            return
        clip = Rect(0, 0, layer.width, layer.height)

        y = content.y
        title = self.chart_title()
        if title != "":
            fitted = fit_text_width(title, TypographyRole.BODY.size, content.w)
            if fitted != "":
                draw_text_left(
                    layer,
                    fitted,
                    TypographyRole.BODY.size,
                    palette.color(ColorRole.TEXT),
                    content.x,
                    Rect(content.x, y, content.w, TypographyRole.BODY.line_height),
                    True,
                )
            y += TypographyRole.BODY.line_height

        items, legend_h = self.legend_items(content.w)
        if legend_h > 0:
            y += CHART_LEGEND_TOP_GAP
            for item in items:
                self._draw_legend_item(layer, content, item, y, palette)
            y += legend_h

        spark = self.chart_type == ChartType.SPARKLINE
        visible = self.visible_series()
        n = len(self.labels)
        min_v, max_v, has_data = self._compute_scale(visible, n)
        if has_data and (not spark or min_v == max_v):
            min_v = min(0.0, min_v)
            max_v = max(0.0, max_v)
            if min_v == max_v:
                max_v = min_v + 1.0
        min_label = mid_label = max_label = ""
        if has_data:
            min_label = _format_chart_number(min_v)
            mid_label = _format_chart_number((min_v + max_v) / 2.0)
            max_label = _format_chart_number(max_v)

        axis_width = 0
        if not spark and has_data:
            for label in (max_label, mid_label, min_label):
                tw, _ = measure_text(label, TypographyRole.CAPTION.size)
                if tw > axis_width:
                    axis_width = tw
            if axis_width > 0:
                axis_width += CHART_AXIS_GAP

        frame_gap = CHART_SPARKLINE_FRAME_GAP if spark else CHART_FRAME_GAP
        desired_plot_h = (
            CHART_SPARKLINE_PLOT_HEIGHT if spark else CHART_PLOT_HEIGHT
        )
        y += frame_gap

        times_h = 0 if spark else CHART_TIMES_GAP + TypographyRole.CAPTION.line_height
        summary_h = TypographyRole.CONTROL.line_height
        reserved_below = times_h + CHART_SUMMARY_GAP + summary_h
        available = content.y + content.h - y - reserved_below
        plot_h = desired_plot_h
        if available < plot_h:
            plot_h = max(0, available)
        plot = Rect(
            content.x + axis_width,
            y,
            max(0, content.w - axis_width),
            plot_h,
        )

        if not spark and has_data and plot.w > 0 and plot.h > 0:
            self._draw_axis(layer, content, plot, max_label, mid_label, min_label, palette)
        if has_data and plot.w > 0 and plot.h > 0:
            self._draw_plot(layer, clip, plot, visible, n, min_v, max_v, palette)
        elif plot.w > 0 and plot.h > 0 and plot.h >= TypographyRole.CONTROL.line_height:
            draw_text_centered(
                layer,
                CHART_SERIES_NAME_MISSING,
                TypographyRole.CONTROL.size,
                palette.color(ColorRole.MUTED),
                Rect(plot.x, plot.y, plot.w, plot.h),
                False,
            )
        if not spark and has_data and n > 0 and plot.w > 0 and plot.h > 0:
            self._draw_times(layer, content, plot, n, palette)

        summary_y = y + plot_h + times_h + CHART_SUMMARY_GAP
        summary = self.summary_text()
        summary_color = palette.color(ColorRole.TEXT)
        if summary == CHART_SERIES_NAME_MISSING:
            summary_color = palette.color(ColorRole.MUTED)
        fitted = fit_text_width(summary, TypographyRole.CONTROL.size, content.w)
        if fitted != "" and summary_y + summary_h <= content.y + content.h:
            draw_text_left(
                layer,
                fitted,
                TypographyRole.CONTROL.size,
                summary_color,
                content.x,
                Rect(content.x, summary_y, content.w, summary_h),
                False,
            )

    def _compute_scale(self, visible, n: int):
        if n == 0:
            return 0.0, 0.0, False
        min_v = math.inf
        max_v = -math.inf
        ok = False
        for series_index in visible:
            for i in range(n):
                value, valid = self.value_at(series_index, i)
                if not valid:
                    continue
                if value < min_v:
                    min_v = value
                if value > max_v:
                    max_v = value
                ok = True
        if not ok:
            return 0.0, 0.0, False
        return min_v, max_v, True

    def _draw_legend_item(
        self,
        layer: Canvas,
        content: Rect,
        item: _ChartLegendItem,
        legend_y: int,
        palette,
    ) -> None:
        row_h = TypographyRole.CAPTION.line_height
        item_top = legend_y + item.y
        clip = Rect(content.x, content.y, content.w, content.h)
        alpha = CHART_HIDDEN_ALPHA if item.hidden else 1.0
        series_color = with_alpha(self.series_color(item.index), alpha)
        cy = float(item_top) + float(row_h) / 2.0
        sx = float(content.x + item.x)
        ex = sx + float(item.swatch_w)
        _chart_stroke_polyline(
            layer,
            clip,
            [(sx, cy), (ex, cy)],
            series_color,
            2.0,
            self.series_dash(item.index),
        )

        text_color = palette.color(ColorRole.TEXT)
        if item.hidden:
            text_color = with_alpha(palette.color(ColorRole.MUTED), 0.6)
        tw, _ = measure_text(item.name, TypographyRole.CAPTION.size)
        text_x = content.x + item.text_x
        max_text_w = max(0, content.x + content.w - text_x)
        name = fit_text_width(item.name, TypographyRole.CAPTION.size, max_text_w)
        if name != "":
            draw_text_left(
                layer,
                name,
                TypographyRole.CAPTION.size,
                text_color,
                text_x,
                Rect(text_x, item_top, max_text_w, row_h),
                False,
            )
        if item.hidden and name != "":
            strike_y = float(item_top) + float(row_h) / 2.0
            _chart_stroke_polyline(
                layer,
                clip,
                [
                    (float(text_x), strike_y),
                    (float(text_x + min(tw, max_text_w)), strike_y),
                ],
                with_alpha(palette.color(ColorRole.MUTED), 0.65),
                1.0,
                None,
            )

    def _draw_times(self, layer: Canvas, content: Rect, plot: Rect, n: int, palette) -> None:
        if n <= 0 or plot.w <= 0:
            return
        size = TypographyRole.CAPTION.size
        color = palette.color(ColorRole.MUTED)
        line_h = TypographyRole.CAPTION.line_height
        y = plot.y + plot.h + CHART_TIMES_GAP
        if y + line_h > content.y + content.h:
            return
        max_w = plot.w if n == 1 else max(1, plot.w // 2)
        first = fit_text_width(self.labels[0], size, max_w)
        if first != "":
            draw_text_left(
                layer,
                first,
                size,
                color,
                plot.x,
                Rect(plot.x, y, max_w, line_h),
                False,
            )
        if n < 2:
            return
        last = fit_text_width(self.labels[n - 1], size, max_w)
        if last == "":
            return
        lw, _ = measure_text(last, size)
        x = plot.x + plot.w - lw
        if x < plot.x:
            x = plot.x
        if x + lw > content.x + content.w:
            x = max(content.x, content.x + content.w - lw)
        draw_text_left(layer, last, size, color, x, Rect(x, y, lw, line_h), False)

    def _draw_axis(
        self,
        layer: Canvas,
        content: Rect,
        plot: Rect,
        max_label: str,
        mid_label: str,
        min_label: str,
        palette,
    ) -> None:
        size = TypographyRole.CAPTION.size
        color = palette.color(ColorRole.MUTED)
        glyph_h = 7 * text_scale(size)
        right = plot.x - CHART_AXIS_GAP

        def draw_right(text: str, y: int) -> None:
            tw, _ = measure_text(text, size)
            x = right - tw
            if x < content.x:
                x = content.x
            draw_text(layer, text, size, color, x, y, False)

        draw_right(max_label, plot.y)
        draw_right(mid_label, plot.y + int((plot.h - glyph_h) / 2))
        draw_right(min_label, plot.y + plot.h - glyph_h)

    def _draw_plot(
        self,
        layer: Canvas,
        clip: Rect,
        plot: Rect,
        visible,
        n: int,
        min_v: float,
        max_v: float,
        palette,
    ) -> None:
        if n <= 0 or plot.w <= 0 or plot.h <= 0 or max_v <= min_v:
            return
        span = max_v - min_v

        def y_for(value: float) -> float:
            t = (value - min_v) / span
            return float(plot.y) + float(plot.h) - t * float(plot.h)

        def x_for(index: int) -> float:
            if self.chart_type == ChartType.BAR:
                return float(plot.x) + (float(index) + 0.5) * float(plot.w) / float(n)
            if n == 1:
                return float(plot.x) + float(plot.w) / 2.0
            pad = 0.0
            if plot.w > CHART_LINE_PAD_X * 4:
                pad = float(CHART_LINE_PAD_X)
            usable = float(plot.w) - 2.0 * pad
            return float(plot.x) + pad + usable * float(index) / float(n - 1)

        if self.chart_type != ChartType.SPARKLINE:
            grid_color = with_alpha(palette.color(ColorRole.MUTED), CHART_GRID_ALPHA)
            grid_ys = (plot.y, plot.y + plot.h // 2, plot.y + plot.h - 1)
            for gy in grid_ys:
                self._draw_dashed_row(layer, plot, gy, grid_color)
            if min_v < 0 < max_v:
                base_color = with_alpha(
                    palette.color(ColorRole.MUTED), CHART_BASELINE_ALPHA
                )
                by = clamp_int(round_go(y_for(0.0)), plot.y, plot.y + plot.h - 1)
                for x in range(plot.x, plot.x + plot.w):
                    _chart_blend_pixel(layer, plot, x, by, base_color)

        if self.chart_type == ChartType.BAR:
            self._draw_bars(layer, plot, visible, n, y_for, x_for)
            return

        zero_y = y_for(0.0)
        for series_index in visible:
            color = self.series_color(series_index)
            dash = self.series_dash(series_index)
            segments = []

            def flush(segments=segments, color=color, dash=dash) -> None:
                if not segments:
                    return
                if len(segments) == 1:
                    _chart_blend_disc(
                        layer, plot, segments[0][0], segments[0][1], 2.5, color
                    )
                else:
                    if self.chart_type == ChartType.AREA:
                        area_color = with_alpha(color, CHART_AREA_FILL_ALPHA)
                        for i in range(len(segments) - 1):
                            _chart_fill_trapezoid(
                                layer,
                                plot,
                                segments[i][0],
                                segments[i][1],
                                segments[i + 1][0],
                                segments[i + 1][1],
                                zero_y,
                                area_color,
                            )
                    _chart_stroke_polyline(
                        layer,
                        plot,
                        segments,
                        color,
                        CHART_SERIES_STROKE,
                        dash,
                    )
                segments.clear()

            for i in range(n):
                value, ok = self.value_at(series_index, i)
                if not ok:
                    flush()
                    continue
                segments.append((x_for(i), y_for(value)))
            flush()

    def _draw_bars(self, layer: Canvas, plot: Rect, visible, n: int, y_for, x_for) -> None:
        if not visible or n == 0:
            return
        zero_y = y_for(0.0)
        group_width = min(CHART_BAR_MAX_GROUP, float(plot.w) / float(n))
        bar_width = group_width / float(max(1, len(visible)))
        for lane, series_index in enumerate(visible):
            color = self.series_color(series_index)
            for i in range(n):
                value, ok = self.value_at(series_index, i)
                if not ok:
                    continue
                px = x_for(i)
                py = y_for(value)
                left = px - group_width / 2.0 + bar_width * float(lane) + bar_width * 0.08
                w = bar_width * 0.84
                if w < 1:
                    w = 1
                top = min(zero_y, py)
                bottom = max(zero_y, py)
                if bottom - top < 1:
                    bottom = top + 1
                _chart_fill_rect_f(layer, plot, left, top, left + w, bottom, color)

    @staticmethod
    def _draw_dashed_row(layer: Canvas, clip: Rect, y: int, color) -> None:
        if y < clip.y or y >= clip.y + clip.h:
            return
        period = CHART_GRID_DASH_ON + CHART_GRID_DASH_OFF
        for x in range(clip.x, clip.x + clip.w):
            if (x - clip.x) % period < CHART_GRID_DASH_ON:
                _chart_blend_pixel(layer, clip, x, y, color)


NewChart = AetherChart
