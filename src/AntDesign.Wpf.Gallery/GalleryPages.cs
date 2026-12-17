using System;
using System.Windows.Controls;

namespace AntDesign.Wpf.Gallery
{
    /// <summary>
    /// Gallery 的页面目录：标题、副标题、页面工厂与整站截图文件名都收敛在这里。
    /// MainWindow 只负责宿主与导航，页面在首次进入时才创建。
    /// </summary>
    internal static class GalleryPages
    {
        public const int Overview = 0;
        public const int General = 1;
        public const int Layout = 2;
        public const int Navigation = 3;
        public const int DataEntry = 4;
        public const int DataDisplay = 5;
        public const int Feedback = 6;
        public const int Other = 7;
        public const int Gauge = 8;
        public const int Chart = 9;
        public const int Count = 10;

        public static readonly string[] Titles =
        {
            "总览", "通用", "布局", "导航", "数据录入", "数据展示", "反馈", "其他", "仪表", "图表"
        };

        /// <summary>副标题与页面实际章节一一对应。</summary>
        public static readonly string[] Subtitles =
        {
            "Ant Design 设计语言在 WPF 上的实现",
            "Button、Icon、Typography、Divider、Space、FloatButton、BackTop",
            "Flex、Grid、Layout、主窗体、Splitter、Masonry",
            "Anchor、Dropdown、Menu、Pagination、Steps、Tabs、Breadcrumb、Segmented",
            "AutoComplete、Cascader、Checkbox、ColorPicker、DatePicker、Form、Input、InputNumber、Mentions、Radio、Rate、Select、Slider、Switch、TimePicker、Transfer、TreeSelect、Upload",
            "20 个组件按 antd 官方侧栏顺序排列：Avatar → Tree；List 已废弃，不再实现",
            "Alert、Drawer、Message、Modal、Notification、Popconfirm、Progress、Result、Skeleton、Spin、Watermark",
            "BorderBeam、Affix",
            "Gauge（圆形仪表）：指针、刻度、量程与缓动；Clock（工业电子时钟）：七段数码管、日期与星期；FlipClock（翻页时钟）：分片卡片逐秒翻落",
            "Line（折线图）：折线 / 平滑 / 阶梯 / 变宽、面积、多系列、线型、框选、点击取值、缺失值、归一化、分段与阈值、末端标注与标注、滑块；Column（柱状图）：基础、分组、堆叠、百分比、柱宽、背景柱、按值着色、区间柱、转化率、连接带、区间标注、滑块与滚动、立体柱、图片图例、图标轴标签；Bar（条形图）：分组、堆叠、百分比、背景条、区间条、空心、转化率、倒影、纵向滚动；Area（面积图）：直线 / 平滑 / 阶梯、渐变、堆叠、百分比、流图、区间；Pie（饼图）：环图、玫瑰、四分之一圆、圆角、蜘蛛标签；Scatter（散点 / 气泡）：按类着色、大小映射、多形状、单变量抖动、趋势线；Funnel（漏斗）：金字塔、横向、镜像对比；Heatmap（热力图）：方块 / 圆点、按值缩放；Histogram（直方图）：自动分箱、分组堆叠；Liquid（水波图）：圆 / 矩形 / 水滴、流动波；Gauge（仪表盘）：指针 / 圆点标记；Radar（雷达图）：多边形 / 圆形网格、平滑、分层底色；RadialBar（玉珏图）：底轨、按值着色、堆叠；Waterfall（瀑布图）：分色增减、连接线；Bullet（子弹图）：分档区间、目标线、纵向；BidirectionalBar（对称条形图）；DualAxes（双轴图）：柱 + 折线、堆叠、平滑；Tiny（迷你图）：面积 / 折线 / 柱 / 进度条 / 进度环、参考线；Treemap、Sunburst、CirclePacking（层次矩形 / 旭日 / 圆形打包）；Sankey（桑基图）；WordCloud（词云）；Venn（韦恩图）；Box / Violin（箱线 / 小提琴）；Stock（K 线与均线）"
        };

        /// <summary>整站截图的首屏文件名，与 docs/images 一一对应。</summary>
        public static readonly string[] ShotNames =
        {
            "01-overview", "02-general", "02a-layout", "03-navigation",
            "04-data-entry", "05-data-display", "06-feedback", "07-other", "08-gauge", "09-charts"
        };

        public static UserControl Create(int index) => index switch
        {
            Overview => new Pages.OverviewPage(),
            General => new Pages.GeneralPage(),
            Layout => new Pages.LayoutPage(),
            Navigation => new Pages.NavigationPage(),
            DataEntry => new Pages.DataEntryPage(),
            DataDisplay => new Pages.DataDisplayPage(),
            Feedback => new Pages.FeedbackPage(),
            Other => new Pages.OtherPage(),
            Gauge => new Pages.GaugePage(),
            Chart => new Pages.ChartPage(),
            _ => throw new ArgumentOutOfRangeException(nameof(index), index, "页面序号超出范围")
        };
    }
}

