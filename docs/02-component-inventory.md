# 二、Ant Design 组件盘点与本库实现范围

## 1. 官方组件规模（口径说明）

Ant Design 官方「组件总览」按 **通用 / 布局 / 导航 / 数据录入 / 数据展示 / 反馈 / 其他** 分组，另设 Pro 重型组件。按 6.x 总览逐项计数：

| 分组 | 数量 | 组件 |
| --- | --- | --- |
| 通用 | 6 | Button、Icon、Typography、App、ConfigProvider、FloatButton |
| 布局 | 7 | Divider、Flex、Grid、Layout、Masonry、Space、Splitter |
| 导航 | 8 | Anchor、Breadcrumb、Dropdown、Menu、Pagination、Steps、Tabs |
| 数据录入 | 18 | AutoComplete、Cascader、Checkbox、ColorPicker、DatePicker、Form、Input、InputNumber、Mentions、Radio、Rate、Select、Slider、Switch、TimePicker、Transfer、TreeSelect、Upload |
| 数据展示 | 21 | Avatar、Badge、Calendar、Card、Carousel、Collapse、Descriptions、Empty、Image、List（已废弃）、Listy、Popover、QRCode、Segmented、Statistic、Table、Tag、Timeline、Tooltip、Tour、Tree |
| 反馈 | 11 | Alert、Drawer、Message、Modal、Notification、Popconfirm、Progress、Result、Skeleton、Spin、Watermark |
| 其他 | 2 | Affix、Watermark（也归反馈） |
| **合计** | **约 72** | 不含 Pro 组件（ProTable、ProForm、ProLayout 等）与子组件（Input.Search、Typography.Title 等） |

> 不同版本会有增删（5.x 约 68 个，6.x 引入 Masonry、Splitter 等），引用时应写「约 70 余个」而不是死数字。**本项目以「组件 + 子组件 + 变体」为计数单位，WPF 侧实现 78 个可运行单元**（见下表），覆盖 antd 最常用的 80% 场景。

## 2. 本库已实现清单（v0.1）

图例：**✔** 完整实现（控件/样式 + 状态 + Gallery 示例）；**◐** 基础实现（核心外观与主状态，高级 API 待补）；**○** 列入 Roadmap。

### 通用（6）
| 组件 | 状态 | WPF 形态 |
| --- | --- | --- |
| Button 按钮 | ✔ | 原生 `Button` 重写模板 + `ButtonVariant`/`AntSize`/`IsDanger`/`IsLoading`/`Icon` 附加属性，含 default/primary/dashed/text/link 五型；`Ant.Color` × `Ant.ColorVariant`（预设色 × solid/outlined/dashed/filled/text/link） |
| Button.Group 按钮组 | ✔ | `AntButtonGroup`（`AntSpace` 紧凑封装，组内共用边框、首尾保留外圆角） |
| Icon 图标 | ✔ | `AntIcon`：`Icon="HomeOutlined"` 直接引用 antd 图标名（447 个 Outlined + 249 个 Filled + 150 个 TwoTone，SVG 转 `PathGeometry`，与官方图形一致）；双色图标 `TwoToneColor` 覆盖主色，副色自动取主色 45%。支持尺寸、颜色、`Rotate` 角度、`IsSpin` 旋转动画；不再提供字体字形（`Glyph`） |
| Typography 排版 | ✔ | `AntText` / `AntLink`：H1–H5 标题样式、语义色、加粗斜体、下划/删除线、code / keyboard / mark、复制、编辑、单行省略、MaxRows 限行 + 展开 |
| ConfigProvider 全局配置 | ✔ | `ThemeManager`（Light/Dark、主色、圆角、紧凑模式） |
| FloatButton 悬浮按钮 | ✔ | `AntFloatButton`（40×40 圆形/方形、默认/主色、图标 + 可选描述） |
| FloatButton.Group 悬浮按钮组 | ✔ | `AntFloatButtonGroup`（纵向/横向、白色圆角容器 + 阴影，可与上方按钮同名表并列使用） |
| BackTop 回到顶部 | ✔ | `AntBackTop`（绑定任意 `ScrollViewer`，按阈值显隐、400ms 缓动回顶；`ShowProgress` 在按钮外缘画滚动进度弧，滚到底闭合整圈，回顶后归零） |
| App 包裹 | ○ | 由 `MessageService` 承担 |

