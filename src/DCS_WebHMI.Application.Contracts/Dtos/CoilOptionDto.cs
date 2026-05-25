
using System;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class CoilOptionDto
    {
        public int meId { get; set; }
        public string exCoilId { get; set; }
        public string enCoilId { get; set; }
        public DateTime? prodTime { get; set; }
        public float? prodLength { get; set; }
    }
}

