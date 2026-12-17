using System;
using System.Linq;
using System.Windows;
using AntDesign.Wpf.Gallery.Controls;
using System.Windows.Controls;
using AntDesign.Wpf;

namespace AntDesign.Wpf.Gallery.Pages
{
    public partial class LayoutPage : UserControl
    {
        private const double CardWidth = 200;
        private const double Gap = 12;
        private const double FramePadding = 42;

        public LayoutPage()
        {
            InitializeComponent();
            UsageSampleInstaller.Install(this);
            Loaded += (_, _) =>
            {
                UpdateResponsiveStatus(DemoWidthSlider.Value);
                Dispatcher.BeginInvoke(new Action(RefreshSizeText), System.Windows.Threading.DispatcherPriority.ContextIdle);
            };

            // 页面首次真正参与布局后补一次尺寸文本（Loaded 时可能还没有可用宽度）
            ControlledSplitter.LayoutUpdated += (_, _) =>
            {
                if (ControlledSplitter.ActualWidth > 0 && string.IsNullOrEmpty(SplitterSizeText.Text))
                {
                    RefreshSizeText();
                }
            };
        }

        private void OnDemoWidthChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateResponsiveStatus(e.NewValue);
        }

        private void UpdateResponsiveStatus(double width)
        {
            if (DemoWidthText == null || DemoColumnsText == null) return;

            double available = Math.Max(0, width - FramePadding);
            int columns = (int)Math.Floor((available + Gap) / (CardWidth + Gap));
            columns = Math.Max(1, Math.Min(3, columns));

            DemoWidthText.Text = $"{width:0}px";
            DemoColumnsText.Text = $"每行 {columns} 张";
        }

        // ---- 受控模式示例：由代码设置尺寸、读取回调 ----
        private void OnControlledSizesChanged(object? sender, double[] sizes)
        {
            if (SplitterSizeText == null || sizes.Length < 3) return;
            SplitterSizeText.Text = $"当前尺寸：{sizes[0]:0} / {sizes[1]:0} / {sizes[2]:0} px（共 {sizes.Sum():0} px）";
        }

        private void OnSplitterEven(object sender, RoutedEventArgs e) => ApplyRatio(1, 1, 1);

        private void OnSplitterRatio(object sender, RoutedEventArgs e) => ApplyRatio(1, 2, 1);

        private void ApplyRatio(double a, double b, double c)
        {
            if (ControlledSplitter == null) return;
            ExpandMiddle();
            double content = Math.Max(0, ControlledSplitter.ActualWidth - 2 * ControlledSplitter.BarSize);
            double unit = content / (a + b + c);
            ControlledSplitter.SetSizes(unit * a, unit * b, unit * c);
            RefreshSizeText();
        }

        private void OnSplitterCollapseMiddle(object sender, RoutedEventArgs e)
        {
            if (ControlledSplitter == null || ControlledSplitter.Children.Count < 2) return;
            if (ControlledSplitter.Children[1] is AntSplitterPanel middle)
            {
                middle.IsCollapsed = !middle.IsCollapsed;
                RefreshSizeText();
            }
        }

        private void OnSplitterReset(object sender, RoutedEventArgs e)
        {
            if (ControlledSplitter == null) return;
            ControlledSplitter.ResetSizes();
            RefreshSizeText();
        }

        /// <summary>先跑完一次布局，再读回真实尺寸，避免读到上一帧的旧值。</summary>
        private void RefreshSizeText()
        {
            ControlledSplitter.UpdateLayout();
            OnControlledSizesChanged(ControlledSplitter, ControlledSplitter.GetSizes());
        }

        private void ExpandMiddle()
        {
            if (ControlledSplitter.Children.Count > 1 &&
                ControlledSplitter.Children[1] is AntSplitterPanel middle)
            {
                middle.IsCollapsed = false;
            }
        }
    }
}
