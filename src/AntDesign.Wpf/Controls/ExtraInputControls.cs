using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;

namespace AntDesign.Wpf
{
    /// <summary>已选择的文件，供 Upload 列表展示。<para>English: WPF implementation of the antd Upload File component.</para></summary>
    public class AntUploadFile
    {
        public AntUploadFile(string fullPath)
        {
            FullPath = fullPath;
            Name = Path.GetFileName(fullPath);
            try
            {
                Size = new FileInfo(fullPath).Length;
            }
            catch
            {
                Size = 0;
            }

            SizeText = FormatSize(Size);
        }
        /// <summary>获取或设置 Name。<para>English: Gets or sets the Name value.</para></summary>

        public string Name { get; }
        /// <summary>获取或设置 FullPath。<para>English: Gets or sets the FullPath value.</para></summary>
        public string FullPath { get; }
        /// <summary>尺寸。<para>English: Gets or sets the Size value.</para></summary>
        public long Size { get; }
        /// <summary>获取或设置 SizeText。<para>English: Gets or sets the SizeText value.</para></summary>
        public string SizeText { get; }

        private static string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:0.0} KB";
            return $"{bytes / (1024.0 * 1024.0):0.0} MB";
        }
    }

    /// <summary>antd Upload：点击或拖拽选择文件，列表可移除。<para>English: WPF implementation of the antd Upload component.</para></summary>
    public class AntUpload : Control
    {
        private FrameworkElement? _drop;

        public AntUpload()
        {
            AllowDrop = true;
            RemoveFileCommand = new DelegateCommand(p =>
            {
                if (p is AntUploadFile file) Files.Remove(file);
            });
        }

        static AntUpload()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(AntUpload),
                new FrameworkPropertyMetadata(typeof(AntUpload)));
        }
        /// <summary>获取或设置 Files。<para>English: Gets or sets the Files value.</para></summary>

        public ObservableCollection<AntUploadFile> Files { get; } = new();
        /// <summary>获取或设置 RemoveFileCommand。<para>English: Gets or sets the RemoveFileCommand value.</para></summary>

        public ICommand RemoveFileCommand { get; }

        public event EventHandler? FilesSelected;

        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
            nameof(Text), typeof(string), typeof(AntUpload),
            new PropertyMetadata("点击或拖拽文件到此区域选择"));

        public static readonly DependencyProperty HintProperty = DependencyProperty.Register(
            nameof(Hint), typeof(string), typeof(AntUpload),
            new PropertyMetadata("支持单个或批量选择，文件仅加入列表，不会自动上传"));

        public static readonly DependencyProperty MultipleProperty = DependencyProperty.Register(
            nameof(Multiple), typeof(bool), typeof(AntUpload), new PropertyMetadata(true));

        public static readonly DependencyProperty FilterProperty = DependencyProperty.Register(
            nameof(Filter), typeof(string), typeof(AntUpload), new PropertyMetadata("所有文件|*.*"));

        private static readonly DependencyPropertyKey IsDragOverPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(IsDragOver), typeof(bool), typeof(AntUpload), new PropertyMetadata(false));
        public static readonly DependencyProperty IsDragOverProperty = IsDragOverPropertyKey.DependencyProperty;
        /// <summary>文本。<para>English: Gets or sets the Text value.</para></summary>

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }
        /// <summary>辅助说明。<para>English: Gets or sets the Hint value.</para></summary>

        public string Hint
        {
            get => (string)GetValue(HintProperty);
            set => SetValue(HintProperty, value);
        }
        /// <summary>是否多选。<para>English: Gets or sets the Multiple value.</para></summary>

        public bool Multiple
        {
            get => (bool)GetValue(MultipleProperty);
            set => SetValue(MultipleProperty, value);
        }
        /// <summary>过滤方式。<para>English: Gets or sets the Filter value.</para></summary>

        public string Filter
        {
            get => (string)GetValue(FilterProperty);
            set => SetValue(FilterProperty, value);
        }

        public bool IsDragOver => (bool)GetValue(IsDragOverProperty);

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_drop != null) _drop.PreviewMouseLeftButtonUp -= OnDropAreaClick;
            _drop = GetTemplateChild("PART_Drop") as FrameworkElement;
            if (_drop != null) _drop.PreviewMouseLeftButtonUp += OnDropAreaClick;
        }

        public void Clear() => Files.Clear();

        private void OnDropAreaClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            var dialog = new OpenFileDialog
            {
                Multiselect = Multiple,
                Filter = string.IsNullOrWhiteSpace(Filter) ? "所有文件|*.*" : Filter
            };

            if (dialog.ShowDialog() == true)
            {
                AddFiles(dialog.FileNames);
            }
        }

        protected override void OnDragOver(DragEventArgs e)
        {
            base.OnDragOver(e);
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Copy;
                SetValue(IsDragOverPropertyKey, true);
                e.Handled = true;
            }
        }

        protected override void OnDragLeave(DragEventArgs e)
        {
            base.OnDragLeave(e);
            SetValue(IsDragOverPropertyKey, false);
        }

        protected override void OnDrop(DragEventArgs e)
        {
            base.OnDrop(e);
            SetValue(IsDragOverPropertyKey, false);

            if (e.Data.GetData(DataFormats.FileDrop) is string[] paths)
            {
                AddFiles(Multiple ? paths : new[] { paths[0] });
                e.Handled = true;
            }
        }

        private void AddFiles(IEnumerable<string> paths)
        {
            foreach (var path in paths)
            {
                if (!File.Exists(path)) continue;
                if (Files.Any(f => string.Equals(f.FullPath, path, StringComparison.OrdinalIgnoreCase))) continue;
                Files.Add(new AntUploadFile(path));
            }

            FilesSelected?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>antd TimePicker：按分钟步进生成选项，复用 Select 下拉模板。<para>English: WPF implementation of the antd Time Picker component.</para></summary>
    public class AntTimePicker : ComboBox
    {
        private bool _syncing;
        private readonly Dictionary<string, TimeSpan> _lookup = new();

        public AntTimePicker()
        {
            IsEditable = false;
            MaxDropDownHeight = 240;
            SelectionChanged += OnSelectionChangedInternal;
            Loaded += (_, _) => BuildTimes();
        }

        static AntTimePicker()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(AntTimePicker),
                new FrameworkPropertyMetadata(typeof(AntTimePicker)));
        }

        public static readonly DependencyProperty SelectedTimeProperty = DependencyProperty.Register(
            nameof(SelectedTime), typeof(TimeSpan?), typeof(AntTimePicker),
            new FrameworkPropertyMetadata(null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnSelectedTimeChanged));

        public static readonly DependencyProperty MinuteStepProperty = DependencyProperty.Register(
            nameof(MinuteStep), typeof(int), typeof(AntTimePicker),
            new PropertyMetadata(5, OnStepChanged));

        public static readonly DependencyProperty FormatProperty = DependencyProperty.Register(
            nameof(Format), typeof(string), typeof(AntTimePicker),
            new PropertyMetadata("HH:mm", OnStepChanged));
        /// <summary>选中时间。<para>English: Gets or sets the SelectedTime value.</para></summary>

        public TimeSpan? SelectedTime
        {
            get => (TimeSpan?)GetValue(SelectedTimeProperty);
            set => SetValue(SelectedTimeProperty, value);
        }
        /// <summary>获取或设置 MinuteStep。<para>English: Gets or sets the MinuteStep value.</para></summary>

        public int MinuteStep
        {
            get => (int)GetValue(MinuteStepProperty);
            set => SetValue(MinuteStepProperty, value);
        }
        /// <summary>显示格式。<para>English: Gets or sets the Format value.</para></summary>

        public string Format
        {
            get => (string)GetValue(FormatProperty);
            set => SetValue(FormatProperty, value);
        }

        private static void OnSelectedTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (AntTimePicker)d;
            if (picker._syncing) return;

            picker._syncing = true;
            try
            {
                if (e.NewValue is TimeSpan time)
                {
                    picker.BuildTimes();
                    picker.SelectedItem = picker.FormatTime(time);
                }
                else
                {
                    picker.SelectedIndex = -1;
                }
            }
            finally
            {
                picker._syncing = false;
            }
        }

        private static void OnStepChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntTimePicker)d).BuildTimes();

        private void OnSelectionChangedInternal(object sender, SelectionChangedEventArgs e)
        {
            if (_syncing) return;

            if (SelectedItem is string text && _lookup.TryGetValue(text, out var time))
            {
                _syncing = true;
                try
                {
                    SetCurrentValue(SelectedTimeProperty, time);
                }
                finally
                {
                    _syncing = false;
                }
            }
        }

        private void BuildTimes()
        {
            var current = SelectedTime;
            var step = Math.Max(1, Math.Min(60, MinuteStep));
            var format = string.IsNullOrWhiteSpace(Format) ? "HH:mm" : Format;

            _lookup.Clear();
            var items = new List<string>();
            for (var minute = 0; minute < 24 * 60; minute += step)
            {
                var time = TimeSpan.FromMinutes(minute);
                string text;
                try
                {
                    text = DateTime.Today.Add(time).ToString(format, CultureInfo.CurrentCulture);
                }
                catch (FormatException)
                {
                    text = DateTime.Today.Add(time).ToString("HH:mm", CultureInfo.CurrentCulture);
                }

                if (_lookup.ContainsKey(text)) continue;
                _lookup[text] = time;
                items.Add(text);
            }

            _syncing = true;
            try
            {
                ItemsSource = items;
                SelectedItem = current is null ? null : FormatTime(current.Value);
                if (SelectedItem == null && current != null && _lookup.TryGetValue(FormatTime(current.Value), out var matched))
                {
                    SelectedItem = FormatTime(matched);
                }
            }
            finally
            {
                _syncing = false;
            }
        }

        private string FormatTime(TimeSpan time)
        {
            try
            {
                return DateTime.Today.Add(time).ToString(Format, CultureInfo.CurrentCulture);
            }
            catch (FormatException)
            {
                return DateTime.Today.Add(time).ToString("HH:mm", CultureInfo.CurrentCulture);
            }
        }
    }

    internal sealed class DelegateCommand : ICommand
    {
        private readonly Action<object?> _execute;

        public DelegateCommand(Action<object?> execute) => _execute = execute;

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => _execute(parameter);
    }
}
