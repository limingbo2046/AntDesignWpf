# 六、组件代码使用说明

本文面向库的使用者，给出每个已实现组件的**最小可运行用法**与关键属性。示例统一使用：

```xml
xmlns:ant="clr-namespace:AntDesign.Wpf;assembly=AntDesign.Wpf"
```

> 组件总览、实现状态与截图见 [`02-component-inventory.md`](02-component-inventory.md)，本文只讲怎么用。全部控件的属性、默认值、事件、方法与枚举见 [`07-api-reference.md`](07-api-reference.md)，每个控件的 C# 直接调用示例见 [`08-code-samples.md`](08-code-samples.md)。

---

## 0. 接入项目

### 0.1 引用与主题

```xml
<!-- App.xaml -->
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="pack://application:,,,/AntDesign.Wpf;component/Theme/AntDesignTheme.Light.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

```xml
<!-- 任意 Window / UserControl -->
<Window xmlns:ant="clr-namespace:AntDesign.Wpf;assembly=AntDesign.Wpf">
```

项目文件需引用库：

```xml
<ProjectReference Include="..\AntDesign.Wpf\AntDesign.Wpf.csproj" />
```

### 0.2 运行时换主题与主色

```csharp
using AntDesign.Wpf;

ThemeManager.UseDark();                  // 或 UseLight() / Toggle()
ThemeManager.SetPrimaryColor("#1677FF"); // 等价 ConfigProvider 的 colorPrimary
```

主题只替换 `Application.Resources` 中的字典，不会重建窗口；`ThemeChanged` 可用于同步自绘元素。

---

## 1. 通用

### Button 按钮

原生 `Button` 通过附加属性获得 antd 语义，不需要换控件类型。

```xml
<Button Content="主要按钮" ant:Ant.Variant="Primary" />
<Button Content="默认按钮" />
<Button Content="虚线按钮" ant:Ant.Variant="Dashed" />
<Button Content="文本按钮" ant:Ant.Variant="Text" />
<Button Content="链接按钮" ant:Ant.Variant="Link" />

<Button Content="危险按钮" ant:Ant.IsDanger="True" />
<Button Content="加载中" ant:Ant.IsLoading="True" />
<Button Content="带图标" ant:Ant.Icon="search" ant:Ant.IconPlacement="Left" />
<Button Content="通栏按钮" ant:Ant.IsBlock="True" />
<Button Content="圆形" ant:Ant.Shape="Circle" ant:Ant.Icon="plus" />
```

| 附加属性 | 取值 | 说明 |
| --- | --- | --- |
| `Ant.Variant` | `Primary` / `Dashed` / `Text` / `Link` / 缺省 | 按钮类型 |
| `Ant.ButtonSize` | `Large` / `Middle` / `Small` | 尺寸 |
| `Ant.IsDanger` | `bool` | 危险态 |
| `Ant.IsLoading` | `bool` | 加载态并禁用点击 |
| `Ant.Icon` / `Ant.IconPlacement` | 图标名 / `Left`、`Right` | 图标与位置 |
| `Ant.IsBlock` | `bool` | 撑满父容器 |
| `Ant.Shape` | `Circle` / `Round` | 形状 |
| `Ant.Ghost` | `bool` | 透明背景 |
| `Ant.Color` / `Ant.ColorVariant` | 颜色 / 变体 | 自定义色 |

**C# 调用**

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

```xml
<ant:AntButtonGroup>
    <Button Content="左" />
    <Button Content="中" ant:Ant.Variant="Primary" />
    <Button Content="右" />
</ant:AntButtonGroup>
```

`AntButtonGroup` 继承 `AntSpace`，默认 `Compact="True"`，子按钮自动拼接为一段。

**C# 调用**

```csharp
var group = new AntButtonGroup { Compact = true, Spacing = 0 };
group.Children.Add(new Button { Content = "上一页" });
group.Children.Add(new Button { Content = "下一页" });
group.Children.Add(new Button { Content = "末页" });
```

### Icon 图标

```xml
<ant:AntIcon Icon="home" />
<ant:AntIcon Icon="loading" IsSpin="True" />
<ant:AntIcon Icon="heart" TwoToneColor="#EB2F96" />
<ant:AntIcon Icon="setting" Rotate="90" />
```

图标名对应 antd 图标集（846 个），`IsSpin` 用于加载旋转，`Rotate` 为角度。

**C# 调用**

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

```xml
<ant:AntText Text="普通文本" />
<ant:AntText Text="次要文本" Type="Secondary" />
<ant:AntText Text="成功文本" Type="Success" />
<ant:AntText Text="警告文本" Type="Warning" />
<ant:AntText Text="危险文本" Type="Danger" />

<ant:AntText Text="加粗" IsStrong="True" />
<ant:AntText Text="斜体" IsItalic="True" />
<ant:AntText Text="下划线" IsUnderline="True" />
<ant:AntText Text="删除线" IsStrikethrough="True" />
<ant:AntText Text="代码" IsCode="True" />
<ant:AntText Text="键盘" IsKeyboard="True" />
<ant:AntText Text="标记" IsMark="True" />
<ant:AntText Text="可复制" IsCopyable="True" />
<ant:AntText Text="可编辑" IsEditable="True" />
<ant:AntText Text="单行省略的超长文本" IsEllipsis="True" />
```

`AntLink` 继承 `AntText`：

```xml
<ant:AntLink Text="查看详情" />
```

**C# 调用**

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

```xml
<ant:AntFloatButton Icon="plus" Description="新建" Shape="Square" />
<ant:AntFloatButton Icon="question" Variant="Primary" />
<ant:AntFloatButton Icon="download" ShowProgress="True" Progress="0.6" />
```

```xml
<ant:AntFloatButtonGroup Orientation="Vertical" Spacing="8">
    <ant:AntFloatButton Icon="phone" />
    <ant:AntFloatButton Icon="mail" />
</ant:AntFloatButtonGroup>
```

**C# 调用**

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

```xml
<ScrollViewer x:Name="ContentScroll" VerticalScrollBarVisibility="Auto">
    <Grid>
        <!-- 内容 -->
        <ant:AntBackTop Target="{Binding ElementName=ContentScroll}"
                        VisibilityDistance="240"
                        Icon="vertical-align-top" />
    </Grid>
</ScrollViewer>
```

`Target` 必须是 `ScrollViewer`；滚动超过 `VisibilityDistance` 后按钮淡入。

---

## 2. 布局

**C# 调用**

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

```xml
<ant:AntDivider />
<ant:AntDivider Text="分组标题" TextPlacement="Center" />
<ant:AntDivider Orientation="Vertical" />
<ant:AntDivider IsDashed="True" />
```

`Orientation="Vertical"` 时需给父容器明确高度。

**C# 调用**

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

```xml
<ant:AntSpace Orientation="Horizontal" Spacing="8" Wrap="True" Align="Center">
    <Button Content="确认" ant:Ant.Variant="Primary" />
    <Button Content="取消" />
</ant:AntSpace>
```

`Compact="True"` 会去掉相邻控件之间的圆角间隙。

**C# 调用**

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

```xml
<ant:AntFlexPanel Direction="Row" Justify="SpaceBetween" Align="Center"
                  Gap="12" Wrap="Wrap">
    <Button Content="左" />
    <Button Content="右" />
</ant:AntFlexPanel>
```

子元素可用附加属性单独控制：

```xml
<Button Content="自适应" ant:Ant.Grow="1" ant:Ant.Shrink="1" ant:Ant.Basis="0" />
```

`AntFlexPanel` 是 `Panel`，子元素按 Flexbox 规则测量与排列，详见 [`04-flexbox.md`](04-flexbox.md)。

**C# 调用**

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

### Grid 栅格 / Layout 布局

```xml
<ant:AntLayout>
    <Border ant:Ant.Dock="Top" Height="56">页头</Border>
    <Border ant:Ant.Dock="Left" Width="200">侧栏</Border>
    <Border ant:Ant.Dock="Bottom" Height="48">页脚</Border>
    <Border>主内容</Border>
</ant:AntLayout>
```

`AntLayout` 按 `Dock` 顺序分配剩余空间，语义接近 antd `Layout.Sider/Header/Footer/Content`。

栅格可直接使用 WPF `Grid` 的 `ColumnDefinitions` / `RowDefinitions`，主题已统一间距与背景令牌。

**C# 调用**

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

`AntSplitter` 是自定义 `Panel`，自绘分隔条（悬停/拖动变主题蓝并显示白色握把，锁定时画虚线），子项只能是 `AntSplitterPanel`。

```xml
<!-- 左右分割：左栏固定 180，可拖动范围 120–320，点把手可折叠 -->
<ant:AntSplitter Height="200">
    <ant:AntSplitterPanel Size="180" MinSize="120" MaxSize="320" Collapsible="True"
                         Background="{DynamicResource AntFillSecondaryBrush}" Content="左侧面板" />
    <ant:AntSplitterPanel Background="{DynamicResource AntFillSecondaryBrush}" Content="右侧面板" />
</ant:AntSplitter>

<!-- 上下分割：顶部固定 72 -->
<ant:AntSplitter Orientation="Vertical" Height="150">
    <ant:AntSplitterPanel Size="72" MinSize="40" MaxSize="120"
                         Background="{DynamicResource AntFillSecondaryBrush}" Content="顶部面板" />
    <ant:AntSplitterPanel Background="{DynamicResource AntFillSecondaryBrush}" Content="底部面板" />
</ant:AntSplitter>

<!-- 整组锁定：分隔条画虚线，不可拖动 -->
<ant:AntSplitter Height="80" Locked="True">
    <ant:AntSplitterPanel Size="180" Content="固定左栏" />
    <ant:AntSplitterPanel Content="固定右栏" />
</ant:AntSplitter>
```

`AntSplitter` 属性：

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Orientation` | `Orientation` | `Horizontal` | `Horizontal` 左右分割（竖分隔条），`Vertical` 上下分割（横分隔条） |
| `BarSize` | `double` | `8` | 分隔条粗细 |
| `Locked` | `bool` | `false` | 整组锁定，所有分隔条不可拖动并显示虚线 |
| `ResetOnDoubleClick` | `bool` | `true` | 双击分隔条恢复初始尺寸（对应 antd 6.3 双击重置） |

`AntSplitterPanel` 属性：

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Size` | `double` | `NaN` | 像素尺寸；`NaN` 表示与其它自动面板均分剩余空间 |
| `MinSize` / `MaxSize` | `double` | `0` / `+∞` | 拖拽与自动分配的下限、上限 |
| `IsResizable` | `bool` | `true` | 设 `false` 时相邻分隔条锁定（只锁一条边，区别于 `Locked`） |
| `Collapsible` | `bool` | `false` | 显示折叠把手，点击后折叠为 0 宽/高 |
| `IsCollapsed` | `bool` | `false` | 当前折叠状态，也可在代码中直接设置 |
| `Background` / `CornerRadius` | `Brush` / `double` | 空 / `6` | 面板底色与圆角 |

**受控尺寸**（对应 antd 的受控模式）——代码读取与设置各面板尺寸：

```csharp
// 读：任意时刻拿到当前像素尺寸快照
double[] sizes = Splitter.GetSizes();

// 写：直接指定各面板尺寸，NaN 表示该面板自动均分
Splitter.SetSizes(220, double.NaN, 260);

// 恢复：回到 XAML 中声明的初始尺寸，并展开所有折叠面板
Splitter.ResetSizes();

// 回调：拖拽结束 / 折叠 / SetSizes 后触发
Splitter.SizesChanged += (_, sizes) => StatusText.Text = string.Join(" / ", sizes.Select(s => $"{s:0}"));
```

拖拽时自动夹紧相邻两块的最小/最大尺寸；窗口缩放时自动均分项重新计算，固定项保持不变。

### Masonry 瀑布流

```xml
<ant:AntMasonry Columns="3" Gap="12">
    <Border Height="120" Background="#F5F5F5" />
    <Border Height="180" Background="#FAFAFA" />
    <Border Height="90"  Background="#F0F0F0" />
    <Border Height="150" Background="#EEEEEE" />
</ant:AntMasonry>
```

| 属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `Columns` | `int` | `3` | 列数，随可用宽度等比分列 |
| `Gap` | `double` | `12` | 列间与行间统一间距（像素） |

子元素按当前最短列依次放入，宽度由控件按 `Columns` 与 `Gap` 计算后下发；窗口缩放时重新测量并重排。`Gap` 是单一间距，不对应 antd 的 `gutter: [水平, 垂直]` 双值形式，需要横纵不同间距时在子项外边距上补差。

**C# 调用**

```csharp
var masonry = new AntMasonry { Columns = 3, Gap = 12 };
foreach (var height in new[] { 120, 180, 90, 150, 200 })
{
    masonry.Children.Add(new Border { Height = height, Child = new TextBlock { Text = $"{height}px" } });
}
```

### Window 主窗体

```xml
<ant:AntWindow LogoText="Ant" BrandText="Ant Design · WPF"
               Title="Navigation One"
               LogoMenuItems="{Binding MenuItems}"
               SelectedLogoMenuItem="总览">
    <Grid>
        <!-- 页面内容 -->
    </Grid>
</ant:AntWindow>
```

```csharp
public ObservableCollection<string> MenuItems { get; } = new()
{
    "总览", "通用", "布局", "导航", "数据录入", "数据展示", "反馈", "其他"
};
```

`AntWindow` 自带无边框标题栏、圆形 LOGO、左侧常驻菜单、最小化/最大化/关闭与四边缩放。`LogoMenuItems` 支持字符串集合，也可在模板中替换 `PART_LogoMenu` 的内容；点击 LOGO 只切换菜单显隐，不会因点击页面内容而收起。

---

## 3. 导航

### Anchor 锚点

```xml
<ant:AntAnchor x:Name="VerticalAnchor" OffsetTop="80" Direction="Vertical" />
```

```csharp
VerticalAnchor.Links = new[]
{
    new AntAnchorLink("何时使用", SectionWhen),
    new AntAnchorLink("代码演示", SectionDemo, 1)
};
```

`AntAnchorLink` 还支持 `Level`（层级缩进）、`TextMargin`、`LinkFontSize`，用于构造 antd 文档那种带层级的目录。

横向布局用 `Direction="Horizontal"`，锚点横排、指示条移到底部，`Level` 不再产生缩进：

```xml
<ant:AntAnchor x:Name="HorizontalAnchor" Direction="Horizontal" OffsetTop="8" />

<ScrollViewer x:Name="HorizontalScroll" Height="220" VerticalScrollBarVisibility="Auto">
    <StackPanel>
        <Border x:Name="SectionOverview" Height="220" />
        <Border x:Name="SectionMembers" Height="220" />
        <Border x:Name="SectionLog" Height="220" />
    </StackPanel>
</ScrollViewer>
```

```csharp
HorizontalAnchor.Links = new[]
{
    new AntAnchorLink("概览", SectionOverview),
    new AntAnchorLink("成员", SectionMembers),
    new AntAnchorLink("日志", SectionLog)
};
```

纵向与横向共用同一套跳转和高亮逻辑，只切换 `ItemsPanel` 方向、项模板与指示条位置。

| 属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `Links` | `IEnumerable` | `null` | `AntAnchorLink` 集合 |
| `OffsetTop` | `double` | `0` | 判定高亮时的顶部偏移 |
| `Direction` | `Orientation` | `Vertical` | `Vertical` 左侧竖线 / `Horizontal` 底部横线 |

`AntAnchorLink` 另有只读 `Level`（层级缩进）、`TextMargin`、`LinkFontSize`，构造时传 `(title, target)` 或 `(title, targetName)`；`IsActive` 由控件按滚动位置维护。链接目标优先用 `FrameworkElement.Target`，只有名称时按 `TargetName` 在同一个 `ScrollViewer` 内查找。

> 已知限制：`AntAnchor` 放在 `ScrollViewer` 内时 `ItemsPresenter` 高度可能只渲染一行。Gallery 右侧目录已改用自建 `PageAnchorHost`；在普通固定高度容器中使用不受影响。

### Dropdown 下拉菜单

```xml
<ant:AntDropdown Placement="Bottom" IsOpen="{Binding IsMenuOpen, Mode=TwoWay}">
    <Button Content="更多操作" />
    <ant:AntDropdown.ItemsSource>
        <x:Array Type="{x:Type ant:AntMenuItem}">
            <ant:AntMenuItem Text="编辑" />
            <ant:AntMenuItem Text="复制" />
            <ant:AntMenuItem Text="删除" />
        </x:Array>
    </ant:AntDropdown.ItemsSource>
