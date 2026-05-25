
using System;

namespace DCS_WebHMI.Domain.Result
{
    public class DailyProductionResult
    {
        public DateTime Day { get; set; }
        public decimal TotalWeight { get; set; }
        public decimal TotalEntryWeight { get; set; }
        public int CoilCount { get; set; }
        public decimal YieldRate { get; set; }
    }
}
