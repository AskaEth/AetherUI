#!/usr/bin/env python3
# Aether UI · tools 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0
"""校验各平台实现文件与 foundations/tokens.json 的令牌对齐。

仅使用 Python 3 标准库，零第三方依赖，不修改任何被校验文件。
"""

import argparse
import ast
import json
import re
import runpy
import sys
from pathlib import Path

TOOL_NAME = "aether-ui-token-check"
TOOL_VERSION = "0.1.0"
TOKENS_REL = "foundations/tokens.json"
WEB_TOKENS_REL = "platforms/web/dist/aether-tokens.css"
WEB_PALETTES_REL = "platforms/web/dist/aether-palettes.css"
JVM_TOKENS_REL = "platforms/jvm/src/main/java/aether/ui/token/Tokens.java"
JVM_PALETTES_REL = "platforms/jvm/src/main/java/aether/ui/token/PaletteValues.java"
GO_TOKENS_REL = "platforms/go/tokens.go"
GO_PALETTES_REL = "platforms/go/palette_data.go"
PYTHON_TOKENS_REL = "platforms/python/aether_ui/tokens.py"
PYTHON_THEME_REL = "platforms/python/aether_ui/theme.py"


def camel_to_kebab(name):
    return re.sub(r"(?<!^)(?=[A-Z])", "-", name).lower()


def fmt_num(value):
    if value is None:
        return "(无法解析)"
    number = float(value)
    if number.is_integer():
        return str(int(number))
    text = ("%.6f" % number).rstrip("0").rstrip(".")
    return text


def add_check(platform, key, ok, expected=None, actual=None, file=None, note=None):
    check = {"key": key, "ok": bool(ok)}
    if expected is not None:
        check["expected"] = str(expected)
    if actual is not None:
        check["actual"] = str(actual)
    if file:
        check["file"] = file
    if note:
        check["note"] = note
    platform["checks"].append(check)
    return check


def add_string_check(platform, key, expected, actual, file=None):
    ok = actual is not None and actual == expected
    if actual is None:
        actual_display = "(缺失)"
    else:
        actual_display = actual
    add_check(platform, key, ok, expected, actual_display, file)


def add_number_check(platform, key, expected, actual_raw, actual_norm, file=None):
    if actual_norm is None:
        ok = False
        actual_display = "(缺失)" if actual_raw is None else "%s（无法解析）" % actual_raw
    else:
        ok = abs(float(expected) - float(actual_norm)) <= 1e-9
        actual_display = actual_raw if actual_raw is not None else fmt_num(actual_norm)
    add_check(platform, key, ok, fmt_num(expected), actual_display, file)


def add_color_check(platform, key, expected_hex, actual_raw, file=None):
    expected_norm = norm_hex(expected_hex)
    actual_norm = norm_hex(actual_raw) if actual_raw is not None else None
    ok = (
        expected_norm is not None
        and actual_norm is not None
        and re.fullmatch(r"#[0-9a-f]{6}", actual_norm) is not None
        and actual_norm == expected_norm
    )
    actual_display = actual_norm if actual_norm is not None else ("(缺失)" if actual_raw is None else actual_raw)
    add_check(platform, key, ok, expected_norm, actual_display, file)


def add_value_check(platform, key, expected_norm, actual_norm, expected_display, actual_display, file=None):
    if expected_norm is None or actual_norm is None:
        ok = False
    elif isinstance(expected_norm, float) or isinstance(actual_norm, float):
        ok = abs(float(expected_norm) - float(actual_norm)) <= 1e-9
    else:
        ok = expected_norm == actual_norm
    add_check(platform, key, ok, expected_display, actual_display, file)


# ---------------------------------------------------------------------------
# 通用解析函数
# ---------------------------------------------------------------------------

def norm_hex(value):
    if value is None:
        return None
    text = str(value).strip().lower()
    if text.startswith("0x"):
        text = "#" + text[2:].rjust(6, "0")
    if re.fullmatch(r"#[0-9a-f]{6}", text):
        return text
    return text


def parse_px(raw):
    if raw is None:
        return None
    m = re.fullmatch(r"\s*(-?\d+(?:\.\d+)?)px\s*", str(raw))
    return float(m.group(1)) if m else None


def parse_ms(raw):
    if raw is None:
        return None
    m = re.fullmatch(r"\s*(-?\d+(?:\.\d+)?)ms\s*", str(raw))
    return float(m.group(1)) if m else None


def parse_plain_number(raw):
    if raw is None:
        return None
    m = re.fullmatch(r"\s*(-?(?:\d+(?:\.\d+)?|\.\d+))\s*", str(raw))
    return float(m.group(1)) if m else None


def parse_pct_or_number(raw):
    if raw is None:
        return None
    text = str(raw).strip()
    m = re.fullmatch(r"(-?(?:\d+(?:\.\d+)?|\.\d+))%", text)
    if m:
        return float(m.group(1)) / 100.0
    m = re.fullmatch(r"-?(?:\d+(?:\.\d+)?|\.\d+)", text)
    if m:
        return float(text)
    return None


def parse_cubic(raw):
    if raw is None:
        return None
    m = re.search(r"cubic-bezier\(([^)]*)\)", str(raw))
    if not m:
        return None
    numbers = re.findall(r"-?(?:\d+(?:\.\d+)?|\.\d+)", m.group(1))
    if not numbers:
        return None
    return tuple(float(n) for n in numbers)


def parse_rotates(raw):
    if raw is None:
        return None
    found = re.findall(r"rotate([XYZ])\(\s*(-?(?:\d+(?:\.\d+)?|\.\d+))deg\s*\)", str(raw))
    if not found:
        return None
    return {"rotate" + axis: float(deg) for axis, deg in found}


def parse_filter_blur(raw):
    if raw is None:
        return None
    text = str(raw).strip()
    if text == "none":
        return 0.0
    m = re.fullmatch(r"blur\(\s*(-?(?:\d+(?:\.\d+)?|\.\d+))px\s*\)", text)
    return float(m.group(1)) if m else None


def parse_rgb_slash(raw):
    if raw is None:
        return None
    m = re.fullmatch(
        r"\s*rgb\(\s*(\d+)\s+(\d+)\s+(\d+)\s*/\s*(-?(?:\d+(?:\.\d+)?|\.\d+))%\s*\)\s*",
        str(raw),
    )
    if not m:
        return None
    r, g, b = int(m.group(1)), int(m.group(2)), int(m.group(3))
    alpha = float(m.group(4)) / 100.0
    return ("#%02x%02x%02x" % (r, g, b), alpha)


def parse_css_shadow(raw):
    if raw is None:
        return None
    m = re.fullmatch(
        r"\s*(-?(?:\d+(?:\.\d+)?|\.\d+))px\s+(-?(?:\d+(?:\.\d+)?|\.\d+))px\s+"
        r"(-?(?:\d+(?:\.\d+)?|\.\d+))px\s+(-?(?:\d+(?:\.\d+)?|\.\d+))px\s+"
        r"rgb\(\s*(\d+)\s+(\d+)\s+(\d+)\s*/\s*(-?(?:\d+(?:\.\d+)?|\.\d+))%\s*\)\s*",
        str(raw),
    )
    if not m:
        return None
    x, y, blur, spread = (float(m.group(i)) for i in range(1, 5))
    color = "#%02x%02x%02x" % (int(m.group(5)), int(m.group(6)), int(m.group(7)))
    alpha = float(m.group(8)) / 100.0
    return (x, y, blur, spread, color, round(alpha, 6))


# ---------------------------------------------------------------------------
# 极简 CSS 解析：保留选择器、声明与嵌套上下文
# ---------------------------------------------------------------------------

def strip_css_comments(text):
    return re.sub(r"/\*.*?\*/", "", text, flags=re.S)


def normalize_ws(text):
    return re.sub(r"\s+", " ", text).strip()


def split_top_level(text, separator):
    parts = []
    buf = []
    depth = 0
    quote = None
    i = 0
    while i < len(text):
        ch = text[i]
        if quote:
            buf.append(ch)
            if ch == "\\" and i + 1 < len(text):
                buf.append(text[i + 1])
                i += 2
                continue
            if ch == quote:
                quote = None
        elif ch in "\"'":
            quote = ch
            buf.append(ch)
        elif ch in "([":
            depth += 1
            buf.append(ch)
        elif ch in ")]":
            depth -= 1
            buf.append(ch)
        elif ch == separator and depth == 0:
            parts.append("".join(buf))
            buf = []
        else:
            buf.append(ch)
        i += 1
    parts.append("".join(buf))
    return parts


def split_selectors(prelude):
    return [normalize_ws(part) for part in split_top_level(prelude, ",") if part.strip()]


def parse_declarations(block):
    decls = {}
    for item in split_top_level(block, ";"):
        if ":" not in item:
            continue
        prop, value = item.split(":", 1)
        prop = prop.strip()
        if prop:
            decls[prop] = value.strip()
    return decls


def find_matching_brace(text, open_index):
    depth = 0
    quote = None
    i = open_index
    while i < len(text):
        ch = text[i]
        if quote:
            if ch == "\\" and i + 1 < len(text):
                i += 2
                continue
            if ch == quote:
                quote = None
        else:
            if ch in "\"'":
                quote = ch
            elif ch == "{":
                depth += 1
            elif ch == "}":
                depth -= 1
                if depth == 0:
                    return i
        i += 1
    return -1


def parse_css_rules(text):
    text = strip_css_comments(text)
    rules = []

    def parse_segment(start, end, context):
        i = start
        while i < end:
            while i < end and text[i].isspace():
                i += 1
            if i >= end:
                break
            if text[i] == "}":
                i += 1
                continue
            j = i
            quote = None
            while j < end:
                ch = text[j]
                if quote:
                    if ch == "\\" and j + 1 < end:
                        j += 2
                        continue
                    if ch == quote:
                        quote = None
                else:
                    if ch in "\"'":
                        quote = ch
                    elif ch in "{;":
                        break
                j += 1
            if j >= end:
                break
            prelude = normalize_ws(text[i:j])
            if text[j] == ";":
                i = j + 1
                continue
            close = find_matching_brace(text, j)
            if close == -1 or close > end:
                break
            if prelude.startswith("@"):
                if prelude.startswith(("@supports", "@media", "@layer", "@container")):
                    parse_segment(j + 1, close, context + (prelude,))
            else:
                rules.append(
                    {
                        "selectors": split_selectors(prelude),
                        "declarations": parse_declarations(text[j + 1:close]),
                        "context": context,
                        "prelude": prelude,
                    }
                )
            i = close + 1

    parse_segment(0, len(text), ())
    return rules


def collect_decls(rules, predicate, top_level=None):
    out = {}
    for rule in rules:
        if top_level is True and rule["context"]:
            continue
        if top_level is False and not rule["context"]:
            continue
        if any(predicate(selector) for selector in rule["selectors"]):
            out.update(rule["declarations"])
    return out


# ---------------------------------------------------------------------------
# Web 平台校验
# ---------------------------------------------------------------------------

