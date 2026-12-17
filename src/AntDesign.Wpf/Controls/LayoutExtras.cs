using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AntDesign.Wpf
{
    /// <summary>antd Affix：滚动超过 OffsetTop 后把内容固定在视口顶部。<para>English: WPF implementation of the antd Affix component.</para></summary>
    public class AntAffix : ContentControl
    {
        public static readonly DependencyProperty OffsetTopProperty = DependencyProperty.Register(
            nameof(OffsetTop), typeof(double), typeof(AntAffix),
            new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsArrange));

        private ScrollViewer? _scroll;
        private FrameworkElement? _content;
        private double _initialViewportY;
        private double _initialScrollOffset;
        /// <summary>获取或设置 OffsetTop。<para>English: Gets or sets the OffsetTop value.</para></summary>

        public double OffsetTop
        {
            get => (double)GetValue(OffsetTopProperty);
            set => SetValue(OffsetTopProperty, value);
        }

        public AntAffix()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            Panel.SetZIndex(this, 1000);
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _content = GetTemplateChild("PART_Content") as FrameworkElement;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _scroll = FindScrollViewer(this);
            if (_scroll == null) return;
            _scroll.ScrollChanged -= OnScrollChanged;
            _scroll.ScrollChanged += OnScrollChanged;
            Dispatcher.BeginInvoke(new Action(ResetPosition), System.Windows.Threading.DispatcherPriority.Loaded);
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_scroll != null) _scroll.ScrollChanged -= OnScrollChanged;
        }

        private void ResetPosition()
        {
            if (_scroll == null) return;
            _initialViewportY = TransformToAncestor(_scroll).Transform(new Point(0, 0)).Y;
            _initialScrollOffset = _scroll.VerticalOffset;
            UpdateTransform();
        }

        private void OnScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            UpdateTransform();
        }

        private void UpdateTransform()
        {
            if (_scroll == null || _content == null) return;

            double viewportY = _initialViewportY - (_scroll.VerticalOffset - _initialScrollOffset);
            double shift = Math.Max(0, OffsetTop - viewportY);

            if (_content.RenderTransform is not TranslateTransform transform)
            {
                transform = new TranslateTransform();
                _content.RenderTransform = transform;
            }
            transform.Y = shift;
        }

        private static ScrollViewer? FindScrollViewer(DependencyObject start)
        {
            DependencyObject? current = start;
            while (current != null)
            {
                if (current is ScrollViewer viewer) return viewer;
                current = VisualTreeHelper.GetParent(current);
            }
            return null;
        }
    }
    /// <summary>锚点链接项：标题与目标元素<para>English: WPF implementation of the antd Anchor Link component.</para></summary>

    public class AntAnchorLink : INotifyPropertyChanged
    {
        private bool _isActive;

        public AntAnchorLink(string title, string targetName)
        {
            Title = title;
            TargetName = targetName;
        }

        public AntAnchorLink(string title, FrameworkElement target, int level = 0)
        {
            Title = title;
            Target = target;
            TargetName = target.Name ?? string.Empty;
            Level = level;
        }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>

        public string Title { get; }
        /// <summary>获取或设置 TargetName。<para>English: Gets or sets the TargetName value.</para></summary>
        public string TargetName { get; }
        /// <summary>获取或设置 Target。<para>English: Gets or sets the Target value.</para></summary>
        public FrameworkElement? Target { get; }
        /// <summary>获取或设置 Level。<para>English: Gets or sets the Level value.</para></summary>
        public int Level { get; }
        public Thickness TextMargin => new Thickness(10 + Level * 12, 5, 0, 5);
        public double LinkFontSize => Level == 0 ? 13 : 12;

        // 横向布局不使用层级缩进，改为左右等距留白
        public Thickness HorizontalTextMargin => new Thickness(14, 7, 14, 9);
        /// <summary>获取或设置 IsActive。<para>English: Gets or sets the IsActive value.</para></summary>

        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (_isActive == value) return;
                _isActive = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsActive)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    /// <summary>antd Anchor：点击锚点滚动到目标，滚动时自动高亮当前锚点。<para>English: WPF implementation of the antd Anchor component.</para></summary>
    public class AntAnchor : ItemsControl
    {
        public static readonly DependencyProperty LinksProperty = DependencyProperty.Register(
            nameof(Links), typeof(IEnumerable), typeof(AntAnchor),
            new FrameworkPropertyMetadata(null, OnLinksChanged));

        public static readonly DependencyProperty OffsetTopProperty = DependencyProperty.Register(
            nameof(OffsetTop), typeof(double), typeof(AntAnchor), new FrameworkPropertyMetadata(0d));

        /// <summary>antd Anchor 的 direction：Vertical（默认，左侧竖线）或 Horizontal（底部横线）。</summary>
        public static readonly DependencyProperty DirectionProperty = DependencyProperty.Register(
            nameof(Direction), typeof(Orientation), typeof(AntAnchor),
            new FrameworkPropertyMetadata(Orientation.Vertical));

        private ScrollViewer? _scroll;
        private readonly List<AntAnchorLink> _links = new();
        /// <summary>锚点链接集合。<para>English: Gets or sets the Links value.</para></summary>

        public IEnumerable? Links
        {
            get => (IEnumerable?)GetValue(LinksProperty);
            set => SetValue(LinksProperty, value);
        }
        /// <summary>获取或设置 OffsetTop。<para>English: Gets or sets the OffsetTop value.</para></summary>

        public double OffsetTop
        {
            get => (double)GetValue(OffsetTopProperty);
            set => SetValue(OffsetTopProperty, value);
        }
        /// <summary>方向。<para>English: Gets or sets the Direction value.</para></summary>

        public Orientation Direction
        {
            get => (Orientation)GetValue(DirectionProperty);
            set => SetValue(DirectionProperty, value);
        }

        public AntAnchor()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            AddHandler(PreviewMouseDownEvent, new System.Windows.Input.MouseButtonEventHandler(OnClick), true);
        }

        private static void OnLinksChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var anchor = (AntAnchor)d;
            anchor._links.Clear();
            if (e.NewValue is IEnumerable items)
            {
                foreach (object item in items)
                {
                    if (item is AntAnchorLink link) anchor._links.Add(link);
                }
            }
            anchor.ItemsSource = anchor._links;
            anchor._scroll = null;
            if (anchor.IsLoaded) anchor.UpdateActive();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _scroll = null;
            UpdateActive();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_scroll != null) _scroll.ScrollChanged -= OnScrollChanged;
        }

        private void OnClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ChangedButton != System.Windows.Input.MouseButton.Left) return;

            DependencyObject? current = e.OriginalSource as DependencyObject;
            while (current != null && current is not FrameworkElement { DataContext: AntAnchorLink })
            {
                current = VisualTreeHelper.GetParent(current);
            }
            if (current is not FrameworkElement element || element.DataContext is not AntAnchorLink link) return;
            Navigate(link);
            e.Handled = true;
        }

        private void Navigate(AntAnchorLink link)
        {
            FrameworkElement? target = ResolveTarget(link);
            if (target == null) return;
            ScrollViewer? scroll = EnsureScroll(target);
            if (scroll == null) return;

            double y = target.TransformToAncestor(scroll).Transform(new Point(0, 0)).Y;
            double destination = scroll.VerticalOffset + y - OffsetTop;
            scroll.ScrollToVerticalOffset(Math.Max(0, destination));
            if (link.IsActive) return;
            foreach (AntAnchorLink item in _links) item.IsActive = ReferenceEquals(item, link);
        }

        private ScrollViewer? EnsureScroll(FrameworkElement target)
        {
            if (_scroll != null) return _scroll;

            _scroll = FindScrollViewer(target);
            if (_scroll != null)
            {
                _scroll.ScrollChanged -= OnScrollChanged;
                _scroll.ScrollChanged += OnScrollChanged;
            }
            return _scroll;
        }

        private void OnScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            UpdateActive();
        }

        private void UpdateActive()
        {
            if (_scroll == null)
            {
                foreach (AntAnchorLink link in _links)
                {
                    FrameworkElement? target = ResolveTarget(link);
                    if (target != null && EnsureScroll(target) != null) break;
                }
            }
            if (_scroll == null) return;

            AntAnchorLink? active = null;
            bool atBottom = _scroll.ScrollableHeight <= 0.5 ||
                            _scroll.VerticalOffset >= _scroll.ScrollableHeight - 0.5;
            if (atBottom && _links.Count > 0 && ResolveTarget(_links[^1]) != null)
            {
                active = _links[^1];
            }
            else
            {
                foreach (AntAnchorLink link in _links)
                {
                    FrameworkElement? target = ResolveTarget(link);
                    if (target == null) continue;
                    double y = target.TransformToAncestor(_scroll).Transform(new Point(0, 0)).Y;
                    if (y <= OffsetTop + 4)
                    {
                        active = link;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            active ??= _links.Count > 0 ? _links[0] : null;
            foreach (AntAnchorLink link in _links)
            {
                link.IsActive = ReferenceEquals(link, active);
            }
        }

        private FrameworkElement? ResolveTarget(AntAnchorLink link)
        {
            if (link.Target != null) return link.Target;

            FrameworkElement? scope = this;
            while (scope != null && scope is not UserControl && scope is not Window)
            {
                scope = VisualTreeHelper.GetParent(scope) as FrameworkElement;
            }
            if (scope?.FindName(link.TargetName) is FrameworkElement target) return target;
            return Window.GetWindow(this)?.FindName(link.TargetName) as FrameworkElement;
        }

        private static ScrollViewer? FindScrollViewer(DependencyObject start)
        {
            DependencyObject? current = start;
            while (current != null)
            {
                if (current is ScrollViewer viewer) return viewer;
                current = VisualTreeHelper.GetParent(current);
            }
            return null;
        }
    }

    /// <summary>antd Masonry：按列高度均衡放置子项的真实瀑布流面板。<para>English: WPF implementation of the antd Masonry component.</para></summary>
    public class AntMasonry : Panel
    {
        public static readonly DependencyProperty ColumnsProperty = DependencyProperty.Register(
            nameof(Columns), typeof(int), typeof(AntMasonry),
            new FrameworkPropertyMetadata(3, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty GapProperty = DependencyProperty.Register(
            nameof(Gap), typeof(double), typeof(AntMasonry),
            new FrameworkPropertyMetadata(12d, FrameworkPropertyMetadataOptions.AffectsMeasure));
        /// <summary>获取或设置 Columns。<para>English: Gets or sets the Columns value.</para></summary>

        public int Columns
        {
            get => (int)GetValue(ColumnsProperty);
            set => SetValue(ColumnsProperty, value);
        }
        /// <summary>间隙。<para>English: Gets or sets the Gap value.</para></summary>

        public double Gap
        {
            get => (double)GetValue(GapProperty);
            set => SetValue(GapProperty, value);
        }

        private double _columnWidth;
        private readonly List<double> _columnHeights = new();

        protected override Size MeasureOverride(Size availableSize)
        {
            int columns = Math.Max(1, Columns);
            double gap = Math.Max(0, Gap);
            double width = double.IsInfinity(availableSize.Width)
                ? Math.Max(200, columns * 220 + gap * (columns - 1))
                : availableSize.Width;
            _columnWidth = Math.Max(0, (width - gap * (columns - 1)) / columns);

            _columnHeights.Clear();
            for (int i = 0; i < columns; i++) _columnHeights.Add(0);

            double tallest = 0;
            foreach (UIElement child in InternalChildren)
            {
                child.Measure(new Size(_columnWidth, double.PositiveInfinity));
                int shortest = 0;
                for (int i = 1; i < columns; i++)
                {
                    if (_columnHeights[i] < _columnHeights[shortest]) shortest = i;
                }
                _columnHeights[shortest] += child.DesiredSize.Height + gap;
                tallest = Math.Max(tallest, _columnHeights[shortest]);
            }

            return new Size(width, Math.Max(0, tallest - gap));
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            int columns = Math.Max(1, Columns);
            double gap = Math.Max(0, Gap);
            double width = Math.Max(0, (finalSize.Width - gap * (columns - 1)) / columns);

            var heights = new double[columns];
            foreach (UIElement child in InternalChildren)
            {
                int shortest = 0;
                for (int i = 1; i < columns; i++)
                {
                    if (heights[i] < heights[shortest]) shortest = i;
                }
                double height = child.DesiredSize.Height;
                child.Arrange(new Rect(shortest * (width + gap), heights[shortest], width, height));
                heights[shortest] += height + gap;
            }

            double total = 0;
            foreach (double h in heights) total = Math.Max(total, h);
            return new Size(finalSize.Width, Math.Max(0, total - gap));
        }
    }
}
