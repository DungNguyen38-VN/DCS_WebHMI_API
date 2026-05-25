using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WebHMI.API.Charts.Models;

namespace WebHMI.API.Charts.Templates
{
    public class ProductionDetailsLineChartTemplate : ChartTemplate
    {
        [JsonProperty("grid")]
        public GridDefinition Grid { get; set; }
        [JsonProperty("xAxis")]
        public XAxisDefinition XAxis { get; set; }
        [JsonProperty("yAxis")]
        public YAxisDefinition YAxis { get; set; }
        [JsonProperty("series")]
        public List<SeriesDefinition> Series { get; set; }
        [JsonProperty("graphic")]
        public List<GraphicDefinition> Graphic { get; set; }

        protected ProductionDetailsLineChartTemplate()
        {
            Grid = new GridDefinition() // margin
            {
                Left = "10%",
                Right = "5%",
                Top = "5%",
                Bottom = "5%",
                ContainLabel = true,
            };

            XAxis = new XAxisDefinition()
            {
                Type = "value",
                AxisLine = new AxisLine()
                {
                    OnZero = false,
                    LineStyle = new FullLineStyle()
                    {
                        Color = "#89ADD9",
                        Width = 1,
                    }
                },
                AxisLabel = new AxisLabel()
                {
                    Color = "#424447",
                    FontSize = 10
                },
                MinorTick = new MinorTick()
                {
                    Show = true,
                    Length = 4,
                    LineStyle = new ColorLineStyle()
                    {
                        Color = "#89ADD9"
                    }
                },
                SplitLine = new FullSplitLine()
                {
                    Show = true,
                    LineStyle = new ColorLineStyle()
                    {
                        Color = "#D7D8DA"
                    }
                },
                ZLevel = 2
            };

            YAxis = new YAxisDefinition()
            {
                Type = "value",
                Min = 0,
                Max = 100,
                Name = "[unit]",
                NameLocation = "middle",
                NameGap = 40,
                NameTextStyle = new NameTextStyle()
                {
                    FontWeight = 300
                },
                AxisLabel = new AxisLabel()
                {
                    Color = "#888B90",
                    FontSize = 10
                },
                AxisTick = new AxisTick()
                {
                    Show = true,
                    Length = 6,
                    LineStyle = new ColorLineStyle()
                    {
                        Color = "#FFD6CC"
                    }
                },
                MinorTick = new MinorTick()
                {
                    Show = true,
                    Length = 4,
                    LineStyle = new ColorLineStyle()
                    {
                        Color = "#D7D8DA"
                    }
                },
                SplitLine = new SplitLine()
                {
                    Show = true,
                    LineStyle = new ColorLineStyle()
                    {
                        Color = "#D7D8DA"
                    }
                },
                ZLevel = 2
            };

            Series = new List<SeriesDefinition>()
            {
                new SeriesDefinition()
                {
                    Type = "line",
                    MarkArea = new MarkArea() // setpoint +/- tolerance % area
                    {
                        ItemStyle = new ItemStyle()
                        {
                            Color = "#EFFAE9"
                        },
                        Data = new List<List<DataPoint>>()
                        {
                            new List<DataPoint>()
                            {
                                new DataPoint()
                                {
                                    YAxis = 0
                                },
                                new DataPoint()
                                {
                                    YAxis = 0
                                }
                            }
                        }
                    },
                    MarkLine = new MarkLine()
                    {
                        Symbol = "none",
                        Data = new List<Data>()
                        {
                            new Data()
                            {
                                YAxis = 0, // setpoint line
                                Label = new Label()
                                {
                                    Show = false
                                },
                                LineStyle = new LineStyle()
                                {
                                    Color = "#77CE48",
                                    Width = 1.5,
                                    Type = "solid"
                                }
                            }
                        }
                    },
                    ZLevel = 1
                }
            };

            Graphic = new List<GraphicDefinition>()
            {
                new GraphicDefinition()
                {
                    Type = "text",
                    Right = "7%",
                    Bottom = "18%",
                    Style = new Style()
                    {
                        Text = "",
                        FontSize = 12,
                        FontWeight = "bold",
                        Fill = "#575757"
                    },
                    Zlevel = 3
                }
            };

            WidthPx = 300;
            HeightPx = 170;
        }