</ant:AntDropdown>
```

内容区域是触发元素；`ItemsSource` 为菜单项集合，`Placement` 控制弹出方向。

**C# 调用**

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

```xml
<ant:AntMenu Width="240" SelectedIndex="0">
    <ant:AntMenuItem Text="总览" Icon="HomeOutlined" />
    <ant:AntMenuItem Text="组件库" Icon="FileOutlined" />
    <ant:AntMenuItem Text="关于" Icon="InfoCircleOutlined" />
</ant:AntMenu>
```

`AntMenu` 继承 `ListBox`，支持键盘选择与选中态；`SelectedIndex` 双向可绑，`AntMenuItem` 的 `Text` / `Icon` / `Key` 承载数据。

**C# 调用**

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

```xml
<ant:AntPagination PageIndex="1" PageSize="10" Total="128" />
```

`PageCount` / `Pages` 为只读派生值，可用于显示总页数。

**C# 调用**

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

```xml
<ant:AntSteps Current="1" Orientation="Horizontal">
    <ant:AntStepItem Title="填写信息" Description="基础资料" />
    <ant:AntStepItem Title="确认" Description="核对内容" />
    <ant:AntStepItem Title="完成" Description="提交成功" />
</ant:AntSteps>
```

`Current` 为当前步骤索引（从 0 开始）。

**C# 调用**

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

```xml
<TabControl>
    <TabItem Header="基础" />
    <TabItem Header="高级" />
</TabControl>
```

使用原生 `TabControl`，主题已覆盖下划线式标签头；需要数据驱动时绑定 `ItemsSource` 与 `AntTabItem`。

**C# 调用**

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

```xml
<ant:AntBreadcrumb Separator="/">
    <ant:AntBreadcrumbItem Content="首页" />
    <ant:AntBreadcrumbItem Content="组件" />
    <ant:AntBreadcrumbItem Content="按钮" ShowSeparator="False" />
</ant:AntBreadcrumb>
```

**C# 调用**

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

```xml
<ant:AntSegmented SelectedIndex="0">
    <ListBoxItem Content="列表" />
    <ListBoxItem Content="卡片" />
    <ListBoxItem Content="表格" />
</ant:AntSegmented>
```

继承 `ListBox`，默认单选；切换时读取 `SelectedIndex` 或 `SelectedItem`。所有分段控制器内置平移滑块：选中项切换时滑块以 300ms SineEase 横向或纵向滑到目标分段，不再瞬切。滑块外观可调：

```xml
<ant:AntSegmented ThumbBrush="#333333" ThumbCornerRadius="17" ThumbMargin="2" />
```

`ThumbBrush` 为滑块填充，默认主题主色；`ThumbCornerRadius` 为滑块圆角，胶囊形态建议设 `16`（与外层圆角 `18` 配合）——不要用 `999`，WPF 的 `Border.CornerRadius` 会按宽高分别裁切，长条项会变成橄榄形/椭圆；`ThumbMargin` 控制滑块相对分段项的内缩。

`IsVertical="True"` 改为纵向排列，配合图标可做工具栏式切换：

```xml
<ant:AntSegmented IsVertical="True" SelectedIndex="1" Width="64">
    <ant:AntIcon Icon="UnorderedListOutlined" FontSize="18" />
    <ant:AntIcon Icon="AppstoreOutlined" FontSize="18" />
</ant:AntSegmented>
```

纵向示例把轨道放进深色圆角卡片，选中项用浅灰浮起滑块和白色图标，与 antd 的 vertical / icon 用法一致。

`Shape="Round"` 把轨道和滑块变成胶囊形，适合尺寸切换和图标开关。每个分段项都可以直接放任意内容，用 `StackPanel` 组合头像、主标题和副标题即可实现自定义渲染：

```xml
<ant:AntSegmented SelectedIndex="1" Shape="Round">
    <ant:AntIcon Icon="SunOutlined" FontSize="18" />
    <ant:AntIcon Icon="MoonOutlined" FontSize="18" />
</ant:AntSegmented>
```

---

## 4. 数据录入

**C# 调用**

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

### Input 输入框

```xml
<TextBox ant:Ant.Placeholder="请输入用户名" Width="240" />
<PasswordBox ant:Ant.Placeholder="请输入密码" Width="240" />
<TextBox Text="错误内容" ant:Ant.Status="Error" Width="240" />
```

`Ant.Placeholder` 与 `Ant.Status`（`Error` / `Warning` / `Success`）由附加属性注入模板，三者只改 1px 描边颜色，背景不变：

| 形态 | 写法 | 表现 |
| --- | --- | --- |
| 基础 | `ant:Ant.Placeholder="请输入用户名"` | 空值显示占位灰字，hover 主色描边、聚焦主色描边 |
| 错误 / 警告 / 成功 | `ant:Ant.Status="Error"` | 描边分别转红（`#FF4D4F`）、橙（`#FAAD14`）、绿（`#52C41A`） |
| 禁用 | `IsEnabled="False"` | 灰底 `AntFillSecondaryBrush`、文字转灰，不能聚焦 |
| 只读 | `IsReadOnly="True"` | 外观不变，可选中复制但不能改 |
| 长度限制 | `MaxLength="10"` | 到上限后继续输入无效，不弹提示 |
| 多行 | `AcceptsReturn="True" TextWrapping="Wrap"` | 模板自动转成 `Padding=11,8`、`VerticalContentAlignment=Top`，`MinHeight=80` |

```xml
<TextBox Width="236" ant:Ant.Placeholder="请输入用户名" />
<TextBox Width="236" Text="ab" ant:Ant.Status="Error" />
<TextBox Width="236" Text="接近上限" ant:Ant.Status="Warning" />
<TextBox Width="236" Text="校验通过" ant:Ant.Status="Success" />
<TextBox Width="236" Text="只读内容" IsReadOnly="True" />
<TextBox Width="236" MaxLength="10" Text="最多十个字" />
<TextBox Width="548" Height="88" AcceptsReturn="True" TextWrapping="Wrap"
         ant:Ant.Placeholder="请输入描述" VerticalScrollBarVisibility="Auto" />
```

`IsEnabled="False"` 与 `IsReadOnly="True"` 是两件事：前者不可聚焦、不可选中，后者能选中复制但不能改。`Ant.Status` 是附加属性，所以原生 `TextBox` 不用换控件类型就带上状态。

**C# 调用**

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

```xml
<ant:AntInputNumber Value="3" Minimum="0" Maximum="99"
                    Step="1" DecimalPlaces="0" Width="160" />
```

| 属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `Value` | `double` | `0` | 当前值，双向绑定 |
| `Minimum` / `Maximum` | `double` | `0` / `100` | 越界会被夹回到边界 |
| `Step` | `double` | `1` | 步进按钮与键盘上下键的增量 |
| `DecimalPlaces` | `int` | `0` | 失焦时按此收敛小数位 |
| `Precision` | `int` | — | 计算精度，参与内部取整 |
| `Formatter` | `Func<double, string>` | `null` | 显示前格式化，如千分位 |
| `Parser` | `Func<string, double>` | `null` | 解析用户输入，与 Formatter 配对 |

```xml
<!-- 整数范围 + 夹取 -->
<ant:AntInputNumber Width="160" Value="3" Minimum="1" Maximum="20" />

<!-- 小数：步长 0.1，两位小数 -->
<ant:AntInputNumber Value="2.35" Minimum="0" Maximum="10" Step="0.1" DecimalPlaces="2" />
```

```csharp
// 千分位：显示 128,000，输入时把逗号去掉再解析
FormattedNumberDemo.Formatter = v => v.ToString("N0");
FormattedNumberDemo.Parser = s => double.TryParse(s.Replace(",", ""), out var v) ? v : 0;
```

`Formatter` / `Parser` 是委托，只能在代码里赋值，XAML 没有对应写法。

![数字输入与提及：范围 / 步长 / 千分位 / 边界 / 禁用](images/04s-inputnumber-mentions.png)

### AutoComplete 自动完成

```xml
<ant:AntAutoComplete Width="284"
                     Text="{Binding ComponentName, Mode=TwoWay}"
                     Options="{Binding ComponentOptions}"
                     Placeholder="输入 Button、Card、Input…"
                     MinimumPrefixLength="1"
                     FilterMode="Contains"
                     MaxSuggestions="8"
                     TextEdited="OnNameEdited"
                     Committed="OnNameCommitted" />
```

```csharp
private void OnNameCommitted(object? sender, string value)
{
    // 选中候选或回车提交（未选中任何候选时提交输入框里的自由文本）
    StatusText.Text = $"已提交：{value}";
}
```

| 属性 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `Text` | `string` | `""` | 输入内容，双向绑定 |
| `Options` | `IEnumerable` | `null` | 候选集合，元素按 `ToString()` 参与过滤与显示 |
| `FilterMode` | `AntAutoCompleteFilter` | `Contains` | `Contains` 包含匹配 / `StartsWith` 前缀匹配，均忽略大小写 |
| `MinimumPrefixLength` | `int` | `1` | 少于该长度不过滤（显示全部候选）；设 `0` 时聚焦即展开全部 |
| `Placeholder` | `string` | `请输入` | 空值时的占位文案 |
| `MaxSuggestions` | `int` | `8` | 浮层最多展示的候选条数 |
| `Placement` | `AntAutoCompletePlacement` | `Bottom` | 浮层方向：`Bottom` 向下弹出 / `Top` 向上弹出 |
| `PopupWidth` | `double` | `0` | 浮层宽度，`0` 表示至少与输入框同宽、内容更长时自动加宽；设成正数则固定该宽度 |
| `IsDropDownOpen` | `bool` | `false` | 浮层开关，可双向绑定 |
| `TextEdited` | 事件 | — | 输入内容变化，参数为当前文本 |
| `Committed` | 事件 | — | 选中候选或回车提交，参数为最终值 |

浮层最高 264px，超出滚动；候选行悬停用 `AntFillSecondaryBrush`、选中用 `AntPrimaryBgBrush`。输入框失焦（点到别处、切换窗口）会自动收起浮层，`Esc` 同样收起，`StaysOpen=False` 兜住点击外部。

#### 数据源与弹出位置

```csharp
// 1) 直接给字符串集合（元素按 ToString() 参与过滤和显示）
AutoCompleteDemo.Options = new List<string>
{
    "Button 按钮", "Card 卡片", "Input 输入框", "InputNumber 数字输入"
};

// 2) 也可以整体替换，切换数据集时同步清空文本
AutoCompleteBound.Options = FormDataset;
AutoCompleteBound.Text = string.Empty;

// 3) 设置浮层方向：向上弹出（默认向下）
AutoCompleteDemo.Placement = AntAutoCompletePlacement.Top;

// 4) 需要比输入框更宽的候选面板时
AutoCompleteDemo.PopupWidth = 360;
```

### Cascader 级联选择

```xml
<ant:AntCascader Width="260"
                 ItemsSource="{Binding RegionOptions}"
                 SelectedValue="{Binding Region, Mode=TwoWay}"
                 Placeholder="请选择地区"
                 Separator=" / " />
```

```csharp
public class RegionNode : AntCascaderOption
{
    public RegionNode(string label, string? value = null, IEnumerable<RegionNode>? children = null)
        : base(label, value, children) { }
}
```

`SelectedPathText` 为只读的完整路径文本，`HasValue` 只读、有选中值时为 `true`（模板据此露出清除按钮）。

#### 展开、取值与显示

| 属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `ExpandTrigger` | `AntCascaderExpandTrigger` | `Click` | `Click` 点父级展开 / `Hover` 鼠标移入即展开，叶子仍靠点击落值 |
| `ChangeOnSelect` | `bool` | `false` | `true` 时点父级也立刻写值，面板不收起，可继续下钻 |
| `DisplayMode` | `AntCascaderDisplay` | `Full` | `Full` 显示完整路径 / `Leaf` 只显示最后一级（`SelectedPathText` 仍是完整路径） |
| `ShowSearch` | `bool` | `false` | 面板顶部出现搜索框，输入后换成扁平结果（整条路径），最多 60 条，无结果提示“无匹配数据” |
| `AllowClear` | `bool` | `true` | 有值时触发区右侧露出 ×，点 × 清空且不展开 |
| `Separator` | `string` | `" / "` | 路径拼接符，也用于搜索结果 |
| `ColumnWidth` | `double` | `156` | 每列宽度 |
| `PopupMaxHeight` | `double` | `300` | 面板最大高度，超出内部滚动 |
| `Placement` | `PlacementMode` | `Bottom` | 浮层方向 |

搜索走的是整树遍历：命中节点会把「浙江 / 杭州 / 西湖区」这整条路径列出来，而不是只列叶子——因为父级命中时用户往往想看到它下面有哪些区。`ChangeOnSelect` 为真时父级本身也会出现在结果里。

#### 尺寸、状态与外观

| 属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `Size` | `AntSize` | `Middle` | 小 24 / 中 32 / 大 40，字号 12 / 14 / 16 |
| `Status` | `Status` | `Default` | `Error` / `Warning` / `Success` 只换 1px 描边颜色，不影响背景 |
| `Variant` | `AntPickerVariant` | `Outlined` | `Filled` 灰底无描边、`Borderless` 透明无描边 |

```xml
<ant:AntCascader Size="Small" Placeholder="小尺寸" />
<ant:AntCascader Status="Error" SelectedValue="xh" />
<ant:AntCascader Variant="Filled" SelectedValue="xh" />
<ant:AntCascader AllowClear="False" SelectedValue="xh" />
```

禁用项由数据侧控制：`AntCascaderOption.IsEnabled = false` 的那一项整体降到 45% 透明度且不响应点击，子级也不会展开。

#### 完整用法

```xml
<!-- 移入展开 + 点父级就写值 -->
<ant:AntCascader ItemsSource="{Binding RegionOptions}"
                 SelectedValue="{Binding Region, Mode=TwoWay}"
                 ExpandTrigger="Hover"
                 ChangeOnSelect="True"
                 Placeholder="请选择地区" />

<!-- 只显示末级 + 可搜索 + 小尺寸 + 错误态 -->
<ant:AntCascader ItemsSource="{Binding RegionOptions}"
                 DisplayMode="Leaf"
                 ShowSearch="True"
                 Size="Small"
                 Status="Error" />
```

```csharp
var roots = new List<AntCascaderOption>
{
    new("浙江", "zj", new[]
    {
        new AntCascaderOption("杭州", "hz", new[] { new("西湖区", "xh"), new("滨江区", "bj") }),
        new AntCascaderOption("宁波", "nb") { IsEnabled = false }   // 整枝不可选
    }),
    new("江苏", "js", new[] { new AntCascaderOption("南京", "nj", new[] { new("玄武区", "xw") }) })
};

cascader.ItemsSource = roots;
cascader.SelectedValue = "xh";              // 打开即定位到 浙江 / 杭州 / 西湖区
string path = cascader.SelectedPathText;    // 只读完整路径
```

`SelectedValue` 只写值、`SelectedPathText` 只读；两者都在选中后即时更新，外部改 `SelectedValue` 也会反查整条路径回填到输入框和展开面板。

### Checkbox / Radio / Switch

```xml
<CheckBox Content="同意协议" IsChecked="True" />
<RadioButton Content="选项 A" GroupName="demo" IsChecked="True" />
<RadioButton Content="选项 B" GroupName="demo" />
<ToggleButton Content="开关" IsChecked="True" />
```

使用原生控件并由主题提供 antd 外观；开关也可直接用 `CheckBox` 配合 `ToggleButton` 样式键。

Checkbox 支持三态：未选（`false`）、勾选（`true`）、半勾选（`null`，方框只描主色边、中间一个小实心方块）。`IsChecked` 是 `bool?`，赋 `null` 即进入半勾选，适合做「全选」父项：