def check_web_tokens_css(platform, tokens, text, rel_path):
    rules = parse_css_rules(text)

    root_decls = collect_decls(rules, lambda s: s == ":root", top_level=True)
    dark_decls = collect_decls(rules, lambda s: s == ':root[data-ae-theme="dark"]', top_level=True)
    compact_decls = collect_decls(rules, lambda s: s == ':root[data-ae-density="compact"]', top_level=True)
    spacious_decls = collect_decls(rules, lambda s: s == ':root[data-ae-density="spacious"]', top_level=True)
    light_nested = collect_decls(
        rules, lambda s: s == ':root:not([data-ae-transparency="reduced"])', top_level=False
    )
    dark_nested = collect_decls(
        rules, lambda s: s == ':root[data-ae-theme="dark"]:not([data-ae-transparency="reduced"])', top_level=False
    )

    light_eff = dict(root_decls)
    light_eff.update(light_nested)
    dark_eff = dict(root_decls)
    dark_eff.update(dark_decls)
    dark_eff.update(light_nested)
    dark_eff.update(dark_nested)

    def theme_map(theme):
        return light_eff if theme == "light" else dark_eff

    # 主题与基础色
    for theme in ("light", "dark"):
        eff = theme_map(theme)
        add_string_check(
            platform,
            "tokens/scheme/%s" % theme,
            theme,
            eff.get("--ae-scheme"),
            rel_path,
        )
        colors = tokens["themes"][theme]["color"]
        for role, expected_hex in colors.items():
            var = "--ae-" + camel_to_kebab(role)
            add_color_check(
                platform,
                "tokens/themes.%s.color.%s" % (theme, role),
                expected_hex,
                eff.get(var),
                rel_path,
            )

    # 圆角
    for name, value in tokens["radius"].items():
        var = "--ae-radius-%s" % name
        add_number_check(
            platform,
            "tokens/radius.%s" % name,
            value,
            light_eff.get(var),
            parse_px(light_eff.get(var)),
            rel_path,
        )
    subtle = tokens["radiusModes"]["subtle"]
    for name, value in subtle.items():
        var = "--ae-radius-subtle-%s" % name
        add_number_check(
            platform,
            "tokens/radiusModes.subtle.%s" % name,
            value,
            light_eff.get(var),
            parse_px(light_eff.get(var)),
            rel_path,
        )
    add_number_check(
        platform,
        "tokens/radiusModes.none",
        tokens["radiusModes"]["none"],
        light_eff.get("--ae-radius-none"),
        parse_px(light_eff.get("--ae-radius-none")),
        rel_path,
    )

    # 空间与动效
    spatial = tokens["spatial"]
    add_number_check(
        platform,
        "tokens/spatial.perspective",
        spatial["perspective"],
        light_eff.get("--ae-spatial-perspective"),
        parse_px(light_eff.get("--ae-spatial-perspective")),
        rel_path,
    )
    for view, pose in spatial["poseDegrees"].items():
        var = "--ae-spatial-%s" % view
        raw = light_eff.get(var)
        expected_map = {axis: float(deg) for axis, deg in pose.items()}
        actual_map = parse_rotates(raw)
        expected_display = " ".join(
            "rotate%s(%sdeg)" % (axis.replace("rotate", ""), fmt_num(deg))
            for axis, deg in pose.items()
        )
        if raw is None:
            add_number_check(platform, "tokens/spatial.poseDegrees.%s" % view, 0, None, None, rel_path)
        else:
            add_value_check(
                platform,
                "tokens/spatial.poseDegrees.%s" % view,
                expected_map,
                actual_map,
                expected_display,
                raw,
                rel_path,
            )
    for axis, key in (("near", "tokens/spatial.depth.near"), ("far", "tokens/spatial.depth.far")):
        var = "--ae-depth-%s" % axis
        add_number_check(
            platform,
            key,
            spatial["depth"][axis],
            light_eff.get(var),
            parse_px(light_eff.get(var)),
            rel_path,
        )
    for field, key, var, parser, unit in (
        ("lift", "tokens/spatial.breathe.lift", "--ae-breathe-lift", parse_px, "px"),
        ("period", "tokens/spatial.breathe.period", "--ae-breathe-period", parse_ms, "ms"),
    ):
        add_number_check(
            platform,
            key,
            spatial["breathe"][field],
            light_eff.get(var),
            parser(light_eff.get(var)),
            rel_path,
        )

    motion = tokens["motion"]
    add_number_check(
        platform,
        "tokens/motion.fast",
        motion["fast"],
        light_eff.get("--ae-fast"),
        parse_ms(light_eff.get("--ae-fast")),
        rel_path,
    )
    add_number_check(
        platform,
        "tokens/motion.slow",
        motion["slow"],
        light_eff.get("--ae-slow"),
        parse_ms(light_eff.get("--ae-slow")),
        rel_path,
    )
    add_value_check(
        platform,
        "tokens/motion.ease",
        tuple(float(v) for v in motion["ease"]),
        parse_cubic(light_eff.get("--ae-ease")),
        "%s" % (motion["ease"],),
        light_eff.get("--ae-ease") if light_eff.get("--ae-ease") is not None else "(缺失)",
        rel_path,
    )
    press = motion["press"]
    add_number_check(
        platform,
        "tokens/motion.press.scale",
        press["scale"],
        light_eff.get("--ae-press-scale"),
        parse_plain_number(light_eff.get("--ae-press-scale")),
        rel_path,
    )
    add_number_check(
        platform,
        "tokens/motion.press.duration",
        press["duration"],
        light_eff.get("--ae-press-duration"),
        parse_ms(light_eff.get("--ae-press-duration")),
        rel_path,
    )
    add_value_check(
        platform,
        "tokens/motion.press.releaseEase",
        tuple(float(v) for v in press["releaseEase"]),
        parse_cubic(light_eff.get("--ae-release-ease")),
        "%s" % (press["releaseEase"],),
        light_eff.get("--ae-release-ease") if light_eff.get("--ae-release-ease") is not None else "(缺失)",
        rel_path,
    )

    # 密度
    density_blocks = {
        "comfortable": light_eff,
        "compact": compact_decls,
        "spacious": spacious_decls,
    }
    for mode, values in tokens["density"].items():
        decls = density_blocks.get(mode, {})
        for field, var in (("controlHeight", "--ae-control-height"), ("cardPadding", "--ae-card-padding")):
            raw = decls.get(var)
            add_number_check(
                platform,
                "tokens/density.%s.%s" % (mode, field),
                values[field],
                raw,
                parse_px(raw),
                rel_path,
            )

    # 高光与光照
    for theme in ("light", "dark"):
        eff = theme_map(theme)
        highlight = tokens["themes"][theme]["highlight"]
        raw = eff.get("--ae-highlight")
        parsed = parse_rgb_slash(raw)
        if parsed is None:
            add_check(
                platform,
                "tokens/themes.%s.highlight.color" % theme,
                False,
                norm_hex(highlight["color"]),
                "(缺失)" if raw is None else raw,
                rel_path,
            )
            add_check(
                platform,
                "tokens/themes.%s.highlight.opacity" % theme,
                False,
                fmt_num(highlight["opacity"]),
                "(缺失)" if raw is None else raw,
                rel_path,
            )
        else:
            color, opacity = parsed
            add_color_check(
                platform,
                "tokens/themes.%s.highlight.color" % theme,
                highlight["color"],
                color,
                rel_path,
            )
            add_number_check(
                platform,
                "tokens/themes.%s.highlight.opacity" % theme,
                highlight["opacity"],
                raw,
                opacity,
                rel_path,
            )

    lighting = tokens["lighting"]
    light_gradient = light_eff.get("--ae-light")
    if light_gradient is None:
        add_check(platform, "tokens/lighting.highlightEnd", False, fmt_num(lighting["highlightEnd"]), "(缺失)", rel_path)
        add_check(platform, "tokens/lighting.source", False, "top left", "(缺失)", rel_path)
    else:
        m_end = re.search(r"transparent\s+(-?(?:\d+(?:\.\d+)?|\.\d+))%\s*\)", light_gradient)
        end_norm = float(m_end.group(1)) / 100.0 if m_end else None
        add_number_check(
            platform,
            "tokens/lighting.highlightEnd",
            lighting["highlightEnd"],
            light_gradient,
            end_norm,
            rel_path,
        )
        m_src = re.search(r"\bat\s+([a-z]+\s+[a-z]+)", light_gradient)
        actual_source = m_src.group(1) if m_src else None
        expected_source = camel_to_kebab(lighting["source"]).replace("-", " ")
        add_string_check(
            platform,
            "tokens/lighting.source",
            expected_source,
            actual_source,
            rel_path,
        )

    # 环境染色
    for key, value in tokens["ambient"]["tintOpacity"].items():
        var = "--ae-wash-%s-opacity" % key
        raw = light_eff.get(var)
        add_number_check(
            platform,
            "tokens/ambient.tintOpacity.%s" % key,
            value,
            raw,
            parse_pct_or_number(raw),
            rel_path,
        )

    # 控件玻璃与透明度
    control_glass = tokens["controlGlass"]
    for theme in ("light", "dark"):
        eff = theme_map(theme)
        add_color_check(
            platform,
            "tokens/controlGlass.%s.actionInk" % theme,
            control_glass[theme]["actionInk"],
            eff.get("--ae-action-tint"),
            rel_path,
        )
        add_color_check(
            platform,
            "tokens/controlGlass.%s.trackInk" % theme,
            control_glass[theme]["trackInk"],
            eff.get("--ae-track-ink"),
            rel_path,
        )
        nested = light_nested if theme == "light" else dark_nested
        add_string_check(
            platform,
            "tokens/controlGlass.%s.actionInkVar" % theme,
            "var(--ae-action-tint)",
            (nested if nested else eff).get("--ae-action-ink"),
            rel_path,
        )
        add_string_check(
            platform,
            "tokens/controlGlass.%s.dangerInkVar" % theme,
            "var(--ae-danger)",
            (nested if nested else eff).get("--ae-danger-ink"),
            rel_path,
        )

    reduced = tokens["reducedTransparency"]
    for tier in ("soft", "frosted", "glass"):
        var = "--ae-blur-%s" % tier
        add_number_check(
            platform,
            "tokens/reducedTransparency.blur.%s" % tier,
            reduced["blur"],
            root_decls.get(var),
            parse_px(root_decls.get(var)),
            rel_path,
        )

    for material_name, material in tokens["materials"].items():
        if material_name == "solid":
            continue
        var = "--ae-blur-%s" % material_name
        raw = light_nested.get(var)
        add_number_check(
            platform,
            "tokens/materials.%s.blur" % material_name,
            material["blur"],
            raw,
            parse_px(raw),
            rel_path,
        )

    # 透明度档位
    for level_name, level in tokens["transparencyLevels"]["levels"].items():
        for theme in ("light", "dark"):
            eff = theme_map(theme)
            fill = level["fillOpacity"][theme]
            for tier in ("soft", "frosted", "glass"):
                var = "--ae-%s-%s-opacity" % (level_name, tier)
                raw = eff.get(var)
                add_number_check(
                    platform,
                    "tokens/transparencyLevels.%s.fillOpacity.%s.%s" % (level_name, theme, tier),
                    fill[tier],
                    raw,
                    parse_pct_or_number(raw),
                    rel_path,
                )
            state = level["stateOpacity"][theme]
            for state_name, value in state.items():
                var = "--ae-%s-%s-opacity" % (level_name, camel_to_kebab(state_name))
                raw = eff.get(var)
                add_number_check(
                    platform,
                    "tokens/transparencyLevels.%s.stateOpacity.%s.%s" % (level_name, theme, state_name),
                    value,
                    raw,
                    parse_pct_or_number(raw),
                    rel_path,
                )
            if theme == "light":
                for wash_key, value in level["washOpacity"].items():
                    var = "--ae-%s-wash-%s-opacity" % (level_name, wash_key)
                    raw = eff.get(var)
                    add_number_check(
                        platform,
                        "tokens/transparencyLevels.%s.washOpacity.%s" % (level_name, wash_key),
                        value,
                        raw,
                        parse_pct_or_number(raw),
                        rel_path,
                    )
                var = "--ae-%s-dialog-backdrop-opacity" % level_name
                raw = eff.get(var)
                add_number_check(
                    platform,
                    "tokens/transparencyLevels.%s.dialogBackdropOpacity" % level_name,
                    level["dialogBackdropOpacity"],
                    raw,
                    parse_pct_or_number(raw),
                    rel_path,
                )

    # 表面模式与嵌套层
    surface_modes = tokens["surfaceModes"]
    for mode, mode_tokens in surface_modes["modes"].items():
        for theme in ("light", "dark"):
            var = "--ae-surface-opacity-%s" % mode
            raw = theme_map(theme).get(var)
            add_number_check(
                platform,
                "tokens/surfaceModes.modes.%s.opacity.%s" % (mode, theme),
                mode_tokens["opacity"][theme],
                raw,
                parse_pct_or_number(raw),
                rel_path,
            )
        raw = light_eff.get("--ae-surface-filter-%s" % mode)
        add_number_check(
            platform,
            "tokens/surfaceModes.modes.%s.blur" % mode,
            mode_tokens["blur"],
            raw,
            parse_filter_blur(raw),
            rel_path,
        )
        selector = ':root[data-ae-surface="%s"]:not([data-ae-transparency="reduced"])' % mode
        mode_decls = collect_decls(rules, lambda s, sel=selector: s == sel, top_level=False)
        for action_key, prop in (
            ("action", "--ae-surface-action-opacity"),
            ("status", "--ae-surface-status-opacity"),
        ):
            raw = mode_decls.get(prop)
            add_number_check(
                platform,
                "tokens/surfaceModes.modes.%s.controlOpacity.%s" % (mode, action_key),
                mode_tokens["controlOpacity"][action_key],
                raw,
                parse_pct_or_number(raw),
                rel_path,
            )
        step_raw = mode_decls.get("--ae-surface-layer-step")
        add_number_check(
            platform,
            "tokens/surfaceModes.nestedLayers.opacityStep.%s" % mode,
            surface_modes["nestedLayers"]["opacityStep"][mode],
            step_raw,
            parse_pct_or_number(step_raw),
            rel_path,
        )

    default_surface = surface_modes["default"]
    for suffix, var, ref in (
        ("opacityVar", "--ae-surface-opacity", "var(--ae-surface-opacity-%s)"),
        ("filterVar", "--ae-surface-filter", "var(--ae-surface-filter-%s)"),
        ("hoverVar", "--ae-surface-hover-opacity", "var(--ae-surface-hover-opacity-%s)"),
    ):
        expected = ref % default_surface
        add_string_check(
            platform,
            "tokens/surfaceModes.default.%s" % suffix,
            expected,
            light_eff.get(var),
            rel_path,
        )

    for item in surface_modes["nestedLayers"]["levels"]:
        depth = item["depth"]
        tint_raw = light_eff.get("--ae-surface-layer-tint-%d" % depth)
        add_string_check(
            platform,
            "tokens/surfaceModes.nestedLayers.levels.%d.tint" % depth,
            "var(--ae-%s)" % item["tint"],
            tint_raw,
            rel_path,
        )
        mix_raw = light_eff.get("--ae-surface-layer-mix-%d" % depth)
        add_number_check(
            platform,
            "tokens/surfaceModes.nestedLayers.levels.%d.mix" % depth,
            item["mix"],
            mix_raw,
            parse_pct_or_number(mix_raw),
            rel_path,
        )


def check_web_palettes_css(platform, tokens, text, rel_path):
    rules = parse_css_rules(text)
    base_light = collect_decls(rules, lambda s: s == ":root", top_level=True)
    base_dark = collect_decls(rules, lambda s: s == ':root[data-ae-theme="dark"]', top_level=True)

    for palette_name, palette in tokens["palettes"].items():
        light_selector = ':root[data-ae-palette="%s"]' % palette_name
        dark_selector = ':root[data-ae-palette="%s"][data-ae-theme="dark"]' % palette_name
        palette_light = collect_decls(rules, lambda s, sel=light_selector: s == sel, top_level=True)
        palette_dark = collect_decls(rules, lambda s, sel=dark_selector: s == sel, top_level=True)

        if palette_name != "default":
            present = bool(palette_light) and bool(palette_dark)
            add_check(
                platform,
                "palettes/%s.blocks" % palette_name,
                present,
                "存在 light 与 dark 选择器",
                "light=%s, dark=%s" % (
                    "存在" if palette_light else "缺失",
                    "存在" if palette_dark else "缺失",
                ),
                rel_path,
            )

        effective_light = dict(base_light)
        effective_light.update(palette_light)
        effective_dark = dict(base_light)
        effective_dark.update(base_dark)
        effective_dark.update(palette_light)
        effective_dark.update(palette_dark)

        for theme, effective in (("light", effective_light), ("dark", effective_dark)):
            expected_palette = palette[theme]
            for role, expected_hex in expected_palette.items():
                var = "--ae-" + camel_to_kebab(role)
                add_color_check(
                    platform,
                    "palettes/%s.%s.%s" % (palette_name, theme, role),
                    expected_hex,
                    effective.get(var),
                    rel_path,
                )

    for theme, decls in (("light", base_light), ("dark", base_dark)):
        expected = tokens["shadowDirectional"][theme]
        expected_tuple = (
            float(expected["x"]),
            float(expected["y"]),
            float(expected["blur"]),
            float(expected["spread"]),
            norm_hex(expected["color"]),
            round(float(expected["opacity"]), 6),
        )
        raw = decls.get("--ae-shadow-directional")
        actual_tuple = parse_css_shadow(raw)
        expected_display = "%s %s %s %s %s / %s" % (
            fmt_num(expected["x"]) + "px",
            fmt_num(expected["y"]) + "px",
            fmt_num(expected["blur"]) + "px",
            fmt_num(expected["spread"]) + "px",
            norm_hex(expected["color"]),
            fmt_num(expected["opacity"]),
        )
        add_value_check(
            platform,
            "palettes/shadowDirectional.%s" % theme,
            expected_tuple,
            actual_tuple,
            expected_display,
            raw if raw is not None else "(缺失)",
            rel_path,
        )


def check_web(root, tokens, platform):
    platform["files"] = [WEB_TOKENS_REL, WEB_PALETTES_REL]

    tokens_css = root / WEB_TOKENS_REL
    if not tokens_css.is_file():
        add_check(platform, "tokens/file", False, "存在", "缺失", WEB_TOKENS_REL)
    else:
        try:
            check_web_tokens_css(platform, tokens, tokens_css.read_text(encoding="utf-8"), WEB_TOKENS_REL)
        except Exception as exc:  # noqa: BLE001
            add_check(platform, "tokens/parse", False, "可解析", "解析失败: %s" % exc, WEB_TOKENS_REL)

    palettes_css = root / WEB_PALETTES_REL
    if not palettes_css.is_file():
        add_check(platform, "palettes/file", False, "存在", "缺失", WEB_PALETTES_REL)
    else:
        try:
            check_web_palettes_css(platform, tokens, palettes_css.read_text(encoding="utf-8"), WEB_PALETTES_REL)
        except Exception as exc:  # noqa: BLE001
            add_check(platform, "palettes/parse", False, "可解析", "解析失败: %s" % exc, WEB_PALETTES_REL)


# ---------------------------------------------------------------------------
# JVM 平台校验
# ---------------------------------------------------------------------------

def java_expr(text, name):
    m = re.search(r"\b" + re.escape(name) + r"\s*=\s*(.+?);", text, re.S)
    return m.group(1).strip() if m else None


def java_string(expr):
    if expr is None:
        return None
    stripped = expr.strip()
    if not (stripped.startswith('"') and stripped.endswith('"')):
        return None
    try:
        value = json.loads(stripped)
        return value if isinstance(value, str) else None
    except json.JSONDecodeError:
        return stripped[1:-1]


def java_int(expr):
    if expr is None:
        return None
    stripped = expr.strip()
    try:
        return int(stripped, 0)
    except ValueError:
        return None


def java_float(expr):
    if expr is None:
        return None
    stripped = expr.strip()
    try:
        return float(stripped)
    except ValueError:
        return None


def java_enum_key(expr):
    if expr is None:
        return None
    stripped = expr.strip()
    if "." not in stripped:
        return None
    return stripped.rsplit(".", 1)[-1].lower()


def java_hex(expr):
    value = java_int(expr)
    if value is None:
        return None
    return "#%06x" % (value & 0xFFFFFF)


def java_int_array(expr):
    if expr is None:
        return None
    m = re.fullmatch(r"\{(.*)\}", expr.strip(), re.S)
    if not m:
        return None
    values = []
    for item in m.group(1).split(","):
        item = item.strip()
        if not item:
            continue
        parsed = java_int(item)
        if parsed is None:
            return None
        values.append(parsed)
    return values


def java_float_array(expr):
    if expr is None:
        return None
    m = re.fullmatch(r"\{(.*)\}", expr.strip(), re.S)
    if not m:
        return None
    values = []
    for item in m.group(1).split(","):
        item = item.strip()
        if not item:
            continue
        parsed = java_float(item)
        if parsed is None:
            return None
        values.append(round(parsed, 6))
    return values


def java_role_array(expr):
    if expr is None:
        return None
    roles = re.findall(r"ColorRole\.(\w+)", expr)
    return [role.lower() for role in roles] if roles else None


def expected_shadows(items):
    return [
        (
            float(item["x"]),
            float(item["y"]),
            float(item["blur"]),
            float(item["spread"]),
            norm_hex(item["color"]),
            round(float(item["opacity"]), 6),
        )
        for item in items
    ]


def expected_shadow(item):
    return expected_shadows([item])[0]


def parse_java_shadow_specs(expr):
    if expr is None:
        return None
    found = re.findall(r"new\s+ShadowSpec\s*\(\s*([^)]*)\)", expr, re.S)
    if not found:
        return None
    specs = []
    for args_text in found:
        args = [part.strip() for part in args_text.split(",")]
        if len(args) != 6:
            return None
        try:
            x, y, blur, spread = (float(args[i]) for i in range(4))
            color = java_hex(args[4])
            opacity = round(float(args[5]), 6)
        except ValueError:
            return None
        if color is None:
            return None
        specs.append((x, y, blur, spread, color, opacity))
    return specs


