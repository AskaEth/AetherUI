不要从现成的 Glassmorphism 组件库直接起步，而是建立一套自己的 **Hybrid Soft Translucent Geometry Design System**。

技术上采用成熟组件作为底座，自己定义材质、色彩、几何背景、空间层级和动效规范。

这样既不会重复造 Button、Dialog、Dropdown 这些基础组件，也不会被某个现成组件库的视觉风格限制。

我建议把目标定为：

# **Soft Translucent Geometry**

### A calm, spatial and translucent interface system.

[Abstract UI kit template with three transparent glass panels and floating purple bubbles](https://images.openai.com/static-rsc-4/J1Hecn5ByRq1rzuatoe-QWXBl-2PdYQB6D7XcjtiIJVyHvtFuUjRjSLLqZGPY5c_qjGPKF91boxLjuGIuMtO8a-ED614job7PFtcps9YcmTmk170LobUDSimLKmGkUPz32G-4_DiRlFiGAzetZ_vsaUkXct9rKHxSpXEo-KNLlU2-YO70vcWV42b7U5aLjne?purpose=inline)

**设计原则**

- Geometry provides structure.
- Ambient color provides atmosphere.
- Transparency provides depth.
- Blur provides softness.
- Typography provides clarity.

目标：既能构建严谨的 SaaS 产品，也能构建具有独特美感的品牌型 Web 应用。

## **一、最终技术选型**

推荐架构

| 层级              | 选型              | 定位      |
| --------------- | --------------- | ------- |
| Framework       | Next.js         | 应用框架    |
| Language        | TypeScript      | 类型系统    |
| Styling         | Tailwind CSS v4 | 样式基础    |
| Base Components | shadcn/ui       | 基础组件    |
| Primitives      | Base UI         | 无障碍交互原语 |
| Glass Material  | 自定义 CSS + SVG   | 透明与模糊   |
| Animation       | Motion          | 交互与空间动效 |
| Icons           | Lucide          | 图标系统    |
| Design Tokens   | CSS Variables   | 视觉规范    |
| Documentation   | Storybook       | 组件文档    |
| Visual Testing  | Playwright      | 视觉回归测试  |

这里有一个关键选择：

**我更倾向于 shadcn/ui + Base UI，而不是直接采用一套完整的 Glass UI 库。**

原因是你需要的是长期可维护的设计系统。玻璃材质和几何语言应该由你自己控制，而不是依赖某个第三方组件的实现。

## **二、核心参考项目：建议重点研究这五个**

我把它们分成「设计规范」「组件实现」「视觉探索」三种用途。

[Material - Fluent 2 Design System](https://images.openai.com/static-rsc-4/TH0cPzq1mVTJTZIrvvoSgJSZFMlpqPE0uRpc1MpOLW8jnw0W7LQ_AvNs7-re_YS_gsfITpAn3DQWCnpgH4z0nUWIBDW27v_nRRkUc5KW9q7ByBbuSxP6j2eRXWWIsqE6V8Mx-WpjtvK632ja8R_C-NXg47WCUoa0_BVv7v48gD0?purpose=inline)

**01 · Microsoft Fluent 2**

设计规范首选

研究材质体系、层级、色彩、边框、间距和深浅色模式。

官方资料：[Material](https://fluent2.microsoft.design/material?utm_source=chatgpt.com)

它将 Acrylic、Mica、Smoke、Solid 定义为不同的语义材质，而不是随意叠加透明效果。

[image](https://www.google.com/s2/favicons?domain=https://fluent2.microsoft.design\&sz=32)

Fluent 2 Design System



[Card | Components | AI design inspiration](https://images.openai.com/static-rsc-4/YQe5hVudZZVOflcdtCkqUugOM_JeAKetAgviH4evZVt69Iut8ne73FXOhv3z6TqahF0fAQv37EpdDllEEePZUFpJuKd0wVVMI4xhZSlqC2IOZJY1KN09iodRe3Rj2TGiJ66F08FxtEP1idxzewytK7bGxHViSlnzkPma0SA7yC0?purpose=inline)

**02 · Liqui Design**

材质实现首选

研究折射、玻璃边缘、透明表面和组件组合。

官方资料：[Documentation](https://liqui.design/docs?utm_source=chatgpt.com)

它基于 Base UI，组件通过 shadcn CLI 安装，提供可编辑的项目源码。当前文档列出了 37 个组件。

[image](https://www.google.com/s2/favicons?domain=https://liqui.design\&sz=32)

Liqui Design+1



[React Templates - Next.js](https://images.openai.com/static-rsc-4/sKrFk53RiIRfrlJZM0xm1mPeKD1dObatKtoIapL6Q1Q-h_3KucTmIagzFsx8Sn8iCD_jWSylCzKUDsxCLs74cC4USyPN5i79fw-QJn9chBQZOv_3SB5T58zlBr2tWUQJzld22fJlag1GmJ1F28KseA7xzf3vg4evn04bJSFRIaQ?purpose=inline)

**03 · shadcn/ui**

基础组件首选

研究组件架构、变体、组合方式和 Design Tokens。

官方资料：[Documentation](https://ui.shadcn.com/?utm_source=chatgpt.com)

它交付的是你自己的组件源码，而不只是一个黑盒 npm 组件库，非常适合长期建设独立设计系统。

[image](https://www.google.com/s2/favicons?domain=https://github.com\&sz=32)

GitHub



[MacBook Air 13‑inch and MacBook Air 15‑inch - Apple (MY)](https://images.openai.com/static-rsc-4/6akHpow8IqoLC5-qqzzQ6w0DAxE1haAWm3r0Wa9Uc8p11qoobK4LfXdoUCeM-6ic-aiJYvQnrUcQaWa5EjsI_o5SWgkVvlemF999dE1_dQP8I0WNychI1qI_B-wqF2N5i4WEqdKiT6isiWbmCz4OcDFcSNrjW46kX42U1YRPnbM?purpose=inline)

**04 · Apple Human Interface Guidelines**

视觉层级参考

研究透明层与内容层的边界，以及透明材质的使用限制。

官方资料：[Materials](https://developer.apple.com/design/human-interface-guidelines/materials?utm_source=chatgpt.com)

尤其值得借鉴的是：玻璃更适合承担导航和控制层，而不是让所有内容卡片都变成玻璃。

[image](https://www.google.com/s2/favicons?domain=https://developer.apple.com\&sz=32)

Apple Developer Documentation



[Design Systems Gallery & Library | 88 Real-World Examples | DesignSystems.one](https://images.openai.com/static-rsc-4/QI3IaYV6Ly6ZIxZOaPh5_yWAvqfrWPAB46bRjErtkew92K0zNxAFYDtOiDJz1ShpDnMjAiGTJgb4lhfGD4tyJAvpkuG-rEF3whLdKG5HonT_VZb-qCMkhYDpnnmE6kSlZBtmnJEnueNuNDezN6eHSWGqFrwfFaHWv3SYZXJ0cgQ?purpose=inline)

**05 · Fluent 2 Figma UI Kit**

设计稿参考

研究组件布局、网格、间距、图层和设计交付。

官方资料：[Fluent 2 Design Kits](https://fluent2.microsoft.design/get-started/design?utm_source=chatgpt.com)

其中的 Web UI Kit 很适合用来研究从设计规范到组件实现的对应关系。

[image](https://www.google.com/s2/favicons?domain=https://fluent2.microsoft.design\&sz=32)

Fluent 2 Design System



### **一个重要的技术更新**

截至 2026 年 12 月，shadcn/ui 的新项目已经默认采用 Base UI，Radix 仍然受支持。因此，我建议新项目直接选 Base UI，不必再额外混搭 Radix。

[image](https://www.google.com/s2/favicons?domain=https://github.com\&sz=32)

GitHub



## **三、自己的设计系统应该如何分层？**

我建议把系统分成五个层次。

## **Soft Translucent Geometry Architecture**

### **05 · Product Experience**

Dashboard / Landing Page / Settings / Data Views

### **04 · Components**

Glass Card / Floating Nav / Soft Button / Modal / Input

### **03 · Materials**

Glass / Frosted / Ambient / Solid / Floating

### **02 · Visual Foundations**

Geometry / Gradients / Blur / Shadow / Motion

### **01 · Design Tokens**

Color / Opacity / Radius / Spacing / Elevation / Typography

这个架构的好处是：未来如果你想把玻璃效果从 30% 调整为 15%，不需要修改每个组件，只需要修改材质 Token。

## **四、设计规范：我建议这样定义**

### **1. Color System**

不要单纯采用一组粉蓝紫渐变，而是建立中性色和环境色两套体系。

**Neutral Foundation**

\#FFFFFF

\#F7F8FC

\#ECEEF4

\#D9DDE7

\#252A36

**Ambient Color Palette**

\#DCEBFA

\#E5E0F8

\#F4DFEA

\#F8E7DB

\#DCEDE5

**Glass Surfaces**

Soft

Frosted

Floating

推荐初始比例：

- Neutral：70%
- Ambient Colors：20%
- Strong Accent：10%

这只是视觉构成的起始建议，不是强制颜色使用比例。

### **2. Material System**

这是整套设计系统最重要的部分。

| Material | 建议 Blur | 使用场景    |
| -------- | ------- | ------- |
| Solid    | 0px     | 主内容、表单  |
| Soft     | 8px     | 柔和背景卡片  |
| Frosted  | 20px    | 弹出面板    |
| Glass    | 28px    | 导航、悬浮控件 |
| Ambient  | 48px    | 背景色块    |

建议将背景装饰和交互材质分开：

- Ambient 只负责营造空间氛围。
- Frosted 负责内容和背景的分离。
- Glass 负责突出功能性浮层。
- Solid 负责保证内容可读性。

Apple 与 Fluent 的官方材质指南都值得用来验证这些使用边界。

[image](https://www.google.com/s2/favicons?domain=https://developer.apple.com\&sz=32)

Apple Developer Documentation+1



### **3. Geometry System**

我会限制几何元素的种类，避免视觉语言失控。

**Circle**

背景光斑、装饰元素

**Ellipse**

柔和渐变、空间延伸

**Rounded Rectangle**

组件、面板、容器

**Modular Blocks**

网格、分区、信息结构

不要随意添加大量不同的形状。几何语言的辨识度来自有限元素的重复和组合。

## **五、项目目录结构**

建议直接按照 Design System 的方式组织代码，而不是把样式散落在各个页面里。

```
src/
├── app/
│   ├── layout.tsx
│   ├── page.tsx
│   └── globals.css
│
├── components/
│   ├── ui/                 # 基础组件
│   │   ├── button.tsx
│   │   ├── input.tsx
│   │   ├── dialog.tsx
│   │   └── dropdown.tsx
│   │
│   ├── materials/          # 材质组件
│   │   ├── glass-panel.tsx
│   │   ├── frosted-panel.tsx
│   │   ├── ambient-surface.tsx
│   │   └── floating-surface.tsx
│   │
│   ├── geometry/           # 几何装饰
│   │   ├── ambient-orb.tsx
│   │   ├── gradient-field.tsx
│   │   └── geometric-scene.tsx
│   │
│   └── patterns/           # 复合界面
│       ├── glass-navbar.tsx
│       ├── dashboard-card.tsx
│       └── floating-toolbar.tsx
│
├── styles/
│   ├── tokens.css
│   ├── materials.css
│   ├── geometry.css
│   ├── motion.css
│   └── themes.css
│
└── lib/
    ├── utils.ts
    └── theme.ts

.storybook/
```

特别建议把 `materials`、`geometry` 和 `patterns` 独立出来。

这三个目录实际上就是你的设计语言最有辨识度的部分。

## **六、实际实施方案**

我建议分成四个阶段。

1. **Phase 1 — Foundation**

   优先实施

   建立基础技术架构和 Token 系统。

   - Next.js + TypeScript
   - Tailwind CSS v4
   - shadcn/ui + Base UI
   - Color / Radius / Spacing / Opacity
   - Light / Dark Theme

   交付物：基础设计规范和可运行项目。

2. **Phase 2 — Material Engine**

   建立材质引擎。

   - Solid Surface
   - Soft Surface
   - Frosted Glass
   - Translucent Glass
   - Ambient Background
   - SVG Refraction（可选）

   交付物：统一的材质组件和 CSS Tokens。

   Liqui Design 可以作为折射材质的实验参考，但不要让整个系统都依赖真实折射。它的文档说明，Chromium 支持直接折射，Safari 和 Firefox 则需要 `LiquiBackdrop`，其他场景回退为磨砂效果。

   [image](https://www.google.com/s2/favicons?domain=https://liqui.design\&sz=32)

   Liqui Design

3. **Phase 3 — Component Library**

   建立完整组件体系。

   - Buttons / Inputs
   - Cards / Panels
   - Dialogs / Popovers
   - Navigation / Sidebar
   - Tabs / Menus
   - Data Display

   每个组件至少提供 Solid、Soft、Glass 三种适用变体，而不是每个组件都强制使用玻璃。

4. **Phase 4 — Design Documentation**

   使用 Storybook 建立组件文档。

   - 每个组件的视觉展示。
   - 不同材质的对比。
   - Light / Dark 模式。
   - Hover / Focus / Active 状态。
   - 响应式行为。
   - 可访问性和降级方案。

   交付物：可供开发团队和未来项目复用的设计系统。

### **推荐文档工具**

- [Storybook](https://storybook.js.org/?utm_source=chatgpt.com)：组件文档和交互展示。
- [Playwright](https://playwright.dev/?utm_source=chatgpt.com)：组件和页面测试。
- [Tailwind CSS](https://tailwindcss.com/docs?utm_source=chatgpt.com)：样式实现。
- [Motion](https://motion.dev/docs?utm_source=chatgpt.com)：动画规范。

## **七、一个可以直接启动的项目配置**

新项目建议使用：

```
npx create-next-app@latest soft-geometry-ui

cd soft-geometry-ui

npx shadcn@latest init

# 添加动画
npm install motion

# 安装图标
npm install lucide-react

# 按需引入玻璃组件
npx shadcn@latest add https://liqui.design/r/button.json
```

注意：Liqui Design 的组件本身采用 Base UI 和 Tailwind CSS v4，因此先按照它的要求初始化 shadcn 项目，再引入对应组件。

[image](https://www.google.com/s2/favicons?domain=https://liqui.design\&sz=32)

Liqui Design+1



## **八、必须考虑的三个工程问题**

这类设计最容易出现的问题不是视觉，而是性能和可读性。

**1. 不要滥用 backdrop-filter**

模糊面积越大、层级越多，渲染成本越高。

建议：

- 背景色块使用静态渐变。
- 大面积背景模糊尽量减少。
- 仅在必要的交互层使用 backdrop-filter。
- 移动设备提供轻量降级。

**2. 透明度不能代替可读性**

必须测试：

- 文字在不同背景下的对比度。
- 玻璃表面与底层内容的区分。
- 键盘 Focus 状态。
- 深色模式。
- `prefers-reduced-transparency` 和 `prefers-reduced-motion` 等用户偏好。

**3. 不要让整个页面都漂浮**

推荐的层级关系是：

- Background：环境色块。
- Content：清晰、稳定的实色内容。
- Surface：柔和透明卡片。
- Floating：少量玻璃导航与弹出层。

## **九、我的最终推荐**

如果由我来负责这套设计系统，我会这样确定技术和设计来源：

## **最终技术栈与参考体系**

**Design Foundation**

Fluent 2

学习材质、色彩、空间和组件规范。

**Component Foundation**

shadcn/ui + Base UI

负责组件架构、可访问性和代码可维护性。

**Material Reference**

Liqui Design

学习玻璃、折射和透明材质的实现。

**Visual Hierarchy**

Apple HIG

学习透明层与内容层的分离。

**Documentation**

Storybook

将最终设计规范固化为可交付的组件文档。

**我最想强调的一点：不要把它做成 Glassmorphism Design System。**

应该把玻璃视为一种材质，把柔和色块视为一种环境，把几何视为一种构图规则。

这三者统一后，才真正形成你要的 Hybrid Soft Translucent Geometry。

## **下一步：建议先制作一个完整的视觉原型**

在正式开发整个组件库之前，我建议先制作一套 Design System Playground，作为视觉标准。

它应该包含：

1. **Visual Foundations**：色彩、模糊、透明度、圆角、阴影。
2. **Material Gallery**：Solid、Soft、Frosted、Glass、Ambient。
3. **Geometry Gallery**：圆形、椭圆、柔和渐变、几何构图。
4. **Component Gallery**：Button、Card、Input、Dialog、Navigation。
5. **Real UI Examples**：一个完整 Dashboard 和一个 Landing Page。
6. **Theme Editor**：可以实时调整 Blur、Opacity、Tint、Radius 和 Shadow。

这样后续开发的所有页面，都能以这个 Playground 作为统一的视觉基准。