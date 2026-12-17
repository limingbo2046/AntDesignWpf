# 八、组件代码调用示例（C#）

本文给每个已实现组件一段 **C# 直接调用**示例：构造控件、设置关键属性、绑定数据、订阅事件或运行时改值。XAML 声明式写法见 [`06-component-usage.md`](06-component-usage.md)，完整属性与枚举见 [`07-api-reference.md`](07-api-reference.md)。

约定：

- 示例默认已合并 `AntDesign.Wpf` 主题资源，并已 `using AntDesign.Wpf;`、`using System.Windows;`、`using System.Windows.Controls;`。
- 用 `new` 构造的控件可以直接加进任意 `Panel.Children`；用 `x:Name` 取到的控件，写法相同。
- 事件处理器里的 `_` 是省略参数名的占位写法，实际项目按需要命名。

---

## 8.1 通用

### Button 按钮

```csharp
var save = new Button { Content = "保存" };
Ant.SetVariant(save, ButtonVariant.Primary);
Ant.SetIsLoading(save, false);
Ant.SetIsDanger(save, false);

save.Click += (_, _) =>
{
    // 点击后进入加载态，异步任务结束后复原
    Ant.SetIsLoading(save, true);
};
```

### Button.Group 按钮组

```csharp
var group = new AntButtonGroup { Compact = true, Spacing = 0 };
group.Children.Add(new Button { Content = "上一页" });
group.Children.Add(new Button { Content = "下一页" });
group.Children.Add(new Button { Content = "末页" });
```

### Icon 图标

```csharp
var icon = new AntIcon
{
    Icon = "HomeOutlined",
    IsSpin = true,
    Rotate = 0,
    TwoToneColor = System.Windows.Media.Brushes.DodgerBlue
};

// 运行时换图标、停转
icon.Icon = "CheckCircleOutlined";
icon.IsSpin = false;
```

### Typography 排版

```csharp
var text = new AntText
{
    Text = "这是一段说明文字",
    Type = TextType.Secondary,
    IsStrong = true,
    IsEllipsis = true,
    MaxRows = 2
};

var link = new AntLink { Text = "查看详情" };
link.IsUnderline = false;
```

### FloatButton 悬浮按钮

```csharp
var fab = new AntFloatButton
{
    Icon = "PlusOutlined",
    Description = "新建",
    Shape = FloatButtonShape.Square,
    Variant = FloatButtonVariant.Primary
};
fab.Click += (_, _) => { /* 新建 */ };

var fabGroup = new AntFloatButtonGroup { Orientation = Orientation.Vertical, Spacing = 8 };
fabGroup.Children.Add(new AntFloatButton { Icon = "PhoneOutlined" });
fabGroup.Children.Add(new AntFloatButton { Icon = "MailOutlined" });
```

### BackTop 回到顶部

```csharp
var backTop = new AntBackTop
{
    Target = ContentScroll,          // 页面里的 ScrollViewer
    VisibilityDistance = 200         // 滚动超过 200px 才出现
};

// 手动滚回顶部
ContentScroll.ScrollToTop();
```

### Divider 分割线

```csharp
var divider = new AntDivider
{
    Text = "分组标题",
    TextPlacement = DividerTextPlacement.Left,
    IsDashed = true
};

var vertical = new AntDivider { Orientation = Orientation.Vertical };
```

### Space 间距

```csharp
var space = new AntSpace
{
    Orientation = Orientation.Horizontal,
    Spacing = 8,
    Wrap = true,
    Align = VerticalAlignment.Center
};
space.Children.Add(new Button { Content = "确认" });
space.Children.Add(new Button { Content = "取消" });
```

### Flex 弹性布局

```csharp
var flex = new AntFlexPanel
{
    Direction = AntFlexDirection.Row,
    Justify = AntFlexJustify.SpaceBetween,
    Align = AntFlexAlign.Center,
    Gap = 12,
    Wrap = true
};
flex.Children.Add(new Button { Content = "左" });
flex.Children.Add(new Button { Content = "右" });
```

---

## 8.2 布局

### Grid 栅格 / Layout 布局

