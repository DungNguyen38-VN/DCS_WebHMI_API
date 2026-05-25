using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebHMI.API.Charts.Models;

namespace WebHMI.API.Charts.Templates
{
    public class ProductionHistoryMapChartTemplate : ProductionDetailsMapChartTemplate
    {
        public ProductionHistoryMapChartTemplate(FlatnessChartRawData chartRawData) : base(chartRawData)
        {
            WidthPx = 225;
            HeightPx = 106;
        }
    }
}
