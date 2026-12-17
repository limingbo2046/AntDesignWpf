# 三、工程结构：对标 MaterialDesignInXamlToolkit

## 1. 参考对象的结构拆解

MaterialDesignInXamlToolkit（MDIX）的工程组织可以抽象成四层：

```
MaterialDesignInXamlToolkit/
├─ MaterialDesignThemes.Wpf/          # 核心库：主题 + 控件 + 转换器
│  ├─ Theme/                          # 资源字典：Color/Typography/Elevation + 各控件样式
│  ├─ Controls/                       # 原生没有的语义控件（Card、DialogHost、Chip…）
│  ├─ Converters/                     # 模板里用的值转换器
│  ├─ BundledTheme.cs / PaletteHelper # 主题配置 API（代码入口）
│  └─ MaterialDesignTheme.Defaults.xaml# 一键合并的默认主题
├─ MaterialDesignThemes.Wpf.Transitions/  # 附加能力包（转场）
├─ MaterialDesignThemes.Wpf.Icons/        # 图标包
└─ MaterialDesignDemo/                # Gallery：控件陈列 + 用法示例
```

它有三个值得直接继承的设计决策：

1. **主题即资源字典**：`BundledTheme` 把 BaseTheme + 主/次色写进 `Application.Resources`，控件模板只引用资源键。
2. **样式覆盖优先于新控件**：绝大多数「控件」其实是原生控件的 `Style`，只有 Card/DialogHost 这类原生无对应物的才建类。
3. **库 + Gallery 双工程**：Demo 本身就是验收标准，每个控件都有一个可见的展示页。

## 2. 本项目的目录结构

```
前端库设计/
├─ AntDesign.sln
├─ README.md                        # 快速开始 + 设计说明索引
├─ docs/
│  ├─ 01-antd-design-principles.md  # 设计理念
│  ├─ 02-component-inventory.md     # 组件数量与实现矩阵
│  └─ 03-architecture.md            # 本文件
└─ src/
   ├─ AntDesign.Wpf/                # 库（对标 MaterialDesignThemes.Wpf）
   │  ├─ AntDesign.Wpf.csproj
   │  ├─ Theme/
   │  │  ├─ Tokens/
   │  │  │  ├─ AntColor.Light.xaml  # 品牌色、功能色、中性色、文本色
   │  │  │  ├─ AntColor.Dark.xaml
   │  │  │  ├─ AntTypography.xaml   # 字号/字重/行高
   │  │  │  ├─ AntLayout.xaml       # 间距、圆角、控件高度
   │  │  │  ├─ AntElevation.xaml    # 四级阴影
   │  │  │  └─ AntMotion.xaml       # 时长与缓动
   │  │  ├─ Controls/
   │  │  │  ├─ AntButton.xaml       # Button 五型 + 尺寸 + 加载
   │  │  │  ├─ AntInput.xaml        # TextBox/ComboBox/CheckBox/Radio/Switch/Slider/Progress/ToolTip/ScrollBar
   │  │  │  ├─ AntDisplay.xaml      # Card/Tag/Avatar/Badge/List/DataGrid/TreeView/Timeline/Statistic/Descriptions
   │  │  │  ├─ AntNavigation.xaml   # TabControl/Menu/Breadcrumb/Steps/Segmented/Pagination
   │  │  │  ├─ AntFeedback.xaml     # Alert/Empty/Result/Skeleton/Spin/Modal/Message/Notification
   │  │  │  ├─ AntLayout.xaml       # Divider/Space/Flex
   │  │  │  └─ AntFloat.xaml        # FloatButton / FloatButton.Group / BackTop
   │  │  ├─ AntDesignTheme.Light.xaml
   │  │  └─ AntDesignTheme.Dark.xaml
   │  ├─ Controls/
   │  │  ├─ AntAttached.cs          # 附加属性：ButtonVariant/AntSize/Icon/Status…
   │  │  ├─ DisplayControls.cs      # Card/Tag/Alert/Avatar/Badge/Divider/Space/…
   │  │  ├─ FloatControls.cs        # 悬浮按钮 / 悬浮按钮组 / 回到顶部
   │  │  ├─ NavigationControls.cs   # Breadcrumb/Steps/Segmented/Pagination/Menu
   │  │  ├─ InputControls.cs        # AntInputNumber/AntRate/AntForm/AntFormItem
   │  │  ├─ FeedbackControls.cs     # AntSpin/AntSkeleton/AntResult/AntEmpty/AntProgressRing/AntModal
   │  │  ├─ ThemeManager.cs         # 主题切换/主色/紧凑模式
   │  │  ├─ MessageService.cs       # message / notification 命令式 API
   │  │  └─ Converters.cs
   │  └─ AssemblyInfo.cs
   └─ AntDesign.Wpf.Gallery/        # Gallery（对标 MaterialDesignDemo）
      ├─ AntDesign.Wpf.Gallery.csproj
      ├─ App.xaml / App.xaml.cs
      ├─ MainWindow.xaml / .cs      # 左侧 Menu + 右侧组件陈列
      └─ Pages/*.xaml               # 通用/布局/导航/录入/展示/反馈
```

## 3. 主题机制（与 MDIX 的差异）

MDIX：`BundledTheme` 生成调色板 → 写入资源字典 → `PaletteHelper` 运行时替换。
本项目采用更轻的两级字典：

```
AntDesignTheme.Light.xaml
├─ Tokens/AntColor.Light.xaml      (主色/功能色/中性色/文本/填充)
├─ Tokens/AntTypography.xaml
├─ Tokens/AntLayout.xaml
├─ Tokens/AntElevation.xaml
├─ Tokens/AntMotion.xaml
└─ Controls/*.xaml                 (只使用 DynamicResource 引用令牌)
```

- **令牌层**只放值，不含模板；换主题 = 换一个令牌字典 + 重新合并。
- **控件层**全部用 `DynamicResource`，保证运行时换肤立即生效（`StaticResource` 只在同字典内解析，跨字典切换会失效）。
- `ThemeManager.UseLight() / UseDark() / SetPrimaryColor("#1677ff") / SetCompact(true)` 直接替换 `Application.Resources.MergedDictionaries` 中的主题项，无需重建窗口。
- 暗色不是简单反色：背景 `#141414`、容器 `#1f1f1f`、浮层 `#262626`、边框 `#424242`、文本 `rgba(255,255,255,0.85)`。

## 4. 控件实现约定

1. **能不建类就不建类**。Button/TextBox/ComboBox/CheckBox/Radio/Switch/Slider/ProgressBar/TabControl/DataGrid/TreeView/ListBox/ToolTip 全部走「原生控件 + 重写模板」。
   - CheckBox 的三态直接用原生 `IsChecked`（`bool?`）表达：`true` 主色实心 + 白勾、`false` 灰边空框、`null` 只描主色边并在中间放一个 8×8 的圆角小方块（`Indet`），模板里用 `Trigger Property="IsChecked" Value="{x:Null}"` 切换，不需要 `IsThreeState` 参与点击循环。
2. **必须建类的场景**：原生控件没有该语义（Card、Tag、Alert、Steps、Segmented、Result、Descriptions、Timeline、Statistic、Rate、Pagination…），或需要聚合多部分（FormItem、AntModal）。
3. **依赖属性优先**：所有对外 API 用 `DependencyProperty`，支持 XAML 绑定与动画；枚举命名对齐 antd（`ButtonVariant`、`AntSize`、`AlertType`、`Status`）。
4. **模板内不写死色值**，统一 `{DynamicResource AntXxxBrush}`；圆角、间距、高度同理。
5. **状态用 Trigger，且落点在 Style.Triggers**：WPF 的属性优先级为「本地值 > 动画 > **Style.Triggers** > Template.Triggers > Style Setter」。变体基础色写在 Style 的 Setter 里，`hover / pressed / disabled` 必须写在 `Style.Triggers`；写进 `ControlTemplate.Triggers` 会被 Style 里的变体色永久压住，表现为「按钮悬停没反应」。
6. **无第三方依赖**：仅引用 `PresentationFramework`，方便直接 `ProjectReference` 或打 NuGet。

## 5. 构建与验收

```powershell
dotnet build AntDesign.sln -c Release
dotnet run --project src/AntDesign.Wpf.Gallery
```

验收标准：Solution 0 warning/0 error 可编译；Gallery 能切 Light/Dark；40+ 组件页可交互；主题切换不重建窗口。

### 5.1 按钮状态矩阵（已逐项像素验证）

| 变体 | 静止 | Hover | Pressed |
| --- | --- | --- | --- |
| Default | 白底 `#D9D9D9` 边框 | 边框+文字 `#4096FF` | `#0958D9` |
| Dashed | 白底 虚线灰框 | 边框+文字 `#4096FF` | `#0958D9` |
| Primary | `#1677FF` 实心 | 底色 `#4096FF` | `#0958D9` |
| Text | 透明 | 底色 `#F5F5F5` | `#F0F0F0` |
| Link | 主色文字 | 文字 `#4096FF` | `#0958D9` |
| Danger Default/Dashed | 红框红字 | `#FF7875` | `#D9363E` |
| Danger Primary | `#FF4D4F` 实心 | `#FF7875` | `#D9363E` |
| Danger Text/Link | 红字 | 灰底（文字 hover 红） | — |

禁用态统一压到最后一条 `IsEnabled=False` 触发器：`#F5F5F5` 底、`#D9D9D9` 边框、`#BFBFBF` 文字，任何变体与 hover 都不得覆盖。

加载态（`ant:Ant.IsLoading=True`）：隐藏正文层、显示「旋转弧 + 加载中」，两层都带 `Margin={TemplateBinding Padding}`，因此按钮宽度与普通态一致、内容整体居中；旋转弧是模板内的一条 `Path` + `RotateTransform`，由触发器里的 `Storyboard` 每 0.9s 转 360°，退出加载态即 `StopStoryboard`。弧的描边跟随按钮 `Foreground`（主按钮上就是白弧），不用主色，否则在蓝色实心按钮上会看不见。

按钮按 antd 官方文档分类组织（Gallery「通用」页）：按钮类型 / 危险 / 幽灵 / 图标 / 尺寸 / 不可用 / 加载 / 多个按钮组合 / Block / 颜色与变体。其中：

- 图标位置：`ant:Ant.IconPlacement`（Left / Right），模板前后各放一个图标槽，用 `AntIconSlotVisibilityConverter` 按「有图标 + 位置」决定哪个槽显示；
- 幽灵按钮：主色幽灵保持主色描边，其余变体在 `Ghost=True` 时反色为白字白框（悬停再提亮），因为它的使用场景是深色背景；幽灵态每种变体都要单独给 hover / pressed 触发器——虚线幽灵曾因为只写了静止态，鼠标移上去毫无反应，补上「hover 边框+文字纯白、pressed `#B3FFFFFF`」后虚线描边因为跟着 `BorderBrush` 走，会自动一起变亮；
- Block：`ant:Ant.IsBlock=True` 把按钮 `HorizontalAlignment` 置为 `Stretch`，内容仍居中；
- 图标槽与文字的 6px 间距由 `AntIconMarginConverter` 算出：只有图标、没有文字时两侧都收成 0，否则 start 槽留右边距、end 槽留左边距。这一步是圆形图标按钮「图标真正居中」的关键——写死 `Margin` 会让图标整体偏 3px；
- 多个按钮组合：用 `ant:AntSpace Compact="True"`，子元素首尾相接、相邻边框重叠 1px 合成一条，整组只保留首尾两端的圆角（中间直角），退出紧凑即恢复；配合 `Ant.CornerRadius` 由 `AntCornerRadiusConverter` 统一换算，Shape=Round/Circle 仍取 999；
- `color × variant`（预设色 × solid/outlined/dashed/filled/text/link）由 `Controls\ButtonColorPainter.cs` 实现：`Ant.Color` + `Ant.ColorVariant` 两个附加属性，运行时按两维取值算画刷并写入**本地值**（本地值优先级高于 Style 触发器，所以 hover / pressed / disabled 全由它接管）；`Color=Default` 时清掉本地值把外观交还样式。虚线用模板里的一条 `PART_Dash` 矩形（`StrokeDashArray="4 2"`），由 painter 置 `Visible` 并把边框压成 0；`AntButtonGroup` 是 `AntSpace` 的紧凑封装（构造时置 `Compact=True`），组内共用边框因此复用同一套逻辑。

> 模板内不要依赖隐式样式：`ControlTemplate` 里的元素拿不到外部字典的隐式 Style，所以 `AntSpin` 另给了 `x:Key="AntSpinStyle"`，需要时显式 `Style="{DynamicResource AntSpinStyle}"`。

### 5.2 颜色过渡（100ms）

颜色状态由 Style 触发器瞬时求得，但**绘制层走补间**：

- 模板不再直接 `{TemplateBinding Background/BorderBrush/Foreground}`，而是经 `AntBrushTransitionConverter` 转换（`IMultiValueConverter`，第二个输入是控件本身，用来查令牌里的时长与缓动）；
- 每次求值都新建一份非冻结的 `SolidColorBrush` 交给模板，令牌里的冻结画刷本身不动；
- **基准色直接设为目标色**，颜色补间只作用于动画层（`FillBehavior=HoldEnd`）：即使动画被打断、主题字典重解析导致中途回落，最终渲染也一定是目标色 —— 这一点是暗色按钮 bug 的根因修复（见 5.3）；
- 转换器按「控件 × 属性」记住上一次的目标色（`ConditionalWeakTable`，随控件回收），下一次变化从该色补间到新目标，时长 `AntDurationFast`（100ms）、缓动 `AntEaseStandard`；
- **透明端借用另一端色相**：若起点或终点 alpha 为 0，先把它的 RGB 换成另一端的 RGB 再插值。否则 ARGB 会从「透明白」线性插到灰，中途出现一层 `#40FFFFFF` 之类的亮白，观感就是「闪一下」（文本按钮、危险文本按钮的 hover 底色曾是这个问题）；
- 主题切换同样经过补间，暗色/换色不会硬切。

