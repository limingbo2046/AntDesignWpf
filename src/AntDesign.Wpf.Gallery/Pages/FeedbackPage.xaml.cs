using System;
using System.Windows;
using AntDesign.Wpf.Gallery.Controls;
using System.Windows.Controls;
using System.Windows.Threading;
using AntDesign.Wpf;

namespace AntDesign.Wpf.Gallery.Pages
{
    public partial class FeedbackPage : UserControl
    {
        private DispatcherTimer? _progressTimer;
        private double _linePercent;
        private double _circlePercent;

        public FeedbackPage()
        {
            InitializeComponent();
            UsageSampleInstaller.Install(this);
            Loaded += OnPageLoaded;
            Unloaded += OnPageUnloaded;
        }

        private void OnPageLoaded(object sender, RoutedEventArgs e)
        {
            if (_progressTimer == null)
            {
                _progressTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(160) };
                _progressTimer.Tick += OnProgressTick;
            }
            _progressTimer.Start();
        }

        private void OnPageUnloaded(object sender, RoutedEventArgs e) => _progressTimer?.Stop();

        private void OnProgressTick(object? sender, EventArgs e)
        {
            _linePercent = _linePercent >= 100 ? 0 : _linePercent + 2;
            _circlePercent = _circlePercent >= 100 ? 0 : _circlePercent + 3;
            DynamicLine.Value = _linePercent;
            DynamicCircle.Value = _circlePercent;
        }

        private static MainWindow? Host => Application.Current?.MainWindow as MainWindow;

        // ---------- Message ----------
        private void OnSuccessMessage(object sender, RoutedEventArgs e)
            => MessageService.Show("保存成功，已同步到服务端", AlertType.Success);

        private void OnInfoMessage(object sender, RoutedEventArgs e)
            => MessageService.Show("正在更新主题令牌…", AlertType.Info);

        private void OnWarnMessage(object sender, RoutedEventArgs e)
            => MessageService.Show("存储空间接近上限，请及时清理", AlertType.Warning);

        private void OnErrorMessage(object sender, RoutedEventArgs e)
            => MessageService.Show("请求失败：连接超时", AlertType.Error);

        private void OnIconMessage(object sender, RoutedEventArgs e)
            => MessageService.Show("已加入收藏", AlertType.Info, icon: "★");

        private void OnKeyMessage(object sender, RoutedEventArgs e)
            => MessageService.Show($"正在上传… {DateTime.Now:HH:mm:ss}", AlertType.Info, 1800, key: "upload");

        // ---------- Notification ----------
        private void OnNotification(object sender, RoutedEventArgs e)
        {
            NotificationService.Configure(NotificationPlacement.TopRight);
            NotificationService.Show("构建完成", "AntDesign.Wpf 已生成 Release 包，耗时 1.2s。", AlertType.Success);
        }

        private void OnErrorNotification(object sender, RoutedEventArgs e)
        {
            NotificationService.Configure(NotificationPlacement.TopRight);
            NotificationService.Show("部署失败", "目标节点返回 502，请检查网关配置。", AlertType.Error,
                actionText: "查看日志");
        }

        private void OnBottomLeftNotification(object sender, RoutedEventArgs e)
        {
            NotificationService.Configure(NotificationPlacement.BottomLeft);
            NotificationService.Show("提示", "通知位置可配置为左下角。", AlertType.Info);
        }

        private void OnIconNotification(object sender, RoutedEventArgs e)
        {
            NotificationService.Configure(NotificationPlacement.TopRight);
            NotificationService.Show("新消息", "自定义图标与关闭回调都可用。", AlertType.Info, icon: "BellOutlined");
        }

        private void OnCloseAllNotification(object sender, RoutedEventArgs e)
            => NotificationService.CloseAll();

        // ---------- Modal ----------
        private void OnOpenModal(object sender, RoutedEventArgs e)
        {
            if (Host is not { } main) return;
            main.DemoModal.ModalSize = ModalSize.Default;
            main.DemoModal.ShowMask = true;
            main.DemoModal.IsOpen = true;
        }

        private void OnOpenModalSmall(object sender, RoutedEventArgs e)
        {
            if (Host is not { } main) return;
            main.DemoModal.ModalSize = ModalSize.Small;
            main.DemoModal.ShowMask = true;
            main.DemoModal.IsOpen = true;
        }

        private void OnOpenModalLarge(object sender, RoutedEventArgs e)
        {
            if (Host is not { } main) return;
            main.DemoModal.ModalSize = ModalSize.Large;
            main.DemoModal.ShowMask = true;
            main.DemoModal.IsOpen = true;
        }

        private void OnOpenModalNoMask(object sender, RoutedEventArgs e)
        {
            if (Host is not { } main) return;
            main.DemoModal.ModalSize = ModalSize.Default;
            main.DemoModal.ShowMask = false;
            main.DemoModal.IsOpen = true;
        }

        // ---------- Drawer ----------
        private void OpenDrawer(DrawerPlacement placement, DrawerSize size, bool mask)
        {
            if (Host is not { } main) return;
            main.DemoDrawer.Placement = placement;
            main.DemoDrawer.DrawerSize = size;
            main.DemoDrawer.ShowMask = mask;
            main.DemoDrawer.IsOpen = true;
        }

        private void OnOpenDrawerRight(object sender, RoutedEventArgs e)
            => OpenDrawer(DrawerPlacement.Right, DrawerSize.Default, true);

        private void OnOpenDrawerLeft(object sender, RoutedEventArgs e)
            => OpenDrawer(DrawerPlacement.Left, DrawerSize.Default, true);

        private void OnOpenDrawerTop(object sender, RoutedEventArgs e)
            => OpenDrawer(DrawerPlacement.Top, DrawerSize.Default, true);

        private void OnOpenDrawerBottom(object sender, RoutedEventArgs e)
            => OpenDrawer(DrawerPlacement.Bottom, DrawerSize.Default, true);

        private void OnOpenDrawerLarge(object sender, RoutedEventArgs e)
            => OpenDrawer(DrawerPlacement.Right, DrawerSize.Large, true);

        private void OnOpenDrawerNoMask(object sender, RoutedEventArgs e)
            => OpenDrawer(DrawerPlacement.Right, DrawerSize.Default, false);

        // ---------- Popconfirm ----------
        private void OnConfirmDelete(object sender, EventArgs e)
            => MessageService.Show("记录已删除", AlertType.Success);

        private void OnSimpleConfirm(object sender, EventArgs e)
            => MessageService.Show("操作已确认", AlertType.Success);
    }
}
