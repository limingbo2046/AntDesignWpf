# 七、组件 API 参考（全库）

> 由 `temp/api-dump` 对 `AntDesign.Wpf.dll` 反射生成，覆盖本库全部公开控件、附加属性、事件、方法与枚举。默认值取自依赖属性元数据；数据展示分类以及 BorderBeam 末尾附 C# 调用示例，完整用法见 [`06-component-usage.md`](06-component-usage.md)。
>
> Button、Input、Select、Tabs、Checkbox、Radio、Switch、Slider、List 等是**模板重写的原生控件**，没有独立的 `Ant*` 类，其 antd 语义由下方 `Ant` 附加属性与原生属性共同表达，映射见 [`02-component-inventory.md`](02-component-inventory.md)。

- 覆盖组件单元：**78** 个（含 11 个模板重写的原生控件）
- 公开类型（控件、数据类、转换器）：**135** 个
- 公开枚举：**67** 个
- 生成命令：`dotnet run --project temp/api-dump -- temp/verify235/AntDesign.Wpf.dll . docs/07-api-reference.md`

## 通用

### AntButtonGroup

antd Button.Group：按钮组合的专用容器，等价于「水平 + 紧凑」的 AntSpace。 首尾保留外圆角、中间直角，相邻 1px 边框重叠成一条。

- 基类：`AntSpace`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntButtonGroup()` | 无参 |

### AntIcon

antd Icon：按 antd 图标名渲染矢量图形（Outlined / Filled / TwoTone）。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntIcon()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `IconGeometry` | `Geometry` | `null` | 只读 |
| `Icon` | `string` | `""` | 读写 |
| `IconRenderTransform` | `Transform` | `null` | 只读 |
| `IsSpin` | `bool` | `false` | 读写 |
| `PrimaryBrush` | `Brush` | `null` | 只读 |
| `Rotate` | `double` | `0` | 读写 |
| `SecondaryBrush` | `Brush` | `null` | 只读 |
| `SecondaryGeometry` | `Geometry` | `null` | 只读 |
| `TwoToneColor` | `Brush` | `null` | 读写 |

### AntText

antd Typography.Text / Paragraph：语义色、粗斜体、下划线与删除线、 code / keyboard / mark 三种装饰、可复制、可编辑、单行与多行省略。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntText()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `DisplayText` | `string` | `""` | 读写 |
| `IsCode` | `bool` | `false` | 读写 |
| `IsCopyable` | `bool` | `false` | 读写 |
| `IsDisabled` | `bool` | `false` | 读写 |
| `IsEditable` | `bool` | `false` | 读写 |
| `IsEllipsis` | `bool` | `false` | 读写 |
| `IsExpandable` | `bool` | `false` | 读写 |
| `IsExpanded` | `bool` | `false` | 读写 |
| `IsItalic` | `bool` | `false` | 读写 |
| `IsKeyboard` | `bool` | `false` | 读写 |
| `IsMark` | `bool` | `false` | 读写 |
| `IsStrikethrough` | `bool` | `false` | 读写 |
| `IsStrong` | `bool` | `false` | 读写 |
| `IsUnderline` | `bool` | `false` | 读写 |
| `MaxRows` | `int` | `0` | 读写 |
| `Text` | `string` | `""` | 读写 |
| `Type` | `TextType` | `Default` | 读写 |

### AntLink

antd Typography.Link：主色、hover 下划线。

- 基类：`AntText`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntLink()` | 无参 |

### AntFloatButton

antd FloatButton：贴在页面角落的悬浮按钮。 纯图标时是 40×40 的圆/方；带 Description 时自动变成「图标 + 文字」的胶囊。

- 基类：`Button`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntFloatButton()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `CornerRadius` | `CornerRadius` | `999,999,999,999` | 读写 |
| `Description` | `string` | `""` | 读写 |
| `Icon` | `string` | `""` | 读写 |
| `Progress` | `double` | `0` | 读写 |
| `Shape` | `FloatButtonShape` | `Circle` | 读写 |
| `ShowProgress` | `bool` | `false` | 读写 |
| `Variant` | `FloatButtonVariant` | `Default` | 读写 |

### AntFloatButtonGroup

antd FloatButton.Group：把若干悬浮按钮装进一个白色（暗色为 #1F1F1F）圆角容器， 支持纵向 / 横向排列。Panel 自身画出圆角背景，因此不需要额外模板。

- 基类：`Panel`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntFloatButtonGroup()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `CornerRadius` | `CornerRadius` | `16,16,16,16` | 读写 |
| `Orientation` | `Orientation` | `Vertical` | 读写 |
| `Padding` | `Thickness` | `8,8,8,8` | 读写 |
| `Spacing` | `double` | `16` | 读写 |

### AntBackTop

antd BackTop：滚动超过阈值后出现的「回到顶部」悬浮按钮。 Target 指向任意 ScrollViewer，点击后按 400ms 缓动滚回 0。

- 基类：`AntFloatButton`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntBackTop()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Target` | `ScrollViewer` | `null` | 读写 |
| `VisibilityDistance` | `double` | `200` | 读写 |

## 布局

### AntDivider

antd Divider：水平 / 垂直 / 带文字 / 虚线。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntDivider()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Content` | `object` | `null` | 读写 |
| `IsDashed` | `bool` | `false` | 读写 |
| `Orientation` | `Orientation` | `Horizontal` | 读写 |
| `TextPlacement` | `DividerTextPlacement` | `Center` | 读写 |
| `Text` | `string` | `null` | 读写 |

### AntSpace

antd Space：按方向与间距排布任意子元素。

- 基类：`Panel`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntSpace()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Align` | `VerticalAlignment` | `Top` | 读写 |
| `Compact` | `bool` | `false` | 读写 |
| `Orientation` | `Orientation` | `Horizontal` | 读写 |
| `Spacing` | `double` | `8` | 读写 |
| `Wrap` | `bool` | `false` | 读写 |

### AntFlexPanel

CSS Flexbox 的容器属性：flex-direction / justify-content / align-items / flex-wrap / gap。

- 基类：`Panel`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntFlexPanel()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Align` | `AntFlexAlign` | `Start` | 读写 |
| `Direction` | `AntFlexDirection` | `Row` | 读写 |
| `Gap` | `double` | `8` | 读写 |
| `Justify` | `AntFlexJustify` | `Start` | 读写 |
| `Wrap` | `bool` | `false` | 读写 |

### AntLayout

antd Layout：按 Dock 附着属性组织 Header / Sider / Content / Footer，余下空间给 Fill 区域。

- 基类：`Panel`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntLayout()` | 无参 |

| 附加属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `Dock` | `AntLayoutDock` | `Fill` | 通过 `AntLayout.SetDock` 设置 |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `GetDock(DependencyObject element)` | `AntLayoutDock` | 静态 |
| `SetDock(DependencyObject element, AntLayoutDock value)` | `void` | 静态 |

### AntSplitter

antd Splitter：可拖拽的多面板分割容器。支持左右（Horizontal）与上下（Vertical）分割、 像素尺寸 / 均分、最小与最大尺寸、整组锁定（Locked）、单面板锁定（IsResizable=False）与双击折叠。

- 基类：`Panel`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntSplitter()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `BarSize` | `double` | `8` | 读写 |
| `Locked` | `bool` | `false` | 读写 |
| `Orientation` | `Orientation` | `Horizontal` | 读写 |
| `ResetOnDoubleClick` | `bool` | `true` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `SizesChanged` | `EventHandler<Double[]>` |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `GetSizes()` | `Double[]` | 实例 |
| `ResetSizes()` | `void` | 实例 |
| `SetSizes(Double[] sizes)` | `void` | 实例 |

### AntSplitterPanel

antd Splitter.Panel：一个可被拖拽调整大小的面板。

- 基类：`ContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntSplitterPanel()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Background` | `Brush` | `null` | 读写 |
| `Collapsible` | `bool` | `false` | 读写 |
| `CornerRadius` | `CornerRadius` | `6,6,6,6` | 读写 |
| `IsCollapsed` | `bool` | `false` | 读写 |
| `IsResizable` | `bool` | `true` | 读写 |
| `MaxSize` | `double` | `Infinity` | 读写 |
| `MinSize` | `double` | `0` | 读写 |
| `Size` | `double` | `NaN` | 读写 |

### AntMasonry

antd Masonry：按列高度均衡放置子项的真实瀑布流面板。

- 基类：`Panel`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntMasonry()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Columns` | `int` | `3` | 读写 |
| `Gap` | `double` | `12` | 读写 |

### AntWindow

无边框主窗体：自绘标题栏、左上角圆形 LOGO（点击展开菜单）、 右上角「小 / 大 / 关」三个窗口控制按钮，并保留系统级的缩放与拖拽。

- 基类：`Window`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntWindow()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `BrandText` | `string` | `"Ant Design · WPF"` | 读写 |
| `LogoMenuItems` | `IEnumerable` | `null` | 读写 |
| `LogoText` | `string` | `"A"` | 读写 |
| `SelectedLogoMenuItem` | `string` | `"总览"` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `LogoMenuItemSelected` | `Action<string>` |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `ToggleMaximize()` | `void` | 实例 |

## 导航

### AntAnchor

antd Anchor：点击锚点滚动到目标，滚动时自动高亮当前锚点。

- 基类：`ItemsControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntAnchor()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Direction` | `Orientation` | `Vertical` | 读写 |
| `Links` | `IEnumerable` | `null` | 读写 |
| `OffsetTop` | `double` | `0` | 读写 |

### AntAnchorLink

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntAnchorLink(string title, string targetName)` | 见左 |
| `new AntAnchorLink(string title, FrameworkElement target, int level)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `HorizontalTextMargin` | `Thickness` | 只读 |
| `IsActive` | `bool` | 读写 |
| `Level` | `int` | 只读 |
| `LinkFontSize` | `double` | 只读 |
| `Target` | `FrameworkElement` | 只读 |
| `TargetName` | `string` | 只读 |
| `TextMargin` | `Thickness` | 只读 |
| `Title` | `string` | 只读 |

| 事件 | 参数 |
| --- | --- |
| `PropertyChanged` | `PropertyChangedEventHandler` |

### AntDropdown

antd Dropdown：点击触发器展开菜单浮层，选择后关闭。

- 基类：`ContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntDropdown()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `IsOpen` | `bool` | `false` | 读写 |
| `ItemsSource` | `IEnumerable` | `null` | 读写 |
| `Placement` | `PlacementMode` | `Bottom` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `ItemSelected` | `EventHandler` |

### AntMenu

antd Menu：纵向导航菜单。

- 基类：`ListBox`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntMenu()` | 无参 |

### AntPagination

antd Pagination：上一页 / 页码 / 下一页 + 总数。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntPagination()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `PageCount` | `int` | `1` | 读写 |
| `PageIndex` | `int` | `1` | 读写 |
| `PageSize` | `int` | `10` | 读写 |
| `Pages` | `IEnumerable` | `null` | 读写 |
| `Total` | `int` | `0` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `PageChanged` | `EventHandler` |

