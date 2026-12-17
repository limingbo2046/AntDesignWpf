using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>antd Icon：按 antd 图标名渲染矢量图形（Outlined / Filled / TwoTone）。<para>English: WPF implementation of the antd Icon component.</para></summary>
    public class AntIcon : Control
    {
        /// <summary>antd 图标名，如 HomeOutlined / StarFilled / CheckCircleTwoTone。</summary>
        public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
            nameof(Icon), typeof(string), typeof(AntIcon), new FrameworkPropertyMetadata(string.Empty, OnIconChanged));

        /// <summary>双色图标的主色；为空时跟随 <see cref="Control.Foreground"/>。副色总是主色的 45% 透明版本，与 antd 一致。</summary>
        public static readonly DependencyProperty TwoToneColorProperty = DependencyProperty.Register(
            nameof(TwoToneColor), typeof(Brush), typeof(AntIcon), new FrameworkPropertyMetadata(null, OnBrushChanged));

        private static readonly DependencyPropertyKey IconGeometryPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(IconGeometry), typeof(Geometry), typeof(AntIcon), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty IconGeometryProperty = IconGeometryPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey SecondaryGeometryPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(SecondaryGeometry), typeof(Geometry), typeof(AntIcon), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty SecondaryGeometryProperty = SecondaryGeometryPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey IconRenderTransformPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(IconRenderTransform), typeof(Transform), typeof(AntIcon), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty IconRenderTransformProperty = IconRenderTransformPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey PrimaryBrushPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(PrimaryBrush), typeof(Brush), typeof(AntIcon), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty PrimaryBrushProperty = PrimaryBrushPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey SecondaryBrushPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(SecondaryBrush), typeof(Brush), typeof(AntIcon), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty SecondaryBrushProperty = SecondaryBrushPropertyKey.DependencyProperty;

        public static readonly DependencyProperty RotateProperty = DependencyProperty.Register(
            nameof(Rotate), typeof(double), typeof(AntIcon), new FrameworkPropertyMetadata(0d));

        public static readonly DependencyProperty IsSpinProperty = DependencyProperty.Register(
            nameof(IsSpin), typeof(bool), typeof(AntIcon), new FrameworkPropertyMetadata(false));
        /// <summary>图标。<para>English: Gets or sets the Icon value.</para></summary>

        public string Icon
        {
            get => (string)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }
        /// <summary>获取或设置 TwoToneColor。<para>English: Gets or sets the TwoToneColor value.</para></summary>

        public Brush? TwoToneColor
        {
            get => (Brush?)GetValue(TwoToneColorProperty);
            set => SetValue(TwoToneColorProperty, value);
        }

        /// <summary>主色层几何，模板据此绘制主色 Path。</summary>
        public Geometry? IconGeometry => (Geometry?)GetValue(IconGeometryProperty);

        /// <summary>双色图标的副色层几何；单色图标为 null。</summary>
        public Geometry? SecondaryGeometry => (Geometry?)GetValue(SecondaryGeometryProperty);

        /// <summary>把主/副两层几何映射到同一个 FontSize 方框的变换；两层共用，避免各自按包围盒拉伸而错位。</summary>
        public Transform? IconRenderTransform => (Transform?)GetValue(IconRenderTransformProperty);

        /// <summary>主色实际画刷：<see cref="TwoToneColor"/> 优先，否则 <see cref="Control.Foreground"/>。</summary>
        public Brush? PrimaryBrush => (Brush?)GetValue(PrimaryBrushProperty);

        /// <summary>副色画刷，恒为主色的 45% 透明版本。</summary>
        public Brush? SecondaryBrush => (Brush?)GetValue(SecondaryBrushProperty);

        private static void OnIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntIcon)d).ResolveIcon();

        private static void OnBrushChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntIcon)d).UpdateBrushes();

        /// <summary>静态旋转角度（度），对应 antd 的 rotate。</summary>
        public double Rotate
        {
            get => (double)GetValue(RotateProperty);
            set => SetValue(RotateProperty, value);
        }

        /// <summary>是否持续旋转，对应 antd 的 spin。</summary>
        public bool IsSpin
        {
            get => (bool)GetValue(IsSpinProperty);
            set => SetValue(IsSpinProperty, value);
        }

        public AntIcon()
        {
            Focusable = false;
            IsTabStop = false;
            HorizontalAlignment = HorizontalAlignment.Center;
            VerticalAlignment = VerticalAlignment.Center;
            // 资源字典要等控件进树后才能用 TryFindResource 查到
            Loaded += (_, __) => ResolveIcon();
            // Foreground 参与主色与副色推导
            System.ComponentModel.DependencyPropertyDescriptor
                .FromProperty(ForegroundProperty, typeof(Control))
                .AddValueChanged(this, (_, __) => UpdateBrushes());
        }

        private void ResolveIcon()
        {
            string name = Icon?.Trim() ?? string.Empty;
            if (name.StartsWith("AntIcon.", StringComparison.Ordinal))
            {
                name = name.Substring("AntIcon.".Length);
            }

            if (name.Length == 0)
            {
                SetValue(IconGeometryPropertyKey, null);
                SetValue(SecondaryGeometryPropertyKey, null);
                UpdateBrushes();
                return;
            }

            Geometry? primary = TryFindResource("AntIcon." + name) as Geometry;
            Geometry? secondary = null;
            if (primary is null)
            {
                primary = TryFindResource("AntIcon." + name + ".Primary") as Geometry;
                secondary = TryFindResource("AntIcon." + name + ".Secondary") as Geometry;
            }
            if (primary is null && !name.EndsWith("Outlined", StringComparison.Ordinal)
                                 && !name.EndsWith("Filled", StringComparison.Ordinal)
                                 && !name.EndsWith("TwoTone", StringComparison.Ordinal))
            {
                primary = TryFindResource("AntIcon." + name + "Outlined") as Geometry;
            }

            SetValue(IconGeometryPropertyKey, primary);
            SetValue(SecondaryGeometryPropertyKey, secondary);
            UpdateBrushes();
        }

        private void UpdateRenderTransform()
        {
            Geometry? primary = IconGeometry;
            if (primary is null)
            {
                SetValue(IconRenderTransformPropertyKey, null);
                return;
            }

            Rect bounds = primary.Bounds;
            if (SecondaryGeometry is not null)
            {
                bounds = Rect.Union(bounds, SecondaryGeometry.Bounds);
            }
            double size = FontSize;
            if (bounds.IsEmpty || bounds.Width <= 0 || bounds.Height <= 0 || size <= 0)
            {
                SetValue(IconRenderTransformPropertyKey, null);
                return;
            }

            double scale = Math.Min(size / bounds.Width, size / bounds.Height);
            double dx = (size - bounds.Width * scale) / 2 - bounds.X * scale;
            double dy = (size - bounds.Height * scale) / 2 - bounds.Y * scale;
            var transform = new MatrixTransform(new Matrix(scale, 0, 0, scale, dx, dy));
            transform.Freeze();
            SetValue(IconRenderTransformPropertyKey, transform);
        }

        private void UpdateBrushes()
        {
            Brush? primary = TwoToneColor ?? Foreground;
            SetValue(PrimaryBrushPropertyKey, primary);
            SetValue(SecondaryBrushPropertyKey, Fade(primary));
        }

        private static Brush? Fade(Brush? brush)
        {
            if (brush is null) { return null; }
            if (brush is SolidColorBrush solid)
            {
                var c = solid.Color;
                var faded = new SolidColorBrush(Color.FromArgb((byte)(c.A * 0.45), c.R, c.G, c.B));
                faded.Freeze();
                return faded;
            }
            var clone = brush.CloneCurrentValue();
            clone.Opacity = 0.45;
            clone.Freeze();
            return clone;
        }
    }

    /// <summary>antd Collapse 展开箭头的位置。</summary>
    public enum ExpandIconPosition
    {
        Start,
        End,
    }

    /// <summary>antd Collapse.Panel 的可折叠触发区域。</summary>
    public enum PanelCollapsible
    {
        Header,
        Icon,
        Disabled,
    }

    /// <summary>antd Collapse：折叠面板组；Accordion=True 时同时只展开一项。<para>English: WPF implementation of the antd Collapse component.</para></summary>
    public class AntCollapse : ItemsControl
    {
        public static readonly DependencyProperty AccordionProperty = DependencyProperty.Register(
            nameof(Accordion), typeof(bool), typeof(AntCollapse), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty IsBorderedProperty = DependencyProperty.Register(
            nameof(IsBordered), typeof(bool), typeof(AntCollapse), new FrameworkPropertyMetadata(true));
        public static readonly DependencyProperty IsGhostProperty = DependencyProperty.Register(
            nameof(IsGhost), typeof(bool), typeof(AntCollapse), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty CollapseSizeProperty = DependencyProperty.Register(
            nameof(CollapseSize), typeof(AntSize), typeof(AntCollapse), new FrameworkPropertyMetadata(AntSize.Middle));
        public static readonly DependencyProperty ExpandIconPositionProperty = DependencyProperty.Register(
            nameof(ExpandIconPosition), typeof(ExpandIconPosition), typeof(AntCollapse), new FrameworkPropertyMetadata(ExpandIconPosition.Start));

        public AntCollapse()
        {
            Loaded += (_, _) => UpdatePanelCorners();
        }
        /// <summary>获取或设置 Accordion。<para>English: Gets or sets the Accordion value.</para></summary>

        public bool Accordion { get => (bool)GetValue(AccordionProperty); set => SetValue(AccordionProperty, value); }        public bool IsBordered { get => (bool)GetValue(IsBorderedProperty); set => SetValue(IsBorderedProperty, value); }
        /// <summary>透明底、无边框（antd ghost）。</summary>
        public bool IsGhost { get => (bool)GetValue(IsGhostProperty); set => SetValue(IsGhostProperty, value); }
        /// <summary>获取或设置 CollapseSize。<para>English: Gets or sets the CollapseSize value.</para></summary>
        public AntSize CollapseSize { get => (AntSize)GetValue(CollapseSizeProperty); set => SetValue(CollapseSizeProperty, value); }
        /// <summary>展开箭头在标题行的位置（antd expandIconPosition）。</summary>
        public ExpandIconPosition ExpandIconPosition { get => (ExpandIconPosition)GetValue(ExpandIconPositionProperty); set => SetValue(ExpandIconPositionProperty, value); }

        protected override DependencyObject GetContainerForItemOverride() => new AntCollapsePanel();

        protected override bool IsItemItsOwnContainerOverride(object item) => item is AntCollapsePanel;

        protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
        {
            base.PrepareContainerForItemOverride(element, item);
            if (element is AntCollapsePanel panel) panel.Owner = this;
        }

        protected override void OnItemsChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            base.OnItemsChanged(e);
            Dispatcher.BeginInvoke(new Action(UpdatePanelCorners), DispatcherPriority.Loaded);
        }

        /// <summary>首面板 round 上角、末面板收起时 round 下角，让 hover 底色贴合外框圆角。</summary>
        internal void UpdatePanelCorners()
        {
            var count = Items.Count;
            for (var i = 0; i < count; i++)
            {
                var panel = Items[i] as AntCollapsePanel
                    ?? ItemContainerGenerator.ContainerFromIndex(i) as AntCollapsePanel;
                if (panel == null) continue;
                var top = i == 0 ? 6.0 : 0.0;
                var bottom = i == count - 1 && !panel.IsExpanded ? 6.0 : 0.0;
                panel.HeaderCornerRadius = new CornerRadius(top, top, bottom, bottom);
            }
        }

        internal void NotifyExpanded(AntCollapsePanel source)
        {
            if (!Accordion) return;
            foreach (var item in Items)
            {
                if (item is AntCollapsePanel panel && !ReferenceEquals(panel, source) && panel.IsExpanded)
                {
                    panel.IsExpanded = false;
                }
            }
        }
    }

    /// <summary>antd Collapse.Panel：标题行 + 可展开内容。<para>English: WPF implementation of the antd Collapse Panel component.</para></summary>
    public class AntCollapsePanel : HeaderedContentControl
    {
        public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register(
            nameof(IsExpanded), typeof(bool), typeof(AntCollapsePanel),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsExpandedChanged));
        public static readonly DependencyProperty ExtraProperty = DependencyProperty.Register(
            nameof(Extra), typeof(object), typeof(AntCollapsePanel), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty ShowArrowProperty = DependencyProperty.Register(
            nameof(ShowArrow), typeof(bool), typeof(AntCollapsePanel), new FrameworkPropertyMetadata(true));
        public static readonly DependencyProperty CollapsibleProperty = DependencyProperty.Register(
            nameof(Collapsible), typeof(PanelCollapsible), typeof(AntCollapsePanel), new FrameworkPropertyMetadata(PanelCollapsible.Header));
        public static readonly DependencyProperty ForceRenderProperty = DependencyProperty.Register(
            nameof(ForceRender), typeof(bool), typeof(AntCollapsePanel), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty HeaderCornerRadiusProperty = DependencyProperty.Register(
            nameof(HeaderCornerRadius), typeof(CornerRadius), typeof(AntCollapsePanel),
            new PropertyMetadata(new CornerRadius(0)));
        /// <summary>是否展开。<para>English: Gets or sets the IsExpanded value.</para></summary>

        public bool IsExpanded { get => (bool)GetValue(IsExpandedProperty); set => SetValue(IsExpandedProperty, value); }
        /// <summary>标题行右侧的额外内容（antd extra）。</summary>
        public object? Extra { get => GetValue(ExtraProperty); set => SetValue(ExtraProperty, value); }
        /// <summary>是否显示箭头。<para>English: Gets or sets the ShowArrow value.</para></summary>
        public bool ShowArrow { get => (bool)GetValue(ShowArrowProperty); set => SetValue(ShowArrowProperty, value); }
        /// <summary>可折叠的触发区域：标题 / 图标 / 禁用（antd collapsible）。</summary>
        public PanelCollapsible Collapsible { get => (PanelCollapsible)GetValue(CollapsibleProperty); set => SetValue(CollapsibleProperty, value); }
        /// <summary>收起时也保留内容实例（antd forceRender）。</summary>
        public bool ForceRender { get => (bool)GetValue(ForceRenderProperty); set => SetValue(ForceRenderProperty, value); }
        /// <summary>标题行 hover 背景的圆角；由所属 Collapse 按首/末面板设置。</summary>
        public CornerRadius HeaderCornerRadius { get => (CornerRadius)GetValue(HeaderCornerRadiusProperty); set => SetValue(HeaderCornerRadiusProperty, value); }

        internal AntCollapse? Owner { get; set; }

        private ToggleButton? _header;
        private FrameworkElement? _arrowHost;

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _header = GetTemplateChild("PART_Header") as ToggleButton;
            if (_header?.Template != null)
            {
                _header.ApplyTemplate();
                _arrowHost = _header.Template.FindName("ArrowHost", _header) as FrameworkElement;
            }
            PreviewMouseLeftButtonDown -= OnHeaderPreviewDown;
            PreviewMouseLeftButtonDown += OnHeaderPreviewDown;
        }

        /// <summary>Collapsible=Icon 时只有箭头能切换；标题与右侧 extra 点击不触发折叠。</summary>
        private void OnHeaderPreviewDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (Collapsible != PanelCollapsible.Icon) return;
            if (_arrowHost == null)
            {
                e.Handled = true;
                return;
            }
            Point position = e.GetPosition(_arrowHost);
            var bounds = new Rect(0, 0, _arrowHost.ActualWidth, _arrowHost.ActualHeight);
            if (!bounds.Contains(position)) e.Handled = true;
        }

        private static void OnIsExpandedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var panel = (AntCollapsePanel)d;
            if ((bool)e.NewValue) panel.Owner?.NotifyExpanded(panel);
            panel.Owner?.UpdatePanelCorners();
        }
    }

    /// <summary>antd Popover / Tooltip 的触发方式。</summary>
    public enum TriggerMode
    {
        Click,
        Hover,
        Focus,
        /// <summary>不响应鼠标/键盘，仅由 IsOpen 控制。</summary>
        Manual,
    }

    /// <summary>antd Popover 的 12 向停靠位置。</summary>
    public enum AntPopoverPlacement
    {
        TopLeft,
        Top,
        TopRight,
        LeftTop,
        Left,
        LeftBottom,
        RightTop,
        Right,
        RightBottom,
        BottomLeft,
        Bottom,
        BottomRight,
    }

    /// <summary>antd Popover：触发器展开的气泡卡片（点击 / 悬停 / 聚焦）。<para>English: WPF implementation of the antd Popover component.</para></summary>
    public class AntPopover : ContentControl
    {
        private DispatcherTimer? _hoverTimer;
        private DispatcherTimer? _closeTimer;
        private Border? _bubble;
        private Border? _trigger;
        private Popup? _popup;
        private Window? _manualHost;
        private System.Windows.Shapes.Path? _arrow;

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == ColorProperty) ApplyColor();
        }

        private void ApplyColor()
        {
            if (_bubble == null) return;
            if (Color is Brush brush) _bubble.SetCurrentValue(Border.BackgroundProperty, brush);
        }
        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(AntPopover), new FrameworkPropertyMetadata(string.Empty));

        public static readonly DependencyProperty PopoverContentProperty = DependencyProperty.Register(
            nameof(PopoverContent), typeof(object), typeof(AntPopover), new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty PopoverContentTemplateProperty = DependencyProperty.Register(
            nameof(PopoverContentTemplate), typeof(DataTemplate), typeof(AntPopover), new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen), typeof(bool), typeof(AntPopover),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                (d, e) => { ((AntPopover)d).UpdatePlacement(); Ant.SetPopoverActive((AntPopover)d, (bool)e.NewValue); }));

        public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
            nameof(Placement), typeof(AntPopoverPlacement), typeof(AntPopover),
            new FrameworkPropertyMetadata(AntPopoverPlacement.Top, (d, _) => ((AntPopover)d).UpdatePlacement()));
        public static readonly DependencyProperty TriggerProperty = DependencyProperty.Register(
            nameof(Trigger), typeof(TriggerMode), typeof(AntPopover), new FrameworkPropertyMetadata(TriggerMode.Hover));
        public static readonly DependencyProperty ShowArrowProperty = DependencyProperty.Register(
            nameof(ShowArrow), typeof(bool), typeof(AntPopover), new FrameworkPropertyMetadata(true));
        public static readonly DependencyProperty MouseEnterDelayProperty = DependencyProperty.Register(
            nameof(MouseEnterDelay), typeof(double), typeof(AntPopover), new FrameworkPropertyMetadata(0.1));
        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            nameof(Color), typeof(Brush), typeof(AntPopover), new FrameworkPropertyMetadata(null));
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>

        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>获取或设置 PopoverContent。<para>English: Gets or sets the PopoverContent value.</para></summary>
        public object? PopoverContent { get => GetValue(PopoverContentProperty); set => SetValue(PopoverContentProperty, value); }
        /// <summary>获取或设置 PopoverContentTemplate。<para>English: Gets or sets the PopoverContentTemplate value.</para></summary>
        public DataTemplate? PopoverContentTemplate { get => (DataTemplate?)GetValue(PopoverContentTemplateProperty); set => SetValue(PopoverContentTemplateProperty, value); }
        /// <summary>是否打开。<para>English: Gets or sets the IsOpen value.</para></summary>
        public bool IsOpen { get => (bool)GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
        /// <summary>弹出位置。<para>English: Gets or sets the Placement value.</para></summary>
        public AntPopoverPlacement Placement { get => (AntPopoverPlacement)GetValue(PlacementProperty); set => SetValue(PlacementProperty, value); }
        /// <summary>展开方式，默认悬停（与 antd 一致）。</summary>
        public TriggerMode Trigger { get => (TriggerMode)GetValue(TriggerProperty); set => SetValue(TriggerProperty, value); }
        /// <summary>是否显示箭头。<para>English: Gets or sets the ShowArrow value.</para></summary>
        public bool ShowArrow { get => (bool)GetValue(ShowArrowProperty); set => SetValue(ShowArrowProperty, value); }
        /// <summary>悬停模式下延迟多少秒展开（antd mouseEnterDelay）。</summary>
        public double MouseEnterDelay { get => (double)GetValue(MouseEnterDelayProperty); set => SetValue(MouseEnterDelayProperty, value); }
        /// <summary>颜色。<para>English: Gets or sets the Color value.</para></summary>
        public Brush? Color { get => (Brush?)GetValue(ColorProperty); set => SetValue(ColorProperty, value); }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _bubble = GetTemplateChild("PART_Bubble") as Border;
            _trigger = GetTemplateChild("PART_Trigger") as Border;
            _popup = GetTemplateChild("PART_Popup") as Popup;
            _arrow = GetTemplateChild("ArrowBottom") as System.Windows.Shapes.Path;
            ApplyColor();

            if (_trigger != null)
            {
                _trigger.SizeChanged -= OnTriggerSizeChanged;
                _trigger.SizeChanged += OnTriggerSizeChanged;
            }

            if (GetTemplateChild("PART_Trigger") is FrameworkElement trigger)
            {
                trigger.PreviewMouseLeftButtonUp += (_, _) =>
                {
                    if (Trigger == TriggerMode.Click) IsOpen = !IsOpen;
                };
                trigger.MouseEnter += (_, _) =>
                {
                    if (Trigger != TriggerMode.Hover) return;
                    _closeTimer?.Stop();
                    _hoverTimer?.Stop();
                    _hoverTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(Math.Max(0, MouseEnterDelay)) };
                    _hoverTimer.Tick += (_, _) => { _hoverTimer?.Stop(); IsOpen = true; };
                    _hoverTimer.Start();
                };
                trigger.MouseLeave += (_, _) =>
                {
                    if (Trigger != TriggerMode.Hover) return;
                    _hoverTimer?.Stop();
                    if (IsOpen) StartCloseWatch();
                };
                trigger.GotKeyboardFocus += (_, _) => { if (Trigger == TriggerMode.Focus) IsOpen = true; };
                trigger.LostKeyboardFocus += (_, _) =>
                {
                    if (Trigger == TriggerMode.Focus) IsOpen = false;
                };
            }
            if (_popup != null)
            {
                _popup.Closed += (_, _) => { _closeTimer?.Stop(); DetachManualHost(); IsOpen = false; };
                _popup.Opened -= OnPopupOpened;
                _popup.Opened += OnPopupOpened;
            }
            UpdatePlacement();
        }

        private void OnTriggerSizeChanged(object sender, SizeChangedEventArgs e) => UpdatePlacement();

        /// <summary>悬停展开后轮询鼠标位置：仍在触发器或气泡内就保持，离开才关闭。</summary>
        private void StartCloseWatch()
        {
            _closeTimer ??= new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
            _closeTimer.Tick -= OnCloseWatchTick;
            _closeTimer.Tick += OnCloseWatchTick;
            _closeTimer.Start();
        }

        private void OnCloseWatchTick(object? sender, EventArgs e)
        {
            if (!IsOpen || Trigger != TriggerMode.Hover)
            {
                _closeTimer?.Stop();
                return;
            }
            if (IsPointerInside(_trigger) || (_popup?.Child is FrameworkElement child && IsPointerInside(child)))
            {
                return;
            }
            _closeTimer?.Stop();
            IsOpen = false;
        }

        private static bool IsPointerInside(FrameworkElement? element)
        {
            if (element == null || !element.IsVisible) return false;
            var p = Mouse.GetPosition(element);
            return p.X >= 0 && p.Y >= 0 && p.X <= element.ActualWidth && p.Y <= element.ActualHeight;
        }

        private void OnPopupOpened(object? sender, EventArgs e)
        {
            if (Trigger == TriggerMode.Hover) StartCloseWatch();
            if (Trigger == TriggerMode.Manual) AttachManualHost();
            Dispatcher.BeginInvoke(new Action(UpdatePlacement), DispatcherPriority.Loaded);
        }

        /// <summary>Manual 模式下 Popup 不在主窗口视觉树里，StaysOpen 无法可靠收到外部点击，改为监听宿主窗口的 PreviewMouseDown。</summary>
        private void AttachManualHost()
        {
            if (_trigger == null) return;
            var window = Window.GetWindow(_trigger);
            if (window == null || window == _manualHost) return;
            DetachManualHost();
            _manualHost = window;
            window.PreviewMouseDown += OnManualHostMouseDown;
            window.Deactivated += OnManualHostDeactivated;
        }

        private void DetachManualHost()
        {
            if (_manualHost == null) return;
            _manualHost.PreviewMouseDown -= OnManualHostMouseDown;
            _manualHost.Deactivated -= OnManualHostDeactivated;
            _manualHost = null;
        }

        private void OnManualHostMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!IsOpen || IsPointerOverTriggerOrBubble) return;
            IsOpen = false;
        }

        private void OnManualHostDeactivated(object? sender, EventArgs e)
        {
            if (Trigger == TriggerMode.Manual) IsOpen = false;
        }

        /// <summary>按 12 向 placement 计算相对触发器的偏移，角对齐用 Popup.Relative 自行换算。</summary>
        private void UpdatePlacement()
        {
            if (_popup == null || _trigger == null) return;
            if (_popup.Child is not FrameworkElement) return;

            _popup.Placement = PlacementMode.Custom;
            _popup.CustomPopupPlacementCallback = PlacePopup;
            _popup.PlacementTarget = _trigger;
            _popup.HorizontalOffset = 0;
            _popup.VerticalOffset = 0;
            UpdateArrow(Placement);
        }

        /// <summary>Custom 回调直接拿到弹层与目标的尺寸，按 12 向计算左上角坐标。</summary>
        private CustomPopupPlacement[] PlacePopup(Size popupSize, Size targetSize, Point offset)
        {
            const double margin = 16d;
            const double gap = 14d;
            var pw = popupSize.Width;
            var ph = popupSize.Height;
            var tw = targetSize.Width;
            var th = targetSize.Height;

            double x, y;
            switch (Placement)
            {
                case AntPopoverPlacement.TopLeft:
                    x = -margin;
                    y = -gap - ph - margin - 5;
                    break;
                case AntPopoverPlacement.Top:
                    x = (tw - pw) / 2 - margin;
                    y = -gap - ph - margin - 5;
                    break;
                case AntPopoverPlacement.TopRight:
                    x = tw - pw - margin;
                    y = -gap - ph - margin - 5;
                    break;
                case AntPopoverPlacement.LeftTop:
                    x = -gap - pw - margin - 8;
                    y = (th - ph) / 2 - margin;
                    break;
                case AntPopoverPlacement.Left:
                    x = -gap - pw - margin - 8;
                    y = (th - ph) / 2 - margin;
                    break;
                case AntPopoverPlacement.LeftBottom:
                    x = -gap - pw - margin - 8;
                    y = (th - ph) / 2 - margin;
                    break;
                case AntPopoverPlacement.RightTop:
                    x = tw + gap - margin + 4;
                    y = (th - ph) / 2 - margin;
                    break;
                case AntPopoverPlacement.Right:
                    x = tw + gap - margin + 4;
                    y = (th - ph) / 2 - margin;
                    break;
                case AntPopoverPlacement.RightBottom:
                    x = tw + gap - margin + 4;
                    y = (th - ph) / 2 - margin;
                    break;
                case AntPopoverPlacement.BottomLeft:
                    x = -margin;
                    y = th + gap - margin - 7;
                    break;
                case AntPopoverPlacement.BottomRight:
                    x = tw - pw - margin;
                    y = th + gap - margin - 7;
                    break;
                default:
                    x = (tw - pw) / 2 - margin;
                    y = th + gap - margin - 7;
                    break;
            }
            return new[] { new CustomPopupPlacement(new Point(x, y), PopupPrimaryAxis.None) };
        }

        /// <summary>鼠标当前是否停在触发器或气泡内容上，供外部手动控制的开合逻辑复用。</summary>
        public bool IsPointerOverTriggerOrBubble =>
            IsPointerInside(_trigger) || (_popup?.Child is FrameworkElement child && IsPointerInside(child));

        private void UpdateArrow(AntPopoverPlacement placement)
        {
            if (_arrow == null) return;
            _arrow.Stretch = Stretch.Fill;
            _arrow.RenderTransform = Transform.Identity;
            _arrow.Stroke = TryFindResource("AntBorderSecondaryBrush") as Brush;
            _arrow.StrokeThickness = 1;
            switch (placement)
            {
                case AntPopoverPlacement.TopLeft:
                case AntPopoverPlacement.Top:
                case AntPopoverPlacement.TopRight:
                    _arrow.Width = 16;
                    _arrow.Height = 8;
                    _arrow.Data = Geometry.Parse("M 0,0 L 8,8 L 16,0 Z");
                    _arrow.HorizontalAlignment = HorizontalAlignment.Center;
                    _arrow.VerticalAlignment = VerticalAlignment.Bottom;
                    _arrow.Margin = new Thickness(0, 0, 0, -8);
                    break;
                case AntPopoverPlacement.BottomLeft:
                case AntPopoverPlacement.Bottom:
                case AntPopoverPlacement.BottomRight:
                    _arrow.Width = 12;
                    _arrow.Height = 5;
                    _arrow.Data = Geometry.Parse("M 0,5 L 6,0 L 12,5 Z");
                    _arrow.HorizontalAlignment = HorizontalAlignment.Center;
                    _arrow.VerticalAlignment = VerticalAlignment.Top;
                    _arrow.Margin = new Thickness(0, -5, 0, 0);
                    break;
                case AntPopoverPlacement.LeftTop:
                case AntPopoverPlacement.Left:
                case AntPopoverPlacement.LeftBottom:
                    _arrow.Width = 10;
                    _arrow.Height = 16;
                    _arrow.Data = Geometry.Parse("M 0,0 L 10,8 L 0,16 Z");
                    _arrow.HorizontalAlignment = HorizontalAlignment.Right;
                    _arrow.VerticalAlignment = VerticalAlignment.Center;
                    _arrow.RenderTransform = new TranslateTransform(0, -3);
                    _arrow.Margin = new Thickness(0, 0, -10, 0);
                    break;
                default:
                    _arrow.Width = 10;
                    _arrow.Height = 16;
                    _arrow.Data = Geometry.Parse("M 10,0 L 0,8 L 10,16 Z");
                    _arrow.HorizontalAlignment = HorizontalAlignment.Left;
                    _arrow.VerticalAlignment = VerticalAlignment.Center;
                    _arrow.RenderTransform = new TranslateTransform(0, -3);
                    _arrow.Margin = new Thickness(-10, 0, 0, 0);
                    break;
            }
        }
    }
    /// <summary>antd Card：头部 / 额外区 / 内容 / 悬浮抬起。<para>English: WPF implementation of the antd Card component.</para></summary>
    public class AntCard : ContentControl
    {
        public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
            nameof(Header), typeof(object), typeof(AntCard), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty ExtraProperty = DependencyProperty.Register(
            nameof(Extra), typeof(object), typeof(AntCard), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty IsHoverableProperty = DependencyProperty.Register(
            nameof(IsHoverable), typeof(bool), typeof(AntCard), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty IsBorderedProperty = DependencyProperty.Register(
            nameof(IsBordered), typeof(bool), typeof(AntCard), new FrameworkPropertyMetadata(true));
        public static readonly DependencyProperty HeaderDividerProperty = DependencyProperty.Register(
            nameof(HeaderDivider), typeof(bool), typeof(AntCard), new FrameworkPropertyMetadata(true));
        public static readonly DependencyProperty CoverProperty = DependencyProperty.Register(
            nameof(Cover), typeof(object), typeof(AntCard), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty ActionsProperty = DependencyProperty.Register(
            nameof(Actions), typeof(IEnumerable), typeof(AntCard), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty CardSizeProperty = DependencyProperty.Register(
            nameof(CardSize), typeof(AntSize), typeof(AntCard), new FrameworkPropertyMetadata(AntSize.Middle));
        public static readonly DependencyProperty IsLoadingProperty = DependencyProperty.Register(
            nameof(IsLoading), typeof(bool), typeof(AntCard), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty IsInnerProperty = DependencyProperty.Register(
            nameof(IsInner), typeof(bool), typeof(AntCard), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty IsGlowProperty = DependencyProperty.Register(
            nameof(IsGlow), typeof(bool), typeof(AntCard), new FrameworkPropertyMetadata(false));
        /// <summary>头部内容。<para>English: Gets or sets the Header value.</para></summary>

        public object? Header { get => GetValue(HeaderProperty); set => SetValue(HeaderProperty, value); }
        /// <summary>右上角操作区。<para>English: Gets or sets the Extra value.</para></summary>
        public object? Extra { get => GetValue(ExtraProperty); set => SetValue(ExtraProperty, value); }
        /// <summary>悬停是否浮起。<para>English: Gets or sets the IsHoverable value.</para></summary>
        public bool IsHoverable { get => (bool)GetValue(IsHoverableProperty); set => SetValue(IsHoverableProperty, value); }
        /// <summary>是否显示边框。<para>English: Gets or sets the IsBordered value.</para></summary>
        public bool IsBordered { get => (bool)GetValue(IsBorderedProperty); set => SetValue(IsBorderedProperty, value); }
        /// <summary>获取或设置 HeaderDivider。<para>English: Gets or sets the HeaderDivider value.</para></summary>
        public bool HeaderDivider { get => (bool)GetValue(HeaderDividerProperty); set => SetValue(HeaderDividerProperty, value); }
        /// <summary>封面区，置于头部之上（antd cover）。</summary>
        public object? Cover { get => GetValue(CoverProperty); set => SetValue(CoverProperty, value); }
        /// <summary>底部操作区，按等分排布（antd actions）。</summary>
        public IEnumerable? Actions { get => (IEnumerable?)GetValue(ActionsProperty); set => SetValue(ActionsProperty, value); }
        /// <summary>获取或设置 CardSize。<para>English: Gets or sets the CardSize value.</para></summary>
        public AntSize CardSize { get => (AntSize)GetValue(CardSizeProperty); set => SetValue(CardSizeProperty, value); }
        /// <summary>骨架加载态（antd loading）。</summary>
        public bool IsLoading { get => (bool)GetValue(IsLoadingProperty); set => SetValue(IsLoadingProperty, value); }
        /// <summary>内嵌卡片（antd type=inner）：更浅的底色与更小的内边距。</summary>
        public bool IsInner { get => (bool)GetValue(IsInnerProperty); set => SetValue(IsInnerProperty, value); }
        /// <summary>霓虹灯光卡片：深色底 + 渐变描边与外部辉光。</summary>
        public bool IsGlow { get => (bool)GetValue(IsGlowProperty); set => SetValue(IsGlowProperty, value); }

        public AntCard()
        {
            Padding = new Thickness(24);
        }
    }

    /// <summary>卡片元信息：头像、标题与描述<para>English: WPF implementation of the antd Card Meta component.</para></summary>
    [ContentProperty(nameof(Title))]
    public class AntCardMeta : Control
    {
        public static readonly DependencyProperty AvatarProperty = DependencyProperty.Register(
            nameof(Avatar), typeof(object), typeof(AntCardMeta), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(object), typeof(AntCardMeta), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(
            nameof(Description), typeof(object), typeof(AntCardMeta), new FrameworkPropertyMetadata(null));
        /// <summary>头像。<para>English: Gets or sets the Avatar value.</para></summary>

        public object? Avatar { get => GetValue(AvatarProperty); set => SetValue(AvatarProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public object? Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>描述文字。<para>English: Gets or sets the Description value.</para></summary>
        public object? Description { get => GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }
    }

    /// <summary>标签：语义色、自定义色、可关闭<para>English: WPF implementation of the antd Tag component.</para></summary>
    [ContentProperty(nameof(Content))]
    public class AntTag : Control
    {
        /// <summary>无障碍：标签向读屏软件暴露「Text + 标签内容」。</summary>
        protected override System.Windows.Automation.Peers.AutomationPeer OnCreateAutomationPeer() =>
            new AntAutomationPeer(this);

        public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
            nameof(Content), typeof(object), typeof(AntTag), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            nameof(Color), typeof(TagColor), typeof(AntTag), new FrameworkPropertyMetadata(TagColor.Default));
        public static readonly DependencyProperty IsBorderedProperty = DependencyProperty.Register(
            nameof(IsBordered), typeof(bool), typeof(AntTag), new FrameworkPropertyMetadata(true));
        public static readonly DependencyProperty IsClosableProperty = DependencyProperty.Register(
            nameof(IsClosable), typeof(bool), typeof(AntTag), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
            nameof(Icon), typeof(string), typeof(AntTag), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty CustomColorProperty = DependencyProperty.Register(
            nameof(CustomColor), typeof(string), typeof(AntTag),
            new FrameworkPropertyMetadata(string.Empty, (d, _) => ((AntTag)d).ApplyCustomColor()));
        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size), typeof(AntSize), typeof(AntTag), new FrameworkPropertyMetadata(AntSize.Middle));
        /// <summary>内容。<para>English: Gets or sets the Content value.</para></summary>

        public object? Content { get => GetValue(ContentProperty); set => SetValue(ContentProperty, value); }
        /// <summary>颜色。<para>English: Gets or sets the Color value.</para></summary>
        public TagColor Color { get => (TagColor)GetValue(ColorProperty); set => SetValue(ColorProperty, value); }
        /// <summary>是否显示边框。<para>English: Gets or sets the IsBordered value.</para></summary>
        public bool IsBordered { get => (bool)GetValue(IsBorderedProperty); set => SetValue(IsBorderedProperty, value); }
        /// <summary>是否可关闭。<para>English: Gets or sets the IsClosable value.</para></summary>
        public bool IsClosable { get => (bool)GetValue(IsClosableProperty); set => SetValue(IsClosableProperty, value); }
        /// <summary>前置 antd 图标名（antd icon）。</summary>
        public string Icon { get => (string)GetValue(IconProperty); set => SetValue(IconProperty, value); }
        /// <summary>自定义颜色（#RRGGBB），优先于预设 Color；对应 antd 直接传颜色字符串。</summary>
        public string CustomColor { get => (string)GetValue(CustomColorProperty); set => SetValue(CustomColorProperty, value); }
        /// <summary>尺寸。<para>English: Gets or sets the Size value.</para></summary>
        public AntSize Size { get => (AntSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

        public event EventHandler? Closed;

        internal void RaiseClosed() => Closed?.Invoke(this, EventArgs.Empty);

        /// <summary>把 #RRGGBB 换成 antd 的浅底 + 同色描边 + 同色文字。</summary>
        private void ApplyCustomColor()
        {
            var text = CustomColor;
            if (string.IsNullOrWhiteSpace(text)) return;
            try
            {
                var color = (System.Windows.Media.Color)ColorConverter.ConvertFromString(text);
                var tint = System.Windows.Media.Color.FromArgb(0x1F, color.R, color.G, color.B);
                SetCurrentValue(BackgroundProperty, new SolidColorBrush(tint));
                SetCurrentValue(BorderBrushProperty, new SolidColorBrush(color));
                SetCurrentValue(ForegroundProperty, new SolidColorBrush(color));
            }
            catch (FormatException)
            {
                // 非法颜色串直接忽略，保持预设色
            }
        }

        public AntTag()
        {
            Loaded += (_, _) => ApplyCustomColor();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            if (GetTemplateChild("PART_Close") is FrameworkElement close)
            {
                close.MouseLeftButtonUp += (_, _) =>
                {
                    Visibility = Visibility.Collapsed;
                    RaiseClosed();
                };
            }
        }
    }

    /// <summary>可选择标签：点击切换选中态<para>English: WPF implementation of the antd Checkable Tag component.</para></summary>
    [ContentProperty(nameof(Content))]
    public class AntCheckableTag : Control
    {
        public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
            nameof(Content), typeof(object), typeof(AntCheckableTag), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.Register(
            nameof(IsChecked), typeof(bool), typeof(AntCheckableTag),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        /// <summary>内容。<para>English: Gets or sets the Content value.</para></summary>

        public object? Content { get => GetValue(ContentProperty); set => SetValue(ContentProperty, value); }
        /// <summary>是否选中。<para>English: Gets or sets the IsChecked value.</para></summary>
        public bool IsChecked { get => (bool)GetValue(IsCheckedProperty); set => SetValue(IsCheckedProperty, value); }

        public event EventHandler? CheckedChanged;

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            MouseLeftButtonUp += (_, _) =>
            {
                IsChecked = !IsChecked;
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            };
        }
    }

    /// <summary>antd Alert：四种类型 + 描述 + 可关闭。<para>English: WPF implementation of the antd Alert component.</para></summary>
    public class AntAlert : Control
    {
        public static readonly DependencyProperty TypeProperty = DependencyProperty.Register(
            nameof(Type), typeof(AlertType), typeof(AntAlert), new FrameworkPropertyMetadata(AlertType.Info));
        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(AntAlert), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(
            nameof(Description), typeof(string), typeof(AntAlert), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty IsClosableProperty = DependencyProperty.Register(
            nameof(IsClosable), typeof(bool), typeof(AntAlert), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty ShowIconProperty = DependencyProperty.Register(
            nameof(ShowIcon), typeof(bool), typeof(AntAlert), new FrameworkPropertyMetadata(true));
        public static readonly DependencyProperty BannerProperty = DependencyProperty.Register(
            nameof(Banner), typeof(bool), typeof(AntAlert), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty ActionProperty = DependencyProperty.Register(
            nameof(Action), typeof(object), typeof(AntAlert), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty CloseTextProperty = DependencyProperty.Register(
            nameof(CloseText), typeof(string), typeof(AntAlert), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
            nameof(Icon), typeof(string), typeof(AntAlert), new FrameworkPropertyMetadata(string.Empty));
        /// <summary>类型。<para>English: Gets or sets the Type value.</para></summary>

        public AlertType Type { get => (AlertType)GetValue(TypeProperty); set => SetValue(TypeProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>描述文字。<para>English: Gets or sets the Description value.</para></summary>
        public string Description { get => (string)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }
        /// <summary>是否可关闭。<para>English: Gets or sets the IsClosable value.</para></summary>
        public bool IsClosable { get => (bool)GetValue(IsClosableProperty); set => SetValue(IsClosableProperty, value); }
        /// <summary>是否显示图标。<para>English: Gets or sets the ShowIcon value.</para></summary>
        public bool ShowIcon { get => (bool)GetValue(ShowIconProperty); set => SetValue(ShowIconProperty, value); }
        /// <summary>横幅形态：无圆角、无边框、浅底满宽（antd banner）。</summary>
        public bool Banner { get => (bool)GetValue(BannerProperty); set => SetValue(BannerProperty, value); }
        /// <summary>右侧操作区内容（antd action）。</summary>
        public object? Action { get => GetValue(ActionProperty); set => SetValue(ActionProperty, value); }
        /// <summary>关闭区文字，留空显示 ✕（antd closeText）。</summary>
        public string CloseText { get => (string)GetValue(CloseTextProperty); set => SetValue(CloseTextProperty, value); }
        /// <summary>自定义图标字符，留空按类型显示（antd icon）。</summary>
        public string Icon { get => (string)GetValue(IconProperty); set => SetValue(IconProperty, value); }

        public event EventHandler? Closed;

        internal void RaiseClosed() => Closed?.Invoke(this, EventArgs.Empty);

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _closeText = GetTemplateChild("PART_Close") as TextBlock;
            if (GetTemplateChild("IconText") is TextBlock iconText && !string.IsNullOrEmpty(Icon))
            {
                iconText.Text = Icon;
            }
            UpdateCloseText();
            if (_closeText != null)
            {
                _closeText.MouseLeftButtonUp += (_, _) =>
                {
                    Visibility = Visibility.Collapsed;
                    RaiseClosed();
                };
            }
        }

        private TextBlock? _closeText;

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == CloseTextProperty) UpdateCloseText();
        }

        private void UpdateCloseText()
        {
            if (_closeText != null) _closeText.Text = string.IsNullOrEmpty(CloseText) ? "✕" : CloseText;
        }
    }

    /// <summary>antd Avatar：圆形/方形、图片/文字/图标。<para>English: WPF implementation of the antd Avatar component.</para></summary>
    public class AntAvatar : Control
    {
        public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
            nameof(Source), typeof(ImageSource), typeof(AntAvatar), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
            nameof(Content), typeof(object), typeof(AntAvatar), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
            nameof(Icon), typeof(string), typeof(AntAvatar), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty AltProperty = DependencyProperty.Register(
            nameof(Alt), typeof(string), typeof(AntAvatar), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty ShapeProperty = DependencyProperty.Register(
            nameof(Shape), typeof(AvatarShape), typeof(AntAvatar), new FrameworkPropertyMetadata(AvatarShape.Circle));
        public static readonly DependencyProperty AvatarSizeProperty = DependencyProperty.Register(
            nameof(AvatarSize), typeof(double), typeof(AntAvatar), new FrameworkPropertyMetadata(32.0));
        public static readonly DependencyProperty GapProperty = DependencyProperty.Register(
            nameof(Gap), typeof(double), typeof(AntAvatar), new FrameworkPropertyMetadata(4.0));

        /// <summary>开启后按宿主窗口宽度套 antd 断点自动改 AvatarSize（576/768/992/1200/1600）。</summary>
        public static readonly DependencyProperty ResponsiveProperty = DependencyProperty.Register(
            nameof(Responsive), typeof(bool), typeof(AntAvatar), new FrameworkPropertyMetadata(false));

        private static readonly DependencyPropertyKey IconSizePropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(IconSize), typeof(double), typeof(AntAvatar), new FrameworkPropertyMetadata(18.0));
        public static readonly DependencyProperty IconSizeProperty = IconSizePropertyKey.DependencyProperty;

        /// <summary>图标字号，随 AvatarSize 缩放（40 → 18，64 → 29）。</summary>
        public double IconSize => (double)GetValue(IconSizeProperty);

        private static readonly DependencyPropertyKey TextContentPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(TextContent), typeof(string), typeof(AntAvatar), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty TextContentProperty = TextContentPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey IsTextContentPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(IsTextContent), typeof(bool), typeof(AntAvatar), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty IsTextContentProperty = IsTextContentPropertyKey.DependencyProperty;

        /// <summary>字符型内容（模板用独立 TextBlock 渲染，便于自动换行缩字号）。</summary>
        public string TextContent => (string)GetValue(TextContentProperty);
        /// <summary>当前 Content 是否为字符串；为 true 时模板隐藏 ContentPresenter、显示 TextBlock。</summary>
        public bool IsTextContent => (bool)GetValue(IsTextContentProperty);
        /// <summary>图片源。<para>English: Gets or sets the Source value.</para></summary>

        public ImageSource? Source { get => (ImageSource?)GetValue(SourceProperty); set => SetValue(SourceProperty, value); }
        /// <summary>内容。<para>English: Gets or sets the Content value.</para></summary>
        public object? Content { get => GetValue(ContentProperty); set => SetValue(ContentProperty, value); }
        /// <summary>antd 图标名（如 UserOutlined），无 Source / Content 时显示。</summary>
        public string Icon { get => (string)GetValue(IconProperty); set => SetValue(IconProperty, value); }
        /// <summary>图片的替代文本，与 antd alt 一致。</summary>
        public string Alt { get => (string)GetValue(AltProperty); set => SetValue(AltProperty, value); }
        /// <summary>形状。<para>English: Gets or sets the Shape value.</para></summary>
        public AvatarShape Shape { get => (AvatarShape)GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
        /// <summary>获取或设置 AvatarSize。<para>English: Gets or sets the AvatarSize value.</para></summary>
        public double AvatarSize { get => (double)GetValue(AvatarSizeProperty); set => SetValue(AvatarSizeProperty, value); }
        /// <summary>文字水平方向的额外留白，与 antd gap 语义一致。</summary>
        public double Gap { get => (double)GetValue(GapProperty); set => SetValue(GapProperty, value); }
        /// <summary>按窗口宽度自动调整尺寸（antd 响应式头像）。</summary>
        public bool Responsive { get => (bool)GetValue(ResponsiveProperty); set => SetValue(ResponsiveProperty, value); }

        public AntAvatar()
        {
            FontSize = 14;
            Loaded += (_, _) => AttachResponsive();
            Unloaded += (_, _) => DetachResponsive();
        }

        private Window? _responsiveWindow;

        private void AttachResponsive()
        {
            DetachResponsive();
            if (!Responsive) return;
            var host = Window.GetWindow(this);
            if (host == null) return;
            _responsiveWindow = host;
            host.SizeChanged += OnResponsiveHostSizeChanged;
            ApplyResponsive(host.ActualWidth);
        }

        private void DetachResponsive()
        {
            if (_responsiveWindow != null)
                _responsiveWindow.SizeChanged -= OnResponsiveHostSizeChanged;
            _responsiveWindow = null;
        }

        private void OnResponsiveHostSizeChanged(object sender, SizeChangedEventArgs e)
            => ApplyResponsive(e.NewSize.Width);

        /// <summary>antd 断点：xs &lt;576、sm ≥576、md ≥768、lg ≥992、xl ≥1200、xxl ≥1600。</summary>
        private void ApplyResponsive(double width)
        {
            if (!Responsive || width <= 0) return;
            var size = width >= 1600 ? 72 : width >= 1200 ? 64 : width >= 992 ? 56 : width >= 768 ? 48 : width >= 576 ? 40 : 32;
            if (Math.Abs(AvatarSize - size) > 0.01) AvatarSize = size;
        }

        private bool _autoForeground;
        private ContentPresenter? _textHost;
        private TextBlock? _avatarText;

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _textHost = GetTemplateChild("TextHost") as ContentPresenter;
            _avatarText = GetTemplateChild("AvatarText") as TextBlock;
            ApplyTextMode();
        }

        private void ApplyTextMode()
        {
            var text = IsTextContent ? Visibility.Visible : Visibility.Collapsed;
            var presenter = IsTextContent ? Visibility.Collapsed : Visibility.Visible;
            if (_avatarText != null) _avatarText.Visibility = text;
            if (_textHost != null) _textHost.Visibility = presenter;
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == BackgroundProperty)
            {
                // 显式设了底色（本地值）时自动用白字，和 antd 自定义 color 的头像一致；
                // 恢复主题默认底色后只撤销自己设的白字，不动用户显式设的前景色。
                if (ReadLocalValue(BackgroundProperty) != DependencyProperty.UnsetValue)
                {
                    if (ReadLocalValue(ForegroundProperty) == DependencyProperty.UnsetValue)
                    {
                        Foreground = Brushes.White;
                        _autoForeground = true;
                    }
                }
                else if (_autoForeground)
                {
                    _autoForeground = false;
                    ClearValue(ForegroundProperty);
                }
                return;
            }

            if (e.Property == ResponsiveProperty)
            {
                if (IsLoaded) AttachResponsive();
                return;
            }

            if (e.Property == AvatarSizeProperty)
                SetValue(IconSizePropertyKey, Math.Max(12, Math.Min(40, AvatarSize * 0.45)));

            if (e.Property == ContentProperty || e.Property == AvatarSizeProperty || e.Property == GapProperty
                || e.Property == FontFamilyProperty || e.Property == FontWeightProperty)
                UpdateTextSize();
        }

        /// <summary>字符型头像按可见宽度自动收缩字号，长名字不会被圆形裁掉（antd 自动调整字符大小）。</summary>
        private void UpdateTextSize()
        {
            if (Content is not string text || text.Length == 0)
            {
                SetValue(IsTextContentPropertyKey, false);
                ApplyTextMode();
                return;
            }

            SetValue(IsTextContentPropertyKey, true);
            SetValue(TextContentPropertyKey, text);
            ApplyTextMode();

            double box = Math.Max(8, AvatarSize);
            double available = Math.Max(4, box - Math.Max(0, Gap) * 2);
            double cap = Math.Min(20, box * 0.45);
            var typeface = new Typeface(FontFamily, FontStyle, FontWeight, FontStretches.Normal);
            double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;

            for (double size = cap; size >= 7; size -= 1)
            {
                string longest = text;
                foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    if (word.Length > longest.Length) longest = word;
                var wordProbe = new FormattedText(longest, System.Globalization.CultureInfo.CurrentUICulture,
                    FlowDirection.LeftToRight, typeface, size, Brushes.Black, dpi);
                var lineProbe = new FormattedText("Ag", System.Globalization.CultureInfo.CurrentUICulture,
                    FlowDirection.LeftToRight, typeface, size, Brushes.Black, dpi);
                var wrapProbe = new FormattedText(text, System.Globalization.CultureInfo.CurrentUICulture,
                    FlowDirection.LeftToRight, typeface, size, Brushes.Black, dpi);
                wrapProbe.MaxTextWidth = Math.Max(1, available - 2);
                var lines = Math.Max(1, (int)Math.Round(wrapProbe.Height / Math.Max(1, lineProbe.Height)));
                // 最长单词不能超过行宽（避免硬拆），整体不超过两行、两行高度不溢出圆形
                if (wordProbe.Width <= available - 2 && lines <= 2 && wrapProbe.Height <= box - 2)
                {
                    if (Math.Abs(FontSize - size) > 0.01) FontSize = size;
                    return;
                }
            }
            if (FontSize != 7) FontSize = 7;
        }
    }

    /// <summary>antd Avatar.Group：头像叠放，超出 MaxCount 显示「+N」，悬停「+N」列出被折叠的头像。<para>English: WPF implementation of the antd Avatar Group component.</para></summary>
    public class AntAvatarGroup : ItemsControl
    {
        public static readonly DependencyProperty MaxCountProperty = DependencyProperty.Register(
            nameof(MaxCount), typeof(int), typeof(AntAvatarGroup), new FrameworkPropertyMetadata(0, OnLayoutChanged));
        public static readonly DependencyProperty OverlapProperty = DependencyProperty.Register(
            nameof(Overlap), typeof(double), typeof(AntAvatarGroup), new FrameworkPropertyMetadata(8.0, OnLayoutChanged));
        public static readonly DependencyProperty MoreBackgroundProperty = DependencyProperty.Register(
            nameof(MoreBackground), typeof(Brush), typeof(AntAvatarGroup), new FrameworkPropertyMetadata(null));
        /// <summary>MaxCount 是否把「+N」算在内（antd overflowInFinal）：开启后预留 1 个位置给溢出指示器。</summary>
        public static readonly DependencyProperty OverflowInFinalProperty = DependencyProperty.Register(
            nameof(OverflowInFinal), typeof(bool), typeof(AntAvatarGroup), new FrameworkPropertyMetadata(false, OnLayoutChanged));

        private static readonly DependencyPropertyKey MoreTextPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(MoreText), typeof(string), typeof(AntAvatarGroup), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty MoreTextProperty = MoreTextPropertyKey.DependencyProperty;
        /// <summary>最大显示数量。<para>English: Gets or sets the MaxCount value.</para></summary>

        public int MaxCount { get => (int)GetValue(MaxCountProperty); set => SetValue(MaxCountProperty, value); }
        /// <summary>重叠像素。<para>English: Gets or sets the Overlap value.</para></summary>
        public double Overlap { get => (double)GetValue(OverlapProperty); set => SetValue(OverlapProperty, value); }
        /// <summary>获取或设置 MoreBackground。<para>English: Gets or sets the MoreBackground value.</para></summary>
        public Brush? MoreBackground { get => (Brush?)GetValue(MoreBackgroundProperty); set => SetValue(MoreBackgroundProperty, value); }
        /// <summary>为 true 时 MaxCount 含溢出指示器（例如 MaxCount=4、总数 5 → 显示 3 个头像 + 「+2」）。</summary>
        public bool OverflowInFinal { get => (bool)GetValue(OverflowInFinalProperty); set => SetValue(OverflowInFinalProperty, value); }
        public string MoreText => (string)GetValue(MoreTextProperty);

        private FrameworkElement? _more;

        public AntAvatarGroup()
        {
            ItemContainerGenerator.StatusChanged += (_, _) =>
            {
                if (ItemContainerGenerator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
                    RefreshMore();
            };
            Loaded += (_, _) => RefreshMore();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _more = GetTemplateChild("More") as FrameworkElement;
            RefreshMore();
        }

        private static void OnLayoutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntAvatarGroup)d).RefreshMore();

        protected override void OnItemsChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            base.OnItemsChanged(e);
            RefreshMore();
        }

        private int ShownCount(int total)
        {
            if (MaxCount <= 0) return total;
            if (OverflowInFinal) return Math.Max(0, Math.Min(MaxCount - 1, total));
            return Math.Min(MaxCount, total);
        }

        private void RefreshMore()
        {
            var total = Items.Count;
            var shown = ShownCount(total);
            var rest = total - shown;
            SetValue(MoreTextPropertyKey, rest > 0 ? "+" + rest : string.Empty);

            for (var i = 0; i < total; i++)
            {
                if (ItemContainerGenerator.ContainerFromIndex(i) is FrameworkElement container)
                    container.Visibility = i < shown ? Visibility.Visible : Visibility.Collapsed;
            }

            if (_more != null)
            {
                _more.ToolTip = rest > 0 ? BuildOverflowToolTip(shown) : null;
                ToolTipService.SetInitialShowDelay(_more, 200);
            }
        }

        /// <summary>「+N」悬停时把被折叠的头像列出来，只放头像，不写数量与名字。</summary>
        private object BuildOverflowToolTip(int shown)
        {
            var panel = new StackPanel { Margin = new Thickness(4) };

            var wrap = new WrapPanel { Orientation = Orientation.Horizontal, MaxWidth = 260 };

            for (var i = shown; i < Items.Count; i++)
            {
                var item = Items[i];
                AntAvatar? avatar = null;

                if (item is AntAvatar source)
                {
                    avatar = new AntAvatar
                    {
                        AvatarSize = Math.Min(32, source.AvatarSize),
                        Shape = source.Shape,
                        Icon = source.Icon,
                        Background = source.Background,
                        Alt = source.Alt,
                        Content = source.Content is string text ? text : null
                    };
                }
                else if (item is string text)
                {
                    avatar = new AntAvatar { AvatarSize = 28, Content = text };
                }

                if (avatar == null) continue;

                avatar.Margin = new Thickness(0, 0, 10, 8);
                wrap.Children.Add(avatar);
            }
            panel.Children.Add(wrap);
            return panel;
        }
    }


    /// <summary>antd Badge 的状态点外观。</summary>
    public enum BadgeStatus
    {
        Default,
        Success,
        Processing,
        Error,
        Warning,
    }

    /// <summary>徽标数：计数、圆点、状态点与缎带<para>English: WPF implementation of the antd Badge component.</para></summary>
    [ContentProperty(nameof(Content))]
    public class AntBadge : Control
    {
        public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
            nameof(Content), typeof(object), typeof(AntBadge), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty CountProperty = DependencyProperty.Register(
            nameof(Count), typeof(int), typeof(AntBadge), new FrameworkPropertyMetadata(0));
        public static readonly DependencyProperty DotProperty = DependencyProperty.Register(
            nameof(Dot), typeof(bool), typeof(AntBadge), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty MaxCountProperty = DependencyProperty.Register(
            nameof(MaxCount), typeof(int), typeof(AntBadge), new FrameworkPropertyMetadata(99));
        public static readonly DependencyProperty ShowZeroProperty = DependencyProperty.Register(
            nameof(ShowZero), typeof(bool), typeof(AntBadge), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty StatusProperty = DependencyProperty.Register(
            nameof(Status), typeof(BadgeStatus), typeof(AntBadge), new FrameworkPropertyMetadata(BadgeStatus.Default));
        public static readonly DependencyProperty StatusTextProperty = DependencyProperty.Register(
            nameof(StatusText), typeof(string), typeof(AntBadge), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            nameof(Color), typeof(Brush), typeof(AntBadge), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty OffsetXProperty = DependencyProperty.Register(
            nameof(OffsetX), typeof(double), typeof(AntBadge), new FrameworkPropertyMetadata(0.0));
        public static readonly DependencyProperty OffsetYProperty = DependencyProperty.Register(
            nameof(OffsetY), typeof(double), typeof(AntBadge), new FrameworkPropertyMetadata(0.0));
        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(AntBadge), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty IsRibbonProperty = DependencyProperty.Register(
            nameof(IsRibbon), typeof(bool), typeof(AntBadge), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty RibbonColorProperty = DependencyProperty.Register(
            nameof(RibbonColor), typeof(Brush), typeof(AntBadge), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty RibbonTextProperty = DependencyProperty.Register(
            nameof(RibbonText), typeof(string), typeof(AntBadge), new FrameworkPropertyMetadata(string.Empty));
        /// <summary>内容。<para>English: Gets or sets the Content value.</para></summary>

        public object? Content { get => GetValue(ContentProperty); set => SetValue(ContentProperty, value); }
        /// <summary>数量。<para>English: Gets or sets the Count value.</para></summary>
        public int Count { get => (int)GetValue(CountProperty); set => SetValue(CountProperty, value); }
        /// <summary>是否显示为小圆点。<para>English: Gets or sets the Dot value.</para></summary>
        public bool Dot { get => (bool)GetValue(DotProperty); set => SetValue(DotProperty, value); }
        /// <summary>最大显示数量。<para>English: Gets or sets the MaxCount value.</para></summary>
        public int MaxCount { get => (int)GetValue(MaxCountProperty); set => SetValue(MaxCountProperty, value); }
        /// <summary>count 为 0 时是否仍显示数字（antd showZero）。</summary>
        public bool ShowZero { get => (bool)GetValue(ShowZeroProperty); set => SetValue(ShowZeroProperty, value); }
        /// <summary>状态点：不显示数字，改为彩色点 + 文本。</summary>
        public BadgeStatus Status { get => (BadgeStatus)GetValue(StatusProperty); set => SetValue(StatusProperty, value); }
        /// <summary>状态点右侧文字。</summary>
        public string StatusText { get => (string)GetValue(StatusTextProperty); set => SetValue(StatusTextProperty, value); }
        /// <summary>自定义角标底色（antd color）。</summary>
        public Brush? Color { get => (Brush?)GetValue(ColorProperty); set => SetValue(ColorProperty, value); }
        /// <summary>横向偏移。<para>English: Gets or sets the OffsetX value.</para></summary>
        public double OffsetX { get => (double)GetValue(OffsetXProperty); set => SetValue(OffsetXProperty, value); }
        /// <summary>纵向偏移。<para>English: Gets or sets the OffsetY value.</para></summary>
        public double OffsetY { get => (double)GetValue(OffsetYProperty); set => SetValue(OffsetYProperty, value); }
        /// <summary>鼠标悬停提示。</summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>缎带形态（antd Badge.Ribbon）：右上角斜带。</summary>
        public bool IsRibbon { get => (bool)GetValue(IsRibbonProperty); set => SetValue(IsRibbonProperty, value); }
        /// <summary>获取或设置 RibbonColor。<para>English: Gets or sets the RibbonColor value.</para></summary>
        public Brush? RibbonColor { get => (Brush?)GetValue(RibbonColorProperty); set => SetValue(RibbonColorProperty, value); }
        /// <summary>获取或设置 RibbonText。<para>English: Gets or sets the RibbonText value.</para></summary>
        public string RibbonText { get => (string)GetValue(RibbonTextProperty); set => SetValue(RibbonTextProperty, value); }

        private static readonly DependencyPropertyKey DisplayCountPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(DisplayCount), typeof(string), typeof(AntBadge), new FrameworkPropertyMetadata("0"));
        public static readonly DependencyProperty DisplayCountProperty = DisplayCountPropertyKey.DependencyProperty;

        /// <summary>实际显示的角标文字（超过 MaxCount 时折叠为「99+」）。</summary>
        public string DisplayCount => (string)GetValue(DisplayCountProperty);

        public AntBadge()
        {
            UpdateDisplayCount();
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == CountProperty || e.Property == MaxCountProperty) UpdateDisplayCount();
        }

        private void UpdateDisplayCount()
        {
            var text = Count > MaxCount ? MaxCount + "+" : Count.ToString();
            SetValue(DisplayCountPropertyKey, text);
        }
    }

    /// <summary>分割线文字的落位。</summary>
    public enum DividerTextPlacement
    {
        Left,
        Center,
        Right,
    }

    /// <summary>分割线：水平/垂直、带文字、虚线<para>English: WPF implementation of the antd Divider component.</para></summary>
    [ContentProperty(nameof(Content))]
    public class AntDivider : Control
    {
        public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
            nameof(Content), typeof(object), typeof(AntDivider), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
            nameof(Orientation), typeof(Orientation), typeof(AntDivider), new FrameworkPropertyMetadata(Orientation.Horizontal));
        public static readonly DependencyProperty IsDashedProperty = DependencyProperty.Register(
            nameof(IsDashed), typeof(bool), typeof(AntDivider), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty TextPlacementProperty = DependencyProperty.Register(
            nameof(TextPlacement), typeof(DividerTextPlacement), typeof(AntDivider), new FrameworkPropertyMetadata(DividerTextPlacement.Center));
        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
            nameof(Text), typeof(string), typeof(AntDivider), new FrameworkPropertyMetadata(null));
        /// <summary>内容。<para>English: Gets or sets the Content value.</para></summary>

        public object? Content { get => GetValue(ContentProperty); set => SetValue(ContentProperty, value); }
        /// <summary>分割线中间的文字；比 Content 更直接，绑定到模板里的 ContentPresenter。</summary>
        public string? Text { get => (string?)GetValue(TextProperty); set => SetValue(TextProperty, value); }
        /// <summary>排列方向。<para>English: Gets or sets the Orientation value.</para></summary>
        public Orientation Orientation { get => (Orientation)GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
        /// <summary>获取或设置 IsDashed。<para>English: Gets or sets the IsDashed value.</para></summary>
        public bool IsDashed { get => (bool)GetValue(IsDashedProperty); set => SetValue(IsDashedProperty, value); }
        /// <summary>获取或设置 TextPlacement。<para>English: Gets or sets the TextPlacement value.</para></summary>
        public DividerTextPlacement TextPlacement { get => (DividerTextPlacement)GetValue(TextPlacementProperty); set => SetValue(TextPlacementProperty, value); }
    }

    /// <summary>antd Space：按方向与间距排布任意子元素。<para>English: WPF implementation of the antd Space component.</para></summary>
    public class AntSpace : Panel
    {
        public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
            nameof(Orientation), typeof(Orientation), typeof(AntSpace), new FrameworkPropertyMetadata(Orientation.Horizontal, FrameworkPropertyMetadataOptions.AffectsMeasure));
        public static readonly DependencyProperty SpacingProperty = DependencyProperty.Register(
            nameof(Spacing), typeof(double), typeof(AntSpace), new FrameworkPropertyMetadata(8.0, FrameworkPropertyMetadataOptions.AffectsMeasure));
        public static readonly DependencyProperty WrapProperty = DependencyProperty.Register(
            nameof(Wrap), typeof(bool), typeof(AntSpace), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure));
        /// <summary>紧凑模式：子元素首尾相接、共享一条边框，对应 antd 的 Space.Compact / 按钮组合。</summary>
        public static readonly DependencyProperty CompactProperty = DependencyProperty.Register(
            nameof(Compact), typeof(bool), typeof(AntSpace), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure));
        /// <summary>交叉轴对齐：横向排列时决定子元素贴顶 / 居中 / 贴底。</summary>
        public static readonly DependencyProperty AlignProperty = DependencyProperty.Register(
            nameof(Align), typeof(VerticalAlignment), typeof(AntSpace), new FrameworkPropertyMetadata(VerticalAlignment.Top, FrameworkPropertyMetadataOptions.AffectsArrange));
        /// <summary>排列方向。<para>English: Gets or sets the Orientation value.</para></summary>

        public Orientation Orientation { get => (Orientation)GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
        /// <summary>间距。<para>English: Gets or sets the Spacing value.</para></summary>
        public double Spacing { get => (double)GetValue(SpacingProperty); set => SetValue(SpacingProperty, value); }
        /// <summary>是否换行。<para>English: Gets or sets the Wrap value.</para></summary>
        public bool Wrap { get => (bool)GetValue(WrapProperty); set => SetValue(WrapProperty, value); }
        /// <summary>获取或设置 Compact。<para>English: Gets or sets the Compact value.</para></summary>
        public bool Compact { get => (bool)GetValue(CompactProperty); set => SetValue(CompactProperty, value); }
        /// <summary>交叉轴对齐。<para>English: Gets or sets the Align value.</para></summary>
        public VerticalAlignment Align { get => (VerticalAlignment)GetValue(AlignProperty); set => SetValue(AlignProperty, value); }

        private double Gap => Compact ? -1 : Spacing; // 负 1 让相邻按钮的 1px 边框重叠成一条

        protected override Size MeasureOverride(Size availableSize)
        {
            double main = 0, cross = 0, lineMain = 0, lineCross = 0;
            int lineCount = 0;
            bool wrapHorizontal = Wrap && Orientation == Orientation.Horizontal && !double.IsInfinity(availableSize.Width);
            foreach (UIElement child in InternalChildren)
            {
                if (child.Visibility == Visibility.Collapsed) continue;
                child.Measure(availableSize);
                var d = child.DesiredSize;
                if (wrapHorizontal)
                {
                    double next = lineMain + (lineCount > 0 ? Spacing : 0) + d.Width;
                    if (next > availableSize.Width && lineCount > 0)
                    {
                        main = Math.Max(main, lineMain);
                        cross += lineCross + Spacing;
                        lineMain = d.Width;
                        lineCross = d.Height;
                        lineCount = 1;
                        continue;
                    }
                    lineMain += (lineCount > 0 ? Spacing : 0) + d.Width;
                    lineCross = Math.Max(lineCross, d.Height);
                    lineCount++;
                    continue;
                }
                main += (main > 0 ? Gap : 0) + (Orientation == Orientation.Horizontal ? d.Width : d.Height);
                cross = Math.Max(cross, Orientation == Orientation.Horizontal ? d.Height : d.Width);
            }
            if (wrapHorizontal)
            {
                main = Math.Max(main, lineMain);
                cross += lineCross;
            }
            return Orientation == Orientation.Horizontal
                ? new Size(main, cross)
                : new Size(cross, main);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            double offset = 0, lineY = 0, lineHeight = 0;
            bool wrapHorizontal = Wrap && Orientation == Orientation.Horizontal && finalSize.Width > 0;
            double maxHeight = 0;
            if (Orientation == Orientation.Horizontal && !wrapHorizontal)
            {
                foreach (UIElement c in InternalChildren)
                {
                    if (c.Visibility != Visibility.Collapsed) maxHeight = Math.Max(maxHeight, c.DesiredSize.Height);
                }
            }
            foreach (UIElement child in InternalChildren)
            {
                if (child.Visibility == Visibility.Collapsed) continue;
                var d = child.DesiredSize;
                if (Orientation == Orientation.Horizontal)
                {
                    if (wrapHorizontal && offset > 0 && offset + d.Width > finalSize.Width)
                    {
                        offset = 0;
                        lineY += lineHeight + Spacing;
                        lineHeight = 0;
                    }
                    var baseY = lineY;
                    var band = wrapHorizontal ? lineHeight : maxHeight;
                    var y = Align == VerticalAlignment.Center ? baseY + Math.Max(0, (band - d.Height) / 2)
                        : Align == VerticalAlignment.Bottom ? baseY + Math.Max(0, band - d.Height) : baseY;
                    child.Arrange(new Rect(offset, Math.Max(0, y), d.Width, d.Height));
                    offset += d.Width + Gap;
                    lineHeight = Math.Max(lineHeight, d.Height);
                }
                else
                {
                    child.Arrange(new Rect(0, offset, d.Width, d.Height));
                    offset += d.Height + Gap;
                }
            }
            ApplyCompactCorners();
            return finalSize;
        }

        /// <summary>紧凑模式下只保留整组首尾的外圆角，中间的直角；退出紧凑恢复默认圆角。</summary>
        private void ApplyCompactCorners()
        {
            var radius = TryFindResource("AntCornerRadius") as CornerRadius? ?? new CornerRadius(6);
            UIElement? first = null, last = null;
            int count = 0;
            foreach (UIElement child in InternalChildren)
            {
                if (child.Visibility == Visibility.Collapsed) continue;
                if (count == 0) first = child;
                last = child;
                count++;
            }

            int i = 0;
            foreach (UIElement child in InternalChildren)
            {
                if (child.Visibility == Visibility.Collapsed) continue;
                if (child is DependencyObject dep)
                {
                    CornerRadius target = !Compact
                        ? radius
                        : child == first
                            ? new CornerRadius(radius.TopLeft, 0, 0, radius.BottomLeft)
                            : child == last
                                ? new CornerRadius(0, radius.TopRight, radius.BottomRight, 0)
                                : new CornerRadius(0);
                    if (Ant.GetCornerRadius(dep) != target) Ant.SetCornerRadius(dep, target);
                }
                i++;
            }
        }
    }

    /// <summary>
    /// antd Button.Group：按钮组合的专用容器，等价于「水平 + 紧凑」的 AntSpace。
    /// 首尾保留外圆角、中间直角，相邻 1px 边框重叠成一条。
    /// <para>English: WPF implementation of the antd Button Group component.</para></summary>
    public class AntButtonGroup : AntSpace
    {
        public AntButtonGroup()
        {
            Orientation = Orientation.Horizontal;
            Compact = true;
        }
    }

    /// <summary>antd Statistic：标题 + 数值 + 前后缀。<para>English: WPF implementation of the antd Statistic component.</para></summary>
    public class AntStatistic : Control
    {
        /// <summary>无障碍：统计数值向读屏软件暴露「标题 + 数值」。</summary>
        protected override System.Windows.Automation.Peers.AutomationPeer OnCreateAutomationPeer() =>
            new AntAutomationPeer(this);

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(AntStatistic), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            nameof(Value), typeof(double), typeof(AntStatistic), new FrameworkPropertyMetadata(0.0));
        public static readonly DependencyProperty PrefixProperty = DependencyProperty.Register(
            nameof(Prefix), typeof(string), typeof(AntStatistic), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty SuffixProperty = DependencyProperty.Register(
            nameof(Suffix), typeof(string), typeof(AntStatistic), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty PrecisionProperty = DependencyProperty.Register(
            nameof(Precision), typeof(int), typeof(AntStatistic), new FrameworkPropertyMetadata(0, OnFormatChanged));
        public static readonly DependencyProperty GroupSeparatorProperty = DependencyProperty.Register(
            nameof(GroupSeparator), typeof(string), typeof(AntStatistic), new FrameworkPropertyMetadata(",", OnFormatChanged));
        public static readonly DependencyProperty DecimalSeparatorProperty = DependencyProperty.Register(
            nameof(DecimalSeparator), typeof(string), typeof(AntStatistic), new FrameworkPropertyMetadata(".", OnFormatChanged));
        public static readonly DependencyProperty IsLoadingProperty = DependencyProperty.Register(
            nameof(IsLoading), typeof(bool), typeof(AntStatistic), new FrameworkPropertyMetadata(false, OnFormatChanged));
        public static readonly DependencyProperty ValueBrushProperty = DependencyProperty.Register(
            nameof(ValueBrush), typeof(Brush), typeof(AntStatistic), new FrameworkPropertyMetadata(null));

        private static readonly DependencyPropertyKey DisplayValuePropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(DisplayValue), typeof(string), typeof(AntStatistic), new FrameworkPropertyMetadata("0"));
        public static readonly DependencyProperty DisplayValueProperty = DisplayValuePropertyKey.DependencyProperty;
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>

        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>
        public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
        /// <summary>前缀。<para>English: Gets or sets the Prefix value.</para></summary>
        public string Prefix { get => (string)GetValue(PrefixProperty); set => SetValue(PrefixProperty, value); }
        /// <summary>后缀。<para>English: Gets or sets the Suffix value.</para></summary>
        public string Suffix { get => (string)GetValue(SuffixProperty); set => SetValue(SuffixProperty, value); }
        /// <summary>数值精度。<para>English: Gets or sets the Precision value.</para></summary>
        public int Precision { get => (int)GetValue(PrecisionProperty); set => SetValue(PrecisionProperty, value); }
        /// <summary>千分位分隔符（antd groupSeparator），默认逗号。</summary>
        public string GroupSeparator { get => (string)GetValue(GroupSeparatorProperty); set => SetValue(GroupSeparatorProperty, value); }
        /// <summary>获取或设置 DecimalSeparator。<para>English: Gets or sets the DecimalSeparator value.</para></summary>
        public string DecimalSeparator { get => (string)GetValue(DecimalSeparatorProperty); set => SetValue(DecimalSeparatorProperty, value); }
        /// <summary>加载态：数值区显示骨架条（antd loading）。</summary>
        public bool IsLoading { get => (bool)GetValue(IsLoadingProperty); set => SetValue(IsLoadingProperty, value); }
        /// <summary>数值颜色，为空时跟随主题标题色。</summary>
        public Brush? ValueBrush { get => (Brush?)GetValue(ValueBrushProperty); set => SetValue(ValueBrushProperty, value); }

        public string DisplayValue => (string)GetValue(DisplayValueProperty);

        public AntStatistic()
        {
            Loaded += (_, _) => UpdateDisplayValue();
            SetResourceReference(ValueBrushProperty, "AntTextHeadingBrush");
        }

        private static void OnFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntStatistic)d).UpdateDisplayValue();

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == ValueProperty) UpdateDisplayValue();
        }

        private void UpdateDisplayValue()
        {
            var text = Value.ToString("F" + Math.Max(0, Precision), System.Globalization.CultureInfo.InvariantCulture);
            var parts = text.Split('.');
            var group = string.IsNullOrEmpty(GroupSeparator) ? "," : GroupSeparator;
            var negative = parts[0].StartsWith("-");
            var digits = negative ? parts[0].Substring(1) : parts[0];
            for (var i = digits.Length - 3; i > 0; i -= 3)
            {
                digits = digits.Insert(i, group);
            }
            var result = (negative ? "-" : string.Empty) + digits;
            if (parts.Length > 1)
            {
                result += (string.IsNullOrEmpty(DecimalSeparator) ? "." : DecimalSeparator) + parts[1];
            }
            SetValue(DisplayValuePropertyKey, result);
        }
    }

    /// <summary>antd Descriptions 的排列方向。</summary>
    public enum DescriptionsLayout
    {
        Horizontal,
        Vertical,
    }
    /// <summary>描述列表：标题、列数、边框与布局<para>English: WPF implementation of the antd Descriptions component.</para></summary>

    public class AntDescriptions : ItemsControl
    {
        private Grid? _host;

        public static readonly DependencyProperty ColumnCountProperty = DependencyProperty.Register(
            nameof(ColumnCount), typeof(int), typeof(AntDescriptions), new FrameworkPropertyMetadata(3, OnLayoutChanged));
        public static readonly DependencyProperty IsBorderedProperty = DependencyProperty.Register(
            nameof(IsBordered), typeof(bool), typeof(AntDescriptions), new FrameworkPropertyMetadata(false, OnLayoutChanged));
        public static readonly DependencyProperty LayoutProperty = DependencyProperty.Register(
            nameof(Layout), typeof(DescriptionsLayout), typeof(AntDescriptions), new FrameworkPropertyMetadata(DescriptionsLayout.Horizontal, OnLayoutChanged));
        public static readonly DependencyProperty DescriptionSizeProperty = DependencyProperty.Register(
            nameof(DescriptionSize), typeof(AntSize), typeof(AntDescriptions), new FrameworkPropertyMetadata(AntSize.Middle, OnLayoutChanged));
        public static readonly DependencyProperty ShowColonProperty = DependencyProperty.Register(
            nameof(ShowColon), typeof(bool), typeof(AntDescriptions), new FrameworkPropertyMetadata(true, OnLayoutChanged));
        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(AntDescriptions), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty ExtraProperty = DependencyProperty.Register(
            nameof(Extra), typeof(object), typeof(AntDescriptions), new FrameworkPropertyMetadata(null));
        /// <summary>获取或设置 ColumnCount。<para>English: Gets or sets the ColumnCount value.</para></summary>

        public int ColumnCount { get => (int)GetValue(ColumnCountProperty); set => SetValue(ColumnCountProperty, value); }
        /// <summary>是否显示边框。<para>English: Gets or sets the IsBordered value.</para></summary>
        public bool IsBordered { get => (bool)GetValue(IsBorderedProperty); set => SetValue(IsBorderedProperty, value); }
        /// <summary>布局方向。<para>English: Gets or sets the Layout value.</para></summary>
        public DescriptionsLayout Layout { get => (DescriptionsLayout)GetValue(LayoutProperty); set => SetValue(LayoutProperty, value); }
        /// <summary>获取或设置 DescriptionSize。<para>English: Gets or sets the DescriptionSize value.</para></summary>
        public AntSize DescriptionSize { get => (AntSize)GetValue(DescriptionSizeProperty); set => SetValue(DescriptionSizeProperty, value); }
        /// <summary>label 后是否带冒号（antd colon）。</summary>
        public bool ShowColon { get => (bool)GetValue(ShowColonProperty); set => SetValue(ShowColonProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>右上角操作区。<para>English: Gets or sets the Extra value.</para></summary>
        public object? Extra { get => GetValue(ExtraProperty); set => SetValue(ExtraProperty, value); }

        private static void OnLayoutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntDescriptions)d).Rebuild();

        protected override void OnItemsChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            base.OnItemsChanged(e);
            Rebuild();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _host = GetTemplateChild("PART_Host") as Grid;
            Rebuild();
        }

        private Brush Res(string key, Brush fallback)
            => TryFindResource(key) as Brush ?? fallback;

        private void Rebuild()
        {
            if (_host == null) return;
            _host.Children.Clear();
            _host.ColumnDefinitions.Clear();
            _host.RowDefinitions.Clear();

            var cols = Math.Max(1, ColumnCount);
            var padding = DescriptionSize == AntSize.Small ? 8.0 : 16.0;
            var labelSize = DescriptionSize == AntSize.Small ? 12.0 : 14.0;
            var valueSize = DescriptionSize == AntSize.Small ? 12.0 : 14.0;
            var colon = ShowColon ? "：" : string.Empty;
            var labelBrush = Res("AntTextTertiaryBrush", Brushes.Gray);
            var valueBrush = Res("AntTextBrush", Brushes.Black);
            var lineBrush = Res("AntBorderSecondaryBrush", Brushes.LightGray);
            var labelBg = Res("AntFillAlterBrush", Res("AntFillQuaternaryBrush", Brushes.WhiteSmoke));

            if (IsBordered)
            {
                for (var c = 0; c < cols * 2; c++) _host.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                _host.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                var row = 0;
                var pair = 0;
                _host.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                foreach (var obj in Items)
                {
                    if (obj is not AntDescriptionItem item) continue;
                    var span = Math.Max(1, Math.Min(item.Span, cols));
                    if (pair + span > cols) { pair = 0; row++; _host.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); }

                    var label = new Border
                    {
                        Background = labelBg,
                        BorderBrush = lineBrush,
                        BorderThickness = new Thickness(pair == 0 ? 1 : 0, row == 0 ? 1 : 0, 1, 0),
                        Padding = new Thickness(padding, padding / 2, padding, padding / 2),
                        Child = new TextBlock
                        {
                            Text = item.Label + colon,
                            FontSize = labelSize,
                            Foreground = labelBrush,
                            TextWrapping = TextWrapping.Wrap
                        }
                    };
                    Grid.SetRow(label, row);
                    Grid.SetColumn(label, pair * 2);

                    var value = new Border
                    {
                        BorderBrush = lineBrush,
                        BorderThickness = new Thickness(0, row == 0 ? 1 : 0, pair + span >= cols ? 1 : 0, 0),
                        Padding = new Thickness(padding, padding / 2, padding, padding / 2),
                        Child = new TextBlock
                        {
                            Text = item.Value,
                            FontSize = valueSize,
                            Foreground = valueBrush,
                            TextWrapping = TextWrapping.Wrap
                        }
                    };
                    Grid.SetRow(value, row);
                    Grid.SetColumn(value, pair * 2 + 1);
                    if (span > 1) Grid.SetColumnSpan(value, span * 2 - 1);

                    _host.Children.Add(label);
                    _host.Children.Add(value);

                    pair += span;
                    if (pair >= cols)
                    {
                        pair = 0;
                        row++;
                        _host.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                    }
                }

                // 最后一行补下边框，闭合表格
                var lastRow = _host.RowDefinitions.Count - 1;
                foreach (var child in _host.Children)
                {
                    if (child is Border b && Grid.GetRow(b) == lastRow)
                    {
                        var t = b.BorderThickness;
                        b.BorderThickness = new Thickness(t.Left, t.Top, t.Right, 1);
                    }
                }
                return;
            }

            for (var c = 0; c < cols; c++) _host.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var nrow = 0;
            var ncol = 0;
            _host.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            foreach (var obj in Items)
            {
                if (obj is not AntDescriptionItem item) continue;
                var span = Math.Max(1, Math.Min(item.Span, cols));
                if (ncol + span > cols) { ncol = 0; nrow++; _host.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); }

                FrameworkElement cell;
                if (Layout == DescriptionsLayout.Vertical)
                {
                    var sp = new StackPanel();
                    sp.Children.Add(new TextBlock { Text = item.Label + colon, FontSize = labelSize, Foreground = labelBrush, Margin = new Thickness(0, 0, 0, 2) });
                    sp.Children.Add(new TextBlock { Text = item.Value, FontSize = valueSize, Foreground = valueBrush, TextWrapping = TextWrapping.Wrap });
                    cell = new Border { Padding = new Thickness(0, 0, padding, padding), Child = sp };
                }
                else
                {
                    var sp = new StackPanel { Orientation = Orientation.Horizontal };
                    sp.Children.Add(new TextBlock { Text = item.Label + colon, FontSize = labelSize, Foreground = labelBrush, Margin = new Thickness(0, 0, 8, 0) });
                    sp.Children.Add(new TextBlock { Text = item.Value, FontSize = valueSize, Foreground = valueBrush, TextWrapping = TextWrapping.Wrap });
                    cell = new Border { Padding = new Thickness(0, 0, padding, padding), Child = sp };
                }

                Grid.SetRow(cell, nrow);
                Grid.SetColumn(cell, ncol);
                if (span > 1) Grid.SetColumnSpan(cell, span);
                _host.Children.Add(cell);

                ncol += span;
                if (ncol >= cols) { ncol = 0; nrow++; _host.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); }
            }
        }
    }

    /// <summary>antd Timeline 的排列模式。</summary>
    public enum TimelineMode
    {
        Left,
        Right,
        Alternate,
    }

    /// <summary>antd Timeline：模式 / 反向 / 待定项。<para>English: WPF implementation of the antd Timeline component.</para></summary>
    public class AntTimeline : ItemsControl
    {
        public static readonly DependencyProperty ModeProperty = DependencyProperty.Register(
            nameof(Mode), typeof(TimelineMode), typeof(AntTimeline), new FrameworkPropertyMetadata(TimelineMode.Left));
        public static readonly DependencyProperty IsReverseProperty = DependencyProperty.Register(
            nameof(IsReverse), typeof(bool), typeof(AntTimeline), new FrameworkPropertyMetadata(false));
        public static readonly DependencyProperty PendingProperty = DependencyProperty.Register(
            nameof(Pending), typeof(object), typeof(AntTimeline), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty PendingTextProperty = DependencyProperty.Register(
            nameof(PendingText), typeof(string), typeof(AntTimeline), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty HasPendingProperty = DependencyProperty.Register(
            nameof(HasPending), typeof(bool), typeof(AntTimeline), new FrameworkPropertyMetadata(false));

        /// <summary>是否显示「进行中」行（Pending 对象或 PendingText 非空）。</summary>
        public bool HasPending { get => (bool)GetValue(HasPendingProperty); private set => SetValue(HasPendingProperty, value); }
        /// <summary>模式。<para>English: Gets or sets the Mode value.</para></summary>

        public TimelineMode Mode { get => (TimelineMode)GetValue(ModeProperty); set => SetValue(ModeProperty, value); }
        /// <summary>获取或设置 IsReverse。<para>English: Gets or sets the IsReverse value.</para></summary>
        public bool IsReverse { get => (bool)GetValue(IsReverseProperty); set => SetValue(IsReverseProperty, value); }
        /// <summary>获取或设置 Pending。<para>English: Gets or sets the Pending value.</para></summary>
        public object? Pending { get => GetValue(PendingProperty); set => SetValue(PendingProperty, value); }
        /// <summary>获取或设置 PendingText。<para>English: Gets or sets the PendingText value.</para></summary>
        public string PendingText { get => (string)GetValue(PendingTextProperty); set => SetValue(PendingTextProperty, value); }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == ModeProperty || e.Property == IsReverseProperty) UpdateAlternation();
            else if (e.Property == PendingProperty || e.Property == PendingTextProperty)
            {
                HasPending = Pending != null || !string.IsNullOrEmpty(PendingText);
            }
        }

        protected override void OnItemsChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            base.OnItemsChanged(e);
            UpdateAlternation();
        }

        /// <summary>Alternate 模式：奇数条放到轴线右侧；其余模式清掉标记。</summary>
        private void UpdateAlternation()
        {
            if (_updatingAlternation) return;
            _updatingAlternation = true;
            var index = 0;
            foreach (object item in Items)
            {
                if (item is not AntTimelineItem node) continue;
                node.IsAlternateRight = Mode == TimelineMode.Alternate && index % 2 == 1;
                index++;
            }
            _updatingAlternation = false;
        }

        private bool _updatingAlternation;
    }

    /// <summary>空状态：插图、描述与自定义内容<para>English: WPF implementation of the antd Empty component.</para></summary>
    [ContentProperty(nameof(Content))]
    public class AntEmpty : Control
    {
        public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
            nameof(Content), typeof(object), typeof(AntEmpty), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(
            nameof(Description), typeof(string), typeof(AntEmpty), new FrameworkPropertyMetadata("暂无数据"));
        public static readonly DependencyProperty ImageProperty = DependencyProperty.Register(
            nameof(Image), typeof(object), typeof(AntEmpty), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty IsSmallProperty = DependencyProperty.Register(
            nameof(IsSmall), typeof(bool), typeof(AntEmpty), new FrameworkPropertyMetadata(false));
        /// <summary>内容。<para>English: Gets or sets the Content value.</para></summary>

        public object? Content { get => GetValue(ContentProperty); set => SetValue(ContentProperty, value); }
        /// <summary>描述文字。<para>English: Gets or sets the Description value.</para></summary>
        public string Description { get => (string)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }
        /// <summary>自定义空状态插图（antd image），替换默认的方框。</summary>
        public object? Image { get => GetValue(ImageProperty); set => SetValue(ImageProperty, value); }
        /// <summary>紧凑形态（antd image 的 Empty.SMALL），插图与间距缩小。</summary>
        public bool IsSmall { get => (bool)GetValue(IsSmallProperty); set => SetValue(IsSmallProperty, value); }
    }

    /// <summary>结果页：状态图标、标题、副标题与操作区<para>English: WPF implementation of the antd Result component.</para></summary>
    [ContentProperty(nameof(Content))]
    public class AntResult : Control
    {
        public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
            nameof(Content), typeof(object), typeof(AntResult), new FrameworkPropertyMetadata(null));
        public static readonly DependencyProperty StatusProperty = DependencyProperty.Register(
            nameof(Status), typeof(ResultStatus), typeof(AntResult), new FrameworkPropertyMetadata(ResultStatus.Info));
        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(AntResult), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty SubTitleProperty = DependencyProperty.Register(
            nameof(SubTitle), typeof(string), typeof(AntResult), new FrameworkPropertyMetadata(string.Empty));
        public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
            nameof(Icon), typeof(string), typeof(AntResult), new FrameworkPropertyMetadata(string.Empty));
        /// <summary>内容。<para>English: Gets or sets the Content value.</para></summary>

        public object? Content { get => GetValue(ContentProperty); set => SetValue(ContentProperty, value); }
        /// <summary>状态。<para>English: Gets or sets the Status value.</para></summary>
        public ResultStatus Status { get => (ResultStatus)GetValue(StatusProperty); set => SetValue(StatusProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>副标题。<para>English: Gets or sets the SubTitle value.</para></summary>
        public string SubTitle { get => (string)GetValue(SubTitleProperty); set => SetValue(SubTitleProperty, value); }
        /// <summary>自定义图标字符，留空按状态显示（antd icon）。</summary>
        public string Icon { get => (string)GetValue(IconProperty); set => SetValue(IconProperty, value); }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            if (!string.IsNullOrEmpty(Icon) && GetTemplateChild("IconText") is TextBlock iconText)
            {
                iconText.Text = Icon;
            }
        }
    }
}