        public ProductionDetailsLineChartTemplate(MultipleLineChartRawData chartRawData) : this()
        {
            Series[0].MarkLine.Data[0].YAxis = chartRawData.SetpointValue;

            Series[0].MarkArea.Data[0][0].YAxis = chartRawData.SetpointToleranceMin;
            Series[0].MarkArea.Data[0][1].YAxis = chartRawData.SetpointToleranceMax;

            foreach (var line in chartRawData.MeasurementLines)
            {
                var series = new SeriesDefinition()
                {
                    Type = "line",
                    ShowSymbol = false,
                    LineStyle = new FullLineStyle()
                    {
                        Color = line.Type.Color,
                        Width = 1
                    },
                    ZLevel = 3,
                    Data = line.Points
                        .Select(point => new List<double> { point.X, point.Y })
                        .ToList()
                };

                Series.Add(series);
            }

            YAxis.Min = chartRawData.AxisYMin;
            YAxis.Max = chartRawData.AxisYMax;

            YAxis.Name = $"[{chartRawData.AxisYUnit}]";

            Graphic[0].Style.Text = chartRawData.Description;
        }

        public class AxisLabel
        {
            [JsonProperty("color")]
            public string Color { get; set; }

            [JsonProperty("fontSize")]
            public int FontSize { get; set; }
        }

        public class AxisLine
        {
            [JsonProperty("onZero")]
            public bool OnZero { get; set; }
            [JsonProperty("lineStyle")]
            public FullLineStyle LineStyle { get; set; }
        }

        public class AxisTick
        {
            [JsonProperty("show")]
            public bool Show { get; set; }

            [JsonProperty("length")]
            public int Length { get; set; }

            [JsonProperty("lineStyle")]
            public ColorLineStyle LineStyle { get; set; }
        }

        public class GridDefinition
        {
            [JsonProperty("left")]
            public string Left { get; set; }

            [JsonProperty("right")]
            public string Right { get; set; }

            [JsonProperty("top")]
            public string Top { get; set; }

            [JsonProperty("bottom")]
            public string Bottom { get; set; }

            [JsonProperty("containLabel")]
            public bool ContainLabel { get; set; }
        }

        public class ItemStyle
        {
            [JsonProperty("color")]
            public string Color { get; set; }
        }

        public class ColorLineStyle
        {
            [JsonProperty("color")]
            public string Color { get; set; }
        }

        public class FullLineStyle
        {
            [JsonProperty("color")]
            public string Color { get; set; }

            [JsonProperty("width")]
            public int Width { get; set; }
        }

        public class MarkArea
        {
            [JsonProperty("itemStyle")]
            public ItemStyle ItemStyle { get; set; }

            [JsonProperty("data")]
            public List<List<DataPoint>> Data { get; set; }
        }

        public class DataPoint
        {
            [JsonProperty("yAxis")]
            public double YAxis { get; set; }
        }

        public class MinorTick
        {
            [JsonProperty("show")]
            public bool Show { get; set; }

            [JsonProperty("length")]
            public int Length { get; set; }

            [JsonProperty("lineStyle")]
            public ColorLineStyle LineStyle { get; set; }
        }

        public class NameTextStyle
        {
            [JsonProperty("fontWeight")]
            public int FontWeight { get; set; }
        }

        public class SeriesDefinition
        {
            [JsonProperty("type")]
            public string Type { get; set; }

            [JsonProperty("showSymbol")]
            public bool ShowSymbol { get; set; }

            [JsonProperty("data")]
            public List<List<double>> Data { get; set; }

