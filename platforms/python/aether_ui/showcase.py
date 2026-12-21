# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Showcase exporter equivalent to Go's cmd/showcase.

Usage:
    python3 -m aether_ui.showcase --out build/showcase.png
    python3 -m aether_ui.showcase --out - > showcase.png
    python3 -m aether_ui.showcase --dark --palette ice --fallback build/showcase-dark.png
"""

from __future__ import annotations

import os
import sys
from typing import Optional

from .chart import AetherChart, ChartType
from .codecard import AetherCodeCard
from .components import AetherBadge, AetherButton, AetherLabel, AetherSwitch, GlassCard
from .content import (
    AetherDetailHeader,
    AetherEmptyState,
    AetherStat,
    AetherSummary,
    EmptyStateIcon,
    StatusTone,
)
from .contentpanel import AetherContentPanel, ContentAlign
from .controls import (
    AetherAlert,
    AetherCheckbox,
    AetherProgress,
    AetherRadio,
    AetherSlider,
    AetherTabs,
)
from .drawer import AetherDrawer, DrawerSide
from .inputs import AetherSelect, AetherTextArea, AetherTextField
from .layout import AetherBottombar, AetherSidebar, AetherTopbar
from .menu import AetherMenu
from .overlays import AetherDialog, AetherToast, DialogBackdrop, ToastTone
from .palette import PaletteName
from .patheditor import AetherPathListEditor
from .render import Canvas, Rect, paint_ambient_background
from .skeleton import AetherSkeleton, SkeletonKind
from .spinner import AetherSpinner, SpinnerVariant
from .table import AetherTable, TableAlign
from .theme import Theme, default_theme
from .tokens import (
    LIBRARY_VERSION,
    AlertTone,
    BadgeTone,
    ButtonVariant,
    ColorRole,
    ContainerMode,
    PaletteName as _PaletteName,
    SurfaceMode,
    ThemeMode,
    TypographyRole,
    palette_name_from_key,
)

SHOWCASE_WIDTH = 980
SHOWCASE_HEIGHT = 6472

USAGE = (
    "Usage: showcase [--out <path|->] [--dark] [--fallback] "
    "[--palette <default|ice|blush|twilight|midnight>]"
)


def parse_args(argv):
    out_path = ""
    dark = False
    fallback = False
    palette = PaletteName.DEFAULT
    show_help = False
    args = list(argv)
    index = 0
    while index < len(args):
        arg = args[index]
        if arg in ("--out", "-o"):
            if index + 1 >= len(args):
                raise ValueError("missing path after " + arg)
            index += 1
            out_path = args[index]
        elif arg == "--dark":
            dark = True
        elif arg == "--fallback":
            fallback = True
        elif arg == "--palette":
            if index + 1 >= len(args):
                raise ValueError("missing palette after --palette")
            index += 1
            palette = palette_name_from_key(args[index])
        elif arg in ("--help", "-h"):
            show_help = True
        elif arg.startswith("-") and arg != "-":
            raise ValueError("unknown flag " + arg)
        else:
            out_path = arg
        index += 1
    return {
        "help": show_help,
        "out": out_path,
        "dark": dark,
        "fallback": fallback,
        "palette": palette,
    }


def build_theme(
    dark: bool = False,
    fallback: bool = False,
    palette=PaletteName.DEFAULT,
) -> Theme:
    if not isinstance(palette, _PaletteName):
        palette = palette_name_from_key(str(palette))
    theme = (
        default_theme()
        .with_palette_name(palette)
        .with_backdrop_blur_available(not fallback)
        .with_container_mode(ContainerMode.ON)
    )
    if dark:
        theme = theme.with_theme_mode(ThemeMode.DARK)
    return theme


def _label(
    canvas: Canvas,
    theme: Theme,
    text: str,
    role: TypographyRole,
    color_role: ColorRole,
    x: int,
    y: int,
    bold: bool = False,
) -> None:
    label = AetherLabel(theme, text, role, color_role)
    label.bold = bold
    w, h = label.preferred_size()
    label.rect = Rect(x, y, w, h)
    label.draw(canvas)


def _button_layout(canvas: Canvas, theme: Theme, buttons, x: int, y: int, gap: int = 8) -> None:
    cursor = x
    for button in buttons:
        w, h = button.preferred_size()
        button.rect = Rect(cursor, y, w, h)
        button.draw(canvas)
        cursor += w + gap


def _badge_layout(canvas: Canvas, theme: Theme, badges, x: int, y: int, gap: int = 8) -> None:
    cursor = x
    for badge in badges:
        w, h = badge.preferred_size()
        badge.rect = Rect(cursor, y, w, h)
        badge.draw(canvas)
        cursor += w + gap


def _draw_focus_card(canvas: Canvas, theme: Theme) -> None:
    card = GlassCard(theme)
    card.rect = Rect(32, 78, 430, 400)
    card.draw(canvas)

    x, y, w = card.rect.x + 40, card.rect.y + 40, card.rect.w - 80
    _label(canvas, theme, "Today's focus", TypographyRole.SECTION_TITLE, ColorRole.TEXT, x, y)
    _label(
        canvas,
        theme,
        "Completed rounds only.",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 32,
    )

    _badge_layout(
        canvas,
        theme,
        [
            AetherBadge(theme, "DONE", BadgeTone.SUCCESS),
            AetherBadge(theme, "DUE SOON", BadgeTone.WARNING),
            AetherBadge(theme, "ACTION", BadgeTone.DANGER),
        ],
        x,
        y + 68,
    )

    _label(canvas, theme, "Sound cues", TypographyRole.CONTROL, ColorRole.TEXT, x, y + 124)
    switch = AetherSwitch(theme, True)
    switch.rect = Rect(x + w - 60, y + 116, 60, 40)
    switch.draw(canvas)

    _button_layout(
        canvas,
        theme,
        [
            AetherButton(theme, "Start", ButtonVariant.PRIMARY),
            AetherButton(theme, "Edit", ButtonVariant.SECONDARY),
            AetherButton(theme, "Delete", ButtonVariant.DANGER),
        ],
        x,
        y + 168,
    )

    _label(
        canvas,
        theme,
        "Try buttons and switches.",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 232,
    )
    _label(
        canvas,
        theme,
        "No inner shadow or border",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 260,
    )

    nested = GlassCard(theme)
    nested.set_nesting_depth(2)
    nested.rect = Rect(x - 16, y + 294, w + 32, 46)
    nested.draw(canvas)
    _label(
        canvas,
        theme,
        "Nested layer (depth 2)",
        TypographyRole.CAPTION,
        ColorRole.TEXT,
        x + 10,
        y + 307,
        bold=True,
    )


def _draw_surface_card(canvas: Canvas, theme: Theme) -> None:
    card = GlassCard(theme)
    card.rect = Rect(494, 78, 454, 400)
    card.draw(canvas)

    x, y, w = card.rect.x + 40, card.rect.y + 40, card.rect.w - 80
    _label(canvas, theme, "Surfaces & palettes", TypographyRole.SECTION_TITLE, ColorRole.TEXT, x, y)
    _label(
        canvas,
        theme,
        "Four modes, five paired palettes.",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 32,
    )

    swatch_w = (w - 12) // 2
    swatch_h = 82
    for index, mode in enumerate(
        (SurfaceMode.SOLID, SurfaceMode.MICA, SurfaceMode.FROSTED, SurfaceMode.ULTRA)
    ):
        col, row = index % 2, index // 2
        swatch = GlassCard(theme)
        swatch.set_surface_mode_override(mode)
        swatch.rect = Rect(
            x + col * (swatch_w + 12),
            y + 66 + row * (swatch_h + 12),
            swatch_w,
            swatch_h,
        )
        swatch.draw(canvas)
        _label(
            canvas,
            theme,
            mode.key.upper(),
            TypographyRole.CONTROL,
            ColorRole.TEXT,
            swatch.rect.x + 24,
            swatch.rect.y + 18,
            bold=True,
        )

    _label(
        canvas,
        theme,
        f"Palette: {theme.palette_name.key}",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 264,
    )
    _label(
        canvas,
        theme,
        f"Surface: {theme.surface_mode.key} - alpha: {theme.transparency_level.key}",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 284,
    )
    _label(
        canvas,
        theme,
        f"Density: {theme.density.key}",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 304,
    )
    if theme.backdrop_blur_available:
        backdrop = "Backdrop: static translucency"
    else:
        backdrop = "Backdrop: opaque fallback"
    _label(canvas, theme, backdrop, TypographyRole.CAPTION, ColorRole.MUTED, x, y + 324)


def _draw_state_card(canvas: Canvas, theme: Theme) -> None:
    card = GlassCard(theme)
    card.rect = Rect(32, 494, 916, 238)
    card.draw(canvas)

    x, y = card.rect.x + 40, card.rect.y + 40
    _label(canvas, theme, "Component states", TypographyRole.SECTION_TITLE, ColorRole.TEXT, x, y)
    _label(
        canvas,
        theme,
        "Variants, focus highlight, disabled and badges.",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 32,
    )

    primary = AetherButton(theme, "Primary - focus", ButtonVariant.PRIMARY)
    primary.show_focus_ring = True
    disabled = AetherButton(theme, "Disabled", ButtonVariant.SECONDARY)
    disabled.disabled = True
    _button_layout(
        canvas,
        theme,
        [
            primary,
            AetherButton(theme, "Secondary", ButtonVariant.SECONDARY),
            AetherButton(theme, "Danger", ButtonVariant.DANGER),
            disabled,
        ],
        x,
        y + 64,
        gap=12,
    )

    _badge_layout(
        canvas,
        theme,
        [
            AetherBadge(theme, "DRAFT", BadgeTone.NEUTRAL),
            AetherBadge(theme, "DONE", BadgeTone.SUCCESS),
            AetherBadge(theme, "DUE SOON", BadgeTone.WARNING),
            AetherBadge(theme, "ACTION", BadgeTone.DANGER),
        ],
        x,
        y + 136,
        gap=10,
    )

    _label(
        canvas,
        theme,
        "Reduced transparency",
        TypographyRole.CONTROL,
        ColorRole.TEXT,
        x + 526,
        y + 142,
    )
    switch = AetherSwitch(theme, theme.reduced_transparency)
    switch.rect = Rect(x + 776, y + 130, 60, 40)
    switch.draw(canvas)


def _draw_container_card(canvas: Canvas, theme: Theme) -> None:
    card = GlassCard(theme)
    card.rect = Rect(32, 756, 916, 300)
    card.draw(canvas)

    x, y = card.rect.x + 40, card.rect.y + 40
    _label(canvas, theme, "Container mode & surfaces", TypographyRole.SECTION_TITLE, ColorRole.TEXT, x, y)
    _label(
        canvas,
        theme,
        "ContainerMode defaults OFF; local override wins; reduced -> solid.",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 32,
    )

    _label(
        canvas,
        theme,
        "CONTAINER ON",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 54,
        bold=True,
    )
    _label(
        canvas,
        theme,
        "CONTAINER OFF",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x + 288,
        y + 54,
        bold=True,
    )
    _label(
        canvas,
        theme,
        "REDUCED TRANSPARENCY",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x + 576,
        y + 54,
        bold=True,
    )

    on_card = GlassCard(theme)
    on_card.rect = Rect(x, y + 76, 260, 92)
    on_card.draw(canvas)
    _label(
        canvas,
        theme,
        "GLASS SHELL",
        TypographyRole.CAPTION,
        ColorRole.TEXT,
        x + 24,
        y + 113,
        bold=True,
    )

    off_card = GlassCard(theme)
    off_card.set_container_mode_override(ContainerMode.OFF)
    off_card.rect = Rect(x + 288, y + 76, 260, 92)
    off_card.draw(canvas)
    _label(
        canvas,
        theme,
        "NO SHELL - DEFAULT",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x + 312,
        y + 113,
        bold=True,
    )

    reduced_theme = theme.with_reduced_transparency(True)
    reduced_card = GlassCard(reduced_theme)
    reduced_card.rect = Rect(x + 576, y + 76, 260, 92)
    reduced_card.draw(canvas)
    _label(
        canvas,
        theme,
        "OPAQUE FALLBACK",
        TypographyRole.CAPTION,
        ColorRole.TEXT,
        x + 600,
        y + 113,
        bold=True,
    )


def _draw_controls_card(canvas: Canvas, theme: Theme) -> None:
    card = GlassCard(theme)
    card.rect = Rect(32, 1072, 916, 392)
    card.draw(canvas)

    x, y = card.rect.x + 40, card.rect.y + 40
    _label(canvas, theme, "Interactive controls", TypographyRole.SECTION_TITLE, ColorRole.TEXT, x, y)
    _label(
        canvas,
        theme,
        "Checkbox, radio, slider, progress, alert and tabs.",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 32,
    )

    checks = [
        AetherCheckbox(theme, "Remember", True),
        AetherCheckbox(theme, "Notify", False),
        AetherCheckbox(theme, "Mixed", False),
    ]
    checks[2].set_indeterminate(True)
    bx = x
    for checkbox in checks:
        cw, ch = checkbox.preferred_size()
        checkbox.rect = Rect(bx, y + 64, cw, ch)
        checkbox.draw(canvas)
        bx += cw + 8

    rx = x + 430
    for radio in (
        AetherRadio(theme, "5 MIN", True),
        AetherRadio(theme, "10 MIN", False),
    ):
        rw, rh = radio.preferred_size()
        radio.rect = Rect(rx, y + 64, rw, rh)
        radio.draw(canvas)
        rx += rw + 8

    slider = AetherSlider(theme, 0, 100, 70)
    sw, sh = slider.preferred_size()
    slider.rect = Rect(x, y + 108, sw, sh)
    slider.draw(canvas)

    _label(canvas, theme, "Progress 60%", TypographyRole.CAPTION, ColorRole.MUTED, x + 300, y + 100)
    progress = AetherProgress(theme, 0.6)
    pw, ph = progress.preferred_size()
    progress.rect = Rect(x + 300, y + 122, pw, ph)
    progress.draw(canvas)

    alert = AetherAlert(theme, "Sync failed.\nPlease retry.", AlertTone.DANGER)
    alert.title = "Sync notice"
    aw, ah = alert.preferred_size()
    alert.rect = Rect(x, y + 176, aw, ah)
    alert.draw(canvas)

    tabs = AetherTabs(theme)
    tabs.add_tab("Overview")
    tabs.add_tab("Records")
    tabs.add_tab("Settings")
    tabs.set_selected_index(1)
    tw, th = tabs.preferred_size()
    tabs.rect = Rect(x + 400, y + 176, tw, th)
    tabs.draw(canvas)


def _draw_typography_card(canvas: Canvas, theme: Theme) -> None:
    card = GlassCard(theme)
    card.rect = Rect(32, 1480, 916, 300)
    card.draw(canvas)

    x, y = card.rect.x + 40, card.rect.y + 40
    _label(canvas, theme, "Typography & tones", TypographyRole.SECTION_TITLE, ColorRole.TEXT, x, y)
    _label(
        canvas,
        theme,
        "Roles, semantic colours and bold weights.",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 32,
    )

    _label(canvas, theme, "Display", TypographyRole.DISPLAY, ColorRole.TEXT, x, y + 72)
    _label(
        canvas,
        theme,
        "Section title",
        TypographyRole.SECTION_TITLE,
        ColorRole.TEXT,
        x + 430,
        y + 76,
    )
    _label(canvas, theme, "Page title", TypographyRole.PAGE_TITLE, ColorRole.TEXT, x, y + 132)
    _label(
        canvas,
        theme,
        "Body 16 - top-left light",
        TypographyRole.BODY,
        ColorRole.TEXT,
        x + 430,
        y + 116,
    )
    _label(
        canvas,
        theme,
        "Body 16 - zero dependency",
        TypographyRole.BODY,
        ColorRole.TEXT,
        x,
        y + 172,
    )
    _label(
        canvas,
        theme,
        "Control 14 - GLASS",
        TypographyRole.CONTROL,
        ColorRole.TEXT,
        x + 430,
        y + 150,
        bold=True,
    )
    _label(
        canvas,
        theme,
        "Bitmap 5x7 fallback font",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x + 430,
        y + 180,
    )
    _label(
        canvas,
        theme,
        "Caption 12 - muted",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 200,
    )

    tones = (
        ("PRIMARY", ColorRole.PRIMARY, 0),
        ("ACCENT", ColorRole.ACCENT, 100),
        ("SUCCESS", ColorRole.SUCCESS, 200),
        ("WARNING", ColorRole.WARNING, 300),
        ("DANGER", ColorRole.DANGER, 410),
        ("MUTED", ColorRole.MUTED, 510),
    )
    for text, role, offset in tones:
        _label(
            canvas,
            theme,
            text,
            TypographyRole.CONTROL,
            role,
            x + offset,
            y + 224,
            bold=True,
        )


def _draw_advanced_card(canvas: Canvas, theme: Theme) -> None:
    card = GlassCard(theme)
    card.rect = Rect(32, 1796, 916, 640)
    card.draw(canvas)

    x, y = card.rect.x + 40, card.rect.y + 40
    _label(canvas, theme, "Advanced inputs & overlays", TypographyRole.SECTION_TITLE, ColorRole.TEXT, x, y)
    _label(
        canvas,
        theme,
        "Text fields, select menu, dialog, toast tones and floating surfaces.",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 32,
    )

    field = AetherTextField(theme, "EMAIL ADDRESS")
    fw, fh = field.preferred_size()
    field.rect = Rect(x, y + 64, fw, fh)
    field.draw(canvas)

    value_field = AetherTextField(theme, "")
    value_field.text = "HELLO AETHER"
    value_field.show_focus_ring = True
    vw, vh = value_field.preferred_size()
    value_field.rect = Rect(x + 252, y + 64, vw, vh)
    value_field.draw(canvas)

    select_box = AetherSelect(theme, "CHOOSE...")
    select_box.add_option("ALPHA")
    select_box.add_option("BETA")
    select_box.add_option("GAMMA")
    select_box.select_index(1)
    sw, sh = select_box.preferred_size()
    select_box.rect = Rect(x + 504, y + 64, sw, sh)
    select_box.draw(canvas)

    area = AetherTextArea(theme, "WRITE A NOTE...")
    _, ah = area.preferred_size()
    area.rect = Rect(x, y + 134, 340, ah)
    area.draw(canvas)

    select_box.set_open(True)
    select_box.set_highlighted_index(2)
    mw, mh = select_box.menu_preferred_size()
    select_box.menu_rect = Rect(x + 368, y + 134, mw, mh)
    select_box.draw_menu(canvas)

    dialog = AetherDialog(theme, "CONFIRM", "APPLY CHANGES?")
    dialog.add_action("CANCEL")
    dialog.add_action("APPLY")
    dialog.set_backdrop(DialogBackdrop.STRONG)
    dialog.rect = Rect(x, y + 292, 420, 220)
    dialog.draw(canvas)

    toasts = (
        AetherToast(theme, "INFO: SYNC STARTED", ToastTone.INFO),
        AetherToast(theme, "SUCCESS: SAVED", ToastTone.SUCCESS),
        AetherToast(theme, "WARNING: CHECK INPUT", ToastTone.WARNING),
        AetherToast(theme, "DANGER: SYNC FAILED", ToastTone.DANGER),
    )
    for index, toast in enumerate(toasts):
        toast.rect = Rect(x + 436, y + 292 + index * 68, 384, 64)
        toast.draw(canvas)


def _draw_content_card(canvas: Canvas, theme: Theme) -> None:
    empty = AetherEmptyState(
        theme, "NO RECORDS", "ADD A PATH OR IMPORT\nA FILE TO GET STARTED."
    )
    empty.add_action("IMPORT", ButtonVariant.PRIMARY)
    empty.add_action("LEARN MORE", ButtonVariant.SECONDARY)
    ew, eh = empty.preferred_size()

    stat = AetherStat(theme, "TOTAL ITEMS", "128")
    stat.trend = "12% UP"
    stat.trend_tone = StatusTone.SUCCESS
    stat.meta = "LAST 30 DAYS"
    stat.footer = "UPDATED JUST NOW"
    sw, sh = stat.preferred_size()

    detail = AetherDetailHeader(
        theme,
        "AETHER UI PYTHON",
        "ZERO DEPENDENCY GLASS CONTENT COMPONENTS FOR DETAIL PAGES AND RECORDS.",
    )
    detail.eyebrow = "CONTENT DETAIL"
    detail.add_meta("VERSION 0.1.0")
    detail.add_meta("STANDARD LIBRARY")
    detail.add_meta("PYTHON 3")
    detail.add_action("OPEN", ButtonVariant.PRIMARY)
    detail.add_action("SHARE", ButtonVariant.SECONDARY)
    detail_width = 836
    detail_height = detail.compute_geometry(detail_width).total_height

    summary = AetherSummary(theme, "SCAN SUMMARY")
    summary.note = "JUST FINISHED"
    summary.add_item("IMPORTED", "128")
    summary.add_item_with_meta("SKIPPED", "3", "NEEDS REVIEW", StatusTone.WARNING)
    summary.add_item_with_meta("FAILED", "0", "ALL CLEAR", StatusTone.SUCCESS)
    sumw, sumh = summary.preferred_size()

    empty_tone = AetherEmptyState(
        theme, "NO MATCHES", "TRY A DIFFERENT\nSEARCH TERM."
    )
    empty_tone.icon = EmptyStateIcon.SEARCH
    empty_tone.tone = StatusTone.SUCCESS
    empty_tone.add_action("RESET", ButtonVariant.SECONDARY)
    etw, eth = empty_tone.preferred_size()

    editor = AetherPathListEditor(theme, ["ASSETS/ICONS", "ASSETS/FONTS"])
    editor.hover_index = 0
    pew, peh = editor.preferred_size()

    row1_h = max(eh, sh)
    row2_h = detail_height
    row3_h = max(sumh, eth)
    row4_h = peh
    card_h = 40 + 64 + row1_h + 16 + row2_h + 16 + row3_h + 16 + row4_h + 40

    card = GlassCard(theme)
    card.rect = Rect(32, 2468, 916, card_h)
    card.draw(canvas)

    x, y = card.rect.x + 40, card.rect.y + 40
    _label(
        canvas,
        theme,
        "Content components",
        TypographyRole.SECTION_TITLE,
        ColorRole.TEXT,
        x,
        y,
    )
    _label(
        canvas,
        theme,
        "EmptyState, Stat, Summary, DetailHeader and PathListEditor.",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 32,
    )

    cursor = y + 64
    empty.rect = Rect(x, cursor, ew, eh)
    empty.draw(canvas)
    stat.rect = Rect(x + ew + 16, cursor, sw, sh)
    stat.draw(canvas)
    cursor += row1_h + 16

    detail.rect = Rect(x, cursor, detail_width, detail_height)
    detail.draw(canvas)
    cursor += row2_h + 16

    summary.rect = Rect(x, cursor, sumw, sumh)
    summary.draw(canvas)
    empty_tone.rect = Rect(x + sumw + 16, cursor, min(etw, detail_width - sumw - 16), eth)
    empty_tone.draw(canvas)
    cursor += row3_h + 16

    editor.rect = Rect(x, cursor, detail_width, peh)
    editor.draw(canvas)


def _draw_data_card(canvas: Canvas, theme: Theme) -> None:
    menu = AetherMenu(theme)
    menu.add_item("OPEN")
    menu.add_item("RENAME")
    menu.add_disabled_item("LOCKED")
    menu.add_item("DELETE")
    menu.selected_index = 0
    menu.hover_index = 2
    menu.focus_index = 3
    menu.show_focus_ring = True
    mw, mh = menu.preferred_size()

    table = AetherTable(theme)
    table.add_column("NAME", 280, TableAlign.LEFT)
    table.add_column("SIZE", 150, TableAlign.RIGHT)
    table.add_column("STATE", 150, TableAlign.CENTER)
    table.add_row(["ALPHA", "12 KB", "READY"])
    table.add_row_with_disabled(True, ["BETA", "3 KB", "LOCKED"])
    table.add_row(["GAMMA", "8 KB", "READY"])
    table.select_row(2)
    table.set_hover_row(0)
    table.rect = Rect(0, 0, 612, 0)
    _, th = table.preferred_size()

    code = AetherCodeCard(theme, "QUICKSTART.PY", "python", "")
    code.meta = "STDLIB ONLY"
    code.code = "\n".join(
        [
            "from aether_ui import AetherChart, default_theme",
            "theme = default_theme().with_container_mode(ON)",
            "chart = AetherChart(theme, ChartType.AREA)",
            'chart.set_labels(["JAN", "FEB", "MAR"])',
            'chart.add_series("CPU", [12, 18, float("nan")])',
        ]
    )
    code.copy_hovered = True
    code_w, code_h = code.preferred_size()

    chart = AetherChart(theme, ChartType.LINE)
    chart.title = "LATENCY"
    chart.unit = "MS"
    chart.set_labels(["JAN", "FEB", "MAR", "APR", "MAY", "JUN"])
    chart.add_series("CPU", [12, 18, 15, 22, 19, 24])
    chart.add_series("MEM", [8, 11, 13, 12, 16, 18])
    chart.add_series("IO", [4, 6, 5, float("nan"), 7, 9])
    chart.set_selected_index(5)
    chart_w, chart_h = chart.preferred_size()

    row1_h = max(mh, th)
    inner_w = 836
    card_h = 40 + 64 + row1_h + 16 + code_h + 16 + chart_h + 40
    card = GlassCard(theme)
    card.rect = Rect(32, 3796, 916, card_h)
    card.draw(canvas)

    x, y = card.rect.x + 40, card.rect.y + 40
    _label(
        canvas,
        theme,
        "Data display components",
        TypographyRole.SECTION_TITLE,
        ColorRole.TEXT,
        x,
        y,
    )
    _label(
        canvas,
        theme,
        "Menu, Table, CodeCard and Chart with ContainerMode OFF/ON local overrides.",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 32,
    )

    cursor = y + 64
    menu.rect = Rect(x, cursor, mw, mh)
    menu.draw(canvas)
    table.rect = Rect(x + mw + 16, cursor, inner_w - mw - 16, max(th, row1_h))
    table.draw(canvas)
    cursor += row1_h + 16

    code.rect = Rect(x, cursor, inner_w, code_h)
    code.draw(canvas)
    cursor += code_h + 16

    chart.rect = Rect(x, cursor, inner_w, chart_h)
    chart.draw(canvas)


def _draw_layout_loading_card(canvas: Canvas, theme: Theme) -> None:
    card = GlassCard(theme)
    card.rect = Rect(32, 4820, 916, 990)
    card.draw(canvas)

    x, y = card.rect.x + 40, card.rect.y + 40
    _label(
        canvas,
        theme,
        "Layout, drawer, skeleton & spinner",
        TypographyRole.SECTION_TITLE,
        ColorRole.TEXT,
        x,
        y,
    )
    _label(
        canvas,
        theme,
        "Topbar, bottombar, sidebar, side drawer, skeletons and loading spinners.",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 32,
    )

    cursor = y + 64
    topbar = AetherTopbar(theme)
    topbar.add_child("AETHER")
    topbar.add_child("DOCS", 72, 0)
    topbar.add_child("SETTINGS", 112, 0)
    topbar.add_child("PROFILE", 104, 0)
    topbar.rect = Rect(x, cursor, 836, 96)
    topbar.draw(canvas)

    bar_row = cursor + 108
    bottombar = AetherBottombar(theme)
    bottombar.add_child("READY")
    bottombar.add_child("SYNCED")
    bottombar.add_child("V0.1.0", 80, 28)
    bottombar.rect = Rect(x, bar_row, 520, 96)
    bottombar.draw(canvas)

    sidebar = AetherSidebar(theme)
    sidebar.add_child("OVERVIEW")
    sidebar.add_child("PROJECTS")
    sidebar.add_child("ASSETS")
    sidebar.add_child("SETTINGS")
    sidebar.tint = ColorRole.IRIS
    sidebar.pair = ColorRole.IRIS
    sidebar.rect = Rect(x + 536, bar_row, 300, 260)
    sidebar.draw(canvas)
    cursor = bar_row + 260 + 16

    right = AetherDrawer(theme, "QUEUE", "TRACK ONE\nTRACK TWO\nTRACK THREE")
    right.add_footer_action("CLOSE", ButtonVariant.SECONDARY)
    right.add_footer_action("PLAY", ButtonVariant.PRIMARY)
    right.rect = Rect(x, cursor, 410, 254)
    right.draw(canvas)

    left = AetherDrawer(
        theme,
        "FILTERS",
        "FILTER OPTIONS STAY VISIBLE WITHOUT THE CONTAINER SHELL.",
    )
    left.set_side(DrawerSide.LEFT)
    left.set_container_mode_override(ContainerMode.OFF)
    left.hovered = True
    left.add_footer_action("RESET", ButtonVariant.SECONDARY)
    left.add_footer_action("APPLY", ButtonVariant.PRIMARY)
    left.rect = Rect(x + 426, cursor, 410, 254)
    left.draw(canvas)
    cursor += 254 + 16

    block = AetherSkeleton(theme, SkeletonKind.BLOCK)
    block.rect = Rect(x, cursor, 240, 120)
    block.set_shimmer_progress(0.55)
    block.draw(canvas)

    circle = AetherSkeleton(theme, SkeletonKind.CIRCLE)
    circle.rect = Rect(x + 256, cursor + 16, 40, 40)
    circle.draw(canvas)
    for index, bar_width in enumerate((192, 150, 110)):
        bar = AetherSkeleton(theme, SkeletonKind.TEXT)
        bar.rect = Rect(x + 312, cursor + 20 + index * 24, bar_width, 12)
        if index == 0:
            bar.set_shimmer_progress(0.55)
        bar.draw(canvas)
    cursor += 120 + 14

    showcase_spinners = (
        ("ORBIT", SpinnerVariant.ORBIT, 35, 0.35),
        ("PRISM", SpinnerVariant.PRISM, 20, 0.25),
        ("FOLD", SpinnerVariant.FOLD, 0, 0.35),
        ("ECHO", SpinnerVariant.ECHO, 40, 0.25),
    )
    for index, (name, variant, angle, progress) in enumerate(showcase_spinners):
        spinner = AetherSpinner(theme, variant)
        spinner.set_size(32)
        spinner.angle = angle
        spinner.progress = progress
        spinner.rect = Rect(x + index * 140, cursor, 32, 32)
        spinner.draw(canvas)
        _label(
            canvas,
            theme,
            name,
            TypographyRole.CAPTION,
            ColorRole.MUTED,
            x + index * 140,
            cursor + 40,
        )


def _draw_content_panel_card(canvas: Canvas, theme: Theme) -> None:
    card = GlassCard(theme)
    card.rect = Rect(32, 5826, 916, 616)
    card.draw(canvas)

    x, y = card.rect.x + 40, card.rect.y + 40
    _label(
        canvas,
        theme,
        "Content panel",
        TypographyRole.SECTION_TITLE,
        ColorRole.TEXT,
        x,
        y,
    )
    _label(
        canvas,
        theme,
        "Title, wrapped body and aligned action rows with ContainerMode OFF/ON overrides.",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        x,
        y + 32,
    )

    cursor = y + 64
    panel_left = AetherContentPanel(
        theme,
        "CONTENT PANEL",
        "TITLE, WRAPPED BODY AND ACTION ROWS ALIGNED LEFT, CENTER OR RIGHT.",
    )
    panel_left.add_action("PRIMARY", ButtonVariant.PRIMARY)
    panel_left.add_action("SECOND", ButtonVariant.SECONDARY)
    panel_left.set_align(ContentAlign.LEFT)
    panel_left.rect = Rect(x, cursor, 410, 236)
    panel_left.draw(canvas)

    panel_center = AetherContentPanel(
        theme,
        "CENTERED",
        "AUTO-WRAPPED COPY WITH CENTERED ACTIONS AND LOCAL OVERRIDES.",
    )
    panel_center.add_action("CANCEL", ButtonVariant.SECONDARY)
    panel_center.add_action("APPLY", ButtonVariant.PRIMARY)
    panel_center.set_align(ContentAlign.CENTER)
    panel_center.rect = Rect(x + 426, cursor, 410, 236)
    panel_center.draw(canvas)
    cursor += 236 + 16

    panel_right = AetherContentPanel(
        theme,
        "RIGHT ALIGNED",
        "BODY LINES AND ACTION ROWS SNAP TO THE RIGHT CONTENT EDGE.",
    )
    panel_right.add_action("DISMISS", ButtonVariant.SECONDARY)
    panel_right.add_action("CONFIRM", ButtonVariant.PRIMARY)
    panel_right.set_align(ContentAlign.RIGHT)
    panel_right.rect = Rect(x, cursor, 410, 220)
    panel_right.draw(canvas)

    panel_off = AetherContentPanel(
        theme,
        "CONTAINER OFF",
        "SHELL OFF: CONTENT STAYS VISIBLE WITHOUT THE CONTAINER SURFACE.",
    )
    panel_off.add_action("RESET", ButtonVariant.SECONDARY)
    panel_off.add_action("SAVE", ButtonVariant.PRIMARY)
    panel_off.set_align(ContentAlign.LEFT)
    panel_off.set_container_mode_override(ContainerMode.OFF)
    panel_off.rect = Rect(x + 426, cursor, 410, 220)
    panel_off.draw(canvas)


def render_showcase(theme: Optional[Theme] = None) -> Canvas:
    if theme is None:
        theme = default_theme()
    canvas = Canvas(SHOWCASE_WIDTH, SHOWCASE_HEIGHT)
    paint_ambient_background(canvas, SHOWCASE_WIDTH, SHOWCASE_HEIGHT, theme)

    _label(
        canvas,
        theme,
        "Aether UI - Python " + LIBRARY_VERSION,
        TypographyRole.PAGE_TITLE,
        ColorRole.TEXT,
        40,
        18,
    )
    _label(
        canvas,
        theme,
        "Zero-dep stdlib glass - top-left light - no borders",
        TypographyRole.CAPTION,
        ColorRole.MUTED,
        40,
        54,
    )

    _draw_focus_card(canvas, theme)
    _draw_surface_card(canvas, theme)
    _draw_state_card(canvas, theme)
    _draw_container_card(canvas, theme)
    _draw_controls_card(canvas, theme)
    _draw_typography_card(canvas, theme)
    _draw_advanced_card(canvas, theme)
    _draw_content_card(canvas, theme)
    _draw_data_card(canvas, theme)
    _draw_layout_loading_card(canvas, theme)
    _draw_content_panel_card(canvas, theme)
    return canvas


def main(argv=None) -> int:
    try:
        options = parse_args(sys.argv[1:] if argv is None else argv)
    except ValueError as exc:
        print("showcase: " + str(exc), file=sys.stderr)
        return 1
    if options["help"]:
        print(USAGE, file=sys.stderr)
        return 0
    theme = build_theme(options["dark"], options["fallback"], options["palette"])
    canvas = render_showcase(theme)
    png_bytes = canvas.to_png_bytes()
    out_path = options["out"]
    if out_path == "" or out_path == "-":
        sys.stdout.buffer.write(png_bytes)
        return 0
    directory = os.path.dirname(os.path.abspath(out_path))
    if directory:
        os.makedirs(directory, exist_ok=True)
    with open(out_path, "wb") as handle:
        handle.write(png_bytes)
    print("Exported showcase to " + os.path.abspath(out_path))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