def format_shadow_list(items):
    return "[" + ", ".join(format_shadow_item(item) for item in items) + "]"


def format_shadow_item(item):
    x, y, blur, spread, color, opacity = item
    return "(%s, %s, %s, %s, %s, %s)" % (
        fmt_num(x),
        fmt_num(y),
        fmt_num(blur),
        fmt_num(spread),
        color,
        fmt_num(opacity),
    )


def check_jvm_tokens_java(platform, tokens, text, rel_path):
    def record_string(key, expected, expr):
        add_string_check(platform, key, expected, java_string(expr), rel_path)

    def record_number(key, expected, expr, parser):
        raw = expr
        parsed = parser(expr)
        add_number_check(platform, key, expected, raw, parsed, rel_path)

    record_string("tokens/NAME", tokens["name"], java_expr(text, "NAME"))
    record_string("tokens/VERSION", tokens["version"], java_expr(text, "VERSION"))

    defaults = tokens["defaults"]
    for key, const_name in (
        ("theme", "DEFAULT_THEME"),
        ("palette", "DEFAULT_PALETTE"),
        ("density", "DEFAULT_DENSITY"),
        ("surface", "DEFAULT_SURFACE"),
        ("transparency", "DEFAULT_TRANSPARENCY"),
        ("radius", "DEFAULT_RADIUS"),
    ):
        expr = java_expr(text, const_name)
        add_string_check(
            platform,
            "tokens/defaults.%s" % key,
            defaults[key],
            java_enum_key(expr),
            rel_path,
        )

    for name, value in tokens["radius"].items():
        record_number(
            "tokens/radius.%s" % name,
            value,
            java_expr(text, "RADIUS_%s" % name.upper()),
            java_int,
        )
    subtle = tokens["radiusModes"]["subtle"]
    for name, value in subtle.items():
        record_number(
            "tokens/radiusModes.subtle.%s" % name,
            value,
            java_expr(text, "RADIUS_SUBTLE_%s" % name.upper()),
            java_int,
        )
    record_number(
        "tokens/radiusModes.none",
        tokens["radiusModes"]["none"],
        java_expr(text, "RADIUS_NONE"),
        java_int,
    )

    spacing_expr = java_expr(text, "SPACING")
    add_value_check(
        platform,
        "tokens/spacing",
        tokens["spacing"],
        java_int_array(spacing_expr),
        "%s" % (tokens["spacing"],),
        "%s" % (java_int_array(spacing_expr),) if spacing_expr is not None else "(缺失)",
        rel_path,
    )

    for theme in ("light", "dark"):
        highlight = tokens["themes"][theme]["highlight"]
        suffix = theme.upper()
        rgb_expr = java_expr(text, "HIGHLIGHT_RGB_%s" % suffix)
        rgb = java_hex(rgb_expr)
        add_color_check(
            platform,
            "tokens/themes.%s.highlight.rgb" % theme,
            highlight["color"],
            rgb if rgb is not None else rgb_expr,
            rel_path,
        )
        op_expr = java_expr(text, "HIGHLIGHT_OPACITY_%s" % suffix)
        record_number(
            "tokens/themes.%s.highlight.opacity" % theme,
            highlight["opacity"],
            op_expr,
            java_float,
        )

    lighting = tokens["lighting"]
    record_number(
        "tokens/lighting.highlightEnd",
        lighting["highlightEnd"],
        java_expr(text, "HIGHLIGHT_END"),
        java_float,
    )
    record_string(
        "tokens/lighting.source",
        lighting["source"],
        java_expr(text, "LIGHTING_SOURCE"),
    )

    ambient = tokens["ambient"]
    tint_expr = java_expr(text, "AMBIENT_TINT")
    pair_expr = java_expr(text, "AMBIENT_PAIR")
    add_string_check(
        platform,
        "tokens/ambient.colorRoles.0",
        ambient["colorRoles"][0],
        java_enum_key(tint_expr),
        rel_path,
    )
    add_string_check(
        platform,
        "tokens/ambient.colorRoles.1",
        ambient["colorRoles"][1],
        java_enum_key(pair_expr),
        rel_path,
    )
    record_number(
        "tokens/ambient.blurReference",
        ambient["blurReference"],
        java_expr(text, "AMBIENT_BLUR_REFERENCE"),
        java_int,
    )
    for key, const_name in (
        ("start", "AMBIENT_WASH_START"),
        ("middle", "AMBIENT_WASH_MIDDLE"),
        ("end", "AMBIENT_WASH_END"),
    ):
        record_number(
            "tokens/ambient.tintOpacity.%s" % key,
            ambient["tintOpacity"][key],
            java_expr(text, const_name),
            java_float,
        )

    control_glass = tokens["controlGlass"]
    record_number(
        "tokens/controlGlass.actionOpacity",
        control_glass["actionOpacity"],
        java_expr(text, "CONTROL_GLASS_ACTION_OPACITY"),
        java_float,
    )
    for theme in ("light", "dark"):
        record_number(
            "tokens/controlGlass.statusOpacity.%s" % theme,
            control_glass["statusOpacity"][theme],
            java_expr(text, "CONTROL_GLASS_STATUS_OPACITY"),
            java_float,
        )
        record_number(
            "tokens/controlGlass.trackOpacity.%s" % theme,
            control_glass["trackOpacity"][theme],
            java_expr(text, "CONTROL_GLASS_TRACK_OPACITY"),
            java_float,
        )
    for theme in ("light", "dark"):
        suffix = theme.upper()
        for field, const_suffix in (("actionInk", "ACTION_INK"), ("dangerInk", "DANGER_INK"), ("trackInk", "TRACK_INK")):
            const_name = "CONTROL_GLASS_%s_%s" % (suffix, const_suffix)
            expr = java_expr(text, const_name)
            add_color_check(
                platform,
                "tokens/controlGlass.%s.%s" % (theme, field),
                control_glass[theme][field],
                java_hex(expr) if java_hex(expr) is not None else expr,
                rel_path,
            )

    reduced = tokens["reducedTransparency"]
    record_number(
        "tokens/reducedTransparency.blur",
        reduced["blur"],
        java_expr(text, "REDUCED_BLUR"),
        java_int,
    )
    record_number(
        "tokens/reducedTransparency.fillOpacity",
        reduced["fillOpacity"],
        java_expr(text, "REDUCED_FILL_OPACITY"),
        java_float,
    )

    nested = tokens["surfaceModes"]["nestedLayers"]
    record_number(
        "tokens/surfaceModes.nestedLayers.maxDepth",
        nested["maxDepth"],
        java_expr(text, "NESTED_MAX_DEPTH"),
        java_int,
    )
    tints_expr = java_expr(text, "NESTED_TINTS")
    expected_tints = [item["tint"] for item in nested["levels"]]
    actual_tints = java_role_array(tints_expr)
    add_value_check(
        platform,
        "tokens/surfaceModes.nestedLayers.tints",
        expected_tints,
        actual_tints,
        "%s" % (expected_tints,),
        "%s" % (actual_tints,) if actual_tints is not None else "(缺失)",
        rel_path,
    )
    mixes_expr = java_expr(text, "NESTED_MIXES")
    expected_mixes = [round(float(item["mix"]), 6) for item in nested["levels"]]
    actual_mixes = java_float_array(mixes_expr)
    add_value_check(
        platform,
        "tokens/surfaceModes.nestedLayers.mixes",
        expected_mixes,
        actual_mixes,
        "%s" % (expected_mixes,),
        "%s" % (actual_mixes,) if actual_mixes is not None else "(缺失)",
        rel_path,
    )

    shadow_specs = (
        ("SHADOW_LIGHT", "tokens/themes.light.shadow", expected_shadows(tokens["themes"]["light"]["shadow"])),
        ("SHADOW_DARK", "tokens/themes.dark.shadow", expected_shadows(tokens["themes"]["dark"]["shadow"])),
        (
            "SHADOW_FLOAT_LIGHT",
            "tokens/themes.light.shadowFloat",
            expected_shadows(tokens["themes"]["light"]["shadowFloat"]),
        ),
        (
            "SHADOW_FLOAT_DARK",
            "tokens/themes.dark.shadowFloat",
            expected_shadows(tokens["themes"]["dark"]["shadowFloat"]),
        ),
        (
            "SHADOW_DIRECTIONAL_LIGHT",
            "tokens/shadowDirectional.light",
            [expected_shadow(tokens["shadowDirectional"]["light"])],
        ),
        (
            "SHADOW_DIRECTIONAL_DARK",
            "tokens/shadowDirectional.dark",
            [expected_shadow(tokens["shadowDirectional"]["dark"])],
        ),
    )
    for const_name, key, expected_list in shadow_specs:
        expr = java_expr(text, const_name)
        actual_list = parse_java_shadow_specs(expr)
        add_value_check(
            platform,
            key,
            expected_list,
            actual_list,
            format_shadow_list(expected_list),
            format_shadow_list(actual_list) if actual_list is not None else "(缺失)",
            rel_path,
        )


def parse_palette_values_roles(text):
    m = re.search(r"String\[\]\s+ROLES\s*=\s*\{(.*?)\};", text, re.S)
    if not m:
        return None
    return re.findall(r'"((?:[^"\\]|\\.)*)"', m.group(1))


def parse_palette_values_blocks(text):
    m = re.search(r"String\[\]\[\]\s+RAW\s*=\s*\{", text)
    if not m:
        return None
    start = m.end()
    depth = 1
    i = start
    quote = None
    while i < len(text):
        ch = text[i]
        if quote:
            if ch == "\\" and i + 1 < len(text):
                i += 2
                continue
            if ch == quote:
                quote = None
        else:
            if ch in "\"'":
                quote = ch
            elif ch == "{":
                depth += 1
            elif ch == "}":
                depth -= 1
                if depth == 0:
                    break
        i += 1
    if depth != 0:
        return None
    inner = text[start:i]
    blocks = []
    for bm in re.finditer(
        r"//\s*([A-Za-z0-9_]+)\s*/\s*(light|dark)\s*\n\s*\{([^}]*)\}",
        inner,
        re.S,
    ):
        palette = bm.group(1)
        theme = bm.group(2)
        strings = re.findall(r'"((?:[^"\\]|\\.)*)"', bm.group(3))
        blocks.append({"palette": palette, "theme": theme, "strings": strings})
    return blocks


def check_jvm_palette_values_java(platform, tokens, text, rel_path):
    expected_roles = list(tokens["palettes"]["default"]["light"].keys())
    roles = parse_palette_values_roles(text)
    add_value_check(
        platform,
        "palettes/ROLES",
        expected_roles,
        roles,
        "%s" % (expected_roles,),
        "%s" % (roles,) if roles is not None else "(缺失)",
        rel_path,
    )

    palette_names = list(tokens["paletteApi"]["values"])
    themes = list(tokens["paletteApi"]["themes"])
    blocks = parse_palette_values_blocks(text)
    if blocks is None:
        add_check(platform, "palettes/RAW", False, "可解析 RAW 色值表", "缺失或解析失败", rel_path)
        return

    block_map = {}
    duplicates = []
    for block in blocks:
        key = (block["palette"], block["theme"])
        if key in block_map:
            duplicates.append("%s/%s" % key)
        block_map[key] = block

    expected_keys = [(p, t) for p in palette_names for t in themes]
    missing = ["%s/%s" % key for key in expected_keys if key not in block_map]
    unexpected = ["%s/%s" % key for key in block_map if key not in expected_keys]
    add_check(
        platform,
        "palettes/RAW.blocks",
        not missing and not unexpected and not duplicates,
        "覆盖 %d 个 palette/theme 组合且无重复" % len(expected_keys),
        "发现 %d 块；缺失=%s；多余=%s；重复=%s" % (
            len(blocks),
            missing or "无",
            unexpected or "无",
            duplicates or "无",
        ),
        rel_path,
    )

    for palette_name in palette_names:
        if palette_name not in tokens["palettes"]:
            continue
        for theme in themes:
            if theme not in tokens["palettes"][palette_name]:
                continue
            expected_palette = tokens["palettes"][palette_name][theme]
            block = block_map.get((palette_name, theme))
            if block is None:
                add_check(
                    platform,
                    "palettes/%s.%s.block" % (palette_name, theme),
                    False,
                    "存在色值块",
                    "缺失",
                    rel_path,
                )
                continue
            strings = block["strings"]
            keys = strings[0::2]
            values = strings[1::2]
            add_value_check(
                platform,
                "palettes/%s.%s.keys" % (palette_name, theme),
                expected_roles,
                keys,
                "按 ROLES 顺序共 %d 项" % len(expected_roles),
                "共 %d 项%s" % (
                    len(keys),
                    "，顺序一致" if keys == expected_roles else "，顺序或内容不一致",
                ),
                rel_path,
            )
            if len(strings) % 2 != 0:
                add_check(
                    platform,
                    "palettes/%s.%s.pairs" % (palette_name, theme),
                    False,
                    "键值成对",
                    "字符串数量为 %d" % len(strings),
                    rel_path,
                )
                continue
            value_map = dict(zip(keys, values))
            for role, expected_hex in expected_palette.items():
                add_color_check(
                    platform,
                    "palettes/%s.%s.%s" % (palette_name, theme, role),
                    expected_hex,
                    value_map.get(role),
                    rel_path,
                )


def check_jvm(root, tokens, platform):
    platform["files"] = [JVM_TOKENS_REL, JVM_PALETTES_REL]

    tokens_java = root / JVM_TOKENS_REL
    if not tokens_java.is_file():
        add_check(platform, "tokens/file", False, "存在", "缺失", JVM_TOKENS_REL)
    else:
        try:
            check_jvm_tokens_java(platform, tokens, tokens_java.read_text(encoding="utf-8"), JVM_TOKENS_REL)
        except Exception as exc:  # noqa: BLE001
            add_check(platform, "tokens/parse", False, "可解析", "解析失败: %s" % exc, JVM_TOKENS_REL)

    palettes_java = root / JVM_PALETTES_REL
    if not palettes_java.is_file():
        add_check(platform, "palettes/file", False, "存在", "缺失", JVM_PALETTES_REL)
    else:
        try:
            check_jvm_palette_values_java(
                platform, tokens, palettes_java.read_text(encoding="utf-8"), JVM_PALETTES_REL
            )
        except Exception as exc:  # noqa: BLE001
            add_check(platform, "palettes/parse", False, "可解析", "解析失败: %s" % exc, JVM_PALETTES_REL)


# ---------------------------------------------------------------------------
# Go 平台校验
# ---------------------------------------------------------------------------

def strip_go_comments(text):
    out = []
    i = 0
    n = len(text)
    quote = None
    while i < n:
        ch = text[i]
        if quote:
            out.append(ch)
            if quote == "`":
                if ch == "`":
                    quote = None
            else:
                if ch == "\\" and i + 1 < n:
                    out.append(text[i + 1])
                    i += 2
                    continue
                if ch == quote:
                    quote = None
            i += 1
            continue
        if ch in "\"`'":
            quote = ch
            out.append(ch)
            i += 1
            continue
        if ch == "/" and i + 1 < n and text[i + 1] == "/":
            while i < n and text[i] != "\n":
                out.append(" ")
                i += 1
            continue
        if ch == "/" and i + 1 < n and text[i + 1] == "*":
            i += 2
            while i < n and not (text[i] == "*" and i + 1 < n and text[i + 1] == "/"):
                out.append("\n" if text[i] == "\n" else " ")
                i += 1
            i += 2
            continue
        out.append(ch)
        i += 1
    return "".join(out)


def find_go_unquoted(text, target):
    quote = None
    i = 0
    while i < len(text):
        ch = text[i]
        if quote:
            if quote != "`" and ch == "\\" and i + 1 < len(text):
                i += 2
                continue
            if ch == quote:
                quote = None
        else:
            if ch in "\"`'":
                quote = ch
            elif ch == target:
                return i
        i += 1
    return -1


def go_composite_item(raw):
    brace = find_go_unquoted(raw, "{")
    if brace == -1:
        return raw.strip()
    result = scan_go_composite(raw, brace)
    if result is None:
        return None
    items, end = result
    if raw[end:].strip():
        return None
    return items


