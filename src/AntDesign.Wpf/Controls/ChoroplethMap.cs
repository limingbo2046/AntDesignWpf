using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;

namespace AntDesign.Wpf
{
    /// <summary>
    /// 面量地图（对标 Ant Design Charts 的 ChoroplethMap / AreaMap）：把 GeoJSON 的 Polygon / MultiPolygon
    /// 画成按数值着色的色块，可选区域名标注与色阶图例。GeoJSON 由调用方提供（离线解析，无第三方依赖）。
    /// <para>English: Choropleth (area) map — GeoJSON polygons filled by a value scale, with optional
    /// labels and a gradient legend. GeoJSON is parsed offline, no third-party dependencies.</para>
    /// </summary>
    public sealed class AntChoroplethMap : FrameworkElement
    {
        private static DependencyProperty Reg<T>(string name, T def)
            => DependencyProperty.Register(name, typeof(T), typeof(AntChoroplethMap),
                new FrameworkPropertyMetadata(def, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>GeoJSON 文本，支持 FeatureCollection / Feature / GeometryCollection / 裸 Polygon。</summary>
        public static readonly DependencyProperty GeoJsonProperty = Reg("GeoJson", string.Empty);

        /// <summary>数值数据集合，按 NameField 与 GeoJSON 的 properties.name 匹配。</summary>
        public static readonly DependencyProperty DataProperty = Reg<IEnumerable?>("Data", null);

        /// <summary>区域名字段，默认 name。</summary>
        public static readonly DependencyProperty NameFieldProperty = Reg("NameField", "name");

        /// <summary>数值字段，默认 value。</summary>
        public static readonly DependencyProperty ValueFieldProperty = Reg("ValueField", "value");

        /// <summary>低值颜色。</summary>
        public static readonly DependencyProperty LowColorProperty = Reg("LowColor", "#E6F0FF");

        /// <summary>高值颜色。</summary>
        public static readonly DependencyProperty HighColorProperty = Reg("HighColor", "#1677FF");

        /// <summary>区域描边画刷，默认容器底色。</summary>
        public static readonly DependencyProperty StrokeProperty = Reg<Brush?>("Stroke", null);

        /// <summary>描边粗细（屏幕像素）。</summary>
        public static readonly DependencyProperty StrokeThicknessProperty = Reg("StrokeThickness", 1d);

        /// <summary>是否在区域中心标注名称。</summary>
        public static readonly DependencyProperty ShowLabelProperty = Reg("ShowLabel", true);

        /// <summary>区域屏幕面积小于该值时不标注，避免文字堆叠。</summary>
        public static readonly DependencyProperty LabelMinAreaProperty = Reg("LabelMinArea", 900d);

        /// <summary>数值格式，默认千分位。</summary>
        public static readonly DependencyProperty FormatProperty = Reg("Format", "{0:#,0}");

        /// <summary>地图四周留白。</summary>
        public static readonly DependencyProperty MapPaddingProperty = Reg("MapPadding", 12d);

        /// <summary>是否显示左下角色阶图例。</summary>
        public static readonly DependencyProperty ShowLegendProperty = Reg("ShowLegend", true);

        /// <summary>图例标题（显示在色条右侧）。</summary>
        public static readonly DependencyProperty LegendTitleProperty = Reg("LegendTitle", string.Empty);

        /// <summary>文字画刷。</summary>
        public static readonly DependencyProperty TextBrushProperty = Reg<Brush?>("TextBrush", null);

        public string GeoJson { get => (string)GetValue(GeoJsonProperty); set => SetValue(GeoJsonProperty, value); }

        public IEnumerable? Data { get => (IEnumerable?)GetValue(DataProperty); set => SetValue(DataProperty, value); }

        public string NameField { get => (string)GetValue(NameFieldProperty); set => SetValue(NameFieldProperty, value); }

        public string ValueField { get => (string)GetValue(ValueFieldProperty); set => SetValue(ValueFieldProperty, value); }

        public string LowColor { get => (string)GetValue(LowColorProperty); set => SetValue(LowColorProperty, value); }

        public string HighColor { get => (string)GetValue(HighColorProperty); set => SetValue(HighColorProperty, value); }

        public Brush? Stroke { get => (Brush?)GetValue(StrokeProperty); set => SetValue(StrokeProperty, value); }

        public double StrokeThickness { get => (double)GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }

        public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }

        public double LabelMinArea { get => (double)GetValue(LabelMinAreaProperty); set => SetValue(LabelMinAreaProperty, value); }

        public string Format { get => (string)GetValue(FormatProperty); set => SetValue(FormatProperty, value); }

        public double MapPadding { get => (double)GetValue(MapPaddingProperty); set => SetValue(MapPaddingProperty, value); }

        public bool ShowLegend { get => (bool)GetValue(ShowLegendProperty); set => SetValue(ShowLegendProperty, value); }

        public string LegendTitle { get => (string)GetValue(LegendTitleProperty); set => SetValue(LegendTitleProperty, value); }

        public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }

