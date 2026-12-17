using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace AntDesign.Wpf
{
    /// <summary>Transfer 中的可选条目。<para>English: WPF implementation of the antd Transfer Item component.</para></summary>
    public class AntTransferItem : INotifyPropertyChanged
    {
        private bool _isChecked;
        private bool _disabled;
        private string _title;
        private string _description;

        public AntTransferItem(object key, string title, string description = "")
        {
            Key = key;
            _title = title;
            _description = description;
        }
        /// <summary>获取或设置 Key。<para>English: Gets or sets the Key value.</para></summary>

        public object Key { get; }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>

        public string Title
        {
            get => _title;
            set
            {
                if (_title == value) return;
                _title = value;
                Raise(nameof(Title));
            }
        }
        /// <summary>描述文字。<para>English: Gets or sets the Description value.</para></summary>

        public string Description
        {
            get => _description;
            set
            {
                if (_description == value) return;
                _description = value;
                Raise(nameof(Description));
            }
        }
        /// <summary>是否选中。<para>English: Gets or sets the IsChecked value.</para></summary>

        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked == value) return;
                _isChecked = value;
                Raise(nameof(IsChecked));
            }
        }
        /// <summary>获取或设置 Disabled。<para>English: Gets or sets the Disabled value.</para></summary>

        public bool Disabled
        {
            get => _disabled;
            set
            {
                if (_disabled == value) return;
                _disabled = value;
                Raise(nameof(Disabled));
                Raise(nameof(IsEnabled));
            }
        }

        /// <summary>供模板绑定：条目可用（未禁用）。</summary>
        public bool IsEnabled => !_disabled;

        public event PropertyChangedEventHandler? PropertyChanged;

        private void Raise(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    /// <summary>穿梭方向：left 表示退回左栏，right 表示移入右栏。</summary>
    public enum AntTransferDirection
    {
        Left,
        Right
    }

    /// <summary>穿梭框的校验状态。</summary>
    public enum AntTransferStatus
    {
        Default,
        Error,
        Warning
    }

    /// <summary>穿梭完成后的回调参数。<para>English: WPF implementation of the antd Transfer Changed Event Args component.</para></summary>
    public class AntTransferChangedEventArgs : EventArgs
    {
        public AntTransferChangedEventArgs(IReadOnlyList<object> targetKeys, AntTransferDirection direction, IReadOnlyList<object> moveKeys)
        {
            TargetKeys = targetKeys;
            Direction = direction;
            MoveKeys = moveKeys;
        }
        /// <summary>获取或设置 TargetKeys。<para>English: Gets or sets the TargetKeys value.</para></summary>

        public IReadOnlyList<object> TargetKeys { get; }
        /// <summary>方向。<para>English: Gets or sets the Direction value.</para></summary>
        public AntTransferDirection Direction { get; }
        /// <summary>获取或设置 MoveKeys。<para>English: Gets or sets the MoveKeys value.</para></summary>
        public IReadOnlyList<object> MoveKeys { get; }
    }

    /// <summary>勾选变化回调参数：两侧各自的选中 key。<para>English: WPF implementation of the antd Transfer Selection Changed Event Args component.</para></summary>
    public class AntTransferSelectionChangedEventArgs : EventArgs
    {
        public AntTransferSelectionChangedEventArgs(IReadOnlyList<object> sourceSelectedKeys, IReadOnlyList<object> targetSelectedKeys)
        {
            SourceSelectedKeys = sourceSelectedKeys;
            TargetSelectedKeys = targetSelectedKeys;
        }
        /// <summary>获取或设置 SourceSelectedKeys。<para>English: Gets or sets the SourceSelectedKeys value.</para></summary>

        public IReadOnlyList<object> SourceSelectedKeys { get; }
        /// <summary>获取或设置 TargetSelectedKeys。<para>English: Gets or sets the TargetSelectedKeys value.</para></summary>
        public IReadOnlyList<object> TargetSelectedKeys { get; }
    }

    /// <summary>搜索框内容变化回调参数。<para>English: WPF implementation of the antd Transfer Search Event Args component.</para></summary>
    public class AntTransferSearchEventArgs : EventArgs
    {
        public AntTransferSearchEventArgs(AntTransferDirection direction, string value)
        {
            Direction = direction;
            Value = value;
        }
        /// <summary>方向。<para>English: Gets or sets the Direction value.</para></summary>

        public AntTransferDirection Direction { get; }
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>
        public string Value { get; }
    }

    /// <summary>某一栏列表滚动回调参数。<para>English: WPF implementation of the antd Transfer Scroll Event Args component.</para></summary>
    public class AntTransferScrollEventArgs : EventArgs
    {
        public AntTransferScrollEventArgs(AntTransferDirection direction, double verticalOffset)
        {
            Direction = direction;
            VerticalOffset = verticalOffset;
        }
        /// <summary>方向。<para>English: Gets or sets the Direction value.</para></summary>

        public AntTransferDirection Direction { get; }
        /// <summary>获取或设置 VerticalOffset。<para>English: Gets or sets the VerticalOffset value.</para></summary>
        public double VerticalOffset { get; }
    }

    /// <summary>两侧底部自定义内容的绑定上下文（对应 antd 的 footer 渲染参数）。<para>English: WPF implementation of the antd Transfer Footer Context component.</para></summary>
    public class AntTransferFooterContext
    {
        public AntTransferFooterContext(AntTransferDirection direction, AntTransfer transfer, IReadOnlyList<AntTransferItem> items, IReadOnlyList<object> selectedKeys)
        {
            Direction = direction;
            Transfer = transfer;
            Items = items;
            SelectedKeys = selectedKeys;
        }
        /// <summary>方向。<para>English: Gets or sets the Direction value.</para></summary>

        public AntTransferDirection Direction { get; }
        /// <summary>获取或设置 Transfer。<para>English: Gets or sets the Transfer value.</para></summary>
        public AntTransfer Transfer { get; }
        /// <summary>数据项集合。<para>English: Gets or sets the Items value.</para></summary>
        public IReadOnlyList<AntTransferItem> Items { get; }
        /// <summary>获取或设置 SelectedKeys。<para>English: Gets or sets the SelectedKeys value.</para></summary>
        public IReadOnlyList<object> SelectedKeys { get; }

        /// <summary>是否左栏，模板里做 DataTrigger 用。</summary>
        public bool IsLeft => Direction == AntTransferDirection.Left;
    }

    /// <summary>antd Transfer：左右双列表穿梭，勾选后批量移动。<para>English: WPF implementation of the antd Transfer component.</para></summary>
    public class AntTransfer : Control
    {
        private readonly List<AntTransferItem> _all = new();
        private readonly ObservableCollection<AntTransferItem> _sourceView = new();
        private readonly ObservableCollection<AntTransferItem> _targetView = new();

        private ListBox? _sourceList;
        private ListBox? _targetList;
        private TextBlock? _sourceHeader;
        private TextBlock? _targetHeader;
        private TextBlock? _sourceCount;
        private TextBlock? _targetCount;
        private CheckBox? _sourceSelectAll;
        private CheckBox? _targetSelectAll;
        private Border? _sourceCard;
        private Border? _targetCard;
        private FrameworkElement? _sourceSearchHost;
        private FrameworkElement? _targetSearchHost;
        private TextBox? _sourceSearch;
        private TextBox? _targetSearch;
        private FrameworkElement? _sourcePager;
        private FrameworkElement? _targetPager;
        private Button? _sourcePrev;
        private Button? _sourceNext;
        private Button? _targetPrev;
        private Button? _targetNext;
        private TextBlock? _sourcePageText;
        private TextBlock? _targetPageText;
        private TextBlock? _sourceEmpty;
        private TextBlock? _targetEmpty;
        private Button? _toTarget;
        private Button? _toSource;
        private TextBlock? _toTargetText;
        private TextBlock? _toSourceText;
        private AntIcon? _toTargetIcon;
        private AntIcon? _toSourceIcon;
        private ContentControl? _sourceFooter;
        private ContentControl? _targetFooter;

        private int _sourcePageIndex;
        private int _targetPageIndex;
        private bool _syncing;

        public AntTransfer()
        {
            TargetKeys.CollectionChanged += (_, _) =>
            {
                if (_syncing) return;
                Rebuild();
            };
        }

        static AntTransfer()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(AntTransfer),
                new FrameworkPropertyMetadata(typeof(AntTransfer)));
        }

        public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
            nameof(ItemsSource), typeof(IEnumerable), typeof(AntTransfer),
            new PropertyMetadata(null, (d, _) => ((AntTransfer)d).Rebuild()));

        public static readonly DependencyProperty SourceTitleProperty = DependencyProperty.Register(
            nameof(SourceTitle), typeof(string), typeof(AntTransfer),
            new PropertyMetadata("源列表", (d, _) => ((AntTransfer)d).RefreshViews()));

        public static readonly DependencyProperty TargetTitleProperty = DependencyProperty.Register(
            nameof(TargetTitle), typeof(string), typeof(AntTransfer),
            new PropertyMetadata("目标列表", (d, _) => ((AntTransfer)d).RefreshViews()));

        public static readonly DependencyProperty ShowSearchProperty = DependencyProperty.Register(
            nameof(ShowSearch), typeof(bool), typeof(AntTransfer),
            new PropertyMetadata(false, (d, _) => ((AntTransfer)d).RefreshViews()));

        public static readonly DependencyProperty SearchPlaceholderProperty = DependencyProperty.Register(
            nameof(SearchPlaceholder), typeof(string), typeof(AntTransfer),
            new PropertyMetadata("请输入搜索内容"));

        public static readonly DependencyProperty ShowSelectAllProperty = DependencyProperty.Register(
            nameof(ShowSelectAll), typeof(bool), typeof(AntTransfer),
            new PropertyMetadata(true, (d, _) => ((AntTransfer)d).RefreshViews()));

        public static readonly DependencyProperty OneWayProperty = DependencyProperty.Register(
            nameof(OneWay), typeof(bool), typeof(AntTransfer),
            new PropertyMetadata(false));

        public static readonly DependencyProperty StatusProperty = DependencyProperty.Register(
            nameof(Status), typeof(AntTransferStatus), typeof(AntTransfer),
            new PropertyMetadata(AntTransferStatus.Default));

        public static readonly DependencyProperty ItemUnitProperty = DependencyProperty.Register(
            nameof(ItemUnit), typeof(string), typeof(AntTransfer),
            new PropertyMetadata("项", (d, _) => ((AntTransfer)d).RefreshViews()));

        public static readonly DependencyProperty ItemsUnitProperty = DependencyProperty.Register(
            nameof(ItemsUnit), typeof(string), typeof(AntTransfer),
            new PropertyMetadata("项", (d, _) => ((AntTransfer)d).RefreshViews()));

        public static readonly DependencyProperty ListWidthProperty = DependencyProperty.Register(
            nameof(ListWidth), typeof(double), typeof(AntTransfer),
            new PropertyMetadata(180d));

        public static readonly DependencyProperty ListHeightProperty = DependencyProperty.Register(
            nameof(ListHeight), typeof(double), typeof(AntTransfer),
            new PropertyMetadata(200d));

        public static readonly DependencyProperty PaginationProperty = DependencyProperty.Register(
            nameof(Pagination), typeof(bool), typeof(AntTransfer),
            new PropertyMetadata(false, (d, _) => ((AntTransfer)d).RefreshViews()));

        public static readonly DependencyProperty PageSizeProperty = DependencyProperty.Register(
            nameof(PageSize), typeof(int), typeof(AntTransfer),
            new PropertyMetadata(10, (d, _) => ((AntTransfer)d).RefreshViews()));

        public static readonly DependencyProperty ToTargetTextProperty = DependencyProperty.Register(
            nameof(ToTargetText), typeof(string), typeof(AntTransfer),
            new PropertyMetadata(string.Empty, (d, _) => ((AntTransfer)d).UpdateActionTexts()));

        public static readonly DependencyProperty ToSourceTextProperty = DependencyProperty.Register(
            nameof(ToSourceText), typeof(string), typeof(AntTransfer),
            new PropertyMetadata(string.Empty, (d, _) => ((AntTransfer)d).UpdateActionTexts()));

        public static readonly DependencyProperty ItemTemplateProperty = DependencyProperty.Register(
            nameof(ItemTemplate), typeof(DataTemplate), typeof(AntTransfer),
            new PropertyMetadata(null, (d, _) => ((AntTransfer)d).ApplyItemTemplate()));

        public static readonly DependencyProperty EmptyTextProperty = DependencyProperty.Register(
            nameof(EmptyText), typeof(string), typeof(AntTransfer),
            new PropertyMetadata("暂无数据", (d, _) => ((AntTransfer)d).RefreshViews()));

        public static readonly DependencyProperty DefaultSearchTextProperty = DependencyProperty.Register(
            nameof(DefaultSearchText), typeof(string), typeof(AntTransfer),
            new PropertyMetadata(string.Empty, (d, _) => ((AntTransfer)d).ApplyDefaultSearchText()));

        public static readonly DependencyProperty FooterTemplateProperty = DependencyProperty.Register(
            nameof(FooterTemplate), typeof(DataTemplate), typeof(AntTransfer),
            new PropertyMetadata(null, (d, _) => ((AntTransfer)d).RefreshFooters()));
        /// <summary>数据源。<para>English: Gets or sets the ItemsSource value.</para></summary>

        public IEnumerable? ItemsSource
        {
            get => (IEnumerable?)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }

        /// <summary>右栏（target）的 key 集合；改它会重新分栏。</summary>
        public ObservableCollection<object> TargetKeys { get; } = new();

        /// <summary>当前勾选的所有 key（两栏合并）。</summary>
        public ObservableCollection<object> SelectedKeys { get; } = new();
        /// <summary>获取或设置 SourceTitle。<para>English: Gets or sets the SourceTitle value.</para></summary>

        public string SourceTitle
        {
            get => (string)GetValue(SourceTitleProperty);
            set => SetValue(SourceTitleProperty, value);
        }
        /// <summary>获取或设置 TargetTitle。<para>English: Gets or sets the TargetTitle value.</para></summary>

        public string TargetTitle
        {
            get => (string)GetValue(TargetTitleProperty);
            set => SetValue(TargetTitleProperty, value);
        }
        /// <summary>是否可搜索。<para>English: Gets or sets the ShowSearch value.</para></summary>

        public bool ShowSearch
        {
            get => (bool)GetValue(ShowSearchProperty);
            set => SetValue(ShowSearchProperty, value);
        }
        /// <summary>获取或设置 SearchPlaceholder。<para>English: Gets or sets the SearchPlaceholder value.</para></summary>

        public string SearchPlaceholder
        {
            get => (string)GetValue(SearchPlaceholderProperty);
            set => SetValue(SearchPlaceholderProperty, value);
        }
        /// <summary>获取或设置 ShowSelectAll。<para>English: Gets or sets the ShowSelectAll value.</para></summary>

        public bool ShowSelectAll
        {
            get => (bool)GetValue(ShowSelectAllProperty);
            set => SetValue(ShowSelectAllProperty, value);
        }
        /// <summary>获取或设置 OneWay。<para>English: Gets or sets the OneWay value.</para></summary>

        public bool OneWay
        {
            get => (bool)GetValue(OneWayProperty);
            set => SetValue(OneWayProperty, value);
        }
        /// <summary>状态。<para>English: Gets or sets the Status value.</para></summary>

        public AntTransferStatus Status
        {
            get => (AntTransferStatus)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }
        /// <summary>获取或设置 ItemUnit。<para>English: Gets or sets the ItemUnit value.</para></summary>

        public string ItemUnit
        {
            get => (string)GetValue(ItemUnitProperty);
            set => SetValue(ItemUnitProperty, value);
        }
        /// <summary>获取或设置 ItemsUnit。<para>English: Gets or sets the ItemsUnit value.</para></summary>

        public string ItemsUnit
        {
            get => (string)GetValue(ItemsUnitProperty);
            set => SetValue(ItemsUnitProperty, value);
        }
        /// <summary>获取或设置 ListWidth。<para>English: Gets or sets the ListWidth value.</para></summary>

        public double ListWidth
        {
            get => (double)GetValue(ListWidthProperty);
            set => SetValue(ListWidthProperty, value);
        }
        /// <summary>获取或设置 ListHeight。<para>English: Gets or sets the ListHeight value.</para></summary>

        public double ListHeight
        {
            get => (double)GetValue(ListHeightProperty);
            set => SetValue(ListHeightProperty, value);
        }
        /// <summary>获取或设置 Pagination。<para>English: Gets or sets the Pagination value.</para></summary>

        public bool Pagination
        {
            get => (bool)GetValue(PaginationProperty);
            set => SetValue(PaginationProperty, value);
        }
        /// <summary>每页条数。<para>English: Gets or sets the PageSize value.</para></summary>

        public int PageSize
        {
            get => (int)GetValue(PageSizeProperty);
            set => SetValue(PageSizeProperty, value);
        }
        /// <summary>获取或设置 ToTargetText。<para>English: Gets or sets the ToTargetText value.</para></summary>

        public string ToTargetText
        {
            get => (string)GetValue(ToTargetTextProperty);
            set => SetValue(ToTargetTextProperty, value);
        }
        /// <summary>获取或设置 ToSourceText。<para>English: Gets or sets the ToSourceText value.</para></summary>

        public string ToSourceText
        {
            get => (string)GetValue(ToSourceTextProperty);
            set => SetValue(ToSourceTextProperty, value);
        }
        /// <summary>获取或设置 ItemTemplate。<para>English: Gets or sets the ItemTemplate value.</para></summary>

        public DataTemplate? ItemTemplate
        {
            get => (DataTemplate?)GetValue(ItemTemplateProperty);
            set => SetValue(ItemTemplateProperty, value);
        }
        /// <summary>获取或设置 EmptyText。<para>English: Gets or sets the EmptyText value.</para></summary>

        public string EmptyText
        {
            get => (string)GetValue(EmptyTextProperty);
            set => SetValue(EmptyTextProperty, value);
        }

        /// <summary>搜索框的初始内容（antd showSearch.defaultValue）。</summary>
        public string DefaultSearchText
        {
            get => (string)GetValue(DefaultSearchTextProperty);
            set => SetValue(DefaultSearchTextProperty, value);
        }

        /// <summary>两侧底部自定义内容模板，DataContext 为 <see cref="AntTransferFooterContext"/>。</summary>
        public DataTemplate? FooterTemplate
        {
            get => (DataTemplate?)GetValue(FooterTemplateProperty);
            set => SetValue(FooterTemplateProperty, value);
        }

        /// <summary>自定义过滤函数：(条目, 搜索词) => 是否命中。为空时按标题包含匹配。</summary>
        public Func<AntTransferItem, string, bool>? FilterOption { get; set; }

        /// <summary>穿梭完成回调，direction 与 antd 一致：右移 Right、左退 Left。</summary>
        public event EventHandler<AntTransferChangedEventArgs>? TransferChanged;

        /// <summary>勾选变化回调（无参版本）。</summary>
        public event EventHandler? SelectionChanged;

        /// <summary>勾选变化回调，带两侧各自的选中 key（对应 antd onSelectChange）。</summary>
        public event EventHandler<AntTransferSelectionChangedEventArgs>? SelectChanged;

        /// <summary>搜索框内容变化回调（对应 antd onSearch）。</summary>
        public event EventHandler<AntTransferSearchEventArgs>? SearchChanged;

        /// <summary>某一栏滚动回调（对应 antd onScroll）。</summary>
        public event EventHandler<AntTransferScrollEventArgs>? ScrollChanged;

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_sourceList != null) _sourceList.ItemsSource = null;
            if (_targetList != null) _targetList.ItemsSource = null;

            _sourceList = GetTemplateChild("PART_SourceList") as ListBox;
            _targetList = GetTemplateChild("PART_TargetList") as ListBox;
            _sourceHeader = GetTemplateChild("PART_SourceHeader") as TextBlock;
            _targetHeader = GetTemplateChild("PART_TargetHeader") as TextBlock;
            _sourceCount = GetTemplateChild("PART_SourceCount") as TextBlock;
            _targetCount = GetTemplateChild("PART_TargetCount") as TextBlock;
            _sourceSelectAll = GetTemplateChild("PART_SourceSelectAll") as CheckBox;
            _targetSelectAll = GetTemplateChild("PART_TargetSelectAll") as CheckBox;
            _sourceCard = GetTemplateChild("PART_SourceCard") as Border;
            _targetCard = GetTemplateChild("PART_TargetCard") as Border;
            _sourceSearchHost = GetTemplateChild("PART_SourceSearchHost") as FrameworkElement;
            _targetSearchHost = GetTemplateChild("PART_TargetSearchHost") as FrameworkElement;
            _sourceSearch = GetTemplateChild("PART_SourceSearch") as TextBox;
            _targetSearch = GetTemplateChild("PART_TargetSearch") as TextBox;
            _sourcePager = GetTemplateChild("PART_SourcePager") as FrameworkElement;
            _targetPager = GetTemplateChild("PART_TargetPager") as FrameworkElement;
            _sourcePrev = GetTemplateChild("PART_SourcePrev") as Button;
            _sourceNext = GetTemplateChild("PART_SourceNext") as Button;
            _targetPrev = GetTemplateChild("PART_TargetPrev") as Button;
            _targetNext = GetTemplateChild("PART_TargetNext") as Button;
            _sourcePageText = GetTemplateChild("PART_SourcePageText") as TextBlock;
            _targetPageText = GetTemplateChild("PART_TargetPageText") as TextBlock;
            _sourceEmpty = GetTemplateChild("PART_SourceEmpty") as TextBlock;
            _targetEmpty = GetTemplateChild("PART_TargetEmpty") as TextBlock;
            _toTarget = GetTemplateChild("PART_ToTarget") as Button;
            _toSource = GetTemplateChild("PART_ToSource") as Button;
            _toTargetText = GetTemplateChild("PART_ToTargetText") as TextBlock;
            _toSourceText = GetTemplateChild("PART_ToSourceText") as TextBlock;
            _toTargetIcon = GetTemplateChild("PART_ToTargetIcon") as AntIcon;
            _toSourceIcon = GetTemplateChild("PART_ToSourceIcon") as AntIcon;
            _sourceFooter = GetTemplateChild("PART_SourceFooter") as ContentControl;
            _targetFooter = GetTemplateChild("PART_TargetFooter") as ContentControl;

            if (_sourceList != null)
            {
                _sourceList.ItemsSource = _sourceView;
                _sourceList.PreviewMouseLeftButtonUp += (_, e) => ToggleFromRowClick(e, _sourceView);
            }

            if (_targetList != null)
            {
                _targetList.ItemsSource = _targetView;
                _targetList.PreviewMouseLeftButtonUp += (_, e) => ToggleFromRowClick(e, _targetView);
            }

            if (_sourceSelectAll != null)
            {
                _sourceSelectAll.IsThreeState = true;
                _sourceSelectAll.Click += (_, _) => SelectAll(_sourceView, _sourceSelectAll.IsChecked == true);
            }

            if (_targetSelectAll != null)
            {
                _targetSelectAll.IsThreeState = true;
                _targetSelectAll.Click += (_, _) => SelectAll(_targetView, _targetSelectAll.IsChecked == true);
            }

            if (_sourceSearch != null)
            {
                _sourceSearch.TextChanged += (_, _) =>
                {
                    _sourcePageIndex = 0;
                    RefreshViews();
                    SearchChanged?.Invoke(this, new AntTransferSearchEventArgs(AntTransferDirection.Left, _sourceSearch.Text));
                };
            }

            if (_targetSearch != null)
            {
                _targetSearch.TextChanged += (_, _) =>
                {
                    _targetPageIndex = 0;
                    RefreshViews();
                    SearchChanged?.Invoke(this, new AntTransferSearchEventArgs(AntTransferDirection.Right, _targetSearch.Text));
                };
            }

            HookScroll(_sourceList, AntTransferDirection.Left);
            HookScroll(_targetList, AntTransferDirection.Right);

            if (_sourcePrev != null) _sourcePrev.Click += (_, _) => StepPage(-1, true);
            if (_sourceNext != null) _sourceNext.Click += (_, _) => StepPage(1, true);
            if (_targetPrev != null) _targetPrev.Click += (_, _) => StepPage(-1, false);
            if (_targetNext != null) _targetNext.Click += (_, _) => StepPage(1, false);

            if (_toTarget != null) _toTarget.Click += (_, _) => Move(AntTransferDirection.Right);
            if (_toSource != null) _toSource.Click += (_, _) => Move(AntTransferDirection.Left);

            ApplyItemTemplate();
            UpdateActionTexts();
            ApplySearchPlaceholder();
            ApplyDefaultSearchText();
            Rebuild();
        }

        private void ApplyItemTemplate()
        {
            var template = ItemTemplate ?? (DataTemplate?)TryFindResource("AntTransferItemTemplate");
            if (_sourceList != null) _sourceList.ItemTemplate = template;
            if (_targetList != null) _targetList.ItemTemplate = template;
        }

        /// <summary>按 ItemsSource 重新分栏（不改变已有 targetKeys）。</summary>
        private void Rebuild()
        {
            if (_sourceList == null) return;

            _all.Clear();
            if (ItemsSource != null)
            {
                foreach (var item in ItemsSource.OfType<AntTransferItem>())
                {
                    item.PropertyChanged -= OnItemPropertyChanged;
                    item.PropertyChanged += OnItemPropertyChanged;
                    _all.Add(item);
                }
            }

            _sourcePageIndex = 0;
            _targetPageIndex = 0;
            RefreshViews();
        }

        private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(AntTransferItem.IsChecked))
            {
                SyncSelection();
            }
        }

        private void SyncSelection()
        {
            var keys = _all.Where(x => x.IsChecked).Select(x => x.Key).ToList();
            _syncing = true;
            try
            {
                SelectedKeys.Clear();
                foreach (var key in keys) SelectedKeys.Add(key);
            }
            finally
            {
                _syncing = false;
            }

            UpdateSelectAllState();
            UpdateButtons();
            SelectionChanged?.Invoke(this, EventArgs.Empty);

            var targetSet = new HashSet<object>(TargetKeys);
            SelectChanged?.Invoke(this, new AntTransferSelectionChangedEventArgs(
                _all.Where(x => x.IsChecked && !targetSet.Contains(x.Key)).Select(x => x.Key).ToList(),
                _all.Where(x => x.IsChecked && targetSet.Contains(x.Key)).Select(x => x.Key).ToList()));
        }

        private static string SearchText(TextBox? box) => box?.Text?.Trim() ?? string.Empty;

        private IEnumerable<AntTransferItem> ApplyFilter(IEnumerable<AntTransferItem> items, TextBox? box)
        {
            var text = SearchText(box);
            if (!ShowSearch || text.Length == 0) return items;

            var filter = FilterOption;
            return filter != null
                ? items.Where(x => filter(x, text))
                : items.Where(x => (x.Title ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        private int CurrentPageSize => PageSize > 0 ? PageSize : 10;

        private static void FillPage(ObservableCollection<AntTransferItem> target, IReadOnlyList<AntTransferItem> items, ref int pageIndex, bool paging, int pageSize)
        {
            target.Clear();
            if (!paging)
            {
                pageIndex = 0;
                foreach (var item in items) target.Add(item);
                return;
            }

            var pages = Math.Max(1, (int)Math.Ceiling(items.Count / (double)pageSize));
            if (pageIndex >= pages) pageIndex = pages - 1;
            if (pageIndex < 0) pageIndex = 0;

            foreach (var item in items.Skip(pageIndex * pageSize).Take(pageSize)) target.Add(item);
        }

        private void RefreshViews()
        {
            if (_sourceList == null) return;

            var targetKeys = new HashSet<object>(TargetKeys);
            var targets = _all.Where(x => targetKeys.Contains(x.Key)).ToList();
            var sources = _all.Where(x => !targetKeys.Contains(x.Key)).ToList();

            var sourceFiltered = ApplyFilter(sources, _sourceSearch).ToList();
            var targetFiltered = ApplyFilter(targets, _targetSearch).ToList();

            FillPage(_sourceView, sourceFiltered, ref _sourcePageIndex, Pagination, CurrentPageSize);
            FillPage(_targetView, targetFiltered, ref _targetPageIndex, Pagination, CurrentPageSize);

            if (_sourceHeader != null) _sourceHeader.Text = SourceTitle;
            if (_targetHeader != null) _targetHeader.Text = TargetTitle;
            if (_sourceCount != null)
                _sourceCount.Text = $"{sourceFiltered.Count} {(sourceFiltered.Count == 1 ? ItemUnit : ItemsUnit)}";
            if (_targetCount != null)
                _targetCount.Text = $"{targetFiltered.Count} {(targetFiltered.Count == 1 ? ItemUnit : ItemsUnit)}";

            if (_sourceEmpty != null) _sourceEmpty.Visibility = sourceFiltered.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            if (_targetEmpty != null) _targetEmpty.Visibility = targetFiltered.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            if (_sourceEmpty != null) _sourceEmpty.Text = EmptyText;
            if (_targetEmpty != null) _targetEmpty.Text = EmptyText;

            if (_sourceSearchHost != null)
                _sourceSearchHost.Visibility = ShowSearch ? Visibility.Visible : Visibility.Collapsed;
            if (_targetSearchHost != null)
                _targetSearchHost.Visibility = ShowSearch ? Visibility.Visible : Visibility.Collapsed;
            if (_sourceSearch != null) _sourceSearch.Tag = SearchPlaceholder;
            if (_targetSearch != null) _targetSearch.Tag = SearchPlaceholder;

            if (_sourceSelectAll != null)
                _sourceSelectAll.Visibility = ShowSelectAll ? Visibility.Visible : Visibility.Collapsed;
            if (_targetSelectAll != null)
                _targetSelectAll.Visibility = ShowSelectAll ? Visibility.Visible : Visibility.Collapsed;

            UpdatePager(_sourcePager, _sourcePageText, _sourcePrev, _sourceNext, sourceFiltered.Count, _sourcePageIndex);
            UpdatePager(_targetPager, _targetPageText, _targetPrev, _targetNext, targetFiltered.Count, _targetPageIndex);

            UpdateSelectAllState();
            UpdateButtons();
            UpdateActionTexts();
            RefreshFooters();
        }

        private void UpdatePager(FrameworkElement? pager, TextBlock? text, Button? prev, Button? next, int count, int pageIndex)
        {
            if (pager != null) pager.Visibility = Pagination ? Visibility.Visible : Visibility.Collapsed;
            var pages = Math.Max(1, (int)Math.Ceiling(count / (double)CurrentPageSize));
            if (text != null) text.Text = $"{pageIndex + 1} / {pages}";
            if (prev != null) prev.IsEnabled = pageIndex > 0;
            if (next != null) next.IsEnabled = pageIndex + 1 < pages;
        }

        private void StepPage(int delta, bool source)
        {
            if (source) _sourcePageIndex += delta;
            else _targetPageIndex += delta;
            RefreshViews();
        }

        private void UpdateSelectAllState()
        {
            UpdateSelectAllState(_sourceSelectAll, _sourceView);
            UpdateSelectAllState(_targetSelectAll, _targetView);
        }

        private static void UpdateSelectAllState(CheckBox? box, ObservableCollection<AntTransferItem> view)
        {
            if (box == null) return;
            var selectable = view.Where(x => x.IsEnabled).ToList();
            var checkedCount = selectable.Count(x => x.IsChecked);
            box.IsChecked = selectable.Count == 0 || checkedCount == 0
                ? false
                : checkedCount == selectable.Count ? true : (bool?)null;
            box.IsEnabled = selectable.Count > 0;
        }

        private void UpdateButtons()
        {
            var hasSourceSelection = _sourceView.Any(x => x.IsChecked);
            var hasTargetSelection = _targetView.Any(x => x.IsChecked);

            if (_toTarget != null)
                _toTarget.IsEnabled = !IsEnabled ? false : hasSourceSelection;
            if (_toSource != null)
                _toSource.IsEnabled = !IsEnabled ? false : hasTargetSelection && !OneWay;
        }

        private void ApplySearchPlaceholder()
        {
            if (_sourceSearch != null) Ant.SetPlaceholder(_sourceSearch, SearchPlaceholder);
            if (_targetSearch != null) Ant.SetPlaceholder(_targetSearch, SearchPlaceholder);
        }

        /// <summary>清空两侧搜索框（外部重铺数据时先复位过滤条件）。</summary>
        public void ResetSearch()
        {
            if (_sourceSearch != null) _sourceSearch.Text = string.Empty;
            if (_targetSearch != null) _targetSearch.Text = string.Empty;
        }

        private void ApplyDefaultSearchText()
        {
            if (string.IsNullOrEmpty(DefaultSearchText)) return;
            if (_sourceSearch != null && _sourceSearch.Text.Length == 0) _sourceSearch.Text = DefaultSearchText;
            if (_targetSearch != null && _targetSearch.Text.Length == 0) _targetSearch.Text = DefaultSearchText;
        }

        /// <summary>列表内部 ScrollViewer 的滚动事件（antd onScroll）。</summary>
        private void HookScroll(ListBox? list, AntTransferDirection direction)
        {
            if (list == null) return;
            list.AddHandler(ScrollViewer.ScrollChangedEvent, new ScrollChangedEventHandler((_, e) =>
            {
                if (e.VerticalChange == 0) return;
                ScrollChanged?.Invoke(this, new AntTransferScrollEventArgs(direction, e.VerticalOffset));
            }));
        }

        /// <summary>把 FooterTemplate 渲染到两侧底部（antd footer）。</summary>
        private void RefreshFooters()
        {
            ApplyFooter(_sourceFooter, AntTransferDirection.Left, _sourceView);
            ApplyFooter(_targetFooter, AntTransferDirection.Right, _targetView);
        }

        private void ApplyFooter(ContentControl? host, AntTransferDirection direction, ObservableCollection<AntTransferItem> view)
        {
            if (host == null) return;
            var template = FooterTemplate;
            if (template == null)
            {
                host.Visibility = Visibility.Collapsed;
                host.Content = null;
                host.ContentTemplate = null;
                return;
            }

            var selected = view.Where(x => x.IsChecked).Select(x => x.Key).ToList();
            host.Content = new AntTransferFooterContext(direction, this, view.ToList(), selected);
            host.ContentTemplate = template;
            host.Visibility = Visibility.Visible;
        }
        private void UpdateActionTexts()
        {
            ApplyActionText(_toTargetText, _toTargetIcon, ToTargetText);
            ApplyActionText(_toSourceText, _toSourceIcon, ToSourceText);

            // 两个按钮同一列上下排列，宽度取两者最大值，保证左右边缘对齐（antd 里也是一样宽）
            var toTargetWidth = MeasureActionWidth(_toTarget, ToTargetText);
            var toSourceWidth = MeasureActionWidth(_toSource, OneWay ? null : ToSourceText);
            var width = Math.Max(32, Math.Max(toTargetWidth, toSourceWidth));
            ApplyActionButtonSize(_toTarget, width);
            ApplyActionButtonSize(_toSource, width);
        }

        private static double MeasureActionWidth(Button? button, string? content)
        {
            if (button == null || string.IsNullOrEmpty(content)) return 32;
            var ft = new FormattedText(
                content,
                System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(button.FontFamily, button.FontStyle, button.FontWeight, button.FontStretch),
                button.FontSize,
                System.Windows.Media.Brushes.Black,
                VisualTreeHelper.GetDpi(button).PixelsPerDip);
            return Math.Ceiling(ft.Width) + 26;
        }

        /// <summary>统一两个操作按钮的尺寸：有文案时按算好的宽度撑开，无文案时是 32×32 方钮。</summary>
        private static void ApplyActionButtonSize(Button? button, double width)
        {
            if (button == null) return;
            button.Height = 32;
            button.Width = width;
            button.Padding = new Thickness(0);
            button.HorizontalAlignment = HorizontalAlignment.Center;
            button.HorizontalContentAlignment = HorizontalAlignment.Center;
        }

        private static void ApplyActionText(TextBlock? text, AntIcon? icon, string? content)
        {
            var hasText = !string.IsNullOrEmpty(content);
            if (text != null)
            {
                text.Text = content ?? string.Empty;
                text.Visibility = hasText ? Visibility.Visible : Visibility.Collapsed;
            }

            if (icon != null) icon.Visibility = hasText ? Visibility.Collapsed : Visibility.Visible;
        }

        private void SelectAll(ObservableCollection<AntTransferItem> view, bool selected)
        {
            foreach (var item in view.Where(x => x.IsEnabled))
                item.IsChecked = selected;

            SyncSelection();
        }

        /// <summary>点整行也能勾选（checkbox 自己的点击不重复处理）。</summary>
        private static void ToggleFromRowClick(MouseButtonEventArgs e, ObservableCollection<AntTransferItem> view)
        {
            if (e.OriginalSource is DependencyObject source && IsInsideCheckBox(source)) return;
            if (e.OriginalSource is not FrameworkElement element) return;

            var container = FindAncestor<ListBoxItem>(element);
            if (container?.DataContext is AntTransferItem item && item.IsEnabled)
            {
                item.IsChecked = !item.IsChecked;
                e.Handled = true;
            }
        }

        private static bool IsInsideCheckBox(DependencyObject source)
        {
            var node = source;
            while (node != null)
            {
                if (node is CheckBox || node is Button) return true;
                node = node is Visual
                    ? VisualTreeHelper.GetParent(node)
                    : LogicalTreeHelper.GetParent(node);
            }

            return false;
        }

        private static T? FindAncestor<T>(DependencyObject node) where T : DependencyObject
        {
            while (node != null)
            {
                if (node is T match) return match;
                node = node is Visual ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node);
            }

            return null;
        }

        private void Move(AntTransferDirection direction)
        {
            if (!IsEnabled) return;
            if (direction == AntTransferDirection.Left && OneWay) return;

            var from = direction == AntTransferDirection.Right ? _sourceView : _targetView;
            var moving = from.Where(x => x.IsChecked && x.IsEnabled).ToList();
            if (moving.Count == 0) return;

            var moveKeys = moving.Select(x => x.Key).ToList();
            _syncing = true;
            try
            {
                foreach (var key in moveKeys)
                {
                    if (direction == AntTransferDirection.Right) TargetKeys.Add(key);
                    else TargetKeys.Remove(key);
                }
            }
            finally
            {
                _syncing = false;
            }

            foreach (var item in moving) item.IsChecked = false;

            RefreshViews();
            SyncSelection();
            TransferChanged?.Invoke(this, new AntTransferChangedEventArgs(TargetKeys.ToList(), direction, moveKeys));
        }
    }

    /// <summary>antd ColorPicker 的取色方式。</summary>
    public enum AntColorPickerMode
    {
        /// <summary>只要取色面板：饱和度/明度、色相、透明度与 HEX。</summary>
        Picker,

        /// <summary>只要预设色板。</summary>
        Presets,

        /// <summary>取色面板 + 预设色板（默认）。</summary>
        Both
    }

    /// <summary>antd ColorPicker 的颜色值格式。</summary>
    public enum AntColorFormat
    {
        /// <summary>#RRGGBB / #RRGGBBAA。</summary>
        Hex,

        /// <summary>rgb(r, g, b) / rgba(r, g, b, a)。</summary>
        Rgb,

        /// <summary>hsv(h, s%, v%)。</summary>
        Hsb
    }

    /// <summary>antd ColorPicker：色块触发，面板含饱和度/明度区、色相与透明度滑条、HEX 输入与预设色板。<para>English: WPF implementation of the antd Color Picker component.</para></summary>
    public class AntColorPicker : Control
    {
        private Border? _swatch;
        private Border? _satHue;
        private Border? _satArea;
        private TextBlock? _hex;
        private TextBlock? _alphaText;
        private TextBox? _hexInput;
        private UniformGrid? _palette;
        private Popup? _popup;
        private FrameworkElement? _trigger;
        private FrameworkElement? _hueTrack;
        private FrameworkElement? _alphaTrack;
        private Border? _alphaGradient;
        private Canvas? _satCanvas;
        private Canvas? _hueCanvas;
        private Canvas? _alphaCanvas;
        private Ellipse? _satThumb;
        private Ellipse? _hueThumb;
        private Ellipse? _alphaThumb;
        private Border? _panel;
        private FrameworkElement? _pickerSection;
        private FrameworkElement? _presetsSection;
        private FrameworkElement? _triggerHost;
        private FrameworkElement? _alphaRow;
        private TextBlock? _formatLabel;
        private FrameworkElement? _gradientRow;
        private Border? _gradientPreview;
        private Border? _gradientStartChip;
        private Border? _gradientEndChip;
        private bool _editGradientStart = true;

        private readonly List<Button> _swatches = new();
        private bool _syncing;
        private double _hue;
        private double _saturation;
        private double _value;
        private double _alpha = 1;

        private static readonly string[] Presets =
        {
            "#E6F4FF", "#BAE0FF", "#91CAFF", "#69B1FF", "#4096FF", "#1677FF",
            "#E6FFFB", "#B5F5EC", "#87E8DE", "#5CDBD3", "#36CFC9", "#13C2C2",
            "#F6FFED", "#D9F7BE", "#B7EB8F", "#95DE64", "#73D13D", "#52C41A",
            "#FFFBE6", "#FFF1B8", "#FFE58F", "#FFD666", "#FFC53D", "#FAAD14",
            "#FFF7E6", "#FFE7BA", "#FFD591", "#FFC069", "#FFA940", "#FA8C16",
            "#FFF1F0", "#FFCCC7", "#FFA39E", "#FF7875", "#FF4D4F", "#F5222D",
            "#F9F0FF", "#EFDBFF", "#D3ADF7", "#B37FEB", "#9254DE", "#722ED1",
            "#F0F5FF", "#D6E4FF", "#ADC6FF", "#85A5FF", "#597EF7", "#2F54EB",
            "#FFFFFF", "#F5F5F5", "#D9D9D9", "#BFBFBF", "#8C8C8C", "#595959"
        };

        static AntColorPicker()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(AntColorPicker),
                new FrameworkPropertyMetadata(typeof(AntColorPicker)));
        }

        public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
            nameof(SelectedColor), typeof(Color), typeof(AntColorPicker),
            new FrameworkPropertyMetadata(Color.FromRgb(0x16, 0x77, 0xFF),
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                (d, _) => ((AntColorPicker)d).OnSelectedColorChanged()));

        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen), typeof(bool), typeof(AntColorPicker),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
            nameof(Placement), typeof(PlacementMode), typeof(AntColorPicker),
            new PropertyMetadata(PlacementMode.Bottom));

        public static readonly DependencyProperty ModeProperty = DependencyProperty.Register(
            nameof(Mode), typeof(AntColorPickerMode), typeof(AntColorPicker),
            new PropertyMetadata(AntColorPickerMode.Both,
                (d, _) => ((AntColorPicker)d).UpdateModeVisuals()));

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size), typeof(AntSize), typeof(AntColorPicker),
            new PropertyMetadata(AntSize.Middle));

        // 触发器是否退化成纯色块：ShowText=False 且没有自定义文案时为 true，模板据此切换形态
        private static readonly DependencyPropertyKey TextHiddenPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(TextHidden), typeof(bool), typeof(AntColorPicker), new PropertyMetadata(false));

        public static readonly DependencyProperty TextHiddenProperty = TextHiddenPropertyKey.DependencyProperty;

        public bool TextHidden => (bool)GetValue(TextHiddenProperty);

        public static readonly DependencyProperty ShowTextProperty = DependencyProperty.Register(
            nameof(ShowText), typeof(bool), typeof(AntColorPicker),
            new PropertyMetadata(false, (d, _) => ((AntColorPicker)d).UpdateVisuals()));

        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
            nameof(Text), typeof(string), typeof(AntColorPicker),
            new PropertyMetadata(string.Empty, (d, _) => ((AntColorPicker)d).UpdateVisuals()));

        public static readonly DependencyProperty AllowAlphaProperty = DependencyProperty.Register(
            nameof(AllowAlpha), typeof(bool), typeof(AntColorPicker),
            new PropertyMetadata(true, (d, _) => ((AntColorPicker)d).UpdateVisuals()));

        public static readonly DependencyProperty FormatProperty = DependencyProperty.Register(
            nameof(Format), typeof(AntColorFormat), typeof(AntColorPicker),
            new PropertyMetadata(AntColorFormat.Hex, (d, _) => ((AntColorPicker)d).UpdateVisuals()));

        public static readonly DependencyProperty IsGradientProperty = DependencyProperty.Register(
            nameof(IsGradient), typeof(bool), typeof(AntColorPicker),
            new PropertyMetadata(false, (d, _) => ((AntColorPicker)d).OnGradientChanged()));

        public static readonly DependencyProperty GradientColorProperty = DependencyProperty.Register(
            nameof(GradientColor), typeof(Color), typeof(AntColorPicker),
            new FrameworkPropertyMetadata(Color.FromRgb(0x52, 0xC4, 0x1A),
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                (d, _) => ((AntColorPicker)d).UpdateVisuals()));
        /// <summary>选中颜色。<para>English: Gets or sets the SelectedColor value.</para></summary>

        public Color SelectedColor
        {
            get => (Color)GetValue(SelectedColorProperty);
            set => SetValue(SelectedColorProperty, value);
        }
        /// <summary>是否打开。<para>English: Gets or sets the IsOpen value.</para></summary>

        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }
        /// <summary>弹出位置。<para>English: Gets or sets the Placement value.</para></summary>

        public PlacementMode Placement
        {
            get => (PlacementMode)GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }

        /// <summary>取色面板 / 预设色板 / 两者都要。</summary>
        public AntColorPickerMode Mode
        {
            get => (AntColorPickerMode)GetValue(ModeProperty);
            set => SetValue(ModeProperty, value);
        }

        /// <summary>触发器尺寸：小 24 / 中 32 / 大 40。</summary>
        public AntSize Size
        {
            get => (AntSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        /// <summary>触发器是否显示颜色值文本，只留色块时设 False。</summary>
        public bool ShowText
        {
            get => (bool)GetValue(ShowTextProperty);
            set => SetValue(ShowTextProperty, value);
        }

        /// <summary>自定义触发器文案，为空时按 <see cref="Format"/> 生成颜色值文本。</summary>
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        /// <summary>面板是否带透明度滑条。</summary>
        public bool AllowAlpha
        {
            get => (bool)GetValue(AllowAlphaProperty);
            set => SetValue(AllowAlphaProperty, value);
        }

        /// <summary>颜色值格式：HEX / RGB / HSB。</summary>
        public AntColorFormat Format
        {
            get => (AntColorFormat)GetValue(FormatProperty);
            set => SetValue(FormatProperty, value);
        }

        /// <summary>渐变模式：触发器显示两色渐变，面板在起点 / 终点之间切换编辑。</summary>
        public bool IsGradient
        {
            get => (bool)GetValue(IsGradientProperty);
            set => SetValue(IsGradientProperty, value);
        }

        /// <summary>渐变终点色（起点色是 <see cref="SelectedColor"/>）。</summary>
        public Color GradientColor
        {
            get => (Color)GetValue(GradientColorProperty);
            set => SetValue(GradientColorProperty, value);
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_trigger != null) _trigger.PreviewMouseLeftButtonUp -= OnTriggerClick;
            if (_popup != null) _popup.Closed -= OnPopupClosed;

            _swatch = GetTemplateChild("PART_Swatch") as Border;
            _hex = GetTemplateChild("PART_Hex") as TextBlock;
            _hexInput = GetTemplateChild("PART_HexInput") as TextBox;
            _alphaText = GetTemplateChild("PART_AlphaText") as TextBlock;
            _palette = GetTemplateChild("PART_Palette") as UniformGrid;
            _popup = GetTemplateChild("PART_Popup") as Popup;
            _trigger = GetTemplateChild("PART_Trigger") as FrameworkElement;

            _satArea = GetTemplateChild("PART_SatArea") as Border;
            _satHue = GetTemplateChild("PART_SatHue") as Border;
            _panel = GetTemplateChild("PART_Panel") as Border;
            _pickerSection = GetTemplateChild("PART_PickerSection") as FrameworkElement;
            _presetsSection = GetTemplateChild("PART_PresetsSection") as FrameworkElement;
            _satCanvas = GetTemplateChild("PART_SatCanvas") as Canvas;
            _satThumb = GetTemplateChild("PART_SatThumb") as Ellipse;
            _hueTrack = GetTemplateChild("PART_HueTrack") as FrameworkElement;
            _hueCanvas = GetTemplateChild("PART_HueCanvas") as Canvas;
            _hueThumb = GetTemplateChild("PART_HueThumb") as Ellipse;
            _alphaTrack = GetTemplateChild("PART_AlphaTrack") as FrameworkElement;
            _alphaCanvas = GetTemplateChild("PART_AlphaCanvas") as Canvas;
            _alphaThumb = GetTemplateChild("PART_AlphaThumb") as Ellipse;
            _alphaGradient = GetTemplateChild("PART_AlphaGradient") as Border;

            _triggerHost = GetTemplateChild("PART_Trigger") as FrameworkElement;
            _alphaRow = GetTemplateChild("PART_AlphaRow") as FrameworkElement;
            _formatLabel = GetTemplateChild("PART_FormatLabel") as TextBlock;
            _gradientRow = GetTemplateChild("PART_GradientRow") as FrameworkElement;
            _gradientPreview = GetTemplateChild("PART_GradientPreview") as Border;
            _gradientStartChip = GetTemplateChild("PART_GradientStart") as Border;
            _gradientEndChip = GetTemplateChild("PART_GradientEnd") as Border;

            if (_gradientStartChip != null)
            {
                _gradientStartChip.MouseLeftButtonUp += (_, e) =>
                {
                    _editGradientStart = true;
                    UpdateFromEditingColor();
                    e.Handled = true;
                };
            }

            if (_gradientEndChip != null)
            {
                _gradientEndChip.MouseLeftButtonUp += (_, e) =>
                {
                    _editGradientStart = false;
                    UpdateFromEditingColor();
                    e.Handled = true;
                };
            }

            if (_trigger != null) _trigger.PreviewMouseLeftButtonUp += OnTriggerClick;
            if (_popup != null) _popup.Closed += OnPopupClosed;

            AttachPointer(_satArea, OnSaturationMove, OnSaturationDown);
            AttachPointer(_hueTrack, OnHueMove, OnHueDown);
            AttachPointer(_alphaTrack, OnAlphaMove, OnAlphaDown);

            if (_hexInput != null)
            {
                _hexInput.KeyDown += OnHexKeyDown;
                _hexInput.LostKeyboardFocus += (_, _) => ApplyHexText();
            }

            SizeChanged -= OnControlSizeChanged;
            SizeChanged += OnControlSizeChanged;

            // 浮层里的 Canvas 首次布局前尺寸为 0，尺寸到位后要重新摆一次滑块
            foreach (var canvas in new[] { _satCanvas, _hueCanvas, _alphaCanvas })
            {
                if (canvas == null) continue;
                canvas.SizeChanged -= OnPanelSizeChanged;
                canvas.SizeChanged += OnPanelSizeChanged;
            }

            BuildPalette();
            UpdateModeVisuals();
            UpdateFromColor(SelectedColor);
        }

        private void UpdateModeVisuals()
        {
            if (_pickerSection != null)
                _pickerSection.Visibility = Mode == AntColorPickerMode.Presets ? Visibility.Collapsed : Visibility.Visible;

            if (_presetsSection != null)
                _presetsSection.Visibility = Mode == AntColorPickerMode.Picker ? Visibility.Collapsed : Visibility.Visible;

            // 只留色板时面板收窄，避免一大片空白
            if (_panel != null)
                _panel.Width = Mode == AntColorPickerMode.Presets ? 224 : 304;
        }

        private void OnControlSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateVisuals();
        }

        private void OnPanelSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateVisuals();
        }

        private void AttachPointer(FrameworkElement? element, MouseEventHandler move, MouseButtonEventHandler down)
        {
            if (element == null) return;
            element.MouseLeftButtonDown += down;
            element.MouseMove += move;
            element.MouseLeftButtonUp += OnPointerUp;
        }

        private static void OnPointerUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.IsMouseCaptured)
            {
                element.ReleaseMouseCapture();
                e.Handled = true;
            }
        }

        private void OnSaturationDown(object sender, MouseButtonEventArgs e)
        {
            _satArea?.CaptureMouse();
            UpdateSaturation(e);
        }

        private void OnSaturationMove(object sender, MouseEventArgs e)
        {
            if (_satArea == null || !_satArea.IsMouseCaptured) return;
            UpdateSaturation(e);
        }

        private void UpdateSaturation(MouseEventArgs e)
        {
            if (_satArea == null) return;
            var p = e.GetPosition(_satArea);
            _saturation = Math.Clamp(p.X / Math.Max(1, _satArea.ActualWidth), 0, 1);
            _value = 1 - Math.Clamp(p.Y / Math.Max(1, _satArea.ActualHeight), 0, 1);
            ApplyHsv();
            e.Handled = true;
        }

        private void OnHueDown(object sender, MouseButtonEventArgs e)
        {
            _hueTrack?.CaptureMouse();
            UpdateHue(e);
        }

        private void OnHueMove(object sender, MouseEventArgs e)
        {
            if (_hueTrack == null || !_hueTrack.IsMouseCaptured) return;
            UpdateHue(e);
        }

        private void UpdateHue(MouseEventArgs e)
        {
            if (_hueTrack == null) return;
            double x = e.GetPosition(_hueTrack).X;
            _hue = Math.Clamp(x / Math.Max(1, _hueTrack.ActualWidth), 0, 1) * 360;
            ApplyHsv();
            e.Handled = true;
        }

        private void OnAlphaDown(object sender, MouseButtonEventArgs e)
        {
            _alphaTrack?.CaptureMouse();
            UpdateAlpha(e);
        }

        private void OnAlphaMove(object sender, MouseEventArgs e)
        {
            if (_alphaTrack == null || !_alphaTrack.IsMouseCaptured) return;
            UpdateAlpha(e);
        }

        private void UpdateAlpha(MouseEventArgs e)
        {
            if (_alphaTrack == null) return;
            double x = e.GetPosition(_alphaTrack).X;
            _alpha = Math.Clamp(x / Math.Max(1, _alphaTrack.ActualWidth), 0, 1);
            ApplyHsv();
            e.Handled = true;
        }

        private void OnHexKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            ApplyHexText();
            e.Handled = true;
        }

        private void ApplyHexText()
        {
            if (_hexInput == null) return;
            string text = _hexInput.Text?.Trim() ?? string.Empty;
            if (!text.StartsWith("#")) text = "#" + text;
            try
            {
                var color = (Color)ColorConverter.ConvertFromString(text);
                var target = Color.FromArgb((byte)Math.Round(_alpha * 255), color.R, color.G, color.B);
                _syncing = true;
                if (IsGradient && !_editGradientStart) GradientColor = target;
                else SelectedColor = target;
                _syncing = false;
                UpdateFromEditingColor();
            }
            catch
            {
                UpdateVisuals();
            }
        }

        private void OnTriggerClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            IsOpen = !IsOpen;
        }

        private void OnPopupClosed(object? sender, EventArgs e)
        {
            if (IsOpen) IsOpen = false;
        }

        private void BuildPalette()
        {
            if (_palette == null || _palette.Children.Count > 0) return;

            foreach (var hex in Presets)
            {
                var color = (Color)ColorConverter.ConvertFromString(hex);
                var button = new Button
                {
                    Width = 26,
                    Height = 22,
                    Margin = new Thickness(2),
                    Padding = new Thickness(0),
                    Tag = color,
                    ToolTip = hex,
                    Background = new SolidColorBrush(color),
                    BorderBrush = TryFindResource("AntBorderSecondaryBrush") as Brush ?? Brushes.Gray,
                    BorderThickness = new Thickness(1),
                    Style = TryFindResource("AntColorSwatchButtonStyle") as Style
                };
                button.Click += (_, _) =>
                {
                    UpdateFromColor(color);
                    IsOpen = false;
                };
                _swatches.Add(button);
                _palette.Children.Add(button);
            }
        }

        private void OnSelectedColorChanged()
        {
            if (_syncing) return;
            UpdateFromColor(SelectedColor);
        }

        private void UpdateFromColor(Color color)
        {
            ToHsv(color, out double h, out double s, out double v);
            // 灰色系没有色相，保留上一次的色相，避免拖动明度时色环跳到红
            if (s > 0.0001 || v <= 0.0001 || _hue <= 0) _hue = h;
            _saturation = s;
            _value = v;
            _alpha = color.A / 255.0;
            UpdateVisuals();
        }

        private void ApplyHsv()
        {
            var color = FromHsv(_hue, _saturation, _value, _alpha);
            _syncing = true;
            if (IsGradient && !_editGradientStart)
                GradientColor = color;
            else
                SelectedColor = color;
            _syncing = false;
            UpdateVisuals();
        }

        private void UpdateFromEditingColor()
        {
            UpdateFromColor(IsGradient && !_editGradientStart ? GradientColor : SelectedColor);
        }

        private void OnGradientChanged()
        {
            _editGradientStart = true;
            UpdateVisuals();
            UpdateFromEditingColor();
        }

        private string FormatValue(Color color)
        {
            switch (Format)
            {
                case AntColorFormat.Rgb:
                    return color.A == 255
                        ? $"rgb({color.R}, {color.G}, {color.B})"
                        : $"rgba({color.R}, {color.G}, {color.B}, {color.A / 255.0:0.##})";
                case AntColorFormat.Hsb:
                    ToHsv(color, out double h, out double s, out double v);
                    return $"hsv({Math.Round(h)}, {Math.Round(s * 100)}%, {Math.Round(v * 100)}%)";
                default:
                    return $"#{color.R:X2}{color.G:X2}{color.B:X2}" +
                           (color.A == 255 ? string.Empty : color.A.ToString("X2"));
            }
        }

        private void UpdateVisuals()
        {
            // 触发器只有两种形态：文字形态（色块 + 色值/文案 + 箭头）与纯色块形态
            SetValue(TextHiddenPropertyKey, !(ShowText || !string.IsNullOrEmpty(Text)));

            var baseColor = FromHsv(_hue, 1, 1, 1);
            if (_satHue != null) _satHue.Background = new SolidColorBrush(baseColor);

            PositionThumb(_satCanvas, _satThumb, _saturation, 1 - _value, 14);
            PositionThumb(_hueCanvas, _hueThumb, _hue / 360.0, 0.5, 14);
            PositionThumb(_alphaCanvas, _alphaThumb, _alpha, 0.5, 14);

            if (_satThumb != null) _satThumb.Fill = new SolidColorBrush(FromHsv(_hue, _saturation, _value, 1));
            if (_hueThumb != null) _hueThumb.Fill = new SolidColorBrush(baseColor);
            if (_alphaThumb != null) _alphaThumb.Fill = new SolidColorBrush(FromHsv(_hue, _saturation, _value, _alpha));

            if (_alphaGradient != null)
            {
                var from = FromHsv(_hue, _saturation, _value, 0);
                var to = FromHsv(_hue, _saturation, _value, 1);
                _alphaGradient.Background = new LinearGradientBrush(from, to, 0);
            }

            var current = FromHsv(_hue, _saturation, _value, _alpha);
            string hexText = FormatValue(current);

            if (_swatch != null)
            {
                _swatch.Background = IsGradient
                    ? new LinearGradientBrush(SelectedColor, GradientColor, 90)
                    : new SolidColorBrush(current);
            }

            if (_hex != null)
            {
                _hex.Text = string.IsNullOrEmpty(Text) ? hexText : Text;
                // 可见性由模板按 TextHidden 触发器控制（ShowText 或 Text 任一为真即显示）
            }

            if (_hexInput != null && !_hexInput.IsKeyboardFocusWithin) _hexInput.Text = hexText;

            if (_formatLabel != null)
                _formatLabel.Text = Format == AntColorFormat.Hex ? "HEX"
                    : Format == AntColorFormat.Rgb ? "RGB" : "HSB";

            if (_alphaRow != null)
                _alphaRow.Visibility = AllowAlpha ? Visibility.Visible : Visibility.Collapsed;

            if (_alphaText != null) _alphaText.Text = $"{Math.Round(_alpha * 100)}%";

            if (_gradientRow != null)
                _gradientRow.Visibility = IsGradient ? Visibility.Visible : Visibility.Collapsed;

            if (_gradientPreview != null)
                _gradientPreview.Background = new LinearGradientBrush(SelectedColor, GradientColor, 0);

            if (_gradientStartChip != null) _gradientStartChip.Background = new SolidColorBrush(SelectedColor);
            if (_gradientEndChip != null) _gradientEndChip.Background = new SolidColorBrush(GradientColor);
            UpdateGradientChipSelection();

            UpdateSwatchSelection(current);
        }

        private void UpdateGradientChipSelection()
        {
            if (!IsGradient) return;
            var active = TryFindResource("AntPrimaryBrush") as Brush ?? Brushes.DodgerBlue;
            var normal = TryFindResource("AntBorderSecondaryBrush") as Brush ?? Brushes.Gray;

            if (_gradientStartChip != null)
                _gradientStartChip.BorderBrush = _editGradientStart ? active : normal;
            if (_gradientEndChip != null)
                _gradientEndChip.BorderBrush = _editGradientStart ? normal : active;
        }

        private void UpdateSwatchSelection(Color current)
        {
            var normal = TryFindResource("AntBorderSecondaryBrush") as Brush ?? Brushes.Gray;
            var active = TryFindResource("AntPrimaryBrush") as Brush ?? Brushes.DodgerBlue;
            foreach (var button in _swatches)
            {
                bool selected = button.Tag is Color c && c.R == current.R && c.G == current.G && c.B == current.B;
                button.BorderBrush = selected ? active : normal;
                button.BorderThickness = new Thickness(selected ? 2 : 1);
            }
        }

        private static void PositionThumb(Canvas? canvas, Ellipse? thumb, double xRatio, double yRatio, double size)
        {
            if (canvas == null || thumb == null) return;
            double w = canvas.ActualWidth;
            double h = canvas.ActualHeight;
            if (w <= 0 || h <= 0) return;
            Canvas.SetLeft(thumb, Math.Clamp(xRatio * w - size / 2, -size / 2, w - size / 2));
            Canvas.SetTop(thumb, Math.Clamp(yRatio * h - size / 2, -size / 2, h - size / 2));
        }

        private static void ToHsv(Color color, out double h, out double s, out double v)
        {
            double r = color.R / 255.0, g = color.G / 255.0, b = color.B / 255.0;
            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double delta = max - min;

            v = max;
            s = max <= 0 ? 0 : delta / max;
            if (delta <= 0)
            {
                h = 0;
                return;
            }

            if (max == r) h = 60 * (((g - b) / delta) % 6);
            else if (max == g) h = 60 * ((b - r) / delta + 2);
            else h = 60 * ((r - g) / delta + 4);

            if (h < 0) h += 360;
        }

        private static Color FromHsv(double h, double s, double v, double alpha)
        {
            h = ((h % 360) + 360) % 360;
            double c = v * s;
            double x = c * (1 - Math.Abs((h / 60) % 2 - 1));
            double m = v - c;
            double r, g, b;

            if (h < 60) { r = c; g = x; b = 0; }
            else if (h < 120) { r = x; g = c; b = 0; }
            else if (h < 180) { r = 0; g = c; b = x; }
            else if (h < 240) { r = 0; g = x; b = c; }
            else if (h < 300) { r = x; g = 0; b = c; }
            else { r = c; g = 0; b = x; }

            return Color.FromArgb(
                (byte)Math.Round(Math.Clamp(alpha, 0, 1) * 255),
                (byte)Math.Round(Math.Clamp(r + m, 0, 1) * 255),
                (byte)Math.Round(Math.Clamp(g + m, 0, 1) * 255),
                (byte)Math.Round(Math.Clamp(b + m, 0, 1) * 255));
        }
    }
}
