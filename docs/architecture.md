# Aether 仓库与交付架构

**跨平台设计原则、共享语义契约与各端映射边界以[《Aether 跨平台设计基础》](cross-platform-design-foundation.md)为权威基线；**本页补充仓库目录、工程交付、版本和首版流程，不以 Web 的 CSS/DOM API 定义跨平台规范。

**首版对应关系：Aether 设计语言 v0.1.0 → Aether Web v0.1.0。** 一个仓库维护共享决策；各平台选择原生工具链、验证方式、版本号和发布时间。Web 是第一个可运行的参考实现。

## 文件与依赖方向

| 位置 | 负责什么 | 谁使用 |
| --- | --- | --- |
| [foundations/tokens.json](../foundations/tokens.json) | 可转换的语义设计值及语言版本 | 各平台适配者、设计评审 |
| [设计语言](design-language.md) / [组件行为](components.md) | 用量、组合、状态、可访问性和退化策略 | 设计与开发共同维护 |
| [platforms/web/dist/](../platforms/web/dist/) | 手写静态分发文件：`aether.css`、`aether.js`、`aether-tokens.css`、`aether-palettes.css` 与 `quickstart.html` / `quickstart.en.html` | Web 页面直接引用、发行包 |
| [showcase/index.html](../showcase/index.html) 和 [showcase/gallery/](../showcase/gallery/) | 离线展示、组件用法、基础对照 | 设计评审与接入者 |
| [showcase/palettes/](../showcase/palettes/) | 色卡、主题、透明度与圆角预览页 | 设计评审与接入者 |
| [showcase/examples/](../showcase/examples/)（包括 [music-streaming](../showcase/examples/music-streaming/index.html)） | 使用公共库的独立产品场景；所有 Web 页面继续共用 `platforms/web/dist/` | 组合验证与应用参考 |
| [根入口](../index.html) 和 [README](../README.md) | 跳转到展示中心、离线接入指南 | 首次使用者 |
| [Web 0.1.0 验证记录](verification-web-v0.1.0.md) | 记录 Web v0.1.0 首版门槛逐项验证的日期、环境、结论与待确认事项 | 评审、发布与接入者 |

## 源码仓库与发行包边界

源码仓库保留 `showcase/` 用于 GitHub Pages 展示、设计评审与组合验证：组件总览、色卡预览和产品示例都引用 `platforms/web/dist/` 的运行时文件，但不随发行包分发。发行包仅取 `platforms/web/dist/` 中的运行时文件（`aether.css`、`aether-tokens.css`、`aether-palettes.css`、`aether.js`）、快速上手页、[许可证](../LICENSE)与使用说明，不含示例或展示页。根目录 `index.html` 只作为展示入口跳转到 `showcase/index.html`。

仓库历史中的 `start.md` 初稿记录设计来源。现行规范以[柔彩磨砂设计语言](design-language.md)为准，首版采用浏览器原生 HTML、CSS、JavaScript 与本地资源。展示和示例依赖 `platforms/web/dist/`，组件库独立于页面；布局、搜索、主题按钮和业务状态归页面。`file://` 下使用相对路径与经典脚本 `defer`，无需 CDN、`fetch`、模块加载、框架、服务器、Node.js 或任何构建步骤。

## 设计值如何转换

`tokens.json` 采用项目自己的 JSON 结构，字段名和语义是跨端契约。首版人工同步至 Web；页面只加载静态分发文件。后续转换器按下列步骤工作：

1. **选模式**。读取 `version` 与 `defaults`。按 `themes.light` 或 `themes.dark` 取完整角色表，`density` 独立决定控件高度与卡片内边距。应用显式主题优先，缺省使用浅色与舒适密度。减少动效和透明度取用户与系统中限制更强的一方。
2. **解析值**。颜色是 sRGB `#RRGGBB`，不透明度为 0–1。长度为逻辑单位，时间为毫秒，`ease` 为三次贝塞尔曲线两控制点的四个坐标。`typography.font` 为有序字体候选，原生端取当地系统界面字体；`roles` 为字号、行高和字重。`spacing` 是推荐间距刻度。
3. **组合材质**。`defaults.material` 为 `frosted`。例如暗色磨砂：`materials.frosted.colorRole` 指向 `themes.dark.color.surface`，填充不透明度取 `themes.dark.fillOpacity.frosted`，模糊半径参考 `materials.frosted.blur`。按 `ambient.tintPairs` 和 `ambient.tintOpacity` 叠加轻柔渐变，默认以雾蓝和浅粉为主。用 `lighting` 指定的左上柔光提亮表面，阴影只向外投射；`ambient.blurReference` 仅供远景色块参考。阴影数组从近到远，每层给出水平和垂直偏移、模糊、扩散、颜色与不透明度；单层实现保留普通与浮层的相对高差。无背景采样能力或降低透明时按 `reducedTransparency` 覆盖为不透明、模糊 0，保留面内染色和状态反馈；强制颜色使用系统角色。
4. **映射并检查**。Web 颜色角色由驼峰转短横线并加 `--ae-`，例如 `onPrimary` → `--ae-on-primary`。`radius.md` → `--ae-radius-md: 12px`，`radius.xl` → `--ae-radius-xl: 24px`，`shadow` → `--ae-shadow`，`typography.font` → `--ae-font`，`motion.fast/slow` → `--ae-fast/slow`（140 / 220 ms），减少动效取 0。`controlGlass` 定义着色控件的底色和填充比例；降低透明度时统一回到不透明语义色。`defaults.radius` 为页面初始档位；每个控件按显式等级、页面等级的顺序选择 `radiusModes`，同一控件的装饰同步。场景排版与间距刻度供页面选用。核对独立变量表与组件 CSS 内置变量一致。

