using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using AntDesign.Wpf.Gallery.Controls;

namespace AntDesign.Wpf.Gallery.Pages
{
    public partial class DataDisplayPage : UserControl
    {
        private List<TableDemoRow> _tableRows = new();
        private const int VirtualRowCount = 100_000;
        private long _virtualBuildMs;
        private readonly List<TableDemoRow> _selectionMenuRows = new();
        private readonly HashSet<TableDemoRow> _selectionMenuSelected = new();
        private bool _syncingMenuSelection;
        private readonly List<FilterDemoRow> _filterRows = new();

        public DataDisplayPage()
        {
            InitializeComponent();
            UsageSampleInstaller.Install(this);
            Loaded += (_, _) =>
            {
                UpdateResponsiveAvatarText();
                UpdatePopoverWindowBubble();
                UpdateGifState();
                Dispatcher.BeginInvoke(new Action(CenterPopoverWindow), DispatcherPriority.Loaded);
            };
            GifDemo.FrameChanged += (_, _) => UpdateGifState();
            ResponsiveAvatar.SizeChanged += (_, _) => UpdateResponsiveAvatarText();
            PopoverWindowScroll.ScrollChanged += (_, _) => { SyncPopoverScrollBars(); UpdatePopoverWindowBubble(); };
            PopoverWindowVBar.ValueChanged += OnPopoverBarValueChanged;
            PopoverWindowHBar.ValueChanged += OnPopoverBarValueChanged;
            PopoverWindowScroll.SizeChanged += (_, _) => UpdatePopoverWindowBubble();
            PopoverWindowViewport.SizeChanged += (_, _) => UpdatePopoverWindowBubble();
            PopoverWindowTarget.SizeChanged += (_, _) => UpdatePopoverWindowBubble();
            DependencyPropertyDescriptor.FromProperty(AntPopover.IsOpenProperty, typeof(AntPopover))
                ?.AddValueChanged(HoverClickPopover, OnHoverClickPopoverOpenChanged);
            TourDemo.Steps = new[]
            {
                new AntTourStep("编辑资料", "在这里修改客户名称、联系人和备注。", TourTarget1),
                new AntTourStep("分配权限", "按角色勾选可见字段与操作权限。", TourTarget2),
                new AntTourStep("导出数据", "将当前筛选结果导出为 Excel 或 CSV。", TourTarget3)
            };
            OrdersTable.ItemsSource = new List<OrderRow>
            {
                new OrderRow("AD-20261201", "杭州云栖科技", "¥ 12,800.00", "已完成", "2026-12-01 09:24"),
                new OrderRow("AD-20261202", "上海张江软件", "¥ 8,600.00", "处理中", "2026-12-01 14:02"),
                new OrderRow("AD-20261203", "深圳南山设计", "¥ 24,500.00", "已完成", "2026-12-02 10:18"),
                new OrderRow("AD-20261204", "北京中关村数据", "¥ 5,200.00", "待付款", "2026-12-02 11:40"),
                new OrderRow("AD-20261205", "广州天河网络", "¥ 16,900.00", "已取消", "2026-12-02 12:05")
            };

            _tableRows = new List<TableDemoRow>
            {
                new TableDemoRow("AD-20261201", "杭州云栖科技", 32, "浙江省杭州市西湖区云栖小镇创业路 88 号 A 座 12 层", "¥ 12,800.00", "已完成", "2026-12-01 09:24", "客户要求 12 月 3 日前完成首轮验收，附件已同步到项目云盘。"),
                new TableDemoRow("AD-20261202", "上海张江软件", 41, "上海市浦东新区张江高科技园区科苑路 399 号", "¥ 8,600.00", "处理中", "2026-12-01 14:02", "等待客户补充开票信息，预计次日进入付款流程。"),
                new TableDemoRow("AD-20261203", "深圳南山设计", 28, "广东省深圳市南山区科技园科发路 8 号金融基地", "¥ 24,500.00", "已完成", "2026-12-02 10:18", "包含品牌升级与三套页面设计，已交付全部源文件。"),
                new TableDemoRow("AD-20261204", "北京中关村数据", 35, "北京市海淀区中关村大街 27 号中关村大厦", "¥ 5,200.00", "待付款", "2026-12-02 11:40", "账期 30 天，财务已发出付款提醒。"),
                new TableDemoRow("AD-20261205", "广州天河网络", 26, "广东省广州市天河区珠江新城华夏路 30 号", "¥ 16,900.00", "已取消", "2026-12-02 12:05", "客户临时调整年度预算，订单转为明年 Q1 重新评估。"),
                new TableDemoRow("AD-20261206", "成都高新数创", 38, "四川省成都市高新区天府大道中段 1268 号", "¥ 9,300.00", "处理中", "2026-12-03 09:12", "联调环境已开通，等待接口联调排期。"),
                new TableDemoRow("AD-20261207", "武汉光谷智能", 30, "湖北省武汉市洪山区光谷软件园 F 区", "¥ 18,200.00", "已完成", "2026-12-03 15:46", "项目已验收，维护期从 12 月 10 日开始计算。"),
                new TableDemoRow("AD-20261208", "南京江宁制造", 45, "江苏省南京市江宁区秣周东路 12 号未来网络小镇", "¥ 7,800.00", "待付款", "2026-12-04 08:30", "合同盖章版已回收，等待首付款到账。")
            };
            for (int i = 0; i < 46; i++)
            {
                _selectionMenuRows.Add(new TableDemoRow($"RK{i:00}", $"Edward King {i}", 32,
                    $"London, Park Lane no. {i}", "¥ 32.00", "", "", ""));
            }
            SelectionMenuTable.SelectionMenuItems = new[] { "Select Odd Row", "Select Even Row" };
            SelectionMenuTable.SelectionMenuItemClicked += OnSelectionMenuAction;
            SelectionMenuTable.SelectionChanged += OnSelectionMenuTableChanged;
            UpdateSelectionMenuPage();
            string[] cities = { "北京", "上海", "广州", "深圳" };
            for (int i = 0; i < 24; i++)
            {
                _filterRows.Add(new FilterDemoRow($"Edward King {i}", 24 + i % 13, cities[i % cities.Length],
                    $"{cities[i % cities.Length]}市示例路 {i} 号"));
            }
            AntTable.SetColumnSorter(FilterNameColumn, true);
            AntTable.SetColumnSorter(FilterAgeColumn, true);
            AntTable.SetColumnFilterItems(FilterCityColumn, cities);
            FilterCityColumn.CanUserSort = false;
            FilterTable.ColumnFilterChanged += OnFilterChanged;
            FilterTable.ItemsSource = _filterRows;
            MatrixTable.ItemsSource = _tableRows;
            UpdatePagedTable();
            LoadVirtualTable();

            CalendarDemo.SelectedDate = new DateTime(2026, 12, 7);
            CalendarText.Text = "已选：2026-12-07";
            CalendarDemo.SelectedDateChanged += (_, date) =>
                CalendarText.Text = "已选：" + date.ToString("yyyy-MM-dd");

            _calendarEvents = new List<CalEvent>
            {
                new(new DateTime(2026, 3, 18), "warning", "季度评审"),
                new(new DateTime(2026, 6, 25), "success", "年中复盘"),
                new(new DateTime(2026, 9, 22), "error", "版本冻结"),
                new(new DateTime(2026, 11, 11), "warning", "大促值守"),
                new(new DateTime(2026, 12, 2), "error", "灰度验证"),
                new(new DateTime(2026, 12, 8), "error", "版本发布"),
                new(new DateTime(2026, 12, 9), "warning", "设计走查"),
                new(new DateTime(2026, 12, 9), "success", "项目周会"),
                new(new DateTime(2026, 12, 10), "warning", "需求评审"),
                new(new DateTime(2026, 12, 10), "success", "测试回归"),
                new(new DateTime(2026, 12, 10), "error", "上线窗口"),
                new(new DateTime(2026, 12, 15), "warning", "项目周会"),
                new(new DateTime(2026, 12, 15), "success", "代码评审"),
                new(new DateTime(2026, 12, 15), "error", "发布窗口")
            };
            CalendarDemo.DateCellRender = date => RenderDateEvents(date, false);
            CalendarDemo.MonthCellRender = month => RenderDateEvents(month, true);

            _calendarSpans = new List<CalSpan>
            {
                new(new DateTime(2026, 12, 14), new DateTime(2026, 12, 14), "Design review", "success"),
                new(new DateTime(2026, 12, 21), new DateTime(2026, 12, 24), "Maintenance", "warning"),
                new(new DateTime(2026, 12, 30), new DateTime(2026, 12, 31), "Bug fix", "error"),
                new(new DateTime(2027, 1, 4), new DateTime(2027, 1, 8), "Sprint", "processing")
            };
            SpanCalendar.DisplayDate = new DateTime(2026, 12, 1);
            LunarCalendar.SelectedDate = DateTime.Today;
            SpanCalendar.SpanEvents = _calendarSpans.Select(s => new AntCalendarSpan
            {
                Start = s.Start,
                End = s.End,
                Text = s.Text,
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(s.Type switch
                {
                    "warning" => "#FAAD14",
                    "success" => "#52C41A",
                    "processing" => "#1677FF",
                    _ => "#FF4D4F"
                }))
            }).ToList();

