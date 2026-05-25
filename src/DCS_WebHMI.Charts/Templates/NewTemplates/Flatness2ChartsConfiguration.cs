using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Newtonsoft.Json;
using WebHMI.API.Charts.Managers.ProductionDetails;
using WebHMI.API.Charts.Models;


//using WebHMI.API.Charts.Managers.ProductionDetails;
using static WebHMI.API.Charts.Model.Internal.FlatnessChartConfiguration;

namespace WebHMI.API.Charts.Templates
{
	public class MapChartTemplate : ChartTemplate
	{
		[JsonProperty("grid")]
		public GridDefinition Grid { get; set; }
		[JsonProperty("xAxis")]
		public List<XAxisDefinition> XAxis { get; set; }
		[JsonProperty("yAxis")]
		public List<YAxisDefinition> YAxis { get; set; }
		[JsonProperty("visualMap")]
		public List<VisualMapDefinition> VisualMap { get; set; }
		[JsonProperty("series")]
		public List<SeriesDefinition> Series { get; set; }

		protected MapChartTemplate()
		{
			Grid = new GridDefinition()
			{
				Top = 20,
				Bottom = 40,
				Left = 54,
				Right = 140
			};

			XAxis = new List<XAxisDefinition>()
			{
				 new XAxisDefinition()
				 {
					Type = "category",
					BoundaryGap = true,
					Data = new List<double>(),
					Name = "Strip Length hidden",
					NameGap = 25,
					NameLocation = "middle",
					Position = "bottom",
					NameTextStyle = new XAxisNameTextStyle()
					{
						FontSize = 12,
						FontWeight = 600
					},
				},
				new XAxisDefinition()
				{
					Type = "value",
					BoundaryGap = true,
					Name = "Length [m]",
					NameGap = 25,
					NameLocation = "middle",
					Position = "bottom",
					NameTextStyle = new XAxisNameTextStyle()
					{
						FontSize = 12,
						FontWeight = 600
					},
					AxisLine = new AxisLine()
					{
						Show = true,
						OnZero = false
					},
					AxisLabel = new AxisLabel()
					{
						AlignTicks = true, Show = true, Interval = 500
					},
					Data = new()
				},
			 };

			YAxis = new List<YAxisDefinition>(){
new YAxisDefinition()
				{
					Type = "category",
					BoundaryGap = true,
					Name = "Tracks",
					NameGap = 25,
					NameLocation = "middle",
					Position = "left",
					NameTextStyle = new YAxisNameTextStyle()
					{
						FontSize = 12,
						FontWeight = 600
					},
					AlignTicks = true,
					AxisLine = new AxisLine()
					{
						Show = true,
						OnZero = false
					},
					AxisLabel = new AxisLabel(){AlignTicks = true, Show = true },
					Data = new()
				},
				new YAxisDefinition()
				{
					Type = "value",
					BoundaryGap = true,
					Name = "Width [mm]",
					NameGap = 35,
					NameLocation = "middle",
					Position = "right",
					Min = - 900,
					Max = 900,
					NameTextStyle = new YAxisNameTextStyle()
					{
						FontSize = 12,
						FontWeight = 600
					},
					AlignTicks = true,
					AxisLine = new AxisLine()
					{
						Show = true,
						OnZero = false
					},
					AxisLabel = new AxisLabel(){AlignTicks = true, Show = true },
					Data = new(),
				}
			};

			VisualMap = new List<VisualMapDefinition>(){
				new VisualMapDefinition()
				{
					Type = "continuous",
					Show = false,
					Min = -20,
					Max = 20,
					Calculable = true,
					Realtime = false,
					SeriesIndex = 1,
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
				},new VisualMapDefinition()
				{
					Left = "93%",
					Bottom = "20%",
					Type = "piecewise",
					Show = true,
					Min = -20,
					Max = 20,
					Calculable = true,
					Realtime = false,
					SeriesIndex = 0,
					SplitNumber = 8,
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
					},
					Text = new List<string>(){"Flatness [I-Units]"},
					ShowLabel = true,
				}
			}
				;

			Series = new List<SeriesDefinition>()
			{
				new SeriesDefinition()
				{
					Name = "Gaussian",
					Type = "heatmap",
					Animation = false,
					Progressive = 2000000,
					Data = new List<List<int>>()
				},
				new SeriesDefinition()
				{
					Name = "Gaussian",
					Type = "heatmap",
					Animation = false,
					Progressive = 2000000,
					Data = new List<List<int>>()
				}
			};
		}