### 布局（8）
| 组件 | 状态 | WPF 形态 |
| --- | --- | --- |
| Divider 分割线 | ✔ | `AntDivider`（水平 / 垂直、`Text` 文字、`TextPlacement` 左中右、`IsDashed` 虚线） |
| Space 间距 | ✔ | `AntSpace`（`Orientation`、`Spacing`、`Wrap` 自动换行、`Compact`、`Align` 交叉轴对齐） |
| Flex 弹性布局 | ✔ | `AntFlexPanel`（`Direction`、`Justify`、`Align`、`Gap`、`Wrap`，支持主轴分布与交叉轴拉伸） |
| Grid 栅格 | ✔ | WPF 原生 `Grid` + `ColumnSpan` 表达 24 栅格，Gallery 提供 6/6/12 与 8/8/8 示例 |
| Layout 布局 | ✔ | `AntLayout`（`Dock` 附着属性组织 Header / Sider / Content / Footer，剩余空间给 Fill） |
| Splitter 分割面板 | ✔ | `AntSplitter` + `AntSplitterPanel`：左右/上下分割、锁定分割线、最小/最大尺寸、可折叠面板、受控尺寸（SetSizes/GetSizes/SizesChanged）、双击重置 |
| Masonry 瀑布流 | ✔ | `AntMasonry`（按列高度均衡放置，`Columns` / `Gap`，随宽度重排） |
| Window 主窗体 | ✔ | `AntWindow : Window`：作为 Layout 的主界面容器，`WindowChrome` 无边框自绘标题栏，标题 `Navigation One`；左上角圆形 LOGO 控制左侧导航开合（`LogoMenuItems` / `LogoMenuItemSelected`），默认展开并常驻、点击页面不收起，只有点击 LOGO 才关闭；展开时占左侧一栏、内容右移，关闭不占空间，选中项高亮，不再显示「组件分类」分组标题，右上角「小 / 大 / 关」中文按钮控制最小化、最大化与关闭（最大化后「大」禁用，提示词始终为「最大化」；还原用标题栏双击）；`CaptionHeight=0` 自行处理拖拽与双击最大化，四边 6px 可缩放，`WM_GETMINMAXINFO` 限制最大化不盖任务栏 |

### 导航（8）
| 组件 | 状态 | WPF 形态 |
| --- | --- | --- |
| Anchor 锚点 | ✔ | `AntAnchor`（`Links` + `OffsetTop`，点击跳转、滚动高亮；`Direction` 支持 `Vertical` 左侧竖线与 `Horizontal` 底部横线两种布局，横向项不缩进） |
| Dropdown 下拉菜单 | ✔ | `AntDropdown`（点击触发器 + `Popup` 浮层，复用 `AntMenu` 项模板与选中态，选择后自动关闭，支持 `Placement`） |
| Menu 导航菜单 | ✔ | `AntMenu`（纵向菜单，选中条 + 图标） |
| Pagination 分页 | ✔ | `AntPagination`（页码、上下页、总数） |
| Steps 步骤条 | ✔ | `AntSteps`（横向/纵向、当前步、状态色） |
| Tabs 标签页 | ✔ | 原生 `TabControl` 重写模板（line / card 两种） |
| Breadcrumb 面包屑 | ✔ | `AntBreadcrumb`（ItemsSource + 分隔符） |
| Segmented 分段控制器 | ✔ | `AntSegmented`（等宽分段、`Block`、`Shape` 圆角/胶囊、`IsVertical`、`SegmentSize`） |

