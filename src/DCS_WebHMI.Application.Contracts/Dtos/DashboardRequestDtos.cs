using System;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    //public class DashboardRequestDtos
    //{
    //    public string periodType { get; set; } = "month";
    //    public DateTime? selectedDate { get; set; }
    //    public DateTime? customStart { get; set; }
    //    public DateTime? customEnd { get; set; }
    //}

    public class DashboardRequestDtos
    {
        public string periodType { get; set; } = "month";
        public DateTime? selectedDate { get; set; }
        public DateTime? customStart { get; set; }
        public DateTime? customEnd { get; set; }
    }
}
