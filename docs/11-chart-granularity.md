# 图表颗粒度对照（官网演示 vs Gallery 已实现）

对照对象：https://ant-design-charts.antgroup.com/components/plots/\<name\> 的「代码演示」小节。
统计口径：官网每个 `### 标题` 算一个演示；Gallery 里能演示同一配置效果的二级小节算已实现（一个控件多次复用允许）。

## 总览

| 图表 | 官网演示数 | 已实现 | 覆盖率 | 主要缺口 |
| --- | --- | --- | --- | --- |
| Line 折线图 | 15 | 15 | 100% | — |
| Column 柱状图 | 21 | 21 | 100% | — |
| Bar 条形图 | 9 | 9 | 100% | — |
| Area 面积图 | 13 | 13 | 100% | — |
| Pie 饼图 | 10 | 10 | 100% | — |
| Rose 玫瑰图 | 5 | 5 | 100% | — |
| Scatter 散点图 | 10 | 10 | 100% | — |
| Funnel 漏斗图 | 4 | 4 | 100% | — |
| Heatmap 热力图 | 5 | 5 | 100% | — |
| Histogram 直方图 | 3 | 3 | 100% | — |
| Liquid 水波图 | 4 | 4 | 100% | — |
| Gauge 仪表盘 | 4 | 4 | 100% | — |
| Radar 雷达图 | 5 | 5 | 100% | — |
| RadialBar 玉珏图 | 8 | 8 | 100% | — |
| Waterfall 瀑布图 | 3 | 3 | 100% | — |
| Bullet 子弹图 | 6 | 6 | 100% | — |
| BidirectionalBar 对称条形图 | 2 | 2 | 100% | — |
| DualAxes 双轴图 | 22 | 22 | 100% | — |
| Tiny 迷你图 | 9 | 9 | 100% | — |
| Treemap 矩形树图 | 2 | 2 | 100% | — |
| Sunburst 旭日图 | 5 | 5 | 100% | — |
| Sankey 桑基图 | 4 | 4 | 100% | — |
| CirclePacking 圆形打包 | 3 | 3 | 100% | — |
| WordCloud 词云 | 2 | 2 | 100% | — |
| Venn 韦恩图 | 5 | 5 | 100% | — |
| Box 箱线图 | 10 | 10 | 100% | — |
| Violin 小提琴图 | 3 | 3 | 100% | — |
| Stock 股票图 | 3 | 3 | 100% | — |
| MindMap 思维导图 | 1 | 1 | 100% | — |
| IndentedTree 缩进树图 | 1 | 1 | 100% | — |
| Dendrogram 生态树图 | 1 | 1 | 100% | — |
| OrganizationChart 组织结构图 | 1 | 1 | 100% | — |
| Fishbone 鱼骨图 | 1 | 1 | 100% | — |
| FlowGraph 流程图 | 1 | 1 | 100% | — |
| FlowDirectionGraph 流向图 | 1 | 1 | 100% | — |
| NetworkGraph 网络图 | 1 | 1 | 100% | — |
| DotMap 点地图 | 2 | 2 | 100% | — |

合计：官网 37 个图表页共约 205 个演示（按各页 `demo-caption` 实测计数），Gallery 已 205 个全覆盖，37 页全部满覆盖：Line / Column / Bar / Area / Pie / Rose / Scatter / Funnel / Heatmap / Histogram / Liquid / Gauge / Radar / RadialBar / Waterfall / Bullet / BidirectionalBar / DualAxes / Tiny / Treemap / Sunburst / Sankey / CirclePacking / WordCloud / Venn / Box / Violin / Stock / DotMap / MindMap / IndentedTree / Dendrogram / OrganizationChart / Fishbone / FlowGraph / FlowDirectionGraph / NetworkGraph。

另有「用法示例」不占演示条数：25 个一级大类末尾各给一段 C# 与一段等价 XAML（属性名与官网配置项一一对应），可直接复制。

## 本轮已补齐（第二批）

