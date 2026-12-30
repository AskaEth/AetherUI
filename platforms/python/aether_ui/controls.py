# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Interactive control subset: checkbox, radio/group, slider, progress, alert and tabs.

Every control embeds Component, so local surface/transparency/radius/container overrides win
over the theme. States are host-driven fields; helper methods only perform deterministic
state transitions (no event loop). No solid border and no inner shadow are drawn.
"""

from __future__ import annotations

from typing import Optional

from .color import clamp01, mix, round_go, with_alpha
from .components import DISABLED_ALPHA, Component, _scale_rect_around_center
from .font import draw_text_centered, draw_text_left, fit_text_width, measure_text, trim_text
from .render import (
    CONTROL_CHROME,
    Canvas,
    Rect,
    fill_masked,
    focus_highlight_color,
    paint_capsule_line,
    paint_circle,
    paint_focus_ring,
    paint_glass_surface,
    paint_highlight,
    paint_soft_shadow,
)
from .surface import SurfaceStyle
from .theme import Theme
from .tokens import (
    SPACING,
    AlertTone,
    ColorRole,
    ContainerMode,
    Orientation,
    RadiusMode,
    RadiusShape,
    ShadowSpec,
    ThemeMode,
    TypographyRole,
    action_ink,
    shadow_directional,
    shadows,
    track_ink,
)

# Web .ae-check / .ae-radio 20 px control size.
CHECKBOX_BOX_SIZE = 20
# tokens.spacing[1] = 8 / SPACING[1]: gap between control box and label.
CHECKBOX_LABEL_GAP = SPACING[1]
# Web .ae-check check stroke reference.
CHECKBOX_CHECK_STROKE = 2.2
# Web .ae-check indeterminate dash width.
CHECKBOX_INDETERMINATE_WIDTH = 10.0

# Web .ae-radio 20 px control.
RADIO_BOX_SIZE = 20
# Web .ae-radio inner dot 8 px.
RADIO_DOT_SIZE = 8.0
# tokens.spacing[1] / SPACING[1]: gap between control and label.
RADIO_LABEL_GAP = SPACING[1]

# Web .ae-range track height 6 px.
SLIDER_TRACK_HEIGHT = 6
# Web .ae-range thumb width 14 px / height 18 px.
SLIDER_THUMB_WIDTH = 14
SLIDER_THUMB_HEIGHT = 18
# Web .ae-range active thumb scale 1.1.
SLIDER_PRESS_THUMB_SCALE = 1.1
# SPACING[6] * 5 = 48 * 5 = 240: default preferred width.
SLIDER_PREFERRED_WIDTH = SPACING[6] * 5
# PageUp / PageDown step multiplier over the base step.
SLIDER_PAGE_STEP_FACTOR = 10.0

# Web .ae-progress height 8 px.
PROGRESS_BAR_HEIGHT = 8
# SPACING[6] * 5 = 240: default preferred width.
PROGRESS_PREFERRED_WIDTH = SPACING[6] * 5

# SPACING[6] = 48: minimum banner height.
ALERT_MIN_HEIGHT = SPACING[6]
# SPACING[2] = 12: vertical padding / gap between status dot and text.
ALERT_PADDING_V = SPACING[2]
# SPACING[3] = 16: horizontal padding.
ALERT_PADDING_H = SPACING[3]
ALERT_CONTENT_GAP = SPACING[2]
# SPACING[1] = 8: status dot diameter.
ALERT_DOT_SIZE = SPACING[1]
# SPACING[0] = 4: gap between title and message lines.
ALERT_TITLE_GAP = SPACING[0]

# tokens.spacing[0] = 4: tab list inner padding and gap between tabs.
TABS_PADDING = SPACING[0]
TABS_GAP = SPACING[0]
# tokens.spacing[2] = 12: horizontal tab padding.
TABS_HORIZONTAL_PADDING = SPACING[2]
# tokens.spacing[6] = 48: minimum tab width.
TABS_MIN_WIDTH = SPACING[6]
# Web .ae-tab::after underline width 18 / height 3 / bottom offset 2.
TABS_UNDERLINE_WIDTH = 18
TABS_UNDERLINE_HEIGHT = 3
TABS_UNDERLINE_BOTTOM = 2
# Web .ae-tab selected scale start 0.94 / underline scaleX start 0.35.
TABS_SELECTED_SCALE_START = 0.94
TABS_UNDERLINE_SCALE_START = 0.35


def _control_fill(style: SurfaceStyle, mode: ThemeMode, palette, progress: float):
    """Shared track -> action fill colour/opacity for checkbox and radio."""
    off_color = track_ink(mode)
    on_color = action_ink(mode) if style.translucent else palette.color(ColorRole.PRIMARY)
    fill_color = mix(off_color, on_color, progress)
    if style.translucent:
        off_alpha = style.track_opacity
        on_alpha = style.action_opacity
    else:
        off_alpha = 1.0
        on_alpha = 1.0
    fill_alpha = off_alpha + (on_alpha - off_alpha) * progress
    return fill_color, fill_alpha


def _state_shadow(base: ShadowSpec, hovered: bool, pressed: bool, disabled: bool) -> ShadowSpec:
    if pressed and not disabled:
        return ShadowSpec(
            base.x,
            base.y * 0.55,
            base.blur * 0.75,
            base.spread,
            base.opacity * 0.8,
            base.color,
        )
    if hovered and not disabled:
        return ShadowSpec(
            base.x,
            base.y + 1,
            base.blur + 2,
            base.spread,
            min(1.0, base.opacity * 1.4),
            base.color,
        )
    return base


class AetherCheckbox(Component):
    """Painted checkbox with label, checked/indeterminate states and helper transitions."""

    def __init__(self, theme: Optional[Theme] = None, label: str = "", initially_checked: bool = False):
        super().__init__(theme)
        self.label = label
        self.checked = bool(initially_checked)
        self.indeterminate = False
        self.check_progress = 1.0 if initially_checked else 0.0
        self.hovered = False
        self.pressed = False
        self.disabled = False
        self.show_focus_ring = False
        self.rect = Rect(0, 0, 0, 0)

    def set_checked(self, value: bool) -> None:
        self.checked = bool(value)
        self.indeterminate = False
        self.check_progress = 1.0 if self.checked else 0.0

    def check(self) -> None:
        self.set_checked(True)

    def uncheck(self) -> None:
        self.set_checked(False)

    def set_indeterminate(self, value: bool) -> None:
        self.indeterminate = bool(value)
        if self.indeterminate:
            self.checked = False
            self.check_progress = 1.0
        elif self.checked:
            self.check_progress = 1.0
        else:
            self.check_progress = 0.0

    def toggle(self) -> None:
        if self.disabled:
            return
        if self.indeterminate:
            self.set_indeterminate(False)
            self.set_checked(True)
            return
        self.set_checked(not self.checked)

    def set_check_progress(self, value: float) -> None:
        self.check_progress = clamp01(value)

    def press(self) -> None:
        if self.disabled:
            return
        self.pressed = True

    def release(self) -> None:
        self.pressed = False

    def _label_width(self) -> int:
        if not self.label:
            return 0
        w, _ = measure_text(self.label, TypographyRole.CONTROL.size)
        if w > 0:
            w += 1
        return CHECKBOX_LABEL_GAP + w

    def preferred_size(self):
        width = CONTROL_CHROME * 2 + CHECKBOX_BOX_SIZE + self._label_width()
        height = max(CHECKBOX_BOX_SIZE, TypographyRole.CONTROL.line_height) + CONTROL_CHROME * 2
        return max(width, CHECKBOX_BOX_SIZE + CONTROL_CHROME * 2), height

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        if self.disabled:
            dst.composite_layer(self.rect.x, self.rect.y, layer, DISABLED_ALPHA)
        else:
            dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        mode = theme.theme_mode
        radius = float(self.effective_radius(RadiusShape.MICRO))
        progress = clamp01(self.check_progress)
        box = Rect(
            CONTROL_CHROME,
            round_go((self.rect.h - CHECKBOX_BOX_SIZE) / 2.0),
            CHECKBOX_BOX_SIZE,
            CHECKBOX_BOX_SIZE,
        )
        if box.w <= 0 or box.h <= 0:
            return
        focus_color = palette.color(ColorRole.PRIMARY)
        shadow = _state_shadow(shadows(mode)[0], self.hovered, self.pressed, self.disabled)
        paint_soft_shadow(layer, box, radius, shadow)

        fill_color, fill_alpha = _control_fill(style, mode, palette, progress)
        fill_masked(layer, box, radius, with_alpha(fill_color, fill_alpha))
        paint_highlight(layer, box, radius, theme)
        if not self.disabled and (self.hovered or self.pressed):
            overlay = style.hover_opacity
            if self.pressed:
                overlay = style.pressed_overlay_opacity
            fill_masked(layer, box, radius, palette.color(ColorRole.MIST), overlay)

        mark_color = palette.color(ColorRole.ON_PRIMARY)
        if self.checked or self.indeterminate or progress >= 0.5:
            focus_color = focus_highlight_color(fill_color, mark_color)
        center_x = box.x + CHECKBOX_BOX_SIZE / 2.0
        center_y = box.y + CHECKBOX_BOX_SIZE / 2.0
        if self.indeterminate:
            half_dash = CHECKBOX_INDETERMINATE_WIDTH / 2.0
            paint_capsule_line(
                layer,
                center_x - half_dash,
                center_y,
                center_x + half_dash,
                center_y,
                CHECKBOX_CHECK_STROKE,
                mark_color,
                1.0,
            )
        elif progress > 0.001:
            half = CHECKBOX_BOX_SIZE / 2.0
            x1 = center_x + (-0.30 * half) * progress
            y1 = center_y + (0.02 * half) * progress
            x2 = center_x + (-0.07 * half) * progress
            y2 = center_y + (0.25 * half) * progress
            x3 = center_x + (0.33 * half) * progress
            y3 = center_y + (-0.24 * half) * progress
            paint_capsule_line(layer, x1, y1, x2, y2, CHECKBOX_CHECK_STROKE, mark_color, progress)
            paint_capsule_line(layer, x2, y2, x3, y3, CHECKBOX_CHECK_STROKE, mark_color, progress)

        if self.label:
            draw_text_left(
                layer,
                self.label,
                TypographyRole.CONTROL.size,
                palette.color(ColorRole.TEXT),
                box.x + CHECKBOX_BOX_SIZE + CHECKBOX_LABEL_GAP,
                Rect(0, 0, self.rect.w, self.rect.h),
                True,
            )
        if self.show_focus_ring:
            paint_focus_ring(layer, box, radius, focus_color)


class AetherRadio(Component):
    """Painted radio button; circle in default/subtle radius, square in none."""

    def __init__(self, theme: Optional[Theme] = None, label: str = "", initially_selected: bool = False):
        super().__init__(theme)
        self.label = label
        self.selected = bool(initially_selected)
        self.selection_progress = 1.0 if initially_selected else 0.0
        self.hovered = False
        self.pressed = False
        self.disabled = False
        self.show_focus_ring = False
        self.rect = Rect(0, 0, 0, 0)
        self._group: Optional["AetherRadioGroup"] = None

    def set_selected(self, value: bool) -> None:
        value = bool(value)
        if value and self._group is not None:
            self._group.ensure_single(self)
        self.selected = value
        self.selection_progress = 1.0 if value else 0.0

    def select(self) -> None:
        if self.disabled:
            return
        self.set_selected(True)

    def set_selection_progress(self, value: float) -> None:
        self.selection_progress = clamp01(value)

    def press(self) -> None:
        if self.disabled:
            return
        self.pressed = True

    def release(self) -> None:
        self.pressed = False

    def _label_width(self) -> int:
        if not self.label:
            return 0
        w, _ = measure_text(self.label, TypographyRole.CONTROL.size)
        if w > 0:
            w += 1
        return RADIO_LABEL_GAP + w

    def preferred_size(self):
        width = CONTROL_CHROME * 2 + RADIO_BOX_SIZE + self._label_width()
        height = max(RADIO_BOX_SIZE, TypographyRole.CONTROL.line_height) + CONTROL_CHROME * 2
        return max(width, RADIO_BOX_SIZE + CONTROL_CHROME * 2), height

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        if self.disabled:
            dst.composite_layer(self.rect.x, self.rect.y, layer, DISABLED_ALPHA)
        else:
            dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _box_radius(self) -> float:
        if self.effective_radius_mode() == RadiusMode.NONE:
            return 0.0
        return RADIO_BOX_SIZE / 2.0

    def _paint_content(self, layer: Canvas) -> None:
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        mode = theme.theme_mode
        progress = clamp01(self.selection_progress)
        box = Rect(
            CONTROL_CHROME,
            round_go((self.rect.h - RADIO_BOX_SIZE) / 2.0),
            RADIO_BOX_SIZE,
            RADIO_BOX_SIZE,
        )
        if box.w <= 0 or box.h <= 0:
            return
        radius = self._box_radius()
        focus_color = palette.color(ColorRole.PRIMARY)
        shadow = _state_shadow(shadows(mode)[0], self.hovered, self.pressed, self.disabled)
        paint_soft_shadow(layer, box, radius, shadow)

        fill_color, fill_alpha = _control_fill(style, mode, palette, progress)
        fill_masked(layer, box, radius, with_alpha(fill_color, fill_alpha))
        paint_highlight(layer, box, radius, theme)
        if not self.disabled and (self.hovered or self.pressed):
            overlay = style.hover_opacity
            if self.pressed:
                overlay = style.pressed_overlay_opacity
            fill_masked(layer, box, radius, palette.color(ColorRole.MIST), overlay)

        if self.selected or progress >= 0.5:
            focus_color = focus_highlight_color(
                fill_color, palette.color(ColorRole.ON_PRIMARY)
            )
        if progress > 0.001:
            center_x = box.x + RADIO_BOX_SIZE / 2.0
            center_y = box.y + RADIO_BOX_SIZE / 2.0
            paint_circle(
                layer,
                center_x,
                center_y,
                RADIO_DOT_SIZE * progress / 2.0,
                palette.color(ColorRole.ON_PRIMARY),
                1.0,
            )

        if self.label:
            draw_text_left(
                layer,
                self.label,
                TypographyRole.CONTROL.size,
                palette.color(ColorRole.TEXT),
                box.x + RADIO_BOX_SIZE + RADIO_LABEL_GAP,
                Rect(0, 0, self.rect.w, self.rect.h),
                True,
            )
        if self.show_focus_ring:
            paint_focus_ring(layer, box, radius, focus_color)


def _coerce_orientation(value) -> Orientation:
    if isinstance(value, Orientation):
        return value
    if isinstance(value, str):
        return Orientation.from_key(value)
    return Orientation.HORIZONTAL


class AetherRadioGroup:
    """Enforces mutual exclusion between AetherRadio controls.

    ``orientation`` defaults to horizontal and can be switched to vertical for a
    left-aligned column; ``layout(bounds)`` positions the radios and ``preferred_size()``
    returns the stacked size.
    """

    def __init__(self, orientation=Orientation.HORIZONTAL):
        self.radios = []
        self.orientation = _coerce_orientation(orientation)
        self.gap = SPACING[1]

    def set_orientation(self, orientation) -> None:
        self.orientation = _coerce_orientation(orientation)

    def set_gap(self, gap: int) -> None:
        self.gap = max(0, int(gap))

    def add(self, radio: Optional[AetherRadio]) -> None:
        if radio is None or radio in self.radios:
            return
        if radio._group is not None:
            radio._group.remove(radio)
        radio._group = self
        self.radios.append(radio)
        if radio.selected:
            self.ensure_single(radio)

    def remove(self, radio: Optional[AetherRadio]) -> None:
        if radio is not None and radio._group is self:
            self.radios.remove(radio)
            radio._group = None

    def ensure_single(self, selected: Optional[AetherRadio]) -> None:
        for other in self.radios:
            if other is not None and other is not selected and other.selected:
                other.selected = False
                other.selection_progress = 0.0

    def select(self, radio: Optional[AetherRadio]) -> None:
        if radio is not None and radio._group is self:
            radio.set_selected(True)

    def selected(self) -> Optional[AetherRadio]:
        for radio in self.radios:
            if radio is not None and radio.selected:
                return radio
        return None

    def preferred_size(self):
        radios = [radio for radio in self.radios if radio is not None]
        if not radios:
            return 0, 0
        if self.orientation == Orientation.VERTICAL:
            width = 0
            height = 0
            for index, radio in enumerate(radios):
                pw, ph = radio.preferred_size()
                width = max(width, pw)
                if index > 0:
                    height += self.gap
                height += ph
            return width, height
        width = 0
        height = 0
        for index, radio in enumerate(radios):
            pw, ph = radio.preferred_size()
            if index > 0:
                width += self.gap
            width += pw
            height = max(height, ph)
        return width, height

    def layout(self, bounds: Rect) -> None:
        radios = [radio for radio in self.radios if radio is not None]
        if not radios:
            return
        width, _ = self.preferred_size()
        avail_w = bounds.w if bounds.w > 0 else width
        if self.orientation == Orientation.VERTICAL:
            y = bounds.y
            for radio in radios:
                pw, ph = radio.preferred_size()
                w = min(pw, avail_w)
                radio.rect = Rect(bounds.x, y, max(0, w), ph)
                y += ph + self.gap
            return
        x, y, row_h = bounds.x, bounds.y, 0
        for radio in radios:
            pw, ph = radio.preferred_size()
            if x > bounds.x and avail_w > 0 and x - bounds.x + pw > avail_w:
                x = bounds.x
                y += row_h + self.gap
                row_h = 0
            w = min(pw, avail_w)
            radio.rect = Rect(x, y, max(0, w), ph)
            x += pw + self.gap
            row_h = max(row_h, ph)


class AetherFieldGroup(Component):
    """Horizontal/vertical layout group for checkbox, radio and switch controls.

    Mirrors Web ``.ae-field-group`` with ``data-ae-orientation``. Paints no surface,
    border or shadow; horizontal is the default and vertical stacks fields in a
    left-aligned column with a uniform gap.
    """

    def __init__(self, theme: Optional[Theme] = None, orientation=Orientation.HORIZONTAL):
        super().__init__(theme)
        self.orientation = _coerce_orientation(orientation)
        self.gap = SPACING[1]
        self.fields = []
        self.rect = Rect(0, 0, 0, 0)

    def set_orientation(self, orientation) -> None:
        self.orientation = _coerce_orientation(orientation)

    def set_gap(self, gap: int) -> None:
        self.gap = max(0, int(gap))

    def add_field(self, field) -> int:
        if field is None:
            return -1
        if field not in self.fields:
            self.fields.append(field)
        return self.fields.index(field)

    def remove_field(self, field) -> None:
        if field in self.fields:
            self.fields.remove(field)

    def preferred_size(self):
        if not self.fields:
            return 0, 0
        if self.orientation == Orientation.VERTICAL:
            width = 0
            height = 0
            for index, field in enumerate(self.fields):
                pw, ph = field.preferred_size()
                width = max(width, pw)
                if index > 0:
                    height += self.gap
                height += ph
            return width, height
        width = 0
        height = 0
        for index, field in enumerate(self.fields):
            pw, ph = field.preferred_size()
            if index > 0:
                width += self.gap
            width += pw
            height = max(height, ph)
        return width, height

    def layout(self) -> None:
        if not self.fields:
            return
        width, _ = self.preferred_size()
        avail_w = self.rect.w if self.rect.w > 0 else width
        if self.orientation == Orientation.VERTICAL:
            y = self.rect.y
            for field in self.fields:
                pw, ph = field.preferred_size()
                w = min(pw, avail_w)
                field.rect = Rect(self.rect.x, y, max(0, w), ph)
                y += ph + self.gap
            return
        x, y, row_h = self.rect.x, self.rect.y, 0
        for field in self.fields:
            pw, ph = field.preferred_size()
            if x > self.rect.x and avail_w > 0 and x - self.rect.x + pw > avail_w:
                x = self.rect.x
                y += row_h + self.gap
                row_h = 0
            w = min(pw, avail_w)
            field.rect = Rect(x, y, max(0, w), ph)
            x += pw + self.gap
            row_h = max(row_h, ph)

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        for field in self.fields:
            if field is not None:
                field.draw(dst)


class AetherSlider(Component):
    """Range slider with 6 px track, 14x18 thumb, step snapping and keyboard helpers."""

    def __init__(
        self,
        theme: Optional[Theme] = None,
        min_value: float = 0.0,
        max_value: float = 100.0,
        value: float = 0.0,
    ):
        super().__init__(theme)
        minimum = float(min_value)
        maximum = float(max_value)
        if not (maximum > minimum):
            maximum = minimum + 1.0
        self.min = minimum
        self.max = maximum
        self.step = 1.0
        self.thumb_scale = 1.0
        self.hovered = False
        self.pressed = False
        self.disabled = False
        self.show_focus_ring = False
        self.rect = Rect(0, 0, 0, 0)
        self.value = self.clamp_snap(float(value))
        self.displayed_fraction = self.fraction_of(self.value)

    def fraction_of(self, value: float) -> float:
        if self.max <= self.min:
            return 0.0
        return clamp01((value - self.min) / (self.max - self.min))

    def clamp_snap(self, raw: float) -> float:
        clamped = max(self.min, min(self.max, raw))
        if self.step > 0:
            steps = round_go((clamped - self.min) / self.step)
            clamped = self.min + steps * self.step
        return max(self.min, min(self.max, clamped))

    def set_range(self, min_value: float, max_value: float) -> None:
        minimum = float(min_value)
        maximum = float(max_value)
        if not (maximum > minimum):
            maximum = minimum + 1.0
        self.min = minimum
        self.max = maximum
        self.value = self.clamp_snap(self.value)
        self.displayed_fraction = self.fraction_of(self.value)

    def set_step(self, step: float) -> None:
        step = float(step)
        if step < 0:
            step = 0.0
        self.step = step
        self.value = self.clamp_snap(self.value)
        self.displayed_fraction = self.fraction_of(self.value)

    def set_value(self, value: float) -> None:
        self.value = self.clamp_snap(float(value))
        self.displayed_fraction = self.fraction_of(self.value)

    def set_value_immediate(self, value: float) -> None:
        self.set_value(value)

    def set_displayed_fraction(self, fraction: float) -> None:
        self.displayed_fraction = clamp01(fraction)

    def fraction(self) -> float:
        return self.fraction_of(self.value)

    def adjust(self, delta: float) -> None:
        self.set_value(self.value + float(delta))

    def increment(self) -> None:
        if self.disabled:
            return
        self.adjust(self.step)

    def decrement(self) -> None:
        if self.disabled:
            return
        self.adjust(-self.step)

    def page_step(self) -> float:
        if self.step > 0:
            return self.step * SLIDER_PAGE_STEP_FACTOR
        return (self.max - self.min) / SLIDER_PAGE_STEP_FACTOR

    def page_up(self) -> None:
        if self.disabled:
            return
        self.adjust(self.page_step())

    def page_down(self) -> None:
        if self.disabled:
            return
        self.adjust(-self.page_step())

    def home(self) -> None:
        if self.disabled:
            return
        self.set_value(self.min)

    def end(self) -> None:
        if self.disabled:
            return
        self.set_value(self.max)

    def press(self) -> None:
        if self.disabled:
            return
        self.pressed = True
        if self.theme.reduced_motion:
            self.thumb_scale = 1.0
        else:
            self.thumb_scale = SLIDER_PRESS_THUMB_SCALE

    def release(self) -> None:
        self.pressed = False
        self.thumb_scale = 1.0

    def preferred_size(self):
        return SLIDER_PREFERRED_WIDTH, self.theme.density.control_height + CONTROL_CHROME * 2

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        if self.disabled:
            dst.composite_layer(self.rect.x, self.rect.y, layer, DISABLED_ALPHA)
        else:
            dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        mode = theme.theme_mode
        fraction = clamp01(self.displayed_fraction)
        center_y = self.rect.h / 2.0
        inset = CONTROL_CHROME + SLIDER_THUMB_WIDTH / 2.0
        track_x = inset
        track_width = max(1.0, self.rect.w - inset * 2.0)
        track_y = center_y - SLIDER_TRACK_HEIGHT / 2.0
        track_radius = min(
            float(self.effective_radius(RadiusShape.MICRO)), SLIDER_TRACK_HEIGHT / 2.0
        )
        track = Rect(
            round_go(track_x),
            round_go(track_y),
            round_go(track_width),
            SLIDER_TRACK_HEIGHT,
        )
        if track.w <= 0:
            return
        fill_masked(
            layer,
            track,
            track_radius,
            with_alpha(track_ink(mode), style.track_opacity),
        )
        if fraction > 0.0:
            played_w = min(track.w, round_go(track.w * fraction))
            if played_w > 0:
                clipped = Rect(track.x, track.y, played_w, track.h)
                fill_masked(
                    layer,
                    track,
                    track_radius,
                    with_alpha(palette.color(ColorRole.PRIMARY), style.action_opacity),
                    clip=clipped,
                )
        paint_highlight(layer, track, track_radius, theme)
        if self.hovered and not self.disabled:
            fill_masked(layer, track, track_radius, palette.color(ColorRole.MIST), style.hover_opacity)

        thumb_center_x = track_x + track_width * fraction
        scale = self.thumb_scale if self.thumb_scale > 0 else 1.0
        thumb_w = SLIDER_THUMB_WIDTH * scale
        thumb_h = SLIDER_THUMB_HEIGHT * scale
        thumb_radius = min(
            float(self.effective_radius(RadiusShape.MICRO)), SLIDER_THUMB_WIDTH / 2.0
        )
        thumb = Rect(
            round_go(thumb_center_x - thumb_w / 2.0),
            round_go(center_y - thumb_h / 2.0),
            round_go(thumb_w),
            round_go(thumb_h),
        )
        if thumb.w <= 0 or thumb.h <= 0:
            return
        directional = shadow_directional(mode)
        if (self.hovered or self.pressed) and not self.disabled:
            directional = ShadowSpec(
                directional.x,
                directional.y,
                directional.blur + 2,
                directional.spread,
                min(1.0, directional.opacity * 1.15),
                directional.color,
            )
        paint_soft_shadow(layer, thumb, thumb_radius, directional)
        fill_masked(
            layer,
            thumb,
            thumb_radius,
            with_alpha(palette.color(ColorRole.PRIMARY), style.action_opacity),
        )
        paint_highlight(layer, thumb, thumb_radius, theme)

        if self.show_focus_ring:
            primary = palette.color(ColorRole.PRIMARY)
            paint_focus_ring(
                layer,
                thumb,
                thumb_radius,
                focus_highlight_color(primary, palette.color(ColorRole.ON_PRIMARY)),
            )


class AetherProgress(Component):
    """Progress bar with a track and primary played fill; value clamped to 0..1."""

    def __init__(self, theme: Optional[Theme] = None, value: float = 0.0):
        super().__init__(theme)
        self.value = clamp01(float(value))
        self.displayed_value = self.value
        self.disabled = False
        self.rect = Rect(0, 0, 0, 0)

    def set_value(self, value: float) -> None:
        self.value = clamp01(float(value))
        self.displayed_value = self.value

    def set_value_immediate(self, value: float) -> None:
        self.set_value(value)

    def set_displayed_value(self, value: float) -> None:
        self.displayed_value = clamp01(float(value))

    def fraction(self) -> float:
        return clamp01(self.value)

    def preferred_size(self):
        return PROGRESS_PREFERRED_WIDTH, PROGRESS_BAR_HEIGHT + CONTROL_CHROME * 2

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        if self.disabled:
            dst.composite_layer(self.rect.x, self.rect.y, layer, DISABLED_ALPHA)
        else:
            dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        mode = theme.theme_mode
        bar_width = self.rect.w - CONTROL_CHROME * 2
        if bar_width <= 0:
            return
        bar_y = round_go((self.rect.h - PROGRESS_BAR_HEIGHT) / 2.0)
        radius = min(
            float(self.effective_radius(RadiusShape.MICRO)), PROGRESS_BAR_HEIGHT / 2.0
        )
        bar = Rect(CONTROL_CHROME, bar_y, bar_width, PROGRESS_BAR_HEIGHT)
        fill_masked(
            layer,
            bar,
            radius,
            with_alpha(track_ink(mode), style.track_opacity),
        )
        fraction = clamp01(self.displayed_value)
        if fraction > 0.0:
            filled_w = min(bar.w, round_go(bar.w * fraction))
            if filled_w > 0:
                clipped = Rect(bar.x, bar.y, filled_w, bar.h)
                fill_masked(
                    layer,
                    bar,
                    radius,
                    with_alpha(palette.color(ColorRole.PRIMARY), style.action_opacity),
                    clip=clipped,
                )
        paint_highlight(layer, bar, radius, theme)


class AetherAlert(Component):
    """Status alert banner: info/success/warning/danger, optional title and multi-line text."""

    def __init__(
        self,
        theme: Optional[Theme] = None,
        text: str = "",
        tone: AlertTone = AlertTone.INFO,
    ):
        super().__init__(theme)
        self.title = ""
        self.text = text
        self.tone = tone if isinstance(tone, AlertTone) else AlertTone(int(tone))
        self.rect = Rect(0, 0, 0, 0)

    def lines(self):
        if not self.text:
            return []
        return self.text.split("\n")

    def content_height(self) -> int:
        height = len(self.lines()) * TypographyRole.CONTROL.line_height
        if self.title:
            height += TypographyRole.CONTROL.line_height + ALERT_TITLE_GAP
        return height

    def preferred_size(self):
        text_width = 0
        if self.title:
            w, _ = measure_text(trim_text(self.title), TypographyRole.CONTROL.size)
            if w > 0:
                text_width = max(text_width, w + 1)
        for line in self.lines():
            w, _ = measure_text(line, TypographyRole.CONTROL.size)
            if w > text_width:
                text_width = w
        content_width = ALERT_DOT_SIZE + ALERT_CONTENT_GAP + text_width
        shape_width = max(content_width + ALERT_PADDING_H * 2, ALERT_MIN_HEIGHT * 2)
        shape_height = max(ALERT_MIN_HEIGHT, self.content_height() + ALERT_PADDING_V * 2)
        return shape_width + CONTROL_CHROME * 2, shape_height + CONTROL_CHROME * 2

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        radius = float(self.effective_radius(RadiusShape.CONTROL))
        shape = Rect(0, 0, self.rect.w, self.rect.h).inset(CONTROL_CHROME)
        if shape.w <= 0 or shape.h <= 0:
            return
        paint_soft_shadow(layer, shape, radius, shadows(theme.theme_mode)[0])

        if self.tone == AlertTone.SUCCESS:
            base = palette.color(ColorRole.SUCCESS_SOFT)
            text_color = palette.color(ColorRole.SUCCESS)
            tint = palette.color(ColorRole.MINT)
            pair = palette.color(ColorRole.MINT)
            dot_color = palette.color(ColorRole.SUCCESS)
            fill = style.status_opacity
        elif self.tone == AlertTone.WARNING:
            base = palette.color(ColorRole.WARNING_SOFT)
            text_color = palette.color(ColorRole.WARNING)
            tint = palette.color(ColorRole.PEACH)
            pair = palette.color(ColorRole.PEACH)
            dot_color = palette.color(ColorRole.WARNING)
            fill = style.status_opacity
        elif self.tone == AlertTone.DANGER:
            base = palette.color(ColorRole.DANGER_SOFT)
            text_color = palette.color(ColorRole.DANGER)
            tint = palette.color(ColorRole.DANGER_SOFT)
            pair = palette.color(ColorRole.DANGER_SOFT)
            dot_color = palette.color(ColorRole.DANGER)
            fill = style.status_opacity
        else:
            base = palette.color(ColorRole.SURFACE)
            text_color = palette.color(ColorRole.TEXT)
            tint = palette.color(ColorRole.MIST)
            pair = palette.color(ColorRole.PEACH)
            dot_color = palette.color(ColorRole.ACCENT)
            fill = style.fill_opacity
        paint_glass_surface(layer, shape, radius, theme, style, base, tint, pair, fill, True)

        line_height = TypographyRole.CONTROL.line_height
        content_top = shape.y + ALERT_PADDING_V
        content_height = max(0, shape.h - ALERT_PADDING_V * 2)
        dot_center_x = shape.x + ALERT_PADDING_H + ALERT_DOT_SIZE / 2.0
        dot_center_y = content_top + content_height / 2.0
        if self.title:
            dot_center_y = content_top + line_height / 2.0
        paint_circle(layer, dot_center_x, dot_center_y, ALERT_DOT_SIZE / 2.0, dot_color, 1.0)

        text_x = shape.x + ALERT_PADDING_H + ALERT_DOT_SIZE + ALERT_CONTENT_GAP
        text_width = max(0, shape.x + shape.w - ALERT_PADDING_H - text_x)
        cursor_y = content_top
        if self.title:
            title_rect = Rect(text_x, cursor_y, text_width, line_height)
            draw_text_left(
                layer,
                trim_text(self.title),
                TypographyRole.CONTROL.size,
                text_color,
                text_x,
                title_rect,
                True,
            )
            cursor_y += line_height + ALERT_TITLE_GAP
        for line in self.lines():
            line_rect = Rect(text_x, cursor_y, text_width, line_height)
            draw_text_left(
                layer,
                line,
                TypographyRole.CONTROL.size,
                text_color,
                text_x,
                line_rect,
                False,
            )
            cursor_y += line_height


class AetherTabs(Component):
    """Tab strip with hover/pressed/selection transitions and ContainerMode-aware shell.

    The tab list shell (shadow, fill, wash, highlight) renders only when ContainerMode resolves
    to ON (default OFF); the tabs themselves keep their own surfaces either way.
    """

    def __init__(self, theme: Optional[Theme] = None, orientation=Orientation.HORIZONTAL):
        super().__init__(theme)
        self.orientation = _coerce_orientation(orientation)
        self.labels = []
        self.selected_index = -1
        self.selection_progress = 1.0
        self.hover_index = -1
        self.pressed_index = -1
        self.disabled = False
        self.show_focus_ring = False
        self.rect = Rect(0, 0, 0, 0)

    @property
    def hover(self) -> int:
        return self.hover_index

    @hover.setter
    def hover(self, value: int) -> None:
        self.hover_index = int(value)

    @property
    def pressed(self) -> int:
        return self.pressed_index

    @pressed.setter
    def pressed(self, value: int) -> None:
        self.pressed_index = int(value)

    def add_tab(self, label: str) -> int:
        self.labels.append(label)
        index = len(self.labels) - 1
        if self.selected_index < 0:
            self.selected_index = index
            self.selection_progress = 1.0
        return index

    def tab_count(self) -> int:
        return len(self.labels)

    def tab_label(self, index: int) -> str:
        if index < 0 or index >= len(self.labels):
            return ""
        return self.labels[index]

    def selected_label(self) -> str:
        if self.selected_index < 0 or self.selected_index >= len(self.labels):
            return ""
        return self.labels[self.selected_index]

    def set_selected_index(self, index: int) -> None:
        index = int(index)
        if index < 0 or index >= len(self.labels):
            return
        self.selected_index = index
        self.selection_progress = 1.0

    def set_selected_index_immediate(self, index: int) -> None:
        self.set_selected_index(index)

    def set_selection_progress(self, progress: float) -> None:
        self.selection_progress = clamp01(progress)

    def set_orientation(self, orientation) -> None:
        self.orientation = _coerce_orientation(orientation)

    def move_previous(self) -> None:
        self.move_selection(-1)

    def move_next(self) -> None:
        self.move_selection(1)

    def handle_key(self, key: str) -> bool:
        """Orientation-aware keyboard helper: Up/Down for vertical, Left/Right for
        horizontal tabs, plus Home/End. Returns whether the key was handled."""
        if self.disabled or not self.labels:
            return False
        normalized = str(key).strip().lower()
        vertical = self.orientation == Orientation.VERTICAL
        if normalized == "home":
            self.select_first()
            return True
        if normalized == "end":
            self.select_last()
            return True
        if normalized in ("arrowup", "up"):
            if vertical:
                self.move_selection(-1)
                return True
            return False
        if normalized in ("arrowdown", "down"):
            if vertical:
                self.move_selection(1)
                return True
            return False
        if normalized in ("arrowleft", "left"):
            if not vertical:
                self.move_selection(-1)
                return True
            return False
        if normalized in ("arrowright", "right"):
            if not vertical:
                self.move_selection(1)
                return True
            return False
        return False

    def move_selection(self, delta: int) -> None:
        if self.disabled or not self.labels:
            return
        current = self.selected_index
        if current < 0:
            current = 0
        nxt = (current + int(delta) + len(self.labels)) % len(self.labels)
        if nxt != self.selected_index:
            self.set_selected_index(nxt)

    def select_first(self) -> None:
        if self.disabled or not self.labels:
            return
        self.set_selected_index(0)

    def select_last(self) -> None:
        if self.disabled or not self.labels:
            return
        self.set_selected_index(len(self.labels) - 1)

    def tab_width(self, index: int) -> int:
        if index < 0 or index >= len(self.labels):
            return 0
        w, _ = measure_text(self.labels[index], TypographyRole.CONTROL.size)
        if w > 0:
            w += 1
        return max(TABS_MIN_WIDTH, w + TABS_HORIZONTAL_PADDING * 2)

    def tab_list_height(self) -> int:
        if self.orientation == Orientation.VERTICAL:
            if not self.labels:
                return TABS_PADDING * 2
            tab_height = self.theme.density.control_height - TABS_PADDING * 2
            return (
                TABS_PADDING * 2
                + len(self.labels) * tab_height
                + (len(self.labels) - 1) * TABS_GAP
            )
        return self.theme.density.control_height

    def tab_widths(self):
        if self.orientation == Orientation.VERTICAL:
            uniform = 0
            for i in range(len(self.labels)):
                uniform = max(uniform, self.tab_width(i))
            widths = [uniform] * len(self.labels)
            return widths, TABS_PADDING * 2 + uniform
        widths = [0] * len(self.labels)
        total = TABS_PADDING * 2
        if len(self.labels) > 1:
            total += TABS_GAP * (len(self.labels) - 1)
        for i in range(len(self.labels)):
            widths[i] = self.tab_width(i)
            total += widths[i]
        return widths, total

    def layout_geometry(self, avail_width: int):
        widths, list_width_full = self.tab_widths()
        avail = max(0, avail_width - CONTROL_CHROME * 2)
        if self.orientation == Orientation.VERTICAL:
            list_width = min(list_width_full, avail)
            inner = max(0, list_width - TABS_PADDING * 2)
            widths = [min(w, inner) for w in widths]
            return widths, list_width, self.tab_list_height()
        list_width = min(list_width_full, avail)
        if list_width < list_width_full and widths:
            # Keep the selection visible even when the strip cannot fit all compact tabs.
            inner = max(0, list_width - 2 * TABS_PADDING)
            count = min(len(widths), max(1, (inner + TABS_GAP) // (TABS_MIN_WIDTH // 2 + TABS_GAP)))
            first = max(0, min(self.selected_index - count // 2, len(widths) - count))
            size, extra = divmod(inner - (count - 1) * TABS_GAP, count)
            widths = [0] * len(widths)
            for i in range(count):
                widths[first + i] = size + (i < extra)
        return widths, list_width, self.tab_list_height()

    def tab_rect(self, index: int, widths) -> Rect:
        tab_height = self.theme.density.control_height - TABS_PADDING * 2
        if self.orientation == Orientation.VERTICAL:
            y = CONTROL_CHROME + TABS_PADDING
            if index > 0:
                y += index * (tab_height + TABS_GAP)
            return Rect(CONTROL_CHROME + TABS_PADDING, y, widths[index], tab_height)
        x = CONTROL_CHROME + TABS_PADDING
        for i in range(index):
            if i >= len(widths):
                break
            if widths[i] > 0:
                x += widths[i] + TABS_GAP
        return Rect(x, CONTROL_CHROME + TABS_PADDING, widths[index], tab_height)

    def tab_index_at(self, x: int, y: int) -> int:
        if not self.labels or self.rect.w <= 0 or self.rect.h <= 0:
            return -1
        widths, list_width, list_height = self.layout_geometry(self.rect.w)
        if (
            x < CONTROL_CHROME
            or x > CONTROL_CHROME + list_width
            or y < CONTROL_CHROME
            or y > CONTROL_CHROME + list_height
            or x > self.rect.w
            or y > self.rect.h
        ):
            return -1
        for i in range(len(self.labels)):
            r = self.tab_rect(i, widths)
            if x >= r.x and x < r.x + r.w and y >= r.y and y < r.y + r.h:
                return i
        return -1

    def preferred_size(self):
        _, list_width = self.tab_widths()
        list_height = self.tab_list_height()
        return list_width + CONTROL_CHROME * 2, list_height + CONTROL_CHROME * 2

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None or not self.labels:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        if self.disabled:
            dst.composite_layer(self.rect.x, self.rect.y, layer, DISABLED_ALPHA)
        else:
            dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        if not self.labels:
            return
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        mode = theme.theme_mode
        radius = float(self.effective_radius(RadiusShape.CONTROL))
        list_height = self.tab_list_height()
        tab_height = theme.density.control_height - TABS_PADDING * 2
        widths, list_width, _ = self.layout_geometry(self.rect.w)
        if list_width <= 0:
            return
        list_shape = Rect(CONTROL_CHROME, CONTROL_CHROME, list_width, list_height)
        if self.effective_container_mode() == ContainerMode.ON:
            paint_soft_shadow(layer, list_shape, radius, shadow_directional(mode))
            paint_glass_surface(
                layer,
                list_shape,
                radius,
                theme,
                style,
                palette.color(ColorRole.SURFACE),
                palette.color(ColorRole.MIST),
                palette.color(ColorRole.PEACH),
                style.fill_opacity,
                True,
            )

        tab_radius = min(float(self.effective_radius(RadiusShape.MICRO)), tab_height / 2.0)
        focus_index = -1
        if 0 <= self.selected_index < len(self.labels):
            focus_index = self.selected_index
        elif 0 <= self.hover_index < len(self.labels):
            focus_index = self.hover_index
        primary = palette.color(ColorRole.PRIMARY)
        text_color = palette.color(ColorRole.TEXT)
        muted = palette.color(ColorRole.MUTED)
        progress = clamp01(self.selection_progress)
        for i, label in enumerate(self.labels):
            rect = self.tab_rect(i, widths)
            if rect.w <= 0:
                continue
            padding = TABS_HORIZONTAL_PADDING
            if self.orientation == Orientation.HORIZONTAL and rect.w < self.tab_width(i):
                padding = TABS_PADDING
            display_label = fit_text_width(
                label, TypographyRole.CONTROL.size, max(0, rect.w - 2 * padding)
            )
            selected = i == self.selected_index
            hovered = not self.disabled and i == self.hover_index and not selected
            pressed = not self.disabled and i == self.pressed_index
            if hovered or pressed:
                overlay = style.pressed_overlay_opacity if pressed else style.hover_opacity
                fill_masked(layer, rect, tab_radius, palette.color(ColorRole.MIST), overlay)
            if selected:
                scale = TABS_SELECTED_SCALE_START + (1.0 - TABS_SELECTED_SCALE_START) * progress
                selected_rect = _scale_rect_around_center(rect, scale)
                temp = Canvas(self.rect.w, self.rect.h)
                paint_soft_shadow(temp, selected_rect, tab_radius, shadows(mode)[0])
                paint_glass_surface(
                    temp,
                    selected_rect,
                    tab_radius,
                    theme,
                    style,
                    palette.color(ColorRole.SURFACE),
                    palette.color(ColorRole.MIST),
                    palette.color(ColorRole.PEACH),
                    style.fill_opacity,
                    True,
                )
                layer.composite_layer(0, 0, temp, progress)

                line_w = round_go(
                    TABS_UNDERLINE_WIDTH
                    * (TABS_UNDERLINE_SCALE_START + (1.0 - TABS_UNDERLINE_SCALE_START) * progress)
                )
                line_w = min(line_w, max(2, rect.w - 4))
                if line_w < 1:
                    line_w = 1
                line_x = rect.x + (rect.w - line_w) // 2
                line_y = rect.y + rect.h - TABS_UNDERLINE_HEIGHT - TABS_UNDERLINE_BOTTOM
                line_rect = Rect(line_x, line_y, line_w, TABS_UNDERLINE_HEIGHT)
                fill_masked(
                    layer,
                    line_rect,
                    TABS_UNDERLINE_HEIGHT / 2.0,
                    with_alpha(primary, progress),
                )
                selected_text = mix(muted, text_color, progress)
                draw_text_centered(
                    layer,
                    display_label,
                    TypographyRole.CONTROL.size,
                    selected_text,
                    rect,
                    True,
                )
            else:
                color = text_color if hovered else muted
                draw_text_centered(
                    layer,
                    display_label,
                    TypographyRole.CONTROL.size,
                    color,
                    rect,
                    True,
                )
        if self.show_focus_ring and focus_index >= 0:
            focus_rect = self.tab_rect(focus_index, widths)
            focus_rect.h = tab_height
            paint_focus_ring(layer, focus_rect, tab_radius, primary)


# Go-style aliases kept for cross-platform documentation parity.
AetherCheck = AetherCheckbox
NewCheckbox = AetherCheckbox
NewCheck = AetherCheckbox
NewRadio = AetherRadio
NewRadioGroup = AetherRadioGroup
NewSlider = AetherSlider
NewProgress = AetherProgress
NewAlert = AetherAlert
NewTabs = AetherTabs
NewFieldGroup = AetherFieldGroup
