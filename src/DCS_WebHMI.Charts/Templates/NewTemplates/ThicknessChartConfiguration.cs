using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using WebHMI.API.Charts.Models;
using WebHMI.API.Charts.Templates;

namespace WebHMI.API.Charts.Model.Internal
{
	public class ThicknessChartConfiguration : ChartTemplate
	{
		[JsonProperty("grid", NullValueHandling = NullValueHandling.Ignore)]
		public GridDefinition Grid { get; set; } = new GridDefinition();

		[JsonProperty("xAxis", NullValueHandling = NullValueHandling.Ignore)]
		public XAxisDefinition XAxis { get; set; } = new XAxisDefinition();

		[JsonProperty("yAxis", NullValueHandling = NullValueHandling.Ignore)]
		public YAxisDefinition YAxis { get; set; } = new YAxisDefinition();

		[JsonProperty("visualMap", NullValueHandling = NullValueHandling.Ignore)]
		public VisualMapDefinition VisualMap { get; set; } = new VisualMapDefinition();

		[JsonProperty("series", NullValueHandling = NullValueHandling.Ignore)]
		public List<SeriesDefinition> Series { get; set; } = new List<SeriesDefinition>();

		public class GridDefinition
		{
			[JsonProperty("top", NullValueHandling = NullValueHandling.Ignore)]
			public int? Top { get; set; }

			[JsonProperty("bottom", NullValueHandling = NullValueHandling.Ignore)]
			public int? Bottom { get; set; }

			[JsonProperty("left", NullValueHandling = NullValueHandling.Ignore)]
			public int? Left { get; set; }

			[JsonProperty("right", NullValueHandling = NullValueHandling.Ignore)]
			public int? Right { get; set; }
		}

		public class AxisLabel
		{
			[JsonProperty("show", NullValueHandling = NullValueHandling.Ignore)]
			public bool? Show { get; set; }
			[JsonProperty("interval", NullValueHandling = NullValueHandling.Ignore)]
			public int Interval { get; set; }

			[JsonProperty("alignTicks", NullValueHandling = NullValueHandling.Ignore)]
			public bool? AlignTicks { get; set; }
			
		}

		public class AxisLine
		{
			[JsonProperty("show", NullValueHandling = NullValueHandling.Ignore)]
			public bool? Show { get; set; }

			[JsonProperty("onZero", NullValueHandling = NullValueHandling.Ignore)]
			public bool? OnZero { get; set; }
		}

		public class SplitLine
		{
			[JsonProperty("show", NullValueHandling = NullValueHandling.Ignore)]
			public bool? Show { get; set; }

			[JsonProperty("onZero", NullValueHandling = NullValueHandling.Ignore)]
			public bool? OnZero { get; set; }
		}

		public class AxisTick
		{
			[JsonProperty("show", NullValueHandling = NullValueHandling.Ignore)]
			public bool? Show { get; set; }
		}

		public class ItemStyleDefinition
		{
			[JsonProperty("color", NullValueHandling = NullValueHandling.Ignore)]
			public string Color { get; set; }
		}

		public class MarkArea
		{
			[JsonProperty("itemStyle", NullValueHandling = NullValueHandling.Ignore)]
			public ItemStyleDefinition ItemStyle { get; set; }

			[JsonProperty("data", NullValueHandling = NullValueHandling.Ignore)]
			public List<List<MarkAreaDataPoint>> Data { get; set; }
		}

		public class MarkAreaDataPoint
		{
			[JsonProperty("yAxis", NullValueHandling = NullValueHandling.Ignore)]
			public double? YAxis { get; set; }
		}

		public class Piece
		{
			[JsonProperty("color", NullValueHandling = NullValueHandling.Ignore)]
			public string Color { get; set; }

			[JsonProperty("lte", NullValueHandling = NullValueHandling.Ignore)]
			public double? Lte { get; set; }

			[JsonProperty("gt", NullValueHandling = NullValueHandling.Ignore)]
			public double? Gt { get; set; }
		}

