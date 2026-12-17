using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace AntDesign.Wpf
{
    /// <summary>
    /// 动图组件：Source 指向 GIF 时按帧播放，其它图片按静态图显示。
    /// WPF 自带的 Image 只画第一帧，这里用 DispatcherTimer 驱动帧切换，
    /// 离开可视区自动停止，避免后台空转。
    /// <para>English: WPF implementation of the antd Gif Image component.</para></summary>
    public class AntGifImage : Control
    {
        public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
            nameof(Source), typeof(ImageSource), typeof(AntGifImage),
            new FrameworkPropertyMetadata(null, OnSourceChanged));

        public static readonly DependencyProperty StretchProperty = DependencyProperty.Register(
            nameof(Stretch), typeof(Stretch), typeof(AntGifImage), new FrameworkPropertyMetadata(Stretch.Uniform));

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            nameof(CornerRadius), typeof(CornerRadius), typeof(AntGifImage), new FrameworkPropertyMetadata(new CornerRadius(6)));

        public static readonly DependencyProperty AutoPlayProperty = DependencyProperty.Register(
            nameof(AutoPlay), typeof(bool), typeof(AntGifImage), new FrameworkPropertyMetadata(true));

        public static readonly DependencyProperty IsPlayingProperty = DependencyProperty.Register(
            nameof(IsPlaying), typeof(bool), typeof(AntGifImage),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsPlayingChanged));

        /// <summary>循环次数，0 表示无限循环。</summary>
        public static readonly DependencyProperty RepeatCountProperty = DependencyProperty.Register(
            nameof(RepeatCount), typeof(int), typeof(AntGifImage), new FrameworkPropertyMetadata(0));

        private static readonly DependencyPropertyKey CurrentFramePropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(CurrentFrame), typeof(ImageSource), typeof(AntGifImage), new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty CurrentFrameProperty = CurrentFramePropertyKey.DependencyProperty;

        /// <summary>图片来源：.gif 会逐帧播放，其它格式按静态图显示。</summary>
        public ImageSource? Source { get => (ImageSource?)GetValue(SourceProperty); set => SetValue(SourceProperty, value); }
        /// <summary>拉伸方式。<para>English: Gets or sets the Stretch value.</para></summary>
        public Stretch Stretch { get => (Stretch)GetValue(StretchProperty); set => SetValue(StretchProperty, value); }
        /// <summary>圆角。<para>English: Gets or sets the CornerRadius value.</para></summary>
        public CornerRadius CornerRadius { get => (CornerRadius)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
        /// <summary>加载完成后是否自动播放。</summary>
        public bool AutoPlay { get => (bool)GetValue(AutoPlayProperty); set => SetValue(AutoPlayProperty, value); }
        /// <summary>当前是否在播放，双向绑定；可随时暂停 / 继续。</summary>
        public bool IsPlaying { get => (bool)GetValue(IsPlayingProperty); set => SetValue(IsPlayingProperty, value); }
        /// <summary>获取或设置 RepeatCount。<para>English: Gets or sets the RepeatCount value.</para></summary>
        public int RepeatCount { get => (int)GetValue(RepeatCountProperty); set => SetValue(RepeatCountProperty, value); }
        /// <summary>当前显示的一帧，供模板绑定。</summary>
        public ImageSource? CurrentFrame => (ImageSource?)GetValue(CurrentFrameProperty);

        /// <summary>总帧数；非 GIF 时为 1。</summary>
        public int FrameCount { get; private set; } = 1;
        /// <summary>当前帧序号（从 0 开始）。</summary>
        public int CurrentFrameIndex { get; private set; }

        /// <summary>帧切换时触发，参数为新的帧序号。</summary>
        public event EventHandler<int>? FrameChanged;

        private BitmapSource[] _frames = Array.Empty<BitmapSource>();
        private TimeSpan[] _delays = Array.Empty<TimeSpan>();
        private DispatcherTimer? _timer;
        private int _loops;

        public AntGifImage()
        {
            Unloaded += (_, _) => StopTimer();
            IsVisibleChanged += OnIsVisibleChanged;
            Loaded += (_, _) =>
            {
                if (IsPlaying && _frames.Length > 1) StartTimer();
            };
        }

        /// <summary>从头播放。</summary>
        public void Restart()
        {
            _loops = 0;
            if (_frames.Length == 0) return;
            ShowFrame(0);
            if (IsPlaying) StartTimer();
        }

        public void Play() => SetCurrentValue(IsPlayingProperty, true);

        public void Pause() => SetCurrentValue(IsPlayingProperty, false);

        private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((AntGifImage)d).Reload();

        private static void OnIsPlayingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (AntGifImage)d;
            if ((bool)e.NewValue) control.TryStart();
            else control.StopTimer();
        }

        /// <summary>重新解析来源：GIF 拆帧，其它格式直接当静态图。</summary>
        private void Reload()
        {
            StopTimer();
            _loops = 0;
            _frames = Array.Empty<BitmapSource>();
            _delays = Array.Empty<TimeSpan>();
            FrameCount = 1;
            CurrentFrameIndex = 0;

            var source = Source;
            if (source == null)
            {
                SetValue(CurrentFramePropertyKey, null);
                return;
            }

            // 已经由代码用 GifBitmapDecoder 解好的帧，直接复用
            if (source is BitmapFrame frame && frame.Decoder is GifBitmapDecoder gifDecoder && Adopt(gifDecoder))
            {
                ShowFrame(0);
                BeginAutoPlay();
                return;
            }

            if (TryDecodeGif(source))
            {
                ShowFrame(0);
                BeginAutoPlay();
                return;
            }

            // 非 GIF 或解码失败：静态显示
            SetCurrentValue(IsPlayingProperty, false);
            SetValue(CurrentFramePropertyKey, source);
            FrameChanged?.Invoke(this, 0);
        }

        private bool TryDecodeGif(ImageSource source)
        {
            if (source is not BitmapImage bitmap || bitmap.UriSource is not { } uri) return false;

            string path = uri.IsAbsoluteUri ? uri.AbsolutePath : uri.OriginalString;
            if (!path.EndsWith(".gif", StringComparison.OrdinalIgnoreCase)) return false;

            try
            {
                if (uri.IsFile)
                {
                    using var stream = File.OpenRead(uri.LocalPath);
                    return Adopt(new GifBitmapDecoder(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad));
                }

                if (Application.GetResourceStream(uri) is { } resource)
                {
                    using var stream = resource.Stream;
                    return Adopt(new GifBitmapDecoder(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad));
                }

                return Adopt(new GifBitmapDecoder(uri, BitmapCreateOptions.None, BitmapCacheOption.OnLoad));
            }
            catch
            {
                return false;
            }
        }

        /// <summary>把解码器的帧与逐帧延迟收进数组；单帧 GIF 不按动图处理。</summary>
        private bool Adopt(GifBitmapDecoder decoder)
        {
            var frames = decoder.Frames;
            if (frames.Count <= 1) return false;

            var images = new BitmapSource[frames.Count];
            var delays = new TimeSpan[frames.Count];
            for (int i = 0; i < frames.Count; i++)
            {
                var frame = frames[i];
                images[i] = frame;
                delays[i] = ReadDelay(frame);
            }

            _frames = images;
            _delays = delays;
            FrameCount = frames.Count;
            return true;
        }

        /// <summary>GIF 帧延迟以 1/100 秒存储；0 或 1 按浏览器习惯当 100ms。</summary>
        private static TimeSpan ReadDelay(BitmapFrame frame)
        {
            try
            {
                if (frame.Metadata is BitmapMetadata metadata && metadata.GetQuery("/grctlext/Delay") is { } raw)
                {
                    int centiseconds = Convert.ToInt32(raw);
                    if (centiseconds <= 1) centiseconds = 10;
                    return TimeSpan.FromMilliseconds(centiseconds * 10d);
                }
            }
            catch
            {
                // 元数据缺失或格式异常时退回默认帧率
            }
            return TimeSpan.FromMilliseconds(100);
        }

        private void ShowFrame(int index)
        {
            if (index < 0 || index >= _frames.Length) return;
            CurrentFrameIndex = index;
            SetValue(CurrentFramePropertyKey, _frames[index]);
            FrameChanged?.Invoke(this, index);
        }

        private void TryStart()
        {
            if (!IsVisible || _frames.Length <= 1) return;
            StartTimer();
        }

        /// <summary>AutoPlay 决定加载后是否直接播放；关闭时保持停在首帧。</summary>
        private void BeginAutoPlay()
        {
            if (!AutoPlay)
            {
                StopTimer();
                SetCurrentValue(IsPlayingProperty, false);
                return;
            }

            SetCurrentValue(IsPlayingProperty, true);
            TryStart();
        }

        private void StartTimer()
        {
            if (_frames.Length <= 1) return;
            _timer ??= new DispatcherTimer(DispatcherPriority.Render);
            _timer.Stop();
            _timer.Interval = _delays[CurrentFrameIndex];
            _timer.Tick -= OnTick;
            _timer.Tick += OnTick;
            _timer.Start();
        }

        private void StopTimer()
        {
            _timer?.Stop();
        }

        private void OnTick(object? sender, EventArgs e)
        {
            if (_frames.Length == 0) return;

            int next = CurrentFrameIndex + 1;
            if (next >= _frames.Length)
            {
                _loops++;
                if (RepeatCount > 0 && _loops >= RepeatCount)
                {
                    // 播到指定次数后停在最后一帧，并同步 IsPlaying
                    StopTimer();
                    SetCurrentValue(IsPlayingProperty, false);
                    return;
                }
                next = 0;
            }

            ShowFrame(next);
            if (_timer != null) _timer.Interval = _delays[next];
        }

        private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue)
            {
                if (IsPlaying && _frames.Length > 1) StartTimer();
            }
            else
            {
                StopTimer();
            }
        }
    }
}
