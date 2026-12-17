using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AntDesign.Wpf
{
    public class BoolToVisibilityConverter : IValueConverter
    {
        /// <summary>获取或设置 Invert。<para>English: Gets or sets the Invert value.</para></summary>
        public bool Invert { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool b = value is bool v && v;
            if (Invert || (parameter as string)?.ToLowerInvariant() == "invert") b = !b;
            return b ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value is Visibility v && v == Visibility.Visible;
    }

    public class EmptyStringToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is string s && !string.IsNullOrWhiteSpace(s) ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => DependencyProperty.UnsetValue;
    }

    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value == null ? Visibility.Collapsed : Visibility.Visible;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => DependencyProperty.UnsetValue;
    }

    /// <summary>把单个数值转换成左右留白的 Thickness（Avatar 的 gap）。<para>English: WPF implementation of the antd Horizontal Padding Converter component.</para></summary>
    public class AntHorizontalPaddingConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var gap = value is double d ? d : 0;
            return new Thickness(gap, 0, gap, 0);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => DependencyProperty.UnsetValue;
    }

    /// <summary>与 NullToVisibility 相反：非空时折叠。</summary>
    public class InverseNullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value == null ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => DependencyProperty.UnsetValue;
    }

    /// <summary>
    /// 图标槽与文字之间的间距：values[0]=图标字符，values[1]=Content。
    /// 只有图标（没有文字）时两侧都收成 0，保证圆形图标按钮的图标真正居中；
    /// 有文字时按图标位置给出 6px 的单侧间距。
    /// <para>English: WPF implementation of the antd Icon Margin Converter component.</para></summary>
    public class AntIconMarginConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            string? icon = values.Length > 0 ? values[0] as string : null;
            bool hasText = values.Length > 1 && !IsEmptyContent(values[1]);
            if (string.IsNullOrEmpty(icon) || !hasText) return new Thickness(0);

            return (parameter as string)?.ToLowerInvariant() == "end"
                ? new Thickness(6, 0, 0, 0)
                : new Thickness(0, 0, 6, 0);
        }

        private static bool IsEmptyContent(object? content)
        {
            if (content == null) return true;
            if (content is string s) return string.IsNullOrWhiteSpace(s);
            return false;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => new[] { Binding.DoNothing };
    }

    /// <summary>
    /// 按钮圆角：values[0]=Shape（Circle/Round 时取 999），values[1]=附加的 CornerRadius。
    /// 让「组合按钮」只改首尾两端的圆角，而不必在模板里另开一套状态。
    /// <para>English: WPF implementation of the antd Corner Radius Converter component.</para></summary>
    public class AntCornerRadiusConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length > 0 && values[0] is ButtonShape shape && shape != ButtonShape.Default)
                return new CornerRadius(999);
            if (values.Length > 1 && values[1] is CornerRadius radius) return radius;
            return new CornerRadius(6);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => new[] { Binding.DoNothing };
    }

    /// <summary>
    /// 图标槽可见性：values[0]=图标字符，values[1]=图标位置（Left/Right），
    /// ConverterParameter 取 "Start"/"End"，决定该槽是否显示。
    /// <para>English: WPF implementation of the antd Icon Slot Visibility Converter component.</para></summary>
    public class AntIconSlotVisibilityConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            bool hasIcon = values.Length > 0 && values[0] is string s && !string.IsNullOrEmpty(s);
            if (!hasIcon) return Visibility.Collapsed;

            bool atEnd = values.Length > 1 && values[1] is IconPlacement p && p == IconPlacement.Right;
            bool wantEnd = (parameter as string)?.ToLowerInvariant() == "end";
            return atEnd == wantEnd ? Visibility.Visible : Visibility.Collapsed;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => new[] { Binding.DoNothing };
    }

    /// <summary>
    /// 颜色过渡：把控件上的 Brush 依赖属性转换成可动画的 SolidColorBrush，
    /// 颜色变化时按 AntDurationFast（0.1s）+ AntEaseStandard 补间。
    /// 共享令牌画刷是冻结的，不能直接动画，因此这里为每次求值新建一份克隆；
    /// 基准色直接设为目标色，保证即使动画被中断，最终渲染也一定是目标色。
    /// <para>English: WPF implementation of the antd Brush Transition Converter component.</para></summary>
    public class AntBrushTransitionConverter : IMultiValueConverter
    {
        private sealed class Cache
        {
            public readonly Dictionary<string, Color> Last = new Dictionary<string, Color>();
        }

        private static readonly ConditionalWeakTable<DependencyObject, Cache> Caches =
            new ConditionalWeakTable<DependencyObject, Cache>();

        private static readonly TimeSpan FallbackDuration = TimeSpan.FromMilliseconds(100);

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length == 0) return Binding.DoNothing;

            var brush = values[0] as Brush;
            if (brush == null) return DependencyProperty.UnsetValue;

            if (values.Length < 2 || values[1] is not DependencyObject owner) return brush;

            var solid = brush as SolidColorBrush;
            if (solid == null) return brush; // 渐变等非纯色画刷不参与补间，原样返回

            var key = parameter as string ?? "Brush";
            var cache = Caches.GetValue(owner, _ => new Cache());

            Color target = solid.Color;
            Color from = cache.Last.TryGetValue(key, out var last) ? last : target;
            cache.Last[key] = target;

            // 透明端要借用另一端色相，否则会在 ARGB 上从「透明白」线性插到灰/深色，
            // 中途出现一层很亮的白，观感就是「闪一下」。
            if (from.A == 0) from = Color.FromArgb(0, target.R, target.G, target.B);
            else if (target.A == 0) target = Color.FromArgb(0, from.R, from.G, from.B);

            var result = new SolidColorBrush(solid.Color); // 基准色始终是 DP 的真实值
            if (from == target) return result;

            Duration duration = owner is FrameworkElement fe && fe.TryFindResource("AntDurationFast") is Duration d
                ? d
                : new Duration(FallbackDuration);
            IEasingFunction? easing = owner is FrameworkElement f2 ? f2.TryFindResource("AntEaseStandard") as IEasingFunction : null;

            result.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(from, target, duration)
            {
                FillBehavior = FillBehavior.HoldEnd,
                EasingFunction = easing
            });
            return result;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => new[] { Binding.DoNothing };
    }
}

