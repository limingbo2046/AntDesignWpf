using System.Windows.Controls;

using AntDesign.Wpf.Gallery.Controls;
namespace AntDesign.Wpf.Gallery.Pages
{
    public partial class OverviewPage : UserControl
    {
        public OverviewPage()
        {
            InitializeComponent();
            UsageSampleInstaller.Install(this);
        }
    }
}