		public MapChartTemplate(MapChartRawData chartRawData) : this()
		{
			WidthPx = chartRawData.WidthPx;
			HeightPx = chartRawData.HeightPx;
			XAxis[0].Data = chartRawData.MeasurementData.Select(x => x.Length).Distinct().Order().ToList();
			XAxis[1].Min = 0;
			XAxis[1].Max = (int)XAxis[0].Data.Max();
			XAxis[1].Interval = 500;
			YAxis[0].Data = chartRawData.MeasurementData.Select(x => x.Width).Distinct().Order().ToList();
			YAxis[1].Data = chartRawData.MeasurementData.Select(x => x.Width).Distinct().Order().ToList();

			Series[0].Data = chartRawData.MeasurementData
				.OrderBy(m => m.Length)
				.ThenBy(m => m.Width)
				.Select(m => new List<int> { XAxis[0].Data.IndexOf(m.Length), (int)m.Width, (int)m.Value })
				.ToList();

			Series[1].Data = chartRawData.MeasurementData
				.OrderBy(m => m.Length)
				.ThenBy(m => m.Width)
				.Select(m => new List<int> { XAxis[0].Data.IndexOf(m.Length), (int)m.Width, (int)m.Value })
				.ToList();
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
			[JsonProperty("alignTicks")]
			public bool AlignTicks { get; set; }
			public int Interval { get; internal set; }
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

			[JsonProperty("data")]
			public List<List<int>> Data { get; set; }

			[JsonProperty("progressive")]
			public int? Progressive { get; set; }

			[JsonProperty("animation")]
			public bool? Animation { get; set; }
		}

		public class VisualMapDefinition
		{
			[JsonProperty("show")]
			public bool? Show { get; set; }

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

			[JsonProperty("type")]
			public string Type { get; set; }

			[JsonProperty("seriesIndex")]
			public int SeriesIndex { get; set; }

			[JsonProperty("left")]
			public string Left { get; set; }

			[JsonProperty("bottom")]
			public string Bottom { get; set; }
			[JsonProperty("splitNumber")]
			public int SplitNumber { get; set; }
			[JsonProperty("text")]
			public List<string> Text { get; set; }
			[JsonProperty("showLabel")]
			public bool ShowLabel { get; set; }
		}

		public class XAxisDefinition
		{
			[JsonProperty("type")]
			public string Type { get; set; }
			[JsonProperty("min")]
			public double? Min { get; set; }

			[JsonProperty("max")]
			public double? Max { get; set; }

			[JsonProperty("boundaryGap")]
			public bool? BoundaryGap { get; set; }

			[JsonProperty("axisLabel")]
			public AxisLabel AxisLabel { get; set; }

			[JsonProperty("axisTick")]
			public AxisTick AxisTick { get; set; }

			[JsonProperty("data")]
			public List<double> Data { get; set; }
			[JsonProperty("name")]
			public string Name { get; set; }
			[JsonProperty("nameGap")]
			public int NameGap { get; set; }
			[JsonProperty("nameLocation")]
			public string NameLocation { get; set; }
			[JsonProperty("position")]
			public string Position { get; set; }
			[JsonProperty("nameTextStyle")]
			public XAxisNameTextStyle NameTextStyle { get; set; }
			[JsonProperty("axisLine")]
			public AxisLine AxisLine { get; set; }
			[JsonProperty("interval")]
			public int Interval { get; set; }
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
			public List<float> Data { get; set; }

			[JsonProperty("axisLabel")]
			public AxisLabel AxisLabel { get; set; }

			[JsonProperty("axisTick")]
			public AxisTick AxisTick { get; set; }

			[JsonProperty("axisLine")]
			public AxisLine AxisLine { get; set; }

			[JsonProperty("splitLine")]
			public SplitLine SplitLine { get; set; }
			[JsonProperty("name")]
			public string Name { get; set; }
			[JsonProperty("nameGap")]
			public int NameGap { get; set; }
			[JsonProperty("nameLocation")]
			public string NameLocation { get; set; }
			[JsonProperty("position")]
			public string Position { get; set; }
			[JsonProperty("nameTextStyle")]
			public YAxisNameTextStyle NameTextStyle { get; set; }
			[JsonProperty("alignTicks")]
			public bool AlignTicks { get; set; }
		}

		public class RangeDefinition
		{
			[JsonProperty("color")]
			public string[] Color { get; set; }
		}
	}
}
