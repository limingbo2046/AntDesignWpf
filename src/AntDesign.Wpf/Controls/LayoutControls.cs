using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace AntDesign.Wpf
{
    public enum AntFlexDirection
    {
        Row,
        Column
    }

    public enum AntFlexJustify
    {
        Start,
        Center,
        End,
        SpaceBetween,
        SpaceAround,
        SpaceEvenly
    }

    public enum AntFlexAlign
    {
        Start,
        Center,
        End,
        Stretch
    }

    public enum AntFlexAlignSelf
    {
        Auto,
        Start,
        Center,
        End,
        Stretch
    }

    /// <summary>CSS Flexbox 的子项属性：flex-grow / flex-shrink / flex-basis / align-self。</summary>
    public static class AntFlex
    {
        public static readonly DependencyProperty GrowProperty = DependencyProperty.RegisterAttached(
            "Grow", typeof(double), typeof(AntFlex),
            new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsParentMeasure | FrameworkPropertyMetadataOptions.AffectsParentArrange));

        public static readonly DependencyProperty ShrinkProperty = DependencyProperty.RegisterAttached(
            "Shrink", typeof(double), typeof(AntFlex),
            new FrameworkPropertyMetadata(1d, FrameworkPropertyMetadataOptions.AffectsParentMeasure | FrameworkPropertyMetadataOptions.AffectsParentArrange));

        public static readonly DependencyProperty BasisProperty = DependencyProperty.RegisterAttached(
            "Basis", typeof(double), typeof(AntFlex),
            new FrameworkPropertyMetadata(double.NaN, FrameworkPropertyMetadataOptions.AffectsParentMeasure | FrameworkPropertyMetadataOptions.AffectsParentArrange));

        public static readonly DependencyProperty AlignSelfProperty = DependencyProperty.RegisterAttached(
            "AlignSelf", typeof(AntFlexAlignSelf), typeof(AntFlex),
            new FrameworkPropertyMetadata(AntFlexAlignSelf.Auto, FrameworkPropertyMetadataOptions.AffectsParentArrange));

        public static double GetGrow(DependencyObject element) => (double)element.GetValue(GrowProperty);
        public static void SetGrow(DependencyObject element, double value) => element.SetValue(GrowProperty, value);

        public static double GetShrink(DependencyObject element) => (double)element.GetValue(ShrinkProperty);
        public static void SetShrink(DependencyObject element, double value) => element.SetValue(ShrinkProperty, value);

        public static double GetBasis(DependencyObject element) => (double)element.GetValue(BasisProperty);
        public static void SetBasis(DependencyObject element, double value) => element.SetValue(BasisProperty, value);

        public static AntFlexAlignSelf GetAlignSelf(DependencyObject element) => (AntFlexAlignSelf)element.GetValue(AlignSelfProperty);
        public static void SetAlignSelf(DependencyObject element, AntFlexAlignSelf value) => element.SetValue(AlignSelfProperty, value);
    }

    /// <summary>CSS Flexbox 的容器属性：flex-direction / justify-content / align-items / flex-wrap / gap。<para>English: WPF implementation of the antd Flex Panel component.</para></summary>
    public class AntFlexPanel : Panel
    {
        public static readonly DependencyProperty DirectionProperty = DependencyProperty.Register(
            nameof(Direction), typeof(AntFlexDirection), typeof(AntFlexPanel),
            new FrameworkPropertyMetadata(AntFlexDirection.Row, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public static readonly DependencyProperty JustifyProperty = DependencyProperty.Register(
            nameof(Justify), typeof(AntFlexJustify), typeof(AntFlexPanel),
            new FrameworkPropertyMetadata(AntFlexJustify.Start, FrameworkPropertyMetadataOptions.AffectsArrange));

        public static readonly DependencyProperty AlignProperty = DependencyProperty.Register(
            nameof(Align), typeof(AntFlexAlign), typeof(AntFlexPanel),
            new FrameworkPropertyMetadata(AntFlexAlign.Start, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public static readonly DependencyProperty GapProperty = DependencyProperty.Register(
            nameof(Gap), typeof(double), typeof(AntFlexPanel),
            new FrameworkPropertyMetadata(8d, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public static readonly DependencyProperty WrapProperty = DependencyProperty.Register(
            nameof(Wrap), typeof(bool), typeof(AntFlexPanel),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure));
        /// <summary>方向。<para>English: Gets or sets the Direction value.</para></summary>

        public AntFlexDirection Direction
        {
            get => (AntFlexDirection)GetValue(DirectionProperty);
            set => SetValue(DirectionProperty, value);
        }
        /// <summary>主轴对齐。<para>English: Gets or sets the Justify value.</para></summary>

        public AntFlexJustify Justify
        {
            get => (AntFlexJustify)GetValue(JustifyProperty);
            set => SetValue(JustifyProperty, value);
        }
        /// <summary>交叉轴对齐。<para>English: Gets or sets the Align value.</para></summary>

        public AntFlexAlign Align
        {
            get => (AntFlexAlign)GetValue(AlignProperty);
            set => SetValue(AlignProperty, value);
        }
        /// <summary>间隙。<para>English: Gets or sets the Gap value.</para></summary>

        public double Gap
        {
            get => (double)GetValue(GapProperty);
            set => SetValue(GapProperty, value);
        }
        /// <summary>是否换行。<para>English: Gets or sets the Wrap value.</para></summary>

        public bool Wrap
        {
            get => (bool)GetValue(WrapProperty);
            set => SetValue(WrapProperty, value);
        }

        private sealed class FlexItem
        {
            public FlexItem(UIElement child, Size size, double baseMain)
            {
                Child = child;
                Size = size;
                BaseMain = baseMain;
            }
            /// <summary>获取或设置 Child。<para>English: Gets or sets the Child value.</para></summary>

            public UIElement Child { get; }
            /// <summary>尺寸。<para>English: Gets or sets the Size value.</para></summary>
            public Size Size { get; }
            /// <summary>获取或设置 BaseMain。<para>English: Gets or sets the BaseMain value.</para></summary>
            public double BaseMain { get; }
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            bool row = Direction == AntFlexDirection.Row;
            double gap = Math.Max(0, Gap);
            double mainLimit = MainLimit(availableSize, row);
            var lines = BuildLines(mainLimit, row, gap, out double maxMain, out double totalCross);

            double main = double.IsInfinity(mainLimit) ? maxMain : Math.Max(0, mainLimit);
            double crossAvailable = row ? availableSize.Height : availableSize.Width;
            double cross = double.IsInfinity(crossAvailable) ? totalCross : Math.Max(0, crossAvailable);
            return row ? new Size(main, cross) : new Size(cross, main);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            bool row = Direction == AntFlexDirection.Row;
            double gap = Math.Max(0, Gap);
            double mainLimit = MainLimit(finalSize, row);
            double crossLimit = row ? finalSize.Height : finalSize.Width;
            var lines = BuildLines(mainLimit, row, gap, out _, out _);

            double crossPos = 0;
            foreach (var line in lines)
            {
                double lineCross = 0;
                foreach (var item in line)
                {
                    lineCross = Math.Max(lineCross, CrossSize(item.Size, row));
                }
                // 列方向必须让行占满容器宽度，否则无 Width 的子元素测出来是 0 宽。
                if (!row && Align == AntFlexAlign.Stretch && !double.IsInfinity(crossLimit))
                {
                    lineCross = crossLimit;
                }

                int count = line.Count;
                double baseSum = 0;
                double totalGrow = 0;
                double totalShrinkWeight = 0;
                foreach (var item in line)
                {
                    baseSum += item.BaseMain;
                    totalGrow += Math.Max(0, AntFlex.GetGrow(item.Child));
                    totalShrinkWeight += Math.Max(0, AntFlex.GetShrink(item.Child)) * item.BaseMain;
                }
                baseSum += gap * Math.Max(0, count - 1);

                double free = mainLimit - baseSum;
                double[] mains = new double[count];
                for (int i = 0; i < count; i++)
                {
                    mains[i] = line[i].BaseMain;
                }

                if (free > 0 && totalGrow > 0)
                {
                    for (int i = 0; i < count; i++)
                    {
                        mains[i] += free * Math.Max(0, AntFlex.GetGrow(line[i].Child)) / totalGrow;
                    }
                }
                else if (free < 0 && totalShrinkWeight > 0)
                {
                    for (int i = 0; i < count; i++)
                    {
                        double weight = Math.Max(0, AntFlex.GetShrink(line[i].Child)) * line[i].BaseMain;
                        mains[i] = Math.Max(0, mains[i] + free * weight / totalShrinkWeight);
                    }
                }

                double lineMain = gap * Math.Max(0, count - 1);
                foreach (double value in mains)
                {
                    lineMain += value;
                }

                double mainPos;
                double extraGap = 0;
                switch (Justify)
                {
                    case AntFlexJustify.Center:
                        mainPos = Math.Max(0, (mainLimit - lineMain) / 2);
                        break;
                    case AntFlexJustify.End:
                        mainPos = Math.Max(0, mainLimit - lineMain);
                        break;
                    case AntFlexJustify.SpaceBetween:
                        mainPos = 0;
                        if (count > 1)
                        {
                            extraGap = Math.Max(0, mainLimit - lineMain) / (count - 1);
                        }
                        break;
                    case AntFlexJustify.SpaceAround:
                        double around = count > 0 ? Math.Max(0, mainLimit - lineMain) / count : 0;
                        mainPos = around / 2;
                        extraGap = around;
                        break;
                    case AntFlexJustify.SpaceEvenly:
                        double evenly = count > 0 ? Math.Max(0, mainLimit - lineMain) / (count + 1) : 0;
                        mainPos = evenly;
                        extraGap = evenly;
                        break;
                    default:
                        mainPos = 0;
                        break;
                }

                for (int i = 0; i < count; i++)
                {
                    var item = line[i];
                    double childCross = CrossSize(item.Size, row);
                    double crossOffset = 0;
                    double arrangedCross = childCross;
                    AntFlexAlign align = ResolveAlign(item.Child);
                    switch (align)
                    {
                        case AntFlexAlign.Center:
                            crossOffset = Math.Max(0, (lineCross - childCross) / 2);
                            break;
                        case AntFlexAlign.End:
                            crossOffset = Math.Max(0, lineCross - childCross);
                            break;
                        case AntFlexAlign.Stretch:
                            arrangedCross = lineCross;
                            break;
                    }

                    Rect rect = row
                        ? new Rect(mainPos, crossPos + crossOffset, mains[i], arrangedCross)
                        : new Rect(crossPos + crossOffset, mainPos, arrangedCross, mains[i]);
                    item.Child.Arrange(rect);
                    mainPos += mains[i] + gap + extraGap;
                }

                crossPos += lineCross + gap;
            }

            return finalSize;
        }

        private AntFlexAlign ResolveAlign(UIElement child)
        {
            AntFlexAlignSelf self = AntFlex.GetAlignSelf(child);
            return self switch
            {
                AntFlexAlignSelf.Start => AntFlexAlign.Start,
                AntFlexAlignSelf.Center => AntFlexAlign.Center,
                AntFlexAlignSelf.End => AntFlexAlign.End,
                AntFlexAlignSelf.Stretch => AntFlexAlign.Stretch,
                _ => Align
            };
        }

        private List<List<FlexItem>> BuildLines(double mainLimit, bool row, double gap,
            out double maxMain, out double totalCross)
        {
            var lines = new List<List<FlexItem>>();
            var current = new List<FlexItem>();
            double lineExtent = 0;
            maxMain = 0;
            totalCross = 0;

            foreach (UIElement child in InternalChildren)
            {
                child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                Size size = child.DesiredSize;
                double basis = AntFlex.GetBasis(child);
                double childMain = double.IsNaN(basis) ? MainSize(size, row) : Math.Max(0, basis);

                if (Wrap && current.Count > 0 && lineExtent + gap + childMain > mainLimit)
                {
                    maxMain = Math.Max(maxMain, lineExtent);
                    totalCross += MaxCross(current, row);
                    if (lines.Count > 0 || current.Count > 0)
                    {
                        totalCross += gap;
                    }
                    lines.Add(current);
                    current = new List<FlexItem>();
                    lineExtent = 0;
                }

                if (current.Count > 0)
                {
                    lineExtent += gap;
                }

                current.Add(new FlexItem(child, size, childMain));
                lineExtent += childMain;
                maxMain = Math.Max(maxMain, lineExtent);
            }

            if (current.Count > 0)
            {
                totalCross += MaxCross(current, row);
                lines.Add(current);
            }

            return lines;
        }

        private static double MaxCross(List<FlexItem> line, bool row)
        {
            double max = 0;
            foreach (var item in line)
            {
                max = Math.Max(max, CrossSize(item.Size, row));
            }
            return max;
        }

        private static double MainSize(Size size, bool row)
            => row ? size.Width : size.Height;

        private static double CrossSize(Size size, bool row)
            => row ? size.Height : size.Width;

        private static double MainLimit(Size size, bool row)
            => row ? size.Width : size.Height;
    }
    public enum AntLayoutDock
    {
        Top,
        Bottom,
        Left,
        Right,
        Fill
    }

    /// <summary>antd Layout：按 Dock 附着属性组织 Header / Sider / Content / Footer，余下空间给 Fill 区域。<para>English: WPF implementation of the antd Layout component.</para></summary>
    public class AntLayout : Panel
    {
        public static readonly DependencyProperty DockProperty = DependencyProperty.RegisterAttached(
            "Dock", typeof(AntLayoutDock), typeof(AntLayout),
            new FrameworkPropertyMetadata(AntLayoutDock.Fill, FrameworkPropertyMetadataOptions.AffectsParentMeasure | FrameworkPropertyMetadataOptions.AffectsParentArrange));

        public static AntLayoutDock GetDock(DependencyObject element)
            => (AntLayoutDock)element.GetValue(DockProperty);

        public static void SetDock(DependencyObject element, AntLayoutDock value)
            => element.SetValue(DockProperty, value);

        protected override Size MeasureOverride(Size availableSize)
        {
            double width = double.IsInfinity(availableSize.Width) ? 0 : availableSize.Width;
            double height = double.IsInfinity(availableSize.Height) ? 0 : availableSize.Height;
            bool boundedWidth = !double.IsInfinity(availableSize.Width);
            bool boundedHeight = !double.IsInfinity(availableSize.Height);
            double stackedHeight = 0;
            double stackedWidth = 0;
            double fillHeight = 0;
            double fillWidth = 0;

            foreach (UIElement child in InternalChildren)
            {
                AntLayoutDock dock = GetDock(child);
                Size constraint = new Size(
                    dock is AntLayoutDock.Left or AntLayoutDock.Right || !boundedWidth ? double.PositiveInfinity : width,
                    dock is AntLayoutDock.Top or AntLayoutDock.Bottom || !boundedHeight ? double.PositiveInfinity : height);
                child.Measure(constraint);
                Size desired = child.DesiredSize;
                switch (dock)
                {
                    case AntLayoutDock.Top:
                    case AntLayoutDock.Bottom:
                        height = Math.Max(0, height - desired.Height);
                        stackedHeight += desired.Height;
                        fillWidth = Math.Max(fillWidth, desired.Width);
                        break;
                    case AntLayoutDock.Left:
                    case AntLayoutDock.Right:
                        width = Math.Max(0, width - desired.Width);
                        stackedWidth += desired.Width;
                        fillHeight = Math.Max(fillHeight, desired.Height);
                        break;
                    default:
                        fillHeight = Math.Max(fillHeight, desired.Height);
                        fillWidth = Math.Max(fillWidth, desired.Width);
                        break;
                }
            }

            return new Size(
                boundedWidth ? availableSize.Width : stackedWidth + fillWidth,
                boundedHeight ? availableSize.Height : stackedHeight + fillHeight);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            Rect remaining = new Rect(0, 0, finalSize.Width, finalSize.Height);
            foreach (UIElement child in InternalChildren)
            {
                if (remaining.Width <= 0 || remaining.Height <= 0) break;
                Size desired = child.DesiredSize;
                Rect rect;
                switch (GetDock(child))
                {
                    case AntLayoutDock.Top:
                        rect = new Rect(remaining.X, remaining.Y, remaining.Width, Math.Min(desired.Height, remaining.Height));
                        remaining = new Rect(remaining.X, remaining.Y + rect.Height, remaining.Width, Math.Max(0, remaining.Height - rect.Height));
                        break;
                    case AntLayoutDock.Bottom:
                        double h = Math.Min(desired.Height, remaining.Height);
                        rect = new Rect(remaining.X, remaining.Bottom - h, remaining.Width, h);
                        remaining = new Rect(remaining.X, remaining.Y, remaining.Width, Math.Max(0, remaining.Height - h));
                        break;
                    case AntLayoutDock.Left:
                        double w = Math.Min(desired.Width, remaining.Width);
                        rect = new Rect(remaining.X, remaining.Y, w, remaining.Height);
                        remaining = new Rect(remaining.X + w, remaining.Y, Math.Max(0, remaining.Width - w), remaining.Height);
                        break;
                    case AntLayoutDock.Right:
                        double rw = Math.Min(desired.Width, remaining.Width);
                        rect = new Rect(remaining.Right - rw, remaining.Y, rw, remaining.Height);
                        remaining = new Rect(remaining.X, remaining.Y, Math.Max(0, remaining.Width - rw), remaining.Height);
                        break;
                    default:
                        rect = remaining;
                        remaining = new Rect(remaining.Right, remaining.Y, 0, 0);
                        break;
                }
                child.Arrange(rect);
            }

            return finalSize;
        }
    }
}
