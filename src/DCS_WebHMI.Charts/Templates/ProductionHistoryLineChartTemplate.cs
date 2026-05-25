using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using WebHMI.API.Charts.Models;
using static WebHMI.API.Charts.Model.Internal.ThicknessChartConfiguration;

namespace WebHMI.API.Charts.Templates
{
	public class ProductionHistoryLineChartTemplate : ChartTemplate
	{
		private const string _transparentRed = "rgba(255, 214, 204, 0.4)";
		private const string _transparentGreen = "rgba(0, 175, 95, 0.0627)";
		private const string _greenSetpoint = "#77CE48";

		[JsonProperty("grid")]
		public GridDefinition Grid { get; set; }

		[JsonProperty("xAxis")]
		public XAxisDefinition XAxis { get; set; }

		[JsonProperty("yAxis")]
		public YAxisDefinition YAxis { get; set; }

		[JsonProperty("series")]
		public List<SeriesDefinition> Series { get; set; }

		[JsonProperty("visualMap", NullValueHandling = NullValueHandling.Ignore)]
		public VisualMapDefinition VisualMap { get; set; } = new VisualMapDefinition();

		protected ProductionHistoryLineChartTemplate()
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
				BoundaryGap = false,
				AxisLabel = new AxisLabel()
				{
					Show = false
				},
				AxisTick = new AxisTick()
				{
					Show = false,
				},
				AxisLine = new AxisLine
				{
					Show = false,
					OnZero = false
				},
				SplitLine = new SplitLine
				{
					Show = false,
					OnZero = false
				}

			};

			YAxis = new YAxisDefinition()
			{
				Type = "value",
				Min = 0,
				Max = 1,
				AxisLabel = new AxisLabel()
				{
					Show = false
				},
				AxisTick = new AxisTick()
				{
					Show = false
				},
				AxisLine = new AxisLine()
				{
					Show = false,
					OnZero = false
				},
				SplitLine = new SplitLine()
				{
					Show = false,
					OnZero = false
				}
			};

			Series = new List<SeriesDefinition>()
			{
				new SeriesDefinition()
				{
					Type = "line",
					Data = new(),
					MarkArea = new MarkArea()
					{
						ItemStyle = new ItemStyleDefinition()
						{
							Color = "rgba(215, 241, 201, 0.8)"
						},
						Data = new List<List<MarkAreaDataPoint>> ()
						{
							new List<MarkAreaDataPoint>()
							{
								new MarkAreaDataPoint()
								{
									YAxis = 0.00045
								},
								new MarkAreaDataPoint()
								{
									YAxis = 0.00055
								}
							}
						}
					},
					LineStyle = new LineStyle()
					{
						Width = 2
					}
				}
				//new SeriesDefinition()
				//{
				//	Type = "line",
				//	ShowSymbol = false,
				//	LineStyle = new LineStyle()
				//	{
				//		Color = _greenSetpoint,
				//		Width = 1
				//	},
				//	MarkArea = new MarkArea()
				//	{
    //                    //Data = new List<List<ItemStyleMarkAreaDataPoint>>
    //                    //{
    //                    //    new List<ItemStyleMarkAreaDataPoint>()
    //                    //    {
    //                    //        new ItemStyleMarkAreaDataPoint()
    //                    //        {
    //                    //            YAxis = 1,
    //                    //            ItemStyle = new ItemStyleDefinition { Color = _transparentRed }

    //                    //        },
    //                    //        new ItemStyleMarkAreaDataPoint()
    //                    //        {
    //                    //            YAxis = 0.75
    //                    //        }
    //                    //    },
    //                    //    new List<ItemStyleMarkAreaDataPoint>()
    //                    //    {
    //                    //        new ItemStyleMarkAreaDataPoint()
    //                    //        {
    //                    //            YAxis = 0.25,
    //                    //            ItemStyle = new ItemStyleDefinition { Color = _transparentGreen }

    //                    //        },
    //                    //        new ItemStyleMarkAreaDataPoint()
    //                    //        {
    //                    //            YAxis = 0.75
    //                    //        }
    //                    //    },
    //                    //    new List<ItemStyleMarkAreaDataPoint>()
    //                    //    {
    //                    //        new ItemStyleMarkAreaDataPoint()
    //                    //        {
    //                    //            YAxis = 0,
    //                    //            ItemStyle = new ItemStyleDefinition { Color = _transparentRed }

    //                    //        },
    //                    //        new ItemStyleMarkAreaDataPoint()
    //                    //        {
    //                    //            YAxis = 0.25
    //                    //        }
    //                    //    },
    //                    //}
				//		ItemStyle = new ItemStyleDefinition()
				//		{
				//			Color = "rgba(215, 241, 201, 0.8)"
				//		},
				//		Data = new List<List<MarkAreaDataPoint>> ()
				//		{
				//			new List<MarkAreaDataPoint>()
				//			{
				//				new MarkAreaDataPoint()
				//				{
				//					YAxis = 0.00045
				//				},
				//				new MarkAreaDataPoint()
				//				{
				//					YAxis = 0.00055
				//				}
				//			}
				//		}
				
			};
			VisualMap = new VisualMapDefinition()
			{
				Show = false,
				Pieces = new List<Piece>()
					{
						new Piece()
						{
							Lte = 0.33000001567415896,
							Color = "#E55440"
						},
						new Piece()
						{
							Gt = 0.370000017574057,
							Lte = 0.33000001567415896,
							Color = "#3E952C"
						},
						new Piece()
						{
							Gt = 0.370000017574057,
							Color = "#E55440"
						}
					},
				OutOfRange = new OutOfRange()
				{
					Color = "#999"
				}
			};

