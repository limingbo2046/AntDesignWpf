# 13 · Gallery 用法示例与代码注释规范

## 13.1 示例统一规则（本轮补齐）

之前 Gallery 的示例有三种残缺状态：图表页只有 `CodeSampleBlock`（可复制）、数据展示页是自写的「只有 C#」清单、其余 7 个页面完全没有代码。现在统一为一条规则：

> **每个演示小节末尾，都跟着「用法示例 · 控件名」标题 + C# 块 + XAML 块；两块都走 `CodeSampleBlock`，都带「复制」按钮。**

落地方式是自动挂载，而不是逐页手写：

1. `src/AntDesign.Wpf.Gallery/Controls/UsageSamples.cs` —— 示例登记表，键为控件短名（类名去掉 `Ant`，如 `Alert`、`ProgressRing`），值是 `UsageSample(Key, Title, Cs, Xaml)`。当前登记 **77** 条。
2. `src/AntDesign.Wpf.Gallery/Controls/UsageSampleInstaller.cs` —— 每个页面构造函数里调 `UsageSampleInstaller.Install(this)`：
   - 遍历页面根 `Panel` 的直接子小节，用**逻辑树**收集小节内出现的 antd 控件类型（`AntDesign.Wpf` 命名空间下、`Ant` 前缀、非抽象 `FrameworkElement`）；
   - 每个类型按短名查登记表，命中就在小节末尾追加 C# + XAML 两块，每节最多 3 个控件，全页去重；
   - 小节标题的首个英文单词也作为兜底键（`Message 全局提示`、`Switch 开关` 这类纯代码/原生控件的小节靠它命中）；
   - 整页走完仍没落位的示例统一放进页尾「其它组件用法示例」小节，保证不漏。
3. 图表页（`ChartPage`）保持原样：25 个大类各自的「用法示例 · 大类名」已经是 C# + XAML 双块。

`CodeSampleBlock` 本身早就支持 `Language`（表头显示「代码示例 · C#」/「代码示例 · XAML」）和「复制」（`Clipboard.SetText` + 按钮文案回写「已复制」/「复制失败」），本轮把全站都收口到它，所以**页面上不再存在只读、不可复制的代码**。

## 13.2 覆盖结果（PageProbe 实测）

`temp/PageProbe` 反射实例化每个页面并数代码块（C# / XAML 应相等）：

| 页面 | C# | XAML |
| --- | --- | --- |
| 图表 ChartPage | 25 | 25 |
| 数据展示 DataDisplayPage | 25 | 25 |
| 数据录入 DataEntryPage | 18 | 18 |
| 反馈 FeedbackPage | 12 | 12 |
| 通用 GeneralPage | 9 | 9 |
| 布局 LayoutPage | 7 | 7 |
| 导航 NavigationPage | 7 | 7 |
| 总览 OverviewPage | 5 | 5 |
| 仪表 GaugePage | 3 | 3 |
| 其他 OtherPage | 3 | 3 |
| 合计 | **114** | **114** |

## 13.3 示例正确性校验

示例是字符串，编译器不会管，所以另建了回归：

- `temp/check_usage_samples.ps1`：从 `UsageSamples.cs` 正则抽出 77 条，生成 `temp/UsageCheck` 工程 ——
  - 每条 C# 片段包进静态方法**真编译**（`rows/nodes/target1/target2/targetPanel` 由 harness 提供）；
  - 每条 XAML 片段包进 `StackPanel`（补 `ant` / `sys` 命名空间）用 `XamlReader.Parse` **真解析**，宿主先 merge `AntDesignTheme.Light.xaml`。
- 结果：`C# 编译 77/77 通过`、`XAML PASS 77 / FAIL 0`。

本轮靠它抓出并修掉的典型错误：`AntSplitter`/`AntForm`/`AntAvatarGroup`/`AntButtonGroup` 该用 `Children` 还是 `Items`；`AntPagination.PageCount` 只读、事件是 `PageChanged` 而非 `PageIndexChanged`；`AntPopover.Placement` 是 `AntPopoverPlacement` 而 `AntDropdown.Placement` 是 WPF 的 `PlacementMode`；`AntColorPicker.SelectedColor` 是 `Color`、`AntBorderBeam.Color` 是 `Brush`；`AntCarousel.Interval`/`AntFlipClock.FlipDuration`/`AntBorderBeam.Duration` 是毫秒数而非 `TimeSpan`；`AntImage`/`AntGifImage`/`AntQRCode` 的 `Source`/`Icon` 是 `ImageSource`，XAML 不能用字符串路径；`AntDescriptionItem` 用 `Value` 不是 `Content`；`AntTimeline.HasPending` 只读；`AntTourStep` 必须用构造函数（`title, description, FrameworkElement`）；`AntAnchorLink` 也需构造参数。

## 13.4 代码注释规范（本轮补齐）

`src/AntDesign.Wpf/Controls` 下 51 个文件统一为**一行双语 XML 注释**，中文在前、English 在后：

```csharp
/// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>
public double Value { get => ...; set => ...; }

/// <summary>徽标数：计数、圆点、状态点与缎带<para>English: WPF implementation of the antd Badge component.</para></summary>
public class AntBadge : ...
```

- 类：144 / 144 全部有注释，且都带 `English:` 段（没有现成中文的 18 个按控件语义补写，如「描述列表单项：标签、值与跨列数」）。
- 公共属性：1315 / 1315 全部有注释；常用属性名（约 150 个，`Value`/`Status`/`Size`/`StrokeWidth`/`WatermarkGap` 等）走人工对照表，其余按 `获取或设置 X` 生成。
- `DependencyProperty` 静态字段与事件未加注释（WPF 惯例，避免噪音）。
- 全库 `English:` 段共 1164 条，`dotnet build` 0 error、0 XML 注释解析告警。

## 13.5 复跑命令

```powershell
dotnet build AntDesign.sln -v q          # 编译
pwsh -File temp/check_usage_samples.ps1  # 示例 C# 编译 + XAML 解析
pwsh -File temp/page_probe.ps1           # 逐页统计 C#/XAML 代码块数量
```

