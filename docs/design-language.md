# Aether 设计语言 · v0.1.0

**柔彩磨砂玻璃（Frosted Glass）是 Aether 的底层设计理念，也是多数组件的默认表面。** 几何组织信息，雾蓝与浅粉从环境透入玻璃。一束来自左上的柔光照亮所有组件，以柔和的外投影拉开前后距离。所有组件和装饰层在各状态下都保持平整，禁用内阴影。先看懂内容，再感到空间。

用一张专注记录卡，从四个角度检查画面：

- **空间与氛围**：浅色以大面积近白画布留出安静的中心，左右各用一处宽柔的雾蓝、浅粉光晕。深色以近黑画布承接低亮度的蓝粉光。仅在局部错开同一组斜置方形，保留透过卡片仍可感知的轮廓。
- **光线与透明**：左上受光，越靠近中心高光越淡。默认表面 `frosted` 的浅色 / 暗色材质填充不透明度为 40% / 52%，模糊 20；`solid`、`mica`、`ultra` 分别为纯色、云母与高透玻璃。表面染色从 12% 过渡到中心的 5%，再升至 14%，让环境决定主要色彩；主操作与状态色保持自己的语义染色与不透明文字。
- **几何与秩序**：让时间、标题与操作对齐。放大字号、调整圆角或切换到平面视图后，仍能区分今天和本周。
- **朦胧与层次**：同一色块在卡片外轮廓明确，在里面边缘晕开。仅模糊背后的景物，保持数字和控件清晰；关闭透明度时靠染色和外部柔影区分远近。

