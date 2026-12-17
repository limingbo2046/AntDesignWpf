using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AntDesign.Wpf;
using AntDesign.Wpf.Gallery.Controls;

namespace AntDesign.Wpf.Gallery.Pages
{
    public partial class ChartPage : UserControl
    {
        private static readonly Color[] AntPalette =
        {
            Color.FromRgb(0x5B, 0x8F, 0xF9), Color.FromRgb(0x5A, 0xD8, 0xA6),
            Color.FromRgb(0x5D, 0x70, 0x92), Color.FromRgb(0xF6, 0xBD, 0x16),
            Color.FromRgb(0xE8, 0x68, 0x4A)
        };

        private int _exportRound;

        public ChartPage()
        {
            InitializeComponent();
            BuildAll();
            AppendUsageSamples();
        }

        /// <summary>在每个图表大类末尾插入「用法示例」：同一份能力的 C# 与 XAML 两种写法。</summary>
        private void AppendUsageSamples()
        {
            if (Content is not Panel root) return;

            foreach (var sample in ChartUsageSamples.All())
            {
                if (FindName(sample.CategoryName) is not FrameworkElement category) continue;

                int index = root.Children.IndexOf(category);
                if (index < 0) continue;

                // 大类本身只有标题，各个二级小节是它的兄弟节点；下一个大类之前即本大类的末尾
                int insertAt = root.Children.Count;
                for (int i = index + 1; i < root.Children.Count; i++)
                {
                    if (root.Children[i] is FrameworkElement sibling
                        && sibling.Name.EndsWith("Category", StringComparison.Ordinal))
                    {
                        insertAt = i;
                        break;
                    }
                }

                var section = BuildUsageSection(sample, CategoryTitle(category));
                root.Children.Insert(insertAt, section);
                RegisterName(section.Name, section);
            }
        }

        /// <summary>大类标题取自该大类第一个 TextBlock（如「折线图 Line」），用于拼出不重复的锚点文案。</summary>
        private static string CategoryTitle(FrameworkElement category)
        {
            if (category is Panel panel)
            {
                foreach (var child in panel.Children)
                {
                    if (child is TextBlock tb && !string.IsNullOrWhiteSpace(tb.Text)) return tb.Text.Trim();
                }
            }
            return string.Empty;
        }

        private FrameworkElement BuildUsageSection(ChartUsageSample sample, string categoryTitle)
        {
            var panel = new StackPanel
            {
                Name = sample.CategoryName.Substring(0, sample.CategoryName.Length - "Category".Length) + "Usage",
                Margin = new Thickness(0, 0, 0, 32)
            };

            var title = new TextBlock
            {
                Text = string.IsNullOrWhiteSpace(categoryTitle) ? "用法示例" : $"用法示例 · {categoryTitle}",
                FontSize = 15,
                FontWeight = FontWeights.SemiBold
            };
            title.SetResourceReference(TextBlock.ForegroundProperty, "AntTextBrush");
            panel.Children.Add(title);

            var desc = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 4, 0, 0),
                Text = sample.Description + " 下面两段等价，任选一种：XAML 声明属性 + 代码里赋 Data，或全部在 C# 里写完。"
            };
            desc.SetResourceReference(TextBlock.StyleProperty, "AntTextSecondary");
            panel.Children.Add(desc);

