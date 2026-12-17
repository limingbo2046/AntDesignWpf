using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using AntDesign.Wpf;

namespace AntDesign.Wpf.Gallery
{
    /// <summary>
    /// Gallery 主窗体：只负责页面宿主、导航、锚点目录与主题入口。
    /// 页面按需创建（见 <see cref="GalleryPages"/>），截图管线在 MainWindow.Capture.cs。
    /// </summary>
    public partial class MainWindow : AntWindow
    {
        private readonly UserControl?[] _pages = new UserControl?[GalleryPages.Count];
        private readonly List<AnchorEntry> _anchorEntries = new();
        private readonly Dictionary<int, AnchorCache> _anchorCache = new();
        private readonly DispatcherTimer _anchorResizeTimer;

        private AnchorEntry? _pinnedAnchor;
        private DateTime _pinTime;
        private int _currentPage = GalleryPages.Overview;
        private int _colorIndex;

        private bool _isNavigating;
        private int _pendingPage = -1;
        private bool _isCaptureMode;

        public MainWindow()
        {
            InitializeComponent();

            _anchorResizeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(180) };
            _anchorResizeTimer.Tick += (_, _) =>
            {
                _anchorResizeTimer.Stop();
                BuildAnchors(_currentPage);
            };

            LogoMenuItems = GalleryPages.Titles;
            LogoMenuItemSelected += OnLogoMenuItemSelected;

            ContentScroll.ScrollChanged += (_, _) => OnContentScrolled();
            ContentScroll.PreviewMouseWheel += (_, _) => _pinnedAnchor = null;
            ContentScroll.PreviewMouseLeftButtonDown += (_, _) => _pinnedAnchor = null;

            // 宽度变化会改变章节的纵坐标，锚点缓存必须失效；用定时器合并连续的 resize 事件
            ContentScroll.SizeChanged += (_, _) =>
            {
                _anchorResizeTimer.Stop();
                _anchorResizeTimer.Start();
            };

            ShowPage(GalleryPages.Overview);

            // 适配小屏 / 高 DPI：窗口不超过工作区
            Width = Math.Max(840, Math.Min(1320, SystemParameters.WorkArea.Width - 24));
            Height = Math.Max(600, Math.Min(880, SystemParameters.WorkArea.Height - 24));

            HandleCommandLine(Environment.GetCommandLineArgs());

            // 启动稳定后趁空闲逐个预建分类页，把「首次点开分类」的解析开销提前消化掉
            if (!_isCaptureMode)
            {
                Loaded += async (_, _) =>
                {
                    await Task.Delay(1200);
                    await PrewarmPagesAsync();
                };
            }
        }