def scan_go_composite(text, start):
    items = []
    i = start + 1
    n = len(text)
    while i < n:
        while i < n and (text[i].isspace() or text[i] == ","):
            i += 1
        if i >= n:
            return None
        if text[i] == "}":
            return items, i + 1
        item_start = i
        depth = 0
        quote = None
        while i < n:
            ch = text[i]
            if quote:
                if quote != "`" and ch == "\\" and i + 1 < n:
                    i += 2
                    continue
                if ch == quote:
                    quote = None
            else:
                if ch in "\"`'":
                    quote = ch
                elif ch in "([{":
                    depth += 1
                elif ch in ")]}":
                    if ch == "}" and depth == 0:
                        break
                    if depth > 0:
                        depth -= 1
                elif ch == "," and depth == 0:
                    break
            i += 1
        raw = text[item_start:i].strip()
        if not raw:
            return None
        parsed = go_composite_item(raw)
        if parsed is None:
            return None
        items.append(parsed)
    return None


def go_composite(expr):
    if expr is None:
        return None
    brace = find_go_unquoted(expr, "{")
    if brace == -1:
        return None
    result = scan_go_composite(expr, brace)
    if result is None:
        return None
    return result[0]


def go_expr(text, name):
    m = re.search(r"(?m)^\s*(?:(?:const|var)\s+)?" + re.escape(name) + r"\s*=\s*", text)
    if not m:
        return None
    i = m.end()
    start = i
    depth = 0
    quote = None
    while i < len(text):
        ch = text[i]
        if quote:
            if quote != "`" and ch == "\\" and i + 1 < len(text):
                i += 2
                continue
            if ch == quote:
                quote = None
        else:
            if ch in "\"`'":
                quote = ch
            elif ch in "([{":
                depth += 1
            elif ch in ")]}":
                depth -= 1
            elif ch == "\n" and depth == 0:
                break
            elif ch == ";" and depth == 0:
                break
        i += 1
    value = text[start:i].strip()
    return value if value else None


def go_func_body(text, name):
    m = re.search(r"(?m)^func\s+" + re.escape(name) + r"\s*\([^)]*\)[^{]*\{", text)
    if not m:
        return None
    open_index = text.index("{", m.start())
    depth = 0
    quote = None
    i = open_index
    while i < len(text):
        ch = text[i]
        if quote:
            if quote != "`" and ch == "\\" and i + 1 < len(text):
                i += 2
                continue
            if ch == quote:
                quote = None
        else:
            if ch in "\"`'":
                quote = ch
            elif ch == "{":
                depth += 1
            elif ch == "}":
                depth -= 1
                if depth == 0:
                    return text[open_index + 1:i]
        i += 1
    return None


def go_string(expr):
    if not isinstance(expr, str):
        return None
    stripped = expr.strip()
    if len(stripped) < 2 or not (stripped.startswith('"') and stripped.endswith('"')):
        return None
    try:
        value = json.loads(stripped)
        return value if isinstance(value, str) else None
    except json.JSONDecodeError:
        return stripped[1:-1]


def go_int(expr):
    if not isinstance(expr, str):
        return None
    stripped = expr.strip()
    try:
        return int(stripped, 0)
    except ValueError:
        return None


def go_float(expr):
    if not isinstance(expr, str):
        return None
    stripped = expr.strip()
    try:
        return float(stripped)
    except ValueError:
        return None


def go_int_array(expr):
    items = go_composite(expr)
    if items is None or any(isinstance(item, list) for item in items):
        return None
    values = []
    for item in items:
        parsed = go_int(item)
        if parsed is None:
            return None
        values.append(parsed)
    return values


def go_float_array(expr):
    items = go_composite(expr)
    if items is None or any(isinstance(item, list) for item in items):
        return None
    values = []
    for item in items:
        parsed = go_float(item)
        if parsed is None:
            return None
        values.append(round(parsed, 6))
    return values


def go_float_list_node(node):
    if isinstance(node, list):
        if any(isinstance(item, list) for item in node):
            return None
        values = []
        for item in node:
            parsed = go_float(item)
            if parsed is None:
                return None
            values.append(round(parsed, 6))
        return values
    if isinstance(node, str):
        return go_float_array("{%s}" % node)
    return None


def go_string_array(expr):
    items = go_composite(expr)
    if items is None or any(isinstance(item, list) for item in items):
        return None
    values = []
    for item in items:
        parsed = go_string(item)
        if parsed is None:
            return None
        values.append(parsed)
    return values


def go_ident_array(expr):
    items = go_composite(expr)
    if items is None or any(isinstance(item, list) for item in items):
        return None
    for item in items:
        if not re.fullmatch(r"[A-Za-z_]\w*", item.strip()):
            return None
    return [item.strip() for item in items]


def go_hex_from_color_expr(expr):
    if expr is None:
        return None
    m = re.search(r"ParseHex\s*\(\s*(\"(?:[^\"\\]|\\.)*\")\s*\)", expr)
    if m:
        return go_string(m.group(1))
    return None


def go_nrgba_hex(node):
    if not isinstance(node, list) or len(node) != 4:
        return None
    values = []
    for item in node:
        if isinstance(item, list):
            return None
        parsed = go_int(item)
        if parsed is None or not 0 <= parsed <= 255:
            return None
        values.append(parsed)
    if values[3] != 0xFF:
        return "rgba(%d,%d,%d,%d)" % tuple(values)
    return "#%02x%02x%02x" % (values[0], values[1], values[2])


def go_shadow_specs(expr):
    items = go_composite(expr)
    if items is None:
        return None
    if items and isinstance(items[0], list):
        raw_specs = items
    else:
        raw_specs = [items]
    specs = []
    for raw in raw_specs:
        if not isinstance(raw, list) or len(raw) != 6:
            return None
        coords = [go_float(raw[i]) for i in range(4)]
        opacity = go_float(raw[4])
        color = go_hex_from_color_expr(raw[5]) if isinstance(raw[5], str) else None
        if any(value is None for value in coords) or opacity is None or color is None:
            return None
        x, y, blur, spread = coords
        specs.append((x, y, blur, spread, norm_hex(color), round(opacity, 6)))
    return specs


def parse_go_enum_names(text, type_name):
    m = re.search(
        r"const\s*\(([^)]*\b" + re.escape(type_name) + r"\s*=\s*iota\b[^)]*)\)",
        text,
        re.S,
    )
    if not m:
        return None
    names = []
    for line in m.group(1).splitlines():
        stripped = line.strip()
        if not stripped:
            continue
        first = re.match(r"([A-Za-z_]\w*)", stripped)
        if first:
            names.append(first.group(1))
    return names or None


def go_enum_key(ident, prefix):
    if ident is None:
        return None
    if ident.startswith(prefix):
        rest = ident[len(prefix):]
        return rest[:1].lower() + rest[1:] if rest else ""
    return ident[:1].lower() + ident[1:]


def go_color_role_key(ident):
    if ident is None or not ident.startswith("Color"):
        return None
    rest = ident[len("Color"):]
    if rest == "BG":
        return "bg"
    return rest[:1].lower() + rest[1:] if rest else None


def go_fallback_ident(body):
    if body is None:
        return None
    matches = re.findall(r"\breturn\s+([A-Za-z_]\w*)\b", body)
    return matches[-1] if matches else None


def parse_go_tint_pairs(text):
    body = go_func_body(text, "TintPair")
    if body is None:
        return None
    pairs = {}
    for m in re.finditer(r"case\s+(Color\w+)\s*:\s*return\s+(Color\w+)", body):
        source = go_color_role_key(m.group(1))
        target = go_color_role_key(m.group(2))
        if source and target:
            pairs[source] = target
    return pairs or None


