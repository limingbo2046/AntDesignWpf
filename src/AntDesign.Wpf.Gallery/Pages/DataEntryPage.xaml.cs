using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using AntDesign.Wpf.Gallery.Controls;
using System.Windows.Controls;
using AntDesign.Wpf;

namespace AntDesign.Wpf.Gallery.Pages
{
    public partial class DataEntryPage : UserControl
    {
        public DataEntryPage()
        {
            InitializeComponent();
            UsageSampleInstaller.Install(this);
            DatePickerDemo.SelectedDate = new DateTime(2026, 12, 3);
            WeekPickerDemo.SelectedDate = new DateTime(2026, 11, 30);
            MonthPickerDemo.SelectedDate = new DateTime(2026, 12, 1);
            QuarterPickerDemo.SelectedDate = new DateTime(2026, 10, 1);
            YearPickerDemo.SelectedDate = new DateTime(2026, 1, 1);
            RangePickerDemo.StartDate = new DateTime(2026, 12, 12);
            RangePickerDemo.EndDate = new DateTime(2027, 1, 22);
            WeekRangePickerDemo.StartDate = new DateTime(2026, 11, 30);
            WeekRangePickerDemo.EndDate = new DateTime(2026, 12, 28);
            MonthRangePickerDemo.StartDate = new DateTime(2026, 10, 1);
            MonthRangePickerDemo.EndDate = new DateTime(2027, 3, 1);
            YearRangePickerDemo.StartDate = new DateTime(2024, 1, 1);
            YearRangePickerDemo.EndDate = new DateTime(2028, 1, 1);
            DateTimePickerDemo.SelectedDate = new DateTime(2026, 12, 7, 4, 0, 0);
            DateTimeRangePickerDemo.StartDate = new DateTime(2026, 12, 7, 4, 0, 0);
            DateTimeRangePickerDemo.EndDate = new DateTime(2026, 12, 20, 18, 30, 0);

            var sample = new DateTime(2026, 12, 7);
            SizeSmallDemo.SelectedDate = sample;
            SizeMiddleDemo.SelectedDate = sample;
            SizeLargeDemo.SelectedDate = sample;
            StatusErrorDemo.SelectedDate = sample;
            StatusWarningDemo.SelectedDate = sample;
            VariantFilledDemo.SelectedDate = sample;
            VariantBorderlessDemo.SelectedDate = sample;
            NoClearDemo.SelectedDate = sample;
            HourMinuteDemo.SelectedDate = new DateTime(2026, 12, 7, 9, 30, 0);
            HourMinuteRangeDemo.StartDate = new DateTime(2026, 12, 7, 9, 30, 0);
            HourMinuteRangeDemo.EndDate = new DateTime(2026, 12, 20, 18, 0, 0);
            RangeStatusDemo.StartDate = new DateTime(2026, 12, 7);
            RangeStatusDemo.EndDate = new DateTime(2026, 12, 20);

            InitCheckAllDemo();

            var regionOptions = BuildRegionOptions();
            foreach (var cascader in new[]
                     {
                         CascaderDemo, CascaderDefaultDemo, CascaderHoverDemo, CascaderChangeDemo,
                         CascaderLeafDemo, CascaderSearchDemo, CascaderSeparatorDemo,
                         CascaderSmallDemo, CascaderMiddleDemo, CascaderLargeDemo,
                         CascaderErrorDemo, CascaderWarningDemo, CascaderFilledDemo,
                         CascaderBorderlessDemo, CascaderNoClearDemo
                     })
            {
                cascader.ItemsSource = regionOptions;
            }

            CascaderDemo.SelectedValue = "xh";
            CascaderDefaultDemo.SelectedValue = "hs";
            CascaderHoverDemo.SelectedValue = "hz";
            CascaderChangeDemo.SelectedValue = "hz";
            CascaderLeafDemo.SelectedValue = "bj";
            CascaderSearchDemo.SelectedValue = "xh";
            CascaderSeparatorDemo.SelectedValue = "xw";
            CascaderSmallDemo.SelectedValue = "xh";
            CascaderMiddleDemo.SelectedValue = "xh";
            CascaderLargeDemo.SelectedValue = "xh";
            CascaderErrorDemo.SelectedValue = "xh";
            CascaderWarningDemo.SelectedValue = "xh";
            CascaderFilledDemo.SelectedValue = "xh";
            CascaderBorderlessDemo.SelectedValue = "xh";
            CascaderNoClearDemo.SelectedValue = "xh";

            CascaderDisabledDemo.ItemsSource = BuildDisabledRegionOptions();
            CascaderDisabledDemo.SelectedValue = "hz";
            TransferBasicDemo.ItemsSource = BuildTransferItems(20);
            for (var i = 11; i <= 20; i++) TransferBasicDemo.TargetKeys.Add($"k{i}");
            TransferSearchDemo.ItemsSource = BuildTransferItems(20);
            for (var i = 2; i <= 20; i += 2) TransferSearchDemo.TargetKeys.Add($"k{i}");
            TransferSearchDemo.FilterOption = (item, text) =>
                (item.Description ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase);
            TransferRenderDemo.ItemsSource = BuildTransferItems(12);
            for (var i = 1; i <= 4; i++) TransferRenderDemo.TargetKeys.Add($"k{i}");
            TransferOneWayDemo.ItemsSource = BuildTransferItems(12, i => i % 3 == 0);
            TransferOneWayDemo.TargetKeys.Add("k2");
            TransferDisabledDemo.ItemsSource = BuildTransferItems(8);
            TransferDisabledDemo.TargetKeys.Add("k3");
            TransferActionDemo.ItemsSource = BuildTransferItems(8);
            TransferActionDemo.TargetKeys.Add("k5");
            TransferPagedDemo.ItemsSource = BuildTransferItems(20);
            TransferErrorDemo.ItemsSource = BuildTransferItems(6);
            TransferErrorDemo.TargetKeys.Add("k2");
            TransferWarningDemo.ItemsSource = BuildTransferItems(6);
            TransferWarningDemo.TargetKeys.Add("k1");

            TransferAdvancedDemo.ItemsSource = BuildTransferItems(14);
            for (var i = 1; i <= 5; i++) TransferAdvancedDemo.TargetKeys.Add($"k{i}");

            TransferCallbackDemo.ItemsSource = BuildTransferItems(12);
            TransferCallbackDemo.TargetKeys.Add("k1");
            TransferCallbackDemo.SelectChanged += (_, e) =>
                TransferCallbackText.Text = $"选中：左 {e.SourceSelectedKeys.Count} / 右 {e.TargetSelectedKeys.Count}";
            TransferCallbackDemo.SearchChanged += (_, e) =>
                TransferCallbackText.Text = $"搜索[{e.Direction}]：{(string.IsNullOrEmpty(e.Value) ? "（空）" : e.Value)}";
            TransferCallbackDemo.ScrollChanged += (_, e) =>
                TransferCallbackText.Text = $"滚动[{e.Direction}]：offset {Math.Round(e.VerticalOffset)}";

            TransferNoSelectAllDemo.ItemsSource = BuildTransferItems(8);
            TransferNoSelectAllDemo.TargetKeys.Add("k2");
            ColorPickerDemo.SelectedColor = System.Windows.Media.Color.FromRgb(0x52, 0xC4, 0x1A);
            var componentOptions = new List<string>
            {
                "Button 按钮", "Icon 图标", "Input 输入框", "InputNumber 数字输入",
                "Card 卡片", "Table 表格", "Tree 树形控件", "Transfer 穿梭框",
                "AutoComplete 自动完成", "Cascader 级联选择"
            };
            AutoCompleteDemo.Options = componentOptions;
            AutoCompleteStartsWith.Options = componentOptions;
            AutoCompleteFree.Options = componentOptions;
            AutoCompleteBound.Options = ComponentDataset;
            AutoCompletePlacementDemo.Options = ComponentDataset;
            AutoCompleteMinLenDemo.Options = componentOptions;
            AutoCompleteMaxDemo.Options = componentOptions;
            AutoCompleteWideDemo.Options = componentOptions;

            AutoCompleteDemo.TextEdited += (_, text) => AutoCompleteValueText.Text =
                string.IsNullOrWhiteSpace(text) ? "当前值：（空）" : $"当前值：{text}";
            AutoCompleteFree.Committed += (_, text) => AutoCompleteFreeText.Text =
                string.IsNullOrEmpty(text) ? "已提交：（空）" : $"已提交：{text}";
            TreeSelectDemo.ItemsSource = BuildRegionTree();
            TreeSelectSelectedDemo.ItemsSource = BuildRegionTree();
            TreeSelectSelectedDemo.SelectedValue = "xh";
            TreeSelectEmptyDemo.ItemsSource = BuildRegionTree();

            TreeSelectSearchDemo.ItemsSource = BuildRegionTree();
            TreeSelectCheckableDemo.ItemsSource = BuildRegionTree();
            TreeSelectCheckableDemo.SetCheckedValues(new[] { "xh", "bj" });
            TreeSelectParentDemo.ItemsSource = BuildRegionTree();
            TreeSelectParentDemo.SetCheckedValues(new[] { "xh", "bj", "yh" });
            TreeSelectMaxDemo.ItemsSource = BuildRegionTree();
            TreeSelectSmallDemo.ItemsSource = BuildRegionTree();
            TreeSelectMiddleDemo.ItemsSource = BuildRegionTree();
            TreeSelectLargeDemo.ItemsSource = BuildRegionTree();
            TreeSelectOutlinedDemo.ItemsSource = BuildRegionTree();
            TreeSelectFilledDemo.ItemsSource = BuildRegionTree();
            TreeSelectBorderlessDemo.ItemsSource = BuildRegionTree();
            TreeSelectErrorDemo.ItemsSource = BuildRegionTree();
            TreeSelectWarningDemo.ItemsSource = BuildRegionTree();
            TreeSelectTopDemo.ItemsSource = BuildRegionTree();
            TreeSelectRightDemo.ItemsSource = BuildRegionTree();
            TreeSelectDisabledDemo.ItemsSource = BuildRegionTree();
            TreeSelectDisabledDemo.SelectedValue = "hz";

            // 连接线 + 图标 + 异步加载：根节点 IsLazy，展开时才补子项
            var lazyTree = BuildRegionTree();
            lazyTree.Add(new AntTreeSelectItem("广东", "gd") { IsLazy = true, Icon = "◉" });
            TreeSelectLineDemo.ItemsSource = lazyTree;
            TreeSelectLineDemo.LoadData += (_, e) =>
            {
                e.Item.AddChildren(new[]
                {
                    new AntTreeSelectItem("广州", "gz", new[]
                    {
                        new AntTreeSelectItem("天河区", "th"),
                        new AntTreeSelectItem("越秀区", "yx")
                    }),
                    new AntTreeSelectItem("深圳", "sz2")
                });
                TreeSelectLineDemo.ReloadTree();
                TreeSelectLoadText.Text = $"已加载「{e.Item.Text}」的 {e.Item.Children.Count} 个子节点";
            };

            TreeSelectCheckableDemo.SelectionChanged += (_, e) =>
                TreeSelectEventText.Text = e.Values.Count == 0
                    ? $"已清空（{e.Source}）"
                    : $"已选 {e.Values.Count} 项：{string.Join("、", e.Values)}";
            TreeSelectParentDemo.SelectionChanged += (_, e) =>
                TreeSelectEventText.Text = e.Values.Count == 0
                    ? $"已清空（{e.Source}）"
                    : $"回填：{string.Join("、", e.Values)}（{e.Source}）";

            MentionsDemo.Suggestions = new List<string>
            {
                "antd", "Ant Design", "豆包", "林一", "王小明", "张工"
            };
            MentionsCommandDemo.Suggestions = new List<string>
            {
                "/new 新建组件", "/build 编译", "/test 跑测试", "/deploy 发布", "/docs 生成文档"
            };
            MentionsLongDemo.Suggestions = new List<string>
            {
                "Alpha", "Bravo", "Charlie", "Delta", "Echo", "Foxtrot",
                "Golf", "Hotel", "India", "Juliet", "Kilo", "Lima"
            };
            FormattedNumberDemo.Formatter = v => v.ToString("N0");
            FormattedNumberDemo.Parser = s => double.TryParse(s.Replace(",", ""), out var value) ? value : 0;
            DateRangeLimitDemo.MinDate = new DateTime(2026, 12, 1);
            DateRangeLimitDemo.MaxDate = new DateTime(2026, 12, 31);
            DateRangeLimitDemo.SelectedDate = new DateTime(2026, 12, 15);
            NoTodayDemo.SelectedDate = sample;
            Loaded += (_, _) =>
            {
                UploadDemo.Files.Add(new AntUploadFile(typeof(AntUpload).Assembly.Location));
                UploadDemo.Files.Add(new AntUploadFile(typeof(DataEntryPage).Assembly.Location));
            };
        }

