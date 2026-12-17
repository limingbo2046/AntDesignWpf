using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MediaColor = System.Windows.Media.Color;

namespace AntDesign.Wpf
{
    /// <summary>单条流光的局部配置，用于 <see cref="AntBorderBeam.Items"/>。<para>English: WPF implementation of the antd Border Beam Item component.</para></summary>
    public class AntBorderBeamItem
    {
        /// <summary>该条流光的颜色，支持纯色或渐变；为空时继承外层 Color。</summary>
        public Brush? Color { get; set; }

        /// <summary>按 0~100 停靠点声明的渐变颜色；设置后优先于 <see cref="Color"/>，为空时继承外层 ColorStops。</summary>
        public IEnumerable<AntBorderBeamColorStop>? ColorStops { get; set; }

        /// <summary>该条流光的线宽（像素）；为空时继承外层 LineWidth。</summary>
        public double? LineWidth { get; set; }

        /// <summary>该条流光相对容器边缘的外扩距离（像素）。</summary>
        public double? Outset { get; set; }

        /// <summary>该条流光的方形渐变层边长（像素）；为空时继承外层 Size。</summary>
        public double? Size { get; set; }
    }

    /// <summary>渐变停靠点，Percent 使用与 antd 一致的 0~100 输入区间。<para>English: WPF implementation of the antd Border Beam Color Stop component.</para></summary>
    public class AntBorderBeamColorStop
    {
        /// <summary>颜色。<para>English: Gets or sets the Color value.</para></summary>
        public MediaColor Color { get; set; }
        /// <summary>百分比。<para>English: Gets or sets the Percent value.</para></summary>

        public double Percent { get; set; }
    }