```csharp
var grid = new Grid();
grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(200) });

var content = new Border { Child = new TextBlock { Text = "主内容" } };
Grid.SetColumn(content, 0);
Grid.SetColumnSpan(content, 1);
grid.Children.Add(content);

var layout = new AntLayout();
var header = new Border { Height = 56, Child = new TextBlock { Text = "页头" } };
AntLayout.SetDock(header, AntLayoutDock.Top);
layout.Children.Add(header);
```

### Splitter 分隔面板

```csharp
var splitter = new AntSplitter { Orientation = Orientation.Horizontal };
splitter.Children.Add(new Border { Child = new TextBlock { Text = "左" } });
splitter.Children.Add(new Border { Child = new TextBlock { Text = "右" } });
```

### Masonry 瀑布流

```csharp
var masonry = new AntMasonry { Columns = 3, Gap = 12 };
foreach (var height in new[] { 120, 180, 90, 150, 200 })
{
    masonry.Children.Add(new Border { Height = height, Child = new TextBlock { Text = $"{height}px" } });
}
```

### Window 主窗体

```csharp
var window = new AntWindow
{
    Title = "我的应用",
    Width = 1200,
    Height = 800,
    BrandText = "Ant Design · WPF",
    LogoText = "A"
};
window.ToggleMaximize();
window.Show();
```

---

## 8.3 导航

### Anchor 锚点

```csharp
var anchor = new AntAnchor();
anchor.Links = new[]
{
    new AntAnchorLink("基础", "section-basic"),
    new AntAnchorLink("进阶", "section-advanced")
};
// 锚点链接由 ItemsControl 承载，滚动位置由 AntAnchor 自动联动
```

### Dropdown 下拉菜单

```csharp
var dropdown = new AntDropdown
{
    Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom,
    ItemsSource = new[]
    {
        new AntMenuItem { Text = "编辑", Key = "edit" },
        new AntMenuItem { Text = "复制", Key = "copy" },
        new AntMenuItem { Text = "删除", Key = "delete" }
    },
    Content = new Button { Content = "更多操作" }
};

dropdown.ItemSelected += (_, _) => { /* 读取当前选项后分派命令 */ };
```

### Menu 菜单

```csharp
var menu = new AntMenu
{
    Width = 240,
    ItemsSource = new[]
    {
        new AntMenuItem { Text = "总览", Icon = "HomeOutlined", Key = "overview" },
        new AntMenuItem { Text = "组件库", Icon = "FileOutlined", Key = "components" },
        new AntMenuItem { Text = "关于", Icon = "InfoCircleOutlined", Key = "about" }
    },
    SelectedIndex = 0
};

menu.SelectionChanged += (_, _) =>
{
    var item = menu.SelectedItem as AntMenuItem;
    // item?.Key 承担路由
};
```

### Pagination 分页

```csharp
var pager = new AntPagination
{
    Total = 486,
    PageSize = 20,
    PageIndex = 1
};

// 代码翻页；页码变化后自行重新取数
pager.PageIndex = 3;
var totalPages = pager.PageCount;
```

### Steps 步骤条

```csharp
var steps = new AntSteps
{
    Current = 1,
    Orientation = Orientation.Horizontal,
    ItemsSource = new[]
    {
        new AntStepItem { Title = "填写信息", Description = "基础资料" },
        new AntStepItem { Title = "确认", Description = "核对内容" },
        new AntStepItem { Title = "完成", Description = "提交成功" }
    }
};

steps.Current = 2;   // 运行时推进
```

### Tabs 标签页

```csharp
var tabs = new TabControl();
tabs.Items.Add(new TabItem { Header = "基础", Content = new TextBlock { Text = "基础内容" } });
tabs.Items.Add(new TabItem { Header = "高级", Content = new TextBlock { Text = "高级内容" } });
tabs.SelectedIndex = 0;

tabs.SelectionChanged += (_, _) =>
{
    // 按 tabs.SelectedIndex 切换数据源
};
```

### Breadcrumb 面包屑

```csharp
var breadcrumb = new AntBreadcrumb { Separator = ">" };
breadcrumb.ItemsSource = new[]
{
    new AntBreadcrumbItem { Content = "首页" },
    new AntBreadcrumbItem { Content = "组件" },
    new AntBreadcrumbItem { Content = "面包屑" }
};
```

