using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>antd DatePicker 的取值粒度。</summary>
    public enum AntDatePickerType
    {
        /// <summary>按天，面板是月历。</summary>
        Date,

        /// <summary>按周，面板列出当月各周。</summary>
        Week,

        /// <summary>按月，面板是 12 个月。</summary>
        Month,

        /// <summary>按季度，面板是 Q1–Q4。</summary>
        Quarter,

        /// <summary>按年，面板是 12 年一屏。</summary>
        Year
    }

    /// <summary>antd 5 的输入框外观：描边 / 填充 / 无边框。</summary>
    public enum AntPickerVariant
    {
        /// <summary>默认，带 1px 描边。</summary>
        Outlined,

        /// <summary>灰底、无描边，常用于表格或工具栏。</summary>
        Filled,

        /// <summary>完全无边框，和背景融为一体。</summary>
        Borderless
    }

    /// <summary>
    /// 面板右侧的「时 / 分 / 秒」三列滚轮，供带时间的日期控件共用。</summary>
    /// 三列都是 ListBox，选中项填主色；外部通过 <see cref="Value"/> 读写。
    /// </summary>
    internal sealed class AntTimeSpinner
    {
        private readonly ListBox _hour;
        private readonly ListBox _minute;
        private readonly ListBox _second;
        private readonly TextBlock _preview;
        private readonly Grid _columns;
        private readonly ColumnDefinition _secondColumn;
        private bool _showSeconds = true;
        private bool _syncing;

        public event EventHandler? ValueChanged;

        public AntTimeSpinner(FrameworkElement owner)
        {
            var itemStyle = owner.TryFindResource("AntTimeItemStyle") as Style;
            var listStyle = owner.TryFindResource("AntTimeListStyle") as Style;
            _hour = CreateList(24, itemStyle, listStyle);
            _minute = CreateList(60, itemStyle, listStyle);
            _second = CreateList(60, itemStyle, listStyle);

            _preview = new TextBlock
            {
                Text = "00:00:00",
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = owner.TryFindResource("AntTextHeadingBrush") as Brush ?? Brushes.Black,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 2, 0, 6)
            };

            var columns = new Grid();
            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(40) });
            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(40) });
            var secondColumn = new ColumnDefinition { Width = new GridLength(40) };
            columns.ColumnDefinitions.Add(secondColumn);
            _columns = columns;
            _secondColumn = secondColumn;
            Grid.SetColumn(_hour, 0);
            Grid.SetColumn(_minute, 1);
            Grid.SetColumn(_second, 2);
            columns.Children.Add(_hour);
            columns.Children.Add(_minute);
            columns.Children.Add(_second);

            Root = new StackPanel();
            Root.Children.Add(_preview);
            Root.Children.Add(columns);

            _hour.SelectionChanged += OnSelectionChanged;
            _minute.SelectionChanged += OnSelectionChanged;
            _second.SelectionChanged += OnSelectionChanged;
        }
        /// <summary>获取或设置 Root。<para>English: Gets or sets the Root value.</para></summary>

        public StackPanel Root { get; }
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>

        public TimeSpan Value
        {
            get => new(_hour.SelectedIndex < 0 ? 0 : _hour.SelectedIndex,
                       _minute.SelectedIndex < 0 ? 0 : _minute.SelectedIndex,
                       _second.SelectedIndex < 0 ? 0 : _second.SelectedIndex);
            set
            {
                _syncing = true;
                _hour.SelectedIndex = value.Hours;
                _minute.SelectedIndex = value.Minutes;
                _second.SelectedIndex = value.Seconds;
                _syncing = false;
                ScrollSelectedIntoView();
                UpdatePreview();
            }
        }

        /// <summary>是否显示秒列。关掉后只保留「时 / 分」，面板宽度也会相应收窄。</summary>
        public bool ShowSeconds
        {
            get => _showSeconds;
            set
            {
                if (_showSeconds == value) return;
                _showSeconds = value;
                _second.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
                _secondColumn.Width = new GridLength(value ? 40 : 0);
                UpdatePreview();
            }
        }

        /// <summary>时间区域占用的宽度：三列 132+padding10+margin12=154，两列 88+22=110。</summary>
        public double PanelWidth => _showSeconds ? 140 : 100;

        private void UpdatePreview()
        {
            var value = Value;
            _preview.Text = _showSeconds
                ? $"{value.Hours:00}:{value.Minutes:00}:{value.Seconds:00}"
                : $"{value.Hours:00}:{value.Minutes:00}";
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_syncing) return;
            ScrollSelectedIntoView();
            UpdatePreview();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }

        private void ScrollSelectedIntoView()
        {
            foreach (var (list, index) in new[] { (_hour, _hour.SelectedIndex), (_minute, _minute.SelectedIndex), (_second, _second.SelectedIndex) })
            {
                if (list.Items.Count == 0) continue;
                list.ScrollIntoView(list.Items[Math.Max(0, Math.Min(index, list.Items.Count - 1))]);
            }
        }

        private static ListBox CreateList(int count, Style? itemStyle, Style? listStyle)
        {
            var list = new ListBox
            {
                Width = 40,
                Height = 196,
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent,
                Focusable = false,
                ItemContainerStyle = itemStyle,
                Style = listStyle
            };
            ScrollViewer.SetVerticalScrollBarVisibility(list, ScrollBarVisibility.Hidden);
            ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled);
            for (var i = 0; i < count; i++) list.Items.Add(i.ToString("00"));
            return list;
        }
    }

    /// <summary>antd DatePicker：展开面板按 Picker 取日期 / 周 / 月份 / 季度 / 年份，支持范围与“今天”。<para>English: WPF implementation of the antd Date Picker component.</para></summary>
    public class AntDatePicker : Control
    {
        private FrameworkElement? _trigger;
        private Popup? _popup;
        private Button? _clear;
        private TextBlock? _text;
        private TextBlock? _title;
        private UniformGrid? _weekHead;
        private UniformGrid? _days;
        private Grid? _weekGrid;
        private FrameworkElement? _host;
        private Border? _timePanel;
        private Border? _footer;
        private AntTimeSpinner? _spinner;
        private DateTime? _pending;
        private bool _building;
        private readonly List<WeekRow> _weekRows = new();
        private DateTime _cursor = new(DateTime.Today.Year, DateTime.Today.Month, 1);
        private ScrollViewer? _scrollHost;
        private int _generation;

        static AntDatePicker()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(AntDatePicker),
                new FrameworkPropertyMetadata(typeof(AntDatePicker)));
        }

        public static readonly DependencyProperty SelectedDateProperty = DependencyProperty.Register(
            nameof(SelectedDate), typeof(DateTime?), typeof(AntDatePicker),
            new FrameworkPropertyMetadata(null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnSelectedDateChanged));

        public static readonly DependencyProperty PickerProperty = DependencyProperty.Register(
            nameof(Picker), typeof(AntDatePickerType), typeof(AntDatePicker),
            new PropertyMetadata(AntDatePickerType.Date, OnPickerChanged));

        public static readonly DependencyProperty FormatProperty = DependencyProperty.Register(
            nameof(Format), typeof(string), typeof(AntDatePicker),
            new PropertyMetadata(null, OnFormatChanged));

        public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
            nameof(Placeholder), typeof(string), typeof(AntDatePicker),
            new PropertyMetadata("请选择日期", OnFormatChanged));

        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen), typeof(bool), typeof(AntDatePicker),
            new FrameworkPropertyMetadata(false,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnIsOpenChanged));

        public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
            nameof(Placement), typeof(PlacementMode), typeof(AntDatePicker),
            new PropertyMetadata(PlacementMode.Bottom));

        public static readonly DependencyProperty MinDateProperty = DependencyProperty.Register(
            nameof(MinDate), typeof(DateTime?), typeof(AntDatePicker),
            new PropertyMetadata(null, OnRangeChanged));

        public static readonly DependencyProperty MaxDateProperty = DependencyProperty.Register(
            nameof(MaxDate), typeof(DateTime?), typeof(AntDatePicker),
            new PropertyMetadata(null, OnRangeChanged));

        public static readonly DependencyProperty ShowTimeProperty = DependencyProperty.Register(
            nameof(ShowTime), typeof(bool), typeof(AntDatePicker),
            new PropertyMetadata(false, OnShowTimeChanged));

        public static readonly DependencyProperty ShowSecondsProperty = DependencyProperty.Register(
            nameof(ShowSeconds), typeof(bool), typeof(AntDatePicker),
            new PropertyMetadata(true, OnShowSecondsChanged));

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size), typeof(AntSize), typeof(AntDatePicker),
            new PropertyMetadata(AntSize.Middle));

        public static readonly DependencyProperty StatusProperty = DependencyProperty.Register(
            nameof(Status), typeof(Status), typeof(AntDatePicker),
            new PropertyMetadata(Status.Default));

        public static readonly DependencyProperty VariantProperty = DependencyProperty.Register(
            nameof(Variant), typeof(AntPickerVariant), typeof(AntDatePicker),
            new PropertyMetadata(AntPickerVariant.Outlined));

        public static readonly DependencyProperty AllowClearProperty = DependencyProperty.Register(
            nameof(AllowClear), typeof(bool), typeof(AntDatePicker),
            new PropertyMetadata(true, OnAllowClearChanged));

        public static readonly DependencyProperty ShowTodayProperty = DependencyProperty.Register(
            nameof(ShowToday), typeof(bool), typeof(AntDatePicker),
            new PropertyMetadata(true, OnFormatChanged));
        /// <summary>选中日期。<para>English: Gets or sets the SelectedDate value.</para></summary>

        public DateTime? SelectedDate
        {
            get => (DateTime?)GetValue(SelectedDateProperty);
            set => SetValue(SelectedDateProperty, value);
        }
        /// <summary>获取或设置 ShowTime。<para>English: Gets or sets the ShowTime value.</para></summary>

        public bool ShowTime
        {
            get => (bool)GetValue(ShowTimeProperty);
            set => SetValue(ShowTimeProperty, value);
        }

        /// <summary>带时间时是否连秒一起选；False 时只有「时 / 分」，取值秒数为 0。</summary>
        public bool ShowSeconds
        {
            get => (bool)GetValue(ShowSecondsProperty);
            set => SetValue(ShowSecondsProperty, value);
        }

        /// <summary>控件尺寸：小 24 / 中 32 / 大 40。</summary>
        public AntSize Size
        {
            get => (AntSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        /// <summary>校验状态，只影响触发框描边颜色。</summary>
        public Status Status
        {
            get => (Status)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        /// <summary>外观：描边 / 填充 / 无边框。</summary>
        public AntPickerVariant Variant
        {
            get => (AntPickerVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        /// <summary>有值时是否显示清除按钮。</summary>
        public bool AllowClear
        {
            get => (bool)GetValue(AllowClearProperty);
            set => SetValue(AllowClearProperty, value);
        }

        /// <summary>面板底部是否显示「今天」快捷按钮。</summary>
        public bool ShowToday
        {
            get => (bool)GetValue(ShowTodayProperty);
            set => SetValue(ShowTodayProperty, value);
        }
        /// <summary>获取或设置 Picker。<para>English: Gets or sets the Picker value.</para></summary>

        public AntDatePickerType Picker
        {
            get => (AntDatePickerType)GetValue(PickerProperty);
            set => SetValue(PickerProperty, value);
        }
        /// <summary>显示格式。<para>English: Gets or sets the Format value.</para></summary>

        public string Format
        {
            get => (string)GetValue(FormatProperty);
            set => SetValue(FormatProperty, value);
        }
        /// <summary>占位文字。<para>English: Gets or sets the Placeholder value.</para></summary>

        public string Placeholder
        {
            get => (string)GetValue(PlaceholderProperty);
            set => SetValue(PlaceholderProperty, value);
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
        /// <summary>获取或设置 MinDate。<para>English: Gets or sets the MinDate value.</para></summary>

        public DateTime? MinDate
        {
            get => (DateTime?)GetValue(MinDateProperty);
            set => SetValue(MinDateProperty, value);
        }
        /// <summary>获取或设置 MaxDate。<para>English: Gets or sets the MaxDate value.</para></summary>

        public DateTime? MaxDate
        {
            get => (DateTime?)GetValue(MaxDateProperty);
            set => SetValue(MaxDateProperty, value);
        }

        private static void OnSelectedDateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (AntDatePicker)d;
            picker.UpdateText();
            if (picker.TimeActive)
            {
                picker._pending = picker.SelectedDate;
                if (picker._spinner != null)
                    picker._spinner.Value = picker.SelectedDate?.TimeOfDay ?? TimeSpan.Zero;
            }

            if (picker.IsOpen)
            {
                picker.ResetCursor();
                picker.BuildPanel();
            }
        }

        private static void OnPickerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (AntDatePicker)d;
            picker.UpdateText();
            picker.ResetCursor();
            picker.BuildPanel();
        }
        private static void OnFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntDatePicker)d).UpdateText();

        private static void OnShowTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (AntDatePicker)d;
            picker.UpdateText();
            picker.ApplyTimeLayout();
            if (picker.IsOpen) picker.BuildPanel();
        }

        private static void OnShowSecondsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (AntDatePicker)d;
            picker.UpdateText();
            picker.ApplyTimeLayout();
            if (picker.IsOpen) picker.BuildPanel();
        }

        private static void OnAllowClearChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntDatePicker)d).UpdateText();

        private static void OnRangeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (AntDatePicker)d;
            if (picker.IsOpen) picker.BuildPanel();
        }

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (AntDatePicker)d;
            if ((bool)e.NewValue)
            {
                picker.ResetCursor();
                picker._pending = picker.TimeActive ? picker.SelectedDate ?? DateTime.Today.Date : (DateTime?)null;
                if (picker._spinner != null)
                    picker._spinner.Value = picker._pending?.TimeOfDay ?? TimeSpan.Zero;
                picker.BuildPanel();
                picker.AttachScrollHost();
            }
            else
            {
                picker.DetachScrollHost();
            }
        }

        // 页面滚动时 Popup 不会自己移动，挂在祖先 ScrollViewer 上重算位置
        private void AttachScrollHost()
        {
            DetachScrollHost();
            DependencyObject? node = this;
            while (node != null && node is not ScrollViewer) node = VisualTreeHelper.GetParent(node);
            if (node is ScrollViewer viewer)
            {
                _scrollHost = viewer;
                viewer.ScrollChanged += OnHostScrollChanged;
            }
        }

        private void DetachScrollHost()
        {
            if (_scrollHost == null) return;
            _scrollHost.ScrollChanged -= OnHostScrollChanged;
            _scrollHost = null;
        }

        private void OnHostScrollChanged(object? sender, ScrollChangedEventArgs e)
        {
            if (!IsOpen || _popup == null) return;
            var offset = _popup.HorizontalOffset;
            _popup.HorizontalOffset = offset + 0.1;
            _popup.HorizontalOffset = offset;
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_trigger != null) _trigger.PreviewMouseLeftButtonUp -= OnTriggerClick;
            if (_popup != null) _popup.Closed -= OnPopupClosed;
            if (_clear != null) _clear.Click -= OnClearClick;
            _trigger = GetTemplateChild("PART_Trigger") as FrameworkElement;
            _popup = GetTemplateChild("PART_Popup") as Popup;
            _clear = GetTemplateChild("PART_Clear") as Button;
            _text = GetTemplateChild("PART_Text") as TextBlock;
            _title = GetTemplateChild("PART_Month") as TextBlock;
            _weekHead = GetTemplateChild("PART_WeekHead") as UniformGrid;
            _days = GetTemplateChild("PART_Days") as UniformGrid;
            _weekGrid = GetTemplateChild("PART_Week") as Grid;
            _host = GetTemplateChild("PART_Host") as FrameworkElement;
            _timePanel = GetTemplateChild("PART_TimePanel") as Border;
            _footer = GetTemplateChild("PART_Footer") as Border;
            if (_timePanel != null && _spinner == null)
            {
                if (_timePanel.Child is Panel host)
                {
                    _spinner = new AntTimeSpinner(this);
                    _spinner.ValueChanged += (_, _) =>
                    {
                        if (_pending is { } pending) _pending = pending.Date + _spinner.Value;
                    };
                    host.Children.Add(_spinner.Root);
                }
            }

            if (GetTemplateChild("PART_Ok") is Button ok)
            {
                ok.Click += (_, _) =>
                {
                    if (ShowTime && _pending is { } value)
                    {
                        SelectedDate = value;
                        _pending = null;
                    }

                    IsOpen = false;
                };
            }

            if (_trigger != null) _trigger.PreviewMouseLeftButtonUp += OnTriggerClick;
            if (_popup != null) _popup.Closed += OnPopupClosed;
            if (_clear != null) _clear.Click += OnClearClick;

            ApplyTimeLayout();

            if (GetTemplateChild("PART_Prev") is Button prev) prev.Click += (_, _) => ChangeRange(-1);
            if (GetTemplateChild("PART_Next") is Button next) next.Click += (_, _) => ChangeRange(1);
            if (GetTemplateChild("PART_PrevYear") is Button prevYear) prevYear.Click += (_, _) => ChangeYear(-1);
            if (GetTemplateChild("PART_NextYear") is Button nextYear) nextYear.Click += (_, _) => ChangeYear(1);
            if (GetTemplateChild("PART_Today") is Button today)
            {
                today.Click += (_, _) =>
                {
                    if (IsDateEnabled(DateTime.Today)) SelectDate(DateTime.Today);
                };
            }

            UpdateText();
            BuildPanel();
        }

        private void OnTriggerClick(object sender, MouseButtonEventArgs e)
        {
            // 点清除按钮时交给按钮自己，避免同时开关面板
            if (_clear != null && e.OriginalSource is DependencyObject source && IsInside(source, _clear))
                return;

            e.Handled = true;
            IsOpen = !IsOpen;
        }

        private void OnClearClick(object? sender, RoutedEventArgs e)
        {
            e.Handled = true;
            SelectedDate = null;
            _pending = null;
            IsOpen = false;
        }

        private static bool IsInside(DependencyObject? node, DependencyObject ancestor)
        {
            while (node != null)
            {
                if (ReferenceEquals(node, ancestor)) return true;
                node = node is Visual or System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(node)
                    : LogicalTreeHelper.GetParent(node);
            }

            return false;
        }

        private void OnPopupClosed(object? sender, EventArgs e)
        {
            if (IsOpen) IsOpen = false;
            DetachScrollHost();
        }

        private void ResetCursor()
        {
            var anchor = SelectedDate ?? DateTime.Today;
            _cursor = new DateTime(anchor.Year, anchor.Month, 1);
        }

        private void ChangeRange(int delta)
        {
            _cursor = Picker switch
            {
                AntDatePickerType.Date or AntDatePickerType.Week => _cursor.AddMonths(delta),
                AntDatePickerType.Month or AntDatePickerType.Quarter => _cursor.AddYears(delta),
                _ => _cursor.AddYears(12 * delta)
            };
            BuildPanel();
        }

        private void ChangeYear(int delta)
        {
            _cursor = Picker switch
            {
                AntDatePickerType.Date or AntDatePickerType.Week => _cursor.AddYears(delta),
                AntDatePickerType.Month or AntDatePickerType.Quarter => _cursor.AddYears(delta),
                _ => _cursor.AddYears(12 * delta)
            };
            BuildPanel();
        }

        private void OnCellChecked(object sender, RoutedEventArgs e)
        {
            // 重建面板时会把选中格设成 IsChecked=true，不能再触发一次选择
            if (_building) return;
            if (sender is RadioButton { Tag: DateTime date }) SelectDate(date);
        }

        private void SelectDate(DateTime date)
        {
            var normalized = Normalize(date);

            // 带时间：先落到待确认值，点「确定」才写回 SelectedDate
            if (TimeActive)
            {
                var time = _pending?.TimeOfDay ?? SelectedDate?.TimeOfDay ?? TimeSpan.Zero;
                _pending = normalized.Date + time;
                if (_spinner != null) _spinner.Value = time;
                BuildPanel();
                return;
            }

            SelectedDate = normalized;
            IsOpen = false;
        }

        private DateTime Normalize(DateTime date) => Picker switch
        {
            AntDatePickerType.Week => StartOfWeek(date),
            AntDatePickerType.Month => new DateTime(date.Year, date.Month, 1),
            AntDatePickerType.Quarter => new DateTime(date.Year, (QuarterOf(date) - 1) * 3 + 1, 1),
            AntDatePickerType.Year => new DateTime(date.Year, 1, 1),
            _ => date.Date
        };

        private bool IsDateEnabled(DateTime date)
        {
            if (MinDate is { } min && date.Date < min.Date) return false;
            if (MaxDate is { } max && date.Date > max.Date) return false;
            return true;
        }

        /// <summary>带时间只在「按天」粒度上有意义：其它粒度面板里没有时间列。</summary>
        private bool TimeActive => ShowTime && Picker == AntDatePickerType.Date;

        private DateTime? CurrentDate => TimeActive ? _pending ?? SelectedDate : SelectedDate;

        private void ApplyTimeLayout()
        {
            var active = TimeActive;
            if (_spinner != null) _spinner.ShowSeconds = ShowSeconds;
            if (_timePanel != null)
                _timePanel.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            if (_footer != null)
                _footer.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            if (GetTemplateChild("PART_Today") is FrameworkElement today)
                today.Visibility = ShowToday ? Visibility.Visible : Visibility.Collapsed;
        }

        private void UpdateText()
        {
            if (_text == null) return;

            if (SelectedDate is { } date)
            {
                _text.Text = Format is { Length: > 0 }
                    ? SafeFormat(date, Format)
                    : Picker switch
                    {
                        AntDatePickerType.Week => $"{IsoYear(date)}-{IsoWeek(date)}周",
                        AntDatePickerType.Month => date.ToString("yyyy-MM"),
                        AntDatePickerType.Quarter => $"{date.Year}-Q{QuarterOf(date)}",
                        AntDatePickerType.Year => date.ToString("yyyy"),
                        _ => TimeActive
                            ? date.ToString(ShowSeconds ? "yyyy-MM-dd HH:mm:ss" : "yyyy-MM-dd HH:mm")
                            : date.ToString("yyyy-MM-dd")
                    };
                _text.Foreground = TryFindResource("AntTextBrush") as Brush ?? Brushes.Black;
            }
            else
            {
                _text.Text = Placeholder;
                _text.Foreground = TryFindResource("AntTextTertiaryBrush") as Brush ?? Brushes.Gray;
            }

            if (_clear != null)
                _clear.Visibility = AllowClear && SelectedDate is not null
                    ? Visibility.Visible
                    : Visibility.Collapsed;
        }

        private static string SafeFormat(DateTime date, string format)
        {
            try
            {
                return date.ToString(format);
            }
            catch (FormatException)
            {
                return date.ToString("yyyy-MM-dd");
            }
        }

        private void BuildPanel()
        {
            if (_days == null) return;

            _days.Children.Clear();
            _weekGrid?.Children.Clear();
            _weekGrid?.RowDefinitions.Clear();
            _weekGrid?.ColumnDefinitions.Clear();
            _weekRows.Clear();
            _generation++;
            _building = true;

            ApplyTimeLayout();

            // 模板刚套用、或外部先设了 SelectedDate 再打开时，滚轮按待确认值对齐
            if (TimeActive && _spinner != null && _pending != null)
                _spinner.Value = _pending.Value.TimeOfDay;

            var isWeek = Picker == AntDatePickerType.Week;
            _days.Visibility = isWeek ? Visibility.Collapsed : Visibility.Visible;
            if (_weekGrid != null) _weekGrid.Visibility = isWeek ? Visibility.Visible : Visibility.Collapsed;
            if (_host != null)
            {
                // 每种粒度用自己的面板宽度，不共用一套尺寸
                _host.Width = Picker switch
                {
                    AntDatePickerType.Week => 344,
                    AntDatePickerType.Quarter => 264,
                    AntDatePickerType.Month or AntDatePickerType.Year => 292,
                    _ => TimeActive ? 300 + (_spinner?.PanelWidth ?? 140) : 300
                };
            }
            if (_weekHead != null)
                _weekHead.Visibility = Picker == AntDatePickerType.Date ? Visibility.Visible : Visibility.Collapsed;

            switch (Picker)
            {
                case AntDatePickerType.Date:
                    _days.Columns = 7;
                    if (_title != null) _title.Text = $"{_cursor:yyyy年M月}";
                    BuildDateCells();
                    break;

                case AntDatePickerType.Week:
                    if (_title != null) _title.Text = $"{_cursor:yyyy年M月}";
                    BuildWeekGrid();
                    break;

                case AntDatePickerType.Month:
                    _days.Columns = 3;
                    if (_title != null) _title.Text = $"{_cursor:yyyy}年";
                    BuildMonthCells();
                    break;

                case AntDatePickerType.Quarter:
                    _days.Columns = 2;
                    if (_title != null) _title.Text = $"{_cursor:yyyy}年";
                    BuildQuarterCells();
                    break;

                default:
                    _days.Columns = 3;
                    if (_title != null) _title.Text = $"{_cursor.Year}年 - {_cursor.Year + 11}年";
                    BuildYearCells();
                    break;
            }

            _building = false;
        }

        private string NextGroup() => $"AntDatePickerCells_{GetHashCode()}_{_generation}";

        private void BuildDateCells()
        {
            if (_days == null) return;

            var style = TryFindResource("AntCalendarDayStyle") as Style;
            var normalBrush = TryFindResource("AntTextBrush") as Brush ?? Brushes.Black;
            var mutedBrush = TryFindResource("AntTextTertiaryBrush") as Brush ?? Brushes.Gray;
            var primaryBrush = TryFindResource("AntPrimaryBrush") as Brush ?? Brushes.DodgerBlue;
            var group = NextGroup();

            var first = new DateTime(_cursor.Year, _cursor.Month, 1);
            var offset = ((int)first.DayOfWeek + 6) % 7;
            var start = first.AddDays(-offset);

            // 只铺当月真正跨到的周：5 周就 35 格，不硬凑第 6 行
            var rows = (offset + DateTime.DaysInMonth(_cursor.Year, _cursor.Month) + 6) / 7;
            for (var i = 0; i < rows * 7; i++)
            {
                var date = start.AddDays(i);
                var isToday = date.Date == DateTime.Today;
                var radio = new RadioButton
                {
                    Style = style,
                    Content = date.Day.ToString(),
                    Tag = date,
                    GroupName = group,
                    IsChecked = CurrentDate is { } value && value.Date == date.Date,
                    IsEnabled = IsDateEnabled(date),
                    Foreground = date.Month == _cursor.Month ? normalBrush : mutedBrush,
                    // 今天用主题色描一圈，和选中态（实心主色）区分开
                    BorderBrush = isToday ? primaryBrush : Brushes.Transparent,
                    BorderThickness = isToday ? new Thickness(1) : new Thickness(0)
                };
                radio.Checked += OnCellChecked;
                _days.Children.Add(radio);
            }
        }

        private void BuildWeekGrid()
        {
            if (_weekGrid == null) return;

            // 8 列：最左一列周号，右边 7 列是周一到周日；整行是一个可点的「周」
            _weekGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(44) });
            for (var i = 0; i < 7; i++)
                _weekGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _weekGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(26) });
            for (var i = 0; i < 6; i++)
                _weekGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });

            var mutedBrush = TryFindResource("AntTextTertiaryBrush") as Brush ?? Brushes.Gray;
            string[] names = { "一", "二", "三", "四", "五", "六", "日" };
            for (var i = 0; i < 7; i++)
            {
                var label = new TextBlock
                {
                    Text = names[i],
                    FontSize = 12,
                    Foreground = mutedBrush,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    IsHitTestVisible = false
                };
                Grid.SetRow(label, 0);
                Grid.SetColumn(label, i + 1);
                _weekGrid.Children.Add(label);
            }

            var first = new DateTime(_cursor.Year, _cursor.Month, 1);
            var last = first.AddMonths(1).AddDays(-1);
            var start = StartOfWeek(first);
            var rowIndex = 1;

            while (start <= last && rowIndex <= 6)
            {
                var weekStart = start;
                var weekEnd = start.AddDays(6);
                var enabled = !(MinDate is { } min && weekEnd.Date < min.Date)
                              && !(MaxDate is { } max && weekStart.Date > max.Date);
                var row = new WeekRow { Start = weekStart, Enabled = enabled };

                var background = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    Background = Brushes.Transparent,
                    Tag = weekStart,
                    Cursor = enabled ? Cursors.Hand : Cursors.Arrow,
                    Margin = new Thickness(0, 1, 0, 1)
                };
                if (enabled)
                {
                    background.MouseLeftButtonDown += (_, e) =>
                    {
                        e.Handled = true;
                        SelectDate(weekStart);
                    };
                    background.MouseEnter += (_, _) =>
                    {
                        row.Hover = true;
                        PaintWeekRow(row);
                    };
                    background.MouseLeave += (_, _) =>
                    {
                        row.Hover = false;
                        PaintWeekRow(row);
                    };
                }

                Grid.SetRow(background, rowIndex);
                Grid.SetColumn(background, 0);
                Grid.SetColumnSpan(background, 8);
                _weekGrid.Children.Add(background);
                row.Background = background;

                var number = new TextBlock
                {
                    Text = IsoWeek(weekStart).ToString(),
                    FontSize = 12,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    IsHitTestVisible = false
                };
                Grid.SetRow(number, rowIndex);
                Grid.SetColumn(number, 0);
                _weekGrid.Children.Add(number);
                row.Texts.Add(number);

                for (var i = 0; i < 7; i++)
                {
                    var date = weekStart.AddDays(i);
                    var day = new TextBlock
                    {
                        Text = date.Day.ToString(),
                        FontSize = 13,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        IsHitTestVisible = false
                    };
                    Grid.SetRow(day, rowIndex);
                    Grid.SetColumn(day, i + 1);
                    _weekGrid.Children.Add(day);
                    row.Texts.Add(day);
                    row.Days.Add(date.Month == _cursor.Month);
                }

                _weekRows.Add(row);
                row.Selected = SelectedDate is { } selected && StartOfWeek(selected) == weekStart;
                PaintWeekRow(row);

                start = start.AddDays(7);
                rowIndex++;
            }
        }

        private void PaintWeekRow(WeekRow row)
        {
            if (row.Background == null) return;

            var primary = TryFindResource("AntPrimaryBrush") as Brush ?? Brushes.DodgerBlue;
            var hoverBrush = TryFindResource("AntFillSecondaryBrush") as Brush ?? Brushes.Gainsboro;
            var normal = TryFindResource("AntTextBrush") as Brush ?? Brushes.Black;
            var muted = TryFindResource("AntTextTertiaryBrush") as Brush ?? Brushes.Gray;

            row.Background.Background = row.Selected
                ? primary
                : row.Hover ? hoverBrush : Brushes.Transparent;
            row.Background.Opacity = row.Enabled ? 1 : 0.45;

            for (var i = 0; i < row.Texts.Count; i++)
            {
                var text = row.Texts[i];
                if (row.Selected)
                {
                    text.Foreground = Brushes.White;
                    text.FontWeight = i == 0 ? FontWeights.SemiBold : FontWeights.Normal;
                }
                else
                {
                    var inMonth = i == 0 || row.Days[i - 1];
                    text.Foreground = inMonth ? normal : muted;
                    text.FontWeight = FontWeights.Normal;
                }
            }
        }

        private sealed class WeekRow
        {
            public Border? Background;
            public readonly List<TextBlock> Texts = new();
            public readonly List<bool> Days = new();
            public DateTime Start;
            public bool Selected;
            public bool Hover;
            public bool Enabled;
        }

        private void BuildMonthCells()
        {
            if (_days == null) return;

            var style = TryFindResource("AntCalendarDayStyle") as Style;
            var group = NextGroup();

            for (var month = 1; month <= 12; month++)
            {
                var date = new DateTime(_cursor.Year, month, 1);
                var monthEnd = date.AddMonths(1).AddDays(-1);
                var enabled = !(MinDate is { } min && monthEnd.Date < min.Date)
                              && !(MaxDate is { } max && date.Date > max.Date);

                var radio = new RadioButton
                {
                    Style = style,
                    Content = $"{month}月",
                    Tag = date,
                    GroupName = group,
                    Height = 38,
                    Width = 76,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    IsChecked = SelectedDate is { } value && value.Year == date.Year && value.Month == date.Month,
                    IsEnabled = enabled
                };
                radio.Checked += OnCellChecked;
                _days.Children.Add(radio);
            }
        }

        private void BuildQuarterCells()
        {
            if (_days == null) return;

            var style = TryFindResource("AntCalendarDayStyle") as Style;
            var group = NextGroup();

            for (var quarter = 1; quarter <= 4; quarter++)
            {
                var date = new DateTime(_cursor.Year, (quarter - 1) * 3 + 1, 1);
                var quarterEnd = date.AddMonths(3).AddDays(-1);
                var enabled = !(MinDate is { } min && quarterEnd.Date < min.Date)
                              && !(MaxDate is { } max && date.Date > max.Date);

                var radio = new RadioButton
                {
                    Style = style,
                    Content = $"Q{quarter}",
                    Tag = date,
                    GroupName = group,
                    Height = 38,
                    Width = 84,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    IsChecked = SelectedDate is { } value
                                && value.Year == date.Year
                                && QuarterOf(value) == quarter,
                    IsEnabled = enabled
                };
                radio.Checked += OnCellChecked;
                _days.Children.Add(radio);
            }
        }

        private void BuildYearCells()
        {
            if (_days == null) return;

            var style = TryFindResource("AntCalendarDayStyle") as Style;
            var group = NextGroup();
            var startYear = _cursor.Year;

            for (var i = 0; i < 12; i++)
            {
                var year = startYear + i;
                var date = new DateTime(year, 1, 1);
                var yearEnd = new DateTime(year, 12, 31);
                var enabled = !(MinDate is { } min && yearEnd.Date < min.Date)
                              && !(MaxDate is { } max && date.Date > max.Date);

                var radio = new RadioButton
                {
                    Style = style,
                    Content = year.ToString(),
                    Tag = date,
                    GroupName = group,
                    Height = 38,
                    Width = 76,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    IsChecked = SelectedDate is { } value && value.Year == year,
                    IsEnabled = enabled
                };
                radio.Checked += OnCellChecked;
                _days.Children.Add(radio);
            }
        }

        private static DateTime StartOfWeek(DateTime date)
        {
            var offset = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-offset);
        }

        private static int IsoWeek(DateTime date)
        {
            var thursday = StartOfWeek(date).AddDays(3);
            return (thursday.DayOfYear - 1) / 7 + 1;
        }

        private static int IsoYear(DateTime date) => StartOfWeek(date).AddDays(3).Year;

        private static int QuarterOf(DateTime date) => (date.Month - 1) / 3 + 1;
    }

    /// <summary>antd DatePicker.RangePicker：一个触发器里放开始 / 结束两个日期，面板是并排两个月，点两下取一段连续区间。<para>English: WPF implementation of the antd Date Range Picker component.</para></summary>
    public class AntDateRangePicker : Control
    {
        private FrameworkElement? _trigger;
        private Popup? _popup;
        private TextBlock? _startText;
        private TextBlock? _endText;
        private Button? _clear;
        private FrameworkElement? _host;
        private UniformGrid? _daysLeft;
        private UniformGrid? _daysRight;
        private UniformGrid? _weekHeadLeft;
        private UniformGrid? _weekHeadRight;
        private TextBlock? _leftTitle;
        private TextBlock? _rightTitle;
        private readonly List<DayCell> _cells = new();
        private DateTime _cursor = new(DateTime.Today.Year, DateTime.Today.Month, 1);
        // 右侧月历自己的月份：有结束值时就对齐到结束月，不能再固定成「左+1」
        private DateTime _cursorRight = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(1);
        private DateTime? _hover;
        private ScrollViewer? _scrollHost;
        private bool _pickingStart;
        private bool _painting;
        private Border? _timePanelLeft;
        private Border? _timePanelRight;
        private Border? _footer;
        private AntTimeSpinner? _spinnerStart;
        private AntTimeSpinner? _spinnerEnd;
        private int _generation;

        static AntDateRangePicker()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(AntDateRangePicker),
                new FrameworkPropertyMetadata(typeof(AntDateRangePicker)));
        }

        public static readonly DependencyProperty StartDateProperty = DependencyProperty.Register(
            nameof(StartDate), typeof(DateTime?), typeof(AntDateRangePicker),
            new FrameworkPropertyMetadata(null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnValueChanged));

        public static readonly DependencyProperty EndDateProperty = DependencyProperty.Register(
            nameof(EndDate), typeof(DateTime?), typeof(AntDateRangePicker),
            new FrameworkPropertyMetadata(null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnValueChanged));

        public static readonly DependencyProperty FormatProperty = DependencyProperty.Register(
            nameof(Format), typeof(string), typeof(AntDateRangePicker),
            new PropertyMetadata(null, OnTextChanged));

        public static readonly DependencyProperty PickerProperty = DependencyProperty.Register(
            nameof(Picker), typeof(AntDatePickerType), typeof(AntDateRangePicker),
            new PropertyMetadata(AntDatePickerType.Date, OnPickerChanged));

        public static readonly DependencyProperty PlaceholderStartProperty = DependencyProperty.Register(
            nameof(PlaceholderStart), typeof(string), typeof(AntDateRangePicker),
            new PropertyMetadata("开始日期", OnTextChanged));

        public static readonly DependencyProperty PlaceholderEndProperty = DependencyProperty.Register(
            nameof(PlaceholderEnd), typeof(string), typeof(AntDateRangePicker),
            new PropertyMetadata("结束日期", OnTextChanged));

        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen), typeof(bool), typeof(AntDateRangePicker),
            new FrameworkPropertyMetadata(false,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnIsOpenChanged));

        public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
            nameof(Placement), typeof(PlacementMode), typeof(AntDateRangePicker),
            new PropertyMetadata(PlacementMode.Bottom));

        public static readonly DependencyProperty MinDateProperty = DependencyProperty.Register(
            nameof(MinDate), typeof(DateTime?), typeof(AntDateRangePicker),
            new PropertyMetadata(null, OnValueChanged));

        public static readonly DependencyProperty MaxDateProperty = DependencyProperty.Register(
            nameof(MaxDate), typeof(DateTime?), typeof(AntDateRangePicker),
            new PropertyMetadata(null, OnValueChanged));

        public static readonly DependencyProperty ShowTimeProperty = DependencyProperty.Register(
            nameof(ShowTime), typeof(bool), typeof(AntDateRangePicker),
            new PropertyMetadata(false, OnShowTimeChanged));

        public static readonly DependencyProperty ShowSecondsProperty = DependencyProperty.Register(
            nameof(ShowSeconds), typeof(bool), typeof(AntDateRangePicker),
            new PropertyMetadata(true, OnShowSecondsChanged));

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size), typeof(AntSize), typeof(AntDateRangePicker),
            new PropertyMetadata(AntSize.Middle));

        public static readonly DependencyProperty StatusProperty = DependencyProperty.Register(
            nameof(Status), typeof(Status), typeof(AntDateRangePicker),
            new PropertyMetadata(Status.Default));

        public static readonly DependencyProperty VariantProperty = DependencyProperty.Register(
            nameof(Variant), typeof(AntPickerVariant), typeof(AntDateRangePicker),
            new PropertyMetadata(AntPickerVariant.Outlined));

        public static readonly DependencyProperty AllowClearProperty = DependencyProperty.Register(
            nameof(AllowClear), typeof(bool), typeof(AntDateRangePicker),
            new PropertyMetadata(true, OnTextChanged));
        /// <summary>获取或设置 StartDate。<para>English: Gets or sets the StartDate value.</para></summary>

        public DateTime? StartDate
        {
            get => (DateTime?)GetValue(StartDateProperty);
            set => SetValue(StartDateProperty, value);
        }

        /// <summary>带时间时是否连秒一起选；False 时只有「时 / 分」。</summary>
        public bool ShowSeconds
        {
            get => (bool)GetValue(ShowSecondsProperty);
            set => SetValue(ShowSecondsProperty, value);
        }

        /// <summary>控件尺寸：小 24 / 中 32 / 大 40。</summary>
        public AntSize Size
        {
            get => (AntSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        /// <summary>校验状态，只影响触发框描边颜色。</summary>
        public Status Status
        {
            get => (Status)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        /// <summary>外观：描边 / 填充 / 无边框。</summary>
        public AntPickerVariant Variant
        {
            get => (AntPickerVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        /// <summary>有值时是否显示清除按钮。</summary>
        public bool AllowClear
        {
            get => (bool)GetValue(AllowClearProperty);
            set => SetValue(AllowClearProperty, value);
        }
        /// <summary>获取或设置 EndDate。<para>English: Gets or sets the EndDate value.</para></summary>

        public DateTime? EndDate
        {
            get => (DateTime?)GetValue(EndDateProperty);
            set => SetValue(EndDateProperty, value);
        }
        /// <summary>显示格式。<para>English: Gets or sets the Format value.</para></summary>

        public string Format
        {
            get => (string)GetValue(FormatProperty);
            set => SetValue(FormatProperty, value);
        }
        /// <summary>获取或设置 Picker。<para>English: Gets or sets the Picker value.</para></summary>

        public AntDatePickerType Picker
        {
            get => (AntDatePickerType)GetValue(PickerProperty);
            set => SetValue(PickerProperty, value);
        }
        /// <summary>获取或设置 PlaceholderStart。<para>English: Gets or sets the PlaceholderStart value.</para></summary>

        public string PlaceholderStart
        {
            get => (string)GetValue(PlaceholderStartProperty);
            set => SetValue(PlaceholderStartProperty, value);
        }
        /// <summary>获取或设置 PlaceholderEnd。<para>English: Gets or sets the PlaceholderEnd value.</para></summary>

        public string PlaceholderEnd
        {
            get => (string)GetValue(PlaceholderEndProperty);
            set => SetValue(PlaceholderEndProperty, value);
        }
        /// <summary>是否打开。<para>English: Gets or sets the IsOpen value.</para></summary>

        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }

        /// <summary>是否在日期之外再选时分秒，只在按天粒度下生效。</summary>
        public bool ShowTime
        {
            get => (bool)GetValue(ShowTimeProperty);
            set => SetValue(ShowTimeProperty, value);
        }
        /// <summary>弹出位置。<para>English: Gets or sets the Placement value.</para></summary>

        public PlacementMode Placement
        {
            get => (PlacementMode)GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }
        /// <summary>获取或设置 MinDate。<para>English: Gets or sets the MinDate value.</para></summary>

        public DateTime? MinDate
        {
            get => (DateTime?)GetValue(MinDateProperty);
            set => SetValue(MinDateProperty, value);
        }
        /// <summary>获取或设置 MaxDate。<para>English: Gets or sets the MaxDate value.</para></summary>

        public DateTime? MaxDate
        {
            get => (DateTime?)GetValue(MaxDateProperty);
            set => SetValue(MaxDateProperty, value);
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (AntDateRangePicker)d;
            picker.UpdateText();
            if (picker.IsOpen)
            {
                picker.PaintCells();
            }
        }

        private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntDateRangePicker)d).UpdateText();

        private static void OnPickerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (AntDateRangePicker)d;
            picker.UpdateText();
            picker.ResetCursor();
            picker.BuildPanel();
        }

        private static void OnShowTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (AntDateRangePicker)d;
            picker.UpdateText();
            if (picker.IsOpen) picker.BuildPanel();
        }

        private static void OnShowSecondsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (AntDateRangePicker)d;
            picker.UpdateText();
            if (picker.IsOpen) picker.BuildPanel();
        }

        /// <summary>带时间只在「按天」粒度上有意义。</summary>
        private bool TimeActive => ShowTime && Picker == AntDatePickerType.Date;

        private void SyncTimeSpinner()
        {
            if (_spinnerStart != null)
                _spinnerStart.Value = StartDate?.TimeOfDay ?? TimeSpan.Zero;
            if (_spinnerEnd != null)
                _spinnerEnd.Value = EndDate?.TimeOfDay ?? StartDate?.TimeOfDay ?? TimeSpan.Zero;
        }

        private void ApplyStartTime()
        {
            if (!TimeActive || _spinnerStart == null || StartDate is not { } value) return;
            StartDate = value.Date + TrimTime(_spinnerStart.Value);
        }

        private void ApplyEndTime()
        {
            if (!TimeActive || _spinnerEnd == null || EndDate is not { } value) return;
            EndDate = value.Date + TrimTime(_spinnerEnd.Value);
        }

        /// <summary>不选秒时把秒数归零，避免残留的 30 秒混进取值。</summary>
        private TimeSpan TrimTime(TimeSpan value)
            => ShowSeconds ? value : new TimeSpan(value.Hours, value.Minutes, 0);

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (AntDateRangePicker)d;
            if (!(bool)e.NewValue)
            {
                picker.DetachScrollHost();
                return;
            }

            picker.ResetCursor();
            picker.BuildPanel();
            picker.AttachScrollHost();
        }

        private void AttachScrollHost()
        {
            DetachScrollHost();
            DependencyObject? node = this;
            while (node != null && node is not ScrollViewer) node = VisualTreeHelper.GetParent(node);
            if (node is ScrollViewer viewer)
            {
                _scrollHost = viewer;
                viewer.ScrollChanged += OnHostScrollChanged;
            }
        }

        private void DetachScrollHost()
        {
            if (_scrollHost == null) return;
            _scrollHost.ScrollChanged -= OnHostScrollChanged;
            _scrollHost = null;
        }

        private void OnHostScrollChanged(object? sender, ScrollChangedEventArgs e)
        {
            if (!IsOpen || _popup == null) return;
            var offset = _popup.HorizontalOffset;
            _popup.HorizontalOffset = offset + 0.1;
            _popup.HorizontalOffset = offset;
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_trigger != null) _trigger.PreviewMouseLeftButtonUp -= OnTriggerClick;
            if (_popup != null) _popup.Closed -= OnPopupClosed;
            if (_clear != null) _clear.Click -= OnClearClick;

            _trigger = GetTemplateChild("PART_Trigger") as FrameworkElement;
            _popup = GetTemplateChild("PART_Popup") as Popup;
            _startText = GetTemplateChild("PART_StartText") as TextBlock;
            _endText = GetTemplateChild("PART_EndText") as TextBlock;
            _clear = GetTemplateChild("PART_Clear") as Button;
            _host = GetTemplateChild("PART_Host") as FrameworkElement;
            _daysLeft = GetTemplateChild("PART_DaysLeft") as UniformGrid;
            _daysRight = GetTemplateChild("PART_DaysRight") as UniformGrid;
            _weekHeadLeft = GetTemplateChild("PART_WeekHeadLeft") as UniformGrid;
            _weekHeadRight = GetTemplateChild("PART_WeekHeadRight") as UniformGrid;
            _leftTitle = GetTemplateChild("PART_LeftMonth") as TextBlock;
            _rightTitle = GetTemplateChild("PART_RightMonth") as TextBlock;
            _timePanelLeft = GetTemplateChild("PART_TimePanelLeft") as Border;
            _timePanelRight = GetTemplateChild("PART_TimePanelRight") as Border;
            _footer = GetTemplateChild("PART_Footer") as Border;

            if (_spinnerStart == null)
            {
                _spinnerStart = new AntTimeSpinner(this);
                _spinnerStart.ValueChanged += (_, _) => ApplyStartTime();
                if (GetTemplateChild("PART_TimeHostLeft") is Panel leftHost)
                    leftHost.Children.Add(_spinnerStart.Root);

                _spinnerEnd = new AntTimeSpinner(this);
                _spinnerEnd.ValueChanged += (_, _) => ApplyEndTime();
                if (GetTemplateChild("PART_TimeHostRight") is Panel rightHost)
                    rightHost.Children.Add(_spinnerEnd.Root);
            }

            if (GetTemplateChild("PART_Ok") is Button ok)
            {
                ok.Click += (_, _) => IsOpen = false;
            }

            if (_trigger != null) _trigger.PreviewMouseLeftButtonUp += OnTriggerClick;
            if (_popup != null) _popup.Closed += OnPopupClosed;
            if (_clear != null) _clear.Click += OnClearClick;

            if (GetTemplateChild("PART_PrevYear") is Button prevYear) prevYear.Click += (_, _) => StepYear(-1);
            if (GetTemplateChild("PART_Prev") is Button prev) prev.Click += (_, _) => StepPage(-1);
            if (GetTemplateChild("PART_Next") is Button next) next.Click += (_, _) => StepPage(1);
            if (GetTemplateChild("PART_NextYear") is Button nextYear) nextYear.Click += (_, _) => StepYear(1);

            UpdateText();
            BuildPanel();
        }

        private void OnTriggerClick(object sender, MouseButtonEventArgs e)
        {
            // 点的是清除按钮时交给按钮自己处理，不要顺带开关面板
            if (_clear != null && e.OriginalSource is DependencyObject source && IsInside(source, _clear))
                return;

            e.Handled = true;
            if (IsOpen)
            {
                IsOpen = false;
                return;
            }

            // 每次打开都从「选开始日期」起算：已有区间也保留显示，但第一下点击会替换开始日期并清掉结束日期
            _pickingStart = true;
            _hover = null;
            IsOpen = true;
        }

        private static bool IsInside(DependencyObject? node, DependencyObject ancestor)
        {
            while (node != null)
            {
                if (ReferenceEquals(node, ancestor)) return true;
                node = node is Visual or System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(node)
                    : LogicalTreeHelper.GetParent(node);
            }

            return false;
        }

        private void OnPopupClosed(object? sender, EventArgs e)
        {
            if (IsOpen) IsOpen = false;
            DetachScrollHost();
        }

        private void OnClearClick(object? sender, RoutedEventArgs e)
        {
            e.Handled = true;
            StartDate = null;
            EndDate = null;
            _pickingStart = true;
            _hover = null;
            if (IsOpen) BuildPanel();
        }

        private void ResetCursor()
        {
            // 左月历对齐开始值（未选则对齐今天），右月历对齐结束值（未选则顺延一个月）
            var anchor = StartDate ?? DateTime.Today;
            _cursor = Picker switch
            {
                AntDatePickerType.Month or AntDatePickerType.Quarter => new DateTime(anchor.Year, 1, 1),
                AntDatePickerType.Year => new DateTime(anchor.Year - anchor.Year % 12, 1, 1),
                _ => new DateTime(anchor.Year, anchor.Month, 1)
            };

            var rightAnchor = EndDate ?? anchor.AddMonths(1);
            var right = Picker switch
            {
                AntDatePickerType.Month or AntDatePickerType.Quarter => new DateTime(rightAnchor.Year, 1, 1),
                AntDatePickerType.Year => new DateTime(rightAnchor.Year - rightAnchor.Year % 12, 1, 1),
                _ => new DateTime(rightAnchor.Year, rightAnchor.Month, 1)
            };
            // 两端同格时右面板必须往后挪，否则两块月历画同一个月
            if (right <= _cursor) right = Picker switch
            {
                AntDatePickerType.Month or AntDatePickerType.Quarter => _cursor.AddYears(1),
                AntDatePickerType.Year => _cursor.AddYears(12),
                _ => _cursor.AddMonths(1)
            };
            _cursorRight = right;
        }

        // ‹ › 翻一格：日期/周是一个月，月/季是一年，年是一屏 12 年
        private void StepPage(int delta)
        {
            _cursor = Picker switch
            {
                AntDatePickerType.Date or AntDatePickerType.Week => _cursor.AddMonths(delta),
                AntDatePickerType.Month or AntDatePickerType.Quarter => _cursor.AddYears(delta),
                _ => _cursor.AddYears(12 * delta)
            };
            _cursorRight = Picker switch
            {
                AntDatePickerType.Date or AntDatePickerType.Week => _cursorRight.AddMonths(delta),
                AntDatePickerType.Month or AntDatePickerType.Quarter => _cursorRight.AddYears(delta),
                _ => _cursorRight.AddYears(12 * delta)
            };
            BuildPanel();
        }

        // « » 翻一页：日期/周是一年，其余同翻一格
        private void StepYear(int delta)
        {
            _cursor = Picker switch
            {
                AntDatePickerType.Date or AntDatePickerType.Week => _cursor.AddYears(delta),
                AntDatePickerType.Month or AntDatePickerType.Quarter => _cursor.AddYears(delta),
                _ => _cursor.AddYears(12 * delta)
            };
            _cursorRight = Picker switch
            {
                AntDatePickerType.Date or AntDatePickerType.Week => _cursorRight.AddYears(delta),
                AntDatePickerType.Month or AntDatePickerType.Quarter => _cursorRight.AddYears(delta),
                _ => _cursorRight.AddYears(12 * delta)
            };
            BuildPanel();
        }

        private void UpdateText()
        {
            var normal = TryFindResource("AntTextBrush") as Brush ?? Brushes.Black;
            var muted = TryFindResource("AntTextTertiaryBrush") as Brush ?? Brushes.Gray;

            if (_startText != null)
            {
                if (StartDate is { } start)
                {
                    _startText.Text = SafeFormat(start);
                    _startText.Foreground = normal;
                }
                else
                {
                    _startText.Text = PlaceholderStart;
                    _startText.Foreground = muted;
                }
            }

            if (_endText != null)
            {
                if (EndDate is { } end)
                {
                    _endText.Text = SafeFormat(end);
                    _endText.Foreground = normal;
                }
                else
                {
                    _endText.Text = PlaceholderEnd;
                    _endText.Foreground = muted;
                }
            }

            if (_clear != null)
            {
                _clear.Visibility = AllowClear && (StartDate is not null || EndDate is not null)
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }

        private string SafeFormat(DateTime date)
        {
            var format = Format;
            if (!string.IsNullOrWhiteSpace(format))
            {
                try
                {
                    return date.ToString(format);
                }
                catch (FormatException)
                {
                    // 落到按粒度格式化
                }
            }

            return Picker switch
            {
                AntDatePickerType.Week => $"{IsoYear(date)}-{IsoWeek(date)}周",
                AntDatePickerType.Month => date.ToString("yyyy-MM"),
                AntDatePickerType.Quarter => $"{date.Year}-Q{QuarterOf(date)}",
                AntDatePickerType.Year => date.ToString("yyyy"),
                _ => TimeActive ? date.ToString(ShowSeconds ? "yyyy/MM/dd HH:mm:ss" : "yyyy/MM/dd HH:mm") : date.ToString("yyyy/MM/dd")
            };
        }

        private DateTime Normalize(DateTime date) => Picker switch
        {
            AntDatePickerType.Week => StartOfWeek(date),
            AntDatePickerType.Month => new DateTime(date.Year, date.Month, 1),
            AntDatePickerType.Quarter => new DateTime(date.Year, (QuarterOf(date) - 1) * 3 + 1, 1),
            AntDatePickerType.Year => new DateTime(date.Year, 1, 1),
            _ => date.Date
        };

        private static DateTime StartOfWeek(DateTime date)
            => date.Date.AddDays(-(((int)date.DayOfWeek + 6) % 7));

        private static int IsoWeek(DateTime date)
        {
            var thursday = StartOfWeek(date).AddDays(3);
            return (thursday.DayOfYear - 1) / 7 + 1;
        }

        private static int IsoYear(DateTime date) => StartOfWeek(date).AddDays(3).Year;

        private static int QuarterOf(DateTime date) => (date.Month - 1) / 3 + 1;

        private void BuildPanel()
        {
            if (_daysLeft == null || _daysRight == null) return;

            _cells.Clear();
            _daysLeft.Children.Clear();
            _daysRight.Children.Clear();
            _generation++;

            var isDay = Picker is AntDatePickerType.Date or AntDatePickerType.Week;
            if (_weekHeadLeft != null)
                _weekHeadLeft.Visibility = isDay ? Visibility.Visible : Visibility.Collapsed;
            if (_weekHeadRight != null)
                _weekHeadRight.Visibility = isDay ? Visibility.Visible : Visibility.Collapsed;

            if (_timePanelLeft != null)
                _timePanelLeft.Visibility = TimeActive ? Visibility.Visible : Visibility.Collapsed;
            if (_timePanelRight != null)
                _timePanelRight.Visibility = TimeActive ? Visibility.Visible : Visibility.Collapsed;
            if (_footer != null)
                _footer.Visibility = TimeActive ? Visibility.Visible : Visibility.Collapsed;
            if (_spinnerStart != null) _spinnerStart.ShowSeconds = ShowSeconds;
            if (_spinnerEnd != null) _spinnerEnd.ShowSeconds = ShowSeconds;
            if (TimeActive) SyncTimeSpinner();

            if (_host != null)
                _host.Width = (isDay ? 600 : 540) + (TimeActive ? 2 * (_spinnerStart?.PanelWidth ?? 140) : 0);

            switch (Picker)
            {
                case AntDatePickerType.Month:
                    _daysLeft.Columns = 3;
                    _daysRight.Columns = 3;
                    if (_leftTitle != null) _leftTitle.Text = $"{_cursor.Year}年";
                    if (_rightTitle != null) _rightTitle.Text = $"{_cursorRight.Year}年";
                    FillMonths(_cursor.Year, _daysLeft);
                    FillMonths(_cursorRight.Year, _daysRight);
                    break;

                case AntDatePickerType.Quarter:
                    _daysLeft.Columns = 2;
                    _daysRight.Columns = 2;
                    if (_leftTitle != null) _leftTitle.Text = $"{_cursor.Year}年";
                    if (_rightTitle != null) _rightTitle.Text = $"{_cursorRight.Year}年";
                    FillQuarters(_cursor.Year, _daysLeft);
                    FillQuarters(_cursorRight.Year, _daysRight);
                    break;

                case AntDatePickerType.Year:
                    _daysLeft.Columns = 3;
                    _daysRight.Columns = 3;
                    if (_leftTitle != null) _leftTitle.Text = $"{_cursor.Year} - {_cursor.Year + 11}";
                    if (_rightTitle != null)
                        _rightTitle.Text = $"{_cursorRight.Year} - {_cursorRight.Year + 11}";
                    FillYears(_cursor.Year, _daysLeft);
                    FillYears(_cursorRight.Year, _daysRight);
                    break;

                default:
                    _daysLeft.Columns = 7;
                    _daysRight.Columns = 7;
                    if (_leftTitle != null) _leftTitle.Text = $"{_cursor:yyyy年M月}";
                    if (_rightTitle != null) _rightTitle.Text = $"{_cursorRight:yyyy年M月}";

                    // 两块月历取较多的周数对齐，避免左右高度参差
                    var rows = Math.Max(RowsOf(_cursor), RowsOf(_cursorRight));
                    FillMonth(_cursor, _daysLeft, rows);
                    FillMonth(_cursorRight, _daysRight, rows);
                    break;
            }

            PaintCells();
        }

        // 当月真正跨到的周数：不硬凑第 6 行，只有确实需要时才排 6 周
        private static int RowsOf(DateTime month)
        {
            var first = new DateTime(month.Year, month.Month, 1);
            var offset = ((int)first.DayOfWeek + 6) % 7;
            return (offset + DateTime.DaysInMonth(month.Year, month.Month) + 6) / 7;
        }

        private void FillMonth(DateTime month, UniformGrid target, int rows)
        {
            var normal = TryFindResource("AntTextBrush") as Brush ?? Brushes.Black;
            var muted = TryFindResource("AntTextTertiaryBrush") as Brush ?? Brushes.Gray;
            var first = new DateTime(month.Year, month.Month, 1);
            var offset = ((int)first.DayOfWeek + 6) % 7;
            var start = first.AddDays(-offset);

            for (var i = 0; i < rows * 7; i++)
            {
                var date = start.AddDays(i);
                var text = new TextBlock
                {
                    Text = date.Day.ToString(),
                    FontSize = 13,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = date.Month == month.Month ? normal : muted,
                    IsHitTestVisible = false
                };
                var cell = new Border
                {
                    Height = 30,
                    // 左右不留边距：相邻的区间格子在视觉上连成一条色带；改这个值会触发布局，悬停时不能动
                    Margin = new Thickness(0, 1, 0, 1),
                    CornerRadius = new CornerRadius(4),
                    Background = Brushes.Transparent,
                    Cursor = Cursors.Hand,
                    Tag = date
                };
                cell.Child = text;
                if (!IsDateEnabled(date)) cell.Opacity = 0.4;
                else
                {
                    cell.MouseLeftButtonUp += OnCellClick;
                    cell.MouseEnter += (_, _) => SetHover(date);
                    cell.MouseLeave += (_, _) =>
                    {
                        if (_hover == date) SetHover(null);
                    };
                }

                target.Children.Add(cell);
                _cells.Add(new DayCell(date, Normalize(date), cell, text, date.Month == month.Month));
            }
        }

        private void FillMonths(int year, UniformGrid target)
        {
            for (var month = 1; month <= 12; month++)
            {
                var anchor = new DateTime(year, month, 1);
                AddBigCell(target, $"{month}月", anchor, 76, 38);
            }
        }

        private void FillQuarters(int year, UniformGrid target)
        {
            for (var quarter = 1; quarter <= 4; quarter++)
            {
                var anchor = new DateTime(year, (quarter - 1) * 3 + 1, 1);
                AddBigCell(target, $"Q{quarter}", anchor, 100, 38);
            }
        }

        private void FillYears(int firstYear, UniformGrid target)
        {
            for (var i = 0; i < 12; i++)
            {
                var anchor = new DateTime(firstYear + i, 1, 1);
                AddBigCell(target, (firstYear + i).ToString(), anchor, 76, 38);
            }
        }

        // 月 / 季 / 年这种大格子：文字居中、固定宽高，和日期格共用同一套选中与区间绘制
        private void AddBigCell(UniformGrid target, string label, DateTime anchor, double width, double height)
        {
            var text = new TextBlock
            {
                Text = label,
                FontSize = 13,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false
            };
            var cell = new Border
            {
                Width = width,
                Height = height,
                Margin = new Thickness(4),
                HorizontalAlignment = HorizontalAlignment.Center,
                CornerRadius = new CornerRadius(4),
                Background = Brushes.Transparent,
                Cursor = Cursors.Hand,
                Tag = anchor
            };
            cell.Child = text;

            if (!IsDateEnabled(anchor)) cell.Opacity = 0.4;
            else
            {
                cell.MouseLeftButtonUp += OnCellClick;
                cell.MouseEnter += (_, _) => SetHover(anchor);
                cell.MouseLeave += (_, _) =>
                {
                    if (_hover == anchor) SetHover(null);
                };
            }

            target.Children.Add(cell);
            _cells.Add(new DayCell(anchor, Normalize(anchor), cell, text, true));
        }

        private void OnCellClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is not Border { Tag: DateTime raw }) return;
            e.Handled = true;
            var date = Normalize(raw).Date;

            if (_pickingStart || StartDate is null)
            {
                // 先清掉旧的结束日期，再落新的开始值，避免中间态画出「新起点→旧终点」的错色带
                EndDate = null;
                StartDate = date + TrimTime(_spinnerStart?.Value ?? TimeSpan.Zero);
                _pickingStart = false;
                _hover = null;
                SyncTimeSpinner();
                PaintCells();

                // 带时间时停在这一步，左右两列分别改开始 / 结束时间，点「确定」才关
                return;
            }

            var start = Normalize(StartDate.Value).Date;
            var startTime = TrimTime(_spinnerStart?.Value ?? StartDate.Value.TimeOfDay);
            var endTime = TrimTime(_spinnerEnd?.Value ?? startTime);

            if (date < start)
            {
                EndDate = start + endTime;
                StartDate = date + startTime;
            }
            else
            {
                EndDate = date + endTime;
            }

            _pickingStart = true;
            _hover = null;
            SyncTimeSpinner();
            PaintCells();

            if (TimeActive) return;
            IsOpen = false;
        }

        private void SetHover(DateTime? date)
        {
            if (_hover == date) return;
            _hover = date;
            PaintCells();
        }

        private void PaintCells()
        {
            if (_painting || _cells.Count == 0) return;
            _painting = true;
            try
            {
                PaintCellsCore();
            }
            finally
            {
                _painting = false;
            }
        }

        private void PaintCellsCore()
        {
            var primary = TryFindResource("AntPrimaryBrush") as Brush ?? Brushes.DodgerBlue;
            var soft = TryFindResource("AntPrimarySoftBrush") as Brush ?? Brushes.LightBlue;
            var normal = TryFindResource("AntTextBrush") as Brush ?? Brushes.Black;
            var muted = TryFindResource("AntTextTertiaryBrush") as Brush ?? Brushes.Gray;

            var start = StartDate is { } sd ? Normalize(sd) : (DateTime?)null;
            var end = EndDate is { } ed ? Normalize(ed) : (DateTime?)null;

            // 只点了开始值（日期/周/月/年）时，用鼠标所在格预览一整段
            if (start is { } s0 && end is null && _hover is { } hover && !_pickingStart)
            {
                var h = Normalize(hover);
                if (h < s0)
                {
                    start = h;
                    end = s0;
                }
                else
                {
                    end = h;
                }
            }

            var isDay = Picker is AntDatePickerType.Date or AntDatePickerType.Week;
            foreach (var cell in _cells)
            {
                var key = cell.Key;
                var isStart = start is { } st && key == st;
                var isEnd = end is { } en && key == en;
                var inRange = start is { } a && end is { } b && key > a && key < b;

                if (isStart || isEnd)
                {
                    // 两端：主色实心，作为整段色带的端头
                    cell.Back.Background = primary;
                    cell.Back.CornerRadius = new CornerRadius(4);
                    cell.Back.BorderThickness = new Thickness(0);
                    cell.Text.Foreground = Brushes.White;
                }
                else if (inRange)
                {
                    // 中间段：主题色铺满；日期粒度左右不留缝连成一条色带，月/季/年仍保留圆角
                    cell.Back.Background = soft;
                    cell.Back.CornerRadius = isDay ? new CornerRadius(0) : new CornerRadius(4);
                    cell.Back.BorderThickness = new Thickness(0);
                    cell.Text.Foreground = normal;
                }
                else
                {
                    cell.Back.Background = Brushes.Transparent;
                    cell.Back.CornerRadius = new CornerRadius(4);
                    cell.Text.Foreground = cell.InMonth ? normal : muted;

                    // 今天：只有日期粒度描一圈主题色
                    var isToday = isDay && cell.Date.Date == DateTime.Today;
                    cell.Back.BorderBrush = isToday ? primary : Brushes.Transparent;
                    cell.Back.BorderThickness = isToday ? new Thickness(1) : new Thickness(0);
                }
            }
        }

        private bool IsDateEnabled(DateTime date)
        {
            if (MinDate is { } min && date.Date < min.Date) return false;
            if (MaxDate is { } max && date.Date > max.Date) return false;
            return true;
        }

        private sealed class DayCell
        {
            public DayCell(DateTime date, DateTime key, Border back, TextBlock text, bool inMonth)
            {
                Date = date;
                Key = key;
                Back = back;
                Text = text;
                InMonth = inMonth;
            }
            /// <summary>获取或设置 Date。<para>English: Gets or sets the Date value.</para></summary>

            public DateTime Date { get; }
            /// <summary>获取或设置 Key。<para>English: Gets or sets the Key value.</para></summary>
            public DateTime Key { get; }
            /// <summary>获取或设置 Back。<para>English: Gets or sets the Back value.</para></summary>
            public Border Back { get; }
            /// <summary>文本。<para>English: Gets or sets the Text value.</para></summary>
            public TextBlock Text { get; }
            /// <summary>获取或设置 InMonth。<para>English: Gets or sets the InMonth value.</para></summary>
            public bool InMonth { get; }
        }
    }
}