验证方式（`RenderTargetBitmap` 取实际像素）：静止 `#1677FF` → 30ms `#2A83FF` → 70ms `#3E95FF` → 190ms `#4096FF`。

### 5.3 暗色主题按钮回落的坑（已修）

现象：暗色下主要/虚线/文本/链接/危险等**由 Style 触发器**给底色的按钮，渲染成 `#DDDDDD` 系统灰底。

成因链：主题字典整体替换时，WPF 会重新解析隐式样式，控件在极短时间内回落到 Aero2 按钮默认值（`Background=#DDDDDD`、`BorderBrush=#707070`），随后才应用新触发器色。旧实现把这份「默认灰」写进了缓存画刷的 base，动画结束后就停在灰色，等正确色再到达时又因「等值早退」被跳过。

修法：转换器不再复用同一画刷、也不再以「当前值」作为 base —— 每次求值新建画刷且 base=目标色，画刷只承载动画。这样无论时序如何，模板拿到的最终值都等于 DP 上的真实颜色。

同一个时序问题在 `ButtonColorPainter` 上还埋了一个更隐蔽的后果：`ThemeManager.ThemeChanged` 触发时主题字典刚换完、模板**还没重建**，painter 当场把虚线矩形置为 `Visible`，随后模板重建又生成一个新的、默认 `Collapsed` 的 `PART_Dash`，暗色截图上就只剩彩色文字、一条虚线都没有。修法是换主题只打标记（`NeedsRefresh`），由 `LayoutUpdated` 等布局稳定后再重算一遍；求值时若找不到 `PART_Dash` 也补一次标记，等模板建好自然重试。经验：**任何「换主题后要改模板部件」的逻辑都不能同步执行**，必须晚于模板重建。

### 5.4 悬浮按钮族（FloatButton / Group / BackTop）

三者共用一套视觉：40×40 圆（`Shape=Square` 时 8 圆角）、单层 `AntShadow2`、默认白底（暗色 `#1F1F1F`，即 `AntBgElevatedBrush`）、`Variant=Primary` 走 `AntPrimaryBrush` 系。`Description` 非空时按钮自动变成「图标在上、文字在下」的胶囊（宽高都交给内容决定、内边距 12/6、圆角 8；高度若仍锁 40 会把文字压出底边），这一步在控件里用属性回调做，不靠 Style 触发器，避免模板再开一套分支。

`AntFloatButtonGroup` 是 `Panel` 而非模板控件：自己 `Measure/Arrange`（间距 16、内边距 8），并在 `OnRender` 里用 `DrawRoundedRectangle` 画白色容器，省掉「外再套 Border」。组内按钮用 `AntFloatButtonInGroupStyle`（透明底 + 去投影），否则白按钮叠在白容器上会变成一摞灰影。演示里容器和页面卡片同为白色，只能靠阴影区分——和 antd 线上效果一致。

`AntBackTop` 继承 `AntFloatButton`，只需绑定 `Target`（任意 `ScrollViewer`）：订阅 `ScrollChanged`，`VerticalOffset > VisibilityDistance` 时显示；点击用 16ms `DispatcherTimer` + ease-out cubic 在 400ms 内把偏移量收敛到 0（起手快、收尾稳），而不是瞬间跳回。

`ShowProgress` 开启后，按钮外缘叠一圈 `AntScrollProgressRing`：控件在 `ScrollChanged` 里把 `VerticalOffset / ScrollableHeight` 写入 `Progress`，环从 12 点方向顺时针画弧；`Progress >= 0.999` 时直接画整圆。按钮在阈值内隐藏，回到顶部后 `Progress` 归零、环不绘制。环是 `FrameworkElement` 的 `OnRender` 自绘、`IsHitTestVisible=false`，不拦截点击；命名避开已有的圆环 Progress 控件 `AntProgressRing`，模板里始终渲染、由 `Progress` 自身决定是否落笔，避免依赖模板触发器的可见性切换。Gallery 里 BackTop 放在 `ContentScroll` 的兄弟层（不放进滚动内容），固定在窗口右下角并绑定整页滚动，滚动页面时位置不动。

踩过的坑：`Style` 里给 `Effect` 写 `<StaticResource ResourceKey="AntShadow3" />` 会在解析期拿到 `{DependencyProperty.UnsetValue}` 直接崩（`XamlParseException: “{DependencyProperty.UnsetValue}”不是属性“Effect”的有效值`）。`x:Shared=False` 的 `DropShadowEffect` 必须走 `DynamicResource`。同理，模板里用到的转换器（`AntBrushTransition`、`EmptyStringToVisibilityConverter`）要在本字典里**重新声明一份**，`StaticResource` 找不到兄弟字典里的同名键。

### 5.5 图标（Icon）

antd 从 4.0 起不再内置 Icon，图标由 `@ant-design/icons` 以 SVG 提供，API 只有 `rotate`、`spin`、`style`（尺寸/颜色）与 `twoToneColor`。WPF 侧完全对齐：`AntIcon` 用 `Icon` 传 antd 图标名（如 `HomeOutlined`、`StarFilled`、`CheckCircleTwoTone`），渲染生成的 `PathGeometry`；尺寸/颜色走 `FontSize`/`Foreground`，另有 `TwoToneColor`。字体字形（`Glyph`）已移除，没有兼容分支。

- `Rotate` 走外层 `Grid` 的 `RotateTransform`（`RenderTransformOrigin=0.5,0.5`）。**`Angle` 上不能用 `TemplateBinding`**：它只能绑模板根的直接属性，绑 `RotateTransform.Angle` 这种子属性会静默失效（四个角度全渲染成 0°），必须换成 `Binding` + `RelativeSource=TemplatedParent`；
- `IsSpin` 是内层 `Path` 的第二个 `RotateTransform`，由模板触发器里的 `Storyboard` 每 0.9s 转 360°、`RepeatBehavior=Forever`，退出时 `StopStoryboard` 复位；两层旋转分开，静态角度与动画互不覆盖；
- 双色图标由两条 `Path` 叠放（主色层 + 副色层），`TwoToneColor` 只定第一个颜色、副色自动 45% 透明；生成细节见 §5.9。

Gallery 的分组顺序按官方菜单排：Button → Icon → Typography → Divider / Space。图标演示按 antd 官方分类组织：方向性、提示建议性、编辑类、数据类、品牌和标识、网站通用；另有「基本用法（rotate 0/90/180/270 + spin）」「尺寸与颜色」「原生 Outlined / Filled」「双色 TwoTone」四张卡。每个名称都从生成字典里核对过键名，拼错会静默留白，只能靠截图发现。



### 5.6 排版（Typography）

antd 的 Typography 是「一套文本语义 + 若干装饰」，WPF 侧拆成 `AntText` 与 `AntLink` 两个控件：前者承载正文的全部状态，后者继承前者并补链接色与手型光标。

- **标题**：不做独立控件，改为 `AntTitle1`…`AntTitle5` 五个 `TextBlock` 样式（38 / 30 / 24 / 20 / 16），字号行高直接取令牌，避免再引入一层控件；
- **语义色**：`TextType` 枚举（Default / Secondary / Success / Warning / Danger）映射到主文本、次级文本与成功/警告/错误色；`IsDisabled` 再压一层 `AntTextSecondaryBrush` + 透明度；
- **装饰**：`IsStrong` / `IsItalic` / `IsUnderline` / `IsStrikethrough` 落在模板内 `TextHost` 的 `FontWeight`、`FontStyle`、`TextDecorations`；`IsCode` 换成等宽字体配 `AntFillTertiaryBrush` 底与圆角，`IsKeyboard` 用带下边缘的 Border 做出键帽感，`IsMark` 用新增令牌 `AntTypographyMarkBrush`（亮 `#FFE58F` / 暗 `#4A3A00`）铺底；
- **复制**：右侧 20×20 动作按钮只在 `IsCopyable` 时出现；点击写剪贴板，图标临时换成 `CheckOutlined` 1.2 秒后复位。动作按钮不能直接塞字符串——`ContentPresenter` 给字符串自动生成的 `TextBlock` 会吃到全局 `TextBlock` 隐式样式，且现在没有图标字体可用；必须在 `Button.ContentTemplate` 里放 `ant:AntIcon`，内容传图标名；
- **编辑**：`IsEditable` 时出现铅笔按钮，点击把 `TextHost` 与装饰 Border 收起、同格叠加的 `TextBox` 打开；回车提交、Esc 取消、失焦提交，提交后回到文本态。编辑框宽度取控件 `ActualWidth`（下限 120），避免窄文本编辑时输入框过窄；
- **省略**：单行直接用 `TextTrimming=CharacterEllipsis`；多行则由 `MaxRows` + `IsExpandable` 驱动，模板里 `TextHost` 绑定的是只读的 `DisplayText`，`Text` 始终保留全文。`DisplayText` 在布局稳定后用 `FormattedText` 按实际宽度做二分截断，截断时连省略号一起量高，避免「…」被挤到第三行；展开后 `DisplayText` 回到全文，动作按钮隐藏。

这里踩过的坑值得记一笔：给 `TextBlock` 设 `MaxHeight` / `Height` 并不能可靠地把多行文本裁到 N 行——`ArrangeCore` 会按 `DesiredSize` 放大，`ClipToBounds` 也不一定生效；`ScrollViewer` 包一层同样只是把溢出藏起来，行数并没有真的少。最终改成「按宽度截字符串」这一条路，显示层永远只有 N 行文本，展开时再换回全文，行为与 antd 一致且不受布局时序影响。`FormattedText` 的换行估算比 `TextBlock` 略宽松，所以量宽时乘了 0.78 的安全系数，宁可早断一个词，也不让省略号掉到下一行。布局时序上，`OnApplyTemplate` 时 `ActualWidth` 还是 0，截断要等 `Loaded`（且用 `Dispatcher.BeginInvoke` 排到 `Loaded` 优先级之后）与 `SizeChanged` 再算；用 `_displayKey`（宽度|行数|展开态|文本长度|字号）去重，避免 `LayoutUpdated` 高频重算。

### 5.7 分割线与间距（Divider / Space）

`AntDivider` 把三种形态收进一个模板：水平线（中间可带文字）、垂直分割线、虚线。中线用三列 Grid（`*` / `Auto` / `*`），`TextPlacement=Left/Right` 时把两列权重改成 `1* / 9*`；`IsDashed` 不画在 `Rectangle` 上，而是交给自定义 `DashedRule`（`OnRender` 里用 `Pen` + `DashStyle(4,2)` 画像素级虚线），因为把 `Line` 的坐标写成 `(0,0.5)→(1,0.5)` 再 `Stretch=Fill` 会得到退化几何，1px 的 `Rectangle` 加 `StrokeDashArray` 同样会因描边重叠看起来像实线。

这一节踩了四个坑：

1. **`Content` 属性在模板里绑不出来**：`[ContentProperty(nameof(Content))]` 让 XAML 属性赋值正常写进 DP，但模板里 `ContentPresenter.Content="{TemplateBinding Content}"` 始终为空。最终改为独立的 `Text`（string）DP，模板绑 `Text`；`Content` 仍保留给对象内容，但文字场景统一走 `Text`；
2. **`DataTrigger` 判空后再也不恢复**：用 `DataTrigger` 绑 `Text`、值为 `{x:Null}` 去收起空文字占位，结果即使 `Text` 后来有值，`TextHost` 仍然是 `Collapsed`（探针里 `host.Content` 有值而 `Visibility=Collapsed`）。改用 `Trigger Property="Text" Value="{x:Null}"` 直接比较 DP 才正常；空文字时还要把 `Margin=12` 归零，否则无文字的纯分割线中间会留一个 24px 的洞；
3. **`Space.Wrap` 只量不排**：`MeasureOverride` 按行宽换行，但 `ArrangeOverride` 仍把子元素排成一行，视觉上完全不换行。补上第二遍排版：记录当前行 `lineY` 与行高，放不下时 `offset=0`、`lineY += lineHeight + Spacing`；
4. **`Align` 需要先量出整行高度**：`Align=Center/Bottom` 的偏移量必须基于「不换行时的最大子元素高度」，而不是边排边算的行高，否则第一个元素拿到 0、看起来永远贴顶。演示卡片把 48px 与 26px 两个按钮放进 72px 高的底框，三行分别贴顶 / 居中 / 贴底，差异才肉眼可辨。

### 5.8 卡片 hover 的发虚问题

`AntCard.IsHoverable` 最初是在 hover 时把 `AntShadow2`（`BlurRadius=8`）直接挂到卡片根 `Border` 上。WPF 的 `Effect` 不是「只画一层阴影」：它会把整个元素的渲染子树先栅格化成位图、再对位图做模糊，于是卡片里的标题、数字一并被重采样，字体发虚；鼠标在卡片内移动时位图反复重建，视觉上就像在抖。

修法是把阴影拆到独立的一层：模板根改成 `Grid`，底层放一个 `ShadowLayer`（同圆角、同背景、`IsHitTestVisible=False`、默认 `Collapsed`），hover 时只让它 `Visible` 并挂 `Effect`；真正的 `Root` 边框与内容保持无 `Effect`，文字始终按矢量绘制。同样的原则适用于任何「hover 加阴影」的控件：**阴影层与内容层必须分离**。
### 5.9 图标：从系统字体到 846 个 antd 矢量图标

