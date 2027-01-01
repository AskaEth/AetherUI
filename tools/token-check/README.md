# Aether UI token-check

跨平台令牌对齐校验工具：读取 `foundations/tokens.json`，检查 `platforms/` 下各平台实现文件中的关键令牌、角色色值与共享令牌一致。仅使用 Python 3 标准库，零第三方依赖，无需网络，只读校验，不会修改任何被检查文件，也不在仓库内生成临时文件。

## 用法

在仓库根目录运行：

```sh
python3 tools/token-check/check.py
```

常用参数：

- `--json`：输出完整 JSON 报告，便于接入脚本或 CI。
- `--root PATH`：指定仓库根目录；默认根据脚本位置自动定位到 `tools/token-check` 的上两级目录。

退出码：

- `0`：所有已检查项一致（被跳过的平台不影响退出码）。
- `1`：发现不一致、目标文件缺失，或 `foundations/tokens.json` 无法解析。

## 平台发现与跳过规则

脚本会动态发现 `platforms/` 下的所有子目录：

- 已有校验器实现的平台（当前为 `web`、`jvm`、`go`、`python`）会执行逐项校验。`apple`、`android`、`windows`、`flutter`、`rust` 各有一项整文件校验。
- 目录存在但尚未实现校验器的平台（当前为 `qt` 和 `unity`）会在报告中输出“平台目录存在，但尚未实现校验器，跳过”。
- 已知平台目录缺失时，会输出“未发现平台目录 platforms/<name>，跳过”。

因此后续新增平台时无需修改调用方式；实现对应校验器后加入 `PLATFORM_HANDLERS` 即可接入。

## 检查范围

### Web

- `platforms/web/dist/aether-tokens.css`
  - 明暗主题的基础色角色与 `themes.{light,dark}.color` 对齐，`--ae-scheme` 与主题一致。
  - 圆角（`radius`、`radiusModes.subtle`、`radiusModes.none`）。
  - 空间参数（`spatial.perspective`、姿态旋转、深度、呼吸动效）。
  - 动效（`motion.fast/slow/ease`、按压缩放、时长与释放曲线）。
  - 密度（`comfortable`、`compact`、`spacious` 控件高度与卡片内边距）。
  - 高光颜色/透明度、光照渐变终点与光源、环境染色透明度。
  - 控件玻璃动作着色/轨道墨水以及动作/危险墨水的变量映射。
  - 减少透明度回退模糊值与材质模糊值。
  - 透明度档位 `mica` / `frosted` / `ultra` 的明暗填充与状态透明度，以及浅色洗色与弹层背景透明度。
  - 表面模式 `solid` / `mica` / `frosted` / `ultra` 的透明度、模糊、控件透明度、默认模式引用，以及嵌套层染色/混合/步进透明度。
- `platforms/web/dist/aether-palettes.css`
  - 五套色卡（`default`、`ice`、`blush`、`twilight`、`midnight`）在明暗主题下的全部 26 个角色色值，按 CSS 级联回退逐项比较。
  - 非默认色卡的 light/dark 选择器存在性。
  - 明暗定向阴影 `shadowDirectional`。

### JVM

- `platforms/jvm/src/main/java/aether/ui/token/Tokens.java`
  - `NAME`、`VERSION`、默认选项常量、圆角、间距数组、高光、光照、环境染色、控件玻璃、减少透明度、嵌套层参数。
  - 明暗阴影、浮动阴影与定向阴影的位移/模糊/扩散/颜色/透明度。
- `platforms/jvm/src/main/java/aether/ui/token/PaletteValues.java`
  - `ROLES` 顺序与 `tokens.json` 色卡字段一致。
  - `RAW` 色值块覆盖 `paletteApi.values × paletteApi.themes`，无缺失、多余或重复。
  - 每个色卡/主题块的键顺序与 26 个角色色值逐项对齐。

JVM 校验以当前仓库基线文件为准，仅读取上述两个文件，不依赖其他并发任务新增文件。

### Go

- `platforms/go/tokens.go`
  - `DesignLanguageName`、`DesignLanguageVersion`（及 `TokensSource`）与 `tokens.json` 对齐。
  - 默认选项通过 `ThemeModeFromKey`、`PaletteNameFromKey`、`DensityFromKey`、`SurfaceModeFromKey`、`TransparencyLevelFromKey`、`RadiusModeFromKey` 的回退返回值校验；`paletteApi.default` / `unknownValue` 复用色卡回退值。
  - `ThemeMode` 顺序、`paletteKeys`、`paletteLabels`、`ColorRole` 枚举顺序与 `colorRoleKeys` 均与 `tokens.json` 对齐。
  - 圆角（`radius`、`radiusModes.subtle`、`radiusModes.none`）、间距、高光颜色/透明度、光照、环境染色常量与 `TintPair` 映射、控件玻璃不透明度与墨水色、减少透明度、嵌套层深度/染色/混合。
  - 表面模式 `solid` / `mica` / `frosted` / `ultra` 的标签、模糊、明暗填充透明度、动作/状态控件透明度与嵌套步进；密度三档的控件高度与卡片内边距。
  - 排版字体栈与六种角色字号/行高/字重；动效时长、缓动曲线、按压参数。
  - 明暗阴影、浮动阴影与定向阴影的位移/模糊/扩散/透明度/颜色。
  - 透明度档位 `mica` / `frosted` / `ultra` 的标签、明暗填充与动作/状态/轨道/表格（`tableHead` / `tableRow` / `tableHover`）透明度、洗色与弹层背景透明度；`reduced` 行的实色回退、`mica` 悬停透明度与洗色参数。