            var logs = new List<ListyRow>();
            var titles = new[] { "同步订单", "刷新令牌", "拉取库存", "生成报表", "推送消息" };
            var details = new[] { "成功", "成功", "部分失败", "成功", "重试中" };
            for (var i = 1; i <= 5000; i++)
            {
                logs.Add(new ListyRow(i.ToString("D4"),
                    titles[i % titles.Length] + " #" + i,
                    details[i % details.Length],
                    "10:" + (i % 60).ToString("D2") + ":" + ((i * 7) % 60).ToString("D2")));
            }
            ListyDemo.ItemsSource = logs;
        }

        private void OnSegmentedChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SegmentedText == null || SegmentedDemo.SelectedItem is not TextBlock item) return;
            SegmentedText.Text = "当前选中：" + item.Text;
        }

        /// <summary>上方的 small / medium / large 控制下方图标开关的整体尺寸。</summary>
        private void OnSegmentedSizeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SegmentedThemeScale != null)
            {
                double scale = SegmentedSizeDemo.SelectedIndex switch
                {
                    0 => 0.72,
                    1 => 0.86,
                    _ => 1.0,
                };
                SegmentedThemeScale.ScaleX = scale;
                SegmentedThemeScale.ScaleY = scale;
            }
        }

        private void OnCarouselPositionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CarouselDotDemo == null) return;
            CarouselDotDemo.DotPosition = CarouselPositionSegment.SelectedIndex switch
            {
                0 => CarouselDotPosition.Top,
                1 => CarouselDotPosition.Bottom,
                2 => CarouselDotPosition.Left,
                _ => CarouselDotPosition.Right,
            };
        }

        private void OnStartTour(object sender, RoutedEventArgs e)
        {
            TourDemo.Current = 0;
            TourDemo.IsOpen = true;
        }

        private static readonly string[] AvatarUsers = { "Edward", "Ant Design", "豆包", "A" };
        private static readonly double[] AvatarGaps = { 4, 8, 2 };
        private int _avatarUserIndex;
        private DispatcherTimer? _popoverWindowTimer;
        private double _popoverScrollTarget;
        private bool _syncingPopoverScrollBars;
        private bool _smoothBubbleShown;
        private DispatcherTimer? _smoothBubbleHideTimer;
        private DispatcherTimer? _hoverClickTimer;
        private DispatcherTimer? _hoverClickCloseTimer;
        private bool _hoverClickClickMode;
        private int _avatarGapIndex;
        private readonly List<CalEvent> _calendarEvents = new();
        private readonly List<CalSpan> _calendarSpans = new();

        private object? RenderDateEvents(DateTime date, bool monthCell)
        {
            var events = _calendarEvents.Where(e => monthCell
                ? e.Date.Year == date.Year && e.Date.Month == date.Month
                : e.Date.Date == date.Date).ToList();
            if (events.Count == 0) return null;

            var panel = new StackPanel();
            panel.SetValue(System.Windows.Documents.TextElement.ForegroundProperty,
                FindResource("AntTextSecondaryBrush"));
            foreach (var item in events.Take(3))
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 1, 0, 0) };
                row.Children.Add(new Border
                {
                    Width = 6,
                    Height = 6,
                    CornerRadius = new CornerRadius(3),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 4, 0),
                    Background = new SolidColorBrush(item.Type switch
                    {
                        "warning" => (Color)ColorConverter.ConvertFromString("#FAAD14"),
                        "success" => (Color)ColorConverter.ConvertFromString("#52C41A"),
                        _ => (Color)ColorConverter.ConvertFromString("#FF4D4F")
                    })
                });
                row.Children.Add(new TextBlock
                {
                    Text = item.Text,
                    FontSize = 11,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    MaxWidth = monthCell ? 168 : 66
                });
                panel.Children.Add(row);
            }

            if (events.Count > 3)
            {
                panel.Children.Add(new TextBlock
                {
                    Text = "+" + (events.Count - 3),
                    FontSize = 10,
                    Margin = new Thickness(10, 1, 0, 0),
                    Foreground = (Brush)FindResource("AntTextTertiaryBrush")
                });
            }

            return panel;
        }

        private void OnChangeAvatarUser(object sender, RoutedEventArgs e)
        {
            _avatarUserIndex = (_avatarUserIndex + 1) % AvatarUsers.Length;
            AdjustableAvatar.Content = AvatarUsers[_avatarUserIndex];
        }

        private void OnChangeAvatarGap(object sender, RoutedEventArgs e)
        {
            _avatarGapIndex = (_avatarGapIndex + 1) % AvatarGaps.Length;
            AdjustableAvatar.Gap = AvatarGaps[_avatarGapIndex];
            AvatarGapText.Text = "Gap = " + AvatarGaps[_avatarGapIndex].ToString("0");
        }

        private void OnHoverClickButtonEnter(object sender, MouseEventArgs e)
        {
            _hoverClickCloseTimer?.Stop();
            if (_hoverClickClickMode) return;
            _hoverClickTimer?.Stop();
            _hoverClickTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            _hoverClickTimer.Tick += (_, _) =>
            {
                _hoverClickTimer?.Stop();
                if (_hoverClickClickMode) return;
                ShowHoverClickCard(false);
                HoverClickPopover.IsOpen = true;
            };
            _hoverClickTimer.Start();
        }

        private void OnHoverClickButtonLeave(object sender, MouseEventArgs e)
        {
            _hoverClickTimer?.Stop();
            if (_hoverClickClickMode) return;
            // Popup 打开会抢走鼠标，直接关闭会形成「开-关-开」闪烁；
            // 延迟并轮询指针，仍停在按钮或气泡里就保持打开。
            _hoverClickCloseTimer ??= new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(160) };
            _hoverClickCloseTimer.Tick -= OnHoverClickCloseTick;
            _hoverClickCloseTimer.Tick += OnHoverClickCloseTick;
            _hoverClickCloseTimer.Start();
        }

        private void OnHoverClickCloseTick(object? sender, EventArgs e)
        {
            if (_hoverClickClickMode || !HoverClickPopover.IsOpen)
            {
                _hoverClickCloseTimer?.Stop();
                return;
            }
            if (HoverClickPopover.IsPointerOverTriggerOrBubble) return;
            _hoverClickCloseTimer?.Stop();
            HoverClickPopover.IsOpen = false;
        }

        private void OnHoverClickButtonClick(object sender, RoutedEventArgs e)
        {
            _hoverClickTimer?.Stop();
            _hoverClickCloseTimer?.Stop();
            if (_hoverClickClickMode && HoverClickPopover.IsOpen)
            {
                HoverClickPopover.IsOpen = false;
                _hoverClickClickMode = false;
                return;
            }
            _hoverClickClickMode = true;
            ShowHoverClickCard(true);
            HoverClickPopover.IsOpen = true;
        }

        private void ShowHoverClickCard(bool click)
        {
            HoverClickPopover.Title = click ? "Click title" : "Hover title";
            HoverClickHoverCard.Visibility = click ? Visibility.Collapsed : Visibility.Visible;
            HoverClickClickCard.Visibility = click ? Visibility.Visible : Visibility.Collapsed;
        }

        private void OnHoverClickPopoverOpenChanged(object? sender, EventArgs e)
        {
            if (!HoverClickPopover.IsOpen) _hoverClickClickMode = false;
        }

        private void OnCloseHoverClickPopover(object sender, MouseButtonEventArgs e)
        {
            HoverClickPopover.IsOpen = false;
            _hoverClickClickMode = false;
            e.Handled = true;
        }

        private void OnPopoverSmoothButtonEnter(object sender, MouseEventArgs e)
        {
            if (sender is not FrameworkElement button) return;
            _smoothBubbleHideTimer?.Stop();

            // 先量气泡，再按目标按钮算出落点
            PopoverSmoothBubble.Visibility = Visibility.Visible;
            PopoverSmoothBubble.UpdateLayout();
            var bw = PopoverSmoothBubble.ActualWidth;
            var bh = PopoverSmoothBubble.ActualHeight;

            var origin = button.TransformToAncestor(PopoverSmoothCanvas).Transform(new Point(0, 0));
            var x = origin.X + button.ActualWidth / 2 - bw / 2;
            x = Math.Max(6, Math.Min(PopoverSmoothCanvas.ActualWidth - bw - 6, x));
            var y = origin.Y < PopoverSmoothCanvas.ActualHeight / 2
                ? origin.Y - 10 - bh
                : origin.Y + button.ActualHeight + 10;
            y = Math.Max(6, Math.Min(PopoverSmoothCanvas.ActualHeight - bh - 6, y));

            // 从气泡当前真实位置开始平移，中途不淡出，避免看起来像关闭再打开
            var moving = _smoothBubbleShown;
            var current = moving
                ? PopoverSmoothBubble.TransformToAncestor(PopoverSmoothCanvas).Transform(new Point(0, 0))
                : new Point(x, y);

            PopoverSmoothBubble.BeginAnimation(Canvas.LeftProperty, null);
            PopoverSmoothBubble.BeginAnimation(Canvas.TopProperty, null);
            PopoverSmoothBubble.BeginAnimation(OpacityProperty, null);
            PopoverSmoothShift.BeginAnimation(TranslateTransform.XProperty, null);
            PopoverSmoothShift.BeginAnimation(TranslateTransform.YProperty, null);
            PopoverSmoothShift.X = 0;
            PopoverSmoothShift.Y = 0;
            Canvas.SetLeft(PopoverSmoothBubble, current.X);
            Canvas.SetTop(PopoverSmoothBubble, current.Y);

            if (moving)
            {
                var duration = TimeSpan.FromMilliseconds(360);
                var ease = new SineEase { EasingMode = EasingMode.EaseInOut };
                PopoverSmoothBubble.BeginAnimation(Canvas.LeftProperty,
                    new DoubleAnimation(current.X, x, duration) { EasingFunction = ease });
                PopoverSmoothBubble.BeginAnimation(Canvas.TopProperty,
                    new DoubleAnimation(current.Y, y, duration) { EasingFunction = ease });
                PopoverSmoothBubble.Opacity = 1;
            }
            else
            {
                Canvas.SetLeft(PopoverSmoothBubble, x);
                Canvas.SetTop(PopoverSmoothBubble, y);
                PopoverSmoothBubble.Opacity = 0;
                PopoverSmoothBubble.BeginAnimation(OpacityProperty,
                    new DoubleAnimation(1, TimeSpan.FromMilliseconds(180))
                    {
                        EasingFunction = new SineEase { EasingMode = EasingMode.EaseOut }
                    });
            }
            _smoothBubbleShown = true;
        }

        private void OnPopoverSmoothPanelEnter(object sender, MouseEventArgs e)
        {
            _smoothBubbleHideTimer?.Stop();
            if (_smoothBubbleShown)
            {
                PopoverSmoothBubble.BeginAnimation(OpacityProperty,
                    new DoubleAnimation(PopoverSmoothBubble.Opacity, 1, TimeSpan.FromMilliseconds(100)));
            }
        }

        private void OnPopoverSmoothPanelLeave(object sender, MouseEventArgs e)
        {
            _smoothBubbleHideTimer?.Stop();
            _smoothBubbleHideTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(120) };
            _smoothBubbleHideTimer.Tick += (_, _) =>
            {
                _smoothBubbleHideTimer?.Stop();
                var fade = new DoubleAnimation(PopoverSmoothBubble.Opacity, 0, TimeSpan.FromMilliseconds(140));
                fade.Completed += (_, _) =>
                {
                    if (PopoverSmoothBubble.Opacity <= 0.01)
                    {
                        PopoverSmoothBubble.Visibility = Visibility.Collapsed;
                        _smoothBubbleShown = false;
                    }
                };
                PopoverSmoothBubble.BeginAnimation(OpacityProperty, fade);
            };
            _smoothBubbleHideTimer.Start();
        }

        private void OnQRCodeRefresh(object? sender, EventArgs e)
        {
            if (sender is AntQRCode code) code.Status = QRCodeStatus.Active;
        }

        private void ResizeQRCode(double delta)
        {
            if (QRCodeSizedDemo == null) return;
            QRCodeSizedDemo.Size = Math.Max(96, Math.Min(240, QRCodeSizedDemo.Size + delta));
            if (QRCodeSizeText != null) QRCodeSizeText.Text = $"当前尺寸 {QRCodeSizedDemo.Size:0}";
        }

        private void OnQRCodeSmallerClick(object sender, RoutedEventArgs e) => ResizeQRCode(-16);

        private void OnQRCodeLargerClick(object sender, RoutedEventArgs e) => ResizeQRCode(16);

        private void OnQRCodeErrorLevelClick(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not string tag ||
                !Enum.TryParse<QrErrorLevel>(tag, out var level) || QRCodeErrorDemo == null) return;

            QRCodeErrorDemo.ErrorLevel = level;
            var active = (Brush)FindResource("AntPrimaryBrush");
            foreach (var item in new[] { QrLevelL, QrLevelM, QrLevelQ, QrLevelH })
            {
                bool selected = ReferenceEquals(item, button);
                if (selected)
                {
                    item.Background = active;
                    item.BorderBrush = active;
                    item.Foreground = Brushes.White;
                }
                else
                {
                    item.SetResourceReference(Control.BackgroundProperty, "AntBgContainerBrush");
                    item.SetResourceReference(Control.BorderBrushProperty, "AntBorderSecondaryBrush");
                    item.SetResourceReference(Control.ForegroundProperty, "AntTextBrush");
                }
            }
        }

        private void OnQRCodeValueChanged(object sender, TextChangedEventArgs e)
        {
            if (QRCodeDemo == null) return;
            var text = QRCodeValueInput.Text;
            if (Encoding.UTF8.GetByteCount(text) > 62)
            {
                QRCodeContentText.Text = "内容过长：最多 62 字节（版本 4 / M 级）";
                QRCodeContentText.Foreground = (Brush)FindResource("AntErrorBrush");
                return;
            }
            QRCodeContentText.Foreground = (Brush)FindResource("AntTextTertiaryBrush");
            QRCodeContentText.Text = string.IsNullOrEmpty(text) ? "内容：（空）" : "内容：" + text;
            QRCodeDemo.Value = text;
        }

        private void CenterPopoverWindow()
        {
            if (PopoverWindowScroll == null) return;
            PopoverWindowScroll.ScrollToHorizontalOffset(Math.Max(0, PopoverWindowScroll.ScrollableWidth / 2));
            PopoverWindowScroll.ScrollToVerticalOffset(Math.Max(0, PopoverWindowScroll.ScrollableHeight / 2));
            SyncPopoverScrollBars();
            UpdatePopoverWindowBubble();
        }

        private void SyncPopoverScrollBars()
        {
            _syncingPopoverScrollBars = true;
            PopoverWindowVBar.Maximum = PopoverWindowScroll.ScrollableHeight;
            PopoverWindowVBar.ViewportSize = PopoverWindowScroll.ViewportHeight;
            PopoverWindowVBar.Value = PopoverWindowScroll.VerticalOffset;
            PopoverWindowHBar.Maximum = PopoverWindowScroll.ScrollableWidth;
            PopoverWindowHBar.ViewportSize = PopoverWindowScroll.ViewportWidth;
            PopoverWindowHBar.Value = PopoverWindowScroll.HorizontalOffset;
            _syncingPopoverScrollBars = false;
        }

        private void OnPopoverBarValueChanged(object? sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_syncingPopoverScrollBars) return;
            PopoverWindowScroll.ScrollToVerticalOffset(PopoverWindowVBar.Value);
            PopoverWindowScroll.ScrollToHorizontalOffset(PopoverWindowHBar.Value);
            UpdatePopoverWindowBubble();
        }

        private void OnPopoverWindowScrollClick(object sender, RoutedEventArgs e)
        {
            _popoverWindowTimer?.Stop();
            var max = PopoverWindowScroll.ScrollableHeight;
            if (max <= 0) return;
            if (PopoverWindowScroll.VerticalOffset >= max - 1)
            {
                PopoverWindowScroll.ScrollToVerticalOffset(0);
                UpdatePopoverWindowBubble();
                return;
            }

            _popoverScrollTarget = Math.Min(max, PopoverWindowScroll.VerticalOffset + 160);
            _popoverWindowTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            _popoverWindowTimer.Tick += (_, _) =>
            {
                var next = Math.Min(PopoverWindowScroll.VerticalOffset + 4, _popoverScrollTarget);
                PopoverWindowScroll.ScrollToVerticalOffset(next);
                if (next >= _popoverScrollTarget - 0.1) _popoverWindowTimer?.Stop();
            };
            _popoverWindowTimer.Start();
        }

        /// <summary>模拟窗体：气泡跟随滚动、贴边自动翻转，完全滚出视口时一并隐藏。</summary>
        private void UpdatePopoverWindowBubble()
        {
            if (PopoverWindowBubble == null || PopoverWindowArrow == null) return;
            var vw = PopoverWindowOverlay.ActualWidth;
            var vh = PopoverWindowOverlay.ActualHeight;
            if (vw <= 0 || vh <= 0)
            {
                vw = PopoverWindowViewport.ActualWidth;
                vh = PopoverWindowViewport.ActualHeight;
            }
            if (vw <= 0 || vh <= 0) return;

            PopoverWindowBubble.Visibility = Visibility.Visible;
            PopoverWindowBubble.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            var bw = PopoverWindowBubble.DesiredSize.Width;
            var bh = PopoverWindowBubble.DesiredSize.Height;

            Point origin;
            try
            {
                origin = PopoverWindowTarget.TransformToAncestor(PopoverWindowViewport)
                    .Transform(new Point(0, 0));
            }
            catch (InvalidOperationException)
            {
                return;
            }

            var tw = PopoverWindowTarget.ActualWidth;
            var th = PopoverWindowTarget.ActualHeight;
            if (origin.Y + th <= 0 || origin.Y >= vh || origin.X + tw <= 0 || origin.X >= vw)
            {
                PopoverWindowBubble.Visibility = Visibility.Collapsed;
                PopoverWindowArrow.Visibility = Visibility.Collapsed;
                return;
            }

            const double gap = 8;
            const double edge = 6;
            var above = origin.Y - gap - bh >= edge;
            var top = above ? origin.Y - gap - bh : origin.Y + th + gap;
            var left = origin.X + tw / 2 - bw / 2;
            left = Math.Max(edge, Math.Min(left, Math.Max(edge, vw - bw - edge)));

            Canvas.SetLeft(PopoverWindowBubble, left);
            Canvas.SetTop(PopoverWindowBubble, top);

            var arrowCenter = Math.Max(left + 12, Math.Min(origin.X + tw / 2, left + bw - 12));
            Canvas.SetLeft(PopoverWindowArrow, arrowCenter - 6);
            Canvas.SetTop(PopoverWindowArrow, above ? top + bh - 1 : top - 5);
            PopoverWindowArrow.Data = Geometry.Parse(above
                ? "M 0,0 L 6,6 L 12,0 Z"
                : "M 0,6 L 6,0 L 12,6 Z");

            PopoverWindowBubble.Visibility = Visibility.Visible;
            PopoverWindowArrow.Visibility = Visibility.Visible;
        }

        private void UpdateResponsiveAvatarText()
        {
            if (ResponsiveAvatarText == null || ResponsiveAvatar == null) return;
            ResponsiveAvatarText.Text = "当前 " + ResponsiveAvatar.AvatarSize.ToString("0") + "px";
        }

        // ===== GifImage 动图演示 =====

        private void OnGifPlayPause(object sender, RoutedEventArgs e)
        {
            GifDemo.IsPlaying = !GifDemo.IsPlaying;
            UpdateGifState();
        }

        private void OnGifRestart(object sender, RoutedEventArgs e)
        {
            GifDemo.IsPlaying = true;
            GifDemo.Restart();
            UpdateGifState();
        }

        private void UpdateGifState()
        {
            if (GifFrameText == null || GifPlayButton == null) return;
            string state = GifDemo.IsPlaying ? "播放中" : "已暂停";
            GifFrameText.Text = $"GIF · {state} · 第 {GifDemo.CurrentFrameIndex + 1} / {GifDemo.FrameCount} 帧";

            string playText = GifDemo.IsPlaying ? "暂停" : "播放";
            if (!Equals(GifPlayButton.Content, playText)) GifPlayButton.Content = playText;
        }

        private void OnTreeItemMoved(object? sender, AntTreeItemMovedEventArgs e)
        {
            if (DragTreeHint == null) return;
            var mode = e.Position switch
            {
                AntTreeDropPosition.Before => "之前",
                AntTreeDropPosition.After => "之后",
                _ => "内部"
            };
            DragTreeHint.Text = $"最近一次：{e.Item.Header} → {e.Target.Header} {mode}";
        }

        private async void OnTreeLoadNode(object? sender, AntTreeNodeLoadEventArgs e)
        {
            var tag = e.Node.Tag as string ?? string.Empty;
            if (AsyncTreeHint != null)
                AsyncTreeHint.Text = $"正在加载 {e.Node.Header} …";
            await Task.Delay(900);

            IEnumerable<TreeViewItem> children = tag switch
            {
                "a" => new[]
                {
                    new TreeViewItem { Header = "Tree Node" },
                    LoadableNode("Expand to load", "a-child")
                },
                "b" => new[]
                {
                    LoadableNode("Expand to load", "b-child")
                },
                "a-child" or "b-child" => new[]
                {
                    new TreeViewItem { Header = "Tree Node" }
                },
                _ => Array.Empty<TreeViewItem>()
            };

            e.SetChildren(children);
            if (AsyncTreeHint != null)
                AsyncTreeHint.Text = $"已加载 {e.Node.Header} 的子节点";
        }

        private static TreeViewItem LoadableNode(string header, string tag)
        {
            var node = new TreeViewItem { Header = header, Tag = tag };
            AntTree.SetIsLoadable(node, true);
            return node;
        }

        private void OnTreeSearchChanged(object sender, TextChangedEventArgs e)
        {
            if (SearchTree == null) return;
            SearchTree.SearchValue = TreeSearchBox.Text;
        }

        private void OnSelectionTableChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SelectionSummary == null) return;
            SelectionSummary.Text = $"已选 {SelectionTable.SelectedItems.Count} 行";
        }

        private void OnSelectionMenuTableChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_syncingMenuSelection) return;
            foreach (var item in SelectionMenuTable.Items)
            {
                if (item is not TableDemoRow row) continue;
                if (SelectionMenuTable.SelectedItems.Contains(item)) _selectionMenuSelected.Add(row);
                else _selectionMenuSelected.Remove(row);
            }
            UpdateSelectionMenuSummary();
        }

        private void OnSelectionMenuAction(object? sender, AntTableSelectionMenuItemEventArgs e)
        {
            e.Handled = true;
            switch (e.Text)
            {
                case "全选所有":
                    _selectionMenuSelected.Clear();
                    foreach (var row in _selectionMenuRows) _selectionMenuSelected.Add(row);
                    break;
                case "反选当页":
                    foreach (var row in CurrentSelectionMenuPage())
                    {
                        if (!_selectionMenuSelected.Add(row)) _selectionMenuSelected.Remove(row);
                    }
                    break;
                case "清空所有":
                    _selectionMenuSelected.Clear();
                    break;
                case "Select Odd Row":
                    _selectionMenuSelected.Clear();
                    for (int i = 0; i < _selectionMenuRows.Count; i += 2) _selectionMenuSelected.Add(_selectionMenuRows[i]);
                    break;
                case "Select Even Row":
                    _selectionMenuSelected.Clear();
                    for (int i = 1; i < _selectionMenuRows.Count; i += 2) _selectionMenuSelected.Add(_selectionMenuRows[i]);
                    break;
                default:
                    return;
            }
            ApplySelectionMenuToPage();
        }

        private List<TableDemoRow> CurrentSelectionMenuPage()
        {
            int page = Math.Max(1, SelectionMenuPager.PageIndex);
            return _selectionMenuRows.Skip((page - 1) * SelectionMenuPager.PageSize)
                .Take(SelectionMenuPager.PageSize).ToList();
        }

        private void UpdateSelectionMenuPage()
        {
            if (SelectionMenuTable == null || SelectionMenuPager == null) return;
            _syncingMenuSelection = true;
            var pageRows = CurrentSelectionMenuPage();
            SelectionMenuTable.ItemsSource = pageRows;
            SelectionMenuTable.SelectedItems.Clear();
            foreach (var row in pageRows)
            {
                if (_selectionMenuSelected.Contains(row)) SelectionMenuTable.SelectedItems.Add(row);
            }
            Dispatcher.BeginInvoke(new Action(() =>
            {
                _syncingMenuSelection = false;
                UpdateSelectionMenuSummary();
            }), DispatcherPriority.Loaded);
        }

        private void ApplySelectionMenuToPage()
        {
            _syncingMenuSelection = true;
            SelectionMenuTable.SelectedItems.Clear();
            foreach (var item in SelectionMenuTable.Items)
            {
                if (item is TableDemoRow row && _selectionMenuSelected.Contains(row))
                    SelectionMenuTable.SelectedItems.Add(item);
            }
            _syncingMenuSelection = false;
            UpdateSelectionMenuSummary();
        }

        private void UpdateSelectionMenuSummary()
        {
            if (SelectionMenuSummary != null)
                SelectionMenuSummary.Text = $"已选 {_selectionMenuSelected.Count} / {_selectionMenuRows.Count} 行";
        }

        private void OnSelectionMenuPageChanged(object? sender, EventArgs e) => UpdateSelectionMenuPage();

        private void OnFilterChanged(object? sender, AntTableColumnFilterEventArgs e)
        {
            if (!ReferenceEquals(e.Column, FilterCityColumn)) return;
            var source = e.IsReset
                ? _filterRows
                : _filterRows.Where(r => e.SelectedValues.Contains(r.City)).ToList();
            FilterTable.ItemsSource = source;
            FilterSummary.Text = $"共 {source.Count()} 条";
        }

        private void OnSelectAllRows(object sender, RoutedEventArgs e) => SelectionTable.SelectAllRows();

        private void OnClearRows(object sender, RoutedEventArgs e) => SelectionTable.ClearSelection();

        private void OnTablePageChanged(object? sender, EventArgs e)
        {
            UpdatePagedTable();
        }

        /// <summary>
        /// 生成 10 万行数据喂给虚拟化表格，并统计「生成耗时」与「当前已实例化行数」，
        /// 用来直观证明行虚拟化生效（实例化行数量级远小于数据总量）。
        /// </summary>
        private void LoadVirtualTable()
        {
            if (VirtualTable == null) return;

            string[] cities = { "北京", "上海", "广州", "深圳", "杭州", "成都", "武汉", "西安" };
            string[] states = { "已完成", "处理中", "待付款", "已取消" };
            var rnd = new Random(20261217);
            var rows = new List<VirtualRow>(VirtualRowCount);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 1; i <= VirtualRowCount; i++)
            {
                rows.Add(new VirtualRow(
                    i,
                    $"AD-{20260000 + i}",
                    $"客户 {i % 997:D3} 号企业",
                    cities[i % cities.Length],
                    "¥ " + (rnd.Next(300, 96000)).ToString("N0") + ".00",
                    states[i % states.Length]));
            }

            VirtualTable.ItemsSource = rows;
            watch.Stop();
            _virtualBuildMs = watch.ElapsedMilliseconds;
            UpdateVirtualTableHint();

            // 滚动后已实例化的行会换一批，刷新统计
            VirtualTable.AddHandler(ScrollViewer.ScrollChangedEvent,
                new ScrollChangedEventHandler((_, _) => UpdateVirtualTableHint()));
            VirtualTable.Loaded += (_, _) => Dispatcher.BeginInvoke(new Action(UpdateVirtualTableHint), DispatcherPriority.Background);
        }

        private void UpdateVirtualTableHint()
        {
            if (VirtualTableHint == null || VirtualTable == null) return;
            int realized = VirtualTable.RealizedRowCount;
            VirtualTableHint.Text = $"数据量 {VirtualRowCount:N0} 行 · 生成耗时 {_virtualBuildMs} ms · 当前已实例化行 {realized} 个" +
                                    $" · 虚拟化 {(VirtualTable.EnableVirtualization ? "开" : "关")}（Recycling 复用容器，滚动时实例化行数保持这个量级）";
        }

        private void UpdatePagedTable()
        {
            if (PagedTable == null || TablePager == null) return;
            int page = Math.Max(1, TablePager.PageIndex);
            PagedTable.ItemsSource = _tableRows
                .Skip((page - 1) * TablePager.PageSize)
                .Take(TablePager.PageSize)
                .ToList();
        }

        /// <summary>为数据展示页每个组件章节追加只读 C# 调用示例。</summary>
    }

    public record CalEvent(DateTime Date, string Type, string Text);

    public record CalSpan(DateTime Start, DateTime End, string Text, string Type);

    public class FilterDemoRow
    {
        public FilterDemoRow(string name, int age, string city, string address)
        {
            Name = name;
            Age = age;
            City = city;
            Address = address;
        }

        public string Name { get; }
        public int Age { get; }
        public string City { get; }
        public string Address { get; }
    }

    public class TableDemoRow
    {
        public TableDemoRow(string id, string name, int age, string address, string amount, string status,
            string createdAt, string detail)
        {
            Id = id;
            Name = name;
            Age = age;
            Address = address;
            Amount = amount;
            Status = status;
            CreatedAt = createdAt;
            Detail = detail;
        }

        public string Id { get; }
        public string Name { get; }
        public int Age { get; }
        public string Address { get; }
        public string Amount { get; }
        public string Status { get; }
        public string CreatedAt { get; }
        public string Detail { get; }
    }

    /// <summary>
    /// 虚拟化表格的行模型（10 万行演示用，只读属性以配合 Recycling 复用容器）。
    /// <para>Row model for the virtualized table demo (100k rows, read-only so containers recycle safely).</para>
    /// </summary>
    public sealed class VirtualRow
    {
        public VirtualRow(int id, string code, string customer, string city, string amount, string state)
        {
            Id = id;
            Code = code;
            Customer = customer;
            City = city;
            Amount = amount;
            State = state;
        }

        public int Id { get; }
        public string Code { get; }
        public string Customer { get; }
        public string City { get; }
        public string Amount { get; }
        public string State { get; }
    }

    public class OrderRow
    {
        public OrderRow(string id, string customer, string amount, string state, string createdAt)
        {
            Id = id;
            Customer = customer;
            Amount = amount;
            State = state;
            CreatedAt = createdAt;
        }

        public string Id { get; }
        public string Customer { get; }
        public string Amount { get; }
        public string State { get; }
        public string CreatedAt { get; }
    }

    public class ListyRow
    {
        public ListyRow(string index, string title, string detail, string time)
        {
            Index = index;
            Title = title;
            Detail = detail;
            Time = time;
        }

        public string Index { get; }
        public string Title { get; }
        public string Detail { get; }
        public string Time { get; }
    }
}


