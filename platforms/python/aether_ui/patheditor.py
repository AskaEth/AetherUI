# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Path/collection list editor: add input, inline row editing, removal and empty state.

AetherPathListEditor embeds Component so local surface/transparency/radius/container
overrides win over the theme. State fields (adding/editing/removing plus their progress
values) are host-driven; helper methods perform deterministic transitions only and embed
no event loop or timer. The root surface follows ContainerMode (OFF by default: controls
and rows stay rendered). Interior rows use flat fills only and never stack backdrop blur.
No solid border and no inner shadow are drawn.
"""

from __future__ import annotations

from dataclasses import dataclass, field
from typing import Optional

from .color import clamp01, clamp_int, mix, round_go, with_alpha
from .components import DISABLED_ALPHA, Component
from .content import paint_glass_button_shape
from .font import draw_text_centered, draw_text_left, fit_text_width, measure_text
from .render import (
    CARD_CHROME,
    Canvas,
    Rect,
    fill_masked,
    paint_glass_surface,
    paint_shadows,
    paint_soft_shadow,
)
from .theme import Theme
from .tokens import (
    SPACING,
    ButtonVariant,
    ColorRole,
    ContainerMode,
    RadiusShape,
    ShadowSpec,
    TypographyRole,
    shadows,
)

# Path list editor defaults use ASCII labels so the built-in bitmap font renders them.
PATH_EDITOR_DEFAULT_LABEL = "PATHS"
PATH_EDITOR_DEFAULT_PLACEHOLDER = "ENTER PATH"
PATH_EDITOR_DEFAULT_ADD_LABEL = "ADD"
PATH_EDITOR_DEFAULT_EMPTY_TITLE = "NO PATHS YET"
PATH_EDITOR_DEFAULT_EMPTY_DESCRIPTION = "ENTER A PATH AND CLICK ADD."
PATH_EDITOR_DEFAULT_EMPTY_ERROR = "ENTER A PATH."
PATH_EDITOR_DEFAULT_EDIT_LABEL = "EDIT"
PATH_EDITOR_DEFAULT_REMOVE_LABEL = "REMOVE"
PATH_EDITOR_DEFAULT_SAVE_LABEL = "SAVE"
PATH_EDITOR_DEFAULT_CANCEL_LABEL = "CANCEL"

# tokens.spacing[6] * 10 = 480: preferred minimum content width.
PATH_EDITOR_MIN_WIDTH = SPACING[6] * 10
# tokens.spacing[2] = 12: gap between header, adder, error and list sections.
PATH_EDITOR_SECTION_GAP = SPACING[2]
# tokens.spacing[1] = 8: gap between add input and add button.
PATH_EDITOR_ADDER_GAP = SPACING[1]
# tokens.spacing[0] = 4: gap between rows and between row action buttons.
PATH_EDITOR_ROW_GAP = SPACING[0]
PATH_EDITOR_ACTION_GAP = SPACING[0]
# tokens.spacing[2] = 12: horizontal gap between index, value and action buttons.
PATH_EDITOR_ROW_INLINE_GAP = SPACING[2]
# tokens.spacing[2] = 12: row left padding; tokens.spacing[1] = 8 right padding.
PATH_EDITOR_ROW_PADDING_LEFT = SPACING[2]
PATH_EDITOR_ROW_PADDING_RIGHT = SPACING[1]
# tokens.spacing[4] = 24: header height, index badge height and minimum width.
PATH_EDITOR_HEADER_HEIGHT = SPACING[4]
PATH_EDITOR_INDEX_HEIGHT = SPACING[4]
PATH_EDITOR_INDEX_MIN_WIDTH = SPACING[4]
PATH_EDITOR_INDEX_PADDING_H = 5
PATH_EDITOR_COUNT_PADDING_H = 9
# tokens.spacing[2] = 12: input horizontal padding.
PATH_EDITOR_INPUT_PADDING_H = SPACING[2]
PATH_EDITOR_EMPTY_PADDING_V = 20
# tokens.spacing[3] = 16: empty state horizontal padding.
PATH_EDITOR_EMPTY_PADDING_H = SPACING[3]
# tokens.spacing[0] = 4: empty title/description gap.
PATH_EDITOR_EMPTY_GAP = SPACING[0]
# tokens.spacing[4] = 24: minimum row button height.
PATH_EDITOR_ROW_BUTTON_MIN_H = SPACING[4]
# tokens.spacing[2] = 12: row action button horizontal padding.
PATH_EDITOR_ROW_BUTTON_PAD_H = SPACING[2]
# tokens.spacing[6] = 48: minimum row action button width.
PATH_EDITOR_MIN_BUTTON_WIDTH = SPACING[6]
# tokens.spacing[0] = 4: Web row-in/row-leaving translateY(-4px).
PATH_EDITOR_ROW_TRANSLATE = SPACING[0]
# tokens.spacing[0] = 4: Web error translateY(-4px).
PATH_EDITOR_ERROR_TRANSLATE = SPACING[0]
# Web .ae-btn-sm / .ae-path-editor-value .8125rem (13px).
PATH_EDITOR_BUTTON_FONT_SIZE = 13
PATH_EDITOR_VALUE_FONT_SIZE = 13
PATH_EDITOR_DISABLED_OPACITY = DISABLED_ALPHA


@dataclass
class _PathRowLayout:
    index: int = 0
    value: str = ""
    leaving: bool = False
    editing: bool = False
    entering: bool = False
    rect: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    index_rect: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    value_rect: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    input_rect: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    save_rect: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    cancel_rect: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    edit_rect: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    remove_rect: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))


@dataclass
class _PathEditorLayout:
    shape: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    content: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    header: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    label: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    count: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    adder: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    input: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    add_button: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    error: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    has_error: bool = False
    rows: list = field(default_factory=list)
    empty: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    has_empty: bool = False
    content_height: int = 0


def clean_path_items(items):
    cleaned = []
    for item in items or []:
        trimmed = str(item).strip()
        if trimmed != "":
            cleaned.append(trimmed)
    return cleaned


class AetherPathListEditor(Component):
    """Immediate-paint path list editor with add/edit/remove transitions and error copy.

    Root shell follows ContainerMode (OFF by default: all controls and rows stay rendered)
    plus local overrides with PANEL corners. Interior rows paint flat fills without
    backdrop blur. No solid border and no inner shadow are drawn.
    """

    def __init__(self, theme: Optional[Theme] = None, items=None):
        super().__init__(theme)
        self.label = PATH_EDITOR_DEFAULT_LABEL
        self.placeholder = PATH_EDITOR_DEFAULT_PLACEHOLDER
        self.add_label = PATH_EDITOR_DEFAULT_ADD_LABEL
        self.empty_title = PATH_EDITOR_DEFAULT_EMPTY_TITLE
        self.empty_description = PATH_EDITOR_DEFAULT_EMPTY_DESCRIPTION
        self.empty_error = PATH_EDITOR_DEFAULT_EMPTY_ERROR
        self.edit_label = PATH_EDITOR_DEFAULT_EDIT_LABEL
        self.remove_label = PATH_EDITOR_DEFAULT_REMOVE_LABEL
        self.save_label = PATH_EDITOR_DEFAULT_SAVE_LABEL
        self.cancel_label = PATH_EDITOR_DEFAULT_CANCEL_LABEL

        self.items = clean_path_items(items) if items is not None else []
        self.disabled = False

        self.input = ""

        self.adding = False
        self.enter_progress = 1.0

        self.editing = False
        self.editing_index = -1
        self.edit_buffer = ""
        self.edit_invalid = False
        self.edit_progress = 1.0

        self.removing = False
        self.removing_index = -1
        self.removing_value = ""
        self.remove_progress = 1.0

        self.error_visible = False
        self.error_message = ""
        self.error_progress = 0.0

        self.hover_index = -1
        self.rect = Rect(0, 0, 0, 0)

    def set_items(self, items) -> None:
        self.items = clean_path_items(items)
        self.adding = False
        self.enter_progress = 1.0
        self.editing = False
        self.editing_index = -1
        self.edit_buffer = ""
        self.edit_invalid = False
        self.edit_progress = 1.0
        self.removing = False
        self.removing_index = -1
        self.removing_value = ""
        self.remove_progress = 1.0
        self.hover_index = -1

    def item_count(self) -> int:
        return len(self.items)

    def count_text(self) -> str:
        if len(self.items) == 1:
            return "1 ITEM"
        return str(len(self.items)) + " ITEMS"

    def add(self, value: str) -> bool:
        if self.disabled:
            return False
        trimmed = str(value).strip()
        if trimmed == "":
            self.show_error(self.empty_error)
            return False
        if self.editing:
            if not self.commit_edit():
                self.cancel_edit()
        self.clear_error()
        self.items.append(trimmed)
        if self.theme.reduced_motion:
            self.adding = False
            self.enter_progress = 1.0
        else:
            self.adding = True
            self.enter_progress = 1.0
        self.edit_invalid = False
        return True

    def submit_add(self) -> bool:
        if not self.add(self.input):
            return False
        self.input = ""
        return True

    def start_edit(self, index: int) -> bool:
        if self.disabled or index < 0 or index >= len(self.items):
            return False
        if self.editing and self.editing_index == index:
            return True
        if self.editing and not self.commit_edit():
            return False
        self.editing = True
        self.editing_index = index
        self.edit_buffer = self.items[index]
        self.edit_invalid = False
        self.edit_progress = 1.0
        return True

    def commit_edit(self) -> bool:
        if not self.editing:
            self.editing_index = -1
            return True
        if self.disabled:
            return False
        index = self.editing_index
        if index < 0 or index >= len(self.items):
            self.cancel_edit()
            return False
        value = self.edit_buffer.strip()
        if value == "":
            self.edit_invalid = True
            self.show_error(self.empty_error)
            return False
        self.items[index] = value
        self.editing = False
        self.editing_index = -1
        self.edit_buffer = ""
        self.edit_invalid = False
        self.edit_progress = 1.0
        self.clear_error()
        return True

    def cancel_edit(self) -> None:
        had_edit_error = self.edit_invalid
        self.editing = False
        self.editing_index = -1
        self.edit_buffer = ""
        self.edit_invalid = False
        self.edit_progress = 1.0
        if had_edit_error and self.error_message == self.empty_error:
            self.clear_error()

    def remove(self, index: int) -> bool:
        if self.disabled or index < 0 or index >= len(self.items):
            return False
        value = self.items[index]
        if self.editing:
            if self.editing_index == index:
                self.cancel_edit()
            elif self.editing_index > index:
                self.editing_index -= 1
        del self.items[index]
        if self.hover_index == index:
            self.hover_index = -1
        elif self.hover_index > index:
            self.hover_index -= 1
        if self.theme.reduced_motion:
            self.removing = False
            self.removing_index = -1
            self.removing_value = ""
            self.remove_progress = 1.0
        else:
            self.removing = True
            self.removing_index = index
            self.removing_value = value
            self.remove_progress = 1.0
        return True

    def show_error(self, message: str) -> None:
        trimmed = str(message).strip()
        if trimmed == "":
            trimmed = self.empty_error
        self.error_visible = True
        self.error_message = trimmed
        self.error_progress = 1.0

    def clear_error(self) -> None:
        self.error_visible = False
        self.error_message = ""
        self.error_progress = 0.0

    def set_error_progress(self, progress: float) -> None:
        self.error_progress = clamp01(progress)
        if self.error_progress <= 0:
            self.error_visible = False
            self.error_message = ""
        elif self.error_message != "":
            self.error_visible = True

    def set_enter_progress(self, progress: float) -> None:
        self.enter_progress = clamp01(progress)
        if self.enter_progress >= 1:
            self.adding = False

    def set_edit_progress(self, progress: float) -> None:
        self.edit_progress = clamp01(progress)

    def set_remove_progress(self, progress: float) -> None:
        self.remove_progress = clamp01(progress)
        if self.remove_progress >= 1:
            self.removing = False
            self.removing_index = -1
            self.removing_value = ""
        elif self.removing_value != "":
            self.removing = True

    def finish_transitions(self) -> None:
        self.adding = False
        self.enter_progress = 1.0
        self.edit_progress = 1.0
        self.removing = False
        self.removing_index = -1
        self.removing_value = ""
        self.remove_progress = 1.0
        if self.error_visible:
            self.error_progress = 1.0

    def is_editing(self) -> bool:
        return self.editing

    def leaving_visible(self) -> bool:
        return (
            self.removing
            and self.remove_progress < 0.999
            and self.removing_value != ""
        )

    def empty_visible(self) -> bool:
        return len(self.items) == 0 and not self.leaving_visible()

    def content_inset(self) -> int:
        return CARD_CHROME + self.theme.density.card_padding

    def row_height(self) -> int:
        return self.theme.density.control_height

    def row_button_height(self) -> int:
        h = self.row_height() - SPACING[2]
        if h < PATH_EDITOR_ROW_BUTTON_MIN_H:
            h = PATH_EDITOR_ROW_BUTTON_MIN_H
        return h

    def button_width(self, label: str) -> int:
        w, _ = measure_text(label, PATH_EDITOR_BUTTON_FONT_SIZE)
        if w > 0:
            w += 1
        width = w + PATH_EDITOR_ROW_BUTTON_PAD_H * 2
        if width < PATH_EDITOR_MIN_BUTTON_WIDTH:
            width = PATH_EDITOR_MIN_BUTTON_WIDTH
        return width

    def index_width(self, ordinal: int) -> int:
        w, _ = measure_text(str(ordinal), TypographyRole.CAPTION.size)
        if w > 0:
            w += 1
        width = w + PATH_EDITOR_INDEX_PADDING_H * 2
        if width < PATH_EDITOR_INDEX_MIN_WIDTH:
            width = PATH_EDITOR_INDEX_MIN_WIDTH
        return width

    def count_pill_width(self) -> int:
        w, _ = measure_text(self.count_text(), TypographyRole.CAPTION.size)
        if w > 0:
            w += 1
        width = w + PATH_EDITOR_COUNT_PADDING_H * 2
        if width < PATH_EDITOR_HEADER_HEIGHT:
            width = PATH_EDITOR_HEADER_HEIGHT
        return width

    def empty_lines(self):
        if self.empty_description == "":
            return []
        return self.empty_description.split("\n")

    def empty_height(self) -> int:
        height = PATH_EDITOR_EMPTY_PADDING_V * 2
        title_h = 0
        if self.empty_title != "":
            title_h = TypographyRole.CONTROL.line_height
        lines = self.empty_lines()
        desc_h = len(lines) * TypographyRole.CAPTION.line_height
        if title_h > 0:
            height += title_h
        if desc_h > 0:
            if title_h > 0:
                height += PATH_EDITOR_EMPTY_GAP
            height += desc_h
        if title_h == 0 and desc_h == 0:
            height += TypographyRole.CONTROL.line_height
        return height

    def required_content_width(self) -> int:
        w = PATH_EDITOR_MIN_WIDTH
        label_w, _ = measure_text(self.label, TypographyRole.CONTROL.size)
        if label_w > 0:
            label_w += 1
        header_w = label_w + PATH_EDITOR_ADDER_GAP + self.count_pill_width()
        if header_w > w:
            w = header_w
        placeholder_w, _ = measure_text(self.placeholder, TypographyRole.CONTROL.size)
        if placeholder_w > 0:
            placeholder_w += 1
        adder_w = (
            placeholder_w
            + PATH_EDITOR_INPUT_PADDING_H * 2
            + PATH_EDITOR_ADDER_GAP
            + self.button_width(self.add_label)
        )
        if adder_w > w:
            w = adder_w

        def row_needs(index: int, value: str) -> int:
            value_w, _ = measure_text(value, PATH_EDITOR_VALUE_FONT_SIZE)
            need = (
                PATH_EDITOR_ROW_PADDING_LEFT
                + self.index_width(index + 1)
                + PATH_EDITOR_ROW_INLINE_GAP
                + value_w
                + PATH_EDITOR_ROW_INLINE_GAP
                + self.button_width(self.edit_label)
                + PATH_EDITOR_ACTION_GAP
                + self.button_width(self.remove_label)
                + PATH_EDITOR_ROW_PADDING_RIGHT
            )
            if self.editing and self.editing_index == index:
                edit_w, _ = measure_text(self.edit_buffer, PATH_EDITOR_VALUE_FONT_SIZE)
                edit_need = (
                    PATH_EDITOR_ROW_PADDING_LEFT
                    + self.index_width(index + 1)
                    + PATH_EDITOR_ROW_INLINE_GAP
                    + edit_w
                    + PATH_EDITOR_INPUT_PADDING_H * 2
                    + PATH_EDITOR_ROW_INLINE_GAP
                    + self.button_width(self.save_label)
                    + PATH_EDITOR_ACTION_GAP
                    + self.button_width(self.cancel_label)
                    + PATH_EDITOR_ROW_PADDING_RIGHT
                )
                if edit_need > need:
                    need = edit_need
            return need

        for index, item in enumerate(self.items):
            need = row_needs(index, item)
            if need > w:
                w = need
        if self.leaving_visible():
            need = (
                PATH_EDITOR_ROW_PADDING_LEFT
                + self.index_width(self.removing_index + 1)
                + PATH_EDITOR_ROW_INLINE_GAP
            )
            value_w, _ = measure_text(self.removing_value, PATH_EDITOR_VALUE_FONT_SIZE)
            need += (
                value_w
                + PATH_EDITOR_ROW_INLINE_GAP
                + self.button_width(self.edit_label)
                + PATH_EDITOR_ACTION_GAP
                + self.button_width(self.remove_label)
                + PATH_EDITOR_ROW_PADDING_RIGHT
            )
            if need > w:
                w = need
        if self.empty_title != "":
            tw, _ = measure_text(self.empty_title, TypographyRole.CONTROL.size)
            if tw > 0:
                tw += 1
                need = tw + PATH_EDITOR_EMPTY_PADDING_H * 2
                if need > w:
                    w = need
        for line in self.empty_lines():
            lw, _ = measure_text(line, TypographyRole.CAPTION.size)
            if lw > 0:
                need = lw + PATH_EDITOR_EMPTY_PADDING_H * 2
                if need > w:
                    w = need
        return w

    def _layout_row(self, row: _PathRowLayout) -> None:
        r = row.rect
        ordinal = row.index + 1
        if ordinal < 1:
            ordinal = 1
        index_h = PATH_EDITOR_INDEX_HEIGHT
        row.index_rect = Rect(
            r.x + PATH_EDITOR_ROW_PADDING_LEFT,
            r.y + (r.h - index_h) // 2,
            self.index_width(ordinal),
            index_h,
        )
        x = row.index_rect.x + row.index_rect.w + PATH_EDITOR_ROW_INLINE_GAP
        right = r.x + r.w - PATH_EDITOR_ROW_PADDING_RIGHT
        btn_h = self.row_button_height()
        btn_y = r.y + (r.h - btn_h) // 2
        if row.editing:
            save_w = self.button_width(self.save_label)
            cancel_w = self.button_width(self.cancel_label)
            row.cancel_rect = Rect(right - cancel_w, btn_y, cancel_w, btn_h)
            row.save_rect = Rect(
                row.cancel_rect.x - PATH_EDITOR_ACTION_GAP - save_w, btn_y, save_w, btn_h
            )
            input_right = row.save_rect.x - PATH_EDITOR_ROW_INLINE_GAP
            row.input_rect = Rect(x, btn_y, max(0, input_right - x), btn_h)
            return
        edit_w = self.button_width(self.edit_label)
        remove_w = self.button_width(self.remove_label)
        row.remove_rect = Rect(right - remove_w, btn_y, remove_w, btn_h)
        row.edit_rect = Rect(
            row.remove_rect.x - PATH_EDITOR_ACTION_GAP - edit_w, btn_y, edit_w, btn_h
        )
        value_right = row.edit_rect.x - PATH_EDITOR_ROW_INLINE_GAP
        row.value_rect = Rect(x, r.y, max(0, value_right - x), r.h)

    def compute_layout(self, width: int, height: int) -> _PathEditorLayout:
        layout = _PathEditorLayout()
        if width <= 0:
            return layout
        inset = self.content_inset()
        if height > 0:
            layout.shape = Rect(0, 0, width, height).inset(CARD_CHROME)
            layout.content = Rect(
                inset, inset, max(0, width - inset * 2), max(0, height - inset * 2)
            )
        else:
            layout.content = Rect(inset, inset, max(0, width - inset * 2), 0)
        if layout.content.w <= 0:
            return layout
        x = layout.content.x
        y = layout.content.y
        content_w = layout.content.w

        layout.header = Rect(x, y, content_w, PATH_EDITOR_HEADER_HEIGHT)
        count_w = self.count_pill_width()
        label_w = max(0, content_w - count_w - PATH_EDITOR_ADDER_GAP)
        layout.label = Rect(x, y, label_w, PATH_EDITOR_HEADER_HEIGHT)
        layout.count = Rect(
            x + content_w - count_w, y, count_w, PATH_EDITOR_HEADER_HEIGHT
        )
        y += PATH_EDITOR_HEADER_HEIGHT + PATH_EDITOR_SECTION_GAP

        control_h = self.row_height()
        add_w = self.button_width(self.add_label)
        input_w = max(0, content_w - add_w - PATH_EDITOR_ADDER_GAP)
        layout.adder = Rect(x, y, content_w, control_h)
        layout.input = Rect(x, y, input_w, control_h)
        layout.add_button = Rect(
            x + input_w + PATH_EDITOR_ADDER_GAP, y, add_w, control_h
        )
        y += control_h + PATH_EDITOR_SECTION_GAP

        if (self.error_visible or self.error_progress > 0) and self.error_message != "":
            layout.has_error = True
            layout.error = Rect(x, y, content_w, TypographyRole.CAPTION.line_height)
            y += TypographyRole.CAPTION.line_height + PATH_EDITOR_SECTION_GAP

        specs = []
        insert_at = -1
        leaving = self.leaving_visible()
        if leaving:
            insert_at = clamp_int(self.removing_index, 0, len(self.items))
        inserted = False
        for index, item in enumerate(self.items):
            if leaving and not inserted and index == insert_at:
                specs.append((self.removing_index, self.removing_value, True))
                inserted = True
            specs.append((index, item, False))
        if leaving and not inserted:
            specs.append((self.removing_index, self.removing_value, True))

        row_h = self.row_height()
        if not specs:
            layout.has_empty = True
            layout.empty = Rect(x, y, content_w, self.empty_height())
            y += layout.empty.h
        else:
            for spec_index, (row_index, row_value, row_leaving) in enumerate(specs):
                if spec_index > 0:
                    y += PATH_EDITOR_ROW_GAP
                row = _PathRowLayout(
                    index=row_index,
                    value=row_value,
                    leaving=row_leaving,
                    editing=self.editing
                    and not row_leaving
                    and self.editing_index == row_index,
                    entering=self.adding
                    and not row_leaving
                    and row_index == len(self.items) - 1,
                    rect=Rect(x, y, content_w, row_h),
                )
                if row.editing:
                    row.entering = False
                self._layout_row(row)
                layout.rows.append(row)
                y += row_h
        layout.content_height = y - layout.content.y
        return layout

    def effective_size(self):
        if self.rect.w <= 0 or self.rect.h <= 0:
            return self.preferred_size()
        return self.rect.w, self.rect.h

    def preferred_size(self):
        inset = self.content_inset()
        content_w = self.required_content_width()
        layout = self.compute_layout(content_w + inset * 2, 0)
        return content_w + inset * 2, layout.content_height + inset * 2

    def row_bounds(self, index: int) -> Rect:
        w, h = self.effective_size()
        layout = self.compute_layout(w, h)
        for row in layout.rows:
            if not row.leaving and row.index == index:
                return row.rect
        return Rect(0, 0, 0, 0)

    def add_button_bounds(self) -> Rect:
        w, h = self.effective_size()
        return self.compute_layout(w, h).add_button

    def edit_button_bounds(self, index: int) -> Rect:
        w, h = self.effective_size()
        layout = self.compute_layout(w, h)
        for row in layout.rows:
            if not row.leaving and not row.editing and row.index == index:
                return row.edit_rect
        return Rect(0, 0, 0, 0)

    def remove_button_bounds(self, index: int) -> Rect:
        w, h = self.effective_size()
        layout = self.compute_layout(w, h)
        for row in layout.rows:
            if not row.leaving and not row.editing and row.index == index:
                return row.remove_rect
        return Rect(0, 0, 0, 0)

    def edit_input_bounds(self) -> Rect:
        w, h = self.effective_size()
        layout = self.compute_layout(w, h)
        for row in layout.rows:
            if row.editing:
                return row.input_rect
        return Rect(0, 0, 0, 0)

    def save_button_bounds(self) -> Rect:
        w, h = self.effective_size()
        layout = self.compute_layout(w, h)
        for row in layout.rows:
            if row.editing:
                return row.save_rect
        return Rect(0, 0, 0, 0)

    def cancel_button_bounds(self) -> Rect:
        w, h = self.effective_size()
        layout = self.compute_layout(w, h)
        for row in layout.rows:
            if row.editing:
                return row.cancel_rect
        return Rect(0, 0, 0, 0)

    def empty_bounds(self) -> Rect:
        w, h = self.effective_size()
        layout = self.compute_layout(w, h)
        if not layout.has_empty:
            return Rect(0, 0, 0, 0)
        return layout.empty

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        if self.disabled:
            dst.composite_layer(self.rect.x, self.rect.y, layer, PATH_EDITOR_DISABLED_OPACITY)
        else:
            dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        layout = self.compute_layout(self.rect.w, self.rect.h)
        if layout.content.w <= 0:
            return
        if (
            layout.shape.w > 0
            and layout.shape.h > 0
            and self.effective_container_mode() == ContainerMode.ON
        ):
            radius = float(self.effective_radius(RadiusShape.PANEL))
            paint_shadows(layer, layout.shape, radius, shadows(theme.theme_mode))
            paint_glass_surface(
                layer,
                layout.shape,
                radius,
                theme,
                style,
                palette.color(ColorRole.SURFACE),
                palette.color(ColorRole.MIST),
                palette.color(ColorRole.PEACH),
                style.fill_opacity,
                True,
            )
        self._paint_header(layer, layout, style, palette)
        self._paint_adder(layer, layout, style, palette, theme)
        if layout.has_error:
            self._paint_error(layer, layout, palette)
        if layout.has_empty:
            self._paint_empty(layer, layout, style, palette)
        for row in layout.rows:
            self._paint_row(layer, row, style, palette, theme)

    def _paint_header(
        self, layer: Canvas, layout: _PathEditorLayout, style: SurfaceStyle, palette
    ) -> None:
        if self.label != "" and layout.label.w > 0:
            fitted = fit_text_width(
                self.label, TypographyRole.CONTROL.size, layout.label.w
            )
            draw_text_left(
                layer,
                fitted,
                TypographyRole.CONTROL.size,
                palette.color(ColorRole.TEXT),
                layout.label.x,
                layout.label,
                True,
            )
        if layout.count.w > 0 and layout.count.h > 0:
            radius = float(self.effective_radius(RadiusShape.MICRO))
            fill_masked(
                layer,
                layout.count,
                radius,
                with_alpha(palette.color(ColorRole.SOFT), style.soft_opacity),
            )
            fitted = fit_text_width(
                self.count_text(),
                TypographyRole.CAPTION.size,
                max(0, layout.count.w - PATH_EDITOR_COUNT_PADDING_H * 2),
            )
            draw_text_centered(
                layer,
                fitted,
                TypographyRole.CAPTION.size,
                palette.color(ColorRole.MUTED),
                layout.count,
                True,
            )

    def _paint_adder(
        self,
        layer: Canvas,
        layout: _PathEditorLayout,
        style: SurfaceStyle,
        palette,
        theme: Theme,
    ) -> None:
        if layout.input.w > 0 and layout.input.h > 0:
            base = palette.color(ColorRole.SURFACE)
            if layout.has_error:
                base = palette.color(ColorRole.DANGER_SOFT)
            radius = float(self.effective_radius(RadiusShape.CONTROL))
            fill_masked(
                layer,
                layout.input,
                radius,
                with_alpha(base, style.fill_opacity),
            )
            text = self.input
            text_color = palette.color(ColorRole.TEXT)
            if text == "":
                text = self.placeholder
                text_color = palette.color(ColorRole.MUTED)
            text_rect = Rect(
                layout.input.x + PATH_EDITOR_INPUT_PADDING_H,
                layout.input.y,
                max(0, layout.input.w - PATH_EDITOR_INPUT_PADDING_H * 2),
                layout.input.h,
            )
            if text != "" and text_rect.w > 0:
                fitted = fit_text_width(text, TypographyRole.CONTROL.size, text_rect.w)
                draw_text_left(
                    layer,
                    fitted,
                    TypographyRole.CONTROL.size,
                    text_color,
                    text_rect.x,
                    text_rect,
                    True,
                )
        if layout.add_button.w > 0 and layout.add_button.h > 0:
            radius = float(self.effective_radius(RadiusShape.CONTROL))
            paint_glass_button_shape(
                layer,
                layout.add_button,
                self.add_label,
                ButtonVariant.PRIMARY,
                style,
                palette,
                theme,
                radius,
            )

    def _paint_error(
        self, layer: Canvas, layout: _PathEditorLayout, palette
    ) -> None:
        progress = clamp01(self.error_progress)
        if progress <= 0 or self.error_message == "" or layout.error.w <= 0:
            return
        offset_y = -round_go(float(PATH_EDITOR_ERROR_TRANSLATE) * (1.0 - progress))
        rect = Rect(
            layout.error.x, layout.error.y + offset_y, layout.error.w, layout.error.h
        )
        fitted = fit_text_width(
            self.error_message, TypographyRole.CAPTION.size, rect.w
        )
        draw_text_left(
            layer,
            fitted,
            TypographyRole.CAPTION.size,
            with_alpha(palette.color(ColorRole.DANGER), progress),
            rect.x,
            rect,
            True,
        )

    def _paint_empty(
        self, layer: Canvas, layout: _PathEditorLayout, style: SurfaceStyle, palette
    ) -> None:
        if layout.empty.w <= 0 or layout.empty.h <= 0:
            return
        radius = float(self.effective_radius(RadiusShape.CONTROL))
        fill_masked(
            layer,
            layout.empty,
            radius,
            with_alpha(palette.color(ColorRole.SOFT), style.soft_opacity),
        )
        inner_x = layout.empty.x + PATH_EDITOR_EMPTY_PADDING_H
        inner_w = max(0, layout.empty.w - PATH_EDITOR_EMPTY_PADDING_H * 2)
        y = layout.empty.y + PATH_EDITOR_EMPTY_PADDING_V
        lines = self.empty_lines()
        if self.empty_title != "":
            title_h = TypographyRole.CONTROL.line_height
            rect = Rect(inner_x, y, inner_w, title_h)
            draw_text_centered(
                layer,
                fit_text_width(self.empty_title, TypographyRole.CONTROL.size, inner_w),
                TypographyRole.CONTROL.size,
                palette.color(ColorRole.TEXT),
                rect,
                True,
            )
            y += title_h
            if lines:
                y += PATH_EDITOR_EMPTY_GAP
        for line in lines:
            rect = Rect(inner_x, y, inner_w, TypographyRole.CAPTION.line_height)
            draw_text_centered(
                layer,
                fit_text_width(line, TypographyRole.CAPTION.size, inner_w),
                TypographyRole.CAPTION.size,
                palette.color(ColorRole.MUTED),
                rect,
                False,
            )
            y += TypographyRole.CAPTION.line_height

    @staticmethod
    def _paint_flat_path_button(
        dst: Optional[Canvas],
        rect: Rect,
        label: str,
        base,
        text_color,
        fill_opacity: float,
        radius: float,
        alpha: float,
    ) -> None:
        if dst is None or rect.w <= 0 or rect.h <= 0 or alpha <= 0:
            return
        fill_masked(dst, rect, radius, with_alpha(base, fill_opacity * alpha))
        if label != "":
            fitted = fit_text_width(
                label,
                PATH_EDITOR_BUTTON_FONT_SIZE,
                max(0, rect.w - PATH_EDITOR_ROW_BUTTON_PAD_H * 2),
            )
            draw_text_centered(
                dst,
                fitted,
                PATH_EDITOR_BUTTON_FONT_SIZE,
                with_alpha(text_color, alpha),
                rect,
                True,
            )

    def _paint_row(
        self,
        layer: Canvas,
        row: _PathRowLayout,
        style: SurfaceStyle,
        palette,
        theme: Theme,
    ) -> None:
        alpha = 1.0
        offset_y = 0
        if row.leaving:
            progress = clamp01(self.remove_progress)
            alpha = 1.0 - progress
            offset_y = -round_go(float(PATH_EDITOR_ROW_TRANSLATE) * progress)
        elif row.entering:
            progress = clamp01(self.enter_progress)
            alpha = progress
            offset_y = -round_go(float(PATH_EDITOR_ROW_TRANSLATE) * (1.0 - progress))
        if alpha <= 0:
            return
        rect = Rect(row.rect.x, row.rect.y + offset_y, row.rect.w, row.rect.h)
        if rect.w <= 0 or rect.h <= 0:
            return
        row_radius = float(self.effective_radius(RadiusShape.CONTROL))
        bg_color = palette.color(ColorRole.SOFT)
        bg_opacity = style.soft_opacity
        if row.editing:
            progress = clamp01(self.edit_progress)
            bg_color = mix(
                palette.color(ColorRole.SOFT), palette.color(ColorRole.SURFACE), progress
            )
            bg_opacity = style.soft_opacity + (style.fill_opacity - style.soft_opacity) * progress
            base_shadow = shadows(theme.theme_mode)[0]
            shadow = ShadowSpec(
                base_shadow.x,
                base_shadow.y,
                base_shadow.blur,
                base_shadow.spread,
                base_shadow.opacity * progress,
                base_shadow.color,
            )
            paint_soft_shadow(layer, rect, row_radius, shadow)
        elif not row.leaving and self.hover_index == row.index and not self.disabled:
            bg_color = palette.color(ColorRole.SURFACE)
            bg_opacity = style.fill_opacity
        fill_masked(
            layer, rect, row_radius, with_alpha(bg_color, bg_opacity * alpha)
        )

        def shift(target: Rect) -> Rect:
            return Rect(target.x, target.y + offset_y, target.w, target.h)

        index_rect = shift(row.index_rect)
        if index_rect.w > 0 and index_rect.h > 0:
            badge_radius = float(self.effective_radius(RadiusShape.MICRO))
            fill_masked(
                layer,
                index_rect,
                badge_radius,
                with_alpha(
                    palette.color(ColorRole.SURFACE), style.fill_opacity * alpha
                ),
            )
            ordinal = row.index + 1
            if ordinal < 1:
                ordinal = 1
            fitted = fit_text_width(
                str(ordinal),
                TypographyRole.CAPTION.size,
                max(0, index_rect.w - PATH_EDITOR_INDEX_PADDING_H * 2),
            )
            draw_text_centered(
                layer,
                fitted,
                TypographyRole.CAPTION.size,
                with_alpha(palette.color(ColorRole.MUTED), alpha),
                index_rect,
                True,
            )
        if row.editing:
            input_rect = shift(row.input_rect)
            if input_rect.w > 0 and input_rect.h > 0:
                input_radius = float(self.effective_radius(RadiusShape.CONTROL))
                base = palette.color(ColorRole.SURFACE)
                text_color = palette.color(ColorRole.TEXT)
                if self.edit_invalid:
                    base = palette.color(ColorRole.DANGER_SOFT)
                    text_color = palette.color(ColorRole.DANGER)
                fill_masked(
                    layer,
                    input_rect,
                    input_radius,
                    with_alpha(base, style.fill_opacity * alpha),
                )
                text_rect = Rect(
                    input_rect.x + PATH_EDITOR_INPUT_PADDING_H,
                    input_rect.y,
                    max(0, input_rect.w - PATH_EDITOR_INPUT_PADDING_H * 2),
                    input_rect.h,
                )
                text = self.edit_buffer
                if text == "":
                    text = self.placeholder
                if text != "" and text_rect.w > 0:
                    fitted = fit_text_width(
                        text, PATH_EDITOR_VALUE_FONT_SIZE, text_rect.w
                    )
                    draw_text_left(
                        layer,
                        fitted,
                        PATH_EDITOR_VALUE_FONT_SIZE,
                        with_alpha(text_color, alpha),
                        text_rect.x,
                        text_rect,
                        False,
                    )
            self._paint_flat_path_button(
                layer,
                shift(row.save_rect),
                self.save_label,
                palette.color(ColorRole.PRIMARY),
                palette.color(ColorRole.ON_PRIMARY),
                style.action_opacity,
                row_radius,
                alpha,
            )
            self._paint_flat_path_button(
                layer,
                shift(row.cancel_rect),
                self.cancel_label,
                palette.color(ColorRole.SURFACE),
                palette.color(ColorRole.TEXT),
                style.fill_opacity,
                row_radius,
                alpha,
            )
            return
        value_rect = shift(row.value_rect)
        if value_rect.w > 0 and row.value != "":
            fitted = fit_text_width(
                row.value, PATH_EDITOR_VALUE_FONT_SIZE, value_rect.w
            )
            draw_text_left(
                layer,
                fitted,
                PATH_EDITOR_VALUE_FONT_SIZE,
                with_alpha(palette.color(ColorRole.TEXT), alpha),
                value_rect.x,
                value_rect,
                False,
            )
        self._paint_flat_path_button(
            layer,
            shift(row.edit_rect),
            self.edit_label,
            palette.color(ColorRole.SURFACE),
            palette.color(ColorRole.TEXT),
            style.fill_opacity,
            row_radius,
            alpha,
        )
        self._paint_flat_path_button(
            layer,
            shift(row.remove_rect),
            self.remove_label,
            palette.color(ColorRole.SURFACE),
            palette.color(ColorRole.DANGER),
            style.fill_opacity,
            row_radius,
            alpha,
        )


def new_path_list_editor_with_items(theme: Optional[Theme] = None, items=None):
    return AetherPathListEditor(theme, items)


# Go-style aliases kept for cross-platform documentation parity.
NewPathListEditor = AetherPathListEditor
NewPathListEditorWithItems = new_path_list_editor_with_items

__all__ = [
    "PATH_EDITOR_DEFAULT_ADD_LABEL",
    "PATH_EDITOR_DEFAULT_CANCEL_LABEL",
    "PATH_EDITOR_DEFAULT_EDIT_LABEL",
    "PATH_EDITOR_DEFAULT_EMPTY_DESCRIPTION",
    "PATH_EDITOR_DEFAULT_EMPTY_ERROR",
    "PATH_EDITOR_DEFAULT_EMPTY_TITLE",
    "PATH_EDITOR_DEFAULT_LABEL",
    "PATH_EDITOR_DEFAULT_PLACEHOLDER",
    "PATH_EDITOR_DEFAULT_REMOVE_LABEL",
    "PATH_EDITOR_DEFAULT_SAVE_LABEL",
    "PATH_EDITOR_MIN_WIDTH",
    "PATH_EDITOR_ROW_TRANSLATE",
    "AetherPathListEditor",
    "NewPathListEditor",
    "NewPathListEditorWithItems",
    "clean_path_items",
    "new_path_list_editor_with_items",
]
