using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Dynamic;
using System.Linq;
using Newtonsoft.Json;
using WebHMI.API.Charts.Models;
using WebHMI.API.Charts.Templates;

namespace WebHMI.API.Charts.Model.Internal
{
	public class FlatnessChartConfiguration : ChartTemplate
	{
		[JsonProperty("grid")]
		public GridDefinition Grid { get; set; } = new GridDefinition();

		[JsonProperty("xAxis")]
		public XAxisDefinition XAxis { get; set; } = new XAxisDefinition();

		[JsonProperty("yAxis")]
		public List<YAxisDefinition> YAxis { get; set; } = new List<YAxisDefinition>();

		[JsonProperty("visualMap")]
		public VisualMapDefinition VisualMap { get; set; } = new VisualMapDefinition();

		[JsonProperty("series")]
		public List<SeriesDefinition> Series { get; set; } = new List<SeriesDefinition>();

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

		public class SeriesDefinition
		{
			[JsonProperty("name")]
			public string Name { get; set; }

			[JsonProperty("type")]
			public string Type { get; set; }

			[JsonProperty("data")]
			public List<List<double?>> Data { get; set; }

			[JsonProperty("progressive")]
			public int? Progressive { get; set; }

			[JsonProperty("animation")]
			public bool? Animation { get; set; }

			[JsonProperty("emphasis")]
			public Emphasis Emphasis { get; set; }
		}

		public class Emphasis
		{
			[JsonProperty("itemStyle")]
			public ItemStyle ItemStyle { get; set; }
		}
		public class ItemStyle
		{
			public string BorderColor { get; set; }
			public int BorderWidth { get; set; }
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

			[JsonProperty("precision")]
			public int Precision { get; set; }

			[JsonProperty("orient")]
			public string Orient { get; set; }

			[JsonProperty("left")]
			public int Left { get; set; }

			[JsonProperty("top")]
			public int Top { get; set; }

			[JsonProperty("bottom")]
			public string Bottom { get; set; }
		}

		public class XAxisDefinition
		{
			[JsonProperty("type")]
			public string Type { get; set; }

			//[JsonProperty("boundaryGap")]
			//public bool? BoundaryGap { get; set; }

			[JsonProperty("data")]
			public List<string> Data { get; set; }

			[JsonProperty("name")]
			public string Name { get; set; }

			[JsonProperty("nameGap")]
			public int NameGap { get; set; }

			[JsonProperty("nameLocation")]
			public string NameLocation { get; set; }

			[JsonProperty("nameTextStyle")]
			public XAxisNameTextStyle NameTextStyle { get; set; }
		}

		public class XAxisNameTextStyle
		{
			[JsonProperty("fontWeight")]
			public int FontWeight { get; set; }

			[JsonProperty("fontSize")]
			public int FontSize { get; set; }
		}

		public class YAxisNameTextStyle
		{
			[JsonProperty("fontWeight")]
			public int FontWeight { get; set; }

			[JsonProperty("fontSize")]
			public int FontSize { get; set; }

			[JsonProperty("width", NullValueHandling = NullValueHandling.Ignore)]
			public int Width { get; set; }
		}

		public class YAxisDefinition
		{
			[JsonProperty("type")]
			public string Type { get; set; }

			//[JsonProperty("boundaryGap")]
			//public bool? BoundaryGap { get; set; }

			[JsonProperty("min", NullValueHandling = NullValueHandling.Ignore)]
			public double? Min { get; set; }

			[JsonProperty("max", NullValueHandling = NullValueHandling.Ignore)]
			public double? Max { get; set; }

			[JsonProperty("data", NullValueHandling = NullValueHandling.Ignore)]
			public List<int> Data { get; set; }

			[JsonProperty("name")]
			public string Name { get; set; }

			[JsonProperty("nameGap")]
			public int NameGap { get; set; }

			[JsonProperty("nameLocation")]
			public string NameLocation { get; set; }

