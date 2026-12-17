using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using AntDesign.Wpf;

namespace AntDesign.Wpf.Gallery
{
    // 无交互截图管线：--shots 整站、--snap 单控件、--snapel 控件自身，供 docs/images 生成使用。
    public partial class MainWindow
    {
        /// <summary>验证框选：drag 拍拖选中的效果，filtered 拍已过滤后的效果。</summary>
        private async Task CaptureBrush(int pageIndex, string elementName, double f1, double f2, string mode, string outPath)
        {
            WindowState = WindowState.Normal;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = 0; Top = 0;
            Width = 1320; Height = 880;

            if (pageIndex < 0 || pageIndex >= GalleryPages.Count) { Close(); return; }
            ShowPage(pageIndex);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(300);

            var page = _pages[pageIndex];
            if (page?.FindName(elementName) is not FrameworkElement element)
            {
                Close();
                return;
            }

            if (ContentScroll.Content is Visual host)
            {
                var y = element.TransformToAncestor(host).Transform(new Point(0, 0)).Y;
                ContentScroll.ScrollToVerticalOffset(Math.Max(0, y - 150));
                await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                await Task.Delay(250);
            }

            var type = element.GetType();
            const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

            // 绘图区矩形要等布局跑完才有
            element.UpdateLayout();
            var layout = type.GetField("_layout", F)?.GetValue(element);
            var content = (Rect)(layout!.GetType().GetField("Content")!.GetValue(layout)!);

            var p1 = new Point(content.Left + content.Width * f1, content.Top + content.Height / 2);
            var p2 = new Point(content.Left + content.Width * f2, content.Top + content.Height / 2);

            if (mode == "filtered")
            {
                double d1 = (double)type.GetMethod("InverseX", F)!.Invoke(element, new object[] { p1.X, content })!;
                double d2 = (double)type.GetMethod("InverseX", F)!.Invoke(element, new object[] { p2.X, content })!;
                type.GetField("_filterMin", F)!.SetValue(element, (double?)d1);
                type.GetField("_filterMax", F)!.SetValue(element, (double?)d2);
                type.GetMethod("ComputeXDomain", F)!.Invoke(element, null);
                type.GetMethod("ComputeYDomain", F)!.Invoke(element, null);
                type.GetMethod("RaiseXRangeChanged", F)!.Invoke(element, null);
            }
            else
            {
                type.GetField("_dragging", F)!.SetValue(element, true);
                type.GetField("_dragStart", F)!.SetValue(element, p1);
                type.GetField("_dragCurrent", F)!.SetValue(element, p2);
            }

            element.InvalidateVisual();
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(500);
            SaveRender(outPath);
            await Task.Delay(150);
            Close();
        }

        /// <summary>验证范围滑块：在滑块轨道上按比例设一个窗口，再整窗截图。</summary>
        private async Task CaptureSlider(int pageIndex, string elementName, double f1, double f2, string outPath)
        {
            WindowState = WindowState.Normal;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = 0; Top = 0;
            Width = 1320; Height = 880;

            if (pageIndex < 0 || pageIndex >= GalleryPages.Count) { Close(); return; }
            ShowPage(pageIndex);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(300);

            var page = _pages[pageIndex];
            if (page?.FindName(elementName) is not FrameworkElement element)
            {
                Close();
                return;
            }

            if (ContentScroll.Content is Visual host)
            {
                var y = element.TransformToAncestor(host).Transform(new Point(0, 0)).Y;
                ContentScroll.ScrollToVerticalOffset(Math.Max(0, y - 150));
                await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                await Task.Delay(250);
            }

            var type = element.GetType();
            const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

            element.UpdateLayout();
            var layout = type.GetField("_layout", F)?.GetValue(element);
            var slider = (Rect)layout!.GetType().GetField("SliderRect")!.GetValue(layout)!;

            double x1 = slider.Left + slider.Width * f1;
            double x2 = slider.Left + slider.Width * f2;
            type.GetMethod("ApplySliderWindow", F)!.Invoke(element, new object[] { x1, x2 });
            type.GetMethod("RaiseXRangeChanged", F)!.Invoke(element, null);

            element.InvalidateVisual();
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(400);
            SaveRender(outPath);
            await Task.Delay(150);
            Close();
        }