图标最初走「系统字体 + 字形码」（Segoe Fluent Icons / MDL2），零成本、可任意放大，但图形抄不了 antd，每台机器的字体版本、字形码还可能不同。现在整套换成 antd 官方 SVG 生成的 `PathGeometry`，字体方案连同 `Glyph` 属性一起删除，不留兼容分支。

**生成链路**。数据来自 `@ant-design/icons-svg` 4.5.0（MIT）里的 `inline-svg/{outlined,filled,twotone}`；注意包里没有 `svg/` 目录，`inline-svg` 才是真正的 SVG 文件。`tools/GenerateIcons.ps1` 一次生成三个字典：

- `AntIcons.Outlined.xaml`（447 条，329 KB）、`AntIcons.Filled.xaml`（249 条，168 KB）：一个图标可能有多条 `<path>`，全部拼成一条 `Figures`；原文件带 `fill-rule="evenodd"` 时保留 `FillRule=EvenOdd`，否则 `NonZero`。键名规则是文件名 kebab 转 PascalCase 加后缀，`account-book.svg` → `AntIcon.AccountBookOutlined`；
- `AntIcons.TwoTone.xaml`（150 个图标、300 条几何）：双色 SVG 用两种填充色表达层次（`#333` 主色、`#E6E6E6` 副色）。生成器按 `fill` 把 path 分成两组，分别产出 `AntIcon.CheckCircleTwoTone.Primary` 与 `.Secondary`。150 个源文件全部解析成功，各自拆成主/副两层，共 150 个双色图标、300 条几何。

三个字典在 `AntConverters.xaml` 之后 merge，亮暗主题各引一次。生成文件头写明「由脚本生成、不要手改」，换版本重跑脚本即可。合计 846 个图标（447 + 249 + 150），996 条几何。

**控件侧**：`AntIcon.Icon` 收图标名，`ResolveIcon` 按 `AntIcon.{name}` → `AntIcon.{name}.Primary/.Secondary` 的顺序查资源，查不到且名字没有 `Outlined`/`Filled`/`TwoTone` 后缀时再补 `+Outlined`；解析结果写进只读的 `IconGeometry` 与 `SecondaryGeometry`。控件把主/副两层几何取并集，算出一个共用 `MatrixTransform`（`IconRenderTransform`：等比缩放到 `FontSize` 方框并居中），两条 `Path` 在同一个 `Canvas` 里按原始坐标绘制、共用这一个变换，再叠主色层（`PrimaryBrush`）与副色层（`SecondaryBrush`、`IsHitTestVisible=False`）。控制尺寸、旋转与 Spin 动画都由外层方框负责。资源要等进树才查得到，所以 `Loaded` 时重解析一次。

**双色取色**遵循 antd 语义：`TwoToneColor` 只定第一个颜色（不设则跟随 `Foreground`），第二个颜色永远由第一个颜色推导——45% 不透明度，代码里对 `SolidColorBrush` 直接换 alpha，对其他画刷 clone 后改 `Opacity`。这样 `TwoToneColor` 与主题色都能同时生效，又不需要用户传两个颜色。

**踩过的坑**：

1. **`fill-rule` 必须逐文件保留**。`check-circle` 这类镂空图形靠 `evenodd` 挖洞，统一 `NonZero` 会把洞填实；
2. **单色图标的多 path 不能按颜色拆**。Outlined/Filled 的多 path 是同色拼接；只有 TwoTone 才按 `#E6E6E6` 区分副色，直接拿颜色规则处理单色会把图形拆碎；
3. **`transform` 已还原，`filter` 不还原**。`filled/twitch.svg` 把 path 包在 `<g transform="translate(9 9)">` 里并套了一层投影 filter。生成器现在解析 `translate` 并写出 `PathGeometry.Transform` 的 `MatrixTransform`，几何与源文件一致；投影不还原——antd 图标在 WPF 里要保持锐利，给 `Path` 挂 `Effect` 会把整个图形栅格化（同 §5.8 的教训），阴影只能算装饰。注意缩放按主副并集包围盒归一化，`translate` 的偏移会在视觉上被部分抵消（`twitch` 只有 9/1024），但数据层不再丢信息；
4. **启动成本实测：图标字典是延迟的**。同一个 exe 连续 5 次测「进程启动 → 主窗口可见」：保留三个图标字典约 590ms，临时移除三个 merge 后约 577ms，差距约 13ms（首次运行含 JIT 会到 800ms，不计入）。WPF 的 `ResourceDictionary Source` 对资源键延迟实例化，846 条几何并不阻塞首帧，所以不做懒加载或拆包，避免给首次取图标增加生命周期复杂度。参考数据：用 `XamlReader` 直接解析三个源字典约 140ms，但编译成 BAML 后走的是另一条更快路径，不能等同于启动开销；
5. **双色两层不能各自拉伸**。TwoTone 的主色层是全轮廓、副色层是内部细节，两层包围盒天然不同（例如 `smile` 主层 896×896、副层 744×744）。早期模板让两条 `Path` 各自 `Stretch=Uniform`，副色层会被单独放大到整个方框，与主色层错位、比例失真。现在统一由 `IconRenderTransform` 按并集包围盒缩放，两层的相对位置与 antd 源文件一致；
7. **删 `Glyph` 是连锁改动**。`AntButton`/`AntFloatButton`/`AntMenuItem`/`AntBackTop`/Typography 的复制编辑按钮原来都把字形码塞进 string 属性再转 `AntIcon`，删属性后这些入口统一改成传图标名（`SearchOutlined`、`CopyOutlined`…），演示页里所有 `&#xE7xx` 也一并换名，否则会静默变成空白。

截图佐证：`02e/02f/02l` 为亮色分类与原生/双色，`12/17/18` 为暗色同名段落；双色卡里前五个跟随文字色，后三个用 `TwoToneColor` 指定绿/金/红。

### 5.10 浮层与折叠（Dropdown / Popover / Drawer / Collapse）

这一批新增四个单元，把导航、数据展示、反馈三组剩下的常用浮层补齐：

- **Dropdown**：`AntDropdown` 用 `Content` 当触发器，`ItemsSource` 直接喂给 `Popup` 里的 `AntMenu`，复用菜单项模板与选中态；`Popup.StaysOpen=False`，选中项、点外部、`Popup.Closed` 三处都把 `IsOpen` 收回 false，避免“浮层关了但状态还是开”的下一次点击失效。
- **Popover**：`AntPopover` 把触发内容和 `PopoverContent` 分开，标题为空时自动收起标题行；浮层同样 `StaysOpen=False` + 独立阴影层。`Placement` 是自定义 `AntPopoverPlacement` 12 值（Top/TopLeft/TopRight、Left/LeftTop/LeftBottom、Right/RightTop/RightBottom、Bottom/BottomLeft/BottomRight），`Popup` 走 `PlacementMode.Custom`，由回调按弹层实时尺寸算左上角坐标，角向才真正与触发器边缘对齐；上下边与目标的间距取 14，关闭 `PopupAnimation`（不使用 Fade，避免动画中间帧只剩文字、底色看似消失），`LeftTop / Left` 把气泡放在按钮左侧、垂直居中于按钮，箭头贴住气泡右缘并落在按钮左侧的垂直中点，`Right` 与 `RightTop / RightBottom` 都在按钮右侧并垂直居中；所有方向的气泡都与按钮保持间距、不会盖住按钮，气泡与箭头首尾相接、不重叠也不留缝。默认 `Trigger=Hover`（与 antd 一致），悬停展开后用 200ms 轮询鼠标位置，仍在触发器或气泡内就不关，离开才收起，避免 Popup 抢鼠标造成的开合抖动。`Trigger=Manual` 时不挂任何自动事件，完全由 `IsOpen` 控制，Gallery 的「悬停点击弹出窗口」据此在一个控件里切换 Hover / Click 两张卡片；同时监听宿主窗口的 `PreviewMouseDown` 与 `Deactivated`，点击按钮 / 气泡以外的任何位置或窗口失焦都会收起。Popup 打开时会抢走鼠标并触发按钮的 `MouseLeave`，因此不能在该事件里立即关闭，而是启动 160ms 轮询，用 `IsPointerOverTriggerOrBubble` 检查指针仍停在按钮或气泡内就保持打开，离开后才收起。Gallery 的「贴边偏移」示例另用视口内 Canvas 模拟浮层，跟随内部 `ScrollViewer` 实时重排：上方空间不足时翻到下方并翻转箭头，水平方向按视口边缘收敛，触发源滚出视口后随视口一起裁掉。窗框尺寸 520×340，内容画布固定 1200×800，右侧与底部各放一条自绘深色 `ScrollBar`（12px 轨道、`#5C5C5C` 圆角滑块），与 `ScrollViewer` 的偏移双向同步，初始化时把横纵偏移都置于内容中点，方便向四个方向滚动观察贴边。Gallery 还加了「平滑移动」示例：4 个主色按钮共用一张 Canvas 气泡，鼠标进入任一按钮时按目标位置重算落点，直接对 `Canvas.Left/Top` 做 360ms SineEase EaseInOut 平移，起点取气泡当前真实位置，全程保持不透明，气泡不关闭重开、也不在中途变淡；上方空间不足时自动放到按钮上方，离开面板 120ms 后淡出。另有「多彩」示例：8 个按钮通过 `Color` 分别指定洋红、红、火山、橙、绿、青、蓝、紫底色，统一白字并关掉箭头，直接复用模板里的 `PART_Bubble.Background`。
- **Collapse**：`AntCollapse` 是 `ItemsControl`，`AntCollapsePanel` 是 `HeaderedContentControl`。`Accordion=True` 时面板展开回调通知父级，把同级其他面板收起；标题箭头没有用命名 `RotateTransform` 做触发器（`Trigger.TargetName` 找不到 Freezable），改成 `RightOutlined` / `DownOutlined` 两个图标切可见性。
- **Popconfirm**：`AntPopconfirm` 复用同一套 `Popup` + 阴影层结构，标题、描述、确定/取消文案都是依赖属性，`Confirmed` / `Canceled` 事件供业务接入；确定和取消都先关浮层再抛事件，避免事件里再次改 `IsOpen` 时状态打架。
- **Drawer**：`AntDrawer` 的遮罩与面板都在控件模板的可视树里，`IsOpen` 控制整体 `Visibility`，`Placement` 切左右对齐，`DrawerWidth` 定宽；阴影单独一层 Border 承载 `Effect`，正文不会被栅格化。

**踩过的坑**：

1. **Popup 内容会继承触发器的 `Foreground`**。Popover 触发器常用主色，若把 `Foreground` 设在 `AntPopover` 上，`PopoverContent` 里的 `TextBlock` 会跟着变蓝。现在在内容 `ContentPresenter` 与 `StackPanel` 上显式设置 `TextElement.Foreground="{DynamicResource AntTextBrush}"`，标题仍用 heading 色，触发器颜色只影响触发器。
2. **Popup 是独立 HWND，`RenderTargetBitmap` 抓不到**。`--shots` 能截到 Drawer（在窗口可视树内），但 Dropdown / Popover 展开态只能用探针把 `Popup.Child` 单独渲染验证；本次探针 `probe10` 输出 `dropdown open=True menuItems=3`、`popover open=True childWidth=206`、`popconfirm open=True childWidth=248`（点确定后 `open=False`），并落了 `dropdown.png` / `popover.png`。
3. **面板的展开态要双向**。`AntCollapsePanel.IsExpanded` 设了 `BindsTwoWayByDefault`，标题 `ToggleButton.IsChecked` 绑回该属性；只在 code-behind 改 `IsChecked` 不会更新面板内容。

计数：81 个可运行单元（✔ 77 + 基础设施 4）。截图新增 `03a-navigation-anchor.png`（横向锚点）、`03b-navigation-bottom.png`（Anchor / Menu / Dropdown）、`04b-data-entry-upload.png`（上传）、`04c-data-entry-transfer.png`（穿梭框 / 颜色选择）、`04d-color-picker-panel.png`（颜色面板本体）、`04e-date-picker-week.png`（按周日期面板）、`04f-color-picker-presets.png`（仅色板模式）、`04g-date-picker-section.png`（日期选择章节）、`04h-date-range-picker.png`（日期区间面板）、`04i-date-range-week.png`（周区间）、`04j-date-range-month.png`（月区间）、`04k-date-range-year.png`（年区间）、`04l-date-time-picker.png`（日期 + 时间）、`04m-date-time-range.png`（日期区间 + 时间）、`04n-date-time-minute.png`（时:分两列时间）、`04o-date-picker-variants.png`（尺寸 / 状态 / 外观形态组）、`04p-cascader-section.png`（级联形态组）、`04q-cascader-panel.png`（级联三列面板）、`04r-form-input.png`（表单 / 输入框）、`04s-inputnumber-mentions.png`（数字输入 / 提及）、`04t-radio-rate.png`（单选 / 评分）、`04u-select-slider-switch.png`（选择器 / 滑动条 / 开关）、`04v-timepicker.png`（时间选择）、`04w-color-picker-trigger.png`（颜色触发器形态）、`04x-color-picker-gradient.png`（渐变面板）、`04y-transfer-advanced.png`（穿梭框高级用法 / footer）、`04z-tree-select.png`（树选择形态组）、`04z1-tree-select-panel.png`（树选择勾选面板）、`05c-carousel.png`（轮播）、`05d-data-display-calendar.png`（日历）、`05e-data-display-image.png`（图片）、`05f-data-display-listy.png`（虚拟列表）、`05g-data-display-tooltip.png`（文字提示）、`06b-drawer-light.png`（抽屉打开态）、`06c-feedback-bottom.png`（水印）、`07-other.png`（固钉）与 `02f-layout-window.png`（布局页内的主窗体），共 74 张（含 `08-gauge.png` 仪表页）。
### 5.11 轮播与水印（Carousel / Watermark）

