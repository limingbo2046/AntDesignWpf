using System;
using System.Collections.Generic;
using System.Linq;

namespace AntDesign.Wpf.Gallery.Controls
{
    /// <summary>
    /// 一段组件用法示例：C# 与 XAML 成对提供，供 Gallery 以可复制代码块展示。
    /// <para>A usage sample for one component: a C# snippet paired with an equivalent XAML snippet.</para>
    /// </summary>
    public sealed class UsageSample
    {
        public UsageSample(string key, string title, string cs, string xaml)
        {
            Key = key;
            Title = title;
            Cs = cs;
            Xaml = xaml;
        }

        /// <summary>控件在命名空间内的短名（即去掉 Ant 前缀的类名，如 Alert / ProgressRing）。</summary>
        public string Key { get; }

        /// <summary>展示标题，例如 "AntAlert 警告提示"。</summary>
        public string Title { get; }

        /// <summary>C# 用法片段。</summary>
        public string Cs { get; }

        /// <summary>等价 XAML 片段。</summary>
        public string Xaml { get; }
    }

    /// <summary>
    /// 全库用法示例登记表：键为控件短名（去掉 Ant 前缀），Gallery 各页按小节内出现的控件自动取用。
    /// <para>Registry of usage samples keyed by control short name; gallery pages look them up by the controls they demo.</para>
    /// </summary>
    public static class UsageSamples
    {
        private static readonly Dictionary<string, UsageSample> Map =
            new Dictionary<string, UsageSample>(StringComparer.OrdinalIgnoreCase)
            {
                // ---------------- 通用 General ----------------
                ["Button"] = new("Button", "Button 按钮（原生控件 + antd 隐式样式）", """
                    var button = new Button { Content = "主要按钮" };
                    Ant.SetVariant(button, ButtonVariant.Primary);   // Outlined / Dashed / Text / Link
                    button.Click += (_, _) => { /* 点击处理 */ };
                    """, """
                    <!-- xmlns:ant="clr-namespace:AntDesign.Wpf;assembly=AntDesign.Wpf" -->
                    <Button Content="主要按钮" ant:Ant.Variant="Primary" />
                    <Button Content="危险按钮" ant:Ant.IsDanger="True" />
                    """),

                ["ButtonGroup"] = new("ButtonGroup", "AntButtonGroup 按钮组", """
                    var group = new AntButtonGroup();
                    group.Children.Add(new Button { Content = "左" });
                    group.Children.Add(new Button { Content = "中" });
                    group.Children.Add(new Button { Content = "右" });
                    """, """
                    <ant:AntButtonGroup>
                        <Button Content="左" />
                        <Button Content="中" />
                        <Button Content="右" />
                    </ant:AntButtonGroup>
                    """),

                ["Icon"] = new("Icon", "AntIcon 图标", """
                    var icon = new AntIcon
                    {
                        Icon = "HomeOutlined",
                        Rotate = 0,
                        IsSpin = false
                    };
                    """, """
                    <ant:AntIcon Icon="HomeOutlined" />
                    <ant:AntIcon Icon="LoadingOutlined" IsSpin="True" />
                    """),

                ["Text"] = new("Text", "AntText 文本", """
                    var text = new AntText
                    {
                        Text = "次要文本",
                        Type = TextType.Secondary,
                        IsStrong = true,
                        IsCopyable = true
                    };
                    """, """
                    <ant:AntText Text="次要文本" Type="Secondary" IsStrong="True" />
                    <ant:AntText Text="可复制" IsCopyable="True" />
                    <ant:AntText Text="超出省略" IsEllipsis="True" MaxRows="2" />
                    """),

                ["Link"] = new("Link", "AntLink 链接", """
                    var link = new AntLink { Text = "查看文档" };
                    """, """
                    <ant:AntLink Text="查看文档" />
                    """),

                ["Space"] = new("Space", "AntSpace 间距", """
                    var space = new AntSpace
                    {
                        Orientation = Orientation.Horizontal,
                        Spacing = 12,
                        Wrap = true
                    };
                    space.Children.Add(new Button { Content = "上一步" });
                    space.Children.Add(new Button { Content = "下一步" });
                    """, """
                    <ant:AntSpace Spacing="12" Wrap="True">
                        <Button Content="上一步" />
                        <Button Content="下一步" />
                    </ant:AntSpace>
                    """),

                ["Divider"] = new("Divider", "AntDivider 分割线", """
                    var divider = new AntDivider
                    {
                        Text = "分割线",
                        TextPlacement = DividerTextPlacement.Center,
                        IsDashed = true
                    };
                    """, """
                    <ant:AntDivider Text="分割线" TextPlacement="Center" IsDashed="True" />
                    """),

                ["FloatButton"] = new("FloatButton", "AntFloatButton 悬浮按钮", """
                    var fab = new AntFloatButton
                    {
                        Icon = "PlusOutlined",
                        Shape = FloatButtonShape.Circle,
                        Description = "新建"
                    };
                    """, """
                    <ant:AntFloatButton Icon="PlusOutlined" Shape="Circle" Description="新建" />
                    """),

                ["FloatButtonGroup"] = new("FloatButtonGroup", "AntFloatButtonGroup 悬浮按钮组", """
                    var group = new AntFloatButtonGroup();
                    group.Children.Add(new AntFloatButton { Icon = "FileTextOutlined" });
                    group.Children.Add(new AntFloatButton { Icon = "FolderOutlined" });
                    """, """
                    <ant:AntFloatButtonGroup>
                        <ant:AntFloatButton Icon="FileTextOutlined" />
                        <ant:AntFloatButton Icon="FolderOutlined" />
                    </ant:AntFloatButtonGroup>
                    """),

                // ---------------- 布局 Layout ----------------
                ["FlexPanel"] = new("FlexPanel", "AntFlexPanel 弹性布局", """
                    var flex = new AntFlexPanel
                    {
                        Direction = AntFlexDirection.Row,
                        Justify = AntFlexJustify.SpaceBetween,
                        Align = AntFlexAlign.Center,
                        Gap = 12
                    };
                    """, """
                    <ant:AntFlexPanel Direction="Row" Justify="SpaceBetween" Align="Center" Gap="12" />
                    """),

                ["Layout"] = new("Layout", "AntLayout 布局容器", """
                    var layout = new AntLayout();
                    layout.Children.Add(new Border { Height = 56 });   // 顶栏
                    """, """
                    <ant:AntLayout Dock="Top">
                        <Border Height="56" />
                    </ant:AntLayout>
                    """),

                ["Masonry"] = new("Masonry", "AntMasonry 瀑布流", """
                    var masonry = new AntMasonry { Columns = 3, Gap = 12 };
                    masonry.Children.Add(new TextBlock { Text = "卡片 1" });
                    masonry.Children.Add(new TextBlock { Text = "卡片 2" });
                    """, """
                    <ant:AntMasonry Columns="3" Gap="12">
                        <TextBlock Text="卡片 1" />
                        <TextBlock Text="卡片 2" />
                    </ant:AntMasonry>
                    """),

                ["Splitter"] = new("Splitter", "AntSplitter 分割面板", """
                    var splitter = new AntSplitter
                    {
                        Orientation = Orientation.Horizontal,
                        BarSize = 4,
                        ResetOnDoubleClick = true
                    };
                    splitter.Children.Add(new AntSplitterPanel { Size = 240 });
                    splitter.Children.Add(new AntSplitterPanel());
                    """, """
                    <ant:AntSplitter Orientation="Horizontal" BarSize="4">
                        <ant:AntSplitterPanel Size="240" MinSize="160" />
                        <ant:AntSplitterPanel />
                    </ant:AntSplitter>
                    """),

                // ---------------- 导航 Navigation ----------------
                ["Menu"] = new("Menu", "AntMenu 导航菜单", """
                    var menu = new AntMenu { Width = 240, SelectedIndex = 0 };
                    menu.Items.Add(new AntMenuItem { Text = "仪表盘", Icon = "HomeOutlined", Key = "dashboard" });
                    menu.Items.Add(new AntMenuItem { Text = "组件库", Icon = "FileOutlined", Key = "components" });
                    """, """
                    <ant:AntMenu Width="240" SelectedIndex="0">
                        <ant:AntMenuItem Text="仪表盘" Icon="HomeOutlined" Key="dashboard" />
                        <ant:AntMenuItem Text="组件库" Icon="FileOutlined" Key="components" />
                    </ant:AntMenu>
                    """),

                ["Breadcrumb"] = new("Breadcrumb", "AntBreadcrumb 面包屑", """
                    var crumb = new AntBreadcrumb { Separator = "/" };
                    crumb.Items.Add("首页");
                    crumb.Items.Add("组件");
                    crumb.Items.Add("面包屑");
                    """, """
                    <ant:AntBreadcrumb Separator="/">
                        <ant:AntBreadcrumbItem Content="首页" />
                        <ant:AntBreadcrumbItem Content="组件" />
                        <ant:AntBreadcrumbItem Content="面包屑" />
                    </ant:AntBreadcrumb>
                    """),

                ["Dropdown"] = new("Dropdown", "AntDropdown 下拉菜单", """
                    var dropdown = new AntDropdown
                    {
                        ItemsSource = new[] { "编辑", "复制", "删除" },
                        Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom
                    };
                    dropdown.Content = new Button { Content = "更多操作" };
                    """, """
                    <ant:AntDropdown Placement="Bottom">
                        <ant:AntDropdown.ItemsSource>
                            <x:Array Type="{x:Type sys:String}">
                                <sys:String>编辑</sys:String>
                                <sys:String>复制</sys:String>
                            </x:Array>
                        </ant:AntDropdown.ItemsSource>
                        <Button Content="更多操作" />
                    </ant:AntDropdown>
                    """),

                ["Pagination"] = new("Pagination", "AntPagination 分页", """
                    var pager = new AntPagination
                    {
                        Total = 200,
                        PageSize = 10,
                        PageIndex = 1
                    };
                    pager.PageChanged += (_, _) => { /* 翻页后重新取数 */ };
                    """, """
                    <ant:AntPagination Total="200" PageSize="10" PageIndex="1" />
                    """),

                ["Segmented"] = new("Segmented", "AntSegmented 分段控制器", """
                    var segmented = new AntSegmented
                    {
                        ItemsSource = new[] { "日", "周", "月" },
                        SelectedIndex = 0,
                        Block = false
                    };
                    """, """
                    <ant:AntSegmented SelectedIndex="0">
                        <sys:String>日</sys:String>
                        <sys:String>周</sys:String>
                        <sys:String>月</sys:String>
                    </ant:AntSegmented>
                    """),

                ["Steps"] = new("Steps", "AntSteps 步骤条", """
                    var steps = new AntSteps { Current = 1, Orientation = Orientation.Horizontal };
                    steps.Items.Add(new AntStepItem { Title = "创建项目", Description = "填写名称与描述", Status = StepStatus.Finish });
                    steps.Items.Add(new AntStepItem { Title = "配置环境", Description = "选择主题与依赖", Status = StepStatus.Process });
                    """, """
                    <ant:AntSteps Current="1" Orientation="Horizontal">
                        <ant:AntStepItem Title="创建项目" Description="填写名称与描述" Status="Finish" />
                        <ant:AntStepItem Title="配置环境" Description="选择主题与依赖" Status="Process" />
                    </ant:AntSteps>
                    """),

                ["Anchor"] = new("Anchor", "AntAnchor 锚点", """
                    var anchor = new AntAnchor { OffsetTop = 64, Direction = Orientation.Vertical };
                    anchor.Items.Add(new AntAnchorLink("基础用法", targetPanel));
                    """, """
                    <ant:AntAnchor OffsetTop="64" Direction="Vertical">
                    </ant:AntAnchor>
                    """),

                // ---------------- 数据展示 DataDisplay ----------------
                ["Avatar"] = new("Avatar", "AntAvatar 头像", """
                    var avatar = new AntAvatar
                    {
                        Content = "豆",
                        AvatarSize = 40,
                        Shape = AvatarShape.Square
                    };
                    """, """
                    <ant:AntAvatar Content="豆" AvatarSize="40" Shape="Square" />
                    <ant:AntAvatar Icon="UserOutlined" Shape="Circle" />
                    """),

                ["AvatarGroup"] = new("AvatarGroup", "AntAvatarGroup 头像组", """
                    var group = new AntAvatarGroup { MaxCount = 3, Overlap = 8 };
                    group.Items.Add(new AntAvatar { Content = "A" });
                    group.Items.Add(new AntAvatar { Content = "B" });
                    """, """
                    <ant:AntAvatarGroup MaxCount="3" Overlap="8">
                        <ant:AntAvatar Content="A" />
                        <ant:AntAvatar Content="B" />
                    </ant:AntAvatarGroup>
                    """),

                ["Badge"] = new("Badge", "AntBadge 徽标数", """
                    var badge = new AntBadge
                    {
                        Count = 12,
                        MaxCount = 99,
                        Status = BadgeStatus.Success,
                        StatusText = "运行中"
                    };
                    """, """
                    <ant:AntBadge Count="12" MaxCount="99" />
                    <ant:AntBadge Status="Success" StatusText="运行中" />
                    <ant:AntBadge Dot="True" />
                    """),

                ["Calendar"] = new("Calendar", "AntCalendar 日历", """
                    var calendar = new AntCalendar
                    {
                        SelectedDate = DateTime.Today,
                        Mode = AntDesign.Wpf.CalendarMode.Month,
                        ShowLunar = true,
                        Fullscreen = true
                    };
                    """, """
                    <ant:AntCalendar SelectedDate="2026-12-17" Mode="Month" ShowLunar="True" />
                    """),

                ["Card"] = new("Card", "AntCard 卡片", """
                    var card = new AntCard
                    {
                        Header = "卡片标题",
                        Extra = new Button { Content = "编辑" },
                        IsHoverable = true,
                        CardSize = AntSize.Small
                    };
                    card.Content = new TextBlock { Text = "卡片内容" };
                    """, """
                    <ant:AntCard Header="卡片标题" IsHoverable="True" CardSize="Small">
                        <TextBlock Text="卡片内容" />
                    </ant:AntCard>
                    """),

                ["Carousel"] = new("Carousel", "AntCarousel 走马灯", """
                    var carousel = new AntCarousel
                    {
                        AutoPlay = true,
                        Interval = 3000,               // 毫秒
                        ShowDots = true,
                        DotPosition = CarouselDotPosition.Bottom
                    };
                    carousel.Items.Add(new Border { Height = 160 });
                    """, """
                    <ant:AntCarousel AutoPlay="True" ShowDots="True" DotPosition="Bottom">
                        <Border Height="160" />
                    </ant:AntCarousel>
                    """),

                ["Collapse"] = new("Collapse", "AntCollapse 折叠面板", """
                    var collapse = new AntCollapse
                    {
                        Accordion = false,
                        IsBordered = true,
                        ExpandIconPosition = ExpandIconPosition.Start
                    };
                    collapse.Items.Add(new AntCollapsePanel { Header = "面板一", IsExpanded = true });
                    """, """
                    <ant:AntCollapse IsBordered="True" ExpandIconPosition="Start">
                        <ant:AntCollapsePanel Header="面板一" IsExpanded="True">
                            <TextBlock Text="面板一的内容" />
                        </ant:AntCollapsePanel>
                    </ant:AntCollapse>
                    """),

                ["Descriptions"] = new("Descriptions", "AntDescriptions 描述列表", """
                    var descriptions = new AntDescriptions
                    {
                        Title = "订单信息",
                        ColumnCount = 2,
                        Layout = DescriptionsLayout.Horizontal,
                        IsBordered = true
                    };
                    descriptions.Items.Add(new AntDescriptionItem { Label = "订单号", Value = "AD-20261201" });
                    """, """
                    <ant:AntDescriptions Title="订单信息" ColumnCount="2" Layout="Horizontal" IsBordered="True">
                        <ant:AntDescriptionItem Label="订单号" Value="AD-20261201" />
                    </ant:AntDescriptions>
                    """),

                ["Empty"] = new("Empty", "AntEmpty 空状态", """
                    var empty = new AntEmpty
                    {
                        Description = "暂无数据",
                        IsSmall = false
                    };
                    """, """
                    <ant:AntEmpty Description="暂无数据" />
                    """),

                ["Image"] = new("Image", "AntImage 图片", """
                    var image = new AntImage
                    {
                        Source = new BitmapImage(new Uri("pack://application:,,,/Assets/img-1.png")),
                        Width = 200,
                        Height = 125,
                        CornerRadius = new CornerRadius(6),
                        Preview = true      // 点击进入预览：缩放 / 旋转 / 还原 / Esc 关闭
                    };
                    """, """
                    <ant:AntImage Width="200" Height="125" CornerRadius="6" Preview="True" />
                    """),

                ["GifImage"] = new("GifImage", "AntGifImage GIF 动图", """
                    var gif = new AntGifImage
                    {
                        Source = new BitmapImage(new Uri("pack://application:,,,/Assets/anim-demo.gif")),
                        AutoPlay = true,
                        RepeatCount = 0
                    };
                    """, """
                    <ant:AntGifImage AutoPlay="True" Width="160" Height="120" />
                    """),

                ["Listy"] = new("Listy", "AntListy 虚拟列表", """
                    var list = new AntListy
                    {
                        Virtual = true,
                        ItemHeight = 64,
                        RowHoverable = true,
                        ItemsSource = rows
                    };
                    """, """
                    <ant:AntListy Virtual="True" ItemHeight="64" ItemsSource="{Binding Rows}" />
                    """),

                ["Popover"] = new("Popover", "AntPopover 气泡卡片", """
                    var popover = new AntPopover
                    {
                        Title = "标题",
                        PopoverContent = new TextBlock { Text = "气泡卡片内容" },
                        Placement = AntPopoverPlacement.Top,
                        Trigger = TriggerMode.Hover
                    };
                    """, """
                    <ant:AntPopover Title="标题" Placement="Top" Trigger="Hover">
                        <ant:AntPopover.PopoverContent>
                            <TextBlock Text="气泡卡片内容" />
                        </ant:AntPopover.PopoverContent>
                        <Button Content="悬停显示" />
                    </ant:AntPopover>
                    """),

                ["QRCode"] = new("QRCode", "AntQRCode 二维码", """
                    var qr = new AntQRCode
                    {
                        Value = "https://ant.design",
                        Size = 160,
                        Icon = new BitmapImage(new Uri("pack://application:,,,/Assets/logo.png")),
                        ErrorLevel = QrErrorLevel.H
                    };
                    """, """
                    <ant:AntQRCode Value="https://ant.design" Size="160" ErrorLevel="H" />
                    """),

                ["Statistic"] = new("Statistic", "AntStatistic 统计数值", """
                    var statistic = new AntStatistic
                    {
                        Title = "本月销售额",
                        Value = 128600,
                        Precision = 2,
                        Prefix = "¥",
                        Suffix = "元"
                    };
                    """, """
                    <ant:AntStatistic Title="本月销售额" Value="128600" Precision="2" Prefix="¥" Suffix="元" />
                    """),

                ["Table"] = new("Table", "AntTable 表格（含十万行虚拟化）", """
                    var table = new AntTable
                    {
                        ItemsSource = rows,
                        IsBordered = true,
                        IsStriped = true,
                        IsStickyHeader = true,
                        TableSize = AntSize.Middle,
                        EnableVirtualization = true   // 默认 true：行/列 Recycling 虚拟化，10 万行只实例化可视区域
                    };
                    table.Columns.Add(new DataGridTextColumn { Header = "订单号", Binding = new Binding("Id") });
                    table.Columns.Add(new DataGridTextColumn { Header = "金额", Binding = new Binding("Amount") });

                    // 自检：当前真正被实例化的行容器数量（远小于数据总量）
                    int realized = table.RealizedRowCount;
                    """, """
                    <ant:AntTable ItemsSource="{Binding Rows}" IsBordered="True" IsStriped="True"
                                  EnableVirtualization="True" Height="320">
                        <ant:AntTable.Columns>
                            <DataGridTextColumn Header="订单号" Binding="{Binding Id}" />
                            <DataGridTextColumn Header="金额" Binding="{Binding Amount}" />
                        </ant:AntTable.Columns>
                    </ant:AntTable>
                    """),

                ["Tag"] = new("Tag", "AntTag 标签", """
                    var tag = new AntTag
                    {
                        Content = "已完成",
                        Color = TagColor.Success,
                        IsClosable = true
                    };
                    tag.Closed += (_, _) => { /* 关闭处理 */ };
                    """, """
                    <ant:AntTag Content="已完成" Color="Success" IsClosable="True" />
                    <ant:AntTag Content="#f50" CustomColor="#f50" />
                    """),

                ["Timeline"] = new("Timeline", "AntTimeline 时间轴", """
                    var timeline = new AntTimeline { Mode = TimelineMode.Left };
                    timeline.Items.Add(new AntTimelineItem { Content = "创建服务", Time = "2026-12-01" });
                    timeline.Items.Add(new AntTimelineItem { Content = "初次发布", Time = "2026-12-05" });
                    """, """
                    <ant:AntTimeline Mode="Left">
                        <ant:AntTimelineItem Content="创建服务" Time="2026-12-01" />
                        <ant:AntTimelineItem Content="初次发布" Time="2026-12-05" />
                    </ant:AntTimeline>
                    """),

                ["Tooltip"] = new("Tooltip", "AntTooltip 文字提示", """
                    var tooltip = new AntTooltip
                    {
                        Title = "提示文字",
                        Placement = AntTooltipPlacement.Top,
                        Delay = 100,
                        ShowArrow = true
                    };
                    tooltip.Content = new Button { Content = "悬停查看" };
                    """, """
                    <ant:AntTooltip Title="提示文字" Placement="Top" Delay="100">
                        <Button Content="悬停查看" />
                    </ant:AntTooltip>
                    """),

                ["Tour"] = new("Tour", "AntTour 漫游引导", """
                    var tour = new AntTour { IsOpen = true, ShowMask = true, Current = 0 };
                    tour.Steps = new[]
                    {
                        new AntTourStep("编辑资料", "在这里修改客户名称与联系人。", target1),
                        new AntTourStep("导出数据", "把当前筛选结果导出为 CSV。", target2)
                    };
                    """, """
                    <ant:AntTour IsOpen="True" ShowMask="True" Current="0">
                        <!-- Steps 需在 C# 里用 AntTourStep(title, description, target) 赋值 -->
                    </ant:AntTour>
                    """),

                ["Tree"] = new("Tree", "AntTree 树形控件", """
                    var tree = new AntTree
                    {
                        IsCheckable = true,
                        ShowLine = true,
                        IsBlockNode = true,
                        ItemsSource = nodes
                    };
                    """, """
                    <ant:AntTree IsCheckable="True" ShowLine="True" ItemsSource="{Binding Nodes}" />
                    """),

                // ---------------- 数据录入 DataEntry ----------------
                ["Input"] = new("Input", "Input 输入框（原生控件 + antd 隐式样式）", """
                    var input = new TextBox
                    {
                        Width = 240,
                        Text = "默认内容"
                    };
                    input.KeyDown += (_, e) => { /* 回车提交 */ };
                    """, """
                    <TextBox Width="240" Text="默认内容" />
                    <TextBox Width="240" IsReadOnly="True" Text="只读" />
                    """),

                ["Select"] = new("Select", "Select 选择器（原生 ComboBox）", """
                    var select = new ComboBox
                    {
                        Width = 200,
                        ItemsSource = new[] { "选项一", "选项二", "选项三" },
                        SelectedIndex = 0
                    };
                    """, """
                    <ComboBox Width="200" SelectedIndex="0">
                        <sys:String>选项一</sys:String>
                        <sys:String>选项二</sys:String>
                    </ComboBox>
                    """),

                ["AutoComplete"] = new("AutoComplete", "AntAutoComplete 自动补全", """
                    var auto = new AntAutoComplete
                    {
                        Placeholder = "输入后自动补全",
                        Options = new[] { "AntDesign", "AntV", "AntGroup" },
                        MinimumPrefixLength = 1,
                        MaxSuggestions = 10
                    };
                    """, """
                    <ant:AntAutoComplete Placeholder="输入后自动补全" Text="Ant" />
                    """),

                ["Cascader"] = new("Cascader", "AntCascader 级联选择", """
                    var cascader = new AntCascader
                    {
                        Placeholder = "请选择地区",
                        ShowSearch = true,
                        AllowClear = true,
                        Separator = " / "
                    };
                    """, """
                    <ant:AntCascader Placeholder="请选择地区" ShowSearch="True" AllowClear="True" />
                    """),

                ["ColorPicker"] = new("ColorPicker", "AntColorPicker 颜色选择", """
                    var picker = new AntColorPicker
                    {
                        SelectedColor = Colors.DodgerBlue,
                        ShowText = true,
                        AllowAlpha = true
                    };
                    """, """
                    <ant:AntColorPicker SelectedColor="#1677FF" ShowText="True" AllowAlpha="True" />
                    """),

                ["DatePicker"] = new("DatePicker", "AntDatePicker 日期选择", """
                    var datePicker = new AntDatePicker
                    {
                        SelectedDate = DateTime.Today,
                        Format = "yyyy-MM-dd",
                        ShowToday = true,
                        AllowClear = true
                    };
                    """, """
                    <ant:AntDatePicker SelectedDate="2026-12-17" Format="yyyy-MM-dd" ShowToday="True" />
                    """),

                ["DateRangePicker"] = new("DateRangePicker", "AntDateRangePicker 范围选择", """
                    var range = new AntDateRangePicker
                    {
                        StartDate = DateTime.Today.AddDays(-7),
                        EndDate = DateTime.Today
                    };
                    """, """
                    <ant:AntDateRangePicker StartDate="2026-12-10" EndDate="2026-12-17" />
                    """),

                ["TimePicker"] = new("TimePicker", "AntTimePicker 时间选择", """
                    var timePicker = new AntTimePicker
                    {
                        SelectedTime = new TimeSpan(9, 30, 0),
                        Format = @"hh\:mm",
                        MinuteStep = 5
                    };
                    """, """
                    <ant:AntTimePicker SelectedTime="09:30" Format="hh\:mm" MinuteStep="5" />
                    """),

                ["Form"] = new("Form", "AntForm 表单", """
                    var form = new AntForm { LabelWidth = 96, LabelPlacement = FormLabelPlacement.Left };
                    form.Items.Add(new AntFormItem
                    {
                        Label = "客户名称",
                        Required = true,
                        Content = new TextBox { Text = "杭州云栖科技" }
                    });
                    """, """
                    <ant:AntForm LabelWidth="96" LabelPlacement="Left">
                        <ant:AntFormItem Label="客户名称" Required="True">
                            <TextBox Text="杭州云栖科技" />
                        </ant:AntFormItem>
                    </ant:AntForm>
                    """),

                ["InputNumber"] = new("InputNumber", "AntInputNumber 数字输入框", """
                    var number = new AntInputNumber
                    {
                        Value = 12,
                        Minimum = 1,
                        Maximum = 99,
                        Step = 1,
                        Precision = 0
                    };
                    """, """
                    <ant:AntInputNumber Value="12" Minimum="1" Maximum="99" Step="1" />
                    """),

                ["Mentions"] = new("Mentions", "AntMentions 提及", """
                    var mentions = new AntMentions
                    {
                        Suggestions = new[] { "张三", "李四", "王五" },
                    };
                    """, """
                    <ant:AntMentions Text="@张三" Width="260" />
                    """),

                ["Rate"] = new("Rate", "AntRate 评分", """
                    var rate = new AntRate { Count = 5, Value = 3, IsReadOnly = false };
                    rate.Value = 4;   // 外部直接赋值即可，控件内部会重绘
                    """, """
                    <ant:AntRate Count="5" Value="3" />
                    """),

                ["Radio"] = new("Radio", "Radio 单选框（原生控件 + antd 隐式样式）", """
                    var radio = new RadioButton { Content = "选项 A", IsChecked = true, GroupName = "demo" };
                    """, """
                    <RadioButton Content="选项 A" IsChecked="True" GroupName="demo" />
                    <RadioButton Content="选项 B" GroupName="demo" />
                    """),

                ["Slider"] = new("Slider", "Slider 滑动条（原生控件 + antd 隐式样式）", """
                    var slider = new Slider
                    {
                        Minimum = 0,
                        Maximum = 100,
                        Value = 40,
                        TickFrequency = 10,
                        IsSnapToTickEnabled = true
                    };
                    """, """
                    <Slider Minimum="0" Maximum="100" Value="40" TickFrequency="10" />
                    """),

                ["Switch"] = new("Switch", "Switch 开关（原生 ToggleButton + AntSwitch 样式）", """
                    var toggle = new System.Windows.Controls.Primitives.ToggleButton { Content = "开", IsChecked = true };
                    toggle.Style = (Style)toggle.FindResource("AntSwitch");
                    """, """
                    <ToggleButton Style="{StaticResource AntSwitch}" Content="开" IsChecked="True" />
                    """),

                ["Transfer"] = new("Transfer", "AntTransfer 穿梭框", """
                    var transfer = new AntTransfer
                    {
                        SourceTitle = "待选",
                        TargetTitle = "已选",
                        ShowSearch = true,
                        ItemsSource = rows
                    };
                    """, """
                    <ant:AntTransfer SourceTitle="待选" TargetTitle="已选" ShowSearch="True"
                                     ItemsSource="{Binding Rows}" />
                    """),

                ["TreeSelect"] = new("TreeSelect", "AntTreeSelect 树选择", """
                    var treeSelect = new AntTreeSelect
                    {
                        Placeholder = "请选择节点",
                        ShowSearch = true,
                        AllowClear = true,
                        ItemsSource = nodes
                    };
                    """, """
                    <ant:AntTreeSelect Placeholder="请选择节点" ShowSearch="True" ItemsSource="{Binding Nodes}" />
                    """),

                ["Upload"] = new("Upload", "AntUpload 上传", """
                    var upload = new AntUpload
                    {
                        Text = "点击或拖拽文件到此处",
                        Hint = "支持 png / jpg，单个不超过 5MB",
                        Multiple = true
                    };
                    """, """
                    <ant:AntUpload Text="点击或拖拽文件到此处" Hint="支持 png / jpg" Multiple="True" />
                    """),

                // ---------------- 反馈 Feedback ----------------
                ["Alert"] = new("Alert", "AntAlert 警告提示", """
                    var alert = new AntAlert
                    {
                        Title = "保存成功",
                        Description = "配置已同步到服务器。",
                        Type = AlertType.Success,
                        ShowIcon = true,
                        IsClosable = true
                    };
                    """, """
                    <ant:AntAlert Title="保存成功" Description="配置已同步到服务器。"
                                  Type="Success" ShowIcon="True" IsClosable="True" />
                    """),

                ["Message"] = new("Message", "Message 全局提示（静态服务）", """
                    MessageService.Show("已保存", AlertType.Success);   // 顶部居中，默认 2.6s 自动消失
                    MessageService.Show("网络异常，请重试", AlertType.Error);
                    """, """
                    <!-- 纯代码控件：XAML 里不声明，调用静态服务即可 -->
                    <!-- MessageService.Show("已保存", AlertType.Success); -->
                    """),

                ["Notification"] = new("Notification", "Notification 通知提醒框（静态服务）", """
                    NotificationService.Configure(NotificationPlacement.TopRight);   // 全局位置
                    NotificationService.Show("部署完成", "v1.4.2 已发布到生产环境。");
                    """, """
                    <!-- 纯代码控件：NotificationService.Show(...)；右上角堆叠，可配置位置与时长 -->
                    """),

                ["Modal"] = new("Modal", "AntModal 对话框", """
                    var modal = new AntModal
                    {
                        Title = "确认删除",
                        IsOpen = true,
                        ModalSize = ModalSize.Small,
                        ShowMask = true,
                        CloseOnMaskClick = true
                    };
                    modal.Footer = new StackPanel { Orientation = Orientation.Horizontal };
                    """, """
                    <ant:AntModal Title="确认删除" IsOpen="True" ModalSize="Small" ShowMask="True">
                        <TextBlock Text="删除后不可恢复，确定继续吗？" />
                    </ant:AntModal>
                    """),

                ["Drawer"] = new("Drawer", "AntDrawer 抽屉", """
                    var drawer = new AntDrawer
                    {
                        Title = "筛选条件",
                        IsOpen = true,
                        Placement = DrawerPlacement.Right,
                        DrawerWidth = 360
                    };
                    drawer.Content = new TextBlock { Text = "抽屉内容" };
                    """, """
                    <ant:AntDrawer Title="筛选条件" IsOpen="True" Placement="Right" DrawerWidth="360">
                        <TextBlock Text="抽屉内容" />
                    </ant:AntDrawer>
                    """),

                ["Popconfirm"] = new("Popconfirm", "AntPopconfirm 气泡确认框", """
                    var confirm = new AntPopconfirm
                    {
                        Title = "确认删除该条记录？",
                        OkText = "删除",
                        CancelText = "取消",
                        OkDanger = true
                    };
                    confirm.Content = new Button { Content = "删除" };
                    """, """
                    <ant:AntPopconfirm Title="确认删除该条记录？" OkText="删除" OkDanger="True">
                        <Button Content="删除" />
                    </ant:AntPopconfirm>
                    """),

                ["Progress"] = new("Progress", "AntProgress 进度条", """
                    var progress = new AntProgress
                    {
                        Type = AntProgressType.Line,
                        Value = 60,
                        ShowInfo = true,
                        StrokeWidth = 8,
                        Status = AntProgressStatus.Normal
                    };
                    """, """
                    <ant:AntProgress Type="Line" Value="60" StrokeWidth="8" ShowInfo="True" />
                    <ant:AntProgress Type="Circle" Value="70" Width="100" Height="100" />
                    """),

                ["ProgressRing"] = new("ProgressRing", "AntProgressRing 环形进度", """
                    var ring = new AntProgressRing
                    {
                        Value = 72,              // 0~100 整数百分比
                        StrokeThickness = 10,
                        ShowText = true
                    };
                    """, """
                    <ant:AntProgressRing Value="72" StrokeThickness="10" Width="120" Height="120" />
                    """),

                ["Result"] = new("Result", "AntResult 结果页", """
                    var result = new AntResult
                    {
                        Status = ResultStatus.Success,
                        Title = "组件库构建成功",
                        SubTitle = "耗时 42 秒，共产出 114 个控件。"
                    };
                    """, """
                    <ant:AntResult Status="Success" Title="组件库构建成功" SubTitle="耗时 42 秒。" />
                    """),

                ["Skeleton"] = new("Skeleton", "AntSkeleton 骨架屏", """
                    var skeleton = new AntSkeleton
                    {
                        Rows = 3,
                        ShowAvatar = true,
                        ShowTitle = true,
                        IsActive = true,
                        Loading = true
                    };
                    """, """
                    <ant:AntSkeleton Rows="3" ShowAvatar="True" IsActive="True" />
                    """),

                ["Spin"] = new("Spin", "AntSpin 加载中", """
                    var spin = new AntSpin
                    {
                        IsSpinning = true,
                        Tip = "正在加载…",
                        SpinSize = AntDesign.Wpf.SpinSize.Default
                    };
                    """, """
                    <ant:AntSpin IsSpinning="True" Tip="正在加载…" SpinSize="Default" />
                    """),

                ["Watermark"] = new("Watermark", "AntWatermark 水印", """
                    var watermark = new AntWatermark
                    {
                        WatermarkText = "AntDesign.Wpf",
                        WatermarkFontSize = 14,
                        WatermarkRotate = -20,
                        WatermarkGap = 80
                    };
                    """, """
                    <ant:AntWatermark WatermarkText="AntDesign.Wpf" WatermarkFontSize="14" WatermarkRotate="-20">
                        <TextBlock Text="被水印覆盖的内容" />
                    </ant:AntWatermark>
                    """),

                // ---------------- 仪表 Gauge ----------------
                ["Gauge"] = new("Gauge", "AntGauge 仪表盘", """
                    var gauge = new AntGauge
                    {
                        Value = 68,
                        Min = 0,
                        Max = 100,
                        Title = "CPU 使用率",
                        Suffix = "%",
                        ShowTicks = true,
                        TickCount = 10,
                        AnimateValue = true
                    };
                    """, """
                    <ant:AntGauge Value="68" Min="0" Max="100" Title="CPU 使用率" Suffix="%"
                                  ShowTicks="True" TickCount="10" />
                    """),

                ["IndustrialClock"] = new("IndustrialClock", "AntIndustrialClock 工业电子时钟", """
                    var clock = new AntIndustrialClock
                    {
                        ShowSeconds = true,
                        Is24Hour = true,
                        Glow = 0.6,                    // 辉光强度 0~1
                        Live = true
                    };
                    """, """
                    <ant:AntIndustrialClock ShowSeconds="True" Is24Hour="True" Glow="0.6" />
                    """),

                ["FlipClock"] = new("FlipClock", "AntFlipClock 翻页时钟", """
                    var flip = new AntFlipClock
                    {
                        ShowSeconds = true,
                        Is24Hour = true,
                        Live = true,
                        FlipDuration = 600             // 毫秒
                    };
                    """, """
                    <ant:AntFlipClock ShowSeconds="True" Is24Hour="True" Live="True" />
                    """),

                // ---------------- 其他 Other ----------------
                ["Affix"] = new("Affix", "AntAffix 固钉", """
                    var affix = new AntAffix { OffsetTop = 0 };
                    affix.Content = new Button { Content = "滚动时固定在顶部" };
                    """, """
                    <ScrollViewer Height="240">
                        <ant:AntAffix OffsetTop="0">
                            <Button Content="滚动时固定在顶部" />
                        </ant:AntAffix>
                    </ScrollViewer>
                    """),

                ["BorderBeam"] = new("BorderBeam", "AntBorderBeam 边框流光", """
                    var beam = new AntBorderBeam
                    {
                        Color = Brushes.DodgerBlue,
                        LineWidth = 2,
                        Duration = 4,                  // 秒
                        IsPlaying = true
                    };
                    """, """
                    <Border Height="120" CornerRadius="8">
                        <ant:AntBorderBeam Color="#1677FF" LineWidth="2" />
                    </Border>
                    """),

                ["ScrollProgressRing"] = new("ScrollProgressRing", "AntScrollProgressRing 滚动进度环", """
                    var ring = new AntScrollProgressRing
                    {
                        Progress = 0.35,          // 0~1，0 时不绘制
                        RingThickness = 4
                    };
                    """, """
                    <ant:AntScrollProgressRing Progress="0.35" Width="56" Height="56" RingThickness="4" />
                    """),
            };

        /// <summary>按控件短名取示例；找不到返回 false。</summary>
        public static bool TryGet(string key, out UsageSample sample)
        {
            if (string.IsNullOrEmpty(key)) { sample = null!; return false; }
            return Map.TryGetValue(key, out sample!);
        }

        /// <summary>全部示例，按登记顺序。</summary>
        public static IEnumerable<UsageSample> All() => Map.Values;

        /// <summary>已登记的示例数量。</summary>
        public static int Count => Map.Count;
    }
}
