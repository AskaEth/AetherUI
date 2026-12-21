// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>Where the focus highlight sits relative to the control bounds.</summary>
    public enum AetherFocusPlacement
    {
        Outside = 0,
        Inside = 1,
    }

    /// <summary>
    /// Aether focus highlight resolution: non-filled controls use primary (invalid inputs use
    /// danger); filled controls adapt to fill luminance (dark fill -> light highlight at 95%,
    /// light fill -> dark translucent highlight at 55%). High contrast swaps the L for a solid
    /// outline; reduced motion keeps the static highlight with no transition.
    /// </summary>
    public static class AetherFocusHighlight
    {
        public static Color AdaptiveFillHighlight(Color fill, Color onFill)
        {
            if (AetherColor.RelativeLuminance(fill) < AetherStyle.FillLuminanceThreshold)
            {
                return AetherColor.WithAlpha(onFill, AetherStyle.FocusHighlightAlpha);
            }
            return AetherColor.WithAlpha(onFill, AetherStyle.LightFillFocusAlpha);
        }

        public static Color ResolveAccent(
            AetherTheme theme,
            AetherOverrides overrides,
            bool filled,
            Color fill,
            Color onFill,
            bool invalid)
        {
            if (theme == null)
            {
                theme = AetherTheme.Defaults();
            }
            if (invalid)
            {
                return theme.Color(AetherColorRole.Danger, overrides);
            }
            if (!filled)
            {
                return theme.Color(AetherColorRole.Primary, overrides);
            }
            return AdaptiveFillHighlight(fill, onFill);
        }

        public static AetherMeshData BuildMesh(
            Rect rect,
            float radius,
            Color accent,
            bool highContrast,
            Color highContrastColor)
        {
            return AetherMeshBuilder.BuildFocusHighlight(rect, radius, accent, highContrast, highContrastColor);
        }
    }

    /// <summary>
    /// Mesh-drawn focus overlay. It ignores picking and absolute layout offsets so it never
    /// changes layout or intercepts input, and it draws only the bottom-left L (or the
    /// high-contrast outline) without a full ring or outer glow.
    /// </summary>
    public sealed class AetherFocusRingElement : VisualElement
    {
        private Color _highContrastColor = Color.white;
        private bool _generatorAttached;

        public AetherFocusPlacement Placement { get; private set; }
        public bool FocusVisible { get; private set; }
        public bool HighContrast { get; private set; }
        public bool ReducedMotion { get; private set; }
        public Color Accent { get; private set; }
        public int RadiusPx { get; private set; }
        public int MeshedRadiusPx { get; private set; }
        public float StrokeWidth
        {
            get { return HighContrast ? AetherStyle.HighContrastStrokeWidth : AetherStyle.FocusStrokeWidth; }
        }

        public bool HasMeshGenerator
        {
            get { return _generatorAttached; }
        }

        public AetherFocusRingElement(AetherFocusPlacement placement)
        {
            Placement = placement;
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            float inset = placement == AetherFocusPlacement.Outside
                ? -AetherStyle.FocusRingOutsideInset
                : AetherStyle.FocusRingInsideInset;
            style.left = inset;
            style.top = inset;
            style.right = inset;
            style.bottom = inset;
            style.display = DisplayStyle.None;
            generateVisualContent += OnGenerateVisualContent;
            _generatorAttached = true;
        }

        public void SetFocus(
            bool visible,
            Color accent,
            bool highContrast,
            Color highContrastColor,
            int radiusPx,
            bool reducedMotion)
        {
            FocusVisible = visible;
            Accent = accent;
            HighContrast = highContrast;
            _highContrastColor = highContrastColor;
            RadiusPx = Mathf.Max(0, radiusPx);
            ReducedMotion = reducedMotion;
            if (Placement == AetherFocusPlacement.Outside)
            {
                MeshedRadiusPx = RadiusPx + (int)AetherStyle.FocusRingOutsideInset;
            }
            else
            {
                MeshedRadiusPx = Mathf.Max(0, RadiusPx - (int)AetherStyle.FocusRingInsideInset);
            }
            style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            MarkDirtyRepaint();
        }

        public AetherMeshData BuildMesh(Rect rect)
        {
            return AetherFocusHighlight.BuildMesh(
                rect, MeshedRadiusPx, Accent, HighContrast, _highContrastColor);
        }

        public AetherMeshData BuildMeshForCurrentContent()
        {
            return BuildMesh(contentRect);
        }

        private void OnGenerateVisualContent(MeshGenerationContext context)
        {
            if (!FocusVisible)
            {
                return;
            }
            Rect rect = contentRect;
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return;
            }
            AetherMeshData mesh = BuildMesh(rect);
            AetherMeshBuilder.Apply(context, mesh);
        }
    }
}
