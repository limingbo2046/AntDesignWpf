using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>漫游引导步骤：标题、描述与目标元素<para>English: WPF implementation of the antd Tour Step component.</para></summary>
    public class AntTourStep
    {
        public AntTourStep(string title, string description, FrameworkElement target)
        {
            Title = title;
            Description = description;
            Target = target;
        }
        /// <summary>标题。<para>English: Gets or sets the Title value.</para></summary>

        public string Title { get; }
        /// <summary>描述文字。<para>English: Gets or sets the Description value.</para></summary>
        public string Description { get; }
        /// <summary>获取或设置 Target。<para>English: Gets or sets the Target value.</para></summary>
        public FrameworkElement Target { get; }
        /// <summary>该步的封面内容（antd cover），显示在标题上方。</summary>
        public object? Cover { get; set; }
        /// <summary>该步的浮层位置；为空时默认下/上交替。</summary>
        public PlacementMode? Placement { get; set; }
        /// <summary>获取或设置 NextText。<para>English: Gets or sets the NextText value.</para></summary>
        public string? NextText { get; set; }
        /// <summary>获取或设置 PrevText。<para>English: Gets or sets the PrevText value.</para></summary>
        public string? PrevText { get; set; }
        /// <summary>获取或设置 CloseText。<para>English: Gets or sets the CloseText value.</para></summary>
        public string? CloseText { get; set; }
    }

    /// <summary>antd Tour：分步引导，遮罩挖空目标区域，浮层提供上一步/下一步/关闭。<para>English: WPF implementation of the antd Tour component.</para></summary>
    public class AntTour : Control
    {
        public static readonly DependencyProperty StepsProperty = DependencyProperty.Register(
            nameof(Steps), typeof(IEnumerable), typeof(AntTour),
            new FrameworkPropertyMetadata(null, OnStepsChanged));

        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen), typeof(bool), typeof(AntTour),
            new FrameworkPropertyMetadata(false, OnIsOpenChanged));

        public static readonly DependencyProperty CurrentProperty = DependencyProperty.Register(
            nameof(Current), typeof(int), typeof(AntTour),
            new FrameworkPropertyMetadata(0, OnCurrentChanged));

        public static readonly DependencyProperty ShowMaskProperty = DependencyProperty.Register(
            nameof(ShowMask), typeof(bool), typeof(AntTour), new FrameworkPropertyMetadata(true));

        public static readonly DependencyProperty ShowIndicatorProperty = DependencyProperty.Register(
            nameof(ShowIndicator), typeof(bool), typeof(AntTour), new FrameworkPropertyMetadata(true));

        public static readonly DependencyProperty ShowArrowProperty = DependencyProperty.Register(
            nameof(ShowArrow), typeof(bool), typeof(AntTour), new FrameworkPropertyMetadata(true));

        /// <summary>是否显示遮罩（antd mask）。</summary>
        public bool ShowMask { get => (bool)GetValue(ShowMaskProperty); set => SetValue(ShowMaskProperty, value); }
        /// <summary>是否显示步骤指示（antd indicator）。</summary>
        public bool ShowIndicator { get => (bool)GetValue(ShowIndicatorProperty); set => SetValue(ShowIndicatorProperty, value); }
        /// <summary>是否显示气泡箭头（antd arrow）。</summary>
        public bool ShowArrow { get => (bool)GetValue(ShowArrowProperty); set => SetValue(ShowArrowProperty, value); }

        /// <summary>步骤切换（antd onChange）。</summary>
        public event EventHandler<int>? StepChanged;
        /// <summary>关闭（antd onClose）。</summary>
        public event EventHandler? Closed;
        /// <summary>最后一步点完成（antd onFinish）。</summary>
        public event EventHandler? Finished;


        private readonly List<AntTourStep> _steps = new();
        private Popup? _popup;
        private TextBlock? _title;
        private TextBlock? _description;
        private TextBlock? _index;
        private Button? _prev;
        private Button? _next;
        private TourMaskAdorner? _mask;
        private AdornerLayer? _layer;
        /// <summary>步骤集合。<para>English: Gets or sets the Steps value.</para></summary>

        public IEnumerable? Steps
        {
            get => (IEnumerable?)GetValue(StepsProperty);
            set => SetValue(StepsProperty, value);
        }
        /// <summary>是否打开。<para>English: Gets or sets the IsOpen value.</para></summary>

        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }
        /// <summary>当前步骤索引。<para>English: Gets or sets the Current value.</para></summary>

        public int Current
        {
            get => (int)GetValue(CurrentProperty);
            set => SetValue(CurrentProperty, value);
        }

        public AntTour()
        {
            Unloaded += (_, _) => Hide();
        }

        private static void OnStepsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var tour = (AntTour)d;
            tour._steps.Clear();
            if (e.NewValue is IEnumerable items)
            {
                foreach (object item in items)
                {
                    if (item is AntTourStep step) tour._steps.Add(step);
                }
            }
            if (tour.IsOpen) tour.ShowCurrent();
        }

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var tour = (AntTour)d;
            if ((bool)e.NewValue) tour.ShowCurrent();
            else tour.Hide();
        }

        private static void OnCurrentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var tour = (AntTour)d;
            if (tour.IsOpen) tour.ShowCurrent();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _popup = GetTemplateChild("PART_Popup") as Popup;
            _title = GetTemplateChild("PART_Title") as TextBlock;
            _description = GetTemplateChild("PART_Description") as TextBlock;
            _index = GetTemplateChild("PART_Index") as TextBlock;
            _prev = GetTemplateChild("PART_Prev") as Button;
            _next = GetTemplateChild("PART_Next") as Button;
            _close = GetTemplateChild("PART_Close") as Button;
            _coverHost = GetTemplateChild("PART_Cover") as ContentPresenter;
            _arrow = GetTemplateChild("PART_Arrow") as FrameworkElement;

            if (_prev != null) _prev.Click += (_, _) => { if (Current > 0) Current--; };
            if (_next != null) _next.Click += (_, _) =>
            {
                if (Current < _steps.Count - 1) Current++;
                else
                {
                    Finished?.Invoke(this, EventArgs.Empty);
                    IsOpen = false;
                }
            };
            if (_close != null) _close.Click += (_, _) => IsOpen = false;
            ApplyVisibility();
        }

        private ContentPresenter? _coverHost;
        private FrameworkElement? _arrow;
        private Button? _close;

        private void ApplyVisibility()
        {
            if (_index != null) _index.Visibility = ShowIndicator ? Visibility.Visible : Visibility.Collapsed;
            if (_arrow != null) _arrow.Visibility = ShowArrow ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ApplyArrowSide(PlacementMode placement)
        {
            if (_arrow == null) return;
            var above = placement == PlacementMode.Top;
            _arrow.HorizontalAlignment = HorizontalAlignment.Center;
            _arrow.VerticalAlignment = above ? VerticalAlignment.Bottom : VerticalAlignment.Top;
            _arrow.Margin = above ? new Thickness(0, 0, 0, -5) : new Thickness(0, -5, 0, 0);
        }

        private void ShowCurrent()
        {
            ApplyVisibility();
            if (_popup == null || _steps.Count == 0) return;
            Current = Math.Max(0, Math.Min(Current, _steps.Count - 1));
            AntTourStep step = _steps[Current];

            if (_title != null) _title.Text = step.Title;
            if (_description != null) _description.Text = step.Description;
            if (_index != null) _index.Text = $"{Current + 1} / {_steps.Count}";
            if (_prev != null)
            {
                _prev.IsEnabled = Current > 0;
                _prev.Content = step.PrevText ?? "上一步";
            }
            if (_next != null)
            {
                _next.Content = Current == _steps.Count - 1 ? "完成" : (step.NextText ?? "下一步");
            }
            if (_coverHost != null)
            {
                _coverHost.Content = step.Cover;
                _coverHost.Visibility = step.Cover == null ? Visibility.Collapsed : Visibility.Visible;
            }
            if (_close != null) _close.Content = step.CloseText ?? "关闭";
            if (_arrow != null && !ShowArrow) _arrow.Visibility = Visibility.Collapsed;

            if (ShowMask) AttachMask(step.Target);
            else DetachMask();

            _popup.PlacementTarget = step.Target;
            var placement = step.Placement ?? (Current % 2 == 0 ? PlacementMode.Bottom : PlacementMode.Top);
            _popup.Placement = placement;
            ApplyArrowSide(placement);
            _popup.IsOpen = true;
            StepChanged?.Invoke(this, Current);
        }

        private void AttachMask(FrameworkElement target)
        {
            if (_layer != null && _mask != null)
            {
                _layer.Remove(_mask);
                _mask = null;
            }

            _layer = AdornerLayer.GetAdornerLayer(target);
            if (_layer == null)
            {
                var window = Window.GetWindow(this);
                if (window?.Content is FrameworkElement root)
                {
                    _layer = AdornerLayer.GetAdornerLayer(root);
                }
            }
            if (_layer == null) return;

            FrameworkElement surface = Window.GetWindow(this)?.Content as FrameworkElement ?? target;
            _mask = new TourMaskAdorner(surface, target);
            _layer.Add(_mask);
        }

        private void DetachMask()
        {
            if (_layer != null && _mask != null)
            {
                _layer.Remove(_mask);
                _mask = null;
            }
        }

        private void Hide()
        {
            if (_popup != null) _popup.IsOpen = false;
            DetachMask();
            _layer = null;
            Closed?.Invoke(this, EventArgs.Empty);
        }
    }

    internal sealed class TourMaskAdorner : Adorner
    {
        private readonly FrameworkElement _target;

        public TourMaskAdorner(FrameworkElement adornedElement, FrameworkElement target) : base(adornedElement)
        {
            _target = target;
            IsHitTestVisible = true;
        }

        protected override void OnRender(DrawingContext dc)
        {
            if (AdornedElement is not FrameworkElement root || !_target.IsVisible) return;

            var size = new Rect(0, 0, root.ActualWidth, root.ActualHeight);
            Rect hole = _target.TransformToAncestor(root).TransformBounds(new Rect(0, 0, _target.ActualWidth, _target.ActualHeight));
            hole.Inflate(6, 6);

            Brush dim = new SolidColorBrush(Color.FromArgb(0x78, 0, 0, 0));
            dim.Freeze();
            dc.DrawRectangle(dim, null, new Rect(0, 0, size.Width, hole.Top));
            dc.DrawRectangle(dim, null, new Rect(0, hole.Bottom, size.Width, Math.Max(0, size.Height - hole.Bottom)));
            dc.DrawRectangle(dim, null, new Rect(0, hole.Top, Math.Max(0, hole.Left), Math.Max(0, hole.Height)));
            dc.DrawRectangle(dim, null, new Rect(hole.Right, hole.Top, Math.Max(0, size.Width - hole.Right), Math.Max(0, hole.Height)));

            var pen = new Pen(new SolidColorBrush(Color.FromRgb(0x16, 0x77, 0xFF)), 2);
            pen.Freeze();
            dc.DrawRoundedRectangle(null, pen, hole, 6, 6);
        }
    }
}
