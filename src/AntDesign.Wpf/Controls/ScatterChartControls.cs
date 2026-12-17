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
    /// <summary>
    /// 散点图 / 气泡图。对标 Ant Design Charts 的 Scatter：X/Y 数值轴、按类别着色、按字段映射气泡大小、
    /// 多形状标记、单变量分布（只给 X 时 Y 用抖动）、叠加线性趋势线、图例筛选、最近点提示、点击取值。
    /// <para>English: WPF implementation of the antd Scatter Chart component.</para></summary>
    public sealed class AntScatterChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntScatterChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, OnVisual);
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntScatterChart)d).Rebuild();
        private static void OnVisual(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntScatterChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty XFieldProperty = Reg("XField", "x", OnData);
        public static readonly DependencyProperty YFieldProperty = Reg("YField", "y", OnData);
        public static readonly DependencyProperty ColorFieldProperty = Reg("ColorField", string.Empty, OnData);
        public static readonly DependencyProperty SizeFieldProperty = Reg("SizeField", string.Empty, OnData);
        public static readonly DependencyProperty ShapeFieldProperty = Reg("ShapeField", string.Empty, OnData);
        public static readonly DependencyProperty PointSizeProperty = RegV("PointSize", 6d);
        public static readonly DependencyProperty BubbleScaleProperty = RegV("BubbleScale", 1d);
        /// <summary>气泡大小按对数映射，长尾分布（人口、死亡人数）不会把小值压成一个点。</summary>
        public static readonly DependencyProperty SizeLogProperty = RegV("SizeLog", false);
        /// <summary>按数值着色：把 ColorField 当连续数值，用色阶映射（对标「按值着色」）。</summary>
        public static readonly DependencyProperty ColorByValueProperty = RegV("ColorByValue", false);
        /// <summary>堆叠散点：同一 X 上的点按 Y 累加后堆起来，模拟 stack: true。</summary>
        public static readonly DependencyProperty StackProperty = RegV("Stack", false);
        public static readonly DependencyProperty ShapeProperty = RegV("Shape", PointShape.Circle);
        public static readonly DependencyProperty ShowTrendLineProperty = RegV("ShowTrendLine", false);
        public static readonly DependencyProperty JitterProperty = RegV("Jitter", false);
        public static readonly DependencyProperty ZeroLineProperty = RegV("ZeroLine", false);
        public static readonly DependencyProperty XFormatProperty = RegV("XFormat", string.Empty);
        public static readonly DependencyProperty YFormatProperty = RegV("YFormat", string.Empty);
        public static readonly DependencyProperty XTitleProperty = RegV("XTitle", string.Empty);
        public static readonly DependencyProperty YTitleProperty = RegV("YTitle", string.Empty);
        public static readonly DependencyProperty LabelFieldProperty = RegV("LabelField", string.Empty);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", false);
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
        public static readonly DependencyProperty TooltipBackgroundProperty = RegV<Brush?>("TooltipBackground", null);
        public static readonly DependencyProperty TooltipBorderBrushProperty = RegV<Brush?>("TooltipBorderBrush", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 XField。<para>English: Gets or sets the XField value.</para></summary>
        public string XField { get => (string)GetValue(XFieldProperty); set => SetValue(XFieldProperty, value); }
        /// <summary>为空时是单变量散点：Y 用随机抖动表示分布。</summary>
        public string YField { get => (string)GetValue(YFieldProperty); set => SetValue(YFieldProperty, value); }
        /// <summary>获取或设置 ColorField。<para>English: Gets or sets the ColorField value.</para></summary>
        public string ColorField { get => (string)GetValue(ColorFieldProperty); set => SetValue(ColorFieldProperty, value); }
        /// <summary>获取或设置 SizeField。<para>English: Gets or sets the SizeField value.</para></summary>
        public string SizeField { get => (string)GetValue(SizeFieldProperty); set => SetValue(SizeFieldProperty, value); }
        /// <summary>获取或设置 ShapeField。<para>English: Gets or sets the ShapeField value.</para></summary>
        public string ShapeField { get => (string)GetValue(ShapeFieldProperty); set => SetValue(ShapeFieldProperty, value); }
        /// <summary>获取或设置 PointSize。<para>English: Gets or sets the PointSize value.</para></summary>
        public double PointSize { get => (double)GetValue(PointSizeProperty); set => SetValue(PointSizeProperty, value); }
        /// <summary>获取或设置 ColorByValue。<para>English: Gets or sets the ColorByValue value.</para></summary>
        public bool ColorByValue { get => (bool)GetValue(ColorByValueProperty); set => SetValue(ColorByValueProperty, value); }
        /// <summary>气泡大小的最大半径（像素）。</summary>
        public double BubbleScale { get => (double)GetValue(BubbleScaleProperty); set => SetValue(BubbleScaleProperty, value); }
        /// <summary>获取或设置 SizeLog。<para>English: Gets or sets the SizeLog value.</para></summary>
        public bool SizeLog { get => (bool)GetValue(SizeLogProperty); set => SetValue(SizeLogProperty, value); }
        /// <summary>获取或设置 Stack。<para>English: Gets or sets the Stack value.</para></summary>
        public bool Stack { get => (bool)GetValue(StackProperty); set => SetValue(StackProperty, value); }
        /// <summary>形状。<para>English: Gets or sets the Shape value.</para></summary>
        public PointShape Shape { get => (PointShape)GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
        /// <summary>获取或设置 ShowTrendLine。<para>English: Gets or sets the ShowTrendLine value.</para></summary>
        public bool ShowTrendLine { get => (bool)GetValue(ShowTrendLineProperty); set => SetValue(ShowTrendLineProperty, value); }
        /// <summary>获取或设置 Jitter。<para>English: Gets or sets the Jitter value.</para></summary>
        public bool Jitter { get => (bool)GetValue(JitterProperty); set => SetValue(JitterProperty, value); }
        /// <summary>获取或设置 ZeroLine。<para>English: Gets or sets the ZeroLine value.</para></summary>
        public bool ZeroLine { get => (bool)GetValue(ZeroLineProperty); set => SetValue(ZeroLineProperty, value); }
        /// <summary>获取或设置 LabelField。<para>English: Gets or sets the LabelField value.</para></summary>
        public string LabelField { get => (string)GetValue(LabelFieldProperty); set => SetValue(LabelFieldProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 XFormat。<para>English: Gets or sets the XFormat value.</para></summary>
        public string XFormat { get => (string)GetValue(XFormatProperty); set => SetValue(XFormatProperty, value); }
        /// <summary>获取或设置 YFormat。<para>English: Gets or sets the YFormat value.</para></summary>
        public string YFormat { get => (string)GetValue(YFormatProperty); set => SetValue(YFormatProperty, value); }
        /// <summary>获取或设置 XTitle。<para>English: Gets or sets the XTitle value.</para></summary>
        public string XTitle { get => (string)GetValue(XTitleProperty); set => SetValue(XTitleProperty, value); }
        /// <summary>获取或设置 YTitle。<para>English: Gets or sets the YTitle value.</para></summary>
        public string YTitle { get => (string)GetValue(YTitleProperty); set => SetValue(YTitleProperty, value); }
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
            "ElementClick", RoutingStrategy.Bubble, typeof(EventHandler<ChartClickEventArgs>), typeof(AntScatterChart));

        private sealed class Pt
        {
            public double X, Y, R, Value;
            public Brush Brush = Brushes.SteelBlue;
            public PointShape Shape;
            public string Category = string.Empty;
            public object Item = null!;
            public bool Visible = true;
            public string Label = string.Empty;
        }

        private readonly List<Pt> _pts = new();
        private readonly List<(string Name, Brush Brush)> _legend = new();
        private readonly HashSet<string> _hidden = new();
        private readonly ChartAnimation _anim;
        private Rect _plot;
        private double _xMin, _xMax, _yMin, _yMax;
        private double _cMin = double.NaN, _cMax = double.NaN;

        /// <summary>0~1 的连续色阶：蓝 → 黄 → 红。</summary>
        private static Color Lerp(Color a, Color b, double t) => Color.FromRgb(
            (byte)(a.R + (b.R - a.R) * t), (byte)(a.G + (b.G - a.G) * t), (byte)(a.B + (b.B - a.B) * t));

        internal static Brush Ramp(double t)
        {
            t = Math.Clamp(t, 0, 1);
            var blue = Color.FromRgb(0x5B, 0x8F, 0xF9);
            var yellow = Color.FromRgb(0xF6, 0xBD, 0x16);
            var red = Color.FromRgb(0xE8, 0x68, 0x4A);
            var c = t < 0.5 ? Lerp(blue, yellow, t * 2) : Lerp(yellow, red, (t - 0.5) * 2);
            var br = new SolidColorBrush(c); br.Freeze(); return br;
        }
        private int _hover = -1;
        private readonly List<(string Name, Rect Rect)> _legendHits = new();
        private Point _tipPos;
        private bool _tipVisible;
        private string _tipTitle = string.Empty;
        private List<(Brush, string, string)> _tipRows = new();

        public AntScatterChart()
        {
            _anim = new ChartAnimation(InvalidateVisual);
            Loaded += (_, _) => Rebuild();
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
            SetResourceReference(TooltipBackgroundProperty, "AntBgElevatedBrush");
            SetResourceReference(TooltipBorderBrushProperty, "AntBorderSecondaryBrush");
        }

        public void ChangeData(IEnumerable? data) => Data = data;

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        private void Rebuild()
        {
            _pts.Clear(); _legend.Clear(); _legendHits.Clear();
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            var palette = ChartKit.ResolvePalette(Palette);
            var colorMap = new Dictionary<string, Brush>();
            _cMin = double.NaN; _cMax = double.NaN;
            var rnd = new Random(3);
            bool single = string.IsNullOrWhiteSpace(YField);
            double maxSize = 0;

            foreach (var r in rows)
            {
                double x = ChartKit.ToDouble(ChartKit.GetField(r, XField));
                if (double.IsNaN(x)) continue;
                double y = single ? (rnd.NextDouble() - 0.5) * (Jitter ? 1 : 0.0001) : ChartKit.ToDouble(ChartKit.GetField(r, YField));
                if (double.IsNaN(y)) continue;
                var p = new Pt { X = x, Y = y, R = PointSize / 2, Item = r };
                if (ColorByValue && !string.IsNullOrWhiteSpace(ColorField))
                {
                    double cv = ChartKit.ToDouble(ChartKit.GetField(r, ColorField));
                    p.Category = ChartKit.Label(ChartKit.GetField(r, ColorField));
                    p.Value = double.IsNaN(cv) ? 0 : cv;
                    if (double.IsNaN(cv)) { if (double.IsNaN(_cMin)) _cMin = 0; _cMax = Math.Max(_cMax, 0); }
                    else { _cMin = double.IsNaN(_cMin) ? cv : Math.Min(_cMin, cv); _cMax = double.IsNaN(_cMax) ? cv : Math.Max(_cMax, cv); }
                    p.Brush = Ramp(0.5);
                }
                else if (!string.IsNullOrWhiteSpace(ColorField))
                {
                    p.Category = ChartKit.Label(ChartKit.GetField(r, ColorField));
                    if (!colorMap.ContainsKey(p.Category)) colorMap[p.Category] = palette[colorMap.Count % palette.Count];
                    p.Brush = colorMap[p.Category];
                }
                else p.Brush = palette[0];
                if (!string.IsNullOrWhiteSpace(SizeField))
                {
                    var s = ChartKit.ToDouble(ChartKit.GetField(r, SizeField));
                    if (!double.IsNaN(s)) { p.R = Math.Abs(s); maxSize = Math.Max(maxSize, p.R); }
                }
                if (!string.IsNullOrWhiteSpace(ShapeField) && Enum.TryParse(ChartKit.Label(ChartKit.GetField(r, ShapeField)), true, out PointShape sh)) p.Shape = sh;
                else p.Shape = Shape;
                _pts.Add(p);
            }
            if (maxSize > 0)
            {
                double sizeMax = SizeLog ? Math.Log(1 + maxSize) : maxSize;
                foreach (var p in _pts)
                    p.R = SizeLog
                        ? 3 + Math.Log(1 + p.R) / Math.Max(1e-9, sizeMax) * BubbleScale * 12
                        : 3 + Math.Sqrt(p.R / Math.Max(1e-9, sizeMax)) * BubbleScale * 12;
            }

            // 堆叠散点：同一 X 的点依次向上累加
            if (Stack)
            {
                foreach (var g in _pts.GroupBy(p => p.X))
                {
                    double cum = 0;
                    foreach (var p in g) { p.Y = cum + p.Y; cum = p.Y; }
                }
            }

            if (ColorByValue && !string.IsNullOrWhiteSpace(ColorField))
            {
                double span0 = Math.Max(1e-9, _cMax - _cMin);
                foreach (var p in _pts) p.Brush = Ramp((p.Value - _cMin) / span0);
            }
            foreach (var kv in colorMap) _legend.Add((kv.Key, kv.Value));

            var xs = _pts.Select(p => p.X).ToList(); var ys = _pts.Select(p => p.Y).ToList();
            var xticks = ChartKit.Ticks(xs.Count == 0 ? 0 : xs.Min(), xs.Count == 0 ? 1 : xs.Max(), 6);
            var yticks = ChartKit.Ticks(ys.Count == 0 ? 0 : ys.Min(), ys.Count == 0 ? 1 : ys.Max(), 5);
            _xMin = xticks[0]; _xMax = xticks[^1]; _yMin = yticks[0]; _yMax = yticks[^1];
            if (ZeroLine) { _xMin = Math.Min(0, _xMin); _xMax = Math.Max(0, _xMax); _yMin = Math.Min(0, _yMin); _yMax = Math.Max(0, _yMax); }

            _anim.Duration = AnimationDuration; _anim.Enabled = Animate; _anim.Start();
            InvalidateVisual();
        }

        private double XPos(double v) => _plot.Left + (v - _xMin) / Math.Max(1e-9, _xMax - _xMin) * _plot.Width;
        private double YPos(double v) => _plot.Bottom - (v - _yMin) / Math.Max(1e-9, _yMax - _yMin) * _plot.Height;

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            _legendHits.Clear();

            double margin = ChartMargin;
            double y = margin;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, TextBrush ?? Brushes.Black, true), new Point(margin, y)); y += 24; }
            if (!string.IsNullOrEmpty(Subtitle)) { dc.DrawText(ChartKit.Text(this, Subtitle, 12, SecondaryTextBrush ?? Brushes.Gray), new Point(margin, y)); y += 18; }
            if (ShowLegend && _legend.Count > 1)
            {
                double x = margin;
                foreach (var (name, brush) in _legend)
                {
                    bool on = !_hidden.Contains(name);
                    var ft = ChartKit.Text(this, name, 12, on ? (TextBrush ?? Brushes.Black) : (SecondaryTextBrush ?? Brushes.Gray));
                    if (x + 14 + ft.Width > w - margin) break;
                    DrawMarker(dc, brush, on ? Shape : PointShape.Circle, x + 5, y + 8, 5, !on);
                    dc.DrawText(ft, new Point(x + 14, y));
                    _legendHits.Add((name, new Rect(x, y - 2, 14 + ft.Width + 4, 20)));
                    x += 14 + ft.Width + 18;
                }
                y += 26;
            }

            double labelW = 0;
            foreach (var t in ChartKit.Ticks(_yMin, _yMax, 5)) labelW = Math.Max(labelW, ChartKit.Text(this, ChartKit.Format(YFormat, t), 11, Brushes.Gray).Width);
            double bottom = string.IsNullOrEmpty(XTitle) ? 24 : 42;
            double left = margin + labelW + 10 + (string.IsNullOrEmpty(YTitle) ? 0 : 16);
            _plot = new Rect(left, y + 4, Math.Max(1, w - margin - left), Math.Max(1, h - margin - bottom - y - 4));

            if (_pts.Count == 0)
            {
                var ft = ChartKit.Text(this, "暂无数据", 13, SecondaryTextBrush ?? Brushes.Gray);
                dc.DrawText(ft, new Point(w / 2 - ft.Width / 2, h / 2));
                return;
            }

            var gridPen = new Pen(GridBrush ?? Brushes.LightGray, 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
            if (gridPen.CanFreeze) gridPen.Freeze();
            foreach (var t in ChartKit.Ticks(_xMin, _xMax, 6))
            {
                double px = XPos(t);
                dc.DrawLine(gridPen, new Point(px, _plot.Top), new Point(px, _plot.Bottom));
                var ft = ChartKit.Text(this, ChartKit.Format(XFormat, t), 11, SecondaryTextBrush ?? Brushes.Gray);
                dc.DrawText(ft, new Point(px - ft.Width / 2, _plot.Bottom + 6));
            }
            foreach (var t in ChartKit.Ticks(_yMin, _yMax, 5))
            {
                double py = YPos(t);
                dc.DrawLine(gridPen, new Point(_plot.Left, py), new Point(_plot.Right, py));
                var ft = ChartKit.Text(this, ChartKit.Format(YFormat, t), 11, SecondaryTextBrush ?? Brushes.Gray);
                dc.DrawText(ft, new Point(_plot.Left - 6 - ft.Width, py - ft.Height / 2));
            }
            if (ZeroLine)
            {
                var zeroPen = new Pen(SecondaryTextBrush ?? Brushes.Gray, 1) { DashStyle = new DashStyle(new double[] { 4, 3 }, 0) };
                if (zeroPen.CanFreeze) zeroPen.Freeze();
                if (_yMin <= 0 && _yMax >= 0) dc.DrawLine(zeroPen, new Point(_plot.Left, YPos(0)), new Point(_plot.Right, YPos(0)));
                if (_xMin <= 0 && _xMax >= 0) dc.DrawLine(zeroPen, new Point(XPos(0), _plot.Top), new Point(XPos(0), _plot.Bottom));
            }
            if (!string.IsNullOrEmpty(XTitle))
                dc.DrawText(ChartKit.Text(this, XTitle, 11, SecondaryTextBrush ?? Brushes.Gray), new Point(_plot.Left + _plot.Width / 2 - 20, _plot.Bottom + 24));
            if (!string.IsNullOrEmpty(YTitle))
            {
                var ft = ChartKit.Text(this, YTitle, 11, SecondaryTextBrush ?? Brushes.Gray);
                dc.PushTransform(new RotateTransform(-90));
                dc.DrawText(ft, new Point(-(_plot.Top + _plot.Height / 2 + ft.Width / 2), margin));
                dc.Pop();
            }

            if (ColorByValue && !string.IsNullOrWhiteSpace(ColorField) && !double.IsNaN(_cMin))
            {
                double bw0 = 110, bx = _plot.Right - bw0 - 12, by = _plot.Top + 10;
                var grad = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
                grad.GradientStops.Add(new GradientStop(Color.FromRgb(0x5B, 0x8F, 0xF9), 0));
                grad.GradientStops.Add(new GradientStop(Color.FromRgb(0xF6, 0xBD, 0x16), 0.5));
                grad.GradientStops.Add(new GradientStop(Color.FromRgb(0xE8, 0x68, 0x4A), 1));
                grad.Freeze();
                dc.DrawRoundedRectangle(grad, null, new Rect(bx, by, bw0, 8), 3, 3);
                var lo = ChartKit.Text(this, ChartKit.Number(_cMin), 10, SecondaryTextBrush ?? Brushes.Gray);
                var hi = ChartKit.Text(this, ChartKit.Number(_cMax), 10, SecondaryTextBrush ?? Brushes.Gray);
                dc.DrawText(lo, new Point(bx, by + 12));
                dc.DrawText(hi, new Point(bx + bw0 - hi.Width, by + 12));
                var cf = ChartKit.Text(this, ColorField, 10, SecondaryTextBrush ?? Brushes.Gray);
                dc.DrawText(cf, new Point(bx + (bw0 - cf.Width) / 2, by - cf.Height - 3));
            }

            dc.PushClip(new RectangleGeometry(_plot));
            double g = _anim.Progress;
            foreach (var p in _pts)
            {
                if (_hidden.Contains(p.Category)) continue;
                bool dim = _hover >= 0 && _pts[_hover] != p;
                var c = new Point(XPos(p.X), YPos(p.Y));
                var brush = dim ? ChartKit.WithOpacity(p.Brush, 0.3) : ChartKit.WithOpacity(p.Brush, 0.85);
                DrawMarker(dc, brush, p.Shape, c.X, c.Y, p.R * (0.3 + 0.7 * g), false, _pts.IndexOf(p) == _hover);
                if (ShowLabel)
                {
                    var lab = ChartKit.Label(ChartKit.GetField(p.Item, LabelField));
                    if (lab.Length > 0)
                    {
                        var lf = ChartKit.Text(this, lab, 10, SecondaryTextBrush ?? Brushes.Gray);
                        dc.DrawText(lf, new Point(c.X - lf.Width / 2, c.Y - p.R - lf.Height - 2));
                    }
                }
            }
            if (ShowTrendLine && _pts.Count >= 2)
            {
                var vis = _pts.Where(p => !_hidden.Contains(p.Category)).ToList();
                if (vis.Count >= 2)
                {
                    double mx = vis.Average(p => p.X), my = vis.Average(p => p.Y);
                    double num = vis.Sum(p => (p.X - mx) * (p.Y - my)), den = vis.Sum(p => (p.X - mx) * (p.X - mx));
                    if (den != 0)
                    {
                        double k = num / den, b = my - k * mx;
                        var pen = new Pen(SecondaryTextBrush ?? Brushes.Gray, 1.5) { DashStyle = new DashStyle(new double[] { 6, 4 }, 0) };
                        if (pen.CanFreeze) pen.Freeze();
                        dc.DrawLine(pen, new Point(XPos(_xMin), YPos(k * _xMin + b)), new Point(XPos(_xMax), YPos(k * _xMax + b)));
                    }
                }
            }
            dc.Pop();
            DrawTooltip(dc);
        }

        private static void DrawMarker(DrawingContext dc, Brush brush, PointShape shape, double x, double y, double r, bool faded = false, bool ring = false)
        {
            var b = faded ? ChartKit.WithOpacity(brush, 0.3) : brush;
            if (ring)
            {
                var ringPen = new Pen(ChartKit.Adjust(b, 0.4), 2);
                if (ringPen.CanFreeze) ringPen.Freeze();
                dc.DrawEllipse(null, ringPen, new Point(x, y), r + 3, r + 3);
            }
            switch (shape)
            {
                case PointShape.Square:
                    dc.DrawRectangle(b, null, new Rect(x - r, y - r, r * 2, r * 2));
                    break;
                case PointShape.Diamond:
                    {
                        var g = new StreamGeometry();
                        using (var ctx = g.Open())
                        {
                            ctx.BeginFigure(new Point(x, y - r), true, true);
                            ctx.LineTo(new Point(x + r, y), true, false);
                            ctx.LineTo(new Point(x, y + r), true, false);
                            ctx.LineTo(new Point(x - r, y), true, false);
                        }
                        g.Freeze(); dc.DrawGeometry(b, null, g);
                        break;
                    }
                case PointShape.Triangle:
                    {
                        var g = new StreamGeometry();
                        using (var ctx = g.Open())
                        {
                            ctx.BeginFigure(new Point(x, y - r), true, true);
                            ctx.LineTo(new Point(x + r, y + r * 0.8), true, false);
                            ctx.LineTo(new Point(x - r, y + r * 0.8), true, false);
                        }
                        g.Freeze(); dc.DrawGeometry(b, null, g);
                        break;
                    }
                case PointShape.Cross:
                    {
                        var pen = new Pen(b, 2);
                        if (pen.CanFreeze) pen.Freeze();
                        dc.DrawLine(pen, new Point(x - r, y - r), new Point(x + r, y + r));
                        dc.DrawLine(pen, new Point(x - r, y + r), new Point(x + r, y - r));
                        break;
                    }
                case PointShape.Line:
                    {
                        var pen = new Pen(b, 2);
                        if (pen.CanFreeze) pen.Freeze();
                        dc.DrawLine(pen, new Point(x - r * 1.5, y), new Point(x + r * 1.5, y));
                        break;
                    }
                default:
                    dc.DrawEllipse(b, null, new Point(x, y), r, r);
                    break;
            }
        }

        protected override void OnMouseLeave(MouseEventArgs e) { _hover = -1; _tipVisible = false; InvalidateVisual(); base.OnMouseLeave(e); }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            var p = e.GetPosition(this);
            int best = -1; double bestD = 144;
            for (int i = 0; i < _pts.Count; i++)
            {
                if (_hidden.Contains(_pts[i].Category)) continue;
                double d = Math.Sqrt(Math.Pow(XPos(_pts[i].X) - p.X, 2) + Math.Pow(YPos(_pts[i].Y) - p.Y, 2));
                if (d < bestD) { bestD = d; best = i; }
            }
            if (best != _hover)
            {
                _hover = best; _tipVisible = false;
                if (best >= 0)
                {
                    var pt = _pts[best];
                    _tipTitle = pt.Category == string.Empty ? "数据点" : pt.Category;
                    _tipRows = new List<(Brush, string, string)>
                    {
                        (pt.Brush, ChartKit.Label(ChartKit.GetField(pt.Item, XField)), ChartKit.Format(XFormat, pt.X)),
                        (pt.Brush, string.IsNullOrWhiteSpace(YField) ? "分布" : ChartKit.Label(ChartKit.GetField(pt.Item, YField)), ChartKit.Format(YFormat, pt.Y))
                    };
                    _tipVisible = ShowTooltip;
                }
            }
            if (_tipVisible) _tipPos = ChartKit.PlaceTooltip(p, ChartKit.MeasureTooltip(this, _tipTitle, _tipRows), ActualWidth, ActualHeight);
            InvalidateVisual();
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            var p = e.GetPosition(this);
            foreach (var (name, rect) in _legendHits)
                if (rect.Contains(p)) { if (!_hidden.Remove(name)) _hidden.Add(name); InvalidateVisual(); return; }
            if (_hover >= 0)
            {
                var pt = _pts[_hover];
                RaiseEvent(new ChartClickEventArgs(ElementClickEvent, this, pt.X, ChartKit.Format(XFormat, pt.X),
                    new[] { new ChartDataPoint(pt.Category, pt.Y, pt.Item) }, pt.Item, p));
            }
            base.OnMouseLeftButtonDown(e);
        }

        private void DrawTooltip(DrawingContext dc)
        {
            if (!_tipVisible) return;
            ChartKit.DrawTooltip(dc, this, new Rect(_tipPos, ChartKit.MeasureTooltip(this, _tipTitle, _tipRows)), _tipTitle, _tipRows,
                TextBrush ?? Brushes.Black, TooltipBackground ?? Brushes.White, TooltipBorderBrush ?? Brushes.LightGray);
        }
    }
}