- **Carousel**：`AntCarousel` 只维护 `SelectedIndex` 与只读 `CurrentItem`，模板里一个 `ContentPresenter` 负责当前项，箭头和指示点切索引；`AutoPlay` 用 `DispatcherTimer`，鼠标进入暂停、离开恢复，避免用户看内容时被切走。项目对象走 `ItemTemplate`，视觉对象可以直接作为 `Items`。
- **Watermark**：`AntWatermark` 是包内容的 `ContentControl`，上层 `Border` 用 `DrawingBrush` 平铺文字几何，`WatermarkText / FontSize / Opacity / Rotate / Gap` 都是依赖属性，字号、字体、前景色变化时重算；水印层 `IsHitTestVisible=False`，不挡下方交互。

**踩过的坑**：

1. **指示点颜色要看底色**。最初选中点用 `AntPrimaryBrush`，主色轮播页上蓝点落在蓝底上直接“消失”；antd 的做法是白点 + 透明度区分，最终改成白色 `0.4 → 1.0`，深色图片和品牌色底都能看清。
2. **水印旋转要连包围盒一起算**。只给 `Geometry.Transform` 加旋转，平铺瓦片仍按未旋转宽高裁剪，文字边角会被切断；现在先算旋转后的外接宽高，再把瓦片中心和文字中心对齐。
3. **`WatermarkText` 为空要直接清空画刷**，否则改文案到空字符串时旧水印仍留在层上。

截图：`05c-carousel.png`、`06c-feedback-bottom.png`；探针 `probe10` 验证 `carousel next selected=1 current=第二页`，水印与轮播的绘制路径正常。
### 5.12 上传与时间选择（Upload / TimePicker）

- **Upload**：`AntUpload` 把“选文件”和“传文件”解耦，只负责把路径变成 `AntUploadFile` 放进 `Files`；点击走 `OpenFileDialog`，拖拽走 `OnDragOver / OnDrop`，两者都受 `Multiple` 约束。模板用 `Rectangle` 的 `StrokeDashArray` 画虚线框，hover / 拖入时换主色，文件行通过 `RemoveFileCommand` 逐项移除。
- **TimePicker**：`AntTimePicker` 继承 `ComboBox`，按 `MinuteStep` 生成 00:00–23:59 的字符串选项，`SelectedTime` 与选中项双向同步；默认样式 `BasedOn="{StaticResource AntComboBoxStyle}"`，直接复用 Select 的下拉层、键盘与焦点语义。

**踩过的坑**：

1. **子类不会自动继承基类的隐式样式**。`AntTimePicker` 必须显式写 `TargetType="ant:AntTimePicker"` 的样式并 `BasedOn` 到 `AntComboBoxStyle`，只靠 `TargetType="ComboBox"` 的隐式样式不会命中。
2. **`TimeSpan.ToString("HH:mm")` 不认 `HH`**。时间格式化统一先 `DateTime.Today.Add(time).ToString(Format)`，格式非法时回退 `HH:mm`，避免抛 `FormatException`。
3. **DataTemplate 里的命令不能绑 `DataContext`**。移除按钮在 `AntUpload` 模板内，`DataContext` 仍是页面的，必须 `Binding RemoveFileCommand, RelativeSource=AncestorType=ant:AntUpload` 直接找控件属性。
4. **回调里重建选项要防重入**。`SelectedTime` 变化会重建 `ItemsSource`，重建过程用 `_syncing` 挡住 `SelectionChanged` 回写，否则会自己触发自己。

截图：`04b-data-entry-upload.png`；TimePicker 已是独立章节，页面中段与 `04o` 上半部分都能看到它的触发器。

### 5.13 日期选择（DatePicker）

- **DatePicker**：`AntDatePicker` 没包 WPF 原生 `DatePicker`，而是自定义 `Control` + 自绘触发区和月历 `Popup`：`SelectedDate`（`DateTime?`）双向，`Format` 为空时按粒度自动格式化，`MinDate / MaxDate` 限制可选范围。
- **五种粒度各自一套面板**：`Picker`（`AntDatePickerType`：`Date / Week / Month / Quarter / Year`）只决定渲染哪一套内容，面板里不提供“日期/周/月份…”的切换标签，粒度由属性写死，避免同一个面板里混着两种粒度。日期、月份、季度、年份复用 `PART_Days` `UniformGrid` 但各自生成自己的格子与列数（7 / 3 / 2 / 3），日期按当月真正跨到的周数生成 `RadioButton`（7 列、周一起始，一般 5 行、必要时 6 行，不硬凑空行），周换用另一块 `PART_Week` `Grid`：8 列（首列周号 + 周一至周日）、6 行，每行先铺一个跨 8 列的 `Border` 当整行底，再叠不可命中的日期文本，点行即选该周，悬浮换 `FillSecondary`、选中整行填主色且文字转白；`PART_Days` 与 `PART_Week` 按粒度互斥显示，周视图面板宽度放宽到 344，月份 / 季度 / 年份是 3×4 或 2×2 的格子（共用 `AntCalendarDayStyle`，默认无描边，只有 hover 浅底与选中实心）；`PART_WeekHead`（一二三四五六日）只在日期粒度显示；当天日期用主色描 1px 圆角边（`AntCalendarDayStyle` 的 `Cell` 绑定 `BorderBrush/BorderThickness`），选中态仍是实心主色，两者不冲突。翻页步长随粒度变化：日期与周 ±1 个月、月份与季度 ±1 年、年份 ±12 年。
- **表头与尺寸按粒度定**：`«` `»` 管整年跳转（日期/周前后一年），`‹` `›` 按粒度走一个月或一年、年份视图走 12 年；面板宽度也随粒度：日期 300、周 344、月份 292、季度 264、年份 292。
- **选中值归一**：周取该周周一、月份取 1 日、季度取首月 1 日、年份取 1 月 1 日，再由 `UpdateText` 按 `yyyy-W周` / `yyyy-MM` / `yyyy-Qn` / `yyyy` 显示；周序号按 ISO 8601（周一起始、以周四所在年为准），改 `Picker` 后同一 `SelectedDate` 按新粒度重新显示。
- **交互状态**：选中日期写回 `SelectedDate` 并关闭浮层，`IsOpen` 双向；触发器边框在 hover / 打开时切主色，与 Select、TimePicker 保持同一套输入态。
- **踩过的坑**：XAML 改动后若增量构建判定“无需重编”，Gallery 仍跑旧 exe，页面上新控件会整块消失。日期控件第一次“不显示”就是这个原因，`--no-incremental` 全量构建后即恢复；探针同时确认控件固有高度为 32px（`DesiredSize`），此前看到的 302px 只是探针父容器 `Stretch` 拉的 `ActualHeight`，不是模板测量错误。

- **带时间**：两个控件都有 `ShowTime`，只在 `Picker="Date"` 生效。模板在日期右侧多一列 `PART_TimeHost`（`AntTimeSpinner` 在代码里铺三个 `ListBox`：24 / 60 / 60 项，`AntTimeItemStyle` 主色选中、`AntTimeListStyle` 隐藏滚动条，顶部一行 `HH:mm:ss` 预览），底部 `PART_Footer` 放「确定」。单值用 `_pending` 存待确认的日期 + 时间，点日期与滚时间列都只改 `_pending` 和重绘，点确定才写回 `SelectedDate`。区间是**左右各一组时间列**：`PART_TimePanelLeft` 紧贴左月历、`PART_TimePanelRight` 紧贴右月历，两个 `AntTimeSpinner` 分别独立改 `StartDate` / `EndDate` 的时分秒——先点开始日期（带上左侧时间），再点结束日期（带上右侧时间），两段时间互不影响，点确定只收起面板。区间内容 Grid 的列是 `* / Auto / 24 / * / Auto`，中间 24px 列里居中放一条 1px 竖向分割线（`AntBorderSecondaryBrush`），外层再包一层 `*` 列，保证时间列不会因 Auto 测量而压到月历上；时间列每列 40 宽（三列 140、两列 100），面板宽度单值 440、区间 880。默认格式 `yyyy-MM-dd HH:mm:ss` 与 `yyyy/MM/dd HH:mm:ss`。\n\n- **区间选择 `AntDateRangePicker`**：与单值控件分属两个类（`DateControls.cs`），同样支持 `Picker` 五粒度——`Date`/`Week` 是双月日格、`Month` 双年 12 格、`Quarter` 双年 4 格、`Year` 双屏各 12 年；选中值先按粒度归一（周一 / 1 日 / 季首 / 年初）再参与比较，所以周区间会整周填色。，触发器里并排放开始 / 结束文本、`→`、`×` 与日历图标；左右两块月历各有一个游标：打开时左块对齐 `StartDate` 所在月、右块对齐 `EndDate` 所在月（无结束值则顺延一个月），跨年区间不会再退化成「开始月 + 1」；翻页由 `PART_PrevYear / PART_Prev / PART_Next / PART_NextYear` 同时平移两个游标（`«»` 一年、`‹›` 一月）。格子不是 `RadioButton` 而是手绘 `Border + TextBlock`（`DayCell` 记录日期、所在月、是否高亮），因为区间需要"中间段浅色、两端主色"三段状态：`StartDate` / `EndDate` 都有值时两端填主色白字、区间内填 `AntPrimaryBgBrush`；只定了起点时用 `_hover` 日期即时推演终点做预览，中间段换成主题色 `AntPrimarySoftBrush`（暗色 #1C3158 / 亮色 #E6F4FF）并去掉左右外边距连成整条色带、首尾两天才是圆角实心；两块月历之间不再靠空隙分隔：24px 的中间列里居中一条 1px 竖线，日期粒度面板总宽 600（月 / 季 / 年 540），时间模式再各加一组 140 宽的时间列；`_pickingStart` 标记"这一下是定起点还是定终点"，第二次点击若早于起点则两端交换并关闭浮层。`MinDate` / `MaxDate` 禁用的格子只降透明度、不挂鼠标事件。

截图：`04-data-entry.png` 首屏是 AutoComplete 章节，右侧锚点按字母序列出全部 18 个单组件章节；「DatePicker 日期选择」是独立章节，锚点里在 `ColorPicker 颜色选择` 之后有独立条目；五种粒度并排的完整区块见 `04g-date-picker-section.png`（`2026-12-03`、`2026-49周`、`2026-12`、`2026-Q4`、`2026`），区间面板见 `04h-date-range-picker.png`（左右两块各 5 行）；浮层不在窗口视觉树里，整页截图取不到，按周面板单独渲染为 `04e-date-picker-week.png`。

演示页结构：锚点条目由页面里 20px SemiBold 的章节标题自动生成（`MainWindow.xaml.cs` 的 `CollectHeadings` 过滤字重与字号、再按实际 Y 排），所以 DatePicker 不再是 Input 区块里的一行，而是和 AutoComplete、Form 平级的独立章节，右侧锚点自然多出「DatePicker 日期选择」一项，点击即可直接跳到该区块。

「数据录入」页拆成 18 个单组件章节，与 antd 官方侧栏一一对应、同为字母序：AutoComplete → Cascader → Checkbox → ColorPicker → DatePicker → Form → Input → InputNumber → Mentions → Radio → Rate → Select → Slider → Switch → TimePicker → Transfer → TreeSelect → Upload。锚点在生成时就按 Y 排序，所以版面顺序改完，右侧锚点顺序自动跟着变，不需要单独维护一份锚点列表；DatePicker 内部的「尺寸 / 状态 / 外观 / 秒级精度」降为 13px 小标题，不再进锚点，保证侧栏正好是扁平的 18 条。

### 5.14 级联选择（Cascader）

- **Cascader**：`AntCascader` 用 `AntCascaderOption` 表达层级（`Label / Value / Children / IsEnabled`），`ItemsSource` 接根节点集合；`SelectedValue` 双向，`SelectedPathText` 只读输出“浙江 / 杭州 / 西湖区”完整路径，`HasValue` 只读供模板判断是否露出清除按钮。展开时按当前路径逐级生成列，点击父级会截断后续列并展示其子项，点击叶子回填并关闭；末级没有子项就不再补一列空面板。
- **浮层与搜索**：`Popup` 内横向 `StackPanel` 承载多列，选中路径整行用主色浅底；列宽由 `ColumnWidth` 控制（默认 156），超出 `PopupMaxHeight`（默认 300）由 `ScrollViewer` 承接。`ShowSearch` 在面板顶部插一条搜索框，输入后把多列视图整体换成扁平结果列表——遍历整棵树、把命中节点所在的整条路径列出来（`ChangeOnSelect` 为真时父级也可命中），最多 60 条，无结果给“无匹配数据”；清空输入回到多列视图。
- **可配项**：`ExpandTrigger`（`Click / Hover`，Hover 时鼠标移入父级即展开，叶子仍靠点击）、`ChangeOnSelect`（点父级也写值，面板不关，继续下钻）、`DisplayMode`（`Full` 完整路径 / `Leaf` 只显示末级）、`AllowClear`（有值时露出 ×，点 × 清空且不展开）、`Size`（24 / 32 / 40，字号 12 / 14 / 16）、`Status`（只染 1px 描边）、`Variant`（`Outlined / Filled / Borderless`）、`Separator`、`Placement`。模板触发器顺序：悬停 → 展开 → Size → Variant → Status，保证状态色最后落地。
- **踩过的坑**：点击同列兄弟项时不能直接 `Add` 到路径尾部，否则路径会残留上一个叶子；现在先找父节点，把路径截断到父级再追加，保证 `SelectedPathText` 与真实层级一致。清除按钮 `PART_Clear` 原先会被触发区的 `PreviewMouseLeftButtonUp` 一起吃掉，`OnTriggerClick` 里用 `IsInside` 判断并放行。

