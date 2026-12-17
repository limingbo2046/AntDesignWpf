using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AntDesign.Wpf
{
    /// <summary>异步加载节点的完成回调参数。<para>English: WPF implementation of the antd Tree Node Load Event Args component.</para></summary>
    public class AntTreeNodeLoadEventArgs : EventArgs
    {
        private readonly Action<IEnumerable<TreeViewItem>> _complete;
        private readonly Action _fail;

        internal AntTreeNodeLoadEventArgs(TreeViewItem node,
            Action<IEnumerable<TreeViewItem>> complete, Action fail)
        {
            Node = node;
            _complete = complete;
            _fail = fail;
        }

        /// <summary>正在加载子节点的节点。</summary>
        public TreeViewItem Node { get; }

        /// <summary>加载完成，用这些节点填充子级。</summary>
        public void SetChildren(IEnumerable<TreeViewItem> children) => _complete(children);

        /// <summary>加载失败：移除 loading 行并收起节点。</summary>
        public void Fail() => _fail();
    }

    /// <summary>四点半透明拖尾的加载指示器，持续旋转。</summary>
    internal class AntTreeLoadingSpinner : Grid
    {
        public AntTreeLoadingSpinner()
        {
            Width = 14;
            Height = 14;
            RenderTransformOrigin = new Point(0.5, 0.5);
            var rotate = new RotateTransform(0);
            RenderTransform = rotate;

            var canvas = new Canvas { Width = 14, Height = 14 };
            // 四个点绕中心排成半径 5 的轨道
            var spots = new[] { (5.5, 0.2), (11.5, 5.5), (5.5, 11.5), (0.2, 5.5) };
            for (var i = 0; i < spots.Length; i++)
            {
                var dot = new System.Windows.Shapes.Ellipse { Width = 3, Height = 3 };
                dot.SetResourceReference(System.Windows.Shapes.Shape.FillProperty, "AntPrimaryBrush");
                dot.Opacity = i switch { 0 => 1.0, 1 => 0.75, 2 => 0.5, _ => 0.28 };
                Canvas.SetLeft(dot, spots[i].Item1);
                Canvas.SetTop(dot, spots[i].Item2);
                canvas.Children.Add(dot);
            }
            Children.Add(canvas);

            Loaded += (s, e) =>
            {
                rotate.BeginAnimation(RotateTransform.AngleProperty,
                    new DoubleAnimation(0, 360, TimeSpan.FromSeconds(1.1)) { RepeatBehavior = RepeatBehavior.Forever });
            };
            Unloaded += (s, e) => rotate.BeginAnimation(RotateTransform.AngleProperty, null);
        }
    }

    /// <summary>AntTree 的异步加载实现：展开可加载节点时插入 loading 行，回调后替换为子节点。</summary>
    internal sealed class AntTreeAsyncLoader
    {
        private readonly AntTree _tree;
        private readonly Dictionary<TreeViewItem, TreeViewItem> _pending = new();

        public AntTreeAsyncLoader(AntTree tree)
        {
            _tree = tree;
            _tree.AddHandler(TreeViewItem.ExpandedEvent, new RoutedEventHandler(OnItemExpanded));
        }

        public event EventHandler<AntTreeNodeLoadEventArgs> LoadRequested;

        private void OnItemExpanded(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is not TreeViewItem item) return;
            if (_pending.ContainsKey(item)) return;
            if (AntTree.GetIsLoaded(item)) return;
            if (!AntTree.GetIsLoadable(item)) return;
            if (item.Items.Count > 0) return;

            var loading = CreateLoadingRow();
            item.Items.Add(loading);
            _pending[item] = loading;

            var args = new AntTreeNodeLoadEventArgs(item,
                children => Complete(item, children),
                () => Fail(item));
            LoadRequested?.Invoke(_tree, args);
        }

        private static TreeViewItem CreateLoadingRow()
        {
            var panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2, 1, 0, 1) };
            panel.Children.Add(new AntTreeLoadingSpinner { VerticalAlignment = VerticalAlignment.Center });
            var text = new TextBlock { Text = "加载中", Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            text.SetResourceReference(TextBlock.ForegroundProperty, "AntTextSecondaryBrush");
            panel.Children.Add(text);

            return new TreeViewItem
            {
                Header = panel,
                IsHitTestVisible = false,
                Focusable = false,
                Padding = new Thickness(0)
            };
        }

        private void Complete(TreeViewItem item, IEnumerable<TreeViewItem> children)
        {
            var loading = _pending[item];
            _pending.Remove(item);
            item.Items.Remove(loading);
            if (children != null)
            {
                foreach (var child in children)
                {
                    if (child != null) item.Items.Add(child);
                }
            }
            AntTree.SetIsLoaded(item, true);
            item.IsExpanded = true;
        }

        private void Fail(TreeViewItem item)
        {
            var loading = _pending[item];
            _pending.Remove(item);
            item.Items.Remove(loading);
            item.IsExpanded = false;
        }
    }
}
