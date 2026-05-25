
using System;

namespace DCS_WebHMI.Domain.Result
{
    public class DailyDefectResult
    {
        public DateTime Day { get; set; }
        public int DefectCount { get; set; }
        public float TotalLength { get; set; }
    }
}
