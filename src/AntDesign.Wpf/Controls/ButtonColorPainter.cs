using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace AntDesign.Wpf
{
    /// <summary>
    /// antd 5.21 起的 color × variant 语法：把预设色与「实心 / 描边 / 虚线 / 浅底 / 文字 / 链接」
    /// 解耦成两个维度，任意组合。控件侧仍复用原生 Button，配色在附加属性变化时按当前状态算出来。
    /// 说明：这条路走的是本地值（local value），优先级高于 Style 触发器，
    /// 因此 hover / pressed / disabled 由本类自己接管；color=Default 时一律 ClearValue 交还给样式。
    /// </summary>
    internal static class ButtonColorPainter
    {
        private sealed class State
        {
            public bool Attached;
            public bool Pressed;
            /// <summary>换主题后需要等模板重建完再刷一遍：主题事件早于模板重建</summary>
            public bool NeedsRefresh;
        }

        private static readonly ConditionalWeakTable<Button, State> Table = new();

        internal static void OnChanged(DependencyObject d)
        {
            if (d is not Button b) return;
            var st = Table.GetOrCreateValue(b);
            if (!st.Attached)
            {
                st.Attached = true;
                b.MouseEnter += (_, _) => Apply(b);
                b.MouseLeave += (_, _) => Apply(b);
                b.PreviewMouseLeftButtonDown += (_, _) => { st.Pressed = true; Apply(b); };
                b.PreviewMouseLeftButtonUp += (_, _) => { st.Pressed = false; Apply(b); };
                b.IsEnabledChanged += (_, _) => Apply(b);
                b.Loaded += (_, _) => Apply(b);
                ThemeManager.ThemeChanged += (_, _) =>
                {
                    // 主题字典刚换完，模板往往还没重建；标记后由 LayoutUpdated 再刷一次
                    st.NeedsRefresh = true;
                    Apply(b);
                };
                b.LayoutUpdated += (_, _) =>
                {
                    if (st.NeedsRefresh)
                    {
                        st.NeedsRefresh = false;
                        Apply(b);
                    }
                };
            }
            Apply(b);
        }

        private static void Apply(Button b)
        {
            var state = Table.GetOrCreateValue(b);
            var color = Ant.GetColor(b);
            var variant = Ant.GetColorVariant(b);
            var dash = b.Template?.FindName("PART_Dash", b) as Shape;
            if (dash == null && variant == ColorVariant.Dashed) state.NeedsRefresh = true;

            if (color == ButtonColor.Default)
            {
                b.ClearValue(Control.BackgroundProperty);
                b.ClearValue(Control.ForegroundProperty);
                b.ClearValue(Control.BorderBrushProperty);
                b.ClearValue(Control.BorderThicknessProperty);
                if (dash != null) dash.ClearValue(UIElement.VisibilityProperty);
                return;
            }

            Color baseColor = ResolveBase(color);
            Color container = ResolveResourceColor(b, "AntBgContainerBrush", Colors.White);

            Color hoverColor = Blend(baseColor, Colors.White, 0.35);
            Color activeColor = Blend(baseColor, Colors.Black, 0.22);
            Color tintBg = Blend(baseColor, container, 0.88);
            Color tintHover = Blend(baseColor, container, 0.76);
            Color tintActive = Blend(baseColor, container, 0.66);

            Brush solidBg = Solid(baseColor);
            Brush solidHover = Solid(hoverColor);
            Brush solidActive = Solid(activeColor);
            Brush tint = Solid(tintBg);
            Brush tintHoverBrush = Solid(tintHover);
            Brush tintActiveBrush = Solid(tintActive);

            bool enabled = b.IsEnabled;
            bool over = b.IsMouseOver && enabled;
            bool pressed = state.Pressed && over;

            Brush bg, fg, border;
            double thickness;
            bool dashed = false;

            switch (variant)
            {
                case ColorVariant.Solid:
                    bg = pressed ? solidActive : over ? solidHover : solidBg;
                    fg = Brushes.White;
                    border = bg;
                    thickness = 1;
                    break;

                case ColorVariant.Filled:
                    bg = pressed ? tintActiveBrush : over ? tintHoverBrush : tint;
                    fg = Solid(baseColor);
                    border = Brushes.Transparent;
                    thickness = 0;
                    break;

                case ColorVariant.Text:
                    bg = pressed ? tintActiveBrush : over ? tint : Brushes.Transparent;
                    fg = Solid(baseColor);
                    border = Brushes.Transparent;
                    thickness = 0;
                    break;

                case ColorVariant.Link:
                    bg = Brushes.Transparent;
                    fg = Solid(pressed ? activeColor : over ? hoverColor : baseColor);
                    border = Brushes.Transparent;
                    thickness = 0;
                    break;

                case ColorVariant.Dashed:
                    bg = Brushes.Transparent;
                    fg = Solid(baseColor);
                    border = Solid(pressed ? activeColor : over ? hoverColor : baseColor);
                    thickness = 0;
                    dashed = true;
                    break;

                default: // Outlined
                    bg = Brushes.Transparent;
                    fg = Solid(pressed ? activeColor : over ? hoverColor : baseColor);
                    border = Solid(pressed ? activeColor : over ? hoverColor : baseColor);
                    thickness = 1;
                    break;
            }

            if (!enabled)
            {
                fg = ResolveBrush(b, "AntTextDisabledBrush", Brushes.Gray);
                border = dashed || variant == ColorVariant.Outlined
                    ? ResolveBrush(b, "AntBorderBrush", Brushes.LightGray)
                    : Brushes.Transparent;
                bg = variant is ColorVariant.Solid or ColorVariant.Filled
                    ? ResolveBrush(b, "AntFillSecondaryBrush", Brushes.WhiteSmoke)
                    : Brushes.Transparent;
            }

            b.Background = bg;
            b.Foreground = fg;
            b.BorderBrush = border;
            b.BorderThickness = new Thickness(thickness);

            if (dash != null)
            {
                dash.Visibility = dashed && enabled ? Visibility.Visible : Visibility.Collapsed;
                dash.StrokeThickness = 1;
            }
        }

        private static Color ResolveBase(ButtonColor color) => color switch
        {
            ButtonColor.Primary => Color.FromRgb(0x16, 0x77, 0xFF),
            ButtonColor.Danger => Color.FromRgb(0xFF, 0x4D, 0x4F),
            ButtonColor.Blue => Color.FromRgb(0x16, 0x77, 0xFF),
            ButtonColor.Purple => Color.FromRgb(0x72, 0x2E, 0xD1),
            ButtonColor.Cyan => Color.FromRgb(0x13, 0xC2, 0xC2),
            ButtonColor.Green => Color.FromRgb(0x52, 0xC4, 0x1A),
            ButtonColor.Magenta => Color.FromRgb(0xEB, 0x2F, 0x96),
            ButtonColor.Pink => Color.FromRgb(0xEB, 0x2F, 0x96),
            ButtonColor.Red => Color.FromRgb(0xF5, 0x22, 0x2D),
            ButtonColor.Orange => Color.FromRgb(0xFA, 0x8C, 0x16),
            ButtonColor.Yellow => Color.FromRgb(0xFA, 0xDB, 0x14),
            ButtonColor.Volcano => Color.FromRgb(0xFA, 0x54, 0x1C),
            ButtonColor.Gold => Color.FromRgb(0xFA, 0xAD, 0x14),
            ButtonColor.Lime => Color.FromRgb(0xA0, 0xD9, 0x11),
            _ => Color.FromRgb(0x8C, 0x8C, 0x8C)
        };

        private static SolidColorBrush Solid(Color c)
        {
            var brush = new SolidColorBrush(c);
            brush.Freeze();
            return brush;
        }

        private static Color Blend(Color a, Color b, double amount)
        {
            byte Mix(byte x, byte y) => (byte)Math.Round(x + (y - x) * amount);
            return Color.FromArgb(255, Mix(a.R, b.R), Mix(a.G, b.G), Mix(a.B, b.B));
        }

        private static Brush ResolveBrush(Button b, string key, Brush fallback)
            => b.TryFindResource(key) as Brush ?? fallback;

        private static Color ResolveResourceColor(Button b, string key, Color fallback)
            => b.TryFindResource(key) is SolidColorBrush s ? s.Color : fallback;
    }
}
