using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebHMI.API.Charts.Models
{
    public class FlatnessChartRawData : ChartRawData
	{
		public FlatnessChartRawData(int widthPx, int heightPx): base(widthPx, heightPx) { }

		public List<FlatnessChartMeasurement> MeasurementData { get; set; } = new();

        public override bool HasAtLeastOneMeasurement
            => MeasurementData.Any();
    }

    //public struct FlatnessChartMeasurement
    //{
    //    public float X { get; set; }
    //    public float Y { get; set; }
    //    public float? Value { get; set; }
    //}
	public class FlatnessChartMeasurement
	{
		public List<float?> FlatnessValues { get; set; } = new();
		public float Length { get; set; }
	}
}
