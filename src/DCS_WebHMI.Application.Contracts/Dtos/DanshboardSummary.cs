using System;
using System.Collections.Generic;


namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{


    //public class DashboardSummary
    //{
    //    public List<DailyProductionDto> ? dailyProductionResults;
    //    public List<CrewStatDto>? crewStatResults;
    //    public List<SteelGradePieDto>? steelGradePieResults;
    //    public List<AreaDowntimeDto>? areaDowntimeResults;
    //    public List<DailyDefectDto>? dailyDefects;
    //    public List<DailyQualityRateDto>? dailyQualityRates;
    //}


    public class DashboardSummary
    {
        public List<DailyProductionDto> dailyProductionResults { get; set; } = new();
        public List<CrewStatDto> crewStatResults { get; set; } = new();
        public List<SteelGradePieDto> steelGradePieResults { get; set; } = new();
        public List<AreaDowntimeDto> areaDowntimeResults { get; set; } = new();
        public List<DailyDefectDto> dailyDefects { get; set; } = new();
        public List<DailyQualityRateDto> dailyQualityRates { get; set; } = new();
    }
}
