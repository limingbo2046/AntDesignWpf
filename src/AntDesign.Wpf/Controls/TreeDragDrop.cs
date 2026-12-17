using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>节点被拖放到的位置关系。</summary>
    public enum AntTreeDropPosition
    {
        Before,
        After,
        Inside
    }
    /// <summary>树节点拖拽移动事件参数<para>English: WPF implementation of the antd Tree Item Moved Event Args component.</para></summary>

    public class AntTreeItemMovedEventArgs : EventArgs
    {
        public AntTreeItemMovedEventArgs(TreeViewItem item, TreeViewItem target, AntTreeDropPosition position)
        {
            Item = item;
            Target = target;
            Position = position;
        }
        /// <summary>获取或设置 Item。<para>English: Gets or sets the Item value.</para></summary>

        public TreeViewItem Item { get; }
        /// <summary>获取或设置 Target。<para>English: Gets or sets the Target value.</para></summary>
        public TreeViewItem Target { get; }
        /// <summary>获取或设置 Position。<para>English: Gets or sets the Position value.</para></summary>
        public AntTreeDropPosition Position { get; }
    }

    /// <summary>拖放指示层：前面/后面画主色横线，内部画主色圆角描边。</summary>
    internal class AntTreeDropAdorner : Adorner
    {
        private AntTreeDropPosition _position;
        private readonly Pen _pen;
        private readonly Brush _fill;

        public AntTreeDropAdorner(UIElement adornedElement) : base(adornedElement)
        {
            IsHitTestVisible = false;
            var brush = (Brush)((FrameworkElement)adornedElement).TryFindResource("AntPrimaryBrush") ?? Brushes.DodgerBlue;            _pen = new Pen(brush, 2);
            _fill = brush.Clone();
            _fill.Opacity = 0.10;
            _fill.Freeze();
        }
        /// <summary>获取或设置 Position。<para>English: Gets or sets the Position value.</para></summary>

        public AntTreeDropPosition Position
        {
            get => _position;
            set { _position = value; InvalidateVisual(); }
        }

        protected override void OnRender(DrawingContext dc)
        {
            var w = AdornedElement.RenderSize.Width;
            var h = AdornedElement.RenderSize.Height;
            if (w <= 0 || h <= 0) return;

            switch (_position)
            {
                case AntTreeDropPosition.Before:
                    dc.DrawLine(_pen, new Point(0, 1), new Point(w, 1));
                    break;
                case AntTreeDropPosition.After:
                    dc.DrawLine(_pen, new Point(0, h - 1), new Point(w, h - 1));
                    break;
                default:
                    dc.DrawRoundedRectangle(_fill, _pen, new Rect(1, 1, w - 2, h - 2), 4, 4);
                    break;
            }
        }
    }

    /// <summary>AntTree 的拖放排序实现，供 TreeControls.cs 中的 AntTree 调用。</summary>
    internal sealed class AntTreeDragDropController
    {
        private const string DragFormat = "AntDesign.Wpf.AntTreeItem";

        private readonly AntTree _tree;
        private TreeViewItem _dragItem;
        private Point _pressPoint;
        private bool _dragging;
        private AntTreeDropAdorner _adorner;
        private UIElement _adornedElement;

        public AntTreeDragDropController(AntTree tree)
        {
            _tree = tree;
            _tree.PreviewMouseLeftButtonDown += OnPreviewMouseLeftButtonDown;
            _tree.PreviewMouseMove += OnPreviewMouseMove;
            _tree.DragOver += OnDragOver;
            _tree.Drop += OnDrop;
            _tree.DragLeave += OnDragLeave;
            _tree.GiveFeedback += (s, e) => { e.UseDefaultCursors = false; Mouse.SetCursor(Cursors.SizeAll); e.Handled = true; };
        }

        public event EventHandler<AntTreeItemMovedEventArgs> ItemMoved;

        private void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _dragItem = null;
            if (e.ChangedButton != MouseButton.Left) return;

            var item = FindItem(e.OriginalSource as DependencyObject);
            if (item == null) return;

            // 展开箭头、勾选框上的点击不进入拖拽
            if (IsInteractiveControl(e.OriginalSource as DependencyObject)) return;

            _dragItem = item;
            _pressPoint = e.GetPosition(_tree);
        }

        private void OnPreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (_dragItem == null || _dragging || e.LeftButton != MouseButtonState.Pressed) return;

            var p = e.GetPosition(_tree);
            if (Math.Abs(p.X - _pressPoint.X) < SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(p.Y - _pressPoint.Y) < SystemParameters.MinimumVerticalDragDistance) return;

            var item = _dragItem;
            _dragItem = null;
            _dragging = true;
            try
            {
                var data = new DataObject(DragFormat, item);
                var effect = _tree.AllowDrop ? DragDrop.DoDragDrop(item, data, DragDropEffects.Move) : DragDropEffects.None;
                if (effect == DragDropEffects.None) ClearAdorner();
            }
            finally
            {
                _dragging = false;
            }
        }

        private void OnDragOver(object sender, DragEventArgs e)
        {
            e.Handled = true;
            if (!e.Data.GetDataPresent(DragFormat))
            {
                e.Effects = DragDropEffects.None;
                ClearAdorner();
                return;
            }

            var dragged = (TreeViewItem)e.Data.GetData(DragFormat);
            var target = FindItem(e.OriginalSource as DependencyObject);
            if (target == null || target == dragged || IsDescendant(dragged, target))
            {
                e.Effects = DragDropEffects.None;
                ClearAdorner();
                return;
            }

            var position = ResolvePosition(target, e.GetPosition(target));
            if (position == AntTreeDropPosition.Inside && !target.HasItems)
            {
                // 叶子节点只能作为前后兄弟
                position = e.GetPosition(target).Y < target.RenderSize.Height / 2
                    ? AntTreeDropPosition.Before
                    : AntTreeDropPosition.After;
            }

            e.Effects = DragDropEffects.Move;
            ShowAdorner(target, position);
        }

        private void OnDrop(object sender, DragEventArgs e)
        {
            e.Handled = true;
            ClearAdorner();
            if (!e.Data.GetDataPresent(DragFormat))
            {
                e.Effects = DragDropEffects.None;
                return;
            }

            var dragged = (TreeViewItem)e.Data.GetData(DragFormat);
            var target = FindItem(e.OriginalSource as DependencyObject);
            if (target == null || target == dragged || IsDescendant(dragged, target))
            {
                e.Effects = DragDropEffects.None;
                return;
            }

            var position = ResolvePosition(target, e.GetPosition(target));
            if (position == AntTreeDropPosition.Inside && !target.HasItems)
            {
                position = e.GetPosition(target).Y < target.RenderSize.Height / 2
                    ? AntTreeDropPosition.Before
                    : AntTreeDropPosition.After;
            }

            if (Move(dragged, target, position))
            {
                e.Effects = DragDropEffects.Move;
                ItemMoved?.Invoke(this, new AntTreeItemMovedEventArgs(dragged, target, position));
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
        }

        private void OnDragLeave(object sender, DragEventArgs e)
        {
            // 只在离开整棵树时清理，避免子元素切换时闪烁
            var p = e.GetPosition(_tree);
            if (p.X < 0 || p.Y < 0 || p.X > _tree.ActualWidth || p.Y > _tree.ActualHeight)
                ClearAdorner();
        }

        private static AntTreeDropPosition ResolvePosition(TreeViewItem target, Point p)
        {
            // 以“节点头部”为基准，而不是整个 TreeViewItem（展开时高度包含所有子节点）
            var header = FindHeader(target);
            var h = header?.ActualHeight ?? target.RenderSize.Height;
            var y = p.Y;
            if (header != null)
                y = p.Y - header.TranslatePoint(new Point(0, 0), target).Y;

            if (y < h * 0.25) return AntTreeDropPosition.Before;
            if (y > h * 0.75) return AntTreeDropPosition.After;
            return AntTreeDropPosition.Inside;
        }

        private static FrameworkElement FindHeader(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is FrameworkElement fe && fe.Name == "Header") return fe;
                var nested = FindHeader(child);
                if (nested != null) return nested;
            }
            return null;
        }

        private bool Move(TreeViewItem item, TreeViewItem target, AntTreeDropPosition position)
        {
            var oldParent = ItemsControl.ItemsControlFromItemContainer(item);

            if (position == AntTreeDropPosition.Inside)
            {
                if (oldParent == target) return false;
                Detach(item);
                target.IsExpanded = true;
                target.Items.Insert(0, item);
                item.IsSelected = true;
                return true;
            }

            var newParent = ItemsControl.ItemsControlFromItemContainer(target);
            if (newParent == null) return false;

            var index = newParent.Items.IndexOf(target);
            if (position == AntTreeDropPosition.After) index++;

            var oldIndex = oldParent == newParent ? newParent.Items.IndexOf(item) : -1;
            if (oldParent == newParent)
            {
                if (oldIndex < 0) return false;
                if (oldIndex < index) index--;
                if (oldIndex == index) return false;
            }

            Detach(item);
            if (index < 0 || index > newParent.Items.Count) index = newParent.Items.Count;
            newParent.Items.Insert(index, item);
            item.IsSelected = true;
            return true;
        }

        private static void Detach(TreeViewItem item)
        {
            var parent = ItemsControl.ItemsControlFromItemContainer(item);
            parent?.Items.Remove(item);
        }

        private static bool IsDescendant(TreeViewItem ancestor, TreeViewItem node)
        {
            var p = ItemsControl.ItemsControlFromItemContainer(node);
            while (p != null)
            {
                if (p == ancestor) return true;
                p = p is TreeViewItem tvi ? ItemsControl.ItemsControlFromItemContainer(tvi) : null;
            }
            return false;
        }

        private static bool IsInteractiveControl(DependencyObject source)
        {
            while (source != null && !(source is TreeViewItem))
            {
                if (source is ToggleButton || source is System.Windows.Controls.Primitives.ToggleButton || source is CheckBox)
                    return true;
                source = VisualTreeHelper.GetParent(source);
            }
            return false;
        }

        private TreeViewItem FindItem(DependencyObject source)
        {
            while (source != null)
            {
                if (source is TreeViewItem item)
                {
                    // 只接受属于本树的节点
                    var parent = ItemsControl.ItemsControlFromItemContainer(item);
                    while (parent != null && !ReferenceEquals(parent, _tree))
                        parent = parent is TreeViewItem tvi ? ItemsControl.ItemsControlFromItemContainer(tvi) : null;
                    return parent == null ? null : item;
                }
                source = VisualTreeHelper.GetParent(source);
            }
            return null;
        }

        private void ShowAdorner(TreeViewItem target, AntTreeDropPosition position)
        {
            var layer = AdornerLayer.GetAdornerLayer(target);
            if (layer == null) return;

            if (_adorner != null && _adornedElement == target)
            {
                _adorner.Position = position;
                return;
            }

            ClearAdorner();
            _adorner = new AntTreeDropAdorner(target) { Position = position };
            _adornedElement = target;
            layer.Add(_adorner);
        }

        private void ClearAdorner()
        {
            if (_adorner == null) return;
            var layer = AdornerLayer.GetAdornerLayer(_adorner);
            layer?.Remove(_adorner);
            _adorner = null;
            _adornedElement = null;
        }
    }
}
