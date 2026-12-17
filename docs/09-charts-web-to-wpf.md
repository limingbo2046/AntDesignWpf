# 九、图表（Charts）：从 Ant Design Charts 的 Web 设计思想转译到 WPF

> 来源文档：Ant Design Charts · 图表概览（`components/plots/overview`）。
> 本文不做 API 逐条翻译，而是把它背后的**架构思想**抽出来，再映射成本库可落地的 WPF 实现方案。
> 对标结论一句话：**Web 侧是"配置对象 + 自研布局算法 + Canvas 自绘"，WPF 侧应当变成"依赖属性 + MeasureOverride/ArrangeOverride + DrawingContext 自绘"。**

---

## 1. 先提炼：Web 侧到底有哪几个设计思想

读完原文，Ant Design Charts 的骨架可以归为六条：

**① 一切皆配置（config-as-API）**
整张图由**一个 options 对象**描述：数据、字段映射（`xField`）、组件开关、样式、事件回调全在里面。使用者不接触绘图过程，只提交一份声明。

**② 只有两类原子：组件（Component）与标记（Mark）**
- 组件负责"框"和"解释"：`title`、`axis`、`legend`、`scrollbar`、`slider`、`tooltip`、`label`
- 标记负责"画"：线、柱、点、文字、图片
- 2.0 的一个重要简化：**Annotation 不再是独立概念，标注就是一种标记**（Text/Image/Line 标记兼职做标注）。原子类型少了，组合能力反而强了。

**③ 四层盒模型（nested box model）**
`视图区域 View Area` → `绘制区域 Plot Area` → `主区域 Main Area` → `内容区域 Content Area`，四个区域之间依次用 `margin` / `padding` / `inset` 隔开：

```
contentWidth  = width  - paddingL - paddingR - marginL - marginR - insetL - insetR
contentHeight = height - paddingT - paddingB - marginT - marginB - insetT - insetB
```

- View→Plot 之间是 margin：视图自己的外圈留白
- Plot→Main 之间是 padding：**留给 title/legend/axis 这些组件占位的地方**
- Main→Content 之间是 inset：图形与组件的"呼吸间距"，散点图防重叠尤其用得上

**④ 布局即算法（layout-as-a-service）**
这是整套东西里最值得学的部分。`padding` 默认值是 `auto`，不是 0——引擎会去**问每个组件的实际尺寸**，按 `position`（top/bottom/left/right）分组，组内递归取最大子尺寸作父组尺寸，再累加 `crossPadding`（默认 12）得出真实 padding。
另外有一条**防挤压兜底**：无论怎么算，主区域（Main Area）至少要占绘制区域的 **1/4**，不够就把内边距等比缩小。
所以原文里那句"手动把 padding 设成 0，x 轴就显示不全了"——不是 bug，是你**关掉了自适应计算**。

**⑤ 声明式为主，命令式为辅**
日常更新走数据流（React `useState` 重渲染）；需要精细控制时，通过 `onReady` / `ref` 拿到 chart 实例，用 `changeData`、`downloadImage`、`toDataURL`、`on('element:click')` 这类命令式接口逃生。

**⑥ 样式扁平前缀化**
`viewStyle` 不是嵌套对象，而是 `viewFill` / `plotRadius` / `mainLineDash` / `contentShadowBlur` 这种"区域前缀 + 属性名"的扁平键。每个区域 13 个属性：半径、填充、填充透明度、描边、描边透明度、线宽、虚线、整体透明度、阴影色/模糊/XY 偏移、鼠标样式。
**这是 JS 没有类型系统时的妥协写法**，WPF 不该照抄（见 §6）。

---

## 2. 概念对照表（Web → WPF）

| Ant Design Charts（Web） | 本库 WPF 对应物 | 备注 |
|---|---|---|
| options 配置对象 | `ChartOptions`（VM）+ 一组依赖属性 | XAML 里直接写属性，绑定友好 |
| React 图表组件 `<Line />` | `AntLineChart : ChartBase : FrameworkElement` | 一个图表类，不是一个复合控件 |
| 组件 Component | `ChartComponent`（内部绘制单元，非 UIElement） | 只参与布局计算 + 绘制 |
| 标记 Mark | `IMark` 实现（直接 `DrawingContext.Draw*`） | **不要每个点建一个 Shape** |
| View / Plot / Main / Content | 一个自定义 `Panel` 内部算出的 4 个 `Rect` | 见 §3，不建议真嵌 4 层 |
| `margin` / `padding` / `inset` | `ChartMargin` / `ChartPadding` / `ChartInset` 依赖属性 | **不能复用 WPF 的 `Margin`/`Padding`**，语义反了 |
| 布局算法（动态计算 + 1/4 兜底） | `MeasureOverride` / `ArrangeOverride` | WPF 天生两遍布局，几乎是同构迁移 |
| `autoFit` | `Stretch` 对齐 + `double.NaN` 判断 | WPF 默认就自适应 |
| width 640 / height 480 | `Width`/`Height` 默认 `NaN`，`DesignWidth=640` | 显式宽高优先于自适应（同原文优先级） |
| 比例尺 / 位置通道 | 自定义 `Scale`（Linear/Band/Time） | 几何计算的核心中间层 |
| `tooltip`（DOM 浮层） | `Popup` / `Adorner` + 自研命中检测 | Web 靠 DOM 事件，WPF 要自己算 |
| `scrollbar` | 复用 `AntScrollBar` 样式 + `TranslateTransform` | 位移而非重建 |
| `slider` 缩略轴 | 自建 RangeSlider（双 Thumb + 迷你图） | WPF 无内置双滑块 |
| `changeData` | `Data` 依赖属性 / `ObservableCollection` | 带防抖合批 |
| `downloadImage` | `RenderTargetBitmap` + `PngBitmapEncoder` | 注意 DPI |
| `toDataURL` | 同上 → `Convert.ToBase64String` | |
| `onReady` / `ref` | `Loaded` 事件 + 控件自身暴露实例方法 | 无需额外 ref 机制 |
| `element:click` | 自定义 `RoutedEventArgs` + 冒泡路由事件 | WPF 这里比 Web 更规范 |
| CSS 变量 / 主题 token | `ResourceDictionary` + `DynamicResource` | 已有 `AntColor` 体系 |
| JS 无类型 → 扁平前缀属性 | 强类型 `ChartBoxStyle` 对象 | 见 §6 |

---

## 3. 四层盒模型 → 一个自定义 Panel

### 3.1 先明确一个坑：WPF 的 Margin 语义是反的

- AntV 的 `margin`：在**视图内部**，由图表引擎自己消费，切的是 View 和 Plot。
- WPF 的 `Margin`：在**控件外部**，由父容器（Grid/StackPanel）消费。

直接复用 `Margin` 会导致"引擎算一次 + 父布局再让一次"的双重留白。**必须另起名字**：`ChartMargin`、`ChartPadding`、`ChartInset`。

### 3.2 实现方式选型

| 方案 | 做法 | 评价 |
|---|---|---|
| A. 四层嵌套 FrameworkElement | View→Plot→Main→Content 各一个 `Decorator` | 直观，但 4 倍 Measure/Arrange 开销，样式串味 |
| B. 单 Panel + 四矩形 | 一个 `ChartPanel : Panel`，内部算出 4 个 Rect，子元素按 `ChartLayer` 附加属性归位 | **推荐**：一次布局算完，样式仍分成 4 个 `ChartBoxStyle` |
| C. 全自绘 | 面板只负责背景，组件全在 `OnRender` 里画 | 适合纯静态图，交互组件仍需 A/B |

本库走 B：**布局上扁平，语义上分层**。

### 3.3 布局算法转译（关键代码）

原文的"动态计算"落到 WPF，正好落在 Measure 阶段；"1/4 兜底"落在 Arrange 之前的尺寸裁决里。

```csharp
public class ChartPanel : Panel
{
    public static readonly DependencyProperty ChartMarginProperty = ...
    public static readonly DependencyProperty ChartPaddingProperty = ...   // NaN = auto
    public static readonly DependencyProperty ChartInsetProperty = ...     // 默认 0
    public static readonly DependencyProperty ViewStyleProperty = ...
    public static readonly DependencyProperty PlotStyleProperty = ...
    public static readonly DependencyProperty MainStyleProperty = ...
    public static readonly DependencyProperty ContentStyleProperty = ...

    const double DefaultMargin    = 16;   // 原文默认值
    const double DefaultCrossGap  = 12;   // crossPadding
    const double MinMainRatio     = 0.25; // 防挤压：主区域至少 1/4

    protected override Size MeasureOverride(Size availableSize)
    {
        var w = double.IsNaN(Width)  ? availableSize.Width  : Width;
        var h = double.IsNaN(Height) ? availableSize.Height : Height;

        foreach (UIElement child in InternalChildren)
        {
            var pos = GetPosition(child);       // Top/Bottom/Left/Right/Center
            // 注意：沿主轴给无限空间，沿交叉轴给当前可用尺寸
            child.Measure(pos is Top or Bottom
                ? new Size(w, double.PositiveInfinity)
                : new Size(double.PositiveInfinity, h));
        }

        _pad = ResolvePadding(w, h);            // auto → 按分组最大尺寸累加
        _plot = new Rect(_margin.Left, _margin.Top,
                         w - _margin.Left - _margin.Right,
                         h - _margin.Top  - _margin.Bottom);
        _main   = Deflate(_plot,   _pad);
        _inset  = ResolveInset();
        _content = Deflate(_main,  _inset);
        return new Size(w, h);
    }
}
```

**动态计算 padding**（把原文的规则直译）：

```csharp
Thickness ResolvePadding(double w, double h)
{
    // 1) 用户显式给了就听用户的，并彻底关闭自适应
    if (!double.IsNaN(ChartPadding.Left) /* 四向同理 */)
        return ChartPadding;

    // 2) 按 position 分组，组内取最大，组与组之间再累加 crossPadding
    double top = 0, bottom = 0, left = 0, right = 0;
    foreach (var g in GroupByPosition(InternalChildren))
    {
        double max = 0;
        foreach (var c in g.Items)
            max = Math.Max(max, g.IsHorizontal ? c.DesiredSize.Height
                                               : c.DesiredSize.Width);
        if (max > 0) max += DefaultCrossGap;

        switch (g.Position)
        {
            case Top:    top += max;    break;
            case Bottom: bottom += max; break;
            case Left:   left += max;   break;
            default:     right += max;  break;
        }
    }

    // 3) 坐标轴未显式设置 labelAutoHide 时，默认开启，避免溢出
    foreach (var ax in EnumerateAxes()) ax.LabelAutoHide ??= true;

    // 4) 防挤压兜底：主区域至少占绘制区域的 1/4
    return ApplyAntiSqueeze(w, h, new Thickness(left, top, right, bottom));
}
```

**防挤压公式**（原文语义：等比缩小内边距，优先保住主轴 1/4）：

```csharp
Thickness ApplyAntiSqueeze(double w, double h, Thickness pad)
{
    double plotW = w - ChartMargin.Left - ChartMargin.Right;
    double plotH = h - ChartMargin.Top  - ChartMargin.Bottom;

    double usedW = pad.Left + pad.Right;
    if (plotW - usedW < plotW * MinMainRatio && usedW > 0)
    {
        double k = plotW * (1 - MinMainRatio) / usedW;   // k < 1
        // 若某一侧是用户写死的，只压缩另一侧，避免固定值失效
        pad.Left  = double.IsNaN(ChartPadding.Left)  ? pad.Left  * k : pad.Left;
        pad.Right = double.IsNaN(ChartPadding.Right) ? pad.Right * k : pad.Right;
    }
    // 垂直方向同理
    return pad;
}
```

