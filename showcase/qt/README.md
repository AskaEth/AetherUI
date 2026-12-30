# Qt 原生截图画廊

[预览页面](index.html) 使用本地图片，支持双击离线浏览。地址末尾添加 `#inspector/dark` 可直接查看深色属性侧栏。左右方向键切换截图，点击大图进入查看器，Esc 返回。

## 更新截图

在有 Qt Test、Qt Multimedia 和 Qt WebP 插件的桌面上，从仓库根目录构建截图工具。它加载与原生程序相同的 QML 模块，自动切换 13 个页面，并记录命令面板、属性侧栏和带数据表的柱状图。每个场景保留浅色和深色两份无损 WebP，另生成宽 400 像素的缩略图。

```sh
mkdir -p .tmp/qt-preview
export TMPDIR="$PWD/.tmp/qt-preview"
cmake -S platforms/qt -B .tmp/qt-preview/build -DCMAKE_BUILD_TYPE=Release -DBUILD_TESTING=ON
cmake --build .tmp/qt-preview/build --target aether-qt-capture --parallel 2
QT_QPA_PLATFORM=wayland QT_SCALE_FACTOR=0.8333333333 \
  .tmp/qt-preview/build/tests/aether-qt-capture .tmp/qt-preview/images
```

本版在 Linux ARM64、Wayland、Qt 6.10.2 下拍摄。桌面缩放为 150%，附加缩放使窗口以约 125% 出图，得到 1451 × 1121 像素的原图。其他显示器请调整或省略 `QT_SCALE_FACTOR`，保证可用区域能放下 1160 × 896 的窗口。确认图片完整、未出现外部窗口和悬停提示，再同步到 `images/`。如果原图比例改变，需相应调整页面的宽高占位。
