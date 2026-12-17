using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>antd Breadcrumb：项 + 分隔符（首项不显示分隔符）。<para>English: WPF implementation of the antd Breadcrumb component.</para></summary>
    public class AntBreadcrumb : ItemsControl
    {
        public static readonly DependencyProperty SeparatorProperty = DependencyProperty.Register(
            nameof(Separator), typeof(string), typeof(AntBreadcrumb), new FrameworkPropertyMetadata("/"));
        /// <summary>分隔符。<para>English: Gets or sets the Separator value.</para></summary>

        public string Separator { get => (string)GetValue(SeparatorProperty); set => SetValue(SeparatorProperty, value); }

        protected override DependencyObject GetContainerForItemOverride() => new AntBreadcrumbItem();

        protected override bool IsItemItsOwnContainerOverride(object item) => item is AntBreadcrumbItem;

        protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
        {
            base.PrepareContainerForItemOverride(element, item);
            if (element is AntBreadcrumbItem container)
            {
                container.ShowSeparator = Items.IndexOf(item) > 0;
            }
        }
    }

    /// <summary>面包屑项容器：负责在项前渲染分隔符。<para>English: WPF implementation of the antd Breadcrumb Item component.</para></summary>
    public class AntBreadcrumbItem : ContentControl
    {
        public static readonly DependencyProperty ShowSeparatorProperty = DependencyProperty.Register(
            nameof(ShowSeparator), typeof(bool), typeof(AntBreadcrumbItem), new FrameworkPropertyMetadata(false));
        /// <summary>获取或设置 ShowSeparator。<para>English: Gets or sets the ShowSeparator value.</para></summary>

        public bool ShowSeparator { get => (bool)GetValue(ShowSeparatorProperty); set => SetValue(ShowSeparatorProperty, value); }
    }

    /// <summary>antd Steps：横向 / 纵向、当前步骤、状态。<para>English: WPF implementation of the antd Steps component.</para></summary>
    public class AntSteps : ItemsControl
    {
        public static readonly DependencyProperty CurrentProperty = DependencyProperty.Register(
            nameof(Current), typeof(int), typeof(AntSteps),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.None, OnCurrentChanged));

        public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
            nameof(Orientation), typeof(Orientation), typeof(AntSteps), new FrameworkPropertyMetadata(Orientation.Horizontal));
        /// <summary>当前步骤索引。<para>English: Gets or sets the Current value.</para></summary>

        public int Current { get => (int)GetValue(CurrentProperty); set => SetValue(CurrentProperty, value); }
        /// <summary>排列方向。<para>English: Gets or sets the Orientation value.</para></summary>
        public Orientation Orientation { get => (Orientation)GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }

        private static void OnCurrentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntSteps)d).RefreshStatuses();
        }

        private void RefreshStatuses()
        {
            if (ItemsSource == null) return;
            int index = 0;
            foreach (var item in ItemsSource)
            {
                if (item is AntStepItem step)
                {
                    step.Status = index < Current ? StepStatus.Finish
                        : index == Current ? StepStatus.Process
                        : StepStatus.Wait;
                }
                index++;
            }
        }
    }

    /// <summary>antd Segmented：等宽分段控制器（ListBox 单选的变体）。<para>English: WPF implementation of the antd Segmented component.</para></summary>
    public class AntSegmented : ListBox
    {
        public static readonly DependencyProperty BlockProperty = DependencyProperty.Register(
            nameof(Block), typeof(bool), typeof(AntSegmented),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty ShapeProperty = DependencyProperty.Register(
            nameof(Shape), typeof(SegmentedShape), typeof(AntSegmented),
            new FrameworkPropertyMetadata(SegmentedShape.Default, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty IsVerticalProperty = DependencyProperty.Register(
            nameof(IsVertical), typeof(bool), typeof(AntSegmented),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public static readonly DependencyProperty SegmentSizeProperty = DependencyProperty.Register(
            nameof(SegmentSize), typeof(AntSize), typeof(AntSegmented),
            new FrameworkPropertyMetadata(AntSize.Middle, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty ThumbBrushProperty = DependencyProperty.Register(
            nameof(ThumbBrush), typeof(Brush), typeof(AntSegmented),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ThumbCornerRadiusProperty = DependencyProperty.Register(
            nameof(ThumbCornerRadius), typeof(CornerRadius), typeof(AntSegmented),
            new FrameworkPropertyMetadata(new CornerRadius(5), FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ThumbMarginProperty = DependencyProperty.Register(
            nameof(ThumbMargin), typeof(Thickness), typeof(AntSegmented),
            new FrameworkPropertyMetadata(new Thickness(0), FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>选中滑块的填充色；为空时使用主题主色。</summary>
        public Brush? ThumbBrush { get => (Brush?)GetValue(ThumbBrushProperty); set => SetValue(ThumbBrushProperty, value); }
        /// <summary>选中滑块圆角，胶囊形态可设为足够大的值。</summary>
        public CornerRadius ThumbCornerRadius { get => (CornerRadius)GetValue(ThumbCornerRadiusProperty); set => SetValue(ThumbCornerRadiusProperty, value); }
        /// <summary>滑块相对分段项的四周内缩。</summary>
        public Thickness ThumbMargin { get => (Thickness)GetValue(ThumbMarginProperty); set => SetValue(ThumbMarginProperty, value); }

        private Border? _thumb;
        private TranslateTransform? _thumbTransform;
        private bool _thumbReady;
        private bool _updatingThumb;

        /// <summary>宽度撑满父容器（antd block）。</summary>
        public bool Block { get => (bool)GetValue(BlockProperty); set => SetValue(BlockProperty, value); }
        /// <summary>圆角形态（antd shape: default | round）。</summary>
        public SegmentedShape Shape { get => (SegmentedShape)GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
        /// <summary>纵向排列（antd vertical）。</summary>
        public bool IsVertical { get => (bool)GetValue(IsVerticalProperty); set => SetValue(IsVerticalProperty, value); }
        /// <summary>尺寸（antd size: large | middle | small）。</summary>
        public AntSize SegmentSize { get => (AntSize)GetValue(SegmentSizeProperty); set => SetValue(SegmentSizeProperty, value); }

        public AntSegmented()
        {
            SelectionMode = SelectionMode.Single;
            BorderThickness = new Thickness(0);
            SelectionChanged += (_, _) => UpdateThumb(true);
            Loaded += (_, _) =>
            {
                _thumbReady = true;
                UpdateThumb(false);
            };
            SizeChanged += (_, _) => UpdateThumb(false);
            ItemContainerGenerator.StatusChanged += (_, _) =>
            {
                if (ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
                    UpdateThumb(false);
            };
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _thumb = GetTemplateChild("PART_Thumb") as Border;
            if (_thumb == null) return;
            _thumbTransform = new TranslateTransform();
            _thumb.RenderTransform = _thumbTransform;
        }

        private void UpdateThumb(bool animate)
        {
            if (_thumb == null || _thumbTransform == null || _updatingThumb) return;
            _updatingThumb = true;
            try
            {
                UpdateThumbCore(animate);
            }
            finally
            {
                _updatingThumb = false;
            }
        }

        private void UpdateThumbCore(bool animate)
        {
            if (SelectedIndex < 0 ||
                ItemContainerGenerator.ContainerFromIndex(SelectedIndex) is not ListBoxItem item)
            {
                _thumb!.Visibility = Visibility.Collapsed;
                return;
            }

            if (item.ActualWidth <= 0 || item.ActualHeight <= 0)
            {
                UpdateLayout();
                if (item.ActualWidth <= 0 || item.ActualHeight <= 0) return;
            }

            if (_thumb!.Parent is not UIElement origin) return;

            Point p = item.TranslatePoint(new Point(0, 0), origin);
            Thickness margin = ThumbMargin;
            _thumb.Width = Math.Max(0, item.ActualWidth - margin.Left - margin.Right);
            _thumb.Height = Math.Max(0, item.ActualHeight - margin.Top - margin.Bottom);
            _thumb.Visibility = Visibility.Visible;

            if (!animate || !_thumbReady)
            {
                _thumbTransform!.BeginAnimation(TranslateTransform.XProperty, null);
                _thumbTransform.BeginAnimation(TranslateTransform.YProperty, null);
                _thumbTransform.X = p.X;
                _thumbTransform.Y = p.Y;
                return;
            }

            AnimateAxis(TranslateTransform.XProperty, _thumbTransform!.X, p.X);
            AnimateAxis(TranslateTransform.YProperty, _thumbTransform.Y, p.Y);
        }

        private void AnimateAxis(DependencyProperty property, double from, double to)
        {
            if (_thumbTransform == null) return;
            var animation = new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut },
            };
            _thumbTransform.BeginAnimation(property, animation);
        }
    }

    /// <summary>Segmented 圆角形态。</summary>
    public enum SegmentedShape
    {
        Default,
        Round,
    }

    /// <summary>antd Menu：纵向导航菜单。<para>English: WPF implementation of the antd Menu component.</para></summary>
    public class AntMenu : ListBox
    {
        public AntMenu()
        {
            SelectionMode = SelectionMode.Single;
            BorderThickness = new Thickness(0);
        }
    }

    /// <summary>antd Dropdown：点击触发器展开菜单浮层，选择后关闭。<para>English: WPF implementation of the antd Dropdown component.</para></summary>
    public class AntDropdown : ContentControl
    {
        public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
            nameof(ItemsSource), typeof(IEnumerable), typeof(AntDropdown), new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen), typeof(bool), typeof(AntDropdown),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
            nameof(Placement), typeof(PlacementMode), typeof(AntDropdown),
            new FrameworkPropertyMetadata(PlacementMode.Bottom));
        /// <summary>数据源。<para>English: Gets or sets the ItemsSource value.</para></summary>

        public IEnumerable? ItemsSource { get => (IEnumerable?)GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
        /// <summary>是否打开。<para>English: Gets or sets the IsOpen value.</para></summary>
        public bool IsOpen { get => (bool)GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
        /// <summary>弹出位置。<para>English: Gets or sets the Placement value.</para></summary>
        public PlacementMode Placement { get => (PlacementMode)GetValue(PlacementProperty); set => SetValue(PlacementProperty, value); }

        public event EventHandler? ItemSelected;

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (GetTemplateChild("PART_Trigger") is FrameworkElement trigger)
            {
                trigger.PreviewMouseLeftButtonUp += (_, _) => IsOpen = !IsOpen;
            }
            if (GetTemplateChild("PART_Popup") is Popup popup)
            {
                popup.Closed += (_, _) => IsOpen = false;
            }
            if (GetTemplateChild("PART_Menu") is AntMenu menu)
            {
                menu.SelectionChanged += (_, _) =>
                {
                    if (menu.SelectedItem is null) return;
                    IsOpen = false;
                    ItemSelected?.Invoke(this, EventArgs.Empty);
                };
            }
        }
    }
    /// <summary>antd Pagination：上一页 / 页码 / 下一页 + 总数。<para>English: WPF implementation of the antd Pagination component.</para></summary>
    public class AntPagination : Control
    {
        /// <summary>页码、每页条数或总数变化后触发。</summary>
        public event EventHandler? PageChanged;

        public static readonly DependencyProperty PageIndexProperty = DependencyProperty.Register(
            nameof(PageIndex), typeof(int), typeof(AntPagination),
            new FrameworkPropertyMetadata(1, FrameworkPropertyMetadataOptions.None, OnPageChanged, CoercePageIndex));

        public static readonly DependencyProperty PageSizeProperty = DependencyProperty.Register(
            nameof(PageSize), typeof(int), typeof(AntPagination),
            new FrameworkPropertyMetadata(10, FrameworkPropertyMetadataOptions.None, OnPageChanged, CoercePageSize));

        public static readonly DependencyProperty TotalProperty = DependencyProperty.Register(
            nameof(Total), typeof(int), typeof(AntPagination),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.None, OnPageChanged, CoerceTotal));

        public static readonly DependencyProperty PageCountProperty = DependencyProperty.Register(
            nameof(PageCount), typeof(int), typeof(AntPagination), new FrameworkPropertyMetadata(1));

        public static readonly DependencyProperty PagesProperty = DependencyProperty.Register(
            nameof(Pages), typeof(IEnumerable), typeof(AntPagination), new FrameworkPropertyMetadata(null));
        /// <summary>当前页码。<para>English: Gets or sets the PageIndex value.</para></summary>

        public int PageIndex { get => (int)GetValue(PageIndexProperty); set => SetValue(PageIndexProperty, value); }
        /// <summary>每页条数。<para>English: Gets or sets the PageSize value.</para></summary>
        public int PageSize { get => (int)GetValue(PageSizeProperty); set => SetValue(PageSizeProperty, value); }
        /// <summary>总数。<para>English: Gets or sets the Total value.</para></summary>
        public int Total { get => (int)GetValue(TotalProperty); set => SetValue(TotalProperty, value); }
        /// <summary>获取或设置 PageCount。<para>English: Gets or sets the PageCount value.</para></summary>
        public int PageCount { get => (int)GetValue(PageCountProperty); private set => SetValue(PageCountProperty, value); }
        /// <summary>获取或设置 Pages。<para>English: Gets or sets the Pages value.</para></summary>
        public IEnumerable? Pages { get => (IEnumerable?)GetValue(PagesProperty); private set => SetValue(PagesProperty, value); }

        private static object CoercePageIndex(DependencyObject d, object baseValue) => Math.Max(1, (int)baseValue);
        private static object CoercePageSize(DependencyObject d, object baseValue) => Math.Max(1, (int)baseValue);
        private static object CoerceTotal(DependencyObject d, object baseValue) => Math.Max(0, (int)baseValue);

        private static void OnPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var pager = (AntPagination)d;
            pager.RefreshPages();
            pager.PageChanged?.Invoke(pager, EventArgs.Empty);
        }

        private void RefreshPages()
        {
            int pageCount = Math.Max(1, (int)Math.Ceiling(Total / (double)Math.Max(1, PageSize)));
            PageCount = pageCount;
            if (PageIndex > pageCount)
            {
                SetCurrentValue(PageIndexProperty, pageCount);
                return;
            }

            var list = new List<int>();
            if (pageCount <= 7)
            {
                for (int i = 1; i <= pageCount; i++) list.Add(i);
            }
            else
            {
                // 中间窗口最多 5 个页码，末尾始终补上最后一页；窗口已经盖住尾页时不再重复追加
                int start = Math.Min(Math.Max(1, PageIndex - 2), Math.Max(1, pageCount - 4));
                for (int i = start; i < start + 5 && i <= pageCount; i++) list.Add(i);
                if (list[^1] != pageCount) list.Add(pageCount);
            }

            Pages = list;
            BuildPageButtons(list);
        }

        private void BuildPageButtons(List<int> pages)
        {
            if (GetTemplateChild("PART_PagesPanel") is not StackPanel panel) return;

            panel.Children.Clear();
            Brush primary = (Brush)FindResource("AntPrimaryBrush");
            Brush primaryBg = (Brush)FindResource("AntPrimaryBgBrush");
            Brush borderBrush = (Brush)FindResource("AntBorderBrush");
            Brush textBrush = (Brush)FindResource("AntTextBrush");
            Brush hoverBg = (Brush)FindResource("AntBgSpotlightBrush");

            foreach (int page in pages)
            {
                var text = new TextBlock
                {
                    Text = page.ToString(),
                    FontSize = 14,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                var item = new Border
                {
                    Width = 32,
                    Height = 32,
                    CornerRadius = new CornerRadius(4),
                    Margin = new Thickness(0, 0, 8, 0),
                    BorderThickness = new Thickness(1),
                    Background = Brushes.Transparent,
                    BorderBrush = borderBrush,
                    Cursor = Cursors.Hand,
                    Child = text
                };

                bool isCurrent = page == PageIndex;
                text.Foreground = isCurrent ? primary : textBrush;
                if (isCurrent)
                {
                    item.Background = primaryBg;
                    item.BorderBrush = primary;
                }

                int captured = page;
                item.MouseLeftButtonUp += (_, _) => PageIndex = captured;
                if (!isCurrent)
                {
                    item.MouseEnter += (_, _) =>
                    {
                        item.Background = hoverBg;
                        text.Foreground = primary;
                    };
                    item.MouseLeave += (_, _) =>
                    {
                        item.Background = Brushes.Transparent;
                        text.Foreground = textBrush;
                    };
                }

                panel.Children.Add(item);
            }
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            if (GetTemplateChild("PART_Prev") is ButtonBase prev)
            {
                prev.Click += (_, _) => { if (PageIndex > 1) PageIndex--; };
            }
            if (GetTemplateChild("PART_Next") is ButtonBase next)
            {
                next.Click += (_, _) => { if (PageIndex < PageCount) PageIndex++; };
            }
            RefreshPages();
        }
    }

    public enum FormLabelPlacement
    {
        Top,
        Left
    }

    /// <summary>antd Form：表单项容器。LabelPlacement / LabelWidth 会下发到每个子项。<para>English: WPF implementation of the antd Form component.</para></summary>
    public class AntForm : ItemsControl
    {
        public static readonly DependencyProperty LabelWidthProperty = DependencyProperty.Register(
            nameof(LabelWidth), typeof(double), typeof(AntForm),
            new FrameworkPropertyMetadata(96.0, FrameworkPropertyMetadataOptions.None, OnLayoutChanged));
        public static readonly DependencyProperty LabelPlacementProperty = DependencyProperty.Register(
            nameof(LabelPlacement), typeof(FormLabelPlacement), typeof(AntForm),
            new FrameworkPropertyMetadata(FormLabelPlacement.Top, FrameworkPropertyMetadataOptions.None, OnLayoutChanged));
        /// <summary>获取或设置 LabelWidth。<para>English: Gets or sets the LabelWidth value.</para></summary>

        public double LabelWidth { get => (double)GetValue(LabelWidthProperty); set => SetValue(LabelWidthProperty, value); }
        /// <summary>获取或设置 LabelPlacement。<para>English: Gets or sets the LabelPlacement value.</para></summary>
        public FormLabelPlacement LabelPlacement { get => (FormLabelPlacement)GetValue(LabelPlacementProperty); set => SetValue(LabelPlacementProperty, value); }

        private static void OnLayoutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntForm)d).ApplyToItems();

        /// <summary>容器生成时把表单级的布局属性写给每个子项。</summary>
        protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
        {
            base.PrepareContainerForItemOverride(element, item);
            ApplyToItem(element);
        }

        private void ApplyToItems()
        {
            for (var i = 0; i < Items.Count; i++)
            {
                ApplyToItem(ItemContainerGenerator.ContainerFromIndex(i));
            }
        }

        private void ApplyToItem(DependencyObject? element)
        {
            if (element is not AntFormItem item) return;
            item.LabelPlacement = LabelPlacement;
            item.LabelWidth = LabelWidth;
        }
    }

    /// <summary>antd Form.Item：标签 / 必填 / 控件 / 校验信息。<para>English: WPF implementation of the antd Form Item component.</para></summary>
    public class AntFormItem : ContentControl
    {
        public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(
            nameof(Label), typeof(string), typeof(AntFormItem), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty RequiredProperty = DependencyProperty.Register(
            nameof(Required), typeof(bool), typeof(AntFormItem), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty HelpTextProperty = DependencyProperty.Register(
            nameof(HelpText), typeof(string), typeof(AntFormItem), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty ValidateStatusProperty = DependencyProperty.Register(
            nameof(ValidateStatus), typeof(Status), typeof(AntFormItem), new FrameworkPropertyMetadata(Status.Default));
        public static readonly DependencyProperty LabelWidthProperty = DependencyProperty.Register(
            nameof(LabelWidth), typeof(double), typeof(AntFormItem), new FrameworkPropertyMetadata(96.0));
        public static readonly DependencyProperty LabelPlacementProperty = DependencyProperty.Register(
            nameof(LabelPlacement), typeof(FormLabelPlacement), typeof(AntFormItem), new FrameworkPropertyMetadata(FormLabelPlacement.Top));
        /// <summary>标签文字。<para>English: Gets or sets the Label value.</para></summary>

        public string Label { get => (string)GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
        /// <summary>是否必填。<para>English: Gets or sets the Required value.</para></summary>
        public bool Required { get => (bool)GetValue(RequiredProperty); set => SetValue(RequiredProperty, value); }
        /// <summary>帮助/错误文案。<para>English: Gets or sets the HelpText value.</para></summary>
        public string HelpText { get => (string)GetValue(HelpTextProperty); set => SetValue(HelpTextProperty, value); }
        /// <summary>校验状态。<para>English: Gets or sets the ValidateStatus value.</para></summary>
        public Status ValidateStatus { get => (Status)GetValue(ValidateStatusProperty); set => SetValue(ValidateStatusProperty, value); }
        /// <summary>获取或设置 LabelWidth。<para>English: Gets or sets the LabelWidth value.</para></summary>
        public double LabelWidth { get => (double)GetValue(LabelWidthProperty); set => SetValue(LabelWidthProperty, value); }
        /// <summary>获取或设置 LabelPlacement。<para>English: Gets or sets the LabelPlacement value.</para></summary>
        public FormLabelPlacement LabelPlacement { get => (FormLabelPlacement)GetValue(LabelPlacementProperty); set => SetValue(LabelPlacementProperty, value); }
    }
}
