using System;

namespace DCS_WebHMI.Domain.Result
{
    public class DailyQualityRateResult
    {
        public DateTime Day { get; set; }
        public float AvgQualifiedRate { get; set; }
    }
}