/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.token.AetherTheme;
import aether.ui.token.Tokens;

import java.awt.Component;
import java.awt.Dimension;
import java.awt.Insets;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

/**
 * Lightweight layout group for checkbox, radio and switch controls (mirrors Web
 * {@code .ae-field-group} with {@code data-ae-orientation}). Paints no surface, border or
 * shadow; horizontal is the default and vertical stacks every field in a left-aligned
 * column with a uniform gap. Radios that need mutual exclusion still join an
 * {@link AetherRadioGroup}.
 */
public final class AetherFieldGroup extends AetherComponent {
    private static final long serialVersionUID = 1L;

    private final List<Component> fields = new ArrayList<>();
    private Orientation orientation;
    private int gap = Tokens.SPACING[1];

    public AetherFieldGroup(AetherTheme theme) {
        this(theme, Orientation.HORIZONTAL);
    }

    public AetherFieldGroup(AetherTheme theme, Orientation orientation) {
        super(theme);
        this.orientation = Objects.requireNonNull(orientation, "orientation");
        setLayout(null);
        updateAccessible();
    }

    public int addField(Component field) {
        Objects.requireNonNull(field, "field");
        if (!fields.contains(field)) {
            fields.add(field);
            add(field);
        }
        revalidate();
        repaint();
        return fields.indexOf(field);
    }

    public void removeField(Component field) {
        if (fields.remove(field)) {
            remove(field);
            revalidate();
            repaint();
        }
    }

    public List<Component> fields() {
        return List.copyOf(fields);
    }

    public Orientation orientation() {
        return orientation;
    }

    public void setOrientation(Orientation orientation) {
        this.orientation = Objects.requireNonNull(orientation, "orientation");
        updateAccessible();
        revalidate();
        repaint();
    }

    public void setOrientation(String orientationKey) {
        setOrientation(Orientation.fromKey(orientationKey));
    }

    public int gap() {
        return gap;
    }

    public void setGap(int gap) {
        this.gap = Math.max(0, gap);
        revalidate();
        repaint();
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleName("Field group");
        getAccessibleContext().setAccessibleDescription(orientation.key());
    }

    @Override
    public void doLayout() {
        if (fields.isEmpty()) {
            return;
        }
        Insets insets = getInsets();
        int availableWidth = Math.max(0, getWidth() - insets.left - insets.right);
        int x0 = insets.left;
        int y0 = insets.top;
        if (orientation == Orientation.VERTICAL) {
            int y = y0;
            for (Component field : fields) {
                Dimension pref = field.getPreferredSize();
                int width = availableWidth > 0 ? Math.min(pref.width, availableWidth) : pref.width;
                field.setBounds(x0, y, Math.max(0, width), pref.height);
                y += pref.height + gap;
            }
            return;
        }
        int x = x0;
        int y = y0;
        int rowHeight = 0;
        for (Component field : fields) {
            Dimension pref = field.getPreferredSize();
            if (x > x0 && availableWidth > 0 && x + pref.width > x0 + availableWidth) {
                x = x0;
                y += rowHeight + gap;
                rowHeight = 0;
            }
            int width = availableWidth > 0 ? Math.min(pref.width, availableWidth) : pref.width;
            field.setBounds(x, y, Math.max(0, width), pref.height);
            x += pref.width + gap;
            rowHeight = Math.max(rowHeight, pref.height);
        }
    }

    @Override
    public Dimension getPreferredSize() {
        Insets insets = getInsets();
        if (fields.isEmpty()) {
            return new Dimension(insets.left + insets.right, insets.top + insets.bottom);
        }
        if (orientation == Orientation.VERTICAL) {
            int width = 0;
            int height = 0;
            for (int i = 0; i < fields.size(); i++) {
                Dimension pref = fields.get(i).getPreferredSize();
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
        for (int i = 0; i < fields.size(); i++) {
            Dimension pref = fields.get(i).getPreferredSize();
            if (i > 0) {
                width += gap;
            }
            width += pref.width;
            height = Math.max(height, pref.height);
        }
        return new Dimension(width + insets.left + insets.right,
                height + insets.top + insets.bottom);
    }
}
