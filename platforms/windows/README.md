# AetherUI · WinUI 3 开发预览

目标为 .NET 8、Windows SDK 10.0.19041 和 Windows App SDK 1.8 系列的 WinUI 3。使用 Windows 上的 WinUI 桌面应用作为宿主，项目引用 [AetherUI.csproj](AetherUI/AetherUI.csproj)，并对齐 [Windows App SDK](https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/release-channels) 版本。组件使用 C# 创建，无需导入额外的 XAML 字典。未发布 NuGet 包。

```csharp
using AetherUI;

// 在窗口初始化后设置 Content
var ui = new AetherControls(new AetherTheme(Palette: AetherPalette.Ice, Containers: true));
Content = ui.Card(ui.Badge("在线", AetherTone.Success));
```

可将 [StudioView.cs](Examples/StudioView.cs) 加入宿主，在窗口设置 `Content = StudioView.Create();`。每个视图持有自己的 `AetherControls`。在 UI 线程替换 `ui.Theme` 可同步更新已创建的控件。`Dark = null` 跟随宿主，卡片 `container` 参数可局部覆盖。背景使用实色预混。焦点与键盘操作由 WinUI 原生控件负责。卡片、徽标与提示条切换主题时使用背景过渡，`ReducedMotion` 可关闭该过渡。

- Windows 构建运行 `dotnet build AetherUI -c Release`。
- 跨平台主题测试运行 `dotnet run --project Tests`。
- Linux 可使用 `dotnet build AetherUI -c Release -p:AppxGeneratePriEnabled=false -p:AppxGeneratePrisForPortableLibrariesEnabled=false` 编译 C#。该检查跳过 Windows 的 PRI 资源生成。完整构建、窗口启动、缩放、讲述人和高对比度仍需在 Windows 验证。

参见[跨端进度](../../docs/native-preview.md)。
