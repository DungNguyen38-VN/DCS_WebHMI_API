using System;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{   
    public class DefectDto
    {
        public string coldCoil { get; set; }
        public int meid { get; set; }
        public short mesid { get; set; }
        public int sid { get; set; }
        public string source { get; set; }
        public int? action { get; set; }
        public short? defClass { get; set; }
        public string defCreator { get; set; }
        public float? defEnd { get; set; }
        public short? defLock { get; set; }
        public string defSide { get; set; }
        public float? defStart { get; set; }
        public string defType { get; set; }
        public string defectText { get; set; }
        public string intensity { get; set; }
        public float? intensityVal { get; set; }
        public string matLock { get; set; }
        public int? track { get; set; }
        public float? length { get; set; }
        public DateTime? tom { get; set; }
    }
}