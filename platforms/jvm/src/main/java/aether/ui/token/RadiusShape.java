/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

/**
 * Shape buckets used by radiusModes resolution.
 * default uses the component's own geometry (radius.xl / md / sm),
 * subtle uses 10 / 6 / 3, none uses 0.
 */
public enum RadiusShape {
    PANEL,
    CONTROL,
    MICRO;

    public int radius(RadiusMode mode) {
        return switch (mode) {
            case DEFAULT -> switch (this) {
                case PANEL -> Tokens.RADIUS_XL;
                case CONTROL -> Tokens.RADIUS_MD;
                case MICRO -> Tokens.RADIUS_SM;
            };
            case SUBTLE -> switch (this) {
                case PANEL -> Tokens.RADIUS_SUBTLE_PANEL;
                case CONTROL -> Tokens.RADIUS_SUBTLE_CONTROL;
                case MICRO -> Tokens.RADIUS_SUBTLE_MICRO;
            };
            case NONE -> Tokens.RADIUS_NONE;
        };
    }
}
