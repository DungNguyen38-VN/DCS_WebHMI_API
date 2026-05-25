using System;
using System.Collections.Generic;
using System.Text;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class MeasurementSeriesDistanceRangeRequest
    {
        public long meid { get; set; }
        public List<string> keys { get; set; } = new();
        public double startDist { get; set; }
        public double endDistance { get; set; }
        public bool posSelect { get; set; }

    }
}
