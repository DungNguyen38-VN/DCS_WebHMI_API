using System;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class DailyDefectDto
    {
        public DateTime day { get; set; }
        public int defectCount { get; set; }
        public float totalLength { get; set; }
    }
}