> 落地提醒：`ResolvePadding` 里读 `DesiredSize` 意味着**子组件必须先 Measure 完**，所以顺序是"先测子、再定 padding、最后 Arrange"。这条依赖顺序在 WPF 里是天然满足的，在 JS 里要手动编排——这是迁移中**变简单**的部分。

### 3.4 与 WPF 布局系统的三个差异

1. **两遍 vs 一遍**：WPF 的 Measure→Arrange 天然对应"先量组件、再摆位置"，不需要原文那套手动递归。但要防 `Measure(Infinity)` 让文字型组件返回 0 尺寸。
2. **`DesiredSize` 是缓存**：子组件 Measure 结果会缓存，改文字后必须 `InvalidateMeasure()`，否则 padding 停在旧值。这是 Web 里不存在的坑。
3. **文本测量很贵**：`FormattedText` 每次构造都有成本。轴标签/图例文字务必缓存 `(text, font, size) → width`，否则每帧都重新测量。

---

## 4. 组件层怎么落

| 组件 | 建议实现 | 理由 |
|---|---|---|
| `title` | `TextBlock` 子元素（走 Measure 占位） | 可选中、可无障碍，成本可接受 |
| `axis` | 自绘：轴线 + tick + 网格（`Pen`）+ 标签（缓存 `FormattedText`） | 刻度密集，控件化会爆 Visual 数量 |
| `legend`（分类） | 自绘 + 命中检测；或 `ItemsControl` 承载可点击项 | 需要点击筛选时控件化更省事 |
| `legend`（连续） | 渐变 `LinearGradientBrush` + 游标，整体自绘 | 无交互原子 |
| `scrollbar` | 复用 `AntScrollBar` 样式，绑到 value domain 并驱动 `TranslateTransform` | 不要重建图形，只平移视口 |
| `slider`（缩略轴） | 自建双 Thumb RangeSlider + 降采样迷你图 | 时间序列高频使用 |
| `tooltip` | `Popup`（`StaysOpen=true`、`Placement=Relative`）或 `Adorner` | `Popup` 能溢出窗口边界，`Adorner` 只在控件内 |
| `label`（数据标签） | 归入 `IMark` 的 Text 变体 | 呼应原文"标注即标记" |

**关于 tooltip 的革命性差异**：Web 里靠 DOM 节点天然带 hover 事件；WPF 自绘层是一整块，没有"元素级"事件，必须自己实现命中检测。建议按主轴做分桶（x→bucket），hover 时二分查找最近邻，再对阈值做判定；并对 `MouseMove` 做节流（WPF 的 `InvalidateVisual` 是异步合批的，高频触发会白白堆积）。

### 4.1 落地后的修正：tooltip 不用 `Popup`，改成自绘面板

上表给的 `Popup` 方案在真实实现里被否掉了，原因是三条需求它都满足不了：

1. **连续跟随**。文档里 AntV 的 tooltip 不是"吸附到数据点"，而是跟着光标位置连续平移，两点之间也一直显示。`Popup` 每帧改 `HorizontalOffset/VerticalOffset` 是在改独立窗口的位置，实测会出现掉帧与轻微漂移。
2. **上下自动翻转**。面板要按光标所处的上下空间决定放上方还是下方，这套判定和坐标轴、图例的布局是同一套坐标系，放在 `OnRender` 里算最自然。
3. **导出一致性**。`RenderTargetBitmap` 拍不到 `Popup`（独立窗口），自绘面板会一起进 PNG，截图即所见。

最终做法：面板就是一块 `DrawingContext` 画的圆角矩形 + 若干 `FormattedText`，位置用独立的 `DispatcherTimer`（16ms）做指数缓动，`current += (target - current) * k`，`k` 由 `TooltipFollowSpeed`（默认 0.32，约 120ms 收敛）控制，收敛到 0.4px 内自动停表。平滑来自缓动，不来自渲染频率。

```csharp
// 每帧：目标位置由鼠标 + 面板尺寸算出，当前位置缓动逼近
_tipX += (_tipTargetX - _tipX) * k;
_tipY += (_tipTargetY - _tipY) * k;

// 目标位置：右侧优先、放不下翻左；上方优先、放不下翻下；最后夹进控件边界
double x = p.X + 16;
if (x + _tipW > W - 6) x = p.X - 16 - _tipW;
double y = p.Y - _tipH - 12;
if (y < 6) y = p.Y + 16;
```

配套的两个细节：十字准星画在**光标的真实 x** 上（连续），数据点的高亮圆环仍然吸附到最近的点（离散）——两者分开，才既有"跟着手走"的顺滑，又有"取到哪个值"的确定。面板宽度量化到 8px 的整数倍，避免换点时数值位数变化带来的宽度抖动。

### 4.3 两种"没有现成 WPF 对应物"的线形

**变宽折线（trail）**。Web 端用 SVG 的 `stroke-width` 做不到逐点变宽，AntV 的做法是把它画成一个填充多边形。WPF 同理：`Pen` 的 `Thickness` 是常量，改不了逐段宽度，所以先把折线转成屏幕坐标点列，按 y 值归一化到 `[TrailMinWidth, TrailMaxWidth]` 求出每个顶点的半宽，再乘该点法线向两侧扩出，正向走一遍、反向走一遍围成闭合 `StreamGeometry`，最后 `DrawGeometry` 填充。

```csharp
half[i] = (minW + (maxW - minW) * t) / 2;      // t = (y - yMin) / (yMax - yMin)
normals[i] = 前后两段方向的平均 → 单位向量 → (-dy, dx)
ctx.BeginFigure(pts[0] + n0 * half[0], true, true);
正向 → 反向 → 闭合
```

关键在法线取"前后两段的平均方向"，否则拐角外侧会出现缺口（每段各算各的法线时夹角是张开的）。这个方法还能顺手兼容面积填充：面积仍按中轴线画，变宽的描边叠在上面。

**按系列线型**。Web 端 `style` 支持函数回调，参数是每条线的元信息；WPF 的依赖属性没法传委托，等价物是一个 `IDictionary` 从系列名映射到强类型对象：

```csharp
chart.SeriesStyle = new Dictionary<string, ChartSeriesStyle>
{
    ["目标值"] = new ChartSeriesStyle { Color = Colors.Orange, Dash = new DoubleCollection { 6, 4 } },
    ["去年同期"] = new ChartSeriesStyle { Dash = new DoubleCollection { 1, 3 }, Opacity = 0.85, Shape = LineShape.Smooth }
};
```

只填需要的项，未填的沿用图表级默认值（`null` 表示"不覆盖"），这样"整体统一、个别突出"的写法不用写两遍。字典在重建数据时应用一次即可，图例的示意线也一并按各自的线宽与虚线画出来，保证图例和图形一致。

### 4.4 最容易踩的坑：自绘控件只对"画过的像素"响应命中测试

`OnRender` 自绘的 `FrameworkElement` **不是**整块矩形都可点击。命中测试走的是渲染内容，两点之间、曲线上方的大片空白没有任何绘制指令，`HitTest` 直接返回 `null`，鼠标一进空白区 `MouseLeave` 就触发 —— 表现就是"面板只在点附近闪一下，两点之间就没有了"。

修法是渲染的第一行先铺一层全尺寸透明矩形：

```csharp
dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, ActualWidth, ActualHeight));
```

透明画刷仍然参与命中测试（`null` 画刷不参与），一行就把整个绘图面变成可响应区域。同理，`Panel` 需要 `Background="Transparent"` 才能收到事件，是同一个机制。悬停判定再统一收到"绘图区 + x 轴标签带"的横带范围内，横向全宽，边缘 x 夹取到绘图区，这样整条区间任意高度都能取到最近数据点的值。

### 4.5 框选过滤（brushFilter）的三个细节

Web 端 `interaction: { brushFilter: true }` 由 G2 的 brush 交互接管；WPF 自绘要自己实现，容易漏的是这三点：

1. **选区要先"压暗外面"**。只画一个半透明蓝框，用户分不清选的是哪一段；先把 `content` 内选区左右两侧各铺一层极淡黑（alpha ≈ 22），再画选区内浅蓝 + 虚线边框，语义才成立。
2. **松开后纵轴要重算**。brush 的本质是"过滤数据"，横轴缩放到选区之后，如果纵轴还沿用全局量程，曲线会缩成一条扁线，看着像坏了。`ComputeYDomain` 里按 `_filterMin.._filterMax` 跳过区间外的点即可。
3. **复位状态要可见**。双击复位是隐式操作，用户不一定知道，所以过滤生效后画一条「已框选 · 双击恢复」的提示条，并让它可点击；同时暴露 `ResetXFilter()` 与 `XRangeChanged`，宿主想自己放按钮时直接调即可。

另外拖选期间要 `HideTooltip()`，否则十字准星和选区叠在一起会糊。

### 4.6 点击取值（plot:click / getDataByXY）

原文的写法是：

```js
chart.on('plot:click', (e) => {
  const { x, y } = e;                       // 画布坐标
  const data = chart.getDataByXY({ x, y }, { shared: true });
});
```

两件事要分清：**画布坐标 → 数据域坐标**是一次逆映射（`InverseX`），**数据域坐标 → 最近的数据点**是另一次离散吸附（`FindNearest`）。`shared: true` 的含义是这个吸附只做在横轴上，纵轴交给每个系列各自去取，所以一次点击能拿到"同一横轴位置上所有系列的值"。

WPF 侧对应三个口子：

1. `ElementClick` 路由事件 + `ChartClickEventArgs`（`X` / `XLabel` / `Points` / `Item` / `Position`），事件里同时给出数据域坐标和原始点击位置，方便回传给下面的函数式接口。
2. `GetDataAt(Point position, bool shared = true)`，即 `getDataByXY` 的直接对应；`shared=false` 时只返回离该位置最近的单个点。已有的 `GetDataByX(double)` 是只给横轴值的简化版。
3. 点击后要在图上留痕，否则"取到值"只体现在外部文字里。`DrawPinned` 画三样：鼠标横轴位置的竖线、各系列在**真实数据位置**的实心点（不能画在光标 x 上，否则点会飘在曲线外面）、顶部当前刻度标签。
4. 数值本身也要当场看到，而不是只输出到图外的结果区。官方示例点击处会浮出数据面板，所以把悬停面板的绘制抽成 `DrawTooltipBox(dc, rect, title, rows)`，悬停与点击共用同一套排版：`PinTooltip` 在点击点旁算一次落点（`ComputeBoxOrigin`：右侧优先、放不下翻左侧；上方优先、放不下翻下方）并固定住，不跟鼠标移动。显示优先级是「悬停面板 > 点击面板」——鼠标离开绘图区、悬停面板隐藏时，点击面板仍在，这样点击结果不会一闪就没；再次点击或数据变化（`Rebuild`）才替换掉。

类别轴还有个坑：任意 x 逆映射出来是 4.54 这种小数，直接格式化会显示"4.54"。要在 `FormatX` 里先 `Math.Round` 再查分类名，并让点击落点也吸附到整数，竖线才会正对刻度。

### 4.7 跨过缺失值（connectNulls）

原文的配置是个对象而不是布尔值：

```js
connectNulls: { connect: true, connectStroke: '#aaa' }
```

`connect: true` 决定"断口两端连不连"，`connectStroke` 决定这条连接段画成什么颜色——本质是**把"推断出来的那一段"和真实数据段区分开**。WPF 侧对应：

