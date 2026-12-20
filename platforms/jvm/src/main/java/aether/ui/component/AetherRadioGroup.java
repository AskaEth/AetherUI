/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;

/** Mutual-exclusion group for {@link AetherRadio}; selecting one radio clears the others. */
public final class AetherRadioGroup {
    private final List<AetherRadio> radios = new CopyOnWriteArrayList<>();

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
        radios.remove(radio);
    }

    public List<AetherRadio> radios() {
        return List.copyOf(radios);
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
