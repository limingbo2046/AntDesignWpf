using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
namespace AntDesign.Wpf
{
    public enum AntTableFixed
    {
        None,
        Start,
        End
    }

    public enum AntTableColumnAlign
    {
        Left,
        Center,
        Right
    }

    /// <summary>
    /// antd Table 的 WPF 形态：DataGrid + antd 语义属性。
    /// 列定义沿用 DataGrid 的 Columns；分页、标题、总结栏由外部组合 AntPagination / TextBlock 完成。
    /// <para>English: WPF implementation of the antd Table component.</para></summary>
    public class AntTable : DataGrid
    {
        public static readonly DependencyProperty IsBorderedProperty = DependencyProperty.Register(
            nameof(IsBordered), typeof(bool), typeof(AntTable), new FrameworkPropertyMetadata(false, OnVisualSettingChanged));

        public static readonly DependencyProperty IsStripedProperty = DependencyProperty.Register(
            nameof(IsStriped), typeof(bool), typeof(AntTable), new FrameworkPropertyMetadata(false, OnVisualSettingChanged));

        public static readonly DependencyProperty TableSizeProperty = DependencyProperty.Register(
            nameof(TableSize), typeof(AntSize), typeof(AntTable), new FrameworkPropertyMetadata(AntSize.Large, OnVisualSettingChanged));

        public static readonly DependencyProperty IsLoadingProperty = DependencyProperty.Register(
            nameof(IsLoading), typeof(bool), typeof(AntTable), new FrameworkPropertyMetadata(false, OnStateChanged));

