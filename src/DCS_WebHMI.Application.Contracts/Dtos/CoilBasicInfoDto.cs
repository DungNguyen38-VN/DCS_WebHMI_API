
using System;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos

{
    public class CoilBasicInfoDto
    {
        public int meId { get; set; }
        public string exCoilId { get; set; } = "";
        public string enCoilId { get; set; } = "";
        public float? hEntry { get; set; } = 0;
        public float? hExit { get; set; } = 0;
        public float? wEntry { get; set; } = 0;
        public float? wExit { get; set; } = 0;
        public float? prodLength { get; set; } = 0;
        public string prodTime { get; set; } = "";
        public string steelGrade { get; set; } = "";
        public float weight { get; set; } = 0;
    }
}