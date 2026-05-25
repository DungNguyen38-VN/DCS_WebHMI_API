
using System;
namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class ADHCurvePointDto
    {
        public DateTime time { get; set; }
        public float? x { get; set; }
        public float? y { get; set; }
    }

    public class CurvePointDto
    {
        public long recid { get; set; }
        public float? x { get; set; }
        public float? y { get; set; }
    }
}