// SPDX-License-Identifier: Apache-2.0
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.UI.ViewManagement;

namespace AetherUI;

public sealed partial class AetherControls
{
    public NavigationView Sidebar(string title, IReadOnlyList<AetherItem> items, string selected,
        Action<string> select, UIElement content, UIElement? fields = null,
        bool collapsed = false, bool collapsible = true, bool? container = null)
    {
        var nav = new NavigationView {
            Content = content, PaneTitle = title, IsSettingsVisible = false,
            IsBackButtonVisible = NavigationViewBackButtonVisible.Collapsed,
            PaneDisplayMode = NavigationViewPaneDisplayMode.Left,
            IsPaneOpen = !collapsed, IsPaneToggleButtonVisible = collapsible,
            OpenPaneLength = 212, CompactPaneLength = 56
        };
        foreach (var item in items)
        {
            var row = new NavigationViewItem {
                Content = item.Title, Tag = item.Id, IsEnabled = item.Enabled,
                Icon = new FontIcon { Glyph = item.Glyph, FontFamily = new FontFamily("Segoe UI") }
            };
            if (item.Badge != null) row.Content = $"{item.Title}  {item.Badge}";
            AutomationProperties.SetName(row, item.Title);
            nav.MenuItems.Add(row);
            if (item.Id == selected) nav.SelectedItem = row;
        }
        if (fields != null)
        {
            var slot = new ScrollViewer { Content = fields, MaxHeight = 240, Padding = new Thickness(12) };
            nav.PaneFooter = slot;
            slot.Visibility = nav.IsPaneOpen ? Visibility.Visible : Visibility.Collapsed;
            nav.PaneOpened += (_, _) => slot.Visibility = Visibility.Visible;
            nav.PaneClosing += (_, _) => slot.Visibility = Visibility.Collapsed;
        }
        nav.SelectionChanged += (_, args) =>
        {
            if (args.SelectedItem is NavigationViewItem { Tag: string id }) select(id);
        };
        if (collapsible)
        {
            bool wideOpen = !collapsed;
            nav.SizeChanged += (_, args) =>
            {
                bool compact = args.NewSize.Width < 600;
                if (compact == (nav.PaneDisplayMode == NavigationViewPaneDisplayMode.LeftMinimal)) return;
                if (compact) wideOpen = nav.IsPaneOpen;
                nav.PaneDisplayMode = compact ? NavigationViewPaneDisplayMode.LeftMinimal : NavigationViewPaneDisplayMode.Left;
                nav.IsPaneOpen = !compact && wideOpen;
            };
        }
        return Bind(nav, (view, t) =>
        {
            view.CornerRadius = new CornerRadius(t.PanelRadius);
            view.Background = t.ShowsContainer(container) ? Brush(t.PanelRgb) : null;
        });
    }

    public DropDownButton Menu(string title, IReadOnlyList<AetherItem> items, Action<string> select)
    {
        var flyout = new MenuFlyout();
        foreach (var item in items)
        {
            var command = new MenuFlyoutItem { Text = item.Title, IsEnabled = item.Enabled };
            if (item.Checked) command.Icon = new SymbolIcon(Symbol.Accept);
            command.Click += (_, _) => select(item.Id);
            flyout.Items.Add(command);
        }
        return Bind(new DropDownButton { Content = title, Flyout = flyout }, (view, t) =>
        {
            view.MinHeight = t.ControlHeight;
            view.CornerRadius = new CornerRadius(t.ControlRadius);
        });
    }

    public ComboBox Select(string title, IReadOnlyList<AetherItem> items, string selected, Action<string> select)
    {
        var box = new ComboBox { Header = title, HorizontalAlignment = HorizontalAlignment.Stretch };
        foreach (var item in items)
        {
            var row = new ComboBoxItem { Content = item.Title, Tag = item.Id, IsEnabled = item.Enabled };
            box.Items.Add(row);
            if (item.Id == selected) box.SelectedItem = row;
        }
        box.SelectionChanged += (_, _) =>
        {
            if (box.SelectedItem is ComboBoxItem { Tag: string id }) select(id);
        };
        return Bind(box, (view, t) =>
        {
            view.MinHeight = t.ControlHeight;
            view.CornerRadius = new CornerRadius(t.ControlRadius);
        });
    }

