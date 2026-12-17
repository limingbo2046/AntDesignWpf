using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>AntTree 的搜索：过滤不相关节点、展开命中路径并高亮命中文字。</summary>
    internal sealed class AntTreeSearchController
    {
        private readonly AntTree _tree;
        private readonly Dictionary<TreeViewItem, string> _originals = new();
        private readonly Dictionary<TreeViewItem, bool> _expandedState = new();

        public AntTreeSearchController(AntTree tree) => _tree = tree;

        public void Apply(string? value)
        {
            var keyword = (value ?? string.Empty).Trim();
            if (keyword.Length == 0)
            {
                Restore();
                return;
            }

            foreach (var item in Enumerate(_tree))
                ApplyItem(item, keyword, parentHit: false);
        }

        private bool ApplyItem(TreeViewItem item, string keyword, bool parentHit)
        {
            var text = GetOriginalText(item);
            var selfHit = text.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;

            var anyChild = false;
            foreach (var child in item.Items)
            {
                if (child is TreeViewItem tvi && ApplyItem(tvi, keyword, selfHit))
                    anyChild = true;
            }

            // 命中节点的整棵子树都保留，命中的祖先路径也保留
            var visible = selfHit || parentHit || anyChild;
            item.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;

            if (!_expandedState.ContainsKey(item))
                _expandedState[item] = item.IsExpanded;

            if (anyChild || selfHit) item.IsExpanded = true;

            if (selfHit)
            {
                var index = text.IndexOf(keyword, StringComparison.OrdinalIgnoreCase);
                item.Header = BuildHeader(text, index, keyword.Length);
            }
            else
            {
                item.Header = text;
            }

            return visible;
        }

        private string GetOriginalText(TreeViewItem item)
        {
            if (_originals.TryGetValue(item, out var cached)) return cached;

            var text = item.Header as string ?? item.Header?.ToString() ?? string.Empty;
            _originals[item] = text;
            return text;
        }

        private void Restore()
        {
            foreach (var pair in _originals)
            {
                if (pair.Key.Header is TextBlock)
                    pair.Key.Header = pair.Value;
            }

            foreach (var pair in _expandedState)
            {
                if (pair.Key != null)
                {
                    pair.Key.Visibility = Visibility.Visible;
                    pair.Key.IsExpanded = pair.Value;
                }
            }

            _originals.Clear();
            _expandedState.Clear();
        }

        private static TextBlock BuildHeader(string text, int index, int length)
        {
            var block = new TextBlock { VerticalAlignment = VerticalAlignment.Center };
            if (index < 0)
            {
                block.Text = text;
                return block;
            }

            if (index > 0) block.Inlines.Add(new Run(text.Substring(0, index)));
            var hit = new Run(text.Substring(index, length)) { FontWeight = FontWeights.SemiBold };
            hit.SetResourceReference(TextElement.ForegroundProperty, "AntPrimaryBrush");
            block.Inlines.Add(hit);
            var tail = index + length;
            if (tail < text.Length) block.Inlines.Add(new Run(text.Substring(tail)));
            return block;
        }

        private static IEnumerable<TreeViewItem> Enumerate(ItemsControl parent)
        {
            foreach (var entry in parent.Items)
            {
                if (entry is not TreeViewItem item) continue;
                yield return item;
                foreach (var child in Enumerate(item))
                    yield return child;
            }
        }
    }
}