### 数据录入（18）
| 组件 | 状态 | WPF 形态 |
| --- | --- | --- |
| AutoComplete 自动完成 | ✔ | `AntAutoComplete`：自绘输入框 + 浮层候选（与输入框同宽、超高滚动），前缀/包含过滤、上下键与回车选择、点击候选提交、允许自由输入；`Placement`（Bottom / Top）与 `PopupWidth` 控制浮层方向与宽度，失焦 / 切换窗口自动收起；`TextEdited` / `Committed` 事件 |
| Input 输入框 | ✔ | 原生 `TextBox` 重写模板（含 hover / focus、`ant:Ant.Status` 的 Error / Warning / Success 描边、禁用灰底、`IsReadOnly`、`MaxLength`、`AcceptsReturn` 多行自动切内边距） |
| InputNumber 数字输入框 | ✔ | `AntInputNumber`（范围约束、`Step`、`Precision`、`Formatter` / `Parser`、长按连续步进、键盘上下与边界禁用） |
| Select 选择器 | ✔ | 原生 `ComboBox` 重写模板（含下拉项、箭头） |
| TimePicker 时间选择 | ✔ | `AntTimePicker`（`SelectedTime` 可空双向、`MinuteStep` 只筛候选、`Format` 只改触发器文本，复用 Select 弹层与键盘操作） |
| Checkbox 多选框 | ✔ | 原生 `CheckBox` 重写模板，支持未选 / 半勾选（`IsChecked=null`）/ 勾选三态，各态都有禁用样式 |
| Radio 单选框 | ✔ | 原生 `RadioButton` 重写模板（按钮式组） |
| Switch 开关 | ✔ | 原生 `ToggleButton` 重写模板 |
| Slider 滑动条 | ✔ | 原生 `Slider` 重写模板（连续取值、`TickFrequency` 吸附、禁用、`SmallChange` 键盘步长） |
| Rate 评分 | ✔ | `AntRate`（`Value` / `Count` / `IsReadOnly`，悬停预览、点击落值） |
| Form / FormItem | ✔ | `AntForm` + `AntFormItem`：`LabelPlacement`（Top / Left）与 `LabelWidth` 由 Form 下发到每个子项，`Required` 红星、`ValidateStatus`（Default / Success / Warning / Error）染帮助文本、`HelpText` 空串不占位 |
| DatePicker 日期选择 | ✔ | `AntDatePicker`（`SelectedDate` 双向、`Picker` 五粒度：日期/周/月份/季度/年份，每种粒度自己的面板、`ShowTime` 时 / 分 / 秒列（`ShowSeconds` 可只到分）、`Size` 三档、`Status` 错误/警告/成功、`Variant` 描边/填充/无边框、`AllowClear`、`ShowToday`、`MinDate`/`MaxDate`、今天）与 `AntDateRangePicker`（`StartDate`/`EndDate` 双向、`Picker` 五粒度：日期/周/月/季度/年区间、`ShowTime` 时 / 分 / 秒列（`ShowSeconds`）、`Size`/`Status`/`Variant`/`AllowClear`、并排双面板、点两下取连续区间、悬浮预览、清除） |
| Cascader 级联选择 | ✔ | `AntCascader`（`AntCascaderOption` 层级数据、多列浮层、`SelectedValue` / `SelectedPathText`，`ExpandTrigger` / `ChangeOnSelect` / `DisplayMode` / `ShowSearch` / `AllowClear` / `Size` / `Status` / `Variant` / `Separator` / `ColumnWidth`） |
| Upload 上传 | ✔ | `AntUpload`（点击/拖拽选择、文件列表、移除命令、`FilesSelected` 事件） |
| Transfer 穿梭框 | ✔ | `AntTransfer`（左右双列表、勾选移动、`TargetKeys` 同步；`ShowSearch` + `FilterOption` 搜索、回填 `DefaultSearchText`、三态全选（可 `ShowSelectAll=False` 关掉）、`Pagination` / `PageSize` 分页、`OneWay` 单向、`Status` error / warning、`ToTargetText` / `ToSourceText` 操作文案、`ItemTemplate` 自定义行、`FooterTemplate` 底部自定义内容、`ListWidth` / `ListHeight` / `ItemUnit` / `ItemsUnit`、`TransferChanged` / `SelectionChanged` / `SelectChanged` / `SearchChanged` / `ScrollChanged` 事件） |
| ColorPicker 颜色选择 | ✔ | `AntColorPicker`（`Mode` 三态：面板+色板 / 仅色板 / 仅面板；饱和度/明度区、色相与透明度滑条、HEX 输入、54 色预设色板、`SelectedColor` 双向；`Size` 大中小三档、默认只色块（`ShowText` 出文本、`Text` 自定义文案）、`AllowAlpha` 透明度开关、`Format` HEX / RGB / HSB、`IsGradient` + `GradientColor` 线性渐变） |
| TreeSelect 树选择 | ✔ | `AntTreeSelect`（层级数据、`AntTreeSelectItem`、单选回填路径、`TreeCheckable` 勾选 + 父子级联三态、`ShowCheckedStrategy` 三种回填策略、tag 与 `MaxTagCount` / `MaxCount`、`ShowSearch` / `SearchText` 过滤、`AllowClear`、`Size` / `Variant` / `Status`、`Placement` 四向弹出、`ListHeight`、`DefaultExpandAll`、`TreeLine` 连接线、`ShowLeafIcon` / 节点 `Icon`、`IsLazy` + `LoadData` 异步加载、`NodeStyle` 节点样式、`AntTreeSelectItem.Adapt` 字段映射、`SelectionChanged` / `SearchChanged` / `OpenChanged`） |
| Mentions 提及 | ✔ | `AntMentions`（`@` 触发建议、上下键/回车插入、光标定位） |

