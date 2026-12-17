using System.Windows;
using System.Windows.Controls;

namespace AntDesign.Wpf
{
    public enum ButtonVariant
    {
        Default,
        Primary,
        Dashed,
        Text,
        Link
    }

    public enum AntSize
    {
        Small,
        Middle,
        Large
    }

    public enum AlertType
    {
        Info,
        Success,
        Warning,
        Error
    }

    /// <summary>标签预设色，对应 antd Tag 的 preset color。<para>English: Tag preset colors, aligned with the antd Tag palette.</para></summary>
    public enum TagColor
    {
        Default,
        Primary,
        /// <summary>进行中（等同主色，对应 antd 的 processing）。<para>English: Processing — rendered with the primary color, matching antd.</para></summary>
        Processing,
        Success,
        Warning,
        Error,
        Magenta,
        Red,
        Volcano,
        Orange,
        Gold,
        Lime,
        Green,
        Cyan,
        Blue,
        Geekblue,
        Purple
    }

    public enum AvatarShape
    {
        Circle,
        Square
    }

    public enum Status
    {
        Default,
        Success,
        Error,
        Warning,
        Processing
    }

    public enum StepStatus
    {
        Wait,
        Process,
        Finish,
        Error
    }

    public enum ResultStatus
    {
        Info,
        Success,
        Warning,
        Error,
        NotFound,
        Forbidden,
        ServerError
    }

    public enum IconPlacement
    {
        Left,
        Right
    }

    public enum ButtonShape
    {
        Default,
        Circle,
        Round
    }

    /// <summary>antd 5.21 的 color 维度：主色 / 危险 / 一组预设色。</summary>
    public enum ButtonColor
    {
        Default,
        Primary,
        Danger,
        Blue,
        Purple,
        Cyan,
        Green,
        Magenta,
        Pink,
        Red,
        Orange,
        Yellow,
        Volcano,
        Gold,
        Lime
    }

    /// <summary>antd 5.21 的 variant 维度：与经典 type 语法糖并存，任取其一即可。</summary>
    public enum ColorVariant
    {
        Outlined,
        Solid,
        Dashed,
        Filled,
        Text,
        Link
    }

    /// <summary>
    /// antd 的组件 props 在 WPF 中的落点：全部用附加属性表达，
    /// 从而可以直接作用于原生 Button / TextBox / ComboBox，无需派生新控件。
    /// </summary>
    public static class Ant
    {
        // ---------- Button ----------
        public static readonly DependencyProperty VariantProperty = DependencyProperty.RegisterAttached(
            "Variant", typeof(ButtonVariant), typeof(Ant), new FrameworkPropertyMetadata(ButtonVariant.Default));

        public static ButtonVariant GetVariant(DependencyObject d) => (ButtonVariant)d.GetValue(VariantProperty);
        public static void SetVariant(DependencyObject d, ButtonVariant value) => d.SetValue(VariantProperty, value);

        public static readonly DependencyProperty ButtonSizeProperty = DependencyProperty.RegisterAttached(
            "ButtonSize", typeof(AntSize), typeof(Ant), new FrameworkPropertyMetadata(AntSize.Middle));

        public static AntSize GetButtonSize(DependencyObject d) => (AntSize)d.GetValue(ButtonSizeProperty);
        public static void SetButtonSize(DependencyObject d, AntSize value) => d.SetValue(ButtonSizeProperty, value);

        public static readonly DependencyProperty IsDangerProperty = DependencyProperty.RegisterAttached(
            "IsDanger", typeof(bool), typeof(Ant), new FrameworkPropertyMetadata(false));

        public static bool GetIsDanger(DependencyObject d) => (bool)d.GetValue(IsDangerProperty);
        public static void SetIsDanger(DependencyObject d, bool value) => d.SetValue(IsDangerProperty, value);

        public static readonly DependencyProperty IsLoadingProperty = DependencyProperty.RegisterAttached(
            "IsLoading", typeof(bool), typeof(Ant), new FrameworkPropertyMetadata(false));

        public static bool GetIsLoading(DependencyObject d) => (bool)d.GetValue(IsLoadingProperty);
        public static void SetIsLoading(DependencyObject d, bool value) => d.SetValue(IsLoadingProperty, value);

        /// <summary>Block 按钮：撑满父容器宽度（等价于 antd 的 block）。</summary>
        public static readonly DependencyProperty IsBlockProperty = DependencyProperty.RegisterAttached(
            "IsBlock", typeof(bool), typeof(Ant),
            new FrameworkPropertyMetadata(false, (d, e) =>
            {
                if (d is FrameworkElement fe)
                    fe.HorizontalAlignment = (bool)e.NewValue ? HorizontalAlignment.Stretch : HorizontalAlignment.Left;
            }));

