using System;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class DisturbancePagedRequestDto
    {
        public DateTime startTime { get; set; }
        public DateTime endTime { get; set; }
        public string? areaId { get; set; }
        public string? crew { get; set; }
        public string? reason { get; set; }
        public int pageIndex { get; set; } = 0;
        public int pageSize { get; set; } = 30;
    }

    public class DisturbanceRequestDto
    {
        public DateTime startTime { get; set; }
        public DateTime endTime { get; set; }
        public int? areaId { get; set; }
        public short? shiftNo { get; set; }
        public string? reason { get; set; }
    }
}