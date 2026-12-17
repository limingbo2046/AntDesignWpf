using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>antd Carousel 指示点的位置。</summary>
    public enum CarouselDotPosition
    {
        Bottom,
        Top,
        Left,
        Right,
    }

    /// <summary>antd Carousel 的切换效果。</summary>
    public enum CarouselEffect
    {
        ScrollX,
        Fade,
    }

    /// <summary>antd Carousel：单项展示 + 左右箭头 + 指示点，可自动轮播。<para>English: WPF implementation of the antd Carousel component.</para></summary>
    public class AntCarousel : ItemsControl
    {
        private readonly DispatcherTimer _timer;
        private StackPanel? _dots;
        private string _dotGroup = string.Empty;

        public AntCarousel()
        {
            _timer = new DispatcherTimer();
            _timer.Tick += (_, _) => Move(1);
            Loaded += (_, _) =>
            {
                RebuildDots();
                ApplyDotPosition();
                if (AutoPlay) StartTimer();
            };
            Unloaded += (_, _) => _timer.Stop();
        }

        static AntCarousel()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(AntCarousel),
                new FrameworkPropertyMetadata(typeof(AntCarousel)));
        }

        public static readonly DependencyProperty SelectedIndexProperty = DependencyProperty.Register(
            nameof(SelectedIndex), typeof(int), typeof(AntCarousel),
            new FrameworkPropertyMetadata(0,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnSelectedIndexChanged, CoerceSelectedIndex));

        public static readonly DependencyProperty AutoPlayProperty = DependencyProperty.Register(
            nameof(AutoPlay), typeof(bool), typeof(AntCarousel), new PropertyMetadata(true, OnAutoPlayChanged));

        public static readonly DependencyProperty IntervalProperty = DependencyProperty.Register(
            nameof(Interval), typeof(int), typeof(AntCarousel), new PropertyMetadata(4000, OnIntervalChanged));

        public static readonly DependencyProperty ShowArrowsProperty = DependencyProperty.Register(
            nameof(ShowArrows), typeof(bool), typeof(AntCarousel), new PropertyMetadata(true));

        public static readonly DependencyProperty ShowDotsProperty = DependencyProperty.Register(
            nameof(ShowDots), typeof(bool), typeof(AntCarousel), new PropertyMetadata(true));

        public static readonly DependencyProperty ShowProgressProperty = DependencyProperty.Register(
            nameof(ShowProgress), typeof(bool), typeof(AntCarousel),
            new PropertyMetadata(false, (d, _) => ((AntCarousel)d).RebuildDots()));

        public static readonly DependencyProperty DotPositionProperty = DependencyProperty.Register(
            nameof(DotPosition), typeof(CarouselDotPosition), typeof(AntCarousel),
            new PropertyMetadata(CarouselDotPosition.Bottom, OnDotPositionChanged));

        public static readonly DependencyProperty IsInfiniteProperty = DependencyProperty.Register(
            nameof(IsInfinite), typeof(bool), typeof(AntCarousel), new PropertyMetadata(true));

        public static readonly DependencyProperty SpeedProperty = DependencyProperty.Register(
            nameof(Speed), typeof(int), typeof(AntCarousel), new PropertyMetadata(500));

        public new static readonly DependencyProperty EffectProperty = DependencyProperty.Register(
            nameof(Effect), typeof(CarouselEffect), typeof(AntCarousel), new PropertyMetadata(CarouselEffect.ScrollX));
        /// <summary>获取或设置 DotPosition。<para>English: Gets or sets the DotPosition value.</para></summary>
        public CarouselDotPosition DotPosition
        {
            get => (CarouselDotPosition)GetValue(DotPositionProperty);
            set => SetValue(DotPositionProperty, value);
        }

        /// <summary>是否循环播放（antd infinite），关闭后到端点停止。</summary>
        public bool IsInfinite
        {
            get => (bool)GetValue(IsInfiniteProperty);
            set => SetValue(IsInfiniteProperty, value);
        }

        /// <summary>切换动画时长（毫秒，antd speed）。</summary>
        public int Speed
        {
            get => (int)GetValue(SpeedProperty);
            set => SetValue(SpeedProperty, value);
        }

        /// <summary>切换效果：横向滑动 / 淡入淡出（antd effect）。</summary>
        public new CarouselEffect Effect
        {
            get => (CarouselEffect)GetValue(EffectProperty);
            set => SetValue(EffectProperty, value);
        }

        private static void OnDotPositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntCarousel)d).ApplyDotPosition();

        private static readonly DependencyPropertyKey CurrentItemPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(CurrentItem), typeof(object), typeof(AntCarousel), new PropertyMetadata(null));
        public static readonly DependencyProperty CurrentItemProperty = CurrentItemPropertyKey.DependencyProperty;
        /// <summary>选中项索引。<para>English: Gets or sets the SelectedIndex value.</para></summary>

        public int SelectedIndex
        {
            get => (int)GetValue(SelectedIndexProperty);
            set => SetValue(SelectedIndexProperty, value);
        }
        /// <summary>是否自动播放。<para>English: Gets or sets the AutoPlay value.</para></summary>

        public bool AutoPlay
        {
            get => (bool)GetValue(AutoPlayProperty);
            set => SetValue(AutoPlayProperty, value);
        }
        /// <summary>获取或设置 Interval。<para>English: Gets or sets the Interval value.</para></summary>

        public int Interval
        {
            get => (int)GetValue(IntervalProperty);
            set => SetValue(IntervalProperty, value);
        }
        /// <summary>获取或设置 ShowArrows。<para>English: Gets or sets the ShowArrows value.</para></summary>

        public bool ShowArrows
        {
            get => (bool)GetValue(ShowArrowsProperty);
            set => SetValue(ShowArrowsProperty, value);
        }
        /// <summary>是否显示指示点。<para>English: Gets or sets the ShowDots value.</para></summary>

        public bool ShowDots
        {
            get => (bool)GetValue(ShowDotsProperty);
            set => SetValue(ShowDotsProperty, value);
        }

        /// <summary>指示点是否显示当前页的自动轮播进度（随 Interval 线性推进）。</summary>
        public bool ShowProgress
        {
            get => (bool)GetValue(ShowProgressProperty);
            set => SetValue(ShowProgressProperty, value);
        }

        public object? CurrentItem => GetValue(CurrentItemProperty);

        private static object CoerceSelectedIndex(DependencyObject d, object value)
        {
            var carousel = (AntCarousel)d;
            var index = (int)value;
            var count = carousel.Items.Count;
            if (count == 0) return 0;
            return Math.Max(0, Math.Min(count - 1, index));
        }

        private static void OnSelectedIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var carousel = (AntCarousel)d;
            var index = (int)e.NewValue;
            carousel.SetValue(CurrentItemPropertyKey, index >= 0 && index < carousel.Items.Count ? carousel.Items[index] : null);
            carousel.SyncDots();
            carousel.AnimateContent();
            if (carousel.AutoPlay) carousel.StartTimer();
        }

        private static void OnAutoPlayChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var carousel = (AntCarousel)d;
            if ((bool)e.NewValue) carousel.StartTimer();
            else carousel._timer.Stop();
        }

        private static void OnIntervalChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var carousel = (AntCarousel)d;
            carousel._timer.Interval = TimeSpan.FromMilliseconds(Math.Max(500, (int)e.NewValue));
        }

        protected override void OnItemsChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            base.OnItemsChanged(e);
            CoerceValue(SelectedIndexProperty);
            RebuildDots();

            if (Items.Count > 0 && SelectedIndex >= 0 && SelectedIndex < Items.Count)
            {
                SetValue(CurrentItemPropertyKey, Items[SelectedIndex]);
            }

            if (Items.Count <= 1) _timer.Stop();
            else if (AutoPlay) StartTimer();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (Template.FindName("PART_Prev", this) is Button prev)
            {
                prev.Click -= OnPrevClick;
                prev.Click += OnPrevClick;
            }

            if (Template.FindName("PART_Next", this) is Button next)
            {
                next.Click -= OnNextClick;
                next.Click += OnNextClick;
            }

            _dots = Template.FindName("PART_Dots", this) as StackPanel;
            RebuildDots();
            ApplyDotPosition();

            if (CurrentItem == null && Items.Count > 0)
            {
                SetValue(CurrentItemPropertyKey, Items[Math.Clamp(SelectedIndex, 0, Items.Count - 1)]);
            }

            AnimateContent();
        }

        private void OnPrevClick(object sender, RoutedEventArgs e) => Move(-1);

        private void OnNextClick(object sender, RoutedEventArgs e) => Move(1);

        private void Move(int delta)
        {
            if (Items.Count <= 1) return;
            var next = SelectedIndex + delta;
            if (IsInfinite)
            {
                SelectedIndex = (next + Items.Count) % Items.Count;
            }
            else
            {
                if (next < 0 || next >= Items.Count) return;
                SelectedIndex = next;
            }
        }

        private void ApplyDotPosition()
        {
            if (Template == null) return;
            if (Template.FindName("PART_Dots", this) is not StackPanel dots) return;
            switch (DotPosition)
            {
                case CarouselDotPosition.Top:
                    dots.Orientation = Orientation.Horizontal;
                    dots.HorizontalAlignment = HorizontalAlignment.Center;
                    dots.VerticalAlignment = VerticalAlignment.Top;
                    dots.Margin = new Thickness(0, 12, 0, 0);
                    break;
                case CarouselDotPosition.Left:
                case CarouselDotPosition.Right:
                    dots.Orientation = Orientation.Vertical;
                    dots.HorizontalAlignment = DotPosition == CarouselDotPosition.Left
                        ? HorizontalAlignment.Left : HorizontalAlignment.Right;
                    dots.VerticalAlignment = VerticalAlignment.Center;
                    dots.Margin = DotPosition == CarouselDotPosition.Left
                        ? new Thickness(12, 0, 0, 0) : new Thickness(0, 0, 12, 0);
                    break;
                default:
                    dots.Orientation = Orientation.Horizontal;
                    dots.HorizontalAlignment = HorizontalAlignment.Center;
                    dots.VerticalAlignment = VerticalAlignment.Bottom;
                    dots.Margin = new Thickness(0, 0, 0, 12);
                    break;
            }
        }

        private void StartTimer()
        {
            if (Items.Count <= 1) return;
            _timer.Interval = TimeSpan.FromMilliseconds(Math.Max(500, Interval));
            _timer.Stop();
            _timer.Start();
        }

        protected override void OnMouseEnter(System.Windows.Input.MouseEventArgs e)
        {
            base.OnMouseEnter(e);
            _timer.Stop();
        }

        protected override void OnMouseLeave(System.Windows.Input.MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            if (AutoPlay) StartTimer();
        }

        private void RebuildDots()
        {
            if (_dots == null) return;

            _dots.Children.Clear();
            var styleKey = ShowProgress ? "AntCarouselProgressDotStyle" : "AntCarouselDotStyle";
            var style = TryFindResource(styleKey) as Style;
            _dotGroup = "AntCarouselDots_" + GetHashCode().ToString(CultureInfo.InvariantCulture);

            for (var i = 0; i < Items.Count; i++)
            {
                var dot = new RadioButton
                {
                    Style = style,
                    GroupName = _dotGroup,
                    Tag = i,
                    ToolTip = $"第 {i + 1} 张",
                    Margin = new Thickness(2, 0, 2, 0)
                };
                dot.Checked += OnDotChecked;
                _dots.Children.Add(dot);
            }

            SyncDots();
        }

        private void OnDotChecked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton { Tag: int index } && index != SelectedIndex)
            {
                SelectedIndex = index;
            }
        }

        private void SyncDots()
        {
            if (_dots == null) return;
            for (var i = 0; i < _dots.Children.Count; i++)
            {
                if (_dots.Children[i] is RadioButton dot)
                {
                    dot.IsChecked = i == SelectedIndex;
                }
            }

            if (ShowProgress) AnimateDotProgress();
        }

        /// <summary>进度点：当前项从 0 匀速长到满宽，时长与自动轮播间隔一致。</summary>
        private void AnimateDotProgress()
        {
            if (_dots == null) return;
            var duration = TimeSpan.FromMilliseconds(Math.Max(500, Interval));
            foreach (var child in _dots.Children)
            {
                if (child is not RadioButton dot) continue;
                dot.ApplyTemplate();
                if (dot.Template?.FindName("Dot", dot) is not FrameworkElement bar) continue;
                bar.BeginAnimation(FrameworkElement.WidthProperty, null);
                if (dot.IsChecked == true)
                {
                    bar.Width = 0;
                    bar.BeginAnimation(FrameworkElement.WidthProperty,
                        new DoubleAnimation(0, 24, duration) { FillBehavior = FillBehavior.HoldEnd });
                }
                else
                {
                    bar.Width = 16;
                }
            }
        }

        private void AnimateContent()
        {
            if (Template?.FindName("PART_Current", this) is not UIElement current) return;

            current.BeginAnimation(UIElement.OpacityProperty, null);
            if (current.RenderTransform is not TranslateTransform || current.RenderTransform.IsFrozen)
            {
                current.RenderTransform = new TranslateTransform();
            }
            if (current.RenderTransform is TranslateTransform translate)
            {
                translate.BeginAnimation(TranslateTransform.XProperty, null);
            }

            var ms = Math.Max(80, Speed);
            current.Opacity = 0;
            current.BeginAnimation(UIElement.OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(ms))
                {
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
                });

            if (Effect == CarouselEffect.ScrollX && current.RenderTransform is TranslateTransform tt)
            {
                tt.X = 24;
                tt.BeginAnimation(TranslateTransform.XProperty,
                    new DoubleAnimation(24, 0, TimeSpan.FromMilliseconds(ms))
                    {
                        EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
                    });
            }
        }
    }

    /// <summary>antd Watermark：在内容上平铺低透明度文字水印。<para>English: WPF implementation of the antd Watermark component.</para></summary>
    public class AntWatermark : ContentControl
    {
        private Border? _layer;

        static AntWatermark()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(AntWatermark),
                new FrameworkPropertyMetadata(typeof(AntWatermark)));
        }

        public static readonly DependencyProperty WatermarkTextProperty = DependencyProperty.Register(
            nameof(WatermarkText), typeof(string), typeof(AntWatermark),
            new PropertyMetadata("AntDesign", OnVisualChanged));

        public static readonly DependencyProperty WatermarkFontSizeProperty = DependencyProperty.Register(
            nameof(WatermarkFontSize), typeof(double), typeof(AntWatermark),
            new PropertyMetadata(14d, OnVisualChanged));

        public static readonly DependencyProperty WatermarkOpacityProperty = DependencyProperty.Register(
            nameof(WatermarkOpacity), typeof(double), typeof(AntWatermark),
            new PropertyMetadata(0.15d, OnVisualChanged));

        public static readonly DependencyProperty WatermarkRotateProperty = DependencyProperty.Register(
            nameof(WatermarkRotate), typeof(double), typeof(AntWatermark),
            new PropertyMetadata(-22d, OnVisualChanged));

        public static readonly DependencyProperty WatermarkGapProperty = DependencyProperty.Register(
            nameof(WatermarkGap), typeof(double), typeof(AntWatermark),
            new PropertyMetadata(80d, OnVisualChanged));

        public static readonly DependencyProperty WatermarkColorProperty = DependencyProperty.Register(
            nameof(WatermarkColor), typeof(Brush), typeof(AntWatermark),
            new PropertyMetadata(null, OnVisualChanged));
        /// <summary>水印文字。<para>English: Gets or sets the WatermarkText value.</para></summary>

        public string WatermarkText
        {
            get => (string)GetValue(WatermarkTextProperty);
            set => SetValue(WatermarkTextProperty, value);
        }
        /// <summary>水印字号。<para>English: Gets or sets the WatermarkFontSize value.</para></summary>

        public double WatermarkFontSize
        {
            get => (double)GetValue(WatermarkFontSizeProperty);
            set => SetValue(WatermarkFontSizeProperty, value);
        }
        /// <summary>水印透明度。<para>English: Gets or sets the WatermarkOpacity value.</para></summary>

        public double WatermarkOpacity
        {
            get => (double)GetValue(WatermarkOpacityProperty);
            set => SetValue(WatermarkOpacityProperty, value);
        }
        /// <summary>水印旋转角度。<para>English: Gets or sets the WatermarkRotate value.</para></summary>

        public double WatermarkRotate
        {
            get => (double)GetValue(WatermarkRotateProperty);
            set => SetValue(WatermarkRotateProperty, value);
        }
        /// <summary>水印间距。<para>English: Gets or sets the WatermarkGap value.</para></summary>

        public double WatermarkGap
        {
            get => (double)GetValue(WatermarkGapProperty);
            set => SetValue(WatermarkGapProperty, value);
        }

        /// <summary>水印文字颜色，留空用 Foreground（antd font.color）。</summary>
        public Brush? WatermarkColor
        {
            get => (Brush?)GetValue(WatermarkColorProperty);
            set => SetValue(WatermarkColorProperty, value);
        }

        private static void OnVisualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntWatermark)d).UpdateWatermark();

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _layer = GetTemplateChild("PART_Layer") as Border;
            UpdateWatermark();
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == FontFamilyProperty || e.Property == FontStyleProperty ||
                e.Property == FontWeightProperty || e.Property == FontStretchProperty ||
                e.Property == ForegroundProperty)
            {
                UpdateWatermark();
            }
        }

        private void UpdateWatermark()
        {
            if (_layer == null) return;

            if (string.IsNullOrWhiteSpace(WatermarkText))
            {
                _layer.Background = null;
                return;
            }

            var brush = WatermarkColor ?? Foreground ?? Brushes.Black;
            var pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            var typeface = new Typeface(FontFamily, FontStyle, FontWeight, FontStretch);
            var text = new FormattedText(
                WatermarkText,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                typeface,
                Math.Max(1, WatermarkFontSize),
                brush,
                pixelsPerDip);

            var gap = Math.Max(12, WatermarkGap);
            var angle = WatermarkRotate * Math.PI / 180;
            var rotatedWidth = Math.Abs(text.Width * Math.Cos(angle)) + Math.Abs(text.Height * Math.Sin(angle));
            var rotatedHeight = Math.Abs(text.Width * Math.Sin(angle)) + Math.Abs(text.Height * Math.Cos(angle));
            var tileWidth = rotatedWidth + gap;
            var tileHeight = rotatedHeight + gap / 2;

            var geometry = text.BuildGeometry(new Point(0, 0));
            var transform = new TransformGroup();
            transform.Children.Add(new RotateTransform(WatermarkRotate, tileWidth / 2, tileHeight / 2));
            transform.Children.Add(new TranslateTransform((tileWidth - text.Width) / 2, (tileHeight - text.Height) / 2));
            geometry.Transform = transform;

            var group = new DrawingGroup();
            using (var ctx = group.Open())
            {
                ctx.PushOpacity(Math.Clamp(WatermarkOpacity, 0, 1));
                ctx.DrawGeometry(brush, null, geometry);
                ctx.Pop();
            }

            _layer.Background = new DrawingBrush(group)
            {
                TileMode = TileMode.Tile,
                ViewportUnits = BrushMappingMode.Absolute,
                Viewport = new Rect(0, 0, tileWidth, tileHeight),
                Stretch = Stretch.None,
                ViewboxUnits = BrushMappingMode.Absolute,
                Viewbox = new Rect(0, 0, tileWidth, tileHeight)
            };
        }
    }
}