def check_go_tokens_go(platform, tokens, text, rel_path):
    text = strip_go_comments(text)

    def record_string(key, expected, raw):
        add_string_check(platform, key, expected, go_string(raw), rel_path)

    def record_number(key, expected, raw, parser):
        parsed = parser(raw) if isinstance(raw, str) else None
        add_number_check(platform, key, expected, raw if isinstance(raw, str) else None, parsed, rel_path)

    def record_color_check(key, expected_hex, expr):
        actual = go_hex_from_color_expr(expr) if isinstance(expr, str) else None
        add_color_check(
            platform,
            key,
            expected_hex,
            actual if actual is not None else expr,
            rel_path,
        )

    record_string("tokens/NAME", tokens["name"], go_expr(text, "DesignLanguageName"))
    record_string("tokens/VERSION", tokens["version"], go_expr(text, "DesignLanguageVersion"))
    record_string("tokens/source", TOKENS_REL, go_expr(text, "TokensSource"))

    defaults = tokens["defaults"]
    default_specs = (
        ("theme", "ThemeModeFromKey", "Theme"),
        ("palette", "PaletteNameFromKey", "Palette"),
        ("density", "DensityFromKey", "Density"),
        ("surface", "SurfaceModeFromKey", "Surface"),
        ("transparency", "TransparencyLevelFromKey", "Transparency"),
        ("radius", "RadiusModeFromKey", "RadiusMode"),
    )
    palette_fallback = None
    for key, func_name, prefix in default_specs:
        body = go_func_body(text, func_name)
        actual_key = go_enum_key(go_fallback_ident(body), prefix)
        if key == "palette":
            palette_fallback = actual_key
        add_string_check(platform, "tokens/defaults.%s" % key, defaults[key], actual_key, rel_path)

    palette_api = tokens["paletteApi"]
    add_string_check(
        platform,
        "tokens/paletteApi.default",
        palette_api["default"],
        palette_fallback,
        rel_path,
    )
    add_string_check(
        platform,
        "tokens/paletteApi.unknownValue",
        palette_api["unknownValue"],
        palette_fallback,
        rel_path,
    )

    theme_names = parse_go_enum_names(text, "ThemeMode")
    actual_themes = [go_enum_key(name, "Theme") for name in theme_names] if theme_names else None
    add_value_check(
        platform,
        "tokens/themes.order",
        list(palette_api["themes"]),
        actual_themes,
        "%s" % (list(palette_api["themes"]),),
        "%s" % (actual_themes,) if actual_themes is not None else "(缺失)",
        rel_path,
    )

    palette_keys = go_string_array(go_expr(text, "paletteKeys"))
    expected_palette_values = list(palette_api["values"])
    add_value_check(
        platform,
        "tokens/paletteApi.values",
        expected_palette_values,
        palette_keys,
        "%s" % (expected_palette_values,),
        "%s" % (palette_keys,) if palette_keys is not None else "(缺失)",
        rel_path,
    )
    palette_labels = go_string_array(go_expr(text, "paletteLabels"))
    expected_palette_labels = [
        tokens["palettes"].get(name, {}).get("label") for name in expected_palette_values
    ]
    add_value_check(
        platform,
        "palettes/labels",
        expected_palette_labels,
        palette_labels,
        "%s" % (expected_palette_labels,),
        "%s" % (palette_labels,) if palette_labels is not None else "(缺失)",
        rel_path,
    )

    role_names = parse_go_enum_names(text, "ColorRole")
    if role_names and role_names[-1] == "ColorRoleCount":
        role_names = role_names[:-1]
    actual_role_order = [go_color_role_key(name) for name in role_names] if role_names else None
    expected_roles = list(tokens["palettes"]["default"]["light"].keys())
    add_value_check(
        platform,
        "tokens/colorRoles.order",
        expected_roles,
        actual_role_order,
        "%s" % (expected_roles,),
        "%s" % (actual_role_order,) if actual_role_order is not None else "(缺失)",
        rel_path,
    )
    color_role_keys = go_string_array(go_expr(text, "colorRoleKeys"))
    add_value_check(
        platform,
        "tokens/colorRoles.keys",
        expected_roles,
        color_role_keys,
        "%s" % (expected_roles,),
        "%s" % (color_role_keys,) if color_role_keys is not None else "(缺失)",
        rel_path,
    )

    for name, const_name in (
        ("sm", "RadiusSM"),
        ("md", "RadiusMD"),
        ("lg", "RadiusLG"),
        ("xl", "RadiusXL"),
    ):
        record_number(
            "tokens/radius.%s" % name,
            tokens["radius"][name],
            go_expr(text, const_name),
            go_int,
        )
    subtle = tokens["radiusModes"]["subtle"]
    for name, const_name in (
        ("panel", "RadiusSubtlePanel"),
        ("control", "RadiusSubtleControl"),
        ("micro", "RadiusSubtleMicro"),
    ):
        record_number(
            "tokens/radiusModes.subtle.%s" % name,
            subtle[name],
            go_expr(text, const_name),
            go_int,
        )
    record_number(
        "tokens/radiusModes.none",
        tokens["radiusModes"]["none"],
        go_expr(text, "RadiusNone"),
        go_int,
    )

    spacing_actual = go_int_array(go_expr(text, "Spacing"))
    add_value_check(
        platform,
        "tokens/spacing",
        tokens["spacing"],
        spacing_actual,
        "%s" % (tokens["spacing"],),
        "%s" % (spacing_actual,) if spacing_actual is not None else "(缺失)",
        rel_path,
    )

    for theme in ("light", "dark"):
        highlight = tokens["themes"][theme]["highlight"]
        suffix = theme.capitalize()
        record_color_check(
            "tokens/themes.%s.highlight.color" % theme,
            highlight["color"],
            go_expr(text, "HighlightColor%s" % suffix),
        )
        record_number(
            "tokens/themes.%s.highlight.opacity" % theme,
            highlight["opacity"],
            go_expr(text, "HighlightOpacity%s" % suffix),
            go_float,
        )

    lighting = tokens["lighting"]
    record_number(
        "tokens/lighting.highlightEnd",
        lighting["highlightEnd"],
        go_expr(text, "HighlightEnd"),
        go_float,
    )
    record_string(
        "tokens/lighting.source",
        lighting["source"],
        go_expr(text, "LightingSource"),
    )

    ambient = tokens["ambient"]
    record_number(
        "tokens/ambient.blurReference",
        ambient["blurReference"],
        go_expr(text, "AmbientBlurReference"),
        go_int,
    )
    for key, const_name in (
        ("start", "AmbientWashStart"),
        ("middle", "AmbientWashMiddle"),
        ("end", "AmbientWashEnd"),
    ):
        record_number(
            "tokens/ambient.tintOpacity.%s" % key,
            ambient["tintOpacity"][key],
            go_expr(text, const_name),
            go_float,
        )
    tint_pairs = parse_go_tint_pairs(text)
    for key, expected in ambient["tintPairs"].items():
        actual = tint_pairs.get(key) if tint_pairs is not None else None
        add_string_check(
            platform,
            "tokens/ambient.tintPairs.%s" % key,
            expected,
            actual,
            rel_path,
        )

    control_glass = tokens["controlGlass"]
    record_number(
        "tokens/controlGlass.actionOpacity",
        control_glass["actionOpacity"],
        go_expr(text, "ControlGlassActionOpacity"),
        go_float,
    )
    for theme in ("light", "dark"):
        record_number(
            "tokens/controlGlass.statusOpacity.%s" % theme,
            control_glass["statusOpacity"][theme],
            go_expr(text, "ControlGlassStatusOpacity"),
            go_float,
        )
        record_number(
            "tokens/controlGlass.trackOpacity.%s" % theme,
            control_glass["trackOpacity"][theme],
            go_expr(text, "ControlGlassTrackOpacity"),
            go_float,
        )
    for theme in ("light", "dark"):
        suffix = theme.capitalize()
        for field in ("actionInk", "dangerInk", "trackInk"):
            const_name = "ControlGlass%s%s" % (suffix, field[:1].upper() + field[1:])
            record_color_check(
                "tokens/controlGlass.%s.%s" % (theme, field),
                control_glass[theme][field],
                go_expr(text, const_name),
            )

    reduced = tokens["reducedTransparency"]
    record_number(
        "tokens/reducedTransparency.blur",
        reduced["blur"],
        go_expr(text, "ReducedBlur"),
        go_int,
    )
    record_number(
        "tokens/reducedTransparency.fillOpacity",
        reduced["fillOpacity"],
        go_expr(text, "ReducedFillOpacity"),
        go_float,
    )

    nested = tokens["surfaceModes"]["nestedLayers"]
    record_number(
        "tokens/surfaceModes.nestedLayers.maxDepth",
        nested["maxDepth"],
        go_expr(text, "NestedMaxDepth"),
        go_int,
    )
    nested_tints_ident = go_ident_array(go_expr(text, "NestedTints"))
    actual_tints = (
        [go_color_role_key(ident) for ident in nested_tints_ident]
        if nested_tints_ident is not None
        else None
    )
    expected_tints = [item["tint"] for item in nested["levels"]]
    add_value_check(
        platform,
        "tokens/surfaceModes.nestedLayers.tints",
        expected_tints,
        actual_tints,
        "%s" % (expected_tints,),
        "%s" % (actual_tints,) if actual_tints is not None else "(缺失)",
        rel_path,
    )
    actual_mixes = go_float_array(go_expr(text, "NestedMixes"))
    expected_mixes = [round(float(item["mix"]), 6) for item in nested["levels"]]
    add_value_check(
        platform,
        "tokens/surfaceModes.nestedLayers.mixes",
        expected_mixes,
        actual_mixes,
        "%s" % (expected_mixes,),
        "%s" % (actual_mixes,) if actual_mixes is not None else "(缺失)",
        rel_path,
    )

    def row_field(row, index):
        if isinstance(row, list) and len(row) > index:
            return row[index]
        return None

    def row_label(row):
        return go_string(row_field(row, 0))

    def build_row_map(rows):
        mapping = {}
        keys = []
        if not isinstance(rows, list):
            return mapping, keys
        for row in rows:
            if not isinstance(row, list):
                continue
            key = row_label(row)
            if key is None:
                continue
            keys.append(key)
            mapping[key] = row
        return mapping, keys

    surface_rows = go_composite(go_expr(text, "surfaceModeInfos"))
    surface_map, surface_keys = build_row_map(surface_rows)
    expected_surface_values = list(tokens["surfaceModes"]["values"])
    add_value_check(
        platform,
        "tokens/surfaceModes.values",
        expected_surface_values,
        surface_keys if isinstance(surface_rows, list) else None,
        "%s" % (expected_surface_values,),
        "%s" % (surface_keys,) if isinstance(surface_rows, list) else "(缺失)",
        rel_path,
    )
    for mode, mode_tokens in tokens["surfaceModes"]["modes"].items():
        row = surface_map.get(mode)
        if row is None:
            add_check(
                platform,
                "tokens/surfaceModes.modes.%s.row" % mode,
                False,
                "存在 %s 行" % mode,
                "缺失",
                rel_path,
            )
            continue
        record_string(
            "tokens/surfaceModes.modes.%s.label.zh" % mode,
            mode_tokens["label"]["zh"],
            row_field(row, 1),
        )
        record_string(
            "tokens/surfaceModes.modes.%s.label.en" % mode,
            mode_tokens["label"]["en"],
            row_field(row, 2),
        )
        record_number(
            "tokens/surfaceModes.modes.%s.blur" % mode,
            mode_tokens["blur"],
            row_field(row, 3),
            go_int,
        )
        record_number(
            "tokens/surfaceModes.modes.%s.opacity.light" % mode,
            mode_tokens["opacity"]["light"],
            row_field(row, 4),
            go_float,
        )
        record_number(
            "tokens/surfaceModes.modes.%s.opacity.dark" % mode,
            mode_tokens["opacity"]["dark"],
            row_field(row, 5),
            go_float,
        )
        record_number(
            "tokens/surfaceModes.modes.%s.controlOpacity.action" % mode,
            mode_tokens["controlOpacity"]["action"],
            row_field(row, 6),
            go_float,
        )
        record_number(
            "tokens/surfaceModes.modes.%s.controlOpacity.status" % mode,
            mode_tokens["controlOpacity"]["status"],
            row_field(row, 7),
            go_float,
        )
        record_number(
            "tokens/surfaceModes.nestedLayers.opacityStep.%s" % mode,
            nested["opacityStep"][mode],
            row_field(row, 8),
            go_float,
        )

    transparency_rows = go_composite(go_expr(text, "transparencyInfos"))
    transparency_map, _ = build_row_map(transparency_rows)
    for level_name, level in tokens["transparencyLevels"]["levels"].items():
        row = transparency_map.get(level_name)
        if row is None:
            add_check(
                platform,
                "tokens/transparencyLevels.%s.row" % level_name,
                False,
                "存在 %s 行" % level_name,
                "缺失",
                rel_path,
            )
            continue
        record_string(
            "tokens/transparencyLevels.%s.label.zh" % level_name,
            level["label"]["zh"],
            row_field(row, 1),
        )
        record_string(
            "tokens/transparencyLevels.%s.label.en" % level_name,
            level["label"]["en"],
            row_field(row, 2),
        )
        for theme_index, theme in enumerate(("light", "dark")):
            fill = level["fillOpacity"][theme]
            for tier, column in (("soft", 3), ("frosted", 4), ("glass", 5)):
                node = row_field(row, column)
                values = go_float_list_node(node)
                actual = values[theme_index] if values is not None and len(values) > theme_index else None
                raw_scalar = (
                    node[theme_index]
                    if isinstance(node, list) and len(node) > theme_index
                    else node
                )
                add_number_check(
                    platform,
                    "tokens/transparencyLevels.%s.fillOpacity.%s.%s" % (level_name, theme, tier),
                    fill[tier],
                    raw_scalar if raw_scalar is not None else None,
                    actual,
                    rel_path,
                )
            state = level["stateOpacity"][theme]
            for state_name, column in (
                ("action", 6),
                ("status", 7),
                ("track", 8),
                ("tableHead", 9),
                ("tableRow", 10),
                ("tableHover", 11),
            ):
                if state_name not in state:
                    continue
                node = row_field(row, column)
                values = go_float_list_node(node)
                actual = values[theme_index] if values is not None and len(values) > theme_index else None
                raw_scalar = (
                    node[theme_index]
                    if isinstance(node, list) and len(node) > theme_index
                    else node
                )
                add_number_check(
                    platform,
                    "tokens/transparencyLevels.%s.stateOpacity.%s.%s" % (level_name, theme, state_name),
                    state[state_name],
                    raw_scalar if raw_scalar is not None else None,
                    actual,
                    rel_path,
                )
        for wash_key, column in (("start", 12), ("middle", 13), ("end", 14)):
            record_number(
                "tokens/transparencyLevels.%s.washOpacity.%s" % (level_name, wash_key),
                level["washOpacity"][wash_key],
                row_field(row, column),
                go_float,
            )
        record_number(
            "tokens/transparencyLevels.%s.dialogBackdropOpacity" % level_name,
            level["dialogBackdropOpacity"],
            row_field(row, 15),
            go_float,
        )

    reduced_row = transparency_map.get("reduced")
    if reduced_row is None:
        add_check(
            platform,
            "tokens/reducedTransparency.row",
            False,
            "存在 reduced 行",
            "缺失",
            rel_path,
        )
    else:
        fill_value = round(float(reduced["fillOpacity"]), 6)
        expected_reduced = [fill_value, fill_value]
        for field, column in (
            ("soft", 3),
            ("frosted", 4),
            ("glass", 5),
            ("action", 6),
            ("status", 7),
            ("track", 8),
            ("tableHead", 9),
            ("tableRow", 10),
        ):
            node = row_field(reduced_row, column)
            parsed = go_float_list_node(node)
            add_value_check(
                platform,
                "tokens/reducedTransparency.%s" % field,
                expected_reduced,
                parsed,
                "%s" % (expected_reduced,),
                "%s" % (parsed,) if parsed is not None else "(缺失)",
                rel_path,
            )
        mica_state = tokens["transparencyLevels"]["levels"].get("mica", {}).get("stateOpacity", {})
        reduced_hover = row_field(reduced_row, 11)
        parsed_hover = go_float_list_node(reduced_hover)
        mica_hover = [mica_state.get("light", {}).get("tableHover"), mica_state.get("dark", {}).get("tableHover")]
        if all(v is not None for v in mica_hover):
            add_value_check(
                platform,
                "tokens/reducedTransparency.tableHover",
                mica_hover,
                parsed_hover,
                "%s" % (mica_hover,),
                "%s" % (parsed_hover,) if parsed_hover is not None else "(缺失)",
                rel_path,
            )
        mica_wash = tokens["transparencyLevels"]["levels"].get("mica", {}).get("washOpacity", {})
        for wash_key, column in (("start", 12), ("middle", 13), ("end", 14)):
            if wash_key in mica_wash:
                record_number(
                    "tokens/reducedTransparency.washOpacity.%s" % wash_key,
                    mica_wash[wash_key],
                    row_field(reduced_row, column),
                    go_float,
                )

    density_rows = go_composite(go_expr(text, "densityInfos"))
    density_map, _ = build_row_map(density_rows)
    for mode, mode_tokens in tokens["density"].items():
        row = density_map.get(mode)
        if row is None:
            add_check(
                platform,
                "tokens/density.%s.row" % mode,
                False,
                "存在 %s 行" % mode,
                "缺失",
                rel_path,
            )
            continue
        record_number(
            "tokens/density.%s.controlHeight" % mode,
            mode_tokens["controlHeight"],
            row_field(row, 1),
            go_int,
        )
        record_number(
            "tokens/density.%s.cardPadding" % mode,
            mode_tokens["cardPadding"],
            row_field(row, 2),
            go_int,
        )

    expected_fonts = list(tokens["typography"]["font"])
    actual_fonts = go_string_array(go_expr(text, "FontCandidates"))
    add_value_check(
        platform,
        "tokens/typography.font",
        expected_fonts,
        actual_fonts,
        "%s" % (expected_fonts,),
        "%s" % (actual_fonts,) if actual_fonts is not None else "(缺失)",
        rel_path,
    )
    typography_rows = go_composite(go_expr(text, "typographyInfos"))
    typography_map, _ = build_row_map(typography_rows)
    for role, metrics in tokens["typography"]["roles"].items():
        row = typography_map.get(role)
        if row is None:
            add_check(
                platform,
                "tokens/typography.roles.%s.row" % role,
                False,
                "存在 %s 行" % role,
                "缺失",
                rel_path,
            )
            continue
        record_number(
            "tokens/typography.roles.%s.size" % role,
            metrics["size"],
            row_field(row, 1),
            go_int,
        )
        record_number(
            "tokens/typography.roles.%s.lineHeight" % role,
            metrics["lineHeight"],
            row_field(row, 2),
            go_int,
        )
        record_number(
            "tokens/typography.roles.%s.weight" % role,
            metrics["weight"],
            row_field(row, 3),
            go_int,
        )

    motion = tokens["motion"]
    press = motion["press"]
    record_number(
        "tokens/motion.fast",
        motion["fast"],
        go_expr(text, "MotionFastMs"),
        go_int,
    )
    record_number(
        "tokens/motion.slow",
        motion["slow"],
        go_expr(text, "MotionSlowMs"),
        go_int,
    )
    record_number(
        "tokens/motion.reduced",
        motion["reduced"],
        go_expr(text, "MotionReducedMs"),
        go_int,
    )
    expected_ease = [round(float(v), 6) for v in motion["ease"]]
    actual_ease = go_float_array(go_expr(text, "MotionEase"))
    add_value_check(
        platform,
        "tokens/motion.ease",
        expected_ease,
        actual_ease,
        "%s" % (expected_ease,),
        "%s" % (actual_ease,) if actual_ease is not None else "(缺失)",
        rel_path,
    )
    record_number(
        "tokens/motion.press.scale",
        press["scale"],
        go_expr(text, "MotionPressScale"),
        go_float,
    )
    record_number(
        "tokens/motion.press.duration",
        press["duration"],
        go_expr(text, "MotionPressDuration"),
        go_int,
    )
    expected_release_ease = [round(float(v), 6) for v in press["releaseEase"]]
    actual_release_ease = go_float_array(go_expr(text, "MotionReleaseEase"))
    add_value_check(
        platform,
        "tokens/motion.press.releaseEase",
        expected_release_ease,
        actual_release_ease,
        "%s" % (expected_release_ease,),
        "%s" % (actual_release_ease,) if actual_release_ease is not None else "(缺失)",
        rel_path,
    )

    shadow_specs = (
        ("shadowLight", "tokens/themes.light.shadow", expected_shadows(tokens["themes"]["light"]["shadow"])),
        ("shadowDark", "tokens/themes.dark.shadow", expected_shadows(tokens["themes"]["dark"]["shadow"])),
        (
            "shadowFloatLight",
            "tokens/themes.light.shadowFloat",
            expected_shadows(tokens["themes"]["light"]["shadowFloat"]),
        ),
        (
            "shadowFloatDark",
            "tokens/themes.dark.shadowFloat",
            expected_shadows(tokens["themes"]["dark"]["shadowFloat"]),
        ),
        (
            "shadowDirectionalLight",
            "tokens/shadowDirectional.light",
            [expected_shadow(tokens["shadowDirectional"]["light"])],
        ),
        (
            "shadowDirectionalDark",
            "tokens/shadowDirectional.dark",
            [expected_shadow(tokens["shadowDirectional"]["dark"])],
        ),
    )
    for const_name, key, expected_list in shadow_specs:
        expr = go_expr(text, const_name)
        actual_list = go_shadow_specs(expr)
        add_value_check(
            platform,
            key,
            expected_list,
            actual_list,
            format_shadow_list(expected_list),
            format_shadow_list(actual_list) if actual_list is not None else "(缺失)",
            rel_path,
        )


def parse_go_palette_values(text):
    text = strip_go_comments(text)
    m = re.search(
        r"(?m)^\s*var\s+paletteValues\s*=\s*((?:\[\s*\d+\s*\])+)\s*[\w.]*\s*\{",
        text,
    )
    if not m:
        return None, None
    dims = [int(value) for value in re.findall(r"\d+", m.group(1))]
    brace = text.index("{", m.end() - 1)
    result = scan_go_composite(text, brace)
    if result is None:
        return dims, None
    return dims, result[0]


def validate_go_palette_shape(blocks, palettes, themes, roles):
    if not isinstance(blocks, list):
        return "无法解析色值数组"
    if len(blocks) != len(palettes):
        return "色卡数=%d，期望=%d" % (len(blocks), len(palettes))
    for palette_name, palette_block in zip(palettes, blocks):
        if not isinstance(palette_block, list) or len(palette_block) != len(themes):
            count = len(palette_block) if isinstance(palette_block, list) else "无法解析"
            return "色卡 %s 主题数=%s，期望=%d" % (palette_name, count, len(themes))
        for theme, theme_block in zip(themes, palette_block):
            if not isinstance(theme_block, list) or len(theme_block) != len(roles):
                count = len(theme_block) if isinstance(theme_block, list) else "无法解析"
                return "色卡 %s/%s 颜色数=%s，期望=%d" % (
                    palette_name,
                    theme,
                    count,
                    len(roles),
                )
            for index, color_block in enumerate(theme_block):
                if not isinstance(color_block, list) or len(color_block) != 4:
                    count = len(color_block) if isinstance(color_block, list) else "无法解析"
                    return "色卡 %s/%s 第 %d 项通道数=%s，期望=4" % (
                        palette_name,
                        theme,
                        index,
                        count,
                    )
    return None


def check_go_palette_values_go(platform, tokens, text, rel_path):
    palette_names = list(tokens["paletteApi"]["values"])
    themes = list(tokens["paletteApi"]["themes"])
    roles = list(tokens["palettes"]["default"]["light"].keys())

    dims, blocks = parse_go_palette_values(text)
    shape_error = validate_go_palette_shape(blocks, palette_names, themes, roles) if blocks is not None else "无法解析色值数组"
    declared_ok = dims == [len(palette_names), len(themes), len(roles)]
    expected_declared = "[%d][%d][%d]" % (len(palette_names), len(themes), len(roles))
    expected_shape = "%s 且结构 %d×%d×%d×4" % (
        expected_declared,
        len(palette_names),
        len(themes),
        len(roles),
    )
    if dims is None and blocks is None:
        actual_shape = "未找到 paletteValues 声明"
    else:
        declared_display = (
            "[%s]" % "][".join(str(value) for value in dims) if dims is not None else "(缺失)"
        )
        actual_shape = "声明 %s；%s" % (
            declared_display,
            "结构 %d×%d×%d×4 一致" % (len(palette_names), len(themes), len(roles))
            if shape_error is None
            else shape_error,
        )
    add_check(
        platform,
        "palettes/values.shape",
        declared_ok and shape_error is None,
        expected_shape,
        actual_shape,
        rel_path,
    )
    if blocks is None or shape_error is not None:
        return

    for palette_index, palette_name in enumerate(palette_names):
        if palette_name not in tokens["palettes"]:
            continue
        for theme_index, theme in enumerate(themes):
            if theme not in tokens["palettes"][palette_name]:
                continue
            expected_palette = tokens["palettes"][palette_name][theme]
            for role_index, role in enumerate(roles):
                expected_hex = expected_palette.get(role)
                if expected_hex is None:
                    continue
                node = blocks[palette_index][theme_index][role_index]
                actual_hex = go_nrgba_hex(node)
                actual_display = (
                    actual_hex if actual_hex is not None else (str(node) if node is not None else None)
                )
                add_color_check(
                    platform,
                    "palettes/%s.%s.%s" % (palette_name, theme, role),
                    expected_hex,
                    actual_display,
                    rel_path,
                )