        /// <summary>验证点击取值：在绘图区指定比例位置模拟一次取值（落点标记 + 面板），再整窗截图。</summary>
        private async Task CaptureClick(int pageIndex, string elementName, double fx, string outPath)
        {
            WindowState = WindowState.Normal;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = 0; Top = 0;
            Width = 1320; Height = 880;

            if (pageIndex < 0 || pageIndex >= GalleryPages.Count) { Close(); return; }
            ShowPage(pageIndex);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(300);

            var page = _pages[pageIndex];
            if (page?.FindName(elementName) is not FrameworkElement element)
            {
                Close();
                return;
            }

            if (ContentScroll.Content is Visual host)
            {
                var y = element.TransformToAncestor(host).Transform(new Point(0, 0)).Y;
                ContentScroll.ScrollToVerticalOffset(Math.Max(0, y - 150));
                await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                await Task.Delay(250);
            }

            var type = element.GetType();
            const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

            element.UpdateLayout();
            var layout = type.GetField("_layout", F)?.GetValue(element);
            var content = (Rect)(layout!.GetType().GetField("Content")!.GetValue(layout)!);

            var p = new Point(content.Left + content.Width * fx, content.Top + content.Height / 2);
            double domainX = (double)type.GetMethod("InverseX", F)!.Invoke(element, new object[] { p.X, content })!;
            if (type.GetField("_xIsCategory", F)?.GetValue(element) is true) domainX = Math.Round(domainX);
            string label = (string)type.GetMethod("FormatX", F)!.Invoke(element, new object[] { domainX })!;

            type.GetField("_pinX", F)!.SetValue(element, (double?)domainX);
            type.GetField("_pinLabel", F)!.SetValue(element, label);
            type.GetMethod("PinTooltip", F)!.Invoke(element, new object[] { p, domainX, label });

            var points = (System.Collections.Generic.IReadOnlyList<ChartDataPoint>)type
                .GetMethod("GetDataAt", new[] { typeof(Point), typeof(bool) })!
                .Invoke(element, new object[] { p, true })!;

            var args = new ChartClickEventArgs(AntLineChart.ElementClickEvent, element, domainX, label, points, null, p);
            element.RaiseEvent(args);

            element.InvalidateVisual();
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(400);
            SaveRender(outPath);
            await Task.Delay(150);
            Close();
        }


        private async Task CaptureHover(int pageIndex, string elementName, double fx, double fy, string outPath)
        {
            WindowState = WindowState.Normal;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = 0; Top = 0;
            Width = 1320; Height = 880;
            Topmost = true;
            Activate();

            if (pageIndex < 0 || pageIndex >= GalleryPages.Count) { Close(); return; }
            ShowPage(pageIndex);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(300);

            var page = _pages[pageIndex];
            if (page?.FindName(elementName) is not FrameworkElement element)
            {
                Close();
                return;
            }

            if (ContentScroll.Content is Visual host)
            {
                var y = element.TransformToAncestor(host).Transform(new Point(0, 0)).Y;
                ContentScroll.ScrollToVerticalOffset(Math.Max(0, y - 160));
                await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                await Task.Delay(250);
            }

            element.UpdateLayout();
            var target = element.PointToScreen(new Point(element.ActualWidth * fx, element.ActualHeight * fy));
            MoveMouseTo(target.X - 4, target.Y - 2);
            await Task.Delay(150);
            MoveMouseTo(target.X, target.Y);
            await Task.Delay(800);

            // 有些会话里窗口并不在真实桌面前台，鼠标消息到不了控件，直接调一次悬停逻辑
            if (!element.IsMouseOver)
            {
                element.GetType()
                    .GetMethod("UpdateHover", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.Invoke(element, new object[] { new Point(element.ActualWidth * fx, element.ActualHeight * fy) });
                await Task.Delay(500);
            }

            SaveRender(outPath);
            await Task.Delay(150);
            Close();
        }

        /// <summary>只渲染控件自身，用于文档图，不受窗口高度裁切。</summary>
        private async Task CaptureElement(int pageIndex, string elementName, string outPath)
        {
            WindowState = WindowState.Normal;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = 0; Top = 0;
            Width = 1320; Height = 880;

            if (pageIndex < 0 || pageIndex >= GalleryPages.Count) { Close(); return; }
            ShowPage(pageIndex);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(250);

            var page = _pages[pageIndex];
            if (page?.FindName(elementName) is not FrameworkElement element)
            {
                Close();
                return;
            }

            element.UpdateLayout();
            var dpi = VisualTreeHelper.GetDpi(element);
            var bmp = new RenderTargetBitmap(
                (int)Math.Ceiling(element.ActualWidth * dpi.DpiScaleX),
                (int)Math.Ceiling(element.ActualHeight * dpi.DpiScaleY),
                96 * dpi.DpiScaleX, 96 * dpi.DpiScaleY, PixelFormats.Pbgra32);
            bmp.Render(element);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bmp));
            using (var fs = File.Create(outPath)) encoder.Save(fs);

