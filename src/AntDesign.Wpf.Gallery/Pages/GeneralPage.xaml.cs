using System.Windows.Controls;

using AntDesign.Wpf.Gallery.Controls;
namespace AntDesign.Wpf.Gallery.Pages
{
    public partial class GeneralPage : UserControl
    {
        public GeneralPage()
        {
            InitializeComponent();
            UsageSampleInstaller.Install(this);
        }
    }
}