        /// <summary>生成 count 条穿梭框数据：content N + description of content N。</summary>
        private static List<AntTransferItem> BuildTransferItems(int count, Func<int, bool>? disabled = null)
        {
            var list = new List<AntTransferItem>(count);
            for (var i = 1; i <= count; i++)
            {
                list.Add(new AntTransferItem($"k{i}", $"content {i}", $"description of content {i}")
                {
                    Disabled = disabled?.Invoke(i) ?? false
                });
            }

            return list;
        }
        /// <summary>演示「数据源」：候选来自代码里的集合，切换时整体替换 Options。</summary>
        private static readonly List<string> ComponentDataset = new()
        {
            "Button 按钮", "Icon 图标", "Input 输入框", "InputNumber 数字输入",
            "Card 卡片", "Table 表格", "Tree 树形控件", "Transfer 穿梭框",
            "AutoComplete 自动完成", "Cascader 级联选择"
        };

        private static readonly List<string> FormDataset = new()
        {
            "Form 表单", "Form.Item 表单项", "Button 提交按钮", "Input 输入框",
            "Select 选择器", "DatePicker 日期选择", "Upload 上传", "Switch 开关"
        };

        private bool _usingFormDataset;
        private int _transferReloadCount;

        private void OnSwitchDataset(object sender, System.Windows.RoutedEventArgs e)
        {
            _usingFormDataset = !_usingFormDataset;
            AutoCompleteBound.Options = _usingFormDataset ? FormDataset : ComponentDataset;
            AutoCompleteBound.Text = string.Empty;
            AutoCompleteSourceText.Text = _usingFormDataset
                ? $"当前：表单相关（{FormDataset.Count} 条）"
                : $"当前：组件名（{ComponentDataset.Count} 条）";
        }

