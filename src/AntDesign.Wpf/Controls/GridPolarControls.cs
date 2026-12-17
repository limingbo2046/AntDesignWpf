using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    // ==================== 热力图 ====================

    public enum HeatmapShape { Rect, Circle, Triangle, Diamond, Hexagon }

    /// <summary>热力图：X/Y 两维类别 + 数值映射颜色（可选大小），支持方块 / 圆点两种标记和日历模式。<para>English: WPF implementation of the antd Heatmap component.</para></summary>
    public sealed class AntHeatmap : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntHeatmap),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntHeatmap)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntHeatmap)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty XFieldProperty = Reg("XField", "x", OnData);
        public static readonly DependencyProperty YFieldProperty = Reg("YField", "y", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty ShapeProperty = RegV("Shape", HeatmapShape.Rect);
        public static readonly DependencyProperty SizeByValueProperty = RegV("SizeByValue", false);
        public static readonly DependencyProperty LowBrushProperty = RegV<Brush?>("LowBrush", null);
        public static readonly DependencyProperty HighBrushProperty = RegV<Brush?>("HighBrush", null);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 XField。<para>English: Gets or sets the XField value.</para></summary>
        public string XField { get => (string)GetValue(XFieldProperty); set => SetValue(XFieldProperty, value); }
        /// <summary>获取或设置 YField。<para>English: Gets or sets the YField value.</para></summary>
        public string YField { get => (string)GetValue(YFieldProperty); set => SetValue(YFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>形状。<para>English: Gets or sets the Shape value.</para></summary>
        public HeatmapShape Shape { get => (HeatmapShape)GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
        /// <summary>获取或设置 SizeByValue。<para>English: Gets or sets the SizeByValue value.</para></summary>
        public bool SizeByValue { get => (bool)GetValue(SizeByValueProperty); set => SetValue(SizeByValueProperty, value); }
        /// <summary>获取或设置 LowBrush。<para>English: Gets or sets the LowBrush value.</para></summary>
        public Brush? LowBrush { get => (Brush?)GetValue(LowBrushProperty); set => SetValue(LowBrushProperty, value); }
        /// <summary>获取或设置 HighBrush。<para>English: Gets or sets the HighBrush value.</para></summary>
        public Brush? HighBrush { get => (Brush?)GetValue(HighBrushProperty); set => SetValue(HighBrushProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }

        public AntHeatmap()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            double y0 = 10;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(16, y0)); y0 += 28; }

            var cells = rows.Select(r => (X: ChartKit.Label(ChartKit.GetField(r, XField)), Y: ChartKit.Label(ChartKit.GetField(r, YField)),
                V: ChartKit.ToDouble(ChartKit.GetField(r, ValueField)))).Where(c => !double.IsNaN(c.V)).ToList();
            if (cells.Count == 0) return;
            var xs = cells.Select(c => c.X).Distinct().ToList();
            var ys = cells.Select(c => c.Y).Distinct().ToList();
            double vmin = cells.Min(c => c.V), vmax = Math.Max(cells.Max(c => c.V), vmin + 1e-9);
            var low = (LowBrush as SolidColorBrush)?.Color ?? Color.FromRgb(0xBA, 0xE7, 0xFF);
            var high = (HighBrush as SolidColorBrush)?.Color ?? Color.FromRgb(0x18, 0x90, 0xFF);

            double labelW = Math.Min(100, ys.Max(s => ChartKit.Text(this, s, 11, sub).Width) + 8);
            var plot = new Rect(16 + labelW, y0 + 4, Math.Max(1, w - 32 - labelW), Math.Max(1, h - y0 - 40));
            double cw = plot.Width / Math.Max(1, xs.Count), ch = plot.Height / Math.Max(1, ys.Count);

            for (int i = 0; i < ys.Count; i++)
            {
                var ft = ChartKit.Text(this, ys[i], 11, sub);
                dc.DrawText(ft, new Point(plot.Left - 6 - ft.Width, plot.Top + i * ch + (ch - ft.Height) / 2));
            }
            int step = Math.Max(1, (int)Math.Ceiling(xs.Count * 40.0 / Math.Max(1, plot.Width)));
            for (int i = 0; i < xs.Count; i += step)
            {
                var ft = ChartKit.Text(this, xs[i], 11, sub);
                dc.DrawText(ft, new Point(plot.Left + i * cw + (cw - ft.Width) / 2, plot.Bottom + 6));
            }

            foreach (var c in cells)
            {
                int xi = xs.IndexOf(c.X), yi = ys.IndexOf(c.Y);
                double t = (c.V - vmin) / (vmax - vmin);
                var color = Color.FromRgb((byte)(low.R + (high.R - low.R) * t), (byte)(low.G + (high.G - low.G) * t), (byte)(low.B + (high.B - low.B) * t));
                var brush = new SolidColorBrush(color); brush.Freeze();
                double cx = plot.Left + xi * cw + cw / 2, cy = plot.Top + yi * ch + ch / 2;
                if (Shape == HeatmapShape.Circle)
                {
                    double r = (SizeByValue ? 0.25 + 0.7 * t : 0.7) * Math.Min(cw, ch) / 2;
                    dc.DrawEllipse(brush, null, new Point(cx, cy), r, r);
                }
                else if (Shape == HeatmapShape.Triangle || Shape == HeatmapShape.Diamond || Shape == HeatmapShape.Hexagon)
                {
                    double r = (SizeByValue ? 0.3 + 0.65 * t : 0.92) * Math.Min(cw, ch) / 2;
                    var geo = new StreamGeometry();
                    using (var ctx = geo.Open())
                    {
                        int sides = Shape == HeatmapShape.Triangle ? 3 : Shape == HeatmapShape.Diamond ? 4 : 6;
                        double start = Shape == HeatmapShape.Triangle ? -90 : Shape == HeatmapShape.Diamond ? -90 : -90;
                        for (int k = 0; k < sides; k++)
                        {
                            double a = (start + 360.0 / sides * k) * Math.PI / 180;
                            var pt = new Point(cx + Math.Cos(a) * r, cy + Math.Sin(a) * r);
                            if (k == 0) ctx.BeginFigure(pt, true, true); else ctx.LineTo(pt, true, false);
                        }
                    }
                    geo.Freeze();
                    dc.DrawGeometry(brush, null, geo);
                }
                else
                {
                    double s = SizeByValue ? 0.3 + 0.65 * t : 1;
                    var rect = new Rect(cx - cw * s / 2, cy - ch * s / 2, cw * s, ch * s);
                    dc.DrawRoundedRectangle(brush, null, rect, 2, 2);
                }
            }
        }
    }

    // ==================== 直方图 ====================

    /// <summary>直方图：按 BinCount 自动等宽分箱（或 BinWidth 指定组距），统计频数画柱，可按 ColorField 分组堆叠。<para>English: WPF implementation of the antd Histogram component.</para></summary>
    public sealed class AntHistogram : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntHistogram),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntHistogram)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntHistogram)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty ColorFieldProperty = Reg("ColorField", string.Empty, OnData);
        public static readonly DependencyProperty BinCountProperty = RegV("BinCount", 10);
        public static readonly DependencyProperty BinWidthProperty = RegV("BinWidth", double.NaN);
        public static readonly DependencyProperty StackProperty = RegV("Stack", false);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", true);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty GridBrushProperty = RegV<Brush?>("GridBrush", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>获取或设置 ColorField。<para>English: Gets or sets the ColorField value.</para></summary>
        public string ColorField { get => (string)GetValue(ColorFieldProperty); set => SetValue(ColorFieldProperty, value); }
        /// <summary>获取或设置 BinCount。<para>English: Gets or sets the BinCount value.</para></summary>
        public int BinCount { get => (int)GetValue(BinCountProperty); set => SetValue(BinCountProperty, value); }
        /// <summary>获取或设置 BinWidth。<para>English: Gets or sets the BinWidth value.</para></summary>
        public double BinWidth { get => (double)GetValue(BinWidthProperty); set => SetValue(BinWidthProperty, value); }
        /// <summary>获取或设置 Stack。<para>English: Gets or sets the Stack value.</para></summary>
        public bool Stack { get => (bool)GetValue(StackProperty); set => SetValue(StackProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }
        /// <summary>获取或设置 GridBrush。<para>English: Gets or sets the GridBrush value.</para></summary>
        public Brush? GridBrush { get => (Brush?)GetValue(GridBrushProperty); set => SetValue(GridBrushProperty, value); }

        public AntHistogram()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            double y0 = 10;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(16, y0)); y0 += 28; }

            var values = rows.Select(r => ChartKit.ToDouble(ChartKit.GetField(r, ValueField))).Where(v => !double.IsNaN(v)).ToList();
            if (values.Count == 0) return;
            double min = values.Min(), max = values.Max();
            double width = double.IsNaN(BinWidth) ? Math.Max(1e-9, (max - min) / Math.Max(1, BinCount)) : BinWidth;
            int bins = Math.Max(1, (int)Math.Ceiling((max - min) / width - 1e-9));
            var groups = new Dictionary<string, int[]>();
            var palette = ChartKit.ResolvePalette(Palette);
            var order = new List<string>();
            foreach (var r in rows)
            {
                double v = ChartKit.ToDouble(ChartKit.GetField(r, ValueField));
                if (double.IsNaN(v)) continue;
                string g = string.IsNullOrEmpty(ColorField) ? "频数" : ChartKit.Label(ChartKit.GetField(r, ColorField));
                if (!groups.ContainsKey(g)) { groups[g] = new int[bins]; order.Add(g); }
                int b = Math.Min(bins - 1, Math.Max(0, (int)Math.Floor((v - min) / width)));
                groups[g][b]++;
            }
            int totalMax = 0;
            for (int b = 0; b < bins; b++)
            {
                int s = 0; foreach (var g in order) s += groups[g][b];
                totalMax = Math.Max(totalMax, s);
            }
            var ticks = ChartKit.Ticks(0, Math.Max(1, totalMax), 5);
            var plot = new Rect(50, y0 + 4, Math.Max(1, w - 70), Math.Max(1, h - y0 - 40));
            double Y(double v) => plot.Bottom - v / Math.Max(1e-9, ticks[^1]) * plot.Height;
            var gridPen = new Pen(GridBrush ?? Brushes.LightGray, 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
            if (gridPen.CanFreeze) gridPen.Freeze();
            foreach (var t in ticks)
            {
                dc.DrawLine(gridPen, new Point(plot.Left, Y(t)), new Point(plot.Right, Y(t)));
                var ft = ChartKit.Text(this, ChartKit.Number(t), 11, sub);
                dc.DrawText(ft, new Point(plot.Left - 6 - ft.Width, Y(t) - ft.Height / 2));
            }
            double bw = plot.Width / bins;
            for (int b = 0; b < bins; b++)
            {
                double cum = 0;
                for (int k = 0; k < order.Count; k++)
                {
                    int c = groups[order[k]][b];
                    var x = plot.Left + b * bw;
                    var brush = palette[k % palette.Count];
                    if (Stack)
                    {
                        dc.DrawRectangle(ChartKit.WithOpacity(brush, 0.85), null, new Rect(x + 1, Y(cum + c), bw - 2, Math.Max(0, Y(cum) - Y(cum + c))));
                        cum += c;
                    }
                    else
                    {
                        double gw = (bw - 2) / Math.Max(1, order.Count);
                        dc.DrawRectangle(ChartKit.WithOpacity(brush, 0.85), null, new Rect(x + 1 + k * gw, Y(c), Math.Max(1, gw - 1), Math.Max(0, plot.Bottom - Y(c))));
                    }
                }
                int total = order.Sum(g => groups[g][b]);
                if (ShowLabel && total > 0)
                {
                    var ft = ChartKit.Text(this, total.ToString(CultureInfo.CurrentCulture), 10, text, true);
                    dc.DrawText(ft, new Point(plot.Left + b * bw + bw / 2 - ft.Width / 2, Y(total) - ft.Height - 2));
                }
                if (b % Math.Max(1, bins / 8) == 0)
                {
                    var ft = ChartKit.Text(this, (min + b * width).ToString("0.##", CultureInfo.CurrentCulture), 11, sub);
                    dc.DrawText(ft, new Point(plot.Left + b * bw - ft.Width / 2, plot.Bottom + 6));
                }
            }
            if (order.Count > 1)
            {
                double x = plot.Left;
                foreach (var g in order)
                {
                    var brush = palette[order.IndexOf(g) % palette.Count];
                    dc.DrawRectangle(brush, null, new Rect(x, y0, 10, 10));
                    var ft = ChartKit.Text(this, g, 12, text);
                    dc.DrawText(ft, new Point(x + 14, y0 - 2));
                    x += 14 + ft.Width + 16;
                }
            }
        }
    }

    // ==================== 雷达图 ====================

    /// <summary>雷达图：多维轴 + 多边形/圆形网格，多系列叠加，支持平滑轮廓与分层底色。<para>English: WPF implementation of the antd Radar Chart component.</para></summary>
    public sealed class AntRadarChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntRadarChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntRadarChart)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntRadarChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty NameFieldProperty = Reg("NameField", "name", OnData);
        public static readonly DependencyProperty SeriesFieldProperty = Reg("SeriesField", "series", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty MaxProperty = RegV("Max", double.NaN);
        public static readonly DependencyProperty SmoothProperty = RegV("Smooth", false);
        public static readonly DependencyProperty PolygonGridProperty = RegV("PolygonGrid", true);
        public static readonly DependencyProperty LayeredFillProperty = RegV("LayeredFill", false);
        public static readonly DependencyProperty ShowLegendProperty = RegV("ShowLegend", true);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty GridBrushProperty = RegV<Brush?>("GridBrush", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 NameField。<para>English: Gets or sets the NameField value.</para></summary>
        public string NameField { get => (string)GetValue(NameFieldProperty); set => SetValue(NameFieldProperty, value); }
        /// <summary>获取或设置 SeriesField。<para>English: Gets or sets the SeriesField value.</para></summary>
        public string SeriesField { get => (string)GetValue(SeriesFieldProperty); set => SetValue(SeriesFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>最大值。<para>English: Gets or sets the Max value.</para></summary>
        public double Max { get => (double)GetValue(MaxProperty); set => SetValue(MaxProperty, value); }
        /// <summary>获取或设置 Smooth。<para>English: Gets or sets the Smooth value.</para></summary>
        public bool Smooth { get => (bool)GetValue(SmoothProperty); set => SetValue(SmoothProperty, value); }
        /// <summary>获取或设置 PolygonGrid。<para>English: Gets or sets the PolygonGrid value.</para></summary>
        public bool PolygonGrid { get => (bool)GetValue(PolygonGridProperty); set => SetValue(PolygonGridProperty, value); }
        /// <summary>获取或设置 LayeredFill。<para>English: Gets or sets the LayeredFill value.</para></summary>
        public bool LayeredFill { get => (bool)GetValue(LayeredFillProperty); set => SetValue(LayeredFillProperty, value); }
        /// <summary>获取或设置 ShowLegend。<para>English: Gets or sets the ShowLegend value.</para></summary>
        public bool ShowLegend { get => (bool)GetValue(ShowLegendProperty); set => SetValue(ShowLegendProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }
        /// <summary>获取或设置 GridBrush。<para>English: Gets or sets the GridBrush value.</para></summary>
        public Brush? GridBrush { get => (Brush?)GetValue(GridBrushProperty); set => SetValue(GridBrushProperty, value); }

        public AntRadarChart()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            var palette = ChartKit.ResolvePalette(Palette);
            double y0 = 10;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(16, y0)); y0 += 28; }

            var dims = rows.Select(r => ChartKit.Label(ChartKit.GetField(r, NameField))).Distinct().ToList();
            var seriesNames = rows.Select(r => ChartKit.Label(ChartKit.GetField(r, SeriesField))).Distinct().ToList();
            if (dims.Count < 3) return;
            // 同一 (系列, 维度) 可能重复出现（真实数据允许），重复时后者覆盖、不能崩
            var lookup = new Dictionary<(string, string), double>();
            foreach (var r in rows)
            {
                var key = (ChartKit.Label(ChartKit.GetField(r, SeriesField)), ChartKit.Label(ChartKit.GetField(r, NameField)));
                lookup[key] = ChartKit.ToDouble(ChartKit.GetField(r, ValueField));
            }
            double max = double.IsNaN(Max) ? Math.Max(1, lookup.Values.Where(v => !double.IsNaN(v)).DefaultIfEmpty(1).Max()) : Max;

            if (ShowLegend && seriesNames.Count > 1)
            {
                double x = 16;
                for (int i = 0; i < seriesNames.Count; i++)
                {
                    dc.DrawRectangle(palette[i % palette.Count], null, new Rect(x, y0 + 4, 10, 10));
                    var ft = ChartKit.Text(this, seriesNames[i], 12, text);
                    dc.DrawText(ft, new Point(x + 14, y0));
                    x += 14 + ft.Width + 18;
                }
                y0 += 28;
            }

            var center = new Point(w / 2, y0 + (h - y0 - 10) / 2);
            double radius = Math.Min(w / 2 - 60, (h - y0 - 10) / 2 - 20);
            if (radius < 8) return;
            int n = dims.Count;
            Point Pt(int i, double ratio) => new Point(center.X + Math.Cos(-Math.PI / 2 + i * 2 * Math.PI / n) * radius * ratio,
                center.Y + Math.Sin(-Math.PI / 2 + i * 2 * Math.PI / n) * radius * ratio);

            // 网格
            var gridPen = new Pen(GridBrush ?? Brushes.LightGray, 1);
            if (gridPen.CanFreeze) gridPen.Freeze();
            for (int ring = 1; ring <= 4; ring++)
            {
                double rr = ring / 4.0;
                if (PolygonGrid)
                {
                    var g = new StreamGeometry();
                    using (var ctx = g.Open())
                    {
                        ctx.BeginFigure(Pt(0, rr), true, true);
                        for (int i = 1; i <= n; i++) ctx.LineTo(Pt(i % n, rr), true, false);
                    }
                    g.Freeze(); dc.DrawGeometry(null, gridPen, g);
                }
                else dc.DrawEllipse(null, gridPen, center, radius * rr, radius * rr);
                if (LayeredFill && ring % 2 == 1)
                {
                    var g = new StreamGeometry();
                    using (var ctx = g.Open())
                    {
                        ctx.BeginFigure(Pt(0, rr), true, true);
                        for (int i = 1; i <= n; i++) ctx.LineTo(Pt(i % n, rr), true, false);
                    }
                    g.Freeze(); dc.DrawGeometry(ChartKit.WithOpacity(GridBrush ?? Brushes.LightGray, 0.15), null, g);
                }
            }
            for (int i = 0; i < n; i++)
            {
                dc.DrawLine(gridPen, center, Pt(i, 1));
                var ft = ChartKit.Text(this, dims[i], 11, sub);
                var p = Pt(i, 1.12);
                dc.DrawText(ft, new Point(p.X - ft.Width / 2, p.Y - ft.Height / 2));
            }

            // 系列
            for (int s = 0; s < seriesNames.Count; s++)
            {
                var pts = new List<Point>();
                for (int i = 0; i < n; i++)
                {
                    double v = lookup.TryGetValue((seriesNames[s], dims[i]), out var d) && !double.IsNaN(d) ? d : 0;
                    pts.Add(Pt(i, Math.Max(0, Math.Min(1, v / max))));
                }
                var brush = palette[s % palette.Count];
                var g = new StreamGeometry();
                using (var ctx = g.Open())
                {
                    ctx.BeginFigure(pts[0], true, true);
                    if (Smooth)
                        for (int i = 1; i <= n; i++)
                        {
                            var p1 = pts[(i - 1) % n]; var p2 = pts[i % n]; var p0 = pts[(i - 2 + n) % n]; var p3 = pts[(i + 1) % n];
                            ctx.BezierTo(new Point(p1.X + (p2.X - p0.X) / 6, p1.Y + (p2.Y - p0.Y) / 6),
                                new Point(p2.X - (p3.X - p1.X) / 6, p2.Y - (p3.Y - p1.Y) / 6), p2, true, false);
                        }
                    else
                        for (int i = 1; i <= n; i++) ctx.LineTo(pts[i % n], true, false);
                }
                g.Freeze();
                dc.DrawGeometry(ChartKit.WithOpacity(brush, 0.25), new Pen(brush, 2), g);
                foreach (var p in pts) dc.DrawEllipse(Brushes.White, new Pen(brush, 2), p, 3, 3);
            }
        }
    }
}
