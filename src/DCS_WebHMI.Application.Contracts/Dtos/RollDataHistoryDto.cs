using System;
using System.Collections.Generic;
using System.Text;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class RollDataHistoryDtos
    {
        public DateTime actionTime { get; set; }
        public string action { get; set; }
        public string rollId { get; set; }
        public float? diameter { get; set; }
        public float? initTemp { get; set; }
        public string mMachine { get; set; }
        public string mosUser { get; set; }
        public string mProcess { get; set; }
        public int? mSessionId { get; set; }
        public string mTerminal { get; set; }
        public string mUser { get; set; }
        public string newStat { get; set; }
        public string oldStat { get; set; }
        public string program { get; set; }
        public int? rollClass { get; set; }
        public string rollPos { get; set; }
        public int? rollPropertyClass { get; set; }
        public string rollType { get; set; }
        public int? rolledCoils { get; set; }
        public float? rolledLength { get; set; }
        public int? rolledStrips { get; set; }
        public float? rolledWeight { get; set; }
        public int? rolledWeldSeams { get; set; }
        public float? roughness { get; set; }
        public float? shapeX1 { get; set; }
        public float? shapeX2 { get; set; }
        public float? shapeX3 { get; set; }
        public float? shimm { get; set; }
        public int? standId { get; set; }
        public DateTime? toc { get; set; }
        public DateTime? tom { get; set; }
        public string mop { get; set; }
    }
}
