using System;
using System.Collections.Generic;
using System.Text;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class HmiProdhAllDto
    {
        public int Meid { get; set; }
        public string extId { get; set; }
        public string enExtId { get; set; }
        public string orExtId { get; set; }
        public string alloyCode { get; set; }
        public decimal? weight { get; set; }
        public DateTime? prodStart { get; set; }
        public DateTime? prodEnd { get; set; }
        public decimal? duration { get; set; }
        public float? trimFlag { get; set; }
        public float? width { get; set; }
        public float? hExitAve { get; set; }
        public float? hExitMin { get; set; }
        public float? hExitMax { get; set; }
        public double? hExitSet { get; set; }
        public double? hExitU { get; set; }
        public double? hExitL { get; set; }
        public float? hEntry { get; set; }
        public float? reduction { get; set; }
        public decimal? vExit { get; set; }
        public float? coilLength { get; set; }
        public decimal? entyrWeight { get; set; }
        public float? entryLength { get; set; }
        public double? entryWidth { get; set; }
        public string crew { get; set; }
        public string entryAlloyCode { get; set; }
        public DateTime? toc { get; set; }
        public DateTime? tom { get; set; }

        // HClassHead 指标组
        public float? hClassHeadInd0 { get; set; }
        public float? hClassHeadInd1 { get; set; }
        public float? hClassHeadInd2 { get; set; }
        public float? hClassHeadInd3 { get; set; }
        public float? hClassHeadInd4 { get; set; }
        public float? hClassHeadInd5 { get; set; }
        public float? hClassHeadInd6 { get; set; }
        public float? hClassHeadInd7 { get; set; }

        // HClassM 指标组
        public float? hClassMInd0 { get; set; }
        public float? hClassMInd1 { get; set; }
        public float? hClassMInd2 { get; set; }
        public float? hClassMInd3 { get; set; }
        public float? hClassMInd4 { get; set; }
        public float? hClassMInd5 { get; set; }
        public float? hClassMInd6 { get; set; }
        public float? hClassMInd7 { get; set; }

        // HClassTail 指标组
        public float? hClassTailInd0 { get; set; }
        public float? hClassTailInd1 { get; set; }
        public float? hClassTailInd2 { get; set; }
        public float? hClassTailInd3 { get; set; }
        public float? hClassTailInd4 { get; set; }
        public float? hClassTailInd5 { get; set; }
        public float? hClassTailInd6 { get; set; }
        public float? hClassTailInd7 { get; set; }
    }
}
