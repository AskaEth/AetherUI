// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    public enum AetherSkeletonKind
    {
        Text = 0,
        Block = 1,
        Circle = 2,
    }

    public static class AetherSkeletonKinds
    {
        public static readonly string[] Keys = { "text", "block", "circle" };

        public static string Key(AetherSkeletonKind kind)
        {
            int index = (int)kind;
            return index >= 0 && index < Keys.Length ? Keys[index] : "text";
        }

        public static AetherSkeletonKind FromKey(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string folded = key.Trim().ToLowerInvariant();
                for (int i = 0; i < Keys.Length; i++)
                {
                    if (Keys[i] == folded)
                    {
                        return (AetherSkeletonKind)i;
                    }
                }
            }
            return AetherSkeletonKind.Text;
        }
    }

    /// <summary>
    /// Flat loading placeholder in text, block or circle form with a soft fill and a
    /// host-driven 100-degree shimmer sweep (ShimmerProgress 0..1). Under ReducedMotion the
    /// shimmer is omitted and a static flat placeholder remains. Loading elements never read
    /// the container axis; local surface/transparency/radius overrides still apply, and no
    /// solid border is drawn. UI Toolkit limitations: the shimmer is a clipped mesh band
    /// (no CSS gradient/blur), and the shimmer is a host-driven state with no internal timer.
    /// </summary>
    public sealed class AetherSkeleton : AetherElement
    {
        public const int TextWidth = 192;
        public const int TextHeight = 12;
        public const int BlockWidth = 240;
        public const int BlockHeight = 120;
        public const int CircleSize = 40;
        public const int ShimmerDurationMs = 1600;
        public const float ShimmerPeakAlpha = 0.09f;

        private readonly VisualElement _shimmer;
        private AetherSkeletonKind _kind;
        private int _widthOverride;
        private int _heightOverride;
        private float _shimmerProgress;

        public AetherSkeleton(AetherSkeletonKind kind = AetherSkeletonKind.Text, AetherTheme theme = null)
            : base(theme)
        {
            _kind = kind;
            focusable = false;
            pickingMode = PickingMode.Ignore;
            style.flexShrink = 0;
            style.overflow = Overflow.Hidden;

            _shimmer = new VisualElement();
            _shimmer.name = "aether-skeleton-shimmer";
            _shimmer.pickingMode = PickingMode.Ignore;
            _shimmer.style.position = Position.Absolute;
            _shimmer.style.left = 0;
            _shimmer.style.top = 0;
            _shimmer.style.right = 0;
            _shimmer.style.bottom = 0;
            _shimmer.generateVisualContent += OnGenerateShimmer;
            Add(_shimmer);

            UpdateAccessible();
            RefreshStyle();
        }

        public AetherSkeleton(AetherTheme theme)
            : this(AetherSkeletonKind.Text, theme)
        {
        }

        public AetherSkeleton(AetherTheme theme, AetherSkeletonKind kind)
            : this(kind, theme)
        {
        }

        public AetherSkeletonKind Kind
        {
            get { return _kind; }
            set
            {
                _kind = value;
                RefreshStyle();
            }
        }

        public int Width
        {
            get { return _widthOverride; }
            set
            {
                _widthOverride = Mathf.Max(0, value);
                RefreshStyle();
            }
        }

        public int Height
        {
            get { return _heightOverride; }
            set
            {
                _heightOverride = Mathf.Max(0, value);
                RefreshStyle();
            }
        }

        public float ShimmerProgress
        {
            get { return _shimmerProgress; }
            set
            {
                _shimmerProgress = Mathf.Clamp01(value);
                if (_shimmer != null)
                {
                    _shimmer.MarkDirtyRepaint();
                }
            }
        }

        public float EffectiveShimmerProgress
        {
            get { return ReducedMotion ? 0f : Mathf.Clamp01(_shimmerProgress); }
        }

        public bool IsShimmerActive
        {
            get { return !ReducedMotion && enabledSelf; }
        }

        public bool IsBusy
        {
            get { return true; }
        }

        public bool HasMeshGenerator
        {
            get { return _shimmer != null; }
        }

        public string AccessibleRole { get; private set; }
        public VisualElement ShimmerElement
        {
            get { return _shimmer; }
        }
        public int EffectiveWidth { get; private set; }
        public int EffectiveHeight { get; private set; }
        public int EffectiveRadiusPx { get; private set; }
        public Color PlaceholderColor { get; private set; }
        public Color ShimmerColor { get; private set; }
        public int EffectiveTransitionMs
        {
            get { return TransitionDurationMs; }
        }

        public void SetKind(AetherSkeletonKind kind)
        {
            Kind = kind;
        }

        public void SetSize(int width, int height)
        {
            _widthOverride = Mathf.Max(0, width);
            _heightOverride = Mathf.Max(0, height);
            RefreshStyle();
        }

        public void SetShimmerProgress(float progress)
        {
            ShimmerProgress = progress;
        }

        public AetherMeshData BuildShimmerMesh(Rect rect)
        {
            if (ReducedMotion || rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return AetherMeshData.Empty();
            }
            float width = rect.width;
            float height = rect.height;
            float progress = Mathf.Clamp01(_shimmerProgress);
            float bandHalf = width * 0.3f;
            if (bandHalf <= 0.001f)
            {
                return AetherMeshData.Empty();
            }
            float slantMargin = 0.09f * height;
            float travel = width + bandHalf * 2f + slantMargin * 2f;
            float center = progress * travel - bandHalf - slantMargin;
            Color centerColor = AetherColor.WithAlpha(ShimmerColor, ShimmerPeakAlpha * ShimmerColor.a);
            Color edgeColor = AetherColor.WithAlpha(ShimmerColor, 0f);

            Vector2 topLeft = new Vector2(rect.x + center + 0.09f * height - bandHalf, rect.y);
            Vector2 topCenter = new Vector2(rect.x + center + 0.09f * height, rect.y);
            Vector2 topRight = new Vector2(rect.x + center + 0.09f * height + bandHalf, rect.y);
            Vector2 bottomLeft = new Vector2(rect.x + center - 0.09f * height - bandHalf, rect.y + height);
            Vector2 bottomCenter = new Vector2(rect.x + center - 0.09f * height, rect.y + height);
            Vector2 bottomRight = new Vector2(rect.x + center - 0.09f * height + bandHalf, rect.y + height);

            List<Vertex> vertices = new List<Vertex>();
            List<ushort> indices = new List<ushort>();
            int baseIndex = 0;
            AddQuad(vertices, indices, ref baseIndex, topLeft, edgeColor, topCenter, centerColor, bottomCenter, centerColor, bottomLeft, edgeColor);
            AddQuad(vertices, indices, ref baseIndex, topCenter, centerColor, topRight, edgeColor, bottomRight, edgeColor, bottomCenter, centerColor);

            AetherMeshData data = new AetherMeshData();
            data.Vertices = vertices.ToArray();
            data.Indices = indices.ToArray();
            return data;
        }

        private void OnGenerateShimmer(MeshGenerationContext context)
        {
            if (!IsShimmerActive)
            {
                return;
            }
            Rect rect = _shimmer.contentRect;
            AetherMeshBuilder.Apply(context, BuildShimmerMesh(rect));
        }

        private static void AddQuad(
            List<Vertex> vertices,
            List<ushort> indices,
            ref int baseIndex,
            Vector2 p0,
            Color c0,
            Vector2 p1,
            Color c1,
            Vector2 p2,
            Color c2,
            Vector2 p3,
            Color c3)
        {
            if (baseIndex + 4 > 65535)
            {
                return;
            }
            vertices.Add(MakeVertex(p0, c0));
            vertices.Add(MakeVertex(p1, c1));
            vertices.Add(MakeVertex(p2, c2));
            vertices.Add(MakeVertex(p3, c3));
            indices.Add((ushort)baseIndex);
            indices.Add((ushort)(baseIndex + 1));
            indices.Add((ushort)(baseIndex + 2));
            indices.Add((ushort)(baseIndex + 2));
            indices.Add((ushort)(baseIndex + 3));
            indices.Add((ushort)(baseIndex + 0));
            baseIndex += 4;
        }

        private static Vertex MakeVertex(Vector2 position, Color color)
        {
            Vertex vertex = new Vertex();
            vertex.position = new Vector3(position.x, position.y, Vertex.nearZ);
            vertex.tint = AetherColor.ToColor32(color);
            vertex.uv = Vector2.zero;
            return vertex;
        }

        private void UpdateAccessible()
        {
            AccessibleRole = "status";
            SetAccessibleText("Loading", "Loading placeholder");
        }

        private void ComputeEffectiveSize(out int width, out int height)
        {
            AetherSkeletonKind kind = _kind;
            if ((int)kind < 0 || (int)kind > 2)
            {
                kind = AetherSkeletonKind.Text;
            }
            if (kind == AetherSkeletonKind.Circle)
            {
                if (_widthOverride > 0 || _heightOverride > 0)
                {
                    int side = _widthOverride > 0 ? _widthOverride : _heightOverride;
                    width = _widthOverride > 0 ? _widthOverride : side;
                    height = _heightOverride > 0 ? _heightOverride : side;
                    return;
                }
                width = CircleSize;
                height = CircleSize;
                return;
            }
            if (kind == AetherSkeletonKind.Block)
            {
                width = BlockWidth;
                height = BlockHeight;
            }
            else
            {
                width = TextWidth;
                height = TextHeight;
            }
            if (_widthOverride > 0)
            {
                width = _widthOverride;
            }
            if (_heightOverride > 0)
            {
                height = _heightOverride;
            }
            width = Mathf.Max(1, width);
            height = Mathf.Max(1, height);
        }

        private int ResolveSkeletonRadius(AetherSkeletonKind kind, int width, int height)
        {
            if (kind == AetherSkeletonKind.Circle)
            {
                return Mathf.RoundToInt(Mathf.Min(width, height) * 0.5f);
            }
            if (kind == AetherSkeletonKind.Block)
            {
                return ResolveRadius(AetherRadiusShape.Control);
            }
            return ResolveRadius(AetherRadiusShape.Micro);
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            AetherSkeletonKind kind = _kind;
            if ((int)kind < 0 || (int)kind > 2)
            {
                kind = AetherSkeletonKind.Text;
            }

            int width;
            int height;
            ComputeEffectiveSize(out width, out height);
            EffectiveWidth = width;
            EffectiveHeight = height;
            style.width = width;
            style.height = height;

            int radius = ResolveSkeletonRadius(kind, width, height);
            EffectiveRadiusPx = radius;

            AetherSurfaceResolution resolution = ResolvedSurface;
            Color baseColor = ResolveColor(AetherColorRole.Soft);
            Color fill = AetherColor.WithAlpha(baseColor, resolution.SoftOpacity);
            PlaceholderColor = fill;
            ShimmerColor = ResolveColor(AetherColorRole.Text);
            ApplySurfaceVisual(
                fill,
                radius,
                true,
                ResolveColor(AetherColorRole.Mist),
                ResolveColor(AetherColorRole.Peach),
                false);
            ApplyTransitionsTo(this);

            if (_shimmer != null)
            {
                _shimmer.style.display = IsShimmerActive ? DisplayStyle.Flex : DisplayStyle.None;
                _shimmer.MarkDirtyRepaint();
            }
        }
    }
}