### AntSteps

antd Steps：横向 / 纵向、当前步骤、状态。

- 基类：`ItemsControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntSteps()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Current` | `int` | `0` | 读写 |
| `Orientation` | `Orientation` | `Horizontal` | 读写 |

### AntStepItem

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntStepItem()` | 无参 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Description` | `string` | 读写 |
| `Status` | `StepStatus` | 读写 |
| `Title` | `string` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `PropertyChanged` | `PropertyChangedEventHandler` |

### AntBreadcrumb

antd Breadcrumb：项 + 分隔符（首项不显示分隔符）。

- 基类：`ItemsControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntBreadcrumb()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Separator` | `string` | `"/"` | 读写 |

### AntBreadcrumbItem

面包屑项容器：负责在项前渲染分隔符。

- 基类：`ContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntBreadcrumbItem()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `ShowSeparator` | `bool` | `false` | 读写 |

### AntSegmented

antd Segmented：等宽分段控制器（ListBox 单选的变体）。

- 基类：`ListBox`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntSegmented()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Block` | `bool` | `false` | 读写 |
| `IsVertical` | `bool` | `false` | 读写 |
| `SegmentSize` | `AntSize` | `Middle` | 读写 |
| `Shape` | `SegmentedShape` | `Default` | 读写 |
| `ThumbBrush` | `Brush` | `null` | 读写 |
| `ThumbCornerRadius` | `CornerRadius` | `5,5,5,5` | 读写 |
| `ThumbMargin` | `Thickness` | `0,0,0,0` | 读写 |

## 数据录入

### AntAutoComplete

antd AutoComplete：可编辑输入框，按输入内容过滤候选，同时允许提交自由文本。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntAutoComplete()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `FilterMode` | `AntAutoCompleteFilter` | `Contains` | 读写 |
| `IsDropDownOpen` | `bool` | `false` | 读写 |
| `MaxSuggestions` | `int` | `8` | 读写 |
| `MinimumPrefixLength` | `int` | `1` | 读写 |
| `Options` | `IEnumerable` | `null` | 读写 |
| `Placeholder` | `string` | `"请输入"` | 读写 |
| `Placement` | `AntAutoCompletePlacement` | `Bottom` | 读写 |
| `PopupWidth` | `double` | `0` | 读写 |
| `Text` | `string` | `""` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `Committed` | `EventHandler<string>` |
| `TextEdited` | `EventHandler<string>` |

### AntCascader

antd Cascader：点击输入区展开多级选项，选中叶子后回填完整路径。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntCascader()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `AllowClear` | `bool` | `true` | 读写 |
| `ChangeOnSelect` | `bool` | `false` | 读写 |
| `ColumnWidth` | `double` | `156` | 读写 |
| `DisplayMode` | `AntCascaderDisplay` | `Full` | 读写 |
| `ExpandTrigger` | `AntCascaderExpandTrigger` | `Click` | 读写 |
| `HasValue` | `bool` | `false` | 只读 |
| `IsOpen` | `bool` | `false` | 读写 |
| `ItemsSource` | `IEnumerable` | `null` | 读写 |
| `Placeholder` | `string` | `"请选择"` | 读写 |
| `Placement` | `PlacementMode` | `Bottom` | 读写 |
| `PopupMaxHeight` | `double` | `300` | 读写 |
| `SelectedPathText` | `string` | `""` | 只读 |
| `SelectedValue` | `object` | `null` | 读写 |
| `Separator` | `string` | `" / "` | 读写 |
| `ShowSearch` | `bool` | `false` | 读写 |
| `Size` | `AntSize` | `Middle` | 读写 |
| `Status` | `Status` | `Default` | 读写 |
| `Variant` | `AntPickerVariant` | `Outlined` | 读写 |

### AntCascaderOption

antd Cascader 的层级选项。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntCascaderOption(string label, object value, IEnumerable<AntCascaderOption> children)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Children` | `ObservableCollection<AntCascaderOption>` | 只读 |
| `IsEnabled` | `bool` | 读写 |
| `Label` | `string` | 只读 |
| `Value` | `object` | 只读 |

### AntColorPicker

antd ColorPicker：色块触发，面板含饱和度/明度区、色相与透明度滑条、HEX 输入与预设色板。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntColorPicker()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `AllowAlpha` | `bool` | `true` | 读写 |
| `Format` | `AntColorFormat` | `Hex` | 读写 |
| `GradientColor` | `Color` | `#FF52C41A` | 读写 |
| `IsGradient` | `bool` | `false` | 读写 |
| `IsOpen` | `bool` | `false` | 读写 |
| `Mode` | `AntColorPickerMode` | `Both` | 读写 |
| `Placement` | `PlacementMode` | `Bottom` | 读写 |
| `SelectedColor` | `Color` | `#FF1677FF` | 读写 |
| `ShowText` | `bool` | `false` | 读写 |
| `Size` | `AntSize` | `Middle` | 读写 |
| `TextHidden` | `bool` | `false` | 只读 |
| `Text` | `string` | `""` | 读写 |

### AntDatePicker

antd DatePicker：展开面板按 Picker 取日期 / 周 / 月份 / 季度 / 年份，支持范围与“今天”。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntDatePicker()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `AllowClear` | `bool` | `true` | 读写 |
| `Format` | `string` | `null` | 读写 |
| `IsOpen` | `bool` | `false` | 读写 |
| `MaxDate` | `Nullable<DateTime>` | `null` | 读写 |
| `MinDate` | `Nullable<DateTime>` | `null` | 读写 |
| `Picker` | `AntDatePickerType` | `Date` | 读写 |
| `Placeholder` | `string` | `"请选择日期"` | 读写 |
| `Placement` | `PlacementMode` | `Bottom` | 读写 |
| `SelectedDate` | `Nullable<DateTime>` | `null` | 读写 |
| `ShowSeconds` | `bool` | `true` | 读写 |
| `ShowTime` | `bool` | `false` | 读写 |
| `ShowToday` | `bool` | `true` | 读写 |
| `Size` | `AntSize` | `Middle` | 读写 |
| `Status` | `Status` | `Default` | 读写 |
| `Variant` | `AntPickerVariant` | `Outlined` | 读写 |

### AntDateRangePicker

antd DatePicker.RangePicker：一个触发器里放开始 / 结束两个日期，面板是并排两个月，点两下取一段连续区间。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntDateRangePicker()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `AllowClear` | `bool` | `true` | 读写 |
| `EndDate` | `Nullable<DateTime>` | `null` | 读写 |
| `Format` | `string` | `null` | 读写 |
| `IsOpen` | `bool` | `false` | 读写 |
| `MaxDate` | `Nullable<DateTime>` | `null` | 读写 |
| `MinDate` | `Nullable<DateTime>` | `null` | 读写 |
| `Picker` | `AntDatePickerType` | `Date` | 读写 |
| `PlaceholderEnd` | `string` | `"结束日期"` | 读写 |
| `PlaceholderStart` | `string` | `"开始日期"` | 读写 |
| `Placement` | `PlacementMode` | `Bottom` | 读写 |
| `ShowSeconds` | `bool` | `true` | 读写 |
| `ShowTime` | `bool` | `false` | 读写 |
| `Size` | `AntSize` | `Middle` | 读写 |
| `StartDate` | `Nullable<DateTime>` | `null` | 读写 |
| `Status` | `Status` | `Default` | 读写 |
| `Variant` | `AntPickerVariant` | `Outlined` | 读写 |

### AntForm

antd Form：表单项容器。LabelPlacement / LabelWidth 会下发到每个子项。

- 基类：`ItemsControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntForm()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `LabelPlacement` | `FormLabelPlacement` | `Top` | 读写 |
| `LabelWidth` | `double` | `96` | 读写 |

### AntFormItem

antd Form.Item：标签 / 必填 / 控件 / 校验信息。

- 基类：`ContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntFormItem()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `HelpText` | `string` | `""` | 读写 |
| `LabelPlacement` | `FormLabelPlacement` | `Top` | 读写 |
| `Label` | `string` | `""` | 读写 |
| `LabelWidth` | `double` | `96` | 读写 |
| `Required` | `bool` | `false` | 读写 |
| `ValidateStatus` | `Status` | `Default` | 读写 |

### AntInputNumber

antd InputNumber：步进 + 范围约束。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntInputNumber()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `DecimalPlaces` | `int` | `0` | 读写 |
| `Formatter` | `Func<double, string>` | `null` | 读写 |
| `Maximum` | `double` | `1.7976931348623157E+308` | 读写 |
| `Minimum` | `double` | `-1.7976931348623157E+308` | 读写 |
| `Parser` | `Func<string, double>` | `null` | 读写 |
| `Precision` | `int` | `-1` | 读写 |
| `Step` | `double` | `1` | 读写 |
| `Value` | `double` | `0` | 读写 |

### AntMentions

antd Mentions：输入 @ 后在光标处弹出建议列表，回车或点击插入。

- 基类：`TextBox`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntMentions()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Suggestions` | `IEnumerable` | `null` | 读写 |

### AntRate

antd Rate：星级评分。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntRate()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Count` | `int` | `5` | 读写 |
| `IsReadOnly` | `bool` | `false` | 读写 |
| `Value` | `double` | `0` | 读写 |

### AntTimePicker

antd TimePicker：按分钟步进生成选项，复用 Select 下拉模板。

- 基类：`ComboBox`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTimePicker()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Format` | `string` | `"HH:mm"` | 读写 |
| `MinuteStep` | `int` | `5` | 读写 |
| `SelectedTime` | `Nullable<TimeSpan>` | `null` | 读写 |

### AntTransfer

antd Transfer：左右双列表穿梭，勾选后批量移动。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTransfer()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `DefaultSearchText` | `string` | `""` | 读写 |
| `EmptyText` | `string` | `"暂无数据"` | 读写 |
| `FooterTemplate` | `DataTemplate` | `null` | 读写 |
| `ItemsSource` | `IEnumerable` | `null` | 读写 |
| `ItemsUnit` | `string` | `"项"` | 读写 |
| `ItemTemplate` | `DataTemplate` | `null` | 读写 |
| `ItemUnit` | `string` | `"项"` | 读写 |
| `ListHeight` | `double` | `200` | 读写 |
| `ListWidth` | `double` | `180` | 读写 |
| `OneWay` | `bool` | `false` | 读写 |
| `PageSize` | `int` | `10` | 读写 |
| `Pagination` | `bool` | `false` | 读写 |
| `SearchPlaceholder` | `string` | `"请输入搜索内容"` | 读写 |
| `ShowSearch` | `bool` | `false` | 读写 |
| `ShowSelectAll` | `bool` | `true` | 读写 |
| `SourceTitle` | `string` | `"源列表"` | 读写 |
| `Status` | `AntTransferStatus` | `Default` | 读写 |
| `TargetTitle` | `string` | `"目标列表"` | 读写 |
| `ToSourceText` | `string` | `""` | 读写 |
| `ToTargetText` | `string` | `""` | 读写 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `FilterOption` | `Func<AntTransferItem, string, bool>` | 读写 |
| `SelectedKeys` | `ObservableCollection<object>` | 只读 |
| `TargetKeys` | `ObservableCollection<object>` | 只读 |

| 事件 | 参数 |
| --- | --- |
| `ScrollChanged` | `EventHandler<AntTransferScrollEventArgs>` |
| `SearchChanged` | `EventHandler<AntTransferSearchEventArgs>` |
| `SelectChanged` | `EventHandler<AntTransferSelectionChangedEventArgs>` |
| `SelectionChanged` | `EventHandler` |
| `TransferChanged` | `EventHandler<AntTransferChangedEventArgs>` |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `ResetSearch()` | `void` | 实例 |

### AntTransferItem

Transfer 中的可选条目。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTransferItem(object key, string title, string description)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Description` | `string` | 读写 |
| `Disabled` | `bool` | 读写 |
| `IsChecked` | `bool` | 读写 |
| `IsEnabled` | `bool` | 只读 |
| `Key` | `object` | 只读 |
| `Title` | `string` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `PropertyChanged` | `PropertyChangedEventHandler` |