        public static readonly DependencyProperty IsStickyHeaderProperty = DependencyProperty.Register(
            nameof(IsStickyHeader), typeof(bool), typeof(AntTable), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty EmptyTextProperty = DependencyProperty.Register(
            nameof(EmptyText), typeof(string), typeof(AntTable), new FrameworkPropertyMetadata("暂无数据", OnStateChanged));

        public static readonly DependencyProperty ShowHeaderProperty = DependencyProperty.Register(
            nameof(ShowHeader), typeof(bool), typeof(AntTable), new FrameworkPropertyMetadata(true, OnVisualSettingChanged));

        public static readonly DependencyProperty ShowSelectionColumnProperty = DependencyProperty.Register(
            nameof(ShowSelectionColumn), typeof(bool), typeof(AntTable), new FrameworkPropertyMetadata(false, OnSpecialColumnChanged));

        /// <summary>选择列表头悬停下拉菜单（antd rowSelection.selections）。</summary>
        public static readonly DependencyProperty ShowSelectionMenuProperty = DependencyProperty.Register(
            nameof(ShowSelectionMenu), typeof(bool), typeof(AntTable), new FrameworkPropertyMetadata(false, OnSpecialColumnChanged));

        /// <summary>追加到选择菜单的自定义项，内置三项为全选所有 / 反选当页 / 清空所有。</summary>
        public static readonly DependencyProperty SelectionMenuItemsProperty = DependencyProperty.Register(
            nameof(SelectionMenuItems), typeof(IEnumerable<string>), typeof(AntTable), new FrameworkPropertyMetadata(null, OnSpecialColumnChanged));

        public static readonly DependencyProperty ShowExpandColumnProperty = DependencyProperty.Register(
            nameof(ShowExpandColumn), typeof(bool), typeof(AntTable), new FrameworkPropertyMetadata(false, OnSpecialColumnChanged));

        /// <summary>行 / 列虚拟化开关，默认开启；关闭后一次性实例化全部行（仅建议小数据量使用）。</summary>
        public static readonly DependencyProperty EnableVirtualizationProperty = DependencyProperty.Register(
            nameof(EnableVirtualization), typeof(bool), typeof(AntTable), new FrameworkPropertyMetadata(true, OnVirtualizationChanged));

        private DataGridTemplateColumn? _selectionColumn;
        private DataGridTemplateColumn? _expandColumn;
        private Popup? _selectionMenuPopup;
        private ListBox? _selectionMenuList;
        private Border? _selectionMenuSurface;
        private FrameworkElement? _selectionMenuHost;
        private System.Windows.Threading.DispatcherTimer? _selectionMenuCloseTimer;
        private Popup? _columnFilterPopup;
        private DataGridColumn? _filterColumn;
        private readonly Dictionary<DataGridColumn, HashSet<string>> _columnFilters = new();
        private bool _selectionMenuBusy;
        private CheckBox? _headerCheckBox;
        private bool _syncingHeaderCheck;
        private TableStateAdorner? _stateAdorner;
        private bool _updatingSpecialColumns;
        private bool _hooksAttached;
        private DataGridColumn? _pendingFilterColumn;
        private DataGridColumnHeader? _pendingFilterHeader;
        private bool _suppressSorting;
        private Border? _columnFilterSurface;
        private Window? _filterWindow;

        public AntTable()
        {
            AutoGenerateColumns = false;
            CanUserAddRows = false;
            CanUserResizeRows = false;
            CanUserResizeColumns = true;
            CanUserReorderColumns = true;

            ((INotifyCollectionChanged)Columns).CollectionChanged += OnColumnsChanged;
            PreviewMouseLeftButtonDown += OnTablePreviewMouseDown;
            PreviewMouseLeftButtonUp += OnTablePreviewMouseUp;
            Sorting += (_, e) =>
            {
                // 点击的是列头漏斗而不是标题，不触发 DataGrid 默认排序。
                if (_suppressSorting) e.Handled = true;
            };
            AddHandler(Button.ClickEvent, new RoutedEventHandler(OnColumnFilterButtonClick));
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            ApplyVisualSettings();
            ApplySpecialColumns();
            ApplyVirtualization();
        }

        /// <summary>把 EnableVirtualization 落到 DataGrid 的虚拟化开关上。</summary>
        private void ApplyVirtualization()
        {
            EnableRowVirtualization = EnableVirtualization;
            EnableColumnVirtualization = EnableVirtualization;
            VirtualizingPanel.SetIsVirtualizing(this, EnableVirtualization);
            VirtualizingPanel.SetVirtualizationMode(this, VirtualizationMode.Recycling);
            // 按行滚动，避免逐像素滚动时反复重排；行面板会继承这组附加属性
            VirtualizingPanel.SetScrollUnit(this, ScrollUnit.Item);
            ScrollViewer.SetCanContentScroll(this, true);
        }

        private static void OnVirtualizationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntTable)d).ApplyVirtualization();
        }

        /// <summary>显示单元格纵向边框与外框（antd bordered）。</summary>
        public bool IsBordered
        {
            get => (bool)GetValue(IsBorderedProperty);
            set => SetValue(IsBorderedProperty, value);
        }

        /// <summary>斑马纹行底色（antd 常用视觉扩展）。</summary>
        public bool IsStriped
        {
            get => (bool)GetValue(IsStripedProperty);
            set => SetValue(IsStripedProperty, value);
        }

        /// <summary>表格尺寸（antd size: large | middle | small），默认 large。</summary>
        public AntSize TableSize
        {
            get => (AntSize)GetValue(TableSizeProperty);
            set => SetValue(TableSizeProperty, value);
        }

        /// <summary>加载态：半透明遮罩 + 加载文案（antd loading）。</summary>
        public bool IsLoading
        {
            get => (bool)GetValue(IsLoadingProperty);
            set => SetValue(IsLoadingProperty, value);
        }

        /// <summary>滚动时表头吸顶（antd sticky）。DataGrid 表头分区天然吸顶。</summary>
        public bool IsStickyHeader
        {
            get => (bool)GetValue(IsStickyHeaderProperty);
            set => SetValue(IsStickyHeaderProperty, value);
        }

        /// <summary>无数据文案。</summary>
        public string EmptyText
        {
            get => (string)GetValue(EmptyTextProperty);
            set => SetValue(EmptyTextProperty, value);
        }

        /// <summary>是否显示表头（antd showHeader）。</summary>
        public bool ShowHeader
        {
            get => (bool)GetValue(ShowHeaderProperty);
            set => SetValue(ShowHeaderProperty, value);
        }

        /// <summary>是否在第一列显示联动复选框（antd rowSelection type=checkbox）。</summary>
        public bool ShowSelectionColumn
        {
            get => (bool)GetValue(ShowSelectionColumnProperty);
            set => SetValue(ShowSelectionColumnProperty, value);
        }

        /// <summary>选择列表头显示下拉箭头，悬停展开批量选择菜单。</summary>
        public bool ShowSelectionMenu
        {
            get => (bool)GetValue(ShowSelectionMenuProperty);
            set => SetValue(ShowSelectionMenuProperty, value);
        }

        /// <summary>选择菜单中的自定义项，点击时通过 SelectionMenuItemClicked 通知。</summary>
        public IEnumerable<string>? SelectionMenuItems
        {
            get => (IEnumerable<string>?)GetValue(SelectionMenuItemsProperty);
            set => SetValue(SelectionMenuItemsProperty, value);
        }

        /// <summary>选择菜单项被点击；e.Handled=true 可接管内置项行为。</summary>
        public event EventHandler<AntTableSelectionMenuItemEventArgs>? SelectionMenuItemClicked;

        /// <summary>列过滤器确定或重置。</summary>
        public event EventHandler<AntTableColumnFilterEventArgs>? ColumnFilterChanged;

        /// <summary>是否显示行展开按钮；需同时提供 RowDetailsTemplate。</summary>
        public bool ShowExpandColumn
        {
            get => (bool)GetValue(ShowExpandColumnProperty);
            set => SetValue(ShowExpandColumnProperty, value);
        }

        /// <summary>
        /// 行 / 列虚拟化（antd Table 的 virtual 属性）。
        /// <para>开启时 DataGrid 只为可视区域创建行容器，并用 Recycling 模式回收；十万行级数据滚动仍然流畅。</para>
        /// <para>English: Enables row/column virtualization with recycling containers (antd Table `virtual`).</para>
        /// </summary>
        public bool EnableVirtualization
        {
            get => (bool)GetValue(EnableVirtualizationProperty);
            set => SetValue(EnableVirtualizationProperty, value);
        }

        /// <summary>
        /// 当前已被实例化的行容器数量，用于验证虚拟化是否生效。
        /// <para>英文 / English: Number of row containers currently realized (materialized) by the panel.</para>
        /// <para>读取走视觉树里的行面板子元素计数，复杂度 O(可视行数)，十万行数据也是毫秒级。</para>
        /// </summary>
        public int RealizedRowCount => Items.Count == 0 ? 0 : CountRealizedRows();

        private int CountRealizedRows()
        {
            // 主路径：行面板（DataGridRowsPresenter : VirtualizingStackPanel）的 Children 就是已实例化行
            var presenter = FindRowsPresenter(this);
            if (presenter != null) return presenter.Children.Count;

            // 兜底：面板还没生成时按行容器查找，扫描范围限制在可视区间附近，避免十万行全量探测
            var count = 0;
            var limit = Math.Min(Items.Count, 2000);
            for (var i = 0; i < limit; i++)
            {
                if (ItemContainerGenerator.ContainerFromIndex(i) != null) count++;
            }
            return count;
        }

        private static Panel? FindRowsPresenter(DependencyObject root)
        {
            var childCount = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < childCount; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is DataGridRowsPresenter presenter) return presenter;
                var nested = FindRowsPresenter(child);
                if (nested != null) return nested;
            }
            return null;
        }

        public void SelectAllRows()
        {
            if (SelectionMode != DataGridSelectionMode.Extended) SelectionMode = DataGridSelectionMode.Extended;
            SelectionUnit = DataGridSelectionUnit.FullRow;
            foreach (var item in Items)
            {
                if (!SelectedItems.Contains(item)) SelectedItems.Add(item);
            }
        }

        public void ClearSelection() => SelectedItems.Clear();

        /// <summary>反选当前页全部行（对应 antd 的 SELECTION_INVERT）。</summary>
        public void InvertCurrentPageSelection()
        {
            if (SelectionMode != DataGridSelectionMode.Extended) SelectionMode = DataGridSelectionMode.Extended;
            SelectionUnit = DataGridSelectionUnit.FullRow;
            foreach (object item in Items)
            {
                if (SelectedItems.Contains(item)) SelectedItems.Remove(item);
                else SelectedItems.Add(item);
            }
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == IsBorderedProperty || e.Property == IsStripedProperty ||
                e.Property == TableSizeProperty || e.Property == ShowHeaderProperty)
            {
                ApplyVisualSettings();
            }
            else if (e.Property == IsLoadingProperty || e.Property == EmptyTextProperty)
            {
                UpdateStateAdorner();
            }
            else if (e.Property == ShowSelectionColumnProperty || e.Property == ShowExpandColumnProperty)
            {
                ApplySpecialColumns();
            }
        }

        private static void OnVisualSettingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntTable)d).ApplyVisualSettings();
        }

        private static void OnStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntTable)d).UpdateStateAdorner();
        }

        private static void OnSpecialColumnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntTable)d).ApplySpecialColumns();
        }

        private void ApplyVisualSettings()
        {
            if (IsBordered)
            {
                GridLinesVisibility = DataGridGridLinesVisibility.All;
                BorderThickness = new Thickness(1);
                SetThemeBrush(BorderBrushProperty, "AntBorderSecondaryBrush", Color.FromRgb(0xF0, 0xF0, 0xF0));
                SetThemeBrush(HorizontalGridLinesBrushProperty, "AntBorderSecondaryBrush", Color.FromRgb(0xF0, 0xF0, 0xF0));
                SetThemeBrush(VerticalGridLinesBrushProperty, "AntBorderSecondaryBrush", Color.FromRgb(0xF0, 0xF0, 0xF0));
            }
            else
            {
                GridLinesVisibility = DataGridGridLinesVisibility.None;
                BorderThickness = new Thickness(0);
                BorderBrush = Brushes.Transparent;
            }

            HeadersVisibility = ShowHeader ? DataGridHeadersVisibility.Column : DataGridHeadersVisibility.None;
            AlternationCount = IsStriped ? 2 : 0;

            switch (TableSize)
            {
                case AntSize.Small:
                    RowHeight = double.NaN;
                    MinRowHeight = 40;
                    ColumnHeaderHeight = 40;
                    FontSize = 13;
                    break;
                case AntSize.Middle:
                    RowHeight = double.NaN;
                    MinRowHeight = 52;
                    ColumnHeaderHeight = 48;
                    FontSize = 14;
                    break;
                default:
                    RowHeight = double.NaN;
                    MinRowHeight = 64;
                    ColumnHeaderHeight = 56;
                    FontSize = 15;
                    break;
            }
        }

        private void SetThemeBrush(DependencyProperty property, string key, Color fallback)
        {
            if (TryFindResource(key) is Brush)
            {
                SetResourceReference(property, key);
                return;
            }

            var solid = new SolidColorBrush(fallback);
            solid.Freeze();
            SetValue(property, solid);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            HookState();
            if (!_hooksAttached && Items is INotifyCollectionChanged changed)
            {
                changed.CollectionChanged += OnItemsChanged;
                _hooksAttached = true;
            }
            ApplySpecialColumns();
            UpdateStateAdorner();
            var window = Window.GetWindow(this);
            if (window != null && !ReferenceEquals(_filterWindow, window))
            {
                if (_filterWindow != null) _filterWindow.PreviewMouseDown -= OnWindowPreviewMouseDown;
                _filterWindow = window;
                _filterWindow.PreviewMouseDown += OnWindowPreviewMouseDown;
            }
        }

        protected override void OnSelectionChanged(SelectionChangedEventArgs e)
        {
            base.OnSelectionChanged(e);
            SyncHeaderCheckBox();
        }

        private void SyncHeaderCheckBox()
        {
            if (_selectionColumn == null || _syncingHeaderCheck) return;
            if (_headerCheckBox == null)
            {
                var header = FindVisualChild<DataGridColumnHeader>(this, h => ReferenceEquals(h.Column, _selectionColumn));
                _headerCheckBox = header == null ? null : FindVisualChild<CheckBox>(header, null);
            }
            if (_headerCheckBox == null) return;

            _syncingHeaderCheck = true;
            try
            {
                if (Items.Count == 0 || SelectedItems.Count == 0) _headerCheckBox.IsChecked = false;
                else if (SelectedItems.Count >= Items.Count) _headerCheckBox.IsChecked = true;
                else _headerCheckBox.IsChecked = null;
            }
            finally
            {
                _syncingHeaderCheck = false;
            }
        }

        private static T? FindVisualChild<T>(DependencyObject root, Func<T, bool>? predicate) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(root, i);
                if (child is T typed && (predicate == null || predicate(typed))) return typed;
                T? found = FindVisualChild(child, predicate);
                if (found != null) return found;
            }
            return null;
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_filterWindow != null) _filterWindow.PreviewMouseDown -= OnWindowPreviewMouseDown;
            if (_selectionMenuPopup != null) _selectionMenuPopup.IsOpen = false;
            if (_columnFilterPopup != null) _columnFilterPopup.IsOpen = false;
            if (_stateAdorner != null)
            {
                AdornerLayer.GetAdornerLayer(this)?.Remove(_stateAdorner);
                _stateAdorner = null;
            }
        }

        private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e) => UpdateStateAdorner();

        private void HookState()
        {
            if (_stateAdorner != null) return;
            var layer = AdornerLayer.GetAdornerLayer(this);
            if (layer == null) return;
            _stateAdorner = new TableStateAdorner(this);
            layer.Add(_stateAdorner);
        }

        private void UpdateStateAdorner()
        {
            if (_stateAdorner == null) HookState();
            if (_stateAdorner == null) return;
            _stateAdorner.IsHitTestVisible = IsLoading;
            _stateAdorner.InvalidateVisual();
        }

        private void OnColumnsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (_updatingSpecialColumns) return;

            if (e.NewItems != null)
            {
                foreach (DataGridColumn column in e.NewItems) ApplyColumnAppearance(column);
            }
            UpdateFrozenColumns();
        }

        private void ApplySpecialColumns()
        {
            if (_updatingSpecialColumns) return;
            _updatingSpecialColumns = true;
            try
            {
                if (_selectionMenuPopup != null) _selectionMenuPopup.IsOpen = false;
                _headerCheckBox = null;
                if (_selectionColumn != null)
                {
                    Columns.Remove(_selectionColumn);
                    _selectionColumn = null;
                }
                if (_expandColumn != null)
                {
                    Columns.Remove(_expandColumn);
                    _expandColumn = null;
                }

                if (ShowExpandColumn)
                {
                    RowDetailsVisibilityMode = DataGridRowDetailsVisibilityMode.Collapsed;
                    _expandColumn = CreateExpandColumn();
                    Columns.Insert(0, _expandColumn);
                }

                if (ShowSelectionColumn)
                {
                    SelectionMode = DataGridSelectionMode.Extended;
                    SelectionUnit = DataGridSelectionUnit.FullRow;
                    _selectionColumn = CreateSelectionColumn();
                    Columns.Insert(ShowExpandColumn ? 1 : 0, _selectionColumn);
                }
            }
            finally
            {
                _updatingSpecialColumns = false;
            }
            UpdateFrozenColumns();
            Dispatcher.BeginInvoke(new Action(SyncHeaderCheckBox), System.Windows.Threading.DispatcherPriority.Loaded);
        }

        private DataGridTemplateColumn CreateSelectionColumn()
        {
            var cell = new FrameworkElementFactory(typeof(CheckBox));
            cell.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cell.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            cell.SetValue(FrameworkElement.WidthProperty, 18d);
            cell.SetValue(FrameworkElement.HeightProperty, 18d);
            cell.SetBinding(ToggleButton.IsCheckedProperty, new Binding(nameof(DataGridRow.IsSelected))
            {
                RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(DataGridRow), 1),
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });

            FrameworkElementFactory header;
            if (ShowSelectionMenu)
            {
                var panel = new FrameworkElementFactory(typeof(StackPanel));
                panel.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
                panel.SetValue(Panel.BackgroundProperty, Brushes.Transparent);
                panel.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
                panel.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
                panel.SetValue(FrameworkElement.CursorProperty, Cursors.Hand);
                panel.AddHandler(UIElement.MouseEnterEvent, new MouseEventHandler(OnSelectionMenuHeaderEnter));
                panel.AddHandler(UIElement.MouseLeaveEvent, new MouseEventHandler(OnSelectionMenuHeaderLeave));

                var all = new FrameworkElementFactory(typeof(CheckBox));
                all.SetValue(FrameworkElement.WidthProperty, 18d);
                all.SetValue(FrameworkElement.HeightProperty, 18d);
                all.SetValue(ToggleButton.IsThreeStateProperty, true);
                all.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
                all.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
                all.AddHandler(ToggleButton.ClickEvent, new RoutedEventHandler(OnSelectAllClicked));
                panel.AppendChild(all);

                var chevron = new FrameworkElementFactory(typeof(TextBlock));
                chevron.SetValue(TextBlock.TextProperty, "⌄");
                chevron.SetValue(TextBlock.FontSizeProperty, 11d);
                chevron.SetValue(FrameworkElement.MarginProperty, new Thickness(4, 0, 0, 2));
                chevron.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
                chevron.SetResourceReference(TextBlock.ForegroundProperty, "AntTextSecondaryBrush");
                panel.AppendChild(chevron);
                header = panel;
            }
            else
            {
                header = new FrameworkElementFactory(typeof(CheckBox));
                header.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
                header.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
                header.SetValue(FrameworkElement.WidthProperty, 18d);
                header.SetValue(FrameworkElement.HeightProperty, 18d);
                header.SetValue(ToggleButton.IsThreeStateProperty, true);
                header.AddHandler(ToggleButton.ClickEvent, new RoutedEventHandler(OnSelectAllClicked));
            }

            var column = new DataGridTemplateColumn
            {
                Width = new DataGridLength(ShowSelectionMenu ? 62 : 42),
                CanUserResize = false,
                CanUserSort = false,
                CellTemplate = new DataTemplate { VisualTree = cell },
                HeaderTemplate = new DataTemplate { VisualTree = header }
            };
            ApplyCompactColumnStyles(column);
            return column;
        }

        private void ApplyCompactColumnStyles(DataGridTemplateColumn column)
        {
            var cellStyle = new Style(typeof(DataGridCell), (Style)FindResource("AntDataGridCellStyle"));
            cellStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(0)));
            cellStyle.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center));
            column.CellStyle = cellStyle;

            var headerStyle = new Style(typeof(DataGridColumnHeader), (Style)FindResource(typeof(DataGridColumnHeader)));
            headerStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(0)));
            headerStyle.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center));
            column.HeaderStyle = headerStyle;
        }

        private void OnSelectAllClicked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox box && box.IsChecked == true) SelectAllRows();
            else ClearSelection();
        }

        private void OnSelectionMenuHeaderEnter(object sender, MouseEventArgs e)
        {
            if (!ShowSelectionMenu || sender is not FrameworkElement host) return;
            EnsureSelectionMenu();
            if (_selectionMenuPopup == null || _selectionMenuList == null) return;
            _selectionMenuHost = host;
            _selectionMenuCloseTimer?.Stop();
            _selectionMenuList.ItemsSource = BuildSelectionMenuItems();
            _selectionMenuPopup.PlacementTarget = this;
            _selectionMenuPopup.Placement = PlacementMode.Relative;
            _selectionMenuPopup.HorizontalOffset = 150;
            _selectionMenuPopup.VerticalOffset = ColumnHeaderHeight + 4;
            _selectionMenuPopup.IsOpen = true;
        }

        private void OnSelectionMenuHeaderLeave(object sender, MouseEventArgs e) => ScheduleSelectionMenuClose();

        private void ScheduleSelectionMenuClose()
        {
            if (_selectionMenuCloseTimer == null) return;
            _selectionMenuCloseTimer.Stop();
            _selectionMenuCloseTimer.Start();
        }

        private void OnSelectionMenuCloseTick(object? sender, EventArgs e)
        {
            _selectionMenuCloseTimer?.Stop();
            if (_selectionMenuPopup == null) return;
            if (_selectionMenuSurface?.IsMouseOver == true || _selectionMenuHost?.IsMouseOver == true) return;
            _selectionMenuPopup.IsOpen = false;
        }

        private void EnsureSelectionMenu()
        {
            if (_selectionMenuPopup != null) return;
            _selectionMenuList = new ListBox
            {
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(0),
                Focusable = false,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                ItemContainerStyle = TryFindResource("AntMenuItemStyle") as Style
            };
            _selectionMenuList.SetResourceReference(Control.ForegroundProperty, "AntTextBrush");
            var itemTemplate = new DataTemplate();
            var label = new FrameworkElementFactory(typeof(TextBlock));
            label.SetBinding(TextBlock.TextProperty, new Binding());
            label.SetValue(TextBlock.FontSizeProperty, 14d);
            label.SetValue(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis);
            label.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            itemTemplate.VisualTree = label;
            _selectionMenuList.ItemTemplate = itemTemplate;
            _selectionMenuList.SelectionChanged += OnSelectionMenuItemChanged;

            var surface = new Border
            {
                MinWidth = 150,
                Padding = new Thickness(4),
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                Effect = new DropShadowEffect
                {
                    BlurRadius = 20,
                    ShadowDepth = 4,
                    Opacity = 0.22,
                    Color = Colors.Black
                }
            };
            surface.SetResourceReference(Border.BackgroundProperty, "AntBgElevatedBrush");
            surface.SetResourceReference(Border.BorderBrushProperty, "AntBorderSecondaryBrush");
            surface.Child = _selectionMenuList;
            surface.MouseEnter += (_, _) => _selectionMenuCloseTimer?.Stop();
            surface.MouseLeave += (_, _) => ScheduleSelectionMenuClose();
            _selectionMenuSurface = surface;

            _selectionMenuCloseTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(220)
            };
            _selectionMenuCloseTimer.Tick += OnSelectionMenuCloseTick;

            _selectionMenuPopup = new Popup
            {
                Placement = PlacementMode.Bottom,
                VerticalOffset = 4,
                AllowsTransparency = true,
                StaysOpen = true,
                PopupAnimation = PopupAnimation.Fade,
                Child = surface
            };
        }

        private IEnumerable<string> BuildSelectionMenuItems()
        {
            yield return "全选所有";
            yield return "反选当页";
            yield return "清空所有";
            if (SelectionMenuItems != null)
            {
                foreach (string item in SelectionMenuItems)
                {
                    if (!string.IsNullOrWhiteSpace(item)) yield return item;
                }
            }
        }

        private void OnSelectionMenuItemChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_selectionMenuBusy || sender is not ListBox list || list.SelectedItem is not string text) return;
            _selectionMenuBusy = true;
            try { list.SelectedIndex = -1; }
            finally { _selectionMenuBusy = false; }
            if (_selectionMenuPopup != null) _selectionMenuPopup.IsOpen = false;

            var args = new AntTableSelectionMenuItemEventArgs(text);
            SelectionMenuItemClicked?.Invoke(this, args);
            if (args.Handled) return;

            switch (text)
            {
                case "全选所有":
                    SelectAllRows();
                    break;
                case "反选当页":
                    InvertCurrentPageSelection();
                    break;
                case "清空所有":
                    ClearSelection();
                    break;
            }
        }

        private void OnColumnFilterButtonClick(object sender, RoutedEventArgs e)
        {
            var header = FindAncestor<DataGridColumnHeader>(e.OriginalSource as DependencyObject);
            if (header?.Column == null) return;
            if (GetColumnFilterItems(header.Column) == null) return;
            e.Handled = true;
            ShowColumnFilter(header.Column, header);
        }

        private void ShowColumnFilter(DataGridColumn column, DataGridColumnHeader header)
        {
            var items = GetColumnFilterItems(column)?.Where(i => !string.IsNullOrWhiteSpace(i)).Distinct().ToList();
            if (items == null || items.Count == 0) return;

            _filterColumn = column;
            _columnFilters.TryGetValue(column, out HashSet<string>? activeValues);
            var choices = new List<(string Text, CheckBox Box)>();
            var list = new StackPanel { Margin = new Thickness(2, 2, 2, 4) };
            foreach (string item in items)
            {
                var box = new CheckBox
                {
                    Content = item,
                    Height = 30,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    IsChecked = activeValues == null || activeValues.Contains(item)
                };
                box.SetResourceReference(Control.ForegroundProperty, "AntTextBrush");
                choices.Add((item, box));
                list.Children.Add(box);
            }

            var scroller = new ScrollViewer
            {
                Content = list,
                MaxHeight = 230,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            };

            var reset = new Button { Content = "重置", Height = 28, MinWidth = 64, Margin = new Thickness(0, 0, 8, 0) };
            var confirm = new Button { Content = "确定", Height = 28, MinWidth = 64 };
            var footer = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 6, 0, 0)
            };
            footer.Children.Add(reset);
            footer.Children.Add(confirm);

            var surface = new Border
            {
                Width = 190,
                Padding = new Thickness(10),
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                Effect = new DropShadowEffect
                {
                    BlurRadius = 20,
                    ShadowDepth = 4,
                    Opacity = 0.22,
                    Color = Colors.Black
                }
            };
            surface.SetResourceReference(Border.BackgroundProperty, "AntBgElevatedBrush");
            surface.SetResourceReference(Border.BorderBrushProperty, "AntBorderSecondaryBrush");
            var content = new StackPanel();
            content.Children.Add(scroller);
            content.Children.Add(footer);
            surface.Child = content;

            if (_columnFilterPopup == null)
            {
                _columnFilterPopup = new Popup
                {
                    Placement = PlacementMode.Absolute,
                    HorizontalOffset = 0,
                    VerticalOffset = 0,
                    AllowsTransparency = true,
                    StaysOpen = true,
                    PopupAnimation = PopupAnimation.Fade
                };
            }
            _columnFilterPopup.Placement = PlacementMode.Absolute;
            var headerScreen = header.PointToScreen(new Point(0, 0));
            var dpi = VisualTreeHelper.GetDpi(header);
            _columnFilterPopup.HorizontalOffset = headerScreen.X / dpi.DpiScaleX;
            _columnFilterPopup.VerticalOffset =
                (headerScreen.Y + header.ActualHeight * dpi.DpiScaleY) / dpi.DpiScaleY + 4;
            _columnFilterPopup.PlacementTarget = header;
            _columnFilterPopup.Child = surface;
            _columnFilterSurface = surface;
            _columnFilterPopup.IsOpen = true;

            reset.Click += (_, _) =>
            {
                _columnFilters.Remove(column);
                _columnFilterPopup.IsOpen = false;
                ColumnFilterChanged?.Invoke(this, new AntTableColumnFilterEventArgs(column, Array.Empty<string>(), true));
            };
            confirm.Click += (_, _) =>
            {
                var selected = choices.Where(c => c.Box.IsChecked == true).Select(c => c.Text).ToList();
                if (selected.Count >= items.Count) _columnFilters.Remove(column);
                else _columnFilters[column] = new HashSet<string>(selected);
                _columnFilterPopup.IsOpen = false;
                ColumnFilterChanged?.Invoke(this, new AntTableColumnFilterEventArgs(column, selected, false));
            };
        }

        /// <summary>读取某列当前勾选的过滤值；未启用返回空集合。</summary>
        public IReadOnlyCollection<string> GetColumnFilterValues(DataGridColumn column) =>
            _columnFilters.TryGetValue(column, out HashSet<string> set) ? set.ToList() : Array.Empty<string>();

        private DataGridTemplateColumn CreateExpandColumn()
        {
            var cell = new FrameworkElementFactory(typeof(Button));
            cell.SetValue(ContentControl.ContentProperty, "›");
            cell.SetValue(FrameworkElement.WidthProperty, 20d);
            cell.SetValue(FrameworkElement.HeightProperty, 20d);
            cell.SetValue(Control.PaddingProperty, new Thickness(0));
            cell.SetValue(Control.BorderThicknessProperty, new Thickness(0));
            cell.SetValue(Control.BackgroundProperty, Brushes.Transparent);
            cell.SetValue(Control.FontSizeProperty, 15d);
            cell.SetResourceReference(Control.ForegroundProperty, "AntTextSecondaryBrush");
            cell.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cell.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            cell.SetValue(FrameworkElement.CursorProperty, System.Windows.Input.Cursors.Hand);

            var column = new DataGridTemplateColumn
            {
                Width = new DataGridLength(44),
                CanUserResize = false,
                CanUserSort = false,
                CellTemplate = new DataTemplate { VisualTree = cell },
                HeaderTemplate = new DataTemplate()
            };
            ApplyCompactColumnStyles(column);
            return column;
        }

        private void OnWindowPreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_columnFilterPopup?.IsOpen != true) return;
            var source = e.OriginalSource as DependencyObject;
            if (source != null && _columnFilterSurface != null && _columnFilterSurface.IsAncestorOf(source)) return;
            _columnFilterPopup.IsOpen = false;
        }

        private void OnTablePreviewMouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_pendingFilterColumn == null || _pendingFilterHeader == null) return;
            var column = _pendingFilterColumn;
            var header = _pendingFilterHeader;
            _pendingFilterColumn = null;
            _pendingFilterHeader = null;
            e.Handled = true;
            // 延后一个消息周期再打开，避免本次鼠标点击把 Popup 立即关掉。
            Dispatcher.BeginInvoke(new Action(() => ShowColumnFilter(column, header)), DispatcherPriority.Input);
        }

        private void OnTablePreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_selectionMenuPopup?.IsOpen == true) _selectionMenuPopup.IsOpen = false;
            if (_columnFilterPopup?.IsOpen == true) _columnFilterPopup.IsOpen = false;

            var filterButton = FindAncestor<Button>(e.OriginalSource as DependencyObject);
            if (filterButton?.Tag as string == "AntTableFilter")
            {
                var filterHeader = FindAncestor<DataGridColumnHeader>(filterButton);
                if (filterHeader?.Column != null)
                {
                    _pendingFilterColumn = filterHeader.Column;
                    _pendingFilterHeader = filterHeader;
                    _suppressSorting = true;
                    e.Handled = true;
                    return;
                }
            }

            _pendingFilterColumn = null;
            _pendingFilterHeader = null;
            _suppressSorting = false;

            var sourceCell = FindAncestor<DataGridCell>(e.OriginalSource as DependencyObject);
            var sourceBox = FindAncestor<CheckBox>(e.OriginalSource as DependencyObject);
            if (_selectionColumn != null && sourceCell != null && sourceCell.Column == _selectionColumn && sourceBox != null)
            {
                var selectionRow = FindAncestor<DataGridRow>(sourceCell);
                if (selectionRow != null)
                {
                    // DataGrid 会先按单元格选中行、复选框再自行取反，导致一次点击再被取消；
                    // 这里直接切换行选中态，避免两次取反。
                    selectionRow.IsSelected = !selectionRow.IsSelected;
                    e.Handled = true;
                    return;
                }
            }

            if (_expandColumn == null) return;
            var cell = FindAncestor<DataGridCell>(e.OriginalSource as DependencyObject);
            if (cell == null || cell.Column != _expandColumn) return;
            var row = FindAncestor<DataGridRow>(cell);
            if (row == null) return;
            row.DetailsVisibility = row.DetailsVisibility == Visibility.Visible
                ? Visibility.Collapsed
                : Visibility.Visible;
            e.Handled = true;
        }

        private static T? FindAncestor<T>(DependencyObject? start) where T : DependencyObject
        {
            while (start != null && start is not T)
                start = VisualTreeHelper.GetParent(start);
            return start as T;
        }

        private void UpdateFrozenColumns()
        {
            if (Columns.Count == 0)
            {
                FrozenColumnCount = 0;
                return;
            }

            int count = 0;
            while (count < Columns.Count)
            {
                DataGridColumn column = Columns[count];
                bool special = column == _selectionColumn || column == _expandColumn;
                if (special || GetColumnFixed(column) == AntTableFixed.Start) count++;
                else break;
            }
            FrozenColumnCount = Math.Min(count, Columns.Count);
        }

        private static void ApplyColumnAppearance(DataGridColumn column)
        {
            if (GetColumnHidden(column))
            {
                column.Visibility = Visibility.Collapsed;
            }
            else
            {
                column.Visibility = Visibility.Visible;
                if (GetColumnFixed(column) == AntTableFixed.End)
                {
                    // WPF DataGrid 只支持左侧冻结；end 保留为声明语义。
                }
            }

            double minWidth = GetColumnMinWidth(column);
            if (minWidth > 0) column.MinWidth = minWidth;

            var align = (AntTableColumnAlign?)column.GetValue(ColumnAlignProperty);
            bool ellipsis = GetColumnEllipsis(column);

            if (align == null && !ellipsis)
            {
                column.ClearValue(DataGridColumn.CellStyleProperty);
                column.ClearValue(DataGridColumn.HeaderStyleProperty);
                if (column is DataGridTextColumn plainText) plainText.ClearValue(DataGridTextColumn.ElementStyleProperty);
                return;
            }

            var cellStyle = new Style(typeof(DataGridCell), TryFindCellBaseStyle());
            if (align != null)
            {
                cellStyle.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty, ToHorizontalAlignment(align.Value)));
            }
            column.CellStyle = cellStyle;

            if (align != null)
            {
                var headerStyle = new Style(typeof(DataGridColumnHeader), TryFindHeaderBaseStyle());
                headerStyle.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty, ToHorizontalAlignment(align.Value)));
                column.HeaderStyle = headerStyle;
            }

            if (ellipsis && column is DataGridTextColumn textColumn)
            {
                var elementStyle = new Style(typeof(TextBlock));
                elementStyle.Setters.Add(new Setter(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis));
                elementStyle.Setters.Add(new Setter(TextBlock.TextWrappingProperty, TextWrapping.NoWrap));
                textColumn.ElementStyle = elementStyle;
            }
        }

        private static Style? TryFindCellBaseStyle() =>
            Application.Current?.TryFindResource("AntDataGridCellStyle") as Style;

        private static Style? TryFindHeaderBaseStyle() =>
            Application.Current?.TryFindResource(typeof(DataGridColumnHeader)) as Style;

        private static HorizontalAlignment ToHorizontalAlignment(AntTableColumnAlign align) => align switch
        {
            AntTableColumnAlign.Center => HorizontalAlignment.Center,
            AntTableColumnAlign.Right => HorizontalAlignment.Right,
            _ => HorizontalAlignment.Left
        };

        private static void ApplyHeaderFeatures(DataGridColumn column)
        {
            bool sortable = GetColumnSorter(column);
            var filterItems = GetColumnFilterItems(column);
            if (!sortable && filterItems == null) return;

            var panel = new FrameworkElementFactory(typeof(StackPanel));
            panel.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
            panel.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);

            var label = new FrameworkElementFactory(typeof(TextBlock));
            label.SetBinding(TextBlock.TextProperty, new Binding());
            label.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            panel.AppendChild(label);

            if (sortable)
            {
                var caret = new FrameworkElementFactory(typeof(TextBlock));
                caret.SetValue(TextBlock.TextProperty, "⇅");
                caret.SetValue(TextBlock.FontSizeProperty, 11d);
                caret.SetValue(FrameworkElement.MarginProperty, new Thickness(4, 0, 0, 0));
                caret.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
                caret.SetResourceReference(TextBlock.ForegroundProperty, "AntTextTertiaryBrush");
                panel.AppendChild(caret);
            }

            if (filterItems != null)
            {
                var button = new FrameworkElementFactory(typeof(Button));
                button.SetValue(FrameworkElement.WidthProperty, 16d);
                button.SetValue(FrameworkElement.HeightProperty, 16d);
                button.SetValue(Control.PaddingProperty, new Thickness(0));
                button.SetValue(Control.BorderThicknessProperty, new Thickness(0));
                button.SetValue(Control.BackgroundProperty, Brushes.Transparent);
                button.SetValue(Control.FocusableProperty, false);
                button.SetValue(FrameworkElement.MarginProperty, new Thickness(4, 0, 0, 0));
                button.SetValue(FrameworkElement.CursorProperty, Cursors.Hand);
                button.SetValue(FrameworkElement.TagProperty, "AntTableFilter");
                button.SetValue(FrameworkElement.ToolTipProperty, "筛选");

                var funnel = new FrameworkElementFactory(typeof(Path));
                funnel.SetValue(Path.DataProperty, Geometry.Parse("M0,0 L12,0 L7,6 L7,12 L5,12 L5,6 Z"));
                funnel.SetValue(Shape.FillProperty, Brushes.Gray);
                funnel.SetValue(FrameworkElement.WidthProperty, 10d);
                funnel.SetValue(FrameworkElement.HeightProperty, 10d);
                funnel.SetValue(Path.StretchProperty, Stretch.Fill);
                funnel.SetResourceReference(Shape.FillProperty, "AntTextSecondaryBrush");
                button.AppendChild(funnel);
                panel.AppendChild(button);
            }

            column.HeaderTemplate = new DataTemplate { VisualTree = panel };
        }

        private static void OnColumnLayoutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var column = (DataGridColumn)d;
            ApplyColumnAppearance(column);
            ApplyHeaderFeatures(column);


            var ownerProperty = typeof(DataGridColumn).GetProperty("DataGridOwner",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (ownerProperty?.GetValue(column) is AntTable table) table.UpdateFrozenColumns();
        }

        public static readonly DependencyProperty ColumnAlignProperty = DependencyProperty.RegisterAttached(
            "ColumnAlign", typeof(AntTableColumnAlign?), typeof(AntTable), new FrameworkPropertyMetadata(null, OnColumnLayoutChanged));

        public static void SetColumnAlign(DataGridColumn column, AntTableColumnAlign? value) => column.SetValue(ColumnAlignProperty, value);
        public static AntTableColumnAlign? GetColumnAlign(DataGridColumn column) => (AntTableColumnAlign?)column.GetValue(ColumnAlignProperty);

        public static readonly DependencyProperty ColumnEllipsisProperty = DependencyProperty.RegisterAttached(
            "ColumnEllipsis", typeof(bool), typeof(AntTable), new FrameworkPropertyMetadata(false, OnColumnLayoutChanged));

        public static void SetColumnEllipsis(DataGridColumn column, bool value) => column.SetValue(ColumnEllipsisProperty, value);
        public static bool GetColumnEllipsis(DataGridColumn column) => (bool)column.GetValue(ColumnEllipsisProperty);

        /// <summary>列头显示排序指示（配合 DataGrid 点击列头排序）。</summary>
        public static readonly DependencyProperty ColumnSorterProperty = DependencyProperty.RegisterAttached(
            "ColumnSorter", typeof(bool), typeof(AntTable), new FrameworkPropertyMetadata(false, OnColumnLayoutChanged));

        public static void SetColumnSorter(DataGridColumn column, bool value) => column.SetValue(ColumnSorterProperty, value);
        public static bool GetColumnSorter(DataGridColumn column) => (bool)column.GetValue(ColumnSorterProperty);

        /// <summary>列过滤器候选项；设置后列头显示漏斗按钮。</summary>
        public static readonly DependencyProperty ColumnFilterItemsProperty = DependencyProperty.RegisterAttached(
            "ColumnFilterItems", typeof(IEnumerable<string>), typeof(AntTable), new FrameworkPropertyMetadata(null, OnColumnLayoutChanged));

        public static void SetColumnFilterItems(DataGridColumn column, IEnumerable<string>? value) => column.SetValue(ColumnFilterItemsProperty, value);
        public static IEnumerable<string>? GetColumnFilterItems(DataGridColumn column) => (IEnumerable<string>?)column.GetValue(ColumnFilterItemsProperty);

        public static readonly DependencyProperty ColumnHiddenProperty = DependencyProperty.RegisterAttached(
            "ColumnHidden", typeof(bool), typeof(AntTable), new FrameworkPropertyMetadata(false, OnColumnLayoutChanged));

        public static void SetColumnHidden(DataGridColumn column, bool value) => column.SetValue(ColumnHiddenProperty, value);
        public static bool GetColumnHidden(DataGridColumn column) => (bool)column.GetValue(ColumnHiddenProperty);

        public static readonly DependencyProperty ColumnFixedProperty = DependencyProperty.RegisterAttached(
            "ColumnFixed", typeof(AntTableFixed), typeof(AntTable), new FrameworkPropertyMetadata(AntTableFixed.None, OnColumnLayoutChanged));

        public static void SetColumnFixed(DataGridColumn column, AntTableFixed value) => column.SetValue(ColumnFixedProperty, value);
        public static AntTableFixed GetColumnFixed(DataGridColumn column) => (AntTableFixed)column.GetValue(ColumnFixedProperty);

        public static readonly DependencyProperty ColumnMinWidthProperty = DependencyProperty.RegisterAttached(
            "ColumnMinWidth", typeof(double), typeof(AntTable), new FrameworkPropertyMetadata(0d, OnColumnLayoutChanged));

        public static void SetColumnMinWidth(DataGridColumn column, double value) => column.SetValue(ColumnMinWidthProperty, value);
        public static double GetColumnMinWidth(DataGridColumn column) => (double)column.GetValue(ColumnMinWidthProperty);
    }

    internal sealed class TableStateAdorner : Adorner
    {
        private readonly AntTable _table;

        public TableStateAdorner(AntTable table) : base(table)
        {
            _table = table;
            IsHitTestVisible = table.IsLoading;
        }

        protected override void OnRender(DrawingContext dc)
        {
            var size = new Rect(0, 0, AdornedElement.RenderSize.Width, AdornedElement.RenderSize.Height);
            if (size.Width <= 0 || size.Height <= 0) return;

            if (_table.IsLoading)
            {
                Brush background = _table.TryFindResource("AntBgContainerBrush") as Brush ?? Brushes.White;
                dc.PushOpacity(0.78);
                dc.DrawRectangle(background, null, size);
                dc.Pop();
                DrawCentered(dc, size, "加载中…", "AntTextSecondaryBrush", Color.FromRgb(0x59, 0x59, 0x59), 14);
                return;
            }

            if (_table.Items.Count == 0 && !string.IsNullOrEmpty(_table.EmptyText))
            {
                DrawCentered(dc, size, _table.EmptyText, "AntTextTertiaryBrush", Color.FromRgb(0x8C, 0x8C, 0x8C), 14);
            }
        }

        private void DrawCentered(DrawingContext dc, Rect bounds, string text, string brushKey, Color fallback, double fontSize)
        {
            Brush brush = _table.TryFindResource(brushKey) as Brush;
            if (brush == null)
            {
                var solid = new SolidColorBrush(fallback);
                solid.Freeze();
                brush = solid;
            }

            var formatted = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface("Microsoft YaHei UI"), fontSize, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            dc.DrawText(formatted, new Point(
                (bounds.Width - formatted.Width) / 2,
                (bounds.Height - formatted.Height) / 2));
        }
    }

    /// <summary>选择菜单项点击参数；内置项可设置 Handled 接管默认行为。<para>English: WPF implementation of the antd Table Selection Menu Item Event Args component.</para></summary>
    public sealed class AntTableSelectionMenuItemEventArgs : EventArgs
    {
        public AntTableSelectionMenuItemEventArgs(string text)
        {
            Text = text;
        }
        /// <summary>文本。<para>English: Gets or sets the Text value.</para></summary>

        public string Text { get; }
        /// <summary>获取或设置 Handled。<para>English: Gets or sets the Handled value.</para></summary>

        public bool Handled { get; set; }
    }

    /// <summary>列过滤器确定/重置事件参数。<para>English: WPF implementation of the antd Table Column Filter Event Args component.</para></summary>
    public sealed class AntTableColumnFilterEventArgs : EventArgs
    {
        public AntTableColumnFilterEventArgs(DataGridColumn column, IReadOnlyList<string> selectedValues, bool isReset)
        {
            Column = column;
            SelectedValues = selectedValues;
            IsReset = isReset;
        }
        /// <summary>获取或设置 Column。<para>English: Gets or sets the Column value.</para></summary>

        public DataGridColumn Column { get; }
        /// <summary>获取或设置 SelectedValues。<para>English: Gets or sets the SelectedValues value.</para></summary>

        public IReadOnlyList<string> SelectedValues { get; }
        /// <summary>获取或设置 IsReset。<para>English: Gets or sets the IsReset value.</para></summary>

        public bool IsReset { get; }
    }
}