namespace AntDesign.Wpf
{
/// <summary>按像素绘制的虚线，避免 Rectangle/Line 的几何退化导致虚线看起来像实线。</summary>
public class DashedRule : FrameworkElement
{
    public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register(
        nameof(Stroke), typeof(Brush), typeof(DashedRule), new FrameworkPropertyMetadata(Brushes.Gray, FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
        nameof(Orientation), typeof(System.Windows.Controls.Orientation), typeof(DashedRule), new FrameworkPropertyMetadata(System.Windows.Controls.Orientation.Horizontal, FrameworkPropertyMetadataOptions.AffectsRender));
    /// <summary>获取或设置 Stroke。<para>English: Gets or sets the Stroke value.</para></summary>

    public Brush? Stroke { get => (Brush?)GetValue(StrokeProperty); set => SetValue(StrokeProperty, value); }
    /// <summary>排列方向。<para>English: Gets or sets the Orientation value.</para></summary>
    public System.Windows.Controls.Orientation Orientation { get => (System.Windows.Controls.Orientation)GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }

    protected override void OnRender(DrawingContext dc)
    {
        if (Stroke is null || ActualWidth <= 0 || ActualHeight <= 0) { return; }
        var pen = new Pen(Stroke, 1);
        pen.DashStyle = new DashStyle(new double[] { 4, 2 }, 0);
        if (Orientation == System.Windows.Controls.Orientation.Horizontal)
        {
            var y = Math.Round(ActualHeight / 2) + 0.5;
            dc.DrawLine(pen, new Point(0, y), new Point(ActualWidth, y));
        }
        else
        {
            var x = Math.Round(ActualWidth / 2) + 0.5;
            dc.DrawLine(pen, new Point(x, 0), new Point(x, ActualHeight));
        }
    }
}
}