### AntTransferFooterContext

两侧底部自定义内容的绑定上下文（对应 antd 的 footer 渲染参数）。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTransferFooterContext(AntTransferDirection direction, AntTransfer transfer, IReadOnlyList<AntTransferItem> items, IReadOnlyList<object> selectedKeys)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Direction` | `AntTransferDirection` | 只读 |
| `IsLeft` | `bool` | 只读 |
| `Items` | `IReadOnlyList<AntTransferItem>` | 只读 |
| `SelectedKeys` | `IReadOnlyList<object>` | 只读 |
| `Transfer` | `AntTransfer` | 只读 |

### AntTreeSelect

antd TreeSelect：输入框外观的层级选择器，单选回填完整路径，勾选模式回填多个节点。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTreeSelect()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `AllowClear` | `bool` | `false` | 读写 |
| `DefaultExpandAll` | `bool` | `false` | 读写 |
| `IsDropDownOpen` | `bool` | `false` | 读写 |
| `ItemsSource` | `IEnumerable` | `null` | 读写 |
| `ListHeight` | `double` | `256` | 读写 |
| `MaxCount` | `int` | `0` | 读写 |
| `MaxTagCount` | `int` | `0` | 读写 |
| `Multiple` | `bool` | `false` | 读写 |
| `NodeStyle` | `Style` | `null` | 读写 |
| `NotFoundText` | `string` | `"暂无数据"` | 读写 |
| `Placeholder` | `string` | `"请选择"` | 读写 |
| `Placement` | `AntTreeSelectPlacement` | `BottomLeft` | 读写 |
| `SearchText` | `string` | `""` | 读写 |
| `SelectedPathText` | `string` | `""` | 读写 |
| `SelectedValue` | `string` | `null` | 读写 |
| `ShowCheckedStrategy` | `AntTreeSelectStrategy` | `ShowChild` | 读写 |
| `ShowLeafIcon` | `bool` | `false` | 读写 |
| `ShowSearch` | `bool` | `false` | 读写 |
| `Size` | `AntSize` | `Middle` | 读写 |
| `Status` | `Status` | `Default` | 读写 |
| `TreeCheckable` | `bool` | `false` | 读写 |
| `TreeLine` | `bool` | `false` | 读写 |
| `Variant` | `AntPickerVariant` | `Outlined` | 读写 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `CheckedItems` | `IReadOnlyList<AntTreeSelectItem>` | 只读 |
| `CheckedValues` | `ObservableCollection<string>` | 只读 |

| 事件 | 参数 |
| --- | --- |
| `LoadData` | `EventHandler<AntTreeSelectLoadDataEventArgs>` |
| `OpenChanged` | `EventHandler<bool>` |
| `SearchChanged` | `EventHandler<string>` |
| `SelectionChanged` | `EventHandler<AntTreeSelectChangedEventArgs>` |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `Clear()` | `void` | 实例 |
| `ReloadTree()` | `void` | 实例 |
| `SetCheckedValues(IEnumerable<string> values)` | `void` | 实例 |

### AntTreeSelectItem

TreeSelect 的节点数据。Children 为空即叶子。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTreeSelectItem(string text, string value, IEnumerable<AntTreeSelectItem> children, bool enabled)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `CheckState` | `Nullable<bool>` | 读写 |
| `Children` | `IList<AntTreeSelectItem>` | 只读 |
| `Icon` | `object` | 读写 |
| `IsEnabled` | `bool` | 只读 |
| `IsExpanded` | `bool` | 读写 |
| `IsLazy` | `bool` | 读写 |
| `IsLeaf` | `bool` | 只读 |
| `Parent` | `AntTreeSelectItem` | 读写 |
| `PathText` | `string` | 只读 |
| `Text` | `string` | 只读 |
| `Value` | `string` | 只读 |

| 事件 | 参数 |
| --- | --- |
| `PropertyChanged` | `PropertyChangedEventHandler` |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `Adapt(IEnumerable<T> source, Func<T, string> text, Func<T, string> value, Func<T, IEnumerable<T>> children, Func<T, bool> enabled, Func<T, object> icon)` | `IList<AntTreeSelectItem>` | 静态 |
| `AddChildren(IEnumerable<AntTreeSelectItem> children)` | `void` | 实例 |
| `DescendantsAndSelf()` | `IEnumerable<AntTreeSelectItem>` | 实例 |

### AntUpload

antd Upload：点击或拖拽选择文件，列表可移除。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntUpload()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Filter` | `string` | `"所有文件|*.*"` | 读写 |
| `Hint` | `string` | `"支持单个或批量选择，文件仅加入列表，不会自动上传"` | 读写 |
| `IsDragOver` | `bool` | `false` | 只读 |
| `Multiple` | `bool` | `true` | 读写 |
| `Text` | `string` | `"点击或拖拽文件到此区域选择"` | 读写 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Files` | `ObservableCollection<AntUploadFile>` | 只读 |
| `RemoveFileCommand` | `ICommand` | 只读 |

| 事件 | 参数 |
| --- | --- |
| `FilesSelected` | `EventHandler` |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `Clear()` | `void` | 实例 |

### AntUploadFile

已选择的文件，供 Upload 列表展示。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntUploadFile(string fullPath)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `FullPath` | `string` | 只读 |
| `Name` | `string` | 只读 |
| `Size` | `Int64` | 只读 |
| `SizeText` | `string` | 只读 |

## 数据展示

### AntAvatar

antd Avatar：圆形/方形、图片/文字/图标。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntAvatar()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Alt` | `string` | `""` | 读写 |
| `AvatarSize` | `double` | `32` | 读写 |
| `Content` | `object` | `null` | 读写 |
| `Gap` | `double` | `4` | 读写 |
| `Icon` | `string` | `""` | 读写 |
| `IconSize` | `double` | `18` | 只读 |
| `IsTextContent` | `bool` | `false` | 只读 |
| `Responsive` | `bool` | `false` | 读写 |
| `Shape` | `AvatarShape` | `Circle` | 读写 |
| `Source` | `ImageSource` | `null` | 读写 |
| `TextContent` | `string` | `""` | 只读 |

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

### AntAvatarGroup

antd Avatar.Group：头像叠放，超出 MaxCount 显示「+N」，悬停「+N」列出被折叠的头像。

- 基类：`ItemsControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntAvatarGroup()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `MaxCount` | `int` | `0` | 读写 |
| `MoreBackground` | `Brush` | `null` | 读写 |
| `MoreText` | `string` | `""` | 只读 |
| `OverflowInFinal` | `bool` | `false` | 读写 |
| `Overlap` | `double` | `8` | 读写 |

**C# 调用**

```csharp
var group = new AntAvatarGroup { MaxCount = 3, Overlap = 8, OverflowInFinal = true };
group.Items.Add(new AntAvatar { Content = "A", AvatarSize = 32 });
group.Items.Add(new AntAvatar { Content = "B", AvatarSize = 32 });
group.Items.Add(new AntAvatar { Content = "C", AvatarSize = 32 });
```

### AntBadge

antd Badge：数字 / 圆点 / 状态点 / 缎带。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntBadge()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Color` | `Brush` | `null` | 读写 |
| `Content` | `object` | `null` | 读写 |
| `Count` | `int` | `0` | 读写 |
| `DisplayCount` | `string` | `"0"` | 只读 |
| `Dot` | `bool` | `false` | 读写 |
| `IsRibbon` | `bool` | `false` | 读写 |
| `MaxCount` | `int` | `99` | 读写 |
| `OffsetX` | `double` | `0` | 读写 |
| `OffsetY` | `double` | `0` | 读写 |
| `RibbonColor` | `Brush` | `null` | 读写 |
| `RibbonText` | `string` | `""` | 读写 |
| `ShowZero` | `bool` | `false` | 读写 |
| `Status` | `BadgeStatus` | `Default` | 读写 |
| `StatusText` | `string` | `""` | 读写 |
| `Title` | `string` | `""` | 读写 |

**C# 调用**

```csharp
var badge = new AntBadge
{
    Count = 12,
    MaxCount = 99,
    Content = new Button { Content = "消息" }
};

badge.Count = 0;      // 运行时清零
badge.Dot = true;     // 切换为小圆点
```

### AntCalendar

antd Calendar：月视图，可翻月、选日、回今天。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntCalendar()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `DateCellRender` | `Func<DateTime, object>` | `null` | 读写 |
| `DisabledDate` | `Func<DateTime, bool>` | `null` | 读写 |
| `DisplayDate` | `DateTime` | `2026/12/10 0:00:00` | 读写 |
| `Fullscreen` | `bool` | `false` | 读写 |
| `Mode` | `CalendarMode` | `Month` | 读写 |
| `MonthCellRender` | `Func<DateTime, object>` | `null` | 读写 |
| `SelectedDate` | `Nullable<DateTime>` | `null` | 读写 |
| `ShowLunar` | `bool` | `false` | 读写 |
| `SpanEvents` | `IEnumerable` | `null` | 读写 |
| `ValidRangeEnd` | `Nullable<DateTime>` | `null` | 读写 |
| `ValidRangeStart` | `Nullable<DateTime>` | `null` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `PanelModeChanged` | `EventHandler<CalendarMode>` |
| `SelectedDateChanged` | `EventHandler<DateTime>` |

**C# 调用**

```csharp
var calendar = new AntCalendar
{
    SelectedDate = DateTime.Today,
    Mode = CalendarMode.Month,
    ShowLunar = true
};

calendar.SelectedDateChanged += (_, date) => { /* date 为选中日期 */ };
calendar.DateCellRender = date => date.Day % 5 == 0
    ? new Border { Child = new TextBlock { Text = "休" } }
    : null;
```

### AntCalendarSpan