### Segmented 分段控制器

```csharp
var segmented = new AntSegmented
{
    SelectedIndex = 0,
    ItemsSource = new[] { "列表", "卡片", "表格" }
};

segmented.SelectionChanged += (_, _) =>
{
    var mode = segmented.SelectedItem as string;
    // 按 mode 切换视图
};
```

---

## 8.4 数据录入

### Input 输入框

```csharp
var input = new TextBox { Width = 240 };
Ant.SetPlaceholder(input, "请输入用户名");
Ant.SetStatus(input, Status.Error);

// 运行时切换校验态
Ant.SetStatus(input, Status.Success);

var password = new PasswordBox { Width = 240 };
Ant.SetPlaceholder(password, "请输入密码");
```

### InputNumber 数字输入

```csharp
var number = new AntInputNumber
{
    Value = 12,
    Minimum = 0,
    Maximum = 100,
    Step = 1,
    Precision = 0
};

number.Value = 30;   // 代码改值
```

### AutoComplete 自动完成

```csharp
var auto = new AntAutoComplete
{
    Width = 240,
    Placeholder = "搜索组件",
    Options = new[] { "Button", "Input", "Select", "Table" }
};
auto.TextEdited += (_, text) => { /* 按输入过滤候选 */ };
auto.Committed += (_, text) => { /* 选中或回车提交 */ };
```

### Cascader 级联选择

```csharp
var cascader = new AntCascader
{
    Placeholder = "请选择地区",
    ItemsSource = BuildRegionTree()
};
// 读取选中结果
var value = cascader.SelectedValue;
var path = cascader.SelectedPathText;
```

### Checkbox / Radio / Switch

```csharp
var check = new CheckBox { Content = "同意协议", IsChecked = true };
check.Checked += (_, _) => { /* 开启提交按钮 */ };
check.Unchecked += (_, _) => { /* 禁用提交按钮 */ };

var radio = new RadioButton { Content = "按月", IsChecked = true, GroupName = "cycle" };

var toggle = new ToggleButton { Content = "开关", IsChecked = true };
toggle.Checked += (_, _) => { /* 开启服务 */ };
toggle.Unchecked += (_, _) => { /* 关闭服务 */ };
```

### Select 选择器

```csharp
var select = new ComboBox
{
    Width = 240,
    ItemsSource = new[] { "北京", "上海", "广州", "深圳" },
    SelectedIndex = 0
};
Ant.SetPlaceholder(select, "请选择城市");

select.SelectionChanged += (_, _) =>
{
    var city = select.SelectedItem as string;
};
```

### DatePicker 日期选择

```csharp
var date = new AntDatePicker
{
    SelectedDate = DateTime.Today,
    Format = "yyyy-MM-dd",
    Placeholder = "请选择日期",
    MinDate = new DateTime(2020, 1, 1),
    MaxDate = new DateTime(2030, 12, 31)
};

var picked = date.SelectedDate;   // 代码读取选中值
```

### DateRangePicker 日期区间

```csharp
var range = new AntDateRangePicker
{
    StartDate = DateTime.Today,
    EndDate = DateTime.Today.AddDays(7),
    Format = "yyyy-MM-dd"
};
var start = range.StartDate;      // 代码读取区间
var end = range.EndDate;
```

### DatePicker 带时间 / RangePicker 带时间

```csharp
var dateTime = new AntDatePicker
{
    Picker = AntDatePickerType.Date,
    ShowTime = true,
    ShowSeconds = true,
    Format = "yyyy-MM-dd HH:mm:ss",
    SelectedDate = DateTime.Now
};

var rangeTime = new AntDateRangePicker
{
    Picker = AntDatePickerType.Date,
    ShowTime = true,
    ShowSeconds = true
};

var timeOnly = new AntTimePicker
{
    SelectedTime = new TimeSpan(9, 30, 0),
    Format = "HH:mm",
    MinuteStep = 5
};
```

### DatePicker / RangePicker 的尺寸、状态与外观

```csharp
date.Size = AntSize.Large;
date.Status = Status.Warning;
date.Variant = AntPickerVariant.Filled;

range.Size = AntSize.Small;
range.Status = Status.Error;
range.Variant = AntPickerVariant.Borderless;
```