			[JsonProperty("position", NullValueHandling = NullValueHandling.Ignore)]
			public string Position { get; set; }

			[JsonProperty("nameTextStyle")]
			public YAxisNameTextStyle NameTextStyle { get; set; }

		}

		public class RangeDefinition
		{
			[JsonProperty("color")]
			public string[] Color { get; set; }
		}

		public static FlatnessChartConfiguration CreateDefaultChartConfiguration(FlatnessChartRawData chartRawData)
		{

			var chartConfiguration = new FlatnessChartConfiguration()
			{
				Grid = new GridDefinition()
				{
					Top = 0,
					Bottom = 0,
					Left = 0,
					Right = 0
				},
				XAxis = new XAxisDefinition()
				{
					Type = "category",
					//BoundaryGap = true,
					Data = new List<string>()
				},
				YAxis = new List<YAxisDefinition>()
				{
					new YAxisDefinition()
					{
						Type = "category",
                        //BoundaryGap = true,
                        Data = new List<int>()
					}
				},
				VisualMap = new VisualMapDefinition()
				{
					Show = false,
					Min = -20,
					Max = 20,
					Calculable = true,
					Realtime = false,
					InRange = new RangeDefinition()
					{
						Color = new string[] {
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
				},
				Series = new List<SeriesDefinition>()
				{
					new SeriesDefinition()
					{
						Name = "Gaussian",
						Type = "heatmap",
						Animation = false,
						Progressive = 2000000,
						Data = new List<List<double?>>()
					}
				}
			};
			chartConfiguration.XAxis.Data = new List<string>();
			chartConfiguration.YAxis[0].Data = new List<int>();
			chartConfiguration.WidthPx = 225;
			chartConfiguration.HeightPx = 106;

			var reducedData = ReduceFlatnessMvPointToChartInputDataAsync(chartRawData.MeasurementData, chartConfiguration.WidthPx);
			for (int xItemIndex = 0; xItemIndex < reducedData.Count; xItemIndex++)
			{
				chartConfiguration.XAxis.Data.Add(reducedData[xItemIndex].Length.ToString());
				for (int yItemIndex = 0; yItemIndex < reducedData[xItemIndex].FlatnessValues.Count; yItemIndex++)
				{
					chartConfiguration.YAxis[0].Data.Add(yItemIndex);
					var valuesList = new List<double?> { xItemIndex, yItemIndex, reducedData[xItemIndex].FlatnessValues[yItemIndex] };
					chartConfiguration.Series[0].Data.Add(valuesList);
				}
			}

			chartConfiguration.YAxis[0].Max = 51;
			chartConfiguration.YAxis[0].Min = 1;

			return chartConfiguration;
		}

		public static FlatnessChartConfiguration CreateBigChartConfiguration(FlatnessChartRawData chartRawData)
		{
			var config = new FlatnessChartConfiguration()
			{
				Grid = new GridDefinition()
				{
					Top = 64,
					Bottom = 80,
					Left = 64,
					Right = 44
				},
				XAxis = new XAxisDefinition()
				{
					Type = "category",
					Data = new List<string>(),
					Name = "Strip Length",
					NameGap = 25,
					NameLocation = "middle",
					//BoundaryGap = true,
					NameTextStyle = new XAxisNameTextStyle()
					{
						FontSize = 12,
						FontWeight = 600
					}
				},
				YAxis = new List<YAxisDefinition>(){
					new YAxisDefinition()
					{
						Type = "category",
						Data = new List<int>(),
						Name = "Tracks",
                    //BoundaryGap = true,
                        NameGap = 35,
						NameLocation = "middle",
						NameTextStyle = new YAxisNameTextStyle()
						{
							FontSize = 11,
							FontWeight = 700,
						}
					},
					new YAxisDefinition()
					{
						Type = "value",
						Data = null,
						Name = "Width [mm]",
						Position = "right",
                    //BoundaryGap = true,
                        NameGap = 35,
						NameLocation = "middle",
						Min = -900,
						Max = 900,
						NameTextStyle = new YAxisNameTextStyle()
						{
							FontSize = 11,
							FontWeight = 700,
							Width = 150
						}
					},
				},
				VisualMap = new VisualMapDefinition()
				{
					Show = true,
					Min = -20,
					Max = 20,
					Precision = 1,
					Orient = "horizontal",
					Left = 32,
					Top = 0,
					Bottom = "auto",
					Calculable = true,
					Realtime = false,
					InRange = new RangeDefinition()
					{
						Color = new string[] {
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
				},
				Series = new List<SeriesDefinition>()
				{
					new SeriesDefinition()
					{
						Name = "Gaussian",
						Type = "heatmap",
						Animation = false,
						Progressive = 1000,
						Data = new List<List<double?>>(),
						Emphasis = new Emphasis()
						{
							ItemStyle= new ItemStyle()
							{
								BorderColor = "#333",
								BorderWidth = 1,
							}
						}
					}
				}
			};
			config.XAxis.Data = new List<string>();
			config.YAxis[0].Data = new List<int>();
			config.WidthPx = 1400;
			config.HeightPx = 300;

			var reducedData = ReduceFlatnessMvPointToChartInputDataAsync(chartRawData.MeasurementData, config.WidthPx);
			for (int xItemIndex = 0; xItemIndex < reducedData.Count; xItemIndex++)
			{
				config.XAxis.Data.Add(reducedData[xItemIndex].Length.ToString());
				for (int yItemIndex = 0; yItemIndex < reducedData[xItemIndex].FlatnessValues.Count; yItemIndex++)
				{
					config.YAxis[0].Data.Add(yItemIndex);
					var valuesList = new List<double?> { xItemIndex, yItemIndex, reducedData[xItemIndex].FlatnessValues[yItemIndex] };
					config.Series[0].Data.Add(valuesList);
				}
			}
			config.YAxis[0].Max = 51;
			config.YAxis[0].Min = 1;
			return config;
		}

		public static List<FlatnessChartMeasurement> ReduceFlatnessMvPointToChartInputDataAsync(List<FlatnessChartMeasurement> flatnessData, int chartWidth)
		{
			var result = new List<FlatnessChartMeasurement>();

			int mvPointsPerWidthPixel = (int)Math.Ceiling((double)(flatnessData.Count() / chartWidth));
			//int mvPointsPerWidthPixel = 200;
				var avgCounter = 0;
			var partialLengthSum = 0f;
			var NumberOfFlatnessTracks = 52;
			var avgDataHolder = Enumerable.Range(0, 52).Select(_ => new AverageDataHolder()).ToList();

			foreach (var flatness in flatnessData)
			{
				avgCounter++;
				partialLengthSum += flatness.Length;
				for (int i = 0; i < NumberOfFlatnessTracks; i++)
				{
					//if (flatness.FlatnessValues[i] > -100)
					//{
						avgDataHolder[i].Sum += flatness.FlatnessValues[i];
						avgDataHolder[i].AvgCount++;
					//}
				}
				if (avgCounter == mvPointsPerWidthPixel)
				{
					result.Add(new FlatnessChartMeasurement()
					{
						Length = partialLengthSum / avgCounter,
						FlatnessValues = avgDataHolder.Select(x =>x.Sum / x.AvgCount).ToList()
					});
					avgCounter = 0;
					partialLengthSum = 0;
					avgDataHolder = Enumerable.Range(0, NumberOfFlatnessTracks).Select(_ => new AverageDataHolder()).ToList();
				}
			}
			if (avgCounter > 0)
				result.Add(new FlatnessChartMeasurement() { Length = partialLengthSum / avgCounter, FlatnessValues = avgDataHolder.Select(x => x.Sum / x.AvgCount).ToList() });

			return result;
		}

		public class AverageDataHolder
		{
			public float? Sum { get; set; } = 0;
			public int AvgCount { get; set; } = 0;
		}
	}
}