跨日期事件：Start–End（含首尾）用连续色条画在月视图上。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntCalendarSpan()` | 无参 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Background` | `Brush` | 读写 |
| `End` | `DateTime` | 读写 |
| `Foreground` | `Brush` | 读写 |
| `Start` | `DateTime` | 读写 |
| `Text` | `string` | 读写 |

**C# 调用**

```csharp
var span = new AntCalendarSpan
{
    Start = new DateTime(2026, 12, 8),
    End = new DateTime(2026, 12, 12),
    Text = "版本冻结",
    Background = System.Windows.Media.Brushes.LightSkyBlue
};
```

### AntCard

antd Card：头部 / 额外区 / 内容 / 悬浮抬起。

- 基类：`ContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntCard()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Actions` | `IEnumerable` | `null` | 读写 |
| `CardSize` | `AntSize` | `Middle` | 读写 |
| `Cover` | `object` | `null` | 读写 |
| `Extra` | `object` | `null` | 读写 |
| `HeaderDivider` | `bool` | `true` | 读写 |
| `Header` | `object` | `null` | 读写 |
| `IsBordered` | `bool` | `true` | 读写 |
| `IsGlow` | `bool` | `false` | 读写 |
| `IsHoverable` | `bool` | `false` | 读写 |
| `IsInner` | `bool` | `false` | 读写 |
| `IsLoading` | `bool` | `false` | 读写 |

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

### AntCardMeta

antd Card.Meta：头像 + 标题 + 描述。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntCardMeta()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Avatar` | `object` | `null` | 读写 |
| `Description` | `object` | `null` | 读写 |
| `Title` | `object` | `null` | 读写 |

**C# 调用**

```csharp
var meta = new AntCardMeta
{
    Avatar = new AntAvatar { Content = "豆", AvatarSize = 40 },
    Title = "AntDesign.Wpf",
    Description = "WPF 侧的 antd 组件库"
};
```

### AntCarousel

antd Carousel：单项展示 + 左右箭头 + 指示点，可自动轮播。

- 基类：`ItemsControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntCarousel()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `AutoPlay` | `bool` | `true` | 读写 |
| `CurrentItem` | `object` | `null` | 只读 |
| `DotPosition` | `CarouselDotPosition` | `Bottom` | 读写 |
| `Effect` | `CarouselEffect` | `ScrollX` | 读写 |
| `Interval` | `int` | `4000` | 读写 |
| `IsInfinite` | `bool` | `true` | 读写 |
| `SelectedIndex` | `int` | `0` | 读写 |
| `ShowArrows` | `bool` | `true` | 读写 |
| `ShowDots` | `bool` | `true` | 读写 |
| `ShowProgress` | `bool` | `false` | 读写 |
| `Speed` | `int` | `500` | 读写 |

**C# 调用**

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

### AntCollapse

antd Collapse：折叠面板组；Accordion=True 时同时只展开一项。

- 基类：`ItemsControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntCollapse()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Accordion` | `bool` | `false` | 读写 |
| `CollapseSize` | `AntSize` | `Middle` | 读写 |
| `ExpandIconPosition` | `ExpandIconPosition` | `Start` | 读写 |
| `IsBordered` | `bool` | `true` | 读写 |
| `IsGhost` | `bool` | `false` | 读写 |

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
```

### AntCollapsePanel

antd Collapse.Panel：标题行 + 可展开内容。

- 基类：`HeaderedContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntCollapsePanel()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Collapsible` | `PanelCollapsible` | `Header` | 读写 |
| `Extra` | `object` | `null` | 读写 |
| `ForceRender` | `bool` | `false` | 读写 |
| `HeaderCornerRadius` | `CornerRadius` | `0,0,0,0` | 读写 |
| `IsExpanded` | `bool` | `false` | 读写 |
| `ShowArrow` | `bool` | `true` | 读写 |

**C# 调用**

```csharp
var panel = new AntCollapsePanel
{
    Header = "高级设置",
    IsExpanded = true,
    ShowArrow = true,
    Content = new TextBlock { Text = "面板内容" }
};
```

### AntDescriptions

- 基类：`ItemsControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntDescriptions()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `ColumnCount` | `int` | `3` | 读写 |
| `DescriptionSize` | `AntSize` | `Middle` | 读写 |
| `Extra` | `object` | `null` | 读写 |
| `IsBordered` | `bool` | `false` | 读写 |
| `Layout` | `DescriptionsLayout` | `Horizontal` | 读写 |
| `ShowColon` | `bool` | `true` | 读写 |
| `Title` | `string` | `""` | 读写 |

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

### AntEmpty

antd Empty：空状态 + 操作区。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntEmpty()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Content` | `object` | `null` | 读写 |
| `Description` | `string` | `"暂无数据"` | 读写 |
| `Image` | `object` | `null` | 读写 |
| `IsSmall` | `bool` | `false` | 读写 |

**C# 调用**

```csharp
var empty = new AntEmpty
{
    Description = "暂无数据",
    IsSmall = true
};

empty.Content = new Button { Content = "新建一条" };
```

### AntImage

antd Image：带遮罩与预览（缩放 / 旋转 / 还原 / 关闭）。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntImage()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Alt` | `string` | `""` | 读写 |
| `CornerRadius` | `CornerRadius` | `6,6,6,6` | 读写 |
| `Fallback` | `ImageSource` | `null` | 读写 |
| `IsLoading` | `bool` | `false` | 读写 |
| `PreviewMask` | `object` | `null` | 读写 |
| `Preview` | `bool` | `true` | 读写 |
| `PreviewVisible` | `bool` | `false` | 读写 |
| `Source` | `ImageSource` | `null` | 读写 |
| `Stretch` | `Stretch` | `Uniform` | 读写 |

**C# 调用**

```csharp
var image = new AntImage
{
    Source = new System.Windows.Media.Imaging.BitmapImage(
        new Uri("pack://application:,,,/Images/demo.png")),
    Width = 240,
    CornerRadius = new CornerRadius(6),
    Preview = true,
    Alt = "示例图片"
};

image.PreviewVisible = true;   // 代码方式打开预览
```

### AntListy

antd Listy（6.6.0）：开启回收虚拟化的长列表。

- 基类：`ListBox`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntListy()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `GroupPath` | `string` | `""` | 读写 |
| `ItemHeight` | `double` | `64` | 读写 |
| `RowHoverable` | `bool` | `true` | 读写 |
| `Virtual` | `bool` | `true` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `Scrolled` | `EventHandler<double>` |

**C# 调用**

```csharp
var list = new AntListy
{
    ItemsSource = rows,
    ItemHeight = 64,
    Virtual = true,
    RowHoverable = true
};

list.Scrolled += (_, offset) => { /* offset 为当前滚动位置 */ };
```

### AntPopover

antd Popover：触发器展开的气泡卡片（点击 / 悬停 / 聚焦）。

- 基类：`ContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntPopover()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Color` | `Brush` | `null` | 读写 |
| `IsOpen` | `bool` | `false` | 读写 |
| `MouseEnterDelay` | `double` | `0.1` | 读写 |
| `Placement` | `AntPopoverPlacement` | `Top` | 读写 |
| `PopoverContent` | `object` | `null` | 读写 |
| `PopoverContentTemplate` | `DataTemplate` | `null` | 读写 |
| `ShowArrow` | `bool` | `true` | 读写 |
| `Title` | `string` | `""` | 读写 |
| `Trigger` | `TriggerMode` | `Hover` | 读写 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `IsPointerOverTriggerOrBubble` | `bool` | 只读 |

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

### AntQRCode

antd QRCode：Byte 模式、M 级纠错（带图标时升到 H）、版本 1–4，纯 WPF 矢量绘制。

- 基类：`FrameworkElement`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntQRCode()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Background` | `Brush` | `#FFFFFFFF` | 读写 |
| `ErrorLevel` | `QrErrorLevel` | `M` | 读写 |
| `Foreground` | `Brush` | `#FF000000` | 读写 |
| `Icon` | `ImageSource` | `null` | 读写 |
| `IconSize` | `double` | `0` | 读写 |
| `IsBordered` | `bool` | `true` | 读写 |
| `Size` | `double` | `160` | 读写 |
| `Status` | `QRCodeStatus` | `Active` | 读写 |
| `Value` | `string` | `""` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `Refresh` | `EventHandler` |

**C# 调用**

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

### AntStatistic

antd Statistic：标题 + 数值 + 前后缀。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntStatistic()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `DecimalSeparator` | `string` | `"."` | 读写 |
| `DisplayValue` | `string` | `"0"` | 只读 |
| `GroupSeparator` | `string` | `","` | 读写 |
| `IsLoading` | `bool` | `false` | 读写 |
| `Precision` | `int` | `0` | 读写 |
| `Prefix` | `string` | `""` | 读写 |
| `Suffix` | `string` | `""` | 读写 |
| `Title` | `string` | `""` | 读写 |
| `ValueBrush` | `Brush` | `null` | 读写 |
| `Value` | `double` | `0` | 读写 |

**C# 调用**

```csharp
var statistic = new AntStatistic
{
    Title = "月度活跃",
    Value = 128456,
    Precision = 0,
    Suffix = "人",
    IsLoading = true
};

statistic.Value = 128900;   // 运行时刷新
statistic.IsLoading = false;
```

### AntTable

antd Table 的 WPF 形态：DataGrid + antd 语义属性。 列定义沿用 DataGrid 的 Columns；分页、标题、总结栏由外部组合 AntPagination / TextBlock 完成。

- 基类：`DataGrid`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTable()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `EmptyText` | `string` | `"暂无数据"` | 读写 |
| `EnableVirtualization` | `bool` | `true` | 读写，行/列 Recycling 虚拟化（antd `virtual`） |
| `IsBordered` | `bool` | `false` | 读写 |
| `IsLoading` | `bool` | `false` | 读写 |
| `IsStickyHeader` | `bool` | `false` | 读写 |
| `IsStriped` | `bool` | `false` | 读写 |
| `ShowExpandColumn` | `bool` | `false` | 读写 |
| `ShowHeader` | `bool` | `true` | 读写 |
| `ShowSelectionColumn` | `bool` | `false` | 读写 |
| `TableSize` | `AntSize` | `Large` | 读写 |
| `RealizedRowCount` | `int` | — | 只读，当前已实例化的行容器数（验证虚拟化用） |

