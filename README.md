# AntDesign.Wpf

![AntDesign.Wpf 图标](src/AntDesign.Wpf/Assets/icon.png)

[![NuGet](https://img.shields.io/nuget/v/AntDesignWpf.svg?label=NuGet)](https://www.nuget.org/packages/AntDesignWpf) [![NuGet downloads](https://img.shields.io/nuget/dt/AntDesignWpf.svg?label=downloads)](https://www.nuget.org/packages/AntDesignWpf) [![Release](https://img.shields.io/github/v/release/limingbo2046/AntDesignWpf.svg?label=release)](https://github.com/limingbo2046/AntDesignWpf/releases) [![License](https://img.shields.io/badge/license-MIT-yellow.svg)](LICENSE)

一套面向 **WPF + .NET 9** 的 [Ant Design](https://ant.design/) 风格 UI 库。工程结构对标 [MaterialDesignInXamlToolkit](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit)，组件语义参考 antd 的 React / Vue 实现，零第三方依赖。

![总览](docs/images/01-overview.png)

## 交付内容

| 内容 | 位置 |
| --- | --- |
| 设计理念整理 | [`docs/01-antd-design-principles.md`](docs/01-antd-design-principles.md) |
| 组件盘点与实现矩阵 | [`docs/02-component-inventory.md`](docs/02-component-inventory.md) |
| 架构设计（对标 MDIX） | [`docs/03-architecture.md`](docs/03-architecture.md) |
| Flexbox 实现说明（对标 MDN） | [`docs/04-flexbox.md`](docs/04-flexbox.md) |
| 组件补全工作列表与验收证据 | [`docs/05-component-worklist.md`](docs/05-component-worklist.md) |
| 组件代码使用说明 | [`docs/06-component-usage.md`](docs/06-component-usage.md) |
| 全库组件 API 参考（自动生成） | [`docs/07-api-reference.md`](docs/07-api-reference.md) |
| 全库组件 C# 调用示例 | [`docs/08-code-samples.md`](docs/08-code-samples.md) |
| 图表演示与官网对齐记录 | [`docs/09-charts-web-to-wpf.md`](docs/09-charts-web-to-wpf.md) |
| 图表颗粒度对照 | [`docs/11-chart-granularity.md`](docs/11-chart-granularity.md) |
| 全库对照审计（115 控件 / 0 崩溃 / 覆盖率 100%） | [`docs/12-component-audit.md`](docs/12-component-audit.md) |
| Gallery 用法示例与注释规范 | [`docs/13-gallery-samples.md`](docs/13-gallery-samples.md) |
| NuGet 打包与发布 | [`docs/14-nuget-packaging.md`](docs/14-nuget-packaging.md) |
| 库源码 | [`src/AntDesign.Wpf`](src/AntDesign.Wpf) |
| Gallery 演示 | [`src/AntDesign.Wpf.Gallery`](src/AntDesign.Wpf.Gallery) |
| 页面截图 | [`docs/images`](docs/images) |

## 设计理念（摘要）

antd 的四个价值观 —— **自然 Natural、确定 Certain、意义感 Meaningful、生长性 Growing**，在 WPF 侧被转译成以下可执行规则：

- **令牌先行**：颜色、字号、间距、圆角、阴影、动效时长全部收敛到 `Theme/Tokens/*.xaml`，控件模板内不出现硬编码色值。
- **语义对齐**：antd 的 `props` 映射为依赖属性 / 附加属性（`ant:Ant.Variant`、`ant:Ant.IsDanger`、`ant:Ant.IsLoading`…），`children` 映射为 `ContentControl` / `ItemsControl`。
- **主题即资源字典**：`ConfigProvider` 对应 `ThemeManager`，换肤只替换 `MergedDictionaries`，不重建窗口。
- **原生优先**：能在原生控件上重写 `ControlTemplate` 的就不新建类，保留键盘、焦点、无障碍与输入法语义。

完整推导见 [`docs/01-antd-design-principles.md`](docs/01-antd-design-principles.md)。

## 组件规模

antd 官方 5.x 约 **68–72 个组件**（按「组件 + 子组件 + 变体」口径统计，随版本增删）。本库当前实现 **115 个可运行控件**（含 Card.Meta、Collapse.Panel 这类子组件，不含事件参数与转换器），覆盖主要分组的主干：

| 分组 | 代表实现 |
| --- | --- |
| 通用 | Button、Icon（996 个 antd 原生图标：447 Outlined + 249 Filled + 300 TwoTone）、Typography、Divider、Space、FloatButton（含 Group）、BackTop |
| 布局 | Divider、Space、Flex、Grid、Layout、主窗体 AntWindow、Splitter、Masonry |
| 导航 | Breadcrumb、Dropdown、Steps、Tabs、Menu、Pagination、Segmented |
| 数据录入 | Input、AutoComplete、Select、TimePicker、DatePicker、Cascader、Transfer、ColorPicker、Upload、Checkbox、Radio、Switch、Slider、Rate、Form |
| 数据展示 | Avatar、Badge、Calendar、Card、Carousel、Collapse、Descriptions、Empty、Image、GifImage、Listy、Popover、QRCode、Segmented、Statistic、Table、Tag、Timeline、Tooltip、Tour、Tree（List 已废弃） |
| 反馈 | Alert、Drawer、Message、Modal、Notification、Popconfirm、Progress、Result、Skeleton、Spin、Watermark（按 antd 侧栏顺序） |
| 其他 | Affix、BorderBeam |
| 仪表 | Gauge（圆形仪表：指针、刻度、量程、状态色、值变化缓动）、Clock（工业电子时钟：七段数码管、日期与星期）、FlipClock（翻页时钟：上下分片卡片逐秒翻落、可固定时刻） |
| 图表 | Line（折线图：line / smooth / vh / hv / hvh / trail 六种形状、变宽折线、面积填充、多系列与图例、按系列设置线型（SeriesStyle）、框选过滤、点击取值（ElementClick / GetDataAt）、跨过缺失值（ConnectNulls / ConnectStroke）、同色多折线（LineColor / colorField 常量色）、指数归一化（Normalize / NormalizeBasis）、按分类分段着色（SegmentField / SegmentColors）、阈值分色（Threshold）、末端标注（ShowEndLabel / EndLabelField）、图上标注（Annotations / ChartAnnotation）、范围滑块（ShowSlider）、导出 PNG / base64）<br>Column（柱状图：单系列 / 分组 / 堆叠 / 百分比堆叠、柱宽上限与组内留白、背景柱、按值着色、区间柱、数值标签、总量标注、转化率、堆叠连接带、区间标注、范围滑块与横向滚动、点击取值、立体柱（ThreeD）、图片图例（SeriesImages）、图标轴标签（AxisIcons / AxisIconField）、导出）<br>Bar（条形图：与 Column 配置一致、坐标转置，单系列 / 分组 / 堆叠 / 百分比堆叠、区间条（Y1Field）、背景条与占比文字、按类别着色（ColorField）、空心条（Hollow）、数值标签、转化率（ConversionTag）、倒影（ReverseX）、排序（SortDescending）、纵向滚动、图例筛选、点击取值、导出）<br>Area（面积图：直线 / 平滑 / 两种阶梯、竖向渐变、堆叠、百分比堆叠、对称流图、Y1Field 区间带、数据点、标签、图例筛选、悬停提示、点击取值）<br>Pie（饼图：环图中心文字、玫瑰图、四分之一圆、圆角扇区、径向堆叠、内 / 外 / 蜘蛛标签、百分比）<br>Scatter（散点 / 气泡：按类着色、大小映射、多形状、单变量抖动、线性趋势线、零值线）<br>Funnel（漏斗：金字塔 / 梯形、横向、转化率、镜像对比）<br>Heatmap / Histogram / Liquid / Gauge / Radar / RadialBar / Waterfall / Bullet / BidirectionalBar / DualAxes / Tiny<br>Treemap / Sunburst / CirclePacking（统一 Name / Value / Parent 层级模型）<br>Sankey / WordCloud / Venn / Box / Violin / Stock（K 线 + 均线） |

逐项清单与 Roadmap 见 [`docs/02-component-inventory.md`](docs/02-component-inventory.md)。

## 快速开始

### 0. 从 NuGet 安装（推荐）

```powershell
dotnet add package AntDesignWpf
```

已发布：<https://www.nuget.org/packages/AntDesignWpf>（当前 `1.1.2`）。本地产物 `artifacts/nuget/AntDesignWpf.1.1.2.nupkg`，含 `icon.png`、`LICENSE`、包说明与 `.snupkg` 符号包；GitHub 仓库 <https://github.com/limingbo2046/AntDesignWpf> 与 nuget.org 页面通过 `RepositoryUrl` / `PackageProjectUrl` 互相指向；打包与发布流程见 [`docs/14-nuget-packaging.md`](docs/14-nuget-packaging.md)。

### 1. 引用工程

```xml
<ProjectReference Include="..\AntDesign.Wpf\AntDesign.Wpf.csproj" />
```

目标框架需为 `net9.0-windows` 并启用 WPF：

```xml
<TargetFramework>net9.0-windows</TargetFramework>
<UseWPF>true</UseWPF>
```

### 2. 合并主题

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="pack://application:,,,/AntDesign.Wpf;component/Theme/AntDesignTheme.Light.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

### 3. 使用控件

```xml
<Button Content="主要按钮" ant:Ant.Variant="Primary" />
<Button Content="危险操作" ant:Ant.Variant="Primary" ant:Ant.IsDanger="True" />
<TextBox ant:Ant.Placeholder="请输入用户名" />
<ant:AntCard Header="卡片标题">卡片内容</ant:AntCard>

<ant:AntSteps Current="1">
    <ant:AntStepItem Title="创建项目" Status="Finish" />
    <ant:AntStepItem Title="配置环境" Status="Process" />
</ant:AntSteps>

<!-- 图标：直接写 antd 图标名，996 个已内置（447 Outlined + 249 Filled + 300 TwoTone） -->
<ant:AntIcon Icon="HomeOutlined" FontSize="24" />
<ant:AntIcon Icon="StarFilled" Foreground="{DynamicResource AntGoldBrush}" />
<ant:AntIcon Icon="CheckCircleTwoTone" TwoToneColor="{DynamicResource AntGreenBrush}" />
<ant:AntIcon Icon="LoadingOutlined" IsSpin="True" />
```

> 跨程序集引用时，XAML 命名空间必须带程序集：
> `xmlns:ant="clr-namespace:AntDesign.Wpf;assembly=AntDesign.Wpf"`

### 4. 运行时换肤

```csharp
ThemeManager.UseDark();          // 切换暗色
ThemeManager.Toggle();           // 明暗互切
ThemeManager.SetPrimaryColor("#722ED1"); // 等价于 ConfigProvider 的 colorPrimary
ThemeManager.ToggleCompact();    // 紧凑模式（等价 compactAlgorithm）：控件高 32→28、内边距/间距同步收紧
ThemeManager.ToggleDirection();  // RTL（等价 direction="rtl"）：整窗 FlowDirection 镜像，已开窗口一并切换；仪表盘/图表等自绘控件自动保持文字正读
MessageService.Show("保存成功", AlertType.Success);
```

```xml
<!-- 单个窗口只想局部镜像时，也可以只对容器设 FlowDirection -->
<StackPanel FlowDirection="RightToLeft">
    <ant:AntAlert Message="右侧标题、左侧图标的镜像布局" Type="Info" />
</StackPanel>
```

### 5. 大数据表格与无障碍

```xml
<!-- 十万行：AntTable 默认开启行/列虚拟化（Recycling 复用容器），挂载后只实例化可视行 -->
<ant:AntTable x:Name="BigTable" Height="420" EnableVirtualization="True" IsReadOnly="True">
    <ant:AntTable.Columns>
        <DataGridTextColumn Header="编号" Binding="{Binding Code}" />
        <DataGridTextColumn Header="金额" Binding="{Binding Amount}" ant:AntTable.ColumnAlign="Right" />
    </ant:AntTable.Columns>
</ant:AntTable>
```

```csharp
BigTable.ItemsSource = hundredThousandRows;   // 10 万行，实测挂载约 0.3s
int realized = BigTable.RealizedRowCount;      // 当前真正实例化的行容器数（典型 7–20 个）

// 无障碍：控件自带 AntAutomationPeer，读屏能拿到类型、名称与帮助文本
var peer = UIElementAutomationPeer.CreatePeerForElement(myTag);
Console.WriteLine(peer.GetAutomationControlType());  // Text / ProgressBar / Image …
```

## 主题与令牌

```
src/AntDesign.Wpf/Theme/
├── Tokens/
│   ├── AntColor.Light.xaml   # 主色 #1677FF、成功 #52C41A、警告 #FAAD14、错误 #FF4D4F…
│   ├── AntColor.Dark.xaml    # 容器 #141414、浮层 #1F1F1F、正文 #E6E6E6…
│   ├── AntTypography.xaml    # 12 / 14 / 16 / 20 / 24 / 30 / 38
│   ├── AntLayout.xaml        # 4px 网格、控件高 24 / 32 / 40、圆角 4 / 6 / 8 / 999
│   ├── AntElevation.xaml     # 四级阴影（卡片 / 浮层 / 弹窗 / 提示）
│   └── AntMotion.xaml        # 0.1s / 0.2s / 0.3s 与缓动曲线
├── Controls/                 # Button / Input / Display / Navigation / Feedback 五份样式字典
├── AntConverters.xaml
├── AntDesignTheme.Light.xaml
├── AntDesignTheme.Dark.xaml
└── AntDesignTheme.Defaults.xaml
```

两级字典：**令牌层**只声明颜色/尺寸语义，**控件层**只引用 `DynamicResource`。因此换肤 = 替换令牌字典，所有控件自动响应。

## 项目结构（对标 MDIX）

| MaterialDesignInXamlToolkit | 本项目 |
| --- | --- |
| `MaterialDesignThemes.Wpf`（主题 + 控件 + 转换器） | `AntDesign.Wpf`（`Theme/` + `Controls/` + `Controls/*.cs`） |
| `MaterialDesignDemo`（演示站） | `AntDesign.Wpf.Gallery`（十个页面 + 主题切换） |
| `PaletteHelper` / `BundledTheme` | `ThemeManager` / `AntDesignTheme.Light|Dark.xaml` |
| 原生控件样式覆盖 | 原生控件重写模板 + 少量派生控件 |

```
AntDesign.sln
├── docs/
├── src/
│   ├── AntDesign.Wpf/
│   │   ├── Controls/            # Ant 附加属性、派生控件、转换器、ThemeManager、MessageService
│   │   └── Theme/               # 令牌、控件样式、主题入口
│   └── AntDesign.Wpf.Gallery/   # WinExe 演示程序
│       ├── GalleryPages.cs      # 页面清单、副标题与按需工厂
│       ├── MainWindow.xaml      # 页头 / 内容宿主 / 锚点栏 / 全局弹层
│       ├── MainWindow.xaml.cs   # 导航、锚点目录、主题入口
│       ├── MainWindow.Capture.cs# 整站与单控件截图管线
│       └── Pages/               # 九个演示页
└── README.md
```

## Gallery

```bash
dotnet build AntDesign.sln
dotnet run --project src/AntDesign.Wpf.Gallery
```

十个页面分别演示通用、布局、导航、数据录入、数据展示、反馈、其他、仪表、图表与总览。主窗体标题为 `Navigation One`：左侧导航默认展开并常驻，点击页面不会收起，只有再次点击左上角圆形 LOGO 才关闭。Light / Dark 与主色切换位于页头右侧；图表页每个一级大类末尾还附「用法示例」：同一能力的 C# 与 XAML 两段代码，可一键复制。每个页面右侧会根据章节标题自动生成锚点目录，点击滚动到对应位置，当前章节蓝色高亮。

页面按需创建并预热：启动时只实例化「总览」，随后在主线程空闲时逐个预建其余页面（只解析 XAML 与填数据，不挂进可视树，`Loaded` 与布局时序保持不变），因此正常使用时切换分类只剩可见性切换。若某页尚未预热就被点开，内容区先显示 Spin 加载遮罩，再在遮罩后面完成构建、首帧布局与锚点扫描，不会出现「界面没反应」的卡顿感。锚点扫描结果按「页面 + 内容宽度」缓存，切回看过的页面不再重新扫描整棵视觉树，窗口宽度变化后自动重建。锚点上下级由章节字号决定（20px 一级、15px 二级），颜色全部走 `DynamicResource`，明暗主题与主色切换后即时跟随。

| 角色 | 文件 |
| --- | --- |
| 页面清单与工厂 | `GalleryPages.cs` |
| 导航、懒加载、锚点 | `MainWindow.xaml.cs` |
| 截图管线 | `MainWindow.Capture.cs` |

| 通用（按钮分类上） | 通用（按钮分类中） |
| --- | --- |
| ![通用](docs/images/02-general.png) | ![按钮中段](docs/images/02b-general-buttons-2.png) |

| 通用（按钮分类尾） | 通用（按钮末段：颜色与变体） |
| --- | --- |
| ![按钮尾段](docs/images/02c-general-buttons-3.png) | ![按钮末段](docs/images/02d-general-buttons-4.png) |

| 布局 | 布局 · Layout / 分割面板 |
| --- | --- |
| ![布局](docs/images/02a-layout.png) | ![Layout](docs/images/02b-layout-layout.png) |

| 导航 | 数据录入 |
| --- | --- |
| ![导航](docs/images/03-navigation.png) | ![数据录入](docs/images/04-data-entry.png) |

| 反馈 | 暗色主题 |
| --- | --- |
| ![反馈](docs/images/06-feedback.png) | ![暗色](docs/images/07-overview-dark.png) |

| 其他 | 仪表 |
| --- | --- |
| ![其他](docs/images/07-other.png) | ![仪表](docs/images/08-gauge.png) |

| 暗色下的按钮 | 暗色下的组合 / Block |
| --- | --- |
| ![暗色按钮](docs/images/08-buttons-dark.png) | ![暗色按钮二](docs/images/09-buttons-dark-2.png) |

| 图标（亮色） | 图标（暗色） |
| --- | --- |
| ![图标](docs/images/02e-general-icons-1.png) | ![暗色图标](docs/images/12-icons-dark.png) |

| 图标分类（亮色） | 原生图标（暗色） |
| --- | --- |
| ![图标分类](docs/images/02f-general-icons-2.png) | ![原生图标](docs/images/17-antd-icons-dark.png) |
| ![原生 / 双色图标](docs/images/02l-icons-3.png) | ![双色图标（暗色）](docs/images/18-two-tone-dark.png) |
| 排版（亮色） | 排版 · 文本与段落 |
| --- | --- |
| ![排版](docs/images/02g-typography.png) | ![排版细节](docs/images/02h-typography-2.png) |

| 分割线（亮色） | 间距（亮色） |
| --- | --- |
| ![分割线](docs/images/02i-typography-3.png) | ![间距](docs/images/02j-space.png) |

| 间距 · 交叉轴对齐 | 间距（暗色） |
| --- | --- |
| ![对齐](docs/images/02k-space-align.png) | ![暗色间距](docs/images/14-space-dark.png) |

### 1.1.2 新能力：RTL 不再倒置

| RTL 下的仪表盘（数值 / 刻度 / 标题正读） |
| --- |
| ![RTL 仪表盘](docs/images/22-rtl-gauge.png) |

`FlowDirection="RightToLeft"` 会把自绘控件（`OnRender` + `DrawingContext`）整体镜像，文字随之倒置。1.1.2 起库内自带镜像保护：这些控件内部固定按 LTR 绘制，布局位置仍跟随窗口从右往左排列。两种用法都生效——`ThemeManager.SetDirection / ToggleDirection`，或直接在窗口 / 容器上写 `FlowDirection="RightToLeft"`。

### 1.1.0 新能力

| 十万行虚拟化表格（已实例化 8 行） | 面量地图（连续色阶 / 自定义色阶） |
| --- | --- |
| ![虚拟化表格](docs/images/20-table-virtualization.png) | ![面量地图](docs/images/21-choropleth-map.png) |

### 批量截图

Gallery 支持无交互截图模式（`--shots`）：十个页面首屏各一张，另补通用页分段（按钮 / 图标 / 排版 / 间距）、布局页（Layout、响应式两态、主窗体、页底、分割面板）、导航页、数据录入页浮层、数据展示页、反馈页、暗色主题与图表分类。`docs/images` 现累计 **195 张** PNG，全部由该管线产出，文件名与文档引用一一对应：

```bash
AntDesign.Wpf.Gallery.exe --shots <输出目录>

# 只补一个控件（会展开浮层）：--snap 4 TransferBasicDemo out.png
# 只渲染控件自身、不受窗口裁切：--snapel 5 OrdersTable out.png
```

## 构建

```bash
dotnet build AntDesign.sln -c Release
dotnet run --project src/AntDesign.Wpf.Gallery -c Release
```

要求：.NET SDK 9.0.300+、Windows 10/11。

## 实现约定

1. 能不建类就不建类：优先重写原生控件模板。
2. 依赖属性 / 附加属性优先，避免在 code-behind 里散落状态。
3. 模板内禁止硬编码颜色与尺寸，只允许 `DynamicResource`。
4. 控件的 hover / focus / disabled 用 `ControlTemplate.Triggers` 或 `VisualState`，不写事件动画。
5. 零第三方依赖，仅依赖 `PresentationFramework`。

## Roadmap

`1.1.0` 已完成的四项：

- ✅ **虚拟化 Table**：`AntTable.EnableVirtualization`（默认开启）+ `RealizedRowCount`，10 万行挂载约 0.3s，只实例化可视区域 7–20 行，滚动用 Recycling 复用容器。
- ✅ **RTL 与紧凑模式**：`ThemeManager.SetDirection / ToggleDirection / IsRtl`、`SetCompact / ToggleCompact / IsCompact`，对应 `ConfigProvider` 的 `direction="rtl"` 与 `compactAlgorithm`；紧凑模式幂等、可反复切换不叠加。
- ✅ **无障碍**：`AntAutomationPeer` 统一暴露控件类型 / 名称 / 帮助文本，Tag、Statistic、Progress、ProgressRing、Gauge、各图表、面量地图都已接入；原生派生的 Table、Input 等继续沿用 WPF 自带 peer 与键盘导航。
- ✅ **图表大类对齐**：新增 `AntChoroplethMap` 面量地图（GeoJSON Polygon / MultiPolygon + 连续色阶 + 区域标注 + 图例），地图大类现有「点地图 / 面量地图」两族；图表页共 25 个大类、123 个小节。

后续候选：更多 Charts 官网示例（多图层叠加、地图 drilldown）、Table 树形数据与树形虚拟化、键盘导航细则（表格单元格方向键、日期面板 PageUp/Down）对齐 antd。

## 说明

本项目是 Ant Design 设计语言的 WPF 社区实现，与 Ant Design 官方无隶属关系；antd 的名称与设计版权归其作者所有。



