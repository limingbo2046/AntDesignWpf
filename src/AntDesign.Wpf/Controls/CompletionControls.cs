using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    public enum AntAutoCompleteFilter
    {
        StartsWith,
        Contains
    }

    /// <summary>下拉浮层相对输入框的位置：只区分上下。</summary>
    public enum AntAutoCompletePlacement
    {
        Bottom,
        Top
    }

    /// <summary>antd AutoComplete：可编辑输入框，按输入内容过滤候选，同时允许提交自由文本。<para>English: WPF implementation of the antd Auto Complete component.</para></summary>
    public class AntAutoComplete : Control
    {
        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
            nameof(Text), typeof(string), typeof(AntAutoComplete),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnTextChanged));

        public static readonly DependencyProperty OptionsProperty = DependencyProperty.Register(
            nameof(Options), typeof(IEnumerable), typeof(AntAutoComplete),
            new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty FilterModeProperty = DependencyProperty.Register(
            nameof(FilterMode), typeof(AntAutoCompleteFilter), typeof(AntAutoComplete),
            new FrameworkPropertyMetadata(AntAutoCompleteFilter.Contains));

        public static readonly DependencyProperty MinimumPrefixLengthProperty = DependencyProperty.Register(
            nameof(MinimumPrefixLength), typeof(int), typeof(AntAutoComplete),
            new FrameworkPropertyMetadata(1));

        public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
            nameof(Placeholder), typeof(string), typeof(AntAutoComplete),
            new FrameworkPropertyMetadata("请输入"));

        public static readonly DependencyProperty IsDropDownOpenProperty = DependencyProperty.Register(
            nameof(IsDropDownOpen), typeof(bool), typeof(AntAutoComplete),
            new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty MaxSuggestionsProperty = DependencyProperty.Register(
            nameof(MaxSuggestions), typeof(int), typeof(AntAutoComplete),
            new FrameworkPropertyMetadata(8));

        public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
            nameof(Placement), typeof(AntAutoCompletePlacement), typeof(AntAutoComplete),
            new FrameworkPropertyMetadata(AntAutoCompletePlacement.Bottom, OnPopupGeometryChanged));

        /// <summary>浮层宽度，0（默认）表示与输入框同宽。</summary>
        public static readonly DependencyProperty PopupWidthProperty = DependencyProperty.Register(
            nameof(PopupWidth), typeof(double), typeof(AntAutoComplete),
            new FrameworkPropertyMetadata(0d, OnPopupGeometryChanged));

        private TextBox? _input;
        private ListBox? _list;
        private Popup? _popup;
        private Border? _popupBorder;
        private bool _syncing;

        /// <summary>输入框内容变化时触发，参数为当前文本。</summary>
        public event EventHandler<string>? TextEdited;

        /// <summary>回车提交或点击候选后触发，参数为最终值。</summary>
        public event EventHandler<string>? Committed;
        /// <summary>文本。<para>English: Gets or sets the Text value.</para></summary>

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }
        /// <summary>候选选项。<para>English: Gets or sets the Options value.</para></summary>

        public IEnumerable? Options
        {
            get => (IEnumerable?)GetValue(OptionsProperty);
            set => SetValue(OptionsProperty, value);
        }
        /// <summary>获取或设置 FilterMode。<para>English: Gets or sets the FilterMode value.</para></summary>

        public AntAutoCompleteFilter FilterMode
        {
            get => (AntAutoCompleteFilter)GetValue(FilterModeProperty);
            set => SetValue(FilterModeProperty, value);
        }
        /// <summary>获取或设置 MinimumPrefixLength。<para>English: Gets or sets the MinimumPrefixLength value.</para></summary>

        public int MinimumPrefixLength
        {
            get => (int)GetValue(MinimumPrefixLengthProperty);
            set => SetValue(MinimumPrefixLengthProperty, value);
        }
        /// <summary>占位文字。<para>English: Gets or sets the Placeholder value.</para></summary>

        public string Placeholder
        {
            get => (string)GetValue(PlaceholderProperty);
            set => SetValue(PlaceholderProperty, value);
        }
        /// <summary>获取或设置 IsDropDownOpen。<para>English: Gets or sets the IsDropDownOpen value.</para></summary>

        public bool IsDropDownOpen
        {
            get => (bool)GetValue(IsDropDownOpenProperty);
            set => SetValue(IsDropDownOpenProperty, value);
        }
        /// <summary>获取或设置 MaxSuggestions。<para>English: Gets or sets the MaxSuggestions value.</para></summary>

        public int MaxSuggestions
        {
            get => (int)GetValue(MaxSuggestionsProperty);
            set => SetValue(MaxSuggestionsProperty, value);
        }
        /// <summary>弹出位置。<para>English: Gets or sets the Placement value.</para></summary>

        public AntAutoCompletePlacement Placement
        {
            get => (AntAutoCompletePlacement)GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }
        /// <summary>获取或设置 PopupWidth。<para>English: Gets or sets the PopupWidth value.</para></summary>

        public double PopupWidth
        {
            get => (double)GetValue(PopupWidthProperty);
            set => SetValue(PopupWidthProperty, value);
        }

        public AntAutoComplete()
        {
            Focusable = true;
            Loaded += OnControlLoaded;
        }

        private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (AntAutoComplete)d;
            if (control._syncing) return;
            string text = (string?)e.NewValue ?? string.Empty;
            control.SyncInputFromText(text);
            control.RefreshSuggestions(text, openDropDown: false);
        }

        private static void OnPopupGeometryChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntAutoComplete)d).UpdatePopupGeometry();
        }

        /// <summary>按 Placement / PopupWidth 重新计算浮层位置与宽度（只区分上方 / 下方）。</summary>
        private void UpdatePopupGeometry()
        {
            double minWidth = ActualWidth;
            if (_popupBorder != null)
            {
                // 宽度为 0 时按内容自适应，但至少与输入框同宽；否则用指定宽度
                _popupBorder.MinWidth = minWidth;
                _popupBorder.Width = PopupWidth > 0 ? PopupWidth : double.NaN;
            }
            if (_popup == null || minWidth <= 0) return;

            bool isTop = Placement == AntAutoCompletePlacement.Top;
            _popup.Placement = isTop ? PlacementMode.Top : PlacementMode.Bottom;
            _popup.VerticalOffset = isTop ? -4 : 4;
            _popup.HorizontalOffset = 0;
        }

        public override void OnApplyTemplate()
        {
            if (_list != null)
            {
                _list.SelectionChanged -= OnListSelectionChanged;
            }

            base.OnApplyTemplate();

            _input = GetTemplateChild("PART_Input") as TextBox;
            if (_input != null)
            {
                _input.TextChanged += OnInputTextChanged;
                _input.PreviewKeyDown += OnInputPreviewKeyDown;
                _input.GotFocus += OnInputGotFocus;
                _input.Text = Text ?? string.Empty;
            }

            _list = GetTemplateChild("PART_List") as ListBox;
            if (_list != null)
            {
                _list.SelectionChanged += OnListSelectionChanged;
                _list.PreviewMouseLeftButtonDown += OnListMouseDown;
                _list.PreviewMouseLeftButtonUp += OnListMouseUp;
            }

            _popup = GetTemplateChild("PART_Popup") as Popup;
            _popupBorder = GetTemplateChild("PART_PopupBorder") as Border;

            SizeChanged -= OnControlSizeChanged;
            SizeChanged += OnControlSizeChanged;
            LostKeyboardFocus -= OnControlLostKeyboardFocus;
            LostKeyboardFocus += OnControlLostKeyboardFocus;
            UpdatePopupGeometry();

            RefreshSuggestions(Text ?? string.Empty, openDropDown: false);
        }

        private void OnControlSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdatePopupGeometry();
        }

        /// <summary>焦点移出控件（点到别处、切到其他窗口）时收起浮层。</summary>
        private void OnControlLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (!IsDropDownOpen) return;
            // 点击候选项时焦点可能先离开输入框，延后一拍确认焦点是否真的离开了整个控件。
            Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                if (!IsDropDownOpen) return;
                if (IsKeyboardFocusWithin) return;
                if (_popup?.Child != null && _popup.Child.IsKeyboardFocusWithin) return;
                IsDropDownOpen = false;
            }));
        }

        private void OnControlLoaded(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            if (window == null) return;
            window.Deactivated -= OnHostDeactivated;
            window.Deactivated += OnHostDeactivated;
        }

        private void OnHostDeactivated(object? sender, EventArgs e)
        {
            IsDropDownOpen = false;
        }

        private void SyncInputFromText(string text)
        {
            if (_input == null || _input.Text == text) return;
            _syncing = true;
            _input.Text = text;
            _input.CaretIndex = text.Length;
            _syncing = false;
        }

        private void OnInputTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_syncing) return;
            string text = _input?.Text ?? string.Empty;
            Text = text;
            RefreshSuggestions(text, openDropDown: true);
            TextEdited?.Invoke(this, text);
        }

        private void OnInputGotFocus(object sender, RoutedEventArgs e)
        {
            // MinimumPrefixLength=0 时，聚焦即展示全部候选项（对应 antd 的「聚焦展开」）。
            // 延后到本次鼠标事件处理完再展开，否则 Popup 会被紧随其后的 mouse-up 判为「点击外部」而立刻关闭。
            if (MinimumPrefixLength > 0) return;
            Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
            {
                if (_input == null || !_input.IsKeyboardFocusWithin) return;
                RefreshSuggestions(_input.Text ?? Text ?? string.Empty, openDropDown: true);
            }));
        }

        private void OnInputPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Down || e.Key == Key.Up)
            {
                if (!IsDropDownOpen) return;
                int count = _list?.Items.Count ?? 0;
                if (count == 0) return;
                int next = _list == null ? -1 : _list.SelectedIndex + (e.Key == Key.Down ? 1 : -1);
                next = Math.Max(0, Math.Min(count - 1, next));
                if (_list != null) _list.SelectedIndex = next;
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Enter)
            {
                string value = _list?.SelectedItem?.ToString() ?? _input?.Text ?? Text ?? string.Empty;
                Commit(value);
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Escape)
            {
                IsDropDownOpen = false;
                e.Handled = true;
            }
        }

        private void OnListMouseDown(object sender, MouseButtonEventArgs e)
        {
            DependencyObject? node = e.OriginalSource as DependencyObject;
            while (node != null && node is not ListBoxItem)
            {
                node = VisualTreeHelper.GetParent(node);
            }
            if (node is ListBoxItem item && item.DataContext != null)
            {
                Commit(item.DataContext.ToString() ?? string.Empty);
                e.Handled = true;
            }
        }

        private void OnListMouseUp(object sender, MouseButtonEventArgs e)
        {
            DependencyObject? node = e.OriginalSource as DependencyObject;
            while (node != null && node is not ListBoxItem)
            {
                node = VisualTreeHelper.GetParent(node);
            }
            if (node is ListBoxItem item && item.DataContext != null)
            {
                Commit(item.DataContext.ToString() ?? string.Empty);
                e.Handled = true;
            }
        }

        private void OnListSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_syncing || _list?.SelectedItem == null) return;
            Commit(_list.SelectedItem.ToString() ?? string.Empty);
        }

        private void Commit(string value)
        {
            _syncing = true;
            Text = value;
            if (_input != null)
            {
                _input.Text = value;
                _input.CaretIndex = value.Length;
            }
            _syncing = false;

            IsDropDownOpen = false;
            if (_list != null) _list.SelectedIndex = -1;
            RefreshSuggestions(value, openDropDown: false);
            Committed?.Invoke(this, value);
        }

        private void RefreshSuggestions(string text, bool openDropDown)
        {
            if (_list == null) return;

            var all = new List<object>();
            if (Options is IEnumerable options)
            {
                foreach (object item in options)
                {
                    all.Add(item);
                }
            }

            string query = text?.Trim() ?? string.Empty;
            List<object> matched;
            if (query.Length < Math.Max(0, MinimumPrefixLength))
            {
                matched = all;
            }
            else
            {
                matched = all
                    .Where(item =>
                    {
                        string value = item?.ToString() ?? string.Empty;
                        return FilterMode == AntAutoCompleteFilter.StartsWith
                            ? value.StartsWith(query, StringComparison.CurrentCultureIgnoreCase)
                            : value.Contains(query, StringComparison.CurrentCultureIgnoreCase);
                    })
                    .ToList();
            }

            _syncing = true;
            _list.ItemsSource = matched.Take(Math.Max(1, MaxSuggestions)).ToList();
            _list.SelectedIndex = -1;
            _syncing = false;

            if (openDropDown)
            {
                UpdatePopupGeometry();
                IsDropDownOpen = _list.Items.Count > 0;
            }
            else if (IsDropDownOpen && _list.Items.Count == 0)
            {
                IsDropDownOpen = false;
            }
        }
    }
}
