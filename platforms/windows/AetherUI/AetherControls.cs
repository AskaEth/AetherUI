// SPDX-License-Identifier: Apache-2.0
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.UI;

namespace AetherUI;

/// One scope per view. Replace Theme on the UI thread to restyle existing controls.
public sealed partial class AetherControls
{
    private readonly ConditionalWeakTable<FrameworkElement, Action<FrameworkElement, AetherTheme>> styles = new();
    private AetherTheme theme;

    public AetherControls(AetherTheme? theme = null) => this.theme = theme ?? new AetherTheme();

    public AetherTheme Theme
    {
        get => theme;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            if (theme == value) return;
            theme = value;
            foreach (var entry in styles)
                Apply(entry.Key);
        }
    }

    private void Apply(FrameworkElement view)
    {
        view.RequestedTheme = theme.Dark switch
        {
            true => ElementTheme.Dark,
            false => ElementTheme.Light,
            null => ElementTheme.Default
        };
        if (styles.TryGetValue(view, out var style))
            style(view, theme with { Dark = theme.Dark ?? (view.ActualTheme == ElementTheme.Dark) });
    }

    private T Bind<T>(T element, Action<T, AetherTheme> style) where T : FrameworkElement
    {
        styles.Add(element, (view, t) => style((T)view, t));
        element.ActualThemeChanged += (view, _) => Apply(view);
        Apply(element);
        return element;
    }

    private static SolidColorBrush Brush(int rgb) =>
        new(Color.FromArgb(255, (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb));

    private static void SetFill(Border view, AetherTheme theme, int? rgb)
    {
        view.BackgroundTransition = view.IsLoaded && !theme.ReducedMotion
            ? new BrushTransition { Duration = TimeSpan.FromMilliseconds(theme.FastMs) }
            : null;
        view.Background = rgb.HasValue ? Brush(rgb.Value) : null;
    }

    public Border Card(UIElement content, bool? container = null) =>
        Bind(new Border { Child = content }, (view, t) =>
        {
            view.Padding = new Thickness(t.Padding);
            view.CornerRadius = new CornerRadius(t.PanelRadius);
            SetFill(view, t, t.ShowsContainer(container) ? t.PanelRgb : null);
        });

    public Button Button(string title, Action onClick, bool danger = false)
    {
        var button = new Button { Content = title, Padding = new Thickness(16, 8, 16, 8) };
        button.Click += (_, _) => onClick();
        return Bind(button, (view, t) =>
        {
            view.MinHeight = t.ControlHeight;
            view.CornerRadius = new CornerRadius(t.ControlRadius);
            view.Background = Brush(t.Rgb(danger ? AetherRole.Danger : AetherRole.Primary));
            view.Foreground = Brush(t.Rgb(danger ? AetherRole.OnDanger : AetherRole.OnPrimary));
            view.BorderThickness = new Thickness(0);
        });
    }

    public Border Badge(string text, AetherTone tone = AetherTone.Primary) => Label(text, tone, true);
    public Border Notice(string text, AetherTone tone = AetherTone.Primary) => Label(text, tone, false);

    private Border Label(string text, AetherTone tone, bool compact)
    {
        var content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap };
        var (ink, fill) = AetherTheme.Roles(tone);
        return Bind(new Border {
            Child = content,
            Padding = compact ? new Thickness(10, 5, 10, 5) : new Thickness(12),
            HorizontalAlignment = compact ? HorizontalAlignment.Left : HorizontalAlignment.Stretch
        }, (view, t) =>
        {
            SetFill(view, t, t.Rgb(fill));
            content.Foreground = Brush(t.Rgb(ink));
            view.CornerRadius = new CornerRadius(compact ? t.MicroRadius : t.ControlRadius);
        });
    }

    public TextBox TextField(string title, string value = "", Action<string>? changed = null)
    {
        var field = new TextBox { Header = title, Text = value };
        if (changed != null) field.TextChanged += (_, _) => changed(field.Text);
        return Bind(field, (view, t) =>
        {
            view.MinHeight = t.ControlHeight;
            view.CornerRadius = new CornerRadius(t.ControlRadius);
            view.Foreground = Brush(t.Rgb(AetherRole.Text));
            view.Background = Brush(t.Rgb(AetherRole.Soft));
        });
    }

    public ToggleSwitch Switch(string title, bool isOn, Action<bool> changed)
    {
        var toggle = new ToggleSwitch { Header = title, IsOn = isOn };
        toggle.Toggled += (_, _) => changed(toggle.IsOn);
        return Bind(toggle, (view, t) => view.Foreground = Brush(t.Rgb(AetherRole.Text)));
    }

    public Slider Slider(string title, double value, Action<double> changed)
    {
        var slider = new Slider {
            Header = title, Minimum = 0, Maximum = 1, StepFrequency = 0.01,
            Value = Math.Clamp(value, 0, 1)
        };
        slider.ValueChanged += (_, e) => changed(e.NewValue);
        return Bind(slider, (view, t) => view.Foreground = Brush(t.Rgb(AetherRole.Primary)));
    }

    public ProgressBar Progress(string title, double value)
    {
        var bar = new ProgressBar { Minimum = 0, Maximum = 1, Value = Math.Clamp(value, 0, 1) };
        AutomationProperties.SetName(bar, title);
        return Bind(bar, (view, t) =>
        {
            view.Foreground = Brush(t.Rgb(AetherRole.Primary));
            view.Background = Brush(t.Rgb(AetherRole.Soft));
        });
    }

    public Rectangle Divider() => Bind(new Rectangle { Height = 1 },
        (view, t) => view.Fill = Brush(t.Rgb(AetherRole.Border)));

    public SelectorBar Tabs(string title, IReadOnlyList<string> options, int selected, Action<int> changed)
    {
        if (selected < 0 || selected >= options.Count) throw new ArgumentOutOfRangeException(nameof(selected));
        var bar = new SelectorBar();
        AutomationProperties.SetName(bar, title);
        foreach (var option in options) bar.Items.Add(new SelectorBarItem { Text = option });
        bar.SelectedItem = bar.Items[selected];
        bar.SelectionChanged += (_, _) =>
        {
            int index = bar.Items.IndexOf(bar.SelectedItem);
            if (index >= 0) changed(index);
        };
        return Bind(bar, (view, t) => view.Foreground = Brush(t.Rgb(AetherRole.Text)));
    }
}