- `ConnectNulls`（bool）→ `connect`
- `ConnectStroke`（Brush，默认 `#AAAAAA`）→ `connectStroke`
- `ConnectDash`（DoubleCollection，默认 null 即实线）→ 想强调"这是插值段"时加虚

实现上两个细节：

1. **断口判定要按"中间隔着 gap 点"来算，不是按"值是否为 NaN"逐个点判断**。逐点判断只能处理 3 个点连续缺失的情况；中间隔了几个合法点再缺失，也得判断两端之间有没有 gap 点（`HasGapBetween`）。
2. **首尾缺失不该有连接段**。开头就缺、或结尾缺时没有"两端有效点"，连接段自然不画——遍历时只在两个非 gap 点之间判断即可，天然满足。

面积图是另一套语义：`Area` 填充本来就把非 gap 点连成一条面，缺失处不会在地基线上留洞，所以面积不需要额外的连接段。

### 4.8 同色多折线（colorField 写常量颜色）

```js
{ xField: 'date', yField: 'unemployment', colorField: 'steelblue', seriesField: 'division' }
```

`colorField` 在这里不是字段名，而是一个**色值**。Web 端的语义是：通道绑定的值如果是常量就当作常量色，系列数由 `seriesField` 决定。WPF 侧分两步落地：

1. 先判断 `ColorField` 到底是颜色还是字段（`ColorConverter.ConvertFromString` 能解析就是颜色），是颜色时**不要**再拿它当分组键——否则每条数据的 key 都等于色值字符串，全并成一条。
2. 颜色从调色板换成这个常量：`LineColor`（Brush）直接覆盖调色板，等价于 `colorField: '#5B8FF9'`。

容易踩的坑：同色之后**分组必须另有来源**。示例里如果 `SeriesField` 写错（比如写成数据里不存在的字段名），取到的 key 全是空串，28 条数据会并成 1 条线，画出来是几个竖直的"柱子"——看着像渲染坏了，其实是分组失败。图例此时只有一项，可以作为判断信号。

### 4.9 指数归一化（normalize）

```js
{ yField: 'Close', colorField: 'Symbol',
  normalize: { basis: 'first', groupBy: 'color' },
  scale: { y: { type: 'log' } } }
```

指数点位差着量级（三千 vs 两万），直接同图绘制只会得到几条平行线，看不出谁涨得好。`normalize` 做的是**每个系列各自除以自己的基准点**，于是所有线都从同一个起点出发，纵轴从"点位"变成"相对涨跌"。

WPF 侧：

- `Normalize`（bool）→ `normalize`
- `NormalizeBasis`（`ChartNormalizeBasis`：First / Last / Max / Min / Mean）→ `basis`
- `groupBy: 'color'` 在这里是"按系列各自归一化"，我们的实现天然按系列做，无需额外配置

落地要点：

1. **归一化必须在排序之后、算纵轴量程之前**。顺序错了要么基准点取错（数据没按 x 排序时"第一点"不是最左点），要么量程还是原始点位的。
2. 结果统一乘 100，让"起点 = 100、+19%"这种读法成立；原值除完是 1.19，读起来不如 119 直观。
3. **基准为 0 或 NaN 要跳过**，否则整条线会变成 0 或 Infinity，整张图上只剩一条贴着底的直线。

原文还叠了 `scale: { y: { type: 'log' } }`。对数轴是比例尺的能力，与归一化正交；归一化后数据落在 80–140 区间，线性轴已经够用，所以控件暂未引入对数轴。

### 4.10 折线按天气分色（区段着色）

一条线里颜色随分类变化。Web 端是给 line 标记绑 `color` 通道，值是逐点的分类（天气），G2 按相邻点的分类把一条几何拆成多段分别描边。

WPF 自绘的要害是**一条线不再是一个 `StreamGeometry`**，而是逐段 `DrawLine`：

- `SegmentField`（string）：区段分类字段，一段的颜色取**起点**那个点的分类。
- `SegmentColors`（IDictionary：分类 → 颜色）：等价 `scale.color.range`，不给就按分类出现顺序取调色板。
- 图例语义要跟着换：不再是"每条线一个色块"，而是"每种天气一个色块"，所以有 `SegmentField` 时图例走分类列表，并且不再参与点击切换系列。

两个取舍：

1. **平滑曲线 + 区段着色会退化成直线段拼接**。逐段换色时每段是独立笔触，贝塞尔跨段拼接会在交界处出现颜色接缝，反而更难看，所以这种情况按直线段画。
2. 面积填充仍按整条系列一种色。区段着色只作用在描边上，否则一条曲线下方的填充会被切成多块，视觉上像数据断开了。

### 4.11 折线阈值分色（threshold）

```js
color: { type: 'threshold', domain: [55], range: ['black', 'red'] }
```

阈值是**按数值通道**分色，和按分类分色的区别在于：值本身是连续的，超过 55 的那一段必须**在交点处断开**，否则红线会整段盖住一段明确有低于阈值部分的折线。

实现要点：

- 遍历每段 (a, b)：两端同侧 → 整段一种色；两端异侧 → 按 `f = (t - a.y) / (b.y - a.y)` 求交点，拆成两截分别描边。这样红蓝交界正好压在阈值线上。
- 和按分类分色一样，逐段描边意味着平滑曲线要退化成直线段。
- 阈值参考线（`ShowThresholdLine`）建议默认画：虚线 + 左侧标数值，读者才知道红色是从哪儿开始的。参考线用同一套阈值色，视觉上才归为"同一件事"。

### 4.12 折线末端文字标注（label.selector: 'last'）

```js
label: { text: 'Symbol', selector: 'last', style: { fontSize: 10 } }
```

这条是"把图例挪到线尾"：读者顺着线走到底就看见名字，不用在图例和线之间来回找。WPF 侧 `ShowEndLabel` 早就有，这次补齐了可配置项：

- `EndLabelField`（string，空 = 系列名）→ `label.text`，填别的字段就改成写"最后一点的数值"。
- `EndLabelFontSize`（默认 11）→ `style.fontSize`。
- `EndLabelColor`（空 = 跟随系列色）→ 想让所有标注统一成文字色时用。

**必须处理的是重叠**：几条线在末端常常挤在一起，逐条画文字会直接叠成一团。做法是先收集所有末端点，按 y 排序后依次下推（`y = max(y, 上一段底部 + 2)`），再夹在绘图区内。这个"让位"逻辑只对末端标注生效，不影响其他文字。

### 4.13 范围滑块（slider.x）

```js
slider: { x: true }
```

滑块是"另一套比例尺"：轨道覆盖**完整**的 x 区间，主图只显示窗口内的那一段。所以控件里要同时存在两个区间——`_xFullMin/_xFullMax`（轨道用）和 `_filterMin/_filterMax`（主图用）。

落地要点：

1. **纵轴要跟着重算**。滑块只改横轴窗口，但如果纵轴还按全量数据定标，放大后曲线会贴着底，看不出细节。
2. **窗口到底就等于没过滤**。两端被拖到轨道尽头时必须把 `_filterMin/_filterMax` 清成 null，否则会留下一个"全选却显示已过滤"的中间态。
3. **轨道要单独占高度**。它画在 x 轴标签下面，得先给底部 padding 加上 `SliderHeight`，否则会压住刻度；同时悬停判定带要在滑块上方截断，不然拖动滑块时会弹出数据面板。
4. 轨道里的缩略折线**画两遍**而不是靠遮罩：全区间先以 `0.28` 透明度打底，窗口内再用 `PushClip` 裁剪后重画一遍实色。早期用"窗口外压白 alpha=200"的遮罩法，白片会把轨道底色和外段折线一起糊掉，看上去像缺了一段；裁剪法能保留"整条曲线都在、只有窗口内清晰"的聚焦感。
5. 窗口本身是 `#5B8FF9` alpha≈26 的填充 + 半透明描边，**两端日期标签画在窗口内侧**（左端 `x1+14` 起、右端右对齐到 `x2-14`，正好让开把手）；窗口太窄时整体不画标签，否则会溢出到轨道外。
6. 把手是 `12×26` 的白色圆角块 + 三道横线抓握纹，垂直居中于轨道，比窗口边框粗一档，视觉上压住窗口边缘；命中测试用的仍是中心 x 两侧的容差区，不依赖视觉宽度。

### 4.14 图上标注（annotations）

原文在末端标注的示例里还叠了一层事件说明：一段灰底文字，用细引线指向峰值点。这是 `annotations` 配置，和"折线自己带出来的文字"是两件事——末端标注由数据驱动（每条线自然有一个末端），标注由**人指定的数据位置**驱动。

WPF 侧不去解析配置树，改成给一个强类型列表：

```csharp
chart.Annotations = new List<ChartAnnotation>
{
    new ChartAnnotation { X = peak.ToOADate(), Y = peakValue, Text = "2017-05 受比特币影响, blockchain" }
};
```

`ChartAnnotation` 只有 `X` / `Y` / `Text` / `Background` / `Foreground` 五个字段。落地的几个取舍：

1. **X 用的是数据域值，不是像素**。类别轴填序号、时间轴填 `DateTime.ToOADate()`、数值轴填数值——和折线走同一个 `XPos`，所以拖滑块、框选聚焦时标注自动跟着走，不需要额外同步逻辑。
2. **`Y` 可空**。为空时贴在绘图区顶部，对应"只标时间点、不标数值"的用法；有值时落到真实数据点，并在落点画一个 3px 小圆。
3. **位置是"算一次"而不是"布局约束"**。默认放落点左上方（`x - 宽 - 16`、`y - 高 - 22`），左侧放不下翻右侧、上方放不下翻下方，最后整体夹进 `content`。没有做多标注之间的避让——真要密集标注，应该由调用方错开 `Y` 或改用末端标注，控件不猜用户的意图。
4. **归到标注层绘制**，在折线、末端标注之后，tooltip 与十字准星之前，所以悬停面板永远盖在标注上。

---

## 5. 数据更新：从"重渲染"到"增量重算"

原文给了两条路：React `useState` 重渲染（配 `React.memo` 防二次渲染）、`changeData` 命令式更新。WPF 对应的是"绑定 + 增量"，但关键在于**分层缓存**：

```
Data ──①→ Scale(domain/range) ──②→ Geometry(点坐标/路径) ──③→ Draw
```

- 只改样式（颜色、线宽）：跳到 ③，`InvalidateVisual()` 即可，不重算几何。
- 只改数据、domain 不变：跳过 ①，重跑 ②。
- 数据与 domain 都变：① ② ③ 全跑。

对齐 Web 的性能经验：

1. **一万个点不要建一万个 `Shape`**。每个 `Shape` 都是独立 `Visual`，布局/命中/渲染全会爆。用 `StreamGeometry` + 一次 `DrawingContext.DrawGeometry`，或 `DrawingVisual` + `RenderOpen()`。
2. **`ObservableCollection` 必须合批**。连续 `Add` 会触发 N 次刷新，用 `Dispatcher.BeginInvoke(DispatcherPriority.Render, ...)` 在渲染优先级合并成一次。
3. **动画是 WPF 的加分项**：数据变化时用 `DoubleAnimation` 插值几何（y 值过渡），Web 侧要自己接 tween；这里不必"对齐"，直接用更强的能力。

---

## 6. 样式模型：扁平前缀 → 强类型对象

原文的 `viewFill` / `plotRadius` / `contentShadowBlur` 是**没有类型系统时的写法**：用一个扁平键换掉嵌套对象，省掉类型声明。WPF 有完整类型系统，照抄只会让 XAML 变丑。

