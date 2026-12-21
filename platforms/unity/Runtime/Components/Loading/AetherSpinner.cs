// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    public enum AetherSpinnerVariant
    {
        Orbit = 0,
        Prism = 1,
        Fold = 2,
        Echo = 3,
    }

    public static class AetherSpinnerVariants
    {
        public static readonly string[] Keys = { "orbit", "prism", "fold", "echo" };

        public static string Key(AetherSpinnerVariant variant)
        {
            int index = (int)variant;
            return index >= 0 && index < Keys.Length ? Keys[index] : "orbit";
        }

        public static AetherSpinnerVariant FromKey(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string folded = key.Trim().ToLowerInvariant();
                for (int i = 0; i < Keys.Length; i++)
                {
                    if (Keys[i] == folded)
                    {
                        return (AetherSpinnerVariant)i;
                    }
                }
            }
            return AetherSpinnerVariant.Orbit;
        }
    }

    /// <summary>
    /// Geometric loading indicator in orbit, prism, fold or echo style, built from UI Toolkit
    /// mesh polylines. Size auto-matches the stroke width (16/2, 24/3, 32/4); Angle (degrees)
    /// and Progress (0..1) are host-driven states. Under ReducedMotion angle and progress
    /// resolve to 0 and the variant keeps a static recognisable silhouette. Loading elements
    /// never read the container axis; local surface/transparency/radius overrides still apply
    /// (radius rounds the fold panels, transparency scales ink opacity). No solid border.
    /// UI Toolkit limitations: the spinner is a 2D mesh approximation without CSS perspective
    /// or blur, and has no internal timer.
    /// </summary>
    public sealed class AetherSpinner : AetherElement
    {
        public const int SmallSize = 16;
        public const int MediumSize = 24;
        public const int LargeSize = 32;
        public const int DefaultSize = MediumSize;
        public const int SmallStroke = 2;
        public const int MediumStroke = 3;
        public const int LargeStroke = 4;

        private AetherSpinnerVariant _variant;
        private int _size = DefaultSize;
        private int _strokeWidth = MediumStroke;
        private float _angle;
        private float _progress;

        public AetherSpinner(AetherSpinnerVariant variant = AetherSpinnerVariant.Orbit, AetherTheme theme = null)
            : base(theme)
        {
            _variant = variant;
            focusable = false;
            pickingMode = PickingMode.Ignore;
            style.flexShrink = 0;
            generateVisualContent += OnGenerateVisualContent;
            UpdateAccessible();
            RefreshStyle();
        }

        public AetherSpinner(AetherTheme theme)
            : this(AetherSpinnerVariant.Orbit, theme)
        {
        }

        public AetherSpinner(AetherTheme theme, AetherSpinnerVariant variant)
            : this(variant, theme)
        {
        }

        public AetherSpinnerVariant Variant
        {
            get { return _variant; }
            set
            {
                _variant = value;
                UpdateAccessible();
                MarkDirtyRepaint();
            }
        }

        public int Size
        {
            get { return _size; }
            set { SetSize(value); }
        }

        public int StrokeWidth
        {
            get { return _strokeWidth; }
            set
            {
                _strokeWidth = Mathf.Max(0, value);
                MarkDirtyRepaint();
            }
        }

        public float Angle
        {
            get { return _angle; }
            set
            {
                _angle = value;
                MarkDirtyRepaint();
            }
        }

        public float Progress
        {
            get { return _progress; }
            set
            {
                _progress = Mathf.Clamp01(value);
                MarkDirtyRepaint();
            }
        }

        public bool HasMeshGenerator
        {
            get { return true; }
        }

        public string AccessibleRole { get; private set; }
        public AetherSpinnerVariant EffectiveVariant
        {
            get
            {
                if ((int)_variant < 0 || (int)_variant > 3)
                {
                    return AetherSpinnerVariant.Orbit;
                }
                return _variant;
            }
        }
        public int EffectiveSize
        {
            get { return _size > 0 ? _size : DefaultSize; }
        }
        public float EffectiveStrokeWidth
        {
            get
            {
                float size = EffectiveSize;
                float stroke = _strokeWidth > 0 ? _strokeWidth : StrokeForSize(EffectiveSize);
                float max = size * 0.5f;
                if (max > 0f && stroke > max)
                {
                    stroke = max;
                }
                return Mathf.Max(1f, stroke);
            }
        }
        public float EffectiveAngle
        {
            get
            {
                if (ReducedMotion)
                {
                    return 0f;
                }
                float angle = _angle % 360f;
                if (angle < 0f)
                {
                    angle += 360f;
                }
                return angle;
            }
        }
        public float EffectiveProgress
        {
            get { return ReducedMotion ? 0f : Mathf.Clamp01(_progress); }
        }
        public Color InkColor { get; private set; }
        public float InkAlpha { get; private set; }
        public float FoldCornerRadiusPx { get; private set; }
        public int EffectiveTransitionMs
        {
            get { return TransitionDurationMs; }
        }

        public static int StrokeForSize(int size)
        {
            if (size == SmallSize)
            {
                return SmallStroke;
            }
            if (size == LargeSize)
            {
                return LargeStroke;
            }
            if (size == MediumSize)
            {
                return MediumStroke;
            }
            int stroke = (int)Math.Round(size / 8.0, MidpointRounding.AwayFromZero);
            if (stroke < 1)
            {
                stroke = 1;
            }
            int max = size / 2;
            if (max > 0 && stroke > max)
            {
                stroke = max;
            }
            return stroke;
        }

        public void SetSize(int size)
        {
            if (size <= 0)
            {
                size = DefaultSize;
            }
            _size = size;
            _strokeWidth = StrokeForSize(size);
            RefreshStyle();
        }

        public void SetVariant(AetherSpinnerVariant variant)
        {
            Variant = variant;
        }

        public void SetAngle(float angle)
        {
            Angle = angle;
        }

        public void SetProgress(float progress)
        {
            Progress = progress;
        }

        public AetherMeshData BuildMesh(Rect rect)
        {
            float size = Mathf.Min(rect.width, rect.height);
            if (size <= 0.001f)
            {
                return AetherMeshData.Empty();
            }
            float stroke = EffectiveStrokeWidth;
            if (stroke > size * 0.5f)
            {
                stroke = size * 0.5f;
            }
            if (stroke <= 0f)
            {
                return AetherMeshData.Empty();
            }
            float cx = rect.x + rect.width * 0.5f;
            float cy = rect.y + rect.height * 0.5f;
            Color ink = AetherColor.WithAlpha(InkColor, InkAlpha);
            float angle = EffectiveAngle;
            float progress = EffectiveProgress;
            List<AetherMeshData> parts = new List<AetherMeshData>();
            switch (EffectiveVariant)
            {
                case AetherSpinnerVariant.Prism:
                    BuildPrism(parts, cx, cy, size, angle, progress, ink);
                    break;
                case AetherSpinnerVariant.Fold:
                    BuildFold(parts, cx, cy, size, angle, progress, ink);
                    break;
                case AetherSpinnerVariant.Echo:
                    BuildEcho(parts, cx, cy, size, stroke, angle, progress, ink);
                    break;
                default:
                    BuildOrbit(parts, cx, cy, size, stroke, angle, progress, ink);
                    break;
            }
            return Merge(parts);
        }

        private static void BuildOrbit(
            List<AetherMeshData> parts,
            float cx,
            float cy,
            float size,
            float stroke,
            float angle,
            float progress,
            Color ink)
        {
            float radius = size * 0.5f - stroke * 0.5f;
            if (radius <= 0.01f)
            {
                return;
            }
            parts.Add(AetherMeshBuilder.BuildPolyline(RingPoints(cx, cy, radius, 48), ink, stroke, 0.24f));
            float span = 40f + 100f * progress;
            float start = angle - span;
            parts.Add(AetherMeshBuilder.BuildPolyline(ArcPoints(cx, cy, radius, start, span, 32), ink, stroke, 1f));
            float theta = angle * Mathf.Deg2Rad;
            Vector2 dot = new Vector2(cx + radius * Mathf.Sin(theta), cy - radius * Mathf.Cos(theta));
            parts.Add(DotMesh(dot, Mathf.Max(1f, stroke * 0.9f), ink, 1f));
            parts.Add(DotMesh(new Vector2(cx, cy), size * 0.14f, ink, 0.55f));
        }

        private static void BuildPrism(
            List<AetherMeshData> parts,
            float cx,
            float cy,
            float size,
            float angle,
            float progress,
            Color ink)
        {
            float scale = 1f - 0.16f * Mathf.Sin(Mathf.PI * progress);
            if (scale < 0.1f)
            {
                scale = 0.1f;
            }
            float theta = angle * Mathf.Deg2Rad;
            float cosT = Mathf.Cos(theta);
            float sinT = Mathf.Sin(theta);
            float lineWidth = Mathf.Max(1f, size * 0.07f);
            Vector2[] unit =
            {
                new Vector2(0f, -0.5f),
                new Vector2(0.43f, -0.25f),
                new Vector2(0.43f, 0.25f),
                new Vector2(0f, 0.5f),
                new Vector2(-0.43f, 0.25f),
                new Vector2(-0.43f, -0.25f),
            };
            List<Vector2> outer = HexPoints(unit, cx, cy, size * scale, cosT, sinT);
            parts.Add(AetherMeshBuilder.BuildPolyline(outer, ink, lineWidth, 0.9f));
            List<Vector2> inner = HexPoints(unit, cx, cy, size * scale * 0.55f, cosT, sinT);
            parts.Add(AetherMeshBuilder.BuildPolyline(inner, ink, Mathf.Max(1f, lineWidth * 0.8f), 0.45f));
            for (int i = 0; i < unit.Length; i += 2)
            {
                Vector2 vertex = outer[i];
                List<Vector2> spoke = new List<Vector2>(2);
                spoke.Add(new Vector2(cx, cy));
                spoke.Add(vertex);
                parts.Add(AetherMeshBuilder.BuildPolyline(spoke, ink, Mathf.Max(1f, lineWidth * 0.6f), 0.55f));
            }
        }

        private static List<Vector2> HexPoints(Vector2[] unit, float cx, float cy, float radiusScale, float cosT, float sinT)
        {
            List<Vector2> points = new List<Vector2>(unit.Length + 1);
            for (int i = 0; i < unit.Length; i++)
            {
                float px = unit[i].x * radiusScale;
                float py = unit[i].y * radiusScale;
                points.Add(new Vector2(cx + px * cosT - py * sinT, cy + px * sinT + py * cosT));
            }
            points.Add(points[0]);
            return points;
        }

        private void BuildFold(
            List<AetherMeshData> parts,
            float cx,
            float cy,
            float size,
            float angle,
            float progress,
            Color ink)
        {
            float fold = Mathf.Sin(Mathf.PI * progress);
            float panelOpacity = 1f - 0.5f * fold;
            float proj = Mathf.Abs(Mathf.Cos(150f * Mathf.Deg2Rad * fold));
            if (proj < 0.08f)
            {
                proj = 0.08f;
            }
            float halfW = size * 0.5f * proj;
            float radius = ComputeFoldRadius(size);
            float top = cy - size * 0.5f;
            float bottom = cy + size * 0.5f;
            float left = cx - halfW;
            float right = cx + halfW;
            float lineWidth = Mathf.Max(1f, size * 0.07f);
            float theta = angle * Mathf.Deg2Rad;
            float cosT = Mathf.Cos(theta);
            float sinT = Mathf.Sin(theta);

            List<Vector2> leftPanel = RoundedRectPoints(left, top, cx, bottom, radius, 0f, 0f, radius, 6);
            RotatePoints(leftPanel, cx, cy, cosT, sinT);
            parts.Add(AetherMeshBuilder.BuildPolyline(leftPanel, ink, lineWidth, panelOpacity * 0.95f));

            List<Vector2> rightPanel = RoundedRectPoints(cx, top, right, bottom, 0f, radius, radius, 0f, 6);
            RotatePoints(rightPanel, cx, cy, cosT, sinT);
            parts.Add(AetherMeshBuilder.BuildPolyline(rightPanel, ink, lineWidth, panelOpacity * 0.62f));
        }

        private static void BuildEcho(
            List<AetherMeshData> parts,
            float cx,
            float cy,
            float size,
            float stroke,
            float angle,
            float progress,
            Color ink)
        {
            float outer = size * 0.5f - stroke * 0.5f;
            if (outer <= 0.01f)
            {
                return;
            }
            float pulse = Mathf.Sin(Mathf.PI * progress);
            float coreScale = 0.86f + 0.14f * pulse;
            float coreOpacity = 0.9f - 0.4f * pulse;
            parts.Add(AetherMeshBuilder.BuildPolyline(
                ArcPoints(cx, cy, outer * coreScale, angle, 300f, 36),
                ink,
                Mathf.Max(0.5f, stroke * coreScale),
                coreOpacity));
            for (int i = 0; i < 2; i++)
            {
                float phase = (progress + 0.5f * i) % 1f;
                if (phase < 0f)
                {
                    phase += 1f;
                }
                if (phase >= 0.7f)
                {
                    continue;
                }
                float t = phase / 0.7f;
                float scale = 0.32f + 0.68f * t;
                float opacity = 0.9f * (1f - t);
                parts.Add(AetherMeshBuilder.BuildPolyline(
                    RingPoints(cx, cy, outer * scale, 40),
                    ink,
                    Mathf.Max(0.5f, stroke * scale),
                    opacity));
            }
        }

        private float ComputeFoldRadius(float size)
        {
            int micro = ResolveRadius(AetherRadiusShape.Micro);
            return size * 0.12f * (micro / (float)AetherTokens.RadiusSm);
        }

        private static List<Vector2> ArcPoints(float cx, float cy, float radius, float startDeg, float spanDeg, int segments)
        {
            if (segments < 1)
            {
                segments = 1;
            }
            List<Vector2> points = new List<Vector2>(segments + 1);
            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                float deg = startDeg + spanDeg * t;
                float rad = deg * Mathf.Deg2Rad;
                points.Add(new Vector2(cx + radius * Mathf.Sin(rad), cy - radius * Mathf.Cos(rad)));
            }
            return points;
        }

        private static List<Vector2> RingPoints(float cx, float cy, float radius, int segments)
        {
            List<Vector2> points = ArcPoints(cx, cy, radius, 0f, 360f, segments);
            if (points.Count > 1)
            {
                points[points.Count - 1] = points[0];
            }
            return points;
        }

        private static List<Vector2> RoundedRectPoints(
            float x0,
            float y0,
            float x1,
            float y1,
            float rTL,
            float rTR,
            float rBR,
            float rBL,
            int steps)
        {
            if (steps < 1)
            {
                steps = 1;
            }
            List<Vector2> points = new List<Vector2>();
            AddCorner(points, x0 + rTL, y0 + rTL, rTL, 180f, steps);
            AddCorner(points, x1 - rTR, y0 + rTR, rTR, 270f, steps);
            AddCorner(points, x1 - rBR, y1 - rBR, rBR, 0f, steps);
            AddCorner(points, x0 + rBL, y1 - rBL, rBL, 90f, steps);
            if (points.Count > 0)
            {
                points.Add(points[0]);
            }
            return points;
        }

        private static void AddCorner(List<Vector2> points, float cx, float cy, float radius, float startDeg, int steps)
        {
            if (radius <= 0f)
            {
                points.Add(new Vector2(cx, cy));
                return;
            }
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float rad = (startDeg + 90f * t) * Mathf.Deg2Rad;
                points.Add(new Vector2(cx + radius * Mathf.Cos(rad), cy + radius * Mathf.Sin(rad)));
            }
        }

        private static void RotatePoints(List<Vector2> points, float cx, float cy, float cosT, float sinT)
        {
            for (int i = 0; i < points.Count; i++)
            {
                float dx = points[i].x - cx;
                float dy = points[i].y - cy;
                points[i] = new Vector2(cx + dx * cosT - dy * sinT, cy + dx * sinT + dy * cosT);
            }
        }

        private static AetherMeshData DotMesh(Vector2 center, float radius, Color ink, float alpha)
        {
            if (radius <= 0f)
            {
                return AetherMeshData.Empty();
            }
            List<Vector2> points = RingPoints(center.x, center.y, radius * 0.5f, 16);
            return AetherMeshBuilder.BuildPolyline(points, ink, radius, alpha);
        }

        private static AetherMeshData Merge(List<AetherMeshData> parts)
        {
            List<Vertex> vertices = new List<Vertex>();
            List<ushort> indices = new List<ushort>();
            for (int p = 0; p < parts.Count; p++)
            {
                AetherMeshData part = parts[p];
                if (part.IsEmpty)
                {
                    continue;
                }
                int offset = vertices.Count;
                if (offset + part.Vertices.Length > 65535)
                {
                    break;
                }
                for (int i = 0; i < part.Vertices.Length; i++)
                {
                    vertices.Add(part.Vertices[i]);
                }
                for (int i = 0; i < part.Indices.Length; i++)
                {
                    indices.Add((ushort)(part.Indices[i] + offset));
                }
            }
            AetherMeshData data = new AetherMeshData();
            data.Vertices = vertices.ToArray();
            data.Indices = indices.ToArray();
            return data;
        }

        private void OnGenerateVisualContent(MeshGenerationContext context)
        {
            Rect rect = contentRect;
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return;
            }
            AetherMeshBuilder.Apply(context, BuildMesh(rect));
        }

        private void UpdateAccessible()
        {
            AccessibleRole = "progressbar";
            SetAccessibleText("Loading", "Aether " + AetherSpinnerVariants.Key(EffectiveVariant) + " spinner");
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            int size = EffectiveSize;
            style.width = size;
            style.height = size;
            style.minWidth = size;
            style.minHeight = size;
            ClearRootSurface();
            AetherStyle.SetBorderless(this);
            style.backgroundColor = Color.clear;
            InkColor = HighContrast ? ResolveColor(AetherColorRole.Text) : ResolveColor(AetherColorRole.Primary);
            InkAlpha = ResolvedSurface.ActionOpacity;
            FoldCornerRadiusPx = ComputeFoldRadius(size);
            AetherStyle.ApplyTransitions(this, TransitionDurationMs);
            MarkDirtyRepaint();
        }
    }
}
