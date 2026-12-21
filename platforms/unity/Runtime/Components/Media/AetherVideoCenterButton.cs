// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Large circular centre play/replay button over the video stage. It follows the Aether
    /// primary fill, press scale, 0.55 disabled opacity and outside bottom-left L focus
    /// highlight (adaptive to fill luminance; high contrast draws the 3px outline). Pointer
    /// and Space/Enter activate it; the play triangle / replay arc is drawn as generated
    /// geometry because UI Toolkit has no icon font.
    /// </summary>
    public sealed class AetherVideoCenterButton : AetherElement
    {
        public const int ButtonSize = 64;
        public const float IconScale = 0.44f;
        public const float ReplayStrokeWidth = 3f;

        private readonly AetherFocusRingElement _focusRing;
        private bool _replayFace;
        private bool _hovered;
        private bool _pressed;
        private bool _pointerDown;
        private bool _keyboardFocus;
        private bool _showFocusRing;

        public AetherVideoCenterButton(AetherTheme theme = null)
            : base(theme)
        {
            focusable = true;
            tabIndex = 0;
            style.width = ButtonSize;
            style.height = ButtonSize;
            style.minWidth = ButtonSize;
            style.minHeight = ButtonSize;
            style.maxWidth = ButtonSize;
            style.maxHeight = ButtonSize;
            style.flexShrink = 0;
            style.position = Position.Relative;

            generateVisualContent += OnGenerateVisualContent;
            _focusRing = CreateFocusRing(AetherFocusPlacement.Outside);
            InstallEvents();
            UpdateAccessible();
            RefreshStyle();
        }

        public event Action<AetherVideoCenterButton> Clicked;

        public bool IsReplayFace
        {
            get { return _replayFace; }
        }

        public bool IsHovered
        {
            get { return _hovered; }
        }

        public bool IsPressed
        {
            get { return _pressed; }
        }

        public bool IsFocusRingVisible
        {
            get { return _showFocusRing || _keyboardFocus; }
        }

        public AetherFocusRingElement FocusRing
        {
            get { return _focusRing; }
        }

        public Color FillColor { get; private set; }
        public Color IconColor { get; private set; }
        public Color FocusAccent { get; private set; }
        public int EffectiveRadiusPx { get; private set; }

        public void SetReplayFace(bool replay)
        {
            if (_replayFace == replay)
            {
                return;
            }
            _replayFace = replay;
            UpdateAccessible();
            MarkDirtyRepaint();
        }

        public void SetShowFocusRing(bool show)
        {
            _showFocusRing = show;
            RefreshStyle();
        }

        public void SetHovered(bool hovered)
        {
            _hovered = hovered && enabledSelf;
            RefreshStyle();
        }

        public void SetPressed(bool pressed)
        {
            _pressed = pressed && enabledSelf;
            RefreshStyle();
        }

        public void PerformClick()
        {
            if (!enabledSelf)
            {
                return;
            }
            if (Clicked != null)
            {
                Clicked(this);
            }
        }

        public AetherMeshData BuildIconMesh(Rect rect)
        {
            AetherMeshAccumulator accumulator = new AetherMeshAccumulator();
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return AetherMeshData.Empty();
            }
            float cx = rect.x + rect.width * 0.5f;
            float cy = rect.y + rect.height * 0.5f;
            float icon = Mathf.Min(rect.width, rect.height) * IconScale;
            if (_replayFace)
            {
                float radius = icon * 0.95f;
                float start = -50f;
                float sweep = 290f;
                int segments = 24;
                List<Vector2> points = new List<Vector2>(segments + 1);
                for (int i = 0; i <= segments; i++)
                {
                    float angle = (start + sweep * i / segments) * Mathf.Deg2Rad;
                    points.Add(new Vector2(cx + Mathf.Cos(angle) * radius, cy + Mathf.Sin(angle) * radius));
                }
                accumulator.AddPolyline(points, ReplayStrokeWidth, IconColor);
                Vector2 tip = points[points.Count - 1];
                float endAngle = (start + sweep) * Mathf.Deg2Rad;
                Vector2 tangent = new Vector2(-Mathf.Sin(endAngle), Mathf.Cos(endAngle));
                if (tangent.sqrMagnitude < 1e-5f)
                {
                    tangent = Vector2.right;
                }
                tangent.Normalize();
                Vector2 left = tip - tangent * (icon * 0.62f) - new Vector2(0f, icon * 0.34f);
                Vector2 right = tip - tangent * (icon * 0.62f) + new Vector2(0f, icon * 0.34f);
                accumulator.AddTriangle(tip, IconColor, left, IconColor, right, IconColor);
            }
            else
            {
                float halfHeight = icon * 0.86f;
                float halfWidth = icon * 0.78f;
                Vector2 top = new Vector2(cx - halfWidth * 0.55f, cy - halfHeight);
                Vector2 middle = new Vector2(cx + halfWidth * 1.05f, cy);
                Vector2 bottom = new Vector2(cx - halfWidth * 0.55f, cy + halfHeight);
                accumulator.AddTriangle(top, IconColor, middle, IconColor, bottom, IconColor);
            }
            return accumulator.ToMesh();
        }

        protected override void ClearInteractionState()
        {
            _hovered = false;
            _pressed = false;
            _pointerDown = false;
            _keyboardFocus = false;
            _showFocusRing = false;
        }

        private void InstallEvents()
        {
            RegisterCallback<PointerEnterEvent>(evt =>
            {
                if (enabledSelf)
                {
                    _hovered = true;
                    RefreshStyle();
                }
            });
            RegisterCallback<PointerLeaveEvent>(evt =>
            {
                _hovered = false;
                if (!_pointerDown && _pressed)
                {
                    _pressed = false;
                }
                RefreshStyle();
            });
            RegisterCallback<PointerDownEvent>(evt =>
            {
                if (!enabledSelf || evt.button != 0)
                {
                    return;
                }
                _pointerDown = true;
                _keyboardFocus = false;
                if (panel != null)
                {
                    Focus();
                }
                _pressed = true;
                RefreshStyle();
            });
            RegisterCallback<PointerUpEvent>(evt =>
            {
                if (evt.button != 0)
                {
                    return;
                }
                _pointerDown = false;
                if (_pressed)
                {
                    _pressed = false;
                    RefreshStyle();
                }
            });
            RegisterCallback<PointerCancelEvent>(evt =>
            {
                _pointerDown = false;
                if (_pressed)
                {
                    _pressed = false;
                    RefreshStyle();
                }
            });
            RegisterCallback<ClickEvent>(evt =>
            {
                if (enabledSelf)
                {
                    PerformClick();
                }
            });
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (!enabledSelf)
                {
                    return;
                }
                if (evt.keyCode == KeyCode.Space || evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                {
                    if (!_pressed)
                    {
                        _pressed = true;
                        RefreshStyle();
                    }
                    evt.StopPropagation();
                }
            });
            RegisterCallback<KeyUpEvent>(evt =>
            {
                if (!enabledSelf)
                {
                    return;
                }
                if (evt.keyCode == KeyCode.Space || evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                {
                    bool activate = _pressed;
                    if (_pressed)
                    {
                        _pressed = false;
                        RefreshStyle();
                    }
                    if (activate)
                    {
                        PerformClick();
                    }
                    evt.StopPropagation();
                }
            });
            RegisterCallback<FocusInEvent>(evt =>
            {
                if (!_pointerDown)
                {
                    _keyboardFocus = true;
                    RefreshStyle();
                }
            });
            RegisterCallback<FocusOutEvent>(evt =>
            {
                _keyboardFocus = false;
                RefreshStyle();
            });
        }

        private void UpdateAccessible()
        {
            string label = _replayFace ? AetherVideoMessages.Replay : AetherVideoMessages.Play;
            SetAccessibleText(label, "Aether video " + (_replayFace ? "replay" : "play") + " button");
        }

        private void OnGenerateVisualContent(MeshGenerationContext context)
        {
            Rect rect = contentRect;
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return;
            }
            AetherMeshAccumulator accumulator = new AetherMeshAccumulator();
            float cx = rect.x + rect.width * 0.5f;
            float cy = rect.y + rect.height * 0.5f;
            float radius = Mathf.Min(rect.width, rect.height) * 0.5f;
            int segments = 40;
            for (int i = 0; i < segments; i++)
            {
                float a0 = (Mathf.PI * 2f * i) / segments;
                float a1 = (Mathf.PI * 2f * (i + 1)) / segments;
                Vector2 center = new Vector2(cx, cy);
                Vector2 p0 = new Vector2(cx + Mathf.Cos(a0) * radius, cy + Mathf.Sin(a0) * radius);
                Vector2 p1 = new Vector2(cx + Mathf.Cos(a1) * radius, cy + Mathf.Sin(a1) * radius);
                accumulator.AddTriangle(center, FillColor, p0, FillColor, p1, FillColor);
            }
            AetherMeshData circle = accumulator.ToMesh();
            AetherMeshBuilder.Apply(context, circle);
            AetherMeshData icon = BuildIconMesh(rect);
            AetherMeshBuilder.Apply(context, icon);
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            EffectiveRadiusPx = ButtonSize / 2;
            AetherStyle.SetRadius(this, EffectiveRadiusPx);
            AetherStyle.SetBorderless(this);

            AetherSurfaceResolution resolution = ResolvedSurface;
            Color primary = ResolveColor(AetherColorRole.Primary);
            Color onPrimary = ResolveColor(AetherColorRole.OnPrimary);
            Color fill = AetherColor.WithAlpha(primary, resolution.ActionOpacity);
            if (_hovered)
            {
                fill = AetherStyle.Over(fill, onPrimary, ThemeMode == AetherThemeMode.Dark ? 0.10f : 0.14f);
            }
            if (_pressed)
            {
                fill = AetherStyle.Over(fill, ThemeMode == AetherThemeMode.Dark ? Color.black : onPrimary, 0.12f);
            }
            FillColor = fill;
            IconColor = onPrimary;
            FocusAccent = AetherFocusHighlight.AdaptiveFillHighlight(primary, onPrimary);

            style.backgroundColor = fill;
            float scale = _pressed ? PressScale : 1f;
            style.scale = new Scale(new Vector2(scale, scale));
            ApplyTransitionsTo(this);

            if (_focusRing != null)
            {
                _focusRing.SetFocus(
                    IsFocusRingVisible && enabledSelf,
                    FocusAccent,
                    HighContrast,
                    ResolveColor(AetherColorRole.Text),
                    EffectiveRadiusPx,
                    ReducedMotion);
            }
            MarkDirtyRepaint();
        }
    }
}
