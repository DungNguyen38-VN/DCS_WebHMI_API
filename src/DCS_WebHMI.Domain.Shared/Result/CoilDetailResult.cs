using System;

namespace DCS_WebHMI.Domain.Result
{
    public class CoilDetailResult
    {
        public string EXTID { get; set; }
        public DateTime? PRODEND { get; set; }

        public decimal? WEIGHT { get; set; }
        public decimal? ENTYR_WEIGHT { get; set; }

        public float? COILLENGTH { get; set; }

        public float? HCLASSM_IND0 { get; set; }
        public float? HCLASSM_IND1 { get; set; }
        public float? HCLASSM_IND2 { get; set; }
        public float? HCLASSM_IND3 { get; set; }
        public float? HCLASSM_IND4 { get; set; }
        public float? HCLASSM_IND5 { get; set; }
        public float? FCLASSM_IND0 { get; set; }
        public float? FCLASSM_IND1 { get; set; }
        public float? FCLASSM_IND2 { get; set; }
        public float? FCLASSM_IND3 { get; set; }
        public float? FCLASSM_IND4 { get; set; }
        public float? FCLASSM_IND5 { get; set; }

        public string CREW { get; set; }
        public string ALLOYCODE { get; set; }
    }
}