### Form 表单

```csharp
var form = new AntForm { LabelWidth = 96, LabelPlacement = FormLabelPlacement.Left };

var userItem = new AntFormItem
{
    Label = "用户名",
    Required = true,
    HelpText = "4-16 个字符"
};
userItem.Content = new TextBox();
Ant.SetPlaceholder((TextBox)userItem.Content, "请输入用户名");

var emailItem = new AntFormItem
{
    Label = "邮箱",
    ValidateStatus = Status.Error,
    HelpText = "邮箱格式不正确"
};
emailItem.Content = new TextBox { Text = "abc@" };

form.Items.Add(userItem);
form.Items.Add(emailItem);
```

### Mentions 提及

```csharp
var mentions = new AntMentions
{
    Width = 280,
    Suggestions = new[] { "张三", "李四", "王五" }
};
Ant.SetPlaceholder(mentions, "输入 @ 提及成员");

// 读取输入文本，按 @ 片段自行匹配 Suggestions
var mentionText = mentions.Text;
```

### Rate 评分

```csharp
var rate = new AntRate
{
    Count = 5,
    Value = 4,
    IsReadOnly = false
};

rate.Value = 4.5;   // 代码设分
```

### Slider 滑动条

```csharp
var slider = new Slider
{
    Minimum = 0,
    Maximum = 100,
    Value = 40,
    TickFrequency = 5,
    IsSnapToTickEnabled = true,
    Width = 240
};

slider.ValueChanged += (_, e) => { /* e.NewValue */ };
```

### Transfer 穿梭框

```csharp
var transfer = new AntTransfer
{
    ItemsSource = people,
    SourceTitle = "待选",
    TargetTitle = "已选",
    ShowSearch = true,
    ListHeight = 240
};

transfer.TransferChanged += (_, e) =>
{
    // e.TargetKeys 为右侧结果
};
```

### TreeSelect 树选择

```csharp
var treeSelect = new AntTreeSelect
{
    ItemsSource = BuildTree(),
    Placeholder = "请选择部门",
    ShowSearch = true,
    TreeCheckable = true,
    MaxTagCount = 3
};

treeSelect.SelectionChanged += (_, e) => { /* e.SelectedValue */ };
treeSelect.SetCheckedValues(new[] { "dev", "qa" });
```

### Upload 上传

```csharp
var upload = new AntUpload
{
    Multiple = true,
    Filter = "文本文件|*.txt;*.md",
    Text = "点击或拖拽文件到此区域"
};

upload.FilesSelected += (_, _) =>
{
    foreach (var file in upload.Files)
    {
        // file.Name / file.SizeText / file.FullPath
    }
};

upload.Clear();   // 清空待上传列表
```

### ColorPicker 颜色选择

```csharp
var colorPicker = new AntColorPicker
{
    SelectedColor = System.Windows.Media.Colors.DodgerBlue,
    Format = AntColorFormat.Hex,
    AllowAlpha = true,
    ShowText = true,
    Mode = AntColorPickerMode.Both
};

// 读取当前颜色
var current = colorPicker.SelectedColor;
var text = colorPicker.Text;
```

---

## 8.5 数据展示

### Avatar 头像

```csharp
var avatar = new AntAvatar
{
    Content = "豆",
    AvatarSize = 40,
    Shape = AvatarShape.Square,
    Background = System.Windows.Media.Brushes.MediumPurple
};
```

### Tag 标签

```csharp
var tag = new AntTag
{
    Content = "已上线",
    Color = TagColor.Success,
    IsClosable = true,
    Size = AntSize.Small
};
tag.Closed += (_, _) => { /* 记录移除 */ };
```

### Badge 徽标

```csharp
var badge = new AntBadge
{
    Count = 12,
    MaxCount = 99,
    Content = new Button { Content = "消息" }
};

badge.Count = 0;          // 运行时清零
badge.Dot = true;         // 切换为小圆点
```

### Calendar 日历

```csharp
var calendar = new AntCalendar
{
    SelectedDate = DateTime.Today,
    Mode = CalendarMode.Month,
    ShowLunar = true
};

calendar.SelectedDateChanged += (_, e) => { /* e.Date */ };
calendar.DateCellRender = date => date.Day % 5 == 0
    ? new Border { Child = new TextBlock { Text = "休" } }
    : null;
```