```xml
<CheckBox x:Name="CheckAll" Content="全选" IsChecked="{x:Null}" />
<CheckBox x:Name="Apple" Content="Apple" IsChecked="True" />
```

```csharp
// 子项变化时回算父项：全勾→true，部分勾→null，全不勾→false
var count = new[] { Apple, Pear, Orange }.Count(c => c.IsChecked == true);
CheckAll.IsChecked = count == 0 ? false : count == 3 ? true : null;
```

半勾选的父项点一下会变成 `true`（等同全选），再点变 `false`（全不选），中间态只由绑定决定，不需要开 `IsThreeState`。

三种视觉状态都有对应的禁用样式：`IsEnabled="False"` 时文字变灰，未选保持灰色描边空框，已勾选换成灰底白勾（不再叠加透明度），半勾选是灰边加灰色小方块——分别由「禁用」触发器与两个 `MultiTrigger` 覆盖，和 antd 的 disabled 表现一致。

### Select 选择器

```xml
<ComboBox Width="240" SelectedIndex="0">
    <ComboBoxItem Content="选项一" />
    <ComboBoxItem Content="选项二" />
</ComboBox>
```

数据驱动时绑定 `ItemsSource` / `SelectedItem` / `DisplayMemberPath`。

| 形态 | 写法 | 表现 |
| --- | --- | --- |
| 基础单选 | `SelectedIndex="0"` | 选中项文本回填触发器，点候选即收起浮层 |
| 空态 | `SelectedIndex="-1"` | 触发区为空，只有占位或空白 |
| 禁用 | `IsEnabled="False"` | 保留选中值但不可展开 |
| 可编辑 | `IsEditable="True" IsTextSearchEnabled="True"` | 可直接输入，逐字跳到匹配候选 |
| 长列表 | `MaxDropDownHeight="180"` | 超出高度后浮层内部滚动 |

```xml
<ComboBox Width="220" SelectedIndex="0">
    <ComboBoxItem Content="企业级设计" />
    <ComboBoxItem Content="桌面端组件" />
</ComboBox>

<ComboBox Width="220" SelectedIndex="-1" />
<ComboBox Width="220" IsEditable="True" IsTextSearchEnabled="True" />
```

```csharp
// 取选中项文本；-1 即空态
var text = (combo.SelectedItem as ComboBoxItem)?.Content?.ToString();
combo.SelectedIndex = -1;   // 清空选择
```

### DatePicker 日期选择

```xml
<ant:AntDatePicker SelectedDate="{Binding Date, Mode=TwoWay}"
                   Format="yyyy-MM-dd"
                   Placeholder="请选择日期"
                   MinDate="2020-01-01"
                   MaxDate="2030-12-31" />
```

`SelectedDate` 为 `DateTime?`，清空选择时置 `null`。

`Picker` 决定取值粒度和面板形式，每种粒度只渲染自己的面板内容（表头、格子结构、面板宽度都独立），不共用一个混合面板：

| Picker | 面板 | 选中回填 | 默认显示 | 翻页步长 |
| --- | --- | --- | --- | --- |
| `Date`（默认） | 周一开头的月历，按当月实际跨周数排（一般 5 行） | 该天 | `yyyy-MM-dd` | 一个月 |
| `Week` | 月历左侧多一列周号，整行是一周（悬浮高亮、选中整行变主色） | 该周周一 | `yyyy-W周` | 一个月 |
| `Month` | 12 个月 | 该月 1 日 | `yyyy-MM` | 一年 |
| `Quarter` | Q1–Q4 | 该季度首日 | `yyyy-Qn` | 一年 |
| `Year` | 12 年一屏 | 该年 1 月 1 日 | `yyyy` | 12 年 |

```xml
<ant:AntDatePicker Picker="Week" Width="180" Placeholder="请选择周" />
<ant:AntDatePicker Picker="Quarter" Width="180" Placeholder="请选择季度" />
```

不写 `Format` 时按上表自动格式化；写了 `Format` 就用 `DateTime.ToString(format)`，周与季度这类没有现成格式符的粒度建议保留默认。`MinDate` / `MaxDate` 对五种粒度都生效，超出范围的格子会置灰不可点。

演示页里 DatePicker 是独立章节（不与 Input 同区块，18 个章节按 antd 侧栏字母序排列，它排在 ColorPicker 之后），右侧锚点里对应「DatePicker 日期选择」一条，点击直达；五种粒度同屏如下。

![五种粒度的日期选择](images/04g-date-picker-section.png)

![按周选择的日期面板](images/04e-date-picker-week.png)

**C# 调用**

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

开始日期和结束日期放在同一个触发器里，面板并排两个月，点第一下定起点、点第二下定终点，得到一段连续区间；两次点选之间鼠标经过的日期会实时预览这一段：从开始日期到鼠标所在日期整段用主题色填充，左右不留缝连成一条色带，只有首尾两天是圆角实心主色。

```xml
<ant:AntDateRangePicker StartDate="{Binding From, Mode=TwoWay}"
                        EndDate="{Binding To, Mode=TwoWay}"
                        Format="yyyy/MM/dd"
                        PlaceholderStart="开始日期"
                        PlaceholderEnd="结束日期"
                        MinDate="2020-01-01"
                        MaxDate="2030-12-31" />
```

| 行为 | 说明 |
| --- | --- |
| 打开 | 左侧月份对齐到已选的开始日期（没选就对齐当月），右侧是下一个月；已有区间时仍显示原值，但第一下点击就开始重选 |
| 第一次点击 | 记为新的开始日期并清掉结束日期（已有区间也是这个行为），面板不关，继续选结束日期 |
| 第二次点击 | 记为结束日期并关闭；若点的日期早于开始日期，两端自动交换 |
| 悬浮 | 已定起点未定终点时，鼠标所在日期到起点整段用主题色填充预览 |
| 清除 | 悬停触发器右侧出现 `×`，点击清空两端；两端都有值时再打开会从重新选起点开始 |
| 翻页 | `«` `»` 前后一年、`‹` `›` 前后一月，左右两块面板一起平移 |
| 今天 | 当天日期用主题色描一圈（选中态仍是实心主色），两块月历各自标记 |

`Picker` 也能换粒度，周 / 月 / 年区间共用同一个控件，只是面板换成对应格子、文本换成对应格式：

| Picker | 左侧面板 | 右侧面板 | 取值与显示 |
| --- | --- | --- | --- |
| `Date`（默认） | 当月月历 | 下个月 | 具体到天，`yyyy/MM/dd` |
| `Week` | 当月月历 | 下个月 | 点任意一天取整周，`yyyy-W周` |
| `Month` | 当年 12 个月 | 次年 12 个月 | 整月，`yyyy-MM` |
| `Quarter` | 当年 Q1–Q4 | 次年 Q1–Q4 | 整季，`yyyy-Qn` |
| `Year` | 12 年一屏 | 后 12 年 | 整年，`yyyy` |

```xml
<ant:AntDateRangePicker Picker="Week" Width="300" />
<ant:AntDateRangePicker Picker="Month" Width="250" />
<ant:AntDateRangePicker Picker="Year" Width="220" />
```

不写 `Format` 时按上表格式化；周取该周周一、月取 1 日、季取首月 1 日、年取 1 月 1 日作为区间端点，选中与区间判断都按这个归一值算，所以周区间会把整周 7 天一起填色。

![区间选择面板：2026/12/12 → 2027/01/22](images/04h-date-range-picker.png)

![周区间：2026-49周 → 2026-53周](images/04i-date-range-week.png)

![月区间：2026-10 → 2027-03](images/04j-date-range-month.png)

![年区间：2024 → 2028](images/04k-date-range-year.png)

**C# 调用**

```csharp
var range = new AntDateRangePicker
{
    StartDate = DateTime.Today,
    EndDate = DateTime.Today.AddDays(7),
    Format = "yyyy-MM-dd"
};
range.ValueChanged += (_, _) =>
{
    // 读取 range.StartDate / range.EndDate
};
```

### DatePicker 带时间 / RangePicker 带时间

按天的面板再挂一列时分秒，就是 antd 的 `showTime` 形态。加 `ShowTime="True"` 即可，面板右侧多出「时 / 分 / 秒」三列，底部多一个「确定」；点日期只改日期、不关面板，滚时间列只改时间，点「确定」才整体写回。

```xml
<ant:AntDatePicker ShowTime="True" Width="210" />
<ant:AntDateRangePicker ShowTime="True" Width="400" />
```

| 行为 | 说明 |
| --- | --- |
| 取值 | 仍用 `SelectedDate` / `StartDate`+`EndDate`，值是带时分秒的 `DateTime`，格式化默认 `yyyy-MM-dd HH:mm:ss`（区间 `yyyy/MM/dd HH:mm:ss`） |
| 打开 | 单值：时间列定位到当前值（未选过则 00:00:00）。区间：左月历对齐开始月、右月历对齐结束月，跨年时两块面板分别停在两端所在年月，不会退回到「开始月 + 1」 |
| 点日期 | 只更新面板内的待确认值，面板不关；已有时间保留 |
| 时间列 | 三列滚轮各自独立，选中项主色高亮，拖动或滚轮滚动 |
| 确定 | 单值写回 `SelectedDate`；区间两端在点选时已实时写入，点「确定」只是收起面板 |
| 区间端点 | 左右两块月历**各带一组**时间列：左边改开始时间、右边改结束时间，互不影响。先点开始日期（带左侧时间），再点结束日期（带右侧时间） |
| 粒度 | `ShowTime` 只在 `Picker="Date"` 生效；周 / 月 / 季 / 年没有时间列 |

![日期 + 时间面板：2026-12-07 04:00:00](images/04l-date-time-picker.png)

![日期区间 + 时间面板：2026/12/07 04:00:00 → 2026/12/20 18:30:00](images/04m-date-time-range.png)

**C# 调用**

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

两个控件的属性面是一致的，同一个值可以单独用，也可以叠加（比如「填充 + 错误」）。

```xml
<ant:AntDatePicker Size="Small" Status="Error" Variant="Filled" />
<ant:AntDatePicker ShowTime="True" ShowSeconds="False" AllowClear="False" />
```

| 属性 | 取值 | 效果 |
| --- | --- | --- |
| `Size` | `Small` / `Middle` / `Large` | 触发框 24 / 32 / 40，字号 12 / 14 / 16，中尺寸默认 |
| `Status` | `Default` / `Success` / `Warning` / `Error` | 只染色 1px 描边（绿 / 黄 / 红），悬停和展开时也保持状态色 |
| `Variant` | `Outlined` / `Filled` / `Borderless` | 描边（默认）/ 灰底无描边（悬停加深为 `AntFillSecondaryBrush`）/ 全透明（悬停浮出灰底） |
| `AllowClear` | 布尔，默认 `true` | 有值时显示 `×`；关掉后只能靠改值清空 |
| `ShowToday` | 布尔，默认 `true` | 单值面板底部的「今天」是否出现 |
| `ShowSeconds` | 布尔，默认 `true` | `ShowTime` 下的秒列；关掉只剩「时 / 分」，面板宽度按内容收窄（单值 440→400，区间 880→800），取值秒数归零 |

![尺寸 / 状态 / 外观 / 秒级精度形态组](images/04o-date-picker-variants.png)

`ShowSeconds="False"` 时的时间列只有两列，预览也变成 `HH:mm`：

![时:分两列时间面板](images/04n-date-time-minute.png)

**C# 调用**

```csharp
date.Size = AntSize.Large;
date.Status = Status.Warning;
date.Variant = AntPickerVariant.Filled;

range.Size = AntSize.Small;
range.Status = Status.Error;
range.Variant = AntPickerVariant.Borderless;
```

### TimePicker 时间选择

```xml
<ant:AntTimePicker SelectedTime="{Binding Time, Mode=TwoWay}"
                   Format="HH:mm"
                   MinuteStep="5"
                   Width="180" />
```

`SelectedTime` 为 `TimeSpan?` 或时间字符串，按实际绑定类型使用。

| 属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `SelectedTime` | `TimeSpan?` | `null` | 当前时间，XAML 用 `09:30:00` 简写 |
| `MinuteStep` | `int` | `1` | 分钟候选的步长，只影响可选值，不影响显示格式 |
| `Format` | `string` | `HH:mm:ss` | 触发器文本格式，`HH:mm` 即不显示秒 |

```xml
<ant:AntTimePicker SelectedTime="09:30:00" MinuteStep="15" />
<ant:AntTimePicker SelectedTime="18:40:00" Format="HH:mm" />
```

```csharp
picker.SelectedTime = new TimeSpan(9, 30, 0);
var t = picker.SelectedTime;   // 可空类型，读取时注意判空
```

`MinuteStep` 只筛候选（15 就是 00 / 15 / 30 / 45），`Format` 只改触发器文本，两者互不影响。

![时间选择：三种分钟步进、只到分、禁用](images/04v-timepicker.png)

### Form 表单

```xml
<ant:AntForm LabelWidth="96" LabelPlacement="Left">
    <ant:AntFormItem Label="用户名" Required="True" HelpText="4-16 个字符">
        <TextBox ant:Ant.Placeholder="请输入用户名" />
    </ant:AntFormItem>
    <ant:AntFormItem Label="邮箱" ValidateStatus="Error" HelpText="邮箱格式不正确">
        <TextBox Text="abc@" ant:Ant.Status="Error" />
    </ant:AntFormItem>
</ant:AntForm>
```

`LabelPlacement` 支持 `Left` / `Top`；`ValidateStatus` 取 `Status` 枚举的 `Default` / `Success` / `Warning` / `Error`（没有单独的 Validating，进行中沿用 `Processing`）。`ValidateStatus` 只染帮助文本颜色，控件本身的描边要另用 `ant:Ant.Status`。

| 属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `LabelPlacement` | `FormLabelPlacement` | `Top` | `Top` 标签在上 / `Left` 标签在左，写在外层 `AntForm` 会下发给每个子项 |
| `LabelWidth` | `double` | `96` | 左标签列宽，`Left` 时生效；子项可单独覆盖 |
| `Required` | `bool` | `false` | 标签后加红色 `*` |
| `HelpText` | `string` | `""` | 控件下方的说明文字，空串不占位 |
| `ValidateStatus` | `Status` | `Default` | `Error` 帮助文本转红、`Success` 转绿 |

```xml
<!-- 左标签：布局属性写在 Form 上，子项不用逐个写 -->
<ant:AntForm LabelPlacement="Left" LabelWidth="80">
    <ant:AntFormItem Label="主题" Required="True">
        <ComboBox SelectedIndex="0" />
    </ant:AntFormItem>
    <ant:AntFormItem Label="圆角">
        <ant:AntInputNumber Value="6" Minimum="0" Maximum="24" />
    </ant:AntFormItem>
</ant:AntForm>

<!-- 单个子项覆盖：同一行摆四组校验状态 -->
<ant:AntFormItem Label="错误" LabelPlacement="Left" LabelWidth="36"
                 Required="True" ValidateStatus="Error" HelpText="必填项不能为空">
    <TextBox ant:Ant.Placeholder="请输入名称" ant:Ant.Status="Error" />
</ant:AntFormItem>
```

`AntForm` 是 `ItemsControl`，`LabelPlacement` / `LabelWidth` 在生成容器时写给每个 `AntFormItem`，运行时改也会立即重排——所以网格里混排上标签、左标签两组表单项时，把属性写在各自的 `AntForm` 上即可。

![表单：上标签 / 左标签 / 四态校验](images/04r-form-input.png)

**C# 调用**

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

```xml
<ant:AntMentions x:Name="MentionBox" Width="280"
                 Suggestions="{Binding UserNames}"
                 ant:Ant.Placeholder="输入 @ 提及成员" />
```

```csharp
public ObservableCollection<string> UserNames { get; } = new()
{
    "antd", "Ant Design", "豆包", "林敏"
};

// 也可以直接赋值，控件会按当前 @ 后的关键字重新过滤
MentionBox.Suggestions = new[] { "antd", "Ant Design" };
```

