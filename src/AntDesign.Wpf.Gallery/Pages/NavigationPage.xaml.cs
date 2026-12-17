using System.Collections.Generic;
using System.Windows;
using AntDesign.Wpf.Gallery.Controls;
using System.Windows.Controls;
using AntDesign.Wpf;

namespace AntDesign.Wpf.Gallery.Pages
{
    public partial class NavigationPage : UserControl
    {
        public NavigationPage()
        {
            InitializeComponent();
            UsageSampleInstaller.Install(this);
            AnchorDemo.Links = new[]
            {
                new AntAnchorLink("基础信息", (FrameworkElement)AnchorSection1),
                new AntAnchorLink("成员权限", (FrameworkElement)AnchorSection2),
                new AntAnchorLink("危险操作", (FrameworkElement)AnchorSection3)
            };
            HorizontalAnchor.Links = new[]
            {
                new AntAnchorLink("概览", (FrameworkElement)HorizontalSection1),
                new AntAnchorLink("成员", (FrameworkElement)HorizontalSection2),
                new AntAnchorLink("日志", (FrameworkElement)HorizontalSection3)
            };
            DropdownDemo.ItemsSource = new List<AntMenuItem>
            {
                new() { Text = "编辑资料", Icon = "EditOutlined" },
                new() { Text = "复制链接", Icon = "CopyOutlined" },
                new() { Text = "导出 PDF", Icon = "DownloadOutlined" },
                new() { Text = "删除记录", Icon = "DeleteOutlined" }
            };
        }
    }
}