建议改为四个同类型 DP：

```csharp
public class ChartBoxStyle : DependencyObject
{
    public CornerRadius Radius          { get; set; }
    public Brush        Fill            { get; set; }
    public double       FillOpacity     { get; set; } = 1;
    public Brush        Stroke          { get; set; }
    public double       StrokeThickness { get; set; }
    public DoubleCollection Dash        { get; set; }   // → Pen.DashStyle
    public double       Opacity         { get; set; } = 1;
    public DropShadowEffect Shadow      { get; set; }
    public Cursor       Cursor          { get; set; }   // 不是 string
}

// ChartPanel 上
public ChartBoxStyle ViewStyle    { get; set; }  // 视图区域
public ChartBoxStyle PlotStyle    { get; set; }  // 绘制区域
public ChartBoxStyle MainStyle    { get; set; }  // 主区域
public ChartBoxStyle ContentStyle { get; set; }  // 内容区域
```

三个转译细节：

- **`cursor: 'pointer'` → `Cursor` 类型**。Web 是字符串，WPF 是 `System.Windows.Input.Cursor`。为 XAML 写法友好，可再加一个 `CursorKind` 枚举 + 转换器。
- **`lineDash: [4,2]` → `DoubleCollection`**，直接喂给 `Pen.DashStyle`。
- **`shadowBlur/Offset` → `DropShadowEffect`**。注意 `Effect` 每个都要离屏渲染，静态样式请 `Freeze()`；四个区域同时带阴影在低端机上是可见的性能损失。
- 未显式赋值的属性回退到 `ResourceDictionary` 里的 `AntChart.*` token，这样暗色主题只需换字典。

---

## 7. 实例 API 与导出

```csharp
public class ChartBase : FrameworkElement
{
    // 对应 onReady / ref
    public event EventHandler<ChartReadyEventArgs> Ready;   // 在 Loaded 后触发

    // 对应 changeData
    public IEnumerable Data { get; set; }

    // 对应 element:click（WPF 用路由事件，比 Web 更规范）
    public static readonly RoutedEvent ElementClickEvent = ...;
}
```

导出实现要点：

```csharp
public void DownloadImage(string name, double scale = 1.0)
{
    Measure(new Size(ActualWidth, ActualHeight));   // 必须先量
    Arrange(new Rect(0, 0, ActualWidth, ActualHeight));

    var bmp = new RenderTargetBitmap(
        (int)(ActualWidth  * scale), (int)(ActualHeight * scale),
        96 * scale, 96 * scale, PixelFormats.Pbgra32);
    bmp.Render(this);

    var enc = new PngBitmapEncoder();
    enc.Frames.Add(BitmapFrame.Create(bmp));
    using var fs = File.Create(name + ".png");
    enc.Save(fs);
}
```

`toDataURL` 的等价物：把 `MemoryStream` 内容 `Convert.ToBase64String` 即可。要注意 **`RenderTargetBitmap` 拿不到 `Popup` 里的 tooltip**（Popup 是独立窗口），这是"截图效果与屏幕不一致"最常见的原因。

---

## 8. 差异与风险清单

| 维度 | Web（Ant Design Charts） | WPF | 转译时要做的判断 |
|---|---|---|---|
| 绘制 | Canvas 2D | `DrawingContext` / `DrawingVisual` | 几何 API 高度相似，几乎可逐条翻译 |
| 坐标系 | 左上原点、y 向下 | 同 | 无差异 |
| 布局 | 引擎自算一遍 | Measure/Arrange 两遍 | 迁移变简单，但注意 Measure 缓存 |
| 文本 | `ctx.measureText` | `FormattedText` | 必须缓存，否则明显卡顿 |
| 事件 | DOM 冒泡 | 路由事件 / 自绘命中检测 | 自绘部分要自己实现 hit test |
| 溢出裁剪 | `overflow: hidden` | `Clip` / `ClipToBounds` | 组件画在 padding 区，务必 `Clip` 到 Plot |
| 动画 | 手写 tween | `DoubleAnimation` / 依赖属性 | 直接用 WPF 能力，不必对齐 |
| 主题 | CSS 变量 | `ResourceDictionary` + `DynamicResource` | 已有 token 体系，复用之 |
| 无障碍 | ARIA | `AutomationPeer` | 图表建议提供摘要文本，而非逐元素 |
| 打印/导出 | `toDataURL` | `RenderTargetBitmap` / `XpsDocument` | 导出矢量用 `XpsDocument` 更清晰 |

**最容易翻车的三处**：

1. 复用 WPF `Margin`/`Padding` 做图表边距 → 双重留白（§3.1）
2. 每个数据点建 `Shape` → 上千点即卡死（§5）
3. `InvalidateVisual` 与鼠标事件频率不同步 → tooltip 抖动（§4）

---

## 9. 建议的类骨架

```csharp
namespace AntDesign.Wpf.Charts
{
    // 布局与绘制的宿主，承载四层区域
    public class ChartPanel : Panel { /* Measure/Arrange/OnRender，见 §3.3 */ }

    // 图表基类：数据、更新、导出、事件
    public abstract class ChartBase : ChartPanel
    {
        public IEnumerable Data { get; set; }
        public ChartBoxStyle ViewStyle { get; set; }
        // …PlotStyle / MainStyle / ContentStyle
        public abstract IReadOnlyList<ChartComponent> Components { get; }
        public abstract IReadOnlyList<IMark> Marks { get; }
        protected abstract void BuildScales();
        protected abstract void UpdateGeometry();
    }

    // 组件：只描述"我要多大"和"我怎么画"
    public abstract class ChartComponent
    {
        public ChartPosition Position { get; set; }   // Top/Bottom/Left/Right/Center
        public abstract Size Measure(Size available, ChartContext ctx);
        public abstract void Render(DrawingContext dc, Rect bounds, ChartContext ctx);
        public bool? LabelAutoHide { get; set; }
    }

    public interface IMark
    {
        void Render(DrawingContext dc, Rect content, ChartContext ctx);
    }

    // 具体图表
    public class AntLineChart : ChartBase { }
    public class AntColumnChart : ChartBase { }
}
```

---

## 10. 落地顺序

1. `ChartPanel` 四层布局 + 背景绘制 + `ChartBoxStyle`（不接数据，先用色块验收四层矩形对不对）
2. `Scale`（Linear / Band / Time）+ `AxisComponent` + 静态折线 `LineMark`
3. 命中检测 + `Popup` tooltip
4. `LegendComponent`（分类）
5. 数据增量更新 + 过渡动画
6. `scrollbar` / `slider`（缩略轴）
7. 导出（图片 / Base64）
8. 横向铺开其余 mark（column / area / pie / gauge）
---

## 11. 柱状图（Column）：从 Web 配置到 WPF 控件

拉取 `https://ant-design-charts.antgroup.com/components/plots/column/` 的目录与配置表后，柱状图这一页共 21 个演示 + 5 张配置表（概览 / Stack / Group / ConversionTag / MarkBackground）。按"能力"归类，需要落地的东西其实只有八类：

| Web 能力 | 对应配置 | WPF 落地 |
| --- | --- | --- |
| 基础柱、类别轴 | `xField` / `yField` | `XField` / `YField`，类别顺序取数据出现顺序 |
| 并排分组 | `seriesField`（group 默认） | `SeriesField` + `Stack=false` |
| 堆叠 / 百分比堆叠 | `stack` / `percent` | `Stack` / `Percent` |
| 柱宽、组内间距、最小高度 | `style.maxWidth`、`scale.x.padding`、FAQ 片段 | `MaxColumnWidth` / `GroupPadding` / `ColumnWidthRatio` / `MinColumnHeight` |
| 背景柱 | `markBackground` | `ShowBackground` + `BackgroundValue` |
| 按值着色 | `style.fill` 回调 / `colorField` + `scale.color.range` | `ValueColors`（按值插值取色）/ `ColumnFill`（常量色） |
| 区间柱 | `yField: ['start','end']` | `Y1Field` |
| 数值标签、总量标注、转化率、连接带 | `label` / `conversionTag` / 堆叠连接带 | `ShowLabel` / `ShowTotal` / `ConversionTag` / `StackBand` |
| 区间标注 | `annotations`（band） | `BandAnnotations`（按类别序号框区间） |
| 滑块 / 横向滚动 | `slider.x` / `scrollbar.x` | `ShowSlider` / `ShowScrollbar` + `VisibleCount` |
| 点击、方法 | `plot:click` / `changeData` / `downloadImage` | `ElementClick` / `ChangeData` / `DownloadImage` / `ToDataUrl` |

### 11.1 与折线图的关键差异：横轴是 band 而不是连续刻度

折线图的横轴是连续坐标，任意 x 都能逆映射出一个数据值；柱状图的横轴是**类别带（band）**：宽度平均分给类别，每根柱只占带内的一段。这决定了三件事：

1. 命中测试按带算：`floor((x - plot.Left) / band + winStart)` 直接得到类别序号，不需要找最近点，也没有"两点之间"的插值语义。
2. `ColumnWidthRatio` 管的是"整组柱占一个带宽的比例"，`MaxColumnWidth` 再对像素宽度封顶；两者相乘后的结果才是真实柱宽。类别很少时不封顶，柱子会胖到失真，这就是 Web 端要专门提供"柱宽上限"演示的原因。
3. 组内间距是**绝对像素先用、比例兜底**：先算 `gap = band * GroupPadding`，再看 `totalW = min(bandW, band - gap*(n+1))`，避免类别多、系列也多时算出负宽度。

### 11.2 堆叠与百分比：一次遍历、两次基准

堆叠段的位置依赖"前面所有段的累计"，所以不能按系列循环，只能按类别循环，再在类别内累加。百分比模式把同样的累加换成"当前值 ÷ 本类总量 × 100"，并且把纵轴强制成 0~100——不是把数据改小，而是改绘制时的分母，这样 tooltip 里仍能给出原始数值。

`StackBand`（连接带）用的是相邻两类同一段的四角：`(x_i + w/2, base+value)`、`(x_{i+1} - w/2, base+value)`、`(x_{i+1} - w/2, base)`、`(x_i + w/2, base)`，填 16% 透明度的系列色。它是"辅助追踪构成变化"的图层，所以画在柱之后、标签之前。

### 11.3 背景柱是图层而不是样式

Web 端把 `markBackground` 描述成"放置在底层的另一个 Column"，这个说法值得照抄：WPF 里它就是先画的一根满高柱（高度取 `BackgroundValue`，缺省取纵轴上限），再在上面画真实柱。这样"完成度"的语义天然成立，也不需要在真实柱上做任何渐变。

### 11.4 滑块与滚动：同一个窗口，两种驱动力

`slider` 和 `scrollbar` 在 Web 端是两个组件，但本质是同一个"类别窗口"（`_winStart` / `_winSize`）的两种操作方式：滑块靠拖窗口和两侧把手改**起止**，滚动靠滚轮和拖滑块改**位置**。所以控件内部只维护一份窗口状态，纵轴按窗口内数据重算（不然一聚焦柱子就贴底），画的时候各自只负责自己的那条轨道。

一个容易漏的细节：窗口内的横轴标签要按带居中并对超宽文字做截断，否则类别多时标签会互相压住——这跟折线图用 `PickTimeStep` 抽稀是不同思路，类别轴的解法是"必要时少写字"，不是"少画刻度"。

### 11.5 三个"视觉噱头"的落地方式