### Card 卡片

```csharp
var card = new AntCard
{
    Header = "卡片标题",
    Extra = new Button { Content = "编辑" },
    IsHoverable = true,
    IsBordered = true,
    CardSize = AntSize.Small
};

card.Content = new TextBlock { Text = "卡片内容", TextWrapping = TextWrapping.Wrap };
```

### Carousel 走马灯

```csharp
var carousel = new AntCarousel
{
    AutoPlay = true,
    Interval = 4000,
    Effect = CarouselEffect.ScrollX,
    DotPosition = CarouselDotPosition.Bottom
};

carousel.Items.Add(new Border { Height = 200, Child = new TextBlock { Text = "第 1 页" } });
carousel.Items.Add(new Border { Height = 200, Child = new TextBlock { Text = "第 2 页" } });

carousel.SelectedIndex = 1;
```

### Collapse 折叠面板

```csharp
var collapse = new AntCollapse
{
    Accordion = true,
    IsBordered = true,
    ItemsSource = new[]
    {
        new AntCollapsePanel { Header = "第一项", Content = new TextBlock { Text = "内容一" } },
        new AntCollapsePanel { Header = "第二项", Content = new TextBlock { Text = "内容二" } }
    }
};

if (collapse.Items[0] is AntCollapsePanel first)
{
    first.IsExpanded = true;
}
```

### Descriptions 描述列表

```csharp
var descriptions = new AntDescriptions
{
    Title = "用户信息",
    ColumnCount = 2,
    IsBordered = true,
    Layout = DescriptionsLayout.Horizontal,
    ItemsSource = new[]
    {
        new AntDescriptionItem { Label = "姓名", Value = "张三" },
        new AntDescriptionItem { Label = "部门", Value = "研发部" },
        new AntDescriptionItem { Label = "邮箱", Value = "zhangsan@example.com", Span = 2 }
    }
};
```

### Statistic 统计数值

```csharp
var statistic = new AntStatistic
{
    Title = "月度活跃",
    Value = 128456,
    Precision = 0,
    Prefix = "",
    Suffix = "人",
    IsLoading = true
};

statistic.Value = 128900;   // 运行时刷新
statistic.IsLoading = false;
```

### Table 表格 / List 列表

```csharp
var table = new AntTable
{
    ItemsSource = rows,
    AutoGenerateColumns = false,
    TableSize = AntSize.Large,   // large 64/56（默认）、middle 52/48、small 40/40
    IsBordered = true,
    IsStriped = true,
    ShowSelectionColumn = true,
    ShowExpandColumn = true,
    EmptyText = "暂无数据",
    IsLoading = false
};

var name = new DataGridTextColumn
{
    Header = "姓名",
    Binding = new Binding(nameof(Person.Name)),
    Width = new DataGridLength(1, DataGridLengthUnitType.Star)
};
AntTable.SetColumnMinWidth(name, 110);
AntTable.SetColumnEllipsis(name, true);
AntTable.SetColumnAlign(name, AntTableColumnAlign.Left);
table.Columns.Add(name);

table.SelectionChanged += (_, _) =>
{
    var selected = table.SelectedItems.Cast<Person>().ToList();
};
table.SelectAllRows();      // 全选
table.ClearSelection();     // 清空
table.IsLoading = true;     // 加载遮罩
```

> antd 6.x 已标注 List 废弃，本库不再扩展；列表需求直接用 `AntTable`（继承 `DataGrid`）或 `AntListy`。

### Timeline 时间轴

```csharp
var timeline = new AntTimeline
{
    Mode = TimelineMode.Left,
    ItemsSource = new[]
    {
        new AntTimelineItem { Label = "2026-12-01", Content = "创建项目", Status = Status.Success },
        new AntTimelineItem { Label = "2026-12-05", Content = "完成设计" },
        new AntTimelineItem { Label = "2026-12-10", Content = "发布上线" }
    },
    HasPending = true,
    PendingText = "等待验收"
};
```

### Empty 空状态

```csharp
var empty = new AntEmpty
{
    Description = "暂无数据",
    IsSmall = true
};

// 自定义操作区
empty.Content = new Button { Content = "新建一条" };
```

