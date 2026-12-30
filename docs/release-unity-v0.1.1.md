# Aether UI Unity 0.1.1

本版基于 [Unity 0.1.0](https://github.com/AskaEth/AetherUI/releases/tag/unity/v0.1.0)。UPM 包 `com.askaeth.aether-ui@0.1.1` 对应设计语言 `language/v0.1.0`，最低 Unity 版本仍为 2022.3。

## 主要变化

- `AetherViewTransition` 支持视图退出、渲染、进入、取消和跨页保留。取消时多个保留节点会回到原来的兄弟顺序。销毁期间，取消回调无法重新启动切换。
- `AetherOrientation` 支持纵向标签页和单选组，`AetherFieldGroup` 可组合多个字段。单选项换组后，原组会同步更新成员和选中状态。
- Unity 6.7 及以上版本在关闭域重载时自动重置动效状态和视频类型缓存。视频模块的查找范围限于 Unity 当前加载的程序集。

## 安装或升级

在 Package Manager 中选择 **Add package from git URL**，使用以下地址。已通过 Git 安装的项目可以将依赖末尾的标签更新为 `unity/v0.1.1`。

```text
https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1
```

也可以从 [Unity 0.1.1 Release](https://github.com/AskaEth/AetherUI/releases/tag/unity/v0.1.1) 下载 `com.askaeth.aether-ui-0.1.1.tgz`，选择 **Add package from tarball** 导入。压缩包共 66 个文件，包含运行时代码、清单、使用说明、更新日志和许可文件。测试及验证脚本保留在源码仓库中。

## 验证与限制

Unity Editor 6000.7.1f1 在 Linux ARM64 转译环境下通过 11 个套件共 9869 项检查。新增的 4 项检查覆盖单选项换组、取消切换后的顺序恢复以及销毁回调重入。

本次使用无图形批处理模式，未复测团结 2022.3、图形显示、音频输出或 Burst 编译。使用 Unity 原生视频后端时，宿主需启用 `com.unity.modules.video`。页面路由和数据加载仍由宿主负责。

[使用与验证说明](https://github.com/AskaEth/AetherUI/blob/unity/v0.1.1/platforms/unity/README.md) · [更新日志](https://github.com/AskaEth/AetherUI/blob/unity/v0.1.1/platforms/unity/CHANGELOG.md)