    private ContentDialog Modal(FrameworkElement host, string title, UIElement content, string close) =>
        Bind(new ContentDialog {
            XamlRoot = host.XamlRoot, Title = title, Content = content,
            CloseButtonText = close, DefaultButton = ContentDialogButton.Close
        }, (view, t) => view.CornerRadius = new CornerRadius(t.PanelRadius));

    public async Task DialogAsync(FrameworkElement host, string title, UIElement content, string close = "关闭")
    {
        await Modal(host, title, content, close).ShowAsync();
    }

    public async Task<bool> ConfirmDialogAsync(FrameworkElement host, string title, string message,
        string confirm = "确认", string cancel = "取消")
    {
        var dialog = Modal(host, title, new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap }, cancel);
        dialog.PrimaryButtonText = confirm;
        return await dialog.ShowAsync() == ContentDialogResult.Primary;
    }

    public AetherView View(string initial, Func<string, UIElement> build) =>
        Bind(new AetherView(initial, build), (view, t) => view.ReducedMotion = t.ReducedMotion);
}

public sealed class AetherView : ContentControl
{
    private readonly PageState route;
    private readonly Func<string, UIElement> build;
    private readonly TranslateTransform offset = new();
    private readonly UISettings settings = new();
    private Storyboard? animation;
    private bool reducedMotion;

    internal bool ReducedMotion
    {
        set
        {
            reducedMotion = value;
            if (value && animation != null) Show(route.Target);
        }
    }

    internal AetherView(string initial, Func<string, UIElement> build)
    {
        route = new PageState(initial);
        this.build = build;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        RenderTransform = offset;
        Content = build(initial);
        Unloaded += (_, _) => SwitchTo(route.Target, true);
    }

    public void Show(string id) => SwitchTo(id, reducedMotion || !IsLoaded || !settings.AnimationsEnabled);

    private void SwitchTo(string id, bool immediate)
    {
        string previous = route.Active;
        var action = route.Request(id, immediate);
        if (action == PageAction.None) return;
        double opacity = Opacity;
        StopAnimation();
        if (action == PageAction.Show)
        {
            if (previous != id) Content = build(id);
            return;
        }
        IsHitTestVisible = false;
        Animate(false, opacity, () =>
        {
            if (!route.FinishExit()) return;
            Content = build(route.Active);
            Animate(true, 0);
        });
    }

    private void StopAnimation()
    {
        var current = animation;
        animation = null;
        current?.Stop();
        IsHitTestVisible = true;
    }

    private void Animate(bool entering, double from, Action? done = null)
    {
        var storyboard = new Storyboard();
        void Add(DependencyObject target, string property, double start, double end)
        {
            var timeline = new DoubleAnimation {
                From = start, To = end,
                Duration = TimeSpan.FromMilliseconds(entering ? AetherTokens.Enter : AetherTokens.Exit),
                EasingFunction = new CubicEase { EasingMode = entering ? EasingMode.EaseOut : EasingMode.EaseIn }
            };
            Storyboard.SetTarget(timeline, target);
            Storyboard.SetTargetProperty(timeline, property);
            storyboard.Children.Add(timeline);
        }
        Add(this, "Opacity", from, entering ? 1 : 0);
        if (entering) Add(offset, "Y", AetherTokens.Rise, 0);
        storyboard.Completed += (_, _) =>
        {
            if (animation != storyboard) return;
            StopAnimation();
            done?.Invoke();
        };
        animation = storyboard;
        storyboard.Begin();
    }
}