这三项一开始被按收益排到后面，实际做下来难点都不在视觉，而在"图怎么进自绘图层"：

- **图片图例**：`SeriesImages` 是"系列名 → 图片"的字典，值可以是 `ImageSource`，也可以是路径/URI。图例绘制时先取图，拿到就画 16×16 图，拿不到退回 10×10 色块——**宽度按 marker 实际宽度推进**（`markerW + 4 + ft.Width + 18`），否则图文会重叠。系列隐藏时图片整体降透明度到 0.3。
- **立体柱**：官网示例是正视等轴测的长方体，不是"往右上斜一块"的斜投影——正面竖棱在柱子正中，左右两个侧面从竖棱分别向后上方收，顶面是一块菱形，底边在基线处也收成一个向下的尖角。`DrawBar` 是所有柱的唯一出口：平面模式画圆角矩形；`ThreeD` 时画左侧面（原色）、右侧面（压暗 7%）、顶面菱形（提亮 22%），再用提亮 35% 的细线勾出正面竖棱。进深 `h = clamp(ThreeDDepth, 1, w*0.25)`，菱形左右角与柱同宽，所以横向不需要额外留白；布局上只需 `plot.Height -= h` 给最高柱的顶面让位，裁剪矩形上下各放宽 `h`，数值标签相应上移 `h`。
- **带图标的轴标签**：`FormattedText` 不能内联图片，所以改成两次绘制——先 `DrawImage` 打 14×14 图标，再从 `left+17` 画文字，而 `left` 由 **图标 + 间距 + 文字宽度作为整体**在类别带里居中算出来。图标来源有两个：`AxisIcons[类别名]`，或 `AxisIconField` 指定数据行的图片字段（后者优先）。

图片统一走 `ResolveImage`：`ImageSource` 直接用；字符串按本地路径或 URI 建 `BitmapImage`，`CacheOption.OnLoad` + `Freeze()` 后进 `_imgCache` 缓存；加载失败返回 null 而不是抛异常，让上层自然退回色块/纯文字。

图片加载失败不报错、立体柱只对 `SolidColorBrush` 做明暗混合（图案画刷原样使用），这两处刻意的降级保证了"配置错了也不会炸图"。

## 12. 条形图 Bar：把 Column 转置过来

官网 bar 页只有一句话的定义："条形图和 Column 的配置是一致的，只是做了个坐标转置"。WPF 里没有转置开关可以直接打开——`OnRender` 里每一处 `X`/`Y` 的语义都要换——所以 `AntBarChart`（`src\AntDesign.Wpf\Controls\BarChartControls.cs`）是一个独立控件，但所有约定（字段名、调色板、提示框、图例点击、生长动画、导出）与 `AntColumnChart` 保持一致。

### 12.1 官网 9 个演示与 WPF 对应

| 官网演示 | 官网写法 | WPF 落地 |
|---|---|---|
| 字母频率条形图 | `sort.reverse`、`label.formatter '.1%'` | `SortDescending` + `LabelFormat="{}{0:0.0%}"` + `XLabelFormat="{}{0:0%}"` |
| 带背景的条形图 | `markBackground` + `scale.y.domain [0,1000]` | `ShowBackground` + `BackgroundValue="1000"` + `XMax="1000"` + `BackgroundLabelFormat="{}{1:0}% \| {0}"`，`RightPadding` 给文字留位 |
| 分组条形图 | `group: true`、`style.height: 10` | `SeriesField` 自动分组，`MaxBarHeight="10"` |
| 条形图转化率 | `conversionTag` | `ConversionTag="True"` + `ConversionFormat` |
| 带倒影的条形图 | `axis.x.position: 'right'` | `ReverseX="True"`：0 在右、向左增长，类别标签挪到右侧 |
| 任务时间区间 | `yField: ['endTime','startTime']` + `colorField: name` | `YField="End" Y1Field="Start" ColorField="Name"` |
| 空心条形图 | `shapeField: 'hollow'` | `Hollow="True"`（描边不填充）+ `ColorField` |
| 堆叠人口条形图 | `stack` + `axis.x.style.labelTransform rotate(90)` | `Stack` + `RotateCategoryLabels` + `ShowScrollbar`/`VisibleCount` |
| 百分比堆叠条形图 | `stack` + `percent` | `Stack` + `Percent` |

### 12.2 转置后真正要改的三件事

1. **带轴在纵轴**：`band = plot.Height / winSize`，命中测试按 `floor((y - plot.Top) / band + winStart)`；滚动条因此是竖的，滚轮改窗口位置。
2. **标签在条内靠"末端"对齐**：横向条的末端取决于方向——`ReverseX` 时末端在左，标签 `textAlign` 要反过来，背景条右侧的占比文字同理。
3. **类别标签列宽**：横向文字按最长类别名量宽（上限 35%），旋转标签固定 16px；旋转标签超过一个 band 的高度时截成 `xx…`，否则类别一多就互相压住（官网用 `rotate(90)` 也是为了这个）。

### 12.3 验收截图

- `docs/images/09-bar-basic.png` 字母频率（排序 + 百分比标签）
- `docs/images/09-bar-background.png` 带背景条与「11% | 110」占比文字
- `docs/images/09-bar-range.png` 任务时间区间（甘特式 + 按类别着色）
- `docs/images/09-bar-stack.png` 堆叠 / 百分比堆叠（竖排标签 + 纵向滚动）

后续图表按 `docs/10-chart-worklist.md` 的顺序推进（Area → Pie → DualAxes → …）。

## 13. 剩余统计图表批量实现（Area / Pie / Scatter / Funnel / Heatmap / Histogram / Liquid / Gauge / Radar / RadialBar / Waterfall / Bullet / BidirectionalBar / DualAxes / Tiny / 层次图 / Sankey / WordCloud / Venn / Box / Violin / Stock）

工作列表 `docs/10-chart-worklist.md` 第 4–28 项在本章一次性实现：全部为 `FrameworkElement + OnRender` 全自绘，共用 `ChartKit`（调色板、反射取字段、nice 刻度、提示框、`ChartAnimation`）。Gallery「图表」页在 Bar 之后新增 19 个一级大类，每个大类 1–2 个二级子类。

### 13.1 文件与控件

| 文件 | 控件 | 关键属性 |
|---|---|---|
| `ChartKit.cs` | `ChartKit` / `ChartAnimation` | 共用工具与入场动画 |
| `AreaChartControls.cs` | `AntAreaChart` | `XField/YField/Y1Field/SeriesField`、`Stack`、`Percent`、`Symmetry`、`Shape`(Line/Smooth/StepHvh/StepVh)、`Gradient`、`ShowLine/ShowPoint/ShowLabel/ConnectNulls`、`XDate/XDateFormat`、图例点击、提示、`ElementClick` |
| `PieChartControls.cs` | `AntPieChart` | `CategoryField/ValueField/SeriesField`、`InnerRadius`、`StartAngle/EndAngle`、`CornerRadius`、`Rose`、`Stack`、`LabelPosition`(Inside/Outside/Spider/Hidden)、`ShowPercent`、`CenterTitle/CenterValue`、图例折行 |
| `ScatterChartControls.cs` | `AntScatterChart` | `XField/YField`、`ColorField/SizeField/ShapeField`、`PointSize/BubbleScale`、`Shape`、`ShowTrendLine`（最小二乘）、`Jitter`、`ZeroLine`、`XTitle/YTitle`、最近点提示 |
| `BarLikeControls.cs` | `AntFunnelChart` / `AntWaterfallChart` / `AntBidirectionalBarChart` / `AntBulletChart` | 漏斗：`LabelField/ValueField/SeriesField`、`Orientation`、`Pyramid`、`ShowPercent`；瀑布：`XField/YField/TotalField`、`ShowConnectors`；对称条形：`LabelField/LeftField/RightField`、`LeftName/RightName`；子弹图：`TitleField/ValueField/TargetField`、`Ranges`、`Max`、`Vertical` |
| `GridPolarControls.cs` | `AntHeatmap` / `AntHistogram` / `AntRadarChart` | 热力图：`XField/YField/ValueField`、`Shape`(Rect/Circle)、`SizeByValue`、`LowBrush/HighBrush`；直方图：`ValueField/ColorField`、`BinCount/BinWidth`、`Stack`；雷达：`NameField/SeriesField/ValueField`、`Max`、`Smooth`、`PolygonGrid`、`LayeredFill` |
| `LiquidControls.cs` | `AntLiquid` / `AntRadialBarChart` / `AntTinyChart` | 水波：`Percent`、`Shape`(Circle/Rect/Drop)、`Fill/Background/Outline`、`Wave`、`Format`；玉珏：`LabelField/ValueField/SeriesField`、`Stack`、`ColorByValue`、`ShowTrack`、`StartAngle/Sweep`、`BarWidth`、`InnerRadiusRatio`；迷你图：`Data`、`Kind`(Area/Line/Column/Progress/Ring/RingProgress)、`Value/Max`、`ShowReference/ReferenceValue` |
| `HierarchyControls.cs` | `AntTreemap` / `AntSunburst` / `AntSankeyChart` / `AntWordCloud` / `AntCirclePacking` / `AntVennChart` | 层级模型统一 `NameField/ValueField/ParentField`（Parent 为空即顶层，颜色可由 `color` 字段给出）；桑基 `SourceField/TargetField/ValueField`；词云 `WordField/ValueField`、`MinFontSize/MaxFontSize`；韦恩 `Sets`(`AntVennSet`)、`IntersectionAB/AC/BC/ABC` |
| `StatControls.cs` | `AntBoxPlot` / `AntViolinPlot` / `AntStockChart` / `AntDualAxesChart` | 箱线 / 小提琴：`GroupField/ValueField`、`ShowOutliers`、`ShowBox`；股票：`DateField/OpenField/HighField/LowField/CloseField`、`MovingAverage`、`UpBrush/DownBrush`；双轴：`XField`、`ColumnFields/LineFields`（逗号分隔或列表）、`StackColumns`、`Smooth`、`ShowLabel`、`LeftTitle/RightTitle` |

### 13.2 实现要点

1. **层级数据模型**：`Hierarchy.Build` 把扁平行按 Parent 挂成两级树，父节点有子项时自身值清零、总和取子项之和；Treemap（按长宽比选切法）、Sunburst（内环分组 / 外环子项）、CirclePacking（组圆 + 同心环子圆，整体缩放进组圆）共用。
2. **桑基布局**：从无入边的节点 BFS 分列，比例尺按最挤的一列（含 24px 间隙）反推，连线厚度与节点高度用同一比例尺，所以带子正好填满节点。
3. **统计类自动计算**：箱线图按组求 Q1 / 中位 / Q3（线性插值分位数）与 1.5 IQR 须线并单独画离群点；小提琴图用高斯核密度（Silverman 带宽）采样 40 点左右对称成轮廓。
4. **水波**：两条相位差 π 的正弦波叠加，用 `PushClip(外轮廓)` 裁剪；外轮廓支持圆 / 矩形 / 水滴（三段贝塞尔 + 圆弧）；`DispatcherTimer` 40ms 推进相位。
5. **玉珏图标签**放在各段弧的末端而不是起点，否则所有标签会在起点堆成一列。
6. **饼图图例折行**：按可用宽度预排成多行并把行高计入布局，解决 6 个以上类别被截断；蜘蛛标签预留 `min(90, 30% 边长)`。

### 13.3 踩坑

