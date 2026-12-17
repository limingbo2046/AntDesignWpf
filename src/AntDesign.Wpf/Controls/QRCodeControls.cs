using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>二维码的展示状态（antd status）。</summary>
    public enum QRCodeStatus
    {
        Active,
        Expired,
        Loading,
        Scanned,
    }

    /// <summary>二维码纠错等级（antd errorLevel）。</summary>
    public enum QrErrorLevel
    {
        L,
        M,
        Q,
        H,
    }

    /// <summary>antd QRCode：Byte 模式、M 级纠错（带图标时升到 H）、版本 1–4，纯 WPF 矢量绘制。<para>English: WPF implementation of the antd QR Code component.</para></summary>
    public class AntQRCode : FrameworkElement
    {
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            nameof(Value), typeof(string), typeof(AntQRCode),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsRender, OnValueChanged));

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
            nameof(Size), typeof(double), typeof(AntQRCode),
            new FrameworkPropertyMetadata(160d, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ForegroundProperty = DependencyProperty.Register(
            nameof(Foreground), typeof(Brush), typeof(AntQRCode),
            new FrameworkPropertyMetadata(Brushes.Black, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty BackgroundProperty = DependencyProperty.Register(
            nameof(Background), typeof(Brush), typeof(AntQRCode),
            new FrameworkPropertyMetadata(Brushes.White, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
            nameof(Icon), typeof(ImageSource), typeof(AntQRCode),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnIconChanged));

        public static readonly DependencyProperty IconSizeProperty = DependencyProperty.Register(
            nameof(IconSize), typeof(double), typeof(AntQRCode),
            new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty StatusProperty = DependencyProperty.Register(
            nameof(Status), typeof(QRCodeStatus), typeof(AntQRCode),
            new FrameworkPropertyMetadata(QRCodeStatus.Active, FrameworkPropertyMetadataOptions.AffectsRender, OnStatusChanged));

        public static readonly DependencyProperty IsBorderedProperty = DependencyProperty.Register(
            nameof(IsBordered), typeof(bool), typeof(AntQRCode),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ErrorLevelProperty = DependencyProperty.Register(
            nameof(ErrorLevel), typeof(QrErrorLevel), typeof(AntQRCode),
            new FrameworkPropertyMetadata(QrErrorLevel.M, FrameworkPropertyMetadataOptions.AffectsRender, OnErrorLevelChanged));
        /// <summary>图标。<para>English: Gets or sets the Icon value.</para></summary>

        public ImageSource? Icon
        {
            get => (ImageSource?)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        /// <summary>中心图标边长（像素）；0 表示按二维码边长 22% 自动计算。</summary>
        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }
        /// <summary>状态。<para>English: Gets or sets the Status value.</para></summary>

        public QRCodeStatus Status
        {
            get => (QRCodeStatus)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        /// <summary>是否绘制四周留白与描边（antd bordered）。</summary>
        public bool IsBordered
        {
            get => (bool)GetValue(IsBorderedProperty);
            set => SetValue(IsBorderedProperty, value);
        }

        /// <summary>纠错等级，默认 M（antd 默认）；带中心图标时自动提升到 H。</summary>
        public QrErrorLevel ErrorLevel
        {
            get => (QrErrorLevel)GetValue(ErrorLevelProperty);
            set => SetValue(ErrorLevelProperty, value);
        }

        /// <summary>状态为已过期 / 加载中时点击刷新（antd onRefresh）。</summary>
        public event EventHandler? Refresh;

        public AntQRCode()
        {
            Cursor = System.Windows.Input.Cursors.Hand;
            MouseLeftButtonUp += (_, _) =>
            {
                if (Status is QRCodeStatus.Expired) Refresh?.Invoke(this, EventArgs.Empty);
            };
            ToolTip = null;

            _loadingTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            _loadingTimer.Tick += (_, _) =>
            {
                _loadingAngle = (_loadingAngle + 5) % 360;
                InvalidateVisual();
            };
            Unloaded += (_, _) => _loadingTimer.Stop();
            Loaded += (_, _) =>
            {
                if (Status == QRCodeStatus.Loading) _loadingTimer.Start();
            };
        }

        private bool[,]? _modules;
        private readonly DispatcherTimer _loadingTimer;
        private double _loadingAngle;

        private static void OnStatusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (AntQRCode)d;
            if (control.Status == QRCodeStatus.Loading) control._loadingTimer.Start();
            else
            {
                control._loadingTimer.Stop();
                control._loadingAngle = 0;
            }
        }
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>

        public string Value
        {
            get => (string)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }
        /// <summary>尺寸。<para>English: Gets or sets the Size value.</para></summary>

        public double Size
        {
            get => (double)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }
        /// <summary>获取或设置 Foreground。<para>English: Gets or sets the Foreground value.</para></summary>

        public Brush Foreground
        {
            get => (Brush)GetValue(ForegroundProperty);
            set => SetValue(ForegroundProperty, value);
        }
        /// <summary>获取或设置 Background。<para>English: Gets or sets the Background value.</para></summary>

        public Brush Background
        {
            get => (Brush)GetValue(BackgroundProperty);
            set => SetValue(BackgroundProperty, value);
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (AntQRCode)d;
            control.Reencode();
        }

        private static void OnErrorLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (AntQRCode)d;
            control.Reencode();
        }

        private static void OnIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (AntQRCode)d;
            control.Reencode();
        }

        /// <summary>
        /// 中心图标会遮挡约 7% 的模块，低纠错等级无法还原，
        /// 因此带图标时强制使用 H 级纠错；无图标时按 ErrorLevel。
        /// </summary>
        private void Reencode()
        {
            var effective = Icon != null ? QrErrorLevel.H : ErrorLevel;
            _modules = string.IsNullOrEmpty(Value) ? null : QrEncoder.Encode(Value, effective);
            InvalidateVisual();
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            double size = double.IsInfinity(Size) ? Math.Min(availableSize.Width, availableSize.Height) : Size;
            return new Size(size, size);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double side = Math.Min(ActualWidth, ActualHeight);
            if (side <= 0) return;

            if (Background != null)
            {
                dc.DrawRectangle(Background, null, new Rect(0, 0, side, side));
            }

            if (IsBordered)
            {
                var pen = new Pen(new SolidColorBrush(Color.FromRgb(0xD9, 0xD9, 0xD9)), 1);
                dc.DrawRectangle(null, pen, new Rect(0.5, 0.5, side - 1, side - 1));
            }

            if (_modules != null)
            {
                const int quiet = 4;
                int count = _modules.GetLength(0);
                double cell = side / (count + quiet * 2);
                Brush brush = Foreground ?? Brushes.Black;
                var edges = new int[count + quiet * 2 + 1];
                for (int i = 0; i <= count + quiet * 2; i++)
                {
                    edges[i] = (int)Math.Round(i * cell);
                }
                for (int row = 0; row < count; row++)
                {
                    for (int col = 0; col < count; col++)
                    {
                        if (!_modules[row, col]) continue;
                        int x0 = edges[col + quiet];
                        int y0 = edges[row + quiet];
                        int x1 = edges[col + quiet + 1];
                        int y1 = edges[row + quiet + 1];
                        dc.DrawRectangle(brush, null, new Rect(x0, y0, x1 - x0, y1 - y0));
                    }
                }
            }

            // 中心图标：白底圆角方块 + 图片
            if (Icon != null)
            {
                double box = IconSize > 0 ? Math.Min(side, IconSize) : side * 0.22;
                double pad = box * 0.14;
                var rect = new Rect((side - box) / 2, (side - box) / 2, box, box);
                dc.DrawRoundedRectangle(Background ?? Brushes.White, null, rect, box * 0.12, box * 0.12);
                var inner = new Rect(rect.X + pad, rect.Y + pad, box - pad * 2, box - pad * 2);
                dc.DrawImage(Icon, inner);
            }

            // 状态覆盖层
            if (Status == QRCodeStatus.Active) return;

            var overlay = new SolidColorBrush(Color.FromArgb(0xE6, 0xFF, 0xFF, 0xFF));
            dc.DrawRectangle(overlay, null, new Rect(0, 0, side, side));
            double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            var primary = new SolidColorBrush(Color.FromRgb(0x16, 0x77, 0xFF));

            if (Status == QRCodeStatus.Loading)
            {
                // antd Spin 风格：四个蓝点沿轨道旋转，带渐隐拖尾，首点略放大
                double cx = side / 2, cy = side / 2;
                double orbit = side * 0.105, dot = side * 0.027;
                byte[] alphas = { 0xFF, 0xCC, 0x99, 0x66 };
                for (int i = 0; i < 4; i++)
                {
                    double angle = (_loadingAngle + i * 90) * Math.PI / 180;
                    double x = cx + Math.Cos(angle) * orbit;
                    double y = cy + Math.Sin(angle) * orbit;
                    double radius = i == 0 ? dot * 1.2 : dot;
                    var brush = new SolidColorBrush(Color.FromArgb(alphas[i], 0x16, 0x77, 0xFF));
                    dc.DrawEllipse(brush, null, new Point(x, y), radius, radius);
                }

                return;
            }

            var typeface = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
            if (Status == QRCodeStatus.Scanned)
            {
                var scanned = new FormattedText("已扫描", System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, typeface, 14, Brushes.Black, dpi);
                dc.DrawText(scanned, new Point((side - scanned.Width) / 2, (side - scanned.Height) / 2));
                return;
            }

            var expired = new FormattedText("二维码过期", System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight, typeface, 14, Brushes.Black, dpi);
            dc.DrawText(expired, new Point((side - expired.Width) / 2, side / 2 - expired.Height - 8));

            var refresh = new FormattedText("点击刷新", System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight, typeface, 12, primary, dpi);
            double rowY = side / 2 + 4;
            dc.DrawText(refresh, new Point(side / 2 - 18, rowY));

            var arrowTypeface = new Typeface(new FontFamily("Segoe UI Symbol"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
            var arrow = new FormattedText("\u21BB", System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight, arrowTypeface, 16, primary, dpi);
            dc.DrawText(arrow, new Point(side / 2 - 38, rowY - 4));
        }
    }

    internal static class QrEncoder
    {
        private static readonly int[][] DataCodewords =
        {
            new[] { 19, 34, 55, 80 }, // L
            new[] { 16, 28, 44, 64 }, // M
            new[] { 13, 22, 34, 48 }, // Q
            new[] { 9, 16, 26, 36 },  // H
        };

        // 版本 1–4 的分块数与每块纠错码字数（M/Q/H 的高版本会拆成多个块）
        private static readonly int[][] BlockCounts =
        {
            new[] { 1, 1, 1, 1 },
            new[] { 1, 1, 1, 2 },
            new[] { 1, 1, 2, 2 },
            new[] { 1, 1, 2, 4 },
        };

        private static readonly int[][] EccPerBlock =
        {
            new[] { 7, 10, 15, 20 },
            new[] { 10, 16, 26, 18 },
            new[] { 13, 22, 18, 26 },
            new[] { 17, 28, 22, 16 },
        };

        public static bool[,] Encode(string text, QrErrorLevel level)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text ?? string.Empty);
            int li = (int)level;
            int version = SelectVersion(bytes.Length, li);
            int dataCount = DataCodewords[li][version - 1];
            int blockCount = BlockCounts[li][version - 1];
            int eccCount = EccPerBlock[li][version - 1];

            byte[] data = BuildData(bytes, dataCount);
            int perBlock = dataCount / blockCount;
            var dataBlocks = new byte[blockCount][];
            var eccBlocks = new byte[blockCount][];
            for (int b = 0; b < blockCount; b++)
            {
                dataBlocks[b] = new byte[perBlock];
                Array.Copy(data, b * perBlock, dataBlocks[b], 0, perBlock);
                eccBlocks[b] = ReedSolomon(dataBlocks[b], eccCount);
            }

            // 按 QR 规范交织数据块与纠错块
            var codewords = new byte[dataCount + eccCount * blockCount];
            int index = 0;
            for (int i = 0; i < perBlock; i++)
                for (int b = 0; b < blockCount; b++)
                    codewords[index++] = dataBlocks[b][i];
            for (int i = 0; i < eccCount; i++)
                for (int b = 0; b < blockCount; b++)
                    codewords[index++] = eccBlocks[b][i];

            int size = 17 + version * 4;
            var modules = new bool[size, size];
            var reserved = new bool[size, size];

            PlaceFinder(modules, reserved, 0, 0);
            PlaceFinder(modules, reserved, size - 7, 0);
            PlaceFinder(modules, reserved, 0, size - 7);
            PlaceTiming(modules, reserved);
            PlaceAlignment(modules, reserved, version);
            modules[size - 8, 8] = true;
            reserved[size - 8, 8] = true;
            ReserveFormat(reserved, size);
            PlaceData(modules, reserved, codewords, 0);

            int bestMask = 0;
            int bestPenalty = int.MaxValue;
            bool[,]? best = null;
            for (int mask = 0; mask < 8; mask++)
            {
                var candidate = Clone(modules);
                ApplyMask(candidate, reserved, mask);
                WriteFormat(candidate, size, mask, level);
                int penalty = Penalty(candidate);
                if (penalty < bestPenalty)
                {
                    bestPenalty = penalty;
                    bestMask = mask;
                    best = candidate;
                }
            }
            return best ?? modules;
        }

        private static int SelectVersion(int byteCount, int level)
        {
            for (int v = 1; v <= DataCodewords[level].Length; v++)
            {
                int capacityBits = DataCodewords[level][v - 1] * 8;
                int neededBits = 4 + 8 + byteCount * 8;
                if (neededBits + 4 <= capacityBits)
                {
                    return v;
                }
            }
            throw new ArgumentException("内容过长，QRCode 仅支持到版本 4，当前纠错等级容量不足。", nameof(byteCount));
        }

        private static byte[] BuildData(byte[] bytes, int dataCount)
        {
            var bits = new BitWriter(dataCount * 8);
            bits.Write(0x4, 4);
            bits.Write(bytes.Length, 8);
            foreach (byte b in bytes) bits.Write(b, 8);

            int remaining = dataCount * 8 - bits.Length;
            int terminator = Math.Min(4, remaining);
            if (terminator > 0) bits.Write(0, terminator);
            while (bits.Length % 8 != 0) bits.Write(0, 1);

            byte[] result = bits.ToBytes();
            var full = new byte[dataCount];
            Array.Copy(result, full, result.Length);
            int index = result.Length;
            bool useEc = true;
            while (index < dataCount)
            {
                full[index++] = useEc ? (byte)0xEC : (byte)0x11;
                useEc = !useEc;
            }
            return full;
        }

        private static void PlaceFinder(bool[,] modules, bool[,] reserved, int left, int top)
        {
            int size = modules.GetLength(0);
            for (int dr = -1; dr <= 7; dr++)
            {
                for (int dc = -1; dc <= 7; dc++)
                {
                    int r = top + dr;
                    int c = left + dc;
                    if (r < 0 || c < 0 || r >= size || c >= size) continue;
                    bool dark = (dr >= 0 && dr <= 6 && (dc == 0 || dc == 6))
                        || (dc >= 0 && dc <= 6 && (dr == 0 || dr == 6))
                        || (dr >= 2 && dr <= 4 && dc >= 2 && dc <= 4);
                    modules[r, c] = dark;
                    reserved[r, c] = true;
                }
            }
        }

        private static void PlaceTiming(bool[,] modules, bool[,] reserved)
        {
            int size = modules.GetLength(0);
            for (int i = 8; i < size - 8; i++)
            {
                bool dark = i % 2 == 0;
                modules[6, i] = dark;
                reserved[6, i] = true;
                modules[i, 6] = dark;
                reserved[i, 6] = true;
            }
        }

        private static void PlaceAlignment(bool[,] modules, bool[,] reserved, int version)
        {
            if (version < 2) return;
            int size = modules.GetLength(0);
            int center = size - 7;
            for (int dr = -2; dr <= 2; dr++)
            {
                for (int dc = -2; dc <= 2; dc++)
                {
                    modules[center + dr, center + dc] = Math.Max(Math.Abs(dr), Math.Abs(dc)) != 1;
                    reserved[center + dr, center + dc] = true;
                }
            }
        }

        private static void ReserveFormat(bool[,] reserved, int size)
        {
            for (int i = 0; i <= 8; i++)
            {
                reserved[8, i] = true;
                reserved[i, 8] = true;
            }
            for (int i = 0; i < 8; i++)
            {
                reserved[8, size - 1 - i] = true;
                reserved[size - 1 - i, 8] = true;
            }
        }

        private static void PlaceData(bool[,] modules, bool[,] reserved, byte[] codewords, int mask)
        {
            int size = modules.GetLength(0);
            int bitIndex = 0;
            bool upward = true;
            for (int right = size - 1; right >= 1; right -= 2)
            {
                if (right == 6) right = 5;
                for (int i = 0; i < size; i++)
                {
                    int row = upward ? size - 1 - i : i;
                    for (int j = 0; j < 2; j++)
                    {
                        int col = right - j;
                        if (reserved[row, col]) continue;
                        bool dark = false;
                        if (bitIndex < codewords.Length * 8)
                        {
                            dark = ((codewords[bitIndex >> 3] >> (7 - (bitIndex & 7))) & 1) == 1;
                            bitIndex++;
                        }
                        modules[row, col] = dark;
                    }
                }
                upward = !upward;
            }
        }

        private static void ApplyMask(bool[,] modules, bool[,] reserved, int mask)
        {
            int size = modules.GetLength(0);
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    if (reserved[r, c]) continue;
                    if (Mask(mask, r, c)) modules[r, c] = !modules[r, c];
                }
            }
        }

        private static bool Mask(int mask, int r, int c)
        {
            return mask switch
            {
                0 => (r + c) % 2 == 0,
                1 => r % 2 == 0,
                2 => c % 3 == 0,
                3 => (r + c) % 3 == 0,
                4 => (r / 2 + c / 3) % 2 == 0,
                5 => (r * c) % 2 + (r * c) % 3 == 0,
                6 => ((r * c) % 2 + (r * c) % 3) % 2 == 0,
                _ => ((r + c) % 2 + (r * c) % 3) % 2 == 0
            };
        }

        private static void WriteFormat(bool[,] modules, int size, int mask, QrErrorLevel level)
        {
            int levelBits = level switch
            {
                QrErrorLevel.L => 1,
                QrErrorLevel.M => 0,
                QrErrorLevel.Q => 3,
                _ => 2,
            };
            int data = (levelBits << 3) | mask;
            int rem = data;
            for (int i = 0; i < 10; i++)
            {
                rem = (rem << 1) ^ ((rem >> 9) * 0x537);
            }
            int bits = ((data << 10) | rem) ^ 0x5412;

            for (int i = 0; i <= 5; i++) modules[i, 8] = GetBit(bits, i);
            modules[7, 8] = GetBit(bits, 6);
            modules[8, 8] = GetBit(bits, 7);
            modules[8, 7] = GetBit(bits, 8);
            for (int i = 9; i < 15; i++) modules[8, 14 - i] = GetBit(bits, i);

            for (int i = 0; i < 8; i++) modules[8, size - 1 - i] = GetBit(bits, i);
            for (int i = 8; i < 15; i++) modules[size - 15 + i, 8] = GetBit(bits, i);
            modules[size - 8, 8] = true;
        }

        private static bool GetBit(int value, int index) => ((value >> index) & 1) == 1;

        private static bool[,] Clone(bool[,] source)
        {
            int size = source.GetLength(0);
            var copy = new bool[size, size];
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    copy[r, c] = source[r, c];
            return copy;
        }

        private static int Penalty(bool[,] modules)
        {
            int size = modules.GetLength(0);
            int score = 0;

            for (int r = 0; r < size; r++)
            {
                int run = 1;
                for (int c = 1; c < size; c++)
                {
                    if (modules[r, c] == modules[r, c - 1]) run++;
                    else { if (run >= 5) score += 3 + run - 5; run = 1; }
                }
                if (run >= 5) score += 3 + run - 5;
            }
            for (int c = 0; c < size; c++)
            {
                int run = 1;
                for (int r = 1; r < size; r++)
                {
                    if (modules[r, c] == modules[r - 1, c]) run++;
                    else { if (run >= 5) score += 3 + run - 5; run = 1; }
                }
                if (run >= 5) score += 3 + run - 5;
            }

            for (int r = 0; r < size - 1; r++)
                for (int c = 0; c < size - 1; c++)
                {
                    bool v = modules[r, c];
                    if (v == modules[r, c + 1] && v == modules[r + 1, c] && v == modules[r + 1, c + 1])
                        score += 3;
                }

            for (int r = 0; r < size; r++)
                for (int c = 0; c < size - 6; c++)
                    if (modules[r, c] && !modules[r, c + 1] && modules[r, c + 2] && modules[r, c + 3]
                        && modules[r, c + 4] && !modules[r, c + 5] && modules[r, c + 6])
                        score += 40;
            for (int c = 0; c < size; c++)
                for (int r = 0; r < size - 6; r++)
                    if (modules[r, c] && !modules[r + 1, c] && modules[r + 2, c] && modules[r + 3, c]
                        && modules[r + 4, c] && !modules[r + 5, c] && modules[r + 6, c])
                        score += 40;

            int dark = 0;
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    if (modules[r, c]) dark++;
            double percent = dark * 100.0 / (size * size);
            score += (int)(Math.Abs(percent - 50) / 5) * 10;
            return score;
        }

        private static readonly byte[] Exp = BuildExp();
        private static readonly byte[] Log = BuildLog(Exp);

        private static byte[] BuildExp()
        {
            var table = new byte[512];
            int value = 1;
            for (int i = 0; i < 255; i++)
            {
                table[i] = (byte)value;
                value <<= 1;
                if ((value & 0x100) != 0) value ^= 0x11D;
            }
            for (int i = 255; i < 512; i++) table[i] = table[i - 255];
            return table;
        }

        private static byte[] BuildLog(byte[] exp)
        {
            var table = new byte[256];
            for (int i = 0; i < 255; i++) table[exp[i]] = (byte)i;
            return table;
        }

        private static byte Mul(byte a, byte b)
        {
            if (a == 0 || b == 0) return 0;
            return Exp[Log[a] + Log[b]];
        }

        private static byte[] ReedSolomon(byte[] data, int degree)
        {
            var generator = new byte[] { 1 };
            for (int i = 0; i < degree; i++)
            {
                var next = new byte[generator.Length + 1];
                for (int j = 0; j < generator.Length; j++)
                {
                    next[j] ^= generator[j];
                    next[j + 1] ^= Mul(generator[j], Exp[i]);
                }
                generator = next;
            }

            var remainder = new byte[degree];
            foreach (byte value in data)
            {
                byte factor = (byte)(value ^ remainder[0]);
                Array.Copy(remainder, 1, remainder, 0, degree - 1);
                remainder[degree - 1] = 0;
                for (int i = 0; i < degree; i++)
                {
                    remainder[i] ^= Mul(generator[i + 1], factor);
                }
            }
            return remainder;
        }

        private sealed class BitWriter
        {
            private readonly List<byte> _bytes = new();
            private int _current;
            private int _used;
            private int _length;

            public BitWriter(int capacityBits)
            {
                _bytes.Capacity = (capacityBits + 7) / 8;
            }

            public int Length => _length;

            public void Write(int value, int count)
            {
                for (int i = count - 1; i >= 0; i--)
                {
                    _current = (_current << 1) | ((value >> i) & 1);
                    _used++;
                    _length++;
                    if (_used == 8)
                    {
                        _bytes.Add((byte)_current);
                        _current = 0;
                        _used = 0;
                    }
                }
            }

            public byte[] ToBytes()
            {
                var copy = new List<byte>(_bytes);
                if (_used > 0)
                {
                    copy.Add((byte)(_current << (8 - _used)));
                }
                return copy.ToArray();
            }
        }
    }
}
