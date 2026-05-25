using ExCSS;
using Newtonsoft.Json.Linq;

namespace WebHMI.API.Charts.Models
{
    public class LineChartPointItem
    {
        public float X { get; set; }
        public float Y { get; set; }
		public LineChartPointItem()
		{

		}

		public LineChartPointItem(float length, float value)
		{
			X = length;
			Y = value;
		}
	}
}
