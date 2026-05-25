using System;
using System.Collections.Generic;
using System.Linq;

namespace WebHMI.API.Charts.Models
{
    public class MultipleLineChartRawData : LineChartRawData
    {
		public MultipleLineChartRawData(int widthPx, int heightPx) : base(widthPx, heightPx)
		{
		}
		public List<ChartMeasurementLine> MeasurementLines { get; set; } = new();

        public override void MultiplyYValues(int multiplier)
        {
            base.MultiplyYValues(multiplier);

            foreach (var measLine in MeasurementLines)
                foreach (var point in measLine.Points)
                    point.Y *= multiplier;
        }

        public override bool HasAtLeastOneMeasurement
            => MeasurementLines.Any(x => x.Points.Any());

		public void AddCompressedMeasurementLine(List<LineChartPointItem> points, ChartLineType lineType)
		{
			if (!points.Any())
				return;

			// Ceiling - last measurement group is smaller than the all previous groups
			var pointsPerPixel = (int)Math.Ceiling((double)points.Count / WidthPx);

			// floor the value, e.g. 2150 / 8 = 268.75, (int)268.75 = 268 (int divided by int gives int as well)
			int fullGroups = points.Count / pointsPerPixel;
			var lastGroupIndexStart = fullGroups * pointsPerPixel;

			// X values may not be distributed evenly e.g. X = [ 1, 3, 3.5, 4, 6, n].
			// The values on the X-axis are averaged in groups to avoid distorting the data.
			// The values on the Y-axis are also averaged in the same way for the whole group.
			int avgCounter = 0;
			float groupLengthSum = 0;
			float groupValueSum = 0;
			List<LineChartPointItem> averagedPoints = new();

			for (int i = 0; i < lastGroupIndexStart; i++)
			{
				avgCounter++;
				groupLengthSum += points[i].X;
				groupValueSum += points[i].Y;

				if (avgCounter < pointsPerPixel)
					continue;

				averagedPoints.Add(new LineChartPointItem(
					length: groupLengthSum / avgCounter,
					value: groupValueSum / avgCounter));

				avgCounter = 0;
				groupLengthSum = 0;
				groupValueSum = 0;
			}

			// Handle last (not full) group
			if (lastGroupIndexStart < points.Count)
			{
				for (int i = lastGroupIndexStart; i < points.Count; i++)
				{
					avgCounter++;
					groupLengthSum += points[i].X;
					groupValueSum += points[i].Y;
				}

				averagedPoints.Add(new LineChartPointItem(
					length: groupLengthSum / avgCounter,
					value: groupValueSum / avgCounter));
			}

			// Add compressed line
			var lineItem = new ChartMeasurementLine(averagedPoints, lineType);
			MeasurementLines.Add(lineItem);
		}
	}



    public class ChartMeasurementLine
    {
        public ChartMeasurementLine(List<LineChartPointItem> points, ChartLineType type)
        {
            Points = points;
            Type = type;
        }

        public List<LineChartPointItem> Points { get; }
        public ChartLineType Type { get; }
    }

    public sealed class ChartLineType
    {
        public string Color { get; }

        private ChartLineType(string color)
        {
            Color = color;
        }

        public static readonly ChartLineType PrimaryBlue = new("#2F6299");
        public static readonly ChartLineType PrimaryViolet = new("#722F99");
        public static readonly ChartLineType PrimaryHoneyBrown = new("#99722F");
        public static readonly ChartLineType PrimaryMagenta = new("#D21F96");
        public static readonly ChartLineType SecondaryDarkGrey = new("#969696");
        public static readonly ChartLineType TrietaryLightGrey = new("#c4c4c4");
    }
}