| 附加属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `ColumnAlign` | `Nullable<AntTableColumnAlign>` | `null` | 通过 `AntTable.SetColumnAlign` 设置 |
| `ColumnEllipsis` | `bool` | `false` | 通过 `AntTable.SetColumnEllipsis` 设置 |
| `ColumnFixed` | `AntTableFixed` | `None` | 通过 `AntTable.SetColumnFixed` 设置 |
| `ColumnHidden` | `bool` | `false` | 通过 `AntTable.SetColumnHidden` 设置 |
| `ColumnMinWidth` | `double` | `0` | 通过 `AntTable.SetColumnMinWidth` 设置 |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `ClearSelection()` | `void` | 实例 |
| `GetColumnAlign(DataGridColumn column)` | `Nullable<AntTableColumnAlign>` | 静态 |
| `GetColumnEllipsis(DataGridColumn column)` | `bool` | 静态 |
| `GetColumnFixed(DataGridColumn column)` | `AntTableFixed` | 静态 |
| `GetColumnHidden(DataGridColumn column)` | `bool` | 静态 |
| `GetColumnMinWidth(DataGridColumn column)` | `double` | 静态 |
| `SelectAllRows()` | `void` | 实例 |
| `SetColumnAlign(DataGridColumn column, Nullable<AntTableColumnAlign> value)` | `void` | 静态 |
| `SetColumnEllipsis(DataGridColumn column, bool value)` | `void` | 静态 |
| `SetColumnFixed(DataGridColumn column, AntTableFixed value)` | `void` | 静态 |
| `SetColumnHidden(DataGridColumn column, bool value)` | `void` | 静态 |
| `SetColumnMinWidth(DataGridColumn column, double value)` | `void` | 静态 |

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

table.SelectAllRows();
table.ClearSelection();
table.IsLoading = true;   // 加载遮罩
```

### AntTag

antd Tag：预设色 / 边框 / 可关闭。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTag()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Color` | `TagColor` | `Default` | 读写 |
| `Content` | `object` | `null` | 读写 |
| `CustomColor` | `string` | `""` | 读写 |
| `Icon` | `string` | `""` | 读写 |
| `IsBordered` | `bool` | `true` | 读写 |
| `IsClosable` | `bool` | `false` | 读写 |
| `Size` | `AntSize` | `Middle` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `Closed` | `EventHandler` |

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

### AntCheckableTag

antd Tag.CheckableTag：可选中标签，选中后填充主色。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntCheckableTag()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Content` | `object` | `null` | 读写 |
| `IsChecked` | `bool` | `false` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `CheckedChanged` | `EventHandler` |

**C# 调用**

```csharp
var checkable = new AntCheckableTag
{
    Content = "前端",
    IsChecked = true
};
checkable.CheckedChanged += (_, _) => { /* 按 checkable.IsChecked 过滤 */ };
```

### AntTimeline

antd Timeline：模式 / 反向 / 待定项。

- 基类：`ItemsControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTimeline()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `HasPending` | `bool` | `false` | 读写 |
| `IsReverse` | `bool` | `false` | 读写 |
| `Mode` | `TimelineMode` | `Left` | 读写 |
| `Pending` | `object` | `null` | 读写 |
| `PendingText` | `string` | `""` | 读写 |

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

### AntTooltip

antd Tooltip：悬停显示一行文字，深色气泡 + 小三角。

- 基类：`ContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTooltip()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Color` | `Brush` | `null` | 读写 |
| `Delay` | `int` | `100` | 读写 |
| `IsOpen` | `bool` | `false` | 读写 |
| `MouseLeaveDelay` | `double` | `0` | 读写 |
| `Placement` | `AntTooltipPlacement` | `Top` | 读写 |
| `ShowArrow` | `bool` | `true` | 读写 |
| `Title` | `object` | `null` | 读写 |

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

### AntTour

antd Tour：分步引导，遮罩挖空目标区域，浮层提供上一步/下一步/关闭。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTour()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Current` | `int` | `0` | 读写 |
| `IsOpen` | `bool` | `false` | 读写 |
| `ShowArrow` | `bool` | `true` | 读写 |
| `ShowIndicator` | `bool` | `true` | 读写 |
| `ShowMask` | `bool` | `true` | 读写 |
| `Steps` | `IEnumerable` | `null` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `Closed` | `EventHandler` |
| `Finished` | `EventHandler` |
| `StepChanged` | `EventHandler<int>` |

**C# 调用**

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

### AntTourStep

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTourStep(string title, string description, FrameworkElement target)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `CloseText` | `string` | 读写 |
| `Cover` | `object` | 读写 |
| `Description` | `string` | 只读 |
| `NextText` | `string` | 读写 |
| `Placement` | `Nullable<PlacementMode>` | 读写 |
| `PrevText` | `string` | 读写 |
| `Target` | `FrameworkElement` | 只读 |
| `Title` | `string` | 只读 |

**C# 调用**

```csharp
var step = new AntTourStep("第一步", "点击新建按钮", btnCreate);
// Title / Description / Target 均为构造后只读
```

### AntTree

antd Tree 的 WPF 形态：TreeView + antd 语义属性。 属性以附加属性注册并开启 Inherits，因此 TreeViewItem 模板内可直接读到节点的勾选/连线/图标开关。

- 基类：`TreeView`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTree()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `SearchValue` | `string` | `null` | 读写 |

| 附加属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `Icon` | `object` | `null` | 通过 `AntTree.SetIcon` 设置 |
| `IsBlockNode` | `bool` | `false` | 通过 `AntTree.SetIsBlockNode` 设置 |
| `IsCheckable` | `bool` | `false` | 通过 `AntTree.SetIsCheckable` 设置 |
| `IsDraggable` | `bool` | `false` | 通过 `AntTree.SetIsDraggable` 设置 |
| `IsLoadable` | `bool` | `false` | 通过 `AntTree.SetIsLoadable` 设置 |
| `IsLoaded` | `bool` | `false` | 通过 `AntTree.SetIsLoaded` 设置 |
| `ShowIcon` | `bool` | `false` | 通过 `AntTree.SetShowIcon` 设置 |
| `ShowLine` | `bool` | `false` | 通过 `AntTree.SetShowLine` 设置 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `IsBlockNode` | `bool` | 读写 |
| `IsCheckable` | `bool` | 读写 |
| `IsDraggable` | `bool` | 读写 |
| `ShowIcon` | `bool` | 读写 |
| `ShowLine` | `bool` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `ItemMoved` | `EventHandler<AntTreeItemMovedEventArgs>` |
| `LoadNode` | `EventHandler<AntTreeNodeLoadEventArgs>` |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `GetIcon(DependencyObject d)` | `object` | 静态 |
| `GetIsBlockNode(DependencyObject d)` | `bool` | 静态 |
| `GetIsCheckable(DependencyObject d)` | `bool` | 静态 |
| `GetIsDraggable(DependencyObject d)` | `bool` | 静态 |
| `GetIsLoadable(DependencyObject d)` | `bool` | 静态 |
| `GetIsLoaded(DependencyObject d)` | `bool` | 静态 |
| `GetShowIcon(DependencyObject d)` | `bool` | 静态 |
| `GetShowLine(DependencyObject d)` | `bool` | 静态 |
| `SetIcon(DependencyObject d, object value)` | `void` | 静态 |
| `SetIsBlockNode(DependencyObject d, bool value)` | `void` | 静态 |
| `SetIsCheckable(DependencyObject d, bool value)` | `void` | 静态 |
| `SetIsDraggable(DependencyObject d, bool value)` | `void` | 静态 |
| `SetIsLoadable(DependencyObject d, bool value)` | `void` | 静态 |
| `SetIsLoaded(DependencyObject d, bool value)` | `void` | 静态 |
| `SetShowIcon(DependencyObject d, bool value)` | `void` | 静态 |
| `SetShowLine(DependencyObject d, bool value)` | `void` | 静态 |

**C# 调用**

```csharp
var tree = new AntTree
{
    IsCheckable = true,
    ShowLine = true,
    IsBlockNode = true,
    ItemsSource = BuildTree()
};

tree.ItemMoved += (_, e) => { /* e.Item / e.Target / e.Position */ };
tree.SearchValue = "设计";   // 代码搜索
```

## 反馈

### AntAlert

antd Alert：四种类型 + 描述 + 可关闭。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntAlert()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Action` | `object` | `null` | 读写 |
| `Banner` | `bool` | `false` | 读写 |
| `CloseText` | `string` | `""` | 读写 |
| `Description` | `string` | `""` | 读写 |
| `Icon` | `string` | `""` | 读写 |
| `IsClosable` | `bool` | `false` | 读写 |
| `ShowIcon` | `bool` | `true` | 读写 |
| `Title` | `string` | `""` | 读写 |
| `Type` | `AlertType` | `Info` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `Closed` | `EventHandler` |

### AntDrawer

antd Drawer：从左右边缘滑出的遮罩抽屉。

- 基类：`ContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntDrawer()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `CloseOnEsc` | `bool` | `true` | 读写 |
| `CloseOnMaskClick` | `bool` | `true` | 读写 |
| `DrawerSize` | `DrawerSize` | `Default` | 读写 |
| `DrawerWidth` | `double` | `378` | 读写 |
| `Extra` | `object` | `null` | 读写 |
| `Footer` | `object` | `null` | 读写 |
| `IsOpen` | `bool` | `false` | 读写 |
| `Placement` | `DrawerPlacement` | `Right` | 读写 |
| `ShowClose` | `bool` | `true` | 读写 |
| `ShowMask` | `bool` | `true` | 读写 |
| `Title` | `string` | `""` | 读写 |

### AntModal

antd Modal：遮罩 + 对话框，可内嵌在任意根 Grid 中。

- 基类：`ContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntModal()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `CloseOnEsc` | `bool` | `true` | 读写 |
| `CloseOnMaskClick` | `bool` | `true` | 读写 |
| `DialogWidth` | `double` | `520` | 读写 |
| `Footer` | `object` | `null` | 读写 |
| `IsOpen` | `bool` | `false` | 读写 |
| `ModalSize` | `ModalSize` | `Default` | 读写 |
| `ShowClose` | `bool` | `true` | 读写 |
| `ShowMask` | `bool` | `true` | 读写 |
| `Title` | `string` | `""` | 读写 |

### AntProgress

antd Progress：线形 / 圆环 / 仪表盘，支持分段、成功占比与状态色。