        public static bool GetIsBlock(DependencyObject d) => (bool)d.GetValue(IsBlockProperty);
        public static void SetIsBlock(DependencyObject d, bool value) => d.SetValue(IsBlockProperty, value);

        public static readonly DependencyProperty IconProperty = DependencyProperty.RegisterAttached(
            "Icon", typeof(string), typeof(Ant), new FrameworkPropertyMetadata(string.Empty));

        public static string GetIcon(DependencyObject d) => (string)d.GetValue(IconProperty);
        public static void SetIcon(DependencyObject d, string value) => d.SetValue(IconProperty, value);

        public static readonly DependencyProperty IconPlacementProperty = DependencyProperty.RegisterAttached(
            "IconPlacement", typeof(IconPlacement), typeof(Ant), new FrameworkPropertyMetadata(IconPlacement.Left));

        public static IconPlacement GetIconPlacement(DependencyObject d) => (IconPlacement)d.GetValue(IconPlacementProperty);
        public static void SetIconPlacement(DependencyObject d, IconPlacement value) => d.SetValue(IconPlacementProperty, value);

        /// <summary>气泡卡片展开中：True 时触发器按钮保持悬停配色，避免弹出后前景色“消失”。</summary>
        public static readonly DependencyProperty PopoverActiveProperty = DependencyProperty.RegisterAttached(
            "PopoverActive", typeof(bool), typeof(Ant),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetPopoverActive(DependencyObject d) => (bool)d.GetValue(PopoverActiveProperty);
        public static void SetPopoverActive(DependencyObject d, bool value) => d.SetValue(PopoverActiveProperty, value);

        public static readonly DependencyProperty GhostProperty = DependencyProperty.RegisterAttached(
            "Ghost", typeof(bool), typeof(Ant), new FrameworkPropertyMetadata(false));

        public static bool GetGhost(DependencyObject d) => (bool)d.GetValue(GhostProperty);
        public static void SetGhost(DependencyObject d, bool value) => d.SetValue(GhostProperty, value);

        public static readonly DependencyProperty ShapeProperty = DependencyProperty.RegisterAttached(
            "Shape", typeof(ButtonShape), typeof(Ant), new FrameworkPropertyMetadata(ButtonShape.Default));

        public static ButtonShape GetShape(DependencyObject d) => (ButtonShape)d.GetValue(ShapeProperty);
        public static void SetShape(DependencyObject d, ButtonShape value) => d.SetValue(ShapeProperty, value);

        /// <summary>antd 5.21 color：与 Variant / ColorVariant 组合出任意配色。</summary>
        public static readonly DependencyProperty ColorProperty = DependencyProperty.RegisterAttached(
            "Color", typeof(ButtonColor), typeof(Ant),
            new FrameworkPropertyMetadata(ButtonColor.Default, (d, _) => ButtonColorPainter.OnChanged(d)));

        public static ButtonColor GetColor(DependencyObject d) => (ButtonColor)d.GetValue(ColorProperty);
        public static void SetColor(DependencyObject d, ButtonColor value) => d.SetValue(ColorProperty, value);

        /// <summary>antd 5.21 variant（solid / outlined / dashed / filled / text / link），与 color 正交。</summary>
        public static readonly DependencyProperty ColorVariantProperty = DependencyProperty.RegisterAttached(
            "ColorVariant", typeof(ColorVariant), typeof(Ant),
            new FrameworkPropertyMetadata(ColorVariant.Outlined, (d, _) => ButtonColorPainter.OnChanged(d)));

        public static ColorVariant GetColorVariant(DependencyObject d) => (ColorVariant)d.GetValue(ColorVariantProperty);
        public static void SetColorVariant(DependencyObject d, ColorVariant value) => d.SetValue(ColorVariantProperty, value);

        // ---------- Input ----------
        public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.RegisterAttached(
            "Placeholder", typeof(string), typeof(Ant), new FrameworkPropertyMetadata(string.Empty));

        public static string GetPlaceholder(DependencyObject d) => (string)d.GetValue(PlaceholderProperty);
        public static void SetPlaceholder(DependencyObject d, string value) => d.SetValue(PlaceholderProperty, value);

        public static readonly DependencyProperty StatusProperty = DependencyProperty.RegisterAttached(
            "Status", typeof(Status), typeof(Ant), new FrameworkPropertyMetadata(Status.Default));

        public static Status GetStatus(DependencyObject d) => (Status)d.GetValue(StatusProperty);
        public static void SetStatus(DependencyObject d, Status value) => d.SetValue(StatusProperty, value);

        // ---------- 通用 ----------
        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached(
            "CornerRadius", typeof(CornerRadius), typeof(Ant), new FrameworkPropertyMetadata(new CornerRadius(6)));

        public static CornerRadius GetCornerRadius(DependencyObject d) => (CornerRadius)d.GetValue(CornerRadiusProperty);
        public static void SetCornerRadius(DependencyObject d, CornerRadius value) => d.SetValue(CornerRadiusProperty, value);
    }

