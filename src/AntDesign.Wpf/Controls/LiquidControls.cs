using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    // ==================== 水波图 ====================

    public enum LiquidShape { Circle, Rect, Drop, Star }

    /// <summary>水波图：Percent 控制水位，两条正弦波相位错开流动，外轮廓可为圆形 / 矩形 / 水滴形。<para>English: WPF implementation of the antd Liquid component.</para></summary>
    public sealed class AntLiquid : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntLiquid),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntLiquid)d).InvalidateVisual());

        public static readonly DependencyProperty PercentProperty = RegV("Percent", 0.6);
        public static readonly DependencyProperty ShapeProperty = RegV("Shape", LiquidShape.Circle);
        public static readonly DependencyProperty FillProperty = RegV<Brush?>("Fill", null);
        public static readonly DependencyProperty BackgroundProperty = RegV<Brush?>("Background", null);
        public static readonly DependencyProperty OutlineProperty = RegV<Brush?>("Outline", null);
        public static readonly DependencyProperty WaveProperty = RegV("Wave", true);
        public static readonly DependencyProperty FormatProperty = RegV("Format", "{0:0%}");
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty OutlineThicknessProperty = RegV("OutlineThickness", 3d);
        /// <summary>百分比。<para>English: Gets or sets the Percent value.</para></summary>

        public double Percent { get => (double)GetValue(PercentProperty); set => SetValue(PercentProperty, value); }
        /// <summary>形状。<para>English: Gets or sets the Shape value.</para></summary>
        public LiquidShape Shape { get => (LiquidShape)GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
        /// <summary>获取或设置 Fill。<para>English: Gets or sets the Fill value.</para></summary>
        public Brush? Fill { get => (Brush?)GetValue(FillProperty); set => SetValue(FillProperty, value); }
        /// <summary>获取或设置 Background。<para>English: Gets or sets the Background value.</para></summary>
        public Brush? Background { get => (Brush?)GetValue(BackgroundProperty); set => SetValue(BackgroundProperty, value); }
        /// <summary>获取或设置 Outline。<para>English: Gets or sets the Outline value.</para></summary>
        public Brush? Outline { get => (Brush?)GetValue(OutlineProperty); set => SetValue(OutlineProperty, value); }
        /// <summary>获取或设置 Wave。<para>English: Gets or sets the Wave value.</para></summary>
        public bool Wave { get => (bool)GetValue(WaveProperty); set => SetValue(WaveProperty, value); }
        /// <summary>显示格式。<para>English: Gets or sets the Format value.</para></summary>
        public string Format { get => (string)GetValue(FormatProperty); set => SetValue(FormatProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 OutlineThickness。<para>English: Gets or sets the OutlineThickness value.</para></summary>
        public double OutlineThickness { get => (double)GetValue(OutlineThicknessProperty); set => SetValue(OutlineThicknessProperty, value); }

        private readonly DispatcherTimer _timer;
        private double _phase;

        public AntLiquid()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            _timer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(40) };
            _timer.Tick += (_, _) => { _phase += 0.06; InvalidateVisual(); };
            Loaded += (_, _) => { if (Wave) _timer.Start(); };
            Unloaded += (_, _) => _timer.Stop();
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            double s = Math.Min(double.IsInfinity(availableSize.Width) ? 240 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 240 : availableSize.Height);
            return new Size(s, s);
        }

        private static void BuildOutline(StreamGeometryContext ctx, Rect box, LiquidShape shape)
        {
            double w = box.Width, h = box.Height, x = box.Left, y = box.Top;
            if (shape == LiquidShape.Rect)
            {
                ctx.BeginFigure(new Point(x, y), true, true);
                ctx.LineTo(new Point(x + w, y), true, false); ctx.LineTo(new Point(x + w, y + h), true, false);
                ctx.LineTo(new Point(x, y + h), true, false);
            }
            else if (shape == LiquidShape.Star)
            {
                double cx0 = x + w / 2, cy0 = y + h / 2, R = Math.Min(w, h) / 2;
                for (int i = 0; i < 10; i++)
                {
                    double ang = -Math.PI / 2 + i * Math.PI / 5;
                    double rr = (i % 2 == 0) ? R : R * 0.44;
                    var pt = new Point(cx0 + Math.Cos(ang) * rr, cy0 + Math.Sin(ang) * rr);
                    if (i == 0) ctx.BeginFigure(pt, true, true); else ctx.LineTo(pt, true, false);
                }
            }
            else if (shape == LiquidShape.Drop)
            {
                ctx.BeginFigure(new Point(x + w / 2, y), true, true);
                ctx.BezierTo(new Point(x + w / 2 + w * 0.05, y + h * 0.3), new Point(x + w, y + h * 0.45), new Point(x + w, y + h * 0.68), true, false);
                ctx.ArcTo(new Point(x + w / 2, y + h), new Size(w / 2, h * 0.32), 0, false, SweepDirection.Clockwise, true, false);
                ctx.ArcTo(new Point(x, y + h * 0.68), new Size(w / 2, h * 0.32), 0, false, SweepDirection.Clockwise, true, false);
                ctx.BezierTo(new Point(x, y + h * 0.45), new Point(x + w / 2 - w * 0.05, y + h * 0.3), new Point(x + w / 2, y), true, false);
            }
            else
            {
                ctx.BeginFigure(new Point(x + w / 2, y), true, true);
                ctx.ArcTo(new Point(x + w, y + h / 2), new Size(w / 2, h / 2), 0, false, SweepDirection.Clockwise, true, false);
                ctx.ArcTo(new Point(x + w / 2, y + h), new Size(w / 2, h / 2), 0, false, SweepDirection.Clockwise, true, false);
                ctx.ArcTo(new Point(x, y + h / 2), new Size(w / 2, h / 2), 0, false, SweepDirection.Clockwise, true, false);
                ctx.ArcTo(new Point(x + w / 2, y), new Size(w / 2, h / 2), 0, false, SweepDirection.Clockwise, true, false);
            }
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            double inset = Math.Max(2, OutlineThickness);
            var box = new Rect(inset, inset, Math.Max(1, w - inset * 2), Math.Max(1, h - inset * 2));
            double p = Math.Max(0, Math.Min(1, Percent));

            var outline = new StreamGeometry();
            using (var ctx = outline.Open()) BuildOutline(ctx, box, Shape);
            outline.Freeze();
            var fillB = Fill ?? ChartKit.TryBrush("#5B8FF9") ?? Brushes.SteelBlue;
            var bgB = Background ?? ChartKit.WithOpacity(fillB, 0.1);
            var outB = Outline ?? fillB;

            dc.PushClip(outline);
            dc.DrawRectangle(bgB, null, box);
            double level = box.Bottom - box.Height * p;
            double amp = Math.Max(3, box.Width * 0.03);
            double wl = box.Width / 1.5;
            DrawWave(dc, box, level, amp, wl, _phase, ChartKit.WithOpacity(fillB, 0.45));
            DrawWave(dc, box, level, amp, wl, _phase + Math.PI, fillB);
            dc.Pop();

            dc.DrawGeometry(null, new Pen(outB, Math.Max(1, OutlineThickness)) { StartLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round }, outline);

            var tf = ChartKit.Text(this, ChartKit.Format(Format, p), Math.Max(14, box.Width * 0.16), TextBrush ?? Brushes.Black, true);
            dc.DrawText(tf, new Point(box.Left + box.Width / 2 - tf.Width / 2, box.Top + box.Height / 2 - tf.Height / 2));
        }

        private static void DrawWave(DrawingContext dc, Rect box, double level, double amp, double wl, double phase, Brush brush)
        {
            var g = new StreamGeometry();
            using (var ctx = g.Open())
            {
                ctx.BeginFigure(new Point(box.Left, level + Math.Sin(phase) * amp), true, false);
                for (double x = box.Left; x <= box.Right + wl; x += 6)
                    ctx.LineTo(new Point(x, level + Math.Sin((x - box.Left) / wl * 2 * Math.PI + phase) * amp), true, false);
                ctx.LineTo(new Point(box.Right + wl, box.Bottom + 20), true, false);
                ctx.LineTo(new Point(box.Left, box.Bottom + 20), true, false);
            }
            g.Freeze();
            dc.DrawGeometry(brush, null, g);
        }
    }

    // ==================== 玉珏图（RadialBar） ====================

    /// <summary>玉珏图：每个类别一段同心圆弧，弧长按数值占比；支持底轨、圆角端点、按值着色、堆叠与固定条宽。<para>English: WPF implementation of the antd Radial Bar Chart component.</para></summary>
    public sealed class AntRadialBarChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntRadialBarChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntRadialBarChart)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntRadialBarChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty LabelFieldProperty = Reg("LabelField", "label", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty SeriesFieldProperty = Reg("SeriesField", string.Empty, OnData);
        public static readonly DependencyProperty StackProperty = RegV("Stack", false);
        public static readonly DependencyProperty ColorByValueProperty = RegV("ColorByValue", false);
        public static readonly DependencyProperty ShowTrackProperty = RegV("ShowTrack", false);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", true);
        public static readonly DependencyProperty StartAngleProperty = RegV("StartAngle", -90d);
        public static readonly DependencyProperty SweepProperty = RegV("Sweep", 270d);
        /// <summary>分组：同一类别下多系列在同一环内按半径并排，而不是首尾堆叠。</summary>
        public static readonly DependencyProperty GroupedProperty = RegV("Grouped", false);
        /// <summary>条端圆角半径，大于 0 时条两端画成圆头，对标「圆角玉珏图」。</summary>
        public static readonly DependencyProperty CornerRadiusProperty = RegV("CornerRadius", 0d);
        /// <summary>目标值：在进度位置画一条标记线，配合动画呈现「运动目标进度环」。</summary>
        public static readonly DependencyProperty TargetValueProperty = RegV("TargetValue", double.NaN);
        /// <summary>是否让条从 0 生长到目标长度（缓出动画）。</summary>
        public static readonly DependencyProperty MotionProperty = RegV("Motion", false);
        public static readonly DependencyProperty BarWidthProperty = RegV("BarWidth", 12d);
        public static readonly DependencyProperty InnerRadiusRatioProperty = RegV("InnerRadiusRatio", 0.45);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty TrackBrushProperty = RegV<Brush?>("TrackBrush", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 LabelField。<para>English: Gets or sets the LabelField value.</para></summary>
        public string LabelField { get => (string)GetValue(LabelFieldProperty); set => SetValue(LabelFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>获取或设置 SeriesField。<para>English: Gets or sets the SeriesField value.</para></summary>
        public string SeriesField { get => (string)GetValue(SeriesFieldProperty); set => SetValue(SeriesFieldProperty, value); }
        /// <summary>获取或设置 Stack。<para>English: Gets or sets the Stack value.</para></summary>
        public bool Stack { get => (bool)GetValue(StackProperty); set => SetValue(StackProperty, value); }
        /// <summary>获取或设置 ColorByValue。<para>English: Gets or sets the ColorByValue value.</para></summary>
        public bool ColorByValue { get => (bool)GetValue(ColorByValueProperty); set => SetValue(ColorByValueProperty, value); }
        /// <summary>获取或设置 ShowTrack。<para>English: Gets or sets the ShowTrack value.</para></summary>
        public bool ShowTrack { get => (bool)GetValue(ShowTrackProperty); set => SetValue(ShowTrackProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 StartAngle。<para>English: Gets or sets the StartAngle value.</para></summary>
        public double StartAngle { get => (double)GetValue(StartAngleProperty); set => SetValue(StartAngleProperty, value); }
        /// <summary>获取或设置 Sweep。<para>English: Gets or sets the Sweep value.</para></summary>
        public double Sweep { get => (double)GetValue(SweepProperty); set => SetValue(SweepProperty, value); }
        /// <summary>获取或设置 Grouped。<para>English: Gets or sets the Grouped value.</para></summary>
        public bool Grouped { get => (bool)GetValue(GroupedProperty); set => SetValue(GroupedProperty, value); }
        /// <summary>圆角。<para>English: Gets or sets the CornerRadius value.</para></summary>
        public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
        /// <summary>获取或设置 TargetValue。<para>English: Gets or sets the TargetValue value.</para></summary>
        public double TargetValue { get => (double)GetValue(TargetValueProperty); set => SetValue(TargetValueProperty, value); }
        /// <summary>获取或设置 Motion。<para>English: Gets or sets the Motion value.</para></summary>
        public bool Motion { get => (bool)GetValue(MotionProperty); set => SetValue(MotionProperty, value); }
        /// <summary>获取或设置 BarWidth。<para>English: Gets or sets the BarWidth value.</para></summary>
        public double BarWidth { get => (double)GetValue(BarWidthProperty); set => SetValue(BarWidthProperty, value); }
        /// <summary>获取或设置 InnerRadiusRatio。<para>English: Gets or sets the InnerRadiusRatio value.</para></summary>
        public double InnerRadiusRatio { get => (double)GetValue(InnerRadiusRatioProperty); set => SetValue(InnerRadiusRatioProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }
        /// <summary>轨道色。<para>English: Gets or sets the TrackBrush value.</para></summary>
        public Brush? TrackBrush { get => (Brush?)GetValue(TrackBrushProperty); set => SetValue(TrackBrushProperty, value); }

        private readonly ChartAnimation _motion;

        public AntRadialBarChart()
        {
            _motion = new ChartAnimation(InvalidateVisual);
            Loaded += (_, _) => { if (Motion) _motion.Start(); };
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            double s = Math.Min(double.IsInfinity(availableSize.Width) ? 360 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 360 : availableSize.Height);
            return new Size(s, s);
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

            var items = rows.Select(r => (Label: ChartKit.Label(ChartKit.GetField(r, LabelField)), V: ChartKit.ToDouble(ChartKit.GetField(r, ValueField)),
                S: SeriesField.Length > 0 ? ChartKit.Label(ChartKit.GetField(r, SeriesField)) : string.Empty)).Where(i => !double.IsNaN(i.V)).ToList();
            var labels = items.Select(i => i.Label).Distinct().ToList();
            var seriesNames = items.Select(i => i.S).Distinct().ToList();
            double max = Stack ? labels.Max(l => items.Where(i => i.Label == l).Sum(i => i.V)) : items.Max(i => i.V);
            max = Math.Max(max, 1e-9);

            double y0 = 8;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(16, y0)); y0 += 26; }
            var center = new Point(w / 2, y0 + (h - y0 - 10) / 2);
            double outerR = Math.Min(w, h - y0) / 2 - 40;
            if (outerR < 24) return;
            double innerR = outerR * Math.Clamp(InnerRadiusRatio, 0.1, 0.9);
            int n = Math.Max(1, labels.Count);
            double ringGap = (outerR - innerR) / n;
            double bw = BarWidth > 0 ? Math.Min(BarWidth, ringGap * 0.8) : ringGap * 0.6;
            bool compact = ringGap < 16;

            for (int i = 0; i < labels.Count; i++)
            {
                double ringR = innerR + ringGap * (i + 0.5);
                double rIn = ringR - bw / 2, rOut = ringR + bw / 2;
                double a0 = StartAngle, sweep = Sweep;
                if (ShowTrack)
                {
                    var tg = new StreamGeometry();
                    using (var ctx = tg.Open()) Ring(ctx, center, rIn, rOut, a0, a0 + sweep);
                    tg.Freeze();
                    dc.DrawGeometry(TrackBrush ?? ChartKit.WithOpacity(sub, 0.12), null, tg);
                }

                var parts = items.Where(x => x.Label == labels[i]).ToList();
                bool grouped = Grouped && parts.Count > 1;
                if (!Stack && !grouped) parts = parts.Take(1).ToList();
                double grow = Motion ? _motion.Progress : 1;
                double cum = 0;
                // 分组：条宽按系列数拆成并排的窄环；堆叠：同一条上首尾相接
                double slotBw = grouped ? bw / parts.Count : bw;
                for (int k = 0; k < parts.Count; k++)
                {
                    var it = parts[k];
                    double len = it.V / max * sweep * grow;
                    if (len <= 0.05) continue;
                    double s0 = grouped ? a0 : a0 + cum, s1 = s0 + len;
                    if (!grouped) cum += len;
                    double itemR = grouped ? ringR - bw / 2 + slotBw * (k + 0.5) : ringR;
                    double itemIn = itemR - slotBw / 2, itemOut = itemR + slotBw / 2;
                    Brush brush = ColorByValue
                        ? (it.V / max < 0.5 ? palette[3] : it.V / max < 0.8 ? palette[0] : palette[1])
                        : (Stack || grouped ? palette[Math.Max(0, seriesNames.IndexOf(it.S)) % palette.Count] : palette[i % palette.Count]);
                    if (CornerRadius > 0 && !Stack)
                    {
                        // 圆头条：用 round cap 描一条弧线，端头自然收圆
                        var arc = new StreamGeometry();
                        using (var ctx = arc.Open())
                        {
                            ctx.BeginFigure(Pt(center, itemR, s0), false, false);
                            ctx.ArcTo(Pt(center, itemR, s1), new Size(itemR, itemR), 0, Math.Abs(s1 - s0) > 180, SweepDirection.Clockwise, true, false);
                        }
                        arc.Freeze();
                        var capPen = new Pen(brush, slotBw) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
                        dc.DrawGeometry(null, capPen, arc);
                    }
                    else
                    {
                        var g = new StreamGeometry();
                        using (var ctx = g.Open()) Ring(ctx, center, itemIn, itemOut, s0, s1);
                        g.Freeze();
                        dc.DrawGeometry(brush, null, g);
                    }
                }
                if (!double.IsNaN(TargetValue))
                {
                    // 目标标记：在目标角度上画一条贯穿条宽的短刻线
                    double ta = a0 + Math.Min(1, Math.Max(0, TargetValue / max)) * sweep;
                    var mf = new Pen(ChartKit.WithOpacity(sub, 0.7), 1.5) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, DashStyle = DashStyles.Dash };
                    dc.DrawLine(mf, Pt(center, rIn - 2, ta), Pt(center, rOut + 2, ta));
                }
                if (ShowLabel && !compact)
                {
                    // 标签贴在环起点外侧（角度按度算，不再混用弧度）
                    var lf = ChartKit.Text(this, labels[i], 11, sub);
                    double ldeg = a0 - 3;
                    double rad = ldeg * Math.PI / 180;
                    var p = new Point(center.X + Math.Cos(rad) * ringR, center.Y + Math.Sin(rad) * ringR);
                    double lx = Math.Cos(rad) >= 0 ? p.X + 6 : p.X - 6 - lf.Width;
                    dc.DrawText(lf, new Point(lx, p.Y - lf.Height / 2));
                }
            }
            if (ShowLabel && compact)
            {
                // 环太密：改画右侧图例，避免标签互相压盖
                double ly = y0 + 6, lx = Math.Max(w - 150, center.X + outerR + 18);
                for (int i = 0; i < labels.Count; i++)
                {
                    var lf = ChartKit.Text(this, labels[i], 11, sub);
                    dc.DrawRectangle(palette[i % palette.Count], null, new Rect(lx, ly + 3, 10, 10));
                    dc.DrawText(lf, new Point(lx + 16, ly));
                    ly += 19;
                }
            }
        }

        private static Point Pt(Point c, double r, double deg)
        {
            double rad = deg * Math.PI / 180;
            return new Point(c.X + Math.Cos(rad) * r, c.Y + Math.Sin(rad) * r);
        }

        private static void Ring(StreamGeometryContext ctx, Point c, double rIn, double rOut, double a0, double a1)
        {
            bool large = Math.Abs(a1 - a0) > 180;
            ctx.BeginFigure(Pt(c, rOut, a0), true, true);
            ctx.ArcTo(Pt(c, rOut, a1), new Size(rOut, rOut), 0, large, SweepDirection.Clockwise, true, false);
            ctx.LineTo(Pt(c, rIn, a1), true, false);
            ctx.ArcTo(Pt(c, rIn, a0), new Size(rIn, rIn), 0, large, SweepDirection.Counterclockwise, true, false);
        }
    }

    // ==================== 迷你图（Tiny） ====================

    public enum TinyKind { Area, Line, Column, Progress, Ring, RingProgress }

    /// <summary>迷你图：一列数值画成小面积 / 折线 / 柱，或进度条 / 进度环；可带参考线。<para>English: WPF implementation of the antd Tiny Chart component.</para></summary>
    public sealed class AntTinyChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntTinyChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntTinyChart)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntTinyChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty KindProperty = RegV("Kind", TinyKind.Area);
        public static readonly DependencyProperty ValueProperty = RegV("Value", double.NaN);
        public static readonly DependencyProperty MaxProperty = RegV("Max", double.NaN);
        public static readonly DependencyProperty ColorProperty = RegV<Brush?>("Color", null);
        public static readonly DependencyProperty TrackColorProperty = RegV<Brush?>("TrackColor", null);
        public static readonly DependencyProperty ShowReferenceProperty = RegV("ShowReference", false);
        public static readonly DependencyProperty ReferenceValueProperty = RegV("ReferenceValue", double.NaN);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 Kind。<para>English: Gets or sets the Kind value.</para></summary>
        public TinyKind Kind { get => (TinyKind)GetValue(KindProperty); set => SetValue(KindProperty, value); }
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>
        public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
        /// <summary>最大值。<para>English: Gets or sets the Max value.</para></summary>
        public double Max { get => (double)GetValue(MaxProperty); set => SetValue(MaxProperty, value); }
        /// <summary>颜色。<para>English: Gets or sets the Color value.</para></summary>
        public Brush? Color { get => (Brush?)GetValue(ColorProperty); set => SetValue(ColorProperty, value); }
        /// <summary>获取或设置 TrackColor。<para>English: Gets or sets the TrackColor value.</para></summary>
        public Brush? TrackColor { get => (Brush?)GetValue(TrackColorProperty); set => SetValue(TrackColorProperty, value); }
        /// <summary>获取或设置 ShowReference。<para>English: Gets or sets the ShowReference value.</para></summary>
        public bool ShowReference { get => (bool)GetValue(ShowReferenceProperty); set => SetValue(ShowReferenceProperty, value); }
        /// <summary>获取或设置 ReferenceValue。<para>English: Gets or sets the ReferenceValue value.</para></summary>
        public double ReferenceValue { get => (double)GetValue(ReferenceValueProperty); set => SetValue(ReferenceValueProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }

        public AntTinyChart()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(TrackColorProperty, "AntBorderSecondaryBrush");
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 160 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 40 : availableSize.Height);

        private List<double> Values()
        {
            var list = new List<double>();
            if (Data != null) foreach (var v in Data) { var d = ChartKit.ToDouble(v); if (!double.IsNaN(d)) list.Add(d); }
            return list;
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var color = Color ?? ChartKit.TryBrush("#5B8FF9") ?? Brushes.SteelBlue;
            var track = TrackColor ?? Brushes.LightGray;
            var text = TextBrush ?? Brushes.Black;

            if (Kind is TinyKind.Progress or TinyKind.Ring or TinyKind.RingProgress)
            {
                double maxV = double.IsNaN(Max) ? 100 : Max;
                var vals0 = Values();
                double v = double.IsNaN(Value) ? vals0.Sum() : Value;
                double ratio = Math.Max(0, Math.Min(1, v / (maxV == 0 ? 1 : maxV)));
                if (Kind == TinyKind.Progress)
                {
                    dc.DrawRoundedRectangle(track, null, new Rect(0, h / 2 - 4, w, 8), 4, 4);
                    if (ratio > 0) dc.DrawRoundedRectangle(color, null, new Rect(0, h / 2 - 4, Math.Max(8, w * ratio), 8), 4, 4);
                    var ft = ChartKit.Text(this, (ratio * 100).ToString("0.#", CultureInfo.CurrentCulture) + "%", 11, text, true);
                    dc.DrawText(ft, new Point(w - ft.Width, h / 2 - ft.Height - 6));
                }
                else
                {
                    double size = Math.Min(w, h);
                    var c = new Point(size / 2, size / 2);
                    double th = Math.Max(3, size * 0.1);
                    double outerR = size / 2 - th / 2 - 1;
                    dc.DrawEllipse(null, new Pen(track, th), c, outerR, outerR);
                    if (ratio > 0)
                    {
                        var g = new StreamGeometry();
                        using (var ctx = g.Open())
                        {
                            double a1 = -90 + 360 * ratio;
                            ctx.BeginFigure(new Point(c.X, c.Y - outerR), false, false);
                            ctx.ArcTo(new Point(c.X + Math.Cos(a1 * Math.PI / 180) * outerR, c.Y + Math.Sin(a1 * Math.PI / 180) * outerR),
                                new Size(outerR, outerR), 0, ratio > 0.5, SweepDirection.Clockwise, true, false);
                        }
                        g.Freeze();
                        dc.DrawGeometry(null, new Pen(color, th) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, g);
                    }
                    var ft = ChartKit.Text(this, (ratio * 100).ToString("0.#", CultureInfo.CurrentCulture) + "%", Math.Max(10, size * 0.2), text, true);
                    dc.DrawText(ft, new Point(c.X - ft.Width / 2, c.Y - ft.Height / 2));
                    if (Kind == TinyKind.RingProgress)
                    {
                        var sf = ChartKit.Text(this, ChartKit.Number(v) + " / " + ChartKit.Number(maxV), Math.Max(9, size * 0.1), text);
                        dc.DrawText(sf, new Point(c.X - sf.Width / 2, c.Y + ft.Height / 2 + 2));
                    }
                }
                return;
            }

            var vals = Values();
            if (vals.Count == 0) return;
            double min = vals.Min(), max = vals.Max();
            if (max - min < 1e-9) { min -= 1; max += 1; }
            double pad = 2;
            double X(int i) => pad + (vals.Count == 1 ? (w - pad * 2) / 2 : (double)i / (vals.Count - 1) * (w - pad * 2));
            double Y(double v) => h - pad - (v - min) / (max - min) * (h - pad * 2);

            if (ShowReference && !double.IsNaN(ReferenceValue))
            {
                var pen = new Pen(ChartKit.WithOpacity(text, 0.4), 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
                if (pen.CanFreeze) pen.Freeze();
                dc.DrawLine(pen, new Point(0, Y(ReferenceValue)), new Point(w, Y(ReferenceValue)));
            }

            if (Kind == TinyKind.Column)
            {
                double bw = (w - pad * 2) / vals.Count;
                double zero = Math.Max(min, 0);
                for (int i = 0; i < vals.Count; i++)
                    dc.DrawRectangle(ChartKit.WithOpacity(color, 0.85), null,
                        new Rect(pad + i * bw + bw * 0.15, Math.Min(Y(vals[i]), Y(zero)), Math.Max(1, bw * 0.7), Math.Max(1, Math.Abs(Y(vals[i]) - Y(zero)))));
                return;
            }

            var line = new Pen(color, 1.5) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
            if (line.CanFreeze) line.Freeze();
            if (Kind == TinyKind.Area)
            {
                var area = new StreamGeometry();
                using (var ctx = area.Open())
                {
                    ctx.BeginFigure(new Point(X(0), Y(vals[0])), true, true);
                    for (int i = 1; i < vals.Count; i++) ctx.LineTo(new Point(X(i), Y(vals[i])), true, false);
                    ctx.LineTo(new Point(X(vals.Count - 1), h - pad), true, false);
                    ctx.LineTo(new Point(X(0), h - pad), true, false);
                }
                area.Freeze();
                dc.DrawGeometry(ChartKit.WithOpacity(color, 0.2), null, area);
            }
            var lg = new StreamGeometry();
            using (var ctx = lg.Open())
            {
                ctx.BeginFigure(new Point(X(0), Y(vals[0])), false, false);
                for (int i = 1; i < vals.Count; i++) ctx.LineTo(new Point(X(i), Y(vals[i])), true, false);
            }
            lg.Freeze();
            dc.DrawGeometry(null, line, lg);
            dc.DrawEllipse(Brushes.White, new Pen(color, 1.5), new Point(X(vals.Count - 1), Y(vals[^1])), 2.5, 2.5);
        }
    }
}
