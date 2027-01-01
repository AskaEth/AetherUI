using AetherUI;

int checks = 0;
void Check(bool value, string name)
{
    if (!value) throw new InvalidOperationException(name);
    checks++;
}

var theme = new AetherTheme();
Check(theme.Rgb(AetherRole.Primary) == 0x20577f, "light");
Check((theme with { Dark = true }).Rgb(AetherRole.Primary) == 0xb3daff, "dark");
foreach (var palette in Enum.GetValues<AetherPalette>())
foreach (var dark in new[] { false, true })
{
    var t = theme with { Palette = palette, Dark = dark };
    foreach (var role in Enum.GetValues<AetherRole>())
        Check(t.Rgb(role) is >= 0 and <= 0xffffff, role.ToString());
    Check(t.Rgb(AetherRole.Text) != t.Rgb(AetherRole.Bg), "contrast");
    foreach (var surface in Enum.GetValues<AetherSurface>())
        Check((t with { Surface = surface, ReducedTransparency = true }).PanelRgb ==
            t.Rgb(AetherRole.Surface), "opaque fallback");
}
Check(!theme.ShowsContainer() && theme.ShowsContainer(true), "container opt-in");
Check(!(theme with { Containers = true }).ShowsContainer(false), "local override");
Check((theme with { Radius = AetherRadius.Subtle }).ControlRadius == 6, "radius");
Check((theme with { Density = AetherDensity.Compact }).Padding == 16, "density");
Check((theme with { ReducedMotion = true }).FastMs == 0, "motion");

var route = new PageState("a");
Check(route.Request("b", false) == PageAction.Exit && route.Active == "a", "defer construction");
Check(route.Request("c", false) == PageAction.None && route.Active == "a", "reuse exit");
Check(route.FinishExit() && route.Active == "c", "only show latest");
Check(!route.FinishExit(), "ignore duplicate completion");
route.Request("a", false);
Check(route.Request("c", false) == PageAction.Show && !route.FinishExit(), "cancel exit");
route.Request("b", false);
Check(route.Request("b", true) == PageAction.Show && route.Active == "b", "reduce mid-flight");
Check(new AetherItem("id", "👩🏽‍💻 编程").Glyph == "👩🏽‍💻", "grapheme fallback");
Console.WriteLine($"{checks} checks passed");