			WidthPx = 225;
			HeightPx = 106;
		}

		public ProductionHistoryLineChartTemplate(MultipleLineChartRawData chartRawData) : this()
		{
			var flattenedPoints = chartRawData.MeasurementLines.SelectMany(x => x.Points.Select(p => p.X));
			float minX = flattenedPoints.Min();
			float maxX = flattenedPoints.Max();

			//Series.Add(new SeriesDefinition()
			//{
			//	Data = new()
			//{
			//	new double[2] { minX, chartRawData.SetpointValue },
			//	new double[2] { maxX, chartRawData.SetpointValue }
			//}
			//});

			//XAxis.Max = maxX;

			//Series[0].MarkArea.Data[0][0].YAxis = chartRawData.AxisYMax;
			//Series[0].MarkArea.Data[0][1].YAxis = chartRawData.SetpointToleranceMax;
			//Series[0].MarkArea.Data[1][0].YAxis = chartRawData.SetpointToleranceMin;
			//Series[0].MarkArea.Data[1][1].YAxis = chartRawData.SetpointToleranceMax;
			//Series[0].MarkArea.Data[2][0].YAxis = chartRawData.SetpointToleranceMin;
			//Series[0].MarkArea.Data[2][1].YAxis = chartRawData.AxisYMin;
			XAxis.Data = chartRawData.MeasurementLines[0].Points.Select(y => Math.Round((double)y.X, 0)).ToList();
			Series[0].Data = chartRawData.MeasurementLines[0].Points.Select(x => (double?)x.Y).ToList();
			//foreach (var measLine in chartRawData.MeasurementLines)
			//{
			//	var series = new SeriesDefinition
			//	{
			//		Type = "line",
			//		ShowSymbol = false,
			//		Data = measLine.Points.Select(p => new double[] { p.X, p.Y }).ToList(),
			//		LineStyle = new LineStyle()
			//		{
			//			Width = 1,
			//			Color = measLine.Type.Color
			//		},
			//	};

			//	Series.Add(series);
			//}

			//MULTIPLYING BY 1000 REMOVED

			YAxis.Max = Math.Round((chartRawData.SetpointValue + (chartRawData.SetpointToleranceMax - chartRawData.SetpointToleranceMin)), 3);
			YAxis.Min = Math.Round((chartRawData.SetpointValue - (chartRawData.SetpointToleranceMax - chartRawData.SetpointToleranceMin)), 3);
			Series[0].MarkArea.Data[0][0].YAxis = chartRawData.SetpointToleranceMin;
			Series[0].MarkArea.Data[0][1].YAxis = chartRawData.SetpointToleranceMax;
			VisualMap.Pieces[0].Lte = chartRawData.SetpointToleranceMin;
			VisualMap.Pieces[1].Gt = chartRawData.SetpointToleranceMin;
			VisualMap.Pieces[1].Lte = chartRawData.SetpointToleranceMax;
			VisualMap.Pieces[2].Gt = chartRawData.SetpointToleranceMax;
			Series.Add(new SeriesDefinition()
			{
				Type = "line",
				LineStyle = new LineStyle()
				{
					Color = "#000000",
					Width = 1
				},
				Data = Series[0].Data.Select(x => (double?)chartRawData.SetpointValue).ToList()
			});

			//Series[0].MarkArea.Data[0][0].YAxis = chartRawData.SetpointToleranceMin * 1000;
			//Series[0].MarkArea.Data[0][1].YAxis = chartRawData.SetpointToleranceMax * 1000;

			//YAxis.Max = chartRawData.AxisYMax;
			//         YAxis.Min = chartRawData.AxisYMin;
		}

		public class LineStyle
		{
			[JsonProperty("color")]
			public string Color { get; set; }

			[JsonProperty("width")]
			public int Width { get; set; }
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

		//public class MarkArea
		//{
		//    [JsonProperty("data")]
		//    public List<List<ItemStyleMarkAreaDataPoint>> Data { get; set; }
		//}
		public class MarkArea
		{
			[JsonProperty("itemStyle", NullValueHandling = NullValueHandling.Ignore)]
			public ItemStyleDefinition ItemStyle { get; set; }

			[JsonProperty("data", NullValueHandling = NullValueHandling.Ignore)]
			public List<List<MarkAreaDataPoint>> Data { get; set; }
		}
		public class MarkAreaDataPoint
		{
			[JsonProperty("yAxis")]
			public double? YAxis { get; set; }
		}

		public class ItemStyleMarkAreaDataPoint
		{
			[JsonProperty("yAxis")]
			public double? YAxis { get; set; }
			[JsonProperty("itemStyle")]
			public ItemStyleDefinition ItemStyle { get; set; }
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
			[JsonProperty("type")]
			public string Type { get; set; }

			[JsonProperty("data")]
			public List<double?> Data { get; set; }

			[JsonProperty("lineStyle")]
			public LineStyle LineStyle { get; set; }

			[JsonProperty("markArea")]
			public MarkArea MarkArea { get; set; }

			[JsonProperty("showSymbol")]
			public bool ShowSymbol { get; set; }
		}

		public class XAxisDefinition
		{
			[JsonProperty("data", NullValueHandling = NullValueHandling.Ignore)]
			public List<double> Data { get; set; }
			[JsonProperty("type")]
			public string Type { get; set; }

			[JsonProperty("boundaryGap")]
			public bool? BoundaryGap { get; set; }

			[JsonProperty("axisLabel")]
			public AxisLabel AxisLabel { get; set; }

			[JsonProperty("axisTick")]
			public AxisTick AxisTick { get; set; }

			[JsonProperty("axisLine")]
			public AxisLine AxisLine { get; set; }

			[JsonProperty("splitLine")]
			public SplitLine SplitLine { get; set; }

			//[JsonProperty("max")]
			//public double Max { get; set; }
		}
		public class VisualMapDefinition
		{
			[JsonProperty("show", NullValueHandling = NullValueHandling.Ignore)]
			public bool? Show { get; set; }

			[JsonProperty("dimension", NullValueHandling = NullValueHandling.Ignore)]
			public int? Dimension { get; set; }

			[JsonProperty("pieces", NullValueHandling = NullValueHandling.Ignore)]
			public List<Piece> Pieces { get; set; }

			[JsonProperty("outOfRange", NullValueHandling = NullValueHandling.Ignore)]
			public OutOfRange OutOfRange { get; set; }
		}
		public class YAxisDefinition
		{
			[JsonProperty("type")]
			public string Type { get; set; }

			[JsonProperty("min")]
			public double? Min { get; set; }

			[JsonProperty("max")]
			public double? Max { get; set; }

			[JsonProperty("axisLabel")]
			public AxisLabel AxisLabel { get; set; }

			[JsonProperty("axisTick")]
			public AxisTick AxisTick { get; set; }

			[JsonProperty("axisLine")]
			public AxisLine AxisLine { get; set; }

			[JsonProperty("splitLine")]
			public SplitLine SplitLine { get; set; }
		}
	}
}
