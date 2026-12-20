/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.render.AetherColors;
import aether.ui.render.AetherPainter;
import aether.ui.render.Easing;
import aether.ui.render.SurfaceStyle;
import aether.ui.token.AetherTheme;
import aether.ui.token.ColorRole;
import aether.ui.token.ContainerMode;
import aether.ui.token.Motion;
import aether.ui.token.Palette;
import aether.ui.token.RadiusMode;
import aether.ui.token.RadiusShape;
import aether.ui.token.ShadowSpec;
import aether.ui.token.SurfaceMode;
import aether.ui.token.Tokens;
import aether.ui.token.TransparencyLevel;
import aether.ui.token.Typography;

import javax.swing.AbstractAction;
import javax.swing.ActionMap;
import javax.swing.BorderFactory;
import javax.swing.InputMap;
import javax.swing.JButton;
import javax.swing.JComponent;
import javax.swing.JPanel;
import javax.swing.KeyStroke;
import javax.swing.Timer;
import javax.swing.event.DocumentEvent;
import javax.swing.event.DocumentListener;
import java.awt.AlphaComposite;
import java.awt.Color;
import java.awt.Component;
import java.awt.Cursor;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.Rectangle;
import java.awt.event.ActionEvent;
import java.awt.event.ActionListener;
import java.awt.event.FocusAdapter;
import java.awt.event.FocusEvent;
import java.awt.event.KeyEvent;
import java.awt.event.MouseAdapter;
import java.awt.event.MouseEvent;
import java.awt.geom.RoundRectangle2D;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Objects;
import java.util.function.Consumer;

/**
 * Generic path/collection list editor. Hosts an add input with Enter/button submission,
 * inline row editing with save/cancel (Enter saves, Escape cancels), per-row removal,
 * empty state, error message, disabled state, status announcements and row
 * entering/editing/leaving transition state fields. The root surface follows ContainerMode
 * (OFF by default: rows, controls and states stay rendered) plus local
 * surface/transparency/radius/container overrides with PANEL corners. Rows use flat fills
 * only and never stack backdrop blur, with no solid borders and no inner shadows.
 */
public class AetherPathListEditor extends AetherComponent {
    private static final long serialVersionUID = 1L;

    public static final String DEFAULT_LABEL = "路径";
    public static final String DEFAULT_PLACEHOLDER = "输入目录或文件路径";
    public static final String DEFAULT_ADD_LABEL = "添加";
    public static final String DEFAULT_LIST_LABEL = "路径列表";
    public static final String DEFAULT_EDIT_LABEL = "编辑";
    public static final String DEFAULT_REMOVE_LABEL = "移除";
    public static final String DEFAULT_SAVE_LABEL = "保存";
    public static final String DEFAULT_CANCEL_LABEL = "取消";
    public static final String DEFAULT_EMPTY_TITLE = "还没有路径";
    public static final String DEFAULT_EMPTY_DESCRIPTION = "输入目录或文件路径后点击「添加」。";
    public static final String DEFAULT_EMPTY_ERROR = "请输入路径。";

    /** tokens.spacing[2] (12): grid gap between sections (Web .ae-path-editor gap). */
    private static final int SECTION_GAP = Tokens.SPACING[2];
    /** tokens.spacing[1] (8): adder gap and error spacing (Web .ae-path-editor-adder gap). */
    private static final int ADDER_GAP = Tokens.SPACING[1];
    /** tokens.spacing[0] (4): gap between rows (Web .ae-path-editor-list gap). */
    private static final int ROW_GAP = Tokens.SPACING[0];
    /** tokens.spacing[0] (4): action button gap (Web .ae-path-editor-actions gap). */
    private static final int ACTION_GAP = Tokens.SPACING[0];
    /** tokens.spacing[2] (12): horizontal gap in a row (Web .ae-path-editor-row gap inline). */
    private static final int ROW_INLINE_GAP = Tokens.SPACING[2];
    /** tokens.spacing[2] (12): row left padding (Web 12px). */
    private static final int ROW_PADDING_LEFT = Tokens.SPACING[2];
    /** tokens.spacing[1] (8): row right padding (Web 8px). */
    private static final int ROW_PADDING_RIGHT = Tokens.SPACING[1];
    /** tokens.spacing[4] (24): header row / index badge / count badge height. */
    private static final int HEADER_HEIGHT = Tokens.SPACING[4];
    private static final int INDEX_HEIGHT = Tokens.SPACING[4];
    private static final int INDEX_MIN_WIDTH = Tokens.SPACING[4];
    private static final int INDEX_PADDING_H = 5;
    /** Web .ae-path-editor-error line-height 1.5 × .75rem = 18px. */
    private static final int ERROR_HEIGHT = 18;
    /** Web .ae-path-editor-empty padding 20px 16px. */
    private static final int EMPTY_PADDING_V = 20;
    private static final int EMPTY_PADDING_H = Tokens.SPACING[3];
    /** Web .ae-path-editor-empty gap 4px. */
    private static final int EMPTY_GAP = Tokens.SPACING[0];
    /** Web .ae-path-editor-count padding 2px 9px. */
    private static final int COUNT_PADDING_H = 9;
    /** tokens.spacing[6] × 10 (480px): preferred minimum content width. */
    public static final int MIN_CONTENT_WIDTH = Tokens.SPACING[6] * 10;
    /** Web value / edit input monospace 13px (.8125rem). */
    private static final int VALUE_FONT_SIZE = 13;
    /** Web empty title .9375rem (15px). */
    private static final int EMPTY_TITLE_FONT_SIZE = 15;
    /** Web empty description .8125rem (13px). */
    private static final int EMPTY_DESC_FONT_SIZE = 13;
    /** Web row action button (ae-btn-sm) horizontal padding 12px. */
    private static final int ROW_BUTTON_PADDING_H = Tokens.SPACING[2];
    /** Web row action button font .8125rem (13px). */
    private static final int ROW_BUTTON_FONT_SIZE = 13;
    /** tokens.spacing[1] (8) - 4: edit input vertical overflow above/below row. */
    private static final int EDIT_INPUT_OVERFLOW = Tokens.SPACING[0];
    /** Web error translateY(-4px). */
    private static final int ERROR_TRANSLATE = 4;
    /** Web row-in / row-leaving translateY(-4px). */
    private static final int ROW_TRANSLATE = 4;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;
    /** Web empty state disabled opacity .7. */
    private static final double EMPTY_DISABLED_ALPHA = 0.7;

    /** Snapshot of one rendered row's transition/state fields. */
    public static final class RowState {
        private final String value;
        private final boolean editing;
        private final boolean leaving;
        private final boolean entering;
        private final double enterProgress;
        private final double editProgress;
        private final double leaveProgress;
        private final double hoverProgress;

        RowState(String value, boolean editing, boolean leaving, boolean entering,
                 double enterProgress, double editProgress, double leaveProgress,
                 double hoverProgress) {
            this.value = value;
            this.editing = editing;
            this.leaving = leaving;
            this.entering = entering;
            this.enterProgress = enterProgress;
            this.editProgress = editProgress;
            this.leaveProgress = leaveProgress;
            this.hoverProgress = hoverProgress;
        }

        public String value() {
            return value;
        }

        public boolean editing() {
            return editing;
        }

        public boolean leaving() {
            return leaving;
        }

        public boolean entering() {
            return entering;
        }

        public double enterProgress() {
            return enterProgress;
        }

        public double editProgress() {
            return editProgress;
        }

        public double leaveProgress() {
            return leaveProgress;
        }

        public double hoverProgress() {
            return hoverProgress;
        }
    }

    private static final class Tween {
        double value;
        double from;
        double to;
        long startNanos;
        int durationMs;
        boolean active;

