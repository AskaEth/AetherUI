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
    /// Centered empty/error state with a 48px soft icon disc (generated geometric glyph, no SVG),
    /// bold title, wrapped muted description and centered action buttons. Tone colours blend
    /// over the fast transition unless reduced motion is active. The root surface follows
    /// ContainerMode (OFF by default: no background/wash while the icon, copy and actions stay
    /// rendered) with PANEL radius. No border and no inner shadow.
    /// </summary>
    public sealed class AetherEmptyState : AetherElement
    {
        public const int IconSize = 48;
        public const int IconGlyphSize = 24;
        public const int DescriptionMaxWidth = 576;
        public const int ActionsGap = 8;
        public const int ActionsExtraTop = 6;

        private readonly VisualElement _iconDisc;
        private readonly Label _titleLabel;
        private readonly Label _descriptionLabel;
        private readonly VisualElement _actionsRow;
        private readonly List<AetherButton> _actions = new List<AetherButton>();
        private AetherEmptyStateIcon _icon = AetherEmptyStateIcon.Prism;
        private AetherStatusTone _tone = AetherStatusTone.Neutral;
        private AetherStatusTone _previousTone = AetherStatusTone.Neutral;
        private double _toneProgress = 1.0;
        private IVisualElementScheduledItem _toneAnimation;
        private string _title = string.Empty;
        private string _description = string.Empty;

        public AetherEmptyState(AetherTheme theme = null)
            : this(theme, string.Empty, string.Empty, AetherStatusTone.Neutral)
        {
        }

        public AetherEmptyState(AetherTheme theme, string title, string description)
            : this(theme, title, description, AetherStatusTone.Neutral)
        {
        }

        public AetherEmptyState(AetherTheme theme, string title, string description, AetherStatusTone tone)
            : base(theme)
        {
            focusable = false;
            _tone = tone;
            _previousTone = tone;
            _toneProgress = 1.0;
            _title = title ?? string.Empty;
            _description = description ?? string.Empty;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Center;
            style.justifyContent = Justify.Center;
            style.minWidth = 320;

            _iconDisc = new VisualElement();
            _iconDisc.name = "aether-empty-icon";
            _iconDisc.pickingMode = PickingMode.Ignore;
            _iconDisc.style.width = IconSize;
            _iconDisc.style.height = IconSize;
            _iconDisc.style.flexShrink = 0f;
            _iconDisc.generateVisualContent += OnGenerateIconContent;
            Add(_iconDisc);

            _titleLabel = new Label();
            _titleLabel.name = "aether-empty-title";
            _titleLabel.pickingMode = PickingMode.Ignore;
            _titleLabel.style.marginTop = 10;
            _titleLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            Add(_titleLabel);

            _descriptionLabel = new Label();
            _descriptionLabel.name = "aether-empty-description";
            _descriptionLabel.pickingMode = PickingMode.Ignore;
            _descriptionLabel.style.marginTop = 10;
            _descriptionLabel.style.maxWidth = DescriptionMaxWidth;
            _descriptionLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            _descriptionLabel.style.whiteSpace = WhiteSpace.Normal;
            Add(_descriptionLabel);

            _actionsRow = new VisualElement();
            _actionsRow.name = "aether-empty-actions";
            _actionsRow.style.flexDirection = FlexDirection.Row;
            _actionsRow.style.flexWrap = Wrap.Wrap;
            _actionsRow.style.justifyContent = Justify.Center;
            _actionsRow.style.alignItems = Align.Center;
            _actionsRow.style.marginTop = ActionsExtraTop;
            Add(_actionsRow);

            RefreshStyle();
        }

        public event Action<AetherStatusTone> ToneChanged;

        public AetherEmptyStateIcon Icon
        {
            get { return _icon; }
            set
            {
                if (_icon == value)
                {
                    return;
                }
                _icon = value;
                _iconDisc.MarkDirtyRepaint();
            }
        }

        public string Title
        {
            get { return _title; }
            set
            {
                _title = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                _description = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public AetherStatusTone Tone
        {
            get { return _tone; }
            set { SetTone(value); }
        }

        public double ToneProgress
        {
            get { return _toneProgress; }
        }

        public bool IsAnimating
        {
            get { return _toneAnimation != null; }
        }

        public IReadOnlyList<AetherButton> Actions
        {
            get { return _actions; }
        }

        public int ActionCount
        {
            get { return _actions.Count; }
        }

        public int EffectiveRadiusPx
        {
            get { return AppliedRadiusPx; }
        }

        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }

        public Color ContentBackgroundColor { get; private set; }
        public Color IconFillColor { get; private set; }
        public Color IconColor { get; private set; }
        public Color TitleColor { get; private set; }
        public Color DescriptionColor { get; private set; }
        public int IconRadiusPx { get; private set; }

        public VisualElement IconElement
        {
            get { return _iconDisc; }
        }

        public Label TitleElement
        {
            get { return _titleLabel; }
        }

        public Label DescriptionElement
        {
            get { return _descriptionLabel; }
        }

        public VisualElement ActionsRow
        {
            get { return _actionsRow; }
        }

        public AetherButton AddAction(string label, AetherButtonVariant variant = AetherButtonVariant.Secondary)
        {
            AetherButton button = new AetherButton(label, variant, Theme);
            AddAction(button);
            return button;
        }

        public void AddAction(AetherButton button)
        {
            if (button == null || _actions.Contains(button))
            {
                return;
            }
            if (button.Theme != Theme)
            {
                button.SetTheme(Theme);
            }
            _actions.Add(button);
            _actionsRow.Add(button);
            button.SetEnabled(enabledSelf);
            RefreshStyle();
        }

        public bool RemoveAction(AetherButton button)
        {
            if (button == null || !_actions.Remove(button))
            {
                return false;
            }
            _actionsRow.Remove(button);
            RefreshStyle();
            return true;
        }

        public void ClearActions()
        {
            for (int i = 0; i < _actions.Count; i++)
            {
                _actionsRow.Remove(_actions[i]);
            }
            _actions.Clear();
            RefreshStyle();
        }

        public void SetTone(AetherStatusTone tone)
        {
            if (_tone == tone)
            {
                return;
            }
            _previousTone = _tone;
            _tone = tone;
            _toneProgress = 0.0;
            StartToneAnimation();
            RefreshStyle();
            if (ToneChanged != null)
            {
                ToneChanged(_tone);
            }
        }

        public void SetToneImmediate(AetherStatusTone tone)
        {
            CancelToneAnimation();
            _previousTone = tone;
            _tone = tone;
            _toneProgress = 1.0;
            RefreshStyle();
        }

        public void SetToneProgress(double progress)
        {
            CancelToneAnimation();
            _toneProgress = double.IsNaN(progress) ? 1.0 : Math.Max(0.0, Math.Min(1.0, progress));
            RefreshStyle();
        }

        public AetherMeshData BuildIconMesh(Rect rect)
        {
            AetherMeshAccumulator accumulator = new AetherMeshAccumulator();
            AppendIcon(accumulator, rect);
            return accumulator.IsEmpty ? AetherMeshData.Empty() : accumulator.ToMesh();
        }

        public override void SetTheme(AetherTheme theme)
        {
            base.SetTheme(theme);
            for (int i = 0; i < _actions.Count; i++)
            {
                if (_actions[i].Theme != Theme)
                {
                    _actions[i].SetTheme(Theme);
                }
            }
            RefreshStyle();
        }

        protected override void ClearInteractionState()
        {
            CancelToneAnimation();
            _toneProgress = 1.0;
        }

        private void CancelToneAnimation()
        {
            AetherAnimation.Cancel(_toneAnimation);
            _toneAnimation = null;
        }

        private void StartToneAnimation()
        {
            CancelToneAnimation();
            if (ReducedMotion || panel == null)
            {
                _toneProgress = 1.0;
                return;
            }
            _toneAnimation = AetherAnimation.Animate(
                this,
                0f,
                1f,
                TransitionDurationMs,
                AetherEasing.Ease,
                value =>
                {
                    _toneProgress = Mathf.Clamp01(value);
                    RefreshStyle();
                });
            if (_toneAnimation == null)
            {
                _toneProgress = 1.0;
            }
        }

        private void OnGenerateIconContent(MeshGenerationContext context)
        {
            Rect rect = _iconDisc.contentRect;
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return;
            }
            AetherMeshData mesh = BuildIconMesh(rect);
            if (!mesh.IsEmpty)
            {
                AetherMeshBuilder.Apply(context, mesh);
            }
        }

        private void AppendIcon(AetherMeshAccumulator accumulator, Rect rect)
        {
            if (rect.width <= 0.001f || rect.height <= 0.001f || IconColor.a <= 0.001f)
            {
                return;
            }
            float size = Math.Min(rect.width, rect.height) * 0.5f;
            float half = size * 0.5f;
            float cx = rect.x + rect.width * 0.5f;
            float cy = rect.y + rect.height * 0.5f;
            float stroke = 2f;
            Color strong = IconColor;
            Color soft = AetherColor.WithAlpha(IconColor, 0.45f);
            Color mid = AetherColor.WithAlpha(IconColor, 0.7f);
            switch (_icon)
            {
                case AetherEmptyStateIcon.Inbox:
                {
                    float left = cx - half;
                    float right = cx + half;
                    float top = cy - half * 0.85f;
                    float bottom = cy + half * 0.85f;
                    float trayTop = cy + half * 0.15f;
                    accumulator.AddPolyline(
                        new List<Vector2>
                        {
                            new Vector2(left, top),
                            new Vector2(left, bottom),
                            new Vector2(right, bottom),
                            new Vector2(right, top),
                        },
                        stroke,
                        strong);
                    accumulator.AddLine(new Vector2(left, trayTop), new Vector2(right, trayTop), stroke, mid);
                    accumulator.AddLine(new Vector2(cx, top), new Vector2(cx, cy + half * 0.35f), stroke, strong);
                    accumulator.AddPolyline(
                        new List<Vector2>
                        {
                            new Vector2(cx - half * 0.35f, cy - half * 0.1f),
                            new Vector2(cx, cy + half * 0.25f),
                            new Vector2(cx + half * 0.35f, cy - half * 0.1f),
                        },
                        stroke,
                        strong);
                    break;
                }
                case AetherEmptyStateIcon.Search:
                {
                    float radius = half * 0.72f;
                    float ox = cx - half * 0.15f;
                    float oy = cy - half * 0.15f;
                    List<Vector2> ring = new List<Vector2>();
                    int steps = 12;
                    for (int i = 0; i <= steps; i++)
                    {
                        float theta = (i / (float)steps) * Mathf.PI * 2f;
                        ring.Add(new Vector2(ox + Mathf.Cos(theta) * radius, oy + Mathf.Sin(theta) * radius));
                    }
                    accumulator.AddPolyline(ring, stroke, strong);
                    accumulator.AddLine(
                        new Vector2(ox + radius * 0.72f, oy + radius * 0.72f),
                        new Vector2(cx + half * 0.78f, cy + half * 0.78f),
                        stroke,
                        strong);
                    break;
                }
                case AetherEmptyStateIcon.Alert:
                {
                    Vector2 top = new Vector2(cx, cy - half);
                    Vector2 right = new Vector2(cx + half * 0.95f, cy + half * 0.8f);
                    Vector2 left = new Vector2(cx - half * 0.95f, cy + half * 0.8f);
                    accumulator.AddPolyline(new List<Vector2> { top, right, left, top }, stroke, strong);
                    accumulator.AddLine(new Vector2(cx, cy - half * 0.35f), new Vector2(cx, cy + half * 0.25f), stroke, strong);
                    accumulator.AddRect(new Rect(cx - stroke * 0.5f, cy + half * 0.45f, stroke, stroke), strong);
                    break;
                }
                case AetherEmptyStateIcon.Check:
                {
                    accumulator.AddPolyline(
                        new List<Vector2>
                        {
                            new Vector2(cx - half * 0.85f, cy + half * 0.05f),
                            new Vector2(cx - half * 0.2f, cy + half * 0.65f),
                            new Vector2(cx + half * 0.9f, cy - half * 0.65f),
                        },
                        stroke * 1.25f,
                        strong);
                    break;
                }
                default:
                {
                    Vector2 top = new Vector2(cx, cy - half);
                    Vector2 right = new Vector2(cx + half * 0.85f, cy);
                    Vector2 bottom = new Vector2(cx, cy + half);
                    Vector2 left = new Vector2(cx - half * 0.85f, cy);
                    Vector2 center = new Vector2(cx, cy);
                    accumulator.AddTriangle(top, strong, left, mid, center, soft);
                    accumulator.AddTriangle(top, mid, center, soft, right, strong);
                    accumulator.AddTriangle(center, soft, left, mid, bottom, strong);
                    accumulator.AddTriangle(center, soft, bottom, mid, right, mid);
                    accumulator.AddLine(top, bottom, 1.5f, mid);
                    break;
                }
            }
        }

        private void UpdateAccessible()
        {
            AccessibleName = string.IsNullOrEmpty(_title) ? "Empty state" : _title;
            AccessibleDescription = string.IsNullOrEmpty(_description) ? "Aether empty state" : _description;
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            bool containerVisible = ContainerShellEnabled;
            ApplyBaseSurface(true);
            ContentBackgroundColor = containerVisible ? application.FillColor : Color.clear;

            float progress = Mathf.Clamp01((float)_toneProgress);
            Color previousFill;
            Color previousIcon;
            Color currentFill;
            Color currentIcon;
            AetherContentToneSupport.ResolveIcon(_previousTone, ResolveColor, resolution, out previousFill, out previousIcon);
            AetherContentToneSupport.ResolveIcon(_tone, ResolveColor, resolution, out currentFill, out currentIcon);
            IconFillColor = AetherContentToneSupport.Blend(previousFill, currentFill, progress);
            IconColor = AetherContentToneSupport.Blend(previousIcon, currentIcon, progress);
            TitleColor = ResolveColor(AetherColorRole.Text);
            DescriptionColor = ResolveColor(AetherColorRole.Muted);

            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Center;
            style.justifyContent = Justify.Center;

            int radius = Mathf.RoundToInt(IconSize * 0.5f);
            IconRadiusPx = radius;
            _iconDisc.style.width = IconSize;
            _iconDisc.style.height = IconSize;
            _iconDisc.style.backgroundColor = IconFillColor;
            AetherStyle.SetRadius(_iconDisc, radius);
            AetherStyle.SetBorderless(_iconDisc);
            _iconDisc.MarkDirtyRepaint();

            bool hasTitle = !string.IsNullOrEmpty(_title);
            _titleLabel.text = _title;
            _titleLabel.style.display = hasTitle ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_titleLabel, ResolveTypography(AetherTypographyRole.SectionTitle), TitleColor);
            _titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _titleLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            _titleLabel.style.marginTop = 10;

            bool hasDescription = !string.IsNullOrEmpty(_description);
            _descriptionLabel.text = _description;
            _descriptionLabel.style.display = hasDescription ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_descriptionLabel, ResolveTypography(AetherTypographyRole.Control), DescriptionColor);
            _descriptionLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            _descriptionLabel.style.whiteSpace = WhiteSpace.Normal;
            _descriptionLabel.style.maxWidth = DescriptionMaxWidth;
            _descriptionLabel.style.marginTop = 10;

            bool hasActions = _actions.Count > 0;
            _actionsRow.style.display = hasActions ? DisplayStyle.Flex : DisplayStyle.None;
            for (int i = 0; i < _actions.Count; i++)
            {
                AetherButton button = _actions[i];
                button.SetEnabled(enabledSelf);
                button.style.marginRight = i < _actions.Count - 1 ? ActionsGap : 0;
            }
        }
    }
}
