// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>Raw UI Toolkit mesh data generated for Aether focus highlights and surface washes.</summary>
    public struct AetherMeshData
    {
        public Vertex[] Vertices;
        public ushort[] Indices;

        public bool IsEmpty
        {
            get { return Vertices == null || Vertices.Length == 0 || Indices == null || Indices.Length == 0; }
        }

        public int VertexCount
        {
            get { return Vertices != null ? Vertices.Length : 0; }
        }

        public int IndexCount
        {
            get { return Indices != null ? Indices.Length : 0; }
        }

        public static AetherMeshData Empty()
        {
            AetherMeshData data = new AetherMeshData();
            data.Vertices = new Vertex[0];
            data.Indices = new ushort[0];
            return data;
        }
    }

    /// <summary>
    /// Builds the 2px bottom-left L focus highlight (left edge lower half + bottom edge left half,
    /// fading toward both edge midpoints), the high-contrast solid outline fallback, and the
    /// frosted 115-degree tint wash + top-left highlight mesh clipped to a rounded rectangle.
    /// </summary>
    public static class AetherMeshBuilder
    {
        private sealed class Accumulator
        {
            private readonly List<Vertex> _vertices = new List<Vertex>();
            private readonly List<ushort> _indices = new List<ushort>();

            public bool HasGeometry
            {
                get { return _vertices.Count > 0 && _indices.Count > 0; }
            }

            private static Vertex MakeVertex(Vector2 position, Color color)
            {
                Vertex vertex = new Vertex();
                vertex.position = new Vector3(position.x, position.y, Vertex.nearZ);
                vertex.tint = AetherColor.ToColor32(color);
                vertex.uv = Vector2.zero;
                return vertex;
            }

            public void AddTriangle(Vector2 p0, Color c0, Vector2 p1, Color c1, Vector2 p2, Color c2)
            {
                if (_vertices.Count + 3 > 65535)
                {
                    return;
                }
                int b = _vertices.Count;
                _vertices.Add(MakeVertex(p0, c0));
                _vertices.Add(MakeVertex(p1, c1));
                _vertices.Add(MakeVertex(p2, c2));
                _indices.Add((ushort)b);
                _indices.Add((ushort)(b + 1));
                _indices.Add((ushort)(b + 2));
            }

            public void AddQuad(Vector2 p0, Color c0, Vector2 p1, Color c1, Vector2 p2, Color c2, Vector2 p3, Color c3)
            {
                if (_vertices.Count + 4 > 65535)
                {
                    return;
                }
                int b = _vertices.Count;
                _vertices.Add(MakeVertex(p0, c0));
                _vertices.Add(MakeVertex(p1, c1));
                _vertices.Add(MakeVertex(p2, c2));
                _vertices.Add(MakeVertex(p3, c3));
                _indices.Add((ushort)b);
                _indices.Add((ushort)(b + 1));
                _indices.Add((ushort)(b + 2));
                _indices.Add((ushort)(b + 2));
                _indices.Add((ushort)(b + 3));
                _indices.Add((ushort)b);
            }

            public AetherMeshData ToMesh()
            {
                AetherMeshData data = new AetherMeshData();
                data.Vertices = _vertices.ToArray();
                data.Indices = _indices.ToArray();
                return data;
            }
        }

        public static void Apply(MeshGenerationContext context, AetherMeshData mesh)
        {
            if (mesh.IsEmpty)
            {
                return;
            }
            MeshWriteData writer = context.Allocate(mesh.Vertices.Length, mesh.Indices.Length);
            writer.SetAllVertices(mesh.Vertices);
            writer.SetAllIndices(mesh.Indices);
        }

        /// <summary>
        /// Builds the focus highlight mesh. High contrast draws a solid rounded outline;
        /// otherwise a bottom-left L with fading alpha at both midpoints.
        /// </summary>
        public static AetherMeshData BuildFocusHighlight(
            Rect rect,
            float radius,
            Color accent,
            bool highContrast,
            Color highContrastColor)
        {
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return AetherMeshData.Empty();
            }
            if (highContrast)
            {
                return BuildOutline(rect, radius, highContrastColor, AetherStyle.HighContrastStrokeWidth);
            }
            return BuildBottomLeftHighlight(rect, radius, accent, AetherStyle.FocusStrokeWidth);
        }

        private static AetherMeshData BuildBottomLeftHighlight(Rect rect, float radius, Color accent, float strokeWidth)
        {
            float x = rect.x;
            float y = rect.y;
            float w = rect.width;
            float h = rect.height;
            float maxY = y + h;
            float r = Mathf.Clamp(radius, 0f, Mathf.Min(w, h) * 0.5f);
            float leftMidY = y + h * 0.5f;
            float bottomMidX = x + w * 0.5f;

            List<Vector2> left = new List<Vector2>();
            List<Vector2> bottom = new List<Vector2>();

            if (r > 1e-4f)
            {
                Vector2 arcStart = new Vector2(x, maxY - r);
                left.Add(new Vector2(x, leftMidY));
                if (arcStart.y > leftMidY + 1e-4f)
                {
                    left.Add(arcStart);
                }
                int steps = Mathf.Max(4, Mathf.CeilToInt(r * 0.5f));
                Vector2 center = new Vector2(x + r, maxY - r);
                for (int i = 1; i <= steps; i++)
                {
                    float theta = Mathf.PI - (i / (float)steps) * (Mathf.PI * 0.25f);
                    left.Add(center + new Vector2(Mathf.Cos(theta), Mathf.Sin(theta)) * r);
                }

                Vector2 peak = left[left.Count - 1];
                bottom.Add(peak);
                for (int i = 1; i <= steps; i++)
                {
                    float theta = 0.75f * Mathf.PI - (i / (float)steps) * (Mathf.PI * 0.25f);
                    bottom.Add(center + new Vector2(Mathf.Cos(theta), Mathf.Sin(theta)) * r);
                }
                Vector2 arcEnd = bottom[bottom.Count - 1];
                if (bottomMidX > arcEnd.x + 1e-4f)
                {
                    bottom.Add(new Vector2(bottomMidX, maxY));
                }
            }
            else
            {
                left.Add(new Vector2(x, leftMidY));
                left.Add(new Vector2(x, maxY));
                bottom.Add(new Vector2(x, maxY));
                if (bottomMidX > x + 1e-4f)
                {
                    bottom.Add(new Vector2(bottomMidX, maxY));
                }
            }

            float leftLength = PolylineLength(left);
            float bottomLength = PolylineLength(bottom);
            Color solid = accent.a < 0.999f
                ? accent
                : AetherColor.WithAlpha(accent, AetherStyle.FocusHighlightAlpha);

            Accumulator accumulator = new Accumulator();
            Color clear = new Color(solid.r, solid.g, solid.b, 0f);

            float acc = 0f;
            for (int i = 0; i < left.Count - 1; i++)
            {
                acc += Vector2.Distance(left[i], left[i + 1]);
                float a0 = leftLength > 1e-5f ? Mathf.Clamp01((acc - Vector2.Distance(left[i], left[i + 1])) / leftLength) : 0f;
                float a1 = leftLength > 1e-5f ? Mathf.Clamp01(acc / leftLength) : 1f;
                StrokeSegment(accumulator, left[i], left[i + 1], solid, a0, a1, strokeWidth);
            }

            acc = 0f;
            for (int i = 0; i < bottom.Count - 1; i++)
            {
                float segment = Vector2.Distance(bottom[i], bottom[i + 1]);
                acc += segment;
                float a0 = bottomLength > 1e-5f ? Mathf.Clamp01(1f - (acc - segment) / bottomLength) : 1f;
                float a1 = bottomLength > 1e-5f ? Mathf.Clamp01(1f - acc / bottomLength) : 0f;
                StrokeSegment(accumulator, bottom[i], bottom[i + 1], solid, a0, a1, strokeWidth);
            }

            if (!accumulator.HasGeometry)
            {
                return AetherMeshData.Empty();
            }
            return accumulator.ToMesh();
        }

        private static AetherMeshData BuildOutline(Rect rect, float radius, Color color, float strokeWidth)
        {
            List<Vector2> points = new List<Vector2>();
            float r = Mathf.Clamp(radius, 0f, Mathf.Min(rect.width, rect.height) * 0.5f);
            AddRoundedRectPerimeter(points, rect, r);
            if (points.Count < 2)
            {
                return AetherMeshData.Empty();
            }
            Accumulator accumulator = new Accumulator();
            Color solid = color;
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i];
                Vector2 b = points[(i + 1) % points.Count];
                StrokeSegment(accumulator, a, b, solid, 1f, 1f, strokeWidth);
            }
            return accumulator.HasGeometry ? accumulator.ToMesh() : AetherMeshData.Empty();
        }

        /// <summary>
        /// Builds the frosted surface wash mesh: 115-degree mist/peach gradient plus a top-left
        /// highlight fading toward 56% of the bounds, clipped to the rounded rectangle polygon.
        /// </summary>
        public static AetherMeshData BuildSurfaceWash(
            Rect rect,
            float radius,
            Color tint,
            Color pair,
            float washStart,
            float washMiddle,
            float washEnd,
            Color highlight,
            float highlightOpacity)
        {
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return AetherMeshData.Empty();
            }
            if (washStart <= 0f && washMiddle <= 0f && washEnd <= 0f && highlightOpacity <= 0f)
            {
                return AetherMeshData.Empty();
            }

            List<Vector2> points = new List<Vector2>();
            float r = Mathf.Clamp(radius, 0f, Mathf.Min(rect.width, rect.height) * 0.5f);
            AddRoundedRectPerimeter(points, rect, r);
            if (points.Count < 3)
            {
                return AetherMeshData.Empty();
            }

            Vector2 center = new Vector2(rect.x + rect.width * 0.5f, rect.y + rect.height * 0.5f);
            Color centerColor = SurfaceWashColor(
                center, rect, tint, pair, washStart, washMiddle, washEnd, highlight, highlightOpacity);

            Accumulator accumulator = new Accumulator();
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i];
                Vector2 b = points[(i + 1) % points.Count];
                Color ca = SurfaceWashColor(
                    a, rect, tint, pair, washStart, washMiddle, washEnd, highlight, highlightOpacity);
                Color cb = SurfaceWashColor(
                    b, rect, tint, pair, washStart, washMiddle, washEnd, highlight, highlightOpacity);
                accumulator.AddTriangle(center, centerColor, a, ca, b, cb);
            }
            return accumulator.HasGeometry ? accumulator.ToMesh() : AetherMeshData.Empty();
        }

        public static Color SurfaceWashColor(
            Vector2 point,
            Rect rect,
            Color tint,
            Color pair,
            float washStart,
            float washMiddle,
            float washEnd,
            Color highlight,
            float highlightOpacity)
        {
            float w = rect.width;
            float h = rect.height;
            float x = point.x - rect.x;
            float y = point.y - rect.y;

            Color start = AetherColor.WithAlpha(pair, washStart);
            Color middle = AetherColor.WithAlpha(tint, washMiddle);
            Color end = AetherColor.WithAlpha(tint, washEnd);

            float angle = 115f * Mathf.Deg2Rad;
            float dx = Mathf.Sin(angle);
            float dy = -Mathf.Cos(angle);
            float halfLen = (Mathf.Abs(w * dx) + Mathf.Abs(h * dy)) * 0.5f;
            float washT = 0.5f;
            if (halfLen > 1e-5f)
            {
                washT = Mathf.Clamp01(0.5f + ((x - w * 0.5f) * dx + (y - h * 0.5f) * dy) / (2f * halfLen));
            }
            Color wash = washT < 0.5f
                ? AetherColor.Mix(start, middle, washT * 2f)
                : AetherColor.Mix(middle, end, (washT - 0.5f) * 2f);

            float ex = w * AetherTokens.HighlightEnd;
            float ey = h * AetherTokens.HighlightEnd;
            float len2 = ex * ex + ey * ey;
            float hlT = len2 > 1e-5f ? Mathf.Clamp01((x * ex + y * ey) / len2) : 1f;
            float hlAlpha = Mathf.Clamp01(highlightOpacity) * (1f - hlT);
            if (hlAlpha <= 0f)
            {
                return wash;
            }
            Color hl = AetherColor.WithAlpha(highlight, hlAlpha);
            return AetherColor.Over(hl, wash);
        }

        /// <summary>Builds a flat stroke along an open polyline (check marks, chevrons).</summary>
        public static AetherMeshData BuildPolyline(IList<Vector2> points, Color color, float width, float alpha = 1f)
        {
            if (points == null || points.Count < 2)
            {
                return AetherMeshData.Empty();
            }
            Accumulator accumulator = new Accumulator();
            Color solid = new Color(color.r, color.g, color.b, color.a * Mathf.Clamp01(alpha));
            for (int i = 0; i < points.Count - 1; i++)
            {
                StrokeSegment(accumulator, points[i], points[i + 1], solid, 1f, 1f, width);
            }
            return accumulator.HasGeometry ? accumulator.ToMesh() : AetherMeshData.Empty();
        }

        public static void AddRoundedRectPerimeter(List<Vector2> points, Rect rect, float radius)
        {
            if (points == null)
            {
                return;
            }
            float x = rect.x;
            float y = rect.y;
            float w = rect.width;
            float h = rect.height;
            float r = Mathf.Clamp(radius, 0f, Mathf.Min(w, h) * 0.5f);
            if (r <= 1e-4f)
            {
                points.Add(new Vector2(x, y));
                points.Add(new Vector2(x + w, y));
                points.Add(new Vector2(x + w, y + h));
                points.Add(new Vector2(x, y + h));
                return;
            }
            int steps = Mathf.Max(3, Mathf.CeilToInt(r * 0.5f));
            AddArc(points, new Vector2(x + r, y + r), r, Mathf.PI, Mathf.PI * 1.5f, steps);
            AddArc(points, new Vector2(x + w - r, y + r), r, Mathf.PI * 1.5f, Mathf.PI * 2f, steps);
            AddArc(points, new Vector2(x + w - r, y + h - r), r, 0f, Mathf.PI * 0.5f, steps);
            AddArc(points, new Vector2(x + r, y + h - r), r, Mathf.PI * 0.5f, Mathf.PI, steps);
        }

        private static void AddArc(List<Vector2> points, Vector2 center, float radius, float start, float end, int steps)
        {
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float theta = Mathf.Lerp(start, end, t);
                points.Add(center + new Vector2(Mathf.Cos(theta), Mathf.Sin(theta)) * radius);
            }
        }

        private static float PolylineLength(List<Vector2> points)
        {
            float total = 0f;
            for (int i = 0; i < points.Count - 1; i++)
            {
                total += Vector2.Distance(points[i], points[i + 1]);
            }
            return total;
        }

        private static void StrokeSegment(
            Accumulator accumulator,
            Vector2 a,
            Vector2 b,
            Color solid,
            float alphaA,
            float alphaB,
            float width)
        {
            Vector2 delta = b - a;
            float length = delta.magnitude;
            if (length < 1e-5f)
            {
                return;
            }
            Vector2 normal = new Vector2(-delta.y, delta.x) / length * (width * 0.5f);
            Color ca = new Color(solid.r, solid.g, solid.b, Mathf.Clamp01(solid.a * alphaA));
            Color cb = new Color(solid.r, solid.g, solid.b, Mathf.Clamp01(solid.a * alphaB));
            accumulator.AddQuad(a - normal, ca, a + normal, ca, b + normal, cb, b - normal, cb);
        }
    }
}