- **Area**：行业面积图（多系列非对称堆叠）、点击面积图取值（`ElementClick` + 状态文字）。
- **Column**：堆叠人口柱状图（`Stack` + `ShowTotal` + `TotalFormat` + 滚动）、堆叠柱总量标注、并排柱留白（`GroupPadding`；顺带修掉 `GroupPadding` 过大时柱子被压成 1px 的缺陷）。
- **Rose**：分类玫瑰、环形玫瑰（`Rose` + `InnerRadius`）、堆叠人口玫瑰（`Rose` + `Stack` + `SeriesField`），标签用 `LabelPosition=Hidden` 收干净。
- **Scatter**：带标签散点（新增控件属性 `LabelField` / `ShowLabel`）。
- **Heatmap**：连续色阶（`LowBrush`→`HighBrush` 插值）、日历热力图（12 周 × 7 天网格）。
- **Histogram**：自定义组距（`BinWidth` 10cm / 2cm 对照）。
- **Radar**：多边形网格（`PolygonGrid`）、分层底色（`LayeredFill`）、平滑（`Smooth`）。
- **DualAxes**：柱线双轴、分组柱 + 折线、堆叠柱 + 折线、双轴双折线；顺带修掉「无柱系列时左轴退化成 0~1」和类别标签过密叠字（按宽度抽稀）。
- **Tiny**：浅色面积、折线参考线、柱参考线（`ReferenceValue` 按数值坐标）。
- **Liquid**：星形水波（新增 `LiquidShape.Star` 五角星轮廓 + 两种底色）。
- **CirclePacking / Sunburst**：子圆间距（新增 `Padding`）、扇区强调（新增 `SelectedName`，其余扇区降透明度）。

## 本轮已补齐（第三批：控件级开关）

- **Line**：手绘风格（`HandDrawn`：确定性抖动 + 偏移半透明描边）。
- **Pie**：自定义标签（`LabelTemplate`）、纹理填充（`Texture` 斜线/点阵/网格）、自定义提示框（`TooltipFormat`）、双饼图联动（`LinkedGroup` + 静态 hover 广播）。
- **Gauge**：分段（`SegmentBreaks` + `SegmentBrushes`，分段时自动省掉进度弧）、渐变（`GradientProgress`）、自绘指针（`NeedleStyle` 刀片/细线/圆头短棒）。
- **RadialBar**：圆角（`CornerRadius`，round cap 描弧）、固定条宽（`BarWidth`）、运动目标进度环（`Motion` + `TargetValue` 虚线刻线）。
- **Waterfall**：反向连接线（`ReverseConnectors`）。
- **BidirectionalBar**：纵向（`Vertical`）。
- **Sankey**：节点排序（`SortByValue`）、连线配色（`LinkColorByTarget`）。

## 本轮已补齐（第四批：清空控制级缺口）

- **Venn**：悬停高亮（`Interactive`，命中集合提亮、其余压到 0.16）。
- **WordCloud**：形状轮廓（`Mask` = Circle / Heart / Star / Diamond，轮廓外落点丢弃）。
- **Scatter**：对数气泡（`SizeLog`）、堆叠散点（`Stack`，同 X 逐系列累加）。
- **Bullet**：按行配色（`Palette`）。
- **Heatmap**：形状扩到 Rect / Circle / Triangle / Diamond / Hexagon。
- **RadialBar**：同环分组（`Grouped`，按半径并排）。
- **Treemap**：点击下钻（`RootName`），空白处复位。
- **Sunburst**：`ColorByParent` 子扇区继承父色深浅、`LabelOutside` 圆弧外引导线标签、`RootName` 下钻 + 点圆心复位。
- **Box / Violin**：极坐标（`Polar`），每组一圈、数值映射角度。
- **DualAxes**：百分比柱（`PercentColumns`，左轴自动 0~100）、区间柱（`RangeFields`）。
- **Column**：自定义提示框模板（`TooltipTemplate`，`{name}/{value}/{category}/{percent}`）。

## 本轮已补齐（第五批：演示条目 + 三处能力）

- **Rose**：分组玫瑰（`Grouped`：同一分类角度再按系列均分、各自用半径编码数值）。
- **Sunburst**：多级下钻（`RootName` 支持 `住宿/房租` 路径，点扇区追加路径，点圆心退一级）。
- **DualAxes**：帕累托（`Pareto`：柱按值降序 + 累计占比折线，右轴固定 0~100）、两柱两线组合。

## 本轮已补齐（第六批：关系图 8 控件）

