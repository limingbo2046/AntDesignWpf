using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>
    /// 翻页时钟：每位数字是一张上下分片的翻页卡片，走秒时上半片向下翻落露出新数字。
    /// 纯矢量绘制，卡片尺寸随可用宽度等比缩放；默认实时走时，也可关闭 Live 固定显示某个时刻。
    /// <para>English: WPF implementation of the antd Flip Clock component.</para></summary>
    public class AntFlipClock : FrameworkElement
    {
        public static readonly DependencyProperty LiveProperty = DependencyProperty.Register(
            nameof(Live), typeof(bool), typeof(AntFlipClock),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender, OnLiveChanged));

        public static readonly DependencyProperty TimeProperty = DependencyProperty.Register(
            nameof(Time), typeof(DateTime), typeof(AntFlipClock),
            new FrameworkPropertyMetadata(DateTime.Now, FrameworkPropertyMetadataOptions.AffectsRender, OnTimeChanged));

        public static readonly DependencyProperty Is24HourProperty = DependencyProperty.Register(
            nameof(Is24Hour), typeof(bool), typeof(AntFlipClock),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender, OnFormatChanged));

        public static readonly DependencyProperty ShowSecondsProperty = DependencyProperty.Register(
            nameof(ShowSeconds), typeof(bool), typeof(AntFlipClock),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender, OnFormatChanged));

        public static readonly DependencyProperty ShowDateProperty = DependencyProperty.Register(
            nameof(ShowDate), typeof(bool), typeof(AntFlipClock),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty CardBrushProperty = DependencyProperty.Register(
            nameof(CardBrush), typeof(Brush), typeof(AntFlipClock),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty DigitBrushProperty = DependencyProperty.Register(
            nameof(DigitBrush), typeof(Brush), typeof(AntFlipClock),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>单次翻页动画时长（毫秒）。</summary>
        public static readonly DependencyProperty FlipDurationProperty = DependencyProperty.Register(
            nameof(FlipDuration), typeof(double), typeof(AntFlipClock),
            new FrameworkPropertyMetadata(340d));

        // 每位数字的动画状态：_shown 是当前（旧）字符，_target 是即将翻出的字符
        private readonly char[] _shown = new char[8];
        private readonly char[] _target = new char[8];
        private readonly DateTime[] _flipStart = new DateTime[8];
        private int _cellCount;
        private bool _animating;

        private readonly DispatcherTimer _timer;
        private readonly DispatcherTimer _frameTimer;

        public AntFlipClock()
        {
            // 走时按「秒边界」对齐，而不是固定 120ms 轮询：轮询最坏要多等小半秒，
            // 叠加翻页动画的前半程还在显示旧数字，观感就会稳定地慢一秒。
            _timer = new DispatcherTimer();
            _timer.Tick += (_, _) =>
            {
                UpdateTarget(Live ? DateTime.Now : Time);
                ScheduleNextTick();
            };

            // 翻页过程用 16ms 定时器逐帧推进，比 CompositionTarget.Rendering 更容易在截图/离屏时定格
            _frameTimer = new DispatcherTimer(DispatcherPriority.Render)
            {
                Interval = TimeSpan.FromMilliseconds(16),
            };
            _frameTimer.Tick += (_, _) => OnFrame();

            Loaded += (_, _) =>
            {
                UpdateTarget(Live ? DateTime.Now : Time, force: true);
                ScheduleNextTick();
            };
            Unloaded += (_, _) =>
            {
                _timer.Stop();
                _frameTimer.Stop();
            };

            CardBrush = new SolidColorBrush(Color.FromRgb(0x23, 0x25, 0x2E));
            DigitBrush = Brushes.White;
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

        /// <summary>卡片底色。</summary>
        public Brush CardBrush
        {
            get => (Brush)GetValue(CardBrushProperty);
            set => SetValue(CardBrushProperty, value);
        }

        /// <summary>数字与冒号颜色。</summary>
        public Brush DigitBrush
        {
            get => (Brush)GetValue(DigitBrushProperty);
            set => SetValue(DigitBrushProperty, value);
        }
        /// <summary>获取或设置 FlipDuration。<para>English: Gets or sets the FlipDuration value.</para></summary>

        public double FlipDuration
        {
            get => (double)GetValue(FlipDurationProperty);
            set => SetValue(FlipDurationProperty, value);
        }

        private static void OnLiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var clock = (AntFlipClock)d;
            clock.ScheduleNextTick();
            clock.UpdateTarget(clock.Live ? DateTime.Now : clock.Time, force: true);
        }

        private static void OnTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var clock = (AntFlipClock)d;
            if (!clock.Live) clock.UpdateTarget(clock.Time);
        }

        private static void OnFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var clock = (AntFlipClock)d;
            clock.UpdateTarget(clock.Live ? DateTime.Now : clock.Time, force: true);
        }

        private int DigitCount => ShowSeconds ? 6 : 4;

        // 6 位：3.72（卡）+ 0.20（卡间缝）+ 0.52（两个冒号）= 4.44 个卡高宽
        private double WidthUnits => 4.44;

        protected override Size MeasureOverride(Size availableSize)
        {
            double width = double.IsInfinity(availableSize.Width) ? 520 : Math.Min(520, Math.Max(200, availableSize.Width));
            double cardHeight = width / WidthUnits;
            double height = cardHeight * 1.06 + (ShowDate ? cardHeight * 0.34 : 0);
            return new Size(width, height);
        }

        private void UpdateTarget(DateTime time, bool force = false)        {
            string text = BuildText(time);
            int index = 0;
            bool changed = false;
            foreach (char ch in text)
            {
                if (ch == ':') continue;
                if (index >= _shown.Length) break;
                if (force || _shown[index] == '\0')
                {
                    _shown[index] = ch;
                    _target[index] = ch;
                }
                else if (_target[index] != ch)
                {
                    _target[index] = ch;
                    _flipStart[index] = DateTime.UtcNow;
                    changed = true;
                }
                index++;
            }

            _cellCount = index;
            if (changed && !_animating)
            {
                _animating = true;
                _frameTimer.Start();
            }

            InvalidateVisual();
        }

        private string BuildText(DateTime time)
        {
            var format = (Is24Hour ? "HH" : "hh") + ":mm" + (ShowSeconds ? ":ss" : string.Empty);
            return time.ToString(format, CultureInfo.InvariantCulture);
        }

        /// <summary>把下一次刷新定到下一个整秒（+6ms 容差），保证秒位在边界处立刻起翻。</summary>
        private void ScheduleNextTick()
        {
            _timer.Stop();
            if (!Live || !IsLoaded) return;

            var now = DateTime.Now;
            var next = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second).AddSeconds(1);
            var delay = next - now;
            if (delay < TimeSpan.FromMilliseconds(6)) delay = TimeSpan.FromMilliseconds(6);
            _timer.Interval = delay;
            _timer.Start();
        }

        private void OnFrame()
        {
            bool still = false;
            for (int i = 0; i < _cellCount; i++)
            {
                if (_shown[i] == _target[i]) continue;
                double p = ProgressOf(i);
                if (p >= 1)
                {
                    _shown[i] = _target[i];
                    continue;
                }

                still = true;
            }

            InvalidateVisual();
            if (!still)
            {
                _animating = false;
                _frameTimer.Stop();
            }
        }

        private double ProgressOf(int index)
        {
            if (_testProgress >= 0) return _testProgress;
            double duration = Math.Max(80, FlipDuration);
            double ms = (DateTime.UtcNow - _flipStart[index]).TotalMilliseconds;
            return Math.Max(0, Math.Min(1, ms / duration));
        }

        private double _testProgress = -1;

        /// <summary>
        /// 测试用：把时钟固定成「从 from 翻到 to、进度 progress」的一帧，不需要走时逻辑，
        /// 方便离屏逐帧检查翻片形状。
        /// </summary>
        internal void SetTestFrame(string from, string to, double progress)
        {
            int i = 0;
            foreach (char ch in from)
            {
                if (ch == ':') continue;
                if (i >= _shown.Length) break;
                _shown[i++] = ch;
            }

            i = 0;
            foreach (char ch in to)
            {
                if (ch == ':') continue;
                if (i >= _target.Length) break;
                _target[i++] = ch;
            }

            _cellCount = i;
            _testProgress = progress;
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            double width = ActualWidth;
            double height = ActualHeight;
            if (width < 60 || height < 40) return;

            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, width, height));

            double cardWidth = 0.62 * (width / WidthUnits);
            double cardHeight = width / WidthUnits;
            double gap = 0.05 * cardHeight;
            double colonWidth = 0.26 * cardHeight;

            double totalWidth = DigitCount / 2 * (2 * cardWidth + gap) + colonWidth * (DigitCount / 2 - 1);
            double x = (width - totalWidth) / 2;
            double y = ShowDate ? 0 : (height - cardHeight) / 2;

            var digits = DigitBrush ?? Brushes.White;
            var index = 0;
            for (int group = 0; group < DigitCount / 2; group++)
            {
                for (int k = 0; k < 2; k++)
                {
                    DrawCard(dc, index, x, y, cardWidth, cardHeight, digits);
                    x += cardWidth + gap;
                    index++;
                }

                if (group < DigitCount / 2 - 1)
                {
                    DrawColon(dc, x, y, cardHeight, colonWidth);
                    x += colonWidth;
                }
            }

            if (ShowDate)
            {
                DrawDate(dc, width, y + cardHeight + cardHeight * 0.1, cardHeight);
            }
        }

        private void DrawCard(DrawingContext dc, int index, double x, double y,
            double w, double h, Brush digitBrush)
        {
            char shown = index < _cellCount && _shown[index] != '\0' ? _shown[index] : '0';
            char target = index < _cellCount && _target[index] != '\0' ? _target[index] : shown;
            bool flipping = shown != target;
            double p = flipping ? ProgressOf(index) : 1;

            double radius = h * 0.1;
            double seam = y + h * 0.5;
            var card = new Rect(x, y, w, h);

            var baseColor = ToColor(CardBrush ?? Brushes.Black);
            var topBrush = TopFace(baseColor);
            var bottomBrush = BottomFace(baseColor);

            // ① 下半：翻页时先显示旧数字，等翻片落下来才换成新数字
            var bottomHalf = new Rect(x, seam, w, y + h - seam);
            dc.PushClip(new RectangleGeometry(bottomHalf));
            dc.DrawRoundedRectangle(bottomBrush, null, card, radius, radius);
            DrawGlyph(dc, flipping ? shown : target, card, h, digitBrush);
            dc.Pop();

            // ② 上半：始终是新数字，翻片一离开就露出来
            var topHalf = new Rect(x, y, w, seam - y);
            dc.PushClip(new RectangleGeometry(topHalf));
            dc.DrawRoundedRectangle(topBrush, null, card, radius, radius);
            DrawGlyph(dc, target, card, h, digitBrush);
            dc.Pop();

            // ③ 翻片：绕中缝做真透视翻转
            if (flipping && p < 1)
            {
                DrawLeaf(dc, shown, target, p, card, seam, digitBrush, baseColor, radius);
            }

            // ④ 中缝：缝隙 + 下沿高光，做出上下两片的分件感
            var seamShadow = new SolidColorBrush(Color.FromArgb(200, 0, 0, 0));
            seamShadow.Freeze();
            dc.DrawRectangle(seamShadow, null, new Rect(x, seam - Math.Max(0.8, h * 0.009), w, Math.Max(1.6, h * 0.018)));
            var seamLight = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255));
            seamLight.Freeze();
            dc.DrawRectangle(seamLight, null, new Rect(x, seam + Math.Max(0.8, h * 0.009), w, Math.Max(0.6, h * 0.006)));

            // ⑤ 卡片描边
            var edge = new SolidColorBrush(Color.FromArgb(55, 255, 255, 255));
            edge.Freeze();
            dc.DrawRoundedRectangle(null, new Pen(edge, Math.Max(0.7, h * 0.005)), card, radius, radius);
        }

        /// <summary>
        /// 画翻页片：θ∈[0,π]，前 90° 是旧数字的上半片往下翻，后 90° 是同一片的背面（新数字下半片）继续摊平。
        /// 远端按针孔相机做透视收放（近大远小），片身随翻转角变暗，并在下方静态片上投影。
        /// </summary>
        private void DrawLeaf(DrawingContext dc, char from, char to, double p,
            Rect card, double seamY, Brush digitBrush, Color baseColor, double radius)
        {
            double h = card.Height;
            double w = card.Width;
            double half = h * 0.5;

            // 落片是加速下落，收尾很快，用幂函数比线性更像真的
            double t = Math.Pow(p, 1.3);
            double theta = t * Math.PI;
            double cos = Math.Cos(theta);
            double sin = Math.Abs(Math.Sin(theta));

            // 正视角度下片绕水平轴翻，投影宽度本来就几乎不变；这里只留 2% 的收窄当暗示。
            // 收多了会在卡片两侧露出静止片的细缝，看着像贴上去的斜方块。
            double scale = 1 - 0.02 * sin;

            bool upper = cos > 0;
            double leafHeight = half * Math.Abs(cos);
            double freeEdgeY = upper ? seamY - leafHeight : seamY + leafHeight;
            double freeHalfWidth = w * scale * 0.5;
            double cx = card.X + w * 0.5;

            var leaf = new StreamGeometry();
            using (var ctx = leaf.Open())
            {
                ctx.BeginFigure(new Point(card.X, seamY), true, true);
                ctx.LineTo(new Point(card.X + w, seamY), true, false);
                ctx.LineTo(new Point(cx + freeHalfWidth, freeEdgeY), true, false);
                ctx.LineTo(new Point(cx - freeHalfWidth, freeEdgeY), true, false);
                ctx.Close();
            }

            leaf.Freeze();

            // 片身沿用它所遮盖那一面的底色，翻页过程里数字才不会突然「换了张纸」
            var leafBrush = upper ? TopFace(baseColor) : BottomFace(baseColor);

            // 翻片横向收缩按透视算，但字形跟着这样缩会很「扁」，开方后柔和一些
            double glyphScale = 1 - (1 - scale) * 0.55;

            dc.PushClip(leaf);
            // 翻片本身就是卡片的那一半，边缘得跟着卡片圆角走，否则卡片顶部两角会被压成直角
            dc.PushClip(new RectangleGeometry(card, radius, radius));

            // 片身底色 + 数字：横向按透视比例轻微缩放，让字形跟着片一起收
            dc.PushTransform(new TranslateTransform(cx, 0));
            dc.PushTransform(new ScaleTransform(glyphScale, 1));
            dc.PushTransform(new TranslateTransform(-cx, 0));
            dc.DrawRectangle(leafBrush, null, card);
            DrawGlyph(dc, upper ? from : to, card, h, digitBrush);
            dc.Pop();
            dc.Pop();
            dc.Pop();

            // 片身光影：前半程是「翻立起来」的旧上半片，铰链端还受光、自由边背光，越立越暗；
            // 后半程是「正面朝外」落到下半的新片，整片比底片亮，自由边最亮（迎光）。
            var light = new LinearGradientBrush
            {
                MappingMode = BrushMappingMode.Absolute,
                StartPoint = new Point(0, seamY),
                EndPoint = new Point(0, freeEdgeY),
            };

            if (upper)
            {
                double peak = 18 + 168 * Math.Pow(sin, 0.7);
                light.GradientStops.Add(new GradientStop(Color.FromArgb(8, 0, 0, 0), 0));
                light.GradientStops.Add(new GradientStop(Color.FromArgb((byte)Math.Min(215, peak), 0, 0, 0), 1));
            }
            else
            {
                double peak = 6 + 26 * sin;
                light.GradientStops.Add(new GradientStop(Color.FromArgb(4, 255, 255, 255), 0));
                light.GradientStops.Add(new GradientStop(Color.FromArgb((byte)peak, 255, 255, 255), 1));
            }

            light.Freeze();
            dc.DrawGeometry(light, null, leaf);

            // 自由边：先压一条暗线做出纸片厚度，再叠一条随角度淡出的高光
            double edgeY = freeEdgeY;
            var thickPen = new Pen(new SolidColorBrush(Color.FromArgb((byte)(150 * sin), 0, 0, 0)),
                Math.Max(1, h * 0.008));
            thickPen.Freeze();
            dc.DrawLine(thickPen, new Point(cx - freeHalfWidth, edgeY), new Point(cx + freeHalfWidth, edgeY));

            var edgePen = new Pen(new SolidColorBrush(Color.FromArgb((byte)(110 * (1 - sin)), 255, 255, 255)),
                Math.Max(0.8, h * 0.005));
            edgePen.Freeze();
            dc.DrawLine(edgePen, new Point(cx - freeHalfWidth, edgeY - Math.Max(1, h * 0.006)),
                new Point(cx + freeHalfWidth, edgeY - Math.Max(1, h * 0.006)));

            dc.Pop();
            dc.Pop();

            // 投影：前半程片立在上半，压在下方静态片上的阴影；后半程片落到下半，
            // 就在它自己的自由边下面拖一条越来越短的影子，落地即消失。
            if (sin > 0.04)
            {
                if (upper)
                {
                    var shadow = new LinearGradientBrush(
                        Color.FromArgb((byte)(255 * 0.6 * sin), 0, 0, 0),
                        Color.FromArgb(0, 0, 0, 0),
                        new Point(0, 0), new Point(0, 1));
                    shadow.Freeze();
                    dc.DrawRectangle(shadow, null,
                        new Rect(card.X, seamY, w, Math.Min(half, half * (0.5 + 0.5 * sin))));
                }
                else
                {
                    double bandHeight = Math.Min(half * 0.6, half * 0.62 * (1 - sin) + h * 0.02);
                    var shadow = new LinearGradientBrush(
                        Color.FromArgb((byte)(255 * 0.5 * sin), 0, 0, 0),
                        Color.FromArgb(0, 0, 0, 0),
                        new Point(0, 0), new Point(0, 1));
                    shadow.Freeze();
                    dc.DrawRectangle(shadow, null,
                        new Rect(card.X, freeEdgeY + h * 0.004, w, bandHeight));
                }
            }
        }

        private void DrawGlyph(DrawingContext dc, char ch, Rect card, double h, Brush brush)
        {
            var typeface = new Typeface(new FontFamily("Segoe UI, Bahnschrift, Arial"),
                FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
            var text = new FormattedText(
                ch.ToString(),
                CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight,
                typeface,
                h * 0.72,
                brush,
                VisualTreeHelper.GetDpi(this).PixelsPerDip)
            {
                TextAlignment = TextAlignment.Center,
                MaxTextWidth = card.Width,
            };

            dc.DrawText(text, new Point(card.X, card.Y + (card.Height - text.Height) / 2));
        }

        private static void DrawColon(DrawingContext dc, double x, double y, double h, double colonWidth)
        {
            // 冒号落在页面底色上，不能直接用数字色：浅色卡片的白数字放到白底上会整段消失，
            // 这里统一取中性灰，深浅两种底色都能看见。
            var dot = new SolidColorBrush(Color.FromRgb(0x8C, 0x8C, 0x92)) { Opacity = 0.9 };
            dot.Freeze();
            double r = Math.Max(1.8, h * 0.05);
            double cx = x + colonWidth / 2;
            dc.DrawEllipse(dot, null, new Point(cx, y + h * 0.34), r, r);
            dc.DrawEllipse(dot, null, new Point(cx, y + h * 0.66), r, r);
        }

        private void DrawDate(DrawingContext dc, double width, double y, double cardHeight)
        {
            var typeface = new Typeface(new FontFamily("Microsoft YaHei UI, Segoe UI"),
                FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
            var time = Live ? DateTime.Now : Time;
            string text = time.ToString("yyyy年M月d日 dddd", CultureInfo.GetCultureInfo("zh-CN"));

            var formatted = new FormattedText(
                text,
                CultureInfo.GetCultureInfo("zh-CN"),
                FlowDirection.LeftToRight,
                typeface,
                Math.Max(10, cardHeight * 0.17),
                new SolidColorBrush(Color.FromArgb(200, 0x8C, 0x8C, 0x8C)),
                VisualTreeHelper.GetDpi(this).PixelsPerDip)
            {
                TextAlignment = TextAlignment.Center,
            };

            dc.DrawText(formatted, new Point((width - formatted.Width) / 2, y));
        }

        private static Brush TopFace(Color baseColor)
        {
            var brush = new LinearGradientBrush
            {
                StartPoint = new Point(0.5, 0),
                EndPoint = new Point(0.5, 1),
            };
            brush.GradientStops.Add(new GradientStop(Mix(baseColor, Colors.White, 0.12), 0));
            brush.GradientStops.Add(new GradientStop(baseColor, 1));
            brush.Freeze();
            return brush;
        }

        private static Brush BottomFace(Color baseColor)
        {
            var brush = new LinearGradientBrush
            {
                StartPoint = new Point(0.5, 0),
                EndPoint = new Point(0.5, 1),
            };
            brush.GradientStops.Add(new GradientStop(Mix(baseColor, Colors.Black, 0.22), 0));
            brush.GradientStops.Add(new GradientStop(Mix(baseColor, Colors.Black, 0.08), 1));
            brush.Freeze();
            return brush;
        }

        private static Color ToColor(Brush brush) =>
            brush is SolidColorBrush solid ? solid.Color : Color.FromRgb(0x23, 0x25, 0x2E);

        private static Color Mix(Color a, Color b, double amount)
        {
            double k = Math.Max(0, Math.Min(1, amount));
            return Color.FromArgb(a.A,
                (byte)Math.Round(a.R + (b.R - a.R) * k),
                (byte)Math.Round(a.G + (b.G - a.G) * k),
                (byte)Math.Round(a.B + (b.B - a.B) * k));
        }
    }
}
