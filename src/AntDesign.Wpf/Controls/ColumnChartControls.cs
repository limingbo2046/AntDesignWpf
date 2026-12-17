using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>柱状图区间标注：用背景色标出一段类别（对应 Web 端区间标注）。</summary>
    public sealed class ColumnBandAnnotation
    {
        /// <summary>起始类别序号（含）。</summary>
        public int From { get; set; }

        /// <summary>结束类别序号（含）。</summary>
        public int To { get; set; }

        /// <summary>标注文字，空则不写。</summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>背景色，缺省浅黄。</summary>
        public Brush? Fill { get; set; }
    }

    /// <summary>
    /// 柱状图。对标 Ant Design Charts 的 Column：单系列、分组、堆叠、百分比堆叠、
    /// 区间柱、背景柱、按值着色、数值标签、总量标注、转化率、连接带、区间标注、
    /// 范围滑块 / 横向滚动、点击取值、导出，全部自绘。
    /// <para>English: WPF implementation of the antd Column Chart component.</para></summary>
    public sealed class AntColumnChart : FrameworkElement
    {
        private static readonly string[] DefaultPalette =
        {
            "#5B8FF9", "#5AD8A6", "#5D7092", "#F6BD16", "#E8684A",
            "#6DC8EC", "#9270CA", "#FF9D4D", "#269A99", "#FF99C3"
        };

        // ============ 依赖属性 ============

        private static DependencyProperty Reg2<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntColumnChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));

        public static readonly DependencyProperty DataProperty = Reg2<IEnumerable?>("Data", null, OnDataChanged);
        public static readonly DependencyProperty XFieldProperty = Reg2("XField", "x", OnDataChanged);
        public static readonly DependencyProperty YFieldProperty = Reg2("YField", "y", OnDataChanged);
        public static readonly DependencyProperty Y1FieldProperty = Reg2("Y1Field", string.Empty, OnDataChanged);
        public static readonly DependencyProperty SeriesFieldProperty = Reg2("SeriesField", string.Empty, OnDataChanged);
        public static readonly DependencyProperty SeriesNameProperty = Reg2("SeriesName", string.Empty, OnDataChanged);
        public static readonly DependencyProperty ColorFieldProperty = Reg2("ColorField", string.Empty, OnDataChanged);

        public static readonly DependencyProperty StackProperty = Reg2("Stack", false, OnDataChanged);
        /// <summary>自定义提示框模板：{name} 系列名、{value} 数值、{category} 类目、{percent} 占比。</summary>
        public static readonly DependencyProperty TooltipTemplateProperty = Reg2("TooltipTemplate", string.Empty, OnDataChanged);
        public static readonly DependencyProperty PercentProperty = Reg2("Percent", false, OnDataChanged);
        public static readonly DependencyProperty GroupPaddingProperty = Reg2("GroupPadding", 0.08d, OnVisual);
        public static readonly DependencyProperty ColumnWidthRatioProperty = Reg2("ColumnWidthRatio", 0.6d, OnVisual);
        public static readonly DependencyProperty MaxColumnWidthProperty = Reg2("MaxColumnWidth", double.NaN, OnVisual);
        public static readonly DependencyProperty MinColumnHeightProperty = Reg2("MinColumnHeight", 0d, OnVisual);
        public static readonly DependencyProperty CornerRadiusProperty = Reg2("CornerRadius", 2d, OnVisual);

        public static readonly DependencyProperty ShowBackgroundProperty = Reg2("ShowBackground", false, OnVisual);
        public static readonly DependencyProperty BackgroundFillProperty = Reg2<Brush?>("BackgroundFill", null, OnVisual);
        public static readonly DependencyProperty BackgroundValueProperty = Reg2("BackgroundValue", double.NaN, OnVisual);
        public static readonly DependencyProperty ValueColorsProperty = Reg2<IEnumerable?>("ValueColors", null, OnVisual);

        public static readonly DependencyProperty ShowLabelProperty = Reg2("ShowLabel", false, OnVisual);
        public static readonly DependencyProperty LabelFormatProperty = Reg2("LabelFormat", string.Empty, OnVisual);
        public static readonly DependencyProperty LabelFontSizeProperty = Reg2("LabelFontSize", 11d, OnVisual);
        public static readonly DependencyProperty LabelBrushProperty = Reg2<Brush?>("LabelBrush", null, OnVisual);
        public static readonly DependencyProperty ShowTotalProperty = Reg2("ShowTotal", false, OnVisual);
        public static readonly DependencyProperty TotalFormatProperty = Reg2("TotalFormat", "总量 {0}", OnVisual);

        public static readonly DependencyProperty ConversionTagProperty = Reg2("ConversionTag", false, OnVisual);
        public static readonly DependencyProperty StackBandProperty = Reg2("StackBand", false, OnVisual);
        public static readonly DependencyProperty BandAnnotationsProperty = Reg2<IList?>("BandAnnotations", null, OnVisual);

        public static readonly DependencyProperty ShowSliderProperty = Reg2("ShowSlider", false, OnDataChanged);
        public static readonly DependencyProperty ShowScrollbarProperty = Reg2("ShowScrollbar", false, OnDataChanged);
        public static readonly DependencyProperty VisibleCountProperty = Reg2("VisibleCount", double.NaN, OnDataChanged);

        public static readonly DependencyProperty YMinProperty = Reg2("YMin", double.NaN, OnVisual);
        public static readonly DependencyProperty YMaxProperty = Reg2("YMax", double.NaN, OnVisual);
        public static readonly DependencyProperty YLabelFormatProperty = Reg2("YLabelFormat", string.Empty, OnVisual);
        public static readonly DependencyProperty ShowYGridProperty = Reg2("ShowYGrid", true, OnVisual);
        public static readonly DependencyProperty ShowXGridProperty = Reg2("ShowXGrid", false, OnVisual);
        public static readonly DependencyProperty YAxisTitleProperty = Reg2("YAxisTitle", string.Empty, OnVisual);
        public static readonly DependencyProperty ShowXAxisProperty = Reg2("ShowXAxis", true, OnVisual);
        public static readonly DependencyProperty ShowYAxisProperty = Reg2("ShowYAxis", true, OnVisual);

        public static readonly DependencyProperty ShowLegendProperty = Reg2("ShowLegend", true, OnVisual);
        public static readonly DependencyProperty SeriesImagesProperty = Reg2<IDictionary?>("SeriesImages", null, OnVisual);
        public static readonly DependencyProperty AxisIconsProperty = Reg2<IDictionary?>("AxisIcons", null, OnVisual);
        public static readonly DependencyProperty AxisIconFieldProperty = Reg2("AxisIconField", string.Empty, OnVisual);
        public static readonly DependencyProperty ThreeDProperty = Reg2("ThreeD", false, OnVisual);
        public static readonly DependencyProperty ThreeDDepthProperty = Reg2("ThreeDDepth", 10d, OnVisual);
        public static readonly DependencyProperty TitleProperty = Reg2("Title", string.Empty, OnVisual);
        public static readonly DependencyProperty SubtitleProperty = Reg2("Subtitle", string.Empty, OnVisual);
        public static readonly DependencyProperty ShowTooltipProperty = Reg2("ShowTooltip", true, OnVisual);

        public static readonly DependencyProperty PaletteProperty = Reg2<IEnumerable?>("Palette", null, OnVisual);
        public static readonly DependencyProperty ColumnFillProperty = Reg2<Brush?>("ColumnFill", null, OnVisual);

        public static readonly DependencyProperty AnimateProperty = Reg2("Animate", true, OnVisual);
        public static readonly DependencyProperty AnimationDurationProperty = Reg2("AnimationDuration", 600, OnVisual);

        public static readonly DependencyProperty ChartMarginProperty = Reg2("ChartMargin", 16d, OnVisual);
        public static readonly DependencyProperty ChartBackgroundProperty = Reg2<Brush?>("ChartBackground", null, OnVisual);
        public static readonly DependencyProperty TextBrushProperty = Reg2<Brush?>("TextBrush", null, OnVisual);
        public static readonly DependencyProperty SecondaryTextBrushProperty = Reg2<Brush?>("SecondaryTextBrush", null, OnVisual);
        public static readonly DependencyProperty GridBrushProperty = Reg2<Brush?>("GridBrush", null, OnVisual);
        public static readonly DependencyProperty AxisBrushProperty = Reg2<Brush?>("AxisBrush", null, OnVisual);
        public static readonly DependencyProperty TooltipBackgroundProperty = Reg2<Brush?>("TooltipBackground", null, OnVisual);
        public static readonly DependencyProperty TooltipBorderBrushProperty = Reg2<Brush?>("TooltipBorderBrush", null, OnVisual);
        public static readonly DependencyProperty AccentBrushProperty = Reg2<Brush?>("AccentBrush", null, OnVisual);

        private static void OnDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntColumnChart)d).Rebuild();
        private static void OnVisual(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntColumnChart)d).InvalidateVisual();

        // ============ 公开属性 ============
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 XField。<para>English: Gets or sets the XField value.</para></summary>
        public string XField { get => (string)GetValue(XFieldProperty); set => SetValue(XFieldProperty, value); }
        /// <summary>获取或设置 YField。<para>English: Gets or sets the YField value.</para></summary>
        public string YField { get => (string)GetValue(YFieldProperty); set => SetValue(YFieldProperty, value); }
        /// <summary>获取或设置 Y1Field。<para>English: Gets or sets the Y1Field value.</para></summary>
        public string Y1Field { get => (string)GetValue(Y1FieldProperty); set => SetValue(Y1FieldProperty, value); }
        /// <summary>获取或设置 SeriesField。<para>English: Gets or sets the SeriesField value.</para></summary>
        public string SeriesField { get => (string)GetValue(SeriesFieldProperty); set => SetValue(SeriesFieldProperty, value); }
        /// <summary>获取或设置 SeriesName。<para>English: Gets or sets the SeriesName value.</para></summary>
        public string SeriesName { get => (string)GetValue(SeriesNameProperty); set => SetValue(SeriesNameProperty, value); }
        /// <summary>获取或设置 ColorField。<para>English: Gets or sets the ColorField value.</para></summary>
        public string ColorField { get => (string)GetValue(ColorFieldProperty); set => SetValue(ColorFieldProperty, value); }
        /// <summary>获取或设置 Stack。<para>English: Gets or sets the Stack value.</para></summary>

        public bool Stack { get => (bool)GetValue(StackProperty); set => SetValue(StackProperty, value); }
        /// <summary>获取或设置 TooltipTemplate。<para>English: Gets or sets the TooltipTemplate value.</para></summary>
        public string TooltipTemplate { get => (string)GetValue(TooltipTemplateProperty); set => SetValue(TooltipTemplateProperty, value); }
        /// <summary>百分比。<para>English: Gets or sets the Percent value.</para></summary>
        public bool Percent { get => (bool)GetValue(PercentProperty); set => SetValue(PercentProperty, value); }
        /// <summary>获取或设置 GroupPadding。<para>English: Gets or sets the GroupPadding value.</para></summary>
        public double GroupPadding { get => (double)GetValue(GroupPaddingProperty); set => SetValue(GroupPaddingProperty, value); }
        /// <summary>获取或设置 ColumnWidthRatio。<para>English: Gets or sets the ColumnWidthRatio value.</para></summary>
        public double ColumnWidthRatio { get => (double)GetValue(ColumnWidthRatioProperty); set => SetValue(ColumnWidthRatioProperty, value); }
        /// <summary>获取或设置 MaxColumnWidth。<para>English: Gets or sets the MaxColumnWidth value.</para></summary>
        public double MaxColumnWidth { get => (double)GetValue(MaxColumnWidthProperty); set => SetValue(MaxColumnWidthProperty, value); }
        /// <summary>获取或设置 MinColumnHeight。<para>English: Gets or sets the MinColumnHeight value.</para></summary>
        public double MinColumnHeight { get => (double)GetValue(MinColumnHeightProperty); set => SetValue(MinColumnHeightProperty, value); }
        /// <summary>圆角。<para>English: Gets or sets the CornerRadius value.</para></summary>
        public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
        /// <summary>获取或设置 ShowBackground。<para>English: Gets or sets the ShowBackground value.</para></summary>

        public bool ShowBackground { get => (bool)GetValue(ShowBackgroundProperty); set => SetValue(ShowBackgroundProperty, value); }
        /// <summary>获取或设置 BackgroundFill。<para>English: Gets or sets the BackgroundFill value.</para></summary>
        public Brush? BackgroundFill { get => (Brush?)GetValue(BackgroundFillProperty); set => SetValue(BackgroundFillProperty, value); }
        /// <summary>获取或设置 BackgroundValue。<para>English: Gets or sets the BackgroundValue value.</para></summary>
        public double BackgroundValue { get => (double)GetValue(BackgroundValueProperty); set => SetValue(BackgroundValueProperty, value); }
        /// <summary>获取或设置 ValueColors。<para>English: Gets or sets the ValueColors value.</para></summary>
        public IEnumerable? ValueColors { get => (IEnumerable?)GetValue(ValueColorsProperty); set => SetValue(ValueColorsProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>

        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 LabelFormat。<para>English: Gets or sets the LabelFormat value.</para></summary>
        public string LabelFormat { get => (string)GetValue(LabelFormatProperty); set => SetValue(LabelFormatProperty, value); }
        /// <summary>获取或设置 LabelFontSize。<para>English: Gets or sets the LabelFontSize value.</para></summary>
        public double LabelFontSize { get => (double)GetValue(LabelFontSizeProperty); set => SetValue(LabelFontSizeProperty, value); }
        /// <summary>标签色。<para>English: Gets or sets the LabelBrush value.</para></summary>
        public Brush? LabelBrush { get => (Brush?)GetValue(LabelBrushProperty); set => SetValue(LabelBrushProperty, value); }
        /// <summary>获取或设置 ShowTotal。<para>English: Gets or sets the ShowTotal value.</para></summary>
        public bool ShowTotal { get => (bool)GetValue(ShowTotalProperty); set => SetValue(ShowTotalProperty, value); }
        /// <summary>获取或设置 TotalFormat。<para>English: Gets or sets the TotalFormat value.</para></summary>
        public string TotalFormat { get => (string)GetValue(TotalFormatProperty); set => SetValue(TotalFormatProperty, value); }
        /// <summary>获取或设置 ConversionTag。<para>English: Gets or sets the ConversionTag value.</para></summary>

        public bool ConversionTag { get => (bool)GetValue(ConversionTagProperty); set => SetValue(ConversionTagProperty, value); }
        /// <summary>获取或设置 StackBand。<para>English: Gets or sets the StackBand value.</para></summary>
        public bool StackBand { get => (bool)GetValue(StackBandProperty); set => SetValue(StackBandProperty, value); }
        /// <summary>获取或设置 BandAnnotations。<para>English: Gets or sets the BandAnnotations value.</para></summary>
        public IList? BandAnnotations { get => (IList?)GetValue(BandAnnotationsProperty); set => SetValue(BandAnnotationsProperty, value); }
        /// <summary>获取或设置 ShowSlider。<para>English: Gets or sets the ShowSlider value.</para></summary>

        public bool ShowSlider { get => (bool)GetValue(ShowSliderProperty); set => SetValue(ShowSliderProperty, value); }
        /// <summary>获取或设置 ShowScrollbar。<para>English: Gets or sets the ShowScrollbar value.</para></summary>
        public bool ShowScrollbar { get => (bool)GetValue(ShowScrollbarProperty); set => SetValue(ShowScrollbarProperty, value); }
        /// <summary>获取或设置 VisibleCount。<para>English: Gets or sets the VisibleCount value.</para></summary>
        public double VisibleCount { get => (double)GetValue(VisibleCountProperty); set => SetValue(VisibleCountProperty, value); }
        /// <summary>获取或设置 YMin。<para>English: Gets or sets the YMin value.</para></summary>

        public double YMin { get => (double)GetValue(YMinProperty); set => SetValue(YMinProperty, value); }
        /// <summary>获取或设置 YMax。<para>English: Gets or sets the YMax value.</para></summary>
        public double YMax { get => (double)GetValue(YMaxProperty); set => SetValue(YMaxProperty, value); }
        /// <summary>获取或设置 YLabelFormat。<para>English: Gets or sets the YLabelFormat value.</para></summary>
        public string YLabelFormat { get => (string)GetValue(YLabelFormatProperty); set => SetValue(YLabelFormatProperty, value); }
        /// <summary>获取或设置 ShowYGrid。<para>English: Gets or sets the ShowYGrid value.</para></summary>
        public bool ShowYGrid { get => (bool)GetValue(ShowYGridProperty); set => SetValue(ShowYGridProperty, value); }
        /// <summary>获取或设置 ShowXGrid。<para>English: Gets or sets the ShowXGrid value.</para></summary>
        public bool ShowXGrid { get => (bool)GetValue(ShowXGridProperty); set => SetValue(ShowXGridProperty, value); }
        /// <summary>获取或设置 YAxisTitle。<para>English: Gets or sets the YAxisTitle value.</para></summary>
        public string YAxisTitle { get => (string)GetValue(YAxisTitleProperty); set => SetValue(YAxisTitleProperty, value); }
        /// <summary>获取或设置 ShowXAxis。<para>English: Gets or sets the ShowXAxis value.</para></summary>
        public bool ShowXAxis { get => (bool)GetValue(ShowXAxisProperty); set => SetValue(ShowXAxisProperty, value); }
        /// <summary>获取或设置 ShowYAxis。<para>English: Gets or sets the ShowYAxis value.</para></summary>
        public bool ShowYAxis { get => (bool)GetValue(ShowYAxisProperty); set => SetValue(ShowYAxisProperty, value); }
        /// <summary>获取或设置 ShowLegend。<para>English: Gets or sets the ShowLegend value.</para></summary>

        public bool ShowLegend { get => (bool)GetValue(ShowLegendProperty); set => SetValue(ShowLegendProperty, value); }

        /// <summary>图例用图片：系列名 → 图片（ImageSource / 路径 / URI），对应 Web 端自定义图例 marker。</summary>
        public IDictionary? SeriesImages { get => (IDictionary?)GetValue(SeriesImagesProperty); set => SetValue(SeriesImagesProperty, value); }

        /// <summary>轴标签图标：类别名 → 图片。</summary>
        public IDictionary? AxisIcons { get => (IDictionary?)GetValue(AxisIconsProperty); set => SetValue(AxisIconsProperty, value); }

        /// <summary>轴标签图标取自数据行的哪个字段（优先于 <see cref="AxisIcons"/>）。</summary>
        public string AxisIconField { get => (string)GetValue(AxisIconFieldProperty); set => SetValue(AxisIconFieldProperty, value); }

        /// <summary>立体柱：柱身加顶面和右侧面，形成透视块。</summary>
        public bool ThreeD { get => (bool)GetValue(ThreeDProperty); set => SetValue(ThreeDProperty, value); }

        /// <summary>立体感的进深（像素）。</summary>
        public double ThreeDDepth { get => (double)GetValue(ThreeDDepthProperty); set => SetValue(ThreeDDepthProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>副标题。<para>English: Gets or sets the Subtitle value.</para></summary>
        public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
        /// <summary>获取或设置 ShowTooltip。<para>English: Gets or sets the ShowTooltip value.</para></summary>
        public bool ShowTooltip { get => (bool)GetValue(ShowTooltipProperty); set => SetValue(ShowTooltipProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>

        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }

        /// <summary>所有柱统一填充色，对应 Web 端 style.fill 的常量写法。</summary>
        public Brush? ColumnFill { get => (Brush?)GetValue(ColumnFillProperty); set => SetValue(ColumnFillProperty, value); }
        /// <summary>获取或设置 Animate。<para>English: Gets or sets the Animate value.</para></summary>

        public bool Animate { get => (bool)GetValue(AnimateProperty); set => SetValue(AnimateProperty, value); }
        /// <summary>获取或设置 AnimationDuration。<para>English: Gets or sets the AnimationDuration value.</para></summary>
        public int AnimationDuration { get => (int)GetValue(AnimationDurationProperty); set => SetValue(AnimationDurationProperty, value); }
        /// <summary>获取或设置 ChartMargin。<para>English: Gets or sets the ChartMargin value.</para></summary>

        public double ChartMargin { get => (double)GetValue(ChartMarginProperty); set => SetValue(ChartMarginProperty, value); }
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
        /// <summary>获取或设置 TooltipBackground。<para>English: Gets or sets the TooltipBackground value.</para></summary>
        public Brush? TooltipBackground { get => (Brush?)GetValue(TooltipBackgroundProperty); set => SetValue(TooltipBackgroundProperty, value); }
        /// <summary>获取或设置 TooltipBorderBrush。<para>English: Gets or sets the TooltipBorderBrush value.</para></summary>
        public Brush? TooltipBorderBrush { get => (Brush?)GetValue(TooltipBorderBrushProperty); set => SetValue(TooltipBorderBrushProperty, value); }
        /// <summary>获取或设置 AccentBrush。<para>English: Gets or sets the AccentBrush value.</para></summary>
        public Brush? AccentBrush { get => (Brush?)GetValue(AccentBrushProperty); set => SetValue(AccentBrushProperty, value); }

        /// <summary>点击某根柱（或某组柱）时触发，Points 为该类别下所有系列的取值。</summary>
        public event EventHandler<ChartClickEventArgs> ElementClick
        {
            add => AddHandler(ElementClickEvent, value);
            remove => RemoveHandler(ElementClickEvent, value);
        }

        public static readonly RoutedEvent ElementClickEvent = EventManager.RegisterRoutedEvent(
            "ElementClick", RoutingStrategy.Bubble,
            typeof(EventHandler<ChartClickEventArgs>), typeof(AntColumnChart));

        // ============ 内部状态 ============

        private sealed class ColSeries
        {
            public string Name = string.Empty;
            public Brush Brush = Brushes.SteelBlue;
            public bool Visible = true;
            public readonly Dictionary<int, (double Value, double Value1, object Item)> Points = new();
        }

        private struct Layout
        {
            public Rect Content;
            public Rect Plot;
            public Rect SliderRect;
            public bool ShowSlider;
            public bool ShowScrollbar;
            public Rect ScrollRect;
        }

        private readonly List<string> _cats = new();
        private readonly List<ColSeries> _series = new();
        private readonly List<object> _items = new();
        private Layout _layout;
        private double _yMin, _yMax;
        private List<double> _yTicks = new();

        private bool _empty = true;

        // 动画
        private double _grow = 1;
        private DispatcherTimer? _timer;
        private DateTime _animStart;

        // 视图窗口（类别单位）
        private double _winStart;
        private double _winSize = 1;
        private int _dragMode;      // 0 无，1 左把手，2 右把手，3 窗口
        private double _dragAnchor;
        private double _winAtDrag;
        private double _sizeAtDrag;
        private double _dragOffset;
        private const double SliderHeight = 42;

        // 悬停
        private int _hover = -1;
        private readonly List<(Brush Brush, string Name, string Value)> _tipRows = new();
        private string _tipTitle = string.Empty;
        private Point _tipPos;
        private bool _tipVisible;
        private double _tipW = 140, _tipH = 60;

        private int _selected = -1;

        public AntColumnChart()
        {
            Loaded += (_, _) => { Rebuild(); InvalidateVisual(); };

            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(GridBrushProperty, "AntBorderSecondaryBrush");
            SetResourceReference(AxisBrushProperty, "AntBorderBrush");
            SetResourceReference(AccentBrushProperty, "AntPrimaryBrush");
            SetResourceReference(TooltipBackgroundProperty, "AntBgElevatedBrush");
            SetResourceReference(TooltipBorderBrushProperty, "AntBorderSecondaryBrush");
        }

        // ============ 方法 ============

        /// <summary>替换数据并重绘，等价于 changeData。</summary>
        public void ChangeData(IEnumerable? data) => Data = data;

        /// <summary>当前视图的类别区间（类别序号）。</summary>
        public (double Start, double End) ViewRange => (_winStart, _winStart + _winSize);

        /// <summary>把视图窗口移到某个类别开始处（配合横向滚动）。</summary>
        public void ScrollTo(double start)
        {
            _winStart = Math.Max(0, Math.Min(start, Math.Max(0, _cats.Count - _winSize)));
            InvalidateVisual();
        }

        public void DownloadImage(string path, double scale = 2d)
        {
            var bytes = EncodePng(scale);
            if (bytes == null) return;
            System.IO.File.WriteAllBytes(path, bytes);
        }

        public string ToDataUrl(double scale = 2d)
        {
            var bytes = EncodePng(scale);
            return bytes == null ? string.Empty : Convert.ToBase64String(bytes);
        }

        private byte[]? EncodePng(double scale)
        {
            if (ActualWidth <= 1 || ActualHeight <= 1) return null;
            var bmp = new RenderTargetBitmap(
                Math.Max(1, (int)Math.Round(ActualWidth * scale)),
                Math.Max(1, (int)Math.Round(ActualHeight * scale)),
                96 * scale, 96 * scale, PixelFormats.Pbgra32);
            bmp.Render(this);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using var ms = new System.IO.MemoryStream();
            enc.Save(ms);
            return ms.ToArray();
        }

        // ============ 数据 ============

        private void Rebuild()
        {
            _cats.Clear();
            _series.Clear();
            _items.Clear();

            var rows = new List<object>();
            if (Data != null)
                foreach (var r in Data)
                    if (r != null) rows.Add(r);

            if (rows.Count == 0)
            {
                _empty = true;
                _winStart = 0;
                _winSize = 1;
                _hover = -1;
                InvalidateVisual();
                return;
            }

            // 类别顺序按出现顺序
            var catIndex = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var r in rows)
            {
                string label = FormatCatValue(GetField(r, XField));
                if (!catIndex.ContainsKey(label))
                {
                    catIndex[label] = _cats.Count;
                    _cats.Add(label);
                    _items.Add(r);
                }
            }

            var palette = ResolvePalette();
            int pi = 0;
            bool hasSeriesField = !string.IsNullOrWhiteSpace(SeriesField);

            if (!hasSeriesField)
            {
                var s = new ColSeries
                {
                    Name = string.IsNullOrEmpty(SeriesName) ? (string.IsNullOrEmpty(YField) ? "值" : YField) : SeriesName,
                    Brush = ColumnFill ?? palette[0]
                };
                foreach (var r in rows)
                {
                    string label = FormatCatValue(GetField(r, XField));
                    if (!catIndex.TryGetValue(label, out int idx)) continue;
                    s.Points[idx] = (ToDouble(GetField(r, YField)), ReadY1(r), r);
                }
                _series.Add(s);
            }
            else
            {
                var map = new Dictionary<string, ColSeries>(StringComparer.Ordinal);
                foreach (var r in rows)
                {
                    string name = Convert.ToString(GetField(r, SeriesField), CultureInfo.CurrentCulture) ?? "系列";
                    if (!map.TryGetValue(name, out var s))
                    {
                        s = new ColSeries { Name = name, Brush = ColumnFill ?? palette[pi++ % palette.Count] };
                        map[name] = s;
                        _series.Add(s);
                    }
                    string label = FormatCatValue(GetField(r, XField));
                    if (!catIndex.TryGetValue(label, out int idx)) continue;
                    s.Points[idx] = (ToDouble(GetField(r, YField)), ReadY1(r), r);
                }
            }

            // 颜色字段（常量色或分类色）
            if (!string.IsNullOrWhiteSpace(ColorField))
            {
                if (TryBrush(ColorField) is { } constant)
                    foreach (var s in _series) s.Brush = constant;
            }

            _winSize = ResolveWindowSize();
            _winStart = Math.Min(_winStart, Math.Max(0, _cats.Count - _winSize));
            _empty = false;

            StartReveal();
            InvalidateVisual();
        }

        private double ResolveWindowSize()
        {
            int n = _cats.Count;
            if (n == 0) return 1;
            bool windowed = ShowSlider || ShowScrollbar;
            if (!windowed) return n;
            double want = VisibleCount;
            if (double.IsNaN(want) || want <= 0) want = Math.Min(n, ShowScrollbar ? 12 : n);
            return Math.Min(n, Math.Max(1, want));
        }

        private List<Brush> ResolvePalette()
        {
            var list = new List<Brush>();
            if (Palette != null)
                foreach (var p in Palette)
                {
                    var b = ToBrush(p);
                    if (b != null) list.Add(b);
                }
            if (list.Count == 0)
                foreach (var hex in DefaultPalette)
                    if (TryBrush(hex) is { } b) list.Add(b);
            if (list.Count == 0) list.Add(Brushes.SteelBlue);
            return list;
        }

        private double ReadY1(object row)
        {
            if (string.IsNullOrWhiteSpace(Y1Field)) return double.NaN;
            return ToDouble(GetField(row, Y1Field));
        }

        private static string FormatCatValue(object? v) => v switch
        {
            null => string.Empty,
            DateTime dt => dt.ToString("MM-dd", CultureInfo.CurrentCulture),
            IFormattable f => f.ToString(null, CultureInfo.CurrentCulture),
            _ => v.ToString() ?? string.Empty
        };

        // ============ 布局 ============

        protected override Size MeasureOverride(Size availableSize)
        {
            double w = double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width;
            double h = double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height;
            return new Size(w, h);
        }

        private Layout BuildLayout(double w, double h)
        {
            var layout = new Layout();
            double margin = ChartMargin;
            layout.Content = new Rect(margin, margin, Math.Max(1, w - margin * 2), Math.Max(1, h - margin * 2));

            var plot = layout.Content;
            if (!string.IsNullOrEmpty(Title)) plot.Y += 26;
            if (!string.IsNullOrEmpty(Subtitle)) plot.Y += 18;
            if (plot.Y > layout.Content.Top) plot.Y += 6;

            if (ShowLegend && _series.Count > 1)
            {
                // 图例超过一行时按行数让出高度，避免后几个系列被 break 掉
                double legendH = Math.Min(LegendHeight(layout.Content.Width), Math.Max(26, plot.Height - 90));
                plot.Y += legendH;
                plot.Height = Math.Max(1, plot.Height - legendH);
            }

            layout.ShowSlider = ShowSlider;
            layout.ShowScrollbar = ShowScrollbar;

            const double xtick = 22;
            double leftPad = ShowYAxis ? 46 : 8;
            if (!string.IsNullOrEmpty(YAxisTitle)) leftPad += 16;

            double rightPad = 10;
            double bottom = xtick + 6;
            if (ShowSlider) bottom += SliderHeight + 8;
            if (ShowScrollbar) bottom += 16;

            plot.X = layout.Content.Left + leftPad;
            plot.Width = Math.Max(1, layout.Content.Right - rightPad - plot.X);
            plot.Height = Math.Max(1, layout.Content.Bottom - bottom - plot.Top);

            if (ThreeD)
            {
                // 等轴测柱：最高柱的菱形顶面会高出柱顶 depth，基线处的尖角会低出 depth，
                // 绘图区只需在顶部让出进深，裁剪时上下各放宽 depth
                double depth = Math.Max(1, ThreeDDepth);
                plot.Height = Math.Max(1, plot.Height - depth);
            }

            layout.Plot = plot;

            if (ShowSlider)
                layout.SliderRect = new Rect(plot.Left, layout.Content.Bottom - SliderHeight, plot.Width, SliderHeight - 6);
            if (ShowScrollbar)
                layout.ScrollRect = new Rect(plot.Left, layout.Content.Bottom - 12, plot.Width, 8);

            return layout;
        }

        private void ComputeYDomain()
        {
            double min = double.MaxValue, max = double.MinValue;

            int i0 = (int)Math.Floor(_winStart);
            int i1 = (int)Math.Ceiling(_winStart + _winSize);

            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                foreach (var kv in s.Points)
                {
                    if (kv.Key < i0 || kv.Key >= i1) continue;
                    double v = kv.Value.Value, v1 = kv.Value.Value1;
                    if (!double.IsNaN(v))
                    {
                        min = Math.Min(min, v);
                        max = Math.Max(max, v);
                    }
                    if (!double.IsNaN(v1))
                    {
                        min = Math.Min(min, v1);
                        max = Math.Max(max, v1);
                    }
                }
            }

            if (Percent) { min = 0; max = 100; }
            if (min > max) { min = 0; max = 1; }

            if (Stack && !Percent)
            {
                // 堆叠时按每类总量定标
                for (int i = i0; i < i1; i++)
                {
                    double sum = 0;
                    foreach (var s in _series)
                    {
                        if (!s.Visible) continue;
                        if (s.Points.TryGetValue(i, out var p) && !double.IsNaN(p.Value)) sum += p.Value;
                    }
                    max = Math.Max(max, sum);
                }
            }

            if (!double.IsNaN(YMax)) max = YMax;
            if (!double.IsNaN(YMin)) min = YMin;

            if (min > 0) min = 0;
            if (max <= min) max = min + 1;

            double step = NiceStep((max - min) / 5.0);
            if (!double.IsNaN(YMax)) step = NiceStep((YMax - min) / 5.0);
            double top = Math.Ceiling(max / step) * step;
            if (!double.IsNaN(YMax)) top = YMax;
            double bottom = min < 0 ? Math.Floor(min / step) * step : 0;

            _yMin = bottom;
            _yMax = top;

            _yTicks.Clear();
            for (double v = bottom; v <= top + step * 0.001; v += step) _yTicks.Add(Math.Round(v, 6));
            if (_yTicks.Count > 12)
            {
                var sparse = new List<double>();
                int k = (int)Math.Ceiling(_yTicks.Count / 8.0);
                for (int i = 0; i < _yTicks.Count; i += k) sparse.Add(_yTicks[i]);
                if (sparse[^1] < top - 1e-9) sparse.Add(top);
                _yTicks = sparse;
            }
        }

        private double YPos(double v, Rect plot)
        {
            double span = _yMax - _yMin;
            if (span <= 0) span = 1;
            return plot.Bottom - (v - _yMin) / span * plot.Height;
        }

        private double BandWidth(Rect plot) => plot.Width / Math.Max(1e-6, _winSize);

        // ============ 渲染 ============

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            if (ChartBackground != null) dc.DrawRectangle(ChartBackground, null, new Rect(0, 0, w, h));

            if (_empty || _cats.Count == 0)
            {
                var ft = Text("暂无数据", 13, SecondaryTextBrush ?? Brushes.Gray, false);
                dc.DrawText(ft, new Point((w - ft.Width) / 2, (h - ft.Height) / 2));
                return;
            }

            var layout = BuildLayout(w, h);
            _layout = layout;
            ComputeYDomain();

            DrawTitle(dc, layout);
            DrawGrid(dc, layout);
            DrawBands(dc, layout);

            dc.PushClip(new RectangleGeometry(ThreeD
                ? new Rect(layout.Plot.Left - 1, layout.Plot.Top - Math.Max(1, ThreeDDepth) - 1,
                    layout.Plot.Width + 2,
                    layout.Plot.Height + Math.Max(1, ThreeDDepth) * 2 + 2)
                : layout.Plot));
            DrawBars(dc, layout);
            DrawStackBands(dc, layout);
            DrawLabels(dc, layout);
            DrawConversion(dc, layout);
            DrawSelection(dc, layout);
            dc.Pop();

            DrawAxes(dc, layout);
            DrawLegend(dc, layout);
            DrawScrollbar(dc, layout);
            DrawSlider(dc, layout);
            DrawTooltip(dc, layout);
        }

        private void DrawTitle(DrawingContext dc, Layout l)
        {
            double y = l.Content.Top;
            if (!string.IsNullOrEmpty(Title))
            {
                var ft = Text(Title, 15, TextBrush ?? Brushes.Black, true);
                dc.DrawText(ft, new Point(l.Content.Left, y));
                y += ft.Height + 4;
            }
            if (!string.IsNullOrEmpty(Subtitle))
            {
                var ft = Text(Subtitle, 12, SecondaryTextBrush ?? Brushes.Gray, false);
                dc.DrawText(ft, new Point(l.Content.Left, y));
            }
        }

        private void DrawGrid(DrawingContext dc, Layout l)
        {
            var pen = new Pen(GridBrush ?? Brushes.Gainsboro, 1);
            if (pen.CanFreeze) pen.Freeze();
            var axisPen = new Pen(AxisBrush ?? Brushes.Silver, 1);
            if (axisPen.CanFreeze) axisPen.Freeze();

            if (ShowYGrid)
                foreach (var t in _yTicks)
                {
                    double y = Math.Round(YPos(t, l.Plot)) + 0.5;
                    dc.DrawLine(pen, new Point(l.Plot.Left, y), new Point(l.Plot.Right, y));
                }

            if (ShowYAxis)
            {
                double x = Math.Round(l.Plot.Left) + 0.5;
                dc.DrawLine(axisPen, new Point(x, l.Plot.Top), new Point(x, l.Plot.Bottom));
                foreach (var t in _yTicks)
                {
                    var ft = Text(FormatY(t), 11, SecondaryTextBrush ?? Brushes.Gray, false);
                    double y = YPos(t, l.Plot) - ft.Height / 2;
                    dc.DrawText(ft, new Point(l.Plot.Left - 8 - ft.Width, y));
                }
                if (!string.IsNullOrEmpty(YAxisTitle))
                {
                    var ft = Text(YAxisTitle, 11, SecondaryTextBrush ?? Brushes.Gray, false);
                    dc.PushTransform(new RotateTransform(-90, l.Content.Left + 10, l.Plot.Top + l.Plot.Height / 2));
                    dc.DrawText(ft, new Point(l.Content.Left + 10 - ft.Width / 2, l.Plot.Top + l.Plot.Height / 2));
                    dc.Pop();
                }
            }

            if (ShowXGrid)
                for (int i = 0; i <= (int)Math.Round(_winSize); i++)
                {
                    double x = Math.Round(l.Plot.Left + i * BandWidth(l.Plot)) + 0.5;
                    if (x > l.Plot.Right) break;
                    dc.DrawLine(pen, new Point(x, l.Plot.Top), new Point(x, l.Plot.Bottom));
                }

            if (ShowXAxis)
            {
                double y = Math.Round(l.Plot.Bottom) + 0.5;
                dc.DrawLine(axisPen, new Point(l.Plot.Left, y), new Point(l.Plot.Right, y));

                double band = BandWidth(l.Plot);
                int i0 = (int)Math.Floor(_winStart), i1 = (int)Math.Ceiling(_winStart + _winSize);
                for (int i = i0; i < i1; i++)
                {
                    if (i < 0 || i >= _cats.Count) continue;
                    var ft = Text(_cats[i], 11, SecondaryTextBrush ?? Brushes.Gray, false);
                    double cx = l.Plot.Left + (i + 0.5 - _winStart) * band;
                    if (ft.Width > band - 4)
                    {
                        // 太挤就截断
                        string t = _cats[i];
                        while (ft.Width > band - 4 && t.Length > 1)
                        {
                            t = t[..^1];
                            ft = Text(t + "…", 11, SecondaryTextBrush ?? Brushes.Gray, false);
                        }
                    }

                    var icon = ResolveCategoryIcon(i);
                    if (icon != null)
                    {
                        // 图标 + 文字整体居中
                        double total = 14 + 3 + ft.Width;
                        double left = cx - total / 2;
                        dc.DrawImage(icon, new Rect(left, l.Plot.Bottom + 5, 14, 14));
                        dc.DrawText(ft, new Point(left + 17, l.Plot.Bottom + 6));
                    }
                    else
                    {
                        dc.DrawText(ft, new Point(cx - ft.Width / 2, l.Plot.Bottom + 6));
                    }
                }
            }
        }

        private void DrawBands(DrawingContext dc, Layout l)
        {
            if (BandAnnotations == null) return;
            double band = BandWidth(l.Plot);
            foreach (var o in BandAnnotations)
            {
                if (o is not ColumnBandAnnotation a) continue;
                double x1 = l.Plot.Left + (a.From - _winStart) * band;
                double x2 = l.Plot.Left + (a.To + 1 - _winStart) * band;
                x1 = Math.Max(l.Plot.Left, x1);
                x2 = Math.Min(l.Plot.Right, x2);
                if (x2 <= x1) continue;

                var fill = a.Fill ?? new SolidColorBrush(Color.FromArgb(38, 246, 189, 22));
                dc.DrawRectangle(fill, null, new Rect(x1, l.Plot.Top, x2 - x1, l.Plot.Height));

                if (!string.IsNullOrEmpty(a.Text))
                {
                    var ft = Text(a.Text, 11, SecondaryTextBrush ?? Brushes.Gray, false);
                    dc.DrawText(ft, new Point((x1 + x2) / 2 - ft.Width / 2, l.Plot.Top + 4));
                }
            }
        }

        private void DrawBars(DrawingContext dc, Layout l)
        {
            double band = BandWidth(l.Plot);
            double widthRatio = Math.Max(0.05, Math.Min(1, ColumnWidthRatio));
            double bandW = Math.Min(band * widthRatio, double.IsNaN(MaxColumnWidth) ? double.MaxValue : MaxColumnWidth);

            int i0 = Math.Max(0, (int)Math.Floor(_winStart));
            int i1 = Math.Min(_cats.Count, (int)Math.Ceiling(_winStart + _winSize));

            double bgTop = double.IsNaN(BackgroundValue) ? _yMax : BackgroundValue;
            var bgBrush = BackgroundFill ?? new SolidColorBrush(Color.FromArgb(255, 243, 244, 246));

            for (int i = i0; i < i1; i++)
            {
                double cx = l.Plot.Left + (i + 0.5 - _winStart) * band;

                if (ShowBackground)
                {
                    double top = Math.Min(YPos(0, l.Plot), YPos(bgTop, l.Plot)) ;
                    double hgt = Math.Abs(YPos(bgTop, l.Plot) - YPos(0, l.Plot));
                    var r = new Rect(cx - bandW / 2, top, bandW, hgt);
                    dc.DrawRoundedRectangle(bgBrush, null, r, CornerRadius, CornerRadius);
                }

                var present = new List<ColSeries>();
                foreach (var s in _series)
                    if (s.Visible && s.Points.ContainsKey(i)) present.Add(s);

                if (present.Count == 0) continue;

                if (Stack)
                {
                    double cum = 0;
                    double total = 0;
                    if (Percent)
                        foreach (var s in present)
                        {
                            double v = s.Points[i].Value;
                            if (!double.IsNaN(v)) total += Math.Abs(v);
                        }

                    foreach (var s in present)
                    {
                        double v = s.Points[i].Value;
                        if (double.IsNaN(v)) continue;

                        double value = Percent ? (total > 0 ? Math.Abs(v) / total * 100 : 0) : v;
                        double yTop = YPos(cum + value * _grow, l.Plot);
                        double yBottom = YPos(cum, l.Plot);
                        double hgt = Math.Abs(yBottom - yTop);
                        if (hgt < 0.5 && MinColumnHeight > 0) hgt = Math.Min(MinColumnHeight, Math.Abs(YPos(0, l.Plot) - YPos(value, l.Plot)));

                        var rect = new Rect(cx - bandW / 2, Math.Min(yTop, yBottom), bandW, Math.Max(1, hgt));
                        DrawBar(dc, rect, ColorFor(s, v));
                        cum += value;
                    }
                }
                else
                {
                    int count = present.Count;
                    double gap = Math.Max(1, Math.Min(band * 0.08, band * Math.Max(0, GroupPadding) * 0.35));
                    double bw = Math.Max(3, bandW / count - gap);
                    double startX = cx - (bw * count + gap * (count - 1)) / 2;

                    for (int k = 0; k < count; k++)
                    {
                        var s = present[k];
                        var p = s.Points[i];
                        double v = p.Value;
                        if (double.IsNaN(v)) continue;

                        double top, bottom;
                        if (!double.IsNaN(p.Value1))
                        {
                            // 区间柱：从 y1 画到 y
                            double a = YPos(p.Value1, l.Plot);
                            double b = YPos(v, l.Plot);
                            top = Math.Min(a, b);
                            bottom = Math.Max(a, b);
                        }
                        else
                        {
                            double baseY = YPos(0, l.Plot);
                            double vy = YPos(v * _grow, l.Plot);
                            top = Math.Min(baseY, vy);
                            bottom = Math.Max(baseY, vy);
                        }

                        double hgt = bottom - top;
                        if (hgt < 0.8 && MinColumnHeight > 0 && double.IsNaN(p.Value1)) hgt = MinColumnHeight;

                        var rect = new Rect(startX + k * (bw + gap), top, bw, Math.Max(1, hgt));
                        DrawBar(dc, rect, ColorFor(s, v));
                    }
                }
            }
        }

        /// <summary>
        /// 画一根柱。立体模式是正视等轴测的长方体：正面竖棱在柱子正中，
        /// 左右两个侧面从竖棱分别斜向后上方收，顶面是一块菱形，底边在基线处也收成一个向下的尖角。
        /// </summary>
        private void DrawBar(DrawingContext dc, Rect rect, Brush brush)
        {
            if (!ThreeD || rect.Width < 2 || rect.Height < 2)
            {
                dc.DrawRoundedRectangle(brush, null, rect, CornerRadius, CornerRadius);
                return;
            }

            // 进深：菱形上下角相对左右角的高度，受柱宽限制避免顶面被拉成尖刺
            double h = Math.Max(1, Math.Min(ThreeDDepth, rect.Width * 0.25));
            double x0 = rect.Left, x1 = rect.Right, cx = rect.Left + rect.Width / 2;
            double yT = rect.Top, yB = rect.Bottom;

            // 左侧面
            var left = Quad(dc, new Point(x0, yT), new Point(cx, yT + h), new Point(cx, yB + h), new Point(x0, yB));
            dc.DrawGeometry(brush, null, left);

            // 右侧面（略压暗，制造受光差）
            var right = Quad(dc, new Point(cx, yT + h), new Point(x1, yT), new Point(x1, yB), new Point(cx, yB + h));
            dc.DrawGeometry(Adjust(brush, -0.07), null, right);

            // 顶面菱形
            var top = Quad(dc, new Point(x0, yT), new Point(cx, yT - h), new Point(x1, yT), new Point(cx, yT + h));
            dc.DrawGeometry(Adjust(brush, 0.22), null, top);

            // 正面竖棱提亮
            var edgePen = new Pen(Adjust(brush, 0.35), 1);
            dc.DrawLine(edgePen, new Point(cx, yT + h), new Point(cx, yB + h));
        }

        private static StreamGeometry Quad(DrawingContext _, Point a, Point b, Point c, Point d)
        {
            var g = new StreamGeometry();
            using (var ctx = g.Open())
            {
                ctx.BeginFigure(a, true, true);
                ctx.LineTo(b, true, false);
                ctx.LineTo(c, true, false);
                ctx.LineTo(d, true, false);
            }
            g.Freeze();
            return g;
        }

        private Brush ColorFor(ColSeries s, double v)
        {
            if (ValueColors == null) return s.Brush;
            var list = new List<Brush>();
            foreach (var c in ValueColors)
                if (ToBrush(c) is { } b) list.Add(b);
            if (list.Count == 0) return s.Brush;
            if (list.Count == 1) return list[0];

            double lo = double.MaxValue, hi = double.MinValue;
            foreach (var ser in _series)
                foreach (var kv in ser.Points)
                {
                    if (double.IsNaN(kv.Value.Value)) continue;
                    lo = Math.Min(lo, kv.Value.Value);
                    hi = Math.Max(hi, kv.Value.Value);
                }
            if (lo >= hi) return list[0];
            double t = Math.Max(0, Math.Min(1, (v - lo) / (hi - lo)));
            int idx = (int)Math.Round(t * (list.Count - 1));
            return list[idx];
        }

        private void DrawStackBands(DrawingContext dc, Layout l)
        {
            if (!Stack || !StackBand) return;
            double band = BandWidth(l.Plot);
            double widthRatio = Math.Max(0.05, Math.Min(1, ColumnWidthRatio));
            double bandW = Math.Min(band * widthRatio, double.IsNaN(MaxColumnWidth) ? double.MaxValue : MaxColumnWidth);

            int i0 = Math.Max(0, (int)Math.Floor(_winStart));
            int i1 = Math.Min(_cats.Count - 1, (int)Math.Ceiling(_winStart + _winSize));

            for (int i = i0; i < i1; i++)
            {
                foreach (var s in _series)
                {
                    if (!s.Visible) continue;
                    if (!s.Points.TryGetValue(i, out var p) || !s.Points.ContainsKey(i + 1)) continue;

                    double baseA = StackBase(i, s), baseB = StackBase(i + 1, s);
                    double vA = p.Value, vB = s.Points[i + 1].Value;
                    if (double.IsNaN(vA) || double.IsNaN(vB)) continue;

                    double xA = l.Plot.Left + (i + 0.5 - _winStart) * band;
                    double xB = l.Plot.Left + (i + 1.5 - _winStart) * band;
                    if (xA < l.Plot.Left || xB > l.Plot.Right) continue;

                    var geo = new StreamGeometry();
                    using (var ctx = geo.Open())
                    {
                        ctx.BeginFigure(new Point(xA + bandW / 2, YPos(baseA + vA, l.Plot)), true, true);
                        ctx.LineTo(new Point(xB - bandW / 2, YPos(baseB + vB, l.Plot)), true, false);
                        ctx.LineTo(new Point(xB - bandW / 2, YPos(baseB, l.Plot)), true, false);
                        ctx.LineTo(new Point(xA + bandW / 2, YPos(baseA, l.Plot)), true, false);
                    }
                    geo.Freeze();
                    dc.DrawGeometry(WithOpacity(s.Brush, 0.16), null, geo);
                }
            }
        }

        private double StackBase(int index, ColSeries target)
        {
            double baseV = 0;
            if (Percent)
            {
                double total = 0;
                foreach (var s in _series)
                    if (s.Visible && s.Points.TryGetValue(index, out var q) && !double.IsNaN(q.Value))
                        total += Math.Abs(q.Value);
                foreach (var s in _series)
                {
                    if (s == target) break;
                    if (!s.Visible || !s.Points.TryGetValue(index, out var q) || double.IsNaN(q.Value)) continue;
                    baseV += total > 0 ? Math.Abs(q.Value) / total * 100 : 0;
                }
                return baseV;
            }

            foreach (var s in _series)
            {
                if (s == target) break;
                if (!s.Visible || !s.Points.TryGetValue(index, out var q) || double.IsNaN(q.Value)) continue;
                baseV += q.Value;
            }
            return baseV;
        }

        private void DrawLabels(DrawingContext dc, Layout l)
        {
            if (!ShowLabel && !ShowTotal) return;
            double band = BandWidth(l.Plot);
            var brush = LabelBrush ?? TextBrush ?? Brushes.Black;
            // 立体柱的菱形顶面比柱顶高出进深，标签要相应上移
            double lift = ThreeD ? Math.Max(1, ThreeDDepth) : 0;

            int i0 = Math.Max(0, (int)Math.Floor(_winStart));
            int i1 = Math.Min(_cats.Count, (int)Math.Ceiling(_winStart + _winSize));

            for (int i = i0; i < i1; i++)
            {
                double cx = l.Plot.Left + (i + 0.5 - _winStart) * band;

                if (ShowTotal && Stack)
                {
                    double total = 0;
                    foreach (var s in _series)
                        if (s.Visible && s.Points.TryGetValue(i, out var p) && !double.IsNaN(p.Value))
                            total += Math.Abs(p.Value);

                    string text = Percent ? "100%" : FormatLabel(total);
                    if (!string.IsNullOrEmpty(TotalFormat) && !Percent)
                        text = string.Format(CultureInfo.CurrentCulture, TotalFormat, FormatLabel(total));

                    var ft = Text(text, LabelFontSize, brush, true);
                    double ty = YPos(Percent ? 100 : total, l.Plot) - ft.Height - 4 - lift;
                    dc.DrawText(ft, new Point(cx - ft.Width / 2, Math.Max(l.Plot.Top + 2, ty)));
                    continue;
                }

                if (!ShowLabel) continue;

                if (Stack)
                {
                    double cum = 0;
                    foreach (var s in _series)
                    {
                        if (!s.Visible || !s.Points.TryGetValue(i, out var p) || double.IsNaN(p.Value)) continue;
                        double v = p.Value;
                        double value = v;
                        if (Percent)
                        {
                            double total = 0;
                            foreach (var t in _series)
                                if (t.Visible && t.Points.TryGetValue(i, out var q) && !double.IsNaN(q.Value))
                                    total += Math.Abs(q.Value);
                            value = total > 0 ? Math.Abs(v) / total * 100 : 0;
                        }
                        double yMid = YPos(cum + value / 2, l.Plot);
                        var ft = Text(FormatLabel(v), LabelFontSize, Brushes.White, true);
                        if (ft.Height < Math.Abs(YPos(cum + value, l.Plot) - YPos(cum, l.Plot)) - 2)
                            dc.DrawText(ft, new Point(cx - ft.Width / 2, yMid - ft.Height / 2));
                        cum += value;
                    }
                }
                else
                {
                    var present = _series.Where(s => s.Visible && s.Points.ContainsKey(i)).ToList();
                    if (present.Count == 0) continue;
                    int count = present.Count;
                    double bandW = Math.Min(band * Math.Max(0.05, Math.Min(1, ColumnWidthRatio)),
                        double.IsNaN(MaxColumnWidth) ? double.MaxValue : MaxColumnWidth);
                    double gap = Math.Max(1, Math.Min(band * 0.08, band * Math.Max(0, GroupPadding) * 0.35));
                    double bw = Math.Max(3, bandW / count - gap);
                    double startX = cx - (bw * count + gap * (count - 1)) / 2;

                    for (int k = 0; k < count; k++)
                    {
                        var s = present[k];
                        var p = s.Points[i];
                        if (double.IsNaN(p.Value)) continue;
                        var ft = Text(FormatLabel(p.Value), LabelFontSize, brush, false);
                        double top = YPos(double.IsNaN(p.Value1) ? p.Value : Math.Max(p.Value, p.Value1), l.Plot) - lift;
                        dc.DrawText(ft, new Point(startX + k * (bw + gap) + bw / 2 - ft.Width / 2,
                            Math.Max(l.Plot.Top + 2, top - ft.Height - 3)));
                    }
                }
            }
        }

        private void DrawConversion(DrawingContext dc, Layout l)
        {
            if (!ConversionTag) return;
            double band = BandWidth(l.Plot);

            int i0 = Math.Max(0, (int)Math.Floor(_winStart));
            int i1 = Math.Min(_cats.Count - 1, (int)Math.Ceiling(_winStart + _winSize));

            var pen = new Pen(SecondaryTextBrush ?? Brushes.Gray, 1) { DashStyle = new DashStyle(new double[] { 2, 2 }, 0) };
            if (pen.CanFreeze) pen.Freeze();

            for (int i = i0; i < i1; i++)
            {
                double cur = CategoryTotal(i), next = CategoryTotal(i + 1);
                if (cur <= 0) continue;
                double ratio = next / cur * 100;

                double x1 = l.Plot.Left + (i + 0.5 - _winStart) * band;
                double x2 = l.Plot.Left + (i + 1.5 - _winStart) * band;
                double y = YPos(Math.Max(cur, next), l.Plot) - 16;
                y = Math.Max(l.Plot.Top + 10, y);

                dc.DrawLine(pen, new Point(x1, y), new Point(x2, y));

                string text = ratio.ToString("0.#", CultureInfo.CurrentCulture) + "%";
                var ft = Text(text, 10, SecondaryTextBrush ?? Brushes.Gray, false);
                var box = new Rect((x1 + x2) / 2 - ft.Width / 2 - 5, y - ft.Height / 2 - 2, ft.Width + 10, ft.Height + 4);
                dc.DrawRoundedRectangle(Brushes.White, new Pen(GridBrush ?? Brushes.Gainsboro, 1), box, 3, 3);
                dc.DrawText(ft, new Point(box.X + 5, box.Y + 2));
            }
        }

        private double CategoryTotal(int index)
        {
            double total = 0;
            foreach (var s in _series)
                if (s.Visible && s.Points.TryGetValue(index, out var p) && !double.IsNaN(p.Value))
                    total += Math.Abs(p.Value);
            return total;
        }

        private void DrawSelection(DrawingContext dc, Layout l)
        {
            if (_selected < 0 || _selected >= _cats.Count) return;
            double band = BandWidth(l.Plot);
            double cx = l.Plot.Left + (_selected + 0.5 - _winStart) * band;
            var pen = new Pen(WithOpacity(AccentBrush ?? Brushes.SteelBlue, 0.6), 1);
            var fill = WithOpacity(AccentBrush ?? Brushes.SteelBlue, 0.07);
            dc.DrawRectangle(fill, null, new Rect(cx - band / 2, l.Plot.Top, band, l.Plot.Height));
        }

        private void DrawAxes(DrawingContext dc, Layout l)
        {
            // 轴线与刻度已在 DrawGrid 中处理，这里保留空实现便于扩展
        }

        /// <summary>图例按可用宽度折行后的总高度。</summary>
        private double LegendHeight(double width)
        {
            if (!ShowLegend || _series.Count <= 1) return 0;
            double x = 0;
            int rows = 1;
            foreach (var s in _series)
            {
                double markerW = ResolveSeriesImage(s.Name) != null ? 16 : 10;
                double itemW = markerW + 4 + MeasureText(s.Name, 12, false).Width + 18;
                if (x > 0 && x + itemW > width) { rows++; x = 0; }
                x += itemW;
            }
            return rows * 22 + 4;
        }

        private void DrawLegend(DrawingContext dc, Layout l)
        {
            if (!ShowLegend || _series.Count <= 1) return;
            double startX = l.Plot.Left, x = startX;
            double y = l.Content.Top + (string.IsNullOrEmpty(Title) ? 0 : 26) + (string.IsNullOrEmpty(Subtitle) ? 0 : 18) + 6;
            double maxX = l.Content.Right;

            foreach (var s in _series)
            {
                var ft = Text(s.Name, 12, s.Visible ? (TextBrush ?? Brushes.Black) : (SecondaryTextBrush ?? Brushes.Gray), false);
                var img = ResolveSeriesImage(s.Name);
                double markerW = img != null ? 16 : 10;

                if (x > startX && x + markerW + 4 + ft.Width > maxX) { x = startX; y += 22; }

                if (img != null)
                {
                    dc.PushOpacity(s.Visible ? 1 : 0.3);
                    dc.DrawImage(img, new Rect(x, y + 1, 16, 16));
                    dc.Pop();
                }
                else
                {
                    var brush = s.Visible ? s.Brush : WithOpacity(s.Brush, 0.3);
                    dc.DrawRectangle(brush, null, new Rect(x, y + 4, 10, 10));
                }

                dc.DrawText(ft, new Point(x + markerW + 4, y));
                x += markerW + 4 + ft.Width + 18;
            }
        }

        private void DrawSlider(DrawingContext dc, Layout l)
        {
            if (!l.ShowSlider || l.SliderRect.IsEmpty) return;
            var r = l.SliderRect;

            var track = new SolidColorBrush(Color.FromArgb(8, 0, 0, 0));
            track.Freeze();
            dc.DrawRoundedRectangle(track, null, r, 4, 4);

            // 缩略柱
            double band = r.Width / Math.Max(1e-6, _cats.Count);
            double maxV = 0;
            for (int i = 0; i < _cats.Count; i++) maxV = Math.Max(maxV, CategoryTotal(i));
            if (maxV <= 0) maxV = 1;

            for (int i = 0; i < _cats.Count; i++)
            {
                double h = CategoryTotal(i) / maxV * (r.Height - 10);
                if (h < 0.5) continue;
                double x = r.Left + (i + 0.5) * band;
                dc.DrawRectangle(WithOpacity(AccentBrush ?? Brushes.SteelBlue, 0.25), null,
                    new Rect(x - Math.Max(1, band * 0.3) / 2, r.Bottom - 5 - h, Math.Max(1, band * 0.3), h));
            }

            double x1 = r.Left + _winStart / Math.Max(1, _cats.Count) * r.Width;
            double x2 = r.Left + (_winStart + _winSize) / Math.Max(1, _cats.Count) * r.Width;
            var winRect = new Rect(x1, r.Top, Math.Max(8, x2 - x1), r.Height);
            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(26, 91, 143, 249)),
                new Pen(WithOpacity(AccentBrush ?? Brushes.SteelBlue, 0.35), 1), winRect);

            foreach (double hx in new[] { winRect.Left, winRect.Right })
            {
                double hh = Math.Min(r.Height, 26);
                var hr = new Rect(hx - 6, r.Top + (r.Height - hh) / 2, 12, hh);
                dc.DrawRoundedRectangle(Brushes.White, new Pen(WithOpacity(AccentBrush ?? Brushes.SteelBlue, 0.45), 1), hr, 3, 3);
            }
        }

        private void DrawScrollbar(DrawingContext dc, Layout l)
        {
            if (!l.ShowScrollbar || l.ScrollRect.IsEmpty) return;
            var r = l.ScrollRect;
            dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(14, 0, 0, 0)), null, r, 4, 4);

            double total = Math.Max(1, _cats.Count);
            double thumbW = Math.Max(24, r.Width * _winSize / total);
            double maxStart = Math.Max(0, total - _winSize);
            double tx = r.Left + (maxStart <= 0 ? 0 : _winStart / maxStart * (r.Width - thumbW));

            dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(90, 0, 0, 0)), null,
                new Rect(tx, r.Top, thumbW, r.Height), 4, 4);
        }

        private void DrawTooltip(DrawingContext dc, Layout l)
        {
            if (!ShowTooltip || !_tipVisible || _tipRows.Count == 0) return;

            var bg = TooltipBackground ?? Brushes.White;
            var border = TooltipBorderBrush ?? Brushes.Gainsboro;
            var rect = new Rect(_tipPos.X, _tipPos.Y, _tipW, _tipH);

            var shadow = new SolidColorBrush(Color.FromArgb(16, 0, 0, 0));
            dc.DrawRoundedRectangle(shadow, null, new Rect(rect.X, rect.Y + 3, rect.Width, rect.Height), 8, 8);

            var pen = new Pen(border, 1);
            if (pen.CanFreeze) pen.Freeze();
            dc.DrawRoundedRectangle(bg, pen, rect, 8, 8);

            var titleFt = Text(_tipTitle, 12, TextBrush ?? Brushes.Black, true);
            dc.DrawText(titleFt, new Point(rect.X + 12, rect.Y + 8));

            double rowY = rect.Y + 8 + 18;
            foreach (var (brush, name, value) in _tipRows)
            {
                dc.DrawEllipse(brush, null, new Point(rect.X + 16, rowY + 10), 4, 4);
                var nameFt = Text(name, 12, SecondaryTextBrush ?? Brushes.Gray, false);
                dc.DrawText(nameFt, new Point(rect.X + 28, rowY + 10 - nameFt.Height / 2));
                var valFt = Text(value, 12, TextBrush ?? Brushes.Black, true);
                dc.DrawText(valFt, new Point(rect.Right - 12 - valFt.Width, rowY + 10 - valFt.Height / 2));
                rowY += 20;
            }
        }

        // ============ 交互 ============

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            var p = e.GetPosition(this);

            if (_dragMode > 0 && _layout.ShowSlider)
            {
                DragSlider(p);
                return;
            }
            if (_dragScroll && _layout.ShowScrollbar)
            {
                DragScrollbar(p);
                return;
            }

            int idx = HitCategory(p);
            if (idx != _hover) _hover = idx;

            if (idx >= 0)
            {
                BuildTooltip(idx);
                PlaceTooltip(p);
                _tipVisible = true;
            }
            else _tipVisible = false;

            InvalidateVisual();
        }

        private bool _dragScroll;
        private double _scrollGrab;

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = -1;
            _tipVisible = false;
            InvalidateVisual();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            var p = e.GetPosition(this);

            if (_layout.ShowSlider && !_layout.SliderRect.IsEmpty && _layout.SliderRect.Contains(p))
            {
                double rel = (p.X - _layout.SliderRect.Left) / Math.Max(1, _layout.SliderRect.Width) * _cats.Count;
                double leftEdge = _winStart, rightEdge = _winStart + _winSize;
                _dragMode = Math.Abs(rel - leftEdge) < _winSize * 0.12 ? 1
                    : Math.Abs(rel - rightEdge) < _winSize * 0.12 ? 2 : 3;
                _dragAnchor = rel;
                _dragOffset = _dragMode == 3 ? rel - _winStart : 0;
                _winAtDrag = _winStart;
                _sizeAtDrag = _winSize;
                CaptureMouse();
                return;
            }

            if (_layout.ShowScrollbar && !_layout.ScrollRect.IsEmpty && _layout.ScrollRect.Contains(p))
            {
                _dragScroll = true;
                double total = Math.Max(1, _cats.Count);
                double thumbW = Math.Max(24, _layout.ScrollRect.Width * _winSize / total);
                double maxStart = Math.Max(0, total - _winSize);
                double tx = _layout.ScrollRect.Left + (maxStart <= 0 ? 0 : _winStart / maxStart * (_layout.ScrollRect.Width - thumbW));
                _scrollGrab = p.X >= tx && p.X <= tx + thumbW ? p.X - tx : thumbW / 2;
                CaptureMouse();
                return;
            }
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (_dragMode > 0 || _dragScroll)
            {
                _dragMode = 0;
                _dragScroll = false;
                ReleaseMouseCapture();
                return;
            }

            if (!_layout.Plot.Contains(e.GetPosition(this))) return;

            int idx = HitCategory(e.GetPosition(this));
            if (idx < 0 || idx >= _cats.Count) return;

            _selected = idx;

            var points = new List<ChartDataPoint>();
            object? item = null;
            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                if (!s.Points.TryGetValue(idx, out var pt)) continue;
                points.Add(new ChartDataPoint(s.Name, pt.Value, pt.Item));
                item ??= pt.Item;
            }
            if (points.Count == 0) return;

            RaiseEvent(new ChartClickEventArgs(ElementClickEvent, this, idx, _cats[idx], points, item, e.GetPosition(this)));
            InvalidateVisual();
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!ShowScrollbar) return;
            double step = Math.Max(0.5, _winSize * 0.2);
            _winStart = Math.Max(0, Math.Min(_cats.Count - _winSize, _winStart - Math.Sign(e.Delta) * step));
            e.Handled = true;
            InvalidateVisual();
        }

        private void DragSlider(Point p)
        {
            var r = _layout.SliderRect;
            if (r.Width <= 0 || _cats.Count == 0) return;
            double rel = (p.X - r.Left) / r.Width * _cats.Count;
            double minSize = 1;

            if (_dragMode == 3)
            {
                _winStart = Math.Max(0, Math.Min(_cats.Count - _winSize, rel - _dragOffset));
            }
            else if (_dragMode == 1)
            {
                double newStart = Math.Max(0, Math.Min(_winAtDrag + _sizeAtDrag - minSize, rel));
                _winSize = _winAtDrag + _sizeAtDrag - newStart;
                _winStart = newStart;
            }
            else if (_dragMode == 2)
            {
                double newEnd = Math.Min(_cats.Count, Math.Max(_winStart + minSize, rel));
                _winSize = newEnd - _winStart;
            }
            InvalidateVisual();
        }

        private void DragScrollbar(Point p)
        {
            var r = _layout.ScrollRect;
            double total = Math.Max(1, _cats.Count);
            double thumbW = Math.Max(24, r.Width * _winSize / total);
            double maxStart = Math.Max(0, total - _winSize);
            if (maxStart <= 0 || r.Width <= thumbW) return;
            double tx = p.X - _scrollGrab;
            double t = (tx - r.Left) / (r.Width - thumbW);
            _winStart = Math.Max(0, Math.Min(maxStart, t * maxStart));
            InvalidateVisual();
        }

        private int HitCategory(Point p)
        {
            if (_layout.Plot.IsEmpty) return -1;
            if (p.Y < _layout.Plot.Top - 4 || p.Y > _layout.Plot.Bottom + 4) return -1;
            if (p.X < _layout.Plot.Left || p.X > _layout.Plot.Right) return -1;
            double band = BandWidth(_layout.Plot);
            if (band <= 0) return -1;
            int idx = (int)Math.Floor((p.X - _layout.Plot.Left) / band + _winStart);
            return idx >= 0 && idx < _cats.Count ? idx : -1;
        }

        private void BuildTooltip(int idx)
        {
            _tipRows.Clear();
            _tipTitle = _cats[idx];
            if (!string.IsNullOrEmpty(TooltipTemplate))
            {
                // 自定义提示：按占位符替换
                double gtotal = Math.Max(1e-9, CategoryTotal(idx));
                foreach (var s in _series)
                {
                    if (!s.Visible) continue;
                    if (!s.Points.TryGetValue(idx, out var tp)) continue;
                    string ttext = TooltipTemplate
                        .Replace("{name}", s.Name)
                        .Replace("{value}", FormatLabel(tp.Value))
                        .Replace("{category}", _cats[idx])
                        .Replace("{percent}", (tp.Value / gtotal * 100).ToString("0.#") + "%");
                    _tipRows.Add((s.Brush, s.Name, ttext));
                }
                MeasureTooltip();
                return;
            }
            foreach (var s in _series)
            {
                if (!s.Visible) continue;
                if (!s.Points.TryGetValue(idx, out var p)) continue;
                string text = FormatLabel(p.Value);
                if (!double.IsNaN(p.Value1)) text = FormatLabel(p.Value1) + " ~ " + text;
                _tipRows.Add((s.Brush, s.Name, text));
            }
            if (Stack && _tipRows.Count > 1)
                _tipTitle = _cats[idx] + " · 合计 " + FormatLabel(CategoryTotal(idx));

            MeasureTooltip();
        }

        private void MeasureTooltip()
        {
            double titleW = MeasureText(_tipTitle, 12, true).Width;
            double nameW = 0, valW = 0;
            foreach (var (_, name, value) in _tipRows)
            {
                nameW = Math.Max(nameW, MeasureText(name, 12, false).Width);
                valW = Math.Max(valW, MeasureText(value, 12, true).Width);
            }
            double raw = Math.Max(12 + 8 + 8 + nameW + 16 + valW + 12, titleW + 24);
            _tipW = Math.Max(120, Math.Ceiling(raw / 8.0) * 8);
            _tipH = 8 + 18 + _tipRows.Count * 20 + 6;
        }

        private void PlaceTooltip(Point p)
        {
            const double gap = 14, pad = 6;
            double x = p.X + gap;
            if (x + _tipW > ActualWidth - pad) x = p.X - gap - _tipW;
            if (x < pad) x = pad;

            double y = p.Y - _tipH - 12;
            if (y < pad) y = p.Y + 16;
            if (y + _tipH > ActualHeight - pad) y = Math.Max(pad, ActualHeight - pad - _tipH);

            _tipPos = new Point(x, y);
        }

        // ============ 动画 ============

        private void StartReveal()
        {
            if (!Animate)
            {
                _grow = 1;
                return;
            }
            _grow = 0;
            _animStart = DateTime.UtcNow;
            _timer ??= new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(16) };
            _timer.Tick -= OnTick;
            _timer.Tick += OnTick;
            if (!_timer.IsEnabled) _timer.Start();
        }

        private void OnTick(object? sender, EventArgs e)
        {
            double ms = (DateTime.UtcNow - _animStart).TotalMilliseconds;
            double t = Math.Min(1, ms / Math.Max(120, AnimationDuration));
            _grow = 1 - Math.Pow(1 - t, 3);   // ease-out cubic
            if (t >= 1)
            {
                _grow = 1;
                _timer?.Stop();
            }
            InvalidateVisual();
        }

        // ============ 通用工具 ============

        private FormattedText Text(string text, double size, Brush brush, bool bold)
        {
            double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            return new FormattedText(
                text ?? string.Empty,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal,
                    bold ? FontWeights.SemiBold : FontWeights.Normal, FontStretches.Normal),
                size, brush, dpi);
        }

        private FormattedText MeasureText(string text, double size, bool bold) => Text(text, size, Brushes.Gray, bold);

        private string FormatY(double v)
        {
            if (!string.IsNullOrEmpty(YLabelFormat))
            {
                try { return string.Format(CultureInfo.CurrentCulture, YLabelFormat, v); }
                catch (FormatException) { }
            }
            if (Math.Abs(v) >= 10000) return (v / 1000).ToString("0.#", CultureInfo.CurrentCulture) + "k";
            return v.ToString("#,0.##", CultureInfo.CurrentCulture);
        }

        private string FormatLabel(double v)
        {
            if (Percent) return v.ToString("0.#", CultureInfo.CurrentCulture) + "%";
            if (!string.IsNullOrEmpty(LabelFormat))
            {
                try { return string.Format(CultureInfo.CurrentCulture, LabelFormat, v); }
                catch (FormatException) { }
            }
            return v.ToString("#,0.##", CultureInfo.CurrentCulture);
        }

        private static double NiceStep(double raw)
        {
            if (raw <= 0 || double.IsNaN(raw) || double.IsInfinity(raw)) return 1;
            double exp = Math.Floor(Math.Log10(raw));
            double f = raw / Math.Pow(10, exp);
            double nice = f <= 1 ? 1 : f <= 2 ? 2 : f <= 5 ? 5 : 10;
            return nice * Math.Pow(10, exp);
        }

        private static object? GetField(object item, string field)
        {
            if (string.IsNullOrEmpty(field)) return null;
            if (item is IDictionary<string, object?> dict) return dict.TryGetValue(field, out var dv) ? dv : null;
            if (item is IDictionary raw) return raw.Contains(field) ? raw[field] : null;

            var prop = item.GetType().GetProperty(field,
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.IgnoreCase);
            if (prop != null) return prop.GetValue(item);

            var fld = item.GetType().GetField(field,
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.IgnoreCase);
            return fld?.GetValue(item);
        }

        private static double ToDouble(object? value)
        {
            if (value == null) return double.NaN;
            if (value is double d) return d;
            if (value is DateTime dt) return dt.ToOADate();
            try { return Convert.ToDouble(value, CultureInfo.InvariantCulture); }
            catch { return double.NaN; }
        }

        private static Brush? ToBrush(object? value) => value switch
        {
            Brush b => b,
            Color c => new SolidColorBrush(c),
            string s => TryBrush(s),
            _ => null
        };

        private static Brush? TryBrush(string text)
        {
            try
            {
                if (ColorConverter.ConvertFromString(text) is Color c)
                {
                    var b = new SolidColorBrush(c);
                    b.Freeze();
                    return b;
                }
            }
            catch (FormatException) { }
            return null;
        }

        // ============ 图片（图例 / 轴标签）============

        private readonly Dictionary<string, ImageSource?> _imgCache = new(StringComparer.Ordinal);

        private ImageSource? ResolveSeriesImage(string name)
        {
            if (SeriesImages == null) return null;
            return ResolveImage(SeriesImages.Contains(name) ? SeriesImages[name] : null);
        }

        private ImageSource? ResolveCategoryIcon(int index)
        {
            if (!string.IsNullOrWhiteSpace(AxisIconField) && index >= 0 && index < _items.Count)
            {
                var fromData = ResolveImage(GetField(_items[index], AxisIconField));
                if (fromData != null) return fromData;
            }
            if (AxisIcons != null && index >= 0 && index < _cats.Count)
            {
                var label = _cats[index];
                if (AxisIcons.Contains(label)) return ResolveImage(AxisIcons[label]);
            }
            return null;
        }

        private ImageSource? ResolveImage(object? value)
        {
            if (value is ImageSource src) return src;
            if (value is not string text || string.IsNullOrWhiteSpace(text)) return null;
            if (_imgCache.TryGetValue(text, out var cached)) return cached;

            ImageSource? img = null;
            try
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                bmp.UriSource = text.Contains("://") || text.StartsWith("pack:", StringComparison.OrdinalIgnoreCase)
                    ? new Uri(text)
                    : new Uri(text, UriKind.RelativeOrAbsolute);
                bmp.EndInit();
                bmp.Freeze();
                img = bmp;
            }
            catch (Exception)
            {
                img = null;   // 找不到图就退回色块/纯文字，不抛给上层
            }

            _imgCache[text] = img;
            return img;
        }

        /// <summary>把颜色向白（amount&gt;0）或黑（amount&lt;0）混合，用于立体柱的顶面与侧面。</summary>
        private static Brush Adjust(Brush brush, double amount)
        {
            if (brush is not SolidColorBrush scb) return brush;
            var c = scb.Color;
            byte Mix(byte v) => (byte)Math.Max(0, Math.Min(255,
                amount >= 0 ? v + (255 - v) * amount : v * (1 + amount)));
            var b = new SolidColorBrush(Color.FromArgb(c.A, Mix(c.R), Mix(c.G), Mix(c.B)));
            b.Freeze();
            return b;
        }

        private static Brush WithOpacity(Brush brush, double opacity)
        {
            if (brush is SolidColorBrush scb)
            {
                var b = new SolidColorBrush(Color.FromArgb((byte)Math.Round(255 * Math.Max(0, Math.Min(1, opacity))), scb.Color.R, scb.Color.G, scb.Color.B));
                b.Freeze();
                return b;
            }
            return brush;
        }
    }
}
