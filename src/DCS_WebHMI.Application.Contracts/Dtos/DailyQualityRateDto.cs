using System;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class DailyQualityRateDto
    {
        public DateTime day { get; set; }
        public float avgQualifiedRate { get; set; }
    }
}