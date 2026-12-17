using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>展开子级的方式：点击当前项，或鼠标移入即成。</summary>
    public enum AntCascaderExpandTrigger
    {
        Click,
        Hover
    }

    /// <summary>选中项在输入框里的显示方式：完整路径，或只显示最后一级。</summary>
    public enum AntCascaderDisplay
    {
        Full,
        Leaf
    }

    /// <summary>antd Cascader 的层级选项。<para>English: WPF implementation of the antd Cascader Option component.</para></summary>
    public class AntCascaderOption
    {
        public AntCascaderOption(string label, object? value = null, IEnumerable<AntCascaderOption>? children = null)
        {
            Label = label;
            Value = value ?? label;
            if (children != null) Children = new ObservableCollection<AntCascaderOption>(children);
        }
        /// <summary>标签文字。<para>English: Gets or sets the Label value.</para></summary>

        public string Label { get; }
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>
        public object Value { get; }
        /// <summary>获取或设置 Children。<para>English: Gets or sets the Children value.</para></summary>
        public ObservableCollection<AntCascaderOption> Children { get; } = new();
        /// <summary>获取或设置 IsEnabled。<para>English: Gets or sets the IsEnabled value.</para></summary>
        public bool IsEnabled { get; set; } = true;

        public override string ToString() => Label;
    }

    /// <summary>antd Cascader：点击输入区展开多级选项，选中叶子后回填完整路径。<para>English: WPF implementation of the antd Cascader component.</para></summary>
    public class AntCascader : Control
    {
        private FrameworkElement? _trigger;
        private Popup? _popup;
        private TextBlock? _text;
        private StackPanel? _columns;
        private Button? _clear;
        private AntIcon? _arrow;
        private Border? _searchHost;
        private TextBox? _searchBox;
        private ScrollViewer? _columnsHost;
        private ScrollViewer? _resultsHost;
        private StackPanel? _results;
        private TextBlock? _empty;
        private readonly List<AntCascaderOption> _path = new();
        private bool _syncingSearch;

        static AntCascader()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(AntCascader),
                new FrameworkPropertyMetadata(typeof(AntCascader)));
        }

        public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
            nameof(ItemsSource), typeof(IEnumerable), typeof(AntCascader),
            new PropertyMetadata(null, OnItemsChanged));

        public static readonly DependencyProperty SelectedValueProperty = DependencyProperty.Register(
            nameof(SelectedValue), typeof(object), typeof(AntCascader),
            new FrameworkPropertyMetadata(null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnSelectedValueChanged));

        private static readonly DependencyPropertyKey SelectedPathTextPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(SelectedPathText), typeof(string), typeof(AntCascader), new PropertyMetadata(string.Empty));
        public static readonly DependencyProperty SelectedPathTextProperty = SelectedPathTextPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey HasValuePropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(HasValue), typeof(bool), typeof(AntCascader), new PropertyMetadata(false));
        public static readonly DependencyProperty HasValueProperty = HasValuePropertyKey.DependencyProperty;

        public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
            nameof(Placeholder), typeof(string), typeof(AntCascader), new PropertyMetadata("请选择"));

        public static readonly DependencyProperty SeparatorProperty = DependencyProperty.Register(
            nameof(Separator), typeof(string), typeof(AntCascader), new PropertyMetadata(" / "));

        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen), typeof(bool), typeof(AntCascader),
            new FrameworkPropertyMetadata(false,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnIsOpenChanged));

        public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
            nameof(Placement), typeof(PlacementMode), typeof(AntCascader),
            new PropertyMetadata(PlacementMode.Bottom));

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size), typeof(AntSize), typeof(AntCascader), new PropertyMetadata(AntSize.Middle));

        public static readonly DependencyProperty StatusProperty = DependencyProperty.Register(
            nameof(Status), typeof(Status), typeof(AntCascader), new PropertyMetadata(Status.Default));

        public static readonly DependencyProperty VariantProperty = DependencyProperty.Register(
            nameof(Variant), typeof(AntPickerVariant), typeof(AntCascader),
            new PropertyMetadata(AntPickerVariant.Outlined));

        public static readonly DependencyProperty AllowClearProperty = DependencyProperty.Register(
            nameof(AllowClear), typeof(bool), typeof(AntCascader),
            new PropertyMetadata(true, OnAllowClearChanged));

        public static readonly DependencyProperty ExpandTriggerProperty = DependencyProperty.Register(
            nameof(ExpandTrigger), typeof(AntCascaderExpandTrigger), typeof(AntCascader),
            new PropertyMetadata(AntCascaderExpandTrigger.Click));

        public static readonly DependencyProperty ChangeOnSelectProperty = DependencyProperty.Register(
            nameof(ChangeOnSelect), typeof(bool), typeof(AntCascader), new PropertyMetadata(false));

        public static readonly DependencyProperty DisplayModeProperty = DependencyProperty.Register(
            nameof(DisplayMode), typeof(AntCascaderDisplay), typeof(AntCascader),
            new PropertyMetadata(AntCascaderDisplay.Full, OnDisplayModeChanged));

        public static readonly DependencyProperty ShowSearchProperty = DependencyProperty.Register(
            nameof(ShowSearch), typeof(bool), typeof(AntCascader),
            new PropertyMetadata(false, OnShowSearchChanged));

        public static readonly DependencyProperty ColumnWidthProperty = DependencyProperty.Register(
            nameof(ColumnWidth), typeof(double), typeof(AntCascader), new PropertyMetadata(156.0));

        public static readonly DependencyProperty PopupMaxHeightProperty = DependencyProperty.Register(
            nameof(PopupMaxHeight), typeof(double), typeof(AntCascader), new PropertyMetadata(300.0));
        /// <summary>数据源。<para>English: Gets or sets the ItemsSource value.</para></summary>

        public IEnumerable? ItemsSource
        {
            get => (IEnumerable?)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }
        /// <summary>获取或设置 SelectedValue。<para>English: Gets or sets the SelectedValue value.</para></summary>

        public object? SelectedValue
        {
            get => GetValue(SelectedValueProperty);
            set => SetValue(SelectedValueProperty, value);
        }

        public string SelectedPathText => (string)GetValue(SelectedPathTextProperty);

        public bool HasValue => (bool)GetValue(HasValueProperty);
        /// <summary>占位文字。<para>English: Gets or sets the Placeholder value.</para></summary>

        public string Placeholder
        {
            get => (string)GetValue(PlaceholderProperty);
            set => SetValue(PlaceholderProperty, value);
        }
        /// <summary>分隔符。<para>English: Gets or sets the Separator value.</para></summary>

        public string Separator
        {
            get => (string)GetValue(SeparatorProperty);
            set => SetValue(SeparatorProperty, value);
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
        /// <summary>尺寸。<para>English: Gets or sets the Size value.</para></summary>

        public AntSize Size
        {
            get => (AntSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }
        /// <summary>状态。<para>English: Gets or sets the Status value.</para></summary>

        public Status Status
        {
            get => (Status)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }
        /// <summary>获取或设置 Variant。<para>English: Gets or sets the Variant value.</para></summary>

        public AntPickerVariant Variant
        {
            get => (AntPickerVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }
        /// <summary>是否允许清除。<para>English: Gets or sets the AllowClear value.</para></summary>

        public bool AllowClear
        {
            get => (bool)GetValue(AllowClearProperty);
            set => SetValue(AllowClearProperty, value);
        }
        /// <summary>获取或设置 ExpandTrigger。<para>English: Gets or sets the ExpandTrigger value.</para></summary>

        public AntCascaderExpandTrigger ExpandTrigger
        {
            get => (AntCascaderExpandTrigger)GetValue(ExpandTriggerProperty);
            set => SetValue(ExpandTriggerProperty, value);
        }
        /// <summary>获取或设置 ChangeOnSelect。<para>English: Gets or sets the ChangeOnSelect value.</para></summary>

        public bool ChangeOnSelect
        {
            get => (bool)GetValue(ChangeOnSelectProperty);
            set => SetValue(ChangeOnSelectProperty, value);
        }
        /// <summary>获取或设置 DisplayMode。<para>English: Gets or sets the DisplayMode value.</para></summary>

        public AntCascaderDisplay DisplayMode
        {
            get => (AntCascaderDisplay)GetValue(DisplayModeProperty);
            set => SetValue(DisplayModeProperty, value);
        }
        /// <summary>是否可搜索。<para>English: Gets or sets the ShowSearch value.</para></summary>

        public bool ShowSearch
        {
            get => (bool)GetValue(ShowSearchProperty);
            set => SetValue(ShowSearchProperty, value);
        }
        /// <summary>获取或设置 ColumnWidth。<para>English: Gets or sets the ColumnWidth value.</para></summary>

        public double ColumnWidth
        {
            get => (double)GetValue(ColumnWidthProperty);
            set => SetValue(ColumnWidthProperty, value);
        }
        /// <summary>获取或设置 PopupMaxHeight。<para>English: Gets or sets the PopupMaxHeight value.</para></summary>

        public double PopupMaxHeight
        {
            get => (double)GetValue(PopupMaxHeightProperty);
            set => SetValue(PopupMaxHeightProperty, value);
        }

        private static void OnItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var cascader = (AntCascader)d;
            cascader._path.Clear();
            cascader.UpdateText();
        }

        private static void OnSelectedValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var cascader = (AntCascader)d;
            cascader.UpdateText();
            if (cascader.IsOpen) cascader.RestorePath();
        }

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var cascader = (AntCascader)d;
            if ((bool)e.NewValue)
            {
                cascader.RestorePath();
                cascader.ResetSearch();
                cascader.BuildColumns();
            }
            else
            {
                cascader.ResetSearch();
            }
        }

        private static void OnAllowClearChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntCascader)d).UpdateClearButton();
        }

        private static void OnDisplayModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntCascader)d).UpdateText();
        }

        private static void OnShowSearchChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var cascader = (AntCascader)d;
            if (cascader._searchHost != null)
                cascader._searchHost.Visibility = (bool)e.NewValue ? Visibility.Visible : Visibility.Collapsed;
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_trigger != null) _trigger.PreviewMouseLeftButtonUp -= OnTriggerClick;
            if (_popup != null) _popup.Closed -= OnPopupClosed;
            if (_clear != null) _clear.Click -= OnClearClick;
            if (_searchBox != null) _searchBox.TextChanged -= OnSearchTextChanged;
            if (_searchBox != null) _searchBox.PreviewKeyDown -= OnSearchKeyDown;

            _trigger = GetTemplateChild("PART_Trigger") as FrameworkElement;
            _popup = GetTemplateChild("PART_Popup") as Popup;
            _text = GetTemplateChild("PART_Text") as TextBlock;
            _columns = GetTemplateChild("PART_Columns") as StackPanel;
            _clear = GetTemplateChild("PART_Clear") as Button;
            _arrow = GetTemplateChild("PART_Arrow") as AntIcon;
            _searchHost = GetTemplateChild("PART_SearchHost") as Border;
            _searchBox = GetTemplateChild("PART_SearchBox") as TextBox;
            _columnsHost = GetTemplateChild("PART_ColumnsHost") as ScrollViewer;
            _resultsHost = GetTemplateChild("PART_ResultsHost") as ScrollViewer;
            _results = GetTemplateChild("PART_Results") as StackPanel;
            _empty = GetTemplateChild("PART_Empty") as TextBlock;

            if (_trigger != null) _trigger.PreviewMouseLeftButtonUp += OnTriggerClick;
            if (_popup != null) _popup.Closed += OnPopupClosed;
            if (_clear != null) _clear.Click += OnClearClick;
            if (_searchBox != null) _searchBox.TextChanged += OnSearchTextChanged;
            if (_searchBox != null) _searchBox.PreviewKeyDown += OnSearchKeyDown;

            if (_searchHost != null)
                _searchHost.Visibility = ShowSearch ? Visibility.Visible : Visibility.Collapsed;

            UpdateText();
            UpdateClearButton();
        }

        private static bool IsInside(object? source, FrameworkElement? host)
        {
            var node = source as DependencyObject;
            while (node != null)
            {
                if (ReferenceEquals(node, host)) return true;
                node = node is Visual or System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(node)
                    : LogicalTreeHelper.GetParent(node);
            }
            return false;
        }

        private void OnTriggerClick(object sender, MouseButtonEventArgs e)
        {
            if (IsInside(e.OriginalSource, _clear)) return;
            e.Handled = true;
            IsOpen = !IsOpen;
        }

        private void OnClearClick(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            IsOpen = false;
            _path.Clear();
            SetValue(SelectedPathTextPropertyKey, string.Empty);
            SelectedValue = null;
            UpdateText();
        }

        private void OnPopupClosed(object? sender, EventArgs e)
        {
            if (IsOpen) IsOpen = false;
        }

        private List<AntCascaderOption> Roots() =>
            ItemsSource?.Cast<AntCascaderOption>().ToList() ?? new List<AntCascaderOption>();

        private void RestorePath()
        {
            _path.Clear();
            if (SelectedValue == null) return;

            if (FindPath(Roots(), SelectedValue, _path)) return;
            _path.Clear();
        }

        private static bool FindPath(IEnumerable<AntCascaderOption> options, object value, List<AntCascaderOption> path)
        {
            foreach (var option in options)
            {
                path.Add(option);
                if (Equals(option.Value, value)) return true;
                if (option.Children.Count > 0 && FindPath(option.Children, value, path)) return true;
                path.RemoveAt(path.Count - 1);
            }
            return false;
        }

        private static AntCascaderOption? FindParent(IEnumerable<AntCascaderOption> options, AntCascaderOption target)
        {
            foreach (var option in options)
            {
                if (option.Children.Contains(target)) return option;
                var parent = FindParent(option.Children, target);
                if (parent != null) return parent;
            }
            return null;
        }

        private void BuildColumns()
        {
            if (_columns == null) return;
            _columns.Children.Clear();

            AddColumn(Roots(), null);

            for (var i = 0; i < _path.Count; i++)
            {
                // 末级没有子级就不再补一列空面板
                if (_path[i].Children.Count == 0) break;
                AddColumn(_path[i].Children, _path[i]);
            }

            ShowColumnsView();
            ScrollLastColumnIntoView();
        }

        private void ScrollLastColumnIntoView()
        {
            if (_columns == null || _columns.Children.Count == 0) return;
            var last = _columns.Children[_columns.Children.Count - 1] as FrameworkElement;
            if (last == null) return;
            Dispatcher.BeginInvoke(
                new Action(() => last.BringIntoView()),
                DispatcherPriority.Background);
        }

        private void AddColumn(IEnumerable<AntCascaderOption> options, AntCascaderOption? parent)
        {
            if (_columns == null) return;

            var panel = new StackPanel
            {
                Width = ColumnWidth,
                Margin = new Thickness(0, 0, parent == null ? 4 : 0, 0)
            };

            foreach (var option in options)
            {
                var selected = _path.Contains(option);
                var content = new Grid();
                content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                content.Children.Add(new TextBlock
                {
                    Text = option.Label,
                    TextTrimming = TextTrimming.CharacterEllipsis
                });
                if (option.Children.Count > 0)
                {
                    var arrow = new TextBlock
                    {
                        Text = "›",
                        Margin = new Thickness(10, 0, 0, 0),
                        Foreground = TryFindResource("AntTextTertiaryBrush") as Brush ?? Brushes.Gray
                    };
                    Grid.SetColumn(arrow, 1);
                    content.Children.Add(arrow);
                }

                var button = new Button
                {
                    Content = content,
                    Tag = option,
                    Style = TryFindResource("AntCascaderItemStyle") as Style,
                    IsEnabled = option.IsEnabled
                };

                if (selected)
                {
                    button.Background = TryFindResource("AntPrimaryBgBrush") as Brush;
                    button.Foreground = TryFindResource("AntPrimaryBrush") as Brush;
                }

                button.Click += OnOptionClick;
                if (ExpandTrigger == AntCascaderExpandTrigger.Hover)
                    button.MouseEnter += OnOptionHover;
                panel.Children.Add(button);
            }

            _columns.Children.Add(panel);
        }

        private void OnOptionHover(object sender, MouseEventArgs e)
        {
            if (ExpandTrigger != AntCascaderExpandTrigger.Hover) return;
            if (sender is not Button { Tag: AntCascaderOption option }) return;
            if (option.Children.Count == 0 || _path.Contains(option)) return;
            SelectOption(option);
        }

        private void OnOptionClick(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { Tag: AntCascaderOption option }) return;
            SelectOption(option);
        }

        /// <summary>把选项设为当前路径终点；叶子或开启 ChangeOnSelect 时写回值。</summary>
        private void SelectOption(AntCascaderOption option)
        {
            var index = _path.IndexOf(option);
            if (index >= 0)
            {
                _path.RemoveRange(index + 1, _path.Count - index - 1);
            }
            else
            {
                var parent = FindParent(Roots(), option);
                if (parent == null)
                {
                    _path.Clear();
                    _path.Add(option);
                }
                else
                {
                    var parentIndex = _path.IndexOf(parent);
                    if (parentIndex >= 0)
                    {
                        _path.RemoveRange(parentIndex + 1, _path.Count - parentIndex - 1);
                        _path.Add(option);
                    }
                    else
                    {
                        _path.Clear();
                        _path.Add(option);
                    }
                }
            }

            var isLeaf = option.Children.Count == 0;
            if (isLeaf || ChangeOnSelect)
            {
                SelectedValue = option.Value;
                SetValue(SelectedPathTextPropertyKey, string.Join(Separator, _path.Select(o => o.Label)));
                UpdateText();
                if (isLeaf)
                {
                    IsOpen = false;
                    return;
                }
            }

            BuildColumns();
        }

        private void UpdateText()
        {
            SetValue(HasValuePropertyKey, SelectedValue != null);

            if (_text == null) return;

            var path = BuildPathFromValue();
            if (path.Count > 0)
            {
                var shown = DisplayMode == AntCascaderDisplay.Leaf
                    ? new[] { path[path.Count - 1].Label }
                    : path.Select(o => o.Label);
                _text.Text = string.Join(Separator, shown);
                _text.Foreground = TryFindResource("AntTextBrush") as Brush ?? Brushes.Black;
                SetValue(SelectedPathTextPropertyKey, string.Join(Separator, path.Select(o => o.Label)));
            }
            else
            {
                _text.Text = Placeholder;
                _text.Foreground = TryFindResource("AntTextTertiaryBrush") as Brush ?? Brushes.Gray;
                SetValue(SelectedPathTextPropertyKey, string.Empty);
            }

            UpdateClearButton();
        }

        private void UpdateClearButton()
        {
            var show = AllowClear && HasValue;
            if (_clear != null)
                _clear.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
            if (_arrow != null)
                _arrow.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
        }

        private List<AntCascaderOption> BuildPathFromValue()
        {
            var path = new List<AntCascaderOption>();
            if (SelectedValue == null) return path;
            return FindPath(Roots(), SelectedValue, path) ? path : new List<AntCascaderOption>();
        }

        // ---- 搜索 ----

        private void ResetSearch()
        {
            if (_searchBox == null) return;
            _syncingSearch = true;
            _searchBox.Text = string.Empty;
            _syncingSearch = false;
            ShowColumnsView();
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_syncingSearch) return;
            RenderSearchResults(_searchBox?.Text ?? string.Empty);
        }

        private void OnSearchKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                IsOpen = false;
                e.Handled = true;
            }
        }

        private void ShowColumnsView()
        {
            if (_columnsHost != null) _columnsHost.Visibility = Visibility.Visible;
            if (_resultsHost != null) _resultsHost.Visibility = Visibility.Collapsed;
        }

        private void ShowResultsView()
        {
            if (_columnsHost != null) _columnsHost.Visibility = Visibility.Collapsed;
            if (_resultsHost != null) _resultsHost.Visibility = Visibility.Visible;
        }

        private void RenderSearchResults(string query)
        {
            if (_results == null) return;
            _results.Children.Clear();

            query = query.Trim();
            if (query.Length == 0)
            {
                ShowColumnsView();
                return;
            }

            ShowResultsView();

            var matches = new List<List<AntCascaderOption>>();
            CollectMatches(Roots(), new List<AntCascaderOption>(), query, matches);

            foreach (var path in matches.Take(60))
            {
                var label = string.Join(Separator, path.Select(o => o.Label));
                var button = new Button
                {
                    Content = new TextBlock
                    {
                        Text = label,
                        TextTrimming = TextTrimming.CharacterEllipsis,
                        Foreground = TryFindResource("AntTextBrush") as Brush ?? Brushes.Black
                    },
                    HorizontalContentAlignment = HorizontalAlignment.Stretch,
                    Style = TryFindResource("AntCascaderItemStyle") as Style,
                    Width = Math.Max(200, ColumnWidth * 2)
                };
                var captured = path;
                button.Click += (_, _) =>
                {
                    _path.Clear();
                    _path.AddRange(captured);
                    SelectedValue = captured[captured.Count - 1].Value;
                    SetValue(SelectedPathTextPropertyKey, string.Join(Separator, _path.Select(o => o.Label)));
                    UpdateText();
                    IsOpen = false;
                };
                _results.Children.Add(button);
            }

            if (_empty != null)
                _empty.Visibility = matches.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void CollectMatches(
            IEnumerable<AntCascaderOption> options,
            List<AntCascaderOption> prefix,
            string query,
            List<List<AntCascaderOption>> matches)
        {
            foreach (var option in options)
            {
                prefix.Add(option);
                var leaf = option.Children.Count == 0;
                var hit = option.Label.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
                var selectable = leaf || ChangeOnSelect;
                if (selectable && (hit || prefix.Any(o => o.Label.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0)))
                    matches.Add(new List<AntCascaderOption>(prefix));

                if (!leaf) CollectMatches(option.Children, prefix, query, matches);
                prefix.RemoveAt(prefix.Count - 1);
            }
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == SeparatorProperty) UpdateText();
        }
    }
}