截图：`04-data-entry.png` 首屏 Cascader 章节（首屏只到 AutoComplete）；形态组整页见 `04p-cascader-section.png`，多级面板本体见 `04q-cascader-panel.png`（三列、末级主色浅底）。

### 5.15 表单与输入（Form / Input / InputNumber / Mentions / Radio / Rate / Select / Slider / Switch / TimePicker / TreeSelect）

- **Form 的布局属性下发**：`AntForm` 是 `ItemsControl`，`LabelPlacement` / `LabelWidth` 不再只挂在自己身上——`PrepareContainerForItemOverride` 里把两者写给每个 `AntFormItem`，属性变化时遍历 `ItemContainerGenerator` 重刷一遍。所以「一组上标签 + 一组左标签」只要写两个 `AntForm`，子项不必逐个重复。`AntFormItem` 的 `LabelWidth` 默认值从 `NaN` 改成 `96`，模板里 `LabelHost.MinWidth` 直接 `TemplateBinding` 它，`Left` 触发器不再硬编码 96。
- **Input 的状态面**：`TextBox` 的模板触发器只认附加属性 `ant:Ant.Status`，现在补齐 `Error`（红）/ `Warning`（橙）/ `Success`（绿）三档描边；`AcceptsReturn` 为真时自动切成 `Padding=11,8`、`VerticalContentAlignment=Top`、`MinHeight=80`，不必给多行框单独写样式。
- **演示页粒度**：每个章节都按「交互形态组 + 统一属性组 + 代码示例」三层组织。形态组铺 4–8 个实例（如 InputNumber 的范围 / 小数步长 / 千分位 / 边界 / 禁用，Select 的基础 / 空态 / 禁用 / 可编辑 / 长列表，TimePicker 的三种分钟步进 / 只到分 / 禁用），代码块左侧缩进用 `Margin` 表现（`TextBlock.Text` 会吞掉行首空格），单独一行的 `{` 必须写成 `{}{`，否则被当成标记扩展。
- **Slider 的两个 RepeatButton 必须挂命令**：模板里填充段 / 剩余段是两个 `RepeatButton`，颜色写在内层 `Border` 上。如果 `RepeatButton.Command` 留空（BAML 转 XAML 时 `{x:Static Slider.DecreaseLarge}` 这类静态引用会被序列化成一个空的 `RoutedCommand` 对象），按钮的 `CanExecute` 恒为 false，按钮被自动置为 `IsEnabled=False`，恰好命中禁用触发器——正常状态下轨道整条变成 `AntBorderBrush` / `AntFillSecondaryBrush` 的灰白，滑块却还是蓝色，看起来像“底色错了”。正确写法是 `Command="{x:Static Slider.DecreaseLarge}"` / `Slider.IncreaseLarge`，命令行冒泡到 `Slider` 处理，轨道点击取值也一并恢复。
- **禁用态的视觉**：`Slider` 的轨道条与滑块圆点都在自己的模板里挂了 `IsEnabled=False` 触发器（填充段转 `AntBorderBrush`、剩余段转 `AntFillSecondaryBrush`、圆点转 `AntBorderBrush` 并去掉阴影），因为颜色写在内层 `RepeatButton` / `Thumb` 的模板里，外层触发器够不着；`AntInputNumber` 则是根 `Border` 换 `AntFillSecondaryBrush` + 次级描边、数字转 `AntTextDisabledBrush`、步进按钮透明度 0.4。
- **下拉一律按项滚动**：`ComboBox` 的浮层是 `ScrollViewer + ItemsPresenter`，默认 `CanContentScroll=False` 会走像素滚动，打开时 `ScrollIntoView` 把选中项滚到半格位置——第一项被切掉半行，鼠标移上去底色铺满整块时又像“跳了一下”。改为 `CanContentScroll=True`（虚化面板按项滚动）后，滚动偏移只能落在整项边界，首项永远完整；浮层 `MaxHeight` 改成 `TemplateBinding MaxDropDownHeight`，样式里统一 264、`AntTimePicker` 自己写 240 也能生效。`AutoComplete`、`Mentions` 的候选列表同样补了 `CanContentScroll=True`，全局 `ListBox` 模板也加了这条 Setter。
- **代码块复用样式**：外层 `Border`（`AntFillQuaternaryBrush` + `CornerRadius=6` + `Padding=12,10`）+ 每行一个 `TextBlock`（`AntTextSecondary`、`TextWrapping=Wrap`），注释行与代码行之间靠 `Margin="0,6,0,0"` 分段。

截图：`04r-form-input.png`（表单三种标签布局 + 四种校验态、输入框三档状态与只读 / 限长 / 前缀组合）、`04s-inputnumber-mentions.png`、`04t-radio-rate.png`、`04u-select-slider-switch.png`、`04v-timepicker.png`。

### 5.16 穿梭框与颜色选择（Transfer / ColorPicker）

- **Transfer**：`AntTransfer` 内部维护源/目标两个 `ObservableCollection<AntTransferItem>`，按 `TargetKeys` 拆分；勾选条目后点箭头批量移动，移动后同步 `TargetKeys`，外部修改 `TargetKeys` 也会重建两侧列表。模板按 antd 结构分成五段：表头（三态全选 + 标题 + 计数，`headerHeight=40`）、搜索条（`ShowSearch`）、列表区（`ListHeight`，行高 32，`AntTransferListItemStyle` 覆盖全局 ListBoxItem 的 12,10 内边距）、空态、分页条（`Pagination`）。单栏 `ListWidth` 只管宽度，高度由列表区承担，所以开搜索或分页时卡片会长高而不是压缩列表。搜索走 `FilterOption`（缺省按 `Title` 包含匹配，忽略大小写），过滤后页码归零；全选只作用于当前页，三态值与 `IsChecked` 双向同步；行点击除 `CheckBox` / `Button` 内部命中外都算勾选。`OneWay` 隐藏左移按钮，`Status` 换描边色（`AntErrorBrush` / `AntWarningBrush`），`IsEnabled=False` 整框 0.4 透明度置灰。`ToTargetText` / `ToSourceText` 非空时隐藏箭头图标、按文字宽度撑开按钮，且两个按钮取两者文字宽度的较大值同宽（否则 `to right` 比 `to left` 宽，上下两颗钮左右边缘对不齐），在操作列里水平居中；两者都为空时回到 32×32 方钮。`FooterTemplate` 在每栏列表下方挂一个 `ContentControl`（`PART_SourceFooter` / `PART_TargetFooter`，Dock=Bottom，排在分页条之后），模板为空时 `Collapsed`；渲染时把 `AntTransferFooterContext`（`Direction` / `Transfer` / `Items` / `SelectedKeys` / `IsLeft`）作为 DataContext，左右各展开一次，对应 antd `footer(props, { direction })`，`Items` / `SelectedKeys` 随勾选与穿梭实时刷新。三个分侧回调走同一套两侧定位：`SelectChanged`（`SourceSelectedKeys` / `TargetSelectedKeys`）、`SearchChanged`（`Direction` / `Value`）、`ScrollChanged`（`Direction` / `VerticalOffset`，由 `HookScroll` 在两侧 `ListBox` 上挂 `ScrollViewer.ScrollChangedEvent` 冒泡取得）。`DefaultSearchText` 在模板套用与数据重建时灌进两侧搜索框，等价 `showSearch.defaultValue`。
- **ColorPicker 的三种取色方式**：`Mode`（`AntColorPickerMode`：`Picker / Presets / Both`，默认 `Both`）只切可见性——面板里拆成 `PART_PickerSection`（饱和度/明度 + 色相 + 透明度 + HEX）与 `PART_PresetsSection`（标题 + 色板）两段，改 `Mode` 时分别 `Collapsed`，只留色板时把 `PART_Panel` 宽度从 304 收到 224，避免大片空白；`SelectedColor` 在三种模式下语义一致，不需要换控件。
- **ColorPicker 的触发器形态**：`Size`（`AntSize`）通过模板触发器同时改 `PART_Trigger.Height`（24 / 32 / 40）、`PART_Swatch` 尺寸（14 / 18 / 22）与 `PART_Hex.FontSize`（12 / 14 / 16），不新增模板；`ShowText` 默认 False，触发器只留色块：`PART_Trigger` 收成 32 方框（1px 边框 + 3px 内边距，Small 24/2px、Large 40/4px，用 `Size × TextHidden` 的 MultiTrigger 覆盖），里面 `PART_Swatch` 是 24 的圆角色块（Small 18 / Large 30），`PART_Hex` 与 `PART_Chevron` 折叠；形态判断走只读依赖属性 `TextHidden`（= `!ShowText && string.IsNullOrEmpty(Text)`），即 `Text` 非空时仍按文字形态渲染；`Text` 非空时顶掉生成的颜色值，生成逻辑在 `FormatValue()`，按 `Format`（`Hex / Rgb / Hsb`）产出 `#1677FF` / `rgb(22, 119, 255)` / `hsv(215, 91%, 100%)`，面板左侧标签同步改成 HEX / RGB / HSB；`AllowAlpha=False` 折叠包住透明度条的 `PART_AlphaRow`，取色始终取 `A=255`。
- **ColorPicker 的渐变**：`IsGradient=True` 时触发器色块换成 90° 的两色 `LinearGradientBrush`，面板顶部插入 `PART_GradientRow`（预览条 + 起止两个 24×24 色块）。`_editGradientStart` 记录当前在编辑哪一端，点色块切换；`ApplyHsv()` 与 HEX 输入都按这个标记决定写 `SelectedColor`（起点）还是 `GradientColor`（终点），切到另一端时先 `UpdateFromEditingColor()` 把 HSV 反解回来，所以面板控件始终显示被编辑的那一端。
- **ColorPicker 的面板**：`AntColorPicker` 用色块 + 颜色值文本作触发区，`Popup` 内是 antd 式的完整面板：饱和度/明度方块（色相纯色底 + 白色横向渐变 + 黑色纵向渐变三层叠加）、色相条、透明度条（棋盘格底 + 透明到实色的渐变）、HEX 输入框与 54 色预设色板。内部状态是 HSV + alpha，拖动只改 HSV 再转 RGB 写入 `SelectedColor`，避免 RGB 取整让滑块抖动；外部改 `SelectedColor` 时反解 HSV 回写面板。三根滑条的滑块位置由 `Canvas.Left/Top` 下发，浮层首次布局前 Canvas 宽高为 0，因此三块 Canvas 都挂了 `SizeChanged` 重摆一次滑块。色板按蓝/青/绿/金/橙/红/紫/极客蓝/灰九组色阶排成 6 列，当前色以主色描边标出；色板按钮用独立模板，避免继承普通 Button 的内边距。
- **踩过的坑**：模板里不能对 `AntButtonStyle` 用 `StaticResource`，主题字典按需合并时会在模板加载阶段抛“找不到资源”；穿梭框箭头改为 `DynamicResource`。`TargetKeys` 重建时用 `_syncing` 防止 `CollectionChanged` 递归。

截图：`04c-data-entry-transfer.png`，基本用法（20 条、右侧预置 10 条）、带搜索框、高级用法（250 宽 / 240 高 + `to right` / `to left` 文案 + footer 里的「重新加载」）、分侧回调、隐藏全选等多组，颜色选择器显示 `#52C41A`。穿梭箭头统一为 `RightOutlined` / `LeftOutlined` 图标，不再使用 `›` / `‹` 字符（分页条的两个小按钮仍用 `‹` / `›`），避免字形重心与线宽不一致。面板本体在 `Popup` 里，整页截图取不到，所以在截图模式里单独渲染为 `04d-color-picker-panel.png`。

### 5.17 布局（Flex / Grid / Layout / Splitter / Masonry）

- **Flex**：`AntFlexPanel` 是自定义 `Panel`，把 CSS Flexbox 的两趟布局映射到 `MeasureOverride / ArrangeOverride`。容器属性 `Direction / Justify / Align / Wrap / Gap`，子项属性用附加属性 `AntFlex.Grow / Shrink / Basis / AlignSelf`。测量阶段先按子项 `flex-basis`（未设时取 DesiredSize 主轴尺寸）与 `Gap` 切行；排布阶段先算每行剩余空间，按 `flex-grow` 比例分配，不够时按 `flex-shrink × basis` 收缩，再按 `justify-content` 计算行内起始偏移与额外间距；交叉轴按 `align-items` 或 `align-self` 做 Start / Center / End / Stretch。
- **Layout**：`AntLayout` 用附加属性 `Dock`（Top / Bottom / Left / Right / Fill）组织 Header、Footer、Sider 与 Content；测量时按顺序扣减可用宽高，排布时 Fill 吃掉最后剩余矩形，窗口缩放只需要重排 Content。
- **Grid / Splitter / Masonry**：24 栅格直接用 WPF 原生 `Grid` + `ColumnSpan` 表达跨列；分割面板由自定义 `AntSplitter`（`Panel`）自绘分隔条实现，按 `Orientation` 支持左右/上下分割，`Locked` 或 `IsResizable=False` 时画虚线锁定，`AntSplitterPanel` 提供 `Size/MinSize/MaxSize/Collapsible`；`AntMasonry` 是自定义 `Panel`，测量阶段把每个子项放进当前最矮的列并累计列高，排布阶段按相同策略写入 `Rect`，因此高度不齐的卡片会真正按列瀑布流排列，而不是按行换行。
- **踩过的坑**：`Align=Stretch` 不能只拉伸子元素矩形，列方向的行交叉轴尺寸也必须取容器宽度，否则无 `Width` 的子元素测得 0 宽、整块不可见。

