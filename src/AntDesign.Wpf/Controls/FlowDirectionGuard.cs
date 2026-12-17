using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>
    /// RTL 镜像保护：自绘控件（<c>OnRender</c> + <c>DrawingContext</c>）在 <see cref="FlowDirection.RightToLeft"/> 下会被
    /// WPF 整体镜像，导致刻度、数值与标题全部倒置。这里把这些控件的 <see cref="FlowDirection"/> 固定为
    /// <see cref="FlowDirection.LeftToRight"/>：控件内部按 LTR 坐标绘制，父容器依旧按 RTL 排列位置。
    /// <para>English: Guards custom-drawn controls against WPF's RTL mirroring. Controls that paint in <c>OnRender</c>
    /// are pinned to left-to-right so their text and ticks stay readable, while the parent container still lays them
    /// out right-to-left.</para>
    /// </summary>
    internal static class AntFlowDirectionGuard
    {
        private static readonly HashSet<Type> Guarded = new();

        /// <summary>模块加载时登记：所有自绘控件在 Loaded 时自动解除镜像。</summary>
        [ModuleInitializer]
        internal static void Initialize()
        {
            foreach (var type in typeof(AntFlowDirectionGuard).Assembly.GetTypes())
            {
                if (IsGuardedType(type)) Guarded.Add(type);
            }

            // 挂在 FrameworkElement 上的类处理器会向下继承，一次注册即可覆盖全部派生控件
            EventManager.RegisterClassHandler(typeof(FrameworkElement), FrameworkElement.LoadedEvent,
                new RoutedEventHandler(OnLoaded));
        }

        /// <summary>把整棵视觉树里的自绘控件切回 LTR（窗口切到 RTL 后调用，处理已经加载过的控件）。</summary>
        internal static void DisableMirroring(DependencyObject root)
        {
            if (root is FrameworkElement fe && Guarded.Contains(fe.GetType()) && fe.FlowDirection != FlowDirection.LeftToRight)
            {
                fe.FlowDirection = FlowDirection.LeftToRight;
            }

            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                DisableMirroring(VisualTreeHelper.GetChild(root, i));
            }
        }

        private static void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement element) return;

            if (Guarded.Contains(element.GetType()))
            {
                if (element.FlowDirection != FlowDirection.LeftToRight) element.FlowDirection = FlowDirection.LeftToRight;
                return;
            }

            // 窗口（含 XAML 里直接写 FlowDirection="RightToLeft" 的情况）加载完成后整棵树兜一遍
            if (element is Window window)
            {
                window.Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (window.FlowDirection == FlowDirection.RightToLeft) DisableMirroring(window);
                }), System.Windows.Threading.DispatcherPriority.Loaded);
            }
        }

        private static bool IsGuardedType(Type type)
        {
            if (!type.IsClass || type.IsAbstract || type.IsGenericTypeDefinition) return false;
            if (!typeof(FrameworkElement).IsAssignableFrom(type)) return false;
            if (type.GetMethod("OnRender", BindingFlags.Instance | BindingFlags.NonPublic)?.DeclaringType != type) return false;

            // 带子元素布局职责的基类交给 WPF 原生 RTL：表格、面板、内容控件、装饰器
            return !typeof(Panel).IsAssignableFrom(type)
                   && !typeof(Decorator).IsAssignableFrom(type)
                   && !typeof(ItemsControl).IsAssignableFrom(type)
                   && !typeof(ContentControl).IsAssignableFrom(type)
                   && !typeof(DataGrid).IsAssignableFrom(type)
                   && !typeof(Window).IsAssignableFrom(type);
        }
    }
}