		public class SeriesDefinition
		{
			[JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
			public string Name { get; set; }

			[JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
			public string Type { get; set; }

			[JsonProperty("smooth", NullValueHandling = NullValueHandling.Ignore)]
			public bool? Smooth { get; set; }

			[JsonProperty("data", NullValueHandling = NullValueHandling.Ignore)]
			public List<List<double>> Data { get; set; }

			[JsonProperty("markArea", NullValueHandling = NullValueHandling.Ignore)]
			public MarkArea MarkArea { get; set; }

			[JsonProperty("markLine")]
			public MarkLine MarkLine { get; set; }

			[JsonProperty("symbol", NullValueHandling = NullValueHandling.Ignore)]
			public string Symbol { get; set; }

			[JsonProperty("showSymbol", NullValueHandling = NullValueHandling.Ignore)]
			public bool ShowSymbol { get; set; }

			[JsonProperty("progressive", NullValueHandling = NullValueHandling.Ignore)]
			public int? Progressive { get; set; }

			[JsonProperty("animation", NullValueHandling = NullValueHandling.Ignore)]
			public bool? Animation { get; set; }

			[JsonProperty("lineStyle", NullValueHandling = NullValueHandling.Ignore)]
			public LineStyle LineStyle { get; set; }
		}
		public class MarkLine
		{
			[JsonProperty("symbol")]
			public string Symbol { get; set; }

			[JsonProperty("data")]
			public List<Data> Data { get; set; }

			[JsonProperty("lineStyle")]
			public LineStyle LineStyle { get; set; }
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
			[JsonProperty("Width", NullValueHandling = NullValueHandling.Ignore)]
			public int Width { get; set; }
			[JsonProperty("color")]
			public string Color { get; set; }

			[JsonProperty("type")]
			public string Type { get; set; }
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

		public class OutOfRange
		{
			[JsonProperty("color", NullValueHandling = NullValueHandling.Ignore)]
			public string Color { get; set; }
		}

		public class XAxisDefinition
		{
			[JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
			public string Type { get; set; }

			[JsonProperty("boundaryGap", NullValueHandling = NullValueHandling.Ignore)]
			public bool? BoundaryGap { get; set; }

			[JsonProperty("axisLabel", NullValueHandling = NullValueHandling.Ignore)]
			public AxisLabel AxisLabel { get; set; }

			[JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
			public string Name { get; set; }

			[JsonProperty("axisLine", NullValueHandling = NullValueHandling.Ignore)]
			public AxisLine AxisLine { get; set; }

			[JsonProperty("axisTick", NullValueHandling = NullValueHandling.Ignore)]
			public AxisTick AxisTick { get; set; }

			[JsonProperty("nameGap", NullValueHandling = NullValueHandling.Ignore)]
			public int NameGap { get; set; }

			[JsonProperty("nameLocation", NullValueHandling = NullValueHandling.Ignore)]
			public string NameLocation { get; set; }

			[JsonProperty("nameTextStyle", NullValueHandling = NullValueHandling.Ignore)]
			public NameTextStyle NameTextStyle { get; set; }

			[JsonProperty("min", NullValueHandling = NullValueHandling.Ignore)]
			public double? Min { get; set; }

			[JsonProperty("max", NullValueHandling = NullValueHandling.Ignore)]
			public double? Max { get; set; }

			[JsonProperty("data", NullValueHandling = NullValueHandling.Ignore)]
			public List<double> Data { get; set; }
		}

		public class NameTextStyle
		{
			[JsonProperty("fontWeight", NullValueHandling = NullValueHandling.Ignore)]
			public int FontWeight { get; set; }

			[JsonProperty("fontSize", NullValueHandling = NullValueHandling.Ignore)]
			public int FontSize { get; set; }

			[JsonProperty("width", NullValueHandling = NullValueHandling.Ignore)]
			public int Width { get; set; }
		}

		public class YAxisDefinition
		{
			[JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
			public string Type { get; set; }

			[JsonProperty("min", NullValueHandling = NullValueHandling.Ignore)]
			public double? Min { get; set; }

			[JsonProperty("max", NullValueHandling = NullValueHandling.Ignore)]
			public double? Max { get; set; }

			[JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
			public string Name { get; set; }

			[JsonProperty("nameGap", NullValueHandling = NullValueHandling.Ignore)]
			public int NameGap { get; set; }

			[JsonProperty("axisLabel", NullValueHandling = NullValueHandling.Ignore)]
			public AxisLabel AxisLabel { get; set; }

			[JsonProperty("axisTick", NullValueHandling = NullValueHandling.Ignore)]
			public AxisTick AxisTick { get; set; }

			[JsonProperty("axisLine", NullValueHandling = NullValueHandling.Ignore)]
			public AxisLine AxisLine { get; set; }

			[JsonProperty("splitLine", NullValueHandling = NullValueHandling.Ignore)]
			public SplitLine SplitLine { get; set; }

			[JsonProperty("alignTicks", NullValueHandling = NullValueHandling.Ignore)]
			public bool AlignTicks { get; set; }

			[JsonProperty("nameLocation", NullValueHandling = NullValueHandling.Ignore)]
			public string NameLocation { get; set; }

			[JsonProperty("nameTextStyle", NullValueHandling = NullValueHandling.Ignore)]
			public NameTextStyle NameTextStyle { get; set; }
		}

		public ThicknessChartConfiguration(MultipleLineChartRawData chartRawData)
		{
			Grid = new GridDefinition()
			{
				Top = 20,
				Bottom = 40,
				Left = 54,
				Right = 50
			};
			XAxis = new XAxisDefinition()
			{
				Type = "value",
				BoundaryGap = false,
				AxisLine = new AxisLine()
				{
					OnZero = false
				},
				Name = "Length [m]",
				NameGap = 25,
				NameLocation = "middle",
				NameTextStyle = new NameTextStyle()
				{
					FontWeight = 600,
					FontSize = 12
				},
				AxisLabel = new AxisLabel()
				{
					AlignTicks = true,
					Show = true,
					Interval = 500
				},
				Data = new List<double>()
			};
			YAxis = new YAxisDefinition()
			{
				Type = "value",
				AlignTicks = true,
				AxisLine = new AxisLine()
				{
					Show = true,
					OnZero = false
				},
				Min = 0.00040,
				Max = 0.00060,
				Name = "Thickness [mm]",
				NameGap = 35,
				NameLocation = "middle",
				NameTextStyle = new NameTextStyle()
				{
					FontWeight = 700,
					FontSize = 14,
				}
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
			Series = new List<SeriesDefinition>()
			{
				new SeriesDefinition()
				{
					Type = "line",
					Smooth = true,
					Symbol = "none",
					Data = new List<List<double>>(),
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
									Color = "rgba(0, 0, 0, 0.8)",
									Width = 2,
									Type = "solid"
								}
							}
						},
								LineStyle = new LineStyle()
								{
									Color = "rgba(0, 0, 0, 0.8)",
									Width = 2,
									Type = "solid"
								}
					},
					LineStyle = new LineStyle()
					{
						Width = 2
					}
				}
			};
			XAxis.Data = chartRawData.MeasurementLines[0].Points.Select(y =>Math.Round((double)y.X,0)).ToList();
			Series[0].Data = chartRawData.MeasurementLines[0].Points.Select(point => new List<double> { point.X, point.Y })
						.ToList();

			//removed multiplying by 1000
			YAxis.Max =Math.Round((chartRawData.SetpointValue - (chartRawData.SetpointToleranceMax - chartRawData.SetpointToleranceMin)),3);
			YAxis.Min = Math.Round((chartRawData.SetpointValue + (chartRawData.SetpointToleranceMax - chartRawData.SetpointToleranceMin)),3);
			XAxis.Max = Math.Ceiling(chartRawData.MeasurementLines[0].Points.Max(x => x.X));
			XAxis.Min = Math.Floor(chartRawData.MeasurementLines[0].Points.Min(x => x.X));
			YAxis.Type = "value";
			VisualMap.Pieces[0].Lte = chartRawData.SetpointToleranceMin;
			VisualMap.Pieces[1].Gt = chartRawData.SetpointToleranceMin;
			VisualMap.Pieces[1].Lte = chartRawData.SetpointToleranceMax;
			VisualMap.Pieces[2].Gt = chartRawData.SetpointToleranceMax;
			Series[0].MarkArea.Data[0][0].YAxis = chartRawData.SetpointToleranceMin;
			Series[0].MarkArea.Data[0][1].YAxis = chartRawData.SetpointToleranceMax;
			Series[0].MarkLine.Data[0].YAxis = chartRawData.SetpointValue;
			Series.Add(new SeriesDefinition()
			{
				Type = "line",
				Symbol = "none",
				LineStyle = new LineStyle()
				{
					Color = "#000000",
					Width = 1
				},
				//Data = Series[0].Data.Select(x => (double?)chartRawData.SetpointValue).ToList()
			});
			WidthPx = 1400;
			HeightPx = 300;
	}
	}
}