            await Task.Delay(120);
            Close();
        }

        /// <summary>只渲染一个控件（带浮层的会自动展开浮层），用于改完立刻看效果。</summary>
        private async Task CaptureOne(int pageIndex, string elementName, string outPath)
        {
            WindowState = WindowState.Normal;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = 0; Top = 0;
            Width = 1320; Height = 880;

            if (pageIndex < 0 || pageIndex >= GalleryPages.Count)
            {
                Close();
                return;
            }

            ShowPage(pageIndex);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(250);

            var page = _pages[pageIndex];
            if (page?.FindName(elementName) is not FrameworkElement element)
            {
                Close();
                return;
            }

            // 先把控件滚进可视区再截图，浮层的定位依赖它在窗口里的位置
            if (ContentScroll.Content is Visual host)
            {
                var y = element.TransformToAncestor(host).Transform(new Point(0, 0)).Y;
                ContentScroll.ScrollToVerticalOffset(Math.Max(0, y - 200));
                await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                await Task.Delay(200);
            }

            var isOpen = element.GetType().GetProperty("IsOpen");
            if (isOpen is { CanWrite: true } && element.GetType().GetField("_popup",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) != null)
            {
                isOpen.SetValue(element, true);
                await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                await Task.Delay(400);
                SavePopupChild(element, outPath);
                isOpen.SetValue(element, false);
            }
            else
            {
                SaveRender(outPath);
            }

            await Task.Delay(120);
            Close();
        }

        /// <summary>整站截图入口：任何一页失败只记日志，不中断其余页面。</summary>
        private async Task CaptureShots(string dir)
        {
            Directory.CreateDirectory(dir);
            App.CrashLogPath = Path.Combine(dir, "_error.txt");
            ParkPointer();
            try
            {
                await CaptureShotsCore(dir);
            }
            catch (Exception ex)
            {
                Directory.CreateDirectory(dir);
                File.WriteAllText(Path.Combine(dir, "_error.txt"), ex.ToString());
            }
            finally
            {
                Close();
            }
        }