        void set(double target, int durationMs) {
            if (durationMs <= 0 || Math.abs(value - target) < 1e-4) {
                value = target;
                active = false;
                return;
            }
            from = value;
            to = target;
            startNanos = System.nanoTime();
            this.durationMs = durationMs;
            active = true;
        }

        void advance() {
            if (!active) {
                return;
            }
            double elapsed = (System.nanoTime() - startNanos) / 1_000_000.0;
            double raw = elapsed / durationMs;
            if (raw >= 1.0) {
                value = to;
                active = false;
            } else {
                value = from + (to - from) * Easing.ease(raw);
            }
        }
    }

    private static final class Geometry {
        int inset;
        int contentX;
        int contentWidth;
        int headerY;
        int adderY;
        int adderHeight;
        int errorY = -1;
        int errorHeight;
        int rowsY = -1;
        int emptyY = -1;
        int emptyHeight;
        int totalHeight;
    }

    private final AetherTextField inputField;
    private final AetherButton addButton;
    private final List<RowComponent> rows = new ArrayList<>();
    private final List<String> items = new ArrayList<>();

    private String label = DEFAULT_LABEL;
    private String placeholder = DEFAULT_PLACEHOLDER;
    private String addLabel = DEFAULT_ADD_LABEL;
    private String listLabel = DEFAULT_LIST_LABEL;
    private String editLabel = DEFAULT_EDIT_LABEL;
    private String removeLabel = DEFAULT_REMOVE_LABEL;
    private String saveLabel = DEFAULT_SAVE_LABEL;
    private String cancelLabel = DEFAULT_CANCEL_LABEL;
    private String emptyTitle = DEFAULT_EMPTY_TITLE;
    private String emptyDescription = DEFAULT_EMPTY_DESCRIPTION;
    private String emptyError = DEFAULT_EMPTY_ERROR;
    private Consumer<List<String>> onChange;
    private String statusMessage = "";

    private int editingIndex = -1;
    private RowComponent editingRow;

    private boolean errorVisible;
    private String errorMessage = "";
    private double errorProgress;
    private double errorStart;
    private double errorTarget;
    private long errorStartNanos;
    private int errorDurationMs;
    private Timer errorTimer;

    public AetherPathListEditor(AetherTheme theme) {
        super(theme);
        setLayout(null);
        setFocusable(false);
        this.inputField = new AetherTextField(theme, placeholder);
        this.addButton = new AetherButton(theme, addLabel, AetherButton.Variant.PRIMARY);
        add(inputField);
        add(addButton);
        inputField.addActionListener(e -> handleAdd());
        addButton.addActionListener(e -> handleAdd());
        inputField.textField().getDocument().addDocumentListener(new DocumentListener() {
            @Override
            public void insertUpdate(DocumentEvent e) {
                clearInputError();
            }

            @Override
            public void removeUpdate(DocumentEvent e) {
                clearInputError();
            }

            @Override
            public void changedUpdate(DocumentEvent e) {
                clearInputError();
            }
        });
        updateAccessible();
        updateControlsEnabled();
    }

    public AetherPathListEditor(AetherTheme theme, List<String> initialItems) {
        this(theme);
        applyItems(cleanItems(initialItems));
    }

    // ------------------------------------------------------------------ text/content API

    public String label() {
        return label;
    }

    public void setLabel(String label) {
        this.label = Objects.requireNonNullElse(label, "");
        updateAccessible();
        revalidate();
        repaint();
    }

    public String placeholder() {
        return placeholder;
    }

    public void setPlaceholder(String placeholder) {
        this.placeholder = Objects.requireNonNullElse(placeholder, "");
        inputField.setPlaceholder(this.placeholder);
        updateAccessible();
        repaint();
    }

    public String addLabel() {
        return addLabel;
    }

    public void setAddLabel(String addLabel) {
        this.addLabel = Objects.requireNonNullElse(addLabel, "");
        addButton.setText(this.addLabel);
        realignActionLabels();
        revalidate();
        repaint();
    }

    public String listLabel() {
        return listLabel;
    }

    public void setListLabel(String listLabel) {
        this.listLabel = Objects.requireNonNullElse(listLabel, "");
        updateAccessible();
        repaint();
    }

    public String editLabel() {
        return editLabel;
    }

    public void setEditLabel(String editLabel) {
        this.editLabel = Objects.requireNonNullElse(editLabel, "");
        realignActionLabels();
    }

    public String removeLabel() {
        return removeLabel;
    }

    public void setRemoveLabel(String removeLabel) {
        this.removeLabel = Objects.requireNonNullElse(removeLabel, "");
        realignActionLabels();
    }

    public String saveLabel() {
        return saveLabel;
    }

    public void setSaveLabel(String saveLabel) {
        this.saveLabel = Objects.requireNonNullElse(saveLabel, "");
        realignActionLabels();
    }

    public String cancelLabel() {
        return cancelLabel;
    }

    public void setCancelLabel(String cancelLabel) {
        this.cancelLabel = Objects.requireNonNullElse(cancelLabel, "");
        realignActionLabels();
    }

    public String emptyTitle() {
        return emptyTitle;
    }

    public void setEmptyTitle(String emptyTitle) {
        this.emptyTitle = Objects.requireNonNullElse(emptyTitle, "");
        revalidate();
        repaint();
    }

    public String emptyDescription() {
        return emptyDescription;
    }

    public void setEmptyDescription(String emptyDescription) {
        this.emptyDescription = Objects.requireNonNullElse(emptyDescription, "");
        revalidate();
        repaint();
    }

    public String emptyError() {
        return emptyError;
    }

    public void setEmptyError(String emptyError) {
        this.emptyError = Objects.requireNonNullElse(emptyError, "");
    }

    public void setOnChange(Consumer<List<String>> onChange) {
        this.onChange = onChange;
    }

    private void realignActionLabels() {
        if (editingIndex >= 0) {
            settleEditInternal();
        }
        for (RowComponent row : rows) {
            if (!row.leaving) {
                row.showView();
            }
        }
        updateAccessible();
        revalidate();
        repaint();
    }

    // ------------------------------------------------------------------ item API

    /** Copy of the current trimmed, non-blank items. */
    public List<String> items() {
        return new ArrayList<>(items);
    }

    public int itemCount() {
        return items.size();
    }

    /** Count badge text (Web 1 项 / N 项). */
    public String countText() {
        return items.size() == 1 ? "1 项" : items.size() + " 项";
    }

    public boolean add(String value) {
        String added = pushValueInternal(value);
        if (added == null) {
            return false;
        }
        refreshOrdinals();
        updateMeta();
        notifyChange();
        return true;
    }

    /**
     * Replaces all items. {@code null} becomes an empty list; entries must be strings,
     * are trimmed, blank entries filtered out. Invalid input leaves the current list intact.
     */
    public void setItems(List<String> newItems) {
        List<String> cleaned = cleanItems(newItems);
        cancelEditInternal(false);
        applyItems(cleaned);
        notifyChange();
    }

    private static List<String> cleanItems(List<String> raw) {
        if (raw == null) {
            return new ArrayList<>();
        }
        List<String> cleaned = new ArrayList<>();
        for (String item : raw) {
            if (item == null) {
                throw new IllegalArgumentException("Path list items must be an array of strings");
            }
            String trimmed = item.trim();
            if (!trimmed.isEmpty()) {
                cleaned.add(trimmed);
            }
        }
        return cleaned;
    }

