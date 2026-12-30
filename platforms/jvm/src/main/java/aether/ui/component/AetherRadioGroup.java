/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.token.Tokens;

import java.awt.Component;
import java.awt.Dimension;
import java.awt.Insets;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;

/**
 * Mutual-exclusion group for {@link AetherRadio}; selecting one radio clears the others.
 * The group also offers an orientation (horizontal by default, vertical stacks radios in
 * a column) and a simple stack layout helper for hosts using absolute positioning.
 */
public final class AetherRadioGroup {
    private final List<AetherRadio> radios = new CopyOnWriteArrayList<>();
    private Orientation orientation = Orientation.HORIZONTAL;
    private int gap = Tokens.SPACING[1];

    public void add(AetherRadio radio) {
        Objects.requireNonNull(radio, "radio");
        if (radios.contains(radio)) {
            return;
        }
        radios.add(radio);
        radio.attachGroup(this);
        if (radio.isSelected()) {
            ensureSingleSelection(radio, false);
        }
    }

    public void remove(AetherRadio radio) {
        if (radios.remove(radio)) radio.detachGroup(this);
    }

    public List<AetherRadio> radios() {
        return List.copyOf(radios);
    }

    public Orientation orientation() {
        return orientation;
    }

    public void setOrientation(Orientation orientation) {
        this.orientation = Objects.requireNonNull(orientation, "orientation");
    }

    public void setOrientation(String orientationKey) {
        setOrientation(Orientation.fromKey(orientationKey));
    }

    public int gap() {
        return gap;
    }

    public void setGap(int gap) {
        this.gap = Math.max(0, gap);
    }

    public Dimension preferredSize() {
        Insets insets = new Insets(0, 0, 0, 0);
        return preferredSize(insets);
    }

    private Dimension preferredSize(Insets insets) {
        if (radios.isEmpty()) {
            return new Dimension(0, 0);
        }
        if (orientation == Orientation.VERTICAL) {
            int width = 0;
            int height = 0;
            for (int i = 0; i < radios.size(); i++) {
                Dimension pref = radios.get(i).getPreferredSize();
                width = Math.max(width, pref.width);
                if (i > 0) {
                    height += gap;
                }
                height += pref.height;
            }
            return new Dimension(width + insets.left + insets.right,
                    height + insets.top + insets.bottom);
        }
        int width = 0;
        int height = 0;
        for (int i = 0; i < radios.size(); i++) {
            Dimension pref = radios.get(i).getPreferredSize();
            if (i > 0) {
                width += gap;
            }
            width += pref.width;
            height = Math.max(height, pref.height);
        }
        return new Dimension(width + insets.left + insets.right,
                height + insets.top + insets.bottom);
    }

    /**
     * Positions the radios inside {@code container} using the group's orientation, gap and
     * left/top alignment. Vertical stacks clamp each radio to the available width so narrow
     * containers do not overflow; horizontal wraps to new rows.
     */
    public void layout(Component container) {
        if (container == null || radios.isEmpty()) {
            return;
        }
        Insets insets = container instanceof javax.swing.JComponent jc
                ? jc.getInsets() : new Insets(0, 0, 0, 0);
        int availableWidth;
        if (container.getWidth() > 0) {
            availableWidth = Math.max(0, container.getWidth() - insets.left - insets.right);
        } else {
            availableWidth = Math.max(0, preferredSize(insets).width - insets.left - insets.right);
        }
        int x0 = insets.left;
        int y0 = insets.top;
        if (orientation == Orientation.VERTICAL) {
            int y = y0;
            for (AetherRadio radio : radios) {
                Dimension pref = radio.getPreferredSize();
                int width = Math.min(pref.width, availableWidth);
                radio.setBounds(x0, y, Math.max(0, width), pref.height);
                y += pref.height + gap;
            }
            return;
        }
        int x = x0;
        int y = y0;
        int rowHeight = 0;
        for (AetherRadio radio : radios) {
            Dimension pref = radio.getPreferredSize();
            if (x > x0 && x + pref.width > x0 + availableWidth && availableWidth > 0) {
                x = x0;
                y += rowHeight + gap;
                rowHeight = 0;
            }
            int width = Math.min(pref.width, availableWidth);
            radio.setBounds(x, y, Math.max(0, width), pref.height);
            x += pref.width + gap;
            rowHeight = Math.max(rowHeight, pref.height);
        }
    }

    public AetherRadio selectedRadio() {
        for (AetherRadio radio : radios) {
            if (radio.isSelected()) {
                return radio;
            }
        }
        return null;
    }

    void ensureSingleSelection(AetherRadio selected, boolean animate) {
        for (AetherRadio radio : radios) {
            if (radio != selected && radio.isSelected()) {
                radio.clearSelectedByGroup(animate);
            }
        }
    }
}
