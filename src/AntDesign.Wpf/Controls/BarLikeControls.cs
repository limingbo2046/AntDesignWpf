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
    // ==================== 漏斗图 ====================

    public enum FunnelOrientation { Vertical, Horizontal }

    /// <summary>
    /// 漏斗图。对标 Ant Design Charts 的 Funnel：每级宽度按数值缩放，标出阶段名、数值和与上一级的转化率；
    /// Pyramid 把各级居中收成金字塔；Horizontal 横向排列；SeriesField 可做两个站点的镜像对比。
    /// <para>English: WPF implementation of the antd Funnel Chart component.</para></summary>
    public sealed class AntFunnelChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntFunnelChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntFunnelChart)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntFunnelChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty LabelFieldProperty = Reg("LabelField", "stage", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "number", OnData);
        public static readonly DependencyProperty SeriesFieldProperty = Reg("SeriesField", string.Empty, OnData);
        public static readonly DependencyProperty OrientationProperty = RegV("Orientation", FunnelOrientation.Vertical);
        public static readonly DependencyProperty PyramidProperty = RegV("Pyramid", false);
        public static readonly DependencyProperty ShowPercentProperty = RegV("ShowPercent", true);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 LabelField。<para>English: Gets or sets the LabelField value.</para></summary>
        public string LabelField { get => (string)GetValue(LabelFieldProperty); set => SetValue(LabelFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>获取或设置 SeriesField。<para>English: Gets or sets the SeriesField value.</para></summary>
        public string SeriesField { get => (string)GetValue(SeriesFieldProperty); set => SetValue(SeriesFieldProperty, value); }
        /// <summary>排列方向。<para>English: Gets or sets the Orientation value.</para></summary>
        public FunnelOrientation Orientation { get => (FunnelOrientation)GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
        /// <summary>获取或设置 Pyramid。<para>English: Gets or sets the Pyramid value.</para></summary>
        public bool Pyramid { get => (bool)GetValue(PyramidProperty); set => SetValue(PyramidProperty, value); }
        /// <summary>获取或设置 ShowPercent。<para>English: Gets or sets the ShowPercent value.</para></summary>
        public bool ShowPercent { get => (bool)GetValue(ShowPercentProperty); set => SetValue(ShowPercentProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }

        public AntFunnelChart()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        private List<(string Label, double V)> Stages(IEnumerable rows, string? series)
        {
            var list = new List<(string, double)>();
            foreach (var r in rows)
            {
                if (series != null && ChartKit.Label(ChartKit.GetField(r, SeriesField)) != series) continue;
                double v = ChartKit.ToDouble(ChartKit.GetField(r, ValueField));
                if (double.IsNaN(v)) continue;
                list.Add((ChartKit.Label(ChartKit.GetField(r, LabelField)), v));
            }
            return list;
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            if (rows.Count == 0) return;
            var palette = ChartKit.ResolvePalette(Palette);
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;

            double y = 10;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(16, y)); y += 28; }

            bool mirror = !string.IsNullOrWhiteSpace(SeriesField);
            if (mirror)
            {
                var names = new List<string>();
                foreach (var r in rows)
                {
                    var s = ChartKit.Label(ChartKit.GetField(r, SeriesField));
                    if (!names.Contains(s)) names.Add(s);
                }
                var a = Stages(rows, names.Count > 0 ? names[0] : null);
                var b = Stages(rows, names.Count > 1 ? names[1] : null);
                if (a.Count == 0 || b.Count == 0) return;
                if (w < 200) return;
                // 窄栏放不下左右镜像时，改为上下两组漏斗，避免横向挤压
                if (w < 460)
                {
                    double seg = Math.Max(40, (h - y - 10) / 2);
                    if (seg < 60) return;
                    dc.DrawText(ChartKit.Text(this, names[0], 11, text, true), new Point(16, y));
                    DrawSide(dc, a, FunnelOrientation.Horizontal, false, new Rect(16, y + 18, Math.Max(1, w - 32), Math.Max(1, seg - 26)), palette[0], text, sub, true);
                    double y2 = y + seg;
                    dc.DrawText(ChartKit.Text(this, names.Count > 1 ? names[1] : "", 11, text, true), new Point(16, y2));
                    DrawSide(dc, b, FunnelOrientation.Horizontal, false, new Rect(16, y2 + 18, Math.Max(1, w - 32), Math.Max(1, h - y2 - 26)), palette[1], text, sub, true);
                    return;
                }
                // 镜像对比：中间为阶段名列，左侧站点向中轴收缩、右侧站点向外展开
                int n = Math.Max(a.Count, b.Count);
                double top = y + 20, areaH = Math.Max(1, h - top - 20);
                double rowH = areaH / n;
                double maxL = Math.Max(1, a.Max(s => s.V)), maxR = Math.Max(1, b.Max(s => s.V));
                double labelW = Math.Clamp(a.Concat(b).Max(s => ChartKit.Text(this, s.Label, 11, sub).Width) + 14, 40, Math.Max(40, Math.Min(150, w * 0.3)));
                double half = Math.Max(10, (w - 32 - labelW) / 2 - 16);
                double midX = 16 + half;
                // 两侧站点名
                var nf0 = ChartKit.Text(this, names.Count > 0 ? names[0] : "", 12, text, true);
                dc.DrawText(nf0, new Point(Math.Max(16, midX - nf0.Width), y));
                if (names.Count > 1)
                {
                    var nf1 = ChartKit.Text(this, names[1], 12, text, true);
                    dc.DrawText(nf1, new Point(midX + labelW, y));
                }
                for (int i = 0; i < n; i++)
                {
                    double bh = Math.Max(1, rowH * 0.62), bt = top + i * rowH + (rowH - bh) / 2;
                    string lbl = i < a.Count ? a[i].Label : b[i].Label;
                    var lf = ChartKit.Text(this, lbl, 11, sub);
                    dc.DrawText(lf, new Point(midX + labelW / 2 - lf.Width / 2, bt + (bh - lf.Height) / 2));
                    if (i < a.Count)
                    {
                        double bw = Math.Max(2, a[i].V / maxL * half);
                        dc.DrawRectangle(ChartKit.Adjust(palette[0], 0.1 - 0.3 * (double)i / Math.Max(1, n - 1)), null,
                            new Rect(Math.Max(16, midX - bw), bt, Math.Max(1, bw), bh));
                        var vf = ChartKit.Text(this, ChartKit.Number(a[i].V), 10, text, true);
                        dc.DrawText(vf, new Point(Math.Max(16, midX - bw) - vf.Width - 4, bt + (bh - vf.Height) / 2));
                        if (ShowPercent && i > 0 && a[i - 1].V > 0)
                        {
                            var pf = ChartKit.Text(this, (a[i].V / a[i - 1].V * 100).ToString("0.#", CultureInfo.CurrentCulture) + "%", 10, sub);
                            dc.DrawText(pf, new Point(Math.Max(16, midX - bw - vf.Width - pf.Width - 8), bt + (bh - pf.Height) / 2));
                        }
                    }
                    if (i < b.Count)
                    {
                        double bw = Math.Max(2, b[i].V / maxR * half);
                        dc.DrawRectangle(ChartKit.Adjust(palette[1], 0.1 - 0.3 * (double)i / Math.Max(1, n - 1)), null,
                            new Rect(midX + labelW, bt, Math.Max(1, bw), bh));
                        var vf = ChartKit.Text(this, ChartKit.Number(b[i].V), 10, text, true);
                        dc.DrawText(vf, new Point(midX + labelW + bw + 4, bt + (bh - vf.Height) / 2));
                    }
                }
                return;
            }

            var stages = Stages(rows, null);
            if (stages.Count == 0) return;
            DrawSide(dc, stages, Orientation, Pyramid, new Rect(16, y, Math.Max(1, w - 32), Math.Max(1, h - y - 10)), palette[0], text, sub, true);
        }

        private void DrawSide(DrawingContext dc, List<(string Label, double V)> stages, FunnelOrientation o, bool pyramid,
            Rect area, Brush brush, Brush text, Brush sub, bool labels)
        {
            double max = Math.Max(1, stages.Max(s => s.V));
            int n = stages.Count;
            if (o == FunnelOrientation.Horizontal)
            {
                double rowH = area.Height / Math.Max(1, n);
                double labelW = labels ? Math.Min(Math.Min(120, area.Width * 0.38), stages.Max(s => ChartKit.Text(this, s.Label, 11, sub).Width) + 12) : 0;
                double usable = Math.Max(4, area.Width - labelW - 58);
                for (int i = 0; i < n; i++)
                {
                    var (lbl, v) = stages[i];
                    double bw = Math.Max(2, (v / max) * usable);
                    double top = area.Top + i * rowH + rowH * 0.15;
                    double bh = Math.Max(1, rowH * 0.7);
                    dc.DrawRoundedRectangle(ChartKit.Adjust(brush, -0.5 + 0.5 * (double)i / Math.Max(1, n - 1)), null, new Rect(area.Left + labelW, top, bw, bh), 2, 2);
                    if (labels)
                    {
                        var lf = ChartKit.Text(this, lbl, 11, sub);
                        dc.DrawText(lf, new Point(area.Left, top + (bh - lf.Height) / 2));
                    }
                    var vf = ChartKit.Text(this, ChartKit.Number(v), 11, text, true);
                    double vx = area.Left + labelW + bw + 6;
                    dc.DrawText(vf, new Point(vx, top + (bh - vf.Height) / 2));
                    if (ShowPercent && i > 0 && stages[i - 1].V > 0)
                    {
                        var pf = ChartKit.Text(this, (v / stages[i - 1].V * 100).ToString("0.#", CultureInfo.CurrentCulture) + "%", 10, sub);
                        dc.DrawText(pf, new Point(Math.Min(vx + vf.Width + 6, Math.Max(vx, area.Right - pf.Width)), top + (bh - pf.Height) / 2));
                    }
                }
                return;
            }

            double bandH = area.Height / Math.Max(1, n);
            for (int i = 0; i < n; i++)
            {
                var (lbl, v) = stages[i];
                double wTop = pyramid ? (i == 0 ? area.Width : (stages[i - 1].V / max) * area.Width) : (v / max) * area.Width;
                double wBot = pyramid ? (i == n - 1 ? 0 : (v / max) * area.Width) : (v / max) * area.Width;
                double y0 = area.Top + i * bandH + 2, y1 = y0 + bandH - 4;
                var g = new StreamGeometry();
                using (var ctx = g.Open())
                {
                    ctx.BeginFigure(new Point(area.Left + (area.Width - wTop) / 2, y0), true, true);
                    ctx.LineTo(new Point(area.Left + (area.Width + wTop) / 2, y0), true, false);
                    ctx.LineTo(new Point(area.Left + (area.Width + wBot) / 2, y1), true, false);
                    ctx.LineTo(new Point(area.Left + (area.Width - wBot) / 2, y1), true, false);
                }
                g.Freeze();
                var b = ChartKit.Adjust(brush, -0.35 + 0.5 * (double)i / Math.Max(1, n - 1));
                dc.DrawGeometry(b, null, g);

                var ft = ChartKit.Text(this, lbl + "  " + ChartKit.Number(v), 11, Brushes.White, true);
                dc.DrawText(ft, new Point(area.Left + area.Width / 2 - ft.Width / 2, y0 + (y1 - y0 - ft.Height) / 2));
                if (ShowPercent && i > 0 && stages[i - 1].V > 0)
                {
                    var pf = ChartKit.Text(this, (v / stages[i - 1].V * 100).ToString("0.#", CultureInfo.CurrentCulture) + "%", 10, sub);
                    dc.DrawText(pf, new Point(Math.Min(area.Left + area.Width / 2 + Math.Max(wTop, wBot) / 2 + 6, area.Right - pf.Width - 2), (y0 + y1) / 2 - pf.Height / 2));
                }
            }
        }
    }

    // ==================== 瀑布图 ====================

    /// <summary>瀑布图：每期增减分别着色，总量柱单独一色；ShowConnectors 用虚线把相邻柱的累计值连起来。<para>English: WPF implementation of the antd Waterfall Chart component.</para></summary>
    public sealed class AntWaterfallChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntWaterfallChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntWaterfallChart)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntWaterfallChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty XFieldProperty = Reg("XField", "x", OnData);
        public static readonly DependencyProperty YFieldProperty = Reg("YField", "y", OnData);
        /// <summary>标记总量行的字段（值为 true 时该行按累计总量画整柱）。</summary>
        public static readonly DependencyProperty TotalFieldProperty = Reg("TotalField", "total", OnData);
        public static readonly DependencyProperty ShowConnectorsProperty = RegV("ShowConnectors", true);
        public static readonly DependencyProperty ReverseConnectorsProperty = RegV("ReverseConnectors", false);
        public static readonly DependencyProperty YFormatProperty = RegV("YFormat", string.Empty);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", true);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty GridBrushProperty = RegV<Brush?>("GridBrush", null);
        public static readonly DependencyProperty UpBrushProperty = RegV<Brush?>("UpBrush", null);
        public static readonly DependencyProperty DownBrushProperty = RegV<Brush?>("DownBrush", null);
        public static readonly DependencyProperty TotalBrushProperty = RegV<Brush?>("TotalBrush", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 XField。<para>English: Gets or sets the XField value.</para></summary>
        public string XField { get => (string)GetValue(XFieldProperty); set => SetValue(XFieldProperty, value); }
        /// <summary>获取或设置 YField。<para>English: Gets or sets the YField value.</para></summary>
        public string YField { get => (string)GetValue(YFieldProperty); set => SetValue(YFieldProperty, value); }
        /// <summary>获取或设置 TotalField。<para>English: Gets or sets the TotalField value.</para></summary>
        public string TotalField { get => (string)GetValue(TotalFieldProperty); set => SetValue(TotalFieldProperty, value); }
        /// <summary>获取或设置 ShowConnectors。<para>English: Gets or sets the ShowConnectors value.</para></summary>
        public bool ShowConnectors { get => (bool)GetValue(ShowConnectorsProperty); set => SetValue(ShowConnectorsProperty, value); }
        /// <summary>获取或设置 ReverseConnectors。<para>English: Gets or sets the ReverseConnectors value.</para></summary>
        public bool ReverseConnectors { get => (bool)GetValue(ReverseConnectorsProperty); set => SetValue(ReverseConnectorsProperty, value); }
        /// <summary>获取或设置 YFormat。<para>English: Gets or sets the YFormat value.</para></summary>
        public string YFormat { get => (string)GetValue(YFormatProperty); set => SetValue(YFormatProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }
        /// <summary>获取或设置 GridBrush。<para>English: Gets or sets the GridBrush value.</para></summary>
        public Brush? GridBrush { get => (Brush?)GetValue(GridBrushProperty); set => SetValue(GridBrushProperty, value); }
        /// <summary>获取或设置 UpBrush。<para>English: Gets or sets the UpBrush value.</para></summary>
        public Brush? UpBrush { get => (Brush?)GetValue(UpBrushProperty); set => SetValue(UpBrushProperty, value); }
        /// <summary>获取或设置 DownBrush。<para>English: Gets or sets the DownBrush value.</para></summary>
        public Brush? DownBrush { get => (Brush?)GetValue(DownBrushProperty); set => SetValue(DownBrushProperty, value); }
        /// <summary>获取或设置 TotalBrush。<para>English: Gets or sets the TotalBrush value.</para></summary>
        public Brush? TotalBrush { get => (Brush?)GetValue(TotalBrushProperty); set => SetValue(TotalBrushProperty, value); }

        public AntWaterfallChart()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        private static bool IsTrue(object? v) => v is bool b && b || (v is string s && s.Equals("true", StringComparison.OrdinalIgnoreCase));

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            var up = UpBrush ?? ChartKit.TryBrush("#5AD8A6") ?? Brushes.Green;
            var down = DownBrush ?? ChartKit.TryBrush("#E8684A") ?? Brushes.OrangeRed;
            var totalB = TotalBrush ?? ChartKit.TryBrush("#5B8FF9") ?? Brushes.SteelBlue;

            double y = 10;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, TextBrush ?? Brushes.Black, true), new Point(16, y)); y += 28; }
            var plot = new Rect(60, y + 4, Math.Max(1, w - 80), Math.Max(1, h - y - 36));

            // 计算每段的 [lo, hi]
            var segs = new List<(string Label, double Lo, double Hi, bool Total, bool Up)>();
            double cum = 0;
            foreach (var r in rows)
            {
                double v = ChartKit.ToDouble(ChartKit.GetField(r, YField));
                if (double.IsNaN(v)) continue;
                bool isTotal = !string.IsNullOrEmpty(TotalField) && IsTrue(ChartKit.GetField(r, TotalField));
                if (isTotal) { double tot = v != 0 ? v : cum; segs.Add((ChartKit.Label(ChartKit.GetField(r, XField)), 0, tot, true, true)); cum = tot; }
                else { segs.Add((ChartKit.Label(ChartKit.GetField(r, XField)), Math.Min(cum, cum + v), Math.Max(cum, cum + v), false, v >= 0)); cum += v; }
            }
            if (segs.Count == 0) return;
            double max = segs.Max(s => s.Hi), min = segs.Min(s => s.Lo);
            var ticks = ChartKit.Ticks(Math.Min(0, min), max, 5);
            double yMin = ticks[0], yMax = ticks[^1];
            double Y(double v) => plot.Bottom - (v - yMin) / Math.Max(1e-9, yMax - yMin) * plot.Height;

            var gridPen = new Pen(GridBrush ?? Brushes.LightGray, 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
            if (gridPen.CanFreeze) gridPen.Freeze();
            foreach (var t in ticks)
            {
                dc.DrawLine(gridPen, new Point(plot.Left, Y(t)), new Point(plot.Right, Y(t)));
                var ft = ChartKit.Text(this, ChartKit.Format(YFormat, t), 11, SecondaryTextBrush ?? Brushes.Gray);
                dc.DrawText(ft, new Point(plot.Left - 6 - ft.Width, Y(t) - ft.Height / 2));
            }

            double band = plot.Width / segs.Count;
            double bw = band * 0.5;
            var connPen = new Pen(SecondaryTextBrush ?? Brushes.Gray, 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
            if (connPen.CanFreeze) connPen.Freeze();
            for (int i = 0; i < segs.Count; i++)
            {
                var s = segs[i];
                double x = plot.Left + i * band + (band - bw) / 2;
                double top = Y(s.Hi), bot = Y(s.Lo);
                var brush = s.Total ? totalB : (s.Up ? up : down);
                dc.DrawRoundedRectangle(brush, null, new Rect(x, top, bw, Math.Max(1, bot - top)), 2, 2);
                var lf = ChartKit.Text(this, s.Label, 11, SecondaryTextBrush ?? Brushes.Gray);
                dc.DrawText(lf, new Point(x + bw / 2 - lf.Width / 2, plot.Bottom + 6));
                if (ShowLabel)
                {
                    var vf = ChartKit.Text(this, ChartKit.Format(YFormat, s.Total ? s.Hi : s.Hi - s.Lo), 11, TextBrush ?? Brushes.Black, true);
                    dc.DrawText(vf, new Point(x + bw / 2 - vf.Width / 2, top - vf.Height - 3));
                }
                if (ShowConnectors && i < segs.Count - 1)
                {
                    double yConn = Y(ReverseConnectors ? s.Lo : s.Hi);
                    var next = segs[i + 1];
                    double yNext = Y(next.Total ? next.Hi : (ReverseConnectors ? next.Hi : next.Lo));
                    dc.DrawLine(connPen, new Point(x + bw, yConn), new Point(x + band, yConn));
                    if (Math.Abs(yNext - yConn) > 0.5) dc.DrawLine(connPen, new Point(x + band, yConn), new Point(x + band, yNext));
                }
            }
        }
    }

    // ==================== 对称条形图 ====================

    /// <summary>对称条形图：以中轴为基线，左右各画一组条（对标 BidirectionalBar）。<para>English: WPF implementation of the antd Bidirectional Bar Chart component.</para></summary>
    public sealed class AntBidirectionalBarChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntBidirectionalBarChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntBidirectionalBarChart)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntBidirectionalBarChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty LabelFieldProperty = Reg("LabelField", "label", OnData);
        public static readonly DependencyProperty LeftFieldProperty = Reg("LeftField", "left", OnData);
        public static readonly DependencyProperty RightFieldProperty = Reg("RightField", "right", OnData);
        public static readonly DependencyProperty LeftNameProperty = Reg("LeftName", "左", OnData);
        public static readonly DependencyProperty RightNameProperty = Reg("RightName", "右", OnData);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", true);
        public static readonly DependencyProperty VerticalProperty = RegV("Vertical", false);
        public static readonly DependencyProperty ValueFormatProperty = RegV("ValueFormat", string.Empty);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 LabelField。<para>English: Gets or sets the LabelField value.</para></summary>
        public string LabelField { get => (string)GetValue(LabelFieldProperty); set => SetValue(LabelFieldProperty, value); }
        /// <summary>获取或设置 LeftField。<para>English: Gets or sets the LeftField value.</para></summary>
        public string LeftField { get => (string)GetValue(LeftFieldProperty); set => SetValue(LeftFieldProperty, value); }
        /// <summary>获取或设置 RightField。<para>English: Gets or sets the RightField value.</para></summary>
        public string RightField { get => (string)GetValue(RightFieldProperty); set => SetValue(RightFieldProperty, value); }
        /// <summary>获取或设置 LeftName。<para>English: Gets or sets the LeftName value.</para></summary>
        public string LeftName { get => (string)GetValue(LeftNameProperty); set => SetValue(LeftNameProperty, value); }
        /// <summary>获取或设置 RightName。<para>English: Gets or sets the RightName value.</para></summary>
        public string RightName { get => (string)GetValue(RightNameProperty); set => SetValue(RightNameProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 Vertical。<para>English: Gets or sets the Vertical value.</para></summary>
        public bool Vertical { get => (bool)GetValue(VerticalProperty); set => SetValue(VerticalProperty, value); }
        /// <summary>获取或设置 ValueFormat。<para>English: Gets or sets the ValueFormat value.</para></summary>
        public string ValueFormat { get => (string)GetValue(ValueFormatProperty); set => SetValue(ValueFormatProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }

        public AntBidirectionalBarChart()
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
            if (rows.Count == 0) return;
            var palette = ChartKit.ResolvePalette(Palette);
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;

            double y = 10;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(16, y)); y += 28; }
            // 图例
            var leftNameFt = ChartKit.Text(this, LeftName, 12, text);
            dc.DrawRectangle(palette[0], null, new Rect(16, y + 4, 10, 10));
            dc.DrawText(leftNameFt, new Point(30, y));
            dc.DrawRectangle(palette[1], null, new Rect(30 + leftNameFt.Width + 16, y + 4, 10, 10));
            dc.DrawText(ChartKit.Text(this, RightName, 12, text), new Point(30 + leftNameFt.Width + 30, y));
            y += 30;

            var items = rows.Select(r => (Label: ChartKit.Label(ChartKit.GetField(r, LabelField)),
                L: ChartKit.ToDouble(ChartKit.GetField(r, LeftField)), R: ChartKit.ToDouble(ChartKit.GetField(r, RightField)))).ToList();
            double max = Math.Max(1, items.Max(i => Math.Max(Math.Abs(i.L), Math.Abs(i.R))));
            double labelW = Math.Clamp(items.Max(i => ChartKit.Text(this, i.Label, 11, sub).Width) + 10, 24, Math.Max(24, Math.Min(120, (w - 120) / 3)));
            if (w < 200 || h < y + 40) return;

            var axisPen = new Pen(ChartKit.Adjust(sub, 0.4), 1);
            if (axisPen.CanFreeze) axisPen.Freeze();

            if (Vertical)
            {
                double plotBottom = h - 26;
                double halfH = Math.Max(6, (plotBottom - y - 24) / 2);
                double centerY = y + (plotBottom - y) / 2;
                double bandV = Math.Max(1, (w - 32) / Math.Max(1, items.Count));
                double bwV = Math.Max(2, bandV * 0.5);
                dc.DrawLine(axisPen, new Point(16, centerY), new Point(w - 16, centerY));
                for (int i = 0; i < items.Count; i++)
                {
                    var it = items[i];
                    double left0 = 16 + i * bandV + (bandV - bwV) / 2;
                    double lh = Math.Abs(it.L) / max * halfH, rh = Math.Abs(it.R) / max * halfH;
                    dc.DrawRoundedRectangle(palette[0], null, new Rect(left0, centerY - lh, bwV, Math.Max(1, lh)), 2, 2);
                    dc.DrawRoundedRectangle(palette[1], null, new Rect(left0, centerY, bwV, Math.Max(1, rh)), 2, 2);
                    var lf = ChartKit.Fit(this, it.Label, 11, sub, bandV * 0.95);
                    dc.DrawText(lf, new Point(left0 + bwV / 2 - lf.Width / 2, plotBottom + 6));
                    if (ShowLabel)
                    {
                        var vlf = ChartKit.Text(this, ChartKit.Format(ValueFormat, it.L), 10, text, true);
                        dc.DrawText(vlf, new Point(left0 + bwV / 2 - vlf.Width / 2, centerY - lh - vlf.Height - 2));
                        var vrf = ChartKit.Text(this, ChartKit.Format(ValueFormat, it.R), 10, text, true);
                        dc.DrawText(vrf, new Point(left0 + bwV / 2 - vrf.Width / 2, centerY + rh + 2));
                    }
                }
                return;
            }

            double halfW = Math.Max(4, (w - 32 - labelW * 2 - 80) / 2);
            double center = 16 + labelW + 40 + halfW;
            double band = Math.Max(1, (h - y - 10) / Math.Max(1, items.Count));
            double bh = Math.Max(1, band * 0.6);

            dc.DrawLine(axisPen, new Point(center, y), new Point(center, h - 10));

            for (int i = 0; i < items.Count; i++)
            {
                var it = items[i];
                double top = y + i * band + (band - bh) / 2;
                double lw = Math.Abs(it.L) / max * halfW, rw = Math.Abs(it.R) / max * halfW;
                dc.DrawRoundedRectangle(palette[0], null, new Rect(center - lw, top, lw, bh), 2, 2);
                dc.DrawRoundedRectangle(palette[1], null, new Rect(center, top, rw, bh), 2, 2);
                var lf = ChartKit.Text(this, it.Label, 11, sub);
                dc.DrawText(lf, new Point(16, top + (bh - lf.Height) / 2));
                var rf = ChartKit.Text(this, it.Label, 11, sub);
                dc.DrawText(rf, new Point(w - 16 - rf.Width, top + (bh - rf.Height) / 2));
                if (ShowLabel)
                {
                    var vlf = ChartKit.Text(this, ChartKit.Format(ValueFormat, it.L), 10, text, true);
                    dc.DrawText(vlf, new Point(center - lw - vlf.Width - 4, top + (bh - vlf.Height) / 2));
                    var vrf = ChartKit.Text(this, ChartKit.Format(ValueFormat, it.R), 10, text, true);
                    dc.DrawText(vrf, new Point(center + rw + 4, top + (bh - vrf.Height) / 2));
                }
            }
        }
    }

    // ==================== 子弹图 ====================

    /// <summary>子弹图：分档背景区间 + 实际值条 + 目标竖线（对标 Bullet）。<para>English: WPF implementation of the antd Bullet Chart component.</para></summary>
    public sealed class AntBulletChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntBulletChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntBulletChart)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntBulletChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty TitleFieldProperty = Reg("TitleField", "title", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty TargetFieldProperty = Reg("TargetField", "target", OnData);
        /// <summary>分档阈值（升序），缺省 60/80/100。</summary>
        public static readonly DependencyProperty RangesProperty = Reg<IEnumerable?>("Ranges", null, OnData);
        public static readonly DependencyProperty MaxProperty = RegV("Max", double.NaN);
        public static readonly DependencyProperty VerticalProperty = RegV("Vertical", false);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", true);
        public static readonly DependencyProperty ValueFormatProperty = RegV("ValueFormat", string.Empty);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty ValueBrushProperty = RegV<Brush?>("ValueBrush", null);
        public static readonly DependencyProperty TargetBrushProperty = RegV<Brush?>("TargetBrush", null);
        /// <summary>按行给实际值条配色（对标「分组子弹图配色」）；为空时用统一的 ValueBrush。</summary>
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 TitleField。<para>English: Gets or sets the TitleField value.</para></summary>
        public string TitleField { get => (string)GetValue(TitleFieldProperty); set => SetValue(TitleFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>获取或设置 TargetField。<para>English: Gets or sets the TargetField value.</para></summary>
        public string TargetField { get => (string)GetValue(TargetFieldProperty); set => SetValue(TargetFieldProperty, value); }
        /// <summary>获取或设置 Ranges。<para>English: Gets or sets the Ranges value.</para></summary>
        public IEnumerable? Ranges { get => (IEnumerable?)GetValue(RangesProperty); set => SetValue(RangesProperty, value); }
        /// <summary>最大值。<para>English: Gets or sets the Max value.</para></summary>
        public double Max { get => (double)GetValue(MaxProperty); set => SetValue(MaxProperty, value); }
        /// <summary>获取或设置 Vertical。<para>English: Gets or sets the Vertical value.</para></summary>
        public bool Vertical { get => (bool)GetValue(VerticalProperty); set => SetValue(VerticalProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 ValueFormat。<para>English: Gets or sets the ValueFormat value.</para></summary>
        public string ValueFormat { get => (string)GetValue(ValueFormatProperty); set => SetValue(ValueFormatProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }
        /// <summary>数值色。<para>English: Gets or sets the ValueBrush value.</para></summary>
        public Brush? ValueBrush { get => (Brush?)GetValue(ValueBrushProperty); set => SetValue(ValueBrushProperty, value); }
        /// <summary>获取或设置 TargetBrush。<para>English: Gets or sets the TargetBrush value.</para></summary>
        public Brush? TargetBrush { get => (Brush?)GetValue(TargetBrushProperty); set => SetValue(TargetBrushProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }

        public AntBulletChart()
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
            if (rows.Count == 0) return;
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            var valueB = ValueBrush ?? ChartKit.TryBrush("#5B8FF9") ?? Brushes.SteelBlue;
            var palette = Palette != null ? ChartKit.ResolvePalette(Palette) : new List<Brush>();
            var targetB = TargetBrush ?? ChartKit.TryBrush("#E8684A") ?? Brushes.OrangeRed;

            var ranges = new List<double>();
            if (Ranges is string rs) foreach (var part in rs.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)) ranges.Add(ChartKit.ToDouble(part));
            else if (Ranges != null) foreach (var r in Ranges) { var d = ChartKit.ToDouble(r); if (!double.IsNaN(d)) ranges.Add(d); }
            if (ranges.Count == 0) ranges.AddRange(new[] { 60d, 80d, 100d });
            ranges.Sort();
            double max = double.IsNaN(Max) ? ranges.Max() : Max;

            double y = 10;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(16, y)); y += 28; }

            if (!Vertical)
            {
                double labelW = Math.Clamp(rows.Max(r => ChartKit.Text(this, ChartKit.Label(ChartKit.GetField(r, TitleField)), 11, text).Width) + 12, 24, Math.Max(24, Math.Min(140, w / 2)));
                double plotX = 16 + labelW, plotW = Math.Max(1, w - plotX - 16 - 50);
                if (w < 150 || h < y + 30) return;
                double band = Math.Max(1, (h - y - 10) / Math.Max(1, rows.Count));
                double bh = Math.Max(1, band * 0.45);
                for (int i = 0; i < rows.Count; i++)
                {
                    var r = rows[i];
                    double top = y + i * band + (band - bh) / 2;
                    double v = ChartKit.ToDouble(ChartKit.GetField(r, ValueField));
                    double t = ChartKit.ToDouble(ChartKit.GetField(r, TargetField));
                    // 分档背景
                    double prev = 0;
                    for (int k = 0; k < ranges.Count; k++)
                    {
                        double x0 = plotX + prev / max * plotW, x1 = plotX + ranges[k] / max * plotW;
                        var shade = k == 0 ? 0.75 : k == 1 ? 0.6 : 0.45;
                        dc.DrawRectangle(ChartKit.WithOpacity(ChartKit.Adjust(sub, shade), 0.6), null, new Rect(x0, top, Math.Max(1, x1 - x0), bh));
                        prev = ranges[k];
                    }
                    if (!double.IsNaN(v))
                    {
                        double vw = Math.Max(0, v) / max * plotW;
                        dc.DrawRectangle(ChartKit.WithOpacity(palette.Count > 0 ? palette[i % palette.Count] : valueB, 0.9), null, new Rect(plotX, top + bh * 0.15, vw, bh * 0.7));
                        if (ShowLabel) dc.DrawText(ChartKit.Text(this, ChartKit.Format(ValueFormat, v), 11, text, true), new Point(plotX + vw + 6, top + (bh - 12) / 2));
                    }
                    if (!double.IsNaN(t))
                    {
                        double tx = plotX + t / max * plotW;
                        dc.DrawRectangle(targetB, null, new Rect(tx - 1.5, top - 3, 3, bh + 6));
                    }
                    dc.DrawText(ChartKit.Text(this, ChartKit.Label(ChartKit.GetField(r, TitleField)), 11, text), new Point(16, top + (bh - 14) / 2));
                }
            }
            else
            {
                int n = rows.Count;
                double band = Math.Max(1, (w - 32) / Math.Max(1, n));
                double bw = Math.Max(1, band * 0.5);
                double plotBottom = Math.Max(y + 20, h - 40), plotTop = y + 10, plotH = Math.Max(1, plotBottom - plotTop);
                foreach (var tick in ChartKit.Ticks(0, max, 4))
                {
                    double ty = plotBottom - tick / max * plotH;
                    var ft = ChartKit.Text(this, ChartKit.Number(tick), 10, sub);
                    dc.DrawText(ft, new Point(16 - ft.Width + 10, ty - ft.Height / 2));
                }
                for (int i = 0; i < n; i++)
                {
                    var r = rows[i];
                    double v = ChartKit.ToDouble(ChartKit.GetField(r, ValueField));
                    double t = ChartKit.ToDouble(ChartKit.GetField(r, TargetField));
                    double left = 40 + i * band + (band - bw) / 2;
                    double prev = 0;
                    for (int k = 0; k < ranges.Count; k++)
                    {
                        double y0 = plotBottom - prev / max * plotH, y1 = plotBottom - ranges[k] / max * plotH;
                        dc.DrawRectangle(ChartKit.WithOpacity(ChartKit.Adjust(sub, k == 0 ? 0.75 : k == 1 ? 0.6 : 0.45), 0.6), null, new Rect(left, y1, bw, Math.Max(1, y0 - y1)));
                        prev = ranges[k];
                    }
                    if (!double.IsNaN(v))
                    {
                        double vh = Math.Max(0, v) / max * plotH;
                        dc.DrawRectangle(ChartKit.WithOpacity(palette.Count > 0 ? palette[i % palette.Count] : valueB, 0.9), null, new Rect(left + bw * 0.15, plotBottom - vh, bw * 0.7, vh));
                    }
                    if (!double.IsNaN(t))
                    {
                        double ty = plotBottom - t / max * plotH;
                        dc.DrawRectangle(targetB, null, new Rect(left - 3, ty - 1.5, bw + 6, 3));
                    }
                    var lf = ChartKit.Text(this, ChartKit.Label(ChartKit.GetField(r, TitleField)), 11, text);
                    dc.DrawText(lf, new Point(left + bw / 2 - lf.Width / 2, plotBottom + 6));
                }
            }
        }
    }
}