- `Pen` 的属性是 `LineJoin`，不是 `Join`；`StreamGeometryContext` 只有 `BezierTo`，没有 `CubicTo`。
- 逗号分隔的字段列表（`ColumnFields="pv,uv"`）在 XAML 里是字符串，直接 `Cast<object>()` 会得到字符，需要先判断 `is string` 再 `Split`。
- 水波图默认 `Format` 必须带 `{0}`，写成 `"0%"` 会被原样输出。
- 面积图系列无有效点时 `outline[0]` 越界，`DrawSeries` 入口对空数据直接返回。
- 堆叠条形图的 X 轴上限原先取单个系列的最大值，实际每根条的末端是各系列累加值，条会冲出绘图区盖到侧栏。`ComputeXDomain` 在 `Stack` 时改按类别合计取上限（柱状图早先已这样处理）。
- Gallery 的「行业流入流图」数据字段与 XAML 绑定对不上（数据是 `date/value`，XAML 写的是 `x/y`），整图空、tooltip 全是 NaN。自绘控件的字段名靠反射取，绑错不会报错只会静默取空，改完要顺手对一遍 XAML 的 `XField/YField/SeriesField` 与 record 属性名。
- 旋转的类别标签原先按行高 `band-2` 裁剪，长名字被截成 `Cal...`；旋转后文字沿纵向展开，不再裁剪，只在非旋转时按标签列宽截断。
- 图例原先单行绘制、放不下就 `break`，类别一多（如区间条形图 8 个任务）后面几个直接消失。改成按可用宽度折行，并在布局阶段用 `LegendHeight()` 预估行数让出绘图区高度（柱状图、条形图都改了）。

### 13.4 验收截图（docs/images/）

`09-area-basic`、`09-area-stream`、`09-pie-basic`、`09-pie-ring`、`09-scatter-basic`、`09-scatter-bubble`、`09-funnel`、`09-heatmap`、`09-histogram`、`09-liquid`、`09-gauge`、`09-radar`、`09-radialbar`、`09-waterfall`、`09-bullet`、`09-bidirectional`、`09-dualaxes`、`09-tiny`、`09-treemap`、`09-sankey`、`09-wordcloud`、`09-venn`、`09-box`、`09-stock`。
### 13.5 尺寸健壮性（负宽高崩溃修复）

`Rect` 构造函数对负宽/负高会抛 `ArgumentException`（“宽度和高度必须为非负值”），而自绘控件在窗口被拖窄、Arrange 阶段拿到极小尺寸时极易触发。修复方式统一为两层：

- 所有绘图矩形尺寸走 `Math.Max(1, ...)` 钳制，`Plot` 区域在宽高不足时直接 `return`；
- 需要按容器宽度换算的布局（漏斗镜像对比、对称条形图、子弹图、雷达/旭日/玉珏半径）先判断可用尺寸再计算，漏斗镜像在宽度 < 460 时自动降级为上下两组漏斗。

回归方式：`temp/ChartStress` 小工程会在 900×400 / 420×300 / 240×160 / 120×90 / 60×40 / 20×20 / 0.5×0.5 七种尺寸下把 24 个图表控件 Measure + Arrange + RenderTargetBitmap 渲染一遍，输出 `ALL PASS` 即无负尺寸异常。

### 13.6 第二批补全（演示颗粒度对齐官网）

这一批按「官网每个代码演示对应 Gallery 一个二级小节」推进，落到控件层的新能力有三个：

| 控件 | 新属性 | 作用 |
| --- | --- | --- |
| `AntScatterChart` | `LabelField` / `ShowLabel` | 在点上方写一行小字，用于「带标签的散点图」 |
| `AntLiquid` | `Shape="Star"`（`LiquidShape.Star`） | 五角星轮廓，水波仍按 `Percent` 涨落并被裁剪 |
| `AntCirclePacking` | `Padding` | 组内子圆之间的最小间隙，2 与 16 对比明显 |
| `AntSunburst` | `SelectedName` | 指定节点高亮，其余扇区降到 0.3 透明度，充当分类下钻的视觉引导 |

顺带修掉两个真实缺陷：

- `AntDualAxesChart` 在没有柱系列（只给 `LineFields`）时左轴退化成 0~1，刻度全是 0/0.2/…/1；改为用第一条折线的最大值当左轴上限。
- `AntColumnChart` 的 `GroupPadding` 原先按整条 `band` 相乘，0.45 这种取值会把 `totalW` 算成负数、柱子被压成 1px 宽的竖线；改为「每根柱让出 `band*GroupPadding*0.35`、上限 `band*0.08`」的内间距算法。
- 双轴图类别标签按绘图宽度自动抽稀（`ceil(点数 * 44 / 绘图宽度)` 步长），密集日期不再叠成一团。

新增截图：`09-area-shape2`（行业面积 + 点击取值）、`09-column-stackpeople`（堆叠人口 + 并排留白）、`09-pie-rose`（分类/环形/堆叠玫瑰）、`09-heatmap-calendar`（连续色阶 + 日历）、`09-histogram-bin`（组距 10 / 2）、`09-radar-shape`（多边形/分层/平滑）、`09-dualaxes-variants`（四组柱线组合）、`09-tiny-ref`（浅色面积 + 两条参考线）、`09-scatter-label`、`09-hierarchy-extra`、`09-liquid-star`。

### 13.7 第三批补全（控件级新能力）

第三批不再只堆演示，而是往控件里补官网演示需要的新开关：

| 控件 | 新属性 | 作用 |
| --- | --- | --- |
| `AntLineChart` | `HandDrawn` | 顶点按索引做确定性抖动（sin/cos 定值，重绘不乱跳），再偏移 1.6px 叠一条 55% 透明描边，出「手绘双线」效果 |
| `AntWaterfallChart` | `ReverseConnectors` | 连接线基准点从每段顶端换到底端，画成「沿累计值往回走」的反向连接线 |
| `AntBidirectionalBarChart` | `Vertical` | 中轴转成横线：左侧系列向上、右侧向下，类别名落到横轴 |
| `AntSankeyChart` | `SortByValue` / `LinkColorByTarget` | 每列节点按流量降序排；连线颜色改用目标节点色，区分「去向」 |
| `AntPieChart` | `LabelTemplate` / `TooltipFormat` / `Texture` / `LinkedGroup` | 标签与提示框模板（{0} 类别 {1} 数值 {2} 百分比）；扇区铺斜线/点阵/网格纹理；同组饼图悬停互相同步高亮 |
| `AntGauge` | `SegmentBreaks` + `SegmentBrushes` / `GradientProgress` / `NeedleStyle` | 轨道按阈值切多段彩色弧（分段时自动省掉进度弧，避免盖住色段）；进度弧由浅到深渐变；指针三态：刀片 / 细线 / 圆头短棒 |
| `AntRadialBarChart` | `CornerRadius` / `TargetValue` / `Motion` | 条端收圆（用 round cap 描弧）；目标位置画虚线刻线；条的弧长从 0 缓出生长 |

顺带修掉的两个结构问题：

- 「多边形网格 / 分层底色 / 平滑」这个雷达小节此前被插到了玉珏图大类下，已移回雷达图大类。
- 第二批插入的 `AntBidirectionalBarChart.Vertical` 属性曾重复声明到 `AntBulletChart` 上（`MC0101` 重复成员），已按行号精确删除，两处 `Vertical` 现在分属对称条形图与子弹图。

新增截图：`09-line-hand`（手绘收盘价）、`09-waterfall-reverse`（反向连接线）、`09-bidirectional-vertical`（纵向对称条）、`09-sankey-sort`（排序 + 按目标着色，与默认顺序并排）、`09-pie-advanced`（标签模板 / 纹理 / 提示框 / 双饼联动）、`09-gauge-extra`（分段 / 渐变 / 自绘指针）、`09-radialbar-extra`（圆角 / 固定条宽 / 运动目标）。
### 13.8 第四批补全（把 docs/11 的剩余缺口清空）

这一批按 `docs/11-chart-granularity.md` 里列出的「控制级待补」逐条落地，覆盖 10 个控件：

| 控件 | 新属性 | 作用 |
| --- | --- | --- |
| `AntVennChart` | `Interactive` | 悬停命中圆提亮到 0.7、其余圆压到 0.16 且边框加粗，点中集合时一眼看清交叠 |
| `AntWordCloud` | `Mask`（`WordCloudMask`） | `None/Circle/Heart/Star/Diamond` 五种轮廓，落点按归一化坐标判定是否在图形内，轮廓外的词直接丢弃 |
| `AntScatterChart` | `SizeLog` / `Stack` | 对数映射气泡半径，避免大值吃掉所有差异；`Stack` 按同一 X 把 Y 逐系列累加成堆叠散点 |
| `AntBulletChart` | `Palette` | 按行取色，多行指标并排对比时不再全是同一蓝 |
| `AntHeatmap` | `Shape` 扩到 5 值 | 新增 `Triangle/Diamond/Hexagon`，多边形以格子中心画正多边形，面积随格子缩放 |
| `AntRadialBarChart` | `Grouped` | 同一环的多个系列按半径并排（`slotBw = bw / 系列数`），与 `Stack` 的首尾相接形成对照 |
| `AntTreemap` | `RootName` | 点方块把 `RootName` 切到该节点深入一层，点空白回到根 |
| `AntSunburst` | `ColorByParent` / `LabelOutside` / `RootName` | 子扇区继承父色深浅；标签用引导线拉到圆外左右分侧；点扇区下钻、点圆心回根 |
| `AntBoxPlot` | `Polar` | 极坐标箱线：每组一圈、数值映射角度、箱体变成环带、须线走弧、离群点沿圆排布 |
| `AntViolinPlot` | `Polar` | 极坐标小提琴：密度沿半径鼓出，叠加环状四分位箱 |
| `AntDualAxesChart` | `PercentColumns` / `RangeFields` | 堆叠柱归一到 100%（左轴自动 0~100）；给低/高两字段画浮动区间柱 |
| `AntColumnChart` | `TooltipTemplate` | 提示框模板支持 `{name}/{value}/{category}/{percent}` 占位符 |

顺带修掉四个真实缺陷：

- `AntRadialBarChart` 的类别标签把角度当弧度用（`a0 + cum * π/180` 后再传给 `Math.Cos`），标签全挤在同一点；改为按度算并加「环太密就换右侧图例」的降级。
- `AntSunburst` 在 `LabelOutside` 下固定留 74px 外边距，`r2` 被压到比 `r1` 还小，整图直接 early return 变空白；改为按可用半径动态算 `r1`。
- 极坐标箱线原来用 `min..max` 全量程映射角度，三组数据挤在一小段弧里；改为按数据实际 Lo/Hi 铺满圆周，并给每组画同心底轨、须线由弦线改弧线。
- 散点 `Stack` 的分组顺序按 Y 排序，堆叠层序和系列顺序不一致；改为按数据出现顺序累加。

新增截图：`09-column-tooltip`、`09-scatter-extra`、`09-heatmap-shape`、`09-radialbar-grouped`、`09-bullet-palette`、`09-dualaxes-percent`、`09-hierarchy-drill`、`09-wordcloud-mask`、`09-venn-interactive`、`09-stats-polar`。

回归：`temp\ChartStress`（24 控件 × 7 尺寸）跑出 `ALL PASS`。

### 13.9 第五批补全（演示条目与三处能力）

