using System;
using System.Collections.Generic;
using System.Text;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class DisturbanceDtos
    {

        public int DISTNO { get; set; }


        public string STATUS { get; set; }


        public string PLANTTYPE { get; set; }

 
        public int? ARCHIVE { get; set; }


        public int? AREAID { get; set; }


        public int BEGINID { get; set; }


        public string CONTEXTID { get; set; }


        public string CREWID { get; set; }

        
        public DateTime DISTBEG { get; set; }


        public DateTime? DISTEND { get; set; }


        public int? ENDID { get; set; }


        public string INITIATORID { get; set; }


        public string REASON { get; set; }

 
        public string REMARK { get; set; }


        public short? SHIFTNO { get; set; }

        public DateTime? TOC { get; set; }

        public DateTime? TOM { get; set; }

        public string MOP { get; set; }

    
        public decimal? STARTSTATUS { get; set; }

    
        public decimal? ENDSTATUS { get; set; }

 
        public string HOTCOILID { get; set; }
    }
}
