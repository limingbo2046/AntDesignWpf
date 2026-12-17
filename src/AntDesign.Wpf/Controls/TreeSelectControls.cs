using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>TreeSelect 的节点数据。Children 为空即叶子。<para>English: WPF implementation of the antd Tree Select Item component.</para></summary>
    public class AntTreeSelectItem : INotifyPropertyChanged
    {
        private bool? _checkState;

        public AntTreeSelectItem(string text, string value, IEnumerable<AntTreeSelectItem>? children = null, bool enabled = true)
        {
            Text = text;
            Value = value;
            IsEnabled = enabled;
            Children = children?.ToList() ?? new List<AntTreeSelectItem>();
            foreach (var child in Children)
            {
                child.Parent = this;
            }
        }
        /// <summary>文本。<para>English: Gets or sets the Text value.</para></summary>

        public string Text { get; }
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>
        public string Value { get; }
        /// <summary>获取或设置 Children。<para>English: Gets or sets the Children value.</para></summary>
        public IList<AntTreeSelectItem> Children { get; }
        /// <summary>获取或设置 Parent。<para>English: Gets or sets the Parent value.</para></summary>
        public AntTreeSelectItem? Parent { get; internal set; }
        /// <summary>获取或设置 IsEnabled。<para>English: Gets or sets the IsEnabled value.</para></summary>
        public bool IsEnabled { get; }
        /// <summary>是否展开。<para>English: Gets or sets the IsExpanded value.</para></summary>
        public bool IsExpanded { get; set; }
        public bool IsLeaf => Children.Count == 0;

        /// <summary>节点图标：ImageSource 画图片、Geometry 画路径、字符串按文字字形画。</summary>
        public object? Icon { get; set; }

        /// <summary>子节点异步加载：为 true 且 Children 为空时显示展开箭头，展开触发 LoadData。</summary>
        public bool IsLazy { get; set; }

        /// <summary>补齐子节点（会回填 Parent，供异步加载后使用）。</summary>
        public void AddChildren(IEnumerable<AntTreeSelectItem> children)
        {
            foreach (var child in children)
            {
                child.Parent = this;
                Children.Add(child);
            }
        }

        /// <summary>勾选态：true 全选、false 未选、null 半选（父节点专用）。</summary>
        public bool? CheckState
        {
            get => _checkState;
            internal set
            {
                if (_checkState == value) return;
                _checkState = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CheckState)));
            }
        }

        /// <summary>从根到本节点的完整路径文本，如「浙江 / 杭州 / 西湖区」。</summary>
        public string PathText => Parent == null ? Text : Parent.PathText + " / " + Text;

        /// <summary>
        /// 业务模型转节点，等价于 antd 的 fieldNames：字段名由委托指定，树结构沿用模型自己的子集合。
        /// </summary>
        public static IList<AntTreeSelectItem> Adapt<T>(
            IEnumerable<T> source,
            Func<T, string> text,
            Func<T, string> value,
            Func<T, IEnumerable<T>?>? children = null,
            Func<T, bool>? enabled = null,
            Func<T, object?>? icon = null)
        {
            var result = new List<AntTreeSelectItem>();
            foreach (var entry in source)
            {
                if (entry == null) continue;
                var childSource = children?.Invoke(entry);
                var node = new AntTreeSelectItem(text(entry), value(entry), null, enabled?.Invoke(entry) ?? true)
                {
                    Icon = icon?.Invoke(entry)
                };
                if (childSource != null)
                {
                    foreach (var child in Adapt(childSource, text, value, children, enabled, icon))
                    {
                        child.Parent = node;
                        node.Children.Add(child);
                    }
                }
                result.Add(node);
            }
            return result;
        }

        public IEnumerable<AntTreeSelectItem> DescendantsAndSelf()        {
            yield return this;
            foreach (var child in Children)
            {
                foreach (var node in child.DescendantsAndSelf())
                {
                    yield return node;
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    /// <summary>下拉浮层相对选择框的位置，对应 antd 的 placement。</summary>
    public enum AntTreeSelectPlacement
    {
        BottomLeft,
        BottomRight,
        TopLeft,
        TopRight
    }

    /// <summary>勾选后回填哪些节点，对应 antd 的 showCheckedStrategy。</summary>
    public enum AntTreeSelectStrategy
    {
        /// <summary>所有选中节点（含父节点）。</summary>
        ShowAll,

        /// <summary>整枝都选中时只回填父节点。</summary>
        ShowParent,

        /// <summary>只回填叶子节点（默认）。</summary>
        ShowChild
    }

    /// <summary>变更来源。</summary>
    public enum AntTreeSelectChangeSource
    {
        Select,
        Deselect,
        Clear
    }
    /// <summary>树选择变更事件参数<para>English: WPF implementation of the antd Tree Select Changed Event Args component.</para></summary>

    public class AntTreeSelectChangedEventArgs : EventArgs    {
        public AntTreeSelectChangedEventArgs(IReadOnlyList<string> values, IReadOnlyList<AntTreeSelectItem> items, AntTreeSelectChangeSource source)
        {
            Values = values;
            Items = items;
            Source = source;
        }
        /// <summary>数值集合。<para>English: Gets or sets the Values value.</para></summary>

        public IReadOnlyList<string> Values { get; }
        /// <summary>数据项集合。<para>English: Gets or sets the Items value.</para></summary>
        public IReadOnlyList<AntTreeSelectItem> Items { get; }
        /// <summary>图片源。<para>English: Gets or sets the Source value.</para></summary>
        public AntTreeSelectChangeSource Source { get; }
    }
    /// <summary>树选择异步加载事件参数<para>English: WPF implementation of the antd Tree Select Load Data Event Args component.</para></summary>

    public class AntTreeSelectLoadDataEventArgs : EventArgs
    {
        public AntTreeSelectLoadDataEventArgs(AntTreeSelectItem item)
        {
            Item = item;
        }
        /// <summary>获取或设置 Item。<para>English: Gets or sets the Item value.</para></summary>

        public AntTreeSelectItem Item { get; }
    }

    /// <summary>antd TreeSelect：输入框外观的层级选择器，单选回填完整路径，勾选模式回填多个节点。<para>English: WPF implementation of the antd Tree Select component.</para></summary>
    public class AntTreeSelect : Control
    {
        public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
            nameof(ItemsSource), typeof(IEnumerable), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(null, (d, _) => ((AntTreeSelect)d).RebuildTree()));

        public static readonly DependencyProperty SelectedValueProperty = DependencyProperty.Register(
            nameof(SelectedValue), typeof(string), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(null, (d, _) => ((AntTreeSelect)d).ApplySelectedValue()));

        public static readonly DependencyProperty SelectedPathTextProperty = DependencyProperty.Register(
            nameof(SelectedPathText), typeof(string), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(string.Empty));

        public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
            nameof(Placeholder), typeof(string), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata("请选择"));

        public static readonly DependencyProperty IsDropDownOpenProperty = DependencyProperty.Register(
            nameof(IsDropDownOpen), typeof(bool), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, (d, e) => ((AntTreeSelect)d).OnOpenChanged((bool)e.NewValue)));

        public static readonly DependencyProperty MultipleProperty = DependencyProperty.Register(
            nameof(Multiple), typeof(bool), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(false, (d, _) => ((AntTreeSelect)d).RebuildTree()));

        public static readonly DependencyProperty TreeCheckableProperty = DependencyProperty.Register(
            nameof(TreeCheckable), typeof(bool), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(false, (d, _) => ((AntTreeSelect)d).RebuildTree()));

        public static readonly DependencyProperty ShowCheckedStrategyProperty = DependencyProperty.Register(
            nameof(ShowCheckedStrategy), typeof(AntTreeSelectStrategy), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(AntTreeSelectStrategy.ShowChild, (d, _) => ((AntTreeSelect)d).RefreshTrigger()));

        public static readonly DependencyProperty ShowSearchProperty = DependencyProperty.Register(
            nameof(ShowSearch), typeof(bool), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(false, (d, _) => ((AntTreeSelect)d).ApplyShowSearch()));

        public static readonly DependencyProperty SearchTextProperty = DependencyProperty.Register(
            nameof(SearchText), typeof(string), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                (d, _) => ((AntTreeSelect)d).OnSearchTextPropertyChanged()));

        public static readonly DependencyProperty AllowClearProperty = DependencyProperty.Register(
            nameof(AllowClear), typeof(bool), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(false, (d, _) => ((AntTreeSelect)d).RefreshTrigger()));

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size), typeof(AntSize), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(AntSize.Middle));

        public static readonly DependencyProperty VariantProperty = DependencyProperty.Register(
            nameof(Variant), typeof(AntPickerVariant), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(AntPickerVariant.Outlined));

        public static readonly DependencyProperty StatusProperty = DependencyProperty.Register(
            nameof(Status), typeof(Status), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(Status.Default));

        public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
            nameof(Placement), typeof(AntTreeSelectPlacement), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(AntTreeSelectPlacement.BottomLeft));

        public static readonly DependencyProperty ListHeightProperty = DependencyProperty.Register(
            nameof(ListHeight), typeof(double), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(256d, (d, _) => ((AntTreeSelect)d).UpdatePopupPlacement()));

        public static readonly DependencyProperty DefaultExpandAllProperty = DependencyProperty.Register(
            nameof(DefaultExpandAll), typeof(bool), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(false, (d, _) => ((AntTreeSelect)d).RebuildTree()));

        public static readonly DependencyProperty MaxCountProperty = DependencyProperty.Register(
            nameof(MaxCount), typeof(int), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(0, (d, _) => ((AntTreeSelect)d).RefreshCheckBoxes()));

        public static readonly DependencyProperty MaxTagCountProperty = DependencyProperty.Register(
            nameof(MaxTagCount), typeof(int), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(0, (d, _) => ((AntTreeSelect)d).RefreshTrigger()));

        public static readonly DependencyProperty NotFoundTextProperty = DependencyProperty.Register(
            nameof(NotFoundText), typeof(string), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata("暂无数据"));

        public static readonly DependencyProperty TreeLineProperty = DependencyProperty.Register(
            nameof(TreeLine), typeof(bool), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(false, (d, _) => ((AntTreeSelect)d).RebuildTree()));

        public static readonly DependencyProperty ShowLeafIconProperty = DependencyProperty.Register(
            nameof(ShowLeafIcon), typeof(bool), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(false, (d, _) => ((AntTreeSelect)d).RebuildTree()));

        public static readonly DependencyProperty NodeStyleProperty = DependencyProperty.Register(
            nameof(NodeStyle), typeof(Style), typeof(AntTreeSelect),
            new FrameworkPropertyMetadata(null, (d, _) => ((AntTreeSelect)d).RebuildTree()));


        private readonly Dictionary<TreeViewItem, AntTreeSelectItem> _nodeOf = new();
        private readonly Dictionary<AntTreeSelectItem, TreeViewItem> _itemOf = new();
        private readonly ObservableCollection<string> _checkedValues = new();
        private readonly List<AntTreeSelectItem> _allNodes = new();
        private readonly HashSet<AntTreeSelectItem> _loadRequested = new();

        private TreeView? _tree;
        private TreeViewItem? _selectedViewItem;
        private TextBox? _searchBox;
        private TextBlock? _valueText;
        private TextBlock? _placeholderText;
        private WrapPanel? _tags;
        private TextBlock? _emptyText;
        private Button? _clearButton;
        private Popup? _popup;
        private FrameworkElement? _popupRoot;
        private Border? _root;
        private bool _syncing;
        private bool _fromTagRemove;
        private bool _selecting;
        private double _nodeRowHeight;

        public AntTreeSelect()
        {
            CheckedValues = _checkedValues;
            _checkedValues.CollectionChanged += OnCheckedValuesChanged;
            Loaded += (_, _) => HookHostWindow();
        }
        /// <summary>数据源。<para>English: Gets or sets the ItemsSource value.</para></summary>

        public IEnumerable? ItemsSource
        {
            get => (IEnumerable?)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }
        /// <summary>获取或设置 SelectedValue。<para>English: Gets or sets the SelectedValue value.</para></summary>

        public string? SelectedValue
        {
            get => (string?)GetValue(SelectedValueProperty);
            set => SetValue(SelectedValueProperty, value);
        }
        /// <summary>获取或设置 SelectedPathText。<para>English: Gets or sets the SelectedPathText value.</para></summary>

        public string SelectedPathText
        {
            get => (string)GetValue(SelectedPathTextProperty);
            set => SetValue(SelectedPathTextProperty, value);
        }
        /// <summary>占位文字。<para>English: Gets or sets the Placeholder value.</para></summary>

        public string Placeholder
        {
            get => (string)GetValue(PlaceholderProperty);
            set => SetValue(PlaceholderProperty, value);
        }
        /// <summary>获取或设置 IsDropDownOpen。<para>English: Gets or sets the IsDropDownOpen value.</para></summary>

        public bool IsDropDownOpen
        {
            get => (bool)GetValue(IsDropDownOpenProperty);
            set => SetValue(IsDropDownOpenProperty, value);
        }
        /// <summary>是否多选。<para>English: Gets or sets the Multiple value.</para></summary>

        public bool Multiple
        {
            get => (bool)GetValue(MultipleProperty);
            set => SetValue(MultipleProperty, value);
        }

        /// <summary>显示勾选框（antd treeCheckable，勾选后自动按多选处理）。</summary>
        public bool TreeCheckable
        {
            get => (bool)GetValue(TreeCheckableProperty);
            set => SetValue(TreeCheckableProperty, value);
        }
        /// <summary>获取或设置 ShowCheckedStrategy。<para>English: Gets or sets the ShowCheckedStrategy value.</para></summary>

        public AntTreeSelectStrategy ShowCheckedStrategy
        {
            get => (AntTreeSelectStrategy)GetValue(ShowCheckedStrategyProperty);
            set => SetValue(ShowCheckedStrategyProperty, value);
        }
        /// <summary>是否可搜索。<para>English: Gets or sets the ShowSearch value.</para></summary>

        public bool ShowSearch
        {
            get => (bool)GetValue(ShowSearchProperty);
            set => SetValue(ShowSearchProperty, value);
        }
        /// <summary>获取或设置 SearchText。<para>English: Gets or sets the SearchText value.</para></summary>

        public string SearchText
        {
            get => (string)GetValue(SearchTextProperty);
            set => SetValue(SearchTextProperty, value);
        }
        /// <summary>是否允许清除。<para>English: Gets or sets the AllowClear value.</para></summary>

        public bool AllowClear
        {
            get => (bool)GetValue(AllowClearProperty);
            set => SetValue(AllowClearProperty, value);
        }
        /// <summary>尺寸。<para>English: Gets or sets the Size value.</para></summary>

        public AntSize Size
        {
            get => (AntSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }
        /// <summary>获取或设置 Variant。<para>English: Gets or sets the Variant value.</para></summary>

        public AntPickerVariant Variant
        {
            get => (AntPickerVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }
        /// <summary>状态。<para>English: Gets or sets the Status value.</para></summary>

        public Status Status
        {
            get => (Status)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }
        /// <summary>弹出位置。<para>English: Gets or sets the Placement value.</para></summary>

        public AntTreeSelectPlacement Placement
        {
            get => (AntTreeSelectPlacement)GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }
        /// <summary>获取或设置 ListHeight。<para>English: Gets or sets the ListHeight value.</para></summary>

        public double ListHeight
        {
            get => (double)GetValue(ListHeightProperty);
            set => SetValue(ListHeightProperty, value);
        }
        /// <summary>获取或设置 DefaultExpandAll。<para>English: Gets or sets the DefaultExpandAll value.</para></summary>

        public bool DefaultExpandAll
        {
            get => (bool)GetValue(DefaultExpandAllProperty);
            set => SetValue(DefaultExpandAllProperty, value);
        }

        /// <summary>最多可勾选多少项，0 表示不限；超出后未选中的行变灰不可勾。</summary>
        public int MaxCount
        {
            get => (int)GetValue(MaxCountProperty);
            set => SetValue(MaxCountProperty, value);
        }

        /// <summary>触发器里最多显示几个 tag，超出显示「+N ...」，0 表示不限。</summary>
        public int MaxTagCount
        {
            get => (int)GetValue(MaxTagCountProperty);
            set => SetValue(MaxTagCountProperty, value);
        }
        /// <summary>获取或设置 NotFoundText。<para>English: Gets or sets the NotFoundText value.</para></summary>

        public string NotFoundText
        {
            get => (string)GetValue(NotFoundTextProperty);
            set => SetValue(NotFoundTextProperty, value);
        }

        /// <summary>显示节点连接线（antd treeLine）。</summary>
        public bool TreeLine
        {
            get => (bool)GetValue(TreeLineProperty);
            set => SetValue(TreeLineProperty, value);
        }

        /// <summary>叶子节点显示文件图标（antd 的 showLeafIcon）。</summary>
        public bool ShowLeafIcon
        {
            get => (bool)GetValue(ShowLeafIconProperty);
            set => SetValue(ShowLeafIconProperty, value);
        }

        /// <summary>节点行样式，等价于 antd 的 classNames / styles 定制：基于 AntTreeSelectNodeStyle 改写即可。</summary>
        public Style? NodeStyle
        {
            get => (Style?)GetValue(NodeStyleProperty);
            set => SetValue(NodeStyleProperty, value);
        }

        /// <summary>勾选结果（按 ShowCheckedStrategy 换算后的 value 列表）。</summary>
        public ObservableCollection<string> CheckedValues { get; }

        /// <summary>勾选结果对应的节点，顺序与 CheckedValues 一致。</summary>
        public IReadOnlyList<AntTreeSelectItem> CheckedItems =>
            CheckedValues.Select(FindNode).Where(x => x != null).Cast<AntTreeSelectItem>().ToList();

        public event EventHandler<AntTreeSelectChangedEventArgs>? SelectionChanged;
        public event EventHandler<string>? SearchChanged;
        public event EventHandler<bool>? OpenChanged;

        /// <summary>展开一个 IsLazy 节点且尚无子项时触发，业务在此补数据后调用 ReloadTree()。</summary>
        public event EventHandler<AntTreeSelectLoadDataEventArgs>? LoadData;

        /// <summary>清空当前选择（等价于点清除按钮）。</summary>
        public void Clear()
        {
            _syncing = true;
            foreach (var node in _allNodes) node.CheckState = false;
            _syncing = false;
            SelectedValue = null;
            SelectedPathText = string.Empty;
            _checkedValues.Clear();
            RefreshCheckBoxes();
            RefreshTrigger();
            RaiseSelectionChanged(AntTreeSelectChangeSource.Clear);
        }

        /// <summary>批量设置勾选值（用于预置），会按策略重算父节点状态。</summary>
        public void SetCheckedValues(IEnumerable<string> values)
        {
            _syncing = true;
            foreach (var node in _allNodes) node.CheckState = false;
            foreach (var value in values)
            {
                var node = FindNode(value);
                if (node == null || !node.IsEnabled) continue;
                foreach (var child in node.DescendantsAndSelf()) child.CheckState = true;
            }
            foreach (var node in _allNodes.Where(x => x.IsLeaf)) UpdateAncestors(node.Parent);
            _syncing = false;
            SyncCheckedValues();
            RefreshCheckBoxes();
            RefreshTrigger();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            if (_tree != null) _tree.SelectedItemChanged -= OnSelectedItemChanged;
            if (_searchBox != null) _searchBox.TextChanged -= OnSearchTextChanged;
            if (_clearButton != null) _clearButton.Click -= OnClearClick;

            _tree = GetTemplateChild("PART_Tree") as TreeView;
            _searchBox = GetTemplateChild("PART_Search") as TextBox;
            _valueText = GetTemplateChild("PART_ValueText") as TextBlock;
            _placeholderText = GetTemplateChild("PART_Placeholder") as TextBlock;
            _tags = GetTemplateChild("PART_Tags") as WrapPanel;
            _emptyText = GetTemplateChild("PART_Empty") as TextBlock;
            _clearButton = GetTemplateChild("PART_Clear") as Button;
            _popup = GetTemplateChild("PART_Popup") as Popup;
            _popupRoot = _popup?.Child as FrameworkElement;
            _root = GetTemplateChild("PART_Root") as Border;

            if (_tree != null) _tree.SelectedItemChanged += OnSelectedItemChanged;
            if (_searchBox != null) _searchBox.TextChanged += OnSearchTextChanged;
            if (_clearButton != null) _clearButton.Click += OnClearClick;
            if (_root != null) _root.MouseLeftButtonDown += OnRootMouseDown;
            if (_popupRoot != null) _popupRoot.SizeChanged += (_, _) => UpdatePopupPlacement();

            ApplyShowSearch();
            RebuildTree();
            ApplySelectedValue();
        }

        /// <summary>点控件任意处（除清除按钮）都切换浮层，和 antd 一致。</summary>
        private void OnRootMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_clearButton != null && IsInside(_clearButton, e.OriginalSource as DependencyObject)) return;
            IsDropDownOpen = !IsDropDownOpen;
            e.Handled = true;
        }

        private static bool IsInside(DependencyObject root, DependencyObject? node)
        {
            while (node != null)
            {
                if (ReferenceEquals(node, root)) return true;
                node = node is Visual or System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(node)
                    : LogicalTreeHelper.GetParent(node);
            }
            return false;
        }

        private Window? _host;

        protected override void OnVisualParentChanged(DependencyObject oldParent)
        {
            base.OnVisualParentChanged(oldParent);
            HookHostWindow();
        }

        private void HookHostWindow()
        {
            var window = Window.GetWindow(this);
            if (ReferenceEquals(window, _host)) return;
            if (_host != null) _host.PreviewMouseDown -= OnHostMouseDown;
            _host = window;
            if (_host != null) _host.PreviewMouseDown += OnHostMouseDown;
        }

        /// <summary>浮层弹出后点窗口别处即收起（Popup 自己的 StaysOpen 在模板嵌套下不总生效）。</summary>
        private void OnHostMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!IsDropDownOpen) return;
            var source = e.OriginalSource as DependencyObject;
            if (source != null && (IsInside(this, source) || (_popupRoot != null && IsInside(_popupRoot, source)))) return;
            IsDropDownOpen = false;
        }


        /// <summary>子节点补完后重建整棵树（异步加载用）。</summary>
        public void ReloadTree() => RebuildTree();

        /// <summary>antd treeLine 的 ├ / └：本行的竖线段 + 指向节点的横向折线，末位子节点只画到中线。</summary>
        private void AttachConnector(TreeViewItem viewItem, AntTreeSelectItem node)
        {
            if (viewItem.Template?.FindName("Connector", viewItem) is not Canvas canvas) return;
            if (canvas.Children.Count > 0) return;

            var color = (Brush)(TryFindResource("AntBorderSecondaryBrush") ?? Brushes.Gainsboro);
            var siblings = node.Parent!.Children.Where(Matches).ToList();
            var isLast = ReferenceEquals(siblings.LastOrDefault(), node);

            // 画布原点在行内边距 4 处；竖线落在父节点展开箭头的中线上（行左边缘往左 5px）
            const double TrunkLeft = -9;

            var trunk = new Border { Width = 1, Background = color };
            Canvas.SetLeft(trunk, TrunkLeft);

            var elbow = new Border { Width = 18, Height = 1, Background = color };
            Canvas.SetLeft(elbow, TrunkLeft);

            canvas.Children.Add(trunk);
            canvas.Children.Add(elbow);
            canvas.Margin = new Thickness(0, -2, 0, 0);

            void Sync()
            {
                // 行高取 Header Border 的实际高度；末项可能被容器撑高，用已测得的标准行高兜底
                if (viewItem.Template?.FindName("Header", viewItem) is not Border header) return;
                var rowHeight = header.ActualHeight;
                if (rowHeight > 0 && rowHeight < 40 && (_nodeRowHeight <= 0 || rowHeight < _nodeRowHeight)) _nodeRowHeight = rowHeight;
                if (_nodeRowHeight > 0) rowHeight = _nodeRowHeight;
                if (rowHeight <= 0) return;

                // 竖线从父节点中线开始：非末位一直画到子树末尾，末位只画到本行中线（└）
                var top = -rowHeight / 2;
                var tall = viewItem.ActualHeight > rowHeight ? viewItem.ActualHeight : rowHeight;
                var height = rowHeight / 2 + (isLast ? rowHeight / 2 : tall);

                canvas.Height = rowHeight;
                trunk.Height = Math.Round(height);
                Canvas.SetTop(trunk, Math.Round(top));
                Canvas.SetTop(elbow, Math.Round(rowHeight / 2));
            }

            canvas.SizeChanged += (_, _) => Sync();
            viewItem.SizeChanged += (_, _) => Sync();
            viewItem.Loaded += (_, _) => Sync();
            Sync();
        }

        private void AppendIcon(Panel header, AntTreeSelectItem node)
        {
            var icon = node.Icon;
            if (icon == null && !(ShowLeafIcon && node.IsLeaf)) return;

            FrameworkElement glyph;
            if (icon is ImageSource source)
            {
                glyph = new Image { Source = source, Width = 14, Height = 14, Stretch = Stretch.Uniform };
            }
            else if (icon is Geometry geometry)
            {
                glyph = new System.Windows.Shapes.Path
                {
                    Data = geometry,
                    Stroke = (Brush)(TryFindResource("AntTextTertiaryBrush") ?? Brushes.Gray),
                    StrokeThickness = 1.2,
                    Width = 14,
                    Height = 14,
                    Stretch = Stretch.Uniform
                };
            }
            else if (icon is string text)
            {
                glyph = new TextBlock { Text = text, FontSize = 12, VerticalAlignment = VerticalAlignment.Center };
            }
            else
            {
                // 默认叶子图标：antd 的文件轮廓
                glyph = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M1,1 L9,1 L13,5 L13,13 L1,13 Z M9,1 L9,5 L13,5"),
                    Stroke = (Brush)(TryFindResource("AntTextTertiaryBrush") ?? Brushes.Gray),
                    StrokeThickness = 1,
                    Width = 14,
                    Height = 14,
                    Stretch = Stretch.Uniform
                };
            }

            glyph.Margin = new Thickness(0, 0, 6, 0);
            glyph.VerticalAlignment = VerticalAlignment.Center;
            header.Children.Add(glyph);
        }

        private void OnOpenChanged(bool open)
        {
            if (open)
            {
                UpdatePopupPlacement();
                if (ShowSearch)
                {
                    _searchBox?.Focus();
                }
            }
            else if (ShowSearch && !string.IsNullOrEmpty(SearchText))
            {
                SearchText = string.Empty;
                if (_searchBox != null) _searchBox.Text = string.Empty;
                RebuildTree();
            }

            RefreshTrigger();
            OpenChanged?.Invoke(this, open);
        }

        private void UpdatePopupPlacement()
        {
            if (_popup == null) return;
            if (_popupRoot != null)
            {
                // 浮层至少和触发器同宽，高度用 ListHeight（antd 的 listHeight）
                _popupRoot.MinWidth = Math.Max(160, ActualWidth);
                _popupRoot.MaxHeight = ListHeight;
            }
            var right = Placement is AntTreeSelectPlacement.BottomRight or AntTreeSelectPlacement.TopRight;
            var top = Placement is AntTreeSelectPlacement.TopLeft or AntTreeSelectPlacement.TopRight;
            _popup.Placement = PlacementMode.Bottom;
            _popup.HorizontalOffset = right && _popupRoot != null ? Math.Max(0, ActualWidth - _popupRoot.ActualWidth) : 0;
            _popup.VerticalOffset = top && _popupRoot != null ? -(_popupRoot.ActualHeight + 4) : 4;
        }

        private void ApplyShowSearch()
        {
            if (_searchBox != null)
            {
                _searchBox.Visibility = ShowSearch ? Visibility.Visible : Visibility.Collapsed;
            }
            RefreshTrigger();
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_syncing) return;
            _syncing = true;
            SearchText = _searchBox?.Text ?? string.Empty;
            _syncing = false;
            if (!IsDropDownOpen) IsDropDownOpen = true;
            RebuildTree();
            SearchChanged?.Invoke(this, SearchText);
        }

        /// <summary>外部改 SearchText（如代码里预置搜索词）时同步到输入框并重建。</summary>
        private void OnSearchTextPropertyChanged()
        {
            if (_syncing) return;
            if (_searchBox != null && _searchBox.Text != (SearchText ?? string.Empty))
            {
                _syncing = true;
                _searchBox.Text = SearchText ?? string.Empty;
                _syncing = false;
            }
            RebuildTree();
            SearchChanged?.Invoke(this, SearchText);
        }

        private void OnClearClick(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            if (TreeCheckable || Multiple) Clear();
            else
            {
                SelectedValue = null;
                SelectedPathText = string.Empty;
                RefreshTrigger();
                RaiseSelectionChanged(AntTreeSelectChangeSource.Clear);
            }

            if (ShowSearch && _searchBox != null) _searchBox.Text = string.Empty;
        }

        private void RebuildTree()
        {
            _allNodes.Clear();
            foreach (var node in AllItems()) _allNodes.Add(node);

            if (_tree == null) return;

            _tree.Items.Clear();
            _nodeOf.Clear();
            _itemOf.Clear();

            // 只把根节点挂到树上，子节点由 BuildNode 递归生成
            foreach (var node in Roots())
            {
                if (Matches(node) || HasMatchedChild(node)) _tree.Items.Add(BuildNode(node));
            }

            UpdateEmptyState();
            RefreshTrigger();
            RefreshCheckBoxes();
        }

        private IEnumerable<AntTreeSelectItem> AllItems()
        {
            if (ItemsSource is not IEnumerable items) yield break;
            foreach (var entry in items)
            {
                if (entry is not AntTreeSelectItem node) continue;
                foreach (var child in node.DescendantsAndSelf()) yield return child;
            }
        }

        private IEnumerable<AntTreeSelectItem> Roots()
        {
            if (ItemsSource is not IEnumerable items) yield break;
            foreach (var entry in items)
            {
                if (entry is AntTreeSelectItem node) yield return node;
            }
        }

        /// <summary>搜索时保留命中的节点及其祖先链，其它节点隐藏。</summary>
        private bool Matches(AntTreeSelectItem node)
        {
            if (string.IsNullOrEmpty(SearchText)) return true;
            for (var current = node; current != null; current = current.Parent)
            {
                if (current.Text.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        private bool HasMatchedChild(AntTreeSelectItem node)
        {
            if (string.IsNullOrEmpty(SearchText)) return false;
            return node.Children.Any(child => child.Text.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                              || HasMatchedChild(child));
        }

        private TreeViewItem BuildNode(AntTreeSelectItem node)
        {
            var header = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            CheckBox? box = null;
            if (TreeCheckable)
            {
                box = new CheckBox
                {
                    IsThreeState = true,
                    IsChecked = node.CheckState,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 6, 0),
                    Focusable = false
                };
                box.Click += (s, e) =>
                {
                    e.Handled = true;
                    if (box.IsChecked == null) box.IsChecked = true;
                    SetChecked(node, box.IsChecked == true);
                };
                node.PropertyChanged += (_, args) =>
                {
                    if (args.PropertyName == nameof(AntTreeSelectItem.CheckState)) box.IsChecked = node.CheckState;
                };
                header.Children.Add(box);
            }

            AppendIcon(header, node);

            header.Children.Add(new TextBlock
            {
                Text = node.Text,
                VerticalAlignment = VerticalAlignment.Center
            });

            var viewItem = new TreeViewItem
            {
                Header = header,
                IsEnabled = node.IsEnabled,
                Focusable = false,
                Style = NodeStyle ?? TryFindResource("AntTreeSelectNodeStyle") as Style
            };

            if (TreeLine && node.Parent != null)
            {
                var connected = viewItem;
                viewItem.Loaded += (_, _) => AttachConnector(connected, node);
            }

            foreach (var child in node.Children)
            {
                if (!Matches(child)) continue;
                viewItem.Items.Add(BuildNode(child));
            }

            if (node.IsLazy && node.Children.Count == 0)
            {
                viewItem.Items.Add(new TreeViewItem
                {
                    Header = new TextBlock
                    {
                        Text = "加载中…",
                        FontSize = 12,
                        Foreground = (Brush)(TryFindResource("AntTextTertiaryBrush") ?? Brushes.Gray)
                    },
                    IsEnabled = false,
                    Focusable = false
                });
            }

            viewItem.Expanded += (_, _) =>
            {
                if (!node.IsLazy || node.Children.Count > 0) return;
                if (!_loadRequested.Add(node)) return;
                // 业务可能同步补数据并 ReloadTree，推到下一拍避免在构树过程中重建
                Dispatcher.BeginInvoke(new Action(() => LoadData?.Invoke(this, new AntTreeSelectLoadDataEventArgs(node))),
                    System.Windows.Threading.DispatcherPriority.Background);
            };

            viewItem.IsExpanded = DefaultExpandAll || node.IsExpanded
                                  || (!string.IsNullOrEmpty(SearchText) && HasMatchedChild(node));

            _nodeOf[viewItem] = node;
            _itemOf[node] = viewItem;

            if (TreeCheckable)
            {
                // 用冒泡事件（handledEventsToo）而不是 Preview：Preview 会从祖先往下隧道，
                // 点孙节点时先命中父节点，父节点把事件标记已处理，子节点就永远收不到点击。
                viewItem.AddHandler(UIElement.MouseLeftButtonDownEvent, new MouseButtonEventHandler((_, e) =>
                {
                    if (!IsEventSourceOfItem(e.OriginalSource, viewItem)) return;
                    if (!node.IsEnabled) return;
                    SetChecked(node, node.CheckState != true);
                    e.Handled = true;
                }), true);
            }
            else
            {
                // TreeViewItem 自带的选择依赖键盘焦点，节点不可聚焦时不生效，这里自己处理行点击
                viewItem.AddHandler(UIElement.MouseLeftButtonDownEvent, new MouseButtonEventHandler((_, e) =>
                {
                    if (!IsEventSourceOfItem(e.OriginalSource, viewItem)) return;
                    if (!node.IsEnabled) return;
                    SelectNode(node, viewItem);
                    e.Handled = true;
                }), true);
            }

            return viewItem;
        }

        /// <summary>点击是否落在本行自身（含 header 内的复选框、图标、文字），而不是更深一层的子行。</summary>
        private static bool IsEventSourceOfItem(object? source, TreeViewItem item)
        {
            var current = source as DependencyObject;
            while (current != null)
            {
                if (current is TreeViewItem owner) return ReferenceEquals(owner, item);
                current = current is Visual or System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }
            return false;
        }

        /// <summary>单选：回填 value / 路径，收起浮层并抛事件。</summary>
        private void SelectNode(AntTreeSelectItem node, TreeViewItem viewItem)
        {
            // 设置 IsSelected 会同步触发 TreeView.SelectedItemChanged，这里挡住回环
            if (_selecting) return;
            if (ReferenceEquals(_selectedViewItem, viewItem) && SelectedValue == node.Value) return;

            _selecting = true;
            try
            {
                if (_selectedViewItem != null && !ReferenceEquals(_selectedViewItem, viewItem))
                {
                    _selectedViewItem.IsSelected = false;
                }

                _selectedViewItem = viewItem;
                viewItem.IsSelected = true;

                SelectedValue = node.Value;
                SelectedPathText = node.PathText;
                IsDropDownOpen = false;
                RefreshTrigger();
            }
            finally
            {
                _selecting = false;
            }

            RaiseSelectionChanged(AntTreeSelectChangeSource.Select);
        }

        /// <summary>勾选/取消，父子级联，并把结果同步回 CheckedValues。</summary>
        private void SetChecked(AntTreeSelectItem node, bool value)
        {
            if (MaxCount > 0 && value && CountSelected() >= MaxCount) return;

            _syncing = true;
            foreach (var child in node.DescendantsAndSelf())
            {
                if (child.IsEnabled) child.CheckState = value;
            }
            UpdateAncestors(node.Parent);
            _syncing = false;

            SyncCheckedValues();
            RefreshCheckBoxes();
            RefreshTrigger();
            RaiseSelectionChanged(value ? AntTreeSelectChangeSource.Select : AntTreeSelectChangeSource.Deselect);
        }

        private static void UpdateAncestors(AntTreeSelectItem? node)
        {
            if (node == null) return;
            var selectable = node.Children.Where(x => x.IsEnabled).ToList();
            if (selectable.Count == 0)
            {
                node.CheckState = false;
            }
            else if (selectable.All(x => x.CheckState == true))
            {
                node.CheckState = true;
            }
            else if (selectable.All(x => x.CheckState == false))
            {
                node.CheckState = false;
            }
            else
            {
                node.CheckState = null;
            }
            UpdateAncestors(node.Parent);
        }

        private int CountSelected() => _allNodes.Count(x => x.CheckState == true && x.IsLeaf);

        private void SyncCheckedValues()
        {
            var strategy = ShowCheckedStrategy;
            IEnumerable<AntTreeSelectItem> picked = strategy switch
            {
                AntTreeSelectStrategy.ShowParent => _allNodes.Where(x => x.CheckState == true && x.Parent?.CheckState != true),
                AntTreeSelectStrategy.ShowAll => _allNodes.Where(x => x.CheckState == true),
                _ => _allNodes.Where(x => x.IsLeaf && x.CheckState == true)
            };

            var values = picked.Select(x => x.Value).ToList();
            _syncing = true;
            _checkedValues.Clear();
            foreach (var value in values) _checkedValues.Add(value);
            _syncing = false;
        }

        private void OnCheckedValuesChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (_syncing || _fromTagRemove) return;
            SetCheckedValues(_checkedValues.ToList());
        }

        private void RefreshCheckBoxes()
        {
            if (!TreeCheckable) return;
            var selected = CountSelected();
            foreach (var pair in _itemOf)
            {
                var node = pair.Key;
                if (pair.Value.Header is not StackPanel panel) continue;
                foreach (var child in panel.Children)
                {
                    if (child is not CheckBox box) continue;
                    box.IsEnabled = node.IsEnabled && (node.CheckState == true || MaxCount <= 0 || selected < MaxCount);
                    box.IsChecked = node.CheckState;
                }
            }
        }

        private void UpdateEmptyState()
        {
            if (_emptyText == null) return;
            _emptyText.Visibility = _tree != null && _tree.Items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            if (_emptyText.Visibility == Visibility.Visible) _emptyText.Text = NotFoundText;
        }

        private void ApplySelectedValue()
        {
            if (_tree == null || TreeCheckable || Multiple) return;
            if (string.IsNullOrEmpty(SelectedValue))
            {
                ApplySelection(null);
                return;
            }

            var node = FindNode(SelectedValue);
            ApplySelection(node);
        }

        private void ApplySelection(AntTreeSelectItem? node)
        {
            if (_selectedViewItem != null) _selectedViewItem.IsSelected = false;
            _selectedViewItem = null;

            if (node == null)
            {
                SelectedPathText = string.Empty;
                RefreshTrigger();
                return;
            }

            if (_itemOf.TryGetValue(node, out var viewItem))
            {
                viewItem.IsSelected = true;
                _selectedViewItem = viewItem;
                for (var parent = viewItem.Parent as TreeViewItem; parent != null; parent = parent.Parent as TreeViewItem)
                {
                    parent.IsExpanded = true;
                }
            }
            SelectedPathText = node.PathText;
            RefreshTrigger();
        }

        private AntTreeSelectItem? FindNode(string? value)
        {
            if (string.IsNullOrEmpty(value)) return null;
            return _allNodes.FirstOrDefault(x => x.Value == value);
        }

        private void OnSelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (TreeCheckable || Multiple) return;
            if (e.NewValue is not TreeViewItem viewItem || !_nodeOf.TryGetValue(viewItem, out var node)) return;
            if (!node.IsEnabled) return;
            SelectNode(node, viewItem);
        }

        /// <summary>刷新触发器里的文本 / tag / 清除按钮。</summary>
        private void RefreshTrigger()
        {
            var hasValue = (TreeCheckable || Multiple) ? CheckedValues.Count > 0 : !string.IsNullOrEmpty(SelectedPathText);
            var showContent = !(ShowSearch && IsDropDownOpen);

            if (_valueText != null)
            {
                _valueText.Text = SelectedPathText;
                _valueText.Visibility = !TreeCheckable && !Multiple && hasValue && showContent
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }

            if (_placeholderText != null)
            {
                _placeholderText.Visibility = hasValue || !showContent ? Visibility.Collapsed : Visibility.Visible;
            }

            RefreshTags(showContent);

            if (_clearButton != null)
            {
                _clearButton.Visibility = AllowClear && hasValue ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void RefreshTags(bool show)
        {
            if (_tags == null) return;
            _tags.Children.Clear();

            if (!(TreeCheckable || Multiple) || !show || CheckedValues.Count == 0)
            {
                _tags.Visibility = Visibility.Collapsed;
                return;
            }

            _tags.Visibility = Visibility.Visible;
            var items = CheckedItems;
            var limit = MaxTagCount > 0 ? Math.Min(MaxTagCount, items.Count) : items.Count;
            for (var i = 0; i < limit; i++)
            {
                _tags.Children.Add(CreateTag(items[i]));
            }
            if (items.Count > limit)
            {
                _tags.Children.Add(CreateTagText($"+ {items.Count - limit} ..."));
            }
        }

        private FrameworkElement CreateTag(AntTreeSelectItem node)
        {
            var panel = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            panel.Children.Add(new TextBlock
            {
                Text = node.Text,
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = (Brush)FindResource("AntTextBrush")
            });

            var close = new TextBlock
            {
                Text = "✕",
                FontSize = 9,
                Margin = new Thickness(4, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = (Brush)FindResource("AntTextTertiaryBrush"),
                Cursor = Cursors.Hand
            };
            close.MouseLeftButtonDown += (_, e) =>
            {
                e.Handled = true;
                _fromTagRemove = true;
                SetChecked(node, false);
                _fromTagRemove = false;
            };
            panel.Children.Add(close);

            return new Border
            {
                Background = (Brush)FindResource("AntFillQuaternaryBrush"),
                BorderThickness = new Thickness(0),
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(6, 1, 6, 2),
                Margin = new Thickness(0, 0, 4, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Child = panel
            };
        }

        private FrameworkElement CreateTagText(string text)
        {
            return new Border
            {
                Background = Brushes.Transparent,
                Padding = new Thickness(2, 1, 4, 2),
                Margin = new Thickness(0, 0, 4, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock
                {
                    Text = text,
                    FontSize = 12,
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = (Brush)FindResource("AntTextSecondaryBrush")
                }
            };
        }

        private void RaiseSelectionChanged(AntTreeSelectChangeSource source)
        {
            IReadOnlyList<string> values;
            IReadOnlyList<AntTreeSelectItem> items;
            if (TreeCheckable || Multiple)
            {
                values = CheckedValues.ToList();
                items = CheckedItems;
            }
            else
            {
                var node = FindNode(SelectedValue);
                values = string.IsNullOrEmpty(SelectedValue) ? Array.Empty<string>() : new[] { SelectedValue! };
                items = node == null ? Array.Empty<AntTreeSelectItem>() : new[] { node };
            }

            SelectionChanged?.Invoke(this, new AntTreeSelectChangedEventArgs(values, items, source));
        }
    }
}
