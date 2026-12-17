using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>仪表指针样式：三角刀片 / 细线 / 圆头短棒。</summary>
    public enum GaugeNeedleStyle { Blade, Line, Bar }

    /// <summary>
    /// 圆形仪表（Gauge）：圆弧轨道 + 进度弧 + 刻度 + 指针，纯矢量绘制。
    /// 默认 270° 表盘、起点 225°（左下）顺时针扫过，值变化时按缓动过渡。
    /// <para>English: WPF implementation of the antd Gauge component.</para></summary>
    public class AntGauge : FrameworkElement
    {
        /// <summary>无障碍：仪表按 ProgressBar 语义暴露标题与当前值。</summary>
        protected override System.Windows.Automation.Peers.AutomationPeer OnCreateAutomationPeer() =>
            new AntAutomationPeer(this);

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size), typeof(double), typeof(AntGauge),
            new FrameworkPropertyMetadata(220d,
                FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            nameof(Value), typeof(double), typeof(AntGauge),
            new FrameworkPropertyMetadata(0d,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.AffectsRender,
                OnValueChanged, CoerceValue));

        public static readonly DependencyProperty MinProperty = DependencyProperty.Register(
            nameof(Min), typeof(double), typeof(AntGauge),
            new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender, OnRangeChanged));

        public static readonly DependencyProperty MaxProperty = DependencyProperty.Register(
            nameof(Max), typeof(double), typeof(AntGauge),
            new FrameworkPropertyMetadata(100d, FrameworkPropertyMetadataOptions.AffectsRender, OnRangeChanged));

        public static readonly DependencyProperty StartAngleProperty = DependencyProperty.Register(
            nameof(StartAngle), typeof(double), typeof(AntGauge),
            new FrameworkPropertyMetadata(225d, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty SweepAngleProperty = DependencyProperty.Register(
            nameof(SweepAngle), typeof(double), typeof(AntGauge),
            new FrameworkPropertyMetadata(270d, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty TrackBrushProperty = DependencyProperty.Register(
            nameof(TrackBrush), typeof(Brush), typeof(AntGauge),
            new FrameworkPropertyMetadata(Brushes.Gainsboro, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ProgressBrushProperty = DependencyProperty.Register(
            nameof(ProgressBrush), typeof(Brush), typeof(AntGauge),
            new FrameworkPropertyMetadata(Brushes.Gray, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty NeedleBrushProperty = DependencyProperty.Register(
            nameof(NeedleBrush), typeof(Brush), typeof(AntGauge),
            new FrameworkPropertyMetadata(Brushes.Gray, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty HubBrushProperty = DependencyProperty.Register(
            nameof(HubBrush), typeof(Brush), typeof(AntGauge),
            new FrameworkPropertyMetadata(Brushes.White, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ValueBrushProperty = DependencyProperty.Register(
            nameof(ValueBrush), typeof(Brush), typeof(AntGauge),
            new FrameworkPropertyMetadata(Brushes.Black, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty TitleBrushProperty = DependencyProperty.Register(
            nameof(TitleBrush), typeof(Brush), typeof(AntGauge),
            new FrameworkPropertyMetadata(Brushes.Gray, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty TickBrushProperty = DependencyProperty.Register(
            nameof(TickBrush), typeof(Brush), typeof(AntGauge),
            new FrameworkPropertyMetadata(Brushes.Silver, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty LabelBrushProperty = DependencyProperty.Register(
            nameof(LabelBrush), typeof(Brush), typeof(AntGauge),
            new FrameworkPropertyMetadata(Brushes.Gray, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty TrackThicknessProperty = DependencyProperty.Register(
            nameof(TrackThickness), typeof(double), typeof(AntGauge),
            new FrameworkPropertyMetadata(12d, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ProgressThicknessProperty = DependencyProperty.Register(
            nameof(ProgressThickness), typeof(double), typeof(AntGauge),
            new FrameworkPropertyMetadata(12d, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ShowTicksProperty = DependencyProperty.Register(
            nameof(ShowTicks), typeof(bool), typeof(AntGauge),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty TickCountProperty = DependencyProperty.Register(
            nameof(TickCount), typeof(int), typeof(AntGauge),
            new FrameworkPropertyMetadata(6, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty MinorTicksProperty = DependencyProperty.Register(
            nameof(MinorTicks), typeof(int), typeof(AntGauge),
            new FrameworkPropertyMetadata(4, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ShowNeedleProperty = DependencyProperty.Register(
            nameof(ShowNeedle), typeof(bool), typeof(AntGauge),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ShowMarkerProperty = DependencyProperty.Register(
            nameof(ShowMarker), typeof(bool), typeof(AntGauge),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ShowValueProperty = DependencyProperty.Register(
            nameof(ShowValue), typeof(bool), typeof(AntGauge),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ValueFormatProperty = DependencyProperty.Register(
            nameof(ValueFormat), typeof(string), typeof(AntGauge),
            new FrameworkPropertyMetadata("{0:0}", FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty TickFormatProperty = DependencyProperty.Register(
            nameof(TickFormat), typeof(string), typeof(AntGauge),
            new FrameworkPropertyMetadata("{0:0.##}", FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty SuffixProperty = DependencyProperty.Register(
            nameof(Suffix), typeof(string), typeof(AntGauge),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(AntGauge),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty AnimateValueProperty = DependencyProperty.Register(
            nameof(AnimateValue), typeof(bool), typeof(AntGauge),
            new FrameworkPropertyMetadata(true));

        public static readonly DependencyProperty AnimationDurationProperty = DependencyProperty.Register(
            nameof(AnimationDuration), typeof(int), typeof(AntGauge),
            new FrameworkPropertyMetadata(450));

        /// <summary>分段阈值（值，逗号分隔，如 "60,80"）：轨道按阈值分段着色，对标「分段仪表盘」。</summary>
        public static readonly DependencyProperty SegmentBreaksProperty = DependencyProperty.Register(
            nameof(SegmentBreaks), typeof(string), typeof(AntGauge),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>分段刷子，数量为阈值数 + 1，不足则循环使用。</summary>
        public static readonly DependencyProperty SegmentBrushesProperty = DependencyProperty.Register(
            nameof(SegmentBrushes), typeof(System.Collections.IEnumerable), typeof(AntGauge),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>进度弧用渐变描边，对标「渐变仪表盘」。</summary>
        public static readonly DependencyProperty GradientProgressProperty = DependencyProperty.Register(
            nameof(GradientProgress), typeof(bool), typeof(AntGauge),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>指针样式，对标「自绘仪表盘指针」。</summary>
        public static readonly DependencyProperty NeedleStyleProperty = DependencyProperty.Register(
            nameof(NeedleStyle), typeof(GaugeNeedleStyle), typeof(AntGauge),
            new FrameworkPropertyMetadata(GaugeNeedleStyle.Blade, FrameworkPropertyMetadataOptions.AffectsRender));

        private readonly DispatcherTimer _timer;
        private double _display = double.NaN;
        private double _animFrom;
        private double _animTo;
        private DateTime _animStart;

        public AntGauge()
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            _timer.Tick += OnAnimationTick;
            Unloaded += (_, _) => _timer.Stop();
            Loaded += (_, _) =>
            {
                if (double.IsNaN(_display)) _display = Value;
            };

            SetResourceReference(TrackBrushProperty, "AntFillSecondaryBrush");
            SetResourceReference(ProgressBrushProperty, "AntPrimaryBrush");
            SetResourceReference(NeedleBrushProperty, "AntPrimaryBrush");
            SetResourceReference(HubBrushProperty, "AntBgContainerBrush");
            SetResourceReference(ValueBrushProperty, "AntTextHeadingBrush");
            SetResourceReference(TitleBrushProperty, "AntTextTertiaryBrush");
            SetResourceReference(TickBrushProperty, "AntBorderBrush");
            SetResourceReference(LabelBrushProperty, "AntTextTertiaryBrush");
        }
        /// <summary>获取或设置 SegmentBreaks。<para>English: Gets or sets the SegmentBreaks value.</para></summary>

        public string SegmentBreaks { get => (string)GetValue(SegmentBreaksProperty); set => SetValue(SegmentBreaksProperty, value); }
        /// <summary>获取或设置 SegmentBrushes。<para>English: Gets or sets the SegmentBrushes value.</para></summary>
        public System.Collections.IEnumerable? SegmentBrushes { get => (System.Collections.IEnumerable?)GetValue(SegmentBrushesProperty); set => SetValue(SegmentBrushesProperty, value); }
        /// <summary>获取或设置 GradientProgress。<para>English: Gets or sets the GradientProgress value.</para></summary>
        public bool GradientProgress { get => (bool)GetValue(GradientProgressProperty); set => SetValue(GradientProgressProperty, value); }
        /// <summary>获取或设置 NeedleStyle。<para>English: Gets or sets the NeedleStyle value.</para></summary>
        public GaugeNeedleStyle NeedleStyle { get => (GaugeNeedleStyle)GetValue(NeedleStyleProperty); set => SetValue(NeedleStyleProperty, value); }

        /// <summary>表盘边长；未显式指定宽高时按此值测量。</summary>
        public double Size
        {
            get => (double)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        /// <summary>当前值，超出 Min~Max 会被夹取；支持双向绑定。</summary>
        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }
        /// <summary>最小值。<para>English: Gets or sets the Min value.</para></summary>

        public double Min
        {
            get => (double)GetValue(MinProperty);
            set => SetValue(MinProperty, value);
        }
        /// <summary>最大值。<para>English: Gets or sets the Max value.</para></summary>

        public double Max
        {
            get => (double)GetValue(MaxProperty);
            set => SetValue(MaxProperty, value);
        }

        /// <summary>起始角度（度，数学坐标，0 指向右侧，逆时针为正）。默认 225°。</summary>
        public double StartAngle
        {
            get => (double)GetValue(StartAngleProperty);
            set => SetValue(StartAngleProperty, value);
        }

        /// <summary>扫过角度（度），始终顺时针绘制。默认 270°，取 180° 得到半圆表盘。</summary>
        public double SweepAngle
        {
            get => (double)GetValue(SweepAngleProperty);
            set => SetValue(SweepAngleProperty, value);
        }
        /// <summary>轨道色。<para>English: Gets or sets the TrackBrush value.</para></summary>

        public Brush TrackBrush
        {
            get => (Brush)GetValue(TrackBrushProperty);
            set => SetValue(TrackBrushProperty, value);
        }
        /// <summary>进度色。<para>English: Gets or sets the ProgressBrush value.</para></summary>

        public Brush ProgressBrush
        {
            get => (Brush)GetValue(ProgressBrushProperty);
            set => SetValue(ProgressBrushProperty, value);
        }
        /// <summary>指针色。<para>English: Gets or sets the NeedleBrush value.</para></summary>

        public Brush NeedleBrush
        {
            get => (Brush)GetValue(NeedleBrushProperty);
            set => SetValue(NeedleBrushProperty, value);
        }

        /// <summary>指针轴心的底色，与所在容器背景保持一致。</summary>
        public Brush HubBrush
        {
            get => (Brush)GetValue(HubBrushProperty);
            set => SetValue(HubBrushProperty, value);
        }
        /// <summary>数值色。<para>English: Gets or sets the ValueBrush value.</para></summary>

        public Brush ValueBrush
        {
            get => (Brush)GetValue(ValueBrushProperty);
            set => SetValue(ValueBrushProperty, value);
        }
        /// <summary>标题色。<para>English: Gets or sets the TitleBrush value.</para></summary>

        public Brush TitleBrush
        {
            get => (Brush)GetValue(TitleBrushProperty);
            set => SetValue(TitleBrushProperty, value);
        }
        /// <summary>刻度色。<para>English: Gets or sets the TickBrush value.</para></summary>

        public Brush TickBrush
        {
            get => (Brush)GetValue(TickBrushProperty);
            set => SetValue(TickBrushProperty, value);
        }
        /// <summary>标签色。<para>English: Gets or sets the LabelBrush value.</para></summary>

        public Brush LabelBrush
        {
            get => (Brush)GetValue(LabelBrushProperty);
            set => SetValue(LabelBrushProperty, value);
        }
        /// <summary>获取或设置 TrackThickness。<para>English: Gets or sets the TrackThickness value.</para></summary>

        public double TrackThickness
        {
            get => (double)GetValue(TrackThicknessProperty);
            set => SetValue(TrackThicknessProperty, value);
        }
        /// <summary>获取或设置 ProgressThickness。<para>English: Gets or sets the ProgressThickness value.</para></summary>

        public double ProgressThickness
        {
            get => (double)GetValue(ProgressThicknessProperty);
            set => SetValue(ProgressThicknessProperty, value);
        }

        /// <summary>是否绘制刻度与刻度值。</summary>
        public bool ShowTicks
        {
            get => (bool)GetValue(ShowTicksProperty);
            set => SetValue(ShowTicksProperty, value);
        }

        /// <summary>主刻度数量（含首尾），同时决定刻度值个数。</summary>
        public int TickCount
        {
            get => (int)GetValue(TickCountProperty);
            set => SetValue(TickCountProperty, value);
        }

        /// <summary>每两段主刻度之间的次刻度数量，0 表示不画次刻度。</summary>
        public int MinorTicks
        {
            get => (int)GetValue(MinorTicksProperty);
            set => SetValue(MinorTicksProperty, value);
        }
        /// <summary>是否显示指针。<para>English: Gets or sets the ShowNeedle value.</para></summary>

        public bool ShowNeedle
        {
            get => (bool)GetValue(ShowNeedleProperty);
            set => SetValue(ShowNeedleProperty, value);
        }

        /// <summary>在进度弧末端画一个圆点标记，适合不显示指针的形态。</summary>
        public bool ShowMarker
        {
            get => (bool)GetValue(ShowMarkerProperty);
            set => SetValue(ShowMarkerProperty, value);
        }
        /// <summary>是否显示数值。<para>English: Gets or sets the ShowValue value.</para></summary>

        public bool ShowValue
        {
            get => (bool)GetValue(ShowValueProperty);
            set => SetValue(ShowValueProperty, value);
        }

        /// <summary>中心数值格式，默认 “{0:0}”。</summary>
        public string ValueFormat
        {
            get => (string)GetValue(ValueFormatProperty);
            set => SetValue(ValueFormatProperty, value);
        }
        /// <summary>获取或设置 TickFormat。<para>English: Gets or sets the TickFormat value.</para></summary>

        public string TickFormat
        {
            get => (string)GetValue(TickFormatProperty);
            set => SetValue(TickFormatProperty, value);
        }

        /// <summary>数值后缀，例如 “%”、“ms”、“℃”。</summary>
        public string Suffix
        {
            get => (string)GetValue(SuffixProperty);
            set => SetValue(SuffixProperty, value);
        }

        /// <summary>数值下方的说明文字。</summary>
        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        /// <summary>值变化时是否缓动过渡。</summary>
        public bool AnimateValue
        {
            get => (bool)GetValue(AnimateValueProperty);
            set => SetValue(AnimateValueProperty, value);
        }

        /// <summary>缓动时长（毫秒）。</summary>
        public int AnimationDuration
        {
            get => (int)GetValue(AnimationDurationProperty);
            set => SetValue(AnimationDurationProperty, value);
        }

        private static object CoerceValue(DependencyObject d, object baseValue)
        {
            var gauge = (AntGauge)d;
            double value = (double)baseValue;
            double min = gauge.Min;
            double max = gauge.Max;
            if (max < min) (min, max) = (max, min);
            if (double.IsNaN(value)) return min;
            return Math.Min(max, Math.Max(min, value));
        }

        private static void OnRangeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var gauge = (AntGauge)d;
            gauge.CoerceValue(ValueProperty);
            gauge.InvalidateVisual();
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var gauge = (AntGauge)d;
            if (!gauge.AnimateValue || !gauge.IsLoaded)
            {
                gauge.StopAnimation();
                gauge._display = gauge.Value;
                gauge.InvalidateVisual();
                return;
            }

            gauge.StartAnimation(gauge.Value);
        }

        private void StartAnimation(double target)
        {
            _animFrom = double.IsNaN(_display) ? Value : _display;
            _animTo = target;
            _animStart = DateTime.UtcNow;
            if (Math.Abs(_animTo - _animFrom) < 0.0001)
            {
                _display = _animTo;
                InvalidateVisual();
                return;
            }

            if (AnimationDuration <= 0)
            {
                _display = _animTo;
                InvalidateVisual();
                return;
            }

            _timer.Start();
        }

        private void StopAnimation()
        {
            _timer.Stop();
        }

        private void OnAnimationTick(object? sender, EventArgs e)
        {
            double progress = (DateTime.UtcNow - _animStart).TotalMilliseconds / Math.Max(1, AnimationDuration);
            if (progress >= 1)
            {
                _display = _animTo;
                _timer.Stop();
            }
            else
            {
                double eased = 1 - Math.Pow(1 - progress, 3);
                _display = _animFrom + (_animTo - _animFrom) * eased;
            }

            InvalidateVisual();
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            double available = Math.Min(availableSize.Width, availableSize.Height);
            if (double.IsInfinity(available)) available = 220;

            double size = Size > 0 ? Math.Min(Size, available) : available;
            if (double.IsInfinity(size) || double.IsNaN(size) || size <= 0) size = 220;
            size = Math.Max(24, size);
            return new Size(size, size);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double width = ActualWidth;
            double height = ActualHeight;
            if (width <= 0 || height <= 0) return;

            // 透明底，保证整块表盘可命中测试
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, width, height));

            double side = Math.Min(width, height);
            double cx = width / 2;
            double cy = height / 2;

            double trackThickness = Math.Max(1, TrackThickness);
            double progressThickness = ProgressThickness > 0 ? ProgressThickness : trackThickness;
            double outerLimit = side / 2 - 3;
            double trackRadius = outerLimit - trackThickness / 2;
            double progressRadius = outerLimit - progressThickness / 2;
            if (trackRadius <= 8) return;

            double start = StartAngle;
            double sweep = Math.Min(Math.Abs(SweepAngle), 359.5);
            if (sweep < 1) return;

            if (double.IsNaN(_display)) _display = Value;
            double range = Max - Min;
            double fraction = range > 0 ? (_display - Min) / range : 0;
            fraction = Math.Min(1, Math.Max(0, fraction));

            var fontFamily = TryFindResource("AntFontFamily") as FontFamily
                             ?? new FontFamily("Segoe UI, Microsoft YaHei UI");

            // 轨道（分段时按阈值分成多段彩色弧）
            var segBreaks = ParseBreaks(SegmentBreaks, Min, Max);
            var segBrushes = new System.Collections.Generic.List<Brush>();
            if (SegmentBrushes != null) foreach (var b in SegmentBrushes) if (b is Brush bb) segBrushes.Add(bb);

            if (segBreaks.Count > 0 && segBrushes.Count > 0)
            {
                double prev = Min;
                var edges = new System.Collections.Generic.List<double>(segBreaks) { Max };
                for (int i = 0; i < edges.Count; i++)
                {
                    double lo = prev, hi = edges[i];
                    prev = hi;
                    if (hi <= lo) continue;
                    double f0 = range > 0 ? (lo - Min) / range : 0;
                    double f1 = range > 0 ? (hi - Min) / range : 1;
                    var pen = new Pen(segBrushes[i % segBrushes.Count], trackThickness);
                    if (f1 - f0 >= 0.999) { pen.StartLineCap = PenLineCap.Round; pen.EndLineCap = PenLineCap.Round; }
                    dc.DrawGeometry(null, pen, CreateArc(cx, cy, trackRadius, start - sweep * f0, sweep * (f1 - f0)));
                }
            }
            else
            {
                var trackPen = new Pen(TrackBrush, trackThickness)
                {
                    StartLineCap = PenLineCap.Round,
                    EndLineCap = PenLineCap.Round
                };
                dc.DrawGeometry(null, trackPen, CreateArc(cx, cy, trackRadius, start, sweep));
            }

            // 进度弧（分段轨道下改由分段+指针表达，避免盖住彩色弧）
            if (fraction > 0 && !(segBreaks.Count > 0 && segBrushes.Count > 0))
            {
                Brush progressBrush = ProgressBrush;
                if (GradientProgress)
                {
                    var gb = new LinearGradientBrush
                    {
                        StartPoint = new Point(0.5, 1),
                        EndPoint = new Point(1, 0)
                    };
                    var baseColor = ProgressBrush is SolidColorBrush scb ? scb.Color : Colors.DodgerBlue;
                    var fadeColor = Color.FromArgb(60, baseColor.R, baseColor.G, baseColor.B);
                    gb.GradientStops.Add(new GradientStop(fadeColor, 0));
                    gb.GradientStops.Add(new GradientStop(baseColor, 1));
                    gb.Freeze();
                    progressBrush = gb;
                }
                var progressPen = new Pen(progressBrush, progressThickness)
                {
                    StartLineCap = PenLineCap.Round,
                    EndLineCap = PenLineCap.Round
                };
                dc.DrawGeometry(null, progressPen,
                    CreateArc(cx, cy, progressRadius, start, sweep * fraction));
            }

            double innerEdge = trackRadius - trackThickness / 2;

            // 刻度
            if (ShowTicks)
            {
                double tickOuter = innerEdge - 4;
                double majorLength = Math.Max(5, side * 0.035);
                double minorLength = majorLength * 0.5;
                int majorCount = Math.Max(2, TickCount);
                int minorCount = Math.Max(0, MinorTicks);
                double labelSize = Math.Clamp(side * 0.055, 10, 13);

                var tickPen = new Pen(TickBrush, 1);

                for (int i = 0; i < majorCount; i++)
                {
                    double angle = start - sweep * i / (majorCount - 1.0);
                    DrawTick(dc, tickPen, cx, cy, tickOuter, majorLength, angle);

                    if (i < majorCount - 1 && minorCount > 0)
                    {
                        for (int j = 1; j <= minorCount; j++)
                        {
                            double sub = start - sweep * (i + j / (minorCount + 1.0)) / (majorCount - 1.0);
                            DrawTick(dc, tickPen, cx, cy, tickOuter, minorLength, sub);
                        }
                    }
                }

                // 刻度值：表盘太小时留白不足，直接省略，避免与中心数值打架
                double labelRadius = tickOuter - majorLength - 8;
                bool showLabels = labelRadius > side * 0.29;
                var typeface = new Typeface(fontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
                for (int i = 0; showLabels && i < majorCount; i++)
                {
                    if (labelRadius < 12) break;
                    double angle = start - sweep * i / (majorCount - 1.0);
                    var point = PointOnCircle(cx, cy, labelRadius, angle);
                    string text = string.Format(CultureInfo.CurrentCulture, TickFormat,
                        Min + range * i / (majorCount - 1.0));
                    var formatted = new FormattedText(text, CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight, typeface, labelSize, LabelBrush,
                        VisualTreeHelper.GetDpi(this).PixelsPerDip);
                    dc.DrawText(formatted,
                        new Point(point.X - formatted.Width / 2, point.Y - formatted.Height / 2));
                }
            }

            // 中心数值
            double valueCenterY = cy + trackRadius * 0.33;
            if (ShowValue)
            {
                string text = string.Format(CultureInfo.CurrentCulture,
                    string.IsNullOrEmpty(ValueFormat) ? "{0:0}" : ValueFormat, _display);
                double valueSize = Math.Clamp(side * 0.16, 12, 54);
                var typeface = new Typeface(fontFamily, FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
                double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
                var formatted = new FormattedText(text, CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, typeface, valueSize, ValueBrush, dpi);

                FormattedText? suffix = null;
                if (!string.IsNullOrEmpty(Suffix))
                {
                    suffix = new FormattedText(Suffix, CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight, typeface, valueSize * 0.38, ValueBrush, dpi);
                }

                double totalWidth = formatted.Width + (suffix?.Width ?? 0) + (suffix != null ? 3 : 0);
                double left = cx - totalWidth / 2;
                double top = valueCenterY - formatted.Height / 2;
                dc.DrawText(formatted, new Point(left, top));
                if (suffix != null)
                {
                    dc.DrawText(suffix, new Point(left + formatted.Width + 3,
                        top + formatted.Height - suffix.Height - 3));
                }
            }

            // 说明文字
            if (!string.IsNullOrEmpty(Title))
            {
                double titleSize = Math.Clamp(side * 0.048, 10, 13);
                var typeface = new Typeface(fontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
                var formatted = new FormattedText(Title, CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, typeface, titleSize, TitleBrush,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip)
                {
                    // 底部开口有限，过长标题按角度收敛处宽度截断，避免压到 0 / 最大值刻度
                    MaxTextWidth = trackRadius * 1.25,
                    Trimming = TextTrimming.CharacterEllipsis
                };
                double y = ShowValue ? cy + trackRadius * 0.60 : valueCenterY;
                dc.DrawText(formatted, new Point(cx - Math.Min(formatted.Width, trackRadius * 1.25) / 2, y));
            }

            // 指针
            double angleDeg = start - sweep * fraction;
            if (ShowNeedle)
            {
                double needleLength = innerEdge - 6;
                double radians = angleDeg * Math.PI / 180;
                var direction = new Vector(Math.Cos(radians), -Math.Sin(radians));
                var normal = new Vector(-direction.Y, direction.X);
                var center = new Point(cx, cy);
                var tip = center + direction * needleLength;

                var geometry = new StreamGeometry();
                using (var ctx = geometry.Open())
                {
                    if (NeedleStyle == GaugeNeedleStyle.Blade)
                    {
                        ctx.BeginFigure(tip, true, true);
                        ctx.LineTo(center + normal * 4.4, true, false);
                        ctx.LineTo(center - direction * 7 - normal * 1.2, true, false);
                        ctx.LineTo(center - normal * 4.4, true, false);
                    }
                    else
                    {
                        // 细线 / 圆头短棒：没有外扩的刀片，线宽决定粗细
                        double tail = NeedleStyle == GaugeNeedleStyle.Bar ? 14 : 6;
                        double half = NeedleStyle == GaugeNeedleStyle.Bar ? 3.6 : 1.3;
                        ctx.BeginFigure(center + direction * needleLength, true, true);
                        ctx.LineTo(center + normal * half, true, false);
                        ctx.LineTo(center - direction * tail, true, false);
                        ctx.LineTo(center - normal * half, true, false);
                    }
                }
                geometry.Freeze();
                if (NeedleStyle == GaugeNeedleStyle.Line)
                    dc.DrawGeometry(NeedleBrush, new Pen(NeedleBrush, 1.6) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, geometry);
                else
                    dc.DrawGeometry(NeedleBrush, null, geometry);

                // 轴心
                dc.DrawEllipse(NeedleBrush, null, center, 5.4, 5.4);
                dc.DrawEllipse(HubBrush, null, center, 2.1, 2.1);
            }
            else if (ShowMarker)
            {
                var marker = PointOnCircle(cx, cy, trackRadius, angleDeg);
                dc.DrawEllipse(HubBrush, new Pen(ProgressBrush, 2.5), marker, 4.2, 4.2);
            }
        }

        /// <summary>解析 "60,80" 这类分段阈值，过滤掉越界与无序项。</summary>
        private static System.Collections.Generic.List<double> ParseBreaks(string? text, double min, double max)
        {
            var list = new System.Collections.Generic.List<double>();
            if (string.IsNullOrWhiteSpace(text)) return list;
            foreach (var part in text.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (double.TryParse(part, NumberStyles.Float, CultureInfo.InvariantCulture, out var v)
                    || double.TryParse(part, NumberStyles.Float, CultureInfo.CurrentCulture, out v))
                    if (v > min && v < max) list.Add(v);
            }
            list.Sort();
            return list;
        }

        private static void DrawTick(DrawingContext dc, Pen pen, double cx, double cy,
            double outerRadius, double length, double angle)
        {
            var from = PointOnCircle(cx, cy, outerRadius, angle);
            var to = PointOnCircle(cx, cy, outerRadius - length, angle);
            dc.DrawLine(pen, from, to);
        }

        private static Point PointOnCircle(double cx, double cy, double radius, double angleDegrees)
        {
            double radians = angleDegrees * Math.PI / 180;
            return new Point(cx + radius * Math.Cos(radians), cy - radius * Math.Sin(radians));
        }

        private static StreamGeometry CreateArc(double cx, double cy, double radius,
            double startDegrees, double sweepDegrees)
        {
            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(PointOnCircle(cx, cy, radius, startDegrees), false, false);
                ctx.ArcTo(PointOnCircle(cx, cy, radius, startDegrees - sweepDegrees),
                    new Size(radius, radius), 0, sweepDegrees > 180, SweepDirection.Clockwise, true, false);
            }
            geometry.Freeze();
            return geometry;
        }
    }
}