def check_go(root, tokens, platform):
    platform["files"] = [GO_TOKENS_REL, GO_PALETTES_REL]

    tokens_go = root / GO_TOKENS_REL
    if not tokens_go.is_file():
        add_check(platform, "tokens/file", False, "存在", "缺失", GO_TOKENS_REL)
    else:
        try:
            check_go_tokens_go(platform, tokens, tokens_go.read_text(encoding="utf-8"), GO_TOKENS_REL)
        except Exception as exc:  # noqa: BLE001
            add_check(platform, "tokens/parse", False, "可解析", "解析失败: %s" % exc, GO_TOKENS_REL)

    palettes_go = root / GO_PALETTES_REL
    if not palettes_go.is_file():
        add_check(platform, "palettes/file", False, "存在", "缺失", GO_PALETTES_REL)
    else:
        try:
            check_go_palette_values_go(
                platform, tokens, palettes_go.read_text(encoding="utf-8"), GO_PALETTES_REL
            )
        except Exception as exc:  # noqa: BLE001
            add_check(platform, "palettes/parse", False, "可解析", "解析失败: %s" % exc, GO_PALETTES_REL)


# ---------------------------------------------------------------------------
# Python 平台校验（基于 ast 静态解析，不执行被校验代码）
# ---------------------------------------------------------------------------

MISSING = object()

PY_SURFACE_INFO_FIELDS = (
    "key",
    "label_zh",
    "label_en",
    "blur",
    "light_opacity",
    "dark_opacity",
    "action_opacity",
    "status_opacity",
    "layer_opacity_step",
    "light_hover",
    "dark_hover",
)
PY_TRANSPARENCY_INFO_FIELDS = (
    "key",
    "label_zh",
    "label_en",
    "soft",
    "frosted",
    "glass",
    "action",
    "status",
    "track",
    "table_head",
    "table_row",
    "table_hover",
    "wash_start",
    "wash_middle",
    "wash_end",
    "dialog_backdrop",
)
PY_DENSITY_INFO_FIELDS = ("key", "control_height", "card_padding")
PY_TYPOGRAPHY_INFO_FIELDS = ("key", "size", "line_height", "weight")


def py_module_index(tree):
    consts = {}
    classes = {}
    funcs = {}
    for node in tree.body:
        if isinstance(node, ast.Assign):
            for target in node.targets:
                if isinstance(target, ast.Name):
                    consts[target.id] = node.value
        elif isinstance(node, ast.AnnAssign):
            if isinstance(node.target, ast.Name) and node.value is not None:
                consts[node.target.id] = node.value
        elif isinstance(node, ast.ClassDef):
            classes[node.name] = node
        elif isinstance(node, (ast.FunctionDef, ast.AsyncFunctionDef)):
            funcs[node.name] = node
    return {"consts": consts, "classes": classes, "funcs": funcs}


def py_value(node, module, depth=0):
    if node is None or depth > 20:
        return MISSING
    if isinstance(node, ast.Constant):
        return node.value
    if isinstance(node, ast.Name):
        expr = module["consts"].get(node.id)
        if expr is None:
            return MISSING
        return py_value(expr, module, depth + 1)
    if isinstance(node, ast.UnaryOp) and isinstance(node.op, ast.USub):
        operand = py_value(node.operand, module, depth + 1)
        if isinstance(operand, bool) or not isinstance(operand, (int, float)):
            return MISSING
        return -operand
    if isinstance(node, ast.Call) and isinstance(node.func, ast.Name) and not node.keywords:
        if node.func.id in ("parse_hex", "ParseHex") and len(node.args) == 1:
            value = py_value(node.args[0], module, depth + 1)
            return value if isinstance(value, str) else MISSING
        if node.func.id == "len" and len(node.args) == 1:
            value = py_value(node.args[0], module, depth + 1)
            return len(value) if isinstance(value, (tuple, list, dict, str)) else MISSING
    if isinstance(node, (ast.Tuple, ast.List)):
        values = []
        for elt in node.elts:
            if isinstance(elt, ast.Starred):
                return MISSING
            value = py_value(elt, module, depth + 1)
            if value is MISSING:
                return MISSING
            values.append(value)
        return tuple(values) if isinstance(node, ast.Tuple) else values
    return MISSING


def py_const_value(module, name):
    expr = module["consts"].get(name)
    if expr is None:
        return MISSING
    return py_value(expr, module)


def py_norm_sequence(value, round_floats=False):
    if not isinstance(value, (tuple, list)):
        return None
    out = []
    for item in value:
        if isinstance(item, bool):
            out.append(item)
        elif isinstance(item, float):
            out.append(round(item, 6) if round_floats else item)
        elif isinstance(item, (int, str)):
            out.append(item)
        else:
            return None
    return out


def py_enum_members(module, class_name):
    cls = module["classes"].get(class_name)
    if cls is None:
        return None
    members = []
    for stmt in cls.body:
        if not isinstance(stmt, ast.Assign):
            continue
        targets = [target for target in stmt.targets if isinstance(target, ast.Name)]
        if len(targets) != 1:
            continue
        value = py_value(stmt.value, module)
        if isinstance(value, int) and not isinstance(value, bool):
            members.append((targets[0].id, value))
    if not members:
        return None
    members.sort(key=lambda item: item[1])
    return members


def py_class_method(module, class_name, method_name):
    cls = module["classes"].get(class_name)
    if cls is None:
        return None
    for stmt in cls.body:
        if isinstance(stmt, (ast.FunctionDef, ast.AsyncFunctionDef)) and stmt.name == method_name:
            return stmt
    return None


def py_last_return(func_node):
    returns = [node for node in ast.walk(func_node) if isinstance(node, ast.Return)]
    if not returns:
        return None
    returns.sort(key=lambda node: (node.lineno, node.col_offset))
    return returns[-1]


def parse_call_infos(module, const_name, call_name, fields):
    expr = module["consts"].get(const_name)
    if not isinstance(expr, (ast.Tuple, ast.List)):
        return None
    infos = []
    for elt in expr.elts:
        if not isinstance(elt, ast.Call) or elt.keywords:
            return None
        if not isinstance(elt.func, ast.Name) or elt.func.id != call_name:
            return None
        if len(elt.args) != len(fields):
            return None
        values = [py_value(arg, module) for arg in elt.args]
        if any(value is MISSING for value in values):
            return None
        infos.append(dict(zip(fields, values)))
    return infos


def parse_python_surface_infos(module):
    return parse_call_infos(
        module, "_SURFACE_MODE_INFOS", "_SurfaceModeInfo", PY_SURFACE_INFO_FIELDS
    )


def parse_python_transparency_infos(module):
    return parse_call_infos(
        module, "_TRANSPARENCY_INFOS", "_TransparencyInfo", PY_TRANSPARENCY_INFO_FIELDS
    )


def parse_python_density_infos(module):
    return parse_call_infos(module, "_DENSITY_INFOS", "_DensityInfo", PY_DENSITY_INFO_FIELDS)


def parse_python_typography_infos(module):
    return parse_call_infos(
        module, "_TYPOGRAPHY_INFOS", "_TypographyInfo", PY_TYPOGRAPHY_INFO_FIELDS
    )


def py_enum_member_key(module, class_name, member_name):
    members = py_enum_members(module, class_name)
    if members is None:
        return None
    names = [name for name, _ in members]
    if member_name not in names:
        return None
    index = names.index(member_name)
    if class_name == "ColorRole":
        keys = py_const_value(module, "COLOR_ROLE_KEYS")
        return keys[index] if isinstance(keys, (tuple, list)) and index < len(keys) else None
    if class_name == "PaletteName":
        keys = py_const_value(module, "PALETTE_KEYS")
        return keys[index] if isinstance(keys, (tuple, list)) and index < len(keys) else None
    if class_name == "SurfaceMode":
        infos = parse_python_surface_infos(module)
        return infos[index]["key"] if infos is not None and index < len(infos) else None
    if class_name == "TransparencyLevel":
        infos = parse_python_transparency_infos(module)
        return infos[index]["key"] if infos is not None and index < len(infos) else None
    if class_name == "Density":
        infos = parse_python_density_infos(module)
        return infos[index]["key"] if infos is not None and index < len(infos) else None
    if class_name == "TypographyRole":
        infos = parse_python_typography_infos(module)
        return infos[index]["key"] if infos is not None and index < len(infos) else None
    return member_name.lower()


def py_expr_fallback_key(module, node, depth=0, class_context=None):
    if node is None or depth > 8:
        return None
    if isinstance(node, ast.IfExp):
        return py_expr_fallback_key(module, node.orelse, depth + 1, class_context)
    if isinstance(node, ast.Attribute) and isinstance(node.value, ast.Name):
        class_name = class_context if node.value.id == "cls" else node.value.id
        if class_name in module["classes"]:
            return py_enum_member_key(module, class_name, node.attr)
        return None
    if isinstance(node, ast.Call):
        func = node.func
        if (
            isinstance(func, ast.Attribute)
            and isinstance(func.value, ast.Name)
            and func.attr == "from_key"
        ):
            class_name = class_context if func.value.id == "cls" else func.value.id
            method = py_class_method(module, class_name, "from_key")
            if method is not None:
                last_return = py_last_return(method)
                if last_return is not None:
                    return py_expr_fallback_key(
                        module, last_return.value, depth + 1, class_name
                    )
    return None


def py_function_fallback_key(module, func_name):
    func = module["funcs"].get(func_name)
    if func is None:
        return None
    last_return = py_last_return(func)
    if last_return is None:
        return None
    return py_expr_fallback_key(module, last_return.value)


def py_enum_dict(module, const_name, enum_class):
    expr = module["consts"].get(const_name)
    if not isinstance(expr, ast.Dict):
        return None
    result = {}
    for key_node, value_node in zip(expr.keys, expr.values):
        if not (
            isinstance(key_node, ast.Attribute)
            and isinstance(key_node.value, ast.Name)
            and key_node.value.id == enum_class
        ):
            return None
        if not (
            isinstance(value_node, ast.Attribute)
            and isinstance(value_node.value, ast.Name)
            and value_node.value.id == enum_class
        ):
            return None
        key = py_enum_member_key(module, enum_class, key_node.attr)
        value = py_enum_member_key(module, enum_class, value_node.attr)
        if key is None or value is None:
            return None
        result[key] = value
    return result


def py_enum_sequence(module, const_name, enum_class):
    expr = module["consts"].get(const_name)
    if not isinstance(expr, (ast.Tuple, ast.List)):
        return None
    out = []
    for elt in expr.elts:
        if not (
            isinstance(elt, ast.Attribute)
            and isinstance(elt.value, ast.Name)
            and elt.value.id == enum_class
        ):
            return None
        key = py_enum_member_key(module, enum_class, elt.attr)
        if key is None:
            return None
        out.append(key)
    return out


def py_ifexp_key_map(module, class_name):
    method = py_class_method(module, class_name, "key")
    if method is None:
        return None
    last_return = py_last_return(method)
    if last_return is None or not isinstance(last_return.value, ast.IfExp):
        return None
    node = last_return.value
    if not isinstance(node.body, ast.Constant) or not isinstance(node.body.value, str):
        return None
    if not isinstance(node.orelse, ast.Constant) or not isinstance(node.orelse.value, str):
        return None
    test = node.test
    member = None
    if (
        isinstance(test, ast.Compare)
        and len(test.ops) == 1
        and isinstance(test.ops[0], ast.Eq)
    ):
        for side in [test.left] + list(test.comparators):
            if (
                isinstance(side, ast.Attribute)
                and isinstance(side.value, ast.Name)
                and side.value.id == class_name
            ):
                member = side.attr
    if member is None:
        return None
    return {member: node.body.value, "__else__": node.orelse.value}


def parse_python_shadow_spec(module, node):
    if not isinstance(node, ast.Call) or node.keywords:
        return None
    if not isinstance(node.func, ast.Name) or node.func.id != "ShadowSpec":
        return None
    if len(node.args) != 6:
        return None
    values = [py_value(arg, module) for arg in node.args]
    if any(value is MISSING for value in values):
        return None
    x, y, blur, spread, opacity, color = values
    for num in (x, y, blur, spread, opacity):
        if isinstance(num, bool) or not isinstance(num, (int, float)):
            return None
    if not isinstance(color, str):
        return None
    return (
        float(x),
        float(y),
        float(blur),
        float(spread),
        norm_hex(color),
        round(float(opacity), 6),
    )


def parse_python_shadow_list(module, const_name):
    expr = module["consts"].get(const_name)
    if expr is None:
        return None
    if isinstance(expr, ast.Call):
        spec = parse_python_shadow_spec(module, expr)
        return [spec] if spec is not None else None
    if isinstance(expr, (ast.Tuple, ast.List)):
        specs = []
        for elt in expr.elts:
            spec = parse_python_shadow_spec(module, elt)
            if spec is None:
                return None
            specs.append(spec)
        return specs
    return None