- `platforms/go/palette_data.go`
  - `paletteValues` 声明维度为 `[5][2][26]` 且实际结构为 5 色卡 × 2 主题 × 26 角色 × 4 通道。
  - 五套色卡（`default`、`ice`、`blush`、`twilight`、`midnight`）在明暗主题下的全部 260 个角色色值逐项对齐，并校验 alpha 为不透明 `0xff`。

Go 校验仅读取上述两个文件，零第三方依赖、只读、无网络。

### Python

- `platforms/python/aether_ui/tokens.py`
  - 基于 Python 标准库 `ast` 静态解析常量、枚举、数据类实例与字面量，不导入或执行被校验代码。
  - `DESIGN_LANGUAGE_NAME`、`DESIGN_LANGUAGE_VERSION`（及 `TOKENS_SOURCE`）与 `tokens.json` 对齐。
  - `ThemeMode`、`PaletteName`、`ColorRole`、`SurfaceMode`、`TransparencyLevel`、`Density`、`TypographyRole` 的枚举顺序/键名与 `tokens.json` 对齐；`PALETTE_KEYS`、`PALETTE_LABELS`、`COLOR_ROLE_KEYS`、`COLOR_ROLE_COUNT` 与色卡 API 对齐。
  - 各 `*_from_key` 回退值与主题默认值对齐（`paletteApi.default` / `unknownValue` 复用色卡回退值）。
  - 圆角（`radius`、`radiusModes.subtle`、`radiusModes.none`）、间距、明暗高光颜色/透明度、光照终点与光源、环境染色透明度与 `_TINT_PAIRS` 映射。
  - 控件玻璃动作/状态/轨道不透明度与明暗墨水色、减少透明度模糊与填充不透明度。
  - 表面模式 `solid` / `mica` / `frosted` / `ultra` 的标签、模糊、明暗填充、控件透明度、嵌套步进、悬停透明度与嵌套层深度/染色/混合。
  - 透明度档位 `mica` / `frosted` / `ultra` 的标签、明暗填充与动作/状态/轨道/表格（`tableHead` / `tableRow` / `tableHover`）透明度、洗色与弹层背景透明度；`reduced` 行的实色回退、默认档位悬停/洗色/弹层参数。
  - 密度三档的控件高度与卡片内边距；排版字体栈与六种角色字号/行高/字重；动效时长、缓动曲线、按压参数。
  - 明暗阴影、浮动阴影与定向阴影的位移/模糊/扩散/颜色/透明度。
  - `ContainerMode` 枚举值（`off` / `on`）、`key` 映射与默认回退。
- `platforms/python/aether_ui/theme.py`
  - `Theme` 数据类默认字段与 `tokens.defaults`（主题、色卡、密度、表面、透明度、圆角）对齐，容器模式默认 `off`。
- 五套色卡（`default`、`ice`、`blush`、`twilight`、`midnight`）在明暗主题下的全部 260 个角色色值（`PALETTE_HEX`，结构 5×2×26）以及默认色卡对应的双主题 26 色角色逐项对齐。

Python 校验仅读取上述两个文件，零第三方依赖、只读、无网络。

### SwiftUI、Compose、WinUI、Flutter 和 Rust / Iced

[生成器](native_tokens.py) 将源令牌中的五套色卡、明暗颜色、圆角、密度、表面透明度和动效时长写成各端的常量。`check.py` 只在内存中重建预期内容，每个平台比对一个文件，首次不一致时给出行号。`--root` 只提供输入文件。运行时无需 Python。

在仓库根目录运行 `python3 tools/token-check/native_tokens.py` 可以单独检查这五个文件。需要同步已评审的令牌变更时，添加 `--write` 显式重新生成，可用 `--platform rust` 限定只生成 `platforms/rust/src/tokens.rs`。生成后检查差异并运行各端测试。

## 报告

默认输出中文逐项报告，每项一行：`[通过]` 或 `[失败]`（失败项同时给出期望值与实际值），并在每个平台后输出小计、末尾输出总计与最终结果。

以下节选 `--json` 输出。`summary` 是完整统计，`platforms` 只列出 JVM 的一项检查和两个跳过的平台。

```json
{
  "tool": "aether-ui-token-check",
  "version": "0.1.0",
  "tokensFile": "foundations/tokens.json",
  "tokensVersion": "0.1.0",
  "ok": true,
  "summary": {"checks": 1819, "passed": 1819, "failed": 0, "skippedPlatforms": 2},
  "platforms": [
    {
      "name": "jvm",
      "status": "checked",
      "files": [
        "platforms/jvm/src/main/java/aether/ui/token/Tokens.java",
        "platforms/jvm/src/main/java/aether/ui/token/PaletteValues.java"
      ],
      "checks": [
        {"key": "tokens/NAME", "ok": true, "expected": "Aether Mist", "actual": "Aether Mist", "file": "platforms/jvm/src/main/java/aether/ui/token/Tokens.java"}
      ]
    },
    {"name": "qt", "status": "skipped", "reason": "平台目录存在，但尚未实现校验器，跳过", "checks": []},
    {"name": "unity", "status": "skipped", "reason": "平台目录存在，但尚未实现校验器，跳过", "checks": []}
  ]
}
```

## 验证

在仓库根运行 `python3 tools/token-check/check.py` 应返回退出码 `0`（当前为 Web 474 项、JVM 323 项、Go 471 项、Python 546 项、五个开发预览各 1 项，共 1819 项全部通过，跳过 `qt` 和 `unity` 两个平台）。可将仓库复制到独立的临时目录并修改某个色值、CSS 变量、Go 常量/色卡色值或 Python 常量/`PALETTE_HEX` 色值，使用 `--root` 指向临时副本验证返回退出码 `1` 且报告定位到具体项。
