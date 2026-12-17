using System;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace AntDesign.Wpf
{
    /// <summary>
    /// 自绘控件的通用无障碍对等体（AutomationPeer）。
    /// <para>自绘控件（滚动条、进度环、仪表、图表、标签、统计数值）本身没有原生 UIA 语义，
    /// 读屏软件只能看到「Custom」。这里按控件语义给出 ControlType、Name 与 Value，
    /// 名字优先取 <see cref="AutomationProperties.NameProperty"/>，其次取 Title / Content / 文本属性。</para>
    /// <para>English: A shared AutomationPeer for the custom-drawn controls, so screen readers get a
    /// meaningful control type, name and value instead of the generic "custom" node.</para>
    /// </summary>
    public class AntAutomationPeer : FrameworkElementAutomationPeer
    {
        public AntAutomationPeer(FrameworkElement owner) : base(owner)
        {
        }

        protected override string GetClassNameCore() => Owner.GetType().Name;

        protected override AutomationControlType GetAutomationControlTypeCore() =>
            Owner is FrameworkElement element ? AntAccessibility.ResolveControlType(element) : AutomationControlType.Custom;

        protected override string GetNameCore()
        {
            var name = AutomationProperties.GetName(Owner);
            if (!string.IsNullOrWhiteSpace(name)) return name;
            var described = Owner is FrameworkElement element ? AntAccessibility.DescribeName(element) : string.Empty;
            return string.IsNullOrWhiteSpace(described) ? base.GetNameCore() : described;
        }

        protected override string GetHelpTextCore()
        {
            var help = AutomationProperties.GetHelpText(Owner);
            return string.IsNullOrWhiteSpace(help) ? base.GetHelpTextCore() : help;
        }

        protected override string GetAutomationIdCore()
        {
            var id = AutomationProperties.GetAutomationId(Owner);
            return string.IsNullOrWhiteSpace(id) ? base.GetAutomationIdCore() : id;
        }

        protected override bool IsControlElementCore() => true;

        protected override bool IsContentElementCore() => true;

        protected override bool IsEnabledCore() => Owner.IsEnabled;
    }

    /// <summary>
    /// 无障碍辅助：把控件语义翻译成 UIA 的 ControlType 与可读名称。
    /// <para>English: Maps control semantics to UIA control types and readable names.</para>
    /// </summary>
    public static class AntAccessibility
    {
        /// <summary>按控件类型推断 UIA 控件类型。</summary>
        public static AutomationControlType ResolveControlType(FrameworkElement owner)
        {
            switch (owner)
            {
                case AntGauge:
                case AntProgressRing:
                case AntProgress:
                    return AutomationControlType.ProgressBar;
                case AntTag:
                case AntStatistic:
                case AntIcon:
                    return AutomationControlType.Text;
                case AntLineChart:
                case AntAreaChart:
                case AntColumnChart:
                case AntBarChart:
                case AntPieChart:
                case AntScatterChart:
                case AntRadarChart:
                case AntFunnelChart:
                case AntHeatmap:
                case AntBoxPlot:
                case AntViolinPlot:
                case AntStockChart:
                    return AutomationControlType.Image;
                case Control control:
                    return control.IsTabStop ? AutomationControlType.Button : AutomationControlType.Custom;
                default:
                    return AutomationControlType.Custom;
            }
        }

        /// <summary>
        /// 生成控件的可读名称：AutomationProperties.Name → Title / Content / Text / Icon → 值。
        /// <para>English: Builds a readable name from AutomationProperties.Name, then Title / Content / Text / Icon / Value.</para>
        /// </summary>
        public static string DescribeName(FrameworkElement owner)
        {
            if (owner == null) return string.Empty;

            var type = owner.GetType();
            var parts = new System.Collections.Generic.List<string>();

            foreach (var propertyName in new[] { "Title", "Text", "Content", "Icon", "Header" })
            {
                var value = ReadMember(owner, type, propertyName);
                if (value == null) continue;
                var text = Convert.ToString(value, CultureInfo.CurrentCulture);
                if (!string.IsNullOrWhiteSpace(text) && !parts.Contains(text)) parts.Add(text);
            }

            var numeric = ReadMember(owner, type, "Value") ?? ReadMember(owner, type, "Percent");
            if (numeric is double d && !double.IsNaN(d))
            {
                parts.Add(d.ToString("0.##", CultureInfo.CurrentCulture) + (owner is AntGauge || owner is AntProgress || owner is AntProgressRing ? "%" : string.Empty));
            }

            if (parts.Count == 0) return string.Empty;
            return string.Join(" ", parts);
        }

        private static object? ReadMember(object instance, Type type, string name)
        {
            var property = type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
            if (property == null || !property.CanRead) return null;
            try
            {
                return property.GetValue(instance);
            }
            catch
            {
                return null;
            }
        }
    }
}
