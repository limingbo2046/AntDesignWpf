using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>antd Spin 的尺寸。</summary>
    public enum SpinSize
    {
        Small,
        Default,
        Large,
    }

    /// <summary>antd Spin：旋转指示 + 提示文案。<para>English: WPF implementation of the antd Spin component.</para></summary>
    public class AntSpin : Control
    {
        public static readonly DependencyProperty IsSpinningProperty = DependencyProperty.Register(
            nameof(IsSpinning), typeof(bool), typeof(AntSpin), new FrameworkPropertyMetadata(true, OnSpinStateChanged));
        public static readonly DependencyProperty TipProperty = DependencyProperty.Register(
            nameof(Tip), typeof(string), typeof(AntSpin), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty SpinSizeProperty = DependencyProperty.Register(
            nameof(SpinSize), typeof(SpinSize), typeof(AntSpin), new FrameworkPropertyMetadata(SpinSize.Default, OnSpinStateChanged));
        public static readonly DependencyProperty DelayProperty = DependencyProperty.Register(
            nameof(Delay), typeof(int), typeof(AntSpin), new FrameworkPropertyMetadata(0, OnSpinStateChanged));
        /// <summary>是否显示加载指示。<para>English: Gets or sets the IsSpinning value.</para></summary>

        public bool IsSpinning { get => (bool)GetValue(IsSpinningProperty); set => SetValue(IsSpinningProperty, value); }
        /// <summary>提示文案。<para>English: Gets or sets the Tip value.</para></summary>
        public string Tip { get => (string)GetValue(TipProperty); set => SetValue(TipProperty, value); }
        /// <summary>指示器尺寸：Small / Default / Large。</summary>
        public SpinSize SpinSize { get => (SpinSize)GetValue(SpinSizeProperty); set => SetValue(SpinSizeProperty, value); }
        /// <summary>延迟多少毫秒后才出现指示器（antd delay）。</summary>
        public int Delay { get => (int)GetValue(DelayProperty); set => SetValue(DelayProperty, value); }

        private DispatcherTimer? _delayTimer;

        private static void OnSpinStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntSpin)d).ApplyState();

        private void ApplyState()
        {
            if (GetTemplateChild("PART_Arc") is not FrameworkElement arc) return;
            var size = SpinSize switch
            {
                SpinSize.Small => 14.0,
                SpinSize.Large => 32.0,
                _ => 20.0,
            };
            arc.Width = size;
            arc.Height = size;
            if (string.IsNullOrEmpty(Tip))
            {
                Width = size;
                Height = size;
            }
            else
            {
                Width = double.NaN;
                Height = double.NaN;
                MinWidth = size;
            }

            _delayTimer?.Stop();
            if (!IsSpinning)
            {
                arc.Visibility = Visibility.Collapsed;
                return;
            }

            if (Delay > 0)
            {
                arc.Visibility = Visibility.Collapsed;
                _delayTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(Delay) };
                _delayTimer.Tick += (_, _) =>
                {
                    _delayTimer?.Stop();
                    arc.Visibility = Visibility.Visible;
                };
                _delayTimer.Start();
            }
            else
            {
                arc.Visibility = Visibility.Visible;
            }
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == TipProperty) ApplyState();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            if (GetTemplateChild("PART_Arc") is FrameworkElement arc)
            {
                var rotate = new RotateTransform();
                arc.RenderTransformOrigin = new Point(0.5, 0.5);
                arc.RenderTransform = rotate;
                var animation = new DoubleAnimation(0, 360, TimeSpan.FromSeconds(0.9))
                {
                    RepeatBehavior = RepeatBehavior.Forever
                };
                rotate.BeginAnimation(RotateTransform.AngleProperty, animation);
            }
            ApplyState();
        }
    }

    /// <summary>Skeleton 头像的形状。</summary>
    public enum SkeletonAvatarShape
    {
        Circle,
        Square,
    }

    /// <summary>antd Skeleton：骨架屏。<para>English: WPF implementation of the antd Skeleton component.</para></summary>
    public class AntSkeleton : Control
    {
        public static readonly DependencyProperty RowsProperty = DependencyProperty.Register(
            nameof(Rows), typeof(int), typeof(AntSkeleton), new FrameworkPropertyMetadata(3, FrameworkPropertyMetadataOptions.None, OnRebuild));
        public static readonly DependencyProperty ShowAvatarProperty = DependencyProperty.Register(
            nameof(ShowAvatar), typeof(bool), typeof(AntSkeleton), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.None, OnRebuild));
        public static readonly DependencyProperty ShowTitleProperty = DependencyProperty.Register(
            nameof(ShowTitle), typeof(bool), typeof(AntSkeleton), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.None, OnRebuild));
        public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
            nameof(IsActive), typeof(bool), typeof(AntSkeleton), new FrameworkPropertyMetadata(true));
        public static readonly DependencyProperty AvatarSizeProperty = DependencyProperty.Register(
            nameof(AvatarSize), typeof(double), typeof(AntSkeleton), new FrameworkPropertyMetadata(32d, FrameworkPropertyMetadataOptions.None, OnRebuild));
        public static readonly DependencyProperty AvatarShapeProperty = DependencyProperty.Register(
            nameof(AvatarShape), typeof(SkeletonAvatarShape), typeof(AntSkeleton), new FrameworkPropertyMetadata(SkeletonAvatarShape.Circle, FrameworkPropertyMetadataOptions.None, OnRebuild));
        public static readonly DependencyProperty TitleWidthProperty = DependencyProperty.Register(
            nameof(TitleWidth), typeof(double), typeof(AntSkeleton), new FrameworkPropertyMetadata(180d, FrameworkPropertyMetadataOptions.None, OnRebuild));
        public static readonly DependencyProperty RoundProperty = DependencyProperty.Register(
            nameof(Round), typeof(bool), typeof(AntSkeleton), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.None, OnRebuild));
        public static readonly DependencyProperty LoadingProperty = DependencyProperty.Register(
            nameof(Loading), typeof(bool), typeof(AntSkeleton), new FrameworkPropertyMetadata(true, OnRebuild));
        public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
            nameof(Content), typeof(object), typeof(AntSkeleton), new FrameworkPropertyMetadata(null, OnRebuild));
        /// <summary>段落行数。<para>English: Gets or sets the Rows value.</para></summary>

        public int Rows { get => (int)GetValue(RowsProperty); set => SetValue(RowsProperty, value); }
        /// <summary>获取或设置 ShowAvatar。<para>English: Gets or sets the ShowAvatar value.</para></summary>
        public bool ShowAvatar { get => (bool)GetValue(ShowAvatarProperty); set => SetValue(ShowAvatarProperty, value); }
        /// <summary>获取或设置 ShowTitle。<para>English: Gets or sets the ShowTitle value.</para></summary>
        public bool ShowTitle { get => (bool)GetValue(ShowTitleProperty); set => SetValue(ShowTitleProperty, value); }
        /// <summary>获取或设置 IsActive。<para>English: Gets or sets the IsActive value.</para></summary>
        public bool IsActive { get => (bool)GetValue(IsActiveProperty); set => SetValue(IsActiveProperty, value); }
        /// <summary>头像骨架边长（antd avatar.size）。</summary>
        public double AvatarSize { get => (double)GetValue(AvatarSizeProperty); set => SetValue(AvatarSizeProperty, value); }
        /// <summary>头像骨架形状：圆形 / 方形。</summary>
        public SkeletonAvatarShape AvatarShape { get => (SkeletonAvatarShape)GetValue(AvatarShapeProperty); set => SetValue(AvatarShapeProperty, value); }
        /// <summary>标题条宽度。</summary>
        public double TitleWidth { get => (double)GetValue(TitleWidthProperty); set => SetValue(TitleWidthProperty, value); }
        /// <summary>骨架条是否圆角胶囊。</summary>
        public bool Round { get => (bool)GetValue(RoundProperty); set => SetValue(RoundProperty, value); }
        /// <summary>false 时渲染真实内容（antd loading）。</summary>
        public bool Loading { get => (bool)GetValue(LoadingProperty); set => SetValue(LoadingProperty, value); }
        /// <summary>Loading=false 时展示的内容。</summary>
        public object? Content { get => GetValue(ContentProperty); set => SetValue(ContentProperty, value); }

        private StackPanel? _body;
        private ContentPresenter? _contentHost;
        private static void OnRebuild(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntSkeleton)d).Build();

        public AntSkeleton()
        {
            // 骨架条颜色取自主题资源，换主题后需要按新资源重建
            ThemeManager.ThemeChanged += (_, _) => Build();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _body = GetTemplateChild("PART_Body") as StackPanel;
            _contentHost = GetTemplateChild("PART_Content") as ContentPresenter;
            Build();
            if (IsActive && _body != null)
            {
                var animation = new DoubleAnimation(1, 0.45, TimeSpan.FromSeconds(0.9))
                {
                    AutoReverse = true,
                    RepeatBehavior = RepeatBehavior.Forever
                };
                _body.BeginAnimation(UIElement.OpacityProperty, animation);
            }
        }

        private void Build()
        {
            if (_contentHost != null)
            {
                _contentHost.Content = Content;
                _contentHost.Visibility = Loading ? Visibility.Collapsed : Visibility.Visible;
            }
            if (_body == null) return;
            _body.Visibility = Loading ? Visibility.Visible : Visibility.Collapsed;
            _body.Children.Clear();
            if (!Loading) return;

            Brush bar = (Brush)FindResource("AntFillSecondaryBrush");
            double radius = Round ? 999 : 4;

            if (ShowAvatar)
            {
                var size = Math.Max(8, AvatarSize);
                _body.Children.Add(new Border
                {
                    Width = size,
                    Height = size,
                    CornerRadius = new CornerRadius(AvatarShape == SkeletonAvatarShape.Circle ? size / 2 : 4),
                    Background = bar,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(0, 0, 0, 16)
                });
            }
            if (ShowTitle)
            {
                _body.Children.Add(new Border
                {
                    Height = 14,
                    Width = TitleWidth,
                    CornerRadius = new CornerRadius(Round ? 7 : 4),
                    Background = bar,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(0, 0, 0, 16)
                });
            }
            for (int i = 0; i < Rows; i++)
            {
                _body.Children.Add(new Border
                {
                    Height = 10,
                    Width = i == Rows - 1 && Rows > 2 ? 240 : 320,
                    CornerRadius = new CornerRadius(Round ? 5 : radius),
                    Background = bar,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(0, 0, 0, 12)
                });
            }
        }
    }

    /// <summary>antd Progress(type=circle)：圆环进度，OnRender 直接绘制。<para>English: WPF implementation of the antd Progress Ring component.</para></summary>
    public class AntProgressRing : Control
    {
        /// <summary>无障碍：进度环按 ProgressBar 语义暴露当前百分比。</summary>
        protected override System.Windows.Automation.Peers.AutomationPeer OnCreateAutomationPeer() =>
            new AntAutomationPeer(this);

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            nameof(Value), typeof(double), typeof(AntProgressRing),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register(
            nameof(StrokeThickness), typeof(double), typeof(AntProgressRing),
            new FrameworkPropertyMetadata(6.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty ShowTextProperty = DependencyProperty.Register(
            nameof(ShowText), typeof(bool), typeof(AntProgressRing),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>

        public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
        /// <summary>线宽。<para>English: Gets or sets the StrokeThickness value.</para></summary>
        public double StrokeThickness { get => (double)GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }
        /// <summary>是否显示文字。<para>English: Gets or sets the ShowText value.</para></summary>
        public bool ShowText { get => (bool)GetValue(ShowTextProperty); set => SetValue(ShowTextProperty, value); }

        public AntProgressRing()
        {
            MinWidth = 72;
            MinHeight = 72;
            FontSize = 18;
            FontWeight = FontWeights.SemiBold;
            // 轨道/主色/文字色来自主题资源，换主题后要重绘
            ThemeManager.ThemeChanged += (_, _) => InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            double size = Math.Min(ActualWidth, ActualHeight);
            double thickness = StrokeThickness;
            double radius = Math.Max(0, size / 2 - thickness / 2 - 1);
            var center = new Point(ActualWidth / 2, ActualHeight / 2);

            Brush track = (Brush)FindResource("AntFillSecondaryBrush");
            dc.DrawEllipse(null, new Pen(track, thickness), center, radius, radius);

            double clamped = Math.Max(0, Math.Min(100, Value));
            if (clamped > 0)
            {
                var brush = (Brush)FindResource("AntPrimaryBrush");
                dc.DrawGeometry(null, new Pen(brush, thickness) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round },
                    BuildArc(center, radius, clamped / 100.0));
            }

            if (ShowText)
            {
                var text = new FormattedText(
                    clamped.ToString("F0") + "%",
                    System.Globalization.CultureInfo.CurrentUICulture,
                    FlowDirection.LeftToRight,
                    new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
                    FontSize,
                    Foreground,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip);
                dc.DrawText(text, new Point(center.X - text.Width / 2, center.Y - text.Height / 2));
            }
        }

        private static Geometry BuildArc(Point center, double radius, double ratio)
        {
            double sweep = Math.Min(359.99, ratio * 360);
            double startAngle = -90.0;
            double endAngle = startAngle + sweep;
            Point start = new Point(center.X + radius * Math.Cos(startAngle * Math.PI / 180),
                                    center.Y + radius * Math.Sin(startAngle * Math.PI / 180));
            Point end = new Point(center.X + radius * Math.Cos(endAngle * Math.PI / 180),
                                  center.Y + radius * Math.Sin(endAngle * Math.PI / 180));

            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(start, false, false);
                ctx.ArcTo(end, new Size(radius, radius), 0, sweep > 180,
                    SweepDirection.Clockwise, true, false);
            }
            geometry.Freeze();
            return geometry;
        }
    }

    /// <summary>antd Progress 的形态。</summary>
    public enum AntProgressType
    {
        Line,
        Circle,
        Dashboard,
    }

    /// <summary>antd Progress 的状态（决定颜色与文案）。</summary>
    public enum AntProgressStatus
    {
        Normal,
        Active,
        Success,
        Exception,
    }

    /// <summary>进度条端点形状（antd strokeLinecap）。</summary>
    public enum AntProgressLineCap
    {
        Round,
        Butt,
        Square,
    }

    /// <summary>百分比文字的水平对齐（antd percentPosition.align）。</summary>
    public enum AntProgressInfoAlign
    {
        Start,
        Center,
        End,
    }

    /// <summary>百分比文字在进度条内部还是外部（antd percentPosition.type）。</summary>
    public enum AntProgressInfoType
    {
        Outer,
        Inner,
    }

    /// <summary>进度条尺寸（antd size 的 small / default）。</summary>
    public enum AntProgressSize
    {
        Default,
        Small,
    }

    /// <summary>仪表盘缺口位置（antd gapPosition）。</summary>
    public enum AntProgressGapPosition
    {
        Top,
        Bottom,
        Left,
        Right,
    }

    /// <summary>antd Progress：线形 / 圆环 / 仪表盘，支持分段、成功占比与状态色。<para>English: WPF implementation of the antd Progress component.</para></summary>
    public class AntProgress : FrameworkElement
    {
        /// <summary>无障碍：进度条按 ProgressBar 语义暴露当前百分比。</summary>
        protected override System.Windows.Automation.Peers.AutomationPeer OnCreateAutomationPeer() =>
            new AntAutomationPeer(this);

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            nameof(Value), typeof(double), typeof(AntProgress),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty TypeProperty = DependencyProperty.Register(
            nameof(Type), typeof(AntProgressType), typeof(AntProgress),
            new FrameworkPropertyMetadata(AntProgressType.Line, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty StatusProperty = DependencyProperty.Register(
            nameof(Status), typeof(AntProgressStatus), typeof(AntProgress),
            new FrameworkPropertyMetadata(AntProgressStatus.Normal, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty ShowInfoProperty = DependencyProperty.Register(
            nameof(ShowInfo), typeof(bool), typeof(AntProgress),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty StrokeWidthProperty = DependencyProperty.Register(
            nameof(StrokeWidth), typeof(double), typeof(AntProgress),
            new FrameworkPropertyMetadata(8.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty StrokeColorProperty = DependencyProperty.Register(
            nameof(StrokeColor), typeof(Brush), typeof(AntProgress),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty TrailColorProperty = DependencyProperty.Register(
            nameof(TrailColor), typeof(Brush), typeof(AntProgress),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty SuccessPercentProperty = DependencyProperty.Register(
            nameof(SuccessPercent), typeof(double), typeof(AntProgress),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty StepsProperty = DependencyProperty.Register(
            nameof(Steps), typeof(int), typeof(AntProgress),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty FormatProperty = DependencyProperty.Register(
            nameof(Format), typeof(string), typeof(AntProgress),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty LineCapProperty = DependencyProperty.Register(
            nameof(LineCap), typeof(AntProgressLineCap), typeof(AntProgress),
            new FrameworkPropertyMetadata(AntProgressLineCap.Round, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty InfoAlignProperty = DependencyProperty.Register(
            nameof(InfoAlign), typeof(AntProgressInfoAlign), typeof(AntProgress),
            new FrameworkPropertyMetadata(AntProgressInfoAlign.End, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty InfoTypeProperty = DependencyProperty.Register(
            nameof(InfoType), typeof(AntProgressInfoType), typeof(AntProgress),
            new FrameworkPropertyMetadata(AntProgressInfoType.Outer,
                FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));
        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size), typeof(AntProgressSize), typeof(AntProgress),
            new FrameworkPropertyMetadata(AntProgressSize.Default,
                FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));
        public static readonly DependencyProperty StepsGapProperty = DependencyProperty.Register(
            nameof(StepsGap), typeof(double), typeof(AntProgress),
            new FrameworkPropertyMetadata(2.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty GapDegreeProperty = DependencyProperty.Register(
            nameof(GapDegree), typeof(double), typeof(AntProgress),
            new FrameworkPropertyMetadata(75.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty GapPositionProperty = DependencyProperty.Register(
            nameof(GapPosition), typeof(AntProgressGapPosition), typeof(AntProgress),
            new FrameworkPropertyMetadata(AntProgressGapPosition.Bottom, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty SuccessStrokeColorProperty = DependencyProperty.Register(
            nameof(SuccessStrokeColor), typeof(Brush), typeof(AntProgress),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>

        public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
        /// <summary>类型。<para>English: Gets or sets the Type value.</para></summary>
        public AntProgressType Type { get => (AntProgressType)GetValue(TypeProperty); set => SetValue(TypeProperty, value); }
        /// <summary>状态。<para>English: Gets or sets the Status value.</para></summary>
        public AntProgressStatus Status { get => (AntProgressStatus)GetValue(StatusProperty); set => SetValue(StatusProperty, value); }
        /// <summary>获取或设置 ShowInfo。<para>English: Gets or sets the ShowInfo value.</para></summary>
        public bool ShowInfo { get => (bool)GetValue(ShowInfoProperty); set => SetValue(ShowInfoProperty, value); }
        /// <summary>线宽。<para>English: Gets or sets the StrokeWidth value.</para></summary>
        public double StrokeWidth { get => (double)GetValue(StrokeWidthProperty); set => SetValue(StrokeWidthProperty, value); }
        /// <summary>进度颜色。<para>English: Gets or sets the StrokeColor value.</para></summary>
        public Brush? StrokeColor { get => (Brush?)GetValue(StrokeColorProperty); set => SetValue(StrokeColorProperty, value); }
        /// <summary>轨道颜色。<para>English: Gets or sets the TrailColor value.</para></summary>
        public Brush? TrailColor { get => (Brush?)GetValue(TrailColorProperty); set => SetValue(TrailColorProperty, value); }
        /// <summary>获取或设置 SuccessPercent。<para>English: Gets or sets the SuccessPercent value.</para></summary>
        public double SuccessPercent { get => (double)GetValue(SuccessPercentProperty); set => SetValue(SuccessPercentProperty, value); }
        /// <summary>步骤集合。<para>English: Gets or sets the Steps value.</para></summary>
        public int Steps { get => (int)GetValue(StepsProperty); set => SetValue(StepsProperty, value); }
        /// <summary>文案模板，留空为「{值}%」，用 “{0}” 占位百分比数字。</summary>
        public string Format { get => (string)GetValue(FormatProperty); set => SetValue(FormatProperty, value); }
        /// <summary>端点形状，Butt / Square 为平口。</summary>
        public AntProgressLineCap LineCap { get => (AntProgressLineCap)GetValue(LineCapProperty); set => SetValue(LineCapProperty, value); }
        /// <summary>百分比文字水平对齐：Start / Center / End。</summary>
        public AntProgressInfoAlign InfoAlign { get => (AntProgressInfoAlign)GetValue(InfoAlignProperty); set => SetValue(InfoAlignProperty, value); }
        /// <summary>百分比文字在条外（Outer）或条内（Inner）。</summary>
        public AntProgressInfoType InfoType { get => (AntProgressInfoType)GetValue(InfoTypeProperty); set => SetValue(InfoTypeProperty, value); }
        /// <summary>Small 时线宽 6、文字 12。</summary>
        public AntProgressSize Size { get => (AntProgressSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
        /// <summary>分段间隔（像素），线形与圆环共用。</summary>
        public double StepsGap { get => (double)GetValue(StepsGapProperty); set => SetValue(StepsGapProperty, value); }
        /// <summary>仪表盘缺口角度，0~295。</summary>
        public double GapDegree { get => (double)GetValue(GapDegreeProperty); set => SetValue(GapDegreeProperty, value); }
        /// <summary>仪表盘缺口位置。</summary>
        public AntProgressGapPosition GapPosition { get => (AntProgressGapPosition)GetValue(GapPositionProperty); set => SetValue(GapPositionProperty, value); }
        /// <summary>成功分段的颜色，默认主题成功色。</summary>
        public Brush? SuccessStrokeColor { get => (Brush?)GetValue(SuccessStrokeColorProperty); set => SetValue(SuccessStrokeColorProperty, value); }

        public AntProgress()
        {
            MinHeight = 20;
            VerticalAlignment = VerticalAlignment.Center;
            // 轨道/状态色/文字色来自主题资源，换主题后要重绘
            ThemeManager.ThemeChanged += (_, _) => InvalidateVisual();
        }

        private Brush Accent()
        {
            if (StrokeColor != null) return StrokeColor;
            if (Status == AntProgressStatus.Exception) return (Brush)FindResource("AntErrorBrush");
            if (Status == AntProgressStatus.Success) return (Brush)FindResource("AntSuccessBrush");
            return (Brush)FindResource("AntPrimaryBrush");
        }

        private Brush SuccessBrush() => SuccessStrokeColor ?? (Brush)FindResource("AntSuccessBrush");

        /// <summary>条内数值落在填充色上时的文字色：深色填充用白字，浅色填充用深色字。</summary>
        private static Brush InnerTextBrush(Brush fill)
        {
            if (fill is not SolidColorBrush solid) return Brushes.White;
            var c = solid.Color;
            double luminance = (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) / 255;
            return luminance > 0.62 ? new SolidColorBrush(Color.FromRgb(0x1F, 0x1F, 0x1F)) : Brushes.White;
        }

        private Brush Trail() => TrailColor ?? (Brush)FindResource("AntFillSecondaryBrush");

        private double LineThickness() =>
            Math.Max(1, Size == AntProgressSize.Small ? Math.Min(6, StrokeWidth) : StrokeWidth);

        private double InfoFontSize() => Size == AntProgressSize.Small ? 12 : 14;

        private bool ShowStatusIcon => string.IsNullOrEmpty(Format)
            && (Status == AntProgressStatus.Success || Status == AntProgressStatus.Exception);

        private string Text(double percent)
        {
            string p = percent.ToString("0.#");
            if (!string.IsNullOrEmpty(Format))
            {
                double success = Math.Max(0, Math.Min(100, SuccessPercent));
                return Format.Replace("{0}", p).Replace("{1}", success.ToString("0.#"));
            }
            if (Status == AntProgressStatus.Success) return "\uE73E";
            if (Status == AntProgressStatus.Exception) return "\uE711";
            return p + "%";
        }

        private FormattedText BuildInfo(double percent, double fontSize, Brush brush)
        {
            var family = new FontFamily(ShowStatusIcon ? "Segoe MDL2 Assets" : "Segoe UI");
            return new FormattedText(Text(percent), CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                new Typeface(family, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
                fontSize, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            if (Type != AntProgressType.Line)
            {
                double side = double.IsInfinity(availableSize.Width) || double.IsInfinity(availableSize.Height)
                    ? 120
                    : Math.Min(availableSize.Width, availableSize.Height);
                return new Size(side, side);
            }

            double thickness = LineThickness();
            double height = Math.Max(20, thickness + 6);
            if (ShowInfo && InfoType == AntProgressInfoType.Outer && InfoAlign == AntProgressInfoAlign.Center)
            {
                height = thickness + 2 + BuildInfo(0, InfoFontSize(), Brushes.Black).Height + 2;
            }
            else if (ShowInfo && InfoType == AntProgressInfoType.Inner)
            {
                // 条内数值必须完整落在控件高度里，否则会被布局裁剪切掉字头字尾
                double infoHeight = BuildInfo(0, InfoFontSize(), Brushes.Black).Height;
                height = Math.Max(20, Math.Max(thickness, infoHeight) + 8);
            }
            double width = double.IsInfinity(availableSize.Width) ? 300 : availableSize.Width;
            return new Size(width, height);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double percent = Math.Max(0, Math.Min(100, Value));
            double success = Math.Max(0, Math.Min(100, SuccessPercent));
            var accent = Accent();
            var trail = Trail();

            if (Type == AntProgressType.Line)
            {
                DrawLine(dc, percent, success, accent, trail);
                return;
            }

            DrawLoop(dc, percent, success, accent, trail);
        }

        private void DrawBar(DrawingContext dc, Brush brush, Rect rect, double radius,
            double minX = double.NaN, double maxX = double.NaN)
        {
            if (rect.Width <= 0 || rect.Height <= 0) return;
            if (LineCap == AntProgressLineCap.Square)
            {
                double extend = rect.Height / 2;
                double left = double.IsNaN(minX) ? rect.X - extend : Math.Max(minX, rect.X - extend);
                double right = double.IsNaN(maxX) ? rect.Right + extend : Math.Min(maxX, rect.Right + extend);
                rect = new Rect(left, rect.Y, Math.Max(0, right - left), rect.Height);
            }
            if (LineCap == AntProgressLineCap.Round)
                dc.DrawRoundedRectangle(brush, null, rect, radius, radius);
            else
                dc.DrawRectangle(brush, null, rect);
        }

        private void DrawLine(DrawingContext dc, double percent, double success, Brush accent, Brush trail)
        {
            double thickness = LineThickness();
            double fontSize = InfoFontSize();
            bool bottomInfo = ShowInfo && InfoType == AntProgressInfoType.Outer
                && InfoAlign == AntProgressInfoAlign.Center;

            FormattedText? info = ShowInfo ? BuildInfo(percent, fontSize, Brushes.Black) : null;
            double infoWidth = info?.Width ?? 0;
            double infoHeight = info?.Height ?? 0;

            double barLeft = 0;
            double barWidth = Math.Max(0, ActualWidth);
            if (info != null && InfoType == AntProgressInfoType.Outer && !bottomInfo)
            {
                if (InfoAlign == AntProgressInfoAlign.Start)
                {
                    barLeft = infoWidth + 8;
                    barWidth = Math.Max(0, ActualWidth - barLeft);
                }
                else
                {
                    barWidth = Math.Max(0, ActualWidth - infoWidth - 8);
                }
            }

            double y = bottomInfo
                ? 0
                : Math.Max(0, (ActualHeight - thickness) / 2);
            var track = new Rect(barLeft, y, barWidth, thickness);
            DrawBar(dc, trail, track, LineCap == AntProgressLineCap.Round ? thickness / 2 : 0,
                barLeft, barLeft + barWidth);

            int steps = Math.Max(0, Steps);
            if (steps > 0)
            {
                double gap = Math.Max(0, StepsGap);
                double segWidth = Math.Max(1, (barWidth - (steps - 1) * gap) / steps);
                double filled = percent / 100.0 * steps;
                int onCount = (int)Math.Round(filled, MidpointRounding.AwayFromZero);
                int successCount = (int)Math.Round(success / 100.0 * steps, MidpointRounding.AwayFromZero);
                for (int i = 0; i < steps; i++)
                {
                    var seg = new Rect(barLeft + i * (segWidth + gap), y, segWidth, thickness);
                    Brush brush = i < onCount ? accent : i < successCount ? SuccessBrush() : trail;
                    DrawBar(dc, brush, seg, LineCap == AntProgressLineCap.Round ? Math.Min(2, thickness / 2) : 0);
                }
            }
            else
            {
                if (success > 0)
                {
                    var sr = new Rect(barLeft, y, barWidth * success / 100.0, thickness);
                    DrawBar(dc, SuccessBrush(), sr, LineCap == AntProgressLineCap.Round ? thickness / 2 : 0,
                        barLeft, barLeft + barWidth);
                }
                double start = Math.Min(percent, success);
                double span = Math.Max(0, percent - success);
                if (span > 0)
                {
                    var r = new Rect(barLeft + barWidth * start / 100.0, y, barWidth * span / 100.0, thickness);
                    DrawBar(dc, accent, r, LineCap == AntProgressLineCap.Round ? Math.Min(thickness / 2, r.Width / 2) : 0,
                        barLeft, barLeft + barWidth);
                }
            }

            if (info == null) return;

            Brush infoBrush = ShowStatusIcon ? accent : (Brush)FindResource("AntTextBrush");
            double x;
            double textY;
            if (bottomInfo)
            {
                x = barLeft + (barWidth - infoWidth) / 2;
                textY = thickness + 2;
            }
            else if (InfoType == AntProgressInfoType.Inner)
            {
                double padding = 8;
                x = InfoAlign == AntProgressInfoAlign.Start
                    ? barLeft + padding
                    : InfoAlign == AntProgressInfoAlign.Center
                        ? barLeft + (barWidth - infoWidth) / 2
                        : barLeft + barWidth - infoWidth - padding;
                textY = y + (thickness - infoHeight) / 2;
                double filledRight = barLeft + barWidth * percent / 100.0;
                bool onFilled = x + infoWidth / 2 <= filledRight + 2;
                // 数值落在填充色上时不能一律用白色：浅色进度条（如浅绿）白字几乎看不见，
                // 按填充色的亮度选深/浅文字，保证条内数值始终可读。
                infoBrush = onFilled ? InnerTextBrush(accent) : (Brush)FindResource("AntTextSecondaryBrush");
            }
            else
            {
                x = InfoAlign == AntProgressInfoAlign.Start ? 0 : barLeft + barWidth + 8;
                textY = Math.Max(0, (ActualHeight - infoHeight) / 2);
            }

            info = BuildInfo(percent, fontSize, infoBrush);
            dc.DrawText(info, new Point(x, textY));
        }

        private void DrawLoop(DrawingContext dc, double percent, double success, Brush accent, Brush trail)
        {
            double size = Math.Min(ActualWidth, ActualHeight);
            double thickness = Math.Max(3, Math.Min(size / 2, size * StrokeWidth / 100));
            double radius = Math.Max(0, size / 2 - thickness / 2 - 1);
            var center = new Point(ActualWidth / 2, ActualHeight / 2);
            bool dashboard = Type == AntProgressType.Dashboard;

            double gap = dashboard ? Math.Max(0, Math.Min(295, GapDegree)) : 0;
            double gapCenter = GetGapCenterAngle();
            double startAngle = gapCenter + gap / 2;
            double totalSweep = 360 - gap;
            var cap = LineCap == AntProgressLineCap.Round ? PenLineCap.Round : PenLineCap.Flat;

            int steps = Math.Max(0, Steps);
            if (steps > 0)
            {
                double gapAngle = radius > 0 ? Math.Max(0, StepsGap) / radius * 180 / Math.PI : 0;
                double segSweep = Math.Max(0.01, (totalSweep - (steps - 1) * gapAngle) / steps);
                double filled = percent / 100.0 * steps;
                int onCount = (int)Math.Round(filled, MidpointRounding.AwayFromZero);
                int successCount = (int)Math.Round(success / 100.0 * steps, MidpointRounding.AwayFromZero);
                for (int i = 0; i < steps; i++)
                {
                    if (segSweep >= 359.99)
                    {
                        dc.DrawEllipse(null, new Pen(trail, thickness), center, radius, radius);
                        continue;
                    }
                    Brush brush = i < onCount ? accent : i < successCount ? SuccessBrush() : trail;
                    DrawArc(dc, center, radius, thickness, brush,
                        startAngle + i * (segSweep + gapAngle), segSweep, cap);
                }
            }
            else
            {
                if (totalSweep >= 359.99)
                {
                    dc.DrawEllipse(null, new Pen(trail, thickness), center, radius, radius);
                }
                else
                {
                    DrawArc(dc, center, radius, thickness, trail, startAngle, totalSweep, cap);
                }

                if (success > 0)
                {
                    double sweep = totalSweep * success / 100.0;
                    if (sweep >= 359.99) dc.DrawEllipse(null, new Pen(SuccessBrush(), thickness), center, radius, radius);
                    else DrawArc(dc, center, radius, thickness, SuccessBrush(), startAngle, sweep, cap);
                }

                double from = Math.Min(percent, success);
                double span = Math.Max(0, percent - from);
                double accentSweep = totalSweep * span / 100.0;
                if (accentSweep >= 359.99)
                {
                    dc.DrawEllipse(null, new Pen(accent, thickness), center, radius, radius);
                }
                else if (accentSweep > 0.01)
                {
                    DrawArc(dc, center, radius, thickness, accent,
                        startAngle + totalSweep * from / 100.0, accentSweep, cap);
                }
            }

            if (!ShowInfo || size <= 20) return;
            double fontSize = Math.Max(12, size * 0.15 + 6);
            Brush textBrush = ShowStatusIcon ? accent : (Brush)FindResource("AntTextBrush");
            var text = BuildInfo(percent, fontSize, textBrush);
            double dy = dashboard ? size * 0.06 : 0;
            dc.DrawText(text, new Point(center.X - text.Width / 2, center.Y - text.Height / 2 + dy));
        }

        private double GetGapCenterAngle()
        {
            return GapPosition switch
            {
                AntProgressGapPosition.Top => -90,
                AntProgressGapPosition.Left => 180,
                AntProgressGapPosition.Right => 0,
                _ => 90,
            };
        }

        private static void DrawArc(DrawingContext dc, Point center, double radius, double thickness,
            Brush brush, double startAngle, double sweep, PenLineCap cap)
        {
            if (sweep <= 0.01) return;
            sweep = Math.Min(359.99, sweep);
            double endAngle = startAngle + sweep;
            Point start = new Point(center.X + radius * Math.Cos(startAngle * Math.PI / 180),
                                    center.Y + radius * Math.Sin(startAngle * Math.PI / 180));
            Point end = new Point(center.X + radius * Math.Cos(endAngle * Math.PI / 180),
                                  center.Y + radius * Math.Sin(endAngle * Math.PI / 180));
            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(start, false, false);
                ctx.ArcTo(end, new Size(radius, radius), 0, sweep > 180,
                    SweepDirection.Clockwise, true, false);
            }
            geometry.Freeze();
            dc.DrawGeometry(null, new Pen(brush, thickness) { StartLineCap = cap, EndLineCap = cap }, geometry);
        }
    }

    /// <summary>antd Modal 的尺寸。</summary>
    public enum ModalSize
    {
        Small,
        Default,
        Large,
    }

    /// <summary>antd Modal：遮罩 + 对话框，可内嵌在任意根 Grid 中。<para>English: WPF implementation of the antd Modal component.</para></summary>
    public class AntModal : ContentControl
    {
        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen), typeof(bool), typeof(AntModal),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnOpenChanged));
        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(AntModal), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty FooterProperty = DependencyProperty.Register(
            nameof(Footer), typeof(object), typeof(AntModal), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty ShowCloseProperty = DependencyProperty.Register(
            nameof(ShowClose), typeof(bool), typeof(AntModal), new FrameworkPropertyMetadata(true));
        public static readonly DependencyProperty CloseOnMaskClickProperty = DependencyProperty.Register(
            nameof(CloseOnMaskClick), typeof(bool), typeof(AntModal), new FrameworkPropertyMetadata(true));
        public static readonly DependencyProperty CloseOnEscProperty = DependencyProperty.Register(
            nameof(CloseOnEsc), typeof(bool), typeof(AntModal), new FrameworkPropertyMetadata(true));
        public static readonly DependencyProperty ShowMaskProperty = DependencyProperty.Register(
            nameof(ShowMask), typeof(bool), typeof(AntModal), new FrameworkPropertyMetadata(true));
        public static readonly DependencyProperty DialogWidthProperty = DependencyProperty.Register(
            nameof(DialogWidth), typeof(double), typeof(AntModal), new FrameworkPropertyMetadata(520.0));
        public static readonly DependencyProperty ModalSizeProperty = DependencyProperty.Register(
            nameof(ModalSize), typeof(ModalSize), typeof(AntModal),
            new FrameworkPropertyMetadata(ModalSize.Default, (d, e) =>
            {
                var modal = (AntModal)d;
                modal.DialogWidth = (ModalSize)e.NewValue switch
                {
                    ModalSize.Small => 400,
                    ModalSize.Large => 720,
                    _ => 520,
                };
            }));
        /// <summary>是否打开。<para>English: Gets or sets the IsOpen value.</para></summary>

        public bool IsOpen { get => (bool)GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>底部内容。<para>English: Gets or sets the Footer value.</para></summary>
        public object? Footer { get => GetValue(FooterProperty); set => SetValue(FooterProperty, value); }
        /// <summary>获取或设置 ShowClose。<para>English: Gets or sets the ShowClose value.</para></summary>
        public bool ShowClose { get => (bool)GetValue(ShowCloseProperty); set => SetValue(ShowCloseProperty, value); }
        /// <summary>获取或设置 CloseOnMaskClick。<para>English: Gets or sets the CloseOnMaskClick value.</para></summary>
        public bool CloseOnMaskClick { get => (bool)GetValue(CloseOnMaskClickProperty); set => SetValue(CloseOnMaskClickProperty, value); }
        /// <summary>Esc 是否关闭（antd keyboard）。</summary>
        public bool CloseOnEsc { get => (bool)GetValue(CloseOnEscProperty); set => SetValue(CloseOnEscProperty, value); }
        /// <summary>是否绘制遮罩（antd mask）。</summary>
        public bool ShowMask { get => (bool)GetValue(ShowMaskProperty); set => SetValue(ShowMaskProperty, value); }
        /// <summary>获取或设置 DialogWidth。<para>English: Gets or sets the DialogWidth value.</para></summary>
        public double DialogWidth { get => (double)GetValue(DialogWidthProperty); set => SetValue(DialogWidthProperty, value); }
        /// <summary>获取或设置 ModalSize。<para>English: Gets or sets the ModalSize value.</para></summary>
        public ModalSize ModalSize { get => (ModalSize)GetValue(ModalSizeProperty); set => SetValue(ModalSizeProperty, value); }

        private Window? _hookWindow;

        private static void OnOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var modal = (AntModal)d;
            if ((bool)e.NewValue) modal.AttachEsc();
            else modal.DetachEsc();
        }

        private void AttachEsc()
        {
            DetachEsc();
            var host = Window.GetWindow(this);
            if (host == null) return;
            _hookWindow = host;
            _hookWindow.PreviewKeyDown += OnHostKeyDown;
        }

        private void DetachEsc()
        {
            if (_hookWindow != null) _hookWindow.PreviewKeyDown -= OnHostKeyDown;
            _hookWindow = null;
        }

        private void OnHostKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (!IsOpen || !CloseOnEsc) return;
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                IsOpen = false;
                e.Handled = true;
            }
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _footerHost = GetTemplateChild("FooterHost") as FrameworkElement;
            UpdateFooter();
            if (GetTemplateChild("PART_Close") is Button close)
            {
                close.Click += (_, _) => IsOpen = false;
            }
            if (GetTemplateChild("PART_Mask") is FrameworkElement mask)
            {
                mask.MouseLeftButtonDown += (_, _) =>
                {
                    if (CloseOnMaskClick) IsOpen = false;
                };
            }
        }

        private FrameworkElement? _footerHost;

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == FooterProperty) UpdateFooter();
        }

        private void UpdateFooter()
        {
            if (_footerHost != null) _footerHost.Visibility = Footer == null ? Visibility.Collapsed : Visibility.Visible;
        }
    }

    /// <summary>抽屉出现方向。</summary>
    public enum DrawerPlacement
    {
        Left,
        Right,
        Top,
        Bottom,
    }

    /// <summary>antd Drawer 的尺寸。</summary>
    public enum DrawerSize
    {
        Small,
        Default,
        Large,
    }

    /// <summary>antd Drawer：从左右边缘滑出的遮罩抽屉。<para>English: WPF implementation of the antd Drawer component.</para></summary>
    public class AntDrawer : ContentControl
    {
        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen), typeof(bool), typeof(AntDrawer),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnOpenChanged));

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(AntDrawer), new FrameworkPropertyMetadata(string.Empty));

        public static readonly DependencyProperty FooterProperty = DependencyProperty.Register(
            nameof(Footer), typeof(object), typeof(AntDrawer), new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty DrawerWidthProperty = DependencyProperty.Register(
            nameof(DrawerWidth), typeof(double), typeof(AntDrawer), new FrameworkPropertyMetadata(378.0));

        public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
            nameof(Placement), typeof(DrawerPlacement), typeof(AntDrawer), new FrameworkPropertyMetadata(DrawerPlacement.Right));

        public static readonly DependencyProperty ShowCloseProperty = DependencyProperty.Register(
            nameof(ShowClose), typeof(bool), typeof(AntDrawer), new FrameworkPropertyMetadata(true));

        public static readonly DependencyProperty CloseOnMaskClickProperty = DependencyProperty.Register(
            nameof(CloseOnMaskClick), typeof(bool), typeof(AntDrawer), new FrameworkPropertyMetadata(true));

        public static readonly DependencyProperty CloseOnEscProperty = DependencyProperty.Register(
            nameof(CloseOnEsc), typeof(bool), typeof(AntDrawer), new FrameworkPropertyMetadata(true));

        public static readonly DependencyProperty ShowMaskProperty = DependencyProperty.Register(
            nameof(ShowMask), typeof(bool), typeof(AntDrawer), new FrameworkPropertyMetadata(true));

        public static readonly DependencyProperty ExtraProperty = DependencyProperty.Register(
            nameof(Extra), typeof(object), typeof(AntDrawer), new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty DrawerSizeProperty = DependencyProperty.Register(
            nameof(DrawerSize), typeof(DrawerSize), typeof(AntDrawer),
            new FrameworkPropertyMetadata(DrawerSize.Default, (d, e) =>
            {
                var drawer = (AntDrawer)d;
                drawer.DrawerWidth = (DrawerSize)e.NewValue switch
                {
                    DrawerSize.Small => 320,
                    DrawerSize.Large => 736,
                    _ => 378,
                };
            }));
        /// <summary>是否打开。<para>English: Gets or sets the IsOpen value.</para></summary>

        public bool IsOpen { get => (bool)GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>底部内容。<para>English: Gets or sets the Footer value.</para></summary>
        public object? Footer { get => GetValue(FooterProperty); set => SetValue(FooterProperty, value); }
        /// <summary>获取或设置 DrawerWidth。<para>English: Gets or sets the DrawerWidth value.</para></summary>
        public double DrawerWidth { get => (double)GetValue(DrawerWidthProperty); set => SetValue(DrawerWidthProperty, value); }
        /// <summary>弹出位置。<para>English: Gets or sets the Placement value.</para></summary>
        public DrawerPlacement Placement { get => (DrawerPlacement)GetValue(PlacementProperty); set => SetValue(PlacementProperty, value); }
        /// <summary>获取或设置 ShowClose。<para>English: Gets or sets the ShowClose value.</para></summary>
        public bool ShowClose { get => (bool)GetValue(ShowCloseProperty); set => SetValue(ShowCloseProperty, value); }
        /// <summary>获取或设置 CloseOnMaskClick。<para>English: Gets or sets the CloseOnMaskClick value.</para></summary>
        public bool CloseOnMaskClick { get => (bool)GetValue(CloseOnMaskClickProperty); set => SetValue(CloseOnMaskClickProperty, value); }
        /// <summary>Esc 是否关闭。</summary>
        public bool CloseOnEsc { get => (bool)GetValue(CloseOnEscProperty); set => SetValue(CloseOnEscProperty, value); }
        /// <summary>是否绘制遮罩。</summary>
        public bool ShowMask { get => (bool)GetValue(ShowMaskProperty); set => SetValue(ShowMaskProperty, value); }
        /// <summary>标题栏右侧额外内容。</summary>
        public object? Extra { get => GetValue(ExtraProperty); set => SetValue(ExtraProperty, value); }
        /// <summary>获取或设置 DrawerSize。<para>English: Gets or sets the DrawerSize value.</para></summary>
        public DrawerSize DrawerSize { get => (DrawerSize)GetValue(DrawerSizeProperty); set => SetValue(DrawerSizeProperty, value); }

        private Window? _hookWindow;

        private static void OnOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var drawer = (AntDrawer)d;
            if ((bool)e.NewValue) drawer.AttachEsc();
            else drawer.DetachEsc();
        }

        private void AttachEsc()
        {
            DetachEsc();
            var host = Window.GetWindow(this);
            if (host == null) return;
            _hookWindow = host;
            _hookWindow.PreviewKeyDown += OnHostKeyDown;
        }

        private void DetachEsc()
        {
            if (_hookWindow != null) _hookWindow.PreviewKeyDown -= OnHostKeyDown;
            _hookWindow = null;
        }

        private void OnHostKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (!IsOpen || !CloseOnEsc) return;
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                IsOpen = false;
                e.Handled = true;
            }
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _panel = GetTemplateChild("PART_Panel") as FrameworkElement;
            _footerHost = GetTemplateChild("FooterHost") as FrameworkElement;
            ApplyPlacement();
            UpdateFooter();
            if (GetTemplateChild("PART_Close") is Button close)
            {
                close.Click += (_, _) => IsOpen = false;
            }
            if (GetTemplateChild("PART_Mask") is FrameworkElement mask)
            {
                mask.MouseLeftButtonDown += (_, _) =>
                {
                    if (CloseOnMaskClick) IsOpen = false;
                };
            }
        }

        private FrameworkElement? _panel;
        private FrameworkElement? _footerHost;

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == PlacementProperty || e.Property == DrawerWidthProperty) ApplyPlacement();
            if (e.Property == FooterProperty) UpdateFooter();
        }

        private void UpdateFooter()
        {
            if (_footerHost != null) _footerHost.Visibility = Footer == null ? Visibility.Collapsed : Visibility.Visible;
        }

        private void ApplyPlacement()
        {
            if (_panel == null) return;
            var horizontal = Placement is DrawerPlacement.Left or DrawerPlacement.Right;
            if (horizontal)
            {
                _panel.Width = DrawerWidth;
                _panel.Height = double.NaN;
                _panel.HorizontalAlignment = Placement == DrawerPlacement.Left
                    ? HorizontalAlignment.Left
                    : HorizontalAlignment.Right;
                _panel.VerticalAlignment = VerticalAlignment.Stretch;
            }
            else
            {
                _panel.Width = double.NaN;
                _panel.Height = Math.Max(120, DrawerWidth * 0.8);
                _panel.HorizontalAlignment = HorizontalAlignment.Stretch;
                _panel.VerticalAlignment = Placement == DrawerPlacement.Top
                    ? VerticalAlignment.Top
                    : VerticalAlignment.Bottom;
            }
        }
    }
    /// <summary>antd message：命令式全局提示，支持堆叠、最大条数、自定义图标与关闭回调。</summary>
    public static class MessageService
    {
        private sealed class Entry
        {
            public Window Window = null!;
            public string? Key;
            public Action? OnClose;
        }

        private static readonly List<Entry> _items = new();
        private static double _top = 28;
        private static int _maxCount = 4;

        /// <summary>全局配置：距窗口顶部偏移、同时最多显示条数（antd message.config）。</summary>
        public static void Configure(double top = 28, int maxCount = 4)
        {
            _top = top;
            _maxCount = Math.Max(1, maxCount);
        }

        public static void Show(string message, AlertType type = AlertType.Info, double durationMs = 2600,
            string? icon = null, Action? onClose = null, string? key = null)
        {
            if (Application.Current == null) return;

            if (!string.IsNullOrEmpty(key))
            {
                var same = _items.FirstOrDefault(i => i.Key == key);
                if (same != null) Close(same);
            }
            while (_items.Count >= _maxCount) Close(_items[0]);

            var iconText = new TextBlock
            {
                Text = icon ?? type switch
                {
                    AlertType.Success => "✓",
                    AlertType.Warning => "!",
                    AlertType.Error => "✕",
                    _ => "i"
                },
                FontSize = 15,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = (Brush)(Application.Current.TryFindResource(
                    type == AlertType.Success ? "AntSuccessBrush" :
                    type == AlertType.Error ? "AntErrorBrush" :
                    type == AlertType.Warning ? "AntWarningBrush" : "AntPrimaryBrush") ?? Brushes.Black)
            };

            var text = new TextBlock
            {
                Text = message,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = (Brush)(Application.Current.TryFindResource("AntTextBrush") ?? Brushes.Black)
            };

            var stack = new StackPanel { Orientation = Orientation.Horizontal };
            stack.Children.Add(iconText);
            stack.Children.Add(text);

            var border = new Border
            {
                Background = (Brush)(Application.Current.TryFindResource("AntBgElevatedBrush") ?? Brushes.White),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(16, 11, 20, 11),
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    BlurRadius = 18,
                    ShadowDepth = 5,
                    Direction = 270,
                    Opacity = 0.16,
                    Color = Colors.Black
                },
                Child = stack
            };

            var entry = new Entry { Key = key, OnClose = onClose };
            var window = new Window
            {
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = Brushes.Transparent,
                ShowInTaskbar = false,
                ShowActivated = false,
                ResizeMode = ResizeMode.NoResize,
                SizeToContent = SizeToContent.WidthAndHeight,
                Topmost = true,
                Content = border
            };
            entry.Window = window;

            window.Loaded += (_, _) => PositionAll();
            window.Closed += (_, _) =>
            {
                if (_items.Remove(entry)) entry.OnClose?.Invoke();
                PositionAll();
            };
            _items.Add(entry);
            window.Show();
            PositionAll();

            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(durationMs) };
            timer.Tick += (_, _) =>
            {
                timer.Stop();
                if (window.IsVisible) window.Close();
            };
            timer.Start();
        }

        /// <summary>立即关闭所有提示。</summary>
        public static void CloseAll()
        {
            foreach (var item in _items.ToList()) Close(item);
        }

        private static void Close(Entry entry)
        {
            if (entry.Window.IsVisible) entry.Window.Close();
        }

        private static void PositionAll()
        {
            if (_items.Count == 0) return;
            var owner = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.IsActive && _items.All(i => i.Window != w)) ?? Application.Current.MainWindow;
            double left;
            double top;
            if (owner != null && owner.IsVisible)
            {
                left = owner.Left + (owner.ActualWidth - 0) / 2;
                top = owner.Top + _top;
            }
            else
            {
                left = SystemParameters.WorkArea.Left + SystemParameters.WorkArea.Width / 2;
                top = SystemParameters.WorkArea.Top + _top;
            }

            foreach (var item in _items)
            {
                item.Window.UpdateLayout();
                var width = item.Window.ActualWidth > 0 ? item.Window.ActualWidth : 220;
                item.Window.Left = left - width / 2;
                item.Window.Top = top;
                top += (item.Window.ActualHeight > 0 ? item.Window.ActualHeight : 44) + 10;
            }
        }
    }

    /// <summary>antd notification 的弹出位置。</summary>
    public enum NotificationPlacement
    {
        TopRight,
        TopLeft,
        BottomRight,
        BottomLeft,
    }

    /// <summary>antd notification：角落通知卡片，支持图标、操作按钮、手动关闭与堆叠。</summary>
    public static class NotificationService
    {
        private static readonly List<Window> _windows = new();
        private static NotificationPlacement _placement = NotificationPlacement.TopRight;
        private static double _offset = 24;
        private static int _maxCount = 4;

        /// <summary>全局配置：位置与边距、最多同时显示条数（antd notification.config）。</summary>
        public static void Configure(NotificationPlacement placement = NotificationPlacement.TopRight,
            double offset = 24, int maxCount = 4)
        {
            _placement = placement;
            _offset = offset;
            _maxCount = Math.Max(1, maxCount);
        }

        /// <summary>关闭当前所有通知。</summary>
        public static void CloseAll()
        {
            foreach (var window in _windows.ToList())
            {
                if (window.IsVisible) window.Close();
            }
        }

        public static void Show(string title, string description, AlertType type = AlertType.Info,
            double durationMs = 4200, string? actionText = null, Action? action = null, bool closable = true,
            string? icon = null, Action? onClose = null)
        {
            if (Application.Current == null) return;
            while (_windows.Count >= _maxCount)
            {
                var first = _windows[0];
                if (first.IsVisible) first.Close();
                else _windows.Remove(first);
            }

            var accent = (Brush)(Application.Current.TryFindResource(
                type == AlertType.Success ? "AntSuccessBrush" :
                type == AlertType.Error ? "AntErrorBrush" :
                type == AlertType.Warning ? "AntWarningBrush" : "AntPrimaryBrush") ?? Brushes.Black);

            string iconName = icon ?? (type == AlertType.Success ? "CheckCircleFilled" :
                type == AlertType.Error ? "CloseCircleFilled" :
                type == AlertType.Warning ? "ExclamationCircleFilled" : "InfoCircleFilled");

            var iconView = new AntIcon
            {
                Icon = iconName,
                FontSize = 22,
                Width = 22,
                Height = 22,
                Foreground = accent,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 1, 12, 0)
            };

            var titleText = new TextBlock
            {
                Text = title,
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                Foreground = (Brush)(Application.Current.TryFindResource("AntTextHeadingBrush") ?? Brushes.Black)
            };
            var descText = new TextBlock
            {
                Text = description,
                Margin = new Thickness(0, 6, 0, 0),
                TextWrapping = TextWrapping.Wrap,
                Foreground = (Brush)(Application.Current.TryFindResource("AntTextSecondaryBrush") ?? Brushes.Gray)
            };

            var body = new StackPanel();
            body.Children.Add(titleText);
            body.Children.Add(descText);

            var cardContent = new Grid();
            cardContent.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            cardContent.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cardContent.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            cardContent.Children.Add(iconView);
            Grid.SetColumn(body, 1);
            cardContent.Children.Add(body);

            Window? window = null;
            if (actionText != null)
            {
                var link = new Button
                {
                    Content = actionText,
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Foreground = accent,
                    Padding = new Thickness(0),
                    Margin = new Thickness(0, 10, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Cursor = System.Windows.Input.Cursors.Hand
                };
                link.Click += (_, _) =>
                {
                    action?.Invoke();
                    window?.Close();
                };
                body.Children.Add(link);
            }

            if (closable)
            {
                var close = new Button
                {
                    Content = new AntIcon { Icon = "CloseOutlined", FontSize = 12, Foreground = (Brush)(Application.Current.TryFindResource("AntTextTertiaryBrush") ?? Brushes.Gray) },
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Padding = new Thickness(4),
                    Width = 24,
                    Height = 24,
                    VerticalAlignment = VerticalAlignment.Top
                };
                close.Click += (_, _) => window?.Close();
                Grid.SetColumn(close, 2);
                cardContent.Children.Add(close);
            }

            var card = new Border
            {
                Background = (Brush)(Application.Current.TryFindResource("AntBgElevatedBrush") ?? Brushes.White),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(20, 16, 16, 16),
                Margin = new Thickness(0, 0, 0, 12),
                BorderThickness = new Thickness(4, 0, 0, 0),
                BorderBrush = accent,
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    BlurRadius = 20,
                    ShadowDepth = 6,
                    Direction = 270,
                    Opacity = 0.18,
                    Color = Colors.Black
                },
                Child = cardContent
            };

            window = new Window
            {
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = Brushes.Transparent,
                ShowInTaskbar = false,
                ShowActivated = false,
                ResizeMode = ResizeMode.NoResize,
                SizeToContent = SizeToContent.WidthAndHeight,
                Width = 360,
                Topmost = true,
                Content = card
            };

            window.Loaded += (_, _) => PositionAll();
            window.Closed += (_, _) =>
            {
                _windows.Remove(window!);
                onClose?.Invoke();
                PositionAll();
            };
            _windows.Add(window);
            window.Show();
            PositionAll();

            if (durationMs > 0)
            {
                var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(durationMs) };
                timer.Tick += (_, _) =>
                {
                    timer.Stop();
                    if (window!.IsVisible) window.Close();
                };
                timer.Start();
            }
        }

        private static void PositionAll()
        {
            var owner = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.IsActive && !_windows.Contains(w)) ?? Application.Current.MainWindow;

            double rightEdge;
            double leftEdge;
            double top;
            double bottom;
            if (owner != null && owner.IsVisible)
            {
                rightEdge = owner.Left + owner.ActualWidth;
                leftEdge = owner.Left;
                top = owner.Top + _offset;
                bottom = owner.Top + owner.ActualHeight - _offset;
            }
            else
            {
                rightEdge = SystemParameters.WorkArea.Right;
                leftEdge = SystemParameters.WorkArea.Left;
                top = SystemParameters.WorkArea.Top + _offset;
                bottom = SystemParameters.WorkArea.Bottom - _offset;
            }

            var alignRight = _placement == NotificationPlacement.TopRight || _placement == NotificationPlacement.BottomRight;
            var fromBottom = _placement == NotificationPlacement.BottomRight || _placement == NotificationPlacement.BottomLeft;

            foreach (Window window in _windows)
            {
                window.UpdateLayout();
                var width = window.ActualWidth > 0 ? window.ActualWidth : 360;
                var height = window.ActualHeight > 0 ? window.ActualHeight : 120;
                window.Left = alignRight ? rightEdge - width - 24 : leftEdge + 24;
                if (fromBottom)
                {
                    window.Top = bottom - height;
                    bottom -= height + 12;
                }
                else
                {
                    window.Top = top;
                    top += height + 12;
                }
            }
        }
    }
    /// <summary>点击触发器后在浮层里二次确认，对齐 antd Popconfirm。<para>English: WPF implementation of the antd Popconfirm component.</para></summary>
    public class AntPopconfirm : ContentControl
    {
        private FrameworkElement? _trigger;
        private Popup? _popup;

        static AntPopconfirm()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(AntPopconfirm),
                new FrameworkPropertyMetadata(typeof(AntPopconfirm)));
        }

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(AntPopconfirm),
            new PropertyMetadata("确认执行此操作？"));

        public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(
            nameof(Description), typeof(string), typeof(AntPopconfirm),
            new PropertyMetadata("操作提交后将立即生效，且不可撤销。"));

        public static readonly DependencyProperty OkTextProperty = DependencyProperty.Register(
            nameof(OkText), typeof(string), typeof(AntPopconfirm), new PropertyMetadata("确定"));

        public static readonly DependencyProperty CancelTextProperty = DependencyProperty.Register(
            nameof(CancelText), typeof(string), typeof(AntPopconfirm), new PropertyMetadata("取消"));

        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen), typeof(bool), typeof(AntPopconfirm),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
            nameof(Placement), typeof(PlacementMode), typeof(AntPopconfirm),
            new PropertyMetadata(PlacementMode.Bottom));

        public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
            nameof(Icon), typeof(string), typeof(AntPopconfirm),
            new PropertyMetadata("ExclamationCircleOutlined"));

        public static readonly DependencyProperty ShowCancelProperty = DependencyProperty.Register(
            nameof(ShowCancel), typeof(bool), typeof(AntPopconfirm), new PropertyMetadata(true));

        public static readonly DependencyProperty OkDangerProperty = DependencyProperty.Register(
            nameof(OkDanger), typeof(bool), typeof(AntPopconfirm), new PropertyMetadata(false));
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>

        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>描述文字。<para>English: Gets or sets the Description value.</para></summary>
        public string Description { get => (string)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }
        /// <summary>获取或设置 OkText。<para>English: Gets or sets the OkText value.</para></summary>
        public string OkText { get => (string)GetValue(OkTextProperty); set => SetValue(OkTextProperty, value); }
        /// <summary>获取或设置 CancelText。<para>English: Gets or sets the CancelText value.</para></summary>
        public string CancelText { get => (string)GetValue(CancelTextProperty); set => SetValue(CancelTextProperty, value); }
        /// <summary>是否打开。<para>English: Gets or sets the IsOpen value.</para></summary>
        public bool IsOpen { get => (bool)GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
        /// <summary>弹出位置。<para>English: Gets or sets the Placement value.</para></summary>
        public PlacementMode Placement { get => (PlacementMode)GetValue(PlacementProperty); set => SetValue(PlacementProperty, value); }
        /// <summary>确认图标名（antd icon）。</summary>
        public string Icon { get => (string)GetValue(IconProperty); set => SetValue(IconProperty, value); }
        /// <summary>是否显示取消按钮。</summary>
        public bool ShowCancel { get => (bool)GetValue(ShowCancelProperty); set => SetValue(ShowCancelProperty, value); }
        /// <summary>确定按钮是否危险色。</summary>
        public bool OkDanger { get => (bool)GetValue(OkDangerProperty); set => SetValue(OkDangerProperty, value); }

        public event EventHandler? Confirmed;
        public event EventHandler? Canceled;

        public AntPopconfirm()
        {
            // 弹层是独立的顶层窗口：宿主窗口失焦、页面被隐藏或控件卸载时必须主动收起，
            // 否则确认框会脱离触发器一直浮在桌面上，切到别的应用也还在。
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            IsVisibleChanged += OnIsVisibleChanged;
        }

        private Window? _ownerWindow;

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            IsOpen = false;
            _ownerWindow = Window.GetWindow(this);
            AttachOwnerHook();
            if (_ownerWindow != null)
            {
                _ownerWindow.Deactivated -= OnOwnerDeactivated;
                _ownerWindow.Deactivated += OnOwnerDeactivated;
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            IsOpen = false;
            DetachOwnerHook();
            if (_ownerWindow != null)
            {
                _ownerWindow.Deactivated -= OnOwnerDeactivated;
                _ownerWindow = null;
            }
        }

        private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            // 切到别页时页面只是 Collapsed，不会触发 Unloaded，这里一并收起
            if (e.NewValue is false) IsOpen = false;
        }

        private void OnOwnerDeactivated(object? sender, EventArgs e) => IsOpen = false;

        private System.Windows.Interop.HwndSource? _ownerSource;

        /// <summary>
        /// 监听宿主窗口的 WM_ACTIVATEAPP(0)：用户切到别的应用时 WPF 的 Deactivated 不一定派发
        /// （最小化、被其他进程抢焦点等场景尤其明显），这里直接从窗口消息层面兜底收起浮层。
        /// </summary>
        private void AttachOwnerHook()
        {
            if (_ownerSource != null || _ownerWindow == null) return;
            var handle = new System.Windows.Interop.WindowInteropHelper(_ownerWindow).Handle;
            if (handle == IntPtr.Zero) return;
            _ownerSource = System.Windows.Interop.HwndSource.FromHwnd(handle);
            _ownerSource?.AddHook(OwnerMessageHook);
        }

        private void DetachOwnerHook()
        {
            _ownerSource?.RemoveHook(OwnerMessageHook);
            _ownerSource = null;
        }

        private IntPtr OwnerMessageHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            const int WM_ACTIVATEAPP = 0x001C;
            if (msg == WM_ACTIVATEAPP && wParam == IntPtr.Zero && IsOpen) IsOpen = false;
            return IntPtr.Zero;
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_trigger != null) _trigger.PreviewMouseLeftButtonUp -= OnTriggerClick;
            if (_popup != null) _popup.Closed -= OnPopupClosed;

            _trigger = GetTemplateChild("PART_Trigger") as FrameworkElement;
            _popup = GetTemplateChild("PART_Popup") as Popup;

            if (_trigger != null) _trigger.PreviewMouseLeftButtonUp += OnTriggerClick;
            if (_popup != null) _popup.Closed += OnPopupClosed;

            if (GetTemplateChild("PART_Ok") is Button ok) ok.Click += OnOk;
            if (GetTemplateChild("PART_Cancel") is Button cancel) cancel.Click += OnCancel;
        }

        private DateTime _suppressToggleUntil = DateTime.MinValue;

        private void OnTriggerClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            e.Handled = true;

            // StaysOpen=False 时，鼠标按在触发器上会先把浮层关掉，紧跟着的这一次抬起
            // 又把 IsOpen 翻回 true —— 于是点触发器永远关不掉。这里吃掉这次抬起。
            if (DateTime.UtcNow < _suppressToggleUntil) return;

            IsOpen = !IsOpen;
        }

        private void OnPopupClosed(object? sender, EventArgs e)
        {
            _suppressToggleUntil = DateTime.UtcNow.AddMilliseconds(250);
            if (IsOpen) IsOpen = false;
        }

        private void OnOk(object sender, RoutedEventArgs e)
        {
            IsOpen = false;
            Confirmed?.Invoke(this, EventArgs.Empty);
        }

        private void OnCancel(object sender, RoutedEventArgs e)
        {
            IsOpen = false;
            Canceled?.Invoke(this, EventArgs.Empty);
        }
    }
}

