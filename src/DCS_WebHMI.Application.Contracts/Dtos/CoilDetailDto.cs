using System;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class CoilDetailDto
    {
        public string extId { get; set; }
        public DateTime? prodEnd { get; set; }

        public decimal weight { get; set; }
        public decimal entryWeight { get; set; }

        public decimal coilLength { get; set; }

        public float? hclassInd0 { get; set; }
        public float? hclassInd1 { get; set; }
        public float? hclassInd2 { get; set; }
        public float? hclassInd3 { get; set; }
        public float? hclassInd4 { get; set; }
        public float? hclassInd5 { get; set; }

        public float? fclassInd0 { get; set; }
        public float? fclassInd1 { get; set; }
        public float? fclassInd2 { get; set; }
        public float? fclassInd3 { get; set; }
        public float? fclassInd4 { get; set; }
        public float? fclassInd5 { get; set; }

        public string crew { get; set; }
        public string alloyCode { get; set; }
    }
}