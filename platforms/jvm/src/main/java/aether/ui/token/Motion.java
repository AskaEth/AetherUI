/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

/** Motion constants from tokens.motion. Durations are milliseconds. */
public final class Motion {
    public static final int FAST_MS = 140;
    public static final int SLOW_MS = 220;
    public static final int REDUCED_MS = 0;
    public static final double[] EASE = {0.2, 0.8, 0.2, 1.0};

    public static final double PRESS_SCALE = 0.98;
    public static final int PRESS_DURATION_MS = 80;
    public static final double[] RELEASE_EASE = {0.22, 1.4, 0.42, 1.0};

    private Motion() {}

    public static int fastMs(boolean reducedMotion) {
        return reducedMotion ? REDUCED_MS : FAST_MS;
    }

    public static int slowMs(boolean reducedMotion) {
        return reducedMotion ? REDUCED_MS : SLOW_MS;
    }

    public static int pressDurationMs(boolean reducedMotion) {
        return reducedMotion ? REDUCED_MS : PRESS_DURATION_MS;
    }

    public static double pressScale(boolean reducedMotion) {
        return reducedMotion ? 1.0 : PRESS_SCALE;
    }

    public static double[] ease() {
        return EASE.clone();
    }

    public static double[] releaseEase() {
        return RELEASE_EASE.clone();
    }
}