| 控件 | 新属性 | 作用 |
| --- | --- | --- |
| `AntPieChart` | `Grouped` | 分组玫瑰：分类角度再按系列均分，每个系列各自用半径编码数值，与 `Stack` 的径向堆叠互补 |
| `AntSunburst` | `RootName` 支持路径 | 多级下钻：`RootName="住宿/房租"`，点扇区把节点名追加到路径，点圆心退回上一级 |
| `AntDualAxesChart` | `Pareto` | 柱按第一列降序排列并叠加累计占比折线，右轴固定 0~100，图例显示「累计占比」 |

新增截图：`09-rose-grouped`、`09-sunburst-multi`（根层 + 预设停在「住宿」的两级对照）、`09-dualaxes-pareto`（帕累托 + 两柱两线）。

### 13.10 第六批补全（关系图 8 控件）

官网「关系图」分类的 8 个图表此前一个都没有，本轮补齐为一个基类 + 8 个派生控件，全部 `FrameworkElement` + `OnRender` 自绘，无第三方绘图库。

| 控件 | 布局要点 | 交互/细节 |
| --- | --- | --- |
| `AntMindMap` | 根在左，按 `Depth` 向右展开；叶子纵向均分，父节点取子树中线 | 父→子三次贝塞尔（`bend=0.45`），根节点实色 + 白字，其余浅底 + 主色描边 |
| `AntIndentedTree` | 缩进列表，每级缩进 22px | 实心点 = 有下级、空心点 = 叶子；引导线「竖 → 横」两段；行高按节点数自适应（16–26px），根治高数据被裁 |
| `AntDendrogram` | 叶子等距排右侧，内部节点落在子节点纵向中点 | 直角折线（竖杆 + 横杆），内部节点名称放连线左上方，根节点名加深 |
| `AntOrganizationChart` | 自上而下，`Width()` 递归求子树占用宽度并按比例缩放 | 父子连接「父竖线 → 横总线 → 子竖线」，叶子浅底、中间层实色 |
| `AntFishbone` | 主干横向指向结果节点，一级原因上下交替斜骨 | 二级原因改成沿骨的横向短骨（标签上下错开），分类标签放在骨尖，二级标签自动避开左边界 |
| `AntFlowGraph` | `source→target` 求层级：先 Kahn 剥入度 0，环内节点再兜底取前驱最大层 | 同层纵向均分、箭头连接；反向边（`b.X <= a.X`）改用「下出上进」直连 |
| `AntFlowDirectionGraph` | 继承 FlowGraph 的分层 | 连线换成随 `value` 变粗的贝塞尔 + 箭头，节点实色块，用来表达流向与流量 |
| `AntNetworkGraph` | 力导向：两两斥力 + 边弹簧 + 轻微向心，迭代 260 轮 | 末了按包围盒拉伸铺满绘图区（横纵分算，横向上限 2.2 倍防变形）；半径随度数、边粗随权重 |

基类 `RelationChartBase` 统一了 `Data / NameField / ParentField / SourceField / TargetField / ValueField / Title / TextBrush / SecondaryTextBrush / Palette` 与 `BuildForest / LeafCount / SubtreeHeight / DrawBox / Curve / Arrow` 等辅助，8 个控件共享同一套数据绑定与配色。

Gallery 新增「关系图 Graphs」大类（位于图表页末尾），下挂 8 个二级小节：思维导图、缩进树、树状聚类图、组织架构图、鱼骨图、流程图、流向图、关系网络图。数据用 `RelNode(name, parent, value)` 与 `RelEdge(source, target, value)` 两个 record：树形 3 层 13 节点，组织架构 4 层 14 节点，鱼骨 5 类 × 2 条二级原因，流程图含一条回边（测试 → 修复 → 测试），流向图 3 级 9 条边，网络图 6 人 11 条带权边。

新增截图：`09-mindmap`、`09-indented-tree`、`09-dendrogram`、`09-org-chart`、`09-fishbone`、`09-flow-graph`、`09-flow-direction`、`09-network-graph`。

`temp\ChartStress` 加入 9 个实例（8 控件 + 单节点网络退化）后仍是 `ALL PASS`。

### 13.11 第七批补全（清空演示类缺口）

| 控件 | 新属性 | 作用 |
| --- | --- | --- |
| `AntPieChart` | `EqualAngle` | 等角玫瑰：每个分类占相同角度，只用半径编码数值，用于「风向与风速」这类方向 + 强度的数据 |
| `AntScatterChart` | `ColorByValue` | 按值着色：`ColorField` 当连续数值，蓝→黄→红色阶映射，绘图区右上角画色标与取值范围 |

顺带修掉两个真缺陷：

- **蜘蛛标签重叠**：`LabelPosition=Spider` 原来逐个按角度直接画，16 个风向时「西北 / 北西北」等挤成一团。改成先收集标签，按纵坐标贪心排布（与已占位矩形相交就下推、越界回推），再从引导点拉折线回去。
- **子弹图 `Palette` 空转**：属性声明了、访问器也有，但渲染时始终用统一的 `ValueBrush`，按行配色根本没生效。横向、纵向两处都改成 `palette[i % count]`。

新增 Gallery 小节与截图：

| 小节 | 内容 | 截图 |
| --- | --- | --- |
| 风向与风速 | 16 风向等角玫瑰，标签走 `LabelTemplate` 显示真实风速 (m/s) | `09-rose-wind` |
| 按值着色 | 连续色阶散点 + 色阶气泡，右上角色标与 5~100 取值 | `09-scatter-color` |
| 多区间与自定义样式 | 多段 `Ranges` + 紫色值条 + 橙色目标线 + `ValueFormat`「83 分」；第二张按行配色 | `09-bullet-extra` |
| 两集合韦恩图 | `Sets` 两个时左右排布，交集 30 | `09-venn-two` |
| 堆叠柱与更多组合 | 堆叠柱 + 折线（带左右轴标题）、带标签柱、平滑折线 | `09-dualaxes-more` |

`temp\ChartStress` 仍 `ALL PASS`。

## 13.12 点地图 DotMap（第八批）

官网 `components/maps/dotmap` 的演示是「经纬度 + 数值 → 气泡落在底图上」。本库不做行政区底图（没有矢量边界数据，硬画会不准），改为**经纬网定位 + 气泡编码**，坐标可信、可读：

- `src/AntDesign.Wpf/Controls/MapControls.cs` → `AntDotMap`（`FrameworkElement` + `OnRender` 全自绘）
  - 投影：等距圆柱，`lon → x`、`lat → y`（北在上）；投影窗口自动取数据包围盒 + 8% 留白，跨度不足 8° 时以中心撑到 8°，单点数据也能落在画布中间。
  - 气泡：`ValueField` 开方映射到 `MinRadius~MaxRadius`；`ColorByValue=True` 时复用散点图色阶（`#5B8FF9 → #F6BD16 → #E8684A`）并画 110px 色标条 + 取值范围，`False` 时统一主色。
  - 经纬网：步长 `span > 260 ? 45 : > 90 ? 30 : > 45 ? 20 : > 18 ? 10 : 5`；横轴刻度按 8px 最小间距抽稀（网格线不抽，只跳文字），纵轴刻度写在绘图区左侧。
  - 标签：`ShowLabel` 时按「下 → 上 → 右 → 左 → 更下」五个候选位试放，与已放标签矩形相交即换位，标签底加 0.72 透明白板压住网格线与气泡边。
  - 空数据兜底画「暂无数据」，不会抛异常。

Gallery 新增大类 `MapCategory`（「地图」）+ 两个二级小节：

| 小节 | 内容 | 截图 |
| --- | --- | --- |
| `DotMapChinaSection` | 24 个中国城市订单量，`ShowLabel` + `MaxRadius=26`，跨度约 34°×26° 用 10° 网格 | `docs/images/09-dotmap-china.png` |
| `DotMapWorldSection` | 左：14 个全球机房流量（跨度 269°，自动升到 45° 网格）；右：同一数据 `ColorByValue=False` 单色点位 | `docs/images/09-dotmap-world.png` |

数据：`MapPoint(name, lon, lat, value)`，写在 `ChartPage.xaml.cs` 的 `BuildData()` 内。
## 13.13 复合视图与场景案例（第九批）

官网 `components/examples/*` 那几个案例本质是「同一坐标系叠多图层 + 标注 + 交互 + 事件」。本批新建 `src/AntDesign.Wpf/Controls/ComboControls.cs` → **`AntComboChart`**，一个控件覆盖 #38–#42 五项：

- **复合视图**：`AreaField`（渐变面积打底）→ `ColumnFields`（柱，支持 `StackColumns`）→ `LineFields`（折线，`Smooth` 走 Catmull-Rom 转贝塞尔）。柱/面积走左轴，折线走右轴，两侧刻度独立算。
- **图形标注**：`MarkLineValue` + `MarkLineLabel`（虚线参考线 + 右侧标签）、`MarkAreaFrom`/`MarkAreaTo` + `MarkAreaLabel`（区间底色 + 白底板标签，标签最后画，不会被柱线压住）、`MarkPoint`=`Max`/`Min`（折线极值点加粗 + 数值标注）。`MarkOnRightAxis=True` 让参考线与区间按右轴数值解释。
- **交互**：悬停出竖直十字线 + 汇总提示框（列出该类别所有可见系列）；`LegendToggle` 点图例开关系列，隐藏项灰显并从提示框里剔除。
- **事件**：`ElementClick`（命中柱子或折线标记，回传系列 / 类别 / 数值 / 图元类型）、`PlotClick`（命中绘图区空白，按 y 反算左轴读数）。命中测试基于上一次绘制的矩形与点缓存。
- 空数据画「暂无数据」；`temp/ChartStress` 加常规 + 空数据两个实例后仍 `ALL PASS`。

Gallery 新增大类 `CaseCategory`（「场景案例」）+ 三个二级小节：

| 小节 | 内容 | 截图 |
| --- | --- | --- |
| `ComboSection` | 面积 + 双柱 + 折线，参考线「预警 500」、峰值标注、悬停提示框、事件状态文字 | `docs/images/09-combo.png` |
| `ComboStackSection` | `StackColumns` 堆叠柱 + 平滑折线 + 300~450 目标区间 | `docs/images/09-combo-stack.png` |
| `ComboMarkSection` | 单柱（`ShowLabel`）+ 谷值标注 + 右轴 8% 参考线 + 8~12% 高增速区间 | `docs/images/09-combo-mark.png` |

修掉的两处问题：① 堆叠分支早先把每根柱都从基线画起（看起来像「两种颜色的半截柱」），改成累加基线；② 区间底色的标签被柱线覆盖，改成缓存 y 坐标、最后统一补画。

## 13.14 第十批：DualAxes 十组组合 + 箱线点集合 + 柱状实时更新

第十批把 DualAxes 从 11 个演示推到 21 个（官方全量），并补上 Box 点集合结构与 Column 实时更新两条尾巴。控件侧只做了三处必要增强，其余靠 Gallery 组合表达。

**AntDualAxesChart 的三处增强**

- **区间柱独立成层**：RangeFields="low,high" 的柱不再叠在普通柱之后同宽绘制，而是先画在底层、取一个对比色（palette[(柱数+线数) % n]）半透明填充，并在图例里补一条「区间 low–high」色块。此前分组柱 + 区间柱、堆叠柱 + 区间柱两种组合里区间柱被完全遮住，看不出效果。
- **堆叠柱与区间柱并排**：StackColumns=True 且给了 RangeFields 时，堆叠柱让到左半（34% 带宽），区间柱占右半，两者不再重叠。
- **左轴定标取二者较大值**：堆叠合计可能高于区间高值，原先只按区间高值定标会出现柱顶冲出画布（截图里柱顶压过 400 网格线），现在 colMax = max(堆叠合计, 区间高值)。
- 顺带确认 **PercentColumns 必须与 StackColumns 同开**（官方语义即「百分比堆叠」）：只开 PercentColumns 时不会堆叠，也不换算占比，左轴仍是原始数值。Gallery 两个百分比演示已补 StackColumns="True"，左轴正确固定 0~100。

