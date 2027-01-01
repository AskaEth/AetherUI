// SPDX-License-Identifier: Apache-2.0
namespace AetherUI;

public enum AetherTone { Primary, Success, Warning, Danger }

public sealed record AetherTheme(
    AetherPalette Palette = AetherPalette.Standard,
    bool? Dark = null,
    AetherRadius Radius = AetherRadius.Standard,
    AetherDensity Density = AetherDensity.Comfortable,
    AetherSurface Surface = AetherSurface.Frosted,
    bool Containers = false,
    bool ReducedMotion = false,
    bool ReducedTransparency = false)
{
    public int Rgb(AetherRole role) =>
        AetherTokens.Colors[(int)Palette * 2 + (Dark == true ? 1 : 0)][(int)role];

    public int PanelRadius => AetherTokens.Radii[(int)Radius][0];
    public int ControlRadius => AetherTokens.Radii[(int)Radius][1];
    public int MicroRadius => AetherTokens.Radii[(int)Radius][2];
    public int ControlHeight => AetherTokens.Sizes[(int)Density][0];
    public int Padding => AetherTokens.Sizes[(int)Density][1];
    public double Opacity => ReducedTransparency ? 1 :
        AetherTokens.Opacity[(int)Surface][Dark == true ? 1 : 0] / 100.0;
    public int FastMs => ReducedMotion ? 0 : AetherTokens.Fast;
    public int SlowMs => ReducedMotion ? 0 : AetherTokens.Slow;
    public bool ShowsContainer(bool? local = null) => local ?? Containers;

    // A stable opaque fallback when the host does not provide a backdrop.
    public int PanelRgb
    {
        get
        {
            int surface = Rgb(AetherRole.Surface), soft = Rgb(AetherRole.Soft);
            int Channel(int shift) => (int)Math.Round(
                ((surface >> shift) & 255) * Opacity + ((soft >> shift) & 255) * (1 - Opacity)) << shift;
            return Channel(16) | Channel(8) | Channel(0);
        }
    }

    public static (AetherRole Ink, AetherRole Fill) Roles(AetherTone tone) => tone switch
    {
        AetherTone.Success => (AetherRole.Success, AetherRole.SuccessSoft),
        AetherTone.Warning => (AetherRole.Warning, AetherRole.WarningSoft),
        AetherTone.Danger => (AetherRole.Danger, AetherRole.DangerSoft),
        _ => (AetherRole.Primary, AetherRole.Soft)
    };
}
