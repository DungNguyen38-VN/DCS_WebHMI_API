using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace WebHMI.API.Charts.Models
{
    public abstract class LineChartRawData : ChartRawData
	{
		protected LineChartRawData(int widthPx, int heightPx): base(widthPx,heightPx)
		{
		}
		public double SetpointValue { get; set; }
        public double SetpointToleranceMax { get; set; }
        public double SetpointToleranceMin { get; set; }
        public double AxisYMax { get; set; }
        public double AxisYMin { get; set; }
        public string AxisYUnit { get; set; }
        public string Description { get; set; }

		public virtual void MultiplyYValues(int multiplier)
        {
            SetpointValue *= multiplier;
            SetpointToleranceMax *= multiplier;
            SetpointToleranceMin *= multiplier;
            AxisYMax *= multiplier;
            AxisYMin *= multiplier;
        }
	
		public void RoundMinMaxValues(int digits = 0)
        {
            if (digits < 0)
                digits = 0;

            AxisYMax = Math.Round(AxisYMax, digits);
            AxisYMin = Math.Round(AxisYMin, digits);
        }
    }
}