**AntBoxPlot 两个新属性**

- ShowPoints：把每个原始样本按黄金比序列 (k*0.618…) % 1 横向抖动铺在箱体带宽内（半径 2.1、50% 透明），用于「点集合结构」演示，能直接看出分布密度与离群样本。
- ShowBox：关掉箱体、须线与中位线，只留原始点与分组标签，退化成「仅看原始点」形态。

**Gallery 新增五个二级小节**

| 小节 | 内容 | 截图 |
| --- | --- | --- |
| DualAxesComboSection | 三柱 + 双线（左右轴）、百分比柱 + 双线 | docs/images/09-dual-combo.png |
| DualAxesRangeSection | 区间柱 + 双线、分组柱 + 区间柱、标签区间柱 + 平滑线、单柱 + 单线 | docs/images/09-dual-range.png |
| DualAxesStackSection | 堆叠柱 + 区间 + 双线、单柱 + 三折线、纯双折线（无柱）、百分比堆叠 + 单线 | docs/images/09-dual-stack.png |
| BoxPointsSection | 点集合 + 箱线、仅看原始点（ShowBox=False） | docs/images/09-box-points.png |
| ColumnLiveSection | DispatcherTimer 每秒改一次 8 根柱的数值并刷新右侧状态文字，「开始 / 暂停」切换 | docs/images/09-column-live.png |

DualAxes 的 10 个新实例共用一份 12 行数据 MultiRow(x,a,b,c,low,high,p,q,rate)，靠 ColumnFields / LineFields / RangeFields / StackColumns / PercentColumns / Smooth / ShowLabel 的不同组合产出十种形态，验证了控件「同一份数据、多种拼法」的复用度。	emp/ChartStress 尺寸回归仍 ALL PASS。

## 13.15 第十一批：官网真实演示数校订 + Box 预计算 / Stock 配色 / DualAxes 三轴

这一批先把官网每个 `components/plots/*` 页的 `demo-caption` 抓下来重算了一遍，发现此前 `docs/11` 有四处口径错误：**Bullet 实际 6 个演示（不是 7）**、**Box 实际 10 个**、**DualAxes 实际 22 个**、**Stock 实际 3 个**。按真实口径补齐最后 7 个演示后，37 个图表页、约 205 个官方演示全部覆盖。

**`AntBoxPlot` 两处增强**

- `StatsFields`（按 `min,q1,median,q3,max` 顺序给 5 个字段名）：开启后不再从原始样本推算分位数，直接用外部给的五数画须线与箱体，分组仍走 `GroupField`。修过一个真缺陷：预计算模式下 `ValueField` 为空导致分组样本数为 0、整图空白，改成用这 5 个字段自身作为坐标范围来源。
- `ShowTooltip`：`OnMouseMove` 按 `_plot / _band` 反算命中分组，悬停画一张「最小值 / Q1 / 中位数 / Q3 / 最大值」卡片；预计算与自动统计两种数据源共用同一张卡片。

**`AntDualAxesChart` 第三条轴**

- 新增 `ThirdLineFields` / `ThirdTitle`：第三组折线走最右侧一列独立刻度（虚线 + 系列色），绘图区右侧额外留 138px，左轴给柱、右轴给第一组折线、最右列给第三组，三个量纲互不挤压，图例里第三组用虚线示意。

**`AntStockChart` 图例行**

- 均线图例原先画在绘图区左上角，和顶部 Y 轴刻度叠字（截图里看着像「MA30」）；改为在图例区单独留 20px 一行，不再与刻度抢位置。`MovingAverage=0`（基础蜡烛图）与自定义 `UpBrush/DownBrush`（红涨绿跌）都由现有属性直接表达，无需改控件。

**Gallery 新增四个二级小节**

| 小节 | 内容 | 截图 |
| --- | --- | --- |
| `BoxPrecomputeSection` | 预计算箱线图、预计算 + 悬停提示 | `docs/images/09-box-precompute.png` |
| `BoxSingleSection` | 单变量箱线图（一组样本）、自动统计 + 悬停提示 | `docs/images/09-box-single.png` |
| `StockBasicSection` | 基础蜡烛图（无均线）、涨红跌绿 + 3 日均线 | `docs/images/09-stock-basic.png` |
| `DualAxesTripleSection` | 三轴气象图：降水柱（左轴）+ 温度（右轴）+ 风速（第三轴虚线） | `docs/images/09-dual-triple.png` |

顺带把 Gallery 主窗口设为 `UseLayoutRounding=True` + `TextFormattingMode=Display`，截图里文字不再有半像素发虚。`temp/ChartStress` 尺寸回归仍 `ALL PASS`。
## 13.16 第十二批：每个图表大类的 C# / XAML 用法示例

原来每个二级小节只有「控件长什么样」，没有「代码怎么写」。这一批在 25 个一级大类末尾各插入一节「用法示例 · 大类名」，同屏给出 **C# 写法** 与 **XAML 写法** 两段代码，两段等价、可直接复制：

- 左边按属性逐条给：字段映射（`XField` / `YField` / `CategoryField`…）、形态（`Shape` / `Rose` / `Vertical` / `Kind`）、交互（`ShowTooltip` / `ShowSlider` / `LegendToggle`）、配色（`UpBrush` / `LowBrush` / `Palette`）。
- 右边是等价 XAML，含 `xmlns:ant` 声明、`x:Name`、集合型属性写法，以及「后台只需 `Xxx.Data = rows;`」的提示。
- 段落导语点明 Ant Design Charts 配置项与依赖属性的对应关系（`xField` → `XField`、`isStack` → `Stack`、`innerRadius` → `InnerRadius` 等）。

实现上：

- `Controls/CodeSampleBlock.cs` 新增 `Language` 依赖属性，表头从固定的「代码示例 · C#」变成「代码示例 · {Language}」，复制按钮不变。
- 新增 `Pages/ChartUsageSamples.cs`：`ChartUsageSample(CategoryName, Description, Cs, Xaml)` 记录 + 按页面顺序排列的 25 条示例，`All()` 只返回已登记的大类。
- `ChartPage.xaml.cs` 的 `AppendUsageSamples()` 在 `BuildAll()` 之后按「大类 → 下一个大类之前」定位插入点，把示例节插到该大类所有二级小节之后，并用 `RegisterName` 注册成 `XxxUsage`，`--snap` 与右侧锚点目录都能直接用。
- 锚点标题取「用法示例 · 折线图 Line」这种带大类名的形式，避免 25 个同名「用法示例」在右侧目录里无法区分。

截图：`docs/images/09-usage-line.png`、`09-usage-pie.png`、`09-usage-dualaxes.png`、`09-usage-stats.png`、`09-usage-relation.png`、`09-usage-case.png`；其余大类同样结构，25 个小节全部 `--snap` 验证存在。
## 13.17 用法示例自检：脚本化回归 + 修掉的 6 处错漏

示例里的属性名如果打字打错，看图看不出来、复制到项目里才会炸。这一轮补了两个可复跑的校验，都放在 `temp/` 下：

1. **属性存在性审计**（`temp/audit_usage.ps1`）：扫描控件源码，建立「类 → 依赖属性 / 基类属性 / CLR 属性类型 → 枚举成员」表，再逐段解析示例里的 `new AntXxx { … }` 赋值名和 XAML 里的属性名，与表比对；同时核对 25 个大类与页面 `x:Name="…Category"` 是否一一对应。
2. **编译 + 解析双校验**（`temp/api_check2.ps1`）：把 25 段 C# 示例逐段包进方法体、引用真实 `AntDesign.Wpf.dll` 编译（属性名、类型、枚举成员由编译器判定）；再把 25 段 XAML 示例包进 `StackPanel` 用 `XamlReader.Parse` 解析（属性名、枚举字符串、集合型属性的转换器由 WPF 判定）。结果：`C# COMPILE PASS` + `XAML ALL PASS`。

**自检发现并修掉的 6 处**：

| # | 位置 | 错 | 改成 |
| --- | --- | --- | --- |
| 1 | 折线图 C# 段 | `chart.PointClick += …`（事件不存在） | `chart.ElementClick += (_, e) => …`，参数说明改为 `e.XLabel / e.Points / e.Item` |
| 2 | 饼图 C# 段 | `chart.SliceClick += …`（事件不存在） | 同上 `ElementClick`，注释为 `e.XLabel 扇区名、e.Points[0].Value` |
| 3 | 仪表盘 C# 段 | `SegmentBreaks = new double[] { 30, 70 }` | `SegmentBreaks = "30,70"`（该属性是逗号分隔字符串） |
| 4 | 复合视图 C# 段 | `ColumnFields = new[] { "pv", "uv" }` / `LineFields = new[] { "rate" }` | `"pv,uv"` / `"rate"`（`AntComboChart` 的这两个属性是字符串；`AntDualAxesChart` 才是集合） |
| 5 | 层次图 C# 段 | `sankey.Data = links;`（变量与前文不一致） | `sankey.Data = edges;`，XAML 注释同步 |
| 6 | 迷你图 C# 段 | `Kind=Area` 同时给 `Value/Max` 与 `Data`，且注释说「对象集合也可」 | 拆清：走势类只给 `Data`（一列数值），进度条 / 进度环只给 `Value + Max` |

25 个示例小节在修完后重新逐个 `--snap` 验证，全部存在且正常渲染。
## 13.18 用法示例自检（二）：实例化 + 离屏渲染冒烟

上一节的编译 / 解析只证明「写得对」，不证明「跑起来画得出东西」。这一节把校验推到渲染层（`temp/render_smoke.ps1`，工程 `temp/RenderSmoke`）：

1. 从 `ChartUsageSamples` 里取出 25 段 C# 示例，把 `var x = new AntXxx { … }` 的变量名拼成返回值，每段包成一个方法。
2. 用一套真实的 `SmokeData` 顶替示例里的 `rows / nodes / edges / samples / stats / words / cities / klines / values`（字典行，字段名与 `XField / YField` 对齐）。
3. 逐个 `Measure → Arrange → RenderTargetBitmap` 渲一帧，统计「非白像素」占比判空，并把每张图存成 PNG 供人眼复核。

当前结果：**34 个控件全部渲染成功、无空白**（`C# COMPILE PASS` / `XAML PARSE PASS` / `RENDER ALL PASS`）。

**这一层抓到的两个真问题**：

| 问题 | 现象 | 处理 |
| --- | --- | --- |
| `AntRadarChart` 对重复 `(系列, 维度)` 直接崩 | `ArgumentException：An item with the same key has already been added. Key: (红队, 攻击)` —— 之前的 `rows.ToDictionary(...)` 假定组合唯一 | 改成先建空字典再逐行赋值，重复时后者覆盖，不再抛异常（`GridPolarControls.cs`） |
| 入场动画未跑完时截图是空的 | 饼图首帧只剩标签和中心文字，圆环整块不见——控件的 `ChartAnimation.Progress` 从 0 开始，`DispatcherTimer` 没跑就没有弧段 | 冒烟程序先渲一帧触发绘制，再泵 750ms 让动画走完，然后重新量测渲染；顺带说明「静态截图必须等动画结束」 |

`temp/ChartStress` 尺寸回归仍 `ALL PASS`。