        /// <summary>为文档生成整页截图：逐页渲染，额外输出一张暗色主题。</summary>
        private async Task CaptureShotsCore(string dir)
        {
            Directory.CreateDirectory(dir);
            WindowState = WindowState.Normal;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = 0; Top = 0;
            Width = 1320; Height = 880;

            for (int i = 0; i < GalleryPages.Count; i++)
            {
                ShowPage(i);
                var page = _pages[i];
                await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                await Task.Delay(350);
                SaveRender(Path.Combine(dir, $"{GalleryPages.ShotNames[i]}.png"));

                // 通用页更长：补拍中段与后段，保证按钮九个分类都进文档
                if (page is Pages.GeneralPage)
                {
                    foreach (var (offset, name) in new[] { (820.0, "02b-general-buttons-2"), (1560.0, "02c-general-buttons-3"), (2060.0, "02d-general-buttons-4"), (2700.0, "02e-general-icons-1"), (3400.0, "02f-general-icons-2"), (4000.0, "02l-icons-3"), (4760.0, "02g-typography"), (5360.0, "02h-typography-2"), (5960.0, "02i-typography-3"), (6600.0, "02j-space"), (7200.0, "02k-space-align") })
                    {
                        ContentScroll.ScrollToVerticalOffset(offset);
                        await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                        await Task.Delay(220);
                        await Task.Delay(120);
                        SaveRender(Path.Combine(dir, $"{name}.png"));
                    }
                    ContentScroll.ScrollToTop();
                }

                // 仪表页：翻页时钟章节单独一张，首屏图里被工业时钟挤到了折叠线以下
                if (page is Pages.GaugePage gp)
                {
                    var gaugeHost = ContentScroll.Content as Visual;
                    var flipY = gaugeHost != null
                        ? gp.FlipClockSection.TransformToAncestor(gaugeHost).Transform(new Point(0, 0)).Y
                        : 1200;
                    ContentScroll.ScrollToVerticalOffset(Math.Max(0, flipY - 110));
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(260);
                    SaveRender(Path.Combine(dir, "08a-flip-clock.png"));
                    ContentScroll.ScrollToTop();
                }

                // 布局页：单独拍 Layout 组合与底部分割/瀑布流
                if (page is Pages.LayoutPage lp2)
                {
                    var host = ContentScroll.Content as Visual;
                    var responsiveY = host != null
                        ? lp2.ResponsiveDemo.TransformToAncestor(host).Transform(new Point(0, 0)).Y
                        : 1200;
                    ContentScroll.ScrollToVerticalOffset(Math.Max(0, responsiveY - 110));
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "02d-layout-responsive.png"));

                    lp2.DemoWidthSlider.Value = 360;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "02e-layout-responsive-narrow.png"));
                    lp2.DemoWidthSlider.Value = 720;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(120);

                    var y = host != null
                        ? lp2.LayoutDemo.TransformToAncestor(host).Transform(new Point(0, 0)).Y
                        : 900;
                    ContentScroll.ScrollToVerticalOffset(Math.Max(0, y - 110));
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "02b-layout-layout.png"));

                    var windowY = host != null
                        ? lp2.MainWindowDemo.TransformToAncestor(host).Transform(new Point(0, 0)).Y
                        : 1400;
                    ContentScroll.ScrollToVerticalOffset(Math.Max(0, windowY - 110));
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "02f-layout-window.png"));

                    ContentScroll.ScrollToEnd();
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "02c-layout-bottom.png"));

                    // 分割面板专题：基本三例 + 受控模式同屏
                    double splitY = lp2.ControlledSplitter
                        .TransformToAncestor(ContentScroll).Transform(new Point(0, 0)).Y;
                    ContentScroll.ScrollToVerticalOffset(Math.Max(0, ContentScroll.VerticalOffset + splitY - 480));
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "02f-layout-splitter.png"));
                    ContentScroll.ScrollToTop();
                }

                // 导航页补拍底部（Menu / Dropdown）
                if (page is Pages.NavigationPage)
                {
                    ContentScroll.ScrollToVerticalOffset(500);
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "03a-navigation-anchor.png"));

                    ContentScroll.ScrollToEnd();
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "03b-navigation-bottom.png"));
                    ContentScroll.ScrollToTop();
                }

                // 数据录入页底部：Upload 上传
                if (page is Pages.DataEntryPage dep)
                {
                    ContentScroll.ScrollToEnd();
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "04b-data-entry-upload.png"));

                    ContentScroll.ScrollToTop();
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(120);
                    var host = ContentScroll.Content as Visual;
                    var y = host != null
                        ? dep.TransferBasicDemo.TransformToAncestor(host).Transform(new Point(0, 0)).Y
                        : 900;
                    ContentScroll.ScrollToVerticalOffset(Math.Max(0, y - 110));
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "04c-data-entry-transfer.png"));

                    // 穿梭框高级用法：自定义宽高 + 操作文案 + footer + 分侧回调
                    var trAdvY = host != null
                        ? dep.TransferAdvancedRow.TransformToAncestor(host).Transform(new Point(0, 0)).Y
                        : 1400;
                    ContentScroll.ScrollToVerticalOffset(Math.Max(0, trAdvY - 96));
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "04y-transfer-advanced.png"));

                    // TreeSelect 章节：形态组整页一张，勾选面板本体一张
                    var treeY = host != null
                        ? dep.TreeSelectSection.TransformToAncestor(host).Transform(new Point(0, 0)).Y
                        : 3400;
                    ContentScroll.ScrollToVerticalOffset(Math.Max(0, treeY - 110));
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "04z-tree-select.png"));

                    dep.TreeSelectCheckableDemo.IsDropDownOpen = true;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(450);
                    SavePopupChild(dep.TreeSelectCheckableDemo, Path.Combine(dir, "04z1-tree-select-panel.png"));
                    dep.TreeSelectCheckableDemo.IsDropDownOpen = false;

                    // Cascader 章节：形态组整页一张，多级面板本体一张
                    var cascaderY = host != null
                        ? dep.CascaderDemo.TransformToAncestor(host).Transform(new Point(0, 0)).Y
                        : 300;
                    ContentScroll.ScrollToVerticalOffset(Math.Max(0, cascaderY - 110));
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "04p-cascader-section.png"));

                    dep.CascaderDemo.IsOpen = true;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(450);
                    SavePopupChild(dep.CascaderDemo, Path.Combine(dir, "04q-cascader-panel.png"));
                    dep.CascaderDemo.IsOpen = false;
                    await Task.Delay(150);

                    // 颜色面板在 Popup 里，整页截图取不到，单独渲染面板本体
                    dep.ColorPickerDemo.IsOpen = true;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(450);
                    SavePopupChild(dep.ColorPickerDemo, Path.Combine(dir, "04d-color-picker-panel.png"));
                    dep.ColorPickerDemo.IsOpen = false;
                    await Task.Delay(150);

                    dep.ColorPickerPresetsDemo.IsOpen = true;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(450);
                    SavePopupChild(dep.ColorPickerPresetsDemo, Path.Combine(dir, "04f-color-picker-presets.png"));
                    dep.ColorPickerPresetsDemo.IsOpen = false;
                    await Task.Delay(150);

                    // 颜色选择器章节：触发器 / 尺寸 / 文本形态整窗一张，渐变面板本体一张
                    if (host != null)
                    {
                        var colorY = dep.ColorPickerSection.TransformToAncestor(host).Transform(new Point(0, 0)).Y;
                        ContentScroll.ScrollToVerticalOffset(Math.Max(0, colorY - 110));
                        await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                        await Task.Delay(200);
                    }
                    SaveRender(Path.Combine(dir, "04w-color-picker-trigger.png"));

                    dep.ColorPickerGradientDemo.IsOpen = true;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(450);
                    SavePopupChild(dep.ColorPickerGradientDemo, Path.Combine(dir, "04x-color-picker-gradient.png"));
                    dep.ColorPickerGradientDemo.IsOpen = false;
                    await Task.Delay(150);

                    // 日期面板同样在 Popup 里，单独渲染「按周」面板作为文档配图
                    dep.WeekPickerDemo.IsOpen = true;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(450);
                    SavePopupChild(dep.WeekPickerDemo, Path.Combine(dir, "04e-date-picker-week.png"));
                    dep.WeekPickerDemo.IsOpen = false;
                    await Task.Delay(150);

                    // 五种粒度同屏的章节图（首屏截图只到页面顶部，这个区块在下面）
                    var root = ContentScroll.Content as Visual;
                    var sectionY = root != null
                        ? dep.DatePickerSection.TransformToAncestor(root).Transform(new Point(0, 0)).Y
                        : 760;
                    ContentScroll.ScrollToVerticalOffset(Math.Max(0, sectionY - 110));
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "04g-date-picker-section.png"));

                    // 区间选择面板同样是 Popup
                    dep.RangePickerDemo.IsOpen = true;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(450);
                    SavePopupChild(dep.RangePickerDemo, Path.Combine(dir, "04h-date-range-picker.png"));
                    dep.RangePickerDemo.IsOpen = false;
                    await Task.Delay(150);

                    // 周 / 月 / 年区间面板
                    foreach (var (picker, name) in new[]
                             {
                                 (dep.WeekRangePickerDemo, "04i-date-range-week.png"),
                                 (dep.MonthRangePickerDemo, "04j-date-range-month.png"),
                                 (dep.YearRangePickerDemo, "04k-date-range-year.png")
                             })
                    {
                        picker.IsOpen = true;
                        await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                        await Task.Delay(400);
                        SavePopupChild(picker, Path.Combine(dir, name));
                        picker.IsOpen = false;
                        await Task.Delay(120);
                    }

                    // 带时间的日期 / 日期区间面板（两个类型不同，各拍一次）
                    dep.DateTimePickerDemo.IsOpen = true;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(400);
                    SavePopupChild(dep.DateTimePickerDemo, Path.Combine(dir, "04l-date-time-picker.png"));
                    dep.DateTimePickerDemo.IsOpen = false;
                    await Task.Delay(120);

                    dep.DateTimeRangePickerDemo.IsOpen = true;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(400);
                    SavePopupChild(dep.DateTimeRangePickerDemo, Path.Combine(dir, "04m-date-time-range.png"));
                    dep.DateTimeRangePickerDemo.IsOpen = false;
                    await Task.Delay(120);

                    // 「时:分」两列时间面板（ShowSeconds=False，宽度随内容收窄）
                    dep.HourMinuteDemo.IsOpen = true;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(400);
                    SavePopupChild(dep.HourMinuteDemo, Path.Combine(dir, "04n-date-time-minute.png"));
                    dep.HourMinuteDemo.IsOpen = false;
                    await Task.Delay(120);

                    // 尺寸 / 状态 / 外观 / 秒级精度形态组（屏幕外的区块，先滚到再整窗渲染）
                    if (ContentScroll.Content is Visual scrollRoot)
                    {
                        var variantsY = dep.PickerVariantsDemo.TransformToAncestor(scrollRoot).Transform(new Point(0, 0)).Y;
                        ContentScroll.ScrollToVerticalOffset(Math.Max(0, variantsY - 90));
                        await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                        await Task.Delay(250);
                    }
                    SaveRender(Path.Combine(dir, "04o-date-picker-variants.png"));

                    // 后半段章节各来一张整窗图：Form / Input、InputNumber / Mentions、Radio / Rate、
                    // Select / Slider / Switch、TimePicker
                    foreach (var (anchor, name) in new (FrameworkElement, string)[]
                             {
                                 (dep.FormSection, "04r-form-input.png"),
                                 (dep.InputNumberSection, "04s-inputnumber-mentions.png"),
                                 (dep.RadioSection, "04t-radio-rate.png"),
                                 (dep.SelectSection, "04u-select-slider-switch.png"),
                                 (dep.TimePickerSection, "04v-timepicker.png")
                             })
                    {
                        if (ContentScroll.Content is Visual secRoot)
                        {
                            var ay = anchor.TransformToAncestor(secRoot).Transform(new Point(0, 0)).Y;
                            ContentScroll.ScrollToVerticalOffset(Math.Max(0, ay - 110));
                            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                            await Task.Delay(220);
                        }
                        SaveRender(Path.Combine(dir, name));
                    }

                    ContentScroll.ScrollToTop();
                }

                // 反馈页底部：Watermark 水印，并打开抽屉验证遮罩
                if (page is Pages.FeedbackPage)
                {
                    ContentScroll.ScrollToEnd();
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(220);
                    SaveRender(Path.Combine(dir, "06c-feedback-bottom.png"));
                    ContentScroll.ScrollToTop();
                    await Task.Delay(120);

                    DemoDrawer.IsOpen = true;
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(250);
                    SaveRender(Path.Combine(dir, "06b-drawer-light.png"));
                    DemoDrawer.IsOpen = false;
                }

                // 数据展示页额外补拍底部（Tree 区域）
                if (page is Pages.DataDisplayPage dp)
                {
                    ContentScroll.ScrollToEnd();
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "05b-data-display-tree.png"));

                    // 数据展示页的轮播单独取景
                    var y = dp.CarouselDemo.TransformToAncestor(ContentScroll).Transform(new Point(0, 0)).Y;
                    ContentScroll.ScrollToVerticalOffset(Math.Max(0, ContentScroll.VerticalOffset + y - 90));
                    await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                    await Task.Delay(200);
                    SaveRender(Path.Combine(dir, "05c-carousel.png"));

                    // 日历控件本身比窗口高，按控件自身渲染，避免被可视区裁切
                    SaveElement(dp.CalendarDemo, Path.Combine(dir, "05d-data-display-calendar.png"));

                    // 图片 / 虚拟列表 / 文字提示：各取一节整窗图
                    foreach (var (section, name) in new (FrameworkElement, string)[]
                             {
                                 (dp.ImageSection, "05e-data-display-image.png"),
                                 (dp.ListySection, "05f-data-display-listy.png"),
                                 (dp.TooltipSection, "05g-data-display-tooltip.png")
                             })
                    {
                        if (ContentScroll.Content is Visual sectionRoot)
                        {
                            var sy = section.TransformToAncestor(sectionRoot).Transform(new Point(0, 0)).Y;
                            ContentScroll.ScrollToVerticalOffset(Math.Max(0, sy - 100));
                            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
                            await Task.Delay(220);
                        }
                        SaveRender(Path.Combine(dir, name));
                    }

                    ContentScroll.ScrollToTop();
                }
            }

            ThemeManager.UseDark();
            ShowPage(GalleryPages.Overview);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(350);
            SaveRender(Path.Combine(dir, "07-overview-dark.png"));

            // 暗色下的按钮页，用于校验各类型按钮的状态色
            ShowPage(GalleryPages.General);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(350);
            SaveRender(Path.Combine(dir, "08-buttons-dark.png"));

            // 暗色下再拍一段（尺寸 / 禁用 / 加载 / 组合 / Block）
            ContentScroll.ScrollToVerticalOffset(820);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(220);
            SaveRender(Path.Combine(dir, "09-buttons-dark-2.png"));

            // 暗色下第三段：颜色矩阵
            ContentScroll.ScrollToVerticalOffset(1560);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(220);
            SaveRender(Path.Combine(dir, "10-buttons-dark-3.png"));

            // 暗色下第四段：悬浮按钮 / BackTop
            ContentScroll.ScrollToVerticalOffset(2060);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(220);
            await Task.Delay(120);
            SaveRender(Path.Combine(dir, "11-buttons-dark-4.png"));
            ContentScroll.ScrollToTop();

            // 暗色下的图标页
            ContentScroll.ScrollToVerticalOffset(2700);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(220);
            SaveRender(Path.Combine(dir, "12-icons-dark.png"));

            ContentScroll.ScrollToVerticalOffset(3900);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(220);
            SaveRender(Path.Combine(dir, "17-antd-icons-dark.png"));

            ContentScroll.ScrollToVerticalOffset(4200);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(220);
            SaveRender(Path.Combine(dir, "18-two-tone-dark.png"));

            ContentScroll.ScrollToVerticalOffset(5060);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(220);
            SaveRender(Path.Combine(dir, "13-typography-dark.png"));

            ContentScroll.ScrollToVerticalOffset(5960);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(220);
            SaveRender(Path.Combine(dir, "16-divider-dark.png"));

            ContentScroll.ScrollToVerticalOffset(6600);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(220);
            SaveRender(Path.Combine(dir, "14-space-dark.png"));

            ContentScroll.ScrollToVerticalOffset(7200);
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
            await Task.Delay(220);
            SaveRender(Path.Combine(dir, "15-space-align-dark.png"));
            ContentScroll.ScrollToTop();

            ThemeManager.UseLight();
        }

        // 页内某个区块单独渲染成图（页面很长，整窗截图只能看到首屏）
        private static void SaveElement(FrameworkElement element, string path)
        {
            if (element == null) return;

            element.UpdateLayout();
            var dpi = VisualTreeHelper.GetDpi(element);
            var bmp = new RenderTargetBitmap(
                (int)Math.Ceiling(element.ActualWidth * dpi.DpiScaleX),
                (int)Math.Ceiling(element.ActualHeight * dpi.DpiScaleY),
                96 * dpi.DpiScaleX, 96 * dpi.DpiScaleY, PixelFormats.Pbgra32);
            bmp.Render(element);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bmp));
            using var fs = File.Create(path);
            encoder.Save(fs);
        }

        // 浮层内容不在窗口视觉树里，整页截图取不到，只能单独渲染 Popup.Child
        private static void SavePopupChild(object owner, string path)
        {
            var field = owner.GetType().GetField("_popup",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field?.GetValue(owner) is not System.Windows.Controls.Primitives.Popup popup
                || popup.Child is not FrameworkElement panel)
            {
                return;
            }

            if (panel.ActualWidth < 1 || panel.ActualHeight < 1)
            {
                panel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                panel.Arrange(new Rect(new Point(0, 0), panel.DesiredSize));
                panel.UpdateLayout();
            }
            if (panel.ActualWidth < 1 || panel.ActualHeight < 1)
            {
                File.WriteAllText(path + ".zero.txt", $"actual={panel.ActualWidth}x{panel.ActualHeight} desired={panel.DesiredSize}");
                return;
            }
            var bmp = new RenderTargetBitmap(
                (int)Math.Ceiling(panel.ActualWidth), (int)Math.Ceiling(panel.ActualHeight),
                96, 96, PixelFormats.Pbgra32);
            bmp.Render(panel);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bmp));
            using var fs = File.Create(path);
            encoder.Save(fs);
        }

        /// <summary>截图前把鼠标挪到屏幕角落，避免左侧菜单出现与「当前项」混淆的悬停高亮。</summary>
        private static void ParkPointer()
        {
            try
            {
                SetCursorPos((int)SystemParameters.WorkArea.Right - 4, (int)SystemParameters.WorkArea.Bottom - 4);
            }
            catch
            {
                // 无输入桌面的会话里忽略即可
            }
        }

        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int x, int y);

        [DllImport("user32.dll", EntryPoint = "mouse_event")]
        private static extern void MouseEvent(uint flags, int dx, int dy, uint data, UIntPtr extra);

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int index);

        /// <summary>用相对+绝对鼠标移动事件真正把指针送到屏幕坐标，SetCursorPos 不会产生 WM_MOUSEMOVE。</summary>
        private static void MoveMouseTo(double x, double y)
        {
            int sw = Math.Max(1, GetSystemMetrics(0) - 1);
            int sh = Math.Max(1, GetSystemMetrics(1) - 1);
            int vx = (int)Math.Round(x * 65535.0 / sw);
            int vy = (int)Math.Round(y * 65535.0 / sh);
            MouseEvent(0x0001 | 0x8000, vx, vy, 0, UIntPtr.Zero);   // MOVE | ABSOLUTE
            MouseEvent(0x0001, 1, 1, 0, UIntPtr.Zero);              // 再抖一下，确保进入控件的 MouseMove 有变化
            MouseEvent(0x0001, -1, -1, 0, UIntPtr.Zero);
        }

        private void SaveRender(string path)
        {            // 自绘标题栏在 Window 模板里，必须从模板根渲染，否则 LOGO 与「小 / 大 / 关」不会进截图
            var root = VisualTreeHelper.GetChild(this, 0) as FrameworkElement
                       ?? Content as FrameworkElement
                       ?? this;
            var bmp = new RenderTargetBitmap((int)Math.Ceiling(root.ActualWidth), (int)Math.Ceiling(root.ActualHeight),
                96, 96, PixelFormats.Pbgra32);
            bmp.Render(root);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bmp));
            using var fs = File.Create(path);
            encoder.Save(fs);
        }
    }
}
