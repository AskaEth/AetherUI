# Web 0.1.0 首版确认验证记录

> 历史记录：本页保留 Web v0.1.0 首版验证原貌。后续 0.1.1 发布见[Web 0.1.1 发布说明](release-web-v0.1.1.md)。

本页记录 Aether Web v0.1.0 对照[《仓库与交付架构》](architecture.md)中「Web 首版确认门槛」的逐项验证结果。设计语言版本为 `language/v0.1.0`，对应 Web 版本 `web/v0.1.0`。

## 日期与环境

- **验证日期**：2026-12-20
- **操作系统**：Linux
- **浏览器**：Chrome 158.0.8127.107，headless CDP，通过 `file://` 打开本地文件
- **视口**：1440×900、720×500（200% 缩放等效）、390×844（DPR 2）、320px
- **网络**：全程禁用网络，无网络请求
- **检查范围（清理后路径）**：根入口 [index.html](../index.html) → [showcase/index.html](../showcase/index.html)、[showcase/examples/](../showcase/examples/) 下各示例、[showcase/palettes/palettes.html](../showcase/palettes/palettes.html)、[quickstart.html](../showcase/quickstart.html) 与 [quickstart.en.html](../showcase/quickstart.en.html)

## 门槛逐项结论

### 1. 离线入口、导航、资源与独立接入

**结论：通过。**

- 根入口、展示中心、各独立示例（包括[音乐流媒体](../showcase/examples/music-streaming/index.html)）均可经 `file://` 直接进入，导航与资源全部有效；无报错、无缺失资源、无网络依赖。
- 将双文件复制到新目录运行 [README](../README.md) 示例：对话框可正常打开、关闭，焦点正确返回。
- 纯 CSS 与变量表、色卡独立可用；页面无横向溢出。

### 2. 公共组件与键盘、读屏

**结论：通过（63 项交互检查）。**

- 搜索筛选、`/` 与 `Ctrl+K` 快捷键正常。
- CodeCard 代码弹层与复制回退可用。
- Tabs 正反向切换与方向键导航正常。
- 下拉菜单、Dialog 遮罩四档与关闭后焦点返回正常。
- Toast 具备 `aria-live` 反馈。
- 主题、密度、四种表面、五套色卡、透明度、圆角与局部覆盖设置正常。
- 监控图表支持键盘查值与展开表。
- Flow 计时与设置正常。
- Music 播放、跳转、暂停、队列与歌词正常。
- 无障碍树核对：tab 选中态、dialog 名称、switch / slider / status 角色均可用。

### 3. 主题、密度、无障碍回退与响应式

**结论：通过。**

- 两套主题可用；密度控件高度为 compact 36 / comfortable 40 / spacious 44，卡片内距使用 16 / 24 / 32 变量。
- `prefers-reduced-transparency`、`prefers-contrast`、`prefers-reduced-motion`、`forced-colors` 下切换为实色、无模糊回退。
- 390px 与 720px 视口无横向溢出；320px 下长文案通过。
- 移动端 Dialog、Dropdown 与 Music 队列均保持在视口内。
- **注**：开关尺寸为 44×24px，满足 WCAG 2.5.8 AA 的 24px 最低目标尺寸，未达 AAA 44px。

### 4. Pure / Mist / Prism 场景与合成对比度

**结论：通过。**

- 场景档位截图检查：landing = Prism，dashboard = Mist，settings = Pure。
- 5 套色卡 × 2 主题 × 4 表面 = 40 组组合截图采样，实际合成对比度全部 ≥ 4.5:1。
- 最低值记录：primary 5.16、danger 6.22、success badge 6.21、warning badge 6.31、danger badge 6.32、alert success 6.14、alert warning 6.40、alert danger 6.32、bodyText 10.85、mutedText 8.54、input/select 9.27。

### 5. 版本、共享值、文档与首版确认

**结论：文档与共享值核对通过；首版明确用户确认待完成。**

- 版本对应：`language/v0.1.0` ↔ `web/v0.1.0`。
- [tokens.json](../foundations/tokens.json) 与 [aether.css](../platforms/web/dist/aether.css) / [aether-tokens.css](../platforms/web/dist/aether-tokens.css) 的默认蓝白粉配色及 `actionTint` 已核对对齐。
- [aether-palettes.css](../platforms/web/dist/aether-palettes.css) 五套色卡已核对。
- [组件文档](components.md) 与双语快速上手页（[中文](../showcase/quickstart.html)、[英文](../showcase/quickstart.en.html)）均已核对。
- 首版交付物与待定差异需交由用户并取得**首版明确确认**；本记录不代替用户签字。

## 关联文件

- [仓库与交付架构](architecture.md)
- [设计语言](design-language.md)
- [组件行为](components.md)
- [共享设计值](../foundations/tokens.json)
