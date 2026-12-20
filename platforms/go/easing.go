// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import "math"

// CubicBezier evaluates a cubic-bezier curve with control points (p1x, p1y, p2x, p2y)
// for progress x in 0..1.
func CubicBezier(p1x, p1y, p2x, p2y, x float64) float64 {
	if x <= 0 {
		return 0
	}
	if x >= 1 {
		return 1
	}
	t := x
	for i := 0; i < 8; i++ {
		xEst := bezierSample(p1x, p2x, t)
		dx := bezierDerivative(p1x, p2x, t)
		if math.Abs(xEst-x) < 1e-6 {
			break
		}
		if math.Abs(dx) < 1e-6 {
			break
		}
		next := t - (xEst-x)/dx
		if next < 0 || next > 1 {
			t = x
			break
		}
		t = next
	}
	if math.Abs(bezierSample(p1x, p2x, t)-x) > 1e-4 {
		lo, hi := 0.0, 1.0
		for i := 0; i < 40; i++ {
			mid := (lo + hi) / 2
			if bezierSample(p1x, p2x, mid) < x {
				lo = mid
			} else {
				hi = mid
			}
		}
		t = (lo + hi) / 2
	}
	return bezierSample(p1y, p2y, t)
}

// Ease evaluates tokens.motion.ease.
func Ease(t float64) float64 {
	return CubicBezier(MotionEase[0], MotionEase[1], MotionEase[2], MotionEase[3], t)
}

// ReleaseEase evaluates tokens.motion.press.releaseEase.
func ReleaseEase(t float64) float64 {
	return CubicBezier(MotionReleaseEase[0], MotionReleaseEase[1], MotionReleaseEase[2], MotionReleaseEase[3], t)
}

func bezierSample(a1, a2, t float64) float64 {
	u := 1.0 - t
	return 3*u*u*t*a1 + 3*u*t*t*a2 + t*t*t
}

func bezierDerivative(a1, a2, t float64) float64 {
	u := 1.0 - t
	return 3*u*u*a1 + 6*u*t*(a2-a1) + 3*t*t*(1-a2)
}
