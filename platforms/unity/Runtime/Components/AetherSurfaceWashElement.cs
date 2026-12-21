// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Absolute, non-picking backdrop layer that paints the frosted 115-degree tint wash and
    /// top-left highlight with a generateVisualContent mesh. It sits above the element's fill
    /// and below its content children, so it never affects child layout or interaction.
    /// </summary>
    public sealed class AetherSurfaceWashElement : VisualElement
    {
        private bool _active;
        private bool _generatorAttached;
        private int _radiusPx;
        private Color _tint;
        private Color _pair;
        private Color _highlight;
        private float _washStart;
        private float _washMiddle;
        private float _washEnd;
        private float _highlightOpacity;

        public bool WashEnabled
        {
            get { return _active; }
        }

        public bool HasMeshGenerator
        {
            get { return _generatorAttached; }
        }

        public int RadiusPx
        {
            get { return _radiusPx; }
        }

        public Color TintColor
        {
            get { return _tint; }
        }

        public Color PairColor
        {
            get { return _pair; }
        }

        public Color HighlightColor
        {
            get { return _highlight; }
        }

        public float WashStartOpacity
        {
            get { return _washStart; }
        }

        public float WashMiddleOpacity
        {
            get { return _washMiddle; }
        }

        public float WashEndOpacity
        {
            get { return _washEnd; }
        }

        public float HighlightOpacity
        {
            get { return _highlightOpacity; }
        }

        public AetherSurfaceWashElement()
        {
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.left = 0;
            style.top = 0;
            style.right = 0;
            style.bottom = 0;
            style.display = DisplayStyle.None;
            generateVisualContent += OnGenerateVisualContent;
            _generatorAttached = true;
        }

        public void Configure(
            int radiusPx,
            Color tint,
            Color pair,
            float washStart,
            float washMiddle,
            float washEnd,
            Color highlight,
            float highlightOpacity)
        {
            _radiusPx = Mathf.Max(0, radiusPx);
            _tint = tint;
            _pair = pair;
            _washStart = washStart;
            _washMiddle = washMiddle;
            _washEnd = washEnd;
            _highlight = highlight;
            _highlightOpacity = highlightOpacity;
            MarkDirtyRepaint();
        }

        public void SetActive(bool active)
        {
            _active = active;
            style.display = active ? DisplayStyle.Flex : DisplayStyle.None;
            if (active)
            {
                MarkDirtyRepaint();
            }
        }

        public AetherMeshData BuildMesh(Rect rect)
        {
            return AetherMeshBuilder.BuildSurfaceWash(
                rect,
                _radiusPx,
                _tint,
                _pair,
                _washStart,
                _washMiddle,
                _washEnd,
                _highlight,
                _highlightOpacity);
        }

        private void OnGenerateVisualContent(MeshGenerationContext context)
        {
            if (!_active)
            {
                return;
            }
            Rect rect = contentRect;
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return;
            }
            AetherMeshBuilder.Apply(context, BuildMesh(rect));
        }
    }
}