- 基类：`FrameworkElement`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntProgress()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Format` | `string` | `""` | 读写 |
| `GapDegree` | `double` | `75` | 读写 |
| `GapPosition` | `AntProgressGapPosition` | `Bottom` | 读写 |
| `InfoAlign` | `AntProgressInfoAlign` | `End` | 读写 |
| `InfoType` | `AntProgressInfoType` | `Outer` | 读写 |
| `LineCap` | `AntProgressLineCap` | `Round` | 读写 |
| `ShowInfo` | `bool` | `true` | 读写 |
| `Size` | `AntProgressSize` | `Default` | 读写 |
| `Status` | `AntProgressStatus` | `Normal` | 读写 |
| `StepsGap` | `double` | `2` | 读写 |
| `Steps` | `int` | `0` | 读写 |
| `StrokeColor` | `Brush` | `null` | 读写 |
| `StrokeWidth` | `double` | `8` | 读写 |
| `SuccessPercent` | `double` | `0` | 读写 |
| `SuccessStrokeColor` | `Brush` | `null` | 读写 |
| `TrailColor` | `Brush` | `null` | 读写 |
| `Type` | `AntProgressType` | `Line` | 读写 |
| `Value` | `double` | `0` | 读写 |

### AntProgressRing

antd Progress(type=circle)：圆环进度，OnRender 直接绘制。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntProgressRing()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `ShowText` | `bool` | `true` | 读写 |
| `StrokeThickness` | `double` | `6` | 读写 |
| `Value` | `double` | `0` | 读写 |

### AntSkeleton

antd Skeleton：骨架屏。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntSkeleton()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `AvatarShape` | `SkeletonAvatarShape` | `Circle` | 读写 |
| `AvatarSize` | `double` | `32` | 读写 |
| `Content` | `object` | `null` | 读写 |
| `IsActive` | `bool` | `true` | 读写 |
| `Loading` | `bool` | `true` | 读写 |
| `Round` | `bool` | `false` | 读写 |
| `Rows` | `int` | `3` | 读写 |
| `ShowAvatar` | `bool` | `false` | 读写 |
| `ShowTitle` | `bool` | `true` | 读写 |
| `TitleWidth` | `double` | `180` | 读写 |

### AntSpin

antd Spin：旋转指示 + 提示文案。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntSpin()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Delay` | `int` | `0` | 读写 |
| `IsSpinning` | `bool` | `true` | 读写 |
| `SpinSize` | `SpinSize` | `Default` | 读写 |
| `Tip` | `string` | `""` | 读写 |

### AntResult

antd Result：结果页。

- 基类：`Control`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntResult()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Content` | `object` | `null` | 读写 |
| `Icon` | `string` | `""` | 读写 |
| `Status` | `ResultStatus` | `Info` | 读写 |
| `SubTitle` | `string` | `""` | 读写 |
| `Title` | `string` | `""` | 读写 |

### AntWatermark

antd Watermark：在内容上平铺低透明度文字水印。

- 基类：`ContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntWatermark()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `WatermarkColor` | `Brush` | `null` | 读写 |
| `WatermarkFontSize` | `double` | `14` | 读写 |
| `WatermarkGap` | `double` | `80` | 读写 |
| `WatermarkOpacity` | `double` | `0.15` | 读写 |
| `WatermarkRotate` | `double` | `-22` | 读写 |
| `WatermarkText` | `string` | `"AntDesign"` | 读写 |

### AntPopconfirm

点击触发器后在浮层里二次确认，对齐 antd Popconfirm。

- 基类：`ContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntPopconfirm()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `CancelText` | `string` | `"取消"` | 读写 |
| `Description` | `string` | `"操作提交后将立即生效，且不可撤销。"` | 读写 |
| `Icon` | `string` | `"ExclamationCircleOutlined"` | 读写 |
| `IsOpen` | `bool` | `false` | 读写 |
| `OkDanger` | `bool` | `false` | 读写 |
| `OkText` | `string` | `"确定"` | 读写 |
| `Placement` | `PlacementMode` | `Bottom` | 读写 |
| `ShowCancel` | `bool` | `true` | 读写 |
| `Title` | `string` | `"确认执行此操作？"` | 读写 |

| 事件 | 参数 |
| --- | --- |
| `Canceled` | `EventHandler` |
| `Confirmed` | `EventHandler` |

## 其他

### AntAffix

antd Affix：滚动超过 OffsetTop 后把内容固定在视口顶部。

- 基类：`ContentControl`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntAffix()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `OffsetTop` | `double` | `0` | 读写 |

### AntBorderBeam

边框流光：在容器圆角边框上叠加持续环绕的装饰性高亮，用于强化焦点但不承载业务状态。 继承 <see cref="Border"/>，原有 Background / BorderBrush / CornerRadius / Padding / Child 均可继续使用。

- 基类：`Border`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntBorderBeam()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `BeamOpacity` | `double` | `1` | 读写 |
| `Color` | `Brush` | `null` | 读写 |
| `ColorStops` | `IEnumerable<AntBorderBeamColorStop>` | `null` | 读写 |
| `Count` | `int` | `1` | 读写 |
| `Duration` | `double` | `6` | 读写 |
| `IsPlaying` | `bool` | `true` | 读写 |
| `Items` | `IEnumerable<AntBorderBeamItem>` | `null` | 读写 |
| `LineWidth` | `double` | `1` | 读写 |
| `Outset` | `double` | `0` | 读写 |
| `RespectReducedMotion` | `bool` | `true` | 读写 |
| `Reverse` | `bool` | `false` | 读写 |
| `Size` | `double` | `100` | 读写 |

**C# 调用**

```csharp
var beam = new AntBorderBeam
{
    CornerRadius = new CornerRadius(12),
    Padding = new Thickness(24),
    Duration = 3.2,
    LineWidth = 2.5,
    Items = new[]
    {
        new AntBorderBeamItem { Color = Brushes.DodgerBlue, Size = 80 },
        new AntBorderBeamItem { Color = Brushes.MediumPurple, Size = 120, LineWidth = 3, Outset = 2 }
    }
};

beam.Child = new TextBlock { Text = "被强调的容器内容" };
```

### AntBorderBeamItem

单条流光的局部配置，用于 <see cref="AntBorderBeam.Items"/>。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntBorderBeamItem()` | 无参 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Color` | `Brush` | 读写 |
| `ColorStops` | `IEnumerable<AntBorderBeamColorStop>` | 读写 |
| `LineWidth` | `Nullable<double>` | 读写 |
| `Outset` | `Nullable<double>` | 读写 |
| `Size` | `Nullable<double>` | 读写 |

**C# 调用**

```csharp
var item = new AntBorderBeamItem
{
    Color = Brushes.MediumPurple,
    LineWidth = 3,
    Size = 120,
    Outset = 2
};
```

### Ant

- 基类：`object`
- 类型：抽象类

| 附加属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `ButtonSize` | `AntSize` | `Middle` | 通过 `Ant.SetButtonSize` 设置 |
| `Color` | `ButtonColor` | `Default` | 通过 `Ant.SetColor` 设置 |
| `ColorVariant` | `ColorVariant` | `Outlined` | 通过 `Ant.SetColorVariant` 设置 |
| `CornerRadius` | `CornerRadius` | `6,6,6,6` | 通过 `Ant.SetCornerRadius` 设置 |
| `Ghost` | `bool` | `false` | 通过 `Ant.SetGhost` 设置 |
| `IconPlacement` | `IconPlacement` | `Left` | 通过 `Ant.SetIconPlacement` 设置 |
| `Icon` | `string` | `""` | 通过 `Ant.SetIcon` 设置 |
| `IsBlock` | `bool` | `false` | 通过 `Ant.SetIsBlock` 设置 |
| `IsDanger` | `bool` | `false` | 通过 `Ant.SetIsDanger` 设置 |
| `IsLoading` | `bool` | `false` | 通过 `Ant.SetIsLoading` 设置 |
| `Placeholder` | `string` | `""` | 通过 `Ant.SetPlaceholder` 设置 |
| `PopoverActive` | `bool` | `false` | 通过 `Ant.SetPopoverActive` 设置 |
| `Shape` | `ButtonShape` | `Default` | 通过 `Ant.SetShape` 设置 |
| `Status` | `Status` | `Default` | 通过 `Ant.SetStatus` 设置 |
| `Variant` | `ButtonVariant` | `Default` | 通过 `Ant.SetVariant` 设置 |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `GetButtonSize(DependencyObject d)` | `AntSize` | 静态 |
| `GetColor(DependencyObject d)` | `ButtonColor` | 静态 |
| `GetColorVariant(DependencyObject d)` | `ColorVariant` | 静态 |
| `GetCornerRadius(DependencyObject d)` | `CornerRadius` | 静态 |
| `GetGhost(DependencyObject d)` | `bool` | 静态 |
| `GetIcon(DependencyObject d)` | `string` | 静态 |
| `GetIconPlacement(DependencyObject d)` | `IconPlacement` | 静态 |
| `GetIsBlock(DependencyObject d)` | `bool` | 静态 |
| `GetIsDanger(DependencyObject d)` | `bool` | 静态 |
| `GetIsLoading(DependencyObject d)` | `bool` | 静态 |
| `GetPlaceholder(DependencyObject d)` | `string` | 静态 |
| `GetPopoverActive(DependencyObject d)` | `bool` | 静态 |
| `GetShape(DependencyObject d)` | `ButtonShape` | 静态 |
| `GetStatus(DependencyObject d)` | `Status` | 静态 |
| `GetVariant(DependencyObject d)` | `ButtonVariant` | 静态 |
| `SetButtonSize(DependencyObject d, AntSize value)` | `void` | 静态 |
| `SetColor(DependencyObject d, ButtonColor value)` | `void` | 静态 |
| `SetColorVariant(DependencyObject d, ColorVariant value)` | `void` | 静态 |
| `SetCornerRadius(DependencyObject d, CornerRadius value)` | `void` | 静态 |
| `SetGhost(DependencyObject d, bool value)` | `void` | 静态 |
| `SetIcon(DependencyObject d, string value)` | `void` | 静态 |
| `SetIconPlacement(DependencyObject d, IconPlacement value)` | `void` | 静态 |
| `SetIsBlock(DependencyObject d, bool value)` | `void` | 静态 |
| `SetIsDanger(DependencyObject d, bool value)` | `void` | 静态 |
| `SetIsLoading(DependencyObject d, bool value)` | `void` | 静态 |
| `SetPlaceholder(DependencyObject d, string value)` | `void` | 静态 |
| `SetPopoverActive(DependencyObject d, bool value)` | `void` | 静态 |
| `SetShape(DependencyObject d, ButtonShape value)` | `void` | 静态 |
| `SetStatus(DependencyObject d, Status value)` | `void` | 静态 |
| `SetVariant(DependencyObject d, ButtonVariant value)` | `void` | 静态 |

## 辅助类型

### AntAutoCompleteFilter

- 基类：`Enum`
- 类型：值类型

### AntAutoCompletePlacement

下拉浮层相对输入框的位置：只区分上下。

- 基类：`Enum`
- 类型：值类型

### AntBorderBeamColorStop

渐变停靠点，Percent 使用与 antd 一致的 0~100 输入区间。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntBorderBeamColorStop()` | 无参 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Color` | `Color` | 读写 |
| `Percent` | `double` | 读写 |

### AntBrushTransitionConverter

颜色过渡：把控件上的 Brush 依赖属性转换成可动画的 SolidColorBrush， 颜色变化时按 AntDurationFast（0.1s）+ AntEaseStandard 补间。 共享令牌画刷是冻结的，不能直接动画，因此这里为每次求值新建一份克隆； 基准色直接设为目标色，保证即使动画被中断，最终渲染也一定是目标色。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntBrushTransitionConverter()` | 无参 |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `Convert(Object[] values, Type targetType, object parameter, CultureInfo culture)` | `object` | 实例 |
| `ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)` | `Object[]` | 实例 |

### AntCascaderDisplay

选中项在输入框里的显示方式：完整路径，或只显示最后一级。

