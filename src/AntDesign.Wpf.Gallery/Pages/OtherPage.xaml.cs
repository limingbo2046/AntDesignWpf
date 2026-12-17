using System.Windows;
using AntDesign.Wpf.Gallery.Controls;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace AntDesign.Wpf.Gallery.Pages
{
    public partial class OtherPage : UserControl
    {
        private bool _beamPlaying = true;

        public OtherPage()
        {
            InitializeComponent();
            UsageSampleInstaller.Install(this);
        }

        private void OnToggleBeam(object sender, RoutedEventArgs e)
        {
            _beamPlaying = !_beamPlaying;
            SetBeamPlaying(BeamPanel, _beamPlaying);
            if (sender is Button button)
                button.Content = _beamPlaying ? "暂停" : "继续";
        }

        private void OnBeamMouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is AntBorderBeam beam)
            {
                beam.BeamOpacity = 1;
                beam.IsPlaying = true;
            }
        }

        private void OnBeamMouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is AntBorderBeam beam)
            {
                beam.BeamOpacity = 0;
                beam.IsPlaying = false;
            }
        }

        private static void SetBeamPlaying(DependencyObject root, bool playing)
        {
            if (root is AntBorderBeam beam)
            {
                beam.IsPlaying = playing;
                return;
            }

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
                SetBeamPlaying(VisualTreeHelper.GetChild(root, i), playing);
        }
    }
}
