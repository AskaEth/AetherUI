# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

import os
import sys
import unittest

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

from aether_ui import (
    RADIUS_LG,
    RADIUS_SM,
    RADIUS_SUBTLE_CONTROL,
    RADIUS_SUBTLE_PANEL,
    SPACING,
    AetherSkeleton,
    AetherSpinner,
    Canvas,
    ColorRole,
    ContainerMode,
    NewSkeleton,
    NewSpinner,
    RadiusMode,
    Rect,
    SkeletonKind,
    SpinnerVariant,
    SurfaceMode,
    TransparencyLevel,
    default_theme,
    skeleton_kind_from_key,
    skeleton_radius,
    spinner_stroke_for_size,
    spinner_variant_from_key,
)
from aether_ui import skeleton as SK
from aether_ui import spinner as SP


def new_canvas(w, h):
    return Canvas(w, h)


def diff_pixels(a, b):
    if a.width != b.width or a.height != b.height:
        return -1
    diff = 0
    da, db = a.data, b.data
    for i in range(0, len(da), 4):
        if (
            abs(da[i] - db[i]) > 2
            or abs(da[i + 1] - db[i + 1]) > 2
            or abs(da[i + 2] - db[i + 2]) > 2
            or abs(da[i + 3] - db[i + 3]) > 2
        ):
            diff += 1
    return diff


def max_alpha(canvas):
    return max(canvas.data[3::4]) if canvas.data else 0


def alpha_of(canvas, x, y):
    return canvas.get(x, y).a


def near(a, b, tol):
    return (
        abs(a.r - b.r) <= tol
        and abs(a.g - b.g) <= tol
        and abs(a.b - b.b) <= tol
    )


def count_near(canvas, want, tol, min_alpha=64):
    count = 0
    for y in range(canvas.height):
        for x in range(canvas.width):
            pixel = canvas.get(x, y)
            if pixel.a >= min_alpha and near(pixel, want, tol):
                count += 1
    return count


def count_near_opaque(canvas, want, tol):
    return count_near(canvas, want, tol, min_alpha=250)


