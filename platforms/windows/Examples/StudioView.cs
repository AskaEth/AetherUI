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
        var save = ui.Button("保存计划", () => message.Text = $"已保存 · {field.Text} · {progress.Value:P0}");
        field.TextChanged += (_, _) =>
        {
            save.IsEnabled = !string.IsNullOrWhiteSpace(field.Text);
            message.Text = save.IsEnabled ? "编辑中" : "请输入任务";
        };
        panel.Children.Add(ui.Badge("专注计划", AetherTone.Success));
        panel.Children.Add(ui.Tabs("圆角", new[] { "默认", "柔和", "直角" }, 0,
            index => ui.Theme = ui.Theme with { Radius = (AetherRadius)index }));
        panel.Children.Add(ui.Switch("容器表面", true, enabled =>
            ui.Theme = ui.Theme with { Containers = enabled }));
        panel.Children.Add(ui.Divider());
        panel.Children.Add(field);
        panel.Children.Add(ui.Slider("进度", progress.Value, value =>
        {
            progress.Value = value;
            message.Text = $"已完成 {value:P0}";
        }));
        panel.Children.Add(progress);
        panel.Children.Add(status);
        panel.Children.Add(save);
        return new ScrollViewer { Content = ui.Card(panel), Padding = new Thickness(16) };
    }
}
