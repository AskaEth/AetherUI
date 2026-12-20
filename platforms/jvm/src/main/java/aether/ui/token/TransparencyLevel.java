/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

/**
 * Global transparency profile axis: mica / frosted / ultra plus the reduced accessibility fallback.
 * Values come from tokens.transparencyLevels and tokens.reducedTransparency.
 */
public enum TransparencyLevel {
    MICA("mica", "默认 · 云母", "Mica · Default",
            0.94, 0.94, 0.78, 0.84, 0.68, 0.76,
            0.84, 0.88, 0.86, 0.86, 0.84, 0.84,
            0.76, 0.82, 0.72, 0.76, 0.12, 0.14,
            0.12, 0.05, 0.14, 0.42),
    FROSTED("frosted", "半透明磨砂", "Frosted",
            0.90, 0.92, 0.52, 0.62, 0.42, 0.54,
            0.65, 0.72, 0.64, 0.70, 0.62, 0.66,
            0.58, 0.64, 0.48, 0.56, 0.08, 0.10,
            0.10, 0.04, 0.12, 0.34),
    ULTRA("ultra", "超高透明磨砂", "Ultra-clear frosted",
            0.82, 0.86, 0.28, 0.38, 0.20, 0.30,
            0.40, 0.46, 0.38, 0.44, 0.36, 0.42,
            0.36, 0.42, 0.28, 0.34, 0.06, 0.07,
            0.08, 0.03, 0.10, 0.26),
    REDUCED("reduced", "降低透明", "Reduced transparency",
            1.0, 1.0, 1.0, 1.0, 1.0, 1.0,
            1.0, 1.0, 1.0, 1.0, 1.0, 1.0,
            1.0, 1.0, 1.0, 1.0, 0.12, 0.14,
            0.12, 0.05, 0.14, 0.42);

    private final String key;
    private final String labelZh;
    private final String labelEn;
    private final double lightSoft;
    private final double darkSoft;
    private final double lightFrosted;
    private final double darkFrosted;
    private final double lightGlass;
    private final double darkGlass;
    private final double lightAction;
    private final double darkAction;
    private final double lightStatus;
    private final double darkStatus;
    private final double lightTrack;
    private final double darkTrack;
    private final double lightTableHead;
    private final double darkTableHead;
    private final double lightTableRow;
    private final double darkTableRow;
    private final double lightTableHover;
    private final double darkTableHover;
    private final double washStart;
    private final double washMiddle;
    private final double washEnd;
    private final double dialogBackdrop;

    TransparencyLevel(String key, String labelZh, String labelEn,
                      double lightSoft, double darkSoft,
                      double lightFrosted, double darkFrosted,
                      double lightGlass, double darkGlass,
                      double lightAction, double darkAction,
                      double lightStatus, double darkStatus,
                      double lightTrack, double darkTrack,
                      double lightTableHead, double darkTableHead,
                      double lightTableRow, double darkTableRow,
                      double lightTableHover, double darkTableHover,
                      double washStart, double washMiddle, double washEnd,
                      double dialogBackdrop) {
        this.key = key;
        this.labelZh = labelZh;
        this.labelEn = labelEn;
        this.lightSoft = lightSoft;
        this.darkSoft = darkSoft;
        this.lightFrosted = lightFrosted;
        this.darkFrosted = darkFrosted;
        this.lightGlass = lightGlass;
        this.darkGlass = darkGlass;
        this.lightAction = lightAction;
        this.darkAction = darkAction;
        this.lightStatus = lightStatus;
        this.darkStatus = darkStatus;
        this.lightTrack = lightTrack;
        this.darkTrack = darkTrack;
        this.lightTableHead = lightTableHead;
        this.darkTableHead = darkTableHead;
        this.lightTableRow = lightTableRow;
        this.darkTableRow = darkTableRow;
        this.lightTableHover = lightTableHover;
        this.darkTableHover = darkTableHover;
        this.washStart = washStart;
        this.washMiddle = washMiddle;
        this.washEnd = washEnd;
        this.dialogBackdrop = dialogBackdrop;
    }

    public static TransparencyLevel defaultLevel() {
        return MICA;
    }

    public String key() {
        return key;
    }

    public String labelZh() {
        return labelZh;
    }

    public String labelEn() {
        return labelEn;
    }

    public boolean isReduced() {
        return this == REDUCED;
    }

    public double softOpacity(ThemeMode mode) {
        return mode == ThemeMode.DARK ? darkSoft : lightSoft;
    }

    public double frostedOpacity(ThemeMode mode) {
        return mode == ThemeMode.DARK ? darkFrosted : lightFrosted;
    }

    public double glassOpacity(ThemeMode mode) {
        return mode == ThemeMode.DARK ? darkGlass : lightGlass;
    }

    public double actionOpacity(ThemeMode mode) {
        return mode == ThemeMode.DARK ? darkAction : lightAction;
    }

    public double statusOpacity(ThemeMode mode) {
        return mode == ThemeMode.DARK ? darkStatus : lightStatus;
    }

    public double trackOpacity(ThemeMode mode) {
        return mode == ThemeMode.DARK ? darkTrack : lightTrack;
    }

    /** tokens.transparencyLevels.levels.*.stateOpacity.tableHead */
    public double tableHeadOpacity(ThemeMode mode) {
        return mode == ThemeMode.DARK ? darkTableHead : lightTableHead;
    }

    /** tokens.transparencyLevels.levels.*.stateOpacity.tableRow */
    public double tableRowOpacity(ThemeMode mode) {
        return mode == ThemeMode.DARK ? darkTableRow : lightTableRow;
    }

    /** tokens.transparencyLevels.levels.*.stateOpacity.tableHover */
    public double tableHoverOpacity(ThemeMode mode) {
        return mode == ThemeMode.DARK ? darkTableHover : lightTableHover;
    }

    public double washStartOpacity() {
        return washStart;
    }

    public double washMiddleOpacity() {
        return washMiddle;
    }

    public double washEndOpacity() {
        return washEnd;
    }

    public double dialogBackdropOpacity() {
        return dialogBackdrop;
    }

    public static TransparencyLevel fromKey(String key) {
        if (key != null) {
            for (TransparencyLevel level : values()) {
                if (level.key.equalsIgnoreCase(key)) {
                    return level;
                }
            }
        }
        return MICA;
    }
}