    /// <summary>
    /// 边框流光：在容器圆角边框上叠加持续环绕的装饰性高亮，用于强化焦点但不承载业务状态。
    /// 继承 <see cref="Border"/>，原有 Background / BorderBrush / CornerRadius / Padding / Child 均可继续使用。
    /// <para>English: WPF implementation of the antd Border Beam component.</para></summary>
    public class AntBorderBeam : Border
    {
        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            nameof(Color), typeof(Brush), typeof(AntBorderBeam),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ColorStopsProperty = DependencyProperty.Register(
            nameof(ColorStops), typeof(IEnumerable<AntBorderBeamColorStop>), typeof(AntBorderBeam),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty CountProperty = DependencyProperty.Register(
            nameof(Count), typeof(int), typeof(AntBorderBeam),
            new FrameworkPropertyMetadata(1, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty DurationProperty = DependencyProperty.Register(
            nameof(Duration), typeof(double), typeof(AntBorderBeam),
            new FrameworkPropertyMetadata(6d, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ItemsProperty = DependencyProperty.Register(
            nameof(Items), typeof(IEnumerable<AntBorderBeamItem>), typeof(AntBorderBeam),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty LineWidthProperty = DependencyProperty.Register(
            nameof(LineWidth), typeof(double), typeof(AntBorderBeam),
            new FrameworkPropertyMetadata(1d, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty OutsetProperty = DependencyProperty.Register(
            nameof(Outset), typeof(double), typeof(AntBorderBeam),
            new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size), typeof(double), typeof(AntBorderBeam),
            new FrameworkPropertyMetadata(100d, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty IsPlayingProperty = DependencyProperty.Register(
            nameof(IsPlaying), typeof(bool), typeof(AntBorderBeam),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender, OnIsPlayingChanged));


        public static readonly DependencyProperty ReverseProperty = DependencyProperty.Register(
            nameof(Reverse), typeof(bool), typeof(AntBorderBeam),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty BeamOpacityProperty = DependencyProperty.Register(
            nameof(BeamOpacity), typeof(double), typeof(AntBorderBeam),
            new FrameworkPropertyMetadata(1d, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty RespectReducedMotionProperty = DependencyProperty.Register(
            nameof(RespectReducedMotion), typeof(bool), typeof(AntBorderBeam),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        private readonly Stopwatch _clock = new();
        private bool _hooked;

        public AntBorderBeam()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        /// <summary>流光颜色，支持纯色或 WPF 渐变；为空时取 ColorStops 或主题 AntPrimaryBrush。</summary>
        public Brush? Color
        {
            get => (Brush?)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }

        /// <summary>按 0~100 停靠点声明的渐变颜色；设置后优先于 Color。</summary>
        public IEnumerable<AntBorderBeamColorStop>? ColorStops
        {
            get => (IEnumerable<AntBorderBeamColorStop>?)GetValue(ColorStopsProperty);
            set => SetValue(ColorStopsProperty, value);
        }

        /// <summary>同时显示的光束数量，默认 1；设置 Items 时以 Items 数量为准。</summary>
        public int Count
        {
            get => (int)GetValue(CountProperty);
            set => SetValue(CountProperty, value);
        }

        /// <summary>绕边框一周所需秒数，默认 6。</summary>
        public double Duration
        {
            get => (double)GetValue(DurationProperty);
            set => SetValue(DurationProperty, value);
        }

        /// <summary>逐条流光的局部配置，可分别指定颜色、线宽、外扩与方形渐变层边长。</summary>
        public IEnumerable<AntBorderBeamItem>? Items
        {
            get => (IEnumerable<AntBorderBeamItem>?)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        /// <summary>流光线宽（像素），默认 1。</summary>
        public double LineWidth
        {
            get => (double)GetValue(LineWidthProperty);
            set => SetValue(LineWidthProperty, value);
        }

        /// <summary>流光层相对容器边缘的外扩距离（像素），默认 0。</summary>
        public double Outset
        {
            get => (double)GetValue(OutsetProperty);
            set => SetValue(OutsetProperty, value);
        }

        /// <summary>方形渐变层的边长（像素），默认 100；不是路径上的可见段长度。</summary>
        public double Size
        {
            get => (double)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        /// <summary>是否播放流光动画。</summary>
        public bool IsPlaying
        {
            get => (bool)GetValue(IsPlayingProperty);
            set => SetValue(IsPlayingProperty, value);
        }


        /// <summary>反向环绕。</summary>
        public bool Reverse
        {
            get => (bool)GetValue(ReverseProperty);
            set => SetValue(ReverseProperty, value);
        }

        /// <summary>只作用于流光层的透明度，0~1；可用于悬停显隐而不影响容器内容。</summary>
        public double BeamOpacity
        {
            get => (double)GetValue(BeamOpacityProperty);
            set => SetValue(BeamOpacityProperty, value);
        }

        /// <summary>系统关闭客户端动画时自动隐藏流光，默认 true，对应 prefers-reduced-motion。</summary>
        public bool RespectReducedMotion
        {
            get => (bool)GetValue(RespectReducedMotionProperty);
            set => SetValue(RespectReducedMotionProperty, value);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (!_hooked)
            {
                CompositionTarget.Rendering += OnRendering;
                ThemeManager.ThemeChanged += OnThemeChanged;
                _hooked = true;
            }
            if (IsPlaying) _clock.Start();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_hooked)
            {
                CompositionTarget.Rendering -= OnRendering;
                ThemeManager.ThemeChanged -= OnThemeChanged;
                _hooked = false;
            }
            _clock.Stop();
        }

        private static void OnIsPlayingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var beam = (AntBorderBeam)d;
            if ((bool)e.NewValue) beam._clock.Start();
            else beam._clock.Stop();
            beam.InvalidateVisual();
        }

        private void OnThemeChanged(object? sender, EventArgs e) => InvalidateVisual();

        private void OnRendering(object? sender, EventArgs e)
        {
            if (IsPlaying) InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            if (ActualWidth <= 0 || ActualHeight <= 0) return;
            if (RespectReducedMotion && !SystemParameters.ClientAreaAnimation) return;

            double opacity = Math.Clamp(BeamOpacity, 0, 1);
            if (opacity <= 0) return;

            var items = Items?.ToList();
            int count = items is { Count: > 0 } ? items.Count : Math.Max(1, Count);
            double phase = (_clock.Elapsed.TotalSeconds / Math.Max(0.2, Duration)) % 1;
            if (phase < 0) phase += 1;
            if (Reverse) phase = 1 - phase;

            dc.PushOpacity(opacity);
            try
            {
                for (int i = 0; i < count; i++)
                {
                    AntBorderBeamItem? item = items is { Count: > 0 }
                        ? items[i % items.Count]
                        : null;
                    double lineWidth = Math.Max(0.5, item?.LineWidth ?? LineWidth);
                    double outset = Math.Max(0, item?.Outset ?? Outset);
                    double size = Math.Max(2, item?.Size ?? Size);
                    var palette = ResolvePalette(item);
                    DrawBeam(dc, phase, i, count, palette, size, lineWidth, outset);
                }
            }
            finally
            {
                dc.Pop();
            }
        }

        private void DrawBeam(DrawingContext dc, double phase, int index, int count,
            IReadOnlyList<BeamStop> palette, double size, double lineWidth, double outset)
        {
            double width = ActualWidth + outset * 2;
            double height = ActualHeight + outset * 2;
            var radius = ExpandRadius(CornerRadius, outset);
            double perimeter = Perimeter(width, height, radius);
            if (perimeter <= 0) return;

            double headDistance = (phase + index / (double)count) * perimeter;
            Point centerline = PointAt(headDistance, width, height, radius);
            Point headPoint = new Point(centerline.X - outset, centerline.Y - outset);

            double length = Math.Min(size, perimeter * 0.75);
            const int samples = 48;
            Point previous = headPoint;
            for (int i = 1; i < samples; i++)
            {
                double t = i / (double)(samples - 1);
                double distance = headDistance - length * t;
                if (distance < 0) distance += perimeter;
                Point p = PointAt(distance, width, height, radius);
                Point point = new Point(p.X - outset, p.Y - outset);

                double fade = 1 - t;
                MediaColor color = ColorAt(palette, fade);
                byte alpha = (byte)Math.Round(color.A * fade);
                var pen = new Pen(new SolidColorBrush(MediaColor.FromArgb(alpha, color.R, color.G, color.B)), lineWidth)
                {
                    StartLineCap = PenLineCap.Round,
                    EndLineCap = PenLineCap.Round,
                    LineJoin = PenLineJoin.Round
                };
                pen.Freeze();
                dc.DrawLine(pen, previous, point);
                previous = point;
            }
        }

        private IReadOnlyList<BeamStop> ResolvePalette(AntBorderBeamItem? item)
        {
            var itemStops = item?.ColorStops?.ToList();
            var topStops = ColorStops?.ToList();
            var configured = itemStops is { Count: > 0 } ? itemStops : topStops;
            if (configured is { Count: > 0 })
            {
                return configured
                    .Select(s => new BeamStop(Math.Clamp(s.Percent / 100d, 0, 1), s.Color))
                    .OrderBy(s => s.Offset)
                    .ToList();
            }

            Brush brush = item?.Color ?? Color ?? GetThemeBrush();
            if (brush is SolidColorBrush solid)
            {
                return new[] { new BeamStop(0, solid.Color), new BeamStop(1, solid.Color) };
            }

            if (brush is GradientBrush gradient && gradient.GradientStops.Count > 0)
            {
                return gradient.GradientStops
                    .Select(s => new BeamStop(Math.Clamp(s.Offset, 0, 1), s.Color))
                    .OrderBy(s => s.Offset)
                    .ToList();
            }

            MediaColor fallback = MediaColor.FromRgb(0x16, 0x77, 0xFF);
            return new[] { new BeamStop(0, fallback), new BeamStop(1, fallback) };
        }


        private Brush GetThemeBrush()
        {
            if (TryFindResource("AntPrimaryBrush") is Brush themed) return themed;
            return new SolidColorBrush(MediaColor.FromRgb(0x16, 0x77, 0xFF));
        }

        private static MediaColor ColorAt(IReadOnlyList<BeamStop> palette, double t)
        {
            if (palette.Count == 0) return MediaColor.FromRgb(0x16, 0x77, 0xFF);
            t = Math.Clamp(t, 0, 1);
            if (t <= palette[0].Offset) return palette[0].Color;
            if (t >= palette[^1].Offset) return palette[^1].Color;

            for (int i = 1; i < palette.Count; i++)
            {
                if (t > palette[i].Offset) continue;
                var a = palette[i - 1];
                var b = palette[i];
                double span = b.Offset - a.Offset;
                double k = span <= 0 ? 1 : (t - a.Offset) / span;
                return MediaColor.FromArgb(
                    (byte)(a.Color.A + (b.Color.A - a.Color.A) * k),
                    (byte)(a.Color.R + (b.Color.R - a.Color.R) * k),
                    (byte)(a.Color.G + (b.Color.G - a.Color.G) * k),
                    (byte)(a.Color.B + (b.Color.B - a.Color.B) * k));
            }
            return palette[^1].Color;
        }


        private static CornerRadius ExpandRadius(CornerRadius radius, double amount)
        {
            return new CornerRadius(
                Math.Max(0, radius.TopLeft + amount),
                Math.Max(0, radius.TopRight + amount),
                Math.Max(0, radius.BottomRight + amount),
                Math.Max(0, radius.BottomLeft + amount));
        }


        private static CornerRadius NormalizeRadius(Rect rect, CornerRadius radius)
        {
            double w = Math.Max(0, rect.Width);
            double h = Math.Max(0, rect.Height);
            double max = Math.Min(w, h) / 2;
            double tl = Math.Clamp(radius.TopLeft, 0, max);
            double tr = Math.Clamp(radius.TopRight, 0, max);
            double br = Math.Clamp(radius.BottomRight, 0, max);
            double bl = Math.Clamp(radius.BottomLeft, 0, max);

            double topSum = tl + tr;
            if (topSum > w && topSum > 0)
            {
                double k = w / topSum;
                tl *= k;
                tr *= k;
            }
            double bottomSum = bl + br;
            if (bottomSum > w && bottomSum > 0)
            {
                double k = w / bottomSum;
                bl *= k;
                br *= k;
            }
            double leftSum = tl + bl;
            if (leftSum > h && leftSum > 0)
            {
                double k = h / leftSum;
                tl *= k;
                bl *= k;
            }
            double rightSum = tr + br;
            if (rightSum > h && rightSum > 0)
            {
                double k = h / rightSum;
                tr *= k;
                br *= k;
            }

            return new CornerRadius(tl, tr, br, bl);
        }

        private static double Perimeter(double width, double height, CornerRadius radius)
        {
            var r = NormalizeRadius(new Rect(0, 0, width, height), radius);
            double top = Math.Max(0, width - r.TopLeft - r.TopRight);
            double right = Math.Max(0, height - r.TopRight - r.BottomRight);
            double bottom = Math.Max(0, width - r.BottomLeft - r.BottomRight);
            double left = Math.Max(0, height - r.TopLeft - r.BottomLeft);
            return top + right + bottom + left
                + Math.PI * (r.TopLeft + r.TopRight + r.BottomRight + r.BottomLeft) / 2;
        }

        private static Point PointAt(double distance, double width, double height, CornerRadius radius)
        {
            var r = NormalizeRadius(new Rect(0, 0, width, height), radius);
            double top = Math.Max(0, width - r.TopLeft - r.TopRight);
            double arcTR = Math.PI * r.TopRight / 2;
            double right = Math.Max(0, height - r.TopRight - r.BottomRight);
            double arcBR = Math.PI * r.BottomRight / 2;
            double bottom = Math.Max(0, width - r.BottomLeft - r.BottomRight);
            double arcBL = Math.PI * r.BottomLeft / 2;
            double left = Math.Max(0, height - r.TopLeft - r.BottomLeft);
            double arcTL = Math.PI * r.TopLeft / 2;
            double perimeter = top + arcTR + right + arcBR + bottom + arcBL + left + arcTL;
            if (perimeter <= 0) return new Point(width / 2, height / 2);

            distance %= perimeter;
            if (distance < 0) distance += perimeter;

            if (distance < top)
                return new Point(r.TopLeft + distance, 0);
            distance -= top;

            if (distance < arcTR)
            {
                double angle = -Math.PI / 2 + distance / Math.Max(r.TopRight, 1e-6);
                return new Point(width - r.TopRight + r.TopRight * Math.Cos(angle),
                    r.TopRight + r.TopRight * Math.Sin(angle));
            }
            distance -= arcTR;

            if (distance < right)
                return new Point(width, r.TopRight + distance);
            distance -= right;

            if (distance < arcBR)
            {
                double angle = distance / Math.Max(r.BottomRight, 1e-6);
                return new Point(width - r.BottomRight + r.BottomRight * Math.Cos(angle),
                    height - r.BottomRight + r.BottomRight * Math.Sin(angle));
            }
            distance -= arcBR;

            if (distance < bottom)
                return new Point(width - r.BottomRight - distance, height);
            distance -= bottom;

            if (distance < arcBL)
            {
                double angle = Math.PI / 2 + distance / Math.Max(r.BottomLeft, 1e-6);
                return new Point(r.BottomLeft + r.BottomLeft * Math.Cos(angle),
                    height - r.BottomLeft + r.BottomLeft * Math.Sin(angle));
            }
            distance -= arcBL;

            if (distance < left)
                return new Point(0, height - r.BottomLeft - distance);
            distance -= left;

            double finalAngle = Math.PI + distance / Math.Max(r.TopLeft, 1e-6);
            return new Point(r.TopLeft + r.TopLeft * Math.Cos(finalAngle),
                r.TopLeft + r.TopLeft * Math.Sin(finalAngle));
        }

        private readonly struct BeamStop
        {
            public BeamStop(double offset, MediaColor color)
            {
                Offset = offset;
                Color = color;
            }
            /// <summary>获取或设置 Offset。<para>English: Gets or sets the Offset value.</para></summary>

            public double Offset { get; }
            /// <summary>颜色。<para>English: Gets or sets the Color value.</para></summary>
            public MediaColor Color { get; }
        }
    }
}




