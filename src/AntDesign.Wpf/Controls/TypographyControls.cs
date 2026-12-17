using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>antd Typography 的文本语义色。</summary>
    public enum TextType
    {
        Default,
        Secondary,
        Success,
        Warning,
        Danger,
    }

    /// <summary>
    /// antd Typography.Text / Paragraph：语义色、粗斜体、下划线与删除线、
    /// code / keyboard / mark 三种装饰、可复制、可编辑、单行与多行省略。
    /// <para>English: WPF implementation of the antd Text component.</para></summary>
    public class AntText : Control
    {
        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
            nameof(Text), typeof(string), typeof(AntText), new FrameworkPropertyMetadata(string.Empty, OnContentChanged));

        public static readonly DependencyProperty TypeProperty = DependencyProperty.Register(
            nameof(Type), typeof(TextType), typeof(AntText), new FrameworkPropertyMetadata(TextType.Default));

        public static readonly DependencyProperty IsStrongProperty = DependencyProperty.Register(
            nameof(IsStrong), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsItalicProperty = DependencyProperty.Register(
            nameof(IsItalic), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsUnderlineProperty = DependencyProperty.Register(
            nameof(IsUnderline), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsStrikethroughProperty = DependencyProperty.Register(
            nameof(IsStrikethrough), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsDisabledProperty = DependencyProperty.Register(
            nameof(IsDisabled), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsCodeProperty = DependencyProperty.Register(
            nameof(IsCode), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsKeyboardProperty = DependencyProperty.Register(
            nameof(IsKeyboard), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsMarkProperty = DependencyProperty.Register(
            nameof(IsMark), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsCopyableProperty = DependencyProperty.Register(
            nameof(IsCopyable), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsEditableProperty = DependencyProperty.Register(
            nameof(IsEditable), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsEllipsisProperty = DependencyProperty.Register(
            nameof(IsEllipsis), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty MaxRowsProperty = DependencyProperty.Register(
            nameof(MaxRows), typeof(int), typeof(AntText), new FrameworkPropertyMetadata(0, OnContentChanged));

        public static readonly DependencyProperty IsExpandableProperty = DependencyProperty.Register(
            nameof(IsExpandable), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register(
            nameof(IsExpanded), typeof(bool), typeof(AntText), new FrameworkPropertyMetadata(false, OnContentChanged));
        /// <summary>文本。<para>English: Gets or sets the Text value.</para></summary>

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }
        /// <summary>类型。<para>English: Gets or sets the Type value.</para></summary>

        public TextType Type
        {
            get => (TextType)GetValue(TypeProperty);
            set => SetValue(TypeProperty, value);
        }
        /// <summary>是否加粗。<para>English: Gets or sets the IsStrong value.</para></summary>

        public bool IsStrong
        {
            get => (bool)GetValue(IsStrongProperty);
            set => SetValue(IsStrongProperty, value);
        }
        /// <summary>是否斜体。<para>English: Gets or sets the IsItalic value.</para></summary>

        public bool IsItalic
        {
            get => (bool)GetValue(IsItalicProperty);
            set => SetValue(IsItalicProperty, value);
        }
        /// <summary>是否下划线。<para>English: Gets or sets the IsUnderline value.</para></summary>

        public bool IsUnderline
        {
            get => (bool)GetValue(IsUnderlineProperty);
            set => SetValue(IsUnderlineProperty, value);
        }
        /// <summary>是否删除线。<para>English: Gets or sets the IsStrikethrough value.</para></summary>

        public bool IsStrikethrough
        {
            get => (bool)GetValue(IsStrikethroughProperty);
            set => SetValue(IsStrikethroughProperty, value);
        }
        /// <summary>是否禁用。<para>English: Gets or sets the IsDisabled value.</para></summary>

        public bool IsDisabled
        {
            get => (bool)GetValue(IsDisabledProperty);
            set => SetValue(IsDisabledProperty, value);
        }
        /// <summary>获取或设置 IsCode。<para>English: Gets or sets the IsCode value.</para></summary>

        public bool IsCode
        {
            get => (bool)GetValue(IsCodeProperty);
            set => SetValue(IsCodeProperty, value);
        }
        /// <summary>获取或设置 IsKeyboard。<para>English: Gets or sets the IsKeyboard value.</para></summary>

        public bool IsKeyboard
        {
            get => (bool)GetValue(IsKeyboardProperty);
            set => SetValue(IsKeyboardProperty, value);
        }
        /// <summary>获取或设置 IsMark。<para>English: Gets or sets the IsMark value.</para></summary>

        public bool IsMark
        {
            get => (bool)GetValue(IsMarkProperty);
            set => SetValue(IsMarkProperty, value);
        }
        /// <summary>获取或设置 IsCopyable。<para>English: Gets or sets the IsCopyable value.</para></summary>

        public bool IsCopyable
        {
            get => (bool)GetValue(IsCopyableProperty);
            set => SetValue(IsCopyableProperty, value);
        }
        /// <summary>获取或设置 IsEditable。<para>English: Gets or sets the IsEditable value.</para></summary>

        public bool IsEditable
        {
            get => (bool)GetValue(IsEditableProperty);
            set => SetValue(IsEditableProperty, value);
        }

        /// <summary>单行省略（TextTrimming）。段落用 MaxRows 做多行收起。</summary>
        public bool IsEllipsis
        {
            get => (bool)GetValue(IsEllipsisProperty);
            set => SetValue(IsEllipsisProperty, value);
        }

        /// <summary>最多显示几行，0 表示不限；超出后显示「展开」。</summary>
        public int MaxRows
        {
            get => (int)GetValue(MaxRowsProperty);
            set => SetValue(MaxRowsProperty, value);
        }
        /// <summary>获取或设置 IsExpandable。<para>English: Gets or sets the IsExpandable value.</para></summary>

        public bool IsExpandable
        {
            get => (bool)GetValue(IsExpandableProperty);
            set => SetValue(IsExpandableProperty, value);
        }
        /// <summary>是否展开。<para>English: Gets or sets the IsExpanded value.</para></summary>

        public bool IsExpanded
        {
            get => (bool)GetValue(IsExpandedProperty);
            set => SetValue(IsExpandedProperty, value);
        }

        private TextBlock? _host;
        private Border? _decor;
        private TextBox? _editor;
        private Button? _copyButton;
        private Button? _editButton;
        private Button? _expandButton;
        private bool _copied;
        private string _displayKey = string.Empty;
        private bool _editing;

        public AntText()
        {
            Focusable = false;
                    LayoutUpdated += (_, _) =>
            {
                if (_host == null) return;
                UpdateDisplayText();
            };
}

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _host = GetTemplateChild("TextHost") as TextBlock;
            _decor = GetTemplateChild("Decor") as Border;
            _editor = GetTemplateChild("Editor") as TextBox;
            _copyButton = GetTemplateChild("CopyButton") as Button;
            _editButton = GetTemplateChild("EditButton") as Button;
            _expandButton = GetTemplateChild("ExpandButton") as Button;

            if (_copyButton != null)
            {
                _copyButton.Click += (_, _) => CopyToClipboard();
            }

            if (_editButton != null)
            {
                _editButton.Click += (_, _) => BeginEdit();
            }

            if (_editor != null)
            {
                _editor.KeyDown += (_, e) =>
                {
                    if (e.Key == Key.Enter) EndEdit(true);
                    else if (e.Key == Key.Escape) EndEdit(false);
                };
                _editor.LostFocus += (_, _) => EndEdit(true);
            }

            if (_expandButton != null)
            {
                _expandButton.Click += (_, _) => IsExpanded = !IsExpanded;
            }

            if (_host != null)
            {
                _host.SizeChanged += (_, _) => UpdateDisplayText();
            }

            ApplyLayoutState();
        }

        public static readonly DependencyProperty DisplayTextProperty = DependencyProperty.Register(
            nameof(DisplayText), typeof(string), typeof(AntText), new FrameworkPropertyMetadata(string.Empty));

        /// <summary>实际显示文本；限行时是截断后的串，展开后回到完整文本。</summary>
        public string DisplayText
        {
            get => (string)GetValue(DisplayTextProperty);
            private set => SetValue(DisplayTextProperty, value);
        }

        private void UpdateDisplayText()
        {
            var full = Text ?? string.Empty;
            var rows = MaxRows;
            if (rows <= 0 || IsExpanded || full.Length == 0 || _host == null)
            {
                DisplayText = full;
                return;
            }

            var width = _host.ActualWidth;
            if (width < 4) width = ActualWidth;
            if (width < 4)
            {
                DisplayText = full;
                return;
            }

            var key = $"{width:F1}|{rows}|{IsExpanded}|{full.Length}|{FontSize}";
            if (key == _displayKey) return;
            _displayKey = key;

            var typeface = new Typeface(FontFamily, FontStyle, FontWeight, FontStretch);
            var dpi = VisualTreeHelper.GetDpi(this);
            var lineHeight = FontSize * 1.42;
            double limit = rows * lineHeight;

            double Measure(string s)
            {
                var ft = new FormattedText(s, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                    typeface, FontSize, Brushes.Black, dpi.PixelsPerDip)
                {
                    MaxTextWidth = width * 0.78,
                };
                return ft.Height;
            }

            if (Measure(full) <= limit)
            {
                DisplayText = full;
                return;
            }

            var lo = 1;
            var hi = full.Length;
            while (lo < hi)
            {
                var mid = (lo + hi + 1) / 2;
                if (Measure(full.Substring(0, mid) + "…") <= limit) lo = mid;
                else hi = mid - 1;
            }

            DisplayText = full.Substring(0, lo).TrimEnd() + "…";
        }
        private void CopyToClipboard()
        {
            if (string.IsNullOrEmpty(Text)) return;
            try
            {
                Clipboard.SetText(Text);
                _copied = true;
                if (_copyButton != null) _copyButton.Content = "CheckOutlined";
                var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1.2) };
                timer.Tick += (_, _) =>
                {
                    timer.Stop();
                    _copied = false;
                    if (_copyButton != null) _copyButton.Content = "CopyOutlined";
                };
                timer.Start();
            }
            catch
            {
                // 剪贴板被占用时静默失败，不弹错
            }
        }

        private void BeginEdit()
        {
            if (_editor == null) return;
            _editing = true;
            _editor.Text = Text;
            ApplyLayoutState();
            _editor.Focus();
            _editor.SelectAll();
        }

        private void EndEdit(bool commit)
        {
            if (_editor == null || !_editing) return;
            _editing = false;
            if (commit) Text = _editor.Text;
            ApplyLayoutState();
        }

        private static void OnContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as AntText)?.ApplyLayoutState();
        }

        private void ApplyLayoutState()
        {
            if (_host == null) return;

            _host.Visibility = _editing ? Visibility.Collapsed : Visibility.Visible;
            if (_decor != null) _decor.Visibility = _editing ? Visibility.Collapsed : Visibility.Visible;
            if (_editor != null)
            {
                _editor.Visibility = _editing ? Visibility.Visible : Visibility.Collapsed;
                if (_editing) _editor.Width = Math.Max(120, ActualWidth);
            }

            var rows = MaxRows;
            if (_decor != null)
            {
                _decor.ClearValue(FrameworkElement.HeightProperty);
                _decor.ClipToBounds = false;
            }
            if (_host != null)
            {
                _host.ClearValue(FrameworkElement.HeightProperty);
                _host.ClearValue(FrameworkElement.MaxHeightProperty);
                _host.ClipToBounds = false;
                _host.VerticalAlignment = VerticalAlignment.Center;
            }
            UpdateDisplayText();

            if (_expandButton != null)
            {
                _expandButton.Visibility = (IsExpandable && rows > 0 && !IsExpanded) ? Visibility.Visible : Visibility.Collapsed;
            }

            if (_copyButton != null && !_copied)
            {
                _copyButton.Content = "CopyOutlined";
            }
        }
    }

    /// <summary>antd Typography.Link：主色、hover 下划线。<para>English: WPF implementation of the antd Link component.</para></summary>
    public class AntLink : AntText
    {
        public AntLink()
        {
            Cursor = Cursors.Hand;
        }
    }
}




















