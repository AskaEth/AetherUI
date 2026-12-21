// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    public enum AetherTableAlign
    {
        Left = 0,
        Center = 1,
        Right = 2,
    }

    /// <summary>Column definition for AetherTable: caption, pixel width and text alignment.</summary>
    public sealed class AetherTableColumn
    {
        public string Title { get; set; }
        public int Width { get; set; }
        public AetherTableAlign Align { get; set; }

        public AetherTableColumn(string title, int width = AetherTable.DefaultColumnWidth, AetherTableAlign align = AetherTableAlign.Left)
        {
            Title = title ?? string.Empty;
            Width = width > 0 ? width : AetherTable.DefaultColumnWidth;
            Align = align;
        }
    }

    /// <summary>Row definition for AetherTable: cells plus an optional disabled text state.</summary>
    public sealed class AetherTableRow
    {
        public string[] Cells { get; set; }
        public bool Disabled { get; set; }

        public AetherTableRow(params string[] cells)
            : this(false, cells)
        {
        }

        public AetherTableRow(bool disabled, params string[] cells)
        {
            Disabled = disabled;
            Cells = cells ?? new string[0];
        }
    }

    /// <summary>
    /// Data table with a header row, zebra rows, hover and selected states, a ScrollView host,
    /// per-column alignment, rounded top corners on the header and bottom corners on the last
    /// row, and an empty state. The root surface plus header/zebra fills follow ContainerMode
    /// (OFF by default: header and row fills are transparent while text, hover and selected
    /// feedback stay visible). Basic keyboard navigation moves selection with Up/Down/Home/End
    /// and raises RowActivated with Enter/Space. No border and no inner shadow.
    /// </summary>
    public sealed class AetherTable : AetherElement
    {
        public const int DefaultColumnWidth = 160;
        public const int CellPaddingHorizontal = 16;
        public const int RowExtraHeight = 4;
        public const int SelectedBarWidth = 3;
        public const int SelectedBarHeight = 24;
        public const float SelectedTintAlpha = 0.14f;
        public const float DisabledRowTextAlpha = 0.7f;
        public const string DefaultEmptyText = "暂无数据";

        private sealed class RowView
        {
            public VisualElement Row;
            public Label[] Cells;
            public VisualElement SelectedBar;
        }

        private readonly List<AetherTableColumn> _columns = new List<AetherTableColumn>();
        private readonly List<AetherTableRow> _rows = new List<AetherTableRow>();
        private readonly List<RowView> _rowViews = new List<RowView>();
        private readonly List<Label> _headerCells = new List<Label>();
        private readonly VisualElement _headerRow;
        private readonly VisualElement _rowsContainer;
        private readonly ScrollView _scrollView;
        private readonly Label _emptyLabel;
        private readonly AetherFocusRingElement _focusRing;
        private string _emptyText = DefaultEmptyText;
        private int _selectedRow = -1;
        private int _hoverRow = -1;
        private bool _pointerDown;
        private bool _keyboardFocus;
        private bool _showFocusRing;

        public AetherTable(AetherTheme theme = null)
            : base(theme)
        {
            focusable = true;
            tabIndex = 0;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.overflow = Overflow.Hidden;
            style.minWidth = 320;
            style.flexShrink = 0;

            _scrollView = new ScrollView(ScrollViewMode.VerticalAndHorizontal);
            _scrollView.name = "aether-table-scroll";
            _scrollView.style.flexGrow = 1f;
            _scrollView.style.flexShrink = 1f;
            _scrollView.style.backgroundColor = Color.clear;
            AetherStyle.SetBorderless(_scrollView);
            Add(_scrollView);

            _headerRow = new VisualElement();
            _headerRow.name = "aether-table-header";
            _headerRow.style.flexDirection = FlexDirection.Row;
            _headerRow.style.alignItems = Align.Stretch;
            _headerRow.style.flexShrink = 0f;
            _scrollView.Add(_headerRow);

            _rowsContainer = new VisualElement();
            _rowsContainer.name = "aether-table-rows";
            _rowsContainer.style.flexDirection = FlexDirection.Column;
            _rowsContainer.style.alignItems = Align.Stretch;
            _rowsContainer.style.flexShrink = 0f;
            _scrollView.Add(_rowsContainer);

            _emptyLabel = new Label();
            _emptyLabel.name = "aether-table-empty";
            _emptyLabel.pickingMode = PickingMode.Ignore;
            _emptyLabel.style.display = DisplayStyle.None;
            Add(_emptyLabel);

            _focusRing = CreateFocusRing(AetherFocusPlacement.Inside);
            InstallEvents();
            UpdateAccessible();
            RefreshStyle();
        }

        public AetherTable(AetherTheme theme, IEnumerable<AetherTableColumn> columns)
            : this(theme)
        {
            if (columns != null)
            {
                foreach (AetherTableColumn column in columns)
                {
                    if (column != null)
                    {
                        _columns.Add(new AetherTableColumn(column.Title, column.Width, column.Align));
                    }
                }
                RebuildVisuals();
                RefreshStyle();
            }
        }

        public event Action<int> SelectionChanged;
        public event Action<int> RowActivated;

        public IReadOnlyList<AetherTableColumn> Columns
        {
            get { return _columns; }
        }

        public IReadOnlyList<AetherTableRow> Rows
        {
            get { return _rows; }
        }

        public int ColumnCount
        {
            get { return _columns.Count; }
        }

        public int RowCount
        {
            get { return _rows.Count; }
        }

        public string EmptyText
        {
            get { return _emptyText; }
            set
            {
                _emptyText = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public int SelectedRow
        {
            get { return _selectedRow; }
        }

        public int HoverRow
        {
            get { return _hoverRow; }
        }

        public int HeaderHeightPx
        {
            get { return ControlHeight; }
        }

        public int RowHeightPx
        {
            get { return ControlHeight + RowExtraHeight; }
        }

        public int EffectiveRadiusPx
        {
            get { return AppliedRadiusPx; }
        }

        public int HeaderRadiusPx { get; private set; }
        public int LastRowRadiusPx { get; private set; }
        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }

        public Color ContentBackgroundColor { get; private set; }
        public Color HeaderFillColor { get; private set; }
        public Color HeaderTextColor { get; private set; }
        public Color CellTextColor { get; private set; }
        public Color SelectedAccentColor { get; private set; }
        public Color HoverFillColor { get; private set; }
        public Color SelectedFillColor { get; private set; }
        public Color FocusAccent { get; private set; }
        public float EffectiveTransitionMs
        {
            get { return TransitionDurationMs; }
        }

        public VisualElement HeaderElement
        {
            get { return _headerRow; }
        }

        public VisualElement RowsContainer
        {
            get { return _rowsContainer; }
        }

        public ScrollView ScrollViewElement
        {
            get { return _scrollView; }
        }

        public Label EmptyLabel
        {
            get { return _emptyLabel; }
        }

        public AetherFocusRingElement FocusRing
        {
            get { return _focusRing; }
        }

        public bool IsFocusRingVisible
        {
            get { return _showFocusRing || _keyboardFocus; }
        }

        public bool IsEmpty
        {
            get { return _rows.Count == 0; }
        }

        public int AddColumn(string title, int width = DefaultColumnWidth, AetherTableAlign align = AetherTableAlign.Left)
        {
            _columns.Add(new AetherTableColumn(title, width, align));
            RebuildVisuals();
            RefreshStyle();
            return _columns.Count - 1;
        }

        public string ColumnTitle(int index)
        {
            return index >= 0 && index < _columns.Count ? _columns[index].Title : string.Empty;
        }

        public int ColumnWidth(int index)
        {
            return index >= 0 && index < _columns.Count ? _columns[index].Width : 0;
        }

        public void SetColumnWidth(int index, int width)
        {
            if (index < 0 || index >= _columns.Count || width <= 0)
            {
                return;
            }
            _columns[index].Width = width;
            RefreshStyle();
        }

        public AetherTableAlign ColumnAlign(int index)
        {
            return index >= 0 && index < _columns.Count ? _columns[index].Align : AetherTableAlign.Left;
        }

        public int AddRow(params string[] cells)
        {
            return AddRowWithDisabled(false, cells);
        }

        public int AddRowWithDisabled(bool disabled, params string[] cells)
        {
            _rows.Add(new AetherTableRow(disabled, cells));
            RebuildVisuals();
            RefreshStyle();
            return _rows.Count - 1;
        }

        public void AddRow(AetherTableRow row)
        {
            if (row == null)
            {
                return;
            }
            _rows.Add(new AetherTableRow(row.Disabled, row.Cells));
            RebuildVisuals();
            RefreshStyle();
        }

        public string CellAt(int row, int column)
        {
            if (row < 0 || row >= _rows.Count)
            {
                return string.Empty;
            }
            string[] cells = _rows[row].Cells;
            if (cells == null || column < 0 || column >= cells.Length)
            {
                return string.Empty;
            }
            return cells[column] ?? string.Empty;
        }

        public bool IsRowDisabled(int row)
        {
            return row >= 0 && row < _rows.Count && _rows[row].Disabled;
        }

        public void ClearRows()
        {
            _rows.Clear();
            _selectedRow = -1;
            _hoverRow = -1;
            RebuildVisuals();
            UpdateAccessible();
            RefreshStyle();
        }

        public void SelectRow(int row)
        {
            SelectRow(row, true);
        }

        public void SelectRow(int row, bool notify)
        {
            if (row < -1 || row >= _rows.Count)
            {
                return;
            }
            if (row >= 0 && _rows[row].Disabled)
            {
                return;
            }
            if (row == _selectedRow)
            {
                return;
            }
            _selectedRow = row;
            UpdateAccessible();
            RefreshStyle();
            if (notify && SelectionChanged != null)
            {
                SelectionChanged(_selectedRow);
            }
        }

        public void ClearSelection()
        {
            SelectRow(-1, true);
        }

        public void SetHoverRow(int row)
        {
            if (row < -1 || row >= _rows.Count)
            {
                return;
            }
            if (row >= 0 && _rows[row].Disabled)
            {
                return;
            }
            if (row == _hoverRow)
            {
                return;
            }
            _hoverRow = row;
            RefreshStyle();
        }

        public void SetShowFocusRing(bool show)
        {
            _showFocusRing = show;
            RefreshStyle();
        }

        public bool SelectNext()
        {
            return MoveSelection(1);
        }

        public bool SelectPrevious()
        {
            return MoveSelection(-1);
        }

        public bool SelectFirst()
        {
            int next = FindSelectable(-1, 1);
            if (next >= 0)
            {
                SelectRow(next, true);
                return true;
            }
            return false;
        }

        public bool SelectLast()
        {
            int next = FindSelectable(_rows.Count, -1);
            if (next >= 0)
            {
                SelectRow(next, true);
                return true;
            }
            return false;
        }

        public bool MoveSelection(int delta)
        {
            if (_rows.Count == 0 || delta == 0)
            {
                return false;
            }
            int direction = delta > 0 ? 1 : -1;
            int start = _selectedRow;
            int remaining = Mathf.Abs(delta);
            int next = start;
            for (int step = 0; step < remaining; step++)
            {
                int found = FindSelectable(next, direction);
                if (found < 0)
                {
                    break;
                }
                next = found;
            }
            if (next >= 0 && next != _selectedRow)
            {
                SelectRow(next, true);
                return true;
            }
            return false;
        }

        public bool HandleKey(KeyCode keyCode)
        {
            if (!enabledSelf || _rows.Count == 0)
            {
                return false;
            }
            switch (keyCode)
            {
                case KeyCode.DownArrow:
                    return MoveSelection(1);
                case KeyCode.UpArrow:
                    return MoveSelection(-1);
                case KeyCode.Home:
                    return SelectFirst();
                case KeyCode.End:
                    return SelectLast();
                case KeyCode.Return:
                case KeyCode.KeypadEnter:
                case KeyCode.Space:
                    if (_selectedRow >= 0 && _selectedRow < _rows.Count && !_rows[_selectedRow].Disabled)
                    {
                        if (RowActivated != null)
                        {
                            RowActivated(_selectedRow);
                        }
                        return true;
                    }
                    return false;
                default:
                    return false;
            }
        }

        public VisualElement RowElement(int row)
        {
            return row >= 0 && row < _rowViews.Count ? _rowViews[row].Row : null;
        }

        public Label CellElement(int row, int column)
        {
            if (row < 0 || row >= _rowViews.Count)
            {
                return null;
            }
            Label[] cells = _rowViews[row].Cells;
            return column >= 0 && column < cells.Length ? cells[column] : null;
        }

        public Label HeaderCellElement(int column)
        {
            return column >= 0 && column < _headerCells.Count ? _headerCells[column] : null;
        }

        public VisualElement SelectedBarElement(int row)
        {
            return row >= 0 && row < _rowViews.Count ? _rowViews[row].SelectedBar : null;
        }

        public Color RowFillColor(int row)
        {
            return row >= 0 && row < _rowViews.Count ? _rowViews[row].Row.style.backgroundColor.value : Color.clear;
        }

        public Color RowCellTextColor(int row, int column)
        {
            Label label = CellElement(row, column);
            return label != null ? label.style.color.value : Color.clear;
        }

        public bool IsRowSelected(int row)
        {
            return row == _selectedRow && row >= 0 && row < _rows.Count;
        }

        public bool IsRowHovered(int row)
        {
            return row == _hoverRow && row >= 0 && row < _rows.Count;
        }

        protected override void ClearInteractionState()
        {
            _hoverRow = -1;
            _pointerDown = false;
            _keyboardFocus = false;
            _showFocusRing = false;
        }

        private int FindSelectable(int from, int direction)
        {
            if (_rows.Count == 0)
            {
                return -1;
            }
            int index = from;
            for (int step = 0; step < _rows.Count; step++)
            {
                index += direction;
                if (index < 0)
                {
                    index = _rows.Count - 1;
                }
                else if (index >= _rows.Count)
                {
                    index = 0;
                }
                if (!_rows[index].Disabled)
                {
                    return index;
                }
            }
            return -1;
        }

        private void InstallEvents()
        {
            RegisterCallback<PointerDownEvent>(evt =>
            {
                if (!enabledSelf || evt.button != 0)
                {
                    return;
                }
                _pointerDown = true;
                _keyboardFocus = false;
                if (panel != null)
                {
                    Focus();
                }
                RefreshStyle();
            });
            RegisterCallback<PointerUpEvent>(evt =>
            {
                _pointerDown = false;
            });
            RegisterCallback<FocusInEvent>(evt =>
            {
                if (!_pointerDown)
                {
                    _keyboardFocus = true;
                    RefreshStyle();
                }
            });
            RegisterCallback<FocusOutEvent>(evt =>
            {
                _keyboardFocus = false;
                RefreshStyle();
            });
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (HandleKey(evt.keyCode))
                {
                    evt.StopPropagation();
                }
            });
        }

        private void RebuildVisuals()
        {
            _headerRow.Clear();
            _headerCells.Clear();
            _rowsContainer.Clear();
            _rowViews.Clear();

            int totalWidth = 0;
            for (int c = 0; c < _columns.Count; c++)
            {
                AetherTableColumn column = _columns[c];
                totalWidth += Mathf.Max(1, column.Width);
                Label label = new Label(column.Title);
                label.name = "aether-table-header-cell-" + c;
                label.pickingMode = PickingMode.Ignore;
                label.style.width = Mathf.Max(1, column.Width);
                label.style.flexShrink = 0f;
                label.style.paddingLeft = CellPaddingHorizontal;
                label.style.paddingRight = CellPaddingHorizontal;
                label.style.unityTextAlign = Anchor(column.Align);
                _headerRow.Add(label);
                _headerCells.Add(label);
            }
            _headerRow.style.minWidth = totalWidth;
            _rowsContainer.style.minWidth = totalWidth;

            for (int r = 0; r < _rows.Count; r++)
            {
                int rowIndex = r;
                AetherTableRow rowData = _rows[r];
                RowView view = new RowView();
                VisualElement row = new VisualElement();
                row.name = "aether-table-row-" + r;
                row.style.flexDirection = FlexDirection.Row;
                row.style.alignItems = Align.Stretch;
                row.style.flexShrink = 0f;
                row.style.minWidth = totalWidth;

                VisualElement bar = new VisualElement();
                bar.name = "aether-table-selected-bar";
                bar.pickingMode = PickingMode.Ignore;
                bar.style.position = Position.Absolute;
                bar.style.left = 4;
                bar.style.width = SelectedBarWidth;
                bar.style.height = SelectedBarHeight;
                bar.style.top = (RowHeightPx - SelectedBarHeight) * 0.5f;
                bar.style.flexShrink = 0f;
                bar.style.display = DisplayStyle.None;
                row.Add(bar);

                Label[] cells = new Label[_columns.Count];
                for (int c = 0; c < _columns.Count; c++)
                {
                    AetherTableColumn column = _columns[c];
                    Label cell = new Label(CellAt(rowIndex, c));
                    cell.name = "aether-table-cell-" + r + "-" + c;
                    cell.pickingMode = PickingMode.Ignore;
                    cell.style.width = Mathf.Max(1, column.Width);
                    cell.style.flexShrink = 0f;
                    cell.style.paddingLeft = CellPaddingHorizontal;
                    cell.style.paddingRight = CellPaddingHorizontal;
                    cell.style.unityTextAlign = Anchor(column.Align);
                    row.Add(cell);
                    cells[c] = cell;
                }

                row.RegisterCallback<PointerEnterEvent>(evt =>
                {
                    if (enabledSelf && !rowData.Disabled)
                    {
                        SetHoverRow(rowIndex);
                    }
                });
                row.RegisterCallback<PointerLeaveEvent>(evt =>
                {
                    if (_hoverRow == rowIndex)
                    {
                        SetHoverRow(-1);
                    }
                });
                row.RegisterCallback<ClickEvent>(evt =>
                {
                    if (!enabledSelf || rowData.Disabled)
                    {
                        return;
                    }
                    SelectRow(rowIndex, true);
                });

                view.Row = row;
                view.Cells = cells;
                view.SelectedBar = bar;
                _rowViews.Add(view);
                _rowsContainer.Add(row);
            }
        }

        private static TextAnchor Anchor(AetherTableAlign align)
        {
            if (align == AetherTableAlign.Center)
            {
                return TextAnchor.MiddleCenter;
            }
            if (align == AetherTableAlign.Right)
            {
                return TextAnchor.MiddleRight;
            }
            return TextAnchor.MiddleLeft;
        }

        private static void SetCornerRadii(VisualElement element, float topLeft, float topRight, float bottomLeft, float bottomRight)
        {
            if (element == null)
            {
                return;
            }
            element.style.borderTopLeftRadius = topLeft;
            element.style.borderTopRightRadius = topRight;
            element.style.borderBottomLeftRadius = bottomLeft;
            element.style.borderBottomRightRadius = bottomRight;
        }

        private void UpdateAccessible()
        {
            if (string.IsNullOrEmpty(AccessibleName))
            {
                AccessibleName = "Data table";
            }
            string description = "Aether table, " + _rows.Count + " rows, " + _columns.Count + " columns";
            if (_selectedRow >= 0 && _selectedRow < _rows.Count)
            {
                description = "Aether table, selected row " + (_selectedRow + 1) + " of " + _rows.Count;
            }
            AccessibleDescription = description;
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            int radius = ResolveRadius(AetherRadiusShape.Panel);
            bool containerVisible = ContainerShellEnabled;
            ApplyBaseSurface(true);
            ContentBackgroundColor = containerVisible ? application.FillColor : Color.clear;
            HeaderRadiusPx = radius;
            LastRowRadiusPx = radius;

            Color primary = ResolveColor(AetherColorRole.Primary);
            Color mist = ResolveColor(AetherColorRole.Mist);
            Color surface = ResolveColor(AetherColorRole.Surface);
            Color soft = ResolveColor(AetherColorRole.Soft);
            Color text = ResolveColor(AetherColorRole.Text);
            Color muted = ResolveColor(AetherColorRole.Muted);

            int headerHeight = HeaderHeightPx;
            int rowHeight = RowHeightPx;

            HeaderFillColor = containerVisible
                ? AetherColor.WithAlpha(mist, resolution.TableHeadOpacity)
                : Color.clear;
            HeaderTextColor = muted;
            CellTextColor = text;
            SelectedAccentColor = primary;
            HoverFillColor = resolution.Translucent
                ? AetherColor.WithAlpha(primary, resolution.TableHoverOpacity)
                : soft;
            SelectedFillColor = AetherColor.WithAlpha(primary, SelectedTintAlpha);
            FocusAccent = primary;

            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.overflow = Overflow.Hidden;

            _scrollView.style.flexGrow = 1f;
            _scrollView.style.flexShrink = 1f;
            _scrollView.style.backgroundColor = Color.clear;
            AetherStyle.SetBorderless(_scrollView);

            _headerRow.style.height = headerHeight;
            _headerRow.style.minHeight = headerHeight;
            _headerRow.style.flexDirection = FlexDirection.Row;
            _headerRow.style.alignItems = Align.Stretch;
            _headerRow.style.backgroundColor = HeaderFillColor;
            AetherStyle.SetBorderless(_headerRow);
            SetCornerRadii(_headerRow, radius, radius, 0f, 0f);
            ApplyTransitionsTo(_headerRow);

            for (int c = 0; c < _headerCells.Count; c++)
            {
                Label label = _headerCells[c];
                label.text = ColumnTitle(c);
                label.style.height = headerHeight;
                label.style.minHeight = headerHeight;
                AetherStyle.ApplyText(label, ResolveTypography(AetherTypographyRole.Caption), HeaderTextColor);
                label.style.unityFontStyleAndWeight = FontStyle.Bold;
                label.style.unityTextAlign = Anchor(ColumnAlign(c));
                label.style.paddingLeft = CellPaddingHorizontal;
                label.style.paddingRight = CellPaddingHorizontal;
            }

            for (int r = 0; r < _rowViews.Count; r++)
            {
                RowView view = _rowViews[r];
                bool selected = IsRowSelected(r);
                bool hovered = IsRowHovered(r);
                bool disabled = IsRowDisabled(r);
                bool zebra = r % 2 == 1;

                Color rowFill = Color.clear;
                if (containerVisible && zebra)
                {
                    rowFill = AetherColor.WithAlpha(surface, resolution.TableRowOpacity);
                }
                if (hovered)
                {
                    rowFill = HoverFillColor;
                }
                if (selected)
                {
                    rowFill = AetherStyle.Over(rowFill, primary, SelectedTintAlpha);
                }

                view.Row.style.height = rowHeight;
                view.Row.style.minHeight = rowHeight;
                view.Row.style.flexDirection = FlexDirection.Row;
                view.Row.style.alignItems = Align.Stretch;
                view.Row.style.backgroundColor = rowFill;
                AetherStyle.SetBorderless(view.Row);
                bool isLast = r == _rowViews.Count - 1;
                SetCornerRadii(view.Row, 0f, 0f, isLast ? radius : 0f, isLast ? radius : 0f);
                ApplyTransitionsTo(view.Row);

                view.SelectedBar.style.backgroundColor = primary;
                AetherStyle.SetRadius(view.SelectedBar, SelectedBarWidth * 0.5f);
                view.SelectedBar.style.display = selected ? DisplayStyle.Flex : DisplayStyle.None;

                Color cellColor = disabled ? AetherColor.WithAlpha(muted, DisabledRowTextAlpha) : text;
                for (int c = 0; c < view.Cells.Length; c++)
                {
                    Label cell = view.Cells[c];
                    cell.text = CellAt(r, c);
                    cell.style.height = rowHeight;
                    cell.style.minHeight = rowHeight;
                    AetherStyle.ApplyText(cell, ResolveTypography(AetherTypographyRole.Control), cellColor);
                    cell.style.unityTextAlign = Anchor(ColumnAlign(c));
                    cell.style.paddingLeft = CellPaddingHorizontal;
                    cell.style.paddingRight = CellPaddingHorizontal;
                }
            }

            bool empty = _rows.Count == 0;
            _emptyLabel.text = _emptyText;
            _emptyLabel.style.display = empty ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_emptyLabel, ResolveTypography(AetherTypographyRole.Control), muted);
            _emptyLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            _emptyLabel.style.paddingTop = rowHeight;
            _emptyLabel.style.paddingBottom = rowHeight;
            _emptyLabel.style.paddingLeft = CellPaddingHorizontal;
            _emptyLabel.style.paddingRight = CellPaddingHorizontal;

            UpdateFocusRing(_focusRing, IsFocusRingVisible, primary, radius);
        }
    }
}
