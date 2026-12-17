using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>antd Mentions：输入 @ 后在光标处弹出建议列表，回车或点击插入。<para>English: WPF implementation of the antd Mentions component.</para></summary>
    public class AntMentions : TextBox
    {
        public static readonly DependencyProperty SuggestionsProperty = DependencyProperty.Register(
            nameof(Suggestions), typeof(IEnumerable), typeof(AntMentions),
            new FrameworkPropertyMetadata(null));

        private ListBox? _list;
        private Popup? _popup;
        private int _triggerIndex = -1;
        private bool _inserting;

        public AntMentions()
        {
            TextChanged += OnTextChanged;
            PreviewKeyDown += OnPreviewKeyDown;
        }
        /// <summary>候选建议。<para>English: Gets or sets the Suggestions value.</para></summary>

        public IEnumerable? Suggestions
        {
            get => (IEnumerable?)GetValue(SuggestionsProperty);
            set => SetValue(SuggestionsProperty, value);
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _popup = GetTemplateChild("PART_Popup") as Popup;
            _list = GetTemplateChild("PART_List") as ListBox;
            if (_list != null)
            {
                _list.MouseLeftButtonUp -= OnListMouseUp;
                _list.MouseLeftButtonUp += OnListMouseUp;
            }
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_inserting) return;
            Dispatcher.BeginInvoke(new Action(UpdateSuggestions), System.Windows.Threading.DispatcherPriority.Input);
        }

        private void UpdateSuggestions()
        {
            if (_popup == null || _list == null) return;

            int caret = Math.Clamp(CaretIndex, 0, Text.Length);
            int at = Text.LastIndexOf('@', Math.Max(0, caret - 1));
            if (at < 0 || caret <= at)
            {
                ClosePopup();
                return;
            }

            string query = Text.Substring(at + 1, caret - at - 1);
            if (query.Any(char.IsWhiteSpace))
            {
                ClosePopup();
                return;
            }

            var source = Suggestions?.Cast<object>().Select(x => x?.ToString() ?? string.Empty) ?? Enumerable.Empty<string>();
            var filtered = source
                .Where(x => x.Contains(query, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
            if (filtered.Count == 0)
            {
                ClosePopup();
                return;
            }

            _triggerIndex = at;
            _list.ItemsSource = filtered;
            _list.SelectedIndex = 0;

            var rect = GetRectFromCharacterIndex(at, true);
            if (rect.IsEmpty || rect.Width == 0)
            {
                rect = GetRectFromCharacterIndex(Math.Min(at, Text.Length), false);
            }
            _popup.HorizontalOffset = rect.Left;
            _popup.VerticalOffset = rect.Bottom + 4;
            _popup.IsOpen = true;
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (_popup == null || !_popup.IsOpen || _list == null) return;

            if (e.Key == Key.Escape)
            {
                ClosePopup();
                e.Handled = true;
            }
            else if (e.Key == Key.Down)
            {
                if (_list.SelectedIndex < _list.Items.Count - 1) _list.SelectedIndex++;
                e.Handled = true;
            }
            else if (e.Key == Key.Up)
            {
                if (_list.SelectedIndex > 0) _list.SelectedIndex--;
                e.Handled = true;
            }
            else if (e.Key == Key.Enter || e.Key == Key.Tab)
            {
                Commit();
                e.Handled = true;
            }
        }

        private void OnListMouseUp(object sender, MouseButtonEventArgs e)
        {
            var item = ItemsControl.ContainerFromElement(_list, (DependencyObject)e.OriginalSource) as ListBoxItem;
            if (item != null)
            {
                _list.SelectedItem = item.DataContext;
                Commit();
            }
        }

        private void Commit()
        {
            if (_list?.SelectedItem == null || _triggerIndex < 0) return;

            string value = _list.SelectedItem.ToString() ?? string.Empty;
            int caret = CaretIndex;
            string replacement = "@" + value + " ";
            _inserting = true;
            Text = Text.Remove(_triggerIndex, Math.Max(0, caret - _triggerIndex))
                       .Insert(_triggerIndex, replacement);
            CaretIndex = _triggerIndex + replacement.Length;
            _inserting = false;
            _triggerIndex = -1;
            ClosePopup();
            Focus();
        }

        private void ClosePopup()
        {
            if (_popup != null) _popup.IsOpen = false;
        }
    }
}