- 基类：`Enum`
- 类型：值类型

### AntCascaderExpandTrigger

展开子级的方式：点击当前项，或鼠标移入即成。

- 基类：`Enum`
- 类型：值类型

### AntColorFormat

antd ColorPicker 的颜色值格式。

- 基类：`Enum`
- 类型：值类型

### AntColorPickerMode

antd ColorPicker 的取色方式。

- 基类：`Enum`
- 类型：值类型

### AntCornerRadiusConverter

按钮圆角：values[0]=Shape（Circle/Round 时取 999），values[1]=附加的 CornerRadius。 让「组合按钮」只改首尾两端的圆角，而不必在模板里另开一套状态。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntCornerRadiusConverter()` | 无参 |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `Convert(Object[] values, Type targetType, object parameter, CultureInfo culture)` | `object` | 实例 |
| `ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)` | `Object[]` | 实例 |

### AntDatePickerType

antd DatePicker 的取值粒度。

- 基类：`Enum`
- 类型：值类型

### AntDescriptionItem

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntDescriptionItem()` | 无参 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Label` | `string` | 读写 |
| `Span` | `int` | 读写 |
| `Value` | `string` | 读写 |

### AntFlex

- 基类：`object`
- 类型：抽象类

| 附加属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `AlignSelf` | `AntFlexAlignSelf` | `Auto` | 通过 `AntFlex.SetAlignSelf` 设置 |
| `Basis` | `double` | `NaN` | 通过 `AntFlex.SetBasis` 设置 |
| `Grow` | `double` | `0` | 通过 `AntFlex.SetGrow` 设置 |
| `Shrink` | `double` | `1` | 通过 `AntFlex.SetShrink` 设置 |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `GetAlignSelf(DependencyObject element)` | `AntFlexAlignSelf` | 静态 |
| `GetBasis(DependencyObject element)` | `double` | 静态 |
| `GetGrow(DependencyObject element)` | `double` | 静态 |
| `GetShrink(DependencyObject element)` | `double` | 静态 |
| `SetAlignSelf(DependencyObject element, AntFlexAlignSelf value)` | `void` | 静态 |
| `SetBasis(DependencyObject element, double value)` | `void` | 静态 |
| `SetGrow(DependencyObject element, double value)` | `void` | 静态 |
| `SetShrink(DependencyObject element, double value)` | `void` | 静态 |

### AntFlexAlign

- 基类：`Enum`
- 类型：值类型

### AntFlexAlignSelf

- 基类：`Enum`
- 类型：值类型

### AntFlexDirection

- 基类：`Enum`
- 类型：值类型

### AntFlexJustify

- 基类：`Enum`
- 类型：值类型

### AntHorizontalPaddingConverter

把单个数值转换成左右留白的 Thickness（Avatar 的 gap）。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntHorizontalPaddingConverter()` | 无参 |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `Convert(object value, Type targetType, object parameter, CultureInfo culture)` | `object` | 实例 |
| `ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)` | `object` | 实例 |

### AntIconMarginConverter

图标槽与文字之间的间距：values[0]=图标字符，values[1]=Content。 只有图标（没有文字）时两侧都收成 0，保证圆形图标按钮的图标真正居中； 有文字时按图标位置给出 6px 的单侧间距。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntIconMarginConverter()` | 无参 |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `Convert(Object[] values, Type targetType, object parameter, CultureInfo culture)` | `object` | 实例 |
| `ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)` | `Object[]` | 实例 |

### AntIconSlotVisibilityConverter

图标槽可见性：values[0]=图标字符，values[1]=图标位置（Left/Right）， ConverterParameter 取 "Start"/"End"，决定该槽是否显示。

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntIconSlotVisibilityConverter()` | 无参 |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `Convert(Object[] values, Type targetType, object parameter, CultureInfo culture)` | `object` | 实例 |
| `ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)` | `Object[]` | 实例 |

### AntLayoutDock

- 基类：`Enum`
- 类型：值类型

### AntMenuItem

Menu 的数据项（Lookless，仅承载数据，模板在 AntNavigation.xaml 中）

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntMenuItem()` | 无参 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Icon` | `string` | 读写 |
| `Key` | `string` | 读写 |
| `Tag` | `object` | 读写 |
| `Text` | `string` | 读写 |

### AntPickerVariant

antd 5 的输入框外观：描边 / 填充 / 无边框。

- 基类：`Enum`
- 类型：值类型

### AntPopoverPlacement

antd Popover 的 12 向停靠位置。

- 基类：`Enum`
- 类型：值类型

### AntProgressGapPosition

仪表盘缺口位置（antd gapPosition）。

- 基类：`Enum`
- 类型：值类型

### AntProgressInfoAlign

百分比文字的水平对齐（antd percentPosition.align）。

- 基类：`Enum`
- 类型：值类型

### AntProgressInfoType

百分比文字在进度条内部还是外部（antd percentPosition.type）。

- 基类：`Enum`
- 类型：值类型

### AntProgressLineCap

进度条端点形状（antd strokeLinecap）。

- 基类：`Enum`
- 类型：值类型

### AntProgressSize

进度条尺寸（antd size 的 small / default）。

- 基类：`Enum`
- 类型：值类型

### AntProgressStatus

antd Progress 的状态（决定颜色与文案）。

- 基类：`Enum`
- 类型：值类型

### AntProgressType

antd Progress 的形态。

- 基类：`Enum`
- 类型：值类型

### AntScrollProgressRing

沿按钮外缘绘制滚动进度圆弧；Progress 为 0 时不绘制，1 时闭合为整圆。

- 基类：`FrameworkElement`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntScrollProgressRing()` | 无参 |

| 属性 | 类型 | 默认 | 读写 |
| --- | --- | --- | --- |
| `Progress` | `double` | `0` | 读写 |
| `RingBrush` | `Brush` | `#FF1E90FF` | 读写 |
| `RingThickness` | `double` | `2` | 读写 |

### AntSize

- 基类：`Enum`
- 类型：值类型

### AntTabItem

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTabItem()` | 无参 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Content` | `object` | 读写 |
| `Header` | `string` | 读写 |

### AntTableColumnAlign

- 基类：`Enum`
- 类型：值类型

### AntTableFixed

- 基类：`Enum`
- 类型：值类型

### AntTheme

- 基类：`Enum`
- 类型：值类型

### AntTimelineItem

- 基类：`object`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTimelineItem()` | 无参 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Content` | `string` | 读写 |
| `Dot` | `object` | 读写 |
| `DotColor` | `Brush` | 读写 |
| `IsAlternateRight` | `bool` | 读写 |
| `Label` | `string` | 读写 |
| `Position` | `TimelineItemPosition` | 读写 |
| `Status` | `Status` | 读写 |
| `Time` | `string` | 读写 |
| `Title` | `string` | 读写 |

### AntTooltipPlacement

Tooltip 相对目标的位置，对应 antd 的 12 向 placement。

- 基类：`Enum`
- 类型：值类型

### AntTransferChangedEventArgs

穿梭完成后的回调参数。

- 基类：`EventArgs`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTransferChangedEventArgs(IReadOnlyList<object> targetKeys, AntTransferDirection direction, IReadOnlyList<object> moveKeys)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Direction` | `AntTransferDirection` | 只读 |
| `MoveKeys` | `IReadOnlyList<object>` | 只读 |
| `TargetKeys` | `IReadOnlyList<object>` | 只读 |

### AntTransferDirection

穿梭方向：left 表示退回左栏，right 表示移入右栏。

- 基类：`Enum`
- 类型：值类型

### AntTransferScrollEventArgs

某一栏列表滚动回调参数。

- 基类：`EventArgs`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTransferScrollEventArgs(AntTransferDirection direction, double verticalOffset)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Direction` | `AntTransferDirection` | 只读 |
| `VerticalOffset` | `double` | 只读 |

### AntTransferSearchEventArgs

搜索框内容变化回调参数。

- 基类：`EventArgs`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTransferSearchEventArgs(AntTransferDirection direction, string value)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Direction` | `AntTransferDirection` | 只读 |
| `Value` | `string` | 只读 |

### AntTransferSelectionChangedEventArgs

勾选变化回调参数：两侧各自的选中 key。

- 基类：`EventArgs`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTransferSelectionChangedEventArgs(IReadOnlyList<object> sourceSelectedKeys, IReadOnlyList<object> targetSelectedKeys)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `SourceSelectedKeys` | `IReadOnlyList<object>` | 只读 |
| `TargetSelectedKeys` | `IReadOnlyList<object>` | 只读 |

### AntTransferStatus

穿梭框的校验状态。

- 基类：`Enum`
- 类型：值类型

### AntTreeDropPosition

节点被拖放到的位置关系。

- 基类：`Enum`
- 类型：值类型

### AntTreeItemMovedEventArgs

- 基类：`EventArgs`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTreeItemMovedEventArgs(TreeViewItem item, TreeViewItem target, AntTreeDropPosition position)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Item` | `TreeViewItem` | 只读 |
| `Position` | `AntTreeDropPosition` | 只读 |
| `Target` | `TreeViewItem` | 只读 |

### AntTreeNodeLoadEventArgs

异步加载节点的完成回调参数。

- 基类：`EventArgs`
- 类型：类

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Node` | `TreeViewItem` | 只读 |

| 方法 | 返回 | 说明 |
| --- | --- | --- |
| `Fail()` | `void` | 实例 |
| `SetChildren(IEnumerable<TreeViewItem> children)` | `void` | 实例 |

### AntTreeSelectChangedEventArgs

- 基类：`EventArgs`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTreeSelectChangedEventArgs(IReadOnlyList<string> values, IReadOnlyList<AntTreeSelectItem> items, AntTreeSelectChangeSource source)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Items` | `IReadOnlyList<AntTreeSelectItem>` | 只读 |
| `Source` | `AntTreeSelectChangeSource` | 只读 |
| `Values` | `IReadOnlyList<string>` | 只读 |

### AntTreeSelectChangeSource

变更来源。

- 基类：`Enum`
- 类型：值类型

### AntTreeSelectLoadDataEventArgs

- 基类：`EventArgs`
- 类型：类

| 构造函数 | 参数 |
| --- | --- |
| `new AntTreeSelectLoadDataEventArgs(AntTreeSelectItem item)` | 见左 |

| 普通属性 | 类型 | 读写 |
| --- | --- | --- |
| `Item` | `AntTreeSelectItem` | 只读 |

### AntTreeSelectPlacement

下拉浮层相对选择框的位置，对应 antd 的 placement。

- 基类：`Enum`
- 类型：值类型

### AntTreeSelectStrategy

勾选后回填哪些节点，对应 antd 的 showCheckedStrategy。

- 基类：`Enum`
- 类型：值类型

## 模板重写的原生控件

这些单元没有独立 `Ant*` 类，antd 语义由“原生属性 + `Ant` 附加属性 + 重写模板”组成，API 入口如下：