class SkeletonTest(unittest.TestCase):
    def test_kind_mapping_and_preferred_sizes(self):
        theme = default_theme()
        s = NewSkeleton(theme, SkeletonKind.BLOCK)
        self.assertIsInstance(s, AetherSkeleton)
        self.assertEqual(SkeletonKind.TEXT.key, "text")
        self.assertEqual(SkeletonKind.BLOCK.key, "block")
        self.assertEqual(SkeletonKind.CIRCLE.key, "circle")
        self.assertEqual(skeleton_kind_from_key("text"), SkeletonKind.TEXT)
        self.assertEqual(skeleton_kind_from_key(" BLOCK "), SkeletonKind.BLOCK)
        self.assertEqual(skeleton_kind_from_key("circle"), SkeletonKind.CIRCLE)
        self.assertEqual(skeleton_kind_from_key("bogus"), SkeletonKind.TEXT)

        text = AetherSkeleton(theme, SkeletonKind.TEXT)
        block = AetherSkeleton(theme, SkeletonKind.BLOCK)
        circle = AetherSkeleton(theme, SkeletonKind.CIRCLE)
        self.assertEqual(text.preferred_size(), (192, 12))
        self.assertEqual(block.preferred_size(), (240, 120))
        self.assertEqual(circle.preferred_size(), (40, 40))
        self.assertEqual(text.effective_kind(), SkeletonKind.TEXT)
        invalid = AetherSkeleton(theme, 99)
        self.assertEqual(invalid.effective_kind(), SkeletonKind.TEXT)
        self.assertEqual(AetherSkeleton(theme, "circle").effective_kind(), SkeletonKind.TEXT)

        circle.width = 64
        self.assertEqual(circle.preferred_size(), (64, 64))
        circle.width = 0
        circle.height = 48
        self.assertEqual(circle.preferred_size(), (48, 48))
        circle.height = 0
        circle.width = 0
        block.width = 180
        block.height = 72
        self.assertEqual(block.preferred_size(), (180, 72))

        self.assertEqual(SK.SKELETON_TEXT_WIDTH, SPACING[6] * 4)
        self.assertEqual(SK.SKELETON_TEXT_HEIGHT, 12)
        self.assertEqual(SK.SKELETON_BLOCK_WIDTH, SPACING[6] * 5)
        self.assertEqual(SK.SKELETON_BLOCK_HEIGHT, 120)
        self.assertEqual(SK.SKELETON_CIRCLE_SIZE, 40)
        self.assertEqual(SK.SKELETON_SHIMMER_DURATION_MS, 1600)
        self.assertAlmostEqual(SK.SKELETON_SHIMMER_PEAK_ALPHA, 0.09)
        self.assertEqual(skeleton_radius(SkeletonKind.TEXT, RadiusMode.DEFAULT, 192, 12), RADIUS_SM)
        self.assertEqual(
            skeleton_radius(SkeletonKind.TEXT, RadiusMode.SUBTLE, 192, 12), RADIUS_SUBTLE_CONTROL
        )
        self.assertEqual(skeleton_radius(SkeletonKind.TEXT, RadiusMode.NONE, 192, 12), 0.0)
        self.assertEqual(
            skeleton_radius(SkeletonKind.BLOCK, RadiusMode.DEFAULT, 240, 120), RADIUS_LG
        )
        self.assertEqual(
            skeleton_radius(SkeletonKind.BLOCK, RadiusMode.SUBTLE, 240, 120), RADIUS_SUBTLE_PANEL
        )
        self.assertEqual(skeleton_radius(SkeletonKind.BLOCK, RadiusMode.NONE, 240, 120), 0.0)
        self.assertEqual(skeleton_radius(SkeletonKind.CIRCLE, RadiusMode.NONE, 40, 40), 20.0)

    def test_render_fills_radius_buckets_and_shimmer(self):
        theme = default_theme()
        text = NewSkeleton(theme, SkeletonKind.TEXT)
        block = NewSkeleton(theme, SkeletonKind.BLOCK)
        circle = NewSkeleton(theme, SkeletonKind.CIRCLE)
        for skeleton in (text, block, circle):
            w, h = skeleton.preferred_size()
            skeleton.rect = Rect(0, 0, w, h)
            img = new_canvas(w, h)
            skeleton.draw(img)
            center = img.get(w // 2, h // 2)
            self.assertTrue(near(center, theme.color(ColorRole.SOFT), 2))
            self.assertEqual(center.a, 255)
            self.assertLessEqual(alpha_of(img, 0, 0), 80)

        circle.rect = Rect(0, 0, 40, 40)
        circle.set_radius_mode_override(RadiusMode.NONE)
        circle_img = new_canvas(40, 40)
        circle.draw(circle_img)
        self.assertLessEqual(alpha_of(circle_img, 0, 0), 80)
        self.assertTrue(near(circle_img.get(20, 20), theme.color(ColorRole.SOFT), 2))

        # Block radius buckets: default > subtle > none in corner coverage.
        block.rect = Rect(0, 0, 240, 120)
        default_block = new_canvas(240, 120)
        block.draw(default_block)
        block.set_radius_mode_override(RadiusMode.SUBTLE)
        subtle_block = new_canvas(240, 120)
        block.draw(subtle_block)
        block.set_radius_mode_override(RadiusMode.NONE)
        square_block = new_canvas(240, 120)
        block.draw(square_block)
        self.assertGreater(alpha_of(subtle_block, 4, 4), alpha_of(default_block, 4, 4))
        self.assertGreater(
            alpha_of(square_block, 1, 1), alpha_of(subtle_block, 1, 1) + 80
        )
        block.set_radius_mode_override(None)
        text.rect = Rect(0, 0, 192, 12)
        default_text = new_canvas(192, 12)
        text.draw(default_text)
        text.set_radius_mode_override(RadiusMode.NONE)
        square_text = new_canvas(192, 12)
        text.draw(square_text)
        self.assertGreater(alpha_of(square_text, 0, 0), alpha_of(default_text, 0, 0) + 80)
        text.set_radius_mode_override(None)

        # Shimmer progress moves a diagonal highlight sweep.
        shimmer = AetherSkeleton(theme, SkeletonKind.BLOCK)
        shimmer.rect = Rect(0, 0, 240, 120)
        p0 = new_canvas(240, 120)
        shimmer.shimmer_progress = 0
        shimmer.draw(p0)
        shimmer.set_shimmer_progress(0.5)
        self.assertAlmostEqual(shimmer.shimmer_progress, 0.5)
        p_mid = new_canvas(240, 120)
        shimmer.draw(p_mid)
        self.assertGreater(diff_pixels(p0, p_mid), 20)
        shimmer.set_shimmer_progress(0.25)
        p25 = new_canvas(240, 120)
        shimmer.draw(p25)
        shimmer.set_shimmer_progress(0.75)
        p75 = new_canvas(240, 120)
        shimmer.draw(p75)
        self.assertGreater(diff_pixels(p25, p75), 20)
        shimmer.set_shimmer_progress(5)
        self.assertEqual(shimmer.shimmer_progress, 1.0)
        shimmer.set_shimmer_progress(-2)
        self.assertEqual(shimmer.shimmer_progress, 0.0)

        # ReducedMotion keeps a static flat placeholder independent of shimmer.
        reduced = AetherSkeleton(theme.with_reduced_motion(True), SkeletonKind.BLOCK)
        reduced.rect = Rect(0, 0, 240, 120)
        reduced.shimmer_progress = 0.5
        r_mid = new_canvas(240, 120)
        reduced.draw(r_mid)
        reduced.shimmer_progress = 0
        r_zero = new_canvas(240, 120)
        reduced.draw(r_zero)
        self.assertEqual(diff_pixels(r_mid, r_zero), 0)
        self.assertGreater(count_near_opaque(r_mid, theme.color(ColorRole.SOFT), 2), 1000)
        self.assertGreater(diff_pixels(r_mid, p_mid), 20)

    def test_local_overrides_reduced_fallback_and_flat_container(self):
        blur_theme = default_theme().with_backdrop_blur_available(True)
        thin = AetherSkeleton(blur_theme, SkeletonKind.BLOCK)
        thin.rect = Rect(0, 0, 240, 120)
        thin_img = new_canvas(240, 120)
        thin.draw(thin_img)
        thin_alpha = alpha_of(thin_img, 120, 60)
        self.assertGreater(thin_alpha, 0)
        self.assertLess(thin_alpha, 255)
        thin.set_surface_mode_override(SurfaceMode.SOLID)
        solid_img = new_canvas(240, 120)
        thin.draw(solid_img)
        self.assertEqual(alpha_of(solid_img, 120, 60), 255)
        thin.set_surface_mode_override(None)
        thin.set_transparency_override(TransparencyLevel.REDUCED)
        reduced_level_img = new_canvas(240, 120)
        thin.draw(reduced_level_img)
        self.assertEqual(alpha_of(reduced_level_img, 120, 60), 255)
        thin.set_transparency_override(None)
        reduced_theme = AetherSkeleton(blur_theme.with_reduced_transparency(True), SkeletonKind.BLOCK)
        reduced_theme.rect = Rect(0, 0, 240, 120)
        rt_img = new_canvas(240, 120)
        reduced_theme.draw(rt_img)
        self.assertEqual(alpha_of(rt_img, 120, 60), 255)

        # Flat element paints no container shell; local container override changes nothing.
        flat = AetherSkeleton(default_theme(), SkeletonKind.BLOCK)
        flat.rect = Rect(0, 0, 240, 120)
        off_img = new_canvas(240, 120)
        flat.draw(off_img)
        flat.set_container_mode_override(ContainerMode.ON)
        on_img = new_canvas(240, 120)
        flat.draw(on_img)
        self.assertEqual(diff_pixels(off_img, on_img), 0)
        self.assertEqual(alpha_of(on_img, 0, 0), 0)


class SpinnerTest(unittest.TestCase):
    def test_variant_mapping_strokes_and_preferred_size(self):
        theme = default_theme()
        s = NewSpinner(theme, SpinnerVariant.PRISM)
        self.assertIsInstance(s, AetherSpinner)
        for variant, key in (
            (SpinnerVariant.ORBIT, "orbit"),
            (SpinnerVariant.PRISM, "prism"),
            (SpinnerVariant.FOLD, "fold"),
            (SpinnerVariant.ECHO, "echo"),
        ):
            self.assertEqual(variant.key, key)
            self.assertEqual(spinner_variant_from_key(key), variant)
            self.assertEqual(spinner_variant_from_key(" " + key.upper() + " "), variant)
        self.assertEqual(spinner_variant_from_key("bogus"), SpinnerVariant.ORBIT)
        self.assertEqual(s.effective_variant(), SpinnerVariant.PRISM)
        invalid = AetherSpinner(theme, 99)
        self.assertEqual(invalid.effective_variant(), SpinnerVariant.ORBIT)

        self.assertEqual(SP.SPINNER_DEFAULT_SIZE, 24)
        self.assertEqual(SP.SPINNER_SMALL_SIZE, 16)
        self.assertEqual(SP.SPINNER_LARGE_SIZE, 32)
        self.assertEqual(SP.SPINNER_DEFAULT_STROKE, 3)
        self.assertEqual(SP.SPINNER_SMALL_STROKE, 2)
        self.assertEqual(SP.SPINNER_LARGE_STROKE, 4)
        self.assertEqual(SP.SPINNER_SPIN_CYCLE_MS, 900)
        self.assertEqual(SP.SPINNER_ORBIT_CYCLE_MS, 1300)
        self.assertEqual(SP.SPINNER_PRISM_CYCLE_MS, 1700)
        self.assertEqual(SP.SPINNER_FOLD_CYCLE_MS, 1250)
        self.assertEqual(SP.SPINNER_ECHO_CYCLE_MS, 1600)
        self.assertEqual(spinner_stroke_for_size(16), 2)
        self.assertEqual(spinner_stroke_for_size(24), 3)
        self.assertEqual(spinner_stroke_for_size(32), 4)
        self.assertEqual(spinner_stroke_for_size(40), 5)
        self.assertEqual(spinner_stroke_for_size(4), 1)

        small = AetherSpinner(theme, SpinnerVariant.ORBIT)
        small.set_size(16)
        self.assertEqual(small.preferred_size(), (16, 16))
        self.assertEqual(small.stroke_width, 2)
        large = AetherSpinner(theme, SpinnerVariant.ECHO)
        large.set_size(32)
        self.assertEqual(large.preferred_size(), (32, 32))
        self.assertEqual(large.stroke_width, 4)
        small.set_size(0)
        self.assertEqual(small.size, 24)
        self.assertEqual(small.stroke_width, 3)
        self.assertEqual(small.effective_stroke(), 3.0)

    def test_render_variants_angle_progress_and_reduced_motion(self):
        theme = default_theme()
        variants = (
            SpinnerVariant.ORBIT,
            SpinnerVariant.PRISM,
            SpinnerVariant.FOLD,
            SpinnerVariant.ECHO,
        )
        for variant in variants:
            name = variant.key
            s = NewSpinner(theme, variant)
            w, h = s.preferred_size()
            self.assertEqual((w, h), (24, 24), name)
            s.rect = Rect(0, 0, w, h)
            base = new_canvas(w, h)
            s.draw(base)
            self.assertGreater(max_alpha(base), 0, name)
            self.assertGreater(
                count_near(base, theme.color(ColorRole.PRIMARY), 45, 30), 4, name
            )

            s.angle = 0
            s.progress = 0.25
            a0 = new_canvas(w, h)
            s.draw(a0)
            s.angle = 120
            a120 = new_canvas(w, h)
            s.draw(a120)
            self.assertGreater(diff_pixels(a0, a120), 2, name)

            s.angle = 0
            s.progress = 0
            pr0 = new_canvas(w, h)
            s.draw(pr0)
            s.progress = 0.5
            pr_mid = new_canvas(w, h)
            s.draw(pr_mid)
            self.assertGreater(diff_pixels(pr0, pr_mid), 4, name)

            reduced = AetherSpinner(theme.with_reduced_motion(True), variant)
            reduced.rect = Rect(0, 0, w, h)
            reduced.angle = 130
            reduced.progress = 0.7
            r1 = new_canvas(w, h)
            reduced.draw(r1)
            reduced.angle = 0
            reduced.progress = 0
            r0 = new_canvas(w, h)
            reduced.draw(r0)
            self.assertEqual(diff_pixels(r1, r0), 0, name)
            self.assertEqual(reduced.effective_angle(), 0.0)
            self.assertEqual(reduced.effective_progress(), 0.0)
            self.assertGreater(
                count_near(r1, theme.color(ColorRole.PRIMARY), 45, 30), 2, name
            )

    def test_local_overrides_reduced_fallback_fold_radius_and_empty_rect(self):
        theme = default_theme()
        variants = (
            SpinnerVariant.ORBIT,
            SpinnerVariant.PRISM,
            SpinnerVariant.FOLD,
            SpinnerVariant.ECHO,
        )
        blur_theme = default_theme().with_backdrop_blur_available(True)
        for variant in variants:
            name = variant.key
            thin = AetherSpinner(blur_theme, variant)
            thin.rect = Rect(0, 0, 24, 24)
            thin.progress = 0
            thin_img = new_canvas(24, 24)
            thin.draw(thin_img)
            thin_max = max_alpha(thin_img)
            self.assertGreater(thin_max, 0, name)
            self.assertLess(thin_max, 255, name)
            thin.set_surface_mode_override(SurfaceMode.SOLID)
            solid_img = new_canvas(24, 24)
            thin.draw(solid_img)
            self.assertGreater(max_alpha(solid_img), thin_max, name)
            thin.set_surface_mode_override(None)
            thin.set_transparency_override(TransparencyLevel.REDUCED)
            level_img = new_canvas(24, 24)
            thin.draw(level_img)
            self.assertGreater(max_alpha(level_img), thin_max, name)
            thin.set_transparency_override(None)
            reduced_theme = AetherSpinner(
                blur_theme.with_reduced_transparency(True), variant
            )
            reduced_theme.rect = Rect(0, 0, 24, 24)
            rt_img = new_canvas(24, 24)
            reduced_theme.draw(rt_img)
            self.assertGreater(max_alpha(rt_img), thin_max, name)

        # Fold panels follow the MICRO radius bucket so local radius overrides change corners.
        fold = AetherSpinner(theme, SpinnerVariant.FOLD)
        fold.rect = Rect(0, 0, 24, 24)
        default_fold = new_canvas(24, 24)
        fold.draw(default_fold)
        fold.set_radius_mode_override(RadiusMode.NONE)
        square_fold = new_canvas(24, 24)
        fold.draw(square_fold)
        self.assertGreater(alpha_of(square_fold, 0, 0), alpha_of(default_fold, 0, 0) + 20)
        fold.set_radius_mode_override(RadiusMode.SUBTLE)
        subtle_fold = new_canvas(24, 24)
        fold.draw(subtle_fold)
        self.assertGreater(diff_pixels(default_fold, subtle_fold), 2)

        # Flat element paints no container shell; local override changes nothing.
        flat = AetherSpinner(default_theme(), SpinnerVariant.ECHO)
        flat.rect = Rect(0, 0, 24, 24)
        off_img = new_canvas(24, 24)
        flat.draw(off_img)
        flat.set_container_mode_override(ContainerMode.ON)
        on_img = new_canvas(24, 24)
        flat.draw(on_img)
        self.assertEqual(diff_pixels(off_img, on_img), 0)

        empty = AetherSpinner(theme, SpinnerVariant.PRISM)
        empty.draw(new_canvas(10, 10))
        self.assertEqual((empty.rect.w, empty.rect.h), (24, 24))


if __name__ == "__main__":
    unittest.main()
