using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebHMI.API.Charts.Templates
{
    /// <summary>
    /// Base class for various chart configurations.
    /// These are converted to json to generate charts with node module.
    /// </summary>
    public abstract class ChartTemplate
    {
        [JsonIgnore]
        public int WidthPx { get; set; }

        [JsonIgnore]
        public int HeightPx { get; set; }
    }
}
