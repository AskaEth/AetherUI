// SPDX-License-Identifier: Apache-2.0
using System.Globalization;

namespace AetherUI;

public sealed record AetherItem(string Id, string Title, string? Icon = null,
    bool Enabled = true, bool Checked = false, string? Badge = null)
{
    public string Glyph => string.IsNullOrEmpty(Icon) ? StringInfo.GetNextTextElement(Title) : Icon;
}

internal enum PageAction { None, Exit, Show }

internal sealed class PageState(string initial)
{
    internal string Active { get; private set; } = initial;
    internal string Target { get; private set; } = initial;

    internal PageAction Request(string id, bool immediate)
    {
        bool leaving = Active != Target;
        Target = id;
        if (immediate || id == Active)
        {
            Active = id;
            return PageAction.Show;
        }
        return leaving ? PageAction.None : PageAction.Exit;
    }

    internal bool FinishExit()
    {
        if (Active == Target) return false;
        Active = Target;
        return true;
    }
}
