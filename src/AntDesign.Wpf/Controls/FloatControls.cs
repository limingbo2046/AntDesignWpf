using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    public enum FloatButtonShape
    {
        Circle,
        Square
    }

    public enum FloatButtonVariant
    {
        Default,
        Primary
    }

    /// <summary>
    /// antd FloatButton：贴在页面角落的悬浮按钮。
    /// 纯图标时是 40×40 的圆/方；带 Description 时自动变成「图标 + 文字」的胶囊。
    /// <para>English: WPF implementation of the antd Float Button component.</para></summary>
    public class AntFloatButton : Button
    {
        public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
            nameof(Icon), typeof(string), typeof(AntFloatButton), new FrameworkPropertyMetadata(string.Empty));

        public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(
            nameof(Description), typeof(string), typeof(AntFloatButton),
            new FrameworkPropertyMetadata(string.Empty, OnDescriptionChanged));

        public static readonly DependencyProperty ShapeProperty = DependencyProperty.Register(
            nameof(Shape), typeof(FloatButtonShape), typeof(AntFloatButton),
            new FrameworkPropertyMetadata(FloatButtonShape.Circle, OnShapeChanged));

        public static readonly DependencyProperty VariantProperty = DependencyProperty.Register(
            nameof(Variant), typeof(FloatButtonVariant), typeof(AntFloatButton),
            new FrameworkPropertyMetadata(FloatButtonVariant.Default));

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            nameof(CornerRadius), typeof(CornerRadius), typeof(AntFloatButton),
            new FrameworkPropertyMetadata(new CornerRadius(999)));

        public static readonly DependencyProperty ShowProgressProperty = DependencyProperty.Register(
            nameof(ShowProgress), typeof(bool), typeof(AntFloatButton),
            new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register(
            nameof(Progress), typeof(double), typeof(AntFloatButton),
            new FrameworkPropertyMetadata(0d));
        /// <summary>图标。<para>English: Gets or sets the Icon value.</para></summary>

        public string Icon { get => (string)GetValue(IconProperty); set => SetValue(IconProperty, value); }
        /// <summary>描述文字。<para>English: Gets or sets the Description value.</para></summary>
        public string Description { get => (string)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }
        /// <summary>形状。<para>English: Gets or sets the Shape value.</para></summary>
        public FloatButtonShape Shape { get => (FloatButtonShape)GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
        /// <summary>外观变体。<para>English: Gets or sets the Variant value.</para></summary>
        public FloatButtonVariant Variant { get => (FloatButtonVariant)GetValue(VariantProperty); set => SetValue(VariantProperty, value); }
        /// <summary>圆角。<para>English: Gets or sets the CornerRadius value.</para></summary>
        public CornerRadius CornerRadius { get => (CornerRadius)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
        /// <summary>是否显示进度。<para>English: Gets or sets the ShowProgress value.</para></summary>
        public bool ShowProgress { get => (bool)GetValue(ShowProgressProperty); set => SetValue(ShowProgressProperty, value); }
        /// <summary>进度（0~1）。<para>English: Gets or sets the Progress value.</para></summary>
        public double Progress { get => (double)GetValue(ProgressProperty); set => SetValue(ProgressProperty, value); }

        public AntFloatButton()
        {
            Height = 40;
            Width = 40;
            MinWidth = 0;
            Padding = new Thickness(0);
            BorderThickness = new Thickness(0);
            FontSize = 12;
            Cursor = System.Windows.Input.Cursors.Hand;
            Focusable = false;
            IsTabStop = false;
        }

        private static void OnDescriptionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var self = (AntFloatButton)d;
            bool hasText = e.NewValue is string s && !string.IsNullOrWhiteSpace(s);
            // 有描述时宽高都交给内容决定，内边距换成左右 12 / 上下 6，圆角收成 8
            self.Width = hasText ? double.NaN : 40;
            self.Height = hasText ? double.NaN : 40;
            self.MinHeight = hasText ? 40 : 0;
            self.Padding = hasText ? new Thickness(12, 6, 12, 6) : new Thickness(0);
            self.CornerRadius = hasText ? new CornerRadius(8) : self.Shape == FloatButtonShape.Circle ? new CornerRadius(999) : new CornerRadius(8);
        }

        private static void OnShapeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var self = (AntFloatButton)d;
            bool hasText = !string.IsNullOrWhiteSpace(self.Description);
            if (!hasText)
                self.CornerRadius = e.NewValue is FloatButtonShape.Circle ? new CornerRadius(999) : new CornerRadius(8);
        }
    }

    /// <summary>
    /// antd FloatButton.Group：把若干悬浮按钮装进一个白色（暗色为 #1F1F1F）圆角容器，
    /// 支持纵向 / 横向排列。Panel 自身画出圆角背景，因此不需要额外模板。
    /// <para>English: WPF implementation of the antd Float Button Group component.</para></summary>
    public class AntFloatButtonGroup : Panel
    {
        public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
            nameof(Orientation), typeof(Orientation), typeof(AntFloatButtonGroup),
            new FrameworkPropertyMetadata(Orientation.Vertical, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty SpacingProperty = DependencyProperty.Register(
            nameof(Spacing), typeof(double), typeof(AntFloatButtonGroup),
            new FrameworkPropertyMetadata(16.0, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty PaddingProperty = DependencyProperty.Register(
            nameof(Padding), typeof(Thickness), typeof(AntFloatButtonGroup),
            new FrameworkPropertyMetadata(new Thickness(8), FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            nameof(CornerRadius), typeof(CornerRadius), typeof(AntFloatButtonGroup),
            new FrameworkPropertyMetadata(new CornerRadius(16), FrameworkPropertyMetadataOptions.AffectsRender));
        /// <summary>排列方向。<para>English: Gets or sets the Orientation value.</para></summary>

        public Orientation Orientation { get => (Orientation)GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
        /// <summary>间距。<para>English: Gets or sets the Spacing value.</para></summary>
        public double Spacing { get => (double)GetValue(SpacingProperty); set => SetValue(SpacingProperty, value); }
        /// <summary>获取或设置 Padding。<para>English: Gets or sets the Padding value.</para></summary>
        public Thickness Padding { get => (Thickness)GetValue(PaddingProperty); set => SetValue(PaddingProperty, value); }
        /// <summary>圆角。<para>English: Gets or sets the CornerRadius value.</para></summary>
        public CornerRadius CornerRadius { get => (CornerRadius)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }

        protected override Size MeasureOverride(Size availableSize)
        {
            var pad = Padding;
            double main = 0, cross = 0;
            int visible = 0;
            foreach (UIElement child in InternalChildren)
            {
                if (child.Visibility == Visibility.Collapsed) continue;
                child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                var d = child.DesiredSize;
                main += (visible > 0 ? Spacing : 0) + (Orientation == Orientation.Horizontal ? d.Width : d.Height);
                cross = Math.Max(cross, Orientation == Orientation.Horizontal ? d.Height : d.Width);
                visible++;
            }
            return Orientation == Orientation.Horizontal
                ? new Size(main + pad.Left + pad.Right, cross + pad.Top + pad.Bottom)
                : new Size(cross + pad.Left + pad.Right, main + pad.Top + pad.Bottom);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            var pad = Padding;
            double offset = Orientation == Orientation.Horizontal ? pad.Left : pad.Top;
            foreach (UIElement child in InternalChildren)
            {
                if (child.Visibility == Visibility.Collapsed) continue;
                var d = child.DesiredSize;
                if (Orientation == Orientation.Horizontal)
                {
                    child.Arrange(new Rect(offset, pad.Top, d.Width, d.Height));
                    offset += d.Width + Spacing;
                }
                else
                {
                    child.Arrange(new Rect(pad.Left, offset, d.Width, d.Height));
                    offset += d.Height + Spacing;
                }
            }
            return finalSize;
        }

        protected override void OnRender(DrawingContext dc)
        {
            // 圆角容器背景由 Panel 自己画，避免外再套一层 Border
            if (Background is Brush brush)
            {
                var radius = Math.Max(CornerRadius.TopLeft, Math.Max(CornerRadius.TopRight, Math.Max(CornerRadius.BottomRight, CornerRadius.BottomLeft)));
                dc.DrawRoundedRectangle(brush, null, new Rect(RenderSize), radius, radius);
            }
        }
    }

    /// <summary>沿按钮外缘绘制滚动进度圆弧；Progress 为 0 时不绘制，1 时闭合为整圆。<para>English: WPF implementation of the antd Scroll Progress Ring component.</para></summary>
    public class AntScrollProgressRing : FrameworkElement
    {
        public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register(
            nameof(Progress), typeof(double), typeof(AntScrollProgressRing),
            new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty RingBrushProperty = DependencyProperty.Register(
            nameof(RingBrush), typeof(Brush), typeof(AntScrollProgressRing),
            new FrameworkPropertyMetadata(Brushes.DodgerBlue, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty RingThicknessProperty = DependencyProperty.Register(
            nameof(RingThickness), typeof(double), typeof(AntScrollProgressRing),
            new FrameworkPropertyMetadata(2d, FrameworkPropertyMetadataOptions.AffectsRender));
        /// <summary>进度（0~1）。<para>English: Gets or sets the Progress value.</para></summary>

        public double Progress { get => (double)GetValue(ProgressProperty); set => SetValue(ProgressProperty, value); }
        /// <summary>圆环颜色。<para>English: Gets or sets the RingBrush value.</para></summary>
        public Brush RingBrush { get => (Brush)GetValue(RingBrushProperty); set => SetValue(RingBrushProperty, value); }
        /// <summary>圆环线宽。<para>English: Gets or sets the RingThickness value.</para></summary>
        public double RingThickness { get => (double)GetValue(RingThicknessProperty); set => SetValue(RingThicknessProperty, value); }

        public AntScrollProgressRing()
        {
            IsHitTestVisible = false;
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            double size = Math.Min(ActualWidth, ActualHeight);
            double progress = Math.Clamp(Progress, 0, 1);
            if (size <= 4 || progress <= 0.001) return;

            double thickness = Math.Max(1, RingThickness);
            double inset = thickness / 2 + 0.5;
            double radius = (size - 2 * inset) / 2;
            Point center = new(size / 2, size / 2);
            var pen = new Pen(RingBrush, thickness)
            {
                StartLineCap = PenLineCap.Round,
                EndLineCap = PenLineCap.Round
            };

            if (progress >= 0.999)
            {
                dc.DrawEllipse(null, pen, center, radius, radius);
                return;
            }

            double start = -Math.PI / 2;
            double sweep = Math.PI * 2 * progress;
            int steps = Math.Max(8, (int)Math.Ceiling(progress * 96));
            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(new Point(center.X, center.Y - radius), false, false);
                for (int i = 1; i <= steps; i++)
                {
                    double angle = start + sweep * i / steps;
                    ctx.LineTo(new Point(center.X + radius * Math.Cos(angle), center.Y + radius * Math.Sin(angle)), true, false);
                }
            }
            geometry.Freeze();
            dc.DrawGeometry(null, pen, geometry);
        }
    }

    /// <summary>
    /// antd BackTop：滚动超过阈值后出现的「回到顶部」悬浮按钮。
    /// Target 指向任意 ScrollViewer，点击后按 400ms 缓动滚回 0。
    /// <para>English: WPF implementation of the antd Back Top component.</para></summary>
    public class AntBackTop : AntFloatButton
    {
        public static readonly DependencyProperty TargetProperty = DependencyProperty.Register(
            nameof(Target), typeof(ScrollViewer), typeof(AntBackTop),
            new FrameworkPropertyMetadata(null, OnTargetChanged));

        public static readonly DependencyProperty VisibilityDistanceProperty = DependencyProperty.Register(
            nameof(VisibilityDistance), typeof(double), typeof(AntBackTop),
            new FrameworkPropertyMetadata(200.0, OnTargetChanged));
        /// <summary>获取或设置 Target。<para>English: Gets or sets the Target value.</para></summary>

        public ScrollViewer? Target { get => (ScrollViewer?)GetValue(TargetProperty); set => SetValue(TargetProperty, value); }
        /// <summary>获取或设置 VisibilityDistance。<para>English: Gets or sets the VisibilityDistance value.</para></summary>
        public double VisibilityDistance { get => (double)GetValue(VisibilityDistanceProperty); set => SetValue(VisibilityDistanceProperty, value); }

        private DispatcherTimer? _timer;
        private double _from, _elapsed;

        public AntBackTop()
        {
            Visibility = Visibility.Collapsed;
            Click += (_, _) => AnimateToTop();
        }

        private static void OnTargetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var self = (AntBackTop)d;
            if (e.OldValue is ScrollViewer old) old.ScrollChanged -= self.OnScrollChanged;
            if (e.NewValue is ScrollViewer sv)
            {
                sv.ScrollChanged += self.OnScrollChanged;
                self.UpdateVisibility(sv);
            }
            else if (e.Property == TargetProperty)
            {
                self.Visibility = Visibility.Collapsed;
            }
        }

        private void OnScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (sender is ScrollViewer sv) UpdateVisibility(sv);
        }

        private void UpdateVisibility(ScrollViewer sv)
        {
            Visibility = sv.VerticalOffset > VisibilityDistance ? Visibility.Visible : Visibility.Collapsed;
            Progress = sv.ScrollableHeight > 0
                ? Math.Clamp(sv.VerticalOffset / sv.ScrollableHeight, 0, 1)
                : 0;
        }

        private void AnimateToTop()
        {
            if (Target is not ScrollViewer sv || sv.VerticalOffset <= 0) return;
            _from = sv.VerticalOffset;
            _elapsed = 0;
            _timer ??= new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(16) };
            _timer.Tick -= OnTick;
            _timer.Tick += OnTick;
            _timer.Start();
        }

        private void OnTick(object? sender, EventArgs e)
        {
            if (Target is not ScrollViewer sv)
            {
                _timer?.Stop();
                return;
            }
            _elapsed += 16;
            double t = Math.Min(1, _elapsed / 400.0);
            double eased = 1 - Math.Pow(1 - t, 3); // ease-out cubic，起手快、收尾稳
            sv.ScrollToVerticalOffset(_from * (1 - eased));
            if (t >= 1)
            {
                _timer?.Stop();
                sv.ScrollToVerticalOffset(0);
            }
        }
    }
}

