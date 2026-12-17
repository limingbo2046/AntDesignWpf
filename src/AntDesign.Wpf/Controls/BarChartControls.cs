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
    /// <summary>
    /// 条形图。对标 Ant Design Charts 的 Bar：与 Column 配置一致，只是做了坐标转置——
    /// 类别在纵轴、数值在横轴。支持单系列 / 分组 / 堆叠 / 百分比堆叠、区间条（Y1Field）、
    /// 背景条、按类别着色、空心条、数值标签、转化率、倒影（ReverseX）、纵向滚动、
    /// 图例筛选、悬停提示、点击取值、导出，全部自绘。
    /// <para>English: WPF implementation of the antd Bar Chart component.</para></summary>
    public sealed class AntBarChart : FrameworkElement
    {
        private static readonly string[] DefaultPalette =
        {
            "#5B8FF9", "#5AD8A6", "#5D7092", "#F6BD16", "#E8684A",
            "#6DC8EC", "#9270CA", "#FF9D4D", "#269A99", "#FF99C3"
        };

        // ============ 依赖属性 ============

        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntBarChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));

        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, OnVisual);

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnDataChanged);
        public static readonly DependencyProperty XFieldProperty = Reg("XField", "x", OnDataChanged);
        public static readonly DependencyProperty YFieldProperty = Reg("YField", "y", OnDataChanged);
        public static readonly DependencyProperty Y1FieldProperty = Reg("Y1Field", string.Empty, OnDataChanged);
        public static readonly DependencyProperty SeriesFieldProperty = Reg("SeriesField", string.Empty, OnDataChanged);
        public static readonly DependencyProperty SeriesNameProperty = Reg("SeriesName", string.Empty, OnDataChanged);
        public static readonly DependencyProperty ColorFieldProperty = Reg("ColorField", string.Empty, OnDataChanged);

        public static readonly DependencyProperty StackProperty = Reg("Stack", false, OnDataChanged);
        public static readonly DependencyProperty PercentProperty = Reg("Percent", false, OnVisual);
        public static readonly DependencyProperty GroupPaddingProperty = RegV("GroupPadding", 0.1d);
        public static readonly DependencyProperty BarHeightRatioProperty = RegV("BarHeightRatio", 0.6d);
        public static readonly DependencyProperty MaxBarHeightProperty = RegV("MaxBarHeight", double.NaN);
        public static readonly DependencyProperty CornerRadiusProperty = RegV("CornerRadius", 2d);
        public static readonly DependencyProperty SortDescendingProperty = Reg("SortDescending", false, OnDataChanged);

        public static readonly DependencyProperty HollowProperty = RegV("Hollow", false);
        public static readonly DependencyProperty HollowStrokeWidthProperty = RegV("HollowStrokeWidth", 2d);

        public static readonly DependencyProperty ShowBackgroundProperty = RegV("ShowBackground", false);
        public static readonly DependencyProperty BackgroundFillProperty = RegV<Brush?>("BackgroundFill", null);
        public static readonly DependencyProperty BackgroundValueProperty = RegV("BackgroundValue", double.NaN);
        public static readonly DependencyProperty BackgroundLabelFormatProperty = RegV("BackgroundLabelFormat", string.Empty);

        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", false);
        public static readonly DependencyProperty LabelFormatProperty = RegV("LabelFormat", string.Empty);
        public static readonly DependencyProperty LabelFontSizeProperty = RegV("LabelFontSize", 11d);
        public static readonly DependencyProperty LabelBrushProperty = RegV<Brush?>("LabelBrush", null);

        public static readonly DependencyProperty ConversionTagProperty = RegV("ConversionTag", false);
        public static readonly DependencyProperty ConversionFormatProperty = RegV("ConversionFormat", "{0:0.0}%");

        public static readonly DependencyProperty ReverseXProperty = RegV("ReverseX", false);
        public static readonly DependencyProperty RotateCategoryLabelsProperty = RegV("RotateCategoryLabels", false);

        public static readonly DependencyProperty XMinProperty = RegV("XMin", double.NaN);
        public static readonly DependencyProperty XMaxProperty = RegV("XMax", double.NaN);
        public static readonly DependencyProperty XLabelFormatProperty = RegV("XLabelFormat", string.Empty);
        public static readonly DependencyProperty ShowGridProperty = RegV("ShowGrid", true);
        public static readonly DependencyProperty XAxisTitleProperty = RegV("XAxisTitle", string.Empty);
        public static readonly DependencyProperty RightPaddingProperty = RegV("RightPadding", 0d);

        public static readonly DependencyProperty ShowScrollbarProperty = Reg("ShowScrollbar", false, OnDataChanged);
        public static readonly DependencyProperty VisibleCountProperty = Reg("VisibleCount", double.NaN, OnDataChanged);

        public static readonly DependencyProperty ShowLegendProperty = RegV("ShowLegend", true);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty SubtitleProperty = RegV("Subtitle", string.Empty);
        public static readonly DependencyProperty ShowTooltipProperty = RegV("ShowTooltip", true);

        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty BarFillProperty = RegV<Brush?>("BarFill", null);

        public static readonly DependencyProperty AnimateProperty = RegV("Animate", true);
        public static readonly DependencyProperty AnimationDurationProperty = RegV("AnimationDuration", 600);

        public static readonly DependencyProperty ChartMarginProperty = RegV("ChartMargin", 16d);
        public static readonly DependencyProperty ChartBackgroundProperty = RegV<Brush?>("ChartBackground", null);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty GridBrushProperty = RegV<Brush?>("GridBrush", null);
        public static readonly DependencyProperty AxisBrushProperty = RegV<Brush?>("AxisBrush", null);
        public static readonly DependencyProperty TooltipBackgroundProperty = RegV<Brush?>("TooltipBackground", null);
        public static readonly DependencyProperty TooltipBorderBrushProperty = RegV<Brush?>("TooltipBorderBrush", null);
        public static readonly DependencyProperty AccentBrushProperty = RegV<Brush?>("AccentBrush", null);

        private static void OnDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntBarChart)d).Rebuild();
        private static void OnVisual(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntBarChart)d).InvalidateVisual();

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
        /// <summary>按类别着色（无 SeriesField 时每根条各取一色；值若是颜色字符串则作为常量色），对应 Web 端 colorField。</summary>
        public string ColorField { get => (string)GetValue(ColorFieldProperty); set => SetValue(ColorFieldProperty, value); }
        /// <summary>获取或设置 Stack。<para>English: Gets or sets the Stack value.</para></summary>

        public bool Stack { get => (bool)GetValue(StackProperty); set => SetValue(StackProperty, value); }
        /// <summary>百分比。<para>English: Gets or sets the Percent value.</para></summary>
        public bool Percent { get => (bool)GetValue(PercentProperty); set => SetValue(PercentProperty, value); }
        /// <summary>获取或设置 GroupPadding。<para>English: Gets or sets the GroupPadding value.</para></summary>
        public double GroupPadding { get => (double)GetValue(GroupPaddingProperty); set => SetValue(GroupPaddingProperty, value); }
        /// <summary>获取或设置 BarHeightRatio。<para>English: Gets or sets the BarHeightRatio value.</para></summary>
        public double BarHeightRatio { get => (double)GetValue(BarHeightRatioProperty); set => SetValue(BarHeightRatioProperty, value); }
        /// <summary>获取或设置 MaxBarHeight。<para>English: Gets or sets the MaxBarHeight value.</para></summary>
        public double MaxBarHeight { get => (double)GetValue(MaxBarHeightProperty); set => SetValue(MaxBarHeightProperty, value); }
        /// <summary>圆角。<para>English: Gets or sets the CornerRadius value.</para></summary>
        public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
        /// <summary>按数值从大到小排列类别（对应 Web 端 sort.reverse）。</summary>
        public bool SortDescending { get => (bool)GetValue(SortDescendingProperty); set => SetValue(SortDescendingProperty, value); }

        /// <summary>只描边不填充，对应 shapeField: 'hollow'。</summary>
        public bool Hollow { get => (bool)GetValue(HollowProperty); set => SetValue(HollowProperty, value); }
        /// <summary>获取或设置 HollowStrokeWidth。<para>English: Gets or sets the HollowStrokeWidth value.</para></summary>
        public double HollowStrokeWidth { get => (double)GetValue(HollowStrokeWidthProperty); set => SetValue(HollowStrokeWidthProperty, value); }
        /// <summary>获取或设置 ShowBackground。<para>English: Gets or sets the ShowBackground value.</para></summary>

        public bool ShowBackground { get => (bool)GetValue(ShowBackgroundProperty); set => SetValue(ShowBackgroundProperty, value); }
        /// <summary>获取或设置 BackgroundFill。<para>English: Gets or sets the BackgroundFill value.</para></summary>
        public Brush? BackgroundFill { get => (Brush?)GetValue(BackgroundFillProperty); set => SetValue(BackgroundFillProperty, value); }
        /// <summary>获取或设置 BackgroundValue。<para>English: Gets or sets the BackgroundValue value.</para></summary>
        public double BackgroundValue { get => (double)GetValue(BackgroundValueProperty); set => SetValue(BackgroundValueProperty, value); }
        /// <summary>背景条右侧文字，{0}=背景值，{1}=实际值占背景的百分比（0~100）。</summary>
        public string BackgroundLabelFormat { get => (string)GetValue(BackgroundLabelFormatProperty); set => SetValue(BackgroundLabelFormatProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>

        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 LabelFormat。<para>English: Gets or sets the LabelFormat value.</para></summary>
        public string LabelFormat { get => (string)GetValue(LabelFormatProperty); set => SetValue(LabelFormatProperty, value); }
        /// <summary>获取或设置 LabelFontSize。<para>English: Gets or sets the LabelFontSize value.</para></summary>
        public double LabelFontSize { get => (double)GetValue(LabelFontSizeProperty); set => SetValue(LabelFontSizeProperty, value); }
        /// <summary>标签色。<para>English: Gets or sets the LabelBrush value.</para></summary>
        public Brush? LabelBrush { get => (Brush?)GetValue(LabelBrushProperty); set => SetValue(LabelBrushProperty, value); }
        /// <summary>获取或设置 ConversionTag。<para>English: Gets or sets the ConversionTag value.</para></summary>

        public bool ConversionTag { get => (bool)GetValue(ConversionTagProperty); set => SetValue(ConversionTagProperty, value); }
        /// <summary>获取或设置 ConversionFormat。<para>English: Gets or sets the ConversionFormat value.</para></summary>
        public string ConversionFormat { get => (string)GetValue(ConversionFormatProperty); set => SetValue(ConversionFormatProperty, value); }

        /// <summary>数值轴反向（0 在右、向左增长），类别标签移到右侧，对应 axis.x.position: 'right' 的倒影效果。</summary>
        public bool ReverseX { get => (bool)GetValue(ReverseXProperty); set => SetValue(ReverseXProperty, value); }
        /// <summary>类别标签旋转 90°（类别很多时用）。</summary>
        public bool RotateCategoryLabels { get => (bool)GetValue(RotateCategoryLabelsProperty); set => SetValue(RotateCategoryLabelsProperty, value); }
        /// <summary>获取或设置 XMin。<para>English: Gets or sets the XMin value.</para></summary>

        public double XMin { get => (double)GetValue(XMinProperty); set => SetValue(XMinProperty, value); }
        /// <summary>获取或设置 XMax。<para>English: Gets or sets the XMax value.</para></summary>
        public double XMax { get => (double)GetValue(XMaxProperty); set => SetValue(XMaxProperty, value); }
        /// <summary>获取或设置 XLabelFormat。<para>English: Gets or sets the XLabelFormat value.</para></summary>
        public string XLabelFormat { get => (string)GetValue(XLabelFormatProperty); set => SetValue(XLabelFormatProperty, value); }
        /// <summary>获取或设置 ShowGrid。<para>English: Gets or sets the ShowGrid value.</para></summary>
        public bool ShowGrid { get => (bool)GetValue(ShowGridProperty); set => SetValue(ShowGridProperty, value); }
        /// <summary>获取或设置 XAxisTitle。<para>English: Gets or sets the XAxisTitle value.</para></summary>
        public string XAxisTitle { get => (string)GetValue(XAxisTitleProperty); set => SetValue(XAxisTitleProperty, value); }
        /// <summary>绘图区右侧额外留白（给背景条文字、外部标签用）。</summary>
        public double RightPadding { get => (double)GetValue(RightPaddingProperty); set => SetValue(RightPaddingProperty, value); }
        /// <summary>获取或设置 ShowScrollbar。<para>English: Gets or sets the ShowScrollbar value.</para></summary>

        public bool ShowScrollbar { get => (bool)GetValue(ShowScrollbarProperty); set => SetValue(ShowScrollbarProperty, value); }
        /// <summary>获取或设置 VisibleCount。<para>English: Gets or sets the VisibleCount value.</para></summary>
        public double VisibleCount { get => (double)GetValue(VisibleCountProperty); set => SetValue(VisibleCountProperty, value); }
        /// <summary>获取或设置 ShowLegend。<para>English: Gets or sets the ShowLegend value.</para></summary>

        public bool ShowLegend { get => (bool)GetValue(ShowLegendProperty); set => SetValue(ShowLegendProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>副标题。<para>English: Gets or sets the Subtitle value.</para></summary>
        public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
        /// <summary>获取或设置 ShowTooltip。<para>English: Gets or sets the ShowTooltip value.</para></summary>
        public bool ShowTooltip { get => (bool)GetValue(ShowTooltipProperty); set => SetValue(ShowTooltipProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>

        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>获取或设置 BarFill。<para>English: Gets or sets the BarFill value.</para></summary>
        public Brush? BarFill { get => (Brush?)GetValue(BarFillProperty); set => SetValue(BarFillProperty, value); }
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

        /// <summary>点击某个类别（它的一组条）时触发，Points 为该类别下所有系列的取值。</summary>
        public event EventHandler<ChartClickEventArgs> ElementClick
        {
            add => AddHandler(ElementClickEvent, value);
            remove => RemoveHandler(ElementClickEvent, value);
        }

        public static readonly RoutedEvent ElementClickEvent = EventManager.RegisterRoutedEvent(
            "ElementClick", RoutingStrategy.Bubble,
            typeof(EventHandler<ChartClickEventArgs>), typeof(AntBarChart));

        // ============ 内部状态 ============

        private sealed class BarSeries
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
            public bool ShowScrollbar;
            public Rect ScrollRect;
        }

        private readonly List<string> _cats = new();
        private readonly List<BarSeries> _series = new();
        private readonly List<object> _items = new();
        private readonly List<Brush> _catBrushes = new();      // ColorField 时每个类别的颜色
        private readonly HashSet<int> _hiddenCats = new();
        private Layout _layout;
        private double _xMin, _xMax;
        private List<double> _xTicks = new();
        private bool _empty = true;
        private bool _colorByCategory;

        // 动画
        private double _grow = 1;
        private DispatcherTimer? _timer;
        private DateTime _animStart;

        // 纵向窗口（类别单位）
        private double _winStart;
        private double _winSize = 1;
        private bool _scrollDrag;
        private double _scrollGrabOffset;

        // 悬停 / 点击
        private int _hover = -1;
        private int _selected = -1;
        private readonly List<(Brush Brush, string Name, string Value)> _tipRows = new();
        private string _tipTitle = string.Empty;
        private Point _tipPos;
        private bool _tipVisible;
        private double _tipW = 140, _tipH = 60;
        private double _labelW;   // 本帧类别标签列宽，供标签裁剪复用
        private readonly List<(int Kind, int Index, Rect Rect)> _legendHits = new();   // Kind: 0 系列, 1 类别

        public AntBarChart()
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

        /// <summary>当前窗口显示的类别区间（类别序号）。</summary>
        public (double Start, double End) ViewRange => (_winStart, _winStart + _winSize);

        /// <summary>把窗口移到某个类别开始处。</summary>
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
            _catBrushes.Clear();
            _hiddenCats.Clear();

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

            var palette = ResolvePalette();
            bool hasSeries = !string.IsNullOrWhiteSpace(SeriesField);
            _colorByCategory = !hasSeries && !string.IsNullOrWhiteSpace(ColorField);

            // 类别按出现顺序
            var catIndex = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var r in rows)
            {
                string label = FormatCatValue(GetField(r, XField));
                if (catIndex.ContainsKey(label)) continue;
                catIndex[label] = _cats.Count;
                _cats.Add(label);
                _items.Add(r);
            }

            if (!hasSeries)
            {
                string name = string.IsNullOrEmpty(SeriesName) ? (string.IsNullOrEmpty(YField) ? "值" : YField) : SeriesName;
                var s = new BarSeries { Name = name, Brush = BarFill ?? palette[0] };
                foreach (var r in rows)
                {
                    string label = FormatCatValue(GetField(r, XField));
                    if (!catIndex.TryGetValue(label, out int idx)) continue;
                    s.Points[idx] = (ToDouble(GetField(r, YField)), ReadY1(r), r);
                }
                _series.Add(s);

                if (_colorByCategory)
                {
                    // colorField 的值是颜色字符串就当常量色，否则按类别取调色板
                    int pi = 0;
                    for (int i = 0; i < _cats.Count; i++)
                    {
                        var raw = GetField(_items[i], ColorField);
                        _catBrushes.Add(ToBrush(raw) ?? palette[pi++ % palette.Count]);
                    }
                }
            }
            else
            {
                var map = new Dictionary<string, BarSeries>(StringComparer.Ordinal);
                int pi = 0;
                foreach (var r in rows)
                {
                    string name = Convert.ToString(GetField(r, SeriesField), CultureInfo.CurrentCulture) ?? "系列";
                    if (!map.TryGetValue(name, out var s))
                    {
                        s = new BarSeries { Name = name, Brush = BarFill ?? palette[pi++ % palette.Count] };
                        map[name] = s;
                        _series.Add(s);
                    }
                    string label = FormatCatValue(GetField(r, XField));
                    if (!catIndex.TryGetValue(label, out int idx)) continue;
                    s.Points[idx] = (ToDouble(GetField(r, YField)), ReadY1(r), r);
                }
            }

            // 排序（按总量降序，大的排最上面）
            if (SortDescending)
            {
                var order = Enumerable.Range(0, _cats.Count)
                    .OrderByDescending(i => CategoryTotal(i))
                    .ThenBy(i => i)
                    .ToList();
                var newCats = order.Select(i => _cats[i]).ToList();
                var newItems = order.Select(i => _items[i]).ToList();
                var remap = new int[_cats.Count];
                for (int n = 0; n < order.Count; n++) remap[order[n]] = n;
                var newBrushes = _colorByCategory ? order.Select(i => _catBrushes[i]).ToList() : null;
                foreach (var s in _series)
                {
                    var pts = s.Points.ToDictionary(kv => remap[kv.Key], kv => kv.Value);
                    s.Points.Clear();
                    foreach (var kv in pts) s.Points[kv.Key] = kv.Value;
                }
                _cats.Clear(); _cats.AddRange(newCats);
                _items.Clear(); _items.AddRange(newItems);
                if (newBrushes != null) { _catBrushes.Clear(); _catBrushes.AddRange(newBrushes); }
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
            if (!ShowScrollbar) return n;
            double want = VisibleCount;
            if (double.IsNaN(want) || want <= 0) want = Math.Min(n, 12);
            return Math.Min(n, Math.Max(1, Math.Floor(want)));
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

        private double CategoryTotal(int idx)
        {
            double total = 0;
            foreach (var s in _series)
                if (s.Points.TryGetValue(idx, out var p) && !double.IsNaN(p.Value))
                    total += double.IsNaN(p.Value1) ? Math.Abs(p.Value) : Math.Abs(p.Value - p.Value1);
            return total;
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

            if (ShowLegend && (_series.Count > 1 || _colorByCategory))
            {
                double legendH = LegendHeight(layout.Content.Width);
                if (legendH <= 0) legendH = 28;
                // 图例折行后按实际行数让出高度，并给绘图区留最小高度
                legendH = Math.Min(legendH, Math.Max(0, plot.Height - 60));
                plot.Y += legendH;
                plot.Height = Math.Max(1, plot.Height - legendH);
            }

            // 类别标签列宽
            double labelW = 0;
            if (RotateCategoryLabels) labelW = 16;
            else
            {
                int i0 = (int)Math.Floor(_winStart), i1 = Math.Min(_cats.Count, (int)Math.Ceiling(_winStart + _winSize));
                for (int i = i0; i < i1; i++)
                    labelW = Math.Max(labelW, MeasureText(_cats[i], 11, false).Width);
                labelW = Math.Min(labelW, layout.Content.Width * 0.35);
            }
            _labelW = labelW;

            double bottom = 26;
            if (!string.IsNullOrEmpty(XAxisTitle)) bottom += 18;

            layout.ShowScrollbar = ShowScrollbar && _winSize < _cats.Count;
            double scrollW = layout.ShowScrollbar ? 12 : 0;

            plot.Width = Math.Max(1, plot.Width - labelW - 12 - RightPadding - scrollW);
            plot.Height = Math.Max(1, plot.Height - bottom);
            if (ReverseX) plot.X += RightPadding + scrollW;
            else plot.X += labelW + 12;
            layout.Plot = plot;

            if (layout.ShowScrollbar)
            {
                double trackH = plot.Height;
                double thumbH = Math.Max(24, trackH * _winSize / Math.Max(1, _cats.Count));
                double maxY = Math.Max(1, trackH - thumbH);
                double y = plot.Top + (_cats.Count <= 1 ? 0 : _winStart / (_cats.Count - _winSize) * maxY);
                layout.ScrollRect = new Rect(
                    ReverseX ? plot.Left - 10 : plot.Right + 4, y, 6, thumbH);
            }

            return layout;
        }

        private double BandHeight(Rect plot) => plot.Height / Math.Max(1, _winSize);

        private double XPos(double v, Rect plot)
        {
            double span = Math.Max(1e-9, _xMax - _xMin);
            double t = (v - _xMin) / span;
            return ReverseX ? plot.Right - t * plot.Width : plot.Left + t * plot.Width;
        }

        private void ComputeXDomain()
        {
            double max = double.IsNaN(XMax) ? 0 : XMax;
            double min = double.IsNaN(XMin) ? 0 : XMin;
            if (double.IsNaN(XMax))
            {
                if (Stack)
                {
                    // 堆叠时每根条的末端是各类别累加值，轴上限必须按类别合计算，否则条会冲出绘图区
                    for (int i = 0; i < _cats.Count; i++) max = Math.Max(max, CategoryTotal(i));
                }
                else
                {
                    foreach (var s in _series)
                        foreach (var kv in s.Points)
                        {
                            if (!s.Visible) continue;
                            double v = double.IsNaN(kv.Value.Value1) ? kv.Value.Value : Math.Max(kv.Value.Value, kv.Value.Value1);
                            if (v > max) max = v;
                        }
                }
                if (ShowBackground && !double.IsNaN(BackgroundValue) && BackgroundValue > max) max = BackgroundValue;
                if (Percent) max = 100;
                if (max <= 0) max = 1;
            }

            double step = NiceStep(max / 5);
            _xMax = double.IsNaN(XMax) ? Math.Ceiling(max / step) * step : XMax;
            _xMin = min;
            _xTicks = new List<double>();
            for (double t = _xMin; t <= _xMax + step / 2; t += step) _xTicks.Add(t);
        }

        // ============ 绘制 ============

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;

            dc.DrawRectangle(ChartBackground ?? Brushes.Transparent, null, new Rect(0, 0, w, h));
            _legendHits.Clear();

            if (_empty)
            {
                var ft = Text("暂无数据", 13, SecondaryTextBrush ?? Brushes.Gray, false);
                dc.DrawText(ft, new Point(w / 2 - ft.Width / 2, h / 2 - ft.Height / 2));
                return;
            }

            ComputeXDomain();
            var layout = BuildLayout(w, h);
            _layout = layout;
            var plot = layout.Plot;

            DrawTitle(dc, layout);
            DrawLegend(dc, layout);
            DrawGrid(dc, layout);
            DrawBackgroundBars(dc, layout);
            DrawBars(dc, layout);
            DrawLabels(dc, layout);
            DrawConversion(dc, layout);
            DrawCategoryLabels(dc, layout);
            DrawScrollbar(dc, layout);
            DrawTooltip(dc);
        }

        private void DrawTitle(DrawingContext dc, Layout l)
        {
            double x = l.Content.Left, y = l.Content.Top;
            if (!string.IsNullOrEmpty(Title))
            {
                dc.DrawText(Text(Title, 15, TextBrush ?? Brushes.Black, true), new Point(x, y));
                y += 24;
            }
            if (!string.IsNullOrEmpty(Subtitle))
                dc.DrawText(Text(Subtitle, 12, SecondaryTextBrush ?? Brushes.Gray, false), new Point(x, y));
        }

        /// <summary>按可用宽度预估图例折行后的高度（0 表示不画图例）。</summary>
        private double LegendHeight(double width)
        {
            if (!ShowLegend) return 0;
            bool byCat = _series.Count <= 1 && _colorByCategory;
            int n = byCat ? _cats.Count : _series.Count;
            if (n <= 1 && !byCat) return 0;
            double x = 0;
            int rows = 1;
            for (int i = 0; i < n; i++)
            {
                string name = byCat ? _cats[i] : _series[i].Name;
                double itemW = 14 + MeasureText(name, 12, false).Width + 18;
                if (x > 0 && x + itemW > width) { rows++; x = 0; }
                x += itemW;
            }
            return rows * 22 + 6;
        }

        private void DrawLegend(DrawingContext dc, Layout l)
        {
            if (!ShowLegend) return;
            bool byCat = _series.Count <= 1 && _colorByCategory;
            int n = byCat ? _cats.Count : _series.Count;
            if (n <= 1 && !byCat) return;

            double startX = l.Content.Left, x = startX, y = l.Content.Top + (string.IsNullOrEmpty(Title) ? 0 : 26) + (string.IsNullOrEmpty(Subtitle) ? 0 : 18);
            if (y > l.Content.Top) y += 4;
            double maxX = l.Content.Right;

            for (int i = 0; i < n; i++)
            {
                string name = byCat ? _cats[i] : _series[i].Name;
                Brush brush = byCat ? _catBrushes[i] : _series[i].Brush;
                bool visible = byCat ? !_hiddenCats.Contains(i) : _series[i].Visible;
                var ft = Text(name, 12, visible ? (TextBrush ?? Brushes.Black) : (SecondaryTextBrush ?? Brushes.Gray), false);
                if (x > startX && x + 14 + ft.Width > maxX) { x = startX; y += 22; }

                var marker = visible ? brush : WithOpacity(brush, 0.3);
                if (Hollow)
                    dc.DrawRectangle(null, new Pen(marker, 1.5), new Rect(x, y + 4, 10, 10));
                else
                    dc.DrawRectangle(marker, null, new Rect(x, y + 4, 10, 10));
                dc.DrawText(ft, new Point(x + 14, y));

                _legendHits.Add((byCat ? 1 : 0, i, new Rect(x, y - 2, 14 + ft.Width + 4, 20)));
                x += 14 + ft.Width + 18;
            }
        }

        private void DrawGrid(DrawingContext dc, Layout l)
        {
            var plot = l.Plot;
            var pen = new Pen(GridBrush ?? Brushes.LightGray, 1) { DashStyle = new DashStyle(new double[] { 3, 3 }, 0) };
            if (pen.CanFreeze) pen.Freeze();
            foreach (var t in _xTicks)
            {
                double x = XPos(t, plot);
                if (ShowGrid) dc.DrawLine(pen, new Point(x, plot.Top), new Point(x, plot.Bottom));
                var ft = Text(FormatX(t), 11, SecondaryTextBrush ?? Brushes.Gray, false);
                dc.DrawText(ft, new Point(x - ft.Width / 2, plot.Bottom + 8));
            }
            if (!string.IsNullOrEmpty(XAxisTitle))
            {
                var ft = Text(XAxisTitle, 11, SecondaryTextBrush ?? Brushes.Gray, false);
                dc.DrawText(ft, new Point(plot.Left + plot.Width / 2 - ft.Width / 2, plot.Bottom + 24));
            }
        }

        private void DrawBackgroundBars(DrawingContext dc, Layout l)
        {
            if (!ShowBackground) return;
            var plot = l.Plot;
            double band = BandHeight(plot);
            double th = Math.Min(band * Math.Clamp(BarHeightRatio, 0.05, 1), double.IsNaN(MaxBarHeight) ? double.MaxValue : MaxBarHeight);
            double xEnd = XPos(double.IsNaN(BackgroundValue) ? _xMax : BackgroundValue, plot);
            double x0 = ReverseX ? xEnd : plot.Left;
            double x1 = ReverseX ? plot.Right : xEnd;

            int i0 = (int)Math.Floor(_winStart), i1 = Math.Min(_cats.Count, (int)Math.Ceiling(_winStart + _winSize));
            var fill = BackgroundFill ?? TryBrush("#EEEEEE") ?? Brushes.LightGray;
            for (int i = i0; i < i1; i++)
            {
                if (_hiddenCats.Contains(i)) continue;
                double cy = plot.Top + (i + 0.5 - _winStart) * band;
                dc.DrawRectangle(fill, null, new Rect(x0, cy - th / 2, Math.Max(1, x1 - x0), th));

                if (!string.IsNullOrEmpty(BackgroundLabelFormat))
                {
                    double bg = double.IsNaN(BackgroundValue) ? _xMax : BackgroundValue;
                    string text;
                    try
                    {
                        text = string.Format(CultureInfo.CurrentCulture, BackgroundLabelFormat,
                            _series.Count > 0 && _series[0].Points.TryGetValue(i, out var p) ? p.Value : 0,
                            bg > 0 ? Math.Round((_series.Count > 0 && _series[0].Points.TryGetValue(i, out var q) ? q.Value : 0) / bg * 100) : 0);
                    }
                    catch (FormatException) { text = string.Empty; }
                    var ft = Text(text, 12, TextBrush ?? Brushes.Black, false);
                    dc.DrawText(ft, ReverseX
                        ? new Point(x0 - 6 - ft.Width, cy - ft.Height / 2)
                        : new Point(x1 + 6, cy - ft.Height / 2));
                }
            }
        }

        private void DrawBars(DrawingContext dc, Layout l)
        {
            var plot = l.Plot;
            double band = BandHeight(plot);
            int i0 = (int)Math.Floor(_winStart), i1 = Math.Min(_cats.Count, (int)Math.Ceiling(_winStart + _winSize));
            bool highlight = _hover >= 0 || _selected >= 0;

            for (int i = i0; i < i1; i++)
            {
                if (_hiddenCats.Contains(i)) continue;
                double cy = plot.Top + (i + 0.5 - _winStart) * band;
                bool dim = highlight && i != _hover && i != _selected;

                if (Stack)
                {
                    double total = Percent ? CategoryTotal(i) : 0;
                    double cum = 0;
                    foreach (var s in _series)
                    {
                        if (!s.Visible || !s.Points.TryGetValue(i, out var p) || double.IsNaN(p.Value)) continue;
                        double v = p.Value;
                        double value = Percent ? (total > 0 ? v / total * 100 : 0) : v;
                        double xa = XPos(cum * _grow, plot), xb = XPos((cum + value) * _grow, plot);
                        double th = Math.Min(band * Math.Clamp(BarHeightRatio, 0.05, 1), double.IsNaN(MaxBarHeight) ? double.MaxValue : MaxBarHeight);
                        DrawBar(dc, new Rect(Math.Min(xa, xb), cy - th / 2, Math.Max(1, Math.Abs(xb - xa)), th), s.Brush, dim);
                        cum += value;
                    }
                }
                else
                {
                    var present = _series.Where(s => s.Visible && s.Points.ContainsKey(i)).ToList();
                    if (present.Count == 0) continue;
                    int count = present.Count;
                    double gap = band * Math.Max(0, GroupPadding);
                    double bandH = Math.Min(band * Math.Clamp(BarHeightRatio, 0.05, 1), double.IsNaN(MaxBarHeight) ? double.MaxValue : MaxBarHeight);
                    double totalH = Math.Min(bandH, band - gap * (count + 1));
                    double bh = Math.Max(1, (totalH - gap * (count - 1)) / count);
                    double startY = cy - (bh * count + gap * (count - 1)) / 2;

                    for (int k = 0; k < count; k++)
                    {
                        var s = present[k];
                        var p = s.Points[i];
                        if (double.IsNaN(p.Value)) continue;
                        double v0 = double.IsNaN(p.Value1) ? 0 : p.Value1;
                        double v1 = p.Value;
                        double xa = XPos(Math.Min(v0, v1) * _grow, plot), xb = XPos(Math.Max(v0, v1) * _grow, plot);
                        Brush brush = _colorByCategory ? _catBrushes[i] : s.Brush;
                        DrawBar(dc, new Rect(Math.Min(xa, xb), startY + k * (bh + gap), Math.Max(1, Math.Abs(xb - xa)), bh), brush, dim);
                    }
                }
            }
        }

        private void DrawBar(DrawingContext dc, Rect rect, Brush brush, bool dim)
        {
            if (rect.Width < 0.5 || rect.Height < 0.5) return;
            var b = dim ? WithOpacity(brush, 0.35) : brush;
            if (Hollow)
            {
                var pen = new Pen(b, HollowStrokeWidth);
                if (pen.CanFreeze) pen.Freeze();
                dc.DrawRectangle(null, pen, rect);
            }
            else
            {
                dc.DrawRoundedRectangle(b, null, rect, CornerRadius, CornerRadius);
            }
        }

        private void DrawLabels(DrawingContext dc, Layout l)
        {
            if (!ShowLabel) return;
            var plot = l.Plot;
            double band = BandHeight(plot);
            var brush = LabelBrush ?? TextBrush ?? Brushes.Black;

            int i0 = (int)Math.Floor(_winStart), i1 = Math.Min(_cats.Count, (int)Math.Ceiling(_winStart + _winSize));
            for (int i = i0; i < i1; i++)
            {
                if (_hiddenCats.Contains(i)) continue;
                double cy = plot.Top + (i + 0.5 - _winStart) * band;

                if (Stack)
                {
                    double total = Percent ? CategoryTotal(i) : 0;
                    double cum = 0;
                    double th = Math.Min(band * Math.Clamp(BarHeightRatio, 0.05, 1), double.IsNaN(MaxBarHeight) ? double.MaxValue : MaxBarHeight);
                    foreach (var s in _series)
                    {
                        if (!s.Visible || !s.Points.TryGetValue(i, out var p) || double.IsNaN(p.Value)) continue;
                        double value = Percent ? (total > 0 ? p.Value / total * 100 : 0) : p.Value;
                        double xa = XPos(cum, plot), xb = XPos(cum + value, plot);
                        var ft = Text(FormatLabel(p.Value), LabelFontSize, Brushes.White, true);
                        if (ft.Width + 10 < Math.Abs(xb - xa))
                            dc.DrawText(ft, new Point((ReverseX ? xa : xb) + (ReverseX ? 5 : -5) - ft.Width, cy - ft.Height / 2));
                        cum += value;
                    }
                }
                else
                {
                    var present = _series.Where(s => s.Visible && s.Points.ContainsKey(i)).ToList();
                    if (present.Count == 0) continue;
                    int count = present.Count;
                    double gap = band * Math.Max(0, GroupPadding);
                    double bandH = Math.Min(band * Math.Clamp(BarHeightRatio, 0.05, 1), double.IsNaN(MaxBarHeight) ? double.MaxValue : MaxBarHeight);
                    double totalH = Math.Min(bandH, band - gap * (count + 1));
                    double bh = Math.Max(1, (totalH - gap * (count - 1)) / count);
                    double startY = cy - (bh * count + gap * (count - 1)) / 2;

                    for (int k = 0; k < count; k++)
                    {
                        var p = present[k].Points[i];
                        if (double.IsNaN(p.Value)) continue;
                        double v0 = double.IsNaN(p.Value1) ? 0 : p.Value1;
                        double v1 = p.Value;
                        double xa = XPos(Math.Min(v0, v1), plot), xb = XPos(Math.Max(v0, v1), plot);
                        string text = double.IsNaN(p.Value1) ? FormatLabel(p.Value) : FormatLabel(p.Value1) + " ~ " + FormatLabel(p.Value);
                        var ft = Text(text, LabelFontSize, brush, false);
                        double top = startY + k * (bh + gap);
                        if (ft.Height > bh + 6) continue;   // 条太细放不下
                        if (ft.Width + 10 < Math.Abs(xb - xa))
                            dc.DrawText(Text(text, LabelFontSize, Brushes.White, true),
                                new Point((ReverseX ? xa : xb) + (ReverseX ? 5 : -5) - ft.Width, top + (bh - ft.Height) / 2));
                        else
                            dc.DrawText(ft, new Point(ReverseX ? xa - 5 - ft.Width : xb + 5, top + (bh - ft.Height) / 2));
                    }
                }
            }
        }

        /// <summary>相邻两条之间的转化率：在较长条的末端右侧画一条竖向虚线，标出下一步 / 本步。</summary>
        private void DrawConversion(DrawingContext dc, Layout l)
        {
            if (!ConversionTag || Stack || _series.Count != 1 || _colorByCategory) return;
            var plot = l.Plot;
            double band = BandHeight(plot);
            var s = _series[0];
            var pen = new Pen(SecondaryTextBrush ?? Brushes.Gray, 1) { DashStyle = new DashStyle(new double[] { 2, 2 }, 0) };
            if (pen.CanFreeze) pen.Freeze();

            int i0 = (int)Math.Floor(_winStart), i1 = Math.Min(_cats.Count - 1, (int)Math.Ceiling(_winStart + _winSize));
            for (int i = i0; i < i1; i++)
            {
                if (!s.Points.TryGetValue(i, out var a) || !s.Points.TryGetValue(i + 1, out var b) || double.IsNaN(a.Value) || double.IsNaN(b.Value)) continue;
                if (a.Value <= 0) continue;
                double ratio = b.Value / a.Value * 100;

                double yA = plot.Top + (i + 0.5 - _winStart) * band;
                double yB = plot.Top + (i + 1 + 0.5 - _winStart) * band;
                double x = XPos(Math.Max(a.Value, b.Value), plot) + (ReverseX ? -10 : 10);
                dc.DrawLine(pen, new Point(x, yA), new Point(x, yB));

                var ft = Text(string.Format(CultureInfo.CurrentCulture, ConversionFormat, ratio), 10, SecondaryTextBrush ?? Brushes.Gray, false);
                dc.DrawText(ft, new Point(ReverseX ? x - 4 - ft.Width : x + 4, (yA + yB) / 2 - ft.Height / 2));
            }
        }

        private void DrawCategoryLabels(DrawingContext dc, Layout l)
        {
            var plot = l.Plot;
            double band = BandHeight(plot);
            int i0 = (int)Math.Floor(_winStart), i1 = Math.Min(_cats.Count, (int)Math.Ceiling(_winStart + _winSize));
            for (int i = i0; i < i1; i++)
            {
                double cy = plot.Top + (i + 0.5 - _winStart) * band;
                // 旋转标签沿行高方向展开，不需要按行高裁剪，否则 "California" 会被截成 "Cal..."
                var ft = FitCategoryText(_cats[i], RotateCategoryLabels ? double.NaN : _labelW);
                if (RotateCategoryLabels)
                {
                    double x = ReverseX ? plot.Right + 12 : plot.Left - 4;
                    var tg = new TransformGroup();
                    tg.Children.Add(new RotateTransform(-90));
                    tg.Children.Add(new TranslateTransform(x, cy + ft.Width / 2));
                    dc.PushTransform(tg);
                    dc.DrawText(ft, new Point(0, -ft.Height));
                    dc.Pop();
                }
                else
                {
                    dc.DrawText(ft, ReverseX
                        ? new Point(plot.Right + 10, cy - ft.Height / 2)
                        : new Point(plot.Left - 6 - ft.Width, cy - ft.Height / 2));
                }
            }
        }

        private void DrawScrollbar(DrawingContext dc, Layout l)
        {
            if (!l.ShowScrollbar) return;
            var track = new Rect(l.ScrollRect.X, l.Plot.Top, l.ScrollRect.Width, l.Plot.Height);
            dc.DrawRectangle(WithOpacity(GridBrush ?? Brushes.LightGray, 0.6), null, track);
            var thumb = l.ScrollRect;
            dc.DrawRoundedRectangle(SecondaryTextBrush ?? Brushes.Gray, null, thumb, 3, 3);
        }

        /// <summary>类别标签超过可用长度时截成 "xx…"，避免类别很密时互相压住。</summary>
        private FormattedText FitCategoryText(string text, double maxWidth)
        {
            var brush = SecondaryTextBrush ?? Brushes.Gray;
            var ft = Text(text, 11, brush, false);
            if (!(maxWidth > 0) || ft.Width <= maxWidth) return ft;
            string t = text;
            while (t.Length > 1 && ft.Width > maxWidth)
            {
                t = t[..^1];
                ft = Text(t + "…", 11, brush, false);
            }
            return ft;
        }

        private void DrawTooltip(DrawingContext dc)
        {
            if (!_tipVisible || !ShowTooltip) return;
            var bg = TooltipBackground ?? Brushes.White;
            var border = TooltipBorderBrush ?? Brushes.LightGray;
            var rect = new Rect(_tipPos, new Size(_tipW, _tipH));
            dc.DrawRoundedRectangle(bg, new Pen(border, 1), rect, 6, 6);
            dc.DrawText(Text(_tipTitle, 12, TextBrush ?? Brushes.Black, true), new Point(rect.Left + 12, rect.Top + 8));
            double y = rect.Top + 8 + 18;
            foreach (var (brush, name, value) in _tipRows)
            {
                dc.DrawRectangle(brush, null, new Rect(rect.Left + 12, y + 5, 8, 8));
                dc.DrawText(Text(name, 12, TextBrush ?? Brushes.Black, false), new Point(rect.Left + 28, y));
                var ft = Text(value, 12, TextBrush ?? Brushes.Black, true);
                dc.DrawText(ft, new Point(rect.Right - 12 - ft.Width, y));
                y += 20;
            }
        }

        // ============ 交互 ============

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            _hover = -1;
            _tipVisible = false;
            InvalidateVisual();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            var p = e.GetPosition(this);
            if (_scrollDrag)
            {
                DragScrollTo(p.Y);
                return;
            }
            int idx = HitCategory(p);
            if (idx != _hover)
            {
                _hover = idx;
                if (idx >= 0 && ShowTooltip)
                {
                    BuildTooltip(idx);
                    PlaceTooltip(p);
                    _tipVisible = true;
                }
                else _tipVisible = false;
                InvalidateVisual();
            }
            else if (idx >= 0 && _tipVisible)
            {
                PlaceTooltip(p);
                InvalidateVisual();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            var p = e.GetPosition(this);
            foreach (var (kind, index, rect) in _legendHits)
            {
                if (!rect.Contains(p)) continue;
                if (kind == 0) _series[index].Visible = !_series[index].Visible;
                else
                {
                    if (!_hiddenCats.Remove(index)) _hiddenCats.Add(index);
                }
                _hover = -1;
                _tipVisible = false;
                InvalidateVisual();
                return;
            }

            if (_layout.ShowScrollbar && _layout.ScrollRect.Contains(p))
            {
                _scrollDrag = true;
                _scrollGrabOffset = p.Y - _layout.ScrollRect.Top;
                CaptureMouse();
                return;
            }

            int idx = HitCategory(p);
            _selected = idx;
            if (idx >= 0)
            {
                var points = new List<ChartDataPoint>();
                foreach (var s in _series)
                    if (s.Points.TryGetValue(idx, out var pt))
                        points.Add(new ChartDataPoint(s.Name, pt.Value, pt.Item));
                RaiseEvent(new ChartClickEventArgs(ElementClickEvent, this, idx, _cats[idx], points, idx < _items.Count ? _items[idx] : null, p));
            }
            InvalidateVisual();
            base.OnMouseLeftButtonDown(e);
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            if (_scrollDrag)
            {
                _scrollDrag = false;
                ReleaseMouseCapture();
            }
            base.OnMouseLeftButtonUp(e);
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            if (_winSize >= _cats.Count) return;
            int delta = e.Delta > 0 ? -1 : 1;
            ScrollTo(_winStart + delta);
            e.Handled = true;
        }

        private void DragScrollTo(double y)
        {
            double trackH = _layout.Plot.Height;
            double thumbH = _layout.ScrollRect.Height;
            double maxY = Math.Max(1, trackH - thumbH);
            double top = Math.Max(0, Math.Min(maxY, y - _scrollGrabOffset - _layout.Plot.Top));
            ScrollTo((_cats.Count - _winSize) * top / maxY);
        }

        private int HitCategory(Point p)
        {
            if (_layout.Plot.IsEmpty || _empty) return -1;
            if (p.Y < _layout.Plot.Top - 4 || p.Y > _layout.Plot.Bottom + 4) return -1;
            if (p.X < _layout.Plot.Left || p.X > _layout.Plot.Right) return -1;
            double band = BandHeight(_layout.Plot);
            if (band <= 0) return -1;
            int idx = (int)Math.Floor((p.Y - _layout.Plot.Top) / band + _winStart);
            return idx >= 0 && idx < _cats.Count ? idx : -1;
        }

        private void BuildTooltip(int idx)
        {
            _tipRows.Clear();
            _tipTitle = _cats[idx];
            foreach (var s in _series)
            {
                if (!s.Visible || !s.Points.TryGetValue(idx, out var p)) continue;
                string text = FormatLabel(p.Value);
                if (!double.IsNaN(p.Value1)) text = FormatLabel(p.Value1) + " ~ " + text;
                _tipRows.Add((_colorByCategory ? _catBrushes[idx] : s.Brush, s.Name, text));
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
            if (!Animate) { _grow = 1; return; }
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
            _grow = 1 - Math.Pow(1 - t, 3);
            if (t >= 1) { _grow = 1; _timer?.Stop(); }
            InvalidateVisual();
        }

        // ============ 工具 ============

        private FormattedText Text(string text, double size, Brush brush, bool bold)
        {
            double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            return new FormattedText(text ?? string.Empty, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal,
                    bold ? FontWeights.SemiBold : FontWeights.Normal, FontStretches.Normal),
                size, brush, dpi);
        }

        private FormattedText MeasureText(string text, double size, bool bold) => Text(text, size, Brushes.Gray, bold);

        private string FormatX(double v)
        {
            if (!string.IsNullOrEmpty(XLabelFormat))
            {
                try { return string.Format(CultureInfo.CurrentCulture, XLabelFormat, v); }
                catch (FormatException) { }
            }
            if (Math.Abs(v) >= 1_000_000) return (v / 1_000_000).ToString("0.#", CultureInfo.CurrentCulture) + "M";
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