        public AntChoroplethMap()
        {
            SetResourceReference(TextBrushProperty, "AntTextBrush");
            SetResourceReference(StrokeProperty, "AntBgContainerBrush");
        }

        /// <summary>无障碍：地图按 Image 语义暴露标题。</summary>
        protected override System.Windows.Automation.Peers.AutomationPeer OnCreateAutomationPeer() => new AntAutomationPeer(this);

        private sealed class Region
        {
            public string Name = string.Empty;
            public Geometry? Geometry;
            public Rect Bounds;
            public Point Centroid;
            public double Value = double.NaN;
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 1 || h <= 1) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));

            var regions = Parse(GeoJson);
            if (regions.Count == 0) return;

            var values = ReadValues();
            foreach (var region in regions)
            {
                if (values.TryGetValue(region.Name, out var v)) region.Value = v;
            }

            double min = double.MaxValue, max = double.MinValue;
            foreach (var region in regions)
            {
                if (double.IsNaN(region.Value)) continue;
                min = Math.Min(min, region.Value);
                max = Math.Max(max, region.Value);
            }
            if (min == double.MaxValue) { min = 0; max = 1; }
            if (Math.Abs(max - min) < 1e-9) max = min + 1;

            var union = Rect.Empty;
            foreach (var region in regions) union.Union(region.Bounds);
            if (union.IsEmpty) return;

            double pad = Math.Max(0, MapPadding);
            double legendH = ShowLegend ? 34 : 0;
            double availW = Math.Max(1, w - pad * 2);
            double availH = Math.Max(1, h - pad * 2 - legendH);
            double scale = Math.Min(availW / Math.Max(1, union.Width), availH / Math.Max(1, union.Height));
            if (double.IsNaN(scale) || double.IsInfinity(scale) || scale <= 0) scale = 1;
            double offsetX = pad + (availW - union.Width * scale) / 2 - union.X * scale;
            double offsetY = pad + (availH - union.Height * scale) / 2 - union.Y * scale;

            var low = ParseColor(LowColor, Color.FromRgb(0xE6, 0xF0, 0xFF));
            var high = ParseColor(HighColor, Color.FromRgb(0x16, 0x77, 0xFF));
            var stroke = Stroke ?? Brushes.White;
            var textBrush = TextBrush ?? Brushes.Black;
            var pen = new Pen(stroke, Math.Max(0.4, StrokeThickness / scale));

            dc.PushTransform(new MatrixTransform(scale, 0, 0, scale, offsetX, offsetY));
            foreach (var region in regions)
            {
                if (region.Geometry == null) continue;
                double t = double.IsNaN(region.Value) ? 0 : (region.Value - min) / (max - min);
                var fill = new SolidColorBrush(Lerp(low, high, t));
                fill.Freeze();
                dc.DrawGeometry(fill, pen, region.Geometry);
            }
            dc.Pop();

            if (ShowLabel)
            {
                foreach (var region in regions)
                {
                    if (region.Geometry == null) continue;
                    if (region.Bounds.Width * region.Bounds.Height * scale * scale < LabelMinArea) continue;
                    var point = new Point(region.Centroid.X * scale + offsetX, region.Centroid.Y * scale + offsetY);
                    var label = MakeText(region.Name, 11, textBrush);
                    dc.DrawText(label, new Point(point.X - label.Width / 2, point.Y - label.Height / 2));
                }
            }

            if (ShowLegend) DrawLegend(dc, w, h, min, max, low, high, textBrush);
        }

        private void DrawLegend(DrawingContext dc, double w, double h, double min, double max, Color low, Color high, Brush textBrush)
        {
            double barW = Math.Min(160, Math.Max(80, w * 0.22));
            const double barH = 8;
            const double x = 16;
            double y = h - 12 - barH;
            var brush = new LinearGradientBrush(low, high, new Point(0, 0), new Point(1, 0));
            brush.Freeze();
            dc.DrawRoundedRectangle(brush, null, new Rect(x, y, barW, barH), 4, 4);

            var minText = MakeText(string.Format(CultureInfo.CurrentCulture, Format, min), 10, textBrush);
            var maxText = MakeText(string.Format(CultureInfo.CurrentCulture, Format, max), 10, textBrush);
            dc.DrawText(minText, new Point(x, y - minText.Height - 2));
            dc.DrawText(maxText, new Point(x + barW - maxText.Width, y - maxText.Height - 2));

            if (!string.IsNullOrWhiteSpace(LegendTitle))
            {
                var title = MakeText(LegendTitle, 10, textBrush);
                dc.DrawText(title, new Point(x + barW + 10, y + barH / 2 - title.Height / 2));
            }
        }

        private Dictionary<string, double> ReadValues()
        {
            var map = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            if (Data == null) return map;
            foreach (var item in Data)
            {
                if (item == null) continue;
                var name = Convert.ToString(ChartKit.GetField(item, NameField), CultureInfo.CurrentCulture);
                if (string.IsNullOrEmpty(name)) continue;
                var value = ChartKit.ToDouble(ChartKit.GetField(item, ValueField));
                if (!double.IsNaN(value)) map[name] = value;
            }
            return map;
        }

        private static List<Region> Parse(string geoJson)
        {
            var regions = new List<Region>();
            if (string.IsNullOrWhiteSpace(geoJson)) return regions;
            try
            {
                using var document = JsonDocument.Parse(geoJson);
                ParseNode(document.RootElement, null, regions);
            }
            catch (JsonException)
            {
                return regions;
            }

            var result = new List<Region>();
            foreach (var region in regions)
            {
                if (region.Geometry == null) continue;
                region.Bounds = region.Geometry.Bounds;
                if (region.Bounds.IsEmpty) continue;
                region.Centroid = new Point(region.Bounds.X + region.Bounds.Width / 2, region.Bounds.Y + region.Bounds.Height / 2);
                region.Geometry.Freeze();
                result.Add(region);
            }
            return result;
        }

        private static void ParseNode(JsonElement element, string? name, List<Region> regions)
        {
            if (element.ValueKind != JsonValueKind.Object) return;

            if (element.TryGetProperty("type", out var typeElement) && typeElement.ValueKind == JsonValueKind.String)
            {
                var type = typeElement.GetString();
                switch (type)
                {
                    case "FeatureCollection":
                        if (element.TryGetProperty("features", out var features) && features.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var feature in features.EnumerateArray()) ParseNode(feature, null, regions);
                        }
                        return;

                    case "Feature":
                        var featureName = name;
                        if (element.TryGetProperty("properties", out var properties) && properties.ValueKind == JsonValueKind.Object)
                        {
                            var property = properties.EnumerateObject().FirstOrDefault(p =>
                                p.Name.Equals("name", StringComparison.OrdinalIgnoreCase) ||
                                p.Name.Equals("NAME", StringComparison.OrdinalIgnoreCase) ||
                                p.Name.Equals("区域", StringComparison.OrdinalIgnoreCase));
                            featureName = property.Value.ValueKind != JsonValueKind.Undefined
                                ? property.Value.ToString()
                                : properties.EnumerateObject().FirstOrDefault().Value.ToString();
                        }
                        if (element.TryGetProperty("geometry", out var geometry)) ParseNode(geometry, featureName, regions);
                        return;

                    case "GeometryCollection":
                        if (element.TryGetProperty("geometries", out var geometries) && geometries.ValueKind == JsonValueKind.Array)
                        {
                            var group = new GeometryGroup { FillRule = FillRule.EvenOdd };
                            foreach (var item in geometries.EnumerateArray())
                            {
                                var sub = ParseGeometry(item);
                                if (sub != null) group.Children.Add(sub);
                            }
                            if (group.Children.Count > 0) regions.Add(new Region { Name = name ?? string.Empty, Geometry = group });
                        }
                        return;

                    case "Polygon":
                    case "MultiPolygon":
                        var parsed = ParseGeometry(element);
                        if (parsed != null) regions.Add(new Region { Name = name ?? string.Empty, Geometry = parsed });
                        return;
                }
            }

            if (element.TryGetProperty("name", out var nameElement)) name ??= nameElement.ToString();
            if (element.TryGetProperty("geometry", out var childGeometry)) ParseNode(childGeometry, name, regions);
        }

        private static Geometry? ParseGeometry(JsonElement element)
        {
            if (element.ValueKind != JsonValueKind.Object) return null;
            var type = element.TryGetProperty("type", out var typeElement) ? typeElement.GetString() : null;
            if (type == null || !element.TryGetProperty("coordinates", out var coordinates)) return null;

            var group = new GeometryGroup { FillRule = FillRule.EvenOdd };
            if (type == "Polygon")
            {
                var polygon = ParsePolygon(coordinates);
                if (polygon != null) group.Children.Add(polygon);
            }
            else if (type == "MultiPolygon")
            {
                foreach (var item in coordinates.EnumerateArray())
                {
                    var polygon = ParsePolygon(item);
                    if (polygon != null) group.Children.Add(polygon);
                }
            }
            else
            {
                return null;
            }

            return group.Children.Count == 0 ? null : group;
        }

        private static PathGeometry? ParsePolygon(JsonElement rings)
        {
            if (rings.ValueKind != JsonValueKind.Array) return null;
            var path = new PathGeometry { FillRule = FillRule.EvenOdd };
            var added = false;
            foreach (var ring in rings.EnumerateArray())
            {
                if (ring.ValueKind != JsonValueKind.Array) continue;
                var figure = new PathFigure { IsClosed = true, IsFilled = true };
                var first = true;
                foreach (var point in ring.EnumerateArray())
                {
                    if (point.ValueKind != JsonValueKind.Array) continue;
                    var coords = point.EnumerateArray().ToArray();
                    if (coords.Length < 2) continue;
                    var x = coords[0].GetDouble();
                    // 屏幕 y 轴向下、经纬度 y 轴向上，翻转后绘制
                    var y = -coords[1].GetDouble();
                    var pt = new Point(x, y);
                    if (first)
                    {
                        figure.StartPoint = pt;
                        first = false;
                    }
                    else
                    {
                        figure.Segments.Add(new LineSegment(pt, true));
                    }
                }
                if (!first)
                {
                    path.Figures.Add(figure);
                    added = true;
                }
            }
            return added ? path : null;
        }

        private FormattedText MakeText(string text, double size, Brush brush) =>
            new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface("Microsoft YaHei UI"), size, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);

        private static Color ParseColor(string text, Color fallback)
        {
            try
            {
                return ColorConverter.ConvertFromString(text) is Color color ? color : fallback;
            }
            catch (FormatException)
            {
                return fallback;
            }
        }

        private static Color Lerp(Color from, Color to, double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return Color.FromRgb(
                (byte)Math.Round(from.R + (to.R - from.R) * t),
                (byte)Math.Round(from.G + (to.G - from.G) * t),
                (byte)Math.Round(from.B + (to.B - from.B) * t));
        }
    }
}
