using System;
using System.Windows;
using AntDesign.Wpf.Gallery.Controls;
using System.Windows.Controls;

namespace AntDesign.Wpf.Gallery.Pages
{
    public partial class GaugePage : UserControl
    {
        private readonly Random _random = new();

        public GaugePage()
        {
            InitializeComponent();
            UsageSampleInstaller.Install(this);
            StaticClock.Time = new DateTime(2026, 12, 11, 12, 34, 56);
            StaticFlipClock.Time = new DateTime(2026, 12, 11, 9, 41, 7);
        }

        private void OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (InteractiveGauge == null || InstantGauge == null) return;
            InteractiveGauge.Value = e.NewValue;
            InstantGauge.Value = e.NewValue;
        }

        private void OnRandomValue(object sender, RoutedEventArgs e)
        {
            double next = Math.Round(_random.NextDouble() * 100, 0);
            ValueSlider.Value = next;
        }

        private void OnResetValue(object sender, RoutedEventArgs e)
        {
            ValueSlider.Value = 68;
        }
    }
}
