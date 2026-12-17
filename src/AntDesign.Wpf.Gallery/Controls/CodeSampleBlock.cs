using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AntDesign.Wpf.Gallery.Controls
{
    /// <summary>Gallery 组件演示页底部的只读代码示例块，支持选中与一键复制。</summary>
    public sealed class CodeSampleBlock : UserControl
    {
        public static readonly DependencyProperty CodeProperty = DependencyProperty.Register(
            nameof(Code), typeof(string), typeof(CodeSampleBlock),
            new PropertyMetadata(string.Empty, OnCodeChanged));

        public static readonly DependencyProperty LanguageProperty = DependencyProperty.Register(
            nameof(Language), typeof(string), typeof(CodeSampleBlock),
            new PropertyMetadata("C#", OnLanguageChanged));

        private readonly TextBox _codeText;
        private readonly Button _copyButton;
        private readonly TextBlock _label;

        public CodeSampleBlock()
        {
            _label = new TextBlock
            {
                Text = "代码示例 · C#",
                FontSize = 11,
                VerticalAlignment = VerticalAlignment.Center
            };
            var label = _label;
            label.SetResourceReference(TextBlock.ForegroundProperty, "AntTextTertiaryBrush");
            DockPanel.SetDock(label, Dock.Left);

            _copyButton = new Button
            {
                Content = "复制",
                FontSize = 11,
                Height = 24,
                Padding = new Thickness(8, 0, 8, 0),
                MinWidth = 0,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };
            _copyButton.Click += OnCopyClick;
            DockPanel.SetDock(_copyButton, Dock.Right);

            var header = new DockPanel
            {
                LastChildFill = false,
                Margin = new Thickness(0, 0, 0, 6)
            };
            header.Children.Add(label);
            header.Children.Add(_copyButton);

            _codeText = new TextBox
            {
                IsReadOnly = true,
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = true,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent,
                Padding = new Thickness(0),
                MinHeight = 0,
                MaxHeight = 260,
                IsTabStop = false,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Cursor = System.Windows.Input.Cursors.IBeam
            };
            _codeText.SetResourceReference(TextBox.ForegroundProperty, "AntTextSecondaryBrush");

            var body = new StackPanel();
            body.Children.Add(header);
            body.Children.Add(_codeText);

            var border = new Border
            {
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(12, 10, 12, 10),
                Margin = new Thickness(0, 14, 0, 0),
                Child = body
            };
            border.SetResourceReference(Border.BackgroundProperty, "AntFillQuaternaryBrush");

            Content = border;
        }

        /// <summary>展示的代码文本。</summary>
        public string Code
        {
            get => (string)GetValue(CodeProperty);
            set => SetValue(CodeProperty, value);
        }

        /// <summary>语言标签，用于表头显示（C# / XAML）。</summary>
        public string Language
        {
            get => (string)GetValue(LanguageProperty);
            set => SetValue(LanguageProperty, value);
        }

        private static void OnLanguageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var block = (CodeSampleBlock)d;
            if (block._label != null)
            {
                var language = string.IsNullOrWhiteSpace((string)e.NewValue) ? "C#" : (string)e.NewValue;
                block._label.Text = $"代码示例 · {language}";
            }
        }

        private static void OnCodeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var block = (CodeSampleBlock)d;
            if (block._codeText != null)
            {
                block._codeText.Text = (string)e.NewValue ?? string.Empty;
            }
        }

        private void OnCopyClick(object sender, RoutedEventArgs e)
        {
            try
            {
                Clipboard.SetText(Code ?? string.Empty);
                _copyButton.Content = "已复制";
            }
            catch
            {
                _copyButton.Content = "复制失败";
            }
        }
    }
}