### Tooltip 文字提示

```csharp
var tooltip = new AntTooltip
{
    Title = "这里是提示内容",
    Placement = AntTooltipPlacement.Right,
    ShowArrow = true,
    Delay = 100,
    Content = new Button { Content = "悬停查看" }
};
```

### Image 图片

```csharp
var image = new AntImage
{
    Source = new BitmapImage(new Uri("pack://application:,,,/Images/demo.png")),
    Width = 240,
    CornerRadius = new CornerRadius(6),
    Preview = true,
    Alt = "示例图片"
};

image.PreviewVisible = true;   // 代码方式打开预览
```

### Result 结果页

```csharp
var result = new AntResult
{
    Status = ResultStatus.Success,
    Title = "提交成功",
    SubTitle = "工单已进入处理队列，可在消息中心查看进度。",
    Content = new Button { Content = "返回列表" }
};
```

### Popover 气泡卡片

```csharp
var popover = new AntPopover
{
    Title = "筛选条件",
    PopoverContent = new StackPanel
    {
        Children =
        {
            new CheckBox { Content = "仅显示未完成" },
            new CheckBox { Content = "仅显示我负责的" }
        }
    },
    Placement = AntPopoverPlacement.Bottom,
    Trigger = TriggerMode.Click
};

popover.IsOpen = true;
```

### ScrollBar 滚动条

```csharp
// 全局样式已由主题接管，代码只需保证 ScrollViewer 允许滚动
ScrollViewer.SetVerticalScrollBarVisibility(ContentScroll, ScrollBarVisibility.Auto);
ScrollViewer.SetHorizontalScrollBarVisibility(ContentScroll, ScrollBarVisibility.Disabled);

// 代码滚动
ContentScroll.ScrollToVerticalOffset(0);
```

### QRCode 二维码

```csharp
var qr = new AntQRCode
{
    Value = "https://example.com/invite?code=ABC123",
    Size = 160,
    ErrorLevel = QrErrorLevel.Q,
    IsBordered = true,
    IconSize = 36
};

qr.Status = QRCodeStatus.Expired;   // 切换为过期遮罩
qr.Refresh += (_, _) => { qr.Value = RefreshToken(); };
```

### Tour 漫游引导

```csharp
var tour = new AntTour
{
    IsOpen = true,
    Current = 0,
    ShowMask = true,
    Steps = new[]
    {
        new AntTourStep("第一步", "从这里开始", btnCreate),
        new AntTourStep("第二步", "查看结果", listView)
    }
};

tour.StepChanged += (_, index) => { /* 同步外部状态 */ };
tour.Finished += (_, _) => { /* 引导结束 */ };
```

### Tree 树

```csharp
var tree = new AntTree
{
    IsCheckable = true,
    ShowLine = true,
    IsBlockNode = true,
    ItemsSource = BuildTree()
};

tree.ItemMoved += (_, e) => { /* e.Item / e.Target / e.Position */ };

// 代码搜索
tree.SearchValue = "设计";
```

---

## 8.6 反馈

### Alert 警告提示

```csharp
var alert = new AntAlert
{
    Type = AlertType.Warning,
    Title = "存储空间不足",
    Description = "剩余空间低于 10%，请及时清理。",
    ShowIcon = true,
    IsClosable = true,
    CloseText = "知道了"
};

alert.Closed += (_, _) => { /* 记录用户关闭 */ };
```

### Message 全局提示

```csharp
MessageService.Show("保存成功", AlertType.Success);
MessageService.Show("正在同步数据", AlertType.Info);
MessageService.Show("网络不稳定", AlertType.Warning);
MessageService.Show("提交失败，请重试", AlertType.Error);

// 关闭当前全部消息
MessageService.CloseAll();
```

### Notification 通知提醒

```csharp
NotificationService.Show(
    "构建完成",
    "AntDesign.Wpf 已生成，0 错误。",
    AlertType.Success,
    durationMs: 4200,
    closable: true);
```

### Modal 对话框

