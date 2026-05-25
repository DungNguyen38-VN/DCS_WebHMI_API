using System;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class DailyProductionDto
    {
        public DateTime day { get; set; }
        public decimal totalWeight { get; set; }
        public decimal totalEntryWeight { get; set; }
        public int coilCount { get; set; }
        public decimal yieldRate { get; set; }
    }
}