using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;

namespace AntDesign.Wpf
{
    /// <summary>
    /// 无边框主窗体：自绘标题栏、左上角圆形 LOGO（点击展开菜单）、
    /// 右上角「小 / 大 / 关」三个窗口控制按钮，并保留系统级的缩放与拖拽。
    /// <para>English: WPF implementation of the antd Window component.</para></summary>
    public class AntWindow : Window
    {
        public static readonly DependencyProperty LogoTextProperty = DependencyProperty.Register(
            nameof(LogoText), typeof(string), typeof(AntWindow), new FrameworkPropertyMetadata("A"));

        public static readonly DependencyProperty BrandTextProperty = DependencyProperty.Register(
            nameof(BrandText), typeof(string), typeof(AntWindow), new FrameworkPropertyMetadata("Ant Design · WPF"));

        public static readonly DependencyProperty LogoMenuItemsProperty = DependencyProperty.Register(
            nameof(LogoMenuItems), typeof(IEnumerable), typeof(AntWindow),
            new FrameworkPropertyMetadata(null, OnLogoMenuItemsChanged));

        public static readonly DependencyProperty SelectedLogoMenuItemProperty = DependencyProperty.Register(
            nameof(SelectedLogoMenuItem), typeof(string), typeof(AntWindow),
            new FrameworkPropertyMetadata("总览", OnSelectedLogoMenuItemChanged));
        /// <summary>获取或设置 LogoText。<para>English: Gets or sets the LogoText value.</para></summary>

        public string LogoText { get => (string)GetValue(LogoTextProperty); set => SetValue(LogoTextProperty, value); }
        /// <summary>获取或设置 BrandText。<para>English: Gets or sets the BrandText value.</para></summary>
        public string BrandText { get => (string)GetValue(BrandTextProperty); set => SetValue(BrandTextProperty, value); }
        /// <summary>获取或设置 LogoMenuItems。<para>English: Gets or sets the LogoMenuItems value.</para></summary>
        public IEnumerable? LogoMenuItems { get => (IEnumerable?)GetValue(LogoMenuItemsProperty); set => SetValue(LogoMenuItemsProperty, value); }
        /// <summary>获取或设置 SelectedLogoMenuItem。<para>English: Gets or sets the SelectedLogoMenuItem value.</para></summary>
        public string SelectedLogoMenuItem { get => (string)GetValue(SelectedLogoMenuItemProperty); set => SetValue(SelectedLogoMenuItemProperty, value); }

        public event Action<string>? LogoMenuItemSelected;

        private Border? _root;
        private Border? _titleBar;
        private Button? _logoButton;
        private TextBlock? _logoChevron;
        private Border? _logoMenu;
        private StackPanel? _logoMenuHost;
        private Button? _minButton;
        private Button? _maxButton;
        private Button? _closeButton;
        private bool _pendingMaxDrag;
        private Point _pendingDragPoint;
        private int _lastClickTicks;
        private Point _lastClickPoint;

        public AntWindow()
        {
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.CanResize;
            AllowsTransparency = false;
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;
            // Window 不会主动套用用户字典里的隐式 Style，这里显式绑定类型键，换主题时也会重新解析
            SetResourceReference(StyleProperty, typeof(AntWindow));
            WindowChrome.SetWindowChrome(this, new WindowChrome
            {
                CaptionHeight = 0,
                ResizeBorderThickness = new Thickness(6),
                CornerRadius = new CornerRadius(8),
                GlassFrameThickness = new Thickness(0),
                UseAeroCaptionButtons = false
            });
            StateChanged += OnWindowStateChanged;
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _root = GetTemplateChild("PART_Root") as Border;
            _titleBar = GetTemplateChild("PART_TitleBar") as Border;
            _logoButton = GetTemplateChild("PART_LogoButton") as Button;
            _logoChevron = GetTemplateChild("PART_LogoChevron") as TextBlock;
            _logoMenu = GetTemplateChild("PART_LogoMenu") as Border;
            _logoMenuHost = GetTemplateChild("PART_LogoMenuHost") as StackPanel;
            _minButton = GetTemplateChild("PART_MinButton") as Button;
            _maxButton = GetTemplateChild("PART_MaxButton") as Button;
            _closeButton = GetTemplateChild("PART_CloseButton") as Button;

            if (_titleBar != null)
            {
                _titleBar.MouseLeftButtonDown += OnTitleBarMouseDown;
                _titleBar.MouseMove += OnTitleBarMouseMove;
                _titleBar.MouseLeftButtonUp += OnTitleBarMouseUp;
            }
            if (_logoButton != null)
            {
                _logoButton.Click += (_, _) => ToggleLogoMenu();
            }
            if (_minButton != null) _minButton.Click += (_, _) => WindowState = WindowState.Minimized;
            if (_maxButton != null) _maxButton.Click += (_, _) => ToggleMaximize();
            if (_closeButton != null) _closeButton.Click += (_, _) => Close();

            BuildLogoMenu();
            UpdateCorners();
        }

