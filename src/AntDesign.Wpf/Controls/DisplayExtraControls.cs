using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>Tooltip 相对目标的位置，对应 antd 的 12 向 placement。</summary>
    public enum AntTooltipPlacement
    {
        Top,
        TopLeft,
        TopRight,
        Bottom,
        BottomLeft,
        BottomRight,
        Left,
        LeftTop,
        LeftBottom,
        Right,
        RightTop,
        RightBottom,
    }

    /// <summary>文字提示：悬停显示标题气泡<para>English: WPF implementation of the antd Tooltip component.</para></summary>
    [ContentProperty(nameof(Content))]
    public class AntTooltip : ContentControl
    {
        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(object), typeof(AntTooltip), new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
            nameof(Placement), typeof(AntTooltipPlacement), typeof(AntTooltip),
            new FrameworkPropertyMetadata(AntTooltipPlacement.Top, (d, _) => ((AntTooltip)d).UpdatePlacement()));

        public static readonly DependencyProperty DelayProperty = DependencyProperty.Register(
            nameof(Delay), typeof(int), typeof(AntTooltip), new FrameworkPropertyMetadata(100));

        public static readonly DependencyProperty MouseLeaveDelayProperty = DependencyProperty.Register(
            nameof(MouseLeaveDelay), typeof(double), typeof(AntTooltip), new FrameworkPropertyMetadata(0d));

        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen), typeof(bool), typeof(AntTooltip), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty ShowArrowProperty = DependencyProperty.Register(
            nameof(ShowArrow), typeof(bool), typeof(AntTooltip), new FrameworkPropertyMetadata(true));

        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            nameof(Color), typeof(Brush), typeof(AntTooltip), new FrameworkPropertyMetadata(null));
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>

        public object? Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>弹出位置。<para>English: Gets or sets the Placement value.</para></summary>
        public AntTooltipPlacement Placement { get => (AntTooltipPlacement)GetValue(PlacementProperty); set => SetValue(PlacementProperty, value); }
        /// <summary>延迟（毫秒）。<para>English: Gets or sets the Delay value.</para></summary>
        public int Delay { get => (int)GetValue(DelayProperty); set => SetValue(DelayProperty, value); }
        /// <summary>移出后延迟多久隐藏（antd mouseLeaveDelay，毫秒）。</summary>
        public double MouseLeaveDelay { get => (double)GetValue(MouseLeaveDelayProperty); set => SetValue(MouseLeaveDelayProperty, value); }
        /// <summary>是否打开。<para>English: Gets or sets the IsOpen value.</para></summary>
        public bool IsOpen { get => (bool)GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
        /// <summary>是否显示箭头。<para>English: Gets or sets the ShowArrow value.</para></summary>
        public bool ShowArrow { get => (bool)GetValue(ShowArrowProperty); set => SetValue(ShowArrowProperty, value); }
        /// <summary>自定义气泡底色（antd color）。</summary>
        public Brush? Color { get => (Brush?)GetValue(ColorProperty); set => SetValue(ColorProperty, value); }

        private Popup? _popup;
        private Border? _bubble;
        private Path? _arrow;
        private DispatcherTimer? _timer;

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == ColorProperty) ApplyColor();
        }

        private void ApplyColor()
        {
            if (Color is not Brush brush) return;
            _bubble?.SetCurrentValue(Border.BackgroundProperty, brush);
            _arrow?.SetCurrentValue(Path.FillProperty, brush);
        }

        public AntTooltip()
        {
            IsEnabledChanged += (_, _) => { if (!IsEnabled) IsOpen = false; };
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            if (this is FrameworkElement element)
            {
                element.MouseEnter -= OnMouseEnterCore;
                element.MouseLeave -= OnMouseLeaveCore;
                element.MouseEnter += OnMouseEnterCore;
                element.MouseLeave += OnMouseLeaveCore;
            }

            _popup = GetTemplateChild("PART_Popup") as Popup;
            _bubble = GetTemplateChild("PART_Bubble") as Border;
            _arrow = GetTemplateChild("TipArrow") as Path;
            ApplyColor();
            UpdatePlacement();
        }

        private void OnMouseEnterCore(object sender, MouseEventArgs e)
        {
            if (!IsEnabled) return;
            if (Delay <= 0)
            {
                IsOpen = true;
                return;
            }

            _timer?.Stop();
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(Delay) };
            _timer.Tick += (_, _) =>
            {
                _timer!.Stop();
                IsOpen = true;
            };
            _timer.Start();
        }

        private void OnMouseLeaveCore(object sender, MouseEventArgs e)
        {
            _timer?.Stop();
            if (MouseLeaveDelay <= 0)
            {
                IsOpen = false;
                return;
            }
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(Math.Max(0, MouseLeaveDelay) * 1000) };
            _timer.Tick += (_, _) =>
            {
                _timer!.Stop();
                IsOpen = false;
            };
            _timer.Start();
        }

        private void UpdatePlacement()
        {
            if (_popup == null) return;
            _popup.Placement = Placement switch
            {
                AntTooltipPlacement.Bottom or AntTooltipPlacement.BottomLeft or AntTooltipPlacement.BottomRight => PlacementMode.Bottom,
                AntTooltipPlacement.Left or AntTooltipPlacement.LeftTop or AntTooltipPlacement.LeftBottom => PlacementMode.Left,
                AntTooltipPlacement.Right or AntTooltipPlacement.RightTop or AntTooltipPlacement.RightBottom => PlacementMode.Right,
                _ => PlacementMode.Top
            };

            var gap = ShowArrow ? 6 : 4;
            _popup.HorizontalOffset = Placement switch
            {
                AntTooltipPlacement.Right => gap,
                AntTooltipPlacement.Left => -gap,
                _ => 0
            };
            _popup.VerticalOffset = Placement switch
            {
                AntTooltipPlacement.Top => -gap,
                AntTooltipPlacement.Bottom => gap,
                _ => 0
            };
        }
    }

    /// <summary>antd Image：带遮罩与预览（缩放 / 旋转 / 还原 / 关闭）。<para>English: WPF implementation of the antd Image component.</para></summary>
    public class AntImage : Control
    {
        public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
            nameof(Source), typeof(ImageSource), typeof(AntImage), new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty StretchProperty = DependencyProperty.Register(
            nameof(Stretch), typeof(Stretch), typeof(AntImage), new FrameworkPropertyMetadata(Stretch.Uniform));

        public static readonly DependencyProperty PreviewProperty = DependencyProperty.Register(
            nameof(Preview), typeof(bool), typeof(AntImage), new FrameworkPropertyMetadata(true));

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            nameof(CornerRadius), typeof(CornerRadius), typeof(AntImage), new FrameworkPropertyMetadata(new CornerRadius(6)));

        public static readonly DependencyProperty AltProperty = DependencyProperty.Register(
            nameof(Alt), typeof(string), typeof(AntImage), new FrameworkPropertyMetadata(string.Empty));

        public static readonly DependencyProperty FallbackProperty = DependencyProperty.Register(
            nameof(Fallback), typeof(ImageSource), typeof(AntImage), new FrameworkPropertyMetadata(null, OnSourceChanged));

        public static readonly DependencyProperty PreviewVisibleProperty = DependencyProperty.Register(
            nameof(PreviewVisible), typeof(bool), typeof(AntImage),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPreviewVisibleChanged));

        public static readonly DependencyProperty PreviewMaskProperty = DependencyProperty.Register(
            nameof(PreviewMask), typeof(object), typeof(AntImage), new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty IsLoadingProperty = DependencyProperty.Register(
            nameof(IsLoading), typeof(bool), typeof(AntImage), new FrameworkPropertyMetadata(false));
        /// <summary>图片源。<para>English: Gets or sets the Source value.</para></summary>

        public ImageSource? Source { get => (ImageSource?)GetValue(SourceProperty); set => SetValue(SourceProperty, value); }
        /// <summary>拉伸方式。<para>English: Gets or sets the Stretch value.</para></summary>
        public Stretch Stretch { get => (Stretch)GetValue(StretchProperty); set => SetValue(StretchProperty, value); }
        /// <summary>是否支持预览。<para>English: Gets or sets the Preview value.</para></summary>
        public bool Preview { get => (bool)GetValue(PreviewProperty); set => SetValue(PreviewProperty, value); }
        /// <summary>圆角。<para>English: Gets or sets the CornerRadius value.</para></summary>
        public CornerRadius CornerRadius { get => (CornerRadius)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
        /// <summary>无法加载时的替代文本。</summary>
        public string Alt { get => (string)GetValue(AltProperty); set => SetValue(AltProperty, value); }
        /// <summary>加载失败时的回退图（antd fallback）。</summary>
        public ImageSource? Fallback { get => (ImageSource?)GetValue(FallbackProperty); set => SetValue(FallbackProperty, value); }
        /// <summary>预览层是否打开，双向绑定；Esc 或关闭按钮会置回 false。</summary>
        public bool PreviewVisible { get => (bool)GetValue(PreviewVisibleProperty); set => SetValue(PreviewVisibleProperty, value); }
        /// <summary>自定义悬停遮罩内容（antd preview.mask）。</summary>
        public object? PreviewMask { get => GetValue(PreviewMaskProperty); set => SetValue(PreviewMaskProperty, value); }
        /// <summary>是否处于加载态。<para>English: Gets or sets the IsLoading value.</para></summary>
        public bool IsLoading { get => (bool)GetValue(IsLoadingProperty); set => SetValue(IsLoadingProperty, value); }

        private Window? _host;
        private AntImagePreviewAdorner? _adorner;

        private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var image = (AntImage)d;
            if (image.Source != null) return;
            if (image.Fallback != null) image.SetCurrentValue(SourceProperty, image.Fallback);
        }

        private static void OnPreviewVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var image = (AntImage)d;
            if ((bool)e.NewValue) image.OpenPreview();
            else image.ClosePreview();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            MouseLeftButtonUp -= OnClickCore;
            MouseLeftButtonUp += OnClickCore;
        }

        private void OnClickCore(object sender, MouseButtonEventArgs e)
        {
            if (!Preview || Source == null) return;
            PreviewVisible = true;
            e.Handled = true;
        }

        private void OpenPreview()
        {
            if (_adorner != null || Source == null) return;

            _host = Window.GetWindow(this);
            var layerHost = _host?.Content as UIElement;
            if (layerHost == null) return;
            var layer = AdornerLayer.GetAdornerLayer(layerHost);
            if (layer == null) return;

            _adorner = new AntImagePreviewAdorner(this, layerHost, Source);
            _adorner.CloseRequested += (_, _) => SetCurrentValue(PreviewVisibleProperty, false);
            layer.Add(_adorner);
        }

        private void ClosePreview()
        {
            if (_adorner == null) return;
            var adorner = _adorner;
            _adorner = null;
            adorner.Close();
        }
    }

    /// <summary>图片预览遮罩：铺满窗口，支持缩放、旋转、还原与关闭（Esc）。</summary>
    internal sealed class AntImagePreviewAdorner : Adorner
    {
        private readonly Image _image;
        private readonly ScaleTransform _scale = new(1, 1);
        private readonly RotateTransform _rotate = new(0);
        private readonly Window? _window;

        public AntImagePreviewAdorner(AntImage owner, UIElement host, ImageSource source) : base(host)
        {
            _window = Window.GetWindow(owner);
            IsHitTestVisible = true;

            _image = new Image
            {
                Source = source,
                Stretch = Stretch.Uniform,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new TransformGroup { Children = { _scale, _rotate } }
            };

            var mask = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xF0, 0, 0, 0)),
                Child = new Grid
                {
                    Children =
                    {
                        _image,
                        BuildToolbar()
                    }
                }
            };

            AddVisualChild(mask);
            _visual = mask;

            Mask.MouseLeftButtonUp += (_, _) => Close();
            if (_window != null) _window.PreviewKeyDown += OnWindowKeyDown;
        }

        private readonly Border _visual;

        private Border Mask => _visual;

        private FrameworkElement BuildToolbar()
        {
            var panel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 0, 28)
            };

            panel.Children.Add(ToolButton("－", () => Scale(0.8)));
            panel.Children.Add(ToolButton("＋", () => Scale(1.25)));
            panel.Children.Add(ToolButton("↻", () => _rotate.Angle = (_rotate.Angle + 90) % 360));
            panel.Children.Add(ToolButton("1:1", () =>
            {
                _scale.ScaleX = _scale.ScaleY = 1;
                _rotate.Angle = 0;
            }));
            panel.Children.Add(ToolButton("✕", Close));
            return panel;
        }

        private void Scale(double factor)
        {
            _scale.ScaleX = Math.Clamp(_scale.ScaleX * factor, 0.2, 8);
            _scale.ScaleY = Math.Clamp(_scale.ScaleY * factor, 0.2, 8);
        }

        private Button ToolButton(string text, Action action)
        {
            var button = new Button
            {
                Content = text,
                Width = 40,
                Height = 28,
                Margin = new Thickness(4, 0, 4, 0),
                Foreground = Brushes.White,
                Background = new SolidColorBrush(Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF)),
                BorderThickness = new Thickness(0),
                FontSize = 13,
                Cursor = Cursors.Hand
            };
            button.Click += (_, _) => action();
            return button;
        }

        private void OnWindowKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) Close();
        }

        public event EventHandler? CloseRequested;

        public void Close()
        {
            if (_window != null) _window.PreviewKeyDown -= OnWindowKeyDown;
            AdornerLayer.GetAdornerLayer(AdornedElement)?.Remove(this);
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        protected override int VisualChildrenCount => 1;

        protected override Visual GetVisualChild(int index) => _visual;

        protected override Size MeasureOverride(Size constraint)
        {
            _visual.Measure(constraint);
            return constraint;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            _visual.Arrange(new Rect(finalSize));
            return finalSize;
        }
    }

    /// <summary>antd Listy（6.6.0）：开启回收虚拟化的长列表。<para>English: WPF implementation of the antd Listy component.</para></summary>
    public class AntListy : ListBox
    {
        public static readonly DependencyProperty ItemHeightProperty = DependencyProperty.Register(
            nameof(ItemHeight), typeof(double), typeof(AntListy), new FrameworkPropertyMetadata(64.0));

        public static readonly DependencyProperty VirtualProperty = DependencyProperty.Register(
            nameof(Virtual), typeof(bool), typeof(AntListy), new FrameworkPropertyMetadata(true, OnVirtualChanged));

        public static readonly DependencyProperty RowHoverableProperty = DependencyProperty.Register(
            nameof(RowHoverable), typeof(bool), typeof(AntListy), new FrameworkPropertyMetadata(true));

        public static readonly DependencyProperty GroupPathProperty = DependencyProperty.Register(
            nameof(GroupPath), typeof(string), typeof(AntListy), new FrameworkPropertyMetadata(string.Empty, OnGroupPathChanged));
        /// <summary>获取或设置 ItemHeight。<para>English: Gets or sets the ItemHeight value.</para></summary>

        public double ItemHeight
        {
            get => (double)GetValue(ItemHeightProperty);
            set => SetValue(ItemHeightProperty, value);
        }

        /// <summary>是否开启虚拟滚动（antd virtual），关闭后一次性实例化全部行。</summary>
        public bool Virtual
        {
            get => (bool)GetValue(VirtualProperty);
            set => SetValue(VirtualProperty, value);
        }

        /// <summary>行悬停高亮（antd rowHoverable）。</summary>
        public bool RowHoverable
        {
            get => (bool)GetValue(RowHoverableProperty);
            set => SetValue(RowHoverableProperty, value);
        }

        /// <summary>按数据源的某个属性分组（antd group），分组标题用该值。</summary>
        public string GroupPath
        {
            get => (string)GetValue(GroupPathProperty);
            set => SetValue(GroupPathProperty, value);
        }

        /// <summary>原生滚动事件回调（antd onScroll）。</summary>
        public event EventHandler<double>? Scrolled;

        private ScrollViewer? _scroll;

        private static void OnVirtualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntListy)d).ApplyVirtualization();

        private static void OnGroupPathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntListy)d).ApplyGrouping();

        private void ApplyVirtualization()
        {
            var on = Virtual;
            VirtualizingPanel.SetIsVirtualizing(this, on);
            VirtualizingPanel.SetVirtualizationMode(this, on ? VirtualizationMode.Recycling : VirtualizationMode.Standard);
            VirtualizingPanel.SetScrollUnit(this, on ? ScrollUnit.Pixel : ScrollUnit.Item);
            ScrollViewer.SetCanContentScroll(this, on);
            if (_scroll != null)
            {
                _scroll.CanContentScroll = on;
                _scroll.IsDeferredScrollingEnabled = false;
            }
        }

        private void ApplyGrouping()
        {
            var view = ItemsSource == null ? null : System.Windows.Data.CollectionViewSource.GetDefaultView(ItemsSource);
            if (view == null) return;

            view.GroupDescriptions.Clear();
            if (!string.IsNullOrWhiteSpace(GroupPath))
            {
                view.GroupDescriptions.Add(new System.Windows.Data.PropertyGroupDescription(GroupPath));
            }

            if (GroupStyle.Count == 0 && !string.IsNullOrWhiteSpace(GroupPath))
            {
                var factory = new FrameworkElementFactory(typeof(Border));
                factory.SetValue(Border.BackgroundProperty, new DynamicResourceExtension("AntFillSecondaryBrush"));
                factory.SetValue(Border.PaddingProperty, new Thickness(16, 6, 16, 6));
                factory.SetValue(Border.BorderBrushProperty, new DynamicResourceExtension("AntBorderSecondaryBrush"));
                factory.SetValue(Border.BorderThicknessProperty, new Thickness(0, 0, 0, 1));
                var text = new FrameworkElementFactory(typeof(TextBlock));
                text.SetValue(TextBlock.FontSizeProperty, 12.0);
                text.SetValue(TextBlock.ForegroundProperty, new DynamicResourceExtension("AntTextTertiaryBrush"));
                text.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding("Name"));
                factory.AppendChild(text);

                var header = new GroupStyle
                {
                    HeaderTemplate = new DataTemplate { VisualTree = factory }
                };
                GroupStyle.Add(header);
            }
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _scroll = FindScrollViewer(this);
            if (_scroll != null)
            {
                _scroll.ScrollChanged -= OnScrollChanged;
                _scroll.ScrollChanged += OnScrollChanged;
            }
            ApplyVirtualization();
            ApplyGrouping();
        }

        private void OnScrollChanged(object sender, ScrollChangedEventArgs e)
            => Scrolled?.Invoke(this, e.VerticalOffset);

        private static ScrollViewer? FindScrollViewer(DependencyObject root)
        {
            if (root is ScrollViewer viewer) return viewer;
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var found = FindScrollViewer(VisualTreeHelper.GetChild(root, i));
                if (found != null) return found;
            }
            return null;
        }

        public AntListy()
        {
            VirtualizingPanel.SetIsVirtualizing(this, true);
            VirtualizingPanel.SetVirtualizationMode(this, VirtualizationMode.Recycling);
            VirtualizingPanel.SetScrollUnit(this, ScrollUnit.Pixel);
            ScrollViewer.SetCanContentScroll(this, true);
            ScrollViewer.SetHorizontalScrollBarVisibility(this, ScrollBarVisibility.Disabled);
            ScrollViewer.SetVerticalScrollBarVisibility(this, ScrollBarVisibility.Auto);
        }
    }

    /// <summary>antd Calendar 的视图模式。</summary>
    public enum CalendarMode
    {
        Month,
        Year,
    }

    /// <summary>跨日期事件：Start–End（含首尾）用连续色条画在月视图上。<para>English: WPF implementation of the antd Calendar Span component.</para></summary>
    public sealed class AntCalendarSpan
    {
        /// <summary>获取或设置 Start。<para>English: Gets or sets the Start value.</para></summary>
        public DateTime Start { get; set; }
        /// <summary>获取或设置 End。<para>English: Gets or sets the End value.</para></summary>
        public DateTime End { get; set; }
        /// <summary>文本。<para>English: Gets or sets the Text value.</para></summary>
        public string Text { get; set; } = string.Empty;
        /// <summary>获取或设置 Background。<para>English: Gets or sets the Background value.</para></summary>
        public Brush Background { get; set; } = Brushes.DodgerBlue;
        /// <summary>获取或设置 Foreground。<para>English: Gets or sets the Foreground value.</para></summary>
        public Brush Foreground { get; set; } = Brushes.White;
    }

    /// <summary>antd Calendar：月视图，可翻月、选日、回今天。<para>English: WPF implementation of the antd Calendar component.</para></summary>
    public class AntCalendar : Control
    {
        public static readonly DependencyProperty DisplayDateProperty = DependencyProperty.Register(
            nameof(DisplayDate), typeof(DateTime), typeof(AntCalendar),
            new FrameworkPropertyMetadata(DateTime.Today, (d, _) => ((AntCalendar)d).Rebuild()));

        public static readonly DependencyProperty SelectedDateProperty = DependencyProperty.Register(
            nameof(SelectedDate), typeof(DateTime?), typeof(AntCalendar),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                (d, _) => ((AntCalendar)d).Rebuild()));
        /// <summary>获取或设置 DisplayDate。<para>English: Gets or sets the DisplayDate value.</para></summary>

        public DateTime DisplayDate
        {
            get => (DateTime)GetValue(DisplayDateProperty);
            set => SetValue(DisplayDateProperty, value);
        }
        /// <summary>选中日期。<para>English: Gets or sets the SelectedDate value.</para></summary>

        public DateTime? SelectedDate
        {
            get => (DateTime?)GetValue(SelectedDateProperty);
            set => SetValue(SelectedDateProperty, value);
        }

        public event EventHandler<DateTime>? SelectedDateChanged;

        public static readonly DependencyProperty ModeProperty = DependencyProperty.Register(
            nameof(Mode), typeof(CalendarMode), typeof(AntCalendar),
            new FrameworkPropertyMetadata(CalendarMode.Month, (d, _) => ((AntCalendar)d).Rebuild()));

        public static readonly DependencyProperty FullscreenProperty = DependencyProperty.Register(
            nameof(Fullscreen), typeof(bool), typeof(AntCalendar),
            new FrameworkPropertyMetadata(false, (d, _) => ((AntCalendar)d).Rebuild()));

        public static readonly DependencyProperty DisabledDateProperty = DependencyProperty.Register(
            nameof(DisabledDate), typeof(Func<DateTime, bool>), typeof(AntCalendar),
            new FrameworkPropertyMetadata(null, (d, _) => ((AntCalendar)d).Rebuild()));

        public static readonly DependencyProperty ValidRangeStartProperty = DependencyProperty.Register(
            nameof(ValidRangeStart), typeof(DateTime?), typeof(AntCalendar),
            new FrameworkPropertyMetadata(null, (d, _) => ((AntCalendar)d).Rebuild()));

        public static readonly DependencyProperty ValidRangeEndProperty = DependencyProperty.Register(
            nameof(ValidRangeEnd), typeof(DateTime?), typeof(AntCalendar),
            new FrameworkPropertyMetadata(null, (d, _) => ((AntCalendar)d).Rebuild()));

        /// <summary>自定义日期格内容（antd dateCellRender）：返回字符串或 UIElement，画在日期数字下方。</summary>
        public static readonly DependencyProperty DateCellRenderProperty = DependencyProperty.Register(
            nameof(DateCellRender), typeof(Func<DateTime, object?>), typeof(AntCalendar),
            new FrameworkPropertyMetadata(null, (d, _) => ((AntCalendar)d).Rebuild()));

        /// <summary>自定义年视图月份格内容（antd monthCellRender）：返回字符串或 UIElement。</summary>
        public static readonly DependencyProperty MonthCellRenderProperty = DependencyProperty.Register(
            nameof(MonthCellRender), typeof(Func<DateTime, object?>), typeof(AntCalendar),
            new FrameworkPropertyMetadata(null, (d, _) => ((AntCalendar)d).Rebuild()));

        /// <summary>跨日期事件：以连续色条横跨多天（antd cellRender 跨日期示例）。</summary>
        public static readonly DependencyProperty SpanEventsProperty = DependencyProperty.Register(
            nameof(SpanEvents), typeof(System.Collections.IEnumerable), typeof(AntCalendar),
            new FrameworkPropertyMetadata(null, (d, _) => ((AntCalendar)d).Rebuild()));

        /// <summary>农历模式：日期格第二行显示农历日 / 节气 / 节日（antd 农历日历）。</summary>
        public static readonly DependencyProperty ShowLunarProperty = DependencyProperty.Register(
            nameof(ShowLunar), typeof(bool), typeof(AntCalendar),
            new FrameworkPropertyMetadata(false, (d, _) => ((AntCalendar)d).Rebuild()));

        /// <summary>当前视图：月视图 / 年视图（antd mode）。</summary>
        public CalendarMode Mode { get => (CalendarMode)GetValue(ModeProperty); set => SetValue(ModeProperty, value); }

        /// <summary>全屏模式：日期格更高，用来放自定义内容（antd fullscreen）。</summary>
        public bool Fullscreen { get => (bool)GetValue(FullscreenProperty); set => SetValue(FullscreenProperty, value); }

        /// <summary>返回 true 的日期不可选（antd disabledDate）。</summary>
        public Func<DateTime, bool>? DisabledDate { get => (Func<DateTime, bool>?)GetValue(DisabledDateProperty); set => SetValue(DisabledDateProperty, value); }
        /// <summary>获取或设置 ValidRangeStart。<para>English: Gets or sets the ValidRangeStart value.</para></summary>

        public DateTime? ValidRangeStart { get => (DateTime?)GetValue(ValidRangeStartProperty); set => SetValue(ValidRangeStartProperty, value); }
        /// <summary>获取或设置 ValidRangeEnd。<para>English: Gets or sets the ValidRangeEnd value.</para></summary>
        public DateTime? ValidRangeEnd { get => (DateTime?)GetValue(ValidRangeEndProperty); set => SetValue(ValidRangeEndProperty, value); }

        public Func<DateTime, object?>? DateCellRender { get => (Func<DateTime, object?>?)GetValue(DateCellRenderProperty); set => SetValue(DateCellRenderProperty, value); }
        public Func<DateTime, object?>? MonthCellRender { get => (Func<DateTime, object?>?)GetValue(MonthCellRenderProperty); set => SetValue(MonthCellRenderProperty, value); }
        /// <summary>获取或设置 SpanEvents。<para>English: Gets or sets the SpanEvents value.</para></summary>
        public System.Collections.IEnumerable? SpanEvents { get => (System.Collections.IEnumerable?)GetValue(SpanEventsProperty); set => SetValue(SpanEventsProperty, value); }
        /// <summary>获取或设置 ShowLunar。<para>English: Gets or sets the ShowLunar value.</para></summary>
        public bool ShowLunar { get => (bool)GetValue(ShowLunarProperty); set => SetValue(ShowLunarProperty, value); }

        public event EventHandler<CalendarMode>? PanelModeChanged;

        private static readonly string[] Weekdays = { "一", "二", "三", "四", "五", "六", "日" };

        private TextBlock? _title;
        private UniformGrid? _days;
        private UniformGrid? _weekHeader;
        private Grid? _spanLayer;
        private ComboBox? _yearBox;
        private ComboBox? _monthBox;
        private AntSegmented? _modeSwitch;
        private Button? _modeMonth;
        private Button? _modeYear;
        private bool _syncingHeader;
        private int _monthItemsYear;

        private void OnCalendarSizeChanged(object sender, SizeChangedEventArgs e) => ApplyResponsiveChrome();

        /// <summary>按控件实际宽度分三档收紧头部：窄卡片 / 中等容器 / 完整日历。</summary>
        private void ApplyResponsiveChrome()
        {
            if (_yearBox == null || _monthBox == null) return;
            var width = ActualWidth;
            if (double.IsNaN(width) || width <= 0) return;

            double yearWidth, monthWidth, height, font, buttonMinWidth;
            Thickness gap;
            if (width < 420)
            {
                yearWidth = 90; monthWidth = 70; height = 24; font = 11; buttonMinWidth = 34;
                gap = new Thickness(4, 0, 0, 0);
            }
            else if (width < 720)
            {
                yearWidth = 96; monthWidth = 80; height = 28; font = 12; buttonMinWidth = 44;
                gap = new Thickness(6, 0, 0, 0);
            }
            else
            {
                yearWidth = 96; monthWidth = 80; height = 30; font = 13; buttonMinWidth = 52;
                gap = new Thickness(8, 0, 0, 0);
            }

            if (ShowLunar)
            {
                yearWidth = width < 420 ? 180 : width < 720 ? 210 : 238;
                monthWidth = width < 420 ? 96 : width < 720 ? 116 : 136;
            }

            _yearBox.Width = yearWidth;
            _yearBox.Height = height;
            _yearBox.FontSize = font;

            _monthBox.Width = monthWidth;
            _monthBox.Height = height;
            _monthBox.FontSize = font;
            _monthBox.Margin = gap;

            if (GetTemplateChild("PART_Mode") is FrameworkElement modeGroup)
            {
                modeGroup.Width = buttonMinWidth * 2 + 2;
                modeGroup.Height = height;
                modeGroup.Margin = gap;
            }
            foreach (var button in new[] { _modeMonth, _modeYear })
            {
                if (button == null) continue;
                button.Height = height;
                button.MinWidth = buttonMinWidth;
                button.FontSize = font;
            }
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (GetTemplateChild("PART_Prev") is Button prev) prev.Click += (_, _) => DisplayDate = DisplayDate.AddMonths(-1);
            if (GetTemplateChild("PART_Next") is Button next) next.Click += (_, _) => DisplayDate = DisplayDate.AddMonths(1);
            if (GetTemplateChild("PART_Today") is Button today)
            {
                today.Click += (_, _) =>
                {
                    DisplayDate = DateTime.Today;
                    SelectedDate = DateTime.Today;
                    SelectedDateChanged?.Invoke(this, DateTime.Today);
                };
            }

            _title = GetTemplateChild("PART_Title") as TextBlock;
            _days = GetTemplateChild("PART_Days") as UniformGrid;
            _weekHeader = GetTemplateChild("PART_WeekHeader") as UniformGrid;
            _spanLayer = GetTemplateChild("PART_Spans") as Grid;

            _yearBox = GetTemplateChild("PART_Year") as ComboBox;
            _monthBox = GetTemplateChild("PART_Month") as ComboBox;
            _modeSwitch = GetTemplateChild("PART_Mode") as AntSegmented;
            _modeMonth = GetTemplateChild("PART_ModeMonth") as Button;
            _modeYear = GetTemplateChild("PART_ModeYear") as Button;

            if (ShowLunar)
            {
                if (_yearBox != null) _yearBox.Width = 238;
                if (_monthBox != null) _monthBox.Width = 136;
            }

            SizeChanged -= OnCalendarSizeChanged;
            SizeChanged += OnCalendarSizeChanged;
            Dispatcher.BeginInvoke(new Action(ApplyResponsiveChrome), DispatcherPriority.Loaded);

            if (_yearBox != null && _yearBox.Items.Count == 0)
            {
                for (var y = 1970; y <= 2100; y++)
                    _yearBox.Items.Add(ShowLunar ? LunarCalendarUtil.YearLabel(y) : y + "年");
                _yearBox.SelectionChanged += OnYearChanged;
            }

            if (_monthBox != null && _monthBox.Items.Count == 0)
            {
                for (var m = 1; m <= 12; m++)
                    _monthBox.Items.Add(ShowLunar ? LunarCalendarUtil.MonthLabel(DisplayDate.Year, m) : m + "月");
                _monthItemsYear = DisplayDate.Year;
                _monthBox.SelectionChanged += OnMonthChanged;
            }

            if (_modeSwitch != null)
            {
                if (_modeSwitch.Items.Count == 0)
                {
                    _modeSwitch.Items.Add("月");
                    _modeSwitch.Items.Add("年");
                }
                _modeSwitch.SelectedIndex = Mode == CalendarMode.Month ? 0 : 1;
                _modeSwitch.SelectionChanged += OnModeChanged;
            }

            if (_modeMonth != null) _modeMonth.Click += (_, _) => SetMode(CalendarMode.Month);
            if (_modeYear != null) _modeYear.Click += (_, _) => SetMode(CalendarMode.Year);

            // 进入默认选中今天
            if (!SelectedDate.HasValue) SelectedDate = DateTime.Today;

            Rebuild();
        }

        private void OnYearChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_syncingHeader || _yearBox?.SelectedItem is not string text) return;
            var year = DisplayDate.Year;
            if (char.IsDigit(text[0])) int.TryParse(text.Substring(0, 4), out year);
            else
            {
                for (var y = 1970; y <= 2100; y++)
                {
                    if (LunarCalendarUtil.YearLabel(y) == text) { year = y; break; }
                }
            }
            DisplayDate = new DateTime(year, DisplayDate.Month, 1);
        }

        private void OnMonthChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_syncingHeader || _monthBox?.SelectedItem is not string text) return;
            var month = int.Parse(text.Split('月')[0], CultureInfo.InvariantCulture);
            DisplayDate = new DateTime(DisplayDate.Year, month, 1);
        }

        private void OnModeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_syncingHeader || _modeSwitch == null) return;
            SetMode(_modeSwitch.SelectedIndex == 1 ? CalendarMode.Year : CalendarMode.Month);
        }

        private void SetMode(CalendarMode mode)
        {
            if (mode == Mode) return;
            Mode = mode;
            PanelModeChanged?.Invoke(this, mode);
        }

        /// <summary>月 / 年按钮：复用 AntButtonGroup，只给当前模式描主色边与主色字。</summary>
        private void UpdateModeButtons()
        {
            var primary = (Brush)(TryFindResource("AntPrimaryBrush") ?? Brushes.DodgerBlue);
            var textBrush = (Brush)(TryFindResource("AntTextBrush") ?? Brushes.Black);
            Apply(_modeMonth, Mode == CalendarMode.Month);
            Apply(_modeYear, Mode == CalendarMode.Year);

            void Apply(Button? button, bool active)
            {
                if (button == null) return;
                button.BorderThickness = new Thickness(active ? 1 : 0);
                button.BorderBrush = active ? primary : Brushes.Transparent;
                button.Foreground = active ? primary : textBrush;
                button.Padding = active ? new Thickness(5, 0, 5, 0) : new Thickness(6, 0, 6, 0);
                Panel.SetZIndex(button, active ? 1 : 0);
            }
        }

        private void SyncHeader()
        {
            if (_yearBox == null && _monthBox == null && _modeSwitch == null && _modeMonth == null && _modeYear == null) return;
            _syncingHeader = true;
            try
            {
                if (ShowLunar && _monthBox != null && _monthItemsYear != DisplayDate.Year)
                {
                    _monthBox.Items.Clear();
                    for (var m = 1; m <= 12; m++)
                        _monthBox.Items.Add(LunarCalendarUtil.MonthLabel(DisplayDate.Year, m));
                    _monthItemsYear = DisplayDate.Year;
                }
                if (_yearBox != null)
                    _yearBox.SelectedItem = ShowLunar
                        ? LunarCalendarUtil.YearLabel(DisplayDate.Year)
                        : DisplayDate.Year + "年";
                if (_monthBox != null)
                {
                    _monthBox.SelectedItem = ShowLunar
                        ? LunarCalendarUtil.MonthLabel(DisplayDate.Year, DisplayDate.Month)
                        : DisplayDate.Month + "月";
                    _monthBox.Visibility = Mode == CalendarMode.Month ? Visibility.Visible : Visibility.Collapsed;
                }
                if (_modeSwitch != null) _modeSwitch.SelectedIndex = Mode == CalendarMode.Month ? 0 : 1;
                UpdateModeButtons();
            }
            finally
            {
                _syncingHeader = false;
            }
        }

        private void Rebuild()
        {
            if (_days == null) return;
            SyncHeader();
            if (_weekHeader != null)
                _weekHeader.Visibility = Mode == CalendarMode.Month ? Visibility.Visible : Visibility.Collapsed;

            if (Mode == CalendarMode.Year) { RebuildYear(); return; }

            _title?.SetCurrentValue(TextBlock.TextProperty, DisplayDate.ToString("yyyy年M月", CultureInfo.InvariantCulture));
            _days.Children.Clear();
            _days.Columns = 7;
            _days.Rows = 6;

            var first = new DateTime(DisplayDate.Year, DisplayDate.Month, 1);
            var offset = ((int)first.DayOfWeek + 6) % 7; // 周一为每行第一天（antd 中文 locale）
            var start = first.AddDays(-offset);
            var selected = SelectedDate?.Date;
            var today = DateTime.Today;

            var cellStyle = TryFindResource("AntCalendarCellStyle") as Style;
            var primary = (Brush)(TryFindResource("AntPrimaryBrush") ?? Brushes.DodgerBlue);
            var textBrush = (Brush)(TryFindResource("AntTextBrush") ?? Brushes.Black);
            var disabled = (Brush)(TryFindResource("AntTextDisabledBrush") ?? Brushes.LightGray);
            var secondary = (Brush)(TryFindResource("AntTextSecondaryBrush") ?? Brushes.Gray);
            var error = (Brush)(TryFindResource("AntErrorBrush") ?? Brushes.IndianRed);
            var line = (Brush)(TryFindResource("AntBorderSecondaryBrush") ?? Brushes.LightGray);
            var primaryColor = primary is SolidColorBrush pb ? pb.Color : Color.FromRgb(0x16, 0x77, 0xFF);
            var selectedFill = new SolidColorBrush(Color.FromArgb(0x59, primaryColor.R, primaryColor.G, primaryColor.B));
            selectedFill.Freeze();
            var hoverColor = textBrush is SolidColorBrush tb ? tb.Color : Color.FromRgb(0, 0, 0);
            var hoverFill = new SolidColorBrush(Color.FromArgb(0x14, hoverColor.R, hoverColor.G, hoverColor.B));
            hoverFill.Freeze();
            var cellHeight = Fullscreen ? 96.0
                : DateCellRender != null ? 84.0
                : SpanEvents != null ? 72.0
                : ShowLunar ? 54.0 : 36.0;
            var cellGap = DateCellRender != null || SpanEvents != null || ShowLunar ? 8.0 : 0.0;

            for (var i = 0; i < 42; i++)
            {
                var date = start.AddDays(i);
                var render = DateCellRender?.Invoke(date);

                var root = new Grid { Margin = new Thickness(8, 6, 6, 6) };
                root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                if (ShowLunar) root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

                var text = new TextBlock
                {
                    Text = date.Day.ToString(CultureInfo.InvariantCulture),
                    HorizontalAlignment = ShowLunar ? HorizontalAlignment.Left : HorizontalAlignment.Right,
                    FontSize = 13
                };
                root.Children.Add(text);

                TextBlock? lunarText = null;
                if (ShowLunar)
                {
                    var weekend = date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
                    lunarText = new TextBlock
                    {
                        Text = LunarCalendarUtil.CellLabel(date),
                        FontSize = 11,
                        HorizontalAlignment = HorizontalAlignment.Left,
                        Margin = new Thickness(0, 2, 0, 0),
                        Foreground = weekend ? error : secondary
                    };
                    Grid.SetRow(lunarText, 1);
                    if (date.Month != DisplayDate.Month) lunarText.Opacity = 0.55;
                    root.Children.Add(lunarText);
                }

                FrameworkElement? dateContent = null;
                if (render != null && ToElement(render) is FrameworkElement rendered)
                {
                    dateContent = rendered;
                    rendered.Margin = new Thickness(0, 2, 0, 0);
                    Grid.SetRow(rendered, ShowLunar ? 2 : 1);
                    if (date.Month != DisplayDate.Month) rendered.Opacity = 0.55;
                    root.Children.Add(rendered);
                }

                // 日期格：透明底 + 灰色下划线（antd 月历），选中时再加主色半透明底与亮顶线
                // 顶线贴格顶：与内容 Grid 同级叠放，不受内容边距影响
                var cellHost = new Grid();
                var topLine = new Border
                {
                    Height = 1,
                    VerticalAlignment = VerticalAlignment.Top,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    Background = primary,
                    Visibility = Visibility.Collapsed
                };
                // 悬停蒙层：置于背景之上、内容之下，选中格也能看到半透明灰
                var hover = new Border
                {
                    Background = hoverFill,
                    Visibility = Visibility.Collapsed,
                    IsHitTestVisible = false
                };
                cellHost.Children.Add(hover);
                cellHost.Children.Add(topLine);
                cellHost.Children.Add(root);

                var cell = new Border
                {
                    Margin = new Thickness(0, 0, cellGap, 0),
                    BorderThickness = new Thickness(0, 1, 0, 0),
                    BorderBrush = line,
                    Height = cellHeight,
                    Background = Brushes.Transparent,
                    Style = cellStyle,
                    Child = cellHost
                };

                var inMonth = date.Month == DisplayDate.Month;
                text.Foreground = !inMonth ? disabled : textBrush;

                if (selected.HasValue && date.Date == selected.Value)
                {
                    // 点击后才是选中：主色半透明底 + 主色顶线 + 主色文字；边框改为顶部亮线，格高与分隔线位置都不变
                    cell.Background = selectedFill;
                    cell.BorderThickness = new Thickness(0, 1, 0, 0);
                    cell.BorderBrush = primary;
                    topLine.Visibility = Visibility.Collapsed;
                    text.Foreground = primary;
                    lunarText?.SetCurrentValue(TextBlock.ForegroundProperty, primary);
                    dateContent?.SetValue(System.Windows.Documents.TextElement.ForegroundProperty, primary);
                }
                else if (date.Date == today)
                {
                    text.Foreground = primary;
                }

                var usable = IsDateAllowed(date);
                if (!usable) text.Opacity = 0.4;

                cell.MouseEnter += (_, _) => hover.Visibility = Visibility.Visible;
                cell.MouseLeave += (_, _) => hover.Visibility = Visibility.Collapsed;
                cell.ToolTip = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                ToolTipService.SetInitialShowDelay(cell, 120);
                ToolTipService.SetBetweenShowDelay(cell, 0);
                ToolTipService.SetShowDuration(cell, 10000);
                ToolTipService.SetPlacement(cell, PlacementMode.Mouse);

                var captured = date;
                cell.MouseLeftButtonUp += (_, e) =>
                {
                    if (!usable) return;
                    SelectedDate = captured;
                    SelectedDateChanged?.Invoke(this, captured);
                    e.Handled = true;
                };

                _days.Children.Add(cell);
            }

            RebuildSpans(start);
        }

        /// <summary>跨日期事件：在日期网格上层按周画连续色条，起点圆左角、终点圆右角。</summary>
        private void RebuildSpans(DateTime gridStart)
        {
            if (_spanLayer == null) return;
            _spanLayer.Children.Clear();

            if (Mode != CalendarMode.Month || SpanEvents == null)
            {
                _spanLayer.Visibility = Visibility.Collapsed;
                return;
            }

            _spanLayer.Visibility = Visibility.Visible;
            _spanLayer.ColumnDefinitions.Clear();
            _spanLayer.RowDefinitions.Clear();
            for (var c = 0; c < 7; c++) _spanLayer.ColumnDefinitions.Add(new ColumnDefinition());
            for (var r = 0; r < 6; r++) _spanLayer.RowDefinitions.Add(new RowDefinition());

            var gridEnd = gridStart.AddDays(41);
            foreach (var value in SpanEvents)
            {
                if (value is not AntCalendarSpan span) continue;
                var start = span.Start.Date;
                var end = span.End.Date;
                if (end < start) (start, end) = (end, start);
                if (end < gridStart || start > gridEnd) continue;

                for (var row = 0; row < 6; row++)
                {
                    var rowStart = gridStart.AddDays(row * 7);
                    var rowEnd = rowStart.AddDays(6);
                    var segStart = start > rowStart ? start : rowStart;
                    var segEnd = end < rowEnd ? end : rowEnd;
                    if (segStart > segEnd) continue;

                    var col = (segStart - gridStart).Days % 7;
                    var colSpan = (segEnd - segStart).Days + 1;
                    var isStart = segStart == start;
                    var isEnd = segEnd == end;

                    var bar = new Border
                    {
                        Height = 18,
                        Margin = new Thickness(1, 26, 1, 0),
                        VerticalAlignment = VerticalAlignment.Top,
                        Background = span.Background,
                        CornerRadius = isStart && isEnd ? new CornerRadius(9)
                            : isStart ? new CornerRadius(9, 0, 0, 9)
                            : isEnd ? new CornerRadius(0, 9, 9, 0)
                            : new CornerRadius(0)
                    };

                    if (isStart)
                    {
                        bar.Child = new TextBlock
                        {
                            Text = span.Text,
                            Foreground = span.Foreground,
                            FontSize = 11,
                            VerticalAlignment = VerticalAlignment.Center,
                            Margin = new Thickness(6, 0, 2, 0),
                            TextTrimming = TextTrimming.CharacterEllipsis,
                            TextWrapping = TextWrapping.NoWrap
                        };
                    }

                    Grid.SetRow(bar, row);
                    Grid.SetColumn(bar, col);
                    Grid.SetColumnSpan(bar, colSpan);
                    _spanLayer.Children.Add(bar);
                }
            }
        }

        private void RebuildYear()
        {
            if (_days == null) return;
            if (_spanLayer != null)
            {
                _spanLayer.Children.Clear();
                _spanLayer.Visibility = Visibility.Collapsed;
            }
            _title?.SetCurrentValue(TextBlock.TextProperty, DisplayDate.ToString("yyyy年", CultureInfo.InvariantCulture));
            _days.Children.Clear();
            _days.Columns = 3;
            _days.Rows = 4;

            var cellStyle = TryFindResource("AntCalendarCellStyle") as Style;
            var primary = (Brush)(TryFindResource("AntPrimaryBrush") ?? Brushes.DodgerBlue);
            var textBrush = (Brush)(TryFindResource("AntTextBrush") ?? Brushes.Black);
            var selected = SelectedDate?.Date;
            var cellHeight = MonthCellRender != null ? 76.0 : 56.0;
            var hoverColor = textBrush is SolidColorBrush mtb ? mtb.Color : Color.FromRgb(0, 0, 0);
            var hoverFill = new SolidColorBrush(Color.FromArgb(0x14, hoverColor.R, hoverColor.G, hoverColor.B));
            hoverFill.Freeze();

            for (var m = 1; m <= 12; m++)
            {
                var monthDate = new DateTime(DisplayDate.Year, m, 1);
                var root = new Grid { Margin = new Thickness(6, 3, 4, 2) };
                root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

                var text = new TextBlock
                {
                    Text = m + "月",
                    HorizontalAlignment = HorizontalAlignment.Left,
                    FontSize = 14
                };
                root.Children.Add(text);

                FrameworkElement? content = null;
                if (MonthCellRender?.Invoke(monthDate) is { } rendered && ToElement(rendered) is FrameworkElement element)
                {
                    content = element;
                    content.Margin = new Thickness(0, 2, 0, 0);
                    Grid.SetRow(content, 1);
                    root.Children.Add(content);
                }
                var host = new Grid();
                var hover = new Border
                {
                    Background = hoverFill,
                    Visibility = Visibility.Collapsed,
                    IsHitTestVisible = false
                };
                host.Children.Add(hover);
                host.Children.Add(root);
                var cell = new Border
                {
                    Margin = new Thickness(4),
                    CornerRadius = new CornerRadius(6),
                    Height = cellHeight,
                    BorderThickness = new Thickness(1),
                    BorderBrush = Brushes.Transparent,
                    Style = cellStyle,
                    Child = host
                };

                text.Foreground = textBrush;
                if (selected.HasValue && selected.Value.Year == DisplayDate.Year && selected.Value.Month == m)
                {
                    cell.Background = primary;
                    text.Foreground = Brushes.White;
                    content?.SetValue(System.Windows.Documents.TextElement.ForegroundProperty, Brushes.White);
                }

                cell.MouseEnter += (_, _) => hover.Visibility = Visibility.Visible;
                cell.MouseLeave += (_, _) => hover.Visibility = Visibility.Collapsed;
                cell.ToolTip = monthDate.ToString("yyyy-MM", CultureInfo.InvariantCulture);
                ToolTipService.SetInitialShowDelay(cell, 120);
                ToolTipService.SetBetweenShowDelay(cell, 0);
                ToolTipService.SetShowDuration(cell, 10000);
                ToolTipService.SetPlacement(cell, PlacementMode.Mouse);

                var month = m;
                cell.MouseLeftButtonUp += (_, e) =>
                {
                    DisplayDate = new DateTime(DisplayDate.Year, month, 1);
                    Mode = CalendarMode.Month;
                    PanelModeChanged?.Invoke(this, CalendarMode.Month);
                    e.Handled = true;
                };
                _days.Children.Add(cell);
            }
        }

        private static UIElement? ToElement(object? value) => value switch
        {
            UIElement element => element,
            string text => new TextBlock
            {
                Text = text,
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap,
                TextTrimming = TextTrimming.CharacterEllipsis
            },
            _ => null
        };

        private bool IsDateAllowed(DateTime date)
        {
            if (DisabledDate?.Invoke(date) == true) return false;
            if (ValidRangeStart.HasValue && date.Date < ValidRangeStart.Value.Date) return false;
            if (ValidRangeEnd.HasValue && date.Date > ValidRangeEnd.Value.Date) return false;
            return true;
        }
    }
}