| 成员 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `Suggestions` | `IEnumerable` | `null` | 候选集合，取每项的 `ToString()` 显示与插入 |
| 触发符 | — | `@` | 固定 `@`，后接光标前的连续非空白文本作为过滤词 |
| 过滤 | — | 包含匹配 | 不区分大小写，空关键字显示全部候选 |
| 键盘 | — | — | `↑` / `↓` 切换、`Enter` / `Tab` 确认、`Esc` 关闭 |
| 回填 | — | — | 用 `@候选 + 空格` 替换从 `@` 到光标的内容 |

继承 `TextBox` 的 `Text`、`CaretIndex`、`MaxLength` 等属性；占位符用附加属性 `ant:Ant.Placeholder`。候选浮层贴光标下方弹出，模板固定 200px 宽、最高 220px，超出滚动。

### Rate 评分

```xml
<ant:AntRate Value="3" Count="5" IsReadOnly="False" />
```

`Value` 为当前星数（`double`，双向绑定），`Count` 为星星总数（改它会重建整组星），`IsReadOnly` 为只读展示并把鼠标改回箭头。

```xml
<ant:AntRate Value="4" />                      <!-- 5 星，4 分 -->
<ant:AntRate Value="7" Count="10" />           <!-- 10 星，7 分 -->
<ant:AntRate Value="5" IsReadOnly="True" />    <!-- 仅展示 -->
<ant:AntRate />                                <!-- 未评分，点任意一颗开始 -->
```

![单选组与评分：横向 / 纵向 / 禁用，5 星 / 10 星 / 只读](images/04t-radio-rate.png)

**C# 调用**

```csharp
var rate = new AntRate
{
    Count = 5,
    Value = 4,
    IsReadOnly = false
};

rate.Value = 4.5;   // 代码设分
```

### Slider 滑动输入

```xml
<Slider Minimum="0" Maximum="100" Value="40" TickFrequency="10" Width="240" />
```

使用原生 `Slider`，主题统一轨道、滑块与刻度样式。

| 形态 | 写法 | 表现 |
| --- | --- | --- |
| 连续取值 | `Minimum="0" Maximum="100"` | 任意整数都可停 |
| 吸附步长 | `TickFrequency="10" IsSnapToTickEnabled="True"` | 拖动后只停在 0 / 10 / 20 … |
| 禁用 | `IsEnabled="False"` | 轨道与滑块同时变灰 |
| 两端标注 | 外层 `Grid` 左右各放一个 `TextBlock` | 用 `Auto / * / Auto` 三列，滑条在中间列 |

```xml
<Slider Width="420" Minimum="0" Maximum="100" Value="40" />
<Slider Minimum="0" Maximum="100" TickFrequency="10" IsSnapToTickEnabled="True" />
<Slider Value="60" IsEnabled="False" />
```

```csharp
var v = (int)slider.Value;   // ValueChanged 里取新值
```

键盘左右键每次移动 `SmallChange`（默认 0.1），需要整数刻度时把它设成 1 或 10。

![选择器 / 滑动条 / 开关三段演示](images/04u-select-slider-switch.png)

### Transfer 穿梭框

```xml
<ant:AntTransfer x:Name="Transfer"
                 ItemsSource="{Binding TransferItems}"
                 SourceTitle="Source"
                 TargetTitle="Target"
                 ShowSearch="True"
                 ShowSelectAll="True"
                 Pagination="True"
                 PageSize="5" />
```

```csharp
public ObservableCollection<AntTransferItem> TransferItems { get; } = new()
{
    new AntTransferItem("k1", "content 1", "description of content 1"),
    new AntTransferItem("k2", "content 2", "description of content 2")
};

// 预置到右栏的条目
Transfer.TargetKeys.Add("k2");

// 自定义搜索：缺省按 Title 包含匹配，这里改成匹配描述
Transfer.FilterOption = (item, text) => (item.Description ?? "").Contains(text, StringComparison.OrdinalIgnoreCase);

// 穿梭回调
Transfer.TransferChanged += (_, e) =>
{
    // e.Direction：Right 移入右栏 / Left 退回左栏；e.TargetKeys / e.MoveKeys
};

// 勾选 / 搜索 / 滚动：两侧各自回调（对应 antd onSelectChange / onSearch / onScroll）
Transfer.SelectChanged += (_, e) => { /* e.SourceSelectedKeys、e.TargetSelectedKeys */ };
Transfer.SearchChanged += (_, e) => { /* e.Direction、e.Value */ };
Transfer.ScrollChanged += (_, e) => { /* e.Direction、e.VerticalOffset */ };
```

底部自定义内容用 `FooterTemplate`，左右各渲染一次，DataContext 是 `AntTransferFooterContext`（`Direction`、`Transfer`、`Items`、`SelectedKeys`、`IsLeft`），对应 antd 的 `footer(props, { direction })`：

```xml
<ant:AntTransfer x:Name="Transfer"
                 SourceTitle="Source" TargetTitle="Target"
                 ShowSearch="True" ListWidth="250" ListHeight="240"
                 ToTargetText="to right" ToSourceText="to left">
    <ant:AntTransfer.FooterTemplate>
        <DataTemplate>
            <Button x:Name="FooterReload" Content="重新加载" Margin="8,6,8,8" Height="24"
                    HorizontalAlignment="Left" Click="OnTransferFooterReload" />
            <DataTemplate.Triggers>
                <DataTrigger Binding="{Binding IsLeft}" Value="False">
                    <Setter TargetName="FooterReload" Property="FrameworkElement.HorizontalAlignment" Value="Right" />
                </DataTrigger>
            </DataTemplate.Triggers>
        </DataTemplate>
    </ant:AntTransfer.FooterTemplate>
</ant:AntTransfer>
```

`AntTransferItem` 的 `Key` 用于 `TargetKeys` 记录已选项；`IsChecked` 是当前勾选态，`IsEnabled`、`Disabled` 控制单条可用性。外部整批重铺数据前先调 `ResetSearch()` 把两侧搜索框清空，避免旧过滤条件把新数据全滤掉。

![穿梭框基本用法与带搜索框两组](images/04c-data-entry-transfer.png)

| 属性 | 说明 | 默认值 |
| --- | --- | --- |
| `ItemsSource` | 全量数据 | — |
| `TargetKeys` / `SelectedKeys` | 右侧已选 key 集合 / 两侧勾选 key 集合 | 空集合 |
| `SourceTitle` / `TargetTitle` | 左右栏标题 | `Source` / `Target` |
| `ShowSearch` / `SearchPlaceholder` | 是否显示搜索框 / 占位文案 | `false` / `请输入搜索内容` |
| `FilterOption` | `Func<AntTransferItem, string, bool>` 自定义过滤 | 按 `Title` 包含匹配 |
| `ShowSelectAll` | 表头三态全选框（只作用于当前页） | `true` |
| `OneWay` | 单向样式，只保留右移按钮 | `false` |
| `Pagination` / `PageSize` | 底部分页与每页条数 | `false` / `10` |
| `Status` | `AntTransferStatus.Default / Error / Warning` 描边配色 | `Default` |
| `ListWidth` / `ListHeight` | 单栏宽度 / 列表区高度 | `180` / `200` |
| `ItemUnit` / `ItemsUnit` | 计数单位（1 条用 `ItemUnit`） | `项` |
| `ToTargetText` / `ToSourceText` | 操作按钮自定义文案，非空时按钮按文字撑开并隐藏箭头，两颗钮统一取较大宽度保持对齐 | 空 |
| `ItemTemplate` | 自定义行模板，缺省使用 `AntTransferItemTemplate` | 内置 |
| `FooterTemplate` | 两栏底部自定义内容，DataContext 为 `AntTransferFooterContext`（`Direction` / `Items` / `SelectedKeys` / `IsLeft`） | 空 |
| `DefaultSearchText` | 搜索框初始内容（对应 `showSearch.defaultValue`） | 空 |
| `EmptyText` | 空列表占位 | `暂无数据` |
| `TransferChanged` / `SelectionChanged` | 穿梭完成 / 勾选变化（聚合）事件 | — |
| `SelectChanged` / `SearchChanged` / `ScrollChanged` | 分侧勾选 / 搜索 / 滚动回调，参数与 antd 同名回调一致 | — |

React 版的 `render` render-props 子节点、表格 / 树穿梭框、`classNames` / `styles` 语义化在本库不实现：行渲染走 `ItemTemplate`，`TargetKeys` 与 `ItemsSource` 完全可控，任意 `ItemsControl` 都能充当两侧列表；`actions` / `operations` 由 `ToTargetText` / `ToSourceText` 承担，`footer` 由 `FooterTemplate` 承担，`styles.section` 的宽高由 `ListWidth` / `ListHeight` 承担。

![穿梭框高级用法：自定义宽高、操作文案与 footer](images/04y-transfer-advanced.png)

### TreeSelect 树选择

```xml
<ant:AntTreeSelect Width="260"
                   ItemsSource="{Binding TreeOptions}"
                   SelectedValue="{Binding NodeId, Mode=TwoWay}"
                   Placeholder="请选择节点" />
```

```csharp
TreeOptions = new List<AntTreeSelectItem>
{
    new("浙江", "zj", new[]
    {
        new AntTreeSelectItem("杭州", "hz", new[]
        {
            new AntTreeSelectItem("西湖区", "xh"),
            new AntTreeSelectItem("滨江区", "bj")
        }) { IsExpanded = true }
    })
};
```

单选时 `SelectedPathText` 回填完整路径（`浙江 / 杭州 / 西湖区`）；`Children` 为空即叶子，`IsExpanded` 控制首次展开哪一枝，`enabled: false` 可禁用单个节点。

勾选模式（antd `treeCheckable`）自动按多选处理，父节点级联、半选显示三态，`ShowCheckedStrategy` 决定回填哪些节点：

```xml
<ant:AntTreeSelect x:Name="Tree" Width="300"
                   TreeCheckable="True" ShowSearch="True" AllowClear="True"
                   ShowCheckedStrategy="ShowParent" MaxTagCount="3" MaxCount="5"
                   DefaultExpandAll="True" ListHeight="300" />
```

```csharp
Tree.ItemsSource = TreeOptions;
Tree.SetCheckedValues(new[] { "xh", "bj" });   // 预置勾选

Tree.SelectionChanged += (_, e) =>
{
    // e.Values 按策略换算后的 value 列表；e.Source = Select / Deselect / Clear
    var text = string.Join("、", e.Values);
};

Tree.Clear();   // 等价于点触发器上的清除按钮
```

![TreeSelect 形态组与勾选面板](images/04z-tree-select.png)

交互上与 antd 一致：点控件任意处展开或收起浮层（不必点右侧箭头），点到窗口其它位置、或另一个选择器的触发器上会立即收起；点清除按钮只清值不切换浮层；单选时点任意层级节点（含父节点）即选中并回填完整路径、收起浮层。

| 属性 | 说明 | 默认值 |
| --- | --- | --- |
| `ItemsSource` | 树数据（`AntTreeSelectItem` 集合） | — |
| `SelectedValue` / `SelectedPathText` | 单选值 / 只读路径文本 | — |
| `Placeholder` | 未选择时的占位文字 | `请选择` |
| `TreeCheckable` | 显示勾选框并进入多选（父子级联、三态） | `false` |
| `ShowCheckedStrategy` | `ShowAll` / `ShowParent` / `ShowChild` 回填策略 | `ShowChild` |
| `CheckedValues` | 勾选结果 value 集合，可直接读写 | 空集合 |
| `ShowSearch` / `SearchText` | 触发器内搜索框 / 搜索词，命中节点连同祖先链保留 | `false` / 空 |
| `AllowClear` | 有值时显示清除按钮 | `false` |
| `MaxCount` | 最多可勾选数，选满后其余勾选框禁用 | `0`（不限） |
| `MaxTagCount` | 触发器最多显示几个 tag，超出显示 `+ N ...` | `0`（不限） |
| `DefaultExpandAll` | 首次渲染展开全部节点 | `false` |
| `ListHeight` | 浮层最大高度（antd `listHeight`） | `256` |
| `Placement` | `BottomLeft` / `BottomRight` / `TopLeft` / `TopRight` | `BottomLeft` |
| `Size` | `Small` 24 / `Middle` 32 / `Large` 40 | `Middle` |
| `Variant` | `Outlined` / `Filled` / `Borderless` | `Outlined` |
| `Status` | `Error` / `Warning` 描边配色 | `Default` |
| `NotFoundText` | 浮层无数据时的文案 | `暂无数据` |
| `SelectionChanged` / `SearchChanged` / `OpenChanged` | 选择变更 / 搜索 / 展开回调 | — |
| `SetCheckedValues` / `Clear` | 批量预置勾选 / 清空选择 | — |

`treeDataSimpleMode`、`loadData`、`treeLine`、`treeIcon` / `switcherIcon`、`fieldNames`、`prefix` / `suffix`、`maxTagPlaceholder`、`classNames` / `styles` 在 antd 里是 Web 侧的字段名与样式钩子，WPF 侧换成对象与样式的等价写法，能力不缺：

```csharp
// 1) treeLine / treeIcon / switcherIcon：连接线、节点图标、叶子文件图标
Tree.TreeLine = true;        // 父子之间的竖线（节点样式里的 Line 元素）
Tree.ShowLeafIcon = true;    // 叶子显示文件轮廓
node.Icon = "◉";             // 也可以是 ImageSource 或 Geometry，画在文字前面
node.IsExpanded = true;      // 首次展开哪一枝（等价 switcherIcon 的初始态）

// 2) loadData：展开时再取子节点
var lazy = new AntTreeSelectItem("广东", "gd") { IsLazy = true };
Tree.LoadData += (_, e) =>
{
    e.Item.AddChildren(await FetchChildrenAsync(e.Item.Value));   // 补子项并回填 Parent
    Tree.ReloadTree();                                            // 重建整棵树
};

// 3) fieldNames：字段名交给委托，树结构沿用业务模型
Tree.ItemsSource = AntTreeSelectItem.Adapt(
    organizations,
    text: x => x.Name,
    value: x => x.Code,
    children: x => x.Children,
    enabled: x => x.Active);

// 4) classNames / styles：节点行样式整段可替换，隐藏在 AntTreeSelectNodeStyle 之上
Tree.NodeStyle = (Style)FindResource("MyTreeNodeStyle");
```

`prefix` / `suffix` 对应模板里的 `PART_Root` 前后追加元素（本库触发器模板不在公开主题里留钩子，直接在页面套一层 `Grid` 加图标即可）；`maxTagPlaceholder` 的「+ N ...」文案由模板生成，数量由 `MaxTagCount` 控制。异步加载的「加载中…」占位与勾选、搜索互不影响。

![TreeSelect 勾选面板](images/04z1-tree-select-panel.png)

### Upload 上传

```xml
<ant:AntUpload x:Name="Uploader"
               Text="点击或拖拽文件到此区域"
               Hint="支持批量选择，仅加入列表"
               Multiple="True"
               Filter="图片|*.png;*.jpg;*.jpeg" />
```

```csharp
Uploader.FilesSelected += (_, _) =>
{
    foreach (var file in Uploader.Files)
    {
        // file.Name / file.FullPath / file.SizeText
    }
};
```

组件只负责选择与列表展示，不自动上传；由业务代码读取 `Files` 后提交。

### ColorPicker 颜色选择

```xml
<ant:AntColorPicker SelectedColor="#1677FF"
                    IsOpen="{Binding IsColorOpen, Mode=TwoWay}"
                    Placement="Bottom" />
```

`SelectedColor` 为 `System.Windows.Media.Color`，XAML 可直接写十六进制；需要字符串时在绑定层转换。

面板按 antd 的组织方式给出四块能力：

`Mode` 决定面板给哪些入口，默认 `Both`：

| Mode | 面板内容 | 适用 |
| --- | --- | --- |
| `Both`（默认） | 取色面板 + 预设色板 | 既要自由取色，也要快捷选常用色 |
| `Picker` | 只有取色面板 | 需要任意色值、不要固定色干扰 |
| `Presets` | 只有预设色板（面板自动收窄到 224） | 只能从品牌色 / 主题色里挑 |

```xml
<!-- 面板 + 色板 -->
<ant:AntColorPicker SelectedColor="#1677FF" />

<!-- 只要预设色板 -->
<ant:AntColorPicker Mode="Presets" SelectedColor="#722ED1" />

<!-- 只要取色面板 -->
<ant:AntColorPicker Mode="Picker" SelectedColor="#FA8C16" />

<!-- 绑定切换（例如跟随表单里的“颜色模式”下拉） -->
<ant:AntColorPicker Mode="{Binding ColorMode, Mode=TwoWay}"
                    SelectedColor="{Binding ThemeColor, Mode=TwoWay}" />
```

