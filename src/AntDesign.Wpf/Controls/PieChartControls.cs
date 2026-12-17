using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    public enum PieLabelPosition { Inside, Outside, Spider, Hidden }

    /// <summary>扇区纹理填充，对标官网「纹理填充」示例。</summary>
    public enum PieTexture { None, Hatch, Dots, Grid }

    /// <summary>
    /// 饼图 / 环图 / 玫瑰图。对标 Ant Design Charts 的 Pie 与 Rose：
    /// 扇区角度按占比分配，InnerRadius 大于 0 为环图，StartAngle/EndAngle 可限制成四分之一圆，
    /// 标签支持内置、外侧、蜘蛛引导线三种，CornerRadius 给扇区圆角，玫瑰图用半径编码数值，Stack 可径向堆叠。
    /// <para>English: WPF implementation of the antd Pie Chart component.</para></summary>
    public sealed class AntPieChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntPieChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, OnVisual);
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntPieChart)d).Rebuild();
        private static void OnVisual(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntPieChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty CategoryFieldProperty = Reg("CategoryField", "type", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty SeriesFieldProperty = Reg("SeriesField", string.Empty, OnData);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty InnerRadiusProperty = RegV("InnerRadius", 0d);
        public static readonly DependencyProperty StartAngleProperty = RegV("StartAngle", -90d);
        public static readonly DependencyProperty EndAngleProperty = RegV("EndAngle", 270d);
        public static readonly DependencyProperty CornerRadiusProperty = RegV("CornerRadius", 0d);
        public static readonly DependencyProperty RoseProperty = RegV("Rose", false);
        public static readonly DependencyProperty StackProperty = RegV("Stack", false);
        /// <summary>分组玫瑰：同一分类内多个系列按角度并排，各自用半径编码数值，对标「分组玫瑰图」。</summary>
        public static readonly DependencyProperty GroupedProperty = RegV("Grouped", false);
        /// <summary>等角玫瑰：每个分类角度相同，只用半径编码数值（对标「风向与风速」）。</summary>
        public static readonly DependencyProperty EqualAngleProperty = RegV("EqualAngle", false);
        public static readonly DependencyProperty LabelPositionProperty = RegV("LabelPosition", PieLabelPosition.Inside);
        public static readonly DependencyProperty ShowPercentProperty = RegV("ShowPercent", true);
        public static readonly DependencyProperty LabelFormatProperty = RegV("LabelFormat", string.Empty);
        public static readonly DependencyProperty CenterTitleProperty = RegV("CenterTitle", string.Empty);
        public static readonly DependencyProperty CenterValueProperty = RegV("CenterValue", string.Empty);
        public static readonly DependencyProperty ShowLegendProperty = RegV("ShowLegend", true);
        public static readonly DependencyProperty ShowTooltipProperty = RegV("ShowTooltip", true);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty SubtitleProperty = RegV("Subtitle", string.Empty);
        public static readonly DependencyProperty AnimateProperty = RegV("Animate", true);
        public static readonly DependencyProperty AnimationDurationProperty = RegV("AnimationDuration", 600);
        public static readonly DependencyProperty ChartMarginProperty = RegV("ChartMargin", 16d);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty TooltipBackgroundProperty = RegV<Brush?>("TooltipBackground", null);
        public static readonly DependencyProperty TooltipBorderBrushProperty = RegV<Brush?>("TooltipBorderBrush", null);

        /// <summary>标签模板，占位符 {0}=类别 {1}=数值 {2}=百分比；为空时用「类别 + 百分比」。</summary>
        public static readonly DependencyProperty LabelTemplateProperty = RegV("LabelTemplate", string.Empty);
        /// <summary>提示框模板，占位符同上；为空时用「类别 数值 (百分比)」。</summary>
        public static readonly DependencyProperty TooltipFormatProperty = RegV("TooltipFormat", string.Empty);
        /// <summary>扇区纹理填充。</summary>
        public static readonly DependencyProperty TextureProperty = RegV("Texture", PieTexture.None);
        /// <summary>联动分组名：同组饼图悬停同一类别时互相高亮（对标「双饼图联动」）。</summary>
        public static readonly DependencyProperty LinkedGroupProperty = RegV("LinkedGroup", string.Empty);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 CategoryField。<para>English: Gets or sets the CategoryField value.</para></summary>
        public string CategoryField { get => (string)GetValue(CategoryFieldProperty); set => SetValue(CategoryFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>获取或设置 SeriesField。<para>English: Gets or sets the SeriesField value.</para></summary>
        public string SeriesField { get => (string)GetValue(SeriesFieldProperty); set => SetValue(SeriesFieldProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>内半径比例（0~1），大于 0 即环图。</summary>
        public double InnerRadius { get => (double)GetValue(InnerRadiusProperty); set => SetValue(InnerRadiusProperty, value); }
        /// <summary>获取或设置 StartAngle。<para>English: Gets or sets the StartAngle value.</para></summary>
        public double StartAngle { get => (double)GetValue(StartAngleProperty); set => SetValue(StartAngleProperty, value); }
        /// <summary>获取或设置 EndAngle。<para>English: Gets or sets the EndAngle value.</para></summary>
        public double EndAngle { get => (double)GetValue(EndAngleProperty); set => SetValue(EndAngleProperty, value); }
        /// <summary>圆角。<para>English: Gets or sets the CornerRadius value.</para></summary>
        public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
        /// <summary>玫瑰图：半径随数值变化。</summary>
        public bool Rose { get => (bool)GetValue(RoseProperty); set => SetValue(RoseProperty, value); }
        /// <summary>玫瑰图径向堆叠（需 SeriesField）。</summary>
        public bool Stack { get => (bool)GetValue(StackProperty); set => SetValue(StackProperty, value); }
        /// <summary>获取或设置 Grouped。<para>English: Gets or sets the Grouped value.</para></summary>
        public bool Grouped { get => (bool)GetValue(GroupedProperty); set => SetValue(GroupedProperty, value); }
        /// <summary>获取或设置 EqualAngle。<para>English: Gets or sets the EqualAngle value.</para></summary>
        public bool EqualAngle { get => (bool)GetValue(EqualAngleProperty); set => SetValue(EqualAngleProperty, value); }
        /// <summary>获取或设置 LabelPosition。<para>English: Gets or sets the LabelPosition value.</para></summary>
        public PieLabelPosition LabelPosition { get => (PieLabelPosition)GetValue(LabelPositionProperty); set => SetValue(LabelPositionProperty, value); }
        /// <summary>获取或设置 ShowPercent。<para>English: Gets or sets the ShowPercent value.</para></summary>
        public bool ShowPercent { get => (bool)GetValue(ShowPercentProperty); set => SetValue(ShowPercentProperty, value); }
        /// <summary>获取或设置 LabelFormat。<para>English: Gets or sets the LabelFormat value.</para></summary>
        public string LabelFormat { get => (string)GetValue(LabelFormatProperty); set => SetValue(LabelFormatProperty, value); }
        /// <summary>获取或设置 CenterTitle。<para>English: Gets or sets the CenterTitle value.</para></summary>
        public string CenterTitle { get => (string)GetValue(CenterTitleProperty); set => SetValue(CenterTitleProperty, value); }
        /// <summary>获取或设置 CenterValue。<para>English: Gets or sets the CenterValue value.</para></summary>
        public string CenterValue { get => (string)GetValue(CenterValueProperty); set => SetValue(CenterValueProperty, value); }
        /// <summary>获取或设置 ShowLegend。<para>English: Gets or sets the ShowLegend value.</para></summary>
        public bool ShowLegend { get => (bool)GetValue(ShowLegendProperty); set => SetValue(ShowLegendProperty, value); }
        /// <summary>获取或设置 ShowTooltip。<para>English: Gets or sets the ShowTooltip value.</para></summary>
        public bool ShowTooltip { get => (bool)GetValue(ShowTooltipProperty); set => SetValue(ShowTooltipProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>副标题。<para>English: Gets or sets the Subtitle value.</para></summary>
        public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
        /// <summary>获取或设置 Animate。<para>English: Gets or sets the Animate value.</para></summary>
        public bool Animate { get => (bool)GetValue(AnimateProperty); set => SetValue(AnimateProperty, value); }
        /// <summary>获取或设置 AnimationDuration。<para>English: Gets or sets the AnimationDuration value.</para></summary>
        public int AnimationDuration { get => (int)GetValue(AnimationDurationProperty); set => SetValue(AnimationDurationProperty, value); }
        /// <summary>获取或设置 ChartMargin。<para>English: Gets or sets the ChartMargin value.</para></summary>
        public double ChartMargin { get => (double)GetValue(ChartMarginProperty); set => SetValue(ChartMarginProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }
        /// <summary>获取或设置 TooltipBackground。<para>English: Gets or sets the TooltipBackground value.</para></summary>
        public Brush? TooltipBackground { get => (Brush?)GetValue(TooltipBackgroundProperty); set => SetValue(TooltipBackgroundProperty, value); }
        /// <summary>获取或设置 TooltipBorderBrush。<para>English: Gets or sets the TooltipBorderBrush value.</para></summary>
        public Brush? TooltipBorderBrush { get => (Brush?)GetValue(TooltipBorderBrushProperty); set => SetValue(TooltipBorderBrushProperty, value); }
        /// <summary>获取或设置 LabelTemplate。<para>English: Gets or sets the LabelTemplate value.</para></summary>

        public string LabelTemplate { get => (string)GetValue(LabelTemplateProperty); set => SetValue(LabelTemplateProperty, value); }
        /// <summary>获取或设置 TooltipFormat。<para>English: Gets or sets the TooltipFormat value.</para></summary>
        public string TooltipFormat { get => (string)GetValue(TooltipFormatProperty); set => SetValue(TooltipFormatProperty, value); }
        /// <summary>获取或设置 Texture。<para>English: Gets or sets the Texture value.</para></summary>
        public PieTexture Texture { get => (PieTexture)GetValue(TextureProperty); set => SetValue(TextureProperty, value); }
        /// <summary>获取或设置 LinkedGroup。<para>English: Gets or sets the LinkedGroup value.</para></summary>
        public string LinkedGroup { get => (string)GetValue(LinkedGroupProperty); set => SetValue(LinkedGroupProperty, value); }

        // 联动：同组饼图共享一个「当前悬停类别」，任一图悬停时其余图同步高亮
        private static readonly Dictionary<string, string> _groupHover = new Dictionary<string, string>();
        private static readonly List<WeakReference<AntPieChart>> _peers = new List<WeakReference<AntPieChart>>();

        private void PublishHover(string? name)
        {
            if (string.IsNullOrEmpty(LinkedGroup)) return;
            if (name == null) _groupHover.Remove(LinkedGroup);
            else _groupHover[LinkedGroup] = name;
            _peers.RemoveAll(w => !w.TryGetTarget(out var t) || t == null);
            foreach (var w in _peers)
                if (w.TryGetTarget(out var peer) && peer != this && peer.LinkedGroup == LinkedGroup)
                    peer.InvalidateVisual();
        }

        private string? GroupHighlight() =>
            !string.IsNullOrEmpty(LinkedGroup) && _groupHover.TryGetValue(LinkedGroup, out var n) ? n : null;

        public event EventHandler<ChartClickEventArgs> ElementClick
        {
            add => AddHandler(ElementClickEvent, value);
            remove => RemoveHandler(ElementClickEvent, value);
        }
        public static readonly RoutedEvent ElementClickEvent = EventManager.RegisterRoutedEvent(
            "ElementClick", RoutingStrategy.Bubble, typeof(EventHandler<ChartClickEventArgs>), typeof(AntPieChart));

        private sealed class Slice
        {
            public string Name = string.Empty;
            public Brush Brush = Brushes.SteelBlue;
            public double Value;
            public double Start, Sweep;      // 度数
            public double Inner, Outer;      // 半径比例
            public bool Visible = true;
        }

        private readonly List<Slice> _slices = new();
        private readonly ChartAnimation _anim;
        private Point _center;
        private double _radius;
        private int _hover = -1;
        private readonly List<(int Index, Rect Rect)> _legendHits = new();
        private string _tipTitle = string.Empty;
        private readonly List<(Brush, string, string)> _tipRows = new();
        private Point _tipPos;
        private bool _tipVisible;

        public AntPieChart()
        {
            _anim = new ChartAnimation(InvalidateVisual);
            Loaded += (_, _) => Rebuild();
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
            SetResourceReference(TooltipBackgroundProperty, "AntBgElevatedBrush");
            SetResourceReference(TooltipBorderBrushProperty, "AntBorderSecondaryBrush");
            _peers.Add(new WeakReference<AntPieChart>(this));
        }

        public void ChangeData(IEnumerable? data) => Data = data;

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        private void Rebuild()
        {
            _slices.Clear(); _legendHits.Clear();
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            var palette = ChartKit.ResolvePalette(Palette);

            bool hasSeries = !string.IsNullOrWhiteSpace(SeriesField);
            if (!hasSeries)
            {
                var map = new Dictionary<string, Slice>(StringComparer.Ordinal);
                int pi = 0;
                foreach (var r in rows)
                {
                    string name = ChartKit.Label(ChartKit.GetField(r, CategoryField));
                    double v = ChartKit.ToDouble(ChartKit.GetField(r, ValueField));
                    if (double.IsNaN(v) || v < 0) v = 0;
                    if (!map.TryGetValue(name, out var s)) { s = new Slice { Name = name, Brush = palette[pi++ % palette.Count] }; map[name] = s; _slices.Add(s); }
                    s.Value += v;
                }
            }

            if (!hasSeries)
            {
                double total = _slices.Sum(s => s.Value);
                double a0 = StartAngle, span = EndAngle - StartAngle;
                foreach (var s in _slices)
                {
                    s.Start = a0;
                    s.Sweep = total > 0 ? s.Value / total * span : 0;
                    a0 += s.Sweep;
                    s.Inner = InnerRadius;
                    s.Outer = 1;
                }
                if (Rose)
                {
                    if (EqualAngle && _slices.Count > 0)
                    {
                        // 等角：每片角度一样，半径才表示数值
                        double each = span / _slices.Count;
                        double sa = StartAngle;
                        foreach (var s in _slices) { s.Start = sa; s.Sweep = each; sa += each; }
                    }
                    double max = _slices.Max(s => s.Value);
                    foreach (var s in _slices)
                    {
                        s.Inner = Math.Min(InnerRadius, 0.2);
                        s.Outer = 0.2 + 0.8 * (max > 0 ? s.Value / max : 0);
                    }
                }
            }
            else
            {
                // 按类别重建：行顺序决定类别
                _slices.Clear();
                var catTotals = new Dictionary<string, double>();
                var catList = new List<string>();
                var items = new List<(string Cat, string Ser, Brush B, double V)>();
                int ci = 0;
                var colors = new Dictionary<string, Brush>();
                foreach (var r in rows)
                {
                    string cat = ChartKit.Label(ChartKit.GetField(r, CategoryField));
                    string ser = ChartKit.Label(ChartKit.GetField(r, SeriesField));
                    if (!colors.ContainsKey(ser)) colors[ser] = palette[ci++ % palette.Count];
                    double v = ChartKit.ToDouble(ChartKit.GetField(r, ValueField));
                    if (double.IsNaN(v) || v < 0) v = 0;
                    items.Add((cat, ser, colors[ser], v));
                    if (!catTotals.ContainsKey(cat)) { catTotals[cat] = 0; catList.Add(cat); }
                    catTotals[cat] += v;
                }
                double total = catTotals.Values.Sum();
                double maxTotal = catTotals.Values.DefaultIfEmpty(0).Max();
                double a0 = StartAngle, span = EndAngle - StartAngle;
                foreach (var cat in catList)
                {
                    double sweep = total > 0 ? catTotals[cat] / total * span : 0;
                    var parts = items.Where(i => i.Cat == cat).ToList();
                    if (Grouped && parts.Count > 0)
                    {
                        // 分组：分类角度再按系列均分，半径各自编码数值
                        double each = sweep / parts.Count;
                        double localMax = parts.Max(x => x.V);
                        double ca = a0;
                        foreach (var it in parts)
                        {
                            double rr = Math.Min(InnerRadius, 0.2) + 0.8 * (localMax > 0 ? it.V / localMax : 0);
                            _slices.Add(new Slice { Name = it.Ser, Brush = it.B, Value = it.V, Start = ca, Sweep = each, Inner = Math.Min(InnerRadius, 0.2), Outer = rr });
                            ca += each;
                        }
                        a0 += sweep;
                        continue;
                    }
                    double cum = 0;
                    foreach (var it in parts)
                    {
                        double r0 = Rose ? Math.Min(InnerRadius, 0.2) + 0.8 * (maxTotal > 0 ? cum / maxTotal : 0) : InnerRadius;
                        double r1 = Rose ? Math.Min(InnerRadius, 0.2) + 0.8 * (maxTotal > 0 ? (cum + it.V) / maxTotal : 0) : 1;
                        _slices.Add(new Slice { Name = it.Ser, Brush = it.B, Value = it.V, Start = a0, Sweep = sweep, Inner = r0, Outer = r1 });
                        cum += it.V;
                    }
                    a0 += sweep;
                }
            }

            _anim.Duration = AnimationDuration;
            _anim.Enabled = Animate;
            _anim.Start();
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            _legendHits.Clear();

            double margin = ChartMargin;
            double y = margin;
            if (!string.IsNullOrEmpty(Title)) { dc.DrawText(ChartKit.Text(this, Title, 15, TextBrush ?? Brushes.Black, true), new Point(margin, y)); y += 24; }
            if (!string.IsNullOrEmpty(Subtitle)) { dc.DrawText(ChartKit.Text(this, Subtitle, 12, SecondaryTextBrush ?? Brushes.Gray), new Point(margin, y)); y += 18; }
            double legendH = 0;
            if (ShowLegend)
            {
                var names = _slices.Select(s => s.Name).Distinct().ToList();
                if (names.Count > 1 || _slices.Count > 1)
                {
                    // 先按可用宽度折行，再逐行绘制
                    var slots = names.Select(n => (Name: n, Text: ChartKit.Text(this, n, 12, Brushes.Black))).ToList();
                    var rowsLayout = new List<List<(string Name, FormattedText Text)>>();
                    var cur = new List<(string, FormattedText)>(); double cx = margin;
                    foreach (var sl in slots)
                    {
                        double need = 14 + sl.Text.Width + 18;
                        if (cx + need > w - margin && cur.Count > 0) { rowsLayout.Add(cur); cur = new(); cx = margin; }
                        cur.Add((sl.Name, sl.Text)); cx += need;
                    }
                    if (cur.Count > 0) rowsLayout.Add(cur);
                    legendH = rowsLayout.Count * 24;
                    foreach (var row in rowsLayout)
                    {
                        double x = margin;
                        foreach (var (n, ftPlain) in row)
                        {
                            var s = _slices.First(z => z.Name == n);
                            var ft = ChartKit.Text(this, n, 12, s.Visible ? (TextBrush ?? Brushes.Black) : (SecondaryTextBrush ?? Brushes.Gray));
                            dc.DrawRectangle(s.Visible ? s.Brush : ChartKit.WithOpacity(s.Brush, 0.3), null, new Rect(x, y + 4, 10, 10));
                            dc.DrawText(ft, new Point(x + 14, y));
                            _legendHits.Add((_slices.IndexOf(s), new Rect(x, y - 2, 14 + ft.Width + 4, 20)));
                            x += 14 + ft.Width + 18;
                        }
                        y += 24;
                    }
                    y -= legendH;
                }
            }

            double availH = h - y - legendH - margin;
            double size = Math.Min(w - margin * 2, availH);
            double labelPad = LabelPosition == PieLabelPosition.Inside || LabelPosition == PieLabelPosition.Hidden ? 0 : LabelPosition == PieLabelPosition.Spider ? Math.Min(56, size * 0.16) : Math.Min(90, size * 0.3);
            double r = Math.Max(10, size / 2 - labelPad);
            _radius = r;
            _center = new Point(w / 2, y + legendH + availH / 2);

            if (_slices.Count == 0)
            {
                var ft = ChartKit.Text(this, "暂无数据", 13, SecondaryTextBrush ?? Brushes.Gray);
                dc.DrawText(ft, new Point(w / 2 - ft.Width / 2, h / 2));
                return;
            }

            double g = _anim.Progress;
            var linked = GroupHighlight();
            foreach (var s in _slices)
            {
                if (s.Sweep <= 0) continue;
                var geo = RingSegment(_center, r * s.Inner, r * s.Outer, s.Start, s.Start + s.Sweep * g);
                Brush fill = _hover == _slices.IndexOf(s) || (linked != null && linked == s.Name)
                    ? ChartKit.Adjust(s.Brush, 0.12) : s.Brush;
                if (linked != null && linked != s.Name) fill = ChartKit.WithOpacity(fill, 0.28);
                dc.DrawGeometry(fill, null, geo);
                if (Texture != PieTexture.None) DrawTexture(dc, geo, s, linked);
            }

            if (InnerRadius > 0 && !Rose && (!string.IsNullOrEmpty(CenterTitle) || !string.IsNullOrEmpty(CenterValue)))
            {
                var t1 = ChartKit.Text(this, CenterValue, 22, TextBrush ?? Brushes.Black, true);
                dc.DrawText(t1, new Point(_center.X - t1.Width / 2, _center.Y - t1.Height - 2));
                var t2 = ChartKit.Text(this, CenterTitle, 12, SecondaryTextBrush ?? Brushes.Gray);
                dc.DrawText(t2, new Point(_center.X - t2.Width / 2, _center.Y + 2));
            }

            if (LabelPosition != PieLabelPosition.Hidden) DrawLabels(dc);
            DrawTooltip(dc);
        }

        /// <summary>纹理填充：把图案裁剪在扇区几何内，颜色取扇区色的深色版。</summary>
        private void DrawTexture(DrawingContext dc, Geometry geo, Slice s, string? linked)
        {
            var bounds = geo.Bounds;
            if (bounds.Width <= 0 || bounds.Height <= 0) return;
            Brush ink = ChartKit.Adjust(s.Brush, -0.35);
            if (linked != null && linked != s.Name) return;
            dc.PushClip(geo);
            switch (Texture)
            {
                case PieTexture.Hatch:
                    {
                        var pen = new Pen(ChartKit.WithOpacity(ink, 0.45), 1.6);
                        for (double x = bounds.Left - bounds.Height; x < bounds.Right; x += 8)
                            dc.DrawLine(pen, new Point(x, bounds.Bottom), new Point(x + bounds.Height, bounds.Top));
                        break;
                    }
                case PieTexture.Grid:
                    {
                        var pen = new Pen(ChartKit.WithOpacity(ink, 0.35), 1);
                        for (double x = bounds.Left; x <= bounds.Right; x += 8)
                            dc.DrawLine(pen, new Point(x, bounds.Top), new Point(x, bounds.Bottom));
                        for (double y = bounds.Top; y <= bounds.Bottom; y += 8)
                            dc.DrawLine(pen, new Point(bounds.Left, y), new Point(bounds.Right, y));
                        break;
                    }
                default:
                    {
                        var dot = ChartKit.WithOpacity(ink, 0.4);
                        for (double y = bounds.Top + 4; y <= bounds.Bottom; y += 9)
                            for (double x = bounds.Left + 4; x <= bounds.Right; x += 9)
                                dc.DrawEllipse(dot, null, new Point(x, y), 1.6, 1.6);
                        break;
                    }
            }
            dc.Pop();
        }

        private static Geometry RingSegment(Point c, double r0, double r1, double a0Deg, double a1Deg)
        {
            if (r1 <= r0 || a1Deg <= a0Deg) return new StreamGeometry();
            double a0 = a0Deg * Math.PI / 180, a1 = a1Deg * Math.PI / 180;
            var p0 = new Point(c.X + Math.Cos(a0) * r1, c.Y + Math.Sin(a0) * r1);
            var p1 = new Point(c.X + Math.Cos(a1) * r1, c.Y + Math.Sin(a1) * r1);
            var p2 = new Point(c.X + Math.Cos(a1) * r0, c.Y + Math.Sin(a1) * r0);
            var p3 = new Point(c.X + Math.Cos(a0) * r0, c.Y + Math.Sin(a0) * r0);
            var g = new StreamGeometry();
            using (var ctx = g.Open())
            {
                ctx.BeginFigure(p0, true, true);
                ctx.ArcTo(p1, new Size(r1, r1), 0, false, SweepDirection.Clockwise, true, false);
                if (r0 > 0) ctx.LineTo(p2, true, false);
                ctx.ArcTo(p3, new Size(r0, r0), 0, false, SweepDirection.Counterclockwise, true, false);
            }
            g.Freeze();
            return g;
        }

        private void DrawLabels(DrawingContext dc)
        {
            double total = _slices.Sum(s => s.Value);
            var spider = new List<(FormattedText Ft, bool Right, double TailX, Point P1, double Y)>();
            foreach (var s in _slices)
            {
                if (s.Sweep <= 0) continue;
                double mid = (s.Start + s.Sweep / 2) * Math.PI / 180;
                double pct = total > 0 ? s.Value / total * 100 : 0;
                string text = string.IsNullOrEmpty(LabelTemplate)
                    ? ChartKit.Label(s.Name) + (ShowPercent ? "  " + ChartKit.Format(string.IsNullOrEmpty(LabelFormat) ? "{0:0.#}%" : LabelFormat, pct) : "")
                    : string.Format(CultureInfo.CurrentCulture, LabelTemplate, ChartKit.Label(s.Name), ChartKit.Number(s.Value), pct.ToString("0.#", CultureInfo.CurrentCulture));
                var ft = ChartKit.Text(this, text, 11, TextBrush ?? Brushes.Black);
                double rIn = _radius * s.Inner, rOut = _radius * s.Outer;
                switch (LabelPosition)
                {
                    case PieLabelPosition.Inside:
                        {
                            double rr = rOut * (Rose ? 0.9 : (rIn + rOut) / 2 / _radius);
                            var p = new Point(_center.X + Math.Cos(mid) * rr, _center.Y + Math.Sin(mid) * rr);
                            var t = ChartKit.Text(this, text, 11, Brushes.White, true);
                            dc.DrawText(t, new Point(p.X - t.Width / 2, p.Y - t.Height / 2));
                            break;
                        }
                    case PieLabelPosition.Outside:
                        {
                            var p = new Point(_center.X + Math.Cos(mid) * (rOut + 8), _center.Y + Math.Sin(mid) * (rOut + 8));
                            double x = Math.Cos(mid) >= 0 ? p.X : p.X - ft.Width;
                            dc.DrawText(ft, new Point(x, p.Y - ft.Height / 2));
                            break;
                        }
                    case PieLabelPosition.Spider:
                        {
                            var p0 = new Point(_center.X + Math.Cos(mid) * (rOut + 4), _center.Y + Math.Sin(mid) * (rOut + 4));
                            var p1 = new Point(_center.X + Math.Cos(mid) * (rOut + 12), _center.Y + Math.Sin(mid) * (rOut + 12));
                            var pen = new Pen(SecondaryTextBrush ?? Brushes.Gray, 1);
                            if (pen.CanFreeze) pen.Freeze();
                            dc.DrawLine(pen, p0, p1);
                            bool right = Math.Cos(mid) >= 0;
                            spider.Add((ft, right, p1.X + (right ? 14 : -14), p1, p1.Y));
                            break;
                        }
                }
            }

            // 蜘蛛标签防重叠：按纵坐标贪心排布，与已占位矩形相交就下推
            var pen2 = new Pen(SecondaryTextBrush ?? Brushes.Gray, 1);
            if (pen2.CanFreeze) pen2.Freeze();
            var placed = new List<Rect>();
            foreach (var it in spider.OrderBy(x => x.Y))
            {
                double x = it.Right ? it.TailX + 3 : it.TailX - 3 - it.Ft.Width;
                var r = new Rect(x - 1, it.Y - it.Ft.Height / 2 - 1, it.Ft.Width + 2, it.Ft.Height + 2);
                bool moved = true;
                while (moved)
                {
                    moved = false;
                    foreach (var pr in placed)
                    {
                        if (r.IntersectsWith(pr))
                        {
                            r.Y = pr.Bottom + 2.5;
                            moved = true;
                        }
                    }
                }
                if (r.Bottom > ActualHeight - 4) r.Y = ActualHeight - 4 - r.Height;
                dc.DrawLine(pen2, it.P1, new Point(it.TailX, r.Y + r.Height / 2));
                dc.DrawText(it.Ft, new Point(r.X, r.Y));
                placed.Add(r);
            }
        }
        protected override void OnMouseLeave(MouseEventArgs e) { _hover = -1; _tipVisible = false; PublishHover(null); InvalidateVisual(); base.OnMouseLeave(e); }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            var p = e.GetPosition(this);
            int hit = -1;
            double dx = p.X - _center.X, dy = p.Y - _center.Y;
            double dist = Math.Sqrt(dx * dx + dy * dy);
            if (dist <= _radius && _radius > 0)
            {
                double ang = Math.Atan2(dy, dx) * 180 / Math.PI;
                if (ang < StartAngle) ang += 360;
                foreach (var s in _slices)
                {
                    double end = s.Start + s.Sweep * _anim.Progress;
                    if (ang >= s.Start && ang < end && dist >= _radius * s.Inner && dist <= _radius * s.Outer)
                    { hit = _slices.IndexOf(s); break; }
                }
            }
            if (hit != _hover)
            {
                _hover = hit;
                PublishHover(hit >= 0 ? _slices[hit].Name : null);
                _tipRows.Clear(); _tipVisible = false;
                if (hit >= 0)
                {
                    var s = _slices[hit];
                    double total = _slices.Sum(z => z.Value);
                    _tipTitle = s.Name;
                    double pct = total > 0 ? s.Value / total * 100 : 0;
                    if (!string.IsNullOrEmpty(TooltipFormat))
                        _tipRows.Add((s.Brush, string.Format(CultureInfo.CurrentCulture, TooltipFormat, ChartKit.Label(s.Name), ChartKit.Number(s.Value), pct.ToString("0.#", CultureInfo.CurrentCulture)), ""));
                    else
                        _tipRows.Add((s.Brush, ChartKit.Label(s.Name), ChartKit.Format(LabelFormat.Length > 0 ? LabelFormat : "{0}", s.Value) + "  (" + pct.ToString("0.#", CultureInfo.CurrentCulture) + "%)"));
                    _tipVisible = ShowTooltip;
                }
            }
            if (_tipVisible)
                _tipPos = ChartKit.PlaceTooltip(p, ChartKit.MeasureTooltip(this, _tipTitle, _tipRows), ActualWidth, ActualHeight);
            InvalidateVisual();
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            var p = e.GetPosition(this);
            foreach (var (index, rect) in _legendHits)
                if (rect.Contains(p))
                {
                    _slices[index].Visible = !_slices[index].Visible;
                    // 同名系列一起隐藏
                    foreach (var s in _slices) if (s.Name == _slices[index].Name) s.Visible = _slices[index].Visible;
                    InvalidateVisual(); return;
                }
            if (_hover >= 0)
            {
                var s = _slices[_hover];
                RaiseEvent(new ChartClickEventArgs(ElementClickEvent, this, _hover, s.Name,
                    new[] { new ChartDataPoint(s.Name, s.Value, null) }, null, p));
            }
            base.OnMouseLeftButtonDown(e);
        }

        private void DrawTooltip(DrawingContext dc)
        {
            if (!_tipVisible) return;
            ChartKit.DrawTooltip(dc, this, new Rect(_tipPos, ChartKit.MeasureTooltip(this, _tipTitle, _tipRows)), _tipTitle, _tipRows,
                TextBrush ?? Brushes.Black, TooltipBackground ?? Brushes.White, TooltipBorderBrush ?? Brushes.LightGray);
        }
    }
}