    private void applyItems(List<String> cleaned) {
        cancelEditInternal(false);
        for (RowComponent row : rows) {
            row.stopTimer();
            remove(row);
        }
        rows.clear();
        editingRow = null;
        editingIndex = -1;
        items.clear();
        items.addAll(cleaned);
        for (int i = 0; i < items.size(); i++) {
            RowComponent row = new RowComponent(items.get(i), false, true);
            row.ordinal = i;
            rows.add(row);
            add(row);
        }
        refreshOrdinals();
        updateMeta();
    }

    /**
     * Removes an item programmatically. Returns {@code false} for an out-of-range index;
     * the row leaves with the shared slow transition (or immediately under reduced motion).
     */
    public boolean removeItem(int index) {
        boolean removed = removeAt(index, false);
        if (removed) {
            notifyChange();
        }
        return removed;
    }

    public boolean isDisabled() {
        return !isEnabled();
    }

    public void setDisabled(boolean disabled) {
        setEnabled(!disabled);
    }

    // ------------------------------------------------------------------ status & error

    public String statusMessage() {
        return statusMessage;
    }

    private void setStatus(String message) {
        statusMessage = Objects.requireNonNullElse(message, "");
        updateAccessible();
        repaint();
    }

    public boolean isErrorVisible() {
        return errorVisible;
    }

    public String errorMessage() {
        return errorMessage;
    }

    public double errorProgress() {
        return errorProgress;
    }

    /** Directly sets error transition progress for deterministic rendering/tests. */
    public void setErrorProgress(double progress) {
        cancelErrorTimer();
        double clamped = clamp01(progress);
        errorProgress = clamped;
        if (clamped <= 0.0) {
            clearErrorState();
        } else if (!errorMessage.isEmpty()) {
            errorVisible = true;
        }
        revalidate();
        repaint();
    }

    public boolean isErrorAnimating() {
        return errorTimer != null && errorTimer.isRunning();
    }

    public boolean isAnimating() {
        if (isErrorAnimating()) {
            return true;
        }
        for (RowComponent row : rows) {
            if (row.isAnimating()) {
                return true;
            }
        }
        return false;
    }

    // ------------------------------------------------------------------ row state API

    public int renderedRowCount() {
        return rows.size();
    }

    public int leavingRowCount() {
        int count = 0;
        for (RowComponent row : rows) {
            if (row.leaving) {
                count++;
            }
        }
        return count;
    }

    public boolean hasLeavingRows() {
        return leavingRowCount() > 0;
    }

    public boolean isEmptyStateVisible() {
        return rows.isEmpty() && items.isEmpty();
    }

    /** Bounds of a rendered row component in editor coordinates, or {@code null}. */
    public Rectangle rowBounds(int visualIndex) {
        if (visualIndex < 0 || visualIndex >= rows.size()) {
            return null;
        }
        RowComponent row = rows.get(visualIndex);
        return new Rectangle(row.getX(), row.getY(), row.getWidth(), row.getHeight());
    }

    public boolean isEditing() {
        return editingIndex >= 0;
    }

    public int editingIndex() {
        return editingIndex;
    }

    public boolean isRowEditing(int itemIndex) {
        return editingIndex == itemIndex;
    }

    /** Snapshots of rendered rows (including leaving rows) in visual order. */
    public List<RowState> rowStates() {
        List<RowState> states = new ArrayList<>(rows.size());
        for (RowComponent row : rows) {
            states.add(new RowState(row.value, row.editing, row.leaving,
                    row.enter.value < 0.999 || row.enter.active,
                    clamp01(row.enter.value), clamp01(row.edit.value),
                    clamp01(row.leave.value), clamp01(row.hover.value)));
        }
        return Collections.unmodifiableList(states);
    }

    /** Exposes the add input field for hosts and tests. */
    public AetherTextField inputField() {
        return inputField;
    }

    /** Exposes the add button for hosts and tests. */
    public AetherButton addButton() {
        return addButton;
    }

    /** Current inline edit input, or {@code null} when not editing. */
    public AetherTextField editInput() {
        return editingRow == null ? null : editingRow.editInput;
    }

    /** Current inline save button, or {@code null} when not editing. */
    public JButton saveButton() {
        return editingRow == null ? null : editingRow.saveButton;
    }

    /** Current inline cancel button, or {@code null} when not editing. */
    public JButton cancelButton() {
        return editingRow == null ? null : editingRow.cancelButton;
    }

    /** View-mode edit button for the active item at {@code itemIndex}. */
    public JButton editButton(int itemIndex) {
        return activeRowAt(itemIndex).editButton;
    }

    /** View-mode remove button for the active item at {@code itemIndex}. */
    public JButton removeButton(int itemIndex) {
        return activeRowAt(itemIndex).removeButton;
    }

    private RowComponent activeRowAt(int itemIndex) {
        List<RowComponent> active = activeRows();
        if (itemIndex < 0 || itemIndex >= active.size()) {
            throw new IllegalArgumentException("Item index out of range: " + itemIndex);
        }
        return active.get(itemIndex);
    }

    private List<RowComponent> activeRows() {
        List<RowComponent> active = new ArrayList<>(rows.size());
        for (RowComponent row : rows) {
            if (!row.leaving) {
                active.add(row);
            }
        }
        return active;
    }

    private int activeIndexFor(RowComponent target) {
        int index = 0;
        for (RowComponent row : rows) {
            if (row.leaving) {
                continue;
            }
            if (row == target) {
                return index;
            }
            index++;
        }
        return -1;
    }

    private void refreshOrdinals() {
        int index = 0;
        for (RowComponent row : rows) {
            if (!row.leaving) {
                row.ordinal = index++;
            }
        }
    }

    // ------------------------------------------------------------------ add / edit / remove flow

    private void handleAdd() {
        if (!isEnabled()) {
            return;
        }
        if (editingIndex >= 0) {
            settleEditInternal();
        }
        String value = inputField.text() == null ? "" : inputField.text().trim();
        if (value.isEmpty()) {
            showInputError(emptyError);
            setStatus(emptyError);
            inputField.textField().requestFocusInWindow();
            return;
        }
        clearInputError();
        inputField.setText("");
        pushValueInternal(value);
        refreshOrdinals();
        updateMeta();
        setStatus("已添加 " + value);
        notifyChange();
        if (isEnabled()) {
            inputField.textField().requestFocusInWindow();
        }
    }

    private String pushValueInternal(String raw) {
        String value = raw == null ? "" : raw.trim();
        if (value.isEmpty()) {
            return null;
        }
        items.add(value);
        RowComponent row = new RowComponent(value, true, theme().reducedMotion());
        row.ordinal = items.size() - 1;
        rows.add(row);
        add(row);
        row.revalidate();
        revalidate();
        repaint();
        return value;
    }

    /** Starts inline editing on an active item; returns whether editing began. */
    public boolean startEdit(int index) {
        if (!isEnabled() || index < 0 || index >= items.size()) {
            return false;
        }
        if (editingIndex == index) {
            return true;
        }
        if (editingIndex >= 0 && !commitEditInternal(true)) {
            return false;
        }
        RowComponent row = activeRows().get(index);
        editingIndex = index;
        editingRow = row;
        row.showEdit();
        row.revalidate();
        revalidate();
        repaint();
        if (row.editInput != null) {
            row.editInput.textField().selectAll();
            row.editInput.textField().requestFocusInWindow();
        }
        return true;
    }

    /**
     * Saves the inline edit. Blank values are rejected with the edit input marked invalid
     * and the empty error announced while editing stays open.
     */
    public boolean commitEdit() {
        return commitEditInternal(true);
    }

