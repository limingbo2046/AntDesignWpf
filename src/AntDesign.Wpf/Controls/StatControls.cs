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
    // ==================== 箱线图 ====================

    /// <summary>箱线图：按 GroupField 分组，对 ValueField 自动计算五数（最小、Q1、中位、Q3、最大），画箱体、须线和离群点；也可用预计算字段。<para>English: WPF implementation of the antd Box Plot component.</para></summary>
    public sealed class AntBoxPlot : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntBoxPlot),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntBoxPlot)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntBoxPlot)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty GroupFieldProperty = Reg("GroupField", "group", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty ColorFieldProperty = Reg("ColorField", string.Empty, OnData);
        public static readonly DependencyProperty ShowOutliersProperty = RegV("ShowOutliers", true);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", true);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty GridBrushProperty = RegV<Brush?>("GridBrush", null);
        /// <summary>极坐标：每个分组放一圈，数值映射到角度，对标「极坐标箱线图」。</summary>
        public static readonly DependencyProperty PolarProperty = RegV("Polar", false);
        /// <summary>把每个原始样本点铺在箱体周围（对标「点集合结构」演示）。</summary>
        public static readonly DependencyProperty ShowPointsProperty = RegV("ShowPoints", false);
        /// <summary>是否绘制箱体/须线；配合 ShowPoints 可退化成「仅看原始点」。</summary>
        public static readonly DependencyProperty ShowBoxProperty = RegV("ShowBox", true);
        /// <summary>预计算统计量字段：min,q1,median,q3,max（按此顺序给 5 个字段名，开启后不再从原始样本算分位数）。</summary>
        public static readonly DependencyProperty StatsFieldsProperty = RegV("StatsFields", string.Empty);
        /// <summary>悬停显示统计量提示框（最小值 / Q1 / 中位数 / Q3 / 最大值）。</summary>
        public static readonly DependencyProperty ShowTooltipProperty = RegV("ShowTooltip", false);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 GroupField。<para>English: Gets or sets the GroupField value.</para></summary>
        public string GroupField { get => (string)GetValue(GroupFieldProperty); set => SetValue(GroupFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>获取或设置 ColorField。<para>English: Gets or sets the ColorField value.</para></summary>
        public string ColorField { get => (string)GetValue(ColorFieldProperty); set => SetValue(ColorFieldProperty, value); }
        /// <summary>获取或设置 ShowOutliers。<para>English: Gets or sets the ShowOutliers value.</para></summary>
        public bool ShowOutliers { get => (bool)GetValue(ShowOutliersProperty); set => SetValue(ShowOutliersProperty, value); }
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
        /// <summary>获取或设置 Polar。<para>English: Gets or sets the Polar value.</para></summary>
        public bool Polar { get => (bool)GetValue(PolarProperty); set => SetValue(PolarProperty, value); }
        /// <summary>获取或设置 ShowPoints。<para>English: Gets or sets the ShowPoints value.</para></summary>
        public bool ShowPoints { get => (bool)GetValue(ShowPointsProperty); set => SetValue(ShowPointsProperty, value); }
        /// <summary>获取或设置 ShowBox。<para>English: Gets or sets the ShowBox value.</para></summary>
        public bool ShowBox { get => (bool)GetValue(ShowBoxProperty); set => SetValue(ShowBoxProperty, value); }
        /// <summary>获取或设置 StatsFields。<para>English: Gets or sets the StatsFields value.</para></summary>
        public string StatsFields { get => (string)GetValue(StatsFieldsProperty); set => SetValue(StatsFieldsProperty, value); }
        /// <summary>获取或设置 ShowTooltip。<para>English: Gets or sets the ShowTooltip value.</para></summary>
        public bool ShowTooltip { get => (bool)GetValue(ShowTooltipProperty); set => SetValue(ShowTooltipProperty, value); }

        public AntBoxPlot()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        private int _hover = -1;
        private Rect _plot;
        private double _band;
        private List<(double Q1, double Med, double Q3, double Lo, double Hi)> _hitStats = new();
        private List<string> _hitNames = new();

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!ShowTooltip || _band <= 0 || _hitStats.Count == 0) return;
            var p = e.GetPosition(this);
            int idx = p.X >= _plot.Left && p.X <= _plot.Right && p.Y >= _plot.Top - 8 && p.Y <= _plot.Bottom + 20
                ? Math.Clamp((int)((p.X - _plot.Left) / _band), 0, _hitStats.Count - 1) : -1;
            if (idx != _hover) { _hover = idx; InvalidateVisual(); }
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hover != -1) { _hover = -1; InvalidateVisual(); }
        }

        private static double Quantile(List<double> sorted, double q)
        {
            if (sorted.Count == 0) return 0;
            double pos = (sorted.Count - 1) * q, lo = Math.Floor(pos), hi = Math.Ceiling(pos);
            return sorted[(int)lo] + (sorted[(int)hi] - sorted[(int)lo]) * (pos - lo);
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
            double y0 = 10;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(16, y0)); y0 += 28; }

            // 预计算统计量：min,q1,median,q3,max 直接读字段，不再从原始样本推算分位数
            var statFields = new List<string>();
            if (!string.IsNullOrWhiteSpace(StatsFields))
                statFields.AddRange(StatsFields.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
            bool precomputed = statFields.Count >= 5;

            var groups = rows.GroupBy(r => string.IsNullOrEmpty(GroupField) ? "值" : ChartKit.Label(ChartKit.GetField(r, GroupField)))
                .Select(g => (Name: g.Key, Vals: (precomputed
                        ? statFields.Select(f => ChartKit.ToDouble(ChartKit.GetField(g.First(), f)))
                        : g.Select(r => ChartKit.ToDouble(ChartKit.GetField(r, ValueField))))
                        .Where(v => !double.IsNaN(v)).OrderBy(v => v).ToList(),
                    Brush: ChartKit.ToBrush(ChartKit.GetField(g.First(), ColorField)))).Where(g => g.Vals.Count > 0).ToList();
            if (groups.Count == 0) return;

            double gMin = groups.Min(g => g.Vals[0]), gMax = groups.Max(g => g.Vals[^1]);
            var outliers = new List<(int G, double V)>();
            var stats = new List<(double Q1, double Med, double Q3, double Lo, double Hi)>();
            for (int i = 0; i < groups.Count; i++)
            {
                var v = groups[i].Vals;
                double q1 = Quantile(v, 0.25), med = Quantile(v, 0.5), q3 = Quantile(v, 0.75), iqr = q3 - q1;
                double lo = q1 - 1.5 * iqr, hi = q3 + 1.5 * iqr;
                double actualLo = v.Where(x => x >= lo).DefaultIfEmpty(q1).Min(), actualHi = v.Where(x => x <= hi).DefaultIfEmpty(q3).Max();
                foreach (var x in v) if (x < lo || x > hi) outliers.Add((i, (double)x));
                stats.Add((q1, med, q3, actualLo, actualHi));
            }
            if (precomputed)
            {
                var firstOf = new Dictionary<string, object>();
                foreach (var r in rows)
                {
                    var key = string.IsNullOrEmpty(GroupField) ? "值" : ChartKit.Label(ChartKit.GetField(r, GroupField));
                    if (!firstOf.ContainsKey(key)) firstOf[key] = r;
                }
                stats.Clear(); outliers.Clear();
                for (int i = 0; i < groups.Count; i++)
                {
                    var r = firstOf[groups[i].Name];
                    stats.Add((ChartKit.ToDouble(ChartKit.GetField(r, statFields[1])),
                               ChartKit.ToDouble(ChartKit.GetField(r, statFields[2])),
                               ChartKit.ToDouble(ChartKit.GetField(r, statFields[3])),
                               ChartKit.ToDouble(ChartKit.GetField(r, statFields[0])),
                               ChartKit.ToDouble(ChartKit.GetField(r, statFields[4]))));
                }
                gMin = stats.Min(s => s.Lo); gMax = stats.Max(s => s.Hi);
            }
            var ticks = ChartKit.Ticks(gMin, gMax, 5);

            // 极坐标：每组一圈，数值映射到角度（-90° 起顺时针）
            if (Polar)
            {
                DrawPolar(dc, groups, stats, outliers, ticks, w, h, y0, text, sub, palette);
                return;
            }

            var plot = new Rect(60, y0 + 4, Math.Max(1, w - 80), Math.Max(1, h - y0 - 44));
            double Y(double v) => plot.Bottom - (v - ticks[0]) / Math.Max(1e-9, ticks[^1] - ticks[0]) * plot.Height;
            _plot = plot; _band = plot.Width / Math.Max(1, groups.Count); _hitStats = stats; _hitNames = groups.Select(g => g.Name).ToList();
            var gridPen = new Pen(GridBrush ?? Brushes.LightGray, 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
            if (gridPen.CanFreeze) gridPen.Freeze();
            foreach (var t in ticks)
            {
                dc.DrawLine(gridPen, new Point(plot.Left, Y(t)), new Point(plot.Right, Y(t)));
                var ft = ChartKit.Text(this, ChartKit.Number(t), 11, sub);
                dc.DrawText(ft, new Point(plot.Left - 6 - ft.Width, Y(t) - ft.Height / 2));
            }
            double band = plot.Width / groups.Count;

            // 点集合：把每个样本按确定性抖动铺在箱体周围，用来对照「原始点 vs 统计量」
            if (ShowPoints)
            {
                for (int i = 0; i < groups.Count; i++)
                {
                    var vals = groups[i].Vals;
                    var dotBrush = ChartKit.WithOpacity(groups[i].Brush ?? palette[i % palette.Count], 0.5);
                    double cx0 = plot.Left + i * band + band / 2;
                    double spread = band * 0.34;
                    for (int k = 0; k < vals.Count; k++)
                    {
                        double t = (k * 0.6180339887498949) % 1.0;   // 黄金比序列，确定且分布均匀
                        double x = cx0 + (t - 0.5) * 2 * spread;
                        dc.DrawEllipse(dotBrush, null, new Point(x, Y(vals[k])), 2.1, 2.1);
                    }
                }
            }

            for (int i = 0; i < groups.Count; i++)
            {
                var s = stats[i];
                var brush = groups[i].Brush ?? palette[i % palette.Count];
                if (!ShowBox)
                {
                    var lf0 = ChartKit.Text(this, groups[i].Name, 11, sub);
                    dc.DrawText(lf0, new Point(plot.Left + i * band + band / 2 - lf0.Width / 2, plot.Bottom + 6));
                    continue;
                }
                double cx = plot.Left + i * band + band / 2, bw = band * 0.4;
                var whisker = new Pen(brush, 1.5);
                if (whisker.CanFreeze) whisker.Freeze();
                dc.DrawLine(whisker, new Point(cx, Y(s.Lo)), new Point(cx, Y(s.Q1)));
                dc.DrawLine(whisker, new Point(cx, Y(s.Q3)), new Point(cx, Y(s.Hi)));
                dc.DrawLine(whisker, new Point(cx - bw / 2, Y(s.Lo)), new Point(cx + bw / 2, Y(s.Lo)));
                dc.DrawLine(whisker, new Point(cx - bw / 2, Y(s.Hi)), new Point(cx + bw / 2, Y(s.Hi)));
                dc.DrawRectangle(ChartKit.WithOpacity(brush, 0.35), new Pen(brush, 1.5), new Rect(cx - bw / 2, Y(s.Q3), bw, Math.Max(1, Y(s.Q1) - Y(s.Q3))));
                dc.DrawLine(new Pen(brush, 2) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, new Point(cx - bw / 2, Y(s.Med)), new Point(cx + bw / 2, Y(s.Med)));
                if (ShowLabel)
                {
                    var mf = ChartKit.Text(this, ChartKit.Number(s.Med), 10, text, true);
                    dc.DrawText(mf, new Point(cx + bw / 2 + 4, Y(s.Med) - mf.Height / 2));
                }
                var lf = ChartKit.Text(this, groups[i].Name, 11, sub);
                dc.DrawText(lf, new Point(cx - lf.Width / 2, plot.Bottom + 6));
            }
            if (ShowOutliers) foreach (var (g, v) in outliers)
                dc.DrawEllipse(Brushes.White, new Pen(groups[g].Brush ?? palette[g % palette.Count], 1.5), new Point(plot.Left + g * band + band / 2, Y(v)), 3, 3);

            // 悬停提示框：五数概括（预计算与自动统计两种数据源共用）
            if (ShowTooltip && _hover >= 0 && _hover < stats.Count)
            {
                var hs = stats[_hover];
                var hb = groups[_hover].Brush ?? palette[_hover % palette.Count];
                var trows = new List<(Brush, string, string)>
                {
                    (hb, "最小值", ChartKit.Number(hs.Lo)),
                    (hb, "Q1", ChartKit.Number(hs.Q1)),
                    (hb, "中位数", ChartKit.Number(hs.Med)),
                    (hb, "Q3", ChartKit.Number(hs.Q3)),
                    (hb, "最大值", ChartKit.Number(hs.Hi))
                };
                var size = ChartKit.MeasureTooltip(this, groups[_hover].Name, trows);
                var at = ChartKit.PlaceTooltip(new Point(plot.Left + _hover * band + band / 2, plot.Top + 30), size, w, h);
                ChartKit.DrawTooltip(dc, this, new Rect(at, size), groups[_hover].Name, trows, text, Brushes.White, GridBrush ?? Brushes.LightGray);
            }
        }

        /// <summary>极坐标箱线：每组一个同心圆环，环带角度范围即四分位区间，须线和离群点沿环排布。</summary>
        private void DrawPolar(DrawingContext dc, List<(string Name, List<double> Vals, Brush? Brush)> groups,
            List<(double Q1, double Med, double Q3, double Lo, double Hi)> stats, List<(int G, double V)> outliers,
            List<double> ticks, double w, double h, double y0, Brush text, Brush sub, List<Brush> palette)
        {
            var c = new Point(w / 2, y0 + (h - y0) / 2);
            double rOut = Math.Min(w, h - y0) / 2 - 44;
            double rIn = Math.Max(26, rOut * 0.3);
            if (rOut < 40) return;
            int n = groups.Count;
            double band = (rOut - rIn) / n;
            double lo = stats.Min(s => s.Lo), hi = stats.Max(s => s.Hi);
            if (hi - lo < 1e-9) { lo -= 1; hi += 1; }
            double pad = (hi - lo) * 0.06; lo -= pad; hi += pad;
            double Ang(double v) => -90 + (v - lo) / (hi - lo) * 360;

            // 网格：按刻度画同心圆 + 角度标签
            var gridPen = new Pen(GridBrush ?? Brushes.LightGray, 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
            dc.DrawEllipse(null, gridPen, c, rOut, rOut);
            dc.DrawEllipse(null, gridPen, c, rIn, rIn);

            for (int i = 0; i < n; i++)
            {
                var s = stats[i];
                var b = groups[i].Brush ?? palette[i % palette.Count];
                double rc = rIn + band * (i + 0.5), th = Math.Min(band * 0.5, 20);
                double a1 = Ang(s.Q1), a3 = Ang(s.Q3), am = Ang(s.Med);
                // 每组一圈淡底轨，强化同心结构
                dc.DrawEllipse(null, new Pen(ChartKit.WithOpacity(GridBrush ?? Brushes.LightGray, 0.8), Math.Max(2, th)), c, rc, rc);
                var band2 = Ring(c, rc - th / 2, rc + th / 2, a3, a1);
                dc.DrawGeometry(ChartKit.WithOpacity(b, 0.4), new Pen(b, 1.4), band2);
                var whisk = new Pen(b, 1.4);
                // 须线沿圆周走弧，避免长距离弦线看起来像直尺
                dc.DrawGeometry(null, whisk, Ring(c, rc - 0.9, rc + 0.9, Ang(s.Lo), a1 - 0.4));
                dc.DrawGeometry(null, whisk, Ring(c, rc - 0.9, rc + 0.9, a3 + 0.4, Ang(s.Hi)));
                dc.DrawGeometry(null, new Pen(b, 2.4) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, Ring(c, rc - th / 2, rc + th / 2, am - 0.8, am + 0.8));
                // 类别名沿环外侧摆放
                double la = a3 + Math.Max(3, (a1 - a3) / 2);
                var lf = ChartKit.Text(this, groups[i].Name, 11, sub);
                var lp = Pt(c, rOut + 10, la);
                dc.DrawText(lf, new Point(lp.X - lf.Width / 2, lp.Y - lf.Height / 2));

            }
            if (ShowOutliers)
                foreach (var (g, v) in outliers)
                {
                    var b = groups[g].Brush ?? palette[g % palette.Count];
                    dc.DrawEllipse(Brushes.White, new Pen(b, 1.5), Pt(c, rIn + band * (g + 0.5), Ang(v)), 3, 3);
                }
            foreach (var tk in ticks.Where(v => v >= lo && v <= hi))
            {
                var ft = ChartKit.Text(this, ChartKit.Number(tk), 10, sub);
                var p = Pt(c, rIn - 8, Ang(tk));
                dc.DrawText(ft, new Point(p.X - ft.Width / 2, p.Y - ft.Height / 2));
            }
        }

        private static Point Pt(Point c, double r, double deg)
        {
            double rad = deg * Math.PI / 180;
            return new Point(c.X + Math.Cos(rad) * r, c.Y + Math.Sin(rad) * r);
        }

        /// <summary>环形扇带：内外半径 + 起止角度（度，顺时针为正）。</summary>
        private static Geometry Ring(Point c, double r0, double r1, double a0, double a1)
        {
            var g = new StreamGeometry();
            if (r1 <= r0 || Math.Abs(a1 - a0) < 0.01) return g;
            bool large = Math.Abs(a1 - a0) > 180;
            using (var ctx = g.Open())
            {
                ctx.BeginFigure(Pt(c, r1, a0), true, true);
                ctx.ArcTo(Pt(c, r1, a1), new Size(r1, r1), 0, large, SweepDirection.Clockwise, true, false);
                ctx.LineTo(Pt(c, r0, a1), true, false);
                ctx.ArcTo(Pt(c, r0, a0), new Size(r0, r0), 0, large, SweepDirection.Counterclockwise, true, false);
            }
            g.Freeze();
            return g;
        }
    }

    // ==================== 小提琴图 ====================

    /// <summary>小提琴图：对每组数值做高斯核密度估计，左右对称画轮廓，叠加箱线图中位线。<para>English: WPF implementation of the antd Violin Plot component.</para></summary>
    public sealed class AntViolinPlot : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntViolinPlot),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntViolinPlot)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntViolinPlot)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty GroupFieldProperty = Reg("GroupField", "group", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty ShowBoxProperty = RegV("ShowBox", true);
        /// <summary>预计算统计量字段：min,q1,median,q3,max（按此顺序给 5 个字段名，开启后不再从原始样本算分位数）。</summary>
        public static readonly DependencyProperty StatsFieldsProperty = RegV("StatsFields", string.Empty);
        /// <summary>悬停显示统计量提示框（最小值 / Q1 / 中位数 / Q3 / 最大值）。</summary>
        public static readonly DependencyProperty ShowTooltipProperty = RegV("ShowTooltip", false);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty GridBrushProperty = RegV<Brush?>("GridBrush", null);
        /// <summary>极坐标：每个分组放一圈，数值映射到角度，对标「极坐标箱线图」。</summary>
        public static readonly DependencyProperty PolarProperty = RegV("Polar", false);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 GroupField。<para>English: Gets or sets the GroupField value.</para></summary>
        public string GroupField { get => (string)GetValue(GroupFieldProperty); set => SetValue(GroupFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>获取或设置 ShowBox。<para>English: Gets or sets the ShowBox value.</para></summary>
        public bool ShowBox { get => (bool)GetValue(ShowBoxProperty); set => SetValue(ShowBoxProperty, value); }
        /// <summary>获取或设置 StatsFields。<para>English: Gets or sets the StatsFields value.</para></summary>
        public string StatsFields { get => (string)GetValue(StatsFieldsProperty); set => SetValue(StatsFieldsProperty, value); }
        /// <summary>获取或设置 ShowTooltip。<para>English: Gets or sets the ShowTooltip value.</para></summary>
        public bool ShowTooltip { get => (bool)GetValue(ShowTooltipProperty); set => SetValue(ShowTooltipProperty, value); }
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
        /// <summary>获取或设置 Polar。<para>English: Gets or sets the Polar value.</para></summary>
        public bool Polar { get => (bool)GetValue(PolarProperty); set => SetValue(PolarProperty, value); }

        private static Point Pt(Point c, double r, double deg)
        {
            double rad = deg * Math.PI / 180;
            return new Point(c.X + Math.Cos(rad) * r, c.Y + Math.Sin(rad) * r);
        }

        private static Geometry Ring(Point c, double r0, double r1, double a0, double a1)
        {
            var g = new StreamGeometry();
            if (r1 <= r0 || Math.Abs(a1 - a0) < 0.01) return g;
            bool large = Math.Abs(a1 - a0) > 180;
            using (var ctx = g.Open())
            {
                ctx.BeginFigure(Pt(c, r1, a0), true, true);
                ctx.ArcTo(Pt(c, r1, a1), new Size(r1, r1), 0, large, SweepDirection.Clockwise, true, false);
                ctx.LineTo(Pt(c, r0, a1), true, false);
                ctx.ArcTo(Pt(c, r0, a0), new Size(r0, r0), 0, large, SweepDirection.Counterclockwise, true, false);
            }
            g.Freeze();
            return g;
        }

        public AntViolinPlot()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        private static double Quantile(List<double> sorted, double q)
        {
            double pos = (sorted.Count - 1) * q, lo = Math.Floor(pos), hi = Math.Ceiling(pos);
            return sorted[(int)lo] + (sorted[(int)hi] - sorted[(int)lo]) * (pos - lo);
        }

        private static List<double> Density(List<double> v, int steps, out double lo, out double hi)
        {
            lo = v[0]; hi = v[^1];
            double sd = Math.Sqrt(v.Average(x => x * x) - v.Average() * v.Average());
            double bw = sd <= 0 ? 1 : 1.06 * sd * Math.Pow(v.Count, -0.2);
            lo -= bw * 2; hi += bw * 2;
            var d = new List<double>(steps + 1);
            for (int i = 0; i <= steps; i++)
            {
                double x = lo + (hi - lo) * i / steps, s = 0;
                foreach (var xi in v) { double u = (x - xi) / bw; s += Math.Exp(-0.5 * u * u); }
                d.Add(s / (v.Count * bw));
            }
            return d;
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
            double y0 = 10;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(16, y0)); y0 += 28; }

            var groups = rows.GroupBy(r => string.IsNullOrEmpty(GroupField) ? "值" : ChartKit.Label(ChartKit.GetField(r, GroupField)))
                .Select(g => (Name: g.Key, Vals: g.Select(r => ChartKit.ToDouble(ChartKit.GetField(r, ValueField))).Where(v => !double.IsNaN(v)).OrderBy(v => v).ToList()))
                .Where(g => g.Vals.Count > 0).ToList();
            if (groups.Count == 0) return;

            var ticks = ChartKit.Ticks(groups.Min(g => g.Vals[0]), groups.Max(g => g.Vals[^1]), 5);

            // 极坐标小提琴：每组一圈，数值走角度，密度沿半径鼓出
            if (Polar)
            {
                var pc = new Point(w / 2, y0 + (h - y0) / 2);
                double prOut = Math.Min(w, h - y0) / 2 - 46, prIn = prOut * 0.2;
                if (prOut < 40) return;
                int pn = groups.Count;
                double pband = (prOut - prIn) / pn;
                double plo = ticks[0], phi = ticks[^1];
                if (phi - plo < 1e-9) return;
                double PAng(double v) => -90 + (v - plo) / (phi - plo) * 360;
                dc.DrawEllipse(null, new Pen(GridBrush ?? Brushes.LightGray, 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) }, pc, prOut, prOut);
                for (int i = 0; i < pn; i++)
                {
                    var v = groups[i].Vals;
                    var d = Density(v, 40, out var lo2, out var hi2);
                    double dMax = Math.Max(1e-9, d.Max());
                    double rc = prIn + pband * (i + 0.5), half = Math.Min(pband * 0.42, 16);
                    var brush = palette[i % palette.Count];
                    var g = new StreamGeometry();
                    using (var ctx = g.Open())
                    {
                        for (int k = 0; k <= 40; k++)
                        {
                            double a = PAng(lo2 + (hi2 - lo2) * k / 40);
                            double r = rc + d[k] / dMax * half;
                            var pt = new Point(pc.X + Math.Cos(a * Math.PI / 180) * r, pc.Y + Math.Sin(a * Math.PI / 180) * r);
                            if (k == 0) ctx.BeginFigure(pt, true, true); else ctx.LineTo(pt, true, false);
                        }
                        for (int k = 40; k >= 0; k--)
                        {
                            double a = PAng(lo2 + (hi2 - lo2) * k / 40);
                            double r = rc - d[k] / dMax * half;
                            ctx.LineTo(new Point(pc.X + Math.Cos(a * Math.PI / 180) * r, pc.Y + Math.Sin(a * Math.PI / 180) * r), true, false);
                        }
                    }
                    g.Freeze();
                    dc.DrawGeometry(ChartKit.WithOpacity(brush, 0.45), new Pen(brush, 1.5), g);
                    if (ShowBox)
                    {
                        double q1 = Quantile(v, 0.25), med = Quantile(v, 0.5), q3 = Quantile(v, 0.75);
                        dc.DrawGeometry(null, new Pen(sub, 1.2), Ring(pc, rc - half * 0.9, rc + half * 0.9, PAng(q3), PAng(q1)));
                        dc.DrawGeometry(null, new Pen(brush, 2.4) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, Ring(pc, rc - half * 0.9, rc + half * 0.9, PAng(med) - 0.6, PAng(med) + 0.6));
                    }
                    var lf = ChartKit.Text(this, groups[i].Name, 11, sub);
                    var lp = Pt(pc, prOut + 10, PAng(hi2) + 6);
                    dc.DrawText(lf, new Point(lp.X - lf.Width / 2, lp.Y - lf.Height / 2));
                }
                return;
            }

            var plot = new Rect(60, y0 + 4, Math.Max(1, w - 80), Math.Max(1, h - y0 - 44));
            double Y(double v) => plot.Bottom - (v - ticks[0]) / Math.Max(1e-9, ticks[^1] - ticks[0]) * plot.Height;
            var gridPen = new Pen(GridBrush ?? Brushes.LightGray, 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
            if (gridPen.CanFreeze) gridPen.Freeze();
            foreach (var t in ticks)
            {
                dc.DrawLine(gridPen, new Point(plot.Left, Y(t)), new Point(plot.Right, Y(t)));
                var ft = ChartKit.Text(this, ChartKit.Number(t), 11, sub);
                dc.DrawText(ft, new Point(plot.Left - 6 - ft.Width, Y(t) - ft.Height / 2));
            }
            double band = plot.Width / groups.Count;
            for (int i = 0; i < groups.Count; i++)
            {
                var v = groups[i].Vals;
                var d = Density(v, 40, out var lo, out var hi);
                double dMax = Math.Max(1e-9, d.Max());
                double cx = plot.Left + i * band + band / 2, half = band * 0.38;
                var brush = palette[i % palette.Count];
                var left = new List<Point>(); var right = new List<Point>();
                for (int k = 0; k <= 40; k++)
                {
                    double y = Y(lo + (hi - lo) * k / 40), dx = d[k] / dMax * half;
                    left.Add(new Point(cx - dx, y)); right.Add(new Point(cx + dx, y));
                }
                var g = new StreamGeometry();
                using (var ctx = g.Open())
                {
                    ctx.BeginFigure(left[0], true, true);
                    for (int k = 1; k <= 40; k++) ctx.LineTo(left[k], true, false);
                    for (int k = 40; k >= 0; k--) ctx.LineTo(right[k], true, false);
                }
                g.Freeze();
                dc.DrawGeometry(ChartKit.WithOpacity(brush, 0.45), new Pen(brush, 1.5), g);
                if (ShowBox)
                {
                    double q1 = Quantile(v, 0.25), med = Quantile(v, 0.5), q3 = Quantile(v, 0.75);
                    dc.DrawRectangle(Brushes.White, new Pen(sub, 1), new Rect(cx - 4, Y(q3), 8, Math.Max(1, Y(q1) - Y(q3))));
                    dc.DrawLine(new Pen(brush, 2), new Point(cx - 6, Y(med)), new Point(cx + 6, Y(med)));
                }
                var lf = ChartKit.Text(this, groups[i].Name, 11, sub);
                dc.DrawText(lf, new Point(cx - lf.Width / 2, plot.Bottom + 6));
            }
        }
    }

    // ==================== 股票蜡烛图 ====================

    /// <summary>股票 K 线图：Open/High/Low/Close 字段，涨绿跌红（国内配色，可切换），叠加 N 日均线。<para>English: WPF implementation of the antd Stock Chart component.</para></summary>
    public sealed class AntStockChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntStockChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntStockChart)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntStockChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty DateFieldProperty = Reg("DateField", "date", OnData);
        public static readonly DependencyProperty OpenFieldProperty = Reg("OpenField", "open", OnData);
        public static readonly DependencyProperty HighFieldProperty = Reg("HighField", "high", OnData);
        public static readonly DependencyProperty LowFieldProperty = Reg("LowField", "low", OnData);
        public static readonly DependencyProperty CloseFieldProperty = Reg("CloseField", "close", OnData);
        public static readonly DependencyProperty MovingAverageProperty = RegV("MovingAverage", 0);
        public static readonly DependencyProperty UpBrushProperty = RegV<Brush?>("UpBrush", null);
        public static readonly DependencyProperty DownBrushProperty = RegV<Brush?>("DownBrush", null);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty GridBrushProperty = RegV<Brush?>("GridBrush", null);
        public static readonly DependencyProperty XDateFormatProperty = RegV("XDateFormat", "MM-dd");
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 DateField。<para>English: Gets or sets the DateField value.</para></summary>
        public string DateField { get => (string)GetValue(DateFieldProperty); set => SetValue(DateFieldProperty, value); }
        /// <summary>获取或设置 OpenField。<para>English: Gets or sets the OpenField value.</para></summary>
        public string OpenField { get => (string)GetValue(OpenFieldProperty); set => SetValue(OpenFieldProperty, value); }
        /// <summary>获取或设置 HighField。<para>English: Gets or sets the HighField value.</para></summary>
        public string HighField { get => (string)GetValue(HighFieldProperty); set => SetValue(HighFieldProperty, value); }
        /// <summary>获取或设置 LowField。<para>English: Gets or sets the LowField value.</para></summary>
        public string LowField { get => (string)GetValue(LowFieldProperty); set => SetValue(LowFieldProperty, value); }
        /// <summary>获取或设置 CloseField。<para>English: Gets or sets the CloseField value.</para></summary>
        public string CloseField { get => (string)GetValue(CloseFieldProperty); set => SetValue(CloseFieldProperty, value); }
        /// <summary>均线周期，0 为不画。</summary>
        public int MovingAverage { get => (int)GetValue(MovingAverageProperty); set => SetValue(MovingAverageProperty, value); }
        /// <summary>获取或设置 UpBrush。<para>English: Gets or sets the UpBrush value.</para></summary>
        public Brush? UpBrush { get => (Brush?)GetValue(UpBrushProperty); set => SetValue(UpBrushProperty, value); }
        /// <summary>获取或设置 DownBrush。<para>English: Gets or sets the DownBrush value.</para></summary>
        public Brush? DownBrush { get => (Brush?)GetValue(DownBrushProperty); set => SetValue(DownBrushProperty, value); }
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
        /// <summary>获取或设置 XDateFormat。<para>English: Gets or sets the XDateFormat value.</para></summary>
        public string XDateFormat { get => (string)GetValue(XDateFormatProperty); set => SetValue(XDateFormatProperty, value); }

        public AntStockChart()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 720 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        private sealed class Candle { public string Date = ""; public double O, H, L, C; }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            if (rows.Count == 0) return;
            var candles = rows.Select(r =>
            {
                var o = ChartKit.ToDouble(ChartKit.GetField(r, OpenField)); var c = ChartKit.ToDouble(ChartKit.GetField(r, CloseField));
                if (double.IsNaN(o) || double.IsNaN(c)) return null;
                var hi = ChartKit.ToDouble(ChartKit.GetField(r, HighField)); var lo = ChartKit.ToDouble(ChartKit.GetField(r, LowField));
                return new Candle { Date = ChartKit.Label(ChartKit.GetField(r, DateField)), O = o, C = c, H = double.IsNaN(hi) ? Math.Max(o, c) : hi, L = double.IsNaN(lo) ? Math.Min(o, c) : lo };
            }).Where(x => x != null).Select(x => x!).ToList();
            if (candles.Count == 0) return;

            var up = UpBrush ?? ChartKit.TryBrush("#5AD8A6") ?? Brushes.Green;
            var down = DownBrush ?? ChartKit.TryBrush("#E8684A") ?? Brushes.OrangeRed;
            var palette = ChartKit.ResolvePalette(Palette);
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            double y0 = 10;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(16, y0)); y0 += 28; }
            double legendY = y0;
            if (MovingAverage > 0) y0 += 20;   // 给均线图例单独留一行，避免和坐标轴顶部刻度叠字

            var closes = candles.Select(c => c.C).ToList();
            var ma = new List<double>();
            for (int i = 0; i < closes.Count; i++)
            {
                if (MovingAverage > 0 && i >= MovingAverage - 1) ma.Add(closes.Skip(i - MovingAverage + 1).Take(MovingAverage).Average());
                else ma.Add(double.NaN);
            }
            double min = candles.Min(c => c.L), max = candles.Max(c => c.H);
            if (MovingAverage > 0 && ma.Any(v => !double.IsNaN(v))) { min = Math.Min(min, ma.Where(v => !double.IsNaN(v)).Min()); max = Math.Max(max, ma.Where(v => !double.IsNaN(v)).Max()); }
            var ticks = ChartKit.Ticks(min, max, 5);
            var plot = new Rect(64, y0 + 4, Math.Max(1, w - 84), Math.Max(1, h - y0 - 48));
            double Y(double v) => plot.Bottom - (v - ticks[0]) / Math.Max(1e-9, ticks[^1] - ticks[0]) * plot.Height;
            var gridPen = new Pen(GridBrush ?? Brushes.LightGray, 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
            if (gridPen.CanFreeze) gridPen.Freeze();
            foreach (var t in ticks)
            {
                dc.DrawLine(gridPen, new Point(plot.Left, Y(t)), new Point(plot.Right, Y(t)));
                var ft = ChartKit.Text(this, ChartKit.Number(t), 11, sub);
                dc.DrawText(ft, new Point(plot.Left - 6 - ft.Width, Y(t) - ft.Height / 2));
            }
            double band = plot.Width / candles.Count, bw = Math.Max(2, band * 0.6);
            for (int i = 0; i < candles.Count; i++)
            {
                var c = candles[i];
                double x = plot.Left + i * band + band / 2;
                var brush = c.C >= c.O ? up : down;
                var pen = new Pen(brush, 1);
                if (pen.CanFreeze) pen.Freeze();
                dc.DrawLine(pen, new Point(x, Y(c.H)), new Point(x, Y(c.L)));
                double top = Y(Math.Max(c.O, c.C)), bh = Math.Max(1, Math.Abs(Y(c.O) - Y(c.C)));
                dc.DrawRectangle(brush, pen, new Rect(x - bw / 2, top, bw, bh));
                if (i % Math.Max(1, candles.Count / 8) == 0)
                {
                    var ft = ChartKit.Fit(this, c.Date, 10, sub, band * 4);
                    dc.DrawText(ft, new Point(x - ft.Width / 2, plot.Bottom + 6));
                }
            }
            if (MovingAverage > 0)
            {
                var pts = new List<Point>();
                for (int i = 0; i < candles.Count; i++) if (!double.IsNaN(ma[i])) pts.Add(new Point(plot.Left + i * band + band / 2, Y(ma[i])));
                if (pts.Count > 1)
                {
                    var g = new StreamGeometry();
                    using (var ctx = g.Open()) { ctx.BeginFigure(pts[0], false, false); foreach (var p in pts.Skip(1)) ctx.LineTo(p, true, false); }
                    g.Freeze();
                    var pen = new Pen(palette[0], 1.5) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
                    if (pen.CanFreeze) pen.Freeze();
                    dc.DrawGeometry(null, pen, g);
                    var lf = ChartKit.Text(this, "MA" + MovingAverage, 11, text);
                    dc.DrawRectangle(palette[0], null, new Rect(16, legendY, 10, 10));
                    dc.DrawText(lf, new Point(30, legendY - 2));
                }
            }
        }
    }

    // ==================== 双轴图 ====================

    /// <summary>双轴图：柱（左轴）+ 折线（右轴）组合，支持多柱多线、堆叠柱、百分比柱。<para>English: WPF implementation of the antd Dual Axes Chart component.</para></summary>
    public sealed class AntDualAxesChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntDualAxesChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntDualAxesChart)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntDualAxesChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty XFieldProperty = Reg("XField", "x", OnData);
        /// <summary>按左轴画柱的字段名列表。</summary>
        public static readonly DependencyProperty ColumnFieldsProperty = Reg<IEnumerable?>("ColumnFields", null, OnData);
        /// <summary>按右轴画折线的字段名列表。</summary>
        public static readonly DependencyProperty LineFieldsProperty = Reg<IEnumerable?>("LineFields", null, OnData);
        public static readonly DependencyProperty ThirdLineFieldsProperty = Reg<IEnumerable?>("ThirdLineFields", null, OnData);
        public static readonly DependencyProperty ThirdTitleProperty = RegV("ThirdTitle", string.Empty);
        public static readonly DependencyProperty StackColumnsProperty = RegV("StackColumns", false);
        /// <summary>百分比堆叠柱：每根堆叠柱归一到 100%，对标「百分比柱与折线」。</summary>
        public static readonly DependencyProperty PercentColumnsProperty = RegV("PercentColumns", false);
        /// <summary>区间柱：给两个字段名（低值/高值），柱子在两者之间浮动，对标「区间柱与折线」。</summary>
        public static readonly DependencyProperty RangeFieldsProperty = RegV<IEnumerable?>("RangeFields", null);
        /// <summary>帕累托图：柱按数值降序排列，并叠加一条累计百分比折线（右轴 0~100）。</summary>
        public static readonly DependencyProperty ParetoProperty = RegV("Pareto", false);
        public static readonly DependencyProperty SmoothProperty = RegV("Smooth", false);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", false);
        public static readonly DependencyProperty LeftTitleProperty = RegV("LeftTitle", string.Empty);
        public static readonly DependencyProperty RightTitleProperty = RegV("RightTitle", string.Empty);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty GridBrushProperty = RegV<Brush?>("GridBrush", null);
        public static readonly DependencyProperty AnimateProperty = RegV("Animate", true);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 XField。<para>English: Gets or sets the XField value.</para></summary>
        public string XField { get => (string)GetValue(XFieldProperty); set => SetValue(XFieldProperty, value); }
        /// <summary>获取或设置 ColumnFields。<para>English: Gets or sets the ColumnFields value.</para></summary>
        public IEnumerable? ColumnFields { get => (IEnumerable?)GetValue(ColumnFieldsProperty); set => SetValue(ColumnFieldsProperty, value); }
        /// <summary>获取或设置 LineFields。<para>English: Gets or sets the LineFields value.</para></summary>
        public IEnumerable? LineFields { get => (IEnumerable?)GetValue(LineFieldsProperty); set => SetValue(LineFieldsProperty, value); }
        /// <summary>获取或设置 ThirdLineFields。<para>English: Gets or sets the ThirdLineFields value.</para></summary>
        public IEnumerable? ThirdLineFields { get => (IEnumerable?)GetValue(ThirdLineFieldsProperty); set => SetValue(ThirdLineFieldsProperty, value); }
        /// <summary>获取或设置 ThirdTitle。<para>English: Gets or sets the ThirdTitle value.</para></summary>
        public string ThirdTitle { get => (string)GetValue(ThirdTitleProperty); set => SetValue(ThirdTitleProperty, value); }
        /// <summary>获取或设置 StackColumns。<para>English: Gets or sets the StackColumns value.</para></summary>
        public bool StackColumns { get => (bool)GetValue(StackColumnsProperty); set => SetValue(StackColumnsProperty, value); }
        /// <summary>获取或设置 PercentColumns。<para>English: Gets or sets the PercentColumns value.</para></summary>
        public bool PercentColumns { get => (bool)GetValue(PercentColumnsProperty); set => SetValue(PercentColumnsProperty, value); }
        /// <summary>获取或设置 RangeFields。<para>English: Gets or sets the RangeFields value.</para></summary>
        public IEnumerable? RangeFields { get => (IEnumerable?)GetValue(RangeFieldsProperty); set => SetValue(RangeFieldsProperty, value); }
        /// <summary>获取或设置 Pareto。<para>English: Gets or sets the Pareto value.</para></summary>
        public bool Pareto { get => (bool)GetValue(ParetoProperty); set => SetValue(ParetoProperty, value); }
        /// <summary>获取或设置 Smooth。<para>English: Gets or sets the Smooth value.</para></summary>
        public bool Smooth { get => (bool)GetValue(SmoothProperty); set => SetValue(SmoothProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 LeftTitle。<para>English: Gets or sets the LeftTitle value.</para></summary>
        public string LeftTitle { get => (string)GetValue(LeftTitleProperty); set => SetValue(LeftTitleProperty, value); }
        /// <summary>获取或设置 RightTitle。<para>English: Gets or sets the RightTitle value.</para></summary>
        public string RightTitle { get => (string)GetValue(RightTitleProperty); set => SetValue(RightTitleProperty, value); }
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
        /// <summary>获取或设置 Animate。<para>English: Gets or sets the Animate value.</para></summary>
        public bool Animate { get => (bool)GetValue(AnimateProperty); set => SetValue(AnimateProperty, value); }

        private readonly ChartAnimation _anim;
        private double _p = 1;

        public AntDualAxesChart()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
            _anim = new ChartAnimation(() => InvalidateVisual()) { Duration = 700 };
            Loaded += (_, _) => { if (Animate) { _p = 0; _anim.Start(); } };
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 720 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        private static List<string> Names(IEnumerable? e)
        {
            if (e == null) return new List<string>();
            if (e is string s) return s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            return e.Cast<object?>().Select(ChartKit.Label).Where(x => x.Length > 0).ToList();
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            var cols = Names(ColumnFields); var lines = Names(LineFields); var thirds = Names(ThirdLineFields);
            if (rows.Count == 0 || (cols.Count == 0 && lines.Count == 0 && thirds.Count == 0)) return;
            double[] cumPct = Array.Empty<double>();
            if (Pareto && cols.Count > 0)
            {
                // 帕累托：按第一列降序，并算出累计占比当作右轴折线
                rows = rows.OrderByDescending(r => ChartKit.ToDouble(ChartKit.GetField(r, cols[0]))).ToList();
                double sum = rows.Sum(r => Math.Max(0, ChartKit.ToDouble(ChartKit.GetField(r, cols[0]))));
                sum = Math.Max(sum, 1e-9);
                cumPct = new double[rows.Count];
                double run = 0;
                for (int i = 0; i < rows.Count; i++)
                {
                    run += Math.Max(0, ChartKit.ToDouble(ChartKit.GetField(rows[i], cols[0])));
                    cumPct[i] = run / sum * 100;
                }
                lines.RemoveAll(l => l == "__cum");
                lines.Insert(0, "__cum");
            }
            var palette = ChartKit.ResolvePalette(Palette);
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            _p = Animate ? _anim.Progress : 1;

            double y0 = 10;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(16, y0)); y0 += 28; }
            double lx = 16;
            foreach (var (name, i) in cols.Select((n, i) => (n, i)))
            {
                dc.DrawRectangle(palette[i % palette.Count], null, new Rect(lx, y0 + 4, 10, 10));
                var ft = ChartKit.Text(this, name, 12, text); dc.DrawText(ft, new Point(lx + 14, y0)); lx += 14 + ft.Width + 16;
            }
            foreach (var (name, i) in lines.Select((n, i) => (n, i)))
            {
                dc.DrawLine(new Pen(palette[(cols.Count + i) % palette.Count], 2), new Point(lx, y0 + 9), new Point(lx + 14, y0 + 9));
                dc.DrawEllipse(Brushes.White, new Pen(palette[(cols.Count + i) % palette.Count], 2), new Point(lx + 7, y0 + 9), 2.5, 2.5);
                var legendName = name == "__cum" ? "累计占比" : name;
                var ft = ChartKit.Text(this, legendName, 12, text); dc.DrawText(ft, new Point(lx + 18, y0)); lx += 18 + ft.Width + 16;
            }
            foreach (var (name, i) in thirds.Select((n, i) => (n, i)))
            {
                var pen3 = new Pen(palette[(cols.Count + lines.Count + i) % palette.Count], 2) { DashStyle = new DashStyle(new double[] { 4, 2 }, 0) };
                dc.DrawLine(pen3, new Point(lx, y0 + 9), new Point(lx + 14, y0 + 9));
                var ft = ChartKit.Text(this, name, 12, text); dc.DrawText(ft, new Point(lx + 18, y0)); lx += 18 + ft.Width + 16;
            }
            y0 += 30;

            var xs = rows.Select(r => ChartKit.Label(ChartKit.GetField(r, XField))).ToList();
            var plot = new Rect(64, y0 + 4, Math.Max(1, w - (thirds.Count > 0 ? 138 : 84)), Math.Max(1, h - y0 - 48));
            // 区间柱字段（低, 高）
            var rangeFields = new List<string>();
            if (RangeFields is string rfs) rangeFields.AddRange(rfs.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
            else if (RangeFields != null) foreach (var rf in RangeFields) rangeFields.Add(ChartKit.Label(rf));
            if (rangeFields.Count >= 2)
            {
                var rb = ChartKit.WithOpacity(palette[(cols.Count + lines.Count) % palette.Count], 0.45);
                dc.DrawRectangle(rb, new Pen(palette[(cols.Count + lines.Count) % palette.Count], 1), new Rect(lx, y0 - 26 + 4, 10, 10));
                var rft = ChartKit.Text(this, "区间 " + rangeFields[0] + "–" + rangeFields[1], 12, text);
                dc.DrawText(rft, new Point(lx + 14, y0 - 26)); lx += 14 + rft.Width + 16;
            }

            double colMax = PercentColumns && StackColumns ? 100
                : cols.Count == 0
                    ? rangeFields.Count >= 2
                        ? rows.Max(r => Math.Max(0, ChartKit.ToDouble(ChartKit.GetField(r, rangeFields[1]))))
                        : (lines.Count > 0 ? rows.Max(r => Math.Max(0, ChartKit.ToDouble(ChartKit.GetField(r, lines[0])))) : 0)
                    : rows.Max(r => StackColumns ? cols.Sum(c => Math.Max(0, ChartKit.ToDouble(ChartKit.GetField(r, c)))) : cols.Max(c => Math.Max(0, ChartKit.ToDouble(ChartKit.GetField(r, c)))));
            if (!(PercentColumns && StackColumns) && rangeFields.Count >= 2)
                colMax = Math.Max(colMax, rows.Max(r => Math.Max(0, ChartKit.ToDouble(ChartKit.GetField(r, rangeFields[1])))));
            double lineMax = Pareto && cumPct.Length > 0 ? 100
                : lines.Count == 0 ? 0 : rows.Max(r => lines.Max(c => ChartKit.ToDouble(ChartKit.GetField(r, c))));
            var lTicks = ChartKit.Ticks(0, Math.Max(1, colMax), 5); var rTicks = ChartKit.Ticks(0, Math.Max(1, lineMax), 5);
            double YL(double v) => plot.Bottom - v / Math.Max(1e-9, lTicks[^1]) * plot.Height;
            double YR(double v) => plot.Bottom - v / Math.Max(1e-9, rTicks[^1]) * plot.Height;
            double thirdMax = thirds.Count == 0 ? 0 : rows.Max(r => thirds.Max(c => ChartKit.ToDouble(ChartKit.GetField(r, c))));
            var tTicks = ChartKit.Ticks(0, Math.Max(1, thirdMax), 5);
            double YT(double v) => plot.Bottom - v / Math.Max(1e-9, tTicks[^1]) * plot.Height;
            var gridPen = new Pen(GridBrush ?? Brushes.LightGray, 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
            if (gridPen.CanFreeze) gridPen.Freeze();
            for (int i = 0; i < lTicks.Count; i++)
            {
                double y = YL(lTicks[i]);
                dc.DrawLine(gridPen, new Point(plot.Left, y), new Point(plot.Right, y));
                var lf = ChartKit.Text(this, ChartKit.Number(lTicks[i]), 11, sub);
                dc.DrawText(lf, new Point(plot.Left - 6 - lf.Width, y - lf.Height / 2));
                if (i < rTicks.Count) { var rf = ChartKit.Text(this, ChartKit.Number(rTicks[i]), 11, sub); dc.DrawText(rf, new Point(plot.Right + 6, y - rf.Height / 2)); }
                if (i < tTicks.Count && thirds.Count > 0)
                {
                    var t3 = ChartKit.Text(this, ChartKit.Number(tTicks[i]), 11, palette[(cols.Count + lines.Count) % palette.Count]);
                    dc.DrawText(t3, new Point(plot.Right + 58, y - t3.Height / 2));
                }
            }
            if (!string.IsNullOrEmpty(LeftTitle)) { var ft = ChartKit.Text(this, LeftTitle, 11, sub); dc.DrawText(ft, new Point(plot.Left - 6 - ft.Width, plot.Bottom + 22)); }
            if (!string.IsNullOrEmpty(RightTitle)) { var ft = ChartKit.Text(this, RightTitle, 11, sub); dc.DrawText(ft, new Point(plot.Right + 6, plot.Bottom + 22)); }
            if (!string.IsNullOrEmpty(ThirdTitle) && thirds.Count > 0) { var ft = ChartKit.Text(this, ThirdTitle, 11, palette[(cols.Count + lines.Count) % palette.Count]); dc.DrawText(ft, new Point(plot.Right + 58, plot.Bottom + 22)); }

            double band = plot.Width / Math.Max(1, xs.Count);
            bool dualMode = StackColumns && rangeFields.Count >= 2;   // 堆叠柱与区间柱并排，各占半边
            // 区间柱：低值到高值之间填充（画在柱之下，避免遮住分组柱）
            if (rangeFields.Count >= 2)
            {
                var rangeBrush = ChartKit.WithOpacity(palette[(cols.Count + lines.Count) % palette.Count], 0.45);
                double rw = band * (cols.Count == 0 ? 0.5 : dualMode ? 0.34 : 0.56);
                for (int i = 0; i < xs.Count; i++)
                {
                    double loV = ChartKit.ToDouble(ChartKit.GetField(rows[i], rangeFields[0]));
                    double hiV = ChartKit.ToDouble(ChartKit.GetField(rows[i], rangeFields[1]));
                    if (double.IsNaN(loV) || double.IsNaN(hiV)) continue;
                    double yTop = YL(hiV * _p), yBot = YL(loV * _p);
                    double rx = plot.Left + i * band + (band - rw) / 2 + (dualMode ? band * 0.16 : 0);
                    dc.DrawRectangle(rangeBrush, null, new Rect(rx, yTop, Math.Max(1, rw), Math.Max(1, yBot - yTop)));
                    if (ShowLabel)
                    {
                        var lf2 = ChartKit.Text(this, ChartKit.Number(hiV), 10, text, true);
                        dc.DrawText(lf2, new Point(rx + (rw - lf2.Width) / 2, yTop - lf2.Height - 2));
                    }
                }
            }
            // 柱
            for (int i = 0; i < xs.Count; i++)
            {
                double rowTotal = Math.Max(1e-9, cols.Sum(c => Math.Max(0, ChartKit.ToDouble(ChartKit.GetField(rows[i], c)))));
                double cum = 0; double cw = StackColumns ? band * (dualMode ? 0.34 : 0.5) : band * 0.7 / Math.Max(1, cols.Count);
                for (int k = 0; k < cols.Count; k++)
                {
                    double raw = Math.Max(0, ChartKit.ToDouble(ChartKit.GetField(rows[i], cols[k])));
                    double v = (PercentColumns && StackColumns ? raw / rowTotal * 100 : raw) * _p;
                    double x = StackColumns ? plot.Left + i * band + (band - cw) / 2 - (dualMode ? band * 0.16 : 0) : plot.Left + i * band + band * 0.15 + k * cw;
                    double top = StackColumns ? YL(cum + v) : YL(v), bh = Math.Max(0, (StackColumns ? YL(cum) : plot.Bottom) - top);
                    dc.DrawRectangle(ChartKit.WithOpacity(palette[k % palette.Count], 0.85), null, new Rect(x, top, Math.Max(1, cw - (StackColumns ? 0 : 2)), bh));
                    if (ShowLabel && v > 0) { var vf = ChartKit.Text(this, ChartKit.Number(v), 10, text, true); dc.DrawText(vf, new Point(x + (cw - vf.Width) / 2, top - vf.Height - 2)); }
                    if (StackColumns) cum += v;
                }
                int step = Math.Max(1, (int)Math.Ceiling(xs.Count * 44.0 / Math.Max(1, plot.Width)));
                if (i % step == 0) { var xf = ChartKit.Fit(this, xs[i], 11, sub, band * step * 0.9); dc.DrawText(xf, new Point(plot.Left + i * band + band / 2 - xf.Width / 2, plot.Bottom + 6)); }
            }
            // 线
            for (int k = 0; k < lines.Count; k++)
            {
                var pts = new List<Point>();
                for (int i = 0; i < xs.Count; i++)
                {
                    double v = Pareto && lines[k] == "__cum" && i < cumPct.Length
                        ? cumPct[i]
                        : ChartKit.ToDouble(ChartKit.GetField(rows[i], lines[k]));
                    if (!double.IsNaN(v)) pts.Add(new Point(plot.Left + i * band + band / 2, YR(v * _p)));
                }
                if (pts.Count < 2) continue;
                var brush = palette[(cols.Count + k) % palette.Count];
                var g = new StreamGeometry();
                using (var ctx = g.Open())
                {
                    ctx.BeginFigure(pts[0], false, false);
                    if (Smooth)
                        for (int i = 1; i < pts.Count; i++)
                        {
                            var p1 = pts[i - 1]; var p2 = pts[i]; var p0 = pts[Math.Max(0, i - 2)]; var p3 = pts[Math.Min(pts.Count - 1, i + 1)];
                            ctx.BezierTo(new Point(p1.X + (p2.X - p0.X) / 6, p1.Y + (p2.Y - p0.Y) / 6), new Point(p2.X - (p3.X - p1.X) / 6, p2.Y - (p3.Y - p1.Y) / 6), p2, true, false);
                        }
                    else foreach (var p in pts.Skip(1)) ctx.LineTo(p, true, false);
                }
                g.Freeze();
                var pen = new Pen(brush, 2) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
                if (pen.CanFreeze) pen.Freeze();
                dc.DrawGeometry(null, pen, g);
                foreach (var p in pts) dc.DrawEllipse(Brushes.White, new Pen(brush, 2), p, 3, 3);
            }

            // 第三条轴（虚线 + 独立刻度），用于「三轴」这类多量纲演示
            for (int k = 0; k < thirds.Count; k++)
            {
                var pts3 = new List<Point>();
                for (int i = 0; i < xs.Count; i++)
                {
                    double v = ChartKit.ToDouble(ChartKit.GetField(rows[i], thirds[k]));
                    if (!double.IsNaN(v)) pts3.Add(new Point(plot.Left + i * band + band / 2, YT(v * _p)));
                }
                if (pts3.Count < 2) continue;
                var b3 = palette[(cols.Count + lines.Count + k) % palette.Count];
                var pen3 = new Pen(b3, 1.8) { DashStyle = new DashStyle(new double[] { 4, 2 }, 0) };
                if (pen3.CanFreeze) pen3.Freeze();
                for (int i = 1; i < pts3.Count; i++) dc.DrawLine(pen3, pts3[i - 1], pts3[i]);
                foreach (var p in pts3) dc.DrawEllipse(Brushes.White, new Pen(b3, 1.5), p, 2.4, 2.4);
            }
        }
    }
}
