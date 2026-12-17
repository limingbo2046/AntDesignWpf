using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>图表控件共用的工具：调色板、反射取字段、数字格式化、nice 刻度、提示框、动画。</summary>
    internal static class ChartKit
    {
        public static readonly string[] DefaultPalette =
        {
            "#5B8FF9", "#5AD8A6", "#5D7092", "#F6BD16", "#E8684A",
            "#6DC8EC", "#9270CA", "#FF9D4D", "#2698CB", "#FF99C3"
        };

        public static List<Brush> ResolvePalette(IEnumerable? custom)
        {
            var list = new List<Brush>();
            if (custom != null)
                foreach (var p in custom)
                    if (ToBrush(p) is { } b) list.Add(b);
            if (list.Count == 0)
                foreach (var hex in DefaultPalette)
                    if (TryBrush(hex) is { } b) list.Add(b);
            if (list.Count == 0) list.Add(Brushes.SteelBlue);
            return list;
        }

        public static object? GetField(object item, string field)
        {
            if (string.IsNullOrEmpty(field)) return null;
            if (item is IDictionary<string, object?> dict) return dict.TryGetValue(field, out var dv) ? dv : null;
            if (item is IDictionary raw) return raw.Contains(field) ? raw[field] : null;
            var prop = item.GetType().GetProperty(field,
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.IgnoreCase);
            if (prop != null) return prop.GetValue(item);
            var fld = item.GetType().GetField(field,
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.IgnoreCase);
            return fld?.GetValue(item);
        }

        public static double ToDouble(object? value)
        {
            if (value == null) return double.NaN;
            if (value is double d) return d;
            if (value is DateTime dt) return dt.ToOADate();
            try { return Convert.ToDouble(value, CultureInfo.InvariantCulture); }
            catch { return double.NaN; }
        }

        public static Brush? ToBrush(object? value) => value switch
        {
            Brush b => b,
            Color c => new SolidColorBrush(c),
            string s => TryBrush(s),
            _ => null
        };

        public static Brush? TryBrush(string text)
        {
            try
            {
                if (ColorConverter.ConvertFromString(text) is Color c)
                {
                    var b = new SolidColorBrush(c);
                    b.Freeze();
                    return b;
                }
            }
            catch (FormatException) { }
            return null;
        }

        public static Brush WithOpacity(Brush brush, double opacity)
        {
            if (brush is SolidColorBrush scb)
            {
                var b = new SolidColorBrush(Color.FromArgb(
                    (byte)Math.Round(scb.Color.A * Math.Max(0, Math.Min(1, opacity))), scb.Color.R, scb.Color.G, scb.Color.B));
                b.Freeze();
                return b;
            }
            return brush;
        }

        /// <summary>向白（amount&gt;0）或黑（amount&lt;0）混合。</summary>
        public static Brush Adjust(Brush brush, double amount)
        {
            if (brush is not SolidColorBrush scb) return brush;
            var c = scb.Color;
            byte Mix(byte v) => (byte)Math.Max(0, Math.Min(255, amount >= 0 ? v + (255 - v) * amount : v * (1 + amount)));
            var b = new SolidColorBrush(Color.FromArgb(c.A, Mix(c.R), Mix(c.G), Mix(c.B)));
            b.Freeze();
            return b;
        }

        public static string Label(object? v)
        {
            if (v == null) return string.Empty;
            if (v is DateTime dt) return dt.ToString("yyyy-MM-dd", CultureInfo.CurrentCulture);
            if (v is IFormattable f) return f.ToString(null, CultureInfo.CurrentCulture);
            return v.ToString() ?? string.Empty;
        }

        public static string Number(double v)
        {
            double a = Math.Abs(v);
            if (a >= 1_000_000) return (v / 1_000_000).ToString("0.#", CultureInfo.CurrentCulture) + "M";
            if (a >= 10_000) return (v / 1000).ToString("0.#", CultureInfo.CurrentCulture) + "k";
            return v.ToString("#,0.##", CultureInfo.CurrentCulture);
        }

        public static string Format(string? format, double v)
        {
            if (string.IsNullOrEmpty(format)) return Number(v);
            try { return string.Format(CultureInfo.CurrentCulture, format, v); }
            catch (FormatException) { return Number(v); }
        }

        public static double NiceStep(double raw)
        {
            if (raw <= 0 || double.IsNaN(raw) || double.IsInfinity(raw)) return 1;
            double exp = Math.Floor(Math.Log10(raw));
            double f = raw / Math.Pow(10, exp);
            double nice = f <= 1 ? 1 : f <= 2 ? 2 : f <= 5 ? 5 : 10;
            return nice * Math.Pow(10, exp);
        }

        /// <summary>从 0 到 niceMax 的刻度序列；min 可为负。</summary>
        public static List<double> Ticks(double min, double max, int count = 5)
        {
            if (max <= min) max = min + 1;
            double step = NiceStep((max - min) / count);
            double start = Math.Floor(min / step) * step;
            double end = Math.Ceiling(max / step) * step;
            var list = new List<double>();
            for (double t = start; t <= end + step / 2; t += step) list.Add(t);
            return list;
        }

        public static FormattedText Text(FrameworkElement fe, string text, double size, Brush brush, bool bold = false)
        {
            double dpi = VisualTreeHelper.GetDpi(fe).PixelsPerDip;
            return new FormattedText(text ?? string.Empty, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal,
                    bold ? FontWeights.SemiBold : FontWeights.Normal, FontStretches.Normal),
                size, brush, dpi);
        }

        /// <summary>提示框：标题 + 多行（色块 名称 值）。</summary>
        public static Size MeasureTooltip(FrameworkElement fe, string title, IReadOnlyList<(Brush Brush, string Name, string Value)> rows)
        {
            double titleW = Text(fe, title, 12, Brushes.Gray, true).Width;
            double nameW = 0, valW = 0;
            foreach (var (_, name, value) in rows)
            {
                nameW = Math.Max(nameW, Text(fe, name, 12, Brushes.Gray).Width);
                valW = Math.Max(valW, Text(fe, value, 12, Brushes.Gray, true).Width);
            }
            double raw = Math.Max(12 + 8 + 8 + nameW + 16 + valW + 12, titleW + 24);
            double w = Math.Max(120, Math.Ceiling(raw / 8.0) * 8);
            double h = 8 + 18 + rows.Count * 20 + 6;
            return new Size(w, h);
        }

        public static void DrawTooltip(DrawingContext dc, FrameworkElement fe, Rect rect, string title,
            IReadOnlyList<(Brush Brush, string Name, string Value)> rows, Brush text, Brush bg, Brush border)
        {
            dc.DrawRoundedRectangle(bg, new Pen(border, 1), rect, 6, 6);
            dc.DrawText(Text(fe, title, 12, text, true), new Point(rect.Left + 12, rect.Top + 8));
            double y = rect.Top + 8 + 18;
            foreach (var (brush, name, value) in rows)
            {
                dc.DrawRectangle(brush, null, new Rect(rect.Left + 12, y + 5, 8, 8));
                dc.DrawText(Text(fe, name, 12, text), new Point(rect.Left + 28, y));
                var ft = Text(fe, value, 12, text, true);
                dc.DrawText(ft, new Point(rect.Right - 12 - ft.Width, y));
                y += 20;
            }
        }

        /// <summary>把提示框放在鼠标附近并避免出界。</summary>
        public static Point PlaceTooltip(Point p, Size size, double width, double height)
        {
            const double gap = 14, pad = 6;
            double x = p.X + gap;
            if (x + size.Width > width - pad) x = p.X - gap - size.Width;
            if (x < pad) x = pad;
            double y = p.Y - size.Height - 12;
            if (y < pad) y = p.Y + 16;
            if (y + size.Height > height - pad) y = Math.Max(pad, height - pad - size.Height);
            return new Point(x, y);
        }

        /// <summary>类别标签超长截断。</summary>
        public static FormattedText Fit(FrameworkElement fe, string text, double size, Brush brush, double maxWidth, bool bold = false)
        {
            var ft = Text(fe, text, size, brush, bold);
            if (!(maxWidth > 0) || ft.Width <= maxWidth) return ft;
            string t = text;
            while (t.Length > 1 && ft.Width > maxWidth)
            {
                t = t[..^1];
                ft = Text(fe, t + "…", size, brush, bold);
            }
            return ft;
        }
    }

    /// <summary>生长动画的公共实现：Start 置 0，Progress 随时间缓动到 1。</summary>
    internal sealed class ChartAnimation
    {
        private readonly Action _invalidate;
        private readonly DispatcherTimer _timer;
        private DateTime _start;
        /// <summary>时长。<para>English: Gets or sets the Duration value.</para></summary>
        public int Duration { get; set; } = 600;
        /// <summary>获取或设置 Enabled。<para>English: Gets or sets the Enabled value.</para></summary>
        public bool Enabled { get; set; } = true;
        /// <summary>0 → 1，ease-out cubic。</summary>
        public double Progress { get; private set; } = 1;

        public ChartAnimation(Action invalidate)
        {
            _invalidate = invalidate;
            _timer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(16) };
            _timer.Tick += (_, _) =>
            {
                double t = Math.Min(1, (DateTime.UtcNow - _start).TotalMilliseconds / Math.Max(120, Duration));
                Progress = 1 - Math.Pow(1 - t, 3);
                if (t >= 1) { Progress = 1; _timer.Stop(); }
                _invalidate();
            };
        }

        public void Start()
        {
            if (!Enabled) { Progress = 1; return; }
            Progress = 0;
            _start = DateTime.UtcNow;
            _timer.Stop();
            _timer.Start();
        }
    }
}
