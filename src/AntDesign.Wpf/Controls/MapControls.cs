using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>
    /// 点地图：把经纬度按等距圆柱投影铺到画布上，按数值画气泡，可选经纬网、名称标签与色标。
    /// 不依赖行政区底图，只用经纬网格给出方位参照。
    /// <para>English: WPF implementation of the antd Dot Map component.</para></summary>
    public sealed class AntDotMap : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntDotMap),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntDotMap)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntDotMap)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty LonFieldProperty = Reg("LonField", "lon", OnData);
        public static readonly DependencyProperty LatFieldProperty = Reg("LatField", "lat", OnData);
        public static readonly DependencyProperty NameFieldProperty = Reg("NameField", "name", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        /// <summary>是否画经纬网（每 10°/20° 自动选择）。</summary>
        public static readonly DependencyProperty ShowGraticuleProperty = RegV("ShowGraticule", true);
        /// <summary>是否在点旁标注名称。</summary>
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", false);
        public static readonly DependencyProperty MinRadiusProperty = RegV("MinRadius", 3d);
        public static readonly DependencyProperty MaxRadiusProperty = RegV("MaxRadius", 18d);
        /// <summary>按数值着色；关闭时用 Palette 第一色。</summary>
        public static readonly DependencyProperty ColorByValueProperty = RegV("ColorByValue", true);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty GridBrushProperty = RegV<Brush?>("GridBrush", null);
        public static readonly DependencyProperty ChartMarginProperty = RegV("ChartMargin", 16d);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 LonField。<para>English: Gets or sets the LonField value.</para></summary>
        public string LonField { get => (string)GetValue(LonFieldProperty); set => SetValue(LonFieldProperty, value); }
        /// <summary>获取或设置 LatField。<para>English: Gets or sets the LatField value.</para></summary>
        public string LatField { get => (string)GetValue(LatFieldProperty); set => SetValue(LatFieldProperty, value); }
        /// <summary>获取或设置 NameField。<para>English: Gets or sets the NameField value.</para></summary>
        public string NameField { get => (string)GetValue(NameFieldProperty); set => SetValue(NameFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>获取或设置 ShowGraticule。<para>English: Gets or sets the ShowGraticule value.</para></summary>
        public bool ShowGraticule { get => (bool)GetValue(ShowGraticuleProperty); set => SetValue(ShowGraticuleProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 MinRadius。<para>English: Gets or sets the MinRadius value.</para></summary>
        public double MinRadius { get => (double)GetValue(MinRadiusProperty); set => SetValue(MinRadiusProperty, value); }
        /// <summary>获取或设置 MaxRadius。<para>English: Gets or sets the MaxRadius value.</para></summary>
        public double MaxRadius { get => (double)GetValue(MaxRadiusProperty); set => SetValue(MaxRadiusProperty, value); }
        /// <summary>获取或设置 ColorByValue。<para>English: Gets or sets the ColorByValue value.</para></summary>
        public bool ColorByValue { get => (bool)GetValue(ColorByValueProperty); set => SetValue(ColorByValueProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>获取或设置 Title2。<para>English: Gets or sets the Title2 value.</para></summary>
        public string Title2 { get; set; } = string.Empty;
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }
        /// <summary>获取或设置 GridBrush。<para>English: Gets or sets the GridBrush value.</para></summary>
        public Brush? GridBrush { get => (Brush?)GetValue(GridBrushProperty); set => SetValue(GridBrushProperty, value); }
        /// <summary>获取或设置 ChartMargin。<para>English: Gets or sets the ChartMargin value.</para></summary>
        public double ChartMargin { get => (double)GetValue(ChartMarginProperty); set => SetValue(ChartMarginProperty, value); }

        public AntDotMap()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 720 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 420 : availableSize.Height);

        private sealed class Pt
        {
            public string Name = string.Empty;
            public double Lon, Lat, Value;
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            var grid = GridBrush ?? Brushes.LightGray;

            double top = ChartMargin;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(ChartMargin, top)); top += 26; }

            var pts = new List<Pt>();
            if (Data != null)
            {
                foreach (var r in Data)
                {
                    if (r == null) continue;
                    double lon = ChartKit.ToDouble(ChartKit.GetField(r, LonField));
                    double lat = ChartKit.ToDouble(ChartKit.GetField(r, LatField));
                    if (double.IsNaN(lon) || double.IsNaN(lat)) continue;
                    double v = ChartKit.ToDouble(ChartKit.GetField(r, ValueField));
                    pts.Add(new Pt
                    {
                        Name = ChartKit.Label(ChartKit.GetField(r, NameField)),
                        Lon = lon, Lat = lat,
                        Value = double.IsNaN(v) ? 1 : Math.Max(0, v)
                    });
                }
            }
            if (pts.Count == 0)
            {
                var ft = ChartKit.Text(this, "暂无数据", 13, sub);
                dc.DrawText(ft, new Point(w / 2 - ft.Width / 2, h / 2));
                return;
            }

            // 数据包围盒，至少给 8° 跨度，避免单点撑不开
            double lon0 = pts.Min(p => p.Lon), lon1 = pts.Max(p => p.Lon);
            double lat0 = pts.Min(p => p.Lat), lat1 = pts.Max(p => p.Lat);
            if (lon1 - lon0 < 8) { double c = (lon0 + lon1) / 2; lon0 = c - 4; lon1 = c + 4; }
            if (lat1 - lat0 < 8) { double c = (lat0 + lat1) / 2; lat0 = c - 4; lat1 = c + 4; }
            double padX = (lon1 - lon0) * 0.08, padY = (lat1 - lat0) * 0.1;
            lon0 -= padX; lon1 += padX; lat0 -= padY; lat1 += padY;

            var plot = new Rect(ChartMargin + 36, top + 6, Math.Max(1, w - ChartMargin * 2 - 36), Math.Max(1, h - top - 34));
            double X(double lon) => plot.Left + (lon - lon0) / Math.Max(1e-9, lon1 - lon0) * plot.Width;
            double Y(double lat) => plot.Bottom - (lat - lat0) / Math.Max(1e-9, lat1 - lat0) * plot.Height;

            // 经纬网
            if (ShowGraticule)
            {
                double span = Math.Max(lon1 - lon0, lat1 - lat0);
                double stepDeg = span > 260 ? 45 : span > 90 ? 30 : span > 45 ? 20 : span > 18 ? 10 : 5;
                var pen = new Pen(ChartKit.WithOpacity(grid, 0.75), 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
                if (pen.CanFreeze) pen.Freeze();
                var axis = new Pen(ChartKit.WithOpacity(sub, 0.5), 1);
                if (axis.CanFreeze) axis.Freeze();
                dc.DrawRectangle(null, axis, plot);

                double lastLabelRight = double.NegativeInfinity;
                for (double lon = Math.Ceiling(lon0 / stepDeg) * stepDeg; lon <= lon1; lon += stepDeg)
                {
                    double x = X(lon);
                    dc.DrawLine(pen, new Point(x, plot.Top), new Point(x, plot.Bottom));
                    var ft = ChartKit.Text(this, FormatDeg(lon, true), 10, sub);
                    double lx = x - ft.Width / 2;
                    // 网格线照画，但刻度文字挤在一起时隔一个跳一个
                    if (lx >= lastLabelRight + 8)
                    {
                        dc.DrawText(ft, new Point(lx, plot.Bottom + 5));
                        lastLabelRight = lx + ft.Width;
                    }
                }
                for (double lat = Math.Ceiling(lat0 / stepDeg) * stepDeg; lat <= lat1; lat += stepDeg)
                {
                    double y = Y(lat);
                    dc.DrawLine(pen, new Point(plot.Left, y), new Point(plot.Right, y));
                    var ft = ChartKit.Text(this, FormatDeg(lat, false), 10, sub);
                    dc.DrawText(ft, new Point(plot.Left - ft.Width - 7, y - ft.Height / 2));
                }
            }

            var palette = ChartKit.ResolvePalette(Palette);
            double vMax = Math.Max(1e-9, pts.Max(p => p.Value));
            double rMax = Math.Max(MinRadius + 1, MaxRadius);
            var labelRects = new List<Rect>();
            foreach (var p in pts)
            {
                double t = p.Value / vMax;
                double r = MinRadius + Math.Sqrt(t) * (rMax - MinRadius);
                var brush = ColorByValue ? AntScatterChart.Ramp(t) : palette[0];
                var cx = X(p.Lon); var cy = Y(p.Lat);
                dc.DrawEllipse(ChartKit.WithOpacity(brush, 0.80), new Pen(Brushes.White, 1.2), new Point(cx, cy), r, r);
                if (ShowLabel && p.Name.Length > 0)
                {
                    var ft = ChartKit.Text(this, p.Name, 10, text);
                    // 标签候选位：下 / 上 / 右 / 左 / 更下，逐个试，取第一个不与已放标签相交的
                    var candidates = new[]
                    {
                        new Point(cx - ft.Width / 2, cy + r + 2),
                        new Point(cx - ft.Width / 2, cy - r - ft.Height - 2),
                        new Point(cx + r + 3, cy - ft.Height / 2),
                        new Point(cx - r - ft.Width - 3, cy - ft.Height / 2),
                        new Point(cx - ft.Width / 2, cy + r + ft.Height + 4)
                    };
                    var pos = candidates[0];
                    foreach (var cand in candidates)
                    {
                        var rc = new Rect(cand.X - 2, cand.Y - 1, ft.Width + 4, ft.Height + 2);
                        if (!labelRects.Any(l => l.IntersectsWith(rc))) { pos = cand; break; }
                    }
                    var box = new Rect(pos.X - 2, pos.Y - 1, ft.Width + 4, ft.Height + 2);
                    labelRects.Add(box);
                    dc.DrawRectangle(ChartKit.WithOpacity(Brushes.White, 0.72), null, box);
                    dc.DrawText(ft, pos);
                }
            }

            // 色标
            if (ColorByValue)
            {
                double bw = 110, bx = w - ChartMargin - bw, by = top + 2;
                var grad = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
                grad.GradientStops.Add(new GradientStop(Color.FromRgb(0x5B, 0x8F, 0xF9), 0));
                grad.GradientStops.Add(new GradientStop(Color.FromRgb(0xF6, 0xBD, 0x16), 0.5));
                grad.GradientStops.Add(new GradientStop(Color.FromRgb(0xE8, 0x68, 0x4A), 1));
                grad.Freeze();
                dc.DrawRoundedRectangle(grad, null, new Rect(bx, by, bw, 8), 3, 3);
                var lo = ChartKit.Text(this, "0", 10, sub);
                var hi = ChartKit.Text(this, ChartKit.Number(vMax), 10, sub);
                dc.DrawText(lo, new Point(bx, by + 11));
                dc.DrawText(hi, new Point(bx + bw - hi.Width, by + 11));
            }
        }

        private static string FormatDeg(double v, bool lon)
        {
            string s = Math.Abs(v).ToString("0", CultureInfo.CurrentCulture);
            string dir = lon ? (v >= 0 ? "E" : "W") : (v >= 0 ? "N" : "S");
            return s + "°" + dir;
        }
    }
}