截图：`02a-layout.png`（Flex 与 24 栅格首屏）、`02b-layout-layout.png`（Header / Sider / Content / Footer）、`02c-layout-bottom.png`（Splitter 受控模式与 Masonry）、`02f-layout-splitter.png`（Splitter 专题：左右 / 上下 / 锁定 / 受控模式同屏）、`02d-layout-responsive.png` 与 `02e-layout-responsive-narrow.png`（720px / 360px 两种窗口宽度下的换行对比）。
### 5.18 补全组件（AutoComplete / TreeSelect / Mentions / Anchor / Affix / QRCode / Tour）

- **AutoComplete**：`AntAutoComplete` 继承 `Control`，模板由 `PART_Input`（内嵌 `AntInnerTextBox`）、`PART_Placeholder`、`PART_Popup` 与 `PART_List`（`ListBox`）组成，不再借用 `ComboBox` 的可编辑模式。输入变化即时按 `FilterMode`（前缀 / 包含，忽略大小写）+ `MinimumPrefixLength` 过滤 `Options`，结果截断到 `MaxSuggestions` 条；浮层宽度绑定控件 `ActualWidth`，最高 264px 内部滚动。`Down` / `Up` 移动选中项、`Enter` 提交（未选中时提交自由文本）、`Esc` 收起；候选项在 `PreviewMouseLeftButtonDown` 里取 `ListBoxItem.DataContext` 直接提交，避免 `StaysOpen=False` 的浮层先关闭吞掉点击。`_syncing` 隔断 `Text` 回填与 `ItemsSource` 重建的递归，`TextEdited` / `Committed` 对外暴露编辑与提交。浮层几何由 `UpdatePopupGeometry()` 统一下发：`Placement`（Bottom / Top）决定 `Popup.Placement` 与 `VerticalOffset`（±4），左右方向固定左对齐、`HorizontalOffset` 恒为 0；`PopupWidth` 为 0 时浮层最小宽度取控件宽度、内容更长则自动加宽，非 0 时固定该宽度。`LostKeyboardFocus` 走 `Dispatcher` 延后一拍，确认焦点既不在控件也不在浮层内才置 `IsDropDownOpen = false`，宿主窗口 `Deactivated` 时强制关闭，避免关闭过早吞掉候选点击。
- **TreeSelect**：`AntTreeSelect` 用 `Popup` + 原生 `TreeView`，模板分成触发器（值文本 / tag 区 / 搜索框 / 清除钮 / 箭头）与浮层（`PART_Tree` + 空态文本）两段。`AntTreeSelectItem` 提供 Text / Value / Children / IsExpanded / IsEnabled / `CheckState`（`bool?`，null 即半选），构造时把父引用回填到每个子节点，选中后沿父链拼出 `浙江 / 杭州 / 西湖区`。`RebuildTree()` 只把根节点挂到 `TreeView`、由 `BuildNode` 递归建子树，同时把 `TreeViewItem ↔ 节点` 双向字典备好，供勾选与祖先回溯使用；`_allNodes` 在模板套用之前就会填好，因此页面构造函数里就能 `SetCheckedValues` 预置勾选。勾选走三条独立路径：勾选框 `Click`（`e.Handled=true` 防止顺带选中）、勾选模式下整行 `PreviewMouseLeftButtonDown`、以及 tag 上的 `✕`；三者都调 `SetChecked`，先向下级联整枝、再 `UpdateAncestors` 一路向上算出「全选 true / 未选 false / 半选 null」，最后按 `ShowCheckedStrategy` 换算成 `CheckedValues`（`ShowParent` 只留 `Parent?.CheckState != true` 的节点，`ShowChild` 只留叶子，`ShowAll` 全留）。`MaxCount` 在 `RefreshCheckBoxes` 里把未选中的勾选框禁用，`MaxTagCount` 超出后补一个「+ N ...」；tag 用代码生成 `Border + TextBlock`，因为 `Popup` 之外还要点击移除。搜索在触发器内用 `TextBox`（模板只留 `PART_ContentHost`，不带输入框边框），`Matches` 只看自身与祖先链、`HasMatchedChild` 决定父节点是否保留，所以搜「南京」时江苏→南京这条路留着、浙江整枝消失。浮层几何由 `UpdatePopupPlacement` 统一算：宽度至少等于触发器、高度取 `ListHeight`，`Placement` 的 Right 变体用 `HorizontalOffset = 控件宽 - 浮层宽`、Top 变体用负 `VerticalOffset` 把浮层翻到上方（`Popup.Placement` 始终是 Bottom）。`Size` / `Variant` / `Status` 全部走模板触发器改 `PART_Root` 的高度、内边距、背景与描边，不新增模板。antd 里几个 Web 专属 props 换成了对象与样式的写法：`treeLine` 不是一条通到底的竖线，而是每个节点自带的一段折线：节点模板里留了一个零宽 `Canvas`（`Connector`），代码在节点 `Loaded` 后往里塞 1px 竖条 + 1px 横条，竖条从父节点中线起画、非末位一直延到整棵子树末尾，末位只画到本行中线，横条落在本行中线并伸到展开箭头处，于是组合出 ├ / └ 的效果；行高取 `Header` 的实际高度（末项可能被容器撑高，用手上测得的标准行高兜底），节点展开收起时随 `SizeChanged` 重算。`treeIcon` / `showLeafIcon` 落到 `AntTreeSelectItem.Icon`（`ImageSource` 画图、`Geometry` 画路径、字符串按字形）与默认的文件轮廓 `Path`；`loadData` 落到 `IsLazy` + `LoadData` 事件——构树时为空子项塞一条「加载中…」占位，`Expanded` 里用 `Dispatcher.BeginInvoke` 推到下一拍再抛事件，业务 `AddChildren` 后调 `ReloadTree()`，避免在构树过程中重入；`fieldNames` 由 `AntTreeSelectItem.Adapt<T>` 三个委托完成；`classNames` / `styles` 由 `NodeStyle` 整段替换节点行样式。
- **Mentions**：`AntMentions` 继承 `TextBox`，模板只保留 `PART_ContentHost` 与一个 `PART_Popup`。每次 TextChanged 在光标前找最近的 `@`，遇到空白就关闭；`GetRectFromCharacterIndex` 把浮层定位到触发字符，上下键移动 `ListBox.SelectedIndex`，回车 / Tab / 点击统一走 `Commit`，替换整段查询并补一个空格。
- **Affix**：`AntAffix` 在 Loaded 时向上找最近的 `ScrollViewer`，记录初始视口 Y 与滚动偏移。每次 `ScrollChanged` 计算内容应下移的距离，只保证非负，不限制上界，因此可以一直固定在顶部；控件同时设置高 `ZIndex`，避免固定条被后续区块背景盖住。只改 `TranslateTransform.Y`，不触发重新布局，也不破坏原占位。
- **Anchor**：`AntAnchor` 是 `ItemsControl`，链接数据 `AntAnchorLink` 实现 `INotifyPropertyChanged`，用 `IsActive` 驱动左侧竖条与主色文字。链接可直接持有目标元素（`AntAnchorLink(title, target)`），也可只存名字；滚动容器只以目标元素最近的 `ScrollViewer` 为准，避免锚点位于页面外层滚动区时绑错容器。点击用 `MouseUp` 统一处理（`handledEventsToo`），把目标 `TransformToAncestor(ScrollViewer)` 的 Y 加上当前偏移并减去 `OffsetTop`，再 `ScrollToVerticalOffset`；滚动时取最后一个 Y 不超过阈值的目标作为当前项；滚动条触底时直接取最后一项，保证末尾区块无法滚到顶部时仍能高亮。
- **QRCode**：`QrEncoder` 自己实现 Byte 模式、版本 1–4 的 M 级纠错（设置 `Icon` 时自动升到 H，避免中心图标遮挡后无法识别）。数据段写入 mode 0100、8 位长度、UTF-8 字节，补终止符和 `0xEC/0x11` 填充；Reed-Solomon 在 GF(256) 上生成多项式并求余；矩阵放置 finder / separator / timing / alignment / dark module，再按 8 种 mask 计算罚分取最优。格式信息用 BCH(15,5) 与 `0x5412` 异或，格式位坐标按列 8 / 行 8 布局。
- **Tour**：`AntTour` 用 `Popup` 承载步骤卡片，`TourMaskAdorner` 在 `AdornerLayer` 上画四块半透明遮罩围出目标矩形并描主色边框。当前步变化时更新标题、描述、`1 / 3` 计数与按钮可用性，最后一步按钮文案切为「完成」。
- **踩过的坑**：QRCode 每个模块用浮点矩形绘制会被抗锯齿成灰边，ZXing 在原始截图里识别失败；改为按整像素边界取整后一次解码通过。格式信息的坐标是 `(col, row)`，直接按 `(row, col)` 写会整体转置，数据段正确但扫码失败。
- **Notification**：`NotificationService` 改为维护窗口列表，控制卡片按实际高度纵向堆叠；卡片增加状态图标、可选操作按钮、关闭按钮，四种状态共用同一套结构。
- **InputNumber**：`AntInputNumber` 增加 `Precision`、`Formatter` / `Parser`，上下按钮的 `PreviewMouseDown` 立即步进并启动 400ms 后每 90ms 重复的 `DispatcherTimer`，鼠标释放 / 失去捕获时停止；文本框上下键同样步进，边界处禁用对应按钮。

截图：`04b-data-entry-upload.png`（Upload）、`04z-tree-select.png` / `04z1-tree-select-panel.png`（TreeSelect 形态组与勾选面板）、`02c-layout-bottom.png`（真实 Masonry）、`03b-navigation-bottom.png`（Anchor）、`07-other.png`（Affix）、`05b-data-display-tree.png` 底部（QRCode / Tour）。

### 5.19 数据展示补全（Calendar / Image / Listy / Tooltip）

- **章节顺序**：数据展示页按 antd 官方侧栏重排为 20 节——Avatar、Badge、Calendar、Card、Carousel、Collapse、Descriptions、Empty、Image、Listy、Popover、QRCode、Segmented、Statistic、Table、Tag、Timeline、Tooltip、Tour、Tree；`List` 在 6.x 已标废弃，按要求不再实现，只在文档与清单里留一行说明。原先合并在一起的 Avatar / Badge / Tag 拆成独立章节，右侧锚点随之变成 20 项。
- **Calendar**：`AntCalendar : Control`，头部按 antd 面板改成右侧一组年份下拉（1970–2100）、月份下拉与「月 / 年」`AntButtonGroup`，月份下拉只在月视图显示，年视图自动收起；日期格容器是 `PART_Days`（7×6），周一起始，`Rebuild()` 以 `DisplayDate` 所在月 1 号为锚点回退到周一，一次铺满 42 格；非本月的日子用 `AntTextDisabledBrush` 弱化，进入控件时若未设置 `SelectedDate` 默认选中今天；每个日期格透明底，顶部描 1px `AntBorderSecondaryBrush` 分隔线，日期数字靠右上；格内再叠一层同尺寸的半透明灰蒙层（文字色 `#14` alpha，浅色主题下是淡黑、暗色主题下是淡白），`MouseEnter` 显示、`MouseLeave` 收起，选中格的局部主色底不会被覆盖所以同样有悬停反馈；每格挂 `ToolTip` 显示 `yyyy-MM-dd`，并收紧 `ToolTipService` 初始延迟。只有点击后的选中格才叠主色半透明底（`#59` alpha）、把顶部 1px 分隔线换成主色实线，并把日期数字 / 农历字 / 事项文字换成主色；今天未选中时只把日期数字换成主色。头部「月 / 年」直接复用库里的 `AntButtonGroup`：两个 `Ant.Variant=Text` 按钮首尾相接，容器透明；当前模式的按钮由 `UpdateModeButtons()` 描 1px 主色边、文字换主色，另一个保持无边框普通文字，不再另写自定义分段样式。选中走 `SelectedDate`（`BindsTwoWayByDefault`）并额外抛 `SelectedDateChanged`；年视图改成 3×4 的 12 个月格，点月份回到月视图，月份下拉与星期头在年视图隐藏。新增 `DateCellRender` / `MonthCellRender`（`Func<DateTime, object>`，返回字符串或 `UIElement`）：日期格把内容画在日期数字下方的第二行，年视图把内容画在月份标题下方；有 `DateCellRender` 时日期格高度提到 84，有 `MonthCellRender` 时月份格高度提到 76，足够放三行事项。Gallery 用它做了「通知事项日历」：固定数据里 3、6、9、11、12 月各有事项，月视图按日显示，年视图按当月汇总，事项行是状态色圆点 + 文案，超出三行以「+N」收尾。跨日期事件由 `SpanEvents`（`IEnumerable<AntCalendarSpan>`）单独走一层 `PART_Spans` 叠加网格：日期格仍是 7×6，叠加网格同样是 7×6 并以 `Grid.Column/ColumnSpan` 画 18px 色条——起点段左侧圆角、终点段右侧圆角、中间段方角，跨周时按周拆段但同色相接，文字只画在起点段；叠加层 `IsHitTestVisible=False`，不挡日期点击，年视图自动清空隐藏。`Fullscreen=False` 为卡片模式：模板触发器把卡片内边距收到 `12,8,12,10`；头部尺寸不再写死，`ApplyResponsiveChrome()` 在 `SizeChanged` 时按控件实际宽度分三档：`<420` 为 90 / 70 宽、24 高、11px 字、按钮 34 宽，`420–720` 为 96 / 80 宽、28 高、12px 字、按钮 44 宽，`≥720` 为 96 / 80 宽、30 高、13px 字、按钮 52 宽；农历模式下年份 / 月份下拉按档位放宽到 180 / 96、210 / 116、238 / 136。星期头间距收到 8，日期格高从 96 / 72 收到 36，整体约 320×352，适合塞进窄容器。`ShowLunar=True` 走农历模式：换算逻辑单独放在 `LunarCalendarUtil`（`internal static`，基于 `ChineseLunisolarCalendar`），`GetLunar` 统一处理闰月；`YearLabel` 输出「二〇二六年（丙午马年）」，`MonthLabel` 输出「12月（十月）」，年份下拉项与月份下拉项在 `OnApplyTemplate` 按农历文案填充，切换年份时按 `_monthItemsYear` 重建月份项；`CellLabel` 的优先级是公历节日 > 农历节日 > 节气 > 农历日，节气用 1900-01-06 02:05 基准加 `31556925974.7ms × (year-1900)` 与 24 个节气分钟偏移计算（分钟偏移必须先转 `double` 再乘 60000，避免 `int` 溢出）。日期格在农历模式下改为三行：公历数字靠左、第二行农历文字 11px、第三行才放 `DateCellRender`；周六 / 周日农历字标红，非本月降低透明度，选中时数字与农历字一起转白。模板触发器把年份下拉放宽到 238、月份下拉放宽到 136，格高 54，日期格之间留 8px 间隔。
- **Image**：`AntImage : Control`，模板是「底色 + 圆角裁剪的 `Image` + 遮罩层」，遮罩只在 `IsMouseOver && Preview` 时显示（放大镜 `Path`）。点击时把 `AntImagePreviewAdorner` 加到窗口内容所在的 `AdornerLayer`：整窗 `#E6000000` 遮罩 + 居中图片 + 底部五个半透明工具栏按钮（缩小、放大、旋转、还原、关闭），`_scale` / `_rotate` 两个变换挂在图片上，`Window.PreviewKeyDown` 接 Esc 关闭，关闭时移除 adorner 并解绑键盘事件。`Preview=False` 时遮罩不出现、光标回到箭头。
- **Listy**：`AntListy : ListBox`，构造里固定 `VirtualizingPanel.IsVirtualizing`、`VirtualizationMode=Recycling`、`ScrollUnit=Pixel`、`CanContentScroll=True`；行容器样式 `AntListyItemStyle` 通过 `RelativeSource AncestorType=adw:AntListy` 绑父级 `ItemHeight` 设行高，底边 1px 分隔线，hover 用 `AntFillSecondaryBrush`、选中用 `AntPrimaryBgBrush`。5000 行演示只实例化可视区十余个容器。
- **Tooltip**：`AntTooltip : ContentControl`，`Title` 承载任意内容，`Popup` 设 `StaysOpen=True` + `IsHitTestVisible=False`，避免气泡抢走鼠标导致 `MouseLeave` 抖动；`MouseEnter` 起 `DispatcherTimer`（`Delay` 毫秒，默认 100）再置 `IsOpen`，`MouseLeave` 立即停表并关闭。`Placement` 四向在 `UpdatePlacement()` 里同时改 `Popup.Placement` 与 ±6 偏移，补上气泡与目标的间隙。
- **截图**：新增 `05d-data-display-calendar.png`、`05e-data-display-image.png`、`05f-data-display-listy.png`、`05g-data-display-tooltip.png`；`05-data-display.png`、`05b-data-display-tree.png`、`05c-carousel.png` 按新顺序重拍。

