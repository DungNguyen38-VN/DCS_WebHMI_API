
using System;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class DefectQuery
    {
        public string coil { get; set; }
        public DateTime? startTime { get; set; }
        public DateTime? endTime { get; set; }
        public int pageIndex { get; set; } = 1;
        public int pageSize { get; set; } = 30;
    }
}