def check_python_tokens_py(platform, tokens, module, rel_path):
    def const(name):
        return py_const_value(module, name)

    def const_display(name):
        value = const(name)
        return None if value is MISSING else value

    def record_string(key, expected, name):
        add_string_check(platform, key, expected, const_display(name), rel_path)

    def record_number(key, expected, name):
        value = const(name)
        if value is MISSING or isinstance(value, bool) or not isinstance(value, (int, float)):
            raw = None if value is MISSING else repr(value)
            parsed = None
        else:
            raw = fmt_num(value)
            parsed = float(value)
        add_number_check(platform, key, expected, raw, parsed, rel_path)

    def record_number_value(key, expected, value):
        if isinstance(value, bool) or not isinstance(value, (int, float)):
            raw = None
            parsed = None
        else:
            raw = fmt_num(value)
            parsed = float(value)
        add_number_check(platform, key, expected, raw, parsed, rel_path)

    def record_color(key, expected_hex, name):
        value = const(name)
        add_color_check(
            platform, key, expected_hex, None if value is MISSING else value, rel_path
        )

    def record_sequence(key, expected, name, round_floats=False):
        value = const(name)
        actual = py_norm_sequence(value, round_floats)
        expected_norm = py_norm_sequence(expected, round_floats)
        add_value_check(
            platform,
            key,
            expected_norm,
            actual,
            "%s" % (expected_norm,),
            "%s" % (actual,) if actual is not None else "(缺失)",
            rel_path,
        )

    record_string("tokens/NAME", tokens["name"], "DESIGN_LANGUAGE_NAME")
    record_string("tokens/VERSION", tokens["version"], "DESIGN_LANGUAGE_VERSION")
    record_string("tokens/source", TOKENS_REL, "TOKENS_SOURCE")

    for key, func_name in (
        ("theme", "theme_mode_from_key"),
        ("palette", "palette_name_from_key"),
        ("density", "density_from_key"),
        ("surface", "surface_mode_from_key"),
        ("transparency", "transparency_level_from_key"),
        ("radius", "radius_mode_from_key"),
    ):
        actual = py_function_fallback_key(module, func_name)
        add_string_check(
            platform,
            "tokens/fallback.%s" % key,
            tokens["defaults"][key],
            actual,
            rel_path,
        )
    add_string_check(
        platform,
        "tokens/fallback.containerMode",
        "off",
        py_function_fallback_key(module, "container_mode_from_key"),
        rel_path,
    )

    for name, const_name in (
        ("sm", "RADIUS_SM"),
        ("md", "RADIUS_MD"),
        ("lg", "RADIUS_LG"),
        ("xl", "RADIUS_XL"),
    ):
        record_number("tokens/radius.%s" % name, tokens["radius"][name], const_name)
    subtle = tokens["radiusModes"]["subtle"]
    for name, const_name in (
        ("panel", "RADIUS_SUBTLE_PANEL"),
        ("control", "RADIUS_SUBTLE_CONTROL"),
        ("micro", "RADIUS_SUBTLE_MICRO"),
    ):
        record_number(
            "tokens/radiusModes.subtle.%s" % name, subtle[name], const_name
        )
    record_number(
        "tokens/radiusModes.none", tokens["radiusModes"]["none"], "RADIUS_NONE"
    )

    record_sequence("tokens/spacing", tokens["spacing"], "SPACING")

    for theme in ("light", "dark"):
        highlight = tokens["themes"][theme]["highlight"]
        suffix = theme.upper()
        record_color(
            "tokens/themes.%s.highlight.color" % theme,
            highlight["color"],
            "HIGHLIGHT_COLOR_%s" % suffix,
        )
        record_number(
            "tokens/themes.%s.highlight.opacity" % theme,
            highlight["opacity"],
            "HIGHLIGHT_OPACITY_%s" % suffix,
        )

    lighting = tokens["lighting"]
    record_number(
        "tokens/lighting.highlightEnd", lighting["highlightEnd"], "HIGHLIGHT_END"
    )
    record_string("tokens/lighting.source", lighting["source"], "LIGHTING_SOURCE")

    ambient = tokens["ambient"]
    record_number(
        "tokens/ambient.blurReference",
        ambient["blurReference"],
        "AMBIENT_BLUR_REFERENCE",
    )
    for key, const_name in (
        ("start", "AMBIENT_WASH_START"),
        ("middle", "AMBIENT_WASH_MIDDLE"),
        ("end", "AMBIENT_WASH_END"),
    ):
        record_number(
            "tokens/ambient.tintOpacity.%s" % key,
            ambient["tintOpacity"][key],
            const_name,
        )
    tint_pairs = py_enum_dict(module, "_TINT_PAIRS", "ColorRole")
    for key, expected in ambient["tintPairs"].items():
        actual = tint_pairs.get(key) if tint_pairs is not None else None
        add_string_check(
            platform,
            "tokens/ambient.tintPairs.%s" % key,
            expected,
            actual,
            rel_path,
        )

    control_glass = tokens["controlGlass"]
    record_number(
        "tokens/controlGlass.actionOpacity",
        control_glass["actionOpacity"],
        "CONTROL_GLASS_ACTION_OPACITY",
    )
    for theme in ("light", "dark"):
        record_number(
            "tokens/controlGlass.statusOpacity.%s" % theme,
            control_glass["statusOpacity"][theme],
            "CONTROL_GLASS_STATUS_OPACITY",
        )
        record_number(
            "tokens/controlGlass.trackOpacity.%s" % theme,
            control_glass["trackOpacity"][theme],
            "CONTROL_GLASS_TRACK_OPACITY",
        )
    for theme in ("light", "dark"):
        suffix = theme.upper()
        for field, const_suffix in (
            ("actionInk", "ACTION_INK"),
            ("dangerInk", "DANGER_INK"),
            ("trackInk", "TRACK_INK"),
        ):
            record_color(
                "tokens/controlGlass.%s.%s" % (theme, field),
                control_glass[theme][field],
                "CONTROL_GLASS_%s_%s" % (suffix, const_suffix),
            )

    reduced = tokens["reducedTransparency"]
    record_number(
        "tokens/reducedTransparency.blur", reduced["blur"], "REDUCED_BLUR"
    )
    record_number(
        "tokens/reducedTransparency.fillOpacity",
        reduced["fillOpacity"],
        "REDUCED_FILL_OPACITY",
    )

    palette_api = tokens["paletteApi"]
    palette_names = list(palette_api["values"])
    themes = list(palette_api["themes"])
    palette_keys_actual = py_norm_sequence(const("PALETTE_KEYS"))
    add_value_check(
        platform,
        "tokens/paletteApi.values",
        palette_names,
        palette_keys_actual,
        "%s" % (palette_names,),
        "%s" % (palette_keys_actual,) if palette_keys_actual is not None else "(缺失)",
        rel_path,
    )
    expected_labels = [
        tokens["palettes"].get(name, {}).get("label") for name in palette_names
    ]
    palette_labels_actual = py_norm_sequence(const("PALETTE_LABELS"))
    add_value_check(
        platform,
        "palettes/labels",
        expected_labels,
        palette_labels_actual,
        "%s" % (expected_labels,),
        "%s" % (palette_labels_actual,)
        if palette_labels_actual is not None
        else "(缺失)",
        rel_path,
    )
    add_string_check(
        platform,
        "tokens/paletteApi.default",
        palette_api["default"],
        py_function_fallback_key(module, "palette_name_from_key"),
        rel_path,
    )
    add_string_check(
        platform,
        "tokens/paletteApi.unknownValue",
        palette_api["unknownValue"],
        py_function_fallback_key(module, "palette_name_from_key"),
        rel_path,
    )

    palette_members = py_enum_members(module, "PaletteName")
    actual_palette_order = (
        [py_enum_member_key(module, "PaletteName", name) for name, _ in palette_members]
        if palette_members
        else None
    )
    add_value_check(
        platform,
        "tokens/paletteApi.order",
        palette_names,
        actual_palette_order,
        "%s" % (palette_names,),
        "%s" % (actual_palette_order,) if actual_palette_order is not None else "(缺失)",
        rel_path,
    )

    theme_members = py_enum_members(module, "ThemeMode")
    actual_themes = (
        [py_enum_member_key(module, "ThemeMode", name) for name, _ in theme_members]
        if theme_members
        else None
    )
    add_value_check(
        platform,
        "tokens/paletteApi.themes",
        themes,
        actual_themes,
        "%s" % (themes,),
        "%s" % (actual_themes,) if actual_themes is not None else "(缺失)",
        rel_path,
    )

    expected_roles = list(tokens["palettes"]["default"]["light"].keys())
    role_members = py_enum_members(module, "ColorRole")
    actual_role_order = (
        [py_enum_member_key(module, "ColorRole", name) for name, _ in role_members]
        if role_members
        else None
    )
    add_value_check(
        platform,
        "tokens/colorRoles.order",
        expected_roles,
        actual_role_order,
        "%s" % (expected_roles,),
        "%s" % (actual_role_order,) if actual_role_order is not None else "(缺失)",
        rel_path,
    )
    actual_role_keys = py_norm_sequence(const("COLOR_ROLE_KEYS"))
    add_value_check(
        platform,
        "tokens/colorRoles.keys",
        expected_roles,
        actual_role_keys,
        "%s" % (expected_roles,),
        "%s" % (actual_role_keys,) if actual_role_keys is not None else "(缺失)",
        rel_path,
    )
    record_number_value("tokens/colorRoles.count", len(expected_roles), const("COLOR_ROLE_COUNT"))

    palette_hex = const("PALETTE_HEX")
    def palette_shape(value):
        if not isinstance(value, (tuple, list)):
            return None
        dims = []
        node = value
        while isinstance(node, (tuple, list)):
            dims.append(len(node))
            node = node[0] if node else None
        return dims

    actual_shape = palette_shape(palette_hex)
    expected_shape = [len(palette_names), len(themes), len(expected_roles)]
    shape_ok = actual_shape == expected_shape
    add_check(
        platform,
        "palettes/shape",
        shape_ok,
        "%d×%d×%d" % tuple(expected_shape),
        "%d×%d×%d" % tuple(actual_shape) if actual_shape is not None else "(缺失)",
        rel_path,
    )
    if shape_ok:
        default_index = palette_names.index("default") if "default" in palette_names else 0
        for theme_index, theme in enumerate(themes):
            expected_color = tokens["themes"].get(theme, {}).get("color", {})
            for role_index, role in enumerate(expected_roles):
                expected_hex = expected_color.get(role)
                if expected_hex is None:
                    continue
                add_color_check(
                    platform,
                    "tokens/themes.%s.color.%s" % (theme, role),
                    expected_hex,
                    palette_hex[default_index][theme_index][role_index],
                    rel_path,
                )
        for palette_index, palette_name in enumerate(palette_names):
            if palette_name not in tokens["palettes"]:
                continue
            for theme_index, theme in enumerate(themes):
                if theme not in tokens["palettes"][palette_name]:
                    continue
                expected_palette = tokens["palettes"][palette_name][theme]
                for role_index, role in enumerate(expected_roles):
                    expected_hex = expected_palette.get(role)
                    if expected_hex is None:
                        continue
                    add_color_check(
                        platform,
                        "palettes/%s.%s.%s" % (palette_name, theme, role),
                        expected_hex,
                        palette_hex[palette_index][theme_index][role_index],
                        rel_path,
                    )

    surface_modes = tokens["surfaceModes"]
    expected_surface_values = list(surface_modes["values"])
    surface_members = py_enum_members(module, "SurfaceMode")
    actual_surface_order = (
        [py_enum_member_key(module, "SurfaceMode", name) for name, _ in surface_members]
        if surface_members
        else None
    )
    add_value_check(
        platform,
        "tokens/surfaceModes.values",
        expected_surface_values,
        actual_surface_order,
        "%s" % (expected_surface_values,),
        "%s" % (actual_surface_order,)
        if actual_surface_order is not None
        else "(缺失)",
        rel_path,
    )

    nested = surface_modes["nestedLayers"]
    record_number(
        "tokens/surfaceModes.nestedLayers.maxDepth",
        nested["maxDepth"],
        "NESTED_MAX_DEPTH",
    )
    expected_tints = [item["tint"] for item in nested["levels"]]
    actual_tints = py_enum_sequence(module, "NESTED_TINTS", "ColorRole")
    add_value_check(
        platform,
        "tokens/surfaceModes.nestedLayers.tints",
        expected_tints,
        actual_tints,
        "%s" % (expected_tints,),
        "%s" % (actual_tints,) if actual_tints is not None else "(缺失)",
        rel_path,
    )
    expected_mixes = [round(float(item["mix"]), 6) for item in nested["levels"]]
    actual_mixes = py_norm_sequence(const("NESTED_MIXES"), round_floats=True)
    add_value_check(
        platform,
        "tokens/surfaceModes.nestedLayers.mixes",
        expected_mixes,
        actual_mixes,
        "%s" % (expected_mixes,),
        "%s" % (actual_mixes,) if actual_mixes is not None else "(缺失)",
        rel_path,
    )

    surface_infos = parse_python_surface_infos(module)
    if surface_infos is None:
        add_check(
            platform,
            "surfaceModes/parse",
            False,
            "可解析 _SURFACE_MODE_INFOS",
            "缺失或解析失败",
            rel_path,
        )
    else:
        surface_map = {item["key"]: item for item in surface_infos}
        transparency_levels = tokens["transparencyLevels"]["levels"]
        default_hover_level = transparency_levels.get(
            tokens["transparencyLevels"]["default"], {}
        )
        for mode, mode_tokens in surface_modes["modes"].items():
            info = surface_map.get(mode)
            if info is None:
                add_check(
                    platform,
                    "tokens/surfaceModes.modes.%s.row" % mode,
                    False,
                    "存在 %s 行" % mode,
                    "缺失",
                    rel_path,
                )
                continue
            add_string_check(
                platform,
                "tokens/surfaceModes.modes.%s.label.zh" % mode,
                mode_tokens["label"]["zh"],
                info.get("label_zh"),
                rel_path,
            )
            add_string_check(
                platform,
                "tokens/surfaceModes.modes.%s.label.en" % mode,
                mode_tokens["label"]["en"],
                info.get("label_en"),
                rel_path,
            )
            record_number_value(
                "tokens/surfaceModes.modes.%s.blur" % mode,
                mode_tokens["blur"],
                info.get("blur"),
            )
            for theme, field in (("light", "light_opacity"), ("dark", "dark_opacity")):
                record_number_value(
                    "tokens/surfaceModes.modes.%s.opacity.%s" % (mode, theme),
                    mode_tokens["opacity"][theme],
                    info.get(field),
                )
            for action_key, field in (
                ("action", "action_opacity"),
                ("status", "status_opacity"),
            ):
                record_number_value(
                    "tokens/surfaceModes.modes.%s.controlOpacity.%s"
                    % (mode, action_key),
                    mode_tokens["controlOpacity"][action_key],
                    info.get(field),
                )
            record_number_value(
                "tokens/surfaceModes.nestedLayers.opacityStep.%s" % mode,
                nested["opacityStep"][mode],
                info.get("layer_opacity_step"),
            )
            hover_source = transparency_levels.get(mode, default_hover_level)
            for theme, field in (("light", "light_hover"), ("dark", "dark_hover")):
                expected_hover = hover_source.get("stateOpacity", {}).get(theme, {}).get(
                    "tableHover"
                )
                if expected_hover is not None:
                    record_number_value(
                        "tokens/surfaceModes.modes.%s.hover.%s" % (mode, theme),
                        expected_hover,
                        info.get(field),
                    )

    levels = tokens["transparencyLevels"]["levels"]
    transparency_members = py_enum_members(module, "TransparencyLevel")
    actual_level_keys = (
        [
            py_enum_member_key(module, "TransparencyLevel", name)
            for name, _ in transparency_members
        ]
        if transparency_members
        else None
    )
    expected_level_keys = list(levels.keys()) + [reduced["attributeValue"]]
    add_value_check(
        platform,
        "tokens/transparencyLevels.values",
        expected_level_keys,
        actual_level_keys,
        "%s" % (expected_level_keys,),
        "%s" % (actual_level_keys,) if actual_level_keys is not None else "(缺失)",
        rel_path,
    )
    add_string_check(
        platform,
        "tokens/transparencyLevels.default",
        tokens["transparencyLevels"]["default"],
        py_function_fallback_key(module, "transparency_level_from_key"),
        rel_path,
    )

    transparency_infos = parse_python_transparency_infos(module)
    if transparency_infos is None:
        add_check(
            platform,
            "transparencyLevels/parse",
            False,
            "可解析 _TRANSPARENCY_INFOS",
            "缺失或解析失败",
            rel_path,
        )
    else:
        transparency_map = {item["key"]: item for item in transparency_infos}
        pair_specs = (
            ("soft", "fillOpacity", "soft"),
            ("frosted", "fillOpacity", "frosted"),
            ("glass", "fillOpacity", "glass"),
            ("action", "stateOpacity", "action"),
            ("status", "stateOpacity", "status"),
            ("track", "stateOpacity", "track"),
            ("table_head", "stateOpacity", "tableHead"),
            ("table_row", "stateOpacity", "tableRow"),
            ("table_hover", "stateOpacity", "tableHover"),
        )
        for level_name, level in levels.items():
            info = transparency_map.get(level_name)
            if info is None:
                add_check(
                    platform,
                    "tokens/transparencyLevels.%s.row" % level_name,
                    False,
                    "存在 %s 行" % level_name,
                    "缺失",
                    rel_path,
                )
                continue
            add_string_check(
                platform,
                "tokens/transparencyLevels.%s.label.zh" % level_name,
                level["label"]["zh"],
                info.get("label_zh"),
                rel_path,
            )
            add_string_check(
                platform,
                "tokens/transparencyLevels.%s.label.en" % level_name,
                level["label"]["en"],
                info.get("label_en"),
                rel_path,
            )
            for info_field, group, json_key in pair_specs:
                pair = info.get(info_field)
                for theme_index, theme in enumerate(("light", "dark")):
                    expected = level[group][theme][json_key]
                    actual = (
                        pair[theme_index]
                        if isinstance(pair, (tuple, list)) and len(pair) == 2
                        else None
                    )
                    record_number_value(
                        "tokens/transparencyLevels.%s.%s.%s.%s"
                        % (level_name, group, theme, json_key),
                        expected,
                        actual,
                    )
            for wash_key, field in (
                ("start", "wash_start"),
                ("middle", "wash_middle"),
                ("end", "wash_end"),
            ):
                record_number_value(
                    "tokens/transparencyLevels.%s.washOpacity.%s"
                    % (level_name, wash_key),
                    level["washOpacity"][wash_key],
                    info.get(field),
                )
            record_number_value(
                "tokens/transparencyLevels.%s.dialogBackdropOpacity" % level_name,
                level["dialogBackdropOpacity"],
                info.get("dialog_backdrop"),
            )

        reduced_key = reduced["attributeValue"]
        reduced_info = transparency_map.get(reduced_key)
        if reduced_info is None:
            add_check(
                platform,
                "tokens/reducedTransparency.row",
                False,
                "存在 %s 行" % reduced_key,
                "缺失",
                rel_path,
            )
        else:
            fill_value = round(float(reduced["fillOpacity"]), 6)
            expected_pair = [fill_value, fill_value]
            for field, report in (
                ("soft", "soft"),
                ("frosted", "frosted"),
                ("glass", "glass"),
                ("action", "action"),
                ("status", "status"),
                ("track", "track"),
                ("table_head", "tableHead"),
                ("table_row", "tableRow"),
            ):
                actual_pair = py_norm_sequence(reduced_info.get(field), round_floats=True)
                add_value_check(
                    platform,
                    "tokens/reducedTransparency.%s" % report,
                    expected_pair,
                    actual_pair,
                    "%s" % (expected_pair,),
                    "%s" % (actual_pair,) if actual_pair is not None else "(缺失)",
                    rel_path,
                )
            default_level = levels.get(tokens["transparencyLevels"]["default"], {})
            default_state = default_level.get("stateOpacity", {})
            hover_light = default_state.get("light", {}).get("tableHover")
            hover_dark = default_state.get("dark", {}).get("tableHover")
            if hover_light is not None and hover_dark is not None:
                expected_hover_pair = [round(float(hover_light), 6), round(float(hover_dark), 6)]
                actual_hover_pair = py_norm_sequence(
                    reduced_info.get("table_hover"), round_floats=True
                )
                add_value_check(
                    platform,
                    "tokens/reducedTransparency.tableHover",
                    expected_hover_pair,
                    actual_hover_pair,
                    "%s" % (expected_hover_pair,),
                    "%s" % (actual_hover_pair,)
                    if actual_hover_pair is not None
                    else "(缺失)",
                    rel_path,
                )
            default_wash = default_level.get("washOpacity", {})
            for wash_key, field in (
                ("start", "wash_start"),
                ("middle", "wash_middle"),
                ("end", "wash_end"),
            ):
                if wash_key in default_wash:
                    record_number_value(
                        "tokens/reducedTransparency.washOpacity.%s" % wash_key,
                        default_wash[wash_key],
                        reduced_info.get(field),
                    )
            if "dialogBackdropOpacity" in default_level:
                record_number_value(
                    "tokens/reducedTransparency.dialogBackdropOpacity",
                    default_level["dialogBackdropOpacity"],
                    reduced_info.get("dialog_backdrop"),
                )

    density_infos = parse_python_density_infos(module)
    if density_infos is None:
        add_check(
            platform,
            "density/parse",
            False,
            "可解析 _DENSITY_INFOS",
            "缺失或解析失败",
            rel_path,
        )
    else:
        density_map = {item["key"]: item for item in density_infos}
        for mode, mode_tokens in tokens["density"].items():
            info = density_map.get(mode)
            if info is None:
                add_check(
                    platform,
                    "tokens/density.%s.row" % mode,
                    False,
                    "存在 %s 行" % mode,
                    "缺失",
                    rel_path,
                )
                continue
            record_number_value(
                "tokens/density.%s.controlHeight" % mode,
                mode_tokens["controlHeight"],
                info.get("control_height"),
            )
            record_number_value(
                "tokens/density.%s.cardPadding" % mode,
                mode_tokens["cardPadding"],
                info.get("card_padding"),
            )

    record_sequence("tokens/typography.font", tokens["typography"]["font"], "FONT_CANDIDATES")
    typography_members = py_enum_members(module, "TypographyRole")
    actual_typography_order = (
        [
            py_enum_member_key(module, "TypographyRole", name)
            for name, _ in typography_members
        ]
        if typography_members
        else None
    )
    expected_typography_order = list(tokens["typography"]["roles"].keys())
    add_value_check(
        platform,
        "tokens/typography.roles.order",
        expected_typography_order,
        actual_typography_order,
        "%s" % (expected_typography_order,),
        "%s" % (actual_typography_order,)
        if actual_typography_order is not None
        else "(缺失)",
        rel_path,
    )
    typography_infos = parse_python_typography_infos(module)
    if typography_infos is None:
        add_check(
            platform,
            "typography/parse",
            False,
            "可解析 _TYPOGRAPHY_INFOS",
            "缺失或解析失败",
            rel_path,
        )
    else:
        typography_map = {item["key"]: item for item in typography_infos}
        for role, metrics in tokens["typography"]["roles"].items():
            info = typography_map.get(role)
            if info is None:
                add_check(
                    platform,
                    "tokens/typography.roles.%s.row" % role,
                    False,
                    "存在 %s 行" % role,
                    "缺失",
                    rel_path,
                )
                continue
            record_number_value(
                "tokens/typography.roles.%s.size" % role,
                metrics["size"],
                info.get("size"),
            )
            record_number_value(
                "tokens/typography.roles.%s.lineHeight" % role,
                metrics["lineHeight"],
                info.get("line_height"),
            )
            record_number_value(
                "tokens/typography.roles.%s.weight" % role,
                metrics["weight"],
                info.get("weight"),
            )

    motion = tokens["motion"]
    press = motion["press"]
    record_number("tokens/motion.fast", motion["fast"], "MOTION_FAST_MS")
    record_number("tokens/motion.slow", motion["slow"], "MOTION_SLOW_MS")
    record_number("tokens/motion.reduced", motion["reduced"], "MOTION_REDUCED_MS")
    record_sequence(
        "tokens/motion.ease", list(motion["ease"]), "MOTION_EASE", round_floats=True
    )
    record_number(
        "tokens/motion.press.scale", press["scale"], "MOTION_PRESS_SCALE"
    )
    record_number(
        "tokens/motion.press.duration",
        press["duration"],
        "MOTION_PRESS_DURATION",
    )
    record_sequence(
        "tokens/motion.press.releaseEase",
        list(press["releaseEase"]),
        "MOTION_RELEASE_EASE",
        round_floats=True,
    )

    shadow_specs = (
        ("SHADOWS_LIGHT", "tokens/themes.light.shadow", expected_shadows(tokens["themes"]["light"]["shadow"])),
        ("SHADOWS_DARK", "tokens/themes.dark.shadow", expected_shadows(tokens["themes"]["dark"]["shadow"])),
        (
            "SHADOWS_FLOAT_LIGHT",
            "tokens/themes.light.shadowFloat",
            expected_shadows(tokens["themes"]["light"]["shadowFloat"]),
        ),
        (
            "SHADOWS_FLOAT_DARK",
            "tokens/themes.dark.shadowFloat",
            expected_shadows(tokens["themes"]["dark"]["shadowFloat"]),
        ),
        (
            "SHADOW_DIRECTIONAL_LIGHT",
            "tokens/shadowDirectional.light",
            [expected_shadow(tokens["shadowDirectional"]["light"])],
        ),
        (
            "SHADOW_DIRECTIONAL_DARK",
            "tokens/shadowDirectional.dark",
            [expected_shadow(tokens["shadowDirectional"]["dark"])],
        ),
    )
    for const_name, key, expected_list in shadow_specs:
        actual_list = parse_python_shadow_list(module, const_name)
        add_value_check(
            platform,
            key,
            expected_list,
            actual_list,
            format_shadow_list(expected_list),
            format_shadow_list(actual_list) if actual_list is not None else "(缺失)",
            rel_path,
        )

    container_members = py_enum_members(module, "ContainerMode")
    actual_container_values = (
        [name.lower() for name, _ in container_members] if container_members else None
    )
    add_value_check(
        platform,
        "tokens/containerMode.values",
        ["off", "on"],
        actual_container_values,
        "%s" % (["off", "on"],),
        "%s" % (actual_container_values,)
        if actual_container_values is not None
        else "(缺失)",
        rel_path,
    )
    container_key_map = py_ifexp_key_map(module, "ContainerMode")
    add_string_check(
        platform,
        "tokens/containerMode.ON.key",
        "on",
        container_key_map.get("ON") if container_key_map is not None else None,
        rel_path,
    )
    add_string_check(
        platform,
        "tokens/containerMode.OFF.key",
        "off",
        container_key_map.get("__else__") if container_key_map is not None else None,
        rel_path,
    )