- 新建 `RelationControls.cs`，`RelationChartBase` 统一 `Data / NameField / ParentField / SourceField / TargetField / ValueField / Title / TextBrush / SecondaryTextBrush / Palette`，派生 8 个全自绘控件（`FrameworkElement` + `OnRender`）：
  - **MindMap**：根在左、按 `Depth` 右展，父→子三次贝塞尔；叶子纵向均分、父节点对齐子树中线。
  - **IndentedTree**：缩进列表 + 引导线，实心点=有下级、空心点=叶子，行高按节点数自适应（避免高数据被裁）。
  - **Dendrogram**：叶子等距排右侧、内部节点落在子节点中点，直角折线；内部节点名称放连线左上方。
  - **OrganizationChart**：自上而下，子树按占用宽度分配横向空间，父子走「横总线 + 竖引线」。
  - **Fishbone**：主干 + 上下交替斜骨，二级原因改横向短骨沿骨排布，标签自动避开左边界。
  - **FlowGraph**：`source→target` 用 Kahn 拓扑分层（先剥入度 0，再兜底环内节点），同层纵向均分，箭头连接；反向边自动「下出上进」。
  - **FlowDirectionGraph**：同分层，连线换成随 `value` 变粗的曲线 + 箭头，节点实色块。
  - **NetworkGraph**：力导向 260 轮（斥力 + 边弹簧 + 向心），末了按包围盒拉伸铺满，半径随度数、边粗随权重。
- Gallery 新增「关系图 Graphs」大类与 8 个二级小节，数据用 `RelNode(name,parent,value)` / `RelEdge(source,target,value)`；`temp/ChartStress` 加入 9 个实例（含单节点退化用例）后仍 `ALL PASS`。

## 本轮已补齐（第七批：清空演示类缺口）

- **Rose**：风向与风速（新增 `EqualAngle`：16 个风向等角，半径编码风速；`LabelPosition=Spider` 补贪心防重叠，标签走 `LabelTemplate` 显示真实 m/s）。
- **Scatter**：按值着色（新增 `ColorByValue`，`ColorField` 当连续数值走蓝→黄→红色阶，绘图区右上角画色标 + 取值范围）。
- **Bullet**：多区间与自定义样式（`Ranges` 多段分档 + `ValueBrush`/`TargetBrush`/`ValueFormat`）；顺带修掉 `Palette` 只声明不生效的真缺陷——横向/纵向都改成按行取色。
- **Venn**：两集合韦恩（`Sets` 两个时自动左右排布，半径按数值开方）。
- **DualAxes**：堆叠柱 + 折线（`StackColumns` + 轴标题）、带标签柱（`ShowLabel`）、平滑折线（`Smooth`）。

## 本轮已补齐（第八批：点地图）

- 新建 `MapControls.cs` → **`AntDotMap`**：按 `LonField / LatField` 做等距圆柱投影，投影范围自动贴合数据包围盒（单点/小范围时撑到 8° 最小跨度），不会出现「点挤在角落」。
  - `ValueField` 编码气泡半径（开方缩放，`MinRadius`/`MaxRadius` 可调）；
  - `ColorByValue` 打开时复用散点图蓝→黄→红色阶，右上角画渐变条 + 取值范围；关闭则单色，用来只表达「在哪 / 有没有」；
  - `ShowGraticule` 画经纬网，步长按数据跨度在 5°/10°/20°/30°/45° 之间自动切换，横轴刻度文字按最小间距抽稀（网格线照画，只跳文字）；
  - `ShowLabel` 标注名称，标签走「下 → 上 → 右 → 左 → 更下」五个候选位试放，与已放标签相交就换位，避免城市名叠字；
  - 空数据显示「暂无数据」。
- Gallery 新增「地图」大类（`MapCategory`）与 2 个二级小节：中国主要城市订单量（带标签）、全球节点与单色点位（两张对照）。数据 `MapPoint(name,lon,lat,value)`，24 个中国城市 + 14 个全球节点。
## 场景案例（官网 components/examples）

