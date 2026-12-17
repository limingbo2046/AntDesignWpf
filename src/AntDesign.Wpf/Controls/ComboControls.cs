using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>标注点模式：不标 / 标最大值 / 标最小值。</summary>
    public enum ComboMarkPoint { None, Max, Min }

    /// <summary>点击到具体图元（柱子、折线标记、面积顶点）。</summary>
    public sealed class ComboElementClickEventArgs : EventArgs
    {
        /// <summary>获取或设置 Series。<para>English: Gets or sets the Series value.</para></summary>
        public string Series { get; init; } = string.Empty;
        /// <summary>获取或设置 Category。<para>English: Gets or sets the Category value.</para></summary>
        public string Category { get; init; } = string.Empty;
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>
        public double Value { get; init; }
        /// <summary>获取或设置 Kind。<para>English: Gets or sets the Kind value.</para></summary>
        public string Kind { get; init; } = string.Empty;
    }

    /// <summary>点击到空白绘图区，带回类别与左轴数值。</summary>
    public sealed class ComboPlotClickEventArgs : EventArgs
    {
        /// <summary>获取或设置 Category。<para>English: Gets or sets the Category value.</para></summary>
        public string Category { get; init; } = string.Empty;
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>
        public double Value { get; init; }
    }

    /// <summary>
    /// 复合视图：同一张图里叠「面积底 + 柱 + 折线」，柱/面积走左轴、折线走右轴；
    /// 带图例点击筛选、悬停十字线与提示框、`MarkLine` / `MarkArea` / `MarkPoint` 三种标注，
    /// 以及 `ElementClick`（命中柱子或折线点）与 `PlotClick`（命中空白）两个事件。
    /// <para>English: WPF implementation of the antd Combo Chart component.</para></summary>
    public sealed class AntComboChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntComboChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntComboChart)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var c = (AntComboChart)d;
            c._hidden.Clear();
            c.InvalidateVisual();
        }

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty XFieldProperty = Reg("XField", "x", OnData);
        public static readonly DependencyProperty ColumnFieldsProperty = Reg("ColumnFields", string.Empty, OnData);
        public static readonly DependencyProperty LineFieldsProperty = Reg("LineFields", string.Empty, OnData);
        public static readonly DependencyProperty AreaFieldProperty = Reg("AreaField", string.Empty, OnData);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty LeftAxisTitleProperty = RegV("LeftAxisTitle", string.Empty);
        public static readonly DependencyProperty RightAxisTitleProperty = RegV("RightAxisTitle", string.Empty);
        /// <summary>柱与面积是否堆叠（默认并排）。</summary>
        public static readonly DependencyProperty StackColumnsProperty = RegV("StackColumns", false);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", false);
        /// <summary>折线是否平滑（Catmull-Rom 转贝塞尔）。</summary>
        public static readonly DependencyProperty SmoothProperty = RegV("Smooth", true);
        /// <summary>参考线数值，NaN 表示不画。</summary>
        public static readonly DependencyProperty MarkLineValueProperty = RegV("MarkLineValue", double.NaN);
        public static readonly DependencyProperty MarkLineLabelProperty = RegV("MarkLineLabel", string.Empty);
        /// <summary>区间底色起点（左轴数值），NaN 表示不画。</summary>
        public static readonly DependencyProperty MarkAreaFromProperty = RegV("MarkAreaFrom", double.NaN);
        public static readonly DependencyProperty MarkAreaToProperty = RegV("MarkAreaTo", double.NaN);
        public static readonly DependencyProperty MarkAreaLabelProperty = RegV("MarkAreaLabel", string.Empty);
        public static readonly DependencyProperty MarkPointProperty = RegV("MarkPoint", ComboMarkPoint.None);
        /// <summary>参考线 / 区间底色按右轴数值解释（有右轴时才有意义）。</summary>
        public static readonly DependencyProperty MarkOnRightAxisProperty = RegV("MarkOnRightAxis", false);
        /// <summary>图例是否可点（点击切换系列显隐）。</summary>
        public static readonly DependencyProperty LegendToggleProperty = RegV("LegendToggle", true);
        public static readonly DependencyProperty ShowTooltipProperty = RegV("ShowTooltip", true);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty GridBrushProperty = RegV<Brush?>("GridBrush", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 XField。<para>English: Gets or sets the XField value.</para></summary>
        public string XField { get => (string)GetValue(XFieldProperty); set => SetValue(XFieldProperty, value); }
        /// <summary>获取或设置 ColumnFields。<para>English: Gets or sets the ColumnFields value.</para></summary>
        public string ColumnFields { get => (string)GetValue(ColumnFieldsProperty); set => SetValue(ColumnFieldsProperty, value); }
        /// <summary>获取或设置 LineFields。<para>English: Gets or sets the LineFields value.</para></summary>
        public string LineFields { get => (string)GetValue(LineFieldsProperty); set => SetValue(LineFieldsProperty, value); }
        /// <summary>获取或设置 AreaField。<para>English: Gets or sets the AreaField value.</para></summary>
        public string AreaField { get => (string)GetValue(AreaFieldProperty); set => SetValue(AreaFieldProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>获取或设置 LeftAxisTitle。<para>English: Gets or sets the LeftAxisTitle value.</para></summary>
        public string LeftAxisTitle { get => (string)GetValue(LeftAxisTitleProperty); set => SetValue(LeftAxisTitleProperty, value); }
        /// <summary>获取或设置 RightAxisTitle。<para>English: Gets or sets the RightAxisTitle value.</para></summary>
        public string RightAxisTitle { get => (string)GetValue(RightAxisTitleProperty); set => SetValue(RightAxisTitleProperty, value); }
        /// <summary>获取或设置 StackColumns。<para>English: Gets or sets the StackColumns value.</para></summary>
        public bool StackColumns { get => (bool)GetValue(StackColumnsProperty); set => SetValue(StackColumnsProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 Smooth。<para>English: Gets or sets the Smooth value.</para></summary>
        public bool Smooth { get => (bool)GetValue(SmoothProperty); set => SetValue(SmoothProperty, value); }
        /// <summary>获取或设置 MarkLineValue。<para>English: Gets or sets the MarkLineValue value.</para></summary>
        public double MarkLineValue { get => (double)GetValue(MarkLineValueProperty); set => SetValue(MarkLineValueProperty, value); }
        /// <summary>获取或设置 MarkLineLabel。<para>English: Gets or sets the MarkLineLabel value.</para></summary>
        public string MarkLineLabel { get => (string)GetValue(MarkLineLabelProperty); set => SetValue(MarkLineLabelProperty, value); }
        /// <summary>获取或设置 MarkAreaFrom。<para>English: Gets or sets the MarkAreaFrom value.</para></summary>
        public double MarkAreaFrom { get => (double)GetValue(MarkAreaFromProperty); set => SetValue(MarkAreaFromProperty, value); }
        /// <summary>获取或设置 MarkAreaTo。<para>English: Gets or sets the MarkAreaTo value.</para></summary>
        public double MarkAreaTo { get => (double)GetValue(MarkAreaToProperty); set => SetValue(MarkAreaToProperty, value); }
        /// <summary>获取或设置 MarkAreaLabel。<para>English: Gets or sets the MarkAreaLabel value.</para></summary>
        public string MarkAreaLabel { get => (string)GetValue(MarkAreaLabelProperty); set => SetValue(MarkAreaLabelProperty, value); }
        /// <summary>获取或设置 MarkPoint。<para>English: Gets or sets the MarkPoint value.</para></summary>
        public ComboMarkPoint MarkPoint { get => (ComboMarkPoint)GetValue(MarkPointProperty); set => SetValue(MarkPointProperty, value); }
        /// <summary>获取或设置 MarkOnRightAxis。<para>English: Gets or sets the MarkOnRightAxis value.</para></summary>
        public bool MarkOnRightAxis { get => (bool)GetValue(MarkOnRightAxisProperty); set => SetValue(MarkOnRightAxisProperty, value); }
        /// <summary>获取或设置 LegendToggle。<para>English: Gets or sets the LegendToggle value.</para></summary>
        public bool LegendToggle { get => (bool)GetValue(LegendToggleProperty); set => SetValue(LegendToggleProperty, value); }
        /// <summary>获取或设置 ShowTooltip。<para>English: Gets or sets the ShowTooltip value.</para></summary>
        public bool ShowTooltip { get => (bool)GetValue(ShowTooltipProperty); set => SetValue(ShowTooltipProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }
        /// <summary>获取或设置 GridBrush。<para>English: Gets or sets the GridBrush value.</para></summary>
        public Brush? GridBrush { get => (Brush?)GetValue(GridBrushProperty); set => SetValue(GridBrushProperty, value); }

        public event EventHandler<ComboElementClickEventArgs>? ElementClick;
        public event EventHandler<ComboPlotClickEventArgs>? PlotClick;

        // ---- 渲染缓存：命中测试与交互都基于上一次绘制的结果 ----
        private readonly List<string> _cats = new();
        private readonly List<double> _catX = new();
        private readonly List<(Rect R, string Series, string Cat, double Value)> _barHits = new();
        private readonly List<(Point P, string Series, string Cat, double Value)> _markerHits = new();
        private readonly List<(Rect R, string Series, bool IsLine, Brush Brush)> _legend = new();
        private readonly HashSet<string> _hidden = new();
        private Rect _plot;
        private double _leftMax = 1;
        private int _hover = -1;
        private Point _mouse;

        public AntComboChart()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
            Cursor = Cursors.Arrow;
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 720 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 420 : availableSize.Height);

        private sealed class Series
        {
            public string Name = string.Empty;
            public bool IsLine;
            public bool IsArea;
            public double[] Values = Array.Empty<double>();
            public Brush Brush = Brushes.SteelBlue;
        }

        private static string[] Split(string? fields) =>
            string.IsNullOrWhiteSpace(fields)
                ? Array.Empty<string>()
                : fields.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).Where(s => s.Length > 0).ToArray();

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            _barHits.Clear(); _markerHits.Clear(); _legend.Clear(); _cats.Clear(); _catX.Clear();
            if (w <= 2 || h <= 2) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));

            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            var grid = GridBrush ?? Brushes.LightGray;
            var palette = ChartKit.ResolvePalette(Palette);

            // ---- 读数据 ----
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            foreach (var r in rows)
            {
                string c = ChartKit.Label(ChartKit.GetField(r, XField));
                if (!_cats.Contains(c)) _cats.Add(c);
            }
            if (_cats.Count == 0 || rows.Count == 0)
            {
                var ft0 = ChartKit.Text(this, "暂无数据", 13, sub);
                dc.DrawText(ft0, new Point(w / 2 - ft0.Width / 2, h / 2));
                return;
            }

            var series = new List<Series>();
            int idx = 0;
            foreach (var f in Split(AreaField))
            {
                var s = new Series { Name = f, IsArea = true, Values = Build(rows, f), Brush = palette[idx++ % palette.Count] };
                series.Add(s);
            }
            foreach (var f in Split(ColumnFields))
            {
                var s = new Series { Name = f, Values = Build(rows, f), Brush = palette[idx++ % palette.Count] };
                series.Add(s);
            }
            foreach (var f in Split(LineFields))
            {
                var s = new Series { Name = f, IsLine = true, Values = Build(rows, f), Brush = palette[idx++ % palette.Count] };
                series.Add(s);
            }
            var columns = series.Where(s => !s.IsLine && !s.IsArea).ToList();
            var area = series.FirstOrDefault(s => s.IsArea);
            var lines = series.Where(s => s.IsLine).ToList();
            bool rightAxis = lines.Count > 0 && (columns.Count > 0 || area != null);

            // ---- 画布分区 ----
            double top = 16;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(16, top)); top += 26; }
            if (series.Count > 0) top += 24; // 图例行
            double leftPad = 52, rightPad = rightAxis ? 52 : 18, bottomPad = 30;
            _plot = new Rect(16 + leftPad, top, Math.Max(20, w - 32 - leftPad - rightPad), Math.Max(20, h - top - bottomPad));

            // ---- 左轴范围（柱 + 面积，堆叠则累加） ----
            double leftMax = 0, lineMax = 0, lineMin = 0;
            if (columns.Count > 0 && StackColumns)
            {
                for (int i = 0; i < _cats.Count; i++)
                {
                    double sum = 0;
                    foreach (var c in columns) { double v = c.Values[i]; if (!double.IsNaN(v)) sum += v; }
                    leftMax = Math.Max(leftMax, sum);
                }
            }
            else
            {
                foreach (var c in columns) foreach (var v in c.Values) if (!double.IsNaN(v)) leftMax = Math.Max(leftMax, v);
            }
            if (area != null) foreach (var v in area.Values) if (!double.IsNaN(v)) leftMax = Math.Max(leftMax, v);
            foreach (var l in lines) foreach (var v in l.Values) { if (double.IsNaN(v)) continue; lineMax = Math.Max(lineMax, v); lineMin = Math.Min(lineMin, v); }
            if (leftMax <= 0) leftMax = lines.Count > 0 && columns.Count == 0 ? lineMax : 1;
            if (lineMax <= 0) lineMax = 1;

            _leftMax = leftMax;
            double YLeft(double v) => _plot.Bottom - v / Math.Max(1e-9, leftMax) * _plot.Height;
            double YRight(double v) => _plot.Bottom - (v - lineMin) / Math.Max(1e-9, lineMax - lineMin) * _plot.Height;

            // ---- 网格 + 左右轴刻度 ----
            var gridPen = new Pen(ChartKit.WithOpacity(grid, 0.85), 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
            if (gridPen.CanFreeze) gridPen.Freeze();
            var leftTicks = ChartKit.Ticks(0, leftMax, 5);
            foreach (var t in leftTicks)
            {
                double y = YLeft(t);
                dc.DrawLine(gridPen, new Point(_plot.Left, y), new Point(_plot.Right, y));
                var ft = ChartKit.Text(this, ChartKit.Number(t), 10, sub);
                dc.DrawText(ft, new Point(_plot.Left - ft.Width - 7, y - ft.Height / 2));
            }
            if (rightAxis)
            {
                foreach (var t in ChartKit.Ticks(lineMin, lineMax, 5))
                {
                    var ft = ChartKit.Text(this, ChartKit.Number(t), 10, sub);
                    dc.DrawText(ft, new Point(_plot.Right + 7, YRight(t) - ft.Height / 2));
                }
            }
            var axisPen = new Pen(ChartKit.WithOpacity(sub, 0.45), 1);
            if (axisPen.CanFreeze) axisPen.Freeze();
            dc.DrawLine(axisPen, new Point(_plot.Left, _plot.Bottom), new Point(_plot.Right, _plot.Bottom));

            // ---- 类别中心 ----
            double step = _plot.Width / Math.Max(1, _cats.Count);
            for (int i = 0; i < _cats.Count; i++) _catX.Add(_plot.Left + step * (i + 0.5));

            // 类别标签（按可用宽度抽稀）
            double lastRight = double.NegativeInfinity;
            for (int i = 0; i < _cats.Count; i++)
            {
                var ft = ChartKit.Fit(this, _cats[i], 10, sub, step - 4);
                double lx = _catX[i] - ft.Width / 2;
                if (_cats.Count <= 2 || lx >= lastRight + 6)
                {
                    dc.DrawText(ft, new Point(lx, _plot.Bottom + 7));
                    lastRight = lx + ft.Width;
                }
            }

            // ---- 标注：区间底色（先画，压在数据下面；文字留到最后画，免得被柱子盖住） ----
            Func<double, double> markY = MarkOnRightAxis && rightAxis ? (Func<double, double>)YRight : YLeft;
            double areaLabelY = double.NaN;
            if (!double.IsNaN(MarkAreaFrom) && !double.IsNaN(MarkAreaTo))
            {
                double y1 = markY(Math.Max(MarkAreaFrom, MarkAreaTo)), y2 = markY(Math.Min(MarkAreaFrom, MarkAreaTo));
                var band = new SolidColorBrush(Color.FromArgb(28, 0x5B, 0x8F, 0xF9));
                band.Freeze();
                dc.DrawRectangle(band, null, new Rect(_plot.Left, y1, _plot.Width, Math.Max(1, y2 - y1)));
                areaLabelY = y1;
            }

            // ---- 面积 ----
            if (area != null && !_hidden.Contains(area.Name))
            {
                var geo = new StreamGeometry();
                using (var g = geo.Open())
                {
                    g.BeginFigure(new Point(_catX[0], YLeft(area.Values[0])), true, true);
                    for (int i = 1; i < _cats.Count; i++) g.LineTo(new Point(_catX[i], YLeft(area.Values[i])), true, false);
                    g.LineTo(new Point(_plot.Right - step * 0.5, _plot.Bottom), false, false);
                    g.LineTo(new Point(_plot.Left + step * 0.5, _plot.Bottom), false, false);
                }
                geo.Freeze();
                var areaColor = area.Brush is SolidColorBrush asc ? asc.Color : Color.FromRgb(0x5B, 0x8F, 0xF9);
                var fill = new LinearGradientBrush
                {
                    StartPoint = new Point(0, 0),
                    EndPoint = new Point(0, 1),
                    GradientStops = new GradientStopCollection
                    {
                        new GradientStop(Color.FromArgb(110, areaColor.R, areaColor.G, areaColor.B), 0),
                        new GradientStop(Color.FromArgb(10, areaColor.R, areaColor.G, areaColor.B), 1)
                    }
                };
                fill.Freeze();
                dc.DrawGeometry(fill, new Pen(ChartKit.WithOpacity(area.Brush, 0.9), 1.6), geo);
            }

            // ---- 柱 ----
            if (columns.Count > 0)
            {
                var visible = columns.Where(c => !_hidden.Contains(c.Name)).ToList();
                int n = Math.Max(1, visible.Count);
                double slot = step * 0.62;
                double barW = StackColumns ? slot : slot / n;
                for (int i = 0; i < _cats.Count; i++)
                {
                    double acc = 0;
                    for (int k = 0; k < visible.Count; k++)
                    {
                        double v = visible[k].Values[i];
                        if (double.IsNaN(v)) continue;
                        Rect rect;
                        if (StackColumns)
                        {
                            double x = _catX[i] - barW / 2;
                            double yBottom = YLeft(acc);
                            double yTop = YLeft(acc + v);
                            rect = new Rect(x, yTop, barW, Math.Max(0.6, yBottom - yTop));
                            acc += v;
                        }
                        else
                        {
                            double x = _catX[i] - slot / 2 + barW * k;
                            double yTop = YLeft(v);
                            rect = new Rect(x, yTop, barW, Math.Max(0.6, _plot.Bottom - yTop));
                        }
                        dc.DrawRoundedRectangle(visible[k].Brush, null, rect, 2, 2);
                        _barHits.Add((rect, visible[k].Name, _cats[i], v));
                        if (ShowLabel)
                        {
                            var ft = ChartKit.Text(this, ChartKit.Number(v), 9, sub);
                            dc.DrawText(ft, new Point(rect.Left + rect.Width / 2 - ft.Width / 2, rect.Top - ft.Height - 1));
                        }
                    }
                }
            }

            // ---- 折线 ----
            var valueAxis = rightAxis ? (Func<double, double>)YRight : YLeft;
            foreach (var l in lines)
            {
                if (_hidden.Contains(l.Name)) continue;
                var pts = new List<Point>();
                var idxs = new List<int>();
                for (int i = 0; i < _cats.Count; i++)
                {
                    if (double.IsNaN(l.Values[i])) continue;
                    pts.Add(new Point(_catX[i], valueAxis(l.Values[i])));
                    idxs.Add(i);
                }
                if (pts.Count == 0) continue;
                var pen = new Pen(l.Brush, 2);
                if (pen.CanFreeze) pen.Freeze();
                if (Smooth && pts.Count > 2)
                {
                    var geo = new StreamGeometry();
                    using (var g = geo.Open())
                    {
                        g.BeginFigure(pts[0], false, false);
                        for (int i = 0; i < pts.Count - 1; i++)
                        {
                            var p0 = pts[Math.Max(0, i - 1)];
                            var p1 = pts[i];
                            var p2 = pts[i + 1];
                            var p3 = pts[Math.Min(pts.Count - 1, i + 2)];
                            var c1 = new Point(p1.X + (p2.X - p0.X) / 6, p1.Y + (p2.Y - p0.Y) / 6);
                            var c2 = new Point(p2.X - (p3.X - p1.X) / 6, p2.Y - (p3.Y - p1.Y) / 6);
                            g.BezierTo(c1, c2, p2, true, false);
                        }
                    }
                    geo.Freeze();
                    dc.DrawGeometry(null, pen, geo);
                }
                else
                {
                    for (int i = 0; i < pts.Count - 1; i++) dc.DrawLine(pen, pts[i], pts[i + 1]);
                }
                for (int i = 0; i < pts.Count; i++)
                {
                    dc.DrawEllipse(Brushes.White, new Pen(l.Brush, 1.8), pts[i], 3.2, 3.2);
                    _markerHits.Add((pts[i], l.Name, _cats[idxs[i]], l.Values[idxs[i]]));
                }
            }

            // ---- 标注：参考线 ----
            if (!double.IsNaN(MarkLineValue))
            {
                double y = markY(MarkLineValue);
                var pen = new Pen(new SolidColorBrush(Color.FromRgb(0xE8, 0x68, 0x4A)), 1.4) { DashStyle = new DashStyle(new double[] { 5, 4 }, 0) };
                if (pen.CanFreeze) pen.Freeze();
                dc.DrawLine(pen, new Point(_plot.Left, y), new Point(_plot.Right, y));
                string label = string.IsNullOrEmpty(MarkLineLabel) ? "参考 " + ChartKit.Number(MarkLineValue) : MarkLineLabel;
                var ft = ChartKit.Text(this, label, 10, new SolidColorBrush(Color.FromRgb(0xE8, 0x68, 0x4A)), true);
                dc.DrawRectangle(Brushes.White, null, new Rect(_plot.Right - ft.Width - 8, y - ft.Height - 2, ft.Width + 8, ft.Height + 2));
                dc.DrawText(ft, new Point(_plot.Right - ft.Width - 4, y - ft.Height - 1));
            }

            // ---- 标注：最大 / 最小点 ----
            if (MarkPoint != ComboMarkPoint.None && lines.Count > 0)
            {
                var target = lines.FirstOrDefault(l => !_hidden.Contains(l.Name));
                if (target != null)
                {
                    int best = -1; double bestV = MarkPoint == ComboMarkPoint.Max ? double.NegativeInfinity : double.PositiveInfinity;
                    for (int i = 0; i < _cats.Count; i++)
                    {
                        double v = target.Values[i];
                        if (double.IsNaN(v)) continue;
                        if (MarkPoint == ComboMarkPoint.Max ? v > bestV : v < bestV) { bestV = v; best = i; }
                    }
                    if (best >= 0)
                    {
                        var p = new Point(_catX[best], valueAxis(bestV));
                        dc.DrawEllipse(target.Brush, new Pen(Brushes.White, 2), p, 5.5, 5.5);
                        var ft = ChartKit.Text(this, (MarkPoint == ComboMarkPoint.Max ? "峰值 " : "谷值 ") + ChartKit.Number(bestV), 10, target.Brush, true);
                        double bx = Math.Min(_plot.Right - ft.Width - 4, p.X + 8);
                        dc.DrawRectangle(Brushes.White, null, new Rect(bx - 3, p.Y - 16, ft.Width + 6, ft.Height + 2));
                        dc.DrawText(ft, new Point(bx, p.Y - 15));
                    }
                }
            }

            // ---- 区间标签（最后画，避免被柱子和折线压住）----
            if (!double.IsNaN(areaLabelY) && !string.IsNullOrEmpty(MarkAreaLabel))
            {
                var lab = ChartKit.Text(this, MarkAreaLabel, 10, sub);
                double lx = Math.Min(_plot.Right - lab.Width - 8, _plot.Left + 7);
                dc.DrawRectangle(Brushes.White, null, new Rect(lx - 3, areaLabelY + 2, lab.Width + 6, lab.Height + 2));
                dc.DrawText(lab, new Point(lx, areaLabelY + 3));
            }

            // ---- 图例（可点筛选） ----
            double lx2 = 16;
            foreach (var s in series)
            {
                bool on = !_hidden.Contains(s.Name);
                var color = s.Brush is SolidColorBrush sb2 ? sb2.Color : Color.FromRgb(0x5B, 0x8F, 0xF9);
                var chip = new SolidColorBrush(on ? color : Color.FromRgb(0xC8, 0xC8, 0xC8));
                chip.Freeze();
                var ft = ChartKit.Text(this, s.Name, 11, on ? text : sub);
                double chipW = 10 + 6 + ft.Width + 14;
                var rect = new Rect(lx2, _plot.Top - 22, chipW, 18);
                dc.DrawRoundedRectangle(chip, null, new Rect(lx2, rect.Top + 5, 10, 10), 2, 2);
                if (!on) dc.DrawRectangle(null, new Pen(sub, 1), new Rect(lx2, rect.Top + 5, 10, 10));
                dc.DrawText(ft, new Point(lx2 + 16, rect.Top + 2));
                _legend.Add((rect, s.Name, s.IsLine, s.Brush));
                lx2 += chipW;
            }

            // ---- 悬停十字线 + 提示框 ----
            if (_hover >= 0 && _hover < _cats.Count && ShowTooltip)
            {
                double x = _catX[_hover];
                var pen = new Pen(ChartKit.WithOpacity(sub, 0.6), 1) { DashStyle = new DashStyle(new double[] { 2, 3 }, 0) };
                if (pen.CanFreeze) pen.Freeze();
                dc.DrawLine(pen, new Point(x, _plot.Top), new Point(x, _plot.Bottom));

                var rowsTip = new List<(Brush, string, string)>();
                foreach (var s in series)
                {
                    if (_hidden.Contains(s.Name)) continue;
                    double v = s.Values[_hover];
                    if (double.IsNaN(v)) continue;
                    rowsTip.Add((s.Brush, s.Name, ChartKit.Number(v)));
                }
                if (rowsTip.Count > 0)
                {
                    var size = ChartKit.MeasureTooltip(this, _cats[_hover], rowsTip);
                    var pos = ChartKit.PlaceTooltip(_mouse, size, w, h);
                    var bg = (TryFindResource("AntBgElevatedBrush") as Brush) ?? Brushes.White;
                    var border = (Brush?)TryFindResource("AntBorderSecondaryBrush") ?? grid;
                    ChartKit.DrawTooltip(dc, this, new Rect(pos, size), _cats[_hover], rowsTip, text, bg, border);
                }
            }
        }

        /// <summary>根据点坐标反查类别下标（按 x 距离最近的类别中心）。</summary>
        private int _catIndexFor(Point p)
        {
            int best = 0; double bestD = double.MaxValue;
            for (int i = 0; i < _catX.Count; i++)
            {
                double d = Math.Abs(_catX[i] - p.X);
                if (d < bestD) { bestD = d; best = i; }
            }
            return best;
        }

        private double[] Build(List<object> rows, string field)
        {
            var arr = new double[_cats.Count];
            for (int i = 0; i < arr.Length; i++) arr[i] = double.NaN;
            foreach (var r in rows)
            {
                string c = ChartKit.Label(ChartKit.GetField(r, XField));
                int i = _cats.IndexOf(c);
                if (i < 0) continue;
                double v = ChartKit.ToDouble(ChartKit.GetField(r, field));
                if (!double.IsNaN(v)) arr[i] = v;
            }
            return arr;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            _mouse = e.GetPosition(this);
            int h = -1;
            if (_plot.Contains(_mouse))
            {
                int best = -1; double bestD = double.MaxValue;
                for (int i = 0; i < _catX.Count; i++)
                {
                    double d = Math.Abs(_catX[i] - _mouse.X);
                    if (d < bestD) { bestD = d; best = i; }
                }
                if (bestD <= Math.Max(18, _plot.Width / Math.Max(1, _catX.Count) / 2)) h = best;
            }
            if (h != _hover) { _hover = h; InvalidateVisual(); }
            else if (h >= 0) InvalidateVisual();
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hover != -1) { _hover = -1; InvalidateVisual(); }
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            var p = e.GetPosition(this);
            if (LegendToggle)
            {
                foreach (var (r, name, _, _) in _legend)
                {
                    if (!r.Contains(p)) continue;
                    if (!_hidden.Remove(name)) _hidden.Add(name);
                    InvalidateVisual();
                    return;
                }
            }
            foreach (var (mp, seriesName, cat, value) in _markerHits)
            {
                double dx = mp.X - p.X, dy = mp.Y - p.Y;
                if (dx * dx + dy * dy <= 49)
                {
                    ElementClick?.Invoke(this, new ComboElementClickEventArgs { Series = seriesName, Category = cat, Value = value, Kind = "折线点" });
                    return;
                }
            }
            foreach (var (r, seriesName, cat, value) in _barHits)
            {
                if (!r.Contains(p)) continue;
                ElementClick?.Invoke(this, new ComboElementClickEventArgs { Series = seriesName, Category = cat, Value = value, Kind = "柱" });
                return;
            }
            if (_plot.Contains(p))
            {
                double ratio = (_plot.Bottom - p.Y) / Math.Max(1e-9, _plot.Height);
                int idx = _hover >= 0 ? _hover : _catIndexFor(p);
                PlotClick?.Invoke(this, new ComboPlotClickEventArgs
                {
                    Category = idx >= 0 && idx < _cats.Count ? _cats[idx] : string.Empty,
                    Value = Math.Round(Math.Max(0, ratio) * _leftMax, 1)
                });
            }
        }
    }
}