`Mode` 是依赖属性，运行时改会立即重建面板可见性；三种模式下 `SelectedColor` 的语义完全一致，都写 `System.Windows.Media.Color`（含 `A` 通道）。

| 区域 | 交互 |
| --- | --- |
| 饱和度 / 明度区 | 拖动方块内任意位置同时改饱和度与明度，滑块随鼠标走 |
| 色相条 | 0–360° 七段彩虹渐变，拖动改色相 |
| 透明度条 | 棋盘格底 + 由透明到实色的渐变，拖动改 `A` 通道 |
| HEX 输入 | 输完按回车或失焦生效，非法值自动回滚；右侧显示当前透明度百分比 |
| 预设颜色 | 54 色，按蓝/青/绿/金/橙/红/紫/极客蓝/灰九组色阶排列，每行 6 个；点击即选中并收起面板，当前色带主色描边 |

![颜色选择器面板](images/04d-color-picker-panel.png)

`Mode="Presets"` 时只剩色板，面板会收窄：

![只保留预设色板](images/04f-color-picker-presets.png)

拖动时内部按 HSV 计算再转回 RGB 写入 `SelectedColor`，所以圆点不会因为 RGB 取整而抖动；从外部改 `SelectedColor` 时也会反解出 HSV 把面板同步过去。

触发器的形态由六个属性决定：

| 属性 | 取值 | 效果 |
| --- | --- | --- |
| `Size` | `Small` / `Middle`（默认）/ `Large` | 触发器高 24 / 32 / 40，色块 14 / 18 / 22，文字 12 / 14 / 16，三者同比缩放 |
| `ShowText` | `False`（默认）/ `True` | 默认只有色块：32 的方框（边框 + 3px 内边距）里放 24 的圆角色块，无文字无箭头；置 True 才带出色值文本与箭头，适合表格里当色标用 |
| `Text` | 任意字符串 | 非空时顶掉颜色值文本，写“品牌主色”“背景色”这类业务名 |
| `AllowAlpha` | `True`（默认）/ `False` | 关掉后面板不再显示透明度滑条，取色始终不透明 |
| `Format` | `Hex`（默认）/ `Rgb` / `Hsb` | 只改触发器文本与面板左侧标签：`#1677FF` / `rgb(22, 119, 255)` / `hsv(215, 91%, 100%)` |
| `IsGradient` | `False`（默认）/ `True` | 触发器画两色线性渐变，面板顶部多一条渐变预览与起止色块 |

```xml
<!-- 尺寸三档 -->
<ant:AntColorPicker Size="Large" SelectedColor="#1677FF" />
<ant:AntColorPicker Size="Small" SelectedColor="#1677FF" />

<!-- 只显色块 / 自定义文案 -->
<ant:AntColorPicker SelectedColor="#EB2F96" />
<ant:AntColorPicker Text="品牌主色" SelectedColor="#FA8C16" />

<!-- 关闭透明度 / 切换色值格式 -->
<ant:AntColorPicker AllowAlpha="False" SelectedColor="#13C2C2" />
<ant:AntColorPicker Format="Rgb" SelectedColor="#52C41A" />

<!-- 线性渐变：起点 SelectedColor，终点 GradientColor -->
<ant:AntColorPicker IsGradient="True"
                    SelectedColor="#1677FF" GradientColor="#52C41A" />
```

渐变模式下，面板顶部那条渐变左侧 / 右侧各有一个色块，点哪个就编辑哪一端——饱和度明度区、色相条、透明度条和输入框都只作用于当前那一端，两个色块带主色描边表示当前选中。`SelectedColor` 始终是起点、`GradientColor` 是终点，都带 `A` 通道。

![ColorPicker 触发器的尺寸与显示方式](images/04w-color-picker-trigger.png)

![ColorPicker 渐变模式面板](images/04x-color-picker-gradient.png)

---

## 5. 数据展示

> 20 个展示组件已按 antd 文档逐项补齐 API 颗粒度（List 废弃不实现），属性清单与实现要点见 `03-architecture.md` 的 5.19.1；Gallery「数据展示」页每节都给出了新增属性的可视演示。

**C# 调用**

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

### Card 卡片

```xml
<ant:AntCard Header="卡片标题" Extra="{Binding EditButton}"
             IsHoverable="True" IsBordered="True" CardSize="Small" IsLoading="False">
    <ant:AntCard.Cover>
        <Border Height="56" Background="#1677FF" />
    </ant:AntCard.Cover>
    <TextBlock Text="卡片内容" TextWrapping="Wrap" />
</ant:AntCard>
```

`Header` / `Extra` / `Cover` / `Actions` 都是对象，可放字符串或任意控件；`HeaderDivider` 控制标题下分隔线，`IsInner` 换成浅灰内嵌形态，`IsLoading` 用骨架条替换内容。

```xml
<!-- 支持更多内容配置：封面 + Meta（头像 / 标题 / 描述）+ 底部操作 -->
<ant:AntCard CardSize="Small">
    <ant:AntCard.Cover>
        <Image Source="pack://application:,,,/Assets/card-cover.png" Height="150" Stretch="UniformToFill" />
    </ant:AntCard.Cover>
    <ant:AntCardMeta Title="Card title" Description="This is the description">
        <ant:AntCardMeta.Avatar>
            <ant:AntAvatar AvatarSize="32" Background="#1F1F1F" Content="豆" />
        </ant:AntCardMeta.Avatar>
    </ant:AntCardMeta>
</ant:AntCard>
```

`AntCardMeta` 的 `Avatar` / `Title` / `Description` 都接受字符串或控件，任一为空时对应区域自动收起。

```xml
<!-- 灯光卡片：深色底 + 紫青渐变描边与外部辉光 -->
<ant:AntCard IsGlow="True" Width="360">
    <ant:AntCard.Header>
        <TextBlock Text="Function Card" FontSize="16" FontWeight="SemiBold" />
    </ant:AntCard.Header>
    <ant:AntCard.Extra>
        <TextBlock Text="More" FontSize="13" Foreground="#A78BFA" />
    </ant:AntCard.Extra>
</ant:AntCard>
```

`IsGlow` 会强制深色卡面（`#0B0B16`）、2px 紫到青渐变边框和外部模糊辉光，适合强调型内容；卡片文字默认继承渐变前景，内部仍可自由放 `AntCardMeta`、操作条等。

**C# 调用**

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

### Tag 标签

```xml
<ant:AntTag Content="默认" />
<ant:AntTag Content="成功" Color="Success" />
<ant:AntTag Content="警告" Color="Warning" />
<ant:AntTag Content="可关闭" IsClosable="True" />
```

`Color` 取 `TagColor` 枚举：`Default` / `Primary` / `Success` / `Warning` / `Error` / `Magenta` / `Red` / `Volcano` / `Orange` / `Gold` / `Lime` 等；`IsClosable` 打开后点击关闭按钮会隐藏自身并触发 `Closed`。

**C# 调用**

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

### Avatar 头像

```xml
<ant:AntAvatar Content="U" AvatarSize="40" />
<ant:AntAvatar Source="pack://application:,,,/Images/avatar.png" Shape="Square" AvatarSize="40" />

<!-- 显式设 Background 时自动用白字 -->
<ant:AntAvatar Content="豆" AvatarSize="40" Background="#722ED1" />

<!-- 带徽标的头像：用 AntBadge 包住 Avatar -->
<ant:AntBadge Count="1">
    <ant:AntAvatar AvatarSize="40" Shape="Square" Icon="UserOutlined" Background="#1677FF" />
</ant:AntBadge>
<ant:AntBadge Dot="True">
    <ant:AntAvatar AvatarSize="40" Icon="UserOutlined" Background="#FAAD14" />
</ant:AntBadge>

<!-- 头像分组：超出 MaxCount 显示 +N，悬停 +N 列出被折叠的头像 -->
<ant:AntAvatarGroup MaxCount="3" Overlap="10">
    <ant:AntAvatar Content="A" Alt="Alice" AvatarSize="36" Background="#1677FF" />
    <ant:AntAvatar Content="B" Alt="Bob" AvatarSize="36" Background="#52C41A" />
    <ant:AntAvatar Content="C" Alt="Cathy" AvatarSize="36" Background="#FAAD14" />
    <ant:AntAvatar Content="D" Alt="Dora" AvatarSize="36" Background="#722ED1" />
    <ant:AntAvatar Content="E" Alt="Evan" AvatarSize="36" Background="#EB2F96" />
</ant:AntAvatarGroup>

<!-- 响应式：窗口宽度 576/768/992/1200/1600 断点 → 32/40/48/56/64/72 -->
<ant:AntAvatar Responsive="True" Icon="PictureOutlined" Background="#8C8C8C" />
```

`AvatarSize` 是像素数值（默认 32），`Shape` 取 `Circle` / `Square`；`Background` 只有在 XAML 里显式设成本地值时才会覆盖主题底色，并自动把前景切成白色，避免深底蓝字。字符型 `Content` 会按 `AvatarSize` 与 `Gap` 自动缩字号和换行，`Gap` 是字符距左右边界的内边距（像素），调大后可用文字宽度变小，字号会继续收缩。`Responsive="True"` 时按宿主窗口宽度套 antd 断点自动改尺寸（576/768/992/1200/1600 → 32/40/48/56/64/72），图标与文字字号一起缩放。

`AntAvatarGroup` 的 `MaxCount` 控制显示数量，多出的显示为「+N」；「+N」与前面的头像同样重叠（间距由模板的 `-8` 外边距控制，不再额外留空）。把鼠标移到「+N」上会用 ToolTip 把被折叠的头像横向平铺出来（一行放不下自动换行，只显示头像，不写数量和名字）。`OverflowInFinal="True"` 时 `MaxCount` 把「+N」也算一个位置，例如总数 5、`MaxCount=4` 会显示 3 个头像 + 「+2」。

**C# 调用**

```csharp
var avatar = new AntAvatar
{
    Content = "豆",
    AvatarSize = 40,
    Shape = AvatarShape.Square,
    Background = System.Windows.Media.Brushes.MediumPurple
};
```

### Badge 徽标

```xml
<ant:AntBadge Count="12" MaxCount="99">
    <Button Content="消息" />
</ant:AntBadge>

<ant:AntBadge Dot="True">
    <ant:AntIcon Icon="BellOutlined" />
</ant:AntBadge>
```

`Content` 可替换默认数字显示。

**C# 调用**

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

```xml
<ant:AntCalendar SelectedDate="{Binding Date, Mode=TwoWay}"
                 DateCellRender="{Binding RenderDate}"
                 MonthCellRender="{Binding RenderMonth}"
                 SelectedDateChanged="OnDateChanged" />
```

`DisplayDate` 决定显示哪个月（默认今天所在月），`SelectedDate` 双向绑定并额外抛 `SelectedDateChanged`。头部右侧是年份下拉、月份下拉与「月 / 年」按钮组（复用 `AntButtonGroup`，当前模式描主色边）：选年份 / 月份直接改 `DisplayDate`，点「年」切到 3×4 的月份面板、点某个具体月份自动回到月视图。月视图周一起始，6×7 格，上下月日期灰化，今天只把日期数字换成主色，点击后的选中格用主色半透明底 + 顶部主色亮线。`DateCellRender(DateTime)` / `MonthCellRender(DateTime)` 可以返回字符串或任意 `UIElement`，分别画在日期数字下方与年份面板的月份标题下方，用来放日程、状态点、数量等事项；Gallery 里用状态色圆点 + 文案做了「通知事项日历」。

跨日期事件用 `SpanEvents`：

```xml
<ant:AntCalendar DisplayDate="{Binding MonthFirst}" SpanEvents="{Binding Spans}" />
```

```csharp
Spans = new List<AntCalendarSpan>
{
    new() { Start = new DateTime(2026,12,21), End = new DateTime(2026,12,24),
            Text = "Maintenance", Background = Brushes.Goldenrod }
};
```

`Start` / `End` 含首尾；月视图里用一条连续色条横跨这些日期，起点段左侧圆角、终点段右侧圆角，跨周自动拆段并同色相接，文字只出现在起点段。色条画在 `PART_Spans` 叠加层，不挡日期点击，切到年视图时自动隐藏。

`Fullscreen="False"` 是卡片模式：完整月历整体缩小，头部下拉、月份、月 / 年按钮组、星期头与 6×7 日期格一起收紧，格高 36，宽 320 / 高 352 就能完整显示，适合嵌在空间有限的容器里。

`ShowLunar="True"` 打开农历模式：

```xml
<ant:AntCalendar Width="560" Height="480" Fullscreen="False" ShowLunar="True" />
```

- 年份下拉显示「二〇二六年（丙午马年）」，月份下拉显示「12月（十月）」，切换年份时月份项按该年的农历月重新生成。
- 日期格第一行公历数字靠左，第二行依次优先显示公历节日（元旦节 / 劳动节 / 国庆节）、农历节日（春节 / 元宵节 / 端午节 / 中秋节）、节气（小寒…冬至）、农历日（初一…三十）。
- 周六、周日的农历文字用 `AntErrorBrush` 标红；非本月日期整体降低透明度；选中日期数字与农历文字一起转白。
- 农历模式的日期格高 54，日期格之间留 8px 间隔，头部年份下拉宽 238、月份下拉宽 136，保证干支年号与农历月名不被截断。

![Calendar 日历](../images/05d-data-display-calendar.png)

### Table 表格 / List 列表

> antd 6.x 已标注 **List 废弃**，本库不再扩展，表格列表需求请直接用 `Table` 或 `Listy`。

```xml
<ant:AntTable x:Name="OrdersTable" TableSize="Large" IsBordered="True" IsStriped="True"
              ShowSelectionColumn="True" ShowExpandColumn="True"
              EmptyText="暂无订单数据" Height="360">
    <ant:AntTable.Columns>
        <DataGridTextColumn Header="订单号" Binding="{Binding Id}" Width="1.3*"
                            ant:AntTable.ColumnFixed="Start"
                            ant:AntTable.ColumnMinWidth="110" />
        <DataGridTextColumn Header="客户" Binding="{Binding Name}" Width="1.4*"
                            ant:AntTable.ColumnEllipsis="True"
                            ant:AntTable.ColumnMinWidth="110" />
        <DataGridTextColumn Header="金额" Binding="{Binding Amount}" Width="1.2*"
                            ant:AntTable.ColumnAlign="Right" />
        <DataGridTextColumn Header="地址" Binding="{Binding Address}" Width="2*"
                            ant:AntTable.ColumnHidden="True" />
    </ant:AntTable.Columns>
    <ant:AntTable.RowDetailsTemplate>
        <DataTemplate>
            <Border Padding="16,10" Background="{DynamicResource AntBgSpotlightBrush}">
                <TextBlock Text="{Binding Detail}" TextWrapping="Wrap" FontSize="12" />
            </Border>
        </DataTemplate>
    </ant:AntTable.RowDetailsTemplate>
</ant:AntTable>

<ant:AntPagination x:Name="Pager" Total="8" PageSize="3" PageIndex="1"
                   PageChanged="OnPagerChanged" HorizontalAlignment="Right" />
```

```xml
<ListBox ItemsSource="{Binding Items}" DisplayMemberPath="Title" />
```

表格与列表使用原生控件，主题提供表头、行高、悬停与选中态。默认尺寸为 antd 的 **large**（行高 64 / 表头 56）；`middle` 为 52/48，`small` 为 40/40。

**Table 配置与列附加属性**