[设计值](../foundations/tokens.json) · [组件行为](components.md) · [平台架构](architecture.md) · [Web 实物](../showcase/index.html#foundations)

## 品牌与构图

Aether 是设计语言；Aether UI 是各端组件的共同品牌。品牌标记取折叠的「A」，保留折面之间的负空间，旁边用清晰的 Aether UI 字标。小尺寸优先辨认轮廓；与周围文字至少留出标记宽度的 1/4。中文界面用简短、平静的动宾短语，例如「开始专注」「保存偏好」。出错时先写清对象和修复动作，例如「专注时长需在 5 到 90 分钟之间」，把提醒留在相关控件旁。

各平台按 **设计值 → 视觉规则 → 材质 → 组件 → 场景** 组合。比如 `primary` 与 `onPrimary` 决定主操作的底色与字色，左上柔光确定受光面，磨砂密度控制背景透入量，按钮补上按压与聚焦状态，仪表盘再选择哪一个动作最突出。原生端可以用系统材质、渐变和阴影近似同一效果，按设备验证可读性和性能。

### 表现强度：Pure / Mist / Prism

这是同一套语言在不同任务中的用量。**Web 首版基准是 Aether Mist**。三档是构图建议，和明暗主题、控件密度相互独立。可在同一页面分区应用，首版由页面选材质和构图。

| 档位 | 适用场景 | 用法与停止条件 |
| --- | --- | --- |
| Pure · 清晰 | 长时阅读、设置表单、数据表 | 让一整组内容共用高遮盖的磨砂面，减弱环境染色，以留白和字重分区。滚动区不逐行采样。 |
| Mist · 薄雾 | 常用工作区、仪表盘、组件展示 | 以雾蓝和浅粉衬托近乎无色的薄磨砂面。保留清晰底色和呼吸空间；若整屏发白，先收小高光、减少叠层。 |
| Prism · 棱光 | 品牌首屏、欢迎场景 | 扩大柔彩光场，集中照亮一个主视觉。文案与控件仍放在稳定的磨砂面上；窄屏裁剪装饰，进入任务区收回到 Mist 或 Pure。 |

例如同一个 Aether Flow 产品，落地页在首屏吸引注意，仪表盘把注意力交给今日记录，设置页把注意力交给选项。换档时主按钮的语义、焦点顺序和错误提示都应一致。

## 几何、光照与层级

- **模块与折面**：用网格组织分区，方形旋转后仍复用原模块。以透光的玻璃台阶为参照：方砖和薄板沿同一组轴线错落，层与层之间留出空隙，透过上层仍能辨认下一级的轮廓。局部斜切光带留在受光折面，外部柔影表达悬浮高度。保留清晰的前景轮廓，交叠区域透出下层颜色。
- **圆与椭圆**：圆用作点光或轨迹节点，椭圆延伸空间方向。主形可出血，边缘避开正文、输入框和焦点高光。装饰不响应指针、不进入读屏顺序。
- **圆角矩形与模块网格**：卡片和控件共用对齐轴。常规控件圆角 12，主容器 24；同心嵌套时内半径参考外半径减内缩，再就近取尺度值。徽标用紧凑圆角矩形，开关和滑块复用柔角短板。斜切光面提示按钮朝向，选中标签复用短光带与强调字重。图标用统一视框、圆端线条和光学居中，装饰图标与文字之间留 8。
- **一束左上漫射光**：高光从左上向右下渐隐，边缘宽而柔和，阴影向右下散开；深色降低高光强度，略提亮前景。避免实线边框、等宽亮边和零模糊投影模拟的细描边。
- **从后到前**：环境背景 → 磨砂分组 → 控件 → 短时浮层 → 模态遮罩与对话框。分组借留白和染色区分，输入区以独立染色和外部柔光标明范围，聚焦或报错时仍保持内部平整。浮层加大阴影半径与距离，避免在每一层重复大范围投影。
- **交互与状态**：悬停增强局部色晕，按下时控件轻压至 98%，松开后自然回弹；键盘焦点使用左下角 L 形半边长高光（左边缘下半 50% + 底边缘左半 50%，向中点渐隐），不绘制虚线、整圈焦点环或四边阴影：非填充控件保持 primary 主色高光（非法输入改用 danger），填充 primary/danger 的主色按钮与选中/开启的开关、复选框、单选等填充控件按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光（约 55%）；范围滑块（含 Transport 进度与音量滑块）的键盘焦点同样落在拇指左下角的 L 形高光（拇指为 primary 填充，按填充明暗自适应），鼠标点击聚焦不显示。选中配合勾选、位置或字重变化，错误用危险色和文字说明；非法输入焦点高光改用 danger，非交互容器不绘制焦点框；系统高对比与强制颜色改用清晰系统实线轮廓。Web / JVM / Go / Python / Unity 五端一致。
- **滚动条**：滚动槽透明，thumb 为半透明柔色胶囊，以当前主题与色卡的 `primary` 低透明度混合，深色主题降低对比；无可见边框、无内阴影。默认隐藏，滚动时 0.3s 渐显，停止 1s 后 0.3s 渐隐；悬停与激活时颜色加深并略微加宽，使用全局圆角档位时可切换为微圆角或直角。大圆角容器内轨道两端按圆角档位安全内缩，避免 thumb 在顶部/底部被容器圆角裁切。降低透明度时提高 thumb 不透明度，高对比与强制颜色改用系统色清晰滚动条，减少动效时取消过渡（即时显隐）；Web 端 WebKit/Chromium 使用滚动条伪元素与注册变量过渡，Firefox 使用标准 `scrollbar-width` / `scrollbar-color` 回退（显隐即时切换、无渐隐动画）。

### 材质适用矩阵

模糊半径按职责选择：Solid 0、Soft 8、Frosted 20、Glass 28、Ambient 48（逻辑单位）。前四档用于信息面，Ambient 仅供远景色块参考，可用静态渐变近似。浮起描述层级，独立于材质选择。

| 材质 | 视觉作用 | 推荐对象 | 避免 | 降低透明时 |
| --- | --- | --- | --- | --- |
| **Frosted 磨砂 · 默认** | 滤去背景细节，保留柔彩与明暗 | 卡片、按钮、表单、表格、标签栏、菜单、对话框与轻提示 | 逐行重复模糊、多重叠加 | 不透明底保留柔彩和层级 |
| Soft 柔面 | 更浅的模糊与稳定的分组色 | 短摘要、辅助说明、次级容器 | 代替状态色 | 不透明染色底 |
| Glass 透光玻璃 | 透入更多背景色，拉开远近 | 背景可控的悬浮工具条、小型展示 | 复杂图像上的文字、多层互叠 | 不透明底加浮层阴影 |
| Solid 实色 | 隔绝干扰，保障辨识 | 复杂底图上的长文、需精确辨色的内容、对比不足的关键状态 | 整页默认铺设 | 保持实色 |
| Ambient 环境 | 塑造远景光场 | 画布边缘的静态渐变、光斑 | 承载文本、状态或命中区 | 收淡或移除 |

### 四档表面模式与嵌套层次

组件表面可在四档之间切换；Web 根级写作 `<html data-ae-surface="solid|mica|frosted|ultra">`，省略时默认 `frosted`，单个组件可用同名属性覆盖。

| 表面模式 | 材质特征 | Web 填充不透明度（浅 / 深） | 背景模糊 |
| --- | --- | --- | --- |
| `solid` 纯色 | 不透明、无模糊，隔绝复杂背景 | 100% / 100% | 无 |
| `mica` 云母 | 较实的柔和表面，仍保留轻微透光 | 84% / 88% | 10 |
| `frosted` 磨砂玻璃 · 默认 | 柔化背景细节，保留色彩与层次 | 40% / 52% | 20 |
| `ultra` 高透玻璃 | 最大透光与背景模糊，强调空灵感 | 18% / 30% | 28 |

- 嵌套表面最多自动区分 3 层：子表面相对父表面分别混入 12% / 18% / 22% 的 Mist、Iris、Peach 邻近色，并逐层提高背景不透明度，封顶 100%。局部显式表面/材质设置优先；文字、图标和控件本身保持不透明。
- 四档材质控制面填充与背景模糊，**不改变业务语义色**：主按钮以当前色卡的 `primary` 作彩色玻璃底，危险按钮保留 `danger`，成功/警告/危险提示保留各自状态底色与文字。Web 为保持可读性给语义控件设置最低填充比例：纯色 100%、云母 92%、磨砂 86%、高透 82%；即使在高透档，按钮文字仍须满足实际合成对比度。
- 另设 `<html data-ae-transparency="mica|frosted|ultra">` 全局透明度档，与表面模式叠加；默认 `mica`。局部组件可单独覆盖，`reduced`、系统减少透明度、高对比与强制颜色优先回退为实色。操作色和状态色在透明度变化中保持语义色，只调整玻璃填充强度；在实际背景上检查标记与相邻表面的对比度，至少达到 3:1。
- **容器表面开关**是与表面、透明度、圆角、色卡并列的独立轴，各端共享同一语义：默认关闭；全局设置可被单组件局部覆盖，局部覆盖优先；开关只作用于命中容器型组件自身的元素，不向普通子元素继承；控件（按钮、输入、选择、开关、滑块、徽标、提示条等）与浮层（菜单、对话框、Toast）保持自身表面，不受该开关影响；关闭只移除容器外壳的背景、渐变、背景模糊与阴影，不改变表面模式、透明度、圆角、色卡或内部状态与布局。Qt 的 `AetherTheme.containers` 默认为 `false`，可用 `AetherCard.container` 覆盖单个卡片。其余五端映射为 Web `data-ae-container="on|off"`（默认 `off`）、JVM `ContainerMode.ON / OFF`（默认 `OFF`，主题级 `withContainerMode` 与组件级 `setContainerModeOverride`）、Go `ContainerOn / ContainerOff`（默认 `ContainerOff`，`Theme.WithContainerMode` 与组件级 `SetContainerModeOverride`）、Python `ContainerMode.ON / OFF`（默认 `OFF`，主题级 `Theme.with_container_mode` 与组件级 `set_container_mode_override`，传 `None` 恢复跟随）、Unity `AetherContainerMode.Off / On`（默认 `Off`，`AetherTheme.WithContainerMode` 与 `AetherElement.SetContainerModeOverride`，传 `null` 恢复跟随，不向普通子元素继承）；语义仅映射到对应平台的原生枚举或属性名，规则与降级一致。各端已实现的容器范围：Web 见下条；JVM 为 `GlassCard`、`AetherTabs` 标签栏、顶栏/底栏/侧栏布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherPathListEditor`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel` 与 `AetherDrawer`（`AetherMenu` 浮层保持自身表面，`AetherSkeleton` / `AetherSpinner` 不读取容器轴）；Go 为 `GlassCard`、`AetherTabs` 标签栏、顶栏/底栏/侧栏布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`（抽屉，容器表面组件）与 `AetherPathListEditor`（`AetherMenu` 与 `AetherSelect` 下拉保持自身表面，`AetherSkeleton` / `AetherSpinner` 不绘制容器外壳）；Python 为 `GlassCard`、`AetherTabs` 标签栏、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherDrawer`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherPathListEditor`、`AetherTable`、`AetherCodeCard` 与 `AetherChart`（`AetherSkeleton` / `AetherSpinner` 为平面加载元素，不绘制容器外壳；`AetherMenu`、`AetherSelect` 下拉、`AetherDialog` 与 `AetherToast` 浮层及按钮、输入、文本域、开关、标签、复选框、单选、滑块、进度条与提示条等控件保持自身表面；`AetherTabs` 不内嵌内容面板，`AetherDetailHeader` 封面始终绘制、不受根容器开关影响）。JVM 0.1.0 当前 headless 验证 2361 项，覆盖菜单、数据表、代码卡片、图表、路径列表编辑器、内容表面组件（空状态/统计卡/摘要/详情页头）与内容面板/抽屉/加载骨架/加载指示器，内容表面组件与内容面板为 Java2D 自绘文本与装饰（未实现 Web 的 SVG 占位与 `letter-spacing`/`clamp()` 视口缩放，详情头封面图由宿主提供 `BufferedImage`，摘要条目单行省略，状态/趋势胶囊固定 12px 字号，内容面板 `Align` 无过渡动画），抽屉为内联 Swing 面板而非原生 `JDialog`（不接管窗口层级/焦点陷阱，默认完整 PANEL 圆角），加载骨架/加载指示器为 Java2D 近似（减少动效需宿主设置 `withReducedMotion(true)`）；Go 0.1.0 覆盖顶栏/底栏/侧栏布局外壳、菜单、数据表、代码卡片、图表、内容组件（含详情页头）、内容面板、抽屉面板、加载骨架/加载指示器与路径列表编辑器，经 `go vet` / `go test` 验证，内容组件为静态即时绘制（内置几何图标/封面几何占位、不内嵌子控件，描述按 `\n` 换行不自动折词），详情头/内容面板为即时绘制（封面由宿主提供 `image.Image`、`CoverProgress` 与 `ContentAlign` 由宿主控制），抽屉面板为即时绘制容器表面组件（不启动计时器/动画循环，`OpenProgress` 由宿主推进，`Body` 为折行文本而非子组件树，关闭与页脚仅形状与可访问辅助、不含点击/焦点陷阱/键盘分发，内部滚动与子控件由宿主在 `BodyBounds()` 内承担），加载骨架/加载指示器为静态即时绘制（`ShimmerProgress` / `Angle` / `Progress` 由宿主写入，`ReducedMotion` 回退静态轮廓，2D 栅格近似 Web CSS 效果），路径列表编辑器为即时绘制状态机（不含原生输入/滚动/键盘事件，过渡进度由宿主推进，默认 ASCII 文案）；Python 0.1.0（`platforms/python/aether_ui`，Python 3 标准库零第三方依赖，对应 `language/v0.1.0`）提供 token/色卡/主题、`resolve_surface` 表面解析、`ContainerMode`、纯标准库 RGBA Canvas 绘制核心与内置 5×7 位图字体、基础组件（`GlassCard`、`AetherButton`、`AetherBadge`、`AetherSwitch`、`AetherLabel`）、交互控件（`AetherCheckbox`、`AetherRadio` / `AetherRadioGroup`、`AetherSlider`、`AetherProgress`、`AetherAlert`、`AetherTabs`）、高级输入与浮层（`AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherDialog`、`AetherToast`）、内容与路径（`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`（含 `ContentAlign`）、`AetherPathListEditor`）、数据展示（`AetherMenu`、`AetherTable`、`AetherCodeCard`、`AetherChart`）与布局/加载（`AetherTopbar`、`AetherBottombar`、`AetherSidebar`、`AetherDrawer`、`AetherSkeleton`、`AetherSpinner`），`unittest` 验证 140 项（tokens.json 对齐、渲染像素、各组件状态与局部覆盖、`ContainerMode` 与浮层表面、排列方向/竖向 Tabs/分组、零第三方依赖检查），`showcase` 导出展示 PNG（含内容、数据展示、布局、抽屉与加载卡片）；已知限制为无事件循环与动画计时器、交互状态与过渡/定时进度由宿主驱动、位图字体仅 ASCII、无真实背景模糊与背景采样、`AetherContentPanel` 为即时绘制（不内嵌子组件树或点击事件，宿主通过 `action_bounds(index)` 命中操作按钮）、布局外壳与抽屉为轻量即时绘制、骨架与加载指示器为静态即时绘制、`Canvas` 不提供撤销/图层/文本选择/滚动/命中测试。Unity 0.1.1 在 Unity Editor 6000.7.1f1 上通过 11 个套件共 9869 项检查，覆盖排列方向、页面/视图切换编排与 keep-alive。Web、JVM、Go、Python 与 Unity 均已实现排列方向（含 `AetherTabs`、`AetherRadioGroup` 与字段分组 `AetherFieldGroup`）；Web 与 Unity 已提供页面/路由切换编排与 keep-alive，Qt 的 `AetherView` 切换页面时释放旧页，跨页状态由宿主保存。JVM / Go / Python 暂无编排原语。组件覆盖与已知限制见各平台 README。
- Web 容器表面由 `data-ae-container` 开关控制，默认 `off`：`.ae-card`、`.ae-content-panel`、`.ae-topbar`、`.ae-bottombar`、`.ae-sidebar`、`.ae-stat`、`.ae-list`、`.ae-path-editor`、`.ae-empty-state`、`.ae-detail-header`、`.ae-summary`、`.ae-table` 与 `.ae-tabs [role="tablist"]` 默认不绘制背景、渐变、模糊与阴影（表格表头与行填充、空间版 `.ae-spatial-panel.ae-card` 的背景伪元素同步透明）。在 `<html>` 上设置 `data-ae-container="on"` 全局启用；单元素的 `on` / `off` 局部覆盖，且只作用于该元素自身、不向普通子元素继承。按钮、输入、选择、开关、滑块、徽标、提示条与菜单、对话框、Toast 浮层保持表面。开启后 `.ae-card` 默认磨砂，例如专注面板用 `.ae-card.ae-tint-mist`、目标摘要用 `.ae-card.ae-tint-peach`，内部 `.ae-input` 和 `.ae-btn` 各有独立染色；主按钮、危险按钮、开关、复选框、单选框、滑块和进度条用着色玻璃；导航中的 `.ae-tabs` 让整条标签栏共用一层磨砂，选中项另加色差与字重。容器开关只决定是否绘制外壳，不改变 `data-ae-surface`、`data-ae-transparency`、`data-ae-radius` 与色卡规则。
- 标记示例：`<article class="ae-card" data-ae-container="on">…</article>` 局部开启可见卡片；`<html data-ae-container="on">` 全局启用，`<section class="ae-card" data-ae-container="off">…</section>` 在全局开启时局部关闭；由脚本生成的图表、代码卡片与媒体卡片按根级开关决定。

透明度作用于**面填充与状态面**，文字、图标和几何轮廓保持独立。组件的局部 `data-ae-transparency` 覆盖根级视觉档位；根级 `data-ae-transparency="reduced"`、系统 `prefers-reduced-transparency: reduce`、高对比与强制颜色优先使用实色安全回退，局部视觉档位不能覆盖这些回退。浏览器不支持背景模糊或颜色混合时也使用实色；强制颜色模式尊重系统配色与原生控件。大面积雾感用静态渐变，避免逐帧改模糊半径或对整页做实时采样。

## 色彩

以约 **70% 安静中性色、20% 蓝粉环境色、10% 强调色** 开始构图。这个起点可按任务调整，面积比例与填充透明度独立。主环境只用雾蓝和浅粉，暗色降低光晕亮度。鸢尾紫和薄荷可作单个组件的替代染色；避免让多种色相同时主导画面。两套取值见 [tokens](../foundations/tokens.json)。

| 语义 | 浅色基准 | 约束 |
| --- | --- | --- |
| `bg` / `surface` | `#f9fbfd` / `#ffffff` | 画布与阅读面 |
| `text` / `muted` | `#1c2037` / `#303550` | 正文与次要信息；次要文字也需达标 |
| `primary` / `onPrimary` | `#5042b4` / `#ffffff` | 成对使用，主题切换时同时替换 |
| `mist` / `iris` | `#c4e1fb` / `#d8cef9` | 雾蓝与鸢尾紫 |
| `peach` / `mint` | `#ffd4d9` / `#bceadc` | 淡桃与薄荷 |
| `dataBlue` / `dataRose` / `dataTeal` / `dataSlate` | `#245f91` / `#98425e` / `#1e6a62` / `#53506f` | 默认色卡的数据系列；其他色卡按明暗主题配对更新，线型另有区分 |

成功、警告、危险各有独立色值，并带「已完成」「即将到期」「删除」等显式文字或等效标记。不要从背景渐变中随意取一个颜色表示业务状态。半透明面需在实际合成后的最亮、最暗背景上测量；不够清晰时先换实色底或改用正文色，再调整装饰。

## 数据图形与代码阅读面

监控卡片沿用近白或近黑画布、蓝粉环境光与独立控件圆角。通过稳一点的磨砂填充混合主题表面降低变化底图对读数的干扰；正文、笔画、行号和焦点维持清晰。留白和柔和外投影划分边界，不增加内阴影或实线边框。图表默认平面，简短趋势可作为 Spatial 卡片内容。

- 按输入顺序使用 `dataBlue`、`dataRose`、`dataTeal`、`dataSlate`，并分别配实线、长划线、点线、点划线。柱状图分组并排并保留零基线；面积只作辅助填充。缺测点应断开并明示「缺测」，与零值区分；高对比下以线型、图例和数据表共同传达信息。
- 代码颜色是阅读辅助，不能承载唯一语义。行号、软换行和高亮属于展示层；复制始终取原始文本。无权限访问剪贴板时提供可选择的纯文本和操作提示。减动效时图表直接呈现终态。

## 字体、间距与密度

下列尺寸为逻辑单位，Web 基准按 CSS px 读，原生端保留平台字号缩放与安全区。使用系统界面无衬线体，中文按本机字体回退；正文常规，控件中等，标题半粗或粗。时长、金额等变化数字优先用等宽数字特性，代码用系统等宽字体。单位随数值阅读，给中文换行和多语言长词预留空间。

| 排版角色 | 字号 / 行高 | 使用方式 |
| --- | --- | --- |
| 展示 | 40 / 52 | 品牌首屏；窄屏回到页标题级 |
| 页标题 | 28 / 38 | 页面主题，一个明确起点 |
| 区块标题 | 20 / 28 | 面板分区 |
| 正文 | 16 / 26 | 长说明与阅读 |
| 控件 | 14 / 20 | 标签、按钮、表格 |
| 注释 | 12 / 18 | 时间戳、补充信息，避免用于关键指令 |

以 4 为步长：4 紧邻文字，8 图文，12 相关控件，16 组内，24 卡片内边距或列距，32 与 48 分隔更大的章节。先让相关项靠近，再用空白划分不同任务。首版密度基准：

| 密度 | 常规控件基准高度 | 卡片内边距 | 适用 |
| --- | ---: | ---: | --- |
| `compact` 紧凑 | 36 | 16 | 键鼠、多行数据 |
| `comfortable` 舒适 | 40 | 24 | 默认工作区 |
| `spacious` 宽松 | 44 | 32 | 触控、低信息量 |

密度改变留白，字号与平台触控热区单独校验。布局从单列开始，按最长标签、最小可读列宽与列距决定是否增列。窄屏先收装饰、再折行、最后合并次操作。表格可局部横向滚动，页面主体仍应完整重排。放大字号时允许控件增高，保留首尾操作和可见焦点。

## 全局与局部圆角

页面设置一个全局等级，省略时为 `default`。控件有显式等级时优先使用该等级，移除后恢复跟随。局部设置仅作用于当前表面及它的装饰；新创建的控件、弹层和通知始终按同一规则取值。`default` 使用组件原有几何，例如主卡片 24、常规按钮 12；`subtle` 将大面板、表格和菜单收至 10，常规控件收至 6，徽标、勾选框等微型元素收至 3；`none` 取 0。单位与 [设计值](../foundations/tokens.json) 中的 `radiusModes` 一致。高光、底色与同一表面的装饰沿轮廓绘制，保留左上漫射光和柔影。父卡片、内嵌控件和相邻组件各自取值，密度、点击区域、焦点与状态反馈独立于圆角。

## 排列方向与竖向布局

标签页、选择控件组与字段分组共用统一排列方向参数：默认横向，显式设为竖向时只改变布局、对齐与键盘方向，不新增容器表面、实线边框或内阴影。Web 用 `data-ae-orientation="horizontal|vertical"`，JVM / Go / Python / Unity 分别映射为 `Orientation`、`Orientation`、`Orientation` 与 `AetherOrientation`（均默认横向，未知值回退横向），由 `AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup` 等组件承载；Web 同时支持字段分组、设置行、表单操作、确认/抽屉操作、详情操作、内容面板操作与空状态操作等分组容器。

竖向布局沿用各端既有圆角档位、表面、透明度、色卡、容器表面开关与左下角 L 形焦点高光。竖向 Tabs 把标签栏纵列在左、内容面板排在右侧，键盘使用上/下方向键与 Home / End（横向使用左/右方向键）；Web 同步 `aria-orientation` 与 `aria-selected` / `tabindex` / 面板 `hidden`，Unity 在 `AccessibleDescription` 暴露 `horizontal` / `vertical`。竖向选择控件组与字段组逐项左对齐堆叠，保留原生输入语义与 Space / 方向键操作。窄宽度下标签列、标签文字与下划线裁剪到可用宽度，面板或字段组按可用宽度折行/堆叠，不依赖固定视口断点，不产生横向溢出；减少动态效果时取消非必要位移过渡但保留方向、布局、焦点与可访问语义。

## 空间版 Spatial 2D

[对照常规与空间组件](../showcase/index.html#spatial)。先做能独立完成任务的平面版，再给单个场景打开空间姿态。侧栏（`sidebar`）以水平压缩加轻微斜切表现绕纵轴侧转，摘要卡（`card`）同时向横、纵轴倾斜，工具栏（`dock`）纵向压缩表现绕横轴仰起。面板与内部文字、图片、原生控件一起以 2D 仿射矩阵整体投影：保留倾斜、缩放与近远层视差，不启用 `perspective` 与 `preserve-3d`——Chrome 的 3D 透视合成层会按约 1× CSS 像素光栅化后再按设备 DPR 放大，导致斜边和圆角出现台阶；2D 仿射由浏览器按设备像素正常抗锯齿。近层与远层用 `data-ae-depth` 的 2D 位移保留深度差（`near` 16、`far` 4 个逻辑单位沿姿态方向平移）。保留原有阅读和操作次序，给投影、柔影与键盘焦点留足四周空间；长文、密集数据和精确输入优先用平面版。

取 `spatial` 设计值作为起点，磨砂采样与内容投影分层绘制。姿态在悬停、点按和聚焦时稳定。每个场景独立选择呼吸浮动，默认关闭；开启后每 6 秒轻抬 3 个逻辑单位再回落，操作时暂停。减少动效时保留静态姿态；降低透明度时使用不透明底；高对比、强制颜色或缺少 `translate` 属性和 `:has()` 时回到平面。切换视角始终保留输入值与焦点。

## 动效

每段动效只解释一个变化。按下立即反馈，使用轻微色差或约 1 个单位位移；悬停与选择用短过渡，浮层用稍长的淡入和短距离位移。进入先快后慢，退出更快，中断时从当前位置返回。优先改变透明度与位移，避免引发布局跳动。状态在触发时更新，键盘焦点和读屏通知不等待动画结束。开启「减少动态效果」时取消非必要位移、弹跳、循环、平滑滚动，仍需通过文字、勾选和焦点高光提供明确终态。

**动态创建与删除**：仅用于由宿主显式增删的节点（例如动态列表项、可移除卡片），不用于状态即时更新、导航切换、焦点移动或读屏通知；这些变化必须在触发时立即生效，不等待动画结束。统一时序为进入约 220ms、退出约 140ms：进入先快后慢，退出先慢后快；位移幅度约 8 个逻辑单位，缩放幅度约 0.96。提供 `fade`（仅透明度）、`rise`（透明度加短距离位移）、`scale`（透明度加轻微缩放）与 `collapse`（仅高度折叠）四种变体，可用 CSS 工具类（`.ae-enter-fade` / `.ae-enter-rise` / `.ae-enter-scale` 与 `.ae-exit-fade` / `.ae-exit-rise` / `.ae-exit-scale`）或可选 JS API（`Aether.motion.enter` / `exit` / `remove`）显式启用。动效只作用于被加类或被传入的元素自身，不选择或改写后代，不自动接入任何现有组件，也不改写既有浮层、Toast、Drawer、Tabs、PathListEditor 行、Chart 刷新、Skeleton / Spinner 等内置动画与关键帧；既有按压、焦点与状态过渡保持不变。进入使用 `backwards` 填充，结束即回到宿主自身的悬停、激活与过渡；退出保留终态供宿主移除后清理。开启「减少动态效果」时时长归零、不产生动画，但保留最终可见性与可读状态；元素已隐藏或断开连接时立即完成。

**页面/视图切换与跨页保留**：页面/路由切换由库提供编排原语（Web `Aether.transition`、Unity `AetherViewTransition`），项目负责路由、历史记录、URL、数据加载与内容生命周期；库不接管既有组件动画。统一时序沿用动态动效 token：进入先快后慢（约 220ms，默认 `rise`）、退出先慢后快（约 140ms，默认 `fade`），优先使用透明度与短距离位移或轻微缩放，不引发布局跳动；状态、焦点与读屏结果在触发时立即更新，不等待动画结束。快速切换采用 latest wins：新切换取消进行中的动画与陈旧 render，陈旧结果永不挂载；显式取消在退出阶段恢复旧视图，在等待或进入阶段保持容器干净并落到自然终态；错误清理残留节点、内联样式与忙碌状态。开启减少动态效果（Web `prefers-reduced-motion: reduce`，Unity `AetherTheme.ReducedMotion` 或选项）时跳过动画立即完成，但挂载、移除、焦点、滚动与忙碌状态仍按序执行。页面切换不新增可见容器表面、内阴影或实线边框，过渡只作用于视图元素自身，常驻顶栏/侧栏/底栏放在容器之外不受影响。

跨页保留（Web `data-ae-keep-alive`，Unity `AetherElement.KeepAlive` / `KeepAliveKey`）把组件实例原样留在缓存，并在新视图同 key 插槽恢复：保留 DOM / VisualElement 实例、输入值、计时器、媒体与事件状态，但恢复布局时清理过渡残留样式且不写入固定宽高、绝对定位或 transform，让当前容器布局与媒体查询、Flex/Grid 或容器查询继续决定尺寸，保持响应式而非冻结；新视图无匹配插槽时实例留在缓存不销毁，需通过显式释放或销毁清理引用。JVM / Go / Python 暂无页面切换编排与 keep-alive 原语。


## 全局柔彩色卡

Web 参考实现提供五套与主题独立的配对色卡：`default` 蓝白粉、`ice` 冰雾蓝、`blush` 粉紫雾、`twilight` 红蓝暮光、`midnight` 深夜蓝粉。页面在 `<html>` 上设置 `data-ae-palette="default|ice|blush|twilight|midnight"`，再独立设置 `data-ae-theme="light|dark"`。色卡只替换语义颜色和图表数据色，不改变磨砂 / 玻璃的透明度与模糊职责。

```html
<html data-ae-theme="dark" data-ae-palette="ice" data-ae-radius="subtle">
<link rel="stylesheet" href="./aether.css">
<link rel="stylesheet" href="./aether-palettes.css">
```

`aether-palettes.css` 必须在 `aether.css` 之后加载。五套色卡都定义 `primary` / `onPrimary`、环境 `mist` / `peach`、状态色，以及 `dataBlue` / `dataRose` / `dataTeal` / `dataSlate` 四个图表系列角色。图表同时使用线型和图例表达系列，颜色不承载唯一语义。切换时保留页面状态、圆角和材质选择。

色卡预览页为 `showcase/palettes/palettes.html`，选择器只写根级 `data-ae-palette`，可直接通过 `file://` 打开。实际合成的透明控件需在目标背景上复核；预览页的不透明诊断面只验证语义前景与不透明底色的 AA 对比。

### 阴影与光照

阴影采用左上到右下的单方向近距柔影，例如 `--ae-shadow-directional`，避免四周同时发亮、纯白泛光和过远扩散。浅色使用低不透明度蓝灰，深色使用更低亮度的主题深色，帮助面板与背景分层。深色阴影应压低亮度而不是增加白色高光；高对比和强制颜色模式由系统轮廓接管。


### 玻璃折面焦点高光

玻璃表面通过受光折面和前后层级表达交互，不使用四周模糊光圈、实线环框或两端光斑。搜索框、选择器和文本域在聚焦时保留正面可读性，以左上雾蓝到右下淡桃的局部色差和近距单方向柔影平滑进入；键盘焦点仍应在第一帧立即可辨。Web / JVM / Go / Python / Unity 五端统一采用同一焦点语义：无虚线、无整圈焦点环、无四边阴影；焦点使用左下角 L 形半边长高光（左边缘下半 50% + 底边缘左半 50%，向中点渐隐）：非填充控件用 primary 主色、非法输入改用 danger，主色/危险填充按钮与选中/开启的开关、复选框、单选等填充控件按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光（约 55%）；非交互容器不绘制焦点框，高对比/强制颜色改用清晰系统实线轮廓。范围滑块（含 Transport 进度与音量滑块）的键盘焦点同样落在拇指左下角的 L 形高光（按填充明暗自适应），鼠标点击聚焦不显示。减少动效时保留静态受光面与语义焦点。