### 5.19.1 数据展示 API 颗粒度补齐（20 个组件逐项对齐 antd 文档）

按 antd 各组件的 API 表逐项补属性、状态与形态，List 已废弃不参与。补齐后每个组件都能在 Gallery 里找到对应演示。

- **Avatar**：`Icon`（antd 图标名）、`Alt`（图片替换文本）、`Gap`（字符与图标间距）；新增 `AntAvatarGroup`（`MaxCount` 折叠、`Overlap` 重叠、`MoreBackground`、只读 `MoreText` 显示「+N」）。Group 的行容器是 `AntAvatar` 自身，`ItemContainerStyle` 必须 `BasedOn` 隐式样式，否则会丢掉圆形模板。自定义 `Background` 曾被模板里的 `DataTrigger`（绑 `Source` 判空）强行压回主题浅色，现改为「`Background` 是本值时自动给白字、恢复主题色时撤销自动白字」，XAML 里直接写 `Background="#722ED1"` 即生效。Gallery 的 Avatar 节补了「带徽标的头像」一行：`AntBadge` 直接包 `AntAvatar`，数字角标 / 小红点 / `ShowZero` 都能贴角显示。字符型 `Content` 改为独立 `TextBlock` 渲染（不再走 `ContentPresenter`），`UpdateTextSize()` 用 `FormattedText` 按 `AvatarSize - 2*Gap` 的可见宽度逐像素收缩字号，名字再长也不会被圆形裁掉；Gallery 里配 `ChangeUser` / `changeGap` 两个按钮现场切换文案与 `Gap`。`AntAvatarGroup` 此前只算出「+N」却仍把全部头像渲染出来，现在在容器生成后按 `MaxCount` 逐个切 `Visibility`，真正隐藏超出项；新增 `OverflowInFinal`（为 true 时 `MaxCount` 预留 1 个位置给「+N」），并给「+N」挂 `ToolTip`，悬停时只把被折叠的头像横向平铺（一行放不下自动换行），不显示数量或名字。新增 `Responsive`：挂到宿主 `Window.SizeChanged`，按 antd 断点（576/768/992/1200/1600）把 `AvatarSize` 设为 32/40/48/56/64/72，图标字号与字符字号随 `AvatarSize` 同步缩放。
- **Badge**：`ShowZero`、`Status`（Default / Success / Processing / Error / Warning）+ `StatusText` 状态点、`Color` 色块、`OffsetX` / `OffsetY` 位移、`Title` 悬浮提示、`IsRibbon` + `RibbonColor` / `RibbonText` 缎带；`DisplayCount` 改为只读派生属性，`Count` / `MaxCount` 变化时重算「99+」。`Title` 绑到模板根 `Grid.ToolTip`；缎带默认红色改用 `Trigger Property="RibbonColor" Value="{x:Null}"`，`DataTrigger` 绑 `TemplatedParent` 的 `Brush` 判空同样会误命中自定义色（曾把蓝色「推荐」缎带压回红色）。
- **Calendar**：`Mode`（Month / Year，年视图 3×4 个月格点选回月）、`Fullscreen`（完整模式格高 96、卡片模式格高 36；`False` 同时收紧头部与内边距）、`DisabledDate`（回调禁用）、`ValidRangeStart` / `ValidRangeEnd` 区间、`DateCellRender` / `MonthCellRender`（日期格与月份格的 `Func<DateTime, object>` 自定义内容）、`SpanEvents`（`AntCalendarSpan` 列表：`Start` / `End` / `Text` / `Background` / `Foreground`，月视图画跨日期色条）、`ShowLunar`（农历模式：年 / 月下拉带干支生肖与农历月，日期格第二行农历日 / 节气 / 节日）、`PanelModeChanged`；头部年份 / 月份下拉与「月 / 年」按钮组由模板里的 `PART_Year`、`PART_Month`、`PART_Mode`（`AntButtonGroup`）承载，`SyncHeader()` 在 `Rebuild()` 前回写选中项，切换后自动改 `DisplayDate` / `Mode`。
- **Card**：`Cover` 封面、`Actions` 底部等分操作条、`CardSize`（Small 收紧头部）、`IsLoading` 骨架条、`IsInner` 浅灰内嵌；新增 `AntCardMeta`（`Avatar` / `Title` / `Description`）承载「封面 + 头像 + 标题 + 描述 + 操作条」的复合卡片；新增 `IsGlow` 灯光形态：卡面 `#0B0B16`、2px 紫青渐变描边、`GlowLayer` 模糊辉光（`BlurEffect Radius=18`）与渐变前景。头部、封面、操作条的空值判断必须用 `Trigger Property=... Value={x:Null}`；`DataTrigger` 绑 `TemplatedParent` 的 `object` 属性会在非空时也命中，导致头部整块被收起。
- **Carousel**：宽度不写死、默认水平拉伸，随父容器 / 窗口宽度响应；`DotPosition`（Top / Bottom / Left / Right，对应 antd 的 Top / Bottom / Start / End）、`ShowProgress`（当前指示点在固定 24px 轨道内左端锚定、按 `Interval` 向右匀速延长，指示点容器尺寸不变以避免抖动）、`Effect`（ScrollX / Fade）、`IsInfinite`（端点停止）、`Speed`（动画毫秒）。指示点必须等到 `Loaded`、子项生成完成后重建，否则 `OnApplyTemplate` / `OnItemsChanged` 早于容器生成会得到 0 个点。模板里的 `TranslateTransform` 是冻结的 Freezable，直接 `BeginAnimation` 会抛「不可冻结」，动画前必须换成新的实例。
- **Collapse**：默认非手风琴，多个面板可同时展开，面板级 `IsExpanded` 指定初始展开项。组级 `IsBordered`、`IsGhost`、`CollapseSize`（Small / Middle / Large 对应标题行上下内边距 5 / 10 / 20）、`ExpandIconPosition`（Start / End）；面板级 `Extra`、`ShowArrow`、`Collapsible`（Header / Icon / Disabled）、`ForceRender`。箭头显隐写在内层 `ToggleButton` 模板的 DataTrigger 里，外层模板不能给内层命名域里的部件设 Setter（否则 MC4111）。`Collapsible=Icon` 由面板在 `PreviewMouseLeftButtonDown` 里比对命中点与箭头区域，点击标题文字 / `Extra` 直接 `Handled=true`，只有箭头能切换；`ForceRender=True` 收起时保留内容实例（`Body` 置 `Visible`、`Height=0`、`ClipToBounds=True`），展开后输入值不丢。
- **Descriptions**：`Layout`（Horizontal / Vertical）、`DescriptionSize`、`ShowColon`、`Title`、`Extra`；边框形态改为代码构建：`AntDescriptionItem.Span` 合并单元格、越界自动换行、表头底 `AntFillAlterBrush`。边框现在四面闭合：首列补左边、首行补上边、末列补右边，构建完再给最后一行统一补下边。
- **Empty / Image**：`Empty` 增加自定义 `Image` 与 `IsSmall`；`Image` 增加 `Alt`、`Fallback`、`PreviewVisible`（双向，驱动 adorner 开关）、`PreviewMask`、`IsLoading`，adorner 补 `CloseRequested` 事件，关闭前先置空引用避免递归。
- **Listy**：`Virtual`（默认 false，与 antd 6.6 一致）、`RowHoverable`、`GroupPath`（`CollectionViewSource` 分组表头）、`Scrolled` 事件。
- **Popover / Tooltip**：Popover 增加 `Trigger`（Click / Hover / Focus）、`ShowArrow`、`MouseEnterDelay`、`Color`；Tooltip 的 `Placement` 扩到 12 向，增加 `MouseLeaveDelay`（秒）、`ShowArrow`、`Color`。两者的气泡色都由代码写回模板里的 `PART_Bubble`，`ShowArrow=False` 时三角 `Path` 收起。
- **QRCode**：`Icon`（中心图标，白底圆角留白）、`IconSize`（图标边长像素，0 时按二维码边长 22% 自动计算）、`Status`（Active / Expired / Loading / Scanned，覆盖层文案 + 「点击刷新」）、`IsBordered`（外框与静区）、`Refresh` 事件。
- **Segmented**：`Block`（撑满父容器）、`Shape`（Default / Round，圆角 999）、`IsVertical`、`SegmentSize`（Small / Middle / Large）。
- **Statistic**：`Precision`、`GroupSeparator`、`DecimalSeparator`、`IsLoading`（骨架条）、`ValueBrush`；`DisplayValue` 为只读派生属性，按 InvariantCulture 做千分位。
- **Table**：新增 `AntTable : DataGrid`，补 `IsBordered`（全网格线 + 外框）、`IsStriped`（斑马纹）、`TableSize`（行高 40 / 52 / 64）、`IsLoading`（半透明白遮罩 + 「加载中…」adorner）、`IsStickyHeader`、`EmptyText`；列定义仍是 `DataGrid.Columns`。
- **Tag**：`Icon`、`CustomColor`（`#RRGGBB` → 浅底 + 同色描边 + 同色文字，`Loaded` 时再兜一次）、`Size`；新增 `AntCheckableTag`（`IsChecked` 双向 + `CheckedChanged`）。
- **Timeline**：`Mode`（Left / Right / Alternate）、`IsReverse`、`Pending` / `PendingText`；单条增加 `Label`、`Position`、`DotColor`、`Dot`。Alternate 不再依赖 `AlternationIndex`（DataTemplate 里拿不到），改由 `AntTimeline` 在条目变化时给奇数条打 `IsAlternateRight` 标记，模板据此左右翻转。`Pending` 对象也能渲染（与 `PendingText` 同排上下叠放），是否显示该行由只读派生属性 `HasPending` 驱动，避免 `PendingText` 为空时把自定义节点一起收起。
- **Tour**：`ShowMask`、`ShowIndicator`、`ShowArrow`、`StepChanged` / `Closed` / `Finished` 事件；单步增加 `Cover`、`Placement`、`NextText` / `PrevText` / `CloseText`。气泡箭头是气泡 `Grid` 里与 `PART_Bubble` 同级的 10×10 旋转 45° 方块（`PART_Arrow`，沿气泡描边色画一条边），`ApplyArrowSide` 按 `PopUp.Placement` 上下翻转：`Bottom` 贴气泡上沿、`Top` 贴下沿，`ShowArrow=False` 时整体收起。注意 `Popup` 是独立 HWND，离屏截图（`--shots` / `--snap`）拍不到它，箭头只能在实际运行窗口里看到。
- **Tree**：新增 `AntTree : TreeView`，`IsCheckable`（勾选框）、`ShowLine`（缩进连线）、`ShowIcon`（文件夹图标）、`IsBlockNode`（整行可点）以附加属性 + `Inherits` 注册，节点模板直接读继承值；`IsDraggable`（拖放排序）同样继承注册，并在控件内用 `TreeDragDropController` 处理拖动、落点判定与节点搬移；`IsLoadable`（异步加载）配合 `LoadNode` 事件，由 `AntTreeAsyncLoader` 在展开时插入 loading 行、回调后替换为子节点；`SearchValue`（搜索）由 `AntTreeSearchController` 做子树命中判断、命中路径展开与主色高亮，并缓存原 Header 与展开状态供清空时恢复；`Icon` 逐节点附加属性在模板里用 `ContentPresenter` 渲染字符串字形或任意 `FrameworkElement`，与 `ShowIcon` 的默认文件夹图标互斥。
- **构建期踩坑**：`Theme\AntConverters.xaml` 里 `AntInverseNullToVisibility` 重复注册会让主题加载直接抛重复键；`Controls\AntDisplay.xaml` 里的 `StaticResource` 转换器看不到主题顶层合并字典，必须在字典自带实例。`MouseLeaveDelay` 早期声明成 `int`，XAML 写 `0.6` 会 TypeError，已改为秒为单位的 `double`。

