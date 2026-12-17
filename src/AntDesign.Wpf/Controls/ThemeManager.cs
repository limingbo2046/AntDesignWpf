using System;
using System.Windows;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    public enum AntTheme
    {
        Light,
        Dark
    }

    /// <summary>
    /// antd ConfigProvider 的 WPF 等价物：全局主题、主色、紧凑模式。
    /// 只替换 Application.Resources 中的主题字典，运行时不重建窗口。
    /// </summary>
    public static class ThemeManager
    {
        private const string LightUri = "pack://application:,,,/AntDesign.Wpf;component/Theme/AntDesignTheme.Light.xaml";
        private const string DarkUri = "pack://application:,,,/AntDesign.Wpf;component/Theme/AntDesignTheme.Dark.xaml";

        private static ResourceDictionary? _themeDictionary;

        public static AntTheme CurrentTheme { get; private set; } = AntTheme.Light;
        public static bool IsDark => CurrentTheme == AntTheme.Dark;
        public static event EventHandler? ThemeChanged;

        public static void UseLight() => Apply(AntTheme.Light);
        public static void UseDark() => Apply(AntTheme.Dark);
        public static void Toggle() => Apply(IsDark ? AntTheme.Light : AntTheme.Dark);

        public static void Apply(AntTheme theme)
        {
            var app = Application.Current;
            if (app == null) return;

            var dictionary = new ResourceDictionary
            {
                Source = new Uri(theme == AntTheme.Dark ? DarkUri : LightUri, UriKind.Absolute)
            };

            // 移除当前已合并的主题字典（包括 App.xaml 里静态合并的那一份）
            var existing = new System.Collections.Generic.List<ResourceDictionary>();
            foreach (var d in app.Resources.MergedDictionaries)
            {
                var src = d.Source?.OriginalString;
                if (src != null && src.Contains("/Theme/AntDesignTheme."))
                {
                    existing.Add(d);
                }
            }
            foreach (var d in existing)
            {
                app.Resources.MergedDictionaries.Remove(d);
            }

            // 放在最前面，应用自身的资源仍然可以覆盖库默认值
            app.Resources.MergedDictionaries.Insert(0, dictionary);
            _themeDictionary = dictionary;
            CurrentTheme = theme;
            ThemeChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>运行时换主色（等价于 ConfigProvider theme.token.colorPrimary）。</summary>
        public static void SetPrimaryColor(string hex)
        {
            var color = (Color)ColorConverter.ConvertFromString(hex);
            SetPrimaryColor(color);
        }

        public static void SetPrimaryColor(Color color)
        {
            var app = Application.Current;
            if (app == null) return;

            var overlay = new ResourceDictionary();
            overlay["AntPrimaryBrush"] = new SolidColorBrush(color);
            overlay["AntPrimaryHoverBrush"] = new SolidColorBrush(Lighten(color, 0.2));
            overlay["AntPrimaryActiveBrush"] = new SolidColorBrush(Darken(color, 0.15));
            overlay["AntPrimaryBgBrush"] = new SolidColorBrush(Lighten(color, 0.92));
            overlay["AntPrimaryBorderBrush"] = new SolidColorBrush(Lighten(color, 0.65));
            overlay["AntInfoBrush"] = new SolidColorBrush(color);

            // 追加到最后，优先级高于主题字典
            app.Resources.MergedDictionaries.Add(overlay);
            // 用代码取色的控件（自绘进度条、彩色按钮等）不会随 DynamicResource 自动刷新
            ThemeChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void SetCompact(bool compact)
        {
            var app = Application.Current;
            if (app == null) return;
            var overlay = new ResourceDictionary();
            if (compact)
            {
                overlay["AntControlHeight"] = 28.0;
                overlay["AntControlHeightSM"] = 22.0;
                overlay["AntControlHeightLG"] = 34.0;
                overlay["AntPaddingCard"] = new Thickness(16);
                overlay["AntPadding"] = new Thickness(8, 0, 8, 0);
                overlay["AntPaddingLG"] = new Thickness(12, 0, 12, 0);
            }
            app.Resources.MergedDictionaries.Add(overlay);
        }

        private static Color Lighten(Color color, double ratio)
        {
            byte Mix(byte c) => (byte)Math.Min(255, c + (255 - c) * ratio);
            return Color.FromArgb(color.A, Mix(color.R), Mix(color.G), Mix(color.B));
        }

        private static Color Darken(Color color, double ratio)
        {
            byte Mix(byte c) => (byte)Math.Max(0, c * (1 - ratio));
            return Color.FromArgb(color.A, Mix(color.R), Mix(color.G), Mix(color.B));
        }
    }
}
