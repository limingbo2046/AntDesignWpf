using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>关系图基类：统一数据字段、调色板与排版辅助，子类只负责具体布局与绘制。</summary>
    public abstract class RelationChartBase : FrameworkElement
    {
        protected static DependencyProperty Reg<T>(string name, T def, Action<DependencyObject, DependencyPropertyChangedEventArgs> changed)
            => DependencyProperty.Register(name, typeof(T), typeof(RelationChartBase),
                new FrameworkPropertyMetadata(def, (d, e) => changed(d, e)));
        protected static DependencyProperty RegV<T>(string name, T def) => Reg(name, def, (d, e) => ((RelationChartBase)d).InvalidateVisual());
        protected static void OnData(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((RelationChartBase)d).InvalidateVisual();

        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null, OnData);
        public static readonly DependencyProperty NameFieldProperty = Reg("NameField", "name", OnData);
        public static readonly DependencyProperty ParentFieldProperty = Reg("ParentField", "parent", OnData);
        public static readonly DependencyProperty SourceFieldProperty = Reg("SourceField", "source", OnData);
        public static readonly DependencyProperty TargetFieldProperty = Reg("TargetField", "target", OnData);
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value", OnData);
        public static readonly DependencyProperty TitleProperty = RegV("Title", string.Empty);
        public static readonly DependencyProperty TextBrushProperty = RegV<Brush?>("TextBrush", null);
        public static readonly DependencyProperty SecondaryTextBrushProperty = RegV<Brush?>("SecondaryTextBrush", null);
        public static readonly DependencyProperty PaletteProperty = RegV<IEnumerable?>("Palette", null);
        /// <summary>获取或设置 Data。<para>English: Gets or sets the Data value.</para></summary>

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }
        /// <summary>获取或设置 NameField。<para>English: Gets or sets the NameField value.</para></summary>
        public string NameField { get => (string)GetValue(NameFieldProperty); set => SetValue(NameFieldProperty, value); }
        /// <summary>获取或设置 ParentField。<para>English: Gets or sets the ParentField value.</para></summary>
        public string ParentField { get => (string)GetValue(ParentFieldProperty); set => SetValue(ParentFieldProperty, value); }
        /// <summary>获取或设置 SourceField。<para>English: Gets or sets the SourceField value.</para></summary>
        public string SourceField { get => (string)GetValue(SourceFieldProperty); set => SetValue(SourceFieldProperty, value); }
        /// <summary>获取或设置 TargetField。<para>English: Gets or sets the TargetField value.</para></summary>
        public string TargetField { get => (string)GetValue(TargetFieldProperty); set => SetValue(TargetFieldProperty, value); }
        /// <summary>获取或设置 ValueField。<para>English: Gets or sets the ValueField value.</para></summary>
        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>
        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        /// <summary>获取或设置 TextBrush。<para>English: Gets or sets the TextBrush value.</para></summary>
        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        /// <summary>获取或设置 SecondaryTextBrush。<para>English: Gets or sets the SecondaryTextBrush value.</para></summary>
        public Brush? SecondaryTextBrush { get => (Brush?)GetValue(SecondaryTextBrushProperty); set => SetValue(SecondaryTextBrushProperty, value); }
        /// <summary>获取或设置 Palette。<para>English: Gets or sets the Palette value.</para></summary>
        public IEnumerable? Palette { get => (IEnumerable?)GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }

        protected RelationChartBase()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(SecondaryTextBrushProperty, "AntTextSecondaryBrush");
        }

        protected sealed class RNode
        {
            public string Id = string.Empty;
            public string Name = string.Empty;
            public double Value;
            public int Depth;
            public double X, Y, W, H;
            public double LeafY;
            public readonly List<RNode> Children = new();
            public RNode? Parent;
        }

        protected List<object> Rows()
        {
            var rows = new List<object>();
            if (Data != null) foreach (var r in Data) if (r != null) rows.Add(r);
            return rows;
        }

        /// <summary>由 name/parent 字段构建森林。</summary>
        protected List<RNode> BuildForest()
        {
            var rows = Rows();
            var nodes = new Dictionary<string, RNode>();
            var order = new List<RNode>();
            foreach (var r in rows)
            {
                string name = ChartKit.Label(ChartKit.GetField(r, NameField));
                if (name.Length == 0) continue;
                var n = new RNode
                {
                    Id = name, Name = name,
                    Value = ChartKit.ToDouble(ChartKit.GetField(r, ValueField))
                };
                if (double.IsNaN(n.Value)) n.Value = 0;
                nodes[name] = n;
                order.Add(n);
            }
            var roots = new List<RNode>();
            foreach (var r in rows)
            {
                string name = ChartKit.Label(ChartKit.GetField(r, NameField));
                if (!nodes.TryGetValue(name, out var n)) continue;
                string parent = ChartKit.Label(ChartKit.GetField(r, ParentField));
                if (parent.Length > 0 && nodes.TryGetValue(parent, out var p) && !ReferenceEquals(p, n))
                {
                    n.Parent = p; p.Children.Add(n);
                }
                else roots.Add(n);
            }
            // 去掉环带来的重复根
            roots = roots.Where(r => r.Parent == null).Distinct().ToList();
            foreach (var rt in roots) SetDepth(rt, 0);
            return roots;
        }

        private static void SetDepth(RNode n, int d)
        {
            n.Depth = d;
            foreach (var c in n.Children) SetDepth(c, d + 1);
        }

        protected static int LeafCount(RNode n) => n.Children.Count == 0 ? 1 : n.Children.Sum(LeafCount);

        protected static double SubtreeHeight(RNode n, double rowH)
            => n.Children.Count == 0 ? rowH : n.Children.Sum(c => SubtreeHeight(c, rowH));

        protected void DrawTitle(DrawingContext dc, Brush text)
        {
            if (!string.IsNullOrEmpty(Title))
                dc.DrawText(ChartKit.Text(this, Title, 15, text, true), new Point(14, 10));
        }

        protected double TopPad => string.IsNullOrEmpty(Title) ? 8 : 38;

        /// <summary>圆角节点：填充 + 主色描边，文字居中并自动截断。</summary>
        protected void DrawBox(DrawingContext dc, Rect r, string label, Brush fill, Brush border, Brush? text = null, double fontSize = 12)
        {
            dc.DrawRoundedRectangle(fill, new Pen(border, 1), r, 6, 6);
            var ft = ChartKit.Fit(this, label, fontSize, text ?? TextBrush ?? Brushes.Black, Math.Max(20, r.Width - 12));
            dc.DrawText(ft, new Point(r.X + (r.Width - ft.Width) / 2, r.Y + (r.Height - ft.Height) / 2));
        }

        /// <summary>三次贝塞尔连线。</summary>
        protected static void Curve(DrawingContext dc, Point a, Point b, Pen pen, double bend = 0.5)
        {
            var g = new StreamGeometry();
            using (var ctx = g.Open())
            {
                ctx.BeginFigure(a, false, false);
                double dx = (b.X - a.X) * bend;
                ctx.BezierTo(new Point(a.X + dx, a.Y), new Point(b.X - dx, b.Y), b, true, false);
            }
            g.Freeze();
            dc.DrawGeometry(null, pen, g);
        }

        protected static void Arrow(DrawingContext dc, Point a, Point b, Pen pen, double size = 6)
        {
            dc.DrawLine(pen, a, b);
            double ang = Math.Atan2(b.Y - a.Y, b.X - a.X);
            var p1 = new Point(b.X - Math.Cos(ang - 0.4) * size, b.Y - Math.Sin(ang - 0.4) * size);
            var p2 = new Point(b.X - Math.Cos(ang + 0.4) * size, b.Y - Math.Sin(ang + 0.4) * size);
            var g = new StreamGeometry();
            using (var ctx = g.Open())
            {
                ctx.BeginFigure(b, true, true);
                ctx.LineTo(p1, true, false);
                ctx.LineTo(p2, true, false);
            }
            g.Freeze();
            dc.DrawGeometry(pen.Brush, null, g);
        }

        protected static Point Mid(Rect r, bool left = false, bool right = false)
            => new(left ? r.Left : right ? r.Right : r.Left + r.Width / 2, r.Top + r.Height / 2);

        protected static Point CenterBottom(Rect r) => new(r.Left + r.Width / 2, r.Bottom);
        protected static Point CenterTop(Rect r) => new(r.Left + r.Width / 2, r.Top);
    }

    /// <summary>思维导图：根在左侧，子节点向右分层展开，父到子用曲线连接。<para>English: WPF implementation of the antd Mind Map component.</para></summary>
    public sealed class AntMindMap : RelationChartBase
    {
        protected override Size MeasureOverride(Size availableSize) => new(640, 400);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var roots = BuildForest();
            if (roots.Count == 0) return;
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            var palette = ChartKit.ResolvePalette(Palette);
            DrawTitle(dc, text);

            int maxDepth = 0;
            void Walk(RNode n) { maxDepth = Math.Max(maxDepth, n.Depth); foreach (var c in n.Children) Walk(c); }
            foreach (var r in roots) Walk(r);

            double top = TopPad + 6, avail = Math.Max(40, h - top - 16);
            int leaves = Math.Max(1, roots.Sum(LeafCount));
            double rowH = Math.Clamp(avail / leaves, 18, 46);
            double stepX = Math.Max(110, (w - 150) / Math.Max(1, maxDepth));
            double leaf = 0;
            void Assign(RNode n)
            {
                if (n.Children.Count == 0) n.LeafY = top + rowH * (leaf++ + 0.5);
                else { foreach (var c in n.Children) Assign(c); n.LeafY = n.Children.Average(c => c.LeafY); }
            }
            foreach (var r in roots) Assign(r);

            void Draw(RNode n)
            {
                double x = 18 + n.Depth * stepX;
                double bw = Math.Min(stepX - 24, 140), bh = n.Depth == 0 ? 34 : 26;
                n.X = x; n.Y = n.LeafY - bh / 2; n.W = bw; n.H = bh;
                var brush = palette[n.Depth % palette.Count];
                var rect = new Rect(x, n.Y, bw, bh);
                if (n.Depth == 0) DrawBox(dc, rect, n.Name, brush, brush, Brushes.White, 13);
                else DrawBox(dc, rect, n.Name, ChartKit.WithOpacity(brush, 0.12), brush, text, 12);
                foreach (var c in n.Children)
                {
                    Draw(c);
                    var a = new Point(x + bw, n.LeafY);
                    var b = new Point(c.X, c.LeafY);
                    Curve(dc, a, b, new Pen(ChartKit.WithOpacity(palette[c.Depth % palette.Count], 0.7), 1.6), 0.45);
                }
            }
            foreach (var r in roots) Draw(r);
        }
    }

    /// <summary>缩进树：按层级缩进的竖向列表，层级之间画引导线。<para>English: WPF implementation of the antd Indented Tree component.</para></summary>
    public sealed class AntIndentedTree : RelationChartBase
    {
        protected override Size MeasureOverride(Size availableSize) => new(420, 400);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var roots = BuildForest();
            if (roots.Count == 0) return;
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            var palette = ChartKit.ResolvePalette(Palette);
            DrawTitle(dc, text);

            int total = 0;
            void Count(RNode n) { total++; foreach (var c in n.Children) Count(c); }
            foreach (var r in roots) Count(r);
            double avail0 = Math.Max(40, h - TopPad - 10);
            double rowH = Math.Clamp(avail0 / Math.Max(1, total), 16, 26);
            double y = TopPad + 4;
            void Draw(RNode n, double x)
            {
                if (y > h - 6) return;
                var dot = palette[n.Depth % palette.Count];
                dc.DrawEllipse(n.Children.Count > 0 ? dot : Brushes.White, new Pen(dot, 1.6), new Point(x + 5, y + rowH / 2), 4, 4);
                var ft = ChartKit.Fit(this, n.Name, 12, text, Math.Max(40, w - x - 40));
                dc.DrawText(ft, new Point(x + 16, y + (rowH - ft.Height) / 2));
                double cx = x + 5;
                y += rowH;
                foreach (var c in n.Children)
                {
                    // 竖向 + 横向引导线
                    dc.DrawLine(new Pen(ChartKit.WithOpacity(sub, 0.35), 1), new Point(cx, y - rowH / 2), new Point(cx, y + rowH / 2 - 4));
                    dc.DrawLine(new Pen(ChartKit.WithOpacity(sub, 0.35), 1), new Point(cx, y + rowH / 2 - 4), new Point(cx + 16, y + rowH / 2 - 4));
                    Draw(c, x + 22);
                }
            }
            foreach (var r in roots) Draw(r, 16);
        }
    }

    /// <summary>树状聚类图：叶子等距排布，内部节点落在子节点中点，连线走直角折线。<para>English: WPF implementation of the antd Dendrogram component.</para></summary>
    public sealed class AntDendrogram : RelationChartBase
    {
        protected override Size MeasureOverride(Size availableSize) => new(640, 400);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var roots = BuildForest();
            if (roots.Count == 0) return;
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            var palette = ChartKit.ResolvePalette(Palette);
            DrawTitle(dc, text);

            int maxDepth = 0;
            void Walk(RNode n) { maxDepth = Math.Max(maxDepth, n.Depth); foreach (var c in n.Children) Walk(c); }
            foreach (var r in roots) Walk(r);

            double top = TopPad + 10, avail = Math.Max(40, h - top - 34);
            int leaves = Math.Max(1, roots.Sum(LeafCount));
            double rowH = avail / leaves;
            double left = 118, right = w - 94;
            double stepX = (right - left) / Math.Max(1, maxDepth);
            double leaf = 0;
            void Assign(RNode n)
            {
                if (n.Children.Count == 0) n.LeafY = top + rowH * (leaf++ + 0.5);
                else { foreach (var c in n.Children) Assign(c); n.LeafY = n.Children.Average(c => c.LeafY); }
            }
            foreach (var r in roots) Assign(r);

            void Draw(RNode n)
            {
                double x = left + n.Depth * stepX;
                n.X = x; n.Y = n.LeafY;
                if (n.Children.Count == 0)
                {
                    var ft = ChartKit.Fit(this, n.Name, 11, text, 90);
                    dc.DrawText(ft, new Point(x + 8, n.LeafY - ft.Height / 2));
                    dc.DrawLine(new Pen(ChartKit.WithOpacity(sub, 0.5), 1), new Point(x, n.LeafY), new Point(x + 5, n.LeafY));
                    return;
                }
                double childX = left + (n.Depth + 1) * stepX;
                var pen = new Pen(ChartKit.WithOpacity(palette[n.Depth % palette.Count], 0.75), 1.6);
                var nf = ChartKit.Fit(this, n.Name, 11, n.Depth == 0 ? text : sub, 100);
                dc.DrawText(nf, new Point(x - nf.Width - 8, n.LeafY - nf.Height - 3));
                double minY = n.Children.Min(c => c.LeafY), maxY = n.Children.Max(c => c.LeafY);
                dc.DrawLine(pen, new Point(x, minY), new Point(x, maxY));
                foreach (var c in n.Children)
                {
                    Draw(c);
                    dc.DrawLine(pen, new Point(x, c.LeafY), new Point(childX, c.LeafY));
                }
                if (n.Parent != null) dc.DrawLine(pen, new Point(x - stepX * 0.35, n.LeafY), new Point(x, n.LeafY));
            }
            foreach (var r in roots) Draw(r);
        }
    }

    /// <summary>组织架构图：根居中在上，子树按宽度分配横向空间，父子之间走直角连接。<para>English: WPF implementation of the antd Organization Chart component.</para></summary>
    public sealed class AntOrganizationChart : RelationChartBase
    {
        protected override Size MeasureOverride(Size availableSize) => new(720, 400);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var roots = BuildForest();
            if (roots.Count == 0) return;
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            var palette = ChartKit.ResolvePalette(Palette);
            DrawTitle(dc, text);

            int maxDepth = 0;
            void Walk(RNode n) { maxDepth = Math.Max(maxDepth, n.Depth); foreach (var c in n.Children) Walk(c); }
            foreach (var r in roots) Walk(r);

            double nodeW = 118, nodeH = 34, gap = 12;
            double LevelH(int d) => d == maxDepth ? 0 : Math.Min(96, Math.Max(64, (h - TopPad - nodeH) / Math.Max(1, maxDepth + 1)));

            double Width(RNode n) => n.Children.Count == 0 ? nodeW : Math.Max(nodeW, n.Children.Sum(Width) + gap * (n.Children.Count - 1));

            double total = roots.Sum(Width) + gap * (roots.Count - 1);
            double scale = Math.Min(1, (w - 40) / Math.Max(1, total));

            void Place(RNode n, double x, double y)
            {
                n.W = nodeW * scale; n.H = nodeH;
                n.X = x + (Width(n) * scale - n.W) / 2;
                n.Y = y;
                double cx = x + Width(n) * scale / 2;
                double cy = y + nodeH + LevelH(n.Depth) * 0.45;
                double cw = n.Children.Sum(c => Width(c) * scale) + gap * Math.Max(0, n.Children.Count - 1);
                double startX = cx - cw / 2;
                foreach (var c in n.Children)
                {
                    Place(c, startX, y + LevelH(n.Depth));
                    startX += Width(c) * scale + gap;
                }
            }

            double x0 = (w - total * scale) / 2;
            foreach (var r in roots) { Place(r, x0, TopPad + 4); x0 += Width(r) * scale + gap; }

            void Draw(RNode n)
            {
                var brush = palette[n.Depth % palette.Count];
                var rect = new Rect(n.X, n.Y, n.W, n.H);
                DrawBox(dc, rect, n.Name, n.Children.Count == 0 ? ChartKit.WithOpacity(brush, 0.14) : brush,
                    brush, n.Children.Count == 0 ? text : Brushes.White, 12);
                if (n.Children.Count > 0)
                {
                    var pen = new Pen(ChartKit.WithOpacity(sub, 0.6), 1.4);
                    double busY = n.Y + n.H + LevelH(n.Depth) * 0.45;
                    dc.DrawLine(pen, new Point(n.X + n.W / 2, n.Y + n.H), new Point(n.X + n.W / 2, busY));
                    dc.DrawLine(pen, new Point(n.Children.Min(c => c.X + c.W / 2), busY), new Point(n.Children.Max(c => c.X + c.W / 2), busY));
                    foreach (var c in n.Children)
                    {
                        dc.DrawLine(pen, new Point(c.X + c.W / 2, busY), new Point(c.X + c.W / 2, c.Y));
                        Draw(c);
                    }
                }
            }
            foreach (var r in roots) Draw(r);
        }
    }

    /// <summary>鱼骨图：主干横向指向结果，分类交替落在上下两侧的斜骨上，末级原因沿骨排布。<para>English: WPF implementation of the antd Fishbone component.</para></summary>
    public sealed class AntFishbone : RelationChartBase
    {
        protected override Size MeasureOverride(Size availableSize) => new(720, 380);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var roots = BuildForest();
            if (roots.Count == 0) return;
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            var palette = ChartKit.ResolvePalette(Palette);
            DrawTitle(dc, text);

            var root = roots[0];
            double cy = TopPad + (h - TopPad) / 2;
            double headW = Math.Min(150, w * 0.24);
            double right = w - 18;
            var spinePen = new Pen(ChartKit.WithOpacity(text, 0.75), 2.4);
            dc.DrawLine(spinePen, new Point(24, cy), new Point(right - headW, cy));
            var head = new Rect(right - headW, cy - 30, headW, 60);
            var headBrush = palette[0];
            dc.DrawRoundedRectangle(headBrush, null, head, 8, 8);
            var hf = ChartKit.Fit(this, root.Name, 13, Brushes.White, headW - 16);
            dc.DrawText(hf, new Point(head.X + (headW - hf.Width) / 2, cy - hf.Height / 2));
            Arrow(dc, new Point(right - headW - 2, cy), new Point(right - headW + 6, cy), spinePen, 8);

            var bones = root.Children;
            double span = Math.Max(60, right - headW - 40);
            double step = span / Math.Max(1, bones.Count);
            double len = Math.Max(72, Math.Min((h - TopPad) / 2 - 46, 132));
            for (int i = 0; i < bones.Count; i++)
            {
                var b = bones[i];
                double bx = 46 + step * (i + 0.5);
                bool up = i % 2 == 0;
                var tip = new Point(bx - len * 0.42, up ? cy - len : cy + len);
                var bpen = new Pen(palette[(i + 1) % palette.Count], 2);
                dc.DrawLine(bpen, new Point(bx, cy), tip);
                var bf = ChartKit.Fit(this, b.Name, 12, text, 110);
                dc.DrawText(bf, new Point(tip.X - bf.Width / 2, up ? tip.Y - bf.Height - 7 : tip.Y + 7));
                if (b.Children.Count > 0)
                {
                    for (int k = 0; k < b.Children.Count; k++)
                    {
                        double t = 0.26 + 0.5 * (k + 0.5) / b.Children.Count;
                        var onBone = new Point(bx + (tip.X - bx) * t, cy + (tip.Y - cy) * t);
                        var end = new Point(onBone.X - 68, onBone.Y);
                        dc.DrawLine(new Pen(ChartKit.WithOpacity(sub, 0.6), 1.1), onBone, end);
                        var cf = ChartKit.Fit(this, b.Children[k].Name, 11, sub, 96);
                        double lx = Math.Max(6, end.X - cf.Width);
                        if (lx < end.X) dc.DrawLine(new Pen(ChartKit.WithOpacity(sub, 0.6), 1.1), new Point(lx + cf.Width, end.Y), end);
                        dc.DrawText(cf, new Point(lx, up ? end.Y - cf.Height - 1 : end.Y + 1));
                    }
                }
            }
        }
    }

    /// <summary>流程图：按层级左右排布（source→target），用带箭头的直线连接。<para>English: WPF implementation of the antd Flow Graph component.</para></summary>
    public class AntFlowGraph : RelationChartBase
    {
        protected override Size MeasureOverride(Size availableSize) => new(720, 380);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var rows = Rows();
            if (rows.Count == 0) return;
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            var palette = ChartKit.ResolvePalette(Palette);
            DrawTitle(dc, text);

            var names = new List<string>();
            var edges = new List<(string S, string T)>();
            foreach (var r in rows)
            {
                string s = ChartKit.Label(ChartKit.GetField(r, SourceField));
                string t = ChartKit.Label(ChartKit.GetField(r, TargetField));
                if (s.Length == 0 || t.Length == 0) continue;
                if (!names.Contains(s)) names.Add(s);
                if (!names.Contains(t)) names.Add(t);
                edges.Add((s, t));
            }
            if (names.Count == 0) return;

            var level = names.ToDictionary(n => n, _ => 0);
            var indeg = names.ToDictionary(n => n, _ => 0);
            foreach (var (s, t) in edges) indeg[t]++;
            var queue = new Queue<string>(names.Where(n => indeg[n] == 0));
            var done = new HashSet<string>();
            while (queue.Count > 0)
            {
                var s = queue.Dequeue();
                if (!done.Add(s)) continue;
                foreach (var (es, et) in edges)
                {
                    if (es != s) continue;
                    if (level[s] + 1 > level[et]) level[et] = level[s] + 1;
                    if (--indeg[et] == 0) queue.Enqueue(et);
                }
            }
            foreach (var n in names)
                if (!done.Contains(n))
                    level[n] = edges.Where(e => e.T == n).Select(e => level[e.S] + 1).DefaultIfEmpty(1).Max();

            var byLevel = names.GroupBy(n => level[n]).OrderBy(g => g.Key).ToList();
            double colW = (w - 40) / Math.Max(1, byLevel.Count);
            double bw = Math.Min(120, colW * 0.72), bh = 32;
            var pos = new Dictionary<string, Rect>();
            foreach (var g in byLevel)
            {
                var list = g.ToList();
                double gapY = (h - TopPad - 20) / (list.Count + 1);
                for (int i = 0; i < list.Count; i++)
                {
                    double x = 20 + g.Key * colW + (colW - bw) / 2;
                    double y = TopPad + gapY * (i + 1) - bh / 2;
                    pos[list[i]] = new Rect(x, y, bw, bh);
                }
            }
            var pen = new Pen(ChartKit.WithOpacity(sub, 0.75), 1.5);
            foreach (var (s, t) in edges)
            {
                if (!pos.ContainsKey(s) || !pos.ContainsKey(t)) continue;
                var a = new Point(pos[s].Right, pos[s].Top + pos[s].Height / 2);
                var b = new Point(pos[t].Left, pos[t].Top + pos[t].Height / 2);
                if (b.X <= a.X + 4)
                {
                    a = CenterBottom(pos[s]); b = CenterTop(pos[t]);
                }
                Arrow(dc, a, new Point(b.X - 1, b.Y), pen, 7);
            }
            foreach (var n in names)
            {
                var r = pos[n];
                var brush = palette[level[n] % palette.Count];
                DrawBox(dc, r, n, ChartKit.WithOpacity(brush, 0.14), brush, text, 12);
            }
        }
    }

    /// <summary>流向图：与流程图同布局，但用渐细曲线 + 箭头表达「流向」，适合看流量走向。<para>English: WPF implementation of the antd Flow Direction Graph component.</para></summary>
    public sealed class AntFlowDirectionGraph : AntFlowGraph
    {
        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var rows = Rows();
            if (rows.Count == 0) return;
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            var palette = ChartKit.ResolvePalette(Palette);
            DrawTitle(dc, text);

            var names = new List<string>();
            var edges = new List<(string S, string T, double V)>();
            foreach (var r in rows)
            {
                string s = ChartKit.Label(ChartKit.GetField(r, SourceField));
                string t = ChartKit.Label(ChartKit.GetField(r, TargetField));
                double v = ChartKit.ToDouble(ChartKit.GetField(r, ValueField));
                if (s.Length == 0 || t.Length == 0) continue;
                if (!names.Contains(s)) names.Add(s);
                if (!names.Contains(t)) names.Add(t);
                edges.Add((s, t, double.IsNaN(v) ? 1 : Math.Max(0.2, v)));
            }
            if (names.Count == 0) return;
            double maxV = edges.Max(e => e.V);

            var level = names.ToDictionary(n => n, _ => 0);
            var indeg = names.ToDictionary(n => n, _ => 0);
            foreach (var (s, t, _) in edges) indeg[t]++;
            var queue = new Queue<string>(names.Where(n => indeg[n] == 0));
            var done = new HashSet<string>();
            while (queue.Count > 0)
            {
                var s = queue.Dequeue();
                if (!done.Add(s)) continue;
                foreach (var (es, et, _) in edges)
                {
                    if (es != s) continue;
                    if (level[s] + 1 > level[et]) level[et] = level[s] + 1;
                    if (--indeg[et] == 0) queue.Enqueue(et);
                }
            }
            foreach (var n in names)
                if (!done.Contains(n))
                    level[n] = edges.Where(e => e.T == n).Select(e => level[e.S] + 1).DefaultIfEmpty(1).Max();

            var byLevel = names.GroupBy(n => level[n]).OrderBy(g => g.Key).ToList();
            double colW = (w - 40) / Math.Max(1, byLevel.Count);
            double bw = Math.Min(120, colW * 0.7), bh = 30;
            var pos = new Dictionary<string, Rect>();
            foreach (var g in byLevel)
            {
                var list = g.ToList();
                double gapY = (h - TopPad - 20) / (list.Count + 1);
                for (int i = 0; i < list.Count; i++)
                    pos[list[i]] = new Rect(20 + g.Key * colW + (colW - bw) / 2, TopPad + gapY * (i + 1) - bh / 2, bw, bh);
            }

            foreach (var (s, t, v) in edges)
            {
                if (!pos.ContainsKey(s) || !pos.ContainsKey(t)) continue;
                var a = new Point(pos[s].Right, pos[s].Top + pos[s].Height / 2);
                var b = new Point(pos[t].Left, pos[t].Top + pos[t].Height / 2);
                double thickness = 1.2 + v / maxV * 5;
                var pen = new Pen(ChartKit.WithOpacity(palette[level[s] % palette.Count], 0.55), thickness)
                { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
                Curve(dc, a, new Point(b.X - 6, b.Y), pen, 0.55);
                Arrow(dc, new Point(b.X - 7, b.Y), new Point(b.X, b.Y), new Pen(pen.Brush, 1.6), 7);
            }
            foreach (var n in names)
            {
                var r = pos[n];
                var brush = palette[level[n] % palette.Count];
                DrawBox(dc, r, n, brush, brush, Brushes.White, 12);
            }
        }
    }

    /// <summary>关系网络图：简单力导向布局（斥力 + 边弹簧），节点按度数定大小。<para>English: WPF implementation of the antd Network Graph component.</para></summary>
    public sealed class AntNetworkGraph : RelationChartBase
    {
        protected override Size MeasureOverride(Size availableSize) => new(560, 400);

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var rows = Rows();
            if (rows.Count == 0) return;
            var text = TextBrush ?? Brushes.Black;
            var sub = SecondaryTextBrush ?? Brushes.Gray;
            var palette = ChartKit.ResolvePalette(Palette);
            DrawTitle(dc, text);

            var names = new List<string>();
            var edges = new List<(int S, int T, double V)>();
            var index = new Dictionary<string, int>();
            int Get(string n)
            {
                if (!index.TryGetValue(n, out var i)) { i = names.Count; index[n] = i; names.Add(n); }
                return i;
            }
            foreach (var r in rows)
            {
                string s = ChartKit.Label(ChartKit.GetField(r, SourceField));
                string t = ChartKit.Label(ChartKit.GetField(r, TargetField));
                if (s.Length == 0 || t.Length == 0) continue;
                double v = ChartKit.ToDouble(ChartKit.GetField(r, ValueField));
                edges.Add((Get(s), Get(t), double.IsNaN(v) ? 1 : Math.Max(0.2, v)));
            }
            int n2 = names.Count;
            if (n2 == 0) return;

            var cx0 = w / 2; var cy0 = TopPad + (h - TopPad) / 2;
            double rad = Math.Min(w - 80, h - TopPad - 40) / 2;
            var px = new double[n2]; var py = new double[n2];
            for (int i = 0; i < n2; i++)
            {
                double a = Math.PI * 2 * i / n2;
                px[i] = cx0 + Math.Cos(a) * rad * 0.7;
                py[i] = cy0 + Math.Sin(a) * rad * 0.7;
            }
            var rnd = new Random(7);
            for (int it = 0; it < 260; it++)
            {
                double k = 1 - it / 260.0;
                for (int i = 0; i < n2; i++)
                    for (int j = i + 1; j < n2; j++)
                    {
                        double dx = px[j] - px[i], dy = py[j] - py[i];
                        double d2 = dx * dx + dy * dy + 0.01;
                        double f = 2600 / d2 * k;
                        double d = Math.Sqrt(d2);
                        px[i] -= dx / d * f; py[i] -= dy / d * f;
                        px[j] += dx / d * f; py[j] += dy / d * f;
                    }
                foreach (var (s, t, _) in edges)
                {
                    double dx = px[t] - px[s], dy = py[t] - py[s];
                    double d = Math.Sqrt(dx * dx + dy * dy) + 0.01;
                    double f = (d - rad * 0.75) * 0.02 * k;
                    px[s] += dx / d * f; py[s] += dy / d * f;
                    px[t] -= dx / d * f; py[t] -= dy / d * f;
                }
                for (int i = 0; i < n2; i++)
                {
                    px[i] = Math.Clamp(px[i], 30, w - 30);
                    py[i] = Math.Clamp(py[i], TopPad + 16, h - 20);
                    px[i] += (cx0 - px[i]) * 0.002;
                    py[i] += (cy0 - py[i]) * 0.002;
                }
            }

            double minX = px.Min(), maxX = px.Max(), minY = py.Min(), maxY = py.Max();
            double padX = 60, padTop = TopPad + 20, padBottom = 34;
            double availW = Math.Max(60, w - padX * 2), availH = Math.Max(60, h - padTop - padBottom);
            double scaleX = maxX - minX > 1 ? availW / (maxX - minX) : 1;
            double scaleY = maxY - minY > 1 ? availH / (maxY - minY) : 1;
            double scy = scaleY, scx = Math.Min(scaleX, scaleY * 2.2);
            double offX = padX + (availW - (maxX - minX) * scx) / 2;
            double offY = padTop + (availH - (maxY - minY) * scy) / 2;
            for (int i = 0; i < n2; i++)
            {
                px[i] = offX + (px[i] - minX) * scx;
                py[i] = offY + (py[i] - minY) * scy;
            }

            var deg = new int[n2];
            foreach (var (s, t, _) in edges) { deg[s]++; deg[t]++; }
            int maxDeg = Math.Max(1, deg.Max());
            foreach (var (s, t, v) in edges)
            {
                var pen = new Pen(ChartKit.WithOpacity(sub, 0.35), 0.8 + v / Math.Max(1, edges.Max(e => e.V)) * 1.6);
                dc.DrawLine(pen, new Point(px[s], py[s]), new Point(px[t], py[t]));
            }
            for (int i = 0; i < n2; i++)
            {
                double r = 8 + deg[i] * 1.6;
                var brush = palette[i % palette.Count];
                dc.DrawEllipse(ChartKit.WithOpacity(brush, 0.85), new Pen(Brushes.White, 1.5), new Point(px[i], py[i]), r, r);
                var ft = ChartKit.Fit(this, names[i], 11, text, 90);
                dc.DrawText(ft, new Point(px[i] - ft.Width / 2, py[i] + r + 2));
            }
            _ = maxDeg;
        }
    }
}