```csharp
var modal = new AntModal
{
    Title = "确认发布",
    IsOpen = true,
    DialogWidth = 520,
    ShowMask = true,
    CloseOnMaskClick = false,
    Footer = new StackPanel
    {
        Orientation = Orientation.Horizontal,
        Children =
        {
            new Button { Content = "取消" },
            new Button { Content = "发布" }
        }
    }
};

modal.IsOpen = false;   // 代码关闭
```

### Drawer 抽屉

```csharp
var drawer = new AntDrawer
{
    Title = "编辑资料",
    IsOpen = true,
    Placement = DrawerPlacement.Right,
    DrawerWidth = 420,
    ShowMask = true,
    Extra = new Button { Content = "保存" }
};

drawer.Content = new TextBox { Text = "抽屉内容" };
```

### Popconfirm 气泡确认

```csharp
var confirm = new AntPopconfirm
{
    Title = "确认删除该记录？",
    Description = "删除后不可恢复。",
    OkText = "删除",
    CancelText = "取消",
    OkDanger = true,
    Placement = System.Windows.Controls.Primitives.PlacementMode.Top,
    Content = new Button { Content = "删除" }
};

confirm.Confirmed += (_, _) => { /* 执行删除 */ };
confirm.Canceled += (_, _) => { /* 取消 */ };
```

### Progress 进度条

```csharp
var progress = new AntProgress
{
    Type = AntProgressType.Line,
    Value = 60,
    StrokeWidth = 8,
    ShowInfo = true,
    Status = AntProgressStatus.Active
};

progress.Value = 100;
progress.Status = AntProgressStatus.Success;

var circle = new AntProgress
{
    Type = AntProgressType.Circle,
    Value = 72,
    Size = AntProgressSize.Small,
    InfoType = AntProgressInfoType.Inner,
    StrokeColor = System.Windows.Media.Brushes.MediumPurple
};
```

### Skeleton 骨架屏

```csharp
var skeleton = new AntSkeleton
{
    Loading = true,
    ShowAvatar = true,
    ShowTitle = true,
    Rows = 4,
    IsActive = true
};

// 数据到齐后切回真实内容
skeleton.Loading = false;
skeleton.Content = new TextBlock { Text = "真实内容" };
```

### Spin 加载中

```csharp
var spin = new AntSpin
{
    IsSpinning = true,
    Tip = "正在加载…",
    SpinSize = SpinSize.Large,
    Delay = 200
};

spin.IsSpinning = false;   // 结束后停止
```

### Watermark 水印

```csharp
var watermark = new AntWatermark
{
    WatermarkText = "内部资料",
    WatermarkFontSize = 16,
    WatermarkRotate = -22,
    WatermarkGap = 100,
    WatermarkOpacity = 0.18,
    Content = new TextBlock { Text = "受控内容区域" }
};
```

---

## 8.7 其他

### BorderBeam 边框流光

```csharp
var beam = new AntBorderBeam
{
    CornerRadius = new CornerRadius(12),
    Padding = new Thickness(24),
    Duration = 6,
    LineWidth = 2,
    Count = 2,
    Size = 120,

    Reverse = true
};

beam.Child = new TextBlock { Text = "被强调的容器内容" };

// 渐变停靠点：Percent 使用 0~100 输入区间
beam.ColorStops = new[]
{
    new AntBorderBeamColorStop { Color = Color.FromRgb(0x16, 0x77, 0xFF), Percent = 0 },
    new AntBorderBeamColorStop { Color = Color.FromRgb(0x72, 0x2E, 0xD1), Percent = 44 },
    new AntBorderBeamColorStop { Color = Color.FromRgb(0xFF, 0x85, 0xC0), Percent = 100 }
};

// 逐条配置：长度优先于 Count，未设置字段继承外层
beam.Items = new[]
{
    new AntBorderBeamItem { Size = 80 },
    new AntBorderBeamItem { Color = Brushes.MediumPurple, Size = 120, LineWidth = 3, Outset = 2 }
};

beam.IsPlaying = false;    // 冻结在当前位置
beam.BeamOpacity = 0.2;    // 只调暗流光，不影响内容
```
```

### Affix 固钉

```csharp
var affix = new AntAffix
{
    OffsetTop = 16,
    Content = new Button { Content = "固定在顶部" }
};

// 固钉位置由滚动容器自动计算，无需手动刷新
```






