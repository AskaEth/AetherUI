# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Platform-neutral Aether Mist design values mirrored from foundations/tokens.json.

Every constant cites its token source path so the mapping stays auditable.
"""

from __future__ import annotations

from dataclasses import dataclass
from enum import IntEnum

from .color import Color, parse_hex

# tokens.name / tokens.version
DESIGN_LANGUAGE_NAME = "Aether Mist"
DESIGN_LANGUAGE_VERSION = "0.1.0"
LIBRARY_VERSION = "0.1.0"
TOKENS_SOURCE = "foundations/tokens.json"

# tokens.radius
RADIUS_SM = 8
RADIUS_MD = 12
RADIUS_LG = 16
RADIUS_XL = 24

# tokens.radiusModes.subtle / none
RADIUS_SUBTLE_PANEL = 10
RADIUS_SUBTLE_CONTROL = 6
RADIUS_SUBTLE_MICRO = 3
RADIUS_NONE = 0

# tokens.spacing
SPACING = (4, 8, 12, 16, 24, 32, 48)

# tokens.themes.light.highlight / dark.highlight
HIGHLIGHT_COLOR_LIGHT = parse_hex("#ffffff")
HIGHLIGHT_OPACITY_LIGHT = 0.18
HIGHLIGHT_COLOR_DARK = parse_hex("#e6eaff")
HIGHLIGHT_OPACITY_DARK = 0.04

# tokens.lighting
HIGHLIGHT_END = 0.56
LIGHTING_SOURCE = "topLeft"

# tokens.ambient
AMBIENT_BLUR_REFERENCE = 48
AMBIENT_WASH_START = 0.12
AMBIENT_WASH_MIDDLE = 0.05
AMBIENT_WASH_END = 0.14

# tokens.controlGlass
CONTROL_GLASS_ACTION_OPACITY = 0.84
CONTROL_GLASS_STATUS_OPACITY = 0.86
CONTROL_GLASS_TRACK_OPACITY = 0.84
CONTROL_GLASS_LIGHT_ACTION_INK = parse_hex("#042a53")
CONTROL_GLASS_LIGHT_DANGER_INK = parse_hex("#891939")
CONTROL_GLASS_LIGHT_TRACK_INK = parse_hex("#111b33")
CONTROL_GLASS_DARK_ACTION_INK = parse_hex("#d3edff")
CONTROL_GLASS_DARK_DANGER_INK = parse_hex("#ffa9b7")
CONTROL_GLASS_DARK_TRACK_INK = parse_hex("#f2f5ff")

# tokens.reducedTransparency
REDUCED_BLUR = 0
REDUCED_FILL_OPACITY = 1.0

# tokens.surfaceModes.nestedLayers
NESTED_MAX_DEPTH = 3


class ThemeMode(IntEnum):
    """tokens.defaults.theme / paletteApi.themes."""

    LIGHT = 0
    DARK = 1

    @property
    def key(self) -> str:
        return "dark" if self == ThemeMode.DARK else "light"

    @classmethod
    def from_key(cls, key: str) -> "ThemeMode":
        return ThemeMode.DARK if str(key).lower() == "dark" else ThemeMode.LIGHT


class PaletteName(IntEnum):
    """Five paired palettes (tokens.paletteApi.values)."""

    DEFAULT = 0
    ICE = 1
    BLUSH = 2
    TWILIGHT = 3
    MIDNIGHT = 4

    @property
    def key(self) -> str:
        return PALETTE_KEYS[int(self)]

    @property
    def label(self) -> str:
        return PALETTE_LABELS[int(self)]

    @classmethod
    def from_key(cls, key: str) -> "PaletteName":
        return palette_name_from_key(key)


PALETTE_KEYS = ("default", "ice", "blush", "twilight", "midnight")
PALETTE_LABELS = ("蓝白粉", "冰雾蓝", "粉紫雾", "红蓝暮光", "深夜蓝粉")


def palette_name_from_key(key: str) -> PaletteName:
    """Resolve unknown or empty keys to the default palette (paletteApi.unknownValue)."""
    folded = str(key).lower()
    for index, candidate in enumerate(PALETTE_KEYS):
        if candidate == folded:
            return PaletteName(index)
    return PaletteName.DEFAULT


def theme_mode_from_key(key: str) -> ThemeMode:
    return ThemeMode.from_key(key)


class ColorRole(IntEnum):
    """The 26 semantic colour roles in tokens.palettes.* order."""

    BG = 0
    SURFACE = 1
    TEXT = 2
    MUTED = 3
    BORDER = 4
    LINE = 5
    PRIMARY = 6
    ON_PRIMARY = 7
    SOFT = 8
    ACCENT = 9
    SUCCESS = 10
    SUCCESS_SOFT = 11
    WARNING = 12
    WARNING_SOFT = 13
    DANGER = 14
    DANGER_SOFT = 15
    ON_DANGER = 16
    MIST = 17
    IRIS = 18
    PEACH = 19
    MINT = 20
    ACTION_TINT = 21
    DATA_BLUE = 22
    DATA_ROSE = 23
    DATA_TEAL = 24
    DATA_SLATE = 25


COLOR_ROLE_KEYS = (
    "bg",
    "surface",
    "text",
    "muted",
    "border",
    "line",
    "primary",
    "onPrimary",
    "soft",
    "accent",
    "success",
    "successSoft",
    "warning",
    "warningSoft",
    "danger",
    "dangerSoft",
    "onDanger",
    "mist",
    "iris",
    "peach",
    "mint",
    "actionTint",
    "dataBlue",
    "dataRose",
    "dataTeal",
    "dataSlate",
)
COLOR_ROLE_COUNT = len(COLOR_ROLE_KEYS)


def color_role_json_key(role: ColorRole) -> str:
    try:
        return COLOR_ROLE_KEYS[int(role)]
    except (IndexError, ValueError):
        return ""


def color_role_from_json_key(key: str):
    """Return (ColorRole, True) when key is known, else (ColorRole.BG, False)."""
    for index, candidate in enumerate(COLOR_ROLE_KEYS):
        if candidate == key:
            return ColorRole(index), True
    return ColorRole.BG, False


# tokens.palettes[palette][theme][role] — 5 x 2 x 26 hex values generated from
# foundations/tokens.json. Order: palette (default, ice, blush, twilight, midnight)
# x theme (light, dark) x role (COLOR_ROLE_KEYS order).
PALETTE_HEX = (
    # default
    (
        # default/light
        (
            "#f8fbfd", "#ffffff", "#202b3b", "#334256", "#dce6ef", "#43556a",
            "#20577f", "#ffffff", "#edf5fa", "#77324e", "#07553d", "#eaf6f0",
            "#693900", "#fff4df", "#891939", "#fff0f2", "#ffffff", "#cbe7f5",
            "#e5dff0", "#f3d5de", "#d6eaf2", "#042a53", "#245f91", "#98425e",
            "#1e6a62", "#53506f",
        ),
        # default/dark
        (
            "#0d1219", "#151d27", "#edf3f8", "#dce7f1", "#354452", "#c1d5e7",
            "#b3daff", "#091b2a", "#1d2b37", "#ffcfdd", "#83d8b6", "#18372e",
            "#f2c77f", "#3c3020", "#ffa9b7", "#40232b", "#34151c", "#28536c",
            "#393746", "#563341", "#273f51", "#d3edff", "#a7d2fa", "#f0afc7",
            "#96d9ca", "#c5c2e5",
        ),
    ),
    # ice
    (
        # ice/light
        (
            "#f7fbfd", "#ffffff", "#202b3b", "#334256", "#dce6ef", "#43556a",
            "#145970", "#ffffff", "#eaf4f9", "#114b62", "#07553d", "#eaf6f0",
            "#693900", "#fff4df", "#891939", "#fff0f2", "#ffffff", "#c5e7f5",
            "#dce7f0", "#ecdde2", "#d6eaf2", "#002f43", "#195c78", "#98536a",
            "#276b71", "#4c5e70",
        ),
        # ice/dark
        (
            "#0c131a", "#151d27", "#edf3f8", "#dce7f1", "#354452", "#c1d5e7",
            "#a4e0f6", "#091b2a", "#1a2c37", "#b8edff", "#83d8b6", "#18372e",
            "#f2c77f", "#3c3020", "#ffa9b7", "#40232b", "#34151c", "#24566f",
            "#303d48", "#46343a", "#273f51", "#cff7ff", "#a6e3f4", "#f1b9cd",
            "#98ddd5", "#bfd0df",
        ),
    ),
    # blush
    (
        # blush/light
        (
            "#fcf9fb", "#ffffff", "#202b3b", "#334256", "#dce6ef", "#43556a",
            "#843859", "#ffffff", "#f7eef3", "#603a73", "#07553d", "#eaf6f0",
            "#693900", "#fff4df", "#891939", "#fff0f2", "#ffffff", "#d6e7f2",
            "#e8d8e5", "#f2d5e0", "#d6eaf2", "#4b0d2c", "#3c6280", "#793c60",
            "#8a574d", "#594b71",
        ),
        # blush/dark
        (
            "#151116", "#1d1720", "#f6edf3", "#e6dbe3", "#493847", "#d4c0d0",
            "#fac3db", "#32121f", "#30232d", "#e8ceff", "#83d8b6", "#18372e",
            "#f2c77f", "#3c3020", "#ffa9b7", "#40232b", "#34151c", "#314958",
            "#493747", "#593448", "#273f51", "#ffe1f0", "#b5d9f4", "#efb5d1",
            "#f0c3a1", "#d2c0e6",
        ),
    ),
    # twilight
    (
        # twilight/light
        (
            "#fafafc", "#ffffff", "#202b3b", "#334256", "#dce6ef", "#43556a",
            "#2b5080", "#ffffff", "#eef1f7", "#832a35", "#07553d", "#eaf6f0",
            "#693900", "#fff4df", "#891939", "#fff0f2", "#ffffff", "#cedced",
            "#e4e0eb", "#f0d9dd", "#d6eaf2", "#14285b", "#285789", "#994149",
            "#3e6d66", "#564d76",
        ),
        # twilight/dark
        (
            "#101219", "#171923", "#f0f2f8", "#dce0ed", "#3b4051", "#bdc7df",
            "#b2ceff", "#102036", "#242b39", "#ffcbc7", "#83d8b6", "#18372e",
            "#f2c77f", "#3c3020", "#ffa9b7", "#40232b", "#34151c", "#354b67",
            "#383744", "#56313c", "#273f51", "#d9e8ff", "#adcbf3", "#ffc2bc",
            "#9fe0d3", "#d0c8ee",
        ),
    ),
    # midnight
    (
        # midnight/light
        (
            "#f7f9fc", "#ffffff", "#202b3b", "#334256", "#dce6ef", "#43556a",
            "#214569", "#ffffff", "#ecf1f6", "#743049", "#07553d", "#eaf6f0",
            "#693900", "#fff4df", "#891939", "#fff0f2", "#ffffff", "#cfdfed",
            "#dfdde8", "#f0d6df", "#d6eaf2", "#0c2240", "#294e78", "#934259",
            "#286b66", "#56516c",
        ),
        # midnight/dark
        (
            "#090d13", "#121820", "#f0f3f8", "#dce4ed", "#333e4a", "#bdcad8",
            "#ffbcd5", "#2a1320", "#182530", "#bbdfff", "#83d8b6", "#18372e",
            "#f2c77f", "#3c3020", "#ffa9b7", "#40232b", "#34151c", "#23465f",
            "#302f3b", "#4d2c39", "#273f51", "#ffe0ec", "#b5d9f4", "#f4bad2",
            "#9fdfcf", "#d0c4e8",
        ),
    ),
)


class SurfaceMode(IntEnum):
    """Surface material axis (tokens.surfaceModes.modes)."""

    SOLID = 0
    MICA = 1
    FROSTED = 2
    ULTRA = 3

    @property
    def _info(self) -> "_SurfaceModeInfo":
        return _SURFACE_MODE_INFOS[int(self)]

    @property
    def key(self) -> str:
        return self._info.key

    @property
    def label_zh(self) -> str:
        return self._info.label_zh

    @property
    def label_en(self) -> str:
        return self._info.label_en

    @property
    def blur_radius(self) -> int:
        return self._info.blur

    @property
    def action_control_opacity(self) -> float:
        return self._info.action_opacity

    @property
    def status_control_opacity(self) -> float:
        return self._info.status_opacity

    @property
    def layer_opacity_step(self) -> float:
        return self._info.layer_opacity_step

    def opacity(self, mode: ThemeMode) -> float:
        info = self._info
        return info.dark_opacity if mode == ThemeMode.DARK else info.light_opacity

    def hover_overlay_opacity(self, mode: ThemeMode) -> float:
        info = self._info
        return info.dark_hover if mode == ThemeMode.DARK else info.light_hover


@dataclass(frozen=True)
class _SurfaceModeInfo:
    key: str
    label_zh: str
    label_en: str
    blur: int
    light_opacity: float
    dark_opacity: float
    action_opacity: float
    status_opacity: float
    layer_opacity_step: float
    light_hover: float
    dark_hover: float


_SURFACE_MODE_INFOS = (
    _SurfaceModeInfo("solid", "纯色", "Solid", 0, 1.0, 1.0, 1.0, 1.0, 0.0, 0.12, 0.14),
    _SurfaceModeInfo("mica", "云母", "Mica", 10, 0.84, 0.88, 0.92, 0.92, 0.06, 0.12, 0.14),
    _SurfaceModeInfo("frosted", "磨砂玻璃", "Frosted glass", 20, 0.40, 0.52, 0.86, 0.86, 0.08, 0.08, 0.10),
    _SurfaceModeInfo("ultra", "高透玻璃", "Ultra-clear glass", 28, 0.18, 0.30, 0.82, 0.82, 0.06, 0.06, 0.07),
)


def surface_mode_from_key(key: str) -> SurfaceMode:
    folded = str(key).lower()
    for index, info in enumerate(_SURFACE_MODE_INFOS):
        if info.key == folded:
            return SurfaceMode(index)
    return SurfaceMode.FROSTED


class TransparencyLevel(IntEnum):
    """Transparency profile axis (tokens.transparencyLevels + reducedTransparency)."""

    MICA = 0
    FROSTED = 1
    ULTRA = 2
    REDUCED = 3

    @property
    def _info(self) -> "_TransparencyInfo":
        return _TRANSPARENCY_INFOS[int(self)]

    @property
    def key(self) -> str:
        return self._info.key

    @property
    def label_zh(self) -> str:
        return self._info.label_zh

    @property
    def label_en(self) -> str:
        return self._info.label_en

    @property
    def is_reduced(self) -> bool:
        return self == TransparencyLevel.REDUCED

    @property
    def wash_start_opacity(self) -> float:
        return self._info.wash_start

    @property
    def wash_middle_opacity(self) -> float:
        return self._info.wash_middle

    @property
    def wash_end_opacity(self) -> float:
        return self._info.wash_end

    @property
    def dialog_backdrop_opacity(self) -> float:
        return self._info.dialog_backdrop

    def _pick(self, pair, mode: ThemeMode) -> float:
        return pair[1] if mode == ThemeMode.DARK else pair[0]

    def soft_opacity(self, mode: ThemeMode) -> float:
        return self._pick(self._info.soft, mode)

    def frosted_opacity(self, mode: ThemeMode) -> float:
        return self._pick(self._info.frosted, mode)

    def glass_opacity(self, mode: ThemeMode) -> float:
        return self._pick(self._info.glass, mode)

    def action_opacity(self, mode: ThemeMode) -> float:
        return self._pick(self._info.action, mode)

    def status_opacity(self, mode: ThemeMode) -> float:
        return self._pick(self._info.status, mode)

    def track_opacity(self, mode: ThemeMode) -> float:
        return self._pick(self._info.track, mode)

    def table_head_opacity(self, mode: ThemeMode) -> float:
        return self._pick(self._info.table_head, mode)

    def table_row_opacity(self, mode: ThemeMode) -> float:
        return self._pick(self._info.table_row, mode)

    def table_hover_opacity(self, mode: ThemeMode) -> float:
        return self._pick(self._info.table_hover, mode)


@dataclass(frozen=True)
class _TransparencyInfo:
    key: str
    label_zh: str
    label_en: str
    soft: tuple[float, float]
    frosted: tuple[float, float]
    glass: tuple[float, float]
    action: tuple[float, float]
    status: tuple[float, float]
    track: tuple[float, float]
    table_head: tuple[float, float]
    table_row: tuple[float, float]
    table_hover: tuple[float, float]
    wash_start: float
    wash_middle: float
    wash_end: float
    dialog_backdrop: float


_TRANSPARENCY_INFOS = (
    _TransparencyInfo(
        "mica", "默认 · 云母", "Mica · Default",
        (0.94, 0.94), (0.78, 0.84), (0.68, 0.76),
        (0.84, 0.88), (0.86, 0.86), (0.84, 0.84),
        (0.76, 0.82), (0.72, 0.76), (0.12, 0.14),
        0.12, 0.05, 0.14, 0.42,
    ),
    _TransparencyInfo(
        "frosted", "半透明磨砂", "Frosted",
        (0.90, 0.92), (0.52, 0.62), (0.42, 0.54),
        (0.65, 0.72), (0.64, 0.70), (0.62, 0.66),
        (0.58, 0.64), (0.48, 0.56), (0.08, 0.10),
        0.10, 0.04, 0.12, 0.34,
    ),
    _TransparencyInfo(
        "ultra", "超高透明磨砂", "Ultra-clear frosted",
        (0.82, 0.86), (0.28, 0.38), (0.20, 0.30),
        (0.40, 0.46), (0.38, 0.44), (0.36, 0.42),
        (0.36, 0.42), (0.28, 0.34), (0.06, 0.07),
        0.08, 0.03, 0.10, 0.26,
    ),
    _TransparencyInfo(
        "reduced", "降低透明", "Reduced transparency",
        (1.0, 1.0), (1.0, 1.0), (1.0, 1.0),
        (1.0, 1.0), (1.0, 1.0), (1.0, 1.0),
        (1.0, 1.0), (1.0, 1.0), (0.12, 0.14),
        0.12, 0.05, 0.14, 0.42,
    ),
)


def transparency_level_from_key(key: str) -> TransparencyLevel:
    folded = str(key).lower()
    for index, info in enumerate(_TRANSPARENCY_INFOS):
        if info.key == folded:
            return TransparencyLevel(index)
    return TransparencyLevel.MICA


class ContainerMode(IntEnum):
    """Mirrors the Web data-ae-container switch; default is OFF."""

    OFF = 0
    ON = 1

    @property
    def key(self) -> str:
        return "on" if self == ContainerMode.ON else "off"

    @classmethod
    def from_key(cls, key: str) -> "ContainerMode":
        return cls.ON if str(key).lower() == "on" else cls.OFF


def container_mode_from_key(key: str) -> ContainerMode:
    return ContainerMode.from_key(key)


class Orientation(IntEnum):
    """Layout direction for tabs and grouped controls (Web data-ae-orientation)."""

    HORIZONTAL = 0
    VERTICAL = 1

    @property
    def key(self) -> str:
        return "vertical" if self == Orientation.VERTICAL else "horizontal"

    @classmethod
    def from_key(cls, key: str) -> "Orientation":
        return cls.VERTICAL if str(key).strip().lower() == "vertical" else cls.HORIZONTAL


def orientation_from_key(key: str) -> Orientation:
    return Orientation.from_key(key)


class RadiusMode(IntEnum):
    """Global/local radius grade (tokens.radiusModes)."""

    DEFAULT = 0
    SUBTLE = 1
    NONE = 2

    @property
    def key(self) -> str:
        if self == RadiusMode.SUBTLE:
            return "subtle"
        if self == RadiusMode.NONE:
            return "none"
        return "default"

    @classmethod
    def from_key(cls, key: str) -> "RadiusMode":
        folded = str(key).lower()
        if folded == "subtle":
            return cls.SUBTLE
        if folded == "none":
            return cls.NONE
        return cls.DEFAULT


def radius_mode_from_key(key: str) -> RadiusMode:
    return RadiusMode.from_key(key)


class RadiusShape(IntEnum):
    PANEL = 0
    CONTROL = 1
    MICRO = 2

    def radius(self, mode: RadiusMode) -> int:
        if mode == RadiusMode.SUBTLE:
            if self == RadiusShape.PANEL:
                return RADIUS_SUBTLE_PANEL
            if self == RadiusShape.CONTROL:
                return RADIUS_SUBTLE_CONTROL
            return RADIUS_SUBTLE_MICRO
        if mode == RadiusMode.NONE:
            return RADIUS_NONE
        if self == RadiusShape.PANEL:
            return RADIUS_XL
        if self == RadiusShape.CONTROL:
            return RADIUS_MD
        return RADIUS_SM


class Density(IntEnum):
    """Spacing metrics (tokens.density)."""

    COMPACT = 0
    COMFORTABLE = 1
    SPACIOUS = 2

    @property
    def _info(self) -> "_DensityInfo":
        return _DENSITY_INFOS[int(self)]

    @property
    def key(self) -> str:
        return self._info.key

    @property
    def control_height(self) -> int:
        return self._info.control_height

    @property
    def card_padding(self) -> int:
        return self._info.card_padding


@dataclass(frozen=True)
class _DensityInfo:
    key: str
    control_height: int
    card_padding: int


_DENSITY_INFOS = (
    _DensityInfo("compact", 36, 16),
    _DensityInfo("comfortable", 40, 24),
    _DensityInfo("spacious", 44, 32),
)


def density_from_key(key: str) -> Density:
    folded = str(key).lower()
    for index, info in enumerate(_DENSITY_INFOS):
        if info.key == folded:
            return Density(index)
    return Density.COMFORTABLE


# tokens.typography.font
FONT_CANDIDATES = (
    "system-ui",
    "-apple-system",
    "Segoe UI",
    "PingFang SC",
    "Microsoft YaHei",
    "sans-serif",
)


class TypographyRole(IntEnum):
    """tokens.typography.roles."""

    DISPLAY = 0
    PAGE_TITLE = 1
    SECTION_TITLE = 2
    BODY = 3
    CONTROL = 4
    CAPTION = 5

    @property
    def _info(self) -> "_TypographyInfo":
        return _TYPOGRAPHY_INFOS[int(self)]

    @property
    def key(self) -> str:
        return self._info.key

    @property
    def size(self) -> int:
        return self._info.size

    @property
    def line_height(self) -> int:
        return self._info.line_height

    @property
    def weight(self) -> int:
        return self._info.weight


@dataclass(frozen=True)
class _TypographyInfo:
    key: str
    size: int
    line_height: int
    weight: int


_TYPOGRAPHY_INFOS = (
    _TypographyInfo("display", 40, 52, 700),
    _TypographyInfo("pageTitle", 28, 38, 650),
    _TypographyInfo("sectionTitle", 20, 28, 650),
    _TypographyInfo("body", 16, 26, 400),
    _TypographyInfo("control", 14, 20, 500),
    _TypographyInfo("caption", 12, 18, 400),
)


class ButtonVariant(IntEnum):
    PRIMARY = 0
    SECONDARY = 1
    DANGER = 2


class BadgeTone(IntEnum):
    NEUTRAL = 0
    SUCCESS = 1
    WARNING = 2
    DANGER = 3


class AlertTone(IntEnum):
    """Alert banner tone (mirrors Go AlertTone)."""

    INFO = 0
    SUCCESS = 1
    WARNING = 2
    DANGER = 3


# tokens.motion (durations in milliseconds)
MOTION_FAST_MS = 140
MOTION_SLOW_MS = 220
MOTION_REDUCED_MS = 0
MOTION_PRESS_SCALE = 0.98
MOTION_PRESS_DURATION = 80
MOTION_EASE = (0.2, 0.8, 0.2, 1.0)
MOTION_RELEASE_EASE = (0.22, 1.4, 0.42, 1.0)


def motion_fast_ms_for(reduced: bool) -> int:
    return MOTION_REDUCED_MS if reduced else MOTION_FAST_MS


def motion_slow_ms_for(reduced: bool) -> int:
    return MOTION_REDUCED_MS if reduced else MOTION_SLOW_MS


def motion_press_duration_for(reduced: bool) -> int:
    return MOTION_REDUCED_MS if reduced else MOTION_PRESS_DURATION


def motion_press_scale_for(reduced: bool) -> float:
    return 1.0 if reduced else MOTION_PRESS_SCALE


@dataclass(frozen=True)
class ShadowSpec:
    """One shadow layer from themes.*.shadow, shadowFloat or shadowDirectional."""

    x: float
    y: float
    blur: float
    spread: float
    opacity: float
    color: Color


SHADOWS_LIGHT = (
    ShadowSpec(1, 3, 8, 0, 0.04, parse_hex("#272c5f")),
    ShadowSpec(4, 12, 32, -8, 0.09, parse_hex("#272c5f")),
)
SHADOWS_DARK = (
    ShadowSpec(1, 3, 8, 0, 0.12, parse_hex("#040618")),
    ShadowSpec(4, 12, 32, -8, 0.22, parse_hex("#040618")),
)
SHADOWS_FLOAT_LIGHT = (
    ShadowSpec(2, 5, 14, 0, 0.06, parse_hex("#272c5f")),
    ShadowSpec(6, 20, 56, -10, 0.15, parse_hex("#272c5f")),
)
SHADOWS_FLOAT_DARK = (
    ShadowSpec(2, 5, 14, 0, 0.18, parse_hex("#040618")),
    ShadowSpec(6, 20, 56, -10, 0.38, parse_hex("#040618")),
)
SHADOW_DIRECTIONAL_LIGHT = ShadowSpec(2, 6, 16, -8, 0.22, parse_hex("#2a4870"))
SHADOW_DIRECTIONAL_DARK = ShadowSpec(2, 6, 16, -8, 0.42, parse_hex("#030c19"))


def shadows(mode: ThemeMode):
    return SHADOWS_DARK if mode == ThemeMode.DARK else SHADOWS_LIGHT


def shadows_float(mode: ThemeMode):
    return SHADOWS_FLOAT_DARK if mode == ThemeMode.DARK else SHADOWS_FLOAT_LIGHT


def shadow_directional(mode: ThemeMode) -> ShadowSpec:
    return SHADOW_DIRECTIONAL_DARK if mode == ThemeMode.DARK else SHADOW_DIRECTIONAL_LIGHT


def highlight_color(mode: ThemeMode) -> Color:
    return HIGHLIGHT_COLOR_DARK if mode == ThemeMode.DARK else HIGHLIGHT_COLOR_LIGHT


def highlight_opacity(mode: ThemeMode) -> float:
    return HIGHLIGHT_OPACITY_DARK if mode == ThemeMode.DARK else HIGHLIGHT_OPACITY_LIGHT


def action_ink(mode: ThemeMode) -> Color:
    return CONTROL_GLASS_DARK_ACTION_INK if mode == ThemeMode.DARK else CONTROL_GLASS_LIGHT_ACTION_INK


def danger_ink(mode: ThemeMode) -> Color:
    return CONTROL_GLASS_DARK_DANGER_INK if mode == ThemeMode.DARK else CONTROL_GLASS_LIGHT_DANGER_INK


def track_ink(mode: ThemeMode) -> Color:
    return CONTROL_GLASS_DARK_TRACK_INK if mode == ThemeMode.DARK else CONTROL_GLASS_LIGHT_TRACK_INK


_TINT_PAIRS = {
    ColorRole.MIST: ColorRole.PEACH,
    ColorRole.IRIS: ColorRole.IRIS,
    ColorRole.PEACH: ColorRole.PEACH,
    ColorRole.MINT: ColorRole.MINT,
}


def tint_pair(tint: ColorRole) -> ColorRole:
    """Mirror tokens.ambient.tintPairs."""
    return _TINT_PAIRS.get(tint, ColorRole.PEACH)


NESTED_TINTS = (ColorRole.MIST, ColorRole.IRIS, ColorRole.PEACH)
NESTED_MIXES = (0.12, 0.18, 0.22)


def nested_tint(depth: int) -> ColorRole:
    if depth < 1 or depth > NESTED_MAX_DEPTH:
        return ColorRole.MIST
    return NESTED_TINTS[depth - 1]


def nested_mix(depth: int) -> float:
    if depth < 1 or depth > NESTED_MAX_DEPTH:
        return 0.0
    return NESTED_MIXES[depth - 1]
