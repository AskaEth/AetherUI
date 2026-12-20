#!/usr/bin/env python3
# Aether UI · tools 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0
"""校验各平台实现文件与 foundations/tokens.json 的令牌对齐。

仅使用 Python 3 标准库，零第三方依赖，不修改任何被校验文件。
"""

import argparse
import json
import re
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
# 主流程与报告
# ---------------------------------------------------------------------------

PLATFORM_HANDLERS = {
    "web": check_web,
    "jvm": check_jvm,
    "go": check_go,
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
