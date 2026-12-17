# 图表组件工作列表（按 Ant Design Charts 官网左侧目录）

> 来源：`https://ant-design-charts.antgroup.com/components/plots/bar/` 左侧「图表组件」目录（AX 树抓取，2026-12-15）。
> 做法：每种图表先打开官网页面读结构 + 截图识别真实外观，再在 `src\AntDesign.Wpf\Controls\` 实现 WPF 全自绘控件，并在 Gallery「图表」页按「一级大类 + 二级子类」演示，编译 + `--snap` 截图后交用户验收。

## 一、统计图表（/components/plots/*）

| # | 官网组件 | WPF 控件 | 状态 | 对应文档章节 |
|---|---|---|---|---|
| 1 | Line 折线图 | `AntLineChart` | ✅ 已验收 | docs/09 第 1–10 章 |
| 2 | Column 柱状图 | `AntColumnChart` | ✅ 已验收 | docs/09 第 11 章 |
| 3 | Bar 条形图 | `AntBarChart` | ✅ 已验收 | docs/09 第 12 章 |
| 4 | Area 面积图 | `AntAreaChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 5 | Pie 饼图 | `AntPieChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 6 | DualAxes 双轴图 | `AntDualAxesChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 7 | Scatter 散点图 | `AntScatterChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 8 | WordCloud 词云图 | `AntWordCloud` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 9 | Funnel 漏斗图 | `AntFunnelChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 10 | Heatmap 热力图 | `AntHeatmap` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 11 | Histogram 直方图 | `AntHistogram` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 12 | Liquid 水波图 | `AntLiquid` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 13 | BidirectionalBar 对称条形图 | `AntBidirectionalBarChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 14 | Box 箱线图 | `AntBoxPlot` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 15 | Bullet 子弹图 | `AntBulletChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 16 | CirclePacking 捆绑图 | `AntCirclePacking` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 17 | Gauge 仪表盘 | `AntGauge`（库中原有控件，本轮在图表页演示） | ✅ 已演示 | docs/09 第 13 章 |
| 18 | Radar 雷达图 | `AntRadarChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 19 | Rose 玫瑰图 | `AntPieChart.Rose` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 20 | Sankey 桑基图 | `AntSankeyChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 21 | Stock 股票图 | `AntStockChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 22 | Sunburst 旭日图 | `AntSunburst` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 23 | Treemap 矩阵树图 | `AntTreemap` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 24 | Venn 韦恩图 | `AntVennChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 25 | Tiny 迷你图 | `AntTinyChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 26 | Violin 小提琴图 | `AntViolinPlot` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 27 | Waterfall 瀑布图 | `AntWaterfallChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |
| 28 | RadialBar 玉珏图 | `AntRadialBarChart` | ✅ 本轮实现（待验收） | docs/09 第 13 章 |

## 二、关系图（/components/graphs/*）

| # | 官网组件 | WPF 控件 | 状态 |
|---|---|---|---|
| 29 | MindMap 思维导图 | `AntMindMap` | ✅ 本轮实现（待验收） |
| 30 | Fishbone 鱼骨图 | `AntFishbone` | ✅ 本轮实现（待验收） |
| 31 | IndentedTree 缩进树图 | `AntIndentedTree` | ✅ 本轮实现（待验收） |
| 32 | Dendrogram 生态树图 | `AntDendrogram` | ✅ 本轮实现（待验收） |
| 33 | OrganizationChart 组织结构图 | `AntOrganizationChart` | ✅ 本轮实现（待验收） |
| 34 | FlowGraph 流程图 | `AntFlowGraph` | ✅ 本轮实现（待验收） |
| 35 | FlowDirectionGraph 流向图 | `AntFlowDirectionGraph` | ✅ 本轮实现（待验收） |
| 36 | NetworkGraph 网络图 | `AntNetworkGraph` | ✅ 本轮实现（待验收） |

## 三、地理可视化（/components/maps/*）

| # | 官网组件 | WPF 控件 | 状态 |
|---|---|---|---|
| 37 | DotMap 点地图 | `AntDotMap` | ⏳ |

## 四、场景案例（/components/examples/*，作为能力补到已有控件上）

| # | 官网案例 | 落点 | 状态 |
|---|---|---|---|
| 38 | 高级交互 | 折线框选过滤（已有）+ `AntComboChart` 图例筛选 | ✅ 本轮实现（待验收） |
| 39 | 图形标注 | `MarkLine` / `MarkArea` / `MarkPoint`（`AntComboChart`） | ✅ 本轮实现（待验收） |
| 40 | 交互 | 悬停十字线 + 汇总提示框 + 图例点击筛选 | ✅ 本轮实现（待验收） |
| 41 | 事件 | `ElementClick` / `PlotClick` | ✅ 本轮实现（待验收） |
| 42 | 复合视图 | 面积 + 柱 + 折线（左右双轴） | ✅ 本轮实现（待验收） |

## 五、使用文档

| # | 项 | 落点 | 状态 |
|---|---|---|---|
| 43 | 每个图表大类的用法示例（C# / XAML 双份） | `ChartUsageSamples` + `AppendUsageSamples` | ✅ 本轮实现（待验收） |

## 执行顺序

按目录顺序逐项推进：**Bar → Area → Pie → DualAxes → Scatter → …**。每完成一项：编译 → Gallery 新增二级子类演示 → 截图归档到 `docs/images/` → 文档追加章节 → README / 组件数同步 → 交用户验收后再进入下一项。