| 配置 | 类型 | 说明 |
| --- | --- | --- |
| `TableSize` | `AntSize` | 默认 `Large`，对应 64/56；`Middle` 52/48、`Small` 40/40 |
| `IsBordered` | `bool` | 1px 外框 + 单元格纵横边框 |
| `IsStriped` | `bool` | 斑马纹行底色 |
| `ShowHeader` | `bool` | 是否显示表头；关闭时 `HeadersVisibility=None` |
| `ShowSelectionColumn` | `bool` | 首列复选框，表头复选框全选/清空，与 `DataGridRow.IsSelected` 双向联动 |
| `SelectAllRows()` / `ClearSelection()` | 方法 | 代码中全选、清空 |
| `ShowExpandColumn` | `bool` | 行首展开箭头，需配 `RowDetailsTemplate`，支持逐行展开 |
| `EmptyText` | `string` | 空数据居中提示 |
| `IsLoading` | `bool` | 半透明遮罩 + “加载中…”，加载时拦截点击 |
| `ColumnAlign` | `Left/Center/Right` | 列内容对齐，作用于单元格与表头 |
| `ColumnEllipsis` | `bool` | 单行省略号（仅 `DataGridTextColumn`） |
| `ColumnHidden` | `bool` | 隐藏列 |
| `ColumnFixed` | `Start/End` | `Start` 通过 `FrozenColumnCount` 冻结左侧连续列；`End` 仅声明，WPF 无右侧冻结 |
| `ColumnMinWidth` | `double` | 列最小宽度；配合 `*` 宽度在窄容器下触发横向滚动而不是压扁文字 |

**与 antd 的差异**：`pagination` 由 `AntTable + AntPagination` 组合；`title` / `footer` / `summary` 用外部 `StackPanel` 组合；列筛选菜单、多列排序、树形 `children`、`scroll` 配置对象、`onRow` 尚未内建，使用 DataGrid 原生排序、`RowDetailsTemplate` 与事件替代。

**C# 调用**

```csharp
var table = new AntTable
{
    ItemsSource = rows,
    AutoGenerateColumns = false,
    TableSize = AntSize.Large,
    IsBordered = true,
    IsStriped = true,
    ShowSelectionColumn = true,
    ShowExpandColumn = true,
    EmptyText = "暂无数据"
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

table.IsLoading = true;   // 拉取数据时显示加载态
```

### Listy 虚拟列表

```xml
<ant:AntListy Height="320" ItemHeight="56"
              ItemsSource="{Binding Logs}"
              Virtual="True" RowHoverable="True"
              Scrolled="OnLogScrolled">
    <ant:AntListy.ItemTemplate>
        <DataTemplate>
            <TextBlock Text="{Binding Title}" />
        </DataTemplate>
    </ant:AntListy.ItemTemplate>
</ant:AntListy>
```

```xml
<!-- 按数据源属性分组：组头自动取属性值 -->
<ant:AntListy GroupPath="Category" ItemHeight="48" Height="280"
              ItemsSource="{Binding GroupedLogs}" />
```

| 属性 / 事件 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `ItemHeight` | `double` | `64` | 行高，同时作为虚拟滚动的估算步长 |
| `Virtual` | `bool` | `true` | 开启 `VirtualizingStackPanel` + `Recycling` + `ScrollUnit=Pixel` |
| `RowHoverable` | `bool` | `true` | 行悬停高亮 |
| `GroupPath` | `string` | 空 | 按数据源属性分组，自动生成组头模板 |
| `Scrolled` | `event` | — | 参数为当前纵向滚动偏移 |

`ItemHeight` 同时驱动行高与虚拟化测量；内部固定 `VirtualizingStackPanel` + `Recycling` + `ScrollUnit=Pixel`，万级数据只实例化可视行（演示用 5000 行）。关闭 `Virtual` 后一次性实例化全部行，仅适合小数据量。

```csharp
private void OnLogScrolled(object? sender, double offset)
    => ScrollStatus.Text = $"已滚动 {offset:0} px";
```

![Listy 虚拟列表](../images/05f-data-display-listy.png)

### Descriptions 描述列表

```xml
<ant:AntDescriptions ColumnCount="2" IsBordered="True">
    <ant:AntDescriptions.ItemsSource>
        <x:Array Type="{x:Type ant:AntDescriptionItem}">
            <ant:AntDescriptionItem Label="用户名" Value="Ant Design" />
            <ant:AntDescriptionItem Label="状态" Value="运行中" Span="2" />
        </x:Array>
    </ant:AntDescriptions.ItemsSource>
</ant:AntDescriptions>
```

**C# 调用**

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

```xml
<ant:AntStatistic Title="总销售额" Value="126560"
                  Prefix="￥" Suffix="元" Precision="2" />
```

**C# 调用**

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

### Timeline 时间轴

```xml
<ant:AntTimeline>
    <ant:AntTimeline.ItemsSource>
        <x:Array Type="{x:Type ant:AntTimelineItem}">
            <ant:AntTimelineItem Title="创建项目" Time="09:00" Content="初始化仓库" />
            <ant:AntTimelineItem Title="提交代码" Time="10:30" Content="完成首版" Status="Success" />
        </x:Array>
    </ant:AntTimeline.ItemsSource>
</ant:AntTimeline>
```

**C# 调用**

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

```xml
<ant:AntEmpty Description="暂无数据" />
```

`Content` 可替换默认插画。

**C# 调用**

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

```xml
<ant:AntTooltip Title="顶部提示" Placement="Top" Delay="100">
    <Button Content="悬停我" />
</ant:AntTooltip>
```

`Title` 支持任意内容；`Placement` 取 `Top` / `Bottom` / `Left` / `Right`，模板按方向自动偏移 6px 消除气泡箭头间隙；`Delay`（毫秒）控制悬停后多久出现。气泡固定深色 `#D9000000`、白字 12、圆角 6。

![Tooltip 文字提示](../images/05g-data-display-tooltip.png)

**C# 调用**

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

```xml
<ant:AntImage Width="200" Height="125" CornerRadius="6" Preview="True"
              Source="pack://application:,,,/MyApp;component/Assets/photo.png" />
```

悬停时叠加半透明遮罩与放大镜图标，点击进入预览层：黑色遮罩铺满窗口，底部工具栏提供缩小、放大、旋转、还原、关闭（Esc 直接关闭）；`Preview="False"` 关闭整套预览与遮罩。容器按 `CornerRadius` 圆角裁剪，`Stretch` 控制填充方式。

![Image 图片](../images/05e-data-display-image.png)

**C# 调用**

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

```xml
<ant:AntResult Status="Success" Title="提交成功"
               SubTitle="订单已进入处理流程" />
```

`Status` 取 `Success` / `Error` / `Warning` / `Info` / `404` / `403` / `500`。

**C# 调用**

```csharp
var result = new AntResult
{
    Status = ResultStatus.Success,
    Title = "提交成功",
    SubTitle = "工单已进入处理队列，可在消息中心查看进度。",
    Content = new Button { Content = "返回列表" }
};
```

### Collapse 折叠面板

默认可同时展开多个面板；用面板的 `IsExpanded` 指定初始展开项（下面默认展开第一个）：

```xml
<ant:AntCollapse>
    <ant:AntCollapsePanel Header="This is panel header 1" IsExpanded="True">
        <TextBlock Text="面板内容" TextWrapping="Wrap" />
    </ant:AntCollapsePanel>
    <ant:AntCollapsePanel Header="This is panel header 2">
        <TextBlock Text="面板内容" TextWrapping="Wrap" />
    </ant:AntCollapsePanel>
    <ant:AntCollapsePanel Header="This is panel header 3">
        <TextBlock Text="面板内容" TextWrapping="Wrap" />
    </ant:AntCollapsePanel>
</ant:AntCollapse>
```

手风琴模式用 `Accordion="True"`，任意时刻只保留一项展开：

```xml
<ant:AntCollapse Accordion="True">
    <ant:AntCollapsePanel Header="基础设置" IsExpanded="True">
        <TextBlock Text="面板内容" />
    </ant:AntCollapsePanel>
    <ant:AntCollapsePanel Header="高级设置">
        <TextBlock Text="更多内容" />
    </ant:AntCollapsePanel>
</ant:AntCollapse>
```

`CollapseSize` 提供三档高度：`Small` / `Middle`（默认）/ `Large`，对应标题行上下内边距 5 / 10 / 20；不设置即为中号。

```xml
<ant:AntCollapse CollapseSize="Large">
    <ant:AntCollapsePanel Header="This is large size panel header" />
</ant:AntCollapse>
```

**C# 调用**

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

### Popover 气泡卡片

```xml
<ant:AntPopover Title="标题" PopoverContent="这是气泡内容" Placement="TopLeft">
    <Button Content="Hover me" />
</ant:AntPopover>
```

`Placement` 有 12 个方向：`TopLeft` / `Top` / `TopRight`、`LeftTop` / `Left` / `LeftBottom`、`RightTop` / `Right` / `RightBottom`、`BottomLeft` / `Bottom` / `BottomRight`，角向会与触发器对应边缘对齐，气泡与触发区留 14px 间距；`LeftTop` 的气泡在按钮左侧、垂直居中于按钮，箭头贴住气泡右缘并落在按钮左侧的垂直中点；`LeftBottom` 在按钮左侧、`RightBottom` 在按钮右侧，且与按钮垂直居中；`RightTop`、`Right`、`RightBottom` 都在按钮右侧并与按钮垂直居中；所有气泡都与按钮保持间距，不覆盖按钮，箭头底边贴合气泡边缘，不叠进气泡也不留空隙。`Trigger` 默认 `Hover`，也可设为 `Click` / `Focus` / `Manual`；需要程序控制时绑定 `IsOpen` 即可，Popup 不做淡入淡出，避免切换瞬间底色看似消失。

Gallery 另有一个「贴边偏移」模拟窗体：深色窗口内的 `Scroll The Window` 按钮随内部 `ScrollViewer` 滚动，气泡实时跟随；上方空间不足时自动翻到下方并翻转箭头，水平方向按视口边界收敛，触发源完全滚出视口时气泡被视口裁掉。窗框右侧与底部各有一条深色滚动条，可横向、纵向拖动；内容画布 1200×800 大于 520×340 的窗框，初始横纵偏移都居中。另有「平滑移动」示例：4 个按钮共用一个提示气泡，在按钮间移动时气泡直接以 360ms SineEase EaseInOut 从当前位置平移到下一个落点，全程保持不透明，而不是关掉重开，离开面板后淡出。另有多彩示例：用 `Color` 指定气泡底色，8 种预设色、文字统一白色，并设 `ShowArrow="False"`。

「悬停点击弹出窗口」示例用 `Trigger="Manual"` 的单个 Popover 承载两张卡片：`MouseEnter` 延时打开 Hover 卡片，`Click` 切换成 Click 卡片并显示 `Close`；关闭后再次进入仍恢复 Hover 行为。点击按钮 / 气泡以外的页面或窗口失焦都会自动收起，Popup 打开时触发按钮 `MouseLeave` 也不会误关（160ms 轮询判断指针是否仍在按钮或气泡内）。

**C# 调用**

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

### Carousel 走马灯

```xml
<ant:AntCarousel Height="220" AutoPlay="True" Interval="3000"
                 ShowArrows="True" ShowDots="True" DotPosition="Top">
    <Border Background="#E6F4FF"><TextBlock Text="第一页" /></Border>
    <Border Background="#FFF1F0"><TextBlock Text="第二页" /></Border>
    <Border Background="#F6FFED"><TextBlock Text="第三页" /></Border>
</ant:AntCarousel>
```

`SelectedIndex` 双向可绑，`CurrentItem` 为只读当前项。不设置 `Width`、使用默认水平拉伸，轮播宽度就会跟随容器（窗口）变化；Gallery 的主示例与位置、进度条示例都已改为自适应宽度。`DotPosition` 可取 `Top` / `Bottom` / `Left` / `Right`（对应 antd 的 Top / Bottom / Start / End），代码中直接赋值即可动态调整指示点停靠位置：

```csharp
CarouselDotDemo.DotPosition = CarouselDotPosition.Left; // Start
CarouselDotDemo.DotPosition = CarouselDotPosition.Right; // End
```

自动轮播时给指示点加进度条，当前点会在固定轨道内从左端向右匀速延长，其他点保持短横、位置不随进度变化而重排：

```xml
<ant:AntCarousel Height="220" AutoPlay="True" Interval="3000"
                 ShowProgress="True" ShowDots="True" DotPosition="Bottom">
    <!-- 轮播项 -->
</ant:AntCarousel>
```

### QRCode 二维码

```xml
<!-- 基础 -->
<ant:AntQRCode Value="https://ant.design" Size="160" />

<!-- 自定义码点与底色 -->
<ant:AntQRCode Value="https://ant.design" Size="132"
               Foreground="#52C41A" Background="Transparent" />

<!-- 中心图标：自动升到 H 级纠错 -->
<ant:AntQRCode Value="https://ant.design" Size="132" Icon="{StaticResource LogoImage}" />

<!-- 四种状态，过期时点击刷新 -->
<ant:AntQRCode x:Name="StatusQr" Value="https://ant.design" Size="132"
               Status="Expired" Refresh="OnQrRefresh" />
```

```csharp
private void OnQrRefresh(object? sender, EventArgs e)
{
    StatusQr.Status = QRCodeStatus.Loading;
    // 重新取码后回到 Active
    Dispatcher.BeginInvoke(() => StatusQr.Status = QRCodeStatus.Active);
}
```

| 属性 / 事件 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `Value` | `string` | 空 | 编码内容，Byte 模式、版本 1–4 |
| `Size` | `double` | `160` | 整体边长（含留白），运行时可直接改 |
| `Foreground` | `Brush` | `Black` | 码点颜色 |
| `Background` | `Brush` | `White` | 底色，透明时只画码点 |
| `Icon` | `ImageSource` | `null` | 中心图标，默认占边长 22%，白底圆角衬底 |
| `IconSize` | `double` | `0` | 中心图标边长（像素），`0` 为按 22% 自动计算 |
| `Status` | `QRCodeStatus` | `Active` | `Active` / `Expired` / `Loading` / `Scanned` |
| `ErrorLevel` | `QrErrorLevel` | `M` | `L` / `M` / `Q` / `H`，带 `Icon` 时强制 `H` |
| `IsBordered` | `bool` | `true` | 四周留白与描边 |
| `Refresh` | `event` | — | 过期状态点击二维码时触发 |

`Value` 变更即重新编码并刷新；内容容量随纠错等级降低，超过当前版本容量会抛出 `ArgumentException`，Gallery 在输入时先按 UTF-8 字节数校验（版本 4 / M 级约 62 字节）。编码为 Byte 模式、版本 1–4，M/Q/H 的高版本会自动按 QR 规范分块并交织。**设置 `Icon` 时会自动把纠错等级提升到 H**，否则中心图标遮挡的模块无法还原、二维码会扫不出来。内容超限会抛出异常。

### Tour 漫游引导

```xml
<ant:AntTour x:Name="Guide"
             IsOpen="True" Current="0"
             ShowMask="True" ShowIndicator="True" ShowArrow="True"
             StepChanged="OnTourStepChanged"
             Closed="OnTourClosed"
             Finished="OnTourFinished" />
```

```csharp
Guide.Steps = new List<AntTourStep>
{
    new("第一步", "点击这里创建项目", CreateButton)
    {
        Placement = PlacementMode.Right,
        NextText = "开始",
    },
    new("第二步", "在这里查看结果", ResultPanel)
    {
        Cover = new Image { Source = ..., Height = 120 },
        PrevText = "返回",
        CloseText = "跳过",
    }
};

private void OnTourStepChanged(object? sender, int index)
    => Console.WriteLine($"切换到第 {index + 1} 步");

private void OnTourFinished(object? sender, EventArgs e)
    => Guide.IsOpen = false;
```

| 属性 / 事件 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `Steps` | `IEnumerable` | `null` | `AntTourStep` 集合，至少一项 |
| `IsOpen` | `bool` | `false` | 是否显示引导；关闭/完成时由控件置回 `false` |
| `Current` | `int` | `0` | 当前步骤索引，可双向绑定 |
| `ShowMask` | `bool` | `true` | 遮罩并把目标区域挖空 |
| `ShowIndicator` | `bool` | `true` | 显示「当前/总数」步骤指示 |
| `ShowArrow` | `bool` | `true` | 气泡指向目标的小三角 |
| `StepChanged` | `event` | — | 参数为新的步骤索引 |
| `Closed` | `event` | — | 点关闭按钮或把 `IsOpen` 置为 `false` 时触发 |
| `Finished` | `event` | — | 最后一步点完成时触发 |

