// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI.Tests
{
    /// <summary>
    /// Editor-only verification for the loading components (AetherSkeleton, AetherSpinner).
    /// Invoke from Tuanjie/Unity batchmode:
    /// -executeMethod Aether.UI.Tests.AetherLoadingTestRunner.Run
    /// </summary>
    public static class AetherLoadingTestRunner
    {
        public static void Run()
        {
            AetherTestHarness.RunSuite("loading component tests", h =>
            {
                TestSkeleton(h);
                TestSpinner(h);
            });
        }

        private static void TestSkeleton(AetherTestHarness h)
        {
            AetherTheme light = AetherTheme.Light();
            AetherSkeleton text = new AetherSkeleton(AetherSkeletonKind.Text, light);
            EqualBool(h, "skeleton.kind.text", text.Kind == AetherSkeletonKind.Text);
            EqualInt(h, "skeleton.text.width", text.EffectiveWidth, 192);
            EqualInt(h, "skeleton.text.height", text.EffectiveHeight, 12);
            Close(h, "skeleton.text.widthStyle", AetherTestHarness.StyleLengthValue(text.style.width), 192.0);
            Close(h, "skeleton.text.heightStyle", AetherTestHarness.StyleLengthValue(text.style.height), 12.0);
            EqualInt(h, "skeleton.text.radius", text.EffectiveRadiusPx, 8);
            Close(h, "skeleton.text.radiusStyle", text.style.borderTopLeftRadius.value.value, 8.0);
            EqualRoleColorAlpha(h, "skeleton.text.fill", text.AppliedFillColor, light, AetherColorRole.Soft, 1f);
            EqualRoleColorAlpha(h, "skeleton.text.placeholder", text.PlaceholderColor, light, AetherColorRole.Soft, 1f);
            EqualRoleColor(h, "skeleton.shimmer.color", text.ShimmerColor, light, AetherColorRole.Text);
            EqualBool(h, "skeleton.surfaceShell", text.SurfaceShellVisible, true);
            EqualBool(h, "skeleton.washOff", text.SurfaceWash.WashEnabled, false);
            EqualBool(h, "skeleton.busy", text.IsBusy, true);
            EqualBool(h, "skeleton.meshGenerator", text.HasMeshGenerator, true);
            EqualBool(h, "skeleton.shimmer.active", text.IsShimmerActive, true);
            EqualBool(h, "skeleton.shimmer.display", text.ShimmerElement.style.display.value == DisplayStyle.Flex);
            EqualString(h, "skeleton.accessible.name", text.AccessibleName, "Loading");
            EqualString(h, "skeleton.accessible.desc", text.AccessibleDescription, "Loading placeholder");
            EqualString(h, "skeleton.accessible.role", text.AccessibleRole, "status");
            EqualBool(h, "skeleton.notFocusable", text.focusable, false);
            EqualBool(h, "skeleton.pickingIgnore", text.pickingMode == PickingMode.Ignore);
            EqualInt(h, "skeleton.transition.normal", text.EffectiveTransitionMs, 140);
            Close(h, "skeleton.shimmer.peakAlpha", AetherSkeleton.ShimmerPeakAlpha, 0.09);

            AetherSkeleton block = new AetherSkeleton(AetherSkeletonKind.Block, light);
            EqualInt(h, "skeleton.block.width", block.EffectiveWidth, 240);
            EqualInt(h, "skeleton.block.height", block.EffectiveHeight, 120);
            EqualInt(h, "skeleton.block.radius", block.EffectiveRadiusPx, 12);
            AetherSkeleton circle = new AetherSkeleton(AetherSkeletonKind.Circle, light);
            EqualInt(h, "skeleton.circle.width", circle.EffectiveWidth, 40);
            EqualInt(h, "skeleton.circle.height", circle.EffectiveHeight, 40);
            EqualInt(h, "skeleton.circle.radius", circle.EffectiveRadiusPx, 20);
            AetherSkeleton themeDefault = new AetherSkeleton(light);
            EqualBool(h, "skeleton.themeOverload.text", themeDefault.Kind == AetherSkeletonKind.Text);
            EqualString(h, "skeleton.kind.keyBlock", AetherSkeletonKinds.Key(AetherSkeletonKind.Block), "block");
            EqualBool(h, "skeleton.kind.fromKeyCircle", AetherSkeletonKinds.FromKey("circle") == AetherSkeletonKind.Circle);
            EqualBool(h, "skeleton.kind.fromKeyUnknown", AetherSkeletonKinds.FromKey("bogus") == AetherSkeletonKind.Text);

            text.Width = 200;
            text.Height = 16;
            EqualInt(h, "skeleton.overrideWidth", text.EffectiveWidth, 200);
            EqualInt(h, "skeleton.overrideHeight", text.EffectiveHeight, 16);
            Close(h, "skeleton.overrideWidthStyle", AetherTestHarness.StyleLengthValue(text.style.width), 200.0);
            text.SetSize(0, 0);
            EqualInt(h, "skeleton.resetSize.width", text.EffectiveWidth, 192);
            EqualInt(h, "skeleton.resetSize.height", text.EffectiveHeight, 12);
            circle.Width = 30;
            EqualInt(h, "skeleton.circle.overrideSquareW", circle.EffectiveWidth, 30);
            EqualInt(h, "skeleton.circle.overrideSquareH", circle.EffectiveHeight, 30);
            circle.SetSize(30, 20);
            EqualInt(h, "skeleton.circle.rectW", circle.EffectiveWidth, 30);
            EqualInt(h, "skeleton.circle.rectH", circle.EffectiveHeight, 20);
            EqualInt(h, "skeleton.circle.rectRadius", circle.EffectiveRadiusPx, 10);
            circle.SetSize(0, 0);
            EqualInt(h, "skeleton.circle.resetRadius", circle.EffectiveRadiusPx, 20);

            AetherSkeleton subtleText = new AetherSkeleton(AetherSkeletonKind.Text, light.WithRadiusMode(AetherRadiusMode.Subtle));
            EqualInt(h, "skeleton.subtle.textRadius", subtleText.EffectiveRadiusPx, 3);
            AetherSkeleton subtleBlock = new AetherSkeleton(AetherSkeletonKind.Block, light.WithRadiusMode(AetherRadiusMode.Subtle));
            EqualInt(h, "skeleton.subtle.blockRadius", subtleBlock.EffectiveRadiusPx, 6);
            AetherSkeleton noneText = new AetherSkeleton(AetherSkeletonKind.Text, light.WithRadiusMode(AetherRadiusMode.None));
            EqualInt(h, "skeleton.none.textRadius", noneText.EffectiveRadiusPx, 0);
            AetherSkeleton noneBlock = new AetherSkeleton(AetherSkeletonKind.Block, light.WithRadiusMode(AetherRadiusMode.None));
            EqualInt(h, "skeleton.none.blockRadius", noneBlock.EffectiveRadiusPx, 0);
            AetherSkeleton noneCircle = new AetherSkeleton(AetherSkeletonKind.Circle, light.WithRadiusMode(AetherRadiusMode.None));
            EqualInt(h, "skeleton.none.circleStaysRound", noneCircle.EffectiveRadiusPx, 20);

            text.SetShimmerProgress(0.5f);
            Close(h, "skeleton.shimmer.progress", text.ShimmerProgress, 0.5);
            Close(h, "skeleton.shimmer.effective", text.EffectiveShimmerProgress, 0.5);
            AetherMeshData meshMid = text.BuildShimmerMesh(new Rect(0f, 0f, 192f, 12f));
            EqualBool(h, "skeleton.shimmer.meshNonEmpty", !meshMid.IsEmpty);
            EqualInt(h, "skeleton.shimmer.vertexCount", meshMid.VertexCount, 8);
            EqualInt(h, "skeleton.shimmer.indexCount", meshMid.IndexCount, 12);
            float maxAlpha = 0f;
            for (int i = 0; i < meshMid.VertexCount; i++)
            {
                float alpha = meshMid.Vertices[i].tint.a / 255f;
                if (alpha > maxAlpha)
                {
                    maxAlpha = alpha;
                }
            }
            Check(h, "skeleton.shimmer.peakAlphaRange", maxAlpha >= 0.08f && maxAlpha <= 0.10f, "maxAlpha=" + maxAlpha);
            text.SetShimmerProgress(0f);
            AetherMeshData meshStart = text.BuildShimmerMesh(new Rect(0f, 0f, 192f, 12f));
            text.SetShimmerProgress(1f);
            AetherMeshData meshEnd = text.BuildShimmerMesh(new Rect(0f, 0f, 192f, 12f));
            Check(h, "skeleton.shimmer.movesWithProgress", MeshesDiffer(meshStart, meshEnd));
            AetherMeshData meshEmpty = text.BuildShimmerMesh(new Rect(0f, 0f, 0f, 0f));
            EqualBool(h, "skeleton.shimmer.zeroRectEmpty", meshEmpty.IsEmpty);
            text.SetShimmerProgress(2f);
            Close(h, "skeleton.shimmer.clampHigh", text.ShimmerProgress, 1.0);
            text.SetShimmerProgress(-1f);
            Close(h, "skeleton.shimmer.clampLow", text.ShimmerProgress, 0.0);
            text.SetShimmerProgress(0.5f);

            AetherSkeleton reduced = new AetherSkeleton(AetherSkeletonKind.Text, light.WithReducedMotion(true));
            reduced.SetShimmerProgress(0.4f);
            EqualBool(h, "skeleton.reduced.inactive", reduced.IsShimmerActive, false);
            Close(h, "skeleton.reduced.effectiveProgress", reduced.EffectiveShimmerProgress, 0.0);
            EqualBool(h, "skeleton.reduced.shimmerHidden", reduced.ShimmerElement.style.display.value == DisplayStyle.None);
            EqualBool(h, "skeleton.reduced.meshEmpty", reduced.BuildShimmerMesh(new Rect(0f, 0f, 192f, 12f)).IsEmpty);
            EqualInt(h, "skeleton.reduced.transition", reduced.EffectiveTransitionMs, 0);
            EqualRoleColorAlpha(h, "skeleton.reduced.staticFill", reduced.PlaceholderColor, light, AetherColorRole.Soft, 1f);

            text.SetEnabled(false);
            Close(h, "skeleton.disabled.opacity", text.style.opacity.value, 0.55);
            EqualBool(h, "skeleton.disabled.shimmerOff", text.IsShimmerActive, false);
            EqualBool(h, "skeleton.disabled.shimmerHidden", text.ShimmerElement.style.display.value == DisplayStyle.None);
            text.SetEnabled(true);
            Close(h, "skeleton.enabled.opacity", text.style.opacity.value, 1.0);
            EqualBool(h, "skeleton.enabled.shimmerOn", text.IsShimmerActive, true);

            AetherSkeleton containerSkeleton = new AetherSkeleton(AetherSkeletonKind.Block,
                light.WithContainerMode(AetherContainerMode.On));
            EqualRoleColorAlpha(h, "skeleton.containerIndependent.fill", containerSkeleton.PlaceholderColor,
                light, AetherColorRole.Soft, 1f);
            EqualBool(h, "skeleton.containerIndependent.washOff", containerSkeleton.SurfaceWash.WashEnabled, false);

            AetherTheme blur = light.WithBackdropBlurAvailable(true);
            AetherSkeleton blurSkeleton = new AetherSkeleton(AetherSkeletonKind.Text, blur);
            Close(h, "skeleton.blur.softAlpha", blurSkeleton.PlaceholderColor.a,
                blur.ResolveSurface().SoftOpacity, 0.01);
            Close(h, "skeleton.blur.fillAlpha", blurSkeleton.AppliedFillColor.a,
                blur.ResolveSurface().SoftOpacity, 0.01);
            EqualBool(h, "skeleton.blur.fallback", blurSkeleton.BackdropBlurFallbackActive, true);
            EqualInt(h, "skeleton.blur.appliedBlur", blurSkeleton.AppliedBlurRadius, 0);
            EqualString(h, "skeleton.blur.reason", blurSkeleton.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
            blurSkeleton.SetTransparencyOverride(AetherTransparencyLevel.Frosted);
            Close(h, "skeleton.blur.transparencyOverrideAlpha", blurSkeleton.PlaceholderColor.a,
                AetherTokens.TransparencyInfo(AetherTransparencyLevel.Frosted).LightSoft, 0.01);
            blurSkeleton.ClearLocalOverrides();
            Close(h, "skeleton.blur.clearedAlpha", blurSkeleton.PlaceholderColor.a,
                blur.ResolveSurface().SoftOpacity, 0.01);
            AetherSkeleton hcSkeleton = new AetherSkeleton(AetherSkeletonKind.Text, light.WithHighContrast(true));
            Close(h, "skeleton.hc.alpha", hcSkeleton.PlaceholderColor.a, 1.0);
            EqualString(h, "skeleton.hc.reason", hcSkeleton.SurfaceApplication.FallbackReason, "high-contrast");
            AetherSkeleton rtSkeleton = new AetherSkeleton(AetherSkeletonKind.Text,
                blur.WithReducedTransparency(true));
            Close(h, "skeleton.reducedTransparency.alpha", rtSkeleton.PlaceholderColor.a, 1.0);
            EqualString(h, "skeleton.reducedTransparency.reason",
                rtSkeleton.SurfaceApplication.FallbackReason, "reduced-transparency");

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush);
            text.SetTheme(darkBlush);
            EqualRoleColorAlpha(h, "skeleton.theme.fill", text.PlaceholderColor,
                darkBlush, AetherColorRole.Soft, 1f);
            EqualRoleColor(h, "skeleton.theme.shimmerColor", text.ShimmerColor,
                darkBlush, AetherColorRole.Text);
            text.SetColorOverride(AetherColorRole.Soft, "#ff0000");
            EqualColorAlpha(h, "skeleton.color.localOverride", text.PlaceholderColor, "#ff0000", 1f);
            text.ClearLocalOverrides();
            text.SetRadiusModeOverride(AetherRadiusMode.None);
            EqualInt(h, "skeleton.radius.localNone", text.EffectiveRadiusPx, 0);
            text.SetRadiusModeOverride(null);
            EqualInt(h, "skeleton.radius.restored", text.EffectiveRadiusPx, 8);
        }

        private static void TestSpinner(AetherTestHarness h)
        {
            AetherTheme light = AetherTheme.Light();
            AetherSpinner spinner = new AetherSpinner(light);
            EqualBool(h, "spinner.default.orbit", spinner.Variant == AetherSpinnerVariant.Orbit);
            EqualBool(h, "spinner.effective.orbit", spinner.EffectiveVariant == AetherSpinnerVariant.Orbit);
            EqualInt(h, "spinner.default.size", spinner.Size, 24);
            EqualInt(h, "spinner.default.effectiveSize", spinner.EffectiveSize, 24);
            EqualInt(h, "spinner.default.stroke", spinner.StrokeWidth, 3);
            Close(h, "spinner.default.effectiveStroke", spinner.EffectiveStrokeWidth, 3.0);
            Close(h, "spinner.default.widthStyle", AetherTestHarness.StyleLengthValue(spinner.style.width), 24.0);
            Close(h, "spinner.default.heightStyle", AetherTestHarness.StyleLengthValue(spinner.style.height), 24.0);
            Close(h, "spinner.default.minWidthStyle", AetherTestHarness.StyleLengthValue(spinner.style.minWidth), 24.0);
            Close(h, "spinner.default.angle", spinner.Angle, 0.0);
            Close(h, "spinner.default.effectiveAngle", spinner.EffectiveAngle, 0.0);
            Close(h, "spinner.default.progress", spinner.Progress, 0.0);
            Close(h, "spinner.default.effectiveProgress", spinner.EffectiveProgress, 0.0);
            EqualRoleColor(h, "spinner.ink.color", spinner.InkColor, light, AetherColorRole.Primary);
            Close(h, "spinner.ink.alpha", spinner.InkAlpha, light.ResolveSurface().ActionOpacity, 0.001);
            Close(h, "spinner.fold.radiusDefault", spinner.FoldCornerRadiusPx, 2.88, 0.01);
            EqualBool(h, "spinner.meshGenerator", spinner.HasMeshGenerator, true);
            EqualBool(h, "spinner.focusable", spinner.focusable, false);
            EqualBool(h, "spinner.pickingIgnore", spinner.pickingMode == PickingMode.Ignore);
            EqualBool(h, "spinner.surfaceShell", spinner.SurfaceShellVisible, false);
            Close(h, "spinner.background.alpha", spinner.style.backgroundColor.value.a, 0.0);
            EqualBool(h, "spinner.washOff", spinner.SurfaceWash.WashEnabled, false);
            EqualString(h, "spinner.accessible.name", spinner.AccessibleName, "Loading");
            EqualString(h, "spinner.accessible.desc", spinner.AccessibleDescription, "Aether orbit spinner");
            EqualString(h, "spinner.accessible.role", spinner.AccessibleRole, "progressbar");
            EqualInt(h, "spinner.transition.normal", spinner.EffectiveTransitionMs, 140);
            EqualString(h, "spinner.variant.key", AetherSpinnerVariants.Key(AetherSpinnerVariant.Prism), "prism");
            EqualBool(h, "spinner.variant.fromKey", AetherSpinnerVariants.FromKey("FOLD") == AetherSpinnerVariant.Fold);
            EqualBool(h, "spinner.variant.fromKeyUnknown", AetherSpinnerVariants.FromKey("bogus") == AetherSpinnerVariant.Orbit);

            Rect rect = new Rect(0f, 0f, 24f, 24f);
            AetherSpinnerVariant[] variants =
            {
                AetherSpinnerVariant.Orbit,
                AetherSpinnerVariant.Prism,
                AetherSpinnerVariant.Fold,
                AetherSpinnerVariant.Echo,
            };
            for (int i = 0; i < variants.Length; i++)
            {
                spinner.Variant = variants[i];
                EqualBool(h, "spinner.variant.active." + i, spinner.EffectiveVariant == variants[i]);
                AetherMeshData mesh = spinner.BuildMesh(rect);
                EqualBool(h, "spinner.variant.meshNonEmpty." + i, !mesh.IsEmpty);
                Check(h, "spinner.variant.meshGeometry." + i, mesh.VertexCount >= 4 && mesh.IndexCount >= 6);
            }
            spinner.Variant = AetherSpinnerVariant.Orbit;
            EqualString(h, "spinner.accessible.descUpdated", spinner.AccessibleDescription, "Aether orbit spinner");
            AetherSpinner prismSpinner = new AetherSpinner(AetherSpinnerVariant.Prism, light);
            EqualString(h, "spinner.prism.desc", prismSpinner.AccessibleDescription, "Aether prism spinner");
            EqualBool(h, "spinner.prism.variant", prismSpinner.EffectiveVariant == AetherSpinnerVariant.Prism);

            spinner.Variant = AetherSpinnerVariant.Orbit;
            spinner.Angle = 0f;
            spinner.Progress = 0f;
            AetherMeshData orbit0 = spinner.BuildMesh(rect);
            spinner.Angle = 90f;
            AetherMeshData orbit90 = spinner.BuildMesh(rect);
            Check(h, "spinner.angle.changesMesh", MeshesDiffer(orbit0, orbit90));
            spinner.Angle = -30f;
            Close(h, "spinner.angle.negativeNormalized", spinner.EffectiveAngle, 330.0);
            spinner.Angle = 390f;
            Close(h, "spinner.angle.overNormalized", spinner.EffectiveAngle, 30.0);
            spinner.Angle = 360f;
            Close(h, "spinner.angle.fullCircleZero", spinner.EffectiveAngle, 0.0);
            spinner.Progress = 0f;
            AetherMeshData progress0 = spinner.BuildMesh(rect);
            spinner.Progress = 0.5f;
            AetherMeshData progressHalf = spinner.BuildMesh(rect);
            Check(h, "spinner.progress.changesMesh", MeshesDiffer(progress0, progressHalf));
            spinner.Progress = 1.5f;
            Close(h, "spinner.progress.clampHigh", spinner.Progress, 1.0);
            spinner.Progress = -1f;
            Close(h, "spinner.progress.clampLow", spinner.Progress, 0.0);

            spinner.SetSize(16);
            EqualInt(h, "spinner.size.small", spinner.EffectiveSize, 16);
            Close(h, "spinner.size.smallStroke", spinner.EffectiveStrokeWidth, 2.0);
            Close(h, "spinner.size.smallStyle", AetherTestHarness.StyleLengthValue(spinner.style.width), 16.0);
            spinner.SetSize(32);
            EqualInt(h, "spinner.size.large", spinner.EffectiveSize, 32);
            Close(h, "spinner.size.largeStroke", spinner.EffectiveStrokeWidth, 4.0);
            Close(h, "spinner.size.largeStyle", AetherTestHarness.StyleLengthValue(spinner.style.height), 32.0);
            spinner.SetSize(24);
            EqualInt(h, "spinner.size.medium", spinner.EffectiveSize, 24);
            Close(h, "spinner.size.mediumStroke", spinner.EffectiveStrokeWidth, 3.0);
            spinner.SetSize(0);
            EqualInt(h, "spinner.size.invalidFallback", spinner.EffectiveSize, 24);
            EqualInt(h, "spinner.strokeForSize.small", AetherSpinner.StrokeForSize(16), 2);
            EqualInt(h, "spinner.strokeForSize.medium", AetherSpinner.StrokeForSize(24), 3);
            EqualInt(h, "spinner.strokeForSize.large", AetherSpinner.StrokeForSize(32), 4);
            EqualInt(h, "spinner.strokeForSize.custom", AetherSpinner.StrokeForSize(20), 3);
            EqualInt(h, "spinner.strokeForSize.tiny", AetherSpinner.StrokeForSize(8), 1);
            spinner.StrokeWidth = 5;
            Close(h, "spinner.stroke.custom", spinner.EffectiveStrokeWidth, 5.0);
            spinner.StrokeWidth = 100;
            Close(h, "spinner.stroke.clampedMax", spinner.EffectiveStrokeWidth, 12.0);
            spinner.StrokeWidth = 0;
            Close(h, "spinner.stroke.resetAuto", spinner.EffectiveStrokeWidth, 3.0);

            AetherSpinner reduced = new AetherSpinner(AetherSpinnerVariant.Prism, light.WithReducedMotion(true));
            reduced.Angle = 90f;
            reduced.Progress = 0.5f;
            Close(h, "spinner.reduced.angle", reduced.EffectiveAngle, 0.0);
            Close(h, "spinner.reduced.progress", reduced.EffectiveProgress, 0.0);
            AetherMeshData reducedMesh = reduced.BuildMesh(rect);
            AetherSpinner normal = new AetherSpinner(AetherSpinnerVariant.Prism, light);
            normal.Angle = 90f;
            normal.Progress = 0.5f;
            Check(h, "spinner.reduced.differsFromAnimated", MeshesDiffer(reducedMesh, normal.BuildMesh(rect)));
            reduced.Angle = 180f;
            reduced.Progress = 1f;
            Check(h, "spinner.reduced.staysStatic", MeshesEqual(reducedMesh, reduced.BuildMesh(rect)));
            EqualInt(h, "spinner.reduced.transition", reduced.EffectiveTransitionMs, 0);

            spinner.SetEnabled(false);
            Close(h, "spinner.disabled.opacity", spinner.style.opacity.value, 0.55);
            spinner.SetEnabled(true);
            Close(h, "spinner.enabled.opacity", spinner.style.opacity.value, 1.0);

            AetherSpinner containerSpinner = new AetherSpinner(AetherSpinnerVariant.Orbit,
                light.WithContainerMode(AetherContainerMode.On));
            EqualRoleColor(h, "spinner.containerIndependent.ink", containerSpinner.InkColor,
                light, AetherColorRole.Primary);
            EqualBool(h, "spinner.containerIndependent.shell", containerSpinner.SurfaceShellVisible, false);
            Close(h, "spinner.containerIndependent.bgAlpha", containerSpinner.style.backgroundColor.value.a, 0.0);
            EqualBool(h, "spinner.containerIndependent.washOff", containerSpinner.SurfaceWash.WashEnabled, false);

            AetherTheme blur = light.WithBackdropBlurAvailable(true);
            AetherSpinner blurSpinner = new AetherSpinner(AetherSpinnerVariant.Orbit, blur);
            Close(h, "spinner.blur.inkAlpha", blurSpinner.InkAlpha, blur.ResolveSurface().ActionOpacity, 0.001);
            EqualBool(h, "spinner.blur.fallback", blurSpinner.BackdropBlurFallbackActive, true);
            EqualInt(h, "spinner.blur.appliedBlur", blurSpinner.AppliedBlurRadius, 0);
            AetherMeshData blurMesh = blurSpinner.BuildMesh(new Rect(0f, 0f, 24f, 24f));
            float blurMaxAlpha = 0f;
            for (int i = 0; i < blurMesh.VertexCount; i++)
            {
                float alpha = blurMesh.Vertices[i].tint.a / 255f;
                if (alpha > blurMaxAlpha)
                {
                    blurMaxAlpha = alpha;
                }
            }
            Check(h, "spinner.blur.meshAlphaScaled", blurMaxAlpha <= blurSpinner.InkAlpha + 0.01f && blurMaxAlpha > 0.5f,
                "maxAlpha=" + blurMaxAlpha);
            AetherSpinner rtSpinner = new AetherSpinner(AetherSpinnerVariant.Orbit, blur.WithReducedTransparency(true));
            Close(h, "spinner.reducedTransparency.inkAlpha", rtSpinner.InkAlpha, 1.0);

            AetherSpinner hcSpinner = new AetherSpinner(AetherSpinnerVariant.Echo, light.WithHighContrast(true));
            EqualRoleColor(h, "spinner.hc.ink", hcSpinner.InkColor, light.WithHighContrast(true), AetherColorRole.Text);
            Close(h, "spinner.hc.inkAlpha", hcSpinner.InkAlpha, 1.0);
            EqualBool(h, "spinner.hc.meshNonEmpty", !hcSpinner.BuildMesh(rect).IsEmpty);

            AetherSpinner foldSubtle = new AetherSpinner(AetherSpinnerVariant.Fold,
                light.WithRadiusMode(AetherRadiusMode.Subtle));
            Close(h, "spinner.fold.subtleRadius", foldSubtle.FoldCornerRadiusPx, 1.08, 0.01);
            AetherSpinner foldNone = new AetherSpinner(AetherSpinnerVariant.Fold,
                light.WithRadiusMode(AetherRadiusMode.None));
            Close(h, "spinner.fold.noneRadius", foldNone.FoldCornerRadiusPx, 0.0, 0.001);
            AetherSpinner foldOverride = new AetherSpinner(AetherSpinnerVariant.Fold, light);
            foldOverride.SetRadiusModeOverride(AetherRadiusMode.None);
            Close(h, "spinner.fold.localRadiusOverride", foldOverride.FoldCornerRadiusPx, 0.0, 0.001);

            AetherTheme darkBlush = AetherTheme.Dark().WithPalette(AetherPaletteName.Blush);
            spinner.SetTheme(darkBlush);
            EqualRoleColor(h, "spinner.theme.ink", spinner.InkColor, darkBlush, AetherColorRole.Primary);
            spinner.SetColorOverride(AetherColorRole.Primary, "#ff0000");
            EqualColor(h, "spinner.color.localOverride", spinner.InkColor, "#ff0000");
            spinner.ClearLocalOverrides();
            EqualRoleColor(h, "spinner.color.restored", spinner.InkColor, darkBlush, AetherColorRole.Primary);
        }

        private static bool MeshesEqual(AetherMeshData a, AetherMeshData b)
        {
            if (a.VertexCount != b.VertexCount || a.IndexCount != b.IndexCount)
            {
                return false;
            }
            for (int i = 0; i < a.VertexCount; i++)
            {
                Vertex va = a.Vertices[i];
                Vertex vb = b.Vertices[i];
                if ((va.position - vb.position).sqrMagnitude > 1e-8f || va.tint.r != vb.tint.r
                    || va.tint.g != vb.tint.g || va.tint.b != vb.tint.b || va.tint.a != vb.tint.a)
                {
                    return false;
                }
            }
            for (int i = 0; i < a.IndexCount; i++)
            {
                if (a.Indices[i] != b.Indices[i])
                {
                    return false;
                }
            }
            return true;
        }

        private static bool MeshesDiffer(AetherMeshData a, AetherMeshData b)
        {
            return !MeshesEqual(a, b);
        }

        private static void EqualInt(AetherTestHarness h, string name, int actual, int expected)
        {
            h.EqualInt(name, actual, expected);
        }

        private static void EqualBool(AetherTestHarness h, string name, bool actual, bool expected = true)
        {
            h.EqualBool(name, actual, expected);
        }

        private static void EqualString(AetherTestHarness h, string name, string actual, string expected)
        {
            h.EqualString(name, actual, expected);
        }

        private static void Close(AetherTestHarness h, string name, double actual, double expected, double tolerance = 1e-3)
        {
            h.Close(name, actual, expected, tolerance);
        }

        private static void Check(AetherTestHarness h, string name, bool condition, string detail = null)
        {
            h.Check(name, condition, detail);
        }

        private static void EqualColor(AetherTestHarness h, string name, Color actual, string expectedHex)
        {
            h.EqualColor(name, actual, expectedHex);
        }

        private static void EqualColorAlpha(AetherTestHarness h, string name, Color actual, string expectedHex, float expectedAlpha, float tolerance = 0.01f)
        {
            h.EqualColorAlpha(name, actual, expectedHex, expectedAlpha, tolerance);
        }

        private static void EqualRoleColor(AetherTestHarness h, string name, Color actual, AetherTheme theme, AetherColorRole role)
        {
            h.EqualRoleColor(name, actual, theme, role);
        }

        private static void EqualRoleColorAlpha(AetherTestHarness h, string name, Color actual, AetherTheme theme, AetherColorRole role, float expectedAlpha)
        {
            h.EqualRoleColorAlpha(name, actual, theme, role, expectedAlpha);
        }
    }
}
