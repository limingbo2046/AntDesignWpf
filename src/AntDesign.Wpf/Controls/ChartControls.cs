using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>折线标记的绘制形状，对应 Ant Design Charts 的 shapeField。</summary>
    public enum LineShape
    {
        /// <summary>直线段连接。</summary>
        Line,
        /// <summary>平滑曲线（Catmull-Rom 转三次贝塞尔）。</summary>
        Smooth,
        /// <summary>先竖后横（step-after）。</summary>
        Vh,
        /// <summary>先横后竖（step-before）。</summary>
        Hv,
        /// <summary>横-竖-横（step-mid）。</summary>
        Hvh,
        /// <summary>变宽折线（trail）：线宽随数值大小变化，用填充多边形绘制。</summary>
        Trail
    }

    /// <summary>
    /// 单个系列的线型样式，等价于 Web 端 style 字段的回调写法（按系列名下发）。
    /// 只填需要的项即可，未填的沿用图表级默认值。
    /// </summary>
    public sealed class ChartSeriesStyle
    {
        /// <summary>系列线色，缺省沿用调色板。</summary>
        public Color? Color { get; set; }

        /// <summary>线宽。</summary>
        public double? Width { get; set; }

        /// <summary>虚线节奏，如 4,4；置空为实线。</summary>
        public DoubleCollection? Dash { get; set; }

        /// <summary>线透明度（0~1）。</summary>
        public double? Opacity { get; set; }

        /// <summary>该系列的线形，可单独用阶梯/平滑/变宽。</summary>
        public LineShape? Shape { get; set; }
    }

    /// <summary>图上标注（annotations）：一条灰底文字 + 引线，指向某个数据位置。</summary>
    public sealed class ChartAnnotation
    {
        /// <summary>横轴值（类别轴用序号，时间轴用时间戳，数值轴用数值）。</summary>
        public double X { get; set; }

        /// <summary>纵轴值；为空时贴在绘图区顶部。</summary>
        public double? Y { get; set; }

        /// <summary>标注文字。</summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>文字底色，缺省浅灰。</summary>
        public Brush? Background { get; set; }

        /// <summary>文字色，缺省次要文字色。</summary>
        public Brush? Foreground { get; set; }
    }

    /// <summary>数据点标记形状。</summary>
    public enum PointShape
    {
        Circle,
        Square,
        Diamond,
        Triangle,
        Cross,
        Line
    }

    /// <summary>归一化的基准，对应 Web 端 normalize.basis。</summary>
    public enum ChartNormalizeBasis
    {
        /// <summary>每个系列的第一点作为 100。</summary>
        First,
        /// <summary>每个系列的最后一点作为 100。</summary>
        Last,
        /// <summary>系列最大值作为 100。</summary>
        Max,
        /// <summary>系列最小值作为 100。</summary>
        Min,
        /// <summary>系列平均值作为 100。</summary>
        Mean
    }

    /// <summary>图例位置。</summary>
    public enum ChartLegendPosition
    {
        Top,
        Bottom
    }

    /// <summary>框选区间变化（拖选完成或双击复位）时携带的横轴范围。</summary>
    public sealed class ChartXRangeEventArgs : EventArgs
    {
        public ChartXRangeEventArgs(double? min, double? max)
        {
            Min = min;
            Max = max;
        }

        /// <summary>区间下限，复位后为 null。</summary>
        public double? Min { get; }

        /// <summary>区间上限，复位后为 null。</summary>
        public double? Max { get; }

        /// <summary>是否处于框选状态。</summary>
        public bool IsFiltered => Min.HasValue && Max.HasValue;
    }

    /// <summary>点击图表时携带的数据，对应 Web 端的 plot:click / element:click。</summary>
    public sealed class ChartClickEventArgs : RoutedEventArgs
    {
        public ChartClickEventArgs(RoutedEvent routedEvent, object source,
            double x, string xLabel, IReadOnlyList<ChartDataPoint> points, object? item)
            : this(routedEvent, source, x, xLabel, points, item, default)
        {
        }

        public ChartClickEventArgs(RoutedEvent routedEvent, object source,
            double x, string xLabel, IReadOnlyList<ChartDataPoint> points, object? item, Point position)
            : base(routedEvent, source)
        {
            X = x;
            XLabel = xLabel;
            Points = points;
            Item = item;
            Position = position;
        }

        /// <summary>点击位置（控件坐标），可直接回传给 GetDataAt。</summary>
        public Point Position { get; }

        /// <summary>点击位置映射到的横轴值（分类轴为序号）。</summary>
        public double X { get; }

        /// <summary>横轴的显示文本。</summary>
        public string XLabel { get; }

        /// <summary>该横轴位置下所有可见系列的数据点。</summary>
        public IReadOnlyList<ChartDataPoint> Points { get; }

        /// <summary>第一个系列对应的原始数据对象。</summary>
        public object? Item { get; }
    }

    /// <summary>某一横轴位置上的单点数据。</summary>
    public sealed class ChartDataPoint
    {
        public ChartDataPoint(string series, double value, object? item)
        {
            Series = series;
            Value = value;
            Item = item;
        }
        /// <summary>获取或设置 Series。<para>English: Gets or sets the Series value.</para></summary>

        public string Series { get; }
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>
        public double Value { get; }
        /// <summary>获取或设置 Item。<para>English: Gets or sets the Item value.</para></summary>
        public object? Item { get; }
    }

    /// <summary>
    /// 折线图：对标 Ant Design Charts 的 Line 组件。
    /// 内部沿用「视图 / 绘制 / 主区 / 内容」四层盒模型，padding 默认 auto —— 由标题、图例、
    /// 坐标轴标签的实际尺寸动态算出，无需手工预留空间。
    /// <para>English: WPF implementation of the antd Line Chart component.</para></summary>
    public class AntLineChart : FrameworkElement
    {
        /// <summary>无障碍：图表按 Image 语义暴露标题（可用 AutomationProperties.Name 覆盖）。
        /// <para>English: Exposes the chart as an image node with its title.</para></summary>
        protected override System.Windows.Automation.Peers.AutomationPeer OnCreateAutomationPeer() =>
            new AntAutomationPeer(this);

        // ============ 依赖属性 ============

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnDataChanged);
        public static readonly DependencyProperty XFieldProperty = Reg("XField", "x", OnDataChanged);
        public static readonly DependencyProperty YFieldProperty = Reg("YField", "y", OnDataChanged);
        public static readonly DependencyProperty SeriesNameProperty = Reg("SeriesName", string.Empty, OnDataChanged);
        public static readonly DependencyProperty SeriesFieldProperty = Reg("SeriesField", string.Empty, OnDataChanged);
        public static readonly DependencyProperty ColorFieldProperty = Reg("ColorField", string.Empty, OnDataChanged);

        /// <summary>所有系列统一使用的描边色（同色多折线）；设置后忽略调色板。</summary>
        public static readonly DependencyProperty LineColorProperty = Reg<Brush?>("LineColor", null, OnDataChanged);

        /// <summary>指数归一化：把每个系列的基准点对齐到 100，比较相对涨跌。</summary>
        public static readonly DependencyProperty NormalizeProperty = Reg("Normalize", false, OnDataChanged);
        public static readonly DependencyProperty NormalizeBasisProperty =
            Reg("NormalizeBasis", ChartNormalizeBasis.First, OnDataChanged);

        /// <summary>按区段着色的字段（折线按天气分色）：相邻两点之间那一段用前一点的分类值决定颜色。</summary>
        public static readonly DependencyProperty SegmentFieldProperty = Reg("SegmentField", string.Empty, OnDataChanged);

        /// <summary>区段分类到颜色的映射，等价于 scale.color.range 的显式指定。</summary>
        public static readonly DependencyProperty SegmentColorsProperty = Reg<IDictionary?>("SegmentColors", null, OnDataChanged);

        /// <summary>阈值分色：纵轴值超过该阈值的折线段用 ThresholdColor 描边，NaN 为关闭。</summary>
        public static readonly DependencyProperty ThresholdProperty = Reg("Threshold", double.NaN, OnDataChanged);

        /// <summary>末端标注文本取自哪个字段；为空时用系列名，对应 label.text + selector: 'last'。</summary>
        public static readonly DependencyProperty EndLabelFieldProperty = Reg("EndLabelField", string.Empty, OnDataChanged);
        public static readonly DependencyProperty EndLabelFontSizeProperty = Reg("EndLabelFontSize", 11d, OnVisualChanged);
        public static readonly DependencyProperty EndLabelColorProperty = Reg<Brush?>("EndLabelColor", null, OnVisualChanged);
        public static readonly DependencyProperty ThresholdColorProperty = Reg<Brush?>("ThresholdColor", null, OnVisualChanged);
        public static readonly DependencyProperty ShowThresholdLineProperty = Reg("ShowThresholdLine", true, OnVisualChanged);

        /// <summary>底部范围滑块，对应 Web 端 slider: { x: true }。</summary>
        public static readonly DependencyProperty ShowSliderProperty = Reg("ShowSlider", false, OnVisualChanged, true);

        /// <summary>图上标注列表，对应 Web 端 annotations 配置。</summary>
        public static readonly DependencyProperty AnnotationsProperty = Reg<IList?>("Annotations", null, OnVisualChanged);

        public static readonly DependencyProperty ShapeProperty = Reg("Shape", LineShape.Line, OnVisualChanged);
        public static readonly DependencyProperty LineWidthProperty = Reg("LineWidth", 2d, OnVisualChanged);
        public static readonly DependencyProperty LineDashProperty = Reg<DoubleCollection?>("LineDash", null, OnVisualChanged);
        public static readonly DependencyProperty LineOpacityProperty = Reg("LineOpacity", 1d, OnVisualChanged);
        public static readonly DependencyProperty SmoothTensionProperty = Reg("SmoothTension", 0.5d, OnVisualChanged);

        /// <summary>手绘风格：折线顶点加确定性抖动并叠一条淡描边，模拟手绘草稿。</summary>
        public static readonly DependencyProperty HandDrawnProperty = Reg("HandDrawn", false, OnVisualChanged);

        public static readonly DependencyProperty ShowPointProperty = Reg("ShowPoint", false, OnVisualChanged);
        public static readonly DependencyProperty PointShapeProperty = Reg("PointShape", PointShape.Circle, OnVisualChanged);
        public static readonly DependencyProperty PointSizeProperty = Reg("PointSize", 4d, OnVisualChanged);

        public static readonly DependencyProperty AreaProperty = Reg("Area", false, OnVisualChanged);
        public static readonly DependencyProperty AreaBrushProperty = Reg<Brush?>("AreaBrush", null, OnVisualChanged);
        public static readonly DependencyProperty SeriesDashProperty = Reg<IDictionary?>("SeriesDash", null, OnVisualChanged);
        public static readonly DependencyProperty SeriesOpacityProperty = Reg<IDictionary?>("SeriesOpacity", null, OnVisualChanged);

        /// <summary>按系列名下发完整线型（颜色/线宽/虚线/透明度/形状），键为系列名。</summary>
        public static readonly DependencyProperty SeriesStyleProperty = Reg<IDictionary?>("SeriesStyle", null, OnDataChanged);

        /// <summary>变宽折线的最小线宽（对应 trail 的细端）。</summary>
        public static readonly DependencyProperty TrailMinWidthProperty = Reg("TrailMinWidth", 1.5d, OnVisualChanged);

        /// <summary>变宽折线的最大线宽（对应 trail 的粗端）。</summary>
        public static readonly DependencyProperty TrailMaxWidthProperty = Reg("TrailMaxWidth", 10d, OnVisualChanged);

        public static readonly DependencyProperty PaletteProperty = Reg<IEnumerable?>("Palette", null, OnDataChanged);

        public static readonly DependencyProperty YMinProperty = Reg("YMin", double.NaN, OnDataChanged);
        public static readonly DependencyProperty YMaxProperty = Reg("YMax", double.NaN, OnDataChanged);
        public static readonly DependencyProperty NiceYProperty = Reg("NiceY", true, OnDataChanged);
        public static readonly DependencyProperty XPadProperty = Reg("XPad", 0.5d, OnDataChanged);

        public static readonly DependencyProperty YLabelFormatProperty = Reg("YLabelFormat", string.Empty, OnVisualChanged);
        public static readonly DependencyProperty XLabelFormatProperty = Reg("XLabelFormat", string.Empty, OnVisualChanged);

        public static readonly DependencyProperty ShowXAxisProperty = Reg("ShowXAxis", true, OnDataChanged);
        public static readonly DependencyProperty ShowYAxisProperty = Reg("ShowYAxis", true, OnDataChanged);
        public static readonly DependencyProperty ShowXGridProperty = Reg("ShowXGrid", false, OnVisualChanged);
        public static readonly DependencyProperty ShowYGridProperty = Reg("ShowYGrid", true, OnVisualChanged);
        public static readonly DependencyProperty XAxisTitleProperty = Reg("XAxisTitle", string.Empty, OnDataChanged);
        public static readonly DependencyProperty YAxisTitleProperty = Reg("YAxisTitle", string.Empty, OnDataChanged);

        public static readonly DependencyProperty ShowLegendProperty = Reg("ShowLegend", true, OnDataChanged);
        public static readonly DependencyProperty LegendPositionProperty = Reg("LegendPosition", ChartLegendPosition.Top, OnDataChanged);

        public static readonly DependencyProperty TitleProperty = Reg("Title", string.Empty, OnDataChanged);
        public static readonly DependencyProperty SubtitleProperty = Reg("Subtitle", string.Empty, OnDataChanged);

        public static readonly DependencyProperty ShowTooltipProperty = Reg("ShowTooltip", true, OnVisualChanged);
        public static readonly DependencyProperty ShowEndLabelProperty = Reg("ShowEndLabel", false, OnDataChanged);
        public static readonly DependencyProperty ConnectNullsProperty = Reg("ConnectNulls", false, OnDataChanged);
        public static readonly DependencyProperty ConnectStrokeProperty = Reg<Brush?>("ConnectStroke", null, OnVisualChanged);
        public static readonly DependencyProperty ConnectDashProperty = Reg<DoubleCollection?>("ConnectDash", null, OnVisualChanged);
        public static readonly DependencyProperty BrushFilterProperty = Reg("BrushFilter", false, OnVisualChanged);

        public static readonly DependencyProperty AnimateProperty = Reg("Animate", true, OnVisualChanged);
        public static readonly DependencyProperty AnimationDurationProperty = Reg("AnimationDuration", 600, OnVisualChanged);
        public static readonly DependencyProperty AutoFitProperty = Reg("AutoFit", true, OnVisualChanged, true);
        public static readonly DependencyProperty DesignWidthProperty = Reg("DesignWidth", 640d, OnVisualChanged, true);
        public static readonly DependencyProperty DesignHeightProperty = Reg("DesignHeight", 480d, OnVisualChanged, true);

        public static readonly DependencyProperty ChartMarginProperty = Reg("ChartMargin", 16d, OnVisualChanged, true);
        public static readonly DependencyProperty ChartPaddingProperty = Reg("ChartPadding", new Thickness(double.NaN), OnVisualChanged, true);
        public static readonly DependencyProperty ChartInsetProperty = Reg("ChartInset", new Thickness(0), OnVisualChanged, true);

        public static readonly DependencyProperty ChartBackgroundProperty = Reg<Brush?>("ChartBackground", null, OnVisualChanged);
        public static readonly DependencyProperty TextBrushProperty = Reg<Brush?>("TextBrush", null, OnVisualChanged);
        public static readonly DependencyProperty SecondaryTextBrushProperty = Reg<Brush?>("SecondaryTextBrush", null, OnVisualChanged);
        public static readonly DependencyProperty GridBrushProperty = Reg<Brush?>("GridBrush", null, OnVisualChanged);
        public static readonly DependencyProperty AxisBrushProperty = Reg<Brush?>("AxisBrush", null, OnVisualChanged);
        public static readonly DependencyProperty CrosshairBrushProperty = Reg<Brush?>("CrosshairBrush", null, OnVisualChanged);

        /// <summary>强调色，框选选区、选中态等交互反馈使用，缺省取 AntPrimaryBrush。</summary>
        public static readonly DependencyProperty AccentBrushProperty = Reg<Brush?>("AccentBrush", null, OnVisualChanged);

        public static readonly DependencyProperty TooltipBackgroundProperty = Reg<Brush?>("TooltipBackground", null, OnVisualChanged);
        public static readonly DependencyProperty TooltipBorderBrushProperty = Reg<Brush?>("TooltipBorderBrush", null, OnVisualChanged);
        public static readonly DependencyProperty TooltipFollowSpeedProperty = Reg("TooltipFollowSpeed", 0.32, OnVisualChanged);

        public static readonly RoutedEvent ElementClickEvent = EventManager.RegisterRoutedEvent(
            "ElementClick", RoutingStrategy.Bubble, typeof(EventHandler<ChartClickEventArgs>), typeof(AntLineChart));

        // ============ 内部状态 ============

        private static readonly Color[] DefaultPalette =
        {
            Color.FromRgb(0x5B, 0x8F, 0xF9), Color.FromRgb(0x5A, 0xD8, 0xA6),
            Color.FromRgb(0x5D, 0x70, 0x92), Color.FromRgb(0xF6, 0xBD, 0x16),
            Color.FromRgb(0xE8, 0x68, 0x4A), Color.FromRgb(0x6D, 0xC8, 0xEC),
            Color.FromRgb(0x92, 0x70, 0xCA), Color.FromRgb(0xFF, 0x9D, 0x4D),
            Color.FromRgb(0x26, 0x9A, 0x99), Color.FromRgb(0xFF, 0x99, 0xC3)
        };

        private static readonly Dictionary<(Type, string), MemberInfo?> MemberCache = new();

        private readonly List<LineSeries> _series = new();
        private readonly List<string> _categories = new();
        private readonly List<(Rect Bounds, LineSeries Series)> _legendHits = new();
        private readonly DispatcherTimer _animTimer;

        private ChartLayout? _layout;
        private bool _dirty = true;
        private bool _empty;

        private bool _xIsCategory;
        private bool _xIsTime;
        private double _xDomainMin;
        private double _xDomainMax;
        private double _yDomainMin;
        private double _yDomainMax;

        private double? _filterMin;
        private double? _filterMax;

        private int _hoverIndex = -1;

        // 区段着色：分类值 → 颜色，以及图例顺序
        private readonly Dictionary<string, Brush> _segmentMap = new Dictionary<string, Brush>(StringComparer.Ordinal);
        private readonly List<(string Key, Brush Brush)> _segmentLegend = new List<(string, Brush)>();

        // 范围滑块：完整区间 + 拖动状态（0 无 / 1 左把手 / 2 右把手 / 3 整窗）
        private const double SliderHeight = 42;
        private double _xFullMin;
        private double _xFullMax = 1;
        private int _sliderDrag;
        private double _sliderGrabOffset;

        // 点击取值后在图上留下的标记位置（domain x）与标签
        private double? _pinX;
        private string _pinLabel = string.Empty;

        private bool _dragging;
        private Point _dragStart;
        private Point _dragCurrent;
        private Rect _filterBadgeRect = Rect.Empty;

        private double _reveal = 1;
        private DateTime _animStart;
        private double _animDuration = 600;

        // 数据面板（tooltip）：随鼠标连续平移 + 平滑插值
        private readonly DispatcherTimer _tipTimer;
        private readonly List<(Brush Brush, string Name, string Value)> _tipRows = new();

        // 点击取值后固定在落点旁的数面板
        private readonly List<(Brush Brush, string Name, string Value)> _pinRows = new();
        private string _pinTitle = string.Empty;
        private double _pinTipX, _pinTipY, _pinTipW = 140, _pinTipH = 60;
        private bool _pinTipVisible;
        private bool _tipVisible;
        private string _tipTitle = string.Empty;
        private string _tipKey = string.Empty;
        private double _crossX;
        private double _tipX;
        private double _tipY;
        private double _tipTargetX;
        private double _tipTargetY;
        private double _tipW = 140;
        private double _tipH = 60;

        public AntLineChart()
        {
            _animTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            _animTimer.Tick += OnAnimationTick;

            _tipTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            _tipTimer.Tick += OnTooltipTick;

            Unloaded += (_, _) =>
            {
                _animTimer.Stop();
                _tipTimer.Stop();
            };
            Loaded += (_, _) => InvalidateVisual();

            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
            SetResourceReference(AxisBrushProperty, "AntBorderBrush");
            SetResourceReference(CrosshairBrushProperty, "AntTextTertiaryBrush");
            SetResourceReference(AccentBrushProperty, "AntPrimaryBrush");
            SetResourceReference(TooltipBackgroundProperty, "AntBgElevatedBrush");
            SetResourceReference(TooltipBorderBrushProperty, "AntBorderSecondaryBrush");
        }

        // ============ 属性访问器 ============
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 XField。<para>English: Gets or sets the XField value.</para></summary>
        public string XField { get => (string)GetValue(XFieldProperty); set => SetValue(XFieldProperty, value); }
        /// <summary>获取或设置 YField。<para>English: Gets or sets the YField value.</para></summary>
        public string YField { get => (string)GetValue(YFieldProperty); set => SetValue(YFieldProperty, value); }

        /// <summary>单系列时的系列名（用于图例与末端标注），缺省回退到 yField。</summary>
        public string SeriesName { get => (string)GetValue(SeriesNameProperty); set => SetValue(SeriesNameProperty, value); }
        /// <summary>获取或设置 SeriesField。<para>English: Gets or sets the SeriesField value.</para></summary>
        public string SeriesField { get => (string)GetValue(SeriesFieldProperty); set => SetValue(SeriesFieldProperty, value); }
        /// <summary>获取或设置 ColorField。<para>English: Gets or sets the ColorField value.</para></summary>
        public string ColorField { get => (string)GetValue(ColorFieldProperty); set => SetValue(ColorFieldProperty, value); }

        /// <summary>
        /// 统一描边色。对应 Web 端 colorField 写成常量颜色的用法（如 colorField: 'steelblue'），
        /// 所有系列共用一种颜色，仍按 SeriesField 分成多条线。
        /// </summary>
        public Brush? LineColor { get => (Brush?)GetValue(LineColorProperty); set => SetValue(LineColorProperty, value); }

        /// <summary>
        /// 指数归一化，对应 Web 端 normalize: { basis: 'first', groupBy: 'color' }。
        /// 每条系列按基准点缩放到 100，于是不同量级的指数可以在同一张图上比相对涨跌。
        /// </summary>
        public bool Normalize { get => (bool)GetValue(NormalizeProperty); set => SetValue(NormalizeProperty, value); }

        /// <summary>归一化基准点，对应 normalize.basis。</summary>
        public ChartNormalizeBasis NormalizeBasis
        {
            get => (ChartNormalizeBasis)GetValue(NormalizeBasisProperty);
            set => SetValue(NormalizeBasisProperty, value);
        }

        /// <summary>按区段着色的字段，设置后折线按该字段的取值逐段换色（如图例按天气分类）。</summary>
        public string SegmentField { get => (string)GetValue(SegmentFieldProperty); set => SetValue(SegmentFieldProperty, value); }

        /// <summary>区段分类 → 颜色；未给出时按出现顺序取调色板。</summary>
        public IDictionary? SegmentColors { get => (IDictionary?)GetValue(SegmentColorsProperty); set => SetValue(SegmentColorsProperty, value); }

        /// <summary>阈值，对应 Web 端 color: { type: 'threshold', domain: [55], range: [...] }。</summary>
        public double Threshold { get => (double)GetValue(ThresholdProperty); set => SetValue(ThresholdProperty, value); }

        /// <summary>末端标注文本的来源字段；为空则用系列名（label.text: 'Symbol', selector: 'last'）。</summary>
        public string EndLabelField { get => (string)GetValue(EndLabelFieldProperty); set => SetValue(EndLabelFieldProperty, value); }

        /// <summary>末端标注字号，默认 11。</summary>
        public double EndLabelFontSize { get => (double)GetValue(EndLabelFontSizeProperty); set => SetValue(EndLabelFontSizeProperty, value); }

        /// <summary>末端标注颜色；为空时跟随系列色。</summary>
        public Brush? EndLabelColor { get => (Brush?)GetValue(EndLabelColorProperty); set => SetValue(EndLabelColorProperty, value); }

        /// <summary>超过阈值那一段的颜色，默认 AntV 红 #F4664A。</summary>
        public Brush? ThresholdColor { get => (Brush?)GetValue(ThresholdColorProperty); set => SetValue(ThresholdColorProperty, value); }

        /// <summary>是否画一条阈值参考虚线。</summary>
        public bool ShowThresholdLine { get => (bool)GetValue(ShowThresholdLineProperty); set => SetValue(ShowThresholdLineProperty, value); }

        /// <summary>底部范围滑块：拖动窗口聚焦某段横轴区间，双击滑块恢复完整范围。</summary>
        public bool ShowSlider { get => (bool)GetValue(ShowSliderProperty); set => SetValue(ShowSliderProperty, value); }

        /// <summary>图上标注列表，元素为 <see cref="ChartAnnotation"/>。</summary>
        public IList? Annotations { get => (IList?)GetValue(AnnotationsProperty); set => SetValue(AnnotationsProperty, value); }
        /// <summary>形状。<para>English: Gets or sets the Shape value.</para></summary>

        public LineShape Shape { get => (LineShape)GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
        /// <summary>获取或设置 LineWidth。<para>English: Gets or sets the LineWidth value.</para></summary>
        public double LineWidth { get => (double)GetValue(LineWidthProperty); set => SetValue(LineWidthProperty, value); }
        /// <summary>获取或设置 LineDash。<para>English: Gets or sets the LineDash value.</para></summary>
        public DoubleCollection? LineDash { get => (DoubleCollection?)GetValue(LineDashProperty); set => SetValue(LineDashProperty, value); }
        /// <summary>获取或设置 LineOpacity。<para>English: Gets or sets the LineOpacity value.</para></summary>
        public double LineOpacity { get => (double)GetValue(LineOpacityProperty); set => SetValue(LineOpacityProperty, value); }
        /// <summary>获取或设置 SmoothTension。<para>English: Gets or sets the SmoothTension value.</para></summary>
        public double SmoothTension { get => (double)GetValue(SmoothTensionProperty); set => SetValue(SmoothTensionProperty, value); }
        /// <summary>获取或设置 HandDrawn。<para>English: Gets or sets the HandDrawn value.</para></summary>

        public bool HandDrawn { get => (bool)GetValue(HandDrawnProperty); set => SetValue(HandDrawnProperty, value); }
        /// <summary>获取或设置 ShowPoint。<para>English: Gets or sets the ShowPoint value.</para></summary>

        public bool ShowPoint { get => (bool)GetValue(ShowPointProperty); set => SetValue(ShowPointProperty, value); }
        /// <summary>获取或设置 PointShape。<para>English: Gets or sets the PointShape value.</para></summary>
        public PointShape PointShape { get => (PointShape)GetValue(PointShapeProperty); set => SetValue(PointShapeProperty, value); }
        /// <summary>获取或设置 PointSize。<para>English: Gets or sets the PointSize value.</para></summary>
        public double PointSize { get => (double)GetValue(PointSizeProperty); set => SetValue(PointSizeProperty, value); }
        /// <summary>获取或设置 Area。<para>English: Gets or sets the Area value.</para></summary>

        public bool Area { get => (bool)GetValue(AreaProperty); set => SetValue(AreaProperty, value); }
        /// <summary>获取或设置 AreaBrush。<para>English: Gets or sets the AreaBrush value.</para></summary>
        public Brush? AreaBrush { get => (Brush?)GetValue(AreaBrushProperty); set => SetValue(AreaBrushProperty, value); }

        /// <summary>按系列名指定虚线节奏，等价于 Web 端 style.lineDash 的回调形式。</summary>
        public IDictionary? SeriesDash { get => (IDictionary?)GetValue(SeriesDashProperty); set => SetValue(SeriesDashProperty, value); }

        /// <summary>按系列名指定线透明度，等价于 Web 端 style.opacity 的回调形式。</summary>
        public IDictionary? SeriesOpacity { get => (IDictionary?)GetValue(SeriesOpacityProperty); set => SetValue(SeriesOpacityProperty, value); }

        /// <summary>按系列名下发完整线型：颜色、线宽、虚线、透明度、形状。</summary>
        public IDictionary? SeriesStyle { get => (IDictionary?)GetValue(SeriesStyleProperty); set => SetValue(SeriesStyleProperty, value); }

        /// <summary>变宽折线的最细处线宽。</summary>
        public double TrailMinWidth { get => (double)GetValue(TrailMinWidthProperty); set => SetValue(TrailMinWidthProperty, value); }

        /// <summary>变宽折线的最粗处线宽。</summary>
        public double TrailMaxWidth { get => (double)GetValue(TrailMaxWidthProperty); set => SetValue(TrailMaxWidthProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>

        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>获取或设置 YMin。<para>English: Gets or sets the YMin value.</para></summary>

        public double YMin { get => (double)GetValue(YMinProperty); set => SetValue(YMinProperty, value); }
        /// <summary>获取或设置 YMax。<para>English: Gets or sets the YMax value.</para></summary>
        public double YMax { get => (double)GetValue(YMaxProperty); set => SetValue(YMaxProperty, value); }
        /// <summary>获取或设置 NiceY。<para>English: Gets or sets the NiceY value.</para></summary>
        public bool NiceY { get => (bool)GetValue(NiceYProperty); set => SetValue(NiceYProperty, value); }
        /// <summary>获取或设置 XPad。<para>English: Gets or sets the XPad value.</para></summary>
        public double XPad { get => (double)GetValue(XPadProperty); set => SetValue(XPadProperty, value); }
        /// <summary>获取或设置 YLabelFormat。<para>English: Gets or sets the YLabelFormat value.</para></summary>

        public string YLabelFormat { get => (string)GetValue(YLabelFormatProperty); set => SetValue(YLabelFormatProperty, value); }
        /// <summary>获取或设置 XLabelFormat。<para>English: Gets or sets the XLabelFormat value.</para></summary>
        public string XLabelFormat { get => (string)GetValue(XLabelFormatProperty); set => SetValue(XLabelFormatProperty, value); }
        /// <summary>获取或设置 ShowXAxis。<para>English: Gets or sets the ShowXAxis value.</para></summary>

        public bool ShowXAxis { get => (bool)GetValue(ShowXAxisProperty); set => SetValue(ShowXAxisProperty, value); }
        /// <summary>获取或设置 ShowYAxis。<para>English: Gets or sets the ShowYAxis value.</para></summary>
        public bool ShowYAxis { get => (bool)GetValue(ShowYAxisProperty); set => SetValue(ShowYAxisProperty, value); }
        /// <summary>获取或设置 ShowXGrid。<para>English: Gets or sets the ShowXGrid value.</para></summary>
        public bool ShowXGrid { get => (bool)GetValue(ShowXGridProperty); set => SetValue(ShowXGridProperty, value); }
        /// <summary>获取或设置 ShowYGrid。<para>English: Gets or sets the ShowYGrid value.</para></summary>
        public bool ShowYGrid { get => (bool)GetValue(ShowYGridProperty); set => SetValue(ShowYGridProperty, value); }
        /// <summary>获取或设置 XAxisTitle。<para>English: Gets or sets the XAxisTitle value.</para></summary>
        public string XAxisTitle { get => (string)GetValue(XAxisTitleProperty); set => SetValue(XAxisTitleProperty, value); }
        /// <summary>获取或设置 YAxisTitle。<para>English: Gets or sets the YAxisTitle value.</para></summary>
        public string YAxisTitle { get => (string)GetValue(YAxisTitleProperty); set => SetValue(YAxisTitleProperty, value); }
        /// <summary>获取或设置 ShowLegend。<para>English: Gets or sets the ShowLegend value.</para></summary>

        public bool ShowLegend { get => (bool)GetValue(ShowLegendProperty); set => SetValue(ShowLegendProperty, value); }
        /// <summary>获取或设置 LegendPosition。<para>English: Gets or sets the LegendPosition value.</para></summary>
        public ChartLegendPosition LegendPosition { get => (ChartLegendPosition)GetValue(LegendPositionProperty); set => SetValue(LegendPositionProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>

        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>副标题。<para>English: Gets or sets the Subtitle value.</para></summary>
        public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
        /// <summary>获取或设置 ShowTooltip。<para>English: Gets or sets the ShowTooltip value.</para></summary>

        public bool ShowTooltip { get => (bool)GetValue(ShowTooltipProperty); set => SetValue(ShowTooltipProperty, value); }

        /// <summary>数据面板背景，缺省取 AntBgElevatedBrush。</summary>
        public Brush? TooltipBackground { get => (Brush?)GetValue(TooltipBackgroundProperty); set => SetValue(TooltipBackgroundProperty, value); }

        /// <summary>数据面板边框，缺省取 AntBorderSecondaryBrush。</summary>
        public Brush? TooltipBorderBrush { get => (Brush?)GetValue(TooltipBorderBrushProperty); set => SetValue(TooltipBorderBrushProperty, value); }

        /// <summary>面板跟随鼠标的缓动系数（0~1，越大越跟手），默认 0.32 约 120ms 收敛。</summary>
        public double TooltipFollowSpeed { get => (double)GetValue(TooltipFollowSpeedProperty); set => SetValue(TooltipFollowSpeedProperty, value); }
        /// <summary>获取或设置 ShowEndLabel。<para>English: Gets or sets the ShowEndLabel value.</para></summary>
        public bool ShowEndLabel { get => (bool)GetValue(ShowEndLabelProperty); set => SetValue(ShowEndLabelProperty, value); }
        /// <summary>获取或设置 ConnectNulls。<para>English: Gets or sets the ConnectNulls value.</para></summary>
        public bool ConnectNulls { get => (bool)GetValue(ConnectNullsProperty); set => SetValue(ConnectNullsProperty, value); }

        /// <summary>跨过缺失值时连接段的描边颜色，对应 connectNulls.connectStroke，默认灰 #AAA。</summary>
        public Brush? ConnectStroke { get => (Brush?)GetValue(ConnectStrokeProperty); set => SetValue(ConnectStrokeProperty, value); }

        /// <summary>连接段的虚线节奏，默认 null 为实线。</summary>
        public DoubleCollection? ConnectDash { get => (DoubleCollection?)GetValue(ConnectDashProperty); set => SetValue(ConnectDashProperty, value); }
        /// <summary>获取或设置 BrushFilter。<para>English: Gets or sets the BrushFilter value.</para></summary>
        public bool BrushFilter { get => (bool)GetValue(BrushFilterProperty); set => SetValue(BrushFilterProperty, value); }
        /// <summary>获取或设置 Animate。<para>English: Gets or sets the Animate value.</para></summary>

        public bool Animate { get => (bool)GetValue(AnimateProperty); set => SetValue(AnimateProperty, value); }
        /// <summary>获取或设置 AnimationDuration。<para>English: Gets or sets the AnimationDuration value.</para></summary>
        public int AnimationDuration { get => (int)GetValue(AnimationDurationProperty); set => SetValue(AnimationDurationProperty, value); }
        /// <summary>获取或设置 AutoFit。<para>English: Gets or sets the AutoFit value.</para></summary>
        public bool AutoFit { get => (bool)GetValue(AutoFitProperty); set => SetValue(AutoFitProperty, value); }
        /// <summary>获取或设置 DesignWidth。<para>English: Gets or sets the DesignWidth value.</para></summary>
        public double DesignWidth { get => (double)GetValue(DesignWidthProperty); set => SetValue(DesignWidthProperty, value); }
        /// <summary>获取或设置 DesignHeight。<para>English: Gets or sets the DesignHeight value.</para></summary>
        public double DesignHeight { get => (double)GetValue(DesignHeightProperty); set => SetValue(DesignHeightProperty, value); }
        /// <summary>获取或设置 ChartMargin。<para>English: Gets or sets the ChartMargin value.</para></summary>

        public double ChartMargin { get => (double)GetValue(ChartMarginProperty); set => SetValue(ChartMarginProperty, value); }
        /// <summary>获取或设置 ChartPadding。<para>English: Gets or sets the ChartPadding value.</para></summary>
        public Thickness ChartPadding { get => (Thickness)GetValue(ChartPaddingProperty); set => SetValue(ChartPaddingProperty, value); }
        /// <summary>获取或设置 ChartInset。<para>English: Gets or sets the ChartInset value.</para></summary>
        public Thickness ChartInset { get => (Thickness)GetValue(ChartInsetProperty); set => SetValue(ChartInsetProperty, value); }
        /// <summary>获取或设置 ChartBackground。<para>English: Gets or sets the ChartBackground value.</para></summary>

        public Brush? ChartBackground { get => (Brush?)GetValue(ChartBackgroundProperty); set => SetValue(ChartBackgroundProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }
        /// <summary>获取或设置 GridBrush。<para>English: Gets or sets the GridBrush value.</para></summary>
        public Brush? GridBrush { get => (Brush?)GetValue(GridBrushProperty); set => SetValue(GridBrushProperty, value); }
        /// <summary>获取或设置 AxisBrush。<para>English: Gets or sets the AxisBrush value.</para></summary>
        public Brush? AxisBrush { get => (Brush?)GetValue(AxisBrushProperty); set => SetValue(AxisBrushProperty, value); }
        /// <summary>获取或设置 CrosshairBrush。<para>English: Gets or sets the CrosshairBrush value.</para></summary>
        public Brush? CrosshairBrush { get => (Brush?)GetValue(CrosshairBrushProperty); set => SetValue(CrosshairBrushProperty, value); }

        /// <summary>强调色，框选选区使用。</summary>
        public Brush? AccentBrush { get => (Brush?)GetValue(AccentBrushProperty); set => SetValue(AccentBrushProperty, value); }

        /// <summary>点击绘图区时触发，携带该横轴位置下的全部系列取值。</summary>
        public event EventHandler<ChartClickEventArgs> ElementClick
        {
            add => AddHandler(ElementClickEvent, value);
            remove => RemoveHandler(ElementClickEvent, value);
        }

        /// <summary>框选区间变化（拖选完成 / 双击复位 / 调用 ResetXFilter）时触发。</summary>
        public event EventHandler<ChartXRangeEventArgs>? XRangeChanged;

        // ============ 方法（对标 changeData / downloadImage / toDataURL / getDataByXY）============

        /// <summary>替换数据并重新绘制，等价于 Web 端的 changeData。</summary>
        public void ChangeData(IEnumerable? data)
        {
            Data = data;
        }

        /// <summary>取某个横轴位置下所有可见系列的数据。</summary>
        public IReadOnlyList<ChartDataPoint> GetDataByX(double x)
        {
            var list = new List<ChartDataPoint>();
            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                var p = FindNearest(s, x);
                if (p != null) list.Add(new ChartDataPoint(s.Name, p.Y, p.Item));
            }
            return list;
        }

        /// <summary>导出 PNG，等价于 Web 端的 downloadImage(name, 'image/png', quality)。</summary>
        public void DownloadImage(string path, double scale = 2d)
        {
            var bytes = EncodePng(scale);
            if (bytes == null) return;
            System.IO.File.WriteAllBytes(path, bytes);
        }

        /// <summary>导出 base64，等价于 Web 端的 toDataURL。</summary>
        public string ToDataUrl(double scale = 2d)
        {
            var bytes = EncodePng(scale);
            return bytes == null ? string.Empty : Convert.ToBase64String(bytes);
        }

        private byte[]? EncodePng(double scale)
        {
            if (ActualWidth <= 1 || ActualHeight <= 1) return null;
            var bmp = new System.Windows.Media.Imaging.RenderTargetBitmap(
                Math.Max(1, (int)Math.Round(ActualWidth * scale)),
                Math.Max(1, (int)Math.Round(ActualHeight * scale)),
                96 * scale, 96 * scale, PixelFormats.Pbgra32);
            bmp.Render(this);
            var enc = new System.Windows.Media.Imaging.PngBitmapEncoder();
            enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));
            using var ms = new System.IO.MemoryStream();
            enc.Save(ms);
            return ms.ToArray();
        }

        // ============ 布局 ============

        protected override Size MeasureOverride(Size availableSize)
        {
            double w = double.IsNaN(Width)
                ? (AutoFit && !double.IsInfinity(availableSize.Width) ? availableSize.Width : DesignWidth)
                : Width;
            double h = double.IsNaN(Height)
                ? (AutoFit && !double.IsInfinity(availableSize.Height) ? availableSize.Height : DesignHeight)
                : Height;
            return new Size(w, h);
        }

        private sealed class ChartLayout
        {
            public Rect View;
            public Rect Plot;
            public Rect Main;
            public Rect Content;
            public List<(double Value, string Text)> YTicks = new();
            public List<(double Value, string Text)> XTicks = new();
            public bool ShowLegend;
            public double TitleBlockHeight;
            public double LegendHeight;
            public double XAxisHeight;
            public double YLabelWidth;
            public bool ShowSlider;
            public Rect SliderRect;
        }

        private ChartLayout BuildLayout(double w, double h)
        {
            var layout = new ChartLayout { View = new Rect(0, 0, w, h) };
            double m = Math.Max(0, ChartMargin);
            layout.Plot = new Rect(m, m, Math.Max(0, w - 2 * m), Math.Max(0, h - 2 * m));

            layout.TitleBlockHeight = TitleBlockHeight();
            layout.ShowLegend = ShowLegend && !_empty
                && (!string.IsNullOrEmpty(SegmentField) ? _segmentLegend.Count > 1 : _series.Count > 1);
            layout.LegendHeight = layout.ShowLegend ? 22 : 0;
            layout.ShowSlider = ShowSlider && !_empty && _series.Count > 0;

            double yLabelWidth = 40, xAxisHeight = ShowXAxis ? 22 : 0;
            if (ShowXAxis && !string.IsNullOrEmpty(XAxisTitle)) xAxisHeight += 18;

            // padding 默认 auto：先按组件尺寸估一轮，再用真实刻度宽度修正一轮，
            // 对应 Ant Design Charts 布局算法里的「动态计算」。
            Thickness pad = default;
            for (int pass = 0; pass < 2; pass++)
            {
                pad = ResolvePadding(layout, yLabelWidth, xAxisHeight);
                var main = Deflate(layout.Plot, pad);
                var inset = ChartInset;
                layout.Main = main;
                layout.Content = Deflate(main, inset);

                if (_empty) break;

                // 用当前内容区高度重算刻度，进而得到更准的标签宽度
                ComputeYDomain();
                var ticks = BuildYTicks(layout.Content.Height);
                double maxW = 0;
                foreach (var t in ticks)
                    maxW = Math.Max(maxW, MeasureText(t.Text, 12, false).Width);
                yLabelWidth = maxW > 0 ? Math.Ceiling(maxW) + 16 : 24;

                if (!string.IsNullOrEmpty(YAxisTitle)) yLabelWidth += 22;
                layout.YTicks = ticks;
                layout.XTicks = BuildXTicks();
            }

            layout.YLabelWidth = yLabelWidth;
            layout.XAxisHeight = xAxisHeight;
            layout.Main = Deflate(layout.Plot, pad);
            layout.Content = Deflate(layout.Main, ChartInset);
            if (layout.Content.Width < 1 || layout.Content.Height < 1)
                layout.Content = new Rect(layout.Plot.X, layout.Plot.Y, Math.Max(1, layout.Plot.Width), Math.Max(1, layout.Plot.Height));

            if (layout.ShowSlider)
            {
                double top = layout.Content.Bottom + (ShowXAxis ? xAxisHeight : 4) + 8;
                layout.SliderRect = new Rect(layout.Content.Left, top,
                    layout.Content.Width, Math.Min(SliderHeight, Math.Max(0, layout.Plot.Bottom - top)));
            }
            return layout;
        }

        private double TitleBlockHeight()
        {
            double h = 0;
            if (!string.IsNullOrEmpty(Title)) h += 24;
            if (!string.IsNullOrEmpty(Subtitle)) h += 18;
            if (h > 0) h += 8;
            return h;
        }

        private Thickness ResolvePadding(ChartLayout layout, double yLabelWidth, double xAxisHeight)
        {
            // 显式指定（非 NaN）时直接采用，关闭自适应
            var p = ChartPadding;
            bool auto = double.IsNaN(p.Left) || double.IsNaN(p.Top) || double.IsNaN(p.Right) || double.IsNaN(p.Bottom);

            double top = layout.TitleBlockHeight;
            if (layout.ShowLegend && LegendPosition == ChartLegendPosition.Top)
                top += layout.LegendHeight + 6;
            top += 4;

            double bottom = xAxisHeight + 4;
            if (!ShowXAxis) bottom = 8;
            if (layout.ShowLegend && LegendPosition == ChartLegendPosition.Bottom)
                bottom += layout.LegendHeight + 6;

            if (ShowSlider) bottom += SliderHeight + 10;

            double left = ShowYAxis ? yLabelWidth : 8;
            double right = 12;

            if (!auto)
                return new Thickness(Math.Max(0, p.Left), Math.Max(0, p.Top), Math.Max(0, p.Right), Math.Max(0, p.Bottom));

            return AntiSqueeze(layout.Plot, new Thickness(left, top, right, bottom));
        }

        /// <summary>防挤压：主区域至少占绘制区域 1/4，不够时等比压缩内边距。</summary>
        private static Thickness AntiSqueeze(Rect plot, Thickness pad)
        {
            double usedW = pad.Left + pad.Right;
            double limitW = plot.Width * 0.75;
            if (usedW > limitW && usedW > 0)
            {
                double k = limitW / usedW;
                pad.Left *= k;
                pad.Right *= k;
            }

            double usedH = pad.Top + pad.Bottom;
            double limitH = plot.Height * 0.75;
            if (usedH > limitH && usedH > 0)
            {
                double k = limitH / usedH;
                pad.Top *= k;
                pad.Bottom *= k;
            }
            return pad;
        }

        private static Rect Deflate(Rect r, Thickness t)
        {
            double x = r.X + t.Left;
            double y = r.Y + t.Top;
            double w = r.Width - t.Left - t.Right;
            double h = r.Height - t.Top - t.Bottom;
            return new Rect(x, y, Math.Max(0, w), Math.Max(0, h));
        }

        // ============ 数据 ============

        private void Rebuild()
        {
            _dirty = false;
            _series.Clear();
            _categories.Clear();
            _empty = Data == null;

            // 数据变化后旧的悬停状态失效
            _tipTimer.Stop();
            _tipVisible = false;
            _tipKey = string.Empty;
            _tipRows.Clear();
            _hoverIndex = -1;
            _pinX = null;
            _pinLabel = string.Empty;
            _pinTipVisible = false;
            _pinRows.Clear();

            if (Data != null)
            {
                var raw = new List<(object Item, object? XRaw, double Y, string Key)>();

                // colorField 写成常量颜色（colorField: 'steelblue'）时，它不是数据字段，而是"统一色"
                Brush? constant = LineColor;
                bool colorIsConstant = false;
                if (constant == null && !string.IsNullOrWhiteSpace(ColorField) && TryParseColor(ColorField, out var constColor))
                {
                    var brush = new SolidColorBrush(constColor);
                    brush.Freeze();
                    constant = brush;
                    colorIsConstant = true;
                }

                string seriesKey = !string.IsNullOrWhiteSpace(SeriesField) ? SeriesField
                    : (!string.IsNullOrWhiteSpace(ColorField) && !colorIsConstant ? ColorField : string.Empty);

                foreach (var item in Data)
                {
                    if (item == null) continue;
                    object? yr = GetFieldValue(item, YField);
                    if (yr == null) continue;

                    double y;
                    try { y = Convert.ToDouble(yr, CultureInfo.InvariantCulture); }
                    catch { continue; }

                    object? xr = GetFieldValue(item, XField);
                    string key = seriesKey.Length > 0
                        ? Convert.ToString(GetFieldValue(item, seriesKey), CultureInfo.CurrentCulture) ?? string.Empty
                        : string.Empty;
                    raw.Add((item, xr, y, key));
                }

                _empty = raw.Count == 0;
                if (!_empty) BuildSeries(raw, constant);
            }

            if (_empty)
            {
                _xDomainMin = 0;
                _xDomainMax = 1;
                _yDomainMin = 0;
                _yDomainMax = 1;
            }

            if (Animate && IsLoaded)
            {
                _reveal = 0;
                _animStart = DateTime.Now;
                _animDuration = Math.Max(80, AnimationDuration);
                _animTimer.Start();
            }
            else
            {
                _reveal = 1;
            }

            InvalidateVisual();
        }

        private void BuildSeries(List<(object Item, object? XRaw, double Y, string Key)> raw, Brush? constantColor = null)
        {
            // 判定横轴类型：字符串 → 分类轴；日期 → 时间轴；其余数值 → 连续轴
            object? sample = null;
            foreach (var r in raw)
            {
                if (r.XRaw != null) { sample = r.XRaw; break; }
            }
            _xIsTime = sample is DateTime || sample is DateTimeOffset;
            _xIsCategory = !_xIsTime && (sample is string || sample is char || sample == null);

            var categoryIndex = new Dictionary<string, int>(StringComparer.Ordinal);
            var groups = new Dictionary<string, LineSeries>(StringComparer.Ordinal);
            var order = new List<string>();

            foreach (var r in raw)
            {
                double x;
                string label = string.Empty;

                if (_xIsCategory)
                {
                    label = Convert.ToString(r.XRaw, CultureInfo.CurrentCulture) ?? string.Empty;
                    if (!categoryIndex.TryGetValue(label, out int idx))
                    {
                        idx = _categories.Count;
                        categoryIndex[label] = idx;
                        _categories.Add(label);
                    }
                    x = idx;
                }
                else if (_xIsTime)
                {
                    x = ToOADate(r.XRaw);
                    label = FormatTime(x);
                }
                else
                {
                    x = ToDouble(r.XRaw);
                }

                if (!groups.TryGetValue(r.Key, out var series))
                {
                    series = new LineSeries(r.Key.Length > 0 ? r.Key : (!string.IsNullOrEmpty(SeriesName) ? SeriesName : YField));
                    groups[r.Key] = series;
                    order.Add(r.Key);
                }
                series.Points.Add(new LinePoint(x, r.Y, label, r.Item));
            }

            var palette = ResolvePalette();
            for (int i = 0; i < order.Count; i++)
            {
                var s = groups[order[i]];
                s.Brush = constantColor ?? palette[i % palette.Count];
                s.Points.Sort((a, b) => a.X.CompareTo(b.X));
                if (Normalize) NormalizeSeries(s);
                _series.Add(s);
            }

            ApplySeriesStyles();
            BuildSegmentColors();

            ComputeXDomain();
            ComputeYDomain();
        }

        // 按系列名下发颜色/线宽/虚线/透明度/形状，等价于 Web 端 style 的回调写法
        private void ApplySeriesStyles()
        {
            foreach (var s in _series)
            {
                s.Width = null;
                s.Dash = null;
                s.Opacity = null;
                s.Shape = null;

                if (SeriesStyle is not IDictionary map || !map.Contains(s.Name)) continue;
                if (map[s.Name] is not ChartSeriesStyle style) continue;

                if (style.Color is Color c && c.A > 0)
                {
                    var brush = new SolidColorBrush(c);
                    brush.Freeze();
                    s.Brush = brush;
                }
                s.Width = style.Width;
                s.Dash = style.Dash;
                s.Opacity = style.Opacity;
                s.Shape = style.Shape;
            }
        }

        /// <summary>判断一个字符串是颜色（#5B8FF9 / steelblue）还是数据字段名。</summary>
        private static bool TryParseColor(string text, out Color color)
        {
            color = default;
            string t = text.Trim();
            if (t.Length == 0) return false;
            try
            {
                if (ColorConverter.ConvertFromString(t) is Color c)
                {
                    color = c;
                    return true;
                }
            }
            catch
            {
                // 不是颜色名就是字段名，交给上层按字段处理
            }
            return false;
        }

        /// <summary>按基准点把一条系列缩放到"基准 = 100"，用来比较不同量级指数的相对涨跌。</summary>
        private void NormalizeSeries(LineSeries s)
        {
            var valid = s.Points.Where(p => !p.IsGap).ToList();
            if (valid.Count == 0) return;

            double basis;
            switch (NormalizeBasis)
            {
                case ChartNormalizeBasis.Last: basis = valid[^1].Y; break;
                case ChartNormalizeBasis.Max: basis = valid.Max(p => p.Y); break;
                case ChartNormalizeBasis.Min: basis = valid.Min(p => p.Y); break;
                case ChartNormalizeBasis.Mean: basis = valid.Average(p => p.Y); break;
                default: basis = valid[0].Y; break;
            }

            // 基准为 0 或缺失时无法归一化，保持原值，避免整条线变成 0 或 Infinity
            if (Math.Abs(basis) < 1e-12 || double.IsNaN(basis)) return;

            for (int i = 0; i < s.Points.Count; i++)
            {
                var p = s.Points[i];
                if (p.IsGap) continue;
                s.Points[i] = new LinePoint(p.X, p.Y / basis * 100.0, p.Label, p.Item);
            }
        }

        /// <summary>按区段着色：收集分类值 → 颜色，顺序即图例顺序。</summary>
        private void BuildSegmentColors()
        {
            _segmentLegend.Clear();
            _segmentMap.Clear();
            if (string.IsNullOrWhiteSpace(SegmentField)) return;

            var palette = ResolvePalette();
            foreach (var s in _series)
                foreach (var p in s.Points)
                {
                    if (p.IsGap || p.Item == null) continue;
                    string key = Convert.ToString(GetFieldValue(p.Item, SegmentField), CultureInfo.CurrentCulture) ?? string.Empty;
                    if (key.Length == 0 || _segmentMap.ContainsKey(key)) continue;

                    Brush brush = palette[_segmentMap.Count % palette.Count];
                    if (SegmentColors is IDictionary map && map.Contains(key))
                    {
                        brush = ToBrush(map[key]) ?? brush;
                    }
                    _segmentMap[key] = brush;
                    _segmentLegend.Add((key, brush));
                }
        }

        private static Brush? ToBrush(object? value)
        {
            switch (value)
            {
                case Brush b: return b;
                case Color c:
                    var sb = new SolidColorBrush(c);
                    sb.Freeze();
                    return sb;
                case string s when TryParseColor(s, out var color):
                    var cb = new SolidColorBrush(color);
                    cb.Freeze();
                    return cb;
                default: return null;
            }
        }

        private string SegmentKeyOf(LinePoint p) =>
            p.Item == null
                ? string.Empty
                : Convert.ToString(GetFieldValue(p.Item, SegmentField), CultureInfo.CurrentCulture) ?? string.Empty;

        private List<Brush> ResolvePalette()
        {
            var list = new List<Brush>();
            if (Palette != null)
            {
                foreach (var item in Palette)
                {
                    if (item is Brush b) list.Add(b);
                    else if (item is Color c) list.Add(new SolidColorBrush(c));
                    else if (item is string s)
                    {
                        try { list.Add(new SolidColorBrush((Color)ColorConverter.ConvertFromString(s))); }
                        catch { }
                    }
                }
            }
            if (list.Count == 0)
                foreach (var c in DefaultPalette) list.Add(new SolidColorBrush(c));
            foreach (var b in list) if (b.CanFreeze) b.Freeze();
            return list;
        }

        private void ComputeXDomain()
        {
            double min = double.MaxValue, max = double.MinValue;
            foreach (var s in _series)
                foreach (var p in s.Points)
                {
                    min = Math.Min(min, p.X);
                    max = Math.Max(max, p.X);
                }
            if (min > max) { min = 0; max = 1; }

            // 滑块需要"完整区间"作为全局轨道，单独记一份
            _xFullMin = min;
            _xFullMax = max;

            if (_filterMin.HasValue && _filterMax.HasValue && _filterMax > _filterMin)
            {
                min = Math.Max(min, _filterMin.Value);
                max = Math.Min(max, _filterMax.Value);
            }

            if (max <= min)
            {
                if (_xIsCategory) { max = min + 1; }
                else { double pad = Math.Abs(min) * 0.1 + 1; min -= pad; max += pad; }
            }

            _xDomainMin = min;
            _xDomainMax = max;
        }

        private void ComputeYDomain()
        {
            double min = double.MaxValue, max = double.MinValue;
            bool filtered = _filterMin.HasValue && _filterMax.HasValue;
            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                foreach (var p in s.Points)
                {
                    if (p.IsGap) continue;
                    // 框选过滤后，纵向量程只统计选区内可见的段，和 Web 端"过滤数据再重算比例尺"一致
                    if (filtered && (p.X < _filterMin!.Value || p.X > _filterMax!.Value)) continue;
                    min = Math.Min(min, p.Y);
                    max = Math.Max(max, p.Y);
                }
            }
            if (min > max) { min = 0; max = 1; }

            // 显式量程优先：只给出一端时，另一端仍取数据范围，不能直接落到 1
            if (!double.IsNaN(YMin)) min = YMin;
            if (!double.IsNaN(YMax)) max = YMax;

            if (Math.Abs(max - min) < 1e-9) max = min + 1;

            if (NiceY)
            {
                var (nmin, nmax, _) = NiceDomain(min, max, 5);
                min = nmin;
                max = nmax;
            }

            if (max <= min) max = min + 1;

            _yDomainMin = min;
            _yDomainMax = max;
        }

        // ============ 比例尺 ============

        private double XPos(double x, Rect content)
        {
            double pad = _xIsCategory ? XPad : 0;
            double span = _xDomainMax - _xDomainMin + 2 * pad;
            if (span <= 0) return content.Left + content.Width / 2;
            return content.Left + (x - _xDomainMin + pad) / span * content.Width;
        }

        private double YPos(double y, Rect content)
        {
            double span = _yDomainMax - _yDomainMin;
            if (span <= 0) return content.Bottom;
            return content.Bottom - (y - _yDomainMin) / span * content.Height;
        }

        private double InverseX(double px, Rect content)
        {
            double pad = _xIsCategory ? XPad : 0;
            double span = _xDomainMax - _xDomainMin + 2 * pad;
            if (content.Width <= 0) return _xDomainMin;
            return _xDomainMin - pad + (px - content.Left) / content.Width * span;
        }

        private List<(double Value, string Text)> BuildYTicks(double contentHeight)
        {
            var ticks = new List<(double, string)>();
            int count = (int)Math.Max(3, Math.Min(7, contentHeight / 44));
            double span = _yDomainMax - _yDomainMin;
            if (span <= 0) span = 1;
            double step = NiceStep(span / Math.Max(1, count - 1));
            if (step <= 0) return ticks;

            double start = Math.Ceiling(_yDomainMin / step) * step;
            for (double v = start; v <= _yDomainMax + step * 1e-6; v += step)
            {
                ticks.Add((v, FormatY(v)));
                if (ticks.Count > 12) break;
            }
            return ticks;
        }

        private List<(double Value, string Text)> BuildXTicks()
        {
            var ticks = new List<(double, string)>();
            if (_empty) return ticks;

            if (_xIsCategory)
            {
                for (int i = 0; i < _categories.Count; i++)
                {
                    if (i < _xDomainMin - 0.001 || i > _xDomainMax + 0.001) continue;
                    ticks.Add((i, _categories[i]));
                }
            }
            else if (_xIsTime)
            {
                double spanDays = _xDomainMax - _xDomainMin;
                double step = PickTimeStep(spanDays, 6);
                double start = Math.Ceiling(_xDomainMin / step) * step;
                for (double v = start; v <= _xDomainMax + 1e-9; v += step)
                {
                    ticks.Add((v, FormatTime(v)));
                    if (ticks.Count > 12) break;
                }
            }
            else
            {
                double span = _xDomainMax - _xDomainMin;
                double step = NiceStep(span / 5);
                double start = Math.Ceiling(_xDomainMin / step) * step;
                for (double v = start; v <= _xDomainMax + step * 1e-6; v += step)
                {
                    ticks.Add((v, FormatX(v)));
                    if (ticks.Count > 12) break;
                }
            }
            return ticks;
        }

        private string FormatX(double v)
        {
            // 类别轴：任意位置都归到最近的分类上，避免出现「4.54」这种非分类值
            if (_xIsCategory && _categories.Count > 0)
            {
                int idx = (int)Math.Round(v);
                if (idx >= 0 && idx < _categories.Count) return _categories[idx];
            }
            if (!string.IsNullOrEmpty(XLabelFormat))
            {
                try { return v.ToString(XLabelFormat, CultureInfo.CurrentCulture); }
                catch (FormatException) { }
            }
            return v.ToString("0.##", CultureInfo.CurrentCulture);
        }

        private string FormatY(double v)
        {
            if (!string.IsNullOrEmpty(YLabelFormat))
            {
                try { return v.ToString(YLabelFormat, CultureInfo.CurrentCulture); }
                catch (FormatException) { }
            }
            return v.ToString("0.##", CultureInfo.CurrentCulture);
        }

        
        private string FormatTime(double oa)
        {
            string format = XLabelFormat;
            if (string.IsNullOrEmpty(format))
            {
                double span = _xDomainMax - _xDomainMin;
                format = span > 800 ? "yyyy" : span > 120 ? "yyyy-MM" : span > 2 ? "MM-dd" : "HH:mm";
            }
            try { return DateTime.FromOADate(oa).ToString(format, CultureInfo.CurrentCulture); }
            catch { return oa.ToString("0.##", CultureInfo.CurrentCulture); }
        }

        private static double PickTimeStep(double spanDays, int target)
        {
            double[] steps = { 1, 2, 3, 7, 14, 30, 60, 90, 180, 365, 730, 1825 };
            double ideal = spanDays / Math.Max(1, target);
            foreach (var s in steps) if (s >= ideal) return s;
            return steps[^1];
        }

        // ============ 绘制 ============

        protected override void OnRender(DrawingContext dc)
        {
            if (_dirty) Rebuild();

            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;

            // 自绘控件只对「画过的地方」响应命中测试，空白区会漏掉带鼠标事件。
            // 先铺一层全尺寸透明矩形，保证整块绘图区（含两点之间的空白）都能接收 MouseMove。
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));

            if (ChartBackground != null)
                dc.DrawRectangle(ChartBackground, null, new Rect(0, 0, w, h));

            var layout = BuildLayout(w, h);
            _layout = layout;

            if (_empty)
            {
                DrawEmpty(dc, layout);
                return;
            }

            DrawGridAndAxes(dc, layout);

            dc.PushClip(new RectangleGeometry(layout.Content));
            if (_reveal < 1)
            {
                dc.PushClip(new RectangleGeometry(new Rect(
                    layout.Content.Left, layout.Content.Top - 2,
                    layout.Content.Width * _reveal + 1, layout.Content.Height + 8)));
            }
            DrawMarks(dc, layout);
            if (_reveal < 1) dc.Pop();
            DrawPinned(dc, layout);
            DrawHover(dc, layout);
            dc.Pop();

            DrawTitle(dc, layout);
            DrawLegend(dc, layout);
            DrawBrushOverlay(dc, layout);
            DrawSlider(dc, layout);
            DrawTooltip(dc, layout);
        }

        /// <summary>数据面板：跟随鼠标位置平移，上下空间不足时自动翻到另一侧。</summary>
        private void DrawTooltip(DrawingContext dc, ChartLayout layout)
        {
            if (!ShowTooltip) return;

            // 悬停面板优先；鼠标不在图上时，保留点击留下的固定面板
            if (_tipVisible && _tipRows.Count > 0)
                DrawTooltipBox(dc, new Rect(_tipX, _tipY, _tipW, _tipH), _tipTitle, _tipRows);
            else if (_pinTipVisible && _pinRows.Count > 0)
                DrawTooltipBox(dc, new Rect(_pinTipX, _pinTipY, _pinTipW, _pinTipH), _pinTitle, _pinRows);
        }

        private void DrawTooltipBox(DrawingContext dc, Rect rect, string title,
            List<(Brush Brush, string Name, string Value)> rows)
        {
            var bg = TooltipBackground ?? Brushes.White;
            var border = TooltipBorderBrush ?? Brushes.Gainsboro;

            // 轻微投影（用低透明度圆角矩形近似，避免 Effect 开销）
            var shadow = new SolidColorBrush(Color.FromArgb(16, 0, 0, 0));
            shadow.Freeze();
            dc.DrawRoundedRectangle(shadow, null, new Rect(rect.X, rect.Y + 3, rect.Width, rect.Height), 8, 8);

            var pen = new Pen(border, 1);
            if (pen.CanFreeze) pen.Freeze();
            dc.DrawRoundedRectangle(bg, pen, rect, 8, 8);

            var titleFt = Text(title, 12, TextBrush ?? Brushes.Black, true);
            dc.DrawText(titleFt, new Point(rect.X + 12, rect.Y + 8));

            double rowY = rect.Y + 8 + 18;
            foreach (var (brush, name, value) in rows)
            {
                dc.DrawEllipse(brush, null, new Point(rect.X + 16, rowY + 10), 4, 4);

                var nameFt = Text(name, 12, SecondaryTextBrush ?? Brushes.Gray, false);
                dc.DrawText(nameFt, new Point(rect.X + 28, rowY + 10 - nameFt.Height / 2));

                var valFt = Text(value, 12, TextBrush ?? Brushes.Black, true);
                dc.DrawText(valFt, new Point(rect.Right - 12 - valFt.Width, rowY + 10 - valFt.Height / 2));

                rowY += 20;
            }
        }

        private void DrawEmpty(DrawingContext dc, ChartLayout layout)
        {
            var text = Text("暂无数据", 13, SecondaryTextBrush ?? Brushes.Gray, false);
            dc.DrawText(text, new Point(
                layout.Content.Left + (layout.Content.Width - text.Width) / 2,
                layout.Content.Top + (layout.Content.Height - text.Height) / 2));
        }

        private void DrawTitle(DrawingContext dc, ChartLayout layout)
        {
            double y = layout.Plot.Top;
            if (!string.IsNullOrEmpty(Title))
            {
                var t = Text(Title, 16, TextBrush ?? Brushes.Black, true);
                dc.DrawText(t, new Point(layout.Plot.Left + 2, y + 2));
                y += 24;
            }
            if (!string.IsNullOrEmpty(Subtitle))
            {
                var t = Text(Subtitle, 12, SecondaryTextBrush ?? Brushes.Gray, false);
                dc.DrawText(t, new Point(layout.Plot.Left + 2, y + 1));
            }
        }

        private void DrawGridAndAxes(DrawingContext dc, ChartLayout layout)
        {
            var gridPen = new Pen(GridBrush ?? Brushes.Gainsboro, 1);
            if (gridPen.CanFreeze) gridPen.Freeze();
            var axisPen = new Pen(AxisBrush ?? Brushes.Silver, 1);
            if (axisPen.CanFreeze) axisPen.Freeze();

            var content = layout.Content;

            if (ShowYGrid)
                foreach (var (value, _) in layout.YTicks)
                {
                    double y = Math.Round(YPos(value, content)) + 0.5;
                    if (y < content.Top - 0.5 || y > content.Bottom + 0.5) continue;
                    dc.DrawLine(gridPen, new Point(content.Left, y), new Point(content.Right, y));
                }

            if (ShowXGrid)
                foreach (var (value, _) in layout.XTicks)
                {
                    double x = Math.Round(XPos(value, content)) + 0.5;
                    if (x < content.Left - 0.5 || x > content.Right + 0.5) continue;
                    dc.DrawLine(gridPen, new Point(x, content.Top), new Point(x, content.Bottom));
                }

            // 轴标签
            double maxLabelWidth = 0;
            foreach (var (_, text) in layout.XTicks)
                maxLabelWidth = Math.Max(maxLabelWidth, MeasureText(text, 11, false).Width);

            double stepPx = layout.XTicks.Count > 1
                ? content.Width / Math.Max(1, layout.XTicks.Count - 1)
                : content.Width;
            if (_xIsCategory && _categories.Count > 1)
                stepPx = content.Width / Math.Max(1, _categories.Count - 1);
            int skip = maxLabelWidth > 0 ? (int)Math.Ceiling((maxLabelWidth + 12) / Math.Max(1, stepPx)) : 1;
            if (skip < 1) skip = 1;

            for (int i = 0; i < layout.XTicks.Count; i++)
            {
                var (value, text) = layout.XTicks[i];
                double x = XPos(value, content);
                if (x < content.Left - 1 || x > content.Right + 1) continue;
                if (ShowXAxis) dc.DrawLine(axisPen, new Point(x, content.Bottom), new Point(x, content.Bottom + 4));
                if (i % skip != 0) continue;

                // 贴着内容区边缘的刻度标签无处居中，直接省略，避免压到绘图区
                var ft = Text(text, 11, SecondaryTextBrush ?? Brushes.Gray, false);
                if (ft.Width > content.Width || x - ft.Width / 2 < layout.Plot.Left) continue;
                if (x + ft.Width / 2 > layout.Plot.Right) continue;

                double tx = x - ft.Width / 2;
                dc.DrawText(ft, new Point(tx, content.Bottom + 6));
            }

            if (ShowYAxis)
            {
                foreach (var (value, text) in layout.YTicks)
                {
                    double y = YPos(value, content);
                    if (y < content.Top - 1 || y > content.Bottom + 1) continue;
                    dc.DrawLine(axisPen, new Point(content.Left - 4, y), new Point(content.Left, y));
                    var ft = Text(text, 11, SecondaryTextBrush ?? Brushes.Gray, false);
                    dc.DrawText(ft, new Point(content.Left - 8 - ft.Width, y - ft.Height / 2));
                }
                dc.DrawLine(axisPen, new Point(content.Left + 0.5, content.Top), new Point(content.Left + 0.5, content.Bottom));
            }

            if (ShowXAxis)
                dc.DrawLine(axisPen, new Point(content.Left, content.Bottom + 0.5), new Point(content.Right, content.Bottom + 0.5));

            // 轴标题
            if (!string.IsNullOrEmpty(XAxisTitle))
            {
                var t = Text(XAxisTitle, 11, SecondaryTextBrush ?? Brushes.Gray, false);
                dc.DrawText(t, new Point(content.Left + (content.Width - t.Width) / 2, content.Bottom + 8 + 16));
            }
            if (!string.IsNullOrEmpty(YAxisTitle))
            {
                var t = Text(YAxisTitle, 11, SecondaryTextBrush ?? Brushes.Gray, false);
                double cy = content.Top + content.Height / 2;
                double tx = layout.Plot.Left + 9;
                dc.PushTransform(new RotateTransform(-90, tx, cy));
                dc.DrawText(t, new Point(tx - t.Width / 2, cy - t.Height / 2));
                dc.Pop();
            }
        }

        private void DrawMarks(DrawingContext dc, ChartLayout layout)
        {
            var content = layout.Content;

            foreach (var s in _series)
            {
                if (!s.Visible) continue;

                if (Area) DrawArea(dc, s, content);
                DrawLine(dc, s, content);
                if (ShowPoint) DrawPoints(dc, s, content);
            }

            if (ShowEndLabel) DrawEndLabels(dc, content);
            DrawAnnotations(dc, layout, content);
            DrawThresholdGuide(dc, layout);

            if (ConnectNulls)
                foreach (var s in _series)
                {
                    if (s.Visible) DrawGaps(dc, s, content);
                }
        }

        private Brush AreaFillFor(LineSeries s)
        {
            if (AreaBrush != null) return AreaBrush;
            Color c = (s.Brush as SolidColorBrush)?.Color ?? Colors.SteelBlue;
            var brush = new LinearGradientBrush(
                Color.FromArgb(64, c.R, c.G, c.B),
                Color.FromArgb(6, c.R, c.G, c.B),
                new Point(0, 0), new Point(0, 1));
            brush.Freeze();
            return brush;
        }

        private void DrawArea(DrawingContext dc, LineSeries s, Rect content)
        {
            var pts = s.Points.Where(p => !p.IsGap).ToList();
            if (pts.Count < 2) return;

            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                var screen = pts.Select(p => new Point(XPos(p.X, content), YPos(p.Y, content))).ToList();
                // 变宽折线没有可描边的中轴线，面积填充按普通折线处理
                AppendPath(ctx, screen, Shape == LineShape.Trail ? LineShape.Line : Shape, SmoothTension, isFilled: true);
                ctx.LineTo(new Point(screen[^1].X, content.Bottom), true, false);
                ctx.LineTo(new Point(screen[0].X, content.Bottom), true, false);
                ctx.LineTo(screen[0], true, false);
            }
            geometry.Freeze();
            dc.DrawGeometry(AreaFillFor(s), null, geometry);
        }

        private void DrawLine(DrawingContext dc, LineSeries s, Rect content)
        {
            var run = new List<LinePoint>();
            var runs = new List<List<LinePoint>>();
            foreach (var p in s.Points)
            {
                if (p.IsGap) { if (run.Count > 0) { runs.Add(run); run = new List<LinePoint>(); } }
                else run.Add(p);
            }
            if (run.Count > 0) runs.Add(run);

            var pen = new Pen(s.Brush, Math.Max(0.5, s.Width ?? LineWidth)) { LineJoin = PenLineJoin.Round, StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };

            var dash = s.Dash ?? LineDash;
            if (SeriesDash is IDictionary dashMap && dashMap.Contains(s.Name) && dashMap[s.Name] is DoubleCollection d) dash = d;
            double opacity = s.Opacity ?? LineOpacity;
            if (SeriesOpacity is IDictionary opMap && opMap.Contains(s.Name))
            {
                try { opacity = Convert.ToDouble(opMap[s.Name], CultureInfo.CurrentCulture); }
                catch { }
            }

            var shape = s.Shape ?? Shape;

            if (dash != null && dash.Count > 0) pen.DashStyle = new DashStyle(dash, 0);
            if (opacity < 1) pen.Brush = WithOpacity(s.Brush, opacity);
            if (pen.CanFreeze) pen.Freeze();

            if (!double.IsNaN(Threshold))
            {
                // 阈值分色：整段同侧照常画，跨过阈值的那一段在交点处切开
                DrawThresholded(dc, content, runs, pen);
                return;
            }

            if (!string.IsNullOrEmpty(SegmentField) && _segmentMap.Count > 0)
            {
                // 区段着色：逐段描边，每段用自己的分类色；形状退化为直线段拼接
                var pens = new Dictionary<string, Pen>(StringComparer.Ordinal);
                foreach (var r in runs)
                    for (int i = 0; i + 1 < r.Count; i++)
                    {
                        string key = SegmentKeyOf(r[i]);
                        if (!pens.TryGetValue(key, out var segPen))
                        {
                            var brush = _segmentMap.TryGetValue(key, out var b) ? b : pen.Brush;
                            segPen = new Pen(brush, pen.Thickness) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
                            if (pen.DashStyle != null) segPen.DashStyle = pen.DashStyle;
                            if (segPen.CanFreeze) segPen.Freeze();
                            pens[key] = segPen;
                        }
                        dc.DrawLine(segPen,
                            new Point(XPos(r[i].X, content), YPos(r[i].Y, content)),
                            new Point(XPos(r[i + 1].X, content), YPos(r[i + 1].Y, content)));
                    }
                return;
            }

            foreach (var r in runs)
            {
                if (r.Count == 1)
                {
                    var pt = new Point(XPos(r[0].X, content), YPos(r[0].Y, content));
                    dc.DrawEllipse(pen.Brush, null, pt, pen.Thickness / 2, pen.Thickness / 2);
                    continue;
                }
                var screen = r.Select(p => new Point(XPos(p.X, content), YPos(p.Y, content))).ToList();

                // 手绘风格：顶点做确定性抖动，并在偏移位置叠一条半透明描边
                if (HandDrawn && shape != LineShape.Trail)
                {
                    var sketch = new List<Point>(screen.Count);
                    for (int k = 0; k < screen.Count; k++)
                    {
                        double jx = Math.Sin((k + 1) * 12.9898) * 2.6;
                        double jy = Math.Cos((k + 1) * 78.233) * 2.6;
                        sketch.Add(new Point(screen[k].X + jx, screen[k].Y + jy));
                    }
                    var shadowPen = new Pen(ChartKit.WithOpacity(pen.Brush, 0.55), Math.Max(1, pen.Thickness * 0.9));
                    if (shadowPen.CanFreeze) shadowPen.Freeze();
                    var shadow = new StreamGeometry();
                    using (var sctx = shadow.Open())
                        AppendPath(sctx, sketch.Select(p => new Point(p.X + 1.6, p.Y - 1.2)).ToList(), shape, SmoothTension, isFilled: false);
                    shadow.Freeze();
                    dc.DrawGeometry(null, shadowPen, shadow);
                    screen = sketch;
                }

                // 变宽折线：线宽随数值大小变化，用两侧偏移点围成闭合多边形填充
                if (shape == LineShape.Trail)
                {
                    DrawTrail(dc, r.Select(p => p.Y).ToList(), screen, pen.Brush);
                    continue;
                }

                var geometry = new StreamGeometry();
                using (var ctx = geometry.Open())
                    AppendPath(ctx, screen, shape, SmoothTension, isFilled: false);
                geometry.Freeze();
                dc.DrawGeometry(null, pen, geometry);
            }
        }

        /// <summary>变宽折线：每个顶点按其数值映射线宽，沿法线向两侧扩出，围成闭合面。</summary>
        private void DrawTrail(DrawingContext dc, List<double> values, List<Point> screen, Brush brush)
        {
            if (screen.Count < 2) return;

            double lo = _yDomainMin, hi = _yDomainMax;
            if (hi - lo < 1e-9) hi = lo + 1;
            double minW = Math.Max(0.5, TrailMinWidth);
            double maxW = Math.Max(minW, TrailMaxWidth);

            int n = screen.Count;
            var half = new double[n];
            for (int i = 0; i < n; i++)
            {
                double t = (values[i] - lo) / (hi - lo);
                t = Math.Max(0, Math.Min(1, t));
                half[i] = (minW + (maxW - minW) * t) / 2;
            }

            // 每个顶点的法线取前后两段方向的平均，避免拐角处出现缺口
            var normals = new Vector[n];
            for (int i = 0; i < n; i++)
            {
                var prev = i > 0 ? screen[i] - screen[i - 1] : new Vector(0, 0);
                var next = i < n - 1 ? screen[i + 1] - screen[i] : new Vector(0, 0);
                var dir = prev + next;
                if (dir.Length < 1e-6) dir = next.Length > 1e-6 ? next : (prev.Length > 1e-6 ? prev : new Vector(1, 0));
                dir.Normalize();
                normals[i] = new Vector(-dir.Y, dir.X);
            }

            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(screen[0] + normals[0] * half[0], true, true);
                for (int i = 1; i < n; i++) ctx.LineTo(screen[i] + normals[i] * half[i], true, false);
                for (int i = n - 1; i >= 0; i--) ctx.LineTo(screen[i] - normals[i] * half[i], true, false);
            }
            geometry.Freeze();
            dc.DrawGeometry(brush, null, geometry);
        }

        /// <summary>跨过缺失值：把断口两端有效点连起来，连接段默认灰 #AAA，可用 ConnectStroke / ConnectDash 改。</summary>
        private void DrawGaps(DrawingContext dc, LineSeries s, Rect content)
        {
            var bridge = ConnectStroke ?? GrayBridge;
            var pen = new Pen(bridge, Math.Max(0.5, s.Width ?? LineWidth))
            {
                LineJoin = PenLineJoin.Round,
                StartLineCap = PenLineCap.Round,
                EndLineCap = PenLineCap.Round
            };
            if (ConnectDash is { Count: > 0 }) pen.DashStyle = new DashStyle(ConnectDash, 0);
            if (pen.CanFreeze) pen.Freeze();

            LinePoint? prev = null;
            foreach (var p in s.Points)
            {
                if (p.IsGap) continue;
                if (prev != null && Math.Abs(prev.X - p.X) > 1e-9 && HasGapBetween(s, prev.X, p.X))
                {
                    dc.DrawLine(pen,
                        new Point(XPos(prev.X, content), YPos(prev.Y, content)),
                        new Point(XPos(p.X, content), YPos(p.Y, content)));
                }
                prev = p;
            }
        }

        private static readonly SolidColorBrush GrayBridge = CreateGrayBridge();

        private static SolidColorBrush CreateGrayBridge()
        {
            var b = new SolidColorBrush(Color.FromRgb(0xAA, 0xAA, 0xAA));
            b.Freeze();
            return b;
        }

        private static bool HasGapBetween(LineSeries s, double x1, double x2)
        {
            foreach (var p in s.Points)
                if (p.IsGap && p.X > x1 && p.X < x2) return true;
            return false;
        }

        /// <summary>阈值分色：超过阈值的部分换成 ThresholdColor，跨阈值的那段在交点处拆成两截。</summary>
        private void DrawThresholded(DrawingContext dc, Rect content, List<List<LinePoint>> runs, Pen basePen)
        {
            var hot = new Pen(ThresholdColor ?? DefaultThresholdBrush, basePen.Thickness)
            {
                StartLineCap = PenLineCap.Round,
                EndLineCap = PenLineCap.Round
            };
            if (basePen.DashStyle != null) hot.DashStyle = basePen.DashStyle;
            if (hot.CanFreeze) hot.Freeze();

            double t = Threshold;
            double ty = YPos(t, content);

            foreach (var r in runs)
                for (int i = 0; i + 1 < r.Count; i++)
                {
                    var a = r[i];
                    var b = r[i + 1];
                    var pa = new Point(XPos(a.X, content), YPos(a.Y, content));
                    var pb = new Point(XPos(b.X, content), YPos(b.Y, content));

                    bool aHot = a.Y >= t, bHot = b.Y >= t;
                    if (aHot == bHot)
                    {
                        dc.DrawLine(aHot ? hot : basePen, pa, pb);
                        continue;
                    }

                    // 一上一下：按线性插值找交点，两截各用各的色
                    double f = (t - a.Y) / (b.Y - a.Y);
                    var mid = new Point(pa.X + (pb.X - pa.X) * f, ty);
                    if (aHot)
                    {
                        dc.DrawLine(hot, pa, mid);
                        dc.DrawLine(basePen, mid, pb);
                    }
                    else
                    {
                        dc.DrawLine(basePen, pa, mid);
                        dc.DrawLine(hot, mid, pb);
                    }
                }
        }

        private static readonly SolidColorBrush DefaultThresholdBrush = CreateThresholdBrush();

        private static SolidColorBrush CreateThresholdBrush()
        {
            var b = new SolidColorBrush(Color.FromRgb(0xF4, 0x66, 0x4A));
            b.Freeze();
            return b;
        }

        private void DrawThresholdGuide(DrawingContext dc, ChartLayout layout)
        {
            if (double.IsNaN(Threshold) || !ShowThresholdLine) return;
            var content = layout.Content;
            double y = YPos(Threshold, content);
            if (y < content.Top - 0.5 || y > content.Bottom + 0.5) return;

            var pen = new Pen(ThresholdColor ?? DefaultThresholdBrush, 1)
            {
                DashStyle = new DashStyle(new double[] { 4, 4 }, 0)
            };
            if (pen.CanFreeze) pen.Freeze();
            dc.DrawLine(pen, new Point(content.Left, Math.Round(y) + 0.5), new Point(content.Right, Math.Round(y) + 0.5));

            var ft = Text(Threshold.ToString("0.##", CultureInfo.CurrentCulture), 10, SecondaryTextBrush ?? Brushes.Gray, false);
            double tx = content.Left + 4;
            var bg = ChartBackground;
            if (bg != null) dc.DrawRectangle(bg, null, new Rect(tx - 2, y - ft.Height - 1, ft.Width + 4, ft.Height + 2));
            dc.DrawText(ft, new Point(tx, y - ft.Height - 1));
        }

        private void DrawPoints(DrawingContext dc, LineSeries s, Rect content)
        {
            double r = Math.Max(1, PointSize);
            foreach (var p in s.Points)
            {
                if (p.IsGap) continue;
                var pt = new Point(XPos(p.X, content), YPos(p.Y, content));
                DrawMarker(dc, s.Brush, pt, r, PointShape);
            }
        }

        private void DrawMarker(DrawingContext dc, Brush brush, Point pt, double r, PointShape shape)
        {
            switch (shape)
            {
                case PointShape.Square:
                    dc.DrawRectangle(brush, null, new Rect(pt.X - r, pt.Y - r, r * 2, r * 2));
                    break;
                case PointShape.Diamond:
                    var g = new StreamGeometry();
                    using (var ctx = g.Open())
                    {
                        ctx.BeginFigure(new Point(pt.X, pt.Y - r * 1.3), true, true);
                        ctx.LineTo(new Point(pt.X + r * 1.3, pt.Y), true, false);
                        ctx.LineTo(new Point(pt.X, pt.Y + r * 1.3), true, false);
                        ctx.LineTo(new Point(pt.X - r * 1.3, pt.Y), true, false);
                    }
                    g.Freeze();
                    dc.DrawGeometry(brush, null, g);
                    break;
                default:
                    dc.DrawEllipse(brush, null, pt, r, r);
                    break;
            }
        }

        /// <summary>末端文字标注：一口气画完所有系列，再按竖直方向互相让位，避免几条线靠得近时标签叠在一起。</summary>
        private void DrawEndLabels(DrawingContext dc, Rect content)
        {
            var items = new List<(FormattedText Text, double X, double Y)>();
            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                var last = s.Points.LastOrDefault(p => !p.IsGap);
                if (last == null) continue;

                string text = s.Name;
                if (!string.IsNullOrWhiteSpace(EndLabelField) && last.Item != null)
                {
                    object? raw = GetFieldValue(last.Item, EndLabelField);
                    if (raw != null) text = Convert.ToString(raw, CultureInfo.CurrentCulture) ?? s.Name;
                }
                if (text.Length == 0) continue;

                var ft = Text(text, Math.Max(8, EndLabelFontSize), EndLabelColor ?? s.Brush, false);
                double px = XPos(last.X, content);
                double x = Math.Min(px + 6, content.Right - ft.Width);
                items.Add((ft, x, YPos(last.Y, content)));
            }
            if (items.Count == 0) return;

            items.Sort((a, b) => a.Y.CompareTo(b.Y));

            const double gap = 2;
            double prevBottom = double.NegativeInfinity;
            for (int i = 0; i < items.Count; i++)
            {
                var it = items[i];
                double y = it.Y - it.Text.Height / 2;
                if (y < prevBottom + gap) y = prevBottom + gap;
                y = Math.Max(content.Top, Math.Min(y, content.Bottom - it.Text.Height));
                dc.DrawText(it.Text, new Point(it.X, y));
                prevBottom = y + it.Text.Height;
            }
        }

        /// <summary>图上标注：灰底文字 + 细引线 + 落点小圆，对应 Web 端 annotations。</summary>
        private void DrawAnnotations(DrawingContext dc, ChartLayout layout, Rect content)
        {
            if (Annotations == null || Annotations.Count == 0) return;

            var linePen = new Pen(WithOpacity(SecondaryTextBrush ?? Brushes.Gray, 0.6), 1);
            if (linePen.CanFreeze) linePen.Freeze();
            var dotBrush = WithOpacity(SecondaryTextBrush ?? Brushes.Gray, 0.85);

            foreach (var obj in Annotations)
            {
                if (obj is not ChartAnnotation a) continue;
                if (string.IsNullOrEmpty(a.Text)) continue;

                double ax = XPos(a.X, content);
                double ay = a.Y.HasValue ? YPos(a.Y.Value, content) : content.Top + 8;
                ax = Math.Max(content.Left, Math.Min(ax, content.Right));
                ay = Math.Max(content.Top, Math.Min(ay, content.Bottom));

                var ft = Text(a.Text, 12, a.Foreground ?? SecondaryTextBrush ?? Brushes.Gray, false);
                double bw = ft.Width + 12, bh = ft.Height + 6;

                // 默认放在落点左上方；左侧放不下就翻到右侧；上方放不下就翻到下方
                double bx = ax - bw - 16;
                if (bx < content.Left) bx = ax + 16;
                bx = Math.Max(content.Left, Math.Min(bx, content.Right - bw));

                double by = ay - bh - 22;
                if (by < content.Top) by = ay + 18;
                by = Math.Max(content.Top, Math.Min(by, content.Bottom - bh));

                var box = new Rect(bx, by, bw, bh);
                var bg = a.Background ?? new SolidColorBrush(Color.FromArgb(235, 240, 240, 240));
                if (bg.CanFreeze) bg.Freeze();

                // 引线先画，压在文字框下面；从框的水平中线靠落点一侧连到落点
                double linkX = ax > box.Right ? box.Right : (ax < box.Left ? box.Left : box.Left + bw / 2);
                double linkY = box.Top + bh / 2;
                dc.DrawLine(linePen, new Point(linkX, linkY), new Point(ax, ay));

                dc.DrawRectangle(bg, null, box);
                dc.DrawText(ft, new Point(box.X + 6, box.Y + 3));

                dc.DrawEllipse(dotBrush, null, new Point(ax, ay), 3, 3);
            }
        }

        /// <summary>点击取值的落点标记：竖线 + 各系列实心点 + 顶部标签。</summary>
        private void DrawPinned(DrawingContext dc, ChartLayout layout)
        {
            if (_pinX == null) return;
            var content = layout.Content;
            double x = XPos(_pinX.Value, content);
            if (x < content.Left - 1 || x > content.Right + 1) return;

            var accent = AccentBrush ?? CrosshairBrush ?? Brushes.Gray;
            x = Math.Round(x) + 0.5;

            var linePen = new Pen(WithOpacity(accent, 0.55), 1);
            if (linePen.CanFreeze) linePen.Freeze();
            dc.DrawLine(linePen, new Point(x, content.Top), new Point(x, content.Bottom));

            // 顶部标签
            if (_pinLabel.Length > 0)
            {
                var ft = Text(_pinLabel, 11, Brushes.White, false);
                double pw = ft.Width + 14;
                double ph = ft.Height + 6;
                double px = Math.Max(content.Left, Math.Min(x - pw / 2, content.Right - pw));
                var rect = new Rect(px, content.Top + 2, pw, ph);
                var bg = AccentBrush ?? Brushes.White;
                dc.DrawRoundedRectangle(bg, null, rect, 3, 3);
                dc.DrawText(ft, new Point(px + 7, content.Top + 2 + 3));
            }

            var ringPen = new Pen(Brushes.White, 1.5);
            if (ringPen.CanFreeze) ringPen.Freeze();

            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                var dp = FindNearest(s, _pinX.Value);
                if (dp == null) continue;
                // 点在曲线上（真实数据位置），竖线在鼠标对应的横轴位置
                double px = XPos(dp.X, content);
                double py = YPos(dp.Y, content);
                dc.DrawEllipse(s.Brush, ringPen, new Point(px, py), 4.5, 4.5);
            }
        }

        private void DrawHover(DrawingContext dc, ChartLayout layout)
        {
            if (_hoverIndex < 0 || !ShowTooltip) return;

            var content = layout.Content;

            double x = _crossX;
            if (x < content.Left || x > content.Right) return;

            var pen = new Pen(CrosshairBrush ?? Brushes.Gray, 1)
            {
                DashStyle = new DashStyle(new double[] { 3, 3 }, 0)
            };
            if (pen.CanFreeze) pen.Freeze();
            dc.DrawLine(pen, new Point(Math.Round(x) + 0.5, content.Top), new Point(Math.Round(x) + 0.5, content.Bottom));

            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                var p = FindNearest(s, InverseX(x, content));
                if (p == null) continue;
                var pt = new Point(XPos(p.X, content), YPos(p.Y, content));
                dc.DrawEllipse(null, new Pen(s.Brush, 2), pt, 4.5, 4.5);
            }
        }

        private void DrawLegend(DrawingContext dc, ChartLayout layout)
        {
            _legendHits.Clear();
            if (!layout.ShowLegend) return;

            // 区段着色时，图例讲的是"颜色 = 哪种天气"，不是系列
            if (!string.IsNullOrEmpty(SegmentField) && _segmentLegend.Count > 0)
            {
                DrawSegmentLegend(dc, layout);
                return;
            }

            var visible = _series;
            double totalWidth = 0;
            var widths = new List<double>();
            foreach (var s in visible)
            {
                double w = 22 + MeasureText(s.Name, 12, false).Width + 16;
                widths.Add(w);
                totalWidth += w;
            }

            double x = layout.Plot.Left + (layout.Plot.Width - totalWidth) / 2;
            double y = LegendPosition == ChartLegendPosition.Top
                ? layout.Plot.Top + layout.TitleBlockHeight + 2
                : layout.Content.Bottom + layout.XAxisHeight + 4;

            for (int i = 0; i < visible.Count; i++)
            {
                var s = visible[i];
                var rowRect = new Rect(x, y, widths[i], 20);
                _legendHits.Add((rowRect, s));

                var brush = s.Visible ? s.Brush : WithOpacity(s.Brush, 0.3);
                double thickness = s.Shape == LineShape.Trail
                    ? Math.Max(2, (TrailMinWidth + TrailMaxWidth) / 4)
                    : Math.Max(1, s.Width ?? LineWidth);
                var linePen = new Pen(brush, thickness) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
                if (s.Dash is { Count: > 0 } legendDash) linePen.DashStyle = new DashStyle(legendDash, 0);
                if (linePen.CanFreeze) linePen.Freeze();
                // 图例里的示意线固定 16px 宽，虚线短一点也能看出节奏
                dc.DrawLine(linePen, new Point(x, y + 10), new Point(x + 16, y + 10));

                var ft = Text(s.Name, 12, s.Visible ? (SecondaryTextBrush ?? Brushes.Gray) : WithOpacity(SecondaryTextBrush ?? Brushes.Gray, 0.45), false);
                dc.DrawText(ft, new Point(x + 22, y + 10 - ft.Height / 2));
                x += widths[i];
            }
        }

        private void DrawSegmentLegend(DrawingContext dc, ChartLayout layout)
        {
            double totalWidth = 0;
            var widths = new List<double>();
            foreach (var (key, _) in _segmentLegend)
            {
                double w = 22 + MeasureText(key, 12, false).Width + 16;
                widths.Add(w);
                totalWidth += w;
            }

            double x = layout.Plot.Left + (layout.Plot.Width - totalWidth) / 2;
            double y = LegendPosition == ChartLegendPosition.Top
                ? layout.Plot.Top + layout.TitleBlockHeight + 2
                : layout.Content.Bottom + layout.XAxisHeight + 4;

            for (int i = 0; i < _segmentLegend.Count; i++)
            {
                var (key, brush) = _segmentLegend[i];
                double thickness = Math.Max(2, LineWidth);
                var pen = new Pen(brush, thickness) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
                if (pen.CanFreeze) pen.Freeze();
                dc.DrawLine(pen, new Point(x, y + 10), new Point(x + 16, y + 10));

                var ft = Text(key, 12, SecondaryTextBrush ?? Brushes.Gray, false);
                dc.DrawText(ft, new Point(x + 22, y + 10 - ft.Height / 2));
                x += widths[i];
            }
        }

        /// <summary>底部范围滑块：一条缩略折线做轨道，窗口两端有把手，拖动即聚焦某段横轴。</summary>
        private void DrawSlider(DrawingContext dc, ChartLayout layout)
        {
            if (!layout.ShowSlider || layout.SliderRect.IsEmpty) return;
            var r = layout.SliderRect;
            if (r.Width < 20 || r.Height < 10) return;

            // 轨道底
            var track = new SolidColorBrush(Color.FromArgb(8, 0, 0, 0));
            track.Freeze();
            dc.DrawRoundedRectangle(track, null, r, 4, 4);

            // 缩略折线：按完整区间缩放，纵轴用全部数据
            double ymin = double.MaxValue, ymax = double.MinValue;
            foreach (var s in _series)
                foreach (var p in s.Points)
                {
                    if (p.IsGap) continue;
                    ymin = Math.Min(ymin, p.Y);
                    ymax = Math.Max(ymax, p.Y);
                }
            if (ymin > ymax) { ymin = 0; ymax = 1; }
            if (Math.Abs(ymax - ymin) < 1e-9) ymax = ymin + 1;

            double span = Math.Max(1e-9, _xFullMax - _xFullMin);
            double inner = 6;
            double top = r.Top + inner, bottom = r.Bottom - inner;
            double height = Math.Max(1, bottom - top);

            // 同一批几何画两遍：全区间淡色打底，窗口内再压一层实色
            var thumbGeos = new List<(StreamGeometry Geo, Brush Brush)>();
            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                var geo = new StreamGeometry();
                using (var ctx = geo.Open())
                {
                    bool started = false;
                    foreach (var p in s.Points)
                    {
                        if (p.IsGap) { started = false; continue; }
                        double x = r.Left + (p.X - _xFullMin) / span * r.Width;
                        double y = bottom - (p.Y - ymin) / (ymax - ymin) * height;
                        if (!started) { ctx.BeginFigure(new Point(x, y), false, false); started = true; }
                        else ctx.LineTo(new Point(x, y), true, false);
                    }
                }
                geo.Freeze();
                thumbGeos.Add((geo, s.Brush));

                var faintPen = new Pen(WithOpacity(s.Brush, 0.28), 1);
                if (faintPen.CanFreeze) faintPen.Freeze();
                dc.DrawGeometry(null, faintPen, geo);
            }

            // 当前窗口
            double wl = _filterMin ?? _xFullMin;
            double wr = _filterMax ?? _xFullMax;
            double x1 = r.Left + (wl - _xFullMin) / span * r.Width;
            double x2 = r.Left + (wr - _xFullMin) / span * r.Width;
            if (x2 - x1 < 8) x2 = x1 + 8;

            var accent = AccentBrush ?? CrosshairBrush ?? Brushes.SteelBlue;
            var win = new SolidColorBrush(Color.FromArgb(26, 91, 143, 249));
            win.Freeze();
            var winRect = new Rect(x1, r.Top, x2 - x1, r.Height);
            var winPen = new Pen(WithOpacity(accent, 0.35), 1);
            if (winPen.CanFreeze) winPen.Freeze();
            dc.DrawRectangle(win, winPen, winRect);

            // 窗口内的折线恢复实色（用裁剪代替遮罩，避免把线一起盖白）
            dc.PushClip(new RectangleGeometry(new Rect(x1 + 1, r.Top, Math.Max(0, x2 - x1 - 2), r.Height)));
            foreach (var (geo, brush) in thumbGeos)
            {
                var pen = new Pen(brush, 1);
                if (pen.CanFreeze) pen.Freeze();
                dc.DrawGeometry(null, pen, geo);
            }
            dc.Pop();

            // 窗口两端的日期标签
            string lText = FormatDomainX(wl), rText = FormatDomainX(wr);
            var lFt = Text(lText, 11, SecondaryTextBrush ?? Brushes.Gray, false);
            var rFt = Text(rText, 11, SecondaryTextBrush ?? Brushes.Gray, false);
            if (lFt.Width + rFt.Width + 46 < winRect.Width)
            {
                double ly = r.Top + (r.Height - lFt.Height) / 2;
                dc.DrawText(lFt, new Point(x1 + 14, ly));          // 让开左侧把手
                dc.DrawText(rFt, new Point(x2 - 14 - rFt.Width, ly));
            }

            // 两侧把手：竖长的浅色圆角块 + 三道抓握纹
            var handle = new SolidColorBrush(Color.FromArgb(250, 255, 255, 255));
            handle.Freeze();
            var handlePen = new Pen(WithOpacity(accent, 0.45), 1);
            if (handlePen.CanFreeze) handlePen.Freeze();
            var gripPen = new Pen(WithOpacity(accent, 0.75), 1);
            if (gripPen.CanFreeze) gripPen.Freeze();
            foreach (double hx in new[] { x1, x2 })
            {
                double hw = 12, hh = Math.Min(r.Height, 26);
                var hr = new Rect(hx - hw / 2, r.Top + (r.Height - hh) / 2, hw, hh);
                dc.DrawRoundedRectangle(handle, handlePen, hr, 3, 3);
                for (int i = -1; i <= 1; i++)
                {
                    double gy = hr.Top + hh / 2 + i * 4;
                    dc.DrawLine(gripPen, new Point(hx - 3, gy), new Point(hx + 3, gy));
                }
            }
        }

        /// <summary>滑块命中测试：返回 1 左把手 / 2 右把手 / 3 窗口内 / 0 未命中。</summary>
        private int HitSlider(Point p)
        {
            if (_layout == null || !_layout.ShowSlider) return 0;
            var r = _layout.SliderRect;
            if (r.IsEmpty || !r.Contains(p)) return 0;

            double span = Math.Max(1e-9, _xFullMax - _xFullMin);
            double x1 = r.Left + ((_filterMin ?? _xFullMin) - _xFullMin) / span * r.Width;
            double x2 = r.Left + ((_filterMax ?? _xFullMax) - _xFullMin) / span * r.Width;
            if (x2 - x1 < 8) x2 = x1 + 8;

            if (Math.Abs(p.X - x1) <= 6) return 1;
            if (Math.Abs(p.X - x2) <= 6) return 2;
            if (p.X > x1 && p.X < x2) return 3;
            return 0;
        }

        /// <summary>把滑块窗口换算回数据域并生效（纵轴同步重算）。</summary>
        private void ApplySliderWindow(double x1, double x2)
        {
            if (_layout == null) return;
            var r = _layout.SliderRect;
            double span = Math.Max(1e-9, _xFullMax - _xFullMin);

            double d1 = _xFullMin + Math.Clamp((x1 - r.Left) / Math.Max(1, r.Width), 0, 1) * span;
            double d2 = _xFullMin + Math.Clamp((x2 - r.Left) / Math.Max(1, r.Width), 0, 1) * span;
            if (d2 < d1) (d1, d2) = (d2, d1);

            // 整段都选中时视为未过滤，避免出现"全选还要双击恢复"的状态
            bool full = Math.Abs(d1 - _xFullMin) < 1e-9 && Math.Abs(d2 - _xFullMax) < 1e-9;
            _filterMin = full ? null : d1;
            _filterMax = full ? null : d2;

            ComputeXDomain();
            ComputeYDomain();
            InvalidateVisual();
        }

        private void DrawBrushOverlay(DrawingContext dc, ChartLayout layout)
        {
            _filterBadgeRect = Rect.Empty;
            // 已过滤状态：右上角提示条（可点击复位），双击同样复位
            if (BrushFilter && _filterMin.HasValue && _filterMax.HasValue && !_dragging)
                DrawFilterBadge(dc, layout);

            if (!BrushFilter || !_dragging) return;
            var content = layout.Content;
            double x1 = Math.Max(content.Left, Math.Min(_dragStart.X, _dragCurrent.X));
            double x2 = Math.Min(content.Right, Math.Max(_dragStart.X, _dragCurrent.X));
            if (x2 - x1 < 0.5) return;

            var primary = (AccentBrush as SolidColorBrush)?.Color ?? Colors.DodgerBlue;

            // 选区之外压暗，像 Web 端 brushX 那样把未选区域"挖掉"
            var mask = new SolidColorBrush(Color.FromArgb(22, 0, 0, 0));
            mask.Freeze();
            if (x1 > content.Left) dc.DrawRectangle(mask, null, new Rect(content.Left, content.Top, x1 - content.Left, content.Height));
            if (x2 < content.Right) dc.DrawRectangle(mask, null, new Rect(x2, content.Top, content.Right - x2, content.Height));

            var fill = new SolidColorBrush(Color.FromArgb(26, primary.R, primary.G, primary.B));
            fill.Freeze();
            var border = new Pen(new SolidColorBrush(Color.FromArgb(180, primary.R, primary.G, primary.B)), 1)
            {
                DashStyle = new DashStyle(new double[] { 4, 3 }, 0)
            };
            border.Freeze();
            var rect = new Rect(x1, content.Top, x2 - x1, content.Height);
            dc.DrawRectangle(fill, border, rect);

            // 两侧把手：实线细条，方便看清选区的起止
            var handle = new SolidColorBrush(Color.FromArgb(220, primary.R, primary.G, primary.B));
            handle.Freeze();
            dc.DrawRectangle(handle, null, new Rect(x1 - 1, content.Top, 2, content.Height));
            dc.DrawRectangle(handle, null, new Rect(x2 - 1, content.Top, 2, content.Height));

            // 选区宽度标签：拖到哪一段看得见
            string text = FormatDomainX(InverseX(x1, content)) + " → " + FormatDomainX(InverseX(x2, content));
            var ft = Text(text, 11, TextBrush ?? Brushes.Black, false);
            double tw = ft.Width + 14, th = ft.Height + 8;
            double bx = Math.Max(content.Left + 2, Math.Min((x1 + x2) / 2 - tw / 2, content.Right - tw - 2));
            double by = Math.Max(content.Top + 2, content.Top + 4);
            var bg = new SolidColorBrush(Color.FromArgb(235, primary.R, primary.G, primary.B));
            bg.Freeze();
            dc.DrawRoundedRectangle(bg, null, new Rect(bx, by, tw, th), 3, 3);
            dc.DrawText(new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                    new Typeface("Segoe UI"), 11, Brushes.White, 96)
                { TextAlignment = TextAlignment.Left }, new Point(bx + 7, by + 4));
        }

        private void DrawFilterBadge(DrawingContext dc, ChartLayout layout)
        {
            // 滑块有自己的窗口指示，不再额外盖提示条
            if (layout.ShowSlider) { _filterBadgeRect = Rect.Empty; return; }

            var content = layout.Content;
            const string text = "已框选 · 双击恢复";
            var ft = Text(text, 11, SecondaryTextBrush ?? Brushes.Gray, false);
            double w = ft.Width + 16, h = ft.Height + 8;
            var rect = new Rect(content.Right - w - 2, content.Top + 2, w, h);
            _filterBadgeRect = rect;

            var bg = TooltipBackground ?? Brushes.White;
            var border = new Pen(TooltipBorderBrush ?? Brushes.Gainsboro, 1);
            border.Freeze();
            dc.DrawRoundedRectangle(bg, border, rect, 4, 4);
            dc.DrawText(ft, new Point(rect.X + 8, rect.Y + 4));
        }

        /// <summary>把横轴 domain 值格式化成给人看的标签（分类轴取名称、时间轴取日期）。</summary>
        private string FormatDomainX(double v)
        {
            if (_xIsCategory)
            {
                int i = (int)Math.Round(v);
                if (i >= 0 && i < _categories.Count) return _categories[i];
                return v.ToString("0.#", CultureInfo.CurrentCulture);
            }
            if (_xIsTime) return FormatTime(v);
            return v.ToString("0.##", CultureInfo.CurrentCulture);
        }

        // ============ 路径构建 ============

        private static void AppendPath(StreamGeometryContext ctx, List<Point> pts, LineShape shape, double tension, bool isFilled)
        {
            if (pts.Count == 0) return;
            // 面积需要可填充的图元，折线则只要描边；图元始终不显式闭合，由最后一段回到起点隐式闭合
            ctx.BeginFigure(pts[0], isFilled, false);
            if (pts.Count == 1) return;

            switch (shape)
            {
                case LineShape.Vh:
                    for (int i = 1; i < pts.Count; i++)
                    {
                        ctx.LineTo(new Point(pts[i - 1].X, pts[i].Y), true, false);
                        ctx.LineTo(pts[i], true, false);
                    }
                    break;

                case LineShape.Hv:
                    for (int i = 1; i < pts.Count; i++)
                    {
                        ctx.LineTo(new Point(pts[i].X, pts[i - 1].Y), true, false);
                        ctx.LineTo(pts[i], true, false);
                    }
                    break;

                case LineShape.Hvh:
                    for (int i = 1; i < pts.Count; i++)
                    {
                        double mid = (pts[i - 1].X + pts[i].X) / 2;
                        ctx.LineTo(new Point(mid, pts[i - 1].Y), true, false);
                        ctx.LineTo(new Point(mid, pts[i].Y), true, false);
                        ctx.LineTo(pts[i], true, false);
                    }
                    break;

                case LineShape.Smooth:
                    double t = Math.Max(0, Math.Min(1, tension)) / 3 * 2;
                    for (int i = 0; i < pts.Count - 1; i++)
                    {
                        var p0 = i == 0 ? pts[i] : pts[i - 1];
                        var p1 = pts[i];
                        var p2 = pts[i + 1];
                        var p3 = i + 2 < pts.Count ? pts[i + 2] : pts[i + 1];

                        var c1 = new Point(p1.X + (p2.X - p0.X) * t / 2, p1.Y + (p2.Y - p0.Y) * t / 2);
                        var c2 = new Point(p2.X - (p3.X - p1.X) * t / 2, p2.Y - (p3.Y - p1.Y) * t / 2);
                        ctx.BezierTo(c1, c2, p2, true, false);
                    }
                    break;

                default:
                    for (int i = 1; i < pts.Count; i++)
                        ctx.LineTo(pts[i], true, false);
                    break;
            }
        }

        // ============ 交互 ============

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            var p = e.GetPosition(this);

            // 开了框选时给个十字光标，提示这一段可以拖着选
            if (BrushFilter)
            {
                var want = _layout != null && _layout.Content.Contains(p) ? Cursors.Cross : null;
                if (!ReferenceEquals(Cursor, want)) Cursor = want;
            }
            else if (_layout != null && _layout.ShowSlider)
            {
                bool overSlider = _layout.SliderRect.Contains(p);
                var want = overSlider ? Cursors.SizeWE : null;
                if (!ReferenceEquals(Cursor, want)) Cursor = want;
            }

            if (_sliderDrag != 0)
            {
                var sr = _layout!.SliderRect;
                double span = Math.Max(1e-9, _xFullMax - _xFullMin);
                double x1 = sr.Left + ((_filterMin ?? _xFullMin) - _xFullMin) / span * sr.Width;
                double x2 = sr.Left + ((_filterMax ?? _xFullMax) - _xFullMin) / span * sr.Width;

                if (_sliderDrag == 1) x1 = p.X;
                else if (_sliderDrag == 2) x2 = p.X;
                else
                {
                    double width = x2 - x1;
                    double nx = Math.Max(sr.Left, Math.Min(p.X - _sliderGrabOffset, sr.Right - width));
                    x1 = nx;
                    x2 = nx + width;
                }

                // 窗口最窄留 8px，避免两侧把手叠在一起
                if (x2 - x1 < 8)
                {
                    if (_sliderDrag == 1) x1 = x2 - 8;
                    else if (_sliderDrag == 2) x2 = x1 + 8;
                }
                ApplySliderWindow(x1, x2);
                HideTooltip();
                return;
            }

            if (_dragging)
            {
                _dragCurrent = p;
                HideTooltip();
                InvalidateVisual();
                return;
            }

            UpdateHover(p);
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            if (_dragging) return;
            if (Cursor != null) Cursor = null;
            HideTooltip();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            var p = e.GetPosition(this);
            if (_layout == null) return;

            // 双击恢复完整横轴范围，对应 Web 端 brushFilter 的 reset
            if (e.ClickCount == 2)
            {
                if ((_filterMin != null || _filterMax != null))
                {
                    ResetXFilter();
                    e.Handled = true;
                }
                return;
            }

            // 滑块优先：把手或窗口都能拖
            int hit = HitSlider(p);
            if (hit != 0)
            {
                _sliderDrag = hit;
                var sr = _layout.SliderRect;
                double span = Math.Max(1e-9, _xFullMax - _xFullMin);
                double x1 = sr.Left + ((_filterMin ?? _xFullMin) - _xFullMin) / span * sr.Width;
                _sliderGrabOffset = p.X - x1;
                CaptureMouse();
                HideTooltip();
                e.Handled = true;
                return;
            }

            if (BrushFilter && _layout.Content.Contains(p))
            {
                _dragging = true;
                _dragStart = p;
                _dragCurrent = p;
                CaptureMouse();
                e.Handled = true;
            }
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            var p = e.GetPosition(this);
            if (_layout == null) return;

            if (_sliderDrag != 0)
            {
                _sliderDrag = 0;
                if (IsMouseCaptured) ReleaseMouseCapture();
                RaiseXRangeChanged();
                e.Handled = true;
                return;
            }

            // 图例点击：切换系列显示
            foreach (var (bounds, series) in _legendHits)
            {
                if (bounds.Contains(p))
                {
                    series.Visible = !series.Visible;
                    ComputeYDomain();
                    InvalidateVisual();
                    e.Handled = true;
                    return;
                }
            }

            // 右上角「已框选 · 双击恢复」提示条：点一下也能复位
            if (!_filterBadgeRect.IsEmpty && _filterBadgeRect.Contains(p))
            {
                ResetXFilter();
                e.Handled = true;
                return;
            }

            if (_dragging)
            {
                _dragging = false;
                ReleaseMouseCapture();

                double x1 = InverseX(Math.Min(_dragStart.X, _dragCurrent.X), _layout.Content);
                double x2 = InverseX(Math.Max(_dragStart.X, _dragCurrent.X), _layout.Content);
                if (x2 - x1 > 1e-6 && Math.Abs(_dragCurrent.X - _dragStart.X) > 6)
                {
                    _filterMin = Math.Max(_xDomainMin, x1);
                    _filterMax = Math.Min(_xDomainMax, x2);
                    if (_filterMax - _filterMin > 1e-6)
                    {
                        ComputeXDomain();
                        ComputeYDomain();
                        StartReveal();
                        RaiseXRangeChanged();
                    }
                }
                InvalidateVisual();
                e.Handled = true;
                return;
            }

            if (!_layout.Content.Contains(p)) return;

            double domainX = InverseX(p.X, _layout.Content);
            var points = new List<ChartDataPoint>();
            string label = string.Empty;
            object? item = null;

            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                var dp = FindNearest(s, domainX);
                if (dp == null) continue;
                points.Add(new ChartDataPoint(s.Name, dp.Y, dp.Item));
                if (item == null) item = dp.Item;
                if (label.Length == 0) label = dp.Label;
            }

            if (points.Count == 0) return;

            double snapped = _xIsCategory ? Math.Round(domainX) : domainX;

            // 点击后在图上留一个标记，取值不只出现在文字里
            _pinX = snapped;
            _pinLabel = label;
            PinTooltip(p, snapped, label);
            InvalidateVisual();

            RaiseEvent(new ChartClickEventArgs(ElementClickEvent, this, snapped, label, points, item, p));
        }

        /// <summary>点击取值的数据面板：钉在落点旁，不跟鼠标走；下次点击或数据变化才更新。</summary>
        private void PinTooltip(Point p, double domainX, string label)
        {
            _pinRows.Clear();
            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                var dp = FindNearest(s, domainX);
                if (dp == null) continue;
                _pinRows.Add((s.Brush, s.Name, FormatY(dp.Y)));
            }

            _pinTitle = !string.IsNullOrEmpty(label) ? label : FormatX(domainX);
            MeasureBox(_pinTitle, _pinRows, out _pinTipW, out _pinTipH);

            var origin = ComputeBoxOrigin(p, _pinTipW, _pinTipH);
            _pinTipX = origin.X;
            _pinTipY = origin.Y;
            _pinTipVisible = _pinRows.Count > 0;
        }

        /// <summary>
        /// 对应 Web 端 getDataByXY({x,y}, { shared: true })：把控件内的点映射成数据值。
        /// shared 为 true 时返回该横轴位置上所有可见系列的值，false 时只返回最近的一个点。
        /// </summary>
        public IReadOnlyList<ChartDataPoint> GetDataAt(Point position, bool shared = true)
        {
            var result = new List<ChartDataPoint>();
            if (_layout == null) return result;

            var content = _layout.Content;
            if (!content.Contains(position)) return result;

            double domainX = InverseX(position.X, content);
            LineSeries? nearestSeries = null;
            double nearestDist = double.MaxValue;

            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                var dp = FindNearest(s, domainX);
                if (dp == null) continue;

                if (shared)
                {
                    result.Add(new ChartDataPoint(s.Name, dp.Y, dp.Item));
                    continue;
                }

                double dist = Math.Abs(dp.X - domainX);
                if (dist < nearestDist) { nearestDist = dist; nearestSeries = s; }
            }

            if (!shared && nearestSeries != null)
            {
                var dp = FindNearest(nearestSeries, domainX);
                if (dp != null) result.Add(new ChartDataPoint(nearestSeries.Name, dp.Y, dp.Item));
            }

            return result;
        }

        /// <summary>复位横轴框选范围，回到完整数据区间。</summary>
        public void ResetXFilter()
        {
            if (_filterMin == null && _filterMax == null) return;
            _filterMin = null;
            _filterMax = null;
            ComputeXDomain();
            ComputeYDomain();
            StartReveal();
            RaiseXRangeChanged();
        }

        /// <summary>当前框选区间（未框选时为 null），与 Web 端 brushFilter 的选区等价。</summary>
        public (double? Min, double? Max) XFilterRange => (_filterMin, _filterMax);

        private void RaiseXRangeChanged() =>
            XRangeChanged?.Invoke(this, new ChartXRangeEventArgs(_filterMin, _filterMax));

        private void StartReveal()
        {
            if (Animate && IsLoaded)
            {
                _reveal = 0;
                _animStart = DateTime.Now;
                _animDuration = Math.Max(80, AnimationDuration);
                _animTimer.Start();
            }
            InvalidateVisual();
        }

        private void UpdateHover(Point p)
        {
            if (_layout == null || !ShowTooltip) return;
            var content = _layout.Content;

            // 悬停范围覆盖整个绘图区（横向整宽、纵向到 x 轴标签带），
            // 从而相邻两个数据点之间、曲线上下的空白区都能取到值，只有移出图表才隐藏
            var area = new Rect(0, content.Top - 8, ActualWidth,
                content.Height + _layout.XAxisHeight + 16);
            if (_layout.ShowSlider)
            {
                // 滑块占了下半截，别让它的区域也触发数据面板
                double bottom = Math.Min(area.Bottom, _layout.SliderRect.Top - 4);
                area.Height = Math.Max(1, bottom - area.Top);
            }
            if (!area.Contains(p))
            {
                HideTooltip();
                return;
            }

            double domainX = InverseX(p.X, content);
            var pts = new List<(LineSeries Series, LinePoint Point)>();
            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                var dp = FindNearest(s, domainX);
                if (dp != null) pts.Add((s, dp));
            }
            if (pts.Count == 0)
            {
                HideTooltip();
                return;
            }

            // 准星跟随鼠标的真实 x（不吸附到数据点），面板横向连续平移
            _crossX = Math.Max(content.Left, Math.Min(content.Right, p.X));
            _hoverIndex = 1;

            var anchor = pts[0].Point;
            string key = (_xIsCategory ? anchor.Label : FormatTimeOrNumber(anchor)) + "|" + pts.Count;
            if (!string.Equals(key, _tipKey, StringComparison.Ordinal))
            {
                _tipKey = key;
                BuildTooltipRows(pts, anchor);
            }

            MeasureTooltip();
            ComputeTooltipTarget(p);

            if (!_tipVisible)
            {
                _tipVisible = true;
                _tipX = _tipTargetX;
                _tipY = _tipTargetY;
            }
            if (!_tipTimer.IsEnabled) _tipTimer.Start();

            InvalidateVisual();
        }

        private void BuildTooltipRows(List<(LineSeries Series, LinePoint Point)> pts, LinePoint anchor)
        {
            _tipRows.Clear();
            _tipTitle = _xIsCategory ? anchor.Label : FormatTimeOrNumber(anchor);
            foreach (var (series, point) in pts)
                _tipRows.Add((series.Brush, series.Name, FormatY(point.Y)));
        }

        private void MeasureTooltip()
        {
            MeasureBox(_tipTitle, _tipRows, out _tipW, out _tipH);
        }

        private void MeasureBox(string title, List<(Brush Brush, string Name, string Value)> rows,
            out double width, out double height)
        {
            double titleW = MeasureText(title, 12, true).Width;
            double nameW = 0, valW = 0;
            foreach (var (_, name, value) in rows)
            {
                nameW = Math.Max(nameW, MeasureText(name, 12, false).Width);
                valW = Math.Max(valW, MeasureText(value, 12, true).Width);
            }

            // 行内容：12(左距) + 8(色点) + 8(间距) + 名称 + 16(间距) + 数值 + 12(右距)
            double rowsW = 12 + 8 + 8 + nameW + 16 + valW + 12;
            double raw = Math.Max(rowsW, titleW + 24);
            width = Math.Max(120, Math.Ceiling(raw / 8.0) * 8);   // 量化到 8px，减少换点时的宽抖动
            height = 8 + 18 + rows.Count * 20 + 6;
        }

        /// <summary>面板落点：优先右侧，放不下翻左侧；纵向优先上方，放不下翻下方。</summary>
        private Point ComputeBoxOrigin(Point p, double w, double h)
        {
            const double gap = 16, pad = 6;
            double maxW = ActualWidth, maxH = ActualHeight;

            double x = p.X + gap;
            if (x + w > maxW - pad) x = p.X - gap - w;
            if (x < pad) x = pad;
            if (x + w > maxW - pad) x = Math.Max(pad, maxW - pad - w);

            double y = p.Y - h - 12;
            if (y < pad) y = p.Y + 16;
            if (y + h > maxH - pad) y = Math.Max(pad, maxH - pad - h);

            return new Point(x, y);
        }

        private void ComputeTooltipTarget(Point p)
        {
            var origin = ComputeBoxOrigin(p, _tipW, _tipH);
            _tipTargetX = origin.X;
            _tipTargetY = origin.Y;
        }

        private void OnTooltipTick(object? sender, EventArgs e)
        {
            if (!_tipVisible)
            {
                _tipTimer.Stop();
                return;
            }

            double k = Math.Max(0.06, Math.Min(1, TooltipFollowSpeed));
            _tipX += (_tipTargetX - _tipX) * k;
            _tipY += (_tipTargetY - _tipY) * k;

            if (Math.Abs(_tipTargetX - _tipX) < 0.4 && Math.Abs(_tipTargetY - _tipY) < 0.4)
            {
                _tipX = _tipTargetX;
                _tipY = _tipTargetY;
                _tipTimer.Stop();
            }

            InvalidateVisual();
        }

        private void HideTooltip()
        {
            _tipTimer.Stop();
            _tipKey = string.Empty;
            if (!_tipVisible && _hoverIndex < 0) return;
            _tipVisible = false;
            _hoverIndex = -1;
            InvalidateVisual();
        }

        private string FormatTimeOrNumber(LinePoint p)
        {
            if (_xIsTime) return FormatTime(p.X);
            return p.X.ToString("0.##", CultureInfo.CurrentCulture);
        }

        private void OnAnimationTick(object? sender, EventArgs e)
        {
            double elapsed = (DateTime.Now - _animStart).TotalMilliseconds;
            double t = Math.Min(1, elapsed / _animDuration);
            _reveal = 1 - Math.Pow(1 - t, 3);
            if (t >= 1)
            {
                _reveal = 1;
                _animTimer.Stop();
            }
            InvalidateVisual();
        }

        // ============ 查找与工具 ============

        private static LinePoint? FindNearest(LineSeries s, double x)
        {
            LinePoint? best = null;
            double bestDist = double.MaxValue;
            foreach (var p in s.Points)
            {
                if (p.IsGap) continue;
                double d = Math.Abs(p.X - x);
                if (d < bestDist) { bestDist = d; best = p; }
            }
            return best;
        }

        private static object? GetFieldValue(object item, string field)
        {
            if (item == null || string.IsNullOrEmpty(field)) return null;

            if (item is IDictionary<string, object?> generic)
                return generic.TryGetValue(field, out var v) ? v : null;
            if (item is IDictionary dict)
                return dict.Contains(field) ? dict[field] : null;

            var type = item.GetType();
            var key = (type, field);
            if (!MemberCache.TryGetValue(key, out var member))
            {
                member = type.GetProperty(field,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                member ??= (MemberInfo?)type.GetField(field,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                MemberCache[key] = member;
            }

            return member switch
            {
                PropertyInfo p => p.GetValue(item),
                FieldInfo f => f.GetValue(item),
                _ => null
            };
        }

        private static double ToDouble(object? value)
        {
            if (value == null) return double.NaN;
            if (value is double d) return d;
            try { return Convert.ToDouble(value, CultureInfo.InvariantCulture); }
            catch { return double.NaN; }
        }

        private static double ToOADate(object? value)
        {
            return value switch
            {
                DateTime dt => dt.ToOADate(),
                DateTimeOffset dto => dto.DateTime.ToOADate(),
                _ => ToDouble(value)
            };
        }

        private static Brush WithOpacity(Brush brush, double opacity)
        {
            if (brush is SolidColorBrush s)
            {
                var b = new SolidColorBrush(Color.FromArgb(
                    (byte)Math.Max(0, Math.Min(255, s.Color.A * opacity)), s.Color.R, s.Color.G, s.Color.B));
                b.Freeze();
                return b;
            }
            var clone = brush.Clone();
            clone.Opacity = opacity;
            if (clone.CanFreeze) clone.Freeze();
            return clone;
        }

        private FormattedText Text(string text, double size, Brush brush, bool bold)
        {
            var dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            return new FormattedText(
                text ?? string.Empty,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(new FontFamily("Microsoft YaHei UI"),
                    FontStyles.Normal,
                    bold ? FontWeights.SemiBold : FontWeights.Normal,
                    FontStretches.Normal),
                size,
                brush,
                dpi);
        }

        private FormattedText MeasureText(string text, double size, bool bold) => Text(text, size, Brushes.Gray, bold);

        // ============ 刻度算法 ============

        private static double NiceStep(double raw)
        {
            if (raw <= 0 || double.IsNaN(raw) || double.IsInfinity(raw)) return 1;
            double exponent = Math.Floor(Math.Log10(raw));
            double fraction = raw / Math.Pow(10, exponent);
            double nice;
            if (fraction <= 1) nice = 1;
            else if (fraction <= 2) nice = 2;
            else if (fraction <= 5) nice = 5;
            else nice = 10;
            return nice * Math.Pow(10, exponent);
        }

        private static (double Min, double Max, double Step) NiceDomain(double min, double max, int tickCount)
        {
            if (max < min) (min, max) = (max, min);
            if (Math.Abs(max - min) < 1e-12)
            {
                max = min + 1;
            }
            double step = NiceStep((max - min) / Math.Max(1, tickCount - 1));
            double niceMin = Math.Floor(min / step) * step;
            double niceMax = Math.Ceiling(max / step) * step;
            return (niceMin, niceMax, step);
        }

        // ============ 依赖属性工具 ============

        private static DependencyProperty Reg<T>(string name, T defaultValue,
            PropertyChangedCallback? changed = null, bool affectsMeasure = false)
        {
            var options = FrameworkPropertyMetadataOptions.AffectsRender;
            if (affectsMeasure) options |= FrameworkPropertyMetadataOptions.AffectsMeasure;
            return DependencyProperty.Register(name, typeof(T), typeof(AntLineChart),
                new FrameworkPropertyMetadata(defaultValue, options, changed));
        }

        private static void OnDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var chart = (AntLineChart)d;
            chart._dirty = true;
            chart.InvalidateVisual();
        }

        private static void OnVisualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var chart = (AntLineChart)d;
            chart.InvalidateVisual();
        }

        // ============ 内部模型 ============

        private sealed class LinePoint
        {
            public LinePoint(double x, double y, string label, object? item)
            {
                X = x;
                Y = y;
                Label = label;
                Item = item;
            }
            /// <summary>获取或设置 X。<para>English: Gets or sets the X value.</para></summary>

            public double X { get; }
            /// <summary>获取或设置 Y。<para>English: Gets or sets the Y value.</para></summary>
            public double Y { get; }
            /// <summary>标签文字。<para>English: Gets or sets the Label value.</para></summary>
            public string Label { get; }
            /// <summary>获取或设置 Item。<para>English: Gets or sets the Item value.</para></summary>
            public object? Item { get; }
            public bool IsGap => double.IsNaN(Y);
        }

        private sealed class LineSeries
        {
            public LineSeries(string name) => Name = name;
            /// <summary>获取或设置 Name。<para>English: Gets or sets the Name value.</para></summary>

            public string Name { get; }
            /// <summary>获取或设置 Brush。<para>English: Gets or sets the Brush value.</para></summary>
            public Brush Brush { get; set; } = Brushes.SteelBlue;
            /// <summary>获取或设置 Visible。<para>English: Gets or sets the Visible value.</para></summary>
            public bool Visible { get; set; } = true;
            /// <summary>获取或设置 Points。<para>English: Gets or sets the Points value.</para></summary>
            public List<LinePoint> Points { get; } = new();

            // 按系列样式覆盖（null 表示沿用图表级默认值）
            /// <summary>宽度。<para>English: Gets or sets the Width value.</para></summary>
            public double? Width { get; set; }
            /// <summary>获取或设置 Dash。<para>English: Gets or sets the Dash value.</para></summary>
            public DoubleCollection? Dash { get; set; }
            /// <summary>获取或设置 Opacity。<para>English: Gets or sets the Opacity value.</para></summary>
            public double? Opacity { get; set; }
            /// <summary>形状。<para>English: Gets or sets the Shape value.</para></summary>
            public LineShape? Shape { get; set; }
        }
    }
}