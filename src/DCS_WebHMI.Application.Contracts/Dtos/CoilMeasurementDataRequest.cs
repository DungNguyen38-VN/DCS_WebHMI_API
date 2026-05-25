using System;
using System.Collections.Generic;
using System.Text;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class CoilMeasurementDataRequest
    {
        public string? exCoilId { get; set; } = "";

        public List<string> ? measurementNames { get; set; } 
    }
}
