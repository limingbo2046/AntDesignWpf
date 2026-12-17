using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>
    /// antd Tree 的 WPF 形态：TreeView + antd 语义属性。
    /// 属性以附加属性注册并开启 Inherits，因此 TreeViewItem 模板内可直接读到节点的勾选/连线/图标开关。
    /// <para>English: WPF implementation of the antd Tree component.</para></summary>
    public class AntTree : TreeView
    {
        public static readonly DependencyProperty IsCheckableProperty = DependencyProperty.RegisterAttached(
            "IsCheckable", typeof(bool), typeof(AntTree),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        public static readonly DependencyProperty ShowLineProperty = DependencyProperty.RegisterAttached(
            "ShowLine", typeof(bool), typeof(AntTree),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        public static readonly DependencyProperty ShowIconProperty = DependencyProperty.RegisterAttached(
            "ShowIcon", typeof(bool), typeof(AntTree),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        public static readonly DependencyProperty IsBlockNodeProperty = DependencyProperty.RegisterAttached(
            "IsBlockNode", typeof(bool), typeof(AntTree),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        public static readonly DependencyProperty IsDraggableProperty = DependencyProperty.RegisterAttached(
            "IsDraggable", typeof(bool), typeof(AntTree),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits,
                (d, e) => { if (d is AntTree tree) tree.AllowDrop = (bool)e.NewValue; }));

        public static readonly DependencyProperty IsLoadableProperty = DependencyProperty.RegisterAttached(
            "IsLoadable", typeof(bool), typeof(AntTree), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsLoadedProperty = DependencyProperty.RegisterAttached(
            "IsLoaded", typeof(bool), typeof(AntTree), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty SearchValueProperty = DependencyProperty.Register(
            nameof(SearchValue), typeof(string), typeof(AntTree),
            new FrameworkPropertyMetadata(null, (d, e) => ((AntTree)d)._search?.Apply((string)e.NewValue)));

        /// <summary>节点自定义图标：字符串字形、任意 FrameworkElement（Path/Icon 等），未设时回落到 showIcon 的文件夹图标。</summary>
        public static readonly DependencyProperty IconProperty = DependencyProperty.RegisterAttached(
            "Icon", typeof(object), typeof(AntTree), new FrameworkPropertyMetadata(null));

        public static bool GetIsCheckable(DependencyObject d) => (bool)d.GetValue(IsCheckableProperty);
        public static void SetIsCheckable(DependencyObject d, bool value) => d.SetValue(IsCheckableProperty, value);

        public static bool GetShowLine(DependencyObject d) => (bool)d.GetValue(ShowLineProperty);
        public static void SetShowLine(DependencyObject d, bool value) => d.SetValue(ShowLineProperty, value);

        public static bool GetShowIcon(DependencyObject d) => (bool)d.GetValue(ShowIconProperty);
        public static void SetShowIcon(DependencyObject d, bool value) => d.SetValue(ShowIconProperty, value);

        public static bool GetIsBlockNode(DependencyObject d) => (bool)d.GetValue(IsBlockNodeProperty);
        public static void SetIsBlockNode(DependencyObject d, bool value) => d.SetValue(IsBlockNodeProperty, value);

        public static bool GetIsDraggable(DependencyObject d) => (bool)d.GetValue(IsDraggableProperty);
        public static void SetIsDraggable(DependencyObject d, bool value) => d.SetValue(IsDraggableProperty, value);

        public static bool GetIsLoadable(DependencyObject d) => (bool)d.GetValue(IsLoadableProperty);
        public static void SetIsLoadable(DependencyObject d, bool value) => d.SetValue(IsLoadableProperty, value);

        public static bool GetIsLoaded(DependencyObject d) => (bool)d.GetValue(IsLoadedProperty);
        public static void SetIsLoaded(DependencyObject d, bool value) => d.SetValue(IsLoadedProperty, value);

        public static object GetIcon(DependencyObject d) => d.GetValue(IconProperty);
        public static void SetIcon(DependencyObject d, object value) => d.SetValue(IconProperty, value);

        /// <summary>节点前显示勾选框（antd checkable）。</summary>
        public bool IsCheckable
        {
            get => (bool)GetValue(IsCheckableProperty);
            set => SetValue(IsCheckableProperty, value);
        }

        /// <summary>节点间显示连接线（antd showLine）。</summary>
        public bool ShowLine
        {
            get => (bool)GetValue(ShowLineProperty);
            set => SetValue(ShowLineProperty, value);
        }

        /// <summary>节点前显示图标（antd showIcon）。</summary>
        public bool ShowIcon
        {
            get => (bool)GetValue(ShowIconProperty);
            set => SetValue(ShowIconProperty, value);
        }

        /// <summary>节点撑满整行、整行可点（antd blockNode）。</summary>
        public bool IsBlockNode
        {
            get => (bool)GetValue(IsBlockNodeProperty);
            set => SetValue(IsBlockNodeProperty, value);
        }

        /// <summary>开启拖放排序：可把节点拖到其他节点内部或前后（antd draggable）。</summary>
        public bool IsDraggable
        {
            get => (bool)GetValue(IsDraggableProperty);
            set => SetValue(IsDraggableProperty, value);
        }

        /// <summary>一次拖放完成后触发，参数含被拖节点、目标节点与落点关系。</summary>
        public event EventHandler<AntTreeItemMovedEventArgs> ItemMoved;

        /// <summary>展开标记为 <see cref="GetIsLoadable"/> 的节点时触发，用于异步提供子节点。</summary>
        public event EventHandler<AntTreeNodeLoadEventArgs> LoadNode;

        /// <summary>搜索关键字：命中节点高亮、自动展开命中路径，未命中的分支隐藏；置空恢复原状。</summary>
        public string SearchValue
        {
            get => (string)GetValue(SearchValueProperty);
            set => SetValue(SearchValueProperty, value);
        }

        private readonly AntTreeDragDropController _dragDrop;
        private readonly AntTreeAsyncLoader _asyncLoader;
        private readonly AntTreeSearchController _search;

        public AntTree()
        {
            _dragDrop = new AntTreeDragDropController(this);
            _dragDrop.ItemMoved += (s, e) => ItemMoved?.Invoke(this, e);
            _asyncLoader = new AntTreeAsyncLoader(this);
            _asyncLoader.LoadRequested += (s, e) => LoadNode?.Invoke(this, e);
            _search = new AntTreeSearchController(this);
        }
    }
}
