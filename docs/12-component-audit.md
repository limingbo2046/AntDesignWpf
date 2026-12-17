# 12 · 全库对照审计（Ant Design 5.x → AntDesign.Wpf）

审计对象：`src/AntDesign.Wpf` 全部控件 + `src/AntDesign.Wpf.Gallery` 全部演示页。
审计时间：2026-12-16。

## 12.1 方法

三条互相独立的路子，任何一条报错都回到源码核对：

1. **源码枚举**：正则扫 `Controls/*.cs` 里 `public class Ant*`，得到控件类清单，再去 Gallery 的 `*.xaml` / `*.cs` 里反查是否被引用（`temp/coverage.ps1`）。
2. **反射实例化**：`temp/LibSmoke` 加载 `AntDesign.Wpf.dll`，遍历全部 `public FrameworkElement`，每类用**新实例**放进离屏 `Window`（`Left/Top = -6000`、`WindowStyle=None`、`ShowInTaskbar=false`）`Show()` 后泵 260 ms，再 `Measure → Arrange → RenderTargetBitmap`。尺寸跑 6 种（含 0 宽高、超大、极小）。
3. **Gallery 截图复核**：对反射报出的可疑项，用 `--snap <页> <节>` 截真实页面，看是不是页面里其实是好的（排除 host 差异造成的假阳性）。

`LibSmoke` 本身踩过两个坑，记在这里以免以后重复：同一实例复用会触发"元素已经是另一个元素的逻辑子元素"；没加载主题时 `AntProgress` / `AntProgressRing` 会抛 `ResourceReferenceKeyNotFoundException`（`AntPrimaryBrush` / `AntFillSecondaryBrush`），必须在宿主里 merge `pack://application:,,,/AntDesign.Wpf;component/Theme/AntDesignTheme.Light.xaml`。

## 12.2 数量结论

| 口径 | 数量 |
| --- | --- |
| `Ant*` 类总数（含子项、事件参数、转换器） | 144 |
| 可实例化控件（有公共无参 ctor、非 Window） | 113 |
| 再加 `AntWindow`（必须做树根） | **114** |
| 1.1.0 再加 `AntChoroplethMap`（面量地图） | **115** |
| Gallery 已覆盖（每个都有演示小节） | **115 / 115** |
| Gallery 里确实没有的 | 13，全是**非可视**：`AntBreadcrumbItem`、`AntTabItem`、`AntMenu*` 之外的项类、`AntTransfer*EventArgs`（3）、`AntTreeSelect*EventArgs`（2）、5 个 `*Converter` |

本轮之前 `AntProgressRing` 与 `AntScrollProgressRing` 两个可视控件**从未在任何 Gallery 页面出现**（源码里也没有内部引用），是唯一两个真缺口，已分别补进反馈页 `ProgressRingSection` 与「其他」页 `ScrollRingSection`。

计数口径也统一了：`README.md` 原写 "117 个可运行单元"、`MainWindow` 顶部标签原写 "107 组件"，现统一为 **115 个可运行控件**（1.1.0 新增 `AntChoroplethMap`；含 `AntCardMeta`、`AntCollapsePanel`、`AntStepItem` 这类子组件，不含事件参数与转换器）。

## 12.3 渲染体检结论

- **构造/渲染崩溃：0**。`AntRadarChart` 遇到重复 `(系列, 维度)` 会崩（`ToDictionary` 假定唯一键）是本轮唯一抓到并修掉的运行时缺陷。
- **布局异常（NaN / 负尺寸 / 尺寸为 0 仍绘制）：0**。早期 `AntFunnelChart` 在负尺寸下抛异常的问题已由各图统一 `Math.Max(0, …)` 收敛。
- **首帧全白：32 项**，全部不是控件缺陷，分三类：
  1. **无内容就画空白**（`AntText`、`AntSpace`、`AntTable`、`AntSteps`、`AntIcon`、`AntModal`、`AntPopover`、`AntTooltip`、`AntTour`、`AntListy` 等在没给 Items / 文案 / 宿主时本就该空）；
  2. **harness 没触发内部状态机**（`AntSpin`、`AntSkeleton`、`AntSegmented` 在 Gallery 里实际可见，已截图确认）；
  3. **默认值下不绘制**（`AntScrollProgressRing` 的 `Progress` 默认 0、`AntProgressRing` 的 `Value` 默认 0 —— 已在新增演示里给到 0.25/0.5/0.75/1 与 30/72/100 覆盖）。