        private static void OnLogoMenuItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntWindow)d).BuildLogoMenu();
        }

        private static void OnSelectedLogoMenuItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntWindow)d).BuildLogoMenu();
        }

        private void ToggleLogoMenu()
        {
            if (_logoMenu == null) return;
            SetLogoMenuOpen(_logoMenu.Visibility != Visibility.Visible);
        }

        private void SetLogoMenuOpen(bool open)
        {
            if (_logoMenu == null) return;
            _logoMenu.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            if (_logoChevron != null)
                _logoChevron.Text = open ? "▴" : "▾";
        }

        private void BuildLogoMenu()
        {
            if (_logoMenuHost == null) return;
            _logoMenuHost.Children.Clear();
            if (LogoMenuItems == null) return;

            foreach (var raw in LogoMenuItems)
            {
                string text = raw?.ToString() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(text)) continue;
                var item = new Button
                {
                    Content = text,
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Style = TryFindResource("AntWindowMenuButtonStyle") as Style
                };
                item.Click += (_, _) =>
                {
                    LogoMenuItemSelected?.Invoke(text);
                };
                if (string.Equals(text, SelectedLogoMenuItem, StringComparison.Ordinal))
                {
                    item.SetResourceReference(BackgroundProperty, "AntBgSpotlightBrush");
                    item.SetResourceReference(ForegroundProperty, "AntPrimaryBrush");
                }
                _logoMenuHost.Children.Add(item);
            }
        }

        private void OnTitleBarMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left) return;
            if (e.OriginalSource is DependencyObject source && FindButton(source) != null) return;

            var clickPoint = e.GetPosition(this);
            bool isDoubleClick = e.ClickCount == 2 ||
                (_lastClickTicks != 0 &&
                 unchecked(Environment.TickCount - _lastClickTicks) < 400 &&
                 Math.Abs(clickPoint.X - _lastClickPoint.X) < 8 &&
                 Math.Abs(clickPoint.Y - _lastClickPoint.Y) < 8);

            _lastClickTicks = isDoubleClick ? 0 : Environment.TickCount;
            _lastClickPoint = clickPoint;

            if (isDoubleClick)
            {
                _pendingMaxDrag = false;
                ToggleMaximize();
                e.Handled = true;
                return;
            }

            if (WindowState == WindowState.Maximized)
            {
                // 最大化时不要一点击就还原：先记录位置，拖动超过阈值才还原并进入拖动
                _pendingMaxDrag = true;
                _pendingDragPoint = e.GetPosition(this);
                e.Handled = true;
                return;
            }
            try { DragMove(); } catch (InvalidOperationException) { }
        }

        private void OnTitleBarMouseMove(object sender, MouseEventArgs e)
        {
            if (!_pendingMaxDrag) return;
            var point = e.GetPosition(this);
            if (Math.Abs(point.X - _pendingDragPoint.X) < 6 && Math.Abs(point.Y - _pendingDragPoint.Y) < 6) return;

            _pendingMaxDrag = false;
            double ratio = Math.Clamp(_pendingDragPoint.X / Math.Max(1, ActualWidth), 0, 1);
            double restoreWidth = RestoreBounds.Width > 0 ? RestoreBounds.Width : Width;
            WindowState = WindowState.Normal;
            Left = _pendingDragPoint.X - restoreWidth * ratio;
            Top = 0;
            try { DragMove(); } catch (InvalidOperationException) { }
        }

        private void OnTitleBarMouseUp(object sender, MouseButtonEventArgs e)
        {
            _pendingMaxDrag = false;
        }

        private static Button? FindButton(DependencyObject source)
        {
            while (source != null)
            {
                if (source is Button button) return button;
                source = VisualTreeHelper.GetParent(source);
            }
            return null;
        }

        public void ToggleMaximize()
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void OnWindowStateChanged(object? sender, EventArgs e) => UpdateCorners();

        private void UpdateCorners()
        {
            bool maximized = WindowState == WindowState.Maximized;
            if (_root != null)
            {
                _root.CornerRadius = maximized ? new CornerRadius(0) : new CornerRadius(8);
                _root.BorderThickness = maximized ? new Thickness(0) : new Thickness(1);
            }
            if (_maxButton != null)
            {
                _maxButton.ToolTip = "最大化";
                _maxButton.IsEnabled = !maximized;
            }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var handle = new WindowInteropHelper(this).Handle;
            HwndSource.FromHwnd(handle)?.AddHook(WndProc);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == 0x0024) // WM_GETMINMAXINFO：最大化时贴合当前显示器工作区，不盖住任务栏
            {
                var info = (MINMAXINFO)Marshal.PtrToStructure(lParam, typeof(MINMAXINFO));
                IntPtr monitor = MonitorFromWindow(hwnd, 2);
                if (monitor != IntPtr.Zero)
                {
                    var monitorInfo = new MONITORINFO { cbSize = Marshal.SizeOf(typeof(MONITORINFO)) };
                    if (GetMonitorInfo(monitor, ref monitorInfo))
                    {
                        RECT work = monitorInfo.rcWork;
                        RECT full = monitorInfo.rcMonitor;
                        info.ptMaxPosition.x = work.left - full.left;
                        info.ptMaxPosition.y = work.top - full.top;
                        info.ptMaxSize.x = work.right - work.left;
                        info.ptMaxSize.y = work.bottom - work.top;
                        info.ptMaxTrackSize.x = work.right - work.left;
                        info.ptMaxTrackSize.y = work.bottom - work.top;
                        Marshal.StructureToPtr(info, lParam, true);
                        handled = true;
                    }
                }
            }
            return IntPtr.Zero;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int x; public int y; }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int left; public int top; public int right; public int bottom; }

        [StructLayout(LayoutKind.Sequential)]
        private struct MINMAXINFO
        {
            public POINT ptReserved;
            public POINT ptMaxSize;
            public POINT ptMaxPosition;
            public POINT ptMinTrackSize;
            public POINT ptMaxTrackSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public int dwFlags;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromWindow(IntPtr hwnd, int flags);

        [DllImport("user32.dll")]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);
    }
}