| 单元 | WPF 基底 | antd 语义入口 | 主题文件 |
| --- | --- | --- | --- |
| Button | `Button` | `Ant.Variant` / `Ant.ButtonSize` / `Ant.IsDanger` / `Ant.IsLoading` / `Ant.Icon` / `Ant.Color` | `AntButton.xaml` |
| Button.Group | `AntButtonGroup` | `Compact` / `Spacing` / `Orientation` | `AntButton.xaml` |
| Input / TextArea | `TextBox` | `Text` / `MaxLength` / `AcceptsReturn` / `Ant.Status` / `Ant.Placeholder` | `AntInput.xaml` |
| Select | `ComboBox` | `ItemsSource` / `SelectedItem` / `SelectedIndex` / `Ant.Status` | `AntInput.xaml` |
| Tabs | `TabControl` | `Items` / `SelectedIndex` / `TabStripPlacement`（line / card 模板） | `AntNavigation.xaml` |
| Checkbox | `CheckBox` | `IsChecked`（三态 `null`）/ `IsThreeState` | `AntInput.xaml` |
| Radio | `RadioButton` | `IsChecked` / `GroupName` | `AntDisplay.xaml` |
| Switch | `ToggleButton` | `IsChecked` | `AntDisplay.xaml` |
| Slider | `Slider` | `Minimum` / `Maximum` / `Value` / `TickFrequency` / `IsSnapToTickEnabled` | `AntInput.xaml` |
| List | `ListBox` | `ItemsSource` / `SelectedItem` / `ItemTemplate` | `AntDisplay.xaml` |
| TreeView | `TreeView` / `AntTree` | 原生节点 + `AntTree` 附加属性 | `AntDisplay.xaml` |
| Table | `AntTable : DataGrid` | 见上方 `AntTable` 小节 | `AntDisplay.xaml` |

## 枚举

| 枚举 | 取值 |
| --- | --- |
| `AlertType` | `Info` / `Success` / `Warning` / `Error` |
| `AntAutoCompleteFilter` | `StartsWith` / `Contains` |
| `AntAutoCompletePlacement` | `Bottom` / `Top` |
| `AntCascaderDisplay` | `Full` / `Leaf` |
| `AntCascaderExpandTrigger` | `Click` / `Hover` |
| `AntColorFormat` | `Hex` / `Rgb` / `Hsb` |
| `AntColorPickerMode` | `Picker` / `Presets` / `Both` |
| `AntDatePickerType` | `Date` / `Week` / `Month` / `Quarter` / `Year` |
| `AntFlexAlign` | `Start` / `Center` / `End` / `Stretch` |
| `AntFlexAlignSelf` | `Auto` / `Start` / `Center` / `End` / `Stretch` |
| `AntFlexDirection` | `Row` / `Column` |
| `AntFlexJustify` | `Start` / `Center` / `End` / `SpaceBetween` / `SpaceAround` / `SpaceEvenly` |
| `AntLayoutDock` | `Top` / `Bottom` / `Left` / `Right` / `Fill` |
| `AntPickerVariant` | `Outlined` / `Filled` / `Borderless` |
| `AntPopoverPlacement` | `TopLeft` / `Top` / `TopRight` / `LeftTop` / `Left` / `LeftBottom` / `RightTop` / `Right` / `RightBottom` / `BottomLeft` / `Bottom` / `BottomRight` |
| `AntProgressGapPosition` | `Top` / `Bottom` / `Left` / `Right` |
| `AntProgressInfoAlign` | `Start` / `Center` / `End` |
| `AntProgressInfoType` | `Outer` / `Inner` |
| `AntProgressLineCap` | `Round` / `Butt` / `Square` |
| `AntProgressSize` | `Default` / `Small` |
| `AntProgressStatus` | `Normal` / `Active` / `Success` / `Exception` |
| `AntProgressType` | `Line` / `Circle` / `Dashboard` |
| `AntSize` | `Small` / `Middle` / `Large` |
| `AntTableColumnAlign` | `Left` / `Center` / `Right` |
| `AntTableFixed` | `None` / `Start` / `End` |
| `AntTheme` | `Light` / `Dark` |
| `AntTooltipPlacement` | `Top` / `TopLeft` / `TopRight` / `Bottom` / `BottomLeft` / `BottomRight` / `Left` / `LeftTop` / `LeftBottom` / `Right` / `RightTop` / `RightBottom` |
| `AntTransferDirection` | `Left` / `Right` |
| `AntTransferStatus` | `Default` / `Error` / `Warning` |
| `AntTreeDropPosition` | `Before` / `After` / `Inside` |
| `AntTreeSelectChangeSource` | `Select` / `Deselect` / `Clear` |
| `AntTreeSelectPlacement` | `BottomLeft` / `BottomRight` / `TopLeft` / `TopRight` |
| `AntTreeSelectStrategy` | `ShowAll` / `ShowParent` / `ShowChild` |
| `AvatarShape` | `Circle` / `Square` |
| `BadgeStatus` | `Default` / `Success` / `Processing` / `Error` / `Warning` |
| `ButtonColor` | `Default` / `Primary` / `Danger` / `Blue` / `Purple` / `Cyan` / `Green` / `Magenta` / `Pink` / `Red` / `Orange` / `Yellow` / `Volcano` / `Gold` / `Lime` |
| `ButtonShape` | `Default` / `Circle` / `Round` |
| `ButtonVariant` | `Default` / `Primary` / `Dashed` / `Text` / `Link` |
| `CalendarMode` | `Month` / `Year` |
| `CarouselDotPosition` | `Bottom` / `Top` / `Left` / `Right` |
| `CarouselEffect` | `ScrollX` / `Fade` |
| `ColorVariant` | `Outlined` / `Solid` / `Dashed` / `Filled` / `Text` / `Link` |
| `DescriptionsLayout` | `Horizontal` / `Vertical` |
| `DividerTextPlacement` | `Left` / `Center` / `Right` |
| `DrawerPlacement` | `Left` / `Right` / `Top` / `Bottom` |
| `DrawerSize` | `Small` / `Default` / `Large` |
| `ExpandIconPosition` | `Start` / `End` |
| `FloatButtonShape` | `Circle` / `Square` |
| `FloatButtonVariant` | `Default` / `Primary` |
| `FormLabelPlacement` | `Top` / `Left` |
| `IconPlacement` | `Left` / `Right` |
| `ModalSize` | `Small` / `Default` / `Large` |
| `NotificationPlacement` | `TopRight` / `TopLeft` / `BottomRight` / `BottomLeft` |
| `PanelCollapsible` | `Header` / `Icon` / `Disabled` |
| `QRCodeStatus` | `Active` / `Expired` / `Loading` / `Scanned` |
| `QrErrorLevel` | `L` / `M` / `Q` / `H` |
| `ResultStatus` | `Info` / `Success` / `Warning` / `Error` / `NotFound` / `Forbidden` / `ServerError` |
| `SegmentedShape` | `Default` / `Round` |
| `SkeletonAvatarShape` | `Circle` / `Square` |
| `SpinSize` | `Small` / `Default` / `Large` |
| `Status` | `Default` / `Success` / `Error` / `Warning` / `Processing` |
| `StepStatus` | `Wait` / `Process` / `Finish` / `Error` |
| `TagColor` | `Default` / `Primary` / `Success` / `Warning` / `Error` / `Magenta` / `Red` / `Volcano` / `Orange` / `Gold` / `Lime` / `Green` / `Cyan` / `Blue` / `Geekblue` / `Purple` |
| `TextType` | `Default` / `Secondary` / `Success` / `Warning` / `Danger` |
| `TimelineItemPosition` | `Inherit` / `Left` / `Right` |
| `TimelineMode` | `Left` / `Right` / `Alternate` |
| `TriggerMode` | `Click` / `Hover` / `Focus` / `Manual` |


## 地图与无障碍（1.1.0 新增）

### AntChoroplethMap

面量地图（antd ChoroplethMap / AreaMap）：把 GeoJSON 的面状要素离线解析后按数值填色。

- 基类：`FrameworkElement`（自绘 `OnRender`，不依赖联网底图与第三方 GIS 库）
- 类型：类

| 属性 | 类型 | 默认 | 说明 |
| --- | --- | --- | --- |
| `GeoJson` | `string` | `""` | FeatureCollection 文本，支持 Polygon / MultiPolygon / GeometryCollection |
| `Data` | `IEnumerable?` | `null` | 任意行数据集合，字段名由下面两个属性指定 |
| `NameField` | `string` | `"name"` | 区域名字段；同时匹配 GeoJSON `properties.name` |
| `ValueField` | `string` | `"value"` | 数值字段，决定色阶位置 |
| `LowColor` | `string` | `"#E6F0FF"` | 低值端颜色 |
| `HighColor` | `string` | `"#1677FF"` | 高值端颜色 |
| `Stroke` | `Brush?` | `null` | 边界画刷，空则用主色描边 |
| `StrokeThickness` | `double` | `1` | 边界线宽 |
| `ShowLabel` | `bool` | `false` | 区域名标注 |
| `LabelMinArea` | `double` | `900` | 屏幕面积小于该值的区域不标注（避免字叠在一起） |
| `Format` | `string` | `"{0:#,0}"` | 数值格式化，参与图例与提示 |
| `MapPadding` | `double` | `12` | 画布内边距 |
| `ShowLegend` | `bool` | `true` | 左下角连续色阶图例 |
| `LegendTitle` | `string` | `""` | 图例标题 |
| `TextBrush` | `Brush?` | `null` | 标注与图例文字画刷 |

```csharp
var map = new AntChoroplethMap { Height = 320, GeoJson = json };
map.Data = new[] { new { name = "华东", value = 3120.0 } };
```

### ThemeManager（1.1.0 新增成员）

| 成员 | 类型 | 说明 |
| --- | --- | --- |
| `SetCompact(bool)` / `ToggleCompact()` | 方法 | 紧凑模式，等价 antd `compactAlgorithm`；幂等，重复切换不叠加 |
| `IsCompact` | `bool` | 只读状态 |
| `SetDirection(FlowDirection)` / `ToggleDirection()` | 方法 | 等价 `ConfigProvider direction="rtl"`，会同步已打开窗口 |
| `Direction` / `IsRtl` | `FlowDirection` / `bool` | 当前方向与是否 RTL |
| `DirectionChanged` | 事件 | 方向切换通知 |
| `ApplyDirectionTo(Window)` | 方法 | 把当前方向套到指定窗口（新建窗口时调用） |

### AntAutomationPeer

| 成员 | 说明 |
| --- | --- |
| `GetAutomationControlTypeCore()` | 映射 antd 语义：Gauge/Progress/ProgressRing → `ProgressBar`，Tag/Statistic/Icon → `Text`，各类图表与地图 → `Image`，其余按 `IsTabStop` 区分 |
| `GetNameCore()` | 依次取 `AutomationProperties.Name` → `Title` → `Text`/`Content`/`Header`，再拼 `Value`/`Percent` |
| `GetHelpTextCore()` | 取 `AutomationProperties.HelpText`，否则用控件类型名兜底 |