    private boolean commitEditInternal(boolean focus) {
        if (editingIndex < 0 || editingRow == null) {
            editingIndex = -1;
            editingRow = null;
            return true;
        }
        int index = editingIndex;
        RowComponent row = editingRow;
        AetherTextField field = row.editInput;
        if (field == null) {
            editingIndex = -1;
            editingRow = null;
            return true;
        }
        String nextValue = field.text() == null ? "" : field.text().trim();
        if (nextValue.isEmpty()) {
            field.setInvalid(true);
            setStatus(emptyError);
            if (focus) {
                field.textField().requestFocusInWindow();
            }
            return false;
        }
        String previous = items.get(index);
        editingIndex = -1;
        editingRow = null;
        items.set(index, nextValue);
        row.value = nextValue;
        row.showView();
        updateMeta();
        if (focus && row.editButton != null) {
            row.editButton.requestFocusInWindow();
        }
        if (!nextValue.equals(previous)) {
            setStatus("已更新 " + nextValue);
            notifyChange();
        }
        return true;
    }

    /** Cancels the inline edit and restores the stored value. */
    public void cancelEdit() {
        cancelEditInternal(true);
    }

    private void cancelEditInternal(boolean focus) {
        if (editingIndex < 0 || editingRow == null) {
            editingIndex = -1;
            editingRow = null;
            return;
        }
        int index = editingIndex;
        RowComponent row = editingRow;
        editingIndex = -1;
        editingRow = null;
        if (index >= 0 && index < items.size()) {
            row.value = items.get(index);
        }
        row.showView();
        updateMeta();
        if (focus && row.editButton != null) {
            row.editButton.requestFocusInWindow();
        }
    }

    private void settleEditInternal() {
        if (editingIndex < 0) {
            return;
        }
        if (!commitEditInternal(false)) {
            cancelEditInternal(false);
        }
    }

    private void userRemoveRow(RowComponent row) {
        if (!isEnabled() || row.leaving) {
            return;
        }
        int index = activeIndexFor(row);
        if (index >= 0) {
            removeAt(index, true);
        }
    }

    private boolean removeAt(int index, boolean user) {
        if (index < 0 || index >= items.size()) {
            return false;
        }
        if (editingIndex >= 0) {
            if (editingIndex == index) {
                cancelEditInternal(false);
            } else {
                settleEditInternal();
            }
        }
        List<RowComponent> active = activeRows();
        if (index >= active.size()) {
            return false;
        }
        RowComponent row = active.get(index);
        RowComponent neighbor = index + 1 < active.size()
                ? active.get(index + 1)
                : (index > 0 ? active.get(index - 1) : null);
        String value = items.remove(index);
        row.ordinal = index;
        boolean immediate = row.beginLeaving(theme().reducedMotion());
        updateMeta();
        revalidate();
        repaint();
        if (immediate) {
            finishLeaving(row);
        }
        refreshOrdinals();
        if (user) {
            if (!isEnabled()) {
                // Disabled editors never originate user removals.
            } else if (neighbor != null && neighbor.removeButton != null
                    && neighbor.removeButton.isEnabled()) {
                neighbor.removeButton.requestFocusInWindow();
            } else {
                inputField.textField().requestFocusInWindow();
            }
            setStatus("已移除 " + value);
            notifyChange();
        }
        return true;
    }

    private void finishLeaving(RowComponent row) {
        row.stopTimer();
        if (rows.remove(row)) {
            remove(row);
        }
        updateMeta();
        revalidate();
        repaint();
    }

    private void notifyChange() {
        if (onChange != null) {
            onChange.accept(new ArrayList<>(items));
        }
    }

    private void showInputError(String message) {
        errorMessage = Objects.requireNonNullElse(message, "");
        errorVisible = true;
        inputField.setInvalid(true);
        animateError(1.0);
        revalidate();
        repaint();
    }

    private void clearInputError() {
        if (!errorVisible && errorProgress <= 0.0) {
            return;
        }
        inputField.setInvalid(false);
        animateError(0.0);
        revalidate();
        repaint();
    }

    private void clearErrorState() {
        errorVisible = false;
        errorMessage = "";
        errorProgress = 0.0;
    }

