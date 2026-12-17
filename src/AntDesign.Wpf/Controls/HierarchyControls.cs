using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    // ---------- 层级数据模型（Treemap / Sunburst / CirclePacking 共用） ----------
    // 数据行通过 NameField / ValueField / ParentField 读取；Parent 为空表示顶层。

    internal sealed class HierarchyNode
    {
        public string Name = "";
        public double Value;
        public string Parent = "";
        public List<HierarchyNode> Children = new();
        public double Total => Children.Count > 0 ? Children.Sum(c => c.Total) : Value;
        public Brush? Brush;
    }

    internal static class Hierarchy
    {
        public static List<HierarchyNode> Build(IEnumerable? data, string nameField, string valueField, string parentField, IEnumerable? palette, int maxDepth = 2)
        {
            var pal = ChartKit.ResolvePalette(palette);
            var all = new List<HierarchyNode>();
            var rows = new List<object>();
            if (data != null) foreach (var r in data) if (r != null) rows.Add(r);
            foreach (var r in rows)
            {
                var n = new HierarchyNode
                {
                    Name = ChartKit.Label(ChartKit.GetField(r, nameField)),
                    Value = ChartKit.ToDouble(ChartKit.GetField(r, valueField)),
                    Parent = string.IsNullOrEmpty(parentField) ? "" : ChartKit.Label(ChartKit.GetField(r, parentField)),
                };
                if (double.IsNaN(n.Value)) n.Value = 0;
                n.Brush = ChartKit.ToBrush(ChartKit.GetField(r, "color"));
                all.Add(n);
            }
            var byName = all.GroupBy(n => n.Name).ToDictionary(g => g.Key, g => g.First());
            var roots = new List<HierarchyNode>();
            foreach (var n in all)
            {
                if (n.Parent.Length > 0 && byName.TryGetValue(n.Parent, out var p) && !ReferenceEquals(p, n)) p.Children.Add(n);
                else roots.Add(n);
            }
            // 父节点已有自身值时合并
            foreach (var n in all) if (n.Children.Count > 0) n.Value = 0;
            int i = 0;
            foreach (var r in roots) { r.Brush ??= pal[i++ % pal.Count]; int j = 0; foreach (var c in r.Children) { c.Brush ??= ChartKit.Adjust(r.Brush, -0.1 + 0.25 * (j++ % 3)); } }
            return roots;
        }
    }

    // ==================== 矩形树图 ====================

    /// <summary>矩形树图：两级层级（顶层面积按总和切分，子项在父矩形内再切分），带标签和数值。<para>English: WPF implementation of the antd Treemap component.</para></summary>
    public sealed class AntTreemap : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntTreemap),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntTreemap)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntTreemap)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty NameFieldProperty = Reg("NameField", "name", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty ParentFieldProperty = Reg("ParentField", "parent", OnData);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", true);
        public static readonly DependencyProperty SelectedNameProperty = RegV("SelectedName", string.Empty);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        /// <summary>下钻根节点：填某个顶层分类名就只看它的子项，点击方块自动切换，点空白复位。</summary>
        public static readonly DependencyProperty RootNameProperty = RegV("RootName", string.Empty);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 NameField。<para>English: Gets or sets the NameField value.</para></summary>
        public string NameField { get => (string)GetValue(NameFieldProperty); set => SetValue(NameFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>获取或设置 ParentField。<para>English: Gets or sets the ParentField value.</para></summary>
        public string ParentField { get => (string)GetValue(ParentFieldProperty); set => SetValue(ParentFieldProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 SelectedName。<para>English: Gets or sets the SelectedName value.</para></summary>
        public string SelectedName { get => (string)GetValue(SelectedNameProperty); set => SetValue(SelectedNameProperty, value); }
        /// <summary>获取或设置 RootName。<para>English: Gets or sets the RootName value.</para></summary>
        public string RootName { get => (string)GetValue(RootNameProperty); set => SetValue(RootNameProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }

        private readonly List<(string Name, Rect Rect)> _hits = new();

        protected override void OnMouseLeftButtonDown(System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            var p = e.GetPosition(this);
            string? hitName = null;
            foreach (var (name, rect) in _hits)
                if (rect.Contains(p)) { hitName = name; break; }
            SetCurrentValue(RootNameProperty, hitName ?? string.Empty);
        }

        public AntTreemap() => SetResourceReference(TextBrushProperty, "AntTextBrush");

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        // 简化 squarify：按面积比例依次切当前矩形较长的一边
        private static void Squarify(List<(HierarchyNode Node, double Area)> items, Rect rect, List<(HierarchyNode Node, Rect Rect)> output, double total)
        {
            if (items.Count == 0 || rect.Width <= 0 || rect.Height <= 0) return;
            if (items.Count == 1)
            {
                output.Add((items[0].Node, rect));
                return;
            }
            double sum = items.Sum(i => i.Area);
            double ratio = items[0].Area / sum;
            // 比较两种切法得到的头部矩形长宽比，选更接近正方形的那种
            double wv = rect.Width * ratio, hh = rect.Height * ratio;
            double aspectV = rect.Width > 0 && wv > 0 ? Math.Max(rect.Height / wv, wv / rect.Height) : double.MaxValue;
            double aspectH = rect.Height > 0 && hh > 0 ? Math.Max(hh / rect.Width, rect.Width / hh) : double.MaxValue;
            Rect head, rest;
            if (aspectV <= aspectH)
            {
                head = new Rect(rect.X, rect.Y, wv, rect.Height);
                rest = new Rect(rect.X + wv, rect.Y, rect.Width - wv, rect.Height);
            }
            else
            {
                head = new Rect(rect.X, rect.Y, rect.Width, hh);
                rest = new Rect(rect.X, rect.Y + hh, rect.Width, rect.Height - hh);
            }
            output.Add((items[0].Node, head));
            Squarify(items.Skip(1).ToList(), rest, output, total);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var roots = Hierarchy.Build(Data, NameField, ValueField, ParentField, Palette);
            if (roots.Count == 0) return;
            if (!string.IsNullOrWhiteSpace(RootName))
            {
                var drill = roots.FirstOrDefault(r => r.Name == RootName);
                if (drill != null && drill.Children.Count > 0) roots = drill.Children;
            }
            double total = Math.Max(roots.Sum(r => r.Total), 1e-9);
            var rects = new List<(HierarchyNode Node, Rect Rect)>();
            _hits.Clear();
            Squarify(roots.Select(r => (r, r.Total)).ToList(), new Rect(0, 0, w, h), rects, total);

            foreach (var (node, rect) in rects)
            {
                if (node.Children.Count > 0) _hits.Add((node.Name, rect));
                dc.DrawRectangle(ChartKit.WithOpacity(node.Brush ?? Brushes.Gray, 0.55), new Pen(Brushes.White, 2), rect);
                if (node.Children.Count > 0)
                {
                    double inner = Math.Max(0, rect.Height - 20);
                    var sub = new List<(HierarchyNode, Rect)>();
                    Squarify(node.Children.Select(c => (c, Math.Max(c.Total, 1e-9))).ToList(), new Rect(rect.X + 2, rect.Y + 18, Math.Max(1, rect.Width - 4), Math.Max(1, rect.Height - 20)), sub, node.Total);
                    foreach (var (c, cr) in sub)
                    {
                        dc.DrawRectangle(c.Brush ?? node.Brush ?? Brushes.Gray, new Pen(Brushes.White, 1), cr);
                        if (ShowLabel && cr.Width > 30 && cr.Height > 14)
                            dc.DrawText(ChartKit.Fit(this, c.Name, 11, Brushes.White, cr.Width - 6), new Point(cr.X + 3, cr.Y + (cr.Height - 14) / 2));
                    }
                }
                else if (ShowLabel)
                    dc.DrawText(ChartKit.Fit(this, node.Name, 12, Brushes.White, rect.Width - 6), new Point(rect.X + 3, rect.Y + 3));
                if (rect.Width > 40 && rect.Height > 16)
                    dc.DrawText(ChartKit.Fit(this, node.Name, 12, Brushes.White, rect.Width - 6, true), new Point(rect.X + 4, rect.Y + 2));
            }
        }
    }

    // ==================== 旭日图 ====================

    /// <summary>旭日图：内环为顶层分组、外环为子项，扇区角度按数值占比，带标签。<para>English: WPF implementation of the antd Sunburst component.</para></summary>
    public sealed class AntSunburst : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntSunburst),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntSunburst)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntSunburst)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty NameFieldProperty = Reg("NameField", "name", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty ParentFieldProperty = Reg("ParentField", "parent", OnData);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", true);
        public static readonly DependencyProperty SelectedNameProperty = RegV("SelectedName", string.Empty);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        /// <summary>子扇区沿用父级色（同类同色，只靠深浅区分），对标「分类配色」。</summary>
        public static readonly DependencyProperty ColorByParentProperty = RegV("ColorByParent", false);
        /// <summary>外环标签排到圆外并拉引导线，对标「扇区标签」。</summary>
        public static readonly DependencyProperty LabelOutsideProperty = RegV("LabelOutside", false);
        /// <summary>下钻根节点：命中顶层分类时只展开它，点击扇区切换、点圆心复位。</summary>
        public static readonly DependencyProperty RootNameProperty = RegV("RootName", string.Empty);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 NameField。<para>English: Gets or sets the NameField value.</para></summary>
        public string NameField { get => (string)GetValue(NameFieldProperty); set => SetValue(NameFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>获取或设置 ParentField。<para>English: Gets or sets the ParentField value.</para></summary>
        public string ParentField { get => (string)GetValue(ParentFieldProperty); set => SetValue(ParentFieldProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 SelectedName。<para>English: Gets or sets the SelectedName value.</para></summary>
        public string SelectedName { get => (string)GetValue(SelectedNameProperty); set => SetValue(SelectedNameProperty, value); }
        /// <summary>获取或设置 RootName。<para>English: Gets or sets the RootName value.</para></summary>
        public string RootName { get => (string)GetValue(RootNameProperty); set => SetValue(RootNameProperty, value); }
        /// <summary>获取或设置 ColorByParent。<para>English: Gets or sets the ColorByParent value.</para></summary>
        public bool ColorByParent { get => (bool)GetValue(ColorByParentProperty); set => SetValue(ColorByParentProperty, value); }
        /// <summary>获取或设置 LabelOutside。<para>English: Gets or sets the LabelOutside value.</para></summary>
        public bool LabelOutside { get => (bool)GetValue(LabelOutsideProperty); set => SetValue(LabelOutsideProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }

        private Point _center;
        private readonly List<(string Name, double A0, double A1, double R0, double R1)> _hits = new();

        protected override void OnMouseLeftButtonDown(System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            var p = e.GetPosition(this);
            double dx = p.X - _center.X, dy = p.Y - _center.Y;
            double dist = Math.Sqrt(dx * dx + dy * dy);
            double ang = Math.Atan2(dy, dx) * 180 / Math.PI;
            if (ang < -90) ang += 360;
            if (dist < Math.Min(ActualWidth, ActualHeight) * 0.085)
            {
                // 点圆心：退一级（无上级则回根）
                var cur = RootName ?? string.Empty;
                int cut = cur.LastIndexOf('/');
                SetCurrentValue(RootNameProperty, cut > 0 ? cur.Substring(0, cut) : string.Empty);
                return;
            }
            foreach (var (name, a0, a1, r0, r1) in _hits)
                if (dist >= r0 && dist <= r1 && ang >= a0 && ang <= a1)
                {
                    var basePath = RootName ?? string.Empty;
                    SetCurrentValue(RootNameProperty, string.IsNullOrEmpty(basePath) ? name : basePath + "/" + name);
                    return;
                }
        }

        public AntSunburst() => SetResourceReference(TextBrushProperty, "AntTextBrush");

        protected override Size MeasureOverride(Size availableSize)
        {
            double s = Math.Min(double.IsInfinity(availableSize.Width) ? 420 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 420 : availableSize.Height);
            return new Size(s, s);
        }

        private static void Slice(DrawingContext dc, Point c, double r0, double r1, double a0, double a1, Brush brush)
        {
            bool large = Math.Abs(a1 - a0) > 180;
            var g = new StreamGeometry();
            using (var ctx = g.Open())
            {
                ctx.BeginFigure(P(c, r1, a0), true, true);
                ctx.ArcTo(P(c, r1, a1), new Size(r1, r1), 0, large, SweepDirection.Clockwise, true, false);
                ctx.LineTo(P(c, r0, a1), true, false);
                ctx.ArcTo(P(c, r0, a0), new Size(r0, r0), 0, large, SweepDirection.Counterclockwise, true, false);
            }
            g.Freeze();
            dc.DrawGeometry(brush, new Pen(Brushes.White, 1.5), g);
        }

        private static Point P(Point c, double r, double deg)
        {
            double rad = deg * Math.PI / 180;
            return new Point(c.X + Math.Cos(rad) * r, c.Y + Math.Sin(rad) * r);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var roots = Hierarchy.Build(Data, NameField, ValueField, ParentField, Palette);
            if (roots.Count == 0) return;
            // 下钻：只展开被点中的顶层分类
            if (!string.IsNullOrWhiteSpace(RootName))
            {
                var drill = roots.FirstOrDefault(r => r.Name == RootName);
                if (drill != null && drill.Children.Count > 0) roots = drill.Children;
            }
            double total = Math.Max(roots.Sum(r => r.Total), 1e-9);
            var c = new Point(w / 2, h / 2);
            _center = c;
            _hits.Clear();
            double r2 = Math.Min(w, h) / 2 - (LabelOutside ? 52 : 36);
            double r0 = Math.Min(w, h) * 0.08;
            double r1 = Math.Min(Math.Min(w, h) * 0.28, r0 + (r2 - r0) * 0.45);
            if (r2 <= r1 + 4) return;
            double a = -90;
            var text = TextBrush ?? Brushes.Black;
            foreach (var root in roots)
            {
                double span = root.Total / total * 360;
                bool hi = !string.IsNullOrWhiteSpace(SelectedName);
                var rootBrush = root.Brush ?? Brushes.Gray;
                if (hi) rootBrush = ChartKit.WithOpacity(rootBrush, root.Name == SelectedName ? 0.95 : 0.3);
                Slice(dc, c, r0, r1, a, a + span, rootBrush);
                _hits.Add((root.Name, a, a + span, r0, r1));
                if (ShowLabel && span > 20)
                {
                    var mid = P(c, (r0 + r1) / 2, a + span / 2);
                    var ft = ChartKit.Fit(this, root.Name, 11, Brushes.White, (r1 - r0) * 2);
                    dc.DrawText(ft, new Point(mid.X - ft.Width / 2, mid.Y - ft.Height / 2));
                }
                double ca = a;
                double childTotal = Math.Max(root.Children.Sum(x => x.Total), 1e-9);
                foreach (var ch in root.Children)
                {
                    double cs = ch.Total / childTotal * span;
                    var chBrush = ch.Brush ?? root.Brush ?? Brushes.Gray;
                    if (ColorByParent) chBrush = ChartKit.Adjust(root.Brush ?? Brushes.Gray, 0.12 * (root.Children.IndexOf(ch) % 3 + 1));
                    if (hi) chBrush = ChartKit.WithOpacity(chBrush, ch.Name == SelectedName || root.Name == SelectedName ? 0.95 : 0.3);
                    if (cs > 0.1)
                    {
                        Slice(dc, c, r1, r2, ca, ca + cs, chBrush);
                        _hits.Add((ch.Name, ca, ca + cs, r1, r2));
                    }
                    if (ShowLabel && cs > (LabelOutside ? 9 : 14))
                    {
                        if (LabelOutside)
                        {
                            // 外侧标签：从扇区中点拉一条折线到圆外，文字避让左右
                            double midDeg = ca + cs / 2;
                            var p1 = P(c, r2 + 2, midDeg);
                            var p2 = P(c, r2 + 12, midDeg);
                            var pen = new Pen(ChartKit.WithOpacity(text, 0.45), 1);
                            dc.DrawLine(pen, p1, p2);
                            bool right = Math.Cos(midDeg * Math.PI / 180) >= 0;
                            var ft = ChartKit.Fit(this, ch.Name, 11, text, Math.Max(60, r2 * 0.9));
                            var lp = new Point(right ? p2.X + 4 : p2.X - 4 - ft.Width, p2.Y - ft.Height / 2);
                            dc.DrawText(ft, lp);
                        }
                        else
                        {
                            var mid = P(c, (r1 + r2) / 2, ca + cs / 2);
                            var ft = ChartKit.Fit(this, ch.Name, 11, text, (r2 - r1) * 1.5);
                            dc.DrawText(ft, new Point(mid.X - ft.Width / 2, mid.Y - ft.Height / 2));
                        }
                    }
                    ca += cs;
                }
                a += span;
            }
        }
    }

    // ==================== 桑基图 ====================

    /// <summary>桑基图：SourceField → TargetField 的流向带，宽度按 ValueField 占比，按来源着色，节点按层级分列。<para>English: WPF implementation of the antd Sankey Chart component.</para></summary>
    public sealed class AntSankeyChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntSankeyChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntSankeyChart)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntSankeyChart)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty SourceFieldProperty = Reg("SourceField", "source", OnData);
        public static readonly DependencyProperty TargetFieldProperty = Reg("TargetField", "target", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", true);
        public static readonly DependencyProperty SelectedNameProperty = RegV("SelectedName", string.Empty);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 SourceField。<para>English: Gets or sets the SourceField value.</para></summary>
        public string SourceField { get => (string)GetValue(SourceFieldProperty); set => SetValue(SourceFieldProperty, value); }
        /// <summary>获取或设置 TargetField。<para>English: Gets or sets the TargetField value.</para></summary>
        public string TargetField { get => (string)GetValue(TargetFieldProperty); set => SetValue(TargetFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 SelectedName。<para>English: Gets or sets the SelectedName value.</para></summary>
        public string SelectedName { get => (string)GetValue(SelectedNameProperty); set => SetValue(SelectedNameProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }

        public AntSankeyChart() => SetResourceReference(TextBrushProperty, "AntTextBrush");

        /// <summary>节点按流量从大到小排列（对标官网「桑基图节点排序」）。</summary>
        public static readonly DependencyProperty SortByValueProperty = RegV("SortByValue", false);
        /// <summary>连线按目标节点着色；false 时按来源节点着色。</summary>
        public static readonly DependencyProperty LinkColorByTargetProperty = RegV("LinkColorByTarget", false);
        /// <summary>获取或设置 SortByValue。<para>English: Gets or sets the SortByValue value.</para></summary>

        public bool SortByValue { get => (bool)GetValue(SortByValueProperty); set => SetValue(SortByValueProperty, value); }
        /// <summary>获取或设置 LinkColorByTarget。<para>English: Gets or sets the LinkColorByTarget value.</para></summary>
        public bool LinkColorByTarget { get => (bool)GetValue(LinkColorByTargetProperty); set => SetValue(LinkColorByTargetProperty, value); }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 400 : availableSize.Height);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            var links = rows.Select(r => (S: ChartKit.Label(ChartKit.GetField(r, SourceField)), T: ChartKit.Label(ChartKit.GetField(r, TargetField)),
                V: ChartKit.ToDouble(ChartKit.GetField(r, ValueField)))).Where(l => !double.IsNaN(l.V) && l.V > 0).ToList();
            if (links.Count == 0) return;
            var palette = ChartKit.ResolvePalette(Palette);
            var text = TextBrush ?? Brushes.Black;

            // 节点分层：从无入边的节点开始 BFS
            var nodes = links.SelectMany(l => new[] { l.S, l.T }).Distinct().ToList();
            var depth = nodes.ToDictionary(n => n, _ => -1);
            var incoming = links.Select(l => l.T).ToHashSet();
            var queue = new Queue<string>(nodes.Where(n => !incoming.Contains(n)));
            foreach (var n in queue) depth[n] = 0;
            while (queue.Count > 0)
            {
                var n = queue.Dequeue();
                foreach (var l in links.Where(l => l.S == n))
                    if (depth[l.T] < 0) { depth[l.T] = depth[n] + 1; queue.Enqueue(l.T); }
            }
            foreach (var n in nodes.Where(n => depth[n] < 0)) depth[n] = 0;
            int maxDepth = depth.Values.Max();
            double inMax = nodes.Max(n => Math.Max(links.Where(l => l.S == n).Sum(l => l.V), links.Where(l => l.T == n).Sum(l => l.V)));
            double plotH = h - 20;
            var colNodes = nodes.GroupBy(n => depth[n]).OrderBy(g => g.Key).ToList();
            // 以最挤的一列（含间隙）为准定比例尺，保证节点不会超出画布
            double gap = 24;
            double maxColSum = colNodes.Max(col => col.Sum(n => Math.Max(links.Where(l => l.S == n).Sum(l => l.V), links.Where(l => l.T == n).Sum(l => l.V))));
            double scale = Math.Max(1e-9, (plotH - gap * Math.Max(0, colNodes.Max(c => c.Count()) - 1)) / Math.Max(1e-9, maxColSum));
            double colW = (w - 120) / Math.Max(1, maxDepth), nodeW = 10;
            var pos = new Dictionary<string, (double X, double Y, double H, Brush B)>();
            int colorIdx = 0;
            foreach (var col in colNodes)
            {
                double y = 10;
                var ordered = SortByValue
                    ? col.OrderByDescending(n => Math.Max(links.Where(l => l.S == n).Sum(l => l.V), links.Where(l => l.T == n).Sum(l => l.V))).ToList()
                    : col.ToList();
                foreach (var n in ordered)
                {
                    double nh = Math.Max(6, Math.Max(links.Where(l => l.S == n).Sum(l => l.V), links.Where(l => l.T == n).Sum(l => l.V)) * scale);
                    pos[n] = (60 + col.Key * colW, y, nh, palette[(colorIdx++) % palette.Count]);
                    y += nh + gap;
                }
            }
            double Scale(double v) => v * scale;

            // 连线：厚度与节点高度使用同一比例尺，按来源/目标顺序依次错开
            var sOff = new Dictionary<string, double>(); var tOff = new Dictionary<string, double>();
            foreach (var l in links)
            {
                var (sx, sy, sh, sb) = pos[l.S]; var (tx, ty, th, tb) = pos[l.T];
                double lh = Scale(l.V);
                sOff.TryGetValue(l.S, out var so); tOff.TryGetValue(l.T, out var to);
                double y0 = sy + Math.Min(so, Math.Max(0, sh - lh)), y1 = ty + Math.Min(to, Math.Max(0, th - lh));
                sOff[l.S] = so + lh; tOff[l.T] = to + lh;
                double x0 = sx + nodeW, x1 = tx;
                double mid = (x0 + x1) / 2;
                var g = new StreamGeometry();
                using (var ctx = g.Open())
                {
                    ctx.BeginFigure(new Point(x0, y0), true, true);
                    ctx.BezierTo(new Point(mid, y0), new Point(mid, y1), new Point(x1, y1), true, false);
                    ctx.LineTo(new Point(x1, y1 + lh), true, false);
                    ctx.BezierTo(new Point(mid, y1 + lh), new Point(mid, y0 + lh), new Point(x0, y0 + lh), true, false);
                }
                g.Freeze();
                dc.DrawGeometry(ChartKit.WithOpacity(LinkColorByTarget ? tb : sb, 0.45), null, g);
            }

            // 节点
            foreach (var (name, p) in pos)
            {
                dc.DrawRectangle(p.B, null, new Rect(p.X, p.Y, nodeW, p.H));
                if (ShowLabel)
                {
                    var ft = ChartKit.Text(this, name, 11, text);
                    bool right = p.X + nodeW + 6 + ft.Width < w;
                    dc.DrawText(ft, new Point(right ? p.X + nodeW + 6 : p.X - ft.Width - 6, p.Y + p.H / 2 - ft.Height / 2));
                }
            }
        }
    }

    // ==================== 词云 ====================

    /// <summary>词云：字号按权重缩放，阿基米德螺旋避让布局，按调色板着色。</summary>
    /// <summary>词云轮廓：把词限制在圆 / 心形 / 星形 / 菱形内排布。</summary>
    public enum WordCloudMask { None, Circle, Heart, Star, Diamond }
    /// <summary>词云：按权重排布关键词<para>English: WPF implementation of the antd Word Cloud component.</para></summary>

    public sealed class AntWordCloud : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntWordCloud),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntWordCloud)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntWordCloud)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty WordFieldProperty = Reg("WordField", "word", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty MinFontSizeProperty = RegV("MinFontSize", 12d);
        public static readonly DependencyProperty MaxFontSizeProperty = RegV("MaxFontSize", 48d);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty MaskProperty = RegV("Mask", WordCloudMask.None);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 WordField。<para>English: Gets or sets the WordField value.</para></summary>
        public string WordField { get => (string)GetValue(WordFieldProperty); set => SetValue(WordFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>获取或设置 MinFontSize。<para>English: Gets or sets the MinFontSize value.</para></summary>
        public double MinFontSize { get => (double)GetValue(MinFontSizeProperty); set => SetValue(MinFontSizeProperty, value); }
        /// <summary>获取或设置 MaxFontSize。<para>English: Gets or sets the MaxFontSize value.</para></summary>
        public double MaxFontSize { get => (double)GetValue(MaxFontSizeProperty); set => SetValue(MaxFontSizeProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>获取或设置 Mask。<para>English: Gets or sets the Mask value.</para></summary>
        public WordCloudMask Mask { get => (WordCloudMask)GetValue(MaskProperty); set => SetValue(MaskProperty, value); }

        public AntWordCloud() { }

        /// <summary>落点是否在轮廓内（以画布中心为原点、半径取画布短边一半）。</summary>
        private bool InsideMask(Point p, double w, double h)
        {
            if (Mask == WordCloudMask.None) return true;
            double cx = w / 2, cy = h / 2;
            double nx = (p.X - cx) / (w * 0.46), ny = (p.Y - cy) / (h * 0.46);
            switch (Mask)
            {
                case WordCloudMask.Circle:
                    return nx * nx + ny * ny <= 1;
                case WordCloudMask.Diamond:
                    return Math.Abs(nx) + Math.Abs(ny) <= 1;
                case WordCloudMask.Star:
                    {
                        double r = Math.Sqrt(nx * nx + ny * ny);
                        double a = Math.Atan2(ny, nx) + Math.PI / 2;
                        double k = 0.55 + 0.45 * Math.Abs(Math.Cos(a * 2.5));
                        return r <= k;
                    }
                default: // Heart
                    {
                        double x = nx * 1.15, y = -ny * 1.15 + 0.25;
                        double v = x * x + y * y - 0.6;
                        return v * v * v - x * x * y * y * y * 0.6 <= 0;
                    }
            }
        }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 320 : availableSize.Height);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            var words = rows.Select(r => (W: ChartKit.Label(ChartKit.GetField(r, WordField)), V: ChartKit.ToDouble(ChartKit.GetField(r, ValueField))))
                .Where(x => x.W.Length > 0 && !double.IsNaN(x.V)).OrderByDescending(x => x.V).ToList();
            if (words.Count == 0) return;
            var palette = ChartKit.ResolvePalette(Palette);
            double vmin = words.Min(x => x.V), vmax = Math.Max(words.Max(x => x.V), vmin + 1e-9);
            var placed = new List<Rect>();
            var c = new Point(w / 2, h / 2);
            int placedCount = 0;
            foreach (var (word, v) in words)
            {
                double size = MinFontSize + (v - vmin) / (vmax - vmin) * Math.Max(0, MaxFontSize - MinFontSize);
                var ft = ChartKit.Text(this, word, size, palette[placedCount % palette.Count], true);
                double angle = 0, r = 0;
                bool ok = false;
                for (int i = 0; i < 600 && !ok; i++)
                {
                    var p = new Point(c.X + Math.Cos(angle) * r - ft.Width / 2, c.Y + Math.Sin(angle) * r - ft.Height / 2);
                    var rect = new Rect(p, new Size(ft.Width, ft.Height));
                    var mid = new Point(rect.Left + rect.Width / 2, rect.Top + rect.Height / 2);
                    if (rect.Left >= 0 && rect.Top >= 0 && rect.Right <= w && rect.Bottom <= h
                        && InsideMask(mid, w, h)
                        && !placed.Any(o => o.IntersectsWith(rect))) { ok = true; dc.DrawText(ft, p); placed.Add(rect); }
                    angle += 0.35; r += 0.3;
                }
                if (ok) placedCount++;
                if (!ok && r > Math.Max(w, h)) break;
            }
        }
    }

    // ==================== 圆形打包 ====================

    /// <summary>圆形打包：顶层分组装进大圆，子项小圆在组内沿同心环排布，面积按数值。<para>English: WPF implementation of the antd Circle Packing component.</para></summary>
    public sealed class AntCirclePacking : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntCirclePacking),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntCirclePacking)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntCirclePacking)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty NameFieldProperty = Reg("NameField", "name", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty ParentFieldProperty = Reg("ParentField", "parent", OnData);
        public static readonly DependencyProperty ShowLabelProperty = RegV("ShowLabel", true);
        public static readonly DependencyProperty SelectedNameProperty = RegV("SelectedName", string.Empty);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 NameField。<para>English: Gets or sets the NameField value.</para></summary>
        public string NameField { get => (string)GetValue(NameFieldProperty); set => SetValue(NameFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>获取或设置 ParentField。<para>English: Gets or sets the ParentField value.</para></summary>
        public string ParentField { get => (string)GetValue(ParentFieldProperty); set => SetValue(ParentFieldProperty, value); }
        /// <summary>获取或设置 ShowLabel。<para>English: Gets or sets the ShowLabel value.</para></summary>
        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
        /// <summary>获取或设置 SelectedName。<para>English: Gets or sets the SelectedName value.</para></summary>
        public string SelectedName { get => (string)GetValue(SelectedNameProperty); set => SetValue(SelectedNameProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }

        public static readonly DependencyProperty PaddingProperty = RegV("Padding", 2d);

        public AntCirclePacking() => SetResourceReference(TextBrushProperty, "AntTextBrush");

        /// <summary>子圆之间的最小间距（像素）。</summary>
        public double Padding { get => (double)GetValue(PaddingProperty); set => SetValue(PaddingProperty, value); }

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 640 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 420 : availableSize.Height);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var roots = Hierarchy.Build(Data, NameField, ValueField, ParentField, Palette);
            if (roots.Count == 0) return;
            double total = Math.Max(roots.Sum(r => r.Total), 1e-9);
            var text = TextBrush ?? Brushes.Black;
            int cols = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(roots.Count)));
            int rowsN = (int)Math.Ceiling(roots.Count / (double)cols);
            double cellW = w / cols, cellH = (h - 10) / rowsN;
            double maxR = Math.Min(cellW, cellH) / 2 - 26;
            for (int gi = 0; gi < roots.Count; gi++)
            {
                var root = roots[gi];
                double R = Math.Min(maxR, Math.Sqrt(root.Total / total * roots.Count) * maxR);
                R = Math.Max(10, R);
                var c = new Point(cellW * (gi % cols) + cellW / 2, cellH * (gi / cols) + cellH / 2 - 6);
                dc.DrawEllipse(ChartKit.WithOpacity(root.Brush ?? Brushes.Gray, 0.12), new Pen(ChartKit.WithOpacity(root.Brush ?? Brushes.Gray, 0.6), 1.5), c, R, R);
                // 子圆：面积按占比，沿同心环排布
                double childTotal = Math.Max(root.Children.Sum(ch => ch.Total), 1e-9);
                var sorted = root.Children.OrderByDescending(ch => ch.Total).ToList();
                double ringR = 0, ringAngle = 0, ringMax = 0;
                // 先按面积占比开方给自然半径排成同心环，再整体缩放到刚好放进组圆
                bool first = true;
                var placed = new List<(double Cr, Point P, HierarchyNode Node)>();
                foreach (var ch in sorted)
                {
                    double cr = Math.Max(2, Math.Sqrt(Math.Max(ch.Total, 1e-9) / childTotal) * R * 0.6);
                    Point p;
                    if (first) { p = c; ringMax = cr; first = false; }
                    else
                    {
                        double pad = Math.Max(1, Padding);
                        if (ringR == 0) ringR = ringMax + cr + pad;
                        double step = (cr * 2 + pad) / Math.Max(1, ringR);
                        if (ringAngle + step > Math.PI * 2) { ringR += ringMax + cr + pad; ringAngle = 0; ringMax = cr; }
                        p = new Point(c.X + Math.Cos(ringAngle) * ringR, c.Y + Math.Sin(ringAngle) * ringR);
                        ringAngle += step;
                        ringMax = Math.Max(ringMax, cr);
                    }
                    placed.Add((cr, p, ch));
                }
                double maxExt = placed.Count == 0 ? 1 : placed.Max(x => (x.P - c).Length + x.Cr);
                double f = maxExt > R - Math.Max(1, Padding) ? (R - Math.Max(1, Padding)) / Math.Max(1e-9, maxExt) : 1;
                foreach (var (cr0, p0, ch) in placed)
                {
                    double cr = Math.Max(2, cr0 * f);
                    var p = c + (p0 - c) * f;
                    dc.DrawEllipse(ch.Brush ?? root.Brush ?? Brushes.Gray, new Pen(Brushes.White, 1), p, cr, cr);
                    if (ShowLabel && cr > 10) dc.DrawText(ChartKit.Fit(this, ch.Name, 10, Brushes.White, cr * 1.6), new Point(p.X - cr * 0.8, p.Y - 7));
                }
                var gf = ChartKit.Text(this, root.Name, 12, text, true);
                dc.DrawText(gf, new Point(c.X - gf.Width / 2, c.Y + R + 6));
            }
        }
    }

    // ==================== 韦恩图 ====================

    /// <summary>韦恩图数据项：一个集合（名称 + 数值 + 颜色）。<para>English: WPF implementation of the antd Venn Set component.</para></summary>
    public sealed class AntVennSet
    {
        /// <summary>获取或设置 Name。<para>English: Gets or sets the Name value.</para></summary>
        public string Name { get; set; } = "";
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>
        public double Value { get; set; }
        /// <summary>获取或设置 Brush。<para>English: Gets or sets the Brush value.</para></summary>
        public Brush? Brush { get; set; }
    }

    /// <summary>韦恩图：2～3 个集合的交叠圆，集合面积按数值，交集数值由 IntersectionAB / AC / BC / ABC 给出。<para>English: WPF implementation of the antd Venn Chart component.</para></summary>
    public sealed class AntVennChart : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(AntVennChart),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        private static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((AntVennChart)d).InvalidateVisual());
        private static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((AntVennChart)d).InvalidateVisual();

        public static readonly DependencyProperty SetsProperty = Reg<IEnumerable?>("Sets", null, OnData);
        public static readonly DependencyProperty IntersectionABProperty = RegV("IntersectionAB", double.NaN);
        public static readonly DependencyProperty IntersectionACProperty = RegV("IntersectionAC", double.NaN);
        public static readonly DependencyProperty IntersectionBCProperty = RegV("IntersectionBC", double.NaN);
        public static readonly DependencyProperty IntersectionABCProperty = RegV("IntersectionABC", double.NaN);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);

        /// <summary>鼠标悬停高亮：命中哪个集合圆就提亮它、压暗其它圆。</summary>
        public static readonly DependencyProperty InteractiveProperty = RegV("Interactive", false);
        /// <summary>获取或设置 Sets。<para>English: Gets or sets the Sets value.</para></summary>

        public IEnumerable? Sets { get => (IEnumerable?)GetValue(SetsProperty); set => SetValue(SetsProperty, value); }
        /// <summary>获取或设置 IntersectionAB。<para>English: Gets or sets the IntersectionAB value.</para></summary>
        public double IntersectionAB { get => (double)GetValue(IntersectionABProperty); set => SetValue(IntersectionABProperty, value); }
        /// <summary>获取或设置 IntersectionAC。<para>English: Gets or sets the IntersectionAC value.</para></summary>
        public double IntersectionAC { get => (double)GetValue(IntersectionACProperty); set => SetValue(IntersectionACProperty, value); }
        /// <summary>获取或设置 IntersectionBC。<para>English: Gets or sets the IntersectionBC value.</para></summary>
        public double IntersectionBC { get => (double)GetValue(IntersectionBCProperty); set => SetValue(IntersectionBCProperty, value); }
        /// <summary>获取或设置 IntersectionABC。<para>English: Gets or sets the IntersectionABC value.</para></summary>
        public double IntersectionABC { get => (double)GetValue(IntersectionABCProperty); set => SetValue(IntersectionABCProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 Interactive。<para>English: Gets or sets the Interactive value.</para></summary>

        public bool Interactive { get => (bool)GetValue(InteractiveProperty); set => SetValue(InteractiveProperty, value); }

        private int _hoverSet = -1;
        private readonly List<(Point Center, double R)> _hits = new();

        protected override void OnMouseMove(System.Windows.Input.MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!Interactive) return;
            var p = e.GetPosition(this);
            int hit = -1;
            for (int i = 0; i < _hits.Count; i++)
            {
                var (c, r) = _hits[i];
                double dx = p.X - c.X, dy = p.Y - c.Y;
                if (dx * dx + dy * dy <= r * r) { hit = i; break; }
            }
            if (hit != _hoverSet) { _hoverSet = hit; InvalidateVisual(); }
        }

        protected override void OnMouseLeave(System.Windows.Input.MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoverSet != -1) { _hoverSet = -1; InvalidateVisual(); }
        }

        public AntVennChart() => SetResourceReference(TextBrushProperty, "AntTextBrush");

        protected override Size MeasureOverride(Size availableSize) =>
            new(double.IsInfinity(availableSize.Width) ? 480 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 360 : availableSize.Height);

        private static double Radius(double v) => Math.Sqrt(Math.Max(0, v));

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var sets = new List<AntVennSet>();
            if (Sets != null) foreach (var s in Sets) if (s is AntVennSet v) sets.Add(v);
            if (sets.Count < 2) return;
            var palette = ChartKit.DefaultPalette.Select(c => (Brush)(ChartKit.TryBrush(c) ?? Brushes.Gray)).ToList();
            var text = TextBrush ?? Brushes.Black;
            double maxV = Math.Max(1, sets.Max(s => s.Value));
            double R = Math.Min(w, h) * 0.32;
            double scale = R / Radius(maxV);
            var centers = new List<Point>();
            if (sets.Count == 2)
            {
                double r0 = Radius(sets[0].Value) * scale, r1 = Radius(sets[1].Value) * scale;
                double d = double.IsNaN(IntersectionAB) ? (r0 + r1) * 0.6 : Math.Max(Math.Abs(r0 - r1) + 2, (r0 + r1) * 0.62);
                centers.Add(new Point(w / 2 - d / 2, h / 2)); centers.Add(new Point(w / 2 + d / 2, h / 2));
            }
            else
            {
                double ang = -Math.PI / 2;
                for (int i = 0; i < sets.Count && i < 3; i++) { centers.Add(new Point(w / 2 + Math.Cos(ang) * R * 0.5, h / 2 + Math.Sin(ang) * R * 0.5)); ang += Math.PI * 2 / 3; }
            }
            _hits.Clear();
            for (int i = 0; i < sets.Count && i < 3; i++)
            {
                var b = sets[i].Brush ?? palette[i];
                double r = Radius(sets[i].Value) * scale;
                double op = 0.5;
                if (Interactive && _hoverSet >= 0) op = _hoverSet == i ? 0.7 : 0.16;
                dc.DrawEllipse(ChartKit.WithOpacity(b, op), new Pen(b, _hoverSet == i ? 3 : 2), centers[i], r, r);
                _hits.Add((centers[i], r));
                var ft = ChartKit.Text(this, sets[i].Name + "  " + ChartKit.Number(sets[i].Value), 12, text, true);
                var lp = new Point(centers[i].X + (centers[i].X - w / 2) * 0.55, centers[i].Y + (centers[i].Y - h / 2) * 0.55);
                dc.DrawText(ft, new Point(lp.X - ft.Width / 2, lp.Y - ft.Height / 2));
            }
            if (sets.Count == 2 && !double.IsNaN(IntersectionAB))
            {
                var ft = ChartKit.Text(this, ChartKit.Number(IntersectionAB), 12, text, true);
                var mid = new Point((centers[0].X + centers[1].X) / 2, (centers[0].Y + centers[1].Y) / 2);
                dc.DrawText(ft, new Point(mid.X - ft.Width / 2, mid.Y - ft.Height / 2));
            }
            if (sets.Count >= 3 && !double.IsNaN(IntersectionABC))
            {
                var ft = ChartKit.Text(this, ChartKit.Number(IntersectionABC), 12, text, true);
                dc.DrawText(ft, new Point(w / 2 - ft.Width / 2, h / 2 - ft.Height / 2));
            }
        }
    }
}