截图：`05-data-display.png`、`05b-data-display-tree.png`、`05c-carousel.png`、`05d-data-display-calendar.png`、`05e-data-display-image.png`、`05f-data-display-listy.png`、`05g-data-display-tooltip.png` 均按新粒度重拍（共 73 张不变）。

### 5.20 无边框窗体（AntWindow）

- **窗体**：`AntWindow : Window` 用 `WindowChrome` 去掉系统边框，`WindowStyle=None`、`CaptionHeight=0`、`ResizeBorderThickness=6`、`CornerRadius=8`，标题栏固定 42px（原 52px 的 80%），四个边角的缩放命中区全部自绘。`TitleBar` 上的 `MouseLeftButtonDown` 负责 `DragMove` 与双击最大化 / 还原：单击只进入拖拽待命，移动超过 6px 才还原并拖动，未移动则保持原状态，最大化 / 还原只由双击触发。
- **LOGO 菜单**：左上角圆形按钮显示 `LogoText`（默认 `A`），右侧为 `BrandText`。点击后展开 `LogoMenuItems` 生成的分类下拉，选择菜单项收起并抛出 `LogoMenuItemSelected`；下拉改为窗口内 `Border + StackPanel` 覆盖层，避免 `Popup` 独立 HWND 导致截图缺失与定位偏移，`PreviewMouseDown` 判断点击是否落在 LOGO / 菜单外并自动收起。
- **窗口控制**：右上角三个文本按钮「小 / 大 / 关」分别映射最小化、最大化、关闭，「小」使用 11px 小字号，「关」为红色危险描边按钮（悬停实心红底），「大」的提示词固定为「最大化」，窗口最大化后该按钮自动禁用（悬停仍显示提示），还原由标题栏双击完成。最大化通过钩住 `WM_GETMINMAXINFO`（`0x0024`），用 `MonitorFromWindow(hwnd, 2)` 取当前显示器 `rcWork`，把 `ptMaxPosition / ptMaxSize / ptMaxTrackSize` 限制在工作区内，任务栏不会被盖住。
- **踩过的坑**：
  1. `Window` 的隐式样式不会自动套到窗口实例，构造函数里必须 `SetResourceReference(StyleProperty, typeof(AntWindow))` 显式绑定类型键，换主题时才能动态解析。
  2. LOGO 最初用 `Border` + `MouseLeftButtonDown` 当触发器，点击不响应；改成真正的圆形 `Button` 走 `Click`。
  3. `Popup` 放在模板里用 `ElementName` 找 `PlacementTarget` 时拿不到名字域，菜单会落到屏幕左上角；改为窗口内覆盖层后定位与截图都稳定。
  4. `--shots` 只渲染 `Content` 会丢掉自绘标题栏，改为渲染 `VisualTreeHelper.GetChild(this, 0)` 的模板根。

截图：`02f-layout-window.png`（布局页内的主窗体，含标题栏与 LOGO / 小大关）。Gallery 自身即运行在 `AntWindow` 上，正常启动默认最大化；标题为 `Navigation One`，左侧导航默认展开并常驻、点击页面不收起，只有点击左上角圆形 LOGO 才关闭；展开时占左侧一栏、内容右移，关闭后整栏消失、不占布局空间，八个页面直接从导航项切换，不再显示「组件分类」分组标题；各页右侧自动生成章节锚点目录，点击跳转并高亮当前章节；「窗体」独立分类已取消，主窗体现作为 Layout 的主界面容器展示。

### 5.21 反馈 API 颗粒度补齐（11 个组件，按 antd 侧栏顺序重排）

反馈页由原来的「Alert / Progress / Spin+Skeleton / Result / Message+Modal / Watermark」六段合并布局，拆成与 antd 侧栏一致的 11 节：Alert、Drawer、Message、Modal、Notification、Popconfirm、Progress、Result、Skeleton、Spin、Watermark。右侧锚点随之变成 11 项，页面副标题同步更新。

- **Alert**：新增 `Banner`（横幅形态：无圆角、无边框、`16,8` 内边距，满宽浅底）、`Action`（右侧操作区 `ContentPresenter`）、`CloseText`（关闭区文字，留空回退 ✕）、`Icon`（自定义图标字符）。关闭区文字不能靠 `DataTrigger` 判空回填，空字符串时触发器不落地会把 ✕ 变成空白，改为 `OnApplyTemplate` + `OnPropertyChanged` 直接写 `TextBlock.Text`。
- **Drawer**：`Placement` 扩到四向（Left / Right / Top / Bottom），新增 `DrawerSize`（320 / 378 / 736）、`Extra`（标题栏右侧内容）、`ShowMask`、`CloseOnEsc`。上下方向的面板尺寸由代码设置：模板里 `PART_Panel` 的 `Width` 是 `TemplateBinding` 的本地值，模板触发器压不过它，必须在 `ApplyPlacement()` 里直接改 `Width/Height/VerticalAlignment`，否则只有 `Left` 的触发器看起来生效、上下方向永远贴右。页脚的「没有 `Footer` 就隐藏」也不能用 `DataTrigger` 判空：`RelativeSource=TemplatedParent` 判 `object` 属性会误命中，连有内容的页脚一起收起来（Modal 共用同一模板，同样踩坑），改为 `OnApplyTemplate` + `OnPropertyChanged` 直接切 `FooterHost` 的 `Visibility`。
- **Message**：`MessageService` 从「单例窗口、后一条顶掉前一条」改为列表堆叠，新增 `Configure(top, maxCount)`、`Show(..., icon, onClose, key)` 与 `CloseAll()`；`key` 相同的消息先关闭旧条再插入，超过 `maxCount` 从最早的一条开始关。`PositionAll` 先量 `ActualWidth` 再居中，避免 `SizeToContent` 下宽度为 0 时全部贴左。
- **Modal**：新增 `ModalSize`（400 / 520 / 720，回调同步写 `DialogWidth`）、`ShowMask`、`CloseOnEsc`（挂宿主 `Window.PreviewKeyDown`，打开时挂、关闭时摘）。`ModalSize` 只做一次映射，用户仍可单独设 `DialogWidth` 覆盖。
- **Notification**：新增 `NotificationPlacement`（四角）、`Configure(placement, offset, maxCount)`、`CloseAll()`、`Show(..., icon, onClose)`。定位改为「先算左右锚点 + 自上而下 / 自下而上堆叠」，左下与右下从底边往上排。
- **Popconfirm**：新增 `Icon`（默认 `ExclamationCircleOutlined`）、`ShowCancel`（单按钮确认）、`OkDanger`（确定按钮危险色）。图标与标题同一行排布，描述缩进 22px 对齐标题。
- **Progress**：`AntProgress : FrameworkElement` 的 `OnRender` 手绘三种形态——`Line`（`LineCap` 圆角/平口/方口、`Steps`+`StepsGap` 分段、`SuccessPercent` 成功段、`InfoType`/`InfoAlign` 决定文字在条内或条外、`Outer+Center` 落到条下方并参与 `MeasureOverride` 高度）、`Circle`（`StrokeWidth` 是画布宽度百分比、宽度 ≤20 自动隐藏文字）、`Dashboard`（`GapDegree` 0~295 + `GapPosition` 四向缺口）。`Steps` 同时适用于圆环与仪表盘，按弧长切段。配套 `Status`（Normal / Active / Success / Exception）、`Size`（Small 线宽 6 / 文字 12）、`StrokeColor`（任意 `Brush`，渐变用 `LinearGradientBrush`）、`SuccessStrokeColor`、`TrailColor`、`Format`（`{0}` percent、`{1}` successPercent；留空时成功/异常画对勾/叉号）。圆环粗细按 `size * StrokeWidth / 100` 计算并保底 3px。`OnRender` 里的轨道 / 状态色 / 文字色都来自主题资源，因此构造函数订阅了 `ThemeManager.ThemeChanged` 并 `InvalidateVisual()`，否则运行中切暗色后进度条仍是浅色配色（`AntProgressRing` 同理）。
- **Result**：`ResultStatus` 增加 `Forbidden` / `ServerError`，模板补 403 / 500 触发器（`IconText` 字号收到 14，避开 Gallery 锚点只收 14.5–21.5 号 SemiBold 文本的规则）；新增 `Icon` 自定义图标字符。
- **Skeleton**：新增 `AvatarSize`、`AvatarShape`（Circle / Square）、`TitleWidth`、`Round`（胶囊条）、`Loading` 与 `Content`（`Loading=False` 时渲染真实内容）。模板补 `PART_Content`，`Build()` 同时切换骨架与内容可见性。骨架条颜色在 `Build()` 里一次性取主题资源，因此同样订阅 `ThemeManager.ThemeChanged` 重建，避免切主题后骨架条还是旧底色。
- **Spin**：新增 `SpinSize`（14 / 20 / 32）与 `Delay`（毫秒，到点才显示指示器）。尺寸写到 `PART_Arc`（Viewbox）而不是控件本身：控件宽度一旦固定为 20，`Tip` 文案就被压成一列竖排字，有 `Tip` 时要让控件宽度自适应、只约束 Viewbox。
- **Watermark**：新增 `WatermarkColor`（留空回退 `Foreground`），配合 `WatermarkRotate=0` 可做横排彩色水印。
- **FlipClock**：`AntFlipClock : FrameworkElement`，纯 `OnRender` 绘制，不依赖模板。每位数字一张卡片，卡片被中缝切成上下两片：上半片画**新**数字、下半片画**旧**数字；翻页片绕中缝旋转，前半程是旧数字的上半片往下压，过了 90° 换成新数字的下半片继续摊平。关键点是**别把翻页画成压扁的矩形**（第一版就是这样，被判定"不逼真"）：现在片高取 `(卡高/2) × |cos θ|`，片宽只留 `2%·sin θ` 的收窄当暗示——正面看过去绕水平轴翻的片，投影宽度本来就几乎不变，收多了会在卡片两侧露出静止片的细缝，反而像贴了个斜方块。真牌上"在翻"主要靠三件事：纵向压缩、明暗、投影。所以片身底色沿用它所遮盖那一面的渐变（避免翻到一半"换了张纸"），光影分两段：前半程旧数字上半片越立越暗（黑 8→186/255，`sin^0.7`，靠自由边一侧最暗），后半程是正面朝外落下的新片，整片微微提亮（白 6→32/255）。再加上自由边上方一条随角度淡出的高光细线（纸片厚度）、自由边顶端的暗线，以及两段式投影——前半程压在下半静态片上的渐变影，后半程在片自己自由边下方拖一条越来越短的影子。翻片本身用卡片的圆角矩形再裁一次，保证片就是"卡片的那一半"，不会把卡片圆角压成直角。角度用 `t = p^1.3` 驱动（加速下落，收尾快）。动画由 16ms `DispatcherTimer` 逐帧推进（不用 `CompositionTarget.Rendering`，离屏/截图时更好定格），完成后才把 `_shown` 提交成 `_target`。`Live` 打开时走时定时器不是固定轮询，而是每次都把间隔算到**下一个整秒**（+6ms 容差）再触发，只有真正变化的那一位才起翻页；早期版本用 120ms 固定轮询，最坏多等 120ms，叠加翻页前半程还在显示旧数字，观感就是秒数稳定慢一拍，实测 `16:53:52.156` 时读数还停在 `51`。默认 `FlipDuration` 也从 420ms 收到 280ms，把「读旧值」的窗口压到 140ms 以内。`Live=False` 时不起定时器，固定显示 `Time`。尺寸随宽度等比缩放：整块占 4.44 个卡高（6 张卡 + 4 条卡缝 + 2 个冒号列），`MeasureOverride` 取 `min(520, 可用宽度)` 反推卡高，因此塞进 384 宽的卡片里也不会溢出。冒号没有用数字色——浅色卡片配白字时冒号会直接消失在白底上，统一取中性灰 `#8C8C92`。`CardBrush` / `DigitBrush` / `FlipDuration` / `Is24Hour` / `ShowSeconds` / `ShowDate` 均可配，Gallery 用四个例子覆盖默认、12 小时制无秒、浅色卡片静态时刻与 900ms 慢速翻页。翻片形状不好在一次截图里判断，`SetTestFrame(from, to, progress)`（internal）可以把时钟冻结在任意进度，离屏逐帧渲染再拼图检查。

截图：`06-feedback.png`、`06b-drawer-light.png`、`06c-feedback-bottom.png` 重拍（连同后续补拍，整站共 75 张）。