    private void animateError(double target) {
        double clamped = clamp01(target);
        cancelErrorTimer();
        if (Math.abs(errorProgress - clamped) < 1e-4) {
            errorProgress = clamped;
            if (clamped <= 0.0) {
                clearErrorState();
            }
            return;
        }
        if (theme().reducedMotion()) {
            errorProgress = clamped;
            if (clamped <= 0.0) {
                clearErrorState();
            }
            return;
        }
        errorStart = errorProgress;
        errorTarget = clamped;
        errorDurationMs = Math.max(1,
                (int) Math.round(Motion.FAST_MS * Math.abs(errorTarget - errorStart)));
        errorStartNanos = System.nanoTime();
        errorTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - errorStartNanos) / 1_000_000.0;
            double raw = elapsed / errorDurationMs;
            if (raw >= 1.0) {
                errorProgress = errorTarget;
                ((Timer) e.getSource()).stop();
                errorTimer = null;
                if (errorTarget <= 0.0) {
                    clearErrorState();
                    revalidate();
                }
            } else {
                errorProgress = errorStart + (errorTarget - errorStart) * Easing.ease(raw);
            }
            repaint();
        });
        errorTimer.setCoalesce(true);
        errorTimer.start();
    }

    private void cancelErrorTimer() {
        if (errorTimer != null) {
            errorTimer.stop();
            errorTimer = null;
        }
    }

    private void updateMeta() {
        updateAccessible();
        revalidate();
        repaint();
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleName(label.isEmpty() ? "Path list editor" : label);
        String description = "Aether path list editor, " + items.size() + " items"
                + (label.isEmpty() ? "" : ", " + label);
        if (!statusMessage.isEmpty()) {
            description += ", " + statusMessage;
        }
        getAccessibleContext().setAccessibleDescription(description);
        if (inputField != null) {
            inputField.getAccessibleContext().setAccessibleName(
                    label.isEmpty() ? placeholder : label);
            inputField.getAccessibleContext().setAccessibleDescription(placeholder);
        }
        if (addButton != null) {
            addButton.getAccessibleContext().setAccessibleName(addLabel);
        }
    }

    private void updateControlsEnabled() {
        if (inputField == null || addButton == null) {
            return;
        }
        boolean enabled = isEnabled();
        inputField.setEnabled(enabled);
        addButton.setEnabled(enabled);
        for (RowComponent row : rows) {
            row.applyEnabled();
        }
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        if (!enabled) {
            cancelEditInternal(false);
        }
        updateControlsEnabled();
        updateAccessible();
        repaint();
    }

    // ------------------------------------------------------------------ geometry & sizing

    private int padding() {
        return theme().density().cardPadding();
    }

    private int rowHeight() {
        return theme().density().controlHeight();
    }

    private int rowButtonHeight() {
        return Math.max(24, theme().density().controlHeight() - Tokens.SPACING[2]);
    }

    private Font labelFont() {
        return Typography.bold(Typography.Role.CONTROL);
    }

    private Font countFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, Tokens.SPACING[2]);
    }

    private Font errorFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, Tokens.SPACING[2]);
    }

    private Font emptyTitleFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, EMPTY_TITLE_FONT_SIZE);
    }

    private Font emptyDescriptionFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.PLAIN, EMPTY_DESC_FONT_SIZE);
    }

    private Font valueFont() {
        return new Font(Font.MONOSPACED, Font.PLAIN, VALUE_FONT_SIZE);
    }

    private Font indexFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, Tokens.SPACING[2]);
    }

    private int emptyHeight() {
        FontMetrics titleFm = getFontMetrics(emptyTitleFont());
        FontMetrics descFm = getFontMetrics(emptyDescriptionFont());
        return EMPTY_PADDING_V * 2 + titleFm.getHeight() + EMPTY_GAP + descFm.getHeight();
    }

    private Geometry geometry(int width) {
        Geometry geo = new Geometry();
        geo.inset = AetherPainter.CARD_CHROME + padding();
        geo.contentX = geo.inset;
        geo.contentWidth = Math.max(0, width - geo.inset * 2);
        int y = geo.inset;
        geo.headerY = y;
        y += HEADER_HEIGHT;
        y += SECTION_GAP;
        geo.adderY = y;
        geo.adderHeight = Math.max(inputField.getPreferredSize().height,
                addButton.getPreferredSize().height);
        y += geo.adderHeight;
        y += SECTION_GAP;
        if (errorVisible || errorProgress > 0.0) {
            geo.errorY = y;
            geo.errorHeight = ERROR_HEIGHT;
            y += ERROR_HEIGHT;
            y += SECTION_GAP;
        }
        int rowH = rowHeight();
        if (rows.isEmpty()) {
            if (items.isEmpty()) {
                geo.emptyY = y;
                geo.emptyHeight = emptyHeight();
                y += geo.emptyHeight;
            }
        } else {
            geo.rowsY = y;
            for (int i = 0; i < rows.size(); i++) {
                y += rowH;
                if (i < rows.size() - 1) {
                    y += ROW_GAP;
                }
            }
        }
        geo.totalHeight = y + geo.inset;
        return geo;
    }

    @Override
    public Dimension getPreferredSize() {
        int inset = AetherPainter.CARD_CHROME + padding();
        int width = MIN_CONTENT_WIDTH + inset * 2;
        Geometry geo = geometry(width);
        return new Dimension(width, geo.totalHeight);
    }

    @Override
    public void doLayout() {
        Geometry geo = geometry(getWidth());
        int addButtonWidth = Math.min(geo.contentWidth, addButton.getPreferredSize().width);
        int inputWidth = Math.max(0, geo.contentWidth - addButtonWidth - ADDER_GAP);
        inputField.setBounds(geo.contentX, geo.adderY, inputWidth, geo.adderHeight);
        addButton.setBounds(geo.contentX + inputWidth + ADDER_GAP, geo.adderY,
                addButtonWidth, geo.adderHeight);
        int y = geo.rowsY;
        int rowH = rowHeight();
        for (RowComponent row : rows) {
            row.setBounds(geo.contentX, y, geo.contentWidth, rowH);
            row.doLayout();
            y += rowH + ROW_GAP;
        }
    }

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        inputField.setTheme(theme);
        addButton.setTheme(theme);
        for (RowComponent row : rows) {
            row.applyTheme(theme);
        }
        updateAccessible();
        revalidate();
        repaint();
    }

    @Override
    public void setSurfaceModeOverride(SurfaceMode mode) {
        super.setSurfaceModeOverride(mode);
        repaint();
    }

    @Override
    public void setTransparencyOverride(TransparencyLevel level) {
        super.setTransparencyOverride(level);
        repaint();
    }

    @Override
    public void setRadiusModeOverride(RadiusMode mode) {
        super.setRadiusModeOverride(mode);
        revalidate();
        repaint();
    }

    @Override
    public void setContainerModeOverride(ContainerMode mode) {
        super.setContainerModeOverride(mode);
        repaint();
    }

    // ------------------------------------------------------------------ root painting

    @Override
    protected void paintComponent(Graphics g) {
        super.paintComponent(g);
        int width = getWidth();
        int height = getHeight();
        if (width <= 0 || height <= 0) {
            return;
        }
        Graphics2D g2 = (Graphics2D) g.create();
        AetherPainter.enableQuality(g2);
        SurfaceStyle style = resolveSurfaceStyle();
        Palette palette = palette();
        double radius = effectiveRadius(RadiusShape.PANEL);
        RoundRectangle2D.Double shape = AetherPainter.insetRounded(
                new java.awt.geom.Rectangle2D.Double(0, 0, width, height),
                AetherPainter.CARD_CHROME, radius);
        if (isContainerSurfaceVisible()) {
            AetherPainter.paintShadows(g2, shape, radius,
                    Tokens.shadows(theme().themeMode()), theme());
            AetherPainter.paintGlassSurface(g2, shape, theme(), style,
                    palette.color(ColorRole.SURFACE), palette.color(ColorRole.MIST),
                    palette.color(ColorRole.PEACH), style.fillOpacity(), true);
        }
        Geometry geo = geometry(width);
        if (geo.contentWidth > 0) {
            paintHeader(g2, geo, style, palette);
            paintError(g2, geo, palette);
            paintEmpty(g2, geo, style, palette);
        }
        g2.dispose();
    }

    private void paintHeader(Graphics2D g2, Geometry geo, SurfaceStyle style, Palette palette) {
        Font labelFont = labelFont();
        FontMetrics labelFm = getFontMetrics(labelFont);
        Font countFont = countFont();
        FontMetrics countFm = getFontMetrics(countFont);
        String count = countText();
        int badgeHeight = 24;
        int badgeWidth = Math.max(24, countFm.stringWidth(count) + COUNT_PADDING_H * 2);
        int badgeX = geo.contentX + geo.contentWidth - badgeWidth;
        int badgeY = geo.headerY + (HEADER_HEIGHT - badgeHeight) / 2;
        double micro = effectiveRadius(RadiusShape.MICRO);
        RoundRectangle2D.Double badge = AetherPainter.rounded(
                badgeX, badgeY, badgeWidth, badgeHeight, micro);
        g2.setColor(AetherColors.withAlpha(palette.color(ColorRole.SOFT),
                style.translucent() ? style.softOpacity() : 1.0));
        g2.fill(badge);
        AetherPainter.drawCenteredText(g2, count, countFont,
                palette.color(ColorRole.MUTED), badge);
        int labelAvailable = Math.max(0, badgeX - SECTION_GAP - geo.contentX);
        int baseline = geo.headerY + (HEADER_HEIGHT - labelFm.getHeight()) / 2
                + labelFm.getAscent();
        drawClipped(g2, label, labelFont, palette.color(ColorRole.TEXT),
                geo.contentX, baseline, labelAvailable);
    }

    private void paintError(Graphics2D g2, Geometry geo, Palette palette) {
        if (geo.errorY < 0 || errorProgress <= 0.0 || errorMessage.isEmpty()) {
            return;
        }
        Font font = errorFont();
        FontMetrics fm = getFontMetrics(font);
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        gg.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER,
                (float) clamp01(errorProgress)));
        gg.translate(0, -ERROR_TRANSLATE * (1.0 - clamp01(errorProgress)));
        int baseline = geo.errorY + (ERROR_HEIGHT - fm.getHeight()) / 2 + fm.getAscent();
        drawClipped(gg, errorMessage, font, palette.color(ColorRole.DANGER),
                geo.contentX, baseline, geo.contentWidth);
        gg.dispose();
    }

    private void paintEmpty(Graphics2D g2, Geometry geo, SurfaceStyle style, Palette palette) {
        if (geo.emptyY < 0) {
            return;
        }
        double radius = effectiveRadius(RadiusShape.CONTROL);
        RoundRectangle2D.Double box = AetherPainter.rounded(
                geo.contentX, geo.emptyY, geo.contentWidth, geo.emptyHeight, radius);
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        if (!isEnabled()) {
            gg.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER,
                    (float) EMPTY_DISABLED_ALPHA));
        }
        gg.setColor(AetherColors.withAlpha(palette.color(ColorRole.SOFT),
                style.translucent() ? style.softOpacity() : 1.0));
        gg.fill(box);
        Font titleFont = emptyTitleFont();
        Font descFont = emptyDescriptionFont();
        FontMetrics titleFm = getFontMetrics(titleFont);
        FontMetrics descFm = getFontMetrics(descFont);
        int available = Math.max(0, geo.contentWidth - EMPTY_PADDING_H * 2);
        int titleBaseline = geo.emptyY + EMPTY_PADDING_V + titleFm.getAscent();
        drawCenteredClipped(gg, emptyTitle, titleFont, palette.color(ColorRole.TEXT),
                geo.contentX, geo.emptyY, geo.contentWidth, titleBaseline, available);
        int descBaseline = titleBaseline - titleFm.getAscent() + titleFm.getHeight()
                + EMPTY_GAP + descFm.getAscent();
        drawCenteredClipped(gg, emptyDescription, descFont, palette.color(ColorRole.MUTED),
                geo.contentX, geo.emptyY, geo.contentWidth, descBaseline, available);
        gg.dispose();
    }

    private void drawClipped(Graphics2D g2, String text, Font font, Color color,
                             int x, int baseline, int maxWidth) {
        if (text == null || text.isEmpty() || maxWidth <= 0) {
            return;
        }
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        gg.clipRect(x, baseline - font.getSize() - 4, maxWidth, font.getSize() * 2 + 8);
        gg.setFont(font);
        gg.setColor(color);
        FontMetrics fm = gg.getFontMetrics();
        String shown = ellipsize(fm, text, maxWidth);
        if (!shown.isEmpty()) {
            gg.drawString(shown, x, baseline);
        }
        gg.dispose();
    }

    private void drawCenteredClipped(Graphics2D g2, String text, Font font, Color color,
                                     int areaX, int areaY, int areaWidth, int baseline,
                                     int maxWidth) {
        if (text == null || text.isEmpty() || maxWidth <= 0) {
            return;
        }
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        gg.setFont(font);
        gg.setColor(color);
        FontMetrics fm = gg.getFontMetrics();
        String shown = ellipsize(fm, text, maxWidth);
        int shownWidth = fm.stringWidth(shown);
        int x = areaX + (areaWidth - shownWidth) / 2;
        gg.clipRect(areaX, areaY, areaWidth, Math.max(1, fm.getHeight() + 8));
        gg.drawString(shown, x, baseline);
        gg.dispose();
    }

    private static String ellipsize(FontMetrics fm, String text, int maxWidth) {
        if (fm.stringWidth(text) <= maxWidth) {
            return text;
        }
        String ellipsis = "…";
        int ellipsisWidth = fm.stringWidth(ellipsis);
        if (ellipsisWidth > maxWidth) {
            return "";
        }
        int low = 0;
        int high = text.length();
        while (low < high) {
            int mid = (low + high + 1) / 2;
            if (fm.stringWidth(text.substring(0, mid)) + ellipsisWidth <= maxWidth) {
                low = mid;
            } else {
                high = mid - 1;
            }
        }
        return text.substring(0, low) + ellipsis;
    }

    private static double clamp01(double value) {
        return Math.max(0.0, Math.min(1.0, value));
    }

    // ------------------------------------------------------------------ row component

    private final class RowComponent extends JPanel {
        private static final long serialVersionUID = 1L;

        private String value;
        private int ordinal;
        private boolean editing;
        private boolean leaving;
        private boolean leaveFinished;
        private boolean hovered;

        private final Tween enter = new Tween();
        private final Tween edit = new Tween();
        private final Tween hover = new Tween();
        private final Tween leave = new Tween();

        private Timer tweenTimer;

        private RowButton editButton;
        private RowButton removeButton;
        private RowButton saveButton;
        private RowButton cancelButton;
        private AetherTextField editInput;

        RowComponent(String value, boolean newRow, boolean reducedMotion) {
            super(null);
            this.value = value;
            setOpaque(false);
            setFocusable(false);
            if (newRow && !reducedMotion) {
                enter.value = 0.0;
                enter.set(1.0, Motion.SLOW_MS);
            } else {
                enter.value = 1.0;
            }
            showView();
            MouseAdapter hoverListener = new MouseAdapter() {
                @Override
                public void mouseEntered(MouseEvent e) {
                    setHovered(true);
                }

                @Override
                public void mouseExited(MouseEvent e) {
                    setHovered(false);
                }
            };
            addMouseListener(hoverListener);
            startTimerIfNeeded();
            updateAccessible();
        }

        private void updateAccessible() {
            getAccessibleContext().setAccessibleName(value);
            getAccessibleContext().setAccessibleDescription("Aether path list row");
        }

        private void setHovered(boolean value) {
            if (hovered == value) {
                return;
            }
            hovered = value;
            boolean target = value && AetherPathListEditor.this.isEnabled() && !leaving;
            hover.set(target ? 1.0 : 0.0, theme().reducedMotion() ? 0 : Motion.FAST_MS);
            startTimerIfNeeded();
            repaint();
        }

        private void attachHover(Component component) {
            component.addMouseListener(new MouseAdapter() {
                @Override
                public void mouseEntered(MouseEvent e) {
                    setHovered(true);
                }

                @Override
                public void mouseExited(MouseEvent e) {
                    setHovered(false);
                }
            });
        }

        private void showView() {
            editing = false;
            editInput = null;
            saveButton = null;
            cancelButton = null;
            removeAll();
            editButton = new RowButton(editLabel, RowButton.Kind.GHOST);
            editButton.getAccessibleContext().setAccessibleName(editLabel + " " + value);
            editButton.addActionListener(e -> {
                if (!AetherPathListEditor.this.isEnabled()) {
                    return;
                }
                int index = activeIndexFor(RowComponent.this);
                if (index >= 0) {
                    startEdit(index);
                }
            });
            removeButton = new RowButton(removeLabel, RowButton.Kind.DANGER);
            removeButton.getAccessibleContext().setAccessibleName(removeLabel + " " + value);
            removeButton.addActionListener(e -> userRemoveRow(RowComponent.this));
            add(editButton);
            add(removeButton);
            attachHover(editButton);
            attachHover(removeButton);
            edit.set(0.0, theme().reducedMotion() ? 0 : Motion.FAST_MS);
            applyEnabled();
            startTimerIfNeeded();
            revalidate();
            repaint();
        }

        private void showEdit() {
            editing = true;
            removeAll();
            editButton = null;
            removeButton = null;
            editInput = new AetherTextField(theme(), "");
            editInput.setText(value);
            editInput.getAccessibleContext().setAccessibleName(editLabel + " " + value);
            editInput.getAccessibleContext().setAccessibleDescription("Aether path list edit field");
            editInput.addActionListener(e -> {
                if (AetherPathListEditor.this.isEnabled()) {
                    commitEdit();
                }
            });
            editInput.textField().getInputMap(JComponent.WHEN_FOCUSED).put(
                    KeyStroke.getKeyStroke(KeyEvent.VK_ESCAPE, 0, false), "aether-path-cancel");
            editInput.textField().getActionMap().put("aether-path-cancel", new AbstractAction() {
                @Override
                public void actionPerformed(ActionEvent e) {
                    if (AetherPathListEditor.this.isEnabled()) {
                        cancelEdit();
                    }
                }
            });
            editInput.textField().getDocument().addDocumentListener(new DocumentListener() {
                @Override
                public void insertUpdate(DocumentEvent e) {
                    editInput.setInvalid(false);
                }

                @Override
                public void removeUpdate(DocumentEvent e) {
                    editInput.setInvalid(false);
                }

                @Override
                public void changedUpdate(DocumentEvent e) {
                    editInput.setInvalid(false);
                }
            });
            saveButton = new RowButton(saveLabel, RowButton.Kind.PRIMARY);
            saveButton.getAccessibleContext().setAccessibleName(saveLabel + " " + value);
            saveButton.addActionListener(e -> {
                if (AetherPathListEditor.this.isEnabled()) {
                    commitEdit();
                }
            });
            cancelButton = new RowButton(cancelLabel, RowButton.Kind.GHOST);
            cancelButton.getAccessibleContext().setAccessibleName(cancelLabel);
            cancelButton.addActionListener(e -> {
                if (AetherPathListEditor.this.isEnabled()) {
                    cancelEdit();
                }
            });
            add(editInput);
            add(saveButton);
            add(cancelButton);
            attachHover(editInput);
            attachHover(editInput.textField());
            attachHover(saveButton);
            attachHover(cancelButton);
            edit.set(1.0, theme().reducedMotion() ? 0 : Motion.FAST_MS);
            applyEnabled();
            startTimerIfNeeded();
            revalidate();
            repaint();
        }

        private void applyEnabled() {
            boolean active = AetherPathListEditor.this.isEnabled() && !leaving;
            if (editInput != null) {
                editInput.setEnabled(active);
            }
            if (editButton != null) {
                editButton.setEnabled(active);
            }
            if (removeButton != null) {
                removeButton.setEnabled(active);
            }
            if (saveButton != null) {
                saveButton.setEnabled(active);
            }
            if (cancelButton != null) {
                cancelButton.setEnabled(active);
            }
        }

        private void applyTheme(AetherTheme theme) {
            if (editInput != null) {
                editInput.setTheme(theme);
            }
            repaint();
        }

        private boolean beginLeaving(boolean reducedMotion) {
            leaving = true;
            hovered = false;
            hover.set(0.0, 0);
            applyEnabled();
            if (reducedMotion) {
                leave.value = 1.0;
                leave.active = false;
                leaveFinished = true;
                repaint();
                return true;
            }
            leave.set(1.0, Motion.SLOW_MS);
            startTimerIfNeeded();
            repaint();
            return false;
        }

        private boolean isAnimating() {
            return enter.active || edit.active || hover.active || leave.active
                    || (tweenTimer != null && tweenTimer.isRunning());
        }

        private void startTimerIfNeeded() {
            if (tweenTimer != null) {
                return;
            }
            if (!enter.active && !edit.active && !hover.active && !leave.active) {
                return;
            }
            tweenTimer = new Timer(16, e -> advanceTweens());
            tweenTimer.setCoalesce(true);
            tweenTimer.start();
        }

        private void stopTimer() {
            if (tweenTimer != null) {
                tweenTimer.stop();
                tweenTimer = null;
            }
        }

        private void advanceTweens() {
            enter.advance();
            edit.advance();
            hover.advance();
            leave.advance();
            boolean removeNow = leaving && !leaveFinished && !leave.active
                    && leave.value >= 0.9999;
            if (removeNow) {
                leaveFinished = true;
            }
            if (!enter.active && !edit.active && !hover.active && !leave.active) {
                stopTimer();
            }
            if (removeNow) {
                finishLeaving(this);
            } else {
                repaint();
            }
        }

        @Override
        public void doLayout() {
            int width = getWidth();
            int height = getHeight();
            if (width <= 0 || height <= 0) {
                return;
            }
            int indexWidth = indexWidth();
            int valueX = ROW_PADDING_LEFT + indexWidth + ROW_INLINE_GAP;
            int right = width - ROW_PADDING_RIGHT;
            if (editing) {
                int saveW = saveButton == null ? 0 : saveButton.getPreferredSize().width;
                int cancelW = cancelButton == null ? 0 : cancelButton.getPreferredSize().width;
                int buttonH = rowButtonHeight();
                int buttonY = (height - buttonH) / 2;
                int actionsWidth = saveW + ACTION_GAP + cancelW;
                int inputRight = right - actionsWidth - ROW_INLINE_GAP;
                if (cancelButton != null) {
                    cancelButton.setBounds(right - cancelW, buttonY, cancelW, buttonH);
                }
                if (saveButton != null) {
                    saveButton.setBounds(right - cancelW - ACTION_GAP - saveW,
                            buttonY, saveW, buttonH);
                }
                if (editInput != null) {
                    int inputWidth = Math.max(1, inputRight - valueX);
                    editInput.setBounds(valueX, -EDIT_INPUT_OVERFLOW, inputWidth,
                            height + EDIT_INPUT_OVERFLOW * 2);
                }
            } else {
                int editW = editButton == null ? 0 : editButton.getPreferredSize().width;
                int removeW = removeButton == null ? 0 : removeButton.getPreferredSize().width;
                int buttonH = rowButtonHeight();
                int buttonY = (height - buttonH) / 2;
                if (removeButton != null) {
                    removeButton.setBounds(right - removeW, buttonY, removeW, buttonH);
                }
                if (editButton != null) {
                    editButton.setBounds(right - removeW - ACTION_GAP - editW,
                            buttonY, editW, buttonH);
                }
            }
        }

        private int indexWidth() {
            FontMetrics fm = getFontMetrics(indexFont());
            return Math.max(INDEX_MIN_WIDTH,
                    fm.stringWidth(String.valueOf(Math.max(1, ordinal + 1))) + INDEX_PADDING_H * 2);
        }

        private int actionsWidth() {
            if (editing) {
                int saveW = saveButton == null ? 0 : saveButton.getPreferredSize().width;
                int cancelW = cancelButton == null ? 0 : cancelButton.getPreferredSize().width;
                return saveW + ACTION_GAP + cancelW;
            }
            int editW = editButton == null ? 0 : editButton.getPreferredSize().width;
            int removeW = removeButton == null ? 0 : removeButton.getPreferredSize().width;
            return editW + ACTION_GAP + removeW;
        }

        @Override
        protected void paintComponent(Graphics g) {
            super.paintComponent(g);
            int width = getWidth();
            int height = getHeight();
            boolean rootEnabled = AetherPathListEditor.this.isEnabled();
            if (width <= 0 || height <= 0) {
                return;
            }
            Graphics2D g2 = (Graphics2D) g.create();
            AetherPainter.enableQuality(g2);
            SurfaceStyle style = resolveSurfaceStyle();
            Palette palette = palette();
            double radius = effectiveRadius(RadiusShape.CONTROL);
            double ownAlpha = rootEnabled ? 1.0 : DISABLED_ALPHA;

            if (edit.value > 0.01) {
                ShadowSpec base = Tokens.shadowDirectional(theme().themeMode());
                ShadowSpec spec = new ShadowSpec(base.x(), base.y(), base.blur(), base.spread(),
                        base.rgb(), base.opacity() * clamp01(edit.value));
                AetherPainter.paintSoftShadow(g2, AetherPainter.rounded(0, 0, width, height, radius),
                        radius, spec, theme());
            }

            RoundRectangle2D.Double rowShape = AetherPainter.rounded(0, 0, width, height, radius);
            g2.setColor(AetherColors.withAlpha(palette.color(ColorRole.SOFT),
                    (style.translucent() ? style.softOpacity() : 1.0) * ownAlpha));
            g2.fill(rowShape);
            double emphasis = Math.max(clamp01(hover.value), clamp01(edit.value));
            if (emphasis > 0.0) {
                g2.setColor(AetherColors.withAlpha(palette.color(ColorRole.SURFACE),
                        (style.translucent() ? style.fillOpacity() : 1.0) * emphasis * ownAlpha));
                g2.fill(rowShape);
            }

            double micro = effectiveRadius(RadiusShape.MICRO);
            Font indexFont = indexFont();
            FontMetrics indexFm = getFontMetrics(indexFont);
            int indexWidth = indexWidth();
            int indexHeight = INDEX_HEIGHT;
            int indexY = (height - indexHeight) / 2;
            RoundRectangle2D.Double indexBadge = AetherPainter.rounded(
                    ROW_PADDING_LEFT, indexY, indexWidth, indexHeight, micro);
            g2.setColor(AetherColors.withAlpha(palette.color(ColorRole.SURFACE),
                    (style.translucent() ? style.fillOpacity() : 1.0) * ownAlpha));
            g2.fill(indexBadge);
            AetherPainter.drawCenteredText(g2, String.valueOf(ordinal + 1), indexFont,
                    AetherColors.withAlpha(palette.color(ColorRole.MUTED), ownAlpha), indexBadge);

            if (!editing) {
                int valueX = ROW_PADDING_LEFT + indexWidth + ROW_INLINE_GAP;
                int available = width - ROW_PADDING_RIGHT - actionsWidth() - ROW_INLINE_GAP - valueX;
                Font font = valueFont();
                FontMetrics fm = getFontMetrics(font);
                int baseline = (height - fm.getHeight()) / 2 + fm.getAscent();
                Graphics2D gg = (Graphics2D) g2.create();
                AetherPainter.enableQuality(gg);
                if (!rootEnabled) {
                    gg.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER,
                            (float) DISABLED_ALPHA));
                }
                gg.clipRect(valueX, 0, Math.max(0, available), height);
                gg.setFont(font);
                gg.setColor(palette.color(ColorRole.TEXT));
                String shown = ellipsize(fm, value, Math.max(0, available));
                if (!shown.isEmpty()) {
                    gg.drawString(shown, valueX, baseline);
                }
                gg.dispose();
            }
            g2.dispose();
        }

        @Override
        public void paint(Graphics g) {
            double enterValue = clamp01(enter.value);
            double leaveValue = clamp01(leave.value);
            double factor = enterValue * (1.0 - leaveValue);
            double translateY = -ROW_TRANSLATE * (1.0 - enterValue)
                    - ROW_TRANSLATE * leaveValue;
            if (factor >= 0.999 && Math.abs(translateY) < 0.01) {
                super.paint(g);
                return;
            }
            if (factor <= 0.0 && leaveFinished) {
                return;
            }
            Graphics2D g2 = (Graphics2D) g.create();
            AetherPainter.enableQuality(g2);
            if (Math.abs(translateY) >= 0.01) {
                g2.translate(0, translateY);
            }
            g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER,
                    (float) Math.max(0.0, factor)));
            super.paint(g2);
            g2.dispose();
        }
    }

    // ------------------------------------------------------------------ compact row button

    private final class RowButton extends JButton {
        private static final long serialVersionUID = 1L;

        enum Kind {
            GHOST,
            PRIMARY,
            DANGER
        }

        private final Kind kind;
        private boolean hovered;
        private boolean keyboardFocus;

        RowButton(String text, Kind kind) {
            super(text);
            this.kind = kind;
            setOpaque(false);
            setContentAreaFilled(false);
            setBorderPainted(false);
            setFocusPainted(false);
            setRolloverEnabled(false);
            setBorder(BorderFactory.createEmptyBorder());
            setFocusable(true);
            setCursor(Cursor.getPredefinedCursor(Cursor.HAND_CURSOR));
            getAccessibleContext().setAccessibleName(text);
            getAccessibleContext().setAccessibleDescription("Aether path list button");
            addMouseListener(new MouseAdapter() {
                @Override
                public void mouseEntered(MouseEvent e) {
                    hovered = true;
                    repaint();
                }

                @Override
                public void mouseExited(MouseEvent e) {
                    hovered = false;
                    repaint();
                }
            });
            addFocusListener(new FocusAdapter() {
                @Override
                public void focusGained(FocusEvent e) {
                    keyboardFocus = true;
                    repaint();
                }

                @Override
                public void focusLost(FocusEvent e) {
                    keyboardFocus = false;
                    repaint();
                }
            });
            getInputMap(JComponent.WHEN_FOCUSED).put(
                    KeyStroke.getKeyStroke(KeyEvent.VK_ENTER, 0, false), "aether-path-activate");
            getActionMap().put("aether-path-activate", new AbstractAction() {
                @Override
                public void actionPerformed(ActionEvent e) {
                    if (RowButton.this.isEnabled()) {
                        doClick();
                    }
                }
            });
        }

        private Font buttonFont() {
            return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, ROW_BUTTON_FONT_SIZE);
        }

        @Override
        public Dimension getPreferredSize() {
            FontMetrics fm = getFontMetrics(buttonFont());
            int textWidth = fm.stringWidth(getText());
            int width = Math.max(44, textWidth + ROW_BUTTON_PADDING_H * 2);
            return new Dimension(width, rowButtonHeight());
        }

        @Override
        public void doClick() {
            if (!isEnabled()) {
                return;
            }
            fireActionPerformed(new ActionEvent(this, ActionEvent.ACTION_PERFORMED,
                    getActionCommand()));
        }

        @Override
        public void setEnabled(boolean enabled) {
            super.setEnabled(enabled);
            if (!enabled) {
                hovered = false;
                keyboardFocus = false;
            }
            setCursor(Cursor.getPredefinedCursor(enabled
                    ? Cursor.HAND_CURSOR : Cursor.DEFAULT_CURSOR));
            repaint();
        }

        @Override
        protected void paintComponent(Graphics g) {
            int width = getWidth();
            int height = getHeight();
            if (width <= 0 || height <= 0) {
                return;
            }
            Graphics2D g2 = (Graphics2D) g.create();
            AetherPainter.enableQuality(g2);
            if (!isEnabled()) {
                g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER,
                        (float) DISABLED_ALPHA));
            }
            SurfaceStyle style = resolveSurfaceStyle();
            Palette palette = palette();
            double radius = effectiveRadius(RadiusShape.MICRO);
            RoundRectangle2D.Double shape = AetherPainter.rounded(0, 0, width, height, radius);
            Color textColor;
            switch (kind) {
                case PRIMARY -> {
                    Color base = palette.color(ColorRole.PRIMARY);
                    if (hovered && isEnabled()) {
                        base = AetherColors.mix(base, Color.WHITE,
                                theme().themeMode() == aether.ui.token.ThemeMode.DARK ? 0.06f : 0.08f);
                    }
                    ShadowSpec shadow = Tokens.shadowDirectional(theme().themeMode());
                    AetherPainter.paintSoftShadow(g2, shape, radius, shadow, theme());
                    AetherPainter.paintGlassSurface(g2, shape, theme(), style, base, base, base,
                            style.actionOpacity(), true);
                    textColor = palette.color(ColorRole.ON_PRIMARY);
                }
                case DANGER -> {
                    if (hovered || keyboardFocus) {
                        g2.setColor(AetherColors.withAlpha(palette.color(ColorRole.DANGER_SOFT),
                                style.translucent() ? style.softOpacity() : 1.0));
                        g2.fill(shape);
                    }
                    textColor = palette.color(ColorRole.DANGER);
                }
                default -> {
                    if (hovered) {
                        g2.setColor(AetherColors.withAlpha(palette.color(ColorRole.SOFT),
                                style.translucent() ? style.softOpacity() : 1.0));
                        g2.fill(shape);
                    }
                    textColor = palette.color(ColorRole.TEXT);
                }
            }
            AetherPainter.drawCenteredText(g2, getText(), buttonFont(), textColor, shape);
            if (keyboardFocus) {
                RoundRectangle2D.Double ringShape = AetherPainter.rounded(
                        3, 3, width - 6, height - 6, Math.max(0, radius - 1));
                AetherPainter.paintFocusRing(g2, ringShape, radius, palette.color(ColorRole.ACCENT));
            }
            g2.dispose();
        }
    }
}
