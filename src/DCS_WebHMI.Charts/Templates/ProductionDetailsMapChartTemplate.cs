using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using WebHMI.API.Charts.Models;

namespace WebHMI.API.Charts.Templates
{
    public class ProductionDetailsMapChartTemplate : ChartTemplate
    {
        [JsonProperty("grid")]
        public GridDefinition Grid { get; set; }
        [JsonProperty("xAxis")]
        public XAxisDefinition XAxis { get; set; }
        [JsonProperty("yAxis")]
        public YAxisDefinition YAxis { get; set; }
        [JsonProperty("visualMap")]
        public VisualMapDefinition VisualMap { get; set; }
        [JsonProperty("series")]
        public List<SeriesDefinition> Series { get; set; }

        protected ProductionDetailsMapChartTemplate()
        {
            Grid = new GridDefinition()
            {
                Top = 0,
                Bottom = 0,
                Left = 0,
                Right = 0
            };

            XAxis = new XAxisDefinition()
            {
                Type = "category",
                BoundaryGap = true,
            };

            YAxis = new YAxisDefinition()
            {
                Type = "category",
                BoundaryGap = true,
            };

            VisualMap = new VisualMapDefinition()
            {
                Show = false,
                Min = -1,
                Max = 1,
                Calculable = true,
                Realtime = false,
                InRange = new RangeDefinition()
                {
                    Color = new string[]
                    {
                        "#313695",
                        "#4575b4",
                        "#74add1",
                        "#abd9e9",
                        "#e0f3f8",
                        "#ffffbf",
                        "#fee090",
                        "#fdae61",
                        "#f46d43",
                        "#d73027",
                        "#a50026"
                    }
                }
            };

            Series = new List<SeriesDefinition>()
            {
                new SeriesDefinition()
                {
                    Name = "Gaussian",
                    Type = "heatmap",
                    Animation = false,
                    Progressive = 2000000,
                    Data = new List<List<float?>>()
                }
            };

            WidthPx = 300;
            HeightPx = 170;
        }

        public ProductionDetailsMapChartTemplate(FlatnessChartRawData chartRawData) : this()
        {
            //Series[0].Data = chartRawData.MeasurementData
            //    .OrderByDescending(m => m.X)
            //    .ThenByDescending(m => m.Y)
            //    .Select(m => new List<float?> { m.X, m.Y, m.Value })
            //    .ToList();

            VisualMap.Max = Series[0].Data.Select(x => x[2]).Max();
            VisualMap.Min = Series[0].Data.Select(x => x[2]).Min();
        }

        public class GridDefinition
        {
            [JsonProperty("top")]
            public int? Top { get; set; }

            [JsonProperty("bottom")]
            public int? Bottom { get; set; }

            [JsonProperty("left")]
            public int? Left { get; set; }

            [JsonProperty("right")]
            public int? Right { get; set; }
        }

        public class AxisLabel
        {
            [JsonProperty("show")]
            public bool? Show { get; set; }
        }

        public class AxisLine
        {
            [JsonProperty("show")]
            public bool? Show { get; set; }

            [JsonProperty("onZero")]
            public bool? OnZero { get; set; }
        }

        public class SplitLine
        {
            [JsonProperty("show")]
            public bool? Show { get; set; }

            [JsonProperty("onZero")]
            public bool? OnZero { get; set; }
        }

        public class AxisTick
        {
            [JsonProperty("show")]
            public bool? Show { get; set; }
        }

        public class ItemStyleDefinition
        {
            [JsonProperty("color")]
            public string Color { get; set; }
        }

        public class MarkArea
        {
            [JsonProperty("itemStyle")]
            public ItemStyleDefinition ItemStyle { get; set; }

            [JsonProperty("data")]
            public List<List<MarkAreaDataPoint>> Data { get; set; }
        }

        public class MarkAreaDataPoint
        {
            [JsonProperty("yAxis")]
            public double? YAxis { get; set; }
        }

        public class Piece
        {
            [JsonProperty("color")]
            public string Color { get; set; }

            [JsonProperty("lte")]
            public double? Lte { get; set; }

            [JsonProperty("gt")]
            public double? Gt { get; set; }
        }

        public class SeriesDefinition
        {
            [JsonProperty("name")]
            public string Name { get; set; }

            [JsonProperty("type")]
            public string Type { get; set; }

            [JsonProperty("smooth")]
            public bool? Smooth { get; set; }

            [JsonProperty("data")]
            public List<List<float?>> Data { get; set; }

            [JsonProperty("markArea")]
            public MarkArea MarkArea { get; set; }

            [JsonProperty("symbol")]
            public string Symbol { get; set; }

            [JsonProperty("progressive")]
            public int? Progressive { get; set; }

            [JsonProperty("animation")]
            public bool? Animation { get; set; }
        }

        public class VisualMapDefinition
        {
            [JsonProperty("show")]
            public bool? Show { get; set; }

            [JsonProperty("dimension")]
            public int? Dimension { get; set; }

            [JsonProperty("pieces")]
            public List<Piece> Pieces { get; set; }

            [JsonProperty("min")]
            public double? Min { get; set; }

            [JsonProperty("max")]
            public double? Max { get; set; }

            [JsonProperty("calculable")]
            public bool? Calculable { get; set; }

            [JsonProperty("realtime")]
            public bool? Realtime { get; set; }

            [JsonProperty("inRange")]
            public RangeDefinition InRange { get; set; }
        }

        public class XAxisDefinition
        {
            [JsonProperty("type")]
            public string Type { get; set; }

            [JsonProperty("boundaryGap")]
            public bool? BoundaryGap { get; set; }

            [JsonProperty("axisLabel")]
            public AxisLabel AxisLabel { get; set; }

            [JsonProperty("axisTick")]
            public AxisTick AxisTick { get; set; }

            [JsonProperty("data")]
            public List<double> Data { get; set; }
        }

        public class YAxisDefinition
        {
            [JsonProperty("type")]
            public string Type { get; set; }

            [JsonProperty("boundaryGap")]
            public bool? BoundaryGap { get; set; }

            [JsonProperty("min")]
            public double? Min { get; set; }

            [JsonProperty("max")]
            public double? Max { get; set; }

            [JsonProperty("data")]
            public List<double> Data { get; set; }

            [JsonProperty("axisLabel")]
            public AxisLabel AxisLabel { get; set; }

            [JsonProperty("axisTick")]
            public AxisTick AxisTick { get; set; }

            [JsonProperty("axisLine")]
            public AxisLine AxisLine { get; set; }

            [JsonProperty("splitLine")]
            public SplitLine SplitLine { get; set; }

        }

        public class RangeDefinition
        {
            [JsonProperty("color")]
            public string[] Color { get; set; }
        }
    }
}