### 数据展示（21）
| 组件 | 状态 | WPF 形态 |
| --- | --- | --- |
| Avatar 头像 | ✔ | `AntAvatar`（圆形/方形、文字/图片/图标、`Gap`、`Alt`，显式 `Background` 自动白字；字符内容按头像宽度自动缩字号；`Responsive` 按窗口宽度断点自动改尺寸）；`AntAvatarGroup`（`MaxCount` 折叠 +N、`OverflowInFinal` 让 MaxCount 含溢出位、悬停 +N 横向平铺被折叠头像、`Overlap` 重叠）；带徽标的头像用 `AntBadge` 包裹 |
| Badge 徽标 | ✔ | `AntBadge`（数字/圆点/`Status` 状态点、`ShowZero`、`Color`、`Offset`、`IsRibbon` 缎带、`MaxCount` 折叠） |
| Calendar 日历 | ✔ | `AntCalendar`（头部年份 / 月份下拉 + 月 / 年按钮组（复用 `AntButtonGroup`）切换、`Mode`、`Fullscreen`（`False` 为紧凑卡片模式）、`ShowLunar` 农历模式（年 / 月下拉带干支与农历月，日期格第二行显示农历日 / 节气 / 节日，周末红字）、`DisabledDate`、`ValidRange`、周一起始 6×7 月视图、年视图 3×4、`DateCellRender` / `MonthCellRender` 自定义日期与月份事项、`SpanEvents` 跨日期连续色条、`SelectedDate` 双向） |
| Card 卡片 | ✔ | `AntCard`（头部/额外区/`Cover`/`Actions`/`IsLoading` 骨架/`IsInner`/`IsGlow` 灯光/`CardSize`/无边框/hover 抬起）、`AntCardMeta`（头像/标题/描述） |
| Carousel 走马灯 | ✔ | `AntCarousel`（单项切换、左右箭头、`DotPosition` 四向、`ShowProgress` 指示点进度、宽度随容器自适应、`Effect` 滑动/淡入、`Speed`、`IsInfinite`） |
| Collapse 折叠面板 | ✔ | `AntCollapse` + `AntCollapsePanel`（默认可多面板同时展开、`Accordion`、`IsGhost`、`CollapseSize` 三档、`ExpandIconPosition`、`Extra`、`ShowArrow`、`Collapsible` 三态） |
| Descriptions 描述列表 | ✔ | `AntDescriptions`（边框表格、水平/垂直 `Layout`、`Span` 跨列、`ShowColon`、`Title`/`Extra`） |
| Empty 空状态 | ✔ | `AntEmpty`（SVG 空图 + 描述 + 操作区） |
| Image 图片 | ✔ | `AntImage`（圆角、放大镜遮罩、预览缩放/旋转/还原/关闭、`PreviewVisible`、`PreviewMask`、`Alt`、`IsLoading`） |
| GifImage 动图 | ✔ 扩展 | `AntGifImage`（GIF 逐帧播放、`AutoPlay`、`IsPlaying` 暂停继续、`Restart`、`RepeatCount` 循环次数、`Stretch`/`CornerRadius`；离开可视区自动停表，非 GIF 按静态图显示） |
| List 列表 | ⚠ 废弃 | antd 6.x 已标注废弃，本库不再扩展，仅保留原生 `ListBox` 模板 |
| Listy 虚拟列表 | ✔ | `AntListy`（`ItemHeight`、`Virtual` 可关、`RowHoverable`、`GroupPath` 分组、`Scrolled`；万级数据只渲染可视行） |
| Popover 气泡卡片 | ✔ | `AntPopover`（标题 + 任意内容、`Placement` 12 向、`Trigger` 悬停/点击/聚焦/手动（默认悬停）、`ShowArrow`、`Color`、`MouseEnterDelay`） |
| QRCode 二维码 | ✔ | `AntQRCode`（Byte 模式、M 级纠错（带图标自动升 H）、`Icon` 中心图标与 `IconSize`、`Status` 过期/加载/已扫描 + `Refresh`、`IsBordered`、`Foreground`/`Background`） |
| Segmented 分段控制器 | ✔ | `AntSegmented`（等宽分段、`Block`、`Shape` 圆角/胶囊、`IsVertical`、`SegmentSize`） |
| Statistic 统计数值 | ✔ | `AntStatistic`（标题 + 数值 + 前后缀、`Precision`、`GroupSeparator`、`DecimalSeparator`、`IsLoading`、`ValueBrush`） |
| Table 表格 | ✔ | `AntTable : DataGrid`（默认 `large` 64/56，`middle` 52/48、`small` 40/40；`IsBordered`、`IsStriped`、`ShowHeader`、`ShowSelectionColumn` 全选联动、`ShowExpandColumn` + `RowDetailsTemplate`、`IsLoading` 遮罩、`EmptyText`；列附加属性 `ColumnAlign`/`ColumnEllipsis`/`ColumnHidden`/`ColumnFixed`/`ColumnMinWidth`；分页由 `AntPagination.PageChanged` 组合） |
| Tag 标签 | ✔ | `AntTag`（预设色/`CustomColor`、可关闭、`Icon`、`Size`）；`AntCheckableTag`（`IsChecked` 双向） |
| Timeline 时间轴 | ✔ | `AntTimeline`（`Mode` 左/右/交替、`IsReverse`、`Label`、`Pending`、单条 `Position`/`DotColor`/`Dot`） |
| Tooltip 文字提示 | ✔ | `AntTooltip`（深色气泡、`Placement` 12 向、`ShowArrow`、`Color`、`Delay`/`MouseLeaveDelay`、`IsOpen` 可控） |
| Tour 漫游引导 | ✔ | `AntTour`（分步浮层、`ShowMask`/`ShowIndicator`、步骤 `Cover`/`Placement`、上一步/下一步/完成/关闭回调） |
| Tree 树形控件 | ✔ | `AntTree : TreeView`（`IsCheckable`、`ShowLine`、`ShowIcon`/`Icon` 逐节点图标、`IsBlockNode`、`IsDraggable` 拖放排序、`IsLoadable`/`LoadNode` 异步加载、`SearchValue` 搜索过滤，节点模板读继承值） |