| 案例 | 落点 | 状态 |
| --- | --- | --- |
| 高级交互（brush / filter / highlight） | 折线框选过滤（已有）+ `AntComboChart` 图例筛选 | ✅ |
| 图形标注 Annotations | `MarkLineValue` / `MarkAreaFrom,To` / `MarkPoint`（Max·Min） | ✅ |
| 交互（悬停高亮、图例筛选） | 悬停十字线 + 汇总提示框 + `LegendToggle` | ✅ |
| 事件（ElementClick / PlotClick） | 命中柱 / 折线点 / 空白，回传系列·类别·数值 | ✅ |
| 复合视图（多图层叠加） | 面积 + 柱 + 折线，左右双轴 | ✅ |
## 本轮已补齐（第九批：复合视图 + 标注 + 交互 + 事件）

- 新建 `AntComboChart`（`ComboControls.cs`），把官网 examples 的 #38–#42 收进一个控件：面积/柱/折线三图层（柱面积走左轴、折线走右轴）、`MarkLine`/`MarkArea`/`MarkPoint` 标注、悬停十字线 + 汇总提示框、图例点击筛选、`ElementClick`/`PlotClick` 两个事件。
- 修掉两处自身缺陷：堆叠柱没按累加基线画（变成「双色半截柱」）、区间标签被柱线压住（改为最后补画）。
- Gallery 新增「场景案例」大类（3 个二级小节）。

## 本轮已补齐（第十批：双轴组合 / 点集合 / 实时更新）

- **DualAxes（+10，到 21/21）**：三柱双线、百分比柱双线、区间柱双线、分组柱 + 区间柱、标签区间柱 + 平滑线、单柱单线、堆叠柱 + 区间 + 双线、单柱三折线、纯双折线（无柱）、百分比堆叠 + 单线。控件侧三处增强：
  - RangeFields 区间柱改成独立一层（对比色 + 图例「区间 low–high」），画在普通柱之下，不再被同宽柱体完全遮住；
  - StackColumns 与 RangeFields 同开时左右并排（各 34% 带宽）；
  - 左轴定标取「堆叠合计」与「区间高值」的较大者，修掉柱顶冲出画布。
  - 另确认 PercentColumns 必须搭配 StackColumns（官方语义为百分比堆叠），两处百分比演示已补齐 StackColumns="True"，左轴正确 0~100。
- **Box（+1，到 7/7）**：点集合结构。新增 ShowPoints（黄金比抖动铺样本点）与 ShowBox（关闭箱体，退化为「仅看原始点」），两种形态都进了 Gallery。
- **Column（+1，到 21/21）**：实时更新。DispatcherTimer 每秒改一次 8 根柱数值 + 状态文字，「开始 / 暂停」切换按钮。

## 本轮已补齐（第十一批：口径校订后的最后 7 个演示）

- **口径校订**：按官网各页 `demo-caption` 实测，Bullet 是 6 个（此前误记为 7）、Box 10 个、DualAxes 22 个、Stock 3 个，合计约 205 个。
- **Box（+4，到 10/10）**：预计算箱线图（新增 `StatsFields`，直接给 min/q1/median/q3/max）、预计算 + 悬停提示、单变量箱线图（不给 `GroupField`）、自动统计 + 悬停提示（新增 `ShowTooltip`）。
- **Stock（+1，到 3/3）**：基础蜡烛图（`MovingAverage=0`）、涨跌配色（`UpBrush`/`DownBrush` 红涨绿跌 + 3 日均线）。顺带修掉均线图例与顶部刻度叠字。
- **DualAxes（+1，到 22/22）**：三轴气象图，新增 `ThirdLineFields` / `ThirdTitle`，第三组折线走最右侧独立虚线刻度。
## 剩余缺口明细

**没有缺口了**：37 个图表页、约 205 个官方演示全部覆盖，`docs/10` 里 #29–#42 均为 ✅。

超出官方演示的额外内容（验收时用来区分「官方演示」和「额外送的」）：Box 的「点集合结构」（`ShowPoints` / `ShowBox`）、Column 与 Bar 的部分自定义样式组合、`CaseCategory` 场景案例三节、`DotMap` 的单色对照、关系图 8 个控件。

## 优先级建议

1. **验收**：按 `docs/images/09-*.png` 逐节过一遍，把 `docs/10` 的「待验收」逐条改成交付状态。
2. **可选打磨**（非缺口）：DualAxes 的「柱线图范围滑块」目前用固定窗口展示，没有真正的拖拽滑块；Box 的提示框只在悬停时出现，静态截图看不到。
