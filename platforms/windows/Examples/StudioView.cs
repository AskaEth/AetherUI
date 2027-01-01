// SPDX-License-Identifier: Apache-2.0
using AetherUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

public static class StudioView
{
    public static UIElement Create()
    {
        var ui = new AetherControls(new AetherTheme(Containers: true));
        var panel = new StackPanel { Spacing = 12 };
        var status = ui.Notice("编辑中");
        var message = (TextBlock)status.Child;
        var progress = ui.Progress("完成比例", 0.4);
        var field = ui.TextField("任务", "晨间阅读");
        string minutes = "25";
        var save = ui.Button("保存计划", () => message.Text = $"已保存 · {field.Text} · {minutes} 分钟 · {progress.Value:P0}");
        field.TextChanged += (_, _) =>
        {
            save.IsEnabled = !string.IsNullOrWhiteSpace(field.Text);
            message.Text = save.IsEnabled ? "编辑中" : "请输入任务";
        };
        var duration = ui.Select("专注时长", new AetherItem[] {
            new("15", "15 分钟"), new("25", "25 分钟"), new("45", "45 分钟")
        }, minutes, id => { minutes = id; message.Text = "编辑中"; });
        var slider = ui.Slider("进度", progress.Value, value =>
        {
            progress.Value = value;
            message.Text = $"已完成 {value:P0}";
        });
        panel.Children.Add(ui.Badge("专注计划", AetherTone.Success));
        panel.Children.Add(ui.Tabs("圆角", new[] { "默认", "柔和", "直角" }, 0,
            index => ui.Theme = ui.Theme with { Radius = (AetherRadius)index }));
        panel.Children.Add(ui.Switch("容器表面", true, enabled =>
            ui.Theme = ui.Theme with { Containers = enabled }));
        panel.Children.Add(ui.Divider());
        panel.Children.Add(field);
        panel.Children.Add(duration);
        panel.Children.Add(slider);
        panel.Children.Add(progress);
        panel.Children.Add(status);
        panel.Children.Add(save);

        var plan = new ScrollViewer { Content = ui.Card(panel) };
        var pages = ui.View("plan", id =>
        {
            if (id == "plan") return plan;
            var summary = new StackPanel { Spacing = 12 };
            summary.Children.Add(ui.Badge("专注概览"));
            summary.Children.Add(new TextBlock {
                Text = string.IsNullOrWhiteSpace(field.Text) ? "未命名" : field.Text, TextWrapping = TextWrapping.Wrap
            });
            summary.Children.Add(ui.Notice($"{minutes} 分钟 · 已完成 {progress.Value:P0}"));
            summary.Children.Add(ui.Progress("完成比例", progress.Value));
            return new ScrollViewer { Content = ui.Card(summary) };
        });
        var layout = new Grid { Padding = new Thickness(16), RowSpacing = 12 };
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        Grid.SetRow(pages, 1);
        layout.Children.Add(pages);
        var sidebar = ui.Sidebar("专注", new AetherItem[] {
            new("plan", "计划", "✎"), new("summary", "概览", "◎")
        }, "plan", pages.Show, layout, fields: ui.Switch("减少动效", false, reduced =>
            ui.Theme = ui.Theme with { ReducedMotion = reduced }));
        var more = ui.Menu("更多", new AetherItem[] {
            new("help", "使用说明"), new("reset", "重置计划"), new("export", "导出", Enabled: false)
        }, async id =>
        {
            if (id == "help")
                await ui.DialogAsync(layout, "使用说明", new TextBlock {
                    Text = "编辑任务和时长，切换到概览查看进度。", TextWrapping = TextWrapping.Wrap
                });
            else if (id == "reset" && await ui.ConfirmDialogAsync(layout, "重置计划？",
                "清除任务和进度，保留外观设置。", "重置"))
            {
                slider.Value = 0;
                duration.SelectedIndex = 1;
                field.Text = "";
                message.Text = "请输入任务";
                sidebar.SelectedItem = sidebar.MenuItems[0];
            }
        });
        more.HorizontalAlignment = HorizontalAlignment.Right;
        layout.Children.Add(more);
        return sidebar;
    }
}
