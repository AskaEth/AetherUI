// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;

namespace Aether.UI
{
    public enum AetherStatusTone
    {
        Neutral = 0,
        Success = 1,
        Warning = 2,
        Danger = 3,
    }

    public enum AetherEmptyStateIcon
    {
        Prism = 0,
        Inbox = 1,
        Search = 2,
        Alert = 3,
        Check = 4,
    }

    public enum AetherContentAlign
    {
        Left = 0,
        Center = 1,
        Right = 2,
    }

    public enum AetherSummaryMode
    {
        Grid = 0,
        Rows = 1,
    }

    /// <summary>
    /// Explicit UI Toolkit capability notes for the data/content/path component set. They are
    /// recorded as code constants and verified by the Editor runner so the design differences
    /// stay visible without editing the shared README.
    /// </summary>
    public static class AetherContentLimitations
    {
        public const string BackdropBlurNote = AetherStyle.BackdropBlurFallbackNote;
        public const string SvgNote =
            "UI Toolkit has no built-in SVG renderer; empty-state icons and detail cover placeholders use generated geometry meshes.";
        public const string FontNote =
            "UI Toolkit labels use the project/theme font; this package bundles no monospace, code or CJK font asset. Code cards use the shared font at 14px.";
        public const string ShadowNote =
            "UI Toolkit has no CSS box-shadow/filter; elevation uses fills, translucent layers and the wash mesh with no solid borders or inner shadows.";
        public const string TextLayoutNote =
            "UI Toolkit line boxes are font-driven; CSS line-height, letter-spacing, clamp() and text-overflow ellipsis are approximated with font size, padding and wrapping.";
        public const string ScrollNote =
            "Table, code card and chart scrolling use the UI Toolkit ScrollView; chart plot geometry is rasterised through generateVisualContent and has no SVG hover tooltips.";
        public const string AnimationNote =
            "Reduced motion zeroes chart refresh, cover fade and path-list transition durations; unattached elements jump to the terminal state for deterministic tests.";
        public const string PathEditorNote =
            "AetherPathListEditor wraps native UI Toolkit TextFields for add/edit input and exposes host-driven progress setters in addition to the built-in scheduler transitions.";
    }

    internal static class AetherContentToneSupport
    {
        public static void ResolvePill(
            AetherStatusTone tone,
            Func<AetherColorRole, Color> resolve,
            AetherSurfaceResolution resolution,
            out Color fill,
            out Color text)
        {
            switch (tone)
            {
                case AetherStatusTone.Success:
                    fill = AetherColor.WithAlpha(resolve(AetherColorRole.SuccessSoft), resolution.StatusOpacity);
                    text = resolve(AetherColorRole.Success);
                    break;
                case AetherStatusTone.Warning:
                    fill = AetherColor.WithAlpha(resolve(AetherColorRole.WarningSoft), resolution.StatusOpacity);
                    text = resolve(AetherColorRole.Warning);
                    break;
                case AetherStatusTone.Danger:
                    fill = AetherColor.WithAlpha(resolve(AetherColorRole.DangerSoft), resolution.StatusOpacity);
                    text = resolve(AetherColorRole.Danger);
                    break;
                default:
                    fill = AetherColor.WithAlpha(resolve(AetherColorRole.Soft), resolution.SoftOpacity);
                    text = resolve(AetherColorRole.Text);
                    break;
            }
        }

        public static void ResolveIcon(
            AetherStatusTone tone,
            Func<AetherColorRole, Color> resolve,
            AetherSurfaceResolution resolution,
            out Color fill,
            out Color icon)
        {
            switch (tone)
            {
                case AetherStatusTone.Success:
                    fill = AetherColor.WithAlpha(resolve(AetherColorRole.SuccessSoft), resolution.StatusOpacity);
                    icon = resolve(AetherColorRole.Success);
                    break;
                case AetherStatusTone.Warning:
                    fill = AetherColor.WithAlpha(resolve(AetherColorRole.WarningSoft), resolution.StatusOpacity);
                    icon = resolve(AetherColorRole.Warning);
                    break;
                case AetherStatusTone.Danger:
                    fill = AetherColor.WithAlpha(resolve(AetherColorRole.DangerSoft), resolution.StatusOpacity);
                    icon = resolve(AetherColorRole.Danger);
                    break;
                default:
                    fill = AetherColor.WithAlpha(resolve(AetherColorRole.Soft), resolution.SoftOpacity);
                    icon = resolve(AetherColorRole.Accent);
                    break;
            }
        }

        public static Color ResolveValueText(
            AetherStatusTone tone,
            Func<AetherColorRole, Color> resolve)
        {
            switch (tone)
            {
                case AetherStatusTone.Success:
                    return resolve(AetherColorRole.Success);
                case AetherStatusTone.Warning:
                    return resolve(AetherColorRole.Warning);
                case AetherStatusTone.Danger:
                    return resolve(AetherColorRole.Danger);
                default:
                    return resolve(AetherColorRole.Text);
            }
        }

        public static Color Blend(Color from, Color to, float progress)
        {
            return AetherColor.Mix(from, to, Mathf.Clamp01(progress));
        }
    }
}