        private void OnPlacementChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AutoCompletePlacementPicker.SelectedItem is not ComboBoxItem item) return;
            if (item.Tag is not string tag) return;
            if (Enum.TryParse<AntAutoCompletePlacement>(tag, out var placement))
            {
                AutoCompletePlacementDemo.Placement = placement;
            }
        }

        /// <summary>穿梭框 footer 里的「重新加载」：打乱顺序重铺数据，并清空已选，点一下能看见变化。</summary>
        private void OnTransferFooterReload(object sender, System.Windows.RoutedEventArgs e)
        {
            if ((sender as System.Windows.FrameworkElement)?.DataContext is not AntTransferFooterContext ctx) return;
            var rnd = new System.Random(++_transferReloadCount * 37 + 11);
            var items = BuildTransferItems(14).OrderBy(_ => rnd.Next()).ToList();
            ctx.Transfer.ResetSearch();
            ctx.Transfer.TargetKeys.Clear();
            ctx.Transfer.ItemsSource = items;
        }

        /// <summary>全选演示：子项全勾→勾选、部分勾→半勾（IsChecked=null）、全不勾→未选。</summary>
        private void InitCheckAllDemo()
        {
            foreach (var item in new[] { FruitApple, FruitPear, FruitOrange })
            {
                item.Checked += (_, _) => RefreshCheckAll();
                item.Unchecked += (_, _) => RefreshCheckAll();
            }

            // 「全选」自身被勾上就全选、被取消就全不选；半勾态点一下按勾选处理
            CheckAllDemo.Checked += (_, _) =>
            {
                if (_syncingCheckAll) return;
                _syncingCheckAll = true;
                foreach (var item in new[] { FruitApple, FruitPear, FruitOrange }) item.IsChecked = true;
                _syncingCheckAll = false;
            };
            CheckAllDemo.Unchecked += (_, _) =>
            {
                if (_syncingCheckAll) return;
                _syncingCheckAll = true;
                foreach (var item in new[] { FruitApple, FruitPear, FruitOrange }) item.IsChecked = false;
                _syncingCheckAll = false;
            };

            RefreshCheckAll();
        }

        private bool _syncingCheckAll;

        private void RefreshCheckAll()
        {
            var fruits = new[] { FruitApple, FruitPear, FruitOrange };
            var count = 0;
            foreach (var item in fruits) if (item.IsChecked == true) count++;

            _syncingCheckAll = true;
            CheckAllDemo.IsChecked = count == 0 ? false : count == fruits.Length ? true : null;
            _syncingCheckAll = false;
        }

        /// <summary>TreeSelect 演示用的地区树，每个控件各建一份，避免展开状态互相干扰。</summary>
        private static List<AntTreeSelectItem> BuildRegionTree() => new()
        {
            new("浙江", "zj", new[]
            {
                new AntTreeSelectItem("杭州", "hz", new[]
                {
                    new AntTreeSelectItem("西湖区", "xh"),
                    new AntTreeSelectItem("滨江区", "bj"),
                    new AntTreeSelectItem("余杭区", "yh")
                }) { IsExpanded = true },
                new AntTreeSelectItem("宁波", "nb", new[]
                {
                    new AntTreeSelectItem("海曙区", "hs"),
                    new AntTreeSelectItem("江北区", "jb")
                })
            }) { IsExpanded = true },
            new("江苏", "js", new[]
            {
                new AntTreeSelectItem("南京", "nj", new[]
                {
                    new AntTreeSelectItem("玄武区", "xw"),
                    new AntTreeSelectItem("鼓楼区", "gl")
                }),
                new AntTreeSelectItem("苏州", "sz", new[]
                {
                    new AntTreeSelectItem("姑苏区", "gs"),
                    new AntTreeSelectItem("吴中区", "wz")
                })
            })
        };

        /// <summary>Cascader 演示共用的一份三级地区数据。</summary>
        private static List<AntCascaderOption> BuildRegionOptions() => new()
        {
            new("浙江", "zj", new[]
            {
                new AntCascaderOption("杭州", "hz", new[]
                {
                    new AntCascaderOption("西湖区", "xh"),
                    new AntCascaderOption("滨江区", "bj"),
                    new AntCascaderOption("余杭区", "yh")
                }),
                new AntCascaderOption("宁波", "nb", new[]
                {
                    new AntCascaderOption("海曙区", "hs"),
                    new AntCascaderOption("江北区", "jb")
                })
            }),
            new("江苏", "js", new[]
            {
                new AntCascaderOption("南京", "nj", new[]
                {
                    new AntCascaderOption("玄武区", "xw"),
                    new AntCascaderOption("鼓楼区", "gl")
                }),
                new AntCascaderOption("苏州", "sz", new[]
                {
                    new AntCascaderOption("姑苏区", "gs"),
                    new AntCascaderOption("吴中区", "wz")
                })
            }),
            new("安徽", "ah", new[]
            {
                new AntCascaderOption("合肥", "hf", new[]
                {
                    new AntCascaderOption("蜀山区", "ss")
                })
            })
        };

        /// <summary>禁用演示：宁波整枝不可选。</summary>
        private static List<AntCascaderOption> BuildDisabledRegionOptions()
        {
            var roots = BuildRegionOptions();
            var zhejiang = roots.First(o => (string)o.Value == "zj");
            zhejiang.Children.First(o => (string)o.Value == "nb").IsEnabled = false;
            return roots;
        }
    }
}