        private void HandleCommandLine(string[] args)
        {
            // 直接打开某一页：--page <页序号>，便于交互验证（走与点击菜单相同的加载流程）
            var pageArg = Array.IndexOf(args, "--page");
            if (pageArg >= 0 && pageArg + 1 < args.Length && int.TryParse(args[pageArg + 1], out var startPage)
                && startPage >= 0 && startPage < GalleryPages.Count)
                _ = NavigateToAsync(startPage);

            int shots = Array.IndexOf(args, "--shots");
            if (shots >= 0 && shots + 1 < args.Length)
            {
                _isCaptureMode = true;
                var dir = args[shots + 1];
                Loaded += async (_, _) => await CaptureShots(dir);
                return;
            }

            // 只拍一个控件自身：--snapel <页序号> <控件名> <输出路径>，不受窗口可视区裁切
            int snapElement = Array.IndexOf(args, "--snapel");
            if (snapElement >= 0 && snapElement + 3 < args.Length
                && int.TryParse(args[snapElement + 1], out var elementPage))
            {
                _isCaptureMode = true;
                Loaded += async (_, _) => await CaptureElement(elementPage, args[snapElement + 2], args[snapElement + 3]);
                return;
            }

            // 只拍一个控件：--snap <页序号> <控件名> <输出路径>，省掉整站重拍
            int snap = Array.IndexOf(args, "--snap");
            if (snap >= 0 && snap + 3 < args.Length
                && int.TryParse(args[snap + 1], out var pageIndex))
            {
                _isCaptureMode = true;
                Loaded += async (_, _) => await CaptureOne(pageIndex, args[snap + 2], args[snap + 3]);
                return;
            }

            // 框选截图：--brush <页序号> <控件名> <x1比例> <x2比例> <输出路径> [drag|filtered]
            int brush = Array.IndexOf(args, "--brush");
            if (brush >= 0 && brush + 5 < args.Length
                && int.TryParse(args[brush + 1], out var brushPage)
                && double.TryParse(args[brush + 3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var b1)
                && double.TryParse(args[brush + 4], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var b2))
            {
                _isCaptureMode = true;
                var mode = brush + 6 < args.Length ? args[brush + 6] : "drag";
                Loaded += async (_, _) => await CaptureBrush(brushPage, args[brush + 2], b1, b2, mode, args[brush + 5]);
                return;
            }

            // 滑块截图：--slider <页序号> <控件名> <x1比例> <x2比例> <输出路径>
            int slider = Array.IndexOf(args, "--slider");
            if (slider >= 0 && slider + 5 < args.Length
                && int.TryParse(args[slider + 1], out var sliderPage)
                && double.TryParse(args[slider + 3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var s1)
                && double.TryParse(args[slider + 4], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var s2))
            {
                _isCaptureMode = true;
                Loaded += async (_, _) => await CaptureSlider(sliderPage, args[slider + 2], s1, s2, args[slider + 5]);
                return;
            }

            // 点击取值截图：--click <页序号> <控件名> <x比例> <输出路径>
            int click = Array.IndexOf(args, "--click");
            if (click >= 0 && click + 4 < args.Length
                && int.TryParse(args[click + 1], out var clickPage)
                && double.TryParse(args[click + 3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var cx))
            {
                _isCaptureMode = true;
                Loaded += async (_, _) => await CaptureClick(clickPage, args[click + 2], cx, args[click + 4]);
                return;
            }

            // 悬停截图：--hover <页序号> <控件名> <相对x> <相对y> <输出路径>，把真实鼠标移到控件内再拍
            int hover = Array.IndexOf(args, "--hover");
            if (hover >= 0 && hover + 5 < args.Length
                && int.TryParse(args[hover + 1], out var hoverPage)
                && double.TryParse(args[hover + 3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var hx)
                && double.TryParse(args[hover + 4], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var hy))
            {
                _isCaptureMode = true;
                Loaded += async (_, _) => await CaptureHover(hoverPage, args[hover + 2], hx, hy, args[hover + 5]);
                return;
            }

            // 正常启动默认最大化；截图模式保持固定 1320×880 画布
            WindowState = WindowState.Maximized;
        }

        private void OnLogoMenuItemSelected(string text)
        {
            int index = Array.IndexOf(GalleryPages.Titles, text);
            if (index < 0) return;
            SelectedLogoMenuItem = text;
            _ = NavigateToAsync(index);
        }

        /// <summary>
        /// 交互式切页：已建好的页面立即切换；首次进入的页面先显示加载遮罩，
        /// 让提示先绘制出来，再做耗时的 XAML 解析与首帧布局。
        /// </summary>
        private async Task NavigateToAsync(int index)
        {
            if (index < 0 || index >= GalleryPages.Count) return;

            // 正在加载时只记住最后一次点击，避免连续点击排队构建多个页面
            if (_isNavigating)
            {
                _pendingPage = index;
                return;
            }

            _isNavigating = true;
            try
            {
                int target = index;
                while (true)
                {
                    _pendingPage = -1;
                    await ShowPageAsync(target);
                    if (_pendingPage < 0 || _pendingPage == target) break;
                    target = _pendingPage;
                }
            }
            finally
            {
                _isNavigating = false;
                HideLoading();
            }
        }

        private async Task ShowPageAsync(int index)
        {
            // 页面实例已存在（含空闲预热建好的）：只剩挂载、可见性切换与首帧布局，
            // 实测足够快，不再闪一层加载遮罩
            if (_pages[index] != null)
            {
                ShowPage(index);
                return;
            }

            // 标题先改，让点击立刻有反馈
            PageTitle.Text = GalleryPages.Titles[index];
            PageSubtitle.Text = GalleryPages.Subtitles[index];
            ShowLoading(GalleryPages.Titles[index]);

            // 让遮罩完成一次绘制，用户不会盯着冻住的旧页面
            await Dispatcher.Yield(DispatcherPriority.Render);

            // WPF 控件只能在 UI 线程创建，这里无法真正并行；
            // 遮罩 + 空闲预热配合，把等待变成「看得见」的加载而不是无响应
            EnsurePage(index);
            ShowPage(index);

            // 首帧布局与锚点扫描同样在遮罩期间完成
            BuildAnchors(index);
            await Dispatcher.Yield(DispatcherPriority.Render);

            HideLoading();
        }

        private void ShowLoading(string title)
        {
            LoadingSpin.Tip = $"正在加载「{title}」…";
            LoadingSpin.IsSpinning = true;
            LoadingOverlay.Visibility = Visibility.Visible;
        }

        private void HideLoading()
        {
            LoadingOverlay.Visibility = Visibility.Collapsed;
            LoadingSpin.IsSpinning = false;
        }

        /// <summary>空闲时逐个预建尚未访问的页面，之后切页只剩可见性切换。</summary>
        private async Task PrewarmPagesAsync()
        {
            for (int i = 0; i < GalleryPages.Count; i++)
            {
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                if (_pages[i] != null) continue;

                // 用户正在操作时让路，等这一轮导航结束再继续
                while (_isNavigating) await Task.Delay(150);

                // 只创建实例、不挂进可视树：XAML 解析与示例数据在这里完成，
                // 可见性、布局与 Loaded 时序仍保持「切到才发生」，不引入行为差异。
                _pages[i] = GalleryPages.Create(i);
                await Task.Delay(80);
            }
        }

        private void ShowPage(int index)
        {
            if (index < 0 || index >= GalleryPages.Count) return;

            _currentPage = index;
            var current = EnsurePage(index);

            for (int i = 0; i < _pages.Length; i++)
            {
                if (_pages[i] is { } page)
                    page.Visibility = i == index ? Visibility.Visible : Visibility.Collapsed;
            }

            PageTitle.Text = GalleryPages.Titles[index];
            PageSubtitle.Text = GalleryPages.Subtitles[index];

            // 命令行 / 截图模式直接调 ShowPage，菜单高亮也要跟着页面走，否则左侧停在上一页
            if (!string.Equals(SelectedLogoMenuItem, GalleryPages.Titles[index], StringComparison.Ordinal))
                SelectedLogoMenuItem = GalleryPages.Titles[index];

            ContentScroll.ScrollToTop();
            PageBackTop.Target = current is Pages.GeneralPage ? ContentScroll : null;
            ShowAnchorsFor(index);
        }

        /// <summary>首次进入某页时才构造页面，启动只承担「总览」一页的开销。</summary>
        private UserControl EnsurePage(int index)
        {
            if (_pages[index] is { } cached)
            {
                // 预热只做 XAML 解析，页面尚未挂进可视树，真正显示时再挂载
                if (!PageHost.Children.Contains(cached))
                {
                    cached.Visibility = Visibility.Collapsed;
                    PageHost.Children.Add(cached);
                }
                return cached;
            }

            var page = GalleryPages.Create(index);
            page.Visibility = Visibility.Collapsed;
            PageHost.Children.Add(page);
            _pages[index] = page;
            return page;
        }

        private void OnContentScrolled()
        {
            // 点击锚点后的一小段滚动静止期保留点击项高亮；之后的滚动（滚轮/拖动条）恢复跟随
            if (_pinnedAnchor != null &&
                (DateTime.Now - _pinTime).TotalMilliseconds > 500)
            {
                _pinnedAnchor = null;
            }
            UpdateActiveAnchor();
        }

        // ============ 右侧锚点目录 ============

        private void ShowAnchorsFor(int index)
        {
            if (TryRenderCachedAnchors(index)) return;
            Dispatcher.BeginInvoke(new Action(() => BuildAnchors(index)), DispatcherPriority.Loaded);
        }

        private bool TryRenderCachedAnchors(int index)
        {
            if (!_anchorCache.TryGetValue(index, out var cache)) return false;
            if (Math.Abs(cache.Width - ContentScroll.ViewportWidth) >= 0.5) return false;

            RenderAnchors(cache.Items);
            return true;
        }

        /// <summary>扫描当前页的章节标题，生成右侧锚点目录。</summary>
        private void BuildAnchors(int index)
        {
            var page = _pages[index];
            if (page == null || page.Visibility != Visibility.Visible) return;
            if (TryRenderCachedAnchors(index)) return;

            page.UpdateLayout();
            var items = CollectAnchorItems(page);
            _anchorCache[index] = new AnchorCache(ContentScroll.ViewportWidth, items);
            RenderAnchors(items);
        }

        private List<AnchorItem> CollectAnchorItems(UserControl page)
        {
            var headings = new List<TextBlock>();
            CollectHeadings(page, headings);

            var items = new List<AnchorItem>();
            foreach (var heading in headings)
            {
                string text = heading.Text?.Trim() ?? string.Empty;
                if (text.Length == 0) continue;
                if (heading.FontSize < 14.5 || heading.FontSize > 21.5) continue;
                if (heading.FontWeight.ToOpenTypeWeight() < FontWeights.SemiBold.ToOpenTypeWeight()) continue;
                if (heading.ActualWidth < 1) continue;
                if (IsNoiseHeading(text)) continue;
                items.Add(new AnchorItem(heading, text, heading.FontSize >= 19 ? 0 : 1));
            }

            if (items.Count == 0 && page is Pages.OverviewPage overview)
            {
                AddNamedAnchor(items, overview, "OverviewHero", "概览");
                AddNamedAnchor(items, overview, "OverviewStats", "组件统计");
                AddNamedAnchor(items, overview, "OverviewPrinciples", "设计原则");
            }
            if (page is Pages.LayoutPage layout)
            {
                AddAnchor(items, layout.MainWindowDemo, "主窗体");
            }

            // 扫描顺序不等于版面顺序（例如追加的「主窗体」位于页首），必须按实际纵坐标排序，
            // 否则高亮会停在上一个章节上，出现「看到的是 Splitter，亮的却是 Layout」。
            return items
                .Select(item => (item, Y: item.Target.TransformToAncestor(ContentScroll).Transform(new Point(0, 0)).Y))
                .OrderBy(pair => pair.Y)
                .Select(pair => pair.item)
                .ToList();
        }

        private static void AddNamedAnchor(List<AnchorItem> items, UserControl page, string name, string text)
            => AddAnchor(items, page.FindName(name) as FrameworkElement, text);

        private static void AddAnchor(List<AnchorItem> items, FrameworkElement? target, string text)
        {
            if (target == null) return;
            if (items.Any(item => ReferenceEquals(item.Target, target))) return;
            items.Add(new AnchorItem(target, text, 0));
        }

        private static bool IsNoiseHeading(string text)
        {
            return text is "A" or "Content" or "Header" or "Footer" or "Sider" or "Ant Design for WPF";
        }

        private void RenderAnchors(List<AnchorItem> items)
        {
            PageAnchorHost.Children.Clear();
            _anchorEntries.Clear();
            _pinnedAnchor = null;

            foreach (var item in items)
            {
                AddAnchorRow(item);
            }

            AnchorScroll.Visibility = _anchorEntries.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            AnchorScroll.ScrollToTop();
            UpdateActiveAnchor();
        }

        private void AddAnchorRow(AnchorItem item)
        {
            var row = new Border { Style = (Style)FindResource("AnchorRowStyle") };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2) });
            grid.ColumnDefinitions.Add(new ColumnDefinition());

            var bar = new Rectangle
            {
                Width = 2,
                HorizontalAlignment = HorizontalAlignment.Left,
                Visibility = Visibility.Collapsed
            };
            bar.SetResourceReference(Shape.FillProperty, "AntPrimaryBrush");

            var label = new TextBlock
            {
                Text = item.Text,
                Margin = new Thickness(10 + item.Level * 12, 5, 6, 5),
                FontSize = item.Level == 0 ? 13 : 12,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            label.SetResourceReference(TextBlock.ForegroundProperty, "AntTextSecondaryBrush");

            Grid.SetColumn(bar, 0);
            Grid.SetColumn(label, 1);
            grid.Children.Add(bar);
            grid.Children.Add(label);
            row.Child = grid;

            row.PreviewMouseLeftButtonUp += (_, e) =>
            {
                ScrollToAnchor(item.Target);
                e.Handled = true;
            };

            PageAnchorHost.Children.Add(row);
            _anchorEntries.Add(new AnchorEntry(item.Target, label, bar));
        }

        private void ScrollToAnchor(FrameworkElement target)
        {
            double y = target.TransformToAncestor(ContentScroll).Transform(new Point(0, 0)).Y;
            ContentScroll.ScrollToVerticalOffset(Math.Max(0, ContentScroll.VerticalOffset + y - 12));

            // 页面末尾的章节可能已无空间顶到视口顶部（滚动被夹紧），此时以用户点击的那一节为准，
            // 否则会高亮到相邻章节，看起来像「锚点错乱」。
            _pinnedAnchor = _anchorEntries.FirstOrDefault(entry => ReferenceEquals(entry.Target, target));
            _pinTime = DateTime.Now;
            UpdateActiveAnchor();
        }

        private void UpdateActiveAnchor()
        {
            if (_anchorEntries.Count == 0) return;

            var active = _pinnedAnchor ?? ResolveActiveAnchor();
            foreach (var entry in _anchorEntries)
            {
                StyleAnchor(entry, ReferenceEquals(entry, active));
            }
        }

        private AnchorEntry ResolveActiveAnchor()
        {
            var active = _anchorEntries[0];
            foreach (var entry in _anchorEntries)
            {
                double y;
                try
                {
                    // 切换主题会重建页面视觉树，旧锚点目标可能已脱离当前滚动容器。
                    if (!ContentScroll.IsAncestorOf(entry.Target)) continue;
                    y = entry.Target.TransformToAncestor(ContentScroll).Transform(new Point(0, 0)).Y;
                }
                catch (InvalidOperationException)
                {
                    continue;
                }

                if (y <= 16) active = entry;
                else break;
            }
            return active;
        }

        /// <summary>用 DynamicResource 上色，明暗主题与主色切换后锚点无需重建即可跟随。</summary>
        private static void StyleAnchor(AnchorEntry entry, bool active)
        {
            entry.Bar.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            entry.Label.SetResourceReference(TextBlock.ForegroundProperty, active ? "AntPrimaryBrush" : "AntTextSecondaryBrush");
            entry.Label.FontWeight = active ? FontWeights.SemiBold : FontWeights.Normal;
        }

        private static void CollectHeadings(DependencyObject root, List<TextBlock> headings)
        {
            int count = VisualTreeHelper.GetChildrenCount(root);
            for (int i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is UserControl) continue;
                if (child is TextBlock textBlock) headings.Add(textBlock);
                CollectHeadings(child, headings);
            }
        }

        // ============ 主题与全局弹层入口 ============

        private void OnLightClick(object sender, RoutedEventArgs e) => ThemeManager.UseLight();

        private void OnDarkClick(object sender, RoutedEventArgs e) => ThemeManager.UseDark();

        private void OnPrimaryColorClick(object sender, RoutedEventArgs e)
        {
            string[] colors = { "#1677FF", "#722ED1", "#13C2C2", "#52C41A", "#FA8C16", "#EB2F96" };
            _colorIndex = (_colorIndex + 1) % colors.Length;
            ThemeManager.SetPrimaryColor(colors[_colorIndex]);
        }

        // 紧凑模式：等价 antd ConfigProvider 的 compactAlgorithm
        private void OnCompactClick(object sender, RoutedEventArgs e)
        {
            ThemeManager.ToggleCompact();
            if (CompactButton != null)
            {
                CompactButton.Content = ThemeManager.IsCompact ? "紧凑 ✓" : "紧凑";
            }
        }

        // RTL：等价 antd ConfigProvider 的 direction="rtl"，整窗镜像
        private void OnRtlClick(object sender, RoutedEventArgs e)
        {
            ThemeManager.ToggleDirection();
            if (RtlButton != null)
            {
                RtlButton.Content = ThemeManager.IsRtl ? "RTL ✓" : "RTL";
            }
        }

        private void OnModalCancel(object sender, RoutedEventArgs e)
        {
            DemoModal.IsOpen = false;
        }

        private void OnDrawerClose(object sender, RoutedEventArgs e)
        {
            DemoDrawer.IsOpen = false;
        }

        private void OnModalOk(object sender, RoutedEventArgs e)
        {
            DemoModal.IsOpen = false;
            MessageService.Show("记录已删除", AlertType.Success);
        }

        private readonly record struct AnchorItem(FrameworkElement Target, string Text, int Level);

        private sealed record AnchorCache(double Width, List<AnchorItem> Items);

        private sealed class AnchorEntry
        {
            public AnchorEntry(FrameworkElement target, TextBlock label, Rectangle bar)
            {
                Target = target;
                Label = label;
                Bar = bar;
            }

            public FrameworkElement Target { get; }
            public TextBlock Label { get; }
            public Rectangle Bar { get; }
        }
    }
}
