# WPF 里的 Flexbox：`AntFlexPanel` 实现说明

参考 [MDN CSS Flexbox](https://developer.mozilla.org/zh-CN/docs/Web/CSS/CSS_flexible_box_layout/Basic_concepts_of_flexbox) 的语义，WPF 没有浏览器排版引擎，需要用一个自定义 `Panel` 把 flex 规则映射到 WPF 的两趟布局：`MeasureOverride` 量尺寸、`ArrangeOverride` 摆位置。

## 1. CSS 属性映射

| CSS / MDN | `AntFlexPanel` | 说明 |
| --- | --- | --- |
| `display: flex` | `AntFlexPanel` | 自定义 `Panel`，子元素自动成为 flex item |
| `flex-direction: row / column` | `Direction="Row / Column"` | 主轴方向 |
| `justify-content` | `Justify="Start / Center / End / SpaceBetween / SpaceAround / SpaceEvenly"` | 主轴剩余空间的分配方式 |
| `align-items` | `Align="Start / Center / End / Stretch"` | 单行内所有子项的交叉轴对齐 |
| `flex-wrap: wrap` | `Wrap="True"` | 主轴放不下时换行；不支持 `wrap-reverse` |
| `gap` | `Gap="8"` | 行列统一间距；暂不支持 `row-gap / column-gap` 分开设置 |
| `flex-grow` | 附加属性 `ant:AntFlex.Grow="1"` | 有剩余空间时按比例放大 |
| `flex-shrink` | 附加属性 `ant:AntFlex.Shrink="1"` | 空间不足时按 `shrink × basis` 加权收缩 |
| `flex-basis` | 附加属性 `ant:AntFlex.Basis="160"` | 主轴基准尺寸，单位是 WPF 设备无关像素；`Auto` 时取子项 `DesiredSize` |
| `align-self` | 附加属性 `ant:AntFlex.AlignSelf="Center"` | 单个子项覆盖容器的 `align-items` |
| `order` | 未实现 | 需要改变子项顺序时直接调整 `Children` 顺序 |
| `align-content` | 未实现 | 多行整体分布暂按行依次堆叠 |
| 百分比 `flex-basis` | 未实现 | WPF 测量阶段没有可靠的父容器百分比语义，改用固定值或 `Grow` |

## 2. 排布算法

1. **测量子项**：每个子项用无限宽高测量一次，得到 `DesiredSize`。
2. **确定基准主轴尺寸**：`Basis` 有值时用它，否则取子项主轴 `DesiredSize`。
3. **切行**：按 `Gap` 累加主轴尺寸，超过容器主轴长度且 `Wrap=True` 时换行。
4. **分配主轴空间**：
   - 剩余空间 `free = 容器主轴 - 本行基准总和 - 间距`；
   - `free > 0` 且有 `Grow`：按 `Grow / totalGrow` 分配；
   - `free < 0` 且有 `Shrink`：按 `(Shrink × basis) / totalShrinkWeight` 收缩，结果不小于 0。
5. **主轴定位**：按 `Justify` 算行首偏移和额外间距，依次推进每个子项的 `mainPos`。
6. **交叉轴定位**：取行内最大交叉轴尺寸作为行高/行宽；`Stretch` 时把子项拉到行交叉轴尺寸，其余按 `Start / Center / End` 计算偏移。

## 3. 用法

```xml
<ant:AntFlexPanel Direction="Row" Justify="Start" Align="Center" Gap="8">
    <Border Width="64" Height="40" />
    <Border Height="40" ant:AntFlex.Grow="1" />
    <Border Height="40" ant:AntFlex.Grow="2" />
    <Border Height="40" ant:AntFlex.AlignSelf="End" />
</ant:AntFlexPanel>
```

## 4. WPF 特有的坑

- **必须在 `ArrangeOverride` 里调用 `child.Arrange(rect)`**。只改 `Width/Height` 或 `Margin` 不会得到 flex 的分配结果。
- **无限约束**：父容器给无限高度时，`MeasureOverride` 不能返回 `availableSize.Height`，要自己累加每行交叉轴尺寸，否则控件高度为 0。
- **列方向 Stretch**：子项没有显式 `Width` 时 `DesiredSize.Width` 为 0，行交叉轴尺寸必须取容器宽度，不能取子项最大值。
- **不要给文字子树挂 `Effect`**：阴影会把含文字的子树栅格化，ClearType 失效，和布局无关但会让人误以为“flex 让文字变糊了”。
- **百分比与自动换行**：WPF 没有 CSS 的包含块百分比模型，`Basis` 只支持固定像素；需要按比例分栏时用 `Grow` 更稳。
