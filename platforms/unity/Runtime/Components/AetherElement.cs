// Aether UI · Unity 0.1.1
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Base class for Aether UI Toolkit components. Binds an immutable AetherTheme plus local
    /// overrides (surface, transparency, radius, container, colour), resolves the surface through
    /// AetherSurfaceResolver, applies radius/density/typography tokens, and marks UI Toolkit's
    /// lack of backdrop blur explicitly while applying the translucent/opaque fill fallback.
    /// The container shell switch is OFF by default and is opt-in per container element.
    /// </summary>
    public abstract class AetherElement : VisualElement
    {
        public const string SurfaceWashName = "aether-surface-wash";
        public const string FocusRingName = "aether-focus-ring";

        private readonly AetherSurfaceWashElement _wash;
        private AetherTheme _theme;
        private AetherOverrides _overrides;
        private AetherSurfaceMode? _surfaceOverride;
        private AetherTransparencyLevel? _transparencyOverride;
        private AetherRadiusMode? _radiusOverride;
        private AetherContainerMode? _containerOverride;
        private string _accessibleName = string.Empty;
        private string _accessibleDescription = string.Empty;
        private bool _keepAlive;
        private string _keepAliveKey = string.Empty;

        protected AetherElement(AetherTheme theme = null)
        {
            _theme = theme ?? AetherTheme.Defaults();
            _overrides = new AetherOverrides();
            _wash = new AetherSurfaceWashElement();
            _wash.name = SurfaceWashName;
            Add(_wash);
            _wash.SendToBack();
            AetherStyle.SetBorderless(this);
        }

        public AetherTheme Theme
        {
            get { return _theme; }
        }

        public AetherOverrides LocalOverrides
        {
            get { return _overrides; }
        }

        public AetherSurfaceWashElement SurfaceWash
        {
            get { return _wash; }
        }

        public string AccessibleName
        {
            get { return _accessibleName; }
            set { _accessibleName = value ?? string.Empty; }
        }

        public string AccessibleDescription
        {
            get { return _accessibleDescription; }
            set { _accessibleDescription = value ?? string.Empty; }
        }

        /// <summary>
        /// Opt-in keep-alive marker recognized by AetherViewTransition. When true the component
        /// instance is preserved across view transitions keyed by KeepAliveKey (default off).
        /// </summary>
        public bool KeepAlive
        {
            get { return _keepAlive; }
            set { _keepAlive = value; }
        }

        /// <summary>Key matching this KeepAlive component to a slot in a later view.</summary>
        public string KeepAliveKey
        {
            get { return _keepAliveKey; }
            set { _keepAliveKey = value ?? string.Empty; }
        }

        public AetherElement WithKeepAlive(bool keepAlive = true, string key = null)
        {
            _keepAlive = keepAlive;
            if (key != null)
            {
                _keepAliveKey = key;
            }
            return this;
        }

        public AetherElement WithKeepAlive(string key)
        {
            _keepAlive = true;
            _keepAliveKey = key ?? string.Empty;
            return this;
        }

        public AetherElement SetKeepAlive(bool keepAlive, string key = null)
        {
            return WithKeepAlive(keepAlive, key);
        }

        public bool IsDisabled
        {
            get { return !enabledSelf; }
        }

        public AetherDensity Density
        {
            get { return _theme.Density; }
        }

        public AetherThemeMode ThemeMode
        {
            get { return _theme.Mode; }
        }

        public bool ReducedMotion
        {
            get { return _theme.ReducedMotion; }
        }

        public bool HighContrast
        {
            get { return _theme.HighContrast; }
        }

        public bool ReducedTransparency
        {
            get { return _theme.ReducedTransparency; }
        }

        public int ControlHeight
        {
            get { return AetherTokens.DensityInfo(_theme.Density).ControlHeight; }
        }

        public int CardPadding
        {
            get { return AetherTokens.DensityInfo(_theme.Density).CardPadding; }
        }

        public int TransitionDurationMs
        {
            get { return AetherEasing.FastDuration(_theme.ReducedMotion); }
        }

        public int SlowDurationMs
        {
            get { return AetherEasing.SlowDuration(_theme.ReducedMotion); }
        }

        public float PressScale
        {
            get { return AetherEasing.PressScale(_theme.ReducedMotion); }
        }

        public AetherRadiusMode EffectiveRadiusMode
        {
            get
            {
                if (_radiusOverride.HasValue)
                {
                    return _radiusOverride.Value;
                }
                if (_overrides != null && _overrides.RadiusMode.HasValue)
                {
                    return _overrides.RadiusMode.Value;
                }
                return _theme.RadiusMode;
            }
        }

        public AetherContainerMode EffectiveContainerMode
        {
            get
            {
                return AetherSurfaceResolver.ResolveContainerMode(_theme, _containerOverride, _overrides);
            }
        }

        public bool ContainerShellEnabled
        {
            get { return EffectiveContainerMode == AetherContainerMode.On; }
        }

        public AetherSurfaceResolution ResolvedSurface
        {
            get
            {
                return AetherSurfaceResolver.Resolve(
                    _theme, _surfaceOverride, _transparencyOverride, _containerOverride, _overrides);
            }
        }

        public AetherSurfaceApplication SurfaceApplication
        {
            get { return AetherStyle.ApplySurface(ResolvedSurface); }
        }

        public bool BackdropBlurSupported
        {
            get { return AetherStyle.BackdropBlurSupported; }
        }

        public bool BackdropBlurFallbackActive
        {
            get { return SurfaceApplication.BackdropBlurFallback; }
        }

        public int AppliedBlurRadius
        {
            get { return 0; }
        }

        public Color AppliedFillColor { get; protected set; }
        public int AppliedRadiusPx { get; protected set; }
        public bool SurfaceShellVisible { get; protected set; }

        public Color ResolveColor(AetherColorRole role)
        {
            return _theme.Color(role, _overrides);
        }

        public int ResolveRadius(AetherRadiusShape shape)
        {
            return AetherRadius.Resolve(EffectiveRadiusMode, shape);
        }

        public int ResolveControlRadius(bool pill)
        {
            if (pill && EffectiveRadiusMode == AetherRadiusMode.Default)
            {
                return Mathf.RoundToInt(ControlHeight * 0.5f);
            }
            return ResolveRadius(AetherRadiusShape.Control);
        }

        public AetherTypographySpec ResolveTypography(AetherTypographyRole role)
        {
            return AetherTokens.Typography(role);
        }

        public int Space(int index)
        {
            if (index < 0 || index >= AetherTokens.Spacing.Length)
            {
                return 0;
            }
            return AetherTokens.Spacing[index];
        }

        public virtual void SetTheme(AetherTheme theme)
        {
            _theme = theme ?? AetherTheme.Defaults();
            RefreshTree();
        }

        public virtual void SetOverrides(AetherOverrides overrides)
        {
            _overrides = overrides ?? new AetherOverrides();
            RefreshTree();
        }

        public void ClearLocalOverrides()
        {
            _overrides = new AetherOverrides();
            _surfaceOverride = null;
            _transparencyOverride = null;
            _radiusOverride = null;
            _containerOverride = null;
            RefreshTree();
        }

        public void SetSurfaceModeOverride(AetherSurfaceMode? mode)
        {
            _surfaceOverride = mode;
            RefreshTree();
        }

        public void SetTransparencyOverride(AetherTransparencyLevel? level)
        {
            _transparencyOverride = level;
            RefreshTree();
        }

        public void SetRadiusModeOverride(AetherRadiusMode? mode)
        {
            _radiusOverride = mode;
            RefreshTree();
        }

        public void SetContainerModeOverride(AetherContainerMode? mode)
        {
            _containerOverride = mode;
            RefreshTree();
        }

        public void SetColorOverride(AetherColorRole role, Color color)
        {
            _overrides.WithColor(role, color);
            RefreshTree();
        }

        public void SetColorOverride(AetherColorRole role, string hex)
        {
            _overrides.WithColor(role, hex);
            RefreshTree();
        }

        public AetherElement WithSurfaceMode(AetherSurfaceMode? mode)
        {
            SetSurfaceModeOverride(mode);
            return this;
        }

        public AetherElement WithTransparency(AetherTransparencyLevel? level)
        {
            SetTransparencyOverride(level);
            return this;
        }

        public AetherElement WithRadiusMode(AetherRadiusMode? mode)
        {
            SetRadiusModeOverride(mode);
            return this;
        }

        public AetherElement WithContainerMode(AetherContainerMode? mode)
        {
            SetContainerModeOverride(mode);
            return this;
        }

        public new void SetEnabled(bool enabled)
        {
            if (!enabled)
            {
                ClearInteractionState();
            }
            base.SetEnabled(enabled);
            RefreshStyle();
        }

        public void RefreshStyle()
        {
            style.opacity = enabledSelf ? 1f : AetherStyle.DisabledOpacity;
            OnRefreshStyle();
        }

        protected virtual void OnRefreshStyle()
        {
        }

        protected virtual void ClearInteractionState()
        {
        }

        protected void RefreshTree()
        {
            RefreshSubtree(this);
        }

        internal static void RefreshSubtree(VisualElement root)
        {
            if (root == null)
            {
                return;
            }
            AetherElement element = root as AetherElement;
            if (element != null)
            {
                element.RefreshStyle();
            }
            int count = root.childCount;
            for (int i = 0; i < count; i++)
            {
                RefreshSubtree(root[i]);
            }
        }

        protected void ClearRootSurface()
        {
            style.backgroundColor = Color.clear;
            SurfaceShellVisible = false;
            AppliedFillColor = Color.clear;
            if (_wash != null)
            {
                _wash.SetActive(false);
            }
        }

        protected AetherSurfaceApplication ApplyBaseSurface(
            bool isContainer,
            bool applyWash = true,
            Color? tintOverride = null,
            Color? pairOverride = null)
        {
            AetherSurfaceApplication application = SurfaceApplication;
            bool visible = !isContainer || ContainerShellEnabled;
            int radius = ResolveRadius(isContainer ? AetherRadiusShape.Panel : AetherRadiusShape.Control);
            Color tint = tintOverride ?? ResolveColor(AetherColorRole.Mist);
            Color pair = pairOverride ?? ResolveColor(AetherColorRole.Peach);
            ApplySurfaceVisual(application.FillColor, radius, visible, tint, pair, applyWash);
            return application;
        }

        protected void ApplySurfaceVisual(
            Color fill,
            int radiusPx,
            bool visible,
            Color tint,
            Color pair,
            bool washEnabled = true,
            bool applyRadius = true)
        {
            if (applyRadius)
            {
                AetherStyle.SetRadius(this, radiusPx);
                AppliedRadiusPx = radiusPx;
            }
            AetherStyle.SetBorderless(this);
            style.backgroundColor = visible ? fill : Color.clear;
            SurfaceShellVisible = visible;
            AppliedFillColor = visible ? fill : Color.clear;

            if (_wash != null)
            {
                bool showWash = visible && washEnabled && !_theme.HighContrast;
                if (showWash)
                {
                    AetherSurfaceResolution resolution = ResolvedSurface;
                    _wash.Configure(
                        radiusPx,
                        tint,
                        pair,
                        resolution.WashStartOpacity,
                        resolution.WashMiddleOpacity,
                        resolution.WashEndOpacity,
                        AetherTokens.HighlightColor(_theme.Mode),
                        AetherTokens.HighlightOpacity(_theme.Mode));
                }
                _wash.SetActive(showWash);
            }
            MarkDirtyRepaint();
        }

        protected AetherFocusRingElement CreateFocusRing(AetherFocusPlacement placement)
        {
            AetherFocusRingElement ring = new AetherFocusRingElement(placement);
            ring.name = FocusRingName;
            Add(ring);
            return ring;
        }

        protected void UpdateFocusRing(AetherFocusRingElement ring, bool visible, Color accent, int radiusPx)
        {
            if (ring == null)
            {
                return;
            }
            bool show = visible && enabledSelf;
            ring.SetFocus(
                show,
                accent,
                _theme.HighContrast,
                ResolveColor(AetherColorRole.Text),
                radiusPx,
                _theme.ReducedMotion);
        }

        protected void SetAccessibleText(string name, string description = null)
        {
            AccessibleName = name ?? string.Empty;
            if (description != null)
            {
                AccessibleDescription = description;
            }
        }

        protected void ApplyTransitionsTo(VisualElement element)
        {
            AetherStyle.ApplyTransitions(element, TransitionDurationMs);
        }
    }
}
