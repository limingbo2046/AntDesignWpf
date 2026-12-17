using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>antd Splitter.Panel：一个可被拖拽调整大小的面板。<para>English: WPF implementation of the antd Splitter Panel component.</para></summary>
    public class AntSplitterPanel : ContentControl
    {
        static AntSplitterPanel()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(AntSplitterPanel),
                new FrameworkPropertyMetadata(typeof(AntSplitterPanel)));
        }

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size), typeof(double), typeof(AntSplitterPanel),
            new FrameworkPropertyMetadata(double.NaN, FrameworkPropertyMetadataOptions.AffectsParentMeasure));

        public static readonly DependencyProperty MinSizeProperty = DependencyProperty.Register(
            nameof(MinSize), typeof(double), typeof(AntSplitterPanel),
            new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsParentMeasure));

        public static readonly DependencyProperty MaxSizeProperty = DependencyProperty.Register(
            nameof(MaxSize), typeof(double), typeof(AntSplitterPanel),
            new FrameworkPropertyMetadata(double.PositiveInfinity, FrameworkPropertyMetadataOptions.AffectsParentMeasure));

        public static readonly DependencyProperty IsResizableProperty = DependencyProperty.Register(
            nameof(IsResizable), typeof(bool), typeof(AntSplitterPanel),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsParentMeasure));

        public static readonly DependencyProperty CollapsibleProperty = DependencyProperty.Register(
            nameof(Collapsible), typeof(bool), typeof(AntSplitterPanel),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsParentMeasure));

        public static readonly DependencyProperty IsCollapsedProperty = DependencyProperty.Register(
            nameof(IsCollapsed), typeof(bool), typeof(AntSplitterPanel),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsParentMeasure));

        public new static readonly DependencyProperty BackgroundProperty = DependencyProperty.Register(
            nameof(Background), typeof(Brush), typeof(AntSplitterPanel),
            new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            nameof(CornerRadius), typeof(CornerRadius), typeof(AntSplitterPanel),
            new FrameworkPropertyMetadata(new CornerRadius(6)));

        /// <summary>固定像素尺寸；为 NaN 时按剩余空间平均分配。</summary>
        public double Size
        {
            get => (double)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }
        /// <summary>获取或设置 MinSize。<para>English: Gets or sets the MinSize value.</para></summary>

        public double MinSize
        {
            get => (double)GetValue(MinSizeProperty);
            set => SetValue(MinSizeProperty, value);
        }
        /// <summary>获取或设置 MaxSize。<para>English: Gets or sets the MaxSize value.</para></summary>

        public double MaxSize
        {
            get => (double)GetValue(MaxSizeProperty);
            set => SetValue(MaxSizeProperty, value);
        }

        /// <summary>关闭后与它相邻的分隔条不可拖动（锁定分割线）。</summary>
        public bool IsResizable
        {
            get => (bool)GetValue(IsResizableProperty);
            set => SetValue(IsResizableProperty, value);
        }

        /// <summary>是否允许通过双击分隔条折叠。</summary>
        public bool Collapsible
        {
            get => (bool)GetValue(CollapsibleProperty);
            set => SetValue(CollapsibleProperty, value);
        }
        /// <summary>获取或设置 IsCollapsed。<para>English: Gets or sets the IsCollapsed value.</para></summary>

        public bool IsCollapsed
        {
            get => (bool)GetValue(IsCollapsedProperty);
            set => SetValue(IsCollapsedProperty, value);
        }

        public new Brush? Background
        {
            get => (Brush?)GetValue(BackgroundProperty);
            set => SetValue(BackgroundProperty, value);
        }
        /// <summary>圆角。<para>English: Gets or sets the CornerRadius value.</para></summary>

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }
    }

    /// <summary>
    /// antd Splitter：可拖拽的多面板分割容器。支持左右（Horizontal）与上下（Vertical）分割、
    /// 像素尺寸 / 均分、最小与最大尺寸、整组锁定（Locked）、单面板锁定（IsResizable=False）与双击折叠。
    /// <para>English: WPF implementation of the antd Splitter component.</para></summary>
    public class AntSplitter : Panel
    {
        public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
            nameof(Orientation), typeof(Orientation), typeof(AntSplitter),
            new FrameworkPropertyMetadata(Orientation.Horizontal, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty BarSizeProperty = DependencyProperty.Register(
            nameof(BarSize), typeof(double), typeof(AntSplitter),
            new FrameworkPropertyMetadata(8d, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty LockedProperty = DependencyProperty.Register(
            nameof(Locked), typeof(bool), typeof(AntSplitter),
            new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty ResetOnDoubleClickProperty = DependencyProperty.Register(
            nameof(ResetOnDoubleClick), typeof(bool), typeof(AntSplitter),
            new FrameworkPropertyMetadata(true));

        private double[]? _sizes;
        private double[]? _defaultSizes;
        private double[] _lastSizes = Array.Empty<double>();
        private Rect[] _barRects = Array.Empty<Rect>();
        private int _hoverBar = -1;
        private int _dragBar = -1;
        private double _dragOrigin;
        private double _dragPrev;
        private double _dragNext;

        /// <summary>拖拽结束或程序化设置尺寸后触发，参数为各面板当前的像素尺寸（受控模式用）。</summary>
        public event EventHandler<double[]>? SizesChanged;
        /// <summary>排列方向。<para>English: Gets or sets the Orientation value.</para></summary>

        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public AntSplitter()
        {
            // Panel 没有背景时整块区域不参与命中测试，分隔条就拖不动
            Background = Brushes.Transparent;
            SnapsToDevicePixels = true;
        }
        /// <summary>获取或设置 BarSize。<para>English: Gets or sets the BarSize value.</para></summary>

        public double BarSize
        {
            get => (double)GetValue(BarSizeProperty);
            set => SetValue(BarSizeProperty, value);
        }

        /// <summary>整组锁定：所有分隔条都不可拖动，仅保留视觉分隔。</summary>
        public bool Locked
        {
            get => (bool)GetValue(LockedProperty);
            set => SetValue(LockedProperty, value);
        }

        /// <summary>双击分隔条是否恢复初始尺寸。</summary>
        public bool ResetOnDoubleClick
        {
            get => (bool)GetValue(ResetOnDoubleClickProperty);
            set => SetValue(ResetOnDoubleClickProperty, value);
        }

        private Orientation EffectiveOrientation =>
            Orientation == Orientation.Vertical ? Orientation.Vertical : Orientation.Horizontal;

        /// <summary>当前各面板像素尺寸（只读快照）。</summary>
        public double[] GetSizes() => _lastSizes.Length > 0 ? (double[])_lastSizes.Clone() : Array.Empty<double>();

        /// <summary>受控设置各面板尺寸；传 double.NaN 表示该面板自动均分。</summary>
        public void SetSizes(params double[] sizes)
        {
            if (sizes == null || sizes.Length != InternalChildren.Count) return;
            _sizes = (double[])sizes.Clone();
            InvalidateMeasure();
        }

        /// <summary>恢复为 XAML 中声明的初始尺寸。</summary>
        public void ResetSizes()
        {
            _sizes = _defaultSizes != null ? (double[])_defaultSizes.Clone() : null;
            for (int i = 0; i < InternalChildren.Count; i++)
            {
                if (InternalChildren[i] is AntSplitterPanel panel) panel.IsCollapsed = false;
            }
            InvalidateMeasure();
            SizesChanged?.Invoke(this, GetSizes());
        }

        private void CaptureDefaults()
        {
            if (_defaultSizes != null) return;
            int count = InternalChildren.Count;
            var defaults = new double[count];
            for (int i = 0; i < count; i++)
            {
                defaults[i] = InternalChildren[i] is AntSplitterPanel panel ? panel.Size : double.NaN;
            }
            _defaultSizes = defaults;
        }

        protected override void OnVisualChildrenChanged(DependencyObject visualAdded, DependencyObject visualRemoved)
        {
            base.OnVisualChildrenChanged(visualAdded, visualRemoved);
            _sizes = null;
            _defaultSizes = null;
            InvalidateMeasure();
        }

        private double[] EnsureSizes(int count)
        {
            if (_sizes == null || _sizes.Length != count)
            {
                CaptureDefaults();
                _sizes = new double[count];
                for (int i = 0; i < count; i++)
                {
                    _sizes[i] = InternalChildren[i] is AntSplitterPanel panel ? panel.Size : double.NaN;
                }
            }
            return _sizes;
        }

        private double Limit(Size availableSize)
        {
            bool horizontal = EffectiveOrientation == Orientation.Horizontal;
            double limit = horizontal ? availableSize.Width : availableSize.Height;
            if (double.IsInfinity(limit) || double.IsNaN(limit))
            {
                double fallback = 0;
                for (int i = 0; i < InternalChildren.Count; i++)
                {
                    if (InternalChildren[i] is AntSplitterPanel { Size: var s } && !double.IsNaN(s)) fallback += s;
                }
                limit = fallback > 0 ? fallback : horizontal ? 480 : 320;
            }
            return limit;
        }

        private double BarTotal(int count) => Math.Max(0, count - 1) * Math.Max(0, BarSize);

        private double[] ResolveSizes(int count, double limit)
        {
            double[] sizes = EnsureSizes(count).ToArray();
            double content = Math.Max(0, limit - BarTotal(count));

            double fixedSum = 0;
            int autoCount = 0;
            for (int i = 0; i < count; i++)
            {
                if (InternalChildren[i] is not AntSplitterPanel panel)
                {
                    autoCount++;
                    sizes[i] = double.NaN;
                    continue;
                }

                if (panel.IsCollapsed)
                {
                    sizes[i] = 0;
                    continue;
                }

                if (double.IsNaN(sizes[i]))
                {
                    autoCount++;
                }
                else
                {
                    sizes[i] = Clamp(sizes[i], panel.MinSize, panel.MaxSize);
                    fixedSum += sizes[i];
                }
            }

            double rest = Math.Max(0, content - fixedSum);
            double each = autoCount > 0 ? rest / autoCount : 0;
            for (int i = 0; i < count; i++)
            {
                if (InternalChildren[i] is AntSplitterPanel panel)
                {
                    if (panel.IsCollapsed)
                    {
                        sizes[i] = 0;
                    }
                    else if (double.IsNaN(sizes[i]))
                    {
                        sizes[i] = Clamp(each, panel.MinSize, panel.MaxSize);
                    }
                }
                else if (double.IsNaN(sizes[i]))
                {
                    sizes[i] = each;
                }
            }

            return sizes;
        }

        private static double Clamp(double value, double min, double max)
        {
            if (double.IsNaN(value)) value = 0;
            if (value < min) value = min;
            if (value > max) value = max;
            return value;
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            int count = InternalChildren.Count;
            if (count == 0) return new Size(0, 0);

            bool horizontal = EffectiveOrientation == Orientation.Horizontal;
            double limit = Limit(availableSize);
            double[] sizes = ResolveSizes(count, limit);

            double crossDesired = 0;
            for (int i = 0; i < count; i++)
            {
                var child = InternalChildren[i];
                var slot = horizontal
                    ? new Size(sizes[i], double.IsInfinity(availableSize.Height) ? double.PositiveInfinity : availableSize.Height)
                    : new Size(double.IsInfinity(availableSize.Width) ? double.PositiveInfinity : availableSize.Width, sizes[i]);
                child.Measure(slot);
                crossDesired = Math.Max(crossDesired, horizontal ? child.DesiredSize.Height : child.DesiredSize.Width);
            }

            double mainDesired = BarTotal(count);
            for (int i = 0; i < count; i++) mainDesired += sizes[i];
            return horizontal
                ? new Size(mainDesired, crossDesired)
                : new Size(crossDesired, mainDesired);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            int count = InternalChildren.Count;
            if (count == 0) return finalSize;

            bool horizontal = EffectiveOrientation == Orientation.Horizontal;
            double limit = horizontal ? finalSize.Width : finalSize.Height;
            double[] sizes = ResolveSizes(count, limit);
            _lastSizes = (double[])sizes.Clone();

            double bar = Math.Max(0, BarSize);
            var rects = new Rect[Math.Max(0, count - 1)];
            double offset = 0;
            for (int i = 0; i < count; i++)
            {
                var rect = horizontal
                    ? new Rect(offset, 0, sizes[i], finalSize.Height)
                    : new Rect(0, offset, finalSize.Width, sizes[i]);
                InternalChildren[i].Arrange(rect);
                offset += sizes[i];

                if (i < count - 1)
                {
                    rects[i] = horizontal
                        ? new Rect(offset, 0, bar, finalSize.Height)
                        : new Rect(0, offset, finalSize.Width, bar);
                    offset += bar;
                }
            }

            _barRects = rects;
            InvalidateVisual();
            return finalSize;
        }

        protected override HitTestResult? HitTestCore(PointHitTestParameters hitTestParameters)
        {
            // 分隔条是自绘区域，需要让面板本身参与命中测试
            return new PointHitTestResult(this, hitTestParameters.HitPoint);
        }

        private bool CanDrag(int barIndex)
        {
            if (Locked) return false;
            if (barIndex < 0 || barIndex >= _barRects.Length) return false;

            var prev = InternalChildren[barIndex] as AntSplitterPanel;
            var next = InternalChildren[barIndex + 1] as AntSplitterPanel;
            if (prev != null && (!prev.IsResizable || prev.IsCollapsed)) return false;
            if (next != null && (!next.IsResizable || next.IsCollapsed)) return false;
            return true;
        }

        private int BarAt(Point point)
        {
            for (int i = 0; i < _barRects.Length; i++)
            {
                if (_barRects[i].Contains(point)) return i;
            }
            return -1;
        }

        private Brush BrushOf(string key, Brush fallback)
            => TryFindResource(key) as Brush ?? fallback;

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            if (_barRects.Length == 0) return;

            var idle = BrushOf("AntBorderSecondaryBrush", Brushes.Gainsboro);
            var active = BrushOf("AntPrimaryBrush", Brushes.DodgerBlue);
            var handle = BrushOf("AntTextTertiaryBrush", Brushes.Gray);

            for (int i = 0; i < _barRects.Length; i++)
            {
                Rect rect = _barRects[i];
                if (rect.Width <= 0 || rect.Height <= 0) continue;

                bool enabled = CanDrag(i);
                bool hot = enabled && (i == _hoverBar || i == _dragBar);

                dc.DrawRoundedRectangle(hot ? active : idle, null, rect, 2, 2);

                if (hot)
                {
                    bool horizontal = EffectiveOrientation == Orientation.Horizontal;
                    double length = Math.Min(horizontal ? rect.Height : rect.Width, 28);
                    if (horizontal)
                    {
                        var grip = new Rect(rect.X + rect.Width / 2 - 1, rect.Y + rect.Height / 2 - length / 2, 2, length);
                        dc.DrawRoundedRectangle(Brushes.White, null, grip, 1, 1);
                    }
                    else
                    {
                        var grip = new Rect(rect.X + rect.Width / 2 - length / 2, rect.Y + rect.Height / 2 - 1, length, 2);
                        dc.DrawRoundedRectangle(Brushes.White, null, grip, 1, 1);
                    }
                }
                else if (!enabled)
                {
                    // 锁定状态：在分隔条中线上画虚线，提示不可拖动
                    bool horizontal = EffectiveOrientation == Orientation.Horizontal;
                    var pen = new Pen(handle, 1) { DashStyle = new DashStyle(new double[] { 2, 2 }, 0) };
                    if (horizontal)
                    {
                        double x = rect.X + rect.Width / 2;
                        dc.DrawLine(pen, new Point(x, rect.Y + 4), new Point(x, rect.Bottom - 4));
                    }
                    else
                    {
                        double y = rect.Y + rect.Height / 2;
                        dc.DrawLine(pen, new Point(rect.X + 4, y), new Point(rect.Right - 4, y));
                    }
                }

                // 可折叠面板：在分隔条中点画一个带箭头的圆形把手
                if (IsCollapsibleBar(i) && !Locked)
                {
                    DrawCollapseHandle(dc, i, rect, active, idle);
                }
            }
        }

        private void DrawCollapseHandle(DrawingContext dc, int barIndex, Rect rect, Brush accent, Brush border)
        {
            var prev = (AntSplitterPanel)InternalChildren[barIndex];
            bool horizontal = EffectiveOrientation == Orientation.Horizontal;
            bool hot = barIndex == _hoverBar || barIndex == _dragBar;

            Brush fill = hot ? accent : BrushOf("AntBgContainerBrush", Brushes.White);
            var pen = new Pen(BrushOf("AntBorderSecondaryBrush", Brushes.Gainsboro), 1);
            Point center = new(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);

            dc.DrawEllipse(fill, pen, center, 8, 8);

            Brush glyph = hot ? Brushes.White : BrushOf("AntTextSecondaryBrush", Brushes.Gray);
            var glyphPen = new Pen(glyph, 1.4) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
            double arrow = 3;

            if (horizontal)
            {
                // 竖分隔条：展开时箭头朝左，折叠后朝右
                bool left = !prev.IsCollapsed;
                double tipX = center.X + (left ? -arrow : arrow);
                double tailX = center.X + (left ? arrow : -arrow);
                dc.DrawLine(glyphPen, new Point(tailX, center.Y - arrow), new Point(tipX, center.Y));
                dc.DrawLine(glyphPen, new Point(tipX, center.Y), new Point(tailX, center.Y + arrow));
            }
            else
            {
                bool up = !prev.IsCollapsed;
                double tipY = center.Y + (up ? -arrow : arrow);
                double tailY = center.Y + (up ? arrow : -arrow);
                dc.DrawLine(glyphPen, new Point(center.X - arrow, tailY), new Point(center.X, tipY));
                dc.DrawLine(glyphPen, new Point(center.X, tipY), new Point(center.X + arrow, tailY));
            }
        }

        private bool IsCollapsibleBar(int barIndex)
            => barIndex >= 0 && barIndex < InternalChildren.Count
               && InternalChildren[barIndex] is AntSplitterPanel { Collapsible: true };

        private bool OnCollapseHandle(int barIndex, Point point)
        {
            if (!IsCollapsibleBar(barIndex)) return false;
            Rect rect = _barRects[barIndex];
            var center = new Point(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
            return (point - center).Length <= 9;
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (Locked) return;

            Point point = e.GetPosition(this);
            int bar = BarAt(point);
            if (bar < 0) return;

            // 点击分隔条上的圆形把手：折叠 / 展开相邻的可折叠面板
            if (OnCollapseHandle(bar, point))
            {
                var panel = (AntSplitterPanel)InternalChildren[bar];
                panel.IsCollapsed = !panel.IsCollapsed;
                _sizes = null;
                InvalidateMeasure();
                SizesChanged?.Invoke(this, GetSizes());
                e.Handled = true;
                return;
            }

            // 双击分隔条：恢复初始尺寸（antd 的「双击重置」）
            if (e.ClickCount == 2 && ResetOnDoubleClick)
            {
                ResetSizes();
                e.Handled = true;
                return;
            }

            if (!CanDrag(bar)) return;

            var sizes = _lastSizes;
            if (sizes.Length <= bar + 1) return;

            _dragBar = bar;
            _dragOrigin = EffectiveOrientation == Orientation.Horizontal
                ? e.GetPosition(this).X
                : e.GetPosition(this).Y;
            _dragPrev = sizes[bar];
            _dragNext = sizes[bar + 1];
            _sizes ??= EnsureSizes(InternalChildren.Count).ToArray();
            CaptureMouse();
            InvalidateVisual();
            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_dragBar >= 0)
            {
                Point point = e.GetPosition(this);
                double current = EffectiveOrientation == Orientation.Horizontal ? point.X : point.Y;
                double delta = current - _dragOrigin;

                var prev = InternalChildren[_dragBar] as AntSplitterPanel;
                var next = InternalChildren[_dragBar + 1] as AntSplitterPanel;

                double prevMin = prev?.MinSize ?? 0;
                double prevMax = prev?.MaxSize ?? double.PositiveInfinity;
                double nextMin = next?.MinSize ?? 0;
                double nextMax = next?.MaxSize ?? double.PositiveInfinity;

                double newPrev = Clamp(_dragPrev + delta, prevMin, prevMax);
                double shift = newPrev - _dragPrev;
                double newNext = Clamp(_dragNext - shift, nextMin, nextMax);
                newPrev = Clamp(_dragPrev + (_dragNext - newNext), prevMin, prevMax);

                if (_sizes != null && _sizes.Length > _dragBar + 1)
                {
                    _sizes[_dragBar] = newPrev;
                    _sizes[_dragBar + 1] = newNext;
                    InvalidateMeasure();
                }                return;
            }

            int bar = BarAt(e.GetPosition(this));
            if (bar != _hoverBar)
            {
                _hoverBar = bar;
                Cursor = CanDrag(bar)
                    ? (EffectiveOrientation == Orientation.Horizontal ? Cursors.SizeWE : Cursors.SizeNS)
                    : null;
                InvalidateVisual();
            }
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (_dragBar >= 0)
            {
                _dragBar = -1;
                ReleaseMouseCapture();
                InvalidateVisual();
                SizesChanged?.Invoke(this, GetSizes());
                e.Handled = true;
            }
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            if (_dragBar >= 0) return;
            if (_hoverBar >= 0)
            {
                _hoverBar = -1;
                Cursor = null;
                InvalidateVisual();
            }
        }
    }
}