## 12.4 与 antd 5.x 的结构性差异

144 个类里，绝大多数是**比 antd 更细**的（图表 25 大类、`AntFlipClock` / `AntIndustrialClock` / `AntFishbone` / `AntMasonry` / `AntBorderBeam` 这些 antd 本体没有的）。真正的"比 antd 少"只有下面几处，都是**设计取舍**而非漏做：

| antd 能力 | 本库现状 | 替代写法 |
| --- | --- | --- |
| `Row` / `Col` 24 栅格 | 无对应控件 | `LayoutPage` 用原生 `Grid` + `ColumnDefinition`；需要 antd 语义时用 `AntFlexPanel` |
| `Select` / `Switch` / `Input` / `Checkbox` / `Radio` / `Slider` | 无 `Ant*` 类，靠**隐式样式**套原生控件（`Button` 73 个样式、`TextBox` 12、`ToggleButton` 15、`RadioButton` 11、`ComboBox` 7、`CheckBox` 5、`Slider` 5） | 直接 `<TextBox/>`、`<ComboBox/>`、`<ToggleButton/>`，外观已是 antd 风；需要强类型 API 时用 `AntInputNumber` / `AntAutoComplete` / `AntMentions` / `AntCascader` / `AntTreeSelect` / `AntDatePicker` 等已封装的 |
| `Tabs` | `TabControl` 样式 + `AntTabItem` | `<TabControl>` + `<ant:AntTabItem Header="…"/>` |
| `Typography.Title/Paragraph/Text` | 只有 `AntText` / `AntLink` 两个控件类 | `AntText` 的 `Type`（Secondary/Success/Warning/Danger）+ `IsStrong/IsItalic/IsUnderline/IsStrikethrough/IsDisabled/IsCode/IsKeyboard/IsMark/IsCopyable/IsEditable/IsEllipsis/MaxRows/IsExpandable` 覆盖 antd Typography 的绝大多数用法 |
| `message` / `notification` | 静态服务 `MessageService` / `NotificationService`，不是控件 | `MessageService.Success("…")`；控件形态用 `AntAlert` |
| `List` | 控件名为 `AntListy`（继承 `ListBox`），与 antd 的 `List` 不同名 | `AntListy` |

## 12.5 本轮修复清单

1. `AntProgressRing` / `AntScrollProgressRing` 补入 Gallery（反馈页第 7.5 节、其他页末节），并给足非零演示值。
2. 计数口径统一为 115（`README.md`、`MainWindow.xaml` 标签）。
3. `AntRadarChart` 重复键崩溃修复（`GridPolarControls.cs`，`lookup` 改逐行赋值）。
4. 图表 25 个大类的 C# / XAML 用法示例共 6 处 API 错误已修（`ElementClick` 统一、`SegmentBreaks` 字符串、`AntComboChart` 字段是字符串、层次图变量名、迷你图 `Kind=Area` 参数冲突）。
5. 新增演示里 `RingBrush` 误写 `AntColorWarningBrush`（实际键名是 `AntWarningBrush`，`DynamicResource` 静默失败会让环变成透明），已改正。

## 12.6 结论

以"115 个可视控件"为分母，覆盖率 **100%**；0 崩溃、0 布局异常；与 antd 的差距集中在栅格与表单封装层，全部有可替代写法且已在 `docs/06-component-usage.md`、`docs/07-api-reference.md` 里写明。后续若要补，优先级建议：`AntRow`/`AntCol` > `AntSelect` > `AntSwitch`/`AntCheckbox`/`AntRadio` 强类型封装 > `AntTabs`。


