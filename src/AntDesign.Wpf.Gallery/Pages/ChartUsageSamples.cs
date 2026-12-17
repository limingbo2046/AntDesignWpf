using System.Collections.Generic;

namespace AntDesign.Wpf.Gallery.Pages
{
    /// <summary>一个图表大类的用法示例：XAML 写法 + C# 写法（等价，二选一）。</summary>
    public sealed record ChartUsageSample(string CategoryName, string Description, string Cs, string Xaml);

    /// <summary>图表页每个一级大类末尾展示的代码示例，属性名与 Ant Design Charts 的配置项一一对应。</summary>
    public static class ChartUsageSamples
    {
        private static readonly string[] Order =
        {
            "LineCategory", "ColumnCategory", "BarCategory", "AreaCategory", "PieCategory",
            "ScatterCategory", "FunnelCategory", "HeatmapCategory", "HistogramCategory",
            "LiquidCategory", "GaugeCategory", "RadarCategory", "RadialBarCategory",
            "WaterfallCategory", "BulletCategory", "BidirectionalCategory", "DualAxesCategory",
            "TinyCategory", "HierarchyCategory", "WordCategory", "StatsCategory", "StockCategory",
            "RelationCategory", "MapCategory", "CaseCategory"
        };

        private static readonly Dictionary<string, ChartUsageSample> Map = new()
        {
            ["LineCategory"] = new("LineCategory",
                "折线图对应 AntLineChart：xField / yField 换成 XField / YField，shape 换成 Shape，point 换成 ShowPoint + PointShape，slider 换成 ShowSlider。",
                """
                // rows：任意 IEnumerable，元素含 year / value 两个字段（POCO、匿名对象、DataRow 均可）
                var chart = new AntLineChart
                {
                    Height = 260,
                    XField = "year",
                    YField = "value",
                    SeriesField = "type",          // 多系列：按该字段分组画多条线
                    Shape = LineShape.Smooth,      // Line / Smooth / Vh / Hvh
                    LineWidth = 2,
                    ShowPoint = true,
                    PointShape = PointShape.Square,
                    PointSize = 4,
                    Area = true,                   // 折线下方填充，配 AreaBrush
                    YMin = 0,
                    XAxisTitle = "年份",
                    YAxisTitle = "销量（万）",
                    ShowSlider = true              // 底部范围滑块
                };
                chart.Data = rows;
                chart.ElementClick += (_, e) => { /* e.XLabel 类目，e.Points 该位置各系列值，e.Item 原始对象 */ };
                """,
                """
                <!-- 根节点：xmlns:ant="clr-namespace:AntDesign.Wpf;assembly=AntDesign.Wpf" -->
                <ant:AntLineChart x:Name="SalesChart" Height="260"
                                  XField="year" YField="value" SeriesField="type"
                                  Shape="Smooth" LineWidth="2" YMin="0"
                                  ShowPoint="True" PointShape="Square" PointSize="4"
                                  XAxisTitle="年份" YAxisTitle="销量（万）">
                    <ant:AntLineChart.AreaBrush>
                        <LinearGradientBrush StartPoint="0,0" EndPoint="0,1">
                            <GradientStop Color="#8021B57A" Offset="0" />
                            <GradientStop Color="#0521B57A" Offset="1" />
                        </LinearGradientBrush>
                    </ant:AntLineChart.AreaBrush>
                </ant:AntLineChart>

                <!-- 后台代码只需给数据：SalesChart.Data = rows; -->
                """),

            ["ColumnCategory"] = new("ColumnCategory",
                "柱状图对应 AntColumnChart：isGroup 由 SeriesField 自动决定，isStack / percent 换成 Stack / Percent，label 换成 ShowLabel + LabelFormat。",
                """
                var chart = new AntColumnChart
                {
                    Height = 280,
                    XField = "month",
                    YField = "sales",
                    SeriesField = "channel",       // 多系列自动分组；Stack=true 时改堆叠
                    Stack = true,
                    Percent = false,              // true = 百分比堆叠，纵轴自动 0~100
                    ColumnWidthRatio = 0.6,
                    ShowLabel = true,
                    LabelFormat = "{0:N0}",
                    ShowTotal = true,             // 堆叠合计
                    TooltipTemplate = "{category} · {name}：{value}（{percent}）",
                    YAxisTitle = "销量"
                };
                chart.Data = rows;
                """,
                """
                <ant:AntColumnChart x:Name="SalesColumn" Height="280"
                                    XField="month" YField="sales" SeriesField="channel"
                                    Stack="True" ColumnWidthRatio="0.6"
                                    ShowLabel="True" LabelFormat="{}{0:N0}"
                                    ShowTotal="True" YAxisTitle="销量" />

                <!-- 立体柱：ThreeD="True" ThreeDDepth="12"
                     带背景条：ShowBackground="True" BackgroundValue="1000"
                     横向滚动：ShowScrollbar="True" VisibleCount="8"
                     后台：SalesColumn.Data = rows; -->
                """),

            ["BarCategory"] = new("BarCategory",
                "条形图对应 AntBarChart，配置与柱状图一致，只是纵横向互换；区间用 Y1Field，空心用 Hollow。",
                """
                var chart = new AntBarChart
                {
                    Height = 300,
                    XField = "letter",
                    YField = "frequency",
                    Y1Field = "upper",            // 区间条形图：YField~Y1Field
                    SortDescending = true,
                    BarHeightRatio = 0.6,
                    Hollow = false,               // true = 空心描边
                    ShowBackground = true,
                    BackgroundValue = 0.12,
                    ShowLabel = true,
                    LabelFormat = "{0:P1}",
                    ShowScrollbar = true,         // 长列表滚动
                    VisibleCount = 10
                };
                chart.Data = rows;
                """,
                """
                <ant:AntBarChart x:Name="LetterBar" Height="300"
                                 XField="letter" YField="frequency"
                                 SortDescending="True" BarHeightRatio="0.6"
                                 ShowBackground="True" BackgroundValue="0.12"
                                 ShowLabel="True" ShowScrollbar="True" VisibleCount="10" />

                <!-- 对比条形图：Y1Field="upper" 给区间；反向轴：ReverseX="True" -->
                """),

            ["AreaCategory"] = new("AreaCategory",
                "面积图对应 AntAreaChart：line 配置换成 ShowLine / LineThickness，point 换成 ShowPoint，isStack 换成 Stack，对称流图用 Symmetry。",
                """
                var chart = new AntAreaChart
                {
                    Height = 280,
                    XField = "date",
                    YField = "value",
                    SeriesField = "type",
                    Shape = AreaShape.Smooth,     // Line / Smooth / StepVh / StepHvh
                    Gradient = true,              // 纵向渐变填充
                    FillOpacity = 0.6,
                    ShowLine = true,
                    Stack = true,                 // 堆叠面积
                    Percent = false,
                    Symmetry = false,             // true = 对称流图（围绕零轴对称）
                    XDate = true,                 // 横轴按日期解释
                    XDateFormat = "MM-dd"
                };
                chart.Data = rows;
                """,
                """
                <ant:AntAreaChart x:Name="TrafficArea" Height="280"
                                  XField="date" YField="value" SeriesField="type"
                                  Shape="Smooth" Gradient="True" FillOpacity="0.6"
                                  Stack="True" XDate="True" XDateFormat="MM-dd" />

                <!-- 对称流图：Symmetry="True"；阶梯面积：Shape="StepVh" -->
                """),

            ["PieCategory"] = new("PieCategory",
                "饼图 / 玫瑰图是同一个 AntPieChart：category / value 换成 CategoryField / ValueField，innerRadius 换成 InnerRadius（0 = 饼，>0 = 环），Rose 走玫瑰，label 位置用 LabelPosition。",
                """
                var chart = new AntPieChart
                {
                    Width = 420,
                    Height = 300,
                    CategoryField = "type",
                    ValueField = "value",
                    InnerRadius = 0.6,            // 0 = 饼图，0.6 = 环图
                    Rose = false,                 // true = 玫瑰图（半径按数值）
                    EqualAngle = false,           // true = 等角玫瑰
                    LabelPosition = PieLabelPosition.Spider,   // Inside / Outside / Spider / Hidden
                    ShowPercent = true,
                    CenterTitle = "总销量",
                    CenterValue = "1,234",
                    Texture = PieTexture.None     // Hatch / Dots / Grid
                };
                chart.Data = rows;
                chart.ElementClick += (_, e) => { /* e.XLabel 扇区名，e.Points[0].Value 数值 */ };
                """,
                """
                <ant:AntPieChart x:Name="SharePie" Width="420" Height="300"
                                 CategoryField="type" ValueField="value"
                                 InnerRadius="0.6" LabelPosition="Spider"
                                 ShowPercent="True" CenterTitle="总销量" CenterValue="1,234" />

                <!-- 玫瑰图：Rose="True"（等角玫瑰再叠 EqualAngle="True"）
                     四分之一圆：StartAngle="90" EndAngle="180"
                     分组玫瑰：Grouped="True" SeriesField="channel"
                     后台：SharePie.Data = rows; -->
                """),

            ["ScatterCategory"] = new("ScatterCategory",
                "散点图对应 AntScatterChart：colorField 换成 ColorField，sizeField 换成 SizeField（气泡半径），趋势线用 ShowTrendLine。",
                """
                var chart = new AntScatterChart
                {
                    Height = 300,
                    XField = "height",
                    YField = "weight",
                    ColorField = "gender",        // 按字段着色
                    SizeField = "count",          // 气泡半径
                    PointSize = 4,
                    BubbleScale = 1.6,
                    ShowTrendLine = true,         // 最小二乘趋势线
                    LabelField = "name",          // 点旁文字
                    ShowLabel = false,
                    SizeLog = false,              // 半径取对数
                    Stack = false,                // true = 同 X 逐系列堆叠
                    XTitle = "身高",
                    YTitle = "体重"
                };
                chart.Data = rows;
                """,
                """
                <ant:AntScatterChart x:Name="BodyScatter" Height="300"
                                     XField="height" YField="weight" ColorField="gender"
                                     PointSize="4" BubbleScale="1.6" ShowTrendLine="True"
                                     XTitle="身高" YTitle="体重" />

                <!-- 气泡：SizeField="count"；按值配色：ColorByValue="True"
                     单变量抖动：Jitter="0.4"；对数半径：SizeLog="True"
                     后台：BodyScatter.Data = rows; -->
                """),

            ["FunnelCategory"] = new("FunnelCategory",
                "漏斗图对应 AntFunnelChart：xField / yField 换成 LabelField / ValueField，横向用 Orientation，金字塔用 Pyramid。",
                """
                var chart = new AntFunnelChart
                {
                    Height = 280,
                    LabelField = "stage",
                    ValueField = "count",
                    Orientation = FunnelOrientation.Vertical,   // Horizontal = 横向
                    Pyramid = false,                            // true = 正金字塔
                    ShowPercent = true,
                    SeriesField = "type"                        // 给两组数据即镜像对比
                };
                chart.Data = rows;
                """,
                """
                <ant:AntFunnelChart x:Name="ResumeFunnel" Height="280"
                                    LabelField="stage" ValueField="count"
                                    Orientation="Vertical" ShowPercent="True" />

                <!-- 金字塔：Pyramid="True"；镜像对比：SeriesField="type" 配两组数据
                     后台：ResumeFunnel.Data = rows; -->
                """),

            ["HeatmapCategory"] = new("HeatmapCategory",
                "热力图对应 AntHeatmap：xField / yField / colorField 换成 XField / YField / ValueField，方块形状用 Shape。",
                """
                var chart = new AntHeatmap
                {
                    Height = 300,
                    XField = "hour",
                    YField = "day",
                    ValueField = "value",
                    Shape = HeatmapShape.Rect,    // Rect / Circle / Triangle / Diamond / Hexagon
                    SizeByValue = false,          // true = 半径随数值
                    LowBrush = Brushes.White,
                    HighBrush = new SolidColorBrush(Color.FromRgb(0x18, 0x90, 0xFF))
                };
                chart.Data = rows;
                """,
                """
                <ant:AntHeatmap x:Name="HourHeat" Height="300"
                                XField="hour" YField="day" ValueField="value"
                                Shape="Rect" SizeByValue="False"
                                LowBrush="White" HighBrush="#1890FF" />

                <!-- 日历热力图：XField 给日期、YField 给周序号，Shape="Rect"
                     后台：HourHeat.Data = rows; -->
                """),

            ["HistogramCategory"] = new("HistogramCategory",
                "直方图对应 AntHistogram：binNumber 换成 BinCount，binWidth 换成 BinWidth，分组用 ColorField + Stack。",
                """
                var chart = new AntHistogram
                {
                    Height = 280,
                    ValueField = "height",        // 只给原始样本值，分箱由控件完成
                    BinWidth = 2,                 // 与 BinCount 二选一；NaN = 自动
                    ColorField = "gender",        // 按性别堆叠分箱
                    Stack = true,
                    ShowLabel = false
                };
                chart.Data = rows;
                """,
                """
                <ant:AntHistogram x:Name="HeightHist" Height="280"
                                  ValueField="height" BinWidth="2"
                                  ColorField="gender" Stack="True" />

                <!-- 组距 2 / 组数 20 二选一：BinWidth="2" 或 BinCount="20"（BinWidth 优先）
                     后台：HeightHist.Data = rows; -->
                """),

            ["LiquidCategory"] = new("LiquidCategory",
                "水波图对应 AntLiquid：只吃一个 Percent，形状用 Shape，动画开关是 Wave。",
                """
                var liquid = new AntLiquid
                {
                    Width = 180,
                    Height = 180,
                    Percent = 0.68,                       // 0~1
                    Shape = LiquidShape.Circle,           // Circle / Rect / Drop / Star
                    Wave = true,                          // 波动动画
                    Format = "{0:0.0%}",
                    Fill = new SolidColorBrush(Color.FromRgb(0x21, 0xB5, 0x7A))
                };
                """,
                """
                <ant:AntLiquid Width="180" Height="180"
                              Percent="0.68" Shape="Star" Wave="True" Format="{}{0:0.0%}"
                              Fill="#21B57A" Outline="#21B57A" OutlineThickness="3" />

                <!-- 静止水位（关动画）：Wave="False" -->
                """),

            ["GaugeCategory"] = new("GaugeCategory",
                "仪表盘对应 AntGauge：Value 是唯一数值，刻度范围 Min / Max，指针样式 NeedleStyle，分段背景 SegmentBreaks。",
                """
                var gauge = new AntGauge
                {
                    Width = 320,
                    Height = 240,
                    Value = 72,
                    Min = 0,
                    Max = 100,
                    Title = "完成率",
                    ShowNeedle = true,
                    NeedleStyle = GaugeNeedleStyle.Blade,   // Blade / Line / Bar
                    ShowTicks = true,
                    TickCount = 10,
                    SegmentBreaks = "30,70",                     // 分档边界（逗号分隔）
                    GradientProgress = true,                      // 进度条渐变
                    ValueFormat = "{0:0}%"
                };
                """,
                """
                <ant:AntGauge x:Name="RateGauge" Width="320" Height="240"
                             Value="72" Min="0" Max="100" Title="完成率"
                             ShowNeedle="True" NeedleStyle="Blade"
                             ShowTicks="True" TickCount="10"
                             SegmentBreaks="30,70" GradientProgress="True"
                             ValueFormat="{}{0:0}%" />

                <!-- 半圆圆点样式：ShowNeedle="False" ShowMarker="True" StartAngle="180" SweepAngle="180" -->
                """),

            ["RadarCategory"] = new("RadarCategory",
                "雷达图对应 AntRadarChart：name / value 换成 NameField / ValueField，多系列用 SeriesField，网格形状用 PolygonGrid。",
                """
                var chart = new AntRadarChart
                {
                    Height = 300,
                    NameField = "dimension",
                    ValueField = "score",
                    SeriesField = "team",         // 多系列叠加
                    Max = 100,
                    Smooth = false,               // true = 平滑曲线
                    PolygonGrid = false,          // true = 多边形网格
                    LayeredFill = true,           // 分层半透明填充
                    ShowLegend = true
                };
                chart.Data = rows;
                """,
                """
                <ant:AntRadarChart x:Name="AbilityRadar" Height="300"
                                  NameField="dimension" ValueField="score" SeriesField="team"
                                  Max="100" PolygonGrid="True" LayeredFill="True" />

                <!-- 平滑雷达：Smooth="True"；单系列不给 SeriesField
                     后台：AbilityRadar.Data = rows; -->
                """),

            ["RadialBarCategory"] = new("RadialBarCategory",
                "玉珏图对应 AntRadialBarChart：每条数据一根弧形条，InnerRadiusRatio 调环宽，TargetValue 加目标标记。",
                """
                var chart = new AntRadialBarChart
                {
                    Height = 300,
                    LabelField = "name",
                    ValueField = "value",
                    SeriesField = "type",         // 同环分组
                    Grouped = true,
                    InnerRadiusRatio = 0.45,
                    CornerRadius = 6,             // 圆角条
                    BarWidth = 12,                // 固定条宽（NaN = 自动）
                    ShowTrack = true,             // 底轨
                    ColorByValue = false,
                    StartAngle = -90,
                    Sweep = 270,
                    TargetValue = 80,             // 目标刻度标记
                    Motion = false                // true = 到达目标的动画
                };
                chart.Data = rows;
                """,
                """
                <ant:AntRadialBarChart x:Name="SkillRadial" Height="300"
                                       LabelField="name" ValueField="value"
                                       InnerRadiusRatio="0.45" CornerRadius="6"
                                       ShowTrack="True" StartAngle="-90" Sweep="270" />

                <!-- 同环分组：Grouped="True" SeriesField="type"
                     目标动画：TargetValue="80" Motion="True"
                     后台：SkillRadial.Data = rows; -->
                """),

            ["WaterfallCategory"] = new("WaterfallCategory",
                "瀑布图对应 AntWaterfallChart：yField 之外再给 TotalField 标记合计行，连接线用 ShowConnectors。",
                """
                var chart = new AntWaterfallChart
                {
                    Height = 280,
                    XField = "month",
                    YField = "amount",            // 正负增量
                    TotalField = "isTotal",       // 该行是合计：柱从 0 起，不参与累加
                    ShowConnectors = true,
                    ReverseConnectors = false,    // true = 反向连接线
                    ShowLabel = true,
                    UpBrush = new SolidColorBrush(Color.FromRgb(0x21, 0xB5, 0x7A)),
                    DownBrush = new SolidColorBrush(Color.FromRgb(0xF5, 0x22, 0x2D))
                };
                chart.Data = rows;
                """,
                """
                <ant:AntWaterfallChart x:Name="CashFlow" Height="280"
                                       XField="month" YField="amount" TotalField="isTotal"
                                       ShowConnectors="True" ShowLabel="True"
                                       UpBrush="#21B57A" DownBrush="#F5222D" />

                <!-- 反向连接线：ReverseConnectors="True"
                     后台：CashFlow.Data = rows; -->
                """),

            ["BulletCategory"] = new("BulletCategory",
                "子弹图对应 AntBulletChart：measure / target 换成 ValueField / TargetField，分档用 Ranges。",
                """
                var chart = new AntBulletChart
                {
                    Height = 260,
                    TitleField = "kpi",           // 每行标题
                    ValueField = "value",         // 实际值
                    TargetField = "target",       // 目标竖线
                    Ranges = new double[] { 60, 85 },   // 分档边界（差 / 中 / 优）
                    Max = 120,
                    Vertical = false,             // true = 纵向子弹
                    ShowLabel = true,
                    ValueFormat = "{0:0}"
                };
                chart.Data = rows;
                """,
                """
                <ant:AntBulletChart x:Name="KpiBullet" Height="260"
                                    TitleField="kpi" ValueField="value" TargetField="target"
                                    Ranges="60,85" Max="120" ShowLabel="True" />

                <!-- 纵向：Vertical="True"；按行配色：给 Palette
                     后台：KpiBullet.Data = rows; -->
                """),

            ["BidirectionalCategory"] = new("BidirectionalCategory",
                "对比条形图对应 AntBidirectionalBarChart：左右各一个数值字段，围绕中轴对称。",
                """
                var chart = new AntBidirectionalBarChart
                {
                    Height = 300,
                    LabelField = "country",
                    LeftField = "male",
                    RightField = "female",
                    LeftName = "男",
                    RightName = "女",
                    Vertical = false,             // true = 纵向对比
                    ShowLabel = true,
                    ValueFormat = "{0:N0}"
                };
                chart.Data = rows;
                """,
                """
                <ant:AntBidirectionalBarChart x:Name="GenderBar" Height="300"
                                             LabelField="country"
                                             LeftField="male" RightField="female"
                                             LeftName="男" RightName="女" ShowLabel="True" />

                <!-- 纵向：Vertical="True"
                     后台：GenderBar.Data = rows; -->
                """),

            ["DualAxesCategory"] = new("DualAxesCategory",
                "双轴图对应 AntDualAxesChart：柱与线各给一组字段，左轴给柱、右轴给线，第三组折线走 ThirdLineFields 的独立刻度。",
                """
                var chart = new AntDualAxesChart
                {
                    Height = 300,
                    XField = "month",
                    ColumnFields = new[] { "rain" },      // 左轴（柱）
                    LineFields = new[] { "temp" },        // 右轴（线）
                    ThirdLineFields = new[] { "wind" },   // 第三轴（最右侧虚线刻度）
                    StackColumns = false,                 // true = 堆叠柱
                    PercentColumns = false,               // true = 百分比柱（需同时 StackColumns）
                    RangeFields = new[] { "low", "high" },// 区间柱
                    Pareto = false,                       // true = 帕累托（降序柱 + 累计占比线）
                    Smooth = false,
                    ShowLabel = false,
                    LeftTitle = "降水量",
                    RightTitle = "温度",
                    ThirdTitle = "风速"
                };
                chart.Data = rows;
                """,
                """
                <ant:AntDualAxesChart x:Name="WeatherDual" Height="300"
                                      XField="month"
                                      ColumnFields="rain" LineFields="temp"
                                      ThirdLineFields="wind"
                                      LeftTitle="降水量" RightTitle="温度" ThirdTitle="风速" />

                <!-- 多个字段用逗号：ColumnFields="rain,snow" LineFields="temp,humidity"
                     百分比柱：StackColumns="True" PercentColumns="True"
                     区间柱：RangeFields="low,high"
                     后台：WeatherDual.Data = rows; -->
                """),

            ["TinyCategory"] = new("TinyCategory",
                "迷你图对应 AntTinyChart：Kind 决定形态（面积 / 折线 / 柱 / 进度条 / 进度环），进度类直接给 Value + Max。",
                """
                // ① 迷你折线 / 面积 / 柱：给一列数值（double，或能被转成数值的对象）
                var spark = new AntTinyChart
                {
                    Width = 160,
                    Height = 60,
                    Kind = TinyKind.Area,          // Area / Line / Column
                    Data = values,                 // 一列数值：按顺序画走势
                    ShowReference = true,          // 参考线
                    ReferenceValue = 50
                };

                // ② 进度条 / 进度环：不给 Data，改给 Value + Max
                var ring = new AntTinyChart { Kind = TinyKind.Ring, Value = 68, Max = 100, Width = 80, Height = 80 };
                """,
                """
                <ant:AntTinyChart x:Name="TinyArea" Width="160" Height="60"
                                  Kind="Area" ShowReference="True" ReferenceValue="0.5" />

                <ant:AntTinyChart x:Name="TinyRing" Width="80" Height="80"
                                  Kind="Ring" Value="68" Max="100" />

                <!-- 进度条：Kind="Progress"；横向柱：Kind="Column"
                     后台：TinyArea.Data = values; -->
                """),

            ["HierarchyCategory"] = new("HierarchyCategory",
                "层次图共用「name / value / parent三个字段：矩形树图 AntTreemap、旭日图 AntSunburst、圆形打包 AntCirclePacking、桑基图 AntSankeyChart。",
                """
                // 树形数据：name 节点名、value 叶子数值、parent 父节点（根节点 parent 留空）
                var treemap = new AntTreemap
                {
                    Height = 300,
                    NameField = "name",
                    ValueField = "value",
                    ParentField = "parent",
                    ShowLabel = true,
                    RootName = "全部",            // 点击下钻的根
                    SelectedName = "设计"         // 预选中某个节点
                };
                treemap.Data = nodes;

                var sunburst = new AntSunburst
                {
                    Height = 300,
                    NameField = "name", ValueField = "value", ParentField = "parent",
                    ColorByParent = true,         // 子扇区继承父色深浅
                    LabelOutside = true           // 圆弧外引导线标签
                };
                sunburst.Data = nodes;

                var sankey = new AntSankeyChart
                {
                    Height = 320,
                    SourceField = "source", TargetField = "target", ValueField = "value",
                    SortByValue = true, LinkColorByTarget = true
                };
                sankey.Data = edges;
                """,
                """
                <ant:AntTreemap x:Name="TreeMap" Height="300"
                                NameField="name" ValueField="value" ParentField="parent"
                                RootName="全部" ShowLabel="True" />

                <ant:AntSunburst x:Name="Sun" Height="300"
                                 NameField="name" ValueField="value" ParentField="parent"
                                 ColorByParent="True" LabelOutside="True" />

                <ant:AntSankeyChart x:Name="Flow" Height="320"
                                    SourceField="source" TargetField="target" ValueField="value"
                                    SortByValue="True" LinkColorByTarget="True" />

                <!-- 圆形打包：AntCirclePacking（字段同上），Padding 调圆间隙
                     后台：TreeMap.Data = nodes; Sun.Data = nodes; Flow.Data = edges; -->
                """),

            ["WordCategory"] = new("WordCategory",
                "词云用 AntWordCloud（WordField / ValueField + Mask 轮廓），韦恩图用 AntVennChart（Sets 给集合，交叠值单独给）。",
                """
                var cloud = new AntWordCloud
                {
                    Height = 300,
                    WordField = "word",
                    ValueField = "value",
                    MinFontSize = 12,
                    MaxFontSize = 48,
                    Mask = WordCloudMask.Circle      // None / Circle / Heart / Star / Diamond
                };
                cloud.Data = words;

                var venn = new AntVennChart
                {
                    Height = 280,
                    Interactive = true,              // 悬停高亮集合
                    Sets = new[]
                    {
                        new AntVennSet { Name = "前端", Value = 100 },
                        new AntVennSet { Name = "后端", Value = 90 },
                        new AntVennSet { Name = "运维", Value = 60 }
                    },
                    IntersectionAB = 30,
                    IntersectionAC = 18,
                    IntersectionBC = 14,
                    IntersectionABC = 8
                };
                """,
                """
                <ant:AntWordCloud x:Name="KeywordCloud" Height="300"
                                  WordField="word" ValueField="value"
                                  MinFontSize="12" MaxFontSize="48" Mask="Circle" />

                <ant:AntVennChart x:Name="SkillVenn" Height="280" Interactive="True"
                                  IntersectionAB="30" IntersectionAC="18"
                                  IntersectionBC="14" IntersectionABC="8" />

                <!-- Sets 是对象集合，XAML 里用 x:Array + AntVennSet 给：
                     <x:Array Type="{x:Type ant:AntVennSet}">
                         <ant:AntVennSet Name="前端" Value="100" />
                     </x:Array>
                     后台：KeywordCloud.Data = words; SkillVenn.Sets = sets; -->
                """),

            ["StatsCategory"] = new("StatsCategory",
                "箱线图 AntBoxPlot 与小提琴图 AntViolinPlot 共用 GroupField / ValueField；已经算好五数时用 StatsFields 直接给。",
                """
                // ① 原始样本：控件自己算分位数
                var box = new AntBoxPlot
                {
                    Height = 280,
                    GroupField = "group",
                    ValueField = "value",
                    ShowOutliers = true,
                    ShowLabel = false,
                    ShowTooltip = true,           // 悬停显示五数卡片
                    Polar = false                 // true = 极坐标（每组一圈）
                };
                box.Data = samples;

                // ② 预计算五数：没有原始样本时直接给 min / q1 / median / q3 / max
                var pre = new AntBoxPlot
                {
                    Height = 280,
                    GroupField = "group",
                    StatsFields = "min,q1,median,q3,max",   // 逗号分隔的 5 个字段名
                    ShowTooltip = true
                };
                pre.Data = stats;

                var violin = new AntViolinPlot
                {
                    Height = 280,
                    GroupField = "group",
                    ValueField = "value",
                    ShowBox = true
                };
                violin.Data = samples;
                """,
                """
                <ant:AntBoxPlot x:Name="ScoreBox" Height="280"
                                GroupField="group" ValueField="value"
                                ShowOutliers="True" ShowTooltip="True" />

                <ant:AntBoxPlot x:Name="StatBox" Height="280" GroupField="group"
                                StatsFields="min,q1,median,q3,max" ShowTooltip="True" />

                <ant:AntViolinPlot x:Name="ScoreViolin" Height="280"
                                   GroupField="group" ValueField="value" ShowBox="True" />

                <!-- 极坐标：Polar="True"；只看原始点：ShowBox="False"
                     后台：ScoreBox.Data = samples; StatBox.Data = stats; -->
                """),

            ["StockCategory"] = new("StockCategory",
                "股票图对应 AntStockChart：给日期与开高低收四个字段，MovingAverage 叠加均线，涨跌配色用 UpBrush / DownBrush。",
                """
                var chart = new AntStockChart
                {
                    Height = 320,
                    DateField = "date",
                    OpenField = "open",
                    HighField = "high",
                    LowField = "low",
                    CloseField = "close",
                    MovingAverage = 5,                       // 0 = 纯蜡烛，5 = 叠 5 日均线
                    UpBrush = new SolidColorBrush(Color.FromRgb(0xF5, 0x22, 0x2D)),   // 涨
                    DownBrush = new SolidColorBrush(Color.FromRgb(0x52, 0xC4, 0x1A)), // 跌
                    XDateFormat = "MM-dd"
                };
                chart.Data = klines;
                """,
                """
                <ant:AntStockChart x:Name="KLine" Height="320"
                                   DateField="date" OpenField="open" HighField="high"
                                   LowField="low" CloseField="close"
                                   MovingAverage="5"
                                   UpBrush="#F5222D" DownBrush="#52C41A"
                                   XDateFormat="MM-dd" />

                <!-- 基础蜡烛（不带均线）：MovingAverage="0"
                     跌绿涨红（欧美配色）互换 UpBrush / DownBrush 即可
                     后台：KLine.Data = klines; -->
                """),

            ["RelationCategory"] = new("RelationCategory",
                "8 个关系图共用 RelationChartBase：树结构给 NameField + ParentField，图结构给 SourceField + TargetField，Data 一个 IEnumerable 搞定。",
                """
                // ① 树结构（思维导图 / 缩进树 / 树状聚类 / 组织架构）
                var mind = new AntMindMap
                {
                    Height = 360,
                    NameField = "name",
                    ParentField = "parent",
                    Title = "项目拆解"
                };
                mind.Data = nodes;

                var org = new AntOrganizationChart { Height = 380, NameField = "name", ParentField = "parent" };
                org.Data = orgNodes;

                // ② 图结构（流程图 / 流向图 / 关系网络）
                var flow = new AntFlowGraph
                {
                    Height = 360,
                    SourceField = "source",
                    TargetField = "target",
                    ValueField = "value"          // 流向图用作线宽
                };
                flow.Data = edges;

                var network = new AntNetworkGraph { Height = 400, SourceField = "source", TargetField = "target" };
                network.Data = edges;
                """,
                """
                <ant:AntMindMap x:Name="MindDemo" Height="360"
                                NameField="name" ParentField="parent" Title="项目拆解" />

                <ant:AntFlowGraph x:Name="FlowDemo" Height="360"
                                  SourceField="source" TargetField="target" />
                <ant:AntNetworkGraph x:Name="NetDemo" Height="400"
                                     SourceField="source" TargetField="target" />

                <!-- 同类：AntIndentedTree / AntDendrogram / AntOrganizationChart / AntFishbone
                     / AntFlowDirectionGraph，字段与上面一致
                     后台：MindDemo.Data = nodes; FlowDemo.Data = edges; -->
                """),

            ["MapCategory"] = new("MapCategory",
                "点地图用 AntDotMap（经纬度 + 数值映射气泡），面量地图用 AntChoroplethMap（GeoJSON 多边形 + 数值色阶），两者都不依赖联网底图。",
                """
                // ① 点地图：经纬度 + 数值
                var map = new AntDotMap
                {
                    Height = 380,
                    LonField = "lon",
                    LatField = "lat",
                    NameField = "name",
                    ValueField = "value",
                    MinRadius = 4,
                    MaxRadius = 24,
                    ColorByValue = true,          // 数值 → 色阶
                    ShowLabel = true,
                    ShowGraticule = true          // 经纬网
                };
                map.Data = cities;

                // ② 面量地图：GeoJSON 多边形 + 区域数值
                var choro = new AntChoroplethMap
                {
                    Height = 320,
                    GeoJson = geoJsonText,        // FeatureCollection（Polygon / MultiPolygon）
                    NameField = "name",           // 与 properties 里的字段对应
                    ValueField = "value",
                    LowColor = "#E6F0FF",
                    HighColor = "#1677FF",
                    ShowLabel = true,
                    LegendTitle = "营收（万元）",
                    Format = "{0:#,0} 万"
                };
                choro.Data = regions;             // [{ name = "华东", value = 3120 }, ...]
                """,
                """
                <ant:AntDotMap x:Name="CityMap" Height="380"
                               LonField="lon" LatField="lat" NameField="name" ValueField="value"
                               MinRadius="4" MaxRadius="24"
                               ColorByValue="True" ShowLabel="True" ShowGraticule="True" />

                <!-- 单色点位：ColorByValue="False" + Palette="#5B8FF9"
                     后台：CityMap.Data = cities; -->

                <ant:AntChoroplethMap x:Name="RevenueMap" Height="320"
                                      LowColor="#E6F0FF" HighColor="#1677FF"
                                      StrokeThickness="1" ShowLabel="True"
                                      LegendTitle="营收（万元）" Format="{}{0:#,0} 万" />

                <!-- 自定义：LowColor/HighColor 换色阶，ShowLegend="False" 隐藏图例，
                     MapPadding 控制留白，LabelMinArea 控制小区域是否标注
                     后台：RevenueMap.GeoJson = json; RevenueMap.Data = regions; -->
                """),

            ["CaseCategory"] = new("CaseCategory",
                "复合视图对应 AntComboChart：面积 + 多柱 + 多线同屏，参考线 / 区间 / 标注点都在控件内，图例可点击开关系列。",
                """
                var chart = new AntComboChart
                {
                    Height = 320,
                    XField = "date",
                    ColumnFields = "pv,uv",
                    LineFields = "rate",
                    AreaField = "trend",
                    StackColumns = false,
                    Smooth = true,
                    MarkLineValue = 500,                     // 水平参考线
                    MarkLineLabel = "预警线",
                    MarkAreaFrom = 300, MarkAreaTo = 450,    // 目标区间
                    MarkAreaLabel = "目标区间",
                    MarkPoint = ComboMarkPoint.Max,          // 峰值标注
                    LegendToggle = true,
                    ShowTooltip = true,
                    LeftAxisTitle = "访问量",
                    RightAxisTitle = "转化率"
                };
                chart.Data = rows;
                """,
                """
                <ant:AntComboChart x:Name="OpsCombo" Height="320"
                                   XField="date"
                                   ColumnFields="pv,uv" LineFields="rate" AreaField="trend"
                                   Smooth="True" MarkLineValue="500" MarkLineLabel="预警线"
                                   MarkAreaFrom="300" MarkAreaTo="450" MarkAreaLabel="目标区间"
                                   MarkPoint="Max" LegendToggle="True" ShowTooltip="True"
                                   LeftAxisTitle="访问量" RightAxisTitle="转化率" />

                <!-- 后台：OpsCombo.Data = rows; -->
                """)
        };

        /// <summary>按图表页的大类顺序返回全部用法示例。</summary>
        public static IEnumerable<ChartUsageSample> All()
        {
            foreach (var name in Order)
            {
                if (Map.TryGetValue(name, out var sample))
                {
                    yield return sample;
                }
            }
        }
    }
}