    /// <summary>Menu 的数据项（Lookless，仅承载数据，模板在 AntNavigation.xaml 中）<para>English: WPF implementation of the antd Menu Item component.</para></summary>
    public class AntMenuItem
    {
        /// <summary>文本。<para>English: Gets or sets the Text value.</para></summary>
        public string Text { get; set; } = string.Empty;
        /// <summary>图标。<para>English: Gets or sets the Icon value.</para></summary>
        public string Icon { get; set; } = string.Empty;
        /// <summary>获取或设置 Key。<para>English: Gets or sets the Key value.</para></summary>
        public string Key { get; set; } = string.Empty;
        /// <summary>获取或设置 Tag。<para>English: Gets or sets the Tag value.</para></summary>
        public object? Tag { get; set; }
    }
    /// <summary>步骤条单项：标题、描述与状态<para>English: WPF implementation of the antd Step Item component.</para></summary>

    public class AntStepItem : System.ComponentModel.INotifyPropertyChanged
    {
        private StepStatus _status = StepStatus.Wait;
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>

        public string Title { get; set; } = string.Empty;
        /// <summary>描述文字。<para>English: Gets or sets the Description value.</para></summary>
        public string Description { get; set; } = string.Empty;
        /// <summary>状态。<para>English: Gets or sets the Status value.</para></summary>

        public StepStatus Status
        {
            get => _status;
            set
            {
                if (_status == value) return;
                _status = value;
                PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(nameof(Status)));
            }
        }

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
    }
    /// <summary>描述列表单项：标签、值与跨列数<para>English: WPF implementation of the antd Description Item component.</para></summary>

    public class AntDescriptionItem
    {
        /// <summary>标签文字。<para>English: Gets or sets the Label value.</para></summary>
        public string Label { get; set; } = string.Empty;
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>
        public string Value { get; set; } = string.Empty;
        /// <summary>跨列数。<para>English: Gets or sets the Span value.</para></summary>
        public int Span { get; set; } = 1;
    }
    /// <summary>时间轴单项：标题、时间、内容与节点颜色<para>English: WPF implementation of the antd Timeline Item component.</para></summary>

    public class AntTimelineItem
    {
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>时间值。<para>English: Gets or sets the Time value.</para></summary>
        public string Time { get; set; } = string.Empty;
        /// <summary>内容。<para>English: Gets or sets the Content value.</para></summary>
        public string Content { get; set; } = string.Empty;
        /// <summary>状态。<para>English: Gets or sets the Status value.</para></summary>
        public Status Status { get; set; } = Status.Default;
        /// <summary>轴外侧的标签文字（antd label）。</summary>
        public string Label { get; set; } = string.Empty;
        /// <summary>单条覆盖排列位置（antd position），默认跟随 Timeline.Mode。</summary>
        public TimelineItemPosition Position { get; set; } = TimelineItemPosition.Inherit;
        /// <summary>自定义节点圆点颜色（antd color），为空时按 Status 着色。</summary>
        public System.Windows.Media.Brush? DotColor { get; set; }
        /// <summary>自定义节点内容（antd dot），替换默认圆点。</summary>
        public object? Dot { get; set; }
        /// <summary>交替模式下该条是否排在轴线右侧（由 AntTimeline 按索引计算）。</summary>
        public bool IsAlternateRight { get; set; }
    }

    /// <summary>单条时间轴的排列位置。</summary>
    public enum TimelineItemPosition
    {
        Inherit,
        Left,
        Right,
    }
    /// <summary>标签页项：表头与内容<para>English: WPF implementation of the antd Tab Item component.</para></summary>

    public class AntTabItem
    {
        /// <summary>头部内容。<para>English: Gets or sets the Header value.</para></summary>
        public string Header { get; set; } = string.Empty;
        /// <summary>内容。<para>English: Gets or sets the Content value.</para></summary>
        public object? Content { get; set; }
    }
}
