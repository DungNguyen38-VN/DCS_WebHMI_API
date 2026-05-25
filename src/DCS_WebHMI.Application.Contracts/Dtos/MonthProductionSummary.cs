using System;
using System.Collections.Generic;
using System.Text;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class MonthProductionSummary
    {
        public decimal TotalWeight { get; set; }
        public int TotalCoils { get; set; }
        public decimal TotalEntryWeight { get; set; }
        public Dictionary<DateTime, DailyProductionDto> DailyStats { get; set; }
        public Dictionary<string, SteelGradePieDto> AlloyStats { get; set; }
        public Dictionary<string, CrewStatDto> CrewStats { get; set; }
        public List<HmiProdhAllDto> CoilDetails { get; set; }
    }
}
