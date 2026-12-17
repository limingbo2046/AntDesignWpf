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
    /// <summary>面积轮廓：直线 / 平滑 / 阶梯（hvh）/ 阶梯（vh）。</summary>
    public enum AreaShape { Line, Smooth, StepHvh, StepVh }

    /// <summary>
    /// 面积图。对标 Ant Design Charts 的 Area：单系列 / 多系列、渐变填充、堆叠、百分比堆叠、
    /// 居中流图（Symmetry）、区间面积（Y1Field）、平滑 / 阶梯轮廓、叠加折线与数据点、
    /// 缺失值断开、图例筛选、悬停提示、点击取值。
    /// <para>English: WPF implementation of the antd Area Chart component.</para></summary>
    public sealed class AntAreaChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntAreaChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, OnVisual);
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntAreaChart)d).Rebuild();
        private static void OnVisual(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntAreaChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty XFieldProperty = Reg("XField", "x", OnData);
        public static readonly DependencyProperty YFieldProperty = Reg("YField", "y", OnData);
        public static readonly DependencyProperty Y1FieldProperty = Reg("Y1Field", string.Empty, OnData);
        public static readonly DependencyProperty SeriesFieldProperty = Reg("SeriesField", string.Empty, OnData);
        public static readonly DependencyProperty SeriesNameProperty = Reg("SeriesName", "系列", OnData);
        public static readonly DependencyProperty StackProperty = Reg("Stack", false, OnData);
        public static readonly DependencyProperty PercentProperty = RegV("Percent", false);
        public static readonly DependencyProperty SymmetryProperty = RegV("Symmetry", false);
        public static readonly DependencyProperty ShapeProperty = RegV("Shape", AreaShape.Line);
        public static readonly DependencyProperty GradientProperty = RegV("Gradient", false);
        public static readonly DependencyProperty FillOpacityProperty = RegV("FillOpacity", 0.35d);
        public static readonly DependencyProperty ShowLineProperty = RegV("ShowLine", true);
        public static readonly DependencyProperty LineThicknessProperty = RegV("LineThickness", 2d);
        public static readonly DependencyProperty ShowPointProperty = RegV("ShowPoint", false);
        public static readonly DependencyProperty PointSizeProperty = RegV("PointSize", 4d);
        public static readonly DependencyProperty ConnectNullsProperty = RegV("ConnectNulls", false);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", false);
        public static readonly DependencyProperty LabelFormatProperty = RegV("LabelFormat", string.Empty);
        public static readonly DependencyProperty YFormatProperty = RegV("YFormat", string.Empty);
        public static readonly DependencyProperty XDateProperty = RegV("XDate", false);
        public static readonly DependencyProperty XDateFormatProperty = RegV("XDateFormat", "yyyy-MM-dd");
        public static readonly DependencyProperty ShowLegendProperty = RegV("ShowLegend", true);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty SubtitleProperty = RegV("Subtitle", string.Empty);
        public static readonly DependencyProperty ShowTooltipProperty = RegV("ShowTooltip", true);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty AnimateProperty = RegV("Animate", true);
        public static readonly DependencyProperty AnimationDurationProperty = RegV("AnimationDuration", 600);
        public static readonly DependencyProperty ChartMarginProperty = RegV("ChartMargin", 16d);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty GridBrushProperty = RegV<Brush?>("GridBrush", null);
        public static readonly DependencyProperty AxisBrushProperty = RegV<Brush?>("AxisBrush", null);
        public static readonly DependencyProperty TooltipBackgroundProperty = RegV<Brush?>("TooltipBackground", null);
        public static readonly DependencyProperty TooltipBorderBrushProperty = RegV<Brush?>("TooltipBorderBrush", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 XField。<para>English: Gets or sets the XField value.</para></summary>
        public string XField { get => (string)GetValue(XFieldProperty); set => SetValue(XFieldProperty, value); }
        /// <summary>获取或设置 YField。<para>English: Gets or sets the YField value.</para></summary>
        public string YField { get => (string)GetValue(YFieldProperty); set => SetValue(YFieldProperty, value); }
        /// <summary>区间面积的下边界字段，对应 Web 端 yField: ['low','high']。</summary>
        public string Y1Field { get => (string)GetValue(Y1FieldProperty); set => SetValue(Y1FieldProperty, value); }
        /// <summary>获取或设置 SeriesField。<para>English: Gets or sets the SeriesField value.</para></summary>
        public string SeriesField { get => (string)GetValue(SeriesFieldProperty); set => SetValue(SeriesFieldProperty, value); }
        /// <summary>获取或设置 SeriesName。<para>English: Gets or sets the SeriesName value.</para></summary>
        public string SeriesName { get => (string)GetValue(SeriesNameProperty); set => SetValue(SeriesNameProperty, value); }
        /// <summary>获取或设置 Stack。<para>English: Gets or sets the Stack value.</para></summary>
        public bool Stack { get => (bool)GetValue(StackProperty); set => SetValue(StackProperty, value); }
        /// <summary>百分比。<para>English: Gets or sets the Percent value.</para></summary>
        public bool Percent { get => (bool)GetValue(PercentProperty); set => SetValue(PercentProperty, value); }
        /// <summary>围绕 0 轴对称堆叠（流图）。</summary>
        public bool Symmetry { get => (bool)GetValue(SymmetryProperty); set => SetValue(SymmetryProperty, value); }
        /// <summary>形状。<para>English: Gets or sets the Shape value.</para></summary>
        public AreaShape Shape { get => (AreaShape)GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
        /// <summary>获取或设置 Gradient。<para>English: Gets or sets the Gradient value.</para></summary>
        public bool Gradient { get => (bool)GetValue(GradientProperty); set => SetValue(GradientProperty, value); }
        /// <summary>获取或设置 FillOpacity。<para>English: Gets or sets the FillOpacity value.</para></summary>
        public double FillOpacity { get => (double)GetValue(FillOpacityProperty); set => SetValue(FillOpacityProperty, value); }
        /// <summary>是否显示连接线。<para>English: Gets or sets the ShowLine value.</para></summary>
        public bool ShowLine { get => (bool)GetValue(ShowLineProperty); set => SetValue(ShowLineProperty, value); }
        /// <summary>获取或设置 LineThickness。<para>English: Gets or sets the LineThickness value.</para></summary>
        public double LineThickness { get => (double)GetValue(LineThicknessProperty); set => SetValue(LineThicknessProperty, value); }
        /// <summary>获取或设置 ShowPoint。<para>English: Gets or sets the ShowPoint value.</para></summary>
        public bool ShowPoint { get => (bool)GetValue(ShowPointProperty); set => SetValue(ShowPointProperty, value); }
        /// <summary>获取或设置 PointSize。<para>English: Gets or sets the PointSize value.</para></summary>
        public double PointSize { get => (double)GetValue(PointSizeProperty); set => SetValue(PointSizeProperty, value); }
        /// <summary>获取或设置 ConnectNulls。<para>English: Gets or sets the ConnectNulls value.</para></summary>
        public bool ConnectNulls { get => (bool)GetValue(ConnectNullsProperty); set => SetValue(ConnectNullsProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 LabelFormat。<para>English: Gets or sets the LabelFormat value.</para></summary>
        public string LabelFormat { get => (string)GetValue(LabelFormatProperty); set => SetValue(LabelFormatProperty, value); }
        /// <summary>获取或设置 YFormat。<para>English: Gets or sets the YFormat value.</para></summary>
        public string YFormat { get => (string)GetValue(YFormatProperty); set => SetValue(YFormatProperty, value); }
        /// <summary>获取或设置 XDate。<para>English: Gets or sets the XDate value.</para></summary>
        public bool XDate { get => (bool)GetValue(XDateProperty); set => SetValue(XDateProperty, value); }
        /// <summary>获取或设置 XDateFormat。<para>English: Gets or sets the XDateFormat value.</para></summary>
        public string XDateFormat { get => (string)GetValue(XDateFormatProperty); set => SetValue(XDateFormatProperty, value); }
        /// <summary>获取或设置 ShowLegend。<para>English: Gets or sets the ShowLegend value.</para></summary>
        public bool ShowLegend { get => (bool)GetValue(ShowLegendProperty); set => SetValue(ShowLegendProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>副标题。<para>English: Gets or sets the Subtitle value.</para></summary>
        public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
        /// <summary>获取或设置 ShowTooltip。<para>English: Gets or sets the ShowTooltip value.</para></summary>
        public bool ShowTooltip { get => (bool)GetValue(ShowTooltipProperty); set => SetValue(ShowTooltipProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>获取或设置 Animate。<para>English: Gets or sets the Animate value.</para></summary>
        public bool Animate { get => (bool)GetValue(AnimateProperty); set => SetValue(AnimateProperty, value); }
        /// <summary>获取或设置 AnimationDuration。<para>English: Gets or sets the AnimationDuration value.</para></summary>
        public int AnimationDuration { get => (int)GetValue(AnimationDurationProperty); set => SetValue(AnimationDurationProperty, value); }
        /// <summary>获取或设置 ChartMargin。<para>English: Gets or sets the ChartMargin value.</para></summary>
        public double ChartMargin { get => (double)GetValue(ChartMarginProperty); set => SetValue(ChartMarginProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }
        /// <summary>获取或设置 GridBrush。<para>English: Gets or sets the GridBrush value.</para></summary>
        public Brush? GridBrush { get => (Brush?)GetValue(GridBrushProperty); set => SetValue(GridBrushProperty, value); }
        /// <summary>获取或设置 AxisBrush。<para>English: Gets or sets the AxisBrush value.</para></summary>
        public Brush? AxisBrush { get => (Brush?)GetValue(AxisBrushProperty); set => SetValue(AxisBrushProperty, value); }
        /// <summary>获取或设置 TooltipBackground。<para>English: Gets or sets the TooltipBackground value.</para></summary>
        public Brush? TooltipBackground { get => (Brush?)GetValue(TooltipBackgroundProperty); set => SetValue(TooltipBackgroundProperty, value); }
        /// <summary>获取或设置 TooltipBorderBrush。<para>English: Gets or sets the TooltipBorderBrush value.</para></summary>
        public Brush? TooltipBorderBrush { get => (Brush?)GetValue(TooltipBorderBrushProperty); set => SetValue(TooltipBorderBrushProperty, value); }

        public event EventHandler<ChartClickEventArgs> ElementClick
        {
            add => AddHandler(ElementClickEvent, value);
            remove => RemoveHandler(ElementClickEvent, value);
        }
        public static readonly RoutedEvent ElementClickEvent = EventManager.RegisterRoutedEvent(
            "ElementClick", RoutingStrategy.Bubble, typeof(EventHandler<ChartClickEventArgs>), typeof(AntAreaChart));

        private sealed class Series
        {
            public string Name = string.Empty;
            public Brush Brush = Brushes.SteelBlue;
            public bool Visible = true;
            public readonly Dictionary<int, (double V, double V1)> Points = new();
        }

        private readonly List<string> _xs = new();
        private readonly List<object> _items = new();
        private readonly List<Series> _series = new();
        private readonly ChartAnimation _anim;
        private Rect _plot, _content;
        private double _yMin, _yMax;
        private int _hover = -1;
        private readonly List<(int Kind, int Index, Rect Rect)> _legendHits = new();
        private string _tipTitle = string.Empty;
        private readonly List<(Brush, string, string)> _tipRows = new();
        private Point _tipPos;
        private bool _tipVisible;

        public AntAreaChart()
        {
            _anim = new ChartAnimation(InvalidateVisual);
            Loaded += (_, _) => { Rebuild(); };
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
            SetResourceReference(AxisBrushProperty, "AntBorderBrush");
            SetResourceReference(TooltipBackgroundProperty, "AntBgElevatedBrush");
            SetResourceReference(TooltipBorderBrushProperty, "AntBorderSecondaryBrush");
        }

        public void ChangeData(IEnumerable? data) => Data = data;

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        private void Rebuild()
        {
            _xs.Clear(); _items.Clear(); _series.Clear(); _legendHits.Clear();
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);

            var palette = ChartKit.ResolvePalette(Palette);
            var xi = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var r in rows)
            {
                string label = XLabel(r);
                if (xi.ContainsKey(label)) continue;
                xi[label] = _xs.Count; _xs.Add(label); _items.Add(r);
            }

            bool hasSeries = !string.IsNullOrWhiteSpace(SeriesField);
            if (!hasSeries)
            {
                var s = new Series { Name = SeriesName, Brush = palette[0] };
                foreach (var r in rows)
                {
                    if (!xi.TryGetValue(XLabel(r), out int i)) continue;
                    s.Points[i] = (ChartKit.ToDouble(ChartKit.GetField(r, YField)),
                        string.IsNullOrEmpty(Y1Field) ? double.NaN : ChartKit.ToDouble(ChartKit.GetField(r, Y1Field)));
                }
                _series.Add(s);
            }
            else
            {
                var map = new Dictionary<string, Series>(StringComparer.Ordinal);
                int pi = 0;
                foreach (var r in rows)
                {
                    string name = Convert.ToString(ChartKit.GetField(r, SeriesField), CultureInfo.CurrentCulture) ?? "系列";
                    if (!map.TryGetValue(name, out var s))
                    {
                        s = new Series { Name = name, Brush = palette[pi++ % palette.Count] };
                        map[name] = s; _series.Add(s);
                    }
                    if (!xi.TryGetValue(XLabel(r), out int i)) continue;
                    s.Points[i] = (ChartKit.ToDouble(ChartKit.GetField(r, YField)),
                        string.IsNullOrEmpty(Y1Field) ? double.NaN : ChartKit.ToDouble(ChartKit.GetField(r, Y1Field)));
                }
            }

            ComputeDomain();
            _anim.Duration = AnimationDuration;
            _anim.Enabled = Animate;
            _anim.Start();
            InvalidateVisual();
        }

        private string XLabel(object row)
        {
            var v = ChartKit.GetField(row, XField);
            if (XDate && v is DateTime dt) return dt.ToString(XDateFormat, CultureInfo.CurrentCulture);
            return ChartKit.Label(v);
        }

        /// <summary>每个系列在每个 x 上的 [下界, 上界]。</summary>
        private Dictionary<int, (double Lo, double Hi)> Bands(Series s)
        {
            var result = new Dictionary<int, (double, double)>();
            int n = _xs.Count;
            var totals = new double[n];
            foreach (var s2 in _series)
                if (s2.Visible)
                    for (int i = 0; i < n; i++)
                        if (s2.Points.TryGetValue(i, out var p) && !double.IsNaN(p.V))
                            totals[i] += double.IsNaN(p.V1) ? Math.Abs(p.V) : Math.Abs(p.V - p.V1);

            // 堆叠：按系列顺序累加
            var cum = new double[n];
            foreach (var s2 in _series)
            {
                if (!s2.Visible) continue;
                for (int i = 0; i < n; i++)
                {
                    if (!s2.Points.TryGetValue(i, out var p) || double.IsNaN(p.V)) continue;
                    double v = double.IsNaN(p.V1) ? p.V : p.V - p.V1;
                    if (Percent) v = totals[i] > 0 ? v / totals[i] * 100 : 0;
                    double lo = cum[i];
                    double hi = cum[i] + v;
                    if (Symmetry)
                    {
                        double total = Percent ? 100 : totals[i];
                        lo -= total / 2; hi -= total / 2;
                    }
                    if (ReferenceEquals(s2, s)) result[i] = (lo, hi);
                    cum[i] = hi;
                }
            }
            if (Stack || Percent || Symmetry) return result;

            // 非堆叠：直接用值（区间时用 V1/V）
            result.Clear();
            for (int i = 0; i < n; i++)
                if (s.Points.TryGetValue(i, out var p) && !double.IsNaN(p.V))
                    result[i] = double.IsNaN(p.V1) ? (0, p.V) : (Math.Min(p.V, p.V1), Math.Max(p.V, p.V1));
            return result;
        }

        private void ComputeDomain()
        {
            double min = 0, max = 0;
            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                foreach (var b in Bands(s).Values)
                {
                    min = Math.Min(min, b.Lo); max = Math.Max(max, b.Hi);
                }
            }
            if (Percent) { min = Math.Min(0, min); max = 100; }
            var ticks = ChartKit.Ticks(min, max, 5);
            _yMin = ticks[0]; _yMax = ticks[^1];
        }

        private double YPos(double v) => _plot.Bottom - (v - _yMin) / Math.Max(1e-9, _yMax - _yMin) * _plot.Height;
        private double XPos(int i) => _xs.Count <= 1 ? _plot.Left + _plot.Width / 2 : _plot.Left + (double)i / (_xs.Count - 1) * _plot.Width;

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            _legendHits.Clear();

            double margin = ChartMargin;
            _content = new Rect(margin, margin, Math.Max(1, w - margin * 2), Math.Max(1, h - margin * 2));
            var plot = _content;
            double y = _content.Top;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, TextBrush ?? Brushes.Black, true), new Point(_content.Left, y)); y += 24; plot.Y += 24; }
            if (!string.IsNullOrEmpty(Subtitle)) { dc.DrawText(ChartKit.Text(this, Subtitle, 12, SecondaryTextBrush ?? Brushes.Gray), new Point(_content.Left, y)); y += 18; plot.Y += 18; }
            if (plot.Y > _content.Top) plot.Y += 6;
            if (ShowLegend && _series.Count > 1) { DrawLegend(dc, new Point(_content.Left, plot.Y)); plot.Y += 26; }

            // 左侧刻度文字宽度
            double labelW = 0;
            foreach (var t in ChartKit.Ticks(_yMin, _yMax, 5)) labelW = Math.Max(labelW, ChartKit.Text(this, ChartKit.Format(YFormat, t), 11, Brushes.Gray).Width);
            plot.X += labelW + 10;
            plot.Width = Math.Max(1, plot.Width - labelW - 10);
            plot.Height = Math.Max(1, plot.Height - 24);
            _plot = plot;

            if (_series.Count == 0 || _xs.Count == 0)
            {
                var ft = ChartKit.Text(this, "暂无数据", 13, SecondaryTextBrush ?? Brushes.Gray);
                dc.DrawText(ft, new Point(w / 2 - ft.Width / 2, h / 2));
                return;
            }

            DrawGrid(dc);
            dc.PushClip(new RectangleGeometry(plot));
            foreach (var s in _series) if (s.Visible) DrawSeries(dc, s);
            dc.Pop();
            DrawXAxis(dc);
            DrawTooltip(dc);
        }

        private void DrawLegend(DrawingContext dc, Point origin)
        {
            double x = origin.X, y = origin.Y, maxX = _content.Right;
            foreach (var s in _series)
            {
                var ft = ChartKit.Text(this, s.Name, 12, s.Visible ? (TextBrush ?? Brushes.Black) : (SecondaryTextBrush ?? Brushes.Gray));
                if (x + 14 + ft.Width > maxX) break;
                dc.DrawRectangle(s.Visible ? s.Brush : ChartKit.WithOpacity(s.Brush, 0.3), null, new Rect(x, y + 4, 10, 10));
                dc.DrawText(ft, new Point(x + 14, y));
                _legendHits.Add((0, _series.IndexOf(s), new Rect(x, y - 2, 14 + ft.Width + 4, 20)));
                x += 14 + ft.Width + 18;
            }
        }

        private void DrawGrid(DrawingContext dc)
        {
            var pen = new Pen(GridBrush ?? Brushes.LightGray, 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
            if (pen.CanFreeze) pen.Freeze();
            foreach (var t in ChartKit.Ticks(_yMin, _yMax, 5))
            {
                double py = YPos(t);
                dc.DrawLine(pen, new Point(_plot.Left, py), new Point(_plot.Right, py));
                var ft = ChartKit.Text(this, ChartKit.Format(YFormat, t), 11, SecondaryTextBrush ?? Brushes.Gray);
                dc.DrawText(ft, new Point(_plot.Left - 6 - ft.Width, py - ft.Height / 2));
            }
            var axisPen = new Pen(AxisBrush ?? Brushes.LightGray, 1);
            if (axisPen.CanFreeze) axisPen.Freeze();
            dc.DrawLine(axisPen, new Point(_plot.Left, _plot.Top), new Point(_plot.Left, _plot.Bottom));
        }

        private void DrawXAxis(DrawingContext dc)
        {
            int n = _xs.Count;
            int step = Math.Max(1, (int)Math.Ceiling(n * 60.0 / Math.Max(1, _plot.Width)));
            for (int i = 0; i < n; i += step)
            {
                var ft = ChartKit.Text(this, _xs[i], 11, SecondaryTextBrush ?? Brushes.Gray);
                dc.DrawText(ft, new Point(XPos(i) - ft.Width / 2, _plot.Bottom + 6));
            }
        }

        /// <summary>生成一条边的路径点（按 Shape 变形）。</summary>
        private List<Point> ShapePoints(List<Point> pts)
        {
            if (pts.Count < 2) return pts;
            var result = new List<Point> { pts[0] };
            for (int i = 1; i < pts.Count; i++)
            {
                var a = pts[i - 1]; var b = pts[i];
                if (Shape == AreaShape.StepHvh)
                {
                    double mid = (a.X + b.X) / 2;
                    result.Add(new Point(mid, a.Y)); result.Add(new Point(mid, b.Y)); result.Add(b);
                }
                else if (Shape == AreaShape.StepVh)
                {
                    result.Add(new Point(b.X, a.Y)); result.Add(b);
                }
                else result.Add(b);
            }
            return result;
        }

        private void AppendSmooth(StreamGeometryContext ctx, List<Point> pts, bool first)
        {
            if (pts.Count == 0) return;
            if (first) ctx.BeginFigure(pts[0], true, false);
            if (Shape != AreaShape.Smooth)
            {
                for (int i = first ? 1 : 0; i < pts.Count; i++) ctx.LineTo(pts[i], true, false);
                return;
            }
            for (int i = first ? 1 : 0; i < pts.Count; i++)
            {
                var p0 = pts[Math.Max(0, i - 2)]; var p1 = pts[Math.Max(0, i - 1)]; var p2 = pts[i]; var p3 = pts[Math.Min(pts.Count - 1, i + 1)];
                var c1 = new Point(p1.X + (p2.X - p0.X) / 6, p1.Y + (p2.Y - p0.Y) / 6);
                var c2 = new Point(p2.X - (p3.X - p1.X) / 6, p2.Y - (p3.Y - p1.Y) / 6);
                ctx.BezierTo(c1, c2, p2, true, false);
            }
        }

        private void DrawSeries(DrawingContext dc, Series s)
        {
            var bands = Bands(s);
            if (bands.Count == 0) return;
            var indexes = bands.Keys.OrderBy(i => i).ToList();
            // ConnectNulls=False：缺失值把系列断开，按连续段分别绘制
            var runs = new List<List<int>>();
            var cur = new List<int>();
            for (int k = 0; k < indexes.Count; k++)
            {
                if (k > 0 && indexes[k] != indexes[k - 1] + 1 && !ConnectNulls)
                {
                    if (cur.Count > 0) runs.Add(cur);
                    cur = new List<int>();
                }
                cur.Add(indexes[k]);
            }
            if (cur.Count > 0) runs.Add(cur);
            if (runs.Count <= 1) { DrawSeriesCore(dc, s, indexes, bands); return; }
            foreach (var run in runs) if (run.Count > 1) DrawSeriesCore(dc, s, run, bands);
        }

        private void DrawSeriesCore(DrawingContext dc, Series s, List<int> indexes, Dictionary<int, (double Lo, double Hi)> bands)
        {
            var up = new List<Point>(); var down = new List<Point>();
            if (indexes.Count == 0) return;
            foreach (int i in indexes) up.Add(new Point(XPos(i), YPos(bands[i].Hi)));
            foreach (int i in Enumerable.Reverse(indexes)) down.Add(new Point(XPos(i), YPos(bands[i].Lo)));

            // 动画：从基线（下界）向上生长
            double g = _anim.Progress;
            if (g < 1)
                for (int k = 0; k < up.Count; k++)
                    up[k] = new Point(up[k].X, down[down.Count - 1 - k].Y + (up[k].Y - down[down.Count - 1 - k].Y) * g);

            var outline = new List<Point>();
            outline.AddRange(ShapePoints(up));
            var downShaped = ShapePoints(down);
            outline.AddRange(downShaped);

            var geo = new StreamGeometry();
            using (var ctx = geo.Open())
            {
                ctx.BeginFigure(outline[0], true, true);
                AppendSmooth(ctx, outline.GetRange(1, up.Count - 1), false);
                for (int i = up.Count; i < outline.Count; i++) ctx.LineTo(outline[i], true, false);
            }
            geo.Freeze();

            Brush fill = s.Brush;
            if (Gradient)
            {
                var scb = (fill as SolidColorBrush)?.Color ?? Colors.SteelBlue;
                var grad = new LinearGradientBrush(Color.FromArgb((byte)(255 * FillOpacity), scb.R, scb.G, scb.B), Color.FromArgb(0, scb.R, scb.G, scb.B), new Point(0, 0), new Point(0, 1));
                grad.Freeze(); fill = grad;
            }
            else fill = ChartKit.WithOpacity(fill, FillOpacity);
            dc.DrawGeometry(fill, null, geo);

            if (ShowLine)
            {
                var lineGeo = new StreamGeometry();
                using (var ctx = lineGeo.Open())
                {
                    var pts = ShapePoints(up);
                    ctx.BeginFigure(pts[0], false, false);
                    AppendSmooth(ctx, pts.GetRange(1, pts.Count - 1), false);
                }
                lineGeo.Freeze();
                dc.DrawGeometry(null, new Pen(s.Brush, LineThickness), lineGeo);
            }

            if (ShowPoint)
                foreach (var p in up)
                    dc.DrawEllipse(Brushes.White, new Pen(s.Brush, 1.5), p, PointSize / 2, PointSize / 2);

            if (ShowLabel)
                foreach (int i in indexes)
                {
                    var ft = ChartKit.Text(this, ChartKit.Format(LabelFormat, s.Points[i].V), 11, TextBrush ?? Brushes.Black, true);
                    dc.DrawText(ft, new Point(XPos(i) - ft.Width / 2, YPos(bands[i].Hi) - ft.Height - 4));
                }
        }

        protected override void OnMouseLeave(MouseEventArgs e) { _hover = -1; _tipVisible = false; InvalidateVisual(); base.OnMouseLeave(e); }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            var p = e.GetPosition(this);
            if (_plot.IsEmpty || _xs.Count == 0) return;
            if (p.X < _plot.Left || p.X > _plot.Right)
            {
                if (_hover != -1) { _hover = -1; _tipVisible = false; InvalidateVisual(); }
                return;
            }
            int idx = Math.Max(0, Math.Min(_xs.Count - 1, (int)Math.Round((p.X - _plot.Left) / Math.Max(1, _plot.Width) * (_xs.Count - 1))));
            if (idx != _hover)
            {
                _hover = idx;
                _tipRows.Clear(); _tipTitle = _xs[idx];
                foreach (var s in _series)
                    if (s.Visible && s.Points.TryGetValue(idx, out var pt))
                    {
                        string text = double.IsNaN(pt.V1) ? ChartKit.Format(YFormat, pt.V) : ChartKit.Format(YFormat, pt.V1) + " ~ " + ChartKit.Format(YFormat, pt.V);
                        _tipRows.Add((s.Brush, s.Name, text));
                    }
                if (ShowTooltip && _tipRows.Count > 0) _tipVisible = true; else _tipVisible = false;
            }
            if (_tipVisible)
            {
                var size = ChartKit.MeasureTooltip(this, _tipTitle, _tipRows);
                _tipPos = ChartKit.PlaceTooltip(p, size, ActualWidth, ActualHeight);
            }
            InvalidateVisual();
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            var p = e.GetPosition(this);
            foreach (var (kind, index, rect) in _legendHits)
                if (rect.Contains(p)) { _series[index].Visible = !_series[index].Visible; ComputeDomain(); InvalidateVisual(); return; }
            if (_hover >= 0)
            {
                var pts = new List<ChartDataPoint>();
                foreach (var s in _series) if (s.Points.TryGetValue(_hover, out var pt)) pts.Add(new ChartDataPoint(s.Name, pt.V, _items.Count > _hover ? _items[_hover] : null));
                RaiseEvent(new ChartClickEventArgs(ElementClickEvent, this, _hover, _xs[_hover], pts, _items.Count > _hover ? _items[_hover] : null, p));
            }
            base.OnMouseLeftButtonDown(e);
        }

        private void DrawTooltip(DrawingContext dc)
        {
            if (!_tipVisible) return;
            var size = ChartKit.MeasureTooltip(this, _tipTitle, _tipRows);
            ChartKit.DrawTooltip(dc, this, new Rect(_tipPos, size), _tipTitle, _tipRows,
                TextBrush ?? Brushes.Black, TooltipBackground ?? Brushes.White, TooltipBorderBrush ?? Brushes.LightGray);
        }
    }
}