`AntTourStep` 字段：`Title`、`Description`、`Target`（必须是有布局位置的 `FrameworkElement`）、`Cover`、`Placement`（`PlacementMode`，为空时上下交替）、`NextText` / `PrevText` / `CloseText`。最后一步的下一步按钮自动变成「完成」。

### Tree 树

```xml
<TreeView>
    <TreeViewItem Header="父节点" IsExpanded="True">
        <TreeViewItem Header="子节点 A" />
        <TreeViewItem Header="子节点 B" />
    </TreeViewItem>
</TreeView>
```

使用原生 `TreeView`，主题统一展开箭头、缩进与选中背景。

需要 antd 的组合能力时用 `ant:AntTree`：`IsCheckable` / `ShowLine` / `ShowIcon` / `IsBlockNode` 均是继承附加属性；`IsDraggable="True"` 开启拖放排序，节点可拖到另一节点的上下边缘（成为兄弟）或中间（成为子节点），拖拽时显示主色插入线，落点完成后触发 `ItemMoved`：

```xml
<ant:AntTree IsDraggable="True" ItemMoved="OnTreeItemMoved">
    <TreeViewItem Header="0-0" IsExpanded="True">
        <TreeViewItem Header="0-0-0" />
        <TreeViewItem Header="0-0-1" />
    </TreeViewItem>
    <TreeViewItem Header="0-1" />
</ant:AntTree>
```

```csharp
private void OnTreeItemMoved(object? sender, AntTreeItemMovedEventArgs e)
{
    // e.Item 被拖节点，e.Target 目标节点，e.Position 为 Before / After / Inside
}
```

拖动时以节点“头部”行高判断落点（展开的父节点不会把整棵子树算进判定范围），叶子节点只接受前后插入；展开箭头与勾选框上的点击不会触发拖拽。

节点需要异步加载子级时，在节点上设 `ant:AntTree.IsLoadable="True"`（即使没有子节点也会显示展开箭头）。展开后控件先插入「加载中」行（四个点半透明旋转），再触发 `LoadNode`；在事件里异步请求，完成后调用 `SetChildren`，失败调用 `Fail`：

```xml
<ant:AntTree LoadNode="OnTreeLoadNode">
    <TreeViewItem Header="Expand to load" ant:AntTree.IsLoadable="True" />
</ant:AntTree>
```

```csharp
private async void OnTreeLoadNode(object? sender, AntTreeNodeLoadEventArgs e)
{
    await Task.Delay(900);                       // 模拟请求
    e.SetChildren(new[]
    {
        new TreeViewItem { Header = "Tree Node" }
    });
    // 失败时：e.Fail();
}
```

加载成功后节点自动写入 `IsLoaded`，收起再展开不会重复请求；`SetChildren` 传入的子节点自身也可以继续标 `IsLoadable` 做逐级懒加载。

搜索用 `SearchValue`（绑定输入框即可，不区分大小写）：命中的节点整段子树保留并展开，命中文字用主色加粗高亮，不相关分支折叠隐藏；置空后恢复所有节点的可见性与原展开状态：

```xml
<TextBox x:Name="TreeSearchBox" TextChanged="OnTreeSearchChanged" />
<ant:AntTree x:Name="SearchTree">…</ant:AntTree>
```

```csharp
private void OnTreeSearchChanged(object sender, TextChangedEventArgs e)
    => SearchTree.SearchValue = TreeSearchBox.Text;
```

每个节点还能单独指定图标：`ant:AntTree.Icon` 接受字符串字形或任意 `FrameworkElement`（`Path`、图标控件等），未设置的节点继续使用 `ShowIcon` 的默认文件夹图标：

```xml
<ant:AntTree ShowIcon="True">
    <TreeViewItem Header="parent 1" ant:AntTree.Icon="☺">
        <TreeViewItem Header="leaf" ant:AntTree.Icon="☺" />
        <TreeViewItem Header="leaf" ant:AntTree.Icon="☹" />
    </TreeViewItem>
</ant:AntTree>
```

```csharp
var node = new TreeViewItem { Header = "leaf" };
AntTree.SetIcon(node, new Path { Data = Geometry.Parse("M 0 0 L 8 8"), Width = 12, Height = 12 });
```

树设置 `Height` 后超出内容在控件内部滚动，对应 antd 的虚拟滚动示例；不设 `Height` 时按内容自然撑开：

```xml
<ant:AntTree Height="240" Width="460">…</ant:AntTree>
```

滚动条使用全局 antd 风格样式（`Theme/Controls/AntScrollBar.xaml`）：8px 宽、无上下箭头、圆角滑块，滑块取 `AntTextTertiaryBrush` 并按主题自动变色，鼠标悬停/拖动时加深；该样式对所有 `ScrollViewer` 生效。

| 成员 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `IsCheckable` | 附加 `bool` | `false` | 节点前显示勾选框，父子级联三态 |
| `ShowLine` | 附加 `bool` | `false` | 节点之间画连接线 |
| `ShowIcon` | 附加 `bool` | `false` | 节点前显示默认文件夹图标 |
| `Icon` | 附加 `object` | `null` | 单节点图标：字符串字形或 `FrameworkElement` |
| `IsBlockNode` | 附加 `bool` | `false` | 节点撑满整行、整行可点 |
| `IsDraggable` | 附加 `bool` | `false` | 开启拖放，落点分 `Before` / `After` / `Inside` |
| `IsLoadable` | 附加 `bool` | `false` | 展开时走 `LoadNode` 异步加载，先显示加载行 |
| `IsLoaded` | 附加 `bool` | `false` | 已加载标记，收起再展开不重复请求 |
| `SearchValue` | `string` | `null` | 关键字过滤，命中路径保留并展开、文字高亮 |
| `ItemMoved` | `event` | — | `AntTreeItemMovedEventArgs`：`Item` / `Target` / `Position` |
| `LoadNode` | `event` | — | `AntTreeNodeLoadEventArgs`：`SetChildren(...)` / `Fail()` |

`AntTreeItemMovedEventArgs.Position` 取 `Before` / `After` / `Inside`；`AntTreeNodeLoadEventArgs.SetChildren` 传入的节点仍可继续标 `IsLoadable`，实现逐级懒加载。

### ScrollBar 滚动条

全局隐式样式，无需声明控件；所有 `ScrollViewer`（含 `ListBox`、`TreeView`、`DataGrid` 内部滚动）自动套用：

| 状态 | 表现 |
| --- | --- |
| 默认 | 8px 宽、无上下箭头、4px 圆角滑块，`AntTextTertiaryBrush` + 40% 不透明度 |
| 悬停 | 同一颜色，不透明度升到 70% |
| 拖动 | 不透明度升到 85% |
| 横向 | 高度变 8px、滑块最小宽度 20px |
| 深色主题 | 随 `ThemeManager` 自动换色，不写死颜色 |

单独控制某一块滚动区域时，直接给它设 `VerticalScrollBarVisibility="Auto"` / `HorizontalScrollBarVisibility="Auto"`，横向滚动条同样套用该样式。

---

## 6. 反馈

本章 11 个组件已按 antd 文档补齐 API 颗粒度，Gallery 的反馈页也按官方侧栏顺序（Alert → Drawer → Message → Modal → Notification → Popconfirm → Progress → Result → Skeleton → Spin → Watermark）重排，逐项细节见 `03-architecture.md` 的 5.21。

**C# 调用**

```csharp
// 全局样式已由主题接管，代码只需保证 ScrollViewer 允许滚动
ScrollViewer.SetVerticalScrollBarVisibility(ContentScroll, ScrollBarVisibility.Auto);
ScrollViewer.SetHorizontalScrollBarVisibility(ContentScroll, ScrollBarVisibility.Disabled);

// 代码滚动
ContentScroll.ScrollToVerticalOffset(0);
```

### Alert 警告提示

```xml
<ant:AntAlert Type="Success" Title="操作成功"
              Description="数据已保存" ShowIcon="True" IsClosable="True" />

<!-- 横幅 + 右侧操作区 + 自定义关闭文案 -->
<ant:AntAlert Type="Warning" Title="磁盘空间不足" Banner="True" CloseText="知道了" IsClosable="True">
    <ant:AntAlert.Action>
        <Button Content="去清理" ant:Ant.Variant="Link" Padding="0" />
    </ant:AntAlert.Action>
</ant:AntAlert>
```

`Type` 取 `Success` / `Info` / `Warning` / `Error`；`Banner` 去圆角边框满宽，`Action` 放右侧操作区，`CloseText` 替换默认 ✕。

**C# 调用**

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
using AntDesign.Wpf;

MessageService.Configure(top: 28, maxCount: 4);
MessageService.Show("已保存", AlertType.Success);
MessageService.Show("正在上传…", AlertType.Info, 1800, icon: "☁", key: "upload");
MessageService.CloseAll();
```

命令式调用，顶部居中堆叠、自动消失；`key` 相同的消息会替换旧条，`onClose` 在卡片关闭时回调。

### Notification 通知提醒

```csharp
NotificationService.Show(
    "部署完成",
    "生产环境已更新到 v1.2.0",
    AlertType.Success,
    4200,
    "查看",
    () => OpenReleasePage());
```

右上角卡片式通知，支持操作按钮与手动关闭。

```csharp
// 全局位置、边距、最多同时显示条数
NotificationService.Configure(NotificationPlacement.BottomRight, offset: 24, maxCount: 4);

// 带图标、关闭回调
NotificationService.Show(
    "同步失败",
    "网络中断，请稍后重试",
    AlertType.Error,
    durationMs: 6000,
    actionText: "重试",
    action: RetryUpload,
    closable: true,
    icon: "CloseCircleFilled",
    onClose: () => Log("notification closed"));

NotificationService.CloseAll();
```

| 参数 / 方法 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `title` | `string` | 必填 | 标题 |
| `description` | `string` | 必填 | 描述正文，自动换行 |
| `type` | `AlertType` | `Info` | `Info` / `Success` / `Warning` / `Error`，决定图标与强调色 |
| `durationMs` | `double` | `4200` | 自动关闭时长，`0` 为不自动关闭 |
| `actionText` / `action` | `string?` / `Action?` | `null` | 右侧操作按钮文案与回调 |
| `closable` | `bool` | `true` | 是否显示关闭按钮 |
| `icon` | `string?` | 按类型 | 覆盖默认 `AntIcon` 图标名 |
| `onClose` | `Action?` | `null` | 关闭后回调 |
| `Configure(...)` | — | `TopRight / 24 / 4` | 位置（四角）、边距、最大堆叠条数 |
| `CloseAll()` | — | — | 关闭当前所有通知 |

超过 `maxCount` 时最早的自动关闭；通知挂在独立无边框 `Window` 上，不阻塞主界面，也不随主窗口最小化消失。

### Modal 对话框

```xml
<ant:AntModal IsOpen="{Binding IsModalOpen, Mode=TwoWay}"
              Title="确认操作"
              DialogWidth="420"
              ShowClose="True"
              CloseOnMaskClick="True">
    <StackPanel>
        <TextBlock Text="确定要删除这条记录吗？" />
        <ant:AntSpace Orientation="Horizontal" Spacing="8" HorizontalAlignment="Right">
            <Button Content="取消" />
            <Button Content="确定" ant:Ant.Variant="Primary" ant:Ant.IsDanger="True" />
        </ant:AntSpace>
    </StackPanel>
</ant:AntModal>
```

`Footer` 可整体替换底部区域；`ModalSize` 取 `Small` / `Default` / `Large`（400 / 520 / 720，仍可用 `DialogWidth` 覆盖），`ShowMask` 控制遮罩，`CloseOnEsc` 控制 Esc 关闭，遮罩点击由 `CloseOnMaskClick` 控制。

**C# 调用**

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

```xml
<ant:AntDrawer IsOpen="{Binding IsDrawerOpen, Mode=TwoWay}"
               Title="筛选条件"
               Placement="Right"
               DrawerWidth="360"
               ShowClose="True">
    <StackPanel>
        <!-- 抽屉内容 -->
    </StackPanel>
</ant:AntDrawer>
```

`Placement` 取 `Left` / `Right` / `Top` / `Bottom`；`DrawerSize` 取 `Small` / `Default` / `Large`（320 / 378 / 736），`Extra` 放标题栏右侧内容，`ShowMask` 与 `CloseOnEsc` 控制遮罩和 Esc。

**C# 调用**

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

```xml
<ant:AntPopconfirm Title="删除确认"
                   Description="删除后不可恢复"
                   OkText="删除"
                   CancelText="取消"
                   IsOpen="{Binding IsConfirmOpen, Mode=TwoWay}">
    <Button Content="删除" ant:Ant.IsDanger="True" />
</ant:AntPopconfirm>
```

**C# 调用**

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

```xml
<!-- 线形：默认、成功段、异常、自定义文字、分段、端点、尺寸 -->
<ant:AntProgress Value="30" />
<ant:AntProgress Value="50" />
<ant:AntProgress Value="60" SuccessPercent="30" SuccessStrokeColor="#52C41A" />
<ant:AntProgress Value="70" Status="Exception" />
<ant:AntProgress Value="75" Format="{}{0} Days" />
<ant:AntProgress Value="50" Steps="5" StepsGap="2" />
<ant:AntProgress Value="75" LineCap="Butt" />
<ant:AntProgress Value="60" Size="Small" Width="240" />

<!-- 圆环：三种尺寸、分段、渐变 -->
<ant:AntProgress Type="Circle" Value="75" Width="120" Height="120" />
<ant:AntProgress Type="Circle" Value="90" Width="90" Height="90" />
<ant:AntProgress Type="Circle" Value="60" Width="60" Height="60" />
<ant:AntProgress Type="Circle" Value="50" Steps="10" StepsGap="4" Width="120" Height="120" />
<ant:AntProgress Type="Circle" Value="80" Width="120" Height="120">
    <ant:AntProgress.StrokeColor>
        <LinearGradientBrush StartPoint="0,0" EndPoint="1,1">
            <GradientStop Color="#1677FF" Offset="0" />
            <GradientStop Color="#52C41A" Offset="1" />
        </LinearGradientBrush>
    </ant:AntProgress.StrokeColor>
</ant:AntProgress>

<!-- 仪表盘：默认 75° 缺口、无缺口、180° 缺口且缺口朝上 -->
<ant:AntProgress Type="Dashboard" Value="75" Width="160" Height="140" />
<ant:AntProgress Type="Dashboard" Value="75" Width="160" Height="140" GapDegree="0" />
<ant:AntProgress Type="Dashboard" Value="75" Width="160" Height="140" GapDegree="180" GapPosition="Top" />

<!-- 数值位置：条内左/中/右、条外左/右、条下方居中 -->
<ant:AntProgress Value="0" InfoType="Inner" InfoAlign="Start" Height="20" StrokeWidth="20" />
<ant:AntProgress Value="50" InfoType="Inner" InfoAlign="Center" Height="20" StrokeWidth="20" />
<ant:AntProgress Value="60" InfoType="Inner" InfoAlign="End" Height="20" StrokeWidth="20" />
<ant:AntProgress Value="60" InfoType="Outer" InfoAlign="Start" />
<ant:AntProgress Value="50" InfoType="Outer" InfoAlign="Center" />
```

| 属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `Value` | `double` | `0` | 当前百分比，按 `0`–`100` 截断后绘制 |
| `Type` | `AntProgressType` | `Line` | `Line` / `Circle` / `Dashboard` |
| `Status` | `AntProgressStatus` | `Normal` | `Normal` / `Active` / `Success` / `Exception`，决定配色与图标 |
| `ShowInfo` | `bool` | `true` | 是否显示数值/状态文字 |
| `StrokeWidth` | `double` | `8` | 线形为像素；圆环/仪表盘为画布宽度的百分比（默认 8%） |
| `StrokeColor` | `Brush` | 主色 | 任意 Brush，支持 `LinearGradientBrush` 渐变 |
| `TrailColor` | `Brush` | 填充色 | 未完成轨道颜色 |
| `SuccessPercent` | `double` | `0` | 追加一段成功占比（画在已完成段之后） |
| `SuccessStrokeColor` | `Brush` | 成功色 | 成功段颜色 |
| `Steps` | `int` | `0` | 分段数量，`0` 为连续进度；圆环/仪表盘按弧长切段 |
| `StepsGap` | `double` | `2` | 分段之间的空隙（线形为像素，圆弧为角度折算） |
| `Format` | `string` | 空 | `{0}` 百分比、`{1}` 成功占比；留空时按状态显示百分比或图标 |
| `LineCap` | `AntProgressLineCap` | `Round` | `Round` / `Butt` / `Square`，Square 两端外扩半个线宽 |
| `Size` | `AntProgressSize` | `Default` | `Small` 时线宽 `min(6, StrokeWidth)`、文字 12px |
| `InfoType` | `AntProgressInfoType` | `Outer` | `Outer` 条外、`Inner` 条内 |
| `InfoAlign` | `AntProgressInfoAlign` | `End` | `Start` / `Center` / `End`；`Outer + Center` 落到条下方 |
| `GapDegree` | `double` | `75` | 仪表盘缺口角度，`0`–`295` |
| `GapPosition` | `AntProgressGapPosition` | `Bottom` | `Top` / `Bottom` / `Left` / `Right` |

动态进度用 `DispatcherTimer` 改 `Value` 即可，控件按属性变化重绘，无需手动调用 `InvalidateVisual`：

```csharp
private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(160) };