### 反馈（10）
| 组件 | 状态 | WPF 形态 |
| --- | --- | --- |
| Alert 警告提示 | ✔ | `AntAlert`（info/success/warning/error，`IsClosable`/`CloseText`、`Description`、`ShowIcon`、`Icon`、`Banner` 横幅、`Action` 右侧操作区） |
| Progress 进度条 | ✔ | `AntProgress`：`Type`（Line/Circle/Dashboard）、`Status`、`ShowInfo`、`StrokeWidth`/`StrokeColor`/`TrailColor`、`SuccessPercent`/`SuccessStrokeColor`、`Steps`+`StepsGap`、`Format`、`LineCap`、`Size`、`InfoType`/`InfoAlign`、`GapDegree`/`GapPosition`；圆环保留 `AntProgressRing`；另有 `AntScrollProgressRing`（`Progress` 0~1、`RingBrush`、`RingThickness`，适合滚动/下载进度这类轻量指示） |
| Spin 加载中 | ✔ | `AntSpin`（旋转指示 + `Tip` 文案 + `IsSpinning`、`SpinSize`（14/20/32）、`Delay` 延迟出现） |
| Skeleton 骨架屏 | ✔ | `AntSkeleton`（`Rows` 段落、`ShowAvatar`/`ShowTitle`、`AvatarSize`/`AvatarShape`、`TitleWidth`、`Round`、`IsActive` 动画、`Loading`+`Content` 切换真实内容） |
| Result 结果页 | ✔ | `AntResult`（`Status`：Info/Success/Warning/Error/NotFound/Forbidden/ServerError，`Title`/`SubTitle`/`Icon` 与内容区） |
| Message 全局提示 | ✔ | `MessageService`（Window 级浮层、顶部居中、堆叠、`Configure(top,maxCount)`、`icon`/`onClose`/`key` 替换、`CloseAll`） |
| Modal 对话框 | ✔ | `AntModal`（遮罩 + 卡片 + `Footer`，`ModalSize` 400/520/720、`ShowMask`、`CloseOnMaskClick`、`CloseOnEsc`、`ShowClose`） |
| Notification 通知 | ✔ | `NotificationService`（四角 `Placement`、`Configure(offset,maxCount)`、图标/标题/描述、`actionText`、`closable`、`onClose`、`CloseAll`、堆叠） |
| Drawer 抽屉 | ✔ | `AntDrawer`（四向 `Placement`、`DrawerSize` 320/378/736、`Extra`、`ShowMask`、`CloseOnMaskClick`、`CloseOnEsc`、页脚区） |
| Popconfirm 气泡确认 | ✔ | `AntPopconfirm`（点击弹出二次确认：`Title`/`Description`、`OkText`/`CancelText`、`Icon`、`ShowCancel`、`OkDanger`、`Placement`、`Confirmed`/`Canceled`） |
| Watermark 水印 | ✔ | `AntWatermark`（平铺文字水印：`WatermarkText`、字号、`WatermarkColor`、`WatermarkOpacity`、`WatermarkRotate`、`WatermarkGap`，不影响交互） |

