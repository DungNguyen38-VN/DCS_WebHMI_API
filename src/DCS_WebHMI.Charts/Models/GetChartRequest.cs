using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WebHMI.API.Charts.Enums;

namespace WebHMI.API.Charts.Models
{
    public class GetChartRequest
    {
        public string ExtId { get; set; }
        public string MatType { get; set; }
        public ChartType ChartType { get; set; }
    }
}