public MainWindow()
{
    InitializeComponent();
    _timer.Tick += (_, _) =>
    {
        DynamicLine.Value = DynamicLine.Value >= 100 ? 0 : DynamicLine.Value + 1;
        DynamicCircle.Value = DynamicCircle.Value >= 100 ? 0 : DynamicCircle.Value + 1;
    };
    Loaded += (_, _) => _timer.Start();
    Unloaded += (_, _) => _timer.Stop();
}
```

`Status="Success"` / `Exception` 且 `Format` 留空时，100% 显示对勾、异常显示叉号；`ShowInfo="False"` 只保留图形。圆环画布宽高由 `Width` / `Height` 决定，正方形最稳定；宽或高 ≤20 时自动隐藏圈内文字。

### Skeleton 骨架屏

```xml
<ant:AntSkeleton Rows="3" ShowAvatar="True" ShowTitle="True" IsActive="True" />
<ant:AntSkeleton Rows="4" ShowTitle="False" AvatarShape="Square" AvatarSize="48" Round="True" />
<ant:AntSkeleton Loading="{Binding IsLoading}">
    <ant:AntSkeleton.Content>
        <TextBlock Text="加载完成后的真实内容" />
    </ant:AntSkeleton.Content>
</ant:AntSkeleton>
```

`AvatarShape` 取 `Circle` / `Square`，`TitleWidth` 控制标题条宽度，`Round` 把骨架条变胶囊，`Loading=False` 时渲染 `Content`。

**C# 调用**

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

```xml
<ant:AntSpin IsSpinning="{Binding IsLoading}" Tip="加载中..." />
<ant:AntSpin SpinSize="Large" Delay="600" Tip="同步中…" />
<ant:AntSpin SpinSize="Small" IsSpinning="False" />
```

`SpinSize` 取 `Small` / `Default` / `Large`（14 / 20 / 32）；`Delay` 延迟若干毫秒后才显示指示器；有 `Tip` 时控件宽度自适应、文案横排。

**C# 调用**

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

```xml
<ant:AntWatermark WatermarkText="Ant Design"
                  WatermarkFontSize="14"
                  WatermarkOpacity="0.25"
                  WatermarkRotate="-22"
                  WatermarkGap="80"
                  WatermarkColor="{DynamicResource AntErrorBrush}">
    <Border Height="240">
        <!-- 需要加水印的内容 -->
    </Border>
</ant:AntWatermark>
```

---

## 7. 其他

**C# 调用**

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

### BorderBeam 边框流光

为容器圆角边框提供持续环绕的装饰性高亮，不承载业务状态，适合登录面板、推荐卡片、AI 模块和重点 CTA 区域。直接继承 `Border`，原有内容与边框属性全部可用。

默认值对齐 antd 6.x：`Duration=6`、`LineWidth=1`、`Size=100`。基础用法：

```xml
<ant:AntBorderBeam CornerRadius="12" BorderThickness="1"
                   BorderBrush="{DynamicResource AntBorderSecondaryBrush}"
                   Background="{DynamicResource AntBgContainerBrush}"
                   Padding="24">
    <StackPanel>
        <TextBlock Text="进行中的任务" FontSize="16" FontWeight="SemiBold" />
        <TextBlock Text="默认使用主题主色，正向绕行。" Margin="0,6,0,0" />
    </StackPanel>
</ant:AntBorderBeam>
```

渐变停靠点使用 0~100 的 `Percent`，组件会把它们映射到可见光束段，并为尾部透明过渡预留空间：

```xml
<ant:AntBorderBeam CornerRadius="12" Size="120" LineWidth="2">
    <ant:AntBorderBeam.ColorStops>
        <x:Array Type="{x:Type ant:AntBorderBeamColorStop}">
            <ant:AntBorderBeamColorStop Color="#1677FF" Percent="0" />
            <ant:AntBorderBeamColorStop Color="#36CFC9" Percent="52" />
            <ant:AntBorderBeamColorStop Color="#95DE64" Percent="100" />
        </x:Array>
    </ant:AntBorderBeam.ColorStops>
    <TextBlock Text="Ocean" />
</ant:AntBorderBeam>
```

逐条配置时用 `Items`，数组长度优先于 `Count`，未设置的字段继承外层 `Color`/`LineWidth`/`Outset`/`Size`：

```xml
<ant:AntBorderBeam CornerRadius="12" LineWidth="2">
    <ant:AntBorderBeam.Items>
        <x:Array Type="{x:Type ant:AntBorderBeamItem}">
            <ant:AntBorderBeamItem Color="#1677FF" Size="80" />
            <ant:AntBorderBeamItem Color="#52C41A" Size="48" LineWidth="3" Outset="4" />
            <ant:AntBorderBeamItem Color="#EB2F96" Size="96" LineWidth="2" Outset="8" />
        </x:Array>
    </ant:AntBorderBeam.Items>
    <TextBlock Text="被强调的容器内容" />
</ant:AntBorderBeam>
```

非等比圆角直接使用 `CornerRadius` 的四值语法；悬停显隐可用 `BeamOpacity`，不会影响容器内容：

```xml
<ant:AntBorderBeam CornerRadius="20,20,0,0" LineWidth="2">
    <TextBlock Text="Activity stream" />
</ant:AntBorderBeam>
```

| 属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `Color` | `Brush` | `null` | WPF 纯色或渐变；空值取 `ColorStops` 或主题 `AntPrimaryBrush` |
| `ColorStops` | `IEnumerable<AntBorderBeamColorStop>` | `null` | 按 0~100 声明渐变，优先于 `Color` |
| `Count` | `int` | `1` | 均匀分布的光束数量，正整数值；设置 `Items` 时以条目数为准 |
| `Duration` | `double` | `6` | 绕边框一周所需秒数 |
| `Items` | `IEnumerable<AntBorderBeamItem>` | `null` | 逐条配置颜色、线宽、外扩、尺寸 |
| `LineWidth` | `double` | `1` | 流光线宽（像素） |
| `Outset` | `double` | `0` | 流光层相对容器边缘的外扩距离（像素），裁剪容器可设为 0 |
| `Size` | `double` | `100` | 可见流光段长度（像素）；官方语义为方形渐变层边长，WPF 用实线渐变段近似 |
| `IsPlaying` | `bool` | `true` | 是否播放；设为 false 会冻结在当前位置 |

| `Reverse` | `bool` | `false` | 反向环绕 |
| `BeamOpacity` | `double` | `1` | 只作用于流光层的透明度，用于悬停显隐 |
| `RespectReducedMotion` | `bool` | `true` | 系统关闭客户端动画时自动隐藏流光 |

`AntBorderBeamItem` 含 `Color`、`ColorStops`、`LineWidth`、`Outset`、`Size`，为 null 时继承外层。

> `Size` 差异：antd 用旋转方形渐变层叠加圆角遮罩，`size` 是方形边长；WPF 没有等效的 CSS mask 管线，这里沿圆角路径绘制连续实线和渐变透明度，`Size` 表示可见段长度。其余 `color`/`count`/`duration`/`lineWidth`/`outset`/`items` 语义与官方一致。

**C# 调用**

```csharp
var beam = new AntBorderBeam
{
    CornerRadius = new CornerRadius(12),
    Padding = new Thickness(24),
    Duration = 6,
    LineWidth = 2,
    Count = 2,
    Size = 120,

    Reverse = true,
    ColorStops = new[]
    {
        new AntBorderBeamColorStop { Color = Color.FromRgb(0x16, 0x77, 0xFF), Percent = 0 },
        new AntBorderBeamColorStop { Color = Color.FromRgb(0x36, 0xCF, 0xC9), Percent = 52 },
        new AntBorderBeamColorStop { Color = Color.FromRgb(0x95, 0xDE, 0x64), Percent = 100 }
    }
};

beam.Child = new TextBlock { Text = "被强调的容器内容" };
beam.IsPlaying = false;       // 冻结在当前位置
beam.BeamOpacity = 0.2;       // 仅调暗流光，不影响内容
```

### Affix 固钉

```xml
<ScrollViewer Height="360" VerticalScrollBarVisibility="Auto">
    <StackPanel>
        <Border Height="120" Background="{DynamicResource AntFillQuaternaryBrush}" />
        <ant:AntAffix OffsetTop="16">
            <Button Content="固定在顶部" ant:Ant.Variant="Primary" />
        </ant:AntAffix>
        <Border Height="900" Background="{DynamicResource AntFillSecondaryBrush}" />
    </StackPanel>
</ScrollViewer>
```

```xml
<!-- 同一页面多处固钉：各自设置吸附阈值 -->
<ant:AntAffix OffsetTop="8">…</ant:AntAffix>
<ant:AntAffix OffsetTop="56">…</ant:AntAffix>
```

| 属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `OffsetTop` | `double` | `0` | 距离滚动容器顶部的吸附阈值（像素） |

控件在 `Loaded` 时向上查找最近的 `ScrollViewer` 并订阅滚动；内容通过 `TranslateTransform` 下移，占位仍留在文档流中，离开滚动容器即失效。只实现 antd 的 `offsetTop`，没有 `offsetBottom` 与自定义 `target`，需要底部吸附时用外层 `Grid` + `VerticalAlignment="Bottom"` 自行固定。

**C# 调用**

```csharp
var affix = new AntAffix
{
    OffsetTop = 16,
    Content = new Button { Content = "固定在顶部" }
};

// 固钉位置由滚动容器自动计算，无需手动刷新
```

### BackTop 回到顶部

见「通用 / BackTop」，常用于长页面右下角。

---

## 8. 常见组合示例

```xml
<ant:AntCard Header="用户信息" Extra="{Binding EditButton}" IsHoverable="True">
    <ant:AntSpace Orientation="Vertical" Spacing="12">
        <ant:AntSpace Orientation="Horizontal" Spacing="12" Align="Center">
            <ant:AntAvatar Content="A" Shape="Circle" />
            <ant:AntText Text="Ant Design" IsStrong="True" />
            <ant:AntTag Content="活跃" Color="Success" />
        </ant:AntSpace>

        <ant:AntDescriptions ColumnCount="2">
            <ant:AntDescriptions.ItemsSource>
                <x:Array Type="{x:Type ant:AntDescriptionItem}">
                    <ant:AntDescriptionItem Label="角色" Value="管理员" />
                    <ant:AntDescriptionItem Label="部门" Value="前端组" />
                </x:Array>
            </ant:AntDescriptions.ItemsSource>
        </ant:AntDescriptions>

        <ant:AntSpace Orientation="Horizontal" Spacing="8">
            <Button Content="编辑" ant:Ant.Variant="Primary" />
            <Button Content="更多" />
        </ant:AntSpace>
    </ant:AntSpace>
</ant:AntCard>
```

---

## 9. 已知限制

- `AntAnchor` 在 `ScrollViewer` 内只渲染约一行，Gallery 已用自建右侧目录替代。
- `AntUpload` 只做本地选择与列表展示，不包含网络上传。
- `AntTour` 的 `Target` 需在打开时已完成布局，否则浮层定位会偏移。
- 主窗体 `AntWindow` 需在 `WindowChrome` 环境下使用，最大化行为已处理任务栏遮挡。

**C# 调用**

```csharp
var backTop = new AntBackTop
{
    Target = ContentScroll,          // 页面里的 ScrollViewer
    VisibilityDistance = 200         // 滚动超过 200px 才出现
};

// 手动滚回顶部
ContentScroll.ScrollToTop();
```









## 10. 大数据、RTL、无障碍与面量地图（1.1.0）

### 10.1 十万行虚拟化表格

```xml
<ant:AntTable x:Name="BigTable" Height="420" EnableVirtualization="True" IsReadOnly="True">
    <ant:AntTable.Columns>
        <DataGridTextColumn Header="编号" Binding="{Binding Code}" />
        <DataGridTextColumn Header="金额" Binding="{Binding Amount}" ant:AntTable.ColumnAlign="Right" />
    </ant:AntTable.Columns>
</ant:AntTable>
```

```csharp
BigTable.ItemsSource = rows;          // 10 万行实测：生成 33ms、挂载 327ms
int realized = BigTable.RealizedRowCount;   // 典型 7~20，随可视区域变化
```

`EnableVirtualization` 默认 `true`，即 antd `Table virtual`：`EnableRowVirtualization` / `EnableColumnVirtualization` 同时打开，`VirtualizationMode = Recycling`，`ScrollUnit = Item`。十万行下关闭虚拟化会一次性实例化全部行，只适合万级以内数据。

### 10.2 RTL 与紧凑模式

```csharp
ThemeManager.ToggleCompact();     // 控件高 32→28，AntPadding* / AntSpace* 同步收紧；幂等
ThemeManager.ToggleDirection();   // 整窗 FlowDirection=RightToLeft，已打开的窗口一起翻转
var window = new Window();
ThemeManager.ApplyDirectionTo(window);   // 新建窗口时补一次
```

紧凑模式通过覆盖令牌实现（`AntControlHeightSM/ControlHeight/ControlHeightLG`、`AntPadding*`、`AntSpaceMD/LG/XL/XXL`），关闭时移除覆盖层回到原值，不会层层叠加。

RTL 只镜像**布局**：仪表盘、图表、环形进度等自绘控件内部固定按 LTR 绘制（1.1.2 起的镜像保护），数值、刻度、标题不会倒置；窗口或容器直接写 `FlowDirection="RightToLeft"` 同样生效。

| RTL 下的仪表盘 |
| --- |
| ![RTL 仪表盘](images/22-rtl-gauge.png) |

### 10.3 无障碍

控件默认通过 `AntAutomationPeer` 暴露语义，读屏与自动化测试可直接取：

| 控件 | ControlType | 名称来源 |
| --- | --- | --- |
| `AntTag` / `AntStatistic` | `Text` | `Content` / `Title` |
| `AntProgress` / `AntProgressRing` / `AntGauge` | `ProgressBar` | `Title` + `Value`（如「可用率 72%」） |
| 各类图表 / `AntDotMap` / `AntChoroplethMap` | `Image` | `Title` |
| `AntTable`、`AntInput` 等原生派生控件 | 沿用 WPF 自带 peer | 原生 |

自定义时可用 `AutomationProperties.Name / HelpText / AutomationId` 覆盖。

### 10.4 面量地图

```xml
<ant:AntChoroplethMap x:Name="RevenueMap" Height="320"
                      LowColor="#E6F0FF" HighColor="#1677FF"
                      LegendTitle="营收（万元）" Format="{}{0:#,0} 万" />
```

```csharp
RevenueMap.GeoJson = geoJsonText;   // FeatureCollection，Polygon / MultiPolygon
RevenueMap.Data = regions;          // [{ name = "华东", value = 3120 }]
```

经纬度只用于等比投影（y 轴取负翻转），不做地理编码；`LabelMinArea` 控制小区域是否标注，`ShowLegend` 控制左下角色阶图例。Gallery 演示用的是七大区简化多边形，替换成行政区划 GeoJSON 即可上线。