### 其他（2）
| 组件 | 状态 | WPF 形态 |
| --- | --- | --- |
| Affix 固钉 | ✔ | `AntAffix`（`OffsetTop` 吸附阈值，滚动超过后固定内容且保留原占位） |
| BorderBeam 边框流光 | ✔ | `AntBorderBeam : Border`（`Color`/`ColorStops` 0~100 渐变、`Count` 多光束、`Items` 逐条配置、`Duration`、`LineWidth`、`Size`、`Outset`、`BeamOpacity`、`RespectReducedMotion`，支持非等比圆角，圆角与内容沿用 Border） |

### 仪表（2）
| 组件 | 状态 | WPF 形态 |
| --- | --- | --- |
| Gauge 圆形仪表 | ✔ | `AntGauge : FrameworkElement`（矢量绘制 270° 圆弧：`Value`/`Min`/`Max`、`StartAngle`/`SweepAngle`、`TrackBrush`/`ProgressBrush`/`NeedleBrush`、`TrackThickness`/`ProgressThickness`、`ShowTicks`/`TickCount`/`MinorTicks`、`ShowNeedle`/`ShowMarker`、`ValueFormat`/`Suffix`/`Title`、`AnimateValue` 缓动） |
| Clock 工业电子时钟 | ✔ | `AntIndustrialClock : FrameworkElement`（纯矢量七段数码管：`Live` 走时 / `Time` 静态时刻、`Is24Hour`、`ShowSeconds`/`ShowDate`/`ShowWeekday`、`BlinkColon`、`Caption` 铭牌、`AccentBrush` 管色 / `PanelBrush` 面板、`Glow` 辉光强度；段位先铺暗底 ghost 再叠亮段与辉光，宽度不足时整体等比收缩） |

## 3. 覆盖度结论

- 官方 **约 72** 个组件 → 本库 v0.1 **80 个可运行单元**（✔ 76 + 基础设施 4），`AntWindow` 主窗体归入「布局」分类，另设「仪表」分类承载 antd 未覆盖的数据可视化控件，覆盖通用、布局、导航、录入、展示、反馈、其他与仪表八类的骨干。
- 本轮已补齐 AutoComplete、TreeSelect、Mentions、Anchor、Affix、QRCode、Tour，并把 Masonry、InputNumber、Notification 从部分实现升级为完整实现。剩余缺口主要是依赖具体业务的重型表格筛选与图表类组件。
- 组件 API 命名统一采用 antd 的语义（`Variant`、`Size`、`Status`、`ItemsSource`），降低 Web 开发者迁移成本。











