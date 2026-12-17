using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>
    /// 工业电子时钟：七段数码管点阵 + 深色面板 + 呼吸式秒点，纯矢量绘制。
    /// 默认实时走时，也可关闭 Live 固定显示某个时刻。
    /// <para>English: WPF implementation of the antd Industrial Clock component.</para></summary>
    public class AntIndustrialClock : FrameworkElement
    {
        public static readonly DependencyProperty LiveProperty = DependencyProperty.Register(
            nameof(Live), typeof(bool), typeof(AntIndustrialClock),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender, OnLiveChanged));

        public static readonly DependencyProperty TimeProperty = DependencyProperty.Register(
            nameof(Time), typeof(DateTime), typeof(AntIndustrialClock),
            new FrameworkPropertyMetadata(DateTime.Now, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty Is24HourProperty = DependencyProperty.Register(
            nameof(Is24Hour), typeof(bool), typeof(AntIndustrialClock),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ShowSecondsProperty = DependencyProperty.Register(
            nameof(ShowSeconds), typeof(bool), typeof(AntIndustrialClock),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ShowDateProperty = DependencyProperty.Register(
            nameof(ShowDate), typeof(bool), typeof(AntIndustrialClock),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ShowWeekdayProperty = DependencyProperty.Register(
            nameof(ShowWeekday), typeof(bool), typeof(AntIndustrialClock),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty BlinkColonProperty = DependencyProperty.Register(
            nameof(BlinkColon), typeof(bool), typeof(AntIndustrialClock),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(
            nameof(Caption), typeof(string), typeof(AntIndustrialClock),
            new FrameworkPropertyMetadata("SYSTEM TIME", FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty AccentBrushProperty = DependencyProperty.Register(
            nameof(AccentBrush), typeof(Brush), typeof(AntIndustrialClock),
            new FrameworkPropertyMetadata(Brushes.Goldenrod, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty PanelBrushProperty = DependencyProperty.Register(
            nameof(PanelBrush), typeof(Brush), typeof(AntIndustrialClock),
            new FrameworkPropertyMetadata(Brushes.Black, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty GlowProperty = DependencyProperty.Register(
            nameof(Glow), typeof(double), typeof(AntIndustrialClock),
            new FrameworkPropertyMetadata(0.35, FrameworkPropertyMetadataOptions.AffectsRender));

        private readonly DispatcherTimer _timer;

        public AntIndustrialClock()
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            _timer.Tick += (_, _) => InvalidateVisual();
            Loaded += (_, _) =>
            {
                if (Live) _timer.Start();
            };
            Unloaded += (_, _) => _timer.Stop();

            SetResourceReference(PanelBrushProperty, "AntClockPanelBrush");
            SetResourceReference(AccentBrushProperty, "AntClockLedBrush");
        }

        /// <summary>是否实时走时；关闭后固定显示 <see cref="Time"/>。</summary>
        public bool Live
        {
            get => (bool)GetValue(LiveProperty);
            set => SetValue(LiveProperty, value);
        }

        /// <summary>Live 关闭时显示的时刻。</summary>
        public DateTime Time
        {
            get => (DateTime)GetValue(TimeProperty);
            set => SetValue(TimeProperty, value);
        }
        /// <summary>是否 24 小时制。<para>English: Gets or sets the Is24Hour value.</para></summary>

        public bool Is24Hour
        {
            get => (bool)GetValue(Is24HourProperty);
            set => SetValue(Is24HourProperty, value);
        }
        /// <summary>是否显示秒。<para>English: Gets or sets the ShowSeconds value.</para></summary>

        public bool ShowSeconds
        {
            get => (bool)GetValue(ShowSecondsProperty);
            set => SetValue(ShowSecondsProperty, value);
        }
        /// <summary>是否显示日期。<para>English: Gets or sets the ShowDate value.</para></summary>

        public bool ShowDate
        {
            get => (bool)GetValue(ShowDateProperty);
            set => SetValue(ShowDateProperty, value);
        }
        /// <summary>获取或设置 ShowWeekday。<para>English: Gets or sets the ShowWeekday value.</para></summary>

        public bool ShowWeekday
        {
            get => (bool)GetValue(ShowWeekdayProperty);
            set => SetValue(ShowWeekdayProperty, value);
        }

        /// <summary>冒号是否按秒闪烁。</summary>
        public bool BlinkColon
        {
            get => (bool)GetValue(BlinkColonProperty);
            set => SetValue(BlinkColonProperty, value);
        }

        /// <summary>面板左上角的铭牌文字。</summary>
        public string Caption
        {
            get => (string)GetValue(CaptionProperty);
            set => SetValue(CaptionProperty, value);
        }

        /// <summary>数码管与文字的主色。</summary>
        public Brush AccentBrush
        {
            get => (Brush)GetValue(AccentBrushProperty);
            set => SetValue(AccentBrushProperty, value);
        }

        /// <summary>面板底色。</summary>
        public Brush PanelBrush
        {
            get => (Brush)GetValue(PanelBrushProperty);
            set => SetValue(PanelBrushProperty, value);
        }

        /// <summary>数码管外发光强度，0 表示不发光。</summary>
        public double Glow
        {
            get => (double)GetValue(GlowProperty);
            set => SetValue(GlowProperty, value);
        }

        private static void OnLiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var clock = (AntIndustrialClock)d;
            if (clock.Live && clock.IsLoaded) clock._timer.Start();
            else clock._timer.Stop();
            clock.InvalidateVisual();
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            // 16:6 的横向面板，宽度不足时等比收窄
            double width = double.IsInfinity(availableSize.Width) ? 480 : Math.Min(480, Math.Max(220, availableSize.Width));
            return new Size(width, width / 2.7);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double width = ActualWidth;
            double height = ActualHeight;
            if (width < 40 || height < 28) return;

            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, width, height));

            double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            var fontFamily = new FontFamily("Consolas, Segoe UI");
            var accent = AccentBrush;
            var dim = Fade(accent, 0.55);
            
            var glowBrush = Fade(accent, Math.Max(0, Glow) * 0.24);

            var baseColor = ToColor(PanelBrush);
            double radius = Math.Min(14, height * 0.09);
            var bodyRect = new Rect(0.5, 0.5, width - 1, height - 1);

            // ① 金属机身：上亮下暗的竖向渐变 + 深色收边，模拟拉丝铝壳
            var bodyBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(0, 1),
            };
            // 纯黑仓体：整体压到近黑，只在轮廓上留一道极细的金属边
            bodyBrush.GradientStops.Add(new GradientStop(Mix(baseColor, Colors.Black, 0.35), 0));
            bodyBrush.GradientStops.Add(new GradientStop(Mix(baseColor, Colors.Black, 0.55), 0.45));
            bodyBrush.GradientStops.Add(new GradientStop(Mix(baseColor, Colors.Black, 0.82), 1));
            dc.DrawRoundedRectangle(bodyBrush,
                new Pen(new SolidColorBrush(Color.FromArgb(150, Mix(baseColor, Colors.White, 0.22).R,
                    Mix(baseColor, Colors.White, 0.22).G, Mix(baseColor, Colors.White, 0.22).B)), 1),
                bodyRect, radius, radius);

            // ② 内凹面板：更浅一层的内缩，靠一圈内阴影把面板“压”进去
            double inset = Math.Max(6, height * 0.042);
            var faceRect = new Rect(inset, inset, width - inset * 2, height - inset * 2);
            double faceRadius = Math.Max(4, radius - inset * 0.5);
            var faceBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(0, 1),
            };
            faceBrush.GradientStops.Add(new GradientStop(Mix(baseColor, Colors.Black, 0.78), 0));
            faceBrush.GradientStops.Add(new GradientStop(Mix(baseColor, Colors.Black, 0.9), 1));
            dc.DrawRoundedRectangle(faceBrush, null, faceRect, faceRadius, faceRadius);
            dc.DrawRoundedRectangle(null, new Pen(new SolidColorBrush(Color.FromArgb(170, 0, 0, 0)), 1.4), faceRect, faceRadius, faceRadius);
            dc.DrawRoundedRectangle(null, new Pen(new SolidColorBrush(Color.FromArgb(22, 255, 255, 255)), 1),
                new Rect(faceRect.X + 1.2, faceRect.Y + 1.2, faceRect.Width - 2.4, faceRect.Height - 2.4), faceRadius, faceRadius);

            // ③ 四角螺钉已去掉：纯黑仓体只保留轮廓细边，靠容器自身的圆角收口

            double pad = inset + Math.Max(2, height * 0.022);
            double captionSize = Math.Clamp(height * 0.075, 9, 12);
            double footerSize = Math.Clamp(height * 0.078, 9, 13);

            // ④ 左上铭牌：内嵌凹槽 + 字距拉开的蚀刻字
            double plateH = captionSize * 1.9;
            if (!string.IsNullOrEmpty(Caption))
            {
                var caption = new FormattedText(Spaced(Caption), CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, new Typeface(fontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
                    captionSize, Fade(accent, 0.72), dpi);
                double plateW = caption.Width + captionSize * 2.0;
                var plateRect = new Rect(pad, pad, Math.Min(plateW, width * 0.55), plateH);
                dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(90, 0, 0, 0)),
                    new Pen(new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)), 0.8), plateRect, 2.5, 2.5);
                dc.DrawText(caption, new Point(plateRect.X + captionSize * 0.75, plateRect.Y + (plateH - caption.Height) / 2));
            }

            DateTime now = Live ? DateTime.Now : Time;

            // ⑤ 右上走时指示灯：金属座 + 发光灯芯
            bool blink = !BlinkColon || now.Second % 2 == 0;
            double dotRadius = Math.Max(2.6, captionSize * 0.3);
            double dotX = width - pad - dotRadius - 1;
            double dotY = pad + plateH / 2;
            dc.DrawEllipse(new SolidColorBrush(Color.FromArgb(120, 0, 0, 0)),
                new Pen(new SolidColorBrush(Color.FromArgb(70, 255, 255, 255)), 0.8), new Point(dotX, dotY), dotRadius * 1.5, dotRadius * 1.5);
            dc.DrawEllipse(blink ? Fade(accent, 0.35) : Brushes.Transparent, null, new Point(dotX, dotY), dotRadius * 1.3, dotRadius * 1.3);
            dc.DrawEllipse(blink ? accent : Fade(accent, 0.35), null, new Point(dotX, dotY), dotRadius * 0.62, dotRadius * 0.62);

            bool hasFooter = ShowDate || ShowWeekday;
            double glassPadX = Math.Max(4, pad * 0.55);
            double glassTop = pad + plateH + Math.Max(4, height * 0.028);
            double glassBottom = hasFooter
                ? height - inset - footerSize * 1.95
                : height - inset - Math.Max(4, height * 0.03);
            var glassRect = new Rect(glassPadX, glassTop, width - glassPadX * 2,
                Math.Max(20, glassBottom - glassTop));
            double glassRadius = Math.Min(6, height * 0.04);

            // 数字在玻璃窗内留出呼吸空间，不贴边
            double dTop = glassRect.Top + glassRect.Height * 0.09;
            double digitHeight = Math.Max(12, glassRect.Height * 0.74);
            double digitWidth = digitHeight * 0.62;
            double thickness = Math.Max(2, Math.Round(digitHeight * 0.13));
            double innerGap = digitWidth * 0.26;
            double groupGap = digitWidth * 0.22;
            double colonWidth = digitWidth * 0.28;

            int hour = Is24Hour ? now.Hour : (now.Hour % 12 == 0 ? 12 : now.Hour % 12);
            int minute = now.Minute;
            int second = now.Second;

            // 六位等大排布：只留一种字高、一种基线，组间以冒号等距分隔
            double total = digitWidth * 6 + innerGap * 3 + groupGap * 4 + colonWidth * 2;
            if (!ShowSeconds)
                total -= digitWidth * 2 + innerGap + groupGap + colonWidth;

            // 宽度不足时整体等比缩小，避免数字贴边或溢出
            double avail = glassRect.Width - glassRect.Height * 0.3;
            if (total > avail)
            {
                double k = avail / total;
                digitHeight *= k;
                digitWidth *= k;
                thickness = Math.Max(2, Math.Round(thickness * k));
                innerGap *= k;
                groupGap *= k;
                colonWidth *= k;
                total = avail;
            }

            // 全部落到整像素：否则亚像素边缘 + 辉光会在小尺寸下糊成重影
            digitHeight = Math.Round(digitHeight);
            digitWidth = Math.Round(digitWidth);
            thickness = Math.Max(2, Math.Round(thickness));
            innerGap = Math.Round(innerGap);
            groupGap = Math.Round(groupGap);
            colonWidth = Math.Round(colonWidth);
            total = Math.Round(total);

            double x = Math.Round(glassRect.X + (glassRect.Width - total) / 2);
            double y = Math.Round(dTop + (glassRect.Height * 0.74 - digitHeight) * 0.5);

            // ⑥ 玻璃罩：数字落在内凹玻璃窗里，顶端一道反光
            var glassBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(0, 1),
            };
            glassBrush.GradientStops.Add(new GradientStop(Color.FromArgb(30, 255, 255, 255), 0));
            glassBrush.GradientStops.Add(new GradientStop(Color.FromArgb(10, 255, 255, 255), 0.35));
            glassBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1));
            dc.DrawRoundedRectangle(glassBrush, new Pen(Fade(accent, 0.16), 1), glassRect, glassRadius, glassRadius);

            // 管段为切角条：两端 45° 收口、段间留缝，亮段外描一圈辉光，暗段不画（纯黑底）
            DrawDigits(dc, hour / 10, hour % 10, ref x, y, digitWidth, digitHeight, thickness, innerGap, accent, glowBrush);

            x += groupGap;
            DrawColon(dc, x, y, digitHeight, colonWidth, thickness, accent, blink);
            x += colonWidth + groupGap;

            DrawDigits(dc, minute / 10, minute % 10, ref x, y, digitWidth, digitHeight, thickness, innerGap, accent, glowBrush);

            if (ShowSeconds)
            {
                x += groupGap;
                DrawColon(dc, x, y, digitHeight, colonWidth, thickness, Fade(accent, 0.85), blink);
                x += colonWidth + groupGap;

                DrawDigits(dc, second / 10, second % 10, ref x, y, digitWidth, digitHeight, thickness, innerGap, accent, glowBrush);
            }

            // 底部信息：日期 + 星期（上方一条细分割线）
            double footerY = height - inset - footerSize * 1.35;
            if (hasFooter)
            {
                double lineY = Math.Round(footerY - footerSize * 0.55) + 0.5;
                dc.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(150, 0, 0, 0)), 1),
                    new Point(pad, lineY), new Point(width - pad, lineY));
                dc.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(26, 255, 255, 255)), 1),
                    new Point(pad, lineY + 1), new Point(width - pad, lineY + 1));
            }

            if (ShowDate)
            {
                var date = new FormattedText(now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                    new Typeface(fontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
                    footerSize, dim, dpi);
                dc.DrawText(date, new Point(pad * 1.25, footerY));
            }

            if (ShowWeekday)
            {
                string weekday = now.ToString("ddd", CultureInfo.GetCultureInfo("en-US")).ToUpperInvariant();
                var text = new FormattedText(weekday, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                    new Typeface(fontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
                    footerSize, dim, dpi);
                dc.DrawText(text, new Point(width - pad * 1.25 - text.Width, footerY));
            }
        }

        private void DrawDigits(DrawingContext dc, int high, int low, ref double x, double y,
            double width, double height, double thickness, double gap,
            Brush litBrush, Brush glowBrush)
        {
            DrawDigit(dc, high, Math.Round(x), y, width, height, thickness, litBrush, glowBrush);
            x = Math.Round(x + width + gap);
            DrawDigit(dc, low, Math.Round(x), y, width, height, thickness, litBrush, glowBrush);
            x = Math.Round(x + width);
        }

        private static void DrawDigit(DrawingContext dc, int digit, double x, double y,
            double width, double height, double thickness,
            Brush litBrush, Brush glowBrush)
        {
            var segments = SegmentsFor(digit);
            if (segments == 0) return;

            // “1”只占右侧两段，视觉重心偏右：把它挪到字格中线，避免整行看着右倾
            if (digit == 1) x -= Math.Round((width - thickness) * 0.5);

            for (int i = 0; i < 7; i++)
            {
                if ((segments & (1 << i)) == 0) continue;
                Geometry seg = SegmentGeometry(i, x, y, width, height, thickness);
                if (glowBrush is not null)
                {
                    // 描边式中层辉光：沿切角条外缘晕开，不糊中心
                    var haloPen = new Pen(glowBrush, thickness * 0.55)
                    {
                        LineJoin = PenLineJoin.Round,
                    };
                    dc.DrawGeometry(null, haloPen, seg);
                }

                dc.DrawGeometry(litBrush, null, seg);
            }
        }

        private static void DrawColon(DrawingContext dc, double x, double y, double height,
            double colonWidth, double thickness, Brush brush, bool visible)
        {
            if (!visible) return;
            double cx = x + colonWidth / 2;
            double r = Math.Max(1.6, thickness * 0.5);
            dc.DrawEllipse(brush, null, new Point(cx, y + height * 0.33), r, r);
            dc.DrawEllipse(brush, null, new Point(cx, y + height * 0.67), r, r);
        }

        /// <summary>第 i 段（0=a 顶部, 1=b 右上, 2=c 右下, 3=d 底, 4=e 左下, 5=f 左上, 6=g 中横）。</summary>
        private static Rect SegmentRect(int index, double x, double y,
            double width, double height, double thickness)
        {
            double t = thickness;
            double endPad = t * 0.3;   // 段端离字格边的距离，转角处留缝
            double midGap = t * 0.3;    // 竖段与中横之间的气隙（上下对称）
            double mid = y + height / 2;
            double runW = width - endPad * 2;
            // 竖段：上段到中横上沿留 midGap，下段从中横下沿再留 midGap，两端各让出 endPad
            double runV = height / 2 - t / 2 - midGap - endPad;

            return index switch
            {
                0 => new Rect(x + endPad, y, runW, t),
                3 => new Rect(x + endPad, y + height - t, runW, t),
                6 => new Rect(x + endPad, mid - t / 2, runW, t),
                1 => new Rect(x + width - t, y + endPad, t, runV),
                2 => new Rect(x + width - t, mid + t / 2 + midGap, t, runV),
                5 => new Rect(x, y + endPad, t, runV),
                _ => new Rect(x, mid + t / 2 + midGap, t, runV),
            };
        }

        /// <summary>把段矩形切成两端 45° 收口的六边形，得到经典数码管的管段形。</summary>
        private static Geometry SegmentGeometry(int index, double x, double y,
            double width, double height, double thickness)
        {
            Rect r = SegmentRect(index, x, y, width, height, thickness);
            // 细长六边形管条：两端 45° 收成尖角，中间是笔直的管身，
            // 与参考图的七段管一致——转角处留缝、管条本身不带圆角。
            bool horizontal = index == 0 || index == 3 || index == 6;
            double len = horizontal ? r.Width : r.Height;
            double c = Math.Min(thickness * 0.5, len * 0.34);

            var geo = new StreamGeometry();
            using (StreamGeometryContext ctx = geo.Open())
            {
                if (horizontal)
                {
                    double ym = r.Y + r.Height / 2;
                    ctx.BeginFigure(new Point(r.X + c, r.Y), true, true);
                    ctx.LineTo(new Point(r.Right - c, r.Y), true, false);
                    ctx.LineTo(new Point(r.Right, ym), true, false);
                    ctx.LineTo(new Point(r.Right - c, r.Bottom), true, false);
                    ctx.LineTo(new Point(r.X + c, r.Bottom), true, false);
                    ctx.LineTo(new Point(r.X, ym), true, false);
                }
                else
                {
                    double xm = r.X + r.Width / 2;
                    ctx.BeginFigure(new Point(xm, r.Y), true, true);
                    ctx.LineTo(new Point(r.Right, r.Y + c), true, false);
                    ctx.LineTo(new Point(r.Right, r.Bottom - c), true, false);
                    ctx.LineTo(new Point(xm, r.Bottom), true, false);
                    ctx.LineTo(new Point(r.X, r.Bottom - c), true, false);
                    ctx.LineTo(new Point(r.X, r.Y + c), true, false);
                }

                ctx.Close();
            }

            geo.Freeze();
            return geo;
        }

        private static int SegmentsFor(int digit) => digit switch
        {
            0 => 0b0111111,
            1 => 0b0000110,
            2 => 0b1011011,
            3 => 0b1001111,
            4 => 0b1100110,
            5 => 0b1101101,
            6 => 0b1111101,
            7 => 0b0000111,
            8 => 0b1111111,
            9 => 0b1101111,
            _ => 0,
        };

        private static Brush Fade(Brush brush, double opacity)
        {
            var copy = brush.Clone();
            copy.Opacity = Math.Max(0, Math.Min(1, opacity));
            copy.Freeze();
            return copy;
        }

        /// <summary>数码管风格的字符间距。</summary>
        private static string Spaced(string text)
        {
            if (text.Length < 2) return text;
            return string.Join(" ", text.ToCharArray());
        }

        private static Color ToColor(Brush brush) =>
            brush is SolidColorBrush solid ? solid.Color : Color.FromRgb(0x14, 0x18, 0x1F);

        /// <summary>按比例把 a 混向 b，用来在面板底色上派生高光与阴影。</summary>
        private static Color Mix(Color a, Color b, double amount)
        {
            double k = Math.Max(0, Math.Min(1, amount));
            return Color.FromArgb(a.A,
                (byte)Math.Round(a.R + (b.R - a.R) * k),
                (byte)Math.Round(a.G + (b.G - a.G) * k),
                (byte)Math.Round(a.B + (b.B - a.B) * k));
        }

        /// <summary>面板四角的沉头螺钉。</summary>
        private static void DrawScrew(DrawingContext dc, double cx, double cy, double r, Color baseColor)
        {
            var head = new RadialGradientBrush(Mix(baseColor, Colors.White, 0.6), Mix(baseColor, Colors.Black, 0.6))
            {
                Center = new Point(0.34, 0.28),
                GradientOrigin = new Point(0.34, 0.28),
                RadiusX = 0.85,
                RadiusY = 0.85,
            };
            dc.DrawEllipse(head, new Pen(new SolidColorBrush(Color.FromArgb(150, 0, 0, 0)), 0.8),
                new Point(cx, cy), r, r);
            var slot = new Pen(new SolidColorBrush(Color.FromArgb(170, 0, 0, 0)), Math.Max(0.8, r * 0.32));
            dc.DrawLine(slot, new Point(cx - r * 0.52, cy - r * 0.52), new Point(cx + r * 0.52, cy + r * 0.52));
        }
    }
}




































