using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace AntDesign.Wpf.Gallery.Controls
{
    /// <summary>
    /// 把 <see cref="UsageSamples"/> 里的示例自动挂到演示页上：小节里出现哪些控件，就在小节末尾补
    /// 「用法示例 · 控件名」的 C# 与 XAML 两个可复制代码块，全页去重，未落位的一次性放到页尾。
    /// <para>Attaches usage samples to a demo page automatically: every control found inside a section gets a
    /// copyable C# block plus its XAML equivalent, de-duplicated per page, leftovers collected at page end.</para>
    /// </summary>
    public static class UsageSampleInstaller
    {
        private const string ControlNamespace = "AntDesign.Wpf";

        /// <summary>为页面安装示例（页面内容需为 Panel）。重复调用不会重复插入。</summary>
        public static void Install(FrameworkElement page)
        {
            if (page is not UserControl control || control.Content is not Panel root) return;
            if (root.Children.OfType<StackPanel>().Any(p => p.Tag as string == "usage-installed")) return;

            var placed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var child in root.Children.Cast<UIElement>().ToList())
            {
                if (child is not StackPanel section || section.Children.Count == 0) continue;
                if (section.Children[0] is not TextBlock) continue;

                var keys = new List<string>();
                foreach (var type in CollectControlTypes(section))
                {
                    var key = type.Name.Substring(3);
                    if (!placed.Contains(key) && !keys.Contains(key)) keys.Add(key);
                }

                var titleWord = FirstWord((section.Children[0] as TextBlock)?.Text);
                if (!string.IsNullOrEmpty(titleWord) && !placed.Contains(titleWord!) && !keys.Contains(titleWord!))
                {
                    keys.Insert(0, titleWord!);
                }

                foreach (var key in keys.Take(3))
                {
                    if (!UsageSamples.TryGet(key, out var sample)) continue;
                    section.Children.Add(BuildSamplePanel(sample));
                    placed.Add(sample.Key);
                }
            }

            var leftovers = new List<UsageSample>();
            foreach (var type in CollectControlTypes(root))
            {
                var key = type.Name.Substring(3);
                if (placed.Contains(key)) continue;
                if (!UsageSamples.TryGet(key, out var sample)) continue;
                leftovers.Add(sample);
                placed.Add(sample.Key);
            }

            if (leftovers.Count > 0)
            {
                var panel = new StackPanel { Margin = new Thickness(0, 8, 0, 32), Tag = "usage-installed" };
                panel.Children.Add(new TextBlock
                {
                    Text = "其它组件用法示例",
                    FontSize = 20,
                    FontWeight = FontWeights.SemiBold
                });
                ((TextBlock)panel.Children[0]).SetResourceReference(TextBlock.ForegroundProperty, "AntTextBrush");
                var hint = new TextBlock
                {
                    Text = "本页未单独成节的控件：同样给出 C# 与 XAML 两种写法，均可一键复制",
                    Margin = new Thickness(0, 4, 0, 8)
                };
                hint.SetResourceReference(TextBlock.ForegroundProperty, "AntTextSecondaryBrush");
                panel.Children.Add(hint);
                foreach (var sample in leftovers) panel.Children.Add(BuildSamplePanel(sample));
                root.Children.Add(panel);
            }
        }

        private static StackPanel BuildSamplePanel(UsageSample sample)
        {
            var panel = new StackPanel { Margin = new Thickness(0, 12, 0, 0) };

            var heading = new TextBlock
            {
                Text = $"用法示例 · {sample.Title}",
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 2)
            };
            heading.SetResourceReference(TextBlock.ForegroundProperty, "AntTextBrush");
            panel.Children.Add(heading);

            panel.Children.Add(new CodeSampleBlock { Code = sample.Cs.TrimEnd(), Language = "C#" });
            panel.Children.Add(new CodeSampleBlock { Code = sample.Xaml.TrimEnd(), Language = "XAML" });
            return panel;
        }

        /// <summary>按逻辑树收集子树里出现的 antd 控件类型（保持出现顺序、去重）。</summary>
        private static List<Type> CollectControlTypes(DependencyObject root)
        {
            var result = new List<Type>();
            Walk(root);
            return result;

            void Walk(DependencyObject node)
            {
                foreach (var child in LogicalTreeHelper.GetChildren(node))
                {
                    if (child is not DependencyObject dep) continue;
                    if (child is FrameworkElement fe)
                    {
                        var type = fe.GetType();
                        if (IsControl(type) && !result.Contains(type)) result.Add(type);
                    }
                    Walk(dep);
                }
            }
        }

        private static bool IsControl(Type type)
            => type.Name.StartsWith("Ant", StringComparison.Ordinal)
               && type.Namespace == ControlNamespace
               && typeof(FrameworkElement).IsAssignableFrom(type)
               && !type.IsAbstract;

        private static string? FirstWord(string? title)
        {
            if (string.IsNullOrWhiteSpace(title)) return null;
            var word = title!.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            if (string.IsNullOrWhiteSpace(word)) return null;
            // 只接受英文开头的单词（中文标题没有对应控件键）
            return char.IsLetter(word[0]) && word[0] < 128 ? word : null;
        }
    }
}