例如浅色模式用 `text` 配 `surface` 约 16.0:1，`onPrimary` 配 `primary` 约 7.6:1。保留 `border` 作为低对比轨道底色，`line` 用于开关底色等强提示；常规层级用渐变柔光和漫射阴影区分。渐变、高光、遮罩和玻璃会改变最终颜色，组件层按[实际背景验收](components.md)。

## 平台实施与测试

未来新增平台时按需创建 `platforms/<平台>/`，在其中管理源码、映射、原生示例、测试及包描述。各端从同一版规范实现，不跨目录导入另一端运行时。下表除 Web 外均是选型示例，具体平台和顺序待确认。

| 平台 / 语言 | 原生映射与交付示例 | 平台专项验证 |
| --- | --- | --- |
| Web / HTML、CSS、JS | CSS px 与可缩放字号、原生 `button` / `dialog` / `details`，分发静态文件 | Chrome 断网双击、键盘与读屏、缩放、强制颜色、无背景模糊 |
| Apple / Swift | SwiftUI `Color`、点、动态字体、`Button` / `Toggle` / `sheet`，Swift Package | VoiceOver、动态字体、减少透明度、键盘焦点、安全区 |
| Android / Kotlin | Compose 颜色、dp / sp、`Switch` / `AlertDialog`，AAR | TalkBack、系统返回、48 dp 触控热区、系统字号、低性能设备实色回退 |
| 桌面 / C# | WinUI 主题资源、有效像素、`Button` / `ContentDialog`，NuGet 包 | 键盘导航、讲述人、DPI 变化、系统高对比与透明效果开关 |
| 跨端客户端 / Dart | Flutter `ThemeExtension`、逻辑像素、`Semantics`、`showDialog`，Dart 包 | 平台文本缩放、语义树、路由返回、不同像素密度的视觉快照 |

每端都应验证三类等价性：**值**（两主题键集合、材质引用、单位与默认值）、**行为**（触发、状态、关闭、焦点返回或平台等效行为）、**结果**（可读性、操作目标、语义与性能）。设备安全区、系统字号、触控和辅助功能优先，差异记录到该平台发行说明。例如改一个开关时，对照测试同一操作前后的名称、开关值、即时反馈和读屏结果，形状与手势允许服从本地惯例。

## 独立版本与发布

- 共享语言与各平台分别使用 `主.次.修订` 版本号。建议标签 `language/v0.1.0`、`web/v0.1.0`；标签按交付单元区分。每次平台发布明确记录平台版本、对应设计语言版本、变更、支持环境、已知差异与迁移步骤。
- 语义不变的修复升修订号；新增兼容角色或组件升次版本。删除、重命名、改变含义或默认行为需给出旧新对照与迁移期，稳定版升主版本；在 `0.x` 阶段至少升次版本并标明破坏性变更。
- 共享变更先审查规范和 token，再列出受影响平台，各端按自己的计划采纳。未升级的平台继续声明原有语言版本。比如只修复 Web 菜单定位可发布 `web/v0.1.1`，仍对应 `language/v0.1.0`，其他端无需跟发。
- 发包前从对应版本检查独立接入、回归结果与[许可证](../LICENSE)。Web 发行包仅原样交付 `platforms/web/dist/` 运行时文件、快速上手页、许可与版本说明，不包含 `showcase/` 展示与示例；若另行分发完整源码仓库预览，则保留展示和示例的目录关系。回退时整套恢复上一已验证版本，避免混用不同版本的 CSS 与脚本。

## Web 首版确认门槛

下列清单用于评审。逐项记录环境、结论和待修问题，修正后复查。

- [x] 断网从根入口、展示中心和各独立示例（包括音乐流媒体）分别进入，资源与导航有效，无网络依赖或脚本报错。将双文件复制到新目录运行 README 示例，单独检查纯 CSS 和变量表。
- [x] 逐个试用公共组件、搜索、复制或手工取码、主题和示例任务；键盘完成标签切换、对话框进入与返回、下拉选择，读屏获得值与反馈。
- [x] 展示中心对照两主题、三档密度、降低透明度、减少动效、高对比及无模糊回退。各示例检查明暗主题、桌面与手机组合、200% 缩放、长文案、滚动和边缘浮层；音乐示例另查播放、队列和歌词。
- [x] 对照 Pure / Mist / Prism 场景确认品牌构图、主色、高光、材质边界、留白、字级与状态反馈，复测实际合成色对比度。
- [ ] 核对语言版本、Web 版本、共享值、组件文档和双语接入示例；把实物与待定差异交给用户，**取得首版明确确认**。文档与共享值核对通过；首版明确用户确认待完成。

验证环境与逐项结论见[Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)。

## Aether Studio · 仅规划

以首版确认作为启动条件。先确定需要编辑的角色与预览范围，再规划只读的主题/材质/组件对照；随后允许在副本上编辑、查看差异和对比度、导出新版本 JSON；最后按已实现平台引入转换预览与快照回归。变更通过规范评审后进入共享层，各端仍走各自发布流程。Studio 与 Web 静态运行时保持独立。
