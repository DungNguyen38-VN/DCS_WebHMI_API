using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebHMI.API.Charts.Models
{
	public class MapChartRawData : ChartRawData
	{
		public MapChartRawData(int widthPx, int heightPx) : base(widthPx, heightPx) { }

		public override bool HasAtLeastOneMeasurement
			=> _measurementData.Any(x => x.Value is not null);

		public IReadOnlyList<MapChartMeasurement> MeasurementData => _measurementData.AsReadOnly();

		private List<MapChartMeasurement> _measurementData = new();

		private bool _isDataAlreadyApplied = false;

		public void AddMeasurements(List<MapChartMeasurement> mapChartMeasurements)
		{
			if (_isDataAlreadyApplied)
				throw new InvalidOperationException("Measurements can be applied only once");

			_measurementData = mapChartMeasurements;
			_isDataAlreadyApplied = true;
		}

		public void AddCompressedMeasurements(List<MapChartMeasurement> measurements)
		{
			if (!measurements.Any())
				return;

			if (_isDataAlreadyApplied)
				throw new InvalidOperationException("Measurements can be applied only once");

			var noOfLengthPoints = measurements.DistinctBy(x => x.Length).Count();

			// Ceiling - last measurement group is smaller than the all previous groups
			var widthPointsPerPixel = (int)Math.Ceiling((float)noOfLengthPoints / WidthPx);

			// No need to compress the data
			if (widthPointsPerPixel < 3)
			{
				_measurementData = measurements;
				return;
			}

			// floor the value, e.g. 2150 / 8 = 268.75, (int)268.75 = 268 (int divided by int gives int as well)
			int fullGroups = noOfLengthPoints / widthPointsPerPixel;
			var lastGroupIndexStart = fullGroups * widthPointsPerPixel;

			// There are way more points per length than per width
			var widthGroups = measurements.GroupBy(x => x.Width);
			foreach (var widthGroup in widthGroups)
			{
				// X values may not be distributed evenly e.g. X = [ 1, 3, 3.5, 4, 6, n].
				// The values on the X-axis are averaged in groups to avoid distorting the data.
				int avgCounter = 0;
				double groupLengthSum = 0;
				float groupValueSum = 0;

				var widthPoints = widthGroup
					.OrderBy(x => x.Length)
					.ToArray();

				for (int i = 0; i < lastGroupIndexStart; i++)
				{
					avgCounter++;
					groupLengthSum += widthPoints[i].Length;

					if (widthPoints[i].Value.HasValue)
						groupValueSum += widthPoints[i].Value.Value;

					if (avgCounter < widthPointsPerPixel)
						continue;

					_measurementData.Add(new MapChartMeasurement(
						length: groupLengthSum / avgCounter,
						width: widthGroup.Key,
						value: groupValueSum / avgCounter));

					avgCounter = 0;
					groupLengthSum = 0;
					groupValueSum = 0;
				}

				// Handle last (not full) group
				if (lastGroupIndexStart < widthPoints.Length)
				{
					for (int i = lastGroupIndexStart; i < widthPoints.Length; i++)
					{
						avgCounter++;
						groupLengthSum += widthPoints[i].Length;

						if (widthPoints[i].Value.HasValue)
							groupValueSum += widthPoints[i].Value.Value;
					}

					_measurementData.Add(new MapChartMeasurement(
						length: groupLengthSum / avgCounter,
						width: widthGroup.Key,
						value: groupValueSum / avgCounter));
				}
			}

			_isDataAlreadyApplied = true;
		}
	}
	public class MapChartMeasurement
	{
		public MapChartMeasurement() { }

		public MapChartMeasurement(double length, float width, float? value)
		{
			Length = length;
			Width = width;
			Value = value;
		}

		public double Length { get; set; }
		public float Width { get; set; }
		public float? Value { get; set; }
	}
}
