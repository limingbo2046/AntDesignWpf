using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>antd InputNumber：步进 + 范围约束。<para>English: WPF implementation of the antd Input Number component.</para></summary>
    public class AntInputNumber : Control
    {
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            nameof(Value), typeof(double), typeof(AntInputNumber),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged, CoerceValue));

        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
            nameof(Minimum), typeof(double), typeof(AntInputNumber), new FrameworkPropertyMetadata(double.MinValue, FrameworkPropertyMetadataOptions.None, OnValueChanged));

        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
            nameof(Maximum), typeof(double), typeof(AntInputNumber), new FrameworkPropertyMetadata(double.MaxValue, FrameworkPropertyMetadataOptions.None, OnValueChanged));

        public static readonly DependencyProperty StepProperty = DependencyProperty.Register(
            nameof(Step), typeof(double), typeof(AntInputNumber), new FrameworkPropertyMetadata(1.0));

        public static readonly DependencyProperty DecimalPlacesProperty = DependencyProperty.Register(
            nameof(DecimalPlaces), typeof(int), typeof(AntInputNumber), new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.None, OnValueChanged));

        public static readonly DependencyProperty PrecisionProperty = DependencyProperty.Register(
            nameof(Precision), typeof(int), typeof(AntInputNumber), new FrameworkPropertyMetadata(-1, OnValueChanged));

        public static readonly DependencyProperty FormatterProperty = DependencyProperty.Register(
            nameof(Formatter), typeof(Func<double, string>), typeof(AntInputNumber), new FrameworkPropertyMetadata(null, OnValueChanged));

        public static readonly DependencyProperty ParserProperty = DependencyProperty.Register(
            nameof(Parser), typeof(Func<string, double>), typeof(AntInputNumber), new FrameworkPropertyMetadata(null));
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>

        public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
        /// <summary>最小值。<para>English: Gets or sets the Minimum value.</para></summary>
        public double Minimum { get => (double)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
        /// <summary>最大值。<para>English: Gets or sets the Maximum value.</para></summary>
        public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
        /// <summary>步长。<para>English: Gets or sets the Step value.</para></summary>
        public double Step { get => (double)GetValue(StepProperty); set => SetValue(StepProperty, value); }
        /// <summary>获取或设置 DecimalPlaces。<para>English: Gets or sets the DecimalPlaces value.</para></summary>
        public int DecimalPlaces { get => (int)GetValue(DecimalPlacesProperty); set => SetValue(DecimalPlacesProperty, value); }
        /// <summary>数值精度。<para>English: Gets or sets the Precision value.</para></summary>
        public int Precision { get => (int)GetValue(PrecisionProperty); set => SetValue(PrecisionProperty, value); }
        public Func<double, string>? Formatter { get => (Func<double, string>?)GetValue(FormatterProperty); set => SetValue(FormatterProperty, value); }
        public Func<string, double>? Parser { get => (Func<string, double>?)GetValue(ParserProperty); set => SetValue(ParserProperty, value); }

        private TextBox? _textBox;
        private Button? _upButton;
        private Button? _downButton;
        private DispatcherTimer? _repeatTimer;
        private bool _updating;

        private static object CoerceValue(DependencyObject d, object baseValue)
        {
            var c = (AntInputNumber)d;
            double v = (double)baseValue;
            if (v < c.Minimum) v = c.Minimum;
            if (v > c.Maximum) v = c.Maximum;
            return v;
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntInputNumber)d).UpdateText();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            StopRepeat();
            _textBox = GetTemplateChild("PART_Text") as TextBox;
            if (_textBox != null)
            {
                _textBox.LostFocus += (_, _) => Commit(_textBox.Text);
                _textBox.KeyDown += (_, args) =>
                {
                    if (args.Key == Key.Enter) Commit(_textBox.Text);
                    else if (args.Key == Key.Up) { StepBy(Step); args.Handled = true; }
                    else if (args.Key == Key.Down) { StepBy(-Step); args.Handled = true; }
                };
            }

            _upButton = GetTemplateChild("PART_Up") as Button;
            _downButton = GetTemplateChild("PART_Down") as Button;
            HookStep(_upButton, 1);
            HookStep(_downButton, -1);
            UpdateText();
            UpdateStepState();
        }

        private void HookStep(Button? button, int direction)
        {
            if (button == null) return;
            button.PreviewMouseDown += (_, args) =>
            {
                StepBy(direction * Step);
                button.CaptureMouse();
                StartRepeat(button, direction);
                args.Handled = true;
            };
            button.PreviewMouseUp += (_, _) =>
            {
                StopRepeat();
                button.ReleaseMouseCapture();
            };
            button.LostMouseCapture += (_, _) => StopRepeat();
            button.Unloaded += (_, _) => StopRepeat();
        }

        private void StartRepeat(Button button, int direction)
        {
            StopRepeat();
            _repeatTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
            _repeatTimer.Tick += (_, _) =>
            {
                _repeatTimer!.Interval = TimeSpan.FromMilliseconds(90);
                StepBy(direction * Step);
            };
            _repeatTimer.Start();
        }

        private void StopRepeat()
        {
            if (_repeatTimer == null) return;
            _repeatTimer.Stop();
            _repeatTimer = null;
        }

        private void StepBy(double delta)
        {
            Value += delta;
            UpdateStepState();
        }

        private void UpdateStepState()
        {
            if (_upButton != null) _upButton.IsEnabled = Value < Maximum;
            if (_downButton != null) _downButton.IsEnabled = Value > Minimum;
        }

        private void Commit(string text)
        {
            if (Parser != null) Value = Parser(text);
            else if (double.TryParse(text, out double v)) Value = v;
            else UpdateText();
        }

        private void UpdateText()
        {
            if (_textBox == null || _updating) return;
            _updating = true;
            int places = Precision >= 0 ? Precision : Math.Max(0, DecimalPlaces);
            _textBox.Text = Formatter?.Invoke(Value) ?? Value.ToString("F" + places);
            _updating = false;
            UpdateStepState();
        }
    }

    /// <summary>antd Rate：星级评分。<para>English: WPF implementation of the antd Rate component.</para></summary>
    public class AntRate : Control
    {
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            nameof(Value), typeof(double), typeof(AntRate),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged));

        public static readonly DependencyProperty CountProperty = DependencyProperty.Register(
            nameof(Count), typeof(int), typeof(AntRate), new FrameworkPropertyMetadata(5, FrameworkPropertyMetadataOptions.None, OnLayoutChanged));

        public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register(
            nameof(IsReadOnly), typeof(bool), typeof(AntRate), new FrameworkPropertyMetadata(false));
        /// <summary>当前值。<para>English: Gets or sets the Value value.</para></summary>

        public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
        /// <summary>数量。<para>English: Gets or sets the Count value.</para></summary>
        public int Count { get => (int)GetValue(CountProperty); set => SetValue(CountProperty, value); }
        /// <summary>获取或设置 IsReadOnly。<para>English: Gets or sets the IsReadOnly value.</para></summary>
        public bool IsReadOnly { get => (bool)GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }

        private StackPanel? _panel;
        private readonly List<TextBlock> _stars = new List<TextBlock>();

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntRate)d).UpdateStars();
        }

        private static void OnLayoutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((AntRate)d).Build();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _panel = GetTemplateChild("PART_Stars") as StackPanel;
            Build();
        }

        private void Build()
        {
            if (_panel == null) return;
            _panel.Children.Clear();
            _stars.Clear();
            for (int i = 0; i < Count; i++)
            {
                var star = new TextBlock
                {
                    Text = "☆",
                    FontSize = 20,
                    FontFamily = new FontFamily("Segoe UI Symbol"),
                    Foreground = (Brush)FindResource("AntTextDisabledBrush"),
                    Margin = new Thickness(0, 0, 6, 0),
                    Cursor = IsReadOnly ? Cursors.Arrow : Cursors.Hand,
                    Tag = i + 1
                };
                if (!IsReadOnly)
                {
                    star.MouseLeftButtonDown += (s, _) =>
                    {
                        Value = (int)((TextBlock)s).Tag!;
                    };
                }
                _panel.Children.Add(star);
                _stars.Add(star);
            }
            UpdateStars();
        }

        private void UpdateStars()
        {
            if (_stars.Count == 0) return;
            Brush filled = (Brush)FindResource("AntWarningBrush");
            Brush empty = (Brush)FindResource("AntTextDisabledBrush");
            for (int i = 0; i < _stars.Count; i++)
            {
                bool on = i < Value;
                _stars[i].Text = on ? "★" : "☆";
                _stars[i].Foreground = on ? filled : empty;
            }
        }
    }

    /// <summary>antd Form.Item 校验状态色。</summary>
    public static class FormValidation
    {
        public static bool IsValid(string? value, bool required)
            => !required || !string.IsNullOrWhiteSpace(value);
    }
}
