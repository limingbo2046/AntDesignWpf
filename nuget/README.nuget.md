# AntDesignWpf · Ant Design for WPF

![AntDesign.Wpf](https://cdn.jsdelivr.net/gh/limingbo2046/AntDesignWpf@main/src/AntDesign.Wpf/Assets/icon.png)

[![NuGet](https://img.shields.io/nuget/v/AntDesignWpf.svg?label=NuGet)](https://www.nuget.org/packages/AntDesignWpf) [![Downloads](https://img.shields.io/nuget/dt/AntDesignWpf.svg)](https://www.nuget.org/packages/AntDesignWpf) [![GitHub](https://img.shields.io/badge/source-limingbo2046%2FAntDesignWpf-24292f)](https://github.com/limingbo2046/AntDesignWpf) [![License](https://img.shields.io/badge/license-MIT-yellow.svg)](https://github.com/limingbo2046/AntDesignWpf/blob/main/LICENSE)

面向 **WPF + .NET 9** 的 Ant Design 风格组件库，零第三方依赖，控件全部自绘（`FrameworkElement` + `OnRender`）。
English: An Ant Design styled control library for WPF on .NET 9. Zero third-party dependencies; every control is custom drawn.

- **115 个可运行控件**：通用、布局、导航、数据录入、数据展示、反馈、其他、仪表、图表
- **25 大类图表**：Line / Column / Bar / Area / Pie / Scatter / Radar / Funnel / Gauge / Heatmap / Liquid / Treemap / Sunburst / Sankey / WordCloud / Venn / Box / Violin / Stock (K 线) / 点地图 / 面量地图 …
- **中英双语 XML 注释**：168 个公共类（115 个控件 + 53 个辅助类型）、1315 个公共属性全部带 `summary`（中）+ `English:`（英），可在 IntelliSense 直接读到
- **十万行表格**：`AntTable.EnableVirtualization`（默认开）+ `RealizedRowCount`，Recycling 复用行容器，只实例化可视区域
- **RTL 与紧凑模式**：`ThemeManager.ToggleDirection()` / `ToggleCompact()`，对应 `ConfigProvider` 的 `direction="rtl"` 与 `compactAlgorithm`；自绘控件（仪表盘、图表、环形进度等）在 RTL 下自动保持文字正读，只镜像布局位置（1.1.2）
- **无障碍**：`AntAutomationPeer` 统一暴露控件类型 / 名称 / 帮助文本，Tag、Statistic、Progress、Gauge、图表与地图均已接入
- **令牌化主题**：`Theme/AntDesignTheme.Light.xaml` + 令牌字典，换肤只替换合并字典

## 安装 / Install

```powershell
dotnet add package AntDesignWpf
```

目标框架 `net9.0-windows`，需要 Windows 10 及以上、.NET 9 SDK/运行时。

## 快速开始 / Quick start

**1. 合并主题（App.xaml）/ Merge the theme**

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="pack://application:,,,/AntDesign.Wpf;component/Theme/AntDesignTheme.Light.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

**2. XAML 使用 / Use in XAML**

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:ant="clr-namespace:AntDesign.Wpf;assembly=AntDesign.Wpf">
    <StackPanel Margin="24" Orientation="Horizontal">
        <Button Content="Primary" ant:Ant.Variant="Primary" />
        <Button Content="Danger"  ant:Ant.IsDanger="True" />
        <ant:AntTag Content="Processing" Color="Processing" Margin="8,0,0,0" />
        <ant:AntProgress Type="Line" Value="62" ShowInfo="True" Width="160" Margin="8,0,0,0" />
    </StackPanel>
</Window>
```

**3. C# 使用 / Use in C#**

```csharp
using AntDesign.Wpf;

var button = new Button { Content = "Primary" };
Ant.SetVariant(button, ButtonVariant.Primary);

var tag = new AntTag { Content = "Success", Color = TagColor.Success };
var chart = new AntLineChart { Height = 260 };
```

## 控件分组 / Control groups

| 分组 Group | 代表控件 Highlights |
| --- | --- |
| 通用 General | Button、Icon（996 个 antd 图标：447 Outlined + 249 Filled + 300 TwoTone）、Typography、Divider、Space、FloatButton、BackTop |
| 布局 Layout | Flex、Grid、Layout、AntWindow（标题栏/侧边导航）、Splitter、Masonry |
| 导航 Navigation | Breadcrumb、Dropdown、Menu、Pagination、Steps、Tabs、Segmented、Anchor |
| 数据录入 Data Entry | Input、AutoComplete、Select、Cascader、DatePicker、TimePicker、ColorPicker、Transfer、Upload、Form、Rate、Slider、Switch |
| 数据展示 Data Display | Table、Card、Collapse、Descriptions、Timeline、Tree、Calendar、Carousel、Image、QRCode、Statistic、Tour、Popover、Tooltip |
| 反馈 Feedback | Alert、Modal、Drawer、Message、Notification、Popconfirm、Progress、Result、Skeleton、Spin、Watermark |
| 其他 Other | Affix、BorderBeam、ScrollProgressRing |
| 仪表 Gauges | Gauge（指针仪表）、IndustrialClock（七段数码管）、FlipClock（翻页时钟） |
| 图表 Charts | 折线、柱状、条形、面积、饼、散点、雷达、漏斗、热力、水位、矩形树、旭日、桑基、词云、韦恩、箱线、小提琴、K 线等 25 类 |

## 示例 / Samples

完整代码与演示程序在 GitHub：[limingbo2046/AntDesignWpf](https://github.com/limingbo2046/AntDesignWpf)。
`src/AntDesign.Wpf.Gallery` 是可运行的 WinExe 演示：左侧一级大类 + 二级小节导航，每个小节末尾都带 **C# 与 XAML 双份、可一键复制**的用法示例。

![总览](https://cdn.jsdelivr.net/gh/limingbo2046/AntDesignWpf@main/docs/images/01-overview.png)

![按钮](https://cdn.jsdelivr.net/gh/limingbo2046/AntDesignWpf@main/docs/images/02b-general-buttons-2.png)

![数据展示](https://cdn.jsdelivr.net/gh/limingbo2046/AntDesignWpf@main/docs/images/05-data-display.png)

![面积图](https://cdn.jsdelivr.net/gh/limingbo2046/AntDesignWpf@main/docs/images/09-area-basic.png)

![环形进度](https://cdn.jsdelivr.net/gh/limingbo2046/AntDesignWpf@main/docs/images/10-progress-ring.png)

![RTL 下的仪表盘](https://cdn.jsdelivr.net/gh/limingbo2046/AntDesignWpf@main/docs/images/22-rtl-gauge.png)

> 截图直链（图片打不开时用）：
> [总览](https://github.com/limingbo2046/AntDesignWpf/blob/main/docs/images/01-overview.png) ·
> [按钮](https://github.com/limingbo2046/AntDesignWpf/blob/main/docs/images/02b-general-buttons-2.png) ·
> [数据展示](https://github.com/limingbo2046/AntDesignWpf/blob/main/docs/images/05-data-display.png) ·
> [面积图](https://github.com/limingbo2046/AntDesignWpf/blob/main/docs/images/09-area-basic.png) ·
> [环形进度](https://github.com/limingbo2046/AntDesignWpf/blob/main/docs/images/10-progress-ring.png) ·
> [RTL 仪表盘](https://github.com/limingbo2046/AntDesignWpf/blob/main/docs/images/22-rtl-gauge.png)

## 许可证 / License

MIT。