def check_python_theme_py(platform, tokens, tokens_module, theme_module, rel_path):
    cls = theme_module["classes"].get("Theme")
    if cls is None:
        add_check(
            platform, "theme/Theme", False, "存在 Theme 配置类", "缺失", rel_path
        )
        return
    field_nodes = {}
    for stmt in cls.body:
        if (
            isinstance(stmt, ast.AnnAssign)
            and isinstance(stmt.target, ast.Name)
            and stmt.value is not None
        ):
            field_nodes[stmt.target.id] = stmt.value

    for key, field, enum_class in (
        ("theme", "theme_mode", "ThemeMode"),
        ("palette", "palette_name", "PaletteName"),
        ("density", "density", "Density"),
        ("surface", "surface_mode", "SurfaceMode"),
        ("transparency", "transparency_level", "TransparencyLevel"),
        ("radius", "radius_mode", "RadiusMode"),
    ):
        node = field_nodes.get(field)
        actual = None
        if (
            isinstance(node, ast.Attribute)
            and isinstance(node.value, ast.Name)
            and node.value.id == enum_class
        ):
            actual = py_enum_member_key(tokens_module, enum_class, node.attr)
        add_string_check(
            platform,
            "tokens/defaults.%s" % key,
            tokens["defaults"][key],
            actual,
            rel_path,
        )

    container_node = field_nodes.get("container_mode")
    container_actual = None
    if (
        isinstance(container_node, ast.Attribute)
        and isinstance(container_node.value, ast.Name)
        and container_node.value.id == "ContainerMode"
    ):
        container_actual = py_enum_member_key(
            tokens_module, "ContainerMode", container_node.attr
        )
    add_string_check(
        platform,
        "theme/defaults.containerMode",
        "off",
        container_actual,
        rel_path,
    )


def check_python(root, tokens, platform):
    platform["files"] = [PYTHON_TOKENS_REL, PYTHON_THEME_REL]

    tokens_py = root / PYTHON_TOKENS_REL
    tokens_module = None
    if not tokens_py.is_file():
        add_check(platform, "tokens/file", False, "存在", "缺失", PYTHON_TOKENS_REL)
    else:
        try:
            tokens_module = py_module_index(
                ast.parse(tokens_py.read_text(encoding="utf-8"))
            )
            check_python_tokens_py(platform, tokens, tokens_module, PYTHON_TOKENS_REL)
        except Exception as exc:  # noqa: BLE001
            add_check(
                platform,
                "tokens/parse",
                False,
                "可解析",
                "解析失败: %s" % exc,
                PYTHON_TOKENS_REL,
            )

    theme_py = root / PYTHON_THEME_REL
    if not theme_py.is_file():
        add_check(platform, "theme/file", False, "存在", "缺失", PYTHON_THEME_REL)
    elif tokens_module is None:
        add_check(
            platform,
            "theme/parse",
            False,
            "可解析",
            "tokens.py 无法解析",
            PYTHON_THEME_REL,
        )
    else:
        try:
            theme_module = py_module_index(
                ast.parse(theme_py.read_text(encoding="utf-8"))
            )
            check_python_theme_py(
                platform, tokens, tokens_module, theme_module, PYTHON_THEME_REL
            )
        except Exception as exc:  # noqa: BLE001
            add_check(
                platform,
                "theme/parse",
                False,
                "可解析",
                "解析失败: %s" % exc,
                PYTHON_THEME_REL,
            )


# ---------------------------------------------------------------------------
# 主流程与报告
# ---------------------------------------------------------------------------

# Only run the generator shipped alongside this tool, never code from --root.
_NATIVE = runpy.run_path(str(Path(__file__).with_name("native_tokens.py")))


def check_native(root, tokens, platform):
    name = platform["name"]
    rel_path = _NATIVE["FILES"][name]
    platform["files"] = [rel_path]
    try:
        expected = _NATIVE["render"](name, tokens)
        actual = (root / rel_path).read_text(encoding="utf-8")
    except (OSError, ValueError, TypeError, KeyError, IndexError, AttributeError) as exc:
        add_check(platform, "generated/tokens", False, "可生成且可读取", str(exc), rel_path)
        return
    if expected == actual:
        add_check(platform, "generated/tokens", True, "匹配", "匹配", rel_path)
        return
    line = next((i for i, (a, b) in enumerate(zip(expected.splitlines(True), actual.splitlines(True)), 1)
                 if a != b), min(len(expected.splitlines()), len(actual.splitlines())) + 1)
    add_check(platform, "generated/tokens", False, "与生成内容一致",
              "第 %d 行起不一致" % line, rel_path, "核对共享令牌后重新生成")


PLATFORM_HANDLERS = {
    **{name: check_native for name in _NATIVE["FILES"]},
    "web": check_web,
    "jvm": check_jvm,
    "go": check_go,
    "python": check_python,
}


def fatal_result(error):
    return {
        "tool": TOOL_NAME,
        "version": TOOL_VERSION,
        "ok": False,
        "error": error,
        "summary": {"checks": 0, "passed": 0, "failed": 0, "skippedPlatforms": 0},
        "platforms": [],
    }


def run(root):
    tokens_path = root / TOKENS_REL
    if not tokens_path.is_file():
        return fatal_result("未找到令牌源 %s" % TOKENS_REL)
    try:
        tokens = json.loads(tokens_path.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as exc:
        return fatal_result("无法解析 %s: %s" % (TOKENS_REL, exc))
    if not isinstance(tokens, dict):
        return fatal_result("%s 顶层必须是 JSON 对象" % TOKENS_REL)

    platforms_dir = root / "platforms"
    if not platforms_dir.is_dir():
        return fatal_result("未找到平台目录 platforms/")

    discovered = sorted(
        entry.name
        for entry in platforms_dir.iterdir()
        if entry.is_dir() and not entry.name.startswith(".")
    )
    names = sorted(set(discovered) | set(PLATFORM_HANDLERS))

    platform_results = []
    for name in names:
        if name not in discovered:
            platform_results.append(
                {
                    "name": name,
                    "status": "skipped",
                    "reason": "未发现平台目录 platforms/%s，跳过" % name,
                    "checks": [],
                }
            )
            continue
        handler = PLATFORM_HANDLERS.get(name)
        if handler is None:
            platform_results.append(
                {
                    "name": name,
                    "status": "skipped",
                    "reason": "平台目录存在，但尚未实现校验器，跳过",
                    "checks": [],
                }
            )
            continue
        platform = {"name": name, "status": "checked", "files": [], "checks": []}
        handler(root, tokens, platform)
        platform_results.append(platform)

    all_checks = [
        check
        for platform in platform_results
        if platform["status"] == "checked"
        for check in platform["checks"]
    ]
    passed = sum(1 for check in all_checks if check["ok"])
    failed = len(all_checks) - passed
    skipped = sum(1 for platform in platform_results if platform["status"] == "skipped")

    return {
        "tool": TOOL_NAME,
        "version": TOOL_VERSION,
        "tokensFile": TOKENS_REL,
        "tokensVersion": tokens.get("version"),
        "ok": failed == 0,
        "summary": {
            "checks": len(all_checks),
            "passed": passed,
            "failed": failed,
            "skippedPlatforms": skipped,
        },
        "platforms": platform_results,
    }


def render_text(result):
    lines = []
    if "error" in result:
        lines.append("Aether UI token-check 错误: %s" % result["error"])
        return "\n".join(lines)

    lines.append("Aether UI token-check (tools %s)" % result["version"])
    lines.append("令牌源: %s (version %s)" % (result["tokensFile"], result["tokensVersion"]))
    lines.append("")
    for platform in result["platforms"]:
        if platform["status"] == "skipped":
            lines.append("[平台 %s] 跳过: %s" % (platform["name"], platform["reason"]))
            lines.append("")
            continue
        files = ", ".join(platform.get("files", []))
        lines.append("[平台 %s] 已检查（%s）" % (platform["name"], files))
        platform_passed = 0
        platform_failed = 0
        for check in platform["checks"]:
            if check["ok"]:
                platform_passed += 1
                mark = "[通过]"
            else:
                platform_failed += 1
                mark = "[失败]"
            line = "  %s %s/%s" % (mark, platform["name"], check["key"])
            if check["ok"]:
                value = check.get("actual", check.get("expected"))
                if value is not None:
                    line += " = %s" % value
            else:
                if "expected" in check:
                    line += " 期望=%s" % check["expected"]
                if "actual" in check:
                    line += " 实际=%s" % check["actual"]
                if check.get("note"):
                    line += " 说明=%s" % check["note"]
            lines.append(line)
        lines.append("  小计: 通过 %d，失败 %d" % (platform_passed, platform_failed))
        lines.append("")

    summary = result["summary"]
    lines.append(
        "总计: 检查 %d 项，通过 %d，失败 %d；跳过平台 %d 个"
        % (
            summary["checks"],
            summary["passed"],
            summary["failed"],
            summary["skippedPlatforms"],
        )
    )
    lines.append("结果: %s" % ("通过" if result["ok"] else "不一致（失败）"))
    return "\n".join(lines)


def main(argv=None):
    parser = argparse.ArgumentParser(
        description="校验各平台实现文件与 foundations/tokens.json 的令牌对齐（只读检查）"
    )
    parser.add_argument("--json", action="store_true", help="以 JSON 输出完整报告")
    parser.add_argument(
        "--root",
        default=None,
        help="仓库根目录（默认按脚本位置自动定位到 tools/token-check 的上两级）",
    )
    args = parser.parse_args(argv)

    root = Path(args.root).resolve() if args.root else Path(__file__).resolve().parents[2]
    result = run(root)

    if args.json:
        print(json.dumps(result, ensure_ascii=False, indent=2))
    else:
        print(render_text(result))
    return 0 if result.get("ok") else 1


if __name__ == "__main__":
    sys.exit(main())
