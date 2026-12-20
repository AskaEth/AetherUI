/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.render;

import aether.ui.token.Motion;

/** Cubic-bezier evaluation for the shared motion curves. */
public final class Easing {
    private Easing() {}

    public static double cubicBezier(double x1, double y1, double x2, double y2, double x) {
        if (x <= 0.0) return 0.0;
        if (x >= 1.0) return 1.0;
        double t = x;
        for (int i = 0; i < 8; i++) {
            double xEst = sample(x1, x2, t);
            double dx = derivative(x1, x2, t);
            if (Math.abs(xEst - x) < 1e-6) {
                break;
            }
            if (Math.abs(dx) < 1e-6) {
                break;
            }
            double next = t - (xEst - x) / dx;
            if (next < 0.0 || next > 1.0) {
                t = x;
                break;
            }
            t = next;
        }
        if (Math.abs(sample(x1, x2, t) - x) > 1e-4) {
            double lo = 0.0;
            double hi = 1.0;
            for (int i = 0; i < 40; i++) {
                double mid = (lo + hi) / 2.0;
                if (sample(x1, x2, mid) < x) {
                    lo = mid;
                } else {
                    hi = mid;
                }
            }
            t = (lo + hi) / 2.0;
        }
        return sample(y1, y2, t);
    }

    public static double ease(double t) {
        double[] c = Motion.EASE;
        return cubicBezier(c[0], c[1], c[2], c[3], t);
    }

    public static double releaseEase(double t) {
        double[] c = Motion.RELEASE_EASE;
        return cubicBezier(c[0], c[1], c[2], c[3], t);
    }

    private static double sample(double a1, double a2, double t) {
        double u = 1.0 - t;
        return 3 * u * u * t * a1 + 3 * u * t * t * a2 + t * t * t;
    }

    private static double derivative(double a1, double a2, double t) {
        double u = 1.0 - t;
        return 3 * u * u * a1 + 6 * u * t * (a2 - a1) + 3 * t * t * (1 - a2);
    }
}