            panel.Children.Add(new CodeSampleBlock { Code = sample.Cs.Trim(), Language = "C#" });
            panel.Children.Add(new CodeSampleBlock { Code = sample.Xaml.Trim(), Language = "XAML" });
            return panel;
        }

        private void BuildAll()
        {
            BuildBasic();
            BuildShapes();
            BuildTrails();
            BuildSeries();
            BuildDash();
            BuildInteraction();
            BuildNulls();
            BuildSameColor();
            BuildNormalize();
            BuildWeather();
            BuildThreshold();
            BuildEndLabels();
            BuildAnnotations();
            BuildSlider();
            BuildExport();
            BuildColumns();
        }

        // ============ 基础 ============

        private void BuildBasic()
        {
            var years = new[] { "1991", "1992", "1993", "1994", "1995", "1996", "1997", "1998", "1999" };
            var a = new[] { 3d, 4, 3.5, 5, 4.9, 6, 7, 9, 13 };
            var b = new[] { 4d, 3.2, 4.8, 4.1, 5.6, 5.2, 6.4, 8.1, 11.6 };

            BasicChart.Data = years.Select((y, i) => new YearValue(y, a[i])).ToList();
            CirclePointChart.Data = years.Select((y, i) => new YearValue(y, b[i])).ToList();
            CirclePointChart.XAxisTitle = "年份";
            CirclePointChart.YAxisTitle = "销量（万）";
        }

        private void BuildShapes()
        {
            var years = new[] { "1991", "1992", "1993", "1994", "1995", "1996", "1997" };
            var smooth = new[] { 8d, 9, 9.1, 10, 12, 12.9, 12.9 };
            var step = new[] { 3d, 4, 3.5, 5, 4.9, 6, 5.4 };
            var area = new[] { 8d, 9, 9.1, 9.3, 12, 12.9, 12.9 };

            SmoothChart.Data = years.Select((y, i) => new YearValue(y, smooth[i])).ToList();
            StepChart.Data = years.Select((y, i) => new YearValue(y, step[i])).ToList();
            MidStepChart.Data = years.Select((y, i) => new YearValue(y, step[i] * 1.1)).ToList();
            AreaChart.Data = years.Select((y, i) => new YearValue(y, area[i])).ToList();
            AreaChart.Palette = new[] { "#21B57A" };
        }

        // ============ 变宽折线 ============

        private void BuildTrails()
        {
            var years = new[] { "1991", "1992", "1993", "1994", "1995", "1996", "1997", "1998", "1999" };
            var v = new[] { 3d, 4, 3.5, 5, 7, 11, 8, 13, 16 };
            var v2 = new[] { 6d, 5, 7, 4.5, 8, 12, 10, 14, 17 };

            TrailChart.Data = years.Select((y, i) => new YearValue(y, v[i])).ToList();
            TrailAreaChart.Data = years.Select((y, i) => new YearValue(y, v2[i])).ToList();
            TrailAreaChart.Palette = new[] { "#5B8FF9" };
        }

        // ============ 多系列 ============

        private static readonly string[] Months =
        {
            "1月", "2月", "3月", "4月", "5月", "6月", "7月", "8月", "9月", "10月", "11月", "12月"
        };

        private void BuildSeries()
        {
            var rows = new List<SeriesRow>();
            double[] a = { 120, 132, 101, 134, 90, 230, 210, 182, 191, 234, 290, 330 };
            double[] b = { 220, 182, 191, 234, 290, 330, 310, 301, 334, 390, 330, 320 };
            double[] c = { 150, 232, 201, 154, 190, 330, 410, 380, 350, 300, 260, 240 };

            for (int i = 0; i < Months.Length; i++)
            {
                rows.Add(new SeriesRow(Months[i], "邮件营销", a[i]));
                rows.Add(new SeriesRow(Months[i], "联盟广告", b[i]));
                rows.Add(new SeriesRow(Months[i], "视频广告", c[i]));
            }

            MultiChart.Data = rows;
            MultiChart.Palette = AntPalette.Take(3).Select(x => (object)new SolidColorBrush(x)).ToList();
        }

        private void BuildDash()
        {
            // 按系列下发完整线型：颜色 / 线宽 / 虚线节奏 / 线形，一次到位
            var styleRows = new List<SeriesRow>();
            double[] s1 = { 120, 132, 101, 134, 90, 230, 210, 182, 191, 234, 290, 330 };
            double[] s2 = { 220, 182, 191, 234, 290, 330, 310, 301, 334, 390, 330, 320 };
            double[] s3 = { 150, 232, 201, 154, 190, 330, 410, 380, 350, 300, 260, 240 };
            for (int i = 0; i < Months.Length; i++)
            {
                styleRows.Add(new SeriesRow(Months[i], "成交额", s1[i]));
                styleRows.Add(new SeriesRow(Months[i], "目标值", s2[i]));
                styleRows.Add(new SeriesRow(Months[i], "去年同期", s3[i]));
            }

            SeriesStyleChart.Data = styleRows;
            SeriesStyleChart.SeriesStyle = new Dictionary<string, ChartSeriesStyle>
            {
                ["成交额"] = new ChartSeriesStyle
                {
                    Color = Color.FromRgb(0x5B, 0x8F, 0xF9),
                    Width = 2.5,
                    Shape = LineShape.Line
                },
                ["目标值"] = new ChartSeriesStyle
                {
                    Color = Color.FromRgb(0xFA, 0xAD, 0x14),
                    Width = 2,
                    Dash = new DoubleCollection { 6, 4 }
                },
                ["去年同期"] = new ChartSeriesStyle
                {
                    Color = Color.FromRgb(0x8C, 0x8C, 0x8C),
                    Width = 2,
                    Dash = new DoubleCollection { 1, 3 },
                    Opacity = 0.85,
                    Shape = LineShape.Smooth
                }
            };

            var rows = new List<SeriesRow>();
            double[] a = { 120345, 132088, 101234, 134567, 90123, 230456, 210789, 182345, 191234, 234567, 290123, 330456 };
            double[] b = { 220123, 182456, 191234, 234567, 290345, 330123, 310456, 301234, 334567, 390123, 330456, 320789 };
            double[] c = { 150234, 232345, 201456, 154567, 190678, 330789, 410123, 380456, 350789, 300123, 260456, 240789 };

            for (int i = 0; i < Months.Length; i++)
            {
                rows.Add(new SeriesRow(Months[i], "注册量", a[i]));
                rows.Add(new SeriesRow(Months[i], "下单量", b[i]));
                rows.Add(new SeriesRow(Months[i], "退款量", c[i]));
            }

            DashChart.Data = rows;
            DashChart.Palette = new[] { "#30BF78", "#F4664A", "#FAAD14" };
            DashChart.SeriesDash = new Dictionary<string, DoubleCollection>
            {
                ["注册量"] = new DoubleCollection { 4, 4 }
            };
            DashChart.SeriesOpacity = new Dictionary<string, double>
            {
                ["下单量"] = 0.5,
                ["退款量"] = 0.5
            };
        }

        // ============ 交互 ============

        private void BuildInteraction()
        {
            var start = new DateTime(2026, 1, 1);
            var random = new Random(20261211);
            var ticks = new List<TickRow>();
            double v = 820;
            for (int i = 0; i < 120; i++)
            {
                v += random.Next(-60, 70);
                ticks.Add(new TickRow(start.AddDays(i), Math.Round(v, 1)));
            }
            BrushChart.Data = ticks;

            var rows = new List<SeriesRow>();
            double[] click = { 120, 160, 101, 134, 90, 230, 210, 182, 191, 234, 290, 330 };
            double[] conv = { 60, 92, 71, 88, 52, 130, 118, 96, 104, 128, 160, 190 };
            for (int i = 0; i < Months.Length; i++)
            {
                rows.Add(new SeriesRow(Months[i], "访问量", click[i]));
                rows.Add(new SeriesRow(Months[i], "转化量", conv[i]));
            }
            ClickChart.Data = rows;

            ClickResult.Children.Clear();
            ClickResult.Children.Add(new TextBlock
            {
                Text = "点击绘图区任意位置，这里显示映射到的数据值（GetDataAt / shared）",
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                Foreground = (Brush)Application.Current.Resources["AntTextSecondaryBrush"]
            });
        }

        // 框选区间变化：把结果回显到文字，验证 XRangeChanged 与 ResetXFilter
        private void OnBrushRangeChanged(object? sender, ChartXRangeEventArgs e)
        {
            if (!e.IsFiltered)
            {
                BrushResult.Text = "当前显示全部时间段";
                return;
            }
            BrushResult.Text = string.Format(CultureInfo.CurrentCulture, "已选 {0} ~ {1}",
                DateTime.FromOADate(e.Min!.Value).ToString("yyyy/MM/dd", CultureInfo.CurrentCulture),
                DateTime.FromOADate(e.Max!.Value).ToString("yyyy/MM/dd", CultureInfo.CurrentCulture));
        }

        private void OnResetBrush(object sender, RoutedEventArgs e) => BrushChart.ResetXFilter();

        private void OnChartClick(object sender, ChartClickEventArgs e)
        {
            var secondary = (Brush)Application.Current.Resources["AntTextSecondaryBrush"];
            var primary = (Brush)Application.Current.Resources["AntTextBrush"];

            ClickResult.Children.Clear();

            string head = string.IsNullOrEmpty(e.XLabel)
                ? e.X.ToString("0.##", CultureInfo.CurrentCulture)
                : e.XLabel;

            // 用 GetDataAt 复算一遍，验证 public API 与事件结果一致（shared: true）
            int viaApi = ClickChart.GetDataAt(e.Position).Count;

            ClickResult.Children.Add(new TextBlock
            {
                Text = string.Format(CultureInfo.CurrentCulture, "{0} · {1} 个系列（GetDataAt 返回 {2} 条）", head, e.Points.Count, viaApi),
                FontSize = 12,
                Foreground = primary
            });

            int index = 0;
            foreach (var p in e.Points)
            {
                var color = AntPalette[index % AntPalette.Length];
                index++;

                var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 0) };

                row.Children.Add(new System.Windows.Shapes.Ellipse
                {
                    Width = 8,
                    Height = 8,
                    Margin = new Thickness(0, 0, 8, 0),
                    VerticalAlignment = VerticalAlignment.Center,
                    Fill = new SolidColorBrush(color)
                });

                row.Children.Add(new TextBlock
                {
                    Text = p.Series,
                    FontSize = 12,
                    Width = 72,
                    Foreground = secondary,
                    VerticalAlignment = VerticalAlignment.Center
                });

                row.Children.Add(new TextBlock
                {
                    Text = p.Value.ToString("0.##", CultureInfo.CurrentCulture),
                    FontSize = 12,
                    Foreground = primary,
                    VerticalAlignment = VerticalAlignment.Center
                });

                ClickResult.Children.Add(row);
            }
        }

        // 切换 connectNulls：同一份带 NaN 的数据，连接段开 / 关
        private void OnToggleConnect(object sender, RoutedEventArgs e)
        {
            ConnectChart.ConnectNulls = !ConnectChart.ConnectNulls;
            ConnectState.Text = ConnectChart.ConnectNulls ? "连接段 #AAA · 实线" : "已断开 · 缺失处留白";
        }

        // ============ 缺失值 ============

        private void BuildNulls()
        {
            double?[] values = { 820, 932, 901, null, null, null, 1290, 1330, 1320, 1290, 1410, 1520 };
            var rows = new List<NullRow>();
            for (int i = 0; i < Months.Length; i++)
                rows.Add(new NullRow(Months[i], values[i] ?? double.NaN));

            NullChart.Data = rows;
            ConnectChart.Data = rows;
            ConnectChart.Title = "股价走势";
            ConnectChart.Subtitle = "缺失区间以灰色连接段跨过";
            ConnectChart.ConnectNulls = true;
            ConnectState.Text = "连接段 #AAA · 实线";
        }

        // ============ 同色多折线 ============

        private void BuildSameColor()
        {
            string[] years = { "2010", "2011", "2012", "2013", "2014", "2015", "2016" };
            var divisions = new (string Name, double[] Values)[]
            {
                ("东北部", new[] { 8.3, 8.1, 7.9, 7.4, 6.8, 6.2, 5.7 }),
                ("中西部", new[] { 7.1, 6.8, 6.4, 6.0, 5.6, 5.1, 4.8 }),
                ("南部", new[] { 6.2, 6.0, 5.7, 5.4, 5.1, 4.7, 4.4 }),
                ("西部", new[] { 5.4, 5.2, 5.0, 4.8, 4.5, 4.2, 3.9 })
            };

            var rows = new List<SeriesRow>();
            foreach (var d in divisions)
                for (int i = 0; i < years.Length; i++)
                    rows.Add(new SeriesRow(years[i], d.Name, d.Values[i]));

            SameChart.Data = rows;
        }

        // ============ 指数归一化 ============

        private void BuildNormalize()
        {
            var months = new[] { "2026-01", "2026-02", "2026-03", "2026-04", "2026-05", "2026-06",
                                 "2026-07", "2026-08", "2026-09", "2026-10", "2026-11", "2026-12" };
            var indices = new (string Name, double[] Values)[]
            {
                ("上证指数", new double[] { 3280, 3410, 3365, 3520, 3475, 3610, 3585, 3705, 3660, 3820, 3905, 3980 }),
                ("纳斯达克", new double[] { 15200, 15850, 15420, 16180, 15960, 16650, 16420, 17100, 16880, 17520, 17960, 18430 }),
                ("恒生指数", new double[] { 20150, 19680, 20340, 19820, 20560, 20110, 20870, 20430, 21150, 20720, 21380, 21960 })
            };

            var rows = new List<SeriesRow>();
            foreach (var idx in indices)
                for (int i = 0; i < months.Length; i++)
                    rows.Add(new SeriesRow(months[i], idx.Name, idx.Values[i]));

            RawIndexChart.Data = rows;
            NormalizeChart.Data = rows;
            NormalizeChart.Normalize = true;
            NormalizeChart.NormalizeBasis = ChartNormalizeBasis.First;
        }

        // ============ 按天气分色 ============

        private void BuildWeather()
        {
            string[] dates = { "03-01", "03-02", "03-03", "03-04", "03-05", "03-06", "03-07",
                               "03-08", "03-09", "03-10", "03-11", "03-12", "03-13", "03-14" };
            string[] weather = { "多云", "多云", "小雨", "小雨", "阴", "阴", "晴",
                                 "晴", "多云", "小雨", "小雨", "阴", "晴", "晴" };
            double[] values = { 14, 16, 12, 9, 8, 11, 15, 18, 17, 13, 10, 12, 17, 20 };

            var rows = new List<WeatherRow>();
            for (int i = 0; i < dates.Length; i++)
                rows.Add(new WeatherRow(dates[i], weather[i], values[i]));

            WeatherChart.Data = rows;

            // 天气 → 颜色：晴天暖黄、雨天蓝、阴天灰蓝，比默认调色板更贴语义
            WeatherChart.SegmentColors = new System.Collections.Hashtable
            {
                { "晴", "#F6BD16" },
                { "多云", "#5B8FF9" },
                { "小雨", "#6DC8EC" },
                { "阴", "#5D7092" }
            };
        }

        // ============ 阈值分色 ============

        private void BuildThreshold()
        {
            double[] temps = { 32, 38, 45, 55, 63, 71, 78, 76, 66, 52, 41, 34 };
            var rows = new List<MonthValue>();
            for (int i = 0; i < Months.Length; i++)
                rows.Add(new MonthValue(Months[i], temps[i]));

            ThresholdChart.Data = rows;
            ThresholdChart.Threshold = 55;
            ThresholdChart.ThresholdColor = new SolidColorBrush(Color.FromRgb(0xF4, 0x66, 0x4A));
        }

        // ============ 末端文字标注 ============

        private void BuildEndLabels()
        {
            var lines = new (string Name, double[] Values)[]
            {
                ("线上零售", new double[] { 320, 412, 468, 552, 605, 678, 742, 838, 905, 968, 1012, 1105 }),
                ("门店自提", new double[] { 180, 205, 268, 296, 318, 355, 372, 402, 428, 455, 470, 498 }),
                ("跨境业务", new double[] { 60, 88, 105, 98, 142, 168, 185, 210, 235, 262, 284, 318 })
            };

            var rows = new List<SeriesRow>();
            foreach (var l in lines)
                for (int i = 0; i < Months.Length; i++)
                    rows.Add(new SeriesRow(Months[i], l.Name, l.Values[i]));

            EndLabelChart.Data = rows;
            EndLabelChart.ShowEndLabel = true;
            EndLabelChart.EndLabelField = string.Empty;

            EndValueChart.Data = rows;
            EndValueChart.ShowEndLabel = true;
            EndValueChart.EndLabelField = "value";
        }

        // ============ 图上标注 ============

        private void BuildAnnotations()
        {
            var start = new DateTime(2014, 1, 1);
            var random = new Random(20140301);
            var rows = new List<DatedSeriesRow>();

            // blockchain：三年爬坡到峰值后回落；nlp：长期低位平走
            double nlp = 6;
            DateTime peak = start;
            double peakValue = double.MinValue;
            for (int i = 0; i < 60; i++)
            {
                var date = start.AddMonths(i);
                double block = i <= 40
                    ? 2 + 90 * Math.Pow(i / 40.0, 2.2)                    // 复利式爬坡
                    : 92 - (i - 40) * 5.8;                                // 见顶回落
                block = Math.Max(1, block + random.NextDouble() * 4 - 2);
                if (block > peakValue) { peakValue = block; peak = date; }

                nlp = 6 + Math.Sin(i / 3.5) * 1.1 + random.NextDouble() * 0.8;

                rows.Add(new DatedSeriesRow(date, "blockchain", Math.Round(block, 1)));
                rows.Add(new DatedSeriesRow(date, "nlp", Math.Round(nlp, 1)));
            }

            AnnotationChart.Data = rows;
            AnnotationChart.Palette = new[] { "#3B82F6", "#4ECBA5" };
            AnnotationChart.YMax = 100;
            AnnotationChart.Annotations = new List<ChartAnnotation>
            {
                new ChartAnnotation
                {
                    X = peak.ToOADate(),
                    Y = peakValue,
                    Text = string.Format(CultureInfo.CurrentCulture, "{0} 受比特币影响, blockchain", peak.ToString("yyyy-MM", CultureInfo.CurrentCulture))
                }
            };
        }

        // ============ 柱状图 ============

        private int _columnRound;

        private void BuildColumns()
        {
            // 1. 基础：字母频率
            var letters = "abcdefghijklmnopqrstuvwxyz".ToCharArray();
            var freq = new double[] { 8.1, 1.5, 2.8, 4.3, 12.7, 2.2, 2.0, 6.1, 7.0, 0.15, 0.77, 4.0, 2.4,
                                      6.7, 7.5, 1.9, 0.095, 6.0, 6.3, 9.1, 2.8, 0.98, 2.4, 0.15, 2.0, 0.074 };
            BasicColumnChart.Data = letters.Select((c, i) => new ColumnXy(c.ToString(), freq[i])).ToList();

            // 2. 分组：各季度两组降雨量
            var quarters = new[] { "一季度", "二季度", "三季度", "四季度" };
            var rainA = new[] { 43.3, 83.5, 128.0, 36.7 };
            var rainB = new[] { 38.1, 90.2, 112.4, 41.8 };
            var groupRows = new List<SeriesRow>();
            for (int i = 0; i < quarters.Length; i++)
            {
                groupRows.Add(new SeriesRow(quarters[i], "2025 年", rainA[i]));
                groupRows.Add(new SeriesRow(quarters[i], "2026 年", rainB[i]));
            }
            GroupColumnChart.Data = groupRows;

            // 3. 堆叠：每月订单构成
            var orderLines = new (string Name, double[] Values)[]
            {
                ("生鲜", new double[] { 120, 132, 141, 158, 172, 168, 180, 195, 210, 205, 220, 238 }),
                ("日用", new double[] { 98, 92, 105, 112, 118, 124, 130, 128, 135, 140, 148, 152 }),
                ("数码", new double[] { 60, 72, 68, 85, 96, 88, 102, 110, 104, 118, 125, 130 })
            };
            var stackRows = new List<SeriesRow>();
            foreach (var line in orderLines)
                for (int i = 0; i < Months.Length; i++)
                    stackRows.Add(new SeriesRow(Months[i], line.Name, line.Values[i]));
            StackColumnChart.Data = stackRows;

            // 4. 百分比堆叠：各国占比
            var years = new[] { "2021", "2022", "2023", "2024", "2025" };
            var countries = new (string Name, double[] Values)[]
            {
                ("中国", new double[] { 42, 45, 47, 49, 51 }),
                ("美国", new double[] { 32, 30, 29, 27, 26 }),
                ("欧洲", new double[] { 26, 25, 24, 24, 23 })
            };
            var percentRows = new List<ColumnYearSeries>();
            foreach (var c in countries)
                for (int i = 0; i < years.Length; i++)
                    percentRows.Add(new ColumnYearSeries(years[i], c.Name, c.Values[i]));
            PercentColumnChart.Data = percentRows;

            // 5. 柱宽上限 / 最小高度
            WidthColumnChart.Data = new List<ColumnXy>
            {
                new("华东", 96), new("华南", 74), new("华北", 58), new("西南", 2)
            };

            // 6. 背景柱
            BgColumnChart.Data = new List<ColumnXy>
            {
                new("< 1h", 42), new("1-2h", 68), new("2-4h", 85), new("4-8h", 54), new("> 8h", 26)
            };

            // 7. 按值着色
            var valueChart = new List<ColumnXy>();
            var sells = new double[] { 12, 26, 34, 48, 62, 74, 88, 96 };
            for (int i = 0; i < sells.Length; i++)
                valueChart.Add(new ColumnXy("第 " + (i + 1) + " 周", sells[i]));
            ValueColorChart.Data = valueChart;
            ValueColorChart.ValueColors = new[]
            {
                "#5B8FF9", "#5AD8A6", "#F6BD16", "#E8684A"
            };

            // 8. 区间柱：开盘到收盘
            var rangeRows = new List<ColumnRange>();
            var opens = new double[] { 62, 58, 65, 70, 66, 72, 68, 75, 80, 76, 82, 88 };
            var closes = new double[] { 70, 55, 72, 66, 74, 68, 78, 72, 88, 74, 90, 84 };
            for (int i = 0; i < 12; i++)
                rangeRows.Add(new ColumnRange(i + 1 + " 月", opens[i], closes[i]));
            RangeColumnChart.Data = rangeRows;

            // 9. 转化率
            ConversionColumnChart.Data = new List<ColumnXy>
            {
                new("访问", 4800), new("加购", 2160), new("下单", 1188), new("支付", 832)
            };

            // 10. 连接带 + 总量
            var ages = new (string Name, double[] Values)[]
            {
                ("0-14 岁", new double[] { 24, 23, 22, 21, 20 }),
                ("15-64 岁", new double[] { 62, 63, 64, 64, 65 }),
                ("65+", new double[] { 14, 14, 14, 15, 15 })
            };
            var bandRows = new List<ColumnYearSeries>();
            foreach (var a in ages)
                for (int i = 0; i < years.Length; i++)
                    bandRows.Add(new ColumnYearSeries(years[i], a.Name, a.Values[i]));
            BandColumnChart.Data = bandRows;

            // 11. 区间标注
            var monthSell = new double[] { 320, 412, 468, 552, 605, 678, 742, 838, 905, 968, 1012, 1105 };
            AnnotatedColumnChart.Data = Months.Select((m, i) => new ColumnXy(m, monthSell[i])).ToList();
            AnnotatedColumnChart.BandAnnotations = new List<ColumnBandAnnotation>
            {
                new() { From = 4, To = 6, Text = "618 大促" },
                new() { From = 10, To = 11, Text = "双 11" }
            };

            // 12/13. 滑块与滚动：城市销售额
            var cities = new[]
            {
                "北京", "上海", "广州", "深圳", "杭州", "成都", "武汉", "南京", "西安", "重庆",
                "苏州", "天津", "长沙", "郑州", "青岛", "宁波", "东莞", "无锡", "合肥", "佛山",
                "福州", "厦门", "济南", "大连", "昆明", "沈阳", "南昌", "贵阳"
            };
            var cityRows = new List<ColumnXy>();
            var cr = new Random(20261215);
            foreach (var c in cities)
                cityRows.Add(new ColumnXy(c, Math.Round(200 + cr.NextDouble() * 820, 0)));
            SliderColumnChart.Data = cityRows;
            ScrollColumnChart.Data = cityRows;

            // 14. 点击取值 / 实时更新
            BuildColumnClickData();

            // 15. 立体柱（数据与官网示例一致）
            ThreeDColumnChart.Data = new List<ColumnXy>
            {
                new("1-3秒", 0.158), new("4-10秒", 0.125), new("11-30秒", 0.243), new("31-60秒", 0.190),
                new("1-3分", 0.220), new("3-10分", 0.053), new("10-30分", 0.020), new("30+分", 0.022)
            };

            // 16. 图片图例：系列名 → 图
            var brands = new (string Name, Color Color, double[] Values)[]
            {
                ("品牌 A", Color.FromRgb(0x5B, 0x8F, 0xF9), new double[] { 320, 412, 468, 552, 605, 678, 742, 838, 905, 968, 1012, 1105 }),
                ("品牌 B", Color.FromRgb(0x5A, 0xD8, 0xA6), new double[] { 180, 205, 268, 296, 318, 355, 372, 402, 428, 455, 470, 498 }),
                ("品牌 C", Color.FromRgb(0xF6, 0xBD, 0x16), new double[] { 60, 88, 105, 98, 142, 168, 185, 210, 235, 262, 284, 318 })
            };
            var brandRows = new List<SeriesRow>();
            foreach (var b in brands)
                for (int i = 0; i < Months.Length; i++)
                    brandRows.Add(new SeriesRow(Months[i], b.Name, b.Values[i]));
            ImageLegendChart.Data = brandRows;
            var legendImages = new System.Collections.Hashtable();
            foreach (var b in brands) legendImages[b.Name] = MakeBadge(b.Color, b.Name[^1].ToString());
            ImageLegendChart.SeriesImages = legendImages;

            // 17. 图标轴标签：前三名带奖牌
            var channels = new (string Name, double Value)[]
            {
                ("应用商店", 96), ("搜索引擎", 88), ("社交媒体", 74), ("邮件", 52), ("线下", 38), ("其他", 21)
            };
            IconAxisColumnChart.Data = channels.Select(c => new ColumnXy(c.Name, c.Value)).ToList();
            var medals = new System.Collections.Hashtable
            {
                ["应用商店"] = MakeBadge(Color.FromRgb(0xF6, 0xBD, 0x16), "1"),
                ["搜索引擎"] = MakeBadge(Color.FromRgb(0x9C, 0xA3, 0xAD), "2"),
                ["社交媒体"] = MakeBadge(Color.FromRgb(0xC0, 0x7A, 0x3E), "3")
            };
            IconAxisColumnChart.AxisIcons = medals;

            BuildBars();
        }

        /// <summary>条形图 Bar：数据与官网 bar 页示例一致。</summary>
        private void BuildBars()
        {
            // 1. 字母频率
            var letters = new (string L, double F)[]
            {
                ("E", 0.127), ("T", 0.091), ("A", 0.082), ("O", 0.075), ("I", 0.070), ("N", 0.067),
                ("S", 0.063), ("H", 0.061), ("R", 0.060), ("D", 0.043), ("L", 0.040), ("C", 0.028),
                ("U", 0.028), ("M", 0.024), ("W", 0.024), ("F", 0.022), ("G", 0.020), ("Y", 0.020),
                ("P", 0.019), ("B", 0.015)
            };
            BasicBarChart.Data = letters.Select(l => new ColumnXy(l.L, l.F)).ToList();

            // 2. 带背景
            BgBarChart.Data = new List<BarLabelValue>
            {
                new("蓝领", 110), new("白领", 220), new("制造业蓝领", 330), new("退休人员", 440)
            };

            // 3. 分组
            var days = new (string Day, double A, double B)[]
            {
                ("Mon.", 2800, 2260), ("Tues.", 1800, 1300), ("Wed.", 950, 900),
                ("Thur.", 500, 390), ("Fri.", 170, 100)
            };
            var groupRows = new List<SeriesRow>();
            foreach (var d in days)
            {
                groupRows.Add(new SeriesRow(d.Day, "series1", d.A));
                groupRows.Add(new SeriesRow(d.Day, "series2", d.B));
            }
            GroupBarChart.Data = groupRows;

            // 4. 转化率
            ConversionBarChart.Data = new List<BarPv>
            {
                new("浏览网站", 50000), new("放入购物车", 35000), new("生成订单", 25000),
                new("支付订单", 15000), new("完成交易", 8500)
            };

            // 5. 倒影
            MirrorBarChart.Data = new List<BarSales>
            {
                new("家具家电", 38), new("粮油副食", 52), new("生鲜水果", 61), new("美容洗护", 145),
                new("母婴用品", 48), new("进口食品", 38), new("食品饮料", 38), new("家庭清洁", 38)
            };

            // 6. 任务时间区间
            RangeBarChart.Data = new List<BarTask>
            {
                new("event planning", 1, 4), new("layout logistics", 3, 13), new("select vendors", 5, 8),
                new("hire venue", 9, 13), new("hire caterer", 10, 14), new("hire event decorators", 12, 17),
                new("rehearsal", 14, 16), new("event celebration", 17, 18)
            };

            // 7. 空心
            HollowBarChart.Data = new List<BarYearValue>
            {
                new("1951 年", 38), new("1952 年", 52), new("1956 年", 61), new("1957 年", 145), new("1958 年", 48)
            };

            // 8/9. 堆叠 / 百分比堆叠：各州 × 年龄段人口（万人）
            var states = new (string Name, double Base)[]
            {
                ("California", 3725), ("Texas", 2515), ("New York", 1938), ("Florida", 1880), ("Illinois", 1283),
                ("Pennsylvania", 1270), ("Ohio", 1154), ("Michigan", 988), ("Georgia", 968), ("North Carolina", 954)
            };
            var ages = new[] { "<10", "10-19", "20-29", "30-39", "40-49", "50-59", "60-69", "70-79", "≥80" };
            var weights = new[] { 0.12, 0.13, 0.14, 0.13, 0.12, 0.12, 0.10, 0.08, 0.06 };
            var rnd = new Random(7);
            var pop = new List<StateAge>();
            foreach (var s in states)
                for (int i = 0; i < ages.Length; i++)
                    pop.Add(new StateAge(s.Name, ages[i], Math.Round(s.Base * weights[i] * (0.9 + rnd.NextDouble() * 0.2))));
            StackBarChart.Data = pop;
            PercentBarChart.Data = pop;

            BuildRemainingCharts();
        }

        /// <summary>工作列表剩余图表：Area / Pie / Scatter / Funnel / Heatmap / Histogram / Liquid / Gauge / Radar / RadialBar / Waterfall / Bullet / BidirectionalBar / DualAxes / Tiny / 层次图 / 词云 / Venn / Box / Violin / Stock。</summary>
        private void BuildRemainingCharts()
        {
            var rnd = new Random(7);

            // Area：收盘价 + 百分比堆叠 + 区间 + 流图
            var close = new List<AreaRow>();
            var sources = new List<AreaRow>();
            var temps = new List<AreaRangeRow>();
            var stream = new List<AreaRow>();
            var start = new DateTime(2026, 11, 1);
            double c = 120;
            for (int i = 0; i < 30; i++)
            {
                var d = start.AddDays(i);
                c = Math.Max(60, c + (rnd.NextDouble() - 0.48) * 8);
                close.Add(new AreaRow(d, "收盘价", Math.Round(c, 2)));
                double a = 30 + rnd.NextDouble() * 40, b = 20 + rnd.NextDouble() * 30, e = 10 + rnd.NextDouble() * 20;
                sources.Add(new AreaRow(d, "直接访问", a)); sources.Add(new AreaRow(d, "搜索引擎", b)); sources.Add(new AreaRow(d, "社交平台", e));
                temps.Add(new AreaRangeRow(d, 12 + rnd.NextDouble() * 4, 24 + rnd.NextDouble() * 5));
            }
            AreaCloseChart.Data = close;
            HandSketchChart.Data = close;
            AreaPercentChart.Data = sources;
            AreaRangeChart.Data = temps;
            string[] industries = { "餐饮", "零售", "旅游", "教育" };
            for (int i = 0; i < 12; i++)
                for (int k = 0; k < industries.Length; k++)
                    stream.Add(new AreaRow(start.AddDays(i * 7), industries[k], Math.Round(20 + rnd.NextDouble() * 80)));
            AreaStreamChart.Data = stream;

            // Area：阶梯 / 缺口 / 堆叠 / 分层
            AreaStepChart.Data = close;
            var gap = new List<AreaRow>();
            for (int i = 0; i < 30; i++)
            {
                var d = start.AddDays(i);
                bool missing = i % 7 == 5 || i % 7 == 6;
                gap.Add(new AreaRow(d, "访问量", missing ? double.NaN : Math.Round(80 + 40 * Math.Sin(i / 4.0) + rnd.NextDouble() * 10, 2)));
            }
            AreaGapChart.Data = gap;
            AreaStackChart.Data = sources;
            AreaLayerChart.Data = sources;

            // Pie
            var pie = new List<PieRow>
            {
                new("分类一", 27), new("分类二", 25), new("分类三", 18), new("分类四", 15), new("分类五", 10), new("其他", 5)
            };
            PieInsideChart.Data = pie; PieSpiderChart.Data = pie; PieDonutChart.Data = pie; PieRoseChart.Data = pie; PieQuarterChart.Data = pie;
            PieTemplateChart.Data = pie; PieTextureChart.Data = pie; PieTooltipChart.Data = pie;
            PieLinkLeft.Data = pie; PieLinkRight.Data = pie;

            // Scatter
            var hw = new List<ScatterHwRow>();
            for (int i = 0; i < 80; i++)
            {
                bool male = i % 2 == 0;
                double h = male ? 165 + rnd.NextDouble() * 20 : 152 + rnd.NextDouble() * 18;
                double w = (h - 100) * 0.85 + (rnd.NextDouble() - 0.5) * 14;
                hw.Add(new ScatterHwRow(Math.Round(h, 1), Math.Round(w, 1), male ? "男" : "女"));
            }
            ScatterHeightChart.Data = hw;
            var bubbles = new List<BubbleRow>();
            string[] continents = { "亚洲", "欧洲", "美洲", "非洲" };
            string[] shapes = { "Circle", "Square", "Diamond", "Triangle" };
            for (int i = 0; i < 40; i++)
            {
                int k = rnd.Next(4);
                bubbles.Add(new BubbleRow(Math.Round(1000 + rnd.NextDouble() * 40000), Math.Round(50 + rnd.NextDouble() * 35, 1), continents[k], Math.Round(10 + rnd.NextDouble() * 1400), shapes[k]));
            }
            ScatterBubbleChart.Data = bubbles;
            var scores = new List<ScoreRow>();
            for (int i = 0; i < 90; i++)
            {
                double s = Math.Round(40 + rnd.NextDouble() * 60);
                scores.Add(new ScoreRow(s, s >= 80 ? "优秀" : s >= 60 ? "及格" : "不及格"));
            }
            ScatterJitterChart.Data = scores;

            // Funnel
            var resume = new List<FunnelRow>
            {
                new("浏览简历", 253, "站点1"), new("打开简历", 151, "站点1"), new("感兴趣", 113, "站点1"), new("投递", 87, "站点1"), new("通过", 59, "站点1"),
                new("浏览简历", 200, "站点2"), new("打开简历", 120, "站点2"), new("感兴趣", 90, "站点2"), new("投递", 60, "站点2"), new("通过", 40, "站点2")
            };
            ResumeFunnel.Data = resume.Where(r => r.site == "站点1").ToList();
            MirrorFunnel.Data = resume;
            FunnelBasicChart.Data = resume.Where(r => r.site == "站点1").ToList();
            FunnelHorizontalChart.Data = resume.Where(r => r.site == "站点2").ToList();

            // Heatmap：一周 24 小时
            string[] weekdays = { "周一", "周二", "周三", "周四", "周五", "周六", "周日" };
            var heat = new List<HeatRow>();
            for (int d = 0; d < 7; d++)
                for (int h = 0; h < 24; h++)
                {
                    double baseV = h < 7 ? 0.05 : h < 9 ? 0.4 : h < 12 ? 0.9 : h < 14 ? 0.5 : h < 18 ? 0.95 : h < 22 ? 0.7 : 0.2;
                    if (d >= 5 && h >= 10 && h <= 18) baseV += 0.3;
                    heat.Add(new HeatRow(weekdays[d], h.ToString(), Math.Round(Math.Min(1, baseV + rnd.NextDouble() * 0.2), 2)));
                }
            HourHeatmap.Data = heat; CircleHeatmap.Data = heat;

            // Histogram
            var heights = new List<HeightRow>();
            for (int i = 0; i < 200; i++)
            {
                bool male = i % 2 == 0;
                double g = (rnd.NextDouble() + rnd.NextDouble() + rnd.NextDouble() - 1.5) / 1.5;
                heights.Add(new HeightRow(Math.Round((male ? 175 : 162) + g * 8, 1), male ? "男" : "女"));
            }
            HeightHistogram.Data = heights; GenderHistogram.Data = heights;

            // Gauge 分段色（绿 → 黄 → 红）
            SegmentGauge.SegmentBrushes = new List<Brush>
            {
                new SolidColorBrush(Color.FromRgb(0x52, 0xC4, 0x1A)),
                new SolidColorBrush(Color.FromRgb(0xFA, 0xAD, 0x14)),
                new SolidColorBrush(Color.FromRgb(0xFF, 0x4D, 0x4F))
            };

            // RadialBar
            var radial = new List<RadialRow>
            {
                new("购物", 0.32), new("餐饮", 0.25), new("出行", 0.18), new("娱乐", 0.15), new("其他", 0.10)
            };
            TrackRadial.Data = radial; ValueRadial.Data = radial;
            RoundRadial.Data = radial; FixedWidthRadial.Data = radial; MotionRadial.Data = radial;
            var stackRadial = new List<RadialRow>();
            string[] ages = { "青年", "中年", "老年" };
            foreach (var r in radial)
            {
                stackRadial.Add(new RadialRow(r.label, r.value * 0.5, ages[0]));
                stackRadial.Add(new RadialRow(r.label, r.value * 0.3, ages[1]));
                stackRadial.Add(new RadialRow(r.label, r.value * 0.2, ages[2]));
            }
            StackRadial.Data = stackRadial;

            // Waterfall
            var budgetFlow = new List<MonthChange>
            {
                new("收入", 4200, false), new("房租", -1800, false), new("餐饮", -960, false),
                new("交通", -320, false), new("娱乐", -540, false), new("其他", -180, false), new("结余", 0, true)
            };
            BudgetWaterfall.Data = budgetFlow;
            WaterfallReverseChart.Data = budgetFlow;

            // Bullet
            var bullets = new List<BulletRow>
            {
                new("满意度", 83, 90), new("推荐度", 72, 85), new("复购率", 64, 70), new("响应速度", 91, 80)
            };
            HBullet.Data = bullets; VBullet.Data = bullets;

            // Bidirectional
            var land = new List<LandRow>
            {
                new("美国", 157.7, 75), new("巴西", 58.6, 50.2), new("阿根廷", 39.2, 24.5),
                new("印度", 156.1, 11.6), new("中国", 118.9, 5.3), new("加拿大", 38.6, 12.5)
            };
            LandBiBar.Data = land;
            LandBiBarVertical.Data = land;

            // DualAxes
            var dual = new List<DualRow>();
            for (int i = 0; i < 14; i++)
            {
                double pv = 2000 + rnd.NextDouble() * 4000;
                dual.Add(new DualRow(start.AddDays(i).ToString("MM-dd"), Math.Round(pv), Math.Round(pv * (0.35 + rnd.NextDouble() * 0.2)), Math.Round(2 + rnd.NextDouble() * 6, 1)));
            }
            PvUvDual.Data = dual;

            // Tiny
            TinyArea.Data = Enumerable.Range(0, 24).Select(i => 40 + Math.Sin(i / 3.0) * 20 + rnd.NextDouble() * 10).ToList();
            TinyLine.Data = Enumerable.Range(0, 24).Select(i => 50 + Math.Cos(i / 4.0) * 15 + rnd.NextDouble() * 10).ToList();
            TinyColumn.Data = Enumerable.Range(0, 12).Select(i => 20 + rnd.NextDouble() * 80).ToList();

            // 层次：预算
            var budget = new List<HRow>();
            var groups = new (string Name, double[] Parts)[]
            {
                ("住房", new[] { 2200.0, 1200.0 }), ("餐饮", new[] { 1500.0, 900.0, 600.0 }), ("交通", new[] { 500.0, 300.0 }),
                ("娱乐", new[] { 400.0, 300.0, 200.0 }), ("教育", new[] { 800.0, 400.0 })
            };
            var subNames = new[] { "A", "B", "C" };
            foreach (var g in groups)
                for (int i = 0; i < g.Parts.Length; i++)
                    budget.Add(new HRow(g.Name + subNames[i], g.Parts[i], g.Name));
            budget.Add(new HRow("其他", 600, ""));
            BudgetTreemap.Data = budget; BudgetSunburst.Data = budget; BudgetPacking.Data = budget;

            // Sankey
            var links = new List<LinkRow>
            {
                new("煤炭", "电力", 120), new("煤炭", "工业", 80), new("天然气", "电力", 60), new("天然气", "供暖", 40),
                new("水电", "电力", 50), new("风电", "电力", 30), new("电力", "居民", 90), new("电力", "商业", 70), new("电力", "工业", 60),
                new("工业", "制造", 90), new("工业", "建筑", 50), new("供暖", "居民", 40)
            };
            EnergySankey.Data = links;
            SankeyPlainChart.Data = links;
            SankeySortedChart.Data = links;

            // WordCloud
            var wordRows = new List<WordRow>
            {
                new("数据可视化", 100), new("WPF", 92), new("图表", 85), new("组件库", 80), new("交互", 70), new("动画", 66),
                new("折线图", 60), new("柱状图", 58), new("饼图", 55), new("散点图", 50), new("热力图", 48), new("桑基图", 44),
                new("雷达图", 42), new("仪表盘", 40), new("词云", 38), new("漏斗图", 36), new("矩形树图", 34), new("旭日图", 32),
                new("瀑布图", 30), new("子弹图", 28), new("迷你图", 26), new("K线", 24), new("箱线图", 22), new("小提琴图", 20)
            };
            TopicWordCloud.Data = wordRows;
            WordMaskCircle.Data = wordRows; WordMaskHeart.Data = wordRows;
            WordMaskStar.Data = wordRows; WordMaskDiamond.Data = wordRows;

            // Venn
            HobbyVenn.Sets = new List<AntVennSet>
            {
                new() { Name = "运动", Value = 45 }, new() { Name = "音乐", Value = 40 }, new() { Name = "阅读", Value = 35 }
            };

            // Box / Violin
            var samples = new List<GroupVal>();
            foreach (var g in new[] { "A 组", "B 组", "C 组" })
            {
                double mean = g == "A 组" ? 60 : g == "B 组" ? 75 : 68;
                for (int i = 0; i < 60; i++)
                    samples.Add(new GroupVal(g, Math.Round(mean + (rnd.NextDouble() + rnd.NextDouble() - 1) * 20, 1)));
            }
            samples.Add(new GroupVal("A 组", 18)); samples.Add(new GroupVal("B 组", 110));
            GroupBox.Data = samples; GroupViolin.Data = samples;
            BoxWithPoints.Data = samples; BoxPointsOnly.Data = samples;

            // DualAxes：10 组组合演示
            var multi = new List<MultiRow>();
            for (int i = 0; i < 12; i++)
            {
                double a = 180 + rnd.Next(0, 160), b = 120 + rnd.Next(0, 120), c3 = 80 + rnd.Next(0, 90);
                multi.Add(new MultiRow(
                    (i + 1) + "月",
                    a, b, c3,
                    Math.Min(a, b) * 0.55,
                    Math.Max(a, b) * 1.25,
                    Math.Round(4 + rnd.NextDouble() * 9, 1),
                    Math.Round(2 + rnd.NextDouble() * 6, 1),
                    Math.Round(1 + rnd.NextDouble() * 3, 1)));
            }
            DualThreeColTwoLine.Data = multi;
            DualPercentTwoLine.Data = multi;
            DualRangeTwoLine.Data = multi;
            DualGroupRange.Data = multi;
            DualLabelRange.Data = multi;
            DualSimple.Data = multi;
            DualStackRangeLines.Data = multi;
            DualTripleLine.Data = multi;
            DualLinesOnly.Data = multi;
            DualPercentSingle.Data = multi;

            // Column：实时更新
            var live = new List<LiveRow>();
            for (int i = 0; i < 8; i++) live.Add(new LiveRow("t" + (i + 1), Math.Round(40 + rnd.NextDouble() * 40, 1)));
            ColumnLiveChart.Data = live;
            // Box：预计算五数 / 单变量
            var stats = new List<BoxStatRow>
            {
                new("A 组", 18, 55.5, 62, 71, 96),
                new("B 组", 42, 63, 74.5, 84, 110),
                new("C 组", 47, 58, 64.5, 72, 88)
            };
            BoxPrecomputed.Data = stats; BoxPrecomputedTip.Data = stats;
            var single = new List<GroupVal>();
            foreach (var s in samples) single.Add(new GroupVal("样本", s.value));
            BoxSingle.Data = single; BoxAutoTip.Data = samples;

            // 股票：基础蜡烛 / 涨跌配色（K 线数据在下方构造后再回填）

            // DualAxes：三轴气象
            var triple = new List<TripleRow>();
            for (int i = 0; i < 12; i++)
                triple.Add(new TripleRow((i + 1) + "月", Math.Round(6 + rnd.NextDouble() * 26, 1),
                    Math.Round(12 + rnd.NextDouble() * 18, 1), Math.Round(1.5 + rnd.NextDouble() * 6, 1)));
            DualTripleAxis.Data = triple;

            PolarBox.Data = samples; PolarViolin.Data = samples;

            // Venn 悬停
            InteractiveVenn.Sets = new List<AntVennSet>
            {
                new() { Name = "运动", Value = 45 }, new() { Name = "音乐", Value = 40 }, new() { Name = "阅读", Value = 35 }
            };

            // 散点：对数气泡 + 堆叠
            ScatterLogChart.Data = bubbles;
            var stackDots = new List<StackDot>();
            for (int i = 1; i <= 6; i++)
                foreach (var (ds, baseV) in new[] { ("A", 20d), ("B", 14d), ("C", 9d) })
                    stackDots.Add(new StackDot(i, Math.Round(baseV + rnd.NextDouble() * 10, 1), ds));
            ScatterStackChart.Data = stackDots;

            // 子弹图按行配色
            PaletteBullet.Data = bullets;

            // 热力图形状
            var shapeHeat = heat.Where(h => int.TryParse(h.hour, out var hh) && hh <= 9).ToList();
            HeatTriangle.Data = shapeHeat; HeatDiamond.Data = shapeHeat; HeatHexagon.Data = shapeHeat;

            // 玉珏同环分组
            GroupedRadial.Data = stackRadial;

            // 层次图下钻：补一层真正的父节点，下钻才有意义
            var drillData = new List<HRow>
            {
                new("住宿", 3400, ""), new("餐饮", 3000, ""), new("交通", 800, ""), new("娱乐", 900, ""), new("教育", 1200, "")
            };
            drillData.AddRange(budget.Where(r => r.name.StartsWith("住房")).Select(r => new HRow(r.name.Replace("住房", "住宿"), r.value, "住宿")));
            drillData.AddRange(budget.Where(r => r.name.StartsWith("餐饮")).Select(r => new HRow(r.name, r.value, "餐饮")));
            drillData.AddRange(budget.Where(r => r.name.StartsWith("交通")).Select(r => new HRow(r.name, r.value, "交通")));
            drillData.AddRange(budget.Where(r => r.name.StartsWith("娱乐")).Select(r => new HRow(r.name, r.value, "娱乐")));
            drillData.AddRange(budget.Where(r => r.name.StartsWith("教育")).Select(r => new HRow(r.name, r.value, "教育")));
            DrillTreemap.Data = drillData; DrillSunburst.Data = drillData;

            // 分组玫瑰


            // 旭日图多级下钻：三层数据
            var deep = new List<HRow>
            {
                new("住宿", 0, ""), new("餐饮", 0, ""), new("交通", 0, ""),
                new("住宿-房租", 1800, "住宿"), new("住宿-水电", 600, "住宿"), new("住宿-物业", 400, "住宿"),
                new("住宿-房租-主卧", 1100, "住宿-房租"), new("住宿-房租-次卧", 700, "住宿-房租"),
                new("餐饮-食材", 900, "餐饮"), new("餐饮-外卖", 500, "餐饮"),
                new("交通-油费", 400, "交通"), new("交通-停车", 200, "交通")
            };
            MultiSunburstRoot.Data = deep; MultiSunburstDrill.Data = deep;

            // 帕累托 + 两柱两线
            var paretoRows = new List<DualRow>
            {
                new("搜索", 420, 180, 3.2), new("直达", 310, 140, 4.1), new("社交", 240, 96, 5.6), new("邮件", 120, 60, 7.2),
                new("联盟", 90, 40, 8.4), new("线下", 60, 26, 9.1), new("其他", 30, 12, 6.3)
            };
            ParetoChart.Data = paretoRows;
            var quadRows = new List<QuadRow>();
            for (int i = 0; i < 8; i++)
            {
                double a = 200 + rnd.NextDouble() * 300, b = 120 + rnd.NextDouble() * 180;
                quadRows.Add(new QuadRow($"W{i + 1}", Math.Round(a), Math.Round(b), Math.Round(20 + rnd.NextDouble() * 20, 1), Math.Round(4 + rnd.NextDouble() * 6, 1)));
            }
            DualFourSeriesChart.Data = quadRows;

            // 双轴百分比 / 区间柱
            var dualPercent = new List<DualRow>();
            for (int i = 0; i < 8; i++)
            {
                double a = 30 + rnd.NextDouble() * 40, b = 20 + rnd.NextDouble() * 30;
                dualPercent.Add(new DualRow($"Q{i + 1}", Math.Round(a), Math.Round(b), Math.Round(40 + rnd.NextDouble() * 20, 1)));
            }
            DualPercentChart.Data = dualPercent;
            var dualRange = new List<DualRangeRow>();
            for (int i = 0; i < 8; i++)
            {
                double lo = 20 + rnd.NextDouble() * 20, hi = lo + 8 + rnd.NextDouble() * 18;
                dualRange.Add(new DualRangeRow($"M{i + 1}", Math.Round(lo), Math.Round(hi), Math.Round(30 + rnd.NextDouble() * 30, 1)));
            }
            DualRangeChart.Data = dualRange;

            // 柱状图自定义提示
            var tooltipColumns = new List<SeriesRow>();
            string[] ttMonths = { "一月", "二月", "三月", "四月", "五月", "六月" };
            string[] ttSeries = { "线上", "门店", "分销" };
            foreach (var m in ttMonths)
                foreach (var s in ttSeries)
                    tooltipColumns.Add(new SeriesRow(m, s, Math.Round(40 + rnd.NextDouble() * 60)));
            TooltipTemplateChart.Data = tooltipColumns;

            // 风向与风速（等角玫瑰）
            var wind = new List<WindRow>
            {
                new("北", 4.2), new("北东北", 3.1), new("东北", 5.6), new("东东北", 6.4),
                new("东", 7.8), new("东东南", 6.9), new("东南", 8.6), new("南东南", 7.2),
                new("南", 9.4), new("南西南", 8.1), new("西南", 6.5), new("西西南", 4.8),
                new("西", 3.9), new("西西北", 3.2), new("西北", 4.4), new("北西北", 2.8)
            };
            RoseWindChart.Data = wind;

            // 散点按值着色
            var valueScatter = new List<ScatterValueRow>();
            for (int i = 0; i < 40; i++)
            {
                double hgt = 150 + rnd.NextDouble() * 45;
                double wgt = (hgt - 105) * 0.85 + (rnd.NextDouble() - 0.5) * 14;
                double sc = Math.Round(Math.Clamp((wgt / hgt - 0.28) * 900 + rnd.NextDouble() * 12, 5, 100), 1);
                valueScatter.Add(new ScatterValueRow($"样本{i + 1}", Math.Round(hgt, 1), Math.Round(wgt, 1), sc));
            }
            ScatterColorChart.Data = valueScatter;
            ScatterColorBubble.Data = valueScatter;

            // 子弹图：自定义样式 + 按行配色
            BulletStyleChart.Data = bullets;
            BulletGroupedChart.Data = bullets;
            BulletGroupedChart.Palette = new object[] { "#5B8FF9", "#5AD8A6", "#F6BD16", "#E8684A" };

            // 两集合韦恩图
            TwoSetVenn.Sets = new List<AntVennSet>
            {
                new() { Name = "会游泳", Value = 42 }, new() { Name = "会骑车", Value = 34 }
            };

            // 双轴：堆叠柱 + 折线、带标签柱、平滑折线
            DualStackLines.Data = dual;
            DualLabelColumn.Data = dual;
            DualSmoothLines.Data = dual;
            // 关系图：树形数据 + 有向边
            var tree = new List<RelNode>
            {
                new("产品规划", "", 0),
                new("需求分析", "产品规划", 0), new("竞品调研", "需求分析", 0), new("用户访谈", "需求分析", 0),
                new("交互设计", "产品规划", 0), new("原型", "交互设计", 0), new("视觉稿", "交互设计", 0),
                new("研发实现", "产品规划", 0), new("前端", "研发实现", 0), new("后端", "研发实现", 0),
                new("上线运营", "产品规划", 0), new("灰度", "上线运营", 0), new("全量", "上线运营", 0)
            };
            MindMapChart.Data = tree;
            IndentedTreeChart.Data = tree;
            DendrogramChart.Data = tree;
            OrgChart.Data = new List<RelNode>
            {
                new("CEO", "", 0),
                new("产品", "CEO", 0), new("设计", "CEO", 0), new("技术", "CEO", 0), new("市场", "CEO", 0),
                new("产品一组", "产品", 0), new("产品二组", "产品", 0),
                new("交互组", "设计", 0), new("视觉组", "设计", 0),
                new("前端组", "技术", 0), new("后端组", "技术", 0), new("测试组", "技术", 0),
                new("品牌", "市场", 0), new("增长", "市场", 0)
            };
            FishboneChart.Data = new List<RelNode>
            {
                new("上线延期", "", 0),
                new("需求变更", "上线延期", 0), new("范围扩大", "需求变更", 0), new("验收标准调整", "需求变更", 0),
                new("设计返工", "上线延期", 0), new("规范缺失", "设计返工", 0), new("评审滞后", "设计返工", 0),
                new("联调阻塞", "上线延期", 0), new("接口未就绪", "联调阻塞", 0), new("环境不稳", "联调阻塞", 0),
                new("测试覆盖不足", "上线延期", 0), new("用例缺漏", "测试覆盖不足", 0), new("回归太长", "测试覆盖不足", 0),
                new("资源冲突", "上线延期", 0), new("人力抽调", "资源冲突", 0), new("排期过紧", "资源冲突", 0)
            };
            var flow = new List<RelEdge>
            {
                new("需求", "设计", 1), new("设计", "研发", 1), new("研发", "测试", 1), new("测试", "上线", 1),
                new("测试", "修复", 1), new("修复", "测试", 1), new("研发", "文档", 1), new("文档", "上线", 1)
            };
            FlowChart.Data = flow;
            FlowDirectionChart.Data = new List<RelEdge>
            {
                new("首页", "搜索", 320), new("首页", "推荐", 480), new("首页", "活动", 160),
                new("搜索", "详情", 260), new("推荐", "详情", 390), new("活动", "详情", 120),
                new("详情", "下单", 300), new("详情", "收藏", 180), new("下单", "支付", 240)
            };
            NetworkChart.Data = new List<RelEdge>
            {
                new("小明", "小红", 3), new("小明", "阿强", 2), new("小明", "小美", 1), new("小红", "阿强", 5),
                new("小红", "小刚", 2), new("阿强", "小美", 4), new("阿强", "小刚", 1), new("小美", "小丽", 3),
                new("小刚", "小丽", 2), new("小丽", "小明", 1), new("小刚", "小明", 1)
            };

            // Map：点地图（中国城市 / 全球节点 / 单色）
            ChinaDotMap.Data = new List<MapPoint>
            {
                new("北京", 116.41, 39.90, 980), new("上海", 121.47, 31.23, 1120), new("广州", 113.26, 23.13, 860),
                new("深圳", 114.06, 22.55, 940), new("成都", 104.07, 30.57, 720), new("重庆", 106.55, 29.56, 610),
                new("杭州", 120.15, 30.28, 780), new("武汉", 114.30, 30.59, 590), new("西安", 108.94, 34.34, 480),
                new("南京", 118.80, 32.06, 520), new("沈阳", 123.43, 41.80, 310), new("哈尔滨", 126.53, 45.80, 230),
                new("乌鲁木齐", 87.62, 43.79, 150), new("拉萨", 91.11, 29.66, 60), new("昆明", 102.83, 24.88, 330),
                new("兰州", 103.83, 36.06, 190), new("西宁", 101.78, 36.62, 120), new("海口", 110.35, 20.02, 210),
                new("台北", 121.51, 25.05, 260), new("青岛", 120.38, 36.07, 400), new("郑州", 113.62, 34.75, 450),
                new("长沙", 112.94, 28.23, 430), new("福州", 119.30, 26.08, 300), new("南宁", 108.37, 22.82, 240)
            };
            var world = new List<MapPoint>
            {
                new("新加坡", 103.82, 1.35, 420), new("东京", 139.69, 35.69, 610), new("首尔", 126.98, 37.57, 390),
                new("悉尼", 151.21, -33.87, 280), new("孟买", 72.88, 19.08, 310), new("迪拜", 55.27, 25.20, 260),
                new("法兰克福", 8.68, 50.11, 340), new("伦敦", -0.13, 51.51, 470), new("巴黎", 2.35, 48.86, 380),
                new("纽约", -74.01, 40.71, 590), new("洛杉矶", -118.24, 34.05, 430), new("圣保罗", -46.63, -23.55, 210),
                new("约翰内斯堡", 28.05, -26.20, 140), new("莫斯科", 37.62, 55.75, 300)
            };
            WorldDotMap.Data = world;
            PlainDotMap.Data = world;
            // Map：面量地图（GeoJSON 多边形 + 数值色阶）
            var regions = new List<RegionValue>
            {
                new("华北", 1860), new("东北", 720), new("华东", 3120), new("华中", 1480),
                new("华南", 2560), new("西南", 1340), new("西北", 610)
            };
            ChoroplethRevenue.GeoJson = DemoGeoJson;
            ChoroplethRevenue.Data = regions;
            ChoroplethCustom.GeoJson = DemoGeoJson;
            ChoroplethCustom.Data = regions;
            // 场景案例：复合视图（面积 + 柱 + 折线）
            var combo = new List<ComboRow>();
            double[] onlineBase = { 320, 280, 360, 420, 470, 520, 480, 450, 510, 560, 600, 640 };
            double[] offlineBase = { 220, 240, 200, 260, 300, 280, 310, 290, 330, 320, 360, 380 };
            double[] growthBase = { 4.2, 6.8, 3.5, 9.1, 12.4, 8.6, 5.2, 2.8, 10.3, 13.6, 11.2, 7.4 };
            double[] trafficBase = { 280, 300, 340, 390, 430, 460, 415, 380, 450, 500, 540, 580 };
            for (int i = 0; i < 12; i++)
            {
                combo.Add(new ComboRow(
                    (i + 1) + "月",
                    onlineBase[i] + rnd.Next(-25, 26),
                    offlineBase[i] + rnd.Next(-20, 21),
                    Math.Round(growthBase[i] + rnd.NextDouble() * 1.6 - 0.8, 1),
                    trafficBase[i] + rnd.Next(-30, 31)));
            }
            ComboMain.Data = combo;
            ComboStack.Data = combo;
            ComboMark.Data = combo;
            // Area：行业面积 + 点击取值
            AreaIndustryChart.Data = stream;
            AreaClickChart.Data = close;

            // Rose：普通 / 环形 / 堆叠
            RosePlainChart.Data = pie;
            RoseRingChart.Data = pie;
            var roseStack = new List<RoseRow>();
            string[] roseSeries = { "青少年", "青年", "中年", "老年" };
            double[] roseWeights = { 0.18, 0.32, 0.34, 0.16 };
            foreach (var r in pie)
                for (int i = 0; i < roseSeries.Length; i++)
                    roseStack.Add(new RoseRow(r.type, roseSeries[i], Math.Round(r.value * roseWeights[i] * (0.9 + rnd.NextDouble() * 0.2), 1)));
            RoseStackChart.Data = roseStack;
            RoseGroupedChart.Data = roseStack;

            // Column：堆叠人口 + 并排留白
            string[] states = { "California", "Texas", "New York", "Florida", "Illinois", "Pennsylvania", "Ohio", "Michigan", "Georgia", "North Carolina" };
            double[] stateBase = { 3725, 2515, 1938, 1880, 1283, 1270, 1154, 988, 968, 954 };
            string[] ageBands = { "<10", "10-19", "20-29", "30-39", "40-49", "50-59", "60-69", "70-79", "≥80" };
            double[] ageWeights = { 0.12, 0.13, 0.14, 0.13, 0.12, 0.12, 0.10, 0.08, 0.06 };
            var statePop = new List<StateAge>();
            for (int s = 0; s < states.Length; s++)
                for (int a = 0; a < ageBands.Length; a++)
                    statePop.Add(new StateAge(states[s], ageBands[a], Math.Round(stateBase[s] * ageWeights[a] * (0.9 + rnd.NextDouble() * 0.2))));
            StackPeopleColumnChart.Data = statePop;
            var groupMonths = new List<SeriesRow>();
            var monthNames = new[] { "1月", "2月", "3月", "4月", "5月", "6月" };
            for (int i = 0; i < monthNames.Length; i++)
            {
                groupMonths.Add(new SeriesRow(monthNames[i], "线上", Math.Round(40 + rnd.NextDouble() * 60)));
                groupMonths.Add(new SeriesRow(monthNames[i], "门店", Math.Round(30 + rnd.NextDouble() * 50)));
                groupMonths.Add(new SeriesRow(monthNames[i], "分销", Math.Round(10 + rnd.NextDouble() * 40)));
            }
            GroupGapColumnChart.Data = groupMonths;

            // Heatmap：连续色阶 + 日历
            ContinuousHeatmap.Data = heat;
            var calendar = new List<HeatCell>();
            string[] months = { "1月", "2月", "3月", "4月", "5月", "6月", "7月", "8月", "9月", "10月", "11月", "12月" };
            for (int w = 0; w < months.Length; w++)
                for (int d = 0; d < 7; d++)
                {
                    double season = 0.35 + 0.5 * Math.Abs(Math.Sin((w + 1) / 12.0 * Math.PI));
                    calendar.Add(new HeatCell(months[w], weekdays[d], Math.Round(Math.Min(1, season + rnd.NextDouble() * 0.25), 2)));
                }
            CalendarHeatmap.Data = calendar;

            // Histogram：组距
            HistWideBinChart.Data = heights;
            HistNarrowBinChart.Data = heights;

            // Radar：多边形 / 分层 / 平滑
            var skillRadar = new List<RadarRow>
            {
                new("力量", "张三", 80), new("速度", "张三", 70), new("耐力", "张三", 85), new("技巧", "张三", 60), new("智慧", "张三", 75), new("协作", "张三", 90),
                new("力量", "李四", 60), new("速度", "李四", 90), new("耐力", "李四", 65), new("技巧", "李四", 88), new("智慧", "李四", 80), new("协作", "李四", 65)
            };
            RadarPolygonChart.Data = skillRadar;
            RadarLayerChart.Data = skillRadar;
            RadarSmoothChart.Data = skillRadar;

            // DualAxes：四种组合
            var dualShort = dual.Take(8).ToList();
            DualSingleChart.Data = dualShort;
            DualGroupChart.Data = dualShort;
            DualStackChart.Data = dualShort;
            DualLinesChart.Data = dualShort;

            // Tiny：浅色 / 参考线
            TinyLightChart.Data = TinyArea.Data;
            TinyRefLineChart.Data = TinyLine.Data;
            TinyRefColumnChart.Data = TinyColumn.Data;

            // Scatter：带标签
            string[] names = { "张伟", "王芳", "李强", "刘洋", "陈静", "杨帆", "赵雷", "孙悦", "周涛", "吴敏" };
            var labelled = new List<NamePoint>();
            for (int i = 0; i < 10; i++)
            {
                bool male = i % 2 == 0;
                double hh = male ? 170 + rnd.NextDouble() * 12 : 158 + rnd.NextDouble() * 10;
                labelled.Add(new NamePoint(names[i], Math.Round(hh, 1), Math.Round((hh - 100) * 0.85 + (rnd.NextDouble() - 0.5) * 8, 1), male ? "男" : "女"));
            }
            ScatterLabelChart.Data = labelled;

            // 层次：圆形打包间距 + 旭日强调
            PackingTightChart.Data = budget;
            PackingLooseChart.Data = budget;
            SunburstHighlightChart.Data = budget;

            // Stock
            var kline = new List<StockRow>();
            double closeP = 150;
            for (int i = 0; i < 40; i++)
            {
                double open = closeP * (1 + (rnd.NextDouble() - 0.5) * 0.02);
                closeP = open * (1 + (rnd.NextDouble() - 0.5) * 0.06);
                double high = Math.Max(open, closeP) * (1 + rnd.NextDouble() * 0.015);
                double low = Math.Min(open, closeP) * (1 - rnd.NextDouble() * 0.015);
                kline.Add(new StockRow(start.AddDays(i).ToString("MM-dd"), Math.Round(open, 2), Math.Round(high, 2), Math.Round(low, 2), Math.Round(closeP, 2)));
            }
            KLineChart.Data = kline; KLineBasic.Data = kline; KLineColor.Data = kline;

            // Radar
            SkillRadar.Data = new List<RadarRow>
            {
                new("力量", "张三", 80), new("速度", "张三", 70), new("耐力", "张三", 85), new("技巧", "张三", 60), new("智慧", "张三", 75), new("协作", "张三", 90),
                new("力量", "李四", 60), new("速度", "李四", 90), new("耐力", "李四", 65), new("技巧", "李四", 88), new("智慧", "李四", 80), new("协作", "李四", 65)
            };
            TempRadar.Data = new List<RadarRow>
            {
                new("春", "北京", 15), new("夏", "北京", 28), new("秋", "北京", 14), new("冬", "北京", 3),
                new("春", "广州", 22), new("夏", "广州", 32), new("秋", "广州", 25), new("冬", "广州", 14)
            };
        }

        public sealed record NamePoint(string name, double height, double weight, string gender);
        public sealed record RoseRow(string type, string series, double value);
        public sealed record HeatCell(string week, string weekday, double value);
        public sealed record AreaRow(DateTime date, string series, double value);        public sealed record AreaRangeRow(DateTime date, double low, double high);
        public sealed record PieRow(string type, double value);
        public sealed record ScatterHwRow(double height, double weight, string gender);
        public sealed record BubbleRow(double gdp, double life, string continent, double population, string shape);
        public sealed record ScoreRow(double score, string grade);
        public sealed record FunnelRow(string stage, double number, string site);
        public sealed record HeatRow(string weekday, string hour, double value);
        public sealed record HeightRow(double height, string gender);
        public sealed record RadialRow(string label, double value, string series = "");
        public sealed record MonthChange(string month, double change, bool total);
        public sealed record BulletRow(string title, double value, double target);
        public sealed record LandRow(string country, double arable, double gm);
        public sealed record DualRow(string date, double pv, double uv, double rate);
        public sealed record DualRangeRow(string month, double low, double high, double rate);
        public sealed record StackDot(double x, double y, string series);
        public sealed record QuadRow(string date, double pv, double uv, double rate, double conv);
        public sealed record RelNode(string name, string parent, double value);
        public sealed record RelEdge(string source, string target, double value);
        public sealed record BoxStatRow(string group, double min, double q1, double median, double q3, double max);
        public sealed record TripleRow(string x, double rain, double temp, double wind);
        public sealed record LiveRow(string x, double y);
        public sealed record MultiRow(string x, double a, double b, double c, double low, double high, double p, double q, double rate);
        public sealed record ComboRow(string month, double online, double offline, double growth, double traffic);
        public sealed record MapPoint(string name, double lon, double lat, double value);
        public sealed record RegionValue(string name, double value);

        /// <summary>
        /// 面量地图演示用 GeoJSON：七大区简化多边形（示意形状，非真实行政区划）。
        /// <para>Demo GeoJSON for the choropleth map: simplified polygons for the seven macro regions of China.</para>
        /// </summary>
        private const string DemoGeoJson = """
        {"type":"FeatureCollection","features":[
        {"type":"Feature","properties":{"name":"华北"},"geometry":{"type":"Polygon","coordinates":[[[110,42],[114,43],[120,42],[121,38],[117,35],[112,35],[108,38],[110,42]]]}},
        {"type":"Feature","properties":{"name":"东北"},"geometry":{"type":"Polygon","coordinates":[[[120,53],[127,53],[135,50],[134,45],[128,42],[121,42],[120,46],[120,53]]]}},
        {"type":"Feature","properties":{"name":"华东"},"geometry":{"type":"Polygon","coordinates":[[[116,35],[120,35],[123,32],[123,28],[119,26],[115,27],[113,30],[114,33],[116,35]]]}},
        {"type":"Feature","properties":{"name":"华中"},"geometry":{"type":"Polygon","coordinates":[[[108,35],[113,35],[114,33],[113,30],[109,29],[106,32],[108,35]]]}},
        {"type":"Feature","properties":{"name":"华南"},"geometry":{"type":"Polygon","coordinates":[[[106,27],[111,27],[115,27],[119,26],[118,22],[114,21],[110,20],[106,22],[104,25],[106,27]]]}},
        {"type":"Feature","properties":{"name":"西南"},"geometry":{"type":"Polygon","coordinates":[[[97,32],[103,33],[108,32],[109,29],[106,27],[104,25],[100,21],[97,24],[95,28],[97,32]]]}},
        {"type":"Feature","properties":{"name":"西北"},"geometry":{"type":"Polygon","coordinates":[[[74,45],[85,47],[96,45],[100,41],[103,36],[100,33],[97,32],[95,28],[88,29],[80,32],[76,38],[74,45]]]}}
        ]}
        """;
        public sealed record WindRow(string dir, double speed);
        public sealed record ScatterValueRow(string name, double height, double weight, double score);
        public sealed record HRow(string name, double value, string parent);
        public sealed record LinkRow(string source, string target, double value);
        public sealed record WordRow(string word, double weight);
        public sealed record GroupVal(string group, double value);
        public sealed record StockRow(string date, double open, double high, double low, double close);
        public sealed record RadarRow(string name, string series, double value);

        public sealed record BarLabelValue(string Label, int Value);
        public sealed record BarPv(string Action, int Pv);
        public sealed record BarSales(string Type, int Sales);
        public sealed record BarTask(string Name, int Start, int End);
        public sealed record BarYearValue(string Year, int Value);
        public sealed record StateAge(string State, string Age, double Population);

        /// <summary>生成一枚圆形徽标图，用来演示"图片图例 / 图标轴标签"。</summary>
        private static ImageSource MakeBadge(Color color, string text)
        {
            var visual = new DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                dc.DrawEllipse(new SolidColorBrush(color), null, new Point(8, 8), 8, 8);
                var ft = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                    new Typeface("Segoe UI"), 9, Brushes.White, 1.0);
                dc.DrawText(ft, new Point(8 - ft.Width / 2, 8 - ft.Height / 2));
            }

            var bmp = new RenderTargetBitmap(16, 16, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(visual);
            bmp.Freeze();
            return bmp;
        }

        private void BuildColumnClickData()
        {
            var random = new Random(20261215 + _columnRound);
            var rows = new List<SeriesRow>();
            for (int i = 0; i < Months.Length; i++)
            {
                rows.Add(new SeriesRow(Months[i], "销售额", Math.Round(320 + random.NextDouble() * 260, 0)));
                rows.Add(new SeriesRow(Months[i], "退货额", Math.Round(60 + random.NextDouble() * 90, 0)));
            }
            ClickColumnChart.Data = rows;
            ColumnLiveState.Text = string.Format(CultureInfo.CurrentCulture, "共 {0} 次更新", _columnRound);
        }

        private void OnAreaClick(object sender, ChartClickEventArgs e)
        {
            var first = e.Points.Count > 0 ? e.Points[0] : null;
            AreaClickTip.Text = first == null
                ? "点击上图任意位置取值"
                : string.Format(CultureInfo.CurrentCulture, "点击 {0} · 索引 {1:0} · {2}：{3:0.##}",
                    e.XLabel, e.X, first.Series, first.Value);
        }

        private void OnColumnClick(object sender, ChartClickEventArgs e)
        {
            var parts = e.Points.Select(p => p.Series + " " + p.Value.ToString("#,0.##", CultureInfo.CurrentCulture));
            ColumnClickResult.Text = string.Format(CultureInfo.CurrentCulture,
                "点击 {0} · 索引 {1:0} · {2} 个系列：{3}",
                e.XLabel, e.X, e.Points.Count, string.Join("，", parts));
        }

        private void OnColumnChangeData(object sender, RoutedEventArgs e)
        {
            _columnRound++;
            BuildColumnClickData();
        }

        // ============ 范围滑块 ============

        private void BuildSlider()
        {
            var start = new DateTime(2026, 6, 1);
            var random = new Random(20261215);
            var rows = new List<TickRow>();
            double v = 320;
            for (int i = 0; i < 100; i++)
            {
                v += random.Next(-24, 30);
                rows.Add(new TickRow(start.AddDays(i), Math.Round(v, 1)));
            }

            SliderChart.Data = rows;
            SliderChart.ShowSlider = true;
        }

        private void OnSliderRangeChanged(object? sender, ChartXRangeEventArgs e)
        {
            if (!e.IsFiltered)
            {
                SliderResult.Text = "当前显示完整区间";
                return;
            }
            SliderResult.Text = string.Format(CultureInfo.CurrentCulture, "聚焦 {0} ~ {1}",
                DateTime.FromOADate(e.Min!.Value).ToString("yyyy/MM/dd", CultureInfo.CurrentCulture),
                DateTime.FromOADate(e.Max!.Value).ToString("yyyy/MM/dd", CultureInfo.CurrentCulture));
        }

        // ============ 方法 ============

        private void BuildExport()
        {
            ExportChart.Data = GenerateExportData(0);
            ExportChart.Title = "导出示例";
        }

        private List<MonthValue> GenerateExportData(int seed)
        {
            var random = new Random(seed + 7);
            var list = new List<MonthValue>();
            double v = 40 + seed * 5;
            for (int i = 0; i < Months.Length; i++)
            {
                v += random.Next(-12, 18);
                list.Add(new MonthValue(Months[i], Math.Round(Math.Max(5, v), 1)));
            }
            return list;
        }

        private void OnExportPng(object sender, RoutedEventArgs e)
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), $"antd-line-{DateTime.Now:HHmmss}.png");
                ExportChart.DownloadImage(path, 2);
                ExportResult.Text = "已导出 " + path;
                MessageService.Show("折线图已导出为 PNG", AlertType.Success);
            }
            catch (Exception ex)
            {
                ExportResult.Text = "导出失败：" + ex.Message;
            }
        }

        private void OnCopyBase64(object sender, RoutedEventArgs e)
        {
            string data = ExportChart.ToDataUrl(2);
            if (string.IsNullOrEmpty(data))
            {
                ExportResult.Text = "图表尚未完成布局，稍后再试";
                return;
            }

            try { Clipboard.SetText(data); } catch (Exception) { }
            ExportResult.Text = string.Format(CultureInfo.CurrentCulture, "base64 长度 {0:N0} 字符，已复制", data.Length);
        }

        private void OnChangeData(object sender, RoutedEventArgs e)
        {
            _exportRound++;
            ExportChart.ChangeData(GenerateExportData(_exportRound * 3));
            ExportResult.Text = "第 " + _exportRound + " 次换数据";
        }

        // ============ 数据模型 ============

        public sealed class YearValue
        {
            public YearValue(string year, double value)
            {
                Year = year;
                Value = value;
            }

            public string Year { get; }
            public double Value { get; }
        }

        public sealed class MonthValue
        {
            public MonthValue(string month, double value)
            {
                Month = month;
                Value = value;
            }

            public string Month { get; }
            public double Value { get; }
        }

        public sealed class SeriesRow
        {
            public SeriesRow(string month, string series, double value)
            {
                Month = month;
                Series = series;
                Value = value;
            }

            public string Month { get; }
            public string Series { get; }
            public double Value { get; }
        }

        public sealed class TickRow
        {
            public TickRow(DateTime date, double value)
            {
                Date = date;
                Value = value;
            }

            public DateTime Date { get; }
            public double Value { get; }
        }

        public sealed class NullRow
        {
            public NullRow(string month, double value)
            {
                Month = month;
                Value = value;
            }

            public string Month { get; }
            public double Value { get; }
        }

        /// <summary>柱状图最简数据：类别 + 数值。</summary>
        public sealed class ColumnXy
        {
            public ColumnXy(string x, double y)
            {
                X = x;
                Y = y;
            }

            public string X { get; }
            public double Y { get; }
        }

        /// <summary>柱状图的年份 + 系列 + 数值行。</summary>
        public sealed class ColumnYearSeries
        {
            public ColumnYearSeries(string year, string series, double value)
            {
                Year = year;
                Series = series;
                Value = value;
            }

            public string Year { get; }
            public string Series { get; }
            public double Value { get; }
        }

        /// <summary>区间柱：类别 + 开盘 + 收盘。</summary>
        public sealed class ColumnRange
        {
            public ColumnRange(string month, double open, double close)
            {
                Month = month;
                Open = open;
                Close = close;
            }

            public string Month { get; }
            public double Open { get; }
            public double Close { get; }
        }

        /// <summary>带日期与系列名的数据行，供图上标注的示例用。</summary>
        public sealed class DatedSeriesRow
        {
            public DatedSeriesRow(DateTime date, string series, double value)
            {
                Date = date;
                Series = series;
                Value = value;
            }

            public DateTime Date { get; }
            public string Series { get; }
            public double Value { get; }
        }

        /// <summary>按天气分色用的数据：横轴日期 + 天气分类 + 气温。</summary>
        public sealed class WeatherRow        {
            public WeatherRow(string date, string weather, double value)
            {
                Date = date;
                Weather = weather;
                Value = value;
            }

            public string Date { get; }
            public string Weather { get; }
            public double Value { get; }
        }
        private void ComboChart_ElementClick(object? sender, ComboElementClickEventArgs e)
        {
            ComboStatus.Text = $"ElementClick：{e.Kind} · {e.Series} · {e.Category} = {e.Value:0.#}";
        }

        private void ComboChart_PlotClick(object? sender, ComboPlotClickEventArgs e)
        {
            ComboStatus.Text = $"PlotClick：{e.Category} 空白处，左轴读数约 {e.Value:0.#}";
        }        private System.Windows.Threading.DispatcherTimer? _liveTimer;

        private void ColumnLiveButton_Click(object sender, RoutedEventArgs e)
        {
            if (_liveTimer == null)
            {
                _liveTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
                _liveTimer.Tick += (_, _) =>
                {
                    if (ColumnLiveChart.Data is not IEnumerable<LiveRow> rows) return;
                    var r = new Random(Environment.TickCount);
                    ColumnLiveChart.Data = rows.Select(x => new LiveRow(x.x, Math.Round(35 + r.NextDouble() * 50, 1))).ToList();
                    ColumnLiveStatus.Text = "刷新于 " + DateTime.Now.ToString("HH:mm:ss");
                };
            }

            if (_liveTimer.IsEnabled)
            {
                _liveTimer.Stop();
                ColumnLiveButton.Content = "开始";
                ColumnLiveStatus.Text = "已暂停";
            }
            else
            {
                _liveTimer.Start();
                ColumnLiveButton.Content = "暂停";
                ColumnLiveStatus.Text = "每秒刷新中…";
            }
        }
    }
}