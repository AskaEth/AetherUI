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
    public enum AetherChartType
    {
        Line = 0,
        Area = 1,
        Bar = 2,
        Sparkline = 3,
    }

    public static class AetherChartTypes
    {
        public static string Key(AetherChartType type)
        {
            switch (type)
            {
                case AetherChartType.Area:
                    return "area";
                case AetherChartType.Bar:
                    return "bar";
                case AetherChartType.Sparkline:
                    return "sparkline";
                default:
                    return "line";
            }
        }

        public static AetherChartType FromKey(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                string folded = key.Trim().ToLowerInvariant();
                if (folded == "area")
                {
                    return AetherChartType.Area;
                }
                if (folded == "bar")
                {
                    return AetherChartType.Bar;
                }
                if (folded == "sparkline")
                {
                    return AetherChartType.Sparkline;
                }
            }
            return AetherChartType.Line;
        }
    }

    public static class AetherChartTypeExtensions
    {
        public static string Key(this AetherChartType type)
        {
            return AetherChartTypes.Key(type);
        }
    }

    /// <summary>One named chart series. NaN and infinities represent missing samples.</summary>
    public sealed class AetherChartSeries
    {
        private readonly List<double> _values;

        public string Name { get; private set; }
        public IReadOnlyList<double> Values
        {
            get { return _values; }
        }

        public int ValueCount
        {
            get { return _values.Count; }
        }

        public AetherChartSeries(string name, params double[] values)
            : this(name, (IEnumerable<double>)values)
        {
        }

        public AetherChartSeries(string name, IEnumerable<double> values)
        {
            Name = name ?? string.Empty;
            _values = values != null ? new List<double>(values) : new List<double>();
        }

        public double ValueAt(int index)
        {
            return index >= 0 && index < _values.Count ? _values[index] : double.NaN;
        }
    }

    public readonly struct AetherChartBarSlot
    {
        public int SeriesIndex { get; }
        public int LabelIndex { get; }
        public Rect Rect { get; }

        public AetherChartBarSlot(int seriesIndex, int labelIndex, Rect rect)
        {
            SeriesIndex = seriesIndex;
            LabelIndex = labelIndex;
            Rect = rect;
        }
    }

    /// <summary>Legend entry button that toggles series visibility on click or Space/Enter.</summary>
    public sealed class AetherChartLegendItem : VisualElement
    {
        private readonly VisualElement _swatch;
        private readonly Label _label;

        public int SeriesIndex { get; private set; }
        public string SeriesName { get; private set; }
        public string AccessibleName { get; set; }
        public string AccessibleDescription { get; set; }
        public bool IsHidden { get; internal set; }
        public Color SwatchColor { get; internal set; }
        public Color TextColor { get; internal set; }

        public VisualElement SwatchElement
        {
            get { return _swatch; }
        }

        public Label LabelElement
        {
            get { return _label; }
        }

        public event Action<AetherChartLegendItem> Activated;

        internal AetherChartLegendItem(int seriesIndex, string name)
        {
            SeriesIndex = seriesIndex;
            SeriesName = name ?? string.Empty;
            focusable = true;
            tabIndex = 0;
            style.flexDirection = FlexDirection.Row;
            style.alignItems = Align.Center;
            style.minHeight = 32;
            style.paddingLeft = 8;
            style.paddingRight = 8;
            style.marginRight = 4;
            style.marginBottom = 4;

            _swatch = new VisualElement();
            _swatch.name = "aether-chart-legend-swatch";
            _swatch.pickingMode = PickingMode.Ignore;
            _swatch.style.width = 24;
            _swatch.style.height = 3;
            _swatch.style.marginRight = 8;
            _swatch.style.flexShrink = 0;
            AetherStyle.SetRadius(_swatch, 1.5f);
            Add(_swatch);

            _label = new Label(SeriesName);
            _label.name = "aether-chart-legend-label";
            _label.pickingMode = PickingMode.Ignore;
            Add(_label);

            RegisterCallback<ClickEvent>(evt =>
            {
                if (Activated != null)
                {
                    Activated(this);
                }
            });
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode == KeyCode.Space || evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                {
                    if (Activated != null)
                    {
                        Activated(this);
                    }
                    evt.StopPropagation();
                }
            });
        }

        internal void ApplyStyle(Color swatchColor, Color textColor, bool hidden, AetherTypographySpec spec)
        {
            IsHidden = hidden;
            SwatchColor = swatchColor;
            TextColor = textColor;
            _swatch.style.backgroundColor = swatchColor;
            style.opacity = hidden ? 0.45f : 1f;
            AetherStyle.ApplyText(_label, spec, textColor);
            _label.text = SeriesName;
            AccessibleName = SeriesName;
            AccessibleDescription = hidden ? "Hidden" : "Visible";
        }
    }

    /// <summary>
    /// Data chart supporting Line, Area, Bar and Sparkline geometry with up to four named
    /// series bound to dataBlue/dataRose/dataTeal/dataSlate and distinct dash patterns.
    /// Non-finite values (NaN, infinities) break line/area traces and skip bars while the
    /// summary and data table show the missing marker. Includes grid, axis labels, a toggleable
    /// legend, a text summary, an expandable data table, keyboard sample inspection and a
    /// reduced-motion-aware refresh fade. Plot geometry is drawn through generateVisualContent
    /// using the shared AetherMeshBuilder/AetherMeshAccumulator. The root surface follows
    /// ContainerMode (OFF by default) plus local surface/transparency/radius overrides.
    /// No border and no inner shadow.
    /// </summary>
    public sealed class AetherChart : AetherElement
    {
        public const int MaxSeries = 4;
        public const int MinPlotHeight = 192;
        public const int SparklinePlotHeight = 64;
        public const int ContentPadding = 16;
        public const int PlotLeftInset = 48;
        public const float PlotLineWidth = 2f;
        public const float AreaFillAlpha = 0.12f;
        public const float GridLineAlpha = 0.20f;
        public const float BaselineAlpha = 0.35f;
        public const float RefreshMinOpacity = 0.75f;
        public const string DefaultTitle = "趋势";
        public const string DefaultDataToggleLabel = "查看全部数据";
        public const string DefaultDataCollapseLabel = "收起数据";
        public const string MissingText = "缺测";
        public const string EmptyText = "暂无数据";

        private static readonly AetherColorRole[] SeriesRoles =
        {
            AetherColorRole.DataBlue,
            AetherColorRole.DataRose,
            AetherColorRole.DataTeal,
            AetherColorRole.DataSlate,
        };

        private static readonly int[] DashLong = { 9, 5 };
        private static readonly int[] DashDot = { 2, 5 };
        private static readonly int[] DashDashDot = { 10, 4, 2, 4 };

        private readonly Label _titleLabel;
        private readonly Label _unitLabel;
        private readonly VisualElement _legendRow;
        private readonly VisualElement _plotHost;
        private readonly VisualElement _plot;
        private readonly VisualElement _axisColumn;
        private readonly Label _axisMaxLabel;
        private readonly Label _axisMidLabel;
        private readonly Label _axisMinLabel;
        private readonly VisualElement _timeAxisRow;
        private readonly Label _timeFirstLabel;
        private readonly Label _timeLastLabel;
        private readonly Label _emptyLabel;
        private readonly Label _summaryLabel;
        private readonly AetherButton _dataToggleButton;
        private readonly VisualElement _dataTable;
        private readonly List<Label> _dataTableHeaderLabels = new List<Label>();
        private readonly List<List<Label>> _dataTableRowLabels = new List<List<Label>>();
        private readonly AetherFocusRingElement _focusRing;
        private readonly List<AetherChartSeries> _series = new List<AetherChartSeries>();
        private readonly List<string> _labels = new List<string>();
        private readonly List<AetherChartLegendItem> _legendItems = new List<AetherChartLegendItem>();
        private readonly HashSet<string> _hiddenSeriesNames = new HashSet<string>(StringComparer.Ordinal);

        private AetherChartType _chartType = AetherChartType.Line;
        private string _title = DefaultTitle;
        private string _unit = string.Empty;
        private string _dataToggleLabel = DefaultDataToggleLabel;
        private string _dataCollapseLabel = DefaultDataCollapseLabel;
        private bool _dataToggleVisible = true;
        private int _selectedIndex = -1;
        private bool _dataExpanded;
        private double _dataToggleProgress;
        private float _refreshProgress = 1f;
        private IVisualElementScheduledItem _refreshAnimation;
        private bool _pointerDown;
        private bool _keyboardFocus;
        private bool _showFocusRing;

        public AetherChart(AetherTheme theme = null)
            : base(theme)
        {
            focusable = true;
            tabIndex = 0;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.paddingTop = ContentPadding;
            style.paddingBottom = ContentPadding;
            style.paddingLeft = ContentPadding;
            style.paddingRight = ContentPadding;

            _titleLabel = new Label();
            _titleLabel.name = "aether-chart-title";
            _titleLabel.pickingMode = PickingMode.Ignore;
            _titleLabel.style.flexGrow = 1f;
            _titleLabel.style.flexShrink = 1f;
            Add(_titleLabel);

            _unitLabel = new Label();
            _unitLabel.name = "aether-chart-unit";
            _unitLabel.pickingMode = PickingMode.Ignore;
            _unitLabel.style.display = DisplayStyle.None;
            Add(_unitLabel);

            _legendRow = new VisualElement();
            _legendRow.name = "aether-chart-legend";
            _legendRow.style.flexDirection = FlexDirection.Row;
            _legendRow.style.flexWrap = Wrap.Wrap;
            _legendRow.style.alignItems = Align.Center;
            _legendRow.style.marginTop = 8;
            _legendRow.style.marginBottom = 4;
            Add(_legendRow);

            _plotHost = new VisualElement();
            _plotHost.name = "aether-chart-plot-host";
            _plotHost.style.position = Position.Relative;
            _plotHost.style.flexDirection = FlexDirection.Column;
            _plotHost.style.alignItems = Align.Stretch;
            Add(_plotHost);

            _axisColumn = new VisualElement();
            _axisColumn.name = "aether-chart-axis";
            _axisColumn.pickingMode = PickingMode.Ignore;
            _axisColumn.style.position = Position.Absolute;
            _axisColumn.style.left = 0;
            _axisColumn.style.top = 4;
            _axisColumn.style.bottom = 28;
            _axisColumn.style.width = PlotLeftInset - 8;
            _axisColumn.style.justifyContent = Justify.SpaceBetween;
            _axisColumn.style.alignItems = Align.FlexEnd;
            _plotHost.Add(_axisColumn);

            _axisMaxLabel = new Label();
            _axisMaxLabel.name = "aether-chart-axis-max";
            _axisMaxLabel.pickingMode = PickingMode.Ignore;
            _axisColumn.Add(_axisMaxLabel);

            _axisMidLabel = new Label();
            _axisMidLabel.name = "aether-chart-axis-mid";
            _axisMidLabel.pickingMode = PickingMode.Ignore;
            _axisColumn.Add(_axisMidLabel);

            _axisMinLabel = new Label();
            _axisMinLabel.name = "aether-chart-axis-min";
            _axisMinLabel.pickingMode = PickingMode.Ignore;
            _axisColumn.Add(_axisMinLabel);

            _plot = new VisualElement();
            _plot.name = "aether-chart-plot";
            _plot.style.marginLeft = PlotLeftInset;
            _plot.style.height = MinPlotHeight;
            _plot.style.minHeight = MinPlotHeight;
            _plot.style.flexShrink = 0f;
            _plot.style.overflow = Overflow.Hidden;
            _plot.generateVisualContent += OnGeneratePlotContent;
            _plotHost.Add(_plot);

            _emptyLabel = new Label(EmptyText);
            _emptyLabel.name = "aether-chart-empty";
            _emptyLabel.pickingMode = PickingMode.Ignore;
            _emptyLabel.style.display = DisplayStyle.None;
            _emptyLabel.style.marginLeft = PlotLeftInset;
            _emptyLabel.style.marginTop = -(MinPlotHeight * 0.5f);
            _emptyLabel.style.minHeight = MinPlotHeight * 0.5f;
            _emptyLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            _plotHost.Add(_emptyLabel);

            _timeAxisRow = new VisualElement();
            _timeAxisRow.name = "aether-chart-time-axis";
            _timeAxisRow.style.flexDirection = FlexDirection.Row;
            _timeAxisRow.style.justifyContent = Justify.SpaceBetween;
            _timeAxisRow.style.marginLeft = PlotLeftInset;
            _timeAxisRow.style.marginTop = 4;
            _plotHost.Add(_timeAxisRow);

            _timeFirstLabel = new Label();
            _timeFirstLabel.name = "aether-chart-time-first";
            _timeFirstLabel.pickingMode = PickingMode.Ignore;
            _timeAxisRow.Add(_timeFirstLabel);

            _timeLastLabel = new Label();
            _timeLastLabel.name = "aether-chart-time-last";
            _timeLastLabel.pickingMode = PickingMode.Ignore;
            _timeAxisRow.Add(_timeLastLabel);

            _summaryLabel = new Label();
            _summaryLabel.name = "aether-chart-summary";
            _summaryLabel.pickingMode = PickingMode.Ignore;
            _summaryLabel.style.marginTop = 8;
            _summaryLabel.style.whiteSpace = WhiteSpace.Normal;
            Add(_summaryLabel);

            _dataToggleButton = new AetherButton(DefaultDataToggleLabel, AetherButtonVariant.Ghost, Theme);
            _dataToggleButton.name = "aether-chart-data-toggle";
            _dataToggleButton.style.alignSelf = Align.FlexStart;
            _dataToggleButton.style.marginTop = 4;
            _dataToggleButton.Clicked += button =>
            {
                if (enabledSelf)
                {
                    ToggleData();
                }
            };
            Add(_dataToggleButton);

            _dataTable = new VisualElement();
            _dataTable.name = "aether-chart-data-table";
            _dataTable.style.flexDirection = FlexDirection.Column;
            _dataTable.style.alignItems = Align.Stretch;
            _dataTable.style.marginTop = 8;
            _dataTable.style.display = DisplayStyle.None;
            Add(_dataTable);

            _focusRing = CreateFocusRing(AetherFocusPlacement.Inside);
            InstallEvents();
            RefreshStyle();
        }

        public event Action<int, bool> SeriesVisibilityChanged;
        public event Action<bool> DataExpandedChanged;

        public AetherChartType ChartType
        {
            get { return _chartType; }
            set
            {
                if (_chartType == value)
                {
                    return;
                }
                _chartType = value;
                RefreshStyle();
                MarkDirtyRepaint();
            }
        }

        public string Title
        {
            get { return _title; }
            set
            {
                _title = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string Unit
        {
            get { return _unit; }
            set
            {
                _unit = value ?? string.Empty;
                RefreshStyle();
            }
        }

        public string DataToggleLabel
        {
            get { return _dataToggleLabel; }
            set
            {
                _dataToggleLabel = string.IsNullOrEmpty(value) ? DefaultDataToggleLabel : value;
                RefreshStyle();
            }
        }

        public string DataCollapseLabel
        {
            get { return _dataCollapseLabel; }
            set
            {
                _dataCollapseLabel = string.IsNullOrEmpty(value) ? DefaultDataCollapseLabel : value;
                RefreshStyle();
            }
        }

        public bool DataToggleVisible
        {
            get { return _dataToggleVisible; }
            set
            {
                _dataToggleVisible = value;
                RefreshStyle();
            }
        }

        public bool IsDataExpanded
        {
            get { return _dataExpanded; }
        }

        public double DataToggleProgress
        {
            get { return _dataToggleProgress; }
        }

        public float RefreshProgress
        {
            get { return _refreshProgress; }
        }

        public float SeriesOpacity
        {
            get { return RefreshMinOpacity + (1f - RefreshMinOpacity) * Mathf.Clamp01(_refreshProgress); }
        }

        public bool IsAnimating
        {
            get { return _refreshAnimation != null; }
        }

        public int LabelCount
        {
            get { return _labels.Count; }
        }

        public int SeriesCount
        {
            get { return _series.Count; }
        }

        public int SelectedIndex
        {
            get { return _selectedIndex; }
        }

        public int EffectiveSelectedIndex
        {
            get
            {
                if (_labels.Count == 0)
                {
                    return -1;
                }
                if (_selectedIndex < 0 || _selectedIndex >= _labels.Count)
                {
                    return _labels.Count - 1;
                }
                return _selectedIndex;
            }
        }

        public int VisibleSeriesCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _series.Count; i++)
                {
                    if (!IsSeriesHidden(i))
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public bool ShowGrid
        {
            get { return _chartType != AetherChartType.Sparkline; }
        }

        public bool ShowAxes
        {
            get { return _chartType != AetherChartType.Sparkline; }
        }

        public bool HasData
        {
            get
            {
                double min;
                double max;
                return TryComputeRange(out min, out max);
            }
        }

        public int EffectiveRadiusPx
        {
            get { return AppliedRadiusPx; }
        }

        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }

        public Color ContentBackgroundColor { get; private set; }
        public Color TitleColor { get; private set; }
        public Color MutedColor { get; private set; }
        public Color GridColor { get; private set; }
        public Color FocusAccent { get; private set; }
        public int EffectiveTransitionMs
        {
            get { return SlowDurationMs; }
        }

        public Label TitleLabel
        {
            get { return _titleLabel; }
        }

        public Label UnitLabel
        {
            get { return _unitLabel; }
        }

        public VisualElement LegendElement
        {
            get { return _legendRow; }
        }

        public VisualElement PlotHostElement
        {
            get { return _plotHost; }
        }

        public VisualElement PlotElement
        {
            get { return _plot; }
        }

        public VisualElement AxisElement
        {
            get { return _axisColumn; }
        }

        public Label AxisMaxLabel
        {
            get { return _axisMaxLabel; }
        }

        public Label AxisMidLabel
        {
            get { return _axisMidLabel; }
        }

        public Label AxisMinLabel
        {
            get { return _axisMinLabel; }
        }

        public VisualElement TimeAxisElement
        {
            get { return _timeAxisRow; }
        }

        public Label TimeFirstLabel
        {
            get { return _timeFirstLabel; }
        }

        public Label TimeLastLabel
        {
            get { return _timeLastLabel; }
        }

        public Label EmptyLabel
        {
            get { return _emptyLabel; }
        }

        public Label SummaryLabel
        {
            get { return _summaryLabel; }
        }

        public AetherButton DataToggleButton
        {
            get { return _dataToggleButton; }
        }

        public VisualElement DataTableElement
        {
            get { return _dataTable; }
        }

        public AetherFocusRingElement FocusRing
        {
            get { return _focusRing; }
        }

        public bool IsFocusRingVisible
        {
            get { return _showFocusRing || _keyboardFocus; }
        }

        public IReadOnlyList<string> Labels
        {
            get { return _labels; }
        }

        public IReadOnlyList<AetherChartSeries> Series
        {
            get { return _series; }
        }

        public static bool IsMissing(double value)
        {
            return double.IsNaN(value) || double.IsInfinity(value);
        }

        public static AetherColorRole SeriesColorRole(int index)
        {
            int wrapped = ((index % MaxSeries) + MaxSeries) % MaxSeries;
            return SeriesRoles[wrapped];
        }

        public static int[] DashPattern(int seriesIndex)
        {
            if (seriesIndex == 1)
            {
                return (int[])DashLong.Clone();
            }
            if (seriesIndex == 2)
            {
                return (int[])DashDot.Clone();
            }
            if (seriesIndex == 3)
            {
                return (int[])DashDashDot.Clone();
            }
            return null;
        }

        public Color SeriesColor(int index)
        {
            return ResolveColor(SeriesColorRole(index));
        }

        public void SetLabels(params string[] labels)
        {
            _labels.Clear();
            if (labels != null)
            {
                for (int i = 0; i < labels.Length; i++)
                {
                    _labels.Add(labels[i] ?? string.Empty);
                }
            }
            if (_labels.Count == 0)
            {
                _selectedIndex = -1;
            }
            else if (_selectedIndex >= _labels.Count)
            {
                _selectedIndex = -1;
            }
            RefreshStyle();
            MarkDirtyRepaint();
        }

        public void SetLabels(IEnumerable<string> labels)
        {
            if (labels == null)
            {
                SetLabels(new string[0]);
                return;
            }
            _labels.Clear();
            foreach (string label in labels)
            {
                _labels.Add(label ?? string.Empty);
            }
            if (_labels.Count == 0 || _selectedIndex >= _labels.Count)
            {
                _selectedIndex = -1;
            }
            RefreshStyle();
            MarkDirtyRepaint();
        }

        public string LabelAt(int index)
        {
            return index >= 0 && index < _labels.Count ? _labels[index] : string.Empty;
        }

        public int AddSeries(string name, params double[] values)
        {
            return AddSeries(new AetherChartSeries(name, values));
        }

        public int AddSeries(AetherChartSeries series)
        {
            if (series == null || string.IsNullOrEmpty(series.Name))
            {
                return -1;
            }
            if (_series.Count >= MaxSeries)
            {
                return -1;
            }
            for (int i = 0; i < _series.Count; i++)
            {
                if (string.Equals(_series[i].Name, series.Name, StringComparison.Ordinal))
                {
                    return -1;
                }
            }
            _series.Add(new AetherChartSeries(series.Name, series.Values));
            RebuildLegend();
            RefreshStyle();
            MarkDirtyRepaint();
            return _series.Count - 1;
        }

        public bool SetSeriesValues(int index, params double[] values)
        {
            if (index < 0 || index >= _series.Count)
            {
                return false;
            }
            _series[index] = new AetherChartSeries(_series[index].Name, values);
            RefreshStyle();
            MarkDirtyRepaint();
            return true;
        }

        public string SeriesName(int index)
        {
            return index >= 0 && index < _series.Count ? _series[index].Name : string.Empty;
        }

        public IReadOnlyList<double> SeriesValues(int index)
        {
            return index >= 0 && index < _series.Count ? _series[index].Values : new List<double>();
        }

        public double ValueAt(int seriesIndex, int labelIndex)
        {
            if (seriesIndex < 0 || seriesIndex >= _series.Count)
            {
                return double.NaN;
            }
            return _series[seriesIndex].ValueAt(labelIndex);
        }

        public bool IsSeriesHidden(int index)
        {
            return index >= 0 && index < _series.Count && _hiddenSeriesNames.Contains(_series[index].Name);
        }

        public bool SetSeriesHidden(int index, bool hidden)
        {
            if (index < 0 || index >= _series.Count)
            {
                return false;
            }
            bool currentlyHidden = IsSeriesHidden(index);
            if (currentlyHidden == hidden)
            {
                return true;
            }
            if (hidden && VisibleSeriesCount <= 1)
            {
                return false;
            }
            if (hidden)
            {
                _hiddenSeriesNames.Add(_series[index].Name);
            }
            else
            {
                _hiddenSeriesNames.Remove(_series[index].Name);
            }
            RefreshStyle();
            MarkDirtyRepaint();
            if (SeriesVisibilityChanged != null)
            {
                SeriesVisibilityChanged(index, hidden);
            }
            return true;
        }

        public bool ToggleSeries(int index)
        {
            if (index < 0 || index >= _series.Count)
            {
                return false;
            }
            return SetSeriesHidden(index, !IsSeriesHidden(index));
        }

        public AetherChartLegendItem LegendItemAt(int index)
        {
            return index >= 0 && index < _legendItems.Count ? _legendItems[index] : null;
        }

        public void SetSelectedIndex(int index)
        {
            if (_labels.Count == 0)
            {
                _selectedIndex = -1;
                UpdateSelectionVisuals();
                return;
            }
            int clamped = Mathf.Clamp(index, 0, _labels.Count - 1);
            if (clamped == _selectedIndex)
            {
                return;
            }
            _selectedIndex = clamped;
            UpdateSelectionVisuals();
        }

        public bool MoveSelection(int delta)
        {
            if (_labels.Count == 0 || delta == 0)
            {
                return false;
            }
            int baseIndex = _selectedIndex < 0 ? 0 : _selectedIndex;
            SetSelectedIndex(baseIndex + delta);
            return true;
        }

        public void SetDataExpanded(bool expanded, bool notify = true)
        {
            if (_dataExpanded == expanded)
            {
                _dataToggleProgress = expanded ? 1.0 : 0.0;
                ApplyDataTableVisibility();
                return;
            }
            _dataExpanded = expanded;
            _dataToggleProgress = expanded ? 1.0 : 0.0;
            ApplyDataTableVisibility();
            RefreshStyle();
            if (notify && DataExpandedChanged != null)
            {
                DataExpandedChanged(_dataExpanded);
            }
        }

        public void ToggleData()
        {
            if (!enabledSelf)
            {
                return;
            }
            SetDataExpanded(!_dataExpanded, true);
        }

        public void SetDataToggleProgress(double progress)
        {
            _dataToggleProgress = Math.Max(0.0, Math.Min(1.0, double.IsNaN(progress) ? 0.0 : progress));
            ApplyDataTableVisibility();
        }

        public List<string> DataTableHeader()
        {
            List<string> header = new List<string>();
            header.Add("标签");
            for (int i = 0; i < _series.Count; i++)
            {
                header.Add(_series[i].Name);
            }
            return header;
        }

        public List<string[]> DataTableRows()
        {
            List<string[]> rows = new List<string[]>();
            for (int i = 0; i < _labels.Count; i++)
            {
                string[] row = new string[_series.Count + 1];
                row[0] = _labels[i];
                for (int s = 0; s < _series.Count; s++)
                {
                    row[s + 1] = FormatCell(ValueAt(s, i));
                }
                rows.Add(row);
            }
            return rows;
        }

        public List<string> ReadoutValues()
        {
            List<string> values = new List<string>();
            int index = EffectiveSelectedIndex;
            if (index < 0 || !HasData)
            {
                values.Add(EmptyText);
                return values;
            }
            values.Add(_labels[index]);
            for (int s = 0; s < _series.Count; s++)
            {
                if (IsSeriesHidden(s))
                {
                    continue;
                }
                values.Add(_series[s].Name + ": " + FormatCell(ValueAt(s, index)));
            }
            return values;
        }

        public string SummaryText()
        {
            List<string> values = ReadoutValues();
            if (values.Count == 0 || (values.Count == 1 && values[0] == EmptyText))
            {
                return EmptyText;
            }
            return string.Join(" · ", values.ToArray());
        }

        public string DataSummary
        {
            get { return SummaryText(); }
        }

        public string AccessibleValueText
        {
            get { return SummaryText(); }
        }

        public Label DataTableHeaderLabel(int column)
        {
            return column >= 0 && column < _dataTableHeaderLabels.Count ? _dataTableHeaderLabels[column] : null;
        }

        public Label DataTableCellElement(int row, int column)
        {
            if (row < 0 || row >= _dataTableRowLabels.Count)
            {
                return null;
            }
            List<Label> labels = _dataTableRowLabels[row];
            return column >= 0 && column < labels.Count ? labels[column] : null;
        }

        public bool TryComputeRange(out double min, out double max)
        {
            min = double.MaxValue;
            max = double.MinValue;
            bool any = false;
            int sampleCount = SampleCount();
            for (int s = 0; s < _series.Count; s++)
            {
                if (IsSeriesHidden(s))
                {
                    continue;
                }
                AetherChartSeries series = _series[s];
                int limit = sampleCount > 0 ? sampleCount : series.ValueCount;
                for (int i = 0; i < limit && i < series.ValueCount; i++)
                {
                    double value = series.ValueAt(i);
                    if (IsMissing(value))
                    {
                        continue;
                    }
                    if (!any)
                    {
                        min = value;
                        max = value;
                        any = true;
                    }
                    else
                    {
                        if (value < min) min = value;
                        if (value > max) max = value;
                    }
                }
            }
            if (!any)
            {
                min = 0.0;
                max = 1.0;
                return false;
            }
            if (_chartType == AetherChartType.Bar)
            {
                if (min > 0.0) min = 0.0;
                if (max < 0.0) max = 0.0;
            }
            if (max - min <= 1e-9)
            {
                double pad = Math.Max(Math.Abs(max) * 0.1, 1.0);
                if (_chartType == AetherChartType.Bar && min >= 0.0)
                {
                    min = 0.0;
                    max = max <= 0.0 ? 1.0 : max + pad;
                }
                else
                {
                    min -= pad;
                    max += pad;
                }
            }
            return true;
        }

        public List<List<Vector2>> BuildSeriesSegments(int seriesIndex, Rect rect)
        {
            List<List<Vector2>> segments = new List<List<Vector2>>();
            if (seriesIndex < 0 || seriesIndex >= _series.Count)
            {
                return segments;
            }
            double min;
            double max;
            if (!TryComputeRange(out min, out max))
            {
                return segments;
            }
            int count = SampleCount();
            if (count <= 0)
            {
                return segments;
            }
            AetherChartSeries series = _series[seriesIndex];
            List<Vector2> current = null;
            for (int i = 0; i < count; i++)
            {
                double value = series.ValueAt(i);
                if (IsMissing(value))
                {
                    if (current != null && current.Count > 0)
                    {
                        segments.Add(current);
                    }
                    current = null;
                    continue;
                }
                if (current == null)
                {
                    current = new List<Vector2>();
                }
                current.Add(PointFor(i, count, value, rect, min, max));
            }
            if (current != null && current.Count > 0)
            {
                segments.Add(current);
            }
            return segments;
        }

        public List<AetherChartBarSlot> BuildBarSlots(Rect rect)
        {
            List<AetherChartBarSlot> slots = new List<AetherChartBarSlot>();
            double min;
            double max;
            if (!TryComputeRange(out min, out max))
            {
                return slots;
            }
            int count = SampleCount();
            if (count <= 0)
            {
                return slots;
            }
            List<int> visible = VisibleSeriesIndexes();
            if (visible.Count == 0)
            {
                return slots;
            }
            float slotWidth = rect.width / count;
            float groupInset = slotWidth * 0.15f;
            float groupWidth = Math.Max(1f, slotWidth - groupInset * 2f);
            float gap = Math.Min(4f, groupWidth * 0.08f);
            float barWidth = Math.Max(1f, (groupWidth - gap * (visible.Count - 1)) / visible.Count);
            double zero = 0.0;
            if (zero < min) zero = min;
            if (zero > max) zero = max;
            float zeroY = MapValue(zero, rect, min, max);
            for (int i = 0; i < count; i++)
            {
                for (int vi = 0; vi < visible.Count; vi++)
                {
                    int s = visible[vi];
                    double value = _series[s].ValueAt(i);
                    if (IsMissing(value))
                    {
                        continue;
                    }
                    float y = MapValue(value, rect, min, max);
                    float top = Math.Min(y, zeroY);
                    float bottom = Math.Max(y, zeroY);
                    float height = Math.Max(1f, bottom - top);
                    float x = rect.x + i * slotWidth + groupInset + vi * (barWidth + gap);
                    slots.Add(new AetherChartBarSlot(s, i, new Rect(x, top, barWidth, height)));
                }
            }
            return slots;
        }

        public AetherMeshData BuildGridMesh(Rect rect)
        {
            AetherMeshAccumulator accumulator = new AetherMeshAccumulator();
            AppendGrid(accumulator, rect);
            return accumulator.IsEmpty ? AetherMeshData.Empty() : accumulator.ToMesh();
        }

        public AetherMeshData BuildSeriesMesh(Rect rect)
        {
            AetherMeshAccumulator accumulator = new AetherMeshAccumulator();
            AppendSeries(accumulator, rect);
            return accumulator.IsEmpty ? AetherMeshData.Empty() : accumulator.ToMesh();
        }

        public AetherMeshData BuildPlotMesh(Rect rect)
        {
            AetherMeshAccumulator accumulator = new AetherMeshAccumulator();
            AppendGrid(accumulator, rect);
            AppendSeries(accumulator, rect);
            return accumulator.IsEmpty ? AetherMeshData.Empty() : accumulator.ToMesh();
        }

        public void SetShowFocusRing(bool show)
        {
            _showFocusRing = show;
            RefreshStyle();
        }

        public void AnimateRefresh()
        {
            CancelRefreshAnimation();
            if (ReducedMotion)
            {
                _refreshProgress = 1f;
                MarkDirtyRepaint();
                return;
            }
            _refreshProgress = 0f;
            _refreshAnimation = AetherAnimation.Animate(
                this,
                0f,
                1f,
                SlowDurationMs,
                AetherEasing.Ease,
                value =>
                {
                    _refreshProgress = Mathf.Clamp01(value);
                    MarkDirtyRepaint();
                });
            if (_refreshAnimation == null)
            {
                _refreshProgress = 1f;
                MarkDirtyRepaint();
            }
        }

        public void SetRefreshProgress(double progress)
        {
            CancelRefreshAnimation();
            _refreshProgress = Mathf.Clamp01(float.IsNaN((float)progress) ? 1f : (float)progress);
            MarkDirtyRepaint();
        }

        public bool HandleKey(KeyCode keyCode)
        {
            if (!enabledSelf)
            {
                return false;
            }
            switch (keyCode)
            {
                case KeyCode.LeftArrow:
                    return MoveSelection(-1);
                case KeyCode.RightArrow:
                    return MoveSelection(1);
                case KeyCode.Home:
                    if (_labels.Count > 0)
                    {
                        SetSelectedIndex(0);
                        return true;
                    }
                    return false;
                case KeyCode.End:
                    if (_labels.Count > 0)
                    {
                        SetSelectedIndex(_labels.Count - 1);
                        return true;
                    }
                    return false;
                case KeyCode.Return:
                case KeyCode.KeypadEnter:
                case KeyCode.Space:
                    if (DataToggleVisible)
                    {
                        ToggleData();
                        return true;
                    }
                    return false;
                default:
                    return false;
            }
        }

        public override void SetTheme(AetherTheme theme)
        {
            base.SetTheme(theme);
            if (_dataToggleButton != null)
            {
                _dataToggleButton.SetTheme(Theme);
            }
            RefreshStyle();
            MarkDirtyRepaint();
        }

        protected override void ClearInteractionState()
        {
            CancelRefreshAnimation();
            _refreshProgress = 1f;
            _pointerDown = false;
            _keyboardFocus = false;
            _showFocusRing = false;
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

        private void CancelRefreshAnimation()
        {
            AetherAnimation.Cancel(_refreshAnimation);
            _refreshAnimation = null;
        }

        private int SampleCount()
        {
            if (_labels.Count > 0)
            {
                return _labels.Count;
            }
            int max = 0;
            for (int i = 0; i < _series.Count; i++)
            {
                if (_series[i].ValueCount > max)
                {
                    max = _series[i].ValueCount;
                }
            }
            return max;
        }

        private List<int> VisibleSeriesIndexes()
        {
            List<int> visible = new List<int>();
            for (int i = 0; i < _series.Count; i++)
            {
                if (!IsSeriesHidden(i))
                {
                    visible.Add(i);
                }
            }
            return visible;
        }

        private static float MapValue(double value, Rect rect, double min, double max)
        {
            double span = max - min;
            if (span <= 1e-12)
            {
                return rect.y + rect.height * 0.5f;
            }
            float t = (float)((value - min) / span);
            return rect.y + rect.height * (1f - Mathf.Clamp01(t));
        }

        private static Vector2 PointFor(int index, int count, double value, Rect rect, double min, double max)
        {
            float x = count <= 1
                ? rect.x + rect.width * 0.5f
                : rect.x + rect.width * index / (count - 1);
            float y = MapValue(value, rect, min, max);
            return new Vector2(x, y);
        }

        private string FormatValue(double value)
        {
            if (IsMissing(value))
            {
                return MissingText;
            }
            if (Math.Abs(value - Math.Round(value)) < 1e-9 && Math.Abs(value) < 1e15)
            {
                return ((long)Math.Round(value)).ToString(CultureInfo.InvariantCulture);
            }
            return value.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private string FormatCell(double value)
        {
            return IsMissing(value) ? MissingText : FormatValue(value) + _unit;
        }

        private void AppendGrid(AetherMeshAccumulator accumulator, Rect rect)
        {
            if (!ShowGrid || !TryComputeRange(out double min, out double max))
            {
                return;
            }
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return;
            }
            Color gridColor = AetherColor.WithAlpha(ResolveColor(AetherColorRole.Muted), GridLineAlpha);
            float[] fractions = { 0.2f, 0.5f, 0.8f };
            for (int i = 0; i < fractions.Length; i++)
            {
                float y = rect.y + rect.height * fractions[i];
                accumulator.AddLine(new Vector2(rect.x, y), new Vector2(rect.x + rect.width, y), 1f, gridColor);
            }
            if (min < 0.0 && max > 0.0)
            {
                float zeroY = MapValue(0.0, rect, min, max);
                Color baseline = AetherColor.WithAlpha(ResolveColor(AetherColorRole.Muted), BaselineAlpha);
                accumulator.AddLine(new Vector2(rect.x, zeroY), new Vector2(rect.x + rect.width, zeroY), 1.5f, baseline);
            }
            accumulator.AddLine(
                new Vector2(rect.x, rect.y + rect.height),
                new Vector2(rect.x + rect.width, rect.y + rect.height),
                1f,
                AetherColor.WithAlpha(ResolveColor(AetherColorRole.Muted), GridLineAlpha));
        }

        private void AppendSeries(AetherMeshAccumulator accumulator, Rect rect)
        {
            double min;
            double max;
            if (!TryComputeRange(out min, out max))
            {
                return;
            }
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return;
            }
            List<int> visible = VisibleSeriesIndexes();
            if (visible.Count == 0)
            {
                return;
            }
            float opacity = SeriesOpacity;
            if (_chartType == AetherChartType.Bar)
            {
                List<AetherChartBarSlot> slots = BuildBarSlots(rect);
                for (int i = 0; i < slots.Count; i++)
                {
                    AetherChartBarSlot slot = slots[i];
                    Color color = AetherColor.WithAlpha(SeriesColor(slot.SeriesIndex), opacity);
                    accumulator.AddRect(slot.Rect, color);
                }
                return;
            }
            for (int vi = 0; vi < visible.Count; vi++)
            {
                int s = visible[vi];
                Color color = AetherColor.WithAlpha(SeriesColor(s), opacity);
                List<List<Vector2>> segments = BuildSeriesSegments(s, rect);
                if (_chartType == AetherChartType.Area)
                {
                    float baseY = rect.y + rect.height;
                    Color fill = AetherColor.WithAlpha(SeriesColor(s), AreaFillAlpha * opacity);
                    for (int seg = 0; seg < segments.Count; seg++)
                    {
                        List<Vector2> points = segments[seg];
                        for (int i = 0; i < points.Count - 1; i++)
                        {
                            Vector2 p0 = points[i];
                            Vector2 p1 = points[i + 1];
                            accumulator.AddQuad(
                                new Vector2(p0.x, baseY), fill,
                                new Vector2(p1.x, baseY), fill,
                                new Vector2(p1.x, p1.y), fill,
                                new Vector2(p0.x, p0.y), fill);
                        }
                    }
                }
                int[] pattern = _chartType == AetherChartType.Area ? null : DashPattern(s);
                for (int seg = 0; seg < segments.Count; seg++)
                {
                    List<Vector2> points = segments[seg];
                    if (points.Count < 2)
                    {
                        continue;
                    }
                    if (pattern == null || pattern.Length == 0)
                    {
                        accumulator.AddPolyline(points, PlotLineWidth, color);
                    }
                    else
                    {
                        AppendDashedPolyline(accumulator, points, PlotLineWidth, color, pattern);
                    }
                }
            }
        }

        private static void AppendDashedPolyline(
            AetherMeshAccumulator accumulator,
            IList<Vector2> points,
            float width,
            Color color,
            int[] pattern)
        {
            if (points == null || points.Count < 2 || pattern == null || pattern.Length == 0)
            {
                return;
            }
            int patternIndex = 0;
            float remaining = Math.Max(0.01f, pattern[0]);
            bool drawing = true;
            for (int i = 0; i < points.Count - 1; i++)
            {
                Vector2 a = points[i];
                Vector2 b = points[i + 1];
                Vector2 delta = b - a;
                float distance = delta.magnitude;
                if (distance <= 1e-5f)
                {
                    continue;
                }
                Vector2 direction = delta / distance;
                Vector2 cursor = a;
                float left = distance;
                while (left > 1e-5f)
                {
                    float step = Math.Min(remaining, left);
                    Vector2 next = cursor + direction * step;
                    if (drawing)
                    {
                        accumulator.AddLine(cursor, next, width, color);
                    }
                    cursor = next;
                    left -= step;
                    remaining -= step;
                    if (remaining <= 1e-5f)
                    {
                        patternIndex = (patternIndex + 1) % pattern.Length;
                        remaining = Math.Max(0.01f, pattern[patternIndex]);
                        drawing = !drawing;
                    }
                }
            }
        }

        private void OnGeneratePlotContent(MeshGenerationContext context)
        {
            Rect rect = _plot.contentRect;
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return;
            }
            AetherMeshData mesh = BuildPlotMesh(new Rect(0f, 0f, rect.width, rect.height));
            if (!mesh.IsEmpty)
            {
                AetherMeshBuilder.Apply(context, mesh);
            }
        }

        private void RebuildLegend()
        {
            _legendRow.Clear();
            _legendItems.Clear();
            for (int i = 0; i < _series.Count; i++)
            {
                int seriesIndex = i;
                AetherChartLegendItem item = new AetherChartLegendItem(seriesIndex, _series[i].Name);
                item.Activated += clicked =>
                {
                    if (enabledSelf)
                    {
                        ToggleSeries(seriesIndex);
                    }
                };
                _legendItems.Add(item);
                _legendRow.Add(item);
            }
        }

        private void UpdateSelectionVisuals()
        {
            UpdateAccessible();
            if (_summaryLabel != null)
            {
                _summaryLabel.text = SummaryText();
            }
            MarkDirtyRepaint();
        }

        private void ApplyDataTableVisibility()
        {
            if (_dataTable == null)
            {
                return;
            }
            _dataTable.style.display = _dataExpanded ? DisplayStyle.Flex : DisplayStyle.None;
            _dataTable.style.opacity = Mathf.Clamp01((float)_dataToggleProgress);
        }

        private void RebuildDataTable()
        {
            _dataTable.Clear();
            _dataTableHeaderLabels.Clear();
            _dataTableRowLabels.Clear();
            Color text = ResolveColor(AetherColorRole.Text);
            Color muted = ResolveColor(AetherColorRole.Muted);
            Color primary = ResolveColor(AetherColorRole.Primary);

            List<string> header = DataTableHeader();
            VisualElement headerRow = new VisualElement();
            headerRow.name = "aether-chart-data-header";
            headerRow.style.flexDirection = FlexDirection.Row;
            headerRow.style.alignItems = Align.Center;
            headerRow.style.marginBottom = 4;
            _dataTable.Add(headerRow);
            for (int c = 0; c < header.Count; c++)
            {
                Label label = new Label(header[c]);
                label.name = "aether-chart-data-header-" + c;
                label.pickingMode = PickingMode.Ignore;
                label.style.flexGrow = 1f;
                label.style.flexBasis = 0f;
                AetherStyle.ApplyText(label, ResolveTypography(AetherTypographyRole.Caption), muted);
                label.style.unityFontStyleAndWeight = FontStyle.Bold;
                headerRow.Add(label);
                _dataTableHeaderLabels.Add(label);
            }

            List<string[]> rows = DataTableRows();
            for (int r = 0; r < rows.Count; r++)
            {
                string[] rowData = rows[r];
                VisualElement row = new VisualElement();
                row.name = "aether-chart-data-row-" + r;
                row.style.flexDirection = FlexDirection.Row;
                row.style.alignItems = Align.Center;
                row.style.minHeight = 24;
                _dataTable.Add(row);
                List<Label> labels = new List<Label>();
                for (int c = 0; c < rowData.Length; c++)
                {
                    Label label = new Label(rowData[c]);
                    label.name = "aether-chart-data-cell-" + r + "-" + c;
                    label.pickingMode = PickingMode.Ignore;
                    label.style.flexGrow = 1f;
                    label.style.flexBasis = 0f;
                    Color color = c == 0 ? muted : (rowData[c] == MissingText ? muted : text);
                    if (c > 0 && c - 1 < _series.Count)
                    {
                        Color seriesColor = SeriesColor(c - 1);
                        color = rowData[c] == MissingText ? muted : seriesColor;
                    }
                    AetherStyle.ApplyText(label, ResolveTypography(AetherTypographyRole.Control), color);
                    row.Add(label);
                    labels.Add(label);
                }
                _dataTableRowLabels.Add(labels);
            }
            ApplyDataTableVisibility();
        }

        private void UpdateAccessible()
        {
            if (string.IsNullOrEmpty(AccessibleName))
            {
                AccessibleName = string.IsNullOrEmpty(_title) ? "Chart" : _title;
            }
            AccessibleDescription = "Aether chart · " + SummaryText();
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            AetherSurfaceResolution resolution = ResolvedSurface;
            AetherSurfaceApplication application = SurfaceApplication;
            bool containerVisible = ContainerShellEnabled;
            ApplyBaseSurface(true);
            ContentBackgroundColor = containerVisible ? application.FillColor : Color.clear;

            Color text = ResolveColor(AetherColorRole.Text);
            Color muted = ResolveColor(AetherColorRole.Muted);
            Color primary = ResolveColor(AetherColorRole.Primary);
            TitleColor = text;
            MutedColor = muted;
            GridColor = AetherColor.WithAlpha(muted, GridLineAlpha);
            FocusAccent = primary;

            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.paddingTop = ContentPadding;
            style.paddingBottom = ContentPadding;
            style.paddingLeft = ContentPadding;
            style.paddingRight = ContentPadding;

            _titleLabel.text = _title;
            AetherStyle.ApplyText(_titleLabel, ResolveTypography(AetherTypographyRole.Body), text);
            _titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _titleLabel.style.flexGrow = 1f;

            bool hasUnit = !string.IsNullOrEmpty(_unit);
            _unitLabel.text = _unit;
            _unitLabel.style.display = hasUnit ? DisplayStyle.Flex : DisplayStyle.None;
            AetherStyle.ApplyText(_unitLabel, ResolveTypography(AetherTypographyRole.Caption), muted);

            bool legendVisible = _series.Count >= 2;
            _legendRow.style.display = legendVisible ? DisplayStyle.Flex : DisplayStyle.None;
            for (int i = 0; i < _legendItems.Count; i++)
            {
                AetherChartLegendItem item = _legendItems[i];
                Color swatch = i < _series.Count ? SeriesColor(i) : muted;
                item.ApplyStyle(
                    swatch,
                    text,
                    i < _series.Count && IsSeriesHidden(i),
                    ResolveTypography(AetherTypographyRole.Caption));
            }

            int plotHeight = _chartType == AetherChartType.Sparkline ? SparklinePlotHeight : MinPlotHeight;
            _plot.style.height = plotHeight;
            _plot.style.minHeight = plotHeight;
            _plot.style.marginLeft = ShowAxes ? PlotLeftInset : 0;
            _plot.style.display = HasData ? DisplayStyle.Flex : DisplayStyle.None;
            MarkDirtyRepaint();

            _axisColumn.style.display = ShowAxes ? DisplayStyle.Flex : DisplayStyle.None;
            _timeAxisRow.style.display = ShowAxes ? DisplayStyle.Flex : DisplayStyle.None;
            _timeAxisRow.style.marginLeft = ShowAxes ? PlotLeftInset : 0;

            bool hasData = HasData;
            _emptyLabel.text = EmptyText;
            _emptyLabel.style.display = hasData ? DisplayStyle.None : DisplayStyle.Flex;
            _emptyLabel.style.marginLeft = ShowAxes ? PlotLeftInset : 0;
            _emptyLabel.style.marginTop = -(plotHeight * 0.5f);
            _emptyLabel.style.minHeight = plotHeight * 0.5f;
            _emptyLabel.style.paddingTop = plotHeight * 0.5f - 12f;
            AetherStyle.ApplyText(_emptyLabel, ResolveTypography(AetherTypographyRole.Control), muted);
            _emptyLabel.style.unityTextAlign = TextAnchor.MiddleCenter;

            double rangeMin;
            double rangeMax;
            TryComputeRange(out rangeMin, out rangeMax);
            _axisMaxLabel.text = hasData ? FormatValue(rangeMax) : string.Empty;
            _axisMidLabel.text = hasData ? FormatValue((rangeMin + rangeMax) * 0.5) : string.Empty;
            _axisMinLabel.text = hasData ? FormatValue(rangeMin) : string.Empty;
            AetherTypographySpec caption = ResolveTypography(AetherTypographyRole.Caption);
            AetherStyle.ApplyText(_axisMaxLabel, caption, muted);
            AetherStyle.ApplyText(_axisMidLabel, caption, muted);
            AetherStyle.ApplyText(_axisMinLabel, caption, muted);
            _axisMaxLabel.style.unityTextAlign = TextAnchor.MiddleRight;
            _axisMidLabel.style.unityTextAlign = TextAnchor.MiddleRight;
            _axisMinLabel.style.unityTextAlign = TextAnchor.MiddleRight;
            _timeFirstLabel.text = _labels.Count > 0 ? _labels[0] : string.Empty;
            _timeLastLabel.text = _labels.Count > 0 ? _labels[_labels.Count - 1] : string.Empty;
            AetherStyle.ApplyText(_timeFirstLabel, caption, muted);
            AetherStyle.ApplyText(_timeLastLabel, caption, muted);

            _summaryLabel.text = SummaryText();
            AetherStyle.ApplyText(_summaryLabel, ResolveTypography(AetherTypographyRole.Control), text);
            _summaryLabel.style.whiteSpace = WhiteSpace.Normal;

            _dataToggleButton.SetEnabled(enabledSelf);
            _dataToggleButton.style.display = DataToggleVisible ? DisplayStyle.Flex : DisplayStyle.None;
            string toggleText = _dataExpanded ? _dataCollapseLabel : _dataToggleLabel;
            if (_dataToggleButton.Text != toggleText)
            {
                _dataToggleButton.Text = toggleText;
            }

            RebuildDataTable();
            ApplyDataTableVisibility();

            UpdateFocusRing(_focusRing, IsFocusRingVisible, primary, ResolveRadius(AetherRadiusShape.Panel));
        }
    }
}