            [JsonProperty("lineStyle")]
            public FullLineStyle LineStyle { get; set; }

            [JsonProperty("markArea")]
            public MarkArea MarkArea { get; set; }

            [JsonProperty("markLine")]
            public MarkLine MarkLine { get; set; }

            [JsonProperty("zlevel")]
            public int ZLevel { get; set; }
        }

        public class MarkLine
        {
            [JsonProperty("symbol")]
            public string Symbol { get; set; }

            [JsonProperty("data")]
            public List<Data> Data { get; set; }
        }

        public class Data
        {
            [JsonProperty("yAxis")]
            public double YAxis { get; set; }

            [JsonProperty("label")]
            public Label Label { get; set; }

            [JsonProperty("lineStyle")]
            public LineStyle LineStyle { get; set; }
        }

        public class Label
        {
            [JsonProperty("show")]
            public bool Show { get; set; }
        }

        public class LineStyle
        {
            [JsonProperty("color")]
            public string Color { get; set; }

            [JsonProperty("width")]
            public double Width { get; set; }

            [JsonProperty("type")]
            public string Type { get; set; }
        }

        public class WidthLineStyle
        {
            [JsonProperty("width")]
            public int Width { get; set; }
        }

        public class SplitLine
        {
            [JsonProperty("show")]
            public bool Show { get; set; }

            [JsonProperty("lineStyle")]
            public ColorLineStyle LineStyle { get; set; }
        }

        public class FullSplitLine
        {
            [JsonProperty("show")]
            public bool Show { get; set; }

            [JsonProperty("lineStyle")]
            public ColorLineStyle LineStyle { get; set; }
        }

        public class XAxisDefinition
        {
            [JsonProperty("type")]
            public string Type { get; set; }

            [JsonProperty("axisLine")]
            public AxisLine AxisLine { get; set; }

            [JsonProperty("axisLabel")]
            public AxisLabel AxisLabel { get; set; }

            [JsonProperty("minorTick")]
            public MinorTick MinorTick { get; set; }

            [JsonProperty("splitLine")]
            public FullSplitLine SplitLine { get; set; }

            [JsonProperty("zlevel")]
            public int ZLevel { get; set; }
        }

        public class YAxisDefinition
        {
            [JsonProperty("type")]
            public string Type { get; set; }

            [JsonProperty("min")]
            public double Min { get; set; }

            [JsonProperty("max")]
            public double Max { get; set; }

            [JsonProperty("name")]
            public string Name { get; set; }

            [JsonProperty("nameLocation")]
            public string NameLocation { get; set; }

            [JsonProperty("nameGap")]
            public int NameGap { get; set; }

            [JsonProperty("nameTextStyle")]
            public NameTextStyle NameTextStyle { get; set; }

            [JsonProperty("axisLabel")]
            public AxisLabel AxisLabel { get; set; }

            [JsonProperty("axisTick")]
            public AxisTick AxisTick { get; set; }

            [JsonProperty("minorTick")]
            public MinorTick MinorTick { get; set; }

            [JsonProperty("splitLine")]
            public SplitLine SplitLine { get; set; }

            [JsonProperty("zlevel")]
            public int ZLevel { get; set; }
        }

        public class GraphicDefinition
        {
            [JsonProperty("type")]
            public string Type { get; set; }

			[JsonProperty("top")]
			public string Top { get; set; }

			[JsonProperty("right")]
            public string Right { get; set; }

            [JsonProperty("bottom")]
            public string Bottom { get; set; }

            [JsonProperty("style")]
            public Style Style { get; set; }

            [JsonProperty("zlevel")]
            public int Zlevel { get; set; }
        }

        public class Style
        {
            [JsonProperty("text")]
            public string Text { get; set; }

            [JsonProperty("fontSize")]
            public int FontSize { get; set; }

            [JsonProperty("fontWeight")]
            public string FontWeight { get; set; }

            [JsonProperty("fill")]
            public string Fill { get; set; }
        }
    